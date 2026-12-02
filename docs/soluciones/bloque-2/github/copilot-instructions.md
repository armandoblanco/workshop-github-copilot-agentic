# Instrucciones del repositorio

## Contexto

API REST de órdenes de mantenimiento de Contoso Energía.
.NET 10 con Minimal APIs y un repositorio en memoria.
El código está en `src/` y la documentación en `docs/`.

## Convenciones de código

- Los endpoints viven en `src/Contoso.Maintenance.Api/Endpoints/`,
  un archivo por recurso, agrupados con `MapGroup`.
- Las respuestas usan `TypedResults`, nunca `Results`.
- Las reglas de negocio viven en `Services/`, nunca en los endpoints.
- Los servicios devuelven `OperationResult<T>`.
  No lances excepciones para errores de negocio.
- Los errores HTTP son ProblemDetails con el mensaje en español.
- Los identificadores van en inglés y los mensajes al usuario en español.
- Para obtener la fecha usa `TimeProvider`, nunca `DateTime.Now`.

## Validación

- Todo cambio de código incluye pruebas en `src/Contoso.Maintenance.Api.Tests/`.
- Antes de terminar, ejecuta:
  - `dotnet build src/Contoso.Maintenance.slnx`
  - `dotnet test src/Contoso.Maintenance.slnx`
