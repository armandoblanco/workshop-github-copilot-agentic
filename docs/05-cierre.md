# Cierre del día 1

> **Duración:** 30 minutos de recorrido completo y 30 minutos de preparación de la hackathon

## El recorrido completo

En un solo día usaste GitHub Copilot en todo el ciclo de un cambio. Este es el flujo que puedes repetir en tu equipo:

```mermaid
flowchart LR
    A[Issue nuevo] --> B[Automation:<br/>clasifica y etiqueta]
    B --> C[Project:<br/>prioriza]
    C --> D[Asignar a<br/>GitHub Copilot]
    D --> E[Cloud agent:<br/>implementa y prueba]
    E --> F[PR + CI]
    F --> G[GitHub Copilot<br/>code review]
    G --> H[Revisión humana<br/>y merge]
    H --> I[Agentic Workflow:<br/>reporte diario]
```

Todo el flujo se apoya en lo que configuraste en el bloque 2: instructions, AGENTS.md, custom agents y skills. Esa configuración es la que hace que el agente trabaje con las reglas de tu equipo.

## Lo que aprendiste

| Bloque | Capacidad | Archivo o lugar |
| --- | --- | --- |
| 1 | Entender, planificar e implementar con Ask, Plan y Agent | Chat de VS Code |
| 1 | Conectar herramientas externas | `.mcp.json` |
| 2 | Enseñar convenciones al agente | `.github/copilot-instructions.md`, `AGENTS.md` |
| 2 | Reglas por tipo de archivo | `.github/instructions/*.instructions.md` |
| 2 | Tareas repetibles con `/nombre` | `.github/skills/*/SKILL.md` con `disable-model-invocation: true` |
| 2 | Roles especializados | `.github/agents/*.agent.md` |
| 2 | Conocimiento del dominio | `.github/skills/*/SKILL.md` |
| 3 | Delegar trabajo en segundo plano | Issues, Projects, GitHub Copilot cloud agent |
| 3 | Revisión asistida | GitHub Copilot code review |
| 4 | Automatizar tareas de juicio | GitHub Copilot Automations |
| 4 | Automatización agéntica versionada | GitHub Agentic Workflows |

## Gobierno: lo que no cambia

Los agentes cambian quién escribe el código, no quién responde por él:

- Toda contribución de un agente entra por Pull Request.
- Las reglas de protección de rama, los checks obligatorios y CODEOWNERS aplican igual.
- Los archivos de personalización son código: se revisan en PR y tienen responsables.
- Las automatizaciones tienen límites de permisos, herramientas y AI credits.

## Preparación de la hackathon

Mañana aplicarás todo esto en equipo. Antes de irte:

1. Conforma tu equipo con el facilitador. Se recomienda al menos un arquitecto por equipo.
2. Recibe el reto asignado y su repositorio inicial.
3. Revisa el reto esta noche y piensa qué custom agents y skills necesitarás.

**Criterios de evaluación de la hackathon:**

| Criterio | Peso |
| --- | --- |
| Uso de GitHub Copilot y agentes | 30 % |
| Funcionalidad según criterios de aceptación | 25 % |
| CI/CD funcionando | 15 % |
| Calidad y seguridad | 15 % |
| Demo de 5 minutos | 15 % |

## Para seguir aprendiendo

- Ruta [GitHub Copilot Fundamentals Part 2](https://learn.microsoft.com/training/paths/gh-copilot-2/) en Microsoft Learn.
- Examen de certificación [GH-300: GitHub Copilot](https://learn.microsoft.com/credentials/certifications/resources/study-guides/gh-300).
- [Referencias](recursos/referencias.md) de este taller.

---

**Anterior:** [Laboratorio 4](bloque-4-automatizacion/laboratorio.md) | **Inicio:** [Índice](README.md)
