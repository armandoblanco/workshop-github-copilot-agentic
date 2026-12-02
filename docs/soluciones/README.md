# Soluciones de referencia

Copias de referencia de los archivos que se crean durante los laboratorios. Úsalas para comparar tu trabajo o para ponerte al día si vas atrasado.

> [!NOTE]
> Las carpetas se llaman `github/` (sin punto) para que sean visibles al navegar el repositorio. En tu proyecto, su contenido va en `.github/`.

## Bloque 1

| Archivo de referencia | Destino en tu repositorio |
| --- | --- |
| [bloque-1/mcp.json](bloque-1/mcp.json) | `.mcp.json` (raíz) |

## Bloque 2

| Archivo de referencia | Destino en tu repositorio |
| --- | --- |
| [bloque-2/github/copilot-instructions.md](bloque-2/github/copilot-instructions.md) | `.github/copilot-instructions.md` |
| [bloque-2/AGENTS.md](bloque-2/AGENTS.md) | `AGENTS.md` (raíz) |
| [bloque-2/github/instructions/pruebas.instructions.md](bloque-2/github/instructions/pruebas.instructions.md) | `.github/instructions/pruebas.instructions.md` |
| [bloque-2/github/skills/nuevo-endpoint/SKILL.md](bloque-2/github/skills/nuevo-endpoint/SKILL.md) | `.github/skills/nuevo-endpoint/SKILL.md` |
| [bloque-2/github/agents/testing.agent.md](bloque-2/github/agents/testing.agent.md) | `.github/agents/testing.agent.md` |
| [bloque-2/github/skills/reglas-ordenes-mantenimiento/SKILL.md](bloque-2/github/skills/reglas-ordenes-mantenimiento/SKILL.md) | `.github/skills/reglas-ordenes-mantenimiento/SKILL.md` |

Para copiar todo el bloque 2 de una vez:

```bash
mkdir -p .github
cp -r docs/soluciones/bloque-2/github/. .github/
cp docs/soluciones/bloque-2/AGENTS.md .
```

## Bloque 4

| Archivo de referencia | Destino en tu repositorio |
| --- | --- |
| [bloque-4/github/workflows/reporte-diario.md](bloque-4/github/workflows/reporte-diario.md) | `.github/workflows/reporte-diario.md` |

Después de copiarlo, ejecuta `gh aw compile`.

## Bloques 1 y 3

El código que generan los agentes en los laboratorios 1 y 3 varía en cada ejecución, por eso no hay una solución única. Lo que verifica que está bien es esto:

- `dotnet test src/Contoso.Maintenance.slnx` pasa.
- Se cumplen los criterios de aceptación del laboratorio o del Issue.

---

**Volver al [índice](../README.md)**
