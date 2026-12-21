IF OBJECT_ID(N'dbo.Shutters', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Shutters
    (
        ShutterId INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_Shutters PRIMARY KEY,
        ShutterNo NVARCHAR(50) NOT NULL,
        Name NVARCHAR(200) NOT NULL,
        Mobile NVARCHAR(20) NOT NULL,
        Village NVARCHAR(120) NOT NULL,
        City NVARCHAR(120) NOT NULL,
        Pincode NVARCHAR(10) NOT NULL,
        State NVARCHAR(80) NOT NULL,
        RentPerMonth DECIMAL(18, 2) NOT NULL,
        MaintenancePerMonth DECIMAL(18, 2) NOT NULL,
        AdvanceAmount DECIMAL(18, 2) NOT NULL CONSTRAINT DF_Shutters_AdvanceAmount DEFAULT (0),
        CreatedUtc DATETIME2(7) NOT NULL CONSTRAINT DF_Shutters_CreatedUtc DEFAULT (SYSUTCDATETIME()),
        UpdatedUtc DATETIME2(7) NOT NULL CONSTRAINT DF_Shutters_UpdatedUtc DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_Shutters_ShutterNo UNIQUE (ShutterNo)
    );
END;
GO

IF OBJECT_ID(N'dbo.ShutterDocuments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ShutterDocuments
    (
        ShutterDocumentId INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_ShutterDocuments PRIMARY KEY,
        ShutterId INT NOT NULL,
        DocumentType NVARCHAR(50) NOT NULL,
        StoredRelativePath NVARCHAR(500) NOT NULL,
        OriginalFileName NVARCHAR(260) NOT NULL,
        ContentType NVARCHAR(100) NOT NULL,
        FileSizeBytes BIGINT NOT NULL,
        UploadedUtc DATETIME2(7) NOT NULL CONSTRAINT DF_ShutterDocuments_UploadedUtc DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_ShutterDocuments_Shutters FOREIGN KEY (ShutterId)
            REFERENCES dbo.Shutters (ShutterId) ON DELETE CASCADE,
        CONSTRAINT UQ_ShutterDocuments_Shutter_Type UNIQUE (ShutterId, DocumentType)
    );
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Shutters_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ShutterId,
        ShutterNo,
        Name,
        Mobile,
        Village,
        City,
        Pincode,
        State,
        RentPerMonth,
        MaintenancePerMonth,
        AdvanceAmount,
        CreatedUtc,
        UpdatedUtc
    FROM dbo.Shutters
    ORDER BY ShutterNo;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Shutters_GetById
    @ShutterId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ShutterId,
        ShutterNo,
        Name,
        Mobile,
        Village,
        City,
        Pincode,
        State,
        RentPerMonth,
        MaintenancePerMonth,
        AdvanceAmount,
        CreatedUtc,
        UpdatedUtc
    FROM dbo.Shutters
    WHERE ShutterId = @ShutterId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Shutters_Create
    @ShutterNo NVARCHAR(50),
    @Name NVARCHAR(200),
    @Mobile NVARCHAR(20),
    @Village NVARCHAR(120),
    @City NVARCHAR(120),
    @Pincode NVARCHAR(10),
    @State NVARCHAR(80),
    @RentPerMonth DECIMAL(18, 2),
    @MaintenancePerMonth DECIMAL(18, 2),
    @AdvanceAmount DECIMAL(18, 2)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.Shutters WHERE ShutterNo = @ShutterNo)
    BEGIN
        RAISERROR('Shutter number already exists.', 16, 1);
        RETURN;
    END;

    INSERT INTO dbo.Shutters (
        ShutterNo,
        Name,
        Mobile,
        Village,
        City,
        Pincode,
        State,
        RentPerMonth,
        MaintenancePerMonth,
        AdvanceAmount
    )
    VALUES (
        @ShutterNo,
        @Name,
        @Mobile,
        @Village,
        @City,
        @Pincode,
        @State,
        @RentPerMonth,
        @MaintenancePerMonth,
        @AdvanceAmount
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS ShutterId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_Shutters_Update
    @ShutterId INT,
    @ShutterNo NVARCHAR(50),
    @Name NVARCHAR(200),
    @Mobile NVARCHAR(20),
    @Village NVARCHAR(120),
    @City NVARCHAR(120),
    @Pincode NVARCHAR(10),
    @State NVARCHAR(80),
    @RentPerMonth DECIMAL(18, 2),
    @MaintenancePerMonth DECIMAL(18, 2),
    @AdvanceAmount DECIMAL(18, 2)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Shutters WHERE ShutterId = @ShutterId)
    BEGIN
        RAISERROR('Shutter was not found.', 16, 1);
        RETURN;
    END;

    IF EXISTS (
        SELECT 1 FROM dbo.Shutters
        WHERE ShutterNo = @ShutterNo AND ShutterId <> @ShutterId
    )
    BEGIN
        RAISERROR('Shutter number already exists.', 16, 1);
        RETURN;
    END;

    UPDATE dbo.Shutters
    SET
        ShutterNo = @ShutterNo,
        Name = @Name,
        Mobile = @Mobile,
        Village = @Village,
        City = @City,
        Pincode = @Pincode,
        State = @State,
        RentPerMonth = @RentPerMonth,
        MaintenancePerMonth = @MaintenancePerMonth,
        AdvanceAmount = @AdvanceAmount,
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

CREATE OR ALTER PROCEDURE dbo.usp_ShutterDocuments_GetByShutterId
    @ShutterId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ShutterDocumentId,
        ShutterId,
        DocumentType,
        StoredRelativePath,
        OriginalFileName,
        ContentType,
        FileSizeBytes,
        UploadedUtc
    FROM dbo.ShutterDocuments
    WHERE ShutterId = @ShutterId
    ORDER BY DocumentType;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ShutterDocuments_GetById
    @ShutterDocumentId INT,
    @ShutterId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ShutterDocumentId,
        ShutterId,
        DocumentType,
        StoredRelativePath,
        OriginalFileName,
        ContentType,
        FileSizeBytes,
        UploadedUtc
    FROM dbo.ShutterDocuments
    WHERE ShutterDocumentId = @ShutterDocumentId
      AND ShutterId = @ShutterId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ShutterDocuments_Upsert
    @ShutterId INT,
    @DocumentType NVARCHAR(50),
    @StoredRelativePath NVARCHAR(500),
    @OriginalFileName NVARCHAR(260),
    @ContentType NVARCHAR(100),
    @FileSizeBytes BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Shutters WHERE ShutterId = @ShutterId)
    BEGIN
        RAISERROR('Shutter was not found.', 16, 1);
        RETURN;
    END;

    MERGE dbo.ShutterDocuments AS target
    USING (
        SELECT
            @ShutterId AS ShutterId,
            @DocumentType AS DocumentType
    ) AS source
    ON target.ShutterId = source.ShutterId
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
            ShutterId,
            DocumentType,
            StoredRelativePath,
            OriginalFileName,
            ContentType,
            FileSizeBytes
        )
        VALUES (
            @ShutterId,
            @DocumentType,
            @StoredRelativePath,
            @OriginalFileName,
            @ContentType,
            @FileSizeBytes
        );

    SELECT
        ShutterDocumentId,
        ShutterId,
        DocumentType,
        StoredRelativePath,
        OriginalFileName,
        ContentType,
        FileSizeBytes,
        UploadedUtc
    FROM dbo.ShutterDocuments
    WHERE ShutterId = @ShutterId
      AND DocumentType = @DocumentType;
END;
GO