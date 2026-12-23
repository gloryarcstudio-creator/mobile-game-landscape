// A cat carries her kittens (step U208), the prototype's updateKtn306 in summer: by day, dry, with the camera within 44, a mother cat
// comes (320 s in, then 12 to 17 minutes after each visit; every 40 s while there is no place) to free level land within 9 of the
// view (on screen, nothing tall toward the camera, open round, nobody within 2.5, no bear within 7, no dog, horse or other ground
// scene near) with a flat lane across the view. Three kittens lie in a nest .7 one way along it; one clock: she comes from 1.75 out
// (2 s), then for each kitten picks it up by the scruff (.8 s), carries it to a sunny spot .7 the other way (2.2 s), puts it down
// (.7 s) and goes back (2 s, not after the last); she lies down on her side toward the camera (1.6 s), nurses (4 s), rests (4 s)
// and all fade (.8 s). A bear within 3.5 ends the visit. The first carry near the view goes into the chronicle, with a message.
// Looks only: the mews, her «мрр» and the purr are not ported (the mews' timing and pitch still draw from the generator), nothing
// is saved. Positions are on the grid; the kittens' come with the ground's warp, the mother's drawing adds it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class CatKittens : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public const string CHRON = "ktn1";         // «Кошка впервые перенесла котят на новое место»
        public const string CARRY_T = "Кошка переносит котят";
        public const double MUM_S = 1.25, KIT_S = .55;   // KTN_MS, KTN_KS
        public static readonly string[] SEQ = { "come", "pick0", "carry0", "drop0", "back0", "pick1", "carry1", "drop1", "back1", "pick2", "carry2", "drop2", "lie", "nurse", "rest", "fade" };
        static readonly double[] DUR = { 2, .8, 2.2, .7, 2, .8, 2.2, .7, 2, .8, 2.2, .7, 1.6, 4, 4, .8 };
        static readonly double[] T0 = new double[16];     // KTN_T: when each state starts on the clock
        static readonly int[] PI = { 1, 5, 9 }, DI = { 3, 7, 11 };   // KTN_PI, KTN_DI: each kitten's pick and drop
        const int LI = 12;                                 // KTN_LI: lie
        static readonly double[][] NEST = { new[] { -.04, -.08 }, new[] { .07, .03 }, new[] { -.06, .09 } };   // [to the camera side, along]
        static readonly double[] SL = { .11, 0, -.11 };    // the slots along the lane at the sunny spot
        static readonly double[] BS = { -.12, 0, .27 };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind)
        public Func<double, double, double, bool> BearWithin;   // the bear is about and within r of (x, z)
        public Func<double, double, bool> Busy;     // a dog within 3, a horse within 4 or another ground scene within 4 of (x, z)
        public bool ReducedMotion;                  // reducedMotion: no wobble, sway or step bounce
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        static CatKittens()
        {
            double T = 0;
            for (int k = 0; k < DUR.Length; k++) { T0[k] = T; T += DUR[k]; }
        }

        // a pose: the mother's (x, z on the grid; ry, pitch, roll, size, tail 0 raised .. 1 lying, step) or a kitten's (x, y, z
        // warped; ry, pitch, size, hang)
        sealed class Pose { public double X, Y, Z, Ry, Pitch, Roll, Size = 1, Tail; public bool Step, Hang; }

        // KTN
        public string St = "off";
        public int I = -1, C = -1, N, Col;
        public double Cool = 320, U, Dur = 1, Ha, Ua, L, Y0, Mry, Ch, Pr;
        public double[] M = new double[2], Cs = { 1, 0 }, F = { 0, 1 }, Nest = new double[2], S = new double[2], From = new double[2];
        public int[] Kc = new int[3];
        public bool Said;
        // drawn (rotations YXZ): the mother (MumAt: warped x, y, z, yaw, pitch, roll, size, the tail's yaw and pitch) in the coat
        // Cats.COL[Col]; her tail at (0, .075, -.11) on her turned then pitched; each shown kitten (KitAt: x, y, z, yaw, pitch,
        // size, the tail's yaw and pitch, its coat) the same way with the cats' meshes
        public bool MumShown;
        public double[] MumAt = new double[9];
        public readonly List<double[]> KitAt = new List<double[]>();
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public CatKittens(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 208)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // ktnOk(): by day, dry, the camera within 44 (summer, no snow)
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

        // ktnP(b, a, c): a along the lane, c to the camera side
        double[] P(double[] b, double a, double c) => new[] { b[0] + F[0] * a + Cs[0] * c, b[1] + F[1] * a + Cs[1] * c };

        // ktnStart(any)
        bool Start()
        {
            double tx = CamX(), tz = CamZ(), dx = CamPX() - tx, dz = CamPZ() - tz, l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double u0 = dx / l, u1 = dz / l, ua = Math.Atan2(u0, u1), bk = 1e9;
            const int R = 9;
            int ci = (int)Math.Floor(tx), cj = (int)Math.Floor(tz);
            bool found = false;
            int bc = 0; double bx = 0, bz = 0, by = 0, bha = 0, bL = 0; double[] bf = null, bcs = null;
            for (int j = cj - R; j <= cj + R; j++)
                for (int i = ci - R; i <= ci + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    double mx = i + .5, mz = j + .5;
                    if (TerraMath.JsHypot(mx - tx, mz - tz) > R) continue;
                    double y0 = land.StandY(mx, mz);
                    if (!Dry(mx, mz, y0)) continue;
                    if (folk.People.Exists(p => TerraMath.JsHypot(p.X - mx, p.Z - mz) < 2.5) || BearWithin != null && BearWithin(mx, mz, 7) || Busy != null && Busy(mx, mz)) continue;
                    var v = Project != null ? Project(mx, y0, mz) : new double[3];
                    if (v[2] >= 1 || Math.Abs(v[0]) > .6 || Math.Abs(v[1]) > .55) continue;
                    if (!Seen(mx, mz, u0, u1) || !Open(mx, mz, y0, u0, u1)) continue;
                    bool got = false;
                    double gha = 0, gL = 0; double[] gf = null, gcs = null;
                    foreach (double ha in new[] { ua + 1.57, ua - 1.57, ua + 1.2, ua - 1.2 })
                    {
                        double[] f = { Math.Sin(ha), Math.Cos(ha) }, xs = { Math.Cos(ha), -Math.Sin(ha) };
                        double sg = xs[0] * u0 + xs[1] * u1 > 0 ? 1 : -1;
                        double[] cs = { xs[0] * sg, xs[1] * sg };
                        bool ok = true;
                        for (double a = -1.8; a <= 1.01 && ok; a += .2)
                            foreach (double b in BS)
                            {
                                double x = mx + f[0] * a + cs[0] * b, z = mz + f[1] * a + cs[1] * b;
                                if (!Dry(x, z, y0) || Math.Abs(land.StandY(x, z) - y0) > .04) { ok = false; break; }
                            }
                        if (ok) { got = true; gha = ha; gf = f; gcs = cs; gL = sg > 0 ? ha : ha + Math.PI; break; }
                    }
                    if (!got) continue;
                    double k = TerraMath.JsHypot(mx - tx, mz - tz) + TerraMath.Hash(i + 53, j + 91) * 2;
                    if (k < bk) { bk = k; found = true; bc = c; bx = mx; bz = mz; by = y0; bha = gha; bf = gf; bcs = gcs; bL = gL; }
                }
            if (!found) return false;
            int c0 = (int)Math.Floor(Rand() * Cats.COL.Length);
            C = bc; M = new[] { bx, bz }; Ha = bha; Ua = ua; F = bf; Cs = bcs; L = bL; Y0 = by; Col = c0;
            Kc = new[] { c0, (c0 + 2) % Cats.COL.Length, (c0 + 3) % Cats.COL.Length };
            Said = false; Ch = .8; Pr = 0; I = -1;
            Nest = P(M, -.7, 0); S = P(M, .7, 0); From = P(M, -1.75, 0);
            N++;
            Next();
            return true;
        }

        // ktnNext()
        void Next()
        {
            I++;
            if (I >= SEQ.Length) { End(); return; }
            St = SEQ[I]; U = 0; Dur = DUR[I];
        }

        // ktnEnd()
        void End() { St = "off"; I = -1; Cool = 700 + Rand() * 300; MumShown = false; KitAt.Clear(); }

        // ktnClock()
        public double Clock() => T0[Math.Max(0, I)] + U;

        static string Base(string st) => st.Length > 0 && char.IsDigit(st[st.Length - 1]) ? st.Substring(0, st.Length - 1) : st;
        static int Num(string st) => st.Length > 0 && char.IsDigit(st[st.Length - 1]) ? st[st.Length - 1] - '0' : 0;

        Pose At(double[] a, double[] b, double g, double ry) => new Pose { X = a[0] + (b[0] - a[0]) * g, Z = a[1] + (b[1] - a[1]) * g, Ry = ry, Step = g > 0 && g < 1 };
        double[] Pk(int j) => P(Nest, NEST[j][1] + (j != 0 ? .16 : -.16), NEST[j][0]);
        double[] Dk(int j) => P(S, SL[j] - .16, .17);

        // ktnMumAt(st, u, dur, t)
        Pose MumPose(string st, double u, double dur, double t)
        {
            double e = Math.Min(1, u / dur), ha = Ha, bk = Ha + Math.PI;
            bool m = !ReducedMotion;
            string b = Base(st);
            int k = Num(st);
            if (b == "come") { var p = At(From, Pk(0), TerraMath.SStep(0, 1, e), ha); p.Size = TerraMath.SStep(0, .15, e); return p; }
            if (b == "pick")
            {
                var pp = Pk(k); var p = At(pp, pp, 0, k != 0 ? bk : ha);
                p.Pitch = .45 * (TerraMath.SStep(0, .35, e) - TerraMath.SStep(.6, 1, e)) - .12 * TerraMath.SStep(.6, 1, e);
                return p;
            }
            if (b == "carry") { var p = At(Pk(k), Dk(k), TerraMath.SStep(.15, 1, e), k != 0 && e < .2 ? Lerp(bk, ha, TerraMath.SStep(0, .2, e)) : ha); p.Pitch = -.12; return p; }
            if (b == "drop")
            {
                var dd = Dk(k); var p = At(dd, dd, 0, ha);
                p.Pitch = -.12 * (1 - TerraMath.SStep(0, .3, e)) + .45 * (TerraMath.SStep(0, .35, e) - TerraMath.SStep(.65, 1, e));
                return p;
            }
            if (b == "back") return At(Dk(k), Pk(k + 1), TerraMath.SStep(.15, 1, e), e < .2 ? Lerp(ha, bk, TerraMath.SStep(0, .2, e)) : bk);
            if (b == "lie")
            {
                var p = At(Dk(2), S, TerraMath.SStep(0, .3, e), Lerp(ha, L, TerraMath.SStep(.2, .5, e)));
                p.Roll = 1.25 * TerraMath.SStep(.5, 1, e); p.Tail = TerraMath.SStep(.5, 1, e);
                return p;
            }
            var pl = At(S, S, 0, L + (m && b == "nurse" ? .06 * Math.Sin(t * 1.3) : 0));
            pl.Roll = 1.25; pl.Tail = 1;
            if (b == "fade") pl.Size = 1 - TerraMath.SStep(0, 1, e);
            return pl;
        }

        // (x, y, z) turned by the rotation (pitch, yaw, roll) in the order YXZ
        static double[] Turn(double pitch, double yaw, double roll, double x, double y, double z)
        {
            double cr = Math.Cos(roll), sr = Math.Sin(roll), cp = Math.Cos(pitch), sp = Math.Sin(pitch), cy = Math.Cos(yaw), sy = Math.Sin(yaw);
            double x1 = cr * x - sr * y, y1 = sr * x + cr * y, z1 = z;
            double y2 = cp * y1 - sp * z1, z2 = sp * y1 + cp * z1;
            return new[] { cy * x1 + sy * z2, y2, -sy * x1 + cy * z2 };
        }

        Pose Ground(double[] p, double ry, double pitch, double size) =>
            new Pose { X = p[0] + TerraMath.Wdx(p[0], p[1]), Y = land.StandY(p[0], p[1]), Z = p[1] + TerraMath.Wdz(p[0], p[1]), Ry = ry, Pitch = pitch, Size = size };

        Pose Wobble(int j, double[] p, double ry, double t)
        {
            bool m = !ReducedMotion;
            var g = Ground(p, ry + (m ? .45 * Math.Sin(t * .9 + j * 2.3) : 0), m ? .12 * Math.Sin(t * 2.1 + j) : 0, 1);
            if (m) g.Y += .004 * Math.Abs(Math.Sin(t * 7 + j * 2));
            return g;
        }

        // hang(): by the scruff (its point (0, .15, .02)) from the mother's mouth (her point (0, .11, .13)), head up, swinging
        Pose Hanging(double[] mouth, double t)
        {
            double pitch = -1.35 + (!ReducedMotion ? .12 * Math.Sin(t * 7) : 0);
            var w = Turn(pitch, Mry, 0, 0 * KIT_S, .15 * KIT_S, .02 * KIT_S);
            return new Pose { X = mouth[0] - w[0], Y = mouth[1] - w[1], Z = mouth[2] - w[2], Ry = Mry, Pitch = pitch, Size = 1, Hang = true };
        }

        static Pose Mix(Pose a, Pose b, double g) => new Pose
        {
            X = a.X + (b.X - a.X) * g, Y = a.Y + (b.Y - a.Y) * g, Z = a.Z + (b.Z - a.Z) * g, Ry = Lerp(a.Ry, b.Ry, g), Pitch = a.Pitch + (b.Pitch - a.Pitch) * g,
            Size = a.Size + (b.Size - a.Size) * g, Hang = g < .5 ? a.Hang : b.Hang
        };

        // ktnKitAt(j, st, u, dur, t, MM): mouth is the mother's mouth in the world
        Pose KitPose(int j, string st, double u, double dur, double t, double[] mouth)
        {
            double e = Math.Min(1, u / dur);
            bool m = !ReducedMotion;
            string b = Base(st);
            int k = Num(st);
            double[] nest = P(Nest, NEST[j][1], NEST[j][0]), slot = P(S, SL[j], .17);
            double fb = Math.Atan2(-Cs[0], -Cs[1]);
            if (I < PI[j]) { var w0 = Wobble(j, nest, j * 2.1, t); w0.Size = TerraMath.SStep(0, .3, Clock()); return w0; }
            if (I == PI[j]) { double gp = TerraMath.SStep(.45, .85, e); return gp <= 0 ? Wobble(j, nest, j * 2.1, t) : Mix(Wobble(j, nest, j * 2.1, t), Hanging(mouth, t), gp); }
            if (b == "carry" && k == j) return Hanging(mouth, t);
            if (I == DI[j]) return Mix(Hanging(mouth, t), Ground(slot, fb, 0, 1), TerraMath.SStep(.2, .75, e));
            if (I < LI) return Wobble(j, slot, fb, t);
            double g = I == LI ? TerraMath.SStep(.4, 1, e) : 1;
            var pg = P(S, SL[j], .17 - .03 * g);
            return Ground(pg, Lerp(fb + (m && I == LI ? .3 * Math.Sin(t * .9 + j * 2.3) * (1 - g) : 0), fb, g), .25 * g + (m && b == "nurse" ? .08 * Math.Sin(t * 6 + j * 1.7) : 0), b == "fade" ? 1 - TerraMath.SStep(0, 1, e) : 1);
        }

        // updateKtn306(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                MumShown = false; KitAt.Clear();
                if ((Cool -= dt) <= 0) { Cool = 40; if (Ok() && Start()) Cool = 700; }
                return;
            }
            if (BearWithin != null && BearWithin(M[0], M[1], 3.5)) { End(); return; }
            double u0 = U;
            U += dt;
            if (U >= Dur) { Next(); if (St == "off") return; }
            string st = St;
            double u = U, dur = Dur;
            var mo = MumPose(st, u, dur, t);
            bool m = !ReducedMotion;
            double r = mo.Roll;
            double lift = MUM_S * Math.Max(0, TerraMath.JsHypot(.07 * Math.Sin(r), .063 * Math.Cos(r)) - .065 * Math.Cos(r));
            double mx = mo.X + TerraMath.Wdx(mo.X, mo.Z), my = land.StandY(mo.X, mo.Z) + lift + (mo.Step && m ? .006 * Math.Abs(Math.Sin(t * 10)) : 0), mz = mo.Z + TerraMath.Wdz(mo.X, mo.Z);
            double ms = MUM_S * Math.Max(.001, mo.Size), tl = mo.Tail;
            Mry = mo.Ry;
            MumAt = new[] { mx, my, mz, mo.Ry, mo.Pitch, r, ms, m ? .3 * (1 - tl) * Math.Sin(t * 3) + .35 * tl * Math.Sin(t * 2.3) : 0, 1.1 * (1 - tl) + .05 * tl };
            MumShown = mo.Size > .01;
            var mw = Turn(mo.Pitch, mo.Ry, r, 0, .11 * ms, .13 * ms);
            double[] mouth = { mx + mw[0], my + mw[1], mz + mw[2] };
            KitAt.Clear();
            for (int j = 0; j < 3; j++)
            {
                var q = KitPose(j, st, u, dur, t, mouth);
                if (q.Size < .01) continue;
                KitAt.Add(new[] { q.X, q.Y, q.Z, q.Ry, q.Pitch, KIT_S * q.Size, m && !q.Hang ? .3 * Math.Sin(t * 4 + j * 2) : 0, q.Hang ? -.2 : .95, Kc[j] });
            }
            bool near = TerraMath.JsHypot(M[0] - CamX(), M[1] - CamZ()) < 14 && CamDist() < 36 && !ReducedMotion;
            string b = Base(st);
            if (near)
            {
                if (I < LI && (Ch -= dt) <= 0) { Ch = .7 + Rand() * 1.1; double f0 = 1050 + Rand() * 350; this.Beep(f0, .16, .005, "sine", f0 * 1.3); this.Beep(f0 * 1.25, .12, .004, "sine", f0 * .9, .15); }   // a mew
                if (b == "pick" && u0 < .3 && u >= .3) this.Beep(420, .1, .006, "triangle", 560);
                if ((b == "nurse" || b == "rest") && (Pr -= dt) <= 0) { Pr = .5; this.Beep(46, .45, .012, "sawtooth", 42); }
            }
            if (!Said && st == "carry0" && u > .5 && near)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(CARRY_T, 3.2f);
            }
        }
    }
}
