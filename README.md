# Workshop: Agentic Software Engineering con GitHub Copilot

Taller práctico de un día para usar GitHub Copilot en todo el ciclo de un cambio de software: desde el IDE hasta la plataforma GitHub, con agentes que planifican, implementan, revisan y automatizan.

El escenario es la API de órdenes de mantenimiento de **Contoso Energía**, una empresa ficticia de energía, construida en **.NET 10**.

## Para quién es

- Desarrolladores, líderes técnicos y arquitectos que ya usan GitHub.
- No necesitas experiencia previa con GitHub Copilot. Se recomienda haber hecho [GitHub Copilot Fundamentals Part 1](https://learn.microsoft.com/training/paths/copilot/).

## Qué vas a construir

| Bloque | Tema | Laboratorio |
| --- | --- | --- |
| 1 | [GitHub Copilot en el IDE](docs/bloque-1-ide/conceptos.md): Ask, Plan, Agent y MCP | [Del entendimiento a la implementación](docs/bloque-1-ide/laboratorio.md) |
| 2 | [Personalizar GitHub Copilot](docs/bloque-2-personalizacion/conceptos.md): instructions, AGENTS.md, custom agents y skills | [Un repositorio que enseña a los agentes](docs/bloque-2-personalizacion/laboratorio.md) |
| 3 | [De Issue a Pull Request](docs/bloque-3-issue-a-pr/conceptos.md): Issues, Projects, cloud agent y code review | [Delegar trabajo a GitHub Copilot](docs/bloque-3-issue-a-pr/laboratorio.md) |
| 4 | [Automatizar con agentes](docs/bloque-4-automatizacion/conceptos.md): GitHub Copilot Automations y GitHub Agentic Workflows | [Agentes que trabajan solos](docs/bloque-4-automatizacion/laboratorio.md) |

Cada bloque tiene 30 minutos de conceptos y 60 minutos de laboratorio.

## Inicio rápido

1. Selecciona **Use this template** > **Create a new repository** y crea tu copia en la organización del taller.
2. En tu copia, selecciona **Code** > **Codespaces** > **Create codespace on main**.
3. Sigue la [preparación del ambiente](docs/00-preparacion.md).

## Requisitos

- Cuenta de GitHub en una organización con GitHub Copilot Business o Enterprise.
- GitHub Codespaces habilitado, o en local: VS Code, SDK de .NET 10 y GitHub CLI.
- Para los bloques 3 y 4: políticas de GitHub Copilot cloud agent, code review y funciones en preview habilitadas por un administrador.

> [!WARNING]
> GitHub Copilot Automations y GitHub Agentic Workflows están en preview. La interfaz y el comportamiento pueden cambiar. Ante una diferencia, la documentación oficial manda. Ver [Referencias](docs/recursos/referencias.md).

## Estructura del repositorio

```text
.
├── .devcontainer/          Ambiente de GitHub Codespaces (.NET 10 y GitHub CLI)
├── .github/
│   ├── ISSUE_TEMPLATE/     Plantillas de Issues para el laboratorio 3
│   └── workflows/
│       ├── ci.yml                    Compilación y pruebas
│       └── copilot-setup-steps.yml   Ambiente de GitHub Copilot cloud agent
├── docs/                   Material del taller: conceptos, laboratorios y recursos
│   ├── 00-preparacion.md
│   ├── bloque-1-ide/
│   ├── bloque-2-personalizacion/
│   ├── bloque-3-issue-a-pr/
│   ├── bloque-4-automatizacion/
│   ├── 05-cierre.md
│   ├── recursos/           Solución de problemas, glosario y referencias
│   ├── soluciones/         Archivos de referencia de los laboratorios
│   └── guia-del-facilitador.md
└── src/
    ├── Contoso.Maintenance.slnx
    ├── Contoso.Maintenance.Api/        API de órdenes de mantenimiento
    └── Contoso.Maintenance.Api.Tests/  Pruebas xUnit
```

> [!NOTE]
> El repositorio no incluye `.github/copilot-instructions.md`, `AGENTS.md`, custom agents ni skills. Los creas tú en el laboratorio 2, después de medir cómo trabaja GitHub Copilot sin ellos.

## La aplicación

API REST con Minimal APIs y un repositorio en memoria.

| Método | Ruta | Descripción |
| --- | --- | --- |
| GET | `/api/equipment` | Lista los equipos de campo |
| GET | `/api/equipment/{id}` | Consulta un equipo |
| GET | `/api/work-orders` | Lista las órdenes de mantenimiento |
| GET | `/api/work-orders/{id}` | Consulta una orden |
| POST | `/api/work-orders` | Crea una orden |
| PATCH | `/api/work-orders/{id}/status` | Cambia el estado de una orden |

```bash
dotnet test src/Contoso.Maintenance.slnx
dotnet run --project src/Contoso.Maintenance.Api
```

La API escucha en `http://localhost:5080`.

## Material

- [Índice completo](docs/README.md)
- [Guía del facilitador](docs/guia-del-facilitador.md)
- [Solución de problemas](docs/recursos/solucion-de-problemas.md)

## Contribuidores

- [Armando Blanco](https://github.com/armandoblanco)
- [GitHub Copilot](https://github.com/features/copilot)

## Licencia

[MIT](LICENSE)
