// Step U1269: opening stones at the quarry with a neighbour (rules: Core/Geode, models: Core/Geodeware, Runtime/GeodePanel). The stone lies on a round of oak; the neighbour stands on its right with chisel and mallet and strikes where the player
// has touched. The opened halves lean back and show what was inside; then the next stone is fetched from the heap, and the best half goes to the others on the left.
// The frame is the yard's (Core/Gathering): u to the right, v away from the quarry toward whoever looks at it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Geodelife : Gathering
    {
        public const double BU = -.03, BV = 1.46, WU = .290, WIDER = 1.10, LEAN = .60, APART = .148; const int FAR = 9, SHOWN = 3, HEAPED = 3, GLINTS = 12;      // the block; where the neighbour stands; how far the opened halves lean back, how far from the middle they lie
        static readonly double[][] HEAP = { new[] { .70, .062, 1.33, .5 }, new[] { .86, .062, 1.47, 1.9 }, new[] { .77, .196, 1.40, 3.0 } }, SHELF = { new[] { -.69, 1.30, .25 }, new[] { -.53, 1.31, .05 }, new[] { -.61, 1.46, .15 } }; const double SMALL = .8, KEPT = .56;
        public Geode Play { get; private set; } public bool Watched; public Action<double, double, double, double, double, double, bool> Flat; public Action<Geode> Finished; public readonly List<int> Shelf = new List<int>();      // what was found since one came
        readonly Part[] halfA = new Part[Geode.KINDS], halfB = new Part[Geode.KINDS], crack = new Part[Geode.PARTS]; readonly Part vein, block, board, chisel, mallet, spark, lamp, flame; readonly Light glow, halo; readonly double[] home = new double[16], one = new double[16], ma = new double[16], mb = new double[16];
        double step, clock1, glad, swing, flies = 9; readonly double[] tip = { BU, .30, BV }, axis = { 0, 1, 0 }; static double rest = double.NaN; readonly int[] heap = { 1, 4, 7 }; int flew = -1;

        protected override string Hook => "geode"; public override string Title => "Что внутри камня";
        public Geodelife(LandShape land, Lands lands, Construction sites, Folk folk) : base(land, lands, sites, folk, 1269)
        {
            for (int k = 0; k < Geode.KINDS; k++) { halfA[k] = NewPart("own_gd_h" + k + "a", 8, true); halfB[k] = NewPart("own_gd_h" + k + "b", 8, true); } for (int k = 0; k < Geode.PARTS; k++) crack[k] = NewPart("own_gd_c" + k, 1, false);
            vein = NewPart("own_gd_vein", 1, false); block = NewPart("own_gd_block", 1, true); board = NewPart("own_gd_board", 1, true); chisel = NewPart("own_gd_chisel", 1, true); mallet = NewPart("own_gd_mallet", 1, true); spark = NewTinted("own_gd_spark", GLINTS * 2 + 2, false); lamp = NewPart("own_stl_lamp", 1, true); flame = NewPart("rs_wm_core", 1, false, 0xffd27a); glow = NewLight(0xffb45a, false); glow.Far = 2.4; glow.Walks = true; halo = NewLight(0xffb45a, false); X = Z = -1e3;
        }
        public bool On => St == "on"; public double Turn => dir; public int CellI { get; private set; } public int CellJ { get; private set; } public override bool Takes(int c) => On && c >= 0 && (c == C || c == left);

        // ---- where: beside a quarry, else on a lawn near it
        bool Place1(double x, double z, out int i, out int j, out int side)
        {
            i = j = side = -1; double best = 1e9; foreach (var b in sites.List) { if (!b.Done || b.Ruin || b.T != "quarry" || lands.Hidden(land.Idx(b.I, b.J))) continue; double d = Hyp(b.I + 1 - x, b.J + 1 - z); if (d >= best) continue; int s = Flank(b, out double worse); if (s >= 0 && d + worse < best) { best = d + worse; i = b.I; j = b.J; side = s; } if (d + 6 < best && Clearing(b.I + 1, b.J + 1, FAR, out int a, out int e)) { best = d + 6; i = a; j = e; side = 0; } }
            return i >= 0;
        }
        public Func<double, double, double, double, double, double, double, double> Sees; bool quick;      // how far one sees toward the stone: x, y, z from, the way, how far; null: everywhere
        protected override double Blind(int i, int j, int side, int high)
        {
            if (Sees == null || quick || On) return 0; Settle(i, j, side, high, false, 0); Look(out double x, out double y, out double z, out _); double free = double.NegativeInfinity; const double UP = .66, LONG = 1.15; foreach (double a in new[] { 0, .2, -.2 }) free = Math.Max(free, Sees(x, y + .05, z, Math.Sin(dir + a) * Math.Cos(UP), Math.Sin(UP), Math.Cos(dir + a) * Math.Cos(UP), LONG) / LONG); C = left = -1; X = Z = -1e3; return free > .97 ? 0 : 8 + 24 * (1 - Math.Max(0, free));
        }
        bool any; double asks1 = -1e9; public bool Calls { get { if (clock1 - asks1 > 4 || clock1 < asks1) { asks1 = clock1; quick = true; any = On || Place1(land.W / 2, 20, out _, out _, out _); quick = false; } return any; } }

        // the player comes, the neighbour is there at once; while they are at it: the next stone
        public bool Start(double x, double z, int kind)
        {
            bool more = On && Actors.Count > 0; if (!more) { if (!Place1(x, z, out int i, out int j, out int side)) return false; var who = Somebody(null); if (who == null) return false; CellI = i; CellJ = j; Settle(i, j, side, land.Heights[side == 0 ? land.Idx(i, j + 2) : land.Idx(i, j)], false, 0); St = "on"; who.Path = null; who.State = "idle"; who.Next = "idle"; who.Wait = 99; who.Hw = true; Actors.Add(new Actor { F = who }); Shelf.Clear(); flew = -1; flies = 9; var a = Actors[0]; a.St = "here"; a.T = 0; a.U = WU; a.V = BV; a.Rot = -Math.PI / 2 + dir; Stand(a); land.Kept = new[] { X, Z, 3.6 }; Out(.2, 1.5, out double qx, out double qz); land.Alone = new[] { qx, qz, 1.5 }; Aside(-.1, 1.75, 1.25); for (int k = 0; k < HEAPED; k++) heap[k] = (int)(Rand() * .999 * Geode.KINDS); }
            else { if (Play.St != "done") return false; flew = Play.Kind; flies = 0; Shelf.Remove(flew); Shelf.Add(flew); if (Shelf.Count > SHOWN) Shelf.RemoveAt(0); }
            Play = new Geode(kind, (Rand() * .62 + .10) * (Rand() < .5 ? -1 : 1), more) { Struck = Struck1, Opens = () => { Hiss(900, 160, .45, .030, .7); Beep(150, .3, .030, "triangle", 70); Chips(16, 1.4); }, Ready = Done1, Laid = () => { Beep(120, .12, .030, "triangle", 70); Hiss(500, 200, .12, .014, .8); Chips(4, .5); } }; glad = 0; swing = 1; return true;
        }
        public void Stop() { if (!On) return; land.Kept = land.Alone = null; foreach (var a in Actors) { a.F.RotX = 0; Frees(a, .3, 1.4); } Actors.Clear(); St = "off"; C = left = -1; X = Z = -1e3; Play = null; Shelf.Clear(); Hide(); glow.On = halo.On = false; }

        // ---- what one hears, what flies off
        void Struck1(bool well, int n)
        {
            Press(well ? Sound.Feel.Firm : Sound.Feel.Tap); if (well) { Beep(210, .09, .034, "triangle", 120); Hiss(2100, 500, .14 + .02 * n, .020, .8); Chips(6 + 2 * n, 1); } else { Beep(1480 + 120 * Rand(), .42, .016, "sine", 1440); Beep(2960, .20, .006, "sine", 2900); Chips(2, .7); }
        }
        void Chips(int n, double far) { if (Clod == null || Play == null) return; if (Reduced) n = Math.Min(3, n / 3); Out(tip[0], tip[2], out double x, out double z); for (int k = 0; k < n; k++) { double w = 6.28 * Rand(), v = (.25 + .55 * Rand()) * far; Clod(x + .02 * (Rand() - .5), y0 + tip[1], z + .02 * (Rand() - .5), Math.Sin(w) * v, .5 + .7 * Rand(), Math.Cos(w) * v, .5 + .5 * Rand(), (.005 + .008 * Rand()) / Clods.SIZE, Rand() < .4 ? 0xb9b1a4 : 0x8f8880); } }
        void Done1() { double[] f = { 659, 784, 988, 1319 }; for (int k = 0; k < 4; k++) Beep(f[k], .26, .016, "sine", 0, k * .10); glad = 1.8; Finished?.Invoke(Play); }

        public override void Update(double dt, double t)
        {
            Hide(); clock += dt; clock1 += dt; step = dt; glow.On = halo.On = false; if (St == "off") return; if (Actors.Count == 0 || !Stays(Actors[0])) { Stop(); return; } glad = Math.Max(0, glad - dt); flies += dt; Play.Update(dt); if (!On) return; var a = Actors[0]; a.T += dt; Works(a, dt); Stand(a, glad > 0 ? Hop(a) : 0); Draws1(t);
        }
        static double Ease(double k) { k = Math.Max(0, Math.Min(1, k)); return k * k * (3 - 2 * k); }
        static double[] P(double x, double y, double z) => new[] { x, y, z }; static double Dot(double[] a, double[] b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2]; static double[] Norm(double[] a) { double l = Math.Sqrt(Dot(a, a)); return l < 1e-9 ? P(0, 1, 0) : P(a[0] / l, a[1] / l, a[2] / l); }
        static double[] Mixed(double[] a, double[] b, double k) => P(a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k);

        // the neighbour: beside the stone, a step to where the chisel stands; to the heap and back with a stone; then a look at whoever looks
        void Works(Actor a, double dt)
        {
            double lean = 0; switch (Play.St)
            {
                case "bring": double q = Play.T, to = Ease(q / .42) * (1 - Ease((q - .66) / .50)); a.U = WU + .13 * to; a.V = BV - .02; a.Rot = dir - Math.PI / 2 + (Math.PI / 2 + 1.45) * to; lean = .16 * Ease((q - .38) / .12) * (1 - Ease((q - .56) / .14)) + .12 * Ease((q - 1.10) / .2); break;
                case "find": double v = BV + Math.Max(-.07, Math.Min(.085, (tip[2] - BV) * .6)); if (Go(a, WU, v, dt, .6)) Turned(a, -Math.PI / 2 + .10, dt, 7); lean = .13; break;
                case "open": if (Go(a, WU + .075, BV - .03, dt, .5)) Turned(a, -Math.PI / 2 + .25, dt, 5); lean = .10; break; default: Turned(a, -.55, dt, 5); break;
            }
            if (Reduced) lean *= .5; a.F.RotX += (lean - a.F.RotX) * Math.Min(1, dt * 7);
            // the chisel goes to where it was sent
            Place2(Play.Psi, Play.Off, out var p, out var n); var w = Norm(P(n[0] + .80, Math.Max(n[1], .35) + .10, n[2])); double k = Math.Min(1, dt * 24); for (int i = 0; i < 3; i++) { tip[i] += (p[i] - tip[i]) * k; axis[i] += (w[i] - axis[i]) * k; } var one1 = Norm(axis); axis[0] = one1[0]; axis[1] = one1[1]; axis[2] = one1[2];
        }
        // a place on the closed stone: along the vein in degrees, so far beside it; in the yard's frame, with the way out of the stone
        void Place2(double psi, double off, out double[] p, out double[] n)
        {
            double a = psi * Math.PI / 180, c = Math.Sqrt(Math.Max(.05, 1 - off * off / (Herds.GDWIDE * Herds.GDWIDE))), r = Herds.Gdrim(a) * c, y = r * Math.Sin(a), z = r * Math.Cos(a), s = Math.Sin(Play.Yaw), co = Math.Cos(Play.Yaw); var m = Norm(P(off / (Herds.GDWIDE * Herds.GDWIDE), y / .0121, z / .0169)); p = P(BU + off * co + z * s, High + y, BV + z * co - off * s); n = P(m[0] * co + m[2] * s, m[1], m[2] * co - m[0] * s);
        }
        const double High = Herds.GDBLOCK - Herds.GDFLAT;      // the middle of the stone on the block
        public void Spot(double psi, double off, out double wx, out double wy, out double wz) { Place2(psi, off, out var p, out _); Out(p[0], p[2], out wx, out wz); wy = y0 + p[1]; }

        // where the way of sight meets the stone: along its vein and beside it; a finger a little beside the stone still means it
        public bool Touch(double ox, double oy, double oz, double dx, double dy, double dz, out double psi, out double off)
        {
            psi = off = 0; if (!On || Play.St != "find") return false; Out(BU, BV, out double mx, out double mz); double w = dir + Play.Yaw, co = Math.Cos(w), si = Math.Sin(w), ex = ox - mx, ey = oy - y0 - High, ez = oz - mz; double[] o = { (ex * co - ez * si) / Herds.GDWIDE, ey / .110, (ex * si + ez * co) / .130 }, d = { (dx * co - dz * si) / Herds.GDWIDE, dy / .110, (dx * si + dz * co) / .130 };
            double a = Dot(d, d), b = Dot(o, d), c = Dot(o, o) - 1, q = b * b - a * c, t = q > 0 ? (-b - Math.Sqrt(q)) / a : -b / a; if (t <= 0) return false; var h = P(o[0] + d[0] * t, o[1] + d[1] * t, o[2] + d[2] * t); double l = Math.Sqrt(Dot(h, h)); if (l > 1.45) return false; off = h[0] / l * Herds.GDWIDE; psi = Math.Atan2(h[1] * .110, h[2] * .130) * 180 / Math.PI; if (psi < -90) psi += 360; return true;
        }
        public bool Strike(double psi, double off) => On && Play.Strike(psi, off);

        // ---- what one sees
        // how high the middle of a half lies that leans back by so much
        static double Rest() { if (double.IsNaN(rest)) { double low = 0; for (int i = 0; i < 48; i++) for (int k = 0; k <= 10; k++) { double a = i * Math.PI / 24, l = k * Math.PI / 20, y = Math.Max(Herds.GDFLAT, Herds.Gdrim(a) * Math.Cos(l) * Math.Sin(a)), z = -Herds.GDWIDE * Math.Sin(l); low = Math.Min(low, y * Math.Cos(LEAN) + z * Math.Sin(LEAN)); } rest = -low - .002; } return rest; }
        void Half(double[] r, int s, double e, double gap)
        {
            double at = BU + s * (APART * e + gap), yaw = (1 - e) * (Play.Yaw - s * Math.PI / 2) - s * .14 * e; M4.Into(r, M4.T(at, High + (Herds.GDBLOCK + Rest() - High) * e + .035 * Math.Sin(Math.PI * e), BV - .01 * e), M4.RY(yaw), M4.RX(-LEAN * e));
        }
        void Whole(int kind, M4.Turn at, double yaw, double size) { halfA[kind].Put(home, at, M4.RY(yaw + Math.PI / 2), M4.S(size, size, size)); halfB[kind].Put(home, at, M4.RY(yaw - Math.PI / 2), M4.S(size, size, size)); }
        void Draws1(double t)
        {
            var p = Play; var a = Actors[0]; Out(0, 0, out double hx, out double hz); M4.Into(home, M4.T(hx, y0, hz), M4.RY(dir)); Out(1, 1, out double rx, out double rz); Out(0, 1, out double ox, out double oz); Out(0, 1.47, out double fx, out double fz); Flat?.Invoke(fx, fz, rx - ox, rz - oz, 1.0, .62, false);
            block.Put(home, M4.T(BU, 0, BV), M4.S(WIDER, 1, WIDER)); if (Shelf.Count > 0) board.Put(home, M4.T(-.61, 0, 1.37), M4.RY(.12));
            // the heap: the uppermost is the next one
            double has = p.St == "bring" ? 0 : Ease((p.T - .2) / .5); for (int k = 0; k < HEAPED; k++) { double s = SMALL * (k == HEAPED - 1 ? p.St == "bring" ? 0 : p.St == "find" && Shelf.Count > 0 ? has : 1 : 1); if (s > .02) Whole(heap[k], M4.T(HEAP[k][0], HEAP[k][1], HEAP[k][2]), HEAP[k][3], s); }
            if (p.St == "bring") { Carried(a, out var c, out double size); Whole(p.Kind, M4.T(c[0], c[1], c[2]), p.Yaw, size); vein.Put(home, M4.T(c[0], c[1], c[2]), M4.RY(p.Yaw), M4.S(size, size, size)); }
            else if (p.St == "find") { double shake = p.Blow is > Geode.HITS and < Geode.HITS + .12 && !Reduced ? .0022 * Math.Sin(clock * 130) : 0, gap = .0035 * p.Share; M4.Into(one, M4.T(BU + shake, High, BV), M4.RY(p.Yaw)); halfA[p.Kind].Put(home, one, M4.T(-gap, 0, 0), M4.RY(Math.PI / 2)); halfB[p.Kind].Put(home, one, M4.T(gap, 0, 0), M4.RY(-Math.PI / 2)); vein.Put(home, one); for (int k = 0; k < Geode.PARTS; k++) if (p.Cracked[k]) crack[k].Put(home, one, M4.S(1 + .6 * p.Share, 1, 1)); }
            else { double e = p.St == "done" ? 1 : Ease((p.T - .30) / (Geode.OPENS - .45)), gap = .0035 + .010 * Ease(p.T / .25) * (1 - e); Half(ma, -1, e, gap * (1 - e)); Half(mb, 1, e, gap * (1 - e)); halfA[p.Kind].Put(home, ma); halfB[p.Kind].Put(home, mb); if (p.St == "done") Glints(p.Kind, Ease(p.T / .6)); }
            for (int k = 0; k < Shelf.Count; k++)
            {
                int of = Shelf[k]; var s = SHELF[k]; double q = of == flew ? Ease(flies / .85) : 1, size = 1 + (KEPT - 1) * q, low = .034 + Rest() * KEPT; double[] from = { BU - APART, Herds.GDBLOCK + Rest(), BV - .01 }, c = Mixed(from, P(s[0], low, s[1]), q); c[1] += .20 * Math.Sin(Math.PI * q); halfA[of].Put(home, M4.T(c[0], c[1], c[2]), M4.RY(.14 + (s[2] - .14) * q), M4.RX(-LEAN), M4.S(size, size, size)); if (q < 1) { double z = 1 - q; halfB[of].Put(home, M4.T(BU + APART - .05 * q, Herds.GDBLOCK + Rest() * z, BV - .01), M4.RY(-.14), M4.RX(-LEAN), M4.S(z, z, z)); }
            }
            Tools(a); if (p.Hints) { double f = clock * .50 % 1.35; if (f < 1) { Place2(-22 + 142 * f, 0, out var h, out var n); Gleam(P(h[0] + n[0] * .008, h[1] + n[1] * .008, h[2] + n[2] * .008), .034 * Math.Sin(Math.PI * f), 1.9); } }
            double eve = EveNow; if (eve <= .25) return; double e1 = (eve - .25) / .35; e1 = Math.Min(1, e1); const double LU = -.36, LV = 1.70; lamp.Put(home, M4.T(LU, .17 * 1.15, LV), M4.S(1.15, 1.15, 1.15)); flame.Put(home, M4.T(LU, .17 * 1.15, LV), M4.S(1.15, 1.15, 1.15)); Out(BU - .10, BV + .30, out double gx, out double gz); glow.On = true; glow.Meant = Watched; glow.X = gx; glow.Y = y0 + .60; glow.Z = gz; glow.Alpha = 0; glow.Power = 1.9 * e1; Out(LU, LV, out double ax, out double az); halo.On = true; halo.X = ax; halo.Y = y0 + .13; halo.Z = az; halo.Size = .6; halo.Alpha = .42 * e1; halo.Power = .9 * e1; halo.Far = 1.6;
        }
        static readonly double[] WHITE = { 1, 1, 1, 2.2 };
        void Gleam(double[] at, double size, double turn) { if (size > .001) spark.In(WHITE).Put(home, M4.T(at[0], at[1], at[2]), M4.RY(turn + clock * .6), M4.S(size, size, size)); }
        // what shines on the opened faces: here and there, now and then
        void Glints(int kind, double k)
        {
            int n = kind is 0 or 2 or 11 ? GLINTS : kind is 6 ? 9 : kind is 1 or 3 or 8 or 9 ? 5 : 3; for (int i = 0; i < n * 2; i++) { var m = i % 2 == 0 ? ma : mb; double b = Math.Sin(clock * 1.7 + i * 2.3); if (b < .80) continue; double a = i * 2.399963 + kind, r = .062 * Math.Sqrt((i + .5) / (n * 2)), x = r * Math.Cos(a), y = r * Math.Sin(a), z = kind is 0 or 2 or 11 ? .024 : .014; Gleam(P(m[0] * x + m[4] * y + m[8] * z + m[12], m[1] * x + m[5] * y + m[9] * z + m[13], m[2] * x + m[6] * y + m[10] * z + m[14]), .012 * k * (b - .80) / .20, i); }
        }
        // the stone in the neighbour's arms: from the heap, before the body, down on the block
        void Carried(Actor a, out double[] c, out double size)
        {
            double q = Play.T, r = a.Rot - dir; var held = P(a.U + Math.Sin(r) * .200, .225, a.V + Math.Cos(r) * .200); double up = Ease((q - .42) / .20), down = Ease((q - 1.14) / .26); var h = HEAP[HEAPED - 1]; c = Mixed(Mixed(P(h[0], h[1], h[2]), held, up), P(BU, High, BV), down); c[1] += .05 * Math.Sin(Math.PI * down); size = SMALL + (1 - SMALL) * Ease((q - .5) / .8);
        }

        // ---- the tools: the chisel stands on the stone, the mallet comes down on it; afterwards they lie in the grass
        double Lift() { double b = Play.Blow; if (b < .15) return .030 + .085 * Ease(b / .15); if (b < Geode.HITS) { double q = (b - .15) / (Geode.HITS - .15); return .115 * (1 - q * q); } if (b < Geode.BLOW) { double q = (b - Geode.HITS) / (Geode.BLOW - Geode.HITS); return .030 * Ease(q) + .012 * Math.Sin(Math.PI * q); } return .030; }
        double Laid1 => Play.St == "find" ? 1 - Ease(Play.T / .35) * (swing) : Play.St == "open" ? Ease((Play.T - .15) / .45) : 1;
        void Held1(Actor a, out double[] edge, out double[] way, out double[] hand, out double[] grip, out double[] haft)
        {
            way = P(axis[0], axis[1], axis[2]); double off = Play.Blow < Geode.BLOW && Play.Blow > .06 ? 0 : .012; edge = P(tip[0] + way[0] * off, tip[1] + way[1] * off, tip[2] + way[2] * off); double far = Herds.GDCHISEL + Herds.GDFACE + (Play.St == "find" ? Lift() : .03); var head = P(edge[0] + way[0] * far, edge[1] + way[1] * far, edge[2] + way[2] * far); double r = a.Rot - dir; var arm = P(a.U - .079 * Math.Cos(r), .268, a.V + .079 * Math.Sin(r)); var to = P(arm[0] - head[0], arm[1] - head[1], arm[2] - head[2]); double w = Dot(to, way); haft = Norm(P(to[0] - way[0] * w, to[1] - way[1] * w, to[2] - way[2] * w)); grip = P(head[0] + haft[0] * Herds.GDMALLET, head[1] + haft[1] * Herds.GDMALLET, head[2] + haft[2] * Herds.GDMALLET); hand = P(edge[0] + way[0] * .072, edge[1] + way[1] * .072, edge[2] + way[2] * .072);
        }
        static readonly double[] LIES = { .30, .0105, 1.70 }, LONG = Norm(new[] { .86, .0, .50 }), LAID = { .17, .027, 1.80 }, HAFT = Norm(new[] { .97, .0, .22 });      // where they lie afterwards
        void Tools(Actor a)
        {
            Held1(a, out var edge, out var way, out _, out var grip, out var haft); double q = Laid1; if (q > 0) { edge = Mixed(edge, LIES, q); way = Norm(Mixed(way, LONG, q)); grip = Mixed(grip, LAID, q); haft = Norm(Mixed(haft, HAFT, q)); edge[1] += .06 * Math.Sin(Math.PI * q); grip[1] += .06 * Math.Sin(Math.PI * q); }
            chisel.Put(home, M4.T(edge[0], edge[1], edge[2]), M4.RY(Math.Atan2(way[0], way[2])), M4.RX(Math.Acos(Math.Max(-1, Math.Min(1, way[1])))));
            var zed = q >= 1 ? P(0, 1, 0) : Norm(Mixed(P(axis[0], axis[1], axis[2]), P(0, 1, 0), q)); var y = P(-haft[0], -haft[1], -haft[2]); double d = Dot(zed, y); zed = Norm(P(zed[0] - y[0] * d, zed[1] - y[1] * d, zed[2] - y[2] * d)); var x = P(y[1] * zed[2] - y[2] * zed[1], y[2] * zed[0] - y[0] * zed[2], y[0] * zed[1] - y[1] * zed[0]);
            one[0] = x[0]; one[1] = x[1]; one[2] = x[2]; one[3] = 0; one[4] = y[0]; one[5] = y[1]; one[6] = y[2]; one[7] = 0; one[8] = zed[0]; one[9] = zed[1]; one[10] = zed[2]; one[11] = 0; one[12] = grip[0]; one[13] = grip[1]; one[14] = grip[2]; one[15] = 1; mallet.Put(home, one);
        }

        // ---- hands
        Grips.At Own(Actor a, double[] p) { Out(p[0], p[2], out double wx, out double wz); double wy = y0 + p[1]; Folk.Drawn(a.F, out double px, out double py, out double pz); double s = Math.Sin(a.Rot), c = Math.Cos(a.Rot), dx = wx - px, dz = wz - pz, up = wy - py, on = dx * s + dz * c, cl = Math.Cos(a.F.RotX), sl = Math.Sin(a.F.RotX); return new Grips.At(dx * c - dz * s, up * cl + on * sl, on * cl - up * sl); }
        public void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left1)
        {
            right = left1 = null; var a = Of(f); if (a == null || Play == null) return; if (Play.St == "bring") { if (Play.T < .36 || Play.T > 1.42) return; Carried(a, out var c, out double size); var g = Own(a, c); double w = .098 * size; right = new Grips.At(g.X - w, g.Y - .03, g.Z); left1 = new Grips.At(g.X + w, g.Y - .03, g.Z); return; }
            if (Play.St == "done" || Laid1 > .45) return; Held1(a, out _, out _, out var hand, out var grip, out _); right = Own(a, grip); left1 = Own(a, hand);
        }
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) { if (Of(f) == null || Play == null) return; stance = Figure.Stance.Stand; hands = glad > 0 ? Figure.Hands.Up : Figure.Hands.Down; }
        public string Says(Folk.Person f) => Of(f) == null ? null : "раскалывает камни вместе с вами";
        // what one looks at: the stone on its block, a little of the heap and of the finds beside it
        public void Look(out double x, out double y, out double z, out double turn) { Out(BU + .02, BV + .02, out x, out z); y = y0 + .175; turn = dir; }
    }
}
