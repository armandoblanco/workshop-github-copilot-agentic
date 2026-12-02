# AGENTS.md

Guía para cualquier agente de código que trabaje en este repositorio.

## Comandos

- Restaurar: `dotnet restore src/Contoso.Maintenance.slnx`
- Compilar: `dotnet build src/Contoso.Maintenance.slnx`
- Probar: `dotnet test src/Contoso.Maintenance.slnx`
- Ejecutar la API: `dotnet run --project src/Contoso.Maintenance.Api`
  (escucha en `http://localhost:5080`)

## Estructura

- `src/Contoso.Maintenance.Api/Endpoints/`: rutas HTTP.
- `src/Contoso.Maintenance.Api/Services/`: reglas de negocio.
- `src/Contoso.Maintenance.Api/Data/`: repositorio en memoria.
- `src/Contoso.Maintenance.Api.Tests/`: pruebas xUnit.
- `docs/`: material del taller. No lo modifiques salvo que se pida.

## Reglas

- Haz cambios pequeños y enfocados en lo que pide la tarea.
- No agregues paquetes NuGet sin que se pida explícitamente.
- No modifiques archivos en `.github/workflows/` sin que se pida explícitamente.
- Un cambio está terminado cuando compila y todas las pruebas pasan.
