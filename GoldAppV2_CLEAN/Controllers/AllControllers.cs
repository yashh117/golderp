using GoldAppV2.Infrastructure;
using GoldAppV2.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using System.Security.Claims;
using System.Text;
using System.IO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace GoldAppV2.Controllers
{
    // ════════════════════════════════════════════════
    // ACCOUNT — demo mode: no login screen
    // ════════════════════════════════════════════════
    public class AccountController : Controller
    {
        // Every unauthenticated request is redirected here by the cookie middleware;
        // the visitor is signed in as a demo Administrator and sent straight on.
        [HttpGet]
        public async Task<IActionResult> Login(string? returnUrl)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                var claims = new List<Claim>
                {
                    new(ClaimTypes.Name,  "demo"),
                    new("FullName",       "Demo Admin"),
                    new(ClaimTypes.Role,  "Admin"),
                    new("UserId",         "0"),
                    new("BranchName",     "")
                };

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(new ClaimsIdentity(
                        claims, CookieAuthenticationDefaults.AuthenticationScheme)),
                    new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
                    });
            }

            return !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? LocalRedirect(returnUrl)
                : RedirectToAction("Index", "Home");
        }
    }

    // ════════════════════════════════════════════════
    // HOME — Dashboard with Monthly Charts
    // ════════════════════════════════════════════════
    [Authorize]
    public class HomeController : Controller
    {
        private readonly GoldRepository _repo;

        public HomeController(GoldRepository repo) => _repo = repo;

        public IActionResult Index(int? invYear, int? invMonth)
        {
            var s = _repo.GetDashboardStats();

            // Existing Dashboard Stats
            ViewBag.TotalBuy = s.TotalBuy;
            ViewBag.TotalSale = s.TotalSale;
            ViewBag.BuyAmount = s.BuyAmount;
            ViewBag.SaleAmount = s.SaleAmount;
            ViewBag.TotalWeight = s.TotalWeightGrams;

            ViewBag.ThisMonthBuyCount = s.ThisMonthBuyCount;
            ViewBag.ThisMonthBuyAmount = s.ThisMonthBuyAmount;
            ViewBag.ThisMonthSaleCount = s.ThisMonthSaleCount;
            ViewBag.ThisMonthSaleAmount = s.ThisMonthSaleAmount;

            ViewBag.MonthlySaleLabels = System.Text.Json.JsonSerializer.Serialize(s.MonthlySales.Select(m => m.Label).ToList());
            ViewBag.MonthlySaleAmounts = System.Text.Json.JsonSerializer.Serialize(s.MonthlySales.Select(m => m.TotalAmount).ToList());
            ViewBag.MonthlySaleCounts = System.Text.Json.JsonSerializer.Serialize(s.MonthlySales.Select(m => m.Count).ToList());
            ViewBag.MonthlyBuyLabels = System.Text.Json.JsonSerializer.Serialize(s.MonthlyPurchases.Select(m => m.Label).ToList());
            ViewBag.MonthlyBuyAmounts = System.Text.Json.JsonSerializer.Serialize(s.MonthlyPurchases.Select(m => m.TotalAmount).ToList());
            ViewBag.MonthlyBuyCounts = System.Text.Json.JsonSerializer.Serialize(s.MonthlyPurchases.Select(m => m.Count).ToList());

            ViewBag.RecentBuys = s.RecentBuys;
            ViewBag.RecentSales = s.RecentSales;
            ViewBag.Inventory = s.Inventory;

            // Updated MonthlyMetal logic with parameters and fallback to current date
            ViewBag.MonthlyMetal = _repo.GetMonthlyMetalStats(
                year: invYear ?? DateTime.Now.Year,
                month: invMonth ?? DateTime.Now.Month);

            // Pass selected month info back to the view for UI state (e.g., dropdowns)
            ViewBag.InvYear = invYear ?? DateTime.Now.Year;
            ViewBag.InvMonth = invMonth ?? DateTime.Now.Month;

            return View();
        }
    }

    // ════════════════════════════════════════════════
    // BUY
    // ════════════════════════════════════════════════
    [Authorize]
    public class BuyController : Controller
    {
        private readonly GoldRepository _repo;
        private readonly ImageService _img;
        private readonly IWebHostEnvironment _env;

        public BuyController(GoldRepository repo, ImageService img, IWebHostEnvironment env)
        {
            _repo = repo;
            _img = img;
            _env = env;
        }

        public IActionResult List(string? search, string? item, int? createdBy, string? branch)
        {
            if (!IsAdmin()) { TempData["Error"] = "Access denied. Only Admin can view the purchase list."; return RedirectToAction("Create"); }

            ViewBag.Search = search;
            ViewBag.Item = item;
            ViewBag.CreatedBy = createdBy;
            ViewBag.Branch = branch;
            var allUsers = _repo.GetAllUsers();
            ViewBag.Users = allUsers;

            var list = _repo.GetAllBuyRecords(search, item);

            // Filter by CreatedBy in C# (no DB change needed)
            if (createdBy.HasValue)
            {
                var userName = allUsers.FirstOrDefault(u => u.UserId == createdBy.Value)?.FullName;
                if (!string.IsNullOrEmpty(userName))
                    list = list.Where(b => b.CreatedByName == userName).ToList();
            }

            // Filter by Branch (A or B) based on RecordId prefix
            if (!string.IsNullOrEmpty(branch))
            {
                if (branch == "B")
                    list = list.Where(b => b.RecordId.StartsWith("GB-")).ToList();
                else if (branch == "A")
                    list = list.Where(b => !b.RecordId.StartsWith("GB-")).ToList();
            }

            return View(list);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.NextIdA = _repo.GetNextBuyIdForBranch("A");
            ViewBag.NextIdB = _repo.GetNextBuyIdForBranch("B");
            ViewBag.NextId = ViewBag.NextIdA;

            // For non-admin users, load their recent purchases (last 24 hours) so they can edit
            if (!IsAdmin())
            {
                int.TryParse(User.FindFirst("UserId")?.Value, out int userId);
                if (userId > 0)
                {
                    var allRecords = _repo.GetAllBuyRecords(createdBy: userId);
                    var recent = allRecords
                        .Where(b => (DateTime.Now - b.CreatedAt).TotalHours <= 24)
                        .OrderByDescending(b => b.CreatedAt)
                        .ToList();
                    ViewBag.MyRecentPurchases = recent;
                }
            }

            return View(new BuyRecord { Date = DateTime.Today });
        }

        [HttpPost]
        public IActionResult Create(
            BuyRecord model,
            string? photoBase64,
            string? identityDocsJson,
            string? jewelryBase64,
            string? sigPhotoBase64,
            string? signatureBase64,
            string? othersBase64,
            string? articlesJson,
            string? paymentMode,
            string? bankAccount,
            string? ifscCode,
            string? upiRef,
            string? billingBranch,
            bool generateInvoice = false)
        {
            string branch = billingBranch ?? "A";
            model.BillingBranch = branch;
            model.RecordId = _repo.GetNextBuyIdForBranch(branch);
            model.PaymentMode = paymentMode;
            model.BankAccount = bankAccount;
            model.IFSCCode = ifscCode;
            model.UPIRef = upiRef;

            if (!string.IsNullOrWhiteSpace(articlesJson))
            {
                model.ArticlesJson = articlesJson;
                decimal realTotal = BuyRecordHelper.GetGrandTotal(model);
                decimal realWeight = BuyRecordHelper.GetNetWeight(model);
                model.Quantity = realWeight;
                model.WeightUnit = "Grams";
                if (realWeight > 0) model.Rate = realTotal / realWeight;
            }

            var paths = _img.SaveBuyImages(
                model.RecordId, photoBase64, null, jewelryBase64,
                sigPhotoBase64, signatureBase64, othersBase64);

            // Identity proof supports multiple images — stored comma-separated in AadhaarPath.
            paths.AadhaarPath = _img.SaveIdentityImages(model.RecordId, ParseIdentityDocs(identityDocsJson));

            int.TryParse(User.FindFirst("UserId")?.Value, out int createdBy);
            int newId = _repo.InsertBuy(model, paths, createdBy: createdBy > 0 ? createdBy : null);

            if (newId > 0)
            {
                TempData["Success"] = $"Purchase {model.RecordId} saved successfully!";
                if (generateInvoice || !IsAdmin())
                    return RedirectToAction("PurchaseInvoice", new { id = newId });
                return IsAdmin() ? RedirectToAction("List") : RedirectToAction("Create");
            }

            TempData["Error"] = "Failed to save. Please try again.";
            return IsAdmin() ? RedirectToAction("List") : RedirectToAction("Create");
        }

        public IActionResult PurchaseInvoice(int id)
        {
            var rec = _repo.GetBuyById(id);
            if (rec == null) { TempData["Error"] = "Record not found."; return RedirectToAction("List"); }

            // Added ViewBag property for the Logo
            ViewBag.LogoBase64 = TryLoadLogoBase64();

            return View(rec);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var rec = _repo.GetBuyById(id);
            if (rec == null) { TempData["Error"] = "Record not found."; return IsAdmin() ? RedirectToAction("List") : RedirectToAction("Create"); }

            if (!IsAdmin())
            {
                // Non-admin: allow edit only for own records within 24 hours
                var currentUserName = User.FindFirst("FullName")?.Value;
                if (rec.CreatedByName != currentUserName)
                { TempData["Error"] = "You can only edit your own records."; return RedirectToAction("Create"); }
                if ((DateTime.Now - rec.CreatedAt).TotalHours > 24)
                { TempData["Error"] = "You can only edit records within 24 hours of creation."; return RedirectToAction("Create"); }
            }

            return View(rec);
        }

        [HttpPost]
        public IActionResult Edit(
            BuyRecord model,
            string? photoBase64,
            string? identityDocsJson,
            string? jewelryBase64,
            string? sigPhotoBase64,
            string? signatureBase64,
            string? othersBase64,
            string? articlesJson,
            string? paymentMode,
            string? bankAccount,
            string? ifscCode,
            string? upiRef)
        {
            if (!IsAdmin())
            {
                // Non-admin: verify ownership and 24-hour window
                var existing24 = _repo.GetBuyById(model.Id);
                if (existing24 == null)
                { TempData["Error"] = "Record not found."; return RedirectToAction("Create"); }
                var currentUserName = User.FindFirst("FullName")?.Value;
                if (existing24.CreatedByName != currentUserName)
                { TempData["Error"] = "You can only edit your own records."; return RedirectToAction("Create"); }
                if ((DateTime.Now - existing24.CreatedAt).TotalHours > 24)
                { TempData["Error"] = "You can only edit records within 24 hours of creation."; return RedirectToAction("Create"); }
            }

            model.PaymentMode = paymentMode;
            model.BankAccount = bankAccount;
            model.IFSCCode = ifscCode;
            model.UPIRef = upiRef;

            if (!string.IsNullOrWhiteSpace(articlesJson))
            {
                model.ArticlesJson = articlesJson;
                decimal realTotal = BuyRecordHelper.GetGrandTotal(model);
                decimal realWeight = BuyRecordHelper.GetNetWeight(model);
                model.Quantity = realWeight;
                model.WeightUnit = "Grams";
                if (realWeight > 0) model.Rate = realTotal / realWeight;
            }

            var existing = _repo.GetBuyById(model.Id);
            model.PhotoPath = !string.IsNullOrWhiteSpace(photoBase64) ? _img.SaveSingleBuyImage(model.RecordId, "photo", photoBase64) : existing?.PhotoPath;
            // The form posts the full identity list (kept paths + new captures); null means the
            // form never rendered the field, so the saved images are left untouched.
            model.AadhaarPath = identityDocsJson != null
                ? _img.SaveIdentityImages(model.RecordId, ParseIdentityDocs(identityDocsJson))
                : existing?.AadhaarPath;
            model.JewelryPath = !string.IsNullOrWhiteSpace(jewelryBase64) ? _img.SaveSingleBuyImage(model.RecordId, "jewelry", jewelryBase64) : existing?.JewelryPath;
            model.SigPhotoPath = !string.IsNullOrWhiteSpace(sigPhotoBase64) ? _img.SaveSingleBuyImage(model.RecordId, "sigphoto", sigPhotoBase64) : existing?.SigPhotoPath;
            model.SignaturePath = !string.IsNullOrWhiteSpace(signatureBase64) ? _img.SaveSingleBuyImage(model.RecordId, "signature", signatureBase64) : existing?.SignaturePath;
            model.OthersPath = !string.IsNullOrWhiteSpace(othersBase64) ? _img.SaveSingleBuyImage(model.RecordId, "others", othersBase64) : existing?.OthersPath;

            bool ok = _repo.UpdateBuy(model);
            TempData[ok ? "Success" : "Error"] = ok
                ? $"Purchase {model.RecordId} updated successfully!"
                : "Failed to update. Please try again.";
            return IsAdmin() ? RedirectToAction("List") : RedirectToAction("Create");
        }

        public IActionResult View(int id)
        {
            if (!IsAdmin()) { TempData["Error"] = "Access denied. Only Admin can view purchase details."; return RedirectToAction("Create"); }
            var rec = _repo.GetBuyById(id);
            if (rec == null) { TempData["Error"] = "Record not found."; return RedirectToAction("List"); }
            return View(rec);
        }

        public IActionResult Delete(int id)
        {
            if (!IsAdmin()) { TempData["Error"] = "Only Admin can delete records."; return RedirectToAction("List"); }
            var rec = _repo.GetBuyById(id);
            if (rec != null) _img.DeleteBuyImages(rec.RecordId);
            _repo.DeleteBuy(id);
            TempData["Success"] = "Record deleted.";
            return RedirectToAction("List");
        }

        private bool IsAdmin() =>
            User.IsInRole("Admin") ||
            User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value == "Admin";

        // ── EXPORT EXCEL (.xlsx) ────────────────────────
        /// <summary>
        /// Exports every purchase, unfiltered, as a real Excel Table so the filter
        /// dropdowns are already on. Each filter the Purchase List offers (branch,
        /// month, item, created by, name/mobile/id) is its own column, so the
        /// narrowing is done in Excel instead of here.
        /// </summary>
        public IActionResult ExportExcel()
        {
            if (!IsAdmin()) { TempData["Error"] = "Access denied."; return RedirectToAction("Create"); }

            var list = _repo.GetAllBuyRecords();

            using var wb = new ClosedXML.Excel.XLWorkbook();
            var ws = wb.AddWorksheet("Purchases");

            var headers = new[]
            {
                "Record ID", "Branch", "Date", "Month", "Year", "Name", "Mobile",
                "Item", "HSN Code", "Carat", "Qty (g)", "Rate", "Total",
                "Articles", "Payment", "Created By"
            };
            for (int c = 0; c < headers.Length; c++)
                ws.Cell(1, c + 1).Value = headers[c];

            int r = 2;
            foreach (var b in list)
            {
                var row = BuyRecordHelper.GetRow(b);

                ws.Cell(r, 1).Value = b.RecordId;
                ws.Cell(r, 2).Value = b.RecordId.StartsWith("GB-") ? "Branch B" : "Branch A";
                ws.Cell(r, 3).Value = b.Date.Date;                    // a real date, not text
                ws.Cell(r, 4).Value = b.Date.ToString("MMMM yyyy");
                ws.Cell(r, 5).Value = b.Date.Year;
                ws.Cell(r, 6).Value = b.FullName;
                ws.Cell(r, 7).SetValue(b.Mobile);                     // text, so it keeps leading 0 / no 9.1E+09
                ws.Cell(r, 8).Value = row.Item;
                ws.Cell(r, 9).Value = row.Hsn;
                ws.Cell(r, 10).Value = row.Carat;
                ws.Cell(r, 11).Value = row.Weight;
                if (decimal.TryParse(row.Rate, System.Globalization.NumberStyles.Any,
                                     System.Globalization.CultureInfo.InvariantCulture, out var rateNum))
                    ws.Cell(r, 12).Value = rateNum;
                else
                    ws.Cell(r, 12).Value = row.Rate;                  // "Multi" / "—"
                ws.Cell(r, 13).Value = row.Total;
                ws.Cell(r, 14).Value = row.ArticleCount > 0
                    ? $"{row.ArticleCount} Article{(row.ArticleCount > 1 ? "s" : "")}"
                    : "Single";
                ws.Cell(r, 15).Value = string.IsNullOrEmpty(b.PaymentMode) ? "—" : b.PaymentMode;
                ws.Cell(r, 16).Value = string.IsNullOrEmpty(b.CreatedByName) ? "—" : b.CreatedByName;
                r++;
            }

            ws.Column(3).Style.DateFormat.Format = "dd-MM-yyyy";
            ws.Column(7).Style.NumberFormat.Format = "@";
            ws.Column(11).Style.NumberFormat.Format = "#,##0.00";
            ws.Columns(12, 13).Style.NumberFormat.Format = "#,##0.00";

            // Turning the range into a Table is what puts the filter dropdowns
            // on the headers without the user going to Data > Filter.
            var table = ws.Range(1, 1, Math.Max(r - 1, 2), headers.Length)
                          .CreateTable("Purchases");
            table.Theme = ClosedXML.Excel.XLTableTheme.TableStyleMedium2;
            table.ShowAutoFilter = true;

            ws.SheetView.FreezeRows(1);
            ws.Columns().AdjustToContents();

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return File(ms.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"PurchaseList_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }

        // Added Logo Helper Method
        /// <summary>
        /// The identity-proof card posts a JSON array where each element is either a
        /// data-URL (newly captured) or an already-saved path (kept on edit).
        /// </summary>
        private static List<string> ParseIdentityDocs(string? json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new List<string>();
            try
            {
                return System.Text.Json.JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
            }
            catch
            {
                return new List<string>();
            }
        }

        private string? TryLoadLogoBase64()
        {
            try
            {
                var candidate = System.IO.Path.Combine(_env.WebRootPath ?? "", "logos", "logo.svg");
                if (System.IO.File.Exists(candidate))
                    return "data:image/svg+xml;base64," + Convert.ToBase64String(System.IO.File.ReadAllBytes(candidate));

                var alt = System.IO.Path.Combine(_env.ContentRootPath ?? "", "logos", "logo.svg");
                if (System.IO.File.Exists(alt))
                    return "data:image/svg+xml;base64," + Convert.ToBase64String(System.IO.File.ReadAllBytes(alt));
            }
            catch { }
            return null;
        }
    }
    // ════════════════════════════════════════════════
    // SALE
    // ════════════════════════════════════════════════
    [Authorize]
    public class SaleController : Controller
    {
        private readonly GoldRepository _repo;
        private readonly MessageService _msg;

        public SaleController(GoldRepository repo, MessageService msg)
        {
            _repo = repo;
            _msg = msg;
        }

        private bool IsAdmin() =>
            User.IsInRole("Admin") ||
            User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value == "Admin";

        // ── LIST ─────────────────────────────────────
        public IActionResult List(string? search, int? createdBy, string? branch)
        {
            if (!IsAdmin()) { TempData["Error"] = "Access denied. Only Admin can view the sales list."; return RedirectToAction("Index", "Home"); }

            ViewBag.Search = search;
            ViewBag.CreatedBy = createdBy;
            ViewBag.Branch = branch;
            var allUsers = _repo.GetAllUsers();
            ViewBag.Users = allUsers;

            var list = _repo.GetAllSales(search);

            // Filter by CreatedBy in C# (no DB change needed)
            if (createdBy.HasValue)
            {
                var userName = allUsers.FirstOrDefault(u => u.UserId == createdBy.Value)?.FullName;
                if (!string.IsNullOrEmpty(userName))
                    list = list.Where(s => s.CreatedByName == userName).ToList();
            }

            // Filter by Branch (A or B) based on SaleId prefix
            if (!string.IsNullOrEmpty(branch))
            {
                if (branch == "B")
                    list = list.Where(s => s.SaleId.StartsWith("GB-")).ToList();
                else if (branch == "A")
                    list = list.Where(s => !s.SaleId.StartsWith("GB-")).ToList();
            }

            var invoiceMap = new Dictionary<int, int>();
            foreach (var s in list)
            {
                var (exists, invId) = _repo.CheckInvoiceExists(s.Id);
                if (exists) invoiceMap[s.Id] = invId;
            }
            ViewBag.InvoiceMap = invoiceMap;
            return View(list);
        }

        // ── CREATE GET ────────────────────────────────
        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAdmin()) { TempData["Error"] = "Access denied. Only Admin can create sales."; return RedirectToAction("Index", "Home"); }

            ViewBag.NextIdA = _repo.GetNextSaleIdForBranch("A");
            ViewBag.NextIdB = _repo.GetNextSaleIdForBranch("B");
            ViewBag.NextId = ViewBag.NextIdA;
            return View(new SaleRecord
            {
                Date = DateTime.Today,
                TaxMode = "GST_SGST",
                GSTPercent = 1.5m,
                CGSTPercent = 0.75m,
                SGSTPercent = 0.75m,
                IGSTPercent = 3m,
                Quantity = 1
            });
        }

        // ── CREATE POST ───────────────────────────────
        [HttpPost]
        public async Task<IActionResult> Create(
            SaleRecord model,
            string? articlesJson,
            string? grandTotalHidden,
            string? billingBranch)
        {
            if (!IsAdmin()) { TempData["Error"] = "Access denied. Only Admin can create sales."; return RedirectToAction("Index", "Home"); }
            string branch = billingBranch ?? "A";
            model.BillingBranch = branch;
            model.SaleId = _repo.GetNextSaleIdForBranch(branch);
            model.ArticlesJson = articlesJson;

            var articles = ParseArticles(articlesJson);

            decimal totalSub = articles.Sum(a => a.SubTotal);
            decimal totalMaking = articles.Sum(a => a.MakingAmt);
            decimal totalTaxable = totalSub + totalMaking;
            bool isIGST = model.TaxMode == "IGST";

            // ── Tax calculation ──────────────────────────
            decimal cgstAmt = isIGST ? 0m : totalTaxable * model.CGSTPercent / 100m;
            decimal sgstAmt = isIGST ? 0m : totalTaxable * model.SGSTPercent / 100m;
            decimal igstAmt = isIGST ? totalTaxable * model.IGSTPercent / 100m : 0m;
            decimal totalTax = isIGST ? igstAmt : (cgstAmt + sgstAmt);
            decimal grand = totalTaxable + totalTax;

            // ── Populate model ───────────────────────────
            var first = articles.FirstOrDefault();
            model.ItemDescription = articles.Count == 1
                ? first?.Desc ?? "Gold Jewellery"
                : $"{articles.Count} Articles";
            model.WeightUnit = first?.Unit ?? "Grams";
            model.Quantity = first?.Qty ?? 1;
            model.Rate = first?.Rate ?? 0;
            model.MakingChargeType = first?.MakingType ?? "None";
            model.MakingCharge = first?.MakingCharge ?? 0;
            model.SubTotal = totalSub;
            model.MakingAmount = totalMaking;
            model.CGSTAmount = cgstAmt;
            model.SGSTAmount = sgstAmt;
            model.IGSTAmount = igstAmt;
            model.GSTAmount = totalTax;
            model.GrandTotal = grand;

            // GSTPercent = combined rate (kept for legacy reports)
            model.GSTPercent = isIGST
                ? model.IGSTPercent
                : (model.CGSTPercent + model.SGSTPercent);

            int.TryParse(User.FindFirst("UserId")?.Value, out int createdBy);
            int newId = _repo.InsertSale(model, createdBy: createdBy > 0 ? createdBy : null);

            if (newId > 0)
            {
                TempData["Success"] = $"Sale {model.SaleId} saved! Sending notifications...";
                _ = Task.Run(async () => await _msg.SendSaleNotificationsAsync(model, newId, createdBy > 0 ? createdBy : null));
                // ── WhatsApp message ─────────────────────
                string waAddr = branch == "B"
                    ? "UNIT 7, SAMPLE MARKET, SOHNA ROAD, SECTOR 56, GURUGRAM"
                    : "SHOP 12, DEMO PLAZA, MG ROAD, SECTOR 14, GURUGRAM";
                var wa = new StringBuilder();
                wa.AppendLine("🏅 *AURUM GOLD TRADERS*");
                wa.AppendLine(waAddr);
                wa.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━");
                wa.AppendLine($"📄 *Sale Receipt: {model.SaleId}*");
                wa.AppendLine($"📅 Date: {model.Date:dd/MM/yyyy}  {DateTime.Now:hh:mm tt}");
                wa.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━");
                wa.AppendLine($"👤 Customer: {model.CustomerName}");
                wa.AppendLine($"📞 Mobile  : {model.Mobile}");
                if (!string.IsNullOrEmpty(model.Address))
                    wa.AppendLine($"📍 Address : {model.Address}");
                wa.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━");
                wa.AppendLine($"🛍 *Item(s) — {articles.Count} Article(s)*");
                wa.AppendLine();

                int idx = 0;
                foreach (var art in articles)
                {
                    idx++;
                    wa.AppendLine($"  *{idx}. {art.Desc}*");
                    if (!string.IsNullOrEmpty(art.HSN))
                        wa.AppendLine($"     HSN    : {art.HSN}");
                    wa.AppendLine($"     Qty    : {art.Qty} {art.Unit}");
                    wa.AppendLine($"     Rate   : ₹{art.Rate:N2}");
                    if (art.MakingAmt > 0)
                        wa.AppendLine($"     Making : ₹{art.MakingAmt:N2}");
                    wa.AppendLine($"     ─ Total: ₹{art.Total:N2}");
                    wa.AppendLine();
                }

                wa.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━");
                wa.AppendLine("💰 *Tax Summary*");
                wa.AppendLine($"   Sub Total : ₹{totalSub:N2}");
                if (totalMaking > 0)
                    wa.AppendLine($"   Making    : ₹{totalMaking:N2}");

                if (isIGST)
                    wa.AppendLine($"   IGST ({model.IGSTPercent}%) : ₹{igstAmt:N2}");
                else
                {
                    wa.AppendLine($"   CGST ({model.CGSTPercent}%) : ₹{cgstAmt:N2}");
                    wa.AppendLine($"   SGST ({model.SGSTPercent}%) : ₹{sgstAmt:N2}");
                }

                wa.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━");
                wa.AppendLine($"💳 *GRAND TOTAL: ₹{grand:N2}*");
                wa.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━");
                wa.AppendLine("Thank you for your business! 🙏");
                wa.AppendLine("GSTIN: 06ABCDE1234F1Z5");

                string mobile = model.Mobile.StartsWith("+")
                    ? model.Mobile.TrimStart('+')
                    : "91" + model.Mobile.TrimStart('0');

                TempData["WhatsAppUrl"] = $"https://wa.me/{mobile}?text={Uri.EscapeDataString(wa.ToString())}";
                TempData["WhatsAppMobile"] = model.Mobile;
            }
            else
            {
                TempData["Error"] = "Failed to save. Please try again.";
            }

            return RedirectToAction("List");
        }

        // ── EDIT GET ──────────────────────────────────
        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!IsAdmin()) { TempData["Error"] = "Access denied. Only Admin can edit sales."; return RedirectToAction("Index", "Home"); }
            var rec = _repo.GetSaleById(id);
            if (rec == null) { TempData["Error"] = "Record not found."; return RedirectToAction("List"); }
            return View(rec);
        }

        // ── EDIT POST ─────────────────────────────────
        [HttpPost]
        public IActionResult Edit(SaleRecord model, string? articlesJson)
        {
            if (!IsAdmin()) { TempData["Error"] = "Access denied. Only Admin can edit sales."; return RedirectToAction("Index", "Home"); }
            model.ArticlesJson = articlesJson;
            var articles = ParseArticles(articlesJson);

            if (articles.Count > 0)
            {
                decimal totalSub = articles.Sum(a => a.SubTotal);
                decimal totalMaking = articles.Sum(a => a.MakingAmt);
                decimal totalTaxable = totalSub + totalMaking;
                bool isIGST = model.TaxMode == "IGST";

                decimal cgstAmt = isIGST ? 0m : totalTaxable * model.CGSTPercent / 100m;
                decimal sgstAmt = isIGST ? 0m : totalTaxable * model.SGSTPercent / 100m;
                decimal igstAmt = isIGST ? totalTaxable * model.IGSTPercent / 100m : 0m;
                decimal totalTax = isIGST ? igstAmt : (cgstAmt + sgstAmt);

                var first = articles.First();
                model.ItemDescription = articles.Count == 1 ? first.Desc : $"{articles.Count} Articles";
                model.WeightUnit = first.Unit;
                model.Quantity = first.Qty;
                model.Rate = first.Rate;
                model.MakingChargeType = first.MakingType;
                model.MakingCharge = first.MakingCharge;
                model.SubTotal = totalSub;
                model.MakingAmount = totalMaking;
                model.CGSTAmount = cgstAmt;
                model.SGSTAmount = sgstAmt;
                model.IGSTAmount = igstAmt;
                model.GSTAmount = totalTax;
                model.GrandTotal = totalTaxable + totalTax;
                model.GSTPercent = isIGST ? model.IGSTPercent : (model.CGSTPercent + model.SGSTPercent);
            }

            bool ok = _repo.UpdateSale(model);
            TempData[ok ? "Success" : "Error"] = ok
                ? $"Sale {model.SaleId} updated successfully!"
                : "Failed to update. Please try again.";
            return RedirectToAction("List");
        }

        // ── CREATE INVOICE ────────────────────────────
        public IActionResult CreateInvoice(int id)
        {
            if (!IsAdmin()) { TempData["Error"] = "Access denied. Only Admin can create invoices."; return RedirectToAction("Index", "Home"); }
            var (newId, message) = _repo.CreateInvoice(id);
            if (newId > 0)
                TempData["Success"] = $"Invoice created successfully! ({message})";
            else if (newId == -1)
                TempData["Error"] = "Invoice already exists for this sale.";
            else
                TempData["Error"] = message;
            return RedirectToAction("List");
        }

        // ── DELETE ────────────────────────────────────
        public IActionResult Delete(int id)
        {
            if (!IsAdmin()) { TempData["Error"] = "Access denied. Only Admin can delete sales."; return RedirectToAction("Index", "Home"); }
            _repo.DeleteSale(id);
            TempData["Success"] = "Sale deleted.";
            return RedirectToAction("List");
        }

        // ── Article parser ────────────────────────────
        private static List<SaleArticle> ParseArticles(string? json)
        {
            var list = new List<SaleArticle>();
            if (string.IsNullOrWhiteSpace(json)) return list;
            try
            {
                var jarr = System.Text.Json.JsonSerializer
                    .Deserialize<List<System.Text.Json.JsonElement>>(json);
                if (jarr == null) return list;
                foreach (var je in jarr)
                    list.Add(new SaleArticle
                    {
                        Desc = TryStr(je, "desc"),
                        HSN = TryStr(je, "hsn"),
                        MakingType = TryStr(je, "makingType", "None"),
                        MakingCharge = TryDec(je, "makingCharge"),
                        Unit = TryStr(je, "unit", "Grams"),
                        Qty = TryDec(je, "qty"),
                        Rate = TryDec(je, "rate"),
                        SubTotal = TryDec(je, "subTotal"),
                        MakingAmt = TryDec(je, "makingAmt"),
                        GstAmt = TryDec(je, "gstAmt"),
                        Total = TryDec(je, "total"),
                    });
            }
            catch { }
            return list;
        }

        private static string TryStr(System.Text.Json.JsonElement e, string k, string def = "")
            => e.TryGetProperty(k, out var v) ? v.GetString() ?? def : def;

        private static decimal TryDec(System.Text.Json.JsonElement e, string k)
            => e.TryGetProperty(k, out var v) ? v.GetDecimal() : 0m;
    }

    // ── SaleArticle DTO ───────────────────────────────
    internal class SaleArticle
    {
        public string Desc { get; set; } = "";
        public string HSN { get; set; } = "";
        public string MakingType { get; set; } = "None";
        public decimal MakingCharge { get; set; }
        public string Unit { get; set; } = "Grams";
        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal SubTotal { get; set; }
        public decimal MakingAmt { get; set; }
        public decimal GstAmt { get; set; }
        public decimal Total { get; set; }
    }

    // ════════════════════════════════════════════════
    // INVOICE (Sale Invoices — via stored procedures)
    // ════════════════════════════════════════════════
    [Authorize]
    public class InvoiceController : Controller
    {
        private readonly string _conn;
        private readonly GoldRepository _repo;
        private readonly IWebHostEnvironment _env;

        public InvoiceController(IConfiguration config, GoldRepository repo, IWebHostEnvironment env)
        {
            _repo = repo;
            _env = env;
            _conn = config.GetConnectionString("DefaultConnection")
                 ?? config.GetSection("ConnectionStrings")
                           .GetChildren()
                           .FirstOrDefault()?.Value
                 ?? throw new InvalidOperationException(
                        "No SQL connection string found in appsettings.json.");
        }

        // ── Reader helpers ────────────────────────────
        private static bool HasColumn(SqlDataReader r, string col)
        {
            for (int i = 0; i < r.FieldCount; i++)
                if (r.GetName(i).Equals(col, StringComparison.OrdinalIgnoreCase))
                    return true;
            return false;
        }

        private static string? Col(SqlDataReader r, string c) => HasColumn(r, c) && !r.IsDBNull(r.GetOrdinal(c)) ? r.GetString(c) : null;
        private static decimal ColDec(SqlDataReader r, string c, decimal d = 0) => HasColumn(r, c) && !r.IsDBNull(r.GetOrdinal(c)) ? r.GetDecimal(c) : d;
        private static DateTime? ColDt(SqlDataReader r, string c) => HasColumn(r, c) && !r.IsDBNull(r.GetOrdinal(c)) ? r.GetDateTime(c) : null;

        private InvoiceRecord MapReader(SqlDataReader r) => new InvoiceRecord
        {
            Id = r.GetInt32("Id"),
            InvoiceId = r.GetString("InvoiceId"),
            InvoiceDate = r.GetDateTime("InvoiceDate"),
            CreatedAt = r.GetDateTime("CreatedAt"),
            SaleId = Col(r, "SaleId") ?? "",

            CustomerName = Col(r, "CustomerName"),
            CustomerMobile = Col(r, "CustomerMobile"),
            CustomerAddress = Col(r, "CustomerAddress"),
            City = Col(r, "City"),
            State = Col(r, "State"),
            StateCode = Col(r, "StateCode"),
            PinCode = Col(r, "PinCode"),
            Email = Col(r, "Email"),
            GSTIN = Col(r, "GSTIN"),
            PAN = Col(r, "PAN"),
            PaymentMode = Col(r, "PaymentMode"),

            ItemDescription = Col(r, "ItemDescription"),
            WeightUnit = Col(r, "WeightUnit") ?? "Grams",
            Quantity = ColDec(r, "Quantity"),
            Rate = ColDec(r, "Rate"),
            MakingAmount = ColDec(r, "MakingAmount"),
            HSNCode = Col(r, "HSNCode") ?? "71081300",

            ArticlesJson = Col(r, "ArticlesJson"),

            // Tax mode — falls back to GST_SGST for old rows
            TaxMode = Col(r, "TaxMode") ?? "GST_SGST",

            // GST / CGST / SGST
            GSTPercent = ColDec(r, "GSTPercent", 1.5m),
            CGSTPercent = ColDec(r, "CGSTPercent", 0.75m),
            SGSTPercent = ColDec(r, "SGSTPercent", 0.75m),
            SubTotal = ColDec(r, "SubTotal"),
            GSTAmount = ColDec(r, "GSTAmount"),
            CGSTAmount = ColDec(r, "CGSTAmount"),
            SGSTAmount = ColDec(r, "SGSTAmount"),

            // IGST — falls back to 3% / 0 for old rows
            IGSTPercent = ColDec(r, "IGSTPercent", 3m),
            IGSTAmount = ColDec(r, "IGSTAmount", 0m),

            GrandTotal = ColDec(r, "GrandTotal"),
            Remarks = Col(r, "Remarks"),
            BranchName = Col(r, "BranchName"),
            CreatedByName = Col(r, "CreatedByName"),
        };

        private int? CurrentUserId()
        {
            var v = User.FindFirst("UserId")?.Value;
            return int.TryParse(v, out int id) ? id : null;
        }

        private int? CurrentBranchId()
        {
            var v = User.FindFirst("BranchId")?.Value;
            return int.TryParse(v, out int id) ? id : null;
        }

        private bool IsAdmin() =>
            User.IsInRole("Admin") ||
            User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value == "Admin";

        // ── LIST ─────────────────────────────────────
        public IActionResult Index(string? search)
        {
            if (!IsAdmin()) { TempData["Error"] = "Access denied. Only Admin can view invoices."; return RedirectToAction("Index", "Home"); }

            var list = new List<InvoiceRecord>();
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand("dbo.sp_G_Invoice_GetAll", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@BranchId", (object?)CurrentBranchId() ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Search", string.IsNullOrWhiteSpace(search) ? DBNull.Value : (object)search);
            con.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(MapReader(r));
            ViewBag.Search = search;
            return View(list);
        }

        // ── VIEW ─────────────────────────────────────
        public IActionResult View(int id)
        {
            if (!IsAdmin()) { TempData["Error"] = "Access denied. Only Admin can view invoices."; return RedirectToAction("Index", "Home"); }
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand("dbo.sp_G_Invoice_GetById", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Id", id);
            con.Open();
            using var r = cmd.ExecuteReader();
            if (!r.Read()) { TempData["Error"] = "Invoice not found."; return RedirectToAction("Index"); }
            var invoice = MapReader(r);

            ViewBag.LogoBase64 = TryLoadLogoBase64();
            return View(invoice);
        }

        private string? TryLoadLogoBase64()
        {
            try
            {
                // Prefer wwwroot/logos/logo.svg
                var webRoot = _env.WebRootPath;
                var candidate = Path.Combine(webRoot ?? string.Empty, "logos", "logo.svg");
                if (System.IO.File.Exists(candidate))
                {
                    var bytes = System.IO.File.ReadAllBytes(candidate);
                    return "data:image/svg+xml;base64," + Convert.ToBase64String(bytes);
                }

                // Fallback to project logos folder (as provided by user)
                var contentRoot = _env.ContentRootPath;
                var alt = Path.Combine(contentRoot ?? string.Empty, "logos", "logo.svg");
                if (System.IO.File.Exists(alt))
                {
                    var bytes = System.IO.File.ReadAllBytes(alt);
                    return "data:image/svg+xml;base64," + Convert.ToBase64String(bytes);
                }
            }
            catch { }
            return null;
        }

        // ── PRINT ────────────────────────────────────
        public IActionResult Print(int id)
        {
            if (!IsAdmin()) { TempData["Error"] = "Access denied. Only Admin can print invoices."; return RedirectToAction("Index", "Home"); }
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand("dbo.sp_G_Invoice_GetById", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Id", id);
            con.Open();
            using var r = cmd.ExecuteReader();
            if (!r.Read()) { TempData["Error"] = "Invoice not found."; return RedirectToAction("Index"); }
            var invoice = MapReader(r);

            ViewBag.LogoBase64 = TryLoadLogoBase64();
            return View(invoice);
        }

        // ── CREATE ───────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(int saleId)
        {
            if (!IsAdmin()) { TempData["Error"] = "Access denied. Only Admin can create invoices."; return RedirectToAction("Index", "Home"); }
            // Keeps the invoice in the same branch series as the sale (G-INV- / GB-INV-).
            string invoiceId = _repo.GetNextInvoiceIdForSale(saleId);

            using (var con = new SqlConnection(_conn))
            using (var cmd = new SqlCommand("dbo.sp_G_Invoice_Create", con) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@InvoiceId", invoiceId);
                cmd.Parameters.AddWithValue("@SaleId", saleId);
                cmd.Parameters.AddWithValue("@BranchId", (object?)CurrentBranchId() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedBy", (object?)CurrentUserId() ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Remarks", DBNull.Value);
                con.Open();
                using var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    int newId = r.GetInt32("NewId");
                    if (newId > 0)
                    {
                        TempData["Success"] = $"Invoice {invoiceId} created successfully.";
                        return RedirectToAction("Print", new { id = newId });
                    }
                    TempData["Error"] = r.IsDBNull(r.GetOrdinal("Message")) ? "Unknown error." : r.GetString("Message");
                }
            }
            return RedirectToAction("Index");
        }

        // ── DELETE ───────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (!IsAdmin()) { TempData["Error"] = "Access denied. Only Admin can delete invoices."; return RedirectToAction("Index", "Home"); }
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand("dbo.sp_G_Invoice_Delete", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@DeletedBy", (object?)CurrentUserId() ?? DBNull.Value);
            con.Open();
            int rows = (int)(cmd.ExecuteScalar() ?? 0);
            TempData[rows > 0 ? "Success" : "Error"] = rows > 0
                ? "Invoice deleted successfully."
                : "Invoice not found or already deleted.";
            return RedirectToAction("Index");
        }
    }

    // ════════════════════════════════════════════════
    // MESSAGE LOG
    // ════════════════════════════════════════════════
    [Authorize]
    public class MessageLogController : Controller
    {
        private readonly MessageService _msg;
        public MessageLogController(MessageService msg) => _msg = msg;

        private bool IsAdmin() =>
            User.IsInRole("Admin") ||
            User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value == "Admin";

        public IActionResult Index()
        {
            if (!IsAdmin()) { TempData["Error"] = "Access denied. Only Admin can view message logs."; return RedirectToAction("Index", "Home"); }
            return View(_msg.GetAllLogs());
        }
    }

    // ════════════════════════════════════════════════
    // USER MANAGEMENT
    // ════════════════════════════════════════════════
    [Authorize]
    public class UserController : Controller
    {
        private readonly GoldRepository _repo;
        public UserController(GoldRepository repo) => _repo = repo;

        public IActionResult Index()
        {
            if (!IsAdmin()) return Forbid();
            return View(_repo.GetAllUsers());
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAdmin()) return Forbid();
            return View(new CreateUserViewModel { Role = "Staff" });
        }

        [HttpPost]
        public IActionResult Create(CreateUserViewModel model)
        {
            if (!IsAdmin()) return Forbid();
            if (model.Password != model.ConfirmPassword)
            { ModelState.AddModelError("ConfirmPassword", "Passwords do not match."); return View(model); }
            if (model.Password.Length < 6)
            { ModelState.AddModelError("Password", "Password must be at least 6 characters."); return View(model); }

            var (userId, message) = _repo.CreateUser(model);
            if (userId > 0) { TempData["Success"] = $"User '{model.Username}' created successfully!"; return RedirectToAction("Index"); }
            if (userId == -1) ModelState.AddModelError("Username", "This username already exists. Choose another.");
            else TempData["Error"] = message;
            return View(model);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!IsAdmin()) return Forbid();
            var u = _repo.GetUserById(id);
            if (u == null) { TempData["Error"] = "User not found."; return RedirectToAction("Index"); }
            return View(u);
        }

        [HttpPost]
        public IActionResult Edit(GoldUser model)
        {
            if (!IsAdmin()) return Forbid();
            bool ok = _repo.UpdateUser(model);
            TempData[ok ? "Success" : "Error"] = ok
                ? $"User '{model.FullName}' updated successfully!"
                : "Failed to update user.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult ChangePassword(int? id)
        {
            int targetId;
            bool isAdmin = IsAdmin();
            if (id.HasValue && isAdmin) targetId = id.Value;
            else int.TryParse(User.FindFirst("UserId")?.Value, out targetId);

            var u = _repo.GetUserById(targetId);
            if (u == null) { TempData["Error"] = "User not found."; return RedirectToAction("Index"); }

            return View(new ChangePasswordViewModel
            {
                UserId = targetId,
                Username = u.Username,
                FullName = u.FullName,
                IsAdminReset = isAdmin && id.HasValue,
            });
        }

        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (model.NewPassword != model.ConfirmPassword)
            { ModelState.AddModelError("ConfirmPassword", "Passwords do not match."); return View(model); }
            if (model.NewPassword.Length < 6)
            { ModelState.AddModelError("NewPassword", "Password must be at least 6 characters."); return View(model); }

            var (success, message) = _repo.ChangePassword(
                model.UserId,
                model.IsAdminReset ? null : model.OldPassword,
                model.NewPassword);

            if (success)
            {
                TempData["Success"] = message;
                return IsAdmin() ? RedirectToAction("Index") : RedirectToAction("Index", "Home");
            }
            ModelState.AddModelError("OldPassword", message);
            return View(model);
        }

        public IActionResult Toggle(int id)
        {
            if (!IsAdmin()) return Forbid();
            _repo.ToggleUserActive(id);
            TempData["Success"] = "User status updated.";
            return RedirectToAction("Index");
        }

        private bool IsAdmin() =>
            User.IsInRole("Admin") ||
            User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value == "Admin";
    }

    // ════════════════════════════════════════════════
    // REPORT — Sale + Buy with CSV Export
    // ════════════════════════════════════════════════
    [Authorize]
    public class ReportController : Controller
    {
        private readonly GoldRepository _repo;
        public ReportController(GoldRepository repo) => _repo = repo;

        private bool IsAdmin() =>
            User.IsInRole("Admin") ||
            User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value == "Admin";

        public IActionResult Sale(DateTime? from, DateTime? to, string? search)
        {
            if (!IsAdmin()) { TempData["Error"] = "Access denied. Only Admin can view reports."; return RedirectToAction("Index", "Home"); }
            ViewBag.From = from?.ToString("yyyy-MM-dd");
            ViewBag.To = to?.ToString("yyyy-MM-dd");
            ViewBag.Search = search;
            return View(_repo.GetSaleReport(from, to, search));
        }

        public IActionResult ExportSaleCSV(DateTime? from, DateTime? to, string? search)
        {
            if (!IsAdmin()) { TempData["Error"] = "Access denied. Only Admin can export reports."; return RedirectToAction("Index", "Home"); }
            var list = _repo.GetSaleReport(from, to, search);
            var sb = new StringBuilder();
            sb.Append('\uFEFF');
            sb.AppendLine("Sale ID,Date,Customer Name,Mobile,Item,Quantity,Unit,Rate,Sub Total,Tax Mode,Tax Rates,Tax Amount,Grand Total");
            foreach (var s in list)
            {
                string taxMode = s.TaxMode == "IGST" ? "IGST" : "CGST+SGST";
                string taxRates = s.TaxMode == "IGST" ? $"{s.IGSTPercent}%" : $"CGST {s.CGSTPercent}% / SGST {s.SGSTPercent}%";
                sb.AppendLine(
                    $"{s.SaleId},{s.Date:dd-MM-yyyy},\"{s.CustomerName}\"," +
                    $"{s.Mobile},\"{s.ItemDescription}\"," +
                    $"{s.Quantity},{s.WeightUnit},{s.Rate}," +
                    $"{s.SubTotal},{taxMode},{taxRates},{s.GSTAmount},{s.GrandTotal}");
            }
            sb.AppendLine(
                $"TOTAL,,,,,,,,{list.Sum(s => s.SubTotal)},,,{list.Sum(s => s.GSTAmount)},{list.Sum(s => s.GrandTotal)}");

            return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv",
                $"SaleReport_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
        }

        public IActionResult Buy(DateTime? from, DateTime? to, string? item, string? search)
        {
            if (!IsAdmin()) { TempData["Error"] = "Access denied. Only Admin can view reports."; return RedirectToAction("Index", "Home"); }
            ViewBag.From = from?.ToString("yyyy-MM-dd");
            ViewBag.To = to?.ToString("yyyy-MM-dd");
            ViewBag.Item = item;
            ViewBag.Search = search;
            return View(_repo.GetBuyReport(from, to, item, search));
        }

        public IActionResult ExportBuyCSV(DateTime? from, DateTime? to, string? item, string? search)
        {
            if (!IsAdmin()) { TempData["Error"] = "Access denied. Only Admin can export reports."; return RedirectToAction("Index", "Home"); }
            var list = _repo.GetBuyReport(from, to, item, search);
            var sb = new StringBuilder();
            sb.Append('\uFEFF');
            sb.AppendLine("Record ID,Date,Full Name,Mobile,Item,Carat,Weight Unit,Net Weight (g),Rate,Total");

            foreach (var b in list)
            {
                var netWt = BuyRecordHelper.GetNetWeight(b);
                var rowTotal = BuyRecordHelper.GetGrandTotal(b);
                var rate = b.Rate > 0 ? b.Rate.ToString("N2") : "Multi";
                var carat = b.Carat ?? "—";

                if (!string.IsNullOrEmpty(b.ArticlesJson))
                {
                    try
                    {
                        var arts = System.Text.Json.JsonSerializer
                            .Deserialize<List<System.Text.Json.JsonElement>>(b.ArticlesJson);
                        if (arts != null && arts.Count > 1)
                            carat = "Multi";
                        else if (arts != null && arts.Count == 1)
                        {
                            try { carat = arts[0].GetProperty("karat").GetString() + "K"; } catch { }
                            try { rate = arts[0].GetProperty("rate").GetDecimal().ToString("N2"); } catch { }
                        }
                    }
                    catch { }
                }

                sb.AppendLine(
                    $"{b.RecordId},{b.Date:dd-MM-yyyy},\"{b.FullName}\"," +
                    $"{b.Mobile},{b.Item},{carat},{b.WeightUnit ?? "Grams"}," +
                    $"{netWt:N3},{rate},{rowTotal:N2}");
            }

            var totalNetWt = list.Sum(b => BuyRecordHelper.GetNetWeight(b));
            var totalGrand = list.Sum(b => BuyRecordHelper.GetGrandTotal(b));
            sb.AppendLine($"TOTAL,,,,,,,{totalNetWt:N3},,{totalGrand:N2}");

            return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv",
                $"BuyReport_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
        }
    }
}