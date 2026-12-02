# Laboratorio 2. Un repositorio que enseña a los agentes

> **Duración:** 60 minutos
> **Conceptos:** [Bloque 2](conceptos.md)
> **Resultado:** tu repositorio con instructions, AGENTS.md, una skill invocable, un custom agent de pruebas y una skill de reglas de negocio. Además, un defecto real encontrado por el agente.

## Objetivos

Al terminar este laboratorio vas a poder:

- Medir la diferencia entre trabajar con y sin personalización.
- Escribir instructions del repositorio, instructions por ruta y AGENTS.md.
- Crear y ejecutar una skill invocable con `/nombre`, el reemplazo de los prompt files.
- Crear un custom agent con herramientas limitadas y una skill de dominio.

## Escenario

El equipo de Contoso Energía nota que GitHub Copilot genera código que funciona pero no sigue las convenciones: a veces usa `Results` en vez de `TypedResults`, olvida las pruebas o pone lógica en los endpoints. Vas a codificar esas convenciones en el repositorio.

## Antes de empezar

- [ ] Terminaste el [laboratorio 1](../bloque-1-ide/laboratorio.md) y subiste tus cambios.
- [ ] Las pruebas pasan: `dotnet test src/Contoso.Maintenance.slnx`.

> [!TIP]
> Cada archivo de este laboratorio tiene una copia de referencia en [docs/soluciones/bloque-2](../soluciones/bloque-2/). Te conviene escribirlo o pegarlo desde esta página para leerlo con calma, pero si vas atrasado puedes copiarlo con el comando que aparece en cada paso.

---

## Paso 1. Mide la línea base sin personalización (10 minutos)

1. Abre una sesión nueva de chat con el agente **Agent**.
2. Envía este prompt:

   ```text
   Agrega un endpoint GET /api/equipment/{id}/work-orders
   que devuelva las órdenes de un equipo.
   Si el equipo no existe, responde 404.
   ```

3. Cuando termine, **no aceptes los cambios todavía**. Revísalos y completa esta tabla en un papel o en un archivo temporal:

   | Pregunta | Sí / No |
   | --- | --- |
   | ¿Usó `TypedResults`? | |
   | ¿Puso la lógica en el servicio y no en el endpoint? | |
   | ¿El mensaje de error está en español? | |
   | ¿Agregó pruebas? | |
   | ¿Ejecutó las pruebas sin que se lo pidieras? | |

4. Descarta los cambios con **Undo**, o desde la terminal:

   ```bash
   git restore .
   git clean -fd src/
   ```

---

## Paso 2. Crea las instructions del repositorio y AGENTS.md (10 minutos)

### 2.1 Instructions del repositorio

Crea el archivo `.github/copilot-instructions.md` con este contenido:

````markdown
# Instrucciones del repositorio

## Contexto

API REST de órdenes de mantenimiento de Contoso Energía.
.NET 10 con Minimal APIs y un repositorio en memoria.
El código está en `src/` y la documentación en `docs/`.

## Convenciones de código

- Los endpoints viven en `src/Contoso.Maintenance.Api/Endpoints/`,
  un archivo por recurso, agrupados con `MapGroup`.
- Las respuestas usan `TypedResults`, nunca `Results`.
- Las reglas de negocio viven en `Services/`, nunca en los endpoints.
- Los servicios devuelven `OperationResult<T>`.
  No lances excepciones para errores de negocio.
- Los errores HTTP son ProblemDetails con el mensaje en español.
- Los identificadores van en inglés y los mensajes al usuario en español.
- Para obtener la fecha usa `TimeProvider`, nunca `DateTime.Now`.

## Validación

- Todo cambio de código incluye pruebas en `src/Contoso.Maintenance.Api.Tests/`.
- Antes de terminar, ejecuta:
  - `dotnet build src/Contoso.Maintenance.slnx`
  - `dotnet test src/Contoso.Maintenance.slnx`
````

### 2.2 AGENTS.md

Crea el archivo `AGENTS.md` en la **raíz** del repositorio:

````markdown
# AGENTS.md

Guía para cualquier agente de código que trabaje en este repositorio.

## Comandos

- Restaurar: `dotnet restore src/Contoso.Maintenance.slnx`
- Compilar: `dotnet build src/Contoso.Maintenance.slnx`
- Probar: `dotnet test src/Contoso.Maintenance.slnx`
- Ejecutar la API: `dotnet run --project src/Contoso.Maintenance.Api`
  (escucha en `http://localhost:5080`)

## Estructura

- `src/Contoso.Maintenance.Api/Endpoints/`: rutas HTTP.
- `src/Contoso.Maintenance.Api/Services/`: reglas de negocio.
- `src/Contoso.Maintenance.Api/Data/`: repositorio en memoria.
- `src/Contoso.Maintenance.Api.Tests/`: pruebas xUnit.
- `docs/`: material del taller. No lo modifiques salvo que se pida.

## Reglas

- Haz cambios pequeños y enfocados en lo que pide la tarea.
- No agregues paquetes NuGet sin que se pida explícitamente.
- No modifiques archivos en `.github/workflows/` sin que se pida explícitamente.
- Un cambio está terminado cuando compila y todas las pruebas pasan.
````

> [!TIP]
> **Atajo** si vas atrasado:
>
> ```bash
> mkdir -p .github
> cp docs/soluciones/bloque-2/github/copilot-instructions.md .github/
> cp docs/soluciones/bloque-2/AGENTS.md .
> ```

---

## Paso 3. Crea instructions específicas para pruebas (5 minutos)

Crea el archivo `.github/instructions/pruebas.instructions.md`:

````markdown
---
applyTo: "src/Contoso.Maintenance.Api.Tests/**/*.cs"
---

# Convenciones de pruebas

- Usa xUnit. `[Fact]` para un caso y `[Theory]` con `[InlineData]` para casos tabulares.
- Nombra cada prueba como `Metodo_Escenario_ResultadoEsperado`.
- Separa Arrange, Act y Assert con una línea en blanco. No escribas comentarios `// Arrange`.
- Crea el servicio con `TestFactory.CreateService()`. Nunca uses `TimeProvider.System`.
- Cada prueba verifica un solo comportamiento.
````

Estas reglas solo se cargan cuando el agente trabaja con archivos que coinciden con `applyTo`.

> [!TIP]
> **Atajo:**
>
> ```bash
> mkdir -p .github/instructions
> cp docs/soluciones/bloque-2/github/instructions/pruebas.instructions.md .github/instructions/
> ```

---

## Paso 4. Repite el prompt y compara (10 minutos)

1. Abre una sesión **nueva** de chat con **Agent**. Una sesión nueva garantiza que cargue las instructions recién creadas.
2. Envía exactamente el mismo prompt del Paso 1:

   ```text
   Agrega un endpoint GET /api/equipment/{id}/work-orders
   que devuelva las órdenes de un equipo.
   Si el equipo no existe, responde 404.
   ```

3. Revisa la sección de referencias de la respuesta: debe listar `copilot-instructions.md` y `AGENTS.md`.
4. Completa de nuevo la tabla del Paso 1 y compara.
5. Esta vez, si el resultado es correcto, acepta los cambios con **Keep**.

**Resultado esperado:** `TypedResults`, la lógica en `WorkOrderService`, el mensaje en español, las pruebas nuevas y la ejecución de `dotnet test` sin que se lo pidieras.

✅ **Punto de control:** al menos tres respuestas de la tabla cambiaron de No a Sí.

> [!NOTE]
> Las instructions mejoran la probabilidad de que el agente siga tus reglas, pero no la garantizan. Por eso el control final sigue siendo tu revisión, las pruebas y el pipeline.

---

## Paso 5. Crea y ejecuta una skill invocable (10 minutos)

Vas a guardar un flujo repetible que solo corre cuando lo pides con `/nuevo-endpoint`.

> [!NOTE]
> Antes esto se hacía con un prompt file (`.github/prompts/*.prompt.md`). El harness predeterminado de VS Code ya no carga prompt files, y tampoco funcionan en github.com, GitHub Copilot CLI ni la GitHub Copilot app. Una skill con `disable-model-invocation: true` cumple la misma función en todas esas superficies. Los detalles están en los [conceptos del bloque 2](conceptos.md#prompt-files-formato-heredado).

### 5.1 Crea el archivo

Crea `.github/skills/nuevo-endpoint/SKILL.md`:

````markdown
---
name: nuevo-endpoint
description: Flujo para crear un endpoint nuevo de la API de mantenimiento siguiendo las convenciones del repositorio. Se invoca de forma explícita con /nuevo-endpoint seguido de la descripción del endpoint.
argument-hint: Describe el endpoint, por ejemplo "GET órdenes de un equipo"
disable-model-invocation: true
---

# Crear un endpoint nuevo

Crea el endpoint que el usuario describe a continuación del comando.
Si el usuario no describió el endpoint, pregúntale qué necesita antes de empezar.

Sigue estos pasos en orden:

1. Identifica el recurso y agrega la ruta en el archivo de `Endpoints/` que corresponde.
2. Pon la lógica en el servicio y devuelve `OperationResult<T>`.
3. Agrega pruebas del servicio en `src/Contoso.Maintenance.Api.Tests/`.
4. Agrega un ejemplo de la petición en `src/Contoso.Maintenance.Api/Contoso.Maintenance.Api.http`.
5. Compila y ejecuta las pruebas. Si algo falla, corrígelo antes de terminar.
6. Termina con una lista de los archivos que cambiaste y por qué.
````

Fíjate en los dos campos clave:

- `disable-model-invocation: true` evita que GitHub Copilot cargue la skill por su cuenta. Solo corre cuando escribes `/nuevo-endpoint`.
- `argument-hint` muestra en el chat qué debes escribir después del comando.

> [!TIP]
> **Atajo:**
>
> ```bash
> mkdir -p .github/skills
> cp -r docs/soluciones/bloque-2/github/skills/nuevo-endpoint .github/skills/
> ```

### 5.2 Ejecútala

1. Abre una sesión nueva de chat con el agente **Agent**.
2. Escribe `/`, elige **nuevo-endpoint** y completa el comando con la descripción del endpoint:

   ```text
   /nuevo-endpoint GET /api/work-orders/by-priority/{priority}
   que devuelva las órdenes de esa prioridad que no están
   cerradas
   ```

3. Revisa y acepta los cambios.

> [!IMPORTANT]
> Si `/nuevo-endpoint` no aparece al escribir `/`, abre una sesión nueva para que se recarguen las skills. Revisa también que el archivo se llame exactamente `SKILL.md` y que `name` coincida con el nombre de la carpeta.

✅ **Punto de control:** el endpoint existe, tiene pruebas y aparece un ejemplo nuevo en el archivo `.http`.

### 5.3 (Opcional) Pruébala en GitHub Copilot CLI

La misma skill funciona fuera de VS Code. Si no tienes GitHub Copilot CLI, instálalo primero:

```bash
npm install -g @github/copilot
```

Inicia una sesión desde la raíz del repositorio:

```bash
copilot
```

Dentro de la sesión, escribe:

```text
Usa /nuevo-endpoint para crear GET /api/equipment/{id}/open
que devuelva las órdenes abiertas de un equipo
```

> [!NOTE]
> Una skill no conserva el agente, el modelo ni la lista de herramientas que se podían fijar en un prompt file. Si un flujo necesita un modelo o herramientas específicas, ejecútalo desde un custom agent, como el agente `testing` del paso siguiente.

---

## Paso 6. Crea una skill y un custom agent de pruebas (10 minutos)

### 6.1 La skill de reglas de negocio

Crea `.github/skills/reglas-ordenes-mantenimiento/SKILL.md`:

````markdown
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
````

### 6.2 El custom agent de pruebas

Crea `.github/agents/testing.agent.md`:

````markdown
---
name: testing
description: Especialista en pruebas. Escribe y ejecuta pruebas xUnit para los servicios y reporta los defectos que encuentra sin modificar el código de producción.
tools: ["read", "search", "edit", "execute"]
---

Eres un ingeniero de pruebas del equipo de Contoso Energía.

## Tu objetivo

Encontrar defectos en las reglas de negocio con pruebas automatizadas.

## Cómo trabajas

1. Lee el código del servicio que te indiquen y las reglas de negocio
   documentadas en la skill `reglas-ordenes-mantenimiento`.
2. Deriva los casos de prueba de las reglas, no de la implementación.
   Cubre los casos válidos, los inválidos y los límites.
3. Escribe las pruebas solo en `src/Contoso.Maintenance.Api.Tests/`.
4. Ejecuta `dotnet test src/Contoso.Maintenance.slnx`.

## Reglas

- Nunca modifiques código fuera del proyecto de pruebas.
- Si una prueba falla porque el código de producción viola una regla,
  no corrijas el código. Marca la prueba con
  `[Fact(Skip = "Defecto: <descripción corta>")]` para que el pipeline siga en verde.
- Al terminar, entrega:
  - Un resumen de las pruebas creadas.
  - Por cada defecto, un borrador de Issue con título, comportamiento actual,
    comportamiento esperado y criterios de aceptación.
````

> [!TIP]
> **Atajo** para la skill y el agente:
>
> ```bash
> mkdir -p .github/skills .github/agents
> cp -r docs/soluciones/bloque-2/github/skills/reglas-ordenes-mantenimiento .github/skills/
> cp docs/soluciones/bloque-2/github/agents/testing.agent.md .github/agents/
> ```

### 6.3 Usa el agente

1. Abre una sesión nueva de chat.
2. En el selector de agente elige **testing**.
3. Envía este prompt:

   ```text
   Escribe pruebas para todas las transiciones de estado de
   WorkOrderService.ChangeStatus, válidas e inválidas, según
   las reglas de negocio de las órdenes de mantenimiento.
   Usa una prueba tabular para cubrir la matriz completa.
   ```

**Resultado esperado:** el agente carga la skill, escribe las pruebas y encuentra que una orden `Closed` puede volver a `InProgress` u `OnHold`, lo que viola la regla de estado final. Marca esas pruebas con `Skip` y te entrega un borrador de Issue.

4. **Guarda el borrador de Issue** que entregó el agente. Lo vas a usar en el laboratorio 3.

✅ **Punto de control:** el agente encontró el defecto sin modificar código fuera del proyecto de pruebas.

> [!NOTE]
> ¿Por qué no lo encontraron las pruebas existentes? Porque se escribieron mirando la implementación. El agente derivó los casos de la regla de negocio documentada en la skill. Esa diferencia es el valor de documentar el dominio.

---

## Paso 7. Sube la personalización a `main` (5 minutos)

GitHub Copilot cloud agent ofrece los custom agents de la rama predeterminada. Sube todo antes del laboratorio 3:

```bash
git add .
git commit -m "feat: personalización de GitHub Copilot y pruebas de transiciones"
git push
```

En github.com, revisa que la pestaña **Actions** muestre el workflow **CI** en verde.

## Lista de verificación

- [ ] Medí la diferencia entre trabajar con y sin instructions.
- [ ] Tengo `.github/copilot-instructions.md`, `AGENTS.md` e instructions por ruta.
- [ ] Ejecuté la skill invocable `/nuevo-endpoint`.
- [ ] El agente `testing` usó la skill y encontró un defecto.
- [ ] Guardé el borrador de Issue del defecto.
- [ ] Subí todo a `main` y el CI está en verde.

## Retos opcionales

1. Crea un custom agent `docs` con `tools: ["read", "search", "edit"]` (sin `execute`) que solo documente endpoints en el archivo `.http`.
2. Quita `disable-model-invocation: true` de la skill `nuevo-endpoint` y pide en lenguaje natural "agrega un endpoint para consultar un equipo por ubicación". Observa si GitHub Copilot carga la skill por su cuenta.

## Para reflexionar

- ¿Qué convenciones de tu equipo real pondrías en instructions y cuáles en una skill?
- ¿Quién debería aprobar cambios a estos archivos en tu organización? Pista: CODEOWNERS.

---

## Práctica extra. Comandos avanzados de GitHub Copilot CLI (opcional, 40 minutos)

Esta práctica usa la personalización que acabas de crear (AGENTS.md, el agente `testing` y las skills) desde la terminal, con comandos de GitHub Copilot CLI que no tienen equivalente directo en el chat de VS Code. Hazla si terminaste antes o como tarea después del taller.

| Comando | Qué hace | Cuándo usarlo |
| --- | --- | --- |
| `/fleet` | Divide una tarea en subtareas independientes y las ejecuta en paralelo con subagentes | Trabajo que toca varios archivos sin dependencias entre sí |
| `/rubber-duck` | Pide una crítica a un agente que usa un modelo de otra familia | Antes de ejecutar un plan o antes de hacer commit |
| `/security-review` | Revisa tus cambios locales en busca de vulnerabilidades | Antes de hacer commit o abrir un PR |
| `/review` | Hace una revisión de código agéntica de tus cambios | Antes de hacer commit |
| `/delegate` | Envía la tarea a GitHub Copilot cloud agent, que abre un PR | Trabajo que puede seguir sin ti |
| `/context` y `/compact` | Muestran y reducen el uso de la ventana de contexto | Sesiones largas |

> [!WARNING]
> `/fleet` y `/rubber-duck` hacen más llamadas al modelo que un prompt normal, así que consumen más AI credits. `/security-review` es una función **experimental en public preview**. Úsalos con intención, no por defecto.

### E1. Prepara la sesión (5 minutos)

1. Si no instalaste GitHub Copilot CLI en el paso 5.3, instálalo:

   ```bash
   npm install -g @github/copilot
   ```

2. Inicia la CLI desde la raíz del repositorio con el modo experimental activo:

   ```bash
   copilot --experimental
   ```

3. Confirma que confías en la carpeta cuando te lo pida.
4. Verifica que la CLI ve tu personalización:

   ```text
   /skills
   ```

   **Resultado esperado:** aparecen `nuevo-endpoint` y `reglas-ordenes-mantenimiento`.

> [!NOTE]
> Si recibes GitHub Copilot de una organización, la política de GitHub Copilot CLI tiene que estar habilitada. Si la CLI no te deja iniciar sesión, avisa al facilitador.

### E2. Trabajo en paralelo con `/fleet` (10 minutos)

`/fleet` funciona mejor con un plan previo y tareas que no dependen entre sí.

1. Presiona `Shift+Tab` hasta entrar en **plan mode** y envía:

   ```text
   Quiero aumentar la cobertura de pruebas del proyecto.
   Crea un plan con tres tareas independientes:
   1. Pruebas de InMemoryMaintenanceRepository.
   2. Pruebas de ResultExtensions.ToHttpResult para cada
      ErrorKind.
   3. Pruebas de WorkOrderService.Create para los límites
      del título (vacío, 120 y 121 caracteres).
   Cada tarea crea su propio archivo de pruebas.
   ```

2. Revisa el plan. Cuando esté bien, ejecútalo en paralelo con el agente `testing`:

   ```text
   /fleet Implementa el plan. Usa @testing para cada tarea.
   Cada subagente trabaja solo en su archivo de pruebas.
   Al final ejecuta dotnet test src/Contoso.Maintenance.slnx
   y resume los resultados.
   ```

   Si al terminar el plan la CLI te ofrece aceptarlo y construirlo con **autopilot + /fleet**, también puedes elegir esa opción.

3. Observa en la línea de tiempo cómo se reparte el trabajo entre subagentes.

**Resultado esperado:** tres archivos de pruebas nuevos creados en paralelo y todas las pruebas en verde.

> [!TIP]
> La clave de un buen prompt para `/fleet` es declarar qué archivos toca cada tarea. Si dos subagentes editan el mismo archivo, se pisan entre sí.

### E3. Segunda opinión con `/rubber-duck` (5 minutos)

El agente rubber duck revisa el trabajo con un modelo de otra familia: si tu sesión usa un modelo de Claude, el crítico puede ser un modelo GPT, y al revés. Así detecta errores que el mismo modelo tiende a repetir.

1. Pide una crítica de las pruebas que acabas de generar:

   ```text
   /rubber-duck ¿Qué casos límite faltan en las pruebas
   nuevas? Compáralas con las reglas de la skill
   reglas-ordenes-mantenimiento.
   ```

2. Lee la crítica y decide qué aplicar:

   ```text
   Aplica solo las observaciones de la crítica que
   correspondan a reglas documentadas en la skill.
   Ignora las sugerencias de estilo.
   ```

> [!NOTE]
> La CLI también puede consultar al rubber duck por su cuenta cuando considera que la tarea lo amerita. En la línea de tiempo verás cuándo lo hizo.

### E4. Revisión de seguridad con `/security-review` (10 minutos)

`/security-review` analiza tus cambios locales sin commit. Para probarlo, vas a introducir a propósito un cambio inseguro.

1. Agrega este endpoint de depuración al final de `src/Contoso.Maintenance.Api/Program.cs`, justo antes de `app.Run();`:

   ```csharp
   const string MaintenanceApiKey = "sk-live-contoso-1234567890abcdef";
   app.Logger.LogInformation("Clave de mantenimiento: {Key}", MaintenanceApiKey);

   app.MapGet("/debug/config", (IConfiguration config) =>
       TypedResults.Ok(config.AsEnumerable().ToDictionary(k => k.Key, v => v.Value)));

   app.MapGet("/debug/echo", (string message) =>
       Results.Content($"<html><body>{message}</body></html>", "text/html"));
   ```

2. En la CLI, ejecuta:

   ```text
   /security-review
   ```

**Resultado esperado:** hallazgos con severidad y nivel de confianza. Por ejemplo, la clave escrita en el código y registrada en el log, la exposición de toda la configuración y el riesgo de cross-site scripting en `/debug/echo`.

3. Pide la corrección:

   ```text
   Elimina los endpoints de depuración y la constante con
   la clave. Confirma que no queda ninguna referencia.
   ```

4. Verifica que no quedó nada:

   ```bash
   git diff src/Contoso.Maintenance.Api/Program.cs
   ```

> [!IMPORTANT]
> `/security-review` es una revisión con IA y **no reemplaza** code scanning, Dependabot ni secret scanning de GitHub. Es una primera barrera mientras programas, no el control final.

### E5. Revisión de código y delegación (5 minutos)

1. Antes de hacer commit, pide una revisión agéntica de tus cambios:

   ```text
   /review Revisa los cambios contra las convenciones de
   .github/copilot-instructions.md y AGENTS.md.
   ```

2. Delega una tarea a GitHub Copilot cloud agent sin salir de la terminal:

   ```text
   /delegate Agrega al archivo Contoso.Maintenance.Api.http
   un ejemplo de cada endpoint que no tenga uno.
   ```

**Resultado esperado:** la CLI te devuelve el enlace a un Pull Request que GitHub Copilot cloud agent trabaja en la nube. Lo revisarás con el mismo flujo del laboratorio 3.

### E6. Controla el contexto en sesiones largas (5 minutos)

1. Revisa cuánto contexto llevas usado:

   ```text
   /context
   ```

2. Resume la conversación para liberar espacio:

   ```text
   /compact
   ```

3. Vuelve a ejecutar `/context` y compara.

> [!TIP]
> Con facturación por AI credits, una sesión con mucho contexto acumulado cuesta más en cada petición. Usa `/compact` cuando cambies de tema dentro de la misma sesión, o abre una sesión nueva.

### Sube tu trabajo

Revisa los cambios y súbelos si quieres conservar las pruebas nuevas:

```bash
git status
git add src/
git commit -m "test: cobertura adicional con /fleet"
git push
```

### Lista de verificación de la práctica extra

- [ ] La CLI reconoce mis skills con `/skills`.
- [ ] Usé `/fleet` con el agente `testing` para crear pruebas en paralelo.
- [ ] Obtuve una crítica con `/rubber-duck` y apliqué solo lo relevante.
- [ ] `/security-review` detectó los problemas introducidos y los eliminé.
- [ ] Usé `/review` antes de hacer commit.
- [ ] Delegué una tarea con `/delegate`.

---

**Anterior:** [Conceptos del bloque 2](conceptos.md) | **Siguiente:** [Bloque 3. De Issue a Pull Request](../bloque-3-issue-a-pr/conceptos.md)
