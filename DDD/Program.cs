using DDD.Domain;
using DDD.Infrastructure;
using Microsoft.AspNetCore.Builder; 
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Http.Resilience;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Polly;
using Serilog;
using Swashbuckle.AspNetCore.SwaggerGen;


var builder = WebApplication.CreateBuilder(args);

var connectionString = "Host=127.0.0.1;Port=5433;Database=orders_db;Username=admin;Password=admin";

builder.Services.AddDbContext<OrderDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();
builder.Host.UseSerilog();

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("MyDDD.PoC"))
    .WithTracing(tracing =>
    {
        tracing
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddOtlpExporter(options =>
            {
                options.Endpoint = new Uri("http://localhost:4317");
                options.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.Grpc;
            });
    })
    .WithMetrics(metrics =>
    {
        metrics
            .AddAspNetCoreInstrumentation() 
            .AddHttpClientInstrumentation()
            .AddPrometheusExporter();      
    });

builder.Services.AddHttpClient<IPaymentGateway, FlakyPaymentGateway>()
    .AddStandardResilienceHandler(options =>
    {
        options.Retry.MaxRetryAttempts = 5;
        options.Retry.Delay = TimeSpan.FromSeconds(1); 
    });

builder.Host.UseSerilog();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IOrderRepository, PostgresOrderRepository>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<OrderDbContext>();

        for (int i = 0; i < 10; i++)
        {
            try
            {
                context.Database.EnsureCreated();
                Log.Information("The database has been initialized successfully.!");
                break;
            }
            catch (Npgsql.PostgresException ex)
            {
                Log.Warning($"The base is not ready yet (Attempt {i + 1}/10): {ex.Message}");
                Thread.Sleep(2000);
            }
            catch (Exception ex)
            { 
                Log.Warning($"Connection Error (Attempt {i + 1}/10): {ex.Message}");
                Thread.Sleep(2000);
            }
        }
    }
    catch (Exception ex)
    {
        Log.Fatal(ex, "Failed to connect to the database after several attempts.");
    }
}

app.UseOpenTelemetryPrometheusScrapingEndpoint();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
