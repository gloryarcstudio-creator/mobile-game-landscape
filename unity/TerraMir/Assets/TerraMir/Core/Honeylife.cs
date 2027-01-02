// Step U1273: honey from one of the player's own beehives, with a neighbour (rules: Core/Honeying, models: Core/Honeyware, Runtime/HoneyPanel). Beside the hive stand a table for the comb and the drum with its crank; the neighbour smokes the
// bees, leans the round of straw over, takes the comb out, cuts where the player's finger goes, and turns the crank with it.
// The frame: the hive in its origin, u to the right as one sees it, v toward whoever looks. All of it stands on the right of the hive (M = 1) or on its left (M = -1).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Honeylife : Gathering
    {
        public const double TABLEU = .48, DRUMU = 1.06, DRUMV = -.06, COMBV = -.010, JARV = DRUMV + Herds.HNDRUM + .052, INSLOT = .046, INHIGH = .297, INHIVE = .332; const int FAR = 9, DRIPS = 6; const double HONEYBODY = 1.55;
        public Honeying Play { get; private set; } public double M { get; private set; } = 1; public int Hive { get; private set; } = -1; public int From { get; private set; } = -1;      // the hive of the map that is hidden while this one stands in its place; −1: none; whose honey it is
        public bool Watched; public Action<double, double, double, double, double, double, bool> Flat; public Action<Honeying> Finished; public double[] Home => home;
        readonly Part stool, skep, frame, cell, lid, knife, roll, heap, table, drum, cross, foot, drop, smoker, hat, bee, fill, stream, ribbon, label, lamp, flame; readonly Part[] cloths = new Part[6]; readonly Light glow, halo; readonly double[] home = new double[16], one = new double[16], comb = new double[16];
        double clock1, glad, HY, TY, DY; readonly double[] tip = { .2, .36, .10 }, blade = { .16, .02, .03 }; double hold, fell = 9; readonly double[] fellAt = { 0, 0, 0 }; readonly double[] dripX = new double[DRIPS], dripY = new double[DRIPS], dripT = new double[DRIPS]; int nextDrip, cloth;

        protected override string Hook => "honey"; public override string Title => "Свой мёд";
        public Honeylife(LandShape land, Lands lands, Construction sites, Folk folk) : base(land, lands, sites, folk, 1273)
        {
            stool = NewPart("own_hn_stool", 1, true); skep = NewPart("own_hn_skep", 1, true); frame = NewPart("own_hn_frame", 2, true); cell = NewTinted("own_hn_cell", Honeying.CELLS * 2, false); lid = NewPart("own_hn_lid", Honeying.CELLS, false); knife = NewPart("own_hn_knife", 1, true); roll = NewPart("own_hn_roll", 2, false); heap = NewPart("own_hn_heap", 1, false); table = NewPart("own_hn_table", 1, true); drum = NewPart("own_hn_drum", 1, true); cross = NewPart("own_hn_cross", 1, true); foot = NewPart("own_hn_foot", 2, true); drop = NewTinted("own_hn_drop", 40, false); smoker = NewPart("own_hn_smoker", 1, true); hat = NewPart("own_hn_hat", 1, true); bee = NewPart("own_hn_bee", Honeying.BEES, true);
            fill = NewTinted("own_jm_fill", 1, false); stream = NewTinted("own_jm_stream", 1, false); ribbon = NewTinted("own_jm_ribbon", 1, true); label = NewPart("own_jm_label", 1, false); for (int k = 0; k < 6; k++) cloths[k] = NewPart("own_jm_cloth" + k, 1, true); lamp = NewPart("own_stl_lamp", 1, true); flame = NewPart("rs_wm_core", 1, false, 0xffd27a); glow = NewLight(0xffb45a, false); glow.Far = 2.4; glow.Walks = true; halo = NewLight(0xffb45a, false); X = Z = -1e3;
        }
        public bool On => St == "on"; public double Turn => dir; int third = -1; public override bool Takes(int c) => On && c >= 0 && (c == C || c == left || c == third);

        // ---- where: beside one of the hives of the map; if there is no room about any of them, on a lawn near by with a hive of one's own
        public List<int> Hives() { var all = new List<int>(); for (int c = 0; c < land.N; c++) if (land.Obj[c] == Bees.HIVE && !lands.Hidden(c)) all.Add(c); return all; }
        static readonly double[][] STANDS = { new[] { TABLEU, 0 }, new[] { TABLEU + .2, .22 }, new[] { DRUMU, DRUMV - .28 }, new[] { DRUMU + .14, DRUMV }, new[] { DRUMU, JARV }, new[] { .30, -.18 }, new[] { .30, .30 } };
        double Ground(double u, double v) { Out(u, v, out double wx, out double wz); double x = wx, z = wz; for (int k = 0; k < 4; k++) { double nx = wx - TerraMath.Wdx(x, z); z = wz - TerraMath.Wdz(x, z); x = nx; } return land.StandY(x, z); }
        void Frame(int hive, int k, int m) { int i = hive % land.W, j = hive / land.W; dir = k * Math.PI / 2; M = m; double x = i + .5, z = j + .5; cx = x + TerraMath.Wdx(x, z); cz = z + TerraMath.Wdz(x, z); y0 = land.Heights[hive] * LandShape.STEP; Gy = y0; }
        static readonly int[][] WAYS = { new[] { 1, 0 }, new[] { 0, -1 }, new[] { -1, 0 }, new[] { 0, 1 } }, FRONTS = { new[] { 0, 1 }, new[] { 1, 0 }, new[] { 0, -1 }, new[] { -1, 0 } };      // where "to the right" and "to the front" lie for each of the four turns
        // how good it is there, in cells of way; −1: it does not go
        double Worth(int hive, int k, int m)
        {
            int i = hive % land.W, j = hive / land.W, high = land.Heights[hive], wi = i + WAYS[k][0] * m, wj = j + WAYS[k][1] * m; if (high < 2 || !Free(wi, wj, high)) return -1; Frame(hive, k, m); foreach (var q in STANDS) { double u = q[0] * m, v = q[1]; if (Math.Abs(Ground(u, v) - y0) > .10) return -1; Out(u, v, out double sx, out double sz); if (Stone(sx, sz)) return -1; } double worse = 0;
            foreach (int a in new[] { 0, m }) { int fi = i + WAYS[k][0] * a + FRONTS[k][0], fj = j + WAYS[k][1] * a + FRONTS[k][1]; if (!land.Inb(fi, fj)) { worse += 1; continue; } int c = land.Idx(fi, fj); if (land.Heights[c] > high) return -1; if (land.Bld[c] != 0) return -1; if (land.Obj[c] != 0 || land.Rock[c] != 0) worse += 5; }
            if (Sees != null && !quick) for (int s = 0; s < 3; s++) { Look(s, out double x, out double y, out double z, out _); double up = Tilt(s), a = dir + Side(s), free = Sees(x, y + .05, z, Math.Sin(a) * Math.Cos(up), Math.Sin(up), Math.Cos(a) * Math.Cos(up), 1.15) / 1.15; if (free < .97) worse += 3 + 9 * (1 - Math.Max(0, free)); } return worse;
        }
        public Func<double, double, double, double, double, double, double, double> Sees; bool quick;
        bool Place1(double x, double z, int only, bool[] has, out int hive, out int k, out int m)
        {
            hive = k = -1; m = 1; double best = 1e9; var all = Hives(); foreach (int c in all) { if (only >= 0 && c != only) continue; double d = Hyp(c % land.W + .5 - x, c / land.W + .5 - z); if (has != null && has[Honeying.Blooms(land, c)]) d += 40; for (int a = 0; a < 4; a++) foreach (int s in new[] { 1, -1 }) { if (d + .1 * a >= best) continue; double w = Worth(c, a, s); if (w < 0 || d + w + .1 * a >= best) continue; best = d + w + .1 * a; hive = c; k = a; m = s; } } return hive >= 0;
        }
        bool any; double asks1 = -1e9; public bool Calls { get { if (clock1 - asks1 > 4 || clock1 < asks1) { asks1 = clock1; if (On) any = true; else { quick = true; any = Place1(land.W / 2, 20, -1, null, out _, out _, out _); if (!any) foreach (int c in Hives()) if (any |= Clearing(c % land.W, c / land.W, FAR, out _, out _)) break; quick = false; Off(); } } return any; } }
        void Off() { X = Z = -1e3; C = left = third = -1; }

        // the player comes, the neighbour is there at once. only: this hive; has: the kinds there are already, another one is better
        public bool Start(double x, double z, int only, bool[] has)
        {
            Folk.Person who = null; if (On) { if (Play.St != "done" || Actors.Count == 0) return false; who = Actors[0].F; who.RotX = 0; Actors.Clear(); St = "off"; Hive = -1; land.Kept = land.Alone = null; } int hive = -1, k = 0, m = 1; bool own = false; if (!Place1(x, z, only, has, out hive, out k, out m))
            {
                var all = Hives(); all.Sort((a, b) => Hyp(a % land.W - x, a / land.W - z).CompareTo(Hyp(b % land.W - x, b / land.W - z))); foreach (int c in all) { if (only >= 0 && c != only) continue; if (!Clearing(c % land.W, c / land.W, FAR, out int ci, out int cj)) continue; own = true; hive = c; m = 1; Settle(ci, cj, 0, land.Heights[land.Idx(ci, cj + 2)], false, 0); Out(-.53, 1.5, out double ox, out double oz); cx = ox; cz = oz; M = 1; third = -1; break; }
                if (!own) { Off(); if (who != null) Lets(who); return false; }
            }
            else { Frame(hive, k, m); int i = hive % land.W, j = hive / land.W; X = i + WAYS[k][0] * m + .5; Z = j + WAYS[k][1] * m + .5; C = land.Idx((int)X, (int)Z); int Fore(int a) { int fi = i + WAYS[k][0] * a + FRONTS[k][0], fj = j + WAYS[k][1] * a + FRONTS[k][1]; return land.Inb(fi, fj) ? land.Idx(fi, fj) : -1; } left = Fore(m); third = Fore(0); }
            who ??= Somebody(null); if (who == null) { Off(); return false; } From = hive; Hive = own ? -1 : hive; St = "on"; who.Path = null; who.State = "idle"; who.Next = "idle"; who.Wait = 99; who.Hw = true; Actors.Add(new Actor { F = who }); var at = Actors[0]; at.St = "here"; at.T = 0; at.U = M * .34; at.V = -.12; at.Rot = dir - M * .6; HY = own ? Ground(0, 0) - y0 : land.CurY[hive] - y0; TY = Ground(M * TABLEU, 0) - y0; DY = Ground(M * DRUMU, DRUMV) - y0; Stand(at);
            Out(M * .53, 0, out double qx, out double qz); land.Kept = new[] { qx, qz, 3.4 }; Out(M * .53, .5, out qx, out qz); land.Alone = new[] { qx, qz, 1.7 }; Aside(M * .53, .4, 1.35); glad = 0; hold = 1; fell = 9; for (int q = 0; q < DRIPS; q++) dripT[q] = 9; blade[0] = M * .17; blade[1] = .02; blade[2] = .03;
            Play = new Honeying(Honeying.Blooms(land, hive), Rand) { Settled = () => Beep(520 + 60 * Rand(), .07, .008, "sine", 380), Cut = Cut1, Dropped = () => { fell = 0; fellAt[0] = blade[0]; fellAt[1] = blade[1]; fellAt[2] = blade[2]; Hiss(700, 300, .10, .010, .7); }, Ready = Done1, Taken = () => Hiss(620, 260, .35, .014, .6), Hung = () => { Press(Sound.Feel.Tap); Beep(170, .10, .024, "triangle", 110); Hiss(800, 300, .08, .010, .8); }, Dry = () => Beep(392, .16, .014, "triangle", 523) }; cloth = new[] { 2, 2, 2, 5, 0, 4, 0, 5 }[Play.Kind]; return true;
        }
        void Lets(Folk.Person f) { f.RotX = 0; f.Hw = false; f.SitY = 0; f.State = "idle"; f.Wait = 1; }
        public void Stop() { if (!On) return; land.Kept = land.Alone = null; foreach (var a in Actors) { a.F.RotX = 0; Frees(a, .3, 1.4); } Actors.Clear(); St = "off"; Hive = -1; Off(); Play = null; Hide(); glow.On = halo.On = false; }
        // children's sounds of the work
        double scrape; void Cut1() { if (clock - scrape > .11) { scrape = clock; Press(Sound.Feel.Cell); Hiss(1500 + 500 * Rand(), 900, .10, .009, .7); } if (Rand() < .30) { dripX[nextDrip] = Play.Nx + .03 * (Rand() - .5); dripY[nextDrip] = Play.Ny - .01; dripT[nextDrip] = 0; nextDrip = (nextDrip + 1) % DRIPS; } }
        void Done1() { double[] f = { 659, 784, 988, 1319 }; for (int k = 0; k < 4; k++) Beep(f[k], .26, .016, "sine", 0, k * .10); glad = 1.8; Finished?.Invoke(Play); }

        double turned, buzz; public override void Update(double dt, double t)
        {
            Hide(); clock += dt; clock1 += dt; glow.On = halo.On = false; if (St == "off") return; if (Actors.Count == 0 || !Stays(Actors[0])) { Stop(); return; } glad = Math.Max(0, glad - dt); fell += dt; Play.Update(dt); if (!On) return; for (int k = 0; k < DRIPS; k++) if (dripT[k] < 2.4) { dripT[k] += dt; dripY[k] -= dt * .034 * (1 + dripT[k]); }
            if (Play.St == "smoke" && (buzz -= dt) < 0) { buzz = .5 + .5 * Rand(); int fly = Honeying.BEES - Play.Calmed; if (fly > 0) Beep(205 + 30 * Rand(), .45, .0035 + .0004 * fly, "sawtooth", 190); } if (Play.Flow > .1) { double at = Math.Floor(Play.Angle / (Math.PI / 2)); if (at != turned) { turned = at; Beep(118 + 8 * Rand(), .05, .010, "triangle", 90); } }
            var a = Actors[0]; a.T += dt; Works(a, dt); Stand(a, high + (glad > 0 ? Hop(a) : 0)); Draws1(dt);
        }
        static double Ease(double k) { k = Math.Max(0, Math.Min(1, k)); return k * k * (3 - 2 * k); } static double Part1(double t, double from, double to) => Ease((t - from) / (to - from));
        static double[] P(double x, double y, double z) => new[] { x, y, z }; static double Dot(double[] a, double[] b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2]; static double[] Norm(double[] a) { double l = Math.Sqrt(Dot(a, a)); return l < 1e-9 ? P(0, 1, 0) : P(a[0] / l, a[1] / l, a[2] / l); }
        static double[] Mixed(double[] a, double[] b, double k) => P(a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k);

        // ---- the neighbour: beside the hive with the smoke, behind it to lift the straw, before the table with the knife, behind the drum at the crank; high: on the little step behind the drum
        double high; void Works(Actor a, double dt)
        {
            double lean = 0, up = 0, T = Play.T; switch (Play.St)
            {
                case "smoke": Go(a, M * .34, -.12, dt); Turned(a, -M * (.62 + .25 * Math.Max(-1, Math.Min(1, -Play.Ax * M / .3))), dt, 6); lean = .06; break;
                case "lift": double to = Part1(T, 1.1, 2.2); if (T < 2.3) { Go(a, M * (.28 + (TABLEU - .28) * to), -.215 - .02 * to, dt, 1.2); a.Rot += Wrap(dir - M * .25 * (1 - to) - a.Rot) * Math.Min(1, dt * 12); lean = .16 * (1 - to); } else if (Go(a, M * .775, -.14, dt, 1.0)) { } break;
                case "uncap": double q = Math.Max(-1, Math.Min(1, Play.Nx * M / .13)); if (Go(a, M * (.762 + .012 * q), -.055, dt, 1.0)) Turned(a, -M * (1.38 - .10 * q), dt, 9); lean = .09 - .05 * q; break;
                case "carry": if (T < .62 && a.V > -.20) Go(a, M * .56, -.235, dt, 1.4); else { double k = Part1(T, .75, 1.55); Go(a, M * (.56 + (DRUMU - .56) * k), -.245 + (DRUMV - .285 + .245) * k, dt, 1.3); a.Rot += Wrap(dir - a.Rot) * Math.Min(1, dt * 12); up = Herds.HNFOOT * HONEYBODY * Part1(T, 1.9, 2.2); } break;
                default: if (Play.St == "spin" || Go(a, M * DRUMU, DRUMV - .285, dt, 1)) { Go(a, M * DRUMU, DRUMV - .285, dt, 1); a.Rot += Wrap(dir - a.Rot) * Math.Min(1, dt * 12); } up = Herds.HNFOOT * HONEYBODY; if (Play.St == "spin") lean = .17 - .11 * Math.Sin(Play.Angle); break;
            }
            if (Reduced) lean *= .6; high += (up - high) * Math.Min(1, dt * 12); a.F.RotX += (lean - a.F.RotX) * Math.Min(1, dt * 8);
            // the smoker follows the finger, the knife too
            double quickly = Math.Min(1, dt * 9); var goal = P(M * (.215 + .03 * Math.Max(-1, Math.Min(1, Play.Ax * M / .3))), HY + .275 + .12 * (Play.Ay - .34), .085); for (int i = 0; i < 3; i++) tip[i] += (goal[i] - tip[i]) * quickly; if (Play.St == "uncap") { double k = Math.Min(1, dt * 30); var want = Play.Cutting ? P(Play.Nx, Play.Ny, .0135) : P(Play.Nx * .8 + M * .03, Play.Ny, .034); for (int i = 0; i < 3; i++) blade[i] += (want[i] - blade[i]) * k; }
            hold = Play.St == "uncap" && a.V > -.09 ? Math.Min(1, hold + dt * 4) : 0;
        }

        // ---- what one touches
        bool Onto(double ox, double oy, double oz, double dx, double dy, double dz, double v, out double u, out double y)
        {
            u = y = 0; double co = Math.Cos(dir), si = Math.Sin(dir), wx = ox - cx, wz = oz - cz, u0 = wx * co - wz * si, v0 = wx * si + wz * co, du = dx * co - dz * si, dv = dx * si + dz * co; if (Math.Abs(dv) < 1e-6) return false; double t = (v - v0) / dv; if (t <= 0) return false; u = u0 + du * t; y = oy - y0 + dy * t; return true;
        }
        public bool Air(double ox, double oy, double oz, double dx, double dy, double dz, out double x, out double y) { bool ok = Onto(ox, oy, oz, dx, dy, dz, .18, out x, out y) && Math.Abs(x) < .75; y -= HY; return ok; }
        public bool Comb(double ox, double oy, double oz, double dx, double dy, double dz, out double x, out double y) { bool ok = Onto(ox, oy, oz, dx, dy, dz, COMBV + .008, out x, out y); x -= M * TABLEU; y -= TY + Herds.HNMID; return ok && Math.Abs(x) < .24 && Math.Abs(y) < .16; }
        // round the crank: at what angle the finger is; false: too near the middle to tell
        public bool Round(double ox, double oy, double oz, double dx, double dy, double dz, out double a, out double far)
        {
            a = far = 0; if (dy > -1e-4) return false; double t = (y0 + DY + Herds.HNTOP + .03 - oy) / dy; if (t <= 0) return false; double x = ox + dx * t - cx, z = oz + dz * t - cz, co = Math.Cos(dir), si = Math.Sin(dir), u = x * co - z * si - M * DRUMU, v = x * si + z * co - DRUMV; far = Hyp(u, v); if (far < .018) return false; a = Math.Atan2(-v, u); return true;
        }
        public void Point(string what, out double x, out double y, out double z) { var p = what == "comb" ? P(M * TABLEU, TY + Herds.HNMID, COMBV) : what == "crank" ? Knob() : P(Play?.Ax ?? 0, HY + (Play?.Ay ?? .34), .18); Out(p[0], p[2], out x, out z); y = y0 + p[1]; }
        public void Spot(Honeying.Bee b, out double x, out double y, out double z) { Out(b.X, b.Z, out x, out z); y = y0 + HY + b.Y; }
        double[] Knob(double ahead = 0) => P(M * DRUMU + Herds.HNCRANK * Math.Cos(Play.Angle + ahead), DY + Herds.HNTOP + .034, DRUMV - Herds.HNCRANK * Math.Sin(Play.Angle + ahead));
        // where the finger goes: so far along the comb from its middle; so far round from where the knob is
        public void Combpoint(double a, double b, out double x, out double y, out double z) { Out(M * TABLEU + a, COMBV + .008, out x, out z); y = y0 + TY + Herds.HNMID + b; }
        public void Crankpoint(double ahead, out double x, out double y, out double z) { var p = Knob(ahead); Out(p[0], p[2], out x, out z); y = y0 + p[1]; }

        // ---- what one sees
        // how far the round of straw leans over; where the comb is in its time out of the hive, and on its way into the drum
        double Leans => Play.St == "lift" ? .62 * Part1(Play.T, .30, .95) * (1 - Part1(Play.T, 1.55, 2.2)) : 0;
        double[] Combed()
        {
            double T = Play.T; if (Play.St == "lift") { double a = Part1(T, .95, 1.55), b = Part1(T, 1.5, 2.2); var c = Mixed(P(0, HY + INHIVE, 0), P(M * .30, HY + .415, .03), a); return Mixed(c, P(M * TABLEU, TY + Herds.HNMID, COMBV), b); }
            if (Play.St == "uncap") return P(M * TABLEU, TY + Herds.HNMID, COMBV); double k = Part1(T, .75, 1.55), d = Part1(T, 1.55, 2.0); var over = P(M * (TABLEU + (DRUMU - TABLEU) * k), TY + Herds.HNMID + (DY + .500 - TY - Herds.HNMID) * Math.Sin(Math.PI / 2 * Math.Min(1, k * 1.5)), COMBV + (DRUMV + INSLOT - COMBV) * k); return Mixed(over, P(M * DRUMU, DY + INHIGH, DRUMV + INSLOT), d);
        }
        void Honeyed(double[] at, double level, bool lids)
        {
            var d = Honeying.Dye(Play.Kind); var glowing = new[] { d[0] * 1.5 + .02, d[1] * 1.5 + .01, d[2] * 1.5, 1.16 }; for (int k = 0; k < Honeying.CELLS; k++)
            {
                Honeying.Cell(k, out double x, out double y); double g = Play.Gone[k]; if (lids && g < .22) { double s = 1 - Ease(g / .22); lid.Put(home, at, M4.T(x, y, .010 * (1 - s)), M4.S(s, s, 1)); } if (lids && g <= 0) continue; double own = level >= 1 ? 1 : Math.Max(0, Math.Min(1, level * 1.5 - .5 * Sculpt.Dice(k, 1273))); if (own > .03) { double s = .55 + .45 * own; cell.In(glowing).Put(home, at, M4.T(x, y, -.005 * (1 - own)), M4.S(s, s, own)); }
            }
        }
        void Draws1(double dt)
        {
            var p = Play; var a = Actors[0]; Out(0, 0, out double hx, out double hz); M4.Into(home, M4.T(hx, y0, hz), M4.RY(dir)); Out(1, 0, out double rx, out double rz); Out(0, 0, out double ox, out double oz); Out(M * .55, .05, out double fx, out double fz); Flat?.Invoke(fx, fz, rx - ox, rz - oz, .92, .46, false); var dye = Honeying.Dye(p.Kind); var honey = new[] { dye[0] * 1.5 + .02, dye[1] * 1.5 + .01, dye[2] * 1.5, 1.2 };
            // the hive and its bees
            stool.Put(home, M4.T(0, HY, 0)); double lean = Leans; M4.Into(one, M4.T(-M * .178, HY + Honeying.STOOL, 0), M4.RZ(M * lean), M4.T(M * .178, 0, 0)); skep.Put(home, one);
            foreach (var b in p.Bees)
            {
                double k = Ease(b.Sits), e = Reduced ? 0 : .0022 * Math.Sin(clock * 23 + b.Ph * 5) * (1 - k), w = b.Ph * 3 + .25 * Math.Sin(clock * .8 + b.Ph) * k; var n = Norm(P(Math.Sin(b.Seat), .55, Math.Cos(b.Seat))); var side = P(Math.Cos(b.Seat), 0, -Math.Sin(b.Seat)); var rise = P(n[1] * side[2] - n[2] * side[1], n[2] * side[0] - n[0] * side[2], n[0] * side[1] - n[1] * side[0]); var on = P(side[0] * Math.Cos(w) + rise[0] * Math.Sin(w), side[1] * Math.Cos(w) + rise[1] * Math.Sin(w), side[2] * Math.Cos(w) + rise[2] * Math.Sin(w)); var z = Norm(Mixed(P(Math.Sin(b.Yaw), 0, Math.Cos(b.Yaw)), on, k)); var y = Norm(Mixed(P(0, 1, 0), n, k)); double d = Dot(z, y); z = Norm(P(z[0] - y[0] * d, z[1] - y[1] * d, z[2] - y[2] * d)); const double S = .56;
                Basis(comb, y, z, P(b.X, b.Y - Honeying.STOOL + e, b.Z)); bee.Put(home, one, comb, M4.S(S, S, S));
            }
            table.Put(home, M4.T(M * TABLEU, TY, 0)); drum.Put(home, M4.T(M * DRUMU, DY, DRUMV)); cross.Put(home, M4.T(M * DRUMU, DY, DRUMV), M4.RY(p.Angle)); foot.Put(home, M4.T(M * DRUMU, DY, Jarv)); foot.Put(home, M4.T(M * DRUMU, DY, DRUMV - .285), M4.S(1.35, HONEYBODY, 1.35));
            // the comb: one more has been in the drum from before
            bool inside = p.St is "spin" or "tie" or "done"; if (!inside) { var c = Combed(); M4.Into(comb, M4.T(c[0], c[1], c[2]), M4.RZ(p.St == "lift" ? -M * .12 * Math.Sin(Math.PI * Part1(p.T, .95, 2.2)) : 0)); frame.Put(home, comb); Honeyed(comb, 1, p.St is "lift" or "uncap"); } M4.Into(one, M4.T(M * DRUMU, DY + INHIGH, DRUMV), M4.RY(p.Angle + Math.PI), M4.T(0, 0, INSLOT)); frame.Put(home, one); if (inside) { M4.Into(comb, M4.T(M * DRUMU, DY + INHIGH, DRUMV), M4.RY(p.Angle), M4.T(0, 0, INSLOT)); frame.Put(home, comb); Honeyed(comb, 1 - p.Level, false); }
            // wax
            if (p.St == "uncap")
            {
                double bx = M * TABLEU + blade[0], by = TY + Herds.HNMID + blade[1], bz = COMBV + blade[2]; M4.Into(one, M4.T(bx, by, bz), M4.RZ(p.Slant * .8 + (M < 0 ? Math.PI : 0))); knife.Put(home, one); if (p.Roll > .02) { double r = .0045 + .0105 * Math.Sqrt(p.Roll); roll.Put(home, one, M4.T(0, 0, r + .002), M4.RX(-p.Roll * 9), M4.S(.030, r, r)); }
                for (int k = 0; k < DRIPS; k++) { double t = dripT[k]; if (t > 2.3 || dripY[k] < -.086) continue; double s = .0042 * Ease(t / .2) * (1 - Ease((t - 1.6) / .7)); drop.In(honey).Put(home, M4.T(M * TABLEU + dripX[k], TY + Herds.HNMID + dripY[k], COMBV + .0105), M4.S(s, s * 2.1, s * .7)); }
            }
            else if (p.St is "smoke" or "lift" or "carry" or "spin" or "tie" or "done") knife.Put(home, M4.T(M * (TABLEU + .03), TY + Herds.HNTABLE + .0190, .052), M4.RY(.15 + (M < 0 ? Math.PI : 0)), M4.RX(-Math.PI / 2));
            if (fell < .45 && p.St is "uncap" or "carry") { double k = fell / .45, r = .0150; roll.Put(home, M4.T(M * TABLEU + fellAt[0] * (1 - .4 * k), TY + Herds.HNMID + fellAt[1] + (Herds.HNTABLE + .018 - Herds.HNMID - fellAt[1]) * k * k, COMBV + fellAt[2] + .012 + (.046 - fellAt[2]) * k), M4.RX(-5 * k), M4.S(.030, r, r)); } if (p.Heap > .02) { double s = Math.Sqrt(p.Heap); heap.Put(home, M4.T(M * TABLEU, TY + Herds.HNTABLE + .003, .058), M4.S(.118 * s, .046 * (.4 + .6 * s), .047 * (.5 + .5 * s))); }
            // the drum: honey flies from the comb to the wall, runs down and out into the jar
            double flow = p.Flow, jy = DY + Herds.HNFOOT; if (inside) { double pool = Ease(p.Level * 6) * (1 - Ease((p.Level - .93) / .07) * .6); if (pool > .01) drop.In(honey).Put(home, M4.T(M * DRUMU, DY + Herds.HNDEEP + .001, DRUMV), M4.S(.168 * pool, .0045, .168 * pool)); if (flow > .05) for (int k = 0; k < 18; k++) { double life = (clock * 3.1 + k * .6180339) % 1, w = p.Angle + k * 2.399963 - life * .9, r = .060 + .104 * life, s = .0034 * flow * (1 - .5 * life); drop.In(honey).Put(home, M4.T(M * DRUMU + r * Math.Cos(w), DY + .225 + .13 * Sculpt.Dice(k, 1274) - .02 * life, DRUMV - r * Math.Sin(w)), M4.RY(w), M4.S(s * 2.2, s, s)); } }
            double foot1 = jy + Herds.JAMLOW + Herds.JAMDEEP * .95 * p.Level; if (flow > .03 && p.Level < 1) { double s = .0058 * Math.Sqrt(flow); stream.In(honey).Put(home, M4.T(M * DRUMU, foot1 - .002, JARV), M4.S(s, DY + Herds.HNPIPE - foot1 + .003, s)); double n = .012 + .003 * Math.Sin(clock * 5); drop.In(honey).Put(home, M4.T(M * DRUMU, foot1, JARV), M4.S(n, .0028, n)); } else if (p.St == "spin" && p.Level > .02) { double s = .0052 * (.7 + .3 * Math.Sin(clock * 2)); drop.In(honey).Put(home, M4.T(M * DRUMU, DY + Herds.HNPIPE - .002, JARV), M4.S(s, s * 1.3, s)); }
            double lit = Math.Min(1.7, .92 / Math.Max(dye[0], Math.Max(dye[1], dye[2]))); if (p.Level > .01) fill.In(new[] { dye[0] * lit + .01, dye[1] * lit, dye[2] * lit, 1.12 }).Put(home, M4.T(M * DRUMU, jy + Herds.JAMLOW, Jarv), M4.S(Herds.JAMJAR, Herds.JAMDEEP * .95 * p.Level, Herds.JAMJAR));
            if (p.Tied > 0) { double q = p.Tied, down = .16 * (1 - Ease(q / .5)), wide = 1 + .22 * (1 - Ease((q - .35) / .4)), yaw = -M * .10; cloths[cloth].Put(home, M4.T(M * DRUMU, jy + down * .7, Jarv), M4.RY(yaw + .8 * (1 - Ease(q / .6))), M4.S(wide, 1, wide)); if (q > .55) { double g = Ease((q - .55) / .45); ribbon.In(Jamming.Ribbon(cloth)).Put(home, M4.T(M * DRUMU, jy, Jarv), M4.RY(yaw), M4.S(1 + .5 * (1 - g), 1, 1 + .5 * (1 - g))); label.Put(home, M4.T(M * DRUMU, jy, Jarv), M4.RY(yaw), M4.S(g, 1, 1)); double s = .0062 * g; drop.In(honey).Put(home, M4.T(M * DRUMU + .0485 * Math.Sin(yaw), jy + .0555, Jarv + .0485 * Math.Cos(yaw)), M4.RY(yaw), M4.S(s, s * 1.2, s * .35)); } }
            // the smoker: in both hands, else it stands by the hive
            if (p.St == "smoke") { double w = Math.Atan2(p.Ax - tip[0], .18 - tip[2]); smoker.Put(home, M4.T(tip[0], tip[1], tip[2]), M4.RY(w), M4.RX(.55), M4.S(.92, .92, .92)); } else smoker.Put(home, M4.T(M * .235, HY + .066, .225), M4.RY(-M * .7), M4.S(.92, .92, .92));
            double eve = EveNow; if (eve <= .25) return; double e1 = Math.Min(1, (eve - .25) / .35); const double LV = .36; double lu = M * .24; lamp.Put(home, M4.T(lu, .17 * 1.15, LV), M4.S(1.15, 1.15, 1.15)); flame.Put(home, M4.T(lu, .17 * 1.15, LV), M4.S(1.15, 1.15, 1.15)); Out(M * .55, .36, out double gx, out double gz); glow.On = true; glow.Meant = Watched; glow.X = gx; glow.Y = y0 + .72; glow.Z = gz; glow.Alpha = 0; glow.Power = 2.1 * e1; Out(lu, LV, out double ax, out double az); halo.On = true; halo.X = ax; halo.Y = y0 + .13; halo.Z = az; halo.Size = .6; halo.Alpha = .42 * e1; halo.Power = .9 * e1; halo.Far = 1.6;
        }
        static void Basis(double[] r, double[] y, double[] z, double[] at) { var x = P(y[1] * z[2] - y[2] * z[1], y[2] * z[0] - y[0] * z[2], y[0] * z[1] - y[1] * z[0]); r[0] = x[0]; r[1] = x[1]; r[2] = x[2]; r[3] = 0; r[4] = y[0]; r[5] = y[1]; r[6] = y[2]; r[7] = 0; r[8] = z[0]; r[9] = z[1]; r[10] = z[2]; r[11] = 0; r[12] = at[0]; r[13] = at[1]; r[14] = at[2]; r[15] = 1; }
        // the smoke, for Runtime (Draws.Puffs): in the world, how big, which part of its life, how thick, its number; out of the pipe of the smoker to where the finger is, then it drifts
        public void Fumes(Action<double, double, double, double, double, double, int> draw)
        {
            if (!On || Play.St is "uncap" or "carry" or "spin" or "tie" or "done") return; var p = Play; var w = Norm(P(p.Ax - tip[0], 0, .18 - tip[2])); var mouth = P(tip[0] + w[0] * .037, tip[1] + .060, tip[2] + w[2] * .037); for (int k = 0; k < p.Puffs.Length; k++) { var q = p.Puffs[k]; if (q.T >= Honeying.LASTS) continue; double e = Ease(q.T / .32), part = q.T / Honeying.LASTS; var at = Mixed(mouth, P(q.X, HY + q.Y, .245), e); Out(at[0], at[2], out double x, out double z); draw(x, y0 + at[1], z, .016 + (Honeying.Girth(q.T) * .70 - .016) * e, part, .72 * Math.Min(1, q.T * 9) * (1 - part), k); }
        }
        // the jar of glass: where it stands, in the frame
        double Forward => Play.St == "tie" ? .085 * Ease(Play.T / .45) : Play.St == "done" ? .085 : 0; double Jarv => JARV + Forward;      // a full jar is drawn out from under the pipe
        public void Jar(out double u, out double y, out double v) { u = M * DRUMU; y = DY + Herds.HNFOOT; v = Jarv; }

        // ---- hands
        Grips.At Own(Actor a, double[] p) { Out(p[0], p[2], out double wx, out double wz); double wy = y0 + p[1]; Folk.Drawn(a.F, out double px, out double py, out double pz); double s = Math.Sin(a.Rot), c = Math.Cos(a.Rot), dx = wx - px, dz = wz - pz, up = wy - py, on = dx * s + dz * c, cl = Math.Cos(a.F.RotX), sl = Math.Sin(a.F.RotX); return new Grips.At(dx * c - dz * s, up * cl + on * sl, on * cl - up * sl); }
        public void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left1)
        {
            right = left1 = null; var a = Of(f); if (a == null || Play == null || glad > 0) return; double T = Play.T; double[] near = null, far = null;      // near: the hand on the side of the hive
            switch (Play.St)
            {
                case "smoke": double w = Math.Atan2(Play.Ax - tip[0], .18 - tip[2]), s = Math.Sin(w), c = Math.Cos(w); double[] At(double x, double y, double z) => P(tip[0] + x * c + z * s, tip[1] + y, tip[2] + z * c - x * s); right = Own(a, At(-.030, -.030, -.030)); left1 = Own(a, At(.030, -.020, -.035)); return;
                case "lift":
                    if (T > .15 && T < 2.1) { double l = Leans; near = P(M * (-.178 + .350 * Math.Cos(l)), HY + Honeying.STOOL + .350 * Math.Sin(l), -.03); } if (T > 1.0 && T < 2.3) { var k = Combed(); far = P(k[0] + M * .140, k[1] + .088, k[2]); if (T > 1.5) near = P(k[0] - M * .140, k[1] + .088, k[2]); } break;
                case "uncap": if (hold <= 0) return; double sl = Play.Slant * .8 + (M < 0 ? Math.PI : 0); var grip = P(M * TABLEU + blade[0] + .112 * Math.Cos(sl), TY + Herds.HNMID + blade[1] + .112 * Math.Sin(sl), COMBV + blade[2] + .022); if (M > 0) left1 = Own(a, grip); else right = Own(a, grip); return;
                case "carry": if (T > .60 && T < 2.0) { var k = Combed(); double up = .010 + .080 * Part1(T, 1.50, 1.75); near = P(k[0] - M * .142, k[1] + up, k[2]); far = P(k[0] + M * .142, k[1] + up, k[2]); } break;
                case "spin": far = Knob(); far[1] -= .004; near = P(M * (DRUMU - .140), DY + .380, DRUMV - .112); break; default: return;
            }
            // whoever looks to the front has the right hand on the smaller u
            bool rightNear = M > 0; if (near != null) { if (rightNear) right = Own(a, near); else left1 = Own(a, near); } if (far != null) { if (rightNear) left1 = Own(a, far); else right = Own(a, far); }
        }
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) { if (Of(f) == null || Play == null) return; stance = Figure.Stance.Stand; hands = glad > 0 ? Figure.Hands.Up : Figure.Hands.Down; }
        public string Says(Folk.Person f) => Of(f) == null ? null : "собирает мёд вместе с вами";

        // ---- what one looks at: the hive, the comb on the table, the drum, the jar; from the front, a little from the other side of whoever works there; how steeply
        public const int SIGHTS = 4; public void Look(int k, out double x, out double y, out double z, out double turn) { double u = k == 0 ? M * .05 : k == 1 ? M * TABLEU : M * DRUMU, v = k == 0 ? .02 : k == 1 ? .01 : k == 2 ? .03 : JARV + .070; Out(u, v, out x, out z); y = y0 + (k == 0 ? .36 : k == 1 ? .300 : k == 2 ? .270 : .066); turn = dir; }
        public double Side(int k) => k == 1 ? -M * .24 : k == 2 ? M * .10 : k == 3 ? M * .12 : -M * .10; public double Tilt(int k) => k == 0 ? .34 : k == 1 ? .30 : k == 2 ? .66 : .34;
    }
}
