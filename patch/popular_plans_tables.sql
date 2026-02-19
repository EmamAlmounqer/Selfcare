-- =============================================
-- Create Tables
-- =============================================
USE Storefront_pre_live;

CREATE TABLE PopularPlans (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ProductCode INT,
    BundleId INT,
    PlanCode NVARCHAR(100),
    PackTag NVARCHAR(100)
);

CREATE TABLE PopularPlansDetails (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BundleId INT,
    PlanID INT
);

-- =============================================
-- Insert Data
-- =============================================

-- === PopularPlans ===
INSERT INTO PopularPlans (ProductCode, BundleId, PlanCode, PackTag)
VALUES
(1, 4121, 'Baqah100', 'mostpopular'),
(1, 4140, 'Flexi100', 'mostpopular'),
(10, 3739, 'POST120VMKSA', 'mostpopular');

-- === PopularPlansDetails ===
-- Baqah100
INSERT INTO PopularPlansDetails (BundleId, PlanID)
VALUES
(4121, 1218),
(4121, 1223);

-- Flexi100
INSERT INTO PopularPlansDetails (BundleId, PlanID)
VALUES
(4140, 1265),
(4140, 1266),
(4140, 1267);

-- POST120VMKSA
INSERT INTO PopularPlansDetails (BundleId, PlanID)
VALUES
(3739, 967),
(3739, 976),
(3739, 975),
(3739, 1188),
(3739, 977);