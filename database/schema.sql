-- Crea la base de datos ControlEscolar y sus tablas.
-- Se puede correr varias veces: borra las tablas antes de crearlas.
IF DB_ID('ControlEscolar') IS NULL
    CREATE DATABASE ControlEscolar;
GO

USE ControlEscolar;
GO

-- Primero la tabla que depende de las otras dos
DROP TABLE IF EXISTS dbo.Calificaciones;
DROP TABLE IF EXISTS dbo.Alumnos;
DROP TABLE IF EXISTS dbo.Materias;
GO

CREATE TABLE dbo.Alumnos (
    Id              INT IDENTITY(1,1) CONSTRAINT PK_Alumnos PRIMARY KEY,
    NMcontrol       CHAR(8)       NOT NULL CONSTRAINT UQ_Alumnos_NMcontrol UNIQUE, -- Registro único de cada alumno
    Nombre          NVARCHAR(60)  NOT NULL,
    Apellido        NVARCHAR(60)  NOT NULL,
    Correo          NVARCHAR(60)  NOT NULL CONSTRAINT UQ_Alumnos_Correo UNIQUE,    -- Evita dos alumnos con el mismo correo
    Carrera         NVARCHAR(60)  NOT NULL,
    FechaNacimiento DATE          NOT NULL,
    Semestre        INT           NOT NULL
);

CREATE TABLE dbo.Materias (
    Id        INT IDENTITY(1,1) CONSTRAINT PK_Materias PRIMARY KEY,
    Nombre    NVARCHAR(60) NOT NULL,
    Clave     CHAR(8)      NOT NULL CONSTRAINT UQ_Materias_Clave UNIQUE,           -- Identificador de la materia
    Creditos  INT          NOT NULL,
    Semestre  INT          NOT NULL
);

CREATE TABLE dbo.Calificaciones (
    Id         INT IDENTITY(1,1) CONSTRAINT PK_Calificaciones PRIMARY KEY,
    AlumnoId   INT         NOT NULL CONSTRAINT FK_Calificaciones_Alumnos
                           REFERENCES dbo.Alumnos(Id) ON DELETE CASCADE,  -- Se borran las calificaciones si se elimina el alumno
    MateriaId  INT         NOT NULL CONSTRAINT FK_Calificaciones_Materias
                           REFERENCES dbo.Materias(Id),                   -- No deja borrar una materia que ya tiene calificaciones
    Periodo    NVARCHAR(8) NOT NULL,
    Valor      INT         NOT NULL CONSTRAINT CK_Calificaciones_Valor CHECK (Valor BETWEEN 0 AND 100),
    CONSTRAINT UQ_Calificaciones_Alumno_Materia_Periodo
        UNIQUE (AlumnoId, MateriaId, Periodo)                              -- Una calificación por alumno, materia y periodo
);
GO

-- Datos de ejemplo
INSERT INTO dbo.Materias (Nombre, Clave, Creditos, Semestre) VALUES
    (N'Redes de Computadoras', 'SCD-1027', 5, 5),
    (N'Fundamentos de Bases de Datos', 'AEF-1031', 5, 4);
GO