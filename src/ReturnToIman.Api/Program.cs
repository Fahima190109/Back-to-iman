using System.Text.Json.Serialization;
using ReturnToIman.Api.Infrastructure;
using ReturnToIman.Application;
using ReturnToIman.Infrastructure;
using ReturnToIman.Infrastructure.Persistence;
using Scalar.AspNetCore;

const string AngularCorsPolicy = "AngularClient";

var builder = WebApplication.CreateBuilder(args);

// ---- Layers ----------------------------------------------------------------
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// ---- Web -------------------------------------------------------------------
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                     ?? ["http://localhost:4200"];
builder.Services.AddCors(options => options.AddPolicy(AngularCorsPolicy, policy =>
    policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

// ---- Pipeline --------------------------------------------------------------
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(o => o.WithTitle("Return to Iman API"));
}

app.UseHttpsRedirection();
app.UseCors(AngularCorsPolicy);

app.MapControllers();
app.MapHealthChecks("/health");

// Kept from the original project: the Angular client calls this to check the connection.
app.MapGet("/api/ping", () => new { message = "API is running" }).WithName("Ping");

if (app.Configuration.GetValue("Database:InitializeOnStartup", true))
    await app.Services.InitializeDatabaseAsync();

app.Run();

// Exposed for WebApplicationFactory-based integration tests.
public partial class Program;
