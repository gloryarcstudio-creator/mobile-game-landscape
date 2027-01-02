// Step U1270 (the fireworks: step U1272): what the player has gathered in all the pastimes stands together on the shelves of one page (Runtime/CuriosPanel): stones, fish, carved figures, berries, jam, who lives in the meadow, tales. What is still missing is a dark shape and tells
// where to look for it. Nothing is kept here: each pastime has its own book, this only reads them.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Curio { public string Model, Name, Says, Hint, Much = ""; public bool Has; }      // Much: how many, how large
    public sealed class Curios
    {
        public sealed class Shelf
        {
            public string Title, Key; public Freetime.What Way; public double Turn, Down; public readonly List<Curio> List = new List<Curio>(); public int Found { get { int n = 0; foreach (var c in List) if (c.Has) n++; return n; } } public bool Full => Found == List.Count;      // Way: the pastime that brings them; Turn, Down: how its pictures are seen, degrees
        }
        public readonly List<Shelf> Shelves = new List<Shelf>(); public int Found { get { int n = 0; foreach (var s in Shelves) n += s.Found; return n; } } public int All { get { int n = 0; foreach (var s in Shelves) n += s.List.Count; return n; } }

        static readonly string[] BERRIES = { "Калина горчит, зато птицы её обожают, а варенье выходит душистым", "Облепиха облепляет ветки так густо, что листьев почти не видно", "Барбарис кислый, его кладут в плов и в леденцы", "Голубика похожа на чернику, только сок у неё светлый и не пачкает пальцы", "Плоды какао растут прямо на стволе, а из их зёрен делают шоколад" };
        static readonly string[] JAMS = { "Терпкое и тёмное, как вишнёвый сад на закате", "Такое яркое, что в банке будто маленькое солнце", "С кислинкой, к блинам и к чаю", "Лиловое и нежное, от него у всех синие улыбки" }, PICKED = { "калины", "облепихи", "барбариса", "голубики" };
        static readonly string[] MEADOW = { "Жаворонок поёт высоко в небе, а гнездо прячет в траве на земле", "У ёжика несколько тысяч иголок. Испугается и свернётся клубком", "Зайчонок рождается с открытыми глазами и сразу в тёплой шубке", "Лягушонок пьёт не ртом, а кожей: посидел в росе и напился", "Полевая мышка запасает семена и знает каждую тропинку в траве" };
        static readonly string[] CARVED = { "Ласточка всегда возвращается домой, и лодка вместе с ней", "Конь режет волну грудью, как степной ветер траву", "Орлица первой замечает берег", "Сова ведёт лодку и в самую тёмную ночь", "У северного оленя рога как ветви старого дерева", "Попугай болтает с чайками на всех языках моря", "Лебедь плывёт так тихо, что вода не плеснёт", "Львица никого не боится, даже девятого вала", "Дельфин играет перед носом лодки и не отстаёт" };

        static readonly string[] FIRES = { "Сотня огоньков разлетается ровно во все стороны", "Золотые ветви медленно склоняются до самой воды", "Светящийся обруч, в который поместилась бы луна", "Сначала вспышка, потом весёлый треск, как от сухих веток в костре", "Огненные листья расходятся, как у пальмы на Коралловом атолле", "Его чаще всего загадывают влюблённые", "Пять лучей, и ни один не короче другого", "Раскрывается за мгновение, а помнится весь вечер", "Крылья вспыхивают вместе и вместе гаснут", "Плывёт над заливом и смотрит на своё отражение" };
        static string Capital(string s) => s.Length == 0 ? s : char.ToUpperInvariant(s[0]) + s.Substring(1);
        static string Times(int n, string one, string few, string many) => n + " " + (n % 10 == 1 && n % 100 != 11 ? one : n % 10 is >= 2 and <= 4 && n % 100 is < 12 or > 14 ? few : many);
        public static string Where(Catch.Kind k, int nth)
        {
            if (nth == Catch.BOOT) return "Иногда на крючок попадается совсем не рыба"; if (k.Land > 0) return "Водится только у берегов: " + Voyage.LANDS[k.Land].Name; if (k.Dusk > 1) return "Клюёт по вечерам"; if (k.Warm > 1) return "Клюёт далеко от берега, у тёплых земель"; return k.Shore > k.Deep * 1.5 ? "Держится у самого берега" : k.Deep > k.Shore * 1.5 ? "Ловится далеко от берега, на глубине" : "Клюёт и у берега, и на глубине";
        }

        // figure: whether the chest with this figure was found
        public static Curios Of(Geodebook stones, Catch fish, Func<int, bool> figure, Berrybook berries, Jambook jam, Mowbook meadow, Fables.Heard tales, Skybook sky = null, Honeybook honey = null, Catbook cats = null, Woofbook dogs = null, Beaconbook ships = null)
        {
            var all = new Curios(); Shelf Add(string key, string title, Freetime.What way, double turn, double down) { var s = new Shelf { Key = key, Title = title, Way = way, Turn = turn, Down = down }; all.Shelves.Add(s); return s; }
            var a = Add("stone", "Тайны камней", Freetime.What.Stones, -14, 12); for (int k = 0; k < Geode.KINDS; k++) a.List.Add(new Curio { Model = "own_gd_h" + k + "a", Name = Geode.NAMES[k], Says = Geode.LINES[k], Hint = "Прячется в одном из камней каменоломни", Has = stones.Of[k] > 0, Much = stones.Of[k] > 1 ? "Найдено: " + stones.Of[k] : "" });
            var b = Add("fish", "Улов", Freetime.What.Fish, -78, 7); for (int k = 0; k < Catch.KINDS.Length; k++) { var q = Catch.KINDS[k]; b.List.Add(new Curio { Model = "own_fsh_" + k, Name = q.Name, Says = q.Says, Hint = Where(q, k), Has = fish.Times[k] > 0, Much = fish.Times[k] <= 0 ? "" : k == Catch.BOOT ? "Поймано: " + fish.Times[k] : "Поймано: " + fish.Times[k] + ", самая большая " + fish.Best[k] + " см" }); }
            var c = Add("figure", "Резные фигуры", Freetime.What.Freesail, -58, 10); for (int k = 0; k < Figureheads.Count; k++) c.List.Add(new Curio { Model = Figureheads.Model(k), Name = Figureheads.NAMES[k], Says = CARVED[k], Hint = "Лежит в сундуке на берегу: " + (k == 0 ? "родной остров" : Voyage.LANDS[k].Name), Has = figure(k) });
            var d = Add("berry", "Ягоды", Freetime.What.Berries, 20, 24); for (int k = 0; k < Berrying.KINDS; k++) d.List.Add(new Curio { Model = "own_cu_b" + k, Name = Berrying.NAMES[k], Says = BERRIES[k], Hint = Capital(k == 4 ? "дерево растёт " : "куст растёт ") + Berrying.PLACES[k], Has = berries.Of[k] > 0, Much = berries.Of[k] > 0 ? "Собрано: " + berries.Of[k] : "" });
            var e = Add("jam", "Варенье", Freetime.What.Jam, 16, 12); for (int k = 0; k < Jamming.KINDS; k++) e.List.Add(new Curio { Model = "own_cu_j" + k, Name = Jamming.NAMES[k], Says = JAMS[k], Hint = "Варится из " + PICKED[k], Has = jam.Of[k] > 0, Much = jam.Of[k] > 0 ? "Сварено: " + Times(jam.Of[k], "банка", "банки", "банок") : "" });
            var f = Add("meadow", "Кто живёт на лугу", Freetime.What.Mow, 145, 14); string[] beasts = { "lark", "hog", "hare", "frog", "mouse" }; for (int k = 0; k < Mowing.BEASTS; k++) f.List.Add(new Curio { Model = "own_mw_" + beasts[k], Name = Capital(Mowing.WHO[k]), Says = MEADOW[k], Hint = "Прячется в высокой траве на сенокосе", Has = meadow.Met[k] > 0, Much = meadow.Met[k] > 1 ? "Встреч: " + meadow.Met[k] : "" });
            var g = Add("tale", "Услышанные сказки", Freetime.What.Tale, 0, 6); for (int k = 0; k < Fables.ALL.Length; k++) { var t = Fables.ALL[k]; g.List.Add(new Curio { Model = "cut:" + t.Cover, Name = t.Name, Says = t.Lines[0].Text, Hint = "Её ещё не рассказывали на Дворе сказителей", Has = tales.Has(k) }); }
            int lit = sky == null || sky.Rockets <= 0 ? 0 : Skyfire.Kinds(sky.Evenings); var h = Add("sky", "Огни над заливом", Freetime.What.Skyfire, 0, 0); for (int k = 0; k < Skyfire.KINDS; k++) h.List.Add(new Curio { Model = "sky:" + k, Name = Skyfire.NAMES[k], Says = FIRES[k], Hint = k < Skyfire.FIRST ? "Запускается в первый же вечер салюта" : "Такой заряд готовят после большого финала", Has = k < lit });
            honey ??= new Honeybook(); var i = Add("honey", "Мёд", Freetime.What.Honey, 16, 12); for (int k = 0; k < Honeying.KINDS; k++) i.List.Add(new Curio { Model = "own_cu_h" + k, Name = Honeying.NAMES[k].Replace(" мёд", ""), Says = Honeying.LINES[k], Hint = Honeying.HINTS[k], Has = honey.Of[k] > 0, Much = honey.Of[k] > 0 ? "Собрано: " + Times(honey.Of[k], "баночка", "баночки", "баночек") : "" });
                cats ??= new Catbook(); var j = Add("cat", "Хвостатые друзья", Freetime.What.Cat, 24, 10); for (int k = 0; k < Purring.CATS; k++) { var pal = cats.Of[k]; j.List.Add(new Curio { Model = "own_ps_cat" + k, Name = PetNames.Name(PetNames.CAT, k), Says = Purring.ABOUT[k] + (pal.Known ? " Любит, когда " + Purring.Loves(k) + "." : ""), Hint = "Живёт у одного из первых домов. Погладьте, пока не замурлычет", Has = pal.Hearts > 0, Much = pal.Hearts > 0 ? "Сердечек: " + pal.Hearts + " из " + Catbook.MOST : "" }); }
                dogs ??= new Woofbook(); var o = Add("dog", "Верные друзья", Freetime.What.Dog, 24, 10); for (int k = 0; k < Woofing.DOGS; k++) { var pal = dogs.Of[k]; o.List.Add(new Curio { Model = "own_dg_dog" + k, Name = PetNames.Name(PetNames.DOG, k), Says = Woofing.ABOUT[k], Hint = k == 0 ? "Поставьте собачью будку, и пёс прибежит" : "Поселится в собачьей будке номер " + (k + 1), Has = pal.Met, Much = pal.Met ? "Знает трюков: " + pal.Learnt + " из " + Woofing.TRICKS + ". Принёс палочку: " + pal.Throws : "" }); }
                ships ??= new Beaconbook(); var w = Add("beacon", "Корабли маяка", Freetime.What.Beacon, 24, 10); for (int k = 0; k < Beaconing.KINDS; k++) { var craft = Beaconing.CRAFTS[k]; w.List.Add(new Curio { Model = "own_bc_ship" + k, Name = craft.Name.Trim('«', '»'), Says = craft.Calls + ". " + craft.Says, Hint = craft.Hint, Has = ships.Times[k] > 0, Much = ships.Times[k] > 0 ? "Маяк привёл домой: " + ships.Times[k] : "" }); } return all;
        }
        // what was not there when the page was open last: the key of a thing is its model
        public List<string> Fresh(string seen) { var had = new HashSet<string>((seen ?? "").Split(' ')); var l = new List<string>(); foreach (var s in Shelves) foreach (var c in s.List) if (c.Has && !had.Contains(c.Model)) l.Add(c.Model); return l; }
        public string Seen { get { var l = new List<string>(); foreach (var s in Shelves) foreach (var c in s.List) if (c.Has) l.Add(c.Model); return string.Join(" ", l); } }
        // how many stand in a row: as many as there is room for, but no row with one or two alone when it can be helped
        public static int Across(int n, int most) { if (n <= most) return Math.Max(1, n); int rows = (n + most - 1) / most; return (n + rows - 1) / rows; }
    }
}
