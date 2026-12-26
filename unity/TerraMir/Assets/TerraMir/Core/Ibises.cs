// Scarlet ibises on the shores of the Far land (step U275), the prototype's updateIbs396 (IBS, ibsShore, ibsFree, ibsCircle,
// ibsSite, ibsPatch, ibsPick, ibsFly): while the Far land is open, before late evening (eve < .9), without rain over .3 and the camera
// under 34, the flock's circle within 14 of the view (and over water); the flock fades in and out (half as fast in the air). The
// place (looked for every 3 s on the ground when there is none, or the view is 14 away, and it has faded): the shore points within 10
// of the view on every edge between the Far land's meadow and water whose dry side is free (no object, no tree within 1.1, 1.3 or
// more from the capybaras' resting place): a dry point .15 onto land and a wading point .12 into the water. A patch is a dry point
// (4 or more from the tapirs' bathing place) with 10 or more shore points within 2.6 and a circle over open water off it (3.2, 2.6 or
// 2 out along the shore's mean normal, radius 2.2, 1.8 or 1.4, 13 of 16 rim points on water). Seven birds (1.2 times their size) walk
// .22 a second to free points within 1.2 and probe 1.5–3 s (neck down, bill in the mud, ripples when wading). Every 40–60 s the flock
// rises (1.6 s), circles over the water (2.2–2.6 above it, .5 a second, 14 s) and glides down to another patch within 6. The
// chronicle and a message on the first flight near the view. Looks and sound only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Ibises
    {
        public const string CHRON = "ibs396";       // «Над берегом Дальней земли пролетела стая алых ибисов»
        public const string SEEN_T = "Алые ибисы поднялись над водой";
        public const int N = 7;
        public const double SZ = 1.2;               // their size (S)
        public static readonly string[] STATES = { "probe", "walk", "up", "circle", "down" };
        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        static readonly double[][] RINGS = { new[] { 3.2, 2.2 }, new[] { 2.6, 1.8 }, new[] { 2, 1.4 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<double[]> TapirsAt = () => null;   // TPR.E, the tapirs' bathing place [x, z], or null
        public Action<double, double> Ripple;       // ripple(x, z)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public sealed class Pt { public double X, Z; public bool Wet; public int Nx, Nz; }
        public sealed class Patch { public double X, Z, Cx, Cz, R; public List<Pt> Pts; }
        public sealed class Bird
        {
            public int N; public string St = "probe"; public bool Wet, Tw;
            public double X, Z, Ry, T, Dur, Fx, Fz, Tx, Tz, Ph, Y, Fy, Th, Rb, H, Dd = 2.2, Px, Pz, Rip;
        }

        // IBS
        public double K, Chk, R = 2, Next = 45, MinSep = 9, Air, Hi, Far, Fr;
        public bool L;                              // a flock is placed
        public double[] C, Fc;                      // the circle's middle [x, z]; the one they fly round
        public List<Pt> Pts = new List<Pt>();
        public Patch P;                             // IBS.patch
        public int Sites, Flights, Probes, Bad;
        public string Why = "", St = "ground";
        public bool Said;
        public readonly List<Bird> B = new List<Bird>();
        // drawn while Shown, each bird (YXZ, each [x, y, z, turn about y, then about x or z, size]): on the ground the standing body
        // at BodyAt [.., pitch]; with Fly the flying body at BodyAt [.., pitch] and its wings at WingAt[2n] (left) and WingAt[2n + 1]
        // (right) [.., flap about z, size]; always its neck at NeckAt [.., about x] and its head at HeadAt [.., about x]
        public bool Shown;
        public readonly bool[] Fly = new bool[N];
        public readonly double[][] BodyAt = new double[N][], WingAt = new double[2 * N][], NeckAt = new double[N][], HeadAt = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Bustards drf; readonly Capybaras cpb;

        public Ibises(LandShape land, Lands lands, Construction sites, Bustards drf, Capybaras cpb, int seed = 396)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.drf = drf; this.cpb = cpb;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { BodyAt[k] = new double[6]; NeckAt[k] = new double[6]; HeadAt[k] = new double[6]; }
            for (int k = 0; k < 2 * N; k++) WingAt[k] = new double[6];
        }

        public bool Ok() => lands.LandOpen(5) && Eve() < .9 && !(WetK() > .3) && CamDist() < 34;   // ibsOk

        // ibsWet(x, z)
        public bool Wet(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            return land.Inb(i, j) && sites.WaterAt(land.Idx(i, j));
        }

        // ibsFree(x, z)
        bool Free(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            if (!drf.Meadow(land.Idx(i, j))) return false;
            for (int b = j - 2; b <= j + 2; b++)
                for (int a = i - 2; a <= i + 2; a++)
                {
                    if (!land.Inb(a, b)) continue;
                    int o = land.Obj[land.Idx(a, b)];
                    if (o != 0 && TerraMath.JsHypot(a + .5 - x, b + .5 - z) < (o == Flora.T_TREE ? 1.1 : .55)) return false;
                }
            return !(cpb != null && cpb.Site != null && TerraMath.JsHypot(x - cpb.Site.Rx, z - cpb.Site.Rz) < 1.3);
        }

        // ibsShore()
        List<Pt> Shore()
        {
            var o = new List<Pt>(); int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            for (int j = cj - 10; j <= cj + 10; j++)
                for (int i = ci - 10; i <= ci + 10; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    if (!drf.Meadow(land.Idx(i, j))) continue;
                    foreach (var D in DIRS)
                    {
                        if (!Wet(i + D[0] + .5, j + D[1] + .5)) continue;
                        double ex = i + .5 + D[0] * .5, ez = j + .5 + D[1] * .5, dx = ex - D[0] * .15, dz = ez - D[1] * .15;
                        if (!Free(dx, dz)) continue;
                        o.Add(new Pt { X = dx, Z = dz, Nx = D[0], Nz = D[1] });
                        o.Add(new Pt { X = ex + D[0] * .12, Z = ez + D[1] * .12, Wet = true, Nx = D[0], Nz = D[1] });
                    }
                }
            return o;
        }

        // ibsCircle(p): a circle over open water off the shore at (x, z) with these points
        bool Circle(double x, double z, List<Pt> pts, out double cx, out double cz, out double rr)
        {
            cx = cz = rr = 0;
            double nx = 0, nz = 0;
            foreach (var o in pts) { nx += o.Nx; nz += o.Nz; }
            double nl = TerraMath.JsHypot(nx, nz);
            if (nl < .01) return false;
            nx /= nl; nz /= nl;
            foreach (var g in RINGS)
            {
                double dd = g[0], r = g[1], px = x + nx * dd, pz = z + nz * dd;
                if (!Wet(px, pz)) continue;
                int w = 0;
                for (int k = 0; k < 16; k++) { double a = k / 16.0 * 6.283; if (Wet(px + Math.Sin(a) * (r + .4), pz + Math.Cos(a) * (r + .4))) w++; }
                if (w >= 13) { cx = px; cz = pz; rr = r; return true; }
            }
            return false;
        }

        // ibsSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            var pts = Shore();
            if (pts.Count < 12) { Why = "noshore"; return false; }
            Pts = pts; Sites++;
            var p = PatchNear(null);
            if (p == null) { Why = "nopatch"; Pts = new List<Pt>(); return false; }
            P = p; C = new[] { p.Cx, p.Cz }; R = p.R; L = true; K = 0; St = "ground"; Next = 40 + Rand() * 20;
            var used = new List<Pt>(); B.Clear();
            for (int n = 0; n < N; n++)
            {
                var q = Pick(p, null, used);
                if (q == null) break;
                used.Add(q);
                var b = new Bird { N = n, X = q.X, Z = q.Z, Wet = q.Wet, Tx = q.X, Tz = q.Z, Tw = q.Wet, Px = q.X, Pz = q.Z };
                b.Ry = Rand() * 6.283; b.Dur = 1 + Rand() * 2; b.Ph = Rand() * 6.283;
                B.Add(b);
            }
            if (B.Count < 5) { Why = "few"; L = false; C = null; B.Clear(); return false; }
            return true;
        }

        // ibsPatch(avoid): the best patch (within 6 of avoid when given)
        Patch PatchNear(double[] avoid)
        {
            Patch best = null; double bs = -1e9;
            var tp = TapirsAt != null ? TapirsAt() : null;
            foreach (var c in Pts)
            {
                if (c.Wet) continue;
                if (tp != null && TerraMath.JsHypot(c.X - tp[0], c.Z - tp[1]) < 4) continue;
                if (avoid != null && TerraMath.JsHypot(c.X - avoid[0], c.Z - avoid[1]) > 6) continue;
                var near = Pts.FindAll(o => TerraMath.JsHypot(o.X - c.X, o.Z - c.Z) < 2.6);
                if (near.Count < 10) continue;
                bool onScr = false;
                if (Project != null)
                {
                    var v = Project(c.X, land.SampleY(c.X, c.Z), c.Z);
                    onScr = v[2] < 1 && Math.Abs(v[0]) < .8 && Math.Abs(v[1]) < .75;
                }
                double sc = -TerraMath.JsHypot(c.X - CamX(), c.Z - CamZ()) * .5 + (onScr ? 4 : 0) + (avoid != null ? Math.Min(3, TerraMath.JsHypot(c.X - avoid[0], c.Z - avoid[1])) * 2 : 0) + Rand() * .5;
                if (sc <= bs) continue;
                if (!Circle(c.X, c.Z, near, out double cx, out double cz, out double rr)) continue;
                bs = sc; best = new Patch { X = c.X, Z = c.Z, Pts = near, Cx = cx, Cz = cz, R = rr };
            }
            return best;
        }

        // ibsPick(p, b, used): a free point of the patch (within 1.2 of bird b when given), or null
        Pt Pick(Patch p, Bird b, List<Pt> used)
        {
            var opt = p.Pts.FindAll(o => (b == null || (TerraMath.JsHypot(o.X - b.X, o.Z - b.Z) < 1.2 && TerraMath.JsHypot(o.X - b.X, o.Z - b.Z) > .15))
                && !used.Exists(u => TerraMath.JsHypot(u.X - o.X, u.Z - o.Z) < .3)
                && !B.Exists(q => q != b && (TerraMath.JsHypot(q.X - o.X, q.Z - o.Z) < .3 || TerraMath.JsHypot(q.Tx - o.X, q.Tz - o.Z) < .3)));
            return opt.Count > 0 ? opt[(int)Math.Floor(Rand() * opt.Count)] : null;
        }

        // ibsFly(): the flock rises, circles and lands at another patch
        public bool TakeOff()
        {
            if (!L || St != "ground" || B.Count == 0) return false;
            St = "air"; Flights++; Air = 0;
            double wl = WaterY(); Fc = C; Fr = R;
            var op = P; var np = PatchNear(new[] { op.X, op.Z }) ?? op; P = np;
            var used = new List<Pt>();
            for (int n = 0; n < B.Count; n++)
            {
                var b = B[n];
                b.St = "up"; b.T = -Rand() * .6; b.Fx = b.X; b.Fz = b.Z; b.Fy = b.Y;
                b.Th = Math.Atan2(op.X - Fc[0], op.Z - Fc[1]) + (n - 3) * .32; b.Rb = Fr * (.82 + .09 * (n % 3)); b.H = wl + 2.2 + .13 * ((n * 2) % 5);
                var q = Pick(np, null, used) ?? np.Pts[n % np.Pts.Count];
                used.Add(q); b.Tx = q.X; b.Tz = q.Z; b.Tw = q.Wet;
            }
            if (CamDist() < 30 && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 12)
            {
                Tone?.Invoke(240, .3, .008, "sawtooth", 110, 0);
                if (!Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
            }
            return true;
        }

        // ibsGroundY(x, z, wet)
        double GroundY(double x, double z, bool wet) => wet ? Math.Max(land.StandY(x, z), WaterY() - .06) : land.StandY(x, z);

        // updateIbs396(dt, t)
        Berths room;
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if ((Chk -= d) <= 0)
            {
                Chk = 3;
                if (Ok() && St == "ground")
                {
                    bool far = C == null || TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) > 14;
                    if (far && K < .01) Site();
                }
            }
            bool show = Ok() && L && B.Count > 0 && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 14 && Wet(C[0], C[1]);
            K = !L ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * d * (St == "air" ? .5 : 1)));
            if (!(K > 0)) { Shown = false; return; }
            double m = ReducedMotion ? 0 : 1, kk = K, wl = WaterY();
            if (St == "ground" && (Next -= d) <= 0) { Next = 40 + Rand() * 20; TakeOff(); }
            if (St == "air")
            {
                Air += d;
                if (B.TrueForAll(o => o.St == "probe" || o.St == "walk")) { St = "ground"; C = new[] { P.Cx, P.Cz }; R = P.R; }
            }
            room ??= new Berths(land, B.Count, .42, .17);
            foreach (var b in B)
            {
                b.T += d;
                double neck = .25, head = .35, bp = 0, flap = 0, pitch = 0;
                bool fly = false;
                if (b.St == "walk")
                {
                    double k = Math.Min(1, b.T / b.Dur);
                    b.X = b.Fx + (b.Tx - b.Fx) * k; b.Z = b.Fz + (b.Tz - b.Fz) * k; b.Y = GroundY(b.X, b.Z, k > .5 ? b.Tw : b.Wet);
                    neck = .3 + .12 * Math.Sin(t * 9 + b.Ph) * m;
                    if (k >= 1) { b.Wet = b.Tw; b.St = "probe"; b.T = 0; b.Dur = 1.5 + Rand() * 1.5; }
                }
                else if (b.St == "probe")
                {
                    b.Y = GroundY(b.X, b.Z, b.Wet); neck = 1.9 + .12 * Math.Sin(t * 6 + b.Ph) * m; head = 1.3; bp = .3;
                    if (b.Wet && (b.Rip -= d) <= 0) { b.Rip = 1.4 + Rand(); Ripple?.Invoke(b.X + Math.Sin(b.Ry) * .25 * SZ, b.Z + Math.Cos(b.Ry) * .25 * SZ); }
                    if (b.T >= b.Dur)
                    {
                        Probes++;
                        var q = Pick(P, b, new List<Pt>());
                        if (q != null && St == "ground")
                        {
                            b.St = "walk"; b.T = 0; b.Fx = b.X; b.Fz = b.Z; b.Tx = q.X; b.Tz = q.Z; b.Tw = q.Wet;
                            b.Dur = Math.Max(.6, TerraMath.JsHypot(q.X - b.X, q.Z - b.Z) / .22); b.Ry = Math.Atan2(q.X - b.X, q.Z - b.Z);
                        }
                        else { b.T = 0; b.Dur = 1 + Rand(); b.Ry += (Rand() - .5) * 1.2; }
                    }
                }
                else
                {
                    fly = true; neck = 1.45; head = .45;
                    const double w = .5;
                    if (b.St == "up")
                    {
                        if (b.T < 0) { fly = false; b.Y = GroundY(b.X, b.Z, b.Wet); neck = .15; head = .3; }
                        else
                        {
                            double k = Math.Min(1, b.T / 1.6), th = b.Th + w * b.T, cx = Fc[0] + Math.Sin(th) * b.Rb, cz = Fc[1] + Math.Cos(th) * b.Rb, e = k * k * (3 - 2 * k);
                            b.X = b.Fx + (cx - b.Fx) * e; b.Z = b.Fz + (cz - b.Fz) * e; b.Y = b.Fy + (b.H - b.Fy) * Math.Pow(k, .7); flap = Math.Sin(t * 14 + b.Ph) * .8 * m;
                            if (k >= 1) { b.St = "circle"; b.T = 0; b.Th = th; }
                        }
                    }
                    else if (b.St == "circle")
                    {
                        double th = b.Th + w * b.T;
                        b.X = Fc[0] + Math.Sin(th) * b.Rb; b.Z = Fc[1] + Math.Cos(th) * b.Rb; b.Y = b.H + .15 * Math.Sin(t * .9 + b.Ph) * m;
                        flap = (Math.Sin(t * 1.1 + b.Ph) > .2 ? Math.Sin(t * 12 + b.Ph) * .7 : .08) * m;
                        if (b.T >= 14 - 1.6) { b.St = "down"; b.T = 0; b.Fx = b.X; b.Fz = b.Z; b.Fy = b.Y; b.Dd = Math.Max(2.2, TerraMath.JsHypot(b.Tx - b.X, b.Tz - b.Z) / 2.5); }
                        Hi = Math.Max(Hi, b.Y - wl); Far = Math.Max(Far, TerraMath.JsHypot(b.X - Fc[0], b.Z - Fc[1]) / Fr);
                    }
                    else if (b.St == "down")
                    {
                        double k = Math.Min(1, b.T / b.Dd), e = k * k * (3 - 2 * k), gy = GroundY(b.Tx, b.Tz, b.Tw);
                        b.X = b.Fx + (b.Tx - b.Fx) * e; b.Z = b.Fz + (b.Tz - b.Fz) * e; b.Y = gy + (b.Fy - gy) * (1 - Math.Pow(k, 1.6));
                        flap = (k > .75 ? Math.Sin(t * 16 + b.Ph) * .9 : .15) * m;
                        if (k >= 1) { b.X = b.Tx; b.Z = b.Tz; b.Wet = b.Tw; b.Y = gy; b.St = "probe"; b.T = 0; b.Dur = 1 + Rand(); fly = false; }
                    }
                    double dx = b.X - b.Px, dz = b.Z - b.Pz;
                    if (fly && TerraMath.JsHypot(dx, dz) > 1e-4) b.Ry = Math.Atan2(dx, dz);
                    if (fly) pitch = b.St == "up" ? -.25 : b.St == "down" ? .15 : 0;
                }
                b.Px = b.X; b.Pz = b.Z;
                if (!fly)
                {
                    int c = land.Idx(Math.Max(0, Math.Min(land.W - 1, (int)Math.Floor(b.X))), Math.Max(0, Math.Min(land.H - 1, (int)Math.Floor(b.Z))));
                    if (!(Wet(b.X, b.Z) || drf.Meadow(c))) Bad++;
                    foreach (var o in B)
                        if (o != b && o.St != "up" && o.St != "circle" && o.St != "down") MinSep = Math.Min(MinSep, TerraMath.JsHypot(o.X - b.X, o.Z - b.Z));
                }
                double ax = b.X, az = b.Z; b.Y += room.At(b.N, ref ax, ref az, b.Ry, !fly, b.St == "walk");   // step U889
                double bx = ax + (fly ? 0 : TerraMath.Wdx(ax, az)), bz = az + (fly ? 0 : TerraMath.Wdz(ax, az)), sk = SZ * kk, cr = Math.Cos(b.Ry), sr = Math.Sin(b.Ry);
                int n = b.N;
                Fly[n] = fly;
                var u = BodyAt[n]; u[0] = bx; u[1] = b.Y; u[2] = bz; u[3] = b.Ry; u[4] = fly ? pitch : bp; u[5] = sk;
                if (fly)
                    for (int sd = -1; sd <= 1; sd += 2)
                    {
                        var g = WingAt[n * 2 + (sd > 0 ? 1 : 0)];
                        g[0] = bx + (sd * .06 * cr + .03 * sr) * sk; g[1] = b.Y + .27 * sk; g[2] = bz + (-sd * .06 * sr + .03 * cr) * sk; g[3] = b.Ry + (sd > 0 ? 0 : Math.PI); g[4] = flap; g[5] = sk;
                    }
                if (fly) bp = pitch;
                double hy = .29 * Math.Cos(bp) - .1 * Math.Sin(bp), hz = .29 * Math.Sin(bp) + .1 * Math.Cos(bp), ty = hy + .17 * Math.Cos(neck), tz = hz + .17 * Math.Sin(neck);
                var nk = NeckAt[n]; nk[0] = bx + sr * hz * sk; nk[1] = b.Y + hy * sk; nk[2] = bz + cr * hz * sk; nk[3] = b.Ry; nk[4] = neck; nk[5] = sk;
                var hd = HeadAt[n]; hd[0] = bx + sr * tz * sk; hd[1] = b.Y + ty * sk; hd[2] = bz + cr * tz * sk; hd[3] = b.Ry; hd[4] = head; hd[5] = sk;
            }
            room.Part(d); Shown = true;
        }
    }
}
