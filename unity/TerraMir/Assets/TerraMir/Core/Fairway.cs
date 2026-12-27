// Step U935: the buoys of the fairway. Once the pier stands and the trade ship has a way to it, pairs of buoys mark that way: red ones to the left of who comes in, green ones to the right, as at sea. They rock on the waves, and in the
// evening their lamps blink one gate after another, from the open sea to the pier. The page has none.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Fairway : ResidentScene
    {
        public static readonly string[] MADE = { "own_buoy_red", "own_buoy_green" };
        public const int GATES = 5; public const double LAMP = .505, SIZE = 1.15, PERIOD = 3.4, FLASH = .7;      // how high the lamp is over the water; one round of the lamps and how long a lamp burns in it, in seconds
        const int FIRST = 3, STEP = 7; const double ASIDE = 1.55, APART = 2.2;       // the first gate so many cells before the berth, the others so many further; how far from the ship's way
        public struct Buoy { public double X, Z; public bool Red; public int Gate; }
        public const double RINGS = 4.5;               // so long a buoy rocks after a touch, and its bell rings (step U974)

        protected override string Hook => "fwy935";
        public readonly List<Buoy> Buoys = new List<Buoy>(); public readonly Part Red, Green;
        public Func<List<int>> Way = () => null;       // the ship's way over the cells, from the open sea to the berth
        public Func<int, bool> Sea = c => false;       // a boat can go there
        double wait, rung = 1e9; int ringing = -1, strokes; long was = -1; readonly double[] at = new double[16];

        public Fairway(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 935) : base(land, lands, sites, folk, seed)
        {
            X = Z = -1e3; Red = NewPart(MADE[0], GATES, true); Green = NewPart(MADE[1], GATES, true);
            for (int k = 0; k < GATES * 2; k++) { var l = NewLight(0xffffff, false); l.Size = 1.5; l.Own = true; }
        }

        // open water there and in the four cells beside it, all of it deep enough for a boat
        public static bool Free(LandShape land, Func<int, bool> sea, double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j) || !sea(land.Idx(i, j))) return false;
            foreach (var d in DIRS) if (!land.Inb(i + d[0], j + d[1]) || !sea(land.Idx(i + d[0], j + d[1]))) return false; return true;
        }

        // the buoys of a way: a gate every few cells, counted from the berth; where only one side is free there is one buoy, where none is there is no gate
        public static void Mark(LandShape land, Func<int, bool> sea, IReadOnlyList<int> way, List<Buoy> to)
        {
            to.Clear(); if (way == null || way.Count < 6) return; int gate = 0;
            for (int k = way.Count - 1 - FIRST; k >= 2 && gate < GATES; k -= STEP)
            {
                int a = way[Math.Max(0, k - 3)], b = way[Math.Min(way.Count - 1, k + 3)]; double dx = b % land.W - a % land.W, dz = b / land.W - a / land.W, l = Math.Sqrt(dx * dx + dz * dz); if (l < 1e-6) continue; dx /= l; dz /= l; bool any = false;
                foreach (bool red in new[] { true, false }) foreach (double aside in new[] { ASIDE, ASIDE + .8, ASIDE - .4 })
                {
                    double s = red ? -aside : aside, x = way[k] % land.W + .5 - dz * s, z = way[k] / land.W + .5 + dx * s; if (!Free(land, sea, x, z)) continue; bool near = false;      // to the right of (dx, dz) is (−dz, dx)
                    foreach (var o in to) near |= Hyp(o.X - x, o.Z - z) < APART; foreach (int c in way) near |= Hyp(c % land.W + .5 - x, c / land.W + .5 - z) < 1.05; if (near) continue; to.Add(new Buoy { X = x, Z = z, Red = red, Gate = gate }); any = true; break;
                }
                if (any) gate++;
            }
        }

        // how bright the lamps of a gate are at a moment, 0..1: the gate farthest out first
        public static double Blink(double t, int gate) { double w = t - (GATES - 1 - gate) * .32; w -= Math.Floor(w / PERIOD) * PERIOD; return w >= FLASH ? 0 : SStep(0, .10, w) * (1 - SStep(FLASH - .34, FLASH, w)); }

        // step U974: a touch rocks a buoy, and its bell rings four times, each time softer. False: it is ringing already, or there is none
        public bool Knock(int k) { if (k < 0 || k >= Buoys.Count || k == ringing && rung < 1.2) return false; ringing = k; rung = 0; strokes = 0; return true; }
        // where the middle of a buoy is over the water
        public double[] Middle(int k) => new[] { Buoys[k].X, WaterY() + .28 * SIZE, Buoys[k].Z };
        // a bell of bronze: its tone, the third over it and the strike that dies at once
        void Bell(double loud, bool red) { double f = red ? 587 : 659; Beep(f, 1.5, .030 * loud, "sine", f); Beep(f * 2.4, .8, .012 * loud, "sine", f * 2.4); Beep(f * 4.1, .22, .008 * loud, "triangle", f * 4.1); }

        // what the way depends on: the land and what is built on it
        long Shape() { long h = 17; for (int c = 0; c < land.N; c += 1) h = h * 31 + land.Heights[c] * 3 + (land.Bld[c] != 0 ? 1 : 0) + (land.BridgeAt[c] != 0 ? 2 : 0); return h * 31 + (sites.List.Exists(b => b.T == "pier" && b.Done) ? 1 : 0); }

        public override void Update(double dt, double t)
        {
            if ((wait -= dt) <= 0) { wait = Buoys.Count == 0 ? 1 : 3; long now = Shape(); if (now != was || Buoys.Count == 0) { was = now; Mark(land, Sea, Way(), Buoys); } }
            Hide(); foreach (var l in Lights) l.On = false; double eve = EveNow, dark = SStep(.12, .45, eve), rough = 1 + .8 * Wet; int n = 0, at0 = -1;
            if (ringing >= Buoys.Count) ringing = -1; if (ringing >= 0) { rung += dt; if (strokes < 4 && rung >= strokes * .62) { Bell(1 - .22 * strokes, Buoys[ringing].Red); strokes++; } if (rung > RINGS) ringing = -1; }
            foreach (var b in Buoys)
            {
                at0++; if (lands.Hidden(land.Idx((int)b.X, (int)b.Z))) continue; double p = b.X * 1.7 + b.Z * 2.3, y = WaterY() + .022 * rough * Math.Sin(t * 1.25 + p), rx = .075 * rough * Math.Sin(t * 1.05 + p * 1.3), rz = .06 * rough * Math.Sin(t * .83 + p * .7); bool rings = at0 == ringing; if (rings) { double swing = .30 * Math.Exp(-.95 * rung) * SStep(0, .3, rung); rx += swing * Math.Sin(rung * 5.07); rz += swing * .4 * Math.Sin(rung * 5.07 + .9); }
                M4.Into(at, M4.T(b.X, y, b.Z), M4.RX(rx), M4.RZ(rz)); (b.Red ? Red : Green).Put(at, M4.RY(p), M4.S(SIZE, SIZE, SIZE)); var l = Lights[n++]; double on = rings ? Math.Max(dark, .5) * Math.Max(Blink(t, b.Gate), Math.Exp(-1.1 * rung)) : dark * Blink(t, b.Gate); if (on <= .01) continue;
                double h = LAMP * SIZE; l.On = true; l.Colour = b.Red ? 0xff5a3c : 0x4dff9a; l.X = at[12] + at[4] * h; l.Y = at[13] + at[5] * h; l.Z = at[14] + at[6] * h; l.Alpha = on; l.Power = .9 * on;
            }
        }
    }

    public static partial class Herds
    {
        static readonly double[] BUOYRED = { .62, .055, .030 }, BUOYGREEN = { .030, .33, .150 }, BUOYWHITE = { .80, .77, .68 }, BUOYWEED = { .070, .12, .055 };

        // a float with a white band and weed under the water line, a frame of four legs, the mark on top (a can for the left side, a cone for the right one) and the lamp over it
        static void Buoy(Sculpt m, double[] c, bool can)
        {
            Turn(m, new[,] { { 0, -.110 }, { .095, -.100 }, { .150, -.045 }, { .162, .006 }, { .162, .006 }, { .160, .036 }, { .150, .060 }, { .150, .060 }, { .070, .076 }, { 0, .080 } }, 20, (k, w) => k < 4 ? Mix(BUOYWEED, c, k / 4.0) : k < 5 ? Lit(c, .9) : k < 7 ? BUOYWHITE : Lit(c, 1.05));
            for (int k = 0; k < 4; k++) { double w = Math.PI * (.25 + .5 * k), x = Math.Cos(w), z = Math.Sin(w); m.Stick(new[] { C(.108 * x, .062, .108 * z), C(.064 * x, .235, .064 * z), C(.030 * x, .400, .030 * z) }, new[] { .0095, .0085, .0080 }, Lit(c, .85), t => .9 + .15 * t, 6); }
            Ornaments.Hoop(m, C(0, .225, 0), .0590, .0730, Lit(BUOYWHITE, .9), 14); Orb(m, C(0, .082, 0), .040, .018, .040, y => Lit(WROUGHT, 1.6), 12, 5);
            if (can) Turn(m, new[,] { { 0, .300 }, { .056, .300 }, { .056, .300 }, { .056, .395 }, { .056, .395 }, { 0, .402 } }, 16, (k, w) => k < 2 ? Lit(c, .7) : Lit(c, 1.1)); else Turn(m, new[,] { { 0, .290 }, { .070, .290 }, { .070, .290 }, { .016, .402 }, { .016, .402 }, { 0, .408 } }, 16, (k, w) => k < 2 ? Lit(c, .7) : Lit(c, 1.1));
            Turn(m, new[,] { { .026, .400 }, { .026, .436 }, { .026, .436 }, { .020, .442 } }, 12, (k, w) => Lit(WROUGHT, 1.9)); Orb(m, C(0, .470, 0), .024, .034, .024, y => Lit(Mix(BUOYWHITE, c, .35), 1.05 + .2 * y), 12, 8); Turn(m, new[,] { { .030, .496 }, { .030, .502 }, { .030, .502 }, { 0, .522 } }, 12, (k, w) => Lit(WROUGHT, 1.7));
        }
        static void RedBuoy(Sculpt m) => Buoy(m, BUOYRED, true);
        static void GreenBuoy(Sculpt m) => Buoy(m, BUOYGREEN, false);
    }
}
