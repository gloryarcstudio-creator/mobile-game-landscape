// The swans (step U176), the prototype's updateSwan85 in the meadow look. A pair flies in (4 s after the start, then 40 s after
// they leave; 15 s on when there is no pond) to the nearest small pond within 31 cells of the view's centre (one of the reeds'
// ponds, step U175: 4 cells or more, none in the fog), gliding down for 9 s from 14 cells away onto the cell nearest the pond's
// middle. Then they swim: the first (A) wanders from cell to cell of the pond, the second (B) follows its trail, and early in
// the summer (seasonPos() below 1.7) three grey cygnets follow too. Now and then (8 to 14 s after they come, then 7 to 15 s
// after each act) one of them upends to feed (3.6 s, a ripple) or the two face each other and bow their necks into a heart
// (5.5 s). When their pond is filled in (or bridged) they take off and fly away. The chronicle notes their coming (with a
// message, if near the view), the cygnets and the heart. Looks only: nothing is saved. (The prototype's late-autumn leaving
// and its winter absence do not come in the port's summer; its sounds are not ported.)
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Swan
    {
        public double X, Z, Ry, P;              // where, its turn, how far its neck is down (upending or bowing)
    }

    public sealed class Swans : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const string CHRON = "swan1", HEART = "swan2", YOUNG = "swan3";
        public const string ARRIVE_T = "На пруд прилетела пара лебедей", YOUNG_T = "У лебедей появились серые птенцы", HEART_T = "Лебеди сложили шеи сердечком";
        static readonly int[] DX = { 1, -1, 0, 0 }, DZ = { 0, 0, 1, -1 };   // DIRS
        public Func<double> Rand;               // Math.random
        public Func<double> Phase;              // summerPhase325(): seasonPos() is 1 + it in summer
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Action<double, double> Ripple;
        public bool ReducedMotion;              // reducedMotion: no bob, set flaps, no easing of the necks
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        // SN
        public string St = "off", Act = "";     // off, arrive, swim, leave; "", feed, heart
        public double T = 4, Cx, Cz, U, ActT, Next = 8;
        public int Cur = -1, Who, Cyg;
        public int[] Cells;                     // the pond's cells (its set below)
        public List<int> Path;                  // the cells to swim through (null before the first wander)
        public readonly Swan A = new Swan(), B = new Swan();
        public readonly List<double[]> Tr = new List<double[]>();   // A's trail, 90 points at most
        public double[] F0 = new double[3], F1 = new double[3];     // the flight's start and end
        public bool Said;
        public int Visits, Hearts, Feeds;       // snN, snHearts, snFeeds
        // drawn: as three.js's counts, they stay as they were on a frame that does not draw
        public int SwanN, CygN, FlyN;           // snM, snCM, snFM (and two wings each, snWM)
        public readonly double[][] SwanAt = { new double[6], new double[6] };   // x, y, z, turn, size, neck
        public readonly double[][] CygAt = { new double[6], new double[6], new double[6] };
        public readonly double[][] FlyAt = { new double[6], new double[6] };    // x, y, z, turn, pitch, flap
        readonly LandShape land; readonly Lands lands; readonly Reeds reeds;
        readonly HashSet<int> set = new HashSet<int>();

        public Swans(LandShape land, Lands lands, Reeds reeds, int seed = 176)
        {
            this.land = land; this.lands = lands; this.reeds = reeds;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        static double Sq(double v) => v * v;

        // nearCam(c)
        bool NearCam(int c) => Math.Sqrt(Sq(c % land.W + .5 - CamX()) + Sq(c / land.W + .5 - CamZ())) < 12 && CamDist() < 40;

        // snPond(): the nearest pond to the view's centre, its middle
        int Pond(out double bx, out double bz)
        {
            int best = -1; double bd = 31; bx = bz = 0;
            for (int k = 0; k < reeds.PondList.Count; k++)
            {
                var p = reeds.PondList[k];
                if (p.Length < 4) continue;
                bool fog = false;
                foreach (int c in p) if (lands.Hidden(c)) { fog = true; break; }
                if (fog) continue;
                double x = 0, z = 0;
                foreach (int c in p) { x += c % land.W + .5; z += c / land.W + .5; }
                x /= p.Length; z /= p.Length;
                double d = Math.Sqrt(Sq(x - CamX()) + Sq(z - CamZ()));
                if (d < bd) { bd = d; best = k; bx = x; bz = z; }
            }
            return best;
        }

        // snCellXY(c): a point in the cell, its own
        double[] CellXY(int c)
        {
            int i = c % land.W, j = c / land.W;
            return new[] { i + .5 + (TerraMath.Hash(i + 5, j) - .5) * .35, j + .5 + (TerraMath.Hash(j, i + 7) - .5) * .35 };
        }

        // brPath(a, b, set): the shortest way through the pond, without a, or null
        List<int> Way(int a, int b)
        {
            if (a == b) return new List<int> { b };
            var prev = new Dictionary<int, int> { [a] = -1 }; var q = new List<int> { a };
            for (int h = 0; h < q.Count; h++)
            {
                int c = q[h], i = c % land.W, j = c / land.W;
                for (int d = 0; d < 4; d++)
                {
                    int x = i + DX[d], y = j + DZ[d];
                    if (!land.Inb(x, y)) continue;
                    int n = land.Idx(x, y);
                    if (prev.ContainsKey(n) || !set.Contains(n)) continue;
                    prev[n] = c;
                    if (n == b)
                    {
                        var p = new List<int> { n }; int k = c;
                        while (k != a) { p.Add(k); k = prev[k]; }
                        p.Reverse(); return p;
                    }
                    q.Add(n);
                }
            }
            return null;
        }

        // snWander(), snStep(dt, sp): A on along its way, leaving a trail
        void Step(double dt, double sp)
        {
            if (Path == null || Path.Count == 0) { Path = Way(Cur, Cells[(int)Math.Floor(Rand() * Cells.Length)]) ?? new List<int>(); return; }
            int c = Path[0]; var q = CellXY(c);
            double dx = q[0] - A.X, dz = q[1] - A.Z, d = Math.Sqrt(dx * dx + dz * dz);
            if (d < .05) { Cur = c; Path.RemoveAt(0); return; }
            double st = Math.Min(d, sp * dt); A.X += dx / d * st; A.Z += dz / d * st;
            double da = Math.Atan2(dx, dz) - A.Ry; da = Math.Atan2(Math.Sin(da), Math.Cos(da)); A.Ry += da * Math.Min(1, dt * 2.5);
            var L = Tr.Count > 0 ? Tr[Tr.Count - 1] : null;
            if (L == null || Math.Sqrt(Sq(A.X - L[0]) + Sq(A.Z - L[1])) > .03) { Tr.Add(new[] { A.X, A.Z }); if (Tr.Count > 90) Tr.RemoveAt(0); }
        }

        // snTrail(back): a point back along A's trail and the way it heads there
        double[] Trail(int back)
        {
            int q = Tr.Count - 1 - back;
            if (q < 0) { double k = back * .035; return new[] { A.X - Math.Sin(A.Ry) * k, A.Z - Math.Cos(A.Ry) * k, A.Ry }; }
            var p = Tr[q]; var p2 = Tr[Math.Min(Tr.Count - 1, q + 3)];
            return new[] { p[0], p[1], Math.Sqrt(Sq(p2[0] - p[0]) + Sq(p2[1] - p[1])) > .005 ? Math.Atan2(p2[0] - p[0], p2[1] - p[1]) : A.Ry };
        }

        void Hide() { SwanN = CygN = FlyN = 0; }

        static void Put(double[] P, double x, double y, double z, double ry, double sc, double p)
        {
            P[0] = x + TerraMath.Wdx(x, z); P[1] = y; P[2] = z + TerraMath.Wdz(x, z); P[3] = ry; P[4] = sc; P[5] = p;
        }

        // snFlight(dt, t, dur): the pair in the air along F0 → F1 (gliding down when they come, climbing when they go); true there
        bool Flight(double dt, double t, double dur)
        {
            U = Math.Min(1, U + dt / dur);
            double u = U; bool arrive = St == "arrive";
            double e = arrive ? 1 - Math.Pow(1 - u, 1.6) : u * u, x = F0[0] + (F1[0] - F0[0]) * u, z = F0[2] + (F1[2] - F0[2]) * u, y = F0[1] + (F1[1] - F0[1]) * e, ry = Math.Atan2(F1[0] - F0[0], F1[2] - F0[2]);
            double pitch = arrive ? -.12 : .2, sx = Math.Cos(ry) * .5, sz = -Math.Sin(ry) * .5, bx = -Math.Sin(ry) * .5, bz = -Math.Cos(ry) * .5;
            var P = FlyAt[0];
            P[0] = x; P[1] = y; P[2] = z; P[3] = ry; P[4] = pitch; P[5] = ReducedMotion ? .2 : arrive && u > .86 ? .55 : Math.Sin(t * 9) * .55;
            P = FlyAt[1];
            P[0] = x + sx + bx; P[1] = y + .08; P[2] = z + sz + bz; P[3] = ry; P[4] = pitch; P[5] = ReducedMotion ? .2 : arrive && u > .86 ? .55 : Math.Sin(t * 9 + 1.2) * .55;
            FlyN = 2; SwanN = CygN = 0;
            if (U > .2 && U < .9 && Rand() < dt * .5 && Math.Sqrt(Sq(x - CamX()) + Sq(z - CamZ())) < 14) this.Beep(700, .18, .012, "triangle", 640);
            return u >= 1;
        }

        // updateSwan85(dt, t) with the water's level now (water.position.y)
        public void Update(double dt, double t, double wl)
        {
            if (St == "off")
            {
                Hide();
                if ((T -= dt) > 0) return;
                int pk = Pond(out double px, out double pz);
                if (pk < 0) { T = 15; return; }
                Cells = reeds.PondList[pk]; set.Clear(); foreach (int c in Cells) set.Add(c); Cx = px; Cz = pz;
                int c0 = Cells[0]; double bd = 1e9;
                foreach (int c in Cells) { double d = Math.Sqrt(Sq(c % land.W + .5 - px) + Sq(c / land.W + .5 - pz)); if (d < bd) { bd = d; c0 = c; } }
                Cur = c0; var q = CellXY(c0); double an = Rand() * 6.283;
                F0 = new[] { q[0] + Math.Sin(an) * 14, wl + 6.5, q[1] + Math.Cos(an) * 14 }; F1 = new[] { q[0], wl + .02, q[1] };
                U = 0; St = "arrive"; Tr.Clear(); Path = null; Visits++;
                Cyg = 0; Act = ""; A.P = B.P = 0; Next = 8 + Rand() * 6;
                return;
            }
            if (St == "arrive")
            {
                if (Flight(dt, t, 9))
                {
                    double ry = Math.Atan2(F1[0] - F0[0], F1[2] - F0[2]);
                    A.X = F1[0]; A.Z = F1[2]; A.Ry = ry; B.X = A.X - Math.Sin(ry) * .5; B.Z = A.Z - Math.Cos(ry) * .5; B.Ry = ry; St = "swim"; T = 0;
                    Ripple?.Invoke(A.X, A.Z); Ripple?.Invoke(B.X, B.Z);
                    if (NearCam(Cur)) { this.Beep(620, .2, .02, "triangle", 560); this.Beep(700, .2, .016, "triangle", 640, .25); }
                    if (!Said && NearCam(Cur)) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(ARRIVE_T, 3.4f); }
                }
                return;
            }
            if (St == "leave") { if (Flight(dt, t, 9)) { St = "off"; T = 40; Hide(); } return; }
            Swim(dt, t, wl);
        }

        Berths room;
        void Swim(double dt, double t, double wl)
        {
            if (!set.Contains(Cur) || land.Heights[Cur] > 1 || land.BridgeAt[Cur] != 0)
            {
                double an = A.Ry + (Rand() - .5) * 1.2;
                F0 = new[] { A.X, wl + .02, A.Z }; F1 = new[] { A.X + Math.Sin(an) * 16, wl + 7, A.Z + Math.Cos(an) * 16 }; U = 0; St = "leave"; Act = "";
                Ripple?.Invoke(A.X, A.Z);
                return;
            }
            double sp = 1 + (Phase != null ? Phase() : 0);
            int cy = sp >= .4 && sp < 1.7 ? 3 : 0;
            if (cy != 0 && Cyg == 0 && NearCam(Cur) && ChronOnce != null && ChronOnce(YOUNG)) Toast?.Invoke(YOUNG_T, 3.4f);
            Cyg = cy;
            if (Act != "") { ActT -= dt; if (ActT <= 0) { Act = ""; Next = 7 + Rand() * 8; } }
            else if ((Next -= dt) <= 0)
            {
                double r = Rand();
                if (r < .55) { Act = "feed"; ActT = 3.6; Who = Rand() < .5 ? 0 : 1; Feeds++; }
                else { Act = "heart"; ActT = 5.5; Hearts++; }
            }
            if (Act != "heart") Step(dt, .1);
            double[] bt;
            if (Act == "heart")
            {
                double dx = B.X - A.X, dz = B.Z - A.Z, d = Math.Sqrt(dx * dx + dz * dz), ta = Math.Atan2(dx, dz);
                if (d == 0) d = .01;
                double da = ta - A.Ry; da = Math.Atan2(Math.Sin(da), Math.Cos(da)); A.Ry += da * Math.Min(1, dt * 1.6);
                bt = new[] { A.X + dx / d * .46, A.Z + dz / d * .46, ta + Math.PI };
                if (ActT < 4.6 && ActT > 4.5 && NearCam(Cur)) { this.Beep(660, .3, .014, "sine", 700); this.Beep(560, .3, .012, "sine", 600, .2); }
                if (ActT < 4.2 && NearCam(Cur) && ChronOnce != null && ChronOnce(HEART)) Toast?.Invoke(HEART_T, 3.2f);
            }
            else { var q = Trail(16); bt = new[] { q[0] + Math.Cos(q[2]) * .1, q[1] - Math.Sin(q[2]) * .1, q[2] }; }
            {
                double dx = bt[0] - B.X, dz = bt[1] - B.Z, d = Math.Sqrt(dx * dx + dz * dz), st = Math.Min(d, .22 * dt);
                if (d > .001) { B.X += dx / d * st; B.Z += dz / d * st; }
                double da = bt[2] - B.Ry; da = Math.Atan2(Math.Sin(da), Math.Cos(da)); B.Ry += da * Math.Min(1, dt * 2.5);
            }
            double hp = Act == "heart" && ActT < 4.8 && ActT > .5 ? .32 : 0, fp = Act == "feed" && ActT < 3.2 && ActT > .4 ? 1.35 : 0;
            A.P += ((Who == 0 ? fp : 0) + hp - A.P) * Math.Min(1, dt * 4); B.P += ((Who == 1 ? fp : 0) + hp - B.P) * Math.Min(1, dt * 4);
            if (ReducedMotion) { A.P = (Who == 0 ? fp : 0) + hp; B.P = (Who == 1 ? fp : 0) + hp; }
            if (Act == "feed" && ActT < 3.15 && ActT > 3.1) { var o = Who != 0 ? B : A; Ripple?.Invoke(o.X, o.Z); }
            double bob = ReducedMotion ? 0 : Math.Sin(t * 1.3) * .006, y = wl - .045 + bob;
            room ??= new Berths(land, 5, .62, .24, true); double ax = A.X, az = A.Z, ex = B.X, ez = B.Z; room.At(0, ref ax, ref az, A.Ry); room.At(1, ref ex, ref ez, B.Ry, true, Act != "heart");   // step U889: each has its own water
            Put(SwanAt[0], ax, y - Math.Max(0, A.P - .4) * .05, az, A.Ry, 1.5, A.P);
            Put(SwanAt[1], ex, y - Math.Max(0, B.P - .4) * .05, ez, B.Ry, 1.5, B.P);
            SwanN = 2;
            for (int k = 0; k < Cyg; k++) { var q = Trail(27 + k * 9); double cx = q[0] + (k % 2 != 0 ? .08 : -.08), cz = q[1]; room.At(2 + k, ref cx, ref cz, q[2], true, true, .5); Put(CygAt[k], cx, y + .01, cz, q[2], .75, 0); }
            room.Part(dt);
            CygN = Cyg; FlyN = 0;
        }
    }
}
