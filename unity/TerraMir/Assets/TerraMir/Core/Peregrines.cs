// The peregrines' food pass over the Bird Island (step U437), the prototype's updatePrg372 (PRG, prgOk, prgGround, prgBez,
// prgPerch, prgPaths, prgStart, prgEnd, prgMale, prgFemale, prgBird, prgHead): every 70 to 120 s (the first after 30; tried again
// every 15 s) while the Bird Island is open, eve under .8, no rain or storm over .3, the camera under 45 and the view within 18 of
// the island's middle. The female sits on the highest free cell of the island (P: not water, no building, object or bridge); Q is
// 1.2 from it toward the view and 2.4 up; the male's heading runs across the view (either way, then turned up to 1 rad until both
// flight paths keep .25 over the ground or the sea). The male flies in from 7 behind Q (.8 higher) to Q in 4 s with prey in his
// feet, calling, glides on to D (.24 on) and drops it at 4.35 s; it falls .69 (gravity 3) to her feet at F0 (.9 under D). The
// female leaves P at 2.4 s on a curve to F0 by 5 s, rolls belly up from 4.75 s, catches it, rolls back by 5.4 s and flies back
// to P by 9 s, eats on the crag till 24 s and fades by 25 s. After the drop the male circles the island (.55 rad/s at 2.2 to 3.5
// from its middle) till 15 s and flies out to sea, fading by 18 s. The chronicle once on the catch near the view. Looks and sound
// only: nothing is saved. Drawn: the two birds (2.2 times, the female 1.15 more), their four wings and the prey as three.js
// matrices.
using System;

namespace TerraMir.Core
{
    public sealed class Peregrines
    {
        public const string CHRON = "prg372";       // «Над Птичьим островом сапсаны передавали добычу в воздухе»
        public const string SEEN_T = "Сапсан бросил добычу, а самка перевернулась в воздухе и поймала её";
        public const double DROP = 4.35, G = 3, FALL = .69, END = 25;   // PRG_DROP, PRG_G, PRG_FALL, PRG_END
        public static readonly double CATCH = DROP + Math.Sqrt(2 * FALL / G);   // PRG_CATCH
        const int LAND = 6;
        const double CX = 61.4, CZ = 87;            // LANDS[6]: the Bird Island's middle (skuC)
        static readonly double[] TURNS = { 0, Math.PI, .5, Math.PI + .5, -.5, Math.PI - .5, 1, Math.PI + 1, -1, Math.PI - 1 };

        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamYaw = () => .19, CamPitch = () => .72;   // cam
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;   // tone(f, dur, vol, type, end f, delay)
        public bool ReducedMotion;

        // PRG: on (st 'on'), the cool-down, the clock, the perch P, Q, the drop D, the catch F0, the male's start E, the island's
        // middle C (x, z), the male's heading Mh (x, z), the female's curves out (P, Fc1, Fc2, F0) and back (F0, Rc1, Rc2, P), the
        // male's circle (radius R, speed W, start angle A0), the passes, catches and calls, the call clock, hold, said, why the last
        // start failed (busy, closed, noperch, noway), the paths' clearances, caught, where the prey, the female and the male are
        // and the female's last heading in flight (fy)
        public bool On, Hold, Said, Caught;
        public double Cool = 30, T, R, W = .55, A0, CallT, Clr, Clr2, Fy;
        public int N, Catches, Calls;
        public string Why = "";
        public double[] P, Q, D, F0, E, C, Mh, Fc1, Fc2, Rc1, Rc2, Prey, Fp, Mp;
        // drawn (prgB.count NB 2, prgW.count NW 4, from the first frame of a pass after its start): the male at BodyM[0] and the
        // female at BodyM[1] (the male scaled to nothing from 18 s), their wings at WingM (the male's 0 and 1), and, while NPrey is 1,
        // the prey at PreyM
        public int NB, NW, NPrey;
        public readonly double[][] BodyM = { new double[16], new double[16] }, WingM = { new double[16], new double[16], new double[16], new double[16] };
        public readonly double[] PreyM = new double[16];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;
        readonly double[] w1 = new double[16], w2 = new double[16];

        public Peregrines(LandShape land, Lands lands, Construction sites, int seed = 372)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // prgOk()
        bool Okay() => lands.LandOpen(LAND) && Eve() < .8 && !(WetK() > .3) && CamDist() < 45 && TerraMath.JsHypot(CamX() - CX, CamZ() - CZ) < 18;

        // prgGround(x, z): the ground or the sea under a warped point
        public double Ground(double x, double z)
        {
            double gx = x - TerraMath.Wdx(x, z), gz = z - TerraMath.Wdz(x, z); int i = (int)Math.Floor(gx), j = (int)Math.Floor(gz);
            if (!land.Inb(i, j)) return WaterY();
            int c = land.Idx(i, j);
            return sites.WaterAt(c) ? WaterY() : land.StandY(gx, gz);
        }

        // prgBez(a, b, c, d, k)
        static double[] Bez(double[] a, double[] b, double[] c, double[] d, double k)
        {
            double u = 1 - k; var r = new double[3];
            for (int i = 0; i < 3; i++) r[i] = u * u * u * a[i] + 3 * u * u * k * b[i] + 3 * u * k * k * c[i] + k * k * k * d[i];
            return r;
        }

        // prgPerch(): the highest free cell of the island, the first in reading order among equals; -1 when none
        public int Perch()
        {
            int best = -1, bh = -99;
            for (int j = 0; j < land.H; j++)
                for (int i = 0; i < land.W; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != LAND || sites.WaterAt(c) || land.Bld[c] != 0 || land.Obj[c] != 0 || land.BridgeAt[c] != 0 || lands.Hidden(c)) continue;
                    if (land.Heights[c] > bh) { bh = land.Heights[c]; best = c; }
                }
            return best;
        }

        // prgPaths(): the male's start E, the drop D, the catch F0, the female's control points and the paths' clearances
        sealed class Way { public double[] E, D, F0, Fc1, Fc2, Rc1, Rc2, Mh; public double Clr, Clr2; public bool Bad; }
        Way Paths()
        {
            var w = new Way { Mh = Mh };
            w.E = new[] { Q[0] - Mh[0] * 7, Q[1] + .8, Q[2] - Mh[1] * 7 }; w.D = new[] { Q[0] + Mh[0] * .24, Q[1], Q[2] + Mh[1] * .24 };
            w.F0 = new[] { w.D[0], w.D[1] - .9, w.D[2] };
            w.Fc1 = new[] { P[0], P[1] + 1.2, P[2] }; w.Fc2 = new[] { w.F0[0] - Mh[0] * 1.2, w.F0[1] - .3, w.F0[2] - Mh[1] * 1.2 };
            w.Rc1 = new[] { w.F0[0] + Mh[0], w.F0[1] + .3, w.F0[2] + Mh[1] }; w.Rc2 = new[] { P[0], P[1] + .8, P[2] };
            double clr = 9, clr2 = 9;
            for (int q = 3; q <= 18; q++)
            {
                double k = q / 20.0; var a = Bez(P, w.Fc1, w.Fc2, w.F0, k); var b = Bez(w.F0, w.Rc1, w.Rc2, P, k * .94);
                clr = Math.Min(clr, Math.Min(a[1] - Ground(a[0], a[2]), b[1] - Ground(b[0], b[2])));
            }
            for (int q = 0; q <= 20; q++)
            {
                double k = q / 20.0, x = w.E[0] + (Q[0] - w.E[0]) * k, y = w.E[1] + (Q[1] - w.E[1]) * k, z = w.E[2] + (Q[2] - w.E[2]) * k;
                clr2 = Math.Min(clr2, y - Ground(x, z));
            }
            w.Clr = clr; w.Clr2 = clr2; return w;
        }

        // prgStart()
        public int Start()
        {
            Why = "";
            if (On) { Why = "busy"; return 0; }
            if (!lands.LandOpen(LAND)) { Why = "closed"; return 0; }
            int c = Perch();
            if (c < 0) { Why = "noperch"; return 0; }
            double gx = c % land.W + .5, gz = Math.Floor((double)c / land.W) + .5;
            var p = new[] { gx + TerraMath.Wdx(gx, gz), land.StandY(gx, gz) + .14, gz + TerraMath.Wdz(gx, gz) };
            double cp = Math.Cos(CamPitch()), cx = CamX() + Math.Sin(CamYaw()) * CamDist() * cp, cz = CamZ() + Math.Cos(CamYaw()) * CamDist() * cp;
            double vx = cx - p[0], vz = cz - p[2], vl = TerraMath.JsHypot(vx, vz);
            if (vl == 0) vl = 1;
            vx /= vl; vz /= vl;
            var q = new[] { p[0] + vx * 1.2, p[1] + 2.4, p[2] + vz * 1.2 }; double bas = Math.Atan2(vz, -vx);
            Way best = null;
            foreach (double da in TURNS)
            {
                double a = bas + da; P = p; Q = q; Mh = new[] { Math.Sin(a), Math.Cos(a) };
                var r = Paths();
                if (r.Clr >= .25 && r.Clr2 >= .25) { best = r; break; }
                if (best == null || Math.Min(r.Clr, r.Clr2) > Math.Min(best.Clr, best.Clr2)) { best = r; best.Bad = true; }
            }
            if (best.Bad) { Why = "noway"; P = null; return 0; }
            double R0 = Math.Max(2.2, Math.Min(3.5, TerraMath.JsHypot(best.D[0] - CX, best.D[2] - CZ))), a0 = Math.Atan2(best.D[2] - CZ, best.D[0] - CX);
            double tx = -Math.Sin(a0), tz = Math.Cos(a0);
            On = true; T = 0; Mh = best.Mh; E = best.E; D = best.D; F0 = best.F0; Fc1 = best.Fc1; Fc2 = best.Fc2; Rc1 = best.Rc1; Rc2 = best.Rc2;
            Clr = best.Clr; Clr2 = best.Clr2; C = new[] { CX, CZ }; R = R0; A0 = a0; W = (tx * best.Mh[0] + tz * best.Mh[1]) >= 0 ? .55 : -.55;
            Caught = false; Said = false; CallT = .5; Prey = Fp = Mp = null; N++;
            return 1;
        }

        // prgEnd()
        void End() { On = false; Cool = 70 + Rand() * 50; Hold = false; NB = NW = NPrey = 0; }

        // G.prgNow(): a pass now (an ongoing one is ended first); 1, or why not
        public string Now() { Cool = 0; if (On) End(); return Start() != 0 ? "1" : Why; }

        // prgMale(T)
        public double[] Male(double t)
        {
            if (t < 4)
            {
                double k = t / 4, e = k * (2 - k) * .35 + k * .65;
                return new[] { E[0] + (Q[0] - E[0]) * e, E[1] + (Q[1] - E[1]) * e + .15 * Math.Sin(Math.PI * k), E[2] + (Q[2] - E[2]) * e };
            }
            if (t < DROP) { double k = (t - 4) / (DROP - 4); return new[] { Q[0] + (D[0] - Q[0]) * k, Q[1], Q[2] + (D[2] - Q[2]) * k }; }
            double tc = Math.Min(t, 15) - DROP, a = A0 + W * tc / R * 2.2, y = D[1] + .2 * Math.Min(1, tc / 2);
            double px = C[0] + Math.Cos(a) * R, pz = C[1] + Math.Sin(a) * R, bl = Math.Min(1, tc / 1.2);
            var qq = new[] { D[0] + (px - D[0]) * bl, D[1] + (y - D[1]) * bl, D[2] + (pz - D[2]) * bl };
            if (t <= 15) return qq;
            double kk = t - 15;
            return new[] { qq[0] + Math.Cos(a) * kk * 1.6, qq[1] + kk * .35, qq[2] + Math.Sin(a) * kk * 1.6 };
        }

        // prgFemale(T)
        public double[] Female(double t)
        {
            if (t < 2.4) return (double[])P.Clone();
            if (t < 5) return Bez(P, Fc1, Fc2, F0, TerraMath.SStep(0, 1, (t - 2.4) / 2.6) * .15 + ((t - 2.4) / 2.6) * .85);
            if (t < 5.4) return (double[])F0.Clone();
            if (t < 9) return Bez(F0, Rc1, Rc2, P, TerraMath.SStep(0, 1, (t - 5.4) / 3.6));
            return (double[])P.Clone();
        }

        // prgHead(f, T, dt): the heading and pitch along a path, null when it does not move sideways
        static double[] Head(Func<double, double[]> f, double t, double dt)
        {
            double[] q = f(t + dt), p = f(t); double vx = q[0] - p[0], vy = q[1] - p[1], vz = q[2] - p[2], hs = TerraMath.JsHypot(vx, vz);
            return hs < 1e-5 ? null : new[] { Math.Atan2(vx, vz), -Math.Atan2(vy, hs) * .8 };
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
        static void Size(double[] e, double x, double y, double z) => Make(e, x, 0, 0, 0, y, 0, 0, 0, z, 0, 0, 0);
        static void RotY(double[] e, double a) { double c = Math.Cos(a), s = Math.Sin(a); Make(e, c, 0, -s, 0, 1, 0, s, 0, c, 0, 0, 0); }
        static void RotX(double[] e, double a) { double c = Math.Cos(a), s = Math.Sin(a); Make(e, 1, 0, 0, 0, c, s, 0, -s, c, 0, 0, 0); }
        static void RotZ(double[] e, double a) { double c = Math.Cos(a), s = Math.Sin(a); Make(e, c, s, 0, -s, c, 0, 0, 0, 1, 0, 0, 0); }

        // prgBird(i, p, yaw, pitch, roll, sw, fz, S, fold): the body and its two wings (folded on the crag)
        void Bird(int i, double[] p, double yaw, double pitch, double roll, double sw, double fz, double S, bool fold)
        {
            var m = BodyM[i];
            Move(m, p[0], p[1], p[2]); RotY(w1, yaw); Mul(m, w1); RotX(w1, pitch); Mul(m, w1); RotZ(w1, roll); Mul(m, w1); Size(w1, S, S, S); Mul(m, w1);
            for (int sd = -1; sd <= 1; sd += 2)
            {
                var n = WingM[i * 2 + (sd > 0 ? 1 : 0)];
                Array.Copy(m, n, 16);
                Move(w2, sd * (fold ? .012 : .025), fold ? .034 : .02, .01); Mul(n, w2); RotY(w2, sd > 0 ? sw : Math.PI - sw); Mul(n, w2);
                if (fold) { RotX(w2, sd * .25); Mul(n, w2); Size(w2, .45, 1, .8); Mul(n, w2); }
                RotZ(w2, fz); Mul(n, w2);
            }
        }

        // updatePrg372(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                if ((Cool -= dt) <= 0) { Cool = 15; if (Okay() && Start() != 0) Cool = 0; }
                return;
            }
            if (!lands.LandOpen(LAND) || TerraMath.JsHypot(CamX() - CX, CamZ() - CZ) > 26 || CamDist() > 60) { End(); return; }
            double h = Hold ? 0 : dt; T += h;
            double tt = T, m = ReducedMotion ? 0 : 1; bool near = TerraMath.JsHypot(CamX() - P[0], CamZ() - P[2]) < 16 && CamDist() < 40;
            if (tt >= END) { End(); return; }
            if (tt < 4.5 && (CallT -= h) <= 0)
            {
                CallT = 1.4 + Rand(); Calls++;
                if (near) for (int q = 0; q < 4; q++) Tone?.Invoke(2300 + Rand() * 200, .05, .006, "square", 2000, q * .09);
            }
            double fade = Math.Min(1, tt / .6) * Math.Max(0, Math.Min(1, (END - tt) / 1)), mfade = Math.Max(0, Math.Min(1, (18 - tt) / 1.5)), S = 2.2;
            // the male
            var mp = Male(tt); Mp = mp;
            if (tt < 18)
            {
                var hd = Head(Male, tt, .04) ?? new double[] { 0, 0 }; bool gl = tt > 4 && tt < 15 && Math.Sin(t * .9) > -.2;
                Bird(0, mp, hd[0], hd[1], tt > DROP && tt < 15 ? -.35 * Math.Sign(W) : 0, 0, gl ? .08 + .03 * Math.Sin(t * 2) * m : .15 + .55 * Math.Sin(t * 15) * m, S * mfade + .001, false);
            }
            else { Size(BodyM[0], 0, 0, 0); Size(WingM[0], 0, 0, 0); Size(WingM[1], 0, 0, 0); }
            // the female
            var fp = Female(tt); Fp = fp; double roll = 0, sw = 0, fz = .1, yaw = 0, pitch = 0, SF = S * 1.15 * fade;
            if (tt < 2.4 || tt >= 9)
            {
                sw = 1.45; fz = 0; yaw = Math.Atan2(Q[0] - P[0], Q[2] - P[2]);
                pitch = tt >= 9.3 && tt < 23 ? .05 + .2 * Math.Max(0, Math.Sin(t * 5)) * m : -.6;
            }
            else
            {
                var hd = Head(Female, tt, .04);
                if (hd != null) { yaw = hd[0]; pitch = hd[1]; Fy = yaw; } else yaw = Fy;
                fz = .15 + .55 * Math.Sin(t * 14 + 1) * m;
                if (tt >= 4.75 && tt < 5.4)
                {
                    roll = tt < 5 ? Math.PI * TerraMath.SStep(0, 1, (tt - 4.75) / .25) : tt < 5.1 ? Math.PI : Math.PI * (1 - TerraMath.SStep(0, 1, (tt - 5.1) / .3));
                    fz = .1;
                }
                if (tt > 8.4) { pitch = -.6 * (tt - 8.4) / .6; fz = .2 + .6 * Math.Sin(t * 18) * m; }
            }
            Bird(1, fp, yaw, pitch, roll, sw, fz, SF, sw > 1);
            NB = 2; NW = 4;
            // the prey
            double[] pp = null; double ps = 1;
            if (tt < DROP) pp = new[] { mp[0], mp[1] - .11, mp[2] };
            else if (!Caught)
            {
                double tf = tt - DROP; pp = new[] { D[0], D[1] - .11 - .5 * G * tf * tf, D[2] };
                if (tt >= CATCH)
                {
                    Caught = true; Catches++;
                    if (near)
                    {
                        Tone?.Invoke(1700, .06, .012, "square", 1300, 0);
                        if (!Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.4f); }
                    }
                }
            }
            if (Caught)
            {
                if (tt < 9) pp = new[] { fp[0], fp[1] + (Math.Cos(roll) > 0 ? -.1 : .1), fp[2] };
                else { pp = new[] { fp[0] + Math.Sin(yaw) * .2, fp[1] - .11, fp[2] + Math.Cos(yaw) * .2 }; ps = Math.Max(.3, 1 - (tt - 9) / 16); }
            }
            Prey = pp;
            if (pp != null && fade > 0)
            {
                double s = S * ps * fade;
                Move(PreyM, pp[0], pp[1], pp[2]); RotY(w1, Caught && tt >= 9 ? yaw : Math.Atan2(Mh[0], Mh[1])); Mul(PreyM, w1); Size(w1, s, s, s); Mul(PreyM, w1);
                NPrey = 1;
            }
            else NPrey = 0;
        }
    }
}
