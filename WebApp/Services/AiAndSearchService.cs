using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace QLBanDienThoaiWeb.Services;

/// <summary>
/// Cài đặt 3 thuật toán tìm kiếm sản phẩm trên Website kết hợp Trí tuệ nhân tạo (AI Chatbot & AI Compare):
/// 1. XPath DOM Search (Truy vấn trực tiếp biểu thức XPath trên cây DienThoai.xml)
/// 2. Fuzzy Levenshtein Edit-Distance Search (Chống gõ sai chính tả tiếng Việt & tên máy: "ipone 16", "samung s24"...)
/// 3. TF-IDF & Multi-Attribute Weighted Scoring (Xếp hạng độ tương đồng ngữ nghĩa + trọng số Bán chạy)
/// </summary>
public class AiAndSearchService
{
    private const string ViUpper = "ABCDEFGHIJKLMNOPQRSTUVWXYZÀÁẢÃẠĂẰẮẲẴẶÂẦẤẨẪẬĐÈÉẺẼẸÊỀẾỂỄỆÌÍỈĨỊÒÓỎÕỌÔỒỐỔỖỘƠỜỚỞỠỢÙÚỦŨỤƯỪỨỬỮỰỲÝỶỸỴ";
    private const string ViLower = "abcdefghijklmnopqrstuvwxyzàáảãạăằắẳẵặâầấẩẫậđèéẻẽẹêềếểễệìíỉĩịòóỏõọôồốổỗộơờớởỡợùúủũụưừứửữựỳýỷỹỵ";

    private readonly XmlDataService _xml;

    public AiAndSearchService(XmlDataService xml)
    {
        _xml = xml;
    }

    public static string RemoveDiacritics(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return "";
        string norm = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (char c in norm)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC).Replace('đ', 'd').Replace('Đ', 'D').ToLowerInvariant();
    }

    public static int LevenshteinDistance(string s, string t)
    {
        if (string.IsNullOrEmpty(s)) return t?.Length ?? 0;
        if (string.IsNullOrEmpty(t)) return s.Length;
        int n = s.Length, m = t.Length;
        int[,] d = new int[n + 1, m + 1];
        for (int i = 0; i <= n; i++) d[i, 0] = i;
        for (int j = 0; j <= m; j++) d[0, j] = j;

        for (int i = 1; i <= n; i++)
        {
            for (int j = 1; j <= m; j++)
            {
                int cost = s[i - 1] == t[j - 1] ? 0 : 1;
                d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + cost);
            }
        }
        return d[n, m];
    }

    public object SearchProducts(string query, string algorithm, string brand = "", string filterMode = "all", long maxPrice = 0)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var allPhones = _xml.LoadRecords("DienThoai.xml", "DienThoai");
        string algoUsed = string.IsNullOrWhiteSpace(algorithm) ? "hybrid_ai" : algorithm.ToLowerInvariant();
        string xpathGenerated = "/NewDataSet/DienThoai";

        // Base filtering by brand, status, best-seller, and maxPrice
        IEnumerable<Dictionary<string, string>> pool = allPhones;
        var xpathConds = new List<string>();

        if (!string.IsNullOrWhiteSpace(brand) && brand != "all")
        {
            pool = pool.Where(p => string.Equals(p.GetValueOrDefault("HangSX"), brand, StringComparison.OrdinalIgnoreCase)
                                || string.Equals(p.GetValueOrDefault("MaDM"), brand, StringComparison.OrdinalIgnoreCase));
            xpathConds.Add($"(HangSX='{XmlDataService.Esc(brand)}' or MaDM='{XmlDataService.Esc(brand)}')");
        }
        if (filterMode == "banchay")
        {
            pool = pool.Where(p => p.GetValueOrDefault("BanChay") == "Có");
            xpathConds.Add("BanChay='Có'");
        }
        else if (filterMode == "dangban")
        {
            pool = pool.Where(p => p.GetValueOrDefault("TrangThai") == "Đang bán" && int.TryParse(p.GetValueOrDefault("SoLuong"), out int sl) && sl > 0);
            xpathConds.Add("TrangThai='Đang bán' and number(SoLuong) > 0");
        }
        if (maxPrice > 0)
        {
            pool = pool.Where(p => long.TryParse(p.GetValueOrDefault("DonGia"), out long g) && g <= maxPrice);
            xpathConds.Add($"number(DonGia) <= {maxPrice}");
        }

        var candidates = pool.ToList();
        var scoredResults = new List<object>();

        if (string.IsNullOrWhiteSpace(query))
        {
            if (xpathConds.Count > 0)
                xpathGenerated += "[" + string.Join(" and ", xpathConds) + "]";

            foreach (var p in candidates.OrderByDescending(x => int.TryParse(x.GetValueOrDefault("DaBan"), out int db) ? db : 0))
            {
                scoredResults.Add(new { product = p, score = 100.0, matchNote = "Hiển thị theo danh mục XML" });
            }
        }
        else
        {
            string cleanQ = query.Trim().Replace("'", "");
            string qNorm = RemoveDiacritics(cleanQ);
            string[] qTokens = qNorm.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (algoUsed == "xpath")
            {
                string kwLow = cleanQ.ToLowerInvariant();
                xpathConds.Add($"(contains(translate(TenDT,'{ViUpper}','{ViLower}'),'{kwLow}') or contains(translate(HangSX,'{ViUpper}','{ViLower}'),'{kwLow}') or contains(translate(ChipXuLy,'{ViUpper}','{ViLower}'),'{kwLow}'))");
                xpathGenerated = "/NewDataSet/DienThoai[" + string.Join(" and ", xpathConds) + "]";

                var xpathMatches = _xml.QueryXPath("DienThoai.xml", xpathGenerated);
                foreach (var p in xpathMatches)
                {
                    scoredResults.Add(new { product = p, score = 100.0, matchNote = "Khớp trực tiếp biểu thức XPath 1.0 DOM" });
                }
            }
            else if (algoUsed == "fuzzy")
            {
                xpathGenerated = $"FuzzyLevenshtein(/NewDataSet/DienThoai, '{cleanQ}', maxDist<=2)";
                foreach (var p in candidates)
                {
                    string target = RemoveDiacritics($"{p.GetValueOrDefault("TenDT")} {p.GetValueOrDefault("HangSX")} {p.GetValueOrDefault("ChipXuLy")} {p.GetValueOrDefault("MauSac")}");
                    string[] tTokens = target.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                    double totalSim = 0;
                    int matchedWords = 0;
                    foreach (var qt in qTokens)
                    {
                        if (target.Contains(qt))
                        {
                            totalSim += 1.0;
                            matchedWords++;
                            continue;
                        }
                        int bestDist = tTokens.Select(tt => LevenshteinDistance(qt, tt)).DefaultIfEmpty(99).Min();
                        int threshold = qt.Length >= 5 ? 2 : 1;
                        if (bestDist <= threshold)
                        {
                            totalSim += Math.Max(0.45, 1.0 - (double)bestDist / Math.Max(qt.Length, 3));
                            matchedWords++;
                        }
                    }

                    if (matchedWords > 0)
                    {
                        double pct = Math.Round((totalSim / qTokens.Length) * 100.0, 1);
                        if (pct >= 45)
                        {
                            scoredResults.Add(new
                            {
                                product = p,
                                score = pct,
                                matchNote = $"Fuzzy Levenshtein (khớp {matchedWords}/{qTokens.Length} từ khóa, chịu lỗi chính tả)"
                            });
                        }
                    }
                }
                scoredResults = scoredResults.OrderByDescending(x => ((dynamic)x).score).ToList();
            }
            else // "tfidf" / "hybrid_ai" (TF-IDF + Multi-field Weighted + Popularity Ranking)
            {
                xpathGenerated = $"HybridAI_TFIDF(/NewDataSet/DienThoai, tokens=[{string.Join(",", qTokens)}])";
                int N = Math.Max(1, allPhones.Count);

                // Compute IDF for each token across XML corpus
                var idf = new Dictionary<string, double>();
                foreach (var qt in qTokens)
                {
                    int df = allPhones.Count(p =>
                        RemoveDiacritics($"{p.GetValueOrDefault("TenDT")} {p.GetValueOrDefault("HangSX")} {p.GetValueOrDefault("ChipXuLy")} {p.GetValueOrDefault("Camera")} {p.GetValueOrDefault("MoTa")}")
                        .Contains(qt));
                    idf[qt] = Math.Log(1.0 + (double)N / (1 + df)) + 1.0;
                }

                // Detect budget intent inside search query (e.g. "duoi 20 trieu", "15tr")
                long? budgetInSearch = ExtractBudgetVnd(qNorm);

                foreach (var p in candidates)
                {
                    string nameN = RemoveDiacritics(p.GetValueOrDefault("TenDT"));
                    string brandN = RemoveDiacritics(p.GetValueOrDefault("HangSX"));
                    string specsN = RemoveDiacritics($"{p.GetValueOrDefault("ChipXuLy")} {p.GetValueOrDefault("RAM")} {p.GetValueOrDefault("BoNho")} {p.GetValueOrDefault("Camera")} {p.GetValueOrDefault("Pin")}");
                    string descN = RemoveDiacritics(p.GetValueOrDefault("MoTa"));

                    double rawScore = 0;
                    var reasons = new List<string>();

                    foreach (var qt in qTokens)
                    {
                        double w = idf[qt];
                        if (nameN.Contains(qt)) { rawScore += 4.0 * w; reasons.Add($"Tên '{qt}'"); }
                        else if (brandN.Contains(qt)) { rawScore += 3.2 * w; reasons.Add($"Hãng '{qt}'"); }
                        else if (specsN.Contains(qt)) { rawScore += 2.5 * w; reasons.Add($"Cấu hình '{qt}'"); }
                        else if (descN.Contains(qt)) { rawScore += 1.5 * w; reasons.Add($"Mô tả '{qt}'"); }
                        else
                        {
                            // Fallback fuzzy check inside Hybrid AI
                            var nameWords = nameN.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            int minD = nameWords.Select(nw => LevenshteinDistance(qt, nw)).DefaultIfEmpty(99).Min();
                            if (qt.Length >= 4 && minD <= 2)
                            {
                                rawScore += 2.2 * w;
                                reasons.Add($"Sửa lỗi chính tả '{qt}'");
                            }
                        }
                    }

                    long.TryParse(p.GetValueOrDefault("DonGia"), out long price);
                    if (budgetInSearch.HasValue && price <= budgetInSearch.Value)
                    {
                        rawScore += 3.5;
                        reasons.Add($"Trong tầm giá <={budgetInSearch.Value / 1_000_000}tr");
                    }

                    if (rawScore > 0)
                    {
                        int.TryParse(p.GetValueOrDefault("DaBan"), out int sold);
                        double popBonus = Math.Min(8.0, sold / 25.0);
                        double finalScore = Math.Min(99.9, Math.Round(rawScore * 9.5 + popBonus, 1));
                        scoredResults.Add(new
                        {
                            product = p,
                            score = finalScore,
                            matchNote = $"AI TF-IDF Score: {finalScore}pt ({string.Join(", ", reasons.Distinct().Take(3))})"
                        });
                    }
                }
                scoredResults = scoredResults.OrderByDescending(x => ((dynamic)x).score).ToList();
            }
        }

        sw.Stop();
        return new
        {
            algorithm = algoUsed,
            xpathExpression = xpathGenerated,
            elapsedMs = Math.Round(sw.Elapsed.TotalMilliseconds, 2),
            totalMatches = scoredResults.Count,
            items = scoredResults
        };
    }

    private static long? ExtractBudgetVnd(string qNorm)
    {
        var m = Regex.Match(qNorm, @"(\d{1,2})\s*(trieu|tr|cu|m)\b");
        if (m.Success && int.TryParse(m.Groups[1].Value, out int tr))
            return tr * 1_000_000L;
        return null;
    }

    // AI Chatbot Advisor: Natural Language Vietnamese Understanding over XML Knowledge Base
    public object AskAiChatbot(string userMessage, string customerName = "Khách trực tuyến")
    {
        var phones = _xml.LoadRecords("DienThoai.xml", "DienThoai");
        var orders = _xml.LoadRecords("DonHang.xml", "DonHang");
        string qNorm = RemoveDiacritics(userMessage);

        // 1. Check if user asks to look up an order (e.g., "DH003", "don hang")
        var orderMatch = Regex.Match(userMessage.ToUpperInvariant(), @"DH\d{3}");
        if (orderMatch.Success)
        {
            string maDh = orderMatch.Value;
            var ord = orders.FirstOrDefault(o => string.Equals(o.GetValueOrDefault("MaDH"), maDh, StringComparison.OrdinalIgnoreCase));
            if (ord != null)
            {
                long.TryParse(ord.GetValueOrDefault("TongTien"), out long tt);
                string replyOrd = $"Đơn hàng **{maDh}** của khách hàng **{ord.GetValueOrDefault("TenKhach")}** đặt lúc {ord.GetValueOrDefault("NgayDat")} (Tổng tiền: **{tt:N0} đ**) hiện có trạng thái: **{ord.GetValueOrDefault("TrangThai")}**. Bạn có thể quản lý hoặc hủy đơn (nếu đang Chờ xác nhận) ngay tại mục Tra cứu đơn hàng!";
                LogChat(customerName, userMessage, replyOrd, maDh);
                return new { reply = replyOrd, recommendations = new List<Dictionary<string, string>>(), intent = "order_lookup" };
            }
        }

        // 2. Parse intent: budget, brand, gaming/performance, camera, battery, compact/foldable, student
        long? budget = ExtractBudgetVnd(qNorm);
        bool wantGaming = Regex.IsMatch(qNorm, @"game|gaming|chip|manh|lien quan|pubg|genshin|hieu nang");
        bool wantCamera = Regex.IsMatch(qNorm, @"chup|camera|anh|quay|zoom|chan dung|selfie|leica|zeiss");
        bool wantBattery = Regex.IsMatch(qNorm, @"pin|trau|sac|ben");
        bool wantCheap = Regex.IsMatch(qNorm, @"re|sinh vien|tam trung|tiet kiem|hoc tap");
        bool wantCompare = Regex.IsMatch(qNorm, @"so sanh|khac nhau|hay la|chon may nao|vs");

        string brandFilter = "";
        foreach (var b in new[] { "apple", "iphone", "samsung", "galaxy", "xiaomi", "oppo", "vivo", "realme" })
        {
            if (qNorm.Contains(b))
            {
                brandFilter = b == "iphone" ? "apple" : (b == "galaxy" ? "samsung" : b);
                break;
            }
        }

        // Score every phone against user's AI intent
        var ranked = phones.Select(p =>
        {
            double s = 10;
            long.TryParse(p.GetValueOrDefault("DonGia"), out long price);
            int.TryParse(p.GetValueOrDefault("DaBan"), out int sold);
            string pBrand = RemoveDiacritics(p.GetValueOrDefault("HangSX"));
            string pName = RemoveDiacritics(p.GetValueOrDefault("TenDT"));
            string pSpecs = RemoveDiacritics($"{p.GetValueOrDefault("ChipXuLy")} {p.GetValueOrDefault("Camera")} {p.GetValueOrDefault("Pin")} {p.GetValueOrDefault("MoTa")}");

            if (qNorm.Contains(pName.Split(' ')[0]) && pName.Split(' ').Any(w => w.Length > 2 && qNorm.Contains(w)))
                s += 25;
            if (!string.IsNullOrEmpty(brandFilter) && pBrand.Contains(brandFilter))
                s += 30;
            if (budget.HasValue)
            {
                if (price <= budget.Value && price >= budget.Value * 0.55) s += 38;
                else if (price <= budget.Value) s += 24;
                else s -= 30;
            }
            if (wantGaming && (pSpecs.Contains("a18") || pSpecs.Contains("gen 3") || pSpecs.Contains("9400") || pSpecs.Contains("9300")))
                s += 26;
            if (wantCamera && (pSpecs.Contains("200mp") || pSpecs.Contains("leica") || pSpecs.Contains("hasselblad") || pSpecs.Contains("zeiss") || pSpecs.Contains("48mp")))
                s += 26;
            if (wantBattery && (pSpecs.Contains("5630") || pSpecs.Contains("5500") || pSpecs.Contains("5200") || pSpecs.Contains("5000")))
                s += 22;
            if (wantCheap && price <= 17_000_000)
                s += 28;
            if (p.GetValueOrDefault("BanChay") == "Có")
                s += 6;
            s += Math.Min(8, sold / 30.0);

            return (Phone: p, Score: s, Price: price);
        })
        .OrderByDescending(x => x.Score)
        .Take(3)
        .ToList();

        var top = ranked.Select(x => x.Phone).ToList();
        var sb = new StringBuilder();

        if (wantCompare && top.Count >= 2)
        {
            var p1 = top[0];
            var p2 = top[1];
            long.TryParse(p1.GetValueOrDefault("DonGia"), out long g1);
            long.TryParse(p2.GetValueOrDefault("DonGia"), out long g2);
            sb.Append($"Trợ lý AI UTE Mobile đã đối chiếu trực tiếp từ `DienThoai.xml` cho bạn:\n");
            sb.Append($"• **{p1.GetValueOrDefault("TenDT")}** ({g1:N0} đ): Chip {p1.GetValueOrDefault("ChipXuLy")}, RAM {p1.GetValueOrDefault("RAM")}/{p1.GetValueOrDefault("BoNho")}, Camera {p1.GetValueOrDefault("Camera")}, Pin {p1.GetValueOrDefault("Pin")}.\n");
            sb.Append($"• **{p2.GetValueOrDefault("TenDT")}** ({g2:N0} đ): Chip {p2.GetValueOrDefault("ChipXuLy")}, RAM {p2.GetValueOrDefault("RAM")}/{p2.GetValueOrDefault("BoNho")}, Camera {p2.GetValueOrDefault("Camera")}, Pin {p2.GetValueOrDefault("Pin")}.\n");
            sb.Append(g1 > g2
                ? $"👉 Nếu bạn ưu tiên trải nghiệm flagship cao cấp nhất hãy chọn **{p1.GetValueOrDefault("TenDT")}**, còn muốn tối ưu chi phí hơn {(g1 - g2):N0} đ thì **{p2.GetValueOrDefault("TenDT")}** rất đáng mua!"
                : $"👉 Cả hai đều đang sẵn hàng chính hãng tại UTE Mobile, bạn có thể bấm **Thêm vào giỏ** ngay bên dưới nhé!");
        }
        else
        {
            var intents = new List<string>();
            if (budget.HasValue) intents.Add($"ngân sách khoảng {budget.Value / 1_000_000} triệu");
            if (!string.IsNullOrEmpty(brandFilter)) intents.Add($"thương hiệu {brandFilter.ToUpper()}");
            if (wantGaming) intents.Add("hiệu năng chơi game mạnh");
            if (wantCamera) intents.Add("camera nhiếp ảnh sắc nét");
            if (wantBattery) intents.Add("pin khủng sạc nhanh");
            if (wantCheap) intents.Add("tối ưu cho sinh viên");

            string reasonHeader = intents.Count > 0
                ? $"Dựa trên nhu cầu **{string.Join(", ", intents)}** của bạn, AI gợi ý {top.Count} mẫu điện thoại phù hợp nhất từ kho `DienThoai.xml`:"
                : $"Chào bạn! Trợ lý AI UTE Mobile gợi ý Top {top.Count} mẫu smartphone bán chạy & đáng mua nhất hiện nay:";

            sb.AppendLine(reasonHeader);
            int rank = 1;
            foreach (var p in top)
            {
                long.TryParse(p.GetValueOrDefault("DonGia"), out long g);
                sb.AppendLine($"{rank++}. **{p.GetValueOrDefault("TenDT")}** — Giá: **{g:N0} đ** ({p.GetValueOrDefault("ChipXuLy")}, RAM {p.GetValueOrDefault("RAM")}/{p.GetValueOrDefault("BoNho")}, Pin {p.GetValueOrDefault("Pin")}).");
            }
            sb.Append("Bạn có thể bấm chọn sản phẩm gợi ý ngay bên dưới để xem chi tiết cấu hình hoặc đặt mua trực tuyến!");
        }

        string finalReply = sb.ToString();
        string recCodes = string.Join(", ", top.Select(p => p.GetValueOrDefault("MaDT")));
        LogChat(customerName, userMessage, finalReply.Replace("\n", " "), recCodes);

        return new
        {
            reply = finalReply,
            recommendations = top,
            intent = wantCompare ? "compare" : "recommend"
        };
    }

    private void LogChat(string customer, string question, string aiReply, string codes)
    {
        string nextId = _xml.NextId("CHAT", "LichSuChatbot.xml", "LichSuChatbot", "MaChat");
        _xml.AppendElement("LichSuChatbot.xml", "LichSuChatbot", new Dictionary<string, string>
        {
            ["MaChat"] = nextId,
            ["KhachHang"] = string.IsNullOrWhiteSpace(customer) ? "Khách trực tuyến" : customer,
            ["CauHoi"] = question,
            ["PhanHoiAI"] = aiReply,
            ["GoiYSanPham"] = codes,
            ["ThoiGian"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
        });
    }
}
