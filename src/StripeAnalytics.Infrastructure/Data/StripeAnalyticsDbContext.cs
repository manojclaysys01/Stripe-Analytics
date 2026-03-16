using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using System;

namespace StripeAnalytics.Infrastructure.Data
{
    public class StripeAnalyticsDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
    {
        private readonly ITenantService _tenantService;

        public StripeAnalyticsDbContext(DbContextOptions<StripeAnalyticsDbContext> options, ITenantService tenantService) : base(options) 
        {
            _tenantService = tenantService;
        }

        public DbSet<Organization> Organizations { get; set; } = null!;
        public DbSet<StripeCustomer> StripeCustomers { get; set; } = null!;
        public DbSet<StripeProduct> StripeProducts { get; set; } = null!;
        public DbSet<StripePrice> StripePrices { get; set; } = null!;
        public DbSet<Subscription> Subscriptions { get; set; } = null!;
        public DbSet<Invoice> Invoices { get; set; } = null!;
        public DbSet<Payment> Payments { get; set; } = null!;
        public DbSet<StripeEvent> StripeEvents { get; set; } = null!;
        public DbSet<AnalyticsDaily> AnalyticsDailies { get; set; } = null!;
        public DbSet<SaaSPlan> SaaSPlans { get; set; } = null!;
        public DbSet<OrganizationSubscription> OrganizationSubscriptions { get; set; } = null!;
        public DbSet<UsageMetric> UsageMetrics { get; set; } = null!;
        public DbSet<ScheduledReport> ScheduledReports { get; set; } = null!;
        public DbSet<ApiKey> ApiKeys { get; set; } = null!;
        public DbSet<AuditLog> AuditLogs { get; set; } = null!;
        public DbSet<Notification> Notifications { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Tenant Isolation
            var tenantId = _tenantService.TenantId;

            // Apply global query filter for all multi-tenant entities
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(IMultiTenantEntity).IsAssignableFrom(entityType.ClrType))
                {
                    modelBuilder.Entity(entityType.ClrType).HasQueryFilter(ConvertFilterExpression(entityType.ClrType, tenantId));
                }
            }

            // Organization
            modelBuilder.Entity<Organization>(entity =>
            {
                entity.HasKey(e => e.OrganizationId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.StripeAccountId).HasMaxLength(100);
                entity.Property(e => e.StripeAccessToken).HasMaxLength(500);
                entity.Property(e => e.StripeRefreshToken).HasMaxLength(500);
                entity.Property(e => e.StripePublishableKey).HasMaxLength(200);
                entity.Property(e => e.StripeScope).HasMaxLength(200);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
                entity.HasIndex(e => e.StripeAccountId).IsUnique().HasFilter("[StripeAccountId] IS NOT NULL");
                entity.HasIndex(e => e.CreatedAt);
            });

            // User
            modelBuilder.Entity<User>(entity =>
            {
                // HasKey is natively handled by IdentityDbContext
                entity.Property(e => e.FirstName).HasMaxLength(100);
                entity.Property(e => e.LastName).HasMaxLength(100);
                entity.Property(e => e.Role).IsRequired().HasMaxLength(50);
                
                entity.HasOne(d => d.Organization)
                      .WithMany(p => p.Users)
                      .HasForeignKey(d => d.OrganizationId);
            });

            // StripeCustomer
            modelBuilder.Entity<StripeCustomer>(entity =>
            {
                entity.HasKey(e => e.StripeCustomerId);
                entity.Property(e => e.Email).HasMaxLength(200);
                entity.Property(e => e.Name).HasMaxLength(200);
                entity.Property(e => e.Currency).HasMaxLength(10);
                entity.HasIndex(e => e.OrganizationId);
                entity.HasIndex(e => e.Email);

                entity.HasOne(d => d.Organization)
                      .WithMany(p => p.StripeCustomers)
                      .HasForeignKey(d => d.OrganizationId);
            });

            // StripeProduct
            modelBuilder.Entity<StripeProduct>(entity =>
            {
                entity.HasKey(e => e.StripeProductId);
                entity.Property(e => e.Name).HasMaxLength(200);
                entity.HasOne(d => d.Organization)
                      .WithMany(p => p.StripeProducts)
                      .HasForeignKey(d => d.OrganizationId);
            });

            // StripePrice
            modelBuilder.Entity<StripePrice>(entity =>
            {
                entity.HasKey(e => e.StripePriceId);
                entity.Property(e => e.Currency).HasMaxLength(10);
                entity.Property(e => e.RecurringInterval).HasMaxLength(20);
                entity.HasIndex(e => e.ProductId);

                entity.HasOne(d => d.Product)
                      .WithMany(p => p.Prices)
                      .HasForeignKey(d => d.ProductId);
            });

            // Subscription
            modelBuilder.Entity<Subscription>(entity =>
            {
                entity.HasKey(e => e.SubscriptionId);
                entity.Property(e => e.Status).HasMaxLength(50);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.CurrentPeriodEnd);

                entity.HasOne(d => d.Customer)
                      .WithMany(p => p.Subscriptions)
                      .HasForeignKey(d => d.CustomerId);

                entity.HasOne(d => d.Price)
                      .WithMany(p => p.Subscriptions)
                      .HasForeignKey(d => d.PriceId);
            });

            // Invoice
            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.HasKey(e => e.InvoiceId);
                entity.Property(e => e.Currency).HasMaxLength(10);
                entity.Property(e => e.Status).HasMaxLength(50);
                entity.HasIndex(e => e.SubscriptionId);
                entity.HasIndex(e => e.InvoiceDate);

                entity.HasOne(d => d.Subscription)
                      .WithMany(p => p.Invoices)
                      .HasForeignKey(d => d.SubscriptionId);
            });

            // Payment
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.PaymentId);
                entity.Property(e => e.StripePaymentIntentId).HasMaxLength(100);
                entity.Property(e => e.Currency).HasMaxLength(10);
                entity.HasIndex(e => e.InvoiceId);
                entity.HasIndex(e => e.StripePaymentIntentId);

                entity.HasOne(d => d.Invoice)
                      .WithMany(p => p.Payments)
                      .HasForeignKey(d => d.InvoiceId);
            });

            // StripeEvent
            modelBuilder.Entity<StripeEvent>(entity =>
            {
                entity.HasKey(e => e.EventId);
                entity.Property(e => e.Type).HasMaxLength(200);
                entity.HasIndex(e => e.Type);
                entity.HasIndex(e => e.Processed);
            });

            // AnalyticsDaily
            modelBuilder.Entity<AnalyticsDaily>(entity =>
            {
                entity.HasKey(e => e.AnalyticsId);
                entity.Property(e => e.ChurnRate).HasColumnType("decimal(5,2)");
                
                entity.HasIndex(e => new { e.OrganizationId, e.Date }).IsUnique();

                entity.HasOne(d => d.Organization)
                      .WithMany(p => p.AnalyticsDailies)
                      .HasForeignKey(d => d.OrganizationId);
            });

            // SaaSPlan
            modelBuilder.Entity<SaaSPlan>(entity =>
            {
                entity.HasKey(e => e.PlanId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.StripePriceId).HasMaxLength(100);
                entity.Property(e => e.PriceMonthly).HasColumnType("decimal(10,2)");
                entity.HasIndex(e => e.Name).IsUnique();
            });

            // OrganizationSubscription
            modelBuilder.Entity<OrganizationSubscription>(entity =>
            {
                entity.HasKey(e => e.SubscriptionId);
                entity.Property(e => e.StripeSubscriptionId).HasMaxLength(100);
                entity.Property(e => e.Status).HasMaxLength(50);
                
                entity.HasIndex(e => e.OrganizationId);
                entity.HasIndex(e => e.Status);

                entity.HasOne(d => d.Organization)
                      .WithMany(p => p.OrganizationSubscriptions)
                      .HasForeignKey(d => d.OrganizationId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.Plan)
                      .WithMany(p => p.OrganizationSubscriptions)
                      .HasForeignKey(d => d.PlanId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // UsageMetric
            modelBuilder.Entity<UsageMetric>(entity =>
            {
                entity.HasKey(e => e.UsageId);
                entity.Property(e => e.MetricType).IsRequired().HasMaxLength(100);
                
                entity.HasIndex(e => e.OrganizationId);
                entity.HasIndex(e => e.MetricType);

                entity.HasOne(d => d.Organization)
                      .WithMany(p => p.UsageMetrics)
                      .HasForeignKey(d => d.OrganizationId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ScheduledReport
            modelBuilder.Entity<ScheduledReport>(entity =>
            {
                entity.HasKey(e => e.ReportId);
                entity.Property(e => e.ReportType).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Frequency).IsRequired().HasMaxLength(50);
                
                entity.HasIndex(e => e.OrganizationId);
                entity.HasIndex(e => e.Frequency);

                entity.HasOne(d => d.Organization)
                      .WithMany()
                      .HasForeignKey(d => d.OrganizationId);
            });

            // ApiKey
            modelBuilder.Entity<ApiKey>(entity =>
            {
                entity.HasKey(e => e.ApiKeyId);
                entity.Property(e => e.KeyValue).IsRequired().HasMaxLength(200);
                
                entity.HasIndex(e => e.KeyValue).IsUnique();
                entity.HasIndex(e => e.OrganizationId);

                entity.HasOne(d => d.Organization)
                      .WithMany()
                      .HasForeignKey(d => d.OrganizationId);
            });

            // AuditLog
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasKey(e => e.AuditId);
                entity.Property(e => e.Action).IsRequired().HasMaxLength(200);
                entity.Property(e => e.EntityName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.EntityId).IsRequired().HasMaxLength(200);
                
                entity.HasIndex(e => e.OrganizationId);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.Timestamp);

                entity.HasOne(d => d.Organization)
                      .WithMany()
                      .HasForeignKey(d => d.OrganizationId);
            });

            // Notification
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.HasKey(e => e.NotificationId);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                
                entity.HasIndex(e => e.OrganizationId);
                entity.HasIndex(e => e.IsRead);

                entity.HasOne(d => d.Organization)
                      .WithMany()
                      .HasForeignKey(d => d.OrganizationId);
            });

            // Apply global default values for SQL Server
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var primaryKey = entityType.FindPrimaryKey();
                if (primaryKey != null && primaryKey.Properties.Count == 1)
                {
                    var pkProperty = primaryKey.Properties[0];
                    if (pkProperty.ClrType == typeof(Guid))
                    {
                        pkProperty.SetDefaultValueSql("NEWID()");
                    }
                }

                foreach (var property in entityType.GetProperties())
                {
                    if (property.Name == "CreatedAt" && property.ClrType == typeof(DateTime))
                    {
                        property.SetDefaultValueSql("SYSUTCDATETIME()");
                    }
                    if (property.Name == "CreatedAt" && property.ClrType == typeof(DateTime?))
                    {
                        property.SetDefaultValueSql("SYSUTCDATETIME()");
                    }

                    if (property.ClrType == typeof(bool) || property.ClrType == typeof(bool?))
                    {
                        if (property.Name == "IsActive")
                        {
                            property.SetDefaultValueSql("1");
                        }
                        else
                        {
                            property.SetDefaultValueSql("0");
                        }
                    }
                }
            }

            // Seed SaaSPlans
            modelBuilder.Entity<SaaSPlan>().HasData(
                new SaaSPlan
                {
                    PlanId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Name = "Free",
                    PriceMonthly = 0m,
                    MaxStripeAccounts = 1,
                    MaxUsers = 1,
                    AnalyticsHistoryDays = 30,
                    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new SaaSPlan
                {
                    PlanId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Name = "Pro",
                    PriceMonthly = 19m,
                    MaxStripeAccounts = 1,
                    MaxUsers = 5,
                    AnalyticsHistoryDays = 90,
                    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new SaaSPlan
                {
                    PlanId = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    Name = "Business",
                    PriceMonthly = 49m,
                    MaxStripeAccounts = 5,
                    MaxUsers = 10,
                    AnalyticsHistoryDays = 365,
                    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new SaaSPlan
                {
                    PlanId = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    Name = "Enterprise",
                    PriceMonthly = 0m, // Custom pricing
                    MaxStripeAccounts = 999, // Custom limit
                    MaxUsers = 999, // Custom limit
                    AnalyticsHistoryDays = 3650,
                    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        }

        private static System.Linq.Expressions.LambdaExpression ConvertFilterExpression(Type type, Guid tenantId)
        {
            var parameter = System.Linq.Expressions.Expression.Parameter(type, "e");
            var property = System.Linq.Expressions.Expression.Property(parameter, nameof(IMultiTenantEntity.OrganizationId));
            var constant = System.Linq.Expressions.Expression.Constant(tenantId);
            var body = System.Linq.Expressions.Expression.Equal(property, constant);
            return System.Linq.Expressions.Expression.Lambda(body, parameter);
        }
    }
}
