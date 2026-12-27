// A squirrel dries mushrooms (step U226), the prototype's updateBsg290: in late summer or early autumn, by day (eve under .55),
// dry, the camera within 44: 220 s in (each try 40 s apart; 600 to 900 s after a visit) a grown squirrel tree within 9 of the
// view with no ordinary squirrel on it, nobody within 3, nothing tall toward the camera from .6 in front of the trunk, on the
// screen, with three free flat spots .7 to .95 from the trunk on the camera side (each mushroom gets a random turn); the nearest
// (with a little of the cell's hash) wins. One clock: in 1.2, then three trips run 1 / pick .7 / back 1 / climb 1.3 / hang 1.2 /
// down 1.1, look 2.5, away 1.5, dry 40. Each mushroom is on the ground, carried in the mouth or hung on the bark at .15, .21 and
// .27 of the tree's size beside the climbing line; hung ones stay through 'dry' and fade over its last 3 s. A resident within 1.2
// while the squirrel is on the ground drops a carried mushroom and sends the squirrel away. Ordinary squirrels, the squirrels'
// tag and the cat up a tree skip the tree while it runs. The first hanging near the view goes to the chronicle, with a message
// (once a visit). Looks only, nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class SquirrelMushrooms
    {
        public const string CHRON = "bsg1";         // «Белка впервые развесила грибы сушиться на дереве»
        public const string DRY_T = "Белка сушит грибы на дереве";
        public static readonly string[] SEQ;        // BSG_SEQ
        static readonly double[] DUR;
        public static readonly double[] T0;         // BSG_T
        static readonly double[] HH = { .15, .21, .27 }, HA = { -.4, .4, 0 };
        static readonly double[][] SPOTS = { new[] { -1, .7 }, new[] { .15, .95 }, new[] { 1.1, .75 } };
        static SquirrelMushrooms()
        {
            var s = new System.Collections.Generic.List<string> { "in" }; var d = new System.Collections.Generic.List<double> { 1.2 };
            string[] n = { "run", "pick", "back", "climb", "hang", "down" }; double[] l = { 1, .7, 1, 1.3, 1.2, 1.1 };
            for (int k = 0; k < 3; k++) for (int q = 0; q < 6; q++) { s.Add(n[q] + k); d.Add(l[q]); }
            s.Add("look"); d.Add(2.5); s.Add("away"); d.Add(1.5); s.Add("dry"); d.Add(40);
            SEQ = s.ToArray(); DUR = d.ToArray(); T0 = new double[SEQ.Length];
            double T = 0; for (int i = 0; i < SEQ.Length; i++) { T0[i] = T; T += DUR[i]; }
        }
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // early autumn or late summer, no winter
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<int, bool> NearCam;             // nearCam(c)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Mush { public double X, Z, R, H, Ha; }
        // BSG
        public string St = "off";
        public int I = -1, C = -1, Visits;
        public double Cool = 220, U, Dur = 1, Px, Pz, Ps = 1, By, A, Sx, Sz, Ox, Oz;
        public readonly Mush[] M = new Mush[3];
        public readonly char[] Mk = { 'g', 'g', 'g' };   // g on the ground, c carried, h hung
        public bool Said;
        // drawn: the squirrel while SqShown at SqAt [x, y, z (warped), pitch, turn, size] (YXZ); NMush mushrooms at MushAt [x, y, z,
        // tilt, turn, size] (YXZ)
        public bool SqShown;
        public int NMush;
        public readonly double[] SqAt = new double[6];
        public readonly double[][] MushAt = { new double[6], new double[6], new double[6] };
        readonly Squirrels sq; readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public SquirrelMushrooms(Squirrels sq, LandShape land, Lands lands, Folk folk, Construction sites, int seed = 226)
        {
            this.sq = sq; this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        public bool Taken(int c) => St != "off" && C == c;

        // bsgOk()
        bool Ok() => Season() && (Eve != null ? Eve() : 0) < .55 && !((WetK != null ? WetK() : 0) > .1) && CamDist() < 44;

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

        // bsgStart(false)
        bool Start()
        {
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double u0 = dx / l, u1 = dz / l, ua = Math.Atan2(u0, u1), bk = 1e9;
            int bc = -1; double[] bp = null; double bby = 0; Mush[] bms = null;
            foreach (int c in sq.Trees((int)Math.Floor(CamX()), (int)Math.Floor(CamZ()), 9))
            {
                if (sq.List.Exists(o => o.On && o.C == c)) continue;
                var p = sq.TrunkAt(c); double by = land.StandY(p[0], p[1]);
                if (!Seen(p[0] + u0 * .6, p[1] + u1 * .6, u0, u1) || folk.People.Exists(f => TerraMath.JsHypot(f.X - p[0], f.Z - p[1]) < 3)) continue;
                var ms = new System.Collections.Generic.List<Mush>();
                foreach (var S in SPOTS)
                {
                    Mush ok = null;
                    foreach (double dd in new[] { 0, .3, -.3, .6, -.6 })
                    {
                        double aa = ua + S[0] + dd, x = p[0] + Math.Sin(aa) * S[1], z = p[1] + Math.Cos(aa) * S[1];
                        int q = Guide.CellAt(land, x, z);
                        if (sites.WaterAt(q) || land.Bld[q] != 0 || land.Rock[q] != 0 || q != c && land.Obj[q] != 0 || Math.Abs(land.StandY(x, z) - by) > .2 || ms.Exists(m => TerraMath.JsHypot(m.X - x, m.Z - z) < .3)) continue;
                        ok = new Mush { X = x, Z = z, R = Rand() * 6.283 }; break;
                    }
                    if (ok == null) break;
                    ms.Add(ok);
                }
                if (ms.Count < 3) continue;
                var v = Project(p[0] + TerraMath.Wdx(p[0], p[1]), by + .3 * p[2], p[1] + TerraMath.Wdz(p[0], p[1]));
                if (v[2] >= 1 || Math.Abs(v[0]) > .7 || Math.Abs(v[1]) > .65) continue;
                double k = TerraMath.JsHypot(p[0] - CamX(), p[1] - CamZ()) + TerraMath.Hash(c % land.W + 31, c / land.W + 77) * 2;
                if (k < bk) { bk = k; bc = c; bp = p; bby = by; bms = ms.ToArray(); }
            }
            if (bc < 0) return false;
            for (int q = 0; q < 3; q++) { bms[q].H = HH[q] * bp[2]; bms[q].Ha = HA[q]; M[q] = bms[q]; Mk[q] = 'g'; }
            C = bc; Px = bp[0]; Pz = bp[1]; Ps = bp[2]; By = bby; A = ua + (Rand() - .5) * .5; Said = false; I = -1;
            Visits++;
            Next();
            return true;
        }

        // bsgNext()
        void Next()
        {
            I++;
            if (I >= SEQ.Length) { End(); return; }
            St = SEQ[I]; U = 0; Dur = DUR[I];
            if (St == "away") { Ox = Sx; Oz = Sz; }
        }

        // bsgEnd()
        void End() { St = "off"; I = -1; Cool = 600 + Rand() * 300; SqShown = false; NMush = 0; }

        // bsgClock()
        public double Clock() => T0[Math.Max(0, I)] + U;

        // bsgSt(T): the state at clock T, how far into it and how long it lasts
        static int StAt(double T) { int i = SEQ.Length - 1; while (i > 0 && T0[i] > T) i--; return i; }

        static int Trip(string nm) { char ch = nm[nm.Length - 1]; return ch >= '0' && ch <= '9' ? ch - '0' : -1; }

        // bsgPose(T, t): [x, y over its ground (the trunk base while on the trunk), z, turn, pitch, size 0..1]
        public double[] Pose(double T, double t)
        {
            int si = StAt(T); string nm = SEQ[si]; double u = T - T0[si], d = DUR[si], e = Math.Min(1, u / d), s = Ps, a = A;
            double B0 = Px + Math.Sin(a) * .22, B1 = Pz + Math.Cos(a) * .22, hp = ReducedMotion ? 0 : Math.Abs(Math.Sin(t * 16)) * .05,
                   cx = Px + Math.Sin(a) * .07 * s, cz = Pz + Math.Cos(a) * .07 * s;
            int k = Trip(nm); var Mu = M[k >= 0 && k < 3 ? k : 0];
            double dl = TerraMath.JsHypot(Mu.X - B0, Mu.Z - B1); if (dl == 0) dl = 1;
            double Rx = Mu.X - (Mu.X - B0) / dl * .13, Rz = Mu.Z - (Mu.Z - B1) / dl * .13;
            string ty = k >= 0 ? nm.Substring(0, nm.Length - 1) : nm;
            if (nm == "in") return new[] { B0, 0, B1, a, -.45, TerraMath.SStep(0, .6, u) };
            if (nm == "look") return new[] { B0, 0, B1, a + (ReducedMotion ? 0 : .5 * Math.Sin(u * 2.2)), -.45, 1 };
            if (nm == "away") { double g = 1 - TerraMath.SStep(.55, 1, e); return new[] { Ox + Math.Sin(a) * 1.8 * e, hp, Oz + Math.Cos(a) * 1.8 * e, a, 0, g }; }
            if (nm == "dry") return new[] { B0, 0, B1, a, 0, 0 };
            double h = Mu.H;
            if (ty == "run") return new[] { B0 + (Rx - B0) * e, e < .95 ? hp : 0, B1 + (Rz - B1) * e, Math.Atan2(Rx - B0, Rz - B1), 0, 1 };
            if (ty == "pick") return new[] { Rx, 0, Rz, Math.Atan2(Mu.X - Rx, Mu.Z - Rz), u < .45 ? .35 * TerraMath.SStep(0, .2, u) : .35 * (1 - TerraMath.SStep(.45, .65, u)), 1 };
            if (ty == "back") return new[] { Rx + (B0 - Rx) * e, e < .95 ? hp : 0, Rz + (B1 - Rz) * e, Math.Atan2(B0 - Rx, B1 - Rz), 0, 1 };
            if (ty == "climb") { double k2 = TerraMath.SStep(0, .15, e); return new[] { B0 + (cx - B0) * k2, h * TerraMath.SStep(.1, 1, e), B1 + (cz - B1) * k2, a + Math.PI, -Math.PI / 2 * k2, 1 }; }
            if (ty == "hang") return new[] { cx, h, cz, a + Math.PI, -Math.PI / 2 + (ReducedMotion ? 0 : u > .7 ? .2 * Math.Sin((u - .7) * 9) : 0), 1 };
            if (ty == "down") { double k2 = TerraMath.SStep(.85, 1, e); return new[] { cx + (B0 - cx) * k2, h * (1 - TerraMath.SStep(0, .9, e)), cz + (B1 - cz) * k2, a, Math.PI / 2 * (1 - k2), 1 }; }
            return new[] { B0, 0, B1, a, 0, 1 };
        }

        static bool Ground(string st) { if (st == "in" || st == "look") return true; int k = Trip(st); if (k < 0) return false; string ty = st.Substring(0, st.Length - 1); return ty == "run" || ty == "pick" || ty == "back"; }

        // updateBsg290(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                if ((Cool -= dt) <= 0) { Cool = 40; if (Ok() && Start()) Cool = 600; }
                return;
            }
            if (St != "dry" && (land.Obj[C] != Flora.T_TREE || lands.Hidden(C))) { End(); return; }
            if (Ground(St) && folk.People.Exists(f => TerraMath.JsHypot(f.X - Sx, f.Z - Sz) < 1.2))
            {
                for (int q = 0; q < 3; q++) if (Mk[q] == 'c') { Mk[q] = 'g'; M[q].X = Sx; M[q].Z = Sz; }
                I = SEQ.Length - 3; Next();
            }
            U += dt;
            if (U >= Dur) { Next(); if (St == "off") return; }
            double T = Clock(); var P = Pose(T, t); string st = St; double u = U; int k = Trip(st);
            string ty = k >= 0 ? st.Substring(0, st.Length - 1) : st;
            bool up = k >= 0 && (ty == "climb" || ty == "hang" || ty == "down");
            if (ty == "pick" && k >= 0 && u > .35 && Mk[k] == 'g') Mk[k] = 'c';
            if (ty == "hang" && k >= 0 && u > .6 && Mk[k] == 'c') Mk[k] = 'h';
            Sx = P[0]; Sz = P[2];
            double sc0 = Math.Max(.001, P[5]) * 1.6, py = (up ? By : land.StandY(P[0], P[2])) + P[1];
            land.Boles?.Cling(C, Ps, up ? P[1] : 0, .07 * Ps, Px, Pz, ref P[0], ref P[2]);
            SqAt[0] = P[0] + TerraMath.Wdx(P[0], P[2]); SqAt[1] = py; SqAt[2] = P[2] + TerraMath.Wdz(P[0], P[2]); SqAt[3] = P[4]; SqAt[4] = P[3]; SqAt[5] = sc0;
            SqShown = P[5] > .01;
            // bsgV: the mouth, (0, .075, .12) on the squirrel
            double y1 = .075 * Math.Cos(P[4]) - .12 * Math.Sin(P[4]), z1 = .075 * Math.Sin(P[4]) + .12 * Math.Cos(P[4]);
            double vx = SqAt[0] + Math.Sin(P[3]) * z1 * sc0, vy = py + y1 * sc0, vz = SqAt[2] + Math.Cos(P[3]) * z1 * sc0;
            double fin = st == "dry" ? 1 - TerraMath.SStep(Dur - 3, Dur, u) : 1;
            int n = 0;
            for (int q = 0; q < 3; q++)
            {
                var Mu = M[q]; char mk = Mk[q];
                double x, y, z, rx = 0, ry = Mu.R, sc = .9 * fin;
                if (mk == 'g') { x = Mu.X + TerraMath.Wdx(Mu.X, Mu.Z); z = Mu.Z + TerraMath.Wdz(Mu.X, Mu.Z); y = land.StandY(Mu.X, Mu.Z); if (st == "in") sc *= TerraMath.SStep(0, 1, u); }
                else
                {
                    double ah = A + Mu.Ha, hx0 = Px + Math.Sin(ah) * .095 * Ps, hz0 = Pz + Math.Cos(ah) * .095 * Ps; land.Boles?.Cling(C, Ps, Mu.H + .02, .077 * Ps, Px, Pz, ref hx0, ref hz0); double hx = hx0 + TerraMath.Wdx(hx0, hz0), hz = hz0 + TerraMath.Wdz(hx0, hz0), hy = By + Mu.H + .02;
                    if (mk == 'c') { x = vx; y = vy - .035; z = vz; rx = Math.PI / 2; ry = P[3] + Math.PI / 2; sc *= .75; }
                    else if (st == "hang" + q && u < .9)
                    {
                        double k2 = TerraMath.SStep(.6, .9, u);
                        x = vx + (hx - vx) * k2; y = vy - .035 + (hy - vy + .035) * k2; z = vz + (hz - vz) * k2; rx = Math.PI / 2 * (1 - k2) + .55 * k2; ry = ah; sc *= .75 + .25 * k2;
                    }
                    else { x = hx; y = hy; z = hz; rx = .55; ry = ah; sc *= 1.15; }
                }
                if (sc < .01) continue;
                var o = MushAt[n++]; o[0] = x; o[1] = y; o[2] = z; o[3] = rx; o[4] = ry; o[5] = sc;
            }
            NMush = n;
            if (!Said && st == "hang0" && u > .8 && NearCam != null && NearCam(C))
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(DRY_T, 3.2f);
            }
        }
    }
}
