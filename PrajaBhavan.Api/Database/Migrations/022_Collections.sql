IF OBJECT_ID(N'dbo.ShutterCollections', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ShutterCollections
    (
        ShutterCollectionId BIGINT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_ShutterCollections PRIMARY KEY,
        ShutterId INT NOT NULL,
        ShutterTenancyId INT NOT NULL,
        CollectionDate DATE NOT NULL,
        RentAmount DECIMAL(18, 2) NOT NULL,
        MaintenanceAmount DECIMAL(18, 2) NOT NULL,
        LateFineAmount DECIMAL(18, 2) NOT NULL,
        AdvanceAmount DECIMAL(18, 2) NOT NULL,
        TotalAmount DECIMAL(18, 2) NOT NULL,
        Instrument NVARCHAR(10) NOT NULL,
        BankAccountId INT NULL,
        PaymentMode NVARCHAR(20) NULL,
        ContraLedgerAccountId INT NOT NULL,
        CashBankTransactionId BIGINT NULL,
        Notes NVARCHAR(500) NULL,
        CreatedUtc DATETIME2(7) NOT NULL CONSTRAINT DF_ShutterCollections_CreatedUtc DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_ShutterCollections_Shutter FOREIGN KEY (ShutterId) REFERENCES dbo.Shutters (ShutterId),
        CONSTRAINT FK_ShutterCollections_Tenancy FOREIGN KEY (ShutterTenancyId)
            REFERENCES dbo.ShutterTenancies (ShutterTenancyId),
        CONSTRAINT FK_ShutterCollections_Bank FOREIGN KEY (BankAccountId) REFERENCES dbo.BankAccounts (BankAccountId),
        CONSTRAINT FK_ShutterCollections_ContraLedger FOREIGN KEY (ContraLedgerAccountId)
            REFERENCES dbo.LedgerAccounts (LedgerAccountId),
        CONSTRAINT FK_ShutterCollections_CashBank FOREIGN KEY (CashBankTransactionId)
            REFERENCES dbo.CashBankTransactions (CashBankTransactionId)
    );
END;
GO

IF OBJECT_ID(N'dbo.PrajaBhavanCollections', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PrajaBhavanCollections
    (
        PrajaBhavanCollectionId BIGINT IDENTITY(1, 1) NOT NULL
            CONSTRAINT PK_PrajaBhavanCollections PRIMARY KEY,
        HallBookingId INT NOT NULL,
        CollectionDate DATE NOT NULL,
        Amount DECIMAL(18, 2) NOT NULL,
        Instrument NVARCHAR(10) NOT NULL,
        BankAccountId INT NULL,
        PaymentMode NVARCHAR(20) NULL,
        ContraLedgerAccountId INT NOT NULL,
        CashBankTransactionId BIGINT NULL,
        Notes NVARCHAR(500) NULL,
        CreatedUtc DATETIME2(7) NOT NULL CONSTRAINT DF_PrajaBhavanCollections_CreatedUtc DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT FK_PrajaBhavanCollections_Booking FOREIGN KEY (HallBookingId)
            REFERENCES dbo.HallBookings (HallBookingId),
        CONSTRAINT FK_PrajaBhavanCollections_Bank FOREIGN KEY (BankAccountId) REFERENCES dbo.BankAccounts (BankAccountId),
        CONSTRAINT FK_PrajaBhavanCollections_ContraLedger FOREIGN KEY (ContraLedgerAccountId)
            REFERENCES dbo.LedgerAccounts (LedgerAccountId),
        CONSTRAINT FK_PrajaBhavanCollections_CashBank FOREIGN KEY (CashBankTransactionId)
            REFERENCES dbo.CashBankTransactions (CashBankTransactionId)
    );
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ShutterCollection_Search
    @Query NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Q NVARCHAR(202) = N'%' + LTRIM(RTRIM(ISNULL(@Query, N''))) + N'%';

    SELECT TOP (25)
        s.ShutterId,
        s.ShutterNo,
        f.Name AS FloorName,
        t.ShutterTenancyId,
        t.TenantName,
        t.Mobile,
        t.Village,
        t.City,
        t.Pincode,
        t.State
    FROM dbo.Shutters s
    INNER JOIN dbo.ShutterFloors f ON f.ShutterFloorId = s.ShutterFloorId
    INNER JOIN dbo.ShutterTenancies t ON t.ShutterId = s.ShutterId AND t.VacatedDate IS NULL
    WHERE @Query IS NULL
        OR LTRIM(RTRIM(@Query)) = N''
        OR s.ShutterNo LIKE @Q
        OR t.TenantName LIKE @Q
        OR t.Mobile LIKE @Q
    ORDER BY f.DisplayOrder, s.ShutterNo;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ShutterCollection_Insert
    @ShutterId INT,
    @ShutterTenancyId INT,
    @CollectionDate DATE,
    @RentAmount DECIMAL(18, 2),
    @MaintenanceAmount DECIMAL(18, 2),
    @LateFineAmount DECIMAL(18, 2),
    @AdvanceAmount DECIMAL(18, 2),
    @TotalAmount DECIMAL(18, 2),
    @Instrument NVARCHAR(10),
    @BankAccountId INT,
    @PaymentMode NVARCHAR(20),
    @ContraLedgerAccountId INT,
    @CashBankTransactionId BIGINT,
    @Notes NVARCHAR(500),
    @AdvanceToAdd DECIMAL(18, 2)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.ShutterCollections (
        ShutterId,
        ShutterTenancyId,
        CollectionDate,
        RentAmount,
        MaintenanceAmount,
        LateFineAmount,
        AdvanceAmount,
        TotalAmount,
        Instrument,
        BankAccountId,
        PaymentMode,
        ContraLedgerAccountId,
        CashBankTransactionId,
        Notes
    )
    VALUES (
        @ShutterId,
        @ShutterTenancyId,
        @CollectionDate,
        @RentAmount,
        @MaintenanceAmount,
        @LateFineAmount,
        @AdvanceAmount,
        @TotalAmount,
        @Instrument,
        @BankAccountId,
        @PaymentMode,
        @ContraLedgerAccountId,
        @CashBankTransactionId,
        @Notes
    );

    IF @AdvanceToAdd > 0
    BEGIN
        UPDATE dbo.ShutterTenancies
        SET AdvanceAmount = AdvanceAmount + @AdvanceToAdd
        WHERE ShutterTenancyId = @ShutterTenancyId;
    END;

    SELECT CAST(SCOPE_IDENTITY() AS BIGINT) AS ShutterCollectionId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_PrajaBhavanCollection_Search
    @Query NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Q NVARCHAR(202) = N'%' + LTRIM(RTRIM(ISNULL(@Query, N''))) + N'%';

    SELECT TOP (25)
        b.HallBookingId,
        h.Name AS HallName,
        b.EventDate,
        b.SessionSlot,
        b.BookingStatus,
        b.GuestName,
        b.GuestMobile,
        b.MemberName,
        b.ChargedAmount
    FROM dbo.HallBookings b
    INNER JOIN dbo.FunctionHalls h ON h.FunctionHallId = b.FunctionHallId
    WHERE b.BookingStatus <> N'Cancelled'
        AND (
            @Query IS NULL
            OR LTRIM(RTRIM(@Query)) = N''
            OR CAST(b.HallBookingId AS NVARCHAR(20)) LIKE @Q
            OR b.GuestName LIKE @Q
            OR b.GuestMobile LIKE @Q
            OR b.MemberName LIKE @Q
        )
    ORDER BY b.EventDate DESC, b.HallBookingId DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_PrajaBhavanCollection_Insert
    @HallBookingId INT,
    @CollectionDate DATE,
    @Amount DECIMAL(18, 2),
    @Instrument NVARCHAR(10),
    @BankAccountId INT,
    @PaymentMode NVARCHAR(20),
    @ContraLedgerAccountId INT,
    @CashBankTransactionId BIGINT,
    @Notes NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.PrajaBhavanCollections (
        HallBookingId,
        CollectionDate,
        Amount,
        Instrument,
        BankAccountId,
        PaymentMode,
        ContraLedgerAccountId,
        CashBankTransactionId,
        Notes
    )
    VALUES (
        @HallBookingId,
        @CollectionDate,
        @Amount,
        @Instrument,
        @BankAccountId,
        @PaymentMode,
        @ContraLedgerAccountId,
        @CashBankTransactionId,
        @Notes
    );

    SELECT CAST(SCOPE_IDENTITY() AS BIGINT) AS PrajaBhavanCollectionId;
END;
GO