CREATE   PROCEDURE sp_InsertBankContact
    @Age INT,
    @Job VARCHAR(50),
    @Marital VARCHAR(20),
    @Education VARCHAR(30),
    @DefaultStatus VARCHAR(5),
    @Balance INT,
    @Housing VARCHAR(5),
    @Loan VARCHAR(5),
    @ContactType VARCHAR(20),
    @ContactDay INT,
    @ContactMonth VARCHAR(10),
    @DurationSeconds INT,
    @CampaignCount INT,
    @PDays INT,
    @PreviousCount INT,
    @POutcome VARCHAR(20),
    @DepositResult VARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;

    IF @DepositResult NOT IN ('yes', 'no')
        BEGIN
            THROW 50001, 'DepositResult debe ser ''yes'' o ''no''.', 1;
        END

    BEGIN TRANSACTION;

    BEGIN TRY
        DECLARE @ClienteID INT;
        DECLARE @ContactID INT;

        INSERT INTO DimCliente (
            Age, Job, Marital, Education, DefaultStatus, Balance, Housing, Loan
        )
        VALUES (
                   @Age, @Job, @Marital, @Education, @DefaultStatus, @Balance, @Housing, @Loan
               );

        SET @ClienteID = SCOPE_IDENTITY();

        INSERT INTO FactCampaignContact (
            ClienteID, ContactType, ContactDay, ContactMonth, DurationSeconds,
            CampaignCount, PDays, PreviousCount, POutcome, DepositResult
        )
        VALUES (
                   @ClienteID, @ContactType, @ContactDay, @ContactMonth, @DurationSeconds,
                   @CampaignCount, @PDays, @PreviousCount, @POutcome, @DepositResult
               );

        SET @ContactID = SCOPE_IDENTITY();

        COMMIT TRANSACTION;

        SELECT
            @ClienteID AS ClienteID,
            @ContactID AS ContactID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
go

