// Step U1209: a housewarming. On the page up to four neighbours walk to a house that has just been finished and hop beside it. Here they bring something: a round loaf with salt on an embroidered towel, flowers in
// a jug, a kitten in a basket (whoever moves in lets a cat go in first), a patchwork quilt. Whoever lives in the house, or else the nearest neighbour, stands on its steps behind a ribbon between two birch posts,
// cuts it, takes the loaf; the other presents go on a small table, the kitten hops up the steps, and all of them join hands and dance in a ring before the porch. What stands there stays for a while longer.
// Where there is no level free ground before the steps they meet on the right or on the left of the house; where there is none there either, or fewer than three residents are free, it is as on the page (Folk.HwStart). Folk.Welcomes calls it; Runtime/FolkView asks how they stand and where their hands are.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Housewarming : ResidentScene
    {
        public const int MOST = 4, LEAST = 2;                                                  // the guests
        public const double MIDDLE = .09, POSTS = .88, STEP = .74, PACE = .72;                 // in the house's frame, u to its right, v to its front: the middle of its steps, where the posts are, where the host stands; how fast they go there
        public const double SETTLES = 2.2, WAITS = 25, PATIENCE = 45, LINGER = 45, CUTS = 2.5, CUTTING = 5.2, GIVING = 1.5, DANCING = 11, BOWS = 1.8;      // seconds
        const double TU = .70, TV = 1.06, HOLD = .205, AHEAD = .135, KITTY = .62;              // the table; how high and how far before them they hold a present; the kitten's size
        static readonly int[] TURN = { 0, 2, 1, 3 };                                            // whoever is found first brings the loaf, the next one the kitten
        // where the guests stand, each with its present
        static readonly double[][] SPOT = { new[] { -.157, 1.62 }, new[] { .337, 1.62 }, new[] { -.565, 1.32 }, new[] { .70, 1.40 } };
        public static readonly string[] GIFTS = { "loaf", "flowers", "kitten", "quilt" };
        static readonly string[] BRINGS = { "несёт на новоселье хлеб-соль", "несёт на новоселье цветы", "несёт на новоселье котёнка", "несёт на новоселье лоскутное одеяло" };
        // from where each present is put down, and where: loaf (by the host), flowers, basket, quilt
        static readonly double[][] FROM = { new[] { .43, .99 }, new[] { .80, 1.30 }, new[] { -.36, 1.24 }, new[] { .66, 1.35 } }, DOWN = { new[] { TU - .075, Herds.HWTABLE + .001, TV - .055 }, new[] { TU + .100, Herds.HWTABLE + .001, TV + .030 }, new[] { -.36, 0, 1.08 }, new[] { TU - .030, Herds.HWTABLE + .001, TV + .085 } };
        // the kitten's way: out of the basket, up the steps
        static readonly double[][] HOPS = { new[] { -.36, .052, 1.105 }, new[] { -.17, 0, 1.12 }, new[] { -.04, 0, 1.00 }, new[] { -.035, .5, .815 }, new[] { -.035, 1, .725 } };
        // a tune for the ring: pitch, how long in beats
        static readonly double[] TUNE = { 587, 1, 740, 1, 880, 1, 740, 1, 784, 1, 659, 1, 587, 2, 587, 1, 740, 1, 880, 1, 988, 1, 880, 2, 740, 2, 988, 1, 880, 1, 784, 1, 740, 1, 659, 1, 784, 1, 740, 2, 659, 1, 587, 1, 554, 1, 659, 1, 587, 4 }; const double BEAT = .27;

        public sealed class Actor { public Folk.Person F; public string St = "way"; public double T, U, V; public int K; public bool Host; }      // St: way (over the map), come (to its place), here, step, give, back, ring
        public sealed class Present { public int Kind; public Actor By; public string At = "hand"; public double X, Y, Z, Yaw, T; internal double fx, fy, fz, fyaw; }      // At: hand, move, down
        public readonly List<Actor> Actors = new List<Actor>(); public readonly List<Present> Presents = new List<Present>(); public Actor Host;
        public Building House { get; private set; } public string Message = ""; public int Count;
        public Func<Folk.Person, Building> Home;                                                 // where somebody lives (Core/HomeWalks), null: nobody asks
        public readonly Part Posts, Ribbon, Bow, Blades, Table, Loaf, Bread, Flowers, Quilt, Hamper, Kitten;
        readonly List<(Building b, double from)> due = new List<(Building b, double from)>();
        bool steps; double dir, clock, cx, cz, y0, deck, grown, turn, spin, r, purr = -1; int note; bool cut;

        protected override string Hook => "housewarm";
        public Housewarming(LandShape land, Lands lands, Construction sites, Folk folk) : base(land, lands, sites, folk, 1209)
        {
            Posts = NewPart("own_hw_post", 2, true); Ribbon = NewPart("own_hw_ribbon", 2, true); Bow = NewPart("own_hw_bow", 1, true); Blades = NewPart("own_hw_blade", 2, true); Table = NewPart("own_hw_table", 1, true); Loaf = NewPart("own_hw_loaf", 1, true); Bread = NewPart("own_hw_bread", 1, true); Flowers = NewPart("own_hw_flowers", 1, true); Quilt = NewPart("own_hw_quilt", 1, true); Hamper = NewPart("own_hw_basket", 1, true); Kitten = NewPart("own_hw_kitten", 1, true);
        }

        // Folk.HwStart: a house is finished; true: it is seen to here, in a moment, when its builders have let go of their tools
        public bool Welcome(Building b) { if (b.T != "house" || Construction.Stilt(b) || Side(b) < 0) return false; due.RemoveAll(q => q.b == b); due.Add((b, clock + SETTLES)); return true; }
        public bool Expects(Building b) => due.Exists(q => q.b == b) || St != "off" && House == b;

        // the two cells before the steps (0), on the right (1) or on the left (2) of the house: free, level with it. a: the one to the left of somebody who comes out there, e: the one to the right
        static void Yards(Building b, int side, out int ai, out int aj, out int ei, out int ej) { if (side == 0) { ai = b.I; ei = b.I + 1; aj = ej = b.J + 2; } else if (side == 1) { ai = ei = b.I + 2; aj = b.J + 1; ej = b.J; } else { ai = ei = b.I - 1; aj = b.J; ej = b.J + 1; } }
        public int Side(Building b)
        {
            int high = land.Heights[land.Idx(b.I, b.J)]; bool Free(int i, int j) { if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); return land.Heights[c] == high && folk.Walkable(c) && land.Bld[c] == 0 && land.Obj[c] == 0 && land.Rock[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !sites.WaterAt(c) && !lands.Hidden(c) && !Held(c) && !land.Drowned(c); }
            int second = -1; for (int side = 0; side < 3; side++) { Yards(b, side, out int ai, out int aj, out int ei, out int ej); if (Free(ai, aj) && Free(ei, ej)) { if (Even(b, side)) return side; if (second < 0) second = side; } } return second;
        }
        // whether the ground does not fall away under the ring: a terrace is rounded at its edge
        static readonly double[][] RIM = { new[] { -.36, 1.46 }, new[] { -.25, 1.75 }, new[] { .09, 1.88 }, new[] { .42, 1.75 }, new[] { .52, 1.46 } };
        bool Even(Building b, int side) { double y = land.Heights[land.Idx(b.I, b.J)] * LandShape.STEP; foreach (var q in RIM) { double x = b.I + 1 + (side == 0 ? q[0] : side == 1 ? q[1] : -q[1]), z = b.J + 1 + (side == 0 ? q[1] : side == 1 ? -q[0] : q[0]); if (Math.Abs(land.StandY(x, z) - y) > .12) return false; } return true; }
        Actor Of(Folk.Person f) { foreach (var a in Actors) if (a.F == f) return a; return null; }
        public override bool Holds(Folk.Person f) => f != null && Of(f) != null;
        public override bool Takes(int c) => St != "off" && (c == C || c == left); int left = -1;

        // ---- it begins
        bool Start(Building b)
        {
            int side = Side(b); if (side < 0) return false; sites.Settle(); Yards(b, side, out int ai, out int aj, out int ei, out int ej); int a = land.Idx(ai, aj), e = land.Idx(ei, ej); var near = new List<(double d, Folk.Person f)>(); foreach (var f in folk.People) if (folk.SceneFree(f)) { double d = Hyp(f.X - (ai + ei + 1) / 2.0, f.Z - (aj + ej + 1) / 2.0); if (d < 26) near.Add((d - (Home?.Invoke(f) == b ? 100 : 0), f)); }
            near.Sort((p, q) => p.d != q.d ? p.d.CompareTo(q.d) : folk.People.IndexOf(p.f).CompareTo(folk.People.IndexOf(q.f))); var ways = new List<List<int>>(); Actors.Clear(); Presents.Clear(); int asked = 0, most = Math.Min(MOST, Math.Max(LEAST, folk.People.Count / 2));      // in a small settlement half of them go on with their work
            foreach (var (_, f) in near)
            {
                if (Actors.Count > most || asked++ >= 14) break; int k = Actors.Count < 1 ? -1 : TURN[Actors.Count - 1], goal = k < 0 ? e : SPOT[k][0] < 0 ? a : e; var way = folk.PathTo(folk.CellOf(f), goal, 45); if (way == null || way.Count > 45 || way.Count > 0 && way[way.Count - 1] != goal) continue; Actors.Add(new Actor { F = f, K = k, Host = k < 0 }); ways.Add(way);
            }
            if (Actors.Count < LEAST + 1) { Actors.Clear(); return false; }
            House = b; Host = Actors[0]; F = Host.F; C = e; left = a; X = (ai + ei + 1) / 2.0; Z = (aj + ej + 1) / 2.0; steps = side == 0; dir = side == 0 ? 0 : side == 1 ? Math.PI / 2 : -Math.PI / 2; dances = false; cx = b.I + 1 + TerraMath.Wdx(b.I + 1, b.J + 1); cz = b.J + 1 + TerraMath.Wdz(b.I + 1, b.J + 1); y0 = land.Heights[land.Idx(b.I, b.J)] * LandShape.STEP; Gy = y0; deck = b.Style == "palm" ? .190 : b.Style == "snow" || b.Style == "pass" ? .110 : .085;
            St = "go"; U = W = 0; Dur = 1; K++; grown = turn = spin = 0; purr = -1; note = 0; cut = false; Message = "";
            for (int k = 0; k < Actors.Count; k++) { var q = Actors[k]; if (!q.Host) Presents.Add(new Present { Kind = q.K, By = q }); if (ways[k].Count > 0) folk.Send(q.F, ways[k], Hook); else Come(q); } return true;
        }
        void Come(Actor a) { var f = a.F; f.State = "idle"; f.Next = "idle"; f.Wait = 99; f.Hw = true; a.St = "come"; a.T = 0; double x = f.X + TerraMath.Wdx(f.X, f.Z) - cx, z = f.Z + TerraMath.Wdz(f.X, f.Z) - cz, co = Math.Cos(dir), si = Math.Sin(dir); a.U = x * co - z * si; a.V = x * si + z * co; }
        public override bool Arrive(Folk.Person f) { if (f.Next != Hook) return false; f.State = "idle"; f.Next = "idle"; f.Wait = 99; if (Of(f) is Actor a) Come(a); return true; }

        // where one looks to see all of them: the point, and which way the house looks there
        public void Middle(out double x, out double y, out double z, out double turn) { Out(MIDDLE + .06, 1.22, out x, out z); y = y0 + .42; turn = dir; }
        public string Whose { get; private set; } = "";

        // ---- on their feet before the house
        // the steps are a slope from the ground to the boards
        double Lift(double u, double v) => !steps || Math.Abs(u - MIDDLE) > .30 ? 0 : v < .72 ? deck : v > .97 ? 0 : (deck - .007) * Math.Min(1, (.97 - v) / .22);
        // a point of the house's frame, turned to the side where they are, in the world
        void Out(double u, double v, out double x, out double z) { double co = Math.Cos(dir), si = Math.Sin(dir); x = cx + u * co + v * si; z = cz - u * si + v * co; }
        void Stand(Actor a, double hop = 0)
        {
            Out(a.U, a.V, out double wx, out double wz); double x = wx, z = wz; for (int k = 0; k < 4; k++) { double nx = wx - TerraMath.Wdx(x, z); z = wz - TerraMath.Wdz(x, z); x = nx; } var f = a.F; f.X = x; f.Z = z; f.Wait = 99; f.Set = false; f.DX = f.DZ = f.DY = 0; double lift = Lift(a.U, a.V); f.SitY = (lift > .001 ? y0 + lift - land.StandY(x, z) : 0) + hop;
        }
        void Turned(Actor a, double yaw, double dt, double quick = 8) => a.F.Rot += Wrap(yaw + dir - a.F.Rot) * Math.Min(1, dt * quick);
        void Look(Actor a, double u, double v, double dt) { if (Hyp(u - a.U, v - a.V) > .02) Turned(a, Math.Atan2(u - a.U, v - a.V), dt); }
        // a step towards a place: true when it is there
        bool Go(Actor a, double u, double v, double dt, double pace = PACE)
        {
            double du = u - a.U, dv = v - a.V, d = Hyp(du, dv), s = pace * dt; if (d > .03) Turned(a, Math.Atan2(du, dv), dt, 10); if (d <= s || d < 1e-6) { a.U = u; a.V = v; return true; } a.U += du / d * s; a.V += dv / d * s; return false;
        }

        public override void Update(double dt, double t)
        {
            Hide(); clock += dt; if (St == "off") { Waits(); return; } U += dt; if (House == null || !House.Done || !sites.List.Contains(House)) { Over(); St = "off"; return; }
            if (St == "after") { grown = U < LINGER ? 1 : Math.Max(0, 1 - (U - LINGER) / .8); Kitty(dt); Shows(t); if (grown <= 0) { St = "off"; House = null; Presents.Clear(); C = left = -1; } return; }
            for (int k = Actors.Count - 1; k >= 0; k--)
            {
                var a = Actors[k]; a.T += dt; if (folk.People.Contains(a.F) && (a.St == "way" ? a.F.Next == Hook : a.F.State == "idle")) continue; Leave(a); if (a.Host) { End(); return; }
            }
            if (Actors.Count < 2) { End(); return; }
            switch (St) { case "go": Gathers(dt); break; case "cut": Opens(dt); break; case "gifts": Gives(dt); break; case "ring": Rings(dt, t); break; case "bow": Bows(dt, t); break; }
            if (St == "off" || St == "after") return; if (Host.St != "way") grown = Math.Min(1, grown + dt / .7); foreach (var p in Presents) Carried(p, dt); Kitty(dt); Shows(t);
        }
        void Waits()
        {
            if (due.Count == 0) return; var (b, from) = due[0]; if (!sites.List.Contains(b) || !b.Done) { due.RemoveAt(0); return; } if (clock < from) return; if (Side(b) < 0) { due.RemoveAt(0); folk.HwStart(b, true); return; }
            if (Wet < .15 && Start(b)) { due.RemoveAt(0); return; } if (clock > from + WAITS) { due.RemoveAt(0); folk.HwStart(b, true); return; } due[0] = (b, from);
        }
        void Leave(Actor a) { Actors.Remove(a); Presents.RemoveAll(p => p.By == a && p.At == "hand"); a.F.Hw = false; Free(a.F, .2, .8); }
        // step U1210: somebody looks into the house: the presents are inside by now
        public void Inside(Building b) { if (St == "after" && House == b && U < LINGER) U = LINGER; }
        void Over() { foreach (var a in Actors) { a.F.Hw = false; Free(a.F, .2, 1.4); } Actors.Clear(); Host = null; F = null; }
        // they go; if the ribbon is cut, what stands there stays
        void End() { Over(); if (cut) Next("after", LINGER); else { St = "off"; House = null; Presents.Clear(); C = left = -1; } }

        // they come one by one to their places and wait for the others
        void Gathers(double dt)
        {
            bool all = true; W += dt; foreach (var a in Actors)
            {
                if (a.St == "way") { all = false; continue; }
                if (a.St == "come") { all = false; bool there = false; if (!a.Host) there = Go(a, SPOT[a.K][0], SPOT[a.K][1], dt); else if (a.V > 1.12 && Math.Abs(a.U - MIDDLE) > .06) Go(a, MIDDLE, 1.12, dt); else there = Go(a, MIDDLE, STEP, dt); if (there) { a.St = "here"; a.T = 0; } }
                else if (a.Host) Turned(a, 0, dt); else Look(a, MIDDLE, STEP, dt); Stand(a);
            }
            if (!all && W > PATIENCE) { if (Host.St != "here") { End(); return; } foreach (var a in Actors.FindAll(q => q.St == "way")) Leave(a); if (Actors.Count < 2) { End(); return; } all = Actors.TrueForAll(q => q.St == "here"); } if (!all) return;
            Next("cut", CUTTING); Count++; folk.ChronOnce("hw1"); int who = folk.People.IndexOf(Host.F); Message = Home?.Invoke(Host.F) == House ? "Новоселье! " + Folk.Name(who) + " разрезает ленту у своего нового дома" : "Новоселье! Соседи собрались у нового дома"; Whose = Home?.Invoke(Host.F) == House ? Folk.Name(who) + " зовёт соседей в новый дом" : "Соседи радуются новому дому"; Say(Message);
        }
        // the ribbon: scissors, a snip, paper flies, everybody cheers
        void Opens(double dt)
        {
            foreach (var a in Actors) { if (a.Host) Turned(a, 0, dt); else Look(a, MIDDLE, STEP, dt); Stand(a, cut && U < CUTS + 2.2 ? Hop(a) : 0); }
            if (Due(CUTS - .28, dt)) Beep(2400, .05, .010, "square", 1500); if (Due(CUTS, dt)) { cut = true; Beep(3000, .06, .012, "square", 1700); folk.Party(House); double[] f = { 523, 659, 784, 1047 }; for (int k = 0; k < f.Length; k++) Beep(f[k], k == 3 ? .5 : .16, .020, "triangle", 0, .10 + k * .12); } if (U >= CUTTING) { Next("gifts", 1); }
        }
        double Hop(Actor a) => Reduced ? 0 : Math.Abs(Math.Sin(clock * 6.5 + a.F.Ph)) * .06;

        // one after another they give what they have brought
        void Gives(double dt)
        {
            var guests = Actors.FindAll(a => !a.Host); bool all = true; Actor next = guests.Exists(a => a.St == "step" || a.St == "give" || a.St == "back" && a.T < .5) ? null : guests.Find(a => a.St == "here" && Presents.Exists(q => q.By == a && q.At == "hand")); for (int k = 0; k < guests.Count; k++)
            {
                var a = guests[k]; var p = Presents.Find(q => q.By == a); if (p != null && p.At == "hand") { all = false; if (a == next) { a.St = "step"; a.T = 0; } }
                double u = a.K == 0 ? MIDDLE + .04 : FROM[a.K][0], v = a.K == 0 ? 1.09 : FROM[a.K][1];
                if (a.St == "step") { all = false; if (Go(a, u, v, dt)) { a.St = "give"; a.T = 0; } }
                else if (a.St == "give")
                {
                    all = false; if (a.K == 0) Look(a, Host.U, Host.V, dt); else Look(a, DOWN[a.K][0], DOWN[a.K][2], dt); if (a.T > .35 && p != null && p.At == "hand") { p.At = "move"; p.T = 0; p.fx = p.X; p.fy = p.Y; p.fz = p.Z; p.fyaw = p.Yaw; } if (a.T > GIVING + .4) { a.St = "back"; a.T = 0; if (a.K == 2) purr = 0; Beep(a.K == 2 ? 880 : 660 + 60 * k, .12, .010, "triangle", a.K == 2 ? 620 : 0); }
                }
                else if (a.St == "back") { all = false; if (Go(a, SPOT[a.K][0], SPOT[a.K][1], dt)) { a.St = "here"; a.T = 0; } }
                else Look(a, MIDDLE, STEP, dt); Stand(a);
            }
            // the host turns to whoever gives, steps aside for the kitten
            var with = guests.Find(a => a.St == "step" || a.St == "give"); double aside = MIDDLE + .07; Host.U += (aside - Host.U) * Math.Min(1, dt * 2); if (with != null) Look(Host, with.U, with.V + .15, dt); else Turned(Host, 0, dt); Stand(Host);
            if (!all) return; Next("ring", DANCING); Host.St = Presents.Exists(p => p.Kind == 0 && p.At == "host") ? "step" : "ring"; Host.T = 0; spin = 0; note = 0; int n = Actors.Count; r = Math.Min(.42, .27 / Math.Sin(Math.PI / n));
            // each takes the place in the ring that is nearest on the way round
            var order = new List<Actor>(guests); order.Sort((a, b) => Around(a).CompareTo(Around(b))); turn = Math.PI - .55; for (int k = 0; k < order.Count; k++) { order[k].St = "ring"; order[k].T = 0; order[k].K = 10 + k + 1; } Host.K = 10;
        }
        const double RV = 1.46;                                                                 // the middle of the ring
        double Around(Actor a) { double w = Math.Atan2(a.U - MIDDLE, a.V - RV) - (Math.PI - .55); while (w < 0) w += 2 * Math.PI; return w; }
        double[] Place(Actor a) { double w = turn + 2 * Math.PI * (a.K - 10) / Actors.Count; return new[] { MIDDLE + r * Math.Sin(w), RV + r * Math.Cos(w) }; }

        // the loaf goes on the table, then they dance; U stands still until all have their places
        bool dances; public bool Dancing => St == "ring" && dances;
        void Rings(double dt, double t)
        {
            if (Host.St == "step" || Host.St == "give")
            {
                var loaf = Presents.Find(p => p.Kind == 0); if (Host.St == "step") { if (Host.V < .985) Go(Host, MIDDLE + .14, .99, dt); else if (Go(Host, FROM[0][0], FROM[0][1], dt)) { Host.St = "give"; Host.T = 0; } }
                else { Look(Host, DOWN[0][0], DOWN[0][2], dt); if (Host.T > .35 && loaf.At == "host") { loaf.At = "move"; loaf.T = 0; loaf.fx = loaf.X; loaf.fy = loaf.Y; loaf.fz = loaf.Z; loaf.fyaw = loaf.Yaw; } if (Host.T > GIVING + .3) { Host.St = "ring"; Host.T = 0; } }
                Stand(Host);
            }
            bool ready = Host.St == "ring"; foreach (var a in Actors) { if (a.St != "ring") continue; var p = Place(a); if (!dances) { if (Hyp(p[0] - a.U, p[1] - a.V) > .02) { ready &= Go(a, p[0], p[1], dt); } else Look(a, MIDDLE, RV, dt); } else { a.U += (p[0] - a.U) * Math.Min(1, dt * 12); a.V += (p[1] - a.V) * Math.Min(1, dt * 12); Look(a, MIDDLE, RV, dt); } Stand(a, dances && !Reduced ? Math.Abs(Math.Sin(U * Math.PI / BEAT / 2)) * .032 * Math.Min(1, Math.Min(U, DANCING - U) * 2) : 0); }
            if (!dances) { U = 0; if (ready) { dances = true; U = 0; } else return; }
            double way = U < DANCING * .55 ? 1 : -1; spin += ((U > DANCING - .8 ? 0 : way * .85) - spin) * Math.Min(1, dt * 2.5); turn += spin * dt;
            double at = 0; for (int k = 0; k + 1 < TUNE.Length; k += 2) { if (k == note && U >= .2 + at) { Beep(TUNE[k], TUNE[k + 1] * BEAT * .9, .017, "triangle"); if (k % 4 == 0) { Beep(TUNE[k] / 4, .10, .014, "sine"); Hiss(1800, 900, .05, .006, 1.4); } note = k + 2; } at += TUNE[k + 1] * BEAT; }
            if (U >= DANCING) { dances = false; Next("bow", BOWS); }
        }
        void Bows(double dt, double t) { foreach (var a in Actors) { Look(a, MIDDLE, RV, dt); Stand(a, Hop(a)); } if (U >= BOWS) End(); }

        // ---- the presents
        static readonly double[] HELD = { HOLD, HOLD - .040, .092, HOLD - .012 }, OUT = { AHEAD, AHEAD, .150, AHEAD };
        void Before(Actor a, int kind, double[] to) { Folk.Drawn(a.F, out double x, out double y, out double z); double s = Math.Sin(a.F.Rot), c = Math.Cos(a.F.Rot); to[0] = x + s * OUT[kind]; to[1] = y + HELD[kind]; to[2] = z + c * OUT[kind]; to[3] = a.F.Rot; }
        readonly double[] q0 = new double[4];
        void Carried(Present p, double dt)
        {
            p.T += dt; if (p.At == "hand") { Before(p.By, p.Kind, q0); p.X = q0[0]; p.Y = q0[1]; p.Z = q0[2]; p.Yaw = q0[3]; return; } if (p.At == "host") { Before(Host, 0, q0); p.X = q0[0]; p.Y = q0[1]; p.Z = q0[2]; p.Yaw = q0[3]; return; } if (p.At != "move") return;
            bool hands = p.Kind == 0 && St == "gifts"; double x, y, z, yaw; if (hands) { Before(Host, 0, q0); x = q0[0]; y = q0[1]; z = q0[2]; yaw = q0[3]; } else { var d = DOWN[p.Kind]; Out(d[0], d[2], out x, out z); y = y0 + d[1]; yaw = dir + (p.Kind == 0 ? Math.PI / 2 : p.Kind == 1 ? .5 : p.Kind == 2 ? .35 : .22); }
            double k = SStep(0, 1, p.T / .9); p.X = p.fx + (x - p.fx) * k; p.Z = p.fz + (z - p.fz) * k; p.Y = p.fy + (y - p.fy) * k + .025 * Math.Sin(Math.PI * k) * (p.Kind == 2 ? 0 : 1); p.Yaw = p.fyaw + Wrap(yaw - p.fyaw) * k; if (p.T >= .9) { p.At = hands ? "host" : "down"; House.Gifts |= 1 << p.Kind; if (!hands) Hiss(700, 400, .08, .008, 1.2); }
        }

        // the kitten looks out of its basket, then hops up the steps and sits down there
        public bool Loose => purr > 1; const double HOP = .42, REST = .30;
        double[] Kit(out double yaw, out double squash)
        {
            double q = Math.Max(0, purr - 1.2) / (HOP + REST); int k = (int)Math.Min(HOPS.Length - 1, q), e = Math.Min(HOPS.Length - 1, k + 1); double u = k == e ? 1 : Math.Min(1, (q - k) * (HOP + REST) / HOP), up = 4 * u * (1 - u); double[] a = HOPS[k], b = HOPS[e]; double Y(double[] h, int n) => n < 3 ? h[1] : Lift(MIDDLE, h[2]);
            var p = new[] { a[0] + (b[0] - a[0]) * u, Y(a, k) + (Y(b, e) - Y(a, k)) * u + .085 * up, a[2] + (b[2] - a[2]) * u }; double way = Math.Atan2(b[0] - a[0], b[2] - a[2]), end = Math.Max(0, purr - 1.2 - (HOPS.Length - 1) * (HOP + REST)); yaw = k == e ? Math.Atan2(HOPS[k][0] - HOPS[k - 1][0], HOPS[k][2] - HOPS[k - 1][2]) + Wrap(.12 + .3 * Math.Sin(end * .7) * Math.Min(1, end / 3) - Math.PI) * SStep(.3, 1.3, end) : way; if (purr < 1.5) yaw = .35 + Wrap(HopYaw - .35) * SStep(.6, 1.2, purr); squash = k == e ? 1 + .015 * Math.Sin(clock * 3) : 1 + .10 * up - .10 * Math.Max(0, 1 - Math.Abs(u - .02) * 12); return p;
        }
        static double HopYaw => Math.Atan2(HOPS[1][0] - HOPS[0][0], HOPS[1][2] - HOPS[0][2]);
        void Kitty(double dt) { if (purr < 0) return; double was = purr; purr += dt; if (was < .3 && purr >= .3) { Beep(760, .16, .012, "triangle", 980); Beep(980, .22, .012, "triangle", 640, .16); } if (was < 9 && purr >= 9) { Beep(820, .14, .009, "triangle", 1000); Beep(1000, .20, .009, "triangle", 700, .14); } }

        void Shows(double t)
        {
            if (grown > 0)
            {
                double g = Math.Max(.001, SStep(0, 1, grown)); foreach (int s in new[] { -1, 1 }) { Out(MIDDLE + s * Herds.HWSPAN / 2, POSTS, out double px, out double pz); Posts.Put(M4.T(px, y0, pz), M4.RY(dir + s * .6), M4.S(1, g, 1)); } Out(TU, TV, out double tx, out double tz); Table.Put(M4.T(tx, y0, tz), M4.RY(dir), M4.S(g, g, g));
                double since = St == "cut" ? U - CUTS : cut ? 99 : -1, fall = since <= 0 ? 0 : 1.42 * (1 - Math.Exp(-since * 2.4) * Math.Cos(since * 5.2)), y = y0 + Herds.HWRIBBON * g, wind = Reduced ? 0 : Math.Sin(t * 1.9) * .05 * (since > 0 ? 1.6 : 1);
                foreach (int s in new[] { -1, 1 }) { Out(MIDDLE + s * Herds.HWSPAN / 2, POSTS, out double x, out double z); Ribbon.Put(M4.T(x, y, z), M4.RY(dir + (s > 0 ? Math.PI : 0) + wind * s), M4.RZ(-fall), M4.S(g, g, g)); if (s < 0) Bow.Put(M4.T(x, y, z), M4.RY(dir + wind * s), M4.RZ(-fall), M4.T((Herds.HWSPAN / 2 - .004) * g, -.018 * g, .006), M4.RZ(fall * .8), M4.S(g, g, g)); }
            }
            if (St == "cut" && U > .5 && U < CUTS + .9)      // the scissors: up to the ribbon, open, closed
            {
                double k = SStep(.5, 1.3, U) * (1 - SStep(CUTS + .3, CUTS + .9, U)), open = U < CUTS - .28 ? .42 * SStep(1.2, 1.7, U) : .42 * (1 - SStep(CUTS - .06, CUTS, U)); Out(MIDDLE + .030, POSTS - .045 - .05 * (1 - k), out double bx, out double bz); if (k > .01) for (int s = -1; s <= 1; s += 2) Blades.Put(M4.T(bx, y0 + Herds.HWRIBBON + .030 + .03 * (1 - k), bz), M4.RY(dir - Math.PI / 2 - .25), M4.RZ(-.55), s < 0 ? M4.RX(Math.PI) : M4.RX(0), M4.RZ(open / 2), M4.S(1.6 * k, 1.6 * k, 1.6 * k));
            }
            foreach (var p in Presents)
            {
                double g = p.At == "down" ? St == "after" ? Math.Max(.001, grown) : 1 : 1; bool laid = p.Kind == 0 && (p.At == "down" || p.At == "move" && St == "ring" && p.T > .75); var part = p.Kind == 0 ? laid ? Bread : Loaf : p.Kind == 1 ? Flowers : p.Kind == 2 ? Hamper : Quilt; part.Put(M4.T(p.X, p.Y, p.Z), M4.RY(p.Yaw), M4.S(g, g, g));
                if (p.Kind != 2) continue; double s = KITTY * g; if (purr < .6) { double peep = Reduced ? 0 : .25 * Math.Sin(t * 1.3); Kitten.Put(M4.T(p.X, p.Y, p.Z), M4.RY(p.Yaw), M4.T(0, .052, .024), M4.RY(peep), M4.S(s, s, s)); } else { var k = Kit(out double yaw, out double squash); Out(k[0], k[2], out double kx, out double kz); Kitten.Put(M4.T(kx, y0 + k[1], kz), M4.RY(dir + yaw), M4.S(s, s * squash, s)); }
            }
        }

        // ---- the card of a resident, how they stand, where their hands are
        public string Says(Folk.Person f)
        {
            var a = Of(f); if (a == null) return null; if (St == "ring" || St == "bow") return "водит хоровод на новоселье"; bool own = a.Host && Home?.Invoke(f) == House; if (a.Host) return a.St == "way" || a.St == "come" ? own ? "спешит встречать гостей" : "идёт на новоселье" : St == "cut" ? "разрезает ленту у нового дома" : St == "gifts" ? "принимает подарки" : "ждёт гостей у нового дома";
            return a.St == "way" || a.St == "come" ? BRINGS[a.K] : a.St == "step" || a.St == "give" ? "дарит подарок на новоселье" : "поздравляет соседей с новосельем";
        }
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands)
        {
            var a = Of(f); if (a == null || a.St == "way") return; stance = Figure.Stance.Stand; hands = Figure.Hands.Down; bool free = !Presents.Exists(p => p.At == "hand" && p.By == a || p.At == "host" && a.Host);
            if (St == "bow" || St == "cut" && cut && U < CUTS + 2.2 && free) hands = Figure.Hands.Up; else if (St == "go" && a.Host && a.St == "here" && Actors.Exists(q => q.St != "here")) hands = Figure.Hands.Wave; else if (St == "gifts" && !a.Host && a.St == "back" && a.T < 1) hands = Figure.Hands.Wave;
        }
        // from the feet, turned as f is; null: that hand is free
        public void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left)
        {
            right = left = null; var a = Of(f); if (a == null) return; Folk.Drawn(f, out double x, out double y, out double z);
            if (Dancing && U > .1 && U < DANCING - .1)      // hand in hand
            {
                int n = Actors.Count; Actor By(int d) => Actors.Find(q => q.K == 10 + ((a.K - 10 + d) % n + n) % n); foreach (int d in new[] { 1, -1 }) { var o = By(d); if (o == null || o == a) continue; Folk.Drawn(o.F, out double ox, out double oy, out double oz); Reach(f, x, y, z, (x + ox) / 2, (y + oy) / 2 + .185, (z + oz) / 2, ref right, ref left, .38); } return;
            }
            if (St == "cut" && a.Host && U > .7 && U < CUTS + .6) { double up = steps ? deck - .007 : 0; right = new Grips.At(.012, Herds.HWRIBBON + .062 - up, .066); left = new Grips.At(.090, Herds.HWRIBBON - .012 - up, .130); return; }
            foreach (var p in Presents)
            {
                bool mine = p.At == "hand" && p.By == a || p.At == "host" && a.Host || p.At == "move" && (St == "gifts" ? p.By == a || p.Kind == 0 && a.Host : a.Host); if (!mine) continue; double s = Math.Sin(p.Yaw), c = Math.Cos(p.Yaw), gx = p.Kind == 0 ? .066 : p.Kind == 1 ? .044 : p.Kind == 2 ? .022 : .058, gy = p.Kind == 0 ? -.006 : p.Kind == 1 ? .040 : p.Kind == 2 ? Herds.HWHANDLE : -.004;
                foreach (int e in new[] { -1, 1 }) Reach(f, x, y, z, p.X + c * gx * e, p.Y + gy, p.Z - s * gx * e, ref right, ref left, .235); return;
            }
        }
        // a hand to a point of the world, if it reaches so far
        static void Reach(Folk.Person f, double x, double y, double z, double px, double py, double pz, ref Grips.At? right, ref Grips.At? left, double far)
        {
            double s = Math.Sin(f.Rot), c = Math.Cos(f.Rot), dx = px - x, dz = pz - z, u = dx * c - dz * s, w = dx * s + dz * c, v = py - y; double Off(int e) { double a = u - e * Grips.ARM_X, b = v - Grips.ARM_Y; return Math.Sqrt(a * a + b * b + w * w); }
            bool l = left.HasValue ? false : right.HasValue || u > 0; if (Off(l ? 1 : -1) > far) return; if (l) left = new Grips.At(u, v, w); else right = new Grips.At(u, v, w);
        }
    }
}
