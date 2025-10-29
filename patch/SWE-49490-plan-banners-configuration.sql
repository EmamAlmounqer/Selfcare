CREATE TABLE [dbo].[PlanBannersConfiguration](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UId] [int] NOT NULL,
	[CTA] [nvarchar](500) NULL,
	[Extras] [nvarchar](MAX) NULL,
 CONSTRAINT [PK__PlanBannersConfiguration] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

INSERT INTO [dbo].[PlanBannersConfiguration] (UId, CTA, Extras) 
VALUES 
(1, '', '{
        "ProductCode": 1
      }');

INSERT INTO [dbo].[PlanBannersConfiguration] (UId, CTA, Extras) 
VALUES 
(2, '', '{
        "ProductCode": 1
      }');

INSERT INTO [dbo].[PlanBannersConfiguration] (UId, CTA, Extras) 
VALUES 
(3, '', '{
        "ProductCode": 1
      }');

INSERT INTO [dbo].[PlanBannersConfiguration] (UId, CTA, Extras) 
VALUES 
(4, '', '{
        "ProductCode": 10
      }');

INSERT INTO [dbo].[PlanBannersConfiguration] (UId, CTA, Extras) 
VALUES 
(5, '', '{
        "ProductCode": 10
      }');

INSERT INTO [dbo].[PlanBannersConfiguration] (UId, CTA, Extras) 
VALUES 
(6, '', '{
        "ProductCode": 10
      }');


INSERT INTO [dbo].[PlanBannersConfiguration] (UId, CTA, Extras) 
VALUES 
(7, '', '{
        "ProductCode": 8
      }');

INSERT INTO [dbo].[PlanBannersConfiguration] (UId, CTA, Extras) 
VALUES 
(8, '', '{
        "ProductCode": 8
      }');

INSERT INTO [dbo].[PlanBannersConfiguration] (UId, CTA, Extras) 
VALUES 
(9, '', '{
        "ProductCode": 8
      }');