/*
    02_CreateSchemas_Tables_Constraints_Indexes.sql
*/

USE PruebaTecnicaDB;
GO

/* =========================================================
   Tabla: app.Usuarios
   Nota:
   - Se agrega IsDeleted / DeletedAt para eliminación lógica.
   - Esto preserva historial e integridad referencial.
   ========================================================= */
IF OBJECT_ID(N'app.Usuarios', N'U') IS NOT NULL
    DROP TABLE app.Usuarios;
GO

CREATE TABLE app.Usuarios
(
    IdUsuario            INT IDENTITY(1,1) NOT NULL,
    Nombre               NVARCHAR(100) NOT NULL,
    Apellido             NVARCHAR(100) NOT NULL,
    CorreoElectronico    NVARCHAR(255) NOT NULL,
    FechaNacimiento      DATE NOT NULL,
    Telefono             VARCHAR(20) NULL,
    PaisResidenciaCodigo CHAR(3) NOT NULL,
    DeseaRecibirInfo     BIT NOT NULL,
    IsDeleted            BIT NOT NULL
        CONSTRAINT DF_Usuarios_IsDeleted DEFAULT (0),
    CreatedAt            DATETIME2(0) NOT NULL
        CONSTRAINT DF_Usuarios_CreatedAt DEFAULT (SYSUTCDATETIME()),
    UpdatedAt            DATETIME2(0) NULL,
    DeletedAt            DATETIME2(0) NULL,

    CONSTRAINT PK_Usuarios
        PRIMARY KEY CLUSTERED (IdUsuario),

    CONSTRAINT UQ_Usuarios_CorreoElectronico
        UNIQUE (CorreoElectronico),

    CONSTRAINT CK_Usuarios_Nombre_NotEmpty
        CHECK (LEN(LTRIM(RTRIM(Nombre))) > 0),

    CONSTRAINT CK_Usuarios_Apellido_NotEmpty
        CHECK (LEN(LTRIM(RTRIM(Apellido))) > 0),

    CONSTRAINT CK_Usuarios_Nombre_ValidChars
        CHECK (Nombre NOT LIKE '%[^A-Za-zÁÉÍÓÚáéíóúÑñÜü ]%'),

    CONSTRAINT CK_Usuarios_Apellido_ValidChars
        CHECK (Apellido NOT LIKE '%[^A-Za-zÁÉÍÓÚáéíóúÑñÜü ]%'),

    CONSTRAINT CK_Usuarios_CorreoElectronico_Format
        CHECK (
            CorreoElectronico LIKE '%_@_%._%'
            AND CorreoElectronico NOT LIKE '% %'
        ),

    CONSTRAINT CK_Usuarios_FechaNacimiento_Rango
        CHECK (
            FechaNacimiento >= '1900-01-01'
            AND FechaNacimiento <= CONVERT(date, SYSUTCDATETIME())
        ),

    CONSTRAINT CK_Usuarios_Telefono_SoloNumeros
        CHECK (
            Telefono IS NULL
            OR (
                LEN(LTRIM(RTRIM(Telefono))) > 0
                AND Telefono NOT LIKE '%[^0-9]%'
            )
        ),

    CONSTRAINT CK_Usuarios_PaisResidenciaCodigo_ISO
        CHECK (
            PaisResidenciaCodigo LIKE '[A-Z][A-Z][A-Z]'
        ),

    CONSTRAINT CK_Usuarios_DeletedAt_Consistency
        CHECK (
            (IsDeleted = 0 AND DeletedAt IS NULL)
            OR (IsDeleted = 1 AND DeletedAt IS NOT NULL)
        )
);
GO

/* =========================================================
   Tabla: audit.Actividades
   ========================================================= */
IF OBJECT_ID(N'audit.Actividades', N'U') IS NOT NULL
    DROP TABLE audit.Actividades;
GO

CREATE TABLE audit.Actividades
(
    IdActividad    BIGINT IDENTITY(1,1) NOT NULL,
    CreateDate     DATETIME2(0) NOT NULL
        CONSTRAINT DF_Actividades_CreateDate DEFAULT (SYSUTCDATETIME()),
    IdUsuario      INT NOT NULL,
    Actividad      NVARCHAR(200) NOT NULL,

    CONSTRAINT PK_Actividades
        PRIMARY KEY CLUSTERED (IdActividad),

    CONSTRAINT FK_Actividades_Usuarios_IdUsuario
        FOREIGN KEY (IdUsuario)
        REFERENCES app.Usuarios (IdUsuario),

    CONSTRAINT CK_Actividades_Actividad_NotEmpty
        CHECK (LEN(LTRIM(RTRIM(Actividad))) > 0)
);
GO

/* =========================================================
   Índices
   ========================================================= */

/* Usuarios: búsquedas frecuentes */
CREATE NONCLUSTERED INDEX IX_Usuarios_IsDeleted_CreatedAt
    ON app.Usuarios (IsDeleted, CreatedAt DESC);
GO

CREATE NONCLUSTERED INDEX IX_Usuarios_Apellido_Nombre
    ON app.Usuarios (Apellido, Nombre)
    INCLUDE (CorreoElectronico, FechaNacimiento, Telefono, PaisResidenciaCodigo, DeseaRecibirInfo, IsDeleted);
GO

CREATE NONCLUSTERED INDEX IX_Usuarios_PaisResidenciaCodigo
    ON app.Usuarios (PaisResidenciaCodigo)
    INCLUDE (Nombre, Apellido, CorreoElectronico, DeseaRecibirInfo, IsDeleted);
GO

/* Actividades: histórico por usuario y fecha */
CREATE NONCLUSTERED INDEX IX_Actividades_IdUsuario_CreateDate
    ON audit.Actividades (IdUsuario, CreateDate DESC)
    INCLUDE (Actividad);
GO

CREATE NONCLUSTERED INDEX IX_Actividades_CreateDate
    ON audit.Actividades (CreateDate DESC)
    INCLUDE (IdUsuario, Actividad);
GO