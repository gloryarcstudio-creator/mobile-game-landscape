// Step U910: in the campaign it is always summer, and a decoration's words must say what it does there, not what the page's other seasons would bring.
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class SummerWords
    {
        public static readonly Dictionary<string, string> OF = new Dictionary<string, string>
        {
            ["woodpile"] = "Дрова, сложенные ровными рядами.", ["slide"] = "Дети забираются по лесенке и скатываются вниз.", ["haystack"] = "Сено для овец, дети прыгают вокруг него.", ["beehive"] = "Пчёлы летают к цветам и садам вокруг.",
            ["pumpkins"] = "Из ростков вырастают зелёные тыквы, становятся оранжевыми, и жители собирают урожай.", ["sunflowers"] = "Цветут и смотрят на солнце.", ["feeder"] = "К ней прилетают воробьи.",
            ["storknest"] = "Высокий столб с гнездом. Сюда прилетают аисты.", ["fir"] = "Пушистая ёлочка у дома.", ["hammock"] = "В нём дремлют жители.", ["picnic"] = "За ним пьют чай из самовара, а соседи собираются вчетвером.",
            ["rowan"] = "Невысокое деревце с оранжевыми ягодами.", ["banya"] = "Жители парятся в бане, а из трубы идёт дым.", ["apple"] = "К концу лета наливаются яблоки, и жители собирают их с лестницы.",
            ["jam"] = "Житель варит варенье в медном тазу, а банки остывают на столике.", ["icecart"] = "Над тележкой раскрывается зонтик, и продавец угощает жителей и детей мороженым.",
            ["cabbage"] = "Житель рубит капусту сечкой в корыте и складывает её в кадку.", ["skirack"] = "Ставится на снегу Горного острова. Жители берут лыжи и катаются, оставляя лыжню.",
            ["ropeswing"] = "Ставится на низком берегу у воды. Дети раскачиваются на канате над водой и прыгают в неё.",
            ["basket"] = "Житель плетёт из ивовых прутьев корзину, ряд за рядом. Готовые корзины ставит рядом: с цветами, с ягодами или с яблоками.",
        };
        public static void Join(Decor decor) { foreach (var o in OF) if (decor.Kinds.TryGetValue(o.Key, out var d)) decor.Kinds[o.Key] = decor.ByT[d.t] = new DecorKind { k = d.k, name = d.name, desc = o.Value, wood = d.wood, planks = d.planks, stone = d.stone, t = d.t, rare = d.rare }; }
    }
}
