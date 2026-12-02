# API de facturación en .NET

API REST de ejemplo para administrar clientes, productos y facturas, construida con
**.NET 10**, **Entity Framework Core** y **SQL Server**. Es un proyecto de portafolio:
muestra cómo organizo un servicio pequeño, sus reglas de negocio y sus pruebas.

> Estado: en construcción. Este primer bloque contiene el modelo de dominio y sus pruebas.
> Los siguientes bloques agregan la base de datos, los endpoints, Docker y una
> comparación de rendimiento de una consulta en SQL Server.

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

## Estructura

```
src/
  Facturacion.Domain/        Entidades y reglas de negocio
tests/
  Facturacion.UnitTests/     Pruebas unitarias del dominio (xUnit)
```

## Cómo ejecutar las pruebas

Requiere el [SDK de .NET 10](https://dotnet.microsoft.com/download).

```bash
dotnet test
```

## Licencia

MIT. Autor: Ulises Espinosa.
