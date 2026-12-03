// Yellow tangs on the atoll's outer reef (step U361), the prototype's updateTng484 (TNG, tngReef, tngSite, tngOk, tngSurge): each
// time the lagoon's cells change (and while there is none yet), the place is looked for: reef points on a .5 grid within 14 of the
// lagoon's middle (outside the lagoon, not the atoll's raised ground, .25–.65 deep), .4–1.8 from the nearest atoll ground over the
// water (as the barracudas'), 2 from the sea krait, the hatchlings' nest and the ghost crabs, 2.5 from the glowing surf's
// waterline, the squid, the barracudas and the tropicbirds' dive point, 3 from the spinner dolphins, the sunfish, the tuna, the
// shearwaters and the sailfish, with at least 8 reef points within 1.3 (.25 grid); the most reef points first. 14 yellow tangs
// (tall yellow discs, a white tail spine, a pointed snout) swim .06 under the surface round the school's middle, each wandering
// within .35 of it; the middle drifts .25 a second from reef point to reef point (within 1 of the place); now and then a fish
// nibbles (nose down .5 s); every 9–14 s (or on Surge()) a swell sweeps the school .35 aside (.8 s) and back (1.2 s), all the fish
// facing one way. Fish over shallow floor are pulled toward the middle. Shown with the reef, the view under 30 and the place within
// 14 of it; it fades in and out. The chronicle and a message on the first swell seen near. Looks only.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class YellowTangs
    {
        public const string CHRON = "tng484";       // «У внешнего края атолла стайка жёлтых рыб-хирургов паслась на рифе, и набежавшая волна разом развернула их всех в одну сторону»
        public const string SEEN_T = "Жёлтые рыбы-хирурги на рифе";
        public const double SIZE = 1.5;             // TNG_S
        public const int NF = 14;                   // TNG_N
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.tngHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Graze, Surge }
        public sealed class Fish { public int I; public double Ox, Oz, Vx, Vz, X, Y, Z, H, P, Nt, Nb, Ph; }

        // TNG
        public double K, X, Z, Cx, Cz, Tx, Tz, T = 10, U, Sa, Sx, Sz, MaxOff, MinDep = 9, Tt;
        public int Sites, N, Moves, Surges, Nibbles;
        public bool Init, Said;
        public Doing St;
        public List<double[]> Pts = new List<double[]>();
        public List<Fish> F = new List<Fish>();
        public readonly int[] Why = new int[5];     // TNG.why: points, reef, by the ground, off the other scenes, room
        // drawn while Shown: NFish tangs at FishAt [x, y, z, turn about y, about z, size] (Euler YZX)
        public bool Shown;
        public int NFish;
        public readonly double[][] FishAt = new double[NF][];
        List<int> seen;                             // TNG.ref
        readonly LandShape land; readonly CoralReef krl; readonly ReefShark akl; readonly Barracudas brc; readonly SeaKrait plh; readonly Hatchlings htc;
        readonly GhostCrabs ghc; readonly GlowingSurf lum; readonly Squid sqd; readonly Tropicbirds ftn; readonly SpinnerDolphins vrt; readonly Sunfish mol;
        readonly Tuna tun; readonly Shearwaters brv; readonly Sailfish slf;

        public YellowTangs(LandShape land, CoralReef krl, ReefShark akl, Barracudas brc, SeaKrait plh, Hatchlings htc, GhostCrabs ghc, GlowingSurf lum, Squid sqd,
            Tropicbirds ftn, SpinnerDolphins vrt, Sunfish mol, Tuna tun, Shearwaters brv, Sailfish slf, int seed = 484)
        {
            this.land = land; this.krl = krl; this.akl = akl; this.brc = brc; this.plh = plh; this.htc = htc; this.ghc = ghc; this.lum = lum; this.sqd = sqd;
            this.ftn = ftn; this.vrt = vrt; this.mol = mol; this.tun = tun; this.brv = brv; this.slf = slf;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NF; k++) FishAt[k] = new double[6];
        }

        // tngReef(x, z): outside the lagoon, not the atoll's raised ground, .25–.65 deep
        public bool Reef(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j) || akl.In(x, z)) return false;
            int c = land.Idx(i, j);
            if (land.Region[c] == 8 && land.Heights[c] >= 2) return false;
            double dp = LandShape.WATER - land.SampleY(x, z);
            return dp >= .25 && dp <= .65;
        }

        // tngSite()
        public bool Site()
        {
            Sites++;
            double bs = 1e9; double[] best = null; List<double[]> bestN = null;
            Array.Clear(Why, 0, Why.Length);
            if (krl.Lc == null) { Init = false; return false; }   // «Нет атолла»
            var c0 = krl.Lc; var LD = brc.LandPts();
            var P = new List<double[]>();
            if (plh.Init) P.Add(new[] { plh.X, plh.Z, 2 });
            if (htc.Init) P.Add(new[] { htc.X, htc.Z, 2 });
            if (ghc.Init) P.Add(new[] { ghc.X, ghc.Z, 2 });
            if (lum.Init) P.Add(new[] { lum.Ex, lum.Ez, 2.5 });
            if (sqd.Init) P.Add(new[] { sqd.X, sqd.Z, 2.5 });
            if (brc.Init) P.Add(new[] { brc.X, brc.Z, 2.5 });
            if (ftn.Init) P.Add(new[] { ftn.Sx, ftn.Sz, 2.5 });
            if (vrt.Init) P.Add(new[] { vrt.X, vrt.Z, 3 });
            if (mol.Init) P.Add(new[] { mol.X, mol.Z, 3 });
            if (tun.Init) P.Add(new[] { tun.X, tun.Z, 3 });
            if (brv.Init) P.Add(new[] { brv.X, brv.Z, 3 });
            if (slf.Init) P.Add(new[] { slf.X, slf.Z, 3 });
            for (int b = -28; b <= 28; b++)
                for (int a = -28; a <= 28; a++)
                {
                    double x = c0[0] + a * .5, z = c0[1] + b * .5;
                    Why[0]++;
                    if (!Reef(x, z)) continue;
                    Why[1]++;
                    double ml = 99; foreach (var p in LD) ml = Math.Min(ml, TerraMath.JsHypot(p[0] - x, p[1] - z));
                    if (ml < .4 || ml > 1.8) continue;
                    Why[2]++;
                    if (P.Any(p => TerraMath.JsHypot(x - p[0], z - p[1]) < p[2])) continue;
                    Why[3]++;
                    var Nn = new List<double[]>();
                    for (int v = -5; v <= 5; v++)
                        for (int u = -5; u <= 5; u++)
                        {
                            double px = x + u * .25, pz = z + v * .25;
                            if (TerraMath.JsHypot(px - x, pz - z) <= 1.3 && Reef(px, pz)) Nn.Add(new[] { px, pz });
                        }
                    if (Nn.Count < 8) continue;
                    Why[4]++;
                    double sc = -Nn.Count + .01 * TerraMath.Hash(x * 1.7, z * 2.1);
                    if (sc < bs) { bs = sc; best = new[] { x, z }; bestN = Nn; }
                }
            if (best == null) { Init = false; return false; }   // «Нет рифа для рыб-хирургов»
            X = best[0]; Z = best[1]; Pts = bestN; N = Pts.Count; Cx = Tx = X; Cz = Tz = Z;
            F = new List<Fish>();
            for (int i = 0; i < NF; i++)
            {
                double a = i * 2.4, r = .08 + .27 * Math.Sqrt((i + .5) / NF);
                F.Add(new Fish { I = i, Ox = Math.Cos(a) * r, Oz = Math.Sin(a) * r, X = X + Math.Cos(a) * r, Z = Z + Math.Sin(a) * r, Nt = Rand() * 4, Ph = i * 1.1 });
            }
            St = Doing.Graze; T = 10; Init = true;
            return true;
        }

        public bool Ok() => Init && krl.Ok() && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // tngOk

        // tngSurge() (G.tngSurge): false with no tangs («Нет рыб-хирургов») or a swell already running («Волна уже идёт»)
        public bool Surge()
        {
            if (!Init || St != Doing.Graze) return false;
            St = Doing.Surge; U = 0; Surges++; Sa = Rand() * 6.283;
            return true;
        }

        void Hide() { Shown = false; NFish = 0; }

        // updateTng484(dt, t)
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
                double dx = Tx - Cx, dz = Tz - Cz, L = TerraMath.JsHypot(dx, dz), v = .25 * d;
                if (L <= v)
                {
                    Cx = Tx; Cz = Tz;
                    var C = Pts.Where(p => TerraMath.JsHypot(p[0] - Cx, p[1] - Cz) > .4 && TerraMath.JsHypot(p[0] - X, p[1] - Z) <= 1).ToList();
                    int k = (int)Math.Floor(Rand() * C.Count); var p0 = k < C.Count ? C[k] : Pts[0];
                    Tx = p0[0]; Tz = p0[1]; Moves++;
                }
                else { Cx += dx / L * v; Cz += dz / L * v; }
                if (St == Doing.Graze)
                {
                    Sx *= Math.Max(0, 1 - d * 3); Sz *= Math.Max(0, 1 - d * 3);
                    if ((T -= d) <= 0) { T = 9 + Rand() * 5; Surge(); }
                }
                else
                {
                    U += d; double f = U < .8 ? Math.Sin(U / .8 * 1.571) : Math.Max(0, 1 - (U - .8) / 1.2);
                    Sx = Math.Cos(Sa) * .35 * f; Sz = Math.Sin(Sa) * .35 * f;
                    if (!Said && near && K > .5 && U > .3) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    if (U >= 2) { St = Doing.Graze; U = 0; }
                }
                foreach (var Fi in F)
                {
                    Fi.Ox += (Math.Sin(tt * .7 + Fi.Ph) * .08 - Fi.Ox * .15) * d; Fi.Oz += (Math.Cos(tt * .6 + Fi.Ph * 1.3) * .08 - Fi.Oz * .15) * d;
                    double r = TerraMath.JsHypot(Fi.Ox, Fi.Oz); if (r > .35) { Fi.Ox *= .35 / r; Fi.Oz *= .35 / r; }
                    double ox = Fi.Ox + Sx, oz = Fi.Oz + Sz, nx = Cx + ox, nz = Cz + oz;
                    foreach (var fr in new[] { .6, .3, 0 }) { if (land.SampleY(nx, nz) <= W0 - .18) break; nx = Cx + ox * fr; nz = Cz + oz * fr; }
                    nx = Fi.X + (nx - Fi.X) * Math.Min(1, d * 8); nz = Fi.Z + (nz - Fi.Z) * Math.Min(1, d * 8);
                    double mx = nx - Fi.X, mz = nz - Fi.Z;
                    Fi.Vx += (mx / Math.Max(d, 1e-3) - Fi.Vx) * Math.Min(1, d * 3); Fi.Vz += (mz / Math.Max(d, 1e-3) - Fi.Vz) * Math.Min(1, d * 3);
                    Fi.X = nx; Fi.Z = nz;
                    if (St == Doing.Surge && U < .8) Fi.H = Sa;
                    else if (TerraMath.JsHypot(Fi.Vx, Fi.Vz) > .03)
                    {
                        double th = Math.Atan2(Fi.Vz, Fi.Vx), dh = th - Fi.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); Fi.H += dh * Math.Min(1, d * 4);
                    }
                    if (Fi.Nb > 0) { Fi.Nb -= d; Fi.P = -.6 * Math.Sin(Math.Max(0, Fi.Nb) / .5 * 3.14); }
                    else { Fi.P = 0; if ((Fi.Nt -= d) <= 0) { Fi.Nt = 2 + Rand() * 4; Fi.Nb = .5; Nibbles++; } }
                    double y = W0 - .06 + .008 * Math.Sin(tt * 2 + Fi.Ph); Fi.Y = y;
                    MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(Fi.X - X, Fi.Z - Z)); MinDep = Math.Min(MinDep, y - land.SampleY(Fi.X, Fi.Z));
                }
            }
            Shown = true;
            int n = 0;
            foreach (var Fi in F) { var o = FishAt[n++]; o[0] = Fi.X; o[1] = Fi.Y; o[2] = Fi.Z; o[3] = -Fi.H; o[4] = Fi.P; o[5] = S; }
            NFish = n;
        }
    }
}
