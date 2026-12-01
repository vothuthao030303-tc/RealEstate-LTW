USE RealEstateDB
GO
SET XACT_ABORT ON
BEGIN TRY
    BEGIN TRAN
    IF EXISTS (SELECT 1 FROM Roles) OR EXISTS (SELECT 1 FROM Categories) 
    OR EXISTS (SELECT 1 FROM Amenities) OR EXISTS (SELECT 1 FROM Promotions)
    BEGIN
        PRINT N'Dữ liệu đã tồn tại. Không chạy lại script trên CSDL đã có dữ liệu.'
        ROLLBACK
        RETURN
    END

    -- 01. Roles
    INSERT Roles(Name, Description)
    VALUES (N'Admin', N'Quản trị viên'),
           (N'User', N'Khách hàng')

    -- 02. Accounts
    INSERT Accounts(RoleId, Username, PasswordHash, FullName, Email, Phone, IsActive)
    SELECT r.Id, v.Username, N'NOT_A_VALID_PASSWORD_HASH', v.FullName, v.Email, v.Phone, 0
    FROM (VALUES (N'Admin', N'admin', N'Quản trị viên', N'admin@example.com', '0900000001'),
                 (N'User', N'customer01', N'Nguyễn Văn An', N'an@example.com', '0900000002'),
                 (N'User', N'customer02', N'Trần Minh Anh', N'anh@example.com', '0900000003')) v(RoleName, Username, FullName, Email, Phone),
    Roles r
    WHERE r.Name = v.RoleName

    -- 03. Categories
    INSERT Categories(Name, Slug)
    VALUES (N'Căn hộ', 'can-ho'),
           (N'Nhà phố', 'nha-pho'),
           (N'Biệt thự', 'biet-thu'),
           (N'Đất nền', 'dat-nen'),
           (N'Văn phòng', 'van-phong'),
           (N'Mặt bằng', 'mat-bang')

    -- 04. Amenities
    INSERT Amenities(Name)
    VALUES (N'Bãi đỗ xe'),
           (N'An ninh'),
           (N'Công viên'),
           (N'Hồ bơi'),
           (N'Phòng gym'),
           (N'Thang máy'),
           (N'Siêu thị'),
           (N'Trường học gần'),
           (N'Ban công'),
           (N'Sân vườn');
    WITH N AS (SELECT n FROM (VALUES (1), (2), (3), (4), (5)) t(n)), C AS (SELECT *, ROW_NUMBER() OVER(ORDER BY Id) AS k
                                                                           FROM Categories)

    -- 05. Properties
    INSERT Properties(CategoryId, Name, Slug, Description, Price, Area, Address, Province, District, Bedrooms, Bathrooms, Floors, LegalStatus, Thumbnail, Status, IsFeatured, ViewCount)
    SELECT c.Id, CONCAT(c.Name, N' ', v.AreaName, N' - mẫu ', n.n), 
            CONCAT(c.Slug, '-', n.n), N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', 
            CAST(v.BasePrice AS decimal(18, 2))+n.n*250000000, v.BaseArea+n.n*10, CONCAT(N'Địa chỉ minh họa ', n.n, N', ', v.AreaName), N'TP. Hồ Chí Minh', v.AreaName, 
            CASE WHEN c.k IN (1, 2, 3) THEN 2+n.n%3 ELSE 0 END, CASE WHEN c.k = 4 THEN 0 ELSE 2 END, CASE WHEN c.k IN (2, 3) THEN 3 ELSE 0 END, N'Thông tin pháp lý mẫu', 
            CONCAT('/images/properties/', c.Slug, '-', n.n, '-1.jpg'), 
            CASE WHEN c.k = 1 AND n.n = 1 THEN 2 WHEN c.k = 2 AND n.n = 1 THEN 3 ELSE 1 END, CASE WHEN n.n IN (2, 4) THEN 1 ELSE 0 END, n.n*15
    FROM C c, N n, (VALUES (1, N'Thủ Đức', 1800000000, 45),
                           (2, N'Bình Thạnh', 4500000000, 65),
                           (3, N'Quận 7', 12000000000, 180),
                           (4, N'Củ Chi', 900000000, 90),
                           (5, N'Quận 1', 6000000000, 80),
                           (6, N'Tân Phú', 3000000000, 50)) v(k, AreaName, BasePrice, BaseArea) WHERE v.k = c.k

    -- 06. PropertyImages
    INSERT PropertyImages(PropertyId, ImageUrl, AltText, SortOrder)
    SELECT p.Id, CONCAT('/images/properties/', p.Slug, '-', n.n, '.jpg'), CONCAT(p.Name, N' - ảnh ', n.n), n.n
    FROM Properties p, (VALUES (1), (2), (3)) n(n)

    -- 07. PropertyAmenities
    INSERT PropertyAmenities(PropertyId, AmenityId)
    SELECT p.Id, a.Id
    FROM Properties p
    CROSS APPLY (SELECT TOP(3) Id
    FROM Amenities
    ORDER BY (CAST(Id AS bigint)+p.Id)%11, Id) a

    -- 08. Carts
    INSERT Carts(AccountId)
    SELECT Id
    FROM Accounts
    WHERE Username IN ('customer01', 'customer02')

    -- 09. CartDetails
    INSERT CartDetails(CartId, PropertyId)
    SELECT c.Id, p.Id
    FROM (VALUES ('customer01', 'can-ho-2'), ('customer01', 'nha-pho-2'), ('customer02', 'dat-nen-2')) v(u, s), Accounts a, Carts c, Properties p
    WHERE a.Username = v.u AND c.AccountId = a.Id AND p.Slug = v.s

    -- 10. Promotions
    INSERT Promotions(Name, Description, DiscountPercent, StartDate, EndDate, IsActive)
    VALUES (N'Ưu đãi căn hộ', N'Khuyến mãi mẫu', 3, DATEADD(day, -5, SYSDATETIME()), DATEADD(day, 30, SYSDATETIME()), 1),
           (N'Ưu đãi nhà phố', N'Khuyến mãi mẫu', 2, DATEADD(day, -5, SYSDATETIME()), DATEADD(day, 45, SYSDATETIME()), 1),
           (N'Ưu đãi đã kết thúc', N'Kiểm thử hết hạn', 5, DATEADD(day, -60, SYSDATETIME()), DATEADD(day, -1, SYSDATETIME()), 1)

    -- 11. PropertyPromotions
    INSERT PropertyPromotions(PropertyId, PromotionId)
    SELECT p.Id, m.Id
    FROM (VALUES ('can-ho-3', N'Ưu đãi căn hộ'),
                 ('can-ho-4', N'Ưu đãi căn hộ'),
                 ('nha-pho-3', N'Ưu đãi nhà phố'),
                 ('nha-pho-4', N'Ưu đãi nhà phố'),
                 ('dat-nen-3', N'Ưu đãi đã kết thúc'),
                 ('dat-nen-4', N'Ưu đãi đã kết thúc')) v(s, m),
    Properties p, Promotions m
    WHERE p.Slug = v.s AND m.Name = v.m

    -- 12. Orders
    INSERT Orders(AccountId, OrderCode, CustomerName, CustomerPhone, CustomerEmail, TotalAmount, DepositAmount, PaymentMethod, PaymentStatus, Status)
    SELECT a.Id, v.Code, a.FullName, a.Phone, a.Email, p.Price, CASE WHEN v.Status = 2 THEN p.Price*0.1 WHEN v.Status = 3 THEN p.Price*0.1 ELSE 0 END, N'Chuyển khoản', v.Pay, v.Status
    FROM (VALUES ('customer01', 'RE0001', 'can-ho-1', 2, 1),
                 ('customer02', 'RE0002', 'nha-pho-1', 3, 2),
                 ('customer01', 'RE0003', 'biet-thu-1', 0, 0)) v(u, Code, s, Status, Pay), Accounts a, Properties p
    WHERE a.Username = v.u AND p.Slug = v.s

    -- 13. OrderDetails
    INSERT OrderDetails(OrderId, PropertyId, PropertyName, UnitPrice)
    SELECT o.Id, p.Id, p.Name, p.Price
    FROM (VALUES ('RE0001', 'can-ho-1'),
                 ('RE0002', 'nha-pho-1'),
                 ('RE0003', 'biet-thu-1')) v(c, s), Orders o, Properties p
    WHERE o.OrderCode = v.c AND p.Slug = v.s

    -- 14. Favorites
    INSERT Favorites(AccountId, PropertyId)
    SELECT a.Id, p.Id
    FROM (VALUES ('customer01', 'can-ho-2'),
                 ('customer01', 'biet-thu-2'),
                 ('customer02', 'dat-nen-2'),
                 ('customer02', 'nha-pho-3')) v(u, s), Accounts a, Properties p
    WHERE a.Username = v.u AND p.Slug = v.s
    COMMIT
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK
    DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE()
    RAISERROR(N'%s', 16, 1, @ErrorMessage)
END CATCH
GO
