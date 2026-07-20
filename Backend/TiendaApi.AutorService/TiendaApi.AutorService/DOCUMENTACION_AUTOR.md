# Documentación: Autor

Descripción breve:

- Entidad `Autor`: representa la información de un autor en el sistema.

Campos principales:

- `Id` : entero, clave primaria.
- `Nombre` : string.
- `Apellido` : string.
- `FechaNacimiento` : fecha (nullable).
- `GradoAcademico` : enum (`GradoAcademico`).
- `FotoUrl` : string (URL o ruta a la imagen del autor).

DTOs y objetos relevantes:

- `AutorDto` : DTO usado para devolver información de autor.
- `Nuevo` / comandos : modelos para crear un autor nuevo.
- `AutorLibro` : relación autor-libro (si aplica).

Endpoints principales (revisar `Controllers/AutorController.cs`):

- `GET /autores` : lista de autores (soporta filtros con `ConsultaFiltro`).
- `GET /autores/{id}` : obtener autor por id.
- `POST /autores` : crear un autor.
- `PUT /autores/{id}` : actualizar autor.
- `DELETE /autores/{id}` : eliminar autor.

Imágenes / Diagramas:

Vista del modelo `Autor` (diagrama):

![Diagrama Autor](./docs/autor_diagram.svg)

Notas:

- `GradoAcademico` está definido en [Models/GradoAcademico.cs](TiendaApi.AutorService/TiendaApi.AutorService/Models/GradoAcademico.cs#L1).
- Revisa [Application/AutorDto.cs](TiendaApi.AutorService/TiendaApi.AutorService/Application/AutorDto.cs#L1) para los campos exactos usados por los controladores.
