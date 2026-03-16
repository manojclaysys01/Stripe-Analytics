IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'StripeAnalyticsDb')
BEGIN
    CREATE DATABASE [StripeAnalyticsDb];
END
GO
USE [StripeAnalyticsDb];
GO

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] uniqueidentifier NOT NULL DEFAULT (NEWID()),
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [Organizations] (
        [OrganizationId] uniqueidentifier NOT NULL DEFAULT (NEWID()),
        [Name] nvarchar(200) NOT NULL,
        [StripeAccountId] nvarchar(100) NULL,
        [StripeAccessToken] nvarchar(500) NULL,
        [StripeRefreshToken] nvarchar(500) NULL,
        [StripePublishableKey] nvarchar(200) NULL,
        [StripeScope] nvarchar(200) NULL,
        [Email] nvarchar(200) NOT NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [IsActive] bit NOT NULL DEFAULT (1),
        CONSTRAINT [PK_Organizations] PRIMARY KEY ([OrganizationId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [SaaSPlans] (
        [PlanId] uniqueidentifier NOT NULL DEFAULT (NEWID()),
        [Name] nvarchar(100) NOT NULL,
        [StripePriceId] nvarchar(100) NULL,
        [PriceMonthly] decimal(10,2) NOT NULL,
        [MaxStripeAccounts] int NOT NULL,
        [MaxUsers] int NOT NULL,
        [AnalyticsHistoryDays] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT [PK_SaaSPlans] PRIMARY KEY ([PlanId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [StripeEvents] (
        [EventId] nvarchar(450) NOT NULL,
        [Type] nvarchar(200) NULL,
        [Payload] nvarchar(max) NULL,
        [ReceivedAt] datetime2 NOT NULL,
        [Processed] bit NOT NULL DEFAULT (0),
        CONSTRAINT [PK_StripeEvents] PRIMARY KEY ([EventId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] uniqueidentifier NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [AnalyticsDailies] (
        [AnalyticsId] uniqueidentifier NOT NULL DEFAULT (NEWID()),
        [OrganizationId] uniqueidentifier NOT NULL,
        [Date] datetime2 NOT NULL,
        [NewSubscriptions] int NOT NULL,
        [CanceledSubscriptions] int NOT NULL,
        [MRR] bigint NOT NULL,
        [ARR] bigint NOT NULL,
        [Revenue] bigint NOT NULL,
        [ChurnRate] decimal(5,2) NULL,
        CONSTRAINT [PK_AnalyticsDailies] PRIMARY KEY ([AnalyticsId]),
        CONSTRAINT [FK_AnalyticsDailies_Organizations_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [Organizations] ([OrganizationId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [ApiKeys] (
        [ApiKeyId] uniqueidentifier NOT NULL DEFAULT (NEWID()),
        [OrganizationId] uniqueidentifier NOT NULL,
        [KeyValue] nvarchar(200) NOT NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [IsActive] bit NOT NULL DEFAULT (1),
        CONSTRAINT [PK_ApiKeys] PRIMARY KEY ([ApiKeyId]),
        CONSTRAINT [FK_ApiKeys_Organizations_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [Organizations] ([OrganizationId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] uniqueidentifier NOT NULL DEFAULT (NEWID()),
        [OrganizationId] uniqueidentifier NOT NULL,
        [FirstName] nvarchar(100) NULL,
        [LastName] nvarchar(100) NULL,
        [Role] nvarchar(50) NOT NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL DEFAULT (0),
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL DEFAULT (0),
        [TwoFactorEnabled] bit NOT NULL DEFAULT (0),
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL DEFAULT (0),
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUsers_Organizations_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [Organizations] ([OrganizationId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [Notifications] (
        [NotificationId] uniqueidentifier NOT NULL DEFAULT (NEWID()),
        [OrganizationId] uniqueidentifier NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Message] nvarchar(max) NOT NULL,
        [IsRead] bit NOT NULL DEFAULT (0),
        [CreatedAt] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT [PK_Notifications] PRIMARY KEY ([NotificationId]),
        CONSTRAINT [FK_Notifications_Organizations_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [Organizations] ([OrganizationId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [ScheduledReports] (
        [ReportId] uniqueidentifier NOT NULL DEFAULT (NEWID()),
        [OrganizationId] uniqueidentifier NOT NULL,
        [ReportType] nvarchar(100) NOT NULL,
        [Frequency] nvarchar(50) NOT NULL,
        [EmailRecipients] nvarchar(max) NOT NULL,
        [LastSent] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT [PK_ScheduledReports] PRIMARY KEY ([ReportId]),
        CONSTRAINT [FK_ScheduledReports_Organizations_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [Organizations] ([OrganizationId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [StripeCustomers] (
        [StripeCustomerId] nvarchar(450) NOT NULL,
        [OrganizationId] uniqueidentifier NOT NULL,
        [Email] nvarchar(200) NULL,
        [Name] nvarchar(200) NULL,
        [Created] datetime2 NULL,
        [Currency] nvarchar(10) NULL,
        CONSTRAINT [PK_StripeCustomers] PRIMARY KEY ([StripeCustomerId]),
        CONSTRAINT [FK_StripeCustomers_Organizations_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [Organizations] ([OrganizationId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [StripeProducts] (
        [StripeProductId] nvarchar(450) NOT NULL,
        [OrganizationId] uniqueidentifier NOT NULL,
        [Name] nvarchar(200) NULL,
        [Description] nvarchar(max) NULL,
        [Active] bit NOT NULL DEFAULT (0),
        CONSTRAINT [PK_StripeProducts] PRIMARY KEY ([StripeProductId]),
        CONSTRAINT [FK_StripeProducts_Organizations_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [Organizations] ([OrganizationId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [UsageMetrics] (
        [UsageId] uniqueidentifier NOT NULL DEFAULT (NEWID()),
        [OrganizationId] uniqueidentifier NOT NULL,
        [MetricType] nvarchar(100) NOT NULL,
        [MetricValue] int NOT NULL,
        [RecordedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_UsageMetrics] PRIMARY KEY ([UsageId]),
        CONSTRAINT [FK_UsageMetrics_Organizations_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [Organizations] ([OrganizationId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [OrganizationSubscriptions] (
        [SubscriptionId] uniqueidentifier NOT NULL DEFAULT (NEWID()),
        [OrganizationId] uniqueidentifier NOT NULL,
        [StripeSubscriptionId] nvarchar(100) NULL,
        [PlanId] uniqueidentifier NOT NULL,
        [Status] nvarchar(50) NULL,
        [StartDate] datetime2 NULL,
        [EndDate] datetime2 NULL,
        [CancelAtPeriodEnd] bit NOT NULL DEFAULT (0),
        [CreatedAt] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT [PK_OrganizationSubscriptions] PRIMARY KEY ([SubscriptionId]),
        CONSTRAINT [FK_OrganizationSubscriptions_Organizations_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [Organizations] ([OrganizationId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_OrganizationSubscriptions_SaaSPlans_PlanId] FOREIGN KEY ([PlanId]) REFERENCES [SaaSPlans] ([PlanId]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] uniqueidentifier NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] uniqueidentifier NOT NULL,
        [RoleId] uniqueidentifier NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] uniqueidentifier NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [AuditLogs] (
        [AuditId] uniqueidentifier NOT NULL DEFAULT (NEWID()),
        [OrganizationId] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NULL,
        [Action] nvarchar(200) NOT NULL,
        [EntityName] nvarchar(200) NOT NULL,
        [EntityId] nvarchar(200) NOT NULL,
        [Timestamp] datetime2 NOT NULL,
        [Metadata] nvarchar(max) NULL,
        CONSTRAINT [PK_AuditLogs] PRIMARY KEY ([AuditId]),
        CONSTRAINT [FK_AuditLogs_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]),
        CONSTRAINT [FK_AuditLogs_Organizations_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [Organizations] ([OrganizationId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [StripePrices] (
        [StripePriceId] nvarchar(450) NOT NULL,
        [ProductId] nvarchar(450) NOT NULL,
        [UnitAmount] bigint NULL,
        [Currency] nvarchar(10) NULL,
        [RecurringInterval] nvarchar(20) NULL,
        [Active] bit NOT NULL DEFAULT (0),
        CONSTRAINT [PK_StripePrices] PRIMARY KEY ([StripePriceId]),
        CONSTRAINT [FK_StripePrices_StripeProducts_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [StripeProducts] ([StripeProductId]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [Subscriptions] (
        [SubscriptionId] nvarchar(450) NOT NULL,
        [CustomerId] nvarchar(450) NULL,
        [PriceId] nvarchar(450) NULL,
        [Status] nvarchar(50) NULL,
        [CurrentPeriodStart] datetime2 NULL,
        [CurrentPeriodEnd] datetime2 NULL,
        [CancelAtPeriodEnd] bit NOT NULL DEFAULT (0),
        [CreatedAt] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT [PK_Subscriptions] PRIMARY KEY ([SubscriptionId]),
        CONSTRAINT [FK_Subscriptions_StripeCustomers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [StripeCustomers] ([StripeCustomerId]),
        CONSTRAINT [FK_Subscriptions_StripePrices_PriceId] FOREIGN KEY ([PriceId]) REFERENCES [StripePrices] ([StripePriceId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [Invoices] (
        [InvoiceId] nvarchar(450) NOT NULL,
        [SubscriptionId] nvarchar(450) NULL,
        [AmountDue] bigint NULL,
        [AmountPaid] bigint NULL,
        [Currency] nvarchar(10) NULL,
        [Status] nvarchar(50) NULL,
        [InvoiceDate] datetime2 NULL,
        [PaidDate] datetime2 NULL,
        CONSTRAINT [PK_Invoices] PRIMARY KEY ([InvoiceId]),
        CONSTRAINT [FK_Invoices_Subscriptions_SubscriptionId] FOREIGN KEY ([SubscriptionId]) REFERENCES [Subscriptions] ([SubscriptionId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE TABLE [Payments] (
        [PaymentId] uniqueidentifier NOT NULL DEFAULT (NEWID()),
        [InvoiceId] nvarchar(450) NULL,
        [StripePaymentIntentId] nvarchar(100) NULL,
        [Amount] bigint NULL,
        [Currency] nvarchar(10) NULL,
        [PaymentDate] datetime2 NOT NULL,
        CONSTRAINT [PK_Payments] PRIMARY KEY ([PaymentId]),
        CONSTRAINT [FK_Payments_Invoices_InvoiceId] FOREIGN KEY ([InvoiceId]) REFERENCES [Invoices] ([InvoiceId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PlanId', N'AnalyticsHistoryDays', N'CreatedAt', N'MaxStripeAccounts', N'MaxUsers', N'Name', N'PriceMonthly', N'StripePriceId') AND [object_id] = OBJECT_ID(N'[SaaSPlans]'))
        SET IDENTITY_INSERT [SaaSPlans] ON;
    EXEC(N'INSERT INTO [SaaSPlans] ([PlanId], [AnalyticsHistoryDays], [CreatedAt], [MaxStripeAccounts], [MaxUsers], [Name], [PriceMonthly], [StripePriceId])
    VALUES (''11111111-1111-1111-1111-111111111111'', 30, ''2026-01-01T00:00:00.0000000Z'', 1, 1, N''Free'', 0.0, NULL),
    (''22222222-2222-2222-2222-222222222222'', 90, ''2026-01-01T00:00:00.0000000Z'', 1, 5, N''Pro'', 19.0, NULL),
    (''33333333-3333-3333-3333-333333333333'', 365, ''2026-01-01T00:00:00.0000000Z'', 5, 10, N''Business'', 49.0, NULL),
    (''44444444-4444-4444-4444-444444444444'', 3650, ''2026-01-01T00:00:00.0000000Z'', 999, 999, N''Enterprise'', 0.0, NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PlanId', N'AnalyticsHistoryDays', N'CreatedAt', N'MaxStripeAccounts', N'MaxUsers', N'Name', N'PriceMonthly', N'StripePriceId') AND [object_id] = OBJECT_ID(N'[SaaSPlans]'))
        SET IDENTITY_INSERT [SaaSPlans] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_AnalyticsDailies_OrganizationId_Date] ON [AnalyticsDailies] ([OrganizationId], [Date]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ApiKeys_KeyValue] ON [ApiKeys] ([KeyValue]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ApiKeys_OrganizationId] ON [ApiKeys] ([OrganizationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUsers_OrganizationId] ON [AspNetUsers] ([OrganizationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_OrganizationId] ON [AuditLogs] ([OrganizationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_Timestamp] ON [AuditLogs] ([Timestamp]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_UserId] ON [AuditLogs] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Invoices_InvoiceDate] ON [Invoices] ([InvoiceDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Invoices_SubscriptionId] ON [Invoices] ([SubscriptionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Notifications_IsRead] ON [Notifications] ([IsRead]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Notifications_OrganizationId] ON [Notifications] ([OrganizationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Organizations_CreatedAt] ON [Organizations] ([CreatedAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Organizations_StripeAccountId] ON [Organizations] ([StripeAccountId]) WHERE [StripeAccountId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrganizationSubscriptions_OrganizationId] ON [OrganizationSubscriptions] ([OrganizationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrganizationSubscriptions_PlanId] ON [OrganizationSubscriptions] ([PlanId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrganizationSubscriptions_Status] ON [OrganizationSubscriptions] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Payments_InvoiceId] ON [Payments] ([InvoiceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Payments_StripePaymentIntentId] ON [Payments] ([StripePaymentIntentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_SaaSPlans_Name] ON [SaaSPlans] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ScheduledReports_Frequency] ON [ScheduledReports] ([Frequency]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ScheduledReports_OrganizationId] ON [ScheduledReports] ([OrganizationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_StripeCustomers_Email] ON [StripeCustomers] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_StripeCustomers_OrganizationId] ON [StripeCustomers] ([OrganizationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_StripeEvents_Processed] ON [StripeEvents] ([Processed]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_StripeEvents_Type] ON [StripeEvents] ([Type]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_StripePrices_ProductId] ON [StripePrices] ([ProductId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_StripeProducts_OrganizationId] ON [StripeProducts] ([OrganizationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Subscriptions_CurrentPeriodEnd] ON [Subscriptions] ([CurrentPeriodEnd]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Subscriptions_CustomerId] ON [Subscriptions] ([CustomerId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Subscriptions_PriceId] ON [Subscriptions] ([PriceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Subscriptions_Status] ON [Subscriptions] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UsageMetrics_MetricType] ON [UsageMetrics] ([MetricType]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UsageMetrics_OrganizationId] ON [UsageMetrics] ([OrganizationId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260316145408_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260316145408_InitialCreate', N'10.0.5');
END;

COMMIT;
GO


