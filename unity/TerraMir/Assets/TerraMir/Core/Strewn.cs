// Step U783: what lies about where no meadow grows. The sands, the bare hills and the snow of the islands were smooth and empty from shore to shore; now marram grass stands in clumps on the sand,
// pebbles lie in small heaps, shells and driftwood along the water, and through the snow come dry stalks and stones that wear a cap of it. Core/Lawn asks here for the cells that are not green
// (Bare), Runtime/LawnView draws both in one mesh. As with the grass everything follows from the cell alone. A model is in the island's own units, stands at 0, 0, 0, y is up.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Strewn
    {
        public const int MARRAM = 7, PEBBLES = 8, SHELL = 9, WHELK = 10, DRIFT = 11, STALKS = 12, CAPPED = 13, LONE = 14;      // go on from the kinds of Lawn
        public const int MODELS = 7, FEW = 3;          // so many heaps of pebbles, and of every other kind
        const double LEVEL = .11, REACH = .14, DRY = LandShape.WATER + .17, SEA = 1.6, LOW = 1.5;       // as in Lawn; above the wash of the waves; so far from the water and so low lie its gifts

        public Turf Alps;                              // step U1114: with it low grass and small bells grow in the turf of the crags as well
        readonly LandShape land; readonly Func<int, bool> green, hidden; readonly double[] weights = new double[4];
        public Strewn(LandShape land, Func<int, bool> green, Func<int, bool> hidden) { this.land = land; this.green = green; this.hidden = hidden; }

        static double Own(int c, int q) => Sculpt.Dice(c * .37 + 3.1, q * 1.7 + 9.3);

        public bool Lies(int c) => c >= 0 && c < land.N && !green(c) && LandShape.LevelY(land.Heights[c]) > LandShape.WATER && land.Bld[c] == 0 && land.Path[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Obj[c] != Flora.T_BOULDER && land.Obj[c] != Flora.T_ARCH && !hidden(c);

        // whether the turf of the crags may grow in this cell: not on the beach (as Turf.Green for the meadows)
        internal bool Alpine(int c) => Alps != null && (LandShape.LevelY(land.Heights[c]) > Turf.BEACH || land.Heights[c] == 2 && Alps.Dry(c) > .5);

        // whether there is water within so many cells of the place
        bool Near(double x, double z, double far)
        {
            for (int k = 0; k < 8; k++) { double w = Math.PI * k / 4; if (land.SampleY(x + Math.Cos(w) * far, z + Math.Sin(w) * far) < LandShape.WATER) return true; } return false;
        }

        // what lies in this cell, added to the list
        public void Fill(int c, int inPatch, List<Lawn.Sprig> into)
        {
            if (!Lies(c) || land.ByYard(c)) return; int i = c % land.W, j = c / land.W; LandSurface.BayWeights(i + .5, j + .5, weights, land.ArtRevision); bool snow = weights[3] > .5, hill = !snow && weights[2] > .5;
            double clump = Lawn.Noise(i * .31 + 17, j * .31 + 41), heap = Lawn.Noise(i * .43 + 71, j * .43 + 9); bool shore = !snow && land.SampleY(i + .5, j + .5) < LOW && Near(i + .5, j + .5, SEA);
            double ash = Volcano.Ash(land, i + .5, j + .5); bool bare = ash > 0 && TerraMath.JsHypot(i + .5 - Volcano.X0, j + .5 - Volcano.Z0) < Volcano.BLEAK;      // step U972: nothing grows round the crater
            double stoneX = -9, stoneZ = -9; if (snow && (heap > .62 || Own(c, 3) < .07)) Some(land.Heights[c] > 2 ? CAPPED : LONE, 1, 60);      // first the stone: no stalk grows through it (step U953)
            if (bare) { if (Own(c, 3) < .45) Some(PEBBLES, 1 + (int)(Own(c, 4) * 1.5), 60); return; }
            if (clump > (snow ? .62 : hill ? .60 : .52) && !shore) Some(snow ? STALKS : MARRAM, 1 + (int)(Own(c, 1) * 2.8), 20); else if (Own(c, 2) < .06) Some(snow ? STALKS : MARRAM, 1, 20);
            if (!snow && (heap > (hill ? .54 : .66) || Own(c, 3) < .05)) Some(PEBBLES, 1 + (int)(Own(c, 4) * 1.5), 60);
            if (shore) { if (Own(c, 5) < .42) Some(Own(c, 6) < .62 ? SHELL : WHELK, 1 + (int)(Own(c, 7) * 1.6), 100); if (Own(c, 8) < .10) Some(DRIFT, 1, 140); }
            if (hill && Alpine(c)) Meadow();
            // step U1114: between the slabs of the crags, where the shader draws turf
            void Meadow()
            {
                double rock = weights[2], family = Lawn.Noise(i * .27 + 61, j * .27 + 23), sort = Lawn.Noise(i * .19 + 7, j * .19 + 57); int blades = 11, all = blades + (family > .50 ? 4 : 0);
                for (int q = 0; q < all; q++)
                {
                    int s = 200 + q * 5; double x = i + Own(c, s), z = j + Own(c, s + 1); if (land.Obj[c] != 0 && Math.Abs(x - i - .5) + Math.Abs(z - j - .5) < .5) continue; if (land.Stream != null && land.Stream.Wet(x, z)) continue; double y = land.SampleY(x, z); if (y < (land.Heights[c] == 2 ? 1.12 : Turf.BEACH + .04) || !Flat(x, z, y, REACH, .085)) continue;
                    double wx = x + TerraMath.Wdx(x, z), wz = z + TerraMath.Wdz(x, z); if (Crags.Turf(wx, wz, rock) < .05) continue;
                    into.Add(new Lawn.Sprig { X = wx, Y = y, Z = wz, Size = (q < blades ? .52 : .66) + .36 * Own(c, s + 2), Turn = Math.PI * 2 * Own(c, s + 3), Kind = q < blades ? Lawn.GRASS : sort > .5 ? Lawn.BELL : Lawn.BUTTERCUP, Cell = inPatch, Crag = true });
                }
            }
            void Some(int kind, int n, int seed)
            {
                // step U953: what is wide needs a wide level place, or it hangs over the edge of a ledge. A stone looks for one in five places of its cell
                double reach = kind >= CAPPED ? .32 : kind == DRIFT ? .30 : kind == PEBBLES ? .20 : REACH, level = kind >= CAPPED ? .07 : LEVEL;
                for (int q = 0; q < n; q++) for (int again = 0; again < (kind >= CAPPED ? 5 : 1); again++)
                {
                    int s = seed + q * 5; double x = i + .08 + .84 * Own(c, s + again * 50), z = j + .08 + .84 * Own(c, s + 1 + again * 50); if (land.Obj[c] != 0 && Math.Abs(x - i - .5) + Math.Abs(z - j - .5) < .5) continue; if (land.Stream != null && land.Stream.Wet(x, z) || land.Lava != null && land.Lava.Wet(x, z)) continue; double y = land.SampleY(x, z); if (y < DRY || y < DRY + .06 && kind == MARRAM) continue;
                    if (kind == STALKS && Math.Abs(x - stoneX) < .27 && Math.Abs(z - stoneZ) < .27 || !Flat(x, z, y, reach, level)) continue; if (kind >= CAPPED && Elbowroom.Touches(land, x, z, .46)) continue;      // step U977: they lay in the porches of the snowy village
                    if (kind >= CAPPED) { stoneX = x; stoneZ = z; }
                    into.Add(new Lawn.Sprig { X = x + TerraMath.Wdx(x, z), Y = y, Z = z + TerraMath.Wdz(x, z), Size = .75 + .5 * Own(c, s + 2), Turn = Math.PI * 2 * Own(c, s + 3), Wood = 0, Ash = kind == PEBBLES ? ash : 0, Kind = kind, Cell = inPatch }); break;
                }
            }
        }

        // the ground so far round a place is as high as the place itself
        bool Flat(double x, double z, double y, double reach, double level)
        {
            for (int k = 0; k < (reach > REACH ? 8 : 4); k++) { double w = Math.PI * k / (reach > REACH ? 4 : 2); if (Math.Abs(land.SampleY(x + Math.Cos(w) * reach, z + Math.Sin(w) * reach) - y) > level) return false; } return true;
        }

        static readonly Sculpt[] models = new Sculpt[(LONE - MARRAM + 1) * MODELS];
        // one of the models of a kind (null for what grows on the lawn), made once
        public static Sculpt Model(int kind, int which)
        {
            if (kind < MARRAM || kind > LONE) return null; which = ((which % MODELS) + MODELS) % MODELS; if (kind != PEBBLES && which >= FEW) return Model(kind, which % FEW); int at = (kind - MARRAM) * MODELS + which; if (models[at] != null) return models[at]; var m = new Sculpt(new List<double>(), new List<double>(), new List<double>(), new List<int>());
            switch (kind)
            {
                case MARRAM: Clump(m, which, 15, .30, .020, C(.19, .27, .08), C(.56, .58, .20), 2); break;
                case STALKS: Clump(m, which, 7, .21, .013, C(.30, .20, .09), C(.72, .50, .20), 3); break;
                case PEBBLES: { var heap = HEAPS[which]; for (int k = 0; k < heap.GetLength(0); k++) { double w = heap[k, 1] + .4 * Sculpt.Dice(k, which); Stone(m, C(Math.Cos(w) * heap[k, 0], 0, Math.Sin(w) * heap[k, 0]), heap[k, 2] * (.92 + .16 * Sculpt.Dice(which, k)), which * 7 + k, STONES[(which * 2 + (k % 3 == 1 ? 1 : 0)) % STONES.Length], heap[k, 2] > .055); } } break;
                case CAPPED: case LONE: Capped(m, C(0, 0, 0), .16, which + 31, C(.40, .41, .43), 2, kind == CAPPED); if (which != 1) Capped(m, C(.215, 0, .10 - .11 * which), .085, which + 47, C(.45, .455, .47), 1, false); else Stone(m, C(-.10, -.01, .20), .05, which + 59, C(.30, .32, .36)); break;
                case SHELL: Scallop(m, which); break;
                case WHELK: Whelk(m, which); break;
                default: Drift(m, which); break;
            }
            return models[at] = m;
        }
        // how far a corner of a model so high gives way to the wind: what lies does not
        public static double Sway(int kind, double y) => kind == MARRAM ? Math.Max(0, Math.Min(1, y / .32)) : kind == STALKS ? Math.Max(0, Math.Min(.6, y / .4)) : 0;

        static double[] C(params double[] c) => c;
        static readonly double[] SNOW = { .73, .83, .93 };
        // step U1139: how far from the middle, which way and how large each pebble of a heap is. Three heaps of the same three stones lay on every beach; now one lies alone, two lean on each other, five are strewn
        static readonly double[][,] HEAPS =
        {
            new[,] { { 0, 0, .068 }, { .100, .3, .040 }, { .108, 2.7, .034 } }, new[,] { { 0, 0, .076 }, { .108, 1.2, .046 }, { .100, 3.9, .032 }, { .138, 2.3, .025 } }, new[,] { { 0, 0, .084 }, { .122, 4.4, .026 } }, new[,] { { 0, 0, .060 } },
            new[,] { { .020, 0, .040 }, { .092, 1.1, .034 }, { .105, 2.8, .042 }, { .118, 4.5, .028 }, { .142, .1, .022 } }, new[,] { { .052, .6, .060 }, { .058, 3.6, .052 } }, new[,] { { 0, 0, .046 }, { .086, 5.2, .038 }, { .148, 5.0, .029 }, { .098, 2.0, .023 } },
        };
        static readonly double[][] STONES = { C(.42, .38, .34), C(.62, .55, .45), C(.30, .31, .34), C(.50, .33, .22), C(.72, .67, .58) };
        static double[] Mix(double[] a, double[] b, double t) => C(a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t);

        // blades that rise together and bend apart, the outer ones lower, with a few stalks that carry an ear
        static void Clump(Sculpt m, int which, int blades, double high, double wide, double[] foot, double[] tip, int ears)
        {
            for (int k = 0; k < blades; k++)
            {
                double w = 2.4 * k + which * 1.3, own = Sculpt.Dice(k, which + 5), outer = (double)k / blades, h = high * (1.08 - .45 * outer + .18 * (own - .5)), lean = high * (.10 + .62 * outer), r = .012 + .045 * outer, co = Math.Cos(w), si = Math.Sin(w), light = .86 + .28 * own;
                double[] at(double up, double t, double s) => C(co * (r + lean * t) - si * s, up, si * (r + lean * t) + co * s); double[] n(double t) => C(co * .5 * t, 1, si * .5 * t);
                int a = m.Corner(at(-.01, 0, -wide * .5), n(0), foot, light), b = m.Corner(at(-.01, 0, wide * .5), n(0), foot, light), p = m.Corner(at(h * .62, .34, -wide * .42), n(.5), Mix(foot, tip, .55), light), q = m.Corner(at(h * .62, .34, wide * .42), n(.5), Mix(foot, tip, .55), light * 1.05), e = m.Corner(at(h, 1, 0), n(1), tip, light * 1.08);
                m.Face(a, b, p); m.Face(b, q, p); m.Face(p, q, e);
            }
            for (int k = 0; k < ears; k++)
            {
                double w = 2.1 * k + which * 2.2, co = Math.Cos(w), si = Math.Sin(w), h = high * (1.05 + .16 * Sculpt.Dice(k, which)), lean = high * .22; var ear = Mix(tip, C(.62, .40, .15), .7); double[] top = C(co * lean, h, si * lean), mid = C(co * lean * .7, h * .72, si * lean * .7);
                int a = m.Corner(C(co * .01 - si * .004, 0, si * .01 + co * .004), C(0, 1, 0), foot), b = m.Corner(C(co * .01 + si * .004, 0, si * .01 - co * .004), C(0, 1, 0), foot), e = m.Corner(mid, C(0, 1, 0), tip); m.Face(a, b, e);
                m.Stick(new[] { mid, C((mid[0] + top[0]) / 2, (mid[1] + top[1]) / 2, (mid[2] + top[2]) / 2), top }, new[] { .004, .011, .003 }, ear, t => .85 + .3 * t, 4);
            }
        }

        // a stone worn round, lying a little in the ground. Step U1098: its outline swings softly instead of from corner to corner, for on a walk one stands right over it; rows: how many rings, more on the biggest of a heap
        static void Stone(Sculpt m, double[] at, double r, double seed, double[] col, bool big = false)
        {
            int sides = big ? 10 : 8; double turn = Sculpt.Dice(seed, 2) * 6.28, longer = 1.12 + .35 * Sculpt.Dice(seed, 3), h = r * (.72 + .25 * Sculpt.Dice(seed, 4)), p = Sculpt.Dice(seed, 7) * 6.28, q = Sculpt.Dice(seed, 8) * 6.28, lean = .16 * Sculpt.Dice(seed, 9), co = Math.Cos(turn), si = Math.Sin(turn); int from = m.Count, first = m.Tri.Count;
            var rows = big ? new[] { (.96, -.25, .70), (1.0, .28, .95), (.80, .74, 1.05) } : new[] { (.98, -.25, .72), (.88, .52, 1.02) };
            foreach (var (far, y, light) in rows) for (int s = 0; s < sides; s++) { double w = 2 * Math.PI * s / sides; m.Corner(At(w, y, far), C(Math.Cos(w + turn), .3 + y, Math.Sin(w + turn)), col, light * (.95 + .10 * Sculpt.Dice(seed + s, 11))); }
            for (int k = 1; k < rows.Length; k++) for (int s = 0; s < sides; s++) { int a = from + (k - 1) * sides + s, b = from + (k - 1) * sides + (s + 1) % sides; m.Face(a, b, a + sides); m.Face(b, b + sides, a + sides); }
            int last = from + (rows.Length - 1) * sides, top = m.Corner(At(p, 1, .10), C(0, 1, 0), col, 1.12); for (int s = 0; s < sides; s++) m.Face(last + s, last + (s + 1) % sides, top); m.Light(from, first);
            double[] At(double w, double y, double far) { double own = 1 + .07 * Math.Sin(2 * w + p) + .05 * Math.Sin(3 * w + q), x = (Math.Cos(w) * far * own + lean * y * Math.Cos(q)) * r * longer, z = (Math.Sin(w) * far * own + lean * y * Math.Sin(q)) * r; return C(at[0] + x * co - z * si, at[1] + y * h, at[2] + x * si + z * co); }
        }

        // steps U791, U882 and U953: a boulder hewn like the big ones (Core/Boulders), leaning to one side, half sunk in the snow. A pillow of it lies on what looks up and hangs a little over the brow,
        // and round its foot the snow has risen, highest in the lee. fine: as in Boulders.Make; no drift: it lies on the shore below the snow (LONE)
        static void Capped(Sculpt m, double[] at, double r, int seed, double[] col, int fine, bool drift)
        {
            double turn = Sculpt.Dice(seed, 2) * 6.28, longer = 1.12 + .26 * Sculpt.Dice(seed, 3), h = r * (.86 + .26 * Sculpt.Dice(seed, 4)), lee = Sculpt.Dice(seed, 6) * 6.28, lean = .10 + .12 * Sculpt.Dice(seed, 7), co = Math.Cos(turn), si = Math.Sin(turn), p = Sculpt.Dice(seed, 5) * 6.28;
            var box = new List<double>(); foreach (var q in new[] { C(1.1, .33, 0), C(-1.1, .33, 0), C(0, 1, 0), C(0, -.33, 0), C(0, .33, 1.1), C(0, .33, -1.1) }) { box.Add(q[0] * r * longer); box.Add(q[1] * h); box.Add(q[2] * r); }
            var stone = Boulders.Make(box, new[] { 0, 2, 4, 4, 2, 1, 1, 2, 5, 5, 2, 0, 0, 4, 3, 4, 1, 3, 1, 5, 3, 5, 0, 3 }, seed, fine); int all = stone.Shade.Count, from = m.Count; var snow = new double[all];
            double[] Round(double x, double y, double z) => C(x * co - z * si, y, x * si + z * co); double[] Put(double x, double y, double z) { x += lean * Math.Max(0, y) / h * r; return C(at[0] + x * co - z * si, at[1] + y, at[2] + x * si + z * co); }
            for (int k = 0; k < all; k++)
            {
                double x = stone.Pos[k * 3], y = stone.Pos[k * 3 + 1], z = stone.Pos[k * 3 + 2], w = Math.Atan2(z, x); snow[k] = Step(.50, .86, stone.Nor[k * 3 + 1] + .10 * Math.Sin(2 * w + p) + .07 * Math.Sin(5 * w + lee)) * Step(.25, .5, y / h);
                m.Corner(Put(x, y, z), Round(stone.Nor[k * 3], stone.Nor[k * 3 + 1], stone.Nor[k * 3 + 2]), col, stone.Shade[k]);
            }
            foreach (int k in stone.Tri) m.Tri.Add(from + k);
            // its cap: the same skin, lifted where the snow lies and under the stone where it does not, so that the two meet in a soft edge
            var to = new int[all]; for (int k = 0; k < all; k++) to[k] = -1; int cap = m.Count, first = m.Tri.Count;
            for (int t = 0; t < stone.Tri.Count; t += 3)
            {
                if (snow[stone.Tri[t]] + snow[stone.Tri[t + 1]] + snow[stone.Tri[t + 2]] < .02) continue;
                for (int e = 0; e < 3; e++) { int k = stone.Tri[t + e]; if (to[k] < 0) { double up = r * (.20 * snow[k] - .06), a = stone.Nor[k * 3], b = stone.Nor[k * 3 + 1], d = stone.Nor[k * 3 + 2]; to[k] = m.Corner(Put(stone.Pos[k * 3] + a * up, stone.Pos[k * 3 + 1] + (b + .3) * up, stone.Pos[k * 3 + 2] + d * up), Round(a, b, d), SNOW, .80 + .24 * snow[k]); } m.Tri.Add(to[k]); }
            }
            m.Light(cap, first); if (!drift) return;
            // the drift: it leans on the stone and runs out into the snow
            const int SIDES = 18; int ring = m.Count, tris = m.Tri.Count; var rows = new[] { (.80, .30, .24, .86), (1.06, .12, .20, .96), (1.18, .01, .06, 1.02), (1.26, -.30, 0, 1.03) };
            for (int row = 0; row < rows.Length; row++) for (int s = 0; s < SIDES; s++)
            {
                double w = 2 * Math.PI * s / SIDES, side = .5 + .5 * Math.Cos(w - lee), far = rows[row].Item1 + (row > 0 ? .08 * row * side : 0) + .04 * Math.Sin(3 * w + p), y = (rows[row].Item2 + rows[row].Item3 * side) * h; m.Corner(C(at[0] + (Math.Cos(w) * far * longer * co - Math.Sin(w) * far * si) * r, at[1] + y, at[2] + (Math.Cos(w) * far * longer * si + Math.Sin(w) * far * co) * r), C(0, 1, 0), SNOW, rows[row].Item4);
            }
            for (int row = 1; row < rows.Length; row++) for (int s = 0; s < SIDES; s++) { int a = ring + (row - 1) * SIDES + s, b = ring + (row - 1) * SIDES + (s + 1) % SIDES; m.Face(a, b, a + SIDES); m.Face(b, b + SIDES, a + SIDES); }
            m.Light(ring, tris);
        }
        static double Step(double a, double b, double x) { x = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return x * x * (3 - 2 * x); }

        // a fan of ribs, light and dark by turns, that bulges from its hinge
        static void Scallop(Sculpt m, int which)
        {
            double[] pale = which == 0 ? C(.95, .80, .68) : which == 1 ? C(.96, .90, .80) : C(.90, .74, .74), deep = which == 0 ? C(.80, .36, .24) : which == 1 ? C(.78, .56, .34) : C(.62, .30, .38); const int RIBS = 10; const double R = .085; int from = m.Count, first = m.Tri.Count;
            int hinge = m.Corner(C(-R * .72, .012, 0), C(0, 1, 0), deep); for (int row = 0; row < 2; row++) for (int k = 0; k <= RIBS; k++) { double w = (k / (double)RIBS - .5) * 2.5, far = row == 0 ? R * .95 : R * 1.62 * (.90 + .10 * Math.Cos(w * 1.3)), up = k % 2 == 0 ? 0 : .006; m.Corner(C(-R * .72 + Math.Cos(w) * far, (row == 0 ? .040 * Math.Cos(w * .9) : .004) + up, Math.Sin(w) * far), C(0, 1, 0), k % 2 == 0 ? deep : pale, row == 0 ? .98 : 1.05); }
            for (int k = 0; k < RIBS; k++) { int a = from + 1 + k, b = a + RIBS + 1; m.Face(hinge, a, a + 1); m.Face(a, b, a + 1); m.Face(a + 1, b, b + 1); } m.Light(from, first);
            foreach (int s in new[] { -1, 1 }) { int f = m.Count, t = m.Tri.Count, a = m.Corner(C(-R * .78, .014, 0), C(0, 1, 0), pale), b = m.Corner(C(-R * .66, .004, s * R * .40), C(0, 1, 0), pale), e = m.Corner(C(-R * .34, .020, s * R * .20), C(0, 1, 0), pale); m.Face(a, b, e); m.Light(f, t); }
        }

        // a whelk on its side: whorls that get smaller toward the point, dark in their seams
        static void Whelk(Sculpt m, int which)
        {
            double[] col = which == 0 ? C(.90, .72, .52) : which == 1 ? C(.80, .56, .40) : C(.92, .84, .72), seam = Mix(col, C(.34, .18, .12), .6); const int SIDES = 8; int from = m.Count, first = m.Tri.Count; var rows = new List<(double x, double r, bool dark)>(); double x0 = -.075, r0 = .046;
            rows.Add((x0 - .030, .016, false)); for (int k = 0; k < 4; k++) { rows.Add((x0, r0, false)); x0 += r0 * .72; r0 *= .68; rows.Add((x0, r0 * 1.04, true)); }
            foreach (var (x, r, dark) in rows) for (int s = 0; s < SIDES; s++) { double w = 2 * Math.PI * s / SIDES; m.Corner(C(x + .010 * Math.Sin(w), .040 + Math.Sin(w) * r, Math.Cos(w) * r), C(0, Math.Sin(w), Math.Cos(w)), dark ? seam : col); }
            for (int k = 1; k < rows.Count; k++) for (int s = 0; s < SIDES; s++) { int a = from + (k - 1) * SIDES + s, b = from + (k - 1) * SIDES + (s + 1) % SIDES; m.Face(a, b, a + SIDES); m.Face(b, b + SIDES, a + SIDES); }
            int tip = m.Corner(C(x0 + r0 * .9, .040, 0), C(1, 0, 0), seam); for (int s = 0; s < SIDES; s++) m.Face(from + (rows.Count - 1) * SIDES + s, from + (rows.Count - 1) * SIDES + (s + 1) % SIDES, tip); m.Light(from, first);
        }

        // a branch that the sea has worn smooth and bleached
        static void Drift(Sculpt m, int which)
        {
            var wood = Mix(C(.46, .36, .26), C(.60, .52, .42), which * .4); double l = .30 + .05 * which, bow = .05 * (which - 1); m.Stick(new[] { C(-l, .020, bow), C(-l * .4, .034, -bow * .4), C(l * .3, .036, .02), C(l * .8, .050, bow + .03), C(l * 1.05, .075, bow + .07) }, new[] { .034, .038, .031, .020, .009 }, wood, t => .92 + .16 * Math.Sin(t * 9 + which), 7);
            m.Stick(new[] { C(l * .05, .040, .01), C(l * .30, .085, -.075), C(l * .48, .15, -.115) }, new[] { .019, .014, .006 }, wood, t => .95 + .15 * t, 6); if (which == 2) m.Stick(new[] { C(-l * .45, .030, .01), C(-l * .52, .05, .09), C(-l * .42, .055, .15) }, new[] { .016, .012, .005 }, wood, t => .95 + .1 * t, 6);
        }
    }
}
