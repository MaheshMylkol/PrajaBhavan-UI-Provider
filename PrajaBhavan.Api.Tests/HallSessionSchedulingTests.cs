using PrajaBhavan.Api.Constants;
using PrajaBhavan.Api.Services;

namespace PrajaBhavan.Api.Tests;

public sealed class HallSessionSchedulingTests
{
    [Fact]
    public void Can_book_morning_when_day_is_empty()
    {
        Assert.True(HallSessionScheduling.CanBook(HallSessionSlots.Morning, []));
    }

    [Fact]
    public void Can_book_evening_after_morning()
    {
        Assert.True(HallSessionScheduling.CanBook(HallSessionSlots.Evening, [HallSessionSlots.Morning]));
    }

    [Fact]
    public void Cannot_book_morning_twice()
    {
        Assert.False(HallSessionScheduling.CanBook(HallSessionSlots.Morning, [HallSessionSlots.Morning]));
    }

    [Fact]
    public void Full_day_blocks_other_slots()
    {
        Assert.False(HallSessionScheduling.CanBook(HallSessionSlots.Morning, [HallSessionSlots.FullDay]));
        Assert.False(HallSessionScheduling.CanBook(HallSessionSlots.FullDay, [HallSessionSlots.Morning]));
    }

    [Fact]
    public void Two_half_days_fully_book_the_day()
    {
        var slots = new[] { HallSessionSlots.Morning, HallSessionSlots.Evening };
        Assert.True(HallSessionScheduling.IsDayFullyBooked(slots));
        Assert.False(HallSessionScheduling.CanBook(HallSessionSlots.FullDay, slots));
    }

    [Fact]
    public void Half_day_uses_half_billable_fraction()
    {
        Assert.Equal(0.5m, HallSessionScheduling.BillableFraction(HallSessionSlots.Morning));
        Assert.Equal(1m, HallSessionScheduling.BillableFraction(HallSessionSlots.FullDay));
    }
}