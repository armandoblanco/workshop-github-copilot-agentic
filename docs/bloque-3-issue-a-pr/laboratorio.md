# Laboratorio 3. Delegar trabajo a GitHub Copilot

> **Duración:** 60 minutos
> **Conceptos:** [Bloque 3](conceptos.md)
> **Resultado:** dos Issues resueltos por GitHub Copilot cloud agent, revisados con GitHub Copilot code review y con merge a `main`.

## Objetivos

Al terminar este laboratorio vas a poder:

- Escribir Issues que funcionen como especificación.
- Organizar el trabajo en un GitHub Project.
- Asignar Issues a GitHub Copilot cloud agent, con y sin custom agent.
- Dirigir al agente desde el Pull Request.
- Usar GitHub Copilot code review antes del merge.

## Antes de empezar

- [ ] Terminaste el [laboratorio 2](../bloque-2-personalizacion/laboratorio.md) y subiste todo a `main`.
- [ ] En tu repositorio existen `.github/agents/testing.agent.md` y `.github/workflows/copilot-setup-steps.yml`.
- [ ] Tienes a mano el borrador de Issue que entregó el agente `testing`.

> [!NOTE]
> GitHub Copilot cloud agent tarda varios minutos en cada tarea. Este laboratorio está ordenado para que trabajes en paralelo: mientras el agente resuelve un Issue, tú preparas el siguiente.

---

## Paso 1. Crea los Issues (10 minutos)

En tu repositorio, ve a **Issues** > **New issue** y usa las plantillas.

### Issue A. Bug de transiciones (plantilla **Bug**)

Usa el borrador del agente `testing`. Si no lo tienes, usa este contenido:

**Título:**

```text
Una orden cerrada puede cambiar de estado
```

**Comportamiento actual:**

```text
PATCH /api/work-orders/{id}/status permite pasar una orden
en estado Closed a InProgress u OnHold. La orden queda
abierta y conserva el valor de ClosedAt.
```

**Comportamiento esperado:**

```text
Closed es un estado final. Cualquier intento de cambiarlo
responde 409 Conflict y la orden no se modifica.
```

**Criterios de aceptación:**

```text
- [ ] IsValidTransition devuelve false para cualquier
      transición desde Closed.
- [ ] PATCH sobre una orden cerrada responde 409.
- [ ] Las pruebas marcadas con Skip por este defecto se
      reactivan y pasan.
- [ ] Todas las pruebas pasan.
```

### Issue B. Validación de fecha (plantilla **Bug**)

**Título:**

```text
Se pueden crear órdenes con fecha programada en el pasado
```

**Comportamiento actual:**

```text
POST /api/work-orders acepta una fecha programada anterior
a hoy y crea la orden.
```

**Comportamiento esperado:**

```text
Si la fecha programada es anterior a hoy, la API responde
400 con un mensaje en español y no crea la orden.
La fecha de hoy se obtiene de TimeProvider.
```

**Criterios de aceptación:**

```text
- [ ] Fecha anterior a hoy: responde 400 con mensaje claro.
- [ ] Fecha igual a hoy: la orden se crea.
- [ ] Pruebas para los dos casos anteriores.
- [ ] Todas las pruebas pasan.
```

### Issue C. Resumen por equipo (plantilla **Funcionalidad**)

**Título:**

```text
Resumen de mantenimiento por equipo
```

**Necesidad:**

```text
Los supervisores necesitan ver de un vistazo el estado de
mantenimiento de un equipo antes de ir a campo.
```

**Alcance:**

```text
Incluye: GET /api/equipment/{id}/summary con el total de
órdenes por estado y la cantidad de órdenes vencidas.
No incluye: cambios en el modelo de datos ni paginación.
```

**Criterios de aceptación:**

```text
- [ ] Devuelve conteos por estado (Open, InProgress,
      OnHold, Closed) y la cantidad de órdenes vencidas.
- [ ] Equipo inexistente: responde 404.
- [ ] La lógica está en un servicio, no en el endpoint.
- [ ] Pruebas del servicio para un equipo con órdenes y
      uno sin órdenes.
```

✅ **Punto de control:** tienes tres Issues abiertos (A, B y C).

---

## Paso 2. Asigna el Issue A a GitHub Copilot (5 minutos)

Empieza por aquí para que el agente trabaje mientras haces lo demás.

1. Abre el Issue A.
2. En **Assignees**, selecciona **Copilot**.
3. En el diálogo que aparece, deja el agente predeterminado y confirma.

**Resultado esperado:** en menos de un minuto aparece una reacción 👀 en el Issue y, poco después, un Pull Request en borrador vinculado al Issue.

---

## Paso 3. Organiza el trabajo en un Project (10 minutos)

1. En la organización del taller, ve a **Projects** > **New project**.
2. Elige la plantilla **Board** y nómbralo `Mantenimiento - <tu-usuario>`.
3. Agrega tus tres Issues: en la última columna, selecciona **+ Add item**, escribe `#` y elige cada Issue.
4. Crea un campo de prioridad: **+** (nuevo campo) > tipo **Single select** > nombre `Prioridad` > opciones `Alta`, `Media`, `Baja`.
5. Asigna prioridad: A = Alta, B = Media, C = Baja.

### Paso 3.1 Asigna el Issue B desde el tablero

1. En el tablero, abre el Issue B.
2. Asígnalo a **Copilot** desde el panel lateral, con el agente predeterminado.

✅ **Punto de control:** el tablero muestra tres Issues con prioridad, y dos de ellos asignados a GitHub Copilot.

---

## Paso 4. Sigue la sesión del agente (5 minutos)

1. Abre el Pull Request que creó el agente para el Issue A.
2. Selecciona **View session** para ver el registro de lo que hace: qué archivos leyó, qué comandos ejecutó y qué decidió.
3. Revisa el estado de la sesión también desde el tablero del Project.

**Qué observar:**

- ¿Leyó `AGENTS.md` y las instructions?
- ¿Ejecutó `dotnet test`?
- ¿Usó la skill `reglas-ordenes-mantenimiento`?

---

## Paso 5. Dirige al agente desde el PR (10 minutos)

Cuando el agente termine el Issue A y te pida revisión:

1. Revisa la pestaña **Files changed**.
2. Si los workflows no se ejecutaron, selecciona **Approve and run workflows**. Por seguridad, los workflows de los PR del agente esperan la aprobación de una persona.
3. Pide un ajuste con un comentario en el PR (no en el Issue):

   ```text
   @copilot Agrega una prueba de integración que verifique
   que PATCH /api/work-orders/{id}/status responde 409
   cuando la orden está cerrada. Usa los datos de ejemplo:
   la orden 5 está cerrada.
   ```

4. Observa cómo el agente reacciona al comentario y sube un commit nuevo.

> [!NOTE]
> Una prueba de integración HTTP requiere el paquete `Microsoft.AspNetCore.Mvc.Testing`. `AGENTS.md` dice que no agregue paquetes sin que se pida. Observa qué decide el agente. Si te pregunta o se detiene, respóndele en otro comentario si autorizas el paquete.

---

## Paso 6. Revisión con GitHub Copilot code review (10 minutos)

1. En el PR del Issue A, en **Reviewers**, selecciona **Copilot**.
2. Espera los comentarios de la revisión.
3. Para cada comentario, decide:
   - Aplicar la sugerencia con **Commit suggestion**.
   - Pedir a `@copilot` que la aplique.
   - Responder por qué no aplica y resolver la conversación.

> [!TIP]
> GitHub Copilot code review lee `copilot-instructions.md`, `AGENTS.md` y las skills de la rama del PR. Revisa si algún comentario cita tus convenciones, por ejemplo el uso de `TypedResults`.

✅ **Punto de control:** el PR tiene la revisión de GitHub Copilot y el CI en verde.

---

## Paso 7. Merge (5 minutos)

1. En el PR, selecciona **Ready for review** si sigue en borrador.
2. Revisa una última vez que se cumplan los criterios de aceptación del Issue.
3. Haz merge con **Squash and merge**.
4. Verifica que el Issue A se cerró automáticamente y que se movió en el tablero.
5. Repite los pasos 5 a 7 con el Issue B cuando el agente termine.

## Lista de verificación

- [ ] Creé tres Issues con criterios de aceptación.
- [ ] Tengo un Project con los Issues y un campo de prioridad.
- [ ] Asigné un Issue desde la página del Issue y otro desde el tablero.
- [ ] Revisé el registro de la sesión del agente.
- [ ] Dirigí al agente con un comentario `@copilot` en el PR.
- [ ] Usé GitHub Copilot code review y atendí sus comentarios.
- [ ] Hice merge de al menos un PR del agente.

## Retos opcionales

1. Asigna el Issue C a GitHub Copilot desde la **GitHub Copilot app** y compara la experiencia con github.com.
2. Crea un Issue nuevo que pida pruebas para `WorkOrderService.Create` y asígnalo con el custom agent **testing**. Revisa cómo respeta la regla de no modificar código de producción.
3. Desde la pestaña **Agents** del repositorio, inicia una tarea sin Issue: "Actualiza el archivo .http con ejemplos de todos los endpoints nuevos".
4. Crea `.github/skills/code-review/SKILL.md` con reglas de revisión propias (por ejemplo, "señala cualquier uso de `DateTime.Now`") y pide otra revisión.

## Para reflexionar

- ¿Qué Issue resolvió mejor el agente y por qué? ¿Qué tenía de distinto la especificación?
- ¿Qué controles de la plataforma te dieron confianza para hacer merge?

---

**Anterior:** [Conceptos del bloque 3](conceptos.md) | **Siguiente:** [Bloque 4. Automatizar con agentes](../bloque-4-automatizacion/conceptos.md)
