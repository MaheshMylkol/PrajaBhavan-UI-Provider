-- Event type pricing configuration (Small / Big) — editable via Administration UI

IF OBJECT_ID(N'dbo.EventTypeConfigurations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.EventTypeConfigurations
    (
        EventTypeConfigurationId INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_EventTypeConfigurations PRIMARY KEY,
        EventTypeCode NVARCHAR(20) NOT NULL
            CONSTRAINT UQ_EventTypeConfigurations_Code UNIQUE (EventTypeCode),
        DisplayName NVARCHAR(100) NOT NULL,
        MinMemberCount INT NULL,
        MaxMemberCount INT NULL,
        HallCharge DECIMAL(18, 2) NOT NULL,
        LabourCharge DECIMAL(18, 2) NOT NULL,
        LabourCount INT NOT NULL,
        SortOrder INT NOT NULL CONSTRAINT DF_EventTypeConfigurations_SortOrder DEFAULT (0),
        IsActive BIT NOT NULL CONSTRAINT DF_EventTypeConfigurations_IsActive DEFAULT (1),
        UpdatedUtc DATETIME2(7) NOT NULL CONSTRAINT DF_EventTypeConfigurations_UpdatedUtc DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT CK_EventTypeConfigurations_LabourCount CHECK (LabourCount >= 0),
        CONSTRAINT CK_EventTypeConfigurations_HallCharge CHECK (HallCharge >= 0),
        CONSTRAINT CK_EventTypeConfigurations_LabourCharge CHECK (LabourCharge >= 0)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.EventTypeConfigurations WHERE EventTypeCode = N'Small')
BEGIN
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
    (N'Small', N'Small', NULL, 300, 25000.00, 3000.00, 3, 1);
END;

IF NOT EXISTS (SELECT 1 FROM dbo.EventTypeConfigurations WHERE EventTypeCode = N'Big')
BEGIN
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
    (N'Big', N'Big', 301, NULL, 25000.00, 6000.00, 6, 2);
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_EventTypeConfigurations_GetAll
AS
BEGIN
    SET NOCOUNT ON;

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
    WHERE IsActive = 1
    ORDER BY SortOrder, EventTypeCode;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_EventTypeConfigurations_Update
    @EventTypeCode NVARCHAR(20),
    @DisplayName NVARCHAR(100),
    @MinMemberCount INT = NULL,
    @MaxMemberCount INT = NULL,
    @HallCharge DECIMAL(18, 2),
    @LabourCharge DECIMAL(18, 2),
    @LabourCount INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.EventTypeConfigurations WHERE EventTypeCode = @EventTypeCode)
    BEGIN
        RAISERROR('Event type configuration not found.', 16, 1);
        RETURN;
    END;

    UPDATE dbo.EventTypeConfigurations
    SET
        DisplayName = @DisplayName,
        MinMemberCount = @MinMemberCount,
        MaxMemberCount = @MaxMemberCount,
        HallCharge = @HallCharge,
        LabourCharge = @LabourCharge,
        LabourCount = @LabourCount,
        UpdatedUtc = SYSUTCDATETIME()
    WHERE EventTypeCode = @EventTypeCode;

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