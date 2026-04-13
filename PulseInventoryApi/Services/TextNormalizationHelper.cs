using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace PulseInventoryApi.Services;

public static class TextNormalizationHelper
{
    private static readonly Dictionary<string, string> SlangDictionary = new(StringComparer.OrdinalIgnoreCase)
    {
        { "privet", "привет" },
        { "preevet", "привет" },
        { "zdr", "здравствуйте" },
        { "zdarova", "здарова" },
        { "salam", "салам" },
        { "skolko", "сколько" },
        { "towarov", "товаров" },
        { "tovarov", "товаров" },
        { "tovar", "товар" },
        { "towar", "товар" },
        { "sklad", "склад" },
        { "sklade", "складе" },
        { "chto", "что" },
        { "na", "на" },
        { "spasibo", "спасибо" },
        { "spas", "спасибо" },
        { "pokaji", "покажи" },
        { "pokazhi", "покажи" },
        { "skidka", "скидка" },
        { "skidki", "скидки" },
        { "zakaz", "заказ" },
        { "zakazy", "заказы" },
        { "malo", "мало" },
        { "defitsit", "дефицит" },
        { "viruchka", "выручка" },
        { "kto", "кто" },
        { "ti", "ты" },
        { "ty", "ты" },
        { "xto", "кто" },
        { "pomosh", "помощь" },
        { "pomogi", "помоги" },
        { "umeesh", "умеешь" }
    };

    private static readonly Dictionary<string, string> TranslitDict = new()
    {
        // Special digraphs first (longest match)
        {"zh", "ж"}, {"ch", "ч"}, {"shh", "щ"}, {"sh", "ш"}, {"sch", "щ"}, 
        {"yu", "ю"}, {"ya", "я"}, {"yo", "ё"}, {"ts", "ц"}, {"kh", "х"},
        // Single chars
        {"a", "а"}, {"b", "б"}, {"v", "в"}, {"g", "г"}, {"d", "д"}, {"e", "е"}, 
        {"z", "з"}, {"i", "и"}, {"j", "й"}, {"k", "к"}, {"l", "л"}, {"m", "м"},
        {"n", "н"}, {"o", "о"}, {"p", "п"}, {"r", "р"}, {"s", "с"}, {"t", "т"},
        {"u", "у"}, {"f", "ф"}, {"h", "х"}, {"c", "ц"}, {"y", "ы"}, {"'", "ь"}
    };

    public static string Normalize(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;

        var normalized = input.Trim().ToLowerInvariant();

        // Common phrases
        normalized = normalized.Replace("kak dela", "как дела");
        normalized = normalized.Replace("chto na sklade", "что на складе");
        normalized = normalized.Replace("skolko towarov", "сколько товаров");
        normalized = normalized.Replace("kto ti", "кто ты");
        normalized = normalized.Replace("ti kto", "кто ты");
        normalized = normalized.Replace("kto ty", "кто ты");
        normalized = normalized.Replace("ty kto", "кто ты");
        normalized = normalized.Replace("хто ты", "кто ты");
        normalized = normalized.Replace("ты кто", "кто ты");

        // We split while preserving non-word chars to rebuild the string correctly
        var ms = Regex.Matches(normalized, @"([a-z]+)|([^a-z]+)");
        var sb = new StringBuilder();

        foreach (Match m in ms)
        {
            var token = m.Value;
            if (Regex.IsMatch(token, @"^[a-z]+$"))
            {
                if (SlangDictionary.TryGetValue(token, out var ruWord))
                {
                    sb.Append(ruWord);
                }
                else
                {
                    sb.Append(Transliterate(token));
                }
            }
            else
            {
                sb.Append(token);
            }
        }

        return sb.ToString().Trim();
    }

    private static string Transliterate(string input)
    {
        var temp = input;
        foreach (var kvp in TranslitDict)
        {
            temp = temp.Replace(kvp.Key, kvp.Value);
        }
        return temp;
    }
}
