// Magpies tease a dog (step U209), the prototype's updateMgd302 in summer: by day, dry, with the camera within 44, a dog comes (360 s
// in, then 12 to 17 minutes after each visit; every 40 s while there is no place) to free level land within 9 of the view (on
// screen, nothing tall toward the camera, open round, nobody within 3, no bear within 7, no horse or other ground scene near) with
// a dry lane across the view. One clock: the dog trots in and lies down with a bone (2.5 s), gnaws it (3 s) while two magpies fly
// in; they hop up, one to its tail, one toward its head (3 s); the first tugs the tail (1.2 s), the dog jumps up and spins round
// (1 s), dropping the bone; the second grabs it (.8 s) and both fly off while the dog chases (2.2 s), sits looking up (2 s) and
// trots off (2.5 s). A bear within 3.5 ends the visit. The first grab near the view goes into the chronicle, with a message. Looks
// only: the chatter, the pull and the barks are not ported (the chatter's timing and pitches still draw from the generator),
// nothing is saved. Positions are on the grid; the magpies' come with the ground's warp, the dog's drawing adds it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class MagpieTease : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public const string CHRON = "mgd1";         // «Сорока впервые утащила кость у собаки»
        public const string GRAB_T = "Сорока утащила у собаки кость";
        public const double DOG_S = 1.5, MAG_S = 1.1;   // MGD_DS, MGD_MS
        public static readonly string[] SEQ = { "come", "gnaw", "hop", "tug", "turn", "grab", "chase", "sit", "leave" };
        static readonly double[] DUR = { 2.5, 3, 3, 1.2, 1, .8, 2.2, 2, 2.5 };
        static readonly double[] LEVEL = { -2.5, -.5, .6, 1.2, 3.4 };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind)
        public Func<int, bool> NearCam;             // nearCam(c)
        public Func<double, double, double, bool> BearWithin;   // the bear is about and within r of (x, z)
        public Func<double, double, bool> Busy;     // a horse or another ground scene within 4 of (x, z)
        public bool ReducedMotion;                  // reducedMotion: no trot bounce, nods or wag, set wings
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // MGD
        public string St = "off";
        public int I = -1, C = -1, N, Snd;
        public double Cool = 360, U, Dur = 1, DY, Ua, Sg = 1, Ch;
        public double[] D = new double[2], U2 = new double[2];
        public bool Said;
        // drawn (rotations YXZ): the dog (DogAt: warped x, y, z, yaw, pitch, size, the tail's yaw and pitch; the swimming dog's
        // meshes) with its tail at (0, .15, -.1) turned then pitched; each shown magpie (MagAt: x, y, z, yaw, pitch, size, wing angle
        // or NaN, bone) with its wings at (0, .012, 0) on it turned about z, the second mirrored in x; the bone (Bone: 0 none, 1 in
        // the dog's mouth at (0, .165, .235) on it turned π/2 and sized back to 1, 2 on the ground at BoneAt (x, y, z, turn), 3 in
        // the BoneMag-th shown magpie's beak at (0, .024, .118) turned π/2 and sized back to 1)
        public bool DogShown;
        public double[] DogAt = new double[8];
        public readonly List<double[]> MagAt = new List<double[]>();
        public int Bone, BoneMag;
        public double[] BoneAt = new double[4];
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public MagpieTease(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 209)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // mgdOk(): by day, dry, the camera within 44 (summer, no snow)
        bool Ok() => (Eve != null ? Eve() : 0) < .6 && !((WetK != null ? WetK() : 0) > .1) && CamDist() < 44;

        static bool Tall(int o) => o == Flora.T_TREE || o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY || o == Flora.T_ORCHARD || o == Flora.T_FRUIT;
        static readonly double[] LANE = { -.7, 0, .7 };

        // kdrLand(x, z, y0): free dry land (level 2 or more, no tree, boulder, orchard, fruit tree or arch) within .35 of y0
        bool Dry(double x, double z, double y0)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j), o = land.Obj[c];
            return land.Heights[c] >= 2 && !sites.WaterAt(c) && land.Bld[c] == 0 && land.Rock[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !lands.Hidden(c)
                   && o != Flora.T_TREE && o != Flora.T_BOULDER && o != Flora.T_ORCHARD && o != Flora.T_FRUIT && o != Flora.T_ARCH && Math.Abs(land.StandY(x, z) - y0) < .35;
        }

        // glhOpen(x, z, y0, u): no water, tree, bush, orchard, fruit tree or boulder in the 3x3 round it, no crown on a strip 1 to 4.6
        // toward the camera (±.7 wide), and level within .15 of y0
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

        // gagSeen(x, z, ux, uz): nothing tall within 5 toward the camera
        bool Seen(double x, double z, double ux, double uz)
        {
            for (double st = .5; st <= 5.01; st += .5)
            {
                int q = Guide.CellAt(land, x + ux * st, z + uz * st), o = land.Obj[q];
                if (land.Bld[q] != 0 || o == Flora.T_TREE || o == Flora.T_BOULDER || o == Flora.T_ORCHARD || o == Flora.T_FRUIT || o == Flora.T_ARCH) return false;
            }
            return true;
        }

        static double Lerp(double a, double b, double k) => a + Math.Atan2(Math.Sin(b - a), Math.Cos(b - a)) * k;   // glhL

        // mgdP(r, s): r along the lane, s toward the camera
        double[] P(double r, double s) => new[] { D[0] + Math.Sin(DY) * r + U2[0] * s, D[1] + Math.Cos(DY) * r + U2[1] * s };

        // mgdG(q, dy): on the ground, warped
        double[] G(double[] q, double dy) => new[] { q[0] + TerraMath.Wdx(q[0], q[1]), land.StandY(q[0], q[1]) + dy, q[1] + TerraMath.Wdz(q[0], q[1]) };

        // the lane's test for the dog's facing a at (mx, mz)
        bool Lane(double mx, double mz, double y0, double a, double u0, double u1)
        {
            for (double r = -2.6; r <= 3.51; r += .45)
                if (!Dry(mx + Math.Sin(a) * r + u0 * 0, mz + Math.Cos(a) * r + u1 * 0, y0)) return false;
            foreach (double r in LEVEL)
            {
                double x = mx + Math.Sin(a) * r + u0 * 0, z = mz + Math.Cos(a) * r + u1 * 0;
                if (!(Math.Abs(land.StandY(x, z) - y0) < (Math.Abs(r) < 1.3 ? .15 : .3))) return false;
            }
            double[][] pts = { new[] { -1.2, -.35 }, new[] { 1.3, .35 }, new[] { -.5, -.08 }, new[] { .62, .22 } };
            foreach (var p in pts)
                if (!Dry(mx + Math.Sin(a) * p[0] + u0 * p[1], mz + Math.Cos(a) * p[0] + u1 * p[1], y0)) return false;
            return true;
        }

        // mgdStart(any)
        bool Start()
        {
            double tx = CamX(), tz = CamZ(), dx = CamPX() - tx, dz = CamPZ() - tz, l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double u0 = dx / l, u1 = dz / l, ua = Math.Atan2(u0, u1), bk = 1e9;
            const int R = 9;
            int ci = (int)Math.Floor(tx), cj = (int)Math.Floor(tz);
            bool found = false;
            int bc = 0; double bx = 0, bz = 0, by = 0;
            for (int j = cj - R; j <= cj + R; j++)
                for (int i = ci - R; i <= ci + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    double mx = i + .5, mz = j + .5;
                    if (TerraMath.JsHypot(mx - tx, mz - tz) > R) continue;
                    double y0 = land.StandY(mx, mz);
                    if (!Dry(mx, mz, y0)) continue;
                    if (folk.People.Exists(p => TerraMath.JsHypot(p.X - mx, p.Z - mz) < 3) || BearWithin != null && BearWithin(mx, mz, 7) || Busy != null && Busy(mx, mz)) continue;
                    var v = Project != null ? Project(mx, y0, mz) : new double[3];
                    if (v[2] >= 1 || Math.Abs(v[0]) > .6 || Math.Abs(v[1]) > .55) continue;
                    if (!Seen(mx, mz, u0, u1) || !Open(mx, mz, y0, u0, u1)) continue;
                    double dy;
                    if (Lane(mx, mz, y0, ua + 1.57, u0, u1)) dy = ua + 1.57;
                    else if (Lane(mx, mz, y0, ua - 1.57, u0, u1)) dy = ua - 1.57;
                    else continue;
                    double k = TerraMath.JsHypot(mx - tx, mz - tz) + TerraMath.Hash(i + 53, j + 91) * 2;
                    if (k < bk) { bk = k; found = true; bc = c; bx = mx; bz = mz; by = dy; }
                }
            if (!found) return false;
            C = bc; D = new[] { bx, bz }; DY = by; Ua = ua; U2 = new[] { u0, u1 };
            Sg = Math.Sin(by + Math.PI / 2) * u0 + Math.Cos(by + Math.PI / 2) * u1 > 0 ? 1 : -1;
            Said = false; Snd = 0; Ch = 0; I = -1;
            N++;
            Next();
            return true;
        }

        // mgdNext()
        void Next()
        {
            I++;
            if (I >= SEQ.Length) { End(); return; }
            St = SEQ[I]; U = 0; Dur = DUR[I];
        }

        // mgdEnd()
        void End() { St = "off"; I = -1; Cool = 700 + Rand() * 300; DogShown = false; MagAt.Clear(); Bone = 0; }

        // mgdDogAt(st, u, dur, t): x, z, yaw, y offset, pitch, size, lie 0..1, wag rate, tail pitch
        double[] DogPose(string st, double u, double dur, double t)
        {
            double e = Math.Min(1, u / dur), dY = DY, back = dY + Math.PI * Sg;
            bool m = !ReducedMotion;
            double trot = m ? Math.Abs(Math.Sin(t * 12)) * .012 : 0;
            if (st == "come")
            {
                double p = Math.Min(1, e / .8);
                var q = P(-2.5 + 2.5 * (1 - (1 - p) * (1 - p)), 0);
                return new[] { q[0], q[1], dY, p < 1 ? trot : 0, 0, TerraMath.SStep(0, .1, e), TerraMath.SStep(.8, 1, e), 6, -.6 };
            }
            if (st == "gnaw") return new[] { D[0], D[1], dY, 0, m ? .12 + .1 * Math.Max(0, Math.Sin(u * 7)) : .15, 1, 1, 0, -.2 };
            if (st == "hop") return new[] { D[0], D[1], dY, 0, m ? .12 + .1 * Math.Max(0, Math.Sin(u * 7)) * (1 - TerraMath.SStep(.8, 1, e)) : .15, 1, 1, 0, -.2 };
            if (st == "tug") return new[] { D[0], D[1], dY, 0, .15 - .3 * TerraMath.SStep(.5, 1, e), 1, 1, 0, -.2 + .15 * Math.Sin(Math.PI * TerraMath.SStep(.2, .7, e)) };
            if (st == "turn")
            {
                double k = TerraMath.SStep(.05, .6, e);
                return new[] { D[0], D[1], dY + Math.PI * Sg * k, .06 * Math.Sin(Math.PI * TerraMath.SStep(.05, .6, e)), -.15 * Math.Sin(Math.PI * e), 1, 1 - TerraMath.SStep(0, .3, e), 9, -.9 };
            }
            if (st == "grab") return new[] { D[0], D[1], back, 0, -.05, 1, 0, 9, -.9 };
            if (st == "chase")
            {
                double k = TerraMath.SStep(0, .25, e), p = TerraMath.SStep(.15, .8, e);
                var q = P(1.2 * p, 0);
                double run = p > 0 && p < 1 && m ? Math.Abs(Math.Sin(t * 16)) * .025 : 0;
                return new[] { q[0], q[1], back + (dY - back) * k, run, 0, 1, 0, 10, -1 };
            }
            if (st == "sit")
            {
                double p = -.35 * TerraMath.SStep(0, .3, e);
                var q = P(1.2, 0);
                return new[] { q[0], q[1], dY + (m ? .15 * Math.Sin(u * 1.3) * TerraMath.SStep(.3, .6, e) : 0), Lift(p), p, 1, 0, 0, -.3 };
            }
            if (st == "leave")
            {
                double p = TerraMath.SStep(.15, 1, e), p0 = -.35 * (1 - TerraMath.SStep(0, .15, e));
                var q = P(1.2 + 2.2 * p, 0);
                return new[] { q[0], q[1], dY, p0 < 0 ? Lift(p0) : p > 0 && p < 1 ? trot : 0, p0, 1 - TerraMath.SStep(.8, 1, e), 0, 5, -.7 };
            }
            return new[] { D[0], D[1], dY, 0, 0, 0, 0, 0, 0 };
        }

        static double Lift(double p) => -.075 * Math.Sin(-p) * DOG_S;

        // mgdHop(A, B, u, per, n, yaw): x, y, z, yaw, pitch, wing (NaN: none), size, bone
        double[] Hop(double[] a, double[] b, double u, double per, int n, double yaw)
        {
            double k = Math.Min(n, Math.Floor(u / per)), f = k >= n ? 1 : u / per - k, h = TerraMath.SStep(0, .35, f), g = k / n + h / n;
            var p0 = G(new[] { a[0] + (b[0] - a[0]) * Math.Min(1, g), a[1] + (b[1] - a[1]) * Math.Min(1, g) }, .065 * MAG_S);
            return new[] { p0[0], p0[1] + (k < n && f < .35 ? .05 * Math.Sin(Math.PI * f / .35) : 0), p0[2], yaw, k < n && f > .5 && f < .8 ? .35 : 0, double.NaN, 1, 0 };
        }

        static readonly double[] HIDDEN = { 0, 0, 0, 0, 0, double.NaN, 0, 0 };

        double[] Fly(double[] a, double[] b, double f, double yaw, double sz, double fl)
        {
            double g = Math.Min(1, Math.Max(0, f));
            return new[] { a[0] + (b[0] - a[0]) * g, a[1] + (b[1] - a[1]) * g + Math.Sin(Math.PI * g) * .15, a[2] + (b[2] - a[2]) * g, yaw, -.15, fl, sz, 0 };
        }

        // mgdMagAt(k, st, u, dur, t): magpie 0 pulls the tail, 1 takes the bone
        double[] MagPose(int k, string st, double u, double dur, double t)
        {
            double e = Math.Min(1, u / dur), fl = !ReducedMotion ? .9 * Math.Sin(t * 28 + k * 2) : .5, dY = DY, H = .065 * MAG_S;
            double[] Lp = k != 0 ? P(1.3, .35) : P(-1.2, -.35), Sp = k != 0 ? P(.62, .22) : P(-.52, -.08), Bd = P(.33, 0), Bm = P(.4, .07);
            double yL = k != 0 ? dY + Math.PI : dY, yS = Math.Atan2(D[0] - Sp[0], D[1] - Sp[1]);
            if (st == "come") return (double[])HIDDEN.Clone();
            if (st == "gnaw")
            {
                double f = (u - 1.2 - k * .35) / 1.4;
                if (f < 0) return (double[])HIDDEN.Clone();
                var lw = G(Lp, H);
                double[] a = { lw[0] - Math.Sin(yL) * 1.6, lw[1] + 1.3, lw[2] - Math.Cos(yL) * 1.6 };
                if (f < 1) { var g = Fly(a, lw, f, yL, TerraMath.SStep(0, .15, f), fl); if (f > .85) g[5] = fl * .6; return g; }
                return new[] { lw[0], lw[1], lw[2], yL, 0, double.NaN, 1, 0 };
            }
            if (st == "hop")
            {
                var g = Hop(Lp, Sp, Math.Max(0, u - .3 * k), .6, k != 0 ? 3 : 4, Lerp(yL, yS, TerraMath.SStep(0, .3, e)));
                if (e > .85) g[3] = yS;
                return g;
            }
            if (st == "tug")
            {
                if (k != 0) return Hop(Sp, Sp, u, 1, 1, yS);
                var sw = G(Sp, H);
                double lu = TerraMath.SStep(.15, .35, e) - TerraMath.SStep(.45, .75, e) * .6, f0 = Math.Sin(dY), f1 = Math.Cos(dY);
                return new[] { sw[0] + f0 * .06 * lu, sw[1], sw[2] + f1 * .06 * lu, yS, .55 * lu, double.NaN, 1, 0 };
            }
            if (st == "turn")
            {
                if (k == 0)
                {
                    var sw = G(Sp, H);
                    double b = Math.Sin(Math.PI * e);
                    return new[] { sw[0] - Math.Sin(dY) * .2 * TerraMath.SStep(0, .5, e), sw[1] + .28 * b, sw[2] - Math.Cos(dY) * .2 * TerraMath.SStep(0, .5, e), yS, -.2 * b, b > .05 ? fl : double.NaN, 1, 0 };
                }
                double yB = Math.Atan2(Bd[0] - Bm[0], Bd[1] - Bm[1]);
                return e < .4 ? Hop(Sp, Sp, 0, 1, 1, yS) : Hop(Sp, Bm, u - .4 * dur, .3, 1, Lerp(yS, yB, TerraMath.SStep(.4, .6, e)));
            }
            if (st == "grab")
            {
                if (k == 0) { var sw = G(P(-.72, -.08), H); return new[] { sw[0], sw[1], sw[2], yS, 0, double.NaN, 1, 0 }; }
                var bw = G(Bm, H);
                double yB = Math.Atan2(Bd[0] - Bm[0], Bd[1] - Bm[1]), pk = Math.Sin(Math.PI * TerraMath.SStep(.15, .55, e)), up = TerraMath.SStep(.6, 1, e);
                return new[] { bw[0], bw[1] + .12 * up, bw[2], yB, .6 * pk, up > 0 ? fl : double.NaN, 1, e >= .45 ? 1 : 0 };
            }
            if (st == "chase")
            {
                if (k == 0)
                {
                    var a0 = G(P(-.72, -.08), H); var x0 = G(P(-2.4, -1.2), 1.8);
                    return Fly(a0, x0, e / .8, Math.Atan2(x0[0] - a0[0], x0[2] - a0[2]), 1 - TerraMath.SStep(.6, .8, e), fl);
                }
                var a1 = G(Bm, H + .12); var x1 = G(P(4.2, .2), 1.7);
                var g = Fly(a1, x1, e / .9, dY, 1 - TerraMath.SStep(.75, .9, e), fl);
                g[7] = 1;
                return g;
            }
            return (double[])HIDDEN.Clone();
        }

        // updateMgd302(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                DogShown = false; MagAt.Clear(); Bone = 0;
                if ((Cool -= dt) <= 0) { Cool = 40; if (Ok() && Start()) Cool = 700; }
                return;
            }
            if (BearWithin != null && BearWithin(D[0], D[1], 3.5)) { End(); return; }
            U += dt;
            if (U >= Dur) { Next(); if (St == "off") return; }
            string st = St;
            double u = U, dur = Dur, e = Math.Min(1, u / dur);
            var g = DogPose(st, u, dur, t);
            Bone = 0;
            DogShown = g[5] > .01;
            if (DogShown)
            {
                double x = g[0], z = g[1];
                DogAt = new[] { x + TerraMath.Wdx(x, z), land.StandY(x, z) + g[3] - .0975 * g[6], z + TerraMath.Wdz(x, z), g[2], g[4], DOG_S * g[5], ReducedMotion || g[7] == 0 ? 0 : .6 * Math.Sin(t * g[7]), g[8] };
                if (I <= 3) Bone = 1;
            }
            if (st == "turn" || st == "grab" && e < .45)
            {
                var bw = G(P(.33, 0), .012);
                BoneAt = new[] { bw[0], bw[1], bw[2], DY + Math.PI / 2 };
                Bone = 2;
            }
            MagAt.Clear();
            for (int k = 0; k < 2; k++)
            {
                var b = MagPose(k, st, u, dur, t);
                if (b[6] < .01) continue;
                MagAt.Add(new[] { b[0], b[1], b[2], b[3], b[4], MAG_S * b[6], b[5], b[7] });
                if (b[7] != 0) { Bone = 3; BoneMag = MagAt.Count - 1; }
            }
            bool near = NearCam != null && NearCam(C) && CamDist() < 36;
            if (near)
            {
                if (st == "hop" && (Ch -= dt) <= 0) { Ch = 1.1 + Rand() * .8; Chatter(4 + (int)Math.Floor(Rand() * 3)); }
                if (st == "tug" && e > .3 && Snd < 1) { Snd = 1; this.Beep(900, .06, .012, "triangle", 600); }
                if (st == "turn" && e > .3 && Snd < 2) { Snd = 2; Bark(); Chatter(5); }
                if (st == "chase" && e > .2 && Snd < 3) { Snd = 3; Bark(); }
                if (st == "chase" && e > .55 && Snd < 4) { Snd = 4; Bark(); Chatter(4); }
            }
            if (!Said && st == "grab" && e > .5 && NearCam != null && NearCam(C))
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(GRAB_T, 3.2f);
            }
        }

        // chat(q): q chirps, each with its pitch (the sound is not ported)
        void Chatter(int q) { for (int i = 0; i < q; i++) this.Beep(1650 + Rand() * 250, .035, .005, "square", 1350, i * .075); }
        void Bark() { this.Beep(330, .07, .035, "triangle"); this.Beep(280, .09, .035, "triangle", 0, .14); }
    }
}
