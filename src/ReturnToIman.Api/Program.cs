using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication;
using ReturnToIman.Api.Infrastructure;
using ReturnToIman.Application;
using ReturnToIman.Application.Abstractions.Identity;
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

// ---- Who is calling? ---------------------------------------------------------
// [কাজ ০-ক: ধাপ ৬/৬] সবাইকে যুক্ত করা: কেউ ICurrentUser চাইলে CurrentUser দাও।
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();

var authentication = builder.Services.AddAuthentication();
// নকল কার্ডের মেশিন শুধু Development-এ চলবে, আসল সাইটে নয়।
if (builder.Environment.IsDevelopment())
    authentication.AddScheme<AuthenticationSchemeOptions, TestLoginHandler>(TestLoginHandler.SchemeName, null);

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
// প্রতিটি রিকোয়েস্টে আগে দেখো কে এসেছে, তারপর কন্ট্রোলারে পাঠাও।
app.UseAuthentication();

app.MapControllers();
app.MapHealthChecks("/health");

// Kept from the original project: the Angular client calls this to check the connection.
app.MapGet("/api/ping", () => new { message = "API is running" }).WithName("Ping");

if (app.Configuration.GetValue("Database:InitializeOnStartup", true))
{
    await app.Services.InitializeDatabaseAsync();

    // [নমুনা গল্প: ধাপ ২/২] অ্যাপ চালু হওয়ার সময় নমুনা গল্প রাখতে বলো।
    // কেন শুধু Development-এ: আসল সাইটে মানুষ যেন বানানো গল্প না দেখে।
    // আগের ধাপ: SampleStories.cs
    if (app.Environment.IsDevelopment())
        await app.Services.AddSampleStoriesAsync();
}

app.Run();

// Exposed for WebApplicationFactory-based integration tests.
public partial class Program;
