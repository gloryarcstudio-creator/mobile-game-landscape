// Step U956: what grows low in the warm lands. The jungle had the lawn of the first valley with its clover and daisies, and the sands were bare but for marram grass. Now ferns, monsteras with their
// slit leaves, pink caladiums and heliconias with red bracts stand between the jungle's trees and round their feet, and on the sands agaves, prickly pears and barrel cacti. They are drawn with the
// lawn (Core/Lawn asks Fill for each cell, Runtime/LawnView lays the models), so they go where something is built and lie down under a cloth. Nobody walks through what has thorns (Thorny).
// Everything follows from the cell alone. A model is in the island's own units, stands at 0, 0, 0, y is up.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Undergrowth
    {
        public const int FERN = 13, MONSTERA = 14, CALADIUM = 15, HELICONIA = 16, AGAVE = 17, PEAR = 18, BARREL = 19;       // go on from the kinds of Strewn
        public const int MODELS = 3;                   // of every kind
        const double LEVEL = .13, LARGE = 1.7, DRY = LandShape.WATER + .17;      // above the wash of the waves, as in Strewn

        readonly LandShape land; readonly byte[] thorns;      // the kind of what has thorns, 0: nothing
        public Undergrowth(LandShape land)
        {
            this.land = land; thorns = new byte[land.N]; if (land.Climate == null) return;
            for (int c = 0; c < land.N; c++) if (land.Climate[c] == Dweller.SAND)
            {
                double heap = Lawn.Noise(c % land.W * .37 + 19, c / land.W * .37 + 83), own = Own(c, 1); if (own < (heap > .50 ? .60 : .20)) thorns[c] = (byte)(AGAVE + (int)(Own(c, 2) * 2.999));
            }
        }
        static double Own(int c, int q) => Sculpt.Dice(c * .53 + 7.7, q * 1.3 + 2.9);

        // something with thorns stands in the middle of this cell
        public bool Thorny(int c) => thorns[c] != 0 && Inland(c) && Ledge(c) && land.Obj[c] == 0 && land.Bld[c] == 0 && land.Path[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0;
        // no thorns so near a place, where somebody needs all the room there is
        public void Spare(double x, double z, double far) { for (int c = 0; c < land.N; c++) if (thorns[c] != 0 && TerraMath.JsHypot(c % land.W + .5 - x, c / land.W + .5 - z) < far) thorns[c] = 0; }

        // at the foot of a ledge or on its brow: the open plain is full of beasts, and each of them needs a wide place
        bool Ledge(int c) { for (int q = 0; q < 9; q++) { int i = c % land.W + q % 3 - 1, j = c / land.W + q / 3 - 1; if (land.Inb(i, j) && land.Heights[land.Idx(i, j)] != land.Heights[c]) return true; } return false; }

        // no sea or river within two cells
        bool Inland(int c) { for (int q = 0; q < 25; q++) { int i = c % land.W + q % 5 - 2, j = c / land.W + q / 5 - 2; if (!land.Inb(i, j) || land.Heights[land.Idx(i, j)] < 2) return false; } return true; }
        public bool Jungle(int c) => land.Climate != null && land.Climate[c] == Dweller.JUNGLE;

        // what stands in a cell where something can grow, added to the list
        public void Fill(int c, int inPatch, List<Lawn.Sprig> into)
        {
            int i = c % land.W, j = c / land.W;
            if (Thorny(c)) { for (int q = 0; q < 6; q++) if (Stand(thorns[c], i + .16 + .68 * Own(c, 40 + q), j + .16 + .68 * Own(c, 50 + q), 5, .20)) break; return; }
            if (!Jungle(c) || land.Obj[c] >= 10 || land.Rock[c] != 0) return; bool tree = land.Obj[c] == Flora.T_TREE; if (land.Obj[c] != 0 && !tree) return;
            double wealth = Lawn.Noise(i * .29 + 13, j * .29 + 57), family = Lawn.Noise(i * .19 + 3, j * .19 + 29); int n = tree ? 3 : Own(c, 6) < (wealth > .5 ? .80 : .22) ? wealth > .6 && Own(c, 7) < .5 ? 2 : 1 : 0;
            for (int q = 0; q < n; q++)
            {
                double pick = Own(c, 8 + q) < .7 ? family : Own(c, 12 + q); int kind = pick < .42 ? FERN : pick < .56 ? MONSTERA : pick < .70 ? CALADIUM : HELICONIA, s = 20 + q * 6; double w = 2.1 * q + 6.28 * Own(c, 16);
                if (tree) Stand(kind, i + .5 + Math.Cos(w) * .47, j + .5 + Math.Sin(w) * .47, s, .17); else Stand(kind, i + (q == 0 ? .1 : .5) + .4 * Own(c, s + 2), j + .1 + .8 * Own(c, s + 3), s, .20);
            }
            bool Stand(int kind, double x, double z, int s, double reach)
            {
                if (land.Stream != null && land.Stream.Wet(x, z)) return false; double y = land.SampleY(x, z); if (y < DRY) return false;
                for (int k = 0; k < 6; k++) { double w = Math.PI * k / 3; if (Math.Abs(land.SampleY(x + Math.Cos(w) * reach, z + Math.Sin(w) * reach) - y) > LEVEL) return false; }
                into.Add(new Lawn.Sprig { X = x + TerraMath.Wdx(x, z), Y = y, Z = z + TerraMath.Wdz(x, z), Size = LARGE * (.82 + .36 * Own(c, s)), Turn = Math.PI * 2 * Own(c, s + 1), Wood = 0, Kind = kind, Cell = inPatch }); return true;
            }
        }

        static readonly Sculpt[] models = new Sculpt[(BARREL - FERN + 1) * MODELS];
        // one of the models of a kind (null for any other kind), made once
        public static Sculpt Model(int kind, int which)
        {
            if (kind < FERN || kind > BARREL) return null; which = ((which % MODELS) + MODELS) % MODELS; int at = (kind - FERN) * MODELS + which; if (models[at] != null) return models[at]; var m = new Sculpt(new List<double>(), new List<double>(), new List<double>(), new List<int>());
            switch (kind)
            {
                case FERN: Fern(m, which); break;
                case MONSTERA: Monstera(m, which); break;
                case CALADIUM: Caladium(m, which); break;
                case HELICONIA: Heliconia(m, which); break;
                case AGAVE: Agave(m, which); break;
                case PEAR: Pear(m, which); break;
                default: Barrel(m, which); break;
            }
            return models[at] = m;
        }
        // how far a corner of a model so high gives way to the wind: a cactus does not
        public static double Sway(int kind, double y) => kind >= AGAVE ? 0 : Math.Max(0, Math.Min(.8, y / .45));

        static double[] C(params double[] c) => c;
        static double[] Mix(double[] a, double[] b, double t) => C(a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t);

        // A leaf that leaves the root the way w: its stalk goes so far out and up, then the blade so far on, first as steep as `up` (radians), bent down by `droop` at its end. wide: half its width along it;
        // fold: how much its sides stand up (or hang) beside the rib
        static void Leaf(Sculpt m, double w, double from, double reach, double rise, double length, double up, double droop, Func<double, double> wide, int rows, double[] foot, double[] tip, double rib, double light, double fold, double stalk = .008)
        {
            double co = Math.Cos(w), si = Math.Sin(w), u = from + reach, y = rise, step = length / rows; int was = -1;
            if (stalk > 0) { int a = m.Corner(C(co * from - si * stalk, -.01, si * from + co * stalk), C(co * .4, 1, si * .4), foot, .75 * light), b = m.Corner(C(co * from + si * stalk, -.01, si * from - co * stalk), C(co * .4, 1, si * .4), foot, .75 * light), e = m.Corner(C(co * u, y, si * u), C(0, 1, 0), foot, light); m.Face(a, b, e); }
            for (int k = 0; k <= rows; k++)
            {
                double t = (double)k / rows, a = up - droop * t, h = wide(t), lift = Math.Abs(h) * fold, nu = -Math.Sin(a), ny = Math.Cos(a); if (ny < 0) { nu = -nu; ny = -ny; } var col = Mix(foot, tip, t);
                double[] P(double s) => C(co * (u + nu * lift * Math.Abs(s)) - si * h * s, y + ny * lift * Math.Abs(s), si * (u + nu * lift * Math.Abs(s)) + co * h * s); double[] N(double s) => C(co * nu + si * s * fold, ny + .25, si * nu - co * s * fold);
                int l = m.Corner(P(1), N(1), col, light * (.92 + .16 * t)), c = m.Corner(P(0), N(0), Mix(col, C(.55, .70, .30), rib), light * (.92 + .10 * t)), r = m.Corner(P(-1), N(-1), col, light * (1.0 + .16 * t));
                if (was >= 0) { m.Face(was, was + 1, l); m.Face(was + 1, c, l); m.Face(was + 1, was + 2, c); m.Face(was + 2, r, c); } was = l; u += Math.Cos(a) * step; y += Math.Sin(a) * step;
            }
        }

        static void Fern(Sculpt m, int which)
        {
            int n = 7 + which; for (int k = 0; k < n; k++)
            {
                double own = Sculpt.Dice(k, which + 3), young = k >= n - 3 ? 1 : 0, w = 2.4 * k + which, light = .84 + .30 * own, size = 1 - .10 * own; int at = 0;
                Leaf(m, w, .012, .02, .03, (.31 - .07 * young) * size, 1.02 + .28 * young, 1.75 - .6 * young, t => { double h = .056 * size * Math.Min(1, t * 5) * (1.02 - t); return at++ % 2 == 0 && t < .99 ? h * .42 : h; }, 8, C(.045, .20, .030), C(.22, .56, .09), .10, light, -.25, .006);
            }
        }

        static void Monstera(Sculpt m, int which)
        {
            int n = 6 + which; for (int k = 0; k < n; k++)
            {
                double own = Sculpt.Dice(k, which + 11), inner = (double)k / n, w = 2.4 * k + which * 1.7, size = .92 + .2 * own; int at = 0;
                Leaf(m, w, .01, .10 - .05 * inner, .11 + .14 * inner, .20 * size, .50, 1.35 - .3 * inner, t => { double h = .092 * size * Math.Sqrt(Math.Max(0, 1 - Math.Pow(Math.Abs(t * 1.35 - .35), 2.2) )) ; return at++ % 2 == 1 && t > .25 && t < .95 ? h * .48 : h; }, 9, C(.026, .185, .042), C(.052, .36, .062), .12, .85 + .3 * own, .16);
            }
        }

        static void Caladium(Sculpt m, int which)
        {
            double[] pink = which == 0 ? C(.80, .16, .27) : which == 1 ? C(.86, .60, .58) : C(.66, .05, .13), green = C(.05, .25, .06); int n = 11;
            for (int k = 0; k < n; k++)
            {
                double own = Sculpt.Dice(k, which + 23), inner = (double)k / n, w = 2.4 * k + which, co = Math.Cos(w), si = Math.Sin(w), reach = .135 - .11 * inner, rise = .055 + .15 * inner, size = .062 + .020 * own, dip = .95 - .45 * inner, light = .88 + .24 * own;
                double[] Put(double a, double far) { double r = Heart(a) * size * far, u = Math.Cos(a) * r, v = Math.Sin(a) * r, y = rise - Math.Sin(dip) * u - .25 * far * far * size * Math.Abs(Math.Sin(a)); u = reach + Math.Cos(dip) * u; return C(co * u - si * v, y, si * u + co * v); }
                var up = C(co * Math.Sin(dip), Math.Cos(dip) + .3, si * Math.Sin(dip)); int a0 = m.Corner(C(co * .01 - si * .005, -.01, si * .01 + co * .005), up, green, .7), b0 = m.Corner(C(co * .01 + si * .005, -.01, si * .01 - co * .005), up, green, .7), e0 = m.Corner(C(co * reach, rise, si * reach), up, pink, .8); m.Face(a0, b0, e0);
                const int RIM = 10; int mid = m.Corner(Put(0, 0), up, pink, light * 1.05), ring = m.Count; foreach (double far in new[] { .62, 1.0 }) for (int s = 0; s < RIM; s++) m.Corner(Put(2 * Math.PI * s / RIM, far), up, far < .9 ? Mix(pink, green, .35) : green, light * (far < .9 ? 1 : 1.12));
                for (int s = 0; s < RIM; s++) { int a = ring + s, b = ring + (s + 1) % RIM; m.Face(mid, b, a); m.Face(a, b, a + RIM); m.Face(b, b + RIM, a + RIM); }
            }
        }
        // the outline of a heart round the place where its stalk holds it: the point before, the notch behind
        static double Heart(double a) { double back = Math.Abs(Math.Atan2(Math.Sin(a), Math.Cos(a))) / Math.PI; return back < .2 ? 1.50 - 3.6 * back : back < .72 ? .78 - .30 * (back - .2) + .34 * (back - .45) * (back > .45 ? 1 : 0) : .716 - 1.55 * (back - .72); }

        static void Heliconia(Sculpt m, int which)
        {
            int n = 5 + which % 2; for (int k = 0; k < n; k++)
            {
                double own = Sculpt.Dice(k, which + 31), w = 2.4 * k + which * 1.1, size = .88 + .24 * own;
                Leaf(m, w, .012, .035, .10 + .05 * own, .30 * size, 1.25, 1.05 + .5 * own, t => .062 * size * Math.Pow(Math.Max(0, Math.Sin(Math.PI * Math.Min(1, .10 + .90 * t))), .6), 6, C(.055, .24, .035), C(.13, .43, .06), .22, .88 + .26 * own, .22, .010);
            }
            for (int k = 0; k < 1 + which % 2; k++)      // the bracts, one on this side and one on that, the lowest the largest
            {
                double w = 1.2 + 2.9 * k + which, co = Math.Cos(w), si = Math.Sin(w), high = .30 - .05 * k; var red = which == 2 ? C(.80, .20, .02) : C(.66, .025, .03); var tip = C(.90, .58, .05);
                double[] On(double t) => C(co * (.02 + .10 * t * t), high * t, si * (.02 + .10 * t * t)); m.Stick(new[] { On(0), On(.5), On(1) }, new[] { .008, .007, .003 }, Mix(red, C(.10, .30, .05), .5), t => .8 + .3 * t, 4);
                for (int q = 0; q < 6; q++)
                {
                    double t = .45 + .105 * q, side = q % 2 == 0 ? 1 : -1, l = .078 * (1.05 - .09 * q); var p = On(t); double ox = -si * side, oz = co * side; var nor = C(ox * .3 + co * .4, .9, oz * .3 + si * .4);
                    int a = m.Corner(C(p[0], p[1] - .012, p[2]), C(ox, -.2, oz), red, .82), b = m.Corner(C(p[0] + ox * l * .35 + co * .014, p[1] + .022, p[2] + oz * l * .35 + si * .014), nor, red, 1.12), d = m.Corner(C(p[0] + ox * l * .35 - co * .014, p[1] + .022, p[2] + oz * l * .35 - si * .014), nor, red, 1.0), e = m.Corner(C(p[0] + ox * l, p[1] + l * .72, p[2] + oz * l), nor, tip, 1.05);
                    m.Face(a, b, e); m.Face(a, e, d); m.Face(b, d, e); m.Face(a, d, b);
                }
            }
        }

        static void Agave(Sculpt m, int which)
        {
            var foot = which == 1 ? C(.20, .36, .16) : C(.15, .32, .24); var end = which == 1 ? C(.42, .58, .24) : C(.33, .52, .40); int n = 15 + which;
            for (int k = 0; k < n; k++)
            {
                double inner = (double)k / n, own = Sculpt.Dice(k, which + 41), w = 2.4 * k + which, l = (.215 - .075 * inner) * (.92 + .16 * own); double Wide(double t) => .030 * (t < .35 ? .78 + .63 * t : (1 - t) * 1.54 * (1 - .25 * (1 - t)));
                Leaf(m, w, .030 * (1 - inner), 0, -.008 + .030 * inner, l, .22 + 1.15 * inner, -.42 + .35 * inner, Wide, 5, foot, end, .10, .80 + .24 * own + .12 * inner, .55, 0);
            }
        }

        static void Pear(Sculpt m, int which)
        {
            var green = C(.13, .33, .10); int seed = which * 17 + 5; Pad(C(0, -.02, 0), .4 + which, 0, .070, .150, 0); 
            void Pad(double[] at, double face, double lean, double wide, double tall, int deep)
            {
                // the pad stands on its lower end at `at`, its broad side looks the way `face`, it leans so far to its own right
                const int RIM = 10; double co = Math.Cos(face), si = Math.Sin(face), cl = Math.Cos(lean), sl = Math.Sin(lean), light = .86 + .22 * Sculpt.Dice(seed, 9), thick = .22 * wide; int from = m.Count;
                double[] Put(double v, double y, double o) { double a = v * cl + y * sl, b = y * cl - v * sl; return C(at[0] - si * a + co * o, at[1] + b, at[2] + co * a + si * o); }
                double[] Edge(double w, double far) { double v = Math.Sin(w) * wide * far * (1 - .16 * Math.Cos(w)), y = tall * .5 * (1 - Math.Cos(w) * far); return C(v, y); }
                foreach (int s in new[] { 1, -1 }) { m.Corner(Put(0, tall * .5, thick * s), C(co * s, .25, si * s), green, light * 1.02); for (int k = 0; k < RIM; k++) { var e = Edge(2 * Math.PI * k / RIM, .62); m.Corner(Put(e[0], e[1], thick * .82 * s), C(co * s - si * .4 * Math.Sin(2 * Math.PI * k / RIM), .3 - .3 * Math.Cos(2 * Math.PI * k / RIM), si * s + co * .4 * Math.Sin(2 * Math.PI * k / RIM)), green, light); } }
                int rim = m.Count; for (int k = 0; k < RIM; k++) { double w = 2 * Math.PI * k / RIM; var e = Edge(w, 1); m.Corner(Put(e[0], e[1], 0), C(-si * Math.Sin(w), .25 - Math.Cos(w), co * Math.Sin(w)), Mix(green, C(.45, .60, .20), .45), light * 1.12); }
                for (int s = 0; s < 2; s++) for (int k = 0; k < RIM; k++) { int c = from + s * (RIM + 1), a = c + 1 + k, b = c + 1 + (k + 1) % RIM, p = rim + k, q = rim + (k + 1) % RIM; if (s == 0) { m.Face(c, b, a); m.Face(a, b, p); m.Face(b, q, p); } else { m.Face(c, a, b); m.Face(a, p, b); m.Face(b, p, q); } }
                for (int k = 0; k < 6; k++)      // tufts of thorns
                {
                    int s = k % 2 == 0 ? 1 : -1; double v = (Sculpt.Dice(seed + k, 3) - .5) * wide * 1.1, y = tall * (.28 + .5 * Sculpt.Dice(seed + k, 4)), r = .0045; int a = m.Corner(Put(v - r, y, thick * .86 * s), C(co * s, .5, si * s), CREAM), b = m.Corner(Put(v + r, y, thick * .86 * s), C(co * s, .5, si * s), CREAM), e = m.Corner(Put(v, y + .006, (thick + .020) * s), C(co * s, .5, si * s), CREAM); m.Face(a, b, e);
                }
                if (deep < 2) for (int k = 0; k < (deep == 0 ? 2 + which % 2 : 1 + (seed + which) % 2); k++)
                {
                    seed++; double w = Math.PI + (k - (deep == 0 ? .5 + .5 * (which % 2) : .4)) * 1.15 + .3 * (Sculpt.Dice(seed, 1) - .5); var e = Edge(w, .94); double more = Math.Sin(w) * .85; Pad(Put(e[0], e[1], 0), face + .7 * (Sculpt.Dice(seed, 2) - .5), lean + more, wide * (.80 + .08 * Sculpt.Dice(seed, 5)), tall * (.74 + .1 * Sculpt.Dice(seed, 6)), deep + 1);
                }
                else for (int k = 0; k < 2; k++)      // fruit and flowers on the topmost pads
                {
                    double w = Math.PI + (k - .5) * .95 + .2 * lean; var e = Edge(w, .98); double more = lean + Math.Sin(w) * .8, r = .0125; bool flower = (seed + k) % 3 == 0; var col = flower ? C(.92, .62, .06) : C(.60, .04, .16); int at0 = m.Count;
                    foreach (var (up, far) in new[] { (0.0, .55), (.024, 1.0) }) for (int q = 0; q < 5; q++) { double a = 2 * Math.PI * q / 5, f = far * r * (flower && up > 0 ? 1.7 : 1), sv = Math.Sin(more), cv = Math.Cos(more); m.Corner(Put(e[0] + Math.Cos(a) * f * cv + up * sv, e[1] - Math.Cos(a) * f * sv + up * cv, Math.Sin(a) * f), C(co * Math.Sin(a) - si * Math.Cos(a), .5, si * Math.Sin(a) + co * Math.Cos(a)), col, up > 0 ? 1.08 : .8); }
                    int tip = m.Corner(Put(e[0] + Math.Sin(more) * (flower ? .018 : .030), e[1] + Math.Cos(more) * (flower ? .018 : .030), 0), C(0, 1, 0), flower ? C(.95, .40, .03) : col, 1.05); for (int q = 0; q < 5; q++) { int a = at0 + q, b = at0 + (q + 1) % 5; m.Face(a, b, a + 5); m.Face(b, b + 5, a + 5); m.Face(a + 5, b + 5, tip); }
                }
            }
        }
        static readonly double[] CREAM = { .80, .74, .55 };

        static void Barrel(Sculpt m, int which)
        {
            One(0, 0, .092, .165, which); if (which > 0) One(.125, .06 - .10 * (which - 1), .058, .095, which + 7); if (which == 2) One(-.07, .125, .050, .078, which + 13);
            void One(double x, double z, double r, double high, int seed)
            {
                const int SIDES = 20, ROWS = 6; int from = m.Count; double turn = Sculpt.Dice(seed, 1) * 6.28;
                for (int k = 0; k <= ROWS; k++) for (int s = 0; s < SIDES; s++)
                {
                    double t = (double)k / ROWS, a = -.55 + 2.0 * t, w = 2 * Math.PI * s / SIDES + turn, out0 = Math.Cos(a), far = r * Math.Pow(Math.Max(0, out0), .75) * (s % 2 == 0 ? 1.04 : .84), y = high * (Math.Sin(a) + .45) / 1.43 - .012;
                    m.Corner(C(x + Math.Cos(w) * far, y, z + Math.Sin(w) * far), C(Math.Cos(w) * out0, .25 + Math.Sin(a), Math.Sin(w) * out0), s % 2 == 0 ? Mix(C(.20, .42, .12), CREAM, .28) : C(.07, .23, .06), .86 + .24 * t);
                }
                for (int k = 0; k < ROWS; k++) for (int s = 0; s < SIDES; s++) { int a = from + k * SIDES + s, b = from + k * SIDES + (s + 1) % SIDES; m.Face(a, b, a + SIDES); m.Face(b, b + SIDES, a + SIDES); }
                int top = m.Corner(C(x, high - .004, z), C(0, 1, 0), C(.62, .56, .30)); for (int s = 0; s < SIDES; s++) m.Face(from + ROWS * SIDES + s, from + ROWS * SIDES + (s + 1) % SIDES, top);
                int n = r > .08 ? 6 : 3; for (int k = 0; k < n; k++)      // a wreath of flowers round the crown
                {
                    double w = 2 * Math.PI * k / n + turn, far = r * .42, cx = x + Math.Cos(w) * far, cz = z + Math.Sin(w) * far, cy = high * .955; var pink = seed % 3 == 1 ? C(.93, .55, .07) : C(.84, .12, .34); int c = m.Corner(C(cx, cy, cz), C(0, 1, 0), C(.95, .72, .18)), ring = m.Count;
                    for (int s = 0; s < 10; s++) { double a = 2 * Math.PI * s / 10, f = r * (s % 2 == 0 ? .30 : .17); m.Corner(C(cx + Math.Cos(a) * f, cy + f * .55, cz + Math.Sin(a) * f), C(Math.Cos(a) * .4, 1, Math.Sin(a) * .4), pink, s % 2 == 0 ? 1.1 : .85); } for (int s = 0; s < 10; s++) m.Face(c, ring + s, ring + (s + 1) % 10);
                }
            }
        }
    }
}
