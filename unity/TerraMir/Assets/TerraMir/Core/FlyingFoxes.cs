// Flying foxes on the coconut crab's palm on the atoll (step U325), the prototype's updateFbt448 (FBT, fbtFronds, fbtSpots, fbtOk,
// fbtGo, fbtPath): the palm's fronds (palmTree118 replayed with its seed 522: the crown top and each frond's angle, length, lift and
// fall, taken from the prototype) give hang spots halfway along five fronds .85 apart in angle, redone when the palm moves. Four
// bats (1.3 times) hang head down from four of them by their feet, swaying and twisting a little. Every 6–10 s one stretches: the
// cloak shrinks, the wings open part way and one fans, 3 s. Every 14–22 s (or Go()) one lets go (a squeak), drops, flies a loop of
// 1.25 round the crown in 8 s (flapping, banked) and hangs itself on the free spot. Shown while land 8 is open, the palm is set,
// the view under 26 and the palm within 12 of it; they fade in and out. The chronicle and a message on the first flight seen near.
// Looks and sound only.
using System;

namespace TerraMir.Core
{
    public sealed class FlyingFoxes
    {
        public const string CHRON = "fbt448";       // «Под листьями кокосовой пальмы на атолле висят вниз головой летучие лисицы»
        public const string SEEN_T = "Летучая лисица";
        public const double SIZE = 1.3;             // FBT_S
        public const int N = 4, NS = 5;             // bats, hang spots
        // fbtFronds(): the crown top and the ten fronds' [length, lift, fall] (the angle of frond j is j · 2.39996)
        static readonly double[] TOP = { 0.12000000000000001, 1.42, -0.05 };
        static readonly double[][] FR =
        {
            new[] { 0.8417191777611152, 0.3118802275881171, 0.30491092337528247 }, new[] { 0.8723619278054685, 0.24888834013603628, 0.2867640631645918 },
            new[] { 0.9444050731277094, 0.3211041107587516, 0.27979070734931155 }, new[] { 0.8802445983327926, 0.24988502972759305, 0.3101061744289473 },
            new[] { 0.9802707836823539, 0.31734763517975806, 0.23622826061444357 }, new[] { 0.9226642344240099, 0.2890072144847363, 0.20652907391078773 },
            new[] { 0.9112689832178876, 0.33492388950660823, 0.22788947773864493 }, new[] { 1.0003654691576958, 0.26488956299610433, 0.21627589163836092 },
            new[] { 0.9432110119471326, 0.27278721872717143, 0.1615016694390215 }, new[] { 0.8010134497191758, 0.3294329925533384, 0.14040850372985006 }
        };
        // step U1075: how many fronds the palm has, and a place on the rib of one in the palm's own space, before its scale (.91); Core/Palms draws it anew along them
        public const int FRONDS = 10; public static double Way(int j) => j * 2.39996;
        public static double[] Rib(int j, double t) { var f = FR[j]; double a = Way(j); return new[] { TOP[0] + Math.Cos(a) * f[0] * t, TOP[1] + Math.Sin(t * 3.14) * f[1] - f[2] * t * t, TOP[2] + Math.Sin(a) * f[0] * t }; }
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.fbtHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public sealed class Spot { public double X, Y, Z, A; }
        public sealed class Bat { public int S, From, To; public bool Fly; public double U, Ph, Tw; }

        // FBT
        public double K, SU, ST = 5, FT = 8, MinY = 99, MaxR, Tt;
        public int Free = 4, SI = -1, Flights, Stretches;
        public bool Init, Said;
        public readonly Spot C = new Spot();
        public readonly Spot[] S = new Spot[NS];
        public int NSpot;
        public readonly Bat[] B = new Bat[N];
        bool keyed; double kx, kz, kr;              // FBT.key: the palm the spots were made for
        // drawn while Shown: each bat at BodyAt[i] [x, y, z, turn about y, bank about x, about z, size, then moved along x] (Euler YXZ);
        // its cloak on it squashed to Cloak[i] in y and z; while WingsShown[i] the right wing turned WingR[i] about x and the left one
        // -WingL[i] about x, both stretched Span[i] in z
        public bool Shown;
        public readonly bool[] WingsShown = new bool[N];
        public readonly double[] Cloak = new double[N], WingR = new double[N], WingL = new double[N], Span = new double[N];
        public readonly double[][] BodyAt = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly CoconutCrab kkr;

        public FlyingFoxes(LandShape land, Lands lands, CoconutCrab kkr, int seed = 448)
        {
            this.land = land; this.lands = lands; this.kkr = kkr;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int i = 0; i < N; i++) { B[i] = new Bat { S = i, From = i, To = i, Ph = i * 1.7 }; BodyAt[i] = new double[8]; }
            for (int i = 0; i < NS; i++) S[i] = new Spot();
        }

        // fbtSpots()
        void Spots()
        {
            double c = Math.Cos(kkr.Ry), s = Math.Sin(kkr.Ry), gy = land.Underfoot(kkr.P[0], kkr.P[1]), px = kkr.P[0], pz = kkr.P[1];
            void W(Spot o, double lx, double ly, double lz) { o.X = px + (lx * c + lz * s) * .91; o.Y = gy + ly * .91; o.Z = pz + (-lx * s + lz * c) * .91; }
            W(C, TOP[0], TOP[1], TOP[2]);
            NSpot = 0; var A = new double[FR.Length]; int na = 0;
            for (int j = 0; j < FR.Length; j++)
            {
                if (NSpot >= NS) break;
                double a = j * 2.39996, L = FR[j][0], lift = FR[j][1], fall = FR[j][2], am = ((a % 6.283) + 6.283) % 6.283;
                bool near = false;
                for (int k = 0; k < na; k++) { double q = Math.Abs(A[k] - am); if (Math.Min(q, 6.283 - q) < .85) near = true; }
                if (near) continue;
                A[na++] = am; double t = .5;
                var p = S[NSpot++];
                W(p, TOP[0] + Math.Cos(a) * L * t, TOP[1] + Math.Sin(t * 3.14) * lift - fall * t * t - .012, TOP[2] + Math.Sin(a) * L * t);
                p.A = Math.Atan2(p.Z - C.Z, p.X - C.X);
            }
            for (int i = 0; i < N; i++) { var b = B[i]; b.S = i; b.Fly = false; b.U = 0; b.From = i; b.To = i; b.Ph = i * 1.7; b.Tw = 0; }
            Free = 4; SI = -1; FT = 8; ST = 5; keyed = true; kx = kkr.P[0]; kz = kkr.P[1]; kr = kkr.Ry; Init = NSpot == NS;
        }

        public bool Ok() => lands.LandOpen(8) && kkr.Init && Init && CamDist() < 26 && TerraMath.JsHypot(kkr.P[0] - CamX(), kkr.P[1] - CamZ()) < 12;   // fbtOk

        // fbtGo(): a hanging bat (not the stretching one) flies round the crown to the free spot; false when there are no bats, one is
        // flying already or none can go
        public bool Go()
        {
            if (!Init) return false;
            foreach (var o in B) if (o.Fly) return false;
            var c = new System.Collections.Generic.List<Bat>();
            for (int i = 0; i < N; i++) if (!B[i].Fly && i != SI) c.Add(B[i]);
            if (c.Count == 0) return false;
            var b = c[(int)Math.Floor(Rand() * c.Count)]; b.Fly = true; b.U = 0; b.From = b.S; b.To = Free; Free = b.S; b.S = b.To; Flights++;
            if (K > .5 && CamDist() < 22 && TerraMath.JsHypot(kkr.P[0] - CamX(), kkr.P[1] - CamZ()) < 9)
            {
                Tone?.Invoke(1700, .07, .025, "triangle", -500, 0); Tone?.Invoke(2100, .05, .02, "triangle", -600, .09);
                if (!Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
            }
            return true;
        }

        static double Sm(double x) { x = Math.Max(0, Math.Min(1, x)); return x * x * (3 - 2 * x); }

        // fbtPath(b, u): [x, y, z, how much it hangs]
        double[] Path(Bat b, double u)
        {
            Spot A = S[b.From], Bs = S[b.To]; const double R = 1.25;
            double dT = ((Bs.A - A.A) % 6.283 + 6.283) % 6.283; if (dT < Math.PI) dT += 6.283;
            double th = A.A + dT * Sm(u), rA = TerraMath.JsHypot(A.X - C.X, A.Z - C.Z), rB = TerraMath.JsHypot(Bs.X - C.X, Bs.Z - C.Z);
            double r = u < .5 ? rA + (R - rA) * Sm(u / .22) : R + (rB - R) * Sm((u - .78) / .22), yH = C.Y + .25;
            double y = u < .5 ? A.Y + (yH - A.Y) * Sm(u / .22) - .12 * Math.Sin(Math.PI * Sm(u / .22)) : yH + (Bs.Y - yH) * Sm((u - .78) / .22);
            return new[] { C.X + Math.Cos(th) * r, y, C.Z + Math.Sin(th) * r, u < .5 ? 1 - Sm(u / .1) : Sm((u - .9) / .1) };
        }

        void Blank() { Shown = false; for (int i = 0; i < N; i++) WingsShown[i] = false; }

        // updateFbt448(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(8) || !kkr.Init) { if (Init) { Init = false; keyed = false; K = 0; } Blank(); return; }
            if (!keyed || kx != kkr.P[0] || kz != kkr.P[1] || kr != kkr.Ry) Spots();
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Blank(); return; }
            double kk = K, Sz = SIZE * kk;
            if (!Hold)
            {
                Tt += d;
                if (SI >= 0) { SU += d / 3; if (SU >= 1) SI = -1; }
                else if ((ST -= d) <= 0)
                {
                    ST = 6 + Rand() * 4;
                    var c = new System.Collections.Generic.List<int>(); for (int i = 0; i < N; i++) if (!B[i].Fly) c.Add(i);
                    if (c.Count > 0) { SI = c[(int)Math.Floor(Rand() * c.Count)]; SU = 0; Stretches++; }
                }
                if ((FT -= d) <= 0) { FT = 14 + Rand() * 8; Go(); }
                foreach (var b in B)
                {
                    b.Ph += d; b.Tw += (Math.Sin(b.Ph * .37) * .5 - b.Tw) * Math.Min(1, d);
                    if (b.Fly) { b.U += d / 8; if (b.U >= 1) { b.U = 0; b.Fly = false; } }
                }
            }
            Shown = true;
            for (int i = 0; i < N; i++)
            {
                var b = B[i]; double x, y, z, bl, h, bank = 0, open = 0, span = 1, fan = 0;
                if (b.Fly)
                {
                    var p = Path(b, b.U); var q = Path(b, Math.Min(1, b.U + .01)); var q0 = Path(b, Math.Max(0, b.U - .01));
                    x = p[0]; y = p[1]; z = p[2]; bl = p[3];
                    double ht = Math.Atan2(q[2] - q0[2], q[0] - q0[0]), hh = Math.Atan2(z - C.Z, x - C.X) + Math.PI, dh = hh - ht; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh));
                    h = ht + dh * bl; bank = -.45 * (1 - bl); open = 1 - bl; span = 1 - .6 * bl; fan = .85 * Math.Sin(Tt * 15);
                    MinY = Math.Min(MinY, y - land.Underfoot(x, z)); MaxR = Math.Max(MaxR, TerraMath.JsHypot(x - C.X, z - C.Z));
                }
                else
                {
                    var sp = S[b.S]; x = sp.X; y = sp.Y; z = sp.Z; bl = 1; h = sp.A + Math.PI + b.Tw; bank = .08 * Math.Sin(b.Ph * 1.3);
                    if (i == SI) { double e = Math.Sin(Math.PI * SU); open = e; span = .35 + .55 * e; fan = .35 * Math.Sin(Tt * 5) * e; }
                }
                var o = BodyAt[i]; o[0] = x; o[1] = y; o[2] = z; o[3] = -h; o[4] = bank; o[5] = -Math.PI / 2 * bl; o[6] = Sz; o[7] = .078 * bl;
                double cs = open > .6 ? 0 : 1 - .3 * open / .6; Cloak[i] = Math.Max(.01, cs);
                // right wing (+z): turning it +a about x folds it toward the belly; the left one (-z) needs -a for the same
                WingsShown[i] = open > .05;
                double bs = 1.1 - 1.0 * open; WingR[i] = b.Fly ? fan : bs + fan; WingL[i] = b.Fly ? fan : bs; Span[i] = span;
            }
        }
    }
}
