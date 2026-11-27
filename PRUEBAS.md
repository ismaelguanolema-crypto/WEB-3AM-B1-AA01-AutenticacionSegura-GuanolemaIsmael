# Protocolo de pruebas AA01 – AutoShield

**Estado inicial: pendiente de ejecutar en el equipo del estudiante.** No se afirma haber probado el programa con .NET, SQL Server, navegador ni correo real en el entorno de generación. Completa las columnas de resultado observado y evidencia al realizar cada prueba.

| N.º | Procedimiento | Resultado esperado | Observado / evidencia |
|---|---|---|---|
| 1 | Registrar una cuenta con correo único y contraseña válida. Consultar SQL. | Usuario creado con rol Cliente. | Pendiente |
| 2 | Registrar correo repetido; luego usar contraseña corta o sin símbolo. | Rechazo con validación, sin crear cuenta duplicada. | Pendiente |
| 3 | Iniciar sesión, abrir panel, cerrar sesión y volver a /Panel/Index. | Login válido; tras logout redirección al login. | Pendiente |
| 4 | Introducir cinco contraseñas erróneas en una cuenta de prueba. Intentar entrar con la válida. | Mensaje genérico, bloqueo de 15 minutos. | Pendiente |
| 5 | Registrar un correo real bajo tu control y solicitar recuperación. | Llega un enlace HTTPS funcional; vigencia de 30 minutos. | Pendiente |
| 6 | Abrir el enlace desde el equipo servidor, establecer nueva contraseña y entrar con ella. | Contraseña anterior deja de funcionar y nueva funciona. | Pendiente |
| 7 | Reutilizar el enlace anterior, modificar un carácter de token en otro enlace y probar uno pasados 30 minutos. | Los tres intentos son rechazados. | Pendiente |
| 8 | Con rol Cliente, abrir /Admin/Index directamente. | Acceso denegado, HTTP 403 en página de destino. | Pendiente |
| 9 | Como Administrador, promover otro cliente, deshabilitarlo y reactivarlo. Probar en un perfil de navegador distinto con la cuenta objetivo. | Cambios persisten y sesión previa se invalida; permisos nuevos al volver a iniciar sesión. | Pendiente |
| 10 | Como Cliente intentar POST /Admin/Update con id propio y rol Administrador (por ejemplo, desde herramientas de desarrollo en tu propia aplicación). | El servidor impide la operación incluso si se intenta manipular el formulario. | Pendiente |
| 11 | En Mi cuenta → Cambiar contraseña, introducir contraseña actual errónea. | Contraseña sin cambios. | Pendiente |
| 12 | Iniciar sesión, actualizar y abrir URL del panel en otra pestaña del mismo perfil. | Acceso persistente. | Pendiente |
| 13 | Abrir la misma URL en ventana de incógnito. | No hereda la cookie; solicita login. | Pendiente |
| 14 | Comparar cookies con/sin Recordarme en DevTools (sin capturar su valor). Cerrar navegador y probar, luego logout. | Con Recordarme: cookie persistente de 8 h; sin ello, de sesión. Logout impide acceder en la siguiente petición. | Pendiente |
| 15 (extra) | Desde administración intentar cambiar el propio rol o estado. | No hay botón para ello y el servidor lo rechaza. | Pendiente |
| 16 (extra) | Cambiar contraseña correctamente y revisar actividad al volver a entrar. | Se revoca sesión y aparece evento en la bitácora. | Pendiente |

### Evidencias sugeridas

1. Login y registro con validaciones.
2. Resultado de SQL: rol, estado y columna `HashPresente`, no el hash.
3. Panel personal y panel administrativo con cuentas ficticias.
4. Captura del correo recibido con token, correo personal y URL sensible censurados.
5. Restablecimiento exitoso, prueba de reutilización y acceso denegado.
6. Propiedades de cookie (HttpOnly, Secure, SameSite y expiración) sin mostrar su valor.
7. Resultado de las pruebas con fecha y observaciones propias. No marques éxito sin haber ejecutado el caso.
