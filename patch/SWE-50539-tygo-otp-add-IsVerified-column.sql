USE VMWSC;

Begin Tran;

ALTER TABLE OTP
ADD IsVerified bit default 0;

Commit;