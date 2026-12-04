    CREATE DATABASE BDPASAJESAEROPUERTO;
USE BDPASAJESAEROPUERTO;
GO

    CREATE TABLE dbo.Pasajeros
    (
        id_pasajero int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Pasajeros PRIMARY KEY,
        nompasajero nvarchar(100) NOT NULL
    );
GO

    CREATE TABLE dbo.Vuelos
    (
        id_vuelo int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Vuelos PRIMARY KEY,
        ruta nvarchar(150) NOT NULL,
        aerolinea nvarchar(100) NOT NULL,
        fecha_salida datetime2(0) NOT NULL
    );
GO
    CREATE TABLE dbo.Pasajes
    (
        id_pasaje int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Pasajes PRIMARY KEY,
        fecha_compra datetime2(0) NOT NULL,
        precio_pagado decimal(10,2) NOT NULL,
        estado nvarchar(30) NOT NULL,
        id_pasajero int NOT NULL,
        id_vuelo int NOT NULL,
        CONSTRAINT FK_Pasajes_Pasajeros FOREIGN KEY (id_pasajero) REFERENCES dbo.Pasajeros(id_pasajero),
        CONSTRAINT FK_Pasajes_Vuelos FOREIGN KEY (id_vuelo) REFERENCES dbo.Vuelos(id_vuelo)
    );
GO
CREATE OR ALTER PROCEDURE dbo.usp_ListarPasajes
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.id_pasaje AS IdPasaje,
           p.fecha_compra AS FechaCompra,
           p.precio_pagado AS PrecioPagado,
           p.estado AS Estado,
           p.id_pasajero AS IdPasajero,
           pa.nompasajero AS NombrePasajero,
           p.id_vuelo AS IdVuelo,
           v.ruta AS Ruta,
           v.aerolinea AS Aerolinea,
           v.fecha_salida AS FechaSalida
    FROM dbo.Pasajes AS p
    INNER JOIN dbo.Pasajeros AS pa ON pa.id_pasajero = p.id_pasajero
    INNER JOIN dbo.Vuelos AS v ON v.id_vuelo = p.id_vuelo
    ORDER BY p.id_pasaje;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ListarPasajeros
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id_pasajero AS IdPasajero, nompasajero AS NombrePasajero
    FROM dbo.Pasajeros
    ORDER BY nompasajero;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ObtenerPasaje
    @id_pasaje int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.id_pasaje AS IdPasaje,
           p.fecha_compra AS FechaCompra,
           p.precio_pagado AS PrecioPagado,
           p.estado AS Estado,
           p.id_pasajero AS IdPasajero,
           pa.nompasajero AS NombrePasajero,
           p.id_vuelo AS IdVuelo,
           v.ruta AS Ruta,
           v.aerolinea AS Aerolinea,
           v.fecha_salida AS FechaSalida
    FROM dbo.Pasajes AS p
    INNER JOIN dbo.Pasajeros AS pa ON pa.id_pasajero = p.id_pasajero
    INNER JOIN dbo.Vuelos AS v ON v.id_vuelo = p.id_vuelo
    WHERE p.id_pasaje = @id_pasaje;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ActualizarPasaje
    @id_pasaje int,
    @id_pasajero int,
    @id_vuelo int,
    @fecha_compra datetime2,
    @precio_pagado decimal(10,2),
    @estado nvarchar(30)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Pasajes
    SET id_pasajero = @id_pasajero,
        id_vuelo = @id_vuelo,
        fecha_compra = @fecha_compra,
        precio_pagado = @precio_pagado,
        estado = @estado
    WHERE id_pasaje = @id_pasaje;
    SELECT CONVERT(int, @@ROWCOUNT) AS FilasAfectadas;
END;
GO


INSERT INTO dbo.Pasajeros (nompasajero)
VALUES
(N'Ana Torres'),
(N'Luis Mendoza'),
(N'Carla Rojas'),
(N'Pedro Salas');
GO

INSERT INTO dbo.Vuelos (ruta, aerolinea, fecha_salida)
VALUES
(N'Lima - Cusco', N'Perú Air', '2027-01-15T08:30:00'),
(N'Lima - Arequipa', N'Andes Airlines', '2027-01-16T11:00:00');
GO

INSERT INTO dbo.Pasajes
    (fecha_compra, precio_pagado, estado, id_pasajero, id_vuelo)
VALUES
('2026-11-20T09:00:00', 120.00, N'Confirmado', 1, 1),
('2026-11-21T10:30:00', 135.50, N'Pendiente', 2, 2),
('2026-11-22T14:15:00', 151.00, N'Confirmado', 3, 1),
('2026-11-23T08:45:00', 166.50, N'Confirmado', 4, 2),
('2026-11-24T12:00:00', 182.00, N'Pendiente', 1, 1),
('2026-11-25T16:20:00', 197.50, N'Confirmado', 2, 2),
('2026-11-26T11:10:00', 213.00, N'Confirmado', 3, 1),
('2026-11-27T13:30:00', 228.50, N'Pendiente', 4, 2);
GO


INSERT INTO dbo.Pasajes
    (fecha_compra, precio_pagado, estado, id_pasajero, id_vuelo)
VALUES
('2026-11-28T09:15:00', 244.00, N'Confirmado', 1, 2),
('2026-11-28T11:40:00', 259.50, N'Pendiente', 2, 1),
('2026-11-29T08:20:00', 275.00, N'Confirmado', 3, 2),
('2026-11-29T15:05:00', 290.50, N'Confirmado', 4, 1),
('2026-11-30T10:10:00', 306.00, N'Pendiente', 1, 1),
('2026-11-30T17:25:00', 321.50, N'Confirmado', 2, 2),
('2026-12-01T07:55:00', 337.00, N'Confirmado', 3, 1),
('2026-12-01T13:35:00', 352.50, N'Pendiente', 4, 2),
('2026-12-02T09:45:00', 368.00, N'Confirmado', 1, 2),
('2026-12-02T18:10:00', 383.50, N'Confirmado', 2, 1);
GO

SELECT TOP (10) * FROM dbo.Pasajes;