// Step U1263: two neighbours nail a wall together beside a building site (Core/Boardwall: what belongs where; models: Core/Boardware). The frame stands on its props before the site, three boards lie on a low bench before it: both take one
// by its ends, hold it to the empty place, and each hits the nail on its side, in turns; the finished wall is carried to the site and leans there. When the player looks on (Runtime/WallcrewPanel), it is the player who chooses the board and
// swings the hammer; each wall brings the site's end a little nearer (Construction.Quicken). By themselves they do the same, one wall, where a building is going to take a while.
// Places are the yard's (Core/Gathering): x to the right from the wall's middle, z toward whoever looks at it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Wallcrew : Gathering
    {
        public const int STACK = 3; public const double BENCH = .60, EVERY = .142, WALLV = 1.30, SWINGS = .50, FALLS = .085, BACKS = .17, QUICK = .22, BRINGS = 1.15, CARRIES = 2.1, GROWS = .7;      // the bench before the wall, its boards so far apart; where in the yard the wall stands; seconds: the hammer up, down, off the nail; a swing that is no swing yet; a board to the wall, the wall to the site, a new frame
        const double ENDS = .135, STANDS = .175, STEPS = .085, LEAN = .17; const int FAR = 5;      // how far beside a board's end they stand, and before the wall; the box for the top row; how a finished wall leans; a lawn so far off at most
        public readonly Boardwall Wall; public string Show { get; private set; } = "grow"; public double ShowT { get; private set; } public bool Watched, Lawn; public int Chosen { get; private set; } = -1; public int Wrong { get; private set; }      // Chosen: the board they have taken; Wrong: −1 it was too short, 1 too long
        public Action<double, double, double, double, double, double, bool> Flat; public Action<Building> Raised;      // Flat: here no grass stands (Core/Spreads)
        public Action<bool> Struck; public int Walls;      // a wall is done; a blow, true: the nail is in; so many walls here this time
        readonly Part[] frames; readonly Part plank, bench, nail, hammer, prop, mark, box, lamp, flame; readonly Light glow; readonly Light[] halos = new Light[2]; readonly List<int> stack = new List<int>(); int phase, sub; bool held; double swing, power, rest, idle, laid, grown, step; readonly double[] boxed = new double[2]; readonly double[] home = new double[16], one = new double[16], two = new double[16];

        protected override string Hook => "wallcrew"; public override string Title => "Помочь на стройке";
        public Wallcrew(LandShape land, Lands lands, Construction sites, Folk folk) : base(land, lands, sites, folk, 1263)
        {
            Wall = new Boardwall(() => Rand() * .9999); frames = new Part[Boardwall.PLANS.Length]; for (int k = 0; k < frames.Length; k++) frames[k] = NewPart("own_bw_frame" + k, 1 + STACK, true); plank = NewTinted("own_bw_plank", 52, true); bench = NewPart("own_bw_bench", 1, true); nail = NewPart("own_bw_nail", 80, false); hammer = NewPart("own_bw_hammer", 2, true); prop = NewPart("own_bw_prop", 4, true); mark = NewTinted("own_bw_mark", 1, false); box = NewPart("own_sy_stool", 2, true);
            lamp = NewPart("own_stl_lamp", 2, true); flame = NewPart("rs_wm_core", 2, false, 0xffd27a); glow = NewLight(0xffb45a, false); glow.Far = 2.6; glow.Walks = true; for (int k = 0; k < 2; k++) halos[k] = NewLight(0xffb45a, false); X = Z = -1e3; Cool = 40;
        }
        public bool On => St == "on"; public bool At(Building b) => On && b != null && House == b; public override bool Takes(int c) => On && c >= 0 && (c == C || c == left);

        // ---- where: the yard before the site or beside it; else a lawn some steps away
        public bool Fits(Building b) => sites.Campaign.Active && b != null && !b.Done && !b.Ruin && sites.List.Contains(b) && !lands.Hidden(land.Idx(b.I, b.J)) && Place1(b, out _, out _, out _);
        bool Place1(Building b, out int i, out int j, out int side) { i = b.I; j = b.J; side = b.T == Shipwrights.KIND ? -1 : Side(b, true); if (side >= 0) return true; side = 0; return Clearing(b.I + 1, b.J + 2, FAR, out i, out j); }
        // the site the player may help at: the one nearest to where they look that still needs a while
        public Building Site(double x, double z) { Building best = null; double least = 1e9; foreach (var b in sites.List) { if (b.Done || b.Ruin || sites.LeftSeconds(b) < 8) continue; double d = Hyp(b.I + 1 - x, b.J + 1 - z); if (d < least && Fits(b)) { least = d; best = b; } } return best; }

        // whether there is such a site at all; asked for often, looked up now and then
        bool any; double asks = -1e9; public bool Calls { get { if (clock - asks > 3 || clock < asks) { asks = clock; any = Site(X > 0 ? X : land.W / 2, Z > 0 ? Z : land.H / 2) != null; } return any; } }

        // now: the player comes, both are there at once; else they walk there
        public bool Start(Building b, bool now)
        {
            if (On && House != b) Finish(); if (!On) { if (b == null || b.Done || b.Ruin || !Place1(b, out int i, out int j, out int side)) return false; House = b; Settle(i, j, side, land.Heights[side == 0 ? land.Idx(i, j + 2) : land.Idx(b.I, b.J)], false, 0); Lawn = i != b.I || j != b.J; St = "on"; Show = "grow"; ShowT = grown = laid = 0; stack.Clear(); Walls = 0; Chosen = -1; phase = 0; held = false; swing = 0; idle = 0; boxed[0] = boxed[1] = 0; if (Wall.Whole) Wall.Another(); else if (Wall.Done > 0) Wall.Clean(); }
            if (now) { foreach (var a in Actors) if (a.St is "way" or "come") Here(a); while (Actors.Count < 2) { var f = Helper(); if (f == null) break; f.Path = null; f.State = "idle"; f.Next = "idle"; f.Wait = 99; f.Hw = true; var a = new Actor { F = f, K = Actors.Exists(q => q.K == 0) ? 1 : 0 }; Actors.Add(a); Here(a); } grown = 1; if (Actors.Count < 2) { Finish(); return false; } if (Show == "grow") Turn("pick"); return true; }
            var two1 = new List<Folk.Person>(); foreach (var f in folk.People) if (folk.SceneFree(f) && Hyp(f.X - X, f.Z - Z) < 24) two1.Add(f); two1.Sort((p, q) => Hyp(p.X - X, p.Z - Z).CompareTo(Hyp(q.X - X, q.Z - Z))); foreach (var f in two1) { if (Actors.Count >= 2) break; var path = folk.PathTo(folk.CellOf(f), Actors.Count == 0 ? left : C, 60); if (path == null) continue; Actors.Add(new Actor { F = f, K = Actors.Count }); folk.Send(f, path, Hook); } if (Actors.Count < 2) { Finish(); return false; } K++; return true;
        }
        // whoever has time, then a builder of this site, then one of another (in the first minutes of a game everybody builds), then somebody who can leave the work for a while
        Folk.Person Helper()
        {
            Folk.Person best = null; double least = 1e9; foreach (var f in folk.People) { if (Of(f) != null || f.Away || f.CarryR != null || f.Load || f.Rest || f.Hw || f.Ham) continue; bool free = f.Builds == 0 && folk.SceneFree(f), builds = f.JobKind == "build" && f.State == "work", own = builds && f.JobB == House; if (!builds && f.Builds != 0) continue; if (!free && !builds && !folk.Spares(f) || !free && folk.SceneHolds != null && folk.SceneHolds(f)) continue; double d = Hyp(f.X - X, f.Z - Z) + (free ? 0 : own ? 10 : builds ? 18 : 30); if (d < least) { least = d; best = f; } }
            if (best == null) return folk.Yields?.Invoke(); if (!folk.SceneFree(best)) { if (best.JobKind == "build") folk.Callsaway(best); else if (!folk.Leaves(best)) return null; } return best;
        }
        void Here(Actor a) { a.St = "here"; a.T = 0; var f = a.F; f.Path = null; f.State = "idle"; f.Next = "idle"; f.Wait = 99; f.Hw = true; double s = Side1(a); a.U = s * (Boardwall.HALF + .20); a.V = WALLV + .30; a.Rot = Math.Atan2(-s, -.55) + dir; Stand(a); }
        public override bool Arrive(Folk.Person f) { if (f.Next != Hook) return false; f.State = "idle"; f.Next = "idle"; if (Of(f) is Actor a) { f.Wait = 99; Come(a); } else f.Wait = .3; return true; }
        void Finish() { foreach (var a in Actors) { if (a.St == "way" && a.F.Next == Hook) { a.F.Next = "idle"; a.F.State = "idle"; } Frees(a, .3, 1.4); } Actors.Clear(); St = "off"; House = null; C = left = -1; Hide(); held = false; phase = 0; swing = 0; Cool = 70 + Rand() * 60; }
        public void Stop() { if (On) Finish(); }

        // ---- what the player does
        public bool Picks => On && Show == "pick" && ShowT > .25 && laid >= 1; public bool Nails => On && Show == "nail" && Wall.Hand >= 0; public double Swing => swing;
        public bool Take1(int k) { if (!Picks || k < 0 || k >= Boardwall.CHOICE) return false; Chosen = k; Wrong = Wall.Pick(k); Turn(Wrong == 0 ? "fetch" : "wrong"); idle = 0; Beep(420, .05, .014, "triangle", 300); return true; }
        // the hammer goes up as long as the finger is down
        public bool Raise() { if (!Nails) return false; held = true; idle = 0; if (phase == 0 || phase == 3) { phase = 1; if (swing < .05) swing = .05; } return true; }
        public void Release() => held = false;

        void Turn(string show) { Show = show; ShowT = 0; sub = 0; }
        static double Side1(Actor a) => a.K == 0 ? -1 : 1; double Benchz(int k) => BENCH + (k - 1) * EVERY;
        bool To(Actor a, double x, double z, double dt) { bool there = Go(a, x, WALLV + z, dt); return there; }
        void Faces(Actor a, double x, double z, double dt, double quick = 9) => Turned(a, Math.Atan2(x - a.U, z + WALLV - a.V), dt, quick);

        public override void Update(double dt, double t)
        {
            Hide(); clock += dt; step = dt; if (St == "off") { if ((Cool -= dt) <= 0) { Cool = 25 + Rand() * 25; if (sites.Campaign.Active && Wet < .25 && EveNow < .9) Begins(); } return; }
            if (House == null || House.Done || !sites.List.Contains(House)) { Finish(); return; } for (int k = Actors.Count - 1; k >= 0; k--) if (!Stays(Actors[k])) { Frees(Actors[k], .2, 1); Actors.RemoveAt(k); } if (Actors.Count < 2) { Finish(); return; }
            bool all = true; foreach (var a in Actors) { a.T += dt; if (a.St == "way") { all = false; if (a.T > 90) { Finish(); return; } continue; } if (a.St == "come") { all = false; double s = Side1(a); if (Go(a, s * (Boardwall.HALF + .20), WALLV + .30, dt)) { a.St = "here"; a.T = 0; } Stand(a); } }
            if (all || Show == "grow" && Actors.Exists(a => a.St == "here")) { ShowT += dt; grown = Math.Min(1, grown + dt / GROWS); laid = Math.Min(1, laid + dt / .45); } if (all) { Works(dt); if (!On) return; } Draws1(t);
        }
        // by themselves: where a building takes a while yet
        void Begins() { Building best = null; double most = -1; foreach (var b in sites.List) { if (b.Done || b.Ruin || b.BuildSince <= 0 || sites.LeftSeconds(b) < 150 || !InView(b.I + 1, b.J + 1)) continue; double r = Rand(); if (r > most && Fits(b)) { most = r; best = b; } } if (best != null && Start(best, false)) Cool = 5; }

        void Works(double dt)
        {
            Actor l = Actors.Find(a => a.K == 0), r = Actors.Find(a => a.K == 1); if (l == null || r == null) { Finish(); return; } bool alone = !Watched; idle += dt; var g = Wall.Next; double up = 0;
            switch (Show)
            {
                case "grow": Waits(l, dt); Waits(r, dt); if (ShowT > GROWS + .15) Turn("pick"); break;
                case "pick": Waits(l, dt); Waits(r, dt); if (alone && ShowT > 1.3) { int k = Wall.Right; if (Rand() < .12) k = (k + 1) % Boardwall.CHOICE; Take1(k); } break;
                case "fetch": case "wrong":
                    {
                        // to the bench, to the wall with the board between them, and back with it when it does not fit
                        double h = Wall.Lies[Chosen] / 2 + ENDS, h0 = Math.Max(h, .36), z = Benchz(Chosen); if (sub == 0) { bool a = To(l, -h0, z, dt), b = To(r, h0, z, dt); if (a) Faces(l, 0, z, dt); if (b) Faces(r, 0, z, dt); if (a && b && (ShowT += 0) > .3) { sub = 1; ShowT = 0; Hiss(900, 500, .06, .012, 1); } break; }
                        double k = sub == 1 ? SStep(0, BRINGS, ShowT) : sub == 2 ? 1 : 1 - SStep(0, BRINGS * .8, ShowT), ku = SStep(.15, 1, k), kv = SStep(0, .85, k); foreach (var a in new[] { l, r }) { double s = Side1(a), x0 = s * (h0 + (h - h0) * Math.Min(1, k * 3)), x1 = g.Middle + s * h; a.U = x0 + (x1 - x0) * ku; a.V = WALLV + z + (STANDS - z) * kv; Turned(a, Math.Atan2(-s, -.95 * SStep(.5, 1, k)), dt, 10); }
                        up = g.Row == Boardwall.ROWS - 1 ? SStep(.55, .95, k) : 0;
                        if (sub == 1 && ShowT >= BRINGS) { if (Show == "fetch") { Knock(g.Middle, g.Y, .5); phase = 0; swing = 0; rest = 0; Turn("nail"); } else { sub = 2; ShowT = 0; Beep(260, .14, .018, "triangle", 190); } } else if (sub == 2 && ShowT > 1.5) { sub = 3; ShowT = 0; } else if (sub == 3 && ShowT >= BRINGS * .8) { Chosen = -1; Hiss(700, 400, .05, .012, 1); Turn("pick"); } break;
                    }
                case "nail":
                    {
                        up = g.Row == Boardwall.ROWS - 1 ? 1 : 0; foreach (var a in new[] { l, r }) { double s = Side1(a); To(a, g.Middle + s * (g.Long / 2 + ENDS), STANDS, dt); Faces(a, g.Middle + s * (g.Long / 2 - .045), 0, dt); }
                        int hand = Wall.Hand; if (alone && hand >= 0 && phase == 0 && (rest += dt) > .22) { rest = 0; Raise(); held = true; } if (alone && phase == 1 && swing >= .8) held = false;
                        switch (phase)
                        {
                            case 1: swing = Math.Min(1, swing + dt / SWINGS); if (!held && swing >= QUICK) { power = Math.Min(1, (swing - QUICK) / (.94 - QUICK)); phase = 2; } break;
                            case 2: swing -= dt / FALLS * Math.Max(.4, power + .2); if (swing <= 0) { swing = 0; phase = 3; rest = 0; bool home1 = Wall.Hit(power); Blow(hand, power, home1); Struck?.Invoke(home1); } break;
                            case 3: rest += dt; if (rest > BACKS) { phase = 0; rest = 0; } break;
                        }
                        if (hand < 0 && ShowT > .2 && phase == 0 && (rest += dt) > .28) { Chosen = -1; Wall.Goes(); rest = 0; laid = 0; if (Wall.Whole) { double[] f = { 523, 659, 784 }; for (int k = 0; k < 3; k++) Beep(f[k], .18, .018, "triangle", 0, k * .11); Turn("lift"); } else Turn("pick"); } break;
                    }
                case "lift":
                    {
                        double h = Boardwall.HALF + ENDS - .02; if (sub == 0) { bool a = To(l, -h, .06, dt), b = To(r, h, .06, dt); if (a) Faces(l, 0, .06, dt); if (b) Faces(r, 0, .06, dt); if (a && b && ShowT > .5) { sub = 1; ShowT = 0; if (stack.Count >= STACK) stack.RemoveAt(0); Beep(180, .18, .016, "triangle", 240); } break; }
                        double k = SStep(.25, CARRIES - .3, ShowT); foreach (var a in new[] { l, r }) { a.V = WALLV + .06 + (Backz(stack.Count) + .10 - .06) * k; Turned(a, -Side1(a) * Math.PI / 2, dt); } if (ShowT < CARRIES) break; Knock(0, .3, .9); stack.Add(Wall.At); Walls++; var b0 = House; Wall.Another(); grown = laid = 0; Raised?.Invoke(b0); if (!On) return; if (alone && Left1()) { Finish(); return; } Turn("grow"); break;
                    }
            }
            for (int k = 0; k < 2; k++) boxed[k] = Math.Max(0, Math.Min(1, boxed[k] + (up > 0 ? 1 : -1) * dt / .25)); foreach (var a in Actors) { if (a.St != "here") continue; Stand(a, STEPS * up); a.F.RotX = 0; }
        }
        bool Left1() => Walls > 0;
        void Waits(Actor a, double dt) { double s = Side1(a); if (To(a, s * (Boardwall.HALF + .20), .30, dt)) Faces(a, Show == "pick" ? 0 : 0, Show == "pick" && Math.Sin(clock * .7 + a.K * 2) > -.2 ? BENCH : .05, dt, 5); }
        double Backz(int n) => -.335 + .048 * n;

        void At1(double x, double y, double z, out double wx, out double wy, out double wz) { Out(x, WALLV + z, out wx, out wz); wy = y0 + y; }
        void Blow(int hand, double strong, bool home1)
        {
            var g = Wall.Next; double f = (hand == 0 ? 300 : 340) * (1 + .06 * Rand()); Beep(f, .07, .022 + .014 * strong, "triangle", f * .62); Hiss(1900, 700, .035, .024 + .018 * strong, 1.1); if (home1) Beep(1180 + 90 * hand, .09, .010, "sine", 1180); At1(Boardwall.Nailx(g, Math.Max(0, hand)), g.Y, .03, out double x, out double y, out double z);
            if (!Reduced && Clod != null) for (int k = 0; k < (home1 ? 5 : 2); k++) { double a = dir + (Rand() - .5) * 2.4, v = .25 + .5 * Rand(); Clod(x, y, z, Math.Sin(a) * v, .35 + .6 * Rand(), Math.Cos(a) * v, .5 + .3 * Rand(), .010 + .008 * Rand(), 0xd8a868); }
        }
        void Knock(double x, double y, double strong) { Beep(210, .09, .020 * strong + .008, "triangle", 130); Hiss(800, 350, .07, .020 * strong + .006, 1); }
        static readonly double[] GLOWS = { 1, .74, .28, 1.5 }; static readonly M4.Turn HERE = M4.T(0, 0, 0);
        // how high somebody's hammer is just now, and where its hand is, from the wall's middle
        double Raised1(int hand) => Show == "nail" && Wall.Hand == hand || Show == "nail" && phase >= 2 && last == hand ? swing : .30; int last;

        void Draws1(double t)
        {
            Out(1, 1, out double rx, out double rz); Out(0, 1, out double ox, out double oz); Out(0, WALLV + .34, out double fx, out double fz); Flat?.Invoke(fx, fz, rx - ox, rz - oz, 1.0, .66, false);
            Out(0, WALLV, out double hx, out double hz); M4.Into(home, M4.T(hx, y0, hz), M4.RY(dir)); double gr = grown * grown * (3 - 2 * grown); var p = Wall.Now; double lift = Show == "lift" && sub == 1 ? SStep(.25, CARRIES - .3, ShowT) : 0, high = Show == "lift" && sub == 1 ? .055 * SStep(0, .3, ShowT) * (1 - SStep(CARRIES - .35, CARRIES - .05, ShowT)) : 0;
            // the wall that is being made, with its boards and nails; those that are done
            if (gr > .01) { M4.Into(one, home, M4.T(0, high, Backz(stack.Count) * lift), M4.RX(-LEAN * lift), M4.S(1, Math.Max(.01, gr), 1)); frames[Wall.At].Put(one, HERE); for (int k = 0; k < Wall.Done; k++) Board1(one, p.Gaps[k], k, 1); if (lift <= 0) foreach (double x in new[] { -.56, .56 }) prop.Put(home, M4.T(x, 0, 0), M4.S(1, Math.Max(.01, gr), 1)); }
            for (int n = 0; n < stack.Count; n++) { M4.Into(two, home, M4.T(0, 0, Backz(n)), M4.RX(-LEAN)); frames[stack[n]].Put(two, HERE); var q = Boardwall.PLANS[stack[n]]; for (int k = 0; k < q.Gaps.Length; k++) Board1(two, q.Gaps[k], k, n == stack.Count - 1 ? 1 : 0); } if (Lawn && stack.Count > 0) foreach (double x in new[] { -.5, .5 }) prop.Put(home, M4.T(x, 0, Backz(0)), M4.RX(-LEAN * .8));
            bench.Put(home, M4.T(0, 0, BENCH)); var g = Wall.Next; bool works = !Wall.Whole && Show != "lift" && Show != "grow";
            // the three boards; the one they carry; the one that waits for its nails; the empty place
            if (works || Show == "grow") for (int k = 0; k < Boardwall.CHOICE; k++) { if (k == Chosen && (sub > 0 || Show == "nail")) continue; if (Show == "nail" && k == Chosen) continue; double s = SStep(0, 1, laid * 1.6 - .3 * k); if (s <= .01) continue; plank.In(Woodof(Wall.Done * 3 + k)).Put(home, M4.T(.02 * (k - 1), Herds.WALLBENCH + .012, Benchz(k)), M4.RX(-Math.PI / 2), M4.S(Wall.Lies[k] * s, s, s)); }
            if (Chosen >= 0 && works)
            {
                double k = Show == "nail" ? 1 : sub == 0 ? 0 : sub == 1 ? SStep(0, BRINGS, ShowT) : sub == 2 ? 1 : 1 - SStep(0, BRINGS * .8, ShowT); if (sub > 0 || Show == "nail") { Carried(k, out double x, out double y, out double z, out double tilt); var c = Woodof(Wall.Done * 3 + Chosen); plank.In(c).Put(home, M4.T(x, y, z), M4.RX(tilt), M4.S(Wall.Lies[Chosen] - .003, 1, 1)); colours[Wall.Done] = c; }
                if (Show == "nail") for (int n = 0; n < 2; n++) nail.Put(home, M4.T(Boardwall.Nailx(g, n), g.Y, .011 - Herds.NAILOUT * Wall.Deep(n)));
            }
            if (works && Show != "nail" && !(Show == "fetch" && sub == 1 && ShowT > BRINGS * .8)) { double b = Reduced ? .95 : .94 + .18 * Math.Sin(clock * 3.4); var c = new[] { GLOWS[0] * b, GLOWS[1] * b, GLOWS[2] * b, GLOWS[3] }; mark.In(c).Put(home, M4.T(g.Middle, g.Y, -.0125), M4.S(g.Long - .006, 1, 1)); }
            foreach (var a in Actors) if (a.St == "here") Tools(a); for (int k = 0; k < 2; k++) if (boxed[k] > .01) { double s = k == 0 ? -1 : 1, e = SStep(0, 1, boxed[k]); box.Put(home, M4.T(g.Middle + s * (g.Long / 2 + ENDS), 0, STANDS), M4.S(.62 * e, STEPS / Skiffs.STOOL * e, .62 * e)); }
            double eve = EveNow; glow.On = halos[0].On = halos[1].On = false; if (eve <= .25) return; double e1 = SStep(.25, .6, eve); At1(0, .52, .80, out double gx, out double gy, out double gz); glow.On = true; glow.Meant = Watched; glow.X = gx; glow.Y = gy; glow.Z = gz; glow.Alpha = 0; glow.Power = 1.9 * e1;
            for (int k = 0; k < 2; k++) { double lx = k == 0 ? -1.16 : 1.16, lz = k == 0 ? .30 : .42; lamp.Put(home, M4.T(lx, .17 * 1.25, lz), M4.S(1.25, 1.25, 1.25)); flame.Put(home, M4.T(lx, .17 * 1.25, lz), M4.S(1.25, 1.25, 1.25)); var h = halos[k]; At1(lx, .13, lz, out double x, out double y, out double z); h.On = true; h.X = x; h.Y = y; h.Z = z; h.Size = .62; h.Alpha = .46 * e1; h.Power = .9 * e1; h.Far = 1.5; }
        }
        readonly double[][] colours = new double[16][];
        static double[] Woodof(int k) => Herds.Wood1(k);
        void Board1(double[] at, Boardwall.Gap g, int k, int nails) { bool now = at == one; plank.In(now && colours[k] != null ? colours[k] : Woodof(k * 3 + 1)).Put(at, M4.T(g.Middle, g.Y, 0), M4.S(g.Long - .003, 1, 1)); if (nails > 0) for (int n = 0; n < 2; n++) nail.Put(at, M4.T(Boardwall.Nailx(g, n), g.Y, .011 - Herds.NAILOUT)); }
        // the board between the bench (0) and the wall (1)
        void Carried(double k, out double x, out double y, out double z, out double tilt)
        {
            var g = Wall.Next; double ku = SStep(.15, 1, k), kv = SStep(0, .85, k), z0 = Benchz(Chosen), y1 = Show == "wrong" ? g.Y : g.Y, zw = Show == "wrong" ? .034 : 0; x = g.Middle * ku; y = Herds.WALLBENCH + .012 + (y1 - Herds.WALLBENCH - .012) * SStep(.25, 1, k) + .07 * Math.Sin(Math.PI * Math.Min(1, k * 1.15)) * (k < .87 ? 1 : 0); z = z0 + (zw - z0) * kv; tilt = -Math.PI / 2 * (1 - SStep(.1, .8, k)); if (Show == "wrong" && sub == 2 && !Reduced) x += .012 * Math.Sin(ShowT * 9) * Math.Max(0, 1 - ShowT);
        }

        // ---- hands and hammers
        bool Holds1(Actor a) => a.St == "here" && Chosen >= 0 && Show is "fetch" or "wrong" && sub > 0;
        // the hammer's hand and its axes, in the wall's places: s how high it is raised
        void Hammered(Actor a, double s, out double[] hand, out double[] along, out double[] face)
        {
            var g = Wall.Next; double e = Side1(a); int n = a.K; double nx = Boardwall.Nailx(g, n), ny = g.Y, nz = .011 + (Herds.NAILOUT + .0068) * (1 - Wall.Deep(n)); double[] d0 = { -e * .955, .296, 0 }, r0 = { e * .52, .80, .30 }; double k = s, yaw = a.Rot - dir, lx = e * .128, lz = .010; along = Unit(new[] { d0[0] + (r0[0] - d0[0]) * k, d0[1] + (r0[1] - d0[1]) * k, d0[2] + (r0[2] - d0[2]) * k }); double dot = along[2]; face = Unit(new[] { -dot * along[0], -dot * along[1], 1 - dot * along[2] });
            // at the nail its head touches the nail's; raised the hand is beside the ear, on the side of whoever looks on
            double[] low = { nx - d0[0] * Herds.WALLHEAD, ny - d0[1] * Herds.WALLHEAD, nz + .032 }, high = { a.U + lx * Math.Cos(yaw) + lz * Math.Sin(yaw), .388 + STEPS * boxed[n], a.V - WALLV - lx * Math.Sin(yaw) + lz * Math.Cos(yaw) }; hand = new[] { low[0] + (high[0] - low[0]) * k, low[1] + (high[1] - low[1]) * k, low[2] + (high[2] - low[2]) * k };
        }
        static double[] Unit(double[] a) { double l = Math.Sqrt(a[0] * a[0] + a[1] * a[1] + a[2] * a[2]); return new[] { a[0] / l, a[1] / l, a[2] / l }; }
        void Tools(Actor a)
        {
            if (Show == "nail") { double s = Wall.Hand == a.K || phase == 3 && last == a.K ? Math.Max(swing, phase == 3 ? .12 * rest / BACKS : .30 * (phase == 0 ? 1 : 0)) : .42; if (phase != 0 && Wall.Hand == a.K) last = a.K; held1[a.K] += (s - held1[a.K]) * (phase is 1 or 2 && Wall.Hand == a.K || phase == 3 && last == a.K ? 1 : 1 - Math.Exp(-step * 14)); Hammered(a, held1[a.K], out var h, out var y, out var x); double[] z = { x[1] * y[2] - x[2] * y[1], x[2] * y[0] - x[0] * y[2], x[0] * y[1] - x[1] * y[0] }; var m = new double[16]; for (int k = 0; k < 3; k++) { m[k] = x[k]; m[4 + k] = y[k]; m[8 + k] = z[k]; m[12 + k] = h[k]; } m[15] = 1; hammer.Put(home, m); return; }
            // at the belt, head upwards
            Folk.Drawn(a.F, out double px, out double py, out double pz); double side1 = a.K == 0 ? -1 : 1; hammer.Put(M4.T(px, py, pz), M4.RY(a.Rot), M4.T(side1 * .098, .118, .012), M4.RZ(side1 * -.10), M4.S(.86, .86, .86));
        }
        readonly double[] held1 = { .42, .42 };
        Grips.At Own(Actor a, double x, double y, double z) { At1(x, y, z, out double wx, out double wy, out double wz); Folk.Drawn(a.F, out double px, out double py, out double pz); double s = Math.Sin(a.Rot), c = Math.Cos(a.Rot), dx = wx - px, dz = wz - pz; return new Grips.At(dx * c - dz * s, wy - py, dx * s + dz * c); }
        public void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left1)
        {
            right = left1 = null; var a = Of(f); if (a == null || a.St != "here") return; double e = Side1(a); Grips.At one1, two1; if (Show == "nail") { var g = Wall.Next; Hammered(a, held1[a.K], out var h, out _, out _); one1 = Own(a, h[0], h[1], h[2]); two1 = Own(a, g.Middle + e * (g.Long / 2 + .005), g.Y - .02, .020); if (e < 0) { right = one1; left1 = two1; } else { left1 = one1; right = two1; } return; }
            if (Holds1(a)) { double k = sub == 1 ? SStep(0, BRINGS, ShowT) : sub == 2 ? 1 : 1 - SStep(0, BRINGS * .8, ShowT); Carried(k, out double x, out double y, out double z, out double tilt); x += e * (Wall.Lies[Chosen] / 2 - .012); double w = .040, cy = w * Math.Cos(tilt), cz = w * Math.Sin(tilt); one1 = Own(a, x, y + cy, z + cz + .008); two1 = Own(a, x, y - cy, z - cz + .008); if (one1.X > two1.X) { left1 = one1; right = two1; } else { left1 = two1; right = one1; } return; }
            if (Show == "lift" && sub == 1) { double k = SStep(.25, CARRIES - .3, ShowT), zz = .0 + Backz(stack.Count) * k; one1 = Own(a, e * (Boardwall.HALF + .006), .26, zz + .030); two1 = Own(a, e * (Boardwall.HALF + .006), .33, zz - .030); if (one1.X > two1.X) { left1 = one1; right = two1; } else { left1 = two1; right = one1; } }
        }
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(f); if (a == null || a.St == "way") return; stance = Figure.Stance.Stand; hands = Figure.Hands.Down; }

        // ---- what is said
        public string Tells()
        {
            switch (Show) { case "pick": return Wrong != 0 && ShowT < 2.5 ? "Возьмите другую доску" : "Какая доска подойдёт к просвету? Коснитесь её"; case "fetch": return "Несут доску к стене"; case "wrong": return sub < 2 ? "Примеряют доску" : Wrong < 0 ? "Коротка: останется щель" : "Длинна: сюда не войдёт"; case "nail": return Wall.Hand < 0 ? "Держится крепко" : "Нажмите, подержите и отпустите: чем выше замах, тем глубже гвоздь"; case "lift": return "Готово! Взяли и понесли к стройке"; default: return "Ставят новую раму"; }
        }
        public string Says(Folk.Person f) => Of(f) == null ? null : "сколачивает стену для стройки";
        // where one looks, from the yard's point of the world: 0 all of it
        public void Look(out double x, out double y, out double z, out double turn) { At1(0, .150, .28, out x, out y, out z); turn = dir; }
        // a place measured from the wall's middle, in the world
        public double[] World(double x, double y, double z) { At1(x, y, z, out double wx, out double wy, out double wz); return new[] { wx, wy, wz }; }
        // the nail whose turn it is
        public void Nail1(out double x, out double y, out double z) { var g = Wall.Next; At1(Boardwall.Nailx(g, Math.Max(0, Wall.Hand)), g.Y, .05, out x, out y, out z); }
        // the ends of the k-th board on the bench, for a finger
        public void Lying(int k, out double ax, out double ay, out double az, out double bx, out double by, out double bz) { At1(-Wall.Lies[k] / 2, Herds.WALLBENCH + .02, Benchz(k), out ax, out ay, out az); At1(Wall.Lies[k] / 2, Herds.WALLBENCH + .02, Benchz(k), out bx, out by, out bz); }
    }
}
