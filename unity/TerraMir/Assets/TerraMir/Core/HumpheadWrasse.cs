// A humphead wrasse on the atoll's outer reef (step U367), the prototype's updateNpl490 (NPL, nplReef, nplSite, nplOk, nplCrunch):
// each time the lagoon's cells change and there is none yet, the place is looked for: points on a .5 grid within 14 of the
// lagoon's middle on the reef (as the yellow tangs', but .3–.65 deep), .4–2 from the nearest atoll ground over the water (as the
// barracudas'), 3 from the tangs, 2.5 from the glowing surf's waterline, the squid, the barracudas and the tropicbirds' dive point,
// 2 from the sea krait, the hatchlings' nest and the ghost crabs, 3 from the spinner dolphins, the sunfish, the tuna, the
// shearwaters, the sailfish and the men-of-war; its path runs along the reef band: the reef points within 1.8 (.25 grid, .5 nearer
// the other scenes allowed) binned by their angle round the lagoon's middle (.05 rad, in each bin the one nearest .45 deep), in
// order of angle, kept .35 apart; at least 4 points, each step under .9 with reef halfway, the ends 1.5 apart; more reef points
// and path points first. The wrasse (green-blue, a big hump, thick lips, dark lines on the face, its tail swaying) swims .18 a
// second up and down the path .1 under the surface, turning 1.2 rad a second; three small yellow fish trail behind it. Every
// 9–13 s (or on Crunch()) it stops, noses down (.45) and crunches an urchin (1.6 s): 12 white and pink bits drift off. Shown with
// the reef, the view under 30 and the place within 14 of it; it fades in and out. The chronicle and a message on the first crunch
// seen near. Looks and sound.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class HumpheadWrasse
    {
        public const string CHRON = "npl490";       // «У внешнего рифа атолла медленно проплыла огромная зелёно-синяя рыба-наполеон с горбом на лбу, а за ней три жёлтые рыбки; она остановилась и с хрустом разгрызла морского ежа»
        public const string SEEN_T = "Рыба-наполеон грызёт морского ежа";
        public const double SIZE = 1;               // NPL_S
        public const int NB = 14;                   // the bits at most
        public static int BitCol(int k) => k % 3 != 0 ? 0xf4ece4 : 0xff9ab0;   // nplD's colour k
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.nplHold)
        public Func<string, bool> ChronOnce;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, slide, delay)
        public event Action<string, float> Toast;

        public sealed class Follower { public int I; public double X, Y, Z, H; }
        public sealed class Bit { public double X, Y, Z, Vx, Vy, Vz, L; }

        // NPL
        public double K, X, Z, Fx, Fy, Fz, H, P, V, T = 10, U, MaxOff, MinDep = 9, Tt;
        public int Sites, N, Wi, Dir = 1, Moves, Crunches, Bits;
        public bool Init, Said, Crunching;          // Crunching: NPL.st is 'crunch'
        public List<double[]> L = new List<double[]>();
        public List<Follower> F = new List<Follower>();
        public List<Bit> D = new List<Bit>();
        public readonly int[] Why = new int[5];     // NPL.why: points, reef, by the ground, off the other scenes, a path
        // drawn while Shown: the wrasse at BodyAt [x, y, z, turn about y, about z, about x, size] (Euler YZX), its tail on it moved .25
        // back and turned TailA about y; NFollow yellow fish at FollowAt (the same layout); NBit bits at BitAt [x, y, z, size], bit k
        // coloured BitCol(k), unlit
        public bool Shown;
        public int NFollow, NBit;
        public double TailA;
        public readonly double[] BodyAt = new double[7];
        public readonly double[][] FollowAt = new double[3][], BitAt = new double[NB][];
        List<int> seen;                             // NPL.ref
        readonly LandShape land; readonly CoralReef krl; readonly YellowTangs tng; readonly Barracudas brc; readonly SeaKrait plh; readonly Hatchlings htc;
        readonly GhostCrabs ghc; readonly GlowingSurf lum; readonly Squid sqd; readonly Tropicbirds ftn; readonly SpinnerDolphins vrt; readonly Sunfish mol;
        readonly Tuna tun; readonly Shearwaters brv; readonly Sailfish slf; readonly ManOWars fzl;

        public HumpheadWrasse(LandShape land, CoralReef krl, YellowTangs tng, Barracudas brc, SeaKrait plh, Hatchlings htc, GhostCrabs ghc, GlowingSurf lum, Squid sqd,
            Tropicbirds ftn, SpinnerDolphins vrt, Sunfish mol, Tuna tun, Shearwaters brv, Sailfish slf, ManOWars fzl, int seed = 490)
        {
            this.land = land; this.krl = krl; this.tng = tng; this.brc = brc; this.plh = plh; this.htc = htc; this.ghc = ghc; this.lum = lum; this.sqd = sqd;
            this.ftn = ftn; this.vrt = vrt; this.mol = mol; this.tun = tun; this.brv = brv; this.slf = slf; this.fzl = fzl;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 3; k++) FollowAt[k] = new double[7];
            for (int k = 0; k < NB; k++) BitAt[k] = new double[4];
        }

        // nplReef(x, z)
        public bool Reef(double x, double z) => tng.Reef(x, z) && LandShape.WATER - land.SampleY(x, z) >= .3;

        static long JsRound(double v) => (long)Math.Floor(v + .5);   // Math.round

        // nplSite()
        public bool Site() => Site(false) || land.ArtRevision >= 455 && Site(true);

        // Step U901: under the smooth bottom of the sea (U897) the reef's band is wide in one place and broken in the next, and the page's rule (a point for every bit of the angle round the lagoon) found no path
        // there at all: no wrasse on the whole atoll. When the rule finds nothing, the path is the longest way through the reef's points about a place, from neighbour to neighbour.
        static List<double[]> Channel(List<double[]> reef, double x, double z)
        {
            const int R = 9, W = 2 * R + 1; var at = new int[W * W]; for (int k = 0; k < reef.Count; k++) at[Spot(reef[k], x, z, R, W)] = k + 1;
            var from = new int[W * W]; var line = new List<int>(); var best = new List<double[]>(); var done = new bool[reef.Count];
            int Far(int start)   // the point farthest from start on foot; from: the way back
            {
                Array.Clear(from, 0, from.Length); line.Clear(); line.Add(start); from[start] = -1;
                for (int q = 0; q < line.Count; q++)
                    for (int v = -1; v <= 1; v++)
                        for (int u = -1; u <= 1; u++) { int c = line[q] + v * W + u; if (at[c] > 0 && from[c] == 0) { from[c] = line[q]; line.Add(c); } }
                return line[line.Count - 1];
            }
            for (int k = 0; k < reef.Count; k++)
            {
                if (done[k]) continue; int a = Far(Spot(reef[k], x, z, R, W)); foreach (int c in line) done[at[c] - 1] = true;
                int b = Far(a); var way = new List<double[]>();
                for (int c = b; c != -1; c = from[c]) { var p = reef[at[c] - 1]; if (way.Count == 0 || c == a || TerraMath.JsHypot(way[way.Count - 1][0] - p[0], way[way.Count - 1][1] - p[1]) >= .35) way.Add(new[] { p[0], p[1] }); }
                if (way.Count > best.Count) best = way;
            }
            return best;
        }
        static int Spot(double[] p, double x, double z, int r, int w) => ((int)Math.Round((p[1] - z) / .25) + r) * w + (int)Math.Round((p[0] - x) / .25) + r;

        bool Site(bool loose)
        {
            Sites++;
            double bs = 1e9; double[] best = null; List<double[]> bestL = null; int bestN = 0;
            Array.Clear(Why, 0, Why.Length);
            if (krl.Lc == null) { Init = false; return false; }   // «Нет атолла»
            var c0 = krl.Lc; var LD = brc.LandPts();
            var Pp = new List<double[]>();
            if (tng.Init) Pp.Add(new[] { tng.X, tng.Z, 3 });
            if (lum.Init) Pp.Add(new[] { lum.Ex, lum.Ez, 2.5 });
            if (sqd.Init) Pp.Add(new[] { sqd.X, sqd.Z, 2.5 });
            if (brc.Init) Pp.Add(new[] { brc.X, brc.Z, 2.5 });
            if (ftn.Init) Pp.Add(new[] { ftn.Sx, ftn.Sz, 2.5 });
            if (plh.Init) Pp.Add(new[] { plh.X, plh.Z, 2 });
            if (htc.Init) Pp.Add(new[] { htc.X, htc.Z, 2 });
            if (ghc.Init) Pp.Add(new[] { ghc.X, ghc.Z, 2 });
            if (vrt.Init) Pp.Add(new[] { vrt.X, vrt.Z, 3 });
            if (mol.Init) Pp.Add(new[] { mol.X, mol.Z, 3 });
            if (tun.Init) Pp.Add(new[] { tun.X, tun.Z, 3 });
            if (brv.Init) Pp.Add(new[] { brv.X, brv.Z, 3 });
            if (slf.Init) Pp.Add(new[] { slf.X, slf.Z, 3 });
            if (fzl.Init) Pp.Add(new[] { fzl.X, fzl.Z, 3 });
            for (int b = -28; b <= 28; b++)
                for (int a = -28; a <= 28; a++)
                {
                    double x = c0[0] + a * .5, z = c0[1] + b * .5;
                    Why[0]++;
                    if (!Reef(x, z)) continue;
                    Why[1]++;
                    double ml = 99; foreach (var p in LD) ml = Math.Min(ml, TerraMath.JsHypot(p[0] - x, p[1] - z));
                    if (ml < .4 || ml > 2) continue;
                    Why[2]++;
                    if (Pp.Any(p => TerraMath.JsHypot(x - p[0], z - p[1]) < p[2])) continue;
                    Why[3]++;
                    var Nn = new List<double[]>();
                    for (int v = -8; v <= 8; v++)
                        for (int u = -8; u <= 8; u++)
                        {
                            double px = x + u * .25, pz = z + v * .25;
                            if (TerraMath.JsHypot(px - x, pz - z) <= 1.8 && Reef(px, pz) && !Pp.Any(p => TerraMath.JsHypot(px - p[0], pz - p[1]) < p[2] - .5))
                                Nn.Add(new[] { px, pz, Math.Atan2(pz - c0[1], px - c0[0]) });
                        }
                    double t0 = Math.Atan2(z - c0[1], x - c0[0]);
                    var bins = new Dictionary<long, double[]>();
                    foreach (var p in Nn)
                    {
                        double da = p[2] - t0; da = Math.Atan2(Math.Sin(da), Math.Cos(da));
                        long k = JsRound(da / .05); double e = Math.Abs(LandShape.WATER - land.SampleY(p[0], p[1]) - .45);
                        if (!bins.TryGetValue(k, out var o) || e < o[3]) bins[k] = new[] { p[0], p[1], da, e };
                    }
                    var Ls = bins.Values.OrderBy(p => p[2]).ToList();
                    var L2 = new List<double[]>();
                    foreach (var p in Ls) if (L2.Count == 0 || TerraMath.JsHypot(p[0] - L2[L2.Count - 1][0], p[1] - L2[L2.Count - 1][1]) >= .35) L2.Add(p);
                    var Lp = L2.Select(p => new[] { p[0], p[1] }).ToList();
                    if (loose) Lp = Channel(Nn, x, z);
                    if (Lp.Count < 4) continue;
                    bool okL = true;
                    for (int q = 0; q + 1 < Lp.Count && okL; q++)
                    {
                        var A = Lp[q]; var B = Lp[q + 1];
                        if (TerraMath.JsHypot(A[0] - B[0], A[1] - B[1]) > .9 || !tng.Reef((A[0] + B[0]) / 2, (A[1] + B[1]) / 2)) okL = false;
                    }
                    if (!okL) continue;
                    double span = TerraMath.JsHypot(Lp[0][0] - Lp[Lp.Count - 1][0], Lp[0][1] - Lp[Lp.Count - 1][1]);
                    if (span < 1.5) continue;
                    Why[4]++;
                    double sc = -Nn.Count - 3 * Lp.Count + .01 * TerraMath.Hash(x * 1.3, z * 2.7);
                    if (sc < bs) { bs = sc; best = new[] { x, z }; bestL = Lp; bestN = Nn.Count; }
                }
            if (best == null) { Init = false; return false; }   // «Нет рифа для рыбы-наполеона»
            X = best[0]; Z = best[1]; L = bestL; N = bestN; Wi = 1; Dir = 1; Fx = L[0][0]; Fz = L[0][1]; Fy = LandShape.WATER - .1; H = Math.Atan2(L[1][1] - Fz, L[1][0] - Fx);
            F = new List<Follower>();
            for (int i = 0; i < 3; i++) F.Add(new Follower { I = i, X = Fx, Z = Fz, Y = Fy, H = H });
            D = new List<Bit>(); Crunching = false; T = 10; Init = true;
            return true;
        }

        public bool Ok() => Init && krl.Ok() && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // nplOk

        // nplCrunch() (G.nplCrunch): false with no wrasse («Нет рыбы-наполеона») or with an urchin already being crunched («Рыба уже
        // грызёт ежа»)
        public bool Crunch()
        {
            if (!Init || Crunching) return false;
            Crunching = true; U = 0; Crunches++;
            return true;
        }

        void Hide() { Shown = false; NFollow = NBit = 0; }

        // updateNpl490(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!ReferenceEquals(krl.Cells, seen))
            {
                seen = krl.Cells;
                if (krl.Cells.Count == 0) Init = false; else if (!Init) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K, W0 = LandShape.WATER;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d; double tt = Tt;
                if (!Crunching)
                {
                    V += (.18 - V) * Math.Min(1, d * 2); P += (0 - P) * Math.Min(1, d * 3);
                    if ((T -= d) <= 0) { T = 9 + Rand() * 4; Crunch(); }
                }
                else
                {
                    U += d; V += (0 - V) * Math.Min(1, d * 4); double u = U; P = -.45 * Math.Sin(Math.Min(1, u / 1.6) * 3.14);
                    if (u >= .6 && u - d < .6)
                    {
                        double nx = Fx + Math.Cos(H) * .28, nz = Fz + Math.Sin(H) * .28;
                        for (int q = 0; q < 12 && D.Count < NB; q++)
                        {
                            double a = Rand() * 6.283, v = .05 + Rand() * .12;
                            var b = new Bit { X = nx, Y = Fy - .1, Z = nz, Vx = Math.Cos(a) * v };
                            b.Vy = (Rand() - .3) * .08; b.Vz = Math.Sin(a) * v; b.L = 1.5 + Rand();
                            D.Add(b); Bits++;
                        }
                        if (near) Tone?.Invoke(220, .05, .008, "square", -40, 0);
                    }
                    if (!Said && near && K > .5 && u > .7) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    if (u >= 1.6) { Crunching = false; U = 0; }
                }
                var W = L[Wi]; double dx = W[0] - Fx, dz = W[1] - Fz;
                if (TerraMath.JsHypot(dx, dz) < .15) { if (Wi + Dir < 0 || Wi + Dir >= L.Count) Dir = -Dir; Wi += Dir; Moves++; }
                double dh = Math.Atan2(dz, dx) - H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh));
                H += Math.Max(-1.2 * d, Math.Min(1.2 * d, dh)) * (V > .02 ? 1 : 0);
                Fx += Math.Cos(H) * V * d; Fz += Math.Sin(H) * V * d; Fy = W0 - .1 + .01 * Math.Sin(tt * 1.1);
                MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(Fx - X, Fz - Z)); MinDep = Math.Min(MinDep, Fy - .09 - land.SampleY(Fx, Fz));
                foreach (var f in F)
                {
                    double bk = .42 + .13 * f.I, sd = (f.I % 2 == 1 ? 1 : -1) * .07 * (f.I != 0 ? 1 : 0);
                    double tx = Fx - Math.Cos(H) * bk - Math.Sin(H) * sd, tz = Fz - Math.Sin(H) * bk + Math.Cos(H) * sd;
                    double mx = tx - f.X, mz = tz - f.Z;
                    f.X += mx * Math.Min(1, d * 2.5); f.Z += mz * Math.Min(1, d * 2.5); f.Y = Fy + .02 + .015 * Math.Sin(tt * 2.3 + f.I);
                    if (TerraMath.JsHypot(mx, mz) > .01) f.H = Math.Atan2(mz, mx);
                }
                foreach (var b in D) { b.X += b.Vx * d; b.Y += b.Vy * d; b.Z += b.Vz * d; b.Vx *= 1 - d; b.Vz *= 1 - d; b.L -= d; }
                D.RemoveAll(b => !(b.L > 0));
            }
            Shown = true;
            double t2 = Tt;
            BodyAt[0] = Fx; BodyAt[1] = Fy; BodyAt[2] = Fz; BodyAt[3] = -H; BodyAt[4] = P; BodyAt[5] = .04 * Math.Sin(t2 * .9); BodyAt[6] = S;
            TailA = .35 * Math.Sin(t2 * (V > .05 ? 3 : 1.4));
            int n = 0;
            foreach (var f in F) { var o = FollowAt[n++]; o[0] = f.X; o[1] = f.Y; o[2] = f.Z; o[3] = -f.H; o[4] = 0; o[5] = 0; o[6] = K * 1.4; }
            NFollow = n;
            n = 0;
            foreach (var b in D) { var o = BitAt[n++]; o[0] = b.X; o[1] = b.Y; o[2] = b.Z; o[3] = K; }
            NBit = n;
        }
    }
}
