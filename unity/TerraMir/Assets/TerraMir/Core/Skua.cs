// The skua robbing a gull over the Bird Island (step U427), the prototype's updateSku359 (SKU, skuStart, skuEnd, skuPath,
// skuGull, skuFish, skuSkua, skuBird): every 50 to 90 s (the first after 20; tried again every 15 s), while the Bird Island is
// open, eve under .7, no rain or storm over .3, the camera under 45 and the view within 18 of the island's middle: along a way
// toward the camera's side (±.7) the shore is at R (the first of three water samples every .5); a gull flies in from R + 5 out (at
// 2.6) to R - 1.5 (at least 1.2 over the ground, 3.2 up) in 6 s with a zigzag, the skua .06 behind with a stronger one. At 3.7 s
// the gull drops its fish (it keeps the gull's speed and falls at 3.5); the skua stoops .55 s to where the fish then is: a catch
// (70 in 100) or a miss .35 beside it, and flies out to sea, rising, for 3 s. A missed fish splashes into the sea. The gull flies
// on over the island and fades at 6 to 6.5 s. Cries near the view while the gull has the fish; the chronicle once on a catch near
// the view. Looks and sound only: nothing is saved. Drawn: the two birds (1.8 times, no warp), their wings and the fish as
// three.js matrices.
using System;

namespace TerraMir.Core
{
    public sealed class Skua
    {
        public const string CHRON = "sku359";       // «Над Птичьим островом поморник отнял рыбу у чайки»
        public const string SEEN_T = "Поморник отнял рыбу у чайки и поймал её на лету";
        public const double TD = 3.7, TC = .55;     // SKU_TD, SKU_TC
        const int LAND = 6;
        const double CX = 61.4, CZ = 87;            // LANDS[6]: the Bird Island's middle
        // the tints (linear): the gull's body and wings white, the skua's (.2, .17, .14) and wings (.22, .19, .16)
        public static readonly double[] SKUA_COL = { .2, .17, .14 }, SKUA_WING = { .22, .19, .16 };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamYaw = () => .19, CamPitch = () => .72;   // cam
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Action<double, double> Ripple;       // ripple(x, z)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double> Tone;   // tone(f, dur, vol, type, end f)
        public bool ReducedMotion;

        // SKU
        public bool On;                             // st 'on'
        public double Cool = 20, T, R, Cry;
        public bool Ok = true, Splash, Said;
        public int N, Caught, Missed;
        public string Why = "";
        public double[] A, B, Drop, Fv, S0, Tc, Fp;
        // drawn (skuB.count NB 2, skuW.count NW 4, from the first frame of a chase after its start): the birds at BodyM (the gull's
        // scaled to nothing once it has faded: GullShown false), the wings at WingM (the gull's 0 and 1, the skua's 2 and 3) and,
        // while NFish is 1, the fish at FishM
        public int NB, NW, NFish;
        public bool GullShown;
        public readonly double[][] BodyM = { new double[16], new double[16] }, WingM = { new double[16], new double[16], new double[16], new double[16] };
        public readonly double[] FishM = new double[16];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;
        readonly double[] w1 = new double[16], w2 = new double[16], w3 = new double[16];

        public Skua(LandShape land, Lands lands, Construction sites, int seed = 359)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // skuOk()
        bool Okay() => lands.LandOpen(LAND) && Eve() < .7 && !(WetK() > .3) && CamDist() < 45 && TerraMath.JsHypot(CamX() - CX, CamZ() - CZ) < 18;

        // skuStart(ok): ok null leaves the catch to chance
        public int Start(bool? ok = null)
        {
            Why = "";
            if (On) { Why = "busy"; return 0; }
            if (!lands.LandOpen(LAND)) { Why = "closed"; return 0; }
            double cp = Math.Cos(CamPitch()), a = Math.Atan2(CamX() - CX + Math.Sin(CamYaw()) * CamDist() * cp, CamZ() - CZ + Math.Cos(CamYaw()) * CamDist() * cp) + (Rand() - .5) * 1.4;
            double dx = Math.Sin(a), dz = Math.Cos(a), r0 = 1; int wn = 0;
            for (double r = 1; r < 16 && wn < 3; r += .5)
            {
                double x = CX + dx * r, z = CZ + dz * r;
                if (land.Inb((int)Math.Floor(x), (int)Math.Floor(z)) && sites.WaterAt(Guide.CellAt(land, x, z))) { if (wn == 0) r0 = r; wn++; }
                else wn = 0;
            }
            double rb = Math.Max(1, r0 - 1.5), bx = CX + dx * rb, bz = CZ + dz * rb;
            On = true; T = 0; R = r0; A = new[] { CX + dx * (r0 + 5), 2.6, CZ + dz * (r0 + 5) }; B = new[] { bx, Math.Max(3.2, land.Underfoot(bx, bz) + 1.2), bz };
            Ok = ok ?? Rand() < .7; Drop = Fv = Fp = Tc = S0 = null; Splash = false; Cry = 0; N++;
            if (TerraMath.JsHypot(CamX() - CX, CamZ() - CZ) < 14 && CamDist() < 40) Tone?.Invoke(640, .14, .006, "square", 470);
            return 1;
        }

        // skuEnd()
        void End() { On = false; Cool = 50 + Rand() * 40; NB = NW = NFish = 0; GullShown = false; }

        // skuPath(e, w): the gull (w 0) or the skua (w 1) at e along the chase
        double[] Path(double e, int w)
        {
            double dx = B[0] - A[0], dz = B[2] - A[2], L = TerraMath.JsHypot(dx, dz);
            if (L == 0) L = 1;
            double px = -dz / L, pz = dx / L, z = w != 0 ? 1.25 * Math.Sin(e * Math.PI * 3 - .7) : .9 * Math.Sin(e * Math.PI * 3), v = w != 0 ? .38 * Math.Sin(e * Math.PI * 4 - .5) : .3 * Math.Sin(e * Math.PI * 4);
            return new[] { A[0] + dx * e + px * z, A[1] + (B[1] - A[1]) * e + v, A[2] + dz * e + pz * z };
        }

        // skuGull(T)
        double[] Gull(double t)
        {
            double e = t / 6;
            if (t <= 6) return Path(e, 0);
            double[] p = Path(1, 0), q = Path(.98, 0); double k = (t - 6) / .5;
            return new[] { p[0] + (p[0] - q[0]) * k * 6, p[1] + .2 * k, p[2] + (p[2] - q[2]) * k * 6 };
        }

        // skuFish(T)
        double[] Fish(double t)
        {
            if (t < TD || Drop == null) { t = Math.Min(t, TD - .001); var p = Gull(t); return new[] { p[0], p[1] - .05, p[2] }; }
            var D = Drop; var V = Fv; double u = t - TD;
            return new[] { D[0] + V[0] * u, D[1] + V[1] * u - 1.75 * u * u, D[2] + V[2] * u };
        }

        // skuSkua(T)
        double[] SkuaAt(double t)
        {
            if (t < TD || Tc == null) return Path(Math.Max(0, Math.Min(t, TD) / 6 - .06), 1);
            var s0 = S0; var F = Tc;
            if (t < TD + TC)
            {
                double k = TerraMath.SStep(0, 1, (t - TD) / TC);
                return new[] { s0[0] + (F[0] - s0[0]) * k, s0[1] + (F[1] - s0[1]) * k - .15 * Math.Sin(Math.PI * k), s0[2] + (F[2] - s0[2]) * k };
            }
            double u = t - TD - TC, dx = A[0] - B[0], dz = A[2] - B[2], L = TerraMath.JsHypot(dx, dz);
            if (L == 0) L = 1;
            return new[] { F[0] + dx / L * 2.2 * u, F[1] + .4 * u, F[2] + dz / L * 2.2 * u };
        }

        // three.js Matrix4 helpers (column-major): a = a · b as Matrix4.multiply; the make* setters
        static void Mul(double[] a, double[] b)
        {
            double a11 = a[0], a12 = a[4], a13 = a[8], a14 = a[12], a21 = a[1], a22 = a[5], a23 = a[9], a24 = a[13];
            double a31 = a[2], a32 = a[6], a33 = a[10], a34 = a[14], a41 = a[3], a42 = a[7], a43 = a[11], a44 = a[15];
            double b11 = b[0], b12 = b[4], b13 = b[8], b14 = b[12], b21 = b[1], b22 = b[5], b23 = b[9], b24 = b[13];
            double b31 = b[2], b32 = b[6], b33 = b[10], b34 = b[14], b41 = b[3], b42 = b[7], b43 = b[11], b44 = b[15];
            a[0] = a11 * b11 + a12 * b21 + a13 * b31 + a14 * b41; a[4] = a11 * b12 + a12 * b22 + a13 * b32 + a14 * b42;
            a[8] = a11 * b13 + a12 * b23 + a13 * b33 + a14 * b43; a[12] = a11 * b14 + a12 * b24 + a13 * b34 + a14 * b44;
            a[1] = a21 * b11 + a22 * b21 + a23 * b31 + a24 * b41; a[5] = a21 * b12 + a22 * b22 + a23 * b32 + a24 * b42;
            a[9] = a21 * b13 + a22 * b23 + a23 * b33 + a24 * b43; a[13] = a21 * b14 + a22 * b24 + a23 * b34 + a24 * b44;
            a[2] = a31 * b11 + a32 * b21 + a33 * b31 + a34 * b41; a[6] = a31 * b12 + a32 * b22 + a33 * b32 + a34 * b42;
            a[10] = a31 * b13 + a32 * b23 + a33 * b33 + a34 * b43; a[14] = a31 * b14 + a32 * b24 + a33 * b34 + a34 * b44;
            a[3] = a41 * b11 + a42 * b21 + a43 * b31 + a44 * b41; a[7] = a41 * b12 + a42 * b22 + a43 * b32 + a44 * b42;
            a[11] = a41 * b13 + a42 * b23 + a43 * b33 + a44 * b43; a[15] = a41 * b14 + a42 * b24 + a43 * b34 + a44 * b44;
        }
        static void Make(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0;
            e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }
        static void Move(double[] e, double x, double y, double z) => Make(e, 1, 0, 0, 0, 1, 0, 0, 0, 1, x, y, z);
        static void Size(double[] e, double s) => Make(e, s, 0, 0, 0, s, 0, 0, 0, s, 0, 0, 0);
        static void RotY(double[] e, double a) { double c = Math.Cos(a), s = Math.Sin(a); Make(e, c, 0, -s, 0, 1, 0, s, 0, c, 0, 0, 0); }
        static void RotX(double[] e, double a) { double c = Math.Cos(a), s = Math.Sin(a); Make(e, 1, 0, 0, 0, c, s, 0, -s, c, 0, 0, 0); }
        static void RotZ(double[] e, double a) { double c = Math.Cos(a), s = Math.Sin(a); Make(e, c, s, 0, -s, c, 0, 0, 0, 1, 0, 0, 0); }

        // skuBird(i, P, Q, t, fade, flap)
        void Bird(int i, double[] P, double[] Q, double t, double fade, double flap)
        {
            double vx = Q[0] - P[0], vy = Q[1] - P[1], vz = Q[2] - P[2], hs = TerraMath.JsHypot(vx, vz);
            if (hs == 0) hs = 1e-4;
            double yaw = Math.Atan2(vx, vz), pitch = -Math.Atan2(vy, hs) * .8, S = 1.8 * fade;
            var m = BodyM[i];
            Move(m, P[0], P[1], P[2]); RotY(w1, yaw); Mul(m, w1); RotX(w1, pitch); Mul(m, w1); Size(w1, S); Mul(m, w1);
            double fl = ReducedMotion ? .3 : Math.Sin(t * flap + i * 1.7);
            foreach (int sd in new[] { -1, 1 })
            {
                var n = WingM[i * 2 + (sd > 0 ? 1 : 0)];
                Array.Copy(m, n, 16); Move(w2, sd * .02, .02, 0); Mul(n, w2); RotY(w2, sd > 0 ? 0 : Math.PI); Mul(n, w2); RotZ(w3, .1 + .6 * fl); Mul(n, w3);
            }
        }

        // updateSku359(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                if ((Cool -= dt) <= 0) { Cool = 15; if (Okay() && Start() != 0) Cool = 60; }
                return;
            }
            if (!lands.LandOpen(LAND)) { End(); return; }
            T += dt;
            double tt = T, WL = WaterY(); bool near = TerraMath.JsHypot(CamX() - CX, CamZ() - CZ) < 14 && CamDist() < 40;
            if (tt >= TD && Drop == null)
            {
                double[] p = Fish(TD - .001), q = Fish(TD - .05);
                Drop = p; Fv = new[] { (p[0] - q[0]) / .049, (p[1] - q[1]) / .049, (p[2] - q[2]) / .049 }; S0 = SkuaAt(TD - .001);
                var f = Fish(TD + TC);
                if (Ok) Tc = f;
                else
                {
                    double dx = S0[0] - f[0], dz = S0[2] - f[2], L = TerraMath.JsHypot(dx, dz);
                    if (L == 0) L = 1;
                    Tc = new[] { f[0] + dx / L * .35, f[1] + .12, f[2] + dz / L * .35 };
                }
            }
            if (tt < TD && near && (Cry -= dt) <= 0)
            {
                Cry = .45 + Rand() * .4; double f = 1500 + Rand() * 500;
                Tone?.Invoke(f, .09, .005, "sawtooth", f * .7);
            }
            double end = TD + TC + 3;
            if (tt >= end) { if (Ok) Caught++; else Missed++; End(); return; }
            double[] g = Gull(tt), g2 = Gull(tt + .05), sk = SkuaAt(tt), sk2 = SkuaAt(tt + .05);
            double gf = tt < 6 ? 1 : Math.Max(0, 1 - (tt - 6) / .5), sf = tt < end - .5 ? 1 : (end - tt) / .5;
            if (gf > 0) Bird(0, g, g2, t, gf, tt < 6 ? 22 : 14);
            else Size(BodyM[0], 0);   // makeScale(0, 0, 0)
            Bird(1, sk, sk2, t, sf, tt > TD && tt < TD + TC ? 8 : 26);
            if (gf <= 0) { Size(WingM[0], 0); Size(WingM[1], 0); }
            GullShown = gf > 0; NB = 2; NW = 4;
            double[] fp = null; bool caught = Ok && tt >= TD + TC;
            if (caught)
            {
                fp = new[] { sk[0], sk[1] - .06, sk[2] };
                if (!Said && near) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
            }
            else if (!Splash)
            {
                var f = Fish(tt);
                if (f[1] <= WL) { Splash = true; Ripple?.Invoke(f[0], f[2]); if (near) Tone?.Invoke(520, .06, .01, "sine", 250); }
                else fp = f;
            }
            Fp = fp; NFish = fp != null ? 1 : 0;
            if (fp != null)
            {
                var q = tt < TD ? g2 : caught ? sk2 : Fish(tt + .05);
                Move(FishM, fp[0], fp[1], fp[2]); RotY(w1, Math.Atan2(q[0] - fp[0], q[2] - fp[2])); Mul(FishM, w1); Size(w1, 1.6); Mul(FishM, w1);
            }
        }
    }
}
