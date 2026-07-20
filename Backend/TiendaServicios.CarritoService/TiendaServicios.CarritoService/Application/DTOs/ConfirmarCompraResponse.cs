namespace TiendaServicios.CarritoService.Application.DTOs;

public record ConfirmarCompraResponse(
    Guid OrdenId,
    DateTime FechaCompra,
    int TotalProductos
);
