
CREATE TABLE [dbo].[PlanFiltersConfiguration](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProductCode] [nvarchar](200) NOT NULL,
	[Validity] [nvarchar](MAX),	
	[RangeBars] [nvarchar](MAX),
 CONSTRAINT [PK__PlanFiltersConfiguration] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

INSERT INTO [dbo].[PlanFiltersConfiguration] 
(ProductCode, Validity, RangeBars) VALUES ('1', '["7", "30", "60", "90"]', '[
      {
        "id": 1,
        "type": "price",
        "minValue": 10,
        "maxValue": 1000,
        "lowerValue": 20,
        "upperValue": 50,
        "isUnlimited": false
      },
      {
        "id": 2,
        "type": "Data",
        "minValue": 10,
        "maxValue": 60,
        "lowerValue": 20,
        "upperValue": 50,
        "isUnlimited": true
      },
      {
        "id": 3,
        "type": "minutes",
        "minValue": 10,
        "maxValue": 60,
        "lowerValue": 20,
        "upperValue": 50,
        "isUnlimited": true
      }
    ]');

INSERT INTO [dbo].[PlanFiltersConfiguration] 
(ProductCode, Validity, RangeBars) VALUES ('10', '["7", "30", "60", "90"]', '[
      {
        "id": 1,
        "type": "price",
        "minValue": 10,
        "maxValue": 1000,
        "lowerValue": 20,
        "upperValue": 50,
        "isUnlimited": false
      },
      {
        "id": 2,
        "type": "Data",
        "minValue": 10,
        "maxValue": 60,
        "lowerValue": 20,
        "upperValue": 50,
        "isUnlimited": true
      },
      {
        "id": 3,
        "type": "minutes",
        "minValue": 10,
        "maxValue": 60,
        "lowerValue": 20,
        "upperValue": 50,
        "isUnlimited": true
      }
    ]');

INSERT INTO [dbo].[PlanFiltersConfiguration] 
(ProductCode, Validity, RangeBars) VALUES ('8', '["7", "30", "60", "90"]', '[
      {
        "id": 1,
        "type": "price",
        "minValue": 10,
        "maxValue": 1000,
        "lowerValue": 20,
        "upperValue": 50,
        "isUnlimited": false
      },
      {
        "id": 2,
        "type": "Data",
        "minValue": 10,
        "maxValue": 60,
        "lowerValue": 20,
        "upperValue": 50,
        "isUnlimited": true
      },
      {
        "id": 3,
        "type": "minutes",
        "minValue": 10,
        "maxValue": 60,
        "lowerValue": 20,
        "upperValue": 50,
        "isUnlimited": true
      }
    ]');