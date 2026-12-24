// A pair of ostriches with the zebras on the warm land's meadow (step U388), the prototype's updateOst511 (OST, ostPick, ostInit,
// ostOk, ostDance, ostStep): placed when the zebras have a site (and again when their spots change, while all are calm and nobody
// dances): each on the zebras' good ground .9–2 from the herd's spot, .55 from the zebras and .6 from each other. A black male with
// white wing tips and tail, a grey-brown female. Calm: graze 3–7 s (neck down, pecking), look about 1.5–3 s or walk .12/s to a new
// spot; a zebra within .5 sends one walking faster. When the herd gallops both run 1.3/s to spots by the new herd spot (they
// arrive first). Every 35–55 s while calm (or on Dance()) the male sits (1 s), sways his open wings in turn with his neck rocking
// (4.5 s) and rises (1 s); the female stops and watches him. Shown with the zebras when the view is within 30 and 14 of the male;
// fades. The chronicle and a message on the first dance seen near. The zebras keep their own spots clear of them (Busy).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Ostriches
    {
        public const string CHRON = "ost511";       // «На лугу Тёплой земли вместе с зебрами паслись страусы…»
        public const string SEEN_T = "Страус танцует перед самкой!";
        public const double SIZE = 1;               // OST_S
        public const int N = 2, PARTS = 6;          // the pair; body, neck, two wings, two legs
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.ostHold holds the zebras too)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Graze, Look, Walk, Run, Watch, Sit, Dance, Rise }
        public sealed class Bird
        {
            public int Q; public bool Male, Fast; public Doing St;
            public double X, Z, Tx, Tz, H, T, Wph, Nz, Nx, SpL, SpR, Drop, Fold, Pitch, U, La;
        }

        // OST
        public double K, Dn = 30, Tt, MinZ = 9, MaxFar;
        public int Rz = -1, Runs, Ahead, Dances, Grazes, Looks, Walks, Off;
        public bool Init, Said, Running, First;     // Running: OST.st is 'run'
        public bool HasKey;                         // OST.key: the zebras' spots they were put by
        public readonly double[] Key = new double[4];
        public List<Bird> A = new List<Bird>();
        // drawn while Shown: for each of the NBird birds the three.js matrices M[q * PARTS + part] (16 numbers, column by column) of
        // its body, neck, left and right wing and two legs
        public bool Shown;
        public int NBird;
        public readonly double[][] M = new double[N * PARTS][];
        readonly double[] w = new double[16], m = new double[16], bm = new double[16], x4 = new double[16];
        readonly LandShape land; readonly Lands lands; readonly Zebras zbr;

        public Ostriches(LandShape land, Lands lands, Zebras zbr, int seed = 511)
        {
            this.land = land; this.lands = lands; this.zbr = zbr;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < M.Length; k++) M[k] = new double[16];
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
        void Move(double x, double y, double z) { Set(x4, 1, 0, 0, 0, 1, 0, 0, 0, 1, x, y, z); Mul(m, x4); }
        void TurnX(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, 1, 0, 0, 0, c, s, 0, -s, c, 0, 0, 0); Mul(m, x4); }
        void TurnY(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, c, 0, -s, 0, 1, 0, s, 0, c, 0, 0, 0); Mul(m, x4); }
        void TurnZ(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, c, s, 0, -s, c, 0, 0, 0, 1, 0, 0, 0); Mul(m, x4); }

        // ostC(): the herd's current spot
        double[] C() => zbr.AtB ? zbr.B : zbr.A;

        bool KeyIs() => HasKey && Key[0] == zbr.A[0] && Key[1] == zbr.A[1] && Key[2] == zbr.B[0] && Key[3] == zbr.B[1];

        // zbrPick's check: an ostrich standing or heading within .55 of (x, z)
        public bool Busy(double x, double z)
        {
            if (!Init) return false;
            foreach (var p in A) if (TerraMath.JsHypot(p.X - x, p.Z - z) < .55 || TerraMath.JsHypot(p.Tx - x, p.Tz - z) < .55) return true;
            return false;
        }

        bool ZebraNear(Bird o)
        {
            foreach (var e in zbr.Z) if (e.St != Zebras.Doing.Run && TerraMath.JsHypot(e.X - o.X, e.Z - o.Z) < .5) return true;
            return false;
        }

        // ostPick(O, cx, cz, r0, r1, path)
        bool Pick(Bird o, double cx, double cz, double r0, double r1, bool path)
        {
            for (int n = 0; n < 20; n++)
            {
                double a = Rand() * 6.283, r = r0 + Rand() * (r1 - r0), x = cx + Math.Cos(a) * r, z = cz + Math.Sin(a) * r;
                if (!zbr.Good(x, z)) continue;
                if (path && !zbr.Walk(o.X, o.Z, x, z)) continue;
                bool clash = false;
                foreach (var e in zbr.Z) if (TerraMath.JsHypot(e.X - x, e.Z - z) < .55 || TerraMath.JsHypot(e.Tx - x, e.Tz - z) < .55) { clash = true; break; }
                if (clash) continue;
                foreach (var p in A) if (p != o && TerraMath.JsHypot(p.Tx - x, p.Tz - z) < .6) { clash = true; break; }
                if (clash) continue;
                o.Tx = x; o.Tz = z;
                return true;
            }
            o.Tx = o.X; o.Tz = o.Z;
            return false;
        }

        // ostInit(): false when there is no room («Нет места для страусов»)
        bool Start()
        {
            Key[0] = zbr.A[0]; Key[1] = zbr.A[1]; Key[2] = zbr.B[0]; Key[3] = zbr.B[1]; HasKey = true;
            var c = C(); A = new List<Bird>(); Running = false; Rz = zbr.Runs; Dn = 30 + Rand() * 10;
            for (int q = 0; q < N; q++)
            {
                var o = new Bird { Q = q, Male = q == 0, X = c[0], Z = c[1], Tx = c[0], Tz = c[1], H = TerraMath.Hash(q, 9.1) * 6.283, St = Doing.Graze, T = 2 + q * 2, Wph = q * 1.7,
                                   Nz = -2.2, Nx = 0, SpL = 1.25, SpR = 1.25, Drop = 0, Fold = 0, Pitch = -.3, U = 0 };
                A.Add(o);
                if (!Pick(o, c[0], c[1], .9, 2, false)) { A.Clear(); Init = false; return false; }
                o.X = o.Tx; o.Z = o.Tz;
            }
            Init = true;
            return true;
        }

        // ostOk()
        public bool Ok() => Init && zbr.Init && lands.LandOpen(7) && CamDist() < 30 && TerraMath.JsHypot(A[0].X - CamX(), A[0].Z - CamZ()) < 14;

        // ostDance() (G.ostDance): false when there are no ostriches («Нет страусов»), they run («Страусы бегут»), the male already
        // dances («Уже танцует») or a zebra stands within .8 of him («Рядом зебра»: tried again in 3 s)
        public bool Dance()
        {
            if (!Init) return false;
            if (Running || zbr.Running) return false;
            var a = A[0];
            if (a.St == Doing.Sit || a.St == Doing.Dance || a.St == Doing.Rise) return false;
            foreach (var e in zbr.Z) if (TerraMath.JsHypot(e.X - a.X, e.Z - a.Z) < .8) { Dn = 3; return false; }
            a.St = Doing.Sit; a.U = 0; a.Tx = a.X; a.Tz = a.Z; Dances++;
            var f = A[1]; f.St = Doing.Watch; f.Tx = f.X; f.Tz = f.Z; f.T = 7; Dn = 35 + Rand() * 20;
            return true;
        }

        // ostStep(O, sp, d): true when there
        static bool Step(Bird o, double sp, double d)
        {
            double dx = o.Tx - o.X, dz = o.Tz - o.Z, L = TerraMath.JsHypot(dx, dz);
            if (L < .04) return true;
            double dh = Math.Atan2(dz, dx) - o.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); o.H += dh * Math.Min(1, d * 5);
            if (Math.Abs(dh) < .8) { double v = Math.Min(L, sp * d); o.X += dx / L * v; o.Z += dz / L * v; o.Wph += v * (sp > .5 ? 9 : 16); }
            return false;
        }

        // updateOst511(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7) || !zbr.Init) { if (Init) { Init = false; K = 0; HasKey = false; } Shown = false; NBird = 0; return; }
            if (!Init || (!zbr.Running && !Running && !KeyIs() && !A.Exists(o => o.St == Doing.Sit || o.St == Doing.Dance || o.St == Doing.Rise))) Start();
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = false; NBird = 0; return; }
            double kk = K;
            bool near = CamDist() < 24 && TerraMath.JsHypot(A[0].X - CamX(), A[0].Z - CamZ()) < 10;
            var c = C();
            if (!Hold)
            {
                Tt += d;
                if (zbr.Running && Rz != zbr.Runs)
                {
                    Rz = zbr.Runs; Running = true; Runs++; First = false;
                    foreach (var o in A) { o.Drop = 0; o.Fold = 0; o.St = Doing.Run; if (!Pick(o, c[0], c[1], .9, 1.8, true)) { o.Tx = c[0]; o.Tz = c[1]; } }
                }
                if (Running && A.TrueForAll(o => o.St != Doing.Run)) Running = false;
                if (!Running && !zbr.Running && (Dn -= d) <= 0) Dance();
                var mm = A[0];
                foreach (var o in A)
                {
                    double nz = -.15, nx = 0, sp = 1.25, spl = 0, pitch = 0, la = 0; bool hasL = false;
                    if (o.St == Doing.Graze)
                    {
                        nz = -2.25 + .18 * Math.Sin(Tt * 7 + o.Q); pitch = -.3;
                        if ((o.T -= d) <= 0)
                        {
                            if (Rand() < .45) { o.St = Doing.Look; o.T = 1.5 + Rand() * 1.5; Looks++; }
                            else { Pick(o, c[0], c[1], .9, 2, true); o.St = Doing.Walk; Walks++; }
                        }
                        else if (ZebraNear(o)) { Pick(o, c[0], c[1], .9, 2, true); o.St = Doing.Walk; o.Fast = true; Walks++; }
                    }
                    else if (o.St == Doing.Look)
                    {
                        nz = -.1; nx = .35 * Math.Sin(Tt * 1.3 + o.Q * 2);
                        if ((o.T -= d) <= 0) { o.St = Doing.Graze; o.T = 3 + Rand() * 4; Grazes++; }
                        else if (ZebraNear(o)) { Pick(o, c[0], c[1], .9, 2, true); o.St = Doing.Walk; o.Fast = true; Walks++; }
                    }
                    else if (o.St == Doing.Walk)
                    {
                        nz = -.45; pitch = -.08; la = o.Fast ? .45 : .32;
                        if (Step(o, o.Fast ? .32 : .12, d)) { o.St = Doing.Graze; o.Fast = false; o.T = 3 + Rand() * 4; Grazes++; }
                    }
                    else if (o.St == Doing.Run)
                    {
                        nz = -.55; pitch = -.18; la = .75; sp = .45;
                        if (Step(o, 1.3, d))
                        {
                            o.St = Doing.Look; o.T = 2 + Rand();
                            if (zbr.Z.Exists(e => e.St == Zebras.Doing.Run) && !First) { First = true; Ahead++; }
                        }
                    }
                    else if (o.St == Doing.Watch)
                    {
                        nz = -.05;
                        double a = Math.Atan2(mm.Z - o.Z, mm.X - o.X), dh = a - o.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); o.H += dh * Math.Min(1, d * 2);
                        if ((o.T -= d) <= 0) { o.St = Doing.Graze; o.T = 2 + Rand() * 3; }
                    }
                    else if (o.St == Doing.Sit)
                    {
                        o.U += d; double e = Math.Min(1, o.U); o.Drop = -.36 * e * e * (3 - 2 * e); o.Fold = 1.4 * e; nz = -.3;
                        if (o.U >= 1) { o.St = Doing.Dance; o.U = 0; }
                    }
                    else if (o.St == Doing.Dance)
                    {
                        o.U += d; double sw = Math.Sin(o.U * 4.2); spl = .15 + .75 * sw; hasL = true; sp = .15 - .75 * sw; nz = .45; nx = .55 * Math.Sin(o.U * 4.2 + .6); o.Drop = -.36; o.Fold = 1.4;
                        if (!Said && near && kk > .5 && o.U > 1)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                        }
                        if (o.U >= 4.5) { o.St = Doing.Rise; o.U = 0; }
                    }
                    else if (o.St == Doing.Rise)
                    {
                        o.U += d; double e = 1 - Math.Min(1, o.U); o.Drop = -.36 * e * e * (3 - 2 * e); o.Fold = 1.4 * e; nz = -.3; sp = 1.25 - 1.1 * e;
                        if (o.U >= 1) { o.St = Doing.Graze; o.T = 2 + Rand() * 2; o.Drop = 0; o.Fold = 0; }
                    }
                    if (o.St != Doing.Run)
                        foreach (var e in zbr.Z)
                        {
                            if (e.St == Zebras.Doing.Run) continue;
                            double dx = o.X - e.X, dz = o.Z - e.Z, L = TerraMath.JsHypot(dx, dz);
                            if (L < .42 && L > 1e-4)
                            {
                                double push = (.42 - L) * Math.Min(1, d * 6), x2 = o.X + dx / L * push, z2 = o.Z + dz / L * push;
                                if (zbr.Good(x2, z2)) { o.X = x2; o.Z = z2; }
                            }
                        }
                    double ease = Math.Min(1, d * 5);
                    o.Nz += (nz - o.Nz) * ease; o.Nx += (nx - o.Nx) * ease; o.Pitch += (pitch - o.Pitch) * ease;
                    o.SpR += (sp - o.SpR) * Math.Min(1, d * 8); o.SpL += ((hasL ? spl : sp) - o.SpL) * Math.Min(1, d * 8); o.La = o.La + (la - o.La) * ease;
                    if (o.St != Doing.Run)
                    {
                        foreach (var e in zbr.Z) if (e.St != Zebras.Doing.Run) MinZ = Math.Min(MinZ, TerraMath.JsHypot(e.X - o.X, e.Z - o.Z));
                        MaxFar = Math.Max(MaxFar, TerraMath.JsHypot(o.X - c[0], o.Z - c[1]));
                        if (!zbr.Good(o.X, o.Z)) Off++;
                    }
                }
            }
            Shown = true; NBird = A.Count;
            for (int q = 0; q < A.Count; q++)
            {
                var o = A[q]; double s = SIZE * kk;
                double bob = o.St == Doing.Run ? .035 * Math.Abs(Math.Sin(o.Wph)) : o.St == Doing.Walk ? .008 * Math.Abs(Math.Sin(o.Wph)) : 0;
                // compose(position, setFromAxisAngle((0, 1, 0), -h), (s, s, s)): the quaternion is (0, sin(-h/2), 0, cos(-h/2))
                double ha = -o.H / 2, qy = Math.Sin(ha), qw = Math.Cos(ha), y2 = qy + qy, yy = qy * y2, wy = qw * y2;
                Set(w, (1 - yy) * s, 0, -wy * s, 0, s, 0, wy * s, 0, (1 - yy) * s, o.X, land.Underfoot(o.X, o.Z) + bob * s, o.Z);
                Array.Copy(w, m, 16); Move(0, .5 + o.Drop, 0); TurnZ(o.Pitch); Move(0, -.5, 0); Array.Copy(m, bm, 16); Array.Copy(m, M[q * PARTS], 16);
                Move(.17, .66, 0); TurnZ(o.Nz); TurnX(o.Nx); Array.Copy(m, M[q * PARTS + 1], 16);
                Array.Copy(bm, m, 16); Move(.02, .64, .1); TurnX(o.SpL); Array.Copy(m, M[q * PARTS + 2], 16);
                Array.Copy(bm, m, 16); Move(.02, .64, -.1); TurnY(Math.PI); TurnX(o.SpR); Array.Copy(m, M[q * PARTS + 3], 16);
                for (int k = 0; k < 2; k++)
                {
                    double sw = o.Fold > 0 ? o.Fold : o.La * Math.Sin(o.Wph + k * Math.PI);
                    Array.Copy(w, m, 16); Move(0, .5 + o.Drop, k != 0 ? -.075 : .075); TurnZ(sw); Array.Copy(m, M[q * PARTS + 4 + k], 16);
                }
            }
        }
    }
}
