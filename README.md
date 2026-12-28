# FitZone

Gym & Sports Training Management System built with ASP.NET Core MVC, .NET MAUI and Microsoft SQL Server.

BIE33103 DotNet Programming — Group 6, Section 2.

## Features

- Member and membership plan management
- Trainer and training class management
- Class bookings and attendance tracking
- Dashboard and mobile access through a Web API

## Project structure

- `FitZone.Web/` — ASP.NET Core MVC application and Web API
- `FitZone.Mobile/` — .NET MAUI application
- `Database/` — SQL Server database creation script
- `FitZone.sln` — Visual Studio solution

## Setup

1. Install .NET 10 SDK, Visual Studio with ASP.NET and MAUI workloads, and SQL Server Express or LocalDB.
2. Open `FitZone.sln` and configure the connection string in `FitZone.Web/appsettings.json`.
3. Create the database using `Update-Database` in Visual Studio with FitZone.Web selected, or run `Database/FitZoneDb.sql` on a fresh database.
4. Start FitZone.Web using the HTTP profile (`http://localhost:5201`).
5. With the API running, start FitZone.Mobile on an Android emulator or supported desktop target.

## Development notes

This is an educational prototype. Use sample data only and review security and access control before production deployment. Disable demo seeding in production.
