using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.Json;
using GoldAppV2.Models;

namespace GoldAppV2.Infrastructure
{
    /// <summary>
    /// Sends WhatsApp + Email notifications and logs every attempt to G_MessageLog.
    /// Config lives in appsettings.json → MessageSettings section.
    /// </summary>
    public class MessageService
    {
        private readonly string _connStr;
        private readonly IConfiguration _cfg;

        public MessageService(string connectionString, IConfiguration cfg)
        {
            _connStr = connectionString;
            _cfg = cfg;
        }

        // ═══════════════════════════════════════════════════
        // INTERNAL ARTICLE DTO  (parsed from ArticlesJson)
        // ═══════════════════════════════════════════════════
        private sealed class MsgArticle
        {
            public string Desc { get; set; } = "";
            public string HSN { get; set; } = "";
            public string Unit { get; set; } = "Grams";
            public decimal Qty { get; set; }
            public decimal Rate { get; set; }
            public decimal SubTotal { get; set; }
            public decimal MakingAmt { get; set; }
            public decimal GstAmt { get; set; }
            public decimal Total { get; set; }
        }

        private static List<MsgArticle> ParseArticles(string? json)
        {
            var list = new List<MsgArticle>();
            if (string.IsNullOrWhiteSpace(json)) return list;
            try
            {
                var arr = JsonSerializer.Deserialize<List<JsonElement>>(json);
                if (arr == null) return list;
                foreach (var e in arr)
                    list.Add(new MsgArticle
                    {
                        Desc = Str(e, "desc"),
                        HSN = Str(e, "hsn"),
                        Unit = Str(e, "unit", "Grams"),
                        Qty = Dec(e, "qty"),
                        Rate = Dec(e, "rate"),
                        SubTotal = Dec(e, "subTotal"),
                        MakingAmt = Dec(e, "makingAmt"),
                        GstAmt = Dec(e, "gstAmt"),
                        Total = Dec(e, "total"),
                    });
            }
            catch { /* malformed JSON — fall back to single-item fields */ }
            return list;
        }

        private static string Str(JsonElement e, string k, string def = "")
            => e.TryGetProperty(k, out var v) ? v.GetString() ?? def : def;
        private static decimal Dec(JsonElement e, string k)
            => e.TryGetProperty(k, out var v) && v.TryGetDecimal(out var d) ? d : 0m;

        // ═══════════════════════════════════════════════════
        // MAIN ENTRY — called after a sale is saved
        // ═══════════════════════════════════════════════════
        public async Task SendSaleNotificationsAsync(SaleRecord sale, int dbSaleId, int? userId = null)
        {
            var articles = ParseArticles(sale.ArticlesJson);
            string waText = BuildSaleMessage(sale, articles);

            // 1 — WhatsApp (Twilio)
            if (!string.IsNullOrWhiteSpace(sale.Mobile))
            {
                var (ok, err) = await SendWhatsAppAsync(sale.Mobile, waText);
                LogMessage("SALE", dbSaleId, sale.SaleId, "WHATSAPP",
                           sale.Mobile, waText, ok ? "SENT" : "FAILED", err, userId);
            }

            // 2 — Email
            if (!string.IsNullOrWhiteSpace(sale.Email))
            {
                string subject = $"Sale Receipt {sale.SaleId} — Aurum Gold Traders";
                string html = BuildSaleEmailHtml(sale, articles);
                var (ok, err) = await SendEmailAsync(sale.Email, subject, html);
                LogMessage("SALE", dbSaleId, sale.SaleId, "EMAIL",
                           sale.Email, waText, ok ? "SENT" : "FAILED", err, userId);
            }
        }

        // ═══════════════════════════════════════════════════
        // WHATSAPP MESSAGE
        // ═══════════════════════════════════════════════════
        private static string BuildSaleMessage(SaleRecord s, List<MsgArticle> articles)
        {
            bool isIGST = s.TaxMode == "IGST";
            var sb = new StringBuilder();

            sb.AppendLine("🏅 *AURUM GOLD TRADERS*");
            sb.AppendLine("Shop 12, Demo Plaza, Sector 14, Gurugram");
            sb.AppendLine("GSTIN: 06ABCDE1234F1Z5");
            sb.AppendLine("━━━━━━━━━━━━━━━━━━━━━━");
            sb.AppendLine($"📄 *Receipt: {s.SaleId}*");
            sb.AppendLine($"📅 {s.Date:dd/MM/yyyy}  {DateTime.Now:hh:mm tt}");
            sb.AppendLine("━━━━━━━━━━━━━━━━━━━━━━");
            sb.AppendLine($"👤 {s.CustomerName}");
            sb.AppendLine($"📞 {s.Mobile}");

            // Location line — only if we have something to show
            var locParts = new[] { s.City, s.State }.Where(x => !string.IsNullOrWhiteSpace(x));
            if (locParts.Any())
                sb.AppendLine($"📍 {string.Join(", ", locParts)}");

            sb.AppendLine("━━━━━━━━━━━━━━━━━━━━━━");

            // Articles
            if (articles.Count > 0)
            {
                sb.AppendLine($"🛍 *Items ({articles.Count})*");
                for (int i = 0; i < articles.Count; i++)
                {
                    var a = articles[i];
                    sb.AppendLine($"  *{i + 1}. {a.Desc}*");
                    sb.AppendLine($"     {a.Qty} {a.Unit} × ₹{a.Rate:N2} = ₹{a.SubTotal:N2}");
                    if (a.MakingAmt > 0)
                        sb.AppendLine($"     Making: ₹{a.MakingAmt:N2}");
                }
            }
            else
            {
                // Fallback for older records without ArticlesJson
                sb.AppendLine($"🛍 {s.ItemDescription}");
                sb.AppendLine($"   {s.Quantity} {s.WeightUnit} × ₹{s.Rate:N2}");
                if (s.MakingAmount > 0)
                    sb.AppendLine($"   Making: ₹{s.MakingAmount:N2}");
            }

            sb.AppendLine("━━━━━━━━━━━━━━━━━━━━━━");
            sb.AppendLine($"Sub Total : ₹{s.SubTotal:N2}");

            if (s.MakingAmount > 0 && articles.Count == 0)   // avoid double-counting if already per-row
                sb.AppendLine($"Making    : ₹{s.MakingAmount:N2}");

            if (isIGST)
                sb.AppendLine($"IGST ({s.IGSTPercent}%): ₹{s.IGSTAmount:N2}");
            else
            {
                sb.AppendLine($"CGST ({s.CGSTPercent}%): ₹{s.CGSTAmount:N2}");
                sb.AppendLine($"SGST ({s.SGSTPercent}%): ₹{s.SGSTAmount:N2}");
            }

            sb.AppendLine($"💰 *Grand Total: ₹{s.GrandTotal:N2}*");
            if (!string.IsNullOrWhiteSpace(s.PaymentMode))
                sb.AppendLine($"💳 {s.PaymentMode}");
            sb.AppendLine("━━━━━━━━━━━━━━━━━━━━━━");
            sb.AppendLine("Thank you for your business! 🙏");
            return sb.ToString();
        }

        // ═══════════════════════════════════════════════════
        // EMAIL HTML  (mobile-first, table-based)
        // ═══════════════════════════════════════════════════
        private static string BuildSaleEmailHtml(SaleRecord s, List<MsgArticle> articles)
        {
            bool isIGST = s.TaxMode == "IGST";
            bool hasMaking = articles.Any(a => a.MakingAmt > 0) || (articles.Count == 0 && s.MakingAmount > 0);
            int dataCols = hasMaking ? 4 : 3;   // desc + qty + rate [+ making] + amount
            int totalCols = dataCols + 1;

            // ── Item rows ──────────────────────────────────
            var rowsSb = new StringBuilder();
            if (articles.Count > 0)
            {
                foreach (var a in articles)
                {
                    string makingCell = hasMaking
                        ? (a.MakingAmt > 0
                            ? $"<td style='padding:9px 12px;border-bottom:1px solid #f0f0f0;text-align:right;font-size:13px;white-space:nowrap'>₹{a.MakingAmt:N2}</td>"
                            : $"<td style='padding:9px 12px;border-bottom:1px solid #f0f0f0;text-align:right;font-size:13px;color:#bbb'>—</td>")
                        : "";

                    rowsSb.Append($@"
<tr>
  <td style='padding:9px 12px;border-bottom:1px solid #f0f0f0;font-size:13px'>
    {a.Desc}
    {(string.IsNullOrWhiteSpace(a.HSN) ? "" : $"<br><span style='font-size:11px;color:#bbb'>HSN {a.HSN}</span>")}
  </td>
  <td style='padding:9px 12px;border-bottom:1px solid #f0f0f0;text-align:center;font-size:13px;white-space:nowrap'>{a.Qty} {a.Unit}</td>
  <td style='padding:9px 12px;border-bottom:1px solid #f0f0f0;text-align:right;font-size:13px;white-space:nowrap'>₹{a.Rate:N2}</td>
  {makingCell}
  <td style='padding:9px 12px;border-bottom:1px solid #f0f0f0;text-align:right;font-size:13px;font-weight:bold;white-space:nowrap'>₹{a.SubTotal:N2}</td>
</tr>");
                }
            }
            else
            {
                // Single-item fallback
                string makingCell = hasMaking
                    ? $"<td style='padding:9px 12px;border-bottom:1px solid #f0f0f0;text-align:right;font-size:13px;white-space:nowrap'>₹{s.MakingAmount:N2}</td>"
                    : "";
                rowsSb.Append($@"
<tr>
  <td style='padding:9px 12px;border-bottom:1px solid #f0f0f0;font-size:13px'>{s.ItemDescription}</td>
  <td style='padding:9px 12px;border-bottom:1px solid #f0f0f0;text-align:center;font-size:13px;white-space:nowrap'>{s.Quantity} {s.WeightUnit}</td>
  <td style='padding:9px 12px;border-bottom:1px solid #f0f0f0;text-align:right;font-size:13px;white-space:nowrap'>₹{s.Rate:N2}</td>
  {makingCell}
  <td style='padding:9px 12px;border-bottom:1px solid #f0f0f0;text-align:right;font-size:13px;font-weight:bold;white-space:nowrap'>₹{s.SubTotal:N2}</td>
</tr>");
            }

            // ── Tax rows ───────────────────────────────────
            string taxRows = isIGST
                ? $@"<tr>
  <td colspan='{dataCols}' style='padding:7px 12px;text-align:right;font-size:13px;color:#777'>IGST ({s.IGSTPercent}%)</td>
  <td style='padding:7px 12px;text-align:right;font-size:13px;white-space:nowrap'>₹{s.IGSTAmount:N2}</td>
</tr>"
                : $@"<tr>
  <td colspan='{dataCols}' style='padding:7px 12px;text-align:right;font-size:13px;color:#777'>CGST ({s.CGSTPercent}%)</td>
  <td style='padding:7px 12px;text-align:right;font-size:13px;white-space:nowrap'>₹{s.CGSTAmount:N2}</td>
</tr>
<tr>
  <td colspan='{dataCols}' style='padding:7px 12px;text-align:right;font-size:13px;color:#777'>SGST ({s.SGSTPercent}%)</td>
  <td style='padding:7px 12px;text-align:right;font-size:13px;white-space:nowrap'>₹{s.SGSTAmount:N2}</td>
</tr>";

            // ── Making-charges summary row (single-item fallback only) ──
            string makingSummaryRow = (hasMaking && articles.Count == 0)
                ? $@"<tr>
  <td colspan='{dataCols}' style='padding:7px 12px;text-align:right;font-size:13px;color:#777'>Making Charges</td>
  <td style='padding:7px 12px;text-align:right;font-size:13px;white-space:nowrap'>₹{s.MakingAmount:N2}</td>
</tr>"
                : "";

            // ── Optional table header for making column ────
            string makingTh = hasMaking
                ? "<th style='padding:9px 12px;text-align:right;font-size:11px;font-weight:bold;color:#888;text-transform:uppercase;letter-spacing:.5px'>Making</th>"
                : "";

            // ── Customer optional rows ─────────────────────
            string address = string.Join(", ",
                new[] { s.Address, s.City, s.State, s.PinCode }
                    .Where(x => !string.IsNullOrWhiteSpace(x)));

            string addrRow = !string.IsNullOrWhiteSpace(address)
                ? $"<tr><td style='padding:4px 0;color:#999;font-size:13px'>Address</td><td style='padding:4px 0;font-size:13px'>{address}</td></tr>"
                : "";
            string stateRow = !string.IsNullOrWhiteSpace(s.State) && string.IsNullOrWhiteSpace(s.Address)
                ? $"<tr><td style='padding:4px 0;color:#999;font-size:13px'>State</td><td style='padding:4px 0;font-size:13px'>{s.State}{(string.IsNullOrWhiteSpace(s.StateCode) ? "" : $" ({s.StateCode})")}</td></tr>"
                : "";
            string gstinRow = !string.IsNullOrWhiteSpace(s.GSTIN)
                ? $"<tr><td style='padding:4px 0;color:#999;font-size:13px'>GSTIN</td><td style='padding:4px 0;font-size:13px'>{s.GSTIN}</td></tr>"
                : "";
            string panRow = !string.IsNullOrWhiteSpace(s.PAN)
                ? $"<tr><td style='padding:4px 0;color:#999;font-size:13px'>PAN</td><td style='padding:4px 0;font-size:13px'>{s.PAN}</td></tr>"
                : "";
            string remarksSection = !string.IsNullOrWhiteSpace(s.Remarks)
                ? $@"<tr><td style='padding:10px 24px'>
  <p style='margin:0;font-size:13px;color:#999;font-style:italic'>Remarks: {s.Remarks}</p>
</td></tr>"
                : "";

            return $@"<!DOCTYPE html>
<html>
<head>
  <meta charset='utf-8'/>
  <meta name='viewport' content='width=device-width,initial-scale=1'/>
</head>
<body style='margin:0;padding:0;background:#f2f2f2;font-family:Arial,Helvetica,sans-serif;-webkit-text-size-adjust:100%'>

<table width='100%' cellpadding='0' cellspacing='0' style='background:#f2f2f2;padding:16px 0'>
<tr><td align='center'>

<table width='100%' cellpadding='0' cellspacing='0'
       style='max-width:540px;background:#ffffff;border-radius:8px;overflow:hidden;border:1px solid #e0e0e0'>

  <!-- Header -->
  <tr><td style='background:#1a1a2e;padding:20px 24px;text-align:center'>
    <p style='margin:0;font-size:18px;font-weight:bold;color:#c8960c'>AURUM GOLD TRADERS</p>
    <p style='margin:5px 0 0;font-size:11px;color:#888'>Shop 12, Demo Plaza, MG Road, Sector 14, Gurugram 122001</p>
  </td></tr>

  <!-- Sale ID strip -->
  <tr><td style='background:#c8960c;padding:8px 24px;text-align:center'>
    <p style='margin:0;font-size:13px;font-weight:bold;color:#fff;letter-spacing:.5px'>SALE RECEIPT — {s.SaleId}</p>
  </td></tr>

  <!-- Date & Payment -->
  <tr><td style='padding:14px 24px 0'>
    <table width='100%' cellpadding='0' cellspacing='0'>
      <tr>
        <td style='font-size:13px;color:#999'>Date &amp; Time</td>
        <td style='font-size:13px;text-align:right;font-weight:bold'>{s.Date:dd MMM yyyy} &nbsp; {DateTime.Now:hh:mm tt}</td>
      </tr>
      {(!string.IsNullOrWhiteSpace(s.PaymentMode) ? $@"<tr>
        <td style='font-size:13px;color:#999;padding-top:5px'>Payment</td>
        <td style='font-size:13px;text-align:right;padding-top:5px'>{s.PaymentMode}</td>
      </tr>" : "")}
    </table>
  </td></tr>

  <!-- Divider -->
  <tr><td style='padding:12px 24px'><div style='height:1px;background:#f0f0f0'></div></td></tr>

  <!-- Customer -->
  <tr><td style='padding:0 24px 14px'>
    <p style='margin:0 0 8px;font-size:11px;font-weight:bold;text-transform:uppercase;letter-spacing:.5px;color:#c8960c'>Customer</p>
    <table width='100%' cellpadding='0' cellspacing='0'>
      <tr>
        <td style='padding:4px 0;color:#999;font-size:13px;width:38%'>Name</td>
        <td style='padding:4px 0;font-size:13px;font-weight:bold'>{s.CustomerName}</td>
      </tr>
      <tr>
        <td style='padding:4px 0;color:#999;font-size:13px'>Mobile</td>
        <td style='padding:4px 0;font-size:13px'>{s.Mobile}</td>
      </tr>
      {addrRow}{stateRow}{gstinRow}{panRow}
    </table>
  </td></tr>

  <!-- Items table -->
  <tr><td style='padding:0 0 0 0'>
    <p style='margin:0 0 8px 24px;font-size:11px;font-weight:bold;text-transform:uppercase;letter-spacing:.5px;color:#c8960c'>Items</p>
    <table width='100%' cellpadding='0' cellspacing='0'>

      <!-- Column headers -->
      <tr style='background:#f8f5ec'>
        <th style='padding:9px 12px;text-align:left;font-size:11px;font-weight:bold;color:#888;text-transform:uppercase;letter-spacing:.5px'>Description</th>
        <th style='padding:9px 12px;text-align:center;font-size:11px;font-weight:bold;color:#888;text-transform:uppercase;letter-spacing:.5px'>Qty</th>
        <th style='padding:9px 12px;text-align:right;font-size:11px;font-weight:bold;color:#888;text-transform:uppercase;letter-spacing:.5px'>Rate</th>
        {makingTh}
        <th style='padding:9px 12px;text-align:right;font-size:11px;font-weight:bold;color:#888;text-transform:uppercase;letter-spacing:.5px'>Amount</th>
      </tr>

      {rowsSb}

      <!-- Sub Total -->
      <tr style='background:#fafafa'>
        <td colspan='{dataCols}' style='padding:9px 12px;text-align:right;font-size:13px;color:#555'>Sub Total</td>
        <td style='padding:9px 12px;text-align:right;font-size:13px;white-space:nowrap'>₹{s.SubTotal:N2}</td>
      </tr>

      {makingSummaryRow}
      {taxRows}

      <!-- Grand Total -->
      <tr style='background:#c8960c'>
        <td colspan='{dataCols}' style='padding:13px 12px;font-size:15px;font-weight:bold;color:#fff'>Grand Total</td>
        <td style='padding:13px 12px;text-align:right;font-size:16px;font-weight:bold;color:#fff;white-space:nowrap'>₹{s.GrandTotal:N2}</td>
      </tr>

    </table>
  </td></tr>

  {remarksSection}

  <!-- Footer -->
  <tr><td style='background:#1a1a2e;padding:14px 24px;text-align:center;margin-top:4px'>
    <p style='margin:0;font-size:13px;color:#c8960c'>Thank you for your business!</p>
    <p style='margin:6px 0 0;font-size:11px;color:#666'>
      GSTIN: 06ABCDE1234F1Z5 &nbsp;|&nbsp; PAN: ABCDE1234F<br>
      Subject to Haryana Jurisdiction
    </p>
  </td></tr>

</table>
</td></tr>
</table>
</body>
</html>";
        }

        // ═══════════════════════════════════════════════════
        // SEND WHATSAPP via Twilio
        // ═══════════════════════════════════════════════════
        private async Task<(bool ok, string? error)> SendWhatsAppAsync(string mobile, string message)
        {
            try
            {
                var accountSid = _cfg["MessageSettings:Twilio:AccountSid"];
                var authToken = _cfg["MessageSettings:Twilio:AuthToken"];
                var fromNumber = _cfg["MessageSettings:Twilio:WhatsAppFrom"];

                if (string.IsNullOrWhiteSpace(accountSid) || accountSid == "YOUR_TWILIO_ACCOUNT_SID")
                    return (false, "Twilio not configured.");

                string to = mobile.StartsWith("+") ? mobile : "+91" + mobile.TrimStart('0');

                using var client = new HttpClient();
                var creds = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{accountSid}:{authToken}"));
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", creds);

                var body = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string,string>("From", fromNumber!),
                    new KeyValuePair<string,string>("To",   $"whatsapp:{to}"),
                    new KeyValuePair<string,string>("Body", message)
                });

                var resp = await client.PostAsync(
                    $"https://api.twilio.com/2010-04-01/Accounts/{accountSid}/Messages.json", body);

                return resp.IsSuccessStatusCode
                    ? (true, null)
                    : (false, await resp.Content.ReadAsStringAsync());
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        // ═══════════════════════════════════════════════════
        // SEND EMAIL via SMTP
        // ═══════════════════════════════════════════════════
        private async Task<(bool ok, string? error)> SendEmailAsync(
            string toEmail, string subject, string htmlBody)
        {
            try
            {
                var host = _cfg["MessageSettings:Email:SmtpHost"];
                var port = int.Parse(_cfg["MessageSettings:Email:SmtpPort"] ?? "587");
                var user = _cfg["MessageSettings:Email:Username"];
                var pass = _cfg["MessageSettings:Email:Password"];
                var fromName = _cfg["MessageSettings:Email:FromName"] ?? "Aurum Gold Traders";

                if (string.IsNullOrWhiteSpace(host) ||
                    (host == "smtp.gmail.com" && string.IsNullOrWhiteSpace(user)) ||
                    pass == "YOUR_APP_PASSWORD")
                    return (false, "Email SMTP not configured.");

                using var smtp = new SmtpClient(host, port)
                {
                    Credentials = new NetworkCredential(user, pass),
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network
                };
                var mail = new MailMessage
                {
                    From = new MailAddress(user!, fromName),
                    Subject = subject,
                    Body = htmlBody,
                    IsBodyHtml = true
                };
                mail.To.Add(toEmail);
                await smtp.SendMailAsync(mail);
                return (true, null);
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        // ═══════════════════════════════════════════════════
        // LOG TO G_MessageLog
        // ═══════════════════════════════════════════════════
        protected virtual void LogMessage(string refType, int refId, string refNo,
            string msgType, string recipient, string body,
            string status, string? error, int? userId)
        {
            try
            {
                using var conn = new SqlConnection(_connStr);
                using var cmd = new SqlCommand("sp_G_MessageLog_Insert", conn)
                { CommandType = CommandType.StoredProcedure, CommandTimeout = 30 };

                cmd.Parameters.Add(new SqlParameter("@RefType", SqlDbType.NVarChar, 10) { Value = refType });
                cmd.Parameters.Add(new SqlParameter("@RefId", SqlDbType.Int) { Value = refId });
                cmd.Parameters.Add(new SqlParameter("@RefNo", SqlDbType.NVarChar, 20) { Value = refNo });
                cmd.Parameters.Add(new SqlParameter("@MessageType", SqlDbType.NVarChar, 20) { Value = msgType });
                cmd.Parameters.Add(new SqlParameter("@Recipient", SqlDbType.NVarChar, 200) { Value = recipient });
                cmd.Parameters.Add(new SqlParameter("@MessageBody", SqlDbType.NVarChar, -1) { Value = body });
                cmd.Parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 20) { Value = status });
                cmd.Parameters.Add(new SqlParameter("@ErrorMessage", SqlDbType.NVarChar, 500)
                { Value = string.IsNullOrEmpty(error) ? (object)DBNull.Value : error });
                cmd.Parameters.Add(new SqlParameter("@SentAt", SqlDbType.DateTime)
                { Value = status == "SENT" ? (object)DateTime.Now : DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@CreatedBy", SqlDbType.Int)
                { Value = userId.HasValue ? (object)userId.Value : DBNull.Value });

                conn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[MessageLog] DB error: {ex.Message}");
            }
        }

        // ═══════════════════════════════════════════════════
        // GET ALL LOGS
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
                {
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
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            return list;
        }
    }
}