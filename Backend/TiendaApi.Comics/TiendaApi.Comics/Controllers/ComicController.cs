using Microsoft.AspNetCore.Mvc;

namespace TiendaApi.Comics.Controllers;

[ApiController]
[Route("api/comics")]
public class ComicController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly string _apiKey;
    private readonly string _baseUrl;

    public ComicController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _apiKey = configuration["ComicVine:ApiKey"]!;
        _baseUrl = configuration["ComicVine:BaseUrl"]!;
    }

    [HttpGet]
    public async Task<IActionResult> GetComics([FromQuery] int pagina = 1, [FromQuery] int tamanioPagina = 8, [FromQuery] string titulo = "spider-man")
    {
        if (string.IsNullOrWhiteSpace(titulo))
        {
            return Ok(new { results = new List<object>(), pagina = 1, totalPaginas = 0, totalRegistros = 0 });
        }

        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("User-Agent", "MyComicApp/1.0.0");

        // Cálculo vital para que la paginación de Comic Vine funcione
        int offset = (pagina - 1) * tamanioPagina;
        string url = $"https://comicvine.gamespot.com/api/search/?api_key={_apiKey}&format=json&query={Uri.EscapeDataString(titulo)}&resources=character&limit={tamanioPagina}&offset={offset}";

        try
        {
            var response = await client.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();

            // Retornamos el JSON. Asegúrate de que el frontend lo reciba tal cual
            return Content(content, "application/json");
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Error", details = ex.Message });
        }
    }


    [HttpGet("{id}")]
    public async Task<IActionResult> GetCharacterById(int id)
    {
        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("User-Agent", "MyComicApp/1.0.0");

        string url = $"{_baseUrl.TrimEnd('/')}/character/4005-{id}/?api_key={_apiKey}&format=json";

        try
        {
            var response = await client.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();
            return Content(content, "application/json");
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Error al conectar con Comic Vine", details = ex.Message });
        }
    }
}
