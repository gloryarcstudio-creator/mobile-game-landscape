// Step U1264: picking berries with a neighbour (rules: Core/Berrying, models: Core/Berryware, Runtime/BerryPanel). Any bush with berries will do, so there is something to do from the first minute of a game on. The bush is the one that
// stands there: while it is being picked its bare picture stands on the map, and the berries on the side of whoever looks at it hang on it one by one. What the finger touches leaps into the basket; the neighbour picks some too,
// and lifts the basket when it is full. Afterwards the bush grows new berries as after any gatherer.
// The frame is the yard's (Core/Gathering): u to the right of the bush's middle, v toward whoever looks at it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Berrylife : Gathering
    {
        public const double BASKETU = .44, BASKETV = .56, STANDU = .74, STANDV = .26, LIFTS = .7, AGAIN = 2.6, REACHES = .5, EACH = 2.2; const int FAR = 46, LOOKS = 60;      // where the basket stands, where the neighbour does; seconds: the basket goes up, the neighbour's next berry, its hand goes there; so far off a bush at most, so many of them looked at
        public Berrying Play { get; private set; } public int Bush { get; private set; } = -1; public double Size { get; private set; } = 1; public string Show { get; private set; } = "off"; public double ShowT { get; private set; } public bool Watched;
        public Action<Berrying> Full; public Action<Berrying.Berry> Fell; public Action<double, double, double, double, double, double, bool> Flat;      // the basket is full; a berry has come off; here no grass stands (Core/Spreads)
        readonly Part berries, pods, basket, lady, wing, lamp, flame; readonly Light glow, halo; readonly double[] home = new double[16], one = new double[16]; double step, lifts, waits, runs, sings; int hand = -1, tune; double reach, standU = STANDU, standV = STANDV; const double ARM = .29, LEAN = .20;      // how far from its shoulder the neighbour picks

        protected override string Hook => "berries"; public override string Title => "По ягоды";
        public Berrylife(LandShape land, Lands lands, Construction sites, Folk folk) : base(land, lands, sites, folk, 1264)
        {
            berries = NewTinted("own_bp_berry", Berrying.MOST + 4, true); pods = NewTinted("own_bp_pod", 24, true); basket = NewPart("own_bp_basket", 1, true); lady = NewPart("own_bp_lady", 1, false); wing = NewPart("own_bp_wing", 2, false); lamp = NewPart("own_stl_lamp", 1, true); flame = NewPart("rs_wm_core", 1, false, 0xffd27a);
            glow = NewLight(0xffb45a, false); glow.Far = 2.4; glow.Walks = true; halo = NewLight(0xffb45a, false); X = Z = -1e3;
        }
        public bool On => St == "on"; public override bool Takes(int c) => On && c >= 0 && (c == C || c == left || c == Bush);

        // ---- which bush, and from which side: where the neighbour and the basket stand on level ground beside it and nothing stands before it
        static readonly double[][] PLACES = { new[] { STANDU, STANDV }, new[] { BASKETU, BASKETV }, new[] { BASKETU + .30, BASKETV - .18 } }, SIGHTS = { new[] { 0, 1.0 }, new[] { .3, 1.4 }, new[] { -.3, 1.4 }, new[] { 0, 1.9 } };
        bool Level(double x, double z, double y) { TerraMath.Unwarp(x, z, out double a, out double b); int i = (int)Math.Floor(a), j = (int)Math.Floor(b); if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); return c == at1 || Math.Abs(land.StandY(a, b) - y) < .13 && land.Heights[c] >= 2 && folk.Walkable(c) && land.Bld[c] == 0 && land.Obj[c] == 0 && land.Rock[c] == 0 && !sites.WaterAt(c) && !lands.Hidden(c); }
        bool Open(double x, double z, double y) { TerraMath.Unwarp(x, z, out double a, out double b); int i = (int)Math.Floor(a), j = (int)Math.Floor(b); if (!land.Inb(i, j)) return true; int c = land.Idx(i, j); return c == at1 || land.Bld[c] == 0 && land.Rock[c] == 0 && (land.Obj[c] == 0 || land.Obj[c] >= 10) && land.SampleY(a, b) < y + .30; }
        // how far one sees from a point that way (Runtime/LandView.Open); where the camera stands
        public Func<double, double, double, double, double, double, double, double> Sees; const double VIEW = 1.55; static readonly double LOOKC = Math.Cos(.34), LOOKS1 = Math.Sin(.34);
        static readonly double[][] LAMPS = { new[] { -.58, .44 }, new[] { -.30, .62 }, new[] { .98, .34 }, new[] { .14, .74 }, new[] { 1.06, .60 } }; double lampU, lampV; bool lamps;      // where the lantern may stand in the evening
        int at1 = -1; double mir = 1;      // −1: the neighbour and the basket are on the left side
        // how good the bush on c is from that side; −1: not at all
        double Good(int c, in Flora.Inst b, double turn, double m)
        {
            at1 = c; double co = Math.Cos(turn), si = Math.Sin(turn), y = b.Y + .012; foreach (var p in PLACES) if (!Level(b.X + p[0] * m * co + p[1] * si, b.Z - p[0] * m * si + p[1] * co, y)) return -1; double free = 0; foreach (var p in SIGHTS) if (Open(b.X + p[0] * co + p[1] * si, b.Z - p[0] * si + p[1] * co, y)) free++; else if (p[1] < 1.1) return -1;
            if (Sees != null) { double see = Sees(b.X + .15 * m * co + .50 * si, y + .285, b.Z - .15 * m * si + .50 * co, si * LOOKC, LOOKS1, co * LOOKC, VIEW) / VIEW; if (see < .80) return -1; free += see; }
            return free - .5 * Math.Abs(turn) + (m > 0 ? .1 : 0);
        }
        static readonly double[] TURNS = { 0, .35, -.35, .7, -.7, 1.05, -1.05, 1.4, -1.4, 1.75, -1.75, 2.1, -2.1, 2.45, -2.45, 2.8, -2.8, Math.PI };
        // the nearest good one; but: not that one again; kind: of this kind only
        public int Find(double x, double z, out double turn, int but = -1, int kind = -1)
        {
            turn = 0; var near = new List<(double, int)>(); for (int j = Math.Max(0, (int)z - FAR); j < Math.Min(land.H, z + FAR); j++) for (int i = Math.Max(0, (int)x - FAR); i < Math.Min(land.W, x + FAR); i++) { int c = land.Idx(i, j); if (land.Obj[c] != Flora.T_BUSH || c == but || lands.Hidden(c) || folk.Reserved.Contains(c) || folk.Mark[c] != 0) continue; int k = Berrying.At(land, c); if (kind >= 0 && k != kind || k == Berrying.MEADOW && Berrying.Grove == null) continue; near.Add((Hyp(i + .5 - x, j + .5 - z), c)); } near.Sort();
            int best = -1; double most = -1e9; for (int n = 0; n < near.Count && n < LOOKS; n++) { var (d, c) = near[n]; if (best >= 0 && 4 - d * .25 < most) break; var b = Flora.Place(land, c, 1.15); foreach (double t in TURNS) for (int m = 1; m > -2; m -= 2) { double good = Good(c, b, t, m); if (good < 0) continue; good -= d * .25; if (good > most) { most = good; best = c; turn = t; } } } return best;
        }
        // how many bushes of each kind there are that somebody can get at, and how many in all
        public void Count(int[] good, int[] all) { for (int c = 0; c < land.N; c++) { int k = Berrying.At(land, c); if (k < 0 || lands.Hidden(c)) continue; all[k]++; if (!double.IsNaN(Side(c))) good[k]++; } }
        public double Side(int c) => Side(c, out _);
        double Side(int c, out double m1) { var b = Flora.Place(land, c, 1.15); double most = -1, turn = double.NaN; m1 = 1; foreach (double t in TURNS) for (int m = 1; m > -2; m -= 2) { double good = Good(c, b, t, m); if (good > most) { most = good; turn = t; m1 = m; } } return turn; }
        bool any; double asks = -1e9; public bool Calls { get { if (clock - asks > 4 || clock < asks) { asks = clock; any = Find(On ? X : land.W / 2, On ? Z : 20, out _) >= 0; } return any; } }

        // the player comes to the bush on c; the neighbour is there at once
        public bool Start(int c)
        {
            int kind = Berrying.At(land, c); if (kind < 0 || Berrying.On(kind) == null) return false; double turn = Side(c, out double m1); if (double.IsNaN(turn)) return false; Folk.Person who = On && Actors.Count > 0 ? Actors[0].F : null; Leaves(); mir = m1; var b = Flora.Place(land, c, 1.15);
            Bush = c; cx = b.X; cz = b.Z; y0 = b.Y + .012; Gy = y0; dir = turn; Size = b.Scale; X = c % land.W + .5; Z = c / land.W + .5; C = CellOf(STANDU * mir, STANDV); left = CellOf(BASKETU * mir, BASKETV); St = "on"; Play = new Berrying(kind, Berrying.On(kind), b.Rot - dir, () => Rand() * .9999); if (Play.Ripe == 0) { St = "off"; return false; }
            if (who == null) { who = Somebody(null); if (who == null) { St = "off"; Bush = C = left = -1; Play = null; return false; } who.Path = null; who.State = "idle"; who.Next = "idle"; who.Wait = 99; who.Hw = true; Actors.Add(new Actor { F = who }); } var a = Actors[0]; a.St = "here"; a.T = 0; a.U = STANDU * mir; a.V = STANDV; a.Rot = -Math.PI / 2 * mir + dir; Stand(a);
            land.Obj[c] = Flora.T_BUSH_EMPTY; folk.BushT[c] = 1e6f; land.Wilder(); Turn("pick"); hand = -1; at1 = c; lamps = false; double co = Math.Cos(dir), si = Math.Sin(dir); foreach (var p in LAMPS) { lampU = p[0] * mir; lampV = p[1]; Out(lampU, lampV, out double lx, out double lz); TerraMath.Unwarp(lx, lz, out double la, out double lb); if (Level(lx, lz, y0) && Math.Abs(land.StandY(la, lb) + .012 - y0) < .07 && Math.Abs(land.StandY(la + .15 * co, lb - .15 * si) - land.StandY(la - .15 * co, lb + .15 * si)) < .08) { lamps = true; break; } } waits = 1.4; reach = 0; standU = STANDU * mir; standV = STANDV; land.Kept = new[] { X, Z, 4.5 }; Out(.2 * mir, 1.0, out double qx, out double qz); land.Alone = new[] { qx, qz, 2.3 }; lifts = 0; tune = 0; runs = 0; return true;
        }
        int CellOf(double u, double v) { Out(u, v, out double x, out double z); TerraMath.Unwarp(x, z, out double a, out double b); return land.Inb((int)Math.Floor(a), (int)Math.Floor(b)) ? land.Idx((int)Math.Floor(a), (int)Math.Floor(b)) : -1; }
        void Turn(string show) { Show = show; ShowT = 0; }
        // the bush is left: half picked or more it is bare for a while, else it is as it was
        void Leaves() { if (Bush < 0 || Play == null) return; if (land.Obj[Bush] == Flora.T_BUSH_EMPTY) { if (Play.Picked * 2 < Play.Ripe) { land.Obj[Bush] = Flora.T_BUSH; folk.BushT[Bush] = 0; } else folk.BushT[Bush] = (float)(26 + Rand() * 8); land.Wilder(); } Bush = -1; Play = null; }
        public void Stop() { if (!On) return; Leaves(); foreach (var a in Actors) { a.F.RotX = 0; Frees(a, .3, 1.4); } Actors.Clear(); land.Kept = land.Alone = null; St = "off"; Show = "off"; C = left = -1; X = Z = -1e3; Hide(); glow.On = halo.On = false; }

        // ---- what the player does
        public bool Picks => On && Show == "pick" && ShowT > .2;
        // a berry is touched: 1 it comes off, 0 it is not ripe, −1 there is none
        public int Take(int k)
        {
            if (!Picks) return -1; int r = Play.Take(k); if (r < 0) return r; var b = Play.All[k]; if (r == 0) { Beep(190, .09, .016, "triangle", 150); Hiss(900, 500, .05, .008, 1); return 0; }
            if (k == hand) { hand = -1; waits = EACH; } Sounds1(b); Fell?.Invoke(b); return 1;
        }
        static readonly int[] STEPS5 = { 0, 2, 4, 7, 9, 12, 14, 16, 19, 21, 24 };
        // one after another they climb a scale; a pause, and it begins anew
        void Sounds1(Berrying.Berry b)
        {
            if (clock - sings > 1.1) tune = 0; sings = clock; double f = 392 * Math.Pow(2, STEPS5[Math.Min(tune, STEPS5.Length - 1)] / 12.0); tune = tune >= STEPS5.Length - 1 ? 5 : tune + 1; Press(b.Big ? Sound.Feel.Tap : Sound.Feel.Cell); Beep(f, .12, .020, "triangle", f * 1.01); Hiss(2600, 1400, .035, .006, 1); if (b.Big) for (int q = 1; q < 3; q++) Beep(f * (q == 1 ? 1.25 : 1.5), .16, .014, "triangle", 0, .07 * q);
            if (Reduced || Clod == null) return; World(b, out double x, out double y, out double z); for (int q = 0; q < (b.Big ? 4 : 1); q++) { double w = dir + (Rand() - .5) * 2, v = .12 + .2 * Rand(); Clod(x, y, z, Math.Sin(w) * v, .15 + .25 * Rand(), Math.Cos(w) * v, .7 + .4 * Rand(), (.012 + .008 * Rand()) / Clods.SIZE, 0x6fa53c); }
        }
        public bool Shoo() { if (!On || !Play.Shoo()) return false; Hiss(3200, 2400, .25, .006, 2); Beep(1320, .10, .008, "sine", 1760); return true; }
        void World(Berrying.Berry b, out double x, out double y, out double z) => At1(b.X * Size, b.Y * Size, b.Z * Size, out x, out y, out z);
        void At1(double u, double y, double v, out double wx, out double wy, out double wz) { Out(u, v, out wx, out wz); wy = y0 + y; }
        public void Where(int k, out double x, out double y, out double z, out double r) { var b = Play.All[k]; World(b, out x, out y, out z); r = b.R * Size; }
        public bool Sits(out double x, out double y, out double z) { x = y = z = 0; if (!On || Play.Lady == null || Play.Flown) return false; At1(Play.Lady[0] * Size, Play.Lady[1] * Size, Play.Lady[2] * Size, out x, out y, out z); return true; }

        public override void Update(double dt, double t)
        {
            Hide(); clock += dt; step = dt; glow.On = halo.On = false; if (St == "off") return; if (Actors.Count == 0 || !Stays(Actors[0])) { Stop(); return; }
            ShowT += dt; Play.Update(dt); var a = Actors[0]; a.T += dt; if (Show == "pick") { Helps(a, dt); if (Play.Whole && Play.Settled) { hand = -1; Turn("full"); Full?.Invoke(Play); double[] f = { 523, 659, 784, 1047 }; for (int k = 0; k < 4; k++) Beep(f[k], .20, .016, "triangle", 0, k * .10); } } else if (Show == "full") Lifts1(a, dt); Stand(a); a.F.RotX = LEAN * SStep(0, 1, reach); Draws1(t);
        }
        // where somebody stands to take this berry: an arm's length before it; false: it cannot be got at from there
        public bool Beside(Berrying.Berry b, out double u, out double v)
        {
            double x = b.X * Size * mir, y = b.Y * Size - Grips.ARM_Y, z = b.Z * Size, r = Hyp(x, z), best = 1e9; u = STANDU * mir; v = STANDV; if (Math.Abs(y) > .24) return false; double far = Math.Sqrt(ARM * ARM - y * y) + .09;
            for (double w = -.10; w < .72; w += .08) for (double o = Math.Max(.37 * Size, r + .12); o < .80; o += .05) { double pu = o * Math.Cos(w), pv = o * Math.Sin(w), d = Hyp(pu - x, pv - z), cost = Math.Abs(d - .26) + .25 * Hyp(pu - STANDU, pv - STANDV); if (d > far || Hyp(pu - BASKETU, pv - BASKETV) < .24 || cost >= best) continue; best = cost; u = pu * mir; v = pv; }
            return best < 1e8;
        }
        // the neighbour picks on its side of the bush, never the large one, and not more than a berry every other second or so
        void Helps(Actor a, double dt)
        {
            bool there = Go(a, standU, standV, dt, .5); if (there) { double wx = hand >= 0 ? last[0] : 0, wz = hand >= 0 ? last[2] : .10; Turned(a, Math.Atan2(wx - standU, wz - standV) - (hand >= 0 ? .30 * mir : 0), dt, 6); } if (hand >= 0) { var b = Play.All[hand]; if (b.St != 3) { hand = -1; waits = EACH; return; } if (!there) return; reach = Math.Min(1, reach + dt / REACHES); if (reach >= 1) { if (Play.Take(hand) == 1) { Hiss(2200, 1300, .03, .004, 1); Fell?.Invoke(b); } hand = -1; waits = EACH * (.8 + .5 * Rand()); } return; }
            reach = Math.Max(0, reach - dt / .35); if ((waits -= dt) > 0 || Play.Left <= 4 && Watched) return; int best = -1; double least = 1; for (int k = 0; k < Play.All.Count; k++) { var b = Play.All[k]; if (b.St != 0 || !b.Ripe || b.Big || !Beside(b, out double bu, out double bv)) continue; double d = Hyp(bu - a.U, bv - a.V) + .05 * Rand(); if (d < least) { least = d; best = k; } } if (best < 0) { waits = 1; return; } hand = best; Play.All[best].St = 3; reach = 0; Beside(Play.All[best], out standU, out standV); last = new[] { Play.All[best].X * Size, Play.All[best].Y * Size, Play.All[best].Z * Size };
        }
        void Lifts1(Actor a, double dt)
        {
            if (lifts <= 0) { bool there = Go(a, (BASKETU + .30) * mir, BASKETV - .18, dt); if (there) { Turned(a, -Math.PI / 2 * mir, dt); if (ShowT > .9) lifts = .001; } return; } lifts = Math.Min(1, lifts + dt / LIFTS); Turned(a, -.35 * mir, dt, 5); if (runs == 0 && lifts >= 1) runs = 1;
        }

        // ---- what one sees
        void Held(out double x, out double y, out double z, out double yaw)
        {
            x = BASKETU * mir; y = 0; z = BASKETV; yaw = .35 * mir; if (lifts <= 0 || Actors.Count == 0) return; var a = Actors[0]; double k = SStep(0, 1, lifts), w = a.Rot - dir, far = .175; double hx = a.U + Math.Sin(w) * far, hz = a.V + Math.Cos(w) * far, hy = .152 + (Reduced ? 0 : .006 * Math.Sin(clock * 2.2)); x += (hx - x) * k; z += (hz - z) * k; y += (hy - y) * k; yaw += Wrap(w - yaw) * k;
        }
        // the ground there, over the ground at the bush
        double Ground(double u, double v) { Out(u, v, out double x, out double z); TerraMath.Unwarp(x, z, out double a, out double b); return Math.Max(-.03, land.StandY(a, b) + .012 - y0); }
        void Draws1(double t)
        {
            Out(1, 1, out double rx, out double rz); Out(0, 1, out double ox, out double oz); Out(.18, .50, out double fx, out double fz); Flat?.Invoke(fx, fz, rx - ox, rz - oz, .84, .36, false); Out(0, 0, out double hx, out double hz); M4.Into(home, M4.T(hx, y0, hz), M4.RY(dir)); Held(out double bx, out double by, out double bz, out double byaw); by += Ground(BASKETU * mir, BASKETV) * (1 - SStep(0, .5, lifts)); basket.Put(home, M4.T(bx, by, bz), M4.RY(byaw)); bool wild = Play.Kind == Berrying.WILD; var fruit = wild ? pods : berries;
            foreach (var b in Play.All)
            {
                double x = b.X * Size, y = b.Y * Size, z = b.Z * Size, r = b.R * Size, lies = Math.Min(wild ? .036 : .0215, r * (wild ? .80 : .74)); if (b.St == 0 || b.St == 3) { double s = b.Shake > 0 && !Reduced ? .012 * b.Shake * Math.Sin(clock * 46) : 0; fruit.In(b.Colour).Put(home, M4.T(x + s, y, z), M4.RZ(s * 8), M4.S(r, r * b.Tall, r)); continue; }
                Berrying.Lies(b.Nth, Herds.PICKRIM * .93, lies, out double lx, out double ly, out double lz); double c = Math.Cos(byaw), q = Math.Sin(byaw), ex = bx + lx * c + lz * q, ez = bz - lx * q + lz * c, ey = by + .010 + ly; if (b.St == 1) { double k = Math.Min(1, b.T / Berrying.FLIGHT), up = .20 * Math.Sin(Math.PI * k), g = k * k * (3 - 2 * k); ex = x + (ex - x) * g; ey = y + (ey - y) * g + up; ez = z + (ez - z) * g + .06 * Math.Sin(Math.PI * k); lies = r + (lies - r) * g; }
                fruit.In(b.Colour).Put(home, M4.T(ex, ey, ez), M4.RY(b.Nth * 1.7), M4.RX(b.St == 1 ? b.T * 9 : wild ? 1.45 : .5 * Math.Sin(b.Nth * 2.1)), M4.S(lies, lies * b.Tall, lies));
            }
            if (Play.Lady != null && Play.LadyT < 2.6)
            {
                double x = Play.Lady[0] * Size, y = Play.Lady[1] * Size, z = Play.Lady[2] * Size, f = Play.LadyT, yaw = .8 + .5 * Math.Sin(clock * .5), s = 1.15; if (Play.Flown) { x += .22 * f + .05 * Math.Sin(f * 7); y += .05 * f + .16 * f * f; z += .16 * f; yaw = 1.2; s *= 1 - SStep(2, 2.6, f); } if (s > .01) { M4.Into(one, home, M4.T(x, y, z), M4.RY(yaw), M4.S(s, s, s)); lady.Put(one, M4.T(0, 0, 0)); if (Play.Flown) for (int k = 0; k < 2; k++) wing.Put(one, M4.T(0, .012, 0), M4.RY(k * Math.PI), M4.RZ(.5 + .6 * Math.Sin(clock * 70))); }
            }
            double eve = EveNow; if (eve <= .25) return; double e1 = SStep(.25, .6, eve); double lu = lampU, lv = lampV, gy1 = Ground(lu, lv); if (lamps) lamp.Put(home, M4.T(lu, gy1 + .17 * 1.15, lv), M4.S(1.15, 1.15, 1.15)); if (lamps) flame.Put(home, M4.T(lu, gy1 + .17 * 1.15, lv), M4.S(1.15, 1.15, 1.15)); At1(-.10 * mir, .46, .84, out double gx, out double gy, out double gz); glow.On = true; glow.Meant = Watched; glow.X = gx; glow.Y = gy; glow.Z = gz; glow.Alpha = 0; glow.Power = 1.9 * e1;
            At1(lu, .12 + gy1, lv, out double ax, out double ay, out double az); halo.On = lamps; halo.X = ax; halo.Y = ay; halo.Z = az; halo.Size = .55; halo.Alpha = .46 * e1; halo.Power = .9 * e1; halo.Far = 1.5;
        }

        // ---- hands
        Grips.At Own(Actor a, double x, double y, double z) { At1(x, y, z, out double wx, out double wy, out double wz); Folk.Drawn(a.F, out double px, out double py, out double pz); double s = Math.Sin(a.Rot), c = Math.Cos(a.Rot), dx = wx - px, dz = wz - pz, up = wy - py, on = dx * s + dz * c, cl = Math.Cos(a.F.RotX), sl = Math.Sin(a.F.RotX); return new Grips.At(dx * c - dz * s, up * cl + on * sl, on * cl - up * sl); }
        public void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left1)
        {
            right = left1 = null; var a = Of(f); if (a == null) return; if (lifts > 0) { Held(out double x, out double y, out double z, out _); double w = a.Rot - dir, c = Math.Cos(w) * .100, s = Math.Sin(w) * .100, k = y + .060; left1 = Own(a, x + c, k, z - s); right = Own(a, x - c, k, z + s); return; }
            if (hand < 0 && reach <= 0) return; double ahead = a.Rot - dir, rs = Math.Sin(ahead), rc = Math.Cos(ahead); var rest = new[] { a.U + .10 * rs + .11 * rc * mir, .17, a.V + .10 * rc - .11 * rs * mir }; var b = hand >= 0 ? Play.All[hand] : null; double[] to = b == null ? last : new[] { b.X * Size + .02, b.Y * Size, b.Z * Size + .01 }; if (b != null) last = to; double g = SStep(0, 1, reach); var held = Own(a, rest[0] + (to[0] - rest[0]) * g, rest[1] + (to[1] - rest[1]) * g, rest[2] + (to[2] - rest[2]) * g); if (mir > 0) left1 = held; else right = held;
        }
        double[] last = { .5, .25, .3 };
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) { if (Of(f) == null) return; stance = Figure.Stance.Stand; hands = Figure.Hands.Down; }

        // ---- what is said
        public string Tells() => Show == "full" ? "Корзина полна: " + Berrying.Count(Play.Kind, Play.Ripe) : Play.Picked == 0 ? "Ведите пальцем по спелым ягодам, зелёные оставьте" : Play.Left <= 0 ? "Последняя!" : "Осталось собрать: " + Play.Left;
        public string Says(Folk.Person f) => Of(f) == null ? null : "собирает ягоды вместе с вами";
        public void Look(out double x, out double y, out double z, out double turn) { At1(.15 * mir, .235, .50, out x, out y, out z); turn = dir; }
    }
}
