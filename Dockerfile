# Compilación
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS compilacion
WORKDIR /src
COPY global.json Directory.Build.props Facturacion.sln ./
COPY src/Facturacion.Domain/Facturacion.Domain.csproj src/Facturacion.Domain/
COPY src/Facturacion.Infrastructure/Facturacion.Infrastructure.csproj src/Facturacion.Infrastructure/
COPY src/Facturacion.Api/Facturacion.Api.csproj src/Facturacion.Api/
RUN dotnet restore src/Facturacion.Api/Facturacion.Api.csproj
COPY src/ src/
RUN dotnet publish src/Facturacion.Api/Facturacion.Api.csproj -c Release -o /app --no-restore

# Ejecución
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=compilacion /app .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "Facturacion.Api.dll"]
