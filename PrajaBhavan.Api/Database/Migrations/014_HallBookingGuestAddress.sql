IF COL_LENGTH(N'dbo.HallBookings', N'GuestAddress') IS NULL
BEGIN
    ALTER TABLE dbo.HallBookings ADD GuestAddress NVARCHAR(500) NULL;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_HallBookings_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        b.HallBookingId,
        b.FunctionHallId,
        h.Name AS HallName,
        b.EventDate,
        b.SessionSlot,
        b.EventStartUtc,
        b.EventEndUtc,
        b.BookingStatus,
        b.IsMemberBooking,
        b.GuestName,
        b.GuestMobile,
        b.GuestAddress,
        b.PodupuMemberId,
        b.AccountNumber,
        b.MemberName,
        b.MembershipTypeAtBooking,
        b.ConcessionApplied,
        b.ConcessionReasonCode,
        b.StandardAmount,
        b.ChargedAmount,
        b.PricingDate,
        b.EventCategory,
        b.CreatedUtc
    FROM dbo.HallBookings b
    INNER JOIN dbo.FunctionHalls h ON h.FunctionHallId = b.FunctionHallId
    ORDER BY b.EventDate DESC, b.SessionSlot;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_HallBookings_GetById
    @HallBookingId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        b.HallBookingId,
        b.FunctionHallId,
        h.Name AS HallName,
        b.EventDate,
        b.SessionSlot,
        b.EventStartUtc,
        b.EventEndUtc,
        b.BookingStatus,
        b.IsMemberBooking,
        b.GuestName,
        b.GuestMobile,
        b.GuestAddress,
        b.PodupuMemberId,
        b.AccountNumber,
        b.MemberName,
        b.MembershipTypeAtBooking,
        b.ConcessionApplied,
        b.ConcessionReasonCode,
        b.StandardAmount,
        b.ChargedAmount,
        b.PricingDate,
        b.EventCategory,
        b.CreatedUtc
    FROM dbo.HallBookings b
    INNER JOIN dbo.FunctionHalls h ON h.FunctionHallId = b.FunctionHallId
    WHERE b.HallBookingId = @HallBookingId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_HallBookings_Create
    @FunctionHallId INT,
    @EventDate DATE,
    @SessionSlot NVARCHAR(20),
    @EventStartUtc DATETIME2(7),
    @EventEndUtc DATETIME2(7),
    @IsMemberBooking BIT,
    @GuestName NVARCHAR(200) = NULL,
    @GuestMobile NVARCHAR(20) = NULL,
    @GuestAddress NVARCHAR(500) = NULL,
    @PodupuMemberId INT = NULL,
    @AccountNumber INT = NULL,
    @MemberName NVARCHAR(200) = NULL,
    @MembershipTypeAtBooking NVARCHAR(50) = NULL,
    @MemberStatusAtBooking NVARCHAR(50) = NULL,
    @MembershipStatusAtBooking NVARCHAR(50) = NULL,
    @ConcessionApplied BIT,
    @ConcessionReasonCode NVARCHAR(50) = NULL,
    @StandardAmount DECIMAL(18, 2),
    @ChargedAmount DECIMAL(18, 2),
    @PricingDate DATE,
    @EventCategory NVARCHAR(80)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.HallBookings (
        FunctionHallId,
        EventDate,
        SessionSlot,
        EventStartUtc,
        EventEndUtc,
        IsMemberBooking,
        GuestName,
        GuestMobile,
        GuestAddress,
        PodupuMemberId,
        AccountNumber,
        MemberName,
        MembershipTypeAtBooking,
        MemberStatusAtBooking,
        MembershipStatusAtBooking,
        ConcessionApplied,
        ConcessionReasonCode,
        StandardAmount,
        ChargedAmount,
        PricingDate,
        EventCategory
    )
    VALUES (
        @FunctionHallId,
        @EventDate,
        @SessionSlot,
        @EventStartUtc,
        @EventEndUtc,
        @IsMemberBooking,
        @GuestName,
        @GuestMobile,
        @GuestAddress,
        @PodupuMemberId,
        @AccountNumber,
        @MemberName,
        @MembershipTypeAtBooking,
        @MemberStatusAtBooking,
        @MembershipStatusAtBooking,
        @ConcessionApplied,
        @ConcessionReasonCode,
        @StandardAmount,
        @ChargedAmount,
        @PricingDate,
        @EventCategory
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS HallBookingId;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_HallBookings_Update
    @HallBookingId INT,
    @EventDate DATE,
    @SessionSlot NVARCHAR(20),
    @EventStartUtc DATETIME2(7),
    @EventEndUtc DATETIME2(7),
    @IsMemberBooking BIT,
    @GuestName NVARCHAR(200) = NULL,
    @GuestMobile NVARCHAR(20) = NULL,
    @GuestAddress NVARCHAR(500) = NULL,
    @PodupuMemberId INT = NULL,
    @AccountNumber INT = NULL,
    @MemberName NVARCHAR(200) = NULL,
    @MembershipTypeAtBooking NVARCHAR(50) = NULL,
    @MemberStatusAtBooking NVARCHAR(50) = NULL,
    @MembershipStatusAtBooking NVARCHAR(50) = NULL,
    @ConcessionApplied BIT,
    @ConcessionReasonCode NVARCHAR(50) = NULL,
    @StandardAmount DECIMAL(18, 2),
    @ChargedAmount DECIMAL(18, 2),
    @PricingDate DATE,
    @EventCategory NVARCHAR(80)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.HallBookings WHERE HallBookingId = @HallBookingId)
    BEGIN
        RAISERROR('Booking was not found.', 16, 1);
        RETURN;
    END;

    UPDATE dbo.HallBookings
    SET
        EventDate = @EventDate,
        SessionSlot = @SessionSlot,
        EventStartUtc = @EventStartUtc,
        EventEndUtc = @EventEndUtc,
        IsMemberBooking = @IsMemberBooking,
        GuestName = @GuestName,
        GuestMobile = @GuestMobile,
        GuestAddress = @GuestAddress,
        PodupuMemberId = @PodupuMemberId,
        AccountNumber = @AccountNumber,
        MemberName = @MemberName,
        MembershipTypeAtBooking = @MembershipTypeAtBooking,
        MemberStatusAtBooking = @MemberStatusAtBooking,
        MembershipStatusAtBooking = @MembershipStatusAtBooking,
        ConcessionApplied = @ConcessionApplied,
        ConcessionReasonCode = @ConcessionReasonCode,
        StandardAmount = @StandardAmount,
        ChargedAmount = @ChargedAmount,
        PricingDate = @PricingDate,
        EventCategory = @EventCategory
    WHERE HallBookingId = @HallBookingId;
END;
GO