# Nove - Luxury & Lifestyle Product Marketplace

CSC 2210 Object Oriented Programming 2, Final Project
American International University-Bangladesh (AIUB), Fall 2026-27, Section P
Supervisor: Dr. Md. Iftekharul Mobin

## Overview

Nove is a C# Windows Forms desktop marketplace for luxury and lifestyle products such as leather bags, watches, jewelry, fragrances and silk accessories. Independent brands sell through one platform. The platform owner approves brands, controls quality and earns a commission on every sale. Customers browse, filter, buy, track delivery and review products.

The application uses **.NET Framework 4.8**, **SQL Server** and **ADO.NET**, with three roles:

| Role | What they do |
|---|---|
| **Super Admin** (platform owner) | Approves brands, manages users and categories, moderates reviews, sees platform sales and commission |
| **Admin** (brand owner) | Manages own products, stock, orders, offers and earnings. Sees only own brand's data |
| **Customer** | Browses and filters products, uses the cart, checks out, gets an invoice, tracks orders, writes reviews |

## Team

| Serial | Name | Student ID | Contribution % | Main work |
|---|---|---|---|---|
| 1 | Md Khalakun Nur Chy | 25-63765-3 | 30 | TODO: write main work |
| 2 | Sabit Uzzaman | 25-63865-3 | 30 | Database design (9 tables, constraints, seed data) and SQL queries |
| 3 | Nafiza Tababsum Mim | 25-63866-3 | 20 | TODO: write main work |
| 4 | Mahjabin Alam | 25-63763-3 | 20 | TODO: write main work |

## Key Features

### Common (all users)
- Sign up as a Customer, or as a brand owner (the brand waits for Super Admin approval).
- Log in with email and password. The dashboard of the user's role opens.
- Search and filter in every list. Profile page with password change. Logout.

### Super Admin
- Approve, reject or suspend brands. A suspended brand's products disappear from the store.
- All users list with search, filter, and activate / deactivate.
- Platform dashboard: total orders, revenue, commission, and a monthly revenue chart.
- Sales and commission report for a date range, with CSV export.
- Low-rated brand report (average rating below 2.5).
- Manage product categories (a category in use cannot be deleted).
- Moderate reviews: filter by brand or rating and delete abusive or fake reviews.

### Admin (brand owner)
- Product management: add, view, update, delete and search own products.
- Inventory: units sold and left, with a **low-stock alert** when stock falls below the minimum.
- Sales and earnings: who bought what, price, total, commission and net earnings.
- Discount offers with a percentage and start and end dates.
- Manage orders: update the delivery status of own items (Processing, Shipped, Delivered).
- Read reviews and ratings of own products (read-only).

### Customer
- Browse and keyword search. Filter by category, brand, price range, minimum rating, and "Offers only".
- Product details with reviews and the discounted price when an offer is active.
- Cart: add, change quantity, remove.
- Checkout with Cash on Delivery, bKash or Card, then a printable invoice. (Payment is recorded in the database, not processed by a real gateway.)
- Order history with the delivery status of each item.
- Rate (1 to 5) and review an item once it is Delivered.

## Tools and Technologies

| Part | Technology |
|---|---|
| Language | C# |
| UI | Windows Forms (.NET Framework 4.8) |
| Database | Microsoft SQL Server (Express / LocalDB), T-SQL |
| Data access | ADO.NET (`SqlConnection`, `SqlCommand`, parameterized queries) |
| IDE | Visual Studio 2019 / 2022 |
| Diagrams | draw.io |
| Version control | Git and GitHub |

## How the Application is Organized

```mermaid
flowchart LR
    A[Forms and Pages] --> B[Services]
    B --> C[Repositories]
    C --> D[(SQL Server)]
    A --> E[Models]
    B --> E
    C --> E
```

| Layer | Folder | Job |
|---|---|---|
| UI | `src/Forms` | Login, sign up, one shell per role, and a page (user control) for each screen |
| Services | `src/Services` | Business rules: authentication, cart, checkout transaction, offer-aware pricing |
| Repositories | `src/Repositories` | All SQL for one table or feature each |
| Data access | `src/DataAccess` | The database connection |
| Models | `src/Models` | `User` and its subclasses, `Product`, `Order`, `Shop`, ... |
| Helpers | `src/Helpers` | Password hashing, validation, theme, CSV export |

### OOP used in the project

| Concept | Where |
|---|---|
| Abstraction / abstract classes | `User`, `PaymentMethod`, `BaseRepository`, `PageControl`, `RoleShellForm` |
| Inheritance | `SuperAdmin`, `BrandOwner`, `Customer` extend `User`; each role shell extends `RoleShellForm`; each screen extends `PageControl` |
| Polymorphism | Payment: `CashOnDeliveryPayment`, `BkashPayment`, `CardPayment` override `PaymentMethod`; the role decides which shell opens |
| Interfaces | `IRepository`, `IPricingPolicy` (implemented by `OfferAwarePricing`), `IPasswordHasher` |
| Encapsulation | Model classes with validated properties |

A longer explanation is in [`docs/oop-explanation.md`](docs/oop-explanation.md).

## Database

The database `Nove` has **9 tables**: `Users`, `Shops`, `Categories`, `Products`, `Cart`, `Orders`, `OrderItems`, `Reviews`, `Offers`.

![SQL schema diagram](docs/diagrams/sql-schema-diagram.png)

The editable source is [`docs/diagrams/sql-schema-diagram.drawio`](docs/diagrams/sql-schema-diagram.drawio).

| Table | Purpose |
|---|---|
| Users | Every account and its role (`SuperAdmin`, `Admin`, `Customer`), with status `Active` or `Inactive` |
| Shops | The brand of each Admin. Status `Pending`, `Approved`, `Rejected` or `Suspended`, and its commission rate |
| Categories | Product categories |
| Products | Items sold by a shop, with price, stock and minimum stock |
| Cart | Items a customer added before checkout |
| Orders | One row per checkout. Payment method and total. Order numbers start at 1001 |
| OrderItems | Each product in an order, with the unit price at purchase time, the commission, and its own delivery status |
| Reviews | Rating (1 to 5) and comment of a customer on a product |
| Offers | Percentage discounts of a shop on a product, with a date range |

### Design decisions
- **Status per order item.** One order can contain items from several brands, and each brand ships its own items, so the delivery status is stored in `OrderItems`.
- **Price and commission are locked at purchase.** `OrderItems` stores the unit price and the commission amount, so old orders never change when a price or rate changes later.
- **Data isolation.** Every Admin query is filtered by the logged-in user's `ShopId`.
- **Integrity rules in the database.** Primary and foreign keys, `UNIQUE`, `NOT NULL`, `DEFAULT`, `IDENTITY`, and `CHECK` constraints (for example `Price > 0`, `Stock >= 0`, `Rating BETWEEN 1 AND 5`, and a valid date range for offers).

### SQL queries

`database/02-demo-queries.sql` holds the feature queries, grouped by screen: login, filters and search, cart, the checkout transaction, shop earnings, low-stock alert, reviews, brand moderation, offers, order history, user and category management, and the dashboard chart. Each query has a comment above it. It uses `JOIN`, `GROUP BY`, `HAVING`, `SUM`, `AVG` and `COUNT`, and runs inside a transaction that is rolled back, so it never changes your data.

Example: which brands have a low average rating (Super Admin report)?

```sql
SELECT s.ShopId, s.ShopName, COUNT(r.ReviewId) AS ReviewCount,
       CAST(AVG(CAST(r.Rating AS DECIMAL(3,2))) AS DECIMAL(3,2)) AS AvgRating
FROM Shops s
JOIN Products p ON p.ShopId = s.ShopId
JOIN Reviews r  ON r.ProductId = p.ProductId
GROUP BY s.ShopId, s.ShopName
HAVING AVG(CAST(r.Rating AS DECIMAL(3,2))) < 2.5;
```

## Screenshots

### Sign in and Super Admin

| Login | Sign up |
|---|---|
| ![Login](docs/screenshots/01-login.png) | ![Sign up](docs/screenshots/02-signup.png) |

| Super Admin dashboard | Manage brands |
|---|---|
| ![Super Admin dashboard](docs/screenshots/03-superadmin-dashboard.png) | ![Manage brands](docs/screenshots/04-manage-brands.png) |

| Sales and commission report | Moderate reviews |
|---|---|
| ![Sales report](docs/screenshots/05-sales-report.png) | ![Moderate reviews](docs/screenshots/06-moderate-reviews.png) |

| All users | Manage categories |
|---|---|
| ![All users](docs/screenshots/19-all-users.png) | ![Manage categories](docs/screenshots/20-manage-categories.png) |

### Admin (brand owner)

| Admin dashboard | Product management |
|---|---|
| ![Admin dashboard](docs/screenshots/07-admin-dashboard.png) | ![Product management](docs/screenshots/08-product-management.png) |

| Inventory and low-stock alert | Manage orders |
|---|---|
| ![Inventory](docs/screenshots/09-inventory.png) | ![Manage orders](docs/screenshots/10-manage-orders.png) |

| Manage offers | Sales and earnings |
|---|---|
| ![Manage offers](docs/screenshots/11-manage-offers.png) | ![Sales and earnings](docs/screenshots/12-sales-earnings.png) |

| Product reviews | My profile |
|---|---|
| ![Product reviews](docs/screenshots/22-admin-product-reviews.png) | ![Admin profile](docs/screenshots/23-admin-my-profiles.png) |

### Customer

| Browse and filter | Product details |
|---|---|
| ![Browse](docs/screenshots/13-browse.png) | ![Product details](docs/screenshots/14-product-details.png) |

| Cart | Checkout and payment |
|---|---|
| ![Cart](docs/screenshots/15-cart.png) | ![Checkout](docs/screenshots/16-checkout.png) |

| Invoice | Order history |
|---|---|
| ![Invoice](docs/screenshots/17-invoice.png) | ![Order history](docs/screenshots/18-order-history.png) |

| My profile |
|---|
| ![Customer profile](docs/screenshots/21-customer-my-profile.png) |

## User Flow

1. **Brand owner:** signs up, waits as *Pending*, the Super Admin approves, the owner logs in and adds products and offers.
2. **Customer:** signs up, browses and filters, adds to the cart, checks out and pays, and receives an invoice.
3. **Delivery:** the brand owner moves each item from Processing to Shipped to Delivered. The customer sees the status in order history.
4. **Review:** after delivery the customer rates the product. The Super Admin watches low-rated brands and removes abusive reviews.

## Security

- Passwords are stored only as **SHA-256 hashes**. No plain text password is saved.
- Every SQL command uses **parameters**, so user input is never joined into SQL text.
- Role checks decide which shell opens, and brand owners can read and change only their own shop's data.

## Limitations

- Payment is recorded in the database. There is no real payment gateway.
- Password hashes are not salted (a known weakness of plain SHA-256).
- There is no wishlist, order cancellation or dispute workflow.

## Setup and Run

### Prerequisites
- Visual Studio 2019 or 2022 with the **.NET desktop development** workload
- SQL Server (Express or LocalDB) and SQL Server Management Studio (SSMS)

### Steps
1. **Clone the repository**
   ```bash
   git clone https://github.com/tayef436/nove-luxury-marketplace.git
   ```
2. **Create the database.** Open SSMS, connect to your server and run `database/01-schema-and-seed.sql`. It creates the database `Nove`, the 9 tables and sample data. It can be run again to reset everything.
3. **Set your server name.** Open `src/App.config`, **line 11**, and change only the `Server=` value, for example:
   ```xml
   connectionString="Server=.\SQLEXPRESS;Database=Nove;Integrated Security=True;Connect Timeout=8;"
   ```
   Windows authentication is used, so no password is stored in the code.
4. **Build and run.** Open `src/Nove.sln` in Visual Studio, build the solution and press **F5**.

### Test accounts

| Role | Email | Password |
|---|---|---|
| Super Admin | superadmin@nove.com | Admin@123 |
| Admin (brand owner) | aurelle@nove.com | Pass@123 |
| Admin (brand owner) | veloura@nove.com | Pass@123 |
| Customer | nadia.rahman@mail.com | Cust@123 |
| Customer | zara.rahman@mail.com | Cust@123 |

To see data isolation, log in as the two different Admins and compare their products and orders.

## Project Report

The full report (case study, database design, SQL queries, UI screenshots, work distribution) is in [`docs/Project_Report.pdf`](docs/Project_Report.pdf).

## Project Structure

```
nove-luxury-marketplace/
├── README.md
├── database/
│   ├── 01-schema-and-seed.sql     tables, constraints and sample data
│   └── 02-demo-queries.sql        feature queries
├── docs/
│   ├── Project_Report.pdf
│   ├── oop-explanation.md
│   ├── diagrams/                  UI navigation and SQL schema
│   └── screenshots/               application screenshots
└── src/
    ├── Nove.sln, Nove.csproj, App.config, Program.cs
    ├── AbstractClasses/           PaymentMethod, BaseRepository, PageControl, RoleShellForm
    ├── Interfaces/                IRepository, IPricingPolicy, IPasswordHasher
    ├── Models/                    User, SuperAdmin, BrandOwner, Customer, Product, Order, ...
    ├── DataAccess/                database connection
    ├── Repositories/              one repository per feature
    ├── Services/                  AuthService, CartService, CheckoutService, pricing
    ├── Helpers/                   password hashing, validation, theme, CSV export
    ├── Controls/                  custom controls (button, grid, KPI card, charts)
    └── Forms/                     Auth, SuperAdmin, Admin, Customer, Dialogs, Shared
```
