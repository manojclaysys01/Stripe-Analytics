CREATE DATABASE StripeAnalyticsDb;
GO
USE StripeAnalyticsDb;
GO

-- Organizations Table
CREATE TABLE Organizations (
    OrganizationId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Name NVARCHAR(200) NOT NULL,
    StripeAccountId NVARCHAR(100) NULL,
    Email NVARCHAR(200) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    IsActive BIT NOT NULL DEFAULT 1
);
CREATE UNIQUE INDEX IX_Organizations_StripeAccountId ON Organizations(StripeAccountId) WHERE StripeAccountId IS NOT NULL;
CREATE INDEX IX_Organizations_CreatedAt ON Organizations(CreatedAt);

-- Users Table
CREATE TABLE Users (
    UserId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    OrganizationId UNIQUEIDENTIFIER NOT NULL,
    Email NVARCHAR(200) NOT NULL,
    PasswordHash NVARCHAR(500) NOT NULL,
    FirstName NVARCHAR(100),
    LastName NVARCHAR(100),
    Role NVARCHAR(50) NOT NULL DEFAULT 'User',
    CreatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Users_Organizations FOREIGN KEY (OrganizationId) REFERENCES Organizations(OrganizationId)
);

-- StripeCustomers Table
CREATE TABLE StripeCustomers (
    StripeCustomerId NVARCHAR(100) PRIMARY KEY,
    OrganizationId UNIQUEIDENTIFIER NOT NULL,
    Email NVARCHAR(200),
    Name NVARCHAR(200),
    Created DATETIME2,
    Currency NVARCHAR(10),
    CONSTRAINT FK_StripeCustomers_Organizations FOREIGN KEY (OrganizationId) REFERENCES Organizations(OrganizationId)
);
CREATE INDEX IX_StripeCustomers_OrganizationId ON StripeCustomers(OrganizationId);
CREATE INDEX IX_StripeCustomers_Email ON StripeCustomers(Email);

-- StripeProducts Table
CREATE TABLE StripeProducts (
    StripeProductId NVARCHAR(100) PRIMARY KEY,
    OrganizationId UNIQUEIDENTIFIER NOT NULL,
    Name NVARCHAR(200),
    Description NVARCHAR(MAX),
    Active BIT DEFAULT 1,
    CONSTRAINT FK_StripeProducts_Organizations FOREIGN KEY (OrganizationId) REFERENCES Organizations(OrganizationId)
);

-- StripePrices Table
CREATE TABLE StripePrices (
    StripePriceId NVARCHAR(100) PRIMARY KEY,
    ProductId NVARCHAR(100) NOT NULL,
    UnitAmount BIGINT,
    Currency NVARCHAR(10),
    RecurringInterval NVARCHAR(20),
    CONSTRAINT FK_Prices_Products FOREIGN KEY (ProductId) REFERENCES StripeProducts(StripeProductId)
);
CREATE INDEX IX_StripePrices_ProductId ON StripePrices(ProductId);

-- Subscriptions Table
CREATE TABLE Subscriptions (
    SubscriptionId NVARCHAR(100) PRIMARY KEY,
    CustomerId NVARCHAR(100),
    PriceId NVARCHAR(100),
    Status NVARCHAR(50),
    CurrentPeriodStart DATETIME2,
    CurrentPeriodEnd DATETIME2,
    CancelAtPeriodEnd BIT DEFAULT 0,
    CreatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Subscriptions_Customers FOREIGN KEY (CustomerId) REFERENCES StripeCustomers(StripeCustomerId),
    CONSTRAINT FK_Subscriptions_Prices FOREIGN KEY (PriceId) REFERENCES StripePrices(StripePriceId)
);
CREATE INDEX IX_Subscriptions_Status ON Subscriptions(Status);
CREATE INDEX IX_Subscriptions_CurrentPeriodEnd ON Subscriptions(CurrentPeriodEnd);

-- Invoices Table
CREATE TABLE Invoices (
    InvoiceId NVARCHAR(100) PRIMARY KEY,
    SubscriptionId NVARCHAR(100),
    AmountDue BIGINT,
    AmountPaid BIGINT,
    Currency NVARCHAR(10),
    Status NVARCHAR(50),
    InvoiceDate DATETIME2,
    PaidDate DATETIME2,
    CONSTRAINT FK_Invoices_Subscriptions FOREIGN KEY (SubscriptionId) REFERENCES Subscriptions(SubscriptionId)
);
CREATE INDEX IX_Invoices_SubscriptionId ON Invoices(SubscriptionId);
CREATE INDEX IX_Invoices_InvoiceDate ON Invoices(InvoiceDate);

-- Payments Table
CREATE TABLE Payments (
    PaymentId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    InvoiceId NVARCHAR(100),
    StripePaymentIntentId NVARCHAR(100),
    Amount BIGINT,
    Currency NVARCHAR(10),
    PaymentDate DATETIME2 DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Payments_Invoices FOREIGN KEY (InvoiceId) REFERENCES Invoices(InvoiceId)
);
CREATE INDEX IX_Payments_InvoiceId ON Payments(InvoiceId);
CREATE INDEX IX_Payments_StripePaymentIntentId ON Payments(StripePaymentIntentId);

-- StripeEvents Table
CREATE TABLE StripeEvents (
    EventId NVARCHAR(100) PRIMARY KEY,
    Type NVARCHAR(200),
    Payload NVARCHAR(MAX),
    ReceivedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    Processed BIT DEFAULT 0
);
CREATE INDEX IX_StripeEvents_Type ON StripeEvents(Type);
CREATE INDEX IX_StripeEvents_Processed ON StripeEvents(Processed);

-- AnalyticsDaily Table
CREATE TABLE AnalyticsDaily (
    AnalyticsId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    OrganizationId UNIQUEIDENTIFIER NOT NULL,
    Date DATE NOT NULL,
    NewSubscriptions INT DEFAULT 0,
    CanceledSubscriptions INT DEFAULT 0,
    MRR BIGINT DEFAULT 0,
    ARR BIGINT DEFAULT 0,
    Revenue BIGINT DEFAULT 0,
    ChurnRate DECIMAL(5,2),
    CONSTRAINT FK_Analytics_Organizations FOREIGN KEY (OrganizationId) REFERENCES Organizations(OrganizationId),
    CONSTRAINT UQ_Analytics_OrgDate UNIQUE (OrganizationId, Date)
);

-- Note: The schema aligns with the EF Core DbContext entities created for the SaaS application.

-- SaaSPlans Table
CREATE TABLE SaaSPlans (
    PlanId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Name NVARCHAR(100) NOT NULL,
    StripePriceId NVARCHAR(100) NULL,
    PriceMonthly DECIMAL(10,2) NOT NULL,
    MaxStripeAccounts INT NOT NULL,
    MaxUsers INT NOT NULL,
    AnalyticsHistoryDays INT NOT NULL,
    CreatedAt DATETIME2 DEFAULT SYSUTCDATETIME()
);
CREATE UNIQUE INDEX IX_SaaSPlans_Name ON SaaSPlans(Name);

-- OrganizationSubscriptions Table
CREATE TABLE OrganizationSubscriptions (
    SubscriptionId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    OrganizationId UNIQUEIDENTIFIER NOT NULL,
    StripeSubscriptionId NVARCHAR(100),
    PlanId UNIQUEIDENTIFIER NOT NULL,
    Status NVARCHAR(50),
    StartDate DATETIME2,
    EndDate DATETIME2,
    CancelAtPeriodEnd BIT DEFAULT 0,
    CreatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_OrgSubscriptions_Organizations FOREIGN KEY (OrganizationId) REFERENCES Organizations(OrganizationId),
    CONSTRAINT FK_OrgSubscriptions_Plans FOREIGN KEY (PlanId) REFERENCES SaaSPlans(PlanId)
);
CREATE INDEX IX_OrgSubscriptions_OrganizationId ON OrganizationSubscriptions(OrganizationId);
CREATE INDEX IX_OrgSubscriptions_Status ON OrganizationSubscriptions(Status);

-- UsageMetrics Table
CREATE TABLE UsageMetrics (
    UsageId UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    OrganizationId UNIQUEIDENTIFIER NOT NULL,
    MetricType NVARCHAR(100) NOT NULL,
    MetricValue INT NOT NULL,
    RecordedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_UsageMetrics_Organizations FOREIGN KEY (OrganizationId) REFERENCES Organizations(OrganizationId)
);
CREATE INDEX IX_UsageMetrics_OrganizationId ON UsageMetrics(OrganizationId);
CREATE INDEX IX_UsageMetrics_MetricType ON UsageMetrics(MetricType);
