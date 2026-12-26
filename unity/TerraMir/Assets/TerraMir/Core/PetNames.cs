// Step U866: the dogs, cats, cows and sheep of the settlement have names, and the player may give them others. The page knew the dogs' only. There are always as many of a kind and each keeps its coat,
// so a name goes by the kind and the place among them. Saved is what the player has given.
// Step U930: so have the goats, the sow and her piglets, the roosters and the horse of the cart. Goats come and go with the decorations: each is known by its cell and gets the first name that is free
// when it is first met; from then on all of those are saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    [Serializable] public sealed class PetName { public int kind, k; public string nm; }

    public static class PetNames
    {
        public const int DOG = 0, CAT = 1, COW = 2, SHEEP = 3, GOAT = 4, PIG = 5, ROOSTER = 6, HORSE = 7;
        static readonly string[] ENTRY = { "dog", "cat", "cow106", "sheep", "goat", "pigs211", "rooster102", "stable" };           // the entries of the notebook with which they are touched
        // cats in the order of their coats: ginger, grey, black, white, brown, cream
        static readonly string[][] BORN = { Doings.DOG_NM, new[] { "Рыжик", "Дымка", "Уголёк", "Снежка", "Каштан", "Сливка" }, new[] { "Зорька", "Бурёнка", "Звёздочка", "Ромашка" },
            new[] { "Кудряшка", "Тучка", "Снежок", "Бяша", "Пушинка", "Клубок", "Белянка", "Варежка", "Зефир", "Облачко" },
            new[] { "Белка", "Роза", "Фиалка", "Ивушка", "Марта", "Стрелка", "Ночка", "Ягодка", "Искорка", "Репка", "Кнопка", "Метель" }, new[] { "Хавронья", "Пятачок", "Пончик", "Хрюша", "Фунтик", "Жёлудь" }, new[] { "Петя", "Горлан", "Гребешок", "Будильник" }, new[] { "Гнедко" } };
        static readonly Dictionary<long, string> own = new Dictionary<long, string>(); static readonly List<int> goats = new List<int>();      // goats: the cell of the goat that bears the k-th name, −1: free
        static long Key(int kind, int k) => kind * 1000000L + k;

        static string Born(int kind, int k)
        {
            if (kind == GOAT) { int at = Goat(k), many = BORN[GOAT].Length; return BORN[GOAT][at % many] + (at < many ? "" : " " + (at / many + 1)); } return BORN[kind][k % BORN[kind].Length];
        }
        static int Goat(int cell) { int at = goats.IndexOf(cell); if (at >= 0) return at; at = goats.IndexOf(-1); if (at < 0) { at = goats.Count; goats.Add(cell); } else goats[at] = cell; return at; }
        // the goats that are no longer there leave their names to others
        public static void Keep(Func<int, bool> there) { for (int k = 0; k < goats.Count; k++) if (goats[k] >= 0 && !there(goats[k])) { own.Remove(Key(GOAT, goats[k])); goats[k] = -1; } }
        public static string Name(int kind, int k) => own.Count > 0 && own.TryGetValue(Key(kind, k), out string s) ? s : Born(kind, k);
        public static bool Given(int kind, int k) => own.ContainsKey(Key(kind, k));
        public static bool Taken(int kind, int k, string name)
        {
            foreach (int c in goats) if (c >= 0 && (kind != GOAT || c != k) && string.Equals(Name(GOAT, c), name, StringComparison.OrdinalIgnoreCase)) return true;
            for (int q = 0; q < BORN.Length; q++) if (q != GOAT) for (int n = 0; n < BORN[q].Length; n++) if ((q != kind || n != k) && string.Equals(Name(q, n), name, StringComparison.OrdinalIgnoreCase)) return true; return false;
        }
        // an empty name, or the one it was born with, takes the given one away
        public static void Rename(int kind, int k, string name) { name = Wardrobe.Clean(name); if (name == "" || name == Born(kind, k)) own.Remove(Key(kind, k)); else own[Key(kind, k)] = name; }
        public static void Clear() { own.Clear(); goats.Clear(); }

        public static PetName[] Save()
        {
            var keys = new List<long>(own.Keys); keys.Sort(); var all = new List<PetName>(); foreach (long q in keys) if (q / 1000000 != GOAT) all.Add(new PetName { kind = (int)(q / 1000000), k = (int)(q % 1000000), nm = own[q] });
            foreach (int c in goats) if (c >= 0) all.Add(new PetName { kind = GOAT, k = c, nm = Name(GOAT, c) }); return all.Count == 0 ? null : all.ToArray();
        }
        public static void Load(PetName[] from)
        {
            Clear(); if (from == null) return;
            foreach (var p in from) if (p != null && p.kind == GOAT && p.k >= 0 && !string.IsNullOrEmpty(p.nm) && !goats.Contains(p.k)) { int at = Array.IndexOf(BORN[GOAT], p.nm); if (at < 0) continue; while (goats.Count <= at) goats.Add(-1); if (goats[at] < 0) goats[at] = p.k; }      // first those with the names they were born with, so that they keep them
            foreach (var p in from) if (p != null && p.kind == GOAT && p.k >= 0 && !string.IsNullOrEmpty(p.nm) && !goats.Contains(p.k)) Rename(GOAT, p.k, p.nm);
            foreach (var p in from) if (p != null && p.kind != GOAT && p.kind >= 0 && p.kind < BORN.Length && p.k >= 0 && p.k < BORN[p.kind].Length && !string.IsNullOrEmpty(p.nm)) Rename(p.kind, p.k, p.nm);
        }

        // whom the finger has met: the entry of the notebook tells the kind, the place the animal; −1: none of the settlement's own
        public static int At(string entry, double x, double z, Dogs dogs, Cats cats, Cows cows, Flock sheep, out int kind, Pens pens = null, FarmPigs pigs = null, Roosters cocks = null, LandShape land = null, Cart cart = null)
        {
            kind = Array.IndexOf(ENTRY, entry); int best = -1; double near = .6;
            void Meet(int k, bool ok, double px, double pz) { if (!ok) return; double dx = px + TerraMath.Wdx(px, pz) - x, dz = pz + TerraMath.Wdz(px, pz) - z, d = dx * dx + dz * dz; if (d < near) { near = d; best = k; } }
            if (kind == DOG && dogs != null) foreach (var d in dogs.List) Meet(d.K, d.C >= 0 && d.Ok, d.X, d.Z);
            if (kind == CAT && cats != null) for (int k = 0; k < cats.List.Count; k++) Meet(k, cats.List[k].B != null && cats.List[k].Ok, cats.List[k].X, cats.List[k].Z);
            if (kind == COW && cows != null) for (int k = 0; k < cows.List.Count; k++) Meet(k, cows.List[k].B != null && cows.List[k].Ok, cows.List[k].X, cows.List[k].Z);
            if (kind == SHEEP && sheep != null) for (int k = 0; k < sheep.List.Count; k++) Meet(k, sheep.List[k].B != null && sheep.List[k].Ok, sheep.List[k].X, sheep.List[k].Z);
            if (kind == GOAT && pens != null && land != null) foreach (int c in pens.Goats.Keys) Meet(c, land.Obj[c] == Pens.T_GOAT, c % land.W + .5, c / land.W + .5);
            if (kind == PIG && pigs != null && pigs.On) for (int k = 0; k < pigs.List.Count; k++) { var p = pigs.List[k]; Meet(k, k < BORN[PIG].Length, p.X + p.Dx, p.Z + p.Dz); }
            if (kind == ROOSTER && cocks != null) for (int k = 0; k < cocks.List.Count; k++) Meet(k, cocks.List[k].B != null && cocks.List[k].Ok, cocks.List[k].X, cocks.List[k].Z);
            if (kind == HORSE && cart != null && cart.St != "home") best = 0;
            return best;
        }

        static bool Goes(double x, double z, double tx, double tz) => TerraMath.JsHypot(tx - x, tz - z) > .05;
        public static string Now(Cat c) => "Кошка. " + (c.Walk ? "Идёт по своим делам." : "Сидит у дома и щурится.");
        public static string Now(Cow c) => "Корова. " + (c.Milk == 2 ? "Её доят." : c.Milk == 1 ? "Идёт на дойку." : c.Moo > 0 ? "Мычит." : Goes(c.X, c.Z, c.Tx, c.Tz) ? "Бредёт по лугу." : "Щиплет траву.");
        public static string Now(Sheep s) => "Овца. " + (s.Shorn > .6 ? "Её только что остригли." : s.Shorn > 0 ? "Отращивает новую шерсть." : Goes(s.X, s.Z, s.Tx, s.Tz) ? "Идёт за травой посочнее." : "Щиплет траву.");
        public static string Now(Pens.Goat g) => "Коза. " + (g.Lie > .5 ? "Лежит и жуёт." : g.St == 2 ? "Смотрит по сторонам и блеет." : "Щиплет траву вокруг колышка.");
        public static string Now(FarmPigs pigs, int k)
        {
            string sow = pigs.List[0].St; if (k > 0) return "Поросёнок. " + (sow == "nurse" ? "Обедает вместе с остальными." : pigs.List[k].St == "dash" ? "Носится вокруг мамы." : "Не отстаёт от мамы.");
            return "Свинья. " + (sow == "nurse" ? "Кормит поросят." : sow == "wallow" ? "Валяется в луже." : sow == "walk" ? "Ведёт поросят на новое место." : "Роется пятачком в земле.");
        }
        public static string Now(Roosters cocks, int k) { var r = cocks.List[k]; return "Петух. " + (cocks.Crow == k ? "Кричит «ку-ка-ре-ку»." : Goes(r.X, r.Z, r.Tx, r.Tz) ? "Прохаживается среди кур." : "Стережёт своих кур."); }
        public static string Now(Cart c) => "Лошадь с конюшни. " + (c.St == "site" ? "Ждёт, пока телегу разгрузят." : c.Next == "site" ? c.Kind == "trip" ? "Везёт сено." : "Везёт телегу на стройку." : "Возвращается в конюшню.");
    }
}
