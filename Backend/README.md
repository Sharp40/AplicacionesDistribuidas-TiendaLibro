# TiendaApi - Backend

Conjunto de microservicios ASP.NET Core .NET 8 para una tienda/liberia. El workspace contiene dos APIs independientes:

- `TiendaApi.AutorService`: gestiona autores y grados academicos.
- `TiendaApi.LibroService`: gestiona materiales/libros de la libreria.

Ambos servicios usan una arquitectura similar basada en `MediatR`, `AutoMapper` y `FluentValidation`, con persistencia separada y controladores REST.

## Estructura general

```text
Backend/
├─ TiendaApi.AutorService/
│  └─ TiendaApi.AutorService/
│     ├─ Application/
│     ├─ Controllers/
│     ├─ Models/
│     ├─ Persistence/
│     └─ Migrations/
└─ TiendaApi.LibroService/
   └─ TiendaApi.LibroService/
      ├─ Application/
      ├─ Controllers/
      ├─ Models/
      ├─ Persistence/
      └─ Migrations/
```

## Tecnologias usadas

- ASP.NET Core Web API
- .NET 8
- Entity Framework Core
- MediatR
- AutoMapper
- FluentValidation
- Swagger / OpenAPI

## Arquitectura general

```mermaid
flowchart LR
    C[Cliente / Frontend / Postman]

    subgraph AutorService [TiendaApi.AutorService]
        A1[AutorController]
        A2[MediatR Handlers]
        A3[AutoMapper]
        A4[ContextoAutor]
        A5[(PostgreSQL)]
        A1 --> A2 --> A3 --> A4 --> A5
    end

    subgraph LibroService [TiendaApi.LibroService]
        L1[LibroController]
        L2[MediatR Handlers]
        L3[AutoMapper]
        L4[ContextoLibreria]
        L5[(SQL Server)]
        L1 --> L2 --> L3 --> L4 --> L5
    end

    C --> AutorService
    C --> LibroService
```

## Servicio: Autor

### Responsabilidad

Este servicio administra la informacion de autores. La entidad principal es `AutorLibro` y se relaciona con `GradoAcademico`.

### Modelo de dominio

```mermaid
classDiagram
    class AutorLibro {
        int AutorLibroId
        string Nombre
        string Apellido
        DateOnly? FechaNacimiento
        Guid AutorLibroGuid
    }

    class GradoAcademico {
        int GradoAcademicoId
        string Nombre
        string CentroAcademico
        DateOnly? FechaGrado
        int AutorLibroId
        Guid GradoAcademicoGuid
    }

    AutorLibro "1" --> "0..*" GradoAcademico : ListaGradoAcademico
```

### DTO principal

- `AutorDto`
  - `Nombre`
  - `Apellido`
  - `FechaNacimiento`
  - `AutorLibroGuid`

### Endpoints actuales

Base path: `/api/Autores`

- `GET /api/Autores` - lista todos los autores.
- `GET /api/Autores/{id:guid}` - obtiene un autor por su `AutorLibroGuid`.
- `POST /api/Autores` - crea un autor nuevo.

### Flujo de una peticion

```mermaid
sequenceDiagram
    participant Client as Cliente
    participant Controller as AutorController
    participant Mediator as MediatR
    participant Handler as Handler
    participant Db as ContextoAutor

    Client->>Controller: GET /api/Autores
    Controller->>Mediator: Consulta.ListaAutor
    Mediator->>Handler: Handle()
    Handler->>Db: Lee AutorLibro
    Db-->>Handler: Entidades
    Handler-->>Controller: List<AutorDto>
    Controller-->>Client: 200 OK
```

### Persistencia

- Base de datos: PostgreSQL.
- Connection string: `Postgres`.
- Contexto: `ContextoAutor`.

## Servicio: Libro

### Responsabilidad

Este servicio administra materiales de libreria. La entidad persistente es `LibreriaMaterial`.

### Modelo de dominio

```mermaid
classDiagram
    class LibreriaMaterial {
        Guid? LibreriaMaterialId
        string? Titulo
        DateOnly? FechaPublicacion
        Guid? AutorLibro
    }
```

### DTO principal

- `LibroMaterialDto`
  - `LibreriaMaterialId`
  - `Titulo`
  - `FechaPublicacion`
  - `AutorLibro`

### Endpoints actuales

Base path: `/api/libroMaterial`

- `GET /api/libroMaterial` - lista todos los materiales.
- `GET /api/libroMaterial/{id:guid}` - obtiene un material por su `LibreriaMaterialId`.
- `POST /api/libroMaterial` - crea un nuevo material.

### Flujo de una peticion

```mermaid
sequenceDiagram
    participant Client as Cliente
    participant Controller as LibroController
    participant Mediator as MediatR
    participant Handler as Handler
    participant Db as ContextoLibreria

    Client->>Controller: POST /api/libroMaterial
    Controller->>Mediator: Nuevo.Ejecuta
    Mediator->>Handler: Handle()
    Handler->>Db: Inserta LibreriaMaterial
    Db-->>Handler: SaveChangesAsync()
    Handler-->>Controller: string de resultado
    Controller-->>Client: 200 OK
```

### Persistencia

- Base de datos: SQL Server.
- Connection string: `SqlServerConexion`.
- Contexto: `ContextoLibreria`.

## Configuracion

### AutorService

Archivo: [TiendaApi.AutorService/appsettings.json](TiendaApi.AutorService/TiendaApi.AutorService/appsettings.json)

```json
"ConnectionStrings": {
  "Postgres": "Host=localhost;Database=TiendaLibroAutor;Username=postgres;Password=admin"
}
```

### LibroService

Archivo: [TiendaApi.LibroService/appsettings.json](TiendaApi.LibroService/TiendaApi.LibroService/appsettings.json)

```json
"ConnectionStrings": {
  "SqlServerConexion": "Data Source=Spectrum\\SPECTRUM_MSSQL;Initial Catalog=TiendaLibro;User ID=sa;Password=Admin2026#;Encrypt=True;TrustServerCertificate=True;"
}
```

## Como ejecutar

### AutorService

```powershell
cd TiendaApi.AutorService\TiendaApi.AutorService
dotnet restore
dotnet run
```

### LibroService

```powershell
cd TiendaApi.LibroService\TiendaApi.LibroService
dotnet restore
dotnet run
```

## Swagger

Swagger se habilita solo en entorno de desarrollo. Una vez levantado cada servicio, revisa la ruta de Swagger que exponga tu puerto local.

## Notas importantes

- Los controladores implementados actualmente exponen solo operaciones de lectura y creacion.
- En los archivos de documentacion por servicio puede aparecer informacion historica o incompleta; este README resume el comportamiento real del codigo actual.
- Si cambias las cadenas de conexion, actualiza `appsettings.json` y, si aplica, `appsettings.Development.json`.
