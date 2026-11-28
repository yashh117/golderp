using System.Globalization;
using System.Reflection;
using System.Text.Json;
using GoldAppV2.Models;

namespace GoldAppV2.Infrastructure
{
    /// <summary>
    /// In-memory stand-in for <see cref="GoldRepository"/> used when "DemoMode" is on.
    /// Mirrors the stored-procedure behaviour closely enough for every screen to work,
    /// starts from a fixed set of fictional records and resets whenever the app restarts.
    /// </summary>
    public class DemoGoldRepository : GoldRepository
    {
        private const decimal GoldRate = 9600m;   // demo 24K rate per gram
        private const decimal SilverRate = 110m;  // demo fine-silver rate per gram

        private readonly object _lock = new();
        private readonly List<BuyRecord> _buys = new();
        private readonly List<SaleRecord> _sales = new();
        private readonly List<InvoiceRecord> _invoices = new();
        private readonly Dictionary<int, int> _invoiceSale = new();   // invoice Id → sale Id
        private readonly HashSet<int> _deletedInvoices = new();
        private readonly List<GoldUser> _users = new();
        private readonly Dictionary<int, string> _branches = new()
        {
            [1] = "Branch A - Main",
            [2] = "Branch B - Sohna Road",
        };
        private int _buySeq, _saleSeq, _invoiceSeq, _userSeq;

        public DemoGoldRepository() : base("")
        {
            Seed();
        }

        // ═══════════════════════════════════════════════════
        // BUY
        // ═══════════════════════════════════════════════════
        public override string GetNextBuyId() => NextId(_buys.Select(b => b.RecordId), "G-BUY-");

        public override string GetNextBuyIdForBranch(string branch) =>
            branch == "B" ? NextId(_buys.Select(b => b.RecordId), "GB-BUY-") : GetNextBuyId();

        public override List<BuyRecord> GetAllBuyRecords(string? search = null, string? item = null, int? branchId = null, int? createdBy = null)
        {
            lock (_lock)
                return _buys
                    .Where(b => MatchesBuySearch(b, search) && MatchesItem(b, item))
                    .Where(b => branchId == null || BranchOf(b.RecordId) == branchId)
                    .Where(b => createdBy == null || CreatorId(b) == createdBy)
                    .OrderByDescending(b => b.CreatedAt)
                    .Select(Clone).ToList();
        }

        public override BuyRecord? GetBuyById(int id)
        {
            lock (_lock) return _buys.Where(b => b.Id == id).Select(Clone).FirstOrDefault();
        }

        public override int InsertBuy(BuyRecord m, BuyImagePaths? paths = null, int? branchId = null, int? createdBy = null)
        {
            lock (_lock)
            {
                var b = Clone(m);
                b.Id = ++_buySeq;
                b.PhotoPath = paths?.PhotoPath;
                b.AadhaarPath = paths?.AadhaarPath;
                b.JewelryPath = paths?.JewelryPath;
                b.SigPhotoPath = paths?.SigPhotoPath;
                b.SignaturePath = paths?.SignaturePath;
                b.OthersPath = paths?.OthersPath;
                b.CreatedAt = DateTime.Now;
                b.CreatedByName = UserName(createdBy);
                FinishBuy(b);
                _buys.Add(b);
                return b.Id;
            }
        }

        public override bool UpdateBuy(BuyRecord m, int? updatedBy = null)
        {
            lock (_lock)
            {
                int i = _buys.FindIndex(b => b.Id == m.Id);
                if (i < 0) return false;
                var old = _buys[i];
                var b = Clone(m);
                b.RecordId = old.RecordId;
                b.CreatedAt = old.CreatedAt;
                b.CreatedByName = old.CreatedByName;
                FinishBuy(b);
                _buys[i] = b;
                return true;
            }
        }

        public override void DeleteBuy(int id, int? deletedBy = null)
        {
            lock (_lock) _buys.RemoveAll(b => b.Id == id);
        }

        public override List<BuyRecord> GetBuyReport(DateTime? from, DateTime? to, string? item = null, string? search = null, int? branchId = null)
        {
            lock (_lock)
                return _buys
                    .Where(b => (from == null || b.Date >= from.Value.Date) && (to == null || b.Date <= to.Value.Date))
                    .Where(b => MatchesBuySearch(b, search) && MatchesItem(b, item))
                    .Where(b => branchId == null || BranchOf(b.RecordId) == branchId)
                    .OrderByDescending(b => b.Date)
                    .Select(Clone).ToList();
        }

        // ═══════════════════════════════════════════════════
        // SALE
        // ═══════════════════════════════════════════════════
        public override string GetNextSaleId() => NextId(_sales.Select(s => s.SaleId), "G-SAL-");

        public override string GetNextSaleIdForBranch(string branch) =>
            branch == "B" ? NextId(_sales.Select(s => s.SaleId), "GB-SAL-") : GetNextSaleId();

        public override List<SaleRecord> GetAllSales(string? search = null, int? branchId = null, int? createdBy = null)
        {
            lock (_lock)
                return _sales
                    .Where(s => MatchesSaleSearch(s, search))
                    .Where(s => branchId == null || BranchOf(s.SaleId) == branchId)
                    .Where(s => createdBy == null || CreatorId(s) == createdBy)
                    .OrderByDescending(s => s.CreatedAt)
                    .Select(Clone).ToList();
        }

        public override SaleRecord? GetSaleById(int id)
        {
            lock (_lock) return _sales.Where(s => s.Id == id).Select(Clone).FirstOrDefault();
        }

        public override int InsertSale(SaleRecord m, int? branchId = null, int? createdBy = null)
        {
            lock (_lock)
            {
                var s = Clone(m);
                s.Id = ++_saleSeq;
                s.CreatedAt = DateTime.Now;
                s.CreatedByName = UserName(createdBy);
                FinishSale(s);
                _sales.Add(s);
                return s.Id;
            }
        }

        public override bool UpdateSale(SaleRecord m, int? updatedBy = null)
        {
            lock (_lock)
            {
                int i = _sales.FindIndex(s => s.Id == m.Id);
                if (i < 0) return false;
                var old = _sales[i];
                var s = Clone(m);
                s.SaleId = old.SaleId;
                s.CreatedAt = old.CreatedAt;
                s.CreatedByName = old.CreatedByName;
                FinishSale(s);
                _sales[i] = s;
                return true;
            }
        }

        public override void DeleteSale(int id, int? deletedBy = null)
        {
            lock (_lock) _sales.RemoveAll(s => s.Id == id);
        }

        public override List<SaleRecord> GetSaleReport(DateTime? from, DateTime? to, string? search = null, int? branchId = null)
        {
            lock (_lock)
                return _sales
                    .Where(s => (from == null || s.Date >= from.Value.Date) && (to == null || s.Date <= to.Value.Date))
                    .Where(s => string.IsNullOrWhiteSpace(search) || Has(s.CustomerName, search))
                    .Where(s => branchId == null || BranchOf(s.SaleId) == branchId)
                    .OrderByDescending(s => s.Date)
                    .Select(Clone).ToList();
        }

        // ═══════════════════════════════════════════════════
        // INVOICE
        // ═══════════════════════════════════════════════════
        public override string GetNextInvoiceId() => NextId(_invoices.Select(i => i.InvoiceId), "G-INV-");

        // Deleted invoice numbers stay taken, as with the UNIQUE constraint in SQL.
        public override string GetNextInvoiceIdForBranch(string branch) =>
            branch == "B" ? NextId(_invoices.Select(i => i.InvoiceId), "GB-INV-") : GetNextInvoiceId();

        public override (int newId, string message) CreateInvoice(int saleId, int? branchId = null, int? createdBy = null)
        {
            lock (_lock)
            {
                var sale = _sales.FirstOrDefault(s => s.Id == saleId);
                if (sale == null) return (-2, "Sale record not found.");

                // Same as sp_G_Invoice_Create: an existing invoice is refreshed and restored.
                var existing = _invoiceSale.FirstOrDefault(kv => kv.Value == saleId);
                if (existing.Key > 0)
                {
                    int idx = _invoices.FindIndex(i => i.Id == existing.Key);
                    _invoices[idx] = BuildInvoice(sale, existing.Key, _invoices[idx].InvoiceId, _invoices[idx].InvoiceDate, createdBy);
                    _deletedInvoices.Remove(existing.Key);
                    return (existing.Key, "Invoice updated successfully.");
                }

                string invoiceId = sale.SaleId.StartsWith("GB-")
                    ? NextId(_invoices.Select(i => i.InvoiceId), "GB-INV-")
                    : NextId(_invoices.Select(i => i.InvoiceId), "G-INV-");
                int id = ++_invoiceSeq;
                _invoices.Add(BuildInvoice(sale, id, invoiceId, DateTime.Today, createdBy));
                _invoiceSale[id] = saleId;
                return (id, "Invoice created successfully.");
            }
        }

        public override List<InvoiceRecord> GetAllInvoices(int? branchId = null, string? search = null)
        {
            lock (_lock)
                return _invoices
                    .Where(i => !_deletedInvoices.Contains(i.Id))
                    .Where(i => branchId == null || BranchOf(i.InvoiceId) == branchId)
                    .Where(i => string.IsNullOrWhiteSpace(search)
                                || Has(i.CustomerName, search) || Has(i.InvoiceId, search) || Has(i.CustomerMobile, search))
                    .OrderByDescending(i => i.CreatedAt)
                    .Select(Clone).ToList();
        }

        public override InvoiceRecord? GetInvoiceById(int id)
        {
            lock (_lock)
                return _invoices.Where(i => i.Id == id && !_deletedInvoices.Contains(i.Id)).Select(Clone).FirstOrDefault();
        }

        public override bool DeleteInvoice(int id, int? deletedBy = null)
        {
            lock (_lock)
                return _invoices.Any(i => i.Id == id) && _deletedInvoices.Add(id);
        }

        public override (bool exists, int invoiceId) CheckInvoiceExists(int saleId)
        {
            lock (_lock)
            {
                var hit = _invoiceSale.FirstOrDefault(kv => kv.Value == saleId && !_deletedInvoices.Contains(kv.Key));
                return hit.Key > 0 ? (true, hit.Key) : (false, 0);
            }
        }

        // ═══════════════════════════════════════════════════
        // DASHBOARD
        // ═══════════════════════════════════════════════════
        public override DashboardStats GetDashboardStats(int? branchId = null)
        {
            var stats = new DashboardStats();
            lock (_lock)
            {
                var buys = _buys.Where(b => branchId == null || BranchOf(b.RecordId) == branchId).ToList();
                var sales = _sales.Where(s => branchId == null || BranchOf(s.SaleId) == branchId).ToList();
                var monthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

                stats.TotalBuy = buys.Count;
                stats.BuyAmount = buys.Sum(b => b.Total);
                stats.TotalWeightGrams = buys.Sum(b => b.QuantityInGrams);
                stats.TotalSale = sales.Count;
                stats.SaleAmount = sales.Sum(s => s.GrandTotal);

                stats.ThisMonthBuyCount = buys.Count(b => b.Date >= monthStart);
                stats.ThisMonthBuyAmount = buys.Where(b => b.Date >= monthStart).Sum(b => b.Total);
                stats.ThisMonthSaleCount = sales.Count(s => s.Date >= monthStart);
                stats.ThisMonthSaleAmount = sales.Where(s => s.Date >= monthStart).Sum(s => s.GrandTotal);

                stats.MonthlySales = sales
                    .GroupBy(s => new { s.Date.Year, s.Date.Month })
                    .OrderByDescending(g => g.Key.Year).ThenByDescending(g => g.Key.Month).Take(6)
                    .Select(g => new MonthlyData
                    {
                        Yr = g.Key.Year, Mo = g.Key.Month, MonthName = MonthName(g.Key.Year, g.Key.Month),
                        Count = g.Count(), TotalAmount = g.Sum(s => s.GrandTotal), TotalGST = g.Sum(s => s.GSTAmount),
                    }).ToList();

                stats.MonthlyPurchases = buys
                    .GroupBy(b => new { b.Date.Year, b.Date.Month })
                    .OrderByDescending(g => g.Key.Year).ThenByDescending(g => g.Key.Month).Take(6)
                    .Select(g => new MonthlyData
                    {
                        Yr = g.Key.Year, Mo = g.Key.Month, MonthName = MonthName(g.Key.Year, g.Key.Month),
                        Count = g.Count(), TotalAmount = g.Sum(b => b.Total), TotalGrams = g.Sum(b => b.QuantityInGrams),
                    }).ToList();

                stats.RecentBuys = buys.OrderByDescending(b => b.Id).Take(5).Select(Clone).ToList();
                stats.RecentSales = sales.OrderByDescending(s => s.Id).Take(5).Select(Clone).ToList();
            }
            stats.Inventory = GetInventoryStats(branchId);
            stats.MonthlyMetal = GetMonthlyMetalStats(branchId);
            return stats;
        }

        public override InventoryStats GetInventoryStats(int? branchId = null)
        {
            var inv = new InventoryStats();
            lock (_lock)
            {
                var buyArts = _buys.Where(b => branchId == null || BranchOf(b.RecordId) == branchId)
                                   .SelectMany(b => BuyMetalRows(b).Select(r => (r.Metal, r.Grams, r.Value, b.Id))).ToList();
                var saleArts = _sales.Where(s => branchId == null || BranchOf(s.SaleId) == branchId)
                                     .SelectMany(s => SaleMetalRows(s).Select(r => (r.Metal, r.Grams, r.Value, s.Id))).ToList();

                inv.GoldPurchasedGrams = buyArts.Where(a => a.Metal == "Gold").Sum(a => a.Grams);
                inv.GoldBuyValue = buyArts.Where(a => a.Metal == "Gold").Sum(a => a.Value);
                inv.TotalGoldBuyRecords = buyArts.Where(a => a.Metal == "Gold").Select(a => a.Id).Distinct().Count();
                inv.SilverPurchasedGrams = buyArts.Where(a => a.Metal == "Silver").Sum(a => a.Grams);
                inv.SilverBuyValue = buyArts.Where(a => a.Metal == "Silver").Sum(a => a.Value);
                inv.TotalSilverBuyRecords = buyArts.Where(a => a.Metal == "Silver").Select(a => a.Id).Distinct().Count();

                inv.GoldSoldGrams = saleArts.Where(a => a.Metal == "Gold").Sum(a => a.Grams);
                inv.GoldSaleValue = saleArts.Where(a => a.Metal == "Gold").Sum(a => a.Value);
                inv.TotalGoldSaleRecords = saleArts.Where(a => a.Metal == "Gold").Select(a => a.Id).Distinct().Count();
                inv.SilverSoldGrams = saleArts.Where(a => a.Metal == "Silver").Sum(a => a.Grams);
                inv.SilverSaleValue = saleArts.Where(a => a.Metal == "Silver").Sum(a => a.Value);
                inv.TotalSilverSaleRecords = saleArts.Where(a => a.Metal == "Silver").Select(a => a.Id).Distinct().Count();
            }
            return inv;
        }

        public override MonthlyMetalStats GetMonthlyMetalStats(int? branchId = null, int? year = null, int? month = null)
        {
            var mm = new MonthlyMetalStats();
            var start = new DateTime(year ?? DateTime.Today.Year, month ?? DateTime.Today.Month, 1);
            var end = start.AddMonths(1).AddDays(-1);
            lock (_lock)
            {
                var buyArts = _buys.Where(b => b.Date >= start && b.Date <= end && (branchId == null || BranchOf(b.RecordId) == branchId))
                                   .SelectMany(BuyMetalRows).ToList();
                var saleArts = _sales.Where(s => s.Date >= start && s.Date <= end && (branchId == null || BranchOf(s.SaleId) == branchId))
                                     .SelectMany(SaleMetalRows).ToList();

                mm.GoldPurchasedGrams = buyArts.Where(a => a.Metal == "Gold").Sum(a => a.Grams);
                mm.GoldBuyAmount = buyArts.Where(a => a.Metal == "Gold").Sum(a => a.Value);
                mm.SilverPurchasedGrams = buyArts.Where(a => a.Metal == "Silver").Sum(a => a.Grams);
                mm.SilverBuyAmount = buyArts.Where(a => a.Metal == "Silver").Sum(a => a.Value);
                mm.GoldSoldGrams = saleArts.Where(a => a.Metal == "Gold").Sum(a => a.Grams);
                mm.GoldSaleAmount = saleArts.Where(a => a.Metal == "Gold").Sum(a => a.Value);
                mm.SilverSoldGrams = saleArts.Where(a => a.Metal == "Silver").Sum(a => a.Grams);
                mm.SilverSaleAmount = saleArts.Where(a => a.Metal == "Silver").Sum(a => a.Value);
            }
            return mm;
        }

        // ═══════════════════════════════════════════════════
        // USERS
        // ═══════════════════════════════════════════════════
        public override List<GoldUser> GetAllUsers()
        {
            lock (_lock) return _users.Select(Clone).ToList();
        }

        public override GoldUser? GetUserById(int userId)
        {
            lock (_lock) return _users.Where(u => u.UserId == userId).Select(Clone).FirstOrDefault();
        }

        public override (int userId, string message) CreateUser(CreateUserViewModel m)
        {
            lock (_lock)
            {
                if (_users.Any(u => u.Username.Equals(m.Username, StringComparison.OrdinalIgnoreCase)))
                    return (-1, "Username already exists.");
                var u = new GoldUser
                {
                    UserId = ++_userSeq, Username = m.Username, FullName = m.FullName, Role = m.Role ?? "Staff",
                    Mobile = m.Mobile, Email = m.Email, BranchId = m.BranchId, IsActive = true, CreatedAt = DateTime.Now,
                };
                u.BranchName = u.BranchId.HasValue && _branches.TryGetValue(u.BranchId.Value, out var bn) ? bn : "";
                _users.Add(u);
                return (u.UserId, "User created successfully.");
            }
        }

        public override bool UpdateUser(GoldUser u)
        {
            lock (_lock)
            {
                var cur = _users.FirstOrDefault(x => x.UserId == u.UserId);
                if (cur == null) return false;
                cur.FullName = u.FullName;
                cur.Role = u.Role;
                cur.Mobile = u.Mobile;
                cur.Email = u.Email;
                cur.IsActive = u.IsActive;
                cur.BranchId = u.BranchId;
                cur.BranchName = u.BranchId.HasValue && _branches.TryGetValue(u.BranchId.Value, out var bn) ? bn : "";
                return true;
            }
        }

        public override (bool success, string message) ChangePassword(int userId, string? oldPassword, string newPassword) =>
            GetUserById(userId) != null
                ? (true, "Password updated (demo mode — passwords are not used).")
                : (false, "User not found.");

        public override void ToggleUserActive(int userId)
        {
            lock (_lock)
            {
                var u = _users.FirstOrDefault(x => x.UserId == userId);
                if (u != null) u.IsActive = !u.IsActive;
            }
        }

        public override List<MessageLog> GetAllLogs() => new();

        // ═══════════════════════════════════════════════════
        // HELPERS
        // ═══════════════════════════════════════════════════
        private static readonly MethodInfo CloneMethod =
            typeof(object).GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic)!;

        // Every model holds only strings and value types, so a shallow copy fully detaches it.
        private static T Clone<T>(T obj) where T : class => (T)CloneMethod.Invoke(obj, null)!;

        private string NextId(IEnumerable<string> ids, string prefix)
        {
            lock (_lock)
            {
                int max = ids.Where(id => id.StartsWith(prefix))
                             .Select(id => int.TryParse(id[prefix.Length..], out int n) ? n : 0)
                             .DefaultIfEmpty(0).Max();
                return prefix + (max + 1).ToString("D4");
            }
        }

        private static int BranchOf(string? docId) => docId?.StartsWith("GB-") == true ? 2 : 1;

        private string BranchName(string docId) => _branches[BranchOf(docId)];

        private string? UserName(int? userId) =>
            userId.HasValue ? _users.FirstOrDefault(u => u.UserId == userId)?.FullName : "Demo Admin";

        private int? CreatorId(BuyRecord b) => _users.FirstOrDefault(u => u.FullName == b.CreatedByName)?.UserId;
        private int? CreatorId(SaleRecord s) => _users.FirstOrDefault(u => u.FullName == s.CreatedByName)?.UserId;

        private static bool Has(string? value, string term) =>
            value?.Contains(term.Trim(), StringComparison.OrdinalIgnoreCase) == true;

        private static bool MatchesBuySearch(BuyRecord b, string? search) =>
            string.IsNullOrWhiteSpace(search) || Has(b.FullName, search) || Has(b.RecordId, search) || Has(b.Mobile, search);

        private static bool MatchesSaleSearch(SaleRecord s, string? search) =>
            string.IsNullOrWhiteSpace(search) || Has(s.CustomerName, search) || Has(s.SaleId, search) || Has(s.Mobile, search);

        private static bool MatchesItem(BuyRecord b, string? item) =>
            string.IsNullOrWhiteSpace(item)
            || (b.ArticlesJson?.Contains($"\"itemType\":\"{item}\"") == true)
            || (string.IsNullOrEmpty(b.ArticlesJson) && b.Item == item);

        private static decimal ToGrams(decimal qty, string? unit) => unit switch
        {
            "Tola" => qty * 11.664m,
            "Kg" => qty * 1000m,
            _ => qty,
        };

        private static string MonthName(int year, int month) =>
            new DateTime(year, month, 1).ToString("MMMM", CultureInfo.InvariantCulture) + "'" + (year % 100).ToString("D2");

        /// <summary>Fills the columns SQL Server computes or joins in.</summary>
        private void FinishBuy(BuyRecord b)
        {
            b.QuantityInGrams = ToGrams(b.Quantity, b.WeightUnit);
            b.Total = Math.Round(b.Rate * b.Quantity, 2);
            b.BranchName = BranchName(b.RecordId);
            b.BillingBranch = b.RecordId.StartsWith("GB-") ? "B" : "A";
        }

        private void FinishSale(SaleRecord s)
        {
            s.QuantityInGrams = ToGrams(s.Quantity, s.WeightUnit);
            s.BranchName = BranchName(s.SaleId);
            s.BillingBranch = s.SaleId.StartsWith("GB-") ? "B" : "A";
        }

        private InvoiceRecord BuildInvoice(SaleRecord s, int id, string invoiceId, DateTime invoiceDate, int? createdBy) => new()
        {
            Id = id,
            InvoiceId = invoiceId,
            SaleId = s.SaleId,
            InvoiceDate = invoiceDate,
            CreatedAt = DateTime.Now,
            CustomerName = s.CustomerName,
            CustomerMobile = s.Mobile,
            CustomerAddress = s.Address,
            City = s.City,
            State = s.State,
            StateCode = s.StateCode,
            PinCode = s.PinCode,
            Email = s.Email,
            GSTIN = s.GSTIN,
            PAN = s.PAN,
            PaymentMode = s.PaymentMode,
            ItemDescription = s.ItemDescription,
            WeightUnit = s.WeightUnit,
            Quantity = s.Quantity,
            Rate = s.Rate,
            MakingAmount = s.MakingAmount,
            HSNCode = s.HSNCode,
            ArticlesJson = s.ArticlesJson,
            TaxMode = s.TaxMode,
            GSTPercent = s.GSTPercent,
            CGSTPercent = s.CGSTPercent,
            SGSTPercent = s.SGSTPercent,
            IGSTPercent = s.IGSTPercent,
            SubTotal = s.SubTotal,
            GSTAmount = s.GSTAmount,
            CGSTAmount = s.CGSTAmount,
            SGSTAmount = s.SGSTAmount,
            IGSTAmount = s.IGSTAmount,
            GrandTotal = s.GrandTotal,
            Remarks = s.Remarks,
            BranchName = s.BranchName,
            CreatedByName = UserName(createdBy),
        };

        // Same metal classification as sp_G_Inventory_GetStats.
        private static IEnumerable<(string Metal, decimal Grams, decimal Value)> BuyMetalRows(BuyRecord b)
        {
            var arts = ParseJson(b.ArticlesJson);
            if (arts == null)
            {
                yield return (b.Item is "Gold" or "Silver" ? b.Item : "Other", b.QuantityInGrams, b.Total);
                yield break;
            }
            foreach (var a in arts)
            {
                var type = (Str(a, "itemType") ?? "").ToUpperInvariant();
                yield return (type == "GOLD" ? "Gold" : type == "SILVER" ? "Silver" : "Other", Num(a, "net"), Num(a, "total"));
            }
        }

        private static IEnumerable<(string Metal, decimal Grams, decimal Value)> SaleMetalRows(SaleRecord s)
        {
            string Classify(string? desc)
            {
                var d = (desc ?? "").ToUpperInvariant();
                var hsn = s.HSNCode ?? "";
                if (d.Contains("GOLD")) return "Gold";
                if (d.Contains("SILVER")) return "Silver";
                if (hsn.StartsWith("7108")) return "Gold";
                if (hsn.StartsWith("7106")) return "Silver";
                return "Other";
            }

            var arts = ParseJson(s.ArticlesJson);
            if (arts == null)
            {
                yield return (Classify(s.ItemDescription), s.QuantityInGrams, s.SubTotal);
                yield break;
            }
            foreach (var a in arts)
            {
                var total = Num(a, "total");
                var value = s.GrandTotal > 0 ? total / s.GrandTotal * s.SubTotal : total;
                yield return (Classify(Str(a, "desc")), ToGrams(Num(a, "qty"), s.WeightUnit), value);
            }
        }

        private static List<JsonElement>? ParseJson(string? json)
        {
            if (string.IsNullOrWhiteSpace(json)) return null;
            try { return JsonSerializer.Deserialize<List<JsonElement>>(json); }
            catch { return null; }
        }

        private static string? Str(JsonElement e, string k) =>
            e.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

        private static decimal Num(JsonElement e, string k)
        {
            if (!e.TryGetProperty(k, out var v)) return 0m;
            try { return (decimal)v.GetDouble(); } catch { return 0m; }
        }

        // ═══════════════════════════════════════════════════
        // SEED DATA — every name, number and ID is fictional
        // ═══════════════════════════════════════════════════
        private void Seed()
        {
            AddUser("manager", "Arjun Mehta", "Admin", 1, "9000000011");
            AddUser("rohit", "Rohit Verma", "Staff", 1, "9000000012");
            AddUser("neha", "Neha Kapoor", "Staff", 1, "9000000013");
            AddUser("sameer", "Sameer Khan", "Staff", 2, "9000000014");

            AddBuy("G-BUY-0001", 62, 2, "Aarav Sharma", "9000000101", "H.No. 21, Green Park Colony", "Gurugram", "Haryana", "AAAPA0001A", "XXXXXXXX4521", "Cash", null, null, null,
                ("Gold", "22", 12.40m, 0.20m));
            AddBuy("G-BUY-0002", 48, 2, "Priya Malhotra", "9000000102", "Flat 504, Lotus Residency, Sector 45", "Gurugram", "Haryana", null, "XXXXXXXX7788", "UPI", null, null, "UPI-DEMO-480021",
                ("Gold", "22", 8.75m, 0.15m), ("Gold", "18", 5.10m, 0.10m));
            AddBuy("G-BUY-0003", 35, 3, "Vikram Singh", "9000000103", "12, Model Town", "Delhi", "Delhi", "AAAPA0003C", "XXXXXXXX1290", "Bank Transfer", "000011112222", "DEMO0001234", null,
                ("Gold", "24", 20.00m, 0m));
            AddBuy("G-BUY-0004", 21, 2, "Sneha Iyer", "9000000104", "B-9, Palm Grove Apartments", "Faridabad", "Haryana", null, "XXXXXXXX3345", "Cash", null, null, null,
                ("Silver", "0", 250.0m, 5.0m));
            AddBuy("G-BUY-0005", 9, 3, "Rahul Gupta", "9000000105", "45, Shanti Nagar", "Gurugram", "Haryana", "AAAPA0005E", "XXXXXXXX9001", "UPI", null, null, "UPI-DEMO-090317",
                ("Gold", "22", 15.60m, 0.30m), ("Silver", "0", 120.0m, 2.0m));
            AddBuy("G-BUY-0006", 2, 2, "Kavya Reddy", "9000000106", "Villa 7, Sunrise Enclave", "Gurugram", "Haryana", null, "XXXXXXXX6612", "Cash", null, null, null,
                ("Gold", "18", 9.30m, 0.20m));
            AddBuy("G-BUY-0007", 1, 3, "Shree Bullion Traders (Demo)", "9000000110", "Shop 4, Bullion Market", "Delhi", "Delhi", "AAAPA0010K", null, "Bank Transfer", "000055556666", "DEMO0009012", null,
                ("Gold", "24", 150.00m, 0m));
            AddBuy("GB-BUY-0001", 40, 4, "Manish Yadav", "9000000107", "Ward 3, Old Market Road", "Sohna", "Haryana", null, "XXXXXXXX2468", "Cash", null, null, null,
                ("Gold", "22", 6.20m, 0.10m));
            AddBuy("GB-BUY-0002", 15, 4, "Anjali Chauhan", "9000000108", "88, Rose Vihar", "Gurugram", "Haryana", "AAAPA0008H", "XXXXXXXX1357", "Cheque", "000033334444", "DEMO0005678", null,
                ("Gold", "22", 24.80m, 0.40m));
            AddBuy("GB-BUY-0003", 4, 4, "Deepak Joshi", "9000000109", "3rd Floor, Silver Heights", "Gurugram", "Haryana", null, "XXXXXXXX8080", "UPI", null, null, "UPI-DEMO-040555",
                ("Gold", "14", 7.00m, 0.10m));

            AddSale("G-SAL-0001", 55, "Rohan Kapoor", "9000000201", "17, Lake View Road", "Gurugram", "Haryana", "06", "122001", "UPI", "rohan.demo@example.com", null, false,
                ("22K Gold Chain", "71131910", 22, 18.50m));
            AddSale("G-SAL-0002", 30, "Meera Nair", "9000000202", "C-204, Orchid Towers", "Gurugram", "Haryana", "06", "122018", "Card", null, null, false,
                ("22K Gold Bangles (Pair)", "71131910", 22, 32.00m), ("22K Gold Earrings", "71131910", 22, 6.40m));
            AddSale("G-SAL-0003", 18, "Sunrise Jewels Pvt Ltd (Demo)", "9000000203", "Plot 9, Industrial Area Phase 2", "Jaipur", "Rajasthan", "08", "302001", "Bank Transfer", null, "08AAACD0000D1Z9", true,
                ("24K Gold Bar (100g)", "71081300", 24, 100.00m));
            AddSale("G-SAL-0004", 6, "Arjun Bhatia", "9000000204", "56, Civil Lines", "Gurugram", "Haryana", "06", "122001", "Cash", null, null, false,
                ("22K Gold Ring", "71131910", 22, 4.20m));
            AddSale("GB-SAL-0001", 25, "Pooja Saini", "9000000205", "11, Shiv Colony", "Sohna", "Haryana", "06", "122103", "UPI", null, null, false,
                ("22K Gold Mangalsutra", "71131910", 22, 12.80m));
            AddSale("GB-SAL-0002", 3, "Karan Mehra", "9000000206", "House 302, Sector 57", "Gurugram", "Haryana", "06", "122011", "Card", null, null, false,
                ("24K Gold Coin (10g)", "71081300", 24, 10.00m));

            foreach (var saleId in new[] { "G-SAL-0001", "G-SAL-0002", "G-SAL-0003", "GB-SAL-0001" })
            {
                var sale = _sales.First(s => s.SaleId == saleId);
                var (id, _) = CreateInvoice(sale.Id, null, 1);
                _invoices.First(i => i.Id == id).InvoiceDate = sale.Date;
            }
        }

        private void AddUser(string username, string fullName, string role, int branchId, string mobile) =>
            _users.Add(new GoldUser
            {
                UserId = ++_userSeq, Username = username, FullName = fullName, Role = role, BranchId = branchId,
                BranchName = _branches[branchId], Mobile = mobile, Email = $"{username}@example.com",
                IsActive = true, CreatedAt = DateTime.Today.AddDays(-90),
            });

        private void AddBuy(string recordId, int daysAgo, int userId, string name, string mobile, string address, string city, string state,
            string? pan, string? aadhaar, string payment, string? bank, string? ifsc, string? upi,
            params (string Type, string Karat, decimal Gross, decimal Dust)[] items)
        {
            int n = 0;
            var arts = items.Select(a =>
            {
                bool silver = a.Type == "Silver";
                decimal net = a.Gross - a.Dust;
                decimal purity = silver ? 99.9m : a.Karat switch { "24" => 99.9m, "22" => 91.67m, "18" => 75m, _ => 58.5m };
                decimal rate = silver ? SilverRate : GoldRate;
                return new
                {
                    id = ++n, itemType = a.Type, itemTypeCustom = "", hsn = silver ? "71069100" : "71081300",
                    gross = a.Gross, dust = a.Dust, net, karat = a.Karat, purity, purityOverridden = false,
                    rate, total = Math.Round(net * purity / 100m * rate, 2),
                };
            }).ToList();

            decimal netTotal = arts.Sum(a => a.net);
            decimal grand = arts.Sum(a => a.total);
            var date = DateTime.Today.AddDays(-daysAgo);
            var b = new BuyRecord
            {
                Id = ++_buySeq, RecordId = recordId, Date = date, FullName = name, Mobile = mobile, Address = address,
                City = city, State = state, PAN = pan, AadhaarNo = aadhaar,
                Item = arts.Count == 1 ? arts[0].itemType : "Gold", ItemDescription = $"{arts.Count} article(s)",
                Carat = arts[0].itemType == "Silver" ? "999" : arts[0].karat + "K", HSNCode = arts[0].hsn,
                WeightUnit = "Grams", Quantity = netTotal, Rate = Math.Round(grand / netTotal, 2),
                PaymentMode = payment, BankAccount = bank, IFSCCode = ifsc, UPIRef = upi,
                ArticlesJson = JsonSerializer.Serialize(arts),
                CreatedAt = date.AddHours(11), CreatedByName = _users.First(u => u.UserId == userId).FullName,
            };
            FinishBuy(b);
            _buys.Add(b);
        }

        private void AddSale(string saleId, int daysAgo, string name, string mobile, string address, string city, string state,
            string stateCode, string pin, string payment, string? email, string? gstin, bool igst,
            params (string Desc, string Hsn, int Karat, decimal Qty)[] items)
        {
            var arts = items.Select(a =>
            {
                decimal purity = a.Karat == 24 ? 99.9m : 91.67m;
                decimal subTotal = Math.Round(a.Qty * GoldRate * purity / 100m, 2);
                decimal gst = Math.Round(subTotal * 0.03m, 2);
                return new { desc = a.Desc, hsn = a.Hsn, unit = "Grams", purity, qty = a.Qty, rate = GoldRate, subTotal, gstAmt = gst, total = subTotal + gst };
            }).ToList();

            decimal sub = arts.Sum(a => a.subTotal);
            decimal cgst = igst ? 0 : Math.Round(sub * 0.015m, 2);
            decimal igstAmt = igst ? Math.Round(sub * 0.03m, 2) : 0;
            var date = DateTime.Today.AddDays(-daysAgo);
            var s = new SaleRecord
            {
                Id = ++_saleSeq, SaleId = saleId, Date = date, CustomerName = name, Mobile = mobile, Address = address,
                City = city, State = state, StateCode = stateCode, PinCode = pin, Email = email, GSTIN = gstin,
                ItemDescription = arts.Count == 1 ? arts[0].desc : $"{arts.Count} Articles", HSNCode = arts[0].hsn,
                WeightUnit = "Grams", Quantity = arts[0].qty, Rate = GoldRate, MakingChargeType = "None",
                TaxMode = igst ? "IGST" : "GST_SGST", GSTPercent = 3, CGSTPercent = igst ? 0 : 1.5m, SGSTPercent = igst ? 0 : 1.5m,
                IGSTPercent = igst ? 3 : 0, SubTotal = sub, CGSTAmount = cgst, SGSTAmount = cgst, IGSTAmount = igstAmt,
                GSTAmount = cgst * 2 + igstAmt, GrandTotal = sub + cgst * 2 + igstAmt, PaymentMode = payment,
                ArticlesJson = JsonSerializer.Serialize(arts),
                CreatedAt = date.AddHours(15), CreatedByName = "Arjun Mehta",
            };
            FinishSale(s);
            _sales.Add(s);
        }
    }
}
