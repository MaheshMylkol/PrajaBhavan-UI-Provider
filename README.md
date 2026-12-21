# Praja Bhavan API

ASP.NET Core Web API for function hall bookings (Phase 1).

## Prerequisites

- .NET 10 SDK
- SQL Server (LocalDB or full instance)

## Database setup

1. Create database `PrajaBhavan` (or update the connection string in `PrajaBhavan.Api/appsettings.json`).
2. Run the migration scripts in order:

   - `PrajaBhavan.Api/Database/Migrations/001_InitialSchema.sql`
   - `PrajaBhavan.Api/Database/Migrations/002_HallSessionSlots.sql` (existing databases only)
   - `PrajaBhavan.Api/Database/Migrations/003_HallStoredProcedures.sql`
   - `PrajaBhavan.Api/Database/Migrations/004_RenameMainFunctionHall.sql` (existing databases only)
   - `PrajaBhavan.Api/Database/Migrations/005_EventTypeConfigurations.sql`
   - `PrajaBhavan.Api/Database/Migrations/006_EventTypeConfigurationCreate.sql`
   - `PrajaBhavan.Api/Database/Migrations/007_PackageTypesAndEventTypeRules.sql`
   - `PrajaBhavan.Api/Database/Migrations/008_PackagePricingByEventType.sql`
   - `PrajaBhavan.Api/Database/Migrations/009_EventTypeLabourCount.sql`
   - `PrajaBhavan.Api/Database/Migrations/010_DropHallRatePlans.sql` (existing databases only)
   - `PrajaBhavan.Api/Database/Migrations/011_HallBookingEventCategory.sql`
   - `PrajaBhavan.Api/Database/Migrations/012_HallBookings_UpdateDelete.sql`
   - `PrajaBhavan.Api/Database/Migrations/013_HallBookingDocuments.sql`
   - `PrajaBhavan.Api/Database/Migrations/014_HallBookingGuestAddress.sql`
   - `PrajaBhavan.Api/Database/Migrations/015_Shutters.sql`
   - `PrajaBhavan.Api/Database/Migrations/016_ShutterTenanciesAndBilling.sql`
   - `PrajaBhavan.Api/Database/Migrations/017_Accounting.sql` (no `Users`/`Roles` — Praja Bhavan only)
   - If an older `017` failed on `dbo.Users` / `Permissions`, run `017_RepairFailedInstall.sql`, then run `017` again from the updated file.
   - To close gaps in `ChartOfAccountId` / `LedgerAccountId` after deletes (back up DB first): `018_Accounting_ResequenceChartAndLedgerIds.sql`
   - If `016` failed partway (invalid `Name` column / `ShutterId` drop blocked), run `016_RepairPartialRun.sql`, then run `016` again.

## Run API

```bash
cd PrajaBhavan.Api
dotnet run --launch-profile https
```

Swagger: `https://localhost:7050/swagger`

## Podupu Sangam integration

Member search and booking preview use Podupu Sangam when `PodupuSangam:UseStub` is `false`.

- **Praja Bhavan** (`PodupuSangam:BaseUrl`, `PodupuSangam:IntegrationApiKey`)
- **Podupu Sangam API** (`Integration:ApiKey` — must match; send as `X-Integration-Api-Key`)
- Endpoints: `GET /api/integration/members/search?q=…`, `GET /api/integration/members/{id}`

Set `UseStub` to `true` for offline samples in `StubPodupuMemberClient` (no Podupu process required).

## Tests

```bash
dotnet test
```