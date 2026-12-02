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
