/* Shutter floors, per-floor billing settings, shutters on a floor. */

IF OBJECT_ID(N'dbo.ShutterFloors', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ShutterFloors
    (
        ShutterFloorId INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_ShutterFloors PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        DisplayOrder INT NOT NULL CONSTRAINT DF_ShutterFloors_DisplayOrder DEFAULT (0),
        CreatedUtc DATETIME2(7) NOT NULL CONSTRAINT DF_ShutterFloors_CreatedUtc DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_ShutterFloors_Name UNIQUE (Name)
    );

    INSERT INTO dbo.ShutterFloors (Name, DisplayOrder)
    VALUES (N'Ground floor', 0);
END;
GO

IF COL_LENGTH(N'dbo.Shutters', N'ShutterFloorId') IS NULL
BEGIN
    ALTER TABLE dbo.Shutters ADD ShutterFloorId INT NULL;
END;
GO

IF COL_LENGTH(N'dbo.Shutters', N'ShutterFloorId') IS NOT NULL
BEGIN
    UPDATE dbo.Shutters
    SET ShutterFloorId = (SELECT TOP (1) ShutterFloorId FROM dbo.ShutterFloors ORDER BY DisplayOrder, ShutterFloorId)
    WHERE ShutterFloorId IS NULL;

    IF NOT EXISTS (
        SELECT 1
        FROM sys.foreign_keys
        WHERE name = N'FK_Shutters_ShutterFloors'
    )
    BEGIN
        ALTER TABLE dbo.Shutters
        ADD CONSTRAINT FK_Shutters_ShutterFloors FOREIGN KEY (ShutterFloorId)
            REFERENCES dbo.ShutterFloors (ShutterFloorId);

        ALTER TABLE dbo.Shutters
        ALTER COLUMN ShutterFloorId INT NOT NULL;
    END;
END;
GO

/* Billing settings: one row per floor (migrate singleton row). */
IF COL_LENGTH(N'dbo.ShutterBillingSettings', N'ShutterFloorId') IS NULL
BEGIN
    ALTER TABLE dbo.ShutterBillingSettings ADD ShutterFloorId INT NULL;
END;
GO

IF COL_LENGTH(N'dbo.ShutterBillingSettings', N'ShutterFloorId') IS NOT NULL
    AND COL_LENGTH(N'dbo.ShutterBillingSettings', N'ShutterBillingSettingsId') IS NOT NULL
BEGIN
    DECLARE @DropBillingSettingsIdDf NVARCHAR(200);
    DECLARE @DropBillingSettingsIdSql NVARCHAR(500);

    UPDATE dbo.ShutterBillingSettings
    SET ShutterFloorId = (SELECT TOP (1) ShutterFloorId FROM dbo.ShutterFloors ORDER BY DisplayOrder, ShutterFloorId)
    WHERE ShutterFloorId IS NULL;

    IF OBJECT_ID(N'dbo.CK_ShutterBillingSettings_Singleton', N'C') IS NOT NULL
    BEGIN
        ALTER TABLE dbo.ShutterBillingSettings DROP CONSTRAINT CK_ShutterBillingSettings_Singleton;
    END;

    IF OBJECT_ID(N'dbo.PK_ShutterBillingSettings', N'PK') IS NOT NULL
    BEGIN
        ALTER TABLE dbo.ShutterBillingSettings DROP CONSTRAINT PK_ShutterBillingSettings;
    END;

    WHILE 1 = 1
    BEGIN
        SELECT @DropBillingSettingsIdDf = dc.name
        FROM sys.default_constraints dc
        INNER JOIN sys.columns c
            ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
        WHERE dc.parent_object_id = OBJECT_ID(N'dbo.ShutterBillingSettings')
          AND c.name = N'ShutterBillingSettingsId';

        IF @DropBillingSettingsIdDf IS NULL
        BEGIN
            BREAK;
        END;

        SET @DropBillingSettingsIdSql =
            N'ALTER TABLE dbo.ShutterBillingSettings DROP CONSTRAINT '
            + QUOTENAME(@DropBillingSettingsIdDf);
        EXEC sys.sp_executesql @DropBillingSettingsIdSql;
        SET @DropBillingSettingsIdDf = NULL;
    END;

    ALTER TABLE dbo.ShutterBillingSettings DROP COLUMN ShutterBillingSettingsId;
END;
GO

/* Floor values + NOT NULL must commit before PK (same-batch metadata issue). */
IF COL_LENGTH(N'dbo.ShutterBillingSettings', N'ShutterFloorId') IS NOT NULL
BEGIN
    UPDATE dbo.ShutterBillingSettings
    SET ShutterFloorId = (SELECT TOP (1) ShutterFloorId FROM dbo.ShutterFloors ORDER BY DisplayOrder, ShutterFloorId)
    WHERE ShutterFloorId IS NULL;

    ALTER TABLE dbo.ShutterBillingSettings ALTER COLUMN ShutterFloorId INT NOT NULL;
END;
GO

IF COL_LENGTH(N'dbo.ShutterBillingSettings', N'ShutterFloorId') IS NOT NULL
BEGIN
    IF EXISTS (
        SELECT 1
        FROM sys.key_constraints kc
        INNER JOIN sys.index_columns ic
            ON ic.object_id = kc.parent_object_id AND ic.index_id = kc.unique_index_id
        INNER JOIN sys.columns c
            ON c.object_id = ic.object_id AND c.column_id = ic.column_id
        WHERE kc.parent_object_id = OBJECT_ID(N'dbo.ShutterBillingSettings')
          AND kc.type = N'PK'
          AND c.name <> N'ShutterFloorId'
    )
    BEGIN
        ALTER TABLE dbo.ShutterBillingSettings DROP CONSTRAINT PK_ShutterBillingSettings;
    END;

    IF NOT EXISTS (
        SELECT 1
        FROM sys.key_constraints
        WHERE name = N'PK_ShutterBillingSettings'
          AND parent_object_id = OBJECT_ID(N'dbo.ShutterBillingSettings')
    )
    BEGIN
        ALTER TABLE dbo.ShutterBillingSettings
        ADD CONSTRAINT PK_ShutterBillingSettings PRIMARY KEY (ShutterFloorId);
    END;

    IF NOT EXISTS (
        SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ShutterBillingSettings_Floor'
    )
    BEGIN
        ALTER TABLE dbo.ShutterBillingSettings
        ADD CONSTRAINT FK_ShutterBillingSettings_Floor FOREIGN KEY (ShutterFloorId)
            REFERENCES dbo.ShutterFloors (ShutterFloorId) ON DELETE CASCADE;
    END;
END;
GO

IF COL_LENGTH(N'dbo.ShutterRentHikeEvents', N'ShutterFloorId') IS NULL
BEGIN
    ALTER TABLE dbo.ShutterRentHikeEvents ADD ShutterFloorId INT NULL;

    ALTER TABLE dbo.ShutterRentHikeEvents
    ADD CONSTRAINT FK_ShutterRentHikeEvents_Floor FOREIGN KEY (ShutterFloorId)
        REFERENCES dbo.ShutterFloors (ShutterFloorId);
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ShutterFloors_List
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ShutterFloorId, Name, DisplayOrder
    FROM dbo.ShutterFloors
    ORDER BY DisplayOrder, Name;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ShutterFloors_Create
    @Name NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Trimmed NVARCHAR(100) = LTRIM(RTRIM(@Name));

    IF @Trimmed = N''
    BEGIN
        RAISERROR('Floor name is required.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM dbo.ShutterFloors WHERE Name = @Trimmed)
    BEGIN
        RAISERROR('A floor with this name already exists.', 16, 1);
        RETURN;
    END;

    DECLARE @Order INT = ISNULL((SELECT MAX(DisplayOrder) FROM dbo.ShutterFloors), -1) + 1;
    DECLARE @FloorId INT;

    INSERT INTO dbo.ShutterFloors (Name, DisplayOrder)
    VALUES (@Trimmed, @Order);

    SET @FloorId = SCOPE_IDENTITY();

    IF NOT EXISTS (SELECT 1 FROM dbo.ShutterBillingSettings WHERE ShutterFloorId = @FloorId)
    BEGIN
        INSERT INTO dbo.ShutterBillingSettings (ShutterFloorId)
        VALUES (@FloorId);
    END;

    SELECT @FloorId AS ShutterFloorId, @Trimmed AS Name, @Order AS DisplayOrder;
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

    IF NOT EXISTS (SELECT 1 FROM dbo.ShutterBillingSettings WHERE ShutterFloorId = @ShutterFloorId)
    BEGIN
        INSERT INTO dbo.ShutterBillingSettings (ShutterFloorId)
        VALUES (@ShutterFloorId);
    END;

    UPDATE dbo.ShutterBillingSettings
    SET
        RentDueDay = @RentDueDay,
        MaintenanceDueDay = @MaintenanceDueDay,
        LateFineMode = @LateFineMode,
        LateFineValue = @LateFineValue,
        LateFineAppliesTo = @LateFineAppliesTo,
        UpdatedUtc = SYSUTCDATETIME()
    WHERE ShutterFloorId = @ShutterFloorId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Shutters_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        s.ShutterId,
        s.ShutterNo,
        s.RentPerMonth,
        s.MaintenancePerMonth,
        s.CreatedUtc,
        s.UpdatedUtc,
        t.ShutterTenancyId,
        t.TenantName,
        t.Mobile,
        t.Village,
        t.City,
        t.Pincode,
        t.State,
        t.AdvanceAmount,
        t.AllocatedDate,
        CAST(CASE WHEN t.ShutterTenancyId IS NULL THEN 0 ELSE 1 END AS BIT) AS IsOccupied,
        s.ShutterFloorId,
        f.Name AS FloorName
    FROM dbo.Shutters s
    INNER JOIN dbo.ShutterFloors f ON f.ShutterFloorId = s.ShutterFloorId
    LEFT JOIN dbo.ShutterTenancies t
        ON t.ShutterId = s.ShutterId AND t.VacatedDate IS NULL
    ORDER BY f.DisplayOrder, f.Name, s.ShutterNo;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Shutters_GetById
    @ShutterId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        s.ShutterId,
        s.ShutterNo,
        s.RentPerMonth,
        s.MaintenancePerMonth,
        s.CreatedUtc,
        s.UpdatedUtc,
        t.ShutterTenancyId,
        t.TenantName,
        t.Mobile,
        t.Village,
        t.City,
        t.Pincode,
        t.State,
        t.AdvanceAmount,
        t.AllocatedDate,
        CAST(CASE WHEN t.ShutterTenancyId IS NULL THEN 0 ELSE 1 END AS BIT) AS IsOccupied,
        s.ShutterFloorId,
        f.Name AS FloorName
    FROM dbo.Shutters s
    INNER JOIN dbo.ShutterFloors f ON f.ShutterFloorId = s.ShutterFloorId
    LEFT JOIN dbo.ShutterTenancies t
        ON t.ShutterId = s.ShutterId AND t.VacatedDate IS NULL
    WHERE s.ShutterId = @ShutterId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Shutters_Create
    @ShutterNo NVARCHAR(50),
    @RentPerMonth DECIMAL(18, 2),
    @MaintenancePerMonth DECIMAL(18, 2),
    @ShutterFloorId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

  IF @ShutterFloorId IS NULL
    SET @ShutterFloorId = (SELECT TOP (1) ShutterFloorId FROM dbo.ShutterFloors ORDER BY DisplayOrder, ShutterFloorId);

    IF NOT EXISTS (SELECT 1 FROM dbo.ShutterFloors WHERE ShutterFloorId = @ShutterFloorId)
    BEGIN
        RAISERROR('Floor was not found.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM dbo.Shutters WHERE ShutterNo = @ShutterNo)
    BEGIN
        RAISERROR('Shutter number already exists.', 16, 1);
        RETURN;
    END;

    INSERT INTO dbo.Shutters (ShutterNo, RentPerMonth, MaintenancePerMonth, ShutterFloorId)
    VALUES (@ShutterNo, @RentPerMonth, @MaintenancePerMonth, @ShutterFloorId);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS ShutterId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Shutters_Update
    @ShutterId INT,
    @ShutterNo NVARCHAR(50),
    @RentPerMonth DECIMAL(18, 2),
    @MaintenancePerMonth DECIMAL(18, 2),
    @ShutterFloorId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Shutters WHERE ShutterId = @ShutterId)
    BEGIN
        RAISERROR('Shutter was not found.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.ShutterFloors WHERE ShutterFloorId = @ShutterFloorId)
    BEGIN
        RAISERROR('Floor was not found.', 16, 1);
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM dbo.Shutters WHERE ShutterNo = @ShutterNo AND ShutterId <> @ShutterId)
    BEGIN
        RAISERROR('Shutter number already exists.', 16, 1);
        RETURN;
    END;

    UPDATE dbo.Shutters
    SET
        ShutterNo = @ShutterNo,
        RentPerMonth = @RentPerMonth,
        MaintenancePerMonth = @MaintenancePerMonth,
        ShutterFloorId = @ShutterFloorId,
        UpdatedUtc = SYSUTCDATETIME()
    WHERE ShutterId = @ShutterId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ShutterRentHike_Apply
    @HikeType NVARCHAR(20),
    @HikeValue DECIMAL(18, 4),
    @AppliesTo NVARCHAR(20),
    @EffectiveFrom DATE,
    @UpdateActiveTenancies BIT,
    @ShutterFloorId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.ShutterFloors WHERE ShutterFloorId = @ShutterFloorId)
    BEGIN
        RAISERROR('Floor was not found.', 16, 1);
        RETURN;
    END;

    DECLARE @EventId INT;

    INSERT INTO dbo.ShutterRentHikeEvents (HikeType, HikeValue, AppliesTo, EffectiveFrom, ShutterFloorId)
    VALUES (@HikeType, @HikeValue, @AppliesTo, @EffectiveFrom, @ShutterFloorId);

    SET @EventId = SCOPE_IDENTITY();

    DECLARE @ShutterId INT;
    DECLARE @OldRent DECIMAL(18, 2);
    DECLARE @OldMaint DECIMAL(18, 2);
    DECLARE @NewRent DECIMAL(18, 2);
    DECLARE @NewMaint DECIMAL(18, 2);

    DECLARE shutter_cursor CURSOR LOCAL FAST_FORWARD FOR
        SELECT ShutterId, RentPerMonth, MaintenancePerMonth
        FROM dbo.Shutters
        WHERE ShutterFloorId = @ShutterFloorId;

    OPEN shutter_cursor;
    FETCH NEXT FROM shutter_cursor INTO @ShutterId, @OldRent, @OldMaint;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @NewRent = @OldRent;
        SET @NewMaint = @OldMaint;

        IF @AppliesTo IN (N'Rent', N'Both')
        BEGIN
            SET @NewRent = CASE
                WHEN @HikeType = N'Percent' THEN ROUND(@OldRent * (1 + @HikeValue / 100.0), 0)
                ELSE @OldRent + @HikeValue
            END;
        END;

        IF @AppliesTo IN (N'Maintenance', N'Both')
        BEGIN
            SET @NewMaint = CASE
                WHEN @HikeType = N'Percent' THEN ROUND(@OldMaint * (1 + @HikeValue / 100.0), 0)
                ELSE @OldMaint + @HikeValue
            END;
        END;

        UPDATE dbo.Shutters
        SET RentPerMonth = @NewRent, MaintenancePerMonth = @NewMaint, UpdatedUtc = SYSUTCDATETIME()
        WHERE ShutterId = @ShutterId;

        IF @UpdateActiveTenancies = 1
        BEGIN
            UPDATE dbo.ShutterTenancies
            SET
                RentPerMonth = @NewRent,
                MaintenancePerMonth = @NewMaint
            WHERE ShutterId = @ShutterId AND VacatedDate IS NULL;
        END;

        INSERT INTO dbo.ShutterRentHikeDetails (
            ShutterRentHikeEventId,
            ShutterId,
            OldRentPerMonth,
            NewRentPerMonth,
            OldMaintenancePerMonth,
            NewMaintenancePerMonth
        )
        VALUES (@EventId, @ShutterId, @OldRent, @NewRent, @OldMaint, @NewMaint);

        FETCH NEXT FROM shutter_cursor INTO @ShutterId, @OldRent, @OldMaint;
    END;

    CLOSE shutter_cursor;
    DEALLOCATE shutter_cursor;

    SELECT @EventId AS ShutterRentHikeEventId;
END;
GO