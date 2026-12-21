-- Ceremony / function type (Marriage, Reception, etc.)

IF COL_LENGTH(N'dbo.HallBookings', N'EventCategory') IS NULL
BEGIN
    ALTER TABLE dbo.HallBookings
    ADD EventCategory NVARCHAR(80) NOT NULL
        CONSTRAINT DF_HallBookings_EventCategory DEFAULT (N'Marriage');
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

CREATE OR ALTER PROCEDURE dbo.usp_HallBookings_Create
    @FunctionHallId INT,
    @EventDate DATE,
    @SessionSlot NVARCHAR(20),
    @EventStartUtc DATETIME2(7),
    @EventEndUtc DATETIME2(7),
    @IsMemberBooking BIT,
    @GuestName NVARCHAR(200) = NULL,
    @GuestMobile NVARCHAR(20) = NULL,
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