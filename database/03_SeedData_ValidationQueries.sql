/*
    03_SeedData_ValidationQueries.sql
*/

USE PruebaTecnicaDB;
GO

/* =========================================================
   Datos semilla mínimos
   ========================================================= */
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
(N'Carlos', N'Ramirez', N'carlos.ramirez@test.com', '1991-05-14', '3001234567', 'COL', 1),
(N'Ana',    N'Lopez',   N'ana.lopez@test.com',      '1995-09-22', NULL,         'CRI', 0),
(N'Laura',  N'Mendez',  N'laura.mendez@test.com',   '1988-12-03', '3105551122', 'MEX', 1);
GO

INSERT INTO audit.Actividades
(
    IdUsuario,
    Actividad
)
VALUES
(1, N'Creación de Usuario'),
(2, N'Creación de Usuario'),
(3, N'Creación de Usuario');
GO

/* =========================================================
   Consultas base de validación
   ========================================================= */

/* Validar usuarios */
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
ORDER BY u.IdUsuario;
GO

/* Validar actividades */
SELECT
    a.IdActividad,
    a.CreateDate,
    a.IdUsuario,
    a.Actividad
FROM audit.Actividades a
ORDER BY a.IdActividad;
GO

/* Historial con join */
SELECT
    a.CreateDate AS FechaActividad,
    CONCAT(u.Nombre, N' ', u.Apellido) AS NombreCompleto,
    a.Actividad AS DetalleActividad
FROM audit.Actividades a
INNER JOIN app.Usuarios u
    ON u.IdUsuario = a.IdUsuario
ORDER BY a.CreateDate DESC, a.IdActividad DESC;
GO

/* Usuarios activos */
SELECT
    u.IdUsuario,
    u.Nombre,
    u.Apellido,
    u.CorreoElectronico,
    u.PaisResidenciaCodigo
FROM app.Usuarios u
WHERE u.IsDeleted = 0
ORDER BY u.Apellido, u.Nombre;
GO

/* Revisar si existe correo duplicado */
SELECT
    u.CorreoElectronico,
    COUNT(*) AS Cantidad
FROM app.Usuarios u
GROUP BY u.CorreoElectronico
HAVING COUNT(*) > 1;
GO