CREATE PROCEDURE sp_UpsertSalaryAndStats
    @WorkYear INT,
    @ExperienceLevel VARCHAR(5),
    @EmploymentType VARCHAR(5),
    @JobTitle VARCHAR(120),
    @Salary BIGINT,
    @SalaryCurrency VARCHAR(10),
    @SalaryInUsd INT,
    @EmployeeResidence VARCHAR(10),
    @RemoteRatio INT,
    @CompanyLocation VARCHAR(10),
    @CompanySize VARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;
        DECLARE @RoleId INT;

        SELECT @RoleId = JobRoleId FROM DimJobRole WHERE JobTitle = @JobTitle;
        IF @RoleId IS NULL
            BEGIN
                INSERT INTO DimJobRole (JobTitle) VALUES (@JobTitle);
                SET @RoleId = SCOPE_IDENTITY();
            END

        INSERT INTO FactSalaryRecord (
            WorkYear, ExperienceLevel, EmploymentType, JobRoleId,
            Salary, SalaryCurrency, SalaryInUsd, EmployeeResidence,
            RemoteRatio, CompanyLocation, CompanySize
        )
        VALUES (
                   @WorkYear, @ExperienceLevel, @EmploymentType, @RoleId,
                   @Salary, @SalaryCurrency, @SalaryInUsd, @EmployeeResidence,
                   @RemoteRatio, @CompanyLocation, @CompanySize
               );

        COMMIT TRAN;

        -- Estadísticas descriptivas del rol en USD
        SELECT
            r.JobTitle,
            COUNT(*) AS TotalRecords,
            AVG(CAST(f.SalaryInUsd AS FLOAT)) AS MeanUsd,
            MIN(f.SalaryInUsd) AS MinUsd,
            MAX(f.SalaryInUsd) AS MaxUsd
        FROM FactSalaryRecord f
                 INNER JOIN DimJobRole r ON f.JobRoleId = r.JobRoleId
        WHERE r.JobTitle = @JobTitle
        GROUP BY r.JobTitle;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END;
go

