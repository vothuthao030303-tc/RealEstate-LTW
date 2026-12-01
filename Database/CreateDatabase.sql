IF DB_ID(N'RealEstateDB') IS NULL
    CREATE DATABASE RealEstateDB;
GO

USE RealEstateDB;
GO

CREATE TABLE Roles
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(255)
);
GO

CREATE TABLE Accounts
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RoleId INT NOT NULL,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    Phone VARCHAR(15),
    Address NVARCHAR(255),
    Avatar NVARCHAR(255),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT FK_Accounts_Roles FOREIGN KEY (RoleId) REFERENCES Roles(Id)
);
GO

CREATE TABLE Categories
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL UNIQUE,
    Slug VARCHAR(150) NOT NULL UNIQUE,
    Description NVARCHAR(500),
    Image NVARCHAR(255),
    IsActive BIT NOT NULL DEFAULT 1
);
GO

CREATE TABLE Properties
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CategoryId INT NOT NULL,
    Name NVARCHAR(200) NOT NULL,
    Slug VARCHAR(250) NOT NULL UNIQUE,
    Description NVARCHAR(MAX),
    Price DECIMAL(18,2) NOT NULL,
    Area DECIMAL(10,2) NOT NULL,
    Address NVARCHAR(255) NOT NULL,
    Province NVARCHAR(100) NOT NULL,
    District NVARCHAR(100),
    Ward NVARCHAR(100),
    Bedrooms INT NOT NULL DEFAULT 0,
    Bathrooms INT NOT NULL DEFAULT 0,
    Floors INT NOT NULL DEFAULT 0,
    Direction NVARCHAR(50),
    LegalStatus NVARCHAR(100),
    Thumbnail NVARCHAR(255),
    Status TINYINT NOT NULL DEFAULT 1,
    IsFeatured BIT NOT NULL DEFAULT 0,
    ViewCount INT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    UpdatedAt DATETIME2,
    CONSTRAINT FK_Properties_Categories FOREIGN KEY (CategoryId) REFERENCES Categories(Id),
    CONSTRAINT CK_Properties_Price CHECK (Price > 0),
    CONSTRAINT CK_Properties_Area CHECK (Area > 0),
    CONSTRAINT CK_Properties_Bedrooms CHECK (Bedrooms >= 0),
    CONSTRAINT CK_Properties_Bathrooms CHECK (Bathrooms >= 0),
    CONSTRAINT CK_Properties_Floors CHECK (Floors >= 0),
    CONSTRAINT CK_Properties_ViewCount CHECK (ViewCount >= 0),
    CONSTRAINT CK_Properties_Status CHECK (Status IN (0,1,2,3))
);
GO

CREATE TABLE PropertyImages
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PropertyId INT NOT NULL,
    ImageUrl NVARCHAR(255) NOT NULL,
    AltText NVARCHAR(200),
    SortOrder INT NOT NULL DEFAULT 0,
    CONSTRAINT FK_PropertyImages_Properties FOREIGN KEY (PropertyId) REFERENCES Properties(Id) ON DELETE CASCADE
);
GO

CREATE TABLE Amenities
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL UNIQUE,
    Icon NVARCHAR(100),
    IsActive BIT NOT NULL DEFAULT 1
);
GO

CREATE TABLE PropertyAmenities
(
    PropertyId INT NOT NULL,
    AmenityId INT NOT NULL,
    CONSTRAINT PK_PropertyAmenities PRIMARY KEY (PropertyId, AmenityId),
    CONSTRAINT FK_PropertyAmenities_Properties FOREIGN KEY (PropertyId) REFERENCES Properties(Id) ON DELETE CASCADE,
    CONSTRAINT FK_PropertyAmenities_Amenities FOREIGN KEY (AmenityId) REFERENCES Amenities(Id)
);
GO

CREATE TABLE Carts
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AccountId INT NOT NULL UNIQUE,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    UpdatedAt DATETIME2,
    CONSTRAINT FK_Carts_Accounts FOREIGN KEY (AccountId) REFERENCES Accounts(Id)
);
GO

CREATE TABLE CartDetails
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CartId INT NOT NULL,
    PropertyId INT NOT NULL,
    AddedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT UQ_CartDetails UNIQUE (CartId, PropertyId),
    CONSTRAINT FK_CartDetails_Carts FOREIGN KEY (CartId) REFERENCES Carts(Id) ON DELETE CASCADE,
    CONSTRAINT FK_CartDetails_Properties FOREIGN KEY (PropertyId) REFERENCES Properties(Id)
);
GO

CREATE TABLE Orders
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AccountId INT NOT NULL,
    OrderCode VARCHAR(30) NOT NULL UNIQUE,
    CustomerName NVARCHAR(100) NOT NULL,
    CustomerPhone VARCHAR(15) NOT NULL,
    CustomerEmail NVARCHAR(150),
    CustomerAddress NVARCHAR(255),
    TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
    DepositAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
    PaymentMethod NVARCHAR(50),
    PaymentStatus TINYINT NOT NULL DEFAULT 0,
    Status TINYINT NOT NULL DEFAULT 0,
    Note NVARCHAR(1000),
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    UpdatedAt DATETIME2,
    CONSTRAINT FK_Orders_Accounts FOREIGN KEY (AccountId) REFERENCES Accounts(Id),
    CONSTRAINT CK_Orders_TotalAmount CHECK (TotalAmount >= 0),
    CONSTRAINT CK_Orders_DepositAmount CHECK (DepositAmount >= 0 AND DepositAmount <= TotalAmount),
    CONSTRAINT CK_Orders_Status CHECK (Status IN (0,1,2,3,4)),
    CONSTRAINT CK_Orders_PaymentStatus CHECK (PaymentStatus IN (0,1,2,3))
);
GO

CREATE TABLE OrderDetails
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL,
    PropertyId INT NOT NULL,
    PropertyName NVARCHAR(200) NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    DiscountAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
    FinalPrice AS (UnitPrice - DiscountAmount) PERSISTED,
    CONSTRAINT UQ_OrderDetails UNIQUE (OrderId, PropertyId),
    CONSTRAINT FK_OrderDetails_Orders FOREIGN KEY (OrderId) REFERENCES Orders(Id),
    CONSTRAINT FK_OrderDetails_Properties FOREIGN KEY (PropertyId) REFERENCES Properties(Id),
    CONSTRAINT CK_OrderDetails_Price CHECK (UnitPrice > 0),
    CONSTRAINT CK_OrderDetails_Discount CHECK (DiscountAmount >= 0 AND DiscountAmount <= UnitPrice)
);
GO

CREATE TABLE Promotions
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL,
    Description NVARCHAR(500),
    DiscountPercent DECIMAL(5,2) NOT NULL,
    StartDate DATETIME2 NOT NULL,
    EndDate DATETIME2 NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CONSTRAINT CK_Promotions_Discount CHECK (DiscountPercent > 0 AND DiscountPercent <= 100),
    CONSTRAINT CK_Promotions_Date CHECK (EndDate > StartDate)
);
GO

CREATE TABLE PropertyPromotions
(
    PropertyId INT NOT NULL,
    PromotionId INT NOT NULL,
    CONSTRAINT PK_PropertyPromotions PRIMARY KEY (PropertyId, PromotionId),
    CONSTRAINT FK_PropertyPromotions_Properties FOREIGN KEY (PropertyId) REFERENCES Properties(Id) ON DELETE CASCADE,
    CONSTRAINT FK_PropertyPromotions_Promotions FOREIGN KEY (PromotionId) REFERENCES Promotions(Id) ON DELETE CASCADE
);
GO

CREATE TABLE Favorites
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AccountId INT NOT NULL,
    PropertyId INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT UQ_Favorites UNIQUE (AccountId, PropertyId),
    CONSTRAINT FK_Favorites_Accounts FOREIGN KEY (AccountId) REFERENCES Accounts(Id),
    CONSTRAINT FK_Favorites_Properties FOREIGN KEY (PropertyId) REFERENCES Properties(Id) ON DELETE CASCADE
);
GO

CREATE INDEX IX_Properties_CategoryId ON Properties(CategoryId);
CREATE INDEX IX_Properties_Price ON Properties(Price);
CREATE INDEX IX_Properties_Area ON Properties(Area);
CREATE INDEX IX_Properties_Location ON Properties(Province, District);
CREATE INDEX IX_Properties_Status_Featured ON Properties(Status, IsFeatured);
CREATE INDEX IX_Properties_CreatedAt ON Properties(CreatedAt DESC);
CREATE INDEX IX_Orders_AccountId ON Orders(AccountId);
CREATE INDEX IX_Orders_Status ON Orders(Status);
CREATE INDEX IX_PropertyImages_PropertyId ON PropertyImages(PropertyId);
CREATE INDEX IX_CartDetails_PropertyId ON CartDetails(PropertyId);
CREATE INDEX IX_OrderDetails_PropertyId ON OrderDetails(PropertyId);
CREATE INDEX IX_Favorites_PropertyId ON Favorites(PropertyId);
CREATE INDEX IX_PropertyAmenities_AmenityId ON PropertyAmenities(AmenityId);
CREATE INDEX IX_PropertyPromotions_PromotionId ON PropertyPromotions(PromotionId);
GO