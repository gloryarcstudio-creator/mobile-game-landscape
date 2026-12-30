// robot=… on=2 (step U858): after the finale the robot goes on with the settlement's deeds, doing for each what the journal's button beside it leads to (Core/DeedWays), and with what the residents
// ask for. It says when a deed is done, and at the end of each time which are left and what they wait for: a deed that never moves is one a player cannot do.
using System; using System.Collections.Generic; using System.Linq; using TerraMir; using TerraMir.Core;
static partial class Robot
{
    static readonly HashSet<int> done = new HashSet<int>(); static readonly Dictionary<int, string> stuck = new Dictionary<int, string>(); static Wish asked;
    static void Deeds(bool timber)
    {
        var J = v.Folk.Journal; for (int k = 0; k < J.Deeds.Length; k++) if (J.DDone[k] && done.Add(k)) { Say($"DEED {k} «{J.Deeds[k].T}» ({done.Count} of {J.Deeds.Length})"); stuck.Remove(k); }
        v.Onward.Update(play); if (v.Onward.Now != Onward.What.None) Once("the card goes on: " + v.Onward.Label.Split('·')[0].Trim() + ": " + v.Onward.Line); else Once("THE CARD IS EMPTY");
        foreach (string t in new[] { "lumber", "sawmill" }) if (Count(t) < 3 && S.List.All(b => b.T != t || b.Done)) Want(t, timber); if (timber && K.Coins > 100 && K.Wood < 40) C.BuyTimber(); v.Wishes.Busy = () => v.Works.Op != null; Fulfil(timber); foreach (int k in J.DeedOrder()) { if (J.DDone[k]) continue; wait = ""; var way = DeedWays.Of(k, S, v.Lands, v.Land, v.Wishes.Now != null, v.Ship.St == "dock"); bool did = Work(k, way, timber); stuck[k] = way.What + (way.Kind != null ? " " + way.Kind : "") + (did ? ", works at it" : ": " + (wait != "" ? wait : way.Why)); }
        wait = "";
    }
    static string RestoreLack(Building b) { var c = Construction.Kinds[b.T].Restore; string lack = S.Lack(c[0], c[1], c[2]); if (lack != "") return lack; int r = v.Land.Region[v.Land.Idx(b.I, b.J)]; return Ways(q => v.Land.Region[q] == r) ? "a bridge to it first" : "nobody can walk there; " + wait; }
    static void Left() { var J = v.Folk.Journal; foreach (var q in stuck.OrderBy(q => q.Key)) Say($"left: {q.Key} «{J.Deeds[q.Key].T}» {J.DeedVals[q.Key]} of {J.Deeds[q.Key].N}: {q.Value}{(q.Key == 16 || q.Key == 17 ? "finds " + string.Join(" ", J.Finds) : "")}"); stuck.Clear(); }

    static bool Work(int k, DeedWays.Way way, bool timber)
    {
        var land = v.Land; int W = land.W;
        switch (way.What)
        {
            case DeedWays.Do.Place: if (way.Land > 0) return Settle(way.Kind, way.Land, timber); if (way.Kind == "house" && Count("house") >= 24) { wait = "enough houses"; return false; } return Want(way.Kind, timber);
            case DeedWays.Do.Restore: { var c = Construction.Kinds[way.At.T].Restore; Fill(c[0], c[1], c[2], "the old " + way.At.T); } if (S.Restore(way.At)) { Say("restores the old " + way.At.T); return true; } wait = "restoring " + way.At.T + ": " + RestoreLack(way.At); return false;
            case DeedWays.Do.Improve: { var up = Construction.UpCost(way.At); Fill(up[0], up[1], up[2], "a better " + way.At.T); string lack = S.Lack(up[0], up[1], up[2]); if (lack != "") { wait = "to make " + way.At.T + " better: " + lack; return false; } if (S.Upgrade(way.At)) { Say("makes " + way.At.T + " better"); return true; } wait = "REFUSED to make " + way.At.T + " better"; return false; }
            case DeedWays.Do.Watch: wait = "its site, " + S.SiteWhy(way.At); return false;
            case DeedWays.Do.Decorate: return Adorn(k == 30 ? (Func<int, bool>)(c => land.Heights[c] >= 3 && land.Heights[c] > v.Lands.BaseH[c]) : c => Decor.ByHouse(c, land, S.List), k == 30);
            case DeedWays.Do.Path: { int n = 0; var st = new PathStroke(land, v.Lands, v.Works.Surface); for (int c = 0; c < land.N && n < 6; c++) if (Decor.ByHouse(c, land, S.List) && PathStroke.CanLay(land, v.Lands, c)) { st.Cell(c); n++; } if (n == 0) wait = "NO PLACE for a path near a house"; return n > 0; }
            case DeedWays.Do.Bridge: if (way.Cell >= 0) return Ways(c => Math.Abs(c % W - way.Cell % W) + Math.Abs(c / W - way.Cell / W) < 5); { var on = S.Reach(); return Ways(c => on[c] == 0); }
            case DeedWays.Do.Raise: return Dig(EarthMode.Raise, c => land.Heights[c] >= 2 && land.Heights[c] - v.Lands.BaseH[c] < 2, 5, 2);
            case DeedWays.Do.Extend: return Dig(EarthMode.Raise, c => land.Heights[c] == 1, 6, 1);
            case DeedWays.Do.Lower: if (k == 4 && way.Cell >= 0 && land.Obj[way.Cell] != 0) { wait = "clears the hoard"; if (Construction.NatObj(land.Obj[way.Cell])) { if (v.Folk.Mark[way.Cell] == 0) v.Folk.ToggleMark(way.Cell); return true; } return v.Decor.Remove(way.Cell); }
                return k == 4 && way.Cell >= 0 ? Dig(EarthMode.Lower, c => c == way.Cell, 1, 1) : Dig(EarthMode.Lower, c => land.Heights[c] == 2 && v.Lands.BaseH[c] >= 2 && (k != 31 || Sea(c)), 4, 1);
            case DeedWays.Do.Ship: { string what = v.Ship.Buy(); if (what == null) { wait = "the ship: " + v.Ship.Lack(); return false; } Say("buys " + what + " from the ship"); return Put(what, c => Decor.ByHouse(c, land, S.List)) || Put(what, c => true); }
            case DeedWays.Do.Wish: wait = v.Wishes.Now?.t; return false;
            case DeedWays.Do.Chart: wait = v.Lands.LandOpen(way.Land) ? "THE LAND IS OPEN, yet it leads to the chart" : "land " + way.Land + " is closed: " + (v.Voyage.Exploring ? "an expedition is under way" : v.Voyage.CharterReason(v.Voyage.NextLand())); return false;
            default: foreach (var t in new[] { "museum" }) if (k == 16 || k == 17) { if (v.Folk.Journal.Finds[0] != 15 && K.Stone > 40 && Dig(EarthMode.Lower, c => v.Land.Heights[c] >= 3 && v.Land.Heights[c] > v.Lands.BaseH[c] - 1, 4, 1)) return true; if (Count(t) == 0) return Want(t, timber); } wait = way.Why; return false;
        }
    }
    static bool Sea(int c) { var land = v.Land; int W = land.W, i = c % W, j = c / W; foreach (var (x, y) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) if (land.Inb(i + x, j + y) && land.Heights[land.Idx(i + x, j + y)] < 2 && v.Lands.BaseH[land.Idx(i + x, j + y)] < 2) return true; return false; }

    // a building on that land, where the journal's button suggests it; a bridge there if nobody can walk to it
    static bool Settle(string kind, int region, bool timber)
    {
        if (S.LockReason(kind) is string l && l != "") { wait = kind + ": " + l; return false; } if (S.List.Exists(b => b.T == kind && !b.Done && v.Land.Region[v.Land.Idx(b.I, b.J)] == region)) { wait = "its site"; return false; }
        { var d = Construction.Kinds[kind]; Fill(d.Wood, d.Planks, d.Stone, kind); } if (S.Lack(kind) != "") { wait = kind + " on land " + region + ": " + S.Lack(kind); return false; }
        var reach = S.Reach(); if (S.SuggestOn(region, kind, out int i, out int j)) { var b = S.Place(i, j, kind); if (b != null) { Say($"places {kind} on land {region} at {b.I},{b.J}"); return true; } wait = kind + ": refused"; return false; }
        if (!Enumerable.Range(0, v.Land.N).Any(c => v.Land.Region[c] == region && reach[c] != 0)) { if (Ways(c => v.Land.Region[c] == region)) return true; wait = "nobody can walk to land " + region + "; " + wait; return false; }
        wait = "NO PLACE for " + kind + " on land " + region; return false;
    }
    static bool Ways(Func<int, bool> there)
    {
        var best = Crossing.Toward(v.Bridges, v.Land, v.Lands, S.Reach(), there, out _);
        if (best == null) { wait = "NO WAY for a bridge"; return false; } if (v.Bridges.Short(best)) { wait = "a bridge: " + Bridges.Cost(best.Br) + " wood"; return false; } if (!v.Bridges.Build(best)) return false; Say("builds a bridge of " + best.Br.N); v.Discovery.AfterChange(); return true;
    }
    static bool Dig(EarthMode how, Func<int, bool> fits, int cells, int times)
    {
        var w = v.Works; w.Cancel(); w.Mode = how; w.Brush = 1; int n = 0, was = w.Stone; for (int c = 0; c < v.Land.N && n < cells; c++)
        {
            int nh = v.Land.Heights[c] + (how == EarthMode.Lower ? -1 : 1); if (!fits(c) || w.EarthReason(c, nh) != "") continue; var before = w.Op?.Clone(); for (int t = 0; t < times; t++) { w.SaveCheckpoint(); w.BeginStroke(c); w.EndStroke(); } if (S.Access?.Cuts() is Building cut) { Once("is told that digging would cut off " + cut.T); for (int t = 0; t < times; t++) w.Undo(); continue; } if (w.Short) break; n++;
        }
        if (n == 0) { int need = w.Op?.Stone ?? 0; w.Cancel(); wait = need > 0 ? "the earth: " + need + " stone" : "NO PLACE to dig (" + how + ")"; return false; }
        if (w.Short) { w.Undo(); if (w.Short) w.Undo(); } bool ok = !w.Short && w.Confirm(); if (!ok) { wait = "the earth: REFUSED or no stone"; w.Cancel(); return false; } Once(how + " the earth for " + (was - w.Stone) + " stone"); return true;
    }
    static bool Adorn(Func<int, bool> fits, bool onHill)
    {
        if (Put("flower", fits)) return true; if (wait == "" && onHill) return Dig(EarthMode.Raise, c => v.Land.Heights[c] >= 2, 4, 1); if (wait == "") wait = "NO PLACE for a flower bed"; return false;
    }
    static bool Put(string kind, Func<int, bool> fits) { if (v.Decor.Lack(kind) != "") { wait = kind + ": " + v.Decor.Lack(kind); return false; } for (int c = 0; c < v.Land.N; c++) if (fits(c) && v.Decor.Why(c, kind) == "" && S.Reach()[c] != 0) return v.Decor.Place(c, kind); return false; }

    static int wishes; static string lastWish = "";
    static void Fulfil(bool timber)
    {
        var w = v.Wishes.Now; var J = v.Folk.Journal; if (J.WishN > wishes) { wishes = J.WishN; Say("wish " + wishes + " fulfilled: " + lastWish); } if (w == null) return; if (w != asked) { asked = w; lastWish = w.t; Say("they ask: " + w.t); } int W = v.Land.W; bool Near(int c, int r) => c % W >= w.i - r && c % W <= w.i + 1 + r && c / W >= w.j - r && c / W <= w.j + 1 + r; if (v.Wishes.Value(w) >= w.was + w.need) return;
        wait = ""; bool did = w.ty == "path" ? Lay() : w.ty == "pond" ? Dig(EarthMode.Lower, c => Near(c, 4) && v.Land.Heights[c] == 2 && v.Lands.BaseH[c] >= 2, 3, 1) : w.ty == "hill" ? Dig(EarthMode.Raise, c => Near(c, 4) && v.Land.Heights[c] >= 2 && v.Lands.BaseH[c] >= 2 && v.Land.Heights[c] <= v.Lands.BaseH[c], 3, 1) : w.ty == "shore" ? Put("bench", c => Enumerable.Range(0, 25).Any(q => v.Land.Inb(c % W + q % 5 - 2, c / W + q / 5 - 2) && v.Land.Heights[v.Land.Idx(c % W + q % 5 - 2, c / W + q / 5 - 2)] <= 1)) : Put(w.dk, c => Near(c, w.r));
        bool Lay() { var st = new PathStroke(v.Land, v.Lands, v.Works.Surface); for (int c = 0; c < v.Land.N; c++) if (Near(c, 1) && PathStroke.CanLay(v.Land, v.Lands, c)) { st.Cell(c); return true; } return false; }
        if (!did) { Once("cannot fulfil «" + w.t + "»: " + (wait == "" ? "NO PLACE" : wait)); if (wait == "") v.Wishes.Skip(); }
    }
}
