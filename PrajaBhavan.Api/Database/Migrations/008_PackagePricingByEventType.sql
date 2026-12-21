-- Package pricing: every row is event type (Small/Big) + member or non-member package.

DECLARE @NonMemberId INT = (
    SELECT PackageTypeId FROM dbo.PackageTypes WHERE PackageTypeCode = N'NonMember'
);

IF @NonMemberId IS NOT NULL
BEGIN
    UPDATE dbo.PackageTypePricing
    SET EventTypeCode = N'Small'
    WHERE PackageTypeId = @NonMemberId
      AND EventTypeCode IS NULL;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.PackageTypePricing
        WHERE PackageTypeId = @NonMemberId
          AND EventTypeCode = N'Big'
    )
    BEGIN
        INSERT INTO dbo.PackageTypePricing (PackageTypeId, EventTypeCode, HallCharge, LabourCharge, LabourCount)
        SELECT
            @NonMemberId,
            N'Big',
            p.HallCharge,
            p.LabourCharge,
            p.LabourCount
        FROM dbo.PackageTypePricing p
        WHERE p.PackageTypeId = @NonMemberId
          AND p.EventTypeCode = N'Small';
    END;
END;
GO

IF EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'UQ_PackageTypePricing_Package_NonMember'
      AND object_id = OBJECT_ID(N'dbo.PackageTypePricing')
)
BEGIN
    DROP INDEX UQ_PackageTypePricing_Package_NonMember ON dbo.PackageTypePricing;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_PackageTypePricing_Create
    @PackageTypeId INT,
    @EventTypeCode NVARCHAR(20),
    @HallCharge DECIMAL(18, 2),
    @LabourCharge DECIMAL(18, 2),
    @LabourCount INT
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
        p.LabourCount,
        p.UpdatedUtc
    FROM dbo.PackageTypePricing p
    INNER JOIN dbo.PackageTypes t ON t.PackageTypeId = p.PackageTypeId
    LEFT JOIN dbo.EventTypeConfigurations e ON e.EventTypeCode = p.EventTypeCode
    WHERE t.PackageTypeCode = @PackageTypeCode
      AND t.IsActive = 1
      AND p.EventTypeCode = @EventTypeCode;
END;
GO