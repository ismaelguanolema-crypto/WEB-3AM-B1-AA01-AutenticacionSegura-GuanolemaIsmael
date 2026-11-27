-- Ejecutar en SSMS conectado a la misma instancia que usa la aplicación.
USE master;
GO
IF DB_ID(N'AutoShieldDB') IS NULL
    CREATE DATABASE AutoShieldDB;
GO
-- Las tablas y restricciones se crean con la migración incluida (dotnet ef database update).
