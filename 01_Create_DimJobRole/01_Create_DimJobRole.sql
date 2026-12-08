CREATE TABLE DimJobRole (
                            JobRoleId INT IDENTITY(1,1) PRIMARY KEY,
                            JobTitle VARCHAR(120) NOT NULL UNIQUE,
                            ParentRoleId INT NULL FOREIGN KEY REFERENCES DimJobRole(JobRoleId)
);