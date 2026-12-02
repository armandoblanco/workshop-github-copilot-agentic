# Bloque 2. Personalizar GitHub Copilot

> **Exposición:** 30 minutos
> **Laboratorio:** [60 minutos](laboratorio.md)

## Qué vas a aprender

- Qué resuelve cada pieza de personalización: instructions, AGENTS.md, custom agents y skills.
- Por qué los prompt files quedaron como formato heredado y cómo reemplazarlos con skills.
- Dónde vive cada archivo y en qué superficies funciona.
- Cómo elegir la pieza correcta para cada necesidad.

## El problema

Sin personalización, GitHub Copilot no conoce las convenciones de tu equipo. Cada desarrollador las repite en cada prompt, o el agente genera código correcto que no sigue el estilo del proyecto. La personalización convierte ese conocimiento en archivos versionados dentro del repositorio, que se revisan en PR igual que el código.

## Las piezas

| Pieza | Archivo | Cuándo se carga | Para qué sirve |
| --- | --- | --- | --- |
| **Instructions del repositorio** | `.github/copilot-instructions.md` | Siempre | Convenciones que aplican a casi todo |
| **Instructions por ruta** | `.github/instructions/*.instructions.md` | Cuando el archivo coincide con `applyTo` | Reglas específicas de una parte del código |
| **AGENTS.md** | `AGENTS.md` en la raíz o en subcarpetas | Siempre | Estándar abierto que entienden varios agentes, no solo GitHub Copilot |
| **Custom agents** | `.github/agents/*.agent.md` | Cuando eliges el agente | Un rol con sus propias instrucciones y herramientas |
| **Skills de conocimiento** | `.github/skills/<nombre>/SKILL.md` | Cuando el agente decide que son relevantes | Conocimiento especializado que no debe ocupar contexto todo el tiempo |
| **Skills invocables** | `.github/skills/<nombre>/SKILL.md` con `disable-model-invocation: true` | Cuando las invocas con `/nombre` | Tareas repetibles con pasos fijos |

## Cómo elegir

```mermaid
flowchart TD
    A[¿Qué quieres que sepa<br/>o haga GitHub Copilot?] --> B{¿Aplica a casi<br/>todas las tareas?}
    B -- Sí --> C[Instructions del repositorio<br/>o AGENTS.md]
    B -- No --> D{¿Aplica a ciertos<br/>archivos?}
    D -- Sí --> E[Instructions por ruta<br/>con applyTo]
    D -- No --> F{¿Es una tarea que<br/>repites con pasos fijos?}
    F -- Sí --> G[Skill invocable<br/>con /nombre]
    F -- No --> H{¿Necesitas un rol con<br/>herramientas limitadas?}
    H -- Sí --> I[Custom agent]
    H -- No --> J[Skill de conocimiento]
```

## Instructions y AGENTS.md

- Escríbelas cortas, concretas y verificables. "Usa `TypedResults`" funciona mejor que "escribe código limpio".
- Incluye cómo compilar y probar. Es lo que más mejora el trabajo de un agente autónomo.
- `copilot-instructions.md` es el formato de GitHub Copilot. `AGENTS.md` es un formato abierto que también leen otros agentes. Puedes tener los dos: el primero para convenciones y el segundo para comandos y estructura.
- Las instructions por ruta usan frontmatter con `applyTo`:

  ```markdown
  ---
  applyTo: "src/**/*Tests*/**/*.cs"
  ---
  ```

## Custom agents

Un custom agent es un agente especializado: tiene una descripción, instrucciones propias y un conjunto limitado de herramientas.

```markdown
---
name: testing
description: Especialista en pruebas que no modifica código de producción.
tools: ["read", "search", "edit", "execute"]
---
Instrucciones del rol...
```

- `description` es obligatorio. `name`, `tools` y `model` son opcionales.
- Si omites `tools`, el agente tiene todas las herramientas. Limítalas para reducir riesgos.
- Alias de herramientas: `read`, `edit`, `search`, `execute`, `web`, `agent`, `todo`. Las de MCP usan la forma `servidor/herramienta`.
- El mismo archivo funciona en VS Code (selector de agente), en GitHub Copilot cloud agent (al asignar un Issue) y en GitHub Copilot CLI.
- Una organización puede publicar agentes para todos sus repositorios en `/agents/` del repositorio `.github-private`.

## Skills

Una skill es una carpeta con un `SKILL.md` y, opcionalmente, scripts o archivos de referencia. Es un estándar abierto que usan varios agentes.

```markdown
---
name: reglas-ordenes-mantenimiento
description: Reglas de negocio de las órdenes. Úsala al escribir,
  revisar o probar código que crea o cambia órdenes.
---
Contenido de la skill...
```

- `name` y `description` son obligatorios. El nombre va en minúsculas con guiones.
- La `description` decide cuándo se usa: el agente la lee y carga la skill solo si es relevante.
- Funcionan en VS Code, GitHub Copilot cloud agent, GitHub Copilot code review y GitHub Copilot CLI.
- Regla práctica: lo que aplica a casi todo va en instructions. Lo que es detallado y solo aplica a veces va en una skill.

### Skills invocables: tareas repetibles con `/nombre`

Una skill también puede ser un flujo que solo corre cuando tú lo pides. En VS Code, dos campos controlan cómo se invoca:

| Configuración | Aparece como `/nombre` | GitHub Copilot la carga solo |
| --- | --- | --- |
| Ninguno de los dos (predeterminado) | Sí | Sí |
| `user-invocable: false` | No | Sí |
| `disable-model-invocation: true` | Sí | No |

Para invocarla, escribe `/` en el chat, elige la skill y agrega el contexto después del comando, por ejemplo `/nuevo-endpoint GET órdenes de un equipo`. En GitHub Copilot CLI se invoca igual: el nombre con `/` dentro del prompt.

## Prompt files: formato heredado

Hasta 2026, las tareas repetibles se guardaban como prompt files (`.github/prompts/*.prompt.md`). Ya no se recomiendan para trabajo nuevo:

- En VS Code solo funcionan en sesiones con el harness **Local**, que está deprecado y se elimina en febrero de 2027. El harness de GitHub Copilot, que es el predeterminado, no los carga.
- No funcionan en github.com, GitHub Copilot CLI, GitHub Copilot cloud agent ni la GitHub Copilot app.
- Siguen disponibles en Visual Studio, y en preview en JetBrains y Xcode.

VS Code ofrece una migración automática a skills en **Chat: Open Customizations** > **Migrations** > **Convert Prompt to Skills**. La conversión conserva `name`, `description` y la guía de argumentos, y agrega `disable-model-invocation: true`. Pero **descarta `agent`, `model` y `tools`**. Si el flujo necesita un modelo o herramientas específicas, combínalo con un custom agent.

## Dónde funciona cada pieza

| Pieza | VS Code (harness de GitHub Copilot) | GitHub Copilot cloud agent | GitHub Copilot code review | GitHub Copilot CLI y app |
| --- | --- | --- | --- | --- |
| Instructions | Sí | Sí | Sí | Sí |
| AGENTS.md | Sí | Sí | Sí | Sí |
| Custom agents | Sí | Sí | No aplica | Sí |
| Skills | Sí | Sí | Sí | Sí |
| Prompt files (heredado) | No (solo harness Local) | No | No | No |

## Puntos clave

- La personalización es código: vive en el repositorio y se revisa en PR.
- Menos es más. Instrucciones largas y vagas consumen contexto y se ignoran.
- Para que GitHub Copilot cloud agent ofrezca tus custom agents al asignar un Issue, súbelos a la rama predeterminada.

---

**Siguiente:** [Laboratorio 2](laboratorio.md)
