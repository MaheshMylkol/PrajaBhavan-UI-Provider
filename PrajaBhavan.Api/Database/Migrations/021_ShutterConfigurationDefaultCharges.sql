/* Default rent & maintenance per floor (shutter configuration). */

IF COL_LENGTH(N'dbo.ShutterBillingSettings', N'DefaultRentPerMonth') IS NULL
BEGIN
    ALTER TABLE dbo.ShutterBillingSettings
    ADD DefaultRentPerMonth DECIMAL(18, 2) NOT NULL
        CONSTRAINT DF_ShutterBilling_DefaultRent DEFAULT (0);
END;
GO

IF COL_LENGTH(N'dbo.ShutterBillingSettings', N'DefaultMaintenancePerMonth') IS NULL
BEGIN
    ALTER TABLE dbo.ShutterBillingSettings
    ADD DefaultMaintenancePerMonth DECIMAL(18, 2) NOT NULL
        CONSTRAINT DF_ShutterBilling_DefaultMaint DEFAULT (0);
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ShutterBillingSettings_List
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        b.ShutterFloorId,
        f.Name AS FloorName,
        b.RentDueDay,
        b.MaintenanceDueDay,
        b.DefaultRentPerMonth,
        b.DefaultMaintenancePerMonth,
        b.LateFineMode,
        b.LateFineValue,
        b.LateFineAppliesTo,
        b.UpdatedUtc
    FROM dbo.ShutterFloors f
    INNER JOIN dbo.ShutterBillingSettings b ON b.ShutterFloorId = f.ShutterFloorId
    ORDER BY f.DisplayOrder, f.Name;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ShutterBillingSettings_Get
    @ShutterFloorId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.ShutterFloors WHERE ShutterFloorId = @ShutterFloorId)
    BEGIN
        RAISERROR('Floor was not found.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.ShutterBillingSettings WHERE ShutterFloorId = @ShutterFloorId)
    BEGIN
        INSERT INTO dbo.ShutterBillingSettings (ShutterFloorId)
        VALUES (@ShutterFloorId);
    END;

    SELECT
        b.ShutterFloorId,
        f.Name AS FloorName,
        b.RentDueDay,
        b.MaintenanceDueDay,
        b.DefaultRentPerMonth,
        b.DefaultMaintenancePerMonth,
        b.LateFineMode,
        b.LateFineValue,
        b.LateFineAppliesTo,
        b.UpdatedUtc
    FROM dbo.ShutterBillingSettings b
    INNER JOIN dbo.ShutterFloors f ON f.ShutterFloorId = b.ShutterFloorId
    WHERE b.ShutterFloorId = @ShutterFloorId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ShutterBillingSettings_Update
    @ShutterFloorId INT,
    @RentDueDay INT,
    @MaintenanceDueDay INT,
    @DefaultRentPerMonth DECIMAL(18, 2),
    @DefaultMaintenancePerMonth DECIMAL(18, 2),
    @LateFineMode NVARCHAR(40),
    @LateFineValue DECIMAL(18, 4),
    @LateFineAppliesTo NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.ShutterFloors WHERE ShutterFloorId = @ShutterFloorId)
    BEGIN
        RAISERROR('Floor was not found.', 16, 1);
        RETURN;
    END;

    IF @DefaultRentPerMonth < 0 OR @DefaultMaintenancePerMonth < 0
    BEGIN
        RAISERROR('Default rent and maintenance cannot be negative.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.ShutterBillingSettings WHERE ShutterFloorId = @ShutterFloorId)
    BEGIN
        INSERT INTO dbo.ShutterBillingSettings (ShutterFloorId)
        VALUES (@ShutterFloorId);
    END;

    UPDATE dbo.ShutterBillingSettings
    SET
        RentDueDay = @RentDueDay,
        MaintenanceDueDay = @MaintenanceDueDay,
        DefaultRentPerMonth = @DefaultRentPerMonth,
        DefaultMaintenancePerMonth = @DefaultMaintenancePerMonth,
        LateFineMode = @LateFineMode,
        LateFineValue = @LateFineValue,
        LateFineAppliesTo = @LateFineAppliesTo,
        UpdatedUtc = SYSUTCDATETIME()
    WHERE ShutterFloorId = @ShutterFloorId;
END;
GO