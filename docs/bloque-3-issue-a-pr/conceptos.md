# Bloque 3. De Issue a Pull Request

> **Exposición:** 30 minutos
> **Laboratorio:** [60 minutos](laboratorio.md)

## Qué vas a aprender

- Cómo escribir un Issue que funcione como especificación para un agente.
- Cómo planear y dar seguimiento al trabajo con GitHub Projects.
- Cómo trabaja GitHub Copilot cloud agent y cómo se le da dirección.
- Cómo usar GitHub Copilot code review con las reglas del equipo.

## Del IDE a la plataforma

En los bloques 1 y 2 el agente trabajó a tu lado, en tu editor y con tu supervisión directa. En este bloque el agente trabaja **en segundo plano** en GitHub: tú defines la tarea, el agente la ejecuta y tú revisas el resultado en un Pull Request.

```mermaid
sequenceDiagram
    actor Dev as Desarrollador
    participant I as Issue
    participant CA as GitHub Copilot<br/>cloud agent
    participant PR as Pull Request
    participant CR as GitHub Copilot<br/>code review
    Dev->>I: Escribe el Issue con criterios de aceptación
    Dev->>I: Asigna a Copilot (opcional: custom agent)
    I->>CA: Inicia sesión en GitHub Actions
    CA->>PR: Crea rama copilot/* y PR en borrador
    CA->>PR: Implementa, prueba y sube commits
    CA->>Dev: Pide revisión
    Dev->>PR: Comenta @copilot con ajustes
    CA->>PR: Aplica los ajustes
    Dev->>CR: Solicita revisión de GitHub Copilot
    CR->>PR: Deja comentarios con sugerencias
    Dev->>PR: Aprueba y hace merge
```

## El Issue es el prompt

Cuando asignas un Issue a GitHub Copilot, el Issue es la especificación. Un Issue útil para un agente tiene:

| Elemento | Ejemplo |
| --- | --- |
| Comportamiento actual o necesidad | "Una orden cerrada puede volver a InProgress" |
| Comportamiento esperado | "Closed es un estado final" |
| Criterios de aceptación verificables | "PATCH sobre una orden cerrada responde 409" |
| Pistas de alcance | "El cambio está en `WorkOrderService.IsValidTransition`" |

Las plantillas de Issues del repositorio (`.github/ISSUE_TEMPLATE/`) obligan a incluir esos elementos.

> [!IMPORTANT]
> GitHub Copilot cloud agent lee el Issue cuando se lo asignas. Los comentarios que agregues después en el Issue no los ve. Para darle información nueva, comenta en el Pull Request que abrió.

## GitHub Projects

Projects es el tablero donde planeas y sigues el trabajo, humano y de agentes, sobre Issues y PR de uno o varios repositorios.

- **Vistas:** tabla, tablero (board) y roadmap.
- **Campos personalizados:** prioridad, estimación, iteración.
- **Agentes:** puedes asignar un Issue a GitHub Copilot desde el propio tablero y ver el estado de la sesión del agente sin salir de él.

## GitHub Copilot cloud agent

Antes se llamaba Copilot coding agent. Trabaja en un ambiente efímero que corre sobre GitHub Actions.

**Cómo se inicia:**

- Asignando un Issue a **Copilot** en github.com, en un Project o en GitHub Mobile.
- Desde la pestaña **Agents** del repositorio, con una tarea escrita.
- Desde VS Code o la GitHub Copilot app, delegando una tarea a la nube.

**Qué usa para trabajar:**

- El Issue y el código del repositorio.
- `copilot-instructions.md`, `*.instructions.md` y `AGENTS.md`.
- El custom agent que elijas al asignar, y las skills del repositorio.
- El ambiente definido en `.github/workflows/copilot-setup-steps.yml`. En este repositorio instala .NET 10 y restaura dependencias para que el agente pueda compilar y probar.

**Controles de seguridad:**

- Solo trabaja en ramas `copilot/*`. No puede hacer push a `main`.
- Abre el PR en borrador y te pide revisión. No puede aprobar ni hacer merge de su propio PR.
- Por defecto, los workflows de Actions en sus PR requieren que una persona los apruebe antes de ejecutarse.
- Las reglas de protección de rama y los checks obligatorios aplican igual que para una persona.

**Cómo darle dirección:** comenta en el PR mencionando a `@copilot`. Responde a cada comentario con commits nuevos.

## GitHub Copilot code review

Puedes pedir a GitHub Copilot que revise un PR igual que a un compañero: en **Reviewers**, eliges **Copilot**.

- Usa una arquitectura agéntica: recorre el repositorio para entender cómo encaja el cambio, no solo el diff.
- Lee las instructions, AGENTS.md y skills **de la rama del PR**, así que puedes probar reglas nuevas antes de hacer merge.
- Deja comentarios, no aprueba. La decisión de merge sigue siendo humana.
- Corre sobre GitHub Actions y consume AI credits.

## GitHub Copilot app

La GitHub Copilot app es una aplicación de escritorio para dirigir varios agentes en paralelo, revisar sus cambios y gestionar PR. Usa el mismo motor que VS Code y GitHub Copilot CLI. Es útil cuando tienes varias tareas delegadas a la vez.

## Puntos clave

- Un Issue bien escrito es la mejor inversión antes de delegar.
- El agente propone, tú decides. Los controles de la plataforma (ramas, checks, revisión) siguen aplicando.
- Comenta en el PR, no en el Issue, para corregir el rumbo del agente.

---

**Siguiente:** [Laboratorio 3](laboratorio.md)
