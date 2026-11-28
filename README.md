# Gold ERP

A web-based ERP for a gold buying & selling business, built with **ASP.NET Core MVC (.NET 6)** and **SQL Server**.

**🔗 Live demo: https://golderp-35b4.onrender.com**

The demo runs on Render's free tier, so the first load after a quiet period can take 30–50 seconds while the server wakes up. It uses sample data that resets on restart, so feel free to add, edit and delete records.

> **Demo project.** The business name *Aurum Gold Traders*, the GSTIN/PAN, the addresses and every customer in the seed data are fictional.

## Features

- **Dashboard**: purchase and sale totals, monthly charts, metal inventory and recent activity
- **Purchases (Buy)**: multi-article entries (gold/silver, karat, purity, gross/dust/net weight), webcam capture for the customer photo, ID proof, jewellery and signature, payment details, and a printable **Purchase Receipt**
- **Sales**: multi-article sales with CGST+SGST or IGST, a live invoice preview and WhatsApp share
- **Tax Invoices**: Tally-style printable GST invoices generated from sales
- **Two branches** with separate number series (`G-BUY-0001` / `GB-BUY-0001`, etc.)
- **Reports**: purchase and sale reports with date filters and CSV / Excel (.xlsx) export
- **User management**: staff accounts and a per-record "Created By" filter
- **Notifications**: optional email (SMTP) and WhatsApp (Twilio) sale receipts with a message log

## Tech stack

ASP.NET Core MVC · Razor views · ADO.NET with stored procedures · SQL Server · Bootstrap · Chart.js · ClosedXML

## Getting started

### Quick start: demo mode (no database)

`appsettings.json` ships with `"DemoMode": true`. In this mode the app runs on built-in fictional sample data held in memory. Everything works (create, edit, delete, print and export), and the data resets when the app restarts.

```bash
cd GoldAppV2_CLEAN
dotnet run
```

Or with Docker:

```bash
docker build -t golderp .
docker run -p 8080:8080 golderp
```

The repo includes a `render.yaml`, so it can be deployed for free on [Render](https://render.com) as a Docker web service.

### Full mode (SQL Server)

Set `"DemoMode": false`, then:

1. **Create the database.** Run these scripts in order against SQL Server, LocalDB or SQL Express:
   ```
   Database/01_Schema.sql
   Database/02_Patch_CreatedByFilter.sql
   Database/03_Patch_InvoiceIGST.sql
   Database/04_Patch_ReuseDeletedSaleIds.sql
   Database/05_SeedData.sql        <- fictional demo data
   ```
2. **Set the connection string** in `GoldAppV2_CLEAN/appsettings.json`. The default points to `(localdb)\MSSQLLocalDB`, database `GoldERP`.
3. **Run the app:**
   ```bash
   cd GoldAppV2_CLEAN
   dotnet run
   ```
   There is no login screen. The app signs you in as a demo admin automatically.

Email/WhatsApp sending stays off until you put real credentials in `MessageSettings`.

## Project structure

```
GoldAppV2_CLEAN/
  Controllers/AllControllers.cs   MVC controllers (Home, Buy, Sale, Invoice, Report, User…)
  infrastructure/                 Repository (ADO.NET), image storage, messaging
  Models/Models.cs                View models / entities
  Views/                          Razor views
  wwwroot/                        Static assets
Database/                         Schema, patches and seed data
```
