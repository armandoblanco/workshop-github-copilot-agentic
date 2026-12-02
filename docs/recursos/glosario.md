# Glosario

| Término | Definición |
| --- | --- |
| **AGENTS.md** | Archivo en formato abierto con instrucciones para agentes de código. Lo leen GitHub Copilot y otros agentes |
| **AI credits** | Unidad de consumo de GitHub Copilot desde junio de 2026. Los modelos más capaces consumen más por petición |
| **Agente Agent** | Agente integrado de VS Code que edita archivos, ejecuta comandos y se corrige hasta terminar |
| **Agente Ask** | Agente integrado que responde preguntas sin modificar archivos |
| **Agente Plan** | Agente integrado que investiga y propone un plan antes de cambiar código |
| **Custom agent** | Agente especializado definido en `.github/agents/*.agent.md`, con instrucciones y herramientas propias |
| **Custom instructions** | Reglas para GitHub Copilot en `.github/copilot-instructions.md` o `.github/instructions/*.instructions.md` |
| **GitHub Agentic Workflows** | Extensión `gh aw` para escribir workflows en Markdown que ejecutan un agente dentro de GitHub Actions |
| **GitHub Copilot app** | Aplicación de escritorio para dirigir varios agentes en paralelo y gestionar sus PR |
| **GitHub Copilot Automations** | Tareas de GitHub Copilot cloud agent que se disparan por horario, evento, comentario o API |
| **GitHub Copilot cloud agent** | Agente que trabaja en segundo plano en GitHub sobre un Issue o tarea y entrega un Pull Request. Antes se llamaba coding agent |
| **GitHub Copilot code review** | Revisión de Pull Requests hecha por GitHub Copilot, configurable con instructions y skills |
| **Harness** | Motor que coordina la sesión del agente: contexto, herramientas y cambios |
| **MCP** | Model Context Protocol. Estándar abierto para conectar agentes con herramientas y datos externos |
| **Prompt file** | Formato heredado de prompt guardado en `.github/prompts/*.prompt.md`. En VS Code solo funciona en el harness Local, deprecado. Se reemplaza con una skill invocable |
| **Skill invocable** | Skill con `disable-model-invocation: true` que solo se ejecuta cuando la invocas con `/nombre` |
| **Safe outputs** | En GitHub Agentic Workflows, la lista de escrituras permitidas, ejecutadas en un paso separado del agente |
| **Skill** | Carpeta con `SKILL.md` y recursos opcionales que el agente carga solo cuando es relevante |

---

**Volver al [índice](../README.md)**
