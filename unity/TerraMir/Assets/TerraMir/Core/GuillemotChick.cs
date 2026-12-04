// A guillemot chick jumping off the Bird Island's cliff (step U430), the prototype's updateKrn363 (KRN, krnOk, krnJy, krnPath,
// krnStart, krnEnd, krnChick, krnFather, krnPut): every 30 to 55 s (the first after 20; tried again every 5 s), while the Bird
// Island is open, at dusk or dawn (eve .05 to .95), no rain or storm over .3, the camera under 40, the seabird colony (step U418)
// shown (over .5) and the view within 16 of it: of the colony's ledges within 12 of the view, nearest first, the first whose
// down-slope line reaches the sea within 4.5 and clears the ground by .06 (krnPath). The chick sits beside the ledge, walks to the
// edge between 2.5 and 3.3 s, waits, and jumps at 3.7 s (for .9 + .25 · the way to the water), wings whirring. The father waits on
// the water .35 beside the landing point (calls near the view), swims up beside the chick after the splash (1.4 s) and both swim
// out along the slope from 1.6 s after it for 6 s (fading in the last 2). Ends at once when the island closes or the view goes
// more than 26 from the colony. Peeps and a splash near the view; the chronicle once, on the splash near the view. Looks and sound
// only: nothing is saved. Drawn: the father, the chick and its two wings (1.55 times, warped like the land) as three.js matrices.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class GuillemotChick
    {
        public const string CHRON = "krn363";       // «На Птичьем острове кайрёнок спрыгнул с уступа в море к отцу»
        public const string SEEN_T = "Кайрёнок спрыгнул со скалы в море, отец ждал его внизу";
        public const double TW = 2.5, TE = 3.3, TJ = 3.7;   // KRN_W, KRN_E, KRN_J
        const int LAND = 6;
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Action<double, double> Ripple;       // ripple(x, z)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double> Tone;   // tone(f, dur, vol, type, end f)
        public bool ReducedMotion;

        // krnPath(sp): the way down from a ledge
        public sealed class Way { public double[] D, P, C0, E, W; public double YC, YE, Dist, Clr; }

        // KRN
        public bool On;                             // st 'on'
        public double Cool = 20, T, J = 1, Clr = 9, Dist, YC, YE, Peep, Call;
        public int N, Jumps;
        public string Why = "";
        public SeabirdColony.Spot Sp;
        public double[] C0, E, W, F0, D, Pv;        // the chick's seat, the edge, the landing point, the father's wait, the slope (x, z) and across it (KRN.p)
        public bool Splash, Said;
        // drawn (krnA.count NA, krnC.count NC, krnCW.count NCW, from the first frame after a start): the father at AM, the chick at CM,
        // its wings at CWM
        public int NA, NC, NCW;
        public readonly double[] AM = new double[16], CM = new double[16];
        public readonly double[][] CWM = { new double[16], new double[16] };
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly SeabirdColony colony;
        readonly double[] w1 = new double[16];

        public GuillemotChick(LandShape land, Lands lands, Construction sites, SeabirdColony colony, int seed = 363)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.colony = colony;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // gntSea(x, z)
        bool Sea(double x, double z) => land.Inb((int)Math.Floor(x), (int)Math.Floor(z)) && sites.WaterAt(Guide.CellAt(land, x, z));

        // krnOk()
        bool Okay() => lands.LandOpen(LAND) && Eve() > .05 && Eve() < .95 && !(WetK() > .3) && CamDist() < 40 && colony.K > .5 && colony.Spots != null
            && TerraMath.JsHypot(CamX() - colony.Cx, CamZ() - colony.Cz) < 16;

        // krnJy(k)
        double Jy(double k) => YE + (WaterY() - YE) * k * k + .3 * k * (1 - k);

        // krnPath(sp)
        public Way Path(SeabirdColony.Spot sp)
        {
            double[] d = { Math.Sin(sp.Ry), Math.Cos(sp.Ry) }, p = { Math.Cos(sp.Ry), -Math.Sin(sp.Ry) };
            double[] C = { sp.X + p[0] * .13, sp.Z + p[1] * .13 }, Ed = { C[0] + d[0] * .22, C[1] + d[1] * .22 };
            double r = 0; int wn = 0;
            for (double q = .3; q < 4.5 && wn < 3; q += .1)
            {
                if (Sea(Ed[0] + d[0] * q, Ed[1] + d[1] * q)) { if (wn == 0) r = q; wn++; }
                else wn = 0;
            }
            if (wn < 3) return null;
            double[] Wd = { Ed[0] + d[0] * (r + .25), Ed[1] + d[1] * (r + .25) };
            double yE = land.StandY(Ed[0], Ed[1]), WL = WaterY();
            if (yE < WL + .5) return null;
            double clr = 9;
            for (double k = 0; k <= .95; k += .025)
            {
                double x = Ed[0] + (Wd[0] - Ed[0]) * k, z = Ed[1] + (Wd[1] - Ed[1]) * k, y = yE + (WL - yE) * k * k + .3 * k * (1 - k), g = Sea(x, z) ? WL : land.StandY(x, z);
                if (k > .05) clr = Math.Min(clr, y - g);
            }
            if (clr < .06) return null;
            return new Way { D = d, P = p, C0 = C, E = Ed, W = Wd, YC = land.StandY(C[0], C[1]), YE = yE, Dist = r + .25, Clr = clr };
        }

        // krnStart(): 1 when a chick is about to jump, else 0 (Why: busy, closed, nocolony, nopath)
        public int Start()
        {
            Why = "";
            if (On) { Why = "busy"; return 0; }
            if (!lands.LandOpen(LAND)) { Why = "closed"; return 0; }
            if (colony.Spots == null || colony.Spots.Count == 0) { Why = "nocolony"; return 0; }
            double cx = CamX(), cz = CamZ();
            var L = colony.Spots.Select(sp => new { dd = TerraMath.JsHypot(sp.X - cx, sp.Z - cz), sp }).Where(q => q.dd < 12).OrderBy(q => q.dd).ToList();   // a stable sort, as the JS
            Way P = null; SeabirdColony.Spot S = null;
            foreach (var q in L) { P = Path(q.sp); if (P != null) { S = q.sp; break; } }
            if (P == null) { Why = "nopath"; return 0; }
            D = P.D; Pv = P.P; C0 = P.C0; E = P.E; W = P.W; YC = P.YC; YE = P.YE; Dist = P.Dist; Clr = P.Clr;
            On = true; T = 0; Sp = S; J = .9 + .25 * P.Dist; F0 = new[] { P.W[0] + P.P[0] * .35 + P.D[0] * .3, P.W[1] + P.P[1] * .35 + P.D[1] * .3 };
            Splash = false; Said = false; Peep = .3; Call = .8; N++;
            return 1;
        }

        // krnEnd()
        void End() { On = false; Cool = 30 + Rand() * 25; NA = NC = NCW = 0; }

        // krnTl()
        double Tl() => TJ + J;

        // krnChick(T): [x, y, z]
        double[] Chick(double t)
        {
            double WL = WaterY(), tl = Tl(), to = tl + 1.6;
            if (t < TW) return new[] { C0[0], YC, C0[1] };
            if (t < TE)
            {
                double k = TerraMath.SStep(0, 1, (t - TW) / (TE - TW)), x = C0[0] + (E[0] - C0[0]) * k, z = C0[1] + (E[1] - C0[1]) * k;
                return new[] { x, land.StandY(x, z), z };
            }
            if (t < TJ) return new[] { E[0], YE, E[1] };
            if (t < tl) { double k = (t - TJ) / J; return new[] { E[0] + (W[0] - E[0]) * k, Jy(k), E[1] + (W[1] - E[1]) * k }; }
            double u = Math.Max(0, t - to);
            return new[] { W[0] + D[0] * .25 * u, WL + .004, W[1] + D[1] * .25 * u };
        }

        double[] Cir(double t2) => new[] { F0[0] + Math.Cos(.5 * t2) * .08, F0[1] + Math.Sin(.5 * t2) * .08 };

        // krnFather(T): [x, y, z]
        double[] Father(double t)
        {
            double WL = WaterY(), tl = Tl(), to = tl + 1.6;
            if (t < tl) { var q = Cir(t); return new[] { q[0], WL + .006, q[1] }; }
            if (t < to)
            {
                var a = Cir(tl); double k = TerraMath.SStep(0, 1, (t - tl) / 1.4), bx = W[0] + D[0] * .07 + Pv[0] * .13, bz = W[1] + D[1] * .07 + Pv[1] * .13;
                return new[] { a[0] + (bx - a[0]) * k, WL + .006, a[1] + (bz - a[1]) * k };
            }
            double u = t - to;
            return new[] { W[0] + D[0] * (.07 + .25 * u) + Pv[0] * .13, WL + .006, W[1] + D[1] * (.07 + .25 * u) + Pv[1] * .13 };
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

        // the body at P (warped) turned and tilted, 1.55 · fade
        void Body(double[] m, double[] P, double yaw, double pitch, double fade)
        {
            double S = 1.55 * fade;
            Move(m, P[0] + TerraMath.Wdx(P[0], P[2]), P[1], P[2] + TerraMath.Wdz(P[0], P[2])); RotY(w1, yaw); Mul(m, w1); RotX(w1, pitch); Mul(m, w1); Size(w1, S); Mul(m, w1);
        }

        // krnPut(mesh, i, P, Q, fade, pitch, fallback): the heading toward Q (fallback when there) is returned
        double Put(double[] m, double[] P, double[] Q, double fade, double pitch, double fallback)
        {
            double vx = Q[0] - P[0], vz = Q[2] - P[2], yaw = TerraMath.JsHypot(vx, vz) > 1e-4 ? Math.Atan2(vx, vz) : fallback;
            Body(m, P, yaw, pitch, fade);
            return yaw;
        }

        // updateKrn363(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                if ((Cool -= dt) <= 0) { Cool = 5; if (Okay() && Start() != 0) Cool = 0; }
                return;
            }
            if (!lands.LandOpen(LAND) || TerraMath.JsHypot(CamX() - colony.Cx, CamZ() - colony.Cz) > 26) { End(); return; }
            T += dt;
            double tt = T, tl = Tl(), to = tl + 1.6, end = to + 6;
            if (tt >= end) { End(); return; }
            bool near = TerraMath.JsHypot(CamX() - W[0], CamZ() - W[1]) < 14 && CamDist() < 36;
            double fade = Math.Min(1, tt / .6) * Math.Min(1, (end - tt) / 2), mo = ReducedMotion ? 0 : 1, ry = Sp.Ry;
            if (tt >= tl && !Splash)
            {
                Splash = true; Jumps++; Ripple?.Invoke(W[0], W[1]);
                if (near)
                {
                    Tone?.Invoke(620, .08, .01, "sine", 210);
                    if (!Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                }
            }
            if (near)
            {
                if (tt < tl + 1 && (Peep -= dt) <= 0) { Peep = .45 + Rand() * .45; double f = 2900 + Rand() * 500; Tone?.Invoke(f, .07, .004, "sine", f * 1.12); }
                if (tt < to + 2 && (Call -= dt) <= 0) { Call = 1.2 + Rand() * .8; Tone?.Invoke(175 + Rand() * 30, .32, .007, "sawtooth", 150); }
            }
            double[] c = Chick(tt), c2 = Chick(tt + .04), fa = Father(tt), fa2 = Father(tt + .04);
            bool jump = tt >= TJ && tt < tl;
            double cy = Put(CM, c, c2, fade, jump ? -.25 : 0, ry);
            Put(AM, fa, fa2, fade, 0, ry + Math.PI);
            bool flut = jump || tt >= TE - .2 && tt < TJ || tt < TW && Math.Sin(tt * 1.7) > .75;
            double fl = flut ? .15 + .75 * Math.Sin(t * 34) * mo + (mo != 0 ? 0 : .4) : -.05;
            foreach (int sd in new[] { -1, 1 })
            {
                var n = CWM[sd > 0 ? 1 : 0];
                Body(n, c, cy, jump ? -.25 : 0, fade);
                Move(w1, sd * .026, .03, 0); Mul(n, w1); RotY(w1, sd > 0 ? 0 : Math.PI); Mul(n, w1); RotZ(w1, fl); Mul(n, w1);
            }
            NA = NC = 1; NCW = 2;
        }
    }
}
