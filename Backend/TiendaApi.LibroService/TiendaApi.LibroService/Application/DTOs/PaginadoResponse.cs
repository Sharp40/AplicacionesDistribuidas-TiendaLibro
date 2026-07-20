namespace TiendaApi.LibroService.Application.DTOs;

public record PaginadoResponse<T>(
    List<T> Data,
    int Pagina,
    int TamanioPagina,
    int TotalRegistros,
    int TotalPaginas
);
