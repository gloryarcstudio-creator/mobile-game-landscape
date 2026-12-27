// Three red-billed oxpeckers on the zebras (step U380), the prototype's updateOxp503 (OXP, oxpMat, oxpSlot, oxpPos, oxpInit,
// oxpRiding, oxpPickZ, oxpTo, oxpFly): drawn with the zebras (their fade). Each bird rides a zebra on a slot of its body (u along
// the back -.13….12, th round it: 0 the top, up to 1.3 on a flank; the bird's up is the body's), facing fore or aft. Riding, it
// pecks ticks (.9 s, three pecks), hops to a near slot (.3 s) or looks round. When the herd gallops or its zebra rolls or runs, it
// flies up and circles over the herd (r .7–1, .9 up) until the herd is calm, then lands on a grazing zebra with the fewest birds.
// Every 12–20 s one bird flies over to another zebra. The chronicle and a message on the first peck seen near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Oxpeckers
    {
        public const string CHRON = "oxp503";       // «На лугу Тёплой земли на спинах зебр сидят волоклюи — маленькие бурые птички с красными клювами: они снуют по зебрам и выклёвывают у них клещей»
        public const string SEEN_T = "Волоклюи чистят зебр";
        public const double SIZE = 2.4;             // OXP_S
        public const int N = 3;
        static readonly int[] START = { 0, 2, 3 };
        static readonly double[] TH = { 0, 0, .8, -.8, 1.2, -1.2 };
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.oxpHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Ride, Peck, Hop, Look, Orbit, To }
        public sealed class Slot { public int Zi; public double U, Th, Yw; }
        public sealed class Bird
        {
            public int I, Zi; public double U, Th, Yw, T, Pt, Dur = 1, U0, Th0, Yw0, U1, Th1, Yw1, X, Y, Z, H, Ph, Ft, D0 = 1, Wph; public Doing St; public Slot To;
        }

        // OXP
        public double K, Tt, Mt = 14, MinFH = 9, MaxFH, MaxSurf;
        public int Pecks, Hops, Looks, Moves, Flees, Lands;
        public bool Init, Said, HasKey;
        public double KeyAx, KeyAz, KeyBx, KeyBz;   // OXP.key: the zebras' places A and B
        public readonly List<Bird> B = new List<Bird>();
        // drawn while Shown: NBird birds; a rider (Flying[k] false) at the three.js matrix RideM[k] (16 numbers, column by column),
        // a flyer at FlyAt[k] [x, y, z, turn about y, about z, about x, size] (Euler YZX); NWing wings on flyer WingOf[j], moved
        // (0, .026, WingZ[j]) and turned WingA[j] about x
        public bool Shown;
        public int NBird, NWing;
        public readonly bool[] Flying = new bool[N];
        public readonly double[][] RideM = new double[N][], FlyAt = new double[N][];
        public readonly int[] WingOf = new int[2 * N];
        public readonly double[] WingZ = new double[2 * N], WingA = new double[2 * N];
        readonly double[] m = new double[16], x4 = new double[16];
        readonly LandShape land; readonly Lands lands; readonly Zebras zbr;

        public Oxpeckers(LandShape land, Lands lands, Zebras zbr, int seed = 503)
        {
            this.land = land; this.lands = lands; this.zbr = zbr;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { RideM[k] = new double[16]; FlyAt[k] = new double[7]; }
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
        void Scale(double k) { Set(x4, k, 0, 0, 0, k, 0, 0, 0, k, 0, 0, 0); Mul(m, x4); }

        // oxpMat(Z, u, th, yw, hop, pk, out): into m
        void Mat(Zebras.Zebra Z, double u, double th, double yw, double hop, double pk)
        {
            double s = Zebras.SIZE * zbr.K, y = Z.By != 0 ? Z.By : land.Underfoot(Z.X, Z.Z), f = Math.Sqrt(Math.Max(.05, 1 - (u / .19) * (u / .19))), r = SIZE / Zebras.SIZE;
            // compose(position, setFromAxisAngle((0, 1, 0), -h), (s, s, s))
            double ha = -Z.H / 2, sh = Math.Sin(ha), qx = 0 * sh, qy = 1 * sh, qz = 0 * sh, qw = Math.Cos(ha);
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(m, (1 - (yy + zz)) * s, (xy + wz) * s, (xz - wy) * s, (xy - wz) * s, (1 - (xx + zz)) * s, (yz + wx) * s, (xz + wy) * s, (yz - wx) * s, (1 - (xx + yy)) * s, Z.X + Z.Dx, y, Z.Z + Z.Dz);
            Move(u, .33 + .095 * f * Math.Cos(th), .08 * f * Math.Sin(th)); TurnX(th); TurnY(yw); Move(0, hop, 0); TurnZ(-pk); Scale(r);
        }

        // oxpSlot(b, zi)
        void SlotOf(Slot b, int zi) { b.Zi = zi; b.U = -.12 + Rand() * .22; b.Th = TH[(int)Math.Floor(Rand() * 6)]; b.Yw = (Rand() < .5 ? 0 : Math.PI) + (Rand() - .5) * .6; }
        void SlotOf(Bird b, int zi) { b.Zi = zi; b.U = -.12 + Rand() * .22; b.Th = TH[(int)Math.Floor(Rand() * 6)]; b.Yw = (Rand() < .5 ? 0 : Math.PI) + (Rand() - .5) * .6; }

        // oxpPos(b)
        void Pos(Bird b) { Mat(zbr.Z[b.Zi], b.U, b.Th, b.Yw, 0, 0); b.X = m[12]; b.Y = m[13]; b.Z = m[14]; b.H = Math.Atan2(m[2], m[0]); }

        bool KeyIs() => HasKey && KeyAx == zbr.A[0] && KeyAz == zbr.A[1] && KeyBx == zbr.B[0] && KeyBz == zbr.B[1];

        // oxpInit()
        void Start()
        {
            KeyAx = zbr.A[0]; KeyAz = zbr.A[1]; KeyBx = zbr.B[0]; KeyBz = zbr.B[1]; HasKey = true; B.Clear();
            for (int i = 0; i < START.Length; i++)
            {
                var b = new Bird { I = i, St = Doing.Ride, T = .5 + i * .4, Dur = 1, D0 = 1, Wph = i };
                SlotOf(b, START[i]); if (START[i] < zbr.Z.Count) Pos(b); B.Add(b);
            }
            Init = true;
        }

        // oxpRiding(b)
        static bool Riding(Bird b) => b.St == Doing.Ride || b.St == Doing.Peck || b.St == Doing.Hop || b.St == Doing.Look;

        // oxpPickZ(ex): a grazing or walking zebra with the fewest birds (a little random), -1 with none
        int PickZ(int ex)
        {
            int best = -1; double bc = 1e9;
            for (int q = 0; q < zbr.Z.Count; q++)
            {
                if (q == ex || (zbr.Z[q].St != Zebras.Doing.Graze && zbr.Z[q].St != Zebras.Doing.Walk)) continue;
                int cnt = 0; foreach (var b in B) if ((Riding(b) && b.Zi == q) || (b.St == Doing.To && b.To != null && b.To.Zi == q)) cnt++;
                double c = cnt + Rand() * .5; if (c < bc) { bc = c; best = q; }
            }
            return best;
        }

        // oxpTo(b, zi)
        void ToZebra(Bird b, int zi)
        {
            var T = new Slot(); SlotOf(T, zi); b.To = T; b.St = Doing.To; var Z = zbr.Z[zi];
            b.D0 = Math.Max(.3, TerraMath.JsHypot(Z.X - b.X, Z.Z - b.Z)); b.Ft = 0;
        }

        // oxpFly(b, T, d, sp): the distance left before this step
        static double Fly(Bird b, double tx, double ty, double tz, double d, double sp)
        {
            double dx = tx - b.X, dy = ty - b.Y, dz = tz - b.Z, L = TerraMath.JsHypot(dx, dy, dz), v = Math.Min(L, sp * d);
            if (L > 1e-6) { b.X += dx / L * v; b.Y += dy / L * v; b.Z += dz / L * v; }
            if (TerraMath.JsHypot(dx, dz) > .02) { double dh = Math.Atan2(dz, dx) - b.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); b.H += dh * Math.Min(1, d * 8); }
            b.Wph += d * 30;
            return L;
        }

        void Blank() { Shown = false; NBird = NWing = 0; }

        // updateOxp503(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7) || !zbr.Init || zbr.Z.Count == 0) { if (Init) Init = false; K = 0; Blank(); return; }
            if (!Init || !KeyIs()) Start();
            K = zbr.K; if (!(zbr.K > 0)) { Blank(); return; }
            double Kk = zbr.K; bool near = CamDist() < 24 && TerraMath.JsHypot(zbr.Z[0].X - CamX(), zbr.Z[0].Z - CamZ()) < 10;
            double cx = 0, cz = 0; foreach (var Z in zbr.Z) { cx += Z.X; cz += Z.Z; } cx /= zbr.Z.Count; cz /= zbr.Z.Count; double gy = land.Underfoot(cx, cz);
            if (!Hold)
            {
                Tt += d;
                if ((Mt -= d) <= 0)
                {
                    Mt = 3;
                    if (!zbr.Running)
                    {
                        var L = new List<Bird>(); foreach (var b in B) if (b.St == Doing.Ride) L.Add(b);
                        if (L.Count > 0)
                        {
                            var b = L[(int)Math.Floor(Rand() * L.Count)]; int zi = PickZ(b.Zi);
                            if (zi >= 0) { ToZebra(b, zi); Moves++; Mt = 12 + Rand() * 8; }
                        }
                    }
                }
                foreach (var b in B)
                {
                    var Z = zbr.Z[b.Zi];
                    if (Riding(b) && (zbr.Running || Z.St == Zebras.Doing.Roll || Z.St == Zebras.Doing.Run))
                    {
                        b.St = Doing.Orbit; b.Ft = 0; b.Ph = Math.Atan2(b.Z - cz, b.X - cx); Flees++;
                        if (near && b.I == 0) { Tone?.Invoke(3100, .06, .018, "sawtooth", -900, 0); Tone?.Invoke(2900, .06, .018, "sawtooth", -900, .09); }
                    }
                    if (b.St == Doing.To)
                    {
                        var TZ = zbr.Z[b.To.Zi];
                        if (zbr.Running || TZ.St == Zebras.Doing.Roll || TZ.St == Zebras.Doing.Run) { b.St = Doing.Orbit; b.Ft = 0; b.Ph = Math.Atan2(b.Z - cz, b.X - cx); }
                    }
                    if (b.St == Doing.Ride)
                    {
                        if ((b.T -= d) <= 0)
                        {
                            double r = Rand(); b.Pt = 0;
                            if (r < .45)
                            {
                                b.St = Doing.Peck; b.Dur = .9; Pecks++;
                                if (!Said && near && Kk > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                            }
                            else if (r < .85)
                            {
                                b.St = Doing.Hop; b.Dur = .3; b.U0 = b.U; b.Th0 = b.Th; b.Yw0 = b.Yw;
                                b.U1 = Math.Max(-.13, Math.Min(.12, b.U + (Rand() - .5) * .12)); b.Th1 = Math.Max(-1.3, Math.Min(1.3, b.Th + (Rand() - .5) * .9));
                                b.Yw1 = b.Yw + (Rand() < .2 ? Math.PI : (Rand() - .5) * .5); Hops++;
                            }
                            else { b.St = Doing.Look; b.Dur = .8; Looks++; }
                        }
                    }
                    else if (b.St == Doing.Peck || b.St == Doing.Look) { b.Pt += d; if (b.Pt >= b.Dur) { b.St = Doing.Ride; b.T = .3 + Rand() * .6; } }
                    else if (b.St == Doing.Hop)
                    {
                        b.Pt += d; double p = Math.Min(1, b.Pt / b.Dur);
                        b.U = b.U0 + (b.U1 - b.U0) * p; b.Th = b.Th0 + (b.Th1 - b.Th0) * p; b.Yw = b.Yw0 + (b.Yw1 - b.Yw0) * p;
                        if (p >= 1) { b.St = Doing.Ride; b.T = .3 + Rand() * .6; }
                    }
                    else if (b.St == Doing.Orbit)
                    {
                        b.Ft += d; b.Ph += d * 1.3; double r = .7 + .15 * b.I;
                        Fly(b, cx + Math.Cos(b.Ph) * r, gy + .9 + .12 * b.I + .08 * Math.Sin(b.Ph * 2), cz + Math.Sin(b.Ph) * r, d, 1.8);
                        double fh = b.Y - land.Underfoot(b.X, b.Z); if (b.Ft > 1) MinFH = Math.Min(MinFH, fh); MaxFH = Math.Max(MaxFH, fh);
                        if (!zbr.Running && b.Ft > 2) { int zi = PickZ(-1); if (zi >= 0) ToZebra(b, zi); }
                    }
                    else if (b.St == Doing.To)
                    {
                        b.Ft += d; var T = b.To; var TZ = zbr.Z[T.Zi]; Mat(TZ, T.U, T.Th, T.Yw, 0, 0);
                        double vx = m[12], vy = m[13], vz = m[14], Lh = TerraMath.JsHypot(vx - b.X, vz - b.Z), p = Math.Max(0, Math.Min(1, 1 - Lh / b.D0));
                        double L = Fly(b, vx, vy + Math.Min(.35, b.D0 * .35) * Math.Sin(Math.PI * p) * (Lh > .05 ? 1 : 0), vz, d, 1.5);
                        if (L < .025 || b.Ft > 6) { b.Zi = T.Zi; b.U = T.U; b.Th = T.Th; b.Yw = T.Yw; b.St = Doing.Ride; b.T = .4; b.To = null; Lands++; }
                    }
                }
            }
            Shown = true;
            int n = 0, nw = 0;
            foreach (var b in B)
            {
                if (Riding(b))
                {
                    var Z = zbr.Z[b.Zi]; double hop = 0, pk = 0, yw = b.Yw;
                    if (b.St == Doing.Hop) hop = .022 * Math.Sin(Math.PI * Math.Min(1, b.Pt / b.Dur));
                    else if (b.St == Doing.Peck) pk = .75 * Math.Max(0, Math.Sin(Math.PI * ((b.Pt % .3) / .3)));
                    else if (b.St == Doing.Look) yw += .6 * Math.Sin(Math.PI * 2 * b.Pt / b.Dur);
                    Mat(Z, b.U, b.Th, yw, hop, pk); Flying[n] = false; Array.Copy(m, RideM[n], 16); n++;
                    if (!Hold) { b.X = m[12]; b.Y = m[13]; b.Z = m[14]; b.H = Math.Atan2(m[2], m[0]); MaxSurf = Math.Max(MaxSurf, TerraMath.JsHypot(b.X - Z.X, b.Z - Z.Z)); }
                }
                else
                {
                    var o = FlyAt[n]; o[0] = b.X; o[1] = b.Y; o[2] = b.Z; o[3] = -b.H; o[4] = b.St == Doing.To ? -.05 : .1; o[5] = 0; o[6] = SIZE * Kk; Flying[n] = true;
                    double ph = .15 + .75 * Math.Sin(b.Wph);
                    WingOf[nw] = n; WingZ[nw] = .008; WingA[nw] = -ph; nw++;
                    WingOf[nw] = n; WingZ[nw] = -.008; WingA[nw] = Math.PI + ph; nw++;
                    n++;
                }
            }
            NBird = n; NWing = nw;
        }
    }
}
