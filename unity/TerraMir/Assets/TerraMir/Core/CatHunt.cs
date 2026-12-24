// The cat and the sparrows (step U204), the prototype's updateKvr299 in summer: by day, not in rain or a storm, with the camera
// within 44, five sparrows peck on open land within 9 of the view and a cat stalks them (300 s in, then 12 to 17 minutes after
// each visit; every 40 s while there is no place). The site: a free level cell with nobody within 3, the bear further than 7 and
// the ground squirrels' scene further than 4, on the screen, nothing tall toward the camera, no water, tree, bush, orchard or
// boulder round it nor a crown on a strip toward the camera, with free land on a line across the view: the cat starts 2.3 out
// one way and the sparrows land again 2.4 out the other. One clock runs over nine states: peck (3 s: the cat walks in), crouch
// (1 s), stalk (3.5 s, in three rushes, the tail low and twitching), freeze (1.2 s), wiggle (.8 s), pounce (.7 s: the sparrows
// burst up just before and fly in an arc to the far spot), miss (1.5 s), sit (3 s) and leave (2.5 s: the cat walks off, the
// sparrows fly away). A bear within 3.5 ends it unless the cat is leaving. The first stalk near the view goes into the chronicle,
// with a message. Looks only: the chirps and the flutter are not ported (the chirps' pitches still draw from the generator),
// nothing is saved. The cat is drawn with the ground's warp, the sparrows without.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class CatHunt : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public Action<double, double, double, double, double> Rustle { get; set; }
        public const string CHRON = "kvr1";         // «Кошка впервые охотилась на воробьёв»
        public const string STALK_T = "Кошка крадётся к воробьям";
        public const int COUNT = 5;                 // KVR_N
        public const double CAT_S = 1.25, BIRD_S = 2;
        static readonly string[] SEQ = { "peck", "crouch", "stalk", "freeze", "wiggle", "pounce", "miss", "sit", "leave" };
        static readonly double[] DUR = { 3, 1, 3.5, 1.2, .8, .7, 1.5, 3, 2.5 };
        static readonly double[] T0 = new double[SEQ.Length];   // KVR_T
        static readonly double[] LANE = { -.7, 0, .7 };
        static readonly double[] LEVEL = { 2.3, -2.4, .55, -.1 };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<double, double, double, bool> BearWithin;     // the bear is out and within r of (x, z)
        public Func<double, double, bool> Busy;     // another ground scene within 4 of (x, z) (the ground squirrels; wild horses, the hedgehog and the capercaillie are not ported)
        public bool ReducedMotion;                  // reducedMotion: no steps, wiggles or hops, set wings
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        static CatHunt() { double T = 0; for (int k = 0; k < SEQ.Length; k++) { T0[k] = T; T += DUR[k]; } }

        // KVR
        public string St = "off";                   // off, peck, crouch, stalk, freeze, wiggle, pounce, miss, sit, leave
        public int I = -1, C = -1, N, Col;
        public double Cool = 300, U, Dur = 1, Ha, Ua, Ch;
        public bool Said, Fl;
        public double[] M = new double[2], C0 = new double[2], C1 = new double[2], P2 = new double[2], F = new double[2], O = new double[2];
        // drawn (rotations YXZ): the cat (CatAt: x, y, z, yaw, pitch, scale x, y, z, the tail's turn about y and then about x) in the
        // coat Cats.COL[Col] when CatShown, its tail at (0, .075, -.11) on it; each shown sparrow (BirdAt: x, y, z, yaw, pitch, size,
        // wing angle), its wings at (0, .03, 0) on it when the wing angle is not 0
        public bool CatShown;
        public readonly double[] CatAt = new double[10];
        public readonly List<double[]> BirdAt = new List<double[]>();
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public CatHunt(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 204)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // kvrOk(): by day, not in rain or a storm (k over .1), the camera within 44 (summer, no snow)
        bool Ok() => (Eve != null ? Eve() : 0) < .6 && !((WetK != null ? WetK() : 0) > .1) && CamDist() < 44;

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

        double[] Screen(double x, double y, double z) => Project != null ? Project(x, y, z) : new double[3];

        bool BearNear(double x, double z, double r) => BearWithin != null && BearWithin(x, z, r);

        // lane(a, r0, r1): free land every .45 from r0 to r1 along a
        bool Lane(double mx, double mz, double y0, double a, double r0, double r1)
        {
            for (double r = r0; r <= r1 + .01; r += .45) if (!Land(mx + Math.Sin(a) * r, mz + Math.Cos(a) * r, y0)) return false;
            return true;
        }

        bool Across(double mx, double mz, double y0, double a)
        {
            if (!Lane(mx, mz, y0, a, .3, 2.4) || !Lane(mx, mz, y0, a + Math.PI, .3, 2.5)) return false;
            foreach (double r in LEVEL) if (!(Math.Abs(land.StandY(mx + Math.Sin(a) * r, mz + Math.Cos(a) * r) - y0) < .2)) return false;
            return true;
        }

        // kvrStart(any)
        bool Start()
        {
            double tx = CamX(), tz = CamZ(), dx = CamPX() - tx, dz = CamPZ() - tz, l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double ux = dx / l, uz = dz / l, ua = Math.Atan2(ux, uz);
            const int R = 9;
            int ci = (int)Math.Floor(tx), cj = (int)Math.Floor(tz), bc = -1;
            double bk = 1e9, bx = 0, bz = 0, bha = 0;
            for (int j = cj - R; j <= cj + R; j++)
                for (int i = ci - R; i <= ci + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    double mx = i + .5, mz = j + .5;
                    if (TerraMath.JsHypot(mx - tx, mz - tz) > R) continue;
                    double y0 = land.StandY(mx, mz);
                    if (!Land(mx, mz, y0)) continue;
                    if (folk.People.Exists(f => TerraMath.JsHypot(f.X - mx, f.Z - mz) < 3) || BearNear(mx, mz, 7) || Busy != null && Busy(mx, mz)) continue;
                    var v = Screen(mx, y0, mz);
                    if (v[2] >= 1 || Math.Abs(v[0]) > .6 || Math.Abs(v[1]) > .55) continue;
                    if (!Seen(mx, mz, ux, uz) || !Open(mx, mz, y0, ux, uz)) continue;
                    double ha = double.NaN;
                    foreach (double a in new[] { ua + 1.57, ua - 1.57, ua + 1.2, ua - 1.2 })
                        if (Across(mx, mz, y0, a)) { ha = a; break; }
                    if (double.IsNaN(ha)) continue;
                    double k = TerraMath.JsHypot(mx - tx, mz - tz) + TerraMath.Hash(i + 71, j + 37) * 2;
                    if (k < bk) { bk = k; bc = c; bx = mx; bz = mz; bha = ha; }
                }
            if (bc < 0) return false;
            double oA = ua + Math.PI + (Rand() < .5 ? .8 : -.8);
            C = bc; Ha = bha; Ua = ua; M = new[] { bx, bz }; C0 = At(2.3); C1 = At(.55); P2 = At(-.1); F = At(-2.4);
            O = new[] { P2[0] + Math.Sin(oA) * 2.2, P2[1] + Math.Cos(oA) * 2.2 };
            Col = (int)Math.Floor(Rand() * Cats.COL.Length); Said = false; Ch = 0; Fl = false; I = -1;
            N++;
            Next();
            return true;
        }

        double[] At(double r) => new[] { M[0] + Math.Sin(Ha) * r, M[1] + Math.Cos(Ha) * r };

        // kvrNext()
        void Next()
        {
            I++;
            if (I >= SEQ.Length) { End(); return; }
            St = SEQ[I]; U = 0; Dur = DUR[I];
        }

        // kvrEnd()
        void End() { St = "off"; I = -1; Cool = 700 + Rand() * 300; CatShown = false; BirdAt.Clear(); }

        // kvrClock()
        public double Clock() => T0[Math.Max(0, I)] + U;

        static double Lerp(double a, double b, double k) => a + Math.Atan2(Math.Sin(b - a), Math.Cos(b - a)) * k;   // glhL

        static double[] Pt(double[] a, double[] b, double k) => new[] { a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k };

        // kvrCatAt(st, u, dur, t): x, z, yaw, y offset, pitch, size, crouch, tail (0 curled, 1 low and twitching, 2 raised)
        public double[] CatPose(string st, double u, double t)
        {
            double e = Math.Min(1, u / Dur);
            bool m = !ReducedMotion;
            double toM = Math.Atan2(M[0] - C0[0], M[1] - C0[1]), step = m ? Math.Abs(Math.Sin(t * 10)) * .006 : 0, toF = Math.Atan2(F[0] - P2[0], F[1] - P2[1]);
            if (st == "peck") return new[] { C0[0], C0[1], toM, .01, -.45, TerraMath.SStep(0, .2, e), 0, 0 };
            if (st == "crouch")
            {
                double k = TerraMath.SStep(0, 1, e);
                return new[] { C0[0], C0[1], toM, .01 * (1 - k), -.45 * (1 - k), 1, k, k > .5 ? 1 : 0 };
            }
            if (st == "stalk")
            {
                double n = Math.Min(2, Math.Floor(u / 1.1667)), f = u / 1.1667 - n, p = (n + TerraMath.SStep(0, .7, f)) / 3;
                bool mv = f < .7 && p < 1;
                var a = Pt(C0, C1, p);
                return new[] { a[0], a[1], toM, mv ? step * .5 : 0, 0, 1, 1, 1 };
            }
            if (st == "freeze") return new[] { C1[0], C1[1], toM, 0, 0, 1, 1, 1 };
            if (st == "wiggle") return new[] { C1[0], C1[1], toM + (m ? .07 * Math.Sin(t * 26) : 0), m ? .006 * Math.Abs(Math.Sin(t * 26)) : 0, 0, 1, 1 - .3 * e, 1 };
            if (st == "pounce")
            {
                double k = TerraMath.SStep(0, 1, e);
                var a = Pt(C1, P2, k);
                return new[] { a[0], a[1], toM, .3 * Math.Sin(Math.PI * e), -.35 * Math.Cos(Math.PI * e), 1, 0, 2 };
            }
            if (st == "miss") return new[] { P2[0], P2[1], Lerp(toM, toF, TerraMath.SStep(.2, 1, e)), 0, -.2 * TerraMath.SStep(0, .4, e), 1, .3 * (1 - e), 2 };
            if (st == "sit") return new[] { P2[0], P2[1], toF + (m ? .25 * Math.Sin(u * 1.3) : 0), .01 * TerraMath.SStep(0, .3, e), -.2 - .25 * TerraMath.SStep(0, .3, e), 1, 0, 0 };
            if (st == "leave")
            {
                double k = TerraMath.SStep(.2, 1, e), yO = Math.Atan2(O[0] - P2[0], O[1] - P2[1]);
                var a = Pt(P2, O, k);
                return new[] { a[0], a[1], Lerp(toF, yO, TerraMath.SStep(0, .25, e)), k > 0 && k < 1 ? step : .01 * (1 - TerraMath.SStep(0, .2, e)), -.45 * (1 - TerraMath.SStep(0, .2, e)), 1 - TerraMath.SStep(.75, 1, e), 0, 2 };
            }
            return new[] { C0[0], C0[1], 0, 0, 0, 0, 0, 0 };
        }

        // kvrPeckAt(k, T, c, t): a sparrow hopping and pecking round c: x, y offset, z, yaw, pitch
        double[] Peck(int k, double T, double[] c)
        {
            bool m = !ReducedMotion;
            double per = .75 + .3 * TerraMath.Hash(k + 3, N + 5), ph = TerraMath.Hash(k + 9, N + 1), q = T / per + ph, n = Math.Floor(q), f = q - n;
            var a = Hop(k, n - 1, c); var b = Hop(k, n, c);
            double h = m ? TerraMath.SStep(0, .18, f) : 1, x = a[0] + (b[0] - a[0]) * h, z = a[1] + (b[1] - a[1]) * h;
            return new[] { x, m && f < .18 ? Math.Sin(Math.PI * f / .18) * .03 : 0, z, Math.Atan2(b[0] - a[0], b[1] - a[1]), m && f > .3 ? .7 * Math.Max(0, Math.Sin((f - .3) * Math.PI * 3)) : 0 };
        }

        // the n-th hop's spot round c
        double[] Hop(int k, double n, double[] c)
        {
            double a = TerraMath.Hash(k * 7 + n, N + 13) * 6.283, r = .3 * Math.Sqrt(TerraMath.Hash(k * 3 + n, N + 17));
            return new[] { c[0] + Math.Sin(a) * r, c[1] + Math.Cos(a) * r };
        }

        // kvrBirdAt(k, T, t): x, y, z, yaw, pitch, wing angle, size
        public double[] BirdPose(int k, double T, double t)
        {
            double ts = T0[5] - .15 + k * .04, tf = ts + 1.3, tl = T0[8] + .5 + k * .25, wing = !ReducedMotion ? .9 * Math.Sin(t * 38 + k) : .5;
            if (T < ts)
            {
                var p = Peck(k, T, M);
                return new[] { p[0], land.StandY(p[0], p[2]) + p[1], p[2], p[3], p[4], 0, TerraMath.SStep(0, .4, T) };
            }
            if (T < tf)
            {
                var p = Peck(k, ts, M); var q = Peck(k, tf + .01, F);
                double e = (T - ts) / 1.3, x = p[0] + (q[0] - p[0]) * e, z = p[2] + (q[2] - p[2]) * e, gp = land.StandY(p[0], p[2]);
                double y = gp + (land.StandY(q[0], q[2]) - gp) * e + Math.Sin(Math.PI * e) * (.9 + (.2 * k) % 3);
                return new[] { x, y, z, Math.Atan2(q[0] - p[0], q[2] - p[2]), -.15, wing, 1 };
            }
            if (T < tl)
            {
                var p = Peck(k, T, F);
                return new[] { p[0], land.StandY(p[0], p[2]) + p[1], p[2], p[3], p[4], 0, 1 };
            }
            var pl = Peck(k, tl, F);
            double el = Math.Min(1, (T - tl) / 1.6), al = Ua + Math.PI + (k - 2) * .3;
            return new[] { pl[0] + Math.Sin(al) * 3 * el, land.StandY(pl[0], pl[2]) + 2 * el, pl[2] + Math.Cos(al) * 3 * el, al, -.2, wing, 1 - TerraMath.SStep(.6, 1, el) };
        }

        // updateKvr299(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                CatShown = false; BirdAt.Clear();
                if ((Cool -= dt) <= 0) { Cool = 40; if (Ok() && Start()) Cool = 700; }
                return;
            }
            if (BearNear(M[0], M[1], 3.5) && St != "leave") { End(); return; }
            U += dt;
            if (U >= Dur) { Next(); if (St == "off") return; }
            string st = St;
            double u = U, T = Clock();
            var g = CatPose(st, u, t);
            double cr = g[6], tw = ReducedMotion ? 0 : Math.Sin(t * 9), sz = CAT_S * g[5];
            CatAt[0] = g[0] + TerraMath.Wdx(g[0], g[1]); CatAt[1] = land.StandY(g[0], g[1]) + g[3] - .012 * cr; CatAt[2] = g[1] + TerraMath.Wdz(g[0], g[1]);
            CatAt[3] = g[2]; CatAt[4] = g[4];
            CatAt[5] = sz; CatAt[6] = sz * (1 - .25 * cr); CatAt[7] = sz * (1 + .08 * cr + (st == "pounce" ? .12 * Math.Sin(Math.PI * u / Dur) : 0));
            CatAt[8] = g[7] == 0 ? .7 : g[7] == 1 ? .25 * tw : Math.Sin(t * 3) * .15;
            CatAt[9] = g[7] == 0 ? -.35 : g[7] == 1 ? .05 : 1.15;
            CatShown = g[5] > .01;
            BirdAt.Clear();
            for (int k = 0; k < COUNT; k++)
            {
                var b = BirdPose(k, T, t);
                if (b[6] < .01) continue;
                bool drawn = land.ArtRevision >= 455;      // step U760: the sparrows sit on the drawn ground as the cat does
                BirdAt.Add(new[] { b[0] + (drawn ? TerraMath.Wdx(b[0], b[2]) : 0), b[1], b[2] + (drawn ? TerraMath.Wdz(b[0], b[2]) : 0), b[3], b[4], BIRD_S * b[6], b[5] });
            }
            bool near = NearCam(C) && CamDist() < 36 && !ReducedMotion;
            double ts = T0[5] - .15;
            if (near)
            {
                if (T < ts && (Ch -= dt) <= 0) { Ch = .5 + Rand() * 1.2; this.Beep(4200 + Rand() * 700, .05, .006, "sine", 3600); }   // a chirp
                if (T >= ts && !Fl) { Fl = true; this.Hiss(1100, 500, .3, .02, .8); this.Beep(4600, .06, .008, "sine", 3900, .05); }
            }
            if (!Said && st == "stalk" && u > .5 && NearCam(C))
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(STALK_T, 3.2f);
            }
        }
    }
}
