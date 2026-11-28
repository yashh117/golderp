using System.Data;
using System.Data.SqlClient;
using GoldAppV2.Models;

namespace GoldAppV2.Infrastructure
{
    public class GoldRepository
    {
        private readonly string _connStr;

        public GoldRepository(string connectionString)
        {
            _connStr = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        // ═══════════════════════════════════════════════════
        // BUY — GET NEXT ID
        // ═══════════════════════════════════════════════════
        public virtual string GetNextBuyId()
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Buy_GetNextId", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
                conn.Open();
                using var r = cmd.ExecuteReader();
                if (r.Read()) return r["NextId"] as string ?? "G-BUY-0001";
            }
            catch (Exception ex) { Log(ex); }
            return "G-BUY-0001";
        }

        /// <summary>Get next Buy ID for a specific branch. Branch "A" uses SP, Branch "B" uses GB-BUY- prefix with app-level counter.</summary>
        public virtual string GetNextBuyIdForBranch(string branch)
        {
            if (branch != "B") return GetNextBuyId();
            try
            {
                using var conn = new SqlConnection(_connStr);
                // Deleted numbers are free to reuse — uniqueness is enforced by the filtered
                // index UQ_G_BuyRecords_RecordId_Active, which only covers live rows.
                using var cmd = new SqlCommand(
                    "SELECT ISNULL(MAX(CAST(RIGHT(RecordId, 4) AS INT)), 0) FROM dbo.G_BuyRecords WHERE RecordId LIKE 'GB-BUY-%' AND IsDeleted = 0", conn)
                { CommandTimeout = 30 };
                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return "GB-BUY-" + (count + 1).ToString("D4");
            }
            catch (Exception ex) { Log(ex); }
            return "GB-BUY-0001";
        }

        // ═══════════════════════════════════════════════════
        // BUY — GET ALL
        // ═══════════════════════════════════════════════════
        public virtual List<BuyRecord> GetAllBuyRecords(string? search = null, string? item = null, int? branchId = null, int? createdBy = null)
        {
            var list = new List<BuyRecord>();
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Buy_GetAll", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 60 };
                cmd.Parameters.Add(new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = NullIfEmpty(search) });
                cmd.Parameters.Add(new SqlParameter("@Item", SqlDbType.NVarChar, 20) { Value = NullIfEmpty(item) });
                cmd.Parameters.Add(new SqlParameter("@BranchId", SqlDbType.Int) { Value = branchId.HasValue ? (object)branchId.Value : DBNull.Value });
                if (createdBy.HasValue)
                    cmd.Parameters.Add(new SqlParameter("@CreatedBy", SqlDbType.Int) { Value = createdBy.Value });
                conn.Open();
                using var r = cmd.ExecuteReader();
                while (r.Read()) list.Add(MapBuy(r));
            }
            catch (Exception ex) { Log(ex); }
            return list;
        }

        // ═══════════════════════════════════════════════════
        // BUY — GET BY ID
        // ═══════════════════════════════════════════════════
        public virtual BuyRecord? GetBuyById(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Buy_GetById", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
                cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = id });
                conn.Open();
                using var r = cmd.ExecuteReader();
                if (r.Read()) return MapBuy(r);
            }
            catch (Exception ex) { Log(ex); }
            return null;
        }

        // ═══════════════════════════════════════════════════
        // BUY — INSERT
        // ═══════════════════════════════════════════════════
        public virtual int InsertBuy(BuyRecord m, BuyImagePaths? paths = null, int? branchId = null, int? createdBy = null)
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Buy_Insert", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 60 };

                cmd.Parameters.Add(new SqlParameter("@RecordId", SqlDbType.NVarChar, 20) { Value = m.RecordId });
                cmd.Parameters.Add(new SqlParameter("@Date", SqlDbType.Date) { Value = m.Date });
                cmd.Parameters.Add(new SqlParameter("@SellerType", SqlDbType.NVarChar, 20) { Value = m.SellerType ?? "Walk-In" });
                cmd.Parameters.Add(new SqlParameter("@SellerId", SqlDbType.Int) { Value = m.SellerId.HasValue ? (object)m.SellerId.Value : DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@FullName", SqlDbType.NVarChar, 100) { Value = m.FullName });
                cmd.Parameters.Add(new SqlParameter("@Mobile", SqlDbType.NVarChar, 15) { Value = m.Mobile });
                cmd.Parameters.Add(new SqlParameter("@AlternateMobile", SqlDbType.NVarChar, 15) { Value = NullIfEmpty(m.AlternateMobile) });
                cmd.Parameters.Add(new SqlParameter("@Address", SqlDbType.NVarChar, 300) { Value = m.Address });
                cmd.Parameters.Add(new SqlParameter("@City", SqlDbType.NVarChar, 50) { Value = NullIfEmpty(m.City) });
                cmd.Parameters.Add(new SqlParameter("@State", SqlDbType.NVarChar, 50) { Value = NullIfEmpty(m.State) });
                cmd.Parameters.Add(new SqlParameter("@PAN", SqlDbType.NVarChar, 15) { Value = NullIfEmpty(m.PAN) });
                cmd.Parameters.Add(new SqlParameter("@AadhaarNo", SqlDbType.NVarChar, 15) { Value = NullIfEmpty(m.AadhaarNo) });
                cmd.Parameters.Add(new SqlParameter("@Item", SqlDbType.NVarChar, 20) { Value = m.Item });
                cmd.Parameters.Add(new SqlParameter("@ItemDescription", SqlDbType.NVarChar, 200) { Value = NullIfEmpty(m.ItemDescription) });
                cmd.Parameters.Add(new SqlParameter("@Carat", SqlDbType.NVarChar, 10) { Value = m.Carat });
                cmd.Parameters.Add(new SqlParameter("@HSNCode", SqlDbType.NVarChar, 15) { Value = NullIfEmpty(m.HSNCode) });
                cmd.Parameters.Add(new SqlParameter("@WeightUnit", SqlDbType.NVarChar, 10) { Value = m.WeightUnit ?? "Grams" });
                cmd.Parameters.Add(new SqlParameter("@Quantity", SqlDbType.Decimal) { Value = m.Quantity, Precision = 10, Scale = 3 });
                cmd.Parameters.Add(new SqlParameter("@Rate", SqlDbType.Decimal) { Value = m.Rate, Precision = 10, Scale = 2 });
                // ── Image paths ──────────────────────────────────────
                cmd.Parameters.Add(new SqlParameter("@PhotoPath", SqlDbType.NVarChar, 300) { Value = NullIfEmpty(paths?.PhotoPath) });
                cmd.Parameters.Add(new SqlParameter("@AadhaarPath", SqlDbType.NVarChar, 300) { Value = NullIfEmpty(paths?.AadhaarPath) });
                cmd.Parameters.Add(new SqlParameter("@JewelryPath", SqlDbType.NVarChar, 300) { Value = NullIfEmpty(paths?.JewelryPath) });
                cmd.Parameters.Add(new SqlParameter("@SigPhotoPath", SqlDbType.NVarChar, 300) { Value = NullIfEmpty(paths?.SigPhotoPath) });
                cmd.Parameters.Add(new SqlParameter("@SignaturePath", SqlDbType.NVarChar, 300) { Value = NullIfEmpty(paths?.SignaturePath) });
                cmd.Parameters.Add(new SqlParameter("@OthersPath", SqlDbType.NVarChar, 300) { Value = NullIfEmpty(paths?.OthersPath) });
                // ── Payment & articles ───────────────────────────────
                cmd.Parameters.Add(new SqlParameter("@PaymentMode", SqlDbType.NVarChar, 20) { Value = NullIfEmpty(m.PaymentMode) });
                cmd.Parameters.Add(new SqlParameter("@BankAccount", SqlDbType.NVarChar, 30) { Value = NullIfEmpty(m.BankAccount) });
                cmd.Parameters.Add(new SqlParameter("@IFSCCode", SqlDbType.NVarChar, 15) { Value = NullIfEmpty(m.IFSCCode) });
                cmd.Parameters.Add(new SqlParameter("@UPIRef", SqlDbType.NVarChar, 50) { Value = NullIfEmpty(m.UPIRef) });
                cmd.Parameters.Add(new SqlParameter("@ArticlesJson", SqlDbType.NVarChar, -1) { Value = NullIfEmpty(m.ArticlesJson) });
                cmd.Parameters.Add(new SqlParameter("@BranchId", SqlDbType.Int) { Value = branchId.HasValue ? (object)branchId.Value : DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@CreatedBy", SqlDbType.Int) { Value = createdBy.HasValue ? (object)createdBy.Value : DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Remarks", SqlDbType.NVarChar, 300) { Value = NullIfEmpty(m.Remarks) });

                conn.Open();
                using var r = cmd.ExecuteReader();
                if (r.Read()) return Convert.ToInt32(r["NewId"]);
            }
            catch (Exception ex) { Log(ex); }
            return 0;
        }

        // ═══════════════════════════════════════════════════
        // BUY — UPDATE
        // ═══════════════════════════════════════════════════
        public virtual bool UpdateBuy(BuyRecord m, int? updatedBy = null)
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Buy_Update", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 60 };

                cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = m.Id });
                cmd.Parameters.Add(new SqlParameter("@Date", SqlDbType.Date) { Value = m.Date });
                cmd.Parameters.Add(new SqlParameter("@FullName", SqlDbType.NVarChar, 100) { Value = m.FullName });
                cmd.Parameters.Add(new SqlParameter("@Mobile", SqlDbType.NVarChar, 15) { Value = m.Mobile });
                cmd.Parameters.Add(new SqlParameter("@AlternateMobile", SqlDbType.NVarChar, 15) { Value = NullIfEmpty(m.AlternateMobile) });
                cmd.Parameters.Add(new SqlParameter("@Address", SqlDbType.NVarChar, 300) { Value = m.Address });
                cmd.Parameters.Add(new SqlParameter("@City", SqlDbType.NVarChar, 50) { Value = NullIfEmpty(m.City) });
                cmd.Parameters.Add(new SqlParameter("@State", SqlDbType.NVarChar, 50) { Value = NullIfEmpty(m.State) });
                cmd.Parameters.Add(new SqlParameter("@PAN", SqlDbType.NVarChar, 15) { Value = NullIfEmpty(m.PAN) });
                cmd.Parameters.Add(new SqlParameter("@AadhaarNo", SqlDbType.NVarChar, 15) { Value = NullIfEmpty(m.AadhaarNo) });
                cmd.Parameters.Add(new SqlParameter("@Item", SqlDbType.NVarChar, 20) { Value = m.Item });
                cmd.Parameters.Add(new SqlParameter("@ItemDescription", SqlDbType.NVarChar, 200) { Value = NullIfEmpty(m.ItemDescription) });
                cmd.Parameters.Add(new SqlParameter("@Carat", SqlDbType.NVarChar, 10) { Value = m.Carat });
                cmd.Parameters.Add(new SqlParameter("@HSNCode", SqlDbType.NVarChar, 15) { Value = NullIfEmpty(m.HSNCode) });
                cmd.Parameters.Add(new SqlParameter("@WeightUnit", SqlDbType.NVarChar, 10) { Value = m.WeightUnit ?? "Grams" });
                cmd.Parameters.Add(new SqlParameter("@Quantity", SqlDbType.Decimal) { Value = m.Quantity, Precision = 10, Scale = 3 });
                cmd.Parameters.Add(new SqlParameter("@Rate", SqlDbType.Decimal) { Value = m.Rate, Precision = 10, Scale = 2 });
                // ── Image paths ──────────────────────────────────────
                cmd.Parameters.Add(new SqlParameter("@PhotoPath", SqlDbType.NVarChar, 300) { Value = NullIfEmpty(m.PhotoPath) });
                cmd.Parameters.Add(new SqlParameter("@AadhaarPath", SqlDbType.NVarChar, 300) { Value = NullIfEmpty(m.AadhaarPath) });
                cmd.Parameters.Add(new SqlParameter("@JewelryPath", SqlDbType.NVarChar, 300) { Value = NullIfEmpty(m.JewelryPath) });
                cmd.Parameters.Add(new SqlParameter("@SigPhotoPath", SqlDbType.NVarChar, 300) { Value = NullIfEmpty(m.SigPhotoPath) });
                cmd.Parameters.Add(new SqlParameter("@SignaturePath", SqlDbType.NVarChar, 300) { Value = NullIfEmpty(m.SignaturePath) });
                cmd.Parameters.Add(new SqlParameter("@OthersPath", SqlDbType.NVarChar, 300) { Value = NullIfEmpty(m.OthersPath) });
                // ── Payment & articles ───────────────────────────────
                cmd.Parameters.Add(new SqlParameter("@PaymentMode", SqlDbType.NVarChar, 20) { Value = NullIfEmpty(m.PaymentMode) });
                cmd.Parameters.Add(new SqlParameter("@BankAccount", SqlDbType.NVarChar, 30) { Value = NullIfEmpty(m.BankAccount) });
                cmd.Parameters.Add(new SqlParameter("@IFSCCode", SqlDbType.NVarChar, 15) { Value = NullIfEmpty(m.IFSCCode) });
                cmd.Parameters.Add(new SqlParameter("@UPIRef", SqlDbType.NVarChar, 50) { Value = NullIfEmpty(m.UPIRef) });
                cmd.Parameters.Add(new SqlParameter("@ArticlesJson", SqlDbType.NVarChar, -1) { Value = NullIfEmpty(m.ArticlesJson) });
                cmd.Parameters.Add(new SqlParameter("@UpdatedBy", SqlDbType.Int) { Value = updatedBy.HasValue ? (object)updatedBy.Value : DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Remarks", SqlDbType.NVarChar, 300) { Value = NullIfEmpty(m.Remarks) });

                conn.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex) { Log(ex); return false; }
        }

        // ═══════════════════════════════════════════════════
        // BUY — DELETE
        // ═══════════════════════════════════════════════════
        public virtual void DeleteBuy(int id, int? deletedBy = null)
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Buy_Delete", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
                cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = id });
                cmd.Parameters.Add(new SqlParameter("@DeletedBy", SqlDbType.Int) { Value = deletedBy.HasValue ? (object)deletedBy.Value : DBNull.Value });
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { Log(ex); }
        }

        // ═══════════════════════════════════════════════════
        // BUY — REPORT
        // ═══════════════════════════════════════════════════
        public virtual List<BuyRecord> GetBuyReport(DateTime? from, DateTime? to, string? item = null, string? search = null, int? branchId = null)
        {
            var list = new List<BuyRecord>();
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Buy_Report", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 60 };
                cmd.Parameters.Add(new SqlParameter("@FromDate", SqlDbType.Date) { Value = from.HasValue ? (object)from.Value : DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@ToDate", SqlDbType.Date) { Value = to.HasValue ? (object)to.Value : DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Item", SqlDbType.NVarChar, 20) { Value = NullIfEmpty(item) });
                cmd.Parameters.Add(new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = NullIfEmpty(search) });
                cmd.Parameters.Add(new SqlParameter("@BranchId", SqlDbType.Int) { Value = branchId.HasValue ? (object)branchId.Value : DBNull.Value });
                conn.Open();
                using var r = cmd.ExecuteReader();
                while (r.Read()) list.Add(MapBuy(r));
            }
            catch (Exception ex) { Log(ex); }
            return list;
        }

        // ═══════════════════════════════════════════════════
        // SALE — GET NEXT ID
        // ═══════════════════════════════════════════════════
        public virtual string GetNextSaleId()
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Sale_GetNextId", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
                conn.Open();
                using var r = cmd.ExecuteReader();
                if (r.Read()) return r["NextId"] as string ?? "G-SAL-0001";
            }
            catch (Exception ex) { Log(ex); }
            return "G-SAL-0001";
        }

        /// <summary>Get next Sale ID for a specific branch. Branch "A" uses SP, Branch "B" uses GB-SAL- prefix with app-level counter.</summary>
        public virtual string GetNextSaleIdForBranch(string branch)
        {
            if (branch != "B") return GetNextSaleId();
            try
            {
                using var conn = new SqlConnection(_connStr);
                // Deleted numbers are free to reuse — uniqueness is enforced by the filtered
                // index UQ_G_SaleRecords_SaleId_Active, which only covers live rows.
                using var cmd = new SqlCommand(
                    "SELECT ISNULL(MAX(CAST(RIGHT(SaleId, 4) AS INT)), 0) FROM dbo.G_SaleRecords WHERE SaleId LIKE 'GB-SAL-%' AND IsDeleted = 0", conn)
                { CommandTimeout = 30 };
                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return "GB-SAL-" + (count + 1).ToString("D4");
            }
            catch (Exception ex) { Log(ex); }
            return "GB-SAL-0001";
        }

        // ═══════════════════════════════════════════════════
        // SALE — GET ALL
        // ═══════════════════════════════════════════════════
        public virtual List<SaleRecord> GetAllSales(string? search = null, int? branchId = null, int? createdBy = null)
        {
            var list = new List<SaleRecord>();
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Sale_GetAll", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 60 };
                cmd.Parameters.Add(new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = NullIfEmpty(search) });
                cmd.Parameters.Add(new SqlParameter("@BranchId", SqlDbType.Int) { Value = branchId.HasValue ? (object)branchId.Value : DBNull.Value });
                if (createdBy.HasValue)
                    cmd.Parameters.Add(new SqlParameter("@CreatedBy", SqlDbType.Int) { Value = createdBy.Value });
                conn.Open();
                using var r = cmd.ExecuteReader();
                while (r.Read()) list.Add(MapSale(r));
            }
            catch (Exception ex) { Log(ex); }
            return list;
        }

        // ═══════════════════════════════════════════════════
        // SALE — GET BY ID
        // ═══════════════════════════════════════════════════
        public virtual SaleRecord? GetSaleById(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Sale_GetById", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
                cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = id });
                conn.Open();
                using var r = cmd.ExecuteReader();
                if (r.Read()) return MapSale(r);
            }
            catch (Exception ex) { Log(ex); }
            return null;
        }

        // ═══════════════════════════════════════════════════
        // SALE — INSERT
        // ═══════════════════════════════════════════════════
        public virtual int InsertSale(SaleRecord m, int? branchId = null, int? createdBy = null)
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Sale_Insert", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 60 };

                cmd.Parameters.Add(new SqlParameter("@SaleId", SqlDbType.NVarChar, 20) { Value = m.SaleId });
                cmd.Parameters.Add(new SqlParameter("@Date", SqlDbType.Date) { Value = m.Date });
                cmd.Parameters.Add(new SqlParameter("@CustomerName", SqlDbType.NVarChar, 100) { Value = m.CustomerName });
                cmd.Parameters.Add(new SqlParameter("@Mobile", SqlDbType.NVarChar, 15) { Value = m.Mobile });
                cmd.Parameters.Add(new SqlParameter("@AlternateMobile", SqlDbType.NVarChar, 15) { Value = NullIfEmpty(m.AlternateMobile) });
                cmd.Parameters.Add(new SqlParameter("@Address", SqlDbType.NVarChar, 300) { Value = m.Address });
                cmd.Parameters.Add(new SqlParameter("@City", SqlDbType.NVarChar, 50) { Value = NullIfEmpty(m.City) });
                cmd.Parameters.Add(new SqlParameter("@State", SqlDbType.NVarChar, 50) { Value = NullIfEmpty(m.State) });
                cmd.Parameters.Add(new SqlParameter("@StateCode", SqlDbType.NVarChar, 10) { Value = NullIfEmpty(m.StateCode) });
                cmd.Parameters.Add(new SqlParameter("@PinCode", SqlDbType.NVarChar, 10) { Value = NullIfEmpty(m.PinCode) });
                cmd.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = NullIfEmpty(m.Email) });
                cmd.Parameters.Add(new SqlParameter("@PAN", SqlDbType.NVarChar, 15) { Value = NullIfEmpty(m.PAN) });
                cmd.Parameters.Add(new SqlParameter("@GSTIN", SqlDbType.NVarChar, 20) { Value = NullIfEmpty(m.GSTIN) });
                cmd.Parameters.Add(new SqlParameter("@ItemDescription", SqlDbType.NVarChar, 200) { Value = m.ItemDescription });
                cmd.Parameters.Add(new SqlParameter("@HSNCode", SqlDbType.NVarChar, 15) { Value = NullIfEmpty(m.HSNCode) });
                cmd.Parameters.Add(new SqlParameter("@WeightUnit", SqlDbType.NVarChar, 10) { Value = m.WeightUnit ?? "Grams" });
                cmd.Parameters.Add(new SqlParameter("@Quantity", SqlDbType.Decimal) { Value = m.Quantity, Precision = 10, Scale = 3 });
                cmd.Parameters.Add(new SqlParameter("@Rate", SqlDbType.Decimal) { Value = m.Rate, Precision = 10, Scale = 2 });
                cmd.Parameters.Add(new SqlParameter("@MakingChargeType", SqlDbType.NVarChar, 20) { Value = m.MakingChargeType ?? "None" });
                cmd.Parameters.Add(new SqlParameter("@MakingCharge", SqlDbType.Decimal) { Value = m.MakingCharge, Precision = 10, Scale = 2 });
                cmd.Parameters.Add(new SqlParameter("@MakingAmount", SqlDbType.Decimal) { Value = m.MakingAmount, Precision = 18, Scale = 2 });
                // ── GST / SGST / CGST ────────────────────────────────
                cmd.Parameters.Add(new SqlParameter("@GSTPercent", SqlDbType.Decimal) { Value = m.GSTPercent, Precision = 5, Scale = 2 });
                cmd.Parameters.Add(new SqlParameter("@SGSTPercent", SqlDbType.Decimal) { Value = m.SGSTPercent, Precision = 5, Scale = 2 });
                cmd.Parameters.Add(new SqlParameter("@CGSTPercent", SqlDbType.Decimal) { Value = m.CGSTPercent, Precision = 5, Scale = 2 });
                cmd.Parameters.Add(new SqlParameter("@SubTotal", SqlDbType.Decimal) { Value = m.SubTotal, Precision = 18, Scale = 2 });
                cmd.Parameters.Add(new SqlParameter("@GSTAmount", SqlDbType.Decimal) { Value = m.GSTAmount, Precision = 18, Scale = 2 });
                cmd.Parameters.Add(new SqlParameter("@SGSTAmount", SqlDbType.Decimal) { Value = m.SGSTAmount, Precision = 18, Scale = 2 });
                cmd.Parameters.Add(new SqlParameter("@CGSTAmount", SqlDbType.Decimal) { Value = m.CGSTAmount, Precision = 18, Scale = 2 });
                cmd.Parameters.Add(new SqlParameter("@GrandTotal", SqlDbType.Decimal) { Value = m.GrandTotal, Precision = 18, Scale = 2 });
                // ── IGST ─────────────────────────────────────────────
                cmd.Parameters.Add(new SqlParameter("@TaxMode", SqlDbType.NVarChar, 10) { Value = m.TaxMode ?? "GST_SGST" });
                cmd.Parameters.Add(new SqlParameter("@IGSTPercent", SqlDbType.Decimal) { Value = m.IGSTPercent, Precision = 5, Scale = 2 });
                cmd.Parameters.Add(new SqlParameter("@IGSTAmount", SqlDbType.Decimal) { Value = m.IGSTAmount, Precision = 18, Scale = 2 });
                // ── Payment & articles ───────────────────────────────
                cmd.Parameters.Add(new SqlParameter("@PaymentMode", SqlDbType.NVarChar, 50) { Value = NullIfEmpty(m.PaymentMode) });
                cmd.Parameters.Add(new SqlParameter("@ArticlesJson", SqlDbType.NVarChar, -1) { Value = NullIfEmpty(m.ArticlesJson) });
                cmd.Parameters.Add(new SqlParameter("@BranchId", SqlDbType.Int) { Value = branchId.HasValue ? (object)branchId.Value : DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@CreatedBy", SqlDbType.Int) { Value = createdBy.HasValue ? (object)createdBy.Value : DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Remarks", SqlDbType.NVarChar, 300) { Value = NullIfEmpty(m.Remarks) });

                conn.Open();
                using var r = cmd.ExecuteReader();
                if (r.Read()) return Convert.ToInt32(r["NewId"]);
            }
            catch (Exception ex) { Log(ex); }
            return 0;
        }

        // ═══════════════════════════════════════════════════
        // SALE — UPDATE
        // ═══════════════════════════════════════════════════
        public virtual bool UpdateSale(SaleRecord m, int? updatedBy = null)
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Sale_Update", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 60 };

                cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = m.Id });
                cmd.Parameters.Add(new SqlParameter("@Date", SqlDbType.Date) { Value = m.Date });
                cmd.Parameters.Add(new SqlParameter("@CustomerName", SqlDbType.NVarChar, 100) { Value = m.CustomerName });
                cmd.Parameters.Add(new SqlParameter("@Mobile", SqlDbType.NVarChar, 15) { Value = m.Mobile });
                cmd.Parameters.Add(new SqlParameter("@AlternateMobile", SqlDbType.NVarChar, 15) { Value = NullIfEmpty(m.AlternateMobile) });
                cmd.Parameters.Add(new SqlParameter("@Address", SqlDbType.NVarChar, 300) { Value = m.Address });
                cmd.Parameters.Add(new SqlParameter("@City", SqlDbType.NVarChar, 50) { Value = NullIfEmpty(m.City) });
                cmd.Parameters.Add(new SqlParameter("@State", SqlDbType.NVarChar, 50) { Value = NullIfEmpty(m.State) });
                cmd.Parameters.Add(new SqlParameter("@StateCode", SqlDbType.NVarChar, 10) { Value = NullIfEmpty(m.StateCode) });
                cmd.Parameters.Add(new SqlParameter("@PinCode", SqlDbType.NVarChar, 10) { Value = NullIfEmpty(m.PinCode) });
                cmd.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = NullIfEmpty(m.Email) });
                cmd.Parameters.Add(new SqlParameter("@PAN", SqlDbType.NVarChar, 15) { Value = NullIfEmpty(m.PAN) });
                cmd.Parameters.Add(new SqlParameter("@GSTIN", SqlDbType.NVarChar, 20) { Value = NullIfEmpty(m.GSTIN) });
                cmd.Parameters.Add(new SqlParameter("@ItemDescription", SqlDbType.NVarChar, 200) { Value = m.ItemDescription });
                cmd.Parameters.Add(new SqlParameter("@HSNCode", SqlDbType.NVarChar, 15) { Value = NullIfEmpty(m.HSNCode) });
                cmd.Parameters.Add(new SqlParameter("@WeightUnit", SqlDbType.NVarChar, 10) { Value = m.WeightUnit ?? "Grams" });
                cmd.Parameters.Add(new SqlParameter("@Quantity", SqlDbType.Decimal) { Value = m.Quantity, Precision = 10, Scale = 3 });
                cmd.Parameters.Add(new SqlParameter("@Rate", SqlDbType.Decimal) { Value = m.Rate, Precision = 10, Scale = 2 });
                cmd.Parameters.Add(new SqlParameter("@MakingChargeType", SqlDbType.NVarChar, 20) { Value = m.MakingChargeType ?? "None" });
                cmd.Parameters.Add(new SqlParameter("@MakingCharge", SqlDbType.Decimal) { Value = m.MakingCharge, Precision = 10, Scale = 2 });
                // ── GST / SGST / CGST ────────────────────────────────
                cmd.Parameters.Add(new SqlParameter("@GSTPercent", SqlDbType.Decimal) { Value = m.GSTPercent, Precision = 5, Scale = 2 });
                cmd.Parameters.Add(new SqlParameter("@SGSTPercent", SqlDbType.Decimal) { Value = m.SGSTPercent, Precision = 5, Scale = 2 });
                cmd.Parameters.Add(new SqlParameter("@CGSTPercent", SqlDbType.Decimal) { Value = m.CGSTPercent, Precision = 5, Scale = 2 });
                cmd.Parameters.Add(new SqlParameter("@SubTotal", SqlDbType.Decimal) { Value = m.SubTotal, Precision = 18, Scale = 2 });
                cmd.Parameters.Add(new SqlParameter("@GSTAmount", SqlDbType.Decimal) { Value = m.GSTAmount, Precision = 18, Scale = 2 });
                cmd.Parameters.Add(new SqlParameter("@SGSTAmount", SqlDbType.Decimal) { Value = m.SGSTAmount, Precision = 18, Scale = 2 });
                cmd.Parameters.Add(new SqlParameter("@CGSTAmount", SqlDbType.Decimal) { Value = m.CGSTAmount, Precision = 18, Scale = 2 });
                cmd.Parameters.Add(new SqlParameter("@GrandTotal", SqlDbType.Decimal) { Value = m.GrandTotal, Precision = 18, Scale = 2 });
                // ── IGST ─────────────────────────────────────────────
                cmd.Parameters.Add(new SqlParameter("@TaxMode", SqlDbType.NVarChar, 10) { Value = m.TaxMode ?? "GST_SGST" });
                cmd.Parameters.Add(new SqlParameter("@IGSTPercent", SqlDbType.Decimal) { Value = m.IGSTPercent, Precision = 5, Scale = 2 });
                cmd.Parameters.Add(new SqlParameter("@IGSTAmount", SqlDbType.Decimal) { Value = m.IGSTAmount, Precision = 18, Scale = 2 });
                // ── Payment & articles ───────────────────────────────
                cmd.Parameters.Add(new SqlParameter("@PaymentMode", SqlDbType.NVarChar, 50) { Value = NullIfEmpty(m.PaymentMode) });
                cmd.Parameters.Add(new SqlParameter("@ArticlesJson", SqlDbType.NVarChar, -1) { Value = NullIfEmpty(m.ArticlesJson) });
                cmd.Parameters.Add(new SqlParameter("@UpdatedBy", SqlDbType.Int) { Value = updatedBy.HasValue ? (object)updatedBy.Value : DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Remarks", SqlDbType.NVarChar, 300) { Value = NullIfEmpty(m.Remarks) });

                conn.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex) { Log(ex); return false; }
        }

        // ═══════════════════════════════════════════════════
        // SALE — DELETE
        // ═══════════════════════════════════════════════════
        public virtual void DeleteSale(int id, int? deletedBy = null)
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Sale_Delete", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
                cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = id });
                cmd.Parameters.Add(new SqlParameter("@DeletedBy", SqlDbType.Int) { Value = deletedBy.HasValue ? (object)deletedBy.Value : DBNull.Value });
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { Log(ex); }
        }

        // ═══════════════════════════════════════════════════
        // SALE — REPORT
        // ═══════════════════════════════════════════════════
        public virtual List<SaleRecord> GetSaleReport(DateTime? from, DateTime? to, string? search = null, int? branchId = null)
        {
            var list = new List<SaleRecord>();
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Sale_Report", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 60 };
                cmd.Parameters.Add(new SqlParameter("@FromDate", SqlDbType.Date) { Value = from.HasValue ? (object)from.Value : DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@ToDate", SqlDbType.Date) { Value = to.HasValue ? (object)to.Value : DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = NullIfEmpty(search) });
                cmd.Parameters.Add(new SqlParameter("@BranchId", SqlDbType.Int) { Value = branchId.HasValue ? (object)branchId.Value : DBNull.Value });
                conn.Open();
                using var r = cmd.ExecuteReader();
                while (r.Read()) list.Add(MapSale(r));
            }
            catch (Exception ex) { Log(ex); }
            return list;
        }

        // ═══════════════════════════════════════════════════
        // INVOICE — GET NEXT ID
        // ═══════════════════════════════════════════════════
        public virtual string GetNextInvoiceId()
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Invoice_GetNextId", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
                conn.Open();
                using var r = cmd.ExecuteReader();
                if (r.Read()) return r["NextId"] as string ?? "G-INV-0001";
            }
            catch (Exception ex) { Log(ex); }
            return "G-INV-0001";
        }

        /// <summary>Next Invoice ID for a branch. Branch "A" uses the SP, Branch "B" uses the GB-INV- series.</summary>
        public virtual string GetNextInvoiceIdForBranch(string branch)
        {
            if (branch != "B") return GetNextInvoiceId();
            try
            {
                using var conn = new SqlConnection(_connStr);
                // InvoiceId has a plain UNIQUE constraint (unlike RecordId/SaleId), so deleted
                // invoice numbers stay taken and must still be counted here.
                using var cmd = new SqlCommand(
                    "SELECT ISNULL(MAX(CAST(RIGHT(InvoiceId, 4) AS INT)), 0) FROM dbo.G_Invoices WHERE InvoiceId LIKE 'GB-INV-%'", conn)
                { CommandTimeout = 30 };
                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return "GB-INV-" + (count + 1).ToString("D4");
            }
            catch (Exception ex) { Log(ex); }
            return "GB-INV-0001";
        }

        /// <summary>Next Invoice ID in the same branch series as the sale it belongs to.</summary>
        public virtual string GetNextInvoiceIdForSale(int saleId) =>
            GetNextInvoiceIdForBranch(GetSaleBranch(saleId));

        /// <summary>Branch of a sale, derived from its SaleId prefix ("GB-" = Branch B).</summary>
        private string GetSaleBranch(int saleId)
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("SELECT SaleId FROM dbo.G_SaleRecords WHERE Id = @Id", conn)
                { CommandTimeout = 30 };
                cmd.Parameters.AddWithValue("@Id", saleId);
                conn.Open();
                var id = cmd.ExecuteScalar() as string;
                if (id != null && id.StartsWith("GB-")) return "B";
            }
            catch (Exception ex) { Log(ex); }
            return "A";
        }

        // ═══════════════════════════════════════════════════
        // INVOICE — CREATE
        // ═══════════════════════════════════════════════════
        public virtual (int newId, string message) CreateInvoice(int saleId, int? branchId = null, int? createdBy = null)
        {
            try
            {
                // A Branch B sale must get a Branch B invoice number, matching the preview.
                var invoiceId = GetNextInvoiceIdForSale(saleId);
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Invoice_Create", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 60 };
                cmd.Parameters.Add(new SqlParameter("@InvoiceId", SqlDbType.NVarChar, 20) { Value = invoiceId });
                cmd.Parameters.Add(new SqlParameter("@SaleId", SqlDbType.Int) { Value = saleId });
                cmd.Parameters.Add(new SqlParameter("@BranchId", SqlDbType.Int) { Value = branchId.HasValue ? (object)branchId.Value : DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@CreatedBy", SqlDbType.Int) { Value = createdBy.HasValue ? (object)createdBy.Value : DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Remarks", SqlDbType.NVarChar, 300) { Value = DBNull.Value });
                conn.Open();
                using var r = cmd.ExecuteReader();
                if (r.Read()) return (Convert.ToInt32(r["NewId"]), r["Message"] as string ?? "");
            }
            catch (Exception ex) { Log(ex); }
            return (0, "Error creating invoice.");
        }

        // ═══════════════════════════════════════════════════
        // INVOICE — GET ALL
        // ═══════════════════════════════════════════════════
        public virtual List<InvoiceRecord> GetAllInvoices(int? branchId = null, string? search = null)
        {
            var list = new List<InvoiceRecord>();
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Invoice_GetAll", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 60 };
                cmd.Parameters.Add(new SqlParameter("@BranchId", SqlDbType.Int) { Value = branchId.HasValue ? (object)branchId.Value : DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = NullIfEmpty(search) });
                conn.Open();
                using var r = cmd.ExecuteReader();
                while (r.Read()) list.Add(MapInvoice(r));
            }
            catch (Exception ex) { Log(ex); }
            return list;
        }

        // ═══════════════════════════════════════════════════
        // INVOICE — GET BY ID
        // ═══════════════════════════════════════════════════
        public virtual InvoiceRecord? GetInvoiceById(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Invoice_GetById", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
                cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = id });
                conn.Open();
                using var r = cmd.ExecuteReader();
                if (r.Read()) return MapInvoice(r);
            }
            catch (Exception ex) { Log(ex); }
            return null;
        }

        // ═══════════════════════════════════════════════════
        // INVOICE — DELETE (soft)
        // ═══════════════════════════════════════════════════
        public virtual bool DeleteInvoice(int id, int? deletedBy = null)
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Invoice_Delete", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
                cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = id });
                cmd.Parameters.Add(new SqlParameter("@DeletedBy", SqlDbType.Int) { Value = deletedBy.HasValue ? (object)deletedBy.Value : DBNull.Value });
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar() ?? 0) > 0;
            }
            catch (Exception ex) { Log(ex); return false; }
        }

        // ═══════════════════════════════════════════════════
        // INVOICE — CHECK EXISTS
        // ═══════════════════════════════════════════════════
        public virtual (bool exists, int invoiceId) CheckInvoiceExists(int saleId)
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Invoice_CheckExists", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
                cmd.Parameters.Add(new SqlParameter("@SaleId", SqlDbType.Int) { Value = saleId });
                conn.Open();
                using var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    bool exists = Convert.ToBoolean(r["InvoiceExists"]);
                    int invId = r["InvoiceDbId"] != DBNull.Value ? Convert.ToInt32(r["InvoiceDbId"]) : 0;
                    return (exists, invId);
                }
            }
            catch (Exception ex) { Log(ex); }
            return (false, 0);
        }

        // ═══════════════════════════════════════════════════
        // DASHBOARD
        // ═══════════════════════════════════════════════════
        public virtual DashboardStats GetDashboardStats(int? branchId = null)
        {
            var stats = new DashboardStats();
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Dashboard_GetStats", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 60 };
                cmd.Parameters.Add(new SqlParameter("@BranchId", SqlDbType.Int)
                { Value = branchId.HasValue ? (object)branchId.Value : DBNull.Value });
                conn.Open();
                using var r = cmd.ExecuteReader();

                // ── RS 1: All-time Buy stats ─────────────────
                if (r.Read())
                {
                    stats.TotalBuy = r["TotalBuy"] != DBNull.Value ? Convert.ToInt32(r["TotalBuy"]) : 0;
                    stats.BuyAmount = r["BuyAmount"] != DBNull.Value ? Convert.ToDecimal(r["BuyAmount"]) : 0;
                    stats.TotalWeightGrams = r["TotalWeightGrams"] != DBNull.Value ? Convert.ToDecimal(r["TotalWeightGrams"]) : 0;
                }
                // ── RS 2: All-time Sale stats ────────────────
                if (r.NextResult() && r.Read())
                {
                    stats.TotalSale = r["TotalSale"] != DBNull.Value ? Convert.ToInt32(r["TotalSale"]) : 0;
                    stats.SaleAmount = r["SaleAmount"] != DBNull.Value ? Convert.ToDecimal(r["SaleAmount"]) : 0;
                }
                // ── RS 3: This month stats ────────────────────
                if (r.NextResult() && r.Read())
                {
                    stats.ThisMonthBuyCount = r["ThisMonthBuyCount"] != DBNull.Value ? Convert.ToInt32(r["ThisMonthBuyCount"]) : 0;
                    stats.ThisMonthBuyAmount = r["ThisMonthBuyAmount"] != DBNull.Value ? Convert.ToDecimal(r["ThisMonthBuyAmount"]) : 0;
                    stats.ThisMonthSaleCount = r["ThisMonthSaleCount"] != DBNull.Value ? Convert.ToInt32(r["ThisMonthSaleCount"]) : 0;
                    stats.ThisMonthSaleAmount = r["ThisMonthSaleAmount"] != DBNull.Value ? Convert.ToDecimal(r["ThisMonthSaleAmount"]) : 0;
                }
                // ── RS 4: Monthly Sales ───────────────────────
                if (r.NextResult())
                    while (r.Read())
                        stats.MonthlySales.Add(new MonthlyData
                        {
                            Yr = Convert.ToInt32(r["Yr"]),
                            Mo = Convert.ToInt32(r["Mo"]),
                            MonthName = r["MonthName"] as string ?? "",
                            Count = r["SaleCount"] != DBNull.Value ? Convert.ToInt32(r["SaleCount"]) : 0,
                            TotalAmount = r["TotalAmount"] != DBNull.Value ? Convert.ToDecimal(r["TotalAmount"]) : 0,
                            TotalGST = r["TotalGST"] != DBNull.Value ? Convert.ToDecimal(r["TotalGST"]) : 0,
                        });
                // ── RS 5: Monthly Purchases ───────────────────
                if (r.NextResult())
                    while (r.Read())
                        stats.MonthlyPurchases.Add(new MonthlyData
                        {
                            Yr = Convert.ToInt32(r["Yr"]),
                            Mo = Convert.ToInt32(r["Mo"]),
                            MonthName = r["MonthName"] as string ?? "",
                            Count = r["BuyCount"] != DBNull.Value ? Convert.ToInt32(r["BuyCount"]) : 0,
                            TotalAmount = r["TotalAmount"] != DBNull.Value ? Convert.ToDecimal(r["TotalAmount"]) : 0,
                            TotalGrams = r["TotalGrams"] != DBNull.Value ? Convert.ToDecimal(r["TotalGrams"]) : 0,
                        });
                // ── RS 6: Recent Purchases ────────────────────
                if (r.NextResult())
                    while (r.Read()) stats.RecentBuys.Add(MapBuy(r));
                // ── RS 7: Recent Sales ────────────────────────
                if (r.NextResult())
                    while (r.Read()) stats.RecentSales.Add(MapSale(r));
            }
            catch (Exception ex) { Log(ex); }

            stats.Inventory = GetInventoryStats(branchId);
            stats.MonthlyMetal = GetMonthlyMetalStats(branchId);
            return stats;
        }

        // ═══════════════════════════════════════════════════
        // INVENTORY STATS
        // ═══════════════════════════════════════════════════
        public virtual InventoryStats GetInventoryStats(int? branchId = null)
        {
            var inv = new InventoryStats();
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Inventory_GetStats", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
                cmd.Parameters.Add(new SqlParameter("@BranchId", SqlDbType.Int)
                { Value = branchId.HasValue ? (object)branchId.Value : DBNull.Value });
                conn.Open();
                using var r = cmd.ExecuteReader();

                // ── RS 1: Buy side (Gold + Silver) ───────────────
                if (r.Read())
                {
                    inv.GoldPurchasedGrams = r["GoldPurchasedGrams"] != DBNull.Value ? Convert.ToDecimal(r["GoldPurchasedGrams"]) : 0;
                    inv.GoldBuyValue = r["GoldBuyValue"] != DBNull.Value ? Convert.ToDecimal(r["GoldBuyValue"]) : 0;
                    inv.TotalGoldBuyRecords = r["TotalGoldBuyRecords"] != DBNull.Value ? Convert.ToInt32(r["TotalGoldBuyRecords"]) : 0;
                    inv.SilverPurchasedGrams = r["SilverPurchasedGrams"] != DBNull.Value ? Convert.ToDecimal(r["SilverPurchasedGrams"]) : 0;
                    inv.SilverBuyValue = r["SilverBuyValue"] != DBNull.Value ? Convert.ToDecimal(r["SilverBuyValue"]) : 0;
                    inv.TotalSilverBuyRecords = r["TotalSilverBuyRecords"] != DBNull.Value ? Convert.ToInt32(r["TotalSilverBuyRecords"]) : 0;
                }
                // ── RS 2: Sale side (Gold + Silver) ──────────────
                if (r.NextResult() && r.Read())
                {
                    inv.GoldSoldGrams = r["GoldSoldGrams"] != DBNull.Value ? Convert.ToDecimal(r["GoldSoldGrams"]) : 0;
                    inv.GoldSaleValue = r["GoldSaleValue"] != DBNull.Value ? Convert.ToDecimal(r["GoldSaleValue"]) : 0;
                    inv.TotalGoldSaleRecords = r["TotalGoldSaleRecords"] != DBNull.Value ? Convert.ToInt32(r["TotalGoldSaleRecords"]) : 0;
                    inv.SilverSoldGrams = r["SilverSoldGrams"] != DBNull.Value ? Convert.ToDecimal(r["SilverSoldGrams"]) : 0;
                    inv.SilverSaleValue = r["SilverSaleValue"] != DBNull.Value ? Convert.ToDecimal(r["SilverSaleValue"]) : 0;
                    inv.TotalSilverSaleRecords = r["TotalSilverSaleRecords"] != DBNull.Value ? Convert.ToInt32(r["TotalSilverSaleRecords"]) : 0;
                }
            }
            catch (Exception ex) { Log(ex); }
            return inv;
        }

        // ═══════════════════════════════════════════════════
        // MONTHLY METAL STATS
        // ═══════════════════════════════════════════════════
        public virtual MonthlyMetalStats GetMonthlyMetalStats(int? branchId = null, int? year = null, int? month = null)
        {
            var mm = new MonthlyMetalStats();
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_Inventory_GetMonthlyMetalStats", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
                cmd.Parameters.Add(new SqlParameter("@BranchId", SqlDbType.Int) { Value = branchId.HasValue ? (object)branchId.Value : DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Year", SqlDbType.Int) { Value = year.HasValue ? (object)year.Value : DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Month", SqlDbType.Int) { Value = month.HasValue ? (object)month.Value : DBNull.Value });
                conn.Open();
                using var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    mm.GoldPurchasedGrams = r["GoldPurchasedGrams"] != DBNull.Value ? Convert.ToDecimal(r["GoldPurchasedGrams"]) : 0;
                    mm.GoldBuyAmount = r["GoldBuyAmount"] != DBNull.Value ? Convert.ToDecimal(r["GoldBuyAmount"]) : 0;
                    mm.SilverPurchasedGrams = r["SilverPurchasedGrams"] != DBNull.Value ? Convert.ToDecimal(r["SilverPurchasedGrams"]) : 0;
                    mm.SilverBuyAmount = r["SilverBuyAmount"] != DBNull.Value ? Convert.ToDecimal(r["SilverBuyAmount"]) : 0;
                }
                if (r.NextResult() && r.Read())
                {
                    mm.GoldSoldGrams = r["GoldSoldGrams"] != DBNull.Value ? Convert.ToDecimal(r["GoldSoldGrams"]) : 0;
                    mm.GoldSaleAmount = r["GoldSaleAmount"] != DBNull.Value ? Convert.ToDecimal(r["GoldSaleAmount"]) : 0;
                    mm.SilverSoldGrams = r["SilverSoldGrams"] != DBNull.Value ? Convert.ToDecimal(r["SilverSoldGrams"]) : 0;
                    mm.SilverSaleAmount = r["SilverSaleAmount"] != DBNull.Value ? Convert.ToDecimal(r["SilverSaleAmount"]) : 0;
                }
            }
            catch (Exception ex) { Log(ex); }
            return mm;
        }

        // ═══════════════════════════════════════════════════
        // USER MANAGEMENT
        // ═══════════════════════════════════════════════════
        public virtual List<GoldUser> GetAllUsers()
        {
            var list = new List<GoldUser>();
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_User_GetAll", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
                conn.Open();
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    list.Add(new GoldUser
                    {
                        UserId = r["UserId"] != DBNull.Value ? Convert.ToInt32(r["UserId"]) : 0,
                        Username = r["Username"] as string ?? "",
                        FullName = r["FullName"] as string ?? "",
                        Role = r["Role"] as string ?? "Staff",
                        Mobile = r["Mobile"] as string,
                        Email = r["Email"] as string,
                        IsActive = r["IsActive"] != DBNull.Value && Convert.ToBoolean(r["IsActive"]),
                        BranchName = r["BranchName"] as string ?? "",
                        CreatedAt = r["CreatedAt"] != DBNull.Value ? Convert.ToDateTime(r["CreatedAt"]) : null,
                        LastLogin = r["LastLogin"] != DBNull.Value ? Convert.ToDateTime(r["LastLogin"]) : null,
                    });
            }
            catch (Exception ex) { Log(ex); }
            return list;
        }

        public virtual GoldUser? GetUserById(int userId)
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_User_GetById", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
                cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.Int) { Value = userId });
                conn.Open();
                using var r = cmd.ExecuteReader();
                if (r.Read())
                    return new GoldUser
                    {
                        UserId = Convert.ToInt32(r["UserId"]),
                        Username = r["Username"] as string ?? "",
                        FullName = r["FullName"] as string ?? "",
                        Role = r["Role"] as string ?? "Staff",
                        Mobile = r["Mobile"] as string,
                        Email = r["Email"] as string,
                        IsActive = r["IsActive"] != DBNull.Value && Convert.ToBoolean(r["IsActive"]),
                        BranchId = r["BranchId"] != DBNull.Value ? Convert.ToInt32(r["BranchId"]) : null,
                        BranchName = r["BranchName"] as string ?? "",
                        CreatedAt = r["CreatedAt"] != DBNull.Value ? Convert.ToDateTime(r["CreatedAt"]) : null,
                    };
            }
            catch (Exception ex) { Log(ex); }
            return null;
        }

        public virtual (int userId, string message) CreateUser(CreateUserViewModel m)
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_User_Create", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
                cmd.Parameters.Add(new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = m.Username });
                cmd.Parameters.Add(new SqlParameter("@Password", SqlDbType.NVarChar, 255) { Value = m.Password });
                cmd.Parameters.Add(new SqlParameter("@FullName", SqlDbType.NVarChar, 100) { Value = m.FullName });
                cmd.Parameters.Add(new SqlParameter("@Role", SqlDbType.NVarChar, 20) { Value = m.Role ?? "Staff" });
                cmd.Parameters.Add(new SqlParameter("@Mobile", SqlDbType.NVarChar, 15) { Value = NullIfEmpty(m.Mobile) });
                cmd.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = NullIfEmpty(m.Email) });
                cmd.Parameters.Add(new SqlParameter("@BranchId", SqlDbType.Int) { Value = m.BranchId.HasValue ? (object)m.BranchId.Value : DBNull.Value });
                conn.Open();
                using var r = cmd.ExecuteReader();
                if (r.Read())
                    return (Convert.ToInt32(r["UserId"]), r["Message"] as string ?? "");
            }
            catch (Exception ex) { Log(ex); }
            return (0, "Error creating user.");
        }

        public virtual bool UpdateUser(GoldUser u)
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_User_Update", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
                cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.Int) { Value = u.UserId });
                cmd.Parameters.Add(new SqlParameter("@FullName", SqlDbType.NVarChar, 100) { Value = u.FullName });
                cmd.Parameters.Add(new SqlParameter("@Role", SqlDbType.NVarChar, 20) { Value = u.Role });
                cmd.Parameters.Add(new SqlParameter("@Mobile", SqlDbType.NVarChar, 15) { Value = NullIfEmpty(u.Mobile) });
                cmd.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 100) { Value = NullIfEmpty(u.Email) });
                cmd.Parameters.Add(new SqlParameter("@IsActive", SqlDbType.Bit) { Value = u.IsActive });
                cmd.Parameters.Add(new SqlParameter("@BranchId", SqlDbType.Int) { Value = u.BranchId.HasValue ? (object)u.BranchId.Value : DBNull.Value });
                conn.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex) { Log(ex); return false; }
        }

        public virtual (bool success, string message) ChangePassword(int userId, string? oldPassword, string newPassword)
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_User_ChangePassword", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
                cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.Int) { Value = userId });
                cmd.Parameters.Add(new SqlParameter("@OldPassword", SqlDbType.NVarChar, 255) { Value = string.IsNullOrEmpty(oldPassword) ? DBNull.Value : (object)oldPassword });
                cmd.Parameters.Add(new SqlParameter("@NewPassword", SqlDbType.NVarChar, 255) { Value = newPassword });
                conn.Open();
                using var r = cmd.ExecuteReader();
                if (r.Read())
                    return (Convert.ToBoolean(r["Success"]), r["Message"] as string ?? "");
            }
            catch (Exception ex) { Log(ex); }
            return (false, "Error changing password.");
        }

        public virtual void ToggleUserActive(int userId)
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_User_ToggleActive", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
                cmd.Parameters.Add(new SqlParameter("@UserId", SqlDbType.Int) { Value = userId });
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { Log(ex); }
        }

        // ═══════════════════════════════════════════════════
        // MESSAGE LOG
        // ═══════════════════════════════════════════════════
        public virtual List<MessageLog> GetAllLogs()
        {
            var list = new List<MessageLog>();
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_MessageLog_GetAll", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };
                conn.Open();
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    list.Add(new MessageLog
                    {
                        Id = Convert.ToInt32(r["Id"]),
                        RefType = r["RefType"] as string ?? "",
                        RefNo = r["RefNo"] as string ?? "",
                        MessageType = r["MessageType"] as string ?? "",
                        Recipient = r["Recipient"] as string ?? "",
                        MessageBody = r["MessageBody"] as string ?? "",
                        Status = r["Status"] as string ?? "",
                        ErrorMessage = r["ErrorMessage"] as string,
                        SentAt = r["SentAt"] != DBNull.Value ? Convert.ToDateTime(r["SentAt"]) : null,
                        CreatedAt = Convert.ToDateTime(r["CreatedAt"]),
                        CreatedByName = r["CreatedByName"] as string
                    });
            }
            catch (Exception ex) { Log(ex); }
            return list;
        }

        // ═══════════════════════════════════════════════════
        // MAPPERS
        // ═══════════════════════════════════════════════════
        private static BuyRecord MapBuy(SqlDataReader r)
        {
            var m = new BuyRecord();
            Safe(r, "Id", v => m.Id = Convert.ToInt32(v));
            Safe(r, "RecordId", v => m.RecordId = v as string ?? "");
            Safe(r, "Date", v => m.Date = Convert.ToDateTime(v));
            Safe(r, "FullName", v => m.FullName = v as string ?? "");
            Safe(r, "Mobile", v => m.Mobile = v as string ?? "");
            Safe(r, "Address", v => m.Address = v as string ?? "");
            Safe(r, "Item", v => m.Item = v as string ?? "Gold");
            Safe(r, "Carat", v => m.Carat = v as string ?? "22K");
            Safe(r, "WeightUnit", v => m.WeightUnit = v as string ?? "Grams");
            Safe(r, "Quantity", v => m.Quantity = Convert.ToDecimal(v));
            Safe(r, "QuantityInGrams", v => m.QuantityInGrams = Convert.ToDecimal(v));
            Safe(r, "Rate", v => m.Rate = Convert.ToDecimal(v));
            Safe(r, "Total", v => m.Total = Convert.ToDecimal(v));
            Safe(r, "City", v => m.City = v as string);
            Safe(r, "State", v => m.State = v as string);
            Safe(r, "PAN", v => m.PAN = v as string);
            Safe(r, "AadhaarNo", v => m.AadhaarNo = v as string);
            Safe(r, "AlternateMobile", v => m.AlternateMobile = v as string);
            Safe(r, "ItemDescription", v => m.ItemDescription = v as string);
            Safe(r, "HSNCode", v => m.HSNCode = v as string);
            Safe(r, "Remarks", v => m.Remarks = v as string);
            Safe(r, "BranchName", v => m.BranchName = v as string);
            Safe(r, "CreatedByName", v => m.CreatedByName = v as string);
            // File paths
            Safe(r, "PhotoPath", v => m.PhotoPath = v as string);
            Safe(r, "AadhaarPath", v => m.AadhaarPath = v as string);
            Safe(r, "JewelryPath", v => m.JewelryPath = v as string);
            Safe(r, "SigPhotoPath", v => m.SigPhotoPath = v as string);
            Safe(r, "SignaturePath", v => m.SignaturePath = v as string);
            Safe(r, "OthersPath", v => m.OthersPath = v as string);
            // Payment & articles
            Safe(r, "PaymentMode", v => m.PaymentMode = v as string);
            Safe(r, "BankAccount", v => m.BankAccount = v as string);
            Safe(r, "IFSCCode", v => m.IFSCCode = v as string);
            Safe(r, "UPIRef", v => m.UPIRef = v as string);
            Safe(r, "ArticlesJson", v => m.ArticlesJson = v as string);
            Safe(r, "CreatedAt", v => m.CreatedAt = Convert.ToDateTime(v));
            // Derive BillingBranch from RecordId prefix
            m.BillingBranch = (m.RecordId?.StartsWith("GB-") == true) ? "B" : "A";
            return m;
        }

        private static SaleRecord MapSale(SqlDataReader r)
        {
            var m = new SaleRecord();
            Safe(r, "Id", v => m.Id = Convert.ToInt32(v));
            Safe(r, "SaleId", v => m.SaleId = v as string ?? "");
            Safe(r, "Date", v => m.Date = Convert.ToDateTime(v));
            Safe(r, "CustomerName", v => m.CustomerName = v as string ?? "");
            Safe(r, "Mobile", v => m.Mobile = v as string ?? "");
            Safe(r, "Address", v => m.Address = v as string ?? "");
            Safe(r, "ItemDescription", v => m.ItemDescription = v as string ?? "");
            Safe(r, "WeightUnit", v => m.WeightUnit = v as string ?? "Grams");
            Safe(r, "Quantity", v => m.Quantity = Convert.ToDecimal(v));
            Safe(r, "QuantityInGrams", v => m.QuantityInGrams = Convert.ToDecimal(v));
            Safe(r, "Rate", v => m.Rate = Convert.ToDecimal(v));
            Safe(r, "MakingChargeType", v => m.MakingChargeType = v as string ?? "None");
            Safe(r, "MakingCharge", v => m.MakingCharge = Convert.ToDecimal(v));
            Safe(r, "MakingAmount", v => m.MakingAmount = Convert.ToDecimal(v));
            // GST / SGST / CGST
            Safe(r, "GSTPercent", v => m.GSTPercent = Convert.ToDecimal(v));
            Safe(r, "SGSTPercent", v => m.SGSTPercent = Convert.ToDecimal(v));
            Safe(r, "CGSTPercent", v => m.CGSTPercent = Convert.ToDecimal(v));
            Safe(r, "SubTotal", v => m.SubTotal = Convert.ToDecimal(v));
            Safe(r, "GSTAmount", v => m.GSTAmount = Convert.ToDecimal(v));
            Safe(r, "SGSTAmount", v => m.SGSTAmount = Convert.ToDecimal(v));
            Safe(r, "CGSTAmount", v => m.CGSTAmount = Convert.ToDecimal(v));
            Safe(r, "GrandTotal", v => m.GrandTotal = Convert.ToDecimal(v));
            // IGST
            Safe(r, "TaxMode", v => m.TaxMode = v as string ?? "GST_SGST");
            Safe(r, "IGSTPercent", v => m.IGSTPercent = Convert.ToDecimal(v));
            Safe(r, "IGSTAmount", v => m.IGSTAmount = Convert.ToDecimal(v));
            // Optional fields
            Safe(r, "ArticlesJson", v => m.ArticlesJson = v as string);
            Safe(r, "City", v => m.City = v as string);
            Safe(r, "State", v => m.State = v as string);
            Safe(r, "StateCode", v => m.StateCode = v as string);
            Safe(r, "PinCode", v => m.PinCode = v as string);
            Safe(r, "Email", v => m.Email = v as string);
            Safe(r, "PAN", v => m.PAN = v as string);
            Safe(r, "GSTIN", v => m.GSTIN = v as string);
            Safe(r, "AlternateMobile", v => m.AlternateMobile = v as string);
            Safe(r, "HSNCode", v => m.HSNCode = v as string);
            Safe(r, "PaymentMode", v => m.PaymentMode = v as string);
            Safe(r, "Remarks", v => m.Remarks = v as string);
            Safe(r, "BranchName", v => m.BranchName = v as string);
            Safe(r, "CreatedByName", v => m.CreatedByName = v as string);
            Safe(r, "CreatedAt", v => m.CreatedAt = Convert.ToDateTime(v));
            // Derive BillingBranch from SaleId prefix
            m.BillingBranch = (m.SaleId?.StartsWith("GB-") == true) ? "B" : "A";
            return m;
        }

        private static InvoiceRecord MapInvoice(SqlDataReader r)
        {
            var m = new InvoiceRecord();
            Safe(r, "Id", v => m.Id = Convert.ToInt32(v));
            Safe(r, "InvoiceId", v => m.InvoiceId = v as string ?? "");
            Safe(r, "SaleId", v => m.SaleId = v as string ?? "");
            Safe(r, "InvoiceDate", v => m.InvoiceDate = Convert.ToDateTime(v));
            Safe(r, "CustomerName", v => m.CustomerName = v as string ?? "");
            Safe(r, "CustomerMobile", v => m.CustomerMobile = v as string ?? "");
            Safe(r, "CustomerAddress", v => m.CustomerAddress = v as string);
            Safe(r, "GSTIN", v => m.GSTIN = v as string);
            Safe(r, "ItemDescription", v => m.ItemDescription = v as string ?? "");
            Safe(r, "WeightUnit", v => m.WeightUnit = v as string ?? "Grams");
            Safe(r, "Quantity", v => m.Quantity = Convert.ToDecimal(v));
            Safe(r, "Rate", v => m.Rate = Convert.ToDecimal(v));
            Safe(r, "MakingAmount", v => m.MakingAmount = Convert.ToDecimal(v));
            // GST / SGST / CGST
            Safe(r, "GSTPercent", v => m.GSTPercent = Convert.ToDecimal(v));
            Safe(r, "SGSTPercent", v => m.SGSTPercent = Convert.ToDecimal(v));
            Safe(r, "CGSTPercent", v => m.CGSTPercent = Convert.ToDecimal(v));
            Safe(r, "SubTotal", v => m.SubTotal = Convert.ToDecimal(v));
            Safe(r, "GSTAmount", v => m.GSTAmount = Convert.ToDecimal(v));
            Safe(r, "SGSTAmount", v => m.SGSTAmount = Convert.ToDecimal(v));
            Safe(r, "CGSTAmount", v => m.CGSTAmount = Convert.ToDecimal(v));
            Safe(r, "GrandTotal", v => m.GrandTotal = Convert.ToDecimal(v));
            // IGST
            Safe(r, "TaxMode", v => m.TaxMode = v as string ?? "GST_SGST");
            Safe(r, "IGSTPercent", v => m.IGSTPercent = Convert.ToDecimal(v));
            Safe(r, "IGSTAmount", v => m.IGSTAmount = Convert.ToDecimal(v));
            // Optional fields
            Safe(r, "Remarks", v => m.Remarks = v as string);
            Safe(r, "BranchName", v => m.BranchName = v as string);
            Safe(r, "CreatedByName", v => m.CreatedByName = v as string);
            Safe(r, "CreatedAt", v => m.CreatedAt = Convert.ToDateTime(v));
            Safe(r, "PAN", v => m.PAN = v as string);
            Safe(r, "City", v => m.City = v as string);
            Safe(r, "State", v => m.State = v as string);
            Safe(r, "StateCode", v => m.StateCode = v as string);
            Safe(r, "PinCode", v => m.PinCode = v as string);
            Safe(r, "Email", v => m.Email = v as string);
            Safe(r, "PaymentMode", v => m.PaymentMode = v as string);
            Safe(r, "HSNCode", v => m.HSNCode = v as string);
            Safe(r, "ArticlesJson", v => m.ArticlesJson = v as string);
            return m;
        }

        // ═══════════════════════════════════════════════════
        // HELPERS
        // ═══════════════════════════════════════════════════
        private static void Safe(SqlDataReader r, string col, Action<object> set)
        {
            try { int i = r.GetOrdinal(col); if (!r.IsDBNull(i)) set(r.GetValue(i)); }
            catch { }
        }

        private static object NullIfEmpty(string? s) =>
            string.IsNullOrWhiteSpace(s) ? DBNull.Value : (object)s;

        private static void Log(Exception ex) =>
            System.Diagnostics.Debug.WriteLine($"[GoldRepository] {ex.Message}");
    }
}