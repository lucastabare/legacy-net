CREATE TABLE Obras (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(200) NOT NULL,
    Ubicacion NVARCHAR(200) NOT NULL
);

CREATE TABLE TiposDocumento (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(200) NOT NULL,
    RequiereFechaVencimiento BIT NOT NULL DEFAULT 0
);

CREATE TABLE Usuarios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    NombreUsuario NVARCHAR(100) NOT NULL UNIQUE,
    Clave NVARCHAR(200) NOT NULL,
    NombreCompleto NVARCHAR(200) NOT NULL,
    Rol INT NOT NULL
);

CREATE TABLE Documentos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ObraId INT NOT NULL,
    TipoDocumentoId INT NOT NULL,
    Nombre NVARCHAR(200) NOT NULL,
    Descripcion NVARCHAR(500) NULL,
    FechaCarga DATETIME NOT NULL DEFAULT GETDATE(),
    FechaVencimiento DATE NULL,
    UsuarioCargaId INT NOT NULL,
    CONSTRAINT FK_Documentos_Obras FOREIGN KEY (ObraId) REFERENCES Obras(Id),
    CONSTRAINT FK_Documentos_TiposDocumento FOREIGN KEY (TipoDocumentoId) REFERENCES TiposDocumento(Id),
    CONSTRAINT FK_Documentos_Usuarios FOREIGN KEY (UsuarioCargaId) REFERENCES Usuarios(Id)
);

CREATE INDEX IX_Documentos_ObraId ON Documentos(ObraId);
CREATE INDEX IX_Documentos_FechaVencimiento ON Documentos(FechaVencimiento);

INSERT INTO TiposDocumento (Nombre, RequiereFechaVencimiento) VALUES
    ('Certificado de obra', 1),
    ('Póliza de seguro', 1),
    ('Plano de obra', 0),
    ('Acta de inicio', 0),
    ('Habilitación municipal', 1);

INSERT INTO Obras (Nombre, Ubicacion) VALUES
    ('Autopista Norte Tramo II', 'Buenos Aires'),
    ('Puente Río Colorado', 'Mendoza'),
    ('Escuela Técnica N°5', 'Córdoba');

INSERT INTO Usuarios (NombreUsuario, Clave, NombreCompleto, Rol) VALUES
    ('admin', 'admin123', 'Administrador General', 1),
    ('operador', 'oper123', 'Juan Operador', 2),
    ('consultor', 'cons123', 'María Consultora', 3);
