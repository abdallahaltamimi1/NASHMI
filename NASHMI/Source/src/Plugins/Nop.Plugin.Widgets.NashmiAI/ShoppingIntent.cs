using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Nop.Plugin.Widgets.NashmiAI;

internal sealed partial class ShoppingIntent
{
    private static readonly (string Category, string[] Words)[] Categories =
    [
        ("jerseys", ["jersey", "jerseys", "جيرسي", "قميص", "قمصان", "تيشيرت المنتخب", "تيشرت المنتخب", "طقم المنتخب"]),
        ("sportswear", ["sportswear", "hoodie", "hoodies", "tracksuit", "jacket", "joggers", "shorts", "هودي", "هوديات", "جاكيت", "جاكيتات", "تراك سوت", "ملابس رياضية", "شورت"]),
        ("footwear", ["shoes", "shoe", "boots", "cleats", "sneakers", "footwear", "حذاء", "احذية", "جزمة", "بوط", "كندرة", "سبورت"]),
        ("accessories", ["accessories", "accessory", "cap", "bag", "scarf", "bottle", "اكسسوارات", "اكسسوار", "كاب", "شنطة", "وشاح", "حقيبة", "قبعة"])
    ];
    private static readonly (string Color, string[] Words)[] Colors =
    [
        ("white", ["white", "ابيض", "بيضا", "بيضاء"]),
        ("black", ["black", "اسود", "سودا", "سوداء"]),
        ("red", ["red", "احمر", "حمرا", "حمراء"]),
        ("green", ["green", "اخضر", "خضرا", "خضراء"]),
        ("gold", ["gold", "golden", "ذهبي", "ذهبية", "دهبي", "دهبية"]),
        ("blue", ["blue", "ازرق", "زرقا", "زرقاء"]),
        ("sand", ["sand", "beige", "رملي", "بيج"])
    ];
    private static readonly string[][] ItemKinds =
    [
        ["hoodie", "hoodies", "هودي", "هوديات"],
        ["jacket", "jackets", "جاكيت", "جاكيتات"],
        ["tracksuit", "tracksuits", "تراك سوت", "بدلة رياضية"],
        ["cap", "caps", "كاب", "قبعة"],
        ["scarf", "scarves", "وشاح"],
        ["bag", "bags", "backpack", "شنطة", "حقيبة"]
    ];
    private static readonly string[][] Brands =
    [
        ["kelme", "كيلمي", "كيلمه", "كلمي"],
        ["adidas", "اديداس"],
        ["jako", "جاكو", "ياكو"]
    ];

    [GeneratedRegex(@"(?:under|up\s+to|at\s+most|less\s+than|max(?:imum)?|budget(?:\s+of)?|تحت|اقل\s+من|حدود|لحد|لغاية|بحدود|ميزانيتي|ميزانية|ما\s+يزيد\s+عن|معي|ما\s+يتجاوز)\s*(?:jod\s*)?(\d{1,5}(?:\.\d{1,3})?)(?![\d.])|\b(\d{1,5}(?:\.\d{1,3})?)\s*(?:jod\b|jd\b|دنانير|دينار)")]
    private static partial Regex BudgetPattern();

    [GeneratedRegex(@"(?<![\p{L}\p{Nd}])(xxxl|xxl|2xl|3xl|xl|xs|[sml])(?![\p{L}\p{Nd}])")]
    private static partial Regex ApparelSize();

    [GeneratedRegex(@"(?:size|مقاس|قياس|نمرة|رقم)\s*[:=]?\s*(\d{2})(?!\d)")]
    private static partial Regex NumericSize();

    [GeneratedRegex(@"\b(?=[A-Z0-9_-]*[0-9])[A-Z]{3,}[0-9][A-Z0-9_-]{0,20}\b", RegexOptions.IgnoreCase)]
    private static partial Regex VoucherCode();

    private ShoppingIntent() { }

    internal string[] CategoryNames { get; private init; }
    internal string[] ColorsRequested { get; private init; }
    private string[][] Kinds { get; init; }
    private string[][] RequestedBrands { get; init; }
    internal bool DiscountOnly { get; private init; }
    internal bool HasFilters => CategoryNames.Length > 0 || ColorsRequested.Length > 0 || Kinds.Length > 0 ||
        RequestedBrands.Length > 0 || DiscountOnly;
    internal string Coupon { get; private init; }
    internal string Size { get; private init; }
    internal decimal? Budget { get; private init; }

    internal static ShoppingIntent Read(string input)
    {
        var query = Normalize(input);
        var budget = BudgetPattern().Match(query);
        var number = budget.Groups[1].Success ? budget.Groups[1].Value : budget.Groups[2].Value;
        var coupon = VoucherCode().Matches(input).FirstOrDefault(match =>
            ContainsAny(query, ["coupon", "voucher", "promo", "كود", "كوبون", "قسيمة", "رمز"]) ||
            match.Value.ToUpperInvariant() == match.Value)?.Value.ToUpperInvariant();
        return new ShoppingIntent
        {
            CategoryNames = Categories.Where(item => ContainsAny(query, item.Words)).Select(item => item.Category).ToArray(),
            ColorsRequested = Colors.Where(item => ContainsAny(query, item.Words)).Select(item => item.Color).ToArray(),
            Kinds = ItemKinds.Where(words => ContainsAny(query, words)).ToArray(),
            RequestedBrands = Brands.Where(words => ContainsAny(query, words)).ToArray(),
            DiscountOnly = coupon == null && ContainsAny(query, ["discount", "discounted", "sale", "خصم", "تخفيض", "تنزيلات", "عرض", "عروض"]) &&
                !ContainsAny(query, ["بدون خصم", "no discount"]),
            Coupon = coupon,
            Budget = decimal.TryParse(number, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var amount)
                && amount <= 10000 ? amount : null,
            Size = ReadSize(query)
        };
    }

    internal bool MatchesCategory(string category) => CategoryNames.Length == 0 ||
        CategoryNames.Any(name => ContainsWord(category, name));

    internal bool MatchesColors(string name, string description)
    {
        if (ColorsRequested.Length == 0)
            return true;

        // The current catalog lists its palette before the first sentence in the description.
        var paletteStart = description.IndexOf('—');
        var palette = paletteStart < 0 ? "" : description[(paletteStart + 1)..].Split('.', 2)[0];
        var evidence = ColorsRequested.Length == 1 && palette.Length > 0 ? palette.Split('/', 2)[0] : palette;
        var words = $"{name} {(palette.Length == 0 ? description : evidence)}";
        return ColorsRequested.All(requested =>
            ContainsAny(words, Colors.First(item => item.Color == requested).Words));
    }

    internal bool MatchesKind(string names) => Kinds.Length == 0 || Kinds.Any(words => ContainsAny(names, words));

    internal bool MatchesBrand(string names) => RequestedBrands.Length == 0 ||
        RequestedBrands.Any(words => ContainsAny(names, words));

    internal static string Normalize(string text)
    {
        var result = new StringBuilder(text.Length);
        foreach (var letter in text.Normalize(NormalizationForm.FormKC).ToLowerInvariant())
        {
            if (char.GetUnicodeCategory(letter) == UnicodeCategory.NonSpacingMark || letter == 'ـ')
                continue;
            result.Append(letter switch
            {
                'أ' or 'إ' or 'آ' => 'ا',
                'ى' => 'ي',
                >= '\u0660' and <= '\u0669' => (char)('0' + letter - '\u0660'),
                >= '\u06f0' and <= '\u06f9' => (char)('0' + letter - '\u06f0'),
                '\u066b' => '.',
                _ => letter
            });
        }
        return result.ToString();
    }

    private static string ReadSize(string query)
    {
        var numeric = NumericSize().Match(query);
        if (numeric.Success)
            return numeric.Groups[1].Value;
        var apparel = ApparelSize().Match(query);
        if (apparel.Success)
            return apparel.Groups[1].Value switch { "2xl" => "XXL", "3xl" => "XXXL", var size => size.ToUpperInvariant() };
        if (ContainsAny(query, ["اكس اكس لارج", "دبل اكس لارج", "اكسين لارج"])) return "XXL";
        if (ContainsAny(query, ["اكس لارج", "اكس ال"])) return "XL";
        if (ContainsAny(query, ["ميديوم", "وسط", "متوسط"])) return "M";
        if (ContainsAny(query, ["سمول", "صغير"])) return "S";
        return ContainsAny(query, ["لارج", "كبير"]) ? "L" : null;
    }

    private static bool ContainsAny(string text, IEnumerable<string> words) => words.Any(word =>
        ContainsWord(text, word) || (word[0] > 127 &&
        (ContainsWord(text, "ال" + word) || ContainsWord(text, "و" + word) || ContainsWord(text, "وال" + word))));

    private static bool ContainsWord(string text, string word)
    {
        for (var start = 0; start < text.Length;)
        {
            var at = text.IndexOf(word, start, StringComparison.Ordinal);
            if (at < 0)
                return false;
            var end = at + word.Length;
            if ((at == 0 || !char.IsLetterOrDigit(text[at - 1])) &&
                (end == text.Length || !char.IsLetterOrDigit(text[end])))
                return true;
            start = at + 1;
        }
        return false;
    }
}
