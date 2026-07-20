# Documentación: Libro

Descripción breve:

- Entidad `Libro` / `LibreriaMaterial`: representa un material/libro en la librería.

Campos principales:

- `Id` : entero, clave primaria.
- `Titulo` : string.
- `FechaPublicacion` : fecha (nullable).
- `Editorial` : string.
- `Precio` : decimal (opcional).
- `Material` : enum / `LibroMaterialDto` (tipo de material).

DTOs y objetos relevantes:

- `LibroMaterialDto` : DTO para representar información del libro/material.
- `Nuevo` : modelo para crear un libro/material nuevo.

Endpoints principales (revisar `Controllers/LibroController.cs`):

- `GET /libros` : lista de libros (soporta filtros con `ConsultaFiltro`).
- `GET /libros/{id}` : obtener libro por id.
- `POST /libros` : crear un libro.
- `PUT /libros/{id}` : actualizar libro.
- `DELETE /libros/{id}` : eliminar libro.

Imágenes / Diagramas:

Vista del modelo `Libro` (diagrama):

![Diagrama Libro](./docs/libro_diagram.svg)

Notas:

- Revisa [Application/LibroMaterialDto.cs](TiendaApi.LibroService/TiendaApi.LibroService/Application/LibroMaterialDto.cs#L1) para los campos exactos.
- `Models/LibreriaMaterial.cs` contiene la entidad persistente.
