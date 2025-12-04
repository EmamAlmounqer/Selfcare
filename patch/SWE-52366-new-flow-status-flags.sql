BEGIN TRAN
INSERT INTO FlowStatusFlags (id, FlagsName, IsAllowedToChange, IsVisible)
VALUES (95, 'pick_up_in_store', 1, 1);

INSERT INTO FlowStatusFlags (id, FlagsName, IsAllowedToChange, IsVisible)
VALUES (96, 'plan_overview_completed', 1, 1);

COMMIT;