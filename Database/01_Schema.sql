-- ==========================================================
-- Gold ERP — database schema (tables + stored procedures)
-- Run this first, then the 0x_Patch_*.sql scripts, then 05_SeedData.sql
-- ==========================================================
USE [master]
GO
IF DB_ID('GoldERP') IS NULL
    CREATE DATABASE [GoldERP]
GO
USE [GoldERP]
GO
/****** Object:  Table [dbo].[G_Branches]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[G_Branches](
	[BranchId] [int] IDENTITY(1,1) NOT NULL,
	[BranchCode] [nvarchar](10) NOT NULL,
	[BranchName] [nvarchar](100) NOT NULL,
	[City] [nvarchar](50) NOT NULL,
	[State] [nvarchar](50) NOT NULL,
	[Address] [nvarchar](300) NULL,
	[Phone] [nvarchar](15) NULL,
	[Email] [nvarchar](100) NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedAt] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[BranchId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[BranchCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[G_Buyers]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[G_Buyers](
	[BuyerId] [int] IDENTITY(1,1) NOT NULL,
	[BuyerCode] [nvarchar](20) NOT NULL,
	[FullName] [nvarchar](100) NOT NULL,
	[Mobile] [nvarchar](15) NOT NULL,
	[AlternateMobile] [nvarchar](15) NULL,
	[Email] [nvarchar](100) NULL,
	[Address] [nvarchar](300) NULL,
	[City] [nvarchar](50) NULL,
	[State] [nvarchar](50) NULL,
	[PAN] [nvarchar](15) NULL,
	[AadhaarNo] [nvarchar](15) NULL,
	[GSTIN] [nvarchar](20) NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedAt] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[BuyerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[BuyerCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[G_BuyRecords]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[G_BuyRecords](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[RecordId] [nvarchar](20) NOT NULL,
	[Date] [date] NOT NULL,
	[SellerType] [nvarchar](20) NOT NULL,
	[SellerId] [int] NULL,
	[FullName] [nvarchar](100) NOT NULL,
	[Mobile] [nvarchar](15) NOT NULL,
	[AlternateMobile] [nvarchar](15) NULL,
	[Address] [nvarchar](300) NOT NULL,
	[City] [nvarchar](50) NULL,
	[State] [nvarchar](50) NULL,
	[PAN] [nvarchar](15) NULL,
	[AadhaarNo] [nvarchar](15) NULL,
	[Item] [nvarchar](20) NOT NULL,
	[ItemDescription] [nvarchar](200) NULL,
	[Carat] [nvarchar](10) NOT NULL,
	[HSNCode] [nvarchar](15) NULL,
	[WeightUnit] [nvarchar](10) NOT NULL,
	[Quantity] [decimal](10, 3) NOT NULL,
	[QuantityInGrams]  AS (case [WeightUnit] when 'Tola' then [Quantity]*(11.664) when 'Kg' then [Quantity]*(1000) else [Quantity] end) PERSISTED,
	[Rate] [decimal](10, 2) NOT NULL,
	[Total]  AS ([Rate]*[Quantity]) PERSISTED,
	[PhotoBase64] [nvarchar](max) NULL,
	[AadhaarBase64] [nvarchar](max) NULL,
	[JewelryBase64] [nvarchar](max) NULL,
	[SigPhotoBase64] [nvarchar](max) NULL,
	[SignatureBase64] [nvarchar](max) NULL,
	[PhotoPath] [nvarchar](300) NULL,
	[AadhaarPath] [nvarchar](300) NULL,
	[JewelryPath] [nvarchar](300) NULL,
	[SigPhotoPath] [nvarchar](300) NULL,
	[SignaturePath] [nvarchar](300) NULL,
	[BranchId] [int] NULL,
	[CreatedBy] [int] NULL,
	[CreatedAt] [datetime] NOT NULL,
	[UpdatedAt] [datetime] NULL,
	[UpdatedBy] [int] NULL,
	[Remarks] [nvarchar](300) NULL,
	[IsDeleted] [bit] NOT NULL,
	[DeletedAt] [datetime] NULL,
	[DeletedBy] [int] NULL,
	[PaymentMode] [nvarchar](20) NULL,
	[BankAccount] [nvarchar](30) NULL,
	[IFSCCode] [nvarchar](15) NULL,
	[UPIRef] [nvarchar](50) NULL,
	[ArticlesJson] [nvarchar](max) NULL,
	[OthersPath] [nvarchar](300) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[RecordId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[G_Invoices]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[G_Invoices](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[InvoiceId] [nvarchar](20) NOT NULL,
	[SaleId] [int] NOT NULL,
	[InvoiceDate] [date] NOT NULL,
	[CustomerName] [nvarchar](100) NOT NULL,
	[CustomerMobile] [nvarchar](15) NOT NULL,
	[CustomerAddress] [nvarchar](300) NULL,
	[GSTIN] [nvarchar](20) NULL,
	[ItemDescription] [nvarchar](200) NOT NULL,
	[WeightUnit] [nvarchar](10) NOT NULL,
	[Quantity] [decimal](10, 3) NOT NULL,
	[Rate] [decimal](10, 2) NOT NULL,
	[MakingAmount] [decimal](10, 2) NOT NULL,
	[GSTPercent] [decimal](5, 2) NOT NULL,
	[SubTotal] [decimal](10, 2) NOT NULL,
	[GSTAmount] [decimal](10, 2) NOT NULL,
	[GrandTotal] [decimal](10, 2) NOT NULL,
	[BranchId] [int] NULL,
	[CreatedBy] [int] NULL,
	[CreatedAt] [datetime] NOT NULL,
	[Remarks] [nvarchar](300) NULL,
	[IsDeleted] [bit] NOT NULL,
	[DeletedAt] [datetime] NULL,
	[DeletedBy] [int] NULL,
	[ArticlesJson] [nvarchar](max) NULL,
	[SGSTPercent] [decimal](5, 2) NOT NULL,
	[CGSTPercent] [decimal](5, 2) NOT NULL,
	[SGSTAmount] [decimal](10, 2) NOT NULL,
	[CGSTAmount] [decimal](10, 2) NOT NULL,
	[Email] [nvarchar](100) NULL,
	[State] [nvarchar](50) NULL,
	[StateCode] [nvarchar](10) NULL,
	[PinCode] [nvarchar](10) NULL,
	[City] [nvarchar](50) NULL,
	[PAN] [nvarchar](15) NULL,
	[PaymentMode] [nvarchar](50) NULL,
	[TaxMode] [nvarchar](10) NOT NULL,
	[IGSTPercent] [decimal](5, 2) NOT NULL,
	[IGSTAmount] [decimal](12, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[InvoiceId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[G_MessageLog]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[G_MessageLog](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[RefType] [nvarchar](10) NOT NULL,
	[RefId] [int] NOT NULL,
	[RefNo] [nvarchar](20) NOT NULL,
	[MessageType] [nvarchar](20) NOT NULL,
	[Recipient] [nvarchar](200) NOT NULL,
	[MessageBody] [nvarchar](max) NOT NULL,
	[Status] [nvarchar](20) NOT NULL,
	[ErrorMessage] [nvarchar](500) NULL,
	[SentAt] [datetime] NULL,
	[CreatedAt] [datetime] NOT NULL,
	[CreatedBy] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[G_SaleRecords]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[G_SaleRecords](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[SaleId] [nvarchar](20) NOT NULL,
	[Date] [date] NOT NULL,
	[BuyerType] [nvarchar](20) NOT NULL,
	[BuyerId] [int] NULL,
	[CustomerName] [nvarchar](100) NOT NULL,
	[Mobile] [nvarchar](15) NOT NULL,
	[AlternateMobile] [nvarchar](15) NULL,
	[Address] [nvarchar](300) NOT NULL,
	[City] [nvarchar](50) NULL,
	[State] [nvarchar](50) NULL,
	[Email] [nvarchar](100) NULL,
	[PAN] [nvarchar](15) NULL,
	[GSTIN] [nvarchar](20) NULL,
	[ItemDescription] [nvarchar](200) NOT NULL,
	[HSNCode] [nvarchar](15) NULL,
	[WeightUnit] [nvarchar](10) NOT NULL,
	[Quantity] [decimal](10, 3) NOT NULL,
	[QuantityInGrams]  AS (case [WeightUnit] when 'Tola' then [Quantity]*(11.664) when 'Kg' then [Quantity]*(1000) else [Quantity] end) PERSISTED,
	[Rate] [decimal](10, 2) NOT NULL,
	[MakingChargeType] [nvarchar](20) NOT NULL,
	[MakingCharge] [decimal](10, 2) NOT NULL,
	[MakingAmount]  AS (case [MakingChargeType] when 'PerGram' then [MakingCharge]*case [WeightUnit] when 'Tola' then [Quantity]*(11.664) when 'Kg' then [Quantity]*(1000) else [Quantity] end when 'PerPiece' then [MakingCharge] when 'Percent' then (([Rate]*[Quantity])*[MakingCharge])/(100) when 'Fixed' then [MakingCharge] else (0) end) PERSISTED,
	[GSTPercent] [decimal](5, 2) NOT NULL,
	[BranchId] [int] NULL,
	[CreatedBy] [int] NULL,
	[CreatedAt] [datetime] NOT NULL,
	[UpdatedAt] [datetime] NULL,
	[UpdatedBy] [int] NULL,
	[Remarks] [nvarchar](300) NULL,
	[IsDeleted] [bit] NOT NULL,
	[DeletedAt] [datetime] NULL,
	[DeletedBy] [int] NULL,
	[ArticlesJson] [nvarchar](max) NULL,
	[SGSTPercent] [decimal](5, 2) NULL,
	[CGSTPercent] [decimal](5, 2) NULL,
	[SGSTAmount] [decimal](12, 2) NULL,
	[CGSTAmount] [decimal](12, 2) NULL,
	[StateCode] [nvarchar](10) NULL,
	[PinCode] [nvarchar](10) NULL,
	[PaymentMode] [nvarchar](50) NULL,
	[SubTotal] [decimal](18, 2) NOT NULL,
	[GSTAmount] [decimal](18, 2) NOT NULL,
	[GrandTotal] [decimal](18, 2) NOT NULL,
	[TaxMode] [nvarchar](10) NOT NULL,
	[IGSTPercent] [decimal](5, 2) NOT NULL,
	[IGSTAmount] [decimal](12, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[SaleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[G_Sellers]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[G_Sellers](
	[SellerId] [int] IDENTITY(1,1) NOT NULL,
	[SellerCode] [nvarchar](20) NOT NULL,
	[CompanyName] [nvarchar](100) NOT NULL,
	[ContactPerson] [nvarchar](100) NULL,
	[Mobile] [nvarchar](15) NOT NULL,
	[AlternateMobile] [nvarchar](15) NULL,
	[Email] [nvarchar](100) NULL,
	[Address] [nvarchar](300) NULL,
	[City] [nvarchar](50) NULL,
	[State] [nvarchar](50) NULL,
	[PAN] [nvarchar](15) NULL,
	[GSTIN] [nvarchar](20) NULL,
	[IsActive] [bit] NOT NULL,
	[CreatedAt] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[SellerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[SellerCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[G_Users]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[G_Users](
	[UserId] [int] IDENTITY(1,1) NOT NULL,
	[Username] [nvarchar](50) NOT NULL,
	[Password] [nvarchar](255) NOT NULL,
	[FullName] [nvarchar](100) NOT NULL,
	[Role] [nvarchar](20) NOT NULL,
	[BranchId] [int] NULL,
	[Mobile] [nvarchar](15) NULL,
	[Email] [nvarchar](100) NULL,
	[IsActive] [bit] NOT NULL,
	[LastLogin] [datetime] NULL,
	[CreatedAt] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Username] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[G_Branches] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[G_Branches] ADD  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[G_Buyers] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[G_Buyers] ADD  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[G_BuyRecords] ADD  DEFAULT (CONVERT([date],getdate())) FOR [Date]
GO
ALTER TABLE [dbo].[G_BuyRecords] ADD  DEFAULT ('Walk-In') FOR [SellerType]
GO
ALTER TABLE [dbo].[G_BuyRecords] ADD  DEFAULT ('Gold') FOR [Item]
GO
ALTER TABLE [dbo].[G_BuyRecords] ADD  DEFAULT ('22K') FOR [Carat]
GO
ALTER TABLE [dbo].[G_BuyRecords] ADD  DEFAULT ('71081300') FOR [HSNCode]
GO
ALTER TABLE [dbo].[G_BuyRecords] ADD  DEFAULT ('Grams') FOR [WeightUnit]
GO
ALTER TABLE [dbo].[G_BuyRecords] ADD  DEFAULT ((0)) FOR [Quantity]
GO
ALTER TABLE [dbo].[G_BuyRecords] ADD  DEFAULT ((0)) FOR [Rate]
GO
ALTER TABLE [dbo].[G_BuyRecords] ADD  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[G_BuyRecords] ADD  DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[G_Invoices] ADD  DEFAULT (CONVERT([date],getdate())) FOR [InvoiceDate]
GO
ALTER TABLE [dbo].[G_Invoices] ADD  DEFAULT ('Grams') FOR [WeightUnit]
GO
ALTER TABLE [dbo].[G_Invoices] ADD  DEFAULT ((0)) FOR [MakingAmount]
GO
ALTER TABLE [dbo].[G_Invoices] ADD  DEFAULT ((3)) FOR [GSTPercent]
GO
ALTER TABLE [dbo].[G_Invoices] ADD  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[G_Invoices] ADD  DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[G_Invoices] ADD  DEFAULT ((1.5)) FOR [SGSTPercent]
GO
ALTER TABLE [dbo].[G_Invoices] ADD  DEFAULT ((1.5)) FOR [CGSTPercent]
GO
ALTER TABLE [dbo].[G_Invoices] ADD  DEFAULT ((0)) FOR [SGSTAmount]
GO
ALTER TABLE [dbo].[G_Invoices] ADD  DEFAULT ((0)) FOR [CGSTAmount]
GO
ALTER TABLE [dbo].[G_Invoices] ADD  DEFAULT ('GST_SGST') FOR [TaxMode]
GO
ALTER TABLE [dbo].[G_Invoices] ADD  DEFAULT ((0)) FOR [IGSTPercent]
GO
ALTER TABLE [dbo].[G_Invoices] ADD  DEFAULT ((0)) FOR [IGSTAmount]
GO
ALTER TABLE [dbo].[G_MessageLog] ADD  DEFAULT ('SALE') FOR [RefType]
GO
ALTER TABLE [dbo].[G_MessageLog] ADD  DEFAULT ('PENDING') FOR [Status]
GO
ALTER TABLE [dbo].[G_MessageLog] ADD  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[G_SaleRecords] ADD  DEFAULT (CONVERT([date],getdate())) FOR [Date]
GO
ALTER TABLE [dbo].[G_SaleRecords] ADD  DEFAULT ('Walk-In') FOR [BuyerType]
GO
ALTER TABLE [dbo].[G_SaleRecords] ADD  DEFAULT ('71081300') FOR [HSNCode]
GO
ALTER TABLE [dbo].[G_SaleRecords] ADD  DEFAULT ('Grams') FOR [WeightUnit]
GO
ALTER TABLE [dbo].[G_SaleRecords] ADD  DEFAULT ((1)) FOR [Quantity]
GO
ALTER TABLE [dbo].[G_SaleRecords] ADD  DEFAULT ((0)) FOR [Rate]
GO
ALTER TABLE [dbo].[G_SaleRecords] ADD  DEFAULT ('PerGram') FOR [MakingChargeType]
GO
ALTER TABLE [dbo].[G_SaleRecords] ADD  DEFAULT ((0)) FOR [MakingCharge]
GO
ALTER TABLE [dbo].[G_SaleRecords] ADD  DEFAULT ((3)) FOR [GSTPercent]
GO
ALTER TABLE [dbo].[G_SaleRecords] ADD  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[G_SaleRecords] ADD  DEFAULT ((0)) FOR [IsDeleted]
GO
ALTER TABLE [dbo].[G_SaleRecords] ADD  DEFAULT ((0)) FOR [SubTotal]
GO
ALTER TABLE [dbo].[G_SaleRecords] ADD  DEFAULT ((0)) FOR [GSTAmount]
GO
ALTER TABLE [dbo].[G_SaleRecords] ADD  DEFAULT ((0)) FOR [GrandTotal]
GO
ALTER TABLE [dbo].[G_SaleRecords] ADD  DEFAULT ('GST_SGST') FOR [TaxMode]
GO
ALTER TABLE [dbo].[G_SaleRecords] ADD  DEFAULT ((0)) FOR [IGSTPercent]
GO
ALTER TABLE [dbo].[G_SaleRecords] ADD  DEFAULT ((0)) FOR [IGSTAmount]
GO
ALTER TABLE [dbo].[G_Sellers] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[G_Sellers] ADD  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[G_Users] ADD  DEFAULT ('Staff') FOR [Role]
GO
ALTER TABLE [dbo].[G_Users] ADD  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[G_Users] ADD  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[G_BuyRecords]  WITH NOCHECK ADD FOREIGN KEY([BranchId])
REFERENCES [dbo].[G_Branches] ([BranchId])
GO
ALTER TABLE [dbo].[G_BuyRecords]  WITH NOCHECK ADD FOREIGN KEY([CreatedBy])
REFERENCES [dbo].[G_Users] ([UserId])
GO
ALTER TABLE [dbo].[G_BuyRecords]  WITH NOCHECK ADD FOREIGN KEY([SellerId])
REFERENCES [dbo].[G_Sellers] ([SellerId])
GO
ALTER TABLE [dbo].[G_Invoices]  WITH NOCHECK ADD FOREIGN KEY([BranchId])
REFERENCES [dbo].[G_Branches] ([BranchId])
GO
ALTER TABLE [dbo].[G_Invoices]  WITH NOCHECK ADD FOREIGN KEY([CreatedBy])
REFERENCES [dbo].[G_Users] ([UserId])
GO
ALTER TABLE [dbo].[G_Invoices]  WITH NOCHECK ADD FOREIGN KEY([SaleId])
REFERENCES [dbo].[G_SaleRecords] ([Id])
GO
ALTER TABLE [dbo].[G_MessageLog]  WITH NOCHECK ADD FOREIGN KEY([CreatedBy])
REFERENCES [dbo].[G_Users] ([UserId])
GO
ALTER TABLE [dbo].[G_SaleRecords]  WITH NOCHECK ADD FOREIGN KEY([BranchId])
REFERENCES [dbo].[G_Branches] ([BranchId])
GO
ALTER TABLE [dbo].[G_SaleRecords]  WITH NOCHECK ADD FOREIGN KEY([BuyerId])
REFERENCES [dbo].[G_Buyers] ([BuyerId])
GO
ALTER TABLE [dbo].[G_SaleRecords]  WITH NOCHECK ADD FOREIGN KEY([CreatedBy])
REFERENCES [dbo].[G_Users] ([UserId])
GO
ALTER TABLE [dbo].[G_Users]  WITH NOCHECK ADD FOREIGN KEY([BranchId])
REFERENCES [dbo].[G_Branches] ([BranchId])
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Branch_GetAll]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_G_Branch_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT BranchId, BranchCode, BranchName, City, State, Address, Phone, Email, IsActive
    FROM dbo.G_Branches WHERE IsActive=1 ORDER BY BranchName;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Buy_Delete]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_G_Buy_Delete]
    @Id INT, @DeletedBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.G_BuyRecords
    SET IsDeleted=1, DeletedAt=GETDATE(), DeletedBy=@DeletedBy
    WHERE Id=@Id;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Buy_GetAll]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_G_Buy_GetAll]
    @Search   NVARCHAR(100) = NULL,
    @Item     NVARCHAR(20)  = NULL,
    @BranchId INT           = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        b.Id, b.RecordId, b.Date, b.FullName, b.Mobile,
        b.Address, b.City, b.State, b.Item, b.Carat, b.HSNCode,
        b.WeightUnit, b.Quantity, b.QuantityInGrams,
        b.Rate, b.Total,
        b.PAN, b.AadhaarNo, b.Remarks,
        b.PaymentMode, b.ArticlesJson,
        br.BranchName, u.FullName AS CreatedByName, b.CreatedAt,
        CAST(CASE WHEN b.PhotoPath     IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS HasPhoto,
        CAST(CASE WHEN b.AadhaarPath   IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS HasAadhaar,
        CAST(CASE WHEN b.JewelryPath   IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS HasJewelry,
        CAST(CASE WHEN b.SigPhotoPath  IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS HasSigPhoto,
        CAST(CASE WHEN b.SignaturePath IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS HasSignature,
        CAST(CASE WHEN b.OthersPath   IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS HasOthers
    FROM dbo.G_BuyRecords b
    LEFT JOIN dbo.G_Branches br ON b.BranchId = br.BranchId
    LEFT JOIN dbo.G_Users    u  ON b.CreatedBy = u.UserId
    WHERE b.IsDeleted = 0
      AND (@Search   IS NULL OR b.FullName LIKE '%'+@Search+'%'
                             OR b.RecordId LIKE '%'+@Search+'%'
                             OR b.Mobile   LIKE '%'+@Search+'%')
      AND (
            @Item IS NULL   -- no filter selected → show all
            OR (
                  -- Records WITH ArticlesJson: check inside the JSON only
                  b.ArticlesJson IS NOT NULL
                  AND b.ArticlesJson LIKE '%"itemType":"' + @Item + '"%'
               )
            OR (
                  -- Records WITHOUT ArticlesJson: check top-level Item column
                  b.ArticlesJson IS NULL
                  AND b.Item = @Item
               )
          )
      AND (@BranchId IS NULL OR b.BranchId = @BranchId)
    ORDER BY b.CreatedAt DESC;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Buy_GetById]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_G_Buy_GetById]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        b.Id, b.RecordId, b.Date, b.SellerType, b.SellerId,
        b.FullName, b.Mobile, b.AlternateMobile,
        b.Address, b.City, b.State, b.PAN, b.AadhaarNo,
        b.Item, b.ItemDescription, b.Carat, b.HSNCode,
        b.WeightUnit, b.Quantity, b.QuantityInGrams, b.Rate, b.Total,
        b.PhotoPath, b.AadhaarPath, b.JewelryPath, b.SigPhotoPath, b.SignaturePath, b.OthersPath,
        b.PaymentMode, b.BankAccount, b.IFSCCode, b.UPIRef, b.ArticlesJson,
        b.Remarks, b.CreatedAt,
        br.BranchName, u.FullName AS CreatedByName
    FROM dbo.G_BuyRecords b
    LEFT JOIN dbo.G_Branches br ON b.BranchId = br.BranchId
    LEFT JOIN dbo.G_Users    u  ON b.CreatedBy = u.UserId
    WHERE b.Id = @Id AND b.IsDeleted = 0;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Buy_GetNextId]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_G_Buy_GetNextId]
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Count INT;
    -- TRY_CAST safely ignores non-numeric suffixes like 'TEST1'
    SELECT @Count = ISNULL(MAX(TRY_CAST(RIGHT(RecordId, 4) AS INT)), 0)
    FROM dbo.G_BuyRecords
    WHERE RecordId LIKE 'G-BUY-%';
    SELECT 'G-BUY-' + RIGHT('0000' + CAST(@Count + 1 AS NVARCHAR), 4) AS NextId;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Buy_Insert]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_G_Buy_Insert]
    @RecordId        NVARCHAR(20),
    @Date            DATE,
    @SellerType      NVARCHAR(20)  = 'Walk-In',
    @SellerId        INT           = NULL,
    @FullName        NVARCHAR(100),
    @Mobile          NVARCHAR(15),
    @AlternateMobile NVARCHAR(15)  = NULL,
    @Address         NVARCHAR(300),
    @City            NVARCHAR(50)  = NULL,
    @State           NVARCHAR(50)  = NULL,
    @PAN             NVARCHAR(15)  = NULL,
    @AadhaarNo       NVARCHAR(15)  = NULL,
    @Item            NVARCHAR(20)  = 'Gold',
    @ItemDescription NVARCHAR(200) = NULL,
    @Carat           NVARCHAR(10)  = '22K',
    @HSNCode         NVARCHAR(15)  = NULL,
    @WeightUnit      NVARCHAR(10)  = 'Grams',
    @Quantity        DECIMAL(10,3) = 0,
    @Rate            DECIMAL(10,2) = 0,
    @PhotoPath       NVARCHAR(300) = NULL,
    @AadhaarPath     NVARCHAR(300) = NULL,
    @JewelryPath     NVARCHAR(300) = NULL,
    @SigPhotoPath    NVARCHAR(300) = NULL,
    @SignaturePath   NVARCHAR(300) = NULL,
    @OthersPath      NVARCHAR(300) = NULL,
    @PaymentMode     NVARCHAR(20)  = NULL,
    @BankAccount     NVARCHAR(30)  = NULL,
    @IFSCCode        NVARCHAR(15)  = NULL,
    @UPIRef          NVARCHAR(50)  = NULL,
    @ArticlesJson    NVARCHAR(MAX) = NULL,
    @BranchId        INT           = NULL,
    @CreatedBy       INT           = NULL,
    @Remarks         NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.G_BuyRecords
        (RecordId, Date, SellerType, SellerId, FullName, Mobile, AlternateMobile,
         Address, City, State, PAN, AadhaarNo, Item, ItemDescription, Carat, HSNCode,
         WeightUnit, Quantity, Rate,
         PhotoPath, AadhaarPath, JewelryPath, SigPhotoPath, SignaturePath, OthersPath,
         PaymentMode, BankAccount, IFSCCode, UPIRef, ArticlesJson,
         BranchId, CreatedBy, Remarks)
    VALUES
        (@RecordId, @Date, @SellerType, @SellerId, @FullName, @Mobile, @AlternateMobile,
         @Address, @City, @State, @PAN, @AadhaarNo, @Item, @ItemDescription, @Carat, @HSNCode,
         @WeightUnit, @Quantity, @Rate,
         @PhotoPath, @AadhaarPath, @JewelryPath, @SigPhotoPath, @SignaturePath, @OthersPath,
         @PaymentMode, @BankAccount, @IFSCCode, @UPIRef, @ArticlesJson,
         @BranchId, @CreatedBy, @Remarks);
    SELECT SCOPE_IDENTITY() AS NewId;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Buy_Report]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[sp_G_Buy_Report]  
    @FromDate DATE          = NULL,  
    @ToDate   DATE          = NULL,  
    @Item     NVARCHAR(20)  = NULL,  
    @Search   NVARCHAR(100) = NULL,  
    @BranchId INT           = NULL  
AS  
BEGIN  
    SET NOCOUNT ON;  
    SELECT  
        b.Id, b.RecordId, b.Date, b.FullName, b.Mobile, b.City,  
        b.Item, b.ItemDescription, b.Carat,  
        b.WeightUnit, b.Quantity, b.QuantityInGrams, b.Rate, b.Total,  
        br.BranchName,
        b.ArticlesJson  -- Added missing column here
    FROM dbo.G_BuyRecords b  
    LEFT JOIN dbo.G_Branches br ON b.BranchId = br.BranchId  
    WHERE b.IsDeleted = 0  
      AND (@FromDate IS NULL OR b.Date >= @FromDate)  
      AND (@ToDate   IS NULL OR b.Date <= @ToDate)  
      AND (@Item     IS NULL OR b.Item = @Item)  
      AND (@BranchId IS NULL OR b.BranchId = @BranchId)  
      AND (@Search   IS NULL OR b.FullName LIKE '%'+@Search+'%')  
    ORDER BY b.Date DESC;  
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Buy_Update]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_G_Buy_Update]
    -- Identity
    @Id              INT,
    -- Core fields
    @Date            DATE,
    @FullName        NVARCHAR(100),
    @Mobile          NVARCHAR(15),
    @AlternateMobile NVARCHAR(15)  = NULL,
    @Address         NVARCHAR(300),
    @City            NVARCHAR(50)  = NULL,
    @State           NVARCHAR(50)  = NULL,
    @PAN             NVARCHAR(15)  = NULL,
    @AadhaarNo       NVARCHAR(15)  = NULL,
    @Item            NVARCHAR(20)  = 'Gold',
    @ItemDescription NVARCHAR(200) = NULL,
    @Carat           NVARCHAR(10)  = '22K',
    @HSNCode         NVARCHAR(15)  = NULL,
    @WeightUnit      NVARCHAR(10)  = 'Grams',
    @Quantity        DECIMAL(10,3) = 0,
    @Rate            DECIMAL(10,2) = 0,
    -- Image paths (FIX: were missing in old SP)
    @PhotoPath       NVARCHAR(300) = NULL,
    @AadhaarPath     NVARCHAR(300) = NULL,
    @JewelryPath     NVARCHAR(300) = NULL,
    @SigPhotoPath    NVARCHAR(300) = NULL,
    @SignaturePath   NVARCHAR(300) = NULL,
    @OthersPath      NVARCHAR(300) = NULL,
    -- Payment details (FIX: were missing in old SP)
    @PaymentMode     NVARCHAR(20)  = NULL,
    @BankAccount     NVARCHAR(30)  = NULL,
    @IFSCCode        NVARCHAR(15)  = NULL,
    @UPIRef          NVARCHAR(50)  = NULL,
    -- Articles JSON (FIX: was missing in old SP)
    @ArticlesJson    NVARCHAR(MAX) = NULL,
    -- Audit
    @UpdatedBy       INT           = NULL,
    @Remarks         NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.G_BuyRecords
    SET
        -- Core
        Date            = @Date,
        FullName        = @FullName,
        Mobile          = @Mobile,
        AlternateMobile = @AlternateMobile,
        Address         = @Address,
        City            = @City,
        State           = @State,
        PAN             = @PAN,
        AadhaarNo       = @AadhaarNo,
        Item            = @Item,
        ItemDescription = @ItemDescription,
        Carat           = @Carat,
        HSNCode         = @HSNCode,
        WeightUnit      = @WeightUnit,
        Quantity        = @Quantity,
        Rate            = @Rate,
        -- Image paths
        PhotoPath       = @PhotoPath,
        AadhaarPath     = @AadhaarPath,
        JewelryPath     = @JewelryPath,
        SigPhotoPath    = @SigPhotoPath,
        SignaturePath   = @SignaturePath,
        OthersPath      = @OthersPath,
        -- Payment
        PaymentMode     = @PaymentMode,
        BankAccount     = @BankAccount,
        IFSCCode        = @IFSCCode,
        UPIRef          = @UPIRef,
        -- Articles
        ArticlesJson    = @ArticlesJson,
        -- Audit
        Remarks         = @Remarks,
        UpdatedBy       = @UpdatedBy,
        UpdatedAt       = GETDATE()
    WHERE
        Id        = @Id
        AND IsDeleted = 0;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Buyer_GetAll]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_G_Buyer_GetAll]
    @Search NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT BuyerId, BuyerCode, FullName, Mobile, Email, City, PAN, AadhaarNo, GSTIN, IsActive
    FROM dbo.G_Buyers
    WHERE IsActive=1
      AND (@Search IS NULL OR FullName LIKE '%'+@Search+'%' OR Mobile LIKE '%'+@Search+'%')
    ORDER BY FullName;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Dashboard_GetStats]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_G_Dashboard_GetStats]
    @BranchId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @FirstDayOfMonth DATE = DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1);

    -- RS1: Buy Stats (All Time)
    SELECT 
        COUNT(*) AS TotalBuy, 
        ISNULL(SUM(Total), 0) AS BuyAmount, 
        ISNULL(SUM(QuantityInGrams), 0) AS TotalWeightGrams
    FROM dbo.G_BuyRecords
    WHERE IsDeleted = 0 AND (@BranchId IS NULL OR BranchId = @BranchId);

    -- RS2: Sale Stats (All Time)
    SELECT 
        COUNT(*) AS TotalSale, 
        ISNULL(SUM(GrandTotal), 0) AS SaleAmount
    FROM dbo.G_SaleRecords
    WHERE IsDeleted = 0 AND (@BranchId IS NULL OR BranchId = @BranchId);

    -- RS3: This Month Stats
    SELECT 
        (SELECT COUNT(*) FROM dbo.G_BuyRecords WHERE IsDeleted = 0 AND Date >= @FirstDayOfMonth AND (@BranchId IS NULL OR BranchId = @BranchId)) AS ThisMonthBuyCount,
        (SELECT ISNULL(SUM(Total), 0) FROM dbo.G_BuyRecords WHERE IsDeleted = 0 AND Date >= @FirstDayOfMonth AND (@BranchId IS NULL OR BranchId = @BranchId)) AS ThisMonthBuyAmount,
        (SELECT COUNT(*) FROM dbo.G_SaleRecords WHERE IsDeleted = 0 AND Date >= @FirstDayOfMonth AND (@BranchId IS NULL OR BranchId = @BranchId)) AS ThisMonthSaleCount,
        (SELECT ISNULL(SUM(GrandTotal), 0) FROM dbo.G_SaleRecords WHERE IsDeleted = 0 AND Date >= @FirstDayOfMonth AND (@BranchId IS NULL OR BranchId = @BranchId)) AS ThisMonthSaleAmount;

    -- RS4: Monthly Sales (Last 6 Months)
    SELECT TOP 6
        YEAR(Date) AS Yr, 
        MONTH(Date) AS Mo,
        DATENAME(MONTH, Date) + '''' + RIGHT(CAST(YEAR(Date) AS VARCHAR), 2) AS MonthName,
        COUNT(*) AS SaleCount,
        ISNULL(SUM(GrandTotal), 0) AS TotalAmount,
        ISNULL(SUM(GSTAmount), 0) AS TotalGST
    FROM dbo.G_SaleRecords
    WHERE IsDeleted = 0 AND (@BranchId IS NULL OR BranchId = @BranchId)
    GROUP BY YEAR(Date), MONTH(Date), DATENAME(MONTH, Date) + '''' + RIGHT(CAST(YEAR(Date) AS VARCHAR), 2)
    ORDER BY Yr DESC, Mo DESC;

    -- RS5: Monthly Purchases (Last 6 Months)
    SELECT TOP 6
        YEAR(Date) AS Yr, 
        MONTH(Date) AS Mo,
        DATENAME(MONTH, Date) + '''' + RIGHT(CAST(YEAR(Date) AS VARCHAR), 2) AS MonthName,
        COUNT(*) AS BuyCount,
        ISNULL(SUM(Total), 0) AS TotalAmount,
        ISNULL(SUM(QuantityInGrams), 0) AS TotalGrams
    FROM dbo.G_BuyRecords
    WHERE IsDeleted = 0 AND (@BranchId IS NULL OR BranchId = @BranchId)
    GROUP BY YEAR(Date), MONTH(Date), DATENAME(MONTH, Date) + '''' + RIGHT(CAST(YEAR(Date) AS VARCHAR), 2)
    ORDER BY Yr DESC, Mo DESC;

    -- RS6: Recent Buys (Top 5)
    SELECT TOP 5 
        b.Id, b.RecordId, b.Date, b.FullName, b.Mobile, b.City, 
        b.Item, b.ItemDescription, b.Carat, b.WeightUnit, 
        b.Quantity, b.QuantityInGrams, b.Rate, b.Total,
        b.ArticlesJson -- Added this column here!
    FROM dbo.G_BuyRecords b
    WHERE b.IsDeleted = 0 AND (@BranchId IS NULL OR b.BranchId = @BranchId)
    ORDER BY b.Id DESC;

    -- RS7: Recent Sales (Top 5)
    SELECT TOP 5 
        s.Id, s.SaleId, s.Date, s.CustomerName, s.Mobile, s.City,
        s.ItemDescription, s.WeightUnit, s.Quantity, s.QuantityInGrams,
        s.Rate, s.MakingChargeType, s.MakingCharge, s.MakingAmount,
        s.GSTPercent, s.SubTotal, s.GSTAmount, s.GrandTotal
    FROM dbo.G_SaleRecords s
    WHERE s.IsDeleted = 0 AND (@BranchId IS NULL OR s.BranchId = @BranchId)
    ORDER BY s.Id DESC;

END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Inventory_GetMonthlyMetalStats]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ══════════════════════════════════════════════════════════════
-- FIX: sp_G_Inventory_GetMonthlyMetalStats
-- ══════════════════════════════════════════════════════════════
CREATE PROCEDURE [dbo].[sp_G_Inventory_GetMonthlyMetalStats]
    @BranchId INT = NULL,
    @Year     INT = NULL,
    @Month    INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Yr  INT = ISNULL(@Year,  YEAR(GETDATE()));
    DECLARE @Mo  INT = ISNULL(@Month, MONTH(GETDATE()));
    DECLARE @MonthStart DATE = DATEFROMPARTS(@Yr, @Mo, 1);
    DECLARE @MonthEnd   DATE = EOMONTH(@MonthStart);

    -- ── RS 1: Buy (unchanged — already correct) ──────────────────
    ;WITH MonthBuyArticles AS (
        SELECT art.itemType,
               art.net   AS WeightGrams,
               art.total AS ArticleValue
        FROM dbo.G_BuyRecords b
        CROSS APPLY OPENJSON(b.ArticlesJson)
            WITH (itemType NVARCHAR(20)  '$.itemType',
                  net      DECIMAL(10,3) '$.net',
                  total    DECIMAL(18,4) '$.total') art
        WHERE b.IsDeleted = 0
          AND b.Date BETWEEN @MonthStart AND @MonthEnd
          AND b.ArticlesJson IS NOT NULL
          AND (@BranchId IS NULL OR b.BranchId = @BranchId)

        UNION ALL

        SELECT b.Item, b.QuantityInGrams, b.Total
        FROM dbo.G_BuyRecords b
        WHERE b.IsDeleted = 0
          AND b.Date BETWEEN @MonthStart AND @MonthEnd
          AND b.ArticlesJson IS NULL
          AND (@BranchId IS NULL OR b.BranchId = @BranchId)
    )
    SELECT
        ISNULL(SUM(CASE WHEN itemType='Gold'   THEN WeightGrams  ELSE 0 END),0) AS GoldPurchasedGrams,
        ISNULL(SUM(CASE WHEN itemType='Gold'   THEN ArticleValue ELSE 0 END),0) AS GoldBuyAmount,
        ISNULL(SUM(CASE WHEN itemType='Silver' THEN WeightGrams  ELSE 0 END),0) AS SilverPurchasedGrams,
        ISNULL(SUM(CASE WHEN itemType='Silver' THEN ArticleValue ELSE 0 END),0) AS SilverBuyAmount
    FROM MonthBuyArticles;

    -- ── RS 2: Sale — FIXED ────────────────────────────────────────
    ;WITH MonthSaleArticles AS (

        -- Records WITH ArticlesJson
        SELECT
            CASE
                WHEN UPPER(art.[desc]) LIKE '%GOLD%'         THEN 'Gold'
                WHEN UPPER(art.[desc]) LIKE '%SILVER%'       THEN 'Silver'
                WHEN LEFT(ISNULL(s.HSNCode,''), 4) = '7108'  THEN 'Gold'
                WHEN LEFT(ISNULL(s.HSNCode,''), 4) = '7106'  THEN 'Silver'
                ELSE 'Other'
            END AS Metal,

            -- FIX 1: Convert art.qty from WeightUnit → Grams
            ISNULL(art.qty, 0) *
                CASE s.WeightUnit
                    WHEN 'Tola' THEN 11.664
                    WHEN 'Kg'   THEN 1000.0
                    ELSE 1.0   -- Grams, no conversion needed
                END AS WeightGrams,

            -- FIX 2: art.total = GrandTotal share (incl. GST)
            -- Convert back to SubTotal share for consistent comparison with buy side
            CASE
                WHEN ISNULL(s.GrandTotal, 0) > 0
                    THEN (ISNULL(art.total, 0) / s.GrandTotal) * s.SubTotal
                ELSE ISNULL(art.total, 0)
            END AS ArticleValue

        FROM dbo.G_SaleRecords s
        CROSS APPLY OPENJSON(s.ArticlesJson)
            WITH ([desc]  NVARCHAR(200) '$.desc',
                  qty     DECIMAL(10,3) '$.qty',
                  total   DECIMAL(18,2) '$.total') art
        WHERE s.IsDeleted = 0
          AND s.Date BETWEEN @MonthStart AND @MonthEnd
          AND s.ArticlesJson IS NOT NULL
          AND (@BranchId IS NULL OR s.BranchId = @BranchId)

        UNION ALL

        -- Records WITHOUT ArticlesJson
        SELECT
            CASE
                WHEN UPPER(s.ItemDescription) LIKE '%GOLD%'  THEN 'Gold'
                WHEN UPPER(s.ItemDescription) LIKE '%SILVER%' THEN 'Silver'
                WHEN LEFT(ISNULL(s.HSNCode,''), 4) = '7108'  THEN 'Gold'
                WHEN LEFT(ISNULL(s.HSNCode,''), 4) = '7106'  THEN 'Silver'
                ELSE 'Other'
            END,
            s.QuantityInGrams,   -- already in grams (computed column)
            s.SubTotal           -- pre-GST, consistent with buy side
        FROM dbo.G_SaleRecords s
        WHERE s.IsDeleted = 0
          AND s.Date BETWEEN @MonthStart AND @MonthEnd
          AND s.ArticlesJson IS NULL
          AND (@BranchId IS NULL OR s.BranchId = @BranchId)
    )
    SELECT
        ISNULL(SUM(CASE WHEN Metal='Gold'   THEN WeightGrams  ELSE 0 END),0) AS GoldSoldGrams,
        ISNULL(SUM(CASE WHEN Metal='Gold'   THEN ArticleValue ELSE 0 END),0) AS GoldSaleAmount,
        ISNULL(SUM(CASE WHEN Metal='Silver' THEN WeightGrams  ELSE 0 END),0) AS SilverSoldGrams,
        ISNULL(SUM(CASE WHEN Metal='Silver' THEN ArticleValue ELSE 0 END),0) AS SilverSaleAmount
    FROM MonthSaleArticles;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Inventory_GetStats]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


-- ══════════════════════════════════════════════════════════════
-- FIX: sp_G_Inventory_GetStats (All-Time — same fixes)
-- ══════════════════════════════════════════════════════════════
CREATE PROCEDURE [dbo].[sp_G_Inventory_GetStats]
    @BranchId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- ── RS 1: Buy side (unchanged) ────────────────────────────────
    ;WITH BuyArticles AS (
        SELECT
            CASE WHEN UPPER(art.itemType) = 'GOLD'   THEN 'Gold'
                 WHEN UPPER(art.itemType) = 'SILVER' THEN 'Silver'
                 ELSE 'Other' END AS Metal,
            art.net   AS WeightGrams,
            art.total AS Value,
            b.Id      AS BuyId
        FROM dbo.G_BuyRecords b
        CROSS APPLY OPENJSON(b.ArticlesJson)
            WITH (itemType NVARCHAR(20)   '$.itemType',
                  net      DECIMAL(10,3)  '$.net',
                  total    DECIMAL(18,4)  '$.total') art
        WHERE b.IsDeleted = 0
          AND b.ArticlesJson IS NOT NULL
          AND (@BranchId IS NULL OR b.BranchId = @BranchId)

        UNION ALL

        SELECT
            CASE WHEN b.Item = 'Gold'   THEN 'Gold'
                 WHEN b.Item = 'Silver' THEN 'Silver'
                 ELSE 'Other' END,
            b.QuantityInGrams,
            b.Total,
            b.Id
        FROM dbo.G_BuyRecords b
        WHERE b.IsDeleted = 0
          AND b.ArticlesJson IS NULL
          AND (@BranchId IS NULL OR b.BranchId = @BranchId)
    )
    SELECT
        ISNULL(SUM(CASE WHEN Metal='Gold'   THEN WeightGrams ELSE 0 END),0) AS GoldPurchasedGrams,
        ISNULL(SUM(CASE WHEN Metal='Gold'   THEN Value       ELSE 0 END),0) AS GoldBuyValue,
        COUNT(DISTINCT CASE WHEN Metal='Gold'   THEN BuyId END)             AS TotalGoldBuyRecords,
        ISNULL(SUM(CASE WHEN Metal='Silver' THEN WeightGrams ELSE 0 END),0) AS SilverPurchasedGrams,
        ISNULL(SUM(CASE WHEN Metal='Silver' THEN Value       ELSE 0 END),0) AS SilverBuyValue,
        COUNT(DISTINCT CASE WHEN Metal='Silver' THEN BuyId END)             AS TotalSilverBuyRecords
    FROM BuyArticles;

    -- ── RS 2: Sale side — FIXED ───────────────────────────────────
    ;WITH SaleArticles AS (

        -- With ArticlesJson
        SELECT
            CASE
                WHEN UPPER(art.[desc]) LIKE '%GOLD%'         THEN 'Gold'
                WHEN UPPER(art.[desc]) LIKE '%SILVER%'       THEN 'Silver'
                WHEN LEFT(ISNULL(s.HSNCode,''), 4) = '7108'  THEN 'Gold'
                WHEN LEFT(ISNULL(s.HSNCode,''), 4) = '7106'  THEN 'Silver'
                ELSE 'Other'
            END AS Metal,

            -- FIX 1: WeightUnit conversion for art.qty
            ISNULL(art.qty, 0) *
                CASE s.WeightUnit
                    WHEN 'Tola' THEN 11.664
                    WHEN 'Kg'   THEN 1000.0
                    ELSE 1.0
                END AS WeightGrams,

            -- FIX 2: art.total is GrandTotal share → convert to SubTotal share
            CASE
                WHEN ISNULL(s.GrandTotal, 0) > 0
                    THEN (ISNULL(art.total, 0) / s.GrandTotal) * s.SubTotal
                ELSE ISNULL(art.total, 0)
            END AS Value,
            s.Id AS SaleId

        FROM dbo.G_SaleRecords s
        CROSS APPLY OPENJSON(s.ArticlesJson)
            WITH ([desc]  NVARCHAR(200) '$.desc',
                  qty     DECIMAL(10,3) '$.qty',
                  total   DECIMAL(18,2) '$.total') art
        WHERE s.IsDeleted = 0
          AND s.ArticlesJson IS NOT NULL
          AND (@BranchId IS NULL OR s.BranchId = @BranchId)

        UNION ALL

        -- Without ArticlesJson
        SELECT
            CASE
                WHEN UPPER(s.ItemDescription) LIKE '%GOLD%'  THEN 'Gold'
                WHEN UPPER(s.ItemDescription) LIKE '%SILVER%' THEN 'Silver'
                WHEN LEFT(ISNULL(s.HSNCode,''), 4) = '7108'  THEN 'Gold'
                WHEN LEFT(ISNULL(s.HSNCode,''), 4) = '7106'  THEN 'Silver'
                ELSE 'Other'
            END,
            s.QuantityInGrams,
            s.SubTotal,
            s.Id
        FROM dbo.G_SaleRecords s
        WHERE s.IsDeleted = 0
          AND s.ArticlesJson IS NULL
          AND (@BranchId IS NULL OR s.BranchId = @BranchId)
    )
    SELECT
        ISNULL(SUM(CASE WHEN Metal='Gold'   THEN WeightGrams ELSE 0 END),0) AS GoldSoldGrams,
        ISNULL(SUM(CASE WHEN Metal='Gold'   THEN Value       ELSE 0 END),0) AS GoldSaleValue,
        COUNT(DISTINCT CASE WHEN Metal='Gold'   THEN SaleId END)            AS TotalGoldSaleRecords,
        ISNULL(SUM(CASE WHEN Metal='Silver' THEN WeightGrams ELSE 0 END),0) AS SilverSoldGrams,
        ISNULL(SUM(CASE WHEN Metal='Silver' THEN Value       ELSE 0 END),0) AS SilverSaleValue,
        COUNT(DISTINCT CASE WHEN Metal='Silver' THEN SaleId END)            AS TotalSilverSaleRecords
    FROM SaleArticles;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Invoice_CheckExists]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ── 2. CheckExists ────────────────────────────────────────────────────
CREATE PROCEDURE [dbo].[sp_G_Invoice_CheckExists]
    @SaleId INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM dbo.G_Invoices WHERE SaleId=@SaleId AND IsDeleted=0)
        SELECT 1 AS InvoiceExists, Id AS InvoiceDbId, InvoiceId, InvoiceDate, GrandTotal
        FROM   dbo.G_Invoices WHERE SaleId=@SaleId AND IsDeleted=0;
    ELSE
        SELECT 0 AS InvoiceExists, NULL AS InvoiceDbId, NULL AS InvoiceId,
               NULL AS InvoiceDate, NULL AS GrandTotal;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Invoice_Create]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_G_Invoice_Create]
    @InvoiceId  NVARCHAR(20),
    @SaleId     INT,
    @BranchId   INT           = NULL,
    @CreatedBy  INT           = NULL,
    @Remarks    NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE
        @CustomerName    NVARCHAR(100), @CustomerMobile  NVARCHAR(15),
        @CustomerAddress NVARCHAR(300), @GSTIN           NVARCHAR(20),
        @Email           NVARCHAR(100), @State           NVARCHAR(50),
        @StateCode       NVARCHAR(10),  @PinCode         NVARCHAR(10),
        @City            NVARCHAR(50),  @PAN             NVARCHAR(15),
        @PaymentMode     NVARCHAR(50),
        @ItemDescription NVARCHAR(200), @WeightUnit      NVARCHAR(10),
        @Quantity        DECIMAL(10,3), @Rate            DECIMAL(10,2),
        @MakingAmount    DECIMAL(10,2),
        @GSTPercent      DECIMAL(5,2),  @SGSTPercent     DECIMAL(5,2),
        @CGSTPercent     DECIMAL(5,2),
        @SubTotal        DECIMAL(18,2), @GSTAmount       DECIMAL(18,2),
        @SGSTAmount      DECIMAL(18,2), @CGSTAmount      DECIMAL(18,2),
        @GrandTotal      DECIMAL(18,2), @ArticlesJson    NVARCHAR(MAX);

    SELECT
        @CustomerName    = CustomerName,
        @CustomerMobile  = Mobile,
        @CustomerAddress = Address,
        @GSTIN           = GSTIN,
        @Email           = Email,
        @State           = State,
        @StateCode       = StateCode,
        @PinCode         = PinCode,
        @City            = City,
        @PAN             = PAN,
        @PaymentMode     = PaymentMode,
        @ItemDescription = ItemDescription,
        @WeightUnit      = WeightUnit,
        @Quantity        = Quantity,
        @Rate            = Rate,
        @MakingAmount    = ISNULL(MakingAmount, 0),
        @GSTPercent      = GSTPercent,
        @SGSTPercent     = ISNULL(SGSTPercent, GSTPercent/2),
        @CGSTPercent     = ISNULL(CGSTPercent, GSTPercent/2),
        @SubTotal        = SubTotal,
        @GSTAmount       = GSTAmount,
        @SGSTAmount      = ISNULL(SGSTAmount, 0),
        @CGSTAmount      = ISNULL(CGSTAmount, 0),
        @GrandTotal      = GrandTotal,
        @ArticlesJson    = ArticlesJson
    FROM dbo.G_SaleRecords
    WHERE Id = @SaleId AND IsDeleted = 0;

    IF @CustomerName IS NULL
    BEGIN
        SELECT -2 AS NewId, 'Sale record not found.' AS Message;
        RETURN;
    END

    -- If invoice exists for this sale (even soft-deleted), UPDATE and restore it
    IF EXISTS (SELECT 1 FROM dbo.G_Invoices WHERE SaleId = @SaleId)
    BEGIN
        UPDATE dbo.G_Invoices SET
            CustomerName    = @CustomerName,
            CustomerMobile  = @CustomerMobile,
            CustomerAddress = @CustomerAddress,
            GSTIN           = @GSTIN,
            Email           = @Email,
            State           = @State,
            StateCode       = @StateCode,
            PinCode         = @PinCode,
            City            = @City,
            PAN             = @PAN,
            PaymentMode     = @PaymentMode,
            ItemDescription = @ItemDescription,
            WeightUnit      = @WeightUnit,
            Quantity        = @Quantity,
            Rate            = @Rate,
            MakingAmount    = @MakingAmount,
            GSTPercent      = @GSTPercent,
            SGSTPercent     = @SGSTPercent,
            CGSTPercent     = @CGSTPercent,
            SubTotal        = @SubTotal,
            GSTAmount       = @GSTAmount,
            SGSTAmount      = @SGSTAmount,
            CGSTAmount      = @CGSTAmount,
            GrandTotal      = @GrandTotal,
            ArticlesJson    = @ArticlesJson,
            Remarks         = @Remarks,
            IsDeleted       = 0,        -- ← FIX: restore if previously soft-deleted
            DeletedAt       = NULL,     -- ← FIX: clear deletion timestamp
            DeletedBy       = NULL      -- ← FIX: clear deleted-by
        WHERE SaleId = @SaleId;

        SELECT Id AS NewId, 'Invoice updated successfully.' AS Message
        FROM dbo.G_Invoices WHERE SaleId = @SaleId;
        RETURN;
    END

    -- No existing invoice — insert fresh
    INSERT INTO dbo.G_Invoices
        (InvoiceId, SaleId,
         CustomerName, CustomerMobile, CustomerAddress,
         GSTIN, Email, State, StateCode, PinCode, City, PAN, PaymentMode,
         ItemDescription, WeightUnit, Quantity, Rate, MakingAmount,
         GSTPercent, SGSTPercent, CGSTPercent,
         SubTotal, GSTAmount, SGSTAmount, CGSTAmount, GrandTotal,
         ArticlesJson, BranchId, CreatedBy, Remarks, IsDeleted)
    VALUES
        (@InvoiceId, @SaleId,
         @CustomerName, @CustomerMobile, @CustomerAddress,
         @GSTIN, @Email, @State, @StateCode, @PinCode, @City, @PAN, @PaymentMode,
         @ItemDescription, @WeightUnit, @Quantity, @Rate, @MakingAmount,
         @GSTPercent, @SGSTPercent, @CGSTPercent,
         @SubTotal, @GSTAmount, @SGSTAmount, @CGSTAmount, @GrandTotal,
         @ArticlesJson, @BranchId, @CreatedBy, @Remarks, 0);

    SELECT SCOPE_IDENTITY() AS NewId, 'Invoice created successfully.' AS Message;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Invoice_Delete]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_G_Invoice_Delete]
    @Id        INT,
    @DeletedBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.G_Invoices
    WHERE Id = @Id;
    SELECT @@ROWCOUNT AS RowsAffected;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Invoice_GetAll]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ── 4. GetAll ─────────────────────────────────────────────────────────
CREATE PROCEDURE [dbo].[sp_G_Invoice_GetAll]
    @BranchId INT           = NULL,
    @Search   NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        i.Id, i.InvoiceId, i.InvoiceDate,
        i.CustomerName, i.CustomerMobile, i.CustomerAddress,
        i.City, i.State, i.StateCode,
        i.GSTIN, i.Email, i.PAN, i.PaymentMode,
        i.ItemDescription, i.WeightUnit, i.Quantity, i.Rate,
        i.MakingAmount,
        i.GSTPercent, i.SGSTPercent, i.CGSTPercent,
        i.SubTotal, i.GSTAmount, i.SGSTAmount, i.CGSTAmount, i.GrandTotal,
        i.ArticlesJson,
        i.Remarks, i.CreatedAt,
        s.SaleId,
        br.BranchName,
        u.FullName AS CreatedByName
    FROM dbo.G_Invoices i
    INNER JOIN dbo.G_SaleRecords s  ON i.SaleId    = s.Id
    LEFT  JOIN dbo.G_Branches   br ON i.BranchId   = br.BranchId
    LEFT  JOIN dbo.G_Users      u  ON i.CreatedBy  = u.UserId
    WHERE i.IsDeleted = 0
      AND (@BranchId IS NULL OR i.BranchId = @BranchId)
      AND (@Search   IS NULL
           OR i.CustomerName   LIKE '%'+@Search+'%'
           OR i.InvoiceId      LIKE '%'+@Search+'%'
           OR i.CustomerMobile LIKE '%'+@Search+'%')
    ORDER BY i.CreatedAt DESC;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Invoice_GetById]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ── 5. GetById ────────────────────────────────────────────────────────
CREATE PROCEDURE [dbo].[sp_G_Invoice_GetById]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        i.Id, i.InvoiceId, i.InvoiceDate,
        i.CustomerName, i.CustomerMobile, i.CustomerAddress,
        i.City, i.State, i.StateCode, i.PinCode,
        i.GSTIN, i.Email, i.PAN, i.PaymentMode,
        i.ItemDescription, i.WeightUnit, i.Quantity, i.Rate,
        i.MakingAmount,
        i.GSTPercent, i.SGSTPercent, i.CGSTPercent,
        i.SubTotal, i.GSTAmount, i.SGSTAmount, i.CGSTAmount, i.GrandTotal,
        i.ArticlesJson,
        i.Remarks, i.CreatedAt,
        s.SaleId,
        s.HSNCode, s.MakingChargeType, s.MakingCharge,
        s.Date AS SaleDate,
        br.BranchName, br.Address AS BranchAddress,
        br.Phone AS BranchPhone, br.Email AS BranchEmail,
        u.FullName AS CreatedByName
    FROM dbo.G_Invoices i
    INNER JOIN dbo.G_SaleRecords s  ON i.SaleId    = s.Id
    LEFT  JOIN dbo.G_Branches   br ON i.BranchId   = br.BranchId
    LEFT  JOIN dbo.G_Users      u  ON i.CreatedBy  = u.UserId
    WHERE i.Id = @Id AND i.IsDeleted = 0;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Invoice_GetNextId]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_G_Invoice_GetNextId]
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Count INT;
    SELECT @Count = ISNULL(MAX(CAST(RIGHT(InvoiceId,4) AS INT)),0)
    FROM dbo.G_Invoices WHERE InvoiceId LIKE 'G-INV-%';
    SELECT 'G-INV-' + RIGHT('0000'+CAST(@Count+1 AS NVARCHAR),4) AS NextId;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_MessageLog_GetAll]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_G_MessageLog_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT m.Id, m.RefType, m.RefId, m.RefNo, m.MessageType,
           m.Recipient, m.MessageBody, m.Status, m.ErrorMessage,
           m.SentAt, m.CreatedAt, u.FullName AS CreatedByName
    FROM dbo.G_MessageLog m
    LEFT JOIN dbo.G_Users u ON m.CreatedBy = u.UserId
    ORDER BY m.CreatedAt DESC;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_MessageLog_GetBySale]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_G_MessageLog_GetBySale]
    @RefId   INT,
    @RefType NVARCHAR(10) = 'SALE'
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, MessageType, Recipient, MessageBody, Status, ErrorMessage, SentAt, CreatedAt
    FROM dbo.G_MessageLog
    WHERE RefId=@RefId AND RefType=@RefType
    ORDER BY CreatedAt DESC;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_MessageLog_Insert]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- STEP 10: MESSAGE LOG SPs
-- =============================================

CREATE PROCEDURE [dbo].[sp_G_MessageLog_Insert]
    @RefType      NVARCHAR(10),
    @RefId        INT,
    @RefNo        NVARCHAR(20),
    @MessageType  NVARCHAR(20),
    @Recipient    NVARCHAR(200),
    @MessageBody  NVARCHAR(MAX),
    @Status       NVARCHAR(20),
    @ErrorMessage NVARCHAR(500) = NULL,
    @SentAt       DATETIME      = NULL,
    @CreatedBy    INT           = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.G_MessageLog
        (RefType,RefId,RefNo,MessageType,Recipient,MessageBody,Status,ErrorMessage,SentAt,CreatedBy)
    VALUES
        (@RefType,@RefId,@RefNo,@MessageType,@Recipient,@MessageBody,@Status,@ErrorMessage,@SentAt,@CreatedBy);
    SELECT SCOPE_IDENTITY() AS NewId;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Sale_Delete]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_G_Sale_Delete]
    @Id INT, @DeletedBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.G_SaleRecords
    SET IsDeleted=1, DeletedAt=GETDATE(), DeletedBy=@DeletedBy
    WHERE Id=@Id;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Sale_GetAll]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_G_Sale_GetAll]
    @Search   NVARCHAR(100) = NULL,
    @BranchId INT           = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        s.Id, s.SaleId, s.Date,
        s.CustomerName, s.Mobile, s.AlternateMobile,
        s.Address, s.City, s.State, s.StateCode, s.PinCode,
        s.Email, s.GSTIN, s.PaymentMode,
        s.ItemDescription, s.WeightUnit,
        s.Quantity, s.QuantityInGrams, s.Rate,
        s.MakingChargeType, s.MakingCharge, s.MakingAmount,
        s.SubTotal,
        s.GSTPercent, s.SGSTPercent, s.CGSTPercent,
        s.TaxMode, s.IGSTPercent,
        s.GSTAmount, s.SGSTAmount, s.CGSTAmount, s.IGSTAmount,
        s.GrandTotal,
        s.ArticlesJson, s.Remarks, s.CreatedAt,
        br.BranchName,
        u.FullName AS CreatedByName
    FROM dbo.G_SaleRecords s
    LEFT JOIN dbo.G_Branches br ON s.BranchId  = br.BranchId
    LEFT JOIN dbo.G_Users    u  ON s.CreatedBy = u.UserId
    WHERE s.IsDeleted = 0
      AND (@Search   IS NULL OR s.CustomerName LIKE '%'+@Search+'%'
                             OR s.SaleId       LIKE '%'+@Search+'%'
                             OR s.Mobile       LIKE '%'+@Search+'%')
      AND (@BranchId IS NULL OR s.BranchId = @BranchId)
    ORDER BY s.CreatedAt DESC;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Sale_GetById]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_G_Sale_GetById] @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        s.Id, s.SaleId, s.Date,
        s.CustomerName, s.Mobile, s.AlternateMobile,
        s.Address, s.City, s.State, s.StateCode, s.PinCode,
        s.Email, s.PAN, s.GSTIN, s.PaymentMode, s.Remarks,
        s.ItemDescription, s.HSNCode, s.WeightUnit,
        s.Quantity, s.QuantityInGrams, s.Rate,
        s.MakingChargeType, s.MakingCharge, s.MakingAmount,
        s.SubTotal,
        s.GSTPercent, s.SGSTPercent, s.CGSTPercent,
        s.TaxMode, s.IGSTPercent,
        s.GSTAmount, s.SGSTAmount, s.CGSTAmount, s.IGSTAmount,
        s.GrandTotal,
        s.ArticlesJson, s.CreatedAt,
        br.BranchName,
        u.FullName AS CreatedByName
    FROM dbo.G_SaleRecords s
    LEFT JOIN dbo.G_Branches br ON s.BranchId  = br.BranchId
    LEFT JOIN dbo.G_Users    u  ON s.CreatedBy = u.UserId
    WHERE s.Id = @Id AND s.IsDeleted = 0;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Sale_GetNextId]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Same revert for Sale and Invoice if you applied the fix there too:
CREATE PROCEDURE [dbo].[sp_G_Sale_GetNextId]
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Count INT;
    SELECT @Count = ISNULL(MAX(CAST(RIGHT(SaleId,4) AS INT)),0)
    FROM dbo.G_SaleRecords WHERE SaleId LIKE 'G-SAL-%';
    SELECT 'G-SAL-' + RIGHT('0000'+CAST(@Count+1 AS NVARCHAR),4) AS NextId;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Sale_Insert]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_G_Sale_Insert]
    @SaleId           NVARCHAR(20),
    @Date             DATE,
    @CustomerName     NVARCHAR(100),
    @Mobile           NVARCHAR(15),
    @AlternateMobile  NVARCHAR(15)   = NULL,
    @Address          NVARCHAR(300),
    @City             NVARCHAR(50)   = NULL,
    @State            NVARCHAR(50)   = NULL,
    @StateCode        NVARCHAR(5)    = NULL,
    @PinCode          NVARCHAR(10)   = NULL,
    @Email            NVARCHAR(100)  = NULL,
    @PAN              NVARCHAR(15)   = NULL,
    @GSTIN            NVARCHAR(20)   = NULL,
    @PaymentMode      NVARCHAR(30)   = NULL,
    @Remarks          NVARCHAR(300)  = NULL,
    @ItemDescription  NVARCHAR(200),
    @HSNCode          NVARCHAR(15)   = NULL,
    @WeightUnit       NVARCHAR(10)   = 'Grams',
    @Quantity         DECIMAL(10,3)  = 1,
    @Rate             DECIMAL(10,2)  = 0,
    @MakingChargeType NVARCHAR(20)   = 'None',
    @MakingCharge     DECIMAL(10,2)  = 0,
    @MakingAmount     DECIMAL(12,2)  = 0,   -- kept as param for app compat, not inserted
    @SubTotal         DECIMAL(12,2)  = 0,
    @GSTPercent       DECIMAL(5,2)   = 1.5,
    @SGSTPercent      DECIMAL(5,2)   = 0.75,
    @CGSTPercent      DECIMAL(5,2)   = 0.75,
    @TaxMode          NVARCHAR(10)   = 'GST_SGST',
    @IGSTPercent      DECIMAL(5,2)   = 0,
    @GSTAmount        DECIMAL(12,2)  = 0,
    @SGSTAmount       DECIMAL(12,2)  = 0,
    @CGSTAmount       DECIMAL(12,2)  = 0,
    @IGSTAmount       DECIMAL(12,2)  = 0,
    @GrandTotal       DECIMAL(12,2)  = 0,
    @ArticlesJson     NVARCHAR(MAX)  = NULL,
    @BranchId         INT            = NULL,
    @CreatedBy        INT            = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.G_SaleRecords
    (
        SaleId, Date, CustomerName, Mobile, AlternateMobile,
        Address, City, State, StateCode, PinCode,
        Email, PAN, GSTIN, PaymentMode, Remarks,
        ItemDescription, HSNCode, WeightUnit, Quantity, Rate,
        MakingChargeType, MakingCharge,
        SubTotal,
        GSTPercent, SGSTPercent, CGSTPercent,
        TaxMode, IGSTPercent,
        GSTAmount, SGSTAmount, CGSTAmount, IGSTAmount,
        GrandTotal,
        ArticlesJson, BranchId, CreatedBy
    )
    VALUES
    (
        @SaleId, @Date, @CustomerName, @Mobile, @AlternateMobile,
        @Address, @City, @State, @StateCode, @PinCode,
        @Email, @PAN, @GSTIN, @PaymentMode, @Remarks,
        @ItemDescription, @HSNCode, @WeightUnit, @Quantity, @Rate,
        @MakingChargeType, @MakingCharge,
        @SubTotal,
        @GSTPercent, @SGSTPercent, @CGSTPercent,
        @TaxMode, @IGSTPercent,
        @GSTAmount, @SGSTAmount, @CGSTAmount, @IGSTAmount,
        @GrandTotal,
        @ArticlesJson, @BranchId, @CreatedBy
    );
    SELECT SCOPE_IDENTITY() AS NewId;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Sale_Report]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_G_Sale_Report]
    @FromDate DATE          = NULL,
    @ToDate   DATE          = NULL,
    @Search   NVARCHAR(100) = NULL,
    @BranchId INT           = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        s.Id, s.SaleId, s.Date, s.CustomerName, s.Mobile, s.City,
        s.ItemDescription, s.WeightUnit, s.Quantity, s.QuantityInGrams,
        s.Rate, s.MakingChargeType, s.MakingCharge, s.MakingAmount,
        s.GSTPercent, s.SubTotal, s.GSTAmount, s.GrandTotal,
        br.BranchName
    FROM dbo.G_SaleRecords s
    LEFT JOIN dbo.G_Branches br ON s.BranchId = br.BranchId
    WHERE s.IsDeleted = 0
      AND (@FromDate IS NULL OR s.Date >= @FromDate)
      AND (@ToDate   IS NULL OR s.Date <= @ToDate)
      AND (@BranchId IS NULL OR s.BranchId = @BranchId)
      AND (@Search   IS NULL OR s.CustomerName LIKE '%'+@Search+'%')
    ORDER BY s.Date DESC;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Sale_Update]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_G_Sale_Update]
    @Id               INT,
    @Date             DATE,
    @CustomerName     NVARCHAR(100),
    @Mobile           NVARCHAR(15),
    @AlternateMobile  NVARCHAR(15)   = NULL,
    @Address          NVARCHAR(300),
    @City             NVARCHAR(50)   = NULL,
    @State            NVARCHAR(50)   = NULL,
    @StateCode        NVARCHAR(5)    = NULL,
    @PinCode          NVARCHAR(10)   = NULL,
    @Email            NVARCHAR(100)  = NULL,
    @PAN              NVARCHAR(15)   = NULL,
    @GSTIN            NVARCHAR(20)   = NULL,
    @PaymentMode      NVARCHAR(30)   = NULL,
    @Remarks          NVARCHAR(300)  = NULL,
    @ItemDescription  NVARCHAR(200),
    @HSNCode          NVARCHAR(15)   = NULL,
    @WeightUnit       NVARCHAR(10)   = 'Grams',
    @Quantity         DECIMAL(10,3),
    @Rate             DECIMAL(10,2),
    @MakingChargeType NVARCHAR(20)   = 'None',
    @MakingCharge     DECIMAL(10,2)  = 0,
    @MakingAmount     DECIMAL(12,2)  = 0,   -- kept as param for app compat, not updated
    @SubTotal         DECIMAL(12,2)  = 0,
    @GSTPercent       DECIMAL(5,2),
    @SGSTPercent      DECIMAL(5,2)   = 0.75,
    @CGSTPercent      DECIMAL(5,2)   = 0.75,
    @TaxMode          NVARCHAR(10)   = 'GST_SGST',
    @IGSTPercent      DECIMAL(5,2)   = 0,
    @GSTAmount        DECIMAL(12,2)  = 0,
    @SGSTAmount       DECIMAL(12,2)  = 0,
    @CGSTAmount       DECIMAL(12,2)  = 0,
    @IGSTAmount       DECIMAL(12,2)  = 0,
    @GrandTotal       DECIMAL(12,2)  = 0,
    @ArticlesJson     NVARCHAR(MAX)  = NULL,
    @UpdatedBy        INT            = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.G_SaleRecords SET
        Date             = @Date,
        CustomerName     = @CustomerName,
        Mobile           = @Mobile,
        AlternateMobile  = @AlternateMobile,
        Address          = @Address,
        City             = @City,
        State            = @State,
        StateCode        = @StateCode,
        PinCode          = @PinCode,
        Email            = @Email,
        PAN              = @PAN,
        GSTIN            = @GSTIN,
        PaymentMode      = @PaymentMode,
        Remarks          = @Remarks,
        ItemDescription  = @ItemDescription,
        HSNCode          = @HSNCode,
        WeightUnit       = @WeightUnit,
        Quantity         = @Quantity,
        Rate             = @Rate,
        MakingChargeType = @MakingChargeType,
        MakingCharge     = @MakingCharge,
        -- MakingAmount is computed, omitted
        SubTotal         = @SubTotal,
        GSTPercent       = @GSTPercent,
        SGSTPercent      = @SGSTPercent,
        CGSTPercent      = @CGSTPercent,
        TaxMode          = @TaxMode,
        IGSTPercent      = @IGSTPercent,
        GSTAmount        = @GSTAmount,
        SGSTAmount       = @SGSTAmount,
        CGSTAmount       = @CGSTAmount,
        IGSTAmount       = @IGSTAmount,
        GrandTotal       = @GrandTotal,
        ArticlesJson     = @ArticlesJson,
        UpdatedAt        = GETDATE(),
        UpdatedBy        = @UpdatedBy
    WHERE Id = @Id AND IsDeleted = 0;
    SELECT @@ROWCOUNT AS RowsAffected;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_Seller_GetAll]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_G_Seller_GetAll]
    @Search NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT SellerId, SellerCode, CompanyName, ContactPerson, Mobile, Email, City, PAN, GSTIN, IsActive
    FROM dbo.G_Sellers
    WHERE IsActive=1
      AND (@Search IS NULL OR CompanyName LIKE '%'+@Search+'%' OR Mobile LIKE '%'+@Search+'%')
    ORDER BY CompanyName;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_User_ChangePassword]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_G_User_ChangePassword]
    @UserId      INT,
    @OldPassword NVARCHAR(255) = NULL,   -- NULL = admin force-reset (no old pwd check)
    @NewPassword NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    -- If OldPassword provided, verify it
    IF @OldPassword IS NOT NULL
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.G_Users WHERE UserId=@UserId AND Password=@OldPassword)
        BEGIN
            SELECT 0 AS Success, 'Current password is incorrect.' AS Message;
            RETURN;
        END
    END
    UPDATE dbo.G_Users SET Password = @NewPassword WHERE UserId = @UserId;
    SELECT 1 AS Success, 'Password changed successfully.' AS Message;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_User_CheckUsername]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_G_User_CheckUsername]
    @Username  NVARCHAR(50),
    @ExcludeId INT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(1) AS UsernameExists
    FROM dbo.G_Users
    WHERE Username = @Username AND UserId != @ExcludeId;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_User_Create]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_G_User_Create]
    @Username NVARCHAR(50),
    @Password NVARCHAR(255),
    @FullName NVARCHAR(100),
    @Role     NVARCHAR(20)  = 'Staff',
    @Mobile   NVARCHAR(15)  = NULL,
    @Email    NVARCHAR(100) = NULL,
    @BranchId INT           = NULL
AS
BEGIN
    SET NOCOUNT ON;
    -- Check duplicate username
    IF EXISTS (SELECT 1 FROM dbo.G_Users WHERE Username = @Username)
    BEGIN
        SELECT -1 AS UserId, 'Username already exists.' AS Message;
        RETURN;
    END
    INSERT INTO dbo.G_Users (Username, Password, FullName, Role, Mobile, Email, BranchId, IsActive)
    VALUES (@Username, @Password, @FullName, @Role, @Mobile, @Email, @BranchId, 1);
    SELECT SCOPE_IDENTITY() AS UserId, 'User created successfully.' AS Message;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_User_GetAll]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_G_User_GetAll]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.UserId, u.Username, u.FullName, u.Role,
           u.Mobile, u.Email, u.IsActive, u.CreatedAt, u.LastLogin,
           br.BranchName
    FROM dbo.G_Users u
    LEFT JOIN dbo.G_Branches br ON u.BranchId = br.BranchId
    ORDER BY u.FullName;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_User_GetById]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_G_User_GetById]
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.UserId, u.Username, u.FullName, u.Role,
           u.Mobile, u.Email, u.IsActive, u.BranchId, u.CreatedAt,
           br.BranchName
    FROM dbo.G_Users u
    LEFT JOIN dbo.G_Branches br ON u.BranchId = br.BranchId
    WHERE u.UserId = @UserId;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_User_Login]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- STEP 9: USER / BRANCH / MASTER SPs
-- =============================================

CREATE PROCEDURE [dbo].[sp_G_User_Login]
    @Username NVARCHAR(50),
    @Password NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.UserId, u.Username, u.FullName, u.Role,
           u.BranchId, br.BranchName, br.City, u.Mobile, u.Email
    FROM dbo.G_Users u
    LEFT JOIN dbo.G_Branches br ON u.BranchId = br.BranchId
    WHERE u.Username=@Username AND u.Password=@Password AND u.IsActive=1;
    UPDATE dbo.G_Users SET LastLogin=GETDATE() WHERE Username=@Username;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_User_ToggleActive]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_G_User_ToggleActive]
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.G_Users
    SET IsActive = CASE WHEN IsActive=1 THEN 0 ELSE 1 END
    WHERE UserId = @UserId;
    SELECT IsActive AS NewStatus FROM dbo.G_Users WHERE UserId=@UserId;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_G_User_Update]    Script Date: 27-05-2026 17:22:16 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_G_User_Update]
    @UserId   INT,
    @FullName NVARCHAR(100),
    @Role     NVARCHAR(20)  = 'Staff',
    @Mobile   NVARCHAR(15)  = NULL,
    @Email    NVARCHAR(100) = NULL,
    @IsActive BIT           = 1,
    @BranchId INT           = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.G_Users
    SET FullName=@FullName, Role=@Role, Mobile=@Mobile,
        Email=@Email, IsActive=@IsActive, BranchId=@BranchId
    WHERE UserId = @UserId;
    SELECT @@ROWCOUNT AS RowsAffected;
END
GO
USE [master]
GO
ALTER DATABASE [GoldERP] SET  READ_WRITE 
GO
