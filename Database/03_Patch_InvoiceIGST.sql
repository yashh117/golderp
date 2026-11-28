USE [GoldERP]
GO
/*
    Invoice printed with CGST+SGST even when the sale was IGST
    ----------------------------------------------------------
    sp_G_Invoice_GetById never selected TaxMode / IGSTPercent / IGSTAmount,
    so the invoice model always fell back to its default "GST_SGST" and the
    View / Print pages rendered the CGST + SGST columns.

    The columns exist on G_Invoices and are already populated correctly,
    they were simply missing from the SELECT list.
*/

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_G_Invoice_GetById]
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
        i.TaxMode, i.IGSTPercent, i.IGSTAmount,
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
