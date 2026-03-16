using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;

using Serilog;
using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Application.Services;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using StripeAnalytics.Infrastructure.Data;
using StripeAnalytics.Infrastructure.Repositories;
using StripeAnalytics.Api.Middleware;
using StripeAnalytics.Infrastructure.BackgroundServices;
using StripeAnalytics.Infrastructure.Services;
using System;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Logs/log.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();
builder.Host.UseSerilog();

var configuration = builder.Configuration;

// Database Context
builder.Services.AddDbContext<StripeAnalyticsDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection") ?? "Server=(localdb)\\mssqllocaldb;Database=StripeAnalyticsDb;Trusted_Connection=True;MultipleActiveResultSets=true"));

builder.Services.AddScoped<DbContext>(provider => provider.GetRequiredService<StripeAnalyticsDbContext>());

// Identity
builder.Services.AddIdentity<User, IdentityRole<Guid>>(options =>
{
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
})
    .AddEntityFrameworkStores<StripeAnalyticsDbContext>()
    .AddDefaultTokenProviders();

// Repositories & Unit of Work
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
builder.Services.AddScoped<IStripeService, StripeService>();
builder.Services.AddScoped<IEncryptionService, StripeAnalytics.Infrastructure.Services.EncryptionService>();
builder.Services.AddScoped<IStripeSyncService, StripeSyncService>();
builder.Services.AddScoped<IAnalyticsMetricsService, AnalyticsMetricsService>();
builder.Services.AddScoped<IStripeEventHandlerFactory, StripeEventHandlerFactory>();
builder.Services.AddScoped<IBillingService, BillingService>();
builder.Services.AddScoped<IPlanValidationService, PlanValidationService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IUsageTrackingService, UsageTrackingService>();
builder.Services.AddScoped<ITenantService, TenantService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<AuditLogService>();
builder.Services.AddScoped<ReportGeneratorService>();
builder.Services.AddScoped<RevenueAnomalyDetectionService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();

// Handlers
builder.Services.AddScoped<StripeAnalytics.Application.Services.StripeHandlers.CustomerEventHandler>();
builder.Services.AddScoped<StripeAnalytics.Application.Services.StripeHandlers.ProductEventHandler>();
builder.Services.AddScoped<StripeAnalytics.Application.Services.StripeHandlers.PriceEventHandler>();
builder.Services.AddScoped<StripeAnalytics.Application.Services.StripeHandlers.SubscriptionEventHandler>();
builder.Services.AddScoped<StripeAnalytics.Application.Services.StripeHandlers.InvoiceEventHandler>();
builder.Services.AddScoped<StripeAnalytics.Application.Services.StripeHandlers.SaaSBillingEventHandler>();
builder.Services.AddScoped<StripeAnalytics.Application.Services.StripeHandlers.DefaultStripeEventHandler>();

// Sync Services
builder.Services.AddScoped<StripeAnalytics.Application.Services.Sync.StripeCustomerSyncService>();
builder.Services.AddScoped<StripeAnalytics.Application.Services.Sync.StripeProductSyncService>();
builder.Services.AddScoped<StripeAnalytics.Application.Services.Sync.StripePriceSyncService>();
builder.Services.AddScoped<StripeAnalytics.Application.Services.Sync.StripeSubscriptionSyncService>();
builder.Services.AddScoped<StripeAnalytics.Application.Services.Sync.StripeInvoiceSyncService>();

// Background Services
builder.Services.AddHostedService<AnalyticsBackgroundService>();
builder.Services.AddHostedService<ReportSchedulerService>();
builder.Services.AddHostedService<DatabaseSeedService>();

builder.Services.Configure<JwtSettings>(configuration.GetSection("Jwt"));

var jwtSettings = configuration.GetSection("Jwt").Get<JwtSettings>() ?? new JwtSettings { Secret = "supersecretkey_which_should_be_long_enough!", Issuer = "StripeAnalytics", Audience = "StripeAnalyticsUsers", ExpiryMinutes = 60 };
var key = Encoding.ASCII.GetBytes(jwtSettings.Secret);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // should be true in prod
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidateAudience = true,
        ValidAudience = jwtSettings.Audience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder => builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");

app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseMiddleware<PerformanceMetricsMiddleware>();
app.UseMiddleware<ApiKeyAuthenticationMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
