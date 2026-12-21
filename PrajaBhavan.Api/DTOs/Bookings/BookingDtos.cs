namespace PrajaBhavan.Api.DTOs.Bookings;

public sealed class HallBookingDto
{
    public int HallBookingId { get; init; }
    public int FunctionHallId { get; init; }
    public string HallName { get; init; } = string.Empty;
    public DateOnly EventDate { get; init; }
    public string SessionSlot { get; init; } = string.Empty;
    public DateTime EventStartUtc { get; init; }
    public DateTime EventEndUtc { get; init; }
    public string BookingStatus { get; init; } = string.Empty;
    public bool IsMemberBooking { get; init; }
    public string? GuestName { get; init; }
    public string? GuestMobile { get; init; }
    public string? GuestAddress { get; init; }
    public int? PodupuMemberId { get; init; }
    public int? AccountNumber { get; init; }
    public string? MemberName { get; init; }
    public string? MembershipTypeAtBooking { get; init; }
    public bool ConcessionApplied { get; init; }
    public string? ConcessionReasonCode { get; init; }
    public decimal StandardAmount { get; init; }
    public decimal ChargedAmount { get; init; }
    public DateOnly PricingDate { get; init; }
    public string EventCategory { get; init; } = string.Empty;
    public DateTime CreatedUtc { get; init; }
}

public sealed class CreateHallBookingRequest
{
    public int FunctionHallId { get; init; }
    public DateOnly EventDate { get; init; }
    public string SessionSlot { get; init; } = string.Empty;
    public string EventTypeCode { get; init; } = string.Empty;
    public string EventCategory { get; init; } = string.Empty;
    public bool IsMemberBooking { get; init; }
    public int? PodupuMemberId { get; init; }
    public string? GuestName { get; init; }
    public string? GuestMobile { get; init; }
    public string? GuestAddress { get; init; }
}

public sealed class UpdateHallBookingRequest
{
    public DateOnly EventDate { get; init; }
    public string SessionSlot { get; init; } = string.Empty;
    public string EventTypeCode { get; init; } = string.Empty;
    public string EventCategory { get; init; } = string.Empty;
    public bool IsMemberBooking { get; init; }
    public int? PodupuMemberId { get; init; }
    public string? GuestName { get; init; }
    public string? GuestMobile { get; init; }
    public string? GuestAddress { get; init; }
}

public sealed class BookingPricingPreviewRequest
{
    public int FunctionHallId { get; init; }
    public DateOnly EventDate { get; init; }
    public string SessionSlot { get; init; } = string.Empty;
    public string EventTypeCode { get; init; } = string.Empty;
    public bool IsMemberBooking { get; init; }
    public int? PodupuMemberId { get; init; }
    public int? ExcludeHallBookingId { get; init; }
}

public sealed class BookingPricingPreviewResponse
{
    public string SessionSlot { get; init; } = string.Empty;
    public decimal BillableFraction { get; init; }
    public decimal PackageDailyTotal { get; init; }
    public decimal StandardAmount { get; init; }
    public decimal ChargedAmount { get; init; }
    public bool ConcessionApplied { get; init; }
    public string ConcessionReasonCode { get; init; } = string.Empty;
    public string? MembershipType { get; init; }
    public string? MemberName { get; init; }
    public int? AccountNumber { get; init; }
    public DateOnly PricingDate { get; init; }
}

public sealed class HallDayAvailabilityDto
{
    public DateOnly EventDate { get; init; }
    public int FunctionHallId { get; init; }
    public bool MorningAvailable { get; init; }
    public bool EveningAvailable { get; init; }
    public bool FullDayAvailable { get; init; }
    public IReadOnlyList<string> BookedSessionSlots { get; init; } = [];
}