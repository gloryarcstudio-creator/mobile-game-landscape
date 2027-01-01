// What to do while something is built or sails by the clock (step U702). The next-step card then only names the time that is left, and
// with clocks of hours (step U499, U700) that is most of the campaign. A line under the card offers one thing that can be done right
// now. First what brings the campaign on: the bank's seals, a wonder, the houses and venues of the stage (the tills have a button of
// their own at the top). When there is none of that, by turns: a better venue, the journal's goal, an animal or a scene the player has
// not looked at yet, a workplace that is not there yet, a bigger store, a resident's wish. EarthTool draws the line, and a touch takes
// the player there.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Meanwhile
    {
        public enum What { None, Seals, Wonder, Build, Improve, Goal, Sight, Trade, Store, Wish, Place, Staff, Way, Fell, Deed, Letter, Peek, Party, Play }
        public What Now; public string Line = "";
        public string Kind = ""; public int K = -1; public Building At;     // what to build; the wonder, the old place, the goal or the notebook's entry; the building it is about

        // step U860: what the line shows: a building, "@" a sign, "&" an old place, "@wonder" a monument, as on the next-step card
        public string Picture => Now == What.Party ? "bunting" : Now == What.Play ? Plays.Picture((Amusements.Do)K) : Now == What.Wonder ? "@wonder" + K : Now == What.Place ? "&" + K : Now == What.Fell ? "lumber" : Now == What.Sight ? "@paw" : Now == What.Wish ? "@people" : Now == What.Goal ? Journal.GOAL_PIC[K] : Now == What.Deed ? Journal.DEED_PIC[K] : Now == What.Letter ? Neighbours.LIST[K].Pic : Now == What.Build || Now == What.Trade ? Kind : At != null ? At.T : "";

        public const double TURN = 75;          // seconds each of those is offered before the next
        static readonly What[] TURNS = { What.Way, What.Staff, What.Improve, What.Goal, What.Peek, What.Play, What.Deed, What.Letter, What.Sight, What.Trade, What.Store, What.Wish };
        static readonly int[] HOUSES = { 1, 3, 5, 7, 9 };                   // the houses of each stage, two more than the next asks for at the end
        static readonly string[] TRADES = { "store", "quarry", "fisher", "sawmill", "farm" };

        public Func<string> Party;              // step U1214: a housewarming or a birthday goes on now: what the line says; null: none
        public Func<int> Keep = () => 0;        // coins the next expedition will ask for: they are not offered to be spent
        public Groundwork Ground; public Notebook Book; public Wishes Wishes; public Journal Journal; public Peeks Peeks; public Amusements Plays;      // Plays: step U1236
        readonly Construction town; int turn = TURNS.Length - 1; double till, clock; readonly Dictionary<string, (long, bool)> room = new Dictionary<string, (long, bool)>();
        public Meanwhile(Construction town) { this.town = town; }

        // whether the card's own step only waits; key is the chapter's (Guide.Phase)
        public static bool Waits(Construction town, string key)
        {
            if (!town.Campaign.Active) return false;
            if (key == "campaign" || key == "port" || key == "boat") return true;
            if (key == "archipelago") return town.TripInfo?.Invoke() is string trip && trip != "";
            var site = Guide.Waiting(town, key); return site != null && site.BuildSince > 0;
        }

        // t: seconds of any clock that only goes forward
        public void Update(double t, string key)
        {
            clock = t; var before = Now; int k = K; Now = What.None; Line = Kind = ""; K = -1; At = null;
            if (Bare(key) || !Waits(town, key) || Party?.Invoke() is string feast && Say(What.Party, feast) || Earned() || Next()) return;
            if (Array.IndexOf(TURNS, before) >= 0 && t < till && Turn(before, k)) return;
            for (int n = 1; n <= TURNS.Length; n++)
            {
                int q = (turn + n) % TURNS.Length; if (!Turn(TURNS[q], -1)) continue;
                turn = q; till = t + TURN; return;
            }
        }

        bool Say(What what, string line) { Now = what; Line = line; return true; }

        // step U887: not a log in the store, and none will come: the lodge gets a worker, or a few trees by the hall are felled for one
        const int TREES = 4;
        public string Label => Now == What.Fell || bare ? "НЕТ ДЕРЕВА" : Now == What.Deed ? "ПОКА ЖДЁТЕ · " + Math.Min(Journal.DeedVals[K], Journal.Deeds[K].N) + " ИЗ " + Journal.Deeds[K].N : "ПОКА ЖДЁТЕ";
        bool bare;
        bool Bare(string key)
        {
            bare = false; var folk = town.Folk; int need = Construction.Kinds["lumber"].Wood; if (!town.Campaign.Active || folk == null || folk.People.Count == 0 || town.Stock.Wood >= need) return false;
            if (folk.WoodComes()) return false; bare = true;
            var lodge = folk.FreeFolk() > 0 ? town.List.Find(b => b.T == "lumber" && b.Done && !b.Ruin && folk.WorkersOf(b) == 0) : null; if (lodge != null) { At = lodge; return Say(What.Staff, "Дать работника: " + Construction.DisplayName(lodge)); }
            int price = Purchase.Missing(town, need, 0, 0); if (price > 0 && price <= town.Stock.Coins) return bare = key != "lumber" && Count("lumber") == 0 && Offer("lumber", "Построить дом лесорубов");      // the logs for it can be bought
            return bare = !folk.Felling() && folk.Fellable(1).Count > 0 && Say(What.Fell, "Срубить деревья у ратуши");
        }
        public bool Fell() => town.Folk.Fell(TREES) > 0;

        bool Earned()
        {
            var c = town.Campaign; int seals = town.ReadySeals(town.NowSeconds());
            if (seals > 0) { At = town.List.Find(b => b.T == "portbank" && b.Done); if (At != null) return Say(What.Seals, seals == 1 ? "Забрать марку в банке" : "Забрать марки в банке"); }
            for (int w = 0; w < IslandCampaign.Wonders.Length; w++) if (c.CanStudy(w)) { K = w; return Say(What.Wonder, "Исследовать: " + IslandCampaign.Wonders[w].Name); }
            var mail = c.Letters; if (mail != null && mail.Open) for (int k = 0; k < Neighbours.LIST.Length; k++) if (mail.State[k] == Neighbours.BACK) { K = k; return Say(What.Letter, "Лодка вернулась из " + Neighbours.LIST[k].From); }      // step U896
            var p = c.Places; if (p == null) return false;                   // step U841: a present that waits, a place nobody has looked at, one that the store can pay for
            for (int stage = 0; stage < 3; stage++) for (int k = 0; k < Mysteries.LIST.Length; k++)
                if (p.Open(k) && p.Stage[k] == (stage == 0 ? Mysteries.READY : stage == 1 ? Mysteries.UNSEEN : Mysteries.KNOWN) && (stage < 2 || p.CanWork(k))) { K = k; return Say(What.Place, (stage == 0 ? "Забрать подарок: " : stage == 1 ? "Осмотреть: " : "Восстановить: ") + Mysteries.LIST[k].Name); }
            return false;
        }

        int Count(string kind) { int n = 0; foreach (var b in town.List) if (b.T == kind && !b.Ruin) n++; return n; }

        // the next building of the stage that is open, paid for and has a place
        bool Next()
        {
            var c = town.Campaign; int stage = Math.Min(c.Stage, HOUSES.Length - 1);
            if (Count("house") < HOUSES[stage] && Offer("house", "Построить ещё один дом")) return true;
            if (c.Used < c.Slots)
            {
                FestivalVenue best = null; int least = 99;
                foreach (var v in IslandCampaign.Venues) if (c.Stage >= v.Stage && Count(v.Key) < least) { least = Count(v.Key); best = v; }
                if (best != null && Offer(best.Key, "Открыть место досуга: " + best.Name)) return true;
            }
            return false;
        }

        // step U860: what is missing for the campaign's own buildings can be bought, and the coins of the next expedition are left
        bool Affordable(string kind) { var d = Construction.Kinds[kind]; int coins = Purchase.Missing(town, d.Wood, d.Planks, d.Stone); return coins > 0 && town.Stock.Coins >= coins + Keep(); }

        bool Offer(string kind, string line, What what = What.Build)
        {
            if (what != What.Build && town.Lack(kind) != "" || !Roomy(kind)) return false; Kind = kind; return Say(what, line);
        }

        // open, paid for (or to be bought) and with a place
        bool Roomy(string kind)
        {
            if (town.LockReason(kind) != "" || town.Lack(kind) != "" && !Affordable(kind)) return false;
            if (!room.TryGetValue(kind, out var r) || r.Item1 != town.Version) room[kind] = r = (town.Version, town.SuggestSpot(kind, out _, out _) || Ground != null && Ground.Suggest(kind) != null);
            return r.Item2;
        }

        bool Needed(Building b)
        {
            if (town.Folk.WorkersOf(b) > 0 || b.T == "explorer" && town.Lands.FoundC) return false; if (town.Folk.Seeks(b.T)) return true; string res = Supplies.From(b.T);
            return res == "" || town.Stock.Get(res) < (res == "furn" || res == "cloth" ? town.GoodsCap() : res == "planks" ? Math.Min(town.StoreCap(), Supplies.PLANKS_REST) : town.StoreCap());
        }

        // the deeds something can be done for at once: it is open, paid for and has a place. What only takes its time (a site, an expedition, the ship) is left out
        public Func<bool> Docked = () => false; public DeedWays.Way Way;       // Docked: the trade ship lies at the pier and what it offers can be paid for
        int deed = -1; double deedsAt = double.NegativeInfinity; long deedsSeen = -1; readonly List<(int k, DeedWays.Way way)> deeds = new List<(int, DeedWays.Way)>();
        void Deeds()
        {
            long now = town.Version * 100003L + Journal.Version; if (now == deedsSeen && clock < deedsAt + 2) return; deedsSeen = now; deedsAt = clock; deeds.Clear(); byte[] reach = null;
            foreach (int k in Journal.DeedOrder()) if (!Journal.DDone[k]) { var way = DeedWays.Of(k, town, town.Lands, town.Land, false, Docked(), reach ??= town.Reach()); if (Doable(way)) deeds.Add((k, way)); }
        }

        bool Doable(DeedWays.Way way)
        {
            switch (way.What)
            {
                case DeedWays.Do.Place: return way.Land > 0 ? town.LockReason(way.Kind) == "" && (town.Lack(way.Kind) == "" || Affordable(way.Kind)) : Roomy(way.Kind);
                case DeedWays.Do.Restore: { var c = Construction.Kinds[way.At.T].Restore; return town.Lack(c[0], c[1], c[2]) == ""; }
                case DeedWays.Do.Improve: { var c = Construction.UpCost(way.At); return town.Lack(c[0], c[1], c[2]) == ""; }
                case DeedWays.Do.Bridge: return town.Stock.Wood >= 8;
                case DeedWays.Do.Raise: case DeedWays.Do.Extend: return town.Stock.Stone >= 8;
                case DeedWays.Do.Decorate: return town.Stock.Wood >= 2;
                case DeedWays.Do.Path: case DeedWays.Do.Lower: case DeedWays.Do.Ship: return true;
                default: return false;
            }
        }

        // k: the entry offered so far, or −1
        int goal;
        bool Turn(What what, int k)
        {
            if (what == What.Way)        // step U887: a building nobody can walk to since the ground round it was shaped
            {
                At = town.Access?.Next(true); return At != null && Say(what, "Проложить подход: " + Construction.DisplayName(At));
            }
            if (what == What.Staff)      // step U886: a workplace that was finished when nobody was free, or whose people were sent away
            {
                if (!town.Campaign.Active || town.Folk == null || town.Folk.FreeFolk() == 0) return false;
                foreach (var b in town.List) if (b.Done && !b.Ruin && Construction.MaxW(b) > 0 && Needed(b)) { At = b; return Say(what, "Дать работника: " + Construction.DisplayName(b)); }
                return false;
            }
            if (what == What.Improve)
            {
                if (town.Stock.Coins < IslandCampaign.FestivalUpgrade + Keep()) return false;
                foreach (var b in town.List)
                {
                    var v = IslandCampaign.Venue(b.T); if (v == null || !b.Done || b.Ruin || b.Lvl >= 2) continue;
                    At = b; return Say(what, "Удвоить доход: " + v.Name);
                }
                return false;
            }
            if (what == What.Peek)       // step U1199: a room the player has never seen
            {
                string kind = null; At = Peeks?.Next(town.List, out kind); return At != null && Say(what, Peeks.Line(kind));
            }
            if (what == What.Play)       // step U1236: a trip, a cast, a pot, a look through the telescope
            {
                if (Plays == null) return false; var it = (Amusements.Do)k; if (k < 0 || !Plays.Can(it)) { var can = Plays.Offers(); if (can.Count == 0) return false; it = can[0]; } K = (int)it; At = Plays.Where(it); return Say(what, Plays.Line(it));
            }
            if (what == What.Trade)
            {
                if (town.Campaign.Stage >= 1) foreach (string t in TRADES) if (Count(t) == 0 && Offer(t, "Построить: " + Construction.Kinds[t].Name, what)) return true;
                return false;
            }
            if (what == What.Store)
            {
                if (town.Folk == null || !town.Folk.FullOf("lumber") && !town.Folk.FullOf("quarry")) return false;
                foreach (var b in town.List)
                {
                    if (b.T != "store" || !b.Done) continue; var up = Construction.UpCost(b); if (up == null || town.Lack(up[0], up[1], up[2]) != "") continue;
                    At = b; return Say(what, "Склад полон: улучшить его");
                }
                return false;
            }
            if (what == What.Goal)
            {
                if (Journal == null || Journal.GoalIdx() < 4) return false; int g = k >= 4 && !Journal.GoalDone(k) && Journal.Why(k) == "" ? k : Journal.GoalAfter(goal);   // step U708: any goal that can be worked at, by turns
                if (g < 0) return false; K = goal = g; string s = Journal.Goals[g].T; int cut = s.IndexOf(':'); return Say(what, cut > 0 ? s.Substring(0, cut) : s);
            }
            if (what == What.Deed)       // step U895: whoever keeps up with the goals had nothing in this line for the days of the expeditions, though the journal was full of deeds
            {
                if (Journal == null || town.Campaign.Stage < IslandCampaign.Chapters.Length - 1 && Journal.GoalAfter(goal) >= 0) return false; Deeds(); if (deeds.Count == 0) return false;
                int at = k >= 0 ? deeds.FindIndex(d => d.k == k) : -1; if (at < 0) at = k >= 0 ? 0 : (deeds.FindIndex(d => d.k == deed) + 1) % deeds.Count; K = deed = deeds[at].k; Way = deeds[at].way; At = Way.At; return Say(what, Journal.Deeds[K].T);
            }
            if (what == What.Letter)     // step U896: a letter whose goods lie in the store
            {
                var mail = town.Campaign.Letters; if (mail == null || !mail.Open) return false; bool Can(int q) => mail.State[q] == Neighbours.ASKS && mail.Lack(q) == ""; int at = k >= 0 && k < Neighbours.LIST.Length && Can(k) ? k : -1;
                for (int q = 0; q < Neighbours.LIST.Length && at < 0; q++) if (Can(q)) at = q; if (at < 0) return false; K = at; return Say(what, mail.Wants(at));
            }
            if (what == What.Wish) { if (Wishes?.Now == null) return false; string s = Wishes.Now.t; int cut = s.IndexOf(':'); return Say(what, cut > 0 ? s.Substring(0, cut) : s); }
            if (Book == null) return false;
            K = k >= 0 && Book.GoesOn(k) ? k : Book.Nearest(); return K >= 0 && Say(what, "Посмотреть: " + Book.List[K].n);
        }
    }
}
