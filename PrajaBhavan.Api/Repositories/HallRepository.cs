namespace PrajaBhavan.Api.Repositories;

using Microsoft.Data.SqlClient;
using PrajaBhavan.Api.Database;
using PrajaBhavan.Api.DTOs.Bookings;
using PrajaBhavan.Api.DTOs.Halls;

public interface IHallRepository
{
    Task<IReadOnlyList<FunctionHallDto>> GetActiveHallsAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<HallBookingDto>> GetBookingsAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<string>> GetSessionSlotsForHallOnDateAsync(
        int functionHallId,
        DateOnly eventDate,
        int? excludeHallBookingId,
        CancellationToken cancellationToken);
    Task<HallBookingDto?> GetBookingByIdAsync(int hallBookingId, CancellationToken cancellationToken);
    Task<int> CreateBookingAsync(CreateBookingRecord record, CancellationToken cancellationToken);
    Task UpdateBookingAsync(int hallBookingId, CreateBookingRecord record, CancellationToken cancellationToken);
    Task DeleteBookingAsync(int hallBookingId, CancellationToken cancellationToken);
}

public sealed record CreateBookingRecord(
    int FunctionHallId,
    DateOnly EventDate,
    string SessionSlot,
    DateTime EventStartUtc,
    DateTime EventEndUtc,
    bool IsMemberBooking,
    string? GuestName,
    string? GuestMobile,
    string? GuestAddress,
    int? PodupuMemberId,
    int? AccountNumber,
    string? MemberName,
    string? MembershipTypeAtBooking,
    string? MemberStatusAtBooking,
    string? MembershipStatusAtBooking,
    bool ConcessionApplied,
    string? ConcessionReasonCode,
    decimal StandardAmount,
    decimal ChargedAmount,
    DateOnly PricingDate,
    string EventCategory);

public sealed class HallRepository : IHallRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public HallRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<FunctionHallDto>> GetActiveHallsAsync(CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_FunctionHalls_GetActive", connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var list = new List<FunctionHallDto>();
        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(new FunctionHallDto
            {
                FunctionHallId = reader.GetInt32(0),
                Name = reader.GetString(1),
                Capacity = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                IsActive = reader.GetBoolean(3),
            });
        }

        return list;
    }

    public async Task<IReadOnlyList<string>> GetSessionSlotsForHallOnDateAsync(
        int functionHallId,
        DateOnly eventDate,
        int? excludeHallBookingId,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create(
            "dbo.usp_HallBookings_GetSessionSlotsForDate",
            connection);
        command.Parameters.AddWithValue("@FunctionHallId", functionHallId);
        command.Parameters.AddWithValue("@EventDate", eventDate);
        command.Parameters.AddWithValue(
            "@ExcludeHallBookingId",
            excludeHallBookingId.HasValue ? excludeHallBookingId.Value : DBNull.Value);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var list = new List<string>();
        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(reader.GetString(0));
        }

        return list;
    }

    public async Task<IReadOnlyList<HallBookingDto>> GetBookingsAsync(CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_HallBookings_GetAll", connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var list = new List<HallBookingDto>();
        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(MapBooking(reader));
        }

        return list;
    }

    public async Task<HallBookingDto?> GetBookingByIdAsync(
        int hallBookingId,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_HallBookings_GetById", connection);
        command.Parameters.AddWithValue("@HallBookingId", hallBookingId);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return MapBooking(reader);
    }

    public async Task<int> CreateBookingAsync(CreateBookingRecord record, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_HallBookings_Create", connection);
        command.Parameters.AddWithValue("@FunctionHallId", record.FunctionHallId);
        command.Parameters.AddWithValue("@EventDate", record.EventDate);
        command.Parameters.AddWithValue("@SessionSlot", record.SessionSlot);
        command.Parameters.AddWithValue("@EventStartUtc", record.EventStartUtc);
        command.Parameters.AddWithValue("@EventEndUtc", record.EventEndUtc);
        command.Parameters.AddWithValue("@IsMemberBooking", record.IsMemberBooking);
        command.Parameters.AddWithValue("@GuestName", (object?)record.GuestName ?? DBNull.Value);
        command.Parameters.AddWithValue("@GuestMobile", (object?)record.GuestMobile ?? DBNull.Value);
        command.Parameters.AddWithValue("@GuestAddress", (object?)record.GuestAddress ?? DBNull.Value);
        command.Parameters.AddWithValue("@PodupuMemberId", (object?)record.PodupuMemberId ?? DBNull.Value);
        command.Parameters.AddWithValue("@AccountNumber", (object?)record.AccountNumber ?? DBNull.Value);
        command.Parameters.AddWithValue("@MemberName", (object?)record.MemberName ?? DBNull.Value);
        command.Parameters.AddWithValue("@MembershipTypeAtBooking", (object?)record.MembershipTypeAtBooking ?? DBNull.Value);
        command.Parameters.AddWithValue("@MemberStatusAtBooking", (object?)record.MemberStatusAtBooking ?? DBNull.Value);
        command.Parameters.AddWithValue("@MembershipStatusAtBooking", (object?)record.MembershipStatusAtBooking ?? DBNull.Value);
        command.Parameters.AddWithValue("@ConcessionApplied", record.ConcessionApplied);
        command.Parameters.AddWithValue("@ConcessionReasonCode", (object?)record.ConcessionReasonCode ?? DBNull.Value);
        command.Parameters.AddWithValue("@StandardAmount", record.StandardAmount);
        command.Parameters.AddWithValue("@ChargedAmount", record.ChargedAmount);
        command.Parameters.AddWithValue("@PricingDate", record.PricingDate);
        command.Parameters.AddWithValue("@EventCategory", record.EventCategory);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(result);
    }

    public async Task UpdateBookingAsync(
        int hallBookingId,
        CreateBookingRecord record,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_HallBookings_Update", connection);
        command.Parameters.AddWithValue("@HallBookingId", hallBookingId);
        command.Parameters.AddWithValue("@EventDate", record.EventDate);
        command.Parameters.AddWithValue("@SessionSlot", record.SessionSlot);
        command.Parameters.AddWithValue("@EventStartUtc", record.EventStartUtc);
        command.Parameters.AddWithValue("@EventEndUtc", record.EventEndUtc);
        command.Parameters.AddWithValue("@IsMemberBooking", record.IsMemberBooking);
        command.Parameters.AddWithValue("@GuestName", (object?)record.GuestName ?? DBNull.Value);
        command.Parameters.AddWithValue("@GuestMobile", (object?)record.GuestMobile ?? DBNull.Value);
        command.Parameters.AddWithValue("@GuestAddress", (object?)record.GuestAddress ?? DBNull.Value);
        command.Parameters.AddWithValue("@PodupuMemberId", (object?)record.PodupuMemberId ?? DBNull.Value);
        command.Parameters.AddWithValue("@AccountNumber", (object?)record.AccountNumber ?? DBNull.Value);
        command.Parameters.AddWithValue("@MemberName", (object?)record.MemberName ?? DBNull.Value);
        command.Parameters.AddWithValue("@MembershipTypeAtBooking", (object?)record.MembershipTypeAtBooking ?? DBNull.Value);
        command.Parameters.AddWithValue("@MemberStatusAtBooking", (object?)record.MemberStatusAtBooking ?? DBNull.Value);
        command.Parameters.AddWithValue("@MembershipStatusAtBooking", (object?)record.MembershipStatusAtBooking ?? DBNull.Value);
        command.Parameters.AddWithValue("@ConcessionApplied", record.ConcessionApplied);
        command.Parameters.AddWithValue("@ConcessionReasonCode", (object?)record.ConcessionReasonCode ?? DBNull.Value);
        command.Parameters.AddWithValue("@StandardAmount", record.StandardAmount);
        command.Parameters.AddWithValue("@ChargedAmount", record.ChargedAmount);
        command.Parameters.AddWithValue("@PricingDate", record.PricingDate);
        command.Parameters.AddWithValue("@EventCategory", record.EventCategory);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task DeleteBookingAsync(int hallBookingId, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_HallBookings_Delete", connection);
        command.Parameters.AddWithValue("@HallBookingId", hallBookingId);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static HallBookingDto MapBooking(SqlDataReader reader) =>
        new()
        {
            HallBookingId = reader.GetInt32(0),
            FunctionHallId = reader.GetInt32(1),
            HallName = reader.GetString(2),
            EventDate = DateOnly.FromDateTime(reader.GetDateTime(3)),
            SessionSlot = reader.GetString(4),
            EventStartUtc = reader.GetDateTime(5),
            EventEndUtc = reader.GetDateTime(6),
            BookingStatus = reader.GetString(7),
            IsMemberBooking = reader.GetBoolean(8),
            GuestName = reader.IsDBNull(9) ? null : reader.GetString(9),
            GuestMobile = reader.IsDBNull(10) ? null : reader.GetString(10),
            GuestAddress = reader.IsDBNull(11) ? null : reader.GetString(11),
            PodupuMemberId = reader.IsDBNull(12) ? null : reader.GetInt32(12),
            AccountNumber = reader.IsDBNull(13) ? null : reader.GetInt32(13),
            MemberName = reader.IsDBNull(14) ? null : reader.GetString(14),
            MembershipTypeAtBooking = reader.IsDBNull(15) ? null : reader.GetString(15),
            ConcessionApplied = reader.GetBoolean(16),
            ConcessionReasonCode = reader.IsDBNull(17) ? null : reader.GetString(17),
            StandardAmount = reader.GetDecimal(18),
            ChargedAmount = reader.GetDecimal(19),
            PricingDate = DateOnly.FromDateTime(reader.GetDateTime(20)),
            EventCategory = reader.GetString(21),
            CreatedUtc = reader.GetDateTime(22),
        };
}