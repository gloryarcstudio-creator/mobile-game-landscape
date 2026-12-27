// The black grouse lek (step U531), the prototype's updateGrouse132: in early spring (no seasons in the game: any time), by day (the
// evening under .4), not in rain, with the camera within 40, four black cocks and two grey hens fly in from the trees to a lawn
// within 9 of the view (40 s in, then 120 to 200 s after each lek; 25 s while there is no place). The lawn: a free level cell, not a
// path or the shore, with nobody within 3, its four neighbours on its level (trees there are fine), one of the three best, where
// nearness to the view counts and trees within 4 count for it (.8 each, up to six). The birds come from the side of the trees within
// 6. Cocks walk in display within .6 of the middle, bubble crouched with the neck forward, jump with a hiss, and two cocks closer
// than .38 may spar with alternating hops; hens walk round the edge and peck. After 70 to 110 s, or when a resident comes within 1.7,
// they all fly off (away from the nearest resident). The first lek near the view goes into the chronicle, with a message. Looks
// only: the sounds are not ported (their random draws are), nothing is saved. Everything is given as three.js matrices (16 numbers,
// column by column, prototype coordinates).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class GrouseBird
    {
        public bool M, Fl, Vis;
        public int K, Mate = -1;
        public string S = "in";
        public double X, Y, Z, Ry, P, Hop, U, D = 1, Tx, Ty, Tz, Fx, Fy, Fz;
    }

    public sealed class Grouse : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public const int NM = 4, NF = 2;            // TT_M, TT_F
        public const string CHRON = "tt1";         // «Весной на поляне у леса впервые токовали тетерева»
        public const string SAY = "На поляне токуют тетерева";
        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> RainK;                  // weather.k while it rains, else 0
        public Func<bool> Season;                   // early spring, not the sand or jungle look (null: yes)
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double, double, bool> Busy;     // another scene at (x, z) (the game only; the prototype has none)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // TT
        public string St = "off", Why = "";
        public int C = -1, N, J;
        public double Cool = 40, Cx, Cz, A, T, Dur = 80, Snd;
        public bool Said;
        public readonly List<GrouseBird> B = new List<GrouseBird>();
        // drawn: bird k's body BodyM[k] (cocks first, then hens) while BodyOn[k], its wings WingM[k] while WingOn[k]
        public readonly double[][] BodyM = new double[NM + NF][], WingM = new double[NM + NF][];
        public readonly bool[] BodyOn = new bool[NM + NF], WingOn = new bool[NM + NF];
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Folk folk;

        public Grouse(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 132)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.folk = folk;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NM + NF; k++) { BodyM[k] = new double[16]; WingM[k] = new double[16]; }
        }

        // ttOk()
        public bool Ok() => (Season == null || Season()) && (Eve != null ? Eve() : 0) < .4 && !((RainK != null ? RainK() : 0) > .3);

        Berths room;                                // step U889: the cocks go round each other
        bool NearCam(int c) => TerraMath.JsHypot(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;

        // ttFlat(c, h) (the seasonal piece by the hall, decC, is not ported)
        bool Flat(int c, int h) => !land.Warm(c) && land.Heights[c] == h && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && land.Rock[c] == 0
                                   && !lands.Hidden(c) && !sites.WaterAt(c) && !folk.IsShore(c);

        // ttSide(c, h)
        bool Side(int c, int h) => land.Heights[c] == h && land.Bld[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !lands.Hidden(c) && !sites.WaterAt(c);

        bool FolkWithin(double x, double z, double r)
        {
            foreach (var f in folk.People) if (TerraMath.JsHypot(f.X - x, f.Z - z) < r) return true;
            return false;
        }

        // ttSpot(b)
        void Spot(GrouseBird b)
        {
            double a = Rand() * 6.283, r = b.M ? .1 + Rand() * .5 : .62 + Rand() * .12;
            b.Tx = Cx + Math.Sin(a) * r; b.Tz = Cz + Math.Cos(a) * r;
        }

        // ttFly(b, x, y, z, d, s, w)
        static void Fly(GrouseBird b, double x, double y, double z, double d, string s, double w)
        {
            b.Fx = b.X; b.Fy = b.Y; b.Fz = b.Z; b.Tx = x; b.Ty = y; b.Tz = z; b.D = d; b.U = -w; b.S = s;
        }

        // ttStart()
        bool Start()
        {
            const int R = 9;
            var L = new List<KeyValuePair<double, int>>();
            int ti = (int)Math.Floor(CamX()), tj = (int)Math.Floor(CamZ());
            for (int j = tj - R; j <= tj + R; j++)
                for (int i = ti - R; i <= ti + R; i++)
                {
                    if (i < 1 || j < 1 || !land.Inb(i + 1, j + 1)) continue;
                    int c = land.Idx(i, j), h = land.Heights[c];
                    if (h < 2) continue;
                    if (!Flat(c, h) || land.Path[c] != 0) continue;
                    bool bad = false;
                    foreach (var d in DIRS) if (!Side(land.Idx(i + d[0], j + d[1]), h)) { bad = true; break; }
                    if (bad || FolkWithin(i + .5, j + .5, 3) || Busy != null && Busy(i + .5, j + .5)) continue;
                    int tr = 0;
                    for (int dj = -4; dj <= 4; dj++)
                        for (int di = -4; di <= 4; di++)
                            if (land.Inb(i + di, j + dj) && land.Obj[land.Idx(i + di, j + dj)] == Flora.T_TREE) tr++;
                    L.Add(new KeyValuePair<double, int>(TerraMath.JsHypot(i + .5 - CamX(), j + .5 - CamZ()) - Math.Min(tr, 6) * .8, c));
                }
            if (L.Count == 0) { Why = "no lawn"; return false; }
            // a stable sort, as the page's Array.sort
            var order = new int[L.Count];
            for (int k = 0; k < order.Length; k++) order[k] = k;
            Array.Sort(order, (p, q) => { int s = L[p].Key.CompareTo(L[q].Key); return s != 0 ? s : p.CompareTo(q); });
            int cc = L[order[(int)Math.Floor(Rand() * Math.Min(3, L.Count))]].Value, ci = cc % land.W, cj = cc / land.W;
            double fx = 0, fz = 0;
            for (int dj = -6; dj <= 6; dj++)
                for (int di = -6; di <= 6; di++)
                    if (land.Inb(ci + di, cj + dj) && land.Obj[land.Idx(ci + di, cj + dj)] == Flora.T_TREE) { fx += di; fz += dj; }
            double a = TerraMath.JsHypot(fx, fz) > .5 ? Math.Atan2(fx, fz) : Rand() * 6.283, gy = land.StandY(ci + .5, cj + .5);
            St = "lek"; C = cc; Cx = ci + .5; Cz = cj + .5; A = a; T = 0; Dur = 70 + Rand() * 40; Snd = 1; Why = "ok";
            B.Clear();
            for (int k = 0; k < NM + NF; k++)
            {
                bool m = k < NM;
                double aa = a + (Rand() - .5) * 1.2;
                var b = new GrouseBird { M = m, K = k, X = Cx + Math.Sin(aa) * 7, Z = Cz + Math.Cos(aa) * 7, Y = gy + 1.4 };
                Spot(b);
                double d = 2.6 + Rand() * 1.2, w = k * .3 + Rand() * .4;
                Fly(b, b.Tx, gy, b.Tz, d, "in", w);
                b.Ry = Math.Atan2(b.Tx - b.X, b.Tz - b.Z);
                B.Add(b);
            }
            return true;
        }

        // ttOut()
        void Out()
        {
            if (St != "lek") return;
            St = "out";
            Folk.Person f = null; double fd = 1e9;
            foreach (var p in folk.People) { double d = TerraMath.JsHypot(p.X - Cx, p.Z - Cz); if (d < fd) { fd = d; f = p; } }
            double a = f != null ? Math.Atan2(Cx - f.X, Cz - f.Z) : A;
            foreach (var b in B)
            {
                double aa = a + (Rand() - .5) * .9, d = 2.4 + Rand() * .6, w = Rand() * (f != null ? .3 : 1.2);
                Fly(b, b.X + Math.Sin(aa) * 7, b.Y + 1.6, b.Z + Math.Cos(aa) * 7, d, "out", w);
            }
            if (NearCam(C)) for (int q = 0; q < 4; q++) this.Beep(150 + Rand() * 40, .25, .006, "triangle", 90, q * .12 + Rand() * .1);   // the wing claps
        }

        // ttRival(b)
        GrouseBird Rival(GrouseBird b)
        {
            GrouseBird best = null; double bd = .38;
            foreach (var o in B)
                if (o != b && o.M && (o.S == "coo" || o.S == "walk"))
                {
                    double d = TerraMath.JsHypot(o.X - b.X, o.Z - b.Z);
                    if (d < bd) { bd = d; best = o; }
                }
            return best;
        }

        // three.js compose with the Euler (pitch, yaw, 0) in the order YXZ and the scale (sx, sy, sz)
        static void Compose(double[] m, double x, double y, double z, double yaw, double pitch, double sx, double sy, double sz)
        {
            double a = Math.Cos(pitch), b = Math.Sin(pitch), c = Math.Cos(yaw), d = Math.Sin(yaw);
            m[0] = c * sx; m[1] = 0; m[2] = -d * sx; m[3] = 0;
            m[4] = d * b * sy; m[5] = a * sy; m[6] = c * b * sy; m[7] = 0;
            m[8] = a * d * sz; m[9] = -b * sz; m[10] = a * c * sz; m[11] = 0;
            m[12] = x; m[13] = y; m[14] = z; m[15] = 1;
        }

        void Hide() { for (int k = 0; k < NM + NF; k++) BodyOn[k] = WingOn[k] = false; }

        // updateGrouse132(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                Hide();
                if (!Ok() || CamDist() > 40 || (Cool -= dt) > 0) return;
                Cool = Start() ? 120 + Rand() * 80 : 25;
                return;
            }
            T += dt;
            if (St == "lek" && (T > Dur || !Ok() || FolkWithin(Cx, Cz, 1.7))) Out();
            bool done = true;
            foreach (var b in B)
            {
                b.U += dt; b.Hop = 0; b.Fl = false;
                if (b.S == "in" || b.S == "out")
                {
                    if (b.U < 0) { if (b.S == "in") { b.Vis = false; done = false; continue; } }
                    else
                    {
                        double e = Math.Min(1, b.U / b.D), s3 = e * e * (3 - 2 * e);
                        b.Fl = e < 1;
                        b.X = b.Fx + (b.Tx - b.Fx) * s3; b.Z = b.Fz + (b.Tz - b.Fz) * s3; b.Y = b.Fy + (b.Ty - b.Fy) * s3 + Math.Sin(Math.PI * e) * .35;
                        b.Ry = Math.Atan2(b.Tx - b.Fx, b.Tz - b.Fz); b.P = b.S == "in" && e > .8 ? -.3 : 0;
                        if (e >= 1)
                        {
                            if (b.S == "in") { b.S = b.M ? "coo" : "peck"; b.U = 0; b.D = 1.5 + Rand() * 2; }
                            else { b.Vis = false; continue; }
                        }
                    }
                    b.Vis = true;
                    if (b.S == "out") done = false;
                    if (b.S == "in" || b.S == "out") continue;
                }
                done = false; b.Vis = true;
                if (b.S == "walk")
                {
                    double dx = b.Tx - b.X, dz = b.Tz - b.Z, d = TerraMath.JsHypot(dx, dz);
                    if (d < .02 || b.U > 6) { b.S = b.M ? "coo" : "peck"; b.U = 0; b.D = 2 + Rand() * 2.5; }
                    else { double sp = Math.Min(d, (b.M ? .36 : .16) * dt); b.X += dx / d * sp; b.Z += dz / d * sp; b.Ry = Math.Atan2(dx, dz); }
                    b.P = b.M ? .12 : .05; b.Hop = Math.Abs(Math.Sin(b.U * (b.M ? 14 : 9))) * .012;
                }
                else if (b.S == "coo")
                {
                    b.P = .38;
                    var o = Rival(b);
                    if (o != null)
                    {
                        double a = Math.Atan2(o.X - b.X, o.Z - b.Z), da = a - b.Ry;
                        da = Math.Atan2(Math.Sin(da), Math.Cos(da)); b.Ry += da * Math.Min(1, dt * 2);
                        if (b.U > .6 && Rand() < dt * .8)
                        {
                            b.S = o.S = "spar"; b.Mate = o.K; o.Mate = b.K; b.U = o.U = 0; b.D = o.D = 1.6 + Rand() * .8; N++;
                            continue;
                        }
                    }
                    if (b.U > b.D)
                    {
                        double r = Rand();
                        b.U = 0;
                        if (r < .5) { b.S = "walk"; Spot(b); }
                        else if (r < .75) { b.S = "jump"; b.D = .7; J++; if (NearCam(C)) this.Beep(1900, .24, .0016, "sawtooth", 900); }
                        else b.D = 1.5 + Rand() * 2;
                    }
                }
                else if (b.S == "jump")
                {
                    double e = Math.Min(1, b.U / b.D);
                    b.Hop = Math.Sin(Math.PI * e) * .24; b.P = -.2; b.Fl = true;
                    if (e >= 1) { b.S = "coo"; b.U = 0; b.D = 1.5 + Rand() * 2; }
                }
                else if (b.S == "spar")
                {
                    var o = b.Mate >= 0 && b.Mate < B.Count ? B[b.Mate] : null;
                    if (o != null && o.S == "spar")
                    {
                        double dx = o.X - b.X, dz = o.Z - b.Z, d = TerraMath.JsHypot(dx, dz);
                        if (d == 0) d = 1;
                        b.Ry = Math.Atan2(dx, dz);
                        if (d < .2) { b.X -= dx / d * (.2 - d) * .5; b.Z -= dz / d * (.2 - d) * .5; }
                    }
                    b.Hop = Math.Max(0, Math.Sin(b.U * 9 + (b.K % 2) * Math.PI)) * .09; b.P = .2; b.Fl = b.Hop > .03;
                    if (b.U > b.D || o == null || o.S != "spar")
                    {
                        b.S = "walk"; b.U = 0;
                        double a = o != null ? Math.Atan2(b.X - o.X, b.Z - o.Z) : Rand() * 6.283;
                        b.Tx = b.X + Math.Sin(a) * .4; b.Tz = b.Z + Math.Cos(a) * .4;
                        double d = TerraMath.JsHypot(b.Tx - Cx, b.Tz - Cz);
                        if (d > .6) { b.Tx = Cx + (b.Tx - Cx) * .6 / d; b.Tz = Cz + (b.Tz - Cz) * .6 / d; }
                    }
                }
                else if (b.S == "peck")
                {
                    b.P = .55 * Math.Max(0, Math.Sin(b.U * 7));
                    if (b.U > b.D) { b.S = "walk"; b.U = 0; Spot(b); }
                }
                b.Y = land.StandY(b.X, b.Z) + b.Hop;
            }
            if (St == "lek" && (Snd -= dt) <= 0)
            {
                Snd = .45 + Rand() * .6;
                if (NearCam(C) && B.Exists(b => b.S == "coo")) for (int q = 0; q < 4; q++) this.Beep(270 + Rand() * 70, .08, .0022, "sine", 240, q * .09);   // the bubbling
            }
            if (!Said && T > 5 && St == "lek" && NearCam(C))
            {
                Said = true;
                if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.2f);
            }
            if (St == "out" && done) { St = "off"; Cool = Math.Max(Cool, 150 + Rand() * 90); Hide(); return; }
            room ??= new Berths(land, NM + NF, .34, .16);   // step U889
            foreach (var b in B)
            {
                double sc = b.M ? 1 : .92;
                BodyOn[b.K] = b.Vis; WingOn[b.K] = b.Vis && b.Fl;
                if (!b.Vis) continue;
                double gx = b.X, gz = b.Z, gy = b.Y + room.At(b.K, ref gx, ref gz, b.Ry, b.S != "in" && b.S != "out", b.S == "walk"), x = gx + TerraMath.Wdx(gx, gz), z = gz + TerraMath.Wdz(gx, gz);
                Compose(BodyM[b.K], x, gy, z, b.Ry, b.P, sc, sc * (b.M && b.S == "coo" ? 1 + Math.Sin(t * 15 + b.K) * .035 : 1), sc);
                if (b.Fl) Compose(WingM[b.K], x, gy, z, b.Ry, b.P, sc * (.25 + .75 * Math.Abs(Math.Sin(t * 22 + b.K))), sc, sc);
            }
            room.Part(dt);
        }
    }
}
