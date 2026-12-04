// Four remoras on the hammerheads (step U385), the prototype's updateRmr508 (RMR, rmrSlot, rmrInit, rmrLoose, rmrMat): drawn with
// the sharks (their fade). They cling to the three sharks that swim just under the surface (sharks 0, 0, 2 and 4): a slot on the
// shark's body (.12 back to .1 forward along it, on the back or half up a flank, the belly to the shark; the second remora on shark
// 0 kept off the first). Riding they wiggle a little. When the school turns (or on Loose(), the sharks' Turn()) each lets go in turn
// (.5 s), swims beside its shark (.12 to the side, a little back and down, its tail beating) and, once the school swims on again
// after 1.5–3 s, sticks back on (.6 s), half the time to a new slot when no other remora holds one there. Placed again when the
// sharks' place changes. The chronicle and a message on the first sticking back seen near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Remoras
    {
        public const string CHRON = "rmr508";       // «На спинах акул-молотов у атолла катаются рыбы-прилипалы: когда стая развернулась, они отцепились, проплыли рядом и снова присосались к акулам»
        public const string SEEN_T = "Рыбы-прилипалы снова присосались к акулам";
        public const double SIZE = 2.4;             // RMR_S
        public const int N = 4;
        static readonly int[] SHARK = { 0, 0, 2, 4 };
        static readonly double[] TH = { 0, 0, .5, -.5 };
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.rmrHold holds the sharks too)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Ride, Let, Free, Back }
        public sealed class Fish { public int I, Si, Side; public Doing St; public double U, Th, T, Off, Wph, Wx, Wy, Wz; }

        // RMR
        public double K, MaxSep, Tt;
        public int Lets, Backs;
        public bool Init, Said, HasKey;
        public double KeyX, KeyZ;                   // RMR.key: the sharks' place they were put on
        public List<Fish> R = new List<Fish>();
        // drawn while Shown: NFish remoras at the three.js matrices M[k] (16 numbers, column by column)
        public bool Shown;
        public int NFish;
        public readonly double[][] M = new double[N][];
        readonly double[] m = new double[16], x4 = new double[16];
        readonly HammerheadSharks hmr;

        public Remoras(HammerheadSharks hmr, int seed = 508)
        {
            this.hmr = hmr;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) M[k] = new double[16];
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
        void Scale(double k) { Set(x4, k, 0, 0, 0, k, 0, 0, 0, k, 0, 0, 0); Mul(m, x4); }

        // rmrMat(f, out): into m
        void Mat(Fish f)
        {
            var A = hmr.A[f.Si];
            double S = HammerheadSharks.SIZE * hmr.K, sw = .1 * Math.Sin(hmr.Tt * 2.2 + A.Ph), u = f.U, fa = Math.Sqrt(Math.Max(.05, 1 - (u / .25) * (u / .25))), r = SIZE / HammerheadSharks.SIZE;
            // compose(position, setFromEuler((0, -(h + sw .4), 0), 'YZX'), (S, S, S)): the quaternion is (0, sin(y/2), 0, cos(y/2))
            double ya = -(A.H + sw * .4), sh = Math.Sin(ya / 2), qx = 0, qy = sh, qz = 0, qw = Math.Cos(ya / 2);
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(m, (1 - (yy + zz)) * S, (xy + wz) * S, (xz - wy) * S, (xy - wz) * S, (1 - (xx + zz)) * S, (yz + wx) * S, (xz + wy) * S, (yz - wx) * S, (1 - (xx + yy)) * S, A.X, A.Y, A.Z);
            Move(u, .05 * fa * Math.Cos(f.Th), .055 * fa * Math.Sin(f.Th)); TurnX(f.Th);
            if (f.Off > 0) { double e = f.Off; Move(-.05 * e, .0, 0); TurnX(-f.Th * e); Move(0, -.015 * e, .12 * e * f.Side); }
            Move(0, .009, 0); TurnY(f.Off > 0 ? .35 * f.Off * Math.Sin(f.Wph) : .05 * Math.Sin(f.Wph)); Scale(r);
        }

        // rmrSlot(f)
        void Slot(Fish f) { f.U = -.12 + Rand() * .22; f.Th = TH[(int)Math.Floor(Rand() * 4)]; }

        bool KeyIs() => HasKey && KeyX == hmr.X && KeyZ == hmr.Z;

        // rmrInit()
        void Start()
        {
            KeyX = hmr.X; KeyZ = hmr.Z; HasKey = true;
            R = new List<Fish>();
            for (int i = 0; i < SHARK.Length; i++)
            {
                var f = new Fish { I = i, Si = SHARK[i], U = 0, Th = 0, St = Doing.Ride, T = 0, Off = 0, Side = i % 2 != 0 ? 1 : -1, Wph = i * 1.7 };
                Slot(f);
                if (i == 1) { f.U = f.U > 0 ? f.U - .12 : f.U + .12; f.Th = f.Th == 0 ? .5 : -f.Th; }   // -f.th || .5
                R.Add(f);
            }
            Init = true;
        }

        // rmrLoose() (G.rmrLoose): the sharks' hmrTurn()
        public bool Loose() => hmr.Turn();

        // updateRmr508(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!hmr.Init || hmr.A.Count < 5) { if (Init) Init = false; K = 0; Shown = false; return; }
            if (!Init || !KeyIs()) Start();
            K = hmr.K;
            if (!(hmr.K > 0)) { Shown = false; return; }
            bool near = CamDist() < 24 && TerraMath.JsHypot(hmr.X - CamX(), hmr.Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                foreach (var f in R)
                {
                    f.Wph += d * (f.St == Doing.Ride ? 3 : 14);
                    if (f.St == Doing.Ride)
                    {
                        f.Off = 0;
                        if (hmr.Turning && hmr.U < 1.5) { f.St = Doing.Let; f.T = .15 * f.I; Lets++; }
                    }
                    else if (f.St == Doing.Let)
                    {
                        if ((f.T -= d) <= 0)
                        {
                            f.Off = Math.Min(1, f.Off + d / .5);
                            if (f.Off >= 1) { f.St = Doing.Free; f.T = 1.5 + Rand() * 1.5; }
                        }
                    }
                    else if (f.St == Doing.Free)
                    {
                        f.Off = 1;
                        if ((f.T -= d) <= 0 && !hmr.Turning)
                        {
                            f.St = Doing.Back;
                            if (Rand() < .5)
                            {
                                double u0 = f.U, th0 = f.Th; Slot(f);
                                foreach (var g in R) if (g != f && g.Si == f.Si && Math.Abs(g.U - f.U) < .07 && g.Th == f.Th) { f.U = u0; f.Th = th0; }
                            }
                        }
                    }
                    else if (f.St == Doing.Back)
                    {
                        f.Off = Math.Max(0, f.Off - d / .6);
                        if (f.Off <= 0)
                        {
                            f.St = Doing.Ride; Backs++;
                            if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        }
                    }
                }
            }
            Shown = true; NFish = 0;
            foreach (var f in R)
            {
                Mat(f); Array.Copy(m, M[NFish++], 16);
                if (!Hold)
                {
                    var A = hmr.A[f.Si];
                    MaxSep = Math.Max(MaxSep, TerraMath.JsHypot(m[12] - A.X, m[14] - A.Z)); f.Wy = m[13]; f.Wx = m[12]; f.Wz = m[14];
                }
            }
        }
    }
}
