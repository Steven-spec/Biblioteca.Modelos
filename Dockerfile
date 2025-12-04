# Imagen base para construir (SDK .NET 10)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiar proyectos
COPY Biblioteca.Modelos/Biblioteca.Modelos.csproj Biblioteca.Modelos/
COPY Biblioteca.API/Biblioteca.API.csproj Biblioteca.API/

# Restaurar dependencias
RUN dotnet restore "Biblioteca.API/Biblioteca.API.csproj"

# Copiar todo el código
COPY . .

# Publicar
WORKDIR "/src/Biblioteca.API"
RUN dotnet publish -c Release -o /app/publish

# Imagen final (Runtime .NET 10)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Exponer puerto
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "Biblioteca.API.dll"]
