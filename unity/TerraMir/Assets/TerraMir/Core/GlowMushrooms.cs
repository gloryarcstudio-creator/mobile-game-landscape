// Glowing mushrooms in the warm land's forest (step U297), the prototype's updateGlm420 (GLM, glmCell, glmScan): when the view moves
// over 2.5 or every 4 s, the warm land's cells within 9 of the view that are free ground on the open side of a forest edge (no tree
// in the 8 cells around, at least 2 trees two cells away: nearer, the crowns would hide them) and pass a fixed hash under .6 each get a
// clump of 3–5 mushrooms (1.2–2.1 times their size, a little tilted) at fixed spots, at most 72: a pale stem, a pale mint cap and
// over it a glowing mint shell that at dusk shines up to .95 and breathes slowly, with a faint mint glow on the ground under each
// clump (at most 40). At dusk spores (at most 24) rise slowly from the clumps, drift and fade. Shown while land 7 is open, the view
// under 30 and within 32 of the forest (30, 114); it fades in and out. The chronicle and a message when first seen near at dusk.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class GlowMushrooms
    {
        public const string CHRON = "glm420";       // «В сумерках в лесу Тёплой земли засветились мятные грибы, и над ними поплыли светящиеся споры»
        public const string SEEN_T = "В лесу Тёплой земли светятся грибы";
        public const int N = 72, NR = 40, ND = 24, PH3 = 100;   // GLM_N, glmR's and glmD's counts; the warm lands' first row
        public static readonly int GLOW = 0x7dffd2, SPORE = 0xa8ffe4;   // glmG's and glmR's colour, glmD's
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0;          // eve
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.glmHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Spore { public double X, Z, Y, Age, L, Ph; }

        // GLM
        public double K, Cx = -99, Cz = -99, Chk, SpT = .3, Tt;
        public int Scans;
        public bool Said;
        public readonly List<int> Cells = new List<int>();
        public readonly List<Spore> Sp = new List<Spore>();
        // drawn: NMush mushrooms (stem, cap and glowing shell) at MushAt [x, y, z, 0, tilt about x, about z, size], the shells while
        // GlowShown at opacity GlowA; NRing glows on the ground at RingAt [x, y, z, 1] while RingShown at RingA; NSpore spores at
        // SporeAt [x, y, z, size]
        public int NMush, NRing, NSpore;
        public bool GlowShown, RingShown;
        public double GlowA, RingA;
        public readonly double[][] MushAt = new double[N][], RingAt = new double[NR][], SporeAt = new double[ND][];
        readonly LandShape land; readonly Lands lands;

        public GlowMushrooms(LandShape land, Lands lands, int seed = 420)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) MushAt[k] = new double[7];
            for (int k = 0; k < NR; k++) RingAt[k] = new double[4];
            for (int k = 0; k < ND; k++) SporeAt[k] = new double[4];
        }

        // glmCell(i, j)
        public bool Cell(int i, int j)
        {
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            if (!(land.Region[c] == 7 && !land.Hot(c) && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0
                  && land.Path[c] == 0 && land.Obj[c] == 0 && !lands.Hidden(c)) || TerraMath.Hash(i * 1.7, j * 2.9) >= .6) return false;
            int nr = 0, ed = 0;
            for (int b = -2; b <= 2; b++)
                for (int a = -2; a <= 2; a++)
                {
                    if (!land.Inb(i + a, j + b) || land.Obj[land.Idx(i + a, j + b)] != Flora.T_TREE) continue;
                    if (Math.Abs(a) <= 1 && Math.Abs(b) <= 1) nr++; else ed++;
                }
            return nr == 0 && ed >= 2;
        }

        // glmScan()
        public void Scan()
        {
            double tx = CamX(), tz = CamZ(); Cx = tx; Cz = tz; Scans++;
            int ci = (int)Math.Floor(tx), cj = (int)Math.Floor(tz), w = land.W;
            Cells.Clear();
            for (int j = Math.Max(PH3, cj - 9); j <= Math.Min(land.H - 2, cj + 9); j++)
                for (int i = Math.Max(1, ci - 9); i <= Math.Min(w - 2, ci + 9); i++)
                    if (TerraMath.JsHypot(i + .5 - tx, j + .5 - tz) < 9 && Cell(i, j)) Cells.Add(land.Idx(i, j));
            int n = 0, nr = 0;
            foreach (int c in Cells)
            {
                int i = c % w, j = c / w, cnt = 3 + (int)Math.Floor(TerraMath.Hash(i * 3.3, j * .7) * 3);
                double ox = i + .25 + .5 * TerraMath.Hash(i * 5.1, j * 1.3), oz = j + .25 + .5 * TerraMath.Hash(i * .9, j * 4.7);
                if (nr < NR) { var o = RingAt[nr++]; o[0] = ox + TerraMath.Wdx(ox, oz); o[1] = land.SampleY(ox, oz) + .012; o[2] = oz + TerraMath.Wdz(ox, oz); o[3] = 1; }
                for (int q = 0; q < cnt && n < N; q++)
                {
                    double a = q * 2.4 + TerraMath.Hash(i + q, j) * 1.5, r = .06 + .13 * TerraMath.Hash(i * q + 1.3, j + q * 2.1), x = ox + Math.Cos(a) * r, z = oz + Math.Sin(a) * r,
                           y = land.SampleY(x, z), sc = 1.2 + .9 * TerraMath.Hash(i + q * 3.1, j * 1.9), px = x + TerraMath.Wdx(x, z), pz = z + TerraMath.Wdz(x, z), tilt = (TerraMath.Hash(i * 2 + q, j * 3) - .5) * .3;
                    var o = MushAt[n++]; o[0] = px; o[1] = y - .005; o[2] = pz; o[3] = 0; o[4] = tilt; o[5] = tilt * .7; o[6] = sc;
                }
            }
            NMush = n; NRing = nr;
        }

        // updateGlm420(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7))
            {
                if (NMush > 0 || Sp.Count > 0) { Cells.Clear(); Sp.Clear(); K = 0; NMush = NRing = NSpore = 0; }
                return;
            }
            bool on = CamDist() < 30 && TerraMath.JsHypot(CamX() - 30, CamZ() - 114) < 32;
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0)) { NMush = NRing = NSpore = 0; Cx = -99; return; }
            if ((Chk -= d) <= 0 || TerraMath.JsHypot(CamX() - Cx, CamZ() - Cz) > 2.5) { Chk = 4; Scan(); }
            double kk = K, m = ReducedMotion ? 0 : 1, dusk = TerraMath.SStep(.25, .75, Eve());
            if (!Hold) Tt += d * m;
            GlowA = kk * dusk * (.75 + .2 * Math.Sin(Tt * 1.3)); GlowShown = dusk > .01;
            RingA = kk * dusk * (.22 + .08 * Math.Sin(Tt * 1.3)); RingShown = dusk > .01;
            if (!Hold)
            {
                if (dusk > .3 && Cells.Count > 0 && (SpT -= d) <= 0)
                {
                    SpT = .15 + Rand() * .3;
                    if (Sp.Count < ND)
                    {
                        int c = Cells[(int)Math.Floor(Rand() * Cells.Count)], i = c % land.W, j = c / land.W;
                        double x = i + .25 + .5 * TerraMath.Hash(i * 5.1, j * 1.3) + (Rand() - .5) * .2;
                        double z = j + .25 + .5 * TerraMath.Hash(i * .9, j * 4.7) + (Rand() - .5) * .2;
                        var s = new Spore { X = x, Z = z, Y = .08, Age = 0 };
                        s.L = 2.5 + Rand() * 1.5; s.Ph = Rand() * 6.28;
                        Sp.Add(s);
                    }
                }
                for (int q = Sp.Count - 1; q >= 0; q--)
                {
                    var p = Sp[q]; p.Age += d; p.Y += .12 * d; p.X += Math.Sin(Tt * 1.7 + p.Ph) * .05 * d; p.Z += Math.Cos(Tt * 1.3 + p.Ph) * .05 * d;
                    if (p.Age > p.L) Sp.RemoveAt(q);
                }
            }
            int n = 0;
            foreach (var p in Sp)
            {
                double f = p.Age / p.L, sc = kk * dusk * Math.Sin(Math.PI * f) * (.8 + .3 * Math.Sin(Tt * 5 + p.Ph));
                if (sc < .05) continue;
                var o = SporeAt[n++]; o[0] = p.X + TerraMath.Wdx(p.X, p.Z); o[1] = land.SampleY(p.X, p.Z) + p.Y; o[2] = p.Z + TerraMath.Wdz(p.X, p.Z); o[3] = sc;
            }
            NSpore = n;
            if (!Said && Eve() > .6 && CamDist() < 22 && Cells.Count >= 2)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
            }
        }
    }
}
