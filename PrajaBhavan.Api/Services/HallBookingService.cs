namespace PrajaBhavan.Api.Services;

using PrajaBhavan.Api.Constants;
using PrajaBhavan.Api.DTOs.Bookings;
using PrajaBhavan.Api.Integration.Podupu;
using PrajaBhavan.Api.Repositories;

public interface IHallBookingService
{
    Task<BookingPricingPreviewResponse> PreviewPricingAsync(
        BookingPricingPreviewRequest request,
        CancellationToken cancellationToken);

    Task<HallBookingDto> CreateBookingAsync(
        CreateHallBookingRequest request,
        CancellationToken cancellationToken);

    Task<HallDayAvailabilityDto> GetDayAvailabilityAsync(
        int functionHallId,
        DateOnly eventDate,
        int? excludeHallBookingId,
        CancellationToken cancellationToken);

    Task<HallBookingDto> UpdateBookingAsync(
        int hallBookingId,
        UpdateHallBookingRequest request,
        CancellationToken cancellationToken);

    Task DeleteBookingAsync(int hallBookingId, CancellationToken cancellationToken);
}

public sealed class HallBookingService : IHallBookingService
{
    private readonly IHallRepository _hallRepository;
    private readonly IPackageTypePricingRepository _packageTypePricingRepository;
    private readonly IPodupuMemberClient _podupuMemberClient;

    public HallBookingService(
        IHallRepository hallRepository,
        IPackageTypePricingRepository packageTypePricingRepository,
        IPodupuMemberClient podupuMemberClient)
    {
        _hallRepository = hallRepository;
        _packageTypePricingRepository = packageTypePricingRepository;
        _podupuMemberClient = podupuMemberClient;
    }

    public Task<BookingPricingPreviewResponse> PreviewPricingAsync(
        BookingPricingPreviewRequest request,
        CancellationToken cancellationToken) =>
        BuildPricingAsync(request, validateAvailability: true, cancellationToken);

    public async Task<HallBookingDto> CreateBookingAsync(
        CreateHallBookingRequest request,
        CancellationToken cancellationToken)
    {
        ValidateRequest(request);

        var pricing = await BuildPricingAsync(
            new BookingPricingPreviewRequest
            {
                FunctionHallId = request.FunctionHallId,
                EventDate = request.EventDate,
                SessionSlot = request.SessionSlot,
                EventTypeCode = request.EventTypeCode,
                IsMemberBooking = request.IsMemberBooking,
                PodupuMemberId = request.PodupuMemberId,
            },
            validateAvailability: true,
            cancellationToken);

        PodupuMemberSnapshot? member = null;
        if (request.IsMemberBooking && request.PodupuMemberId is int memberId)
        {
            member = await _podupuMemberClient.GetMemberAsync(memberId, cancellationToken)
                ?? throw new InvalidOperationException("Selected member was not found.");
        }

        if (!HallSessionSlots.TryNormalize(request.SessionSlot, out var sessionSlot))
        {
            throw new InvalidOperationException("Invalid session slot.");
        }

        var (startUtc, endUtc) = HallSessionScheduling.ToEventRangeUtc(request.EventDate, sessionSlot);

        var bookingId = await _hallRepository.CreateBookingAsync(
            new CreateBookingRecord(
                request.FunctionHallId,
                request.EventDate,
                sessionSlot,
                startUtc,
                endUtc,
                request.IsMemberBooking,
                request.IsMemberBooking ? null : request.GuestName?.Trim(),
                request.IsMemberBooking ? null : request.GuestMobile?.Trim(),
                request.IsMemberBooking ? null : request.GuestAddress?.Trim(),
                member?.MemberId,
                member?.AccountNumber,
                member?.FullName,
                member?.MembershipType,
                member?.MemberStatus,
                member?.MembershipStatus,
                pricing.ConcessionApplied,
                pricing.ConcessionReasonCode,
                pricing.StandardAmount,
                pricing.ChargedAmount,
                pricing.PricingDate,
                request.EventCategory.Trim()),
            cancellationToken);

        var booking = await _hallRepository.GetBookingByIdAsync(bookingId, cancellationToken)
            ?? throw new InvalidOperationException("Booking was not found after save.");
        return booking;
    }

    public async Task<HallBookingDto> UpdateBookingAsync(
        int hallBookingId,
        UpdateHallBookingRequest request,
        CancellationToken cancellationToken)
    {
        var existing = await _hallRepository.GetBookingByIdAsync(hallBookingId, cancellationToken)
            ?? throw new InvalidOperationException("Booking was not found.");

        ValidateRequest(
            new CreateHallBookingRequest
            {
                FunctionHallId = existing.FunctionHallId,
                EventDate = request.EventDate,
                SessionSlot = request.SessionSlot,
                EventTypeCode = request.EventTypeCode,
                EventCategory = request.EventCategory,
                IsMemberBooking = request.IsMemberBooking,
                PodupuMemberId = request.PodupuMemberId,
                GuestName = request.GuestName,
                GuestMobile = request.GuestMobile,
                GuestAddress = request.GuestAddress,
            });

        var pricing = await BuildPricingAsync(
            new BookingPricingPreviewRequest
            {
                FunctionHallId = existing.FunctionHallId,
                EventDate = request.EventDate,
                SessionSlot = request.SessionSlot,
                EventTypeCode = request.EventTypeCode,
                IsMemberBooking = request.IsMemberBooking,
                PodupuMemberId = request.PodupuMemberId,
                ExcludeHallBookingId = hallBookingId,
            },
            validateAvailability: true,
            cancellationToken);

        PodupuMemberSnapshot? member = null;
        if (request.IsMemberBooking && request.PodupuMemberId is int memberId)
        {
            member = await _podupuMemberClient.GetMemberAsync(memberId, cancellationToken)
                ?? throw new InvalidOperationException("Selected member was not found.");
        }

        if (!HallSessionSlots.TryNormalize(request.SessionSlot, out var sessionSlot))
        {
            throw new InvalidOperationException("Invalid session slot.");
        }

        var (startUtc, endUtc) = HallSessionScheduling.ToEventRangeUtc(request.EventDate, sessionSlot);

        await _hallRepository.UpdateBookingAsync(
            hallBookingId,
            new CreateBookingRecord(
                existing.FunctionHallId,
                request.EventDate,
                sessionSlot,
                startUtc,
                endUtc,
                request.IsMemberBooking,
                request.IsMemberBooking ? null : request.GuestName?.Trim(),
                request.IsMemberBooking ? null : request.GuestMobile?.Trim(),
                request.IsMemberBooking ? null : request.GuestAddress?.Trim(),
                member?.MemberId,
                member?.AccountNumber,
                member?.FullName,
                member?.MembershipType,
                member?.MemberStatus,
                member?.MembershipStatus,
                pricing.ConcessionApplied,
                pricing.ConcessionReasonCode,
                pricing.StandardAmount,
                pricing.ChargedAmount,
                pricing.PricingDate,
                request.EventCategory.Trim()),
            cancellationToken);

        return await _hallRepository.GetBookingByIdAsync(hallBookingId, cancellationToken)
            ?? throw new InvalidOperationException("Booking was not found after save.");
    }

    public async Task DeleteBookingAsync(int hallBookingId, CancellationToken cancellationToken)
    {
        var existing = await _hallRepository.GetBookingByIdAsync(hallBookingId, cancellationToken)
            ?? throw new InvalidOperationException("Booking was not found.");

        await _hallRepository.DeleteBookingAsync(existing.HallBookingId, cancellationToken);
    }

    public async Task<HallDayAvailabilityDto> GetDayAvailabilityAsync(
        int functionHallId,
        DateOnly eventDate,
        int? excludeHallBookingId,
        CancellationToken cancellationToken)
    {
        var existing = await _hallRepository.GetSessionSlotsForHallOnDateAsync(
            functionHallId,
            eventDate,
            excludeHallBookingId,
            cancellationToken);

        return new HallDayAvailabilityDto
        {
            FunctionHallId = functionHallId,
            EventDate = eventDate,
            BookedSessionSlots = existing,
            MorningAvailable = HallSessionScheduling.CanBook(HallSessionSlots.Morning, existing),
            EveningAvailable = HallSessionScheduling.CanBook(HallSessionSlots.Evening, existing),
            FullDayAvailable = HallSessionScheduling.CanBook(HallSessionSlots.FullDay, existing),
        };
    }

    private async Task<BookingPricingPreviewResponse> BuildPricingAsync(
        BookingPricingPreviewRequest request,
        bool validateAvailability,
        CancellationToken cancellationToken)
    {
        ValidateRequest(request);

        if (!HallSessionSlots.TryNormalize(request.SessionSlot, out var sessionSlot))
        {
            throw new InvalidOperationException(
                "Session slot must be Morning, Evening, or FullDay.");
        }

        if (validateAvailability)
        {
            var existing = await _hallRepository.GetSessionSlotsForHallOnDateAsync(
                request.FunctionHallId,
                request.EventDate,
                request.ExcludeHallBookingId,
                cancellationToken);

            if (!HallSessionScheduling.CanBook(sessionSlot, existing))
            {
                throw new InvalidOperationException(
                    HallSessionScheduling.DescribeConflict(sessionSlot));
            }
        }

        var pricingDate = DateOnly.FromDateTime(DateTime.UtcNow);
        var billableFraction = HallSessionScheduling.BillableFraction(sessionSlot);
        var eventTypeCode = request.EventTypeCode.Trim();

        if (string.IsNullOrWhiteSpace(eventTypeCode))
        {
            throw new InvalidOperationException("Event type is required.");
        }

        var packagePricing = await _packageTypePricingRepository.ResolveAsync(
            request.IsMemberBooking,
            eventTypeCode,
            cancellationToken)
            ?? throw new InvalidOperationException(
                "No package pricing is configured for this event type and booking type.");

        PodupuMemberSnapshot? member = null;
        if (request.IsMemberBooking)
        {
            if (request.PodupuMemberId is not int memberId)
            {
                throw new InvalidOperationException("PodupuMemberId is required for member bookings.");
            }

            member = await _podupuMemberClient.GetMemberAsync(memberId, cancellationToken)
                ?? throw new InvalidOperationException("Selected member was not found.");
        }

        var packageDailyTotal = packagePricing.HallCharge + packagePricing.LabourCharge;
        var chargedAmount = packageDailyTotal;

        return new BookingPricingPreviewResponse
        {
            SessionSlot = sessionSlot,
            BillableFraction = billableFraction,
            PackageDailyTotal = packageDailyTotal,
            StandardAmount = chargedAmount,
            ChargedAmount = chargedAmount,
            ConcessionApplied = false,
            ConcessionReasonCode = string.Empty,
            MembershipType = member?.MembershipType,
            MemberName = member?.FullName,
            AccountNumber = member?.AccountNumber,
            PricingDate = pricingDate,
        };
    }

    private static void ValidateRequest(CreateHallBookingRequest request)
    {
        if (!HallSessionSlots.TryNormalize(request.SessionSlot, out _))
        {
            throw new InvalidOperationException(
                "Session slot must be Morning, Evening, or FullDay.");
        }

        if (string.IsNullOrWhiteSpace(request.EventTypeCode))
        {
            throw new InvalidOperationException("Event type is required.");
        }

        if (!HallEventCategories.IsValid(request.EventCategory))
        {
            throw new InvalidOperationException("Event is required.");
        }

        if (!request.IsMemberBooking)
        {
            if (string.IsNullOrWhiteSpace(request.GuestName))
            {
                throw new InvalidOperationException("Guest name is required for non-member bookings.");
            }

            if (string.IsNullOrWhiteSpace(request.GuestMobile))
            {
                throw new InvalidOperationException("Guest mobile is required for non-member bookings.");
            }

            if (string.IsNullOrWhiteSpace(request.GuestAddress))
            {
                throw new InvalidOperationException("Guest address is required for non-member bookings.");
            }

            return;
        }

        if (request.PodupuMemberId is null or <= 0)
        {
            throw new InvalidOperationException("A member must be selected for member bookings.");
        }
    }

    private static void ValidateRequest(BookingPricingPreviewRequest request)
    {
        if (!HallSessionSlots.TryNormalize(request.SessionSlot, out _))
        {
            throw new InvalidOperationException(
                "Session slot must be Morning, Evening, or FullDay.");
        }

        if (string.IsNullOrWhiteSpace(request.EventTypeCode))
        {
            throw new InvalidOperationException("Event type is required.");
        }
    }
}