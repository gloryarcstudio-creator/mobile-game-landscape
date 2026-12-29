// Glowing surf at dusk on the atoll (step U359), the prototype's updateLum482 (LUM, lumShore, lumSite, lumOk, lumWave): every 8 s
// until found, the place is looked for: shore points of the atoll (the cell's middle and four quarter points; free ground standing
// .03–.4 over the water), 3 from the hatchlings' nest, 2.5 from the ghost crabs, 2 from the sea krait, the tropicbirds' nest, the
// coconut crab's palm and burrow, the fiddler crabs and the flying foxes' palm, with a way to the sea (as the hatchlings', 16
// tries) whose edge is .4–1.4 out and the edges .7 to either side across it within .45 of it (a straight shore); the edge nearest
// .8 out. By day nothing shows. At dusk (eve .3 or more, the glow growing to full at .6) a wave rolls in every 2.5–4 s (or on
// Wave(), four at most): a curved band 1.6 wide moves 1.4 to the waterline in 1.4 s, dim blue, flares as it breaks (.35 s) and
// fades, leaving 14 glints along the waterline (.6–1.1 s each, twinkling, 60 at most). Added colours over the sea. Shown while
// land 8 is open, the view under 30 and the waterline within 14 of it; it fades in and out. The chronicle and a message on the
// first break seen near at dusk. Looks only.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class GlowingSurf
    {
        public const string CHRON = "lum482";       // «В сумерках у атолла прибой засветился голубым: каждая волна вспыхивала на песке, оставляя мерцающие искорки»
        public const string SEEN_T = "Прибой светится в сумерках";
        public const int NW = 4, NG = 60, PH3 = 100;   // waves and glints at most; the warm lands' first row
        static readonly double[][] SPOTS = { new[] { .5, .5 }, new[] { .25, .25 }, new[] { .75, .25 }, new[] { .25, .75 }, new[] { .75, .75 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0;          // eve
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.lumHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Breaker { public double U, Ph; public bool Br; }
        public sealed class Glint { public double X, Z, T, L; }

        // LUM
        public double K, Chk, X, Z, A, Edge, Ex, Ez, Wt = 2, MaxGlow, Tt;
        public int Sites, Waves, Breaks, Glints;
        public bool Init, Said;
        public List<Breaker> W = new List<Breaker>();
        public List<Glint> G = new List<Glint>();
        public readonly int[] Why = new int[4];     // LUM.why: shore points, away from the other scenes, a way to the sea, straight
        // drawn while Shown: NWave waves at WaveAt [x, y, z, turn about y, size along z, glow], coloured (.12, .75, 1) × glow; NGlint
        // glints at GlintAt [x, y, z, size, brightness], coloured (.2, .85, 1) × brightness; both added (linear colours)
        public bool Shown;
        public int NWave, NGlint;
        public readonly double[][] WaveAt = new double[NW][], GlintAt = new double[NG][];
        // step U765: on Glory's island the shore is drawn beside the cells' edge. Line: how far the drawn one lies from the edge toward the water, at LINE places across the stretch; Roll: how far each wave of
        // WaveAt has come (0..1, from .8 on it is broken). LineOf gives the places of a wave that follows that shore
        public const int LINE = 17; public const double ACROSS = 1.7; public double[] Line; public readonly double[] Roll = new double[NW];
        readonly LandShape land; readonly Lands lands; readonly Hatchlings htc; readonly GhostCrabs ghc; readonly SeaKrait plh; readonly Tropicbirds ftn;
        readonly CoconutCrab kkr; readonly FiddlerCrabs skr; readonly FlyingFoxes fbt;

        public GlowingSurf(LandShape land, Lands lands, Hatchlings htc, GhostCrabs ghc, SeaKrait plh, Tropicbirds ftn, CoconutCrab kkr, FiddlerCrabs skr, FlyingFoxes fbt, int seed = 482)
        {
            this.land = land; this.lands = lands; this.htc = htc; this.ghc = ghc; this.plh = plh; this.ftn = ftn; this.kkr = kkr; this.skr = skr; this.fbt = fbt;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int q = 0; q < NW; q++) WaveAt[q] = new double[6];
            for (int q = 0; q < NG; q++) GlintAt[q] = new double[5];
        }

        // lumShore(x, z): free atoll ground just over the water
        public bool Shore(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            if (land.Region[c] != 8 || land.Bld[c] != 0 || land.BridgeAt[c] != 0 || land.StairCell[c] != 0 || land.Rock[c] != 0 || land.Path[c] != 0
                || land.Obj[c] != 0 || lands.Hidden(c)) return false;
            double y = land.Underfoot(x, z);
            return y >= LandShape.WATER + .03 && y <= LandShape.WATER + .4;
        }

        // lumSite()
        public bool Site()
        {
            Sites++;
            Array.Clear(Why, 0, Why.Length);
            var P = new List<double[]>();
            if (htc.Init) P.Add(new[] { htc.X, htc.Z, 3 });
            if (ghc.Init) P.Add(new[] { ghc.X, ghc.Z, 2.5 });
            if (plh.Init) P.Add(new[] { plh.X, plh.Z, 2 });
            if (ftn.Init) P.Add(new[] { ftn.X, ftn.Z, 2 });
            if (kkr.Init) { P.Add(new[] { kkr.P[0], kkr.P[1], 2 }); P.Add(new[] { kkr.B[0], kkr.B[1], 2 }); }
            if (skr.Init) P.Add(new[] { skr.X, skr.Z, 2 });
            if (fbt.Init) P.Add(new[] { fbt.C.X, fbt.C.Z, 2 });
            double bs = 1e9; double[] best = null; bool page = !Handwork.On(land);
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    if (land.Region[land.Idx(i, j)] != 8) continue;
                    foreach (var o in SPOTS)
                    {
                        double x = i + o[0], z = j + o[1];
                        if (!Shore(x, z)) continue;
                        Why[0]++;
                        if (P.Any(p => TerraMath.JsHypot(x - p[0], z - p[1]) < p[2])) continue;
                        Why[1]++; double luck = TerraMath.Hash(x * 1.3, z * 2.9);
                        for (int q = 0; q < 16; q++)
                        {
                            // step U1083: only an edge with which this place could be the best is looked for; the page counts them all (Why)
                            double most = bs - .01 * luck, a = q * .3927, e = page || most > .7 ? htc.Dir(x, z, a) : htc.Dir(x, z, a, .8 - most, .8 + most);
                            if (e < .4 || e > 1.4) continue;
                            Why[2]++;
                            double px = -Math.Sin(a), pz = Math.Cos(a);
                            double e1 = htc.Dir(x + px * .7, z + pz * .7, a), e2 = htc.Dir(x - px * .7, z - pz * .7, a);
                            if (e1 < 0 || e2 < 0 || Math.Abs(e1 - e) > .45 || Math.Abs(e2 - e) > .45) continue;
                            Why[3]++;
                            double sc = Math.Abs(e - .8) + .2 * (Math.Abs(e1 - e) + Math.Abs(e2 - e)) + .01 * luck;
                            if (sc < bs) { bs = sc; best = new[] { x, z, a, e }; }
                        }
                    }
                }
            if (best == null) { Init = false; return false; }   // «Нет пляжа для светящегося прибоя»
            X = best[0]; Z = best[1]; A = best[2]; Edge = best[3];
            Ex = X + Math.Cos(A) * Edge; Ez = Z + Math.Sin(A) * Edge;
            W = new List<Breaker>(); G = new List<Glint>(); Init = true; Line = land.ArtRevision >= 455 ? Follow() : null;
            return true;
        }

        // along each line across the shore the place next to the edge where the ground goes under the water; a line that finds none takes its neighbour's
        public double[] Follow()
        {
            double ca = Math.Cos(A), sa = Math.Sin(A); var r = new double[LINE]; var ok = new bool[LINE]; int found = 0;
            for (int k = 0; k < LINE; k++)
            {
                double o = (k / (LINE - 1.0) - .5) * ACROSS, best = 9, was = 0; for (int i = 0; i <= 140; i++) { double d = -1.4 + i * .02, h = land.Below(Ex - sa * o + ca * d, Ez + ca * o + sa * d) - LandShape.WATER; if (i > 0 && was >= 0 && h < 0 && Math.Abs(d) < Math.Abs(best)) best = d - .02 * h / (h - was); was = h; }
                if (ok[k] = best < 9) { r[k] = best; found++; }
            }
            if (found == 0) return null; for (int s = 0; s < LINE; s++) for (int k = 0; k < LINE; k++) if (!ok[k]) { int q = k > 0 && ok[k - 1] ? k - 1 : k + 1 < LINE && ok[k + 1] ? k + 1 : -1; if (q >= 0) { r[k] = r[q]; ok[k] = true; } }
            for (int s = 0; s < 3; s++) { var t = (double[])r.Clone(); for (int k = 0; k < LINE; k++) r[k] = (t[Math.Max(0, k - 1)] + 2 * t[k] + t[Math.Min(LINE - 1, k + 1)]) / 4; } return r;
        }
        double Off(double o) { double u = Math.Max(0, Math.Min(LINE - 1.0001, (o / ACROSS + .5) * (LINE - 1))); int k = (int)u; return Line[k] + (Line[k + 1] - Line[k]) * (u - k); }
        // the wave n of WaveAt: LINE places [x, z] along its edge. It comes in bowed and lies along the shore when it breaks, then runs up the sand
        public void LineOf(int n, double[][] at)
        {
            double u = Roll[n], f = Math.Min(1, u / .8), e = 1 - f * f * (3 - 2 * f), up = u > .8 ? .16 * Math.Sin(Math.PI / 2 * (u - .8) / .2) : 0, ca = Math.Cos(A), sa = Math.Sin(A);
            for (int k = 0; k < LINE; k++) { double o = (k / (LINE - 1.0) - .5) * ACROSS, d = Off(o) * (1 - .4 * e) + 1.4 * e + .30 * e * o * o - up * (1 - .5 * Math.Abs(o)) + .03 * Math.Sin(o * 7 + n * 2); at[k][0] = Ex - sa * o + ca * d; at[k][1] = Ez + ca * o + sa * d; }
        }
        // where a glint lies: as far from the drawn shore as from the edge
        public void Lie(double x, double z, out double X, out double Z) { double ca = Math.Cos(A), sa = Math.Sin(A), o = (x - Ex) * -sa + (z - Ez) * ca, d = Off(o); X = x + ca * d; Z = z + sa * d; }

        public bool Ok() => Init && lands.LandOpen(8) && CamDist() < 30 && TerraMath.JsHypot(Ex - CamX(), Ez - CamZ()) < 14;   // lumOk

        // lumWave() (G.lumWave): false with no surf («Нет прибоя»), by day («Прибой светится только в сумерках») or with four waves
        // rolling («Волн и так много»)
        public bool Wave()
        {
            if (!Init || Eve() < .3 || W.Count >= NW) return false;
            W.Add(new Breaker { U = 0, Br = false, Ph = Rand() * 6.283 }); Waves++;
            return true;
        }

        void Hide() { Shown = false; NWave = NGlint = 0; }

        // updateLum482(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(8)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            double eve = Eve(), dk = Math.Max(0, Math.Min(1, (eve - .3) / .3));
            if (!(K > 0) || !Init) { Hide(); return; }
            bool near = CamDist() < 24 && TerraMath.JsHypot(Ex - CamX(), Ez - CamZ()) < 10;
            double ca = Math.Cos(A), sa = Math.Sin(A), px = -sa, pz = ca;
            if (!Hold)
            {
                Tt += d;
                if (eve >= .3) { if ((Wt -= d) <= 0) { Wt = 2.5 + Rand() * 1.5; Wave(); } }
                else Wt = Math.Min(Wt, 1);
                foreach (var w in W)
                {
                    w.U += d / 1.75;
                    if (!w.Br && w.U >= .8)
                    {
                        w.Br = true; Breaks++;
                        for (int q = 0; q < 14 && G.Count < NG; q++)
                        {
                            double o = (Rand() - .5) * 1.5;
                            double gx = Ex + px * o - ca * Rand() * .15, gz = Ez + pz * o - sa * Rand() * .15;
                            G.Add(new Glint { X = gx, Z = gz, T = 0, L = .6 + Rand() * .5 }); Glints++;
                        }
                        if (!Said && near && K > .5 && dk > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                }
                W.RemoveAll(w => !(w.U < 1));
                foreach (var g in G) g.T += d;
                G.RemoveAll(g => !(g.T < g.L));
            }
            Shown = true;
            int n = 0;
            foreach (var w in W)
            {
                double u = w.U, f = Math.Min(1, u / .8), back = 1.4 * (1 - f * f * (3 - 2 * f)) * (u < .8 ? 1 : 0) - (u > .8 ? (u - .8) * .2 : 0);
                double gl = (u < .8 ? .25 + .35 * f * f : Math.Max(0, 1 - (u - .8) / .2) * .85) * dk * K;
                MaxGlow = Math.Max(MaxGlow, gl);
                Roll[n] = u; var o = WaveAt[n++]; o[0] = Ex + ca * back; o[1] = LandShape.WATER + .014; o[2] = Ez + sa * back; o[3] = -A; o[4] = 1 + (u > .8 ? (u - .8) * .6 : 0); o[5] = gl;
            }
            NWave = n;
            n = 0;
            foreach (var g in G)
            {
                double f = 1 - g.T / g.L, tw = .6 + .4 * Math.Sin(Tt * 20 + g.X * 31), b = f * tw * dk * K;
                var o = GlintAt[n++]; o[0] = g.X; o[1] = LandShape.WATER + .02 + .03 * g.T; o[2] = g.Z; o[3] = .6 + .6 * f; o[4] = b;
            }
            NGlint = n;
        }
    }
}
