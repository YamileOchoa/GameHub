/* =====================================================================
   GameHub - Script de base de datos (SQL Server)
   Tema: catálogo de videojuegos (Estudio 1 --- N Videojuego) + Usuarios (JWT)
   Ejecutar completo en SSMS / Azure Data Studio / sqlcmd.
   ATENCIÓN: al volver a ejecutarlo se reinician las tablas y los datos de ejemplo.

   Usuarios de prueba (clave de ambos: Clave12345):
     catalogador@gamehub.com  -> rol Catalogador
     curador@gamehub.com      -> rol Curador
   ===================================================================== */

IF DB_ID(N'GameHubDB') IS NULL
    CREATE DATABASE GameHubDB;
GO

USE GameHubDB;
GO

/* ---------- Limpieza (primero la tabla hija, luego la padre) ---------- */
IF OBJECT_ID(N'dbo.Videojuego', N'U') IS NOT NULL DROP TABLE dbo.Videojuego;
IF OBJECT_ID(N'dbo.Estudio',    N'U') IS NOT NULL DROP TABLE dbo.Estudio;
IF OBJECT_ID(N'dbo.Usuarios',   N'U') IS NOT NULL DROP TABLE dbo.Usuarios;
GO

/* ---------- Tabla padre: Estudio ---------- */
CREATE TABLE dbo.Estudio
(
    Id             INT IDENTITY(1,1) NOT NULL,
    Nombre         NVARCHAR(100)     NOT NULL,
    Pais           NVARCHAR(60)      NOT NULL,
    AnioFundacion  INT               NOT NULL,
    SitioWeb       NVARCHAR(200)     NULL,
    CONSTRAINT PK_Estudio        PRIMARY KEY (Id),
    CONSTRAINT UQ_Estudio_Nombre UNIQUE (Nombre),
    CONSTRAINT CK_Estudio_Anio   CHECK (AnioFundacion BETWEEN 1800 AND 2100)
);
GO

/* ---------- Tabla hija: Videojuego (FK hacia Estudio) ---------- */
CREATE TABLE dbo.Videojuego
(
    Id                INT IDENTITY(1,1) NOT NULL,
    Titulo            NVARCHAR(150)     NOT NULL,
    Genero            NVARCHAR(50)      NOT NULL,
    Plataforma        NVARCHAR(50)      NOT NULL,
    FechaLanzamiento  DATE              NOT NULL,
    Precio            DECIMAL(10,2)     NOT NULL,
    Clasificacion     NVARCHAR(10)      NOT NULL,
    EstudioId         INT               NOT NULL,
    CONSTRAINT PK_Videojuego        PRIMARY KEY (Id),
    CONSTRAINT FK_Videojuego_Estudio FOREIGN KEY (EstudioId) REFERENCES dbo.Estudio (Id),
    CONSTRAINT CK_Videojuego_Precio  CHECK (Precio >= 0),
    CONSTRAINT CK_Videojuego_Clasif  CHECK (Clasificacion IN (N'E', N'E10+', N'T', N'M', N'AO')),
    CONSTRAINT UQ_Videojuego_Estudio_Titulo_Plataforma UNIQUE (EstudioId, Titulo, Plataforma)
);
GO

/* ---------- Tabla independiente: Usuarios (autenticación JWT) ---------- */
CREATE TABLE dbo.Usuarios
(
    Id         INT IDENTITY(1,1) NOT NULL,
    Correo     NVARCHAR(150)     NOT NULL,
    ClaveHash  NVARCHAR(100)     NOT NULL,
    Rol        NVARCHAR(30)      NOT NULL,
    CONSTRAINT PK_Usuarios        PRIMARY KEY (Id),
    CONSTRAINT UQ_Usuarios_Correo UNIQUE (Correo),
    CONSTRAINT CK_Usuarios_Rol    CHECK (Rol IN (N'Catalogador', N'Curador'))
);
GO

/* ---------- Datos de ejemplo: Estudios (Ids 1 a 6) ---------- */
SET IDENTITY_INSERT dbo.Estudio ON;
INSERT INTO dbo.Estudio (Id, Nombre, Pais, AnioFundacion, SitioWeb) VALUES
 (1, N'Nintendo',             N'Japón',    1889, N'https://www.nintendo.com'),
 (2, N'CD Projekt Red',       N'Polonia',  1994, N'https://www.cdprojektred.com'),
 (3, N'FromSoftware',         N'Japón',    1986, N'https://www.fromsoftware.jp'),
 (4, N'Rockstar Games',       N'EE.UU.',   1998, N'https://www.rockstargames.com'),
 (5, N'Larian Studios',       N'Bélgica',  1996, N'https://larian.com'),
 (6, N'Santa Monica Studio',  N'EE.UU.',   1999, N'https://sms.playstation.com');
SET IDENTITY_INSERT dbo.Estudio OFF;
GO

/* ---------- Datos de ejemplo: Videojuegos (Ids 1 a 12) ---------- */
SET IDENTITY_INSERT dbo.Videojuego ON;
INSERT INTO dbo.Videojuego (Id, Titulo, Genero, Plataforma, FechaLanzamiento, Precio, Clasificacion, EstudioId) VALUES
 ( 1, N'The Legend of Zelda: Breath of the Wild', N'Acción-Aventura',  N'Nintendo Switch', '2017-03-03', 59.99, N'E10+', 1),
 ( 2, N'Super Mario Odyssey',                     N'Plataformas',      N'Nintendo Switch', '2017-10-27', 59.99, N'E10+', 1),
 ( 3, N'The Witcher 3: Wild Hunt',                N'RPG',              N'PC',              '2015-05-19', 39.99, N'M',    2),
 ( 4, N'Cyberpunk 2077',                          N'RPG',              N'PC',              '2020-12-10', 59.99, N'M',    2),
 ( 5, N'Cyberpunk 2077',                          N'RPG',              N'PlayStation 5',   '2022-02-15', 59.99, N'M',    2),
 ( 6, N'Elden Ring',                              N'RPG de acción',    N'PC',              '2022-02-25', 59.99, N'M',    3),
 ( 7, N'Dark Souls III',                          N'RPG de acción',    N'PC',              '2016-04-12', 59.99, N'M',    3),
 ( 8, N'Red Dead Redemption 2',                   N'Acción-Aventura',  N'PC',              '2019-11-05', 59.99, N'M',    4),
 ( 9, N'Grand Theft Auto V',                      N'Acción-Aventura',  N'PC',              '2015-04-14', 29.99, N'M',    4),
 (10, N'Baldur''s Gate 3',                        N'RPG',              N'PC',              '2023-08-03', 59.99, N'M',    5),
 (11, N'God of War',                              N'Acción-Aventura',  N'PlayStation 4',   '2018-04-20', 49.99, N'M',    6),
 (12, N'God of War Ragnarök',                     N'Acción-Aventura',  N'PlayStation 5',   '2022-11-09', 69.99, N'M',    6);
SET IDENTITY_INSERT dbo.Videojuego OFF;
GO

/* ---------- Datos de ejemplo: Usuarios (un usuario por rol) ----------
   Clave de prueba de ambos: Clave12345. */
SET IDENTITY_INSERT dbo.Usuarios ON;
INSERT INTO dbo.Usuarios (Id, Correo, ClaveHash, Rol) VALUES
 (1, N'catalogador@gamehub.com', N'$2a$11$qFp1C5A1EuCP3Pa0Q8PPv.Iz2AiUEUEbuH/nqL/fdX7w..clkL3am', N'Catalogador'),
 (2, N'curador@gamehub.com',     N'$2a$11$4c08y2KEh8gINhFNNmnMwuzQD7pReBgY13F/iCcT8vZZ0HOTJvzEe', N'Curador');
SET IDENTITY_INSERT dbo.Usuarios OFF;
GO

SELECT e.Id, e.Nombre, e.Pais, COUNT(v.Id) AS TotalVideojuegos
FROM dbo.Estudio e
LEFT JOIN dbo.Videojuego v ON v.EstudioId = e.Id
GROUP BY e.Id, e.Nombre, e.Pais
ORDER BY e.Id;
GO

SELECT Id, Correo, Rol FROM dbo.Usuarios;
GO