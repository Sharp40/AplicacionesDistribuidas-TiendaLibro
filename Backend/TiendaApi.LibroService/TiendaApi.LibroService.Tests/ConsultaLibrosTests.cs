using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Moq;
using TiendaApi.LibroService.Application;
using TiendaApi.LibroService.Models;
using TiendaApi.LibroService.Persistence;

namespace TiendaApi.LibroService.Tests;

public class ConsultaLibrosTests
{
    private readonly Mock<IMapper> _mapperMock;

    public ConsultaLibrosTests()
    {
        // Inicializamos el Mock globalmente como en tu proyecto de Products
        _mapperMock = new Mock<IMapper>();
    }

    private ContextoLibreria CrearContexto()
    {
        var options = new DbContextOptionsBuilder<ContextoLibreria>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var contexto = new ContextoLibreria(options);

        contexto.LibreriaMaterial.AddRange(
            new LibreriaMaterial
            {
                LibreriaMaterialId = Guid.NewGuid(),
                Titulo = "Cien años de soledad",
                FechaPublicacion = new DateOnly(1967, 5, 30),
                Precio = 299.99m,
                Stock = 25,
                AutorLibro = Guid.NewGuid()
            },
            new LibreriaMaterial
            {
                LibreriaMaterialId = Guid.NewGuid(),
                Titulo = "El Aleph",
                FechaPublicacion = new DateOnly(1949, 1, 1),
                Precio = 189.99m,
                Stock = 22,
                AutorLibro = Guid.NewGuid()
            },
            new LibreriaMaterial
            {
                LibreriaMaterialId = Guid.NewGuid(),
                Titulo = "Rayuela",
                FechaPublicacion = new DateOnly(1963, 6, 28),
                Precio = 219.99m,
                Stock = 12,
                AutorLibro = Guid.NewGuid()
            }
        );

        contexto.SaveChanges();
        return contexto;
    }

    [Fact]
    public async Task Handle_SinFiltro_RetornaTodosLosLibros()
    {
        // Arrange
        var contexto = CrearContexto();

        // Simulamos el comportamiento del Mapper para que devuelva una lista con la misma cantidad
        _mapperMock.Setup(m => m.Map<List<LibroMaterialDto>>(It.IsAny<List<LibreriaMaterial>>()))
            .Returns(new List<LibroMaterialDto> { new(), new(), new() }); // 3 elementos simulados

        var handler = new Consulta.Manejador(contexto, _mapperMock.Object);
        var request = new Consulta.Ejecuta { Pagina = 1, TamanioPagina = 10 };

        // Act
        var resultado = await handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.Equal(3, resultado.TotalRegistros);
        Assert.Equal(3, resultado.Data.Count);
        Assert.Equal(1, resultado.TotalPaginas);
    }

    [Fact]
    public async Task Handle_ConFiltroTitulo_RetornaSoloCoincidencias()
    {
        // Arrange
        var contexto = CrearContexto();

        _mapperMock.Setup(m => m.Map<List<LibroMaterialDto>>(It.IsAny<List<LibreriaMaterial>>()))
            .Returns(new List<LibroMaterialDto> { new LibroMaterialDto { Titulo = "El Aleph" } });

        var handler = new Consulta.Manejador(contexto, _mapperMock.Object);
        var request = new Consulta.Ejecuta { Pagina = 1, TamanioPagina = 10, Titulo = "aleph" };

        // Act
        var resultado = await handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.Equal(1, resultado.TotalRegistros);
        Assert.Equal("El Aleph", resultado.Data[0].Titulo);
    }

    [Fact]
    public async Task Handle_ConFiltroMayusculas_EsCaseInsensitive()
    {
        // Arrange
        var contexto = CrearContexto();

        _mapperMock.Setup(m => m.Map<List<LibroMaterialDto>>(It.IsAny<List<LibreriaMaterial>>()))
            .Returns(new List<LibroMaterialDto> { new LibroMaterialDto { Titulo = "Cien años de soledad" } });

        var handler = new Consulta.Manejador(contexto, _mapperMock.Object);
        var request = new Consulta.Ejecuta { Pagina = 1, TamanioPagina = 10, Titulo = "CIEN" };

        // Act
        var resultado = await handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.Equal(1, resultado.TotalRegistros);
        Assert.Equal("Cien años de soledad", resultado.Data[0].Titulo);
    }

    [Fact]
    public async Task Handle_ConPaginacion_RetornaSubconjunto()
    {
        // Arrange
        var contexto = CrearContexto();

        // Simulamos que el mapeo devuelve 2 elementos (el tamaño de la página)
        _mapperMock.Setup(m => m.Map<List<LibroMaterialDto>>(It.IsAny<List<LibreriaMaterial>>()))
            .Returns(new List<LibroMaterialDto> { new(), new() });

        var handler = new Consulta.Manejador(contexto, _mapperMock.Object);
        var request = new Consulta.Ejecuta { Pagina = 1, TamanioPagina = 2 };

        // Act
        var resultado = await handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.Equal(3, resultado.TotalRegistros);
        Assert.Equal(2, resultado.Data.Count);
        Assert.Equal(2, resultado.TotalPaginas);
    }

    [Fact]
    public async Task Handle_FiltroSinCoincidencias_RetornaListaVacia()
    {
        // Arrange
        var contexto = CrearContexto();

        _mapperMock.Setup(m => m.Map<List<LibroMaterialDto>>(It.IsAny<List<LibreriaMaterial>>()))
            .Returns(new List<LibroMaterialDto>()); // Lista vacía

        var handler = new Consulta.Manejador(contexto, _mapperMock.Object);
        var request = new Consulta.Ejecuta { Pagina = 1, TamanioPagina = 10, Titulo = "xyznoexiste" };

        // Act
        var resultado = await handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.Equal(0, resultado.TotalRegistros);
        Assert.Empty(resultado.Data);
    }
}