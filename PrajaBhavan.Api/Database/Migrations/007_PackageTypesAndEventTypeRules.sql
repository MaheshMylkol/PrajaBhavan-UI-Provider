-- Package types (member / non-member) hold hall & labour charges.
-- Event types hold member-count rules only.

IF OBJECT_ID(N'dbo.PackageTypes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PackageTypes
    (
        PackageTypeId INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_PackageTypes PRIMARY KEY,
        PackageTypeCode NVARCHAR(30) NOT NULL
            CONSTRAINT UQ_PackageTypes_Code UNIQUE (PackageTypeCode),
        DisplayName NVARCHAR(100) NOT NULL,
        RequiresEventType BIT NOT NULL CONSTRAINT DF_PackageTypes_RequiresEventType DEFAULT (0),
        SortOrder INT NOT NULL CONSTRAINT DF_PackageTypes_SortOrder DEFAULT (0),
        IsActive BIT NOT NULL CONSTRAINT DF_PackageTypes_IsActive DEFAULT (1),
        UpdatedUtc DATETIME2(7) NOT NULL CONSTRAINT DF_PackageTypes_UpdatedUtc DEFAULT (SYSUTCDATETIME())
    );
END;
GO

IF OBJECT_ID(N'dbo.PackageTypePricing', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PackageTypePricing
    (
        PackageTypePricingId INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_PackageTypePricing PRIMARY KEY,
        PackageTypeId INT NOT NULL,
        EventTypeCode NVARCHAR(20) NULL,
        HallCharge DECIMAL(18, 2) NOT NULL,
        LabourCharge DECIMAL(18, 2) NOT NULL,
        LabourCount INT NOT NULL,
        UpdatedUtc DATETIME2(7) NOT NULL CONSTRAINT DF_PackageTypePricing_UpdatedUtc DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_PackageTypePricing_PackageTypes FOREIGN KEY (PackageTypeId)
            REFERENCES dbo.PackageTypes (PackageTypeId),
        CONSTRAINT FK_PackageTypePricing_EventType FOREIGN KEY (EventTypeCode)
            REFERENCES dbo.EventTypeConfigurations (EventTypeCode),
        CONSTRAINT CK_PackageTypePricing_Charges CHECK (HallCharge >= 0 AND LabourCharge >= 0 AND LabourCount >= 0)
    );

    CREATE UNIQUE INDEX UQ_PackageTypePricing_Package_Event
        ON dbo.PackageTypePricing (PackageTypeId, EventTypeCode)
        WHERE EventTypeCode IS NOT NULL;

    CREATE UNIQUE INDEX UQ_PackageTypePricing_Package_NonMember
        ON dbo.PackageTypePricing (PackageTypeId)
        WHERE EventTypeCode IS NULL;
END;
GO

DECLARE @MemberId INT;
DECLARE @NonMemberId INT;

IF NOT EXISTS (SELECT 1 FROM dbo.PackageTypes WHERE PackageTypeCode = N'Member')
BEGIN
    INSERT INTO dbo.PackageTypes (PackageTypeCode, DisplayName, RequiresEventType, SortOrder)
    VALUES (N'Member', N'Member package', 1, 1);
END;

IF NOT EXISTS (SELECT 1 FROM dbo.PackageTypes WHERE PackageTypeCode = N'NonMember')
BEGIN
    INSERT INTO dbo.PackageTypes (PackageTypeCode, DisplayName, RequiresEventType, SortOrder)
    VALUES (N'NonMember', N'Non-member package', 0, 2);
END;

SELECT @MemberId = PackageTypeId FROM dbo.PackageTypes WHERE PackageTypeCode = N'Member';
SELECT @NonMemberId = PackageTypeId FROM dbo.PackageTypes WHERE PackageTypeCode = N'NonMember';

IF COL_LENGTH(N'dbo.EventTypeConfigurations', N'HallCharge') IS NOT NULL
BEGIN
    INSERT INTO dbo.PackageTypePricing (PackageTypeId, EventTypeCode, HallCharge, LabourCharge, LabourCount)
    SELECT
        @MemberId,
        e.EventTypeCode,
        e.HallCharge,
        e.LabourCharge,
        e.LabourCount
    FROM dbo.EventTypeConfigurations e
    WHERE NOT EXISTS (
        SELECT 1
        FROM dbo.PackageTypePricing p
        WHERE p.PackageTypeId = @MemberId
          AND p.EventTypeCode = e.EventTypeCode
    );

    IF NOT EXISTS (
        SELECT 1 FROM dbo.PackageTypePricing WHERE PackageTypeId = @NonMemberId
    )
    BEGIN
        INSERT INTO dbo.PackageTypePricing (PackageTypeId, EventTypeCode, HallCharge, LabourCharge, LabourCount)
        SELECT TOP (1)
            @NonMemberId,
            NULL,
            e.HallCharge,
            e.LabourCharge,
            e.LabourCount
        FROM dbo.EventTypeConfigurations e
        ORDER BY e.SortOrder;
    END;

    ALTER TABLE dbo.EventTypeConfigurations DROP CONSTRAINT CK_EventTypeConfigurations_LabourCount;
    ALTER TABLE dbo.EventTypeConfigurations DROP CONSTRAINT CK_EventTypeConfigurations_HallCharge;
    ALTER TABLE dbo.EventTypeConfigurations DROP CONSTRAINT CK_EventTypeConfigurations_LabourCharge;
    ALTER TABLE dbo.EventTypeConfigurations DROP COLUMN HallCharge, LabourCharge, LabourCount;
END;
ELSE
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM dbo.PackageTypePricing
        WHERE PackageTypeId = @MemberId AND EventTypeCode = N'Small'
    )
    BEGIN
        INSERT INTO dbo.PackageTypePricing (PackageTypeId, EventTypeCode, HallCharge, LabourCharge, LabourCount)
        VALUES (@MemberId, N'Small', 25000.00, 3000.00, 3);
    END;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.PackageTypePricing
        WHERE PackageTypeId = @MemberId AND EventTypeCode = N'Big'
    )
    BEGIN
        INSERT INTO dbo.PackageTypePricing (PackageTypeId, EventTypeCode, HallCharge, LabourCharge, LabourCount)
        VALUES (@MemberId, N'Big', 25000.00, 6000.00, 6);
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.PackageTypePricing WHERE PackageTypeId = @NonMemberId)
    BEGIN
        INSERT INTO dbo.PackageTypePricing (PackageTypeId, EventTypeCode, HallCharge, LabourCharge, LabourCount)
        VALUES (@NonMemberId, NULL, 25000.00, 3000.00, 3);
    END;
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
    @MaxMemberCount INT = NULL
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
        UpdatedUtc = SYSUTCDATETIME()
    WHERE EventTypeCode = @EventTypeCode;

    SELECT
        EventTypeConfigurationId,
        EventTypeCode,
        DisplayName,
        MinMemberCount,
        MaxMemberCount,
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
        SELECT @SortOrder = ISNULL(MAX(SortOrder), 0) + 1 FROM dbo.EventTypeConfigurations;
    END;

    INSERT INTO dbo.EventTypeConfigurations
    (EventTypeCode, DisplayName, MinMemberCount, MaxMemberCount, SortOrder)
    VALUES (@EventTypeCode, @DisplayName, @MinMemberCount, @MaxMemberCount, @SortOrder);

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
        SortOrder,
        IsActive,
        UpdatedUtc
    FROM dbo.EventTypeConfigurations
    WHERE EventTypeCode = @EventTypeCode;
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
        p.LabourCount,
        p.UpdatedUtc
    FROM dbo.PackageTypePricing p
    INNER JOIN dbo.PackageTypes t ON t.PackageTypeId = p.PackageTypeId
    LEFT JOIN dbo.EventTypeConfigurations e ON e.EventTypeCode = p.EventTypeCode
    WHERE t.IsActive = 1
    ORDER BY t.SortOrder, t.PackageTypeCode, e.SortOrder, p.EventTypeCode;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_PackageTypePricing_Update
    @PackageTypePricingId INT,
    @HallCharge DECIMAL(18, 2),
    @LabourCharge DECIMAL(18, 2),
    @LabourCount INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.PackageTypePricing
    SET
        HallCharge = @HallCharge,
        LabourCharge = @LabourCharge,
        LabourCount = @LabourCount,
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
        p.LabourCount,
        p.UpdatedUtc
    FROM dbo.PackageTypePricing p
    INNER JOIN dbo.PackageTypes t ON t.PackageTypeId = p.PackageTypeId
    LEFT JOIN dbo.EventTypeConfigurations e ON e.EventTypeCode = p.EventTypeCode
    WHERE p.PackageTypePricingId = @PackageTypePricingId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_PackageTypePricing_Create
    @PackageTypeId INT,
    @EventTypeCode NVARCHAR(20) = NULL,
    @HallCharge DECIMAL(18, 2),
    @LabourCharge DECIMAL(18, 2),
    @LabourCount INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @RequiresEventType BIT;

    SELECT @RequiresEventType = RequiresEventType
    FROM dbo.PackageTypes
    WHERE PackageTypeId = @PackageTypeId AND IsActive = 1;

    IF @RequiresEventType IS NULL
    BEGIN
        RAISERROR('Package type not found.', 16, 1);
        RETURN;
    END;

    IF @RequiresEventType = 1 AND @EventTypeCode IS NULL
    BEGIN
        RAISERROR('Event type is required for member packages.', 16, 1);
        RETURN;
    END;

    IF @RequiresEventType = 0 AND @EventTypeCode IS NOT NULL
    BEGIN
        RAISERROR('Event type must be empty for non-member packages.', 16, 1);
        RETURN;
    END;

    INSERT INTO dbo.PackageTypePricing
    (PackageTypeId, EventTypeCode, HallCharge, LabourCharge, LabourCount)
    VALUES (@PackageTypeId, @EventTypeCode, @HallCharge, @LabourCharge, @LabourCount);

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
        p.LabourCount,
        p.UpdatedUtc
    FROM dbo.PackageTypePricing p
    INNER JOIN dbo.PackageTypes t ON t.PackageTypeId = p.PackageTypeId
    LEFT JOIN dbo.EventTypeConfigurations e ON e.EventTypeCode = p.EventTypeCode
    WHERE p.PackageTypePricingId = SCOPE_IDENTITY();
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_PackageTypes_GetActive
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        PackageTypeId,
        PackageTypeCode,
        DisplayName,
        RequiresEventType,
        SortOrder,
        IsActive,
        UpdatedUtc
    FROM dbo.PackageTypes
    WHERE IsActive = 1
    ORDER BY SortOrder, PackageTypeCode;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_PackageTypePricing_Resolve
    @IsMemberBooking BIT,
    @EventTypeCode NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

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
        p.LabourCount,
        p.UpdatedUtc
    FROM dbo.PackageTypePricing p
    INNER JOIN dbo.PackageTypes t ON t.PackageTypeId = p.PackageTypeId
    LEFT JOIN dbo.EventTypeConfigurations e ON e.EventTypeCode = p.EventTypeCode
    WHERE t.PackageTypeCode = @PackageTypeCode
      AND t.IsActive = 1
      AND (
          (@IsMemberBooking = 1 AND p.EventTypeCode = @EventTypeCode)
          OR (@IsMemberBooking = 0 AND p.EventTypeCode IS NULL)
      );
END;
GO