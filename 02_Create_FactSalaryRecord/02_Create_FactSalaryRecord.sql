CREATE TABLE FactSalaryRecord (
                                  SalaryId INT IDENTITY(1,1) PRIMARY KEY,
                                  WorkYear INT NOT NULL CHECK (WorkYear BETWEEN 2015 AND 2030),
                                  ExperienceLevel VARCHAR(5) NOT NULL, -- EN, MI, SE, EX
                                  EmploymentType VARCHAR(5) NOT NULL,  -- FT, PT, CT, FL
                                  JobRoleId INT NOT NULL FOREIGN KEY REFERENCES DimJobRole(JobRoleId),
                                  Salary BIGINT NOT NULL CHECK (Salary > 0),
                                  SalaryCurrency VARCHAR(10) NOT NULL,
                                  SalaryInUsd INT NOT NULL CHECK (SalaryInUsd > 0),
                                  EmployeeResidence VARCHAR(10) NOT NULL,
                                  RemoteRatio INT NOT NULL CHECK (RemoteRatio IN (0, 50, 100)),
                                  CompanyLocation VARCHAR(10) NOT NULL,
                                  CompanySize VARCHAR(5) NOT NULL      -- S, M, L
);