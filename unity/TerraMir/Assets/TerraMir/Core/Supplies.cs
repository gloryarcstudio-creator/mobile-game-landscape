// Step U707: the settlement's stores as the «Запасы» sheet shows them: how much of each good there is and fits, who brings it, and the one thing that
// helps now: build the workplace it comes from, send a free resident there, look at the site, or make more room. Goods come from Folk.RES_OF's workplaces,
// furniture and cloth from the carpenter's and the weaver's; the sawmill rests at twenty planks (Folk.PROC).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Supply
    {
        public enum Do { None, Build, Show, Worker }
        public string Res, Name, Line = "", Kind = "";   // Kind: the workplace to build
        public int Have, Cap, Workers, Places;
        public Building At; public Do Act; public bool Can = true;
        public double Part => Cap > 0 ? Math.Min(1, Have / (double)Cap) : 0;
        public bool Full => Cap > 0 && Have >= Cap;
    }

    public static class Supplies
    {
        public const int PLANKS_REST = 20;
        static readonly string[] RES = { "wood", "stone", "food", "planks", "furn", "cloth" }, NAME = { "Дерево", "Камень", "Еда", "Доски", "Мебель", "Ткань" }, KIND = { "lumber", "quarry", "gather", "sawmill", "carpenter", "weaver" };

        public static string NameOf(string res) { int k = Array.IndexOf(RES, res); return k < 0 ? res : NAME[k]; }

        // what a workplace gives, "" when nothing for the stores
        public static string From(string t) => t == "carpenter" ? "furn" : t == "weaver" ? "cloth" : Folk.RES_OF.TryGetValue(t, out string r) ? r : "";

        public static List<Supply> Of(Construction town)
        {
            var L = new List<Supply>(); int free = town.Folk != null ? town.Folk.FreeFolk() : 0; bool full = false;
            for (int k = 0; k < RES.Length; k++)
            {
                var s = new Supply { Res = RES[k], Name = NAME[k], Have = town.Stock.Get(RES[k]), Cap = k < 4 ? town.StoreCap() : town.GoodsCap() }; L.Add(s); full |= k < 4 && s.Full; Building site = null; int works = 0, spare = 0;
                foreach (var b in town.List)
                {
                    if (b.Ruin || From(b.T) != s.Res) continue; if (!b.Done) { if (site == null || b.Prog > site.Prog) site = b; continue; }
                    int w = town.Folk != null ? town.Folk.WorkersOf(b) : 0, max = Construction.MaxW(b); works++; s.Workers += w; s.Places += max; if (max - w > spare) { spare = max - w; s.At = b; }
                }
                if (works == 0 && site == null && s.Full) { s.Line = "запас полон"; continue; }
                if (works == 0) { Missing(town, s, site, KIND[k], k < 3 ? "некому добывать" : "некому делать"); continue; }
                bool rest = s.Full || s.Res == "planks" && s.Have >= PLANKS_REST;
                s.Line = s.Full ? "запас полон" : rest ? "досок достаточно" : s.Workers == 0 ? "никто не работает" : "работают " + s.Workers + " из " + s.Places;
                if (!rest && spare > 0) { s.Act = Supply.Do.Worker; s.Can = free > 0; if (!s.Can) s.Line += ", свободных нет"; }
            }
            L.Insert(full ? 0 : L.Count, Store(town, full)); return L;   // first when it is what the settlement lacks
        }

        static void Missing(Construction town, Supply s, Building site, string kind, string line)
        {
            if (site != null) { s.At = site; s.Act = Supply.Do.Show; s.Line = site.BuildSince > 0 ? "строится, осталось " + Construction.LeftText(town.LeftSeconds(site)) : "ждёт строителей"; return; }
            string why = town.LockReason(kind); s.Kind = kind; if (why == "") { s.Act = Supply.Do.Build; s.Line = line; } else s.Line = char.ToLowerInvariant(why[0]) + why.Substring(1);
        }

        // the store itself: the one that can be made larger, or another one
        static Supply Store(Construction town, bool full)
        {
            var s = new Supply { Res = "store", Name = "Склад" }; Building site = null, up = null; foreach (var b in town.List) if (b.T == "store" && !b.Ruin) { if (!b.Done) site = b; else if (up == null && Construction.UpCost(b) != null) up = b; }
            string line = (full ? "места не хватает" : "места хватает") + ", по " + town.StoreCap() + " каждого";
            if (site == null && up != null) { s.At = up; s.Act = Supply.Do.Show; s.Line = line; return s; }
            Missing(town, s, site, "store", line); return s;
        }
    }
}
