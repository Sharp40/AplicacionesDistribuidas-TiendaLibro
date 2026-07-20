# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copiamos ambos proyectos a la zona de compilación de Docker
COPY ["TiendaApi.LibroService/TiendaApi.LibroService.csproj", "TiendaApi.LibroService/"]
COPY ["../TiendaApi.LibroService.Tests/TiendaApi.LibroService.Tests.csproj", "TiendaApi.LibroService.Tests/"]

# Restauramos las dependencias del microservicio
RUN dotnet restore "./TiendaApi.LibroService/TiendaApi.LibroService.csproj"

# Copiamos el resto del código del backend
COPY . .

# Compilamos el microservicio principal
WORKDIR "/src/TiendaApi.LibroService"
RUN dotnet build "./TiendaApi.LibroService.csproj" -c $BUILD_CONFIGURATION -o /app/build

# ─── NUEVA ETAPA: Ejecución Automática de Pruebas Unitarias ──────────────────
FROM build AS test
WORKDIR "/src/TiendaApi.LibroService.Tests"
# Ejecuta dotnet test. Si algún test falla (círculo rojo), Docker romperá el build aquí
RUN dotnet test --configuration $BUILD_CONFIGURATION --logger:trx

# This stage is used to publish the service project to be copied to the final stage
# (Notar que ahora depende de 'test' para asegurar que las pruebas pasen antes de publicar)
FROM test AS publish
ARG BUILD_CONFIGURATION=Release
WORKDIR "/src/TiendaApi.LibroService"
RUN dotnet publish "./TiendaApi.LibroService.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TiendaApi.LibroService.dll"]