/* Tenancies, billing settings, rent hike, documents on tenancy, slim Shutters to units. */

IF OBJECT_ID(N'dbo.ShutterTenancies', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ShutterTenancies
    (
        ShutterTenancyId INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_ShutterTenancies PRIMARY KEY,
        ShutterId INT NOT NULL,
        TenantName NVARCHAR(200) NOT NULL,
        Mobile NVARCHAR(20) NOT NULL,
        Village NVARCHAR(120) NOT NULL,
        City NVARCHAR(120) NOT NULL,
        Pincode NVARCHAR(10) NOT NULL,
        State NVARCHAR(80) NOT NULL,
        RentPerMonth DECIMAL(18, 2) NOT NULL,
        MaintenancePerMonth DECIMAL(18, 2) NOT NULL,
        AdvanceAmount DECIMAL(18, 2) NOT NULL CONSTRAINT DF_ShutterTenancies_Advance DEFAULT (0),
        AllocatedDate DATE NOT NULL,
        VacatedDate DATE NULL,
        CreatedUtc DATETIME2(7) NOT NULL CONSTRAINT DF_ShutterTenancies_CreatedUtc DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_ShutterTenancies_Shutters FOREIGN KEY (ShutterId)
            REFERENCES dbo.Shutters (ShutterId) ON DELETE CASCADE
    );

    CREATE UNIQUE INDEX UX_ShutterTenancies_Active
        ON dbo.ShutterTenancies (ShutterId)
        WHERE VacatedDate IS NULL;
END;
GO

IF OBJECT_ID(N'dbo.ShutterBillingSettings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ShutterBillingSettings
    (
        ShutterBillingSettingsId INT NOT NULL CONSTRAINT PK_ShutterBillingSettings PRIMARY KEY DEFAULT (1),
        RentDueDay INT NOT NULL CONSTRAINT DF_ShutterBilling_RentDueDay DEFAULT (10),
        MaintenanceDueDay INT NOT NULL CONSTRAINT DF_ShutterBilling_MaintDueDay DEFAULT (10),
        LateFineMode NVARCHAR(40) NOT NULL CONSTRAINT DF_ShutterBilling_LateFineMode DEFAULT (N'PerDay'),
        LateFineValue DECIMAL(18, 4) NOT NULL CONSTRAINT DF_ShutterBilling_LateFineValue DEFAULT (0),
        LateFineAppliesTo NVARCHAR(20) NOT NULL CONSTRAINT DF_ShutterBilling_LateFineAppliesTo DEFAULT (N'Rent'),
        UpdatedUtc DATETIME2(7) NOT NULL CONSTRAINT DF_ShutterBilling_UpdatedUtc DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT CK_ShutterBillingSettings_Singleton CHECK (ShutterBillingSettingsId = 1),
        CONSTRAINT CK_ShutterBilling_RentDueDay CHECK (RentDueDay BETWEEN 1 AND 31),
        CONSTRAINT CK_ShutterBilling_MaintDueDay CHECK (MaintenanceDueDay BETWEEN 1 AND 31)
    );

    INSERT INTO dbo.ShutterBillingSettings (ShutterBillingSettingsId)
    VALUES (1);
END;
GO

IF OBJECT_ID(N'dbo.ShutterRentHikeEvents', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ShutterRentHikeEvents
    (
        ShutterRentHikeEventId INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_ShutterRentHikeEvents PRIMARY KEY,
        HikeType NVARCHAR(20) NOT NULL,
        HikeValue DECIMAL(18, 4) NOT NULL,
        AppliesTo NVARCHAR(20) NOT NULL,
        EffectiveFrom DATE NOT NULL,
        AppliedUtc DATETIME2(7) NOT NULL CONSTRAINT DF_ShutterRentHike_AppliedUtc DEFAULT (SYSUTCDATETIME())
    );
END;
GO

IF OBJECT_ID(N'dbo.ShutterRentHikeDetails', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ShutterRentHikeDetails
    (
        ShutterRentHikeDetailId INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_ShutterRentHikeDetails PRIMARY KEY,
        ShutterRentHikeEventId INT NOT NULL,
        ShutterId INT NOT NULL,
        OldRentPerMonth DECIMAL(18, 2) NOT NULL,
        NewRentPerMonth DECIMAL(18, 2) NOT NULL,
        OldMaintenancePerMonth DECIMAL(18, 2) NOT NULL,
        NewMaintenancePerMonth DECIMAL(18, 2) NOT NULL,
        CONSTRAINT FK_ShutterRentHikeDetails_Event FOREIGN KEY (ShutterRentHikeEventId)
            REFERENCES dbo.ShutterRentHikeEvents (ShutterRentHikeEventId) ON DELETE CASCADE,
        CONSTRAINT FK_ShutterRentHikeDetails_Shutter FOREIGN KEY (ShutterId)
            REFERENCES dbo.Shutters (ShutterId)
    );
END;
GO

IF COL_LENGTH(N'dbo.ShutterDocuments', N'ShutterTenancyId') IS NULL
BEGIN
    ALTER TABLE dbo.ShutterDocuments ADD ShutterTenancyId INT NULL;
END;
GO

/* Legacy 015 tenant columns -> tenancies. Dynamic SQL avoids compile-time errors when columns are already dropped. */
IF COL_LENGTH(N'dbo.Shutters', N'Name') IS NOT NULL
    AND NOT EXISTS (SELECT 1 FROM dbo.ShutterTenancies)
BEGIN
    EXEC (N'
        INSERT INTO dbo.ShutterTenancies (
            ShutterId,
            TenantName,
            Mobile,
            Village,
            City,
            Pincode,
            State,
            RentPerMonth,
            MaintenancePerMonth,
            AdvanceAmount,
            AllocatedDate,
            VacatedDate
        )
        SELECT
            ShutterId,
            Name,
            Mobile,
            Village,
            City,
            Pincode,
            State,
            RentPerMonth,
            MaintenancePerMonth,
            AdvanceAmount,
            CAST(CreatedUtc AS DATE),
            NULL
        FROM dbo.Shutters
        WHERE LEN(LTRIM(RTRIM(Name))) > 0;
    ');
END;
GO

IF COL_LENGTH(N'dbo.ShutterDocuments', N'ShutterId') IS NOT NULL
BEGIN
    EXEC (N'
        UPDATE d
        SET d.ShutterTenancyId = t.ShutterTenancyId
        FROM dbo.ShutterDocuments d
        INNER JOIN dbo.ShutterTenancies t
            ON t.ShutterId = d.ShutterId AND t.VacatedDate IS NULL
        WHERE d.ShutterTenancyId IS NULL;
    ');
END;
GO

IF EXISTS (
    SELECT 1
    FROM sys.key_constraints
    WHERE name = N'UQ_ShutterDocuments_Shutter_Type'
        AND parent_object_id = OBJECT_ID(N'dbo.ShutterDocuments')
)
BEGIN
    ALTER TABLE dbo.ShutterDocuments DROP CONSTRAINT UQ_ShutterDocuments_Shutter_Type;
END;
GO

IF EXISTS (
    SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ShutterDocuments_Shutters'
)
BEGIN
    ALTER TABLE dbo.ShutterDocuments DROP CONSTRAINT FK_ShutterDocuments_Shutters;
END;
GO

IF COL_LENGTH(N'dbo.ShutterDocuments', N'ShutterId') IS NOT NULL
BEGIN
    EXEC (N'ALTER TABLE dbo.ShutterDocuments DROP COLUMN ShutterId;');
END;
GO

IF COL_LENGTH(N'dbo.ShutterDocuments', N'ShutterTenancyId') IS NOT NULL
    AND NOT EXISTS (
        SELECT 1
        FROM dbo.ShutterDocuments
        WHERE ShutterTenancyId IS NULL
    )
BEGIN
    ALTER TABLE dbo.ShutterDocuments ALTER COLUMN ShutterTenancyId INT NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ShutterDocuments_ShutterTenancies'
)
    AND COL_LENGTH(N'dbo.ShutterDocuments', N'ShutterTenancyId') IS NOT NULL
    AND NOT EXISTS (
        SELECT 1
        FROM dbo.ShutterDocuments
        WHERE ShutterTenancyId IS NULL
    )
BEGIN
    ALTER TABLE dbo.ShutterDocuments
        ADD CONSTRAINT FK_ShutterDocuments_ShutterTenancies FOREIGN KEY (ShutterTenancyId)
            REFERENCES dbo.ShutterTenancies (ShutterTenancyId) ON DELETE CASCADE;
END;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes WHERE name = N'UQ_ShutterDocuments_Tenancy_Type'
)
    AND COL_LENGTH(N'dbo.ShutterDocuments', N'ShutterTenancyId') IS NOT NULL
BEGIN
    CREATE UNIQUE INDEX UQ_ShutterDocuments_Tenancy_Type
        ON dbo.ShutterDocuments (ShutterTenancyId, DocumentType);
END;
GO

IF COL_LENGTH(N'dbo.Shutters', N'Name') IS NOT NULL
BEGIN
    EXEC (N'
        ALTER TABLE dbo.Shutters DROP COLUMN Name;
        ALTER TABLE dbo.Shutters DROP COLUMN Mobile;
        ALTER TABLE dbo.Shutters DROP COLUMN Village;
        ALTER TABLE dbo.Shutters DROP COLUMN City;
        ALTER TABLE dbo.Shutters DROP COLUMN Pincode;
        ALTER TABLE dbo.Shutters DROP COLUMN State;
        ALTER TABLE dbo.Shutters DROP COLUMN AdvanceAmount;
    ');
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
        CAST(CASE WHEN t.ShutterTenancyId IS NULL THEN 0 ELSE 1 END AS BIT) AS IsOccupied
    FROM dbo.Shutters s
    LEFT JOIN dbo.ShutterTenancies t
        ON t.ShutterId = s.ShutterId AND t.VacatedDate IS NULL
    ORDER BY s.ShutterNo;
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
        CAST(CASE WHEN t.ShutterTenancyId IS NULL THEN 0 ELSE 1 END AS BIT) AS IsOccupied
    FROM dbo.Shutters s
    LEFT JOIN dbo.ShutterTenancies t
        ON t.ShutterId = s.ShutterId AND t.VacatedDate IS NULL
    WHERE s.ShutterId = @ShutterId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Shutters_Create
    @ShutterNo NVARCHAR(50),
    @RentPerMonth DECIMAL(18, 2),
    @MaintenancePerMonth DECIMAL(18, 2)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.Shutters WHERE ShutterNo = @ShutterNo)
    BEGIN
        RAISERROR('Shutter number already exists.', 16, 1);
        RETURN;
    END;

    INSERT INTO dbo.Shutters (ShutterNo, RentPerMonth, MaintenancePerMonth)
    VALUES (@ShutterNo, @RentPerMonth, @MaintenancePerMonth);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS ShutterId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Shutters_Update
    @ShutterId INT,
    @ShutterNo NVARCHAR(50),
    @RentPerMonth DECIMAL(18, 2),
    @MaintenancePerMonth DECIMAL(18, 2)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Shutters WHERE ShutterId = @ShutterId)
    BEGIN
        RAISERROR('Shutter was not found.', 16, 1);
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
        UpdatedUtc = SYSUTCDATETIME()
    WHERE ShutterId = @ShutterId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Shutters_Delete
    @ShutterId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Shutters WHERE ShutterId = @ShutterId)
    BEGIN
        RAISERROR('Shutter was not found.', 16, 1);
        RETURN;
    END;

    DELETE FROM dbo.Shutters WHERE ShutterId = @ShutterId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ShutterTenancies_GetById
    @ShutterTenancyId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ShutterTenancyId,
        ShutterId,
        TenantName,
        Mobile,
        Village,
        City,
        Pincode,
        State,
        RentPerMonth,
        MaintenancePerMonth,
        AdvanceAmount,
        AllocatedDate,
        VacatedDate,
        CreatedUtc
    FROM dbo.ShutterTenancies
    WHERE ShutterTenancyId = @ShutterTenancyId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ShutterTenancies_GetByShutterId
    @ShutterId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ShutterTenancyId,
        ShutterId,
        TenantName,
        Mobile,
        Village,
        City,
        Pincode,
        State,
        RentPerMonth,
        MaintenancePerMonth,
        AdvanceAmount,
        AllocatedDate,
        VacatedDate,
        CreatedUtc
    FROM dbo.ShutterTenancies
    WHERE ShutterId = @ShutterId
    ORDER BY AllocatedDate DESC, ShutterTenancyId DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ShutterTenancies_Allocate
    @ShutterId INT,
    @TenantName NVARCHAR(200),
    @Mobile NVARCHAR(20),
    @Village NVARCHAR(120),
    @City NVARCHAR(120),
    @Pincode NVARCHAR(10),
    @State NVARCHAR(80),
    @RentPerMonth DECIMAL(18, 2),
    @MaintenancePerMonth DECIMAL(18, 2),
    @AdvanceAmount DECIMAL(18, 2),
    @AllocatedDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Shutters WHERE ShutterId = @ShutterId)
    BEGIN
        RAISERROR('Shutter was not found.', 16, 1);
        RETURN;
    END;

    IF EXISTS (
        SELECT 1 FROM dbo.ShutterTenancies
        WHERE ShutterId = @ShutterId AND VacatedDate IS NULL
    )
    BEGIN
        RAISERROR('Shutter is already occupied.', 16, 1);
        RETURN;
    END;

    INSERT INTO dbo.ShutterTenancies (
        ShutterId,
        TenantName,
        Mobile,
        Village,
        City,
        Pincode,
        State,
        RentPerMonth,
        MaintenancePerMonth,
        AdvanceAmount,
        AllocatedDate
    )
    VALUES (
        @ShutterId,
        @TenantName,
        @Mobile,
        @Village,
        @City,
        @Pincode,
        @State,
        @RentPerMonth,
        @MaintenancePerMonth,
        @AdvanceAmount,
        @AllocatedDate
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS ShutterTenancyId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ShutterTenancies_Vacate
    @ShutterId INT,
    @VacatedDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.ShutterTenancies
    SET VacatedDate = @VacatedDate
    WHERE ShutterId = @ShutterId AND VacatedDate IS NULL;

    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('No active tenancy was found for this shutter.', 16, 1);
        RETURN;
    END;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ShutterBillingSettings_Get
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ShutterBillingSettingsId,
        RentDueDay,
        MaintenanceDueDay,
        LateFineMode,
        LateFineValue,
        LateFineAppliesTo,
        UpdatedUtc
    FROM dbo.ShutterBillingSettings
    WHERE ShutterBillingSettingsId = 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ShutterBillingSettings_Update
    @RentDueDay INT,
    @MaintenanceDueDay INT,
    @LateFineMode NVARCHAR(40),
    @LateFineValue DECIMAL(18, 4),
    @LateFineAppliesTo NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.ShutterBillingSettings
    SET
        RentDueDay = @RentDueDay,
        MaintenanceDueDay = @MaintenanceDueDay,
        LateFineMode = @LateFineMode,
        LateFineValue = @LateFineValue,
        LateFineAppliesTo = @LateFineAppliesTo,
        UpdatedUtc = SYSUTCDATETIME()
    WHERE ShutterBillingSettingsId = 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ShutterRentHike_Apply
    @HikeType NVARCHAR(20),
    @HikeValue DECIMAL(18, 4),
    @AppliesTo NVARCHAR(20),
    @EffectiveFrom DATE,
    @UpdateActiveTenancies BIT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @EventId INT;

    INSERT INTO dbo.ShutterRentHikeEvents (HikeType, HikeValue, AppliesTo, EffectiveFrom)
    VALUES (@HikeType, @HikeValue, @AppliesTo, @EffectiveFrom);

    SET @EventId = SCOPE_IDENTITY();

    DECLARE @ShutterId INT;
    DECLARE @OldRent DECIMAL(18, 2);
    DECLARE @OldMaint DECIMAL(18, 2);
    DECLARE @NewRent DECIMAL(18, 2);
    DECLARE @NewMaint DECIMAL(18, 2);

    DECLARE shutter_cursor CURSOR LOCAL FAST_FORWARD FOR
        SELECT ShutterId, RentPerMonth, MaintenancePerMonth FROM dbo.Shutters;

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

CREATE OR ALTER PROCEDURE dbo.usp_ShutterDocuments_GetByTenancyId
    @ShutterTenancyId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ShutterDocumentId,
        ShutterTenancyId,
        DocumentType,
        StoredRelativePath,
        OriginalFileName,
        ContentType,
        FileSizeBytes,
        UploadedUtc
    FROM dbo.ShutterDocuments
    WHERE ShutterTenancyId = @ShutterTenancyId
    ORDER BY DocumentType;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ShutterDocuments_GetById
    @ShutterDocumentId INT,
    @ShutterTenancyId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ShutterDocumentId,
        ShutterTenancyId,
        DocumentType,
        StoredRelativePath,
        OriginalFileName,
        ContentType,
        FileSizeBytes,
        UploadedUtc
    FROM dbo.ShutterDocuments
    WHERE ShutterDocumentId = @ShutterDocumentId
      AND ShutterTenancyId = @ShutterTenancyId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ShutterDocuments_Upsert
    @ShutterTenancyId INT,
    @DocumentType NVARCHAR(50),
    @StoredRelativePath NVARCHAR(500),
    @OriginalFileName NVARCHAR(260),
    @ContentType NVARCHAR(100),
    @FileSizeBytes BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.ShutterTenancies WHERE ShutterTenancyId = @ShutterTenancyId)
    BEGIN
        RAISERROR('Tenancy was not found.', 16, 1);
        RETURN;
    END;

    MERGE dbo.ShutterDocuments AS target
    USING (
        SELECT
            @ShutterTenancyId AS ShutterTenancyId,
            @DocumentType AS DocumentType
    ) AS source
    ON target.ShutterTenancyId = source.ShutterTenancyId
       AND target.DocumentType = source.DocumentType
    WHEN MATCHED THEN
        UPDATE SET
            StoredRelativePath = @StoredRelativePath,
            OriginalFileName = @OriginalFileName,
            ContentType = @ContentType,
            FileSizeBytes = @FileSizeBytes,
            UploadedUtc = SYSUTCDATETIME()
    WHEN NOT MATCHED THEN
        INSERT (
            ShutterTenancyId,
            DocumentType,
            StoredRelativePath,
            OriginalFileName,
            ContentType,
            FileSizeBytes
        )
        VALUES (
            @ShutterTenancyId,
            @DocumentType,
            @StoredRelativePath,
            @OriginalFileName,
            @ContentType,
            @FileSizeBytes
        );

    SELECT
        ShutterDocumentId,
        ShutterTenancyId,
        DocumentType,
        StoredRelativePath,
        OriginalFileName,
        ContentType,
        FileSizeBytes,
        UploadedUtc
    FROM dbo.ShutterDocuments
    WHERE ShutterTenancyId = @ShutterTenancyId
      AND DocumentType = @DocumentType;
END;
GO