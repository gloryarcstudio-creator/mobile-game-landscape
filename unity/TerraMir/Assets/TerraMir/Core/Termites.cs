// A termite flight from the mongooses' old mound (step U394), the prototype's updateTrm517 (TRM, trmGo): shown with the mongooses
// (their fade). Every 35–55 s while they forage (or on Go()) 40 winged termites come out of the chimney top one after another (.12 s
// apart): 28 rise in a widening spiral (r .1 → .7, .35–.55/s) up to 2–3 over the mound and drift away, fading; 12 flutter low round
// the mound (r .4–1.2, .08–.4 up) for 3–5 s and then rise too. Each foraging mongoose rears up every 1–2 s (a .45 s hop drawn over
// the mongooses' own pose, with no change to its state) and eats a low termite within .35. The swarm ends when every termite has
// gone. The chronicle and a message on the first swarm seen near.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Termites
    {
        public const string CHRON = "trm517";       // «На Тёплой земле из старого термитника вдруг повалили крылатые термиты…»
        public const string SEEN_T = "Из термитника вылетают термиты!";
        public const int N = 40;                    // TRM_N
        public const int WING = 0xf6f8ff;           // the wings' colour (at .85, unlit, see-through)
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.trmHold holds the mongooses too)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Wait, Low, Rise, Gone }
        public sealed class Termite
        {
            public int Q; public bool Low; public Doing St;
            public double Dl, X, Y, Z, A, W, R, Vy, Top, Lt, Rr, Ly, F, Ph;   // R the spiral's radius now, Rr the low flutter's (T.R)
        }
        public sealed class Hop { public double T, H; }   // a mongoose's rear-up clock and its hop

        // TRM
        public double K, T = 30, U, MaxH, MaxR, MinLow = 9, Tt;
        public int Swarms, Emerged, Eaten, Snaps;
        public bool Swarm, Said;                    // Swarm: TRM.st is 'swarm' (else 'idle')
        public List<Termite> Flyers = new List<Termite>();   // TRM.T
        public List<Hop> Hops = new List<Hop>();             // TRM.hop
        // drawn while Shown: the three.js matrices (16 numbers, column by column) of the NT bodies and their wings; and for the mongoose
        // drawn k-th (the mongooses' BodyAt[k]), while Hopping[k], its rearing pose HopM[k] in place of its own
        public bool Shown;
        public int NT;
        public readonly double[][] BodyM = new double[N][], WingM = new double[N][], HopM = new double[Mongooses.N][];
        public readonly bool[] Hopping = new bool[Mongooses.N];
        readonly double[] m = new double[16], x4 = new double[16];
        readonly LandShape land; readonly Mongooses mng;

        public Termites(LandShape land, Mongooses mng, int seed = 517)
        {
            this.land = land; this.mng = mng;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { BodyM[k] = new double[16]; WingM[k] = new double[16]; }
            for (int k = 0; k < HopM.Length; k++) HopM[k] = new double[16];
        }

        // three.js's Matrix4.multiply (a = a · b), column by column
        static void Mul(double[] a, double[] b)
        {
            var c = (double[])a.Clone();
            for (int j = 0; j < 4; j++)
                for (int r = 0; r < 4; r++)
                    a[j * 4 + r] = c[r] * b[j * 4] + c[4 + r] * b[j * 4 + 1] + c[8 + r] * b[j * 4 + 2] + c[12 + r] * b[j * 4 + 3];
        }

        static void Set(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0; e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }
        void TurnX(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, 1, 0, 0, 0, c, s, 0, -s, c, 0, 0, 0); Mul(m, x4); }

        // compose(position, the quaternion of Euler (ex, ey, ez, 'YZX'), (s, s, s)) into m
        void Compose(double px, double py, double pz, double ex, double ey, double ez, double s)
        {
            double c1 = Math.Cos(ex / 2), c2 = Math.Cos(ey / 2), c3 = Math.Cos(ez / 2), s1 = Math.Sin(ex / 2), s2 = Math.Sin(ey / 2), s3 = Math.Sin(ez / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 + s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 - s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(m, (1 - (yy + zz)) * s, (xy + wz) * s, (xz - wy) * s, (xy - wz) * s, (1 - (xx + zz)) * s, (yz + wx) * s, (xz + wy) * s, (yz - wx) * s, (1 - (xx + yy)) * s, px, py, pz);
        }

        // trmGo() (G.trmGo): false with no mound («Нет термитника»), a swarm out already («Термиты уже летят») or the mongooses not
        // foraging («Мангусты в норах»)
        public bool Go()
        {
            if (!mng.Init || Swarm || mng.St != Mongooses.Phase.Forage) return false;
            Swarm = true; U = 0; Swarms++; Flyers = new List<Termite>();
            double top = mng.Y + .78;
            for (int q = 0; q < N; q++)
            {
                var o = new Termite { Q = q, Low = q % 10 < 3, Dl = q * .12, St = Doing.Wait, X = mng.X + .04, Y = top, Z = mng.Z + .02 };
                o.A = Rand() * 6.283; o.W = (2 + Rand()) * (q % 2 != 0 ? 1 : -1); o.R = .1; o.Vy = .35 + Rand() * .2; o.Top = top + 2 + Rand(); o.Lt = 3 + Rand() * 2;
                o.Rr = .4 + Rand() * .8; o.Ly = .08 + Rand() * .32; o.F = 1; o.Ph = Rand() * 6;
                Flyers.Add(o);
            }
            Hops = new List<Hop>();
            foreach (var a in mng.A) Hops.Add(new Hop { T = Rand() * 1.2, H = 0 });
            return true;
        }

        void Hide() { Shown = false; NT = 0; Array.Clear(Hopping, 0, Hopping.Length); }

        // updateTrm517(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!mng.Init || !(mng.K > 0)) { if (!mng.Init && Swarm) { Swarm = false; T = 30; } K = 0; Hide(); return; }
            K = mng.K;
            double kk = K;
            bool near = CamDist() < 24 && TerraMath.JsHypot(mng.X - CamX(), mng.Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                if (!Swarm) { if (mng.St == Mongooses.Phase.Forage && (T -= d) <= 0) Go(); }
                else
                {
                    U += d;
                    double cx = mng.X + .04, cz = mng.Z + .02;
                    foreach (var o in Flyers)
                    {
                        if (o.St == Doing.Gone) continue;
                        if (o.St == Doing.Wait) { if ((o.Dl -= d) <= 0) { o.St = o.Low ? Doing.Low : Doing.Rise; Emerged++; } continue; }
                        o.Ph += d * 40; o.A += o.W * d;
                        if (o.St == Doing.Low)
                        {
                            o.Lt -= d; o.R += (o.Rr - o.R) * Math.Min(1, d * 1.5);
                            double gy = land.Underfoot(cx + Math.Cos(o.A) * o.R, cz + Math.Sin(o.A) * o.R);
                            o.X = cx + Math.Cos(o.A) * o.R; o.Z = cz + Math.Sin(o.A) * o.R;
                            o.Y += (gy + o.Ly + .05 * Math.Sin(o.Ph * .2) - o.Y) * Math.Min(1, d * 3);
                            if (o.Lt <= 0) o.St = Doing.Rise;
                            MinLow = Math.Min(MinLow, o.Y - gy);
                        }
                        else
                        {
                            o.Y += o.Vy * d;
                            double hh = o.Y - (mng.Y + .78);
                            o.R = Math.Min(.7, .1 + hh * .3) + (hh > 1.2 ? (hh - 1.2) * .6 : 0);
                            o.X = cx + Math.Cos(o.A) * o.R; o.Z = cz + Math.Sin(o.A) * o.R;
                            MaxH = Math.Max(MaxH, hh); MaxR = Math.Max(MaxR, o.R);
                            if (o.Y >= o.Top) { o.F -= d; if (o.F <= 0) o.St = Doing.Gone; }
                        }
                    }
                    int n = 0;
                    foreach (var a in mng.A)
                    {
                        var H = n < Hops.Count ? Hops[n] : null; n++;
                        if (H == null) continue;
                        if (a.St != Mongooses.Doing.Dig && a.St != Mongooses.Doing.Dash) { H.H = 0; continue; }
                        if (H.H > 0) { H.H -= d; continue; }
                        if ((H.T -= d) <= 0)
                        {
                            H.T = 1 + Rand(); H.H = .45; Snaps++;
                            Termite f = null;
                            foreach (var o in Flyers) if (o.St == Doing.Low && TerraMath.JsHypot(o.X - a.X, o.Z - a.Z) < .35) { f = o; break; }
                            if (f != null) { f.St = Doing.Gone; Eaten++; if (near) Tone?.Invoke(900, .03, .006, "square", -300, 0); }
                        }
                    }
                    if (!Said && near && kk > .5 && U > 2)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                    }
                    bool all = true;
                    foreach (var o in Flyers) if (o.St != Doing.Gone) { all = false; break; }
                    if (all) { Swarm = false; T = 35 + Rand() * 20; }
                }
            }
            Shown = true;
            int nt = 0;
            if (Swarm)
                foreach (var o in Flyers)
                {
                    if (o.St == Doing.Gone || o.St == Doing.Wait) continue;
                    double s = kk * 2.2 * Math.Max(0, Math.Min(1, o.F)), hd = o.A + (o.W > 0 ? Math.PI / 2 : -Math.PI / 2);
                    Compose(o.X, o.Y, o.Z, 0, -hd, .4, s); Array.Copy(m, BodyM[nt], 16);
                    TurnX(.5 * Math.Sin(o.Ph)); Array.Copy(m, WingM[nt], 16);
                    nt++;
                }
            NT = nt;
            Array.Clear(Hopping, 0, Hopping.Length);
            if (Swarm && Hops.Count == mng.A.Count)
            {
                int mi = 0, i = 0; double S = Mongooses.SIZE * kk;
                foreach (var a in mng.A)
                {
                    var H = Hops[i++];
                    if (a.St == Mongooses.Doing.In) continue;
                    if (H.H > 0)
                    {
                        double e = Math.Sin(Math.PI * (1 - H.H / .45));
                        Compose(a.X, a.Y + .07 * e, a.Z, 0, -a.H, 1.1 * e, S); Array.Copy(m, HopM[mi], 16); Hopping[mi] = true;
                    }
                    mi++;
                }
            }
        }
    }
}
