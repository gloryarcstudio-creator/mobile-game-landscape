// A dog chases a cat up a tree (step U219), the prototype's updateKdr292, in summer, by day (eve under .6), dry, with the camera
// within 44: 260 s in (each try 40 s apart; 600 to 900 s after a visit) a grown tree within 9 cells of the view with no squirrel
// of the trees on it, nothing tall 1.1 to 3.1 toward the camera from it, nobody within 3, the bear not within 7, on the screen,
// and open land (kdrLand) for the cat's seat 1.4 out (on the camera's side, turned .9, 1.3 or .55 to either side; the dog's way
// in to 3.1 out), the dog's way out (2.7 out, the first open of four ways) and the cat's walk away (1.9 out, the first open of
// four); the nearest (with a little of the cell's hash) wins. One clock over the states: sit (2.5 s: the cat washes), spot (1 s:
// it sees the dog, tail puffed), chase (1.4 s: it runs to the trunk, the dog after it), climb (.9 s), bark (3 s: the dog rears
// up and barks three times off to the side of the trunk), give (1.5 s), leave (2.5 s: the dog goes off, fading), wait (3 s),
// down (1.2 s: head first), walk (2.5 s: the cat walks off, fading). The squirrels of the trees and their tag skip the tree. The
// tree felled or hidden ends it; the bear within 3.5 ends it before the chase, or sends the dog off. The first barking near the
// view goes to the chronicle, with a message. Looks only: the hiss and barks are not ported, nor the check for the horses
// of land 1 and the dog with the stick (not ported yet); nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class CatUpTree : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public Action<double, double, double, double, double> Rustle { get; set; }
        public const string CHRON = "kdr1";         // «Собака впервые загнала кошку на дерево»
        public const string TREE_T = "Собака загнала кошку на дерево";
        public const int CAT_COL = 0x9c958c;        // the grey tabby
        public static readonly string[] SEQ = { "sit", "spot", "chase", "climb", "bark", "give", "leave", "wait", "down", "walk" };   // KDR_SEQ
        static readonly double[] DUR = { 2.5, 1, 1.4, .9, 3, 1.5, 2.5, 3, 1.2, 2.5 };
        public static readonly double[] T0 = new double[10];                       // KDR_T
        static CatUpTree() { double T = 0; for (int i = 0; i < 10; i++) { T0[i] = T; T += DUR[i]; } }
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // summer, late spring or early autumn, no winter or snow
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<int, bool> NearCam;             // nearCam(c)
        public Func<double, double, double, bool> BearWithin;    // the bear about and within r of a point
        public Func<int, bool> Skip;                // a tree another scene holds (the squirrel's mushrooms, U226)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // KDR
        public string St = "off";
        public int I = -1, C = -1, Visits;
        public double Cool = 260, U, Dur = 1, Px, Pz, Ps = 1, By, Ac, Ad, Cy;
        public double[] Seat = new double[2], O = new double[2], O2 = new double[2], Wk = new double[2], K = new double[2], Kb = new double[2], Bd = new double[2];
        public bool Said; bool hissed; int barks = -1;
        // drawn: the cat while CatShown at CatAt [x, y, z (warped), turn, pitch, size] (YXZ) with its tail at (0, .075, -.11) on it
        // turned TailAt[0] about y, then TailAt[1] about x, puffed (1.6, 1.6, 1) when TailAt[2] is 1; the dog while DogShown at DogAt
        // [x, y, z (warped), turn, pitch, size] with its tail at (0, .15, -.1) turned DogTail about y, then -.75 about x
        public bool CatShown, DogShown;
        public readonly double[] CatAt = new double[6], TailAt = new double[3], DogAt = new double[6];
        public double DogTail;
        readonly Squirrels sq; readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public CatUpTree(Squirrels sq, LandShape land, Lands lands, Folk folk, Construction sites, int seed = 219)
        {
            this.sq = sq; this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // the tree the scene holds: the squirrels of the trees and their tag skip it
        public bool Taken(int c) => St != "off" && C == c;

        // kdrOk() (summer)
        bool Ok() => Season() && (Eve != null ? Eve() : 0) < .6 && !((WetK != null ? WetK() : 0) > .1) && CamDist() < 44;

        // kdrLand(x, z, y0): free dry land (level 2 or more, no tree, boulder, orchard, fruit tree or arch) within .35 of y0
        bool Land(double x, double z, double y0)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j), o = land.Obj[c];
            return land.Heights[c] >= 2 && !sites.WaterAt(c) && land.Bld[c] == 0 && land.Rock[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !lands.Hidden(c)
                   && o != Flora.T_TREE && o != Flora.T_BOULDER && o != Flora.T_ORCHARD && o != Flora.T_FRUIT && o != Flora.T_ARCH && Math.Abs(land.StandY(x, z) - y0) < .35;
        }

        bool Lane(double[] p, double by, double a, double r1)
        {
            for (double r = 1; r <= r1 + .01; r += .45)
                if (!Land(p[0] + Math.Sin(a) * r, p[1] + Math.Cos(a) * r, by)) return false;
            return true;
        }

        // kdrStart(false)
        bool Start()
        {
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double u0 = dx / l, u1 = dz / l, ua = Math.Atan2(u0, u1), bk = 1e9;
            int bc = -1; double[] bp = null; double bby = 0, bsd = 0, bC = 0, bO2 = 0, bW = 0;
            foreach (int c in sq.Trees((int)Math.Floor(CamX()), (int)Math.Floor(CamZ()), 9))
            {
                if (sq.List.Exists(o => o.On && o.C == c) || Skip != null && Skip(c)) continue;
                var p = sq.TrunkAt(c);
                double by = land.StandY(p[0], p[1]), s = p[2];
                bool bl = false;
                for (double st = 1.1; st <= 3.11 && !bl; st += .5)
                {
                    int q = Guide.CellAt(land, p[0] + u0 * st, p[1] + u1 * st), o = land.Obj[q];
                    if (land.Bld[q] != 0 || o == Flora.T_TREE || o == Flora.T_BOULDER || o == Flora.T_ORCHARD || o == Flora.T_FRUIT || o == Flora.T_ARCH) bl = true;
                }
                if (bl) continue;
                if (folk.People.Exists(f => TerraMath.JsHypot(f.X - p[0], f.Z - p[1]) < 3) || BearWithin != null && BearWithin(p[0], p[1], 7)) continue;
                var v = Project != null ? Project(p[0] + TerraMath.Wdx(p[0], p[1]), by + .2 * s, p[1] + TerraMath.Wdz(p[0], p[1])) : new double[3];
                if (v[2] >= 1 || Math.Abs(v[0]) > .6 || Math.Abs(v[1]) > .55) continue;
                bool got = false; double gsd = 0, gC = 0, gO2 = 0, gW = 0;
                foreach (var ds in new[] { new[] { .9, 1 }, new[] { .9, -1 }, new[] { 1.3, 1 }, new[] { 1.3, -1 }, new[] { .55, 1 }, new[] { .55, -1 } })
                {
                    double sd = ds[1], aC = ua + ds[0] * sd;
                    if (!Lane(p, by, aC, 3.1)) continue;
                    double aO2 = double.NaN, aW = double.NaN;
                    foreach (double x in new[] { -1.5, -2.1, -1, 2.3 }) { double a = ua + x * sd; if (Lane(p, by, a, 2.7)) { aO2 = a; break; } }
                    foreach (double x in new[] { -.3, -.8, .2, -1.3 })
                    {
                        double a = ua + x * sd;
                        if (Math.Abs(Math.Atan2(Math.Sin(a - aC), Math.Cos(a - aC))) > .5 && Lane(p, by, a, 1.9)) { aW = a; break; }
                    }
                    if (double.IsNaN(aO2) || double.IsNaN(aW)) continue;
                    got = true; gsd = sd; gC = aC; gO2 = aO2; gW = aW;
                    break;
                }
                if (!got) continue;
                double k = TerraMath.JsHypot(p[0] - CamX(), p[1] - CamZ()) + TerraMath.Hash(c % land.W + 13, c / land.W + 57) * 2 + (land.Needles(c) ? 12 : 0);
                if (k < bk) { bk = k; bc = c; bp = p; bby = by; bsd = gsd; bC = gC; bO2 = gO2; bW = gW; }
            }
            if (bc < 0) return false;
            double ps = bp[2], ac = ua + .5 * bsd, ad = ua - .95 * bsd;
            C = bc; Px = bp[0]; Pz = bp[1]; Ps = ps; By = bby;
            Seat = new[] { Px + Math.Sin(bC) * 1.4, Pz + Math.Cos(bC) * 1.4 };
            O = new[] { Px + Math.Sin(bC) * 3.1, Pz + Math.Cos(bC) * 3.1 };
            O2 = new[] { Px + Math.Sin(bO2) * 2.7, Pz + Math.Cos(bO2) * 2.7 };
            Wk = new[] { Px + Math.Sin(bW) * 1.9, Pz + Math.Cos(bW) * 1.9 };
            Ac = ac; Ad = ad;
            K = new[] { Px + Math.Sin(ac) * .075 * ps, Pz + Math.Cos(ac) * .075 * ps };
            Kb = new[] { Px + Math.Sin(ac) * .3, Pz + Math.Cos(ac) * .3 };
            Bd = new[] { Px + Math.Sin(ad) * .42, Pz + Math.Cos(ad) * .42 };
            Cy = ua + (Rand() - .5) * 1.2; Said = false; hissed = false; barks = -1; I = -1;
            Visits++;
            Next();
            return true;
        }

        // kdrNext()
        void Next()
        {
            I++;
            if (I >= SEQ.Length) { End(); return; }
            St = SEQ[I]; U = 0; Dur = DUR[I];
        }

        // kdrEnd()
        void End() { St = "off"; I = -1; Cool = 600 + Rand() * 300; CatShown = DogShown = false; }

        // kdrClock()
        public double Clock() => T0[Math.Max(0, I)] + U;

        // kdrSt(T): the state at clock T, the time in it, its length
        static int StateAt(double T, out double u, out double d)
        {
            int i = SEQ.Length - 1;
            while (i > 0 && T0[i] > T) i--;
            u = T - T0[i]; d = DUR[i];
            return i;
        }

        static double Ang(double a) => Math.Atan2(Math.Sin(a), Math.Cos(a));

        // kdrCatPose(T, t): [x, z, y over the ground (the trunk's foot while on the trunk), turn, pitch, tail (0 curled, 1 up,
        // 2 puffed), size, on the trunk (1)]
        public double[] CatPose(double T, double t)
        {
            int i = StateAt(T, out double u, out double d);
            string nm = SEQ[i];
            double e = Math.Min(1, u / d), h = .26 * Ps, toO = Math.Atan2(O[0] - Seat[0], O[1] - Seat[1]);
            bool m = !ReducedMotion;
            double hp = m ? Math.Abs(Math.Sin(t * 18)) * .02 : 0;
            if (nm == "sit") return new[] { Seat[0], Seat[1], 0, Cy + (m ? .15 * Math.Sin(u * 1.3) : 0), -.3, 0, TerraMath.SStep(0, .4, u), 0 };
            if (nm == "spot") { double dy = Ang(toO - Cy); return new[] { Seat[0], Seat[1], 0, Cy + dy * TerraMath.SStep(0, .35, u), -.3 * (1 - TerraMath.SStep(0, .3, u)), 2, 1, 0 }; }
            if (nm == "chase")
            {
                double k2 = TerraMath.SStep(.2, 1.25, u), yw = Math.Atan2(Kb[0] - Seat[0], Kb[1] - Seat[1]);
                return new[] { Seat[0] + (Kb[0] - Seat[0]) * k2, Seat[1] + (Kb[1] - Seat[1]) * k2, k2 > 0 && k2 < 1 ? hp : 0, u < .2 ? toO : yw, 0, 2, 1, 0 };
            }
            if (nm == "climb")
            {
                double k2 = TerraMath.SStep(0, .25, e);
                return new[] { Kb[0] + (K[0] - Kb[0]) * k2, Kb[1] + (K[1] - Kb[1]) * k2, h * TerraMath.SStep(.15, 1, e), Ac + Math.PI, -Math.PI / 2 * k2, 2, 1, 1 };
            }
            if (nm == "bark" || nm == "give" || nm == "leave" || nm == "wait")
                return new[] { K[0], K[1], h, Ac + Math.PI, -Math.PI / 2 + (m && nm == "wait" ? .12 * Math.Sin(u * 2) : 0), nm == "bark" ? 2 : 0, 1, 1 };
            if (nm == "down")
            {
                double k2 = TerraMath.SStep(.8, 1, e);
                return new[] { K[0] + (Kb[0] - K[0]) * k2, K[1] + (Kb[1] - K[1]) * k2, h * (1 - TerraMath.SStep(0, .85, e)), Ac, Math.PI / 2 * (1 - k2), 0, 1, 1 };
            }
            double kw = TerraMath.SStep(0, 1, e);
            return new[] { Kb[0] + (Wk[0] - Kb[0]) * kw, Kb[1] + (Wk[1] - Kb[1]) * kw, m ? Math.Abs(Math.Sin(t * 10)) * .008 : 0, Math.Atan2(Wk[0] - Kb[0], Wk[1] - Kb[1]), 0, 1, 1 - TerraMath.SStep(.65, 1, e), 0 };
        }

        // kdrDogPose(T, t): [x, z, hop, turn, pitch (rearing is negative), size, wag speed]
        public double[] DogPose(double T, double t)
        {
            int i = StateAt(T, out double u, out double d);
            string nm = SEQ[i];
            double e = Math.Min(1, u / d);
            bool m = !ReducedMotion;
            double hp = m ? Math.Abs(Math.Sin(t * 15)) * .035 : 0, toT = Math.Atan2(Px - Bd[0], Pz - Bd[1]);
            if (nm == "sit") return new double[] { O[0], O[1], 0, 0, 0, 0, 0 };
            if (nm == "spot") return new[] { O[0], O[1], 0, Math.Atan2(Seat[0] - O[0], Seat[1] - O[1]), 0, TerraMath.SStep(0, .3, u), 0 };
            if (nm == "chase" || nm == "climb")
            {
                double k2 = TerraMath.SStep(T0[2] + .1, T0[4], T);
                return new[] { O[0] + (Bd[0] - O[0]) * k2, O[1] + (Bd[1] - O[1]) * k2, k2 < .98 ? hp : 0, Math.Atan2(Bd[0] - O[0], Bd[1] - O[1]), 0, 1, 12 };
            }
            if (nm == "bark")
            {
                double ph = u % 1, r = ph < .55 ? Math.Sin(Math.PI * ph / .55) : 0;
                return new[] { Bd[0], Bd[1], 0, toT, m ? -.65 * r : -.4, 1, 16 };
            }
            if (nm == "give")
            {
                double dy = Ang(Math.Atan2(O2[0] - Bd[0], O2[1] - Bd[1]) - toT);
                return new[] { Bd[0], Bd[1], 0, toT + dy * TerraMath.SStep(.4, 1, e), 0, 1, 8 };
            }
            if (nm == "leave")
            {
                double k2 = TerraMath.SStep(0, 1, e);
                return new[] { Bd[0] + (O2[0] - Bd[0]) * k2, Bd[1] + (O2[1] - Bd[1]) * k2, m ? Math.Abs(Math.Sin(t * 11)) * .025 : 0, Math.Atan2(O2[0] - Bd[0], O2[1] - Bd[1]), 0, 1 - TerraMath.SStep(.7, 1, e), 10 };
            }
            return new double[] { O[0], O[1], 0, 0, 0, 0, 0 };
        }

        // updateKdr292(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                if ((Cool -= dt) <= 0) { Cool = 40; if (Ok() && Start()) Cool = 600; }
                return;
            }
            if (land.Obj[C] != Flora.T_TREE || lands.Hidden(C)) { End(); return; }
            if (BearWithin != null && BearWithin(Px, Pz, 3.5))
            {
                if (I < 1) { End(); return; }
                int lv = Array.IndexOf(SEQ, "leave");
                if (I < lv) { I = lv - 1; Next(); }
            }
            U += dt;
            if (U >= Dur) { Next(); if (St == "off") return; }
            double T = Clock();
            string st = St; double u = U;
            var c = CatPose(T, t); land.Boles?.Cling(C, Ps, c[7] != 0 ? c[2] : 0, .075 * Ps, Px, Pz, ref c[0], ref c[1]);
            CatAt[0] = c[0] + TerraMath.Wdx(c[0], c[1]); CatAt[1] = (c[7] != 0 ? By : land.StandY(c[0], c[1])) + c[2]; CatAt[2] = c[1] + TerraMath.Wdz(c[0], c[1]);
            CatAt[3] = c[3]; CatAt[4] = c[4]; CatAt[5] = 1.25 * Math.Max(.001, c[6]);
            CatShown = c[6] > .01;
            double tw = ReducedMotion ? 0 : Math.Sin(t * 1.6) * .45;
            TailAt[0] = c[5] == 0 ? .7 + tw : c[5] == 2 ? 0 : Math.Sin(t * 4) * .15;
            TailAt[1] = c[5] == 0 ? -.35 : c[5] == 2 ? 1.45 : 1.05;
            TailAt[2] = c[5] == 2 ? 1 : 0;
            var g = DogPose(T, t);
            DogAt[0] = g[0] + TerraMath.Wdx(g[0], g[1]); DogAt[1] = land.StandY(g[0], g[1]) + g[2]; DogAt[2] = g[1] + TerraMath.Wdz(g[0], g[1]);
            DogAt[3] = g[3]; DogAt[4] = g[4]; DogAt[5] = 1.5 * Math.Max(.001, g[5]);
            DogShown = g[5] > .01;
            DogTail = ReducedMotion || g[6] == 0 ? 0 : .6 * Math.Sin(t * g[6]);
            if (NearCam != null && NearCam(C) && CamDist() < 38 && !ReducedMotion)
            {
                if (st == "spot" && !hissed) { hissed = true; this.Hiss(3200, 1800, .3, .018, 1.2); }
                int woof = (int)Math.Floor(u); if (st == "bark" && woof != barks && u % 1 > .2) { barks = woof; this.Beep(520, .07, .025, "square", 330); this.Beep(500, .08, .025, "square", 300, .17); }
            }
            if (!Said && st == "bark" && U > .5 && NearCam != null && NearCam(C))
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(TREE_T, 3.2f);
            }
        }
    }
}
