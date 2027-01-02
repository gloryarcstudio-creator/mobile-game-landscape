// Step U1268: the player mows a small meadow with a neighbour (rules: Core/Mowing, models: Core/Mowware, Runtime/MowPanel): the finger leads the scythe, then the rake, and in the end a stack stands there. A lawn of two free level cells is
// enough, of four it is taken first, so there is something to mow from the first minute of a game on. The frame is the yard's (Core/Gathering): u to the right, v to the front.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Mowlife : Gathering
    {
        public const int FAR = 22, THINGS = Mowing.MOST; const double WIDER = 5, LEAN = .16;      // so far off a lawn at most; so much further one goes for a large one; how whoever mows leans forward
        public Mowing Play { get; private set; } public int CellI { get; private set; } public int CellJ { get; private set; } public double Deep { get; private set; } = 1; public bool Watched; public Action<Mowing> Finished; public Action<int> Met; public Action<double, double, double, double, double, double, bool> Flat;
        readonly Part grass0, grass1, hay0, hay1, stub, scythe, rake, stack, pole, lark, hedgehog, hare, frog, mouse, lamp, flame; readonly Part[] blooms = new Part[Mowing.BLOOMS]; readonly Light glow, halo; readonly double[] home = new double[16]; double step, swish, rustle, glad, grown, hops, asked, sits; int last = -1;

        protected override string Hook => "mowing"; public override string Title => "На сенокос"; protected override bool Grassy => true;
        public Mowlife(LandShape land, Lands lands, Construction sites, Folk folk) : base(land, lands, sites, folk, 1268)
        {
            grass0 = NewTinted("own_mw_grass0", THINGS, true); grass1 = NewTinted("own_mw_grass1", THINGS, true); hay0 = NewTinted("own_mw_hay0", THINGS, true); hay1 = NewTinted("own_mw_hay1", THINGS, true); stub = NewTinted("own_mw_stub", THINGS, false); for (int k = 0; k < blooms.Length; k++) blooms[k] = NewTinted("own_mw_bloom" + k, 260, false); scythe = NewPart("own_mw_scythe", 1, true); rake = NewPart("own_mw_rake", 1, true); stack = NewPart("own_mw_stack", 1 + RICKS, true); pole = NewPart("own_mw_pole", 1 + RICKS, true);
            lark = NewPart("own_mw_lark", 1, true); hedgehog = NewPart("own_mw_hog", 1, true); hare = NewPart("own_mw_hare", 1, true); frog = NewPart("own_mw_frog", 1, true); mouse = NewPart("own_mw_mouse", 1, true); lamp = NewPart("own_stl_lamp", 1, true); flame = NewPart("rs_wm_core", 1, false, 0xffd27a); glow = NewLight(0xffb45a, false); glow.Far = 2.8; glow.Walks = true; halo = NewLight(0xffb45a, false); X = Z = -1e3;
        }
        public bool On => St == "on"; public override bool Takes(int c) { if (c < 0) return false; if (Ricked1(c)) return true; if (!On) return false; int i = c % land.W, j = c / land.W; return i >= CellI && i < CellI + 2 && j >= CellJ && j < CellJ + (int)Deep; }

        // ---- the stacks stay where they are until somebody builds there or the ground is changed, the last three of them; residents go round them
        public const int RICKS = 3; public sealed class Rick { public double X, Y, Z, Yaw; public int High; public readonly List<int> Cells = new List<int>(); } public readonly List<Rick> Ricks = new List<Rick>(); public Action Ricked; public string Old; double looks;
        bool Ricked1(int c) { for (int k = 0; k < Ricks.Count; k++) if (Ricks[k].Cells.Contains(c)) return true; return false; }
        bool Free1(Rick r) { foreach (int c in r.Cells) if (land.Heights[c] != r.High || land.Bld[c] != 0 || land.Obj[c] != 0 || land.Rock[c] != 0 || land.Path[c] != 0 || land.StairCell[c] != 0 || land.BridgeAt[c] != 0 || sites.WaterAt(c) || lands.Hidden(c)) return false; return r.Cells.Count > 0; }
        bool Ricks1(double x, double z, double yaw)
        {
            var r = new Rick { X = x, Z = z, Yaw = yaw }; foreach (double a in new[] { -.20, .20 }) foreach (double b in new[] { -.20, .20 }) { TerraMath.Unwarp(x + a, z + b, out double i, out double j); if (!land.Inb((int)Math.Floor(i), (int)Math.Floor(j))) return false; int c = land.Idx((int)Math.Floor(i), (int)Math.Floor(j)); if (!r.Cells.Contains(c)) r.Cells.Add(c); } r.High = land.Heights[r.Cells[0]]; if (!Free1(r)) return false;
            TerraMath.Unwarp(x, z, out double p, out double q); r.Y = land.StandY(p, q) - .006; Ricks.Add(r); if (Ricks.Count > RICKS) Ricks.RemoveAt(0); return true;
        }
        bool Leaves1() { if (!On || Play == null || Play.St != "done") return false; Out(Play.StackU, Play.StackV, out double x, out double z); return Ricks1(x, z, dir); }
        public string Kept { get { var all = new List<string>(); foreach (var r in Ricks) all.Add(FormattableString.Invariant($"{r.X:F3},{r.Z:F3},{r.Yaw:F3}")); return string.Join("|", all); } }
        void Read(string s) { foreach (string one in (s ?? "").Split('|')) { var q = one.Split(','); var n = new double[3]; bool well = q.Length == 3; for (int k = 0; k < 3 && well; k++) well = double.TryParse(q[k], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out n[k]) && !double.IsNaN(n[k]) && Math.Abs(n[k]) < 1e4; if (well) Ricks1(n[0], n[1], n[2]); } }
        void Stands(double dt)
        {
            if (Old != null) { string was = Old; Old = null; Read(was); } if (Ricks.Count == 0) return; if ((looks += dt) > 1) { looks = 0; if (Ricks.RemoveAll(r => !Free1(r)) > 0) Ricked?.Invoke(); } Mowing.Size(1, out double wide, out double high);
            for (int k = 0; k < Ricks.Count; k++) { var r = Ricks[k]; pole.Put(M4.T(r.X, r.Y + .006, r.Z), M4.RY(r.Yaw)); stack.Put(M4.T(r.X, r.Y, r.Z), M4.RY(r.Yaw), M4.S(wide, high, wide)); land.Around.Tell(null, r.X, r.Y, r.Z, 0, 1, 0, wide * 2, thing: true); Flat?.Invoke(r.X, r.Z, 1, 0, .24, .24, true); }
        }

        // ---- where: two cells side by side, before them two more if they are free; level grass, nothing behind which one would not see it, rather a large lawn than a small one that is a little nearer
        bool Grass(int i, int j, int high) { if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); return land.Heights[c] == high && folk.Walkable(c) && land.Green(c) && land.Bld[c] == 0 && land.Obj[c] == 0 && land.Rock[c] == 0 && land.Path[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !sites.WaterAt(c) && !lands.Hidden(c) && !Ricked1(c) && !Held(c) && !land.Drowned(c) && (Crowd == null || !Crowd(i + .5, j + .5)); }
        static readonly double[][] RIMS = { new[] { .06, .06 }, new[] { 1.0, .05 }, new[] { 1.94, .06 }, new[] { .05, .5 }, new[] { 1.95, .5 }, new[] { .06, .94 }, new[] { 1.0, .95 }, new[] { 1.94, .94 }, new[] { 1.0, .5 } };
        bool Fair(int i, int j, int high) { double y = high * LandShape.STEP; foreach (var q in RIMS) { if (Math.Abs(land.StandY(i + q[0], j + q[1]) - y) > .10 || land.Scree != null && land.Scree.Up(i + q[0], j + q[1]) > .04) return false; } return true; }
        // how far one sees from a point, that way (Runtime/LandView.Open)
        public Func<double, double, double, double, double, double, double, double> Sees; bool quick; public const double UP = .66;
        bool Place(double x, double z, int but, out int i, out int j, out int deep)
        {
            i = j = -1; deep = 1; double best = 1e9; var near = new List<(double, int, int, int)>(); int ci = (int)Math.Floor(x), cj = (int)Math.Floor(z); for (int b = Math.Max(0, cj - FAR); b <= Math.Min(land.H - 1, cj + FAR); b++) for (int a = Math.Max(0, ci - FAR); a <= Math.Min(land.W - 2, ci + FAR); a++)
            {
                int c = land.Idx(a, b), high = land.Heights[c]; if (high < 2 || c == but || !Grass(a, b, high) || !Grass(a + 1, b, high) || !Fair(a, b, high)) continue; bool large = Grass(a, b + 1, high) && Grass(a + 1, b + 1, high) && Fair(a, b + 1, high); double d = Hyp(a + 1 - x, b + .5 - z) + (large ? 0 : WIDER); near.Add((d, a, b, large ? 2 : 1)); if (quick) { i = a; j = b; return true; }
            }
            near.Sort(); for (int n = 0; n < near.Count && n < 70; n++)
            {
                var (d, a, b, e) = near[n]; if (d >= best) break; int high = land.Heights[land.Idx(a, b)]; for (int k = 0; k < 2; k++) { int q = b + e; if (!land.Inb(a + k, q)) continue; int c = land.Idx(a + k, q); if (land.Bld[c] != 0 || land.Heights[c] > high || land.Obj[c] == Flora.T_BUSH) d += 4; else if (land.Obj[c] != 0 || land.Rock[c] != 0) d += 1.5; } if (d >= best) continue;
                if (Sees != null) { double wx = a + 1 + TerraMath.Wdx(a + 1, b + e * .5), wz = b + e * .5 + TerraMath.Wdz(a + 1, b + e * .5), far = e == 2 ? 2.3 : 1.7, open = 1; foreach (double s in new[] { -.55, 0, .55 }) open = Math.Min(open, Sees(wx + s, high * LandShape.STEP + .12, wz, 0, Math.Sin(UP), Math.Cos(UP), far) / far); if (open < .97) d += 6 + 20 * (1 - open); }
                if (d < best) { best = d; i = a; j = b; deep = e; }
            }
            return i >= 0;
        }
        bool any; double asks2 = -1e9; public bool Calls { get { if (clock - asks2 > 4 || clock < asks2) { asks2 = clock; quick = true; any = On || Place(land.W / 2, 20, -1, out _, out _, out _); quick = false; } return any; } }

        // the player comes, the neighbour is there at once; beast: who lives there
        public bool Start(double x, double z, int beast)
        {
            Folk.Person who = On && Actors.Count > 0 ? Actors[0].F : null; int but = On ? land.Idx(CellI, CellJ) : -1; bool stays = Leaves1(); if (!Place(x, z, but, out int i, out int j, out int deep)) { if (stays) Ricks.RemoveAt(Ricks.Count - 1); return false; } if (stays) Ricked?.Invoke(); CellI = i; CellJ = j; Deep = deep; int high = land.Heights[land.Idx(i, j)]; Settle(i, j - 2, 0, high, false, 0); C = land.Idx(i + 1, j); left = land.Idx(i, j); Z = j + deep / 2.0; St = "on";
            if (who == null) { who = Somebody(null); if (who == null) { St = "off"; C = left = -1; X = Z = -1e3; return false; } who.Path = null; who.State = "idle"; who.Next = "idle"; who.Wait = 99; who.Hw = true; Actors.Add(new Actor { F = who }); }
            Play = new Mowing(deep, beast, () => Rand() * .9999) { Swept = Swish, Landed = n => { if (n % 7 == 0) Hiss(2600, 1500, .10, .008, 1); }, Met = k => { Chirps(k); hops = 0; Met?.Invoke(k); }, Dried = () => { Beep(523, .22, .016, "triangle"); Beep(784, .30, .016, "triangle", 0, .12); }, Ready = Done1 };
            foreach (var t in Play.All) t.Ground = Ground(t.U, t.V); var a = Actors[0]; a.St = "here"; a.T = 0; a.F.SitY = 0; Puts(a); land.Kept = new[] { X, Z, 3.4 + deep }; Aside(0, 1 + deep * .5, 1.2 + deep * .5); land.Alone = new[] { X, Z, 2.2 + deep }; swish = rustle = glad = grown = hops = sits = 0; last = -1; return true;
        }
        void Puts(Actor a) { a.U = Play.MU; a.V = Play.MV; a.Rot = Play.Yaw + dir; Stand(a); }
        public void Stop() { if (!On) return; if (Leaves1()) Ricked?.Invoke(); land.Kept = land.Alone = null; foreach (var a in Actors) { a.F.RotX = 0; a.F.SitY = 0; Frees(a, .3, 1.4); } Actors.Clear(); St = "off"; C = left = -1; X = Z = -1e3; Play = null; Hide(); glow.On = halo.On = false; }

        // ---- what one hears
        void Swish(int n)
        {
            if (clock - swish < .20) return; swish = clock; Press(Sound.Feel.Cell); double k = Math.Min(1, n / 14.0); Hiss(4200 + 900 * Rand(), 1500, .20, .010 + .014 * k, .9); if (Reduced || Clod == null) return; Out(Play.HeadU, Play.HeadV, out double x, out double z); for (int q = 0; q < 3 + 5 * k; q++) { double w = 6.28 * Rand(), v = .15 + .35 * Rand(); Clod(x + .14 * (Rand() - .5), y0 + .10, z + .14 * (Rand() - .5), Math.Sin(w) * v, .35 + .45 * Rand(), Math.Cos(w) * v, .5 + .4 * Rand(), (.009 + .008 * Rand()) / Clods.SIZE, Rand() < .2 ? 0xe8d874 : 0x86b548); }
        }
        void Chirps(int k) { if (k == 0) for (int q = 0; q < 7; q++) Beep(2300 + 500 * Math.Sin(q * 2.1), .07, .012, "sine", 2900 - 120 * q, q * .075); else if (k == 3) { Beep(190, .12, .022, "square", 240); Beep(190, .12, .022, "square", 240, .22); } else if (k == 1) { Hiss(1500, 900, .10, .012, 2); Hiss(1700, 1000, .10, .012, 2); } else Beep(k == 4 ? 2600 : 900, .08, .010, "sine", k == 4 ? 3100 : 1200); }
        void Done1() { double[] f = { 523, 659, 784, 1047 }; for (int k = 0; k < 4; k++) Beep(f[k], .22, .018, "triangle", 0, k * .11); glad = 1.8; Finished?.Invoke(Play); }

        public override void Update(double dt, double t)
        {
            Hide(); clock += dt; step = dt; glow.On = halo.On = false; Stands(dt); if (St == "off") return; if (Actors.Count == 0 || !Stays(Actors[0])) { Stop(); return; }
            string was = Play.St; Play.Update(dt); if (!On) return; var a = Actors[0]; a.T += dt; if (glad > 0) glad -= dt; double lean = LEAN; if (Play.St == "done") lean = Rests1(a, dt); else Puts(a); a.F.RotX += (lean * (Reduced ? .5 : 1) - a.F.RotX) * Math.Min(1, dt * 6);
            Mowing.Size(Play.Heaped, out _, out double high); grown += (high - grown) * Math.Min(1, dt * 6); hops += dt; Draws1(t);
        }
        // the work is done: to the foot of the stack, and down into the hay
        double Rests1(Actor a, double dt)
        {
            double u = Play.StackU + .12, v = Play.StackV + Mowing.HEAP + .085; if (!Go(a, u, v, dt, .8)) { Stand(a); return 0; } sits = Math.Min(1, sits + dt / .5); Turned(a, .25, dt, 6); Stand(a); Play.MU = a.U; Play.MV = a.V; Play.Yaw = a.Rot - dir; return 0;
        }

        // ---- what one sees
        double Ground(double u, double v) { Out(u, v, out double x, out double z); TerraMath.Unwarp(x, z, out double a, out double b); return Math.Max(-.05, Math.Min(.06, land.StandY(a, b) - y0)); }
        static readonly double[] DEEP = Evening.Lin(0x5f9a34), LIGHT = Evening.Lin(0x9ecb56), HAY = Evening.Lin(0xd9c274), DRY = Evening.Lin(0xb9a052), WHITE = { 1, 1, 1 }, FADED = { .95, .80, .52 };
        readonly double[][] dyes = new double[THINGS][], pale = new double[THINGS][]; double[] Dye(double[][] of, int k, double r, double g, double b) { var c = of[k] ??= new double[3]; c[0] = r; c[1] = g; c[2] = b; return c; }
        // a tuft in the world: turned by yaw, standing it leans by so much that way, fallen it lies that way; so high
        void Set(double[] m, double u, double y, double v, double yaw, double fall, double way, double leanU, double leanV, double wide, double high)
        {
            Out(u, v, out double x, out double z); m[12] = x; m[13] = y0 + y; m[14] = z; m[3] = m[7] = m[11] = 0; m[15] = 1; double co = Math.Cos(dir), si = Math.Sin(dir); if (fall <= 0) { double c = Math.Cos(yaw) * wide, s = Math.Sin(yaw) * wide; m[0] = c; m[1] = 0; m[2] = -s; m[8] = s; m[9] = 0; m[10] = c; m[4] = (leanU * co + leanV * si) * high; m[5] = high; m[6] = (leanV * co - leanU * si) * high; return; }
            double w = way + dir, sw = Math.Sin(w), cw = Math.Cos(w), sf = Math.Sin(fall), cf = Math.Cos(fall); m[0] = cw * wide; m[1] = 0; m[2] = -sw * wide; m[4] = sf * sw * high; m[5] = cf * high; m[6] = sf * cw * high; m[8] = cf * sw * wide; m[9] = -sf * wide; m[10] = cf * cw * wide;
        }
        void Draws1(double t)
        {
            var p = Play; Out(1, 1, out double rx, out double rz); Out(0, 1, out double ox, out double oz); Out(0, 1 + Deep / 2, out double fx, out double fz); Flat?.Invoke(fx, fz, rx - ox, rz - oz, 1.12, Deep / 2 + .12, false); Out(0, 0, out double hx, out double hz); M4.Into(home, M4.T(hx, y0, hz), M4.RY(dir)); double calm = Reduced ? .3 : 1, peep = p.Found ? SStep(0, .5, p.FoundT) : 0; rustle = Math.Max(0, rustle - step); if (!p.Found && p.St == "mow" && rustle <= 0 && Math.Sin(clock * 1.1) > .93) rustle = .7;
            for (int k = 0; k < p.All.Count; k++)
            {
                var g = p.All[k]; if (g.St == Mowing.Is.Stacked) continue; double w = SStep(0, 1, p.Dry), q = g.Tone, u = g.U, v = g.V, y = g.Ground - .004, dry = g.St is Mowing.Is.Up or Mowing.Is.Kept ? 0 : w; var c = Dye(dyes, k, DEEP[0] + (LIGHT[0] - DEEP[0]) * q, DEEP[1] + (LIGHT[1] - DEEP[1]) * q, DEEP[2] + (LIGHT[2] - DEEP[2]) * q); if (dry > 0) for (int i = 0; i < 3; i++) c[i] += (DRY[i] + (HAY[i] - DRY[i]) * q - c[i]) * dry; var part = g.Form == 0 ? grass0 : grass1;
                if (g.St is Mowing.Is.Up or Mowing.Is.Kept)
                {
                    double sway = (.060 * Math.Sin(clock * 1.5 + u * 2.3 + v * 1.7) + .030 * Math.Sin(clock * 3.1 + u * 5 - v * 3)) * calm, lu = sway, lv = sway * .4; if (g.Bow > 0) { double x = u - p.MU, z = v - p.MV, d = Hyp(x, z) + 1e-6; lu += x / d * .55 * g.Bow; lv += z / d * .55 * g.Bow; } if (g.St == Mowing.Is.Kept) { double x = u - p.BeastU, z = v - p.BeastV, d = Hyp(x, z) + .02; lu += x / d * .62 * peep; lv += z / d * .50 * peep + (z > 0 ? .25 * peep : 0); if (rustle > 0) { lu += .16 * Math.Sin(clock * 31 + k) * rustle * calm; } }
                    Set(part.Next2(c), u, y, v, g.Yaw, 0, 0, lu, lv, 1, g.High * (1 - (g.St == Mowing.Is.Kept ? .25 * peep : 0))); if (g.Bloom >= 0) Set(blooms[g.Bloom].Next2(WHITE), u, y, v, g.Yaw, 0, 0, lu, lv, 1, g.High * 1.03); continue;
                }
                if (g.St != Mowing.Is.Flies || g.T < g.Wait + Mowing.FLIES) { var s = Dye(pale, k, DEEP[0] + (LIGHT[0] - DEEP[0]) * (.2 + .5 * q), DEEP[1] + (LIGHT[1] - DEEP[1]) * (.2 + .5 * q), DEEP[2] + (LIGHT[2] - DEEP[2]) * (.2 + .5 * q)); double su = g.Form == 0 ? g.Yaw : -g.Yaw; if (p.St != "done") Set(stub.Next2(s), g.Su(u), y, g.Sv(v), su, 0, 0, 0, 0, 1, 1); }
                double fall = 1.50, lift = .006 + .012 * q; if (g.St == Mowing.Is.Falls) { double f = g.T * g.T * (3 - 2 * g.T); fall = Math.Max(.001, 1.50 * f); u += Mowing.SLIDES * f * Math.Sin(g.Dir); v += Mowing.SLIDES * f * Math.Cos(g.Dir); lift *= f; } else if (g.St == Mowing.Is.Flies) { lift += Mowing.Arc(g); fall = 1.50 - .5 * Math.Sin(Math.PI * Math.Max(0, Math.Min(1, (g.T - g.Wait) / Mowing.FLIES))); } else if (g.St == Mowing.Is.Held) lift += .012 + .05 * g.Wait;
                if (fall > .8) part = g.Form == 0 ? hay0 : hay1; Set(part.Next2(c), u, y + lift, v, g.Yaw, fall, g.Dir, 0, 0, 1 - .12 * dry, g.High * (1 - .10 * dry)); if (g.Bloom >= 0) { var b = dry <= 0 ? WHITE : dry >= 1 ? FADED : Dye(tints, k, 1 - .05 * dry, 1 - .20 * dry, 1 - .48 * dry); Set(blooms[g.Bloom].Next2(b), u, y + lift + .004, v, g.Yaw, fall, g.Dir, 0, 0, 1 - .3 * dry, g.High * (1 - .12 * dry)); }
            }
            Tools(); if (p.St is "rake" or "done" || p.St == "dry") { double up = p.St == "dry" ? SStep(.35, .8, p.Dry) : 1; if (up > 0) pole.Put(home, M4.T(p.StackU, Ground(p.StackU, p.StackV) - .66 * (1 - up), p.StackV)); } if (grown > .02) { Mowing.Size(p.Heaped, out double wide, out _); double beat = glad > 0 && !Reduced ? 1 + .035 * Math.Sin(clock * 14) * glad : 1; stack.Put(home, M4.T(p.StackU, Ground(p.StackU, p.StackV) - .006, p.StackV), M4.S(wide, grown * beat, wide)); } Creature(peep);
            double eve = EveNow; if (eve <= .25) return; double e1 = SStep(.25, .6, eve), lu1 = -1.10, lv1 = .98, gy1 = Ground(lu1, lv1); bool lamps = Math.Abs(gy1) < .049; if (lamps) { lamp.Put(home, M4.T(lu1, gy1 + .17 * 1.25, lv1), M4.S(1.25, 1.25, 1.25)); flame.Put(home, M4.T(lu1, gy1 + .17 * 1.25, lv1), M4.S(1.25, 1.25, 1.25)); } Out(0, 1 + Deep * .62, out double gx, out double gz); glow.On = true; glow.Meant = Watched; glow.X = gx; glow.Y = y0 + .62; glow.Z = gz; glow.Alpha = 0; glow.Power = (1.8 + .5 * (Deep - 1)) * e1; Out(lu1, lv1, out double ax, out double az); halo.On = lamps; halo.X = ax; halo.Y = y0 + gy1 + .14; halo.Z = az; halo.Size = .6; halo.Alpha = .46 * e1; halo.Power = .9 * e1; halo.Far = 1.7;
        }
        readonly double[][] tints = new double[THINGS][];
        // the scythe as it is held; while the hay dries the one is laid down and the other taken up; when all is done the rake leans on the stack
        double Draft => Play.St == "dry" ? SStep(.05, .35, Play.Dry) * (1 - SStep(.65, .95, Play.Dry)) : 0;
        // the rake: its head, the way from there to the hip of whoever rakes, and how far that is
        void Rakes(out double u, out double y, out double v, out double[] back, out double far)
        {
            var p = Play; double s = Math.Sin(p.Yaw), c = Math.Cos(p.Yaw); u = p.HeadU; v = p.HeadV; if (p.St == "dry") { u = p.MU + .48 * s; v = p.MV + .48 * c; } y = Ground(u, v) + .030; double eu = p.MU - Herds.MOWHIP * c - .02 * s, ev = p.MV + Herds.MOWHIP * s - .02 * c, ey = Ground(p.MU, p.MV) + .335; double du = eu - u, dy = ey - y, dv = ev - v; far = Math.Sqrt(du * du + dy * dy + dv * dv); back = new[] { du / far, dy / far, dv / far };
        }
        void Tools()
        {
            var p = Play; double g = Ground(p.MU, p.MV); if (p.St == "mow" || p.St == "dry" && p.Dry < .5) { scythe.Put(home, M4.T(p.MU, g, p.MV), M4.RY(p.Yaw), M4.S(1 - .999 * Draft, 1 - .999 * Draft, 1 - .999 * Draft)); return; }
            if (p.St == "done") { rake.Put(home, M4.T(p.StackU - .33, .020, p.StackV + .09), M4.RY(-1.25), M4.RX(1.12)); return; } Rakes(out double hu, out double hy, out double hv, out var back, out _); double s = 1 - .999 * Draft; rake.Put(home, M4.T(hu, hy, hv), M4.RY(Math.Atan2(-back[0], -back[2])), M4.RX(Math.Asin(back[1])), M4.S(s, s, s));
        }
        static readonly double[] GROWN = { 1.25, 1.0, .58, 1.35, 1.75 };
        void Creature(double peep)
        {
            var p = Play; var part = p.Beast == 0 ? lark : p.Beast == 1 ? hedgehog : p.Beast == 2 ? hare : p.Beast == 3 ? frog : mouse; double s = GROWN[p.Beast], y = p.Beast == 0 ? .031 * s : p.Beast == 4 ? .019 * s : 0, yaw = .35 * Math.Sin(clock * .7) + .15, hop = 0, nod = 0; if (p.Found && !Reduced) { if (p.Beast is 0 or 2 or 3) { double w = hops % 2.4; hop = w < .34 ? .055 * Math.Sin(Math.PI * w / .34) : w < .62 && hops < 4 ? .035 * Math.Sin(Math.PI * (w - .34) / .28) : 0; } nod = .12 * Math.Sin(clock * (p.Beast == 1 ? 5 : 3)) * (p.Beast is 1 or 4 ? 1 : .4); }
            double low = .05 * (1 - peep) * (p.Beast == 2 ? 1 : .3); part.Put(home, M4.T(p.BeastU, Ground(p.BeastU, p.BeastV) + y + hop - low, p.BeastV), M4.RY(yaw), M4.RX(nod), M4.S(s, s, s));
        }

        // ---- hands
        Grips.At Own(Actor a, double x, double y, double z) { Out(x, z, out double wx, out double wz); double wy = y0 + y; Folk.Drawn(a.F, out double px, out double py, out double pz); double s = Math.Sin(a.Rot), c = Math.Cos(a.Rot), dx = wx - px, dz = wz - pz, up = wy - py, on = dx * s + dz * c, cl = Math.Cos(a.F.RotX), sl = Math.Sin(a.F.RotX); return new Grips.At(dx * c - dz * s, up * cl + on * sl, on * cl - up * sl); }
        public void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left1)
        {
            right = left1 = null; var a = Of(f); if (a == null || Play == null || Play.St == "done" || Play.St == "dry" && Draft > .3) return; var p = Play; double s = Math.Sin(p.Yaw), c = Math.Cos(p.Yaw), g = Ground(p.MU, p.MV); if (p.St == "mow" || p.St == "dry" && p.Dry < .5) { var r = Herds.Mowright(); var l = Herds.Mowleft(); right = Own(a, p.MU + r[0] * c + r[2] * s, g + r[1], p.MV - r[0] * s + r[2] * c); left1 = Own(a, p.MU + l[0] * c + l[2] * s, g + l[1], p.MV - l[0] * s + l[2] * c); return; }
            Rakes(out double hu, out double hy, out double hv, out var back, out double all); Grips.At On1(double k) => Own(a, hu + back[0] * k, hy + back[1] * k, hv + back[2] * k); right = On1(Math.Min(Herds.MOWRAKE - .02, all - .12)); left1 = On1(Math.Max(.16, all - .27));
        }
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) { if (Of(f) == null || Play == null) return; stance = sits > .05 ? Figure.Stance.Ground : Figure.Stance.Stand; hands = sits > .05 ? glad > 0 ? Figure.Hands.Up : Figure.Hands.Knees : Play.St == "dry" ? Figure.Hands.Hold : Figure.Hands.Down; }

        // ---- what is said, where one looks; where the ray of a finger meets the meadow
        public string Says(Folk.Person f) => Of(f) == null ? null : "косит сено вместе с вами"; public void Look(out double x, out double y, out double z, out double turn) { Out(0, 1 + Deep * .62, out x, out z); y = y0 + .06; turn = dir; }
        public bool Onground(double ox, double oy, double oz, double dx, double dy, double dz, out double u, out double v) { u = v = 0; if (dy > -1e-4) return false; double k = (y0 + .03 - oy) / dy, x = ox + dx * k - cx, z = oz + dz * k - cz, co = Math.Cos(dir), si = Math.Sin(dir); u = x * co - z * si; v = x * si + z * co; return true; }
        public void Spot(double u, double v, out double x, out double y, out double z) { Out(u, v, out x, out z); y = y0 + .03; }
    }
}
