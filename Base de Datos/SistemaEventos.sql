-- ============================================
-- SCRIPT: SistemaEventos.sql
-- DESCRIPCION: Creacion de base de datos y tablas
--              para el Sistema de Gestion de Eventos
-- ============================================

CREATE DATABASE SistemaEventos;
GO

USE SistemaEventos;
GO

-- ============================================
-- TABLA: Clientes
-- ============================================
CREATE TABLE Clientes (
    IdCliente INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Telefono VARCHAR(20) NOT NULL,
    Email VARCHAR(100) NOT NULL,
    Direccion VARCHAR(200) NOT NULL
);
GO

-- ============================================
-- TABLA: Servicios
-- ============================================
CREATE TABLE Servicios (
    IdServicio INT IDENTITY(1,1) PRIMARY KEY,
    NombreServicio VARCHAR(100) NOT NULL,
    Descripcion VARCHAR(300) NULL,
    Precio DECIMAL(10,2) NOT NULL
);
GO

-- ============================================
-- TABLA: Eventos
-- ============================================
CREATE TABLE Eventos (
    IdEvento INT IDENTITY(1,1) PRIMARY KEY,
    IdCliente INT NOT NULL,
    TipoEvento VARCHAR(50) NOT NULL,
    FechaEvento DATE NOT NULL,
    HoraInicio TIME NOT NULL,
    HoraFin TIME NOT NULL,
    Lugar VARCHAR(200) NOT NULL,
    Descripcion VARCHAR(300) NULL,
    Estado VARCHAR(20) NOT NULL DEFAULT 'Programado',
    CONSTRAINT FK_Eventos_Clientes FOREIGN KEY (IdCliente) REFERENCES Clientes(IdCliente)
);
GO

-- ============================================
-- TABLA: Reservaciones
-- ============================================
CREATE TABLE Reservaciones (
    IdReservacion INT IDENTITY(1,1) PRIMARY KEY,
    IdEvento INT NOT NULL,
    FechaReservacion DATETIME NOT NULL DEFAULT GETDATE(),
    Estado VARCHAR(20) NOT NULL DEFAULT 'Confirmada',
    Notas VARCHAR(300) NULL,
    CONSTRAINT FK_Reservaciones_Eventos FOREIGN KEY (IdEvento) REFERENCES Eventos(IdEvento)
);
GO

-- ============================================
-- TABLA: Contratos
-- ============================================
CREATE TABLE Contratos (
    IdContrato INT IDENTITY(1,1) PRIMARY KEY,
    IdEvento INT NOT NULL,
    MontoTotal DECIMAL(10,2) NOT NULL,
    FechaContrato DATETIME NOT NULL DEFAULT GETDATE(),
    Estado VARCHAR(20) NOT NULL DEFAULT 'Activo',
    Condiciones VARCHAR(500) NULL,
    CONSTRAINT FK_Contratos_Eventos FOREIGN KEY (IdEvento) REFERENCES Eventos(IdEvento)
);
GO

-- ============================================
-- INSERCION DE DATOS DE EJEMPLO
-- ============================================

-- Clientes
INSERT INTO Clientes (Nombre, Telefono, Email, Direccion) VALUES
('Juan Perez', '809-555-0101', 'juan.perez@email.com', 'Calle Principal #123, Santo Domingo'),
('Maria Rodriguez', '809-555-0102', 'maria.rodriguez@email.com', 'Av. Independencia #456, Santo Domingo'),
('Carlos Lopez', '829-555-0103', 'carlos.lopez@email.com', 'Calle Secundaria #789, Santiago'),
('Ana Martinez', '849-555-0104', 'ana.martinez@email.com', 'Av. Central #321, La Romana'),
('Pedro Sanchez', '809-555-0105', 'pedro.sanchez@email.com', 'Calle Los Pinos #654, Puerto Plata');
GO

-- Servicios
INSERT INTO Servicios (NombreServicio, Descripcion, Precio) VALUES
('Salon Principal', 'Salon con capacidad para 200 personas, equipo de sonido e iluminacion', 25000.00),
('Catering Basico', 'Servicio de buffet para 50 personas, incluye bebidas', 15000.00),
('Catering Premium', 'Servicio de cena formal para 100 personas, barra libre', 35000.00),
('Decoracion Floral', 'Arreglos florales personalizados para el evento', 8000.00),
('Fotografia y Video', 'Cobertura fotografica y video profesional 8 horas', 12000.00),
('Animacion Musical', 'DJ en vivo con equipo de sonido profesional', 10000.00),
('Iluminacion Especial', 'Iluminacion decorativa LED con efectos especiales', 7000.00);
GO

-- Eventos
INSERT INTO Eventos (IdCliente, TipoEvento, FechaEvento, HoraInicio, HoraFin, Lugar, Descripcion, Estado) VALUES
(1, 'Boda', '2026-09-15', '15:00:00', '23:00:00', 'Salon Principal', 'Boda de Juan Perez y Maria Rodriguez', 'Programado'),
(2, 'Cumpleanos', '2026-08-20', '18:00:00', '22:00:00', 'Salon Secundario', 'Fiesta de cumpleanos infantil', 'Programado'),
(3, 'Empresarial', '2026-07-10', '08:00:00', '17:00:00', 'Centro de Convenciones', 'Conferencia anual de ventas', 'Confirmado'),
(4, 'Boda', '2026-10-01', '14:00:00', '22:00:00', 'Jardin Botanico', 'Boda al aire libre', 'Programado'),
(5, 'Graduacion', '2026-11-25', '17:00:00', '21:00:00', 'Salon Principal', 'Fiesta de graduacion universitaria', 'Programado');
GO

-- Reservaciones
INSERT INTO Reservaciones (IdEvento, Estado, Notas) VALUES
(1, 'Confirmada', 'Reservacion confirmada con deposito del 50%'),
(2, 'Confirmada', 'Reservacion confirmada, pendiente de menu infantil'),
(3, 'Confirmada', 'Reservacion confirmada, incluye equipo audiovisual'),
(4, 'Pendiente', 'Reservacion pendiente de confirmacion'),
(5, 'Confirmada', 'Confirmado con catering premium');
GO

-- Contratos
INSERT INTO Contratos (IdEvento, MontoTotal, Estado, Condiciones) VALUES
(1, 95000.00, 'Activo', 'Pago inicial 50% al firmar, saldo 7 dias antes del evento. Penalidad por cancelacion 30%'),
(2, 23000.00, 'Activo', 'Pago total al momento de la reservacion. Incluye decoracion basica'),
(3, 80000.00, 'Activo', 'Facturacion corporativa a 30 dias. Incluye coffee break'),
(4, 110000.00, 'Borrador', 'Contrato pendiente de revision por cliente'),
(5, 47000.00, 'Activo', 'Pago 50% al firmar, 50% el dia del evento. Catering premium incluido');
GO

PRINT 'Base de datos SistemaEventos creada exitosamente.';
GO
