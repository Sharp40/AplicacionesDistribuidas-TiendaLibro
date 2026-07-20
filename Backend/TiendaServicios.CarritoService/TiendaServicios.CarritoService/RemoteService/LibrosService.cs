using System.Text.Json;
using TiendaServicios.CarritoService.RemoteInterface;
using TiendaServicios.CarritoService.RemoteModel;

namespace TiendaServicios.CarritoService.RemoteService;

public class LibrosService : ILibrosService
{
    private readonly IHttpClientFactory _httpClient;
    private readonly ILogger<LibrosService> _logger;

    public LibrosService(IHttpClientFactory httpClient, ILogger<LibrosService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<(bool resultado, LibroRemote Libro, string ErrorMessage)> GetLibro(Guid LibroId)
    {
        try
        {
            var cliente = _httpClient.CreateClient("Libros");
            var response = await cliente.GetAsync($"api/libroMaterial/{LibroId}");
            if (response.IsSuccessStatusCode)
            {
                var contenido = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
                var resultado = JsonSerializer.Deserialize<LibroRemote>(contenido, options);
                return (true, resultado!, null!);
            }

            return (false!, null!, response!.ReasonPhrase!);

        }
        catch (Exception e)
        {
            _logger?.LogError(e.ToString());
            return (false, null!, e.Message);
        }
    }



    public async Task<(bool resultado, string ErrorMessage)> DescontarStock(Guid LibroId, int Cantidad)
    {
        try
        {
            var cliente = _httpClient.CreateClient("Libros");

            var content = JsonContent.Create(new { Cantidad });

            var response = await cliente.PutAsync(
                $"api/libroMaterial/{LibroId}/descontar-stock", content);

            if (response.IsSuccessStatusCode)
                return (true, null!);

            var error = await response.Content.ReadAsStringAsync();
            return (false, error);
        }
        catch (Exception e)
        {
            _logger.LogError(e.ToString());
            return (false, e.Message);
        }
    }

}
