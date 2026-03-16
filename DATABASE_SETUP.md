# Stripe Analytics Database Setup Guide

This guide explains how to initialize and run the SQL Server database schema and EF Core migrations for the Stripe Analytics SaaS project.

## Prerequisites
- SQL Server LocalDB or SQL Server Express running at `localhost\SQLEXPRESS`.
- .NET 8.0 SDK (or later).
- EF Core CLI (`dotnet tool install --global dotnet-ef`).

## Connecting to the Database
The default connection string used in this application targets `localhost\SQLEXPRESS`:
```
Server=localhost\SQLEXPRESS;Database=StripeAnalyticsDb;Trusted_Connection=True;TrustServerCertificate=True;
```
If you need to change this, update the `ConnectionStrings:DefaultConnection` entry in `appsettings.json` and `appsettings.Development.json` inside the `src/StripeAnalytics.Api` folder.

## Database Initialization Methods

There are two primary ways to initialize the database: 

### Option 1: Automatic Migration (Recommended for Development)
The API backend is configured to automatically apply pending database migrations upon startup.

1. Navigate to the API folder:
```bash
cd src/StripeAnalytics.Api
```

2. Run the application:
```bash
dotnet run
```
The `DatabaseSeedService` will automatically detect if the database does not exist, create it, and run the complete EF Core migration to populate the schema, initial tables, boolean checks, DATETIME2 defaults (such as `SYSUTCDATETIME()`), and primary key UUID policies. It also automatically inserts the foundational seed data for the SaaS Plans (Free, Pro, Business, Enterprise).

### Option 2: SQL Initialization Script (Recommended for Production & CI/CD deployments)
An idempotent SQL script (`DatabaseInitialization.sql`) has been generated containing the complete schema definition.

1. Locate the `DatabaseInitialization.sql` file in the project's root folder.
2. Open SQL Server Management Studio (SSMS) or Azure Data Studio.
3. Connect to your SQL Server instance (`localhost\SQLEXPRESS`).
4. Execute the entire script.

The script ensures:
- The database `StripeAnalyticsDb` is created if it does not already exist.
- It safely creates all tables without recreation risk if previously initialized.
- Setup default constraints appropriately.

## API Health Check Endpoint
To verify if your database is running and verify pending EF migrations, hit the new health endpoint:
```http
GET /api/system/database-health
```
This checks connection validity and reports total applied migrations.
