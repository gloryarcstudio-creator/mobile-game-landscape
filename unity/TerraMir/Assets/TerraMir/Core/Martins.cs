// The sand martins (step U234), the prototype's updateMartin209, looks only: from late spring through summer by day (eve under
// .75), not in a storm over .3. Every 20 s while there is no colony (3 s at first) a bank is looked for: a land cell of level 3 or
// more within 10 of the view (not hidden, no building or bridge), its top .6 or more above the sea, next to a water cell on the side
// that faces the camera (the way to the camera .25 or more along it). From the cell's middle toward the water, at 10 places across,
// the ground is followed until it falls to 40 to 80 % of the bank's height; where the slope is steep there (over 1.2) a burrow is
// dug, turned along the ground's normal; 5 or more are needed. The nearest bank facing the camera best (with a little chance) wins.
// Seven birds loop over the water in front of the bank (a Lissajous figure 1.1 out along the normal); every 4 to 9 s one flies into
// a burrow (a curve of 1.1 s), stays 2 to 5 s and flies out along the normal back into its loop (1.2 s). The burrows grow over 8 s
// and stay until winter. The colony is looked for again after the camera has been over 16 away for 40 s. Near the view (within 12,
// the camera within 40) the birds twitter now and then (the sound is not ported; its chances are drawn) and, the camera within 30,
// the chronicle notes them once, with a message. Nothing is saved. Positions are on the grid; the drawing adds the ground's warp.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Martins : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public const string CHRON = "martin1";      // «В крутом берегу поселились береговушки»
        public const string SAID_T = "В крутом берегу у воды поселились береговушки";
        public const int N_BIRDS = 7, N_HOLES = 12; // BGV_N; bgvHole's instances
        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // late spring (seasonPos() % 1 over .55) or summer
        public Func<bool> Winter = () => false;     // seasonNow 3: the burrows go
        public Func<double> Eve;                    // eve
        public Func<double> StormK;                 // weather.k in a storm, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // a burrow: where the ground falls (x, z), its height, the ground's normal
        public sealed class Hole { public double X, Z, Y, Nx, Ny, Nz; }

        // BGV.site
        public sealed class Site
        {
            public int C, D0, D1;
            public double Cx, Cz, Top, G;
            public readonly List<Hole> H = new List<Hole>();
        }

        // one of BGV.b: its mode (loop, in, hole, out), the time in it, the next turn, its burrow, the loop's speed and phase, where it
        // is, its turn and pitch, where the flight in began
        public sealed class Bird
        {
            public string M = "loop";
            public double T, W, Ph, X, Y, Z, Ry, Pt, Next, Sx, Sy, Sz;
            public int K;
        }

        // BGV
        public bool On, Said;
        public Site S;
        public double Far, Retry = 3;
        public int N, Chirps;
        public readonly Bird[] B = new Bird[N_BIRDS];
        // drawn: NHoles burrows at HoleAt [x, y, z (warped), the way it faces (x, y, z), width, height]; NBirds birds at BirdAt
        // [x, y, z (warped), turn, pitch, the wings' angle about z]
        public int NHoles, NBirds;
        public readonly double[][] HoleAt = new double[N_HOLES][], BirdAt = new double[N_BIRDS][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Martins(LandShape land, Lands lands, Construction sites, int seed = 209)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N_BIRDS; k++) B[k] = new Bird { K = k % 12, W = .55 + .12 * (k % 4), Ph = k * 1.9, Next = 4 + k * 1.3 };
            for (int k = 0; k < N_HOLES; k++) HoleAt[k] = new double[8];
            for (int k = 0; k < N_BIRDS; k++) BirdAt[k] = new double[6];
        }

        // bgvOk()
        public bool Ok() => Season() && (Eve != null ? Eve() : 0) < .75 && !((StormK != null ? StormK() : 0) > .3);

        // bgvSite()
        Site Find()
        {
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double u0 = dx / l, u1 = dz / l, bk = 1e9, cx0 = CamX(), cz0 = CamZ();
            int ci = (int)Math.Floor(cx0), cj = (int)Math.Floor(cz0);
            Site best = null;
            for (int j = cj - 10; j <= cj + 10; j++)
                for (int i = ci - 10; i <= ci + 10; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (land.Heights[c] < 3 || lands.Hidden(c) || land.Bld[c] != 0 || land.BridgeAt[c] != 0) continue;
                    double d0 = TerraMath.JsHypot(i + .5 - cx0, j + .5 - cz0);
                    if (d0 > 10) continue;
                    double top = land.SampleY(i + .5, j + .5);
                    if (top - LandShape.WATER < .6) continue;
                    foreach (var d in DIRS)
                    {
                        if (!land.Inb(i + d[0], j + d[1])) continue;
                        int n = land.Idx(i + d[0], j + d[1]);
                        if (!sites.WaterAt(n) || lands.Hidden(n) || d[0] * u0 + d[1] * u1 < .25) continue;
                        var H = new List<Hole>();
                        for (int k = 0; k < 10; k++)
                        {
                            double lw = -.38 + .76 * (k + .5) / 10 + (TerraMath.Hash(k + c, 7) - .5) * .05, fr = .4 + .4 * TerraMath.Hash(k + 3, c),
                                   yt = LandShape.WATER + fr * (top - LandShape.WATER), x0 = i + .5 - d[1] * lw, z0 = j + .5 + d[0] * lw;
                            bool hit = false; double hx = 0, hz = 0;
                            for (double st = 0; st <= 1.01; st += .02)
                            {
                                double x = x0 + d[0] * st, z = z0 + d[1] * st;
                                if (land.SampleY(x, z) <= yt) { hit = true; hx = x; hz = z; break; }
                            }
                            if (!hit) continue;
                            double gx = (land.SampleY(hx + .02, hz) - land.SampleY(hx - .02, hz)) / .04, gz = (land.SampleY(hx, hz + .02) - land.SampleY(hx, hz - .02)) / .04;
                            if (TerraMath.JsHypot(gx, gz) < 1.2) continue;
                            double nl = TerraMath.JsHypot(gx, 1, gz);
                            H.Add(new Hole { X = hx, Z = hz, Y = land.SampleY(hx, hz), Nx = -gx / nl, Ny = 1 / nl, Nz = -gz / nl });
                        }
                        if (H.Count < 5) continue;
                        double sk = d0 - 2 * (d[0] * u0 + d[1] * u1) + TerraMath.Hash(i, j + 5);
                        if (sk < bk)
                        {
                            bk = sk;
                            best = new Site { C = c, D0 = d[0], D1 = d[1], Cx = i + .5 + d[0] * .5, Cz = j + .5 + d[1] * .5, Top = top };
                            best.H.AddRange(H);
                        }
                    }
                }
            return best;
        }

        // bgvLoop(b, t, S)
        static void Loop(Bird b, double t, Site s, out double x, out double y, out double z)
        {
            double tx = -s.D1, tz = s.D0, a = t * b.W + b.Ph;
            x = s.Cx + s.D0 * (1.1 + .55 * Math.Cos(a * 1.3)) + tx * 1.15 * Math.Sin(a);
            y = LandShape.WATER + .38 + .22 * Math.Sin(a * 1.7 + b.Ph);
            z = s.Cz + s.D1 * (1.1 + .55 * Math.Cos(a * 1.3)) + tz * 1.15 * Math.Sin(a);
        }

        // updateMartin209(dt, t)
        public void Update(double dt, double t)
        {
            bool ok = Ok(); On = false;
            if (Winter() && S != null) S = null;
            if (ok)
            {
                if (S != null)
                {
                    if (TerraMath.JsHypot(S.Cx - CamX(), S.Cz - CamZ()) > 16) Far += dt; else Far = 0;
                    if (Far > 40 || land.Heights[S.C] < 3 || !sites.WaterAt(land.Idx(S.C % land.W + S.D0, S.C / land.W + S.D1))) { S = null; Far = 0; }
                }
                if (S == null && (Retry -= dt) <= 0)
                {
                    Retry = 20;
                    var p = Find();
                    if (p != null)
                    {
                        S = p; N++;
                        foreach (var b in B) { b.M = "loop"; b.Next = 2 + Rand() * 6; b.K = (int)Math.Floor(Rand() * p.H.Count); }
                    }
                }
            }
            var s = S; int nh = 0, nb = 0;
            if (s != null)
            {
                s.G = Math.Min(1, s.G + dt / 8);
                for (int q = 0; q < s.H.Count && nh < N_HOLES; q++)
                {
                    var h = s.H[q]; var o = HoleAt[nh++];
                    double px = h.X + h.Nx * .008 + TerraMath.Wdx(h.X, h.Z), py = h.Y + h.Ny * .008, pz = h.Z + h.Nz * .008 + TerraMath.Wdz(h.X, h.Z);
                    o[0] = px; o[1] = py; o[2] = pz; o[3] = (px + h.Nx) - px; o[4] = (py + h.Ny) - py; o[5] = (pz + h.Nz) - pz; o[6] = 1.25 * s.G; o[7] = s.G;
                }
                if (ok)
                {
                    On = true;
                    bool near = TerraMath.JsHypot(s.Cx - CamX(), s.Cz - CamZ()) < 12 && CamDist() < 40, m = !ReducedMotion;
                    if (near && Rand() < dt * 1.6) { this.Beep(3000 + Rand() * 900, .03, .003, "square", 3500 + Rand() * 600); Chirps++; }
                    if (near && !Said && CamDist() < 30)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SAID_T, 3.2f);
                    }
                    foreach (var b in B)
                    {
                        Loop(b, t, s, out double l0, out double l1, out double l2);
                        var h = s.H[b.K % s.H.Count];
                        double x, y, z; bool vis = true; b.T += dt;
                        if (b.M == "loop")
                        {
                            x = l0; y = l1; z = l2;
                            if ((b.Next -= dt) <= 0) { b.M = "in"; b.T = 0; b.Sx = b.X; b.Sy = b.Y; b.Sz = b.Z; b.K = (int)Math.Floor(Rand() * s.H.Count); }
                        }
                        else if (b.M == "in")
                        {
                            double e = Math.Min(1, b.T / 1.1), k = e * e; var hh = s.H[b.K];
                            double cx = hh.X + hh.Nx * .5, cy = hh.Y + hh.Ny * .25 + .1, cz = hh.Z + hh.Nz * .5;
                            x = (1 - k) * (1 - k) * b.Sx + 2 * (1 - k) * k * cx + k * k * hh.X;
                            y = (1 - k) * (1 - k) * b.Sy + 2 * (1 - k) * k * cy + k * k * hh.Y;
                            z = (1 - k) * (1 - k) * b.Sz + 2 * (1 - k) * k * cz + k * k * hh.Z;
                            if (e >= 1) { b.M = "hole"; b.T = 0; b.Next = 2 + Rand() * 3; }
                        }
                        else if (b.M == "hole")
                        {
                            vis = false; x = h.X; y = h.Y; z = h.Z;
                            if (b.T >= b.Next) { b.M = "out"; b.T = 0; }
                        }
                        else
                        {
                            double e = Math.Min(1, b.T / 1.2); var hh = s.H[b.K];
                            double ox = hh.X + hh.Nx * .55, oy = hh.Y + .12, oz = hh.Z + hh.Nz * .55, k = e * e * (3 - 2 * e), e1 = Math.Min(1, e * 2);
                            double ax = hh.X + (ox - hh.X) * e1, ay = hh.Y + (oy - hh.Y) * e1, az = hh.Z + (oz - hh.Z) * e1;
                            x = ax + (l0 - ax) * k; y = ay + (l1 - ay) * k; z = az + (l2 - az) * k;
                            if (e >= 1) { b.M = "loop"; b.Next = 4 + Rand() * 5; }
                        }
                        double vx = x - b.X, vy = y - b.Y, vz = z - b.Z, sp = TerraMath.JsHypot(vx, vz);
                        if (sp > 1e-4)
                        {
                            double da = Math.Atan2(vx, vz) - b.Ry; da = Math.Atan2(Math.Sin(da), Math.Cos(da));
                            b.Ry += da * Math.Min(1, dt * 12); b.Pt += (Math.Atan2(-vy, sp) * .8 - b.Pt) * Math.Min(1, dt * 8);
                        }
                        b.X = x; b.Y = y; b.Z = z;
                        if (!vis) continue;
                        double fl = m ? Math.Sin(t * (b.M == "loop" ? 26 : 34) + b.Ph) * (Math.Sin(t * .9 + b.Ph) > .6 ? .15 : .9) : .3;
                        var o = BirdAt[nb++];
                        o[0] = x + TerraMath.Wdx(x, z); o[1] = y; o[2] = z + TerraMath.Wdz(x, z); o[3] = b.Ry; o[4] = b.Pt; o[5] = fl * .8;
                    }
                }
            }
            NHoles = nh; NBirds = nb;
        }
    }
}
