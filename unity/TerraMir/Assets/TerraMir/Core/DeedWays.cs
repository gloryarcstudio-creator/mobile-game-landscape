// Step U838: what «Показать» does beside a deed in the journal: the building to look at, the place to build on, the tool to take up, the land on the chart.
// Nothing where the player can only wait, or where what is needed is still closed.
using System;

namespace TerraMir.Core
{
    public static class DeedWays
    {
        public enum Do { None, Place, Restore, Improve, Watch, Decorate, Path, Bridge, Raise, Lower, Extend, Wish, Finds, Chart, Ship }
        public struct Way { public Do What; public string Kind, Say, Why; public Building At; public int Land, Cell; }   // Land: the one to show on the chart, or (step U858) the one to build on; Cell: where to look, or -1; Say: what to do there; Why: where nothing can be done, what is lacking

        static Way Tool(Do what, string say = "", int cell = -1) => new Way { What = what, Say = say, Land = -1, Cell = cell };
        static Way None(string why = "") { var w = Tool(Do.None); w.Why = why; return w; }
        static Way At(Do what, Building b, string say = "") { var w = Tool(what, say); w.At = b; return w; }
        static Way Chart(int land) { var w = Tool(Do.Chart); w.Land = land; return w; }
        static Way Place(string kind) { var w = Tool(Do.Place); w.Kind = kind; return w; }

        // step U884: the same for a collection of finds that is not whole yet: whoever brings its pieces, or where they are dug up
        const int FINDS = 100;
        static readonly string[] OLD = { "mill", "garden", "oldq", "light", "pavil", "tower", "obs", "manor", "fort", "lodge", "terem", "apiary", "birdst" };
        public static Way OfFinds(int s, Construction sites, Lands lands, LandShape land, byte[] reach = null) => Of(FINDS + s, sites, lands, land, false, false, reach);

        // k: the deed's place in Journal.Deeds; wish: somebody asks for something now; docked: the trade ship lies at the pier; reach: Construction.Reach() where it is known already (whoever asks for all of them)
        public static Way Of(int k, Construction sites, Lands lands, LandShape land, bool wish, bool docked, byte[] reach = null)
        {
            // step U858: whether builders can walk to it; the observatory's islet and the old places of the new lands need a bridge first
            bool Near(Building b) => sites.Reached(b, reach ??= sites.Reach()); Way Bridge(Building b) { if (sites.Access?.To(b) != null) return At(Do.Watch, b); var w = At(Do.Bridge, b); w.Cell = land.Idx(b.I, b.J); return w; }
            // the first of these kinds that does not stand yet: its building site, or a place for it
            Way Build(params string[] kinds)
            {
                Building going = null; string lack = "";
                foreach (string t in kinds)
                {
                    if (Journal.Stands(sites, t)) continue;
                    var site = sites.List.Find(b => !b.Ruin && Journal.Is(b, t)); if (site != null) { if (going == null) going = site; continue; }
                    string why = sites.LockReason(t); if (why.Length == 0) return Place(t); if (lack == "") lack = kinds.Length > 1 ? Construction.Kinds[t].Name + ": " + char.ToLowerInvariant(why[0]) + why.Substring(1) : why;
                }
                return going != null ? At(Do.Watch, going) : None(lack);
            }
            // the first forgotten place of these that can be seen; for one on a land not open yet, the land
            Way Mend(params string[] kinds)
            {
                foreach (string t in kinds) { var ruin = sites.List.Find(b => b.T == t && b.Ruin && !lands.Hidden(land.Idx(b.I, b.J))); if (ruin != null) return Near(ruin) ? At(Do.Restore, ruin, "Нажмите «Восстановить» в панели руин") : Bridge(ruin); }
                foreach (string t in kinds) { var site = sites.List.Find(b => b.T == t && !b.Ruin && !b.Done); if (site != null) return site.Nb > 0 || Near(site) ? At(Do.Watch, site) : Bridge(site); }
                foreach (string t in kinds) { var ruin = sites.List.Find(b => b.T == t && b.Ruin); if (ruin == null) continue; int region = land.Region[land.Idx(ruin.I, ruin.J)]; if (region > 0 && !lands.LandOpen(region)) return Chart(region); }
                return None(sites.List.Exists(b => b.Ruin && Array.IndexOf(kinds, b.T) >= 0) ? "Это место ещё скрыто облаками" : "");
            }
            Way Better(Predicate<Building> fits, string say, string why)
            {
                Building best = null;
                foreach (var b in sites.List) if (b.Done && !b.Ruin && fits(b) && Construction.UpCost(b) != null && (best == null || b.Lvl > best.Lvl)) best = b;
                return best == null ? None(why) : At(Do.Improve, best, say);
            }
            // an old hoard shows as a dark patch on the ground
            Way Buried()
            {
                int under = -1;      // step U885: first one that can be dug at once; one with something standing on it only when no other is left
                for (int c = 0; c < land.N; c++) if (land.Secret[c] != 0 && !lands.Hidden(c)) { if (land.Obj[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && land.BridgeEnd[c] == 0) return Tool(Do.Lower, "Тёмное пятно на земле: здесь что-то зарыто. Опустите это место", c); if (under < 0) under = c; }
                return under >= 0 ? Tool(Do.Lower, Construction.NatObj(land.Obj[under]) ? "Здесь что-то зарыто. Сначала расчистите место, потом опустите землю" : "Здесь что-то зарыто. Сначала уберите то, что стоит сверху, потом опустите землю", under) : None("Остальные лежат под облаками");
            }
            // step U858: homes on a new land. Once it is open the button takes up a house at a good place there (before, it led to the chart, where nothing more could be done)
            Way Settle(int region, int homes)
            {
                if (!lands.LandOpen(region)) return Chart(region); int n = 0; Building site = null;
                foreach (var b in sites.List) if (b.T == "house" && land.Region[land.Idx(b.I, b.J)] == region) { n++; if (!b.Done && site == null) site = b; }
                if (n >= homes) return site != null ? At(Do.Watch, site) : None(); string why = sites.LockReason("house"); if (why.Length > 0) return None(why); var way = Place("house"); way.Land = region; return way;
            }
            // a workplace whose people bring finds: one that has somebody at work, else one that waits for people, else a place to build it
            Way Crew(string kind, string say)
            {
                Building best = null; int most = -1; foreach (var b in sites.List) if (b.T == kind && b.Done && !b.Ruin) { int n = sites.Folk != null ? sites.Folk.WorkersOf(b) : 0; if (n > most) { most = n; best = b; } }
                return best == null ? Build(kind) : At(Do.Watch, best, most > 0 ? say : "Здесь никто не работает: нажмите «+»");
            }
            Way Open(params int[] which) { foreach (int n in which) if (!lands.LandOpen(n)) return Chart(n); return None(); }

            switch (k)
            {
                case 0: case 8: { string why = sites.LockReason("house"); return why.Length == 0 ? Place("house") : None(why); }
                case 1: return Tool(Do.Decorate);
                case 2: return Tool(Do.Path, "Проведите пальцем по земле от дома к дому");
                case 3: return Tool(Do.Bridge, "Ведите мост от берега к берегу");
                case 4: return Buried();
                case 5: return Better(b => b.T != "house" && b.T != "market" && Math.Max(1, b.Lvl) < 2, "Нажмите «Улучшить» в панели здания", "Сначала постройте ещё одно рабочее здание");
                case 6: return Better(b => b.T == "house", "Нажмите «Улучшить» в панели дома", "Сначала постройте ещё один жилой дом");
                case 7:                                                        // a house of each style is built, then made better: that is the second design
                {
                    var next = Build(Journal.EachKind); if (next.What == Do.Place) return next;
                    var better = Better(b => b.T == "house" && b.Lvl < 2 && !sites.List.Exists(o => o.T == "house" && o.Lvl >= 2 && (o.Style ?? "cottage") == (b.Style ?? "cottage")), "Нажмите «Улучшить» в панели дома", "");
                    return better.What != Do.None ? better : next;
                }
                case 9: return Tool(Do.Extend, "Ведите пальцем от берега в воду: суша прирастёт");
                case 10: return Tool(Do.Lower, "Проведите пальцем по земле и опустите её до воды");
                case 11: return Tool(Do.Raise, "Поднимите одно место дважды: холм растёт по уровню за раз");
                case 12: return wish ? Tool(Do.Wish) : None("Жители попросят сами, когда им что-то понадобится");
                case 13: return Mend("light", "pavil", "tower");
                case 14: return docked ? Tool(Do.Ship) : None("Диковины привозит торговый корабль");
                case 16: case 17: return Tool(Do.Finds);
                case 18: { var isle = Mend("obs"); if (isle.What == Do.None && !lands.FoundD && sites.List.Exists(b => b.T == "tower" && b.Ruin)) isle.Why = "Островок видно со смотровой башни: сначала восстановите её"; return isle; }
                case 19: return Build("shipyard");
                case 20: return Open(Voyage.ORDER);
                case 21: return Settle(1, 1);
                case 22: return Mend("manor", "fort", "lodge");
                case 23: return Build("school", "windmill");
                case 24: return Build("inn", "stable");
                case 25: return Chart(4);
                case 26: { var home = Settle(4, 3); if (home.What == Do.Place || home.What == Do.Chart) return home; var old = Mend("terem"); return old.What != Do.None ? old : home; }
                case 27: return Build("nhall");
                case 28: return Build("boats");
                case 29: { var home = sites.List.Find(b => b.T == "house" && b.Done && !b.Ruin); return home == null ? None("Сначала постройте жилой дом") : Tool(Do.Path, "Соедините дома дорожками: считаются участки в двух шагах от стен", land.Idx(home.I, home.J)); }
                case 30: return Tool(Do.Decorate, "Сначала поднимите землю, потом ставьте на неё украшения");
                case 31: return Tool(Do.Lower, "Опускайте берег у самого моря: вода зайдёт следом");
                case 32: return Open(5, 6);
                case 33: return Settle(5, 1);
                case 34: return Mend("apiary", "birdst");
                case 35: return Open(7, 8);
                case 36: return Settle(7, 2);
                case FINDS: { var hoard = Buried(); return hoard.What != Do.None ? hoard : Tool(Do.Lower, "Опускайте землю: монеты попадаются тем, кто копает"); }
                case FINDS + 1:
                {
                    var old = Mend(OLD); if (old.What == Do.Restore || old.What == Do.Watch || old.What == Do.Bridge) return old;
                    string why = sites.LockReason("house"); return why.Length == 0 ? Place("house") : None(why);
                }
                case FINDS + 2: return Crew("fisher", "Ракушки попадаются рыбакам в сетях");
                case FINDS + 3: return Crew("lumber", "Перья лесорубы находят под деревьями");
                case FINDS + 4: return Crew("quarry", "Камни каменотёсы находят в породе");
                default: return None();                                        // time passes by itself
            }
        }
    }
}
