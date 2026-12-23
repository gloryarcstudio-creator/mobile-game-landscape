// The capercaillie lek (step U529), the prototype's updateGlh297: by day from late winter to mid spring (no seasons in the game: any
// time), not in rain or a storm, with the camera within 44, two cocks display on open land within 9 of the view (300 s in, then 12
// to 17 minutes after each visit; every 40 s while there is no place). The site as the cat's hunt (step U204): a free level cell with
// nobody within 3, the bear further than 7, the dog and the hedgehog further than 5, on the screen, nothing tall toward the camera,
// open ground round it and at both display points .4 to either side on a line slanted across the view, free lanes for both birds
// and a way out for the winner. One clock runs over nine states: walk (2.5 s, the singer walks in), fan (1, it spreads its tail and
// drops its wings), sing (4.5), rival (2.5, a second cock walks in), face (2.5), jump (1, the singer leaps at it), flee (2.5, the
// rival runs off), sing2 (3) and leave (2.5). A bear within 3.5 before leave ends it. With an open fan each bird turns half way
// toward facing the camera or away. The first song near the view goes into the chronicle, with a message. Looks only: the clicks,
// the whetting and the flutter are not ported, nothing is saved. Everything is given as three.js matrices (16 numbers, column by
// column, prototype coordinates).
using System;

namespace TerraMir.Core
{
    public sealed class Capercaillie : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public Action<double, double, double, double, double> Rustle { get; set; }
        public const string CHRON = "glh1";         // «Впервые видели глухариный ток»
        public const string SAY = "Глухари токуют";
        public const double SIZE = 1.35;
        static readonly string[] SEQ = { "walk", "fan", "sing", "rival", "face", "jump", "flee", "sing2", "leave" };
        static readonly double[] DUR = { 2.5, 1, 4.5, 2.5, 2.5, 1, 2.5, 3, 2.5 };
        static readonly double[] T0 = new double[SEQ.Length];   // GLH_T
        static readonly double[] LANE = { -.7, 0, .7 };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<bool> Season;                   // late winter to mid spring, not the sand or jungle look (null: yes)
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<double, double, double, bool> FolkNear;      // a resident within r of (x, z)
        public Func<double, double, double, bool> BearWithin;    // the bear is out and within r of (x, z)
        public Func<double, double, bool> Busy;     // the dog and the hedgehog within 5 of (x, z) (wild horses are not ported)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        static Capercaillie() { double T = 0; for (int k = 0; k < SEQ.Length; k++) { T0[k] = T; T += DUR[k]; } }

        // GLH
        public string St = "off", Why = "";
        public int I = -1, C = -1, N;
        public double Cool = 300, U, Dur = 1, Ua, Ck;
        public bool Said, Wh, Fl;
        public double[] M = new double[2], A = new double[2], B = new double[2], P1 = new double[2], P2 = new double[2], L1 = new double[2], O = new double[2];
        // drawn: Count birds (0 the singer, 1 the rival while shown); bird n's body BodyM[n], head HeadM[n], tail TailM[n] and wings
        // WingM[n * 2], WingM[n * 2 + 1] (the second mirrored)
        public int Count;
        public readonly double[][] BodyM = { new double[16], new double[16] }, HeadM = { new double[16], new double[16] }, TailM = { new double[16], new double[16] },
                                   WingM = { new double[16], new double[16], new double[16], new double[16] };
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Capercaillie(LandShape land, Lands lands, Construction sites, int seed = 297)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // glhOk()
        public bool Ok() => (Season == null || Season()) && (Eve != null ? Eve() : 0) < .6 && !((WetK != null ? WetK() : 0) > .1) && CamDist() < 44;

        static bool Tall(int o) => o == Flora.T_TREE || o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY || o == Flora.T_ORCHARD || o == Flora.T_FRUIT;

        // kdrLand(x, z, y0)
        bool Land(double x, double z, double y0)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j), o = land.Obj[c];
            return land.Heights[c] >= 2 && !sites.WaterAt(c) && land.Bld[c] == 0 && land.Rock[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !lands.Hidden(c)
                   && o != Flora.T_TREE && o != Flora.T_BOULDER && o != Flora.T_ORCHARD && o != Flora.T_FRUIT && o != Flora.T_ARCH && Math.Abs(land.StandY(x, z) - y0) < .35;
        }

        // glhOpen(x, z, y0, u)
        bool Open(double x, double z, double y0, double ux, double uz)
        {
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                {
                    int i = (int)Math.Floor(x) + di, j = (int)Math.Floor(z) + dj;
                    if (!land.Inb(i, j)) return false;
                    int c = land.Idx(i, j), o = land.Obj[c];
                    if (sites.WaterAt(c) || Tall(o) || o == Flora.T_BOULDER) return false;
                }
            for (double st = 1; st <= 4.6; st += .6)
                foreach (double l in LANE)
                {
                    int i = (int)Math.Floor(x + ux * st + uz * l), j = (int)Math.Floor(z + uz * st - ux * l);
                    if (land.Inb(i, j) && Tall(land.Obj[land.Idx(i, j)])) return false;
                }
            return Math.Abs(land.StandY(x, z) - y0) < .15;
        }

        // gagSeen(x, z, ux, uz)
        bool Seen(double x, double z, double ux, double uz)
        {
            for (double st = .5; st <= 5.01; st += .5)
            {
                int q = Guide.CellAt(land, x + ux * st, z + uz * st), o = land.Obj[q];
                if (land.Bld[q] != 0 || o == Flora.T_TREE || o == Flora.T_BOULDER || o == Flora.T_ORCHARD || o == Flora.T_FRUIT || o == Flora.T_ARCH) return false;
            }
            return true;
        }

        bool NearCam(int c) => TerraMath.JsHypot(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;

        bool Lane(double mx, double mz, double y0, double a, double r0, double r1)
        {
            for (double r = r0; r <= r1 + .01; r += .45) if (!Land(mx + Math.Sin(a) * r, mz + Math.Cos(a) * r, y0)) return false;
            return true;
        }

        // glhStart(false)
        bool Start()
        {
            Why = "";
            double tx = CamX(), tz = CamZ(), dx = CamPX() - tx, dz = CamPZ() - tz, l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double ux = dx / l, uz = dz / l, ua = Math.Atan2(ux, uz);
            const int R = 9;
            int ci = (int)Math.Floor(tx), cj = (int)Math.Floor(tz), bc = -1;
            double bk = 1e9, bx = 0, bz = 0, bhA = 0, boA = 0;
            for (int j = cj - R; j <= cj + R; j++)
                for (int i = ci - R; i <= ci + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    double mx = i + .5, mz = j + .5;
                    if (TerraMath.JsHypot(mx - tx, mz - tz) > R) continue;
                    double y0 = land.StandY(mx, mz);
                    if (!Land(mx, mz, y0)) continue;
                    if (FolkNear != null && FolkNear(mx, mz, 3) || BearWithin != null && BearWithin(mx, mz, 7) || Busy != null && Busy(mx, mz)) continue;
                    if (Project != null)
                    {
                        var v = Project(mx, y0, mz);
                        if (v[2] >= 1 || Math.Abs(v[0]) > .6 || Math.Abs(v[1]) > .55) continue;
                    }
                    if (!Seen(mx, mz, ux, uz) || !Open(mx, mz, y0, ux, uz)) continue;
                    double hA = double.NaN, oA = double.NaN;
                    foreach (double a in new[] { ua + 1.15, ua - 1.15, ua + 1.4, ua - 1.4, ua + .9, ua - .9 })
                        if (Lane(mx, mz, y0, a, .3, 2.3) && Lane(mx, mz, y0, a + Math.PI, .3, 2.5) && Open(mx + Math.Sin(a) * .4, mz + Math.Cos(a) * .4, y0, ux, uz)
                            && Open(mx - Math.Sin(a) * .4, mz - Math.Cos(a) * .4, y0, ux, uz)) { hA = a; break; }
                    if (double.IsNaN(hA)) continue;
                    foreach (double a in new[] { hA + .9, hA - .9, hA + 1.5, hA - 1.5 })
                        if (Lane(mx, mz, y0, a, .45, 2.4)) { oA = a; break; }
                    if (double.IsNaN(oA)) continue;
                    double k = TerraMath.JsHypot(mx - tx, mz - tz) + TerraMath.Hash(i + 41, j + 17) * 2;
                    if (k < bk) { bk = k; bc = c; bx = mx; bz = mz; bhA = hA; boA = oA; }
                }
            if (bc < 0) { Why = "nosite"; return false; }
            C = bc; Ua = ua; M = new[] { bx, bz };
            A = Pt(bx, bz, bhA, 2.2); P1 = Pt(bx, bz, bhA, .4); P2 = Pt(bx, bz, bhA, -.4); B = Pt(bx, bz, bhA, -2.4); L1 = Pt(bx, bz, bhA, .18);
            O = new[] { L1[0] + Math.Sin(boA) * 2.3, L1[1] + Math.Cos(boA) * 2.3 };
            Said = false; Ck = 0; Wh = false; Fl = false; I = -1;
            N++;
            Next();
            return true;
        }

        static double[] Pt(double mx, double mz, double a, double r) => new[] { mx + Math.Sin(a) * r, mz + Math.Cos(a) * r };

        // glhNext()
        void Next()
        {
            I++;
            if (I >= SEQ.Length) { End(); return; }
            St = SEQ[I]; U = 0; Dur = DUR[I]; Ck = 0; Wh = false;
        }

        // glhEnd()
        void End() { St = "off"; I = -1; Cool = 700 + Rand() * 300; Count = 0; }

        // glhClock()
        public double Clock() => T0[Math.Max(0, I)] + U;

        static double Yaw(double[] a, double[] b) => Math.Atan2(b[0] - a[0], b[1] - a[1]);   // glhY
        static double Lerp(double a, double b, double k) => a + Math.Atan2(Math.Sin(b - a), Math.Cos(b - a)) * k;   // glhL
        static double SS(double a, double b, double x) => TerraMath.SStep(a, b, x);

        // glhPose(k, st, u, dur, t): x, z, yaw, hop, fan, head pitch, wing angle, wing droop, size, body pitch
        public double[] Pose(int k, string st, double u, double dur, double t)
        {
            double e = Math.Min(1, u / dur), step = !ReducedMotion ? Math.Abs(Math.Sin(t * 9)) * .008 : 0, y12 = Yaw(P1, P2), y21 = y12 + Math.PI, sx = Math.Cos(y12), sz = -Math.Sin(y12);
            bool m = !ReducedMotion;
            Func<double, double> song = u0 => -.5 + (m ? (u0 < 2.7 ? .14 * Math.Max(0, Math.Sin(u0 * (4 + u0 * 3))) : u0 < 3.6 ? .05 * Math.Sin(t * 40) : 0) : 0);
            if (k == 0)
            {
                if (st == "walk") { double k2 = SS(0, 1, e); return new[] { A[0] + (P1[0] - A[0]) * k2, A[1] + (P1[1] - A[1]) * k2, Yaw(A, P1), step, 0, .35, 0, 0, SS(0, .15, e), 0 }; }
                if (st == "fan") { double f = SS(0, 1, e); return new[] { P1[0], P1[1], Lerp(Yaw(A, P1), y12, SS(0, .5, e)), 0, f, .35 - .85 * f, .25 * f, f, 1, -.15 * f }; }
                if (st == "sing") return new[] { P1[0], P1[1], y12 + (m ? .45 * Math.Sin(u * .9) : 0), 0, 1, song(u), .25, 1, 1, -.15 };
                if (st == "rival") return new[] { P1[0], P1[1], y12 + (m ? .45 * Math.Sin(4.05) : 0) * (1 - SS(0, .6, e)), 0, 1, -.4, .25, 1, 1, -.15 };
                if (st == "face") { double q = m ? .07 * Math.Sin(u * 2.6) : 0; return new[] { P1[0] + sx * q, P1[1] + sz * q, y12, 0, 1, -.3 + (m ? .15 * Math.Sin(u * 5) : 0), .25, 1, 1, -.15 }; }
                if (st == "jump") { double k2 = SS(0, 1, e); return new[] { P1[0] + (L1[0] - P1[0]) * k2, P1[1] + (L1[1] - P1[1]) * k2, y12, .28 * Math.Sin(Math.PI * e), 1, -.2, m ? .7 + .6 * Math.Sin(t * 30) : .9, 0, 1, -.3 * Math.Sin(Math.PI * e) }; }
                if (st == "flee") return new[] { L1[0], L1[1], y12, 0, 1, -.4, .25, 1, 1, -.15 };
                if (st == "sing2") return new[] { L1[0], L1[1], y12 + (m ? .45 * Math.Sin(u * .9) : 0), 0, 1, song(u), .25, 1, 1, -.15 };
                if (st == "leave")
                {
                    double f = 1 - SS(0, .35, e), k2 = SS(.2, 1, e);
                    return new[] { L1[0] + (O[0] - L1[0]) * k2, L1[1] + (O[1] - L1[1]) * k2, Lerp(y12 + (m ? .45 * Math.Sin(2.7) : 0), Yaw(L1, O), SS(.05, .3, e)), k2 > 0 && k2 < 1 ? step : 0, f, .35 * (1 - f) - .5 * f, .25 * f, f, 1 - SS(.75, 1, e), -.15 * f };
                }
                return new double[10];
            }
            if (st == "rival") { double k2 = SS(0, 1, e), f = .6 * SS(.5, 1, e); return new[] { B[0] + (P2[0] - B[0]) * k2, B[1] + (P2[1] - B[1]) * k2, Yaw(B, P2), step, f, .35 - .6 * SS(.5, 1, e), 0, .5 * SS(.5, 1, e), SS(0, .15, e), 0 }; }
            if (st == "face") { double q = m ? -.07 * Math.Sin(u * 2.6 + .8) : 0; return new[] { P2[0] + sx * q, P2[1] + sz * q, y21, 0, .6 + .4 * SS(0, .3, e), -.3 + (m ? .15 * Math.Sin(u * 5 + 1) : 0), .25, 1, 1, -.15 }; }
            var Q = new[] { P2[0] + (B[0] - P2[0]) * .08, P2[1] + (B[1] - P2[1]) * .08 };
            if (st == "jump") { double k2 = SS(0, .5, e); return new[] { P2[0] + (Q[0] - P2[0]) * k2, P2[1] + (Q[1] - P2[1]) * k2, Lerp(y21, Yaw(P2, B), SS(.55, 1, e)), 0, 1 - .4 * SS(.5, 1, e), .2, .25, 1 - SS(.5, 1, e), 1, 0 }; }
            if (st == "flee") { double k2 = SS(0, .85, e); return new[] { Q[0] + (B[0] - Q[0]) * k2, Q[1] + (B[1] - Q[1]) * k2, Yaw(P2, B), k2 < 1 ? step * 2 : 0, .6 * (1 - SS(0, .4, e)), .35, m ? .5 + .5 * Math.Sin(t * 26) : .6, 0, 1 - SS(.65, 1, e), .1 }; }
            return new double[10];
        }

        // matrices, three.js's way (column by column)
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
        static double[] Rx(double a) { double c = Math.Cos(a), s = Math.Sin(a); return new double[] { 1, 0, 0, 0, 0, c, s, 0, 0, -s, c, 0, 0, 0, 0, 1 }; }
        static double[] Rz(double a) { double c = Math.Cos(a), s = Math.Sin(a); return new double[] { c, s, 0, 0, -s, c, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1 }; }

        // three.js compose with the Euler (pitch, yaw, 0) in the order YXZ and the size sc
        static void Compose(double[] m, double x, double y, double z, double yaw, double pitch, double sc)
        {
            double a = Math.Cos(pitch), b = Math.Sin(pitch), c = Math.Cos(yaw), d = Math.Sin(yaw);
            m[0] = c * sc; m[1] = 0; m[2] = -d * sc; m[3] = 0;
            m[4] = d * b * sc; m[5] = a * sc; m[6] = c * b * sc; m[7] = 0;
            m[8] = a * d * sc; m[9] = -b * sc; m[10] = a * c * sc; m[11] = 0;
            m[12] = x; m[13] = y; m[14] = z; m[15] = 1;
        }

        // updateGlh297(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                Count = 0;
                if ((Cool -= dt) <= 0) { Cool = 40; if (Ok() && Start()) Cool = 700; }
                return;
            }
            if (BearWithin != null && BearWithin(M[0], M[1], 3.5) && I < 8) { Why = "bear"; End(); return; }
            U += dt;
            if (U >= Dur) { Next(); if (St == "off") return; }
            string st = St;
            double u = U;
            int n = 0;
            var tm = new double[16];
            for (int k = 0; k < 2; k++)
            {
                var P = Pose(k, st, u, Dur, t);
                if (P[8] < .01) continue;
                if (P[4] > 0)
                {
                    double a0 = Ua, d0 = Math.Atan2(Math.Sin(P[2] - a0), Math.Cos(P[2] - a0));
                    P[2] = Lerp(P[2], Math.Abs(d0) < Math.PI / 2 ? a0 : a0 + Math.PI, .5 * P[4]);
                }
                var bm = BodyM[n];
                Compose(bm, P[0] + TerraMath.Wdx(P[0], P[1]), land.StandY(P[0], P[1]) + P[3], P[1] + TerraMath.Wdz(P[0], P[1]), P[2], P[9], SIZE * P[8]);
                Mul(bm, T(0, .17, .085), tm); Mul(tm, Rx(P[5]), HeadM[n]);
                Mul(bm, T(0, .15, -.1), tm); Mul(tm, Rx(-1.75 + 1.55 * P[4]), tm); Mul(tm, Sc(.3 + .7 * P[4], 1, 1), TailM[n]);
                for (int w = 0; w < 2; w++)
                {
                    double sg = w != 0 ? -1 : 1;
                    Mul(bm, T(.066 * sg, .175 - .035 * P[7], 0), tm); Mul(tm, Sc(sg, 1, 1), tm); Mul(tm, Rz(P[6]), WingM[n * 2 + w]);
                }
                n++;
            }
            Count = n;
            bool near = NearCam(C) && CamDist() < 38 && !ReducedMotion;
            if (near)
            {
                if (st == "sing" || st == "sing2")
                {
                    if (u < 2.7) { if ((Ck -= dt) <= 0) { Ck = Math.Max(.12, .6 - u * .2); this.Hiss(2400, 2200, .035, .022, 5); } }
                    else if (!Wh) { Wh = true; this.Hiss(5200, 3600, .9, .01, 1.2); }
                }
                if (st == "jump" && !Fl) { Fl = true; this.Hiss(500, 220, .35, .025, .8); }
            }
            if (!Said && st == "sing" && u > 1.5 && NearCam(C))
            {
                Said = true;
                if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.2f);
            }
        }
    }
}
