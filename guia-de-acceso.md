# Guía de acceso: Microsoft Entra ID, MFA y GitHub

Cada participante tiene un usuario de laboratorio con un número asignado (`{id}`). Consulta tu usuario de Entra y tu usuario de GitHub en el archivo de usuarios que entrega el facilitador.

| Dato | Formato | Ejemplo (id = 1) |
|---|---|---|
| Usuario de Entra (UPN) | `<usuario>{id}@<tenant>.onmicrosoft.com` | `<usuario>1@<tenant>.onmicrosoft.com` |
| Usuario de GitHub | `<usuario>{id}_<sufijo>` | `<usuario>1_<sufijo>` |
| Contraseña temporal | La entrega el administrador | |

## 1. Primer inicio de sesión y cambio de contraseña

1. Abre una ventana **InPrivate / Incógnito** en el navegador.
2. Entra a <https://myaccount.microsoft.com>.
3. Inicia sesión con tu usuario de Entra (UPN) y la contraseña temporal.
4. Cuando se solicite, define una **nueva contraseña**.

## 2. Activar MFA

> El registro de seguridad solo se permite desde una ubicación de confianza. Hazlo desde esa red; si no es posible, el administrador debe añadir tu IP.

1. Instala **Microsoft Authenticator** en tu móvil.
2. Ve a <https://aka.ms/mysecurityinfo> → **Agregar método de inicio de sesión** → **Aplicación de autenticación**.
3. Escanea el código QR con Authenticator → **Siguiente**.
4. Aprueba la notificación o ingresa el código de 6 dígitos.
5. Opcional: agrega un teléfono como método de respaldo.

## 3. Ingresar a GitHub

1. En la misma ventana InPrivate, entra a `https://github.com/<organizacion>` (el facilitador te indica la organización).
2. GitHub redirige a Microsoft para autenticarte (SSO). Inicia sesión con tu usuario de Entra y completa el MFA.
3. Tu cuenta de GitHub es `<usuario>{id}_<sufijo>` (por ejemplo `<usuario>1_<sufijo>`).

## Problemas frecuentes

- **No puedo registrar MFA:** verifica que estés en la red de confianza o pide al administrador que añada tu IP.
- **GitHub no me reconoce:** confirma que usas el usuario de Entra asignado en el archivo de usuarios y que cerraste otras sesiones de Microsoft o GitHub en el navegador.
