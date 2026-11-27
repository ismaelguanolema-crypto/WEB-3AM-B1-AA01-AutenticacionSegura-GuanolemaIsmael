USE AutoShieldDB;
GO
-- Datos de prueba. No seleccionar PasswordHash, SecurityStamp ni tokens en capturas.
SELECT u.FullName, u.Email, u.IsEnabled, u.LockoutEnd, r.Name AS Rol,
       CASE WHEN u.PasswordHash IS NULL THEN 'No' ELSE 'Sí' END AS HashPresente
FROM AspNetUsers u JOIN AspNetUserRoles ur ON ur.UserId=u.Id
JOIN AspNetRoles r ON r.Id=ur.RoleId;
SELECT TOP 20 Action, OccurredUtc FROM SecurityEvents ORDER BY OccurredUtc DESC;
SELECT MigrationId FROM __EFMigrationsHistory;
