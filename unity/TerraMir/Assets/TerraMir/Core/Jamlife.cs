// Step U1265: cooking jam beside a house (rules: Core/Jamming, models: Core/Jamware, Runtime/JamPanel and JamView). A copper pan stands over a fire, on its left the basket with the berries, on its right a table with the jars. The neighbour
// tips the berries in, strews the sugar, goes round with the spoon after the player's finger, takes off the foam, pours the jam into the jars. In the evening a lantern stands by and the fire lights the faces.
// The frame is the yard's (Core/Gathering): u to the right, v away from the house toward whoever looks at it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Jamlife : Gathering
    {
        public const double PANV = 1.50, STUMPU = -.52, STUMPV = 1.42, TABLEU = .60, TABLEV = 1.42, BACK = 1.10, JARV = 1.485, HIGHER = .085; const int FAR = 14; const double NEAR = 15;      // as far as a house may be from where the player looks; else a lawn is taken
        public static readonly double[] JARU = { .52, .64, .76 }; const double BOWLU = .41, BOWLV = 1.365, SAUCERU = .385, SAUCERV = 1.505;
        public Jamming Play { get; private set; } public bool Watched; public readonly double[] Home = new double[16]; public Action<double, double, double, double, double, double, bool> Flat; public Action<Jamming> Finished;      // Home: the yard's frame in the world; the jars are done
        readonly Part hearth, ember, pan, table, stump, spoon, ladle, saucer, bowl, scoop, heap, stream, fill, ribbon, label, berries, basket, foam, bubble, lamp, flame; readonly Part[] cloths = new Part[Jamming.CLOTHS]; readonly Light glow, fire, halo;
        double step, clock1, steady, stirred, swish, drips, glad; readonly double[] tool = new double[3], toolUp = { 0, 1, 0 }; double scoopT = 9, filled; int pouring = -1;

        protected override string Hook => "jam"; public override string Title => "Сварить варенье";
        public Jamlife(LandShape land, Lands lands, Construction sites, Folk folk) : base(land, lands, sites, folk, 1265)
        {
            hearth = NewPart("own_jm_hearth", 1, true); ember = NewTinted("own_jm_ember", 1, false); pan = NewPart("own_jm_pan", 1, true); table = NewPart("own_jm_table", 1, true); stump = NewPart("own_jm_stump", 1, true); spoon = NewPart("own_jm_spoon", 1, true); ladle = NewPart("own_jm_ladle", 1, true); saucer = NewPart("own_jm_saucer", 1, true); bowl = NewPart("own_jm_bowl", 1, true); scoop = NewPart("own_jm_scoop", 1, true); heap = NewTinted("own_jm_heap", 1, false); stream = NewTinted("own_jm_stream", 2, false); fill = NewTinted("own_jm_fill", Jamming.JARS, true); ribbon = NewTinted("own_jm_ribbon", Jamming.JARS, false); label = NewPart("own_jm_label", Jamming.JARS, false);
            berries = NewTinted("own_bp_berry", Jamming.BERRIES + Jamming.JARS + 2, true); basket = NewPart("own_bp_basket", 1, true); foam = NewTinted("own_jm_foam", Jamming.MOST + 14, false); bubble = NewTinted("own_jm_bubble", Jamming.BUBBLES, false); lamp = NewPart("own_stl_lamp", 1, true); flame = NewPart("rs_wm_core", 1, false, 0xffd27a); for (int k = 0; k < cloths.Length; k++) cloths[k] = NewPart("own_jm_cloth" + k, Jamming.JARS, true);
            glow = NewLight(0xffa850, false); glow.Far = 2.4; glow.Walks = true; fire = NewLight(0xff9a3c, false); halo = NewLight(0xffb45a, false); X = Z = -1e3;
        }
        public bool On => St == "on"; public double Turn => dir; public int CellI { get; private set; } public int CellJ { get; private set; } public override bool Takes(int c) => On && c >= 0 && (c == C || c == left);

        // ---- where: beside the gatherer's hut, beside a house; else a lawn near by
        bool Place1(double x, double z, out int i, out int j, out int side)
        {
            i = j = side = -1; double best = NEAR; if (!Yard1(x, z, ref best, ref i, ref j, ref side)) { side = 0; if (Clearing(x, z, FAR, out i, out j)) return true; best = 1e9; side = -1; return Yard1(x, z, ref best, ref i, ref j, ref side); } return true;
        }
        bool Yard1(double x, double z, ref double best, ref int i, ref int j, ref int side)
        {
            foreach (var b in sites.List) { if (!b.Done || b.Ruin || b.T != "house" && b.T != "gather" && b.T != "hall" || lands.Hidden(land.Idx(b.I, b.J))) continue; double d = Hyp(b.I + 1 - x, b.J + 1 - z) - (b.T == "gather" ? 6 : 0); if (d >= best) continue; int s = Flank(b, out double worse); if (s < 0 || (d += worse) >= best) continue; best = d; i = b.I; j = b.J; side = s; }
            return i >= 0;
        }
        // how far one sees toward the pan and toward the table: x, y, z from, the way, how far; null: everywhere
        public Func<double, double, double, double, double, double, double, double> Sees; bool quick;
        protected override double Blind(int i, int j, int side, int high)
        {
            if (Sees == null || quick || On) return 0; Settle(i, j, side, high, false, 0); double si = Math.Sin(dir), co = Math.Cos(dir), free = 1; foreach (var (k, up, far) in new[] { (0, .78, 1.10), (1, .34, 1.00) }) { Look(k, out double x, out double y, out double z, out _); double f = double.NegativeInfinity; foreach (double a in new[] { 0, .2, -.2 }) f = Math.Max(f, Sees(x, y + .05, z, Math.Sin(dir + a) * Math.Cos(up), Math.Sin(up), Math.Cos(dir + a) * Math.Cos(up), far) / far); free = Math.Min(free, f); }
            C = left = -1; X = Z = -1e3; return free > .97 ? 0 : 8 + 24 * (1 - Math.Max(0, free));
        }
        bool any; double asks1 = -1e9; public bool Calls { get { if (clock1 - asks1 > 4 || clock1 < asks1) { asks1 = clock1; quick = true; any = Place1(land.W / 2, 20, out _, out _, out _); quick = false; } return any; } }

        // the player comes; the neighbour is there at once
        public bool Start(double x, double z, int kind)
        {
            bool fresh = !On; Folk.Person who = On && Actors.Count > 0 ? Actors[0].F : null; if (!On) { if (!Place1(x, z, out int i, out int j, out int side)) return false; CellI = i; CellJ = j; Settle(i, j, side, land.Heights[side == 0 ? land.Idx(i, j + 2) : land.Idx(i, j)], false, 0); St = "on"; if (side == 0 && land.Bld[land.Idx(i, j)] == 0) Gy = y0; }
            if (who == null) { who = Somebody(null); if (who == null) { St = "off"; C = left = -1; return false; } who.Path = null; who.State = "idle"; who.Next = "idle"; who.Wait = 99; who.Hw = true; Actors.Add(new Actor { F = who }); } var a = Actors[0]; a.St = "here"; a.T = 0; a.U = -.36; a.V = BACK; a.Rot = .5 + dir; Stand(a);
            Play = new Jamming(kind, () => Rand() * .9999) { Splash = Splashes, Scooped = s => Hiss(5200, 2600, .22, .010, 1), Climbs = () => { Hiss(1800, 500, .7, .020, .7); Beep(220, .3, .02, "triangle", 140); }, Filled = k => { Press(Sound.Feel.Cell); Beep(880, .25, .018, "sine", 1180); }, Covered = (k, c) => { Press(Sound.Feel.Tap); Hiss(900, 400, .12, .012, 1); Beep(523 * Math.Pow(1.26, k), .22, .018, "triangle"); }, Ready = Done1, Pops = big => { if (Rand() < (big ? .8 : .35)) Beep((big ? 150 : 230) + 90 * Rand(), .05, .010, "sine", big ? 300 : 420); } }; land.Kept = new[] { X, Z, 4.0 }; if (fresh) Aside(0, 1.7, 1.3); scoopT = 9; stirred = filled = glad = 0; pouring = -1; Rest(tool, toolUp); return true;
        }
        void Splashes(double x) { Beep(340 + 260 * Rand(), .06, .012, "sine", 180); if (Rand() < .3) Hiss(1400, 700, .05, .006, 1); }
        void Done1() { double[] f = { 523, 659, 784, 1047 }; for (int k = 0; k < 4; k++) Beep(f[k], .22, .018, "triangle", 0, k * .11); glad = 1.6; Finished?.Invoke(Play); }
        // other berries, as long as they are in the basket
        public bool Change(int kind) { if (!On || Play.St != "pour" || Play.Poured) return false; var old = Play; Play = new Jamming(kind, () => Rand() * .9999) { Splash = old.Splash, Scooped = old.Scooped, Climbs = old.Climbs, Filled = old.Filled, Covered = old.Covered, Ready = old.Ready, Pops = old.Pops }; return true; }
        public void Stop() { if (!On) return; land.Kept = null; foreach (var a in Actors) { a.F.RotX = 0; Frees(a, .3, 1.4); } Actors.Clear(); St = "off"; C = left = -1; X = Z = -1e3; Play = null; Hide(); glow.On = fire.On = halo.On = false; }

        // ---- what the player does
        public bool Tip() { if (!On || !Play.Pour()) return false; Hiss(700, 300, .3, .012, .8); return true; }
        public bool Strew() { if (!On || !Play.Scoop()) return false; scoopT = 0; Beep(300, .08, .012, "triangle", 220); return true; }
        public bool Skim(int k) { if (!On || !Play.Skim(k)) return false; Hiss(2400, 1500, .12, .010, 1); Beep(784, .12, .014, "triangle", 988); return true; }
        public double Surface => JAMFLOOR1 + .012 + .050 * Play.Level; const double JAMFLOOR1 = Herds.JAMFLOOR;
        void At1(double u, double y, double v, out double wx, out double wy, out double wz) { Out(u, v, out wx, out wz); wy = y0 + y; }
        // where in the world it lies: a place in the pan (1: as wide as it is), the basket, the bowl, a jar
        public void Panpoint(double x, double z, out double wx, out double wy, out double wz) => At1(x * Herds.JAMPAN, Surface, PANV + z * Herds.JAMPAN, out wx, out wy, out wz);
        public void Spot(string what, int k, out double wx, out double wy, out double wz) { if (what == "basket") At1(STUMPU, .24, STUMPV, out wx, out wy, out wz); else if (what == "bowl") At1(BOWLU, Herds.JAMBOARD + .05, BOWLV, out wx, out wy, out wz); else At1(JARU[k], Herds.JAMBOARD + .05, JARV, out wx, out wy, out wz); }
        // what the finger on the screen means in the pan: the way of sight meets the jam there
        public void Inpan(double wx, double wy, double wz, double dx, double dy, double dz, out double x, out double z)
        {
            double t = dy < -1e-4 ? (y0 + Surface - wy) / dy : 0, px = wx + dx * t, pz = wz + dz * t; Out(0, PANV, out double ox, out double oz); double co = Math.Cos(dir), si = Math.Sin(dir), ex = px - ox, ez = pz - oz; x = (ex * co - ez * si) / Herds.JAMPAN; z = (ex * si + ez * co) / Herds.JAMPAN;
        }

        public override void Update(double dt, double t)
        {
            Hide(); clock += dt; clock1 += dt; step = dt; glow.On = fire.On = halo.On = false; if (St == "off") return; if (Actors.Count == 0 || !Stays(Actors[0])) { Stop(); return; }
            string was = Play.St; scoopT += dt; glad = Math.Max(0, glad - dt); Play.Update(dt); if (!On) return; if (was != Play.St) steady = 0; steady += dt; var a = Actors[0]; a.T += dt; Works(a, dt); Sounds1(dt); Stand(a, glad > 0 ? Hop(a) : 0); Draws1(t);
        }
        void Sounds1(double dt)
        {
            if (Play.St == "cook") { stirred += dt * Play.Stirs; if (stirred > .42) { stirred = 0; Hiss(620 + 200 * Rand(), 380, .16, .006 + .006 * Play.Stirs, .7); } }
            if (Play.St == "fill" && Play.Pours >= 0) { filled -= dt; if (filled <= 0) { filled = .085; double l = Play.Jars[Play.Pours]; Beep(260 + 420 * l * l + 30 * Rand(), .07, .010, "sine", 300 + 460 * l * l); } }
            if ((swish -= dt) <= 0) { swish = .5 + .9 * Rand(); Hiss(1900 + 900 * Rand(), 900, .04, .004, 1.4); }      // the fire
        }
        // the neighbour goes where the work is
        void Works(Actor a, double dt)
        {
            double u = 0, v = BACK, look = 0; switch (Play.St)
            {
                case "pour": u = Play.Poured && Play.T < 2.2 ? -.30 : -.40; look = Play.Poured ? .45 : .15; break; case "sugar": u = .12; look = scoopT < .8 ? .05 : .30; break; case "cook": case "drop": u = -.045; look = .10; break;
                case "fill": u = Play.Pours >= 0 ? JARU[Play.Pours] - .17 : .30; look = Play.Pours >= 0 ? .25 : 0; break; default: u = .36; look = glad > 0 ? 0 : .30; break;
            }
            if (Go(a, u, v, dt, .7)) Turned(a, look, dt, 6); double lean = Play.St == "cook" ? .10 + .05 * Play.Stirs : Play.St == "fill" && Play.Pours >= 0 ? .10 : 0; if (Reduced) lean *= .5; a.F.RotX += (lean - a.F.RotX) * Math.Min(1, dt * 6);
        }

        // ---- what one sees
        static double Ease(double k) { k = Math.Max(0, Math.Min(1, k)); return k * k * (3 - 2 * k); }
        static double[] P(double x, double y, double z) => new[] { x, y, z };
        static double[] Between(double[] a, double[] b, double k) => P(a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k);
        // the basket: on its stump, lifted over the pan and tipped there
        void Basketed(out double[] at, out double tilt)
        {
            double k = 0; tilt = 0; if (Play.St == "pour" && Play.Poured) { double t = Play.T; k = Ease(t / .45) * (1 - Ease((t - 1.9) / .5)); tilt = -1.9 * Ease((t - .25) / .5) * (1 - Ease((t - 1.75) / .35)); } at = Between(P(STUMPU, .146, STUMPV), P(-.225, .380, PANV - .105), k); at[1] += .05 * Math.Sin(Math.PI * k);
        }
        // the spoon lies on the table, or goes round in the pan; where its bowl is and which way its handle points
        static void Rest(double[] o, double[] up) { o[0] = .485; o[1] = Herds.JAMBOARD + .010; o[2] = 1.318; up[0] = 1; up[1] = .004; up[2] = 0; }
        void Spooned(double dt)
        {
            double[] o = new double[3], up = new double[3]; if (Play.St == "cook" && steady > .1) { o[0] = Play.Sx * Herds.JAMPAN; o[1] = Surface - .012; o[2] = PANV + Play.Sz * Herds.JAMPAN; double hx = .105 + .25 * o[0] - o[0], hz = BACK + .205 - o[2]; up = Sculpt.Unit(P(hx, .335 - o[1], hz)); grip = Math.Sqrt(hx * hx + (.335 - o[1]) * (.335 - o[1]) + hz * hz); }
            else if (Play.St == "drop") { o[0] = .03; o[1] = .345; o[2] = PANV - .06; up = Sculpt.Unit(P(.16, .07, -.13)); grip = .15; }
            else Rest(o, up); double k = 1 - Math.Exp(-dt * (Play.St == "cook" && steady > .7 ? 60 : 7)); for (int q = 0; q < 3; q++) { tool[q] += (o[q] - tool[q]) * k; toolUp[q] += (up[q] - toolUp[q]) * k; }
        }
        // the ladle: on the table, in the pan, over a jar
        void Ladled(out double[] o, out double turn, out double tip)
        {
            turn = Math.PI; tip = 0; if (Play.St == "fill" && Play.Pours >= 0) { o = P(JARU[Play.Pours] + .034, Herds.JAMBOARD + .146, JARV - .012); tip = .62; turn = 0; } else if (Play.St == "fill") { o = P(.085, Surface + .004, PANV + .02); turn = -.5; } else { o = P(.815, Herds.JAMBOARD + .0205, 1.374); turn = Math.PI / 2; }
        }
        double grip = .2; double[] ladleAt; double ladleTurn, ladleTip;
        static double[] Upward(double[] up, double[] o)
        {
            var y = Sculpt.Unit(up); var x = Math.Abs(y[0]) < .9 ? Sculpt.Unit(Cross1(y, P(0, 0, 1))) : Sculpt.Unit(Cross1(y, P(0, 1, 0))); var z = Cross1(x, y); return new[] { x[0], x[1], x[2], 0, y[0], y[1], y[2], 0, z[0], z[1], z[2], 0, o[0], o[1], o[2], 1 };
        }
        static double[] Cross1(double[] a, double[] b) => P(a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]);

        void Draws1(double t)
        {
            Out(1, 1, out double rx, out double rz); Out(0, 1, out double ox, out double oz); Out(.06, 1.44, out double fx, out double fz); Flat?.Invoke(fx, fz, rx - ox, rz - oz, .86, .42, false); Out(0, 0, out double hx, out double hz); M4.Into(Home, M4.T(hx, y0, hz), M4.RY(dir));
            double hot = Play.St == "pour" ? .45 : Play.St is "fill" or "cloth" or "done" ? .35 : 1, beat = Reduced ? 0 : .10 * Math.Sin(clock * 7.3) + .06 * Math.Sin(clock * 11.9); hearth.Put(Home, M4.T(0, 0, PANV)); ember.In(new[] { 1 + .3 * beat, 1 + .3 * beat, 1 + .3 * beat, 1.35 + .35 * hot }).Put(Home, M4.T(0, 0, PANV)); pan.Put(Home, M4.T(0, 0, PANV)); table.Put(Home, M4.T(TABLEU, 0, TABLEV)); stump.Put(Home, M4.T(STUMPU, 0, STUMPV), M4.RY(.6));
            saucer.Put(Home, M4.T(SAUCERU, Herds.JAMBOARD, SAUCERV)); bowl.Put(Home, M4.T(BOWLU, Herds.JAMBOARD, BOWLV)); Basketed(out var at, out double tilt); double pr = Herds.JAMPAN, top = Surface; basket.Put(Home, M4.T(at[0], at[1], at[2]), M4.RZ(tilt), M4.RY(.5));
            // the berries: in the basket, on their way, in the jam
            foreach (var b in Play.All)
            {
                double r = Play.Girth(b) * pr, x, y, z; var dye = Play.Dye(b); if (b.St == 0 || b.St == 1 && b.T < b.Wait) { Berrying.Lies(b.Nth, Herds.PICKRIM * .93, .0205, out double lx, out double ly, out double lz); double ct = Math.Cos(tilt), st = Math.Sin(tilt), c5 = Math.Cos(.5), s5 = Math.Sin(.5), qx = lx * c5 + lz * s5, qz = lz * c5 - lx * s5; ly += .010; x = at[0] + qx * ct - ly * st; y = at[1] + qx * st + ly * ct; z = at[2] + qz; r = .0205; }
                else if (b.St == 1) { double k = (b.T - b.Wait) / Jamming.FALLS; double ex = b.Fx * pr, ez = PANV + b.Fz * pr, ey = Math.Max(top, JAMFLOOR1 + r * .9); x = at[0] + .105 + (ex - at[0] - .105) * k; z = at[2] + .5 * b.Fz * pr * (1 - k) * .4 + (ez - at[2]) * k; y = .395 + .05 * Math.Sin(Math.PI * Math.Min(1, k * 1.3)) * (1 - k) + (ey - .395) * k * k; }
                else { double bob = Reduced ? 0 : .0022 * Math.Sin(clock * 3.1 + b.Nth * 1.9) * Play.Juice; x = b.X * pr; z = PANV + b.Z * pr; y = Math.Max(top - r * (.25 + .35 * Play.Done), JAMFLOOR1 + r * .92) + bob; double near = Math.Exp(-Math.Pow(b.T / .12, 2)); y += .006 * near; }
                berries.In(dye).Put(Home, M4.T(x, y, z), M4.RY(b.Nth * 1.7 + Play.Angle), M4.RX(.6 * Math.Sin(b.Nth * 2.3)), M4.S(r, r * (1 - .10 * Play.Done), r)); if (b.St == 2) b.T += step;
            }
            // the sugar: in the scoop, in the air, on the berries
            double sk = scoopT < .80 ? Ease(scoopT / .28) * (1 - Ease((scoopT - .55) / .25)) : 0, pour = scoopT < .80 ? Ease((scoopT - .22) / .12) * (1 - Ease((scoopT - .52) / .1)) : 0; var sc = Between(P(BOWLU, Herds.JAMBOARD + .068, BOWLV), P(.115, .375, PANV - .10), sk); scoop.Put(Home, M4.T(sc[0], sc[1], sc[2]), M4.RY(-Math.PI / 2 * sk + .6 * (1 - sk)), M4.RX(.95 * pour - .30 * (1 - sk)));
            double[] white = { .93, .91, .87 }; if (pour > .05) stream.In(white).Put(Home, M4.T(sc[0] - .030, top + .010, sc[2]), M4.S(.0085 * pour, sc[1] - top - .014, .0085 * pour)); if (Play.Sugar > .01) { double s = Math.Sqrt(Play.Sugar); heap.In(white).Put(Home, M4.T(.010, Math.Max(top, JAMFLOOR1 + .020) + .006 - .012 * (1 - s), PANV - .050), M4.RY(.4 + Play.Angle * .6), M4.S(.128 * s, .082 * Play.Sugar + .010, .122 * s)); }
            // foam and bubbles
            var froth = Play.Foamy; foreach (var f in Play.Foams)
            {
                double s = f.Size * pr, x = f.X * pr, y = top + .0012, z = PANV + f.Z * pr, flat = .55; if (f.St > 0) { double a = f.Nth * 2.4, far = f.Nth == 0 ? 0 : .020, k = f.St == 2 ? 1 : Ease(f.T / Jamming.LIFTS), up = f.St == 2 ? 0 : .10 * Math.Sin(Math.PI * k); double ex = SAUCERU + far * Math.Cos(a), ez = SAUCERV + far * Math.Sin(a), ey = Herds.JAMBOARD + .008 + .0042 * (f.Nth / 3); x += (ex - x) * k; y += (ey - y) * k + up; z += (ez - z) * k; s *= 1 - .40 * k; } foam.In(froth).Put(Home, M4.T(x, y, z), M4.RY(f.Turn), M4.S(s, s * flat, s));
            }
            double ring = Ease(Play.Rise); if (ring > .05) for (int k = 0; k < 14; k++) { double a = 2 * Math.PI * (k + .5 * (k % 2)) / 14 + Play.Angle * .3, s = pr * ring * (.17 + .05 * Math.Sin(k * 2.3 + clock * 2)); foam.In(froth).Put(Home, M4.T(pr * .86 * Math.Cos(a), top + .001, PANV + pr * .86 * Math.Sin(a)), M4.RY(k * 1.9), M4.S(s, s * .6, s)); }
            var jam = Play.Jam; foreach (var q in Play.Bubbles) { if (q.Life <= 0) continue; double k = q.T / q.Life, s = pr * q.Size * Ease(k * 1.6) * (1 + .25 * Ease((k - .85) / .15)); bubble.In(new[] { jam[0] * 1.25 + .03, jam[1] * 1.25 + .012, jam[2] * 1.25 + .012 }).Put(Home, M4.T(q.X * pr, top, PANV + q.Z * pr), M4.S(s, s * (1 - .5 * Ease((k - .85) / .15)), s)); }
            // spoon, ladle, jars
            Spooned(step); spoon.Put(Home, Upward(toolUp, tool)); if (Play.St == "drop") { double k = Math.Min(1, Play.T / 1.1), y = tool[1] - .012 - .020 * Ease(k), s = .0105 * Math.Min(1, .3 + k); berries.In(jam).Put(Home, M4.T(tool[0], y, tool[2] + .006), M4.S(s, s * (1.1 + .6 * k), s)); }
            Ladled(out var lo, out double lt, out double lp); double lk = 1 - Math.Exp(-step * 9); if (ladleAt == null || steady > 1e9) { ladleAt = lo; ladleTurn = lt; ladleTip = lp; } ladleAt = Between(ladleAt, lo, lk); ladleTurn += Wrap(lt - ladleTurn) * lk; ladleTip += (lp - ladleTip) * lk; bool lies = Play.St != "fill"; ladle.Put(Home, M4.T(ladleAt[0], ladleAt[1], ladleAt[2]), M4.RY(ladleTurn), M4.RZ(ladleTip), M4.RX(lies ? -.70 * (1 - Math.Min(1, Hyp(ladleAt[0] - lo[0], ladleAt[2] - lo[2]) * 6)) : 0));
            if (Play.St == "fill" && Play.Pours >= 0 && Hyp(ladleAt[0] - lo[0], ladleAt[2] - lo[2]) < .03) { double foot = Herds.JAMBOARD + Herds.JAMLOW + Herds.JAMDEEP * Play.Jars[Play.Pours], high = ladleAt[1] - .002 - foot; stream.In(new[] { jam[0] * 1.2, jam[1] * 1.2, jam[2] * 1.2 }).Put(Home, M4.T(JARU[Play.Pours], foot - .002, JARV), M4.S(.0072, high + .004, .0072)); }
            for (int k = 0; k < Jamming.JARS; k++)
            {
                double l = Play.Jars[k]; if (l > .01) fill.In(new[] { jam[0] * 1.7 + .015, jam[1] * 1.7, jam[2] * 1.7, 1.25 }).Put(Home, M4.T(JARU[k], Herds.JAMBOARD + Herds.JAMLOW, JARV), M4.S(Herds.JAMJAR, Herds.JAMDEEP * .95 * l, Herds.JAMJAR)); int c = Play.Cloths[k]; if (c < 0) continue; double q = Play.Tied[k], drop = .16 * (1 - Ease(q / .5)), wide = 1 + .22 * (1 - Ease((q - .35) / .4)), yaw = .12 * (k - 1); cloths[c].Put(Home, M4.T(JARU[k], Herds.JAMBOARD + drop, JARV), M4.RY(yaw + .8 * (1 - Ease(q / .6))), M4.S(wide, 1, wide));
                if (q > .55) { double g = Ease((q - .55) / .45); ribbon.In(Jamming.Ribbon(c)).Put(Home, M4.T(JARU[k], Herds.JAMBOARD, JARV), M4.RY(yaw), M4.S(1 + .5 * (1 - g), 1, 1 + .5 * (1 - g))); label.Put(Home, M4.T(JARU[k], Herds.JAMBOARD, JARV), M4.RY(yaw), M4.S(g, 1, 1)); double br = .0082 * g, wx = JARU[k] + .0485 * Math.Sin(yaw), wz = JARV + .0485 * Math.Cos(yaw); berries.In(Play.Fresh).Put(Home, M4.T(wx, Herds.JAMBOARD + .0560, wz), M4.RY(yaw), M4.S(br, br, br * .35)); }
            }
            // light: the fire, and in the evening a lantern
            double eve = EveNow, e1 = SStep(.2, .6, eve); At1(0, .07, PANV + .10, out double ax, out double ay, out double az); fire.On = true; fire.X = ax; fire.Y = ay; fire.Z = az; fire.Size = .60; fire.Alpha = (.20 + .40 * e1) * (.6 + .4 * hot) * (1 + beat); fire.Power = .5 * e1 + .1; fire.Far = 1.3; if (e1 <= 0) return;
            lamp.Put(Home, M4.T(.985, .17 * 1.1, 1.62), M4.S(1.1, 1.1, 1.1)); flame.Put(Home, M4.T(.985, .17 * 1.1, 1.62), M4.S(1.1, 1.1, 1.1)); At1(.16, .52, 1.80, out double gx, out double gy, out double gz); glow.On = true; glow.Meant = Watched; glow.X = gx; glow.Y = gy; glow.Z = gz; glow.Alpha = 0; glow.Power = 1.9 * e1 * (1 + .25 * beat); At1(.985, .12, 1.62, out double bx, out double by, out double bz); halo.On = true; halo.X = bx; halo.Y = by; halo.Z = bz; halo.Size = .5; halo.Alpha = .46 * e1; halo.Power = .7 * e1; halo.Far = 1.4;
        }
        // steam over the pan: how much, 0 … 1; and the fire under it
        public double Steam => !On ? 0 : Play.St is "cook" or "drop" ? Math.Min(1, Play.Juice * 1.1) : Play.St == "fill" ? .45 : 0; public double Fire => !On ? 0 : Play.St == "pour" ? .55 : Play.St is "fill" or "cloth" or "done" ? .40 : 1;
        public void Middle1(out double wx, out double wy, out double wz) => At1(0, 0, PANV, out wx, out wy, out wz);

        // ---- hands
        Grips.At Own(Actor a, double x, double y, double z) { At1(x, y, z, out double wx, out double wy, out double wz); Folk.Drawn(a.F, out double px, out double py, out double pz); double s = Math.Sin(a.Rot), c = Math.Cos(a.Rot), dx = wx - px, dz = wz - pz, up = wy - py, on = dx * s + dz * c, cl = Math.Cos(a.F.RotX), sl = Math.Sin(a.F.RotX); return new Grips.At(dx * c - dz * s, up * cl + on * sl, on * cl - up * sl); }
        public void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left1)
        {
            right = left1 = null; var a = Of(f); if (a == null || Play == null) return; switch (Play.St)
            {
                case "pour": if (!Play.Poured || Play.T > 2.3) return; Basketed(out var at, out double tilt); { double ct = Math.Cos(tilt), st = Math.Sin(tilt); Grips.At Held(double lx, double ly, double lz) => Own(a, at[0] + lx * ct - ly * st, at[1] + lx * st + ly * ct, at[2] + lz); double k = Ease(-tilt / 1.2); right = Held(-.100, .085 - .07 * k, -.050 - .02 * k); left1 = Held(.085 - .185 * k, .085 + .015 * k, -.060); } return;
                case "sugar": if (scoopT >= .80) return; double sk = Ease(scoopT / .28) * (1 - Ease((scoopT - .55) / .25)); var sc = Between(P(BOWLU, Herds.JAMBOARD + .068, BOWLV), P(.115, .375, PANV - .10), sk); left1 = Own(a, sc[0] + .065 * sk, sc[1] + .006, sc[2] - .065 * (1 - sk)); return;
                case "cook": case "drop": if (steady < .35) return; { double g1 = Math.Min(.38, grip + .030), g2 = Math.Min(.32, grip - .038); left1 = Own(a, tool[0] + toolUp[0] * g1, tool[1] + toolUp[1] * g1, tool[2] + toolUp[2] * g1); right = Own(a, tool[0] + toolUp[0] * g2, tool[1] + toolUp[1] * g2, tool[2] + toolUp[2] * g2); } return;
                case "fill": if (ladleAt == null) return; double s1 = Math.Sin(ladleTurn), c1 = Math.Cos(ladleTurn), lx = -.092 * Math.Sin(ladleTip), ly = .092 * Math.Cos(ladleTip), lz = -.120; left1 = Own(a, ladleAt[0] + lx * c1 + lz * s1, ladleAt[1] + ly, ladleAt[2] + lz * c1 - lx * s1); return;
            }
        }
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) { if (Of(f) == null) return; stance = Figure.Stance.Stand; hands = glad > 0 ? Figure.Hands.Up : Figure.Hands.Down; }
        public string Says(Folk.Person f) => Of(f) == null ? null : "варит варенье вместе с вами";
        // what one looks at: 0 the pan, 1 the table, else all of it
        public void Look(int k, out double x, out double y, out double z, out double turn) { if (k == 0) At1(0, .262, 1.46, out x, out y, out z); else if (k == 1) At1(.56, .250, 1.44, out x, out y, out z); else At1(.05, .225, 1.42, out x, out y, out z); turn = dir; }
    }
}
