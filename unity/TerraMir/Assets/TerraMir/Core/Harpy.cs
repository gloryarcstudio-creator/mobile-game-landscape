// A harpy eagle's nest on the Far land (step U288), the prototype's updateHpy409 (HPY, hpyPath, hpySite, hpyCome): while the Far land
// is open, the camera under 34 and no rain over .3, the nest within 16 of the view and its tree standing; it fades in and out. The
// nest tree (looked for every 3 s when there is none, or the view is 16 away or the tree is gone, and it has faded, the parent away
// or the tree gone): a free broadleaf Far land tree within 9 of the view (not the toucans', capuchins', howlers' or sloth's, not a
// blooming ipe, 3 from their places); the highest crown top on screen near the view wins. The nest sits .08 into the crown top, the
// white chick in the middle bobbing its head. The parent (.7) is away 35–60 s (the first time 8–15 s), then glides in from 9 away and
// 2.5 up along the best of 16 headings whose line keeps 1.8 over the ground (3.5 s), lands (.6 s, fast wingbeats), perches on the rim
// 12–18 s facing the chick (4 bows from 2 s, the chick begging), takes off (1 s) and glides out to 10 away (4 s); no visits at night
// (eve over .85). A whistle when it lands near; the chronicle and a message on the first landing near. Looks and sound only, nothing
// is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Harpy
    {
        public const string CHRON = "hpy409";       // «На верхушке высокого дерева Дальней земли гарпия прилетела к гнезду и кормит пушистого птенца»
        public const string SEEN_T = "Гарпия кормит птенца";
        public static readonly string[] STATES = { "away", "in", "land", "perch", "off", "out" };
        static readonly double[] EXIT = { 0, .4, -.4, .8, -.8, 1.2, -1.2 };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30, CamYaw = () => 0, CamPitch = () => .7;   // cam.tx, .tz, .dist, .yaw, .pitch
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<double[]> SlothAt = () => null;  // the sloth's trunk [x, z] while it has a tree
        public bool ReducedMotion, Hold;            // Hold: frozen (G.hpyHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        // HPY
        public int Tree = -1;                       // the nest tree's cell, or -1
        public double[] N;                          // the nest [x, y, z], or null
        public double[] V = { 0, 1 };               // from the nest toward the perch [x, z]
        public double[] S, E, P;                    // where the glide in starts, where the glide out ends, the perch
        public double K, T, Next = 10, Chk, Dur, Dir, Low = 9;
        public string St = "away", Why = "";
        public int Sites, Visits, Lands, Bows, Bad;
        public bool Said;
        // drawn (YXZ, each [x, y, z, turn about y, then about x, size]): the nest at NestAt and the chick at ChickAt and its head at
        // ChickHeadAt while NestShown; NChickWing begging wings at ChickWingAt [.., turn, 0, raised about z, size]; the parent while
        // Shown at BodyAt and its head at HeadAt, NWing wings at WingAt [.., turn, 0, flap about z, size]
        public bool NestShown, Shown; public int NChickWing, NWing;
        public readonly double[] NestAt = new double[6], ChickAt = new double[6], ChickHeadAt = new double[6], BodyAt = new double[6], HeadAt = new double[6];
        public readonly double[][] ChickWingAt = { new double[7], new double[7] }, WingAt = { new double[7], new double[7] };
        readonly LandShape land; readonly Lands lands; readonly Toucans tcn; readonly Capuchins kpc; readonly GoldenTrees ipe; readonly Howlers hwl;

        public Harpy(LandShape land, Lands lands, Toucans tcn, Capuchins kpc, GoldenTrees ipe, Howlers hwl, int seed = 409)
        {
            this.land = land; this.lands = lands; this.tcn = tcn; this.kpc = kpc; this.ipe = ipe; this.hwl = hwl;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        public bool Ok() => lands.LandOpen(5) && CamDist() < 34 && !(WetK() > .3);   // hpyOk

        public bool Holds(int c) => Tree >= 0 && c == Tree;   // c === HPY.c

        bool Standing(int c) => land.Obj[c] == Flora.T_TREE && !lands.Hidden(c);

        static bool Near(double[] p, int c, int w) => p != null && TerraMath.JsHypot(c % w + .5 - p[0], (c - c % w) / w + .5 - p[1]) < 3;

        // hpyPath(a): the lowest the glide along heading a keeps over the ground (-9 when it leaves the map)
        public double Path(double a)
        {
            double dx = Math.Sin(a), dz = Math.Cos(a), low = 9;
            for (int k = 1; k <= 12; k++)
            {
                double f = k / 12.0, d = 9 * f;
                if (d < 1.5) continue;
                double x = N[0] + dx * d, z = N[2] + dz * d, y = N[1] + .15 + 2.35 * f;
                if (!land.Inb((int)Math.Floor(x), (int)Math.Floor(z))) return -9;
                low = Math.Min(low, y - land.Underfoot(x, z));
            }
            return low;
        }

        // hpySite()
        public bool Site()
        {
            Why = ""; Tree = -1; N = null;
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            int w = land.W; var sl = SlothAt?.Invoke();
            var L = tcn.Trees(CamX(), CamZ(), 9).FindAll(c =>
            {
                if (!tcn.Free(c)) return false;
                string kd = Flora.TreeZone(c, w, land.ArtRevision);
                return (kd == "jungle" || kd == "meadow") && !ipe.Group.Exists(g => g.C == c) && !hwl.T.Contains(c) && !Near(tcn.C, c, w) && !Near(kpc.C, c, w) && !Near(hwl.C, c, w) && !Near(sl, c, w);
            });
            int best = -1; double bs = -1e9;
            foreach (int c in L)
            {
                var p = tcn.TopOf(c);
                bool onScr = false;
                if (Project != null) { var v = Project(p[0], p[1], p[2]); onScr = v[2] < 1 && Math.Abs(v[0]) < .7 && Math.Abs(v[1]) < .65; }
                double sc = p[1] * 1.5 + (onScr ? 4 : 0) - TerraMath.JsHypot(p[0] - CamX(), p[2] - CamZ()) * .3 + TerraMath.Hash(c % w + 409, (c - c % w) / w) * .3;
                if (sc > bs) { bs = sc; best = c; }
            }
            if (best < 0) { Why = "notrees"; return false; }
            var q = tcn.TopOf(best);
            Tree = best; N = new[] { q[0], q[1] - .08, q[2] };
            double cx = CamX() + Math.Sin(CamYaw()) * CamDist() * Math.Cos(CamPitch()), cz = CamZ() + Math.Cos(CamYaw()) * CamDist() * Math.Cos(CamPitch()), ac = Math.Atan2(cx - q[0], cz - q[2]) + 1.2;
            V = new[] { Math.Sin(ac), Math.Cos(ac) }; St = "away"; T = 0; Next = 8 + Rand() * 7; K = 0; Sites++;
            return true;
        }

        // hpyCome(): the parent glides in
        public bool Come()
        {
            if (N == null || St != "away") return false;
            double cx = CamX() + Math.Sin(CamYaw()) * CamDist(), cz = CamZ() + Math.Cos(CamYaw()) * CamDist(), toC = Math.Atan2(cx - N[0], cz - N[2]);
            double best = 0, bs = -1e9; bool found = false;
            for (int k = 0; k < 16; k++)
            {
                double a = k * 6.283 / 16, low = Path(a);
                if (low < 1.8) continue;
                double da = a - toC; da = Math.Abs(Math.Atan2(Math.Sin(da), Math.Cos(da)));
                double sc = -Math.Abs(da - 1.57) + Rand() * .4;
                if (sc > bs) { bs = sc; best = a; found = true; }
            }
            if (!found) { Why = "nosky"; Next = 10; return false; }
            P = new[] { N[0] + V[0] * .2, N[1] + .02, N[2] + V[1] * .2 }; Dir = best; S = new[] { N[0] + Math.Sin(best) * 9, N[1] + 2.5, N[2] + Math.Cos(best) * 9 };
            double eb = best + Math.PI * .7, el = -9;
            foreach (double da in EXIT)
            {
                double l = Path(best + Math.PI * .7 + da);
                if (l > el) { el = l; eb = best + Math.PI * .7 + da; }
                if (l >= 1.8) break;
            }
            E = new[] { N[0] + Math.Sin(eb) * 10, N[1] + 2.5, N[2] + Math.Cos(eb) * 10 }; St = "in"; T = 0; Visits++;
            return true;
        }

        static double Sm(double x) { x = Math.Max(0, Math.Min(1, x)); return x * x * (3 - 2 * x); }

        // a point (0, py, pz) on a body at (x, y, z) turned ry, pitched rx, of size s (three.js's YXZ)
        static double[] On(double x, double y, double z, double ry, double rx, double s, double py, double pz)
        {
            double a = py * s, b = pz * s, y2 = a * Math.Cos(rx) - b * Math.Sin(rx), z2 = a * Math.Sin(rx) + b * Math.Cos(rx);
            return new[] { x + z2 * Math.Sin(ry), y + y2, z + z2 * Math.Cos(ry) };
        }

        // updateHpy409(dt, t)
        public void Update(double dt, double t)
        {
            double d = Hold ? 0 : Math.Max(0, dt);
            if ((Chk -= d) <= 0)
            {
                Chk = 3;
                if (Ok())
                {
                    bool far = N == null || TerraMath.JsHypot(CamX() - N[0], CamZ() - N[2]) > 16, gone = Tree >= 0 && !Standing(Tree);
                    if ((far || gone) && K < .01 && (St == "away" || gone)) Site();
                }
            }
            bool ok = Tree >= 0 && Standing(Tree), show = Ok() && ok && N != null && TerraMath.JsHypot(CamX() - N[0], CamZ() - N[2]) < 16;
            K = N == null ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * d));
            if (!(K > 0))
            {
                NestShown = Shown = false; NChickWing = NWing = 0;
                if (St != "away") { St = "away"; Next = 20; }
                return;
            }
            if (tcn.Holds(Tree) || kpc.Holds(Tree)) Bad++;
            double m = ReducedMotion ? 0 : 1, kk = K; bool night = Eve() > .85;
            T += d; double T0 = T;
            if (St == "away") { if (!night && (Next -= d) <= 0 && K > .5) { if (!Come()) Next = 10; } }
            else if (St == "in" && T0 >= 3.5) { St = "land"; T = 0; }
            else if (St == "land" && T0 >= .6)
            {
                St = "perch"; T = 0; Dur = 12 + Rand() * 6; Lands++;
                bool near = CamDist() < 28 && TerraMath.JsHypot(CamX() - N[0], CamZ() - N[2]) < 14;
                if (near)
                {
                    Tone?.Invoke(1150, .5, .006, "sine", 880, 0); Tone?.Invoke(1050, .4, .005, "sine", 820, .55);
                    if (!Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                }
            }
            else if (St == "perch" && T0 >= Dur) { St = "off"; T = 0; }
            else if (St == "off" && T0 >= 1) { St = "out"; T = 0; }
            else if (St == "out" && T0 >= 4) { St = "away"; T = 0; Next = 35 + Rand() * 25; }
            NestAt[0] = N[0]; NestAt[1] = N[1]; NestAt[2] = N[2]; NestAt[3] = 0; NestAt[4] = 0; NestAt[5] = kk; NestShown = true;
            string st = St; double Tn = T, faceC = Math.Atan2(V[0], V[1]);
            double beg = 0, bow = 0;
            if (st == "perch" && Tn > 2 && Tn < 2 + 4 * 1.6)
            {
                double u = ((Tn - 2) % 1.6) / 1.6; bow = Math.Sin(Math.PI * Math.Min(1, u / .6));
                if (u - d / 1.6 < 0 || ((Tn - 2 - d) % 1.6) / 1.6 > u) Bows++;
                beg = 1;
            }
            else if (st == "land" || (st == "perch" && Tn < 2)) beg = .6;
            double CS = .9 * kk, cx = N[0] - V[0] * .1, cz = N[2] - V[1] * .1, cy = N[1] + .03, cb = Math.Sin(t * 2.2) * .03 * m * (1 - beg) + (night ? .06 : 0);
            ChickAt[0] = cx; ChickAt[1] = cy; ChickAt[2] = cz; ChickAt[3] = faceC; ChickAt[4] = 0; ChickAt[5] = CS;
            ChickHeadAt[0] = cx; ChickHeadAt[1] = cy + .13 * CS; ChickHeadAt[2] = cz; ChickHeadAt[3] = faceC + Math.Sin(t * .7) * .5 * m * (1 - beg); ChickHeadAt[4] = -.7 * beg + cb * 3 + (night ? .5 : 0); ChickHeadAt[5] = CS;
            int cw = 0;
            if (beg > 0)
            {
                double fl = (.5 + Math.Sin(t * 22) * .5) * beg * m;
                for (int sd = 1; sd >= -1; sd -= 2)
                {
                    double cr = Math.Cos(faceC), sr = Math.Sin(faceC); var o = ChickWingAt[cw++];
                    o[0] = cx + cr * .06 * CS * sd; o[1] = cy + .09 * CS; o[2] = cz - sr * .06 * CS * sd; o[3] = sd > 0 ? faceC : faceC + Math.PI; o[4] = 0; o[5] = .3 + fl * .6; o[6] = CS;
                }
            }
            NChickWing = cw;
            bool vis = true; double x = 0, y = 0, z = 0, ry = 0, rx = 0, flap = 0; bool flaps = false;
            if (st == "away") vis = false;
            else if (st == "in")
            {
                double f = Sm(T0 / 3.5), lx = P[0] + Math.Sin(Dir) * .7, ly = P[1] + .3, lz = P[2] + Math.Cos(Dir) * .7;
                x = S[0] + (lx - S[0]) * f; y = S[1] + (ly - S[1]) * f; z = S[2] + (lz - S[2]) * f; ry = Dir + Math.PI; rx = .12; flap = Math.Sin(t * 4) * .18 * m + .05; flaps = true;
            }
            else if (st == "land")
            {
                double f = Sm(T0 / .6), lx = P[0] + Math.Sin(Dir) * .7, ly = P[1] + .3, lz = P[2] + Math.Cos(Dir) * .7;
                x = lx + (P[0] - lx) * f; y = ly + (P[1] - ly) * f; z = lz + (P[2] - lz) * f;
                double a = Dir + Math.PI, b = faceC + Math.PI, db = Math.Atan2(Math.Sin(b - a), Math.Cos(b - a));
                ry = a + db * f; rx = -.45 * (1 - f); flap = .5 + Math.Sin(t * 16) * .6 * m; flaps = true;
            }
            else if (st == "perch") { x = P[0]; y = P[1]; z = P[2]; ry = faceC + Math.PI; rx = .55 * bow; }
            else if (st == "off")
            {
                double f = Sm(T0 / 1), a = Math.Atan2(E[0] - P[0], E[2] - P[2]);
                x = P[0] + Math.Sin(a) * .6 * f; y = P[1] + .45 * f; z = P[2] + Math.Cos(a) * .6 * f; ry = a; rx = -.3 * (1 - f); flap = .4 + Math.Sin(t * 15) * .6 * m; flaps = true;
            }
            else if (st == "out")
            {
                double f = Sm(T0 / 4), a = Math.Atan2(E[0] - P[0], E[2] - P[2]), ox = P[0] + Math.Sin(a) * .6, oy = P[1] + .45, oz = P[2] + Math.Cos(a) * .6;
                x = ox + (E[0] - ox) * f; y = oy + (E[1] - oy) * f; z = oz + (E[2] - oz) * f; ry = a; rx = -.1; flap = Math.Sin(t * 5) * .2 * m + .05; flaps = true;
            }
            if (vis && (st == "in" || st == "out")) Low = Math.Min(Low, y - land.Underfoot(x, z));
            if (vis)
            {
                double ps = .7 * kk;
                BodyAt[0] = x; BodyAt[1] = y; BodyAt[2] = z; BodyAt[3] = ry; BodyAt[4] = rx; BodyAt[5] = ps;
                var hp = On(x, y, z, ry, rx, ps, .29, .05);
                HeadAt[0] = hp[0]; HeadAt[1] = hp[1]; HeadAt[2] = hp[2]; HeadAt[3] = ry; HeadAt[4] = rx * .7 + (st == "perch" ? .25 * bow : 0); HeadAt[5] = ps;
                Shown = true;
                int wn = 0;
                if (flaps)
                {
                    // the prototype reads put68's shared matrix, which by now holds the head's pose
                    double cr = Math.Cos(ry), sr = Math.Sin(ry); var wp = On(HeadAt[0], HeadAt[1], HeadAt[2], ry, HeadAt[4], ps, .21, -.01);
                    for (int sd = 1; sd >= -1; sd -= 2)
                    {
                        var o = WingAt[wn++]; o[0] = wp[0] + cr * .07 * ps * sd; o[1] = wp[1]; o[2] = wp[2] - sr * .07 * ps * sd; o[3] = sd > 0 ? ry : ry + Math.PI; o[4] = 0; o[5] = flap; o[6] = ps;
                    }
                }
                NWing = wn;
            }
            else { Shown = false; NWing = 0; }
        }
    }
}
