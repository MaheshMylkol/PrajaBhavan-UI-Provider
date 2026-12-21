namespace PrajaBhavan.Api.DTOs.Collections;

public sealed class ShutterCollectionSearchRow
{
    public int ShutterId { get; init; }
    public string ShutterNo { get; init; } = string.Empty;
    public string FloorName { get; init; } = string.Empty;
    public int ShutterTenancyId { get; init; }
    public string TenantName { get; init; } = string.Empty;
    public string Mobile { get; init; } = string.Empty;
    public string Village { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string Pincode { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
}

public sealed class ShutterCollectionContextDto
{
    public int ShutterId { get; init; }
    public string ShutterNo { get; init; } = string.Empty;
    public string FloorName { get; init; } = string.Empty;
    public int ShutterTenancyId { get; init; }
    public string TenantName { get; init; } = string.Empty;
    public string Mobile { get; init; } = string.Empty;
    public string Village { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string Pincode { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public decimal RentPerMonth { get; init; }
    public decimal MaintenancePerMonth { get; init; }
    public decimal AdvanceAmount { get; init; }
    public DateOnly AllocatedDate { get; init; }
    public int RentDueDay { get; init; }
    public int MaintenanceDueDay { get; init; }
    public int OverdueDays { get; init; }
    public decimal SuggestedLateFine { get; init; }
}

public sealed class PostShutterRentCollectionRequest
{
    public int ShutterId { get; init; }
    public DateOnly CollectionDate { get; init; }
    public decimal RentAmount { get; init; }
    public decimal MaintenanceAmount { get; init; }
    public decimal LateFineAmount { get; init; }
    public decimal AdvanceAmount { get; init; }
    public decimal TotalAmount { get; init; }
    public string Instrument { get; init; } = "Cash";
    public int? BankAccountId { get; init; }
    public string? PaymentMode { get; init; }
    public string? ChequeOrInstrumentNo { get; init; }
    public int ContraLedgerAccountId { get; init; }
    public string? Notes { get; init; }
}

public sealed class CollectionPostResponse
{
    public long CollectionId { get; init; }
    public long CashBankTransactionId { get; init; }
    public string ReferenceNumber { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
}

public sealed class PrajaBhavanCollectionSearchRow
{
    public int HallBookingId { get; init; }
    public string HallName { get; init; } = string.Empty;
    public DateOnly EventDate { get; init; }
    public string SessionSlot { get; init; } = string.Empty;
    public string BookingStatus { get; init; } = string.Empty;
    public string? GuestName { get; init; }
    public string? GuestMobile { get; init; }
    public string? MemberName { get; init; }
    public decimal ChargedAmount { get; init; }
}

public sealed class PrajaBhavanCollectionContextDto
{
    public int HallBookingId { get; init; }
    public string HallName { get; init; } = string.Empty;
    public DateOnly EventDate { get; init; }
    public string SessionSlot { get; init; } = string.Empty;
    public string BookingStatus { get; init; } = string.Empty;
    public string CustomerName { get; init; } = string.Empty;
    public string? CustomerMobile { get; init; }
    public decimal ChargedAmount { get; init; }
    public decimal HallCharge { get; init; }
    public decimal MaintenanceCharge { get; init; }
    public decimal TotalCharges { get; init; }
    public decimal AdvancePaid { get; init; }
    public decimal RemainingAmount { get; init; }
}

public sealed class PostPrajaBhavanCollectionRequest
{
    public int HallBookingId { get; init; }
    public DateOnly CollectionDate { get; init; }
    public decimal Amount { get; init; }
    public string Instrument { get; init; } = "Cash";
    public int? BankAccountId { get; init; }
    public string? PaymentMode { get; init; }
    public string? ChequeOrInstrumentNo { get; init; }
    public int ContraLedgerAccountId { get; init; }
    public string? Notes { get; init; }
}