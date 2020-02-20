----osama---------------------------------------------------------------------------------------------
CREATE TABLE PromoType(
	ID int NOT NULL,
	TypeDescription nvarchar(50) NOT NULL,
 CONSTRAINT PK_PromoType PRIMARY KEY CLUSTERED 
(
	ID ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
----osama---------------------------------------------------------------------------------------------
ALTER TABLE PromoCode ADD PromoTypeID int NOT NULL DEFAULT 1
GO
if not exists( select 1 from PromoType where ID = 1)
begin
insert into PromoType values(1,'Code Promo')
end
GO
----osama---------------------------------------------------------------
ALTER TABLE PromoCode ADD CONSTRAINT FK_PromoCode_PromoType FOREIGN KEY (PromoTypeID) REFERENCES PromoType(ID)
GO
----osama---------------------------------------------------------------------------------------------
CREATE TABLE CustomerPromoCodes(
	ID int IDENTITY(1,1) NOT NULL,
	MSISDN nvarchar(15) NOT NULL,
	PromoCodeID int NOT NULL,
	IsUsed bit NOT NULL  DEFAULT 0,
 CONSTRAINT PK_CustomerPromoCodes PRIMARY KEY CLUSTERED 
(
	ID ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
----osama---------------------------------------------------------------------------------------------
ALTER TABLE CustomerPromoCodes ADD CONSTRAINT FK_CustomerPromoCodes_PromoCode FOREIGN KEY (PromoCodeID) REFERENCES PromoCode(ID)
GO
----------------------------------------------------------------------------------
ALTER TABLE HomeScreenNotificationButton ADD ActionParams nvarchar(max) NULL