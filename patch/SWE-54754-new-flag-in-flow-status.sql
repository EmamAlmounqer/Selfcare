BEGIN TRAN


INSERT INTO FlowStatusFlags (id, FlagsName, IsAllowedToChange, IsVisible)
VALUES (94, 'is_esim_installed', 1, 1);

COMMIT;
