CREATE OR ALTER PROCEDURE dbo.usp_EventTypeConfigurations_Create
    @EventTypeCode NVARCHAR(20),
    @DisplayName NVARCHAR(100),
    @MinMemberCount INT = NULL,
    @MaxMemberCount INT = NULL,
    @HallCharge DECIMAL(18, 2),
    @LabourCharge DECIMAL(18, 2),
    @LabourCount INT,
    @SortOrder INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.EventTypeConfigurations WHERE EventTypeCode = @EventTypeCode)
    BEGIN
        RAISERROR('Event type code already exists.', 16, 1);
        RETURN;
    END;

    IF @SortOrder IS NULL
    BEGIN
        SELECT @SortOrder = ISNULL(MAX(SortOrder), 0) + 1
        FROM dbo.EventTypeConfigurations;
    END;

    INSERT INTO dbo.EventTypeConfigurations
    (
        EventTypeCode,
        DisplayName,
        MinMemberCount,
        MaxMemberCount,
        HallCharge,
        LabourCharge,
        LabourCount,
        SortOrder
    )
    VALUES
    (
        @EventTypeCode,
        @DisplayName,
        @MinMemberCount,
        @MaxMemberCount,
        @HallCharge,
        @LabourCharge,
        @LabourCount,
        @SortOrder
    );

    SELECT
        EventTypeConfigurationId,
        EventTypeCode,
        DisplayName,
        MinMemberCount,
        MaxMemberCount,
        HallCharge,
        LabourCharge,
        LabourCount,
        SortOrder,
        IsActive,
        UpdatedUtc
    FROM dbo.EventTypeConfigurations
    WHERE EventTypeCode = @EventTypeCode;
END;
GO