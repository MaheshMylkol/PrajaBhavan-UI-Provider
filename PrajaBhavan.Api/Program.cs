using PrajaBhavan.Api.Configuration;
using PrajaBhavan.Api.Database;
using PrajaBhavan.Api.Integration.Podupu;
using PrajaBhavan.Api.Repositories;
using PrajaBhavan.Api.Repositories.Accounting;
using PrajaBhavan.Api.Services;
using PrajaBhavan.Api.Services.Accounting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<PodupuSangamOptions>(
    builder.Configuration.GetSection(PodupuSangamOptions.SectionName));

builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<IHallRepository, HallRepository>();
builder.Services.AddScoped<IHallBookingDocumentRepository, HallBookingDocumentRepository>();
builder.Services.AddScoped<IHallBookingDocumentService, HallBookingDocumentService>();
builder.Services.AddScoped<IEventTypeConfigurationRepository, EventTypeConfigurationRepository>();
builder.Services.AddScoped<IPackageTypePricingRepository, PackageTypePricingRepository>();
builder.Services.AddScoped<IHallBookingService, HallBookingService>();
builder.Services.AddScoped<IShutterRepository, ShutterRepository>();
builder.Services.AddScoped<IShutterTenancyRepository, ShutterTenancyRepository>();
builder.Services.AddScoped<IShutterBillingRepository, ShutterBillingRepository>();
builder.Services.AddScoped<IShutterDocumentRepository, ShutterDocumentRepository>();
builder.Services.AddScoped<IShutterDocumentService, ShutterDocumentService>();
builder.Services.AddScoped<IShutterService, ShutterService>();
builder.Services.AddScoped<IShutterBillingService, ShutterBillingService>();
builder.Services.AddScoped<ICollectionRepository, CollectionRepository>();
builder.Services.AddScoped<ICollectionService, CollectionService>();
builder.Services.AddScoped<IChartOfAccountsRepository, ChartOfAccountsRepository>();
builder.Services.AddScoped<ILedgerAccountsRepository, LedgerAccountsRepository>();
builder.Services.AddScoped<IJournalRepository, JournalRepository>();
builder.Services.AddScoped<IBankAccountsRepository, BankAccountsRepository>();
builder.Services.AddScoped<ICashBankRepository, CashBankRepository>();
builder.Services.AddScoped<ICashBankDailyClosingRepository, CashBankDailyClosingRepository>();
builder.Services.AddScoped<IChartOfAccountsService, ChartOfAccountsService>();
builder.Services.AddScoped<ILedgerAccountsService, LedgerAccountsService>();
builder.Services.AddScoped<IJournalService, JournalService>();
builder.Services.AddScoped<IBankAccountsService, BankAccountsService>();
builder.Services.AddScoped<ICashBankService, CashBankService>();
builder.Services.AddScoped<ICashBankDailyClosingService, CashBankDailyClosingService>();

var podupuOptions = builder.Configuration.GetSection(PodupuSangamOptions.SectionName).Get<PodupuSangamOptions>()
    ?? new PodupuSangamOptions();

if (podupuOptions.UseStub)
{
    builder.Services.AddSingleton<IPodupuMemberClient, StubPodupuMemberClient>();
}
else
{
    builder.Services.AddHttpClient<IPodupuMemberClient, HttpPodupuMemberClient>();
}

var corsOrigins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>()
    ?? ["http://localhost:5173", "https://localhost:5173"];

builder.Services.AddCors(options =>
{
    options.AddPolicy("PrajaBhavanUi", policy => policy
            .WithOrigins(corsOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("PrajaBhavanUi");
app.UseAuthorization();
app.MapControllers();

app.Run();