USE [StoreFront_pre_live]
GO
/****** Object:  Table [dbo].[Banners]    Script Date: 2/24/2026 10:12:03 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Banners](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UId] [int] NULL,
	[CTA] [nvarchar](500) NULL,
 CONSTRAINT [PK__Banners] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Banners] ON 
GO
INSERT [dbo].[Banners] ([Id], [UId], [CTA]) VALUES (1, 1, N'Shop Now')
GO
INSERT [dbo].[Banners] ([Id], [UId], [CTA]) VALUES (2, 2, N'Refer Now')
GO
INSERT [dbo].[Banners] ([Id], [UId], [CTA]) VALUES (3, 3, N'Explore')
GO
INSERT [dbo].[Banners] ([Id], [UId], [CTA]) VALUES (4, 4, N'Test 1')
GO
INSERT [dbo].[Banners] ([Id], [UId], [CTA]) VALUES (5, 5, N'Test 2')
GO
INSERT [dbo].[Banners] ([Id], [UId], [CTA]) VALUES (6, 6, N'Test 3')
GO
SET IDENTITY_INSERT [dbo].[Banners] OFF
GO



----------------------------------------------------------------------------------------------------------------------
USE [StoreFront_pre_live]
GO
/****** Object:  Table [dbo].[BannerDetails]    Script Date: 2/24/2026 9:59:43 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BannerDetails](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[BannerId] [int] NOT NULL,
	[ValidTill] [datetime] NULL,
	[CampaignId] [nvarchar](100) NULL,
	[HighlightColor] [nvarchar](10) NULL,
	[ReferralBonus] [nvarchar](500) NULL,
	[Limit] [int] NULL,
	[TermsUrl] [nvarchar](2000) NULL,
	[Category] [nvarchar](500) NULL,
	[Tag] [nvarchar](500) NULL,
	[AvailableFrom] [datetime] NULL,
	[PlanIds] [nvarchar](100) NULL,
	[ProductCode] [int] NULL,
 CONSTRAINT [PK__BannerDetail] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[BannerDetails] ON 
GO
INSERT [dbo].[BannerDetails] ([Id], [BannerId], [ValidTill], [CampaignId], [HighlightColor], [ReferralBonus], [Limit], [TermsUrl], [Category], [Tag], [AvailableFrom], [PlanIds], [ProductCode]) VALUES (1, 1, NULL, N'SUMMER2025', N'#FF5733', NULL, NULL, NULL, NULL, NULL, NULL, N'968,976,975,1188,977', 10)
GO
INSERT [dbo].[BannerDetails] ([Id], [BannerId], [ValidTill], [CampaignId], [HighlightColor], [ReferralBonus], [Limit], [TermsUrl], [Category], [Tag], [AvailableFrom], [PlanIds], [ProductCode]) VALUES (2, 2, CAST(N'2026-12-30T00:00:00.000' AS DateTime), NULL, NULL, N'100 Points', 10, N'https://example.com/terms', NULL, NULL, CAST(N'2025-09-30T00:00:00.000' AS DateTime), N'1122,1128', 1)
GO
INSERT [dbo].[BannerDetails] ([Id], [BannerId], [ValidTill], [CampaignId], [HighlightColor], [ReferralBonus], [Limit], [TermsUrl], [Category], [Tag], [AvailableFrom], [PlanIds], [ProductCode]) VALUES (3, 3, CAST(N'2026-12-30T00:00:00.000' AS DateTime), NULL, NULL, NULL, NULL, NULL, N'Fashion', N'New', CAST(N'2025-09-30T00:00:00.000' AS DateTime), N'1265,1266,1267', 1)
GO
INSERT [dbo].[BannerDetails] ([Id], [BannerId], [ValidTill], [CampaignId], [HighlightColor], [ReferralBonus], [Limit], [TermsUrl], [Category], [Tag], [AvailableFrom], [PlanIds], [ProductCode]) VALUES (4, 4, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, CAST(N'2025-12-20T00:00:00.000' AS DateTime), NULL, NULL)
GO
INSERT [dbo].[BannerDetails] ([Id], [BannerId], [ValidTill], [CampaignId], [HighlightColor], [ReferralBonus], [Limit], [TermsUrl], [Category], [Tag], [AvailableFrom], [PlanIds], [ProductCode]) VALUES (6, 5, CAST(N'2025-12-20T00:00:00.000' AS DateTime), NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
INSERT [dbo].[BannerDetails] ([Id], [BannerId], [ValidTill], [CampaignId], [HighlightColor], [ReferralBonus], [Limit], [TermsUrl], [Category], [Tag], [AvailableFrom], [PlanIds], [ProductCode]) VALUES (7, 6, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL)
GO
SET IDENTITY_INSERT [dbo].[BannerDetails] OFF
GO
ALTER TABLE [dbo].[BannerDetails]  WITH CHECK ADD  CONSTRAINT [FK__BannerDetail__BannerId] FOREIGN KEY([BannerId])
REFERENCES [dbo].[Banners] ([Id])
GO
ALTER TABLE [dbo].[BannerDetails] CHECK CONSTRAINT [FK__BannerDetail__BannerId]
GO
