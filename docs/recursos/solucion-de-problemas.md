# Solución de problemas

## Ambiente

| Síntoma | Causa probable | Solución |
| --- | --- | --- |
| No puedo crear un codespace | Codespaces no está habilitado para la organización o el presupuesto está en cero | Avisa al facilitador. Un administrador debe habilitar Codespaces y asignar presupuesto |
| `dotnet` no se reconoce | El codespace no terminó la configuración | Espera a que termine `postCreateCommand` o reconstruye con **Codespaces: Rebuild Container** |
| `dotnet test` falla al restaurar | Sin acceso a NuGet desde la red | Revisa el proxy o firewall. Prueba `dotnet restore src/Contoso.Maintenance.slnx` y lee el error |
| `gh aw` no existe | La extensión no se instaló | Ejecuta `gh extension install github/gh-aw` |
| El puerto 5080 está ocupado | Una instancia anterior de la API sigue corriendo | Detén la terminal anterior con `Ctrl+C` o ejecuta `pkill -f Contoso.Maintenance.Api` |

## GitHub Copilot en VS Code

| Síntoma | Causa probable | Solución |
| --- | --- | --- |
| GitHub Copilot no responde | Sesión no iniciada o sin licencia | Inicia sesión desde el ícono de cuentas. Confirma con el facilitador que tienes licencia |
| No veo Plan en el selector de agente | Versión de VS Code o harness distinto | Actualiza VS Code. Con el harness de GitHub Copilot, usa `/plan` en el chat |
| No se aplican las instructions | La sesión empezó antes de crear el archivo | Abre una sesión nueva. Revisa que el archivo esté en `.github/copilot-instructions.md` |
| `/nuevo-endpoint` no aparece | La sesión empezó antes de crear la skill, o el archivo está mal ubicado | Abre una sesión nueva. Revisa que exista `.github/skills/nuevo-endpoint/SKILL.md` y que `name` coincida con la carpeta |
| Un prompt file (`.prompt.md`) no aparece con `/` | El harness de GitHub Copilot no carga prompt files | Conviértelo a skill en **Chat: Open Customizations** > **Migrations**. Revisa después el agente, modelo y herramientas, porque la conversión no los conserva |
| El servidor MCP no aparece | El archivo de configuración tiene el formato anterior | Usa `.mcp.json` en la raíz con la clave `mcpServers`. `.vscode/mcp.json` con `servers` es del harness Local |
| El agente `testing` no aparece | Error en el frontmatter o ubicación incorrecta | Revisa que el archivo esté en `.github/agents/` y que tenga `description` |
| El servidor MCP no inicia | Falta autorización o la política de la organización lo bloquea | Selecciona **Start** en el servidor y autoriza. Si sigue fallando, pregunta al facilitador por la política de MCP |

## GitHub Copilot cloud agent

| Síntoma | Causa probable | Solución |
| --- | --- | --- |
| No aparece **Copilot** en Assignees | La política de cloud agent no está habilitada | Avisa al facilitador |
| El agente no reacciona al Issue | Demora normal o falta de AI credits | Espera dos minutos. Revisa la pestaña **Agents** del repositorio |
| El agente no puede compilar | `copilot-setup-steps.yml` no está en `main` o falla | Revisa que el archivo exista en `main` y que el workflow pase al ejecutarlo a mano |
| El CI del PR no corre | Los workflows de PR del agente esperan aprobación | Selecciona **Approve and run workflows** en el PR |
| No aparece mi custom agent al asignar | El archivo no está en la rama predeterminada | Haz merge o push de `.github/agents/` a `main` |
| El agente ignora mi comentario | Comentaste en el Issue | Comenta en el Pull Request y menciona `@copilot` |

## GitHub Copilot CLI

| Síntoma | Causa probable | Solución |
| --- | --- | --- |
| `copilot` no se reconoce | La CLI no está instalada | Ejecuta `npm install -g @github/copilot` |
| La CLI no permite iniciar sesión | La política de GitHub Copilot CLI no está habilitada en la organización | Avisa al facilitador |
| `/security-review` no existe | El modo experimental está apagado | Inicia con `copilot --experimental` o ejecuta `/experimental` dentro de la sesión |
| `/fleet` edita el mismo archivo desde varios subagentes | El prompt no separó los archivos por tarea | Declara en el prompt qué archivo toca cada tarea |
| `/skills` no muestra mis skills | La CLI se inició fuera de la raíz del repositorio | Sal con `/exit` y vuelve a iniciar `copilot` desde la raíz |

## Automatización

| Síntoma | Causa probable | Solución |
| --- | --- | --- |
| No veo **Automations** en la pestaña Agents | Función en preview no habilitada | Avisa al facilitador. Puede requerir habilitar previews en la organización |
| La automatización no se ejecuta | Disparador mal configurado o límite de costo alcanzado | Revisa el historial de ejecuciones y el límite de AI credits |
| `gh aw compile` falla | Error en el frontmatter | Lee el mensaje: indica el campo y la línea. Revisa la indentación YAML |
| El workflow agéntico falla al autenticar el motor | Falta la política de facturación de GitHub Copilot CLI o el secreto | En una organización, confirma la política y `copilot-requests: write`. En un repositorio personal, crea el secreto `COPILOT_GITHUB_TOKEN` |

---

**Volver al [índice](../README.md)**
