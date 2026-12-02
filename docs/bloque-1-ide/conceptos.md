# Bloque 1. GitHub Copilot en el IDE

> **Exposición:** 30 minutos
> **Laboratorio:** [60 minutos](laboratorio.md)

## Qué vas a aprender

- Cuándo usar los agentes integrados Ask, Plan y Agent.
- Cómo decide GitHub Copilot qué contexto enviar al modelo y cómo controlarlo.
- Qué es MCP y por qué cambia lo que un agente puede hacer.

## Dónde vive GitHub Copilot

GitHub Copilot ya no es solo autocompletado en el editor. Hoy trabaja en varias superficies que comparten la misma personalización:

| Superficie | Para qué la usas |
| --- | --- |
| VS Code y otros IDE | Explorar código, planificar e implementar con el agente a tu lado |
| GitHub Copilot CLI | Trabajar con el agente desde la terminal |
| github.com | Asignar Issues a GitHub Copilot cloud agent, revisar PR, automatizar |
| GitHub Copilot app | Dirigir varios agentes en paralelo desde una app de escritorio |

En este bloque trabajas en VS Code. Los bloques 3 y 4 pasan a github.com.

## Los agentes integrados: Ask, Plan y Agent

VS Code incluye tres agentes integrados. Se eligen en el selector de agente de la vista de chat.

| Agente | Qué hace | Modifica archivos | Úsalo cuando |
| --- | --- | --- | --- |
| **Ask** | Responde preguntas sobre el código y sobre desarrollo en general | No | Quieres entender algo antes de tocarlo |
| **Plan** | Investiga el código, aclara requisitos y propone un plan de implementación | No | La tarea es compleja o ambigua |
| **Agent** | Edita archivos, ejecuta comandos y se corrige hasta terminar | Sí | Ya sabes qué quieres y cómo verificarlo |

El flujo recomendado para un cambio no trivial es: **entender con Ask, planificar con Plan, implementar con Agent y revisar tú el resultado.**

> [!NOTE]
> **Harness.** El harness es el motor que coordina el agente: maneja la sesión, el contexto y las herramientas. Desde noviembre de 2026, el harness de GitHub Copilot es el predeterminado en VS Code y comparte motor con GitHub Copilot CLI y la GitHub Copilot app. El harness Local está deprecado y se elimina en febrero de 2027. Para este taller usa el predeterminado, salvo donde un laboratorio indique otra cosa.

## Contexto: lo que el modelo ve

El modelo solo conoce lo que GitHub Copilot le envía en cada petición. La calidad de la respuesta depende más del contexto que del modelo.

**Contexto implícito:** el archivo abierto, la selección y la conversación actual.

**Contexto explícito:** lo agregas tú escribiendo `#` en el chat.

| Referencia | Qué agrega |
| --- | --- |
| `#file` | Un archivo específico |
| `#codebase` | Búsqueda en todo el repositorio |
| `#terminalSelection` | Lo que seleccionaste en la terminal |
| Imágenes | Capturas de pantalla o diagramas arrastrados al chat |

**Un buen prompt para un agente tiene tres partes:**

1. **Objetivo:** qué quieres lograr.
2. **Restricciones:** qué reglas debe respetar y qué no debe tocar.
3. **Verificación:** cómo sabe el agente que terminó (por ejemplo, "las pruebas pasan").

## Revisar lo que hace el agente

El agente propone cambios, pero la responsabilidad del código es tuya.

- Revisa cada archivo modificado antes de aceptarlo (**Keep** o **Undo**).
- Lee los comandos de terminal antes de aprobarlos.
- Si el agente toma un mal camino, detenlo y redirígelo. Es más barato que dejarlo terminar.

## Modelos y costo

El selector de modelo permite elegir entre varios modelos. Desde junio de 2026, GitHub Copilot usa facturación por consumo con AI credits: los modelos más capaces consumen más créditos por petición. Usa un modelo rápido para preguntas simples y uno más capaz para planes o cambios grandes.

## MCP: darle herramientas al agente

**Model Context Protocol (MCP)** es un estándar abierto para conectar agentes con herramientas y datos externos. Un servidor MCP expone herramientas (por ejemplo, "crear un Issue") que el agente puede invocar.

```mermaid
flowchart LR
    A[Agente de GitHub Copilot<br/>en VS Code] -- invoca herramienta --> B[Servidor MCP<br/>de GitHub]
    B -- API --> C[(Issues, PR,<br/>repositorios)]
    C -- resultado --> B
    B -- resultado --> A
```

Con el servidor MCP de GitHub, el agente puede leer y crear Issues, revisar PR o consultar repositorios sin que salgas del editor.

> [!WARNING]
> Un servidor MCP amplía lo que el agente puede hacer, y eso incluye acciones de escritura. Revisa cada invocación de herramienta antes de aprobarla y conecta solo servidores de fuentes confiables. En una organización, los administradores pueden restringir qué servidores MCP se permiten.

## Puntos clave

- Ask para entender, Plan para decidir y Agent para ejecutar.
- El contexto que das determina el resultado. Di objetivo, restricciones y verificación.
- Revisar el trabajo del agente no es opcional.
- MCP conecta al agente con sistemas externos y requiere el mismo cuidado que cualquier integración.

---

**Siguiente:** [Laboratorio 1](laboratorio.md)
