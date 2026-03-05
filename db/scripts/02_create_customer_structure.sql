/*
 * Script: 02_create_customer_structure.sql
 * Autor: Gemini CLI (Senior Database Architect)
 * Fecha: 2026-02-27
 * Motor: Microsoft SQL Server 2022 Express
 * Base de Datos: UTM_DeveloperCE
 * Descripción: Creación de la estructura para la entidad 'Customer' y datos de prueba.
 */

USE UTM_DeveloperCE;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

-- =============================================
-- 1. Tabla: Customer
-- Descripción: Almacena la información de los clientes del sistema.
-- Arquitectura: Alineada con el dominio Clean Architecture.
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Customer]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Customer] (
        [CustomerId] INT IDENTITY(1,1) NOT NULL,
        [FullName]   NVARCHAR(150) NOT NULL,
        [Email]      NVARCHAR(255) NOT NULL,
        [IsActive]   BIT NOT NULL DEFAULT 1,
        
        -- Clave Primaria para eficiencia en indexación
        CONSTRAINT [PK_Customer] PRIMARY KEY CLUSTERED ([CustomerId] ASC),
        
        -- Restricción UNIQUE para búsquedas rápidas por email
        CONSTRAINT [UQ_Customer_Email] UNIQUE NONCLUSTERED ([Email] ASC),
        
        -- Restricción CHECK para asegurar integridad básica
        CONSTRAINT [CK_Customer_Email_NotEmpty] CHECK (LEN(LTRIM(RTRIM([Email]))) > 0)
    );

    PRINT 'Tabla [dbo].[Customer] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [dbo].[Customer] ya existe.';
END

-- =============================================
-- 2. Índice Optimizado
-- Descripción: Refuerza la búsqueda por Email.
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = N'IX_Customer_Email' AND object_id = OBJECT_ID(N'[dbo].[Customer]'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_Customer_Email] ON [dbo].[Customer] ([Email] ASC);
    PRINT 'Índice [IX_Customer_Email] creado.';
END

-- =============================================
-- 3. Datos de Prueba (Semilla)
-- Descripción: Inserta 20 registros si la tabla está vacía.
-- =============================================
IF NOT EXISTS (SELECT TOP 1 1 FROM [dbo].[Customer])
BEGIN
    INSERT INTO [dbo].[Customer] ([FullName], [Email], [IsActive])
    VALUES 
    (N'Juan Pérez', N'juan.perez@example.com', 1),
    (N'María García', N'maria.garcia@example.com', 1),
    (N'Carlos Rodríguez', N'carlos.rod@example.com', 1),
    (N'Ana Martínez', N'ana.mtz@example.com', 0),
    (N'Luis Hernández', N'luis.hdez@example.com', 1),
    (N'Laura López', N'laura.lopez@example.com', 1),
    (N'Diego González', N'diego.gonz@example.com', 1),
    (N'Sofía Pérez', N'sofia.perez@example.com', 1),
    (N'Javier Sánchez', N'javier.sanchez@example.com', 0),
    (N'Elena Ramírez', N'elena.ramirez@example.com', 1),
    (N'Ricardo Torres', N'ricardo.torres@example.com', 1),
    (N'Patricia Flores', N'patricia.flores@example.com', 1),
    (N'Fernando Gómez', N'fernando.gomez@example.com', 0),
    (N'Isabel Díaz', N'isabel.diaz@example.com', 1),
    (N'Roberto Morales', N'roberto.morales@example.com', 1),
    (N'Mónica Vázquez', N'monica.vaz@example.com', 1),
    (N'Gabriel Castro', N'gabriel.castro@example.com', 1),
    (N'Silvia Ortiz', N'silvia.ortiz@example.com', 0),
    (N'Andrés Silva', N'andres.silva@example.com', 1),
    (N'Beatriz Luna', N'beatriz.luna@example.com', 1);

    PRINT 'Se insertaron 20 registros de prueba en [dbo].[Customer].';
END
ELSE
BEGIN
    PRINT 'La tabla [dbo].[Customer] ya contiene datos, se omitió el sembrado.';
END

COMMIT TRANSACTION;
GO
