-- =============================================
-- Tygo Service - Consolidated Database Patch
-- Description: Complete database schema for Tygo service
-- Includes: Base schema + all incremental updates
-- Version: v1.0 (Consolidated)
-- =============================================

USE [VMWSC.Digital];
GO

BEGIN TRANSACTION;

-- =============================================
-- 1. Create TygoOrders Table (Base Schema v2.0)
-- =============================================
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'TygoOrders')
BEGIN
    PRINT 'Creating TygoOrders master table...';
    
    CREATE TABLE [dbo].[TygoOrders] (
        -- Primary Key
        [ID] int IDENTITY(1,1) NOT NULL,
        
        -- Core Order Identifiers (Internal Generation)
        [VirginOrderId] nvarchar(100) NOT NULL,
        [VirginCheckoutId] nvarchar(100) NOT NULL,
        [TygoOrderId] nvarchar(100) NULL,  -- Made nullable per SWE-50540
        [TygoCheckoutId] nvarchar(100) NULL,
        [TygoTransactionId] nvarchar(100) NULL,
        
        -- Foreign Keys to Link Existing Tables
        [RegID] int NOT NULL,
        [BookedNumberID] int NOT NULL,
        [ServicePaymentID] int NULL,
        [ESimDetailsID] int NULL,
        [OtpID] int NULL,
        
        -- Order Management (Tygo-Specific)
        [OrderStatus] int NOT NULL DEFAULT 1,
        [PlanID] nvarchar(50) NOT NULL,
        [SimTypeId] int NOT NULL DEFAULT 1,
        [ExpiresAt] datetime NOT NULL,
        
        -- Tygo-Specific Data
        [FeesJson] nvarchar(MAX) NULL,
        [TotalAmount] decimal(18,2) NULL,
        [PaymentEntityType] nvarchar(50) NULL,
        [PaymentDate] datetime NULL,
        
        -- Activation Information
        [NafathTransactionId] nvarchar(100) NULL,
        [ActivationStatus] int NULL,
        
        -- Additional Columns (from patches v3 and v4)
        [IsOtpVerified] bit NULL DEFAULT 0,
        [UserSelectedPlanID] int NULL,
        
        -- Audit Fields
        [CreatedAt] datetime NOT NULL DEFAULT GETDATE(),
        [UpdatedAt] datetime NOT NULL DEFAULT GETDATE(),
        [RowVersion] timestamp NOT NULL,
        
        -- Constraints
        CONSTRAINT [PK_TygoOrders] PRIMARY KEY ([ID]),
        CONSTRAINT [UQ_TygoOrders_VirginOrderId] UNIQUE ([VirginOrderId]),
        CONSTRAINT [UQ_TygoOrders_VirginCheckoutId] UNIQUE ([VirginCheckoutId]),
        CONSTRAINT [FK_TygoOrders_Registration] FOREIGN KEY ([RegID]) REFERENCES [Registration]([ID]),
        CONSTRAINT [FK_TygoOrders_BookedNumbers] FOREIGN KEY ([BookedNumberID]) REFERENCES [Booked_Numbers]([ID]),
        CONSTRAINT [FK_TygoOrders_ServicePayment] FOREIGN KEY ([ServicePaymentID]) REFERENCES [ServicePayment]([ID]),
        CONSTRAINT [FK_TygoOrders_ESimDetails] FOREIGN KEY ([ESimDetailsID]) REFERENCES [ESimDetails]([ID]),
        CONSTRAINT [FK_TygoOrders_OTP] FOREIGN KEY ([OtpID]) REFERENCES [OTP]([Id])
    );
    
    -- Filtered unique index for TygoOrderId (nullable but unique when not null)
    CREATE UNIQUE NONCLUSTERED INDEX [UQ_TygoOrders_TygoOrderId]
    ON [dbo].[TygoOrders]([TygoOrderId])
    WHERE [TygoOrderId] IS NOT NULL;
    
    -- Foreign key for UserSelectedPlan (if table exists)
    IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'UserSelectedPlan')
    BEGIN
        ALTER TABLE [dbo].[TygoOrders]
        ADD CONSTRAINT [FK_TygoOrders_UserSelectedPlan]
        FOREIGN KEY ([UserSelectedPlanID]) REFERENCES [dbo].[UserSelectedPlan]([ID]);
    END
    
    PRINT 'TygoOrders table created successfully.';
END
ELSE
BEGIN
    PRINT 'TygoOrders table already exists. Applying incremental updates...';
    
    -- =============================================
    -- 2. Add IsOtpVerified column (if missing)
    -- =============================================
    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                   WHERE TABLE_NAME = 'TygoOrders' AND COLUMN_NAME = 'IsOtpVerified')
    BEGIN
        ALTER TABLE [dbo].[TygoOrders]
        ADD [IsOtpVerified] bit NULL DEFAULT 0;
        PRINT 'Added IsOtpVerified column to TygoOrders.';
    END
    
    -- =============================================
    -- 3. Add UserSelectedPlanID column (if missing)
    -- =============================================
    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                   WHERE TABLE_NAME = 'TygoOrders' AND COLUMN_NAME = 'UserSelectedPlanID')
    BEGIN
        ALTER TABLE [dbo].[TygoOrders]
        ADD [UserSelectedPlanID] int NULL;
        PRINT 'Added UserSelectedPlanID column to TygoOrders.';
        
        -- Add foreign key constraint if UserSelectedPlan table exists
        IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'UserSelectedPlan')
        BEGIN
            IF NOT EXISTS (SELECT * FROM sys.foreign_keys 
                          WHERE name = 'FK_TygoOrders_UserSelectedPlan')
            BEGIN
                ALTER TABLE [dbo].[TygoOrders]
                ADD CONSTRAINT [FK_TygoOrders_UserSelectedPlan]
                FOREIGN KEY ([UserSelectedPlanID]) REFERENCES [dbo].[UserSelectedPlan]([ID]);
                PRINT 'Added FK_TygoOrders_UserSelectedPlan foreign key constraint.';
            END
        END
    END
    
    -- =============================================
    -- 4. Make TygoOrderId nullable (if not already)
    -- =============================================
    IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'TygoOrders' AND COLUMN_NAME = 'TygoOrderId'
               AND IS_NULLABLE = 'NO')
    BEGIN
        -- Drop unique constraint if exists
        IF EXISTS (SELECT * FROM sys.objects 
                   WHERE name = 'UQ_TygoOrders_TygoOrderId' AND type = 'UQ')
        BEGIN
            ALTER TABLE [dbo].[TygoOrders]
            DROP CONSTRAINT [UQ_TygoOrders_TygoOrderId];
        END
        
        -- Drop unique index if exists
        IF EXISTS (SELECT * FROM sys.indexes 
                   WHERE name = 'UQ_TygoOrders_TygoOrderId' 
                   AND object_id = OBJECT_ID('dbo.TygoOrders'))
        BEGIN
            DROP INDEX [UQ_TygoOrders_TygoOrderId] ON [dbo].[TygoOrders];
        END
        
        -- Make column nullable
        ALTER TABLE [dbo].[TygoOrders]
        ALTER COLUMN [TygoOrderId] NVARCHAR(100) NULL;
        
        -- Recreate filtered unique index
        CREATE UNIQUE NONCLUSTERED INDEX [UQ_TygoOrders_TygoOrderId]
        ON [dbo].[TygoOrders]([TygoOrderId])
        WHERE [TygoOrderId] IS NOT NULL;
        
        PRINT 'Made TygoOrderId column nullable.';
    END
END

-- =============================================
-- 5. Extend ESimDetails Table for SMDP URL
-- =============================================
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'ESimDetails' AND COLUMN_NAME = 'SMDP_URL')
BEGIN
    ALTER TABLE [dbo].[ESimDetails] ADD [SMDP_URL] nvarchar(500) NULL;
    PRINT 'Added SMDP_URL to ESimDetails table.';
END

-- =============================================
-- 6. Update TygoConfigurations (if needed)
-- =============================================
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'TygoConfigurations')
BEGIN
    UPDATE [dbo].[TygoConfigurations]
    SET [value] = '00:00 03:00'
    WHERE [key] = 'maintenance_window'; -- Adjust key name as needed
    PRINT 'Updated TygoConfigurations.';
END

COMMIT TRANSACTION;

PRINT 'Tygo Service database patch completed successfully!';
PRINT 'Script Version: Consolidated v1.0';
PRINT 'Execution Date: ' + CONVERT(VARCHAR, GETDATE(), 120);
GO

