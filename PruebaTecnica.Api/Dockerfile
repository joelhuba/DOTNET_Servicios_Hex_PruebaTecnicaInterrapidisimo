FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["PruebaTecnica.sln", "./"]
COPY ["PruebaTecnica.Api/PruebaTecnica.Api.csproj", "PruebaTecnica.Api/"]
COPY ["PruebaTecnica.Aplicacion/PruebaTecnica.Aplicacion.csproj", "PruebaTecnica.Aplicacion/"]
COPY ["PruebaTecnica.Dominio/PruebaTecnica.Dominio.csproj", "PruebaTecnica.Dominio/"]
COPY ["PruebaTecnica.Infraestructura/PruebaTecnica.Infraestructura.csproj", "PruebaTecnica.Infraestructura/"]
RUN dotnet restore "./PruebaTecnica.Api/PruebaTecnica.Api.csproj"
COPY . .
WORKDIR "/src/PruebaTecnica.Api"
RUN dotnet build "./PruebaTecnica.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./PruebaTecnica.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PruebaTecnica.Api.dll"]
