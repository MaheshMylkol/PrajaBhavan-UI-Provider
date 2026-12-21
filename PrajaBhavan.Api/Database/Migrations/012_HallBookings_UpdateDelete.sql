-- Update / delete hall bookings; availability can exclude one booking (for edits).

CREATE OR ALTER PROCEDURE dbo.usp_HallBookings_GetSessionSlotsForDate
    @FunctionHallId INT,
    @EventDate DATE,
    @ExcludeHallBookingId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT SessionSlot
    FROM dbo.HallBookings
    WHERE FunctionHallId = @FunctionHallId
      AND EventDate = @EventDate
      AND (@ExcludeHallBookingId IS NULL OR HallBookingId <> @ExcludeHallBookingId)
    ORDER BY SessionSlot;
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

CREATE OR ALTER PROCEDURE dbo.usp_HallBookings_Delete
    @HallBookingId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.HallBookings WHERE HallBookingId = @HallBookingId)
    BEGIN
        RAISERROR('Booking was not found.', 16, 1);
        RETURN;
    END;

    DELETE FROM dbo.HallBookings WHERE HallBookingId = @HallBookingId;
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