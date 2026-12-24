// Проверки решения.
// Этот файл НЕ МЕНЯТЬ.

static class Checks
{
    public static void Run()
    {
        Check("MakeDraw(А Б В)", Text(SantaDraw.MakeDraw(new List<string> { "А", "Б", "В" })), "А→Б, Б→В, В→А");
        Check("MakeDraw(А Б)", Text(SantaDraw.MakeDraw(new List<string> { "А", "Б" })), "А→Б, Б→А");

        Check("IsFair(А→Б, Б→В, В→А)", SantaDraw.IsFair(D("АБ", "БВ", "ВА")), true);
        Check("IsFair(А→Б, Б→А, В→Г, Г→В)", SantaDraw.IsFair(D("АБ", "БА", "ВГ", "ГВ")), true);
        Check("IsFair(А→Б, Б→А, В→В), сам себе", SantaDraw.IsFair(D("АБ", "БА", "ВВ")), false);
        Check("IsFair(А→Б, Б→В, В→Б), А без подарка", SantaDraw.IsFair(D("АБ", "БВ", "ВБ")), false);
        Check("IsFair(А→Б, Б→В), В никому не дарит", SantaDraw.IsFair(D("АБ", "БВ")), false);

        Check("Chain(А→В, Б→А, В→Б; с А)", string.Join(" ", GiftChain.Chain(D("АВ", "БА", "ВБ"), "А")), "А В Б");
        Check("Chain(А→В, Б→А, В→Б; с Б)", string.Join(" ", GiftChain.Chain(D("АВ", "БА", "ВБ"), "Б")), "Б А В");
        Check("Chain(А→Б, Б→А, В→Г, Г→В; с В)", string.Join(" ", GiftChain.Chain(D("АБ", "БА", "ВГ", "ГВ"), "В")), "В Г");

        Check("CountWishes(чай, мёд, чай)", Text(WishCounter.CountWishes(new List<string> { "чай", "мёд", "чай" })), "мёд→1, чай→2");
        Check("CountWishes(пусто)", Text(WishCounter.CountWishes(new List<string>())), "");
    }

    // "АБ" — участник А дарит участнику Б.
    static Dictionary<string, string> D(params string[] gifts)
    {
        var draw = new Dictionary<string, string>();
        foreach (string gift in gifts) draw[gift[0].ToString()] = gift[1].ToString();
        return draw;
    }

    // Словарь одной строкой, ключи по алфавиту.
    static string Text<T>(Dictionary<string, T> d) =>
        string.Join(", ", d.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => $"{p.Key}→{p.Value}"));

    static void Check(string what, string result, string expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено \"{result}\", ожидалось \"{expected}\" - {status}");
    }

    static void Check(string what, bool result, bool expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено {(result ? "true" : "false")}, ожидалось {(expected ? "true" : "false")} - {status}");
    }
}
