// The seabird colony on the Bird Island (step U418), the prototype's updateBcl346: while land 6 is open, by day and evening
// (eve under .8), not in heavy rain (rain over .5), with the camera within 62 and the view within 26 of the island's middle, the
// scene fades in (and out) at half a second. Sixteen gulls and guillemots (every third one dark) sit on ledges: island cells of
// level 3 or more, free of buildings, bridges, stairs and trees, with a lower neighbour (looked at again every 2 s), the bird set
// .3 out toward the drop, ordered by a hash and kept .85 apart. Sitting, each bobs its head now and then, preens (a wing
// drooping) and turns to face the drop; when its clock runs out it flies: one lap round the island (a quarter of the flights
// two), its angle round the middle moving only in the middle part of the flight while the radius and height blend out to an
// oval over the sea and back, so it leaves its ledge down the slope and lands the same way; banking into the turn, gliding or
// flapping. Then it sits 12 to 42 s. Calls near the view every 2.5 to 6.5 s (the chronicle notes the colony). Looks and sound
// only: nothing is saved. While faded out it stands still. Drawn: the birds and their two wings as three.js matrices.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class SeabirdColony
    {
        public const string CHRON = "bcl346";       // «На Птичьем острове шумит птичий базар»
        public const int N = 16;                    // BCL_N
        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, RainK = () => 0;   // eve; weather.k while it rains (not a storm), else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public sealed class Spot { public int C, H; public double X, Z, Y, Ry; }
        public sealed class Bird
        {
            public bool Fly;                        // st 'fly', else 'sit'
            public int Sp, Laps = 1;
            public double T, U, Dur = 20, Dir = 1, R = 1, Yc = 3, F0x, F0z, F0y, Ph, Bob, Ry, Px, Pz, Py;
            public bool HasPy;                      // b.py has been set (by a flight): the bird watcher (step U422) follows only such birds
        }

        // BCL
        public double K, Cx = 61.4, Cz = 87, Cry = 3, Chk, Clr = 9, Clr2 = 9;
        public int Cries, Flights, Landings;
        public List<Spot> Spots;
        public readonly Bird[] Birds = new Bird[N];
        // drawn while Shown: NB birds at BodyM (put68: Euler (rx, ry, rz, 'YXZ'), size), each with its wings at WingLM and WingRM
        // (body · the wing's turn (Euler YXZ) moved to (∓.03, .02, .01)); bird k is dark (.3, .3, .34) when k % 3 is 2, else white
        public bool Shown;
        public int NB;
        public readonly double[][] BodyM = new double[N][], WingLM = new double[N][], WingRM = new double[N][];
        readonly double[] w4 = new double[16], t4 = new double[16];
        readonly LandShape land; readonly Lands lands;

        public SeabirdColony(LandShape land, Lands lands, int seed = 346)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { BodyM[k] = new double[16]; WingLM[k] = new double[16]; WingRM[k] = new double[16]; }
            Init();
        }

        // the birds as the page makes them: sitting, the first off 2 + 2.4k to 8 + 2.4k s, each its phase and bob
        public void Init()
        {
            for (int k = 0; k < N; k++)
            {
                var b = new Bird { Sp = k };
                b.T = 2 + k * 2.4 + Rand() * 6; b.Ph = Rand() * 6.283; b.Bob = Rand() * 9;
                Birds[k] = b;
            }
        }

        public static bool Dark(int k) => k % 3 == 2;

        static double Ang(double a, double b) => Math.Atan2(Math.Sin(b - a), Math.Cos(b - a));   // bclAng

        // bclSpots()
        public List<Spot> FindSpots()
        {
            var S = new List<Spot>(); var cand = new List<double[]>(); double sx = 0, sz = 0; int n = 0;
            for (int c = 0; c < land.N; c++)
            {
                if (land.Region[c] != 6 || land.Heights[c] < 2) continue;
                int i = c % land.W, j = (c - i) / land.W; sx += i + .5; sz += j + .5; n++;
                if (land.Heights[c] < 3 || land.Bld[c] != 0 || land.BridgeAt[c] != 0 || land.BridgeEnd[c] != 0 || land.StairCell[c] != 0 || land.Obj[c] == Flora.T_TREE) continue;
                int lo = land.Heights[c], dx = 0, dz = 0;
                foreach (var d in DIRS)
                {
                    int x = i + d[0], y = j + d[1];
                    if (!land.Inb(x, y)) continue;
                    int h = land.Heights[land.Idx(x, y)];
                    if (h < lo) { lo = h; dx = d[0]; dz = d[1]; }
                }
                if (lo >= land.Heights[c]) continue;
                cand.Add(new double[] { TerraMath.Hash(i * 1.7 + 346, j * 2.3 + 11), c, dx, dz, cand.Count });
            }
            if (n != 0) { Cx = sx / n; Cz = sz / n; }
            cand.Sort((a, b) => a[0] != b[0] ? a[0].CompareTo(b[0]) : a[4].CompareTo(b[4]));   // the page's sort keeps ties in order
            foreach (var e in cand)
            {
                if (S.Count >= N) break;
                double r = e[0]; int c = (int)e[1], dx = (int)e[2], dz = (int)e[3], i = c % land.W, j = (c - i) / land.W;
                double x = i + .5 + dx * .3 + (r - .5) * .36 * dz, z = j + .5 + dz * .3 + (r - .5) * .36 * dx;
                bool near = false;
                foreach (var p in S) if (TerraMath.JsHypot(p.X - x, p.Z - z) < .85) { near = true; break; }
                if (near) continue;
                S.Add(new Spot { C = c, H = land.Heights[c], X = x, Z = z, Y = land.StandY(x, z), Ry = Math.Atan2(dx, dz) });
            }
            Spots = S; return S;
        }

        static void Set(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0;
            e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }

        // put68: compose((x, y, z), the quaternion of Euler (rx, ry, rz, 'YXZ'), (sc, sc, sc))
        static void Put(double[] e, double x, double y, double z, double ry, double rx, double rz, double sc)
        {
            double c1 = Math.Cos(rx / 2), c2 = Math.Cos(ry / 2), c3 = Math.Cos(rz / 2), s1 = Math.Sin(rx / 2), s2 = Math.Sin(ry / 2), s3 = Math.Sin(rz / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 - s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 + s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(e, (1 - (yy + zz)) * sc, (xy + wz) * sc, (xz - wy) * sc, (xy - wz) * sc, (1 - (xx + zz)) * sc, (yz + wx) * sc, (xz + wy) * sc, (yz - wx) * sc, (1 - (xx + yy)) * sc, x, y, z);
        }

        // kid346: m = base · (makeRotationFromEuler(Euler (rx, ry, rz, 'YXZ')) moved to pv)
        void Kid(double[] m, double[] bs, double px, double py, double pz, double rx, double ry, double rz)
        {
            double a = Math.Cos(rx), b = Math.Sin(rx), c = Math.Cos(ry), d = Math.Sin(ry), e = Math.Cos(rz), f = Math.Sin(rz);
            double ce = c * e, cf = c * f, de = d * e, df = d * f;
            Set(w4, ce + df * b, a * f, cf * b - de, de * b - cf, a * e, df + ce * b, a * d, -b, a * c, px, py, pz);
            for (int j = 0; j < 4; j++)
                for (int r = 0; r < 4; r++)
                    m[j * 4 + r] = bs[r] * w4[j * 4] + bs[4 + r] * w4[j * 4 + 1] + bs[8 + r] * w4[j * 4 + 2] + bs[12 + r] * w4[j * 4 + 3];
        }

        void Hide() { Shown = false; NB = 0; }

        // updateBcl346(dt, t)
        public void Update(double dt, double t)
        {
            bool on = lands.LandOpen(6) && Eve() < .8 && !(RainK() > .5) && CamDist() < 62 && TerraMath.JsHypot(CamX() - Cx, CamZ() - Cz) < 26;
            K += ((on ? 1 : 0) - K) * Math.Min(1, dt * .5);
            if (K < .02) { if (NB != 0) Hide(); return; }
            var S = Spots;
            if (S == null || (Chk -= dt) <= 0)
            {
                Chk = 2;
                bool stale = S == null;
                if (!stale) foreach (var p in S) if (land.Bld[p.C] != 0 || land.Heights[p.C] != p.H || land.Obj[p.C] == Flora.T_TREE) { stale = true; break; }
                if (stale) S = FindSpots();
            }
            int nB = Math.Min(N, S.Count);
            if (nB == 0) { Hide(); return; }
            double m = ReducedMotion ? .6 : 1, sc = 1.55 * K, leg = .065 * sc, top = LandShape.LevelY(5) + .9, cx = Cx, cz = Cz;
            int n = 0;
            for (int k = 0; k < nB; k++)
            {
                var b = Birds[k];
                if (b.Sp >= nB) b.Sp = k;
                var sp = S[b.Sp];
                double x, y, z, rx = 0, rz = 0, fu = 0, fold = 1, droop = -.12;
                if (!b.Fly)
                {
                    b.T -= dt; b.Bob += dt * m; x = sp.X; z = sp.Z; y = sp.Y;
                    b.Ry += Ang(b.Ry, sp.Ry) * Math.Min(1, dt * 3);
                    rx = .07 * Math.Sin(b.Bob * 1.3 + b.Ph) * (Math.Sin(b.Bob * .4 + b.Ph) > .5 ? 1 : 0);
                    double st = (b.Bob + b.Ph * 2) % 11;
                    if (st < 1.2) { double e = Math.Sin(Math.PI * st / 1.2); fold = 1 - e; droop = -.12 + e * (.25 + .3 * Math.Sin(st * 11)); }
                    if (b.T <= 0)
                    {
                        b.Fly = true; b.U = 0; b.Laps = Rand() < .25 ? 2 : 1; b.Dur = (14 + Rand() * 9) * (b.Laps == 2 ? 1.6 : 1) / m;
                        b.Dir = Rand() < .5 ? 1 : -1; b.R = .95 + Rand() * .35; b.Yc = top + Rand() * 1.4;
                        b.F0x = x; b.F0z = z; b.F0y = y; b.Px = x; b.Pz = z; Flights++;
                    }
                }
                else
                {
                    b.U = Math.Min(1, b.U + dt / b.Dur);
                    double u = b.U, w = TerraMath.SStep(.14, .86, u), s2 = TerraMath.SStep(0, .2, u) * (1 - TerraMath.SStep(.8, 1, u));
                    double a0 = Math.Atan2(b.F0z - cz, b.F0x - cx), r0 = TerraMath.JsHypot(b.F0x - cx, b.F0z - cz), a1 = Math.Atan2(sp.Z - cz, sp.X - cx), r1 = TerraMath.JsHypot(sp.X - cx, sp.Z - cz);
                    double da = Ang(a0, a1);
                    if (b.Dir > 0 && da < 0) da += 6.283;
                    if (b.Dir < 0 && da > 0) da -= 6.283;
                    if (Math.Abs(da) < 2) da += b.Dir * 6.283;
                    da += b.Dir * 6.283 * (b.Laps - 1);
                    double a = a0 + da * w, ca = Math.Cos(a) / 7.4, sa = Math.Sin(a) / 9.2, re = b.R / Math.Sqrt(ca * ca + sa * sa);
                    double r = TerraMath.Lerp(TerraMath.Lerp(r0, r1, w), re, s2);
                    x = cx + Math.Cos(a) * r; z = cz + Math.Sin(a) * r; y = TerraMath.Lerp(TerraMath.Lerp(b.F0y, sp.Y, w), b.Yc + Math.Sin(t * .6 + b.Ph) * .35, s2);
                    double mx = x - b.Px, mz = z - b.Pz;
                    if (mx * mx + mz * mz > 1e-8) b.Ry += Ang(b.Ry, Math.Atan2(mx, mz)) * Math.Min(1, dt * 6);
                    b.Px = x; b.Pz = z; b.Py = y; b.HasPy = true;
                    rz = -b.Dir * .35 * TerraMath.SStep(.1, .3, u) * (1 - TerraMath.SStep(.7, .9, u));
                    rx = u < .2 ? -.25 * (1 - u / .2) : u > .8 ? .2 * (u - .8) / .2 : 0; fold = 0; droop = 0;
                    double amp = (u < .17 || u > .83) ? .7 : Math.Sin(t * .7 + b.Ph) > .3 ? .5 : .06;
                    fu = amp * Math.Sin(t * 16 * m + b.Ph * 5);
                    if (u > .03 && u < .97)
                    {
                        double g = Math.Max(land.SampleY(x, z), LandShape.WATER);
                        if (s2 > .5 && y - g < Clr) Clr = y - g;
                        if (y - g < Clr2) Clr2 = y - g;
                    }
                    if (u >= 1) { b.Fly = false; b.T = (12 + Rand() * 30) / m; Landings++; }
                }
                var bm = BodyM[n];
                Put(bm, x + TerraMath.Wdx(x, z), y + leg, z + TerraMath.Wdz(x, z), b.Ry, rx, rz, sc);
                Kid(WingLM[n], bm, -.03, .02, .01, 0, -1.45 * fold, -(droop + fu));
                Kid(WingRM[n], bm, .03, .02, .01, 0, 1.45 * fold, droop + fu);
                n++;
            }
            NB = n; Shown = n > 0;
            if (K > .7) ChronOnce?.Invoke(CHRON);
            if (K > .7 && (Cry -= dt) <= 0)
            {
                Cry = 2.5 + Rand() * 4;
                if (TerraMath.JsHypot(CamX() - cx, CamZ() - cz) < 18 && CamDist() < 46)
                {
                    Cries++; double f = 1250 + Rand() * 350;
                    Tone?.Invoke(f, .12, .005, "triangle", f * 1.25, 0);
                    Tone?.Invoke(f * 1.1, .22, .005, "triangle", f * .8, .15);
                    if (Rand() < .4) Tone?.Invoke(f * 1.05, .16, .004, "triangle", f * 1.2, .42);
                }
            }
        }
    }
}
