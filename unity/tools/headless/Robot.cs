// robot=days[,minutes,times] (minutes may have a fraction): a player who starts a new game and does what the card «Следующий шаг» and the campaign's goals ask for, so many
// times a day for so many minutes (default 4 times 10 minutes), the game closed in between. It writes down when each thing was built, opened or
// reached, what it waited for and where it could go no further. Coins buy what is short (Core/Purchase; timber=0: never); skip=1: coins left over end
// the building clocks; ads=1: the daily ads take their half hour off the longest clock. session=n plays only the n-th time of all (from 0) from the
// save that the one before has left (with save=1 from the second on): robot.sh goes through them one by one, so the game is really closed in between. With shot= the picture is of the moment it stops playing.
using System; using System.Collections.Generic; using System.Linq; using UnityEngine; using TerraMir; using TerraMir.Core;
static partial class Robot
{
    static LandView v; static Construction S; static IslandCampaign C; static Stock K; static double play; static long now, began; static int day; static readonly Dictionary<string, double> waits = new Dictionary<string, double>(); static string wait = ""; static readonly Dictionary<string, double> offers = new Dictionary<string, double>();
    static readonly HashSet<string> said = new HashSet<string>();
    static string At() { long s = now - began; return $"day {s / 86400 + 1} {(s % 86400 / 3600 + 8) % 24:00}:{s % 3600 / 60:00}, played {(int)(play / 60),4} min"; }
    static void Say(string what) => Console.WriteLine($"{At()}  {what}   [wood {K.Wood} stone {K.Stone} food {K.Food} planks {K.Planks} coins {K.Coins} seals {K.Seals} amber {K.Amber}; {v.Folk.People.Count} of {S.PopCap()} residents, {S.HouseN()} houses]");
    static void Once(string what) { if (said.Add(what)) Say(what); }
    static int Count(string t) => S.List.Count(b => b.T == t && !b.Ruin);
    // step U859: what is missing is bought when the coins are there (timber=0: never)
    static bool Fill(int wood, int planks, int stone, string what) { int coins = Purchase.Missing(S, wood, planks, stone); if (!buys || coins <= 0 || coins > K.Coins - (Eager ? v.Meanwhile.Keep() : 0)) return false; Say("buys for " + what + ": " + Purchase.BuyMissing(S, wood, planks, stone)); return true; }
    static bool buys = true;
    // the thing is placed when it is open, there are goods for it and a place; what is short is waited for
    static bool Want(string kind, bool timber)
    {
        if (S.LockReason(kind) is string l && l != "") { wait = kind + ": " + l; return false; }
        if (S.Lack(kind) != "")
        {
            var d = Construction.Kinds[kind]; Fill(d.Wood, d.Planks, d.Stone, kind);
            if (d.Stone > K.Stone && kind != "quarry" && Count("quarry") == 0) return Want("quarry", timber); if (d.Planks > K.Planks && kind != "sawmill" && Count("sawmill") == 0) return Want("sawmill", timber);
            if (S.Lack(kind) != "") { wait = kind + ": " + S.Lack(kind); return false; }
        }
        if (!S.SuggestSpot(kind, out int i, out int j))
        {
            if (v.Groundwork != null && v.Groundwork.Orders.Count > 0) { wait = "the ground for " + v.Groundwork.Orders[0].Kind; return false; }      // step U885
            if (v.Groundwork?.Suggest(kind) is Groundwork.Plan p) { string lack = v.Groundwork.Lack(p); if (lack != "") { wait = "the ground for " + kind + ": " + lack; return false; } bool ok = v.Groundwork.Order(p); wait = "the ground for " + kind; if (ok) Say($"has a place made ready for {kind} at {p.I},{p.J}: {v.Groundwork.Words(p)}"); return ok; }
            wait = kind + ": NO PLACE"; if (said.Add("no place for " + kind)) Say("no place for " + kind + ": " + WhyNowhere(kind)); return false;
         }
        var b = S.Place(i, j, kind); if (b == null) { wait = kind + ": refused"; Once("refused: " + kind); return false; }
        Say($"places {kind} at {i},{j}, {Construction.LeftText(S.LeftSeconds(b))}"); return true;
    }
    static void Act(bool timber, bool skip, bool ads)
    {
        wait = ""; if (C.Ready(now) > 0) C.CollectAll(); if (S.ReadySeals(now) > 0) S.CollectSeals();
        for (int w = 0; w < 3; w++) if (C.Study(w)) Say("studies " + IslandCampaign.Wonders[w].Name);
        var P = C.Places; for (int o = 0; P != null && o < Mysteries.LIST.Length; o++)      // step U841: what is left over goes into the old places
        {
            string name = Mysteries.LIST[o].Name; if (P.Study(o)) Say("looks at " + name); if (S.Stock.Planks >= Mysteries.LIST[o].Planks + 12 && S.Stock.Wood >= Mysteries.LIST[o].Wood + 20 && S.Stock.Stone >= Mysteries.LIST[o].Stone + 20 && P.Work(o)) Say("restores " + name);
            if (P.Stage[o] == Mysteries.READY) { string gift = P.GiftText(o); if (P.Take(o)) Say("takes at " + name + ": " + gift); }
        }
        if (C.CanCelebrate && C.Celebrate()) Say("THE FEAST");
        if (ads && S.AdsLeft > 0) { var b = S.List.Where(q => !q.Done && !q.Ruin && q.BuildSince > 0).OrderByDescending(q => S.LeftSeconds(q)).FirstOrDefault(); if (b != null && S.LeftSeconds(b) > 900 && S.AdBoost(b)) Say("an ad for " + b.T); }
        if (skip) { var b = S.List.Where(q => !q.Done && !q.Ruin && q.BuildSince > 0).OrderBy(q => S.LeftSeconds(q)).FirstOrDefault(); int keep = C.Stage >= 2 ? v.Voyage.Fare(Math.Max(1, v.Voyage.NextLand())) : 0; if (b != null && K.Coins >= S.SkipCost(b) + keep) { int c = S.SkipCost(b); if (S.Skip(b)) Say($"ends the clock of {b.T} for {c}"); } }
        if (v.Voyage.Exploring && ads && S.AdsLeft > 0 && v.Voyage.LeftSeconds > 900 && v.Voyage.AdBoost()) Say("an ad for the expedition");
        if (v.Voyage.Exploring && skip && K.Coins >= v.Voyage.SkipCost + 8) { int c = v.Voyage.SkipCost; if (v.Voyage.Skip()) Say($"ends the expedition for {c}"); }
        var card = Guide.Phase(v.Works, S); string k = card[3]; Once("card: " + card[0]); var bay = v.Folk.Bay;
        if (Guide.Waiting(S, k) == null)
        {
            if (k == "house" || k == "lumber" || k == "gather" || k == "pier" || IslandCampaign.Venue(k) != null) { if (!Want(k, timber)) return; }
            else if (k == "earth") { if (Guide.EarthDemo(v.Land, v.Lands, v.Works, out _, out _, out double bx, out double bz)) { v.Works.Demo(Guide.CellAt(v.Land, bx, bz)); Say("earth: " + (v.Works.Confirm() ? "done" : "NOT DONE")); v.Works.Cancel(); } }
            else if (k == "sail") { if (bay.Phase == "visit" && !bay.StiltPlan && K.Wood < 4) { wait = "the fishers' boardwalk: 4 wood"; return; } string r = bay.Sail(); if (r == "sail") Say("sails: " + bay.Phase); else Once("cannot sail: «" + r + "»"); }
            else if (k == "office") { if (K.Stone >= 10) { if (bay.StartOffice()) Say("lays the harbour office"); } else if (Count("quarry") == 0) { if (!Want("quarry", timber)) return; } else wait = "the office: 10 stone"; }
        }
        int next = v.Voyage.NextLand(); if (C.Stage >= 2 && next != 0 && v.Voyage.St == "none") { string why = v.Voyage.CharterReason(next); if (why == "") { why = v.Voyage.SendCharter(next); if (why == "") Say($"an expedition to {Voyage.LANDS[next].Name}, {Construction.LeftText(v.Voyage.LeftSeconds)}"); else Once("no expedition: " + why); } else wait = "expedition: " + why; }
        int need = C.Stage == 0 ? 1 : C.Stage == 1 ? 3 : C.Stage == 2 ? 5 : C.Stage == 3 ? 7 : 9;
        if (Count("house") < need) { if (!Want("house", timber)) return; }
        if (C.Stage >= 1 && C.Used < C.Slots) { var venue = IslandCampaign.Venues.Where(q => C.Stage >= q.Stage).OrderBy(q => Count(q.Key)).First().Key; if (!Want(venue, timber)) return; }
        foreach (string t in new[] { "store", "quarry", "fisher", "sawmill", "farm" }) if (C.Stage >= 1 && Count(t) == 0 && S.LockReason(t) == "") { if (!Want(t, timber)) return; }
        if (K.Coins >= 14 + (next != 0 ? v.Voyage.Fare(next) : 0)) { var b = S.List.Find(q => IslandCampaign.Venue(q.T) != null && q.Done && q.Lvl == 1); if (b != null && C.Improve(b)) Say("improves " + b.T); }
        if (wait == "" && C.Stage < 4) wait = C.Missing(); if (wait == "" && C.Stage == 4) wait = C.FestivalGoal();
    }
    // on=1: after the feast the robot goes on with what the next-step card and the journal ask for, until the finale (step U853)
    static bool beyond, finale, deeds; static bool Over => beyond ? C.FestivalHeld && finale && (!deeds || v.Folk.Journal.DeedsDone() == v.Folk.Journal.Deeds.Length) : C.FestivalHeld;
    static void Further(bool timber, bool skip)
    {
        Letters(); var J = v.Folk.Journal; if (J.GoalsDone() == J.Goals.Length) { if (!finale) Once("THE FINALE"); finale = true; if (deeds) Deeds(timber); return; } v.Onward.Update(play); if (v.Onward.Now != Onward.What.None) Once("the card goes on: " + v.Onward.Label.Split('·')[0].Trim() + ": " + v.Onward.Line); wait = "";
        bool Bridge(Func<int, bool> there) { var reach = S.Reach(); BridgeCheck best = null; for (int c = 0; c < v.Land.N; c++) if (reach[c] != 0) foreach (var r in v.Bridges.From(c % v.Land.W, c / v.Land.W)) if (there(v.Bridges.End(r.Br)) && reach[v.Bridges.End(r.Br)] == 0 && (best == null || r.Br.N < best.Br.N)) best = r; if (best == null) { wait = "NO WAY for a bridge"; return false; } if (v.Bridges.Short(best)) { wait = "a bridge: " + Bridges.Cost(best.Br) + " wood"; return false; } if (!v.Bridges.Build(best)) return false; Say("builds a bridge of " + best.Br.N); v.Discovery.AfterChange(); return true; }
        bool Better(Func<Building, bool> fits) { var b = S.List.Where(q => q.Done && !q.Ruin && fits(q) && Construction.UpCost(q) != null).OrderBy(q => Construction.UpCost(q).Sum()).FirstOrDefault(); if (b == null) { wait = "nothing to make better"; return false; } var up = Construction.UpCost(b); Fill(up[0], up[1], up[2], "a better " + b.T); string lack = S.Lack(up[0], up[1], up[2]); if (lack != "") { wait = "to make " + b.T + " better: " + lack; return false; } return S.Upgrade(b); }
        bool Mend() { foreach (var b in S.List.Where(q => q.Ruin && !v.Lands.Hidden(v.Land.Idx(q.I, q.J))).ToList()) if (S.Restore(b)) { Say("restores the old " + b.T); return true; } wait = "a ruin, or what it takes"; return false; }
        foreach (int k in J.GoalOrder())
        {
            if (J.GoalDone(k)) continue; string why = J.Why(k); if (why != "") { waits.TryGetValue("goal " + k + ": " + why, out double w0); waits["goal " + k + ": " + why] = w0 + 2; continue; }
            bool did = k switch { 1 => Want("house", timber), 2 => Want("lumber", timber), 3 => Want("gather", timber), 4 => Bridge(c => v.Lands.RegionB[c] != 0), 5 => Path(), 6 => Want("sawmill", timber), 7 => Better(b => b.T == "house" && b.Lvl < 2), 8 => Better(b => b.T != "house"), 9 or 12 => Mend(), 10 => Want("explorer", timber), 11 => S.Reach() is var on && Enumerable.Range(0, v.Land.N).Any(c => v.Lands.RegionC[c] != 0 && v.Land.Heights[c] >= 2 && on[c] != 0) || Bridge(c => v.Lands.RegionC[c] != 0), 13 => Adorn(), _ => false };
            if (did) Once("works at the goal «" + J.Goals[k].T + "»"); string left = wait; waits.TryGetValue("goal " + k + " " + left, out double w); waits["goal " + k + " " + left] = w + 2;
        }
        bool Path() { var st = new PathStroke(v.Land, v.Lands, v.Works.Surface); var h = S.Hall; for (int d = 2; d < 7; d++) for (int e = -d; e <= d; e++) foreach (var (i, j) in new[] { (h.I + e, h.J + d), (h.I + e, h.J - d) }) if (v.Land.Inb(i, j) && PathStroke.CanLay(v.Land, v.Lands, v.Land.Idx(i, j))) { st.Begin(i, j); st.End(); Say("lays a path"); return true; } return false; }
        bool Adorn()
        {
            foreach (var h in S.List.Where(b => b.T == "house" && b.Done)) for (int j = -3; j <= 4; j++) for (int i = -3; i <= 4; i++)
            {
                if (!v.Land.Inb(h.I + i, h.J + j)) continue; int c = v.Land.Idx(h.I + i, h.J + j), before = S.Comfort(); if (v.Decor.Lack("flower") != "") { wait = "a flower bed: " + v.Decor.Lack("flower"); return false; } if (!v.Decor.Place(c, "flower")) continue;
                if (S.Comfort() == before) { v.Decor.Remove(c); continue; } adorned++; return true;
            }
            wait = "no place for a flower bed; comfort " + S.Comfort() + " of " + 2 * S.ComfortNeed(); return false;
        }
    }
    static int adorned;
    // when the session-th time of all begins: the game is loaded by this clock (Play.Main)
    const long START = 1800000000L / 86400 * 86400 + 6 * 3600;
    public static long Begins(string how, int session) { var q = how.Split(','); int times = q.Length > 2 ? int.Parse(q[2]) : 4; return START + session / times * 86400L + session % times * (15L * 3600 / Math.Max(1, times)); }
    public static void Run(LandView view, string how, bool timber, bool skip, bool ads, int only, float dt, bool all, int on = 0)
    { buys = timber;
        var q = how.Split(',').Select(x => double.Parse(x, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); int days = (int)q[0], times = q.Length > 2 ? (int)q[2] : 4; double minutes = q.Length > 1 ? q[1] : 10;
        beyond = on > 0; deeds = on > 1; v = view; S = v.Sites; C = S.Campaign; K = S.Stock; began = now = START; double part = 0; S.NowSeconds = () => now; v.Folk.Bay.NowMs = () => (now + part) * 1000.0;
        S.Finished += b => Say("BUILT " + b.T + (b.Style != null ? " (" + b.Style + ")" : "")); S.Toast += (m, bad) => { if (bad) Once("told: " + m); }; int stage = C.Stage, open = 0;
        if (!all) foreach (string n in new[] { "HenView", "FloraView", "HeadlandGarden", "HabitatView", "CloudView", "NotebookView", "WaterView", "EveningView" }) Engine.Lives.RemoveAll(l => l.b.GetType().Name == n);
        for (day = 0; day < days && !Over; day++) for (int s = 0; s < times && !Over; s++)
        {
            if (only >= 0 && day * times + s != only) continue;
            now = began + day * 86400L + s * (15L * 3600 / Math.Max(1, times)); part = 0; int n = (int)(minutes * 60 / dt); waits.Clear(); offers.Clear(); double p0 = play;
            if (only > 0) { play = p0 = v.Folk.Journal.PlayT; Say("opens the game" + (v.Voyage.Exploring ? ", an expedition under way: " + v.Voyage.TripLine() : "")); }
            for (int k = 0; k < n && !Over; k++)
            {
                Engine.Frame(dt); play += dt; part += dt; if (part >= 1) { now++; part -= 1; }
                if (C.Stage != stage) { stage = C.Stage; Say($"=== STAGE {stage} «{IslandCampaign.Chapters[stage]}»"); } if (v.Voyage.LandsOpen() != open) { open = v.Voyage.LandsOpen(); Say($"=== {open} lands of 8 open"); }
                if (k % (int)(2 / dt) == 7) { Careless(Math.Max(0, day * times + s)); Act(timber, skip, ads); if (beyond && C.FestivalHeld) Further(timber, skip); else if (Eager) Eagerly(timber, skip); waits.TryGetValue(wait, out double w); waits[wait] = w + 2; v.Meanwhile.Update(play, Guide.Phase(v.Works, S)[3]); if (v.Meanwhile.Now == Meanwhile.What.Staff && v.Folk.AddWorker(v.Meanwhile.At, Construction.MaxW(v.Meanwhile.At))) Say("gives a worker to " + v.Meanwhile.At.T); if (v.Meanwhile.Now == Meanwhile.What.Way && S.Access.Make(v.Meanwhile.At)) Say("has a way made to " + v.Meanwhile.At.T); if (v.Meanwhile.Now == Meanwhile.What.Fell && v.Meanwhile.Fell()) Say("has trees by the hall felled"); if (v.Meanwhile.Now == Meanwhile.What.Build && v.Meanwhile.Kind == "lumber") Want("lumber", timber); string m = v.Meanwhile.Now == Meanwhile.What.None ? "nothing" : v.Meanwhile.Line; offers.TryGetValue(m, out w); offers[m] = w + 2; }
            }
            Say("at work: " + string.Join(", ", S.List.Where(b => b.Done && !b.Ruin && Construction.MaxW(b) > 0).Select(b => $"{b.T} {v.Folk.WorkersOf(b)}/{Construction.MaxW(b)}{(S.IdleWhy(b) is string y && y != "" ? " «" + y + "»" : "")}")) + "; " + string.Join(", ", v.Folk.People.GroupBy(f => f.State + (f.JobKind != null ? " " + f.JobKind : "") + (f.Role != null ? " of " + f.Role.T : "")).Select(g => g.Key + " " + g.Count())));
            Say($"closes the game; most of these {(int)((play - p0) / 60)} min waited for: " + string.Join("; ", waits.OrderByDescending(p => p.Value).Take(3).Select(p => $"«{p.Key}» {(int)(p.Value / 60)} min")));
            if (deeds && finale) Left(); Regrets();
            Say("«Пока ждёте»: " + string.Join("; ", offers.OrderByDescending(p => p.Value).Take(9).Select(p => $"«{p.Key}» {p.Value:0} s")));
        }
        if (only >= 0) { v.SaveNow(); if (Over) Console.WriteLine("the end"); }
    }
}
