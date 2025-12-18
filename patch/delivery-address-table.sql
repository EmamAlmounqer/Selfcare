    BEGIN TRAN
	
	CREATE TABLE dbo.OnboardingCustomerAddress
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        RegId INT NOT NULL,
        Latitude NVARCHAR(50) NOT NULL,
        Longitude NVARCHAR(50) NOT NULL,
        NavigationInstruction NVARCHAR(1000) NULL,
        CustomerName NVARCHAR(500) NOT NULL,
        MobileNumber NVARCHAR(50) NOT NULL,
        AddressDetails NVARCHAR(500) NULL,
        
        CONSTRAINT FK_OnboardingCustomerAddress_Registration
            FOREIGN KEY (RegId)
            REFERENCES dbo.Registration(Id)
            ON DELETE CASCADE
    );

	COMMIT