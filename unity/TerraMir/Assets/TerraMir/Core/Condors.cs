// A kettle of Andean condors over the Far land (step U271), the prototype's updateCnd392 (CND, cndGo, cndPos, cndLeave): while the
// Far land is open, the view's cell on it, before evening (eve < .75), without rain over .3 and the camera under 45. Every 70 to 110 s
// (the first after 20; another try 10 s after a failed one) a thermal is picked: the Far land's dry, shown cell within 9 of the view
// with the best height less .15 a unit away, 3 more if on screen; its base is the highest ground within 3 of it (the water at least)
// and 1.2. Five condors glide in over 5 s (1.1 s apart) from 14 away and circle it all the same way (.35–.5 a second, radius 1.2–2.5,
// 1.6–2.8 above the base), rising .05 a second (1.2 at most), banked .35. After 25–35 s, or at once when the conditions end, they
// peel off one by one (2 s apart) along their circle, gliding 1.6 a second and sinking .1 for 10 s, fading over the last 2. Drawn 1.4
// times their size, which grows from .2 to full as each comes in (below zero before that, mirrored, as in the prototype), each with
// a soft dark shadow on the ground or the water under it. The chronicle and a message when four circle near the view. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Condors
    {
        public const string CHRON = "cnd392";       // «Над Дальней землёй кружат кондоры»
        public const string SEEN_T = "Кондоры кружат в восходящем потоке над Дальней землёй";
        public const int N = 5;
        public const double SIZE = 1.4;
        public double Grown = SIZE;                 // step U1119 (Core/Stature)
        public static readonly string[] STATES = { "in", "circle", "out", "gone" };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;
        public bool Apart;                          // step U833: all at one pace and a fifth of the circle from the next one, so that no wing goes through another
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Bird { public int K; public string St = "in"; public double T0, R, Ph, W, H0, Sx, Sy, Sz, X, Y, Z, Ry, Bank, T, Ox, Oy, Oz, Dx, Dz, F = 1; }

        // CND
        public string St = "off", Why = "";
        public double T, Next = 20, Base, MinClr = 9, LeaveAt = 30;
        public int Count;                           // kettles so far (n)
        public double[] Tc;                         // the thermal [x, z]
        public bool Said;
        public readonly List<Bird> B = new List<Bird>();
        // drawn while Shown: each bird k with On[k] at BodyAt[k] [x, y, z (warped), turn about y, then about z (the bank), size] (YXZ),
        // and its shadow, a flat disc of radius 1, at ShadowAt[k] [x, y, z, turn about y, then scaled x, 1, z]
        public bool Shown;
        public readonly bool[] On = new bool[N];
        public readonly double[][] BodyAt = new double[N][], ShadowAt = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Condors(LandShape land, Lands lands, Construction sites, int seed = 392)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { BodyAt[k] = new double[6]; ShadowAt[k] = new double[6]; }
        }

        // cndHere()
        public bool Here()
        {
            int i = (int)Math.Floor(CamX()), j = (int)Math.Floor(CamZ());
            return land.Inb(i, j) && land.Region[land.Idx(i, j)] == 5;
        }

        public bool Ok() => lands.LandOpen(5) && Here() && Eve() < .75 && !(WetK() > .3) && CamDist() < 45;   // cndOk

        // cndGo()
        public bool Go()
        {
            Why = "";
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            bool found = false; double bs = -1e9, bx = 0, bz = 0, cx = CamX(), cz = CamZ();
            int ci = (int)Math.Floor(cx), cj = (int)Math.Floor(cz);
            for (int j = cj - 9; j <= cj + 9; j++)
                for (int i = ci - 9; i <= ci + 9; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 5 || sites.WaterAt(c) || lands.Hidden(c)) continue;
                    double d = TerraMath.JsHypot(i + .5 - cx, j + .5 - cz);
                    if (d > 9) continue;
                    double gy = land.SampleY(i + .5, j + .5);
                    bool onScr = false;
                    if (Project != null)
                    {
                        var v = Project(i + .5, gy + 3, j + .5);
                        onScr = v[2] < 1 && Math.Abs(v[0]) < .75 && Math.Abs(v[1]) < .7;
                    }
                    double sc = gy - d * .15 + (onScr ? 3 : 0) + TerraMath.Hash(i + 392, j) * .2;
                    if (sc > bs) { bs = sc; bx = i + .5; bz = j + .5; found = true; }
                }
            if (!found) { Why = "noland"; return false; }
            double top = WaterY();
            for (int db = -3; db <= 3; db++)
                for (int da = -3; da <= 3; da++)
                {
                    double x = bx + da, z = bz + db;
                    if (da * da + db * db > 9 || !land.Inb((int)Math.Floor(x), (int)Math.Floor(z))) continue;
                    top = Math.Max(top, land.SampleY(x, z));
                }
            St = "on"; T = 0; Tc = new[] { bx, bz }; Base = top + 1.2; Said = false; LeaveAt = 25 + Rand() * 10;
            Count++; B.Clear();
            double a0 = Rand() * 6.283, w = Rand() < .5 ? 1 : -1;
            for (int k = 0; k < N; k++)
            {
                double a = a0 + (Rand() - .5) * .8;
                var q = new Bird { K = k, T0 = k * 1.1 };
                q.R = 1.2 + Rand() * 1.3; q.Ph = Rand() * 6.283; q.W = w * (.35 + Rand() * .15); q.H0 = 1.6 + Rand() * 1.2;
                if (Apart) { var first = k > 0 ? B[0] : q; q.W = first.W; q.Ph = first.Ph + k * 6.283 / N + (k > 0 ? .3 * (q.R - 1.85) : 0); q.R = 2.6 + .4 * (q.R - 1.85); q.H0 = 1.6 + k * 2 % N * .3; }
                q.Sx = bx + Math.Sin(a) * 14; q.Sz = bz + Math.Cos(a) * 14; q.Sy = top + 1.2 + 4;
                B.Add(q);
            }
            return true;
        }

        // cndPos(q): its place on the circle now
        void Pos(Bird q, out double x, out double y, out double z)
        {
            double th = q.Ph + q.W * T;
            x = Tc[0] + Math.Sin(th) * q.R; y = Base + q.H0 + Math.Min(1.2, .05 * T); z = Tc[1] + Math.Cos(th) * q.R;
        }

        // the way along its circle, at its angle now
        void Along(Bird q)
        {
            double th = q.Ph + q.W * T, sg = Math.Sign(q.W);
            q.Dx = Math.Cos(th) * sg; q.Dz = -Math.Sin(th) * sg; q.Ox = q.X; q.Oy = q.Y; q.Oz = q.Z;
        }

        // cndLeave()
        public bool Leave()
        {
            if (St != "on") return false;
            int n = 0;
            foreach (var q in B)
                if (q.St != "out" && q.St != "gone") { q.St = "out"; q.T = -n * 2; n++; Along(q); }
            return true;
        }

        // updateCnd392(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (St == "off") { Shown = false; if ((Next -= d) <= 0) { Next = 10; if (Ok() && Go()) Next = 70 + Rand() * 40; } return; }
            T += d;
            if (T >= LeaveAt || !Ok()) Leave();
            double m = ReducedMotion ? 0 : 1, wl = WaterY();
            int alive = 0, circ = 0;
            for (int i = 0; i < B.Count; i++)
            {
                var q = B[i]; double px = q.X, pz = q.Z, bank = 0;
                if (q.St == "in")
                {
                    double k = Math.Max(0, Math.Min(1, (T - q.T0) / 5)), e = TerraMath.SStep(0, 1, k);
                    Pos(q, out double cx, out double cy, out double cz);
                    q.X = q.Sx + (cx - q.Sx) * e; q.Y = q.Sy + (cy - q.Sy) * e; q.Z = q.Sz + (cz - q.Sz) * e;
                    bank = Math.Sign(q.W) * .35 * e;
                    if (k >= 1) q.St = "circle";
                }
                else if (q.St == "circle")
                {
                    Pos(q, out double cx, out double cy, out double cz);
                    q.X = cx; q.Y = cy + .06 * Math.Sin(t * .7 + q.Ph) * m; q.Z = cz;
                    bank = Math.Sign(q.W) * .35; circ++;
                }
                else if (q.St == "out")
                {
                    q.T += d;
                    if (q.T < 0) { Pos(q, out q.X, out q.Y, out q.Z); Along(q); bank = Math.Sign(q.W) * .35; circ++; }
                    else
                    {
                        q.X = q.Ox + q.Dx * 1.6 * q.T; q.Z = q.Oz + q.Dz * 1.6 * q.T; q.Y = q.Oy - .1 * q.T;
                        q.F = Math.Max(0, Math.Min(1, (10 - q.T) / 2));
                        if (q.T >= 10) q.St = "gone";
                    }
                }
                if (q.St == "gone") { On[i] = false; continue; }
                alive++;
                if (TerraMath.JsHypot(q.X - px, q.Z - pz) > 1e-4) q.Ry = Math.Atan2(q.X - px, q.Z - pz);
                q.Bank += (bank - q.Bank) * Math.Min(1, d * 2);
                double g = Math.Max(land.SampleY(q.X, q.Z), wl);
                MinClr = Math.Min(MinClr, q.Y - g);
                double s = Grown * q.F * Math.Min(1, .2 + .8 * Math.Min(1, (T - q.T0 + .5) / 1.5));
                double wx = q.X + TerraMath.Wdx(q.X, q.Z), wz = q.Z + TerraMath.Wdz(q.X, q.Z);
                var o = BodyAt[i]; o[0] = wx; o[1] = q.Y; o[2] = wz; o[3] = q.Ry; o[4] = -q.Bank; o[5] = s;
                var h = ShadowAt[i]; h[0] = wx; h[1] = g + .03; h[2] = wz; h[3] = q.Ry; h[4] = .9 * s; h[5] = .34 * s;
                On[i] = true;
            }
            if (!Said && circ >= 4 && CamDist() < 34 && TerraMath.JsHypot(CamX() - Tc[0], CamZ() - Tc[1]) < 14)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.4f);
            }
            Shown = alive > 0;
            if (alive == 0) St = "off";
        }
    }
}
