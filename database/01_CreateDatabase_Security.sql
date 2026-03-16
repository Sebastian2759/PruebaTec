/*
    01_CreateDatabase_Security.sql
    Base de datos para prueba técnica - SQL Server
*/

USE master;
GO

IF DB_ID(N'PruebaTecnicaDB') IS NULL
BEGIN
    CREATE DATABASE PruebaTecnicaDB;
END
GO

ALTER DATABASE PruebaTecnicaDB SET RECOVERY SIMPLE;
GO

USE PruebaTecnicaDB;
GO

/* =========================================================
   Schemas
   ========================================================= */
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = N'app')
    EXEC('CREATE SCHEMA app AUTHORIZATION dbo;');
GO

IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = N'audit')
    EXEC('CREATE SCHEMA audit AUTHORIZATION dbo;');
GO

IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = N'sec')
    EXEC('CREATE SCHEMA sec AUTHORIZATION dbo;');
GO

/* =========================================================
   Roles de base de datos
   ========================================================= */
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'rl_app_readonly')
    CREATE ROLE rl_app_readonly AUTHORIZATION dbo;
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'rl_app_executor')
    CREATE ROLE rl_app_executor AUTHORIZATION dbo;
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'rl_app_deploy')
    CREATE ROLE rl_app_deploy AUTHORIZATION dbo;
GO

/* =========================================================
   Usuario de aplicación (opcional / ejemplo)
   Ajustar password según ambiente
   ========================================================= */
IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'login_pruebatecnica_app')
BEGIN
    CREATE LOGIN login_pruebatecnica_app
    WITH PASSWORD = 'Pru3ba.Tecnica.App#2026',
         CHECK_POLICY = ON,
         CHECK_EXPIRATION = OFF;
END
GO

USE PruebaTecnicaDB;
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'usr_pruebatecnica_app')
BEGIN
    CREATE USER usr_pruebatecnica_app FOR LOGIN login_pruebatecnica_app;
END
GO

/* =========================================================
   Asignación de roles
   La app queda orientada a consumir SP.
   ========================================================= */
ALTER ROLE rl_app_executor ADD MEMBER usr_pruebatecnica_app;
GO

/* =========================================================
   Permisos por esquema
   - Solo lectura para rl_app_readonly
   - Solo ejecución para rl_app_executor
   - Control para despliegue
   ========================================================= */
GRANT SELECT ON SCHEMA::app TO rl_app_readonly;
GRANT SELECT ON SCHEMA::audit TO rl_app_readonly;
GO

GRANT EXECUTE ON SCHEMA::app TO rl_app_executor;
GRANT EXECUTE ON SCHEMA::audit TO rl_app_executor;
GO

GRANT CONTROL ON SCHEMA::app TO rl_app_deploy;
GRANT CONTROL ON SCHEMA::audit TO rl_app_deploy;
GRANT CONTROL ON SCHEMA::sec TO rl_app_deploy;
GO

/* =========================================================
   Restricción explícita: evitar DML directo del usuario app
   ========================================================= */
DENY INSERT, UPDATE, DELETE ON SCHEMA::app TO rl_app_executor;
DENY INSERT, UPDATE, DELETE ON SCHEMA::audit TO rl_app_executor;
DENY SELECT ON SCHEMA::app TO rl_app_executor;
DENY SELECT ON SCHEMA::audit TO rl_app_executor;
GO

/*
Notas:
1. La app debe operar por Stored Procedures.
2. rl_app_readonly sirve para soporte, QA o validación.
3. rl_app_deploy solo para despliegue o DBA técnico.
4. No se crean filegroups porque no aportan valor real a esta prueba.
*/