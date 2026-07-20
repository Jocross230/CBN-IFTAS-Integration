/*using IFTASIntegration.Infrastructure.Data;
using IFTASIntegration.Infrastructure.Data.IFTASIntegration.Infrastructure.Data;
using IFTASIntegration.Infrastructure.Service;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();



// Hosted Services
//builder.Services.AddHostedService<TransactionIngestionWorker>();
//builder.Services.AddHostedService<TransactionConfirmationWorker>();
//builder.Services.AddHostedService<ReportingIngestionWorker>();


// Scoped services
builder.Services.AddScoped<TransactionConfirmationService>();
builder.Services.AddScoped<ReportingExportService>();
builder.Services.AddScoped<ReportingIngestionService>();
builder.Services.AddScoped<CsvExportService>();
builder.Services.AddScoped<TransactionIngestionService>();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



// NAPS
var napsConnection = builder.Configuration.GetConnectionString("NAPS");
builder.Services.AddDbContext<NapsInDbContext>(options =>
    options.UseSqlServer(napsConnection, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure();
        sqlOptions.CommandTimeout(180);
    }));

// Retail Outflow
var retailConnection = builder.Configuration.GetConnectionString("Retail");
builder.Services.AddDbContext<RetailOutflowDbContext>(options =>
    options.UseSqlServer(retailConnection, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure();
        sqlOptions.CommandTimeout(180);
    }));

// TrustPay Outflow
var tpOutflowConnection = builder.Configuration.GetConnectionString("TrustPayOutflow");
builder.Services.AddDbContext<TrustPayOutflowDbContext>(options =>
    options.UseSqlServer(tpOutflowConnection, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure();
        sqlOptions.CommandTimeout(180);
    }));

// NIP Inflow
var nipInflowConnection = builder.Configuration.GetConnectionString("NIP-INFLOW");
builder.Services.AddDbContext<NipInflowsDbContext>(options =>
    options.UseSqlServer(nipInflowConnection, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure();
        sqlOptions.CommandTimeout(180);
    }));

// NIP Outflow
var nipOutflowConnection = builder.Configuration.GetConnectionString("NIP-OUTFLOW");
builder.Services.AddDbContext<NipOutflowDbContext>(options =>
    options.UseSqlServer(nipOutflowConnection, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure();
        sqlOptions.CommandTimeout(180);
    }));

// SIT
var sitConnection = builder.Configuration.GetConnectionString("SIT");
builder.Services.AddDbContext<SITDbContext>(options =>
    options.UseSqlServer(sitConnection, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure();
        sqlOptions.CommandTimeout(180);
    }));

// TrustPay Inflow
var tpInflowConnection = builder.Configuration.GetConnectionString("TrustPayInflow");
builder.Services.AddDbContext<TrustpayInflowDbContext>(options =>
    options.UseSqlServer(tpInflowConnection, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure();
        sqlOptions.CommandTimeout(180);
    }));

// Bank List
var bankListConnection = builder.Configuration.GetConnectionString("NIP-OUTFLOW");
builder.Services.AddDbContext<BankListDbContext>(options =>
    options.UseSqlServer(bankListConnection, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure();
        sqlOptions.CommandTimeout(180);
    }));

// Report / Reporting DB(Transactions)
var reportConnection = builder.Configuration.GetConnectionString("Report");
builder.Services.AddDbContext<ReportDbContext>(options =>
    options.UseSqlServer(reportConnection, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure();
        sqlOptions.CommandTimeout(180);
    }));

// Reporting DB (for cumulative / active / dormant)
var reportingConnection = builder.Configuration.GetConnectionString("Report");
builder.Services.AddDbContext<ReportingDbContext>(options =>
    options.UseSqlServer(reportingConnection, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure();
        sqlOptions.CommandTimeout(180);
    }));


// ----------------------------
// Build App
// ----------------------------
var app = builder.Build();
app.UseSwagger();

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "IFTASIntegration v1");
    });
}
else
{
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/IFTASIntegration/swagger/v1/swagger.json", "IFTASIntegration v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();*/

using IFTASIntegration.Infrastructure.Data;
using IFTASIntegration.Infrastructure.Data.IFTASIntegration.Infrastructure.Data;
using IFTASIntegration.Infrastructure.Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        // Hosted Services
        services.AddHostedService<TransactionIngestionWorker>();
        services.AddHostedService<TransactionConfirmationWorker>();
        services.AddHostedService<ReportingIngestionWorker>();

        // Scoped services
        services.AddScoped<TransactionConfirmationService>();
        services.AddScoped<ReportingExportService>();
        services.AddScoped<ReportingIngestionService>();
        services.AddScoped<CsvExportService>();
        services.AddScoped<TransactionIngestionService>();

        // DbContexts
        var configuration = context.Configuration;

        services.AddDbContext<NapsInDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("NAPS"), sql => sql.EnableRetryOnFailure().CommandTimeout(180)));

        services.AddDbContext<RetailOutflowDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Retail"), sql => sql.EnableRetryOnFailure().CommandTimeout(180)));

        services.AddDbContext<TrustPayOutflowDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("TrustPayOutflow"), sql => sql.EnableRetryOnFailure().CommandTimeout(180)));

        services.AddDbContext<NipInflowsDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("NIP-INFLOW"), sql => sql.EnableRetryOnFailure().CommandTimeout(180)));

        services.AddDbContext<NipOutflowDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("NIP-OUTFLOW"), sql => sql.EnableRetryOnFailure().CommandTimeout(180)));

        services.AddDbContext<SITDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("SIT"), sql => sql.EnableRetryOnFailure().CommandTimeout(180)));

        services.AddDbContext<TrustpayInflowDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("TrustPayInflow"), sql => sql.EnableRetryOnFailure().CommandTimeout(180)));

        services.AddDbContext<BankListDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("NIP-OUTFLOW"), sql => sql.EnableRetryOnFailure().CommandTimeout(180)));

        services.AddDbContext<ReportDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Report"), sql => sql.EnableRetryOnFailure().CommandTimeout(180)));

        services.AddDbContext<ReportingDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Report"), sql => sql.EnableRetryOnFailure().CommandTimeout(180)));
    })
    .Build();

await host.RunAsync();