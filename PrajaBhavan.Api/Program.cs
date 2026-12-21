using PrajaBhavan.Api.Configuration;
using PrajaBhavan.Api.Database;
using PrajaBhavan.Api.Integration.Podupu;
using PrajaBhavan.Api.Repositories;
using PrajaBhavan.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<PodupuSangamOptions>(
    builder.Configuration.GetSection(PodupuSangamOptions.SectionName));

builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddScoped<IHallRepository, HallRepository>();
builder.Services.AddScoped<IEventTypeConfigurationRepository, EventTypeConfigurationRepository>();
builder.Services.AddScoped<IPackageTypePricingRepository, PackageTypePricingRepository>();
builder.Services.AddScoped<IHallBookingService, HallBookingService>();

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