# Bloque 4. Automatizar con agentes

> **Exposición:** 30 minutos
> **Laboratorio:** [60 minutos](laboratorio.md)

## Qué vas a aprender

- Qué son GitHub Copilot Automations y GitHub Agentic Workflows.
- En qué se diferencian de un workflow tradicional de GitHub Actions.
- Cómo controlar permisos y costos cuando un agente trabaja sin que nadie lo invoque.

> [!WARNING]
> Las dos funcionalidades de este bloque están en **preview** al momento de escribir este material. La interfaz, los nombres y el comportamiento pueden cambiar. Si algo no coincide con lo que ves, revisa la documentación oficial enlazada en [Referencias](../recursos/referencias.md).

## De invocar agentes a que trabajen solos

Hasta ahora, una persona iniciaba cada tarea del agente. En este bloque el agente se dispara por un evento o un horario: un Issue nuevo, un comentario o todos los días a las 8 a. m.

## Tres formas de automatizar

| | GitHub Actions | GitHub Copilot Automations | GitHub Agentic Workflows |
| --- | --- | --- | --- |
| **Qué es** | Workflows deterministas en YAML | Tareas de GitHub Copilot cloud agent que se disparan solas | Workflows escritos en Markdown que ejecutan un agente dentro de GitHub Actions |
| **Dónde se configura** | `.github/workflows/*.yml` | Interfaz web: pestaña **Agents** > **Automations**, o la GitHub Copilot app | `.github/workflows/*.md`, compilado a `*.lock.yml` |
| **Cómo se define la lógica** | Pasos explícitos | Un prompt en lenguaje natural | Un prompt en lenguaje natural con frontmatter |
| **Disparadores** | Eventos de GitHub, horario, manual | Horario, eventos del repositorio, comentarios, API, otras automatizaciones | Los mismos de GitHub Actions |
| **Resultado** | Siempre el mismo para la misma entrada | Puede variar | Puede variar, pero las escrituras pasan por salidas controladas |
| **Versionado en el repositorio** | Sí | No, se configura en la interfaz | Sí |
| **Estado** | GA | Preview | Preview |

**Regla práctica:** usa GitHub Actions para todo lo que debe ser reproducible (build, pruebas, despliegue). Usa agentes para tareas que requieren juicio: clasificar, resumir, investigar o proponer.

## GitHub Copilot Automations

Una automatización tiene:

- **Nombre y prompt:** qué debe hacer el agente.
- **Disparador:** horario (cada hora, día o semana), evento del repositorio, comentario con un texto específico, llamada a la API u otra automatización.
- **Herramientas:** lo que el agente puede hacer, por ejemplo "actualizar etiquetas de un Issue" o "crear un Pull Request". También admite herramientas de servidores MCP propios.
- **Modelo y límites de costo:** puedes poner un límite de AI credits por ejecución, día, semana o mes.

> [!IMPORTANT]
> El consumo de una automatización se cobra al usuario que la creó. En Copilot Business y Copilot Enterprise, un administrador debe tener habilitada la política de GitHub Copilot cloud agent.

## GitHub Agentic Workflows

Es una extensión de GitHub CLI (`gh aw`) creada por GitHub Next. Escribes un archivo Markdown con frontmatter y el comando `gh aw compile` genera un workflow de GitHub Actions endurecido.

```markdown
---
on:
  workflow_dispatch:
permissions:
  issues: read
engine: copilot
tools:
  github:
    toolsets: [issues]
safe-outputs:
  create-issue:
---

# Instrucciones en lenguaje natural para el agente
```

| Campo | Qué define |
| --- | --- |
| `on` | El disparador, con la sintaxis de GitHub Actions |
| `permissions` | Permisos del agente sobre el repositorio, por defecto de solo lectura |
| `engine` | El motor de IA: `copilot` u otros soportados |
| `tools` | Las herramientas disponibles, por ejemplo el toolset de Issues |
| `safe-outputs` | Las únicas escrituras permitidas, como crear un Issue |

**El concepto clave es `safe-outputs`.** El agente trabaja con permisos de lectura y no escribe directamente en el repositorio. Las escrituras que declaraste se ejecutan en un paso separado y controlado. Así, un prompt manipulado no puede, por ejemplo, borrar ramas.

```mermaid
flowchart LR
    A[reporte-diario.md] -- gh aw compile --> B[reporte-diario.lock.yml]
    B -- GitHub Actions --> C[Agente con permisos<br/>de solo lectura]
    C -- propone salida --> D[Paso safe-outputs]
    D -- crea --> E[Issue]
```

## Gobierno de los agentes autónomos

Antes de habilitar automatizaciones en un equipo real, define:

| Pregunta | Ejemplo de respuesta |
| --- | --- |
| ¿Quién puede crearlas? | Solo los mantenedores del repositorio |
| ¿Qué pueden escribir? | Etiquetas y comentarios, no código en `main` |
| ¿Cuánto pueden gastar? | Límite de AI credits por día |
| ¿Quién revisa lo que producen? | Toda salida de código pasa por PR y revisión humana |
| ¿Cómo se auditan? | Historial de ejecuciones y registro de auditoría de la organización |

## Puntos clave

- Agentes para tareas de juicio y GitHub Actions para tareas deterministas. Se complementan, no se reemplazan.
- Automations se configura rápido desde la interfaz. Agentic Workflows queda versionado como código y se revisa en PR.
- En ambas, limita las herramientas, los permisos y el costo desde el inicio.

---

**Siguiente:** [Laboratorio 4](laboratorio.md)
