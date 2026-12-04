// The lambs at the weaver's or a farm (step U440), the prototype's updateLamb184, in early summer (the page's spring past .15 or
// summer before .4; the Unity world is always summer, so summer before .4), by day (eve under .7), with the camera within 40.
// While they are off, every 20 s (40 after a start) they look for a home: of the finished weaver's and farms (the sheep's
// homes, Core/Sheep) within 14 of the view whose middle shows on the screen, the first with the most placed sheep, two or
// more. One lamb for each placed sheep of that home, at most three, each beside its mother (an index into the flock), grows
// in over 1 s. follow: it trots (.45 a second) to a spot .25 behind and to one side of her when over .12 away and that spot
// is her home's ground within 1 of her, else idles 1 to 3 s; then frolic (two in five: two to four pronks of .38 s, straight
// up .12 with a small step onto that ground, a thin bleat on the first when near the view), nurse (one in four, when she
// stands still and no other lamb nurses there: 3 to 4 s under her side, facing back, head up, the tail wagging fast; she is
// held still: her aim where she stands, her wait at least 1 s), or follow again. They shrink out over .8 s when the hour or
// the view no longer fit, the home is gone or over 25 from the view, or fewer than two of its sheep are placed, and look
// again 20 s later. The first time a grown lamb is near the view the chronicle notes it, with a message (a message too when
// 300 s have passed since the last). Looks and sound only: not saved. Positions are on the grid; the drawing adds the
// ground's warp. Drawn: each lamb and its tail at their three.js matrices.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Lamb
    {
        public int M;                                  // the mother: an index into the flock
        public double X, Z, Rot, U, Dur, Sx, Sz, Tx, Tz, Grow, Ph;
        public int Hops, Side;
        public Lambs.Doing St;
    }

    public sealed class Lambs
    {
        public const string CHRON = "lamb1";       // «У овец впервые появились ягнята»
        public const string SEEN_T = "У овец появились ягнята";
        public const int MAX = 3;
        public enum Doing { Follow, Frolic, Nurse }
        public Func<double> Rand;                  // Math.random
        public Func<double> Eve;                   // eve
        public Func<double> Phase;                 // seasonPos() % 1 in summer (summerPhase325)
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<double> Now;                   // the page's time, the message's clock (null: the update's t)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;   // tone(f, dur, vol, type, end f, delay)

        // YG
        public bool On, Said;
        public double Cool = 20, ToastT, Out;
        public int N, Pronks, Nurses;
        public Building B;                         // the home
        public string Why = "";
        public readonly List<Lamb> List = new List<Lamb>();   // ygL
        // drawn: NB lambs, each its body (ygD: Euler YXZ (pitch, turn, roll), the size) and its tail (the body · translation
        // (0, .14, -.095) · rotation z wag) as three.js matrices
        public int NB;
        public readonly double[][] BodyM = new double[MAX][], TailM = new double[MAX][];
        readonly double[] x4 = new double[16], t4 = new double[16];
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Flock flock;

        public Lambs(LandShape land, Lands lands, Construction sites, Flock flock, int seed = 184)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.flock = flock;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < MAX; k++) { BodyM[k] = new double[16]; TailM[k] = new double[16]; }
        }

        int CellAt(double x, double z) => Guide.CellAt(land, x, z);
        bool NearCam(int c) => TerraMath.JsHypot(c % land.W + .5 - CamX(), Math.Floor((double)c / land.W) + .5 - CamZ()) < 12 && CamDist() < 40;
        int Placed(Building b) { int k = 0; foreach (var h in flock.List) if (h.B == b && h.Ok) k++; return k; }

        // ygWant()
        public bool Want() => (Phase != null ? Phase() : 0) < .4 && (Eve != null ? Eve() : 0) < .7 && CamDist() < 40;

        // ygHome(): the finished weaver's and farms within 14 of the view, in the buildings' order
        List<Building> Homes()
        {
            var r = new List<Building>();
            foreach (var b in sites.List)
                if ((b.T == "weaver" || b.T == "farm") && b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J))
                    && TerraMath.JsHypot(b.I + 1 - CamX(), b.J + 1 - CamZ()) < 14) r.Add(b);
            return r;
        }

        // ygStart(): 1 when they start, else Why says why not
        public bool Start()
        {
            Why = "";
            if (On) { Why = "busy"; return false; }
            Building best = null; int bn = 1;
            foreach (var b in Homes())
            {
                int k = Placed(b);
                double x = b.I + 1, z = b.J + 1;
                var v = Project != null ? Project(x + TerraMath.Wdx(x, z), land.StandY(x, z), z + TerraMath.Wdz(x, z)) : new double[3];
                if (v[2] >= 1 || Math.Abs(v[0]) > .85 || Math.Abs(v[1]) > .85) continue;
                if (k > bn) { bn = k; best = b; }
            }
            if (best == null) { Why = "nosheep"; return false; }
            List.Clear();
            for (int k = 0; k < flock.List.Count; k++)
            {
                var h = flock.List[k];
                if (h.B != best || !h.Ok || List.Count >= MAX) continue;
                double a = h.Rot + Math.PI * .75;
                double dur = 1 + Rand() * 2, ph = Rand() * 6; int side = Rand() < .5 ? -1 : 1;
                List.Add(new Lamb { M = k, X = h.X + Math.Sin(a) * .25, Z = h.Z + Math.Cos(a) * .25, Rot = h.Rot, St = Doing.Follow, Dur = dur, Ph = ph, Side = side });
            }
            On = true; B = best; Said = false; Out = 0; N++;
            return true;
        }

        // ygOk(L, x, z): the home's ground within 1 of the mother
        bool Ok(Lamb l, double x, double z)
        {
            var m = flock.List[l.M]; int c = CellAt(x, z);
            return c >= 0 && flock.Land(c, B) && TerraMath.JsHypot(x - m.X, z - m.Z) < 1;
        }

        // ygNext(L)
        void Next(Lamb l)
        {
            var m = flock.List[l.M]; double r = Rand();
            if (r < .4) { l.St = Doing.Frolic; l.Hops = 2 + (int)Math.Floor(Rand() * 3); l.U = 0; Hop(l, true); return; }
            if (r < .65 && TerraMath.JsHypot(m.Tx - m.X, m.Tz - m.Z) < .05 && !List.Exists(o => o != l && o.M == l.M && o.St == Doing.Nurse))
            {
                l.St = Doing.Nurse; l.U = 0; l.Dur = 3 + Rand(); Nurses++; return;
            }
            l.St = Doing.Follow; l.U = 0; l.Dur = 1 + Rand() * 2;
        }

        // ygHop(L, first)
        void Hop(Lamb l, bool first)
        {
            double nx = l.X, nz = l.Z;
            for (int q = 0; q < 6; q++)
            {
                double a = Rand() * 6.283, x = l.X + Math.Sin(a) * .12, z = l.Z + Math.Cos(a) * .12;
                if (Ok(l, x, z)) { nx = x; nz = z; l.Rot = a; break; }
            }
            l.Sx = l.X; l.Sz = l.Z; l.Tx = nx; l.Tz = nz; l.U = 0; l.Dur = .38; Pronks++;
            if (first && TerraMath.JsHypot(l.X - CamX(), l.Z - CamZ()) < 12 && CamDist() < 36)
            {
                Tone?.Invoke(700, .22, .009, "triangle", 640, 0);
                Tone?.Invoke(690, .1, .006, "triangle", 600, .18);
            }
        }

        static double Wrap(double da)
        {
            while (da > Math.PI) da -= 2 * Math.PI;
            while (da < -Math.PI) da += 2 * Math.PI;
            return da;
        }

        static void Set(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0;
            e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }

        // three.js's Matrix4.multiply (a = a · b), column by column
        void Mul(double[] a, double[] b)
        {
            var c = t4; Array.Copy(a, c, 16);
            for (int j = 0; j < 4; j++)
                for (int r = 0; r < 4; r++)
                    a[j * 4 + r] = c[r] * b[j * 4] + c[4 + r] * b[j * 4 + 1] + c[8 + r] * b[j * 4 + 2] + c[12 + r] * b[j * 4 + 3];
        }

        // updateLamb184(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                NB = 0;
                if (!Want() || (Cool -= dt) > 0) return;
                Cool = Start() ? 40 : 20; return;
            }
            var b = B;
            bool alive = b != null && sites.List.Contains(b) && b.Done && !lands.Hidden(land.Idx(b.I, b.J))
                         && TerraMath.JsHypot(b.I + 1 - CamX(), b.J + 1 - CamZ()) < 25 && Placed(b) >= 2;
            if (Out == 0 && (!Want() || !alive)) { Out = .8; Why = !alive ? "home" : "want"; }
            if (Out != 0)
            {
                Out -= dt;
                if (Out <= 0) { On = false; Out = 0; List.Clear(); NB = 0; Cool = 20; return; }
            }
            double mo = ReducedMotion ? 0 : 1; int n = 0;
            foreach (var l in List)
            {
                var m = flock.List[l.M];
                if (m.B != b || !m.Ok)
                {
                    int k = flock.List.FindIndex(h => h.B == b && h.Ok);
                    if (k < 0) continue;
                    l.M = k; continue;
                }
                l.Grow = Out != 0 ? Math.Max(0, Out / .8) : Math.Min(1, l.Grow + dt); l.U += dt;
                double e = Math.Min(1, l.U / l.Dur), lift = 0, pitch = 0, roll = 0, wag = .1 * Math.Sin(t * 3 + l.Ph) * mo;
                if (l.St == Doing.Follow)
                {
                    double a = m.Rot + Math.PI * (1 - .3 * l.Side), gx = m.X + Math.Sin(a) * .25, gz = m.Z + Math.Cos(a) * .25, dx = gx - l.X, dz = gz - l.Z,
                        d = TerraMath.JsHypot(dx, dz);
                    if (d > .12 && Ok(l, gx, gz))
                    {
                        double sp = Math.Min(d, .45 * dt); l.X += dx / d * sp; l.Z += dz / d * sp;
                        l.Rot += Wrap(Math.Atan2(dx, dz) - l.Rot) * Math.Min(1, dt * 6);
                        lift = Math.Abs(Math.Sin(t * 13 + l.Ph)) * .012 * mo; l.U = Math.Min(l.U, l.Dur * .5);
                    }
                    else if (e >= 1) Next(l);
                }
                else if (l.St == Doing.Frolic)
                {
                    l.X = l.Sx + (l.Tx - l.Sx) * e; l.Z = l.Sz + (l.Tz - l.Sz) * e;
                    lift = Math.Sin(Math.PI * e) * .12 * (mo != 0 ? mo : .3); pitch = -.15 * Math.Sin(Math.PI * e * 2) * mo;
                    roll = .12 * Math.Sin(Math.PI * e) * l.Side * mo; wag = .5 * Math.Sin(t * 14) * mo;
                    if (e >= 1)
                    {
                        if (--l.Hops > 0) Hop(l, false);
                        else { l.St = Doing.Follow; l.U = 0; l.Dur = 1 + Rand() * 2; }
                    }
                }
                else
                {
                    double r = m.Rot, gx = m.X + Math.Cos(r) * .11 * l.Side - Math.Sin(r) * .02, gz = m.Z - Math.Sin(r) * .11 * l.Side - Math.Cos(r) * .02,
                        dx = gx - l.X, dz = gz - l.Z, d = TerraMath.JsHypot(dx, dz);
                    m.Tx = m.X; m.Tz = m.Z; m.Wait = Math.Max(m.Wait, 1);
                    if (d > .02) { double sp = Math.Min(d, .4 * dt); l.X += dx / d * sp; l.Z += dz / d * sp; }
                    l.Rot += Wrap(r + Math.PI - l.Rot) * Math.Min(1, dt * 5);
                    pitch = -.3; wag = .6 * Math.Sin(t * 22) * mo; roll = .05 * Math.Sin(t * 9) * mo;
                    if (e >= 1) { l.St = Doing.Follow; l.U = 0; l.Dur = 1 + Rand() * 2; }
                }
                if (!Said && l.Grow > .9 && NearCam(CellAt(l.X, l.Z)))
                {
                    Said = true; double now = Now != null ? Now() : t;
                    if ((ChronOnce != null && ChronOnce(CHRON)) || ToastT == 0 || now - ToastT > 300) { ToastT = now; Toast?.Invoke(SEEN_T, 3.2f); }
                }
                // compose(position, the quaternion of Euler (pitch, turn, roll, 'YXZ'), (g, g, g))
                double g = Math.Max(.01, l.Grow);
                double c1 = Math.Cos(pitch / 2), c2 = Math.Cos(l.Rot / 2), c3 = Math.Cos(roll / 2), s1 = Math.Sin(pitch / 2), s2 = Math.Sin(l.Rot / 2), s3 = Math.Sin(roll / 2);
                double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 - s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 + s1 * s2 * s3;
                double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
                var bm = BodyM[n];
                Set(bm, (1 - (yy + zz)) * g, (xy + wz) * g, (xz - wy) * g, (xy - wz) * g, (1 - (xx + zz)) * g, (yz + wx) * g, (xz + wy) * g, (yz - wx) * g, (1 - (xx + yy)) * g,
                    l.X + TerraMath.Wdx(l.X, l.Z), land.StandY(l.X, l.Z) + lift, l.Z + TerraMath.Wdz(l.X, l.Z));
                // the tail: body · translation (0, .14, -.095) · rotation z (wag)
                var tm = TailM[n]; Array.Copy(bm, tm, 16);
                Set(x4, 1, 0, 0, 0, 1, 0, 0, 0, 1, 0, .14, -.095); Mul(tm, x4);
                double cw = Math.Cos(wag), sw = Math.Sin(wag);
                Set(x4, cw, sw, 0, -sw, cw, 0, 0, 0, 1, 0, 0, 0); Mul(tm, x4);
                n++;
            }
            NB = n;
        }
    }
}
