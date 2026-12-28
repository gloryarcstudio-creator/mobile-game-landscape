// Step U956: what grows low in the warm lands. The jungle had the lawn of the first valley with its clover and daisies, and the sands were bare but for marram grass. Now ferns, monsteras with their
// slit leaves, pink caladiums and heliconias with red bracts stand between the jungle's trees and round their feet, and on the sands agaves, prickly pears and barrel cacti. They are drawn with the
// lawn (Core/Lawn asks Fill for each cell, Runtime/LawnView lays the models), so they go where something is built and lie down under a cloth. Nobody walks through what has thorns (Thorny).
// Step U958: the rocks have cushions of heather, edelweiss and houseleeks, and through the snow come cowberries and the red twigs of the dogwood. Step U985: tall golden grass on the plains of the sands (Core/Glades). Everything follows from the cell alone. A model is in the island's own units, stands at 0, 0, 0, y is up.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Undergrowth
    {
        public const int FERN = 15, MONSTERA = 16, CALADIUM = 17, HELICONIA = 18, AGAVE = 19, PEAR = 20, BARREL = 21, HEATHER = 22, EDELWEISS = 23, HOUSELEEK = 24, COWBERRY = 25, DOGWOOD = 26, OATS = 27, TORCH = 28;       // go on from the kinds of Strewn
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
            else if (land.Climate[c] == Dweller.SNOW && Own(c, 1) < (Lawn.Noise(c % land.W * .37 + 19, c / land.W * .37 + 83) > .55 ? .30 : .05)) thorns[c] = DOGWOOD;
            if (Volcano.On(land)) Spare(Volcano.X0, Volcano.Z0, Volcano.BLEAK);      // step U972: nothing grows round the crater
        }
        static double Own(int c, int q) => Sculpt.Dice(c * .53 + 7.7, q * 1.3 + 2.9);

        // something with thorns, or as stiff as the dogwood, stands in the middle of this cell
        public bool Thorny(int c) => thorns[c] != 0 && Inland(c) && Ledge(c) && land.Obj[c] == 0 && land.Bld[c] == 0 && land.Path[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0;
        // no thorns so near a place, where somebody needs all the room there is
        public void Spare(double x, double z, double far) { for (int c = 0; c < land.N; c++) if (thorns[c] != 0 && TerraMath.JsHypot(c % land.W + .5 - x, c / land.W + .5 - z) < far) thorns[c] = 0; }

        // at the foot of a ledge or on its brow: the open plain is full of beasts, and each of them needs a wide place
        bool Ledge(int c) { for (int q = 0; q < 9; q++) { int i = c % land.W + q % 3 - 1, j = c / land.W + q / 3 - 1; if (land.Inb(i, j) && land.Heights[land.Idx(i, j)] != land.Heights[c]) return true; } return false; }

        // no sea or river within two cells
        bool Inland(int c) { for (int q = 0; q < 25; q++) { int i = c % land.W + q % 5 - 2, j = c / land.W + q / 5 - 2; if (!land.Inb(i, j) || land.Heights[land.Idx(i, j)] < 2) return false; } return true; }
        public bool Jungle(int c) => land.Climate != null && land.Climate[c] == Dweller.JUNGLE;

        // what stands in a cell where something can grow, added to the list
        public void Fill(int c, int inPatch, List<Lawn.Sprig> into, bool green = false)
        {
            if (land.Yard(c)) return; int i = c % land.W, j = c / land.W;
            if (Thorny(c)) { for (int q = 0; q < 6; q++) if (Stand(thorns[c], i + .16 + .68 * Own(c, 40 + q), j + .16 + .68 * Own(c, 50 + q), 5, .20)) break; return; }
            int look = land.Climate == null ? 0 : land.Climate[c]; if (look == Dweller.SAND) { Plain(); return; }
            if ((look == Dweller.ROCK || look == Dweller.SNOW) && !green) { Hardy(look == Dweller.SNOW); return; }
            if (!Jungle(c) || land.Obj[c] >= 10 || land.Rock[c] != 0) return; bool tree = land.Obj[c] == Flora.T_TREE; if (land.Obj[c] != 0 && !tree) return;
            if (Torches(tree)) return;
            double wealth = Lawn.Noise(i * .29 + 13, j * .29 + 57), family = Lawn.Noise(i * .19 + 3, j * .19 + 29); int n = tree ? 3 : Own(c, 6) < (wealth > .5 ? .80 : .22) ? wealth > .6 && Own(c, 7) < .5 ? 2 : 1 : 0;
            for (int q = 0; q < n; q++)
            {
                double pick = Own(c, 8 + q) < .7 ? family : Own(c, 12 + q); int kind = pick < .42 ? FERN : pick < .56 ? MONSTERA : pick < .70 ? CALADIUM : HELICONIA, s = 20 + q * 6; double w = 2.1 * q + 6.28 * Own(c, 16);
                if (tree) Stand(kind, i + .5 + Math.Cos(w) * .47, j + .5 + Math.Sin(w) * .47, s, .17); else Stand(kind, i + (q == 0 ? .1 : .5) + .4 * Own(c, s + 2), j + .1 + .8 * Own(c, s + 3), s, .20);
            }
            // step U1011: the torch ginger, up to four in a cell; where a field is full nothing else finds room
            bool Torches(bool tree)
            {
                double full = Glades.Torches(land, c); if (full <= 0 || tree) return false; for (int q = 0; q < 4; q++) if (Own(c, 100 + q) < full * 1.1) Stand(TORCH, i + .10 + .5 * (q % 2) + .30 * Own(c, 104 + q), j + .10 + .5 * (q / 2) + .30 * Own(c, 108 + q), 112 + q * 2, .17); return full > .45;
            }
            // step U985: tufts of the golden grass, one in each quarter of the cell where the field is full, and up to two more
            void Plain()
            {
                double full = land.Obj[c] != 0 && land.Obj[c] != Flora.T_TREE || land.Rock[c] != 0 ? 0 : Glades.Golden(land, c); if (full <= 0) return;
                for (int q = 0; q < 6; q++) if (Own(c, 70 + q) < full * 1.3) { bool more = q > 3; double x = i + (more ? .04 + .92 * Own(c, 76 + q) : .06 + .5 * (q % 2) + .38 * Own(c, 76 + q)), z = j + (more ? .04 + .92 * Own(c, 82 + q) : .06 + .5 * (q / 2) + .38 * Own(c, 82 + q)); if (land.Obj[c] == 0 || TerraMath.JsHypot(x - i - .5, z - j - .5) > .27) Stand(OATS, x, z, 88 + q * 2, .14); }
            }
            // low cushions between the stones: heather in whole carpets, the others one here and one there; none grows through a stone or another plant
            void Hardy(bool snow)
            {
                if (land.Obj[c] != 0 || land.Rock[c] != 0 || land.Heights[c] < 3 && (land.Dry == null || land.Dry(c) < .75)) return; double bed = Lawn.Noise(i * .27 + 47, j * .27 + 5); bool carpet = bed > (snow ? .60 : .47); int most = Own(c, 60) < (carpet ? snow ? .5 : .9 : .14) ? carpet && !snow ? 1 + (int)(Own(c, 61) * 2.9) : 1 : 0;
                for (int q = 0; q < most; q++)
                {
                    int s = 62 + q * 5; double x = i + .1 + .8 * Own(c, s), z = j + .1 + .8 * Own(c, s + 1); Stand(snow ? COWBERRY : carpet && Own(c, s + 2) < .72 ? HEATHER : Own(c, s + 2) < .4 || Own(c, s + 2) > .86 ? EDELWEISS : HOUSELEEK, x, z, s + 3, .18);
                }
            }
            bool Stand(int kind, double x, double z, int s, double reach)
            {
                if (land.Stream != null && land.Stream.Wet(x, z) || land.Lava != null && land.Lava.Wet(x, z)) return false; double y = land.SampleY(x, z); if (y < DRY) return false;
                for (int k = 0; k < 6; k++) { double w = Math.PI * k / 3; if (Math.Abs(land.SampleY(x + Math.Cos(w) * reach, z + Math.Sin(w) * reach) - y) > LEVEL) return false; }
                double wx = x + TerraMath.Wdx(x, z), wz = z + TerraMath.Wdz(x, z); if (kind >= AGAVE) for (int k = into.Count - 1; k >= 0 && into[k].Cell == inPatch; k--) if (into[k].Kind != Strewn.MARRAM && into[k].Kind != Strewn.STALKS && TerraMath.JsHypot(into[k].X - wx, into[k].Z - wz) < (kind == OATS ? .14 : kind == TORCH ? .22 : .30)) return false;
                into.Add(new Lawn.Sprig { X = wx, Y = y, Z = wz, Size = LARGE * (.82 + .36 * Own(c, s)), Turn = Math.PI * 2 * Own(c, s + 1), Wood = 0, Kind = kind, Cell = inPatch }); return true;
            }
        }

        static readonly Sculpt[] models = new Sculpt[(TORCH - FERN + 1) * MODELS];
        // one of the models of a kind (null for any other kind), made once
        public static Sculpt Model(int kind, int which)
        {
            if (kind < FERN || kind > TORCH) return null; which = ((which % MODELS) + MODELS) % MODELS; int at = (kind - FERN) * MODELS + which; if (models[at] != null) return models[at]; var m = new Sculpt(new List<double>(), new List<double>(), new List<double>(), new List<int>());
            switch (kind)
            {
                case FERN: Fern(m, which); break;
                case MONSTERA: Monstera(m, which); break;
                case CALADIUM: Caladium(m, which); break;
                case HELICONIA: Heliconia(m, which); break;
                case AGAVE: Agave(m, which); break;
                case PEAR: Pear(m, which); break;
                case BARREL: Barrel(m, which); break;
                case HEATHER: Heather(m, which); break;
                case EDELWEISS: Edelweiss(m, which); break;
                case HOUSELEEK: Houseleek(m, which); break;
                case COWBERRY: Cowberry(m, which); break;
                case DOGWOOD: Dogwood(m, which); break;
                case TORCH: Torch(m, which); break;
                default: Oats(m, which); break;
            }
            return models[at] = m;
        }
        // how far a corner of a model so high gives way to the wind: a cactus does not
        public static bool Stiff(int kind) => kind >= AGAVE && kind <= BARREL || kind == HOUSELEEK;
        public static double Sway(int kind, double y) => Stiff(kind) ? 0 : Math.Max(0, Math.Min(.8, y / .45));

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

        // step U968: a large leaf that is seen from near: a pale rib, and on each side strips from vein to vein that slant to its point, each light at one vein and darker at the next; here and there its rim is torn.
        // slit: between the strips it is cut from the rim halfway to the rib, so wide a part of a strip, and its foot is a heart's. It leaves the root as Leaf does
        static void Broad(Sculpt m, double w, double from, double reach, double rise, double length, double up, double droop, Func<double, double> wide, double[] foot, double[] tip, double light, double fold, int seed, double slit = 0)
        {
            const int FINE = 24, STRIPS = 7; const double IN = .42; double co = Math.Cos(w), si = Math.Sin(w); var us = new double[FINE + 1]; var ys = new double[FINE + 1]; us[0] = from + reach; ys[0] = rise;
            for (int k = 1; k <= FINE; k++) { double a = up - droop * (k - .5) / FINE; us[k] = us[k - 1] + Math.Cos(a) * length / FINE; ys[k] = ys[k - 1] + Math.Sin(a) * length / FINE; }
            // the point so far along the leaf and so far (-1 to 1) to its rim, and how it lies there
            double[] At(double t, double s, double over = 0)
            {
                double e = Math.Min(FINE - 1e-6, t * FINE), a = up - droop * t, nu = -Math.Sin(a), ny = Math.Cos(a); int k = Math.Max(0, (int)e); if (ny < 0) { nu = -nu; ny = -ny; } double h = wide(t) * s, lift = Math.Abs(h) * fold + over, u = us[k] + (us[k + 1] - us[k]) * (e - k) + nu * lift, y = ys[k] + (ys[k + 1] - ys[k]) * (e - k) + ny * lift;
                return C(co * u - si * h, y, si * u + co * h);
            }
            double[] Lies(double t, double s) { double a = up - droop * t, nu = -Math.Sin(a), ny = Math.Cos(a); if (ny < 0) { nu = -nu; ny = -ny; } return C(co * nu + si * s * fold * 1.6, ny + .25, si * nu - co * s * fold * 1.6); }
            var stem = C(foot[0] * 1.5, foot[1] * 1.35, foot[2] * 1.3); m.Stick(new[] { C(co * from, -.01, si * from), C(co * (from + reach * .45), rise * .55, si * (from + reach * .45)), At(0, 0) }, new[] { .011, .009, .006 }, stem, t => light * (.75 + .25 * t), 4);
            double Rim(double t) => t + .34 * t * (1 - t);
            for (int side = -1; side <= 1; side += 2) for (int k = 0; k < STRIPS; k++)
            {
                double t0 = (double)k / STRIPS, t1 = (k + 1.0) / STRIPS, r0 = Rim(t0), r1 = Rim(t1), torn = slit == 0 && k > 1 && k < STRIPS - 1 && Sculpt.Dice(k + side * 3, seed) < .24 ? .74 : 1; double[] near = Mix(foot, tip, t0 * .8), far = Mix(foot, tip, .25 + .75 * t1); bool cut = slit > 0 && k > 0 && k < STRIPS - 1; if (cut) { double gap = (r1 - r0) * slit; r0 += gap * .4; r1 -= gap * .6; }
                int a = m.Corner(At(t0, 0), Lies(t0, side * .4), near, light * 1.04), b = m.Corner(At(r0, side), Lies(r0, side), far, light * 1.20), c = m.Corner(At(r1, side * torn), Lies(r1, side), far, light * .90), d = m.Corner(At(t1, 0), Lies(t1, side * .4), near, light * .74); if (slit > 0 && k == 0) { int q = m.Corner(At(-.14, side * .52), Lies(0, side), near, light * 1.10); m.Face(a, q, b); }
                if (!cut) { m.Face(a, b, c); m.Face(a, c, d); continue; }
                double p0 = t0 + (r0 - t0) * IN, p1 = t1 + (r1 - t1) * IN; int e = m.Corner(At(p0, side * IN), Lies(p0, side * .7), far, light * 1.10), f = m.Corner(At(p1, side * IN), Lies(p1, side * .7), far, light * .80); m.Face(a, e, f); m.Face(a, f, d); m.Face(e, b, c); m.Face(e, c, f);
            }
            var pale = C(.42, .56, .17); int was = -1; for (int k = 0; k <= 4; k++)
            {
                double t = .92 * k / 4, half = .0062 * (1 - .8 * t); double[] p = At(t, 0, .004), n = Lies(t, 0); int l = m.Corner(C(p[0] - si * half, p[1], p[2] + co * half), n, pale, light * 1.05), r = m.Corner(C(p[0] + si * half, p[1], p[2] - co * half), n, pale, light * .95); if (was >= 0) { m.Face(was, was + 1, l); m.Face(was + 1, r, l); } was = l;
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
                double own = Sculpt.Dice(k, which + 11), inner = (double)k / n, w = 2.4 * k + which * 1.7, size = .92 + .2 * own;
                Broad(m, w, .01, .10 - .05 * inner, .11 + .14 * inner, .21 * size, .50, 1.35 - .3 * inner, t => .098 * size * Math.Sqrt(Math.Max(0, 1 - Math.Pow(Math.Abs(t * 1.35 - .35), 2.2))), C(.022, .16, .036), C(.070, .36, .050), .88 + .3 * own, .16, which * 7 + k, .42);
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
                Broad(m, w, .012, .035, .10 + .05 * own, .30 * size, 1.25, 1.05 + .5 * own, t => .064 * size * Math.Pow(Math.Max(0, Math.Sin(Math.PI * Math.Min(1, .08 + .92 * t))), .6), C(.035, .20, .030), C(.15, .46, .055), .90 + .26 * own, .24, which * 7 + k);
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

        // the torch ginger: long leaves in a fan, and over them on bare stalks the flowers, each a cone of waxy bracts in rings, the outer ones bent down
        static void Torch(Sculpt m, int which)
        {
            var foot = C(.035, .150, .030); var tip = C(.120, .400, .060); var deep = which == 1 ? C(.82, .16, .22) : which == 2 ? C(.86, .42, .44) : C(.74, .045, .20); var pale = which == 1 ? C(.96, .60, .50) : which == 2 ? C(.96, .90, .80) : C(.93, .38, .52); var stem = C(.10, .26, .05);
            for (int k = 0; k < 7; k++) { double own = Sculpt.Dice(k, which + 131); Leaf(m, 2.4 * k + which, .012, .022, .045 + .030 * own, .200 + .050 * own, 1.25 - .35 * own, 1.15, t => .031 * Math.Pow(Math.Sin(Math.PI * Math.Min(1, .10 + .90 * t)), .8), 4, foot, tip, .28, .82 + .30 * own, .22, .007); }
            for (int f = 0; f < 3; f++)
            {
                double own = Sculpt.Dice(f, which + 141), w = 2.2 * f + which * 1.3, co = Math.Cos(w), si = Math.Sin(w), lean = .030 + .045 * own, h = f == 0 ? .345 : .235 + .070 * own, size = f == 0 ? 1.1 : .86 + .2 * own, x = co * (.012 + lean), z = si * (.012 + lean), light = .90 + .16 * own;
                for (int s = 0; s < 2; s++) { double r = .0045, ax = s == 0 ? -si * r : co * r, az = s == 0 ? co * r : si * r; var n = Sculpt.Unit(C(s == 0 ? co : -si, .5, s == 0 ? si : co)); int a = m.Corner(C(co * .012 - ax, -.01, si * .012 - az), n, stem, .8), b = m.Corner(C(co * .012 + ax, -.01, si * .012 + az), n, stem, .8), d = m.Corner(C(x + ax, h, z + az), n, stem), e = m.Corner(C(x - ax, h, z - az), n, stem); m.Face(a, b, d); m.Face(a, d, e); }
                foreach (var (many, up, r, steep, l, half, at) in new[] { (7, .000, .006, -.15, .050, .0150, .0), (6, .008, .009, .65, .046, .0135, .35), (5, .018, .007, 1.10, .042, .0110, .7), (3, .026, .003, 1.40, .038, .0090, 1.0) })
                    for (int k = 0; k < many; k++)
                    {
                        // one bract: narrow at its foot, a rounded point; its sides stand up a little
                        double a = 2 * Math.PI * (k + at) / many + own * 3, ca = Math.Cos(a), sa = Math.Sin(a), cs = Math.Cos(steep), sn = Math.Sin(steep); double[] P(double t, double s) { double u = (r + l * t * cs) * size, y = h + (up + l * t * sn + .006 * Math.Abs(s)) * size, b = half * s * size; return C(x + ca * u - sa * b, y, z + sa * u + ca * b); }
                        var g = Sculpt.Unit(C(-ca * sn * .8 + ca * .3, cs + .5, -sa * sn * .8 + sa * .3)); int p0 = m.Corner(P(0, 0), g, deep, .80 * light), p1 = m.Corner(P(.58, 1), g, Mix(deep, pale, .45), light), p2 = m.Corner(P(1, 0), g, pale, 1.06 * light), p3 = m.Corner(P(.58, -1), g, Mix(deep, pale, .45), .94 * light); m.Face(p0, p1, p2); m.Face(p0, p2, p3);
                    }
            }
        }

        // a tuft of the golden grass: blades that lean outward, green at the foot and like straw at the tip, and over them stalks that bow under their spikelets, the colour of rust
        static void Oats(Sculpt m, int which)
        {
            var foot = C(.30, .30, .07); var straw = which == 1 ? C(.80, .51, .14) : C(.77, .54, .17); var ear = which == 2 ? C(.60, .25, .06) : C(.68, .33, .08);
            for (int k = 0; k < 14; k++)
            {
                double own = Sculpt.Dice(k, which + 91), outer = (k + .5) / 14, w = 2.4 * k + which, co = Math.Cos(w), si = Math.Sin(w), h = .235 * (1.05 - .40 * outer + .22 * (own - .5)), lean = .02 + .115 * outer, from = .010 + .035 * outer, r = .0115, light = .84 + .30 * own;
                double[] At(double up, double t, double s) => C(co * (from + lean * t) - si * s, up, si * (from + lean * t) + co * s); double[] N(double t) => Sculpt.Unit(C(co * .6 * t, 1, si * .6 * t));
                int a = m.Corner(At(-.01, 0, -r), N(0), foot, .80), b = m.Corner(At(-.01, 0, r), N(0), foot, .80), p = m.Corner(At(h * .62, .36, -r * .8), N(.5), Mix(foot, straw, .72), light), q = m.Corner(At(h * .62, .36, r * .8), N(.5), Mix(foot, straw, .72), light * 1.06), e = m.Corner(At(h, 1, 0), N(1), straw, light * 1.1);
                m.Face(a, b, p); m.Face(b, q, p); m.Face(p, q, e);
            }
            for (int k = 0; k < 6; k++)
            {
                // a stalk that bows over at its top, and spikelets that hang from its bow
                double own = Sculpt.Dice(k, which + 95), w = 2.1 * k + which * 2.2, co = Math.Cos(w), si = Math.Sin(w), h = .31 * (.84 + .30 * own), lean = .035 + .035 * Sculpt.Dice(k, which + 97), far = lean * 1.7 + .055, light = .86 + .28 * own;
                double[] P(double t, double s) { double u = 2 * t * (1 - t) * lean * .5 + t * t * far, y = 2 * t * (1 - t) * h * 1.12 + t * t * h * .90; return C(co * u - si * s, y, si * u + co * s); } double[] N(double s) => Sculpt.Unit(C(co * .4 - si * s, .9, si * .4 + co * s));
                int was = -1; for (int q = 0; q <= 4; q++) { double t = q / 4.0, r = .0034 * (1 - .6 * t); int a = m.Corner(P(t, -r), N(-.5), Mix(foot, straw, t), light); m.Corner(P(t, r), N(.5), Mix(foot, straw, t), light); if (was >= 0) { m.Face(was, was + 1, a); m.Face(was + 1, a + 1, a); } was = a; }
                for (int q = 0; q < 8; q++)
                {
                    double t = .58 + .42 * q / 7, side = q % 2 == 0 ? 1 : -1, l = .044 - .016 * q / 7, own2 = light * (.86 + .28 * Sculpt.Dice(q, k + 99)); double[] at = P(t, 0), end = P(Math.Min(1.12, t + .10), side * .014); end = C(end[0] + co * .004, at[1] - l * .72, end[2] + si * .004);
                    double[] mid = Mix(at, end, .45); int a = m.Corner(at, N(side * .6), straw, own2), b = m.Corner(C(mid[0] - si * .0096, mid[1], mid[2] + co * .0096), N(side + .6), ear, own2 * 1.12), d = m.Corner(C(mid[0] + si * .0096, mid[1], mid[2] - co * .0096), N(side - .6), ear, own2 * .92), e = m.Corner(end, N(side * .6), ear, own2 * .85); m.Face(a, b, d); m.Face(b, e, d);
                }
            }
        }

        // many short sprigs that stand up from one root, green below, their bells pink to purple above
        static void Heather(Sculpt m, int which)
        {
            var bell = which == 0 ? C(.52, .10, .36) : which == 1 ? C(.66, .22, .44) : C(.38, .08, .40); int n = 46;
            for (int k = 0; k < n; k++)
            {
                double own = Sculpt.Dice(k, which + 61), outer = Math.Sqrt((k + .5) / n), w = 2.4 * k + which, co = Math.Cos(w), si = Math.Sin(w), far = .115 * outer, h = (.092 - .045 * outer * outer) * (.85 + .35 * own), lean = .035 * outer, r = .0125, light = .82 + .34 * own; var up = C(co * .5 * outer, 1, si * .5 * outer);
                double[] At(double t, double s, double o) => C(co * (far + lean * t + o) - si * s, h * t, si * (far + lean * t + o) + co * s); var leaf = C(.09, .20, .05);
                int a = m.Corner(At(-.08, -r * .8, 0), up, leaf, .7), b = m.Corner(At(-.08, r * .8, 0), up, leaf, .7), d = m.Corner(At(.42, 0, 0), up, leaf, light); m.Face(a, b, d);
                int e = m.Corner(At(.30, 0, 0), up, Mix(leaf, bell, .5), light), f = m.Corner(At(.62, -r, -r * .4), C(co * .3 + si, .6, si * .3 - co), bell, light), g = m.Corner(At(.62, r, -r * .4), C(co * .3 - si, .6, si * .3 + co), bell, light * 1.1), q = m.Corner(At(.62, 0, r), C(co, .5, si), bell, light * 1.05), t0 = m.Corner(At(1, 0, 0), up, bell, light * 1.25);
                m.Face(e, f, g); m.Face(e, g, q); m.Face(e, q, f); m.Face(t0, f, g); m.Face(t0, g, q); m.Face(t0, q, f);
            }
        }

        // white woolly stars on short stalks, grey-green leaves round their feet
        static void Edelweiss(Sculpt m, int which)
        {
            for (int k = 0; k < 8; k++) Leaf(m, 2.4 * k + which, .008, 0, .004, .098, .55, .7, t => .012 * Math.Sin(Math.PI * Math.Min(1, .15 + .85 * t)), 2, C(.17, .25, .13), C(.36, .43, .27), .1, .85 + .3 * Sculpt.Dice(k, which), .15, 0);
            int n = 4 + which; for (int k = 0; k < n; k++)
            {
                double w = 2.4 * k + which * 1.4, far = k == 0 ? .008 : .045 + .025 * Sculpt.Dice(k, which + 71), h = .085 + .035 * Sculpt.Dice(k, which + 72), x = Math.Cos(w) * far, z = Math.Sin(w) * far, tilt = .35 * far / .07, size = .030 + .008 * Sculpt.Dice(k, 73); double[] P(double a, double r, double y) { double u = Math.Cos(a) * r, v = Math.Sin(a) * r, d = u * Math.Cos(w) + v * Math.Sin(w); return C(x + u, h + y - d * tilt, z + v); }
                var up = C(Math.Cos(w) * tilt, 1, Math.Sin(w) * tilt); int a0 = m.Corner(C(x * .3 - .003, -.005, z * .3), up, C(.20, .30, .14), .8), b0 = m.Corner(C(x * .3 + .003, -.005, z * .3), up, C(.20, .30, .14), .8), e0 = m.Corner(P(0, 0, 0), up, C(.30, .38, .22)); m.Face(a0, b0, e0);
                for (int q = 0; q < 8; q++)
                {
                    double a = 2 * Math.PI * q / 8 + k, r = size * (q % 2 == 0 ? 1 : .74), side = .30; int c = m.Corner(P(a, r * .12, .004), up, WOOL, .82), l = m.Corner(P(a - side, r * .55, .006), up, WOOL, .96), g = m.Corner(P(a + side, r * .55, .006), up, WOOL, 1.0), t = m.Corner(P(a, r, q % 2 == 0 ? -.002 : .004), up, WOOL, 1.06); m.Face(c, l, g); m.Face(l, t, g);
                }
                int mid = m.Count; for (int q = 0; q < 5; q++) m.Corner(P(2 * Math.PI * q / 5, size * .26, .007), up, C(.62, .47, .08), .95); int top = m.Corner(P(0, 0, .014), up, C(.80, .64, .14)); for (int q = 0; q < 5; q++) m.Face(mid + q, mid + (q + 1) % 5, top);
            }
        }
        static readonly double[] WOOL = { .82, .83, .74 };

        // rosettes of thick pointed leaves with red tips, a large one and its daughters
        static void Houseleek(Sculpt m, int which)
        {
            var spots = new[] { (0.0, 0.0, .058), (.082, .022, .040), (-.030, .080, .036), (-.070, -.040, .032), (.035, -.076, .030) }; for (int k = 0; k < 3 + which; k++) { var (x, z, r) = spots[k]; One(x, z, r, k * 7 + which); }
            void One(double x, double z, double r, int seed)
            {
                const int LEAVES = 15; for (int k = 0; k < LEAVES; k++)
                {
                    double inner = (double)k / LEAVES, w = 2.4 * k + seed, co = Math.Cos(w), si = Math.Sin(w), far = r * (1 - .72 * inner), up = r * (.10 + .62 * inner), wide = r * (.24 - .10 * inner), light = .82 + .22 * Sculpt.Dice(k, seed) + .12 * inner; var nor = C(-co * .4 * (1 - inner), 1, -si * .4 * (1 - inner));
                    double[] P(double t, double s, double y) => C(x + co * far * t - si * s, up * (.35 + .65 * t) + y, z + si * far * t + co * s); var green = which == 1 ? C(.24, .42, .20) : C(.16, .38, .13); var red = C(.55, .10, .10);
                    int a = m.Corner(P(.10, 0, -.006), nor, green, .7 * light), l = m.Corner(P(.62, -wide, .002), C(nor[0] + si * .5, 1, nor[2] - co * .5), green, light), g = m.Corner(P(.62, wide, .002), C(nor[0] - si * .5, 1, nor[2] + co * .5), green, light * 1.06), c = m.Corner(P(.60, 0, -.004), nor, green, light * .95), t0 = m.Corner(P(1, 0, r * .10), nor, red, light * 1.1); m.Face(a, l, c); m.Face(a, c, g); m.Face(l, t0, c); m.Face(c, t0, g);
                }
            }
        }

        // a low bush of small dark leaves with bunches of red berries, out of the snow
        static void Cowberry(Sculpt m, int which)
        {
            int n = 9 + which; for (int k = 0; k < n; k++)
            {
                double own = Sculpt.Dice(k, which + 83), w = 2.4 * k + which, co = Math.Cos(w), si = Math.Sin(w), outer = (double)k / n, reach = .03 + .085 * outer, h = .125 - .055 * outer + .02 * own, light = .82 + .32 * own; double[] On(double t) => C(co * reach * t, h * (1.5 * t - .5 * t * t) - .005, si * reach * t);
                var foot = On(0); var tip = On(1); int a0 = m.Corner(C(foot[0] - si * .004, foot[1], foot[2] + co * .004), C(0, 1, 0), C(.16, .09, .05)), b0 = m.Corner(C(foot[0] + si * .004, foot[1], foot[2] - co * .004), C(0, 1, 0), C(.16, .09, .05)), e0 = m.Corner(tip, C(0, 1, 0), C(.20, .12, .06)); m.Face(a0, b0, e0);
                for (int q = 0; q < 6; q++)
                {
                    double t = .38 + .125 * q, a = w + (q % 2 == 0 ? 1.1 : -1.1) + .3 * own, ca = Math.Cos(a), sa = Math.Sin(a), l = .040; var p = On(t); var up = C(ca * .35, 1, sa * .35); var leaf = C(.035, .17, .05);
                    int c = m.Corner(p, up, leaf, .8 * light), u = m.Corner(C(p[0] + ca * l * .55 - sa * .013, p[1] + .010, p[2] + sa * l * .55 + ca * .013), C(up[0] - sa * .4, 1, up[2] + ca * .4), leaf, 1.1 * light), v = m.Corner(C(p[0] + ca * l * .55 + sa * .013, p[1] + .010, p[2] + sa * l * .55 - ca * .013), C(up[0] + sa * .4, 1, up[2] - ca * .4), leaf, 1.25 * light), e = m.Corner(C(p[0] + ca * l, p[1] + .004, p[2] + sa * l), up, leaf, 1.4 * light); m.Face(c, u, v); m.Face(u, e, v);
                }
                if (k % 2 == which % 2) for (int q = 0; q < 3; q++) { double a = 2.1 * q + k, r = .0115; Berry(C(tip[0] + Math.Cos(a) * .012, tip[1] - .004 + .007 * q, tip[2] + Math.Sin(a) * .012), r); }
            }
            void Berry(double[] at, double r)
            {
                var red = C(.70, .025, .03); int from = m.Count; m.Corner(C(at[0], at[1] + r, at[2]), C(0, 1, 0), red, 1.25); for (int s = 0; s < 5; s++) { double a = 2 * Math.PI * s / 5; m.Corner(C(at[0] + Math.Cos(a) * r, at[1], at[2] + Math.Sin(a) * r), C(Math.Cos(a), .15, Math.Sin(a)), red, .95); } m.Corner(C(at[0], at[1] - r, at[2]), C(0, -1, 0), red, .7);
                for (int s = 0; s < 5; s++) { int a = from + 1 + s, b = from + 1 + (s + 1) % 5; m.Face(from, a, b); m.Face(from + 6, a, b); }
            }
        }

        // red bare twigs in a sheaf, each forking once or twice
        static void Dogwood(Sculpt m, int which)
        {
            var red = which == 1 ? C(.62, .16, .04) : C(.55, .045, .045); int n = 7 + which; for (int k = 0; k < n; k++)
            {
                double own = Sculpt.Dice(k, which + 97), w = 2.4 * k + which, co = Math.Cos(w), si = Math.Sin(w), outer = (double)k / n, h = .30 - .07 * outer + .05 * own, lean = .03 + .11 * outer; double[] On(double t) => C(co * (.012 + lean * t * (.6 + .4 * t)), h * t - .01, si * (.012 + lean * t * (.6 + .4 * t)));
                m.Stick(new[] { On(0), On(.5), On(1) }, new[] { .0068, .0052, .0022 }, red, t => .72 + .5 * t, 3);
                for (int q = 0; q < 2; q++) { double t = .45 + .22 * q + .08 * own, a = w + (q == 0 ? 1.2 : -1.1), l = .085 - .02 * q; var p = On(t); m.Stick(new[] { p, C(p[0] + Math.Cos(a) * l * .4, p[1] + l * .55, p[2] + Math.Sin(a) * l * .4), C(p[0] + Math.Cos(a) * l * .62, p[1] + l * 1.15, p[2] + Math.Sin(a) * l * .62) }, new[] { .0042, .0034, .0016 }, red, u => .95 + .35 * u, 3); }
            }
        }
    }
}
