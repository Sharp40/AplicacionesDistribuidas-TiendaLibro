using System.Text.Json;
using TiendaServicios.CarritoService.RemoteInterface;
using TiendaServicios.CarritoService.RemoteModel;
using TiendaServicios.CarritoService.RemoteResponse;

namespace TiendaServicios.CarritoService.RemoteService;

public class AutorService : IAutorService
{
    private readonly IHttpClientFactory _httpClient;
    private readonly ILogger _logger;

    public AutorService(IHttpClientFactory httpClient, ILogger<AutorService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }


    public async Task<AutorRemoteResponse> GetAutor(Guid AutorId)
    {
        try
        {
            var cliente = _httpClient.CreateClient("Autores");
            var respuesta = await cliente.GetAsync($"api/Autores/{AutorId}");


            if (respuesta.IsSuccessStatusCode)
            {
                var contenido = await respuesta.Content.ReadAsStringAsync();
                var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var resultado = JsonSerializer.Deserialize<GetAutorRemote>(contenido, opciones);

                return new AutorRemoteResponse
                {
                    Autor = resultado,
                    Resultado = true,
                    ErrorMessage = null
                };
            }

            return new AutorRemoteResponse
            {
                Resultado = false,
                Autor = null,
                ErrorMessage = respuesta.ReasonPhrase
            };
        }
        catch (Exception exception)
        {
            _logger.LogError(exception.ToString());
            return new AutorRemoteResponse
            {
                Resultado = false,
                ErrorMessage = $"Error al obtener el autor con id {AutorId}: {exception.Message}"
            };
        }
    }
}
