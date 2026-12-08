CREATE TRIGGER trg_AuditSalaryInUsdUpdate
    ON FactSalaryRecord
    AFTER UPDATE
    AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(SalaryInUsd)
        BEGIN
            INSERT INTO AuditSalaryChanges (SalaryId, OldSalaryUsd, NewSalaryUsd, ChangedBy)
            SELECT
                i.SalaryId,
                d.SalaryInUsd,
                i.SalaryInUsd,
                SYSTEM_USER
            FROM inserted i
                     INNER JOIN deleted d ON i.SalaryId = d.SalaryId
            WHERE i.SalaryInUsd <> d.SalaryInUsd;
        END
END;
GO