// Butterflies drinking at the water (step U200), the prototype's updateGlb289 in summer: by day, dry, with the camera within
// 44, eleven butterflies (seven blues, two whites, a brimstone and a small copper) come (200 s in, then 8 to 13 minutes after
// each visit; every 40 s while there is no place) to a low bank by the water within 10 of the view (no rock or path, the spot
// .25 out toward the water still above it, no reeds within 1.1, nothing tall toward the camera, nobody within 2, on the screen)
// and sit on spots within .42 of it. One clock runs the scene: they flutter in (3 s, each arriving by 1.4 to 3 s), sit with
// their wings opening and closing slowly, out of step (7 s), burst up (1 s), swirl in a loose cloud round the spot (3.5 s),
// land again (2.5 s), sit (5 s) and scatter, rising (3 s). A resident within 1.3 while they sit sends them up (the second time,
// away). The first time near the view the chronicle notes it, with a message. Looks only: the flutter's sound is not ported,
// nothing is saved. Positions are on the grid; the drawing adds the ground's warp (wdx, wdz).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Puddling : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public Action<double, double, double, double, double> Rustle { get; set; }
        public const string CHRON = "glb1";         // «На сырой берег у воды впервые слетелись бабочки»
        public const string SIP_T = "Бабочки пьют воду на сыром берегу";
        public const int COUNT = 11;                // GLB_N
        public const double SCALE = 2.5;            // GLB_S
        static readonly string[] SEQ = { "in", "sit", "flush", "swirl", "land", "sit2", "away" };
        static readonly double[] SEQ_T = { 3, 7, 1, 3.5, 2.5, 5, 3 };
        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<double, double, bool> ReedNear; // a reed clump within 1.1 of (x, z)
        public bool ReducedMotion;                  // reducedMotion: still wings
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Fly { public double Px, Pz, Ry, Ph, Sx, Sz, Sy, Ta, Sr, Sw, Sh, Ax, Fr; }

        // GLB
        public string St = "off";                   // off, in, sit, flush, swirl, land, sit2, away
        public int I = -1, C = -1, N;
        public double Cool = 200, U, Dur = 1, Cx, Cz, Gy;
        public bool Said;
        public readonly List<Fly> B = new List<Fly>();
        // drawn: each butterfly (x, y, z: its place, warped, .01 × size up; the turn, pitch: Ry·Rx; its size) with its two wings on
        // it turned about z (the left one mirrored), coloured as the k-th of GLB_COL
        public readonly List<double[]> FlyAt = new List<double[]>();   // x, y, z, turn, pitch, wing, size, k
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public Puddling(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 200)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // glbOk(): by day, dry, the camera within 44 (summer, not the snow look)
        bool Ok() => (Eve != null ? Eve() : 0) < .45 && !((WetK != null ? WetK() : 0) > .1) && CamDist() < 44;

        // wsBank(c): a low shore cell (under .5 over the water), nothing on it
        bool Bank(int c, double wy)
        {
            if (land.Cold(c) || land.Obj[c] != 0 || land.Bld[c] != 0 || land.StairCell[c] != 0 || land.BridgeAt[c] != 0 || lands.Hidden(c) || !folk.IsShore(c)) return false;
            return land.StandY(c % land.W + .5, c / land.W + .5) - wy < .5;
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

        // nearCam(c)
        bool NearCam(int c) => TerraMath.JsHypot(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;

        double[] Screen(double x, double y, double z) => Project != null ? Project(x, y, z) : new double[3];

        // glbSite(): the bank spot within 10, nearest (a little at random by the cell)
        double[] Site(double wy)
        {
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double u0 = dx / l, u1 = dz / l, bk = 1e9;
            double[] best = null;
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ()), R = 10;
            for (int j = cj - R; j <= cj + R; j++)
                for (int i = ci - R; i <= ci + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!Bank(c, wy) || land.Rock[c] != 0 || land.Path[c] != 0) continue;
                    double x = i + .5, z = j + .5, d = TerraMath.JsHypot(x - CamX(), z - CamZ());
                    if (d > R) continue;
                    int[] qd = null;
                    foreach (var D in DIRS)
                    {
                        if (Math.Abs(D[0]) + Math.Abs(D[1]) != 1 || !land.Inb(i + D[0], j + D[1]) || !sites.WaterAt(land.Idx(i + D[0], j + D[1]))) continue;
                        qd = D; break;
                    }
                    if (qd == null) continue;
                    double px = x + qd[0] * .25, pz = z + qd[1] * .25;
                    if (land.StandY(px, pz) < wy + .03 || (ReedNear != null && ReedNear(px, pz)) || !Seen(px, pz, u0, u1)
                        || folk.People.Exists(f => TerraMath.JsHypot(f.X - px, f.Z - pz) < 2)) continue;
                    var v = Screen(px + TerraMath.Wdx(px, pz), land.StandY(px, pz), pz + TerraMath.Wdz(px, pz));
                    if (v[2] >= 1 || Math.Abs(v[0]) > .7 || Math.Abs(v[1]) > .65) continue;
                    double k = d + TerraMath.Hash(i + 51, j + 19) * 2;
                    if (k < bk) { bk = k; best = new[] { px, pz, c }; }
                }
            return best;
        }

        // glbStart()
        bool Start(double wy)
        {
            var S = Site(wy);
            if (S == null) return false;
            double cx = S[0], cz = S[1];
            B.Clear();
            for (int k = 0; k < COUNT; k++)
            {
                double[] p = null;
                for (int tr = 0; tr < 40 && p == null; tr++)
                {
                    double r = .42 * Math.Sqrt(Rand()), a = Rand() * 6.283, x = cx + Math.Cos(a) * r, z = cz + Math.Sin(a) * r;
                    if (land.StandY(x, z) >= wy + .02 && !sites.WaterAt(Guide.CellAt(land, x, z)) && B.TrueForAll(o => TerraMath.JsHypot(o.Px - x, o.Pz - z) > .09)) p = new[] { x, z };
                }
                if (p == null) { double ox = cx + (Rand() - .5) * .1, oz = cz + (Rand() - .5) * .1; p = new[] { ox, oz }; }
                double a0 = Rand() * 6.283, d0 = 2 + Rand();
                var fl = new Fly { Px = p[0], Pz = p[1] };
                fl.Ry = Rand() * 6.283; fl.Ph = Rand() * 6.283; fl.Sx = cx + Math.Cos(a0) * d0; fl.Sz = cz + Math.Sin(a0) * d0; fl.Sy = .5 + Rand() * .5; fl.Ta = 1.4 + Rand() * 1.6;
                fl.Sr = .3 + .5 * Rand(); double sg = Rand() < .5 ? -1 : 1; fl.Sw = sg * (1.1 + Rand()); fl.Sh = .3 + .3 * Rand(); fl.Ax = Rand() * 6.283; fl.Fr = .9 + .3 * Rand();
                B.Add(fl);
            }
            C = (int)S[2]; Cx = cx; Cz = cz; Gy = land.StandY(cx, cz); Said = false; I = -1;
            N++;
            Next();
            return true;
        }

        // glbNext()
        void Next()
        {
            I++;
            if (I >= SEQ.Length) { End(); return; }
            St = SEQ[I]; U = 0; Dur = SEQ_T[I];
        }

        // glbEnd()
        void End() { St = "off"; I = -1; Cool = 500 + Rand() * 300; FlyAt.Clear(); }

        // glbClock(): the scene's time
        double Clock()
        {
            double T = 0;
            for (int k = 0; k < I; k++) T += SEQ_T[k];
            return T + U;
        }

        // glbPose(k, T, t): x, y over its spot's ground, z, turn, pitch, wing angle, size
        public double[] Pose(int k, double T, double t)
        {
            var b = B[k];
            bool m = !ReducedMotion;
            double fl = m ? 1.1 * Math.Sin(t * 26 * b.Fr + b.Ph) : .6;
            Func<double, double[]> sw = a => new[] { Cx + Math.Cos(b.Ax + b.Sw * a) * b.Sr, b.Sh + (m ? .12 * Math.Sin(a * 3 + b.Ph) : 0), Cz + Math.Sin(b.Ax + b.Sw * a) * b.Sr };
            Func<double, double[]> sit = a => new[] { b.Px, .004, b.Pz, b.Ry, 0, m ? .75 + .65 * Math.Sin(a * .9 * b.Fr + b.Ph) : .8, 1 };
            if (T < 3)
            {
                if (T >= b.Ta) return sit(T);
                double k2 = T / b.Ta, e = 1 - (1 - k2) * (1 - k2);
                double x = b.Sx + (b.Px - b.Sx) * e + (m ? .15 * Math.Sin(T * 5 + b.Ph) * (1 - e) : 0), z = b.Sz + (b.Pz - b.Sz) * e + (m ? .15 * Math.Cos(T * 4 + b.Ph) * (1 - e) : 0);
                return new[] { x, b.Sy * (1 - e) + (m ? .06 * Math.Sin(T * 7 + b.Ph) : 0) * (1 - e) + .004, z, Math.Atan2(b.Px - b.Sx, b.Pz - b.Sz), -.2, fl, 1 };
            }
            if (T < 10) return sit(T);
            if (T < 11)
            {
                double k2 = TerraMath.SStep(0, 1, (T - 10) / 1);
                var s2 = sw(T - 10);
                return new[] { b.Px + (s2[0] - b.Px) * k2, .004 + (s2[1] - .004) * k2, b.Pz + (s2[2] - b.Pz) * k2, b.Ry + (T - 10) * 3 * b.Sw, -.3, fl, 1 };
            }
            if (T < 14.5)
            {
                var s2 = sw(T - 10);
                return new[] { s2[0], s2[1], s2[2], b.Ax + b.Sw * (T - 10) + Math.PI / 2 * Math.Sign(b.Sw), -.2, fl, 1 };
            }
            if (T < 17)
            {
                double k2 = TerraMath.SStep(0, 1, (T - 14.5) / 2.5);
                var s2 = sw(T - 10);
                return new[] { s2[0] + (b.Px - s2[0]) * k2, s2[1] + (.004 - s2[1]) * k2, s2[2] + (b.Pz - s2[2]) * k2, b.Ry, -.2 * (1 - k2), k2 > .95 ? .8 : fl, 1 };
            }
            if (T < 22) return sit(T);
            double q2 = Math.Min(1, (T - 22) / 3), e2 = q2 * q2, ox = Cx + Math.Cos(b.Ax) * 3.2, oz = Cz + Math.Sin(b.Ax) * 3.2;
            return new[] { b.Px + (ox - b.Px) * e2, .004 + 1.2 * e2 + (m ? .08 * Math.Sin(T * 6 + b.Ph) : 0), b.Pz + (oz - b.Pz) * e2, Math.Atan2(ox - b.Px, oz - b.Pz), -.3, fl, 1 - TerraMath.SStep(.75, 1, q2) };
        }

        // updateGlb289(dt, t), wy the water's height
        public void Update(double dt, double t, double wy)
        {
            if (St == "off")
            {
                FlyAt.Clear();
                if ((Cool -= dt) <= 0) { Cool = 40; if (Ok() && Start(wy)) Cool = 500; }
                return;
            }
            if ((St == "sit" || St == "sit2") && folk.People.Exists(f => TerraMath.JsHypot(f.X - Cx, f.Z - Cz) < 1.3))
            {
                if (St == "sit") { I = 1; Next(); }
                else { I = 5; Next(); }
            }
            U += dt;
            if (U >= Dur) { Next(); if (St == "off") return; }
            double T = Clock();
            FlyAt.Clear();
            for (int k = 0; k < COUNT; k++)
            {
                var p = Pose(k, T, t);
                double S = SCALE * p[6];
                if (S < .01) continue;
                var b = B[k];
                double gy = land.StandY(b.Px, b.Pz), x = p[0] + TerraMath.Wdx(p[0], p[2]), z = p[2] + TerraMath.Wdz(p[0], p[2]), y = Math.Max(gy, land.StandY(p[0], p[2])) + p[1];
                FlyAt.Add(new[] { x, y + .01 * S, z, p[3], p[4], p[5], S, k });
            }
            if (St == "flush" && U <= dt * 1.5 && NearCam(C) && CamDist() < 38 && !ReducedMotion) this.Hiss(2400, 1400, .4, .012, 1.5);
            if (!Said && St == "sit" && U > 1 && NearCam(C))
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SIP_T, 3.2f);
            }
        }
    }
}
