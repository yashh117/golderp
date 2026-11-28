-- =============================================
-- GOLD APPLICATION - ANTITHEFT MANAGEMENT
-- Database  : SB_CPA
-- Server    : 192.168.20.100
-- Prefix    : G_ (no conflict with existing tables)
-- ID Format : G-BUY-0001 / G-SAL-0001 (4 digits)
-- Updated   : Added WeightUnit + MakingCharges
-- =============================================

USE SB_CPA;
GO

-- =============================================
-- STEP 1: DROP EXISTING OBJECTS
-- =============================================
IF OBJECT_ID('dbo.sp_G_Dashboard_GetStats', 'P') IS NOT NULL DROP PROC dbo.sp_G_Dashboard_GetStats;
IF OBJECT_ID('dbo.sp_G_Buy_GetAll',         'P') IS NOT NULL DROP PROC dbo.sp_G_Buy_GetAll;
IF OBJECT_ID('dbo.sp_G_Buy_GetById',        'P') IS NOT NULL DROP PROC dbo.sp_G_Buy_GetById;
IF OBJECT_ID('dbo.sp_G_Buy_Insert',         'P') IS NOT NULL DROP PROC dbo.sp_G_Buy_Insert;
IF OBJECT_ID('dbo.sp_G_Buy_Delete',         'P') IS NOT NULL DROP PROC dbo.sp_G_Buy_Delete;
IF OBJECT_ID('dbo.sp_G_Buy_GetNextId',      'P') IS NOT NULL DROP PROC dbo.sp_G_Buy_GetNextId;
IF OBJECT_ID('dbo.sp_G_Buy_Report',         'P') IS NOT NULL DROP PROC dbo.sp_G_Buy_Report;
IF OBJECT_ID('dbo.sp_G_Sale_GetAll',        'P') IS NOT NULL DROP PROC dbo.sp_G_Sale_GetAll;
IF OBJECT_ID('dbo.sp_G_Sale_GetById',       'P') IS NOT NULL DROP PROC dbo.sp_G_Sale_GetById;
IF OBJECT_ID('dbo.sp_G_Sale_Insert',        'P') IS NOT NULL DROP PROC dbo.sp_G_Sale_Insert;
IF OBJECT_ID('dbo.sp_G_Sale_Delete',        'P') IS NOT NULL DROP PROC dbo.sp_G_Sale_Delete;
IF OBJECT_ID('dbo.sp_G_Sale_GetNextId',     'P') IS NOT NULL DROP PROC dbo.sp_G_Sale_GetNextId;
IF OBJECT_ID('dbo.sp_G_Sale_Report',        'P') IS NOT NULL DROP PROC dbo.sp_G_Sale_Report;
IF OBJECT_ID('dbo.sp_G_Invoice_GetAll',     'P') IS NOT NULL DROP PROC dbo.sp_G_Invoice_GetAll;
IF OBJECT_ID('dbo.sp_G_Branch_GetAll',      'P') IS NOT NULL DROP PROC dbo.sp_G_Branch_GetAll;
IF OBJECT_ID('dbo.sp_G_Buyer_GetAll',       'P') IS NOT NULL DROP PROC dbo.sp_G_Buyer_GetAll;
IF OBJECT_ID('dbo.sp_G_Seller_GetAll',      'P') IS NOT NULL DROP PROC dbo.sp_G_Seller_GetAll;
IF OBJECT_ID('dbo.sp_G_User_Login',         'P') IS NOT NULL DROP PROC dbo.sp_G_User_Login;
IF OBJECT_ID('dbo.sp_G_User_GetAll',        'P') IS NOT NULL DROP PROC dbo.sp_G_User_GetAll;
GO

IF OBJECT_ID('dbo.G_SaleRecords', 'U') IS NOT NULL DROP TABLE dbo.G_SaleRecords;
IF OBJECT_ID('dbo.G_BuyRecords',  'U') IS NOT NULL DROP TABLE dbo.G_BuyRecords;
IF OBJECT_ID('dbo.G_Sellers',     'U') IS NOT NULL DROP TABLE dbo.G_Sellers;
IF OBJECT_ID('dbo.G_Buyers',      'U') IS NOT NULL DROP TABLE dbo.G_Buyers;
IF OBJECT_ID('dbo.G_Branches',    'U') IS NOT NULL DROP TABLE dbo.G_Branches;
IF OBJECT_ID('dbo.G_Users',       'U') IS NOT NULL DROP TABLE dbo.G_Users;
GO

-- =============================================
-- STEP 2: MASTER TABLES
-- =============================================

-- G_Branches
CREATE TABLE dbo.G_Branches (
    BranchId    INT           IDENTITY(1,1) PRIMARY KEY,
    BranchCode  NVARCHAR(10)  NOT NULL UNIQUE,
    BranchName  NVARCHAR(100) NOT NULL,
    City        NVARCHAR(50)  NOT NULL,
    State       NVARCHAR(50)  NOT NULL,
    Address     NVARCHAR(300) NULL,
    Phone       NVARCHAR(15)  NULL,
    Email       NVARCHAR(100) NULL,
    IsActive    BIT           NOT NULL DEFAULT 1,
    CreatedAt   DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

-- G_Users
CREATE TABLE dbo.G_Users (
    UserId      INT           IDENTITY(1,1) PRIMARY KEY,
    Username    NVARCHAR(50)  NOT NULL UNIQUE,
    Password    NVARCHAR(255) NOT NULL,
    FullName    NVARCHAR(100) NOT NULL,
    Role        NVARCHAR(20)  NOT NULL DEFAULT 'Staff',  -- Admin / Staff / Manager
    BranchId    INT           NULL REFERENCES dbo.G_Branches(BranchId),
    Mobile      NVARCHAR(15)  NULL,
    Email       NVARCHAR(100) NULL,
    IsActive    BIT           NOT NULL DEFAULT 1,
    LastLogin   DATETIME      NULL,
    CreatedAt   DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

-- G_Buyers
CREATE TABLE dbo.G_Buyers (
    BuyerId         INT           IDENTITY(1,1) PRIMARY KEY,
    BuyerCode       NVARCHAR(20)  NOT NULL UNIQUE,
    FullName        NVARCHAR(100) NOT NULL,
    Mobile          NVARCHAR(15)  NOT NULL,
    AlternateMobile NVARCHAR(15)  NULL,
    Email           NVARCHAR(100) NULL,
    Address         NVARCHAR(300) NULL,
    City            NVARCHAR(50)  NULL,
    State           NVARCHAR(50)  NULL,
    PAN             NVARCHAR(15)  NULL,
    AadhaarNo       NVARCHAR(15)  NULL,
    GSTIN           NVARCHAR(20)  NULL,
    IsActive        BIT           NOT NULL DEFAULT 1,
    CreatedAt       DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

-- G_Sellers
CREATE TABLE dbo.G_Sellers (
    SellerId        INT           IDENTITY(1,1) PRIMARY KEY,
    SellerCode      NVARCHAR(20)  NOT NULL UNIQUE,
    CompanyName     NVARCHAR(100) NOT NULL,
    ContactPerson   NVARCHAR(100) NULL,
    Mobile          NVARCHAR(15)  NOT NULL,
    AlternateMobile NVARCHAR(15)  NULL,
    Email           NVARCHAR(100) NULL,
    Address         NVARCHAR(300) NULL,
    City            NVARCHAR(50)  NULL,
    State           NVARCHAR(50)  NULL,
    PAN             NVARCHAR(15)  NULL,
    GSTIN           NVARCHAR(20)  NULL,
    IsActive        BIT           NOT NULL DEFAULT 1,
    CreatedAt       DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

PRINT 'Master tables created.';
GO

-- =============================================
-- STEP 3: TRANSACTION TABLES
-- =============================================

-- G_BuyRecords (Purchase)
-- WeightUnit: Grams / Tola / Kg
-- 1 Tola = 11.664 grams | 1 Kg = 1000 grams
CREATE TABLE dbo.G_BuyRecords (
    Id               INT            IDENTITY(1,1) PRIMARY KEY,
    RecordId         NVARCHAR(20)   NOT NULL UNIQUE,   -- G-BUY-0001
    Date             DATE           NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    -- Seller Info
    SellerType       NVARCHAR(20)   NOT NULL DEFAULT 'Walk-In',  -- Walk-In / Registered
    SellerId         INT            NULL REFERENCES dbo.G_Sellers(SellerId),
    FullName         NVARCHAR(100)  NOT NULL,
    Mobile           NVARCHAR(15)   NOT NULL,
    AlternateMobile  NVARCHAR(15)   NULL,
    Address          NVARCHAR(300)  NOT NULL,
    City             NVARCHAR(50)   NULL,
    State            NVARCHAR(50)   NULL,
    PAN              NVARCHAR(15)   NULL,
    AadhaarNo        NVARCHAR(15)   NULL,
    -- Item Details
    Item             NVARCHAR(20)   NOT NULL DEFAULT 'Gold',     -- Gold / Silver
    ItemDescription  NVARCHAR(200)  NULL,
    Carat            NVARCHAR(10)   NOT NULL DEFAULT '22K',
    HSNCode          NVARCHAR(15)   NULL DEFAULT '71081300',
    -- Weight with Unit
    WeightUnit       NVARCHAR(10)   NOT NULL DEFAULT 'Grams',    -- Grams / Tola / Kg
    Quantity         DECIMAL(10,3)  NOT NULL DEFAULT 0,          -- in WeightUnit
    QuantityInGrams  AS (
        CASE WeightUnit
            WHEN 'Tola' THEN Quantity * 11.664
            WHEN 'Kg'   THEN Quantity * 1000
            ELSE Quantity
        END
    ) PERSISTED,                                                 -- auto converted to grams
    Rate             DECIMAL(10,2)  NOT NULL DEFAULT 0,          -- rate per WeightUnit
    Total            AS (Rate * Quantity) PERSISTED,             -- Rate x Quantity
    -- Documents
    PhotoBase64      NVARCHAR(MAX)  NULL,
    AadhaarBase64    NVARCHAR(MAX)  NULL,
    SignatureBase64  NVARCHAR(MAX)  NULL,
    -- Branch & Audit
    BranchId         INT            NULL REFERENCES dbo.G_Branches(BranchId),
    CreatedBy        INT            NULL REFERENCES dbo.G_Users(UserId),
    CreatedAt        DATETIME       NOT NULL DEFAULT GETDATE(),
    UpdatedAt        DATETIME       NULL,
    UpdatedBy        INT            NULL,
    Remarks          NVARCHAR(300)  NULL,
    IsDeleted        BIT            NOT NULL DEFAULT 0,
    DeletedAt        DATETIME       NULL,
    DeletedBy        INT            NULL
);
GO

-- G_SaleRecords (Sale + Invoice)
-- MakingCharges: charges for making/crafting jewellery
CREATE TABLE dbo.G_SaleRecords (
    Id               INT            IDENTITY(1,1) PRIMARY KEY,
    SaleId           NVARCHAR(20)   NOT NULL UNIQUE,   -- G-SAL-0001
    Date             DATE           NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    -- Buyer Info
    BuyerType        NVARCHAR(20)   NOT NULL DEFAULT 'Walk-In',  -- Walk-In / Registered
    BuyerId          INT            NULL REFERENCES dbo.G_Buyers(BuyerId),
    CustomerName     NVARCHAR(100)  NOT NULL,
    Mobile           NVARCHAR(15)   NOT NULL,
    AlternateMobile  NVARCHAR(15)   NULL,
    Address          NVARCHAR(300)  NOT NULL,
    City             NVARCHAR(50)   NULL,
    State            NVARCHAR(50)   NULL,
    Email            NVARCHAR(100)  NULL,
    PAN              NVARCHAR(15)   NULL,
    GSTIN            NVARCHAR(20)   NULL,
    -- Item Details
    ItemDescription  NVARCHAR(200)  NOT NULL,
    HSNCode          NVARCHAR(15)   NULL DEFAULT '71081300',
    -- Weight with Unit
    WeightUnit       NVARCHAR(10)   NOT NULL DEFAULT 'Grams',    -- Grams / Tola / Kg
    Quantity         DECIMAL(10,3)  NOT NULL DEFAULT 1,
    QuantityInGrams  AS (
        CASE WeightUnit
            WHEN 'Tola' THEN Quantity * 11.664
            WHEN 'Kg'   THEN Quantity * 1000
            ELSE Quantity
        END
    ) PERSISTED,
    Rate             DECIMAL(10,2)  NOT NULL DEFAULT 0,          -- rate per WeightUnit
    -- Making Charges
    MakingChargeType NVARCHAR(20)   NOT NULL DEFAULT 'PerGram',  -- PerGram / PerPiece / Percent / Fixed
    MakingCharge     DECIMAL(10,2)  NOT NULL DEFAULT 0,          -- value based on type
    MakingAmount     AS (
        CASE MakingChargeType
            WHEN 'PerGram'  THEN MakingCharge * CASE WeightUnit WHEN 'Tola' THEN Quantity * 11.664 WHEN 'Kg' THEN Quantity * 1000 ELSE Quantity END
            WHEN 'PerPiece' THEN MakingCharge
            WHEN 'Percent'  THEN (Rate * Quantity) * MakingCharge / 100
            WHEN 'Fixed'    THEN MakingCharge
            ELSE 0
        END
    ) PERSISTED,
    -- GST
    GSTPercent       DECIMAL(5,2)   NOT NULL DEFAULT 3,
    SubTotal         AS (Rate * Quantity) PERSISTED,
    GSTAmount        AS ((Rate * Quantity +
                          CASE MakingChargeType
                              WHEN 'PerGram'  THEN MakingCharge * CASE WeightUnit WHEN 'Tola' THEN Quantity * 11.664 WHEN 'Kg' THEN Quantity * 1000 ELSE Quantity END
                              WHEN 'PerPiece' THEN MakingCharge
                              WHEN 'Percent'  THEN (Rate * Quantity) * MakingCharge / 100
                              WHEN 'Fixed'    THEN MakingCharge
                              ELSE 0
                          END) * GSTPercent / 100) PERSISTED,
    GrandTotal       AS (Rate * Quantity +
                         CASE MakingChargeType
                             WHEN 'PerGram'  THEN MakingCharge * CASE WeightUnit WHEN 'Tola' THEN Quantity * 11.664 WHEN 'Kg' THEN Quantity * 1000 ELSE Quantity END
                             WHEN 'PerPiece' THEN MakingCharge
                             WHEN 'Percent'  THEN (Rate * Quantity) * MakingCharge / 100
                             WHEN 'Fixed'    THEN MakingCharge
                             ELSE 0
                         END +
                         (Rate * Quantity +
                          CASE MakingChargeType
                              WHEN 'PerGram'  THEN MakingCharge * CASE WeightUnit WHEN 'Tola' THEN Quantity * 11.664 WHEN 'Kg' THEN Quantity * 1000 ELSE Quantity END
                              WHEN 'PerPiece' THEN MakingCharge
                              WHEN 'Percent'  THEN (Rate * Quantity) * MakingCharge / 100
                              WHEN 'Fixed'    THEN MakingCharge
                              ELSE 0
                          END) * GSTPercent / 100) PERSISTED,
    -- Branch & Audit
    BranchId         INT            NULL REFERENCES dbo.G_Branches(BranchId),
    CreatedBy        INT            NULL REFERENCES dbo.G_Users(UserId),
    CreatedAt        DATETIME       NOT NULL DEFAULT GETDATE(),
    UpdatedAt        DATETIME       NULL,
    UpdatedBy        INT            NULL,
    Remarks          NVARCHAR(300)  NULL,
    IsDeleted        BIT            NOT NULL DEFAULT 0,
    DeletedAt        DATETIME       NULL,
    DeletedBy        INT            NULL
);
GO

PRINT 'Transaction tables created.';
GO

-- =============================================
-- STEP 4: SEED DATA
-- =============================================
INSERT INTO dbo.G_Branches (BranchCode, BranchName, City, State, Address, Phone)
VALUES ('BR001', 'Main Branch - Gurgaon', 'Gurgaon', 'Haryana',
        'SHOP NO 12, DEMO PLAZA, MG ROAD, SECTOR 14, GURUGRAM 122001',
        '+91 98765 43210');

INSERT INTO dbo.G_Users (Username, Password, FullName, Role, BranchId)
VALUES ('admin', 'admin123', 'Administrator', 'Admin', 1);
GO
PRINT 'Seed data inserted.';
GO

-- =============================================
-- STEP 5: STORED PROCEDURES
-- =============================================

-- Next Buy ID
CREATE PROCEDURE dbo.sp_G_Buy_GetNextId
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Count INT;
    SELECT @Count = ISNULL(MAX(CAST(RIGHT(RecordId, 4) AS INT)), 0)
    FROM dbo.G_BuyRecords WHERE RecordId LIKE 'G-BUY-%';
    SELECT 'G-BUY-' + RIGHT('0000' + CAST(@Count + 1 AS NVARCHAR), 4) AS NextId;
END
GO

-- Next Sale ID
CREATE PROCEDURE dbo.sp_G_Sale_GetNextId
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Count INT;
    SELECT @Count = ISNULL(MAX(CAST(RIGHT(SaleId, 4) AS INT)), 0)
    FROM dbo.G_SaleRecords WHERE SaleId LIKE 'G-SAL-%';
    SELECT 'G-SAL-' + RIGHT('0000' + CAST(@Count + 1 AS NVARCHAR), 4) AS NextId;
END
GO

-- Branch GetAll
CREATE PROCEDURE dbo.sp_G_Branch_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT BranchId, BranchCode, BranchName, City, State, Address, Phone, Email, IsActive
    FROM dbo.G_Branches WHERE IsActive = 1 ORDER BY BranchName;
END
GO

-- User Login
CREATE PROCEDURE dbo.sp_G_User_Login
    @Username NVARCHAR(50),
    @Password NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.G_Users SET LastLogin = GETDATE()
    WHERE Username = @Username AND Password = @Password AND IsActive = 1;
    SELECT u.UserId, u.Username, u.FullName, u.Role, b.BranchName, b.City
    FROM dbo.G_Users u
    LEFT JOIN dbo.G_Branches b ON u.BranchId = b.BranchId
    WHERE u.Username = @Username AND u.Password = @Password AND u.IsActive = 1;
END
GO

-- User GetAll
CREATE PROCEDURE dbo.sp_G_User_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.UserId, u.Username, u.FullName, u.Role,
           b.BranchName, u.Mobile, u.Email, u.IsActive, u.LastLogin
    FROM dbo.G_Users u
    LEFT JOIN dbo.G_Branches b ON u.BranchId = b.BranchId
    ORDER BY u.FullName;
END
GO

-- Buyer GetAll
CREATE PROCEDURE dbo.sp_G_Buyer_GetAll
    @Search NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT BuyerId, BuyerCode, FullName, Mobile, Email, City, GSTIN, IsActive
    FROM dbo.G_Buyers
    WHERE IsActive = 1
      AND (@Search IS NULL OR FullName LIKE '%'+@Search+'%' OR Mobile LIKE '%'+@Search+'%')
    ORDER BY FullName;
END
GO

-- Seller GetAll
CREATE PROCEDURE dbo.sp_G_Seller_GetAll
    @Search NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT SellerId, SellerCode, CompanyName, ContactPerson, Mobile, City, GSTIN, IsActive
    FROM dbo.G_Sellers
    WHERE IsActive = 1
      AND (@Search IS NULL OR CompanyName LIKE '%'+@Search+'%' OR Mobile LIKE '%'+@Search+'%')
    ORDER BY CompanyName;
END
GO

-- Buy GetAll
CREATE PROCEDURE dbo.sp_G_Buy_GetAll
    @Search   NVARCHAR(100) = NULL,
    @Item     NVARCHAR(20)  = NULL,
    @BranchId INT           = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        b.Id, b.RecordId, b.Date, b.FullName, b.Mobile,
        b.Address, b.City, b.State, b.Item, b.Carat,
        b.WeightUnit, b.Quantity, b.QuantityInGrams,
        b.Rate, b.Total,
        b.PAN, b.AadhaarNo, b.Remarks,
        br.BranchName, u.FullName AS CreatedByName, b.CreatedAt
    FROM dbo.G_BuyRecords b
    LEFT JOIN dbo.G_Branches br ON b.BranchId = br.BranchId
    LEFT JOIN dbo.G_Users    u  ON b.CreatedBy = u.UserId
    WHERE b.IsDeleted = 0
      AND (@Search   IS NULL OR b.FullName LIKE '%'+@Search+'%'
                             OR b.RecordId LIKE '%'+@Search+'%'
                             OR b.Mobile   LIKE '%'+@Search+'%')
      AND (@Item     IS NULL OR b.Item = @Item)
      AND (@BranchId IS NULL OR b.BranchId = @BranchId)
    ORDER BY b.CreatedAt DESC;
END
GO

-- Buy GetById
CREATE PROCEDURE dbo.sp_G_Buy_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        b.Id, b.RecordId, b.Date, b.FullName, b.Mobile, b.AlternateMobile,
        b.Address, b.City, b.State, b.PAN, b.AadhaarNo,
        b.Item, b.ItemDescription, b.Carat, b.HSNCode,
        b.WeightUnit, b.Quantity, b.QuantityInGrams,
        b.Rate, b.Total,
        b.PhotoBase64, b.AadhaarBase64, b.SignatureBase64,
        b.Remarks, b.CreatedAt,
        br.BranchName, u.FullName AS CreatedByName
    FROM dbo.G_BuyRecords b
    LEFT JOIN dbo.G_Branches br ON b.BranchId = br.BranchId
    LEFT JOIN dbo.G_Users    u  ON b.CreatedBy = u.UserId
    WHERE b.Id = @Id AND b.IsDeleted = 0;
END
GO

-- Buy Insert
CREATE PROCEDURE dbo.sp_G_Buy_Insert
    @RecordId        NVARCHAR(20),
    @Date            DATE,
    @FullName        NVARCHAR(100),
    @Mobile          NVARCHAR(15),
    @AlternateMobile NVARCHAR(15)  = NULL,
    @Address         NVARCHAR(300),
    @City            NVARCHAR(50)  = NULL,
    @State           NVARCHAR(50)  = NULL,
    @PAN             NVARCHAR(15)  = NULL,
    @AadhaarNo       NVARCHAR(15)  = NULL,
    @Item            NVARCHAR(20),
    @ItemDescription NVARCHAR(200) = NULL,
    @Carat           NVARCHAR(10),
    @HSNCode         NVARCHAR(15)  = NULL,
    @WeightUnit      NVARCHAR(10)  = 'Grams',
    @Quantity        DECIMAL(10,3),
    @Rate            DECIMAL(10,2),
    @PhotoBase64     NVARCHAR(MAX) = NULL,
    @AadhaarBase64   NVARCHAR(MAX) = NULL,
    @SignatureBase64  NVARCHAR(MAX) = NULL,
    @BranchId        INT           = NULL,
    @CreatedBy       INT           = NULL,
    @Remarks         NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.G_BuyRecords
        (RecordId, Date, FullName, Mobile, AlternateMobile, Address, City, State,
         PAN, AadhaarNo, Item, ItemDescription, Carat, HSNCode,
         WeightUnit, Quantity, Rate,
         PhotoBase64, AadhaarBase64, SignatureBase64,
         BranchId, CreatedBy, Remarks)
    VALUES
        (@RecordId, @Date, @FullName, @Mobile, @AlternateMobile, @Address, @City, @State,
         @PAN, @AadhaarNo, @Item, @ItemDescription, @Carat, @HSNCode,
         @WeightUnit, @Quantity, @Rate,
         @PhotoBase64, @AadhaarBase64, @SignatureBase64,
         @BranchId, @CreatedBy, @Remarks);
    SELECT SCOPE_IDENTITY() AS NewId;
END
GO

-- Buy Delete
CREATE PROCEDURE dbo.sp_G_Buy_Delete
    @Id INT, @DeletedBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.G_BuyRecords
    SET IsDeleted = 1, DeletedAt = GETDATE(), DeletedBy = @DeletedBy
    WHERE Id = @Id;
END
GO

-- Buy Report
CREATE PROCEDURE dbo.sp_G_Buy_Report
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
        b.Item, b.Carat, b.WeightUnit, b.Quantity, b.QuantityInGrams,
        b.Rate, b.Total, br.BranchName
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

-- Sale GetAll
CREATE PROCEDURE dbo.sp_G_Sale_GetAll
    @Search   NVARCHAR(100) = NULL,
    @BranchId INT           = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        s.Id, s.SaleId, s.Date, s.CustomerName, s.Mobile,
        s.Address, s.City, s.Email, s.GSTIN,
        s.ItemDescription, s.WeightUnit, s.Quantity, s.QuantityInGrams,
        s.Rate, s.MakingChargeType, s.MakingCharge, s.MakingAmount,
        s.GSTPercent, s.SubTotal, s.GSTAmount, s.GrandTotal,
        s.Remarks, s.CreatedAt,
        br.BranchName, u.FullName AS CreatedByName
    FROM dbo.G_SaleRecords s
    LEFT JOIN dbo.G_Branches br ON s.BranchId = br.BranchId
    LEFT JOIN dbo.G_Users    u  ON s.CreatedBy = u.UserId
    WHERE s.IsDeleted = 0
      AND (@Search   IS NULL OR s.CustomerName LIKE '%'+@Search+'%'
                             OR s.SaleId       LIKE '%'+@Search+'%'
                             OR s.Mobile       LIKE '%'+@Search+'%')
      AND (@BranchId IS NULL OR s.BranchId = @BranchId)
    ORDER BY s.CreatedAt DESC;
END
GO

-- Sale GetById
CREATE PROCEDURE dbo.sp_G_Sale_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        s.Id, s.SaleId, s.Date, s.CustomerName, s.Mobile, s.AlternateMobile,
        s.Address, s.City, s.State, s.Email, s.PAN, s.GSTIN,
        s.ItemDescription, s.HSNCode,
        s.WeightUnit, s.Quantity, s.QuantityInGrams,
        s.Rate, s.MakingChargeType, s.MakingCharge, s.MakingAmount,
        s.GSTPercent, s.SubTotal, s.GSTAmount, s.GrandTotal,
        s.Remarks, s.CreatedAt,
        br.BranchName, u.FullName AS CreatedByName
    FROM dbo.G_SaleRecords s
    LEFT JOIN dbo.G_Branches br ON s.BranchId = br.BranchId
    LEFT JOIN dbo.G_Users    u  ON s.CreatedBy = u.UserId
    WHERE s.Id = @Id AND s.IsDeleted = 0;
END
GO

-- Sale Insert
CREATE PROCEDURE dbo.sp_G_Sale_Insert
    @SaleId           NVARCHAR(20),
    @Date             DATE,
    @CustomerName     NVARCHAR(100),
    @Mobile           NVARCHAR(15),
    @AlternateMobile  NVARCHAR(15)  = NULL,
    @Address          NVARCHAR(300),
    @City             NVARCHAR(50)  = NULL,
    @State            NVARCHAR(50)  = NULL,
    @Email            NVARCHAR(100) = NULL,
    @PAN              NVARCHAR(15)  = NULL,
    @GSTIN            NVARCHAR(20)  = NULL,
    @ItemDescription  NVARCHAR(200),
    @HSNCode          NVARCHAR(15)  = NULL,
    @WeightUnit       NVARCHAR(10)  = 'Grams',
    @Quantity         DECIMAL(10,3),
    @Rate             DECIMAL(10,2),
    @MakingChargeType NVARCHAR(20)  = 'PerGram',
    @MakingCharge     DECIMAL(10,2) = 0,
    @GSTPercent       DECIMAL(5,2),
    @BranchId         INT           = NULL,
    @CreatedBy        INT           = NULL,
    @Remarks          NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.G_SaleRecords
        (SaleId, Date, CustomerName, Mobile, AlternateMobile, Address, City, State,
         Email, PAN, GSTIN, ItemDescription, HSNCode,
         WeightUnit, Quantity, Rate,
         MakingChargeType, MakingCharge, GSTPercent,
         BranchId, CreatedBy, Remarks)
    VALUES
        (@SaleId, @Date, @CustomerName, @Mobile, @AlternateMobile, @Address, @City, @State,
         @Email, @PAN, @GSTIN, @ItemDescription, @HSNCode,
         @WeightUnit, @Quantity, @Rate,
         @MakingChargeType, @MakingCharge, @GSTPercent,
         @BranchId, @CreatedBy, @Remarks);
    SELECT SCOPE_IDENTITY() AS NewId;
END
GO

-- Sale Delete
CREATE PROCEDURE dbo.sp_G_Sale_Delete
    @Id INT, @DeletedBy INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.G_SaleRecords
    SET IsDeleted = 1, DeletedAt = GETDATE(), DeletedBy = @DeletedBy
    WHERE Id = @Id;
END
GO

-- Sale Report
CREATE PROCEDURE dbo.sp_G_Sale_Report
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

-- Invoice GetAll
CREATE PROCEDURE dbo.sp_G_Invoice_GetAll
    @BranchId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        s.Id, s.SaleId, s.Date, s.CustomerName, s.Mobile,
        s.Address, s.Email, s.GSTIN, s.ItemDescription,
        s.WeightUnit, s.Quantity, s.Rate,
        s.MakingChargeType, s.MakingCharge, s.MakingAmount,
        s.GSTPercent, s.SubTotal, s.GSTAmount, s.GrandTotal,
        br.BranchName
    FROM dbo.G_SaleRecords s
    LEFT JOIN dbo.G_Branches br ON s.BranchId = br.BranchId
    WHERE s.IsDeleted = 0
      AND (@BranchId IS NULL OR s.BranchId = @BranchId)
    ORDER BY s.CreatedAt DESC;
END
GO

-- Dashboard
CREATE PROCEDURE dbo.sp_G_Dashboard_GetStats
    @BranchId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    -- Buy Stats
    SELECT COUNT(*) AS TotalBuy,
           ISNULL(SUM(Total), 0)         AS BuyAmount,
           ISNULL(SUM(Quantity), 0)      AS TotalQty,
           ISNULL(SUM(QuantityInGrams),0) AS TotalWeightGrams
    FROM dbo.G_BuyRecords
    WHERE IsDeleted = 0 AND (@BranchId IS NULL OR BranchId = @BranchId);

    -- Sale Stats
    SELECT COUNT(*) AS TotalSale,
           ISNULL(SUM(GrandTotal), 0) AS SaleAmount
    FROM dbo.G_SaleRecords
    WHERE IsDeleted = 0 AND (@BranchId IS NULL OR BranchId = @BranchId);

    -- Recent 5 Purchases
    SELECT TOP 5 b.Id, b.RecordId, b.Date, b.FullName,
                 b.Item, b.WeightUnit, b.Quantity, b.Total, br.BranchName
    FROM dbo.G_BuyRecords b
    LEFT JOIN dbo.G_Branches br ON b.BranchId = br.BranchId
    WHERE b.IsDeleted = 0 AND (@BranchId IS NULL OR b.BranchId = @BranchId)
    ORDER BY b.CreatedAt DESC;

    -- Recent 5 Sales
    SELECT TOP 5 s.Id, s.SaleId, s.Date, s.CustomerName,
                 s.ItemDescription, s.GrandTotal, br.BranchName
    FROM dbo.G_SaleRecords s
    LEFT JOIN dbo.G_Branches br ON s.BranchId = br.BranchId
    WHERE s.IsDeleted = 0 AND (@BranchId IS NULL OR s.BranchId = @BranchId)
    ORDER BY s.CreatedAt DESC;
END
GO

-- =============================================
-- STEP 6: VERIFY ALL CREATED
-- =============================================
PRINT '========================================';
PRINT 'TABLES (G_ prefix):';
SELECT name FROM sys.tables    WHERE name LIKE 'G_%' ORDER BY name;
PRINT 'STORED PROCEDURES (sp_G_ prefix):';
SELECT name FROM sys.procedures WHERE name LIKE 'sp_G_%' ORDER BY name;
PRINT '========================================';
PRINT 'SUCCESS! GoldApp DB Ready in SB_CPA';
PRINT '========================================';
GO








some = yashgoldapp
yash@123



6vl939aw6o - pass
workstation id=goldappdb.mssql.somee.com;packet size=4096;user id=yashgoldapp_SQLLogin_1;pwd=6vl939aw6o;data source=goldappdb.mssql.somee.com;persist security info=False;initial catalog=goldappdb;TrustServerCertificate=True  -string  