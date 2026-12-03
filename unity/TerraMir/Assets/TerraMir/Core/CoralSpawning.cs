// Coral spawning in the atoll's lagoon at dusk (step U363), the prototype's updateKnr486 (KNR, knrSite, knrOk, knrWave): each time
// the lagoon's cells change and there is no place yet (or it has left the lagoon), the place is looked for among the lagoon's coral
// clumps (the reef's branching, brain and fan corals, read back from their matrices, so at single precision) .3–1.6 under the
// surface: the clump with the most such clumps within 1 (at least 6, less 6 for each unit it lies deeper than .9), 1 from the clam,
// the anemone, the cleaner station, the seahorses and the garden eels; its nearest 10 clumps spawn. By day nothing shows. At dusk
// (eve .3 or more) a spawning wave runs every 14–20 s (or on Wave()): each clump starts within 2 s and for 6 s lets out pink, peach
// and cream bundles (2.5 a second, 200 at most) that rise .15–.22 a second with a little wobble; at the surface half of them stay
// as a pink slick (260 at most, drawn over the water) that drifts .04 a second down the wind and fades in 20–28 s; by day it fades
// five times as fast. Shown with the reef, the view under 30 and the place within 14 of it; it fades in and out. The chronicle and
// a message on the first wave seen near. Looks only.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class CoralSpawning
    {
        public const string CHRON = "knr486";       // «В сумерках кораллы в лагуне атолла разом выпустили тысячи крошечных розовых шариков: они поднялись к поверхности, как снег наоборот, и растеклись по воде розовой дорожкой»
        public const string SEEN_T = "Нерест кораллов в лагуне";
        public const int BN = 200, SN = 260;        // KNR_BN, KNR_SN
        public static readonly int[] COL = { 0xff3d7f, 0xff6a3d, 0xff5fa2, 0xffb03a };   // KNR_COL
        public static int BundleCol(int k) => COL[k % 4];                                   // knrB's colour k
        public static int SlickCol(int k) => COL[(k * 3) % 4 == 2 ? 0 : (k * 3) % 4];       // knrS's colour k
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0;          // eve
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.knrHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Clump { public double X, Y, Z, Dl, E; }
        public sealed class Bundle { public double X, Y, Z, V, Ph; }
        public sealed class Slick { public double X, Z, Vx, Vz, A, L, Ry; }

        // KNR
        public double K, X, Z, Wa, T = 3, U, MaxRise = -9, MaxOff, Tt;
        public int Sites, N, Waves, Bundles, Surfaced, MaxSlick;
        public bool Init, Said, Spawning;          // Spawning: KNR.st is 'spawn'
        public List<Clump> C = new List<Clump>();
        public List<Bundle> B = new List<Bundle>();
        public List<Slick> S = new List<Slick>();
        public readonly int[] Why = new int[4];     // KNR.why: clumps, at depth, away from the other scenes, dense
        // drawn while Shown: NBundle bundles at BundleAt [x, y, z, size], bundle k coloured BundleCol(k), unlit; NSlick slick spots at
        // SlickAt [x, y, z, size x, size z] (size y 1), spot k coloured SlickCol(k), see-through (.78), over the water
        public bool Shown;
        public int NBundle, NSlick;
        public readonly double[][] BundleAt = new double[BN][], SlickAt = new double[SN][];
        List<int> seen;                             // KNR.ref
        readonly LandShape land; readonly CoralReef krl; readonly ReefShark akl; readonly GiantClam trd; readonly ClownFish amf; readonly CleanerStation chs;
        readonly Seahorses kon; readonly GardenEels gel;

        public CoralSpawning(LandShape land, CoralReef krl, ReefShark akl, GiantClam trd, ClownFish amf, CleanerStation chs, Seahorses kon, GardenEels gel, int seed = 486)
        {
            this.land = land; this.krl = krl; this.akl = akl; this.trd = trd; this.amf = amf; this.chs = chs; this.kon = kon; this.gel = gel;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < BN; k++) BundleAt[k] = new double[4];
            for (int k = 0; k < SN; k++) SlickAt[k] = new double[5];
        }

        static double F32(double v) => (float)v;    // a value read back from an instance matrix

        // knrSite()
        public bool Site()
        {
            Sites++;
            Array.Clear(Why, 0, Why.Length);
            var A = new List<double[]>();
            for (int kind = 0; kind < 3; kind++)
                for (int k = 0; k < krl.NCoral[kind]; k++)
                {
                    var o = krl.CoralAt[kind][k]; double x = F32(o[0]), y = F32(o[1]), z = F32(o[2]);
                    Why[0]++;
                    if (LandShape.WATER - y < .3 || LandShape.WATER - y > 1.6 || !akl.In(x, z)) continue;
                    Why[1]++;
                    A.Add(new[] { x, y, z });
                }
            var P = new List<double[]>();
            if (trd != null && trd.Init) P.Add(new[] { trd.X, trd.Z });
            if (amf != null && amf.Init) P.Add(new[] { amf.X, amf.Z });
            if (chs != null && chs.Init) P.Add(new[] { chs.X, chs.Z });
            if (kon != null && kon.Init) P.Add(new[] { kon.X, kon.Z });
            if (gel != null && gel.Init) P.Add(new[] { gel.Cx, gel.Cz });
            double bs = -1; double[] best = null; List<double[]> bestN = null;
            foreach (var a in A)
            {
                if (P.Any(p => TerraMath.JsHypot(a[0] - p[0], a[2] - p[1]) < 1)) continue;
                Why[2]++;
                var Nn = A.Where(b => TerraMath.JsHypot(b[0] - a[0], b[2] - a[2]) <= 1).ToList();
                if (Nn.Count < 6) continue;
                Why[3]++;
                double sc = Nn.Count - 6 * Math.Max(0, LandShape.WATER - a[1] - .9) + .01 * TerraMath.Hash(a[0] * 1.7, a[2] * 2.3);
                if (sc > bs) { bs = sc; best = a; bestN = Nn; }
            }
            if (best == null) { Init = false; return false; }   // «Нет кораллов для нереста»
            X = best[0]; Z = best[2]; N = bestN.Count;
            var srt = bestN.OrderBy(p => TerraMath.JsHypot(p[0] - best[0], p[2] - best[2])).ToList();   // a stable sort, as Array.sort
            C = srt.Take(10).Select(p => new Clump { X = p[0], Y = p[1] + .07, Z = p[2] }).ToList();
            Wa = TerraMath.Hash(X * .7, Z * .9) * 6.283; B = new List<Bundle>(); S = new List<Slick>(); Spawning = false; T = 3; Init = true;
            return true;
        }

        public bool Ok() => Init && krl.Ok() && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // knrOk

        // knrWave() (G.knrWave): false with no corals («Нет кораллов для нереста»), by day («Кораллы нерестятся только в сумерках») or
        // with a wave already running («Нерест уже идёт»)
        public bool Wave()
        {
            if (!Init || Eve() < .3 || Spawning) return false;
            Spawning = true; U = 0; Waves++;
            foreach (var c in C) { c.Dl = Rand() * 2; c.E = Rand(); }
            return true;
        }

        void Hide() { Shown = false; NBundle = NSlick = 0; }

        // updateKnr486(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!ReferenceEquals(krl.Cells, seen))
            {
                seen = krl.Cells;
                if (krl.Cells.Count == 0) Init = false; else if (!Init || !akl.In(X, Z)) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double W0 = LandShape.WATER, eve = Eve();
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10, day = eve < .25;
            if (!Hold)
            {
                Tt += d; double tt = Tt;
                if (!Spawning) { if (eve >= .3) { if ((T -= d) <= 0) Wave(); } else T = Math.Min(T, 3); }
                else
                {
                    U += d; double u = U;
                    foreach (var c in C)
                        if (u > c.Dl && u < c.Dl + 6)
                        {
                            c.E += d * 2.5;
                            while (c.E >= 1 && B.Count < BN)
                            {
                                c.E--; double a = Rand() * 6.283, r = Rand() * .05;
                                var b = new Bundle { X = c.X + Math.Cos(a) * r, Y = c.Y, Z = c.Z + Math.Sin(a) * r };
                                b.V = .15 + Rand() * .07; b.Ph = Rand() * 6.283;
                                B.Add(b); Bundles++;
                            }
                        }
                    if (!Said && near && K > .5 && u > 2) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    if (u >= 8.5) { Spawning = false; T = 6 + Rand() * 5; }
                }
                double wx = Math.Cos(Wa) * .04, wz = Math.Sin(Wa) * .04;
                var keep = new List<Bundle>();
                foreach (var b in B)
                {
                    b.Y += b.V * d; b.X += Math.Cos(tt * 1.7 + b.Ph) * .02 * d; b.Z += Math.Sin(tt * 1.3 + b.Ph) * .02 * d;
                    if (b.Y >= W0 - .02)
                    {
                        Surfaced++;
                        if (Rand() < .5 && S.Count < SN)
                        {
                            var p = new Slick { X = b.X, Z = b.Z, Vx = (Rand() - .5) * .02 };
                            p.Vz = (Rand() - .5) * .02; p.L = 20 + Rand() * 8; p.Ry = Rand() * 3;
                            S.Add(p);
                        }
                    }
                    else { MaxRise = Math.Max(MaxRise, b.Y - W0); keep.Add(b); }
                }
                B = keep;
                foreach (var p in S) { p.A += d * (day ? 5 : 1); p.X += (wx + p.Vx) * d; p.Z += (wz + p.Vz) * d; MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(p.X - X, p.Z - Z)); }
                S.RemoveAll(p => !(p.A < p.L)); MaxSlick = Math.Max(MaxSlick, S.Count);
            }
            Shown = true;
            int n = 0;
            foreach (var b in B) { var o = BundleAt[n++]; o[0] = b.X; o[1] = b.Y; o[2] = b.Z; o[3] = K; }
            NBundle = n;
            n = 0;
            foreach (var p in S)
            {
                double f = Math.Min(1, p.A / 1.5) * Math.Min(1, (p.L - p.A) / 5), sc = K * f * (.8 + .6 * Math.Min(1, p.A / 10));
                if (sc <= .01) continue;
                var o = SlickAt[n++]; o[0] = p.X; o[1] = W0 + .02; o[2] = p.Z; o[3] = sc * 1.3; o[4] = sc;
            }
            NSlick = n;
        }
    }
}
