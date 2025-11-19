USE VMWSC;

Begin Tran;

ALTER TABLE TygoOrders
ADD IsOtpVerified bit default 0;

Commit;