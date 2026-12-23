// The raccoon (step U201), the prototype's updateRaccoon284 in summer: in the evening (eve between .4 and .85), not in heavy rain
// or a storm, with the camera within 44, a raccoon comes (160 s in, then 7 to 11 minutes after each visit; every 30 s while there
// is no place) to the best low bank within 9 of a point 2 from the view toward the camera: free shore ground less than .5 above
// the water, on the screen, no boulder or path on it, nothing tall toward the camera, nobody within 2.5, two cells of water
// straight out from it, level free land 2.2 straight back and a way out 2.6 long (turned .7 to one side or the other, else
// straight back). Every pose is a function of the state and its clock: it walks from 2.2 inland to the water's edge, sniffs
// (1.2 s), washes its food with its front paws in the water (5 s; rings and drops), pulls it out (.8 s), sits up eating a
// crayfish (3.5 s), turns its head to the camera (1.2 s) and waddles off, shrinking into the grass. A resident within .9 or its
// bank going sends it off early. The first meal near the view goes into the chronicle, with a message. Looks only: its dabbling
// and chittering are not ported, nothing is saved. Positions are on the grid; the drawing adds the ground's warp (wdx, wdz).
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Raccoon : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public Action<double, double, double, double, double> Rustle { get; set; }
        public const string CHRON = "ent1";         // «У воды впервые полоскал еду енот»
        public const string WASH_T = "Енот полощет еду у воды";
        public const double SCALE = 1.4;            // ENT_S
        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        static readonly double[] TURNS = { .7, -.7, 0 };   // the way out: turned off straight back
        static readonly double[][] HIPS = { new[] { .032, .05 }, new[] { -.032, .05 }, new[] { .032, -.05 }, new[] { -.032, -.05 } };
        public static double[][] Hips => HIPS;     // the legs' places (x, z) on the body: front left, front right, hind left, hind right
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Action<double, double> Ripple;       // ripple(x, z): a ring on the water
        public bool ReducedMotion;                  // reducedMotion: still legs and tail, no drops
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // a drop off its paws
        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz, T; }
        // the pose (entPose): the place on the grid, the turn, the body's pitch, the legs' swings (FL, FR, HL, HR), the head's nod and
        // turn, the tail's swing, the food's size, the size (1, shrinking at the end) and the bob
        public sealed class Pose
        {
            public double X, Z, Yaw, Pitch, Head, Hy, Tail, Food, Sc = 1, Bob;
            public readonly double[] Legs = new double[4];
        }

        // ENT
        public string St = "off";                   // off, in, look, wash, pull, eat, peek, out
        public double Cool = 160, U, Dur = 1, Ex, Ez, Sx, Sz, Fx, Fz, Rip, Dab;
        public int C = -1, Qx, Qz = 1, N;
        public bool Said, Chit;
        public readonly List<Drop> Sp = new List<Drop>();
        // drawn: the body (entA: at (X, Y, Z), turned P.Yaw, S, pitched P.Pitch about (0, .075, 0)); the head at (0, .095, .085) turned
        // Hy about y and Head about x; the tail at (0, .08, -.085) turned Tail about y and .35 about x; the legs at their hips at .062
        // swung about x; the food at (0, .075, .115) turned -.9 about x, scaled Food (when over .02); the drops at their places, scaled
        public bool Shown;
        public Pose P = new Pose();
        public double X, Y, Z, S;                   // the warped place (the ground plus the bob) and the size
        public readonly List<double[]> DropAt = new List<double[]>();   // x, y, z, scale
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public Raccoon(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 201)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // entOk(): in the evening, not in heavy rain or a storm, the camera within 44 (summer, not the snow look)
        bool Ok()
        {
            double e = Eve != null ? Eve() : 0;
            return e > .4 && e < .85 && !((WetK != null ? WetK() : 0) > .2) && CamDist() < 44;
        }

        // wsBank(c): free land by the water, less than .5 above it
        bool Bank(int c, double wy)
        {
            if (land.Obj[c] != 0 || land.Bld[c] != 0 || land.StairCell[c] != 0 || land.BridgeAt[c] != 0 || lands.Hidden(c) || !folk.IsShore(c)) return false;
            return land.StandY(c % land.W + .5, c / land.W + .5) - wy < .5;
        }

        // bkSeen(c, ux, uz): nothing tall (a building, a tree, a boulder) between the cell and the camera
        bool Seen(int c, double ux, double uz)
        {
            int i = c % land.W, j = c / land.W;
            for (double st = .7; st <= 3.2; st += .5)
            {
                int q = Guide.CellAt(land, i + .5 + ux * st, j + .5 + uz * st);
                if (land.Bld[q] != 0 || land.Obj[q] == Flora.T_TREE || land.Rock[q] != 0) return false;
            }
            return true;
        }

        // entLand(x, z, y0): free dry land (level 2 or more) whose ground is within .35 of y0
        bool Land(double x, double z, double y0)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            return land.Heights[c] >= 2 && !sites.WaterAt(c) && land.Bld[c] == 0 && land.Rock[c] == 0 && land.Obj[c] == 0 && land.StairCell[c] == 0
                   && land.BridgeAt[c] == 0 && !lands.Hidden(c) && Math.Abs(land.StandY(x, z) - y0) < .35;
        }

        bool NearCam(int c) => TerraMath.JsHypot(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;

        double[] Screen(double x, double y, double z) => Project != null ? Project(x, y, z) : new double[3];

        // entSite(any): the best bank (score, cell, direction, way out x, z, how far out the edge is)
        double[] Site(bool any, double wy)
        {
            double tx = CamX(), tz = CamZ(), dx = CamPX() - tx, dz = CamPZ() - tz, dd = TerraMath.JsHypot(dx, dz);
            if (dd == 0) dd = 1;
            double px = tx + dx / dd * 2, pz = tz + dz / dd * 2;
            var L = new List<double[]>();
            for (int j = (int)Math.Floor(pz) - 9; j <= (int)Math.Floor(pz) + 9; j++)
                for (int i = (int)Math.Floor(px) - 9; i <= (int)Math.Floor(px) + 9; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    double cx = i + .5, cz = j + .5, y0 = land.StandY(cx, cz);
                    if (!Bank(c, wy) || land.Rock[c] != 0 || land.Path[c] != 0 || !Seen(c, dx / dd, dz / dd) || folk.People.Exists(f => TerraMath.JsHypot(f.X - cx, f.Z - cz) < 2.5)) continue;
                    for (int d = 0; d < 4; d++)
                    {
                        int q0 = DIRS[d][0], q1 = DIRS[d][1];
                        if (!land.Inb(i + q0, j + q1) || !sites.WaterAt(land.Idx(i + q0, j + q1)) || !land.Inb(i + 2 * q0, j + 2 * q1) || !sites.WaterAt(land.Idx(i + 2 * q0, j + 2 * q1))) continue;
                        bool ok = true;
                        for (double s = .6; s <= 2.2 && ok; s += .4) if (!Land(cx - q0 * s, cz - q1 * s, y0)) ok = false;
                        if (!ok) continue;
                        if (!any)
                        {
                            var v = Screen(cx + TerraMath.Wdx(cx, cz), y0, cz + TerraMath.Wdz(cx, cz));
                            if (v[2] >= 1 || Math.Abs(v[0]) > .75 || Math.Abs(v[1]) > .7) continue;
                        }
                        double es = .3;
                        for (double s = .35; s <= .95; s += .05)
                        {
                            double y = land.StandY(cx + q0 * s, cz + q1 * s);
                            if (y < wy + .04) break;
                            es = s;
                        }
                        double ex = cx + q0 * es, ez = cz + q1 * es;
                        double[] way = null;
                        foreach (double a in TURNS)
                        {
                            double ox = -q0 * Math.Cos(a) + q1 * Math.Sin(a), oz = -q0 * Math.Sin(a) - q1 * Math.Cos(a);
                            bool g = true;
                            for (double s = .6; s <= 2.6 && g; s += .4) if (!Land(ex + ox * s, ez + oz * s, y0)) g = false;
                            if (g) { way = new[] { ex + ox * 2.6, ez + oz * 2.6 }; break; }
                        }
                        if (way == null) continue;
                        L.Add(new[] { TerraMath.JsHypot(cx - px, cz - pz) + TerraMath.Hash(i + 2, j + 31) + 3 * Math.Max(0, land.StandY(ex, ez) - wy - .15), c, d, way[0], way[1], es });
                    }
                }
            if (L.Count == 0) return null;
            return L.OrderBy(e => e[0]).First();   // a stable sort, as the page's
        }

        void Set(string st, double dur) { St = st; U = 0; Dur = dur; }

        // entStart(any)
        bool Start(bool any, double wy)
        {
            if (St != "off") return false;
            if (!any && !Ok()) return false;
            var b = Site(any, wy);
            if (b == null) return false;
            int c = (int)b[1], d = (int)b[2];
            double cx = c % land.W + .5, cz = c / land.W + .5;
            C = c; Qx = DIRS[d][0]; Qz = DIRS[d][1];
            Ex = cx + Qx * b[5]; Ez = cz + Qz * b[5]; Sx = cx - Qx * 2.2; Sz = cz - Qz * 2.2; Fx = b[3]; Fz = b[4];
            Said = false; Rip = 0; Dab = 0; Chit = false;
            N++;
            Set("in", TerraMath.JsHypot(Ex - Sx, Ez - Sz) / .45);
            return true;
        }

        // entEnd()
        void End() { St = "off"; Cool = 420 + Rand() * 240; Shown = false; }

        static double Turn(double a, double b, double k)   // gmkTurn
        {
            double d = b - a;
            d = Math.Atan2(Math.Sin(d), Math.Cos(d));
            return a + d * k;
        }

        // walk(a, b, k, sp): along from a to b, legs swinging at sp × u
        void Walk(Pose o, double u, double ax, double az, double bx, double bz, double k, double sp)
        {
            bool m = !ReducedMotion;
            o.X = ax + (bx - ax) * k; o.Z = az + (bz - az) * k; o.Yaw = Math.Atan2(bx - ax, bz - az);
            double ph = u * sp, a = m ? .55 * Math.Sin(ph) : 0;
            o.Legs[0] = a; o.Legs[1] = -a; o.Legs[2] = -a; o.Legs[3] = a;
            o.Bob = m ? .006 * Math.Abs(Math.Sin(ph)) : 0;
            o.Head = m ? .08 * Math.Sin(ph * 2) : 0;
        }

        static void Legs(Pose o, double a, double b, double c, double d) { o.Legs[0] = a; o.Legs[1] = b; o.Legs[2] = c; o.Legs[3] = d; }

        // entPose(st, u, t)
        public Pose PoseAt(string st, double u, double t)
        {
            bool m = !ReducedMotion;
            double qy = Math.Atan2(Qx, Qz);
            var o = new Pose { X = Ex, Z = Ez, Yaw = qy, Tail = m ? .3 * Math.Sin(t * 1.7) : 0 };
            if (st == "in") { Walk(o, u, Sx, Sz, Ex, Ez, Math.Min(1, u / Dur), 10); return o; }
            if (st == "look") { o.Head = .35 + (m ? .12 * Math.Sin(t * 7) : 0); o.Pitch = .08; return o; }
            if (st == "wash")
            {
                double r = m ? .3 * Math.Sin(t * 10) : 0, k = TerraMath.SStep(0, .2, u / 5);
                o.Pitch = .38 * k; Legs(o, (-1.25 + r) * k, (-1.25 - r) * k, .25 * k, .25 * k); o.Head = .25 * k; o.Food = 0;
                return o;
            }
            if (st == "pull")
            {
                double k = TerraMath.SStep(0, 1, u / .8);
                o.Pitch = .38 + (-.9 - .38) * k; Legs(o, -1.25 + (-.7 + 1.25) * k, -1.25 + (-.7 + 1.25) * k, .25 + .65 * k, .25 + .65 * k); o.Head = .25 + .3 * k; o.Food = 1;
                return o;
            }
            if (st == "eat")
            {
                double k = u / 3.5, ch = m ? .07 * Math.Max(0, Math.Sin(t * 13)) : 0;
                o.Pitch = -.9; Legs(o, -.7 + ch, -.7 + ch, .9, .9); o.Head = .55 + ch; o.Food = 1 - .7 * TerraMath.SStep(.15, 1, k);
                return o;
            }
            if (st == "peek")
            {
                double cy = Math.Atan2(CamPX() - Ex, CamPZ() - Ez), d = cy - qy;
                d = Math.Atan2(Math.Sin(d), Math.Cos(d));
                o.Pitch = -.9; Legs(o, -.6, -.6, .9, .9); o.Head = .15; o.Hy = Math.Max(-1.2, Math.Min(1.2, d)) * TerraMath.SStep(0, .35, u / 1.2);
                o.Food = .3 * (1 - TerraMath.SStep(0, .4, u / 1.2));
                return o;
            }
            double kk = Math.Min(1, u / Dur);
            Walk(o, u, Ex, Ez, Fx, Fz, TerraMath.SStep(0, 1, kk), 11);
            o.Yaw = Turn(qy, o.Yaw, TerraMath.SStep(0, .12, kk)); o.Sc = 1 - TerraMath.SStep(.85, 1, kk);
            return o;
        }

        // updateRaccoon284(dt, t), wy the water's height
        public void Update(double dt, double t, double wy)
        {
            for (int q = Sp.Count - 1; q >= 0; q--)
            {
                var d = Sp[q];
                d.T += dt; d.Vy -= 3 * dt; d.X += d.Vx * dt; d.Z += d.Vz * dt; d.Y += d.Vy * dt;
                if (d.T > .5 || d.Y < wy - .01) Sp.RemoveAt(q);
            }
            DropAt.Clear();
            foreach (var d in Sp) DropAt.Add(new[] { d.X, d.Y, d.Z, 1 - d.T / .6 });
            if (St == "off")
            {
                Shown = false;
                if ((Cool -= dt) <= 0) { Cool = 30; if (Ok() && Start(false, wy)) Cool = 420; }
                return;
            }
            if (St != "out" && St != "in" && (folk.People.Exists(f => TerraMath.JsHypot(f.X - Ex, f.Z - Ez) < .9) || !Bank(C, wy)))
                Set("out", TerraMath.JsHypot(Fx - Ex, Fz - Ez) / .6);
            U += dt;
            if (U >= Dur)
            {
                string s0 = St;
                if (s0 == "out") { End(); return; }
                if (s0 == "in") Set("look", 1.2);
                else if (s0 == "look") Set("wash", 5);
                else if (s0 == "wash") Set("pull", .8);
                else if (s0 == "pull") Set("eat", 3.5);
                else if (s0 == "eat") Set("peek", 1.2);
                else Set("out", TerraMath.JsHypot(Fx - Ex, Fz - Ez) / .5);
            }
            string st = St;
            double u = U;
            bool near = NearCam(C) && CamDist() < 38 && !ReducedMotion;
            var p = PoseAt(st, u, t);
            double size = SCALE * p.Sc;
            if (st == "wash" && u > .8)
            {
                if ((Rip -= dt) <= 0)
                {
                    Rip = .55;
                    double rx = Ex + Qx * .16, rz = Ez + Qz * .16;
                    Ripple?.Invoke(rx, rz);
                    if (!ReducedMotion)
                        for (int q = 0; q < 3 && Sp.Count < 16; q++)
                        {
                            double vx = (Rand() - .5) * .25, vz = (Rand() - .5) * .25, vy = .3 + Rand() * .25;
                            Sp.Add(new Drop { X = rx + TerraMath.Wdx(rx, rz), Y = wy + .01, Z = rz + TerraMath.Wdz(rx, rz), Vx = vx, Vz = vz, Vy = vy });
                        }
                }
                if (near && (Dab -= dt) <= 0) { Dab = .25 + Rand() * .25; this.Hiss(2600, 1700, .06, .012, 1.5); }
            }
            if (st == "eat" && !Said && NearCam(C))
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(WASH_T, 3.2f);
            }
            if (st == "peek" && !Chit && u > .3)
            {
                Chit = true;
                if (near) for (int q = 0; q < 5; q++) this.Beep(1400 + Rand() * 500, .05, .006, "triangle", 1900, q * .08);
            }
            if (st == "wash") Chit = false;
            if (size < .01) { Shown = false; return; }
            X = p.X + TerraMath.Wdx(p.X, p.Z); Z = p.Z + TerraMath.Wdz(p.X, p.Z); Y = land.StandY(p.X, p.Z) + p.Bob; S = size; P = p; Shown = true;
        }
    }
}
