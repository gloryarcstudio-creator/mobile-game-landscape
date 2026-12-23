// The cuckoo chick (step U528), the prototype's updateKkn303: by day in summer, not in rain or a storm, with the camera within 44, a
// big cuckoo chick lands on a boulder within 9 of the view (380 s in, then 12 to 17 minutes after each visit; every 40 s while
// there is no place) and a small warbler feeds it twice. The site as the crow's (BoulderPerch): a boulder on the screen, not another
// scene's, with nobody within 3, the bear further than 7, the magpies' dog further than 4, nothing tall toward the camera and a top
// at least .15 up; the chick sits side-on to the view. One clock runs over ten states: land (1.6 s), sit (2), bring (1.8, the
// warbler flies in from in front with a caterpillar, the chick gapes and shivers its wings), feed (1.6), go (1.2), bring2 (1.8, it
// comes back from behind and lands on the chick's crown), feed2 (1.8, bent down into the gape), go2 (1.2), sit2 (1.5) and fly (2,
// the chick flies off). A bear within 3.5 ends it, so does clearing the rock. The first feed near the view goes into the
// chronicle, with a message. Looks only: the begging calls and the whirr are not ported (the calls' timer and pitches still draw
// from the generator), nothing is saved. Everything is given as three.js matrices (16 numbers, column by column, prototype
// coordinates).
using System;

namespace TerraMir.Core
{
    public sealed class CuckooChick : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public Action<double, double, double, double, double> Rustle { get; set; }
        public const string CHRON = "kkn1";         // «Камышевка впервые кормила кукушонка на валуне»
        public const string SAY = "Камышевка кормит кукушонка";
        public const double CS = 1.5, WS = 2;       // KKN_CS, KKN_WS
        static readonly string[] SEQ = { "land", "sit", "bring", "feed", "go", "bring2", "feed2", "go2", "sit2", "fly" };
        static readonly double[] DUR = { 1.6, 2, 1.8, 1.6, 1.2, 1.8, 1.8, 1.2, 1.5, 2 };
        static readonly double[] T0 = new double[SEQ.Length];   // KKN_T
        static readonly double[] NUDGE = { 0, -.06, .06 };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<bool> Season;                   // summer, no snow (null: yes)
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<double, double, double, bool> FolkNear;      // a resident within r of (x, z)
        public Func<double, double, double, bool> BearWithin;    // the bear is out and within r of (x, z)
        public Func<double, double, bool> Busy;     // the magpies' dog within 4 of (x, z)
        public Func<int, bool> Taken;               // another boulder scene is on this cell
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public readonly BoulderPerch Perch;

        static CuckooChick() { double T = 0; for (int k = 0; k < SEQ.Length; k++) { T0[k] = T; T += DUR[k]; } }

        // KKN
        public string St = "off", Why = "";
        public int I = -1, C = -1, N, Snd;
        public double Cool = 380, U, Dur = 1, CY, Ua, Gy, Ch;
        public bool Said;
        public double[] W = new double[2], Pw = new double[3];
        // drawn: the chick (ChickM) when ChickShown, its gape (GapeM) when GapeShown, its wings (ChickWingM, the second mirrored)
        // when ChickWings; the warbler (BirdM, the hunting sparrow's mesh) when BirdShown, its wings (BirdWingM) when BirdWings, the
        // caterpillar (FoodM) when FoodShown
        public bool ChickShown, GapeShown, ChickWings, BirdShown, BirdWings, FoodShown;
        public readonly double[] ChickM = new double[16], GapeM = new double[16], BirdM = new double[16], FoodM = new double[16];
        public readonly double[][] ChickWingM = { new double[16], new double[16] }, BirdWingM = { new double[16], new double[16] };
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public CuckooChick(LandShape land, Lands lands, Construction sites, int seed = 303)
        {
            this.land = land; this.lands = lands; this.sites = sites; Perch = new BoulderPerch(land, lands, sites);
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // kknOk()
        public bool Ok() => (Season == null || Season()) && (Eve != null ? Eve() : 0) < .6 && !((WetK != null ? WetK() : 0) > .1) && CamDist() < 44;

        bool NearCam(int c) => TerraMath.JsHypot(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;

        // kknStart(false)
        bool Start()
        {
            Why = "";
            double tx = CamX(), tz = CamZ(), dx = CamPX() - tx, dz = CamPZ() - tz, l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double ux = dx / l, uz = dz / l, ua = Math.Atan2(ux, uz);
            const int RR = 9;
            int ci = (int)Math.Floor(tx), cj = (int)Math.Floor(tz), bc = -1;
            double bk = 1e9; double[] bP = null;
            for (int j = cj - RR; j <= cj + RR; j++)
                for (int i = ci - RR; i <= ci + RR; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (land.Obj[c] != Flora.T_BOULDER || lands.Hidden(c) || sites.WaterAt(c) || Taken != null && Taken(c)) continue;
                    double cx = i + .5, cz = j + .5;
                    if (TerraMath.JsHypot(cx - tx, cz - tz) > RR) continue;
                    if (FolkNear != null && FolkNear(cx, cz, 3) || BearWithin != null && BearWithin(cx, cz, 7) || Busy != null && Busy(cx, cz)) continue;
                    if (Project != null)
                    {
                        var v = Project(cx, land.CurY[c], cz);
                        if (v[2] >= 1 || Math.Abs(v[0]) > .6 || Math.Abs(v[1]) > .55) continue;
                    }
                    if (!Perch.Clear(cx, cz, ux, uz, c)) continue;
                    Perch.PlaceRock(i, j, out double ox, out double oz, out double os, out double oth, out double owx, out double owz, out double ogy);
                    double offx = -.1 * os * Math.Cos(oth), offz = .1 * os * Math.Sin(oth);
                    double[] Pp = null;
                    foreach (double ddx in NUDGE)
                        foreach (double ddz in NUDGE)
                        {
                            double x = ox + offx + ddx, z = oz + offz + ddz, y = Perch.Top(x + owx, z + owz, ogy);
                            if (y > -50 && (Pp == null || y > Pp[2] + .005)) Pp = new[] { x, z, y };
                        }
                    if (Pp == null || Pp[2] - ogy < .15) continue;
                    double k = TerraMath.JsHypot(cx - tx, cz - tz) + TerraMath.Hash(i + 29, j + 83) * 2;
                    if (k < bk) { bk = k; bc = c; bP = Pp; }
                }
            if (bc < 0) { Why = "nosite"; return false; }
            {
                int i = bc % land.W, j = bc / land.W;
                double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1);
                double ox = i + .5 + (r1 - .5) * .36, oz = j + .5 + (r2 - .5) * .36;
                C = bc; W = new[] { TerraMath.Wdx(ox, oz), TerraMath.Wdz(ox, oz) }; Gy = land.SampleY(ox, oz) - .012;
                Pw = new[] { bP[0] + W[0], bP[2], bP[1] + W[1] };
                CY = ua + (Rand() < .5 ? 1.57 : -1.57); Ua = ua; Said = false; Ch = 0; Snd = 0; I = -1;
            }
            N++;
            Next();
            return true;
        }

        // kknNext()
        void Next()
        {
            I++;
            if (I >= SEQ.Length) { End(); return; }
            St = SEQ[I]; U = 0; Dur = DUR[I];
        }

        // kknEnd()
        void End() { St = "off"; I = -1; Cool = 700 + Rand() * 300; ChickShown = GapeShown = ChickWings = BirdShown = BirdWings = FoodShown = false; }

        // kknClock()
        public double Clock() => T0[Math.Max(0, I)] + U;

        static double Lerp(double a, double b, double k) => a + Math.Atan2(Math.Sin(b - a), Math.Cos(b - a)) * k;   // glhL
        static double SS(double a, double b, double x) => TerraMath.SStep(a, b, x);

        // kknChickAt(st, u, dur, t): x, y, z, yaw, pitch, gape 0..1, wing angle (NaN: folded), size
        public double[] ChickPose(string st, double u, double dur, double t)
        {
            double e = Math.Min(1, u / dur), cY = CY, no = double.NaN;
            bool m = !ReducedMotion;
            double sh = m ? -.5 + .18 * Math.Sin(t * 38) : -.5, bob = m ? .006 * Math.Abs(Math.Sin(t * 14)) : 0, fl = m ? .8 * Math.Sin(t * 20) : .4;
            var P = Pw;
            if (st == "land")
            {
                double k = SS(0, 1, Math.Min(1, e / .85)), f0 = Math.Sin(cY), f1 = Math.Cos(cY), a0 = P[0] - f0 * 2.2, a1 = P[1] + 1, a2 = P[2] - f1 * 2.2;
                return new[] { a0 + (P[0] - a0) * k, a1 + (P[1] - a1) * k + Math.Sin(Math.PI * k) * .2, a2 + (P[2] - a2) * k, cY, -.1, 0, e < .92 ? fl : no, SS(0, .15, e) };
            }
            if (st == "sit" || st == "go" || st == "go2" || st == "sit2")
            {
                double g = st == "go" || st == "go2" ? 1 - SS(0, .4, e) : 0;
                return new[] { P[0], P[1], P[2], cY + (m && st != "go2" ? .35 * Math.Sin(u * 1.4) * SS(.2, .5, e) * (1 - SS(.8, 1, e)) : 0), st == "go2" ? -.45 * (1 - SS(0, .5, e)) : 0, g, g > .3 ? sh : no, 1 };
            }
            if (st == "bring") { double g = SS(.55, .85, e); return new[] { P[0], P[1] + bob * g, P[2], cY, 0, g, g > .3 ? sh : no, 1 }; }
            if (st == "feed") return new[] { P[0], P[1] + bob, P[2], cY, -.12, 1, sh, 1 };
            if (st == "bring2") { double g = SS(.6, .95, e); return new[] { P[0], P[1] + bob * g, P[2], cY, -.45 * SS(.5, .9, e), g, g > .3 ? sh : no, 1 }; }
            if (st == "feed2") return new[] { P[0], P[1], P[2], cY, -.45, 1, sh, 1 };
            if (st == "fly")
            {
                double k = SS(.1, 1, e), a = Ua + Math.PI + (cY > Ua ? .5 : -.5), x0 = P[0] + Math.Sin(a) * 3, x1 = P[1] + 1.4, x2 = P[2] + Math.Cos(a) * 3;
                return new[] { P[0] + (x0 - P[0]) * k, P[1] + (x1 - P[1]) * k * k + Math.Sin(Math.PI * k) * .15, P[2] + (x2 - P[2]) * k, Lerp(cY, a, SS(0, .2, e)), -.15, 0, e > .08 ? fl : no, 1 - SS(.7, 1, e) };
            }
            return new[] { P[0], P[1], P[2], cY, 0, 0, no, 0 };
        }

        // kknBirdAt(st, u, dur, t, CM): x, y, z, yaw, pitch, wing angle (NaN: folded), size, food (1 or 0)
        public double[] BirdPose(string st, double u, double dur, double t, double[] cm)
        {
            double e = Math.Min(1, u / dur), cY = CY, f0 = Math.Sin(cY), f1 = Math.Cos(cY), no = double.NaN;
            bool m = !ReducedMotion;
            double fl = m ? .9 * Math.Sin(t * 42) : .5;
            var P = Pw;
            var H = Apply(cm, 0, .1, .2); var Cr = Apply(cm, 0, .162, .03);
            Func<double[], double[], double, double, double, double, double[]> go = (A, B, g, yaw, sz, fd) =>
                new[] { A[0] + (B[0] - A[0]) * g, A[1] + (B[1] - A[1]) * g + Math.Sin(Math.PI * g) * .2, A[2] + (B[2] - A[2]) * g, yaw, -.1, fl, sz, fd };
            var A1 = new[] { P[0] + f0 * 2.6, P[1] + .9, P[2] + f1 * 2.6 }; var A2 = new[] { P[0] - f0 * 2.4, P[1] + 1.1, P[2] - f1 * 2.4 };
            if (st == "bring") return go(A1, H, SS(0, 1, e), cY + Math.PI, SS(0, .15, e), 1);
            if (st == "feed")
            {
                double pk = Math.Sin(Math.PI * SS(.25, .7, e)), y = cY + Math.PI;
                return new[] { H[0] - f0 * .045 * pk, H[1] + (m ? .008 * Math.Sin(t * 9) : 0), H[2] - f1 * .045 * pk, y, .25 * pk, fl, 1, e < .5 ? 1 : 0 };
            }
            if (st == "go") return go(H, A1, SS(0, 1, e), cY, 1 - SS(.6, 1, e), 0);
            if (st == "bring2") { double g = SS(0, 1, e / .9); return e < .9 ? go(A2, Cr, g, cY, SS(0, .15, e), 1) : new[] { Cr[0], Cr[1], Cr[2], cY, 0, no, 1, 1 }; }
            if (st == "feed2")
            {
                double pk = Math.Sin(Math.PI * SS(.2, .75, e));
                return new[] { Cr[0], Cr[1], Cr[2], cY, .15 + .75 * pk, e < .2 || e > .85 ? .4 * fl : no, 1, e < .55 ? 1 : 0 };
            }
            if (st == "go2") return go(Cr, new[] { P[0] + f0 * 2.4, P[1] + 1.2, P[2] + f1 * 2.4 }, SS(0, 1, e), cY, 1 - SS(.6, 1, e), 0);
            return new[] { 0, 0, 0, 0, 0, no, 0, 0 };
        }

        // matrices, three.js's way (column by column)
        static double[] Apply(double[] m, double x, double y, double z) =>
            new[] { m[0] * x + m[4] * y + m[8] * z + m[12], m[1] * x + m[5] * y + m[9] * z + m[13], m[2] * x + m[6] * y + m[10] * z + m[14] };

        static void Mul(double[] a, double[] b, double[] o)
        {
            var r = new double[16];
            for (int j = 0; j < 4; j++)
                for (int i = 0; i < 4; i++)
                    r[j * 4 + i] = a[i] * b[j * 4] + a[4 + i] * b[j * 4 + 1] + a[8 + i] * b[j * 4 + 2] + a[12 + i] * b[j * 4 + 3];
            Array.Copy(r, o, 16);
        }

        static double[] T(double x, double y, double z) => new double[] { 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, x, y, z, 1 };
        static double[] Sc(double x, double y, double z) => new double[] { x, 0, 0, 0, 0, y, 0, 0, 0, 0, z, 0, 0, 0, 0, 1 };
        static double[] Rz(double a) { double c = Math.Cos(a), s = Math.Sin(a); return new double[] { c, s, 0, 0, -s, c, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1 }; }
        static double[] Ry(double a) { double c = Math.Cos(a), s = Math.Sin(a); return new double[] { c, 0, -s, 0, 0, 1, 0, 0, s, 0, c, 0, 0, 0, 0, 1 }; }

        // three.js compose with the Euler (pitch, yaw, 0) in the order YXZ and the size sc
        static void Compose(double[] m, double x, double y, double z, double yaw, double pitch, double sc)
        {
            double a = Math.Cos(pitch), b = Math.Sin(pitch), c = Math.Cos(yaw), d = Math.Sin(yaw);
            m[0] = c * sc; m[1] = 0; m[2] = -d * sc; m[3] = 0;
            m[4] = d * b * sc; m[5] = a * sc; m[6] = c * b * sc; m[7] = 0;
            m[8] = a * d * sc; m[9] = -b * sc; m[10] = a * c * sc; m[11] = 0;
            m[12] = x; m[13] = y; m[14] = z; m[15] = 1;
        }

        // vrkWing: base · (mirrored: S(-1, 1, 1)) · Rz(ang), base = m · T(hinge)
        static void Wings(double[] m, double hy, double hz, double ang, double[][] o)
        {
            var b = new double[16]; Mul(m, T(0, hy, hz), b);
            Mul(b, Rz(ang), o[0]);
            var bm = new double[16]; Mul(b, Sc(-1, 1, 1), bm); Mul(bm, Rz(ang), o[1]);
        }

        // updateKkn303(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                ChickShown = GapeShown = ChickWings = BirdShown = BirdWings = FoodShown = false;
                if ((Cool -= dt) <= 0) { Cool = 40; if (Ok() && Start()) Cool = 700; }
                return;
            }
            if (land.Obj[C] != Flora.T_BOULDER || BearWithin != null && BearWithin(Pw[0], Pw[2], 3.5)) { Why = land.Obj[C] != Flora.T_BOULDER ? "rock" : "bear"; End(); return; }
            U += dt;
            if (U >= Dur) { Next(); if (St == "off") return; }
            string st = St;
            double u = U, dur = Dur, e = Math.Min(1, u / dur);
            var g = ChickPose(st, u, dur, t);
            ChickShown = GapeShown = ChickWings = BirdShown = BirdWings = FoodShown = false;
            Compose(ChickM, g[0], g[1], g[2], g[3], g[4], CS * g[7]);
            if (g[7] > .01)
            {
                ChickShown = true;
                if (g[5] > .02)
                {
                    var tm = new double[16]; Mul(ChickM, T(0, .105, .08), tm); Mul(tm, Sc(g[5], g[5], g[5]), GapeM); GapeShown = true;
                }
                if (!double.IsNaN(g[6])) { Wings(ChickM, .075, -.005, g[6], ChickWingM); ChickWings = true; }
            }
            var b = BirdPose(st, u, dur, t, ChickM);
            if (b[6] > .01)
            {
                Compose(BirdM, b[0], b[1], b[2], b[3], b[4], WS * b[6]); BirdShown = true;
                if (!double.IsNaN(b[5])) { Wings(BirdM, .03, 0, b[5], BirdWingM); BirdWings = true; }
                if (b[7] != 0)
                {
                    double q = 1 / WS;
                    var tm = new double[16]; Mul(BirdM, T(0, .04, .05), tm); Mul(tm, Ry(Math.PI / 2), tm); Mul(tm, Sc(q, q, q), FoodM); FoodShown = true;
                }
            }
            bool near = NearCam(C) && CamDist() < 36;
            if (near)
            {
                if (g[5] > .5 && (Ch -= dt) <= 0) { Ch = .35 + Rand() * .25; for (int q = 0; q < 3; q++) this.Beep(5600 + Rand() * 500, .035, .005, "sine", 5000, q * .06); }   // three begging calls
                if ((st == "bring" || st == "bring2") && e < .1 && Snd != I) { Snd = I; this.Hiss(2400, 1600, .25, .008, 1.5); }
            }
            if (!Said && st == "feed" && e > .4 && NearCam(C))
            {
                Said = true;
                if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.2f);
            }
        }
    }
}
