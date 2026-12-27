// Squirrels play tag round a tree (step U215), the prototype's updateBgd307, in the first half of summer (spring has no place
// in the port), before the evening (eve under .6), dry, with the camera within 44: 300 s in (each try 40 s apart; 700 to 1000 s
// after a visit) a grown tree within 9 cells of the view with no squirrel of the trees on it, nothing tall within 5 toward the
// camera from .6 in front of it, no folk or dog within 3; the ring round it at .3 and .6 and a run-in lane of 2 across the view
// must be free ground within .15 of the root's height and .25 from other trunks, the tree on the screen; the nearest (with a
// little of the cell's hash) wins. One clock over the states: run (1.6 s: the leader runs in from 1.4 along the lane), climb
// (.2 s), up (2 s: spiralling up the trunk), down (1.8 s: head first), peek (1.4 s: the chaser dodges to the trunk's far side),
// loop (2.4 s: down on the ground, a loop round the tree), crown (2.4 s: up into the crown, shrinking away), gone (.8 s). The
// chaser is the leader .45 s earlier. On the trunk the body lies up the bark, belly on it, turned along its way on the bark.
// The tree felled or hidden, or the bear within 3.5, ends it. The first climb near the view goes to the chronicle, with a
// message. Looks only: the claws and chatter are not ported (they still draw their chances close by), nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class SquirrelTag : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public Action<double, double, double, double, double> Rustle { get; set; }
        public const string CHRON = "bgd1";         // «Белки впервые гонялись друг за другом вокруг дерева»
        public const string TAG_T = "Белки играют в догонялки";
        public static readonly string[] SEQ = { "run", "climb", "up", "down", "peek", "loop", "crown", "gone" };   // BGD_SEQ
        static readonly double[] DUR = { 1.6, .2, 2, 1.8, 1.4, 2.4, 2.4, .8 };
        public const double LAG = .45;              // BGD_LAG
        public static readonly double[] T0 = new double[8];                        // BGD_T: each state's start on the clock
        static SquirrelTag() { double T = 0; for (int i = 0; i < 8; i++) { T0[i] = T; T += DUR[i]; } }
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> Phase;                  // summerPhase325(): seasonPos() is 1 + it in summer
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<double, double, double, bool> DogWithin;     // a dog about and within r of a point
        public Func<double, double, double, bool> BearWithin;    // the bear about and within r of a point
        public Func<int, bool> Skip;                // a tree another scene holds (the cat up a tree, U219)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // BGD
        public string St = "off";
        public int I = -1, C = -1, Visits, W = 1;
        public double Cool = 300, U, Dur = 1, Px, Pz, Ps = 1, By, A0, Ch, Sc;   // ch, sc: .3, .5 from the start
        public bool Said;
        // drawn: the first Shown of Drawn [x, y, z (warped), turn, pitch, phi (the turn on the bark), size (1.6 × fade)]; YXZ, then
        // turned about y by phi
        public int Shown;
        public readonly double[][] Drawn = { new double[7], new double[7] };
        readonly Squirrels sq; readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public SquirrelTag(Squirrels sq, LandShape land, Lands lands, Folk folk, Construction sites, int seed = 215)
        {
            this.sq = sq; this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // bgdOk(): the first half of summer, before the evening, dry, the camera within 44
        bool Ok()
        {
            double sp = Phase != null ? Phase() : 0;
            return sp < .5 && (Eve != null ? Eve() : 0) < .6 && !((WetK != null ? WetK() : 0) > .1) && CamDist() < 44;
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

        // the start's free(x, z): dry open ground (or a tree) within .15 of the root, .25 from the other trunks round it
        bool Free(double x, double z, int c, double by, List<double[]> trunks)
        {
            int q = Guide.CellAt(land, x, z), o = land.Obj[q];
            if (sites.WaterAt(q) || land.Bld[q] != 0 || land.Rock[q] != 0 || lands.Hidden(q) || q != c && o != 0 && o != Flora.T_TREE || !(Math.Abs(land.StandY(x, z) - by) < .15)) return false;
            foreach (var tk in trunks) if (TerraMath.JsHypot(tk[0] - x, tk[1] - z) < .25) return false;
            return true;
        }

        // bgdStart(false)
        bool Start()
        {
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double u0 = dx / l, u1 = dz / l, ua = Math.Atan2(u0, u1), bk = 1e9;
            int bc = -1; double[] bp = null; double bby = 0, ba = 0;
            foreach (int c in sq.Trees((int)Math.Floor(CamX()), (int)Math.Floor(CamZ()), 9))
            {
                if (sq.List.Exists(o => o.On && o.C == c) || Skip != null && Skip(c)) continue;
                var p = sq.TrunkAt(c);
                double by = land.StandY(p[0], p[1]);
                if (!Seen(p[0] + u0 * .6, p[1] + u1 * .6, u0, u1) || folk.People.Exists(f => TerraMath.JsHypot(f.X - p[0], f.Z - p[1]) < 3)
                    || DogWithin != null && DogWithin(p[0], p[1], 3)) continue;
                int ci = c % land.W, cj = c / land.W;
                var trunks = new List<double[]>();
                for (int dj = -2; dj <= 2; dj++)
                    for (int di = -2; di <= 2; di++)
                    {
                        if (!land.Inb(ci + di, cj + dj)) continue;
                        int q = land.Idx(ci + di, cj + dj);
                        if (q != c && land.Obj[q] == Flora.T_TREE) trunks.Add(sq.TrunkAt(q));
                    }
                bool ok = true;
                for (double a = 0; a < 6.28 && ok; a += .5)
                    ok = Free(p[0] + Math.Sin(a) * .6, p[1] + Math.Cos(a) * .6, c, by, trunks) && Free(p[0] + Math.Sin(a) * .3, p[1] + Math.Cos(a) * .3, c, by, trunks);
                if (!ok) continue;
                double a0 = 0; bool lane = false;
                foreach (double da in new[] { 1.57, -1.57, 1.1, -1.1 })
                {
                    double aa = ua + da; bool g = true;
                    for (double r = .3; r <= 2.01 && g; r += .25) g = Free(p[0] + Math.Sin(aa) * r, p[1] + Math.Cos(aa) * r, c, by, trunks);
                    if (g) { a0 = aa; lane = true; break; }
                }
                if (!lane) continue;
                var v = Project != null ? Project(p[0] + TerraMath.Wdx(p[0], p[1]), by + .3 * p[2], p[1] + TerraMath.Wdz(p[0], p[1])) : new double[3];
                if (v[2] >= 1 || Math.Abs(v[0]) > .65 || Math.Abs(v[1]) > .6) continue;
                double k = TerraMath.JsHypot(p[0] - CamX(), p[1] - CamZ()) + TerraMath.Hash(ci + 17, cj + 43) * 2;
                if (k < bk) { bk = k; bc = c; bp = p; bby = by; ba = a0; }
            }
            if (bc < 0) return false;
            C = bc; Px = bp[0]; Pz = bp[1]; Ps = bp[2]; By = bby; A0 = ba; W = Rand() < .5 ? 1 : -1; Said = false; Ch = .3; Sc = .5; I = -1;
            Visits++;
            Next();
            return true;
        }

        // bgdNext()
        void Next()
        {
            I++;
            if (I >= SEQ.Length) { End(); return; }
            St = SEQ[I]; U = 0; Dur = DUR[I];
        }

        // bgdEnd()
        void End() { St = "off"; I = -1; Cool = 700 + Rand() * 300; Shown = 0; }

        // bgdClock()
        public double Clock() => T0[Math.Max(0, I)] + U;

        static double Turn(double a, double b, double k) => a + Math.Atan2(Math.Sin(b - a), Math.Cos(b - a)) * k;   // glhL

        // bgdMix(A, B, k); a pose is [x, y, z, turn, pitch, phi, size]
        static double[] Mix(double[] A, double[] B, double k) =>
            new[] { A[0] + (B[0] - A[0]) * k, A[1] + (B[1] - A[1]) * k, A[2] + (B[2] - A[2]) * k, Turn(A[3], B[3], k), A[4] + (B[4] - A[4]) * k, A[5] + (B[5] - A[5]) * k, A[6] + (B[6] - A[6]) * k };

        // on the ground at angle a and distance rho from the trunk
        double[] Gnd(double a, double rho, double rot, double hp)
        {
            double x = Px + Math.Sin(a) * rho, z = Pz + Math.Cos(a) * rho;
            return new[] { x, land.StandY(x, z) + hp, z, rot, 0, 0, 1 };
        }

        // on the bark at angle a, h up: body up the trunk, belly on it
        double[] Bark(double a, double h, double phi)
        {
            double r = .07 * Ps + .005;
            return new[] { Px + Math.Sin(a) * r, By + h, Pz + Math.Cos(a) * r, a + Math.PI, -Math.PI / 2, phi, 1 };
        }

        static double Head(double tang, double vert) => Math.Atan2(-tang, vert);

        // bgdLead(T, t, k): the leader at clock T (the chaser: T - LAG)
        public double[] Lead(double T, double t, int k)
        {
            double r = .07 * Ps + .005, sg = W, Wr = sg * 2.4, a0 = A0, H = .5 * Ps, hl = .12 * Ps;
            bool m = !ReducedMotion;
            double hop = m ? Math.Abs(Math.Sin(t * 16 + k * 1.3)) * .05 : 0, ak = a0 + Wr * 3.8;
            if (T < 1.6) return Gnd(a0, T < 0 ? 1.4 - .74 * T : 1.4 - 1.18 * T / 1.6, a0 + Math.PI, hop);
            if (T < 1.8) return Mix(Gnd(a0, .22, a0 + Math.PI, 0), Bark(a0, 0, 0), TerraMath.SStep(0, 1, (T - 1.6) / .2));
            if (T < 3.8) { double q = T - 1.8; return Bark(a0 + Wr * q, H * q / 2, Head(r * Wr, H / 2)); }
            if (T < 5.6) { double q = T - 3.8, v = (H - hl) / 1.8; return Bark(a0 + Wr * (2 + q), H - v * q, Head(r * Wr, -v)); }
            if (T < 7) { double q = T - 5.6, w = 2 * Math.PI / 1.4; return Bark(ak + (m ? .45 * Math.Sin(w * q) : 0), hl, m ? -.6 * Math.Cos(w * q) : 0); }
            if (T < 9.4)
            {
                double q = T - 7;
                if (q < .25) return Mix(Bark(ak, hl, 0), Gnd(ak, .3, ak + sg * Math.PI / 2, 0), TerraMath.SStep(0, 1, q / .25));
                if (q < 2.05) { double vv = (q - .25) / 1.8, a = ak + sg * 2 * Math.PI * vv; return Gnd(a, .3 + .3 * Math.Sin(Math.PI * vv), a + sg * (Math.PI / 2 + .35 * Math.Cos(Math.PI * vv)), hop); }
                double v = (q - 2.05) / .35;
                return Mix(Gnd(ak, .3 - .08 * TerraMath.SStep(0, .5, v), Turn(ak + sg * Math.PI / 2, ak + Math.PI, TerraMath.SStep(0, .5, v)), 0), Bark(ak, 0, 0), TerraMath.SStep(.5, 1, v));
            }
            if (T < 11.8) { double q = T - 9.4; var P = Bark(ak + Wr * q, .85 * Ps * q / 2.4, Head(r * Wr, .85 * Ps / 2.4)); P[6] = 1 - TerraMath.SStep(1.9, 2.4, q); return P; }
            var E = Bark(ak, .85 * Ps, 0); E[6] = 0; return E;
        }

        // bgdAt(k, T, t): the leader, or the chaser (in peek blended to the trunk's far side)
        public double[] At(int k, double T, double t)
        {
            if (k == 0) return Lead(T, t, 0);
            var F = Lead(T - LAG, t, 1);
            if (T > 5.6 && T < 7)
            {
                var L = Lead(T, t, 0);
                var O = new[] { 2 * Px - L[0], L[1], 2 * Pz - L[2], L[3] + Math.PI, L[4], L[5], L[6] };
                return Mix(F, O, TerraMath.SStep(5.8, 6.2, T) * (1 - TerraMath.SStep(6.7, 7, T)));
            }
            return F;
        }

        // updateBgd307(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                if ((Cool -= dt) <= 0) { Cool = 40; if (Ok() && Start()) Cool = 700; }
                return;
            }
            if (land.Obj[C] != Flora.T_TREE || lands.Hidden(C)) { End(); return; }
            if (BearWithin != null && BearWithin(Px, Pz, 3.5)) { End(); return; }
            U += dt;
            if (U >= Dur) { Next(); if (St == "off") return; }
            double T = Clock();
            string st = St;
            int n = 0;
            for (int k = 0; k < 2; k++)
            {
                var a = At(k, T, t);
                double sz = a[6] * TerraMath.SStep(0, .25, T);
                if (sz < .01) continue;
                var d = Drawn[n++]; land.Boles?.Cling(C, Ps, a[1] - By, .07 * Ps, Px, Pz, ref a[0], ref a[2]);
                d[0] = a[0] + TerraMath.Wdx(a[0], a[2]); d[1] = a[1]; d[2] = a[2] + TerraMath.Wdz(a[0], a[2]); d[3] = a[3]; d[4] = a[4]; d[5] = a[5]; d[6] = 1.6 * sz;
            }
            Shown = n;
            bool near = TerraMath.JsHypot(Px - CamX(), Pz - CamZ()) < 14 && CamDist() < 36 && !ReducedMotion;
            if (near)
            {
                if ((st == "peek" || st == "loop") && (Ch -= dt) <= 0) { Ch = .35 + Rand() * .5; double f0 = 2100 + Rand() * 500; for (int q = 0; q < 3; q++) this.Beep(f0, .025, .006, "square", f0 * .8, q * .07); }
                if ((st == "up" || st == "down" || st == "crown") && (Sc -= dt) <= 0) { Sc = .3 + Rand() * .3; this.Hiss(3200, 2200, .12, .008, 1.2); }
            }
            if (!Said && st == "up" && U > .5 && near)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(TAG_T, 3.2f);
            }
        }
    }
}
