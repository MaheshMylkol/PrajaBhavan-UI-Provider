IF OBJECT_ID(N'dbo.HallBookingDocuments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HallBookingDocuments
    (
        HallBookingDocumentId INT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_HallBookingDocuments PRIMARY KEY,
        HallBookingId INT NOT NULL,
        DocumentType NVARCHAR(50) NOT NULL,
        StoredRelativePath NVARCHAR(500) NOT NULL,
        OriginalFileName NVARCHAR(260) NOT NULL,
        ContentType NVARCHAR(100) NOT NULL,
        FileSizeBytes BIGINT NOT NULL,
        UploadedUtc DATETIME2(7) NOT NULL CONSTRAINT DF_HallBookingDocuments_UploadedUtc DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_HallBookingDocuments_HallBookings FOREIGN KEY (HallBookingId)
            REFERENCES dbo.HallBookings (HallBookingId) ON DELETE CASCADE,
        CONSTRAINT UQ_HallBookingDocuments_Booking_Type UNIQUE (HallBookingId, DocumentType)
    );
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_HallBookingDocuments_GetByBookingId
    @HallBookingId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        HallBookingDocumentId,
        HallBookingId,
        DocumentType,
        StoredRelativePath,
        OriginalFileName,
        ContentType,
        FileSizeBytes,
        UploadedUtc
    FROM dbo.HallBookingDocuments
    WHERE HallBookingId = @HallBookingId
    ORDER BY DocumentType;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_HallBookingDocuments_GetById
    @HallBookingDocumentId INT,
    @HallBookingId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        HallBookingDocumentId,
        HallBookingId,
        DocumentType,
        StoredRelativePath,
        OriginalFileName,
        ContentType,
        FileSizeBytes,
        UploadedUtc
    FROM dbo.HallBookingDocuments
    WHERE HallBookingDocumentId = @HallBookingDocumentId
      AND HallBookingId = @HallBookingId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_HallBookingDocuments_Upsert
    @HallBookingId INT,
    @DocumentType NVARCHAR(50),
    @StoredRelativePath NVARCHAR(500),
    @OriginalFileName NVARCHAR(260),
    @ContentType NVARCHAR(100),
    @FileSizeBytes BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.HallBookings WHERE HallBookingId = @HallBookingId)
    BEGIN
        RAISERROR('Booking was not found.', 16, 1);
        RETURN;
    END;

    MERGE dbo.HallBookingDocuments AS target
    USING (
        SELECT
            @HallBookingId AS HallBookingId,
            @DocumentType AS DocumentType
    ) AS source
    ON target.HallBookingId = source.HallBookingId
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
            HallBookingId,
            DocumentType,
            StoredRelativePath,
            OriginalFileName,
            ContentType,
            FileSizeBytes
        )
        VALUES (
            @HallBookingId,
            @DocumentType,
            @StoredRelativePath,
            @OriginalFileName,
            @ContentType,
            @FileSizeBytes
        );

    SELECT
        HallBookingDocumentId,
        HallBookingId,
        DocumentType,
        StoredRelativePath,
        OriginalFileName,
        ContentType,
        FileSizeBytes,
        UploadedUtc
    FROM dbo.HallBookingDocuments
    WHERE HallBookingId = @HallBookingId
      AND DocumentType = @DocumentType;
END;
GO