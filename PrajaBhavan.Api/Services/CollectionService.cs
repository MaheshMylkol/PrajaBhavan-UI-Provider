using PrajaBhavan.Api.DTOs.Accounting;
using PrajaBhavan.Api.DTOs.Bookings;
using PrajaBhavan.Api.DTOs.Collections;
using PrajaBhavan.Api.Repositories;
using PrajaBhavan.Api.Services.Accounting;

namespace PrajaBhavan.Api.Services;

public interface ICollectionService
{
    Task<IReadOnlyList<ShutterCollectionSearchRow>> SearchShuttersAsync(
        string? query,
        CancellationToken cancellationToken);

    Task<ShutterCollectionContextDto> GetShutterContextAsync(
        int shutterId,
        DateOnly collectionDate,
        CancellationToken cancellationToken);

    Task<CollectionPostResponse> PostShutterRentAsync(
        PostShutterRentCollectionRequest request,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<PrajaBhavanCollectionSearchRow>> SearchHallBookingsAsync(
        string? query,
        CancellationToken cancellationToken);

    Task<PrajaBhavanCollectionContextDto> GetHallBookingContextAsync(
        int hallBookingId,
        CancellationToken cancellationToken);

    Task<CollectionPostResponse> PostPrajaBhavanAsync(
        PostPrajaBhavanCollectionRequest request,
        CancellationToken cancellationToken);
}

public sealed class CollectionService : ICollectionService
{
    private readonly ICollectionRepository _collections;
    private readonly IShutterRepository _shutters;
    private readonly IShutterBillingRepository _billing;
    private readonly IHallRepository _halls;
    private readonly ICashBankService _cashBank;
    private readonly IHallBookingService _hallBookings;
    private readonly IEventTypeConfigurationRepository _eventTypes;
    private readonly IPackageTypePricingRepository _packagePricing;

    public CollectionService(
        ICollectionRepository collections,
        IShutterRepository shutters,
        IShutterBillingRepository billing,
        IHallRepository halls,
        ICashBankService cashBank,
        IHallBookingService hallBookings,
        IEventTypeConfigurationRepository eventTypes,
        IPackageTypePricingRepository packagePricing)
    {
        _collections = collections;
        _shutters = shutters;
        _billing = billing;
        _halls = halls;
        _cashBank = cashBank;
        _hallBookings = hallBookings;
        _eventTypes = eventTypes;
        _packagePricing = packagePricing;
    }

    public Task<IReadOnlyList<ShutterCollectionSearchRow>> SearchShuttersAsync(
        string? query,
        CancellationToken cancellationToken) =>
        _collections.SearchShuttersAsync(query, cancellationToken);

    public async Task<ShutterCollectionContextDto> GetShutterContextAsync(
        int shutterId,
        DateOnly collectionDate,
        CancellationToken cancellationToken)
    {
        var shutter = await _shutters.GetByIdAsync(shutterId, cancellationToken)
            ?? throw new InvalidOperationException("Shutter was not found.");
        if (!shutter.IsOccupied || shutter.ShutterTenancyId is null)
        {
            throw new InvalidOperationException("Shutter has no active tenant.");
        }

        var settings = await _billing.GetSettingsAsync(shutter.ShutterFloorId, cancellationToken);
        var rent = shutter.RentPerMonth;
        var maintenance = shutter.MaintenancePerMonth;
        var overdueDays = ShutterRentLateFineCalculator.GetOverdueDays(collectionDate, settings.RentDueDay);
        var suggestedLateFine = ShutterRentLateFineCalculator.CalculateSuggestedLateFine(
            collectionDate,
            rent,
            maintenance,
            settings);

        return new ShutterCollectionContextDto
        {
            ShutterId = shutter.ShutterId,
            ShutterNo = shutter.ShutterNo,
            FloorName = shutter.FloorName,
            ShutterTenancyId = shutter.ShutterTenancyId.Value,
            TenantName = shutter.TenantName ?? string.Empty,
            Mobile = shutter.Mobile ?? string.Empty,
            Village = shutter.Village ?? string.Empty,
            City = shutter.City ?? string.Empty,
            Pincode = shutter.Pincode ?? string.Empty,
            State = shutter.State ?? string.Empty,
            RentPerMonth = rent,
            MaintenancePerMonth = maintenance,
            AdvanceAmount = shutter.AdvanceAmount ?? 0,
            AllocatedDate = shutter.AllocatedDate ?? collectionDate,
            RentDueDay = settings.RentDueDay,
            MaintenanceDueDay = settings.MaintenanceDueDay,
            OverdueDays = overdueDays,
            SuggestedLateFine = suggestedLateFine,
        };
    }

    public async Task<CollectionPostResponse> PostShutterRentAsync(
        PostShutterRentCollectionRequest request,
        CancellationToken cancellationToken)
    {
        ValidateInstrument(request.Instrument, request.BankAccountId);
        if (request.ContraLedgerAccountId < 1)
        {
            throw new InvalidOperationException("Income ledger is required.");
        }

        var expectedTotal = request.RentAmount + request.MaintenanceAmount + request.LateFineAmount + request.AdvanceAmount;
        if (Math.Round(expectedTotal, 2) != Math.Round(request.TotalAmount, 2))
        {
            throw new InvalidOperationException("Total amount does not match line items.");
        }

        if (request.TotalAmount <= 0)
        {
            throw new InvalidOperationException("Collection amount must be greater than zero.");
        }

        var context = await GetShutterContextAsync(request.ShutterId, request.CollectionDate, cancellationToken);
        var description =
            $"Shutter {context.ShutterNo} rent collection — {context.TenantName}";

        var receipt = await _cashBank.ReceiptAsync(
            new CashBankReceiptPaymentRequest
            {
                TransactionDate = request.CollectionDate.ToDateTime(TimeOnly.MinValue),
                Instrument = request.Instrument,
                BankAccountId = request.BankAccountId,
                ContraLedgerAccountId = request.ContraLedgerAccountId,
                Amount = request.TotalAmount,
                SourceType = "Income",
                PaymentMode = request.PaymentMode,
                ChequeOrInstrumentNo = request.ChequeOrInstrumentNo,
                Description = description,
            },
            null);

        var collectionId = await _collections.InsertShutterCollectionAsync(
            context.ShutterId,
            context.ShutterTenancyId,
            request.CollectionDate,
            request.RentAmount,
            request.MaintenanceAmount,
            request.LateFineAmount,
            request.AdvanceAmount,
            request.TotalAmount,
            request.Instrument,
            request.BankAccountId,
            request.PaymentMode,
            request.ContraLedgerAccountId,
            receipt.CashBankTransactionId,
            request.Notes,
            request.AdvanceAmount,
            cancellationToken);

        return new CollectionPostResponse
        {
            CollectionId = collectionId,
            CashBankTransactionId = receipt.CashBankTransactionId,
            ReferenceNumber = receipt.ReferenceNumber,
            Message = receipt.Message,
        };
    }

    public Task<IReadOnlyList<PrajaBhavanCollectionSearchRow>> SearchHallBookingsAsync(
        string? query,
        CancellationToken cancellationToken) =>
        _collections.SearchHallBookingsAsync(query, cancellationToken);

    public async Task<PrajaBhavanCollectionContextDto> GetHallBookingContextAsync(
        int hallBookingId,
        CancellationToken cancellationToken)
    {
        var bookings = await _halls.GetBookingsAsync(cancellationToken);
        var booking = bookings.FirstOrDefault(b => b.HallBookingId == hallBookingId)
            ?? throw new InvalidOperationException("Booking was not found.");

        var customerName = !string.IsNullOrWhiteSpace(booking.MemberName)
            ? booking.MemberName!
            : booking.GuestName ?? "Guest";
        var mobile = booking.GuestMobile;

        var advancePaid = await _collections.GetTotalCollectedForHallBookingAsync(
            hallBookingId,
            cancellationToken);
        var totalCharges = booking.ChargedAmount;
        var (hallCharge, maintenanceCharge) = await ResolveHallBookingChargeBreakdownAsync(
            booking,
            cancellationToken);
        var remaining = Math.Round(Math.Max(0, totalCharges - advancePaid), 2);

        return new PrajaBhavanCollectionContextDto
        {
            HallBookingId = booking.HallBookingId,
            HallName = booking.HallName,
            EventDate = booking.EventDate,
            SessionSlot = booking.SessionSlot,
            BookingStatus = booking.BookingStatus,
            CustomerName = customerName,
            CustomerMobile = mobile,
            ChargedAmount = booking.ChargedAmount,
            HallCharge = hallCharge,
            MaintenanceCharge = maintenanceCharge,
            TotalCharges = totalCharges,
            AdvancePaid = advancePaid,
            RemainingAmount = remaining,
        };
    }

    private async Task<(decimal HallCharge, decimal MaintenanceCharge)> ResolveHallBookingChargeBreakdownAsync(
        HallBookingDto booking,
        CancellationToken cancellationToken)
    {
        var eventTypes = await _eventTypes.GetAllAsync(cancellationToken);
        string? matchedEventTypeCode = null;
        BookingPricingPreviewResponse? matchedPreview = null;

        foreach (var eventType in eventTypes.Where(e => e.IsActive))
        {
            try
            {
                var preview = await _hallBookings.PreviewPricingAsync(
                    new BookingPricingPreviewRequest
                    {
                        FunctionHallId = booking.FunctionHallId,
                        EventDate = booking.EventDate,
                        SessionSlot = booking.SessionSlot,
                        EventTypeCode = eventType.EventTypeCode,
                        IsMemberBooking = booking.IsMemberBooking,
                        PodupuMemberId = booking.PodupuMemberId,
                        ExcludeHallBookingId = booking.HallBookingId,
                    },
                    cancellationToken);

                if (Math.Abs(preview.ChargedAmount - booking.ChargedAmount) < 0.02m)
                {
                    matchedEventTypeCode = eventType.EventTypeCode;
                    matchedPreview = preview;
                    break;
                }

                matchedEventTypeCode ??= eventType.EventTypeCode;
                matchedPreview ??= preview;
            }
            catch (InvalidOperationException)
            {
                /* try next event type */
            }
        }

        if (matchedEventTypeCode is null || matchedPreview is null)
        {
            return (booking.ChargedAmount, 0);
        }

        var package = await _packagePricing.ResolveAsync(
            booking.IsMemberBooking,
            matchedEventTypeCode,
            cancellationToken);
        if (package is null)
        {
            return (booking.ChargedAmount, 0);
        }

        var packageTotal = package.HallCharge + package.LabourCharge;
        if (packageTotal <= 0)
        {
            return (booking.ChargedAmount, 0);
        }

        if (Math.Abs(booking.ChargedAmount - packageTotal) < 0.02m)
        {
            return (package.HallCharge, package.LabourCharge);
        }

        var ratio = booking.ChargedAmount / packageTotal;
        return (
            Math.Round(package.HallCharge * ratio, 2),
            Math.Round(package.LabourCharge * ratio, 2));
    }

    public async Task<CollectionPostResponse> PostPrajaBhavanAsync(
        PostPrajaBhavanCollectionRequest request,
        CancellationToken cancellationToken)
    {
        ValidateInstrument(request.Instrument, request.BankAccountId);
        if (request.ContraLedgerAccountId < 1)
        {
            throw new InvalidOperationException("Income ledger is required.");
        }

        if (request.Amount <= 0)
        {
            throw new InvalidOperationException("Collection amount must be greater than zero.");
        }

        var context = await GetHallBookingContextAsync(request.HallBookingId, cancellationToken);
        var description =
            $"Hall booking #{context.HallBookingId} — {context.CustomerName}";

        var receipt = await _cashBank.ReceiptAsync(
            new CashBankReceiptPaymentRequest
            {
                TransactionDate = request.CollectionDate.ToDateTime(TimeOnly.MinValue),
                Instrument = request.Instrument,
                BankAccountId = request.BankAccountId,
                ContraLedgerAccountId = request.ContraLedgerAccountId,
                Amount = request.Amount,
                SourceType = "Income",
                PaymentMode = request.PaymentMode,
                ChequeOrInstrumentNo = request.ChequeOrInstrumentNo,
                Description = description,
            },
            null);

        var collectionId = await _collections.InsertPrajaBhavanCollectionAsync(
            context.HallBookingId,
            request.CollectionDate,
            request.Amount,
            request.Instrument,
            request.BankAccountId,
            request.PaymentMode,
            request.ContraLedgerAccountId,
            receipt.CashBankTransactionId,
            request.Notes,
            cancellationToken);

        return new CollectionPostResponse
        {
            CollectionId = collectionId,
            CashBankTransactionId = receipt.CashBankTransactionId,
            ReferenceNumber = receipt.ReferenceNumber,
            Message = receipt.Message,
        };
    }

    private static void ValidateInstrument(string instrument, int? bankAccountId)
    {
        var normalized = instrument.Trim();
        if (!normalized.Equals("Cash", StringComparison.OrdinalIgnoreCase)
            && !normalized.Equals("Bank", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Instrument must be Cash or Bank.");
        }

        if (normalized.Equals("Bank", StringComparison.OrdinalIgnoreCase) && bankAccountId is null or < 1)
        {
            throw new InvalidOperationException("Bank account is required for bank collections.");
        }
    }
}