// Step U1199: what of the island's houses the player has seen from within (steps U1187 to U1198). Many never touch the button «Заглянуть»: while a clock runs the line «Пока ждёте» (Core/Meanwhile) offers
// the kinds that nobody has looked into yet, «Другой дом» goes to them first, and «Что нового» leads straight to the room it tells of.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Peeks
    {
        // in the order they are offered: the hall stands from the beginning
        public static readonly string[] KINDS = { "hall", "house", Fableyard.KIND, Ringyard.KIND, Grovetable.KIND, Vatyard.KIND, Marketstall.KIND, Shipwrights.KIND, "inn", "bakery", "carpenter", "weaver", "school", "light", "nhall", "museum", "hut", "windmill", "obs", "stable", "tools", "sawmill", "store", "portbank", Teahouse.KIND, Wayboard.KIND, Cruise.KIND, Shorecast.KIND };
        static readonly string[] LINES = { "в Дом управления", "в жилой дом", "во Двор сказителей", "на площадку для колец", "в праздничную рощу", "на ярмарку ткачей", "на рынок", "на верфь", "на постоялый двор", "в пекарню", "в столярную", "в ткацкую", "на урок в школу", "в старый маяк", "в Народный дом", "в кабинет находок", "в круглую хижину", "в ветряную мельницу", "в обсерваторию", "в конюшню", "в кузницу", "на лесопилку", "на склад", "в портовый банк", "в чайную", "в лагерь исследователей", "", "" };
        public static string Line(string kind) => kind == Cruise.KIND ? "Прокатиться под парусом" : kind == Shorecast.KIND ? "Порыбачить с берега" : "Заглянуть " + LINES[Array.IndexOf(KINDS, kind)];
        // round: a hut of palm leaves; null: a building nobody can look into
        public static string Kind(Building b, bool round) { string kind = b == null ? null : b.T == "house" && round ? "hut" : b.T; return Array.IndexOf(KINDS, kind) < 0 ? null : kind; }

        // step U1241: what is a house or a yard, and not a trip or a cast of the rod; how many kinds of them there are and how many were looked into
        public static bool Room(string kind) => kind != null && kind != Cruise.KIND && kind != Shorecast.KIND; public static readonly int ROOMS = Array.FindAll(KINDS, Room).Length; public int Rooms => Array.FindAll(KINDS, k => Room(k) && seen.Contains(k)).Length;

        readonly HashSet<string> seen = new HashSet<string>();
        public Peeks(string saved = "") { foreach (string k in (saved ?? "").Split(',')) if (Array.IndexOf(KINDS, k) >= 0) seen.Add(k); }
        public string Saved => string.Join(",", Array.FindAll(KINDS, seen.Contains));
        public int Count => seen.Count;
        public bool New(string kind) => Array.IndexOf(KINDS, kind) >= 0 && !seen.Contains(kind);
        public bool Note(string kind) => New(kind) && seen.Add(kind);

        public Func<Building, string> Inside = b => null;      // the kind of a building that can be looked into now
        public Func<Building, bool> Home = b => false;         // somebody is at home there

        // a building of this kind, before the others one where somebody is; null: there is none
        public Building Find(IEnumerable<Building> list, string kind) { Building any = null; foreach (var b in list) if (Inside(b) == kind) { if (Home(b)) return b; any ??= b; } return any; }
        // the first kind that was not looked into and stands somewhere
        public Building Next(IEnumerable<Building> list, out string kind) { foreach (string k in KINDS) if (New(k) && Find(list, k) is Building b) { kind = k; return b; } kind = null; return null; }
        // «Другой дом»: the last eight houses are not gone back to, or all but one where there are fewer. Before step U1199 the button did nothing in a settlement that has only its hall
        const int LATELY = 8; readonly Queue<Building> lately = new Queue<Building>();
        public Building Other(Building from, List<Building> list, Func<Building, double> far)
        {
            var all = list.FindAll(b => Inside(b) != null && b.T != Cruise.KIND && b.T != Shorecast.KIND); lately.Enqueue(from); while (lately.Count > Math.Max(0, Math.Min(LATELY, all.Count - 1))) lately.Dequeue(); Building best = null; double least = double.PositiveInfinity;
            foreach (var b in all) { if (b == from || lately.Contains(b)) continue; double d = far(b) + (Home(b) ? 0 : 30) - Draw(b); if (d < least) { least = d; best = b; } }
            return best;
        }
        // how much nearer than it is a house counts for «Другой дом», in cells
        public double Draw(Building b) => New(Inside(b)) ? 22 : 0;
    }
}
