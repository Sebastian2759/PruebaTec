/*
    04_StoredProcedures.sql
*/

USE PruebaTecnicaDB;
GO

/* =========================================================
   Helper: registrar actividad
   ========================================================= */
CREATE OR ALTER PROCEDURE audit.usp_RegistrarActividad
    @IdUsuario  INT,
    @Actividad  NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO audit.Actividades (IdUsuario, Actividad)
    VALUES (@IdUsuario, @Actividad);
END
GO

/* =========================================================
   Crear usuario
   ========================================================= */
CREATE OR ALTER PROCEDURE app.usp_Usuarios_Create
    @Nombre               NVARCHAR(100),
    @Apellido             NVARCHAR(100),
    @CorreoElectronico    NVARCHAR(255),
    @FechaNacimiento      DATE,
    @Telefono             VARCHAR(20) = NULL,
    @PaisResidenciaCodigo CHAR(3),
    @DeseaRecibirInfo     BIT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRAN;

    INSERT INTO app.Usuarios
    (
        Nombre,
        Apellido,
        CorreoElectronico,
        FechaNacimiento,
        Telefono,
        PaisResidenciaCodigo,
        DeseaRecibirInfo
    )
    VALUES
    (
        LTRIM(RTRIM(@Nombre)),
        LTRIM(RTRIM(@Apellido)),
        LOWER(LTRIM(RTRIM(@CorreoElectronico))),
        @FechaNacimiento,
        NULLIF(LTRIM(RTRIM(@Telefono)), ''),
        UPPER(@PaisResidenciaCodigo),
        @DeseaRecibirInfo
    );

    DECLARE @IdUsuario INT = SCOPE_IDENTITY();

    EXEC audit.usp_RegistrarActividad
        @IdUsuario = @IdUsuario,
        @Actividad = N'Creación de Usuario';

    COMMIT TRAN;

    SELECT
        u.IdUsuario,
        u.Nombre,
        u.Apellido,
        u.CorreoElectronico,
        u.FechaNacimiento,
        u.Telefono,
        u.PaisResidenciaCodigo,
        u.DeseaRecibirInfo,
        u.CreatedAt
    FROM app.Usuarios u
    WHERE u.IdUsuario = @IdUsuario;
END
GO

/* =========================================================
   Obtener usuario por Id
   Nota:
   Si deseas cumplir literal "cada llamado al CRUD",
   aquí podrías registrar:
   N'Consulta de Usuario'
   ========================================================= */
CREATE OR ALTER PROCEDURE app.usp_Usuarios_GetById
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        u.IdUsuario,
        u.Nombre,
        u.Apellido,
        u.CorreoElectronico,
        u.FechaNacimiento,
        u.Telefono,
        u.PaisResidenciaCodigo,
        u.DeseaRecibirInfo,
        u.IsDeleted,
        u.CreatedAt,
        u.UpdatedAt,
        u.DeletedAt
    FROM app.Usuarios u
    WHERE u.IdUsuario = @IdUsuario;
END
GO

/* =========================================================
   Actualizar usuario
   ========================================================= */
CREATE OR ALTER PROCEDURE app.usp_Usuarios_Update
    @IdUsuario             INT,
    @Nombre               NVARCHAR(100),
    @Apellido             NVARCHAR(100),
    @CorreoElectronico    NVARCHAR(255),
    @FechaNacimiento      DATE,
    @Telefono             VARCHAR(20) = NULL,
    @PaisResidenciaCodigo CHAR(3),
    @DeseaRecibirInfo     BIT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRAN;

    UPDATE app.Usuarios
    SET
        Nombre = LTRIM(RTRIM(@Nombre)),
        Apellido = LTRIM(RTRIM(@Apellido)),
        CorreoElectronico = LOWER(LTRIM(RTRIM(@CorreoElectronico))),
        FechaNacimiento = @FechaNacimiento,
        Telefono = NULLIF(LTRIM(RTRIM(@Telefono)), ''),
        PaisResidenciaCodigo = UPPER(@PaisResidenciaCodigo),
        DeseaRecibirInfo = @DeseaRecibirInfo,
        UpdatedAt = SYSUTCDATETIME()
    WHERE IdUsuario = @IdUsuario
      AND IsDeleted = 0;

    IF @@ROWCOUNT = 0
    BEGIN
        ROLLBACK TRAN;
        THROW 50001, 'Usuario no encontrado o eliminado.', 1;
    END

    EXEC audit.usp_RegistrarActividad
        @IdUsuario = @IdUsuario,
        @Actividad = N'Actualización de Usuario';

    COMMIT TRAN;

    SELECT
        u.IdUsuario,
        u.Nombre,
        u.Apellido,
        u.CorreoElectronico,
        u.FechaNacimiento,
        u.Telefono,
        u.PaisResidenciaCodigo,
        u.DeseaRecibirInfo,
        u.UpdatedAt
    FROM app.Usuarios u
    WHERE u.IdUsuario = @IdUsuario;
END
GO

/* =========================================================
   Eliminar usuario (lógico)
   ========================================================= */
CREATE OR ALTER PROCEDURE app.usp_Usuarios_Delete
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRAN;

    UPDATE app.Usuarios
    SET
        IsDeleted = 1,
        DeletedAt = SYSUTCDATETIME(),
        UpdatedAt = SYSUTCDATETIME()
    WHERE IdUsuario = @IdUsuario
      AND IsDeleted = 0;

    IF @@ROWCOUNT = 0
    BEGIN
        ROLLBACK TRAN;
        THROW 50002, 'Usuario no encontrado o ya eliminado.', 1;
    END

    EXEC audit.usp_RegistrarActividad
        @IdUsuario = @IdUsuario,
        @Actividad = N'Eliminación de Usuario';

    COMMIT TRAN;

    SELECT
        @IdUsuario AS IdUsuario,
        CAST(1 AS BIT) AS Eliminado;
END
GO

/* =========================================================
   Listado paginado de usuarios
   - filtros opcionales
   - ordenamiento controlado
   - paginación estable
   ========================================================= */
CREATE OR ALTER PROCEDURE app.usp_Usuarios_GetPaged
    @PageNumber           INT = 1,
    @PageSize             INT = 10,
    @Nombre               NVARCHAR(100) = NULL,
    @Apellido             NVARCHAR(100) = NULL,
    @CorreoElectronico    NVARCHAR(255) = NULL,
    @PaisResidenciaCodigo CHAR(3) = NULL,
    @DeseaRecibirInfo     BIT = NULL,
    @IncluirEliminados    BIT = 0,
    @SortColumn           SYSNAME = N'CreatedAt',
    @SortDirection        VARCHAR(4) = 'DESC'
AS
BEGIN
    SET NOCOUNT ON;

    IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize < 1 SET @PageSize = 10;
    IF @PageSize > 200 SET @PageSize = 200;

    IF UPPER(@SortDirection) NOT IN ('ASC', 'DESC')
        SET @SortDirection = 'DESC';

    IF @SortColumn NOT IN
    (
        N'IdUsuario',
        N'Nombre',
        N'Apellido',
        N'CorreoElectronico',
        N'FechaNacimiento',
        N'PaisResidenciaCodigo',
        N'DeseaRecibirInfo',
        N'CreatedAt'
    )
    BEGIN
        SET @SortColumn = N'CreatedAt';
    END

    DECLARE @Sql NVARCHAR(MAX) =
    N'
    SELECT
        u.IdUsuario,
        u.Nombre,
        u.Apellido,
        u.CorreoElectronico,
        u.FechaNacimiento,
        u.Telefono,
        u.PaisResidenciaCodigo,
        u.DeseaRecibirInfo,
        u.IsDeleted,
        u.CreatedAt,
        u.UpdatedAt,
        u.DeletedAt,
        COUNT(1) OVER() AS TotalRecords
    FROM app.Usuarios u
    WHERE
        (@Nombre IS NULL OR u.Nombre LIKE ''%'' + @Nombre + ''%'')
        AND (@Apellido IS NULL OR u.Apellido LIKE ''%'' + @Apellido + ''%'')
        AND (@CorreoElectronico IS NULL OR u.CorreoElectronico LIKE ''%'' + @CorreoElectronico + ''%'')
        AND (@PaisResidenciaCodigo IS NULL OR u.PaisResidenciaCodigo = @PaisResidenciaCodigo)
        AND (@DeseaRecibirInfo IS NULL OR u.DeseaRecibirInfo = @DeseaRecibirInfo)
        AND (
            @IncluirEliminados = 1
            OR u.IsDeleted = 0
        )
    ORDER BY ' + QUOTENAME(@SortColumn) + N' ' + @SortDirection + N',
             u.IdUsuario DESC
    OFFSET (@OffsetRows) ROWS FETCH NEXT @PageSize ROWS ONLY;';

    DECLARE @OffsetRows INT = (@PageNumber - 1) * @PageSize;

    EXEC sp_executesql
        @Sql,
        N'@Nombre NVARCHAR(100),
          @Apellido NVARCHAR(100),
          @CorreoElectronico NVARCHAR(255),
          @PaisResidenciaCodigo CHAR(3),
          @DeseaRecibirInfo BIT,
          @IncluirEliminados BIT,
          @OffsetRows INT,
          @PageSize INT',
        @Nombre = @Nombre,
        @Apellido = @Apellido,
        @CorreoElectronico = @CorreoElectronico,
        @PaisResidenciaCodigo = @PaisResidenciaCodigo,
        @DeseaRecibirInfo = @DeseaRecibirInfo,
        @IncluirEliminados = @IncluirEliminados,
        @OffsetRows = @OffsetRows,
        @PageSize = @PageSize;
END
GO

/* =========================================================
   Listado paginado de actividades
   ========================================================= */
CREATE OR ALTER PROCEDURE audit.usp_Actividades_GetPaged
    @PageNumber       INT = 1,
    @PageSize         INT = 10,
    @IdUsuario        INT = NULL,
    @NombreCompleto   NVARCHAR(201) = NULL,
    @Actividad        NVARCHAR(200) = NULL,
    @FechaDesde       DATETIME2(0) = NULL,
    @FechaHasta       DATETIME2(0) = NULL,
    @SortColumn       SYSNAME = N'CreateDate',
    @SortDirection    VARCHAR(4) = 'DESC'
AS
BEGIN
    SET NOCOUNT ON;

    IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize < 1 SET @PageSize = 10;
    IF @PageSize > 200 SET @PageSize = 200;

    IF UPPER(@SortDirection) NOT IN ('ASC', 'DESC')
        SET @SortDirection = 'DESC';

    IF @SortColumn NOT IN
    (
        N'IdActividad',
        N'CreateDate',
        N'NombreCompleto',
        N'Actividad'
    )
    BEGIN
        SET @SortColumn = N'CreateDate';
    END

    DECLARE @OrderBy NVARCHAR(200);

    SET @OrderBy =
        CASE @SortColumn
            WHEN N'IdActividad'    THEN N'a.IdActividad'
            WHEN N'CreateDate'     THEN N'a.CreateDate'
            WHEN N'NombreCompleto' THEN N'CONCAT(u.Nombre, N'' '', u.Apellido)'
            WHEN N'Actividad'      THEN N'a.Actividad'
            ELSE N'a.CreateDate'
        END + N' ' + @SortDirection + N', a.IdActividad DESC';

    DECLARE @Sql NVARCHAR(MAX) =
    N'
    SELECT
        a.IdActividad,
        a.CreateDate AS FechaActividad,
        a.IdUsuario,
        CONCAT(u.Nombre, N'' '', u.Apellido) AS NombreCompleto,
        a.Actividad AS DetalleActividad,
        COUNT(1) OVER() AS TotalRecords
    FROM audit.Actividades a
    INNER JOIN app.Usuarios u
        ON u.IdUsuario = a.IdUsuario
    WHERE
        (@IdUsuario IS NULL OR a.IdUsuario = @IdUsuario)
        AND (@Actividad IS NULL OR a.Actividad LIKE ''%'' + @Actividad + ''%'')
        AND (
            @NombreCompleto IS NULL
            OR CONCAT(u.Nombre, N'' '', u.Apellido) LIKE ''%'' + @NombreCompleto + ''%''
        )
        AND (@FechaDesde IS NULL OR a.CreateDate >= @FechaDesde)
        AND (@FechaHasta IS NULL OR a.CreateDate < DATEADD(DAY, 1, @FechaHasta))
    ORDER BY ' + @OrderBy + N'
    OFFSET (@OffsetRows) ROWS FETCH NEXT @PageSize ROWS ONLY;';

    DECLARE @OffsetRows INT = (@PageNumber - 1) * @PageSize;

    EXEC sp_executesql
        @Sql,
        N'@IdUsuario INT,
          @NombreCompleto NVARCHAR(201),
          @Actividad NVARCHAR(200),
          @FechaDesde DATETIME2(0),
          @FechaHasta DATETIME2(0),
          @OffsetRows INT,
          @PageSize INT',
        @IdUsuario = @IdUsuario,
        @NombreCompleto = @NombreCompleto,
        @Actividad = @Actividad,
        @FechaDesde = @FechaDesde,
        @FechaHasta = @FechaHasta,
        @OffsetRows = @OffsetRows,
        @PageSize = @PageSize;
END
GO

/* =========================================================
   Permisos sobre SP
   ========================================================= */
GRANT EXECUTE ON OBJECT::audit.usp_RegistrarActividad TO rl_app_executor;
GRANT EXECUTE ON OBJECT::app.usp_Usuarios_Create TO rl_app_executor;
GRANT EXECUTE ON OBJECT::app.usp_Usuarios_GetById TO rl_app_executor;
GRANT EXECUTE ON OBJECT::app.usp_Usuarios_Update TO rl_app_executor;
GRANT EXECUTE ON OBJECT::app.usp_Usuarios_Delete TO rl_app_executor;
GRANT EXECUTE ON OBJECT::app.usp_Usuarios_GetPaged TO rl_app_executor;
GRANT EXECUTE ON OBJECT::audit.usp_Actividades_GetPaged TO rl_app_executor;
GO