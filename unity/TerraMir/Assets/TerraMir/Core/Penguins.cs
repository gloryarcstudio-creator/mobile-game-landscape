// Penguins on the Bird Island (step U266), the prototype's updatePng385 (PNG, pngSite, pngGo, pngSplash, pngMove): while the Bird
// Island is open, before evening (eve < .8), without rain over .3 and the camera under 34. The place (looked for every 3 s when there
// is none or the view is 14 away and they have faded) like the iguanas' (a land cell with 6+ land in its 3 × 3 and the water within
// 2.5), but 3+ cells from the iguanas and with at least 1.2 of open water beyond the shore (W: up to 2.2 out). Six stand round it,
// flap and call. Every 25–40 s (the first after 8) they go bathing one after another (.8 s apart): waddle in single file .18 a second
// to the shore, rolling side to side, hop into the sea with a splash, swim out porpoising (a low leap every ~1.1 s), turn, swim back,
// hop out and waddle home. Drawn twice their size, fading in and out. The chronicle and a message on the first dive near the view.
// Looks and sound only, nothing is saved.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Penguins
    {
        public const string CHRON = "png385";       // «На Птичьем острове пингвины гуськом ушли купаться»
        public const string SEEN_T = "Пингвины гуськом идут к воде и ныряют";
        public const int N = 6, ND = 30;
        public const int STAND = 0, WAIT = 1, LINE = 2, DIVE = 3, OUT = 4, BACK = 5, HOP = 6, HOME = 7;
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<double> WaterY = () => LandShape.WATER;      // water.position.y
        public Action<double, double> Ripple;       // ripple(x, z)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public sealed class Png { public double Hx, Hz, Hy, X, Z, Y, Yaw, T, Wait, Ph, Flap, Sw, Leap, Fx, Fz, Tx, Tz; public int St; }
        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz; }

        // PNG
        public double K, Chk, Go = 8, MaxLeap;
        public double[] S, E, W, Dir;               // the place, the shore point, the turning point out at sea, the way to the sea
        public int Sites, Trips, Dives, Calls;
        public string Why = "";
        public bool Said;
        public readonly List<Png> B = new List<Png>();
        public readonly List<Drop> D = new List<Drop>();
        // drawn while Shown: NB penguins at At [x, y, z, turn about y, pitch about x, roll about z (YXZ), size]; on each the two flippers
        // at (∓ .026, .062, 0) turned about z by ∓ Fl[k]; NDrop drops at DropAt [x, y, z, size]
        public bool Shown;
        public int NB, NDrop;
        public readonly double[][] At = new double[N][], DropAt = new double[ND][];
        public readonly double[] Fl = new double[N];
        readonly LandShape land; readonly Lands lands; readonly Iguanas igu;

        public Penguins(LandShape land, Lands lands, Iguanas igu, int seed = 385)
        {
            this.land = land; this.lands = lands; this.igu = igu;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) At[k] = new double[7];
            for (int k = 0; k < ND; k++) DropAt[k] = new double[4];
        }

        public bool Ok() => lands.LandOpen(6) && Eve() < .8 && !(WetK() > .3) && CamDist() < 34;   // pngOk

        bool Water(int c) => land.Heights[c] <= 1 && land.BridgeAt[c] == 0 && land.Bld[c] == 0;   // waterAt

        // lifeGround68(c, 6) with no object
        bool Ground(int c) => land.Region[c] == 6 && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0
            && land.Path[c] == 0 && land.Obj[c] == 0 && !lands.Hidden(c);

        // pngSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(6)) { Why = "closed"; return false; }
            bool found = false; double bs = -1e9, bx = 0, bz = 0, ex = 0, ez = 0, dx = 0, dz = 0, wx = 0, wz = 0;
            double cx = CamX(), cz = CamZ();
            int ci = (int)Math.Floor(cx), cj = (int)Math.Floor(cz);
            for (int j = cj - 12; j <= cj + 12; j++)
                for (int i = ci - 12; i <= ci + 12; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!Ground(c)) continue;
                    double d = TerraMath.JsHypot(i + .5 - cx, j + .5 - cz);
                    if (d > 12) continue;
                    if (igu != null && igu.S != null && TerraMath.JsHypot(i + .5 - igu.S[0], j + .5 - igu.S[1]) < 3) continue;
                    int o = 0;
                    for (int b = j - 1; b <= j + 1; b++)
                        for (int a = i - 1; a <= i + 1; a++)
                            if (igu.Land(a + .5, b + .5)) o++;
                    if (o < 6) continue;
                    if (!igu.Edge(i + .5, j + .5, out double r, out double lx, out double lz, out double ux, out double uz)) continue;
                    double l = 0;
                    for (double s = .35; s <= 2.2 + 1e-6; s += .15)
                    {
                        int a = (int)Math.Floor(lx + ux * s), b = (int)Math.Floor(lz + uz * s);
                        if (!land.Inb(a, b) || !Water(land.Idx(a, b))) break;
                        l = s;
                    }
                    if (l < 1.2) continue;
                    bool onScr = false;
                    if (Project != null)
                    {
                        var v = Project(i + .5, land.SampleY(i + .5, j + .5), j + .5);
                        onScr = v[2] < 1 && Math.Abs(v[0]) < .8 && Math.Abs(v[1]) < .75;
                    }
                    double sc = -d + (onScr ? 8 : 0) - r * .5 + l * .5 + TerraMath.Hash(i + 385, j) * .3;
                    if (sc > bs) { bs = sc; found = true; bx = i + .5; bz = j + .5; ex = lx; ez = lz; dx = ux; dz = uz; wx = lx + ux * l; wz = lz + uz * l; }
                }
            if (!found) { Why = "noshore"; return false; }
            if (S == null || TerraMath.JsHypot(bx - S[0], bz - S[1]) > .01)
            {
                S = new[] { bx, bz }; K = 0; Sites++; E = new[] { ex, ez }; Dir = new[] { dx, dz }; W = new[] { wx, wz }; D.Clear(); Go = 8;
                B.Clear();
                for (int n = 0; n < N; n++)
                {
                    double hx = bx, hz = bz;
                    for (int q = 0; q < 24; q++)
                    {
                        double a = Rand() * 6.283, r = .1 + Rand() * .3, x = bx + Math.Sin(a) * r, z = bz + Math.Cos(a) * r;
                        if (igu.Land(x, z) && B.TrueForAll(g => TerraMath.JsHypot(g.Hx - x, g.Hz - z) > .13)) { hx = x; hz = z; break; }
                    }
                    var p = new Png { Hx = hx, Hz = hz, Hy = Math.Atan2(cx - hx, cz - hz) + (Rand() - .5) * 1.2, X = hx, Z = hz, St = STAND };
                    p.Ph = Rand() * 6.283;
                    B.Add(p);
                }
                foreach (var p in B) p.Yaw = p.Hy;
            }
            return true;
        }

        // pngGo(): all standing go bathing, the nearest to the shore first
        public bool StartTrip()
        {
            if (S == null || B.Exists(g => g.St != STAND)) return false;
            var o = B.OrderBy(g => TerraMath.JsHypot(g.X - E[0], g.Z - E[1])).ToList();   // a stable sort, as V8's
            for (int n = 0; n < o.Count; n++) { o[n].St = WAIT; o[n].Wait = n * .8; o[n].T = 0; }
            Trips++;
            return true;
        }

        // pngSplash(x, z, n)
        void Splash(double x, double z, int n)
        {
            Ripple?.Invoke(x, z);
            double wl = WaterY();
            for (int k = 0; k < n; k++)
            {
                if (D.Count >= ND) D.RemoveAt(0);
                double a = Rand() * 6.283, v = .15 + Rand() * .25;
                D.Add(new Drop { X = x, Y = wl + .01, Z = z, Vx = Math.Sin(a) * v, Vz = Math.Cos(a) * v, Vy = .5 + Rand() * .5 });
            }
        }

        // pngMove(q, tx, tz, sp, d): true when there
        static bool Move(Png q, double tx, double tz, double sp, double d)
        {
            double dx = tx - q.X, dz = tz - q.Z, l = TerraMath.JsHypot(dx, dz);
            if (l < .02) return true;
            double st = Math.Min(l, sp * d);
            q.X += dx / l * st; q.Z += dz / l * st;
            double da = Math.Atan2(dx, dz) - q.Yaw;
            da = Math.Atan2(Math.Sin(da), Math.Cos(da));
            q.Yaw += da * Math.Min(1, d * 6);
            return false;
        }

        Berths room;                                // step U981: they stand beside each other

        // updatePng385(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if ((Chk -= d) <= 0)
            {
                Chk = 3;
                if (Ok())
                {
                    bool far = S == null || TerraMath.JsHypot(CamX() - S[0], CamZ() - S[1]) > 14;
                    if (far && K < .01) Site();
                }
            }
            bool show = Ok() && S != null && TerraMath.JsHypot(CamX() - S[0], CamZ() - S[1]) < 14 && igu.Land(S[0], S[1]);
            K = S == null ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * d));
            if (!(K > 0)) { Shown = false; NB = NDrop = 0; return; }
            double k = K, sz = 2 * k, m = ReducedMotion ? 0 : 1, wl = WaterY();
            bool near = CamDist() < 24 && TerraMath.JsHypot(CamX() - S[0], CamZ() - S[1]) < 10;
            if (k > .9 && (Go -= d) <= 0) { Go = 25 + Rand() * 15; StartTrip(); }
            int n = 0; room ??= new Berths(land, N, .14, .11);
            foreach (var q in B)
            {
                q.T += d;
                double roll = 0, pitch = 0, y = land.SampleY(q.X, q.Z), fl = .25 + .1 * Math.Sin(t * 2 + q.Ph) * m;
                if (q.St == STAND)
                {
                    double da = q.Hy - q.Yaw; da = Math.Atan2(Math.Sin(da), Math.Cos(da)); q.Yaw += da * Math.Min(1, d * 2); q.Flap = Math.Max(0, q.Flap - d);
                    if (k > .9 && Rand() < d * .08)
                    {
                        q.Flap = 1.2;
                        if (near && Rand() < .5) { Calls++; Tone?.Invoke(520, .25, .008, "sawtooth", 380, 0); Tone?.Invoke(560, .3, .007, "sawtooth", 400, .3); }
                    }
                    if (q.Flap > 0) { fl = .4 + .5 * Math.Abs(Math.Sin(q.Flap * 14)) * m; pitch = -.25; }
                }
                else if (q.St == WAIT) { if ((q.Wait -= d) <= 0) { q.St = LINE; q.T = 0; } }
                else if (q.St == LINE || q.St == HOME)
                {
                    double tx = q.St == LINE ? E[0] : q.Hx, tz = q.St == LINE ? E[1] : q.Hz;
                    roll = .16 * Math.Sin(t * 11 + q.Ph) * m; fl = .45;
                    if (Move(q, tx, tz, .18, d))
                    {
                        if (q.St == LINE) { q.St = DIVE; q.T = 0; q.Fx = q.X; q.Fz = q.Z; q.Tx = E[0] + Dir[0] * .3; q.Tz = E[1] + Dir[1] * .3; }
                        else { q.St = STAND; q.T = 0; }
                    }
                }
                else if (q.St == DIVE || q.St == HOP)
                {
                    double u = Math.Min(1, q.T / .35);
                    q.X = q.Fx + (q.Tx - q.Fx) * u; q.Z = q.Fz + (q.Tz - q.Fz) * u;
                    double g0 = Math.Max(land.SampleY(q.Fx, q.Fz), wl - .03 * sz), g1 = Math.Max(land.SampleY(q.Tx, q.Tz), wl - .03 * sz);
                    y = g0 + (g1 - g0) * u + .06 * sz * Math.Sin(Math.PI * u); pitch = q.St == DIVE ? .4 + 1.1 * u : -.6 + .6 * u; fl = .8;
                    if (u >= 1)
                    {
                        if (q.St == DIVE)
                        {
                            q.St = OUT; q.T = 0; Dives++; Splash(q.X, q.Z, 8);
                            if (near && !Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3f); }
                        }
                        else { q.St = HOME; q.T = 0; }
                    }
                }
                else if (q.St == OUT || q.St == BACK)
                {
                    double tx = q.St == OUT ? W[0] : E[0] + Dir[0] * .3, tz = q.St == OUT ? W[1] : E[1] + Dir[1] * .3;
                    q.Sw += d;
                    double ph = (q.Sw * .9 + q.Ph) % 1, lp = ph > .75 ? Math.Sin((ph - .75) / .25 * Math.PI) : 0;
                    y = wl - .035 * sz + lp * .09 * sz; pitch = 1.2 - lp * .4; fl = .9 + .3 * Math.Sin(t * 12 + q.Ph) * m; q.Leap = lp; MaxLeap = Math.Max(MaxLeap, lp);
                    if (ph > .75 && ph - d * .9 <= .75) Splash(q.X, q.Z, 2);
                    if (Move(q, tx, tz, .6, d))
                    {
                        if (q.St == OUT) { q.St = BACK; q.T = 0; }
                        else { q.St = HOP; q.T = 0; q.Fx = q.X; q.Fz = q.Z; q.Tx = E[0]; q.Tz = E[1]; Splash(q.X, q.Z, 4); }
                    }
                }
                q.Y = y; bool goes = q.St == LINE || q.St == HOME; double gx = q.X, gz = q.Z; y += room.At(n, ref gx, ref gz, q.Yaw, goes || q.St == STAND || q.St == WAIT, goes);
                var o = At[n]; o[0] = gx + TerraMath.Wdx(gx, gz); o[1] = y; o[2] = gz + TerraMath.Wdz(gx, gz); o[3] = q.Yaw; o[4] = pitch; o[5] = roll; o[6] = sz;
                Fl[n] = fl; n++;
            }
            NB = n; Shown = true; room.Part(d);
            for (int q = D.Count - 1; q >= 0; q--)
            {
                var p = D[q];
                p.Vy -= 4 * d; p.X += p.Vx * d; p.Z += p.Vz * d; p.Y += p.Vy * d;
                if (p.Vy < 0 && p.Y < wl) D.RemoveAt(q);
            }
            n = 0;
            foreach (var p in D) { var o = DropAt[n++]; o[0] = p.X + TerraMath.Wdx(p.X, p.Z); o[1] = p.Y; o[2] = p.Z + TerraMath.Wdz(p.X, p.Z); o[3] = sz; }
            NDrop = n;
        }
    }
}
