USE VMWSC;

Begin Tran;

ALTER TABLE OTP
ADD IsVerified bit default false;

Commit;