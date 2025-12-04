# Usa la imagen base de .NET 10.0 SDK para compilar
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copia los archivos del proyecto
COPY ["Biblioteca.API/Biblioteca.API.csproj", "Biblioteca.API/"]
COPY ["Biblioteca.Modelos/Biblioteca.Modelos.csproj", "Biblioteca.Modelos/"]

# Restaura las dependencias
RUN dotnet restore "Biblioteca.API/Biblioteca.API.csproj"

# Copia todo el código fuente
COPY . .

# Compila el proyecto
WORKDIR "/src/Biblioteca.API"
RUN dotnet build "Biblioteca.API.csproj" -c Release -o /app/build

# Publica la aplicación
FROM build AS publish
RUN dotnet publish "Biblioteca.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Imagen final para ejecutar la aplicación
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Copia los archivos publicados
COPY --from=publish /app/publish .

# Punto de entrada
ENTRYPOINT ["dotnet", "Biblioteca.API.dll"]