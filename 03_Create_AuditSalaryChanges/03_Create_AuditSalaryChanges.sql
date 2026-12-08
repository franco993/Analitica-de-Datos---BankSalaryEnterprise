CREATE TABLE AuditSalaryChanges (
                                    AuditId INT IDENTITY(1,1) PRIMARY KEY,
                                    SalaryId INT NOT NULL,
                                    OldSalaryUsd INT NOT NULL,
                                    NewSalaryUsd INT NOT NULL,
                                    ChangedBy VARCHAR(100) NOT NULL,
                                    ChangedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO