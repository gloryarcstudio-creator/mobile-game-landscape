// Goat kids play king of the hill on a boulder (step U527), the prototype's updateKzt301: by day from mid spring through summer, not
// in rain or a storm, with the camera within 44, two kids, one white and one brown, come to a boulder within 9 of the view (340 s
// in, then 12 to 17 minutes after each visit; every 40 s while there is no place). The site as the crow's (BoulderPerch): a
// boulder on the screen, not the crow's, with nobody within 3, the bear further than 7, the other ground scenes further than 4,
// nothing tall toward the camera, a top at least .15 up; and two seats beside it across the view, the near one with a free level
// lane 3.2 long (and room .3 to the side for the second kid), the far one with .5. One clock runs over nine states: come (2.5 s,
// they pronk up), upA (.8, the white one leaps up), top1 (2, it bleats, the brown one trots up), rear (1, the brown one rears),
// swap1 (.8, it leaps up as the white one hops off the far side), top2 (1.8), swap2 (.8, back again), top3 (1.5) and leave (2.5,
// they bounce away). A bear within 3.5 ends it, so does clearing the rock. The first time near the view goes into the chronicle,
// with a message. Looks only: the bleats and the horn clack are not ported (a bleat's pitch still draws from the generator),
// nothing is saved. The kids are given as three.js matrices (16 numbers, column by column, prototype coordinates).
using System;

namespace TerraMir.Core
{
    public sealed class GoatKids : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public const string CHRON = "kzt1";         // «Козлята впервые играли в царя горы на валуне»
        public const string SAY = "Козлята играют на валуне";
        public const double S = .9;                 // KZT_S
        public static readonly int[] COL = { 0xffffff, 0xb08a62 };   // KZT_COL: white, brown
        static readonly string[] SEQ = { "come", "upA", "top1", "rear", "swap1", "top2", "swap2", "top3", "leave" };
        static readonly double[] DUR = { 2.5, .8, 2, 1, .8, 1.8, .8, 1.5, 2.5 };
        static readonly double[] T0 = new double[SEQ.Length];   // KZT_T
        static readonly double[] NUDGE = { 0, -.06, .06 }, BACK = { 0, .1, .2 };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<bool> Season;                   // mid spring or summer, no snow (null: yes)
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<double, double, double, bool> FolkNear;      // a resident within r of (x, z)
        public Func<double, double, double, bool> BearWithin;    // the bear is out and within r of (x, z)
        public Func<double, double, bool> Busy;     // another ground scene within 4 of (x, z)
        public Func<int, bool> Taken;               // another boulder scene is on this cell (the crow and the fox)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public readonly BoulderPerch Perch;

        static GoatKids() { double T = 0; for (int k = 0; k < SEQ.Length; k++) { T0[k] = T; T += DUR[k]; } }

        // KZT
        public string St = "off", Why = "";
        public int I = -1, C = -1, N, Bl = -1, Snd;
        public double Cool = 340, U, Dur = 1, Ha, Ua, Gy;
        public bool Said;
        public double[] W = new double[2], P = new double[3], Pw = new double[3], SA = new double[2], SB = new double[2], SF = new double[2],
                        C0 = new double[2], C1 = new double[2], C2 = new double[2], GA = new double[3], GB = new double[3], GF = new double[3];
        // drawn: Count kids; kid n is Kid[n] (0 white, 1 brown), its body BodyM[n] and head HeadM[n] (the goat meshes)
        public int Count;
        public readonly int[] Kid = new int[2];
        public readonly double[][] BodyM = { new double[16], new double[16] }, HeadM = { new double[16], new double[16] };
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public GoatKids(LandShape land, Lands lands, Construction sites, int seed = 301)
        {
            this.land = land; this.lands = lands; this.sites = sites; Perch = new BoulderPerch(land, lands, sites);
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // kztOk()
        public bool Ok() => (Season == null || Season()) && (Eve != null ? Eve() : 0) < .6 && !((WetK != null ? WetK() : 0) > .1) && CamDist() < 44;

        bool NearCam(int c) => TerraMath.JsHypot(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;

        // kztG(q): the ground under an unwarped point, warped
        double[] G(double[] q) => new[] { q[0] + TerraMath.Wdx(q[0], q[1]), land.StandY(q[0], q[1]), q[1] + TerraMath.Wdz(q[0], q[1]) };

        // kztDf(P, o, a): a kid's seat beside the rock on side a, or -1 while rock stays under it
        double Seat(double[] p, double os, double wx, double wz, double gy, double a)
        {
            double sx = Math.Sin(a), sz = Math.Cos(a);
            for (int t = 0; t < 4; t++)
            {
                double d = .5 * os + .15 + t * .1; bool all = true;
                foreach (double b in BACK)
                {
                    double x = p[0] + sx * (d - b), z = p[1] + sz * (d - b);
                    if (!(Perch.Top(x + wx, z + wz, gy) < land.StandY(x, z) + .04)) { all = false; break; }
                }
                if (all) return d;
            }
            return -1;
        }

        static double[] At(double[] p, double a, double r) => new[] { p[0] + Math.Sin(a) * r, p[1] + Math.Cos(a) * r };

        // kztStart(false)
        bool Start()
        {
            Why = "";
            double tx = CamX(), tz = CamZ(), dx = CamPX() - tx, dz = CamPZ() - tz, l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double ux = dx / l, uz = dz / l, ua = Math.Atan2(ux, uz);
            const int RR = 9;
            int ci = (int)Math.Floor(tx), cj = (int)Math.Floor(tz), bc = -1;
            double bk = 1e9, bA = 0, bDA = 0, bDF = 0, bSg = 1; double[] bP = null;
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
                    double y0 = land.StandY(ox, oz), offx = -.1 * os * Math.Cos(oth), offz = .1 * os * Math.Sin(oth);
                    double[] Pp = null;
                    foreach (double ddx in NUDGE)
                        foreach (double ddz in NUDGE)
                        {
                            double x = ox + offx + ddx, z = oz + offz + ddz, y = Perch.Top(x + owx, z + owz, ogy);
                            if (y > -50 && (Pp == null || y > Pp[2] + .005)) Pp = new[] { x, z, y };
                        }
                    if (Pp == null || Pp[2] - ogy < .15) continue;
                    int cc = c;
                    Func<double, double, bool> Land = (x, z) => Guide.CellAt(land, x, z) == cc ? Math.Abs(land.StandY(x, z) - y0) < .35 : Perch.Free(x, z, y0);
                    double side = double.NaN, sdA = 0, sdF = 0, ssg = 0;
                    foreach (double a in new[] { ua + 1.57, ua - 1.57, ua + 1.4, ua - 1.4 })
                    {
                        double dA = Seat(Pp, os, owx, owz, ogy, a), dF = Seat(Pp, os, owx, owz, ogy, a + Math.PI);
                        if (dA < 0 || dF < 0) continue;
                        var sA = At(Pp, a, dA); var sB = At(Pp, a, dA + .38); var sF = At(Pp, a + Math.PI, dF);
                        bool bad = false;
                        foreach (var q in new[] { sA, sB, sF })
                            if (Math.Abs(land.StandY(q[0], q[1]) - y0) > .2 || !Perch.Clear(q[0], q[1], ux, uz, c)) { bad = true; break; }
                        if (bad) continue;
                        bool ok = true;
                        for (double r = dA; r <= dA + 3.21 && ok; r += .45) { var q = At(Pp, a, r); if (!Land(q[0], q[1])) ok = false; }
                        for (double r = dF; r <= dF + .51 && ok; r += .25) { var q = At(Pp, a + Math.PI, r); if (!Land(q[0], q[1])) ok = false; }
                        var c1 = At(Pp, a, dA + 3.2); var c0 = At(Pp, a, dA + 2.8);
                        if (!ok || Math.Abs(land.StandY(c1[0], c1[1]) - y0) > .3) continue;
                        double sg = 0;
                        foreach (double g in new double[] { 1, -1 })
                        {
                            double px = Math.Cos(a) * .3 * g, pz = -Math.Sin(a) * .3 * g;
                            if (Land(c1[0] + px, c1[1] + pz) && Land(c0[0] + px, c0[1] + pz) && Land((c0[0] + sA[0]) / 2 + px, (c0[1] + sA[1]) / 2 + pz)) { sg = g; break; }
                        }
                        if (sg == 0) continue;
                        side = a; sdA = dA; sdF = dF; ssg = sg; break;
                    }
                    if (double.IsNaN(side)) continue;
                    double k = TerraMath.JsHypot(cx - tx, cz - tz) + TerraMath.Hash(i + 71, j + 37) * 2;
                    if (k < bk) { bk = k; bc = c; bP = Pp; bA = side; bDA = sdA; bDF = sdF; bSg = ssg; }
                }
            if (bc < 0) { Why = "nosite"; return false; }
            {
                // kztStart takes the rock's values from the scan; the raycast rock is left on the last cell scanned
                int i = bc % land.W, j = bc / land.W;
                double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1);
                double ox = i + .5 + (r1 - .5) * .36, oz = j + .5 + (r2 - .5) * .36;
                double a = bA, ca = Math.Cos(a) * .3 * bSg, sa = Math.Sin(a) * .3 * bSg;
                C = bc; W = new[] { TerraMath.Wdx(ox, oz), TerraMath.Wdz(ox, oz) }; Gy = land.SampleY(ox, oz) - .012; P = bP; Pw = new[] { bP[0] + W[0], bP[2], bP[1] + W[1] };
                Ha = a; Ua = ua; SA = At(bP, a, bDA); SB = At(bP, a, bDA + .38); SF = At(bP, a + Math.PI, bDF); C0 = At(bP, a, bDA + 2.8);
                var c1 = At(bP, a, bDA + 3.2); C1 = new[] { c1[0] + ca, c1[1] - sa }; C2 = new[] { C0[0] + ca, C0[1] - sa };
                GA = G(SA); GB = G(SB); GF = G(SF); Said = false; Bl = -1; Snd = 0; I = -1;
            }
            N++;
            Next();
            return true;
        }

        // kztNext()
        void Next()
        {
            I++;
            if (I >= SEQ.Length) { End(); return; }
            St = SEQ[I]; U = 0; Dur = DUR[I];
        }

        // kztEnd()
        void End() { St = "off"; I = -1; Cool = 700 + Rand() * 300; Count = 0; }

        // kztClock()
        public double Clock() => T0[Math.Max(0, I)] + U;

        static double Lerp(double a, double b, double k) => a + Math.Atan2(Math.Sin(b - a), Math.Cos(b - a)) * k;   // glhL
        static double SS(double a, double b, double x) => TerraMath.SStep(a, b, x);

        // kztJump(A, B, f, yaw): x, y, z, yaw, pitch, head, size
        static double[] Jump(double[] A, double[] B, double f, double yaw)
        {
            double g = Math.Min(1, Math.Max(0, f)), h = .12 + Math.Max(0, B[1] - A[1]) * .35;
            return new[] { A[0] + (B[0] - A[0]) * g, A[1] + (B[1] - A[1]) * g + 4 * h * g * (1 - g), A[2] + (B[2] - A[2]) * g, yaw, g > 0 && g < 1 ? -.35 * (1 - 2 * g) : 0, .1, 1 };
        }

        // kztRun(q0, q1, p, yaw, u, ph, amp, size): pronking along unwarped q0 -> q1
        double[] Run(double[] q0, double[] q1, double p, double yaw, double u, double ph, double amp, double size)
        {
            bool m = !ReducedMotion;
            double x = q0[0] + (q1[0] - q0[0]) * p, z = q0[1] + (q1[1] - q0[1]) * p, w = Math.Sin(Math.PI * (u / .36 + ph));
            var g = G(new[] { x, z });
            return new[] { g[0], g[1] + (m ? .07 * Math.Abs(w) * amp : 0), g[2], yaw, m ? .12 * w * amp : 0, .15, size };
        }

        static double[] On(double[] q, double yaw, double hd, double dy = 0, double p = 0) => new[] { q[0], q[1] + dy, q[2], yaw, p, hd, 1 };

        // kztKid(k, st, u, dur, t): kid k (0 white A, 1 brown B): x, y, z (world), yaw, pitch, head, size
        public double[] KidPose(int k, string st, double u, double dur, double t)
        {
            double e = Math.Min(1, u / dur), a = Ha, b = a + Math.PI, bleat = e > .35 && e < .7 ? -.3 : .15;
            bool m = !ReducedMotion;
            double bob = m ? .035 * Math.Abs(Math.Sin(Math.PI * u / .36)) : 0;
            if (st == "come")
            {
                double p = 1 - (1 - e) * (1 - e), amp = 1 - SS(.85, 1, e);
                return k != 0 ? Run(C1, SB, p, b, u, .5, amp, SS(0, .12, e)) : Run(C0, SA, p, b, u, 0, amp, SS(0, .12, e));
            }
            if (st == "upA") return k != 0 ? On(GB, b, .15) : Jump(GA, Pw, e / .75, b);
            if (st == "top1")
            {
                if (k != 0) { double p = SS(.3, .8, e); return e < .3 ? On(GB, b, .1, bob) : Run(SB, SA, p, b, u, 0, p < 1 ? .5 : 0, 1); }
                return On(Pw, Lerp(b, a, SS(0, .3, e)), bleat);
            }
            if (st == "rear")
            {
                if (k != 0) { double p = -.7 * Math.Sin(Math.PI * Math.Min(1, e * 1.15)); return On(GA, b, .55, .07 * S * Math.Sin(-p), p); }
                return On(Pw, a, .65, 0, .12);
            }
            if (st == "swap1")
            {
                if (k != 0) return Jump(GA, Pw, e / .8, b);
                return e < .25 ? On(Pw, Lerp(a, b, SS(0, .25, e)), .15) : Jump(Pw, GF, (e - .25) / .7, b);
            }
            if (st == "top2")
            {
                if (k != 0) return On(Pw, b, bleat);
                return On(GF, Lerp(b, a, SS(0, .3, e)), .2, e > .3 ? bob : 0);
            }
            if (st == "swap2")
            {
                if (k == 0) return Jump(GF, Pw, e / .8, a);
                return e < .25 ? On(Pw, Lerp(b, a, SS(0, .25, e)), .15) : Jump(Pw, GA, (e - .25) / .7, a);
            }
            if (st == "top3")
            {
                if (k == 0) return On(Pw, a, bleat);
                return On(GA, Lerp(a, b, SS(0, .3, e)), .15, e > .4 ? bob * .6 : 0);
            }
            if (st == "leave")
            {
                double fade = 1 - SS(.85, 1, e);
                if (k == 0)
                {
                    if (e < .3) { var g = Jump(Pw, GB, e / .3, a); g[6] = fade; return g; }
                    return Run(SB, C0, (e - .3) / .7, a, u, 0, 1, fade);
                }
                if (e < .12) return On(GA, Lerp(b, a, e / .12), .15);
                return Run(SA, C2, (e - .12) / .88, a, u, .5, 1, fade);
            }
            return new double[7];
        }

        // updateKzt301(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                Count = 0;
                if ((Cool -= dt) <= 0) { Cool = 40; if (Ok() && Start()) Cool = 700; }
                return;
            }
            if (land.Obj[C] != Flora.T_BOULDER || BearWithin != null && BearWithin(P[0], P[1], 3.5)) { Why = land.Obj[C] != Flora.T_BOULDER ? "rock" : "bear"; End(); return; }
            U += dt;
            if (U >= Dur) { Next(); if (St == "off") return; }
            string st = St;
            double u = U, dur = Dur, e = Math.Min(1, u / dur);
            int n = 0;
            for (int k = 0; k < 2; k++)
            {
                var g = KidPose(k, st, u, dur, t);
                if (g[6] < .01) continue;
                double sc = S * g[6], ca = Math.Cos(g[4]), sa = Math.Sin(g[4]), cy = Math.Cos(g[3]), sy = Math.Sin(g[3]);
                var m = BodyM[n];
                // three.js compose with the Euler (pitch, yaw, 0) in the order YXZ
                m[0] = cy * sc; m[1] = 0; m[2] = -sy * sc; m[3] = 0;
                m[4] = sy * sa * sc; m[5] = ca * sc; m[6] = cy * sa * sc; m[7] = 0;
                m[8] = ca * sy * sc; m[9] = -sa * sc; m[10] = ca * cy * sc; m[11] = 0;
                m[12] = g[0]; m[13] = g[1]; m[14] = g[2]; m[15] = 1;
                // the head: body · T(0, .2, .1) · Rx(head)
                double ch = Math.Cos(g[5]), sh = Math.Sin(g[5]);
                var h = HeadM[n];
                for (int row = 0; row < 4; row++)
                {
                    double a0 = m[row], a1 = m[4 + row], a2 = m[8 + row], a3 = m[12 + row];
                    h[row] = a0;
                    h[4 + row] = a1 * ch + a2 * sh;
                    h[8 + row] = -a1 * sh + a2 * ch;
                    h[12 + row] = a1 * .2 + a2 * .1 + a3;
                }
                Kid[n] = k; n++;
            }
            Count = n;
            bool near = NearCam(C) && CamDist() < 36;
            if (near)
            {
                if ((st == "top1" || st == "top2" || st == "top3") && e > .35 && Bl != I) { Bl = I; this.Beep(640 + Rand() * 60, .24, .014, "sawtooth", 540); this.Beep(625, .2, .008, "sawtooth", 530, .05); }   // a bleat
                if (st == "rear" && e > .45 && Snd < 1) { Snd = 1; this.Beep(1250, .04, .02, "square", 800); this.Beep(1100, .03, .012, "square", 700, .05); }
            }
            if (!Said && st == "top1" && u > .5 && NearCam(C))
            {
                Said = true;
                if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.2f);
            }
        }
    }
}
