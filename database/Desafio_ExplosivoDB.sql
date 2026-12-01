IF DB_ID(N'Desafio_ExplosivoDB') IS NULL
    CREATE DATABASE Desafio_ExplosivoDB;
GO

USE Desafio_ExplosivoDB;
GO

CREATE TABLE Usuarios (
    NombreUsuario VARCHAR(50) NOT NULL PRIMARY KEY,
    [Contraseña] VARCHAR(100) NOT NULL
);
GO

CREATE TABLE Estadisticas (
    NombreUsuario VARCHAR(50) NOT NULL PRIMARY KEY,
    Victorias INT NOT NULL DEFAULT 0,
    Derrotas INT NOT NULL DEFAULT 0,
    MejorTiempoFacil INT NULL,
    MejorTiempoMedio INT NULL,
    MejorTiempoDificil INT NULL,
    CONSTRAINT FK_Estadisticas_Usuarios FOREIGN KEY (NombreUsuario)
        REFERENCES Usuarios(NombreUsuario)
);
GO
