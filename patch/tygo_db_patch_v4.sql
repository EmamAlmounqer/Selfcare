ALTER TABLE [VMWSC].[dbo].[TygoOrders]
ADD [UserSelectedPlanID] int NULL;

ALTER TABLE [VMWSC].[dbo].[TygoOrders]
ADD CONSTRAINT [FK_TygoOrders_UserSelectedPlan]
FOREIGN KEY ([UserSelectedPlanID]) REFERENCES [VMWSC].[dbo].[UserSelectedPlan]([ID]);