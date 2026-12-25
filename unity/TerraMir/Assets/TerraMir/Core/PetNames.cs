// Step U866: the dogs, cats, cows and sheep of the settlement have names, and the player may give them others. The page knew the dogs' only. There are always as many of a kind and each keeps its coat,
// so a name goes by the kind and the place among them. Saved is what the player has given.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    [Serializable] public sealed class PetName { public int kind, k; public string nm; }

    public static class PetNames
    {
        public const int DOG = 0, CAT = 1, COW = 2, SHEEP = 3;
        static readonly string[] ENTRY = { "dog", "cat", "cow106", "sheep" };           // the entries of the notebook with which they are touched
        // cats in the order of their coats: ginger, grey, black, white, brown, cream
        static readonly string[][] BORN = { Doings.DOG_NM, new[] { "Рыжик", "Дымка", "Уголёк", "Снежка", "Каштан", "Сливка" }, new[] { "Зорька", "Бурёнка", "Звёздочка", "Ромашка" },
            new[] { "Кудряшка", "Тучка", "Снежок", "Бяша", "Пушинка", "Клубок", "Белянка", "Варежка", "Зефир", "Облачко" } };
        static readonly Dictionary<int, string> own = new Dictionary<int, string>();

        static string Born(int kind, int k) => BORN[kind][k % BORN[kind].Length];
        public static string Name(int kind, int k) => own.Count > 0 && own.TryGetValue(kind * 100 + k, out string s) ? s : Born(kind, k);
        public static bool Given(int kind, int k) => own.ContainsKey(kind * 100 + k);
        public static bool Taken(int kind, int k, string name)
        {
            for (int q = 0; q < BORN.Length; q++) for (int n = 0; n < BORN[q].Length; n++) if ((q != kind || n != k) && string.Equals(Name(q, n), name, StringComparison.OrdinalIgnoreCase)) return true; return false;
        }
        // an empty name, or the one it was born with, takes the given one away
        public static void Rename(int kind, int k, string name) { name = Wardrobe.Clean(name); if (name == "" || name == Born(kind, k)) own.Remove(kind * 100 + k); else own[kind * 100 + k] = name; }
        public static void Clear() => own.Clear();

        public static PetName[] Save()
        {
            if (own.Count == 0) return null; var keys = new List<int>(own.Keys); keys.Sort(); return keys.ConvertAll(q => new PetName { kind = q / 100, k = q % 100, nm = own[q] }).ToArray();
        }
        public static void Load(PetName[] from)
        {
            own.Clear(); if (from != null) foreach (var p in from) if (p != null && p.kind >= 0 && p.kind < BORN.Length && p.k >= 0 && p.k < BORN[p.kind].Length && !string.IsNullOrEmpty(p.nm)) Rename(p.kind, p.k, p.nm);
        }

        // whom the finger has met: the entry of the notebook tells the kind, the place the animal; −1: none of the settlement's own
        public static int At(string entry, double x, double z, Dogs dogs, Cats cats, Cows cows, Flock sheep, out int kind)
        {
            kind = Array.IndexOf(ENTRY, entry); int best = -1; double near = .6;
            void Meet(int k, bool ok, double px, double pz) { if (!ok) return; double dx = px + TerraMath.Wdx(px, pz) - x, dz = pz + TerraMath.Wdz(px, pz) - z, d = dx * dx + dz * dz; if (d < near) { near = d; best = k; } }
            if (kind == DOG && dogs != null) foreach (var d in dogs.List) Meet(d.K, d.C >= 0 && d.Ok, d.X, d.Z);
            if (kind == CAT && cats != null) for (int k = 0; k < cats.List.Count; k++) Meet(k, cats.List[k].B != null && cats.List[k].Ok, cats.List[k].X, cats.List[k].Z);
            if (kind == COW && cows != null) for (int k = 0; k < cows.List.Count; k++) Meet(k, cows.List[k].B != null && cows.List[k].Ok, cows.List[k].X, cows.List[k].Z);
            if (kind == SHEEP && sheep != null) for (int k = 0; k < sheep.List.Count; k++) Meet(k, sheep.List[k].B != null && sheep.List[k].Ok, sheep.List[k].X, sheep.List[k].Z);
            return best;
        }

        static bool Goes(double x, double z, double tx, double tz) => TerraMath.JsHypot(tx - x, tz - z) > .05;
        public static string Now(Cat c) => "Кошка. " + (c.Walk ? "Идёт по своим делам." : "Сидит у дома и щурится.");
        public static string Now(Cow c) => "Корова. " + (c.Milk == 2 ? "Её доят." : c.Milk == 1 ? "Идёт на дойку." : c.Moo > 0 ? "Мычит." : Goes(c.X, c.Z, c.Tx, c.Tz) ? "Бредёт по лугу." : "Щиплет траву.");
        public static string Now(Sheep s) => "Овца. " + (s.Shorn > .6 ? "Её только что остригли." : s.Shorn > 0 ? "Отращивает новую шерсть." : Goes(s.X, s.Z, s.Tx, s.Tz) ? "Идёт за травой посочнее." : "Щиплет траву.");
    }
}
