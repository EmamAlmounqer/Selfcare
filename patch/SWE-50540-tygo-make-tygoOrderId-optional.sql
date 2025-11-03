USE [VMWSC];
GO

-- 1️⃣ Drop the unique constraint if it still exists
IF EXISTS (
    SELECT 1 FROM sys.objects 
    WHERE name = 'UQ_TygoOrders_TygoOrderId' 
    AND type = 'UQ'
)
BEGIN
    ALTER TABLE [dbo].[TygoOrders]
    DROP CONSTRAINT [UQ_TygoOrders_TygoOrderId];
END
GO

-- 2️⃣ Drop the unique index too (in case it’s still there)
IF EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'UQ_TygoOrders_TygoOrderId' 
      AND object_id = OBJECT_ID('dbo.TygoOrders')
)
BEGIN
    DROP INDEX [UQ_TygoOrders_TygoOrderId] ON [dbo].[TygoOrders];
END
GO

-- 3️⃣ Now alter the column to allow NULLs
ALTER TABLE [dbo].[TygoOrders]
ALTER COLUMN [TygoOrderId] NVARCHAR(100) NULL;
GO

-- 4️⃣ Recreate the filtered unique index so non-null TygoOrderIds stay unique
CREATE UNIQUE NONCLUSTERED INDEX [UQ_TygoOrders_TygoOrderId]
ON [dbo].[TygoOrders]([TygoOrderId])
WHERE [TygoOrderId] IS NOT NULL;
GO