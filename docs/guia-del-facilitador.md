# Guía del facilitador

Material de apoyo para quien imparte el taller. Los participantes no necesitan leerlo.

## Agenda del día 1

| Horario | Bloque | Tipo | Material |
| --- | --- | --- | --- |
| 08:00 a 08:20 | Apertura | Exposición | [README](../README.md) |
| 08:20 a 08:50 | Bloque 1. GitHub Copilot en el IDE | Exposición | [Conceptos](bloque-1-ide/conceptos.md) |
| 08:50 a 09:50 | Laboratorio 1 | Práctica | [Laboratorio](bloque-1-ide/laboratorio.md) |
| 09:50 a 10:05 | Receso | | |
| 10:05 a 10:35 | Bloque 2. Personalizar GitHub Copilot | Exposición | [Conceptos](bloque-2-personalizacion/conceptos.md) |
| 10:35 a 11:35 | Laboratorio 2 | Práctica | [Laboratorio](bloque-2-personalizacion/laboratorio.md) |
| 11:35 a 12:00 | Puesta en común | Discusión | |
| 12:00 a 13:00 | Almuerzo | | |
| 13:00 a 13:30 | Bloque 3. De Issue a Pull Request | Exposición | [Conceptos](bloque-3-issue-a-pr/conceptos.md) |
| 13:30 a 14:30 | Laboratorio 3 | Práctica | [Laboratorio](bloque-3-issue-a-pr/laboratorio.md) |
| 14:30 a 14:45 | Receso | | |
| 14:45 a 15:15 | Bloque 4. Automatizar con agentes | Exposición | [Conceptos](bloque-4-automatizacion/conceptos.md) |
| 15:15 a 16:15 | Laboratorio 4 | Práctica | [Laboratorio](bloque-4-automatizacion/laboratorio.md) |
| 16:15 a 16:45 | Recorrido completo y gobierno | Exposición y demo | [Cierre](05-cierre.md) |
| 16:45 a 17:15 | Preparación de la hackathon | Organización | [Cierre](05-cierre.md#preparación-de-la-hackathon) |

## Preparación (una semana antes)

### Organización y licencias

- [ ] Organización dedicada al taller dentro del enterprise del cliente.
- [ ] Participantes y facilitadores como miembros. Los facilitadores con rol de owner.
- [ ] Licencia de GitHub Copilot Business o Enterprise para cada participante.
- [ ] Este repositorio en la organización y marcado como **Template repository** (Settings > General).

### Políticas de GitHub Copilot

- [ ] GitHub Copilot en el IDE y GitHub Copilot Chat.
- [ ] Servidores MCP permitidos, incluido el de GitHub.
- [ ] GitHub Copilot cloud agent.
- [ ] GitHub Copilot code review.
- [ ] Funciones en preview (GitHub Copilot Automations).
- [ ] GitHub Copilot CLI y su política de facturación (para GitHub Agentic Workflows).
- [ ] GitHub Copilot app.
- [ ] Modelos habilitados según el presupuesto.

### Costos

- [ ] Presupuesto de AI credits para la organización, con detención al alcanzar el límite.
- [ ] Presupuesto por usuario, para que nadie consuma el cupo del grupo.
- [ ] Minutos de GitHub Actions disponibles: cloud agent, code review y Agentic Workflows corren ahí.
- [ ] GitHub Codespaces habilitado, facturado a la organización y con presupuesto mayor a cero.

### Validación técnica

- [ ] Recorre los cuatro laboratorios completos con una cuenta de participante, en la organización real y desde la red del cliente.
- [ ] Prueba técnica de 30 minutos con 2 o 3 participantes al menos dos días antes.
- [ ] Confirma que el proxy no bloquea github.com, los dominios de GitHub Copilot, Codespaces ni NuGet.

## Durante el taller

### Consejos por laboratorio

**Laboratorio 1.** El momento clave es la Parte B: insiste en que revisen y refinen el plan antes de implementar. Si alguien salta directo a Agent, pregúntale qué casos límite cubre su implementación.

**Laboratorio 2.** El Paso 1 (línea base) es el que convence. Pide a dos o tres personas que compartan su tabla antes y después. El hallazgo del defecto por el agente `testing` conecta con el laboratorio 3: asegúrate de que todos guarden el borrador de Issue.

**Laboratorio 3.** GitHub Copilot cloud agent tarda de 5 a 15 minutos por tarea. Por eso el laboratorio pide asignar el Issue A antes de crear el Project. Usa la espera para mostrar el registro de una sesión en pantalla.

**Laboratorio 4.** Si las previews no están habilitadas o fallan, haz la Parte A como demostración desde tu cuenta y deja la Parte B como demostración guiada.

### El defecto intencional

El repositorio tiene un defecto a propósito en `WorkOrderService.IsValidTransition`: desde `Closed` permite pasar a `InProgress` y `OnHold`, cuando `Closed` debería ser un estado final. Las pruebas originales no lo detectan porque no cubren esa transición.

- En el laboratorio 1, no lo reveles aunque alguien lo note.
- En el laboratorio 2, el agente `testing` lo encuentra a partir de la regla documentada en la skill.
- En el laboratorio 3, GitHub Copilot cloud agent lo corrige a partir del Issue.

### Planes de contingencia

| Situación | Plan |
| --- | --- |
| Codespaces no disponible | Trabajo local con VS Code, .NET 10 y GitHub CLI ([preparación](00-preparacion.md#alternativa-trabajar-en-local)) |
| GitHub Copilot cloud agent no disponible | Muestra un PR del agente preparado con anticipación en tu repositorio |
| Automations no visible | Demostración desde la cuenta del facilitador |
| `gh aw` bloqueado por la red | Demostración del archivo `.md` y su `.lock.yml` ya compilados |
| Un participante muy atrasado | Usa los atajos `cp` de [docs/soluciones](soluciones/README.md) |

## Preguntas frecuentes

**¿Las instructions garantizan que el agente siga las reglas?**
No. Aumentan la probabilidad. El control real sigue siendo la revisión, las pruebas y los checks obligatorios.

**¿El agente puede hacer push a `main`?**
No. GitHub Copilot cloud agent trabaja en ramas `copilot/*` y entrega un PR. Las protecciones de rama aplican igual.

**¿Cuánto cuesta?**
Depende del modelo y del número de peticiones. Cada automatización se cobra a quien la crea. Muestra la página de facturación de la organización al final del día.

---

**Volver al [índice](README.md)**
