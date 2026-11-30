-- Create Database
CREATE DATABASE MovieDB;
GO

-- Use Database
USE MovieDB;
GO

-- Create Movie Table
CREATE TABLE Movie
(
    MovieId INT IDENTITY(1,1) PRIMARY KEY,
    MovieName NVARCHAR(255) NOT NULL,
    Actors NVARCHAR(MAX) NULL,
    Actresses NVARCHAR(MAX) NULL,
    Director NVARCHAR(255) NOT NULL,
    Producer NVARCHAR(255) NOT NULL,
    ReleaseDate DATETIME NOT NULL,
    Description NVARCHAR(MAX) NULL,
    CreatedDate DATETIME NULL DEFAULT GETDATE(),
    UpdatedDate DATETIME NULL
);
GO