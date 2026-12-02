# API de facturación en .NET

API REST de ejemplo para administrar clientes, productos y facturas, construida con
**.NET 10**, **Entity Framework Core** y **SQL Server**. Es un proyecto de portafolio:
muestra cómo organizo un servicio pequeño, sus reglas de negocio y sus pruebas.

![Pruebas](https://github.com/uespinosa01/api-facturacion-dotnet/actions/workflows/ci.yml/badge.svg)

> Estado: en construcción. Falta la comparación de rendimiento de una consulta en SQL Server.

## Pruébalo en un minuto

Solo necesitas Docker:

```bash
docker compose up --build
```

Abre <http://localhost:8080/swagger>. La base arranca con 5 clientes, 5 productos y
30 facturas de ejemplo.

![Swagger de la API](docs/img/swagger.png)

## Qué resuelve

- **Clientes** con RFC, razón social, régimen fiscal y código postal validados.
- **Productos** con precio y tasa de IVA (16 %, 8 % o exento).
- **Facturas** con partidas; subtotal, IVA y total se calculan en el servidor.
- **Ciclo de vida:** Borrador → Emitida → Cancelada. Solo un borrador se puede modificar;
  al emitir se asignan serie y folio, y al cancelar se exige un motivo.

No realiza timbrado ante el SAT: el objetivo es mostrar diseño, datos y pruebas.

## Decisiones de diseño

- **Reglas dentro de las entidades.** `Factura` no expone setters públicos; todo cambio
  pasa por métodos (`AgregarPartida`, `Emitir`, `Cancelar`) que validan el estado.
- **La partida copia precio y tasa** del producto al agregarse, así un cambio de catálogo
  no altera facturas existentes.
- **IVA redondeado por partida** a 2 decimales (mitad hacia arriba) con una sola función,
  `Dinero.Redondear`, para que el cálculo sea igual en todo el sistema.
- **Errores de negocio con su propio tipo** (`ReglaDeNegocioException`), que la API
  traducirá a una respuesta 422 con un mensaje claro.

- **Folios sin huecos ni duplicados.** El siguiente folio de cada serie se reserva con una
  sola sentencia `MERGE ... WITH (HOLDLOCK)` dentro de la misma transacción que emite la
  factura; un índice único filtrado `(Serie, Folio)` es la segunda línea de defensa.
- **Errores en formato estándar.** Toda respuesta de error es `ProblemDetails`:
  422 para reglas de negocio, 404 si no existe el recurso y 409 si hay duplicados.
- **Bajas lógicas** de clientes y productos para no romper facturas históricas.

## Endpoints

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/clientes?buscar=` | Lista clientes activos, con búsqueda por RFC o razón social |
| GET, PUT, DELETE | `/api/clientes/{id}` | Consulta, actualiza o da de baja un cliente |
| POST | `/api/clientes` | Alta de cliente |
| GET | `/api/productos?buscar=` | Lista productos activos |
| GET, PUT, DELETE | `/api/productos/{id}` | Consulta, actualiza o da de baja un producto |
| POST | `/api/productos` | Alta de producto |
| GET | `/api/facturas?clienteId=&estado=&desde=&hasta=&pagina=&tamanoPagina=` | Lista paginada con filtros |
| POST | `/api/facturas` | Crea un borrador con sus partidas |
| GET, PUT | `/api/facturas/{id}` | Consulta o reemplaza fecha y partidas de un borrador |
| POST | `/api/facturas/{id}/emitir` | Emite y asigna folio (serie "A" por omisión) |
| POST | `/api/facturas/{id}/cancelar` | Cancela una factura emitida con un motivo |
| GET | `/api/reportes/ventas?desde=&hasta=` | Ventas emitidas por cliente y mes |

La documentación interactiva queda en `/swagger`.

### Ejemplo

```bash
curl -X POST localhost:5009/api/facturas -H "Content-Type: application/json" -d '{
  "clienteId": 1,
  "fecha": "2026-11-15",
  "partidas": [ { "productoId": 1, "cantidad": 3 }, { "productoId": 2, "cantidad": 1 } ]
}'
```

```json
{ "id": 1, "estado": "Borrador", "subtotal": 550.50, "iva": 48.00, "total": 598.50, "partidas": [ ... ] }
```

## Estructura

```
src/
  Facturacion.Domain/          Entidades y reglas de negocio, sin dependencias externas
  Facturacion.Infrastructure/  EF Core: DbContext, configuraciones, migraciones y folios
  Facturacion.Api/             Controladores, contratos y manejo de errores
tests/
  Facturacion.UnitTests/         Pruebas unitarias del dominio (xUnit)
  Facturacion.IntegrationTests/  API + SQL Server real con Testcontainers
```

## Cómo ejecutarlo sin Docker Compose

Requiere el [SDK de .NET 10](https://dotnet.microsoft.com/download) y Docker para SQL Server.

```bash
# 1. SQL Server en un contenedor
docker run -d --name sql-facturacion -p 1433:1433 \
  -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD=Cambiar_esta_clave_123 \
  mcr.microsoft.com/mssql/server:2022-latest

# 2. La API (en modo Development aplica migraciones y carga datos de ejemplo)
dotnet run --project src/Facturacion.Api --launch-profile http
```

Abre `http://localhost:5009/swagger`.

## Pruebas

```bash
dotnet test
```

- **Unitarias** (`tests/Facturacion.UnitTests`): reglas del dominio, cálculo de IVA,
  redondeo y transiciones de estado.
- **De integración** (`tests/Facturacion.IntegrationTests`): levantan un SQL Server real
  en Docker con [Testcontainers](https://dotnet.testcontainers.org/) y prueban la API por
  HTTP: flujo completo de una factura, 10 emisiones simultáneas que deben recibir folios
  1 a 10 sin repetir, errores 400/404/409/422 y el reporte de ventas.

GitHub Actions corre ambas en cada push y pull request.

## Licencia

MIT. Autor: Ulises Espinosa.
