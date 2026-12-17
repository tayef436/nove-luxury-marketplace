# Nove - Luxury \& Lifestyle Product Marketplace

CSC2210 OOP2 Final Project, AIUB, Fall 2026-27, Section P
Supervisor: Dr. Md. Iftekharul Mobin

A C# Windows Forms desktop marketplace (.NET Framework 4.8) with SQL Server and ADO.NET.
Three roles: **Super Admin** (approves brands, platform reports), **Admin / brand owner** (products, stock, orders, offers, earnings) and **Customer** (browse, cart, checkout, invoice, reviews).

## Team

|Serial|Name|Student ID|Contribution %|Main work|
|-|-|-|-|-|
|1|Md Khalakun Nur Chy|25-63765-3|30|TODO|
|2|Sabit Uzzaman|25-63865-3|30|TODO|
|3|Nafiza Tababsum Mim|25-63866-3|20|TODO|
|4|Mahjabin Alam|25-63763-3|20|TODO|

## Diagrams

* UI navigation: `docs/diagrams/ui-navigation-mockups.drawio` (add an exported PNG as `docs/diagrams/ui-navigation.png`)
* SQL schema: `docs/diagrams/sql-schema-diagram.drawio` (add an exported PNG as `docs/diagrams/sql-schema.png`)

!\[UI navigation](docs/diagrams/ui-navigation.png)
!\[SQL schema](docs/diagrams/sql-schema.png)

## Screenshots

TODO: add at least 12 PNG files to `docs/screenshots/` and list them here, for example:

!\[Login](docs/screenshots/login.png)

## Report

`docs/Project\_Report.pdf`

## Run it

1. Open SQL Server Management Studio, connect to your instance and run `database/01-schema-and-seed.sql` (creates database `Nove`, 9 tables and sample data; it can be re-run to reset).
2. Open `src/App.config`, **line 11**, and change only the `Server=` value to your SQL Server instance, for example `Server=.\\SQLEXPRESS`.
3. Open `src/Nove.sln` in Visual Studio 2019 or 2022 (.NET desktop development workload), build, and press F5.

`database/02-demo-queries.sql` holds the feature queries (JOIN, GROUP BY, HAVING, SUM/AVG/COUNT). It runs inside a rolled-back transaction.

## Test accounts

|Role|Email|Password|
|-|-|-|
|Super Admin|superadmin@nove.com|Admin@123|
|Admin (shop owner)|aurelle@nove.com|Pass@123|
|Admin (shop owner)|veloura@nove.com|Pass@123|
|Customer|nadia.rahman@mail.com|Cust@123|
|Customer|zara.rahman@mail.com|Cust@123|

## Project structure

```
src/        Visual Studio solution (Nove.sln), source code, App.config
database/   SQL schema, seed data and demo queries
docs/       report, diagrams, screenshots, OOP explanation
```

OOP is explained in `docs/oop-explanation.md`.

