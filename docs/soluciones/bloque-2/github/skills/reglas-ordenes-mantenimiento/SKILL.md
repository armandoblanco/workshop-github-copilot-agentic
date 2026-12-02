---
name: reglas-ordenes-mantenimiento
description: Reglas de negocio de las órdenes de mantenimiento de Contoso Energía (estados, transiciones, fechas y validaciones). Úsala al escribir, revisar o probar código que crea o cambia órdenes de mantenimiento.
---

# Reglas de negocio de órdenes de mantenimiento

## Estados y transiciones

| Estado actual | Puede pasar a |
| --- | --- |
| `Open` | `InProgress`, `OnHold`, `Closed` |
| `InProgress` | `OnHold`, `Closed` |
| `OnHold` | `InProgress`, `Closed` |
| `Closed` | Ninguno. Es un estado final |

- Pasar al mismo estado en el que ya está la orden es un conflicto (HTTP 409).
- Una transición no permitida es un conflicto (HTTP 409).
- Al pasar a `Closed` se registra `ClosedAt` con la fecha del `TimeProvider`.

## Creación

- El título es obligatorio y tiene como máximo 120 caracteres.
- El equipo debe existir. Si no existe, la respuesta es HTTP 404.
- La fecha programada no puede ser anterior a la fecha actual.
- Toda orden nueva nace en estado `Open`.

## Órdenes vencidas

Una orden está vencida si su fecha programada es anterior a hoy
y su estado no es `Closed`.

## Prioridades

`Critical` > `High` > `Medium` > `Low`.
Cuando se listan órdenes vencidas, se ordenan por prioridad descendente
y luego por fecha programada ascendente.
