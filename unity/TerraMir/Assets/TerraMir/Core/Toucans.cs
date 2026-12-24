// Toucans in the trees of the Far land (step U276), the prototype's updateTcn397 (TCN, tcnTrees, tcnSite, tcnTop, tcnFree, tcnFly,
// tcnToss): while the Far land is open, before late evening (eve < .9), without rain over .3 and the camera under 34, the toucans'
// grove within 14 of the view; it fades in and out. The grove (looked for every 3 s when there is none, or the view is 14 away, and
// it has faded): the grown trees of the Far land within 9 of the view; its middle is the tree with the most such trees within 6 (4
// or more, 6 or more from the capuchins' grove), on screen preferred. Three toucans (1.6 times their size) sit on the crowns of the
// nearest trees, one to a tree, swaying with the wind: they look about, croak now and then, every 8–15 s may toss a berry and catch
// it (.7 s), and after 7–14 s hop over to a free tree 1.5–6 away within 7 of the middle in a bouncing flight (2.2 a second). A cut
// tree sends its bird away. The chronicle and a message on the first toss near the view. Looks and sound only, nothing is saved.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Toucans
    {
        public const string CHRON = "tcn397";       // «В лесу Дальней земли тукан подбросил ягоду и поймал её клювом»
        public const string SEEN_T = "Тукан ловко поймал ягоду";
        public const int N = 3;
        public const double SZ = 1.6;               // their size (S)
        public static readonly string[] STATES = { "perch", "toss", "fly", "gone" };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<double[]> CapuchinsAt = () => null;   // KPC.C, the capuchins' grove [x, z], or null
        public Func<int, bool> Taken = c => false;  // the tree of the sloth (SLV.c), the harpy (HPY.c), the howlers (HWL.T) or a capuchin
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public sealed class Bird
        {
            public int N, Tree, Tc = -1; public string St = "perch";
            public double X, Y, Z, Ry, Look, Lt, T, Dur, Toss, Call, Fx, Fy, Fz, Tx, Ty, Tz, Top, Ph;
        }

        // TCN
        public double K, Chk;
        public double[] C;                          // the grove's middle [x, z], or null
        public int Sites, Tosses, Flights, Calls, Bad;
        public string Why = "";
        public bool Said;
        public readonly List<Bird> A = new List<Bird>();
        // drawn while Shown, slots 0..NDrawn - 1 (YXZ, each [x, y, z, turn about y, then about x or z, size]): the body at BodyAt
        // [.., pitch], the head at HeadAt [.., nod]; with WingOn the wings at WingAt[2n] (left) and WingAt[2n + 1] (right) [.., flap
        // about z, size]; with BerOn the berry at BerAt [x, y, z, size]. A bird that leaves for good keeps its slot as it was
        public bool Shown; public int NDrawn;
        public readonly bool[] WingOn = new bool[N], BerOn = new bool[N];
        public readonly double[][] BodyAt = new double[N][], HeadAt = new double[N][], WingAt = new double[2 * N][], BerAt = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly Folk folk;

        public Toucans(LandShape land, Lands lands, Folk folk, int seed = 397)
        {
            this.land = land; this.lands = lands; this.folk = folk;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { BodyAt[k] = new double[6]; HeadAt[k] = new double[6]; BerAt[k] = new double[4]; }
            for (int k = 0; k < 2 * N; k++) WingAt[k] = new double[6];
        }

        public bool Ok() => lands.LandOpen(5) && Eve() < .9 && !(WetK() > .3) && CamDist() < 34;   // tcnOk

        public double Grown(int c) => folk != null && folk.GrowS != null && folk.GrowS[c] != 0 ? folk.GrowS[c] : 1;   // growS[c] || 1

        // tcnTrees(cx, cz, R): the grown trees of the Far land within R
        public List<int> Trees(double cx, double cz, double R)
        {
            var o = new List<int>();
            for (int j = (int)Math.Floor(cz - R); j <= (int)Math.Floor(cz + R); j++)
                for (int i = (int)Math.Floor(cx - R); i <= (int)Math.Floor(cx + R); i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (land.Obj[c] == Flora.T_TREE && land.Region[c] == 5 && Grown(c) > .85 && !lands.Hidden(c) && TerraMath.JsHypot(i + .5 - cx, j + .5 - cz) <= R) o.Add(c);
                }
            return o;
        }

        public double SizeOf(int c) => (.85 + TerraMath.Hash(c % land.W + 13, c / land.W + 29) * .4) * Grown(c);

        // tcnTop(c): treeTop(c) (with the wind's sway), .13 higher
        public double[] TopOf(int c)
        {
            int i = c % land.W, j = c / land.W;
            double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1), r3 = TerraMath.Hash(i + 13, j + 29);
            double x = i + .5 + (r1 - .5) * .36, z = j + .5 + (r2 - .5) * .36, sc = (.85 + r3 * .4) * Grown(c);
            return new[] { x + TerraMath.Wdx(x, z), land.Treetop(c, sc) + .13, z + TerraMath.Wdz(x, z) };
        }

        // tcnSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            var L = Trees(CamX(), CamZ(), 9); int best = -1; double bs = -1e9;
            var kp = CapuchinsAt != null ? CapuchinsAt() : null;
            int w = land.W;
            foreach (int c in L)
            {
                int i = c % w, j = c / w, n = L.Count(o => TerraMath.JsHypot(o % w - i, o / w - j) <= 6);
                if (n < 4) continue;
                if (kp != null && TerraMath.JsHypot(i + .5 - kp[0], j + .5 - kp[1]) < 6) continue;
                bool on = false;
                if (Project != null)
                {
                    var p = TopOf(c); var v = Project(p[0], p[1], p[2]);
                    on = v[2] < 1 && Math.Abs(v[0]) < .8 && Math.Abs(v[1]) < .75;
                }
                double sc = n * .5 - TerraMath.JsHypot(i + .5 - CamX(), j + .5 - CamZ()) * .4 + (on ? 4 : 0) + Rand() * .3;
                if (sc > bs) { bs = sc; best = c; }
            }
            if (best < 0) { Why = "notrees"; return false; }
            int bi = best % w, bj = best / w;
            C = new[] { bi + .5, bj + .5 }; K = 0; Sites++;
            var T = Trees(bi + .5, bj + .5, 6).OrderBy(a => TerraMath.JsHypot(a % w - bi, a / w - bj)).ToList();   // a stable sort, as V8's
            A.Clear();
            for (int n = 0; n < 3 && n < T.Count; n++)
            {
                int c = T[n == 0 ? 0 : Math.Min(T.Count - 1, n * 2)];
                if (A.Exists(q => q.Tree == c)) continue;
                var p = TopOf(c);
                A.Add(new Bird { N = n, Tree = c, X = p[0], Y = p[1], Z = p[2], Ry = Rand() * 6.283, Dur = 4 + Rand() * 8, Toss = 9 + Rand() * 8, Call = 3 + Rand() * 6, Ph = Rand() * 6.283 });
            }
            if (A.Count == 0) { Why = "notrees"; C = null; return false; }
            return true;
        }

        // tcnFree(c)
        public bool Free(int c) => land.Obj[c] == Flora.T_TREE && !lands.Hidden(c) && !(Taken != null && Taken(c)) && !A.Exists(q => q.Tree == c || q.Tc == c);
        public bool Holds(int c) => A.Exists(q => q.Tree == c || q.Tc == c);   // TCN.a.some(q => q.c === c || q.tc === c)

        // tcnFly(n): bird n hops over to another tree
        public bool Fly(int n)
        {
            var q = n >= 0 && n < A.Count ? A[n] : null;
            if (q == null || q.St != "perch") return false;
            int w = land.W;
            var L = Trees(q.X, q.Z, 6).FindAll(c =>
            {
                int i = c % w, j = c / w; double dd = TerraMath.JsHypot(i + .5 - q.X, j + .5 - q.Z);
                return dd >= 1.5 && TerraMath.JsHypot(i + .5 - C[0], j + .5 - C[1]) <= 7 && Free(c);
            });
            if (L.Count == 0) return false;
            int to = L[(int)Math.Floor(Rand() * L.Count)]; var p = TopOf(to);
            q.St = "fly"; q.T = 0; q.Fx = q.X; q.Fy = q.Y; q.Fz = q.Z; q.Tc = to; q.Tx = p[0]; q.Ty = p[1]; q.Tz = p[2];
            q.Dur = TerraMath.JsHypot(p[0] - q.X, p[2] - q.Z) / 2.2 + .5; q.Top = Math.Max(q.Y, p[1]) + .5; q.Ry = Math.Atan2(p[0] - q.X, p[2] - q.Z); Flights++;
            return true;
        }

        // tcnToss(n): bird n tosses a berry
        public bool TossBerry(int n)
        {
            var q = n >= 0 && n < A.Count ? A[n] : null;
            if (q == null || q.St != "perch") return false;
            q.St = "toss"; q.T = 0; Tosses++;
            if (CamDist() < 30 && TerraMath.JsHypot(CamX() - q.X, CamZ() - q.Z) < 12 && !Said)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
            }
            return true;
        }

        // updateTcn397(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if ((Chk -= d) <= 0)
            {
                Chk = 3;
                if (Ok())
                {
                    bool far = C == null || TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) > 14;
                    if (far && K < .01) Site();
                }
            }
            bool show = Ok() && C != null && A.Count > 0 && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 14;
            K = C == null ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * d));
            if (!(K > 0)) { Shown = false; NDrawn = 0; return; }
            double m = ReducedMotion ? 0 : 1, sk = SZ * K;
            bool near = CamDist() < 30 && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 12;
            for (int u = 0; u < A.Count; u++)
            {
                var q = A[u];
                q.T += d;
                double pitch = 0, hx = 0, flap = 0;
                bool fly = false, wings = false;
                if (q.St == "perch" || q.St == "toss")
                {
                    if (land.Obj[q.Tree] != Flora.T_TREE || lands.Hidden(q.Tree)) { q.St = "perch"; if (!Fly(q.N)) { q.St = "gone"; continue; } }
                    else { var p = TopOf(q.Tree); q.X = p[0]; q.Y = p[1]; q.Z = p[2]; }
                }
                if (q.St == "perch")
                {
                    if ((q.Lt -= d) <= 0) { q.Lt = 1 + Rand() * 2; q.Look = (Rand() - .5) * 2.2; if (Rand() < .25) q.Ry += (Rand() - .5) * 1.6; }
                    if ((q.Call -= d) <= 0)
                    {
                        q.Call = 6 + Rand() * 8; Calls++;
                        if (near) for (int k = 0; k < 3; k++) Tone?.Invoke(330 + k * 15, .1, .006, "square", 260, k * .16);
                    }
                    hx = -.15 * Math.Max(0, Math.Sin(t * 1.7 + q.Ph)) * m;
                    if ((q.Toss -= d) <= 0) { q.Toss = 8 + Rand() * 7; if (Rand() < .7) TossBerry(q.N); }
                    else if (q.T >= q.Dur) { q.T = 0; q.Dur = 7 + Rand() * 7; Fly(q.N); }
                }
                if (q.St == "toss")
                {
                    double k = Math.Min(1, q.T / .7);
                    hx = -.9 * Math.Sin(Math.PI * Math.Min(1, k * 1.15)); q.Look *= .9;
                    if (k >= 1) { q.St = "perch"; q.T = 0; if (near) Tone?.Invoke(520, .05, .006, "triangle", 420, 0); }
                }
                if (q.St == "fly")
                {
                    fly = true; wings = true;
                    double k = Math.Min(1, q.T / q.Dur), e = k * k * (3 - 2 * k), arc = 4 * k * (1 - k);
                    q.X = q.Fx + (q.Tx - q.Fx) * e; q.Z = q.Fz + (q.Tz - q.Fz) * e;
                    double y0 = q.Fy + (q.Ty - q.Fy) * e, dip = .07 * Math.Sin(k * Math.PI * 6) * m;
                    q.Y = y0 + (q.Top - Math.Max(q.Fy, q.Ty) + Math.Abs(q.Fy - q.Ty) * .5) * arc + dip;
                    flap = Math.Cos(k * Math.PI * 6) > 0 ? Math.Sin(t * 22 + q.Ph) * .8 * m : .05; pitch = 1.15;
                    if (k >= 1) { q.St = "perch"; q.Tree = q.Tc; q.Tc = -1; q.T = 0; q.Dur = 7 + Rand() * 7; var p = TopOf(q.Tree); q.X = p[0]; q.Y = p[1]; q.Z = p[2]; }
                }
                if ((q.St == "perch" || q.St == "toss") && A.Exists(o => o != q && (o.St == "perch" || o.St == "toss") && o.Tree == q.Tree)) Bad++;
                double cr = Math.Cos(q.Ry), sr = Math.Sin(q.Ry);
                int n = q.N;
                var b = BodyAt[n]; b[0] = q.X; b[1] = q.Y; b[2] = q.Z; b[3] = q.Ry; b[4] = pitch; b[5] = sk;
                double ny = .2 * Math.Cos(pitch), nz = .2 * Math.Sin(pitch) + .01;
                var h = HeadAt[n]; h[0] = q.X + sr * nz * sk; h[1] = q.Y + ny * sk; h[2] = q.Z + cr * nz * sk; h[3] = q.Ry + (fly ? 0 : q.Look); h[4] = fly ? 0 : hx; h[5] = sk;
                WingOn[n] = wings;
                if (wings)
                    for (int sd = -1; sd <= 1; sd += 2)
                    {
                        double oy = .13 * Math.Cos(pitch), oz = .13 * Math.Sin(pitch);
                        var g = WingAt[n * 2 + (sd > 0 ? 1 : 0)];
                        g[0] = q.X + (sd * .045 * cr + oz * sr) * sk; g[1] = q.Y + oy * sk; g[2] = q.Z + (-sd * .045 * sr + oz * cr) * sk; g[3] = q.Ry + (sd > 0 ? 0 : Math.PI); g[4] = flap; g[5] = sk;
                    }
                BerOn[n] = q.St == "toss";
                if (BerOn[n])
                {
                    double k = Math.Min(1, q.T / .7), ly = .2 + .03 + Math.Sin(Math.PI * k) * .3, lz = .2 * (1 - Math.Sin(Math.PI * k) * .6);
                    var r = BerAt[n]; r[0] = q.X + sr * lz * sk; r[1] = q.Y + ly * sk; r[2] = q.Z + cr * lz * sk; r[3] = sk;
                }
            }
            A.RemoveAll(q => q.St == "gone");
            for (int i = 0; i < A.Count; i++) A[i].N = i;
            NDrawn = A.Count; Shown = true;
        }
    }
}
