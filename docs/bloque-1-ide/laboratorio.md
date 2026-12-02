# Laboratorio 1. Del entendimiento a la implementación

> **Duración:** 60 minutos
> **Conceptos:** [Bloque 1](conceptos.md)
> **Resultado:** un endpoint nuevo de órdenes vencidas, implementado y probado con GitHub Copilot, y el servidor MCP de GitHub conectado.

## Objetivos

Al terminar este laboratorio vas a poder:

- Entender un repositorio desconocido con el agente **Ask**.
- Construir un plan de implementación con el agente **Plan**.
- Implementar y verificar un cambio con el agente **Agent**.
- Conectar el servidor MCP de GitHub y usarlo desde el chat.

## Escenario

Eres parte del equipo que mantiene la API de órdenes de mantenimiento de **Contoso Energía**. Los supervisores de campo necesitan ver qué órdenes están vencidas para priorizar las visitas. Hoy la API no lo permite.

## Antes de empezar

- [ ] Completaste la [preparación del ambiente](../00-preparacion.md).
- [ ] Las pruebas pasan: `dotnet test src/Contoso.Maintenance.slnx`.

> [!TIP]
> Cada prompt de este laboratorio está en un bloque con botón de copiar. Cópialo completo y pégalo en el chat. Si quieres agregar un salto de línea en el chat sin enviar, usa `Shift+Enter`.

---

## Parte A. Entender el código con Ask (15 minutos)

### Paso A1. Abre una sesión con el agente Ask

1. Abre la vista de chat.
2. En el selector de agente, elige **Ask**.

### Paso A2. Pide una visión general

```text
Explícame la arquitectura de este repositorio.
Incluye:
- Qué hace la aplicación.
- Las capas que tiene y la responsabilidad de cada una.
- Cómo se conectan Program.cs, los endpoints, el servicio
  y el repositorio.
Responde con una lista corta por capa.
```

**Resultado esperado:** una descripción de tres capas (Endpoints, Services y Data) y del uso de `OperationResult<T>`.

### Paso A3. Traza una petición de punta a punta

```text
Traza paso a paso qué pasa cuando llega esta petición:
PATCH /api/work-orders/1/status con el cuerpo {"status":"Closed"}

Para cada paso indica el archivo y el método involucrado.
Termina explicando qué código HTTP se devuelve si la orden
no existe y si la transición no está permitida.
```

**Resultado esperado:** el recorrido `WorkOrderEndpoints` > `WorkOrderService.ChangeStatus` > `IsValidTransition` > `ResultExtensions.ToHttpResult`, con 404 y 409 como códigos de error.

### Paso A4. Pregunta con contexto explícito

Escribe `#` en el chat, elige `#file` y selecciona `WorkOrderService.cs`. Luego completa el prompt:

```text
Lista las reglas de negocio que implementa este servicio
para crear órdenes y para cambiar su estado.
Usa una tabla con dos columnas: regla y método.
```

> [!NOTE]
> Fíjate que Ask no modificó ningún archivo. Es seguro usarlo para explorar.

✅ **Punto de control:** puedes explicar en una frase qué hace cada capa de la API.

---

## Parte B. Planificar con Plan (15 minutos)

### Paso B1. Cambia al agente Plan

En el selector de agente, elige **Plan**. Abre una sesión nueva para empezar con el contexto limpio.

### Paso B2. Pide el plan

```text
Necesito un endpoint nuevo:
GET /api/work-orders/overdue

Requisitos:
- Devuelve las órdenes vencidas: fecha programada anterior
  a hoy y estado distinto de Closed.
- Ordena por prioridad descendente (Critical primero) y luego
  por fecha programada ascendente.
- La fecha de hoy se obtiene de TimeProvider, no de DateTime.

Restricciones:
- La lógica va en WorkOrderService, no en el endpoint.
- Sigue el estilo de los endpoints existentes.
- Agrega pruebas en el proyecto de pruebas.

Propón un plan de implementación. No escribas código todavía.
```

**Resultado esperado:** un plan con los archivos a modificar, el método nuevo del servicio, la ruta nueva y los casos de prueba.

### Paso B3. Refina el plan

Revisa el plan. Si no incluye los casos límite, pídelos:

```text
Agrega al plan los casos de prueba límite:
- Una orden programada exactamente para hoy no está vencida.
- Una orden cerrada con fecha pasada no aparece.
- Dos órdenes con la misma prioridad se ordenan por fecha.
- La ruta /overdue no debe confundirse con /{id}.
```

> [!TIP]
> Un buen plan ahorra iteraciones. Si el plan no te convence, corrígelo ahora. Cambiar texto es más barato que cambiar código.

✅ **Punto de control:** tienes un plan que menciona el método del servicio, la ruta y al menos cuatro casos de prueba.

---

## Parte C. Implementar con Agent (20 minutos)

### Paso C1. Pasa el plan al agente Agent

Si el chat muestra el botón **Start Implementation**, selecciónalo. Si no, cambia al agente **Agent** en la misma sesión y escribe:

```text
Implementa el plan que acordamos.
Cuando termines:
1. Ejecuta dotnet build src/Contoso.Maintenance.slnx
2. Ejecuta dotnet test src/Contoso.Maintenance.slnx
3. Si algo falla, corrígelo y vuelve a ejecutar.
4. Resume los archivos que cambiaste.
```

### Paso C2. Supervisa al agente

Mientras trabaja:

- Lee cada comando de terminal antes de aprobarlo.
- Observa cómo usa los resultados de `dotnet test` para corregirse.
- Si toma un camino que no acordaron, detenlo con el botón de parar y redirígelo.

### Paso C3. Verifica tú mismo

1. Revisa los cambios de cada archivo y acepta con **Keep** solo lo que entiendas.
2. Ejecuta las pruebas:

   ```bash
   dotnet test src/Contoso.Maintenance.slnx
   ```

3. Inicia la API y consulta el endpoint nuevo:

   ```bash
   dotnet run --project src/Contoso.Maintenance.Api
   ```

   En una segunda terminal:

   ```bash
   curl -s http://localhost:5080/api/work-orders/overdue
   ```

**Resultado esperado:** las órdenes vencidas de los datos de ejemplo, con la orden `Critical` primero y sin la orden cerrada.

4. Detén la API con `Ctrl+C`.

✅ **Punto de control:** el endpoint responde y todas las pruebas pasan, incluidas las nuevas.

---

## Parte D. Conectar el servidor MCP de GitHub (10 minutos)

### Paso D1. Agrega el servidor al repositorio

Vas a declarar el servidor en un archivo del repositorio. Así todo el equipo lo comparte.

1. Crea el archivo `.mcp.json` en la **raíz** del repositorio:

   ```json
   {
     "mcpServers": {
       "github": {
         "type": "http",
         "url": "https://api.githubcopilot.com/mcp/"
       }
     }
   }
   ```

2. Abre **Chat: Open Customizations** desde la paleta de comandos (`Ctrl+Shift+P` o `Cmd+Shift+P`) y selecciona **MCP Servers**.
3. Verifica que aparezca el servidor `github`. Si te lo pide, inicia el servidor y autoriza con tu cuenta de GitHub.

> [!NOTE]
> `.mcp.json` es el formato portable que lee el harness de GitHub Copilot en VS Code y que también usan otras herramientas. Usa la clave `mcpServers`. El archivo anterior, `.vscode/mcp.json`, usa la clave `servers` y pertenece al harness Local, que está deprecado. Si ves documentación con `.vscode/mcp.json`, es el formato anterior.

> [!TIP]
> GitHub Copilot CLI ya trae el servidor MCP de GitHub configurado. Si en tu sesión ya aparecen herramientas de GitHub antes de crear el archivo, igual créalo: el objetivo es aprender a declarar un servidor en el repositorio.

### Paso D2. Usa el servidor desde el chat

Con el agente **Agent** seleccionado:

```text
Usando el servidor MCP de GitHub, crea un Issue en mi
repositorio actual con este contenido:

Título: Documentar el endpoint de órdenes vencidas
Cuerpo: Agregar el endpoint GET /api/work-orders/overdue
al archivo Contoso.Maintenance.Api.http con un ejemplo.

Después lista los Issues abiertos del repositorio.
```

**Resultado esperado:** GitHub Copilot pide permiso para invocar la herramienta que crea el Issue. Revisa los parámetros, apruébala y verifica el Issue en github.com.

> [!IMPORTANT]
> Esta es la primera vez que el agente escribe fuera de tu editor. Revisa siempre qué herramienta va a invocar y con qué datos antes de aprobar.

✅ **Punto de control:** el Issue existe en tu repositorio.

---

## Guarda tu trabajo

Los laboratorios 3 y 4 trabajan sobre la rama `main` de tu repositorio en GitHub. Sube tus cambios:

```bash
git add .
git commit -m "feat: endpoint de órdenes vencidas"
git push
```

## Lista de verificación

- [ ] Usé Ask para entender el código sin modificar archivos.
- [ ] Construí y refiné un plan con Plan.
- [ ] Agent implementó el plan y las pruebas pasan.
- [ ] Revisé los cambios antes de aceptarlos.
- [ ] El servidor MCP de GitHub creó un Issue en mi repositorio.
- [ ] Subí mis cambios a `main`.

## Retos opcionales

Si terminaste antes:

1. Pide a Ask que compare tu implementación con el plan y señale diferencias.
2. Pide a Agent que agregue filtros opcionales `?priority=` y `?equipmentId=` al endpoint de órdenes vencidas, con pruebas.

## Para reflexionar

- ¿En qué momento el plan te evitó un error?
- ¿Qué habrías tenido que explicar en el prompt si no existiera el plan?

---

**Anterior:** [Conceptos del bloque 1](conceptos.md) | **Siguiente:** [Bloque 2. Personalizar GitHub Copilot](../bloque-2-personalizacion/conceptos.md)
