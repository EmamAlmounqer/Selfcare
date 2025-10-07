-- =============================================
-- Tygo Integration Database Schema v2.0
-- Description: Lean TygoOrders table with minimal schema changes
-- Focus: Only essential Tygo-specific fields, leverage existing tables
-- =============================================

-- Check if script has already been run
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'TygoOrders')
BEGIN
    PRINT 'Starting Tygo Integration v2.0 Database Schema Creation...'
    
    -- =============================================
    -- 1. Create Lean TygoOrders Master Table
    -- =============================================
    PRINT 'Creating TygoOrders master table...'
    
    CREATE TABLE [dbo].[TygoOrders] (
        -- Primary Key
        [ID] int IDENTITY(1,1) NOT NULL,
        
        -- Core Order Identifiers (Internal Generation)
        [VirginOrderId] nvarchar(100) NOT NULL,             -- ProviderOrderId (generated internally)
        [VirginCheckoutId] nvarchar(100) NOT NULL,          -- ProviderCheckoutId (generated internally)
        [TygoOrderId] nvarchar(100) NOT NULL,               -- Generated internally for tracking
        [TygoCheckoutId] nvarchar(100) NULL,                -- From ConfirmOrderPayment request
        [TygoTransactionId] nvarchar(100) NULL,             -- From ConfirmOrderPayment request
        
        -- Foreign Keys to Link Existing Tables (Source of Truth)
        [RegID] int NOT NULL,                               -- FK to Registration
        [BookedNumberID] int NOT NULL,                      -- FK to Booked_Numbers
        [ServicePaymentID] int NULL,                        -- FK to ServicePayment (after payment)
        [ESimDetailsID] int NULL,                           -- FK to ESimDetails (after activation)
        [OtpID] int NULL,                                   -- FK to OTP table
        
        -- Order Management (Tygo-Specific)
        [OrderStatus] int NOT NULL DEFAULT 1,               -- 1=Pending, 2=PaymentConfirmed, 3=Activated, 4=Cancelled, 5=Failed
        [PlanID] nvarchar(50) NOT NULL,                     -- From request payload
        [SimTypeId] int NOT NULL DEFAULT 1,                 -- Always 1 for eSIM
        [ExpiresAt] datetime NOT NULL,                      -- Order expiry timestamp
        
        -- Tygo-Specific Data (Not stored elsewhere)
        [FeesJson] nvarchar(MAX) NULL,                      -- Store fees array as JSON for bookkeeping
        [TotalAmount] decimal(18,2) NULL,                   -- Total order amount
        [PaymentEntityType] nvarchar(50) NULL,              -- VISA, MASTERCARD, etc. (from ConfirmOrderPayment)
        [PaymentDate] datetime NULL,                        -- Payment confirmation date
        
        -- Activation Information
        [NafathTransactionId] nvarchar(100) NULL,           -- For activation step
        [ActivationStatus] int NULL,                        -- 0=NotStarted, 1=InProgress, 2=Completed, 3=Failed
        
        -- Audit Fields
        [CreatedAt] datetime NOT NULL DEFAULT GETDATE(),
        [UpdatedAt] datetime NOT NULL DEFAULT GETDATE(),
        [RowVersion] timestamp NOT NULL,
        
        -- Constraints
        CONSTRAINT [PK_TygoOrders] PRIMARY KEY ([ID]),
        CONSTRAINT [UQ_TygoOrders_VirginOrderId] UNIQUE ([VirginOrderId]),
        CONSTRAINT [UQ_TygoOrders_VirginCheckoutId] UNIQUE ([VirginCheckoutId]),
        CONSTRAINT [UQ_TygoOrders_TygoOrderId] UNIQUE ([TygoOrderId]),
        CONSTRAINT [FK_TygoOrders_Registration] FOREIGN KEY ([RegID]) REFERENCES [Registration]([ID]),
        CONSTRAINT [FK_TygoOrders_BookedNumbers] FOREIGN KEY ([BookedNumberID]) REFERENCES [Booked_Numbers]([ID]),
        CONSTRAINT [FK_TygoOrders_ServicePayment] FOREIGN KEY ([ServicePaymentID]) REFERENCES [ServicePayment]([ID]),
        CONSTRAINT [FK_TygoOrders_ESimDetails] FOREIGN KEY ([ESimDetailsID]) REFERENCES [ESimDetails]([ID]),
        CONSTRAINT [FK_TygoOrders_OTP] FOREIGN KEY ([OtpID]) REFERENCES [OTP]([Id])
    );
    
    PRINT 'TygoOrders table created successfully.'
    
    -- =============================================
    -- 2. Extend ESimDetails Table for SMDP Only
    -- =============================================
    PRINT 'Extending ESimDetails table for SMDP data...'
    
    -- Only add SMDP_URL field as it's the only missing field needed
    IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'ESimDetails' AND COLUMN_NAME = 'SMDP_URL')
    BEGIN
        ALTER TABLE [dbo].[ESimDetails] ADD [SMDP_URL] nvarchar(500) NULL;
        PRINT 'Added SMDP_URL to ESimDetails table.'
    END
    ELSE
    BEGIN
        PRINT 'SMDP_URL already exists in ESimDetails table.'
    END
    
    PRINT 'ESimDetails table extended successfully.'
    
   
    
    -- =============================================
    -- 3. Verification
    -- =============================================
    PRINT 'Running verification queries...'
    
    -- Verify table creation
    SELECT 'TygoOrders' as TableName, COUNT(*) as RecordCount FROM [dbo].[TygoOrders];
    
    -- Verify column additions
    SELECT 
        TABLE_NAME,
        COLUMN_NAME,
        DATA_TYPE,
        IS_NULLABLE
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME IN ('Registration', 'ESimDetails') 
        AND COLUMN_NAME IN ('CustomerID', 'SMDP_URL')
    ORDER BY TABLE_NAME, COLUMN_NAME;
    
    -- Verify foreign keys
    SELECT 
        fk.name AS ForeignKeyName,
        tp.name AS ParentTable,
        tr.name AS ReferencedTable
    FROM sys.foreign_keys fk
        INNER JOIN sys.tables tp ON fk.parent_object_id = tp.object_id
        INNER JOIN sys.tables tr ON fk.referenced_object_id = tr.object_id
    WHERE tp.name = 'TygoOrders';
    
    PRINT 'Database schema v2.0 creation completed successfully!'
    PRINT 'Key Design Principles:'
    PRINT '- TygoOrders table is lean and acts as reference/coordinator'
    PRINT '- Existing tables (Registration, Booked_Numbers, etc.) are source of truth'
    PRINT '- Only Tygo-specific data stored in TygoOrders'
    PRINT '- Minimal schema changes - only SMDP_URL added to ESimDetails'
    
END
ELSE
BEGIN
    PRINT 'Tygo Integration v2.0 tables already exist. Schema has been previously applied.'
    
    -- Show existing table info
    SELECT 
        TABLE_NAME,
        TABLE_TYPE
    FROM INFORMATION_SCHEMA.TABLES 
    WHERE TABLE_NAME = 'TygoOrders'
    ORDER BY TABLE_NAME;
END

-- =============================================
-- End of Script
-- =============================================
PRINT 'Tygo Integration v2.0 Database Schema Script Completed.'
PRINT 'Script Version: 2.0'
PRINT 'Execution Date: ' + CONVERT(VARCHAR, GETDATE(), 120)
