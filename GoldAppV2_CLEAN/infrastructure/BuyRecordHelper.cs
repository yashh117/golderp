using System.Text.Json;

namespace GoldAppV2.Infrastructure
{
    public static class BuyRecordHelper
    {
        public static decimal GetNetWeight(GoldAppV2.Models.BuyRecord b)
        {
            if (b.QuantityInGrams > 0) return b.QuantityInGrams;
            return SumArticleField(b.ArticlesJson, "net", "netWeight", "net_weight", "NetWeight", "netWt");
        }

        public static decimal GetGrandTotal(GoldAppV2.Models.BuyRecord b)
        {
            if (b.Total > 0) return b.Total;
            return SumArticleField(b.ArticlesJson, "total", "grandTotal", "grand_total", "GrandTotal", "amount");
        }

        /// <summary>The values one purchase shows as a row in the Purchase List.</summary>
        public sealed record BuyRow(
            string Item,
            string Hsn,
            string Carat,
            decimal Weight,
            string Rate,
            decimal Total,
            int ArticleCount);

        /// <summary>
        /// Resolves a purchase into its displayed row. Both the Purchase List view and the
        /// Excel export use this, so the exported file always matches what is on screen.
        /// Multi-article records take their figures from ArticlesJson; older single-article
        /// records fall back to the flat columns.
        /// </summary>
        public static BuyRow GetRow(GoldAppV2.Models.BuyRecord b)
        {
            var item = b.Item ?? "Gold";
            var hsn = b.HSNCode ?? "—";
            var carat = b.Carat ?? "—";
            var weight = b.QuantityInGrams;
            var total = b.Total;
            var rate = b.Rate > 0 ? b.Rate.ToString("N2") : "—";
            var count = 0;

            JsonElement[]? arts = null;
            if (!string.IsNullOrEmpty(b.ArticlesJson))
            {
                try { arts = JsonSerializer.Deserialize<JsonElement[]>(b.ArticlesJson); }
                catch { }
            }

            if (arts is { Length: > 0 })
            {
                count = arts.Length;
                weight = arts.Sum(a => Num(a, "netWeight", "net"));
                total = arts.Sum(a => Num(a, "total"));

                if (arts.Length == 1)
                {
                    item = Str(arts[0], "item") ?? Str(arts[0], "itemType") ?? item;
                    carat = Str(arts[0], "karat") ?? carat;
                    hsn = Str(arts[0], "hsn") ?? hsn;
                    rate = Num(arts[0], "rate").ToString("N2");
                }
                else
                {
                    var types = arts
                        .Select(a => Str(a, "itemType") ?? Str(a, "item"))
                        .Where(t => !string.IsNullOrEmpty(t))
                        .Distinct()
                        .ToList();
                    if (types.Any()) item = string.Join("/", types!);
                    carat = "Multi";
                    hsn = "Multi";
                    rate = "Multi";
                }
            }

            return new BuyRow(item, hsn, carat, weight, rate, total, count);
        }

        private static string? Str(JsonElement a, string name) =>
            a.TryGetProperty(name, out var p) && p.ValueKind == JsonValueKind.String
                ? p.GetString()
                : null;

        private static decimal Num(JsonElement a, params string[] names)
        {
            foreach (var name in names)
            {
                if (a.TryGetProperty(name, out var p))
                {
                    // GetDecimal() throws on JS floats like 15203025.056700002.
                    try { return (decimal)p.GetDouble(); }
                    catch { }
                }
            }
            return 0m;
        }

        private static decimal SumArticleField(string? json, params string[] fieldNames)
        {
            if (string.IsNullOrEmpty(json)) return 0;
            try
            {
                var arts = JsonSerializer.Deserialize<List<JsonElement>>(json);
                if (arts == null) return 0;

                return arts.Sum(article =>
                {
                    foreach (var name in fieldNames)
                    {
                        if (article.TryGetProperty(name, out JsonElement prop))
                        {
                            // FIX: GetDecimal() throws on JS floats like 15203025.056700002
                            // because the double value cannot be exactly represented as decimal.
                            // GetDouble() handles all JS numeric values safely.
                            try { return (decimal)prop.GetDouble(); }
                            catch { }
                        }
                    }
                    return 0m;
                });
            }
            catch { return 0; }
        }
    }
}