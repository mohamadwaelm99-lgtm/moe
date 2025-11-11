/*
    SQL Server setup script for the Windows CRUD demo.
    Execute with an account that has sufficient privileges.
*/

IF DB_ID('DemoDirectory') IS NULL
BEGIN
    PRINT 'Creating database DemoDirectory';
    EXEC('CREATE DATABASE DemoDirectory');
END
GO

USE DemoDirectory;
GO

IF OBJECT_ID('dbo.Customers') IS NULL
BEGIN
    CREATE TABLE dbo.Customers
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(150) NOT NULL,
        DateCreated DATETIME2 NOT NULL DEFAULT SYSDATETIME()
    );

    CREATE UNIQUE INDEX IX_Customers_Email ON dbo.Customers(Email);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Customers)
BEGIN
    INSERT INTO dbo.Customers (FullName, Email)
    VALUES
        (N'Ada Lovelace', N'ada.lovelace@example.com'),
        (N'Grace Hopper', N'grace.hopper@example.com'),
        (N'Alan Turing', N'alan.turing@example.com');
END
GO

/*
    Create a contained database user for the application.
    Replace StrongPassword! with a secure secret before running in production.
*/
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'appUser')
BEGIN
    CREATE USER appUser WITH PASSWORD = N'StrongPassword!42';
    EXEC sp_addrolemember N'db_datareader', N'appUser';
    EXEC sp_addrolemember N'db_datawriter', N'appUser';
END
GO
