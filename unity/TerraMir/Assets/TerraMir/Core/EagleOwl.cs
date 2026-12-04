// The eagle owl of the Far land (step U432), the prototype's updateFil365 (FIL, filOk, filGround, filPerch, filLine, filStart, filEnd,
// filPos): at dusk and at night (eve over .3), with the Far land open, no rain or storm over .3 and the camera under 36, every
// 50 to 90 s (the first after 25; a failed try again after 8) it comes to the highest free cell of the Far land within 8 of the
// view (no water, building, thing, bridge or hidden cell; not within .7 of the spring's pool, step U425). It flies in from 6 away
// and 2.2 higher, from the one of twelve ways with the most room over the ground or the sea, and leaves 7 away by the best way at
// least 1.5 rad off the way in. It comes in 3.5 s (beating its wings, then gliding and flaring), sits 40 to 60 s facing the
// camera, hooting every 5 to 9 s (its white throat puffs and its head bows; two low notes near the view), turning its head up to
// 1.7 rad every 6 to 10 s, then leaves in 4 s, fading the last 1.5. It goes at once if the land closes or the view is over 24
// away. The chronicle the first time it hoots near the view. Looks and sound only: nothing is saved. Drawn 1.5 times as big:
// the body, the head with its unlit eyes, the throat and the two wings (while flying) as three.js matrices.
using System;

namespace TerraMir.Core
{
    public sealed class EagleOwl
    {
        public const string CHRON = "fil365";       // «На вершине скалы Дальней земли ухал филин»
        public const string SEEN_T = "На вершине скалы ухает филин";
        public const double IN = 3.5, OUT = 4;      // FIL_IN, FIL_OUT
        public const int THROAT_COL = 0xf2ece0;     // filT (MeshLambertMaterial)

        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamYaw = () => 0, CamPitch = () => 0;
        public Func<double[]> SpringC = () => null; // RDN.C: the spring's pool (x, z), or null
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;   // tone(f, dur, vol, type, end f, delay)
        public bool ReducedMotion;

        // FIL
        public bool On;
        public double Cool = 25, T, Stay = 45, HootT = 1.5, Hoot, Sw, Sw0, Sw1, SwU = 1, SwT = 4, Clr, Clr2, Yaw;
        public int N, Hoots, Turns;
        public string Why = "";
        public double[] P, A, D;                    // the perch, where it comes from, where it goes
        public bool Said;
        // drawn while Shown: the body at BM, the head and its eyes at HM, the throat at TM; the wings at WM[0] (left), WM[1] (right)
        // while Wings (filW.makeScale(0) otherwise)
        public bool Shown, Wings;
        public readonly double[] BM = new double[16], HM = new double[16], TM = new double[16];
        public readonly double[][] WM = { new double[16], new double[16] };
        readonly double[] tm = new double[16];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public EagleOwl(LandShape land, Lands lands, Construction sites, int seed = 365)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // filOk()
        public bool Ok() => lands.LandOpen(5) && Eve() > .3 && !(WetK() > .3) && CamDist() < 36;

        // gntSea(x, z)
        bool Sea(double x, double z) => land.Inb((int)Math.Floor(x), (int)Math.Floor(z)) && sites.WaterAt(Guide.CellAt(land, x, z));

        // filGround(x, z)
        public double Ground(double x, double z) => Sea(x, z) ? WaterY() : land.StandY(x, z);

        // filPerch(): the highest free cell of the Far land within 8 of the view (its height plus a little hash), or null
        public double[] Perch()
        {
            double[] best = null; double bh = -1e9, cx = CamX(), cz = CamZ();
            int ci = (int)Math.Floor(cx), cj = (int)Math.Floor(cz);
            var R = SpringC();
            for (int j = cj - 8; j <= cj + 8; j++)
                for (int i = ci - 8; i <= ci + 8; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 5 || sites.WaterAt(c) || land.Bld[c] != 0 || land.Obj[c] != 0 || land.BridgeAt[c] != 0 || lands.Hidden(c)) continue;
                    double x = i + .5, z = j + .5;
                    if (TerraMath.JsHypot(x - cx, z - cz) > 8) continue;
                    if (R != null && TerraMath.JsHypot(x - R[0], z - R[1]) < .7) continue;
                    double h = land.Heights[c] + TerraMath.Hash(i + 365, j) * .1;
                    if (h > bh) { bh = h; best = new[] { x, land.StandY(x, z), z }; }
                }
            return best;
        }

        // filLine(P, a, r, yA, inb2): the least room over the ground or the sea along the way (from .15 to .95 of it), -9 off the map
        public double Line(double[] P, double a, double r, double yA, bool way_in)
        {
            double ex = P[0] + Math.Sin(a) * r, ez = P[2] + Math.Cos(a) * r;
            if (!land.Inb((int)Math.Floor(ex), (int)Math.Floor(ez))) return -9;
            double clr = 9;
            for (double k = .15; k <= .95; k += .05)
            {
                double x = P[0] + (ex - P[0]) * k, z = P[2] + (ez - P[2]) * k;
                double y = way_in ? P[1] + (yA - P[1]) * Math.Pow(k, 1.2) : P[1] + (yA - P[1]) * k + .35 * Math.Sin(Math.PI * k);
                clr = Math.Min(clr, y - Ground(x, z));
            }
            return clr;
        }

        // filStart(): reasons busy, closed, noperch, noway, noway2
        public bool Start()
        {
            Why = "";
            if (On) { Why = "busy"; return false; }
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            var p = Perch();
            if (p == null) { Why = "noperch"; return false; }
            double ba = 0, bc = -9;
            for (int q = 0; q < 12; q++) { double a = q * .5236 + .2, c = Line(p, a, 6, p[1] + 2.2, true); if (c > bc) { bc = c; ba = a; } }
            if (bc < .15) { Why = "noway"; Clr = bc; return false; }
            double bb = 0, bd = -9, yD = 0;
            for (int q = 0; q < 12; q++)
            {
                double b = q * .5236 + .45;
                if (Math.Abs(Math.Atan2(Math.Sin(b - ba), Math.Cos(b - ba))) < 1.5) continue;
                double ex = p[0] + Math.Sin(b) * 7, ez = p[2] + Math.Cos(b) * 7;
                if (!land.Inb((int)Math.Floor(ex), (int)Math.Floor(ez))) continue;
                double y = Math.Max(p[1] + .6, Ground(ex, ez) + 1.2), c = Line(p, b, 7, y, false);
                if (c > bd) { bd = c; bb = b; yD = y; }
            }
            if (bd < .15) { Why = "noway2"; Clr2 = bd; return false; }
            On = true; T = 0; P = p;
            A = new[] { p[0] + Math.Sin(ba) * 6, p[1] + 2.2, p[2] + Math.Cos(ba) * 6 };
            D = new[] { p[0] + Math.Sin(bb) * 7, yD, p[2] + Math.Cos(bb) * 7 };
            Stay = 40 + Rand() * 20; HootT = 1.5; Hoot = 0; Sw = 0; Sw0 = 0; Sw1 = 0; SwU = 1; SwT = 4; Clr = bc; Clr2 = bd; Said = false;
            N++;
            return true;
        }

        // filEnd()
        void End() { On = false; Cool = 50 + Rand() * 40; Shown = Wings = false; }

        // filPos(T)
        public double[] Pos(double t)
        {
            double o = IN + Stay;
            if (t < IN)
            {
                double k = t / IN, e = 1 - (1 - k) * (1 - k);
                return new[] { A[0] + (P[0] - A[0]) * e, P[1] + (A[1] - P[1]) * Math.Pow(1 - e, 1.2), A[2] + (P[2] - A[2]) * e };
            }
            if (t < o) return (double[])P.Clone();
            double k2 = Math.Min(1, (t - o) / OUT);
            return new[] { P[0] + (D[0] - P[0]) * k2, P[1] + (D[1] - P[1]) * k2 + .35 * Math.Sin(Math.PI * k2), P[2] + (D[2] - P[2]) * k2 };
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
        static void Scale(double[] e, double x, double y, double z) => Make(e, x, 0, 0, 0, y, 0, 0, 0, z, 0, 0, 0);
        static void RotY(double[] e, double a) { double c = Math.Cos(a), s = Math.Sin(a); Make(e, c, 0, -s, 0, 1, 0, s, 0, c, 0, 0, 0); }
        static void RotX(double[] e, double a) { double c = Math.Cos(a), s = Math.Sin(a); Make(e, 1, 0, 0, 0, c, s, 0, -s, c, 0, 0, 0); }

        // updateFil365(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                if ((Cool -= dt) <= 0) { Cool = 8; if (Ok() && Start()) Cool = 0; }
                return;
            }
            if (!lands.LandOpen(5) || TerraMath.JsHypot(CamX() - P[0], CamZ() - P[2]) > 24) { End(); return; }
            double h = dt; T += h;
            double tt = T, o = IN + Stay, end = o + OUT;
            if (tt >= end) { End(); return; }
            bool near = TerraMath.JsHypot(CamX() - P[0], CamZ() - P[2]) < 12 && CamDist() < 32, sit = tt >= IN && tt < o;
            double m = ReducedMotion ? 0 : 1;
            if (sit)
            {
                if ((HootT -= h) <= 0)
                {
                    HootT = 5 + Rand() * 4; Hoot = .9; Hoots++;
                    if (near) { Tone?.Invoke(300, .2, .013, "sine", 285, 0); Tone?.Invoke(250, .55, .013, "sine", 232, .34); }
                    if (near && !Said)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                    }
                }
                if ((SwT -= h) <= 0)
                {
                    SwT = 6 + Rand() * 4; Sw0 = Sw;
                    if (Math.Abs(Sw) > .2) Sw1 = 0;
                    else { double sg = Rand() < .5 ? -1 : 1; Sw1 = sg * (.8 + Rand() * .9); }
                    SwU = 0; Turns++;
                }
            }
            if (Hoot > 0) Hoot = Math.Max(0, Hoot - h);
            if (SwU < 1) { SwU = Math.Min(1, SwU + h); Sw = Sw0 + (Sw1 - Sw0) * TerraMath.SStep(0, 1, SwU); }
            double[] p = Pos(tt), q = Pos(tt + .05);
            double yawC = CamYaw(), dist = CamDist(), pitchC = CamPitch();
            double cx = CamX() + Math.Sin(yawC) * dist * Math.Cos(pitchC), cz = CamZ() + Math.Cos(yawC) * dist * Math.Cos(pitchC);
            double yaw, pitch, fl = 0; bool wings = false;
            if (sit)
            {
                double ty = Math.Atan2(cx - p[0], cz - p[2]), da = ty - Yaw;
                while (da > Math.PI) da -= 2 * Math.PI;
                while (da < -Math.PI) da += 2 * Math.PI;
                Yaw += da * Math.Min(1, h * 1.5); yaw = Yaw; pitch = .15 * Math.Sin(Math.PI * Hoot / .9);
            }
            else
            {
                double vx = q[0] - p[0], vz = q[2] - p[2];
                yaw = TerraMath.JsHypot(vx, vz) > 1e-5 ? Math.Atan2(vx, vz) : Yaw; Yaw = yaw; wings = true;
                double k = tt < IN ? tt / IN : (tt - o) / OUT;
                pitch = tt < IN ? 1.2 * (1 - TerraMath.SStep(.8, 1, k)) : 1.2 * TerraMath.SStep(0, .15, k);
                fl = tt < IN ? (k < .45 ? .25 + .45 * Math.Sin(t * 7) * m : k > .85 ? .7 : .12) : (k < .35 ? .25 + .45 * Math.Sin(t * 7) * m : .12);
            }
            double fade = Math.Min(1, tt / 1) * Math.Min(1, (end - tt) / 1.5), S = 1.5 * fade, hp = .12 * Math.Sin(Math.PI * Hoot / .9);
            Move(BM, p[0] + TerraMath.Wdx(p[0], p[2]), p[1], p[2] + TerraMath.Wdz(p[0], p[2]));
            RotY(tm, yaw); Mul(BM, tm); RotX(tm, pitch); Mul(BM, tm); Scale(tm, S, S, S); Mul(BM, tm);
            Array.Copy(BM, HM, 16); Move(tm, 0, .235, 0); Mul(HM, tm); RotY(tm, sit ? Sw : 0); Mul(HM, tm); RotX(tm, hp); Mul(HM, tm);
            double pf = 1 + .7 * Math.Sin(Math.PI * Hoot / .9);
            Array.Copy(BM, TM, 16); Move(tm, 0, .2, .068); Mul(TM, tm); Scale(tm, 1.05 * pf, .6 * pf, .5 * pf); Mul(TM, tm);
            for (int sd = -1; sd <= 1; sd += 2)
            {
                var w = WM[sd > 0 ? 1 : 0];
                if (wings) { Array.Copy(BM, w, 16); Move(tm, sd * .07, .16, 0); Mul(w, tm); RotY(tm, sd > 0 ? fl : Math.PI - fl); Mul(w, tm); }
                else Scale(w, 0, 0, 0);
            }
            Shown = true; Wings = wings;
        }
    }
}
