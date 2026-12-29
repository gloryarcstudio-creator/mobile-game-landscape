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

        static readonly Sculpt[] models = new Sculpt[(TORCH - FERN + 1) * MODELS]; static readonly Barks.Coat[] cards = new Barks.Coat[(TORCH - FERN + 1) * MODELS];
        // step U1016: which corners of a model lie where in the picture of the leaves (Core/Fronds)
        public static Barks.Coat Cards(int kind, int which) => Model(kind, which) == null ? null : cards[(kind - FERN) * MODELS + ((which % MODELS) + MODELS) % MODELS];
        // one of the models of a kind (null for any other kind), made once
        public static Sculpt Model(int kind, int which)
        {
            if (kind < FERN || kind > TORCH) return null; which = ((which % MODELS) + MODELS) % MODELS; int at = (kind - FERN) * MODELS + which; if (models[at] != null) return models[at]; var m = new Sculpt(new List<double>(), new List<double>(), new List<double>(), new List<int>()); var on = cards[at] = new Barks.Coat();
            switch (kind)
            {
                case FERN: Fern(m, on, which); break;
                case MONSTERA: Monstera(m, on, which); break;
                case CALADIUM: Caladium(m, on, which); break;
                case HELICONIA: Heliconia(m, on, which); break;
                case AGAVE: Agave(m, which); break;
                case PEAR: Pear(m, which); break;
                case BARREL: Barrel(m, which); break;
                case HEATHER: Heather(m, which); break;
                case EDELWEISS: Edelweiss(m, which); break;
                case HOUSELEEK: Houseleek(m, which); break;
                case COWBERRY: Cowberry(m, which); break;
                case DOGWOOD: Dogwood(m, which); break;
                case TORCH: Torch(m, on, which); break;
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

        // step U1016: a leaf that is a card with a picture on it (Core/Fronds). Its stalk leaves the root the way w and goes so far out and up; the blade goes on so far, first as steep as `up`, bent down by `droop` at its end, half: half its
        // width; behind: how much of its length lies behind the end of the stalk; fold: how much its sides stand up (or hang) beside the rib
        static void Card(Sculpt m, Barks.Coat cards, int kind, double w, double from, double reach, double rise, double length, double half, double up, double droop, int rows, double[] foot, double[] tip, double light, double fold, double behind = 0)
        {
            double co = Math.Cos(w), si = Math.Sin(w), step = length / rows, u = from + reach - Math.Cos(up) * length * behind, y = rise - Math.Sin(up) * length * behind; int was = -1;
            for (int k = 0; k <= rows; k++)
            {
                double t = (double)k / rows, a = up - droop * Math.Max(0, t - behind), nu = -Math.Sin(a), ny = Math.Cos(a), lift = half * fold; if (ny < 0) { nu = -nu; ny = -ny; } var col = Mix(foot, tip, t); int first = m.Count;
                for (int s = 1; s >= -1; s--) { int at = m.Corner(C(co * (u + nu * lift * Math.Abs(s)) - si * half * s, y + ny * lift * Math.Abs(s), si * (u + nu * lift * Math.Abs(s)) + co * half * s), C(co * nu + si * s * fold * 1.6, ny + .30, si * nu - co * s * fold * 1.6), col, light); Fronds.At(kind, s, t, out double pu, out double pv); cards.Add(at, pu, pv); }
                if (was >= 0) { m.Face(was, was + 1, first); m.Face(was + 1, first + 1, first); m.Face(was + 1, was + 2, first + 1); m.Face(was + 2, first + 2, first + 1); } was = first; double next = up - droop * Math.Max(0, t + .5 / rows - behind); u += Math.Cos(next) * step; y += Math.Sin(next) * step;
            }
        }
        // the stalk of a large leaf, to where its blade begins
        static void Stem(Sculpt m, double w, double from, double reach, double rise, double[] c, double light, double thick = 1, bool plain = false)
        {
            double co = Math.Cos(w), si = Math.Sin(w); if (plain) m.Stick(new[] { C(co * from, -.01, si * from), C(co * (from + reach), rise, si * (from + reach)) }, new[] { .010 * thick, .006 * thick }, c, t => light * (.75 + .25 * t), 3); else m.Stick(new[] { C(co * from, -.01, si * from), C(co * (from + reach * .45), rise * .55, si * (from + reach * .45)), C(co * (from + reach), rise, si * (from + reach)) }, new[] { .011 * thick, .009 * thick, .006 * thick }, c, t => light * (.75 + .25 * t), 4);
        }

        static void Fern(Sculpt m, Barks.Coat cards, int which)
        {
            int n = 9 + which; for (int k = 0; k < n; k++)
            {
                double own = Sculpt.Dice(k, which + 3), young = k >= n - 3 ? 1 : 0, w = 2.4 * k + which, size = 1 - .10 * own;
                Card(m, cards, Fronds.FERN, w, 0, .010, .005, (.36 - .08 * young) * size, .088 * size, 1.06 + .26 * young, 1.75 - .6 * young, 4, C(.050, .22, .030), C(.17, .47, .075), 1.02 + .30 * own, -.22);
            }
        }

        static void Monstera(Sculpt m, Barks.Coat cards, int which)
        {
            var c = C(.030, .19, .042); int n = 6 + which; for (int k = 0; k < n; k++)
            {
                double own = Sculpt.Dice(k, which + 11), inner = (double)k / n, w = 2.4 * k + which * 1.7, size = .92 + .2 * own, light = 1.0 + .3 * own, reach = .10 - .05 * inner, rise = .11 + .14 * inner; Stem(m, w, .01, reach, rise, C(.045, .22, .05), light);
                Card(m, cards, Fronds.MONSTERA, w, .01, reach, rise, .245 * size, .112 * size, .50, 1.55 - .3 * inner, 3, c, C(.060, .32, .050), light, .16, Fronds.LOBES);
            }
        }

        static void Caladium(Sculpt m, Barks.Coat cards, int which)
        {
            double[] pink = which == 0 ? C(.70, .19, .29) : which == 1 ? C(.82, .62, .58) : C(.58, .08, .18), green = C(.05, .25, .06); int n = 11;
            for (int k = 0; k < n; k++)
            {
                double own = Sculpt.Dice(k, which + 23), inner = (double)k / n, w = 2.4 * k + which, co = Math.Cos(w), si = Math.Sin(w), reach = .135 - .11 * inner, rise = .055 + .15 * inner, size = .066 + .020 * own, dip = .85 - .45 * inner, light = .98 + .24 * own; var up = C(co * Math.Sin(dip), Math.Cos(dip) + .3, si * Math.Sin(dip));
                int a0 = m.Corner(C(co * .01 - si * .005, -.01, si * .01 + co * .005), up, green, .7), b0 = m.Corner(C(co * .01 + si * .005, -.01, si * .01 - co * .005), up, green, .7), e0 = m.Corner(C(co * reach, rise, si * reach), up, pink, .8); m.Face(a0, b0, e0);
                Card(m, cards, Fronds.HEART, w, 0, reach, rise, 2.12 * size, .82 * size, -dip + .25, .75, 3, pink, pink, light, .14, Fronds.STALK);
            }
        }

        static void Heliconia(Sculpt m, Barks.Coat cards, int which)
        {
            int n = 5 + which % 2; for (int k = 0; k < n; k++)
            {
                double own = Sculpt.Dice(k, which + 31), w = 2.4 * k + which * 1.1, size = .88 + .24 * own, light = 1.0 + .26 * own; Stem(m, w, .012, .035, .10 + .05 * own, C(.06, .27, .045), light, 1, true);
                Card(m, cards, Fronds.LONG, w, .012, .035, .10 + .05 * own, .32 * size, .072 * size, 1.25, 1.05 + .5 * own, 4, C(.045, .23, .034), C(.12, .40, .052), light, .24);
            }
            for (int k = 0; k < 1 + which % 2; k++)      // the bracts, one on this side and one on that, the lowest the largest
            {
                double w = 1.2 + 2.9 * k + which, co = Math.Cos(w), si = Math.Sin(w), high = .30 - .05 * k; var red = which == 2 ? C(.80, .20, .02) : C(.66, .025, .03); var tip = C(.90, .58, .05);
                double[] On(double t) => C(co * (.02 + .10 * t * t), high * t, si * (.02 + .10 * t * t)); m.Stick(new[] { On(0), On(.5), On(1) }, new[] { .008, .007, .003 }, Mix(red, C(.10, .30, .05), .5), t => .8 + .3 * t, 4);
                for (int q = 0; q < 6; q++)
                {
                    // step U1120: each a little boat that bends up to its point, red along its keel and golden at its rims (they were four-sided spikes)
                    double t = .45 + .105 * q, side = q % 2 == 0 ? 1 : -1, l = .084 * (1.05 - .09 * q); var p = On(t); double ox = -si * side, oz = co * side; int was = -1; var rim = Mix(red, tip, .16);
                    for (int z = 0; z < 3; z++)
                    {
                        double f = z * .36, deep = (z == 0 ? .015 : z == 1 ? .022 : .016) * (l / .084), half = z == 0 ? .005 : z == 1 ? .0135 : .009, u = l * f, y = l * (.10 * f + .62 * Math.Pow(f, 1.8)); int a = m.Corner(C(p[0] + ox * u, p[1] + y - deep * .5, p[2] + oz * u), Sculpt.Unit(C(ox * .4, .8, oz * .4)), red, 1.0);
                        foreach (int e in new[] { 1, -1 }) m.Corner(C(p[0] + ox * u + co * half * e, p[1] + y + deep * .5, p[2] + oz * u + si * half * e), Sculpt.Unit(C(ox * .2 + co * .7 * e, .75, oz * .2 + si * .7 * e)), z == 2 ? Mix(rim, tip, .55) : rim, e > 0 ? 1.22 : 1.08);
                        if (was >= 0) { m.Face(was, was + 1, a + 1); m.Face(was, a + 1, a); m.Face(was, a, a + 2); m.Face(was, a + 2, was + 2); } was = a;
                    }
                    int end = m.Corner(C(p[0] + ox * l, p[1] + l * .74, p[2] + oz * l), Sculpt.Unit(C(ox * .3, 1, oz * .3)), tip, 1.10); m.Face(was, was + 1, end); m.Face(was, end, was + 2);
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
        static void Torch(Sculpt m, Barks.Coat cards, int which)
        {
            var foot = C(.035, .150, .030); var tip = C(.120, .400, .060); var deep = which == 1 ? C(.82, .16, .22) : which == 2 ? C(.86, .42, .44) : C(.74, .045, .20); var pale = which == 1 ? C(.96, .60, .50) : which == 2 ? C(.96, .90, .80) : C(.93, .38, .52); var stem = C(.10, .26, .05);
            for (int k = 0; k < 7; k++) { double own = Sculpt.Dice(k, which + 131); double light = 1.0 + .30 * own; Stem(m, 2.4 * k + which, .012, .022, .045 + .030 * own, foot, light, .6, true); Card(m, cards, Fronds.LONG, 2.4 * k + which, .012, .022, .045 + .030 * own, .215 + .050 * own, .036, 1.25 - .35 * own, 1.15, 3, foot, tip, light, .22); }
            for (int f = 0; f < 3; f++)
            {
                double own = Sculpt.Dice(f, which + 141), w = 2.2 * f + which * 1.3, co = Math.Cos(w), si = Math.Sin(w), lean = .030 + .045 * own, h = f == 0 ? .345 : .235 + .070 * own, size = f == 0 ? 1.1 : .86 + .2 * own, x = co * (.012 + lean), z = si * (.012 + lean), light = .90 + .16 * own;
                for (int s = 0; s < 2; s++) { double r = .0045, ax = s == 0 ? -si * r : co * r, az = s == 0 ? co * r : si * r; var n = Sculpt.Unit(C(s == 0 ? co : -si, .5, s == 0 ? si : co)); int a = m.Corner(C(co * .012 - ax, -.01, si * .012 - az), n, stem, .8), b = m.Corner(C(co * .012 + ax, -.01, si * .012 + az), n, stem, .8), d = m.Corner(C(x + ax, h, z + az), n, stem), e = m.Corner(C(x - ax, h, z - az), n, stem); m.Face(a, b, d); m.Face(a, d, e); }
                Bloom(m, cards, C(x, h, z), size, f == 2 && which != 1, own * 3 + f, deep, pale, light);
            }
        }

        // Step U1120: the flower of the torch ginger. It was a star of paper kites; now it is a cup of waxy bracts (Fronds.BRACT) in four rings: the outer ones bow down, the next stand out, the inner ones close round the
        // heart. A bud is still shut: only the inner rings, longer, with a few small bracts below.
        static void Bloom(Sculpt m, Barks.Coat cards, double[] at, double size, bool bud, double turn, double[] deep, double[] pale, double light)
        {
            var open = new[] { (7, .000, .004, .45, 1.55, .058, .0205, .00), (6, .006, .006, .85, 1.10, .052, .0190, .50), (5, .012, .006, 1.22, .55, .046, .0165, .25), (3, .016, .003, 1.46, -.25, .040, .0155, .60) };
            var shut = new[] { (5, .000, .004, .75, 1.20, .030, .0130, .00), (5, .006, .005, 1.36, -.15, .046, .0160, .50), (4, .012, .004, 1.52, -.30, .050, .0145, .20) };
            // the small true flowers in the middle, golden
            if (!bud) { int top = m.Corner(C(at[0], at[1] + .046 * size, at[2]), C(0, 1, 0), C(.96, .74, .20), light), rim = m.Count; for (int s = 0; s < 5; s++) { double a = 2 * Math.PI * s / 5 + turn; m.Corner(C(at[0] + Math.Cos(a) * .0125 * size, at[1] + .036 * size, at[2] + Math.Sin(a) * .0125 * size), Sculpt.Unit(C(Math.Cos(a) * .5, 1, Math.Sin(a) * .5)), C(.90, .50, .10), light); } for (int s = 0; s < 5; s++) m.Face(top, rim + s, rim + (s + 1) % 5); }
            int ring = 0; var rings = bud ? shut : open; foreach (var (many, up, r, steep, droop, l, half, shift) in rings)
            {
                double inner = (double)ring++ / (rings.Length - 1); for (int k = 0; k < many; k++)
                {
                    double own = Sculpt.Dice(k + ring * 9, turn), a = 2 * Math.PI * (k + shift) / many + turn + .22 * (own - .5), ca = Math.Cos(a), sa = Math.Sin(a), bright = light * (.92 + .16 * own) * (1 - .14 * inner), u = r, y = up, s0 = steep + .24 * (own - .5); int rows = inner > 0 || bud ? 2 : 3, was = -1;
                    for (int q = 0; q <= rows; q++)
                    {
                        double t = (double)q / rows, tilt = s0 - droop * t * t, nu = -Math.Sin(tilt), ny = Math.Cos(tilt); if (ny < 0) { nu = -nu; ny = -ny; } var col = Mix(deep, pale, .10 + .75 * t * t); int first = m.Count;
                        // seen as a round thing: its bracts take the light from where they look to and from above
                        for (int s = -1; s <= 1; s += 2) { int c = m.Corner(C(at[0] + (ca * u - sa * half * s) * size, at[1] + (y + half * .22) * size, at[2] + (sa * u + ca * half * s) * size), Sculpt.Unit(C(ca * (.55 + nu * .4) - sa * .35 * s, ny * .6 + .55 + .45 * inner, sa * (.55 + nu * .4) + ca * .35 * s)), col, bright); Fronds.At(Fronds.BRACT, s, t, out double pu, out double pv); cards.Add(c, pu, pv); }
                        if (was >= 0) { m.Face(was, was + 1, first); m.Face(was + 1, first + 1, first); } was = first; double next = s0 - droop * Math.Pow(t + .5 / rows, 2); u += Math.Cos(next) * l / rows; y += Math.Sin(next) * l / rows;
                    }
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

        // a low bush of small glossy leaves, dark green and here and there bronze, with bunches of red berries, out of the snow; step U1117: the leaves are oval and folded along their middle, the berries round
        static void Cowberry(Sculpt m, int which)
        {
            int n = 9 + which; for (int k = 0; k < n; k++)
            {
                double own = Sculpt.Dice(k, which + 83), w = 2.4 * k + which, co = Math.Cos(w), si = Math.Sin(w), outer = (double)k / n, reach = .03 + .085 * outer, h = .125 - .055 * outer + .02 * own, light = .82 + .32 * own; double[] On(double t) => C(co * reach * t, h * (1.5 * t - .5 * t * t) - .005, si * reach * t);
                var foot = On(0); var tip = On(1); int a0 = m.Corner(C(foot[0] - si * .004, foot[1], foot[2] + co * .004), C(0, 1, 0), C(.16, .09, .05)), b0 = m.Corner(C(foot[0] + si * .004, foot[1], foot[2] - co * .004), C(0, 1, 0), C(.16, .09, .05)), e0 = m.Corner(tip, C(0, 1, 0), C(.20, .12, .06)); m.Face(a0, b0, e0);
                for (int q = 0; q < 6; q++)
                {
                    double t = .38 + .125 * q, a = w + (q % 2 == 0 ? 1.1 : -1.1) + .3 * own, dice = Sculpt.Dice(k * 7 + q, which + 91); Oval(On(t), Math.Cos(a), Math.Sin(a), .034 + .012 * dice, dice < .20 ? C(.200, .085, .030) : dice < .42 ? C(.085, .175, .035) : C(.030, .150, .050), light * (.85 + .3 * Sculpt.Dice(k * 7 + q, which + 92)));
                }
                if (k % 2 == which % 2) for (int q = 0; q < 3; q++) { double a = 2.1 * q + k, r = .0105 + .002 * Sculpt.Dice(k + q, which + 93); Berry(C(tip[0] + Math.Cos(a) * .013, tip[1] - .004 + .008 * q, tip[2] + Math.Sin(a) * .013), r); }
            }
            // l: how long; two halves that rise from the middle, each with its own light
            void Oval(double[] p, double ca, double sa, double l, double[] c, double light)
            {
                double[] At(double u, double v) => C(p[0] + ca * l * u - sa * l * v, p[1] + l * (.42 * u - .34 * u * u + .30 * Math.Abs(v)), p[2] + sa * l * u + ca * l * v);
                foreach (int s in new[] { -1, 1 }) { var up = C(ca * .25 + sa * s * .45, 1, sa * .25 - ca * s * .45); double own = light * (s < 0 ? .92 : 1.18); int a = m.Corner(At(0, 0), up, c, own * .80), b = m.Corner(At(.32, .25 * s), up, c, own), d = m.Corner(At(.72, .22 * s), up, c, own * 1.12), e = m.Corner(At(1, 0), up, c, own * 1.30), f = m.Corner(At(.55, 0), up, c, own * 1.25); m.Face(a, b, f); m.Face(b, d, f); m.Face(d, e, f); }
            }
            void Berry(double[] at, double r)
            {
                const int N = 6; var red = C(.62, .022, .028); int from = m.Count; m.Corner(C(at[0], at[1] + r, at[2]), C(0, 1, 0), red, 1.45); foreach (int row in new[] { 0, 1 }) for (int s = 0; s < N; s++) { double a = 2 * Math.PI * (s + .5 * row) / N, y = row == 0 ? .52 : -.38, f = Math.Sqrt(1 - y * y); m.Corner(C(at[0] + Math.Cos(a) * r * f, at[1] + r * y, at[2] + Math.Sin(a) * r * f), C(Math.Cos(a) * f, y, Math.Sin(a) * f), red, row == 0 ? 1.12 : .74); }
                m.Corner(C(at[0], at[1] - r, at[2]), C(0, -1, 0), red, .5); int end = from + 1 + 2 * N; for (int s = 0; s < N; s++) { int q = (s + 1) % N, a = from + 1 + s, b = from + 1 + q, d = from + 1 + N + s, e = from + 1 + N + q; m.Face(from, b, a); m.Face(a, b, d); m.Face(b, e, d); m.Face(d, e, end); }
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
