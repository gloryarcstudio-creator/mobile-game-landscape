// Step U716: what the card of a touched resident says in the campaign: what they are doing, where they work and live, what they have asked for, and what can be
// done: go with them, look at the house or the workplace, send this very resident to work where hands are wanted, or let them go. The page has one line for it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class ResidentCard
    {
        public enum Do { Follow, Home, Work, Wish, Employ, Dismiss, About, Stroll, Kite, Seek }
        public struct Act { public Do What; public string Text; public bool First; public Building At; }
        public const int JOBS = 2;                     // so many workplaces are offered
        public const string ABOUT = "Подробнее";       // step U1212: their own page (Core/Lifestory), where «Имя и наряд» of step U854 is too
        public const string STROLL = "Пройтись";       // step U875: Core/Stroll

        static readonly Dictionary<string, string> WORK = new Dictionary<string, string>
        {
            { "lumber", "Рубить лес" }, { "quarry", "Добывать камень" }, { "gather", "Собирать еду" }, { "fisher", "Ловить рыбу" }, { "farm", "Работать на ферме" }, { "sawmill", "Пилить доски" },
            { "carpenter", "Делать мебель" }, { "weaver", "Ткать ткань" }, { "bakery", "Печь хлеб" },
        };

        public string Name, Line = "", Note = "";
        public Building Home;
        public readonly List<Act> Acts = new List<Act>();

        // now: Doings.Now; home: the house they live in or null; with: the camera goes with them; wish: what is asked for just now, or null
        public static ResidentCard Of(int k, Folk.Person f, Construction town, string now, Building home, bool with, Wish wish)
        {
            var c = new ResidentCard { Name = Folk.Name(k), Line = Upper(now), Home = home }; bool asks = wish != null && wish.who == c.Name;
            c.Note = asks ? wish.t : (f.Role != null ? "Работает: " + Low(Construction.DisplayName(f.Role)) : "Без постоянной работы, помогает на стройках") + ". " + (home != null ? "Живёт: " + Low(Construction.DisplayName(home)) : "Живёт у ратуши") + ".";
            if (asks) c.Add(Do.Wish, "Показать просьбу", true); c.Add(Do.Follow, with ? "Не следить" : "Следить", !with && !asks); if (!with) c.Add(Do.Stroll, STROLL);   // the wish first of all, and nothing of work beside it
            if (f.Role != null) { c.Add(Do.Work, "Где работает", false, f.Role); if (home != null) c.Add(Do.Home, "Где живёт", false, home); if (!asks) { c.Add(Do.Dismiss, "Освободить", false, f.Role); c.Add(Do.About, ABOUT); } return c; }
            if (home != null) c.Add(Do.Home, "Где живёт", false, home); if (asks) return c; foreach (var b in Wanted(town, f)) c.Add(Do.Employ, Job(b), false, b); c.Add(Do.About, ABOUT); return c;
        }

        public static bool Inside(Kids.Kid h) => h.St == "in" && h.Grow < .5;     // gone into the house for the rain or the night
        public static string Job(Building b) => WORK.TryGetValue(b.T, out string to) ? to : "На работу: " + Low(Construction.DisplayName(b));
        // a child: what it plays at and where it lives
        // kite: the player's kite can be flown now (step U1239)
        public static ResidentCard Of(Kids.Kid h, string now, bool with, bool kite = false, bool seek = false)
        {
            bool inside = Inside(h);
            var c = new ResidentCard { Name = Doings.NameOf(h), Line = inside ? "Дома" : Upper(now), Home = h.B, Note = h.B != null ? "Живёт: " + Low(Construction.DisplayName(h.B)) + "." : "" };
            if (with || !inside) c.Add(Do.Follow, with ? "Не следить" : "Следить", !with); if (!with && !inside) c.Add(Do.Stroll, STROLL); if (kite) c.Add(Do.Kite, "Запустить змея"); if (seek) c.Add(Do.Seek, "В прятки"); if (h.B != null) c.Add(Do.Home, "Где живёт", false, h.B); c.Add(Do.About, ABOUT); return c;
        }

        // the workplaces with a place free whose good there is least of; of several of a kind the nearest
        public static List<Building> Wanted(Construction town, Folk.Person f)
        {
            var best = new Dictionary<string, Building>(); if (town.Folk == null) return new List<Building>();
            foreach (var b in town.List)
            {
                if (!b.Done || b.Ruin || Supplies.From(b.T) == "" || town.Folk.WorkersOf(b) >= Construction.MaxW(b) || town.Lands.Hidden(town.Land.Idx(b.I, b.J)) || Part(town, b.T) >= 1) continue;
                if (!best.TryGetValue(b.T, out var o) || Off(f, b) < Off(f, o)) best[b.T] = b;
            }
            var L = new List<Building>(best.Values); L.Sort((a, b) => { int d = Part(town, a.T).CompareTo(Part(town, b.T)); return d != 0 ? d : string.CompareOrdinal(a.T, b.T); }); if (L.Count > JOBS) L.RemoveRange(JOBS, L.Count - JOBS); return L;
        }

        // how full the store is of what the workplace gives; the sawmill rests at twenty planks
        static double Part(Construction town, string t)
        {
            string res = Supplies.From(t); int have = town.Stock.Get(res), cap = res == "furn" || res == "cloth" ? town.GoodsCap() : town.StoreCap(); if (res == "planks") cap = Math.Min(cap, Supplies.PLANKS_REST); return cap <= 0 ? 1 : have / (double)cap;
        }
        static double Off(Folk.Person f, Building b) => (b.I + 1 - f.X) * (b.I + 1 - f.X) + (b.J + 1 - f.Z) * (b.J + 1 - f.Z);

        void Add(Do what, string text, bool first = false, Building at = null) => Acts.Add(new Act { What = what, Text = text, First = first, At = at });
        static string Low(string s) => s == "" ? s : char.ToLowerInvariant(s[0]) + s.Substring(1);
        public static string Upper(string s) => string.IsNullOrEmpty(s) ? "" : char.ToUpperInvariant(s[0]) + s.Substring(1);
    }
}
