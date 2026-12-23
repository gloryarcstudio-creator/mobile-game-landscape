// The dog has a swim (step U207), the prototype's updateKps293 in summer: by day, dry, with the camera within 44, a dog comes (300 s
// in, then 12 to 17 minutes after each swim; every 40 s while there is no place) to a free bank cell within 10 of the view (no
// path, no boulder, on screen) with water two cells out along a side: a swim loop round a point 1.25 out (.5 along, .45 across)
// whose eight points are water at least .14 deep, a dry run in 2.4 back and a run out to the side, nothing tall toward the camera,
// nobody within 2.5, no bear within 7, no other water scene near. One clock: come (2 s), wade in (.9 s, sinking until only the
// head and back show), swim the loop (4.5 s), climb out (1 s), shake (1.6 s: rolling about its length, 36 drops fly) and leave
// (2 s, fading). Its coat darkens while wet. Rings while it is in the water and two as it wades in. A bear within 3.5 ends the
// visit before the swim (later it carries on). The first shake near the view goes into the chronicle, with a message. Looks only:
// the splashes' sounds are not ported, nothing is saved. Positions are on the grid; the drawing adds the ground's warp (the drops
// have it already).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class DogSwim : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public Action<double, double, double, double, double> Rustle { get; set; }
        public const string CHRON = "kps1";         // «Собака впервые купалась и отряхивалась на берегу»
        public const string SHAKE_T = "Собака отряхивается после купания";
        public const int DROPS = 36;                // KPS_N
        public const double SCALE = 1.5;
        static readonly string[] SEQ = { "come", "wade", "swim", "out", "shake", "leave" };
        static readonly double[] DUR = { 2, .9, 4.5, 1, 1.6, 2 };
        static readonly double[][] DIRS = { new double[] { 1, 0 }, new double[] { -1, 0 }, new double[] { 0, 1 }, new double[] { 0, -1 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind)
        public Func<int, bool> NearCam;             // nearCam(c)
        public Func<double, double, double, bool> BearWithin;   // the bear is about and within r of (x, z)
        public Func<double, double, bool> Busy;     // another water scene is near (x, z)
        public Action<double, double> Ripple;       // ripple(x, z): a ring on the water
        public bool ReducedMotion;                  // reducedMotion: no trot bounce, bob or wag, a small roll
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // a drop (KPS.dr): when it leaves in the shake, its angle off the side, which side, its speed, its rise and its height
        public sealed class Drop { public double T0, A, Side, V, Vy, H; }

        // KPS
        public string St = "off";                   // off, come, wade, swim, out, shake, leave
        public int I = -1, C = -1, N;
        public double Cool = 300, U, Dur = 1, Cx, Cz, Sd = 1, Rp;
        public double[] Q = { 0, 1 }, Pq = { 1, 0 }, E = new double[2], E2 = new double[2], H = new double[2], O = new double[2], O2 = new double[2], Sc = new double[2];
        public bool Said, Sp, Hs;
        public readonly List<Drop> Dr = new List<Drop>();
        // drawn (rotations YXZ): the dog (DogAt: warped x, y, z, yaw, pitch, roll, size, the tail's yaw, the tail's pitch) turned,
        // pitched and rolled, 1.5 × size; its tail at (0, .15, -.1) on it turned then pitched; the coat's grey (Col: 1 dry, .62
        // wet); the drops (DropAt: x, y, z)
        public bool DogShown;
        public double Col = 1;
        public double[] DogAt = new double[9];
        public readonly List<double[]> DropAt = new List<double[]>();
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public DogSwim(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 207)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // kpsOk(): by day, dry, the camera within 44 (summer)
        bool Ok() => (Eve != null ? Eve() : 0) < .6 && !((WetK != null ? WetK() : 0) > .1) && CamDist() < 44;

        // wsBank(c): free land by the water, less than .5 above it
        bool Bank(int c, double wy)
        {
            if (land.Obj[c] != 0 || land.Bld[c] != 0 || land.StairCell[c] != 0 || land.BridgeAt[c] != 0 || lands.Hidden(c) || !folk.IsShore(c)) return false;
            return land.StandY(c % land.W + .5, c / land.W + .5) - wy < .5;
        }

        // kdrLand(x, z, y0): free dry land (level 2 or more, no tree, boulder, orchard, fruit tree or arch) within .35 of y0
        bool Dry(double x, double z, double y0)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j), o = land.Obj[c];
            return land.Heights[c] >= 2 && !sites.WaterAt(c) && land.Bld[c] == 0 && land.Rock[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !lands.Hidden(c)
                   && o != Flora.T_TREE && o != Flora.T_BOULDER && o != Flora.T_ORCHARD && o != Flora.T_FRUIT && o != Flora.T_ARCH && Math.Abs(land.StandY(x, z) - y0) < .35;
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

        // kpsStart(any)
        bool Start(double wl)
        {
            double tx = CamX(), tz = CamZ(), dx = CamPX() - tx, dz = CamPZ() - tz, l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double u0 = dx / l, u1 = dz / l, bk = 1e9;
            const int R = 10;
            int ci = (int)Math.Floor(tx), cj = (int)Math.Floor(tz);
            bool found = false;
            int bc = 0; double bx = 0, bz = 0, bsd = 0, bes = 0; double[] bq = null;
            for (int j = cj - R; j <= cj + R; j++)
                for (int i = ci - R; i <= ci + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    double cx = i + .5, cz = j + .5;
                    if (TerraMath.JsHypot(cx - tx, cz - tz) > R || !Bank(c, wl) || land.Path[c] != 0 || land.Rock[c] != 0) continue;
                    if (folk.People.Exists(f => TerraMath.JsHypot(f.X - cx, f.Z - cz) < 2.5) || BearWithin != null && BearWithin(cx, cz, 7) || Busy != null && Busy(cx, cz)) continue;
                    var v = Project != null ? Project(cx + TerraMath.Wdx(cx, cz), land.StandY(cx, cz), cz + TerraMath.Wdz(cx, cz)) : new double[3];
                    if (v[2] >= 1 || Math.Abs(v[0]) > .6 || Math.Abs(v[1]) > .55) continue;
                    double y0 = land.StandY(cx, cz);
                    foreach (var q in DIRS)
                    {
                        int qi = (int)q[0], qj = (int)q[1];
                        if (!land.Inb(i + qi, j + qj) || !sites.WaterAt(land.Idx(i + qi, j + qj)) || !land.Inb(i + 2 * qi, j + 2 * qj) || !sites.WaterAt(land.Idx(i + 2 * qi, j + 2 * qj))) continue;
                        double p0 = q[1], p1 = -q[0], s0 = cx + q[0] * 1.25, s1 = cz + q[1] * 1.25;
                        bool ok = true;
                        for (int k = 0; k < 8 && ok; k++)
                        {
                            double a = k * Math.PI / 4, x = s0 - q[0] * .5 * Math.Cos(a) + p0 * .45 * Math.Sin(a), z = s1 - q[1] * .5 * Math.Cos(a) + p1 * .45 * Math.Sin(a);
                            if (!sites.WaterAt(Guide.CellAt(land, x, z)) || wl - land.SampleY(x, z) < .14) ok = false;
                        }
                        if (!ok) continue;
                        double es = .2;
                        for (double s2 = .25; s2 <= .5; s2 += .05)
                        {
                            if (land.StandY(cx + q[0] * s2, cz + q[1] * s2) < wl + .04) break;
                            es = s2;
                        }
                        double sd = 0;
                        foreach (double s3 in new double[] { 1, -1 })
                        {
                            double ex = cx + q[0] * es + p0 * s3 * .35, ez = cz + q[1] * es + p1 * s3 * .35;
                            if (land.StandY(ex, ez) < wl + .03 || !Dry(ex - q[0] * .3, ez - q[1] * .3, y0)) continue;
                            bool ok2 = true;
                            for (double r = .6; r <= 2.41 && ok2; r += .45)
                                if (!Dry(cx - q[0] * r, cz - q[1] * r, y0) || !Dry(cx - q[0] * r * .75 + p0 * s3 * r * .75, cz - q[1] * r * .75 + p1 * s3 * r * .75, y0)) ok2 = false;
                            if (ok2) { sd = s3; break; }
                        }
                        if (sd == 0) continue;
                        if (!Seen(cx + q[0] * .6, cz + q[1] * .6, u0, u1)) continue;
                        double kk = TerraMath.JsHypot(cx - tx, cz - tz) + TerraMath.Hash(i + 17, j + 71) * 2 + Math.Max(0, y0 - wl - .2) * 3;
                        if (kk < bk) { bk = kk; found = true; bc = c; bx = cx; bz = cz; bq = q; bsd = sd; bes = es; }
                    }
                }
            if (!found) return false;
            C = bc; Cx = bx; Cz = bz; Q = new[] { bq[0], bq[1] }; Pq = new[] { bq[1], -bq[0] }; Sd = bsd;
            Sc = new[] { bx + bq[0] * 1.25, bz + bq[1] * 1.25 };
            E = new[] { bx + bq[0] * bes, bz + bq[1] * bes };
            E2 = new[] { E[0] + Pq[0] * bsd * .35, E[1] + Pq[1] * bsd * .35 };
            H = new[] { E2[0] - bq[0] * .3, E2[1] - bq[1] * .3 };
            Dr.Clear();
            for (int k = 0; k < DROPS; k++)
            {
                double side = Rand() < .5 ? 1 : -1, a = (Rand() - .5) * 1.4;
                Dr.Add(new Drop { T0 = .1 + Rand() * 1.05, A = a, Side = side, V = .9 + Rand() * .8, Vy = .7 + Rand() * .9, H = .1 + Rand() * .12 });
            }
            O = new[] { bx - bq[0] * 2.4, bz - bq[1] * 2.4 };
            O2 = new[] { bx - bq[0] * 1.8 + Pq[0] * bsd * 1.8, bz - bq[1] * 1.8 + Pq[1] * bsd * 1.8 };
            Rp = 0; Said = false; Sp = false; Hs = false; I = -1;
            N++;
            Next();
            return true;
        }

        // kpsNext()
        void Next()
        {
            I++;
            if (I >= SEQ.Length) { End(); return; }
            St = SEQ[I]; U = 0; Dur = DUR[I];
        }

        // kpsEnd()
        void End() { St = "off"; I = -1; Cool = 700 + Rand() * 300; DogShown = false; DropAt.Clear(); }

        double[] Loop(double a) => new[] { Sc[0] - Q[0] * .5 * Math.Cos(a) + Pq[0] * .45 * Math.Sin(a) * Sd, Sc[1] - Q[1] * .5 * Math.Cos(a) + Pq[1] * .45 * Math.Sin(a) * Sd };

        // kpsPose(st, u, dur, t): x, z, y, yaw, pitch, roll, size, wag speed, wet
        public double[] Pose(string st, double u, double dur, double t, double wl)
        {
            bool m = !ReducedMotion;
            double e = Math.Min(1, u / dur), sw = wl - .25, hp = m ? Math.Abs(Math.Sin(t * 15)) * .035 : 0, s0 = Sc[0] - Q[0] * .5, s1 = Sc[1] - Q[1] * .5;
            if (st == "come")
            {
                double k2 = 1 - (1 - e) * (1 - e), x = O[0] + (E[0] - O[0]) * k2, z = O[1] + (E[1] - O[1]) * k2;
                return new[] { x, z, land.StandY(x, z) + (e < .95 ? hp : 0), Math.Atan2(E[0] - O[0], E[1] - O[1]), 0, 0, TerraMath.SStep(0, .2, e), 12, 0 };
            }
            if (st == "wade")
            {
                double k2 = TerraMath.SStep(0, 1, e), x = E[0] + (s0 - E[0]) * k2, z = E[1] + (s1 - E[1]) * k2, g = Math.Max(land.StandY(x, z), sw);
                return new[] { x, z, g + (sw - g) * TerraMath.SStep(.3, 1, e), Math.Atan2(Q[0], Q[1]), -.12 * TerraMath.SStep(.4, 1, e), 0, 1, 6, TerraMath.SStep(.4, 1, e) };
            }
            if (st == "swim")
            {
                double a = 6.283 * TerraMath.SStep(0, 1, e);
                var p = Loop(a); var p2 = Loop(a + .02);
                return new[] { p[0], p[1], sw + (m ? .012 * Math.Sin(t * 5) : 0), Math.Atan2(p2[0] - p[0], p2[1] - p[1]), -.2, 0, 1, 3, 1 };
            }
            if (st == "out")
            {
                double k2 = TerraMath.SStep(0, 1, e), x = s0 + (H[0] - s0) * k2, z = s1 + (H[1] - s1) * k2, g = land.StandY(x, z);
                return new[] { x, z, Math.Max(g, sw + (g - sw) * TerraMath.SStep(0, .7, e)), Math.Atan2(H[0] - s0, H[1] - s1), -.12 * (1 - TerraMath.SStep(.4, .9, e)) + .15 * Math.Sin(Math.PI * TerraMath.SStep(.3, .8, e)), 0, 1, 6, 1 };
            }
            double yaw = Math.Atan2(H[0] - s0, H[1] - s1);
            if (st == "shake")
            {
                double env = Math.Sin(Math.PI * Math.Min(1, e / .85)), roll = m ? .55 * env * Math.Sin(t * 45) : .2 * env;
                return new[] { H[0], H[1], land.StandY(H[0], H[1]), yaw, 0, roll, 1, 14, 1 - TerraMath.SStep(.3, 1, e) * .7 };
            }
            double kl = TerraMath.SStep(.1, 1, e), lx = H[0] + (O2[0] - H[0]) * kl, lz = H[1] + (O2[1] - H[1]) * kl;
            return new[] { lx, lz, land.StandY(lx, lz) + (kl > 0 && kl < 1 ? hp : 0), e < .1 ? yaw : Math.Atan2(O2[0] - H[0], O2[1] - H[1]), 0, 0, 1 - TerraMath.SStep(.7, 1, e), 12, .3 };
        }

        // updateKps293(dt, t), wy the water's height
        public void Update(double dt, double t, double wy)
        {
            if (St == "off")
            {
                DogShown = false; DropAt.Clear();
                if ((Cool -= dt) <= 0) { Cool = 40; if (Ok() && Start(wy)) Cool = 700; }
                return;
            }
            if (I < SEQ.Length - 1 && BearWithin != null && BearWithin(Cx, Cz, 3.5) && I < 1) { End(); return; }
            U += dt;
            if (U >= Dur) { Next(); if (St == "off") return; }
            string st = St;
            double u = U;
            bool near = NearCam != null && NearCam(C) && CamDist() < 38 && !ReducedMotion;
            var P = Pose(st, u, Dur, t, wy);
            double px = P[0] + TerraMath.Wdx(P[0], P[1]), pz = P[1] + TerraMath.Wdz(P[0], P[1]);
            DogAt = new[] { px, P[2], pz, P[3], P[4], P[5], SCALE * Math.Max(.001, P[6]), ReducedMotion ? 0 : .6 * Math.Sin(t * P[7]), st == "swim" ? -.1 : -.75 };
            DogShown = P[6] > .01;
            Col = 1 - .38 * P[8];
            DropAt.Clear();
            if (st == "shake")
            {
                double yaw = P[3], fx = Math.Sin(yaw), fz = Math.Cos(yaw), gx = Math.Cos(yaw), gz = -Math.Sin(yaw);
                foreach (var d in Dr)
                {
                    double tt = u - d.T0;
                    if (tt <= 0 || tt > .75) continue;
                    double ca = Math.Cos(d.A), sa = Math.Sin(d.A), vx = (gx * ca * d.Side + fx * sa) * d.V, vz = (gz * ca * d.Side + fz * sa) * d.V, x = px + vx * tt, z = pz + vz * tt, y = P[2] + d.H * 1.5 + d.Vy * tt - 4.9 * tt * tt;
                    if (y < land.StandY(x, z) - .02) continue;
                    DropAt.Add(new[] { x, y, z });
                }
            }
            bool inW = st == "swim" || st == "wade" && u > .4 || st == "out" && u < .5;
            if (inW && (Rp -= dt) <= 0) { Rp = .35; Ripple?.Invoke(P[0], P[1]); }
            if (st == "wade" && u > .45 && !Sp)
            {
                Sp = true;
                Ripple?.Invoke(P[0] + Pq[0] * .15, P[1] + Pq[1] * .15); Ripple?.Invoke(P[0] - Pq[0] * .15, P[1] - Pq[1] * .15); if (near) this.Hiss(1400, 500, .35, .02, 1);
            }
            if (st == "shake" && u > .1 && !Hs) { Hs = true; if (near) this.Hiss(2600, 1600, .9, .014, 1.4); }
            if (!Said && st == "shake" && u > .3 && NearCam != null && NearCam(C))
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SHAKE_T, 3.2f);
            }
        }
    }
}
