# Preparación del ambiente

> **Duración:** 15 minutos (idealmente antes del taller)
> **Resultado:** tu propio repositorio abierto en GitHub Codespaces, con la API compilando y las pruebas en verde.

## Objetivos

- Crear tu copia del repositorio dentro de la organización del taller.
- Abrir un ambiente de desarrollo listo para usar, sin instalar nada en tu equipo.
- Confirmar que GitHub Copilot responde.

## Antes de empezar

Necesitas:

- Una cuenta de GitHub que sea miembro de la organización del taller.
- Una licencia de GitHub Copilot asignada por la organización.
- Un navegador actualizado (Edge o Chrome).

> [!NOTE]
> Si tu equipo permite instalar software, también puedes trabajar en local con VS Code, el SDK de .NET 10 y GitHub CLI. Las instrucciones están al final de esta página. El resto del taller asume Codespaces.

## Paso 1. Crea tu repositorio desde la plantilla

1. Abre este repositorio en GitHub.
2. Selecciona **Use this template** > **Create a new repository**.
3. Configura el repositorio:

   | Campo | Valor |
   | --- | --- |
   | Owner | La organización del taller |
   | Repository name | `mantenimiento-<tu-usuario>` |
   | Visibility | Private |

4. Selecciona **Create repository**.

> [!IMPORTANT]
> Trabaja siempre en **tu** repositorio, no en la plantilla. En los laboratorios 3 y 4 vas a asignar Issues a GitHub Copilot y crear automatizaciones, y eso requiere un repositorio propio dentro de la organización.

## Paso 2. Abre el repositorio en GitHub Codespaces

1. En tu repositorio, selecciona **Code** > pestaña **Codespaces** > **Create codespace on main**.
2. Espera a que termine la configuración. La primera vez tarda entre 2 y 4 minutos porque instala .NET 10, GitHub CLI y las extensiones de VS Code.
3. Cuando veas el explorador de archivos y la terminal, el ambiente está listo.

## Paso 3. Verifica el ambiente

Ejecuta estos comandos en la terminal, uno por uno:

```bash
dotnet --version
```

Resultado esperado: una versión que empieza con `10.`

```bash
dotnet test src/Contoso.Maintenance.slnx
```

Resultado esperado: `Passed!` con 6 pruebas aprobadas.

```bash
gh auth status
```

Resultado esperado: `Logged in to github.com`.

## Paso 4. Ejecuta la API

1. Inicia la API:

   ```bash
   dotnet run --project src/Contoso.Maintenance.Api
   ```

2. Abre una segunda terminal (botón **+** del panel de terminal) y consulta las órdenes:

   ```bash
   curl -s http://localhost:5080/api/work-orders
   ```

   Resultado esperado: una lista JSON con 6 órdenes de mantenimiento.

3. Detén la API con `Ctrl+C` en la primera terminal.

> [!TIP]
> El archivo `src/Contoso.Maintenance.Api/Contoso.Maintenance.Api.http` tiene ejemplos de todas las peticiones. Con la extensión REST Client puedes ejecutarlas con **Send Request** sobre cada bloque.

## Paso 5. Verifica GitHub Copilot

1. Abre la vista de chat con el ícono de GitHub Copilot en la barra superior, o con `Ctrl+Alt+I` (`Cmd+Ctrl+I` en macOS).
2. Si te lo pide, inicia sesión con tu cuenta de GitHub.
3. Escribe este prompt:

   ```text
   ¿Qué hace este repositorio? Responde en tres líneas.
   ```

4. GitHub Copilot debe describir una API de órdenes de mantenimiento en .NET.

## Lista de verificación

- [ ] Tengo mi repositorio `mantenimiento-<tu-usuario>` en la organización del taller.
- [ ] Mi codespace abre sin errores.
- [ ] `dotnet test` muestra 6 pruebas aprobadas.
- [ ] La API responde en `http://localhost:5080/api/work-orders`.
- [ ] GitHub Copilot responde en el chat.

Si algo falla, revisa [Solución de problemas](recursos/solucion-de-problemas.md).

## Alternativa: trabajar en local

1. Instala [VS Code](https://code.visualstudio.com/), el [SDK de .NET 10](https://dotnet.microsoft.com/download) y [GitHub CLI](https://cli.github.com/).
2. Clona tu repositorio:

   ```bash
   git clone https://github.com/<organizacion>/mantenimiento-<tu-usuario>.git
   cd mantenimiento-<tu-usuario>
   code .
   ```

3. Instala las extensiones recomendadas cuando VS Code lo sugiera.
4. Instala la extensión de GitHub Agentic Workflows, que se usa en el laboratorio 4:

   ```bash
   gh extension install github/gh-aw
   ```

5. Continúa desde el Paso 3.

---

**Siguiente:** [Bloque 1. GitHub Copilot en el IDE](bloque-1-ide/conceptos.md)
