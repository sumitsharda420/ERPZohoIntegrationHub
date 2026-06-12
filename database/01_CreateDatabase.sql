-- ERP Zoho Integration Hub - Database Setup Script
-- Target: SQL Server LocalDB or SQL Server Express

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'ERPZohoIntegrationHub')
BEGIN
    CREATE DATABASE [ERPZohoIntegrationHub];
END
GO

USE [ERPZohoIntegrationHub];
GO

-- Tables are created automatically by Entity Framework Core migrations.
-- Run the application once, or execute:
--   dotnet ef database update --project src/ERPZohoIntegrationHub

PRINT 'Database ERPZohoIntegrationHub is ready. Apply EF migrations to create schema.';
