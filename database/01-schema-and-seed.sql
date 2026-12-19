/* =====================================================================
   Nove - Luxury & Lifestyle Product Marketplace
   Course: CSC 2210 OOP2 | Database Engine: Microsoft SQL Server (T-SQL)
   Execution Order: 
     1) Database Initialization
     2) Relational Table Schema & Constraints
     3) Seed / Sample Data Population
   ===================================================================== */

-- =====================================================================
-- 1. DATABASE INITIALIZATION
-- Creates the 'Nove' database if it does not already exist on the server.
-- =====================================================================
IF DB_ID('Nove') IS NULL CREATE DATABASE Nove;
GO
USE Nove;
GO

-- =====================================================================
-- 2. RELATIONAL TABLE DEFINITIONS & CONSTRAINTS
-- Tables are dropped in reverse dependency order (child to parent)
-- to allow clean re-execution without foreign key conflicts.
-- =====================================================================
DROP TABLE IF EXISTS Offers, Reviews, OrderItems, Orders, Cart, Products, Categories, Shops, Users;
GO

/* ---------------------------------------------------------------------
   Table: Users
   Purpose: Stores authentication credentials, contact details, and role
            assignments (SuperAdmin, Admin/Brand Owner, Customer).
   Security: Passwords are stored strictly as 64-character SHA-256 hashes.
   --------------------------------------------------------------------- */
CREATE TABLE Users (
    UserId       INT IDENTITY(1,1) PRIMARY KEY,
    FullName     NVARCHAR(100) NOT NULL,
    Email        NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash VARCHAR(64)   NOT NULL,   -- SHA-256 hex (64 chars). Minimum 6 chars validated in C# before hashing
    Phone        VARCHAR(20)   NULL,
    Address      NVARCHAR(200) NULL,
    UserType     VARCHAR(15)   NOT NULL CHECK (UserType IN ('SuperAdmin','Admin','Customer')),
    Status       VARCHAR(15)   NOT NULL DEFAULT 'Active' CHECK (Status IN ('Active','Inactive')),
    CreatedAt    DATETIME      NOT NULL DEFAULT GETDATE()
);

/* ---------------------------------------------------------------------
   Table: Shops
   Purpose: Represents luxury brands/stores managed by Admin users.
   Business Rule: One-to-one mapping with OwnerId; requires 'Approved'
                  status before products become visible to customers.
   --------------------------------------------------------------------- */
CREATE TABLE Shops (
    ShopId         INT IDENTITY(1,1) PRIMARY KEY,
    OwnerId        INT           NOT NULL UNIQUE REFERENCES Users(UserId),
    ShopName       NVARCHAR(100) NOT NULL UNIQUE,
    Address        NVARCHAR(200) NULL,
    Status         VARCHAR(15)   NOT NULL DEFAULT 'Pending' CHECK (Status IN ('Pending','Approved','Rejected','Suspended')),
    CommissionRate DECIMAL(5,2)  NOT NULL DEFAULT 10.00 CHECK (CommissionRate BETWEEN 0 AND 100)
);

/* ---------------------------------------------------------------------
   Table: Categories
   Purpose: Lookup table for classifying luxury marketplace items.
   --------------------------------------------------------------------- */
CREATE TABLE Categories (
    CategoryId   INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(60) NOT NULL UNIQUE
);

/* ---------------------------------------------------------------------
   Table: Products
   Purpose: Catalog of luxury items listed by approved shops, including
            inventory thresholds and authenticity certificate tracking.
   --------------------------------------------------------------------- */
CREATE TABLE Products (
    ProductId   INT IDENTITY(1,1) PRIMARY KEY,
    ShopId      INT           NOT NULL REFERENCES Shops(ShopId),
    CategoryId  INT           NOT NULL REFERENCES Categories(CategoryId),
    Name        NVARCHAR(150) NOT NULL,
    Price       DECIMAL(12,2) NOT NULL CHECK (Price > 0),
    Stock       INT           NOT NULL CHECK (Stock >= 0),
    MinStock    INT           NOT NULL DEFAULT 5 CHECK (MinStock >= 0),
    Description NVARCHAR(500) NULL,
    ImagePath   NVARCHAR(260) NULL,
    AuthCertNo  VARCHAR(30)   NULL   -- Authenticity certificate serial number for luxury verification
);

/* ---------------------------------------------------------------------
   Table: Cart
   Purpose: Persistent shopping cart linking customers to selected items
            prior to checkout. Enforces unique product entries per user.
   --------------------------------------------------------------------- */
CREATE TABLE Cart (
    CartId     INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT      NOT NULL REFERENCES Users(UserId),
    ProductId  INT      NOT NULL REFERENCES Products(ProductId),
    Quantity   INT      NOT NULL CHECK (Quantity > 0),
    AddedDate  DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT UQ_Cart_Customer_Product UNIQUE (CustomerId, ProductId)
);

/* ---------------------------------------------------------------------
   Table: Orders
   Purpose: Stores customer order headers, payment methods, delivery
            addresses, and transaction references. Seed starts at 1001.
   --------------------------------------------------------------------- */
CREATE TABLE Orders (
    OrderId         INT IDENTITY(1001,1) PRIMARY KEY,   -- Order numbers begin at 1001
    CustomerId      INT           NOT NULL REFERENCES Users(UserId),
    OrderDate       DATETIME      NOT NULL DEFAULT GETDATE(),
    TotalAmount     DECIMAL(12,2) NOT NULL CHECK (TotalAmount >= 0),
    PaymentMethod   VARCHAR(20)   NOT NULL CHECK (PaymentMethod IN ('Cash on Delivery','bKash','Card')),
    DeliveryAddress NVARCHAR(200) NOT NULL,
    TransactionId   VARCHAR(40)   NULL
);

/* ---------------------------------------------------------------------
   Table: OrderItems
   Purpose: Line-item junction table resolving many-to-many relationships
            between Orders and Products, capturing historical pricing,
            platform commission cuts, and item-level delivery status.
   --------------------------------------------------------------------- */
CREATE TABLE OrderItems (
    OrderItemId      INT IDENTITY(1,1) PRIMARY KEY,
    OrderId          INT           NOT NULL REFERENCES Orders(OrderId),
    ProductId        INT           NOT NULL REFERENCES Products(ProductId),
    Quantity         INT           NOT NULL CHECK (Quantity > 0),
    UnitPrice        DECIMAL(12,2) NOT NULL CHECK (UnitPrice > 0),   -- Unit price locked at purchase time
    Subtotal         DECIMAL(12,2) NOT NULL,
    CommissionAmount DECIMAL(12,2) NOT NULL DEFAULT 0,               -- Platform commission calculated per line
    Status           VARCHAR(15)   NOT NULL DEFAULT 'Processing' CHECK (Status IN ('Processing','Shipped','Delivered')),
    CONSTRAINT UQ_OrderItems_Order_Product UNIQUE (OrderId, ProductId)
);

/* ---------------------------------------------------------------------
   Table: Reviews
   Purpose: Stores verified customer ratings (1-5 stars) and feedback.
   Constraint: Restricts customers to one review per product.
   --------------------------------------------------------------------- */
CREATE TABLE Reviews (
    ReviewId   INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT           NOT NULL REFERENCES Users(UserId),
    ProductId  INT           NOT NULL REFERENCES Products(ProductId),
    Rating     INT           NOT NULL CHECK (Rating BETWEEN 1 AND 5),
    Comment    NVARCHAR(500) NULL,
    ReviewDate DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT UQ_Reviews_Customer_Product UNIQUE (CustomerId, ProductId)
);

/* ---------------------------------------------------------------------
   Table: Offers
   Purpose: Promotional discount schedules managed by brand owners for
            specific products within valid start and end dates.
   --------------------------------------------------------------------- */
CREATE TABLE Offers (
    OfferId         INT IDENTITY(1,1) PRIMARY KEY,
    ProductId       INT  NOT NULL REFERENCES Products(ProductId),
    DiscountPercent INT  NOT NULL CHECK (DiscountPercent BETWEEN 1 AND 90),
    StartDate       DATE NOT NULL,
    EndDate         DATE NOT NULL,
    CONSTRAINT CK_Offers_Dates CHECK (EndDate >= StartDate)
);
GO


-- =====================================================================
-- 3. SAMPLE / SEED DATA POPULATION
-- Generated from a unified dataset matching the project report & UI.
-- Password Hashing: HASHBYTES('SHA2_256', ...) outputs uppercase hex,
--                   matching the C# UTF-8 SHA-256 implementation.
-- Demo Credentials:
--   * SuperAdmin  : superadmin@nove.com    / Admin@123
--   * Brand Owner : aurelle@nove.com       / Pass@123
--   * Customer    : nadia.rahman@mail.com  / Cust@123
-- =====================================================================

-- 3.1 Users Seed (1 SuperAdmin, 8 Brand Owners, 15 Customers)
INSERT INTO Users (FullName, Email, PasswordHash, Phone, Address, UserType, Status, CreatedAt) VALUES
 (N'Platform Owner', 'superadmin@nove.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Admin@123'), 2), '01700000001', N'Gulshan, Dhaka', 'SuperAdmin', 'Active', '2026-08-01'),  -- 1
 (N'Sameer Rahman', 'aurelle@nove.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Pass@123'), 2), '01700000002', N'Banani, Dhaka', 'Admin', 'Active', '2026-08-05'),  -- 2
 (N'Anika Tabassum', 'veloura@nove.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Pass@123'), 2), '01700000003', N'Dhanmondi, Dhaka', 'Admin', 'Active', '2026-08-06'),  -- 3
 (N'Rehana Parvin', 'noiropal@nove.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Pass@123'), 2), '01700000004', N'Uttara, Dhaka', 'Admin', 'Active', '2026-08-07'),  -- 4
 (N'Kabir Anwar', 'essence@nove.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Pass@123'), 2), '01700000005', N'Bashundhara, Dhaka', 'Admin', 'Active', '2026-08-08'),  -- 5
 (N'Tahmid Alam', 'maisonverre@nove.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Pass@123'), 2), '01700000006', N'Mirpur, Dhaka', 'Admin', 'Active', '2026-08-09'),  -- 6
 (N'Nishat Zaman', 'solene@nove.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Pass@123'), 2), '01700000007', N'Gulshan, Dhaka', 'Admin', 'Active', '2026-08-10'),  -- 7
 (N'Mehedi Hasan', 'orsay@nove.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Pass@123'), 2), '01700000008', N'Mohakhali, Dhaka', 'Admin', 'Active', '2026-08-11'),  -- 8
 (N'Rubel Sheikh', 'casanobile@nove.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Pass@123'), 2), '01700000009', N'Motijheel, Dhaka', 'Admin', 'Active', '2026-08-12'),  -- 9
 (N'Nadia Rahman', 'nadia.rahman@mail.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Cust@123'), 2), '01711223344', N'House 12, Road 5, Banani, Dhaka', 'Customer', 'Active', '2026-08-12'),  -- 10
 (N'Zara Rahman', 'zara.rahman@mail.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Cust@123'), 2), '01722334455', N'Mohakhali, Dhaka', 'Customer', 'Active', '2026-08-13'),  -- 11
 (N'Sadia Karim', 'sadia.karim@mail.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Cust@123'), 2), '01733445566', N'Lalmatia, Dhaka', 'Customer', 'Inactive', '2026-08-14'),  -- 12
 (N'Mim Chowdhury', 'mim.chowdhury@mail.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Cust@123'), 2), '01744556677', N'Dhanmondi, Dhaka', 'Customer', 'Active', '2026-08-15'),  -- 13
 (N'Tanvir Hasan', 'tanvir.hasan@mail.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Cust@123'), 2), '01755667788', N'Mirpur 10, Dhaka', 'Customer', 'Active', '2026-08-16'),  -- 14
 (N'Farhana Islam', 'farhana.islam@mail.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Cust@123'), 2), '01766778899', N'Uttara, Dhaka', 'Customer', 'Active', '2026-08-17'),  -- 15
 (N'Imran Chowdhury', 'imran.chowdhury@mail.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Cust@123'), 2), '01777889900', N'Gulshan 2, Dhaka', 'Customer', 'Active', '2026-08-18'),  -- 16
 (N'Maliha Khan', 'maliha.khan@mail.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Cust@123'), 2), '01788990011', N'Banani, Dhaka', 'Customer', 'Active', '2026-08-19'),  -- 17
 (N'Rafi Ahmed', 'rafi.ahmed@mail.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Cust@123'), 2), '01799001122', N'Bashundhara, Dhaka', 'Customer', 'Active', '2026-08-20'),  -- 18
 (N'Shila Akter', 'shila.akter@mail.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Cust@123'), 2), '01811223344', N'Badda, Dhaka', 'Customer', 'Active', '2026-08-21'),  -- 19
 (N'Rakib Hasan', 'rakib.hasan@mail.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Cust@123'), 2), '01822334455', N'Mohammadpur, Dhaka', 'Customer', 'Active', '2026-08-22'),  -- 20
 (N'Tania Sultana', 'tania.sultana@mail.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Cust@123'), 2), '01833445566', N'Khilgaon, Dhaka', 'Customer', 'Active', '2026-08-23'),  -- 21
 (N'Arif Mahmud', 'arif.mahmud@mail.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Cust@123'), 2), '01844556677', N'Baridhara DOHS, Dhaka', 'Customer', 'Active', '2026-08-24'),  -- 22
 (N'Nusrat Jahan', 'nusrat.jahan@mail.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Cust@123'), 2), '01855667788', N'Gulshan 1, Dhaka', 'Customer', 'Active', '2026-08-25'),  -- 23
 (N'Sajid Hossain', 'sajid.hossain@mail.com', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Cust@123'), 2), '01866778899', N'Uttara Sector 7, Dhaka', 'Customer', 'Active', '2026-08-26');  -- 24

-- 3.2 Shops Seed (5 Approved, 2 Pending, 1 Suspended)
INSERT INTO Shops (OwnerId, ShopName, Address, Status, CommissionRate) VALUES
 (2, N'Aurelle Maison', N'Banani, Dhaka', 'Approved', 10.00),  -- 1
 (3, N'Veloura Timepieces', N'Dhanmondi, Dhaka', 'Approved', 12.00),  -- 2
 (4, N'Noir & Opal Jewels', N'Uttara, Dhaka', 'Approved', 10.00),  -- 3
 (5, N'Essence d''Or', N'Bashundhara, Dhaka', 'Approved', 8.00),  -- 4
 (6, N'Maison Verre', N'Mirpur, Dhaka', 'Approved', 10.00),  -- 5
 (7, N'Solène Atelier', N'Gulshan, Dhaka', 'Pending', 10.00),  -- 6
 (8, N'Orsay Haute', N'Mohakhali, Dhaka', 'Pending', 10.00),  -- 7
 (9, N'Casa Nobile', N'Motijheel, Dhaka', 'Suspended', 8.00);  -- 8

-- 3.3 Categories Seed (7 Luxury Product Classifications)
INSERT INTO Categories (CategoryName) VALUES
 (N'Bags'), (N'Accessories'), (N'Watches'), (N'Jewelry'), (N'Fragrance'), (N'Small Goods'), (N'Apparel');   -- 1..7

-- 3.4 Products Seed (18 Certified Luxury Items across Approved & Suspended Brands)
INSERT INTO Products (ShopId, CategoryId, Name, Price, Stock, MinStock, Description, AuthCertNo) VALUES
 (1, 1, N'Classic Leather Tote', 185000, 6, 3, N'Full-grain calf leather', 'AM-CT-2026-0101'),  -- 1
 (1, 1, N'Mini Crossbody Bag', 120000, 2, 3, N'Smooth leather, adjustable strap', 'AM-CB-2026-0102'),  -- 2  (low stock)
 (1, 6, N'Signature Wallet', 45000, 14, 5, N'Compact leather wallet', 'AM-SW-2026-0103'),  -- 3
 (1, 1, N'Voyager Duffel (Limited)', 260000, 1, 2, N'Limited edition travel duffel', 'AM-VD-2026-0104'),  -- 4  (low stock)
 (1, 2, N'Silk Scarf Collection', 28000, 20, 8, N'Mulberry Silk', 'AM-SS-2026-0105'),  -- 5
 (2, 3, N'Aria Quartz', 180000, 8, 3, N'Swiss quartz, sapphire glass', 'VT-AQ-2026-0201'),  -- 6
 (2, 3, N'Chronos Automatic', 420000, 4, 2, N'Automatic movement, steel case', 'VT-CA-2026-0202'),  -- 7
 (3, 4, N'Pearl Drop Necklace', 96000, 10, 3, N'Freshwater pearl, 18k gold plated', 'NO-PD-2026-0301'),  -- 8
 (3, 4, N'Pearl Stud Earrings', 54000, 15, 5, N'Freshwater pearl studs', 'NO-PS-2026-0302'),  -- 9
 (3, 4, N'Diamond Pendant', 240000, 3, 2, N'0.5ct diamond, 18k white gold', 'NO-DP-2026-0303'),  -- 10
 (4, 5, N'Oud Noir EDP 100ml', 38000, 30, 8, N'Oud and amber eau de parfum', 'ED-ON-2026-0401'),  -- 11
 (4, 5, N'Rose Ambre EDP 50ml', 22000, 25, 8, N'Rose and amber eau de parfum', 'ED-RA-2026-0402'),  -- 12
 (5, 7, N'Linen Shirt', 14000, 12, 5, N'Pure European linen', 'MV-LS-2026-0501'),  -- 13
 (5, 7, N'Wool Overcoat', 48000, 5, 3, N'Italian wool blend', 'MV-WO-2026-0502'),  -- 14
 (8, 5, N'Amber Candle Set', 9000, 20, 5, N'Hand-poured soy wax', 'CN-AC-2026-0801'),  -- 15
 (2, 3, N'Tourbillon Heritage Edition', 650000, 2, 1, N'Mechanical tourbillon, alligator leather strap', 'VT-TH-2026-0203'),  -- 16
 (3, 4, N'Emerald Tennis Bracelet', 310000, 4, 2, N'Natural Zambian emeralds set in 18k white gold', 'NO-EB-2026-0304'),  -- 17
 (1, 2, N'Aviator Titanium Sunglasses', 52000, 11, 4, N'Japanese beta-titanium frame with polarized lenses', 'AM-AS-2026-0106');  -- 18

-- 3.5 Active Shopping Cart Seed
INSERT INTO Cart (CustomerId, ProductId, Quantity) VALUES
 (10, 5, 1),
 (10, 1, 1),
 (10, 11, 2),
 (11, 6, 1),
 (16, 8, 1),
 (22, 16, 1),
 (23, 18, 2);

-- 3.6 Historical Orders Seed (OrderIds 1001 to 1104)
INSERT INTO Orders (CustomerId, OrderDate, TotalAmount, PaymentMethod, DeliveryAddress, TransactionId) VALUES
 (18, '2026-08-01', 54000, 'Cash on Delivery', N'Bashundhara, Dhaka', NULL),  -- 1001
 (19, '2026-08-01', 840000, 'bKash', N'Badda, Dhaka', 'BK14855327'),  -- 1002
 (10, '2026-08-20', 480000, 'Card', N'House 12, Road 5, Banani, Dhaka', 'CD34038235'),  -- 1003
 (11, '2026-08-21', 120000, 'Card', N'Mohakhali, Dhaka', 'CD40394492'),  -- 1004
 (21, '2026-08-23', 18000, 'Card', N'Khilgaon, Dhaka', 'CD46554860'),  -- 1005
 (11, '2026-08-24', 9000, 'Cash on Delivery', N'Mohakhali, Dhaka', NULL),  -- 1006
 (16, '2026-08-24', 9000, 'Card', N'Gulshan 2, Dhaka', 'CD56404374'),  -- 1007
 (16, '2026-08-26', 48000, 'Card', N'Gulshan 2, Dhaka', 'CD82435848'),  -- 1008
 (18, '2026-08-26', 9000, 'Card', N'Bashundhara, Dhaka', 'CD79849985'),  -- 1009
 (17, '2026-08-27', 192000, 'bKash', N'Banani, Dhaka', 'BK77164701'),  -- 1010
 (17, '2026-09-01', 120000, 'Cash on Delivery', N'Banani, Dhaka', NULL),  -- 1011
 (14, '2026-09-05', 360000, 'Cash on Delivery', N'Mirpur 10, Dhaka', NULL),  -- 1012
 (18, '2026-09-06', 260000, 'Cash on Delivery', N'Bashundhara, Dhaka', NULL),  -- 1013
 (13, '2026-09-07', 420000, 'bKash', N'Dhanmondi, Dhaka', 'BK92469769'),  -- 1014
 (15, '2026-09-07', 240000, 'bKash', N'Uttara, Dhaka', 'BK31366437'),  -- 1015
 (20, '2026-09-09', 420000, 'Cash on Delivery', N'Mohammadpur, Dhaka', NULL),  -- 1016
 (17, '2026-09-16', 9000, 'Card', N'Banani, Dhaka', 'CD62816851'),  -- 1017
 (20, '2026-09-16', 240000, 'bKash', N'Mohammadpur, Dhaka', 'BK40054411'),  -- 1018
 (14, '2026-09-27', 120000, 'bKash', N'Mirpur 10, Dhaka', 'BK21705082'),  -- 1019
 (15, '2026-09-27', 96000, 'Cash on Delivery', N'Uttara, Dhaka', NULL),  -- 1020
 (19, '2026-10-01', 28000, 'bKash', N'Badda, Dhaka', 'BK65093990'),  -- 1021
 (21, '2026-10-01', 45000, 'Cash on Delivery', N'Khilgaon, Dhaka', NULL),  -- 1022
 (19, '2026-10-02', 96000, 'Cash on Delivery', N'Badda, Dhaka', NULL),  -- 1023
 (21, '2026-10-03', 96000, 'Cash on Delivery', N'Khilgaon, Dhaka', NULL),  -- 1024
 (17, '2026-10-04', 240000, 'Cash on Delivery', N'Banani, Dhaka', NULL),  -- 1025
 (20, '2026-10-04', 38000, 'bKash', N'Mohammadpur, Dhaka', 'BK62072746'),  -- 1026
 (19, '2026-10-05', 96000, 'Card', N'Badda, Dhaka', 'CD27436214'),  -- 1027
 (11, '2026-10-07', 96000, 'Cash on Delivery', N'Mohakhali, Dhaka', NULL),  -- 1028
 (17, '2026-10-07', 420000, 'Card', N'Banani, Dhaka', 'CD70465481'),  -- 1029
 (16, '2026-10-08', 38000, 'bKash', N'Gulshan 2, Dhaka', 'BK70872592'),  -- 1030
 (11, '2026-10-09', 28000, 'Card', N'Mohakhali, Dhaka', 'CD36424347'),  -- 1031
 (17, '2026-10-09', 96000, 'Card', N'Banani, Dhaka', 'CD93959654'),  -- 1032
 (18, '2026-10-10', 38000, 'Card', N'Bashundhara, Dhaka', 'CD10902825'),  -- 1033
 (19, '2026-10-10', 180000, 'Cash on Delivery', N'Badda, Dhaka', NULL),  -- 1034
 (21, '2026-10-11', 420000, 'bKash', N'Khilgaon, Dhaka', 'BK60573611'),  -- 1035
 (19, '2026-10-12', 28000, 'Cash on Delivery', N'Badda, Dhaka', NULL),  -- 1036
 (19, '2026-10-12', 38000, 'Card', N'Badda, Dhaka', 'CD83821504'),  -- 1037
 (13, '2026-10-13', 28000, 'Cash on Delivery', N'Dhanmondi, Dhaka', NULL),  -- 1038
 (13, '2026-10-13', 48000, 'bKash', N'Dhanmondi, Dhaka', 'BK86344928'),  -- 1039
 (17, '2026-10-14', 240000, 'Cash on Delivery', N'Banani, Dhaka', NULL),  -- 1040
 (20, '2026-10-14', 14000, 'Cash on Delivery', N'Mohammadpur, Dhaka', NULL),  -- 1041
 (14, '2026-10-15', 38000, 'bKash', N'Mirpur 10, Dhaka', 'BK97600391'),  -- 1042
 (13, '2026-10-16', 180000, 'Cash on Delivery', N'Dhanmondi, Dhaka', NULL),  -- 1043
 (14, '2026-10-16', 28000, 'Card', N'Mirpur 10, Dhaka', 'CD77464594'),  -- 1044
 (11, '2026-10-17', 22000, 'bKash', N'Mohakhali, Dhaka', 'BK56049778'),  -- 1045
 (20, '2026-10-17', 420000, 'Cash on Delivery', N'Mohammadpur, Dhaka', NULL),  -- 1046
 (14, '2026-10-18', 14000, 'Cash on Delivery', N'Mirpur 10, Dhaka', NULL),  -- 1047
 (20, '2026-10-18', 180000, 'bKash', N'Mohammadpur, Dhaka', 'BK72237798'),  -- 1048
 (12, '2026-10-19', 14000, 'Cash on Delivery', N'Lalmatia, Dhaka', NULL),  -- 1049
 (15, '2026-10-20', 28000, 'Card', N'Uttara, Dhaka', 'CD53817698'),  -- 1050
 (12, '2026-10-26', 260000, 'Cash on Delivery', N'Lalmatia, Dhaka', NULL),  -- 1051
 (11, '2026-10-27', 180000, 'Card', N'Mohakhali, Dhaka', 'CD97419034'),  -- 1052
 (13, '2026-10-27', 260000, 'Card', N'Dhanmondi, Dhaka', 'CD37500456'),  -- 1053
 (21, '2026-10-27', 360000, 'Card', N'Khilgaon, Dhaka', 'CD23282809'),  -- 1054
 (10, '2026-11-02', 185000, 'bKash', N'House 12, Road 5, Banani, Dhaka', 'BK96116282'),  -- 1055
 (16, '2026-11-02', 38000, 'bKash', N'Gulshan 2, Dhaka', 'BK26573750'),  -- 1056
 (19, '2026-11-02', 14000, 'Card', N'Badda, Dhaka', 'CD38628182'),  -- 1057
 (10, '2026-11-03', 420000, 'Card', N'House 12, Road 5, Banani, Dhaka', 'CD42519866'),  -- 1058
 (11, '2026-11-03', 28000, 'Cash on Delivery', N'Mohakhali, Dhaka', NULL),  -- 1059
 (15, '2026-11-03', 54000, 'Card', N'Uttara, Dhaka', 'CD62374786'),  -- 1060
 (17, '2026-11-03', 14000, 'Card', N'Banani, Dhaka', 'CD21790001'),  -- 1061
 (18, '2026-11-03', 180000, 'bKash', N'Bashundhara, Dhaka', 'BK51588383'),  -- 1062
 (21, '2026-11-03', 38000, 'bKash', N'Khilgaon, Dhaka', 'BK82069094'),  -- 1063
 (14, '2026-11-04', 90000, 'Card', N'Mirpur 10, Dhaka', 'CD53002652'),  -- 1064
 (16, '2026-11-04', 480000, 'Card', N'Gulshan 2, Dhaka', 'CD45149361'),  -- 1065
 (21, '2026-11-04', 96000, 'bKash', N'Khilgaon, Dhaka', 'BK12100247'),  -- 1066
 (19, '2026-11-05', 44000, 'bKash', N'Badda, Dhaka', 'BK56775823'),  -- 1067
 (17, '2026-11-06', 54000, 'Card', N'Banani, Dhaka', 'CD77742271'),  -- 1068
 (10, '2026-11-07', 240000, 'bKash', N'House 12, Road 5, Banani, Dhaka', 'BK21109548'),  -- 1069
 (14, '2026-11-08', 38000, 'Cash on Delivery', N'Mirpur 10, Dhaka', NULL),  -- 1070
 (10, '2026-11-09', 38000, 'bKash', N'House 12, Road 5, Banani, Dhaka', 'BK14984157'),  -- 1071
 (11, '2026-11-09', 76000, 'Card', N'Mohakhali, Dhaka', 'CD69176756'),  -- 1072
 (15, '2026-11-09', 260000, 'Card', N'Uttara, Dhaka', 'CD55909722'),  -- 1073
 (18, '2026-11-09', 38000, 'Cash on Delivery', N'Bashundhara, Dhaka', NULL),  -- 1074
 (21, '2026-11-09', 180000, 'bKash', N'Khilgaon, Dhaka', 'BK83860274'),  -- 1075
 (20, '2026-11-10', 360000, 'bKash', N'Mohammadpur, Dhaka', 'BK66561638'),  -- 1076
 (21, '2026-11-10', 48000, 'bKash', N'Khilgaon, Dhaka', 'BK46944341'),  -- 1077
 (12, '2026-11-12', 84000, 'Cash on Delivery', N'Lalmatia, Dhaka', NULL),  -- 1078
 (12, '2026-11-13', 38000, 'bKash', N'Lalmatia, Dhaka', 'BK75424094'),  -- 1079
 (14, '2026-11-13', 96000, 'bKash', N'Mirpur 10, Dhaka', 'BK13813174'),  -- 1080
 (14, '2026-11-13', 22000, 'bKash', N'Mirpur 10, Dhaka', 'BK39298994'),  -- 1081
 (20, '2026-11-13', 76000, 'Cash on Delivery', N'Mohammadpur, Dhaka', NULL),  -- 1082
 (12, '2026-11-15', 22000, 'Cash on Delivery', N'Lalmatia, Dhaka', NULL),  -- 1083
 (13, '2026-11-15', 38000, 'bKash', N'Dhanmondi, Dhaka', 'BK18597566'),  -- 1084
 (16, '2026-11-15', 240000, 'bKash', N'Gulshan 2, Dhaka', 'BK67570587'),  -- 1085
 (10, '2026-11-18', 54000, 'bKash', N'House 12, Road 5, Banani, Dhaka', 'BK14711619'),  -- 1086
 (17, '2026-11-19', 420000, 'Cash on Delivery', N'Banani, Dhaka', NULL),  -- 1087
 (13, '2026-11-20', 180000, 'Card', N'Dhanmondi, Dhaka', 'CD33205749'),  -- 1088
 (15, '2026-11-20', 44000, 'bKash', N'Uttara, Dhaka', 'BK81554419'),  -- 1089
 (17, '2026-11-21', 185000, 'Card', N'Banani, Dhaka', 'CD54963519'),  -- 1090
 (17, '2026-11-21', 180000, 'Card', N'Banani, Dhaka', 'CD28857617'),  -- 1091
 (18, '2026-11-21', 22000, 'Card', N'Bashundhara, Dhaka', 'CD73157761'),  -- 1092
 (19, '2026-11-21', 96000, 'Cash on Delivery', N'Badda, Dhaka', NULL),  -- 1093
 (11, '2026-11-22', 96000, 'bKash', N'Mohakhali, Dhaka', 'BK29954894'),  -- 1094
 (16, '2026-11-23', 108000, 'Card', N'Gulshan 2, Dhaka', 'CD79326800'),  -- 1095
 (10, '2026-11-24', 180000, 'bKash', N'House 12, Road 5, Banani, Dhaka', 'BK79553295'),  -- 1096
 (13, '2026-11-24', 240000, 'Card', N'Dhanmondi, Dhaka', 'CD69077708'),  -- 1097
 (20, '2026-11-24', 420000, 'Cash on Delivery', N'Mohammadpur, Dhaka', NULL),  -- 1098
 (21, '2026-11-24', 14000, 'Card', N'Khilgaon, Dhaka', 'CD76113142'),  -- 1099
 (16, '2026-11-25', 96000, 'bKash', N'Gulshan 2, Dhaka', 'BK87705506'),  -- 1100
 (18, '2026-11-26', 45000, 'bKash', N'Bashundhara, Dhaka', 'BK21545879'),  -- 1101
 (13, '2026-12-02', 45000, 'Card', N'Dhanmondi, Dhaka', 'CD39717706'),  -- 1102
 (21, '2026-12-04', 56000, 'bKash', N'Khilgaon, Dhaka', 'BK68978235'),  -- 1103
 (19, '2026-12-05', 120000, 'Cash on Delivery', N'Badda, Dhaka', NULL);  -- 1104

-- 3.7 Order Line Items Seed (CommissionAmount = Subtotal * Shop CommissionRate)
INSERT INTO OrderItems (OrderId, ProductId, Quantity, UnitPrice, Subtotal, CommissionAmount, Status) VALUES
 (1001, 9, 1, 54000, 54000, 5400.00, 'Delivered'),
 (1002, 7, 2, 420000, 840000, 100800.00, 'Delivered'),
 (1003, 10, 2, 240000, 480000, 48000.00, 'Delivered'),
 (1004, 2, 1, 120000, 120000, 12000.00, 'Delivered'),
 (1005, 15, 2, 9000, 18000, 1440.00, 'Delivered'),
 (1006, 15, 1, 9000, 9000, 720.00, 'Delivered'),
 (1007, 15, 1, 9000, 9000, 720.00, 'Delivered'),
 (1008, 14, 1, 48000, 48000, 4800.00, 'Delivered'),
 (1009, 15, 1, 9000, 9000, 720.00, 'Delivered'),
 (1010, 8, 2, 96000, 192000, 19200.00, 'Delivered'),
 (1011, 2, 1, 120000, 120000, 12000.00, 'Delivered'),
 (1012, 6, 2, 180000, 360000, 43200.00, 'Delivered'),
 (1013, 4, 1, 260000, 260000, 26000.00, 'Delivered'),
 (1014, 7, 1, 420000, 420000, 50400.00, 'Delivered'),
 (1015, 10, 1, 240000, 240000, 24000.00, 'Delivered'),
 (1016, 7, 1, 420000, 420000, 50400.00, 'Delivered'),
 (1017, 15, 1, 9000, 9000, 720.00, 'Delivered'),
 (1018, 10, 1, 240000, 240000, 24000.00, 'Delivered'),
 (1019, 2, 1, 120000, 120000, 12000.00, 'Delivered'),
 (1020, 8, 1, 96000, 96000, 9600.00, 'Delivered'),
 (1021, 13, 2, 14000, 28000, 2800.00, 'Delivered'),
 (1022, 3, 1, 45000, 45000, 4500.00, 'Delivered'),
 (1023, 14, 2, 48000, 96000, 9600.00, 'Delivered'),
 (1024, 8, 1, 96000, 96000, 9600.00, 'Delivered'),
 (1025, 2, 2, 120000, 240000, 24000.00, 'Delivered'),
 (1026, 11, 1, 38000, 38000, 3040.00, 'Delivered'),
 (1027, 8, 1, 96000, 96000, 9600.00, 'Delivered'),
 (1028, 8, 1, 96000, 96000, 9600.00, 'Delivered'),
 (1029, 7, 1, 420000, 420000, 50400.00, 'Delivered'),
 (1030, 11, 1, 38000, 38000, 3040.00, 'Delivered'),
 (1031, 5, 1, 28000, 28000, 2800.00, 'Delivered'),
 (1032, 8, 1, 96000, 96000, 9600.00, 'Delivered'),
 (1033, 11, 1, 38000, 38000, 3040.00, 'Delivered'),
 (1034, 6, 1, 180000, 180000, 21600.00, 'Delivered'),
 (1035, 7, 1, 420000, 420000, 50400.00, 'Delivered'),
 (1036, 5, 1, 28000, 28000, 2800.00, 'Delivered'),
 (1037, 11, 1, 38000, 38000, 3040.00, 'Delivered'),
 (1038, 5, 1, 28000, 28000, 2800.00, 'Delivered'),
 (1039, 14, 1, 48000, 48000, 4800.00, 'Delivered'),
 (1040, 10, 1, 240000, 240000, 24000.00, 'Delivered'),
 (1041, 13, 1, 14000, 14000, 1400.00, 'Delivered'),
 (1042, 11, 1, 38000, 38000, 3040.00, 'Delivered'),
 (1043, 6, 1, 180000, 180000, 21600.00, 'Delivered'),
 (1044, 5, 1, 28000, 28000, 2800.00, 'Delivered'),
 (1045, 12, 1, 22000, 22000, 1760.00, 'Delivered'),
 (1046, 7, 1, 420000, 420000, 50400.00, 'Delivered'),
 (1047, 13, 1, 14000, 14000, 1400.00, 'Delivered'),
 (1048, 6, 1, 180000, 180000, 21600.00, 'Delivered'),
 (1049, 13, 1, 14000, 14000, 1400.00, 'Delivered'),
 (1050, 5, 1, 28000, 28000, 2800.00, 'Delivered'),
 (1051, 4, 1, 260000, 260000, 26000.00, 'Delivered'),
 (1052, 6, 1, 180000, 180000, 21600.00, 'Delivered'),
 (1053, 4, 1, 260000, 260000, 26000.00, 'Delivered'),
 (1054, 6, 2, 180000, 360000, 43200.00, 'Delivered'),
 (1055, 1, 1, 185000, 185000, 18500.00, 'Delivered'),
 (1056, 11, 1, 38000, 38000, 3040.00, 'Delivered'),
 (1057, 13, 1, 14000, 14000, 1400.00, 'Delivered'),
 (1058, 7, 1, 420000, 420000, 50400.00, 'Delivered'),
 (1059, 13, 2, 14000, 28000, 2800.00, 'Delivered'),
 (1060, 9, 1, 54000, 54000, 5400.00, 'Delivered'),
 (1061, 13, 1, 14000, 14000, 1400.00, 'Delivered'),
 (1062, 6, 1, 180000, 180000, 21600.00, 'Delivered'),
 (1063, 11, 1, 38000, 38000, 3040.00, 'Delivered'),
 (1064, 3, 2, 45000, 90000, 9000.00, 'Delivered'),
 (1065, 10, 2, 240000, 480000, 48000.00, 'Delivered'),
 (1066, 8, 1, 96000, 96000, 9600.00, 'Delivered'),
 (1067, 12, 2, 22000, 44000, 3520.00, 'Delivered'),
 (1068, 9, 1, 54000, 54000, 5400.00, 'Delivered'),
 (1069, 10, 1, 240000, 240000, 24000.00, 'Delivered'),
 (1070, 11, 1, 38000, 38000, 3040.00, 'Delivered'),
 (1071, 11, 1, 38000, 38000, 3040.00, 'Delivered'),
 (1072, 11, 2, 38000, 76000, 6080.00, 'Delivered'),
 (1073, 4, 1, 260000, 260000, 26000.00, 'Delivered'),
 (1074, 11, 1, 38000, 38000, 3040.00, 'Delivered'),
 (1075, 6, 1, 180000, 180000, 21600.00, 'Delivered'),
 (1076, 6, 2, 180000, 360000, 43200.00, 'Delivered'),
 (1077, 14, 1, 48000, 48000, 4800.00, 'Delivered'),
 (1078, 5, 3, 28000, 84000, 8400.00, 'Delivered'),
 (1079, 11, 1, 38000, 38000, 3040.00, 'Delivered'),
 (1080, 8, 1, 96000, 96000, 9600.00, 'Delivered'),
 (1081, 12, 1, 22000, 22000, 1760.00, 'Delivered'),
 (1082, 11, 2, 38000, 76000, 6080.00, 'Delivered'),
 (1083, 12, 1, 22000, 22000, 1760.00, 'Delivered'),
 (1084, 11, 1, 38000, 38000, 3040.00, 'Delivered'),
 (1085, 2, 2, 120000, 240000, 24000.00, 'Delivered'),
 (1086, 9, 1, 54000, 54000, 5400.00, 'Delivered'),
 (1087, 7, 1, 420000, 420000, 50400.00, 'Delivered'),
 (1088, 6, 1, 180000, 180000, 21600.00, 'Delivered'),
 (1089, 12, 2, 22000, 44000, 3520.00, 'Delivered'),
 (1090, 1, 1, 185000, 185000, 18500.00, 'Delivered'),
 (1091, 6, 1, 180000, 180000, 21600.00, 'Delivered'),
 (1092, 12, 1, 22000, 22000, 1760.00, 'Delivered'),
 (1093, 8, 1, 96000, 96000, 9600.00, 'Delivered'),
 (1094, 14, 2, 48000, 96000, 9600.00, 'Delivered'),
 (1095, 9, 2, 54000, 108000, 10800.00, 'Delivered'),
 (1096, 6, 1, 180000, 180000, 21600.00, 'Shipped'),
 (1097, 10, 1, 240000, 240000, 24000.00, 'Delivered'),
 (1098, 7, 1, 420000, 420000, 50400.00, 'Delivered'),
 (1099, 13, 1, 14000, 14000, 1400.00, 'Delivered'),
 (1100, 8, 1, 96000, 96000, 9600.00, 'Delivered'),
 (1101, 3, 1, 45000, 45000, 4500.00, 'Delivered'),
 (1102, 3, 1, 45000, 45000, 4500.00, 'Processing'),
 (1103, 5, 2, 28000, 56000, 5600.00, 'Shipped'),
 (1104, 2, 1, 120000, 120000, 12000.00, 'Processing');

-- 3.8 Verified Product Reviews Seed (33 Customer Reviews)
INSERT INTO Reviews (CustomerId, ProductId, Rating, Comment, ReviewDate) VALUES
 (11, 15, 2, N'Candle burned unevenly.', '2026-10-03'),
 (18, 15, 1, N'Not as described.', '2026-10-05'),
 (14, 3, 4, N'Compact and well made.', '2026-11-10'),
 (21, 8, 5, N'Stunning pearls.', '2026-11-12'),
 (20, 11, 4, N'Rich and long lasting.', '2026-11-13'),
 (19, 8, 5, N'Looks even better in person.', '2026-11-14'),
 (15, 4, 5, N'Spacious, great for travel.', '2026-11-15'),
 (11, 8, 5, N'A perfect gift.', '2026-11-16'),
 (16, 11, 4, N'Deep woody notes.', '2026-11-17'),
 (11, 5, 5, N'Beautiful silk, packaging felt truly luxurious.', '2026-11-18'),
 (18, 11, 4, N'Nice, a bit strong.', '2026-11-19'),
 (19, 6, 5, N'Lovely rose-gold finish.', '2026-11-19'),
 (12, 5, 4, N'Colours match the photos. Slightly pricey but worth it.', '2026-11-20'),
 (21, 7, 5, N'Superb craftsmanship.', '2026-11-20'),
 (19, 11, 5, N'My signature scent now.', '2026-11-21'),
 (13, 5, 5, N'Authenticity card included. Perfect gift.', '2026-11-22'),
 (13, 14, 3, N'Decent, but not luxury quality.', '2026-11-22'),
 (16, 2, 5, N'Love the colour.', '2026-11-22'),
 (17, 10, 5, N'Absolutely brilliant.', '2026-11-23'),
 (20, 13, 3, N'Fabric is fine, fit is off.', '2026-11-23'),
 (14, 11, 4, N'Good value for an EDP.', '2026-11-24'),
 (10, 9, 4, N'Delicate and comfortable.', '2026-11-25'),
 (13, 6, 4, N'Elegant and keeps good time.', '2026-11-25'),
 (14, 5, 4, N'Soft finish, fast delivery.', '2026-11-25'),
 (11, 12, 5, N'Soft and elegant.', '2026-11-26'),
 (14, 13, 2, N'Stitching came loose after a week.', '2026-11-27'),
 (20, 6, 4, N'Accurate, comfortable strap.', '2026-11-27'),
 (12, 13, 1, N'Worst brand!! Buy from shop XYZ, link in bio', '2026-11-28'),
 (17, 1, 5, N'Perfect size for work.', '2026-11-28'),
 (15, 5, 5, N'Third one I have bought. Excellent quality.', '2026-11-29'),
 (18, 3, 5, N'Premium feel.', '2026-11-29'),
 (22, 16, 5, N'Exquisite mechanical movement and finish.', '2026-12-01'),
 (23, 18, 5, N'Lightweight titanium frame, very comfortable.', '2026-12-03');

-- 3.9 Promotional Discount Offers Seed
INSERT INTO Offers (ProductId, DiscountPercent, StartDate, EndDate) VALUES
 (1, 10, '2026-12-01', '2026-12-31'),
 (5, 15, '2026-11-20', '2026-11-30'),
 (3, 5, '2026-12-15', '2026-12-31'),
 (6, 15, '2026-11-20', '2026-12-20'),
 (16, 8, '2026-12-10', '2026-12-31'),
 (18, 12, '2026-12-12', '2026-12-31');
GO
