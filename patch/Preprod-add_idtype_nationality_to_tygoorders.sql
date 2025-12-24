USE [VMWSC.Digital]
GO

-- Add IDType column to TygoOrders table
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.TygoOrders') AND name = N'IDType')
BEGIN
    ALTER TABLE [dbo].[TygoOrders]
    ADD [IDType] INT NULL
    
    PRINT N'IDType column added to TygoOrders table'
END
ELSE
BEGIN
    PRINT N'IDType column already exists in TygoOrders table'
END
GO

-- Add Nationality column to TygoOrders table
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.TygoOrders') AND name = N'Nationality')
BEGIN
    ALTER TABLE [dbo].[TygoOrders]
    ADD [Nationality] INT NULL
    
    PRINT N'Nationality column added to TygoOrders table'
END
ELSE
BEGIN
    PRINT N'Nationality column already exists in TygoOrders table'
END
GO

