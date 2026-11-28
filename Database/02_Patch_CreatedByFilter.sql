USE [GoldERP]
GO
-- ═══════════════════════════════════════════════════
-- ADD @CreatedBy FILTER to sp_G_Buy_GetAll
-- ═══════════════════════════════════════════════════
ALTER PROCEDURE [dbo].[sp_G_Buy_GetAll]
    @Search    NVARCHAR(100) = NULL,
    @Item      NVARCHAR(20)  = NULL,
    @BranchId  INT           = NULL,
    @CreatedBy INT           = NULL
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
            @Item IS NULL
            OR (
                  b.ArticlesJson IS NOT NULL
                  AND b.ArticlesJson LIKE '%"itemType":"' + @Item + '"%'
               )
            OR (
                  b.ArticlesJson IS NULL
                  AND b.Item = @Item
               )
          )
      AND (@BranchId  IS NULL OR b.BranchId  = @BranchId)
      AND (@CreatedBy IS NULL OR b.CreatedBy = @CreatedBy)
    ORDER BY b.CreatedAt DESC;
END
GO

-- ═══════════════════════════════════════════════════
-- ADD @CreatedBy FILTER to sp_G_Sale_GetAll
-- ═══════════════════════════════════════════════════
ALTER PROCEDURE [dbo].[sp_G_Sale_GetAll]
    @Search    NVARCHAR(100) = NULL,
    @BranchId  INT           = NULL,
    @CreatedBy INT           = NULL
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
      AND (@BranchId  IS NULL OR s.BranchId  = @BranchId)
      AND (@CreatedBy IS NULL OR s.CreatedBy = @CreatedBy)
    ORDER BY s.CreatedAt DESC;
END
GO
