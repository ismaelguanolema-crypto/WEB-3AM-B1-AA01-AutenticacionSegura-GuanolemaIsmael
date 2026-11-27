# AutoShield | Centro de identidad automotriz

**Autor:** Ismael Guanolema · Desarrollo de Software · 3.er semestre · Programación Web I · AA01

Módulo independiente de identidad para un taller. No incluye el CRUD de mantenimiento de AD01. El diseño incorpora paneles responsivos, indicadores administrativos, buscador y bitácora de seguridad persistente.

## 1. Requisitos

- Windows, SDK .NET 10 (comprueba `dotnet --version`), Visual Studio compatible con .NET 10 o VS Code con C# Dev Kit.
- SQL Server (Express, Developer o LocalDB); SSMS para inspeccionar la base.
- Git y acceso a un proveedor SMTP real. Para Gmail se usa STARTTLS en el puerto 587 y una contraseña de aplicación, si la cuenta admite esa opción.
- El proyecto está en una sola aplicación MVC con tres capas lógicas, como admite la consigna. Si tu docente utiliza otra versión de .NET, adapta el framework y los tres paquetes EF/Identity a una versión compatible antes de entregar.

## 2. Abrir y preparar SQL Server

1. Descomprime el ZIP. Entra en la carpeta `AutoShield` (contiene `AutoShield.csproj`). Abre una terminal PowerShell en esa carpeta.
2. En SSMS verifica el nombre real de tu instancia. Opcionalmente ejecuta `SQL/01_PrepararBase.sql` en esa misma instancia para crear `AutoShieldDB`. EF también puede crear la base si el usuario tiene permisos. No uses una base con tablas de otra práctica.
3. Por defecto se usa LocalDB. Si tu servidor es SQL Server Express, cambia la conexión mediante User Secrets (ajusta al nombre que aparece en SSMS):

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" 'Server=.\SQLEXPRESS;Database=AutoShieldDB;Trusted_Connection=True;TrustServerCertificate=True'
```

Para la instancia predeterminada puedes usar `Server=localhost`. La opción `TrustServerCertificate=True` es para desarrollo local; usa certificado válido en despliegue. Si usas autenticación SQL, guarda la cadena con sus credenciales únicamente en User Secrets o variables de entorno.

## 3. Crear el administrador inicial y configurar el correo

Los siguientes valores entre `<...>` son marcadores: reemplázalos en tu equipo. No pegues contraseñas en GitHub ni en el chat. El ID de User Secrets ya está en el `.csproj`.

```powershell
dotnet user-secrets set "SeedAdmin:Email" "admin@autoshield.example"
dotnet user-secrets set "SeedAdmin:Password" "<contraseña-fuerte-elegida-por-ti>"
dotnet user-secrets set "Smtp:User" "<correo-emisor-de-prueba>"
dotnet user-secrets set "Smtp:From" "<mismo-correo-emisor-de-prueba>"
dotnet user-secrets set "Smtp:Password" "<contraseña-de-aplicacion-SMTP>"
```

Para Gmail: activa verificación en dos pasos y crea una contraseña de aplicación en https://myaccount.google.com/apppasswords (si está disponible). Usa esa clave, no la contraseña habitual. Si tu proveedor es otro, configura también `Smtp:Host` y `Smtp:Port`; el servicio incluido usa STARTTLS, no SSL implícito de puerto 465. El registro público jamás crea administradores. Al iniciar se crean los roles y, si no hay un administrador habilitado, se crea la cuenta inicial de forma controlada. La clave de inicialización no actualiza administradores existentes.

## 4. Restaurar, migrar y ejecutar

```powershell
dotnet dev-certs https --trust
dotnet restore
dotnet build
dotnet tool install --global dotnet-ef --version 10.0.11
# Si ya lo instalaste, usa dotnet tool update --global dotnet-ef --version 10.0.11
$env:ASPNETCORE_ENVIRONMENT="Development"
dotnet ef migrations list
dotnet ef database update
dotnet run --launch-profile https
```

Abre https://localhost:7248. La aplicación redirige al login y el arranque vuelve a comprobar las migraciones. La migración inicial y el snapshot están escritos en `Data/Migrations`; al no disponer del SDK ni SQL Server en el entorno de generación, deben verificarse con los comandos anteriores. Si EF indica cambios de modelo pendientes por una diferencia en el snapshot, en una base **nueva, vacía y exclusiva de esta práctica** puedes respaldar y reemplazar la migración inicial y el snapshot con una migración generada por tu SDK: mueve fuera del proyecto los dos archivos de `Data/Migrations`, ejecuta `dotnet ef migrations add InitialIdentity --output-dir Data/Migrations` y `dotnet ef database update`. Nunca hagas esto sobre una base que contenga información que debas preservar. Conserva en GitHub las migraciones que realmente probaste. No ejecutes manualmente el SQL interno de la migración y luego `database update`, porque EF intentaría crear las mismas tablas.

Si `dotnet ef` no se encuentra, cierra y abre la terminal. Si falla la conexión, verifica que el servicio SQL Server esté iniciado y que coincida la instancia. Si no tienes LocalDB, usa el nombre de SSMS y User Secrets.

## 5. Cuentas de prueba

| Cuenta | Rol | Preparación |
|---|---|---|
| admin@autoshield.example | Administrador | Creada al arrancar usando los secretos del paso 3. |
| cliente@autoshield.example | Cliente | Crear desde el registro público para pruebas de acceso. |
| Un correo real de prueba que controles | Cliente | Registrar para comprobar recepción del correo y recuperación. |
| supervisor@autoshield.example | Cliente → Administrador | Registrar y promover desde administración para pruebas de roles. |

El dominio `.example` es ficticio y no recibe correos. Define contraseñas diferentes y fuertes localmente; no están incluidas en este repositorio. No uses cuentas ajenas.

## 6. Arquitectura y archivos

```text
AutoShield/
├── Controllers/            Presentación: rutas y validaciones MVC
├── Views/                  Presentación: Razor y formularios
├── wwwroot/                Presentación: CSS / JavaScript
├── Models/                 Entidades y modelos de formularios
├── Services/               Negocio: AuthService, AdminService, AuditService
│   └── SmtpEmailService.cs  Infraestructura: IEmailService y SMTP
├── Data/                   Datos: AppDbContext, seeding y migraciones
├── SQL/                    Preparación y consultas de evidencia
├── Program.cs              Configuración transversal de seguridad
├── PRUEBAS.md               Protocolo de pruebas (14 casos)
└── AutoShield.csproj
```

Flujo: navegador → controlador MVC → servicio de negocio → UserManager/SignInManager o DbContext → SQL Server. El servicio de autenticación solicita el envío a `IEmailService`. Identity maneja el hash y los tokens; no hay criptografía propia. El modelo de perfil contiene un usuario pero la vista solo imprime nombre, email y fecha; los hashes nunca se muestran.

### Tablas

- `AspNetUsers`: perfil, hash, contador de fallos, estado y sello de seguridad.
- `AspNetRoles` y `AspNetUserRoles`: roles y relación usuarios-roles.
- `AspNetUserClaims`, `AspNetRoleClaims`, `AspNetUserLogins`, `AspNetUserTokens`: infraestructura de Identity; el token de restablecimiento de Data Protection no se guarda en claro en estas tablas.
- `SecurityEvents`: bitácora de eventos de cuenta. Guarda ID, descripción y fecha UTC; no contraseñas ni tokens.

## 7. Decisiones de seguridad

- PasswordHasher de Identity (PBKDF2 con sal e iteraciones de la configuración de Identity). Contraseña mínima de 10 caracteres con mayúscula, minúscula, número y símbolo. El email normalizado tiene índice único.
- Cinco fallos de contraseña provocan bloqueo de 15 minutos; inicio de sesión con respuesta genérica. La recuperación tiene límite de 5 peticiones por IP en 15 minutos. Es un límite en memoria para esta aplicación local.
- Cookie HttpOnly, Secure, SameSite=Lax, con duración fija de 8 horas. Con Recordarme se emite cookie persistente; sin esa opción es cookie de sesión. Las pestañas comparten cookies, incógnito no. El navegador puede restaurar cookies de sesión al reabrirse.
- El sello de seguridad se comprueba en cada petición. Logout revoca todas las sesiones de esa cuenta; los cambios de rol, estado y contraseña también invalidan las cookies anteriores. La revocación se aplica en la siguiente petición, no borra una pantalla ya renderizada en otra pestaña.
- Token Identity de recuperación válido durante 30 minutos; cambiar correctamente la contraseña cambia el sello y deja inválido el token anterior. El origen del enlace es fijo en configuración para evitar depender del encabezado Host. No imprimir el enlace ni registrarlo en bitácora.
- `[Authorize]` en el panel y cambio de contraseña; `[Authorize(Roles="Administrador")]` en las rutas de administración. Todos los POST pasan por antiforgery global. Los formularios públicos no exponen el rol. Administración impide editar el propio rol o estado y comprueba el último administrador activo dentro de una transacción serializable.
- El correo se envía por SMTP real. La pantalla de recuperación no revela si existe un usuario ni si el proveedor rechazó el envío; revisa el buzón y los avisos del servidor, que no contienen el token. No se habilita confirmación inicial de correo (no obligatoria en el enunciado).
- En producción, establece un dominio HTTPS público (`App:PublicOrigin` y `AllowedHosts`), configura certificados válidos, secretos gestionados, persistencia de claves Data Protection, límites distribuidos, acceso restringido a logs y migraciones controladas. Localhost solo abre en el equipo donde se ejecuta. Esta versión es académica, no una auditoría de seguridad de producción.

## 8. Validar y entregar

Sigue `PRUEBAS.md`. Ejecuta `SQL/02_ConsultarEvidencias.sql` para comprobar roles, estado y existencia de hash sin revelar valores. Captura el correo real recibido y el restablecimiento correcto; oculta dirección personal, enlace completo, token, contraseñas y cookies. El PDF de uso de IA se entrega aparte: actualiza el apartado de revisión propia con las pruebas que realmente realizaste.

Crea un repositorio **nuevo**. El nombre debe coincidir con tu paralelo real: `WEB-3AM-B1-AA01-AutenticacionSegura-GuanolemaIsmael` (ejemplo si eres tercero A matutino; usa 3AN o 3BM si corresponde). Desde esta carpeta:

```powershell
git init
git add .
git status
git diff --cached --stat
git commit -m "Implementar módulo AutoShield AA01"
git branch -M main
git remote add origin <URL-del-repositorio-nuevo>
git push -u origin main
```

Verifica antes de publicar que no haya secretos, archivos de credenciales, evidencia sin censurar ni archivos bin/obj. Comprueba que el docente tenga acceso al enlace y entrega mediante el formulario institucional. El PDF dice "tres elementos" pero enumera explícitamente dos viñetas (repositorio y PDF de IA); confirma si el formulario pide un tercer elemento adicional.

## 9. Fuentes

- Microsoft Learn, Identity: https://learn.microsoft.com/aspnet/core/security/authentication/identity?view=aspnetcore-10.0
- Microsoft Learn, configuración: https://learn.microsoft.com/aspnet/core/security/authentication/identity-configuration?view=aspnetcore-10.0
- Microsoft Learn, recuperación: https://learn.microsoft.com/aspnet/core/security/authentication/accconfirm?view=aspnetcore-10.0
- Microsoft Learn, secretos: https://learn.microsoft.com/aspnet/core/security/app-secrets?view=aspnetcore-10.0
- Microsoft Learn, migraciones: https://learn.microsoft.com/ef/core/managing-schemas/migrations/managing
- Google, contraseñas de aplicación: https://support.google.com/mail/answer/185833
- Google, SMTP: https://developers.google.com/workspace/gmail/imap/imap-smtp
