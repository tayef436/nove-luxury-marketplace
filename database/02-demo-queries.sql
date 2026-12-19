/* =====================================================================
   Nove - 02_demo_queries.sql   (OPTIONAL - for the viva / report screenshots)
   Run AFTER 01_schema_and_seed.sql.

   Differences from section 4 of the original schema.sql:
   * Query 21 declared @StatusFilter a second time (SQL Server error 134).
     It is renamed to @OrderStatusFilter.
   * The original queries change data (place an order, change Nadia's
     password, suspend Maison Verre, delete a review ...). Here the whole
     script runs inside ONE transaction that is ROLLED BACK at the end,
     so the database is exactly the same after running it.
   * The Nove application itself does NOT use this file. It runs the same
     logic as parameterized queries from the Repositories folder.
   ===================================================================== */
USE Nove;
GO
SET NOCOUNT OFF;
BEGIN TRANSACTION;

-- 4. FEATURE QUERIES ----------------------------------------------------
-- (@variables stand for values read from WinForms controls; in C# use SqlParameter)
-- NOTE: INSERT / UPDATE / DELETE statements below are feature examples and change the sample data.
--       Re-run sections 2-3 to reset the database before demonstrating again.

-- 1. LOGIN: verify credentials, get role for landing-page routing.
--    Brand owners must also have an Approved shop (otherwise: "brand not approved").
--    The C# app hashes the typed password and passes the hash:  @PassHash = Hash(txtPassword.Text)
DECLARE @Email NVARCHAR(100) = 'nadia.rahman@mail.com';
DECLARE @PassHash VARCHAR(64) = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Cust@123'), 2);   -- demo only
SELECT u.UserId, u.FullName, u.UserType, s.ShopId, s.Status AS ShopStatus
FROM Users u
LEFT JOIN Shops s ON s.OwnerId = u.UserId
WHERE u.Email = @Email AND u.PasswordHash = @PassHash AND u.Status = 'Active';

-- 2. FILTER: products by price range (ComboBox "Price Range": 50,000 - 150,000)
SELECT p.ProductId, p.Name, s.ShopName AS Brand, c.CategoryName, p.Price
FROM Products p
JOIN Shops s      ON s.ShopId = p.ShopId AND s.Status = 'Approved'
JOIN Categories c ON c.CategoryId = p.CategoryId
WHERE p.Price BETWEEN 50000 AND 150000
ORDER BY p.Price;

-- 3. FILTER: products by category + availability (stock > 0)
DECLARE @CategoryId INT = 1;
SELECT p.ProductId, p.Name, s.ShopName AS Brand, p.Price, p.Stock
FROM Products p
JOIN Shops s ON s.ShopId = p.ShopId AND s.Status = 'Approved'
WHERE p.CategoryId = @CategoryId AND p.Stock > 0;

-- 4. SEARCH: products by keyword (name or description)
DECLARE @Keyword NVARCHAR(100) = 'leather';
SELECT p.ProductId, p.Name, s.ShopName AS Brand, p.Price
FROM Products p
JOIN Shops s ON s.ShopId = p.ShopId AND s.Status = 'Approved'
WHERE p.Name LIKE '%' + @Keyword + '%' OR p.Description LIKE '%' + @Keyword + '%';

-- 5a. CART: add item (insert, or increase quantity if already in cart)
DECLARE @Cust INT = 10, @Prod INT = 6, @Qty INT = 1;       -- Nadia adds Aria Quartz
IF EXISTS (SELECT 1 FROM Cart WHERE CustomerId = @Cust AND ProductId = @Prod)
    UPDATE Cart SET Quantity = Quantity + @Qty WHERE CustomerId = @Cust AND ProductId = @Prod;
ELSE
    INSERT INTO Cart (CustomerId, ProductId, Quantity) VALUES (@Cust, @Prod, @Qty);
-- 5b. CART: update quantity / remove item
UPDATE Cart SET Quantity = 2 WHERE CustomerId = 10 AND ProductId = 6;
DELETE FROM Cart WHERE CustomerId = 10 AND ProductId = 6;
-- 5c. CART: view cart with line subtotal and grand total (JOIN + SUM ... OVER)
SELECT p.Name, s.ShopName AS Brand, p.Price, c.Quantity,
       p.Price * c.Quantity AS Subtotal,
       SUM(p.Price * c.Quantity) OVER () AS CartTotal
FROM Cart c
JOIN Products p ON p.ProductId = c.ProductId
JOIN Shops s    ON s.ShopId = p.ShopId
WHERE c.CustomerId = 10;

-- 6. CHECKOUT: insert Order + OrderItems + decrement stock + clear cart (one transaction)
--    Example: Nadia checks out her cart (Silk Scarf, Leather Tote, 2 x Oud Noir) and pays by bKash
BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @NewOrderId INT;

    INSERT INTO Orders (CustomerId, TotalAmount, PaymentMethod, DeliveryAddress)
    SELECT c.CustomerId, SUM(p.Price * c.Quantity), 'bKash', N'House 12, Road 5, Banani, Dhaka'
    FROM Cart c JOIN Products p ON p.ProductId = c.ProductId
    WHERE c.CustomerId = 10
    GROUP BY c.CustomerId;
    SET @NewOrderId = SCOPE_IDENTITY();

    INSERT INTO OrderItems (OrderId, ProductId, Quantity, UnitPrice, Subtotal, CommissionAmount)
    SELECT @NewOrderId, p.ProductId, c.Quantity, p.Price, p.Price * c.Quantity,
           p.Price * c.Quantity * s.CommissionRate / 100
    FROM Cart c
    JOIN Products p ON p.ProductId = c.ProductId
    JOIN Shops s    ON s.ShopId = p.ShopId
    WHERE c.CustomerId = 10;

    UPDATE p SET p.Stock = p.Stock - c.Quantity          -- fails the CHECK (Stock >= 0) if oversold
    FROM Products p JOIN Cart c ON c.ProductId = p.ProductId
    WHERE c.CustomerId = 10;

    DELETE FROM Cart WHERE CustomerId = 10;
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    SELECT ERROR_MESSAGE() AS CheckoutError;             -- shown in a MessageBox
END CATCH;

-- 7. SHOP EARNINGS: total sales grouped by shop (JOIN + GROUP BY + SUM/COUNT)
--    Admin version: add  WHERE s.ShopId = @LoggedInShopId  (data isolation)
SELECT s.ShopName,
       COUNT(DISTINCT oi.OrderId)  AS TotalOrders,
       SUM(oi.Quantity)            AS UnitsSold,
       SUM(oi.Subtotal)            AS TotalSales,
       SUM(oi.CommissionAmount)    AS NoveCommission,
       SUM(oi.Subtotal - oi.CommissionAmount) AS ShopEarnings
FROM Shops s
JOIN Products p     ON p.ShopId = s.ShopId
JOIN OrderItems oi  ON oi.ProductId = p.ProductId
GROUP BY s.ShopName
ORDER BY TotalSales DESC;

-- 7b. SHOP EARNINGS detail: who bought what, when, price (Admin "Sales & Earnings" grid)
DECLARE @ShopId INT = 1;
SELECT o.OrderDate, u.FullName AS Buyer, p.Name AS Product, oi.Quantity, oi.UnitPrice, oi.Subtotal
FROM OrderItems oi
JOIN Orders o   ON o.OrderId = oi.OrderId
JOIN Users u    ON u.UserId = o.CustomerId
JOIN Products p ON p.ProductId = oi.ProductId
WHERE p.ShopId = @ShopId
ORDER BY o.OrderDate DESC;

-- 8. LOW STOCK ALERT: products where Stock < MinStock (Admin inventory, own shop only)
SELECT p.ProductId, p.Name, p.Stock, p.MinStock
FROM Products p
WHERE p.ShopId = @ShopId AND p.Stock < p.MinStock;

-- 8b. INVENTORY: sold vs left per product (own shop)
SELECT p.Name, p.Stock AS Left_In_Stock, ISNULL(SUM(oi.Quantity), 0) AS Sold
FROM Products p
LEFT JOIN OrderItems oi ON oi.ProductId = p.ProductId
WHERE p.ShopId = @ShopId
GROUP BY p.Name, p.Stock;

-- 9. REVIEWS: all reviews for one product with reviewer name (JOIN)
SELECT u.FullName AS Reviewer, r.Rating, r.Comment, r.ReviewDate
FROM Reviews r
JOIN Users u ON u.UserId = r.CustomerId
WHERE r.ProductId = 5          -- Silk Scarf Collection
ORDER BY r.ReviewDate DESC;

-- 9b. REVIEWS: write a review (allowed only if the customer bought the product and it is Delivered)
DECLARE @RevCust INT = 10, @RevProd INT = 1;      -- Nadia reviews the Classic Leather Tote she bought
IF EXISTS (SELECT 1 FROM Orders o JOIN OrderItems oi ON oi.OrderId = o.OrderId
           WHERE o.CustomerId = @RevCust AND oi.ProductId = @RevProd AND oi.Status = 'Delivered')
    INSERT INTO Reviews (CustomerId, ProductId, Rating, Comment) VALUES (@RevCust, @RevProd, 5, N'Lovely scent.');

-- 10. SUPER ADMIN: low-rated brands, average rating < 2.5 (JOIN + GROUP BY + HAVING + AVG)
SELECT s.ShopId, s.ShopName, COUNT(r.ReviewId) AS ReviewCount, CAST(AVG(CAST(r.Rating AS DECIMAL(3,2))) AS DECIMAL(3,2)) AS AvgRating
FROM Shops s
JOIN Products p ON p.ShopId = s.ShopId
JOIN Reviews r  ON r.ProductId = p.ProductId
GROUP BY s.ShopId, s.ShopName
HAVING AVG(CAST(r.Rating AS DECIMAL(3,2))) < 2.5;

-- 11a. SUPER ADMIN: approve / reject a pending brand
UPDATE Shops SET Status = 'Approved' WHERE ShopId = 6;   -- or 'Rejected'
-- 11b. SUPER ADMIN: suspend a brand (also hides its products from customers because queries require Approved)
UPDATE Shops SET Status = 'Suspended' WHERE ShopId = 5;   -- Maison Verre (average rating below 2.5)
-- 11c. SUPER ADMIN: delete a brand (remove dependent rows first; shops with past orders should be suspended instead)
-- DELETE FROM Offers  WHERE ProductId IN (SELECT ProductId FROM Products WHERE ShopId = 6);
-- DELETE FROM Reviews WHERE ProductId IN (SELECT ProductId FROM Products WHERE ShopId = 6);
-- DELETE FROM Cart    WHERE ProductId IN (SELECT ProductId FROM Products WHERE ShopId = 6);
-- DELETE FROM Products WHERE ShopId = 6;
-- DELETE FROM Shops    WHERE ShopId = 6;

-- 11d. SUPER ADMIN: platform-wide sales dashboard (total orders, revenue, commission)
SELECT COUNT(DISTINCT oi.OrderId) AS TotalOrders, SUM(oi.Subtotal) AS TotalRevenue, SUM(oi.CommissionAmount) AS TotalCommission
FROM OrderItems oi;

-- 12. OFFERS: active offers today with calculated discounted price
SELECT p.Name, s.ShopName AS Brand, p.Price AS OriginalPrice, o.DiscountPercent,
       CAST(p.Price * (100 - o.DiscountPercent) / 100.0 AS DECIMAL(12,2)) AS DiscountedPrice, o.EndDate
FROM Offers o
JOIN Products p ON p.ProductId = o.ProductId
JOIN Shops s    ON s.ShopId = p.ShopId
WHERE CAST(GETDATE() AS DATE) BETWEEN o.StartDate AND o.EndDate;

-- 13. ORDER HISTORY: customer's orders (Customer "Order History" grid) with Review status
SELECT o.OrderId, o.OrderDate, p.Name AS Item, s.ShopName AS Brand, oi.Subtotal AS Total, oi.Status,
       CASE WHEN r.ReviewId IS NOT NULL THEN 'Reviewed (' + CAST(r.Rating AS VARCHAR(1)) + '/5)'
            WHEN oi.Status = 'Delivered' THEN 'Write Review' ELSE '-' END AS ReviewAction
FROM Orders o
JOIN OrderItems oi ON oi.OrderId = o.OrderId
JOIN Products p    ON p.ProductId = oi.ProductId
JOIN Shops s       ON s.ShopId = p.ShopId
LEFT JOIN Reviews r ON r.CustomerId = o.CustomerId AND r.ProductId = oi.ProductId
WHERE o.CustomerId = 10
ORDER BY o.OrderDate DESC;

-- 14. SUPER ADMIN: all users with search + filter (All Users form)
DECLARE @UserSearch NVARCHAR(100) = 'rahman', @TypeFilter VARCHAR(15) = NULL, @StatusFilter VARCHAR(15) = NULL;   -- NULL = "All"
SELECT UserId, FullName, Email, UserType, Status, CreatedAt
FROM Users
WHERE (FullName LIKE '%' + @UserSearch + '%' OR Email LIKE '%' + @UserSearch + '%')
  AND (@TypeFilter IS NULL OR UserType = @TypeFilter)
  AND (@StatusFilter IS NULL OR Status = @StatusFilter);
-- 14b. SUPER ADMIN: deactivate / activate a user
UPDATE Users SET Status = 'Inactive' WHERE UserId = 13 AND UserType <> 'SuperAdmin';

-- 15. SUPER ADMIN: manage categories (list with product count, add, rename, delete only if unused)
SELECT c.CategoryId, c.CategoryName, COUNT(p.ProductId) AS Products
FROM Categories c LEFT JOIN Products p ON p.CategoryId = c.CategoryId
GROUP BY c.CategoryId, c.CategoryName ORDER BY c.CategoryId;
INSERT INTO Categories (CategoryName) VALUES (N'Home Decor');          -- UNIQUE rejects a duplicate name
UPDATE Categories SET CategoryName = N'Home & Living' WHERE CategoryName = N'Home Decor';
DELETE FROM Categories WHERE CategoryName = N'Home & Living'
  AND NOT EXISTS (SELECT 1 FROM Products p JOIN Categories c ON c.CategoryId = p.CategoryId WHERE c.CategoryName = N'Home & Living');   -- a category with products cannot be deleted

-- 16. SUPER ADMIN: moderate reviews (list, filter by brand/rating, delete an abusive or fake review)
DECLARE @MinStars INT = 1, @MaxStars INT = 2;     -- Rating filter "1 to 2 stars"
SELECT r.ReviewId, u.FullName AS Customer, p.Name AS Product, s.ShopName AS Brand, r.Rating, r.Comment, r.ReviewDate
FROM Reviews r
JOIN Users u    ON u.UserId = r.CustomerId
JOIN Products p ON p.ProductId = r.ProductId
JOIN Shops s    ON s.ShopId = p.ShopId
WHERE r.Rating BETWEEN @MinStars AND @MaxStars
ORDER BY r.ReviewDate DESC;
DELETE FROM Reviews WHERE CustomerId = 12 AND ProductId = 13;   -- the spam review by Sadia Karim; the brand's AVG rating (query 10) updates automatically

-- 17. ADMIN: manage offers (own shop only) with status and discounted price
DECLARE @MyShop INT = 1;
SELECT o.OfferId, p.Name, o.DiscountPercent, o.StartDate, o.EndDate,
       CASE WHEN CAST(GETDATE() AS DATE) < o.StartDate THEN 'Upcoming'
            WHEN CAST(GETDATE() AS DATE) > o.EndDate   THEN 'Expired' ELSE 'Active' END AS OfferStatus,
       CAST(p.Price * (100 - o.DiscountPercent) / 100.0 AS DECIMAL(12,2)) AS OfferPrice
FROM Offers o JOIN Products p ON p.ProductId = o.ProductId
WHERE p.ShopId = @MyShop;                                              -- data isolation
INSERT INTO Offers (ProductId, DiscountPercent, StartDate, EndDate)
SELECT ProductId, 8, '2026-12-15', '2026-12-31' FROM Products WHERE ProductId = 2 AND ShopId = @MyShop;   -- only own product
-- 17b. ADMIN: view reviews of own products (read-only, no DELETE for Admin)
SELECT p.Name AS Product, r.Rating, r.Comment, r.ReviewDate
FROM Reviews r JOIN Products p ON p.ProductId = r.ProductId
WHERE p.ShopId = @MyShop ORDER BY r.ReviewDate DESC;

-- 18. CUSTOMER: "Offers only" filter on Browse (active offers, shows discounted price)
SELECT p.ProductId, p.Name, s.ShopName AS Brand, p.Price,
       CAST(p.Price * (100 - o.DiscountPercent) / 100.0 AS DECIMAL(12,2)) AS OfferPrice, o.DiscountPercent
FROM Products p
JOIN Shops s  ON s.ShopId = p.ShopId AND s.Status = 'Approved'
JOIN Offers o ON o.ProductId = p.ProductId AND CAST(GETDATE() AS DATE) BETWEEN o.StartDate AND o.EndDate;

-- 19. MY PROFILE (Admin and Customer): update details, change password
UPDATE Users SET FullName = N'Nadia Rahman', Phone = '01711223344', Address = N'House 12, Road 5, Banani, Dhaka' WHERE UserId = 10;
UPDATE Shops SET ShopName = N'Aurelle Maison', Address = N'Banani, Dhaka' WHERE OwnerId = 2;      -- Admin only
-- Change password: the current-password hash must match, otherwise 0 rows are updated -> show "Current password is wrong"
DECLARE @OldHash VARCHAR(64) = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','Cust@123'), 2);
DECLARE @NewHash VARCHAR(64) = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256','NewPass@456'), 2);      -- C#: Hash(txtNew.Text)
UPDATE Users SET PasswordHash = @NewHash WHERE UserId = 10 AND PasswordHash = @OldHash;
IF @@ROWCOUNT = 0 SELECT 'Current password is wrong' AS Message;

-- 20. DASHBOARD CHART: monthly sales (Admin: add  AND p.ShopId = @MyShop ;  Super Admin: all shops, use CommissionAmount)
SELECT FORMAT(o.OrderDate, 'yyyy-MM') AS Month, SUM(oi.Subtotal) AS Sales, SUM(oi.CommissionAmount) AS Commission
FROM Orders o
JOIN OrderItems oi ON oi.OrderId = o.OrderId
JOIN Products p    ON p.ProductId = oi.ProductId
WHERE p.ShopId = @MyShop
GROUP BY FORMAT(o.OrderDate, 'yyyy-MM')
ORDER BY Month;

-- 21. ADMIN: manage orders and delivery status (own brand's items only)
DECLARE @OwnShop INT = 1, @OrderStatusFilter VARCHAR(15) = NULL, @OrderItemId INT = 1;   -- (renamed: @StatusFilter is already declared in query 14)
SELECT oi.OrderItemId, o.OrderId, o.OrderDate, u.FullName AS Customer, p.Name AS Product, oi.Quantity, oi.Subtotal, oi.Status
FROM OrderItems oi
JOIN Orders o   ON o.OrderId = oi.OrderId
JOIN Users u    ON u.UserId = o.CustomerId
JOIN Products p ON p.ProductId = oi.ProductId
WHERE p.ShopId = @OwnShop AND (@OrderStatusFilter IS NULL OR oi.Status = @OrderStatusFilter)
ORDER BY o.OrderDate DESC;
-- update status: Processing -> Shipped -> Delivered, and only forward (the ShopId check keeps other brands' items untouched)
UPDATE oi SET oi.Status = 'Shipped'
FROM OrderItems oi JOIN Products p ON p.ProductId = oi.ProductId
WHERE oi.OrderItemId = @OrderItemId AND p.ShopId = @OwnShop AND oi.Status = 'Processing';



ROLLBACK TRANSACTION;   -- undo every INSERT / UPDATE / DELETE above
GO
