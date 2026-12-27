// Capybaras at the Far land lake (step U257), the prototype's updateCpb389, looks and sound only: while the Far land is open. The
// lake is flooded like the lotuses' (U256), every lake cell kept; the family's place is a free meadow cell of the Far land (no
// object) next to a lake cell from which a straight swim of .8 to 2.2 toward the lake's middle stays in the lake, the one nearest a
// point 3 from the middle toward the camera. The family (2 adults, 3 young at .6) rests round it (lying, heads turning, chewing).
// Every 25 to 40 s while the view is within 30 (the first after 10) they go for a swim one after another (.8 s apart, the father
// last): walk to the water cell, swim out to the end of the run, turn, swim back and walk home; walking .35 a second, swimming .3,
// the young 1.1 times faster. A ripple (and a low note with the camera under 26) on entering the water and every 1.2 to 1.6 s while
// swimming. A small bird rides on an adult's back and every 8 to 14 s flies over to the other (a 1.2 s arc, flapping). The place
// is checked again every 15 s at rest (sought every 5 s while there is none). With the view over 30 away they keep their last pose.
// The chronicle and a message on the first swim near the view. Nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Capybaras : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U635
        public const string CHRON = "cpb389";       // «В озере на Дальней земле купаются капибары»
        public const string SEEN_T = "Семья капибар плывёт по озеру, а птичка едет у них на спине";
        public const int N = 5;                     // CPB_N
        public const double BIRD_S = 1.6;           // the bird's size
        public Func<double> Rand;                   // Math.random
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamYaw = () => .19, CamPitch = () => .72;
        public Action<double, double> Ripple;       // ripple(x, z)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Lake { public List<int> Cells; public HashSet<int> Set; public double Cx, Cz; }
        public sealed class Place { public double D, Rx, Rz, Ex, Ez, Ux, Uz, Ls; }
        public sealed class Capy
        {
            public int K; public double S; public double[] Home, E, S2;
            public double X, Z, Y, Ry, Tr, Rest, D, Rip, Ph; public bool Go, Wet;
            public readonly List<double[]> Wp = new List<double[]>();
        }
        public sealed class Flight { public double X0, Y0, Z0, T; public int To; }
        public sealed class Bird { public int On, Flights; public Flight F; public double Next = 6, X, Y, Z, Ry; }

        // CPB
        public string St = "rest", Why = "";
        public Place Site; public Lake L;
        public double Next = 10, Chk;
        public int Trips, Sites, Ripples, MaxWet, Sea, Tones;
        public bool Said;
        public readonly List<Capy> A = new List<Capy>();
        public readonly Bird B = new Bird();
        // drawn: NDrawn capybaras, each at BodyAt [x, y, z (warped), turn about y, size], its head on it at (0, .24, .2) turned
        // HeadAt [about y, then about x]; while BirdShown the bird at BirdAt [x, y, z, turn about y] at size BIRD_S, and while
        // WingsShown its wings on it at (0, .055, 0), the right turned about z by Flap, the left by -Flap
        public int NDrawn;
        public bool BirdShown, WingsShown;
        public double Flap;
        public readonly double[][] BodyAt = new double[N][], HeadAt = new double[N][];
        public readonly double[] BirdAt = new double[4];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Capybaras(LandShape land, Lands lands, Construction sites, int seed = 389)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { BodyAt[k] = new double[5]; HeadAt[k] = new double[2]; }
        }

        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        static readonly double[][] OFF = { new[] { 0, .05 }, new[] { .45, -.12 }, new[] { -.42, -.18 }, new[] { .28, -.6 }, new[] { -.3, -.64 } };
        static readonly double[] RY = { .3, -1.2, 1.5, -.4, 2.6 };
        static readonly int[] ORDER = { 0, 2, 3, 4, 1 };

        int CellAt(double x, double z) => Guide.CellAt(land, x, z);

        // cpbLake()
        public Lake FindLake()
        {
            int start = -1; double bd = 99;
            for (int j = 82; j <= 95; j++)
                for (int i = 16; i <= 31; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!sites.WaterAt(c)) continue;
                    double d = TerraMath.JsHypot(i + .5 - Lotuses.LX, j + .5 - Lotuses.LZ);
                    if (d < bd) { bd = d; start = c; }
                }
            if (start < 0 || bd > 4) return null;
            int w = land.W;
            var set = new HashSet<int> { start };
            var q = new List<int> { start };
            for (int h = 0; h < q.Count; h++)
            {
                int c = q[h], i = c % w, j = (c - i) / w;
                foreach (var dd in DIRS)
                {
                    int ni = i + dd[0], nj = j + dd[1];
                    if (!land.Inb(ni, nj)) continue;
                    int nc = land.Idx(ni, nj);
                    if (set.Contains(nc) || !sites.WaterAt(nc) || TerraMath.JsHypot(ni + .5 - Lotuses.LX, nj + .5 - Lotuses.LZ) > 7) continue;
                    set.Add(nc); q.Add(nc);
                }
            }
            return new Lake { Cells = q, Set = set, Cx = start % w + .5, Cz = (start - start % w) / w + .5 };
        }

        // cpbFree(x, z): lifeGround68(c, 5) with no object
        bool Free(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            return !land.Thorny(c) && land.Region[c] == 5 && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0
                && land.Path[c] == 0 && land.Obj[c] == 0 && !lands.Hidden(c);
        }

        // cpbSite()
        public bool FindSite()
        {
            Sites++; Why = "";
            var lk = FindLake();
            Site = null; A.Clear();
            if (lk == null) { Why = "nolake"; return false; }
            double c0 = lk.Cx, c1 = lk.Cz, cp = Math.Cos(CamPitch()), cx = CamX() + Math.Sin(CamYaw()) * CamDist() * cp, cz = CamZ() + Math.Cos(CamYaw()) * CamDist() * cp;
            double dd = TerraMath.JsHypot(cx - c0, cz - c1); if (dd == 0 || double.IsNaN(dd)) dd = 1;
            double ptx = c0 + (cx - c0) / dd * 3, ptz = c1 + (cz - c1) / dd * 3;
            Place best = null;
            int w = land.W;
            foreach (int wc in lk.Cells)
            {
                int wi = wc % w, wj = (wc - wi) / w;
                foreach (var dv in DIRS)
                {
                    int ri = wi + dv[0], rj = wj + dv[1];
                    if (!Free(ri + .5, rj + .5)) continue;
                    double ex = wi + .5, ez = wj + .5, ux = c0 - ex, uz = c1 - ez, ul = TerraMath.JsHypot(ux, uz), ls = 0;
                    if (ul > .01)
                        for (double t = .25; t <= Math.Min(2.2, ul - .3) + 1e-6; t += .25)
                        {
                            if (!lk.Set.Contains(CellAt(ex + ux / ul * t, ez + uz / ul * t))) break;
                            ls = t;
                        }
                    if (ls < .8) continue;
                    double d = TerraMath.JsHypot(ri + .5 - ptx, rj + .5 - ptz);
                    if (best == null || d < best.D) best = new Place { D = d, Rx = ri + .5, Rz = rj + .5, Ex = ex, Ez = ez, Ux = ux / ul, Uz = uz / ul, Ls = ls };
                }
            }
            if (best == null) { Why = "noshore"; return false; }
            L = lk; Site = best; St = "rest";
            double fx = best.Ex - best.Rx, fz = best.Ez - best.Rz, px = -fz, pz = fx, s2x = best.Ex + best.Ux * best.Ls, s2z = best.Ez + best.Uz * best.Ls, fa = Math.Atan2(fx, fz);
            for (int k = 0; k < OFF.Length; k++)
            {
                double lat = OFF[k][0], fw = OFF[k][1], hx = best.Rx + px * lat + fx * fw, hz = best.Rz + pz * lat + fz * fw;
                if (!Free(hx, hz)) { hx = best.Rx + px * lat * .25 - fx * .05 * k; hz = best.Rz + pz * lat * .25 - fz * .05 * k; }
                double ax = best.Ex + px * lat * .4, az = best.Ez + pz * lat * .4, bx = s2x + px * lat * .5, bz = s2z + pz * lat * .5;
                var e = lk.Set.Contains(CellAt(ax, az)) ? new[] { ax, az } : new[] { best.Ex, best.Ez };
                var s2 = lk.Set.Contains(CellAt(bx, bz)) ? new[] { bx, bz } : new[] { s2x, s2z };
                var a = new Capy { K = k, S = k < 2 ? 1 : .6, Home = new[] { hx, hz }, E = e, S2 = s2, X = hx, Z = hz, Y = land.SampleY(hx, hz), Ry = fa + RY[k], Tr = fa + RY[k], Rest = fa + RY[k], D = 0 };
                a.Rip = Rand(); a.Ph = Rand() * 6.283;
                A.Add(a);
            }
            return true;
        }

        // cpbValid()
        bool Valid() => Site != null && Free(Site.Rx, Site.Rz) && sites.WaterAt(CellAt(Site.Ex, Site.Ez));

        // cpbGo()
        public bool Go()
        {
            if (Site == null || St != "rest") return false;
            St = "trip"; Trips++;
            for (int n = 0; n < ORDER.Length; n++)
            {
                var a = A[ORDER[n]];
                a.D = n * .8; a.Wp.Clear(); a.Wp.Add(a.E); a.Wp.Add(a.S2); a.Wp.Add(a.E); a.Wp.Add(a.Home); a.Go = true;
            }
            return true;
        }

        // cpbHide()
        void Hide() { NDrawn = 0; BirdShown = WingsShown = false; }

        // back(k): the point on the back of capybara k, (0, .34, -.06) on its drawn matrix
        void Back(int k, out double x, out double y, out double z)
        {
            var o = BodyAt[k];
            x = o[0] - .06 * o[4] * Math.Sin(o[3]); y = o[1] + .34 * o[4]; z = o[2] - .06 * o[4] * Math.Cos(o[3]);
        }

        // updateCpb389(dt, t)
        Berths room;
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(5)) { if (NDrawn != 0) Hide(); Site = null; Chk = 0; return; }
            if (Site == null)
            {
                if ((Chk -= d) <= 0) { Chk = 5; if (FindSite()) Next = 10; }
                if (Site == null) { if (NDrawn != 0) Hide(); return; }
            }
            bool near = TerraMath.JsHypot(CamX() - Site.Rx, CamZ() - Site.Rz) < 30;
            if (St == "rest")
            {
                if ((Chk -= d) <= 0) { Chk = 15; if (!Valid() && !FindSite()) { Hide(); return; } }
                if (near && (Next -= d) <= 0) { Next = 25 + Rand() * 15; Go(); }
            }
            if (!near && NDrawn != 0) return;
            double wl = WaterY(), m = ReducedMotion ? 0 : 1;
            int wetN = 0, busy = 0; room ??= new Berths(land, A.Count, .54, .19);
            for (int i = 0; i < A.Count; i++)
            {
                var a = A[i];
                if (a.Go)
                {
                    busy++;
                    if ((a.D -= d) <= 0)
                    {
                        var w = a.Wp[0];
                        double dx = w[0] - a.X, dz = w[1] - a.Z, dl = TerraMath.JsHypot(dx, dz), v = (a.Wet ? .3 : .35) * (a.S < 1 ? 1.1 : 1);
                        if (dl <= v * d || dl < .01)
                        {
                            a.X = w[0]; a.Z = w[1]; a.Wp.RemoveAt(0);
                            if (a.Wp.Count == 0) { a.Go = false; a.Tr = a.Rest; }
                        }
                        else { a.X += dx / dl * v * d; a.Z += dz / dl * v * d; a.Tr = Math.Atan2(dx, dz); }
                    }
                }
                double da = a.Tr - a.Ry;
                while (da > Math.PI) da -= 6.283;
                while (da < -Math.PI) da += 6.283;
                a.Ry += da * Math.Min(1, d * 4);
                int c = CellAt(a.X, a.Z);
                bool wet = land.Inb((int)Math.Floor(a.X), (int)Math.Floor(a.Z)) && sites.WaterAt(c);
                if (wet) { wetN++; if (!L.Set.Contains(c)) Sea++; }
                if (wet && !a.Wet) { Ripple?.Invoke(a.X, a.Z); Ripples++; if (CamDist() < 26) { Tones++; this.Beep(320, .15, .006, "sine", 180); } }
                a.Wet = wet;
                if (wet && (a.Rip -= d) <= 0) { a.Rip = 1.2 + Rand() * .4; Ripple?.Invoke(a.X + Math.Sin(a.Ry) * .25 * a.S, a.Z + Math.Cos(a.Ry) * .25 * a.S); Ripples++; }
                bool rest = !a.Go, walking = a.Go && a.D <= 0 && !wet;
                double ty = Math.Max(land.SampleY(a.X, a.Z), wl - .2 * a.S) - (rest ? .07 * a.S : 0) + (walking ? .012 * Math.Abs(Math.Sin(t * 9 + a.Ph)) * m : 0) + (wet ? .008 * Math.Sin(t * 2 + a.Ph) * m : 0);
                a.Y += (ty - a.Y) * Math.Min(1, d * 6);
                var o = BodyAt[i];
                double gx = a.X, gz = a.Z, up = room.At(i, ref gx, ref gz, a.Ry, true, a.Go && a.D <= 0, a.S);   // step U889
                o[0] = gx + TerraMath.Wdx(gx, gz); o[1] = a.Y + (wet ? 0 : up); o[2] = gz + TerraMath.Wdz(gx, gz); o[3] = a.Ry; o[4] = a.S;
                var hd = HeadAt[i];
                hd[0] = rest ? .35 * Math.Sin(t * .3 + a.Ph) * m : 0;
                hd[1] = wet ? -.2 : rest ? .12 + .1 * Math.Sin(t * .21 + a.Ph) * m + .03 * Math.Sin(t * 9 + a.Ph) * m : .05 * Math.Sin(t * 9 + a.Ph) * m;
            }
            MaxWet = Math.Max(MaxWet, wetN); room.Part(d);
            if (St == "trip" && busy == 0) St = "rest";
            if (!Said && wetN > 0 && CamDist() < 26 && TerraMath.JsHypot(CamX() - Site.Rx, CamZ() - Site.Rz) < 16)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.4f);
            }
            // the bird
            double bx, by, bz;
            if (B.F == null && (B.Next -= d) <= 0)
            {
                B.Next = 8 + Rand() * 6;
                Back(B.On, out bx, out by, out bz);
                B.F = new Flight { X0 = bx, Y0 = by, Z0 = bz, To = 1 - B.On, T = 0 };
                B.Flights++;
            }
            bool fl = false;
            if (B.F != null)
            {
                var f = B.F;
                double k = Math.Min(1, (f.T += d) / 1.2), q = TerraMath.SStep(0, 1, k);
                Back(f.To, out bx, out by, out bz);
                double x = f.X0 + (bx - f.X0) * q, z = f.Z0 + (bz - f.Z0) * q, y = f.Y0 + (by - f.Y0) * q + .4 * Math.Sin(Math.PI * k);
                if (TerraMath.JsHypot(bx - f.X0, bz - f.Z0) > .05) B.Ry = Math.Atan2(bx - f.X0, bz - f.Z0);
                B.X = x; B.Y = y; B.Z = z; fl = true;
                if (k >= 1) { B.On = f.To; B.F = null; }
            }
            else { Back(B.On, out bx, out by, out bz); B.X = bx; B.Y = by; B.Z = bz; B.Ry = A[B.On].Ry + .2 * Math.Sin(t * .7) * m; }
            BirdAt[0] = B.X; BirdAt[1] = B.Y; BirdAt[2] = B.Z; BirdAt[3] = B.Ry;
            if (fl) Flap = (.2 + .9 * Math.Abs(Math.Sin(t * 22))) * (m != 0 ? 1 : .4);
            NDrawn = A.Count; BirdShown = A.Count > 0; WingsShown = fl && A.Count > 0;
        }
    }
}
