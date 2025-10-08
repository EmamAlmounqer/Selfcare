-- =============================================
-- MNP Details Fk constraint removal
-- Description: Remove foreign key constraint from MNP_Details table
-- Focus: MNP_Details
-- =============================================
BEGIN TRANSACTION;

ALTER TABLE MNP_Details
DROP CONSTRAINT FK_MNP_Details_MNP_Details;

COMMIT TRANSACTION;