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
