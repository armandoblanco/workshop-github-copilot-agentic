# Laboratorio 4. Agentes que trabajan solos

> **Duración:** 60 minutos
> **Conceptos:** [Bloque 4](conceptos.md)
> **Resultado:** una automatización que clasifica Issues nuevos y un workflow agéntico que publica un reporte diario del repositorio.

## Objetivos

Al terminar este laboratorio vas a poder:

- Crear una GitHub Copilot Automation disparada por un evento.
- Limitar las herramientas y el costo de una automatización.
- Crear, compilar y ejecutar un GitHub Agentic Workflow.
- Explicar el papel de `safe-outputs` en la seguridad del workflow.

> [!WARNING]
> GitHub Copilot Automations y GitHub Agentic Workflows están en **preview**. Si la interfaz no coincide con estas instrucciones, busca la opción equivalente y avísale al facilitador.

## Antes de empezar

- [ ] Terminaste el [laboratorio 3](../bloque-3-issue-a-pr/laboratorio.md).
- [ ] `gh aw version` funciona en tu terminal. Si no, ejecuta `gh extension install github/gh-aw`.

---

## Parte A. Triage automático de Issues (30 minutos)

### Paso A1. Crea las etiquetas

La automatización necesita etiquetas existentes. Créalas desde la terminal:

```bash
gh label create "bug" --color d73a4a --description "Algo no funciona" --force
gh label create "enhancement" --color a2eeef --description "Funcionalidad nueva" --force
gh label create "documentation" --color 0075ca --description "Documentación" --force
gh label create "needs-info" --color fbca04 --description "Falta información" --force
gh label create "prioridad-alta" --color b60205 --description "Atender primero" --force
```

### Paso A2. Crea la automatización

1. En tu repositorio en github.com, abre la pestaña **Agents**.
2. En el panel lateral, selecciona **Automations** > **Create new**.
3. Configúrala así:

   | Campo | Valor |
   | --- | --- |
   | Nombre | `Triage de Issues` |
   | Disparador | Cuando se abre un Issue |
   | Herramientas | Actualizar etiquetas del Issue, agregar comentario |
   | Límite de costo | El mínimo que ofrezca la interfaz por ejecución |

4. En el campo del prompt, pega:

   ```text
   Eres el responsable de triage del repositorio de la API de
   órdenes de mantenimiento de Contoso Energía.

   Cuando se abre un Issue:
   1. Clasifícalo con una sola etiqueta de tipo: bug,
      enhancement o documentation.
   2. Si describe un riesgo de seguridad o una falla que
      impide cerrar órdenes, agrega prioridad-alta.
   3. Si no tiene criterios de aceptación verificables,
      agrega needs-info y comenta qué información falta,
      en español y en no más de tres líneas.
   4. No cierres, no asignes y no edites el texto del Issue.

   Usa solo las etiquetas que ya existen en el repositorio.
   ```

5. Guarda la automatización.

> [!NOTE]
> Fíjate que el prompt dice qué **no** debe hacer el agente. Combinado con una lista corta de herramientas, eso limita el alcance de lo que puede salir mal.

### Paso A3. Prueba la automatización

1. Crea un Issue **sin plantilla** (**New issue** > **Blank issue**) con este contenido:

   **Título:**

   ```text
   El sistema está lento
   ```

   **Cuerpo:**

   ```text
   A veces la API tarda mucho. Revisar.
   ```

2. Espera uno o dos minutos y recarga el Issue.

**Resultado esperado:** el Issue tiene una etiqueta de tipo, la etiqueta `needs-info` y un comentario que pide los datos que faltan (qué endpoint, cuánto tarda, cuándo pasa).

3. Crea un segundo Issue, bien especificado:

   **Título:**

   ```text
   Error 500 al cerrar una orden sin descripción
   ```

   **Cuerpo:**

   ```text
   Pasos: crear una orden sin descripción y enviar
   PATCH /api/work-orders/{id}/status con status Closed.
   Resultado: 500. Esperado: 200.
   Criterio de aceptación: cerrar una orden sin descripción
   responde 200 y registra ClosedAt.
   ```

**Resultado esperado:** etiquetas `bug` y `prioridad-alta`, sin `needs-info`.

4. Revisa el historial de ejecuciones de la automatización en **Agents** > **Automations** y abre una ejecución para ver qué decidió el agente.

> [!TIP]
> El segundo Issue describe un error que probablemente no existe en la API. La automatización lo clasificó a partir del texto, porque se le pidió clasificar, no reproducir. Clasificar no es validar: alguien todavía tiene que confirmar el error antes de trabajar en él.

✅ **Punto de control:** los dos Issues quedaron clasificados de forma distinta según la calidad de su descripción.

---

## Parte B. Reporte diario con GitHub Agentic Workflows (30 minutos)

> [!NOTE]
> Si el facilitador indica que esta parte es una demostración, síguela en pantalla y repite los pasos después del taller.

### Paso B1. Inicializa el repositorio

```bash
gh aw init
```

Este comando agrega skills, instructions y un custom agent para que GitHub Copilot te ayude a escribir workflows agénticos. Revisa con `git status` qué archivos creó.

### Paso B2. Crea el workflow

Crea el archivo `.github/workflows/reporte-diario.md`:

````markdown
---
on:
  workflow_dispatch:
  schedule:
    - cron: "0 12 * * 1-5"

permissions:
  contents: read
  issues: read
  pull-requests: read
  copilot-requests: write

engine: copilot

network: defaults

tools:
  github:
    toolsets: [issues, pull_requests]

safe-outputs:
  create-issue:
---

# Reporte diario de mantenimiento del repositorio

Revisa la actividad de las últimas 24 horas en este repositorio.

Crea un Issue con el título "Reporte diario" seguido de la fecha de hoy.
El Issue debe incluir:

1. Issues abiertos y cerrados en las últimas 24 horas.
2. Pull requests abiertos, indicando cuáles creó GitHub Copilot
   y cuáles esperan revisión.
3. Issues con la etiqueta `bug` que llevan más de 3 días abiertos.
4. Dos o tres recomendaciones concretas para el equipo.

Escribe en español, en forma breve, con listas.
No inventes datos: si una sección no tiene elementos, dilo.
````

> [!TIP]
> **Atajo:**
>
> ```bash
> cp docs/soluciones/bloque-4/github/workflows/reporte-diario.md .github/workflows/
> ```

**Lee el frontmatter antes de seguir:**

- `permissions` es de solo lectura, salvo `copilot-requests: write`, que permite cobrar el uso de GitHub Copilot a la organización.
- La única escritura permitida es `create-issue`, declarada en `safe-outputs`.
- `schedule` lo ejecuta de lunes a viernes a las 12:00 UTC. `workflow_dispatch` permite ejecutarlo a mano.

### Paso B3. Compila

```bash
gh aw compile
```

**Resultado esperado:** se genera `.github/workflows/reporte-diario.lock.yml`. Ábrelo para ver todo lo que el compilador agrega: es un workflow de GitHub Actions con varios jobs y controles de seguridad.

> [!IMPORTANT]
> Edita siempre el archivo `.md`, nunca el `.lock.yml`. Después de cada cambio en el `.md`, vuelve a ejecutar `gh aw compile`.

### Paso B4. Sube los cambios y ejecuta

```bash
git add .
git commit -m "feat: reporte diario con GitHub Agentic Workflows"
git push
gh aw run reporte-diario
```

También puedes ejecutarlo desde la pestaña **Actions** de tu repositorio.

> [!NOTE]
> **Autenticación del motor.** En repositorios de una organización, el workflow usa `copilot-requests: write` y requiere que la organización tenga habilitada la política de facturación de GitHub Copilot CLI. En un repositorio personal, en cambio, se necesita un secreto `COPILOT_GITHUB_TOKEN` con un token de acceso personal de grano fino.

### Paso B5. Revisa el resultado

1. En **Actions**, abre la ejecución y revisa los jobs: el agente corre en uno y la creación del Issue en otro.
2. En **Issues**, abre el Issue "Reporte diario".

**Resultado esperado:** un resumen con los Issues y PR de los laboratorios anteriores, incluidos los PR de GitHub Copilot.

✅ **Punto de control:** el reporte existe y el agente no tuvo permisos de escritura directa en ningún momento.

---

## Lista de verificación

- [ ] Creé una automatización con herramientas y costo limitados.
- [ ] La automatización clasificó Issues de distinta calidad de forma distinta.
- [ ] Creé, compilé y ejecuté un workflow agéntico.
- [ ] Puedo explicar qué hace `safe-outputs` y por qué importa.

## Retos opcionales

1. Crea una segunda automatización que se dispare con un comentario `/resumen` en un PR y responda con un resumen de los cambios.
2. Modifica el workflow para que, además de crear el Issue, agregue la etiqueta `documentation`. Pista: revisa qué otras salidas admite `safe-outputs`.
3. Pide a GitHub Copilot, con el custom agent que instaló `gh aw init`, que escriba un workflow agéntico que revise cada PR nuevo y comente si falta actualizar el archivo `.http`.

## Para reflexionar

- ¿Qué tareas repetitivas de tu equipo encajan en una automatización y cuáles deben quedarse en GitHub Actions?
- ¿Qué límites de costo y permisos pondrías antes de habilitar esto en producción?

---

**Anterior:** [Conceptos del bloque 4](conceptos.md) | **Siguiente:** [Cierre del día 1](../05-cierre.md)
