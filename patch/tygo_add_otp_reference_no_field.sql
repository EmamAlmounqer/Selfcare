-- =============================================
-- Tygo Service - Add OtpReferenceNo Field
-- Description: Add OtpReferenceNo field to TygoOrders table to store CAS OTP ReferenceNo
-- Version: v1.0
-- =============================================

USE [VMWSC.Digital];
GO

BEGIN TRANSACTION;

-- Add OtpReferenceNo field to TygoOrders table
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'TygoOrders' AND COLUMN_NAME = 'OtpReferenceNo')
BEGIN
    PRINT 'Adding OtpReferenceNo field to TygoOrders table...';
    
    ALTER TABLE [dbo].[TygoOrders]
    ADD [OtpReferenceNo] nvarchar(100) NULL;
    
    PRINT 'OtpReferenceNo field added successfully.';
END
ELSE
BEGIN
    PRINT 'OtpReferenceNo field already exists in TygoOrders table.';
END

COMMIT TRANSACTION;
GO

PRINT 'Database migration completed successfully.';
