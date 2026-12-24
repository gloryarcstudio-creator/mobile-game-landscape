// A sea turtle laying her eggs on the hatchlings' beach of the atoll (step U397), the prototype's updateTrt521 (TRT, trtGround,
// trtInit, trtCome, trtPos, trtSand): whenever the hatchlings' nest moves (its x, z to two decimals), a start point B beside it
// (.55, -.55, .75, -.75, .4, -.4 across the beach ray) on free atoll ground .03–.3 above the water, with a way to the sea along the
// ray (its edge e) over that ground only. At dusk (evening .4 and more) every 90–130 s (the first after 20, or on Come()) she swims
// in along the ray from e + 1.6 (.25/s), hauls out and crawls up in surges (.14/s at the peaks, leaving broad flipper tracks), digs a
// body pit at B (3 s, sand flying back), the egg chamber (2 s), lays 12 eggs (6 s), covers them (3.5 s), turns (2.5 s) and crawls
// back, swims out and sinks away; a smoothed patch stays 60 s. The stage clocks share the visit clock, so after the turn it is spent
// and the next visit starts as soon as she is away (as in the prototype). Shown with the hatchlings (their view check); fades. The
// chronicle and a message on the first laying seen near.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class SeaTurtle
    {
        public const string CHRON = "trt521";       // «В сумерках на берег Кораллового атолла вышла большая морская черепаха…»
        public const string SEEN_T = "Черепаха откладывает яйца!";
        public const double SIZE = 1;               // TRT_S
        public const int NEGG = 12, NT = 40, NS = 40;
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0;          // eve
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.trtHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Away, SwimIn, CrawlUp, Pit, Chamber, Lay, Cover, Turn, CrawlDown, SwimOut }
        public sealed class Grain { public double X, Y, Z, Vx, Vy, Vz, L; }

        // TRT
        public double K, Y, E, A, T = 20, U, X, Z, Yy, H, Ph, Dig, Patch, Tl, MinLand = 9, MaxOff, Tt;
        public int Eggs, Visits, Lays;
        public bool Init, Said;
        public string Key = "";
        public Doing St = Doing.Away;
        public readonly double[] B = new double[2];
        public List<double[]> Tr = new List<double[]>();   // TRT.T: the track points [x, z]
        public List<Grain> S = new List<Grain>();          // the flying sand
        // drawn while Shown: the three.js matrices (16 numbers, column by column) of the body and the four flippers (while she is
        // out), the NEgg eggs, the NTrack track prints, the NSand grains and the patch (while PatchShown)
        public bool Shown, BodyShown, PatchShown;
        public int NEgg, NTrack, NSand;
        public readonly double[] BodyM = new double[16], PatchM = new double[16];
        public readonly double[][] FrontM = new double[2][], RearM = new double[2][], EggM = new double[NEGG][], TrackM = new double[NT * 2][], SandM = new double[NS][];
        readonly double[] m = new double[16], x4 = new double[16];
        readonly LandShape land; readonly Lands lands; readonly Hatchlings htc; readonly Tropicbirds ftn;

        public SeaTurtle(LandShape land, Lands lands, Hatchlings htc, Tropicbirds ftn, int seed = 521)
        {
            this.land = land; this.lands = lands; this.htc = htc; this.ftn = ftn;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 2; k++) { FrontM[k] = new double[16]; RearM[k] = new double[16]; }
            for (int k = 0; k < NEGG; k++) EggM[k] = new double[16];
            for (int k = 0; k < TrackM.Length; k++) TrackM[k] = new double[16];
            for (int k = 0; k < NS; k++) SandM[k] = new double[16];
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
        void TurnY(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, c, 0, -s, 0, 1, 0, s, 0, c, 0, 0, 0); Mul(m, x4); }
        void Mirror() { Set(x4, 1, 0, 0, 0, 1, 0, 0, 0, -1, 0, 0, 0); Mul(m, x4); }   // makeScale(1, 1, -1)

        // compose(position, the quaternion of Euler (ex, ey, ez) in three.js's default order 'XYZ', (sx, sy, sz)) into e
        static void Compose(double[] e, double px, double py, double pz, double ex, double ey, double ez, double sx, double sy, double sz)
        {
            double c1 = Math.Cos(ex / 2), c2 = Math.Cos(ey / 2), c3 = Math.Cos(ez / 2), s1 = Math.Sin(ex / 2), s2 = Math.Sin(ey / 2), s3 = Math.Sin(ez / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 - s1 * c2 * s3, qz = c1 * c2 * s3 + s1 * s2 * c3, qw = c1 * c2 * c3 - s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(e, (1 - (yy + zz)) * sx, (xy + wz) * sx, (xz - wy) * sx, (xy - wz) * sy, (1 - (xx + zz)) * sy, (yz + wx) * sy, (xz + wy) * sz, (yz - wx) * sz, (1 - (xx + yy)) * sz, px, py, pz);
        }

        // compose(position, the identity, (s, s, s)) into e
        static void Place(double[] e, double px, double py, double pz, double s) => Set(e, s, 0, 0, 0, s, 0, 0, 0, s, px, py, pz);

        // toFixed(2) as the prototype writes it (C#'s "F2" rounds the double's exact value the same way)
        static string Fix2(double v) => v.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);

        // trtGround(x, z): free atoll ground (ftnGood) .03–.3 above the water
        bool Ground(double x, double z)
        {
            if (!ftn.Good(x, z)) return false;
            double y = land.Underfoot(x, z);
            return y >= LandShape.WATER + .03 && y <= LandShape.WATER + .3;
        }

        // trtInit(): false with no place («Нет места для черепахи»)
        bool Site()
        {
            Key = Fix2(htc.X) + "," + Fix2(htc.Z); Init = false;
            double a = htc.A, px = -Math.Sin(a), pz = Math.Cos(a);
            foreach (double o in new[] { .55, -.55, .75, -.75, .4, -.4 })
            {
                double x = htc.X + px * o, z = htc.Z + pz * o;
                if (!Ground(x, z)) continue;
                double e = htc.Dir(x, z, a);
                if (e < 0) continue;
                bool ok = true;
                for (double d = .1; d < e && ok; d += .1)
                {
                    double qx = x + Math.Cos(a) * d, qz = z + Math.Sin(a) * d;
                    if (land.Underfoot(qx, qz) >= LandShape.WATER + .03 && !Ground(qx, qz)) ok = false;
                }
                if (!ok) continue;
                B[0] = x; B[1] = z; Y = land.Underfoot(x, z); E = e; A = a; Init = true; St = Doing.Away; T = 20; Tr = new List<double[]>(); Tl = 0;
                return true;
            }
            return false;
        }

        // trtCome() (G.trtCome): false with no beach, by day or while she is ashore
        public bool Come()
        {
            if (!Init) return false;                // «Нет пляжа для черепахи»
            if (Eve() < .4) return false;           // «Черепаха приплывает в сумерках»
            if (St != Doing.Away) return false;     // «Черепаха уже на берегу»
            St = Doing.SwimIn; U = E + 1.6; Visits++; Eggs = 0; Dig = 0; Tr = new List<double[]>(); Tl = 0;
            return true;
        }

        double PosX(double d) => B[0] + Math.Cos(A) * d;   // trtPos(d)
        double PosZ(double d) => B[1] + Math.Sin(A) * d;

        // trtSand(n, back): n grains flung back from behind her (the oldest go past 40)
        void Sand(int n, double back)
        {
            double c = Math.Cos(H), s2 = Math.Sin(H);
            for (int q = 0; q < n; q++)
            {
                double sp = (Rand() - .5) * .8;
                var g = new Grain { X = X - c * back, Y = Yy + .04, Z = Z - s2 * back, L = .8 };
                g.Vx = -c * (.5 + Rand() * .4) - s2 * sp * .5;
                g.Vy = .5 + Rand() * .5;
                g.Vz = -s2 * (.5 + Rand() * .4) + c * sp * .5;
                S.Add(g);
            }
            if (S.Count > NS) S.RemoveRange(0, S.Count - NS);
        }

        void Hide() { Shown = BodyShown = PatchShown = false; NEgg = NTrack = NSand = 0; }

        static bool Ashore(Doing s) => s == Doing.Pit || s == Doing.Chamber || s == Doing.Lay || s == Doing.Cover;

        // updateTrt521(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!htc.Init || !lands.LandOpen(8)) { if (Init) { Init = false; K = 0; Key = ""; } Hide(); return; }
            string key = Fix2(htc.X) + "," + Fix2(htc.Z);
            if (St == Doing.Away && Key != key) Site();
            if (!Init) { Hide(); return; }
            bool on = htc.Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0)) { Hide(); return; }
            double kk = K;
            bool near = CamDist() < 22 && TerraMath.JsHypot(B[0] - CamX(), B[1] - CamZ()) < 9;
            if (!Hold)
            {
                Tt += d;
                if (Patch > 0) Patch -= d;
                if (St == Doing.Away) { if (Eve() >= .4 && (T -= d) <= 0) { T = 90 + Rand() * 40; Come(); } }
                else if (St == Doing.SwimIn || St == Doing.SwimOut)
                {
                    bool o = St == Doing.SwimOut;
                    U += (o ? .25 : -.25) * d; Ph += d * 3; H = A + (o ? 0 : Math.PI);
                    if (!o && U <= E + .15) St = Doing.CrawlUp;
                    if (o && U >= E + 1.8) St = Doing.Away;
                }
                else if (St == Doing.CrawlUp || St == Doing.CrawlDown)
                {
                    bool up = St == Doing.CrawlUp;
                    Ph += d * 4.2;
                    double v = .14 * Math.Max(0, Math.Sin(Ph));
                    U += (up ? -v : v) * d; H = A + (up ? Math.PI : 0);
                    if ((Tl += v * d) > .09) { Tl = 0; Tr.Add(new[] { PosX(U), PosZ(U) }); if (Tr.Count > NT) Tr.RemoveAt(0); }
                    if (up && U <= 0) { U = 0; St = Doing.Pit; T = 3; }
                    if (!up && U >= E + .15) St = Doing.SwimOut;
                }
                else if (St == Doing.Pit)
                {
                    Ph += d * 6; Dig = Math.Min(1, Dig + d / 3);
                    if (Rand() < d * 12) Sand(2, .25);
                    if ((T -= d) <= 0) { St = Doing.Chamber; T = 2; }
                }
                else if (St == Doing.Chamber)
                {
                    Ph += d * 5;
                    if (Rand() < d * 8) Sand(1, .32);
                    if ((T -= d) <= 0) { St = Doing.Lay; T = 6; }
                }
                else if (St == Doing.Lay)
                {
                    T -= d; Eggs = (int)Math.Min(12, Math.Floor((6 - T) / .5) + 1);
                    if (T <= 0)
                    {
                        Lays++; St = Doing.Cover; T = 3.5;
                        if (!Said && near && kk > .5)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                        }
                    }
                }
                else if (St == Doing.Cover)
                {
                    Ph += d * 6; T -= d;
                    if (Rand() < d * 12) Sand(2, .3);
                    if (T < 1.5) Eggs = 0;
                    if (T <= 0) { St = Doing.Turn; T = 2.5; Patch = 60; }
                }
                else if (St == Doing.Turn)
                {
                    Ph += d * 3; T -= d;
                    if (T <= 0) { St = Doing.CrawlDown; Dig = 0; }
                }
                if (St == Doing.Turn) H = A + Math.PI * (T / 2.5);
                else if (Ashore(St)) H = A + Math.PI;
                if (St != Doing.Away)
                {
                    X = PosX(U); Z = PosZ(U);
                    double g = land.Underfoot(X, Z);
                    bool water = St == Doing.SwimIn || St == Doing.SwimOut;
                    double sink = St == Doing.SwimOut ? Math.Max(0, U - (E + 1)) * .3 : St == Doing.SwimIn ? Math.Max(0, U - (E + 1)) * .3 : 0;
                    Yy = water ? Math.Max(g, LandShape.WATER - .1 - sink) : Math.Max(g, LandShape.WATER - .1) - .03 * Dig;
                    if (!water && g >= LandShape.WATER) MinLand = Math.Min(MinLand, g - LandShape.WATER);
                    MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(X - B[0], Z - B[1]));
                }
                foreach (var p in S) { p.L -= d; p.X += p.Vx * d; p.Y += p.Vy * d; p.Z += p.Vz * d; p.Vy -= 3 * d; }
                S.RemoveAll(p => !(p.L > 0 && p.Y > Y - .05));
            }
            Shown = true;
            BodyShown = St != Doing.Away;
            if (BodyShown)
            {
                double Sz = SIZE * kk, st = Math.Sin(Ph);
                bool sw = St == Doing.SwimIn || St == Doing.SwimOut;
                Compose(BodyM, X, Yy, Z, 0, -H, sw ? .05 * st : 0, Sz, Sz, Sz);
                double fa = sw ? .6 * st : St == Doing.Pit || St == Doing.Cover ? .7 * st : St == Doing.CrawlUp || St == Doing.CrawlDown ? .55 * st : St == Doing.Turn ? .4 * st : 0;
                Array.Copy(BodyM, m, 16); Move(.15, .05, .13); TurnY(fa); Array.Copy(m, FrontM[0], 16);
                Array.Copy(BodyM, m, 16); Move(.15, .05, -.13); Mirror(); TurnY(fa); Array.Copy(m, FrontM[1], 16);
                double ra = St == Doing.Chamber ? .8 * Math.Sin(Ph * 1.3) : St == Doing.Lay ? .1 : .3 * st;
                Array.Copy(BodyM, m, 16); Move(-.2, .04, .1); TurnY(-.6 + ra); Array.Copy(m, RearM[0], 16);
                Array.Copy(BodyM, m, 16); Move(-.2, .04, -.1); Mirror(); TurnY(-.6 + ra); Array.Copy(m, RearM[1], 16);
            }
            int n = 0;
            if (Eggs > 0)
            {
                double c = Math.Cos(H), s2 = Math.Sin(H);
                for (int q = 0; q < Eggs; q++)
                {
                    double a = q * 2.4, r = .03 * Math.Sqrt(q);
                    Place(EggM[n++], X - c * .36 + Math.Cos(a) * r, Y - .01 + .01 * (q % 3), Z - s2 * .36 + Math.Sin(a) * r, kk);
                }
            }
            NEgg = n;
            n = 0;
            foreach (var p in Tr)
                foreach (double o in new[] { .17, -.17 })
                {
                    double px = -Math.Sin(A) * o, pz = Math.Cos(A) * o;
                    Compose(TrackM[n++], p[0] + px, land.Underfoot(p[0] + px, p[1] + pz) + .003, p[1] + pz, 0, -A, 0, kk, kk, kk);
                }
            NTrack = n;
            n = 0;
            foreach (var p in S) { double f = kk * Math.Min(1, p.L * 1.5); Place(SandM[n++], p.X, p.Y, p.Z, f); }
            NSand = n;
            PatchShown = Patch > 0 || Ashore(St);
            if (PatchShown)
            {
                double f = kk * (Patch > 0 ? Math.Min(1, Patch / 10) : Dig);
                Compose(PatchM, B[0], Y - .01, B[1], 0, -A, 0, f, 1, f);
            }
        }
    }
}
