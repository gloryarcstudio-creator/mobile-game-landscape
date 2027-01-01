// The boat station's rowing boats (step U99), the prototype's version 73: rw73, rwSpotsFind73, rwRoute73, rwWant73,
// rwOn73, rwBlk73, rwZone73, rwTurn73, rwInfo73 and updateRow73 without the drawing. Three boats moor alongside the
// jetty (where the water under them and in front of them is open) or on open water round the station, nearest the
// jetty first, every place found again every 2 s. By day (eve < .3, not in the rain, k > .35) one at a time backs out
// from the jetty and rows 4..12 cells out over open water to a spot away from the other boats, rests there 7..16 s
// with the oars still, and rows back; a boat coming in waits before the water in front of the jetty until it is free.
// At dusk they come home one after another. v540 is always summer, so the prototype's winter shed never applies.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Rowing : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public const int N = 3;   // RW73_N

        public sealed class Boat
        {
            public string St = "none";      // none, moor, out, idle, back
            public double X, Z, Rot, Wait;
            public List<double[]> Pts;      // the way it rows, cell centres (and the jetty's points)
            public int Pi;
            public bool Rev, App;           // backing out from the jetty; has taken the water in front of the jetty
            public double[] Tg;             // where it rows out to
            public double G, Rk;            // the boat and its rower fade in and out
            public double Ph, Sp, Ps, Rz = -.06, Lean;   // phases, the stroke, the oars' sweep and dip, the rower's lean
        }

        public sealed class Spot { public double X, Z, Ex, Ez, Rot; public bool InF; }   // inF: alongside the jetty

        public readonly Boat[] B = new Boat[N];
        public List<Spot> Spots = new List<Spot>();
        public double T, Gap, Splash;   // rwT73, rwGap73, rwSplash73
        public int Trips, Force = -1;   // rwTrips73; rwF73.force (−1 by the day, 0 never, 1 always)
        public Func<double> Rand, Eve;
        public Func<bool> Rain;         // weather.cur === 'rain' && weather.k > .35
        public Func<double, double, double, bool> NearBy;
        public Func<string, bool> ChronOnce;
        readonly LandShape land; readonly Construction sites;   // the lands' clouds come in through sites.Navigable
        readonly Random rnd = new Random(99);
        readonly int[] dist, prev;
        static readonly int[] DX = { 1, -1, 0, 0 }, DZ = { 0, 0, 1, -1 };   // DIRS

        public Rowing(LandShape land, Lands lands, Construction sites)
        {
            this.land = land; this.sites = sites;
            dist = new int[land.N]; prev = new int[land.N];
            for (int k = 0; k < N; k++) B[k] = new Boat { Ph = k * 2.1, Sp = k * 1.3 };
        }

        double R() => Rand != null ? Rand() : rnd.NextDouble();
        static double Hyp(double x, double z) => Math.Sqrt(x * x + z * z);
        int CellAt(double x, double z) => land.Idx(Math.Min(Math.Max((int)Math.Floor(x), 0), land.W - 1), Math.Min(Math.Max((int)Math.Floor(z), 0), land.H - 1));
        double[] C(int c) => new[] { c % land.W + .5, c / land.W + .5 };   // rwC73
        public Func<int, bool> Kept;    // step U1256: a cell where something lies at anchor; null on the page
        bool Nav(int c) => sites.Navigable(c) && (Kept == null || !Kept(c));                                // navigableCell119
        public static double Rot0(Building s) => double.IsNaN(s.Rot) ? 0 : s.Rot;   // S.rot || 0

        public Building Station() => sites.Of70("boats");
        public bool Want() => Force >= 0 ? Force > 0 : (Eve != null ? Eve() : 0) < .3 && !(Rain != null && Rain());
        public static bool On(Boat b) => b.St == "out" || b.St == "idle" || b.St == "back";

        // rwSpotsFind73(S): alongside the jetty first, then open water round the station, nearest the jetty's end first;
        // every boat must still have a way out past the boats moored on open water
        public List<Spot> FindSpots(Building s)
        {
            double r = Rot0(s), sn = Math.Sin(r), cs = Math.Cos(r), cx = s.I + 1, cz = s.J + 1;
            var res = new List<Spot>();
            foreach (double lx in new[] { .09, .91, -.33, 1.33 })
            {
                if (res.Count >= N) break;
                double x = cx + lx * cs + 1.45 * sn, z = cz - lx * sn + 1.45 * cs, ex = cx + lx * cs + 2.5 * sn, ez = cz - lx * sn + 2.5 * cs;
                int c = CellAt(x, z), e = CellAt(ex, ez);
                if (land.Heights[c] <= 1 && land.BridgeAt[c] == 0 && land.Bld[c] != 0 && Nav(e) && sites.OpenWater(e))
                    res.Add(new Spot { X = x, Z = z, Ex = ex, Ez = ez, Rot = r + Math.PI, InF = true });
            }
            if (res.Count < N)
            {
                double jx = cx + .5 * cs + 2.5 * sn, jz = cz - .5 * sn + 2.5 * cs;
                var ring = new List<int>();
                for (int j = s.J - 2; j <= s.J + 3; j++)
                    for (int i = s.I - 2; i <= s.I + 3; i++)
                    {
                        if (!land.Inb(i, j) || i >= s.I - 1 && i <= s.I + 2 && j >= s.J - 1 && j <= s.J + 2) continue;
                        int c = land.Idx(i, j);
                        if (Nav(c)) ring.Add(c);
                    }
                // a stable sort, as the prototype's
                var key = new double[ring.Count]; var ord = new int[ring.Count];
                for (int m = 0; m < ring.Count; m++) { key[m] = Hyp(ring[m] % land.W + .5 - jx, ring[m] / land.W + .5 - jz); ord[m] = m; }
                Array.Sort(ord, (a, b2) => key[a] != key[b2] ? key[a].CompareTo(key[b2]) : a.CompareTo(b2));
                foreach (int m in ord)
                {
                    if (res.Count >= N) break;
                    int c = ring[m];
                    double x = c % land.W + .5, z = c / land.W + .5;
                    bool close = false;
                    foreach (var o in res) if (Hyp(o.Ex - x, o.Ez - z) < .9) close = true;
                    if (close || !sites.OpenWater(c)) continue;
                    var rc = new List<int>(); foreach (var o in res) if (!o.InF) rc.Add(CellAt(o.X, o.Z)); rc.Add(c);
                    var exits = new List<int>(); foreach (var o in res) exits.Add(CellAt(o.Ex, o.Ez)); exits.Add(c);
                    bool stuck = false;
                    foreach (int f in exits) if (Route(f, -1, 12, new List<double[]>(), rc.FindAll(q => q != f)) == null) { stuck = true; break; }
                    if (stuck) continue;
                    res.Add(new Spot { X = x, Z = z, Ex = x, Ez = z, Rot = Math.Atan2(cx - x, cz - z), InF = false });
                }
            }
            return res;
        }

        // rwRoute73: breadth-first over open water, to goal when goal >= 0, else to a random cell 4..maxD steps away that
        // is not close to the other boats; the cells in block (boats moored on open water) are kept out of; null when none
        public List<int> Route(int start, int goal, int maxD, List<double[]> avoid, List<int> block)
        {
            for (int n = 0; n < dist.Length; n++) dist[n] = -1;
            var q = new List<int> { start }; var far = new List<int>();
            dist[start] = 0; prev[start] = -1;
            for (int h = 0; h < q.Count; h++)
            {
                int c = q[h], i = c % land.W, j = c / land.W;
                if (c == goal) break;
                if (dist[c] >= maxD) continue;
                if (goal < 0 && dist[c] >= 4) far.Add(c);
                for (int d = 0; d < 4; d++)
                {
                    int ni = i + DX[d], nj = j + DZ[d];
                    if (!land.Inb(ni, nj)) continue;
                    int nc = land.Idx(ni, nj);
                    if (dist[nc] >= 0 || !Nav(nc) || block != null && block.Contains(nc)) continue;
                    dist[nc] = dist[c] + 1; prev[nc] = c; q.Add(nc);
                }
            }
            int g = goal;
            if (g < 0)
            {
                var ok = far.FindAll(x => { foreach (var a in avoid) if (Hyp(x % land.W + .5 - a[0], x / land.W + .5 - a[1]) < 2.5) return false; return true; });
                var L = ok.Count > 0 ? ok : far;
                if (L.Count == 0) return null;
                g = L[(int)Math.Floor(R() * L.Count)];
            }
            if (dist[g] < 0) return null;
            var p = new List<int>();
            for (int x = g; x != start && x >= 0; x = prev[x]) p.Add(x);
            p.Reverse();
            return p;
        }

        // rwBlk73(k): where the other boats moor on open water
        List<int> Blk(int k)
        {
            var res = new List<int>();
            for (int m = 0; m < Spots.Count; m++) if (m != k && !Spots[m].InF) res.Add(CellAt(Spots[m].X, Spots[m].Z));
            return res;
        }

        // rwZone73(b): the water in front of the jetty is taken by another boat backing out from the jetty or rowing its first
        // leg, or by one coming in that has taken it
        bool Zone(Boat b)
        {
            for (int m = 0; m < N; m++)
            {
                var o = B[m];
                if (o != b && (o.St == "back" && o.App || o.St == "out" && o.Pts != null && o.Pi <= 1 && m < Spots.Count && Spots[m].InF)) return true;
            }
            return false;
        }

        // rwTurn73(b, a, k)
        static void Turn(Boat b, double a, double k)
        {
            double da = a - b.Rot;
            while (da > Math.PI) da -= 2 * Math.PI;
            while (da < -Math.PI) da += 2 * Math.PI;
            b.Rot += da * Math.Min(1, k);
        }

        // another boat rowing out or back near this boat's exit
        bool Busy(Boat b, Spot s)
        {
            foreach (var o in B) if (o != b && (o.St == "out" || o.St == "back") && Hyp(o.X - s.Ex, o.Z - s.Ez) < 2.2) return true;
            return false;
        }

        // a boat rowing out whose next points pass near q0
        bool Crossing(double[] q0)
        {
            foreach (var o in B)
            {
                if (o.St != "out" || o.Pts == null) continue;
                for (int m = Math.Max(0, o.Pi - 1); m < Math.Min(o.Pts.Count, o.Pi + 3); m++)
                    if (Hyp(o.Pts[m][0] - q0[0], o.Pts[m][1] - q0[1]) < .9) return true;
            }
            return false;
        }

        // rwInfo73: what the station's panel says about the boats
        public string Info()
        {
            int n = 0; foreach (var b in B) if (On(b)) n++;
            if (n > 0) return ". Сейчас на воде лодок: " + n;
            if (Spots.Count == 0 && T > 0) return ". У мостков нет открытой воды для лодок";
            bool day = (Eve != null ? Eve() : 0) < .3, rain = Rain != null && Rain();
            return ". Лодки ждут у мостков" + (Want() ? "" : day && rain ? ": в дождь на лодках не катаются" : ": на них катаются днём");
        }

        // updateRow73 without the drawing: returns the station when there is one
        public Building Update(double dt, double t)
        {
            var S = Station();
            bool want = Want();
            if (S == null) { Spots = new List<Spot>(); T = 0; }
            else if ((T -= dt) <= 0) { T = 2; Spots = FindSpots(S); }
            Gap -= dt; Splash -= dt;
            for (int k = 0; k < N; k++)
            {
                var b = B[k]; var s = k < Spots.Count ? Spots[k] : null;
                if (b.St != "none" && s == null) { b.St = "none"; b.Pts = null; b.Tg = null; }
                if (b.St != "back") b.App = false;
                if (b.St == "none")
                {
                    b.G = Math.Max(0, b.G - dt * 2); b.Rk = Math.Max(0, b.Rk - dt * 3);
                    if (b.G <= 0 && s != null) { b.St = "moor"; b.X = s.X; b.Z = s.Z; b.Rot = s.Rot; b.Wait = 3 + k * 5 + R() * 5; }
                    continue;
                }
                b.G = Math.Min(1, b.G + dt * 1.5);
                if (b.St == "moor")
                {
                    b.Rk = Math.Max(0, b.Rk - dt * 3);
                    if (Hyp(b.X - s.X, b.Z - s.Z) > .05) { b.St = "none"; continue; }   // its place moved: it fades out and comes back there
                    if (!s.InF && !Nav(CellAt(b.X, b.Z))) { T = 0; b.St = "none"; continue; }   // its mooring was filled or bridged
                    Turn(b, s.Rot, dt * 1.5);
                    // one boat leaves at a time, not while another rows near its exit or holds the water in front of the jetty,
                    // and its way out keeps clear of the boats coming in
                    if (want && Gap <= 0 && (b.Wait -= dt) <= 0 && !Busy(b, s) && !(s.InF && Zone(b)))
                    {
                        int ec = CellAt(s.Ex, s.Ez);
                        var av = new List<double[]>(); foreach (var o in B) if (o != b && o.Tg != null && On(o)) av.Add(o.Tg);
                        var bl = Blk(k);
                        var bk = new List<int>(bl); foreach (var o in B) if (o != b && (o.St == "back" || o.St == "idle")) bk.Add(CellAt(o.X, o.Z));
                        var way = Route(ec, -1, 12, av, bk) ?? Route(ec, -1, 12, av, bl) ?? Route(ec, -1, 12, av, null);
                        if (way != null && way.Count > 0)
                        {
                            b.Pts = new List<double[]> { new[] { s.Ex, s.Ez } }; foreach (int c in way) b.Pts.Add(C(c));
                            b.Pi = 0; b.Rev = s.InF; b.St = "out"; b.Tg = C(way[way.Count - 1]); Gap = 6; Trips++;
                            ChronOnce?.Invoke("row73");   // «С лодочной станции впервые отплыла лодка»
                        }
                        else b.Wait = 6;
                    }
                    continue;
                }
                b.Rk = Math.Min(1, b.Rk + dt * 2.5);
                if (b.St == "idle")
                {
                    if (!Nav(CellAt(b.X, b.Z))) { b.St = "none"; b.Pts = null; b.Tg = null; continue; }   // the water under it was filled or bridged
                    double ei = Math.Min(1, dt * 2);
                    b.Ps += (0 - b.Ps) * ei; b.Rz += (-.06 - b.Rz) * ei; b.Lean += (0 - b.Lean) * ei; b.Rot += Math.Sin(t * .35 + b.Ph) * dt * .12;
                    if (!want) b.Wait = Math.Min(b.Wait, 1 + k * 3);   // at dusk they come home one after another
                    if ((b.Wait -= dt) <= 0)
                    {
                        int fc = CellAt(b.X, b.Z), gc = CellAt(s.Ex, s.Ez);
                        var way = Route(fc, gc, 30, null, Blk(k)) ?? Route(fc, gc, 30, null, null);
                        if (way != null)
                        {
                            b.Pts = new List<double[]>(); foreach (int c in way) b.Pts.Add(C(c));
                            if (s.InF) { if (b.Pts.Count > 0) b.Pts.RemoveAt(b.Pts.Count - 1); b.Pts.Add(new[] { s.Ex, s.Ez }); }
                            b.Pts.Add(new[] { s.X, s.Z }); b.Pi = 0; b.Rev = false; b.St = "back"; b.Tg = null; b.App = false;
                        }
                        else { b.St = "none"; b.Pts = null; b.Tg = null; }
                    }
                    continue;
                }
                // rowing: the blades dip and pull on the drive and come back through the air, the rower leaning with the stroke;
                // backing out from the jetty, gliding in to it and in front of the jetty's end the oars are shipped
                double s0 = Math.Sin(b.Sp); b.Sp = (b.Sp + dt * 4.4) % (Math.PI * 2);
                double s1 = Math.Sin(b.Sp), pull = Math.Max(0, s1), e8 = Math.Min(1, dt * 8);
                bool ship = b.Rev || b.St == "back" && b.Pi >= b.Pts.Count - (s.InF ? 2 : 1);
                double jx = b.X - S.I - 1, jz = b.Z - S.J - 1, jr = Rot0(S), jlx = jx * Math.Cos(jr) - jz * Math.Sin(jr), jlz = jx * Math.Sin(jr) + jz * Math.Cos(jr);
                bool oin = ship || jlz < 2.8 && jlx > -.35 && jlx < 1.35;
                if (!oin && s0 <= 0 && s1 > 0 && Splash <= 0 && NearBy != null && NearBy(b.X, b.Z, 9)) { Splash = .4; this.Beep(300, .1, .004, "sine", 150); }   // a splash
                b.Ps += ((oin ? 1.6 : -.5 * Math.Cos(b.Sp)) - b.Ps) * e8; b.Rz += ((oin ? 0 : -.2 - .2 * s1) - b.Rz) * Math.Min(1, dt * 20); b.Lean += ((oin ? 0 : -.15 * Math.Cos(b.Sp)) - b.Lean) * e8;
                // a boat coming in to the jetty waits at a cell centre before the water in front of it until that water is free,
                // and gives way to a boat leaving along its way; then it takes that water and glides in
                bool hold = false;
                if (b.St == "back" && s.InF && !b.App)
                {
                    var q0 = b.Pts[b.Pi]; var w = b.Pi > 0 ? b.Pts[b.Pi - 1] : null;
                    if (w == null || b.X == w[0] && b.Z == w[1])
                    {
                        bool near = false; foreach (var o in Spots) if (o.InF && Hyp(o.Ex - q0[0], o.Ez - q0[1]) < 1.5) near = true;
                        if (near && Zone(b) || Crossing(q0)) hold = true; else if (near) b.App = true;
                    }
                }
                var pt = b.Pts[b.Pi]; bool last = b.Pi == b.Pts.Count - 1; int qc = CellAt(pt[0], pt[1]), cc = CellAt(b.X, b.Z);
                if (!(Nav(qc) || b.St == "back" && last && land.Heights[qc] <= 1 && land.BridgeAt[qc] == 0) || !(land.Bld[cc] != 0 || Nav(cc))) { b.St = "none"; b.Pts = null; b.Tg = null; continue; }   // the water was filled or bridged
                double dx = pt[0] - b.X, dz = pt[1] - b.Z, dd = Hyp(dx, dz), stp = hold ? 0 : (oin ? .3 : .22 + .4 * pull) * dt;
                if (dd <= stp)
                {
                    b.X = pt[0]; b.Z = pt[1]; b.Rev = false;
                    if (++b.Pi >= b.Pts.Count)
                    {
                        b.Pts = null;
                        if (b.St == "out") { b.St = "idle"; b.Wait = 7 + R() * 9; }
                        else { b.St = "moor"; b.Tg = null; b.Wait = 12 + R() * 16; }
                    }
                }
                else { b.X += dx / dd * stp; b.Z += dz / dd * stp; if (!b.Rev) Turn(b, Math.Atan2(dx, dz), dt * 2.2); }
            }
            return S;
        }
    }
}
