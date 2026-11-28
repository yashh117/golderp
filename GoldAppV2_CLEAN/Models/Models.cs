using System.ComponentModel.DataAnnotations;

namespace GoldAppV2.Models
{
    // ════════════════════════════════════════════════
    // AUTH
    // ════════════════════════════════════════════════
    public class GoldUser
    {
        public int UserId { get; set; }
        public string Username { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Role { get; set; } = "Staff";
        public string BranchName { get; set; } = "";
        public string City { get; set; } = "";
        public string? Mobile { get; set; }
        public string? Email { get; set; }
        public bool IsActive { get; set; } = true;
        public int? BranchId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? LastLogin { get; set; }
    }

    // ════════════════════════════════════════════════
    // USER MANAGEMENT VIEW MODELS
    // ════════════════════════════════════════════════
    public class CreateUserViewModel
    {
        [Required] public string Username { get; set; } = "";
        [Required] public string Password { get; set; } = "";
        [Required] public string ConfirmPassword { get; set; } = "";
        [Required] public string FullName { get; set; } = "";
        public string Role { get; set; } = "Staff";
        public string? Mobile { get; set; }
        public string? Email { get; set; }
        public int? BranchId { get; set; }
    }

    public class ChangePasswordViewModel
    {
        [Required] public int UserId { get; set; }
        public string? OldPassword { get; set; }   // null = admin reset
        [Required] public string NewPassword { get; set; } = "";
        [Required] public string ConfirmPassword { get; set; } = "";
        public bool IsAdminReset { get; set; } = false;
        public string Username { get; set; } = "";
        public string FullName { get; set; } = "";
    }

    // ════════════════════════════════════════════════
    // BUY
    // ════════════════════════════════════════════════

    // File paths passed into InsertBuy / SaveBuyImages
    public class BuyImagePaths
    {
        public string? PhotoPath { get; set; }
        public string? AadhaarPath { get; set; }
        public string? JewelryPath { get; set; }
        public string? SigPhotoPath { get; set; }
        public string? SignaturePath { get; set; }
        public string? OthersPath { get; set; }
    }

    public class BuyRecord
    {
        public int Id { get; set; }
        public string RecordId { get; set; } = "";
        public DateTime Date { get; set; } = DateTime.Today;
        public string SellerType { get; set; } = "Walk-In";
        public int? SellerId { get; set; }
        [Required] public string FullName { get; set; } = "";
        [Required] public string Mobile { get; set; } = "";
        [Required] public string Address { get; set; } = "";
        public string? AlternateMobile { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PAN { get; set; }
        public string? AadhaarNo { get; set; }
        public string Item { get; set; } = "Gold";
        public string? ItemDescription { get; set; }
        public string Carat { get; set; } = "22K";
        public string? HSNCode { get; set; } = "71081300";
        public string WeightUnit { get; set; } = "Grams";
        public decimal Quantity { get; set; }
        public decimal QuantityInGrams { get; set; }
        public decimal Rate { get; set; }
        public decimal Total { get; set; }
        // ── File Paths ───────────────────────────────
        public string? PhotoPath { get; set; }
        public string? AadhaarPath { get; set; }
        public string? JewelryPath { get; set; }
        public string? SigPhotoPath { get; set; }
        public string? SignaturePath { get; set; }
        public string? OthersPath { get; set; }
        // ── Payment Fields ───────────────────────────
        public string? PaymentMode { get; set; }
        public string? BankAccount { get; set; }
        public string? IFSCCode { get; set; }
        public string? UPIRef { get; set; }
        // ── Multi-article JSON ───────────────────────
        public string? ArticlesJson { get; set; }
        /// <summary>
        /// AadhaarPath may hold several comma-separated identity-proof images.
        /// Legacy records with a single path still resolve to a one-element array.
        /// </summary>
        public string[] AadhaarPaths => string.IsNullOrWhiteSpace(AadhaarPath)
            ? System.Array.Empty<string>()
            : AadhaarPath.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        // ── Doc Flags (derived from path columns) ────
        public bool HasPhoto => !string.IsNullOrEmpty(PhotoPath);
        public bool HasAadhaar => !string.IsNullOrEmpty(AadhaarPath);
        public bool HasJewelry => !string.IsNullOrEmpty(JewelryPath);
        public bool HasSigPhoto => !string.IsNullOrEmpty(SigPhotoPath);
        public bool HasSignature => !string.IsNullOrEmpty(SignaturePath);
        public bool HasOthers => !string.IsNullOrEmpty(OthersPath);
        // ── Audit ────────────────────────────────────
        public string? BranchName { get; set; }
        public string? CreatedByName { get; set; }
        public string? Remarks { get; set; }
        public DateTime CreatedAt { get; set; }
        /// <summary>Which branch this purchase belongs to: "A" (Main) or "B" (Branch B). Defaults to "A".</summary>
        public string BillingBranch { get; set; } = "A";
    }

    // ════════════════════════════════════════════════
    // SALE
    // ════════════════════════════════════════════════
    public class SaleRecord
    {
        public int Id { get; set; }
        public string SaleId { get; set; } = "";
        public DateTime Date { get; set; } = DateTime.Today;
        public string BuyerType { get; set; } = "Walk-In";
        public int? BuyerId { get; set; }
        [Required] public string CustomerName { get; set; } = "";
        [Required] public string Mobile { get; set; } = "";
        [Required] public string Address { get; set; } = "";
        public string ItemDescription { get; set; } = "";
        public string? AlternateMobile { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? StateCode { get; set; }
        public string? PinCode { get; set; }
        public string? Email { get; set; }
        public string? PAN { get; set; }
        public string? GSTIN { get; set; }
        public string? HSNCode { get; set; } = "71081300";
        public string WeightUnit { get; set; } = "Grams";
        public decimal Quantity { get; set; } = 1;
        public decimal QuantityInGrams { get; set; }
        public decimal Rate { get; set; }
        public string MakingChargeType { get; set; } = "None";
        public decimal MakingCharge { get; set; } = 0;
        public decimal MakingAmount { get; set; }

        // ── Tax ──────────────────────────────────────
        /// <summary>"GST_SGST" (within-state: CGST + SGST) or "IGST" (interstate / export)</summary>
        public string TaxMode { get; set; } = "GST_SGST";

        /// <summary>Total GST rate = CGSTPercent + SGSTPercent (used when TaxMode = GST_SGST)</summary>
        public decimal GSTPercent { get; set; } = 1.5m;

        /// <summary>CGST rate (half of total GST in GST_SGST mode)</summary>
        public decimal CGSTPercent { get; set; } = 0.75m;

        /// <summary>SGST/UTGST rate (half of total GST in GST_SGST mode)</summary>
        public decimal SGSTPercent { get; set; } = 0.75m;

        /// <summary>IGST rate (used when TaxMode = IGST)</summary>
        public decimal IGSTPercent { get; set; } = 3m;

        // ── Tax Amounts ───────────────────────────────
        public decimal SubTotal { get; set; }

        /// <summary>Total tax amount (GSTAmount = CGSTAmount + SGSTAmount when GST_SGST, or IGSTAmount when IGST)</summary>
        public decimal GSTAmount { get; set; }
        public decimal CGSTAmount { get; set; }
        public decimal SGSTAmount { get; set; }

        /// <summary>IGST amount (populated when TaxMode = IGST, 0 otherwise)</summary>
        public decimal IGSTAmount { get; set; } = 0m;

        public decimal GrandTotal { get; set; }

        // ── Payment & Articles ───────────────────────
        public string? PaymentMode { get; set; }
        public string? ArticlesJson { get; set; }

        // ── Audit ────────────────────────────────────
        public string? BranchName { get; set; }
        public string? CreatedByName { get; set; }
        public string? Remarks { get; set; }
        public DateTime CreatedAt { get; set; }
        /// <summary>Which branch this sale belongs to: "A" (Main) or "B" (Branch B). Defaults to "A".</summary>
        public string BillingBranch { get; set; } = "A";
    }

    // ════════════════════════════════════════════════
    // INVOICE
    // ════════════════════════════════════════════════
    public class InvoiceRecord
    {
        // ── Primary Key ──────────────────────────────
        public int Id { get; set; }
        public string InvoiceId { get; set; } = "";   // e.g. G-INV-0001
        public string SaleId { get; set; } = "";      // e.g. G-SAL-0001
        public DateTime InvoiceDate { get; set; } = DateTime.Today;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // ── Customer / Consignee ─────────────────────
        public string? CustomerName { get; set; }
        public string? CustomerMobile { get; set; }
        public string? CustomerAddress { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? StateCode { get; set; }
        public string? PinCode { get; set; }
        public string? Email { get; set; }
        public string? GSTIN { get; set; }
        public string? PAN { get; set; }
        public string? PaymentMode { get; set; }

        // ── Item (legacy single-item fallback) ───────
        public string? ItemDescription { get; set; }
        public string? WeightUnit { get; set; } = "Grams";
        public decimal Quantity { get; set; }
        public decimal Rate { get; set; }
        public decimal MakingAmount { get; set; }
        public string? HSNCode { get; set; } = "71081300";

        // ── Multi-Article JSON ───────────────────────
        public string? ArticlesJson { get; set; }

        // ── Tax Mode ─────────────────────────────────
        /// <summary>"GST_SGST" (within-state: CGST + SGST) or "IGST" (interstate / export)</summary>
        public string TaxMode { get; set; } = "GST_SGST";

        // ── GST / Tax Rates ───────────────────────────
        /// <summary>Total GST rate = CGST + SGST (used when TaxMode = GST_SGST)</summary>
        public decimal GSTPercent { get; set; } = 1.5m;

        /// <summary>CGST rate</summary>
        public decimal CGSTPercent { get; set; } = 0.75m;

        /// <summary>SGST/UTGST rate</summary>
        public decimal SGSTPercent { get; set; } = 0.75m;

        /// <summary>IGST rate (used when TaxMode = IGST)</summary>
        public decimal IGSTPercent { get; set; } = 3m;

        // ── Tax Amounts ───────────────────────────────
        public decimal SubTotal { get; set; }

        /// <summary>Total tax = CGST+SGST or IGST depending on TaxMode</summary>
        public decimal GSTAmount { get; set; }
        public decimal CGSTAmount { get; set; }
        public decimal SGSTAmount { get; set; }

        /// <summary>IGST amount (populated when TaxMode = IGST, 0 otherwise)</summary>
        public decimal IGSTAmount { get; set; } = 0m;

        public decimal GrandTotal { get; set; }

        // ── Meta (from JOINs) ────────────────────────
        public string? Remarks { get; set; }
        public string? BranchName { get; set; }
        public string? CreatedByName { get; set; }
    }

    // ════════════════════════════════════════════════
    // MESSAGE LOG
    // ════════════════════════════════════════════════
    public class MessageLog
    {
        public int Id { get; set; }
        public string RefType { get; set; } = "";
        public string RefNo { get; set; } = "";
        public string MessageType { get; set; } = "";
        public string Recipient { get; set; } = "";
        public string MessageBody { get; set; } = "";
        public string Status { get; set; } = "";
        public string? ErrorMessage { get; set; }
        public DateTime? SentAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedByName { get; set; }
    }

    // ════════════════════════════════════════════════
    // DASHBOARD / REPORTS
    // ════════════════════════════════════════════════
    public class MonthlyData
    {
        public int Yr { get; set; }
        public int Mo { get; set; }
        public string MonthName { get; set; } = "";
        public int Count { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalGST { get; set; }
        public decimal TotalGrams { get; set; }
        public string Label => $"{(MonthName.Length >= 3 ? MonthName[..3] : MonthName)}'{Yr % 100:D2}";
    }

    public class InventoryStats
    {
        // ── Gold ─────────────────────────────────────
        public decimal GoldPurchasedGrams { get; set; }
        public decimal GoldSoldGrams { get; set; }
        public decimal GoldBuyValue { get; set; }
        public decimal GoldSaleValue { get; set; }
        public int TotalGoldBuyRecords { get; set; }
        public int TotalGoldSaleRecords { get; set; }

        // ── Silver ───────────────────────────────────
        public decimal SilverPurchasedGrams { get; set; }
        public decimal SilverSoldGrams { get; set; }
        public decimal SilverBuyValue { get; set; }
        public decimal SilverSaleValue { get; set; }
        public int TotalSilverBuyRecords { get; set; }
        public int TotalSilverSaleRecords { get; set; }

        // ── Computed — Gold ──────────────────────────
        public decimal GoldBalanceGrams => GoldPurchasedGrams - GoldSoldGrams;

        // ── Computed — Silver ────────────────────────
        public decimal SilverBalanceGrams => SilverPurchasedGrams - SilverSoldGrams;

        // ── Computed — Combined totals ───────────────
        public decimal TotalBuyValue => GoldBuyValue + SilverBuyValue;
        public decimal TotalSaleValue => GoldSaleValue + SilverSaleValue;
        public int TotalBuyRecords => TotalGoldBuyRecords + TotalSilverBuyRecords;
        public int TotalSaleRecords => TotalGoldSaleRecords + TotalSilverSaleRecords;
        public decimal ProfitLoss => TotalSaleValue - TotalBuyValue;
    }

    public class MonthlyMetalStats
    {
        // ── Gold ─────────────────────────────────────
        public decimal GoldPurchasedGrams { get; set; }
        public decimal GoldSoldGrams { get; set; }
        public decimal GoldBuyAmount { get; set; }
        public decimal GoldSaleAmount { get; set; }

        // ── Silver ───────────────────────────────────
        public decimal SilverPurchasedGrams { get; set; }
        public decimal SilverSoldGrams { get; set; }
        public decimal SilverBuyAmount { get; set; }
        public decimal SilverSaleAmount { get; set; }

        // ── Computed ─────────────────────────────────
        public decimal GoldBalanceGrams => GoldPurchasedGrams - GoldSoldGrams;
        public decimal SilverBalanceGrams => SilverPurchasedGrams - SilverSoldGrams;
    }

    public class DashboardStats
    {
        public int TotalBuy { get; set; }
        public decimal BuyAmount { get; set; }
        public decimal TotalWeightGrams { get; set; }
        public int TotalSale { get; set; }
        public decimal SaleAmount { get; set; }
        public int ThisMonthBuyCount { get; set; }
        public decimal ThisMonthBuyAmount { get; set; }
        public int ThisMonthSaleCount { get; set; }
        public decimal ThisMonthSaleAmount { get; set; }

        public List<MonthlyData> MonthlySales { get; set; } = new();
        public List<MonthlyData> MonthlyPurchases { get; set; } = new();
        public List<BuyRecord> RecentBuys { get; set; } = new();
        public List<SaleRecord> RecentSales { get; set; } = new();

        public InventoryStats Inventory { get; set; } = new();
        public MonthlyMetalStats MonthlyMetal { get; set; } = new();
    }
}