USE RealEstateDB
GO
SELECT N'Roles' AS TableName, COUNT(*) AS TotalRows FROM Roles
UNION ALL SELECT 'Accounts',COUNT(*) FROM Accounts
UNION ALL SELECT 'Categories',COUNT(*) FROM Categories
UNION ALL SELECT 'Properties',COUNT(*) FROM Properties
UNION ALL SELECT 'PropertyImages',COUNT(*) FROM PropertyImages
UNION ALL SELECT 'Amenities',COUNT(*) FROM Amenities
UNION ALL SELECT 'PropertyAmenities',COUNT(*) FROM PropertyAmenities
UNION ALL SELECT 'Carts',COUNT(*) FROM Carts
UNION ALL SELECT 'CartDetails',COUNT(*) FROM CartDetails
UNION ALL SELECT 'Orders',COUNT(*) FROM Orders
UNION ALL SELECT 'OrderDetails',COUNT(*) FROM OrderDetails
UNION ALL SELECT 'Promotions',COUNT(*) FROM Promotions
UNION ALL SELECT 'PropertyPromotions',COUNT(*) FROM PropertyPromotions
UNION ALL SELECT 'Favorites',COUNT(*) FROM Favorites

SELECT p.Id, p.Name, c.Name AS Category, p.Price, p.Area, p.Status
FROM Properties p, Categories c
WHERE c.Id = p.CategoryId
ORDER BY p.Id

SELECT p.Name, m.Name AS Promotion, m.DiscountPercent, p.Price*(1-m.DiscountPercent/100) AS SalePrice
FROM Properties p, PropertyPromotions pp, Promotions m
WHERE pp.PropertyId = p.Id AND m.Id = pp.PromotionId AND m.IsActive = 1 AND SYSDATETIME() BETWEEN m.StartDate AND m.EndDate AND p.Status = 1

SELECT o.OrderCode, o.TotalAmount, SUM(d.FinalPrice) AS DetailTotal
FROM Orders o, OrderDetails d
WHERE d.OrderId = o.Id
GROUP BY o.OrderCode, o.TotalAmount
HAVING o.TotalAmount <> SUM(d.FinalPrice)
DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS
GO
