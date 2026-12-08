CREATE   PROCEDURE sp_CalculateCampaignKPIs
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. KPI Global de la campaña
    SELECT
        COUNT(f.ContactID) AS TotalContacts,
        SUM(CASE WHEN f.DepositResult = 'yes' THEN 1 ELSE 0 END) AS TotalSuccesses,
        CASE
            WHEN COUNT(f.ContactID) = 0 THEN CAST(0.00 AS DECIMAL(5,2))
            ELSE CAST(
                    SUM(CASE WHEN f.DepositResult = 'yes' THEN 1 ELSE 0 END) * 100.0 / COUNT(f.ContactID)
                AS DECIMAL(5,2)
                 )
            END AS ConversionRatePercentage,
        CAST(AVG(CAST(f.DurationSeconds AS FLOAT)) AS DECIMAL(10,2)) AS AvgDurationSeconds,
        CAST(AVG(CAST(c.Balance AS FLOAT)) AS DECIMAL(12,2)) AS AvgBalance
    FROM FactCampaignContact f
             INNER JOIN DimCliente c ON f.ClienteID = c.ClienteID;

    -- 2. KPIs por tipo de contacto (ContactType)
    SELECT
        f.ContactType,
        COUNT(f.ContactID) AS TotalContacts,
        SUM(CASE WHEN f.DepositResult = 'yes' THEN 1 ELSE 0 END) AS Successes,
        CASE
            WHEN COUNT(f.ContactID) = 0 THEN CAST(0.00 AS DECIMAL(5,2))
            ELSE CAST(
                    SUM(CASE WHEN f.DepositResult = 'yes' THEN 1 ELSE 0 END) * 100.0 / COUNT(f.ContactID)
                AS DECIMAL(5,2)
                 )
            END AS ConversionRatePercentage,
        CAST(AVG(CAST(f.DurationSeconds AS FLOAT)) AS DECIMAL(10,2)) AS AvgDurationSeconds
    FROM FactCampaignContact f
    GROUP BY f.ContactType
    ORDER BY ConversionRatePercentage DESC;

    -- 3. KPIs por ocupación / profesión (Job)
    SELECT
        c.Job,
        COUNT(f.ContactID) AS TotalContacts,
        SUM(CASE WHEN f.DepositResult = 'yes' THEN 1 ELSE 0 END) AS Successes,
        CASE
            WHEN COUNT(f.ContactID) = 0 THEN CAST(0.00 AS DECIMAL(5,2))
            ELSE CAST(
                    SUM(CASE WHEN f.DepositResult = 'yes' THEN 1 ELSE 0 END) * 100.0 / COUNT(f.ContactID)
                AS DECIMAL(5,2)
                 )
            END AS ConversionRatePercentage
    FROM FactCampaignContact f
             INNER JOIN DimCliente c ON f.ClienteID = c.ClienteID
    GROUP BY c.Job
    ORDER BY ConversionRatePercentage DESC, TotalContacts DESC;
END;
go