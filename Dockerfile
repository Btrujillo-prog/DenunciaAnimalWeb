# Etapa 1: Compilar la aplicación con el SDK de .NET 8
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["DenunciaAnimalWeb.csproj", "./"]
RUN dotnet restore "DenunciaAnimalWeb.csproj"

COPY . .
RUN dotnet publish "DenunciaAnimalWeb.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa 2: Ejecutar la aplicación en el runtime ligero de ASP.NET 8
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
RUN mkdir -p /app/wwwroot/evidencias_animales

ENTRYPOINT ["dotnet", "DenunciaAnimalWeb.dll"]
