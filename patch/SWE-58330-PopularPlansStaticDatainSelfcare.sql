USE [VMWSC]
GO
/****** Object:  Table [dbo].[PopularPlans]    Script Date: 1/27/2026 3:56:38 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PopularPlans](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ProductCode] [nvarchar](200) NOT NULL,
	[BundleId] [int] NOT NULL,
	[PlanCode] [nvarchar](200) NOT NULL,
	[PackTag] [nvarchar](200) NOT NULL,
 CONSTRAINT [PK__PopularPlans] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[PopularPlans] ON 
GO
INSERT [dbo].[PopularPlans] ([Id], [ProductCode], [BundleId], [PlanCode], [PackTag]) VALUES (1, N'1', 4139, N'Flexi60', N'mostfamous')
GO
INSERT [dbo].[PopularPlans] ([Id], [ProductCode], [BundleId], [PlanCode], [PackTag]) VALUES (2, N'1', 4140, N'Flexi100', N'recommended')
GO
INSERT [dbo].[PopularPlans] ([Id], [ProductCode], [BundleId], [PlanCode], [PackTag]) VALUES (3, N'10', 3739, N'POST120VMKSA', N'mostfamous')
GO
INSERT [dbo].[PopularPlans] ([Id], [ProductCode], [BundleId], [PlanCode], [PackTag]) VALUES (4, N'10', 3740, N'POST150VMKSA', N'extrabonus')
GO
INSERT [dbo].[PopularPlans] ([Id], [ProductCode], [BundleId], [PlanCode], [PackTag]) VALUES (5, N'8', 2497, N'100GB5G1Month', N'mostfamous')
GO
INSERT [dbo].[PopularPlans] ([Id], [ProductCode], [BundleId], [PlanCode], [PackTag]) VALUES (6, N'8', 2498, N'100GB5G3Month', N'extrabonus')
GO
SET IDENTITY_INSERT [dbo].[PopularPlans] OFF
GO
