using Microsoft.Data.SqlClient;
using PrajaBhavan.Api.Database;
using PrajaBhavan.Api.DTOs.Collections;

namespace PrajaBhavan.Api.Repositories;

public interface ICollectionRepository
{
    Task<IReadOnlyList<ShutterCollectionSearchRow>> SearchShuttersAsync(
        string? query,
        CancellationToken cancellationToken);

    Task<long> InsertShutterCollectionAsync(
        int shutterId,
        int shutterTenancyId,
        DateOnly collectionDate,
        decimal rentAmount,
        decimal maintenanceAmount,
        decimal lateFineAmount,
        decimal advanceAmount,
        decimal totalAmount,
        string instrument,
        int? bankAccountId,
        string? paymentMode,
        int contraLedgerAccountId,
        long cashBankTransactionId,
        string? notes,
        decimal advanceToAdd,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<PrajaBhavanCollectionSearchRow>> SearchHallBookingsAsync(
        string? query,
        CancellationToken cancellationToken);

    Task<long> InsertPrajaBhavanCollectionAsync(
        int hallBookingId,
        DateOnly collectionDate,
        decimal amount,
        string instrument,
        int? bankAccountId,
        string? paymentMode,
        int contraLedgerAccountId,
        long cashBankTransactionId,
        string? notes,
        CancellationToken cancellationToken);

    Task<decimal> GetTotalCollectedForHallBookingAsync(
        int hallBookingId,
        CancellationToken cancellationToken);
}

public sealed class CollectionRepository : ICollectionRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public CollectionRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<ShutterCollectionSearchRow>> SearchShuttersAsync(
        string? query,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_ShutterCollection_Search", connection);
        command.Parameters.AddWithValue("@Query", (object?)query ?? DBNull.Value);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var list = new List<ShutterCollectionSearchRow>();
        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(new ShutterCollectionSearchRow
            {
                ShutterId = reader.GetInt32(0),
                ShutterNo = reader.GetString(1),
                FloorName = reader.GetString(2),
                ShutterTenancyId = reader.GetInt32(3),
                TenantName = reader.GetString(4),
                Mobile = reader.GetString(5),
                Village = reader.GetString(6),
                City = reader.GetString(7),
                Pincode = reader.GetString(8),
                State = reader.GetString(9),
            });
        }

        return list;
    }

    public async Task<long> InsertShutterCollectionAsync(
        int shutterId,
        int shutterTenancyId,
        DateOnly collectionDate,
        decimal rentAmount,
        decimal maintenanceAmount,
        decimal lateFineAmount,
        decimal advanceAmount,
        decimal totalAmount,
        string instrument,
        int? bankAccountId,
        string? paymentMode,
        int contraLedgerAccountId,
        long cashBankTransactionId,
        string? notes,
        decimal advanceToAdd,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_ShutterCollection_Insert", connection);
        command.Parameters.AddWithValue("@ShutterId", shutterId);
        command.Parameters.AddWithValue("@ShutterTenancyId", shutterTenancyId);
        command.Parameters.AddWithValue("@CollectionDate", collectionDate.ToDateTime(TimeOnly.MinValue));
        command.Parameters.AddWithValue("@RentAmount", rentAmount);
        command.Parameters.AddWithValue("@MaintenanceAmount", maintenanceAmount);
        command.Parameters.AddWithValue("@LateFineAmount", lateFineAmount);
        command.Parameters.AddWithValue("@AdvanceAmount", advanceAmount);
        command.Parameters.AddWithValue("@TotalAmount", totalAmount);
        command.Parameters.AddWithValue("@Instrument", instrument);
        command.Parameters.AddWithValue("@BankAccountId", (object?)bankAccountId ?? DBNull.Value);
        command.Parameters.AddWithValue("@PaymentMode", (object?)paymentMode ?? DBNull.Value);
        command.Parameters.AddWithValue("@ContraLedgerAccountId", contraLedgerAccountId);
        command.Parameters.AddWithValue("@CashBankTransactionId", cashBankTransactionId);
        command.Parameters.AddWithValue("@Notes", (object?)notes ?? DBNull.Value);
        command.Parameters.AddWithValue("@AdvanceToAdd", advanceToAdd);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt64(result);
    }

    public async Task<IReadOnlyList<PrajaBhavanCollectionSearchRow>> SearchHallBookingsAsync(
        string? query,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_PrajaBhavanCollection_Search", connection);
        command.Parameters.AddWithValue("@Query", (object?)query ?? DBNull.Value);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var list = new List<PrajaBhavanCollectionSearchRow>();
        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(new PrajaBhavanCollectionSearchRow
            {
                HallBookingId = reader.GetInt32(0),
                HallName = reader.GetString(1),
                EventDate = DateOnly.FromDateTime(reader.GetDateTime(2)),
                SessionSlot = reader.GetString(3),
                BookingStatus = reader.GetString(4),
                GuestName = reader.IsDBNull(5) ? null : reader.GetString(5),
                GuestMobile = reader.IsDBNull(6) ? null : reader.GetString(6),
                MemberName = reader.IsDBNull(7) ? null : reader.GetString(7),
                ChargedAmount = reader.GetDecimal(8),
            });
        }

        return list;
    }

    public async Task<long> InsertPrajaBhavanCollectionAsync(
        int hallBookingId,
        DateOnly collectionDate,
        decimal amount,
        string instrument,
        int? bankAccountId,
        string? paymentMode,
        int contraLedgerAccountId,
        long cashBankTransactionId,
        string? notes,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = SqlProcedure.Create("dbo.usp_PrajaBhavanCollection_Insert", connection);
        command.Parameters.AddWithValue("@HallBookingId", hallBookingId);
        command.Parameters.AddWithValue("@CollectionDate", collectionDate.ToDateTime(TimeOnly.MinValue));
        command.Parameters.AddWithValue("@Amount", amount);
        command.Parameters.AddWithValue("@Instrument", instrument);
        command.Parameters.AddWithValue("@BankAccountId", (object?)bankAccountId ?? DBNull.Value);
        command.Parameters.AddWithValue("@PaymentMode", (object?)paymentMode ?? DBNull.Value);
        command.Parameters.AddWithValue("@ContraLedgerAccountId", contraLedgerAccountId);
        command.Parameters.AddWithValue("@CashBankTransactionId", cashBankTransactionId);
        command.Parameters.AddWithValue("@Notes", (object?)notes ?? DBNull.Value);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt64(result);
    }

    public async Task<decimal> GetTotalCollectedForHallBookingAsync(
        int hallBookingId,
        CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT ISNULL(SUM(Amount), 0)
            FROM dbo.PrajaBhavanCollections
            WHERE HallBookingId = @HallBookingId
            """;
        command.Parameters.AddWithValue("@HallBookingId", hallBookingId);
        var result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToDecimal(result);
    }
}