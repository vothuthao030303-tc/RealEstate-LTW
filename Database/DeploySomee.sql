/****** Object:  Table [dbo].[Accounts]    Script Date: 02/12/2026 0:18:36 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Accounts](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[RoleId] [int] NOT NULL,
	[Username] [nvarchar](50) NOT NULL,
	[PasswordHash] [nvarchar](255) NOT NULL,
	[FullName] [nvarchar](100) NOT NULL,
	[Email] [nvarchar](150) NOT NULL,
	[Phone] [varchar](15) NULL,
	[Address] [nvarchar](255) NULL,
	[Avatar] [nvarchar](255) NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Amenities]    Script Date: 02/12/2026 0:18:36 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Amenities](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
	[Icon] [nvarchar](100) NULL,
	[IsActive] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CartDetails]    Script Date: 02/12/2026 0:18:36 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CartDetails](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CartId] [int] NOT NULL,
	[PropertyId] [int] NOT NULL,
	[AddedAt] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Carts]    Script Date: 02/12/2026 0:18:36 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Carts](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[AccountId] [int] NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[UpdatedAt] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Categories]    Script Date: 02/12/2026 0:18:36 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Categories](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
	[Slug] [varchar](150) NOT NULL,
	[Description] [nvarchar](500) NULL,
	[Image] [nvarchar](255) NULL,
	[IsActive] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Favorites]    Script Date: 02/12/2026 0:18:36 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Favorites](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[AccountId] [int] NOT NULL,
	[PropertyId] [int] NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[OrderDetails]    Script Date: 02/12/2026 0:18:36 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OrderDetails](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] [int] NOT NULL,
	[PropertyId] [int] NOT NULL,
	[PropertyName] [nvarchar](200) NOT NULL,
	[UnitPrice] [decimal](18, 2) NOT NULL,
	[DiscountAmount] [decimal](18, 2) NOT NULL,
	[FinalPrice]  AS ([UnitPrice]-[DiscountAmount]) PERSISTED,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Orders]    Script Date: 02/12/2026 0:18:36 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Orders](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[AccountId] [int] NOT NULL,
	[OrderCode] [varchar](30) NOT NULL,
	[CustomerName] [nvarchar](100) NOT NULL,
	[CustomerPhone] [varchar](15) NOT NULL,
	[CustomerEmail] [nvarchar](150) NULL,
	[CustomerAddress] [nvarchar](255) NULL,
	[TotalAmount] [decimal](18, 2) NOT NULL,
	[DepositAmount] [decimal](18, 2) NOT NULL,
	[PaymentMethod] [nvarchar](50) NULL,
	[PaymentStatus] [tinyint] NOT NULL,
	[Status] [tinyint] NOT NULL,
	[Note] [nvarchar](1000) NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[UpdatedAt] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Promotions]    Script Date: 02/12/2026 0:18:36 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Promotions](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](150) NOT NULL,
	[Description] [nvarchar](500) NULL,
	[DiscountPercent] [decimal](5, 2) NOT NULL,
	[StartDate] [datetime2](7) NOT NULL,
	[EndDate] [datetime2](7) NOT NULL,
	[IsActive] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Properties]    Script Date: 02/12/2026 0:18:36 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Properties](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[CategoryId] [int] NOT NULL,
	[Name] [nvarchar](200) NOT NULL,
	[Slug] [varchar](250) NOT NULL,
	[Description] [nvarchar](max) NULL,
	[Price] [decimal](18, 2) NOT NULL,
	[Area] [decimal](10, 2) NOT NULL,
	[Address] [nvarchar](255) NOT NULL,
	[Province] [nvarchar](100) NOT NULL,
	[District] [nvarchar](100) NULL,
	[Ward] [nvarchar](100) NULL,
	[Bedrooms] [int] NOT NULL,
	[Bathrooms] [int] NOT NULL,
	[Floors] [int] NOT NULL,
	[Direction] [nvarchar](50) NULL,
	[LegalStatus] [nvarchar](100) NULL,
	[Thumbnail] [nvarchar](255) NULL,
	[Status] [tinyint] NOT NULL,
	[IsFeatured] [bit] NOT NULL,
	[ViewCount] [int] NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[UpdatedAt] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PropertyAmenities]    Script Date: 02/12/2026 0:18:36 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PropertyAmenities](
	[PropertyId] [int] NOT NULL,
	[AmenityId] [int] NOT NULL,
 CONSTRAINT [PK_PropertyAmenities] PRIMARY KEY CLUSTERED 
(
	[PropertyId] ASC,
	[AmenityId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PropertyImages]    Script Date: 02/12/2026 0:18:36 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PropertyImages](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[PropertyId] [int] NOT NULL,
	[ImageUrl] [nvarchar](255) NOT NULL,
	[AltText] [nvarchar](200) NULL,
	[SortOrder] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PropertyPromotions]    Script Date: 02/12/2026 0:18:36 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PropertyPromotions](
	[PropertyId] [int] NOT NULL,
	[PromotionId] [int] NOT NULL,
 CONSTRAINT [PK_PropertyPromotions] PRIMARY KEY CLUSTERED 
(
	[PropertyId] ASC,
	[PromotionId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Roles]    Script Date: 02/12/2026 0:18:36 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Roles](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](50) NOT NULL,
	[Description] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Accounts] ON 

INSERT [dbo].[Accounts] ([Id], [RoleId], [Username], [PasswordHash], [FullName], [Email], [Phone], [Address], [Avatar], [IsActive], [CreatedAt]) VALUES (1, 1, N'admin', N'NOT_A_VALID_PASSWORD_HASH', N'Quản trị viên', N'admin@example.com', N'0900000001', NULL, NULL, 0, CAST(N'2026-11-30T17:18:50.3901501' AS DateTime2))
INSERT [dbo].[Accounts] ([Id], [RoleId], [Username], [PasswordHash], [FullName], [Email], [Phone], [Address], [Avatar], [IsActive], [CreatedAt]) VALUES (2, 2, N'customer01', N'NOT_A_VALID_PASSWORD_HASH', N'Nguyễn Văn An', N'an@example.com', N'0900000002', NULL, NULL, 0, CAST(N'2026-11-30T17:18:50.3901501' AS DateTime2))
INSERT [dbo].[Accounts] ([Id], [RoleId], [Username], [PasswordHash], [FullName], [Email], [Phone], [Address], [Avatar], [IsActive], [CreatedAt]) VALUES (3, 2, N'customer02', N'NOT_A_VALID_PASSWORD_HASH', N'Trần Minh Anh', N'anh@example.com', N'0900000003', NULL, NULL, 0, CAST(N'2026-11-30T17:18:50.3901501' AS DateTime2))
SET IDENTITY_INSERT [dbo].[Accounts] OFF
GO
SET IDENTITY_INSERT [dbo].[Amenities] ON 

INSERT [dbo].[Amenities] ([Id], [Name], [Icon], [IsActive]) VALUES (1, N'Bãi đỗ xe', NULL, 1)
INSERT [dbo].[Amenities] ([Id], [Name], [Icon], [IsActive]) VALUES (2, N'An ninh', NULL, 1)
INSERT [dbo].[Amenities] ([Id], [Name], [Icon], [IsActive]) VALUES (3, N'Công viên', NULL, 1)
INSERT [dbo].[Amenities] ([Id], [Name], [Icon], [IsActive]) VALUES (4, N'Hồ bơi', NULL, 1)
INSERT [dbo].[Amenities] ([Id], [Name], [Icon], [IsActive]) VALUES (5, N'Phòng gym', NULL, 1)
INSERT [dbo].[Amenities] ([Id], [Name], [Icon], [IsActive]) VALUES (6, N'Thang máy', NULL, 1)
INSERT [dbo].[Amenities] ([Id], [Name], [Icon], [IsActive]) VALUES (7, N'Siêu thị', NULL, 1)
INSERT [dbo].[Amenities] ([Id], [Name], [Icon], [IsActive]) VALUES (8, N'Trường học gần', NULL, 1)
INSERT [dbo].[Amenities] ([Id], [Name], [Icon], [IsActive]) VALUES (9, N'Ban công', NULL, 1)
INSERT [dbo].[Amenities] ([Id], [Name], [Icon], [IsActive]) VALUES (10, N'Sân vườn', NULL, 1)
SET IDENTITY_INSERT [dbo].[Amenities] OFF
GO
SET IDENTITY_INSERT [dbo].[CartDetails] ON 

INSERT [dbo].[CartDetails] ([Id], [CartId], [PropertyId], [AddedAt]) VALUES (1, 1, 2, CAST(N'2026-11-30T17:18:50.4177856' AS DateTime2))
INSERT [dbo].[CartDetails] ([Id], [CartId], [PropertyId], [AddedAt]) VALUES (2, 1, 7, CAST(N'2026-11-30T17:18:50.4177856' AS DateTime2))
INSERT [dbo].[CartDetails] ([Id], [CartId], [PropertyId], [AddedAt]) VALUES (3, 2, 17, CAST(N'2026-11-30T17:18:50.4177856' AS DateTime2))
SET IDENTITY_INSERT [dbo].[CartDetails] OFF
GO
SET IDENTITY_INSERT [dbo].[Carts] ON 

INSERT [dbo].[Carts] ([Id], [AccountId], [CreatedAt], [UpdatedAt]) VALUES (1, 2, CAST(N'2026-11-30T17:18:50.4177856' AS DateTime2), NULL)
INSERT [dbo].[Carts] ([Id], [AccountId], [CreatedAt], [UpdatedAt]) VALUES (2, 3, CAST(N'2026-11-30T17:18:50.4177856' AS DateTime2), NULL)
SET IDENTITY_INSERT [dbo].[Carts] OFF
GO
SET IDENTITY_INSERT [dbo].[Categories] ON 

INSERT [dbo].[Categories] ([Id], [Name], [Slug], [Description], [Image], [IsActive]) VALUES (1, N'Căn hộ', N'can-ho', NULL, NULL, 1)
INSERT [dbo].[Categories] ([Id], [Name], [Slug], [Description], [Image], [IsActive]) VALUES (2, N'Nhà phố', N'nha-pho', NULL, NULL, 1)
INSERT [dbo].[Categories] ([Id], [Name], [Slug], [Description], [Image], [IsActive]) VALUES (3, N'Biệt thự', N'biet-thu', NULL, NULL, 1)
INSERT [dbo].[Categories] ([Id], [Name], [Slug], [Description], [Image], [IsActive]) VALUES (4, N'Đất nền', N'dat-nen', NULL, NULL, 1)
INSERT [dbo].[Categories] ([Id], [Name], [Slug], [Description], [Image], [IsActive]) VALUES (5, N'Văn phòng', N'van-phong', NULL, NULL, 1)
INSERT [dbo].[Categories] ([Id], [Name], [Slug], [Description], [Image], [IsActive]) VALUES (6, N'Mặt bằng', N'mat-bang', NULL, NULL, 1)
SET IDENTITY_INSERT [dbo].[Categories] OFF
GO
SET IDENTITY_INSERT [dbo].[Favorites] ON 

INSERT [dbo].[Favorites] ([Id], [AccountId], [PropertyId], [CreatedAt]) VALUES (1, 2, 2, CAST(N'2026-11-30T17:18:50.4291427' AS DateTime2))
INSERT [dbo].[Favorites] ([Id], [AccountId], [PropertyId], [CreatedAt]) VALUES (2, 2, 12, CAST(N'2026-11-30T17:18:50.4291427' AS DateTime2))
INSERT [dbo].[Favorites] ([Id], [AccountId], [PropertyId], [CreatedAt]) VALUES (3, 3, 17, CAST(N'2026-11-30T17:18:50.4291427' AS DateTime2))
INSERT [dbo].[Favorites] ([Id], [AccountId], [PropertyId], [CreatedAt]) VALUES (4, 3, 8, CAST(N'2026-11-30T17:18:50.4291427' AS DateTime2))
SET IDENTITY_INSERT [dbo].[Favorites] OFF
GO
SET IDENTITY_INSERT [dbo].[OrderDetails] ON 

INSERT [dbo].[OrderDetails] ([Id], [OrderId], [PropertyId], [PropertyName], [UnitPrice], [DiscountAmount]) VALUES (1, 1, 1, N'Căn hộ Thủ Đức - mẫu 1', CAST(2050000000.00 AS Decimal(18, 2)), CAST(0.00 AS Decimal(18, 2)))
INSERT [dbo].[OrderDetails] ([Id], [OrderId], [PropertyId], [PropertyName], [UnitPrice], [DiscountAmount]) VALUES (2, 2, 6, N'Nhà phố Bình Thạnh - mẫu 1', CAST(4750000000.00 AS Decimal(18, 2)), CAST(0.00 AS Decimal(18, 2)))
INSERT [dbo].[OrderDetails] ([Id], [OrderId], [PropertyId], [PropertyName], [UnitPrice], [DiscountAmount]) VALUES (3, 3, 11, N'Biệt thự Quận 7 - mẫu 1', CAST(12250000000.00 AS Decimal(18, 2)), CAST(0.00 AS Decimal(18, 2)))
SET IDENTITY_INSERT [dbo].[OrderDetails] OFF
GO
SET IDENTITY_INSERT [dbo].[Orders] ON 

INSERT [dbo].[Orders] ([Id], [AccountId], [OrderCode], [CustomerName], [CustomerPhone], [CustomerEmail], [CustomerAddress], [TotalAmount], [DepositAmount], [PaymentMethod], [PaymentStatus], [Status], [Note], [CreatedAt], [UpdatedAt]) VALUES (1, 2, N'RE0001', N'Nguyễn Văn An', N'0900000002', N'an@example.com', NULL, CAST(2050000000.00 AS Decimal(18, 2)), CAST(205000000.00 AS Decimal(18, 2)), N'Chuyển khoản', 1, 2, NULL, CAST(N'2026-11-30T17:18:50.4278060' AS DateTime2), NULL)
INSERT [dbo].[Orders] ([Id], [AccountId], [OrderCode], [CustomerName], [CustomerPhone], [CustomerEmail], [CustomerAddress], [TotalAmount], [DepositAmount], [PaymentMethod], [PaymentStatus], [Status], [Note], [CreatedAt], [UpdatedAt]) VALUES (2, 3, N'RE0002', N'Trần Minh Anh', N'0900000003', N'anh@example.com', NULL, CAST(4750000000.00 AS Decimal(18, 2)), CAST(475000000.00 AS Decimal(18, 2)), N'Chuyển khoản', 2, 3, NULL, CAST(N'2026-11-30T17:18:50.4278060' AS DateTime2), NULL)
INSERT [dbo].[Orders] ([Id], [AccountId], [OrderCode], [CustomerName], [CustomerPhone], [CustomerEmail], [CustomerAddress], [TotalAmount], [DepositAmount], [PaymentMethod], [PaymentStatus], [Status], [Note], [CreatedAt], [UpdatedAt]) VALUES (3, 2, N'RE0003', N'Nguyễn Văn An', N'0900000002', N'an@example.com', NULL, CAST(12250000000.00 AS Decimal(18, 2)), CAST(0.00 AS Decimal(18, 2)), N'Chuyển khoản', 0, 0, NULL, CAST(N'2026-11-30T17:18:50.4278060' AS DateTime2), NULL)
SET IDENTITY_INSERT [dbo].[Orders] OFF
GO
SET IDENTITY_INSERT [dbo].[Promotions] ON 

INSERT [dbo].[Promotions] ([Id], [Name], [Description], [DiscountPercent], [StartDate], [EndDate], [IsActive]) VALUES (1, N'Ưu đãi căn hộ', N'Khuyến mãi mẫu', CAST(3.00 AS Decimal(5, 2)), CAST(N'2026-11-25T17:18:50.4187852' AS DateTime2), CAST(N'2026-12-30T17:18:50.4187852' AS DateTime2), 1)
INSERT [dbo].[Promotions] ([Id], [Name], [Description], [DiscountPercent], [StartDate], [EndDate], [IsActive]) VALUES (2, N'Ưu đãi nhà phố', N'Khuyến mãi mẫu', CAST(2.00 AS Decimal(5, 2)), CAST(N'2026-11-25T17:18:50.4187852' AS DateTime2), CAST(N'2027-01-14T17:18:50.4187852' AS DateTime2), 1)
INSERT [dbo].[Promotions] ([Id], [Name], [Description], [DiscountPercent], [StartDate], [EndDate], [IsActive]) VALUES (3, N'Ưu đãi đã kết thúc', N'Kiểm thử hết hạn', CAST(5.00 AS Decimal(5, 2)), CAST(N'2026-10-01T17:18:50.4187852' AS DateTime2), CAST(N'2026-11-29T17:18:50.4187852' AS DateTime2), 1)
SET IDENTITY_INSERT [dbo].[Promotions] OFF
GO
SET IDENTITY_INSERT [dbo].[Properties] ON 

INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (1, 1, N'Căn hộ Thủ Đức - mẫu 1', N'can-ho-1', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(2050000000.00 AS Decimal(18, 2)), CAST(55.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 1, Thủ Đức', N'TP. Hồ Chí Minh', N'Thủ Đức', NULL, 3, 2, 0, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/can-ho-1-1.jpg', 2, 0, 15, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (2, 1, N'Căn hộ Thủ Đức - mẫu 2', N'can-ho-2', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(2300000000.00 AS Decimal(18, 2)), CAST(65.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 2, Thủ Đức', N'TP. Hồ Chí Minh', N'Thủ Đức', NULL, 4, 2, 0, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/can-ho-2-1.jpg', 1, 1, 30, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (3, 1, N'Căn hộ Thủ Đức - mẫu 3', N'can-ho-3', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(2550000000.00 AS Decimal(18, 2)), CAST(75.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 3, Thủ Đức', N'TP. Hồ Chí Minh', N'Thủ Đức', NULL, 2, 2, 0, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/can-ho-3-1.jpg', 1, 0, 45, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (4, 1, N'Căn hộ Thủ Đức - mẫu 4', N'can-ho-4', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(2800000000.00 AS Decimal(18, 2)), CAST(85.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 4, Thủ Đức', N'TP. Hồ Chí Minh', N'Thủ Đức', NULL, 3, 2, 0, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/can-ho-4-1.jpg', 1, 1, 60, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (5, 1, N'Căn hộ Thủ Đức - mẫu 5', N'can-ho-5', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(3050000000.00 AS Decimal(18, 2)), CAST(95.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 5, Thủ Đức', N'TP. Hồ Chí Minh', N'Thủ Đức', NULL, 4, 2, 0, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/can-ho-5-1.jpg', 1, 0, 75, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (6, 2, N'Nhà phố Bình Thạnh - mẫu 1', N'nha-pho-1', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(4750000000.00 AS Decimal(18, 2)), CAST(75.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 1, Bình Thạnh', N'TP. Hồ Chí Minh', N'Bình Thạnh', NULL, 3, 2, 3, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/nha-pho-1-1.jpg', 3, 0, 15, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (7, 2, N'Nhà phố Bình Thạnh - mẫu 2', N'nha-pho-2', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(5000000000.00 AS Decimal(18, 2)), CAST(85.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 2, Bình Thạnh', N'TP. Hồ Chí Minh', N'Bình Thạnh', NULL, 4, 2, 3, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/nha-pho-2-1.jpg', 1, 1, 30, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (8, 2, N'Nhà phố Bình Thạnh - mẫu 3', N'nha-pho-3', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(5250000000.00 AS Decimal(18, 2)), CAST(95.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 3, Bình Thạnh', N'TP. Hồ Chí Minh', N'Bình Thạnh', NULL, 2, 2, 3, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/nha-pho-3-1.jpg', 1, 0, 45, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (9, 2, N'Nhà phố Bình Thạnh - mẫu 4', N'nha-pho-4', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(5500000000.00 AS Decimal(18, 2)), CAST(105.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 4, Bình Thạnh', N'TP. Hồ Chí Minh', N'Bình Thạnh', NULL, 3, 2, 3, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/nha-pho-4-1.jpg', 1, 1, 60, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (10, 2, N'Nhà phố Bình Thạnh - mẫu 5', N'nha-pho-5', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(5750000000.00 AS Decimal(18, 2)), CAST(115.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 5, Bình Thạnh', N'TP. Hồ Chí Minh', N'Bình Thạnh', NULL, 4, 2, 3, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/nha-pho-5-1.jpg', 1, 0, 75, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (11, 3, N'Biệt thự Quận 7 - mẫu 1', N'biet-thu-1', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(12250000000.00 AS Decimal(18, 2)), CAST(190.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 1, Quận 7', N'TP. Hồ Chí Minh', N'Quận 7', NULL, 3, 2, 3, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/biet-thu-1-1.jpg', 1, 0, 15, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (12, 3, N'Biệt thự Quận 7 - mẫu 2', N'biet-thu-2', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(12500000000.00 AS Decimal(18, 2)), CAST(200.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 2, Quận 7', N'TP. Hồ Chí Minh', N'Quận 7', NULL, 4, 2, 3, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/biet-thu-2-1.jpg', 1, 1, 30, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (13, 3, N'Biệt thự Quận 7 - mẫu 3', N'biet-thu-3', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(12750000000.00 AS Decimal(18, 2)), CAST(210.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 3, Quận 7', N'TP. Hồ Chí Minh', N'Quận 7', NULL, 2, 2, 3, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/biet-thu-3-1.jpg', 1, 0, 45, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (14, 3, N'Biệt thự Quận 7 - mẫu 4', N'biet-thu-4', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(13000000000.00 AS Decimal(18, 2)), CAST(220.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 4, Quận 7', N'TP. Hồ Chí Minh', N'Quận 7', NULL, 3, 2, 3, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/biet-thu-4-1.jpg', 1, 1, 60, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (15, 3, N'Biệt thự Quận 7 - mẫu 5', N'biet-thu-5', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(13250000000.00 AS Decimal(18, 2)), CAST(230.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 5, Quận 7', N'TP. Hồ Chí Minh', N'Quận 7', NULL, 4, 2, 3, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/biet-thu-5-1.jpg', 1, 0, 75, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (16, 4, N'Đất nền Củ Chi - mẫu 1', N'dat-nen-1', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(1150000000.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 1, Củ Chi', N'TP. Hồ Chí Minh', N'Củ Chi', NULL, 0, 0, 0, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/dat-nen-1-1.jpg', 1, 0, 15, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (17, 4, N'Đất nền Củ Chi - mẫu 2', N'dat-nen-2', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(1400000000.00 AS Decimal(18, 2)), CAST(110.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 2, Củ Chi', N'TP. Hồ Chí Minh', N'Củ Chi', NULL, 0, 0, 0, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/dat-nen-2-1.jpg', 1, 1, 30, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (18, 4, N'Đất nền Củ Chi - mẫu 3', N'dat-nen-3', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(1650000000.00 AS Decimal(18, 2)), CAST(120.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 3, Củ Chi', N'TP. Hồ Chí Minh', N'Củ Chi', NULL, 0, 0, 0, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/dat-nen-3-1.jpg', 1, 0, 45, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (19, 4, N'Đất nền Củ Chi - mẫu 4', N'dat-nen-4', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(1900000000.00 AS Decimal(18, 2)), CAST(130.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 4, Củ Chi', N'TP. Hồ Chí Minh', N'Củ Chi', NULL, 0, 0, 0, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/dat-nen-4-1.jpg', 1, 1, 60, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (20, 4, N'Đất nền Củ Chi - mẫu 5', N'dat-nen-5', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(2150000000.00 AS Decimal(18, 2)), CAST(140.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 5, Củ Chi', N'TP. Hồ Chí Minh', N'Củ Chi', NULL, 0, 0, 0, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/dat-nen-5-1.jpg', 1, 0, 75, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (21, 5, N'Văn phòng Quận 1 - mẫu 1', N'van-phong-1', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(6250000000.00 AS Decimal(18, 2)), CAST(90.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 1, Quận 1', N'TP. Hồ Chí Minh', N'Quận 1', NULL, 0, 2, 0, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/van-phong-1-1.jpg', 1, 0, 15, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (22, 5, N'Văn phòng Quận 1 - mẫu 2', N'van-phong-2', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(6500000000.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 2, Quận 1', N'TP. Hồ Chí Minh', N'Quận 1', NULL, 0, 2, 0, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/van-phong-2-1.jpg', 1, 1, 30, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (23, 5, N'Văn phòng Quận 1 - mẫu 3', N'van-phong-3', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(6750000000.00 AS Decimal(18, 2)), CAST(110.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 3, Quận 1', N'TP. Hồ Chí Minh', N'Quận 1', NULL, 0, 2, 0, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/van-phong-3-1.jpg', 1, 0, 45, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (24, 5, N'Văn phòng Quận 1 - mẫu 4', N'van-phong-4', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(7000000000.00 AS Decimal(18, 2)), CAST(120.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 4, Quận 1', N'TP. Hồ Chí Minh', N'Quận 1', NULL, 0, 2, 0, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/van-phong-4-1.jpg', 1, 1, 60, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (25, 5, N'Văn phòng Quận 1 - mẫu 5', N'van-phong-5', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(7250000000.00 AS Decimal(18, 2)), CAST(130.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 5, Quận 1', N'TP. Hồ Chí Minh', N'Quận 1', NULL, 0, 2, 0, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/van-phong-5-1.jpg', 1, 0, 75, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (26, 6, N'Mặt bằng Tân Phú - mẫu 1', N'mat-bang-1', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(3250000000.00 AS Decimal(18, 2)), CAST(60.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 1, Tân Phú', N'TP. Hồ Chí Minh', N'Tân Phú', NULL, 0, 2, 0, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/mat-bang-1-1.jpg', 1, 0, 15, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (27, 6, N'Mặt bằng Tân Phú - mẫu 2', N'mat-bang-2', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(3500000000.00 AS Decimal(18, 2)), CAST(70.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 2, Tân Phú', N'TP. Hồ Chí Minh', N'Tân Phú', NULL, 0, 2, 0, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/mat-bang-2-1.jpg', 1, 1, 30, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (28, 6, N'Mặt bằng Tân Phú - mẫu 3', N'mat-bang-3', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(3750000000.00 AS Decimal(18, 2)), CAST(80.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 3, Tân Phú', N'TP. Hồ Chí Minh', N'Tân Phú', NULL, 0, 2, 0, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/mat-bang-3-1.jpg', 1, 0, 45, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (29, 6, N'Mặt bằng Tân Phú - mẫu 4', N'mat-bang-4', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(4000000000.00 AS Decimal(18, 2)), CAST(90.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 4, Tân Phú', N'TP. Hồ Chí Minh', N'Tân Phú', NULL, 0, 2, 0, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/mat-bang-4-1.jpg', 1, 1, 60, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
INSERT [dbo].[Properties] ([Id], [CategoryId], [Name], [Slug], [Description], [Price], [Area], [Address], [Province], [District], [Ward], [Bedrooms], [Bathrooms], [Floors], [Direction], [LegalStatus], [Thumbnail], [Status], [IsFeatured], [ViewCount], [CreatedAt], [UpdatedAt]) VALUES (30, 6, N'Mặt bằng Tân Phú - mẫu 5', N'mat-bang-5', N'Tin đăng minh họa phục vụ kiểm thử, không phải tài sản đang rao bán thực tế.', CAST(4250000000.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(10, 2)), N'Địa chỉ minh họa 5, Tân Phú', N'TP. Hồ Chí Minh', N'Tân Phú', NULL, 0, 2, 0, NULL, N'Thông tin pháp lý mẫu', N'/images/properties/mat-bang-5-1.jpg', 1, 0, 75, CAST(N'2026-11-30T17:18:50.3999575' AS DateTime2), NULL)
SET IDENTITY_INSERT [dbo].[Properties] OFF
GO
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (1, 1)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (2, 1)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (10, 1)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (11, 1)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (12, 1)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (13, 1)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (21, 1)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (22, 1)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (23, 1)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (24, 1)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (1, 2)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (9, 2)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (10, 2)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (11, 2)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (12, 2)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (20, 2)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (21, 2)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (22, 2)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (23, 2)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (8, 3)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (9, 3)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (10, 3)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (11, 3)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (19, 3)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (20, 3)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (21, 3)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (22, 3)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (30, 3)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (7, 4)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (8, 4)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (9, 4)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (18, 4)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (19, 4)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (20, 4)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (29, 4)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (30, 4)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (6, 5)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (7, 5)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (8, 5)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (17, 5)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (18, 5)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (19, 5)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (28, 5)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (29, 5)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (30, 5)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (5, 6)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (6, 6)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (7, 6)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (16, 6)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (17, 6)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (18, 6)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (27, 6)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (28, 6)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (29, 6)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (4, 7)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (5, 7)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (6, 7)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (15, 7)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (16, 7)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (17, 7)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (26, 7)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (27, 7)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (28, 7)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (3, 8)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (4, 8)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (5, 8)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (14, 8)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (15, 8)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (16, 8)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (25, 8)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (26, 8)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (27, 8)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (2, 9)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (3, 9)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (4, 9)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (13, 9)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (14, 9)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (15, 9)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (24, 9)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (25, 9)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (26, 9)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (1, 10)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (2, 10)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (3, 10)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (12, 10)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (13, 10)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (14, 10)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (23, 10)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (24, 10)
INSERT [dbo].[PropertyAmenities] ([PropertyId], [AmenityId]) VALUES (25, 10)
GO
SET IDENTITY_INSERT [dbo].[PropertyImages] ON 

INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (1, 1, N'/images/properties/can-ho-1-1.jpg', N'Căn hộ Thủ Đức - mẫu 1 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (2, 1, N'/images/properties/can-ho-1-2.jpg', N'Căn hộ Thủ Đức - mẫu 1 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (3, 1, N'/images/properties/can-ho-1-3.jpg', N'Căn hộ Thủ Đức - mẫu 1 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (4, 2, N'/images/properties/can-ho-2-1.jpg', N'Căn hộ Thủ Đức - mẫu 2 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (5, 2, N'/images/properties/can-ho-2-2.jpg', N'Căn hộ Thủ Đức - mẫu 2 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (6, 2, N'/images/properties/can-ho-2-3.jpg', N'Căn hộ Thủ Đức - mẫu 2 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (7, 3, N'/images/properties/can-ho-3-1.jpg', N'Căn hộ Thủ Đức - mẫu 3 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (8, 3, N'/images/properties/can-ho-3-2.jpg', N'Căn hộ Thủ Đức - mẫu 3 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (9, 3, N'/images/properties/can-ho-3-3.jpg', N'Căn hộ Thủ Đức - mẫu 3 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (10, 4, N'/images/properties/can-ho-4-1.jpg', N'Căn hộ Thủ Đức - mẫu 4 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (11, 4, N'/images/properties/can-ho-4-2.jpg', N'Căn hộ Thủ Đức - mẫu 4 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (12, 4, N'/images/properties/can-ho-4-3.jpg', N'Căn hộ Thủ Đức - mẫu 4 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (13, 5, N'/images/properties/can-ho-5-1.jpg', N'Căn hộ Thủ Đức - mẫu 5 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (14, 5, N'/images/properties/can-ho-5-2.jpg', N'Căn hộ Thủ Đức - mẫu 5 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (15, 5, N'/images/properties/can-ho-5-3.jpg', N'Căn hộ Thủ Đức - mẫu 5 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (16, 6, N'/images/properties/nha-pho-1-1.jpg', N'Nhà phố Bình Thạnh - mẫu 1 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (17, 6, N'/images/properties/nha-pho-1-2.jpg', N'Nhà phố Bình Thạnh - mẫu 1 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (18, 6, N'/images/properties/nha-pho-1-3.jpg', N'Nhà phố Bình Thạnh - mẫu 1 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (19, 7, N'/images/properties/nha-pho-2-1.jpg', N'Nhà phố Bình Thạnh - mẫu 2 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (20, 7, N'/images/properties/nha-pho-2-2.jpg', N'Nhà phố Bình Thạnh - mẫu 2 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (21, 7, N'/images/properties/nha-pho-2-3.jpg', N'Nhà phố Bình Thạnh - mẫu 2 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (22, 8, N'/images/properties/nha-pho-3-1.jpg', N'Nhà phố Bình Thạnh - mẫu 3 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (23, 8, N'/images/properties/nha-pho-3-2.jpg', N'Nhà phố Bình Thạnh - mẫu 3 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (24, 8, N'/images/properties/nha-pho-3-3.jpg', N'Nhà phố Bình Thạnh - mẫu 3 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (25, 9, N'/images/properties/nha-pho-4-1.jpg', N'Nhà phố Bình Thạnh - mẫu 4 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (26, 9, N'/images/properties/nha-pho-4-2.jpg', N'Nhà phố Bình Thạnh - mẫu 4 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (27, 9, N'/images/properties/nha-pho-4-3.jpg', N'Nhà phố Bình Thạnh - mẫu 4 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (28, 10, N'/images/properties/nha-pho-5-1.jpg', N'Nhà phố Bình Thạnh - mẫu 5 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (29, 10, N'/images/properties/nha-pho-5-2.jpg', N'Nhà phố Bình Thạnh - mẫu 5 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (30, 10, N'/images/properties/nha-pho-5-3.jpg', N'Nhà phố Bình Thạnh - mẫu 5 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (31, 11, N'/images/properties/biet-thu-1-1.jpg', N'Biệt thự Quận 7 - mẫu 1 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (32, 11, N'/images/properties/biet-thu-1-2.jpg', N'Biệt thự Quận 7 - mẫu 1 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (33, 11, N'/images/properties/biet-thu-1-3.jpg', N'Biệt thự Quận 7 - mẫu 1 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (34, 12, N'/images/properties/biet-thu-2-1.jpg', N'Biệt thự Quận 7 - mẫu 2 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (35, 12, N'/images/properties/biet-thu-2-2.jpg', N'Biệt thự Quận 7 - mẫu 2 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (36, 12, N'/images/properties/biet-thu-2-3.jpg', N'Biệt thự Quận 7 - mẫu 2 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (37, 13, N'/images/properties/biet-thu-3-1.jpg', N'Biệt thự Quận 7 - mẫu 3 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (38, 13, N'/images/properties/biet-thu-3-2.jpg', N'Biệt thự Quận 7 - mẫu 3 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (39, 13, N'/images/properties/biet-thu-3-3.jpg', N'Biệt thự Quận 7 - mẫu 3 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (40, 14, N'/images/properties/biet-thu-4-1.jpg', N'Biệt thự Quận 7 - mẫu 4 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (41, 14, N'/images/properties/biet-thu-4-2.jpg', N'Biệt thự Quận 7 - mẫu 4 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (42, 14, N'/images/properties/biet-thu-4-3.jpg', N'Biệt thự Quận 7 - mẫu 4 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (43, 15, N'/images/properties/biet-thu-5-1.jpg', N'Biệt thự Quận 7 - mẫu 5 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (44, 15, N'/images/properties/biet-thu-5-2.jpg', N'Biệt thự Quận 7 - mẫu 5 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (45, 15, N'/images/properties/biet-thu-5-3.jpg', N'Biệt thự Quận 7 - mẫu 5 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (46, 16, N'/images/properties/dat-nen-1-1.jpg', N'Đất nền Củ Chi - mẫu 1 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (47, 16, N'/images/properties/dat-nen-1-2.jpg', N'Đất nền Củ Chi - mẫu 1 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (48, 16, N'/images/properties/dat-nen-1-3.jpg', N'Đất nền Củ Chi - mẫu 1 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (49, 17, N'/images/properties/dat-nen-2-1.jpg', N'Đất nền Củ Chi - mẫu 2 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (50, 17, N'/images/properties/dat-nen-2-2.jpg', N'Đất nền Củ Chi - mẫu 2 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (51, 17, N'/images/properties/dat-nen-2-3.jpg', N'Đất nền Củ Chi - mẫu 2 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (52, 18, N'/images/properties/dat-nen-3-1.jpg', N'Đất nền Củ Chi - mẫu 3 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (53, 18, N'/images/properties/dat-nen-3-2.jpg', N'Đất nền Củ Chi - mẫu 3 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (54, 18, N'/images/properties/dat-nen-3-3.jpg', N'Đất nền Củ Chi - mẫu 3 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (55, 19, N'/images/properties/dat-nen-4-1.jpg', N'Đất nền Củ Chi - mẫu 4 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (56, 19, N'/images/properties/dat-nen-4-2.jpg', N'Đất nền Củ Chi - mẫu 4 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (57, 19, N'/images/properties/dat-nen-4-3.jpg', N'Đất nền Củ Chi - mẫu 4 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (58, 20, N'/images/properties/dat-nen-5-1.jpg', N'Đất nền Củ Chi - mẫu 5 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (59, 20, N'/images/properties/dat-nen-5-2.jpg', N'Đất nền Củ Chi - mẫu 5 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (60, 20, N'/images/properties/dat-nen-5-3.jpg', N'Đất nền Củ Chi - mẫu 5 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (61, 21, N'/images/properties/van-phong-1-1.jpg', N'Văn phòng Quận 1 - mẫu 1 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (62, 21, N'/images/properties/van-phong-1-2.jpg', N'Văn phòng Quận 1 - mẫu 1 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (63, 21, N'/images/properties/van-phong-1-3.jpg', N'Văn phòng Quận 1 - mẫu 1 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (64, 22, N'/images/properties/van-phong-2-1.jpg', N'Văn phòng Quận 1 - mẫu 2 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (65, 22, N'/images/properties/van-phong-2-2.jpg', N'Văn phòng Quận 1 - mẫu 2 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (66, 22, N'/images/properties/van-phong-2-3.jpg', N'Văn phòng Quận 1 - mẫu 2 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (67, 23, N'/images/properties/van-phong-3-1.jpg', N'Văn phòng Quận 1 - mẫu 3 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (68, 23, N'/images/properties/van-phong-3-2.jpg', N'Văn phòng Quận 1 - mẫu 3 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (69, 23, N'/images/properties/van-phong-3-3.jpg', N'Văn phòng Quận 1 - mẫu 3 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (70, 24, N'/images/properties/van-phong-4-1.jpg', N'Văn phòng Quận 1 - mẫu 4 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (71, 24, N'/images/properties/van-phong-4-2.jpg', N'Văn phòng Quận 1 - mẫu 4 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (72, 24, N'/images/properties/van-phong-4-3.jpg', N'Văn phòng Quận 1 - mẫu 4 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (73, 25, N'/images/properties/van-phong-5-1.jpg', N'Văn phòng Quận 1 - mẫu 5 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (74, 25, N'/images/properties/van-phong-5-2.jpg', N'Văn phòng Quận 1 - mẫu 5 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (75, 25, N'/images/properties/van-phong-5-3.jpg', N'Văn phòng Quận 1 - mẫu 5 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (76, 26, N'/images/properties/mat-bang-1-1.jpg', N'Mặt bằng Tân Phú - mẫu 1 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (77, 26, N'/images/properties/mat-bang-1-2.jpg', N'Mặt bằng Tân Phú - mẫu 1 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (78, 26, N'/images/properties/mat-bang-1-3.jpg', N'Mặt bằng Tân Phú - mẫu 1 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (79, 27, N'/images/properties/mat-bang-2-1.jpg', N'Mặt bằng Tân Phú - mẫu 2 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (80, 27, N'/images/properties/mat-bang-2-2.jpg', N'Mặt bằng Tân Phú - mẫu 2 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (81, 27, N'/images/properties/mat-bang-2-3.jpg', N'Mặt bằng Tân Phú - mẫu 2 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (82, 28, N'/images/properties/mat-bang-3-1.jpg', N'Mặt bằng Tân Phú - mẫu 3 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (83, 28, N'/images/properties/mat-bang-3-2.jpg', N'Mặt bằng Tân Phú - mẫu 3 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (84, 28, N'/images/properties/mat-bang-3-3.jpg', N'Mặt bằng Tân Phú - mẫu 3 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (85, 29, N'/images/properties/mat-bang-4-1.jpg', N'Mặt bằng Tân Phú - mẫu 4 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (86, 29, N'/images/properties/mat-bang-4-2.jpg', N'Mặt bằng Tân Phú - mẫu 4 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (87, 29, N'/images/properties/mat-bang-4-3.jpg', N'Mặt bằng Tân Phú - mẫu 4 - ảnh 3', 3)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (88, 30, N'/images/properties/mat-bang-5-1.jpg', N'Mặt bằng Tân Phú - mẫu 5 - ảnh 1', 1)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (89, 30, N'/images/properties/mat-bang-5-2.jpg', N'Mặt bằng Tân Phú - mẫu 5 - ảnh 2', 2)
INSERT [dbo].[PropertyImages] ([Id], [PropertyId], [ImageUrl], [AltText], [SortOrder]) VALUES (90, 30, N'/images/properties/mat-bang-5-3.jpg', N'Mặt bằng Tân Phú - mẫu 5 - ảnh 3', 3)
SET IDENTITY_INSERT [dbo].[PropertyImages] OFF
GO
INSERT [dbo].[PropertyPromotions] ([PropertyId], [PromotionId]) VALUES (3, 1)
INSERT [dbo].[PropertyPromotions] ([PropertyId], [PromotionId]) VALUES (4, 1)
INSERT [dbo].[PropertyPromotions] ([PropertyId], [PromotionId]) VALUES (8, 2)
INSERT [dbo].[PropertyPromotions] ([PropertyId], [PromotionId]) VALUES (9, 2)
INSERT [dbo].[PropertyPromotions] ([PropertyId], [PromotionId]) VALUES (18, 3)
INSERT [dbo].[PropertyPromotions] ([PropertyId], [PromotionId]) VALUES (19, 3)
GO
SET IDENTITY_INSERT [dbo].[Roles] ON 

INSERT [dbo].[Roles] ([Id], [Name], [Description]) VALUES (1, N'Admin', N'Quản trị viên')
INSERT [dbo].[Roles] ([Id], [Name], [Description]) VALUES (2, N'User', N'Khách hàng')
SET IDENTITY_INSERT [dbo].[Roles] OFF
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Accounts__536C85E458A25194]    Script Date: 02/12/2026 0:18:37 ******/
ALTER TABLE [dbo].[Accounts] ADD UNIQUE NONCLUSTERED 
(
	[Username] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Accounts__A9D1053486B78C1F]    Script Date: 02/12/2026 0:18:37 ******/
ALTER TABLE [dbo].[Accounts] ADD UNIQUE NONCLUSTERED 
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Amenitie__737584F6A0862AEB]    Script Date: 02/12/2026 0:18:37 ******/
ALTER TABLE [dbo].[Amenities] ADD UNIQUE NONCLUSTERED 
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ_CartDetails]    Script Date: 02/12/2026 0:18:37 ******/
ALTER TABLE [dbo].[CartDetails] ADD  CONSTRAINT [UQ_CartDetails] UNIQUE NONCLUSTERED 
(
	[CartId] ASC,
	[PropertyId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_CartDetails_PropertyId]    Script Date: 02/12/2026 0:18:37 ******/
CREATE NONCLUSTERED INDEX [IX_CartDetails_PropertyId] ON [dbo].[CartDetails]
(
	[PropertyId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ__Carts__349DA5A7D9EF9613]    Script Date: 02/12/2026 0:18:37 ******/
ALTER TABLE [dbo].[Carts] ADD UNIQUE NONCLUSTERED 
(
	[AccountId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Categori__737584F6677DE057]    Script Date: 02/12/2026 0:18:37 ******/
ALTER TABLE [dbo].[Categories] ADD UNIQUE NONCLUSTERED 
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Categori__BC7B5FB630DD023E]    Script Date: 02/12/2026 0:18:37 ******/
ALTER TABLE [dbo].[Categories] ADD UNIQUE NONCLUSTERED 
(
	[Slug] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ_Favorites]    Script Date: 02/12/2026 0:18:37 ******/
ALTER TABLE [dbo].[Favorites] ADD  CONSTRAINT [UQ_Favorites] UNIQUE NONCLUSTERED 
(
	[AccountId] ASC,
	[PropertyId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Favorites_PropertyId]    Script Date: 02/12/2026 0:18:37 ******/
CREATE NONCLUSTERED INDEX [IX_Favorites_PropertyId] ON [dbo].[Favorites]
(
	[PropertyId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ_OrderDetails]    Script Date: 02/12/2026 0:18:37 ******/
ALTER TABLE [dbo].[OrderDetails] ADD  CONSTRAINT [UQ_OrderDetails] UNIQUE NONCLUSTERED 
(
	[OrderId] ASC,
	[PropertyId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_OrderDetails_PropertyId]    Script Date: 02/12/2026 0:18:37 ******/
CREATE NONCLUSTERED INDEX [IX_OrderDetails_PropertyId] ON [dbo].[OrderDetails]
(
	[PropertyId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Orders__999B522902CF61A6]    Script Date: 02/12/2026 0:18:37 ******/
ALTER TABLE [dbo].[Orders] ADD UNIQUE NONCLUSTERED 
(
	[OrderCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Orders_AccountId]    Script Date: 02/12/2026 0:18:37 ******/
CREATE NONCLUSTERED INDEX [IX_Orders_AccountId] ON [dbo].[Orders]
(
	[AccountId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Orders_Status]    Script Date: 02/12/2026 0:18:37 ******/
CREATE NONCLUSTERED INDEX [IX_Orders_Status] ON [dbo].[Orders]
(
	[Status] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Properti__BC7B5FB6AC09DA5A]    Script Date: 02/12/2026 0:18:37 ******/
ALTER TABLE [dbo].[Properties] ADD UNIQUE NONCLUSTERED 
(
	[Slug] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Properties_Area]    Script Date: 02/12/2026 0:18:37 ******/
CREATE NONCLUSTERED INDEX [IX_Properties_Area] ON [dbo].[Properties]
(
	[Area] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Properties_CategoryId]    Script Date: 02/12/2026 0:18:37 ******/
CREATE NONCLUSTERED INDEX [IX_Properties_CategoryId] ON [dbo].[Properties]
(
	[CategoryId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Properties_CreatedAt]    Script Date: 02/12/2026 0:18:37 ******/
CREATE NONCLUSTERED INDEX [IX_Properties_CreatedAt] ON [dbo].[Properties]
(
	[CreatedAt] DESC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_Properties_Location]    Script Date: 02/12/2026 0:18:37 ******/
CREATE NONCLUSTERED INDEX [IX_Properties_Location] ON [dbo].[Properties]
(
	[Province] ASC,
	[District] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Properties_Price]    Script Date: 02/12/2026 0:18:37 ******/
CREATE NONCLUSTERED INDEX [IX_Properties_Price] ON [dbo].[Properties]
(
	[Price] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Properties_Status_Featured]    Script Date: 02/12/2026 0:18:37 ******/
CREATE NONCLUSTERED INDEX [IX_Properties_Status_Featured] ON [dbo].[Properties]
(
	[Status] ASC,
	[IsFeatured] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_PropertyAmenities_AmenityId]    Script Date: 02/12/2026 0:18:37 ******/
CREATE NONCLUSTERED INDEX [IX_PropertyAmenities_AmenityId] ON [dbo].[PropertyAmenities]
(
	[AmenityId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_PropertyImages_PropertyId]    Script Date: 02/12/2026 0:18:37 ******/
CREATE NONCLUSTERED INDEX [IX_PropertyImages_PropertyId] ON [dbo].[PropertyImages]
(
	[PropertyId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_PropertyPromotions_PromotionId]    Script Date: 02/12/2026 0:18:37 ******/
CREATE NONCLUSTERED INDEX [IX_PropertyPromotions_PromotionId] ON [dbo].[PropertyPromotions]
(
	[PromotionId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Roles__737584F6587EB347]    Script Date: 02/12/2026 0:18:37 ******/
ALTER TABLE [dbo].[Roles] ADD UNIQUE NONCLUSTERED 
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Accounts] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Accounts] ADD  DEFAULT (sysdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Amenities] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[CartDetails] ADD  DEFAULT (sysdatetime()) FOR [AddedAt]
GO
ALTER TABLE [dbo].[Carts] ADD  DEFAULT (sysdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Categories] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Favorites] ADD  DEFAULT (sysdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[OrderDetails] ADD  DEFAULT ((0)) FOR [DiscountAmount]
GO
ALTER TABLE [dbo].[Orders] ADD  DEFAULT ((0)) FOR [TotalAmount]
GO
ALTER TABLE [dbo].[Orders] ADD  DEFAULT ((0)) FOR [DepositAmount]
GO
ALTER TABLE [dbo].[Orders] ADD  DEFAULT ((0)) FOR [PaymentStatus]
GO
ALTER TABLE [dbo].[Orders] ADD  DEFAULT ((0)) FOR [Status]
GO
ALTER TABLE [dbo].[Orders] ADD  DEFAULT (sysdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Promotions] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Properties] ADD  DEFAULT ((0)) FOR [Bedrooms]
GO
ALTER TABLE [dbo].[Properties] ADD  DEFAULT ((0)) FOR [Bathrooms]
GO
ALTER TABLE [dbo].[Properties] ADD  DEFAULT ((0)) FOR [Floors]
GO
ALTER TABLE [dbo].[Properties] ADD  DEFAULT ((1)) FOR [Status]
GO
ALTER TABLE [dbo].[Properties] ADD  DEFAULT ((0)) FOR [IsFeatured]
GO
ALTER TABLE [dbo].[Properties] ADD  DEFAULT ((0)) FOR [ViewCount]
GO
ALTER TABLE [dbo].[Properties] ADD  DEFAULT (sysdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[PropertyImages] ADD  DEFAULT ((0)) FOR [SortOrder]
GO
ALTER TABLE [dbo].[Accounts]  WITH CHECK ADD  CONSTRAINT [FK_Accounts_Roles] FOREIGN KEY([RoleId])
REFERENCES [dbo].[Roles] ([Id])
GO
ALTER TABLE [dbo].[Accounts] CHECK CONSTRAINT [FK_Accounts_Roles]
GO
ALTER TABLE [dbo].[CartDetails]  WITH CHECK ADD  CONSTRAINT [FK_CartDetails_Carts] FOREIGN KEY([CartId])
REFERENCES [dbo].[Carts] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[CartDetails] CHECK CONSTRAINT [FK_CartDetails_Carts]
GO
ALTER TABLE [dbo].[CartDetails]  WITH CHECK ADD  CONSTRAINT [FK_CartDetails_Properties] FOREIGN KEY([PropertyId])
REFERENCES [dbo].[Properties] ([Id])
GO
ALTER TABLE [dbo].[CartDetails] CHECK CONSTRAINT [FK_CartDetails_Properties]
GO
ALTER TABLE [dbo].[Carts]  WITH CHECK ADD  CONSTRAINT [FK_Carts_Accounts] FOREIGN KEY([AccountId])
REFERENCES [dbo].[Accounts] ([Id])
GO
ALTER TABLE [dbo].[Carts] CHECK CONSTRAINT [FK_Carts_Accounts]
GO
ALTER TABLE [dbo].[Favorites]  WITH CHECK ADD  CONSTRAINT [FK_Favorites_Accounts] FOREIGN KEY([AccountId])
REFERENCES [dbo].[Accounts] ([Id])
GO
ALTER TABLE [dbo].[Favorites] CHECK CONSTRAINT [FK_Favorites_Accounts]
GO
ALTER TABLE [dbo].[Favorites]  WITH CHECK ADD  CONSTRAINT [FK_Favorites_Properties] FOREIGN KEY([PropertyId])
REFERENCES [dbo].[Properties] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[Favorites] CHECK CONSTRAINT [FK_Favorites_Properties]
GO
ALTER TABLE [dbo].[OrderDetails]  WITH CHECK ADD  CONSTRAINT [FK_OrderDetails_Orders] FOREIGN KEY([OrderId])
REFERENCES [dbo].[Orders] ([Id])
GO
ALTER TABLE [dbo].[OrderDetails] CHECK CONSTRAINT [FK_OrderDetails_Orders]
GO
ALTER TABLE [dbo].[OrderDetails]  WITH CHECK ADD  CONSTRAINT [FK_OrderDetails_Properties] FOREIGN KEY([PropertyId])
REFERENCES [dbo].[Properties] ([Id])
GO
ALTER TABLE [dbo].[OrderDetails] CHECK CONSTRAINT [FK_OrderDetails_Properties]
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD  CONSTRAINT [FK_Orders_Accounts] FOREIGN KEY([AccountId])
REFERENCES [dbo].[Accounts] ([Id])
GO
ALTER TABLE [dbo].[Orders] CHECK CONSTRAINT [FK_Orders_Accounts]
GO
ALTER TABLE [dbo].[Properties]  WITH CHECK ADD  CONSTRAINT [FK_Properties_Categories] FOREIGN KEY([CategoryId])
REFERENCES [dbo].[Categories] ([Id])
GO
ALTER TABLE [dbo].[Properties] CHECK CONSTRAINT [FK_Properties_Categories]
GO
ALTER TABLE [dbo].[PropertyAmenities]  WITH CHECK ADD  CONSTRAINT [FK_PropertyAmenities_Amenities] FOREIGN KEY([AmenityId])
REFERENCES [dbo].[Amenities] ([Id])
GO
ALTER TABLE [dbo].[PropertyAmenities] CHECK CONSTRAINT [FK_PropertyAmenities_Amenities]
GO
ALTER TABLE [dbo].[PropertyAmenities]  WITH CHECK ADD  CONSTRAINT [FK_PropertyAmenities_Properties] FOREIGN KEY([PropertyId])
REFERENCES [dbo].[Properties] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[PropertyAmenities] CHECK CONSTRAINT [FK_PropertyAmenities_Properties]
GO
ALTER TABLE [dbo].[PropertyImages]  WITH CHECK ADD  CONSTRAINT [FK_PropertyImages_Properties] FOREIGN KEY([PropertyId])
REFERENCES [dbo].[Properties] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[PropertyImages] CHECK CONSTRAINT [FK_PropertyImages_Properties]
GO
ALTER TABLE [dbo].[PropertyPromotions]  WITH CHECK ADD  CONSTRAINT [FK_PropertyPromotions_Promotions] FOREIGN KEY([PromotionId])
REFERENCES [dbo].[Promotions] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[PropertyPromotions] CHECK CONSTRAINT [FK_PropertyPromotions_Promotions]
GO
ALTER TABLE [dbo].[PropertyPromotions]  WITH CHECK ADD  CONSTRAINT [FK_PropertyPromotions_Properties] FOREIGN KEY([PropertyId])
REFERENCES [dbo].[Properties] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[PropertyPromotions] CHECK CONSTRAINT [FK_PropertyPromotions_Properties]
GO
ALTER TABLE [dbo].[OrderDetails]  WITH CHECK ADD  CONSTRAINT [CK_OrderDetails_Discount] CHECK  (([DiscountAmount]>=(0) AND [DiscountAmount]<=[UnitPrice]))
GO
ALTER TABLE [dbo].[OrderDetails] CHECK CONSTRAINT [CK_OrderDetails_Discount]
GO
ALTER TABLE [dbo].[OrderDetails]  WITH CHECK ADD  CONSTRAINT [CK_OrderDetails_Price] CHECK  (([UnitPrice]>(0)))
GO
ALTER TABLE [dbo].[OrderDetails] CHECK CONSTRAINT [CK_OrderDetails_Price]
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD  CONSTRAINT [CK_Orders_DepositAmount] CHECK  (([DepositAmount]>=(0) AND [DepositAmount]<=[TotalAmount]))
GO
ALTER TABLE [dbo].[Orders] CHECK CONSTRAINT [CK_Orders_DepositAmount]
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD  CONSTRAINT [CK_Orders_PaymentStatus] CHECK  (([PaymentStatus]=(3) OR [PaymentStatus]=(2) OR [PaymentStatus]=(1) OR [PaymentStatus]=(0)))
GO
ALTER TABLE [dbo].[Orders] CHECK CONSTRAINT [CK_Orders_PaymentStatus]
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD  CONSTRAINT [CK_Orders_Status] CHECK  (([Status]=(4) OR [Status]=(3) OR [Status]=(2) OR [Status]=(1) OR [Status]=(0)))
GO
ALTER TABLE [dbo].[Orders] CHECK CONSTRAINT [CK_Orders_Status]
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD  CONSTRAINT [CK_Orders_TotalAmount] CHECK  (([TotalAmount]>=(0)))
GO
ALTER TABLE [dbo].[Orders] CHECK CONSTRAINT [CK_Orders_TotalAmount]
GO
ALTER TABLE [dbo].[Promotions]  WITH CHECK ADD  CONSTRAINT [CK_Promotions_Date] CHECK  (([EndDate]>[StartDate]))
GO
ALTER TABLE [dbo].[Promotions] CHECK CONSTRAINT [CK_Promotions_Date]
GO
ALTER TABLE [dbo].[Promotions]  WITH CHECK ADD  CONSTRAINT [CK_Promotions_Discount] CHECK  (([DiscountPercent]>(0) AND [DiscountPercent]<=(100)))
GO
ALTER TABLE [dbo].[Promotions] CHECK CONSTRAINT [CK_Promotions_Discount]
GO
ALTER TABLE [dbo].[Properties]  WITH CHECK ADD  CONSTRAINT [CK_Properties_Area] CHECK  (([Area]>(0)))
GO
ALTER TABLE [dbo].[Properties] CHECK CONSTRAINT [CK_Properties_Area]
GO
ALTER TABLE [dbo].[Properties]  WITH CHECK ADD  CONSTRAINT [CK_Properties_Bathrooms] CHECK  (([Bathrooms]>=(0)))
GO
ALTER TABLE [dbo].[Properties] CHECK CONSTRAINT [CK_Properties_Bathrooms]
GO
ALTER TABLE [dbo].[Properties]  WITH CHECK ADD  CONSTRAINT [CK_Properties_Bedrooms] CHECK  (([Bedrooms]>=(0)))
GO
ALTER TABLE [dbo].[Properties] CHECK CONSTRAINT [CK_Properties_Bedrooms]
GO
ALTER TABLE [dbo].[Properties]  WITH CHECK ADD  CONSTRAINT [CK_Properties_Floors] CHECK  (([Floors]>=(0)))
GO
ALTER TABLE [dbo].[Properties] CHECK CONSTRAINT [CK_Properties_Floors]
GO
ALTER TABLE [dbo].[Properties]  WITH CHECK ADD  CONSTRAINT [CK_Properties_Price] CHECK  (([Price]>(0)))
GO
ALTER TABLE [dbo].[Properties] CHECK CONSTRAINT [CK_Properties_Price]
GO
ALTER TABLE [dbo].[Properties]  WITH CHECK ADD  CONSTRAINT [CK_Properties_Status] CHECK  (([Status]=(3) OR [Status]=(2) OR [Status]=(1) OR [Status]=(0)))
GO
ALTER TABLE [dbo].[Properties] CHECK CONSTRAINT [CK_Properties_Status]
GO
ALTER TABLE [dbo].[Properties]  WITH CHECK ADD  CONSTRAINT [CK_Properties_ViewCount] CHECK  (([ViewCount]>=(0)))
GO
ALTER TABLE [dbo].[Properties] CHECK CONSTRAINT [CK_Properties_ViewCount]
GO
