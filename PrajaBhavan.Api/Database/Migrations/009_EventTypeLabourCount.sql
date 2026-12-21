-- Labour count belongs on event type; package pricing holds hall/labour charges only.
-- Add nullable first (existing rows), backfill, then enforce NOT NULL (needs WITH VALUES if added in one step).

IF COL_LENGTH(N'dbo.EventTypeConfigurations', N'LabourCount') IS NULL
BEGIN
    ALTER TABLE dbo.EventTypeConfigurations ADD LabourCount INT NULL;
END;
GO

UPDATE dbo.EventTypeConfigurations
SET LabourCount = 0
WHERE LabourCount IS NULL;
GO

IF COL_LENGTH(N'dbo.PackageTypePricing', N'LabourCount') IS NOT NULL
BEGIN
    UPDATE e
    SET e.LabourCount = ISNULL(x.MaxLabourCount, 0)
    FROM dbo.EventTypeConfigurations e
    OUTER APPLY (
        SELECT MAX(p.LabourCount) AS MaxLabourCount
        FROM dbo.PackageTypePricing p
        WHERE p.EventTypeCode = e.EventTypeCode
    ) x;
END;
GO

IF COL_LENGTH(N'dbo.EventTypeConfigurations', N'LabourCount') IS NOT NULL
   AND EXISTS (
       SELECT 1
       FROM dbo.EventTypeConfigurations
       WHERE LabourCount IS NULL
   )
BEGIN
    UPDATE dbo.EventTypeConfigurations SET LabourCount = 0 WHERE LabourCount IS NULL;
END;
GO

IF COL_LENGTH(N'dbo.EventTypeConfigurations', N'LabourCount') IS NOT NULL
BEGIN
    ALTER TABLE dbo.EventTypeConfigurations
    ALTER COLUMN LabourCount INT NOT NULL;
END;
GO

IF COL_LENGTH(N'dbo.EventTypeConfigurations', N'LabourCount') IS NOT NULL
   AND NOT EXISTS (
       SELECT 1
       FROM sys.default_constraints
       WHERE parent_object_id = OBJECT_ID(N'dbo.EventTypeConfigurations')
         AND name = N'DF_EventTypeConfigurations_LabourCount'
   )
BEGIN
    ALTER TABLE dbo.EventTypeConfigurations
    ADD CONSTRAINT DF_EventTypeConfigurations_LabourCount DEFAULT (0) FOR LabourCount;
END;
GO

IF COL_LENGTH(N'dbo.EventTypeConfigurations', N'LabourCount') IS NOT NULL
   AND NOT EXISTS (
       SELECT 1
       FROM sys.check_constraints
       WHERE parent_object_id = OBJECT_ID(N'dbo.EventTypeConfigurations')
         AND name = N'CK_EventTypeConfigurations_LabourCount'
   )
BEGIN
    ALTER TABLE dbo.EventTypeConfigurations
    ADD CONSTRAINT CK_EventTypeConfigurations_LabourCount CHECK (LabourCount >= 0);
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
    @LabourCount INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @LabourCount < 0
    BEGIN
        RAISERROR('Labour count cannot be negative.', 16, 1);
        RETURN;
    END;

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
        LabourCount = @LabourCount,
        UpdatedUtc = SYSUTCDATETIME()
    WHERE EventTypeCode = @EventTypeCode;

    SELECT
        EventTypeConfigurationId,
        EventTypeCode,
        DisplayName,
        MinMemberCount,
        MaxMemberCount,
        LabourCount,
        SortOrder,
        IsActive,
        UpdatedUtc
    FROM dbo.EventTypeConfigurations
    WHERE EventTypeCode = @EventTypeCode;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_EventTypeConfigurations_Create
    @EventTypeCode NVARCHAR(20),
    @DisplayName NVARCHAR(100),
    @MinMemberCount INT = NULL,
    @MaxMemberCount INT = NULL,
    @LabourCount INT,
    @SortOrder INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @LabourCount < 0
    BEGIN
        RAISERROR('Labour count cannot be negative.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM dbo.EventTypeConfigurations WHERE EventTypeCode = @EventTypeCode)
    BEGIN
        RAISERROR('Event type code already exists.', 16, 1);
        RETURN;
    END;

    IF @SortOrder IS NULL
    BEGIN
        SELECT @SortOrder = ISNULL(MAX(SortOrder), 0) + 1 FROM dbo.EventTypeConfigurations;
    END;

    INSERT INTO dbo.EventTypeConfigurations
    (EventTypeCode, DisplayName, MinMemberCount, MaxMemberCount, LabourCount, SortOrder)
    VALUES (@EventTypeCode, @DisplayName, @MinMemberCount, @MaxMemberCount, @LabourCount, @SortOrder);

    INSERT INTO dbo.PackageTypePricing (PackageTypeId, EventTypeCode, HallCharge, LabourCharge, LabourCount)
    SELECT pt.PackageTypeId, @EventTypeCode, 0, 0, 0
    FROM dbo.PackageTypes pt
    WHERE pt.RequiresEventType = 1
      AND pt.IsActive = 1
      AND NOT EXISTS (
          SELECT 1
          FROM dbo.PackageTypePricing p
          WHERE p.PackageTypeId = pt.PackageTypeId
            AND p.EventTypeCode = @EventTypeCode
      );

    SELECT
        EventTypeConfigurationId,
        EventTypeCode,
        DisplayName,
        MinMemberCount,
        MaxMemberCount,
        LabourCount,
        SortOrder,
        IsActive,
        UpdatedUtc
    FROM dbo.EventTypeConfigurations
    WHERE EventTypeCode = @EventTypeCode;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_EventTypeConfigurations_Delete
    @EventTypeCode NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.EventTypeConfigurations
        WHERE EventTypeCode = @EventTypeCode
          AND IsActive = 1
    )
    BEGIN
        RAISERROR('Event type configuration not found.', 16, 1);
        RETURN;
    END;

    DELETE FROM dbo.PackageTypePricing
    WHERE EventTypeCode = @EventTypeCode;

    UPDATE dbo.EventTypeConfigurations
    SET
        IsActive = 0,
        UpdatedUtc = SYSUTCDATETIME()
    WHERE EventTypeCode = @EventTypeCode;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_PackageTypePricing_Update
    @PackageTypePricingId INT,
    @HallCharge DECIMAL(18, 2),
    @LabourCharge DECIMAL(18, 2)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.PackageTypePricing
    SET
        HallCharge = @HallCharge,
        LabourCharge = @LabourCharge,
        UpdatedUtc = SYSUTCDATETIME()
    WHERE PackageTypePricingId = @PackageTypePricingId;

    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('Package pricing not found.', 16, 1);
        RETURN;
    END;

    SELECT
        p.PackageTypePricingId,
        p.PackageTypeId,
        t.PackageTypeCode,
        t.DisplayName AS PackageTypeDisplayName,
        t.RequiresEventType,
        p.EventTypeCode,
        e.DisplayName AS EventTypeDisplayName,
        p.HallCharge,
        p.LabourCharge,
        ISNULL(e.LabourCount, 0) AS LabourCount,
        p.UpdatedUtc
    FROM dbo.PackageTypePricing p
    INNER JOIN dbo.PackageTypes t ON t.PackageTypeId = p.PackageTypeId
    LEFT JOIN dbo.EventTypeConfigurations e ON e.EventTypeCode = p.EventTypeCode
    WHERE p.PackageTypePricingId = @PackageTypePricingId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_PackageTypePricing_Create
    @PackageTypeId INT,
    @EventTypeCode NVARCHAR(20),
    @HallCharge DECIMAL(18, 2),
    @LabourCharge DECIMAL(18, 2)
AS
BEGIN
    SET NOCOUNT ON;

    IF @EventTypeCode IS NULL OR LTRIM(RTRIM(@EventTypeCode)) = N''
    BEGIN
        RAISERROR('Event type is required.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.PackageTypes WHERE PackageTypeId = @PackageTypeId AND IsActive = 1)
    BEGIN
        RAISERROR('Package type not found.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.EventTypeConfigurations WHERE EventTypeCode = @EventTypeCode AND IsActive = 1)
    BEGIN
        RAISERROR('Event type not found.', 16, 1);
        RETURN;
    END;

    IF EXISTS (
        SELECT 1
        FROM dbo.PackageTypePricing
        WHERE PackageTypeId = @PackageTypeId
          AND EventTypeCode = @EventTypeCode
    )
    BEGIN
        RAISERROR('Pricing already exists for this package and event type.', 16, 1);
        RETURN;
    END;

    INSERT INTO dbo.PackageTypePricing
    (PackageTypeId, EventTypeCode, HallCharge, LabourCharge, LabourCount)
    VALUES (@PackageTypeId, @EventTypeCode, @HallCharge, @LabourCharge, 0);

    SELECT
        p.PackageTypePricingId,
        p.PackageTypeId,
        t.PackageTypeCode,
        t.DisplayName AS PackageTypeDisplayName,
        t.RequiresEventType,
        p.EventTypeCode,
        e.DisplayName AS EventTypeDisplayName,
        p.HallCharge,
        p.LabourCharge,
        ISNULL(e.LabourCount, 0) AS LabourCount,
        p.UpdatedUtc
    FROM dbo.PackageTypePricing p
    INNER JOIN dbo.PackageTypes t ON t.PackageTypeId = p.PackageTypeId
    LEFT JOIN dbo.EventTypeConfigurations e ON e.EventTypeCode = p.EventTypeCode
    WHERE p.PackageTypePricingId = SCOPE_IDENTITY();
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_PackageTypePricing_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.PackageTypePricingId,
        p.PackageTypeId,
        t.PackageTypeCode,
        t.DisplayName AS PackageTypeDisplayName,
        t.RequiresEventType,
        p.EventTypeCode,
        e.DisplayName AS EventTypeDisplayName,
        p.HallCharge,
        p.LabourCharge,
        ISNULL(e.LabourCount, 0) AS LabourCount,
        p.UpdatedUtc
    FROM dbo.PackageTypePricing p
    INNER JOIN dbo.PackageTypes t ON t.PackageTypeId = p.PackageTypeId
    LEFT JOIN dbo.EventTypeConfigurations e ON e.EventTypeCode = p.EventTypeCode
    WHERE t.IsActive = 1
    ORDER BY e.SortOrder, e.EventTypeCode, t.SortOrder, t.PackageTypeCode;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_PackageTypePricing_Resolve
    @IsMemberBooking BIT,
    @EventTypeCode NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    IF @EventTypeCode IS NULL OR LTRIM(RTRIM(@EventTypeCode)) = N''
    BEGIN
        RETURN;
    END;

    DECLARE @PackageTypeCode NVARCHAR(30) = CASE WHEN @IsMemberBooking = 1 THEN N'Member' ELSE N'NonMember' END;

    SELECT TOP (1)
        p.PackageTypePricingId,
        p.PackageTypeId,
        t.PackageTypeCode,
        t.DisplayName AS PackageTypeDisplayName,
        t.RequiresEventType,
        p.EventTypeCode,
        e.DisplayName AS EventTypeDisplayName,
        p.HallCharge,
        p.LabourCharge,
        ISNULL(e.LabourCount, 0) AS LabourCount,
        p.UpdatedUtc
    FROM dbo.PackageTypePricing p
    INNER JOIN dbo.PackageTypes t ON t.PackageTypeId = p.PackageTypeId
    LEFT JOIN dbo.EventTypeConfigurations e ON e.EventTypeCode = p.EventTypeCode
    WHERE t.PackageTypeCode = @PackageTypeCode
      AND t.IsActive = 1
      AND p.EventTypeCode = @EventTypeCode;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_PackageTypePricing_Delete
    @PackageTypePricingId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.PackageTypePricing
        WHERE PackageTypePricingId = @PackageTypePricingId
    )
    BEGIN
        RAISERROR('Package pricing not found.', 16, 1);
        RETURN;
    END;

    DELETE FROM dbo.PackageTypePricing
    WHERE PackageTypePricingId = @PackageTypePricingId;
END;
GO