create database GestionReclamosDB;

GO

USE GestionReclamosDB;

CREATE TABLE CategoriaReclamos
(
CategoriaID INT IDENTITY(1,1) PRIMARY KEY,
Nombre NVARCHAR(100) NOT NULL,
Descripcion NVARCHAR(100) NOT NULL,
Estado BIT NOT NULL DEFAULT 1
);

CREATE TABLE EstadoRelamos
(
EstadoID INT IDENTITY(1,1) PRIMARY KEY,
Descripcion NVARCHAR(100) NOT NULL
);

CREATE TABLE Reclamos
(
ReclamoID INT IDENTITY(1,1) PRIMARY KEY,
NumeroReclamo NVARCHAR(30) NOT NULL,
NombreSolicitante NVARCHAR(150) NULL,
Documento NVARCHAR(30) NOT NULL,
Asunto NVARCHAR(150) NOT NULL,
CategoriaID INT NOT NULL,
Descripcion NVARCHAR(MAX) NOT NULL,
EstadoID INT NOT NULL,
FechaRegistro DATETIME NOT NULL DEFAULT GETDATE(),

CONSTRAINT UQ_Reclamos_NumeroReclamo
UNIQUE(NumeroReclamo),

CONSTRAINT FK_Reclamos_Categorias
FOREIGN KEY(CategoriaID)
REFERENCES CategoriaReclamos(CategoriaID),

CONSTRAINT FK_Reclamos_Estados
FOREIGN KEY(EstadoID)
REFERENCES EstadoRelamos(EstadoID)

);

INSERT INTO CategoriaReclamos(Nombre,Descripcion,Estado)
values
('Servicio', 'Problemas con el servicio', 1),
('Facturacion', 'Problemas de facturacion', 1),
('Atencion al cliente', 'Problemas de atencion', 1),
('Otros', 'Otros tipos de reclamos', 1);

INSERT INTO EstadoRelamos(Descripcion)
values
('Pendiente'),
('En Proceso'),
('Resuelto'),
('Cerrado');