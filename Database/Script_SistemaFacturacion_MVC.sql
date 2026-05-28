-- Script de base de datos - Saber 3 MVC con acceso a datos
-- Autor: Edwar Ferney Mosquera Mosquera

IF DB_ID('SistemaFacturacionMVC') IS NULL
    CREATE DATABASE SistemaFacturacionMVC;
GO

USE SistemaFacturacionMVC;
GO

IF OBJECT_ID('TBLPRODUCTOS', 'U') IS NOT NULL DROP TABLE TBLPRODUCTOS;
IF OBJECT_ID('TBLCATEGORIAS', 'U') IS NOT NULL DROP TABLE TBLCATEGORIAS;
IF OBJECT_ID('TBLCLIENTES', 'U') IS NOT NULL DROP TABLE TBLCLIENTES;
IF OBJECT_ID('TBLEMPLEADO', 'U') IS NOT NULL DROP TABLE TBLEMPLEADO;
GO

CREATE TABLE TBLEMPLEADO
(
    IDEmpleado INT IDENTITY(1,1) PRIMARY KEY,
    Nombre     VARCHAR(100) NOT NULL,
    Apellido   VARCHAR(100) NULL,
    Documento  VARCHAR(50)  NOT NULL,
    Telefono   VARCHAR(50)  NULL,
    Direccion  VARCHAR(200) NULL,
    Correo     VARCHAR(150) NULL,
    Cargo      VARCHAR(100) NULL,
    Estado     BIT NOT NULL DEFAULT(1)
);

CREATE TABLE TBLCLIENTES
(
    IDCliente  INT IDENTITY(1,1) PRIMARY KEY,
    Nombre     VARCHAR(150) NOT NULL,
    Documento  VARCHAR(50)  NOT NULL,
    Telefono   VARCHAR(50)  NULL,
    Direccion  VARCHAR(200) NULL,
    Correo     VARCHAR(150) NULL,
    Estado     BIT NOT NULL DEFAULT(1)
);

CREATE TABLE TBLCATEGORIAS
(
    IDCategoria INT IDENTITY(1,1) PRIMARY KEY,
    Nombre      VARCHAR(100) NOT NULL,
    Descripcion VARCHAR(200) NULL,
    Estado      BIT NOT NULL DEFAULT(1)
);

CREATE TABLE TBLPRODUCTOS
(
    IDProducto  INT IDENTITY(1,1) PRIMARY KEY,
    Nombre      VARCHAR(150)  NOT NULL,
    Descripcion VARCHAR(250)  NULL,
    Precio      DECIMAL(18,2) NOT NULL,
    Stock       INT           NOT NULL,
    IDCategoria INT           NOT NULL,
    Estado      BIT NOT NULL DEFAULT(1),
    CONSTRAINT FK_TBLPRODUCTOS_CATEGORIA
        FOREIGN KEY (IDCategoria) REFERENCES TBLCATEGORIAS(IDCategoria)
);
GO

INSERT INTO TBLEMPLEADO (Nombre, Apellido, Documento, Telefono, Direccion, Correo, Cargo, Estado) VALUES
('Edwar',   'Mosquera',  '100100100', '3001112233', 'Bogotá', 'edwar@empresa.com',  'Administrador', 1),
('Pedro',   'López',     '200200200', '3102223344', 'Medellín', 'pedro@empresa.com', 'Vendedor',      1),
('Laura',   'Fernández', '300300300', '3203334455', 'Cali',     'laura@empresa.com', 'Cajero',        1);
GO

INSERT INTO TBLCLIENTES (Nombre, Documento, Telefono, Direccion, Correo, Estado) VALUES
('Juan Pérez',       '123456789', '3001234567', 'Calle 10 #5-20', 'juan@gmail.com',   1),
('María Gómez',      '987654321', '3017654321', 'Av 30 #12-45',   'maria@gmail.com',  1),
('Carlos Rodríguez', '111222333', '3109998877', 'Cra 5 #20-10',   'carlos@gmail.com', 1);
GO

INSERT INTO TBLCATEGORIAS (Nombre, Descripcion, Estado) VALUES
('Electrónica', 'Dispositivos y tecnología', 1),
('Hogar',       'Artículos para el hogar',   1),
('Papelería',   'Útiles de oficina',         1);
GO

INSERT INTO TBLPRODUCTOS (Nombre, Descripcion, Precio, Stock, IDCategoria, Estado) VALUES
('Mouse inalámbrico',    'Mouse óptico USB',           55000.00, 30, 1, 1),
('Teclado mecánico',     'Teclado RGB',               220000.00, 15, 1, 1),
('Sartén antiadherente', 'Sartén 24 cm',               78000.00, 25, 2, 1),
('Cuaderno 100 hojas',   'Cuaderno universitario',     7000.00,100, 3, 1);
GO

SELECT 'TBLEMPLEADO'  AS Tabla, COUNT(*) AS Registros FROM TBLEMPLEADO  UNION ALL
SELECT 'TBLCLIENTES',  COUNT(*) FROM TBLCLIENTES  UNION ALL
SELECT 'TBLPRODUCTOS', COUNT(*) FROM TBLPRODUCTOS;
GO
