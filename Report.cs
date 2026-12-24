// Печать итогов после проверок.
// Этот файл НЕ МЕНЯТЬ.

static class Report
{
    public static void Print()
    {
        List<string> names = OurGroup.Names();
        Dictionary<string, string> draw = SantaDraw.MakeDraw(names);

        Console.WriteLine("Тайный Санта:");
        foreach (string name in names)
            Console.WriteLine($"{name} → {(draw.ContainsKey(name) ? draw[name] : "?")}");
        Console.WriteLine($"Жеребьёвка честная: {(SantaDraw.IsFair(draw) ? "да" : "нет")}");
        if (draw.Count > 0)
            Console.WriteLine($"Цепочка от Ахметовой: {string.Join(" → ", GiftChain.Chain(draw, "Ахметова"))}");

        Console.WriteLine();
        Console.WriteLine("Пожелания:");
        foreach (var wish in WishCounter.CountWishes(OurGroup.Wishes()).OrderBy(w => w.Key, StringComparer.Ordinal))
            Console.WriteLine($"{wish.Key}: {wish.Value}");
    }
}
