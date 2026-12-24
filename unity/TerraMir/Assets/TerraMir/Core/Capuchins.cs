// Capuchin monkeys in the trees of the Far land (step U277), the prototype's updateKpc398 (KPC, kpcFree, kpcBase, kpcLine, kpcSite,
// kpcLeap, kpcGround): while the Far land is open, before late evening (eve < .9), without rain over .3 and the camera under 34, the
// troop's grove within 14 of the view; it fades in and out. The grove (looked for every 3 s when there is none, or the view is 14
// away, and it has faded): a tree within 9 of the view with 5 or more such trees within 5 (the toucans' trees, 6 or more from the
// toucans' grove), and an anvil stone on a free meadow cell of the Far land 1.1–3.5 from it, with no tree or object within 1.1 and a
// clear walk from a tree within 3. Three monkeys (1.3 times their size) sit on the crowns, one to a tree, look about and chatter,
// and leap to a free tree 1.2–3.2 away within 5.5 of the middle. Every 18–30 s one whose tree is within 3.5 of the anvil climbs down
// (1.2 s), walks over on all fours (.5 a second), cracks three nuts with a stone (three blows each, shell bits fly, then it eats),
// walks back and climbs a free tree. A cut tree sends its monkey elsewhere. The chronicle and a message on the first nut near the
// view. Looks and sound only, nothing is saved.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Capuchins
    {
        public const string CHRON = "kpc398";       // «На Дальней земле обезьянка расколола орех камнем»
        public const string SEEN_T = "Капуцин колет орехи камнем";
        public const int N = 3, SHELLS = 8;
        public const double SZ = 1.3;               // their size (S)
        public static readonly string[] STATES = { "sit", "leap", "down", "walk", "crack", "back", "up", "gone" };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<int, bool> Taken = c => false;  // the tree of the sloth (SLV.c), the harpy (HPY.c) or the howlers (HWL.T)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public sealed class Monkey
        {
            public int N, Tree, Tc = -1, Nut; public string St = "sit";
            public double X, Y, Z, Ry, Look, Lt, T, Dur, Fx, Fy, Fz, Tx, Ty, Tz, Top, Ph, Chat, Bx, Bz;
        }
        public sealed class Shell { public double X, Y, Z, Vx, Vy, Vz, T; }

        // KPC
        public double K, Chk, Next = 12;
        public double[] C, Anv;                     // the grove's middle and the anvil [x, z], or null
        public int Sites, Leaps, Downs, Ups, Nuts, Bangs, Bad, Share, Gnd = -1;
        public string Why = "";
        public bool Said;
        public readonly List<Monkey> A = new List<Monkey>();
        public readonly List<Shell> Shells = new List<Shell>();
        // drawn while Shown, slots 0..NDrawn - 1 (YXZ, each [x, y, z, turn about y, then about x, size]): the body at BodyAt [..,
        // pitch], the head at HeadAt [.., nod]; the arms at ArmAt[2n] (left) and ArmAt[2n + 1] (right) [x, y, z, turn, swing about x,
        // splay about z, size]; with StoneOn the stone in its hand at StoneAt [x, y, z, turn, size]. A monkey that leaves for good keeps
        // its slot as it was. The anvil at AnvAt [x, y, z, turn, size]; with NutOn the nut at NutAt [x, y, z, size]; NShell shell bits
        // at ShellAt [x, y, z, turn, tumble about x, size]
        public bool Shown, NutOn; public int NDrawn, NShell;
        public readonly bool[] StoneOn = new bool[N];
        public readonly double[][] BodyAt = new double[N][], HeadAt = new double[N][], ArmAt = new double[2 * N][], StoneAt = new double[N][], ShellAt = new double[SHELLS][];
        public readonly double[] AnvAt = new double[5], NutAt = new double[4];
        readonly LandShape land; readonly Lands lands; readonly Bustards drf; readonly Toucans tcn;

        public Capuchins(LandShape land, Lands lands, Bustards drf, Toucans tcn, int seed = 398)
        {
            this.land = land; this.lands = lands; this.drf = drf; this.tcn = tcn;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { BodyAt[k] = new double[6]; HeadAt[k] = new double[6]; StoneAt[k] = new double[5]; }
            for (int k = 0; k < 2 * N; k++) ArmAt[k] = new double[7];
            for (int k = 0; k < SHELLS; k++) ShellAt[k] = new double[6];
        }

        public bool Ok() => lands.LandOpen(5) && Eve() < .9 && !(WetK() > .3) && CamDist() < 34;   // kpcOk

        // a tree a monkey sits on or leaps to (for the toucans' tcnFree)
        public bool Holds(int c) => A.Exists(q => q.Tree == c || q.Tc == c);
        bool ToucanHolds(int c) => tcn.A.Exists(q => q.Tree == c || q.Tc == c);

        // kpcFree(c)
        bool Free(int c) => land.Obj[c] == Flora.T_TREE && !lands.Hidden(c) && !(Taken != null && Taken(c)) && !Holds(c) && !ToucanHolds(c);

        // kpcBase(c, to): the foot of the tree's trunk, .22 toward a point
        double[] Base(int c, double tx, double tz)
        {
            var p = tcn.TopOf(c); double dx = tx - p[0], dz = tz - p[2], l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            return new[] { p[0] + dx / l * .22, p[2] + dz / l * .22 };
        }

        // kpcLine(x0, z0, x1, z1, skip): a clear walk over the meadow
        bool Line(double x0, double z0, double x1, double z1, int skip)
        {
            int n = (int)Math.Ceiling(TerraMath.JsHypot(x1 - x0, z1 - z0) / .2);
            for (int k = 1; k <= n; k++)
            {
                double x = x0 + (x1 - x0) * k / n, z = z0 + (z1 - z0) * k / n;
                int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
                if (!land.Inb(i, j)) return false;
                int c = land.Idx(i, j);
                if (c == skip) continue;
                if (!drf.Meadow(c)) return false;
            }
            return true;
        }

        sealed class Cand { public int C; public double Sc; }

        // kpcSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            int w = land.W;
            var L = tcn.Trees(CamX(), CamZ(), 9); var cand = new List<Cand>();
            foreach (int c in L)
            {
                int i = c % w, j = c / w;
                if (tcn.C != null && TerraMath.JsHypot(i + .5 - tcn.C[0], j + .5 - tcn.C[1]) < 6) continue;
                int n = L.Count(o => TerraMath.JsHypot(o % w - i, o / w - j) <= 5);
                if (n < 5) continue;
                bool on = false;
                var p = tcn.TopOf(c);
                if (Project != null) { var v = Project(p[0], p[1], p[2]); on = v[2] < 1 && Math.Abs(v[0]) < .8 && Math.Abs(v[1]) < .75; }
                cand.Add(new Cand { C = c, Sc = n * .4 - TerraMath.JsHypot(i + .5 - CamX(), j + .5 - CamZ()) * .4 + (on ? 4 : 0) + Rand() * .3 });
            }
            cand = cand.OrderByDescending(o => o.Sc).ToList();   // a stable sort, as V8's
            foreach (var cd in cand.Take(8))
            {
                int ci = cd.C % w, cj = cd.C / w;
                double[] mid = { ci + .5, cj + .5 };
                var T = tcn.Trees(mid[0], mid[1], 5).FindAll(c => !ToucanHolds(c));
                if (T.Count < 4) continue;
                double[] anv = null; double bs = -1e9;
                for (int j = cj - 4; j <= cj + 4; j++)
                    for (int i = ci - 4; i <= ci + 4; i++)
                    {
                        if (!land.Inb(i, j)) continue;
                        int c = land.Idx(i, j); double x = i + .5, z = j + .5, d = TerraMath.JsHypot(x - mid[0], z - mid[1]);
                        if (d < 1.1 || d > 3.5 || !drf.Meadow(c)) continue;
                        bool ok = true;
                        for (int b = j - 2; b <= j + 2 && ok; b++)
                            for (int a = i - 2; a <= i + 2; a++)
                            {
                                if (!land.Inb(a, b)) continue;
                                if (land.Obj[land.Idx(a, b)] != 0 && TerraMath.JsHypot(a + .5 - x, b + .5 - z) < 1.1) { ok = false; break; }
                            }
                        if (!ok) continue;
                        int near = T.Count(t => { var e = Base(t, x, z); return TerraMath.JsHypot(e[0] - x, e[1] - z) < 3 && Line(e[0], e[1], x, z, t); });
                        if (near == 0) continue;
                        double sc = near - Math.Abs(d - 2) + Rand() * .2;
                        if (sc > bs) { bs = sc; anv = new[] { x, z }; }
                    }
                if (anv == null) continue;
                C = mid; Anv = anv; K = 0; Sites++; Gnd = -1; Next = 8 + Rand() * 6; Shells.Clear(); A.Clear();
                var S = T.OrderBy(a => TerraMath.JsHypot(a % w + .5 - anv[0], a / w + .5 - anv[1])).ToList();   // stable, as V8's
                for (int n = 0; n < 3 && n < S.Count; n++)
                {
                    int c = S[n]; var p = tcn.TopOf(c);
                    A.Add(new Monkey { N = n, Tree = c, X = p[0], Y = p[1], Z = p[2], Ry = Rand() * 6.283, Dur = 2 + Rand() * 4, Ph = Rand() * 6.283, Chat = 3 + Rand() * 5 });
                }
                return true;
            }
            Why = cand.Count > 0 ? "noanvil" : "notrees";
            return false;
        }

        // kpcLeap(n): monkey n leaps to another tree
        public bool Leap(int n)
        {
            var q = n >= 0 && n < A.Count ? A[n] : null;
            if (q == null || q.St != "sit") return false;
            int w = land.W;
            var L = tcn.Trees(q.X, q.Z, 3.2).FindAll(c =>
            {
                int i = c % w, j = c / w; double dd = TerraMath.JsHypot(i + .5 - q.X, j + .5 - q.Z);
                return dd >= 1.2 && TerraMath.JsHypot(i + .5 - C[0], j + .5 - C[1]) <= 5.5 && Free(c);
            });
            if (L.Count == 0) return false;
            int to = L[(int)Math.Floor(Rand() * L.Count)]; var p = tcn.TopOf(to);
            q.St = "leap"; q.T = 0; q.Fx = q.X; q.Fy = q.Y; q.Fz = q.Z; q.Tc = to; q.Tx = p[0]; q.Ty = p[1]; q.Tz = p[2];
            q.Dur = .5 + TerraMath.JsHypot(p[0] - q.X, p[2] - q.Z) * .15; q.Top = Math.Max(q.Y, p[1]) + .9; q.Ry = Math.Atan2(p[0] - q.X, p[2] - q.Z); Leaps++;
            if (CamDist() < 26 && TerraMath.JsHypot(CamX() - q.X, CamZ() - q.Z) < 10) Tone?.Invoke(500, .12, .004, "sawtooth", 260, 0);
            return true;
        }

        // kpcGround(n): monkey n climbs down to crack nuts
        public bool Ground(int n)
        {
            var q = n >= 0 && n < A.Count ? A[n] : null;
            if (q == null || q.St != "sit" || Gnd >= 0) return false;
            var b = Base(q.Tree, Anv[0], Anv[1]);
            if (TerraMath.JsHypot(b[0] - Anv[0], b[1] - Anv[1]) > 3.5 || !Line(b[0], b[1], Anv[0], Anv[1], q.Tree)) return false;
            q.St = "down"; q.T = 0; q.Fy = q.Y; q.Bx = b[0]; q.Bz = b[1]; q.Ty = land.Underfoot(b[0], b[1]); q.Ry = Math.Atan2(q.X - b[0], q.Z - b[1]); Gnd = q.N; Downs++;
            return true;
        }

        // updateKpc398(dt, t)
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
            if (!(K > 0)) { if (NDrawn > 0) { Shown = false; NDrawn = 0; NShell = 0; NutOn = false; } return; }   // as the prototype: hidden only while a monkey is drawn
            double m = ReducedMotion ? 0 : 1, sk = SZ * K, ax = Anv[0], az = Anv[1];
            bool near = CamDist() < 30 && TerraMath.JsHypot(CamX() - C[0], CamZ() - C[1]) < 12;
            if (Gnd < 0 && (Next -= d) <= 0)
            {
                Next = 18 + Rand() * 12;
                var order = A.Select(o => o.N).ToList(); TerraMath.CoinSort(order, Rand);
                foreach (int n in order) if (Ground(n)) break;
            }
            bool nutOn = false;
            for (int u = 0; u < A.Count; u++)
            {
                var q = A[u];
                q.T += d;
                double pitch = 0, arm = -.25, look = q.Look, hp = 0; bool sw = false;
                if ((q.St == "sit" || q.St == "down") && (land.Obj[q.Tree] != Flora.T_TREE || lands.Hidden(q.Tree)))
                {
                    if (q.St == "down") q.T = Math.Max(q.T, 1.2);
                    else { q.St = "sit"; if (!Leap(q.N)) { q.St = "gone"; continue; } }
                }
                if (q.St == "sit")
                {
                    var p = tcn.TopOf(q.Tree); q.X = p[0]; q.Y = p[1]; q.Z = p[2];
                    if ((q.Lt -= d) <= 0) { q.Lt = .8 + Rand() * 1.5; q.Look = (Rand() - .5) * 2; if (Rand() < .3) q.Ry += (Rand() - .5) * 2; }
                    if ((q.Chat -= d) <= 0)
                    {
                        q.Chat = 5 + Rand() * 7;
                        if (near) for (int k = 0; k < 3; k++) Tone?.Invoke(1150 + k * 90, .05, .003, "square", 1350, k * .09);
                    }
                    arm = -.3 - .25 * Math.Max(0, Math.Sin(t * 2.3 + q.Ph)) * m;
                    if (q.T >= q.Dur) { q.T = 0; q.Dur = 2 + Rand() * 4; Leap(q.N); }
                }
                else if (q.St == "leap")
                {
                    double k = Math.Min(1, q.T / q.Dur), arc = 4 * k * (1 - k);
                    q.X = q.Fx + (q.Tx - q.Fx) * k; q.Z = q.Fz + (q.Tz - q.Fz) * k;
                    q.Y = q.Fy + (q.Ty - q.Fy) * k + (q.Top - Math.Max(q.Fy, q.Ty) + Math.Abs(q.Fy - q.Ty) * .5) * arc;
                    pitch = 1.25 - k * 1.1; arm = -2.4; hp = -pitch * .7; look = 0;
                    if (k >= 1) { q.St = "sit"; q.Tree = q.Tc; q.Tc = -1; q.T = 0; q.Dur = 2 + Rand() * 4; }
                }
                else if (q.St == "down" || q.St == "up")
                {
                    double k = Math.Min(1, q.T / 1.2), e = q.St == "down" ? k : 1 - k, top = tcn.TopOf(q.Tree)[1];
                    q.X = q.Bx; q.Z = q.Bz; q.Y = top + (q.Ty - top) * e; arm = -2.7 + .3 * Math.Sin(t * 14) * m; look = 0;
                    if (k >= 1)
                    {
                        if (q.St == "down")
                        {
                            q.St = "walk"; q.T = 0; q.Fx = q.X; q.Fz = q.Z;
                            q.Tx = ax + (q.X - ax) / TerraMath.JsHypot(q.X - ax, q.Z - az) * .42; q.Tz = az + (q.Z - az) / TerraMath.JsHypot(q.X - ax, q.Z - az) * .42;
                            q.Dur = Math.Max(.5, TerraMath.JsHypot(q.Tx - q.X, q.Tz - q.Z) / .5); q.Ry = Math.Atan2(q.Tx - q.X, q.Tz - q.Z);
                        }
                        else { q.St = "sit"; q.T = 0; q.Dur = 2 + Rand() * 3; Gnd = -1; Ups++; }
                    }
                }
                else if (q.St == "walk" || q.St == "back")
                {
                    double k = Math.Min(1, q.T / q.Dur);
                    q.X = q.Fx + (q.Tx - q.Fx) * k; q.Z = q.Fz + (q.Tz - q.Fz) * k; q.Y = land.Underfoot(q.X, q.Z);
                    pitch = .95; hp = -.8; arm = -.95 + Math.Sin(t * 10 + q.Ph) * .45 * m; sw = true; look = 0;
                    if (k >= 1)
                    {
                        if (q.St == "walk") { q.St = "crack"; q.T = 0; q.Nut = 0; q.Ry = Math.Atan2(ax - q.X, az - q.Z); }
                        else { q.St = "up"; q.T = 0; q.Ty = land.Underfoot(q.X, q.Z); q.Ry = Math.Atan2(tcn.TopOf(q.Tree)[0] - q.X, tcn.TopOf(q.Tree)[2] - q.Z); }
                    }
                }
                else if (q.St == "crack")
                {
                    q.Y = land.Underfoot(q.X, q.Z);
                    double v = q.T - q.Nut * 3.4; look = 0; hp = .25;
                    if (v < .4) arm = -.6;
                    else if (v < 2.2)
                    {
                        double b = (v - .4) / .6, f = b - Math.Floor(b);
                        arm = f < .55 ? -.6 - 1.9 * Math.Sin(Math.PI * f / .55 * .5) : -2.5 + 1.9 * Math.Min(1, (f - .55) / .12);
                        if (f >= .67 && f - d / .6 < .67) { Bangs++; if (near) Tone?.Invoke(170, .07, .012, "triangle", 90, 0); }
                    }
                    else if (v < 2.3)
                    {
                        arm = -.6;
                        if (v - d < 2.2)
                        {
                            Nuts++;
                            if (near) Tone?.Invoke(880, .05, .006, "square", 520, 0);
                            for (int s2 = 0; s2 < 4; s2++)
                            {
                                double a = Rand() * 6.283;
                                Shells.Add(new Shell { X = ax, Y = land.Underfoot(ax, az) + .14, Z = az, Vx = Math.Sin(a) * .6, Vy = .9 + Rand() * .6, Vz = Math.Cos(a) * .6 });
                            }
                            if (Shells.Count > SHELLS) Shells.RemoveRange(0, Shells.Count - SHELLS);
                            if (near && !Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        }
                    }
                    else arm = -1.6 + .5 * Math.Sin(t * 9) * m;
                    if (v < 2.2) nutOn = true;
                    if (q.T >= 3.4 * 3)
                    {
                        var me = q;
                        var T = tcn.Trees(ax, az, 3.5).FindAll(c => Free(c) || c == me.Tree).Select(c => new { c, b = Base(c, ax, az) })
                            .Where(o => Line(o.b[0], o.b[1], ax, az, o.c)).OrderBy(o => TerraMath.JsHypot(o.b[0] - me.X, o.b[1] - me.Z)).ToList();   // stable, as V8's
                        if (T.Count > 0)
                        {
                            var o = T[0];
                            q.Tree = o.c; q.St = "back"; q.T = 0; q.Fx = q.X; q.Fz = q.Z; q.Tx = o.b[0]; q.Tz = o.b[1]; q.Bx = o.b[0]; q.Bz = o.b[1];
                            q.Dur = Math.Max(.5, TerraMath.JsHypot(q.Tx - q.X, q.Tz - q.Z) / .5); q.Ry = Math.Atan2(q.Tx - q.X, q.Tz - q.Z);
                        }
                        else { q.T -= 3.4; q.Nut--; }
                    }
                    else if (q.T >= 3.4 * (q.Nut + 1)) q.Nut++;
                }
                if (q.St == "crack" || q.St == "walk" || q.St == "back")
                {
                    int c = Guide.CellAt(land, q.X, q.Z);
                    if (!(c == q.Tree || drf.Meadow(c))) Bad++;
                }
                if (q.St == "sit" && A.Exists(o => o != q && o.St == "sit" && o.Tree == q.Tree)) Share++;
                double cr = Math.Cos(q.Ry), sr = Math.Sin(q.Ry);
                int n = q.N;
                var bo = BodyAt[n]; bo[0] = q.X; bo[1] = q.Y; bo[2] = q.Z; bo[3] = q.Ry; bo[4] = pitch; bo[5] = sk;
                double ny = .27 * Math.Cos(pitch) - .02 * Math.Sin(pitch), nz = .27 * Math.Sin(pitch) + .02 * Math.Cos(pitch);
                var h = HeadAt[n]; h[0] = q.X + sr * nz * sk; h[1] = q.Y + ny * sk; h[2] = q.Z + cr * nz * sk; h[3] = q.Ry + look; h[4] = hp; h[5] = sk;
                for (int sd = -1; sd <= 1; sd += 2)
                {
                    double sy = .24 * Math.Cos(pitch) - .03 * Math.Sin(pitch), sz = .24 * Math.Sin(pitch) + .03 * Math.Cos(pitch);
                    double aw = sw ? (sd > 0 ? Math.Sin(t * 10 + q.Ph) : -Math.Sin(t * 10 + q.Ph)) * .45 * m : 0;
                    var g = ArmAt[n * 2 + (sd > 0 ? 1 : 0)];
                    g[0] = q.X + (sd * .075 * cr + sz * sr) * sk; g[1] = q.Y + sy * sk; g[2] = q.Z + (-sd * .075 * sr + sz * cr) * sk; g[3] = q.Ry; g[4] = sw ? -.95 + aw : arm; g[5] = sd * .12; g[6] = sk;
                    if (sd > 0)
                    {
                        StoneOn[n] = q.St == "crack" && q.T - q.Nut * 3.4 < 2.25;
                        if (StoneOn[n])
                        {
                            double hy = sy - .16 * Math.Cos(arm), hz = sz - .16 * Math.Sin(arm);
                            var st = StoneAt[n]; st[0] = q.X + sr * hz * sk; st[1] = q.Y + hy * sk; st[2] = q.Z + cr * hz * sk; st[3] = q.Ry; st[4] = sk;
                        }
                    }
                }
            }
            A.RemoveAll(q => q.St == "gone");
            for (int i = 0; i < A.Count; i++) { if (Gnd == A[i].N) Gnd = i; A[i].N = i; }
            if (Gnd >= A.Count) Gnd = -1;
            double ay = land.Underfoot(ax, az);
            AnvAt[0] = ax; AnvAt[1] = ay; AnvAt[2] = az; AnvAt[3] = .7; AnvAt[4] = K;
            NutOn = nutOn;
            if (nutOn) { NutAt[0] = ax; NutAt[1] = ay + .13; NutAt[2] = az; NutAt[3] = K; }
            Shells.RemoveAll(o => (o.T += d) >= .7);
            int ns = 0;
            foreach (var o in Shells)
            {
                o.X += o.Vx * d; o.Z += o.Vz * d; o.Vy -= 4 * d; o.Y += o.Vy * d;
                var r = ShellAt[ns++]; r[0] = o.X; r[1] = Math.Max(o.Y, land.Underfoot(o.X, o.Z) + .01); r[2] = o.Z; r[3] = o.T * 8; r[4] = o.T * 6; r[5] = 1.3 * K;
            }
            NShell = ns; NDrawn = A.Count; Shown = true;
        }
    }
}
