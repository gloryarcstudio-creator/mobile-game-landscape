// The travellers at the inn (step U93), the prototype's version 70: gst, innWant, gstNew, gstSeat70, pierCell70,
// gstLeave70, innDock70, step70, surf70, innSeen70 and updateInn70. When the trade ship docks, the travellers staying
// at the inn walk back to the pier (out through the yard, along the side lanes, to the gate and on), and two new ones
// come off the ship to the inn's gate, through the yard to the long table and sit down; between ships one comes out of
// the door now and then (25..45 s) while fewer than two stay. In the late evening (eve > .72) and in heavy rain they go
// indoors and fade at the door, and come out again (a chance of .4 a second) when it is over. In the evening the
// traveller at the first seat plays the fiddle (a tune every 9..15 s, told in the chronicle once). At most four.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Inn : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        // a step of a walker's queue: a map cell ({c}, which must still be open ground), or a point in the inn's own
        // coordinates ({l}: from its origin, unwarped)
        public sealed class Step
        {
            public int C = -1; public double LX, LZ;
            public bool L => C < 0;
            public override string ToString() => L ? "l" + Num(LX) + "," + Num(LZ) : "c" + C;
        }

        public sealed class Guest
        {
            public double X, Z, Wa = Math.PI, A = Math.PI, K, Sy, Ph, Delay;   // wa: the way it walks, a: the way it faces
            public List<Step> Q = new List<Step>();
            public string Next = "sit", St = "go";   // st: go, sit, in, out
            public int Seat, Col;
            public bool Lv, Arr;                      // lv: leaving for the pier; arr: came off the ship
        }

        public const int MAX = 4;                                                                   // GST_N
        public static readonly int[] COL = { 0x6a7a8c, 0x8a5a3a, 0x5a7a5a, 0x9a4a4a, 0x7a6a9a, 0x4a6a8a };   // GST_COL
        static readonly double[][] SEAT = { new[] { -.45, .64 }, new[] { .4, .64 } };               // SEAT70
        static readonly double[] DOOR = { 0, -.3 };                                                 // DOOR70
        public const double SPEED = .95;
        public static readonly double[] FIDDLE = { -.075, .36, .07 };   // the fiddle on the player: kid68(gstFidM, 0, base, [-.075,.36,.07], 1.1, .35)

        public readonly List<Guest> List = new List<Guest>();   // gst
        public string ShipSt = "away";                          // gstShip
        static readonly int[][] FIDDLE_TUNES = { new[] { 0, 2, 4, 2, 0, -3, 0, 2 }, new[] { 4, 5, 7, 5, 4, 2, 0, 2 }, new[] { 7, 4, 2, 4, 0, 2, -1, 0 } };

        void Fiddle(int[] tune)
        {
            for (int q = 0; q < tune.Length; q++)
            {
                double f = 587.33 * Math.Pow(2, tune[q] / 12.0), d = q * .21;
                this.Beep(f, .24, .006, "sawtooth", f * 1.003, d); this.Beep(f / 2, .26, .005, "triangle", f / 2, d);
            }
        }

        public double T = 3, TuneT = 5;                         // gstT, innTuneT
        public int K, Arrived, Tunes;                           // gstK, gstArr, innTunes
        public bool Play;                                       // innPlay
        public Func<double> Rand;                               // Math.random; a seeded one by default
        public Func<double> Eve;                                // eve
        public Func<bool> Rain;                                 // weather.cur === 'rain' && weather.k > .45
        public Func<double, double, double, bool> NearBy;       // nearBy58(x, z, r)
        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Folk folk; readonly TradeShip ship;
        readonly Random rnd = new Random(93);

        public Inn(LandShape land, Lands lands, Construction sites, Folk folk, TradeShip ship)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.folk = folk; this.ship = ship;
        }

        double R() => Rand != null ? Rand() : rnd.NextDouble();
        static string Num(double v) => v.ToString(System.Globalization.CultureInfo.InvariantCulture);

        // innWant(): indoors in the late evening and in heavy rain
        public bool Want() => (Eve != null ? Eve() : 0) > .72 || (Rain != null && Rain());

        // the travellers staying (info70's count)
        public int Guests() { int n = 0; foreach (var g in List) if (!g.Lv) n++; return n; }

        // bOf70('inn'): the finished inn, not under the clouds
        public Building B()
        {
            var b = sites.List.Find(x => x.T == "inn" && x.Done && !x.Ruin);
            return b != null && !lands.Hidden(land.Idx(b.I, b.J)) ? b : null;
        }

        static int Side(int s) => SEAT[s][0] < 0 ? -1 : 1;   // side70
        static List<Step> Ls(params double[][] ps) { var a = new List<Step>(); foreach (var p in ps) a.Add(new Step { LX = p[0], LZ = p[1] }); return a; }
        static double[] P(double x, double z) => new[] { x, z };
        static List<Step> ToDoor(int s) => Ls(P(SEAT[s][0], .42), P(0, .36), DOOR);                    // toDoor70
        static List<Step> FromDoor(int s) => Ls(DOOR, P(0, .36), P(SEAT[s][0], .42), SEAT[s]);         // fromDoor70
        static List<Step> Cs(List<int> cs) { var a = new List<Step>(); foreach (int c in cs) a.Add(new Step { C = c }); return a; }

        int CellAt(double x, double z) => land.Idx(Math.Max(0, Math.Min(land.W - 1, (int)Math.Floor(x))), Math.Max(0, Math.Min(land.H - 1, (int)Math.Floor(z))));

        // loc70(p, l): a point of the inn's own coordinates on the map
        static void Loc(double[] p, double lx, double lz, out double x, out double z) => TerraMath.Unwarp(p[0] + lx, p[2] + lz, out x, out z);

        double GateX(int c, Building s) => c % land.W + .5 - (s.I + 1);   // gateX70

        Guest New(double x, double z, int seat)   // gstNew
        {
            var g = new Guest { X = x, Z = z, Seat = seat, Col = K++ % COL.Length };
            g.Ph = R() * 6.283;
            List.Add(g);
            return g;
        }

        int FreeSeat()   // gstSeat70
        {
            for (int s = 0; s < 2; s++) if (!List.Exists(g => !g.Lv && g.Seat == s)) return s;
            return -1;
        }

        // pierCell70(): the open ground round the finished pier nearest the ship
        public int PierCell()
        {
            var b = sites.List.Find(x => x.T == "pier" && x.Done);
            if (b == null) return -1;
            int best = -1; double bd = 1e9;
            sites.Ring(b.T, b.I, b.J, c =>
            {
                if (folk.Walkable(c) && land.Bld[c] == 0 && !lands.Hidden(c))
                {
                    double dx = c % land.W + .5 - ship.X, dz = c / land.W + .5 - ship.Z, d = Math.Sqrt(dx * dx + dz * dz);
                    if (d < bd) { bd = d; best = c; }
                }
                return false;
            });
            return best;
        }

        // gstLeave70: a traveller leaves for the pier, from the table (or the door, or wherever it is walking) out through
        // the yard to the gate and on to the pier; in the yard it keeps to the side lanes and never crosses the table
        void Leave(Guest g, Building s, double[] p, int pc, List<int> gates)
        {
            g.Lv = true; g.Next = "out";
            int own = sites.List.IndexOf(s) + 1, cc = CellAt(g.X, g.Z);
            if (g.St == "in") { Loc(p, DOOR[0], DOOR[1], out g.X, out g.Z); g.K = 0; }
            else if (land.Bld[cc] != own)
            {
                var q = pc >= 0 ? folk.BfsPath(cc, x => x == pc) : null;
                if (q != null && q.Count <= 90) { g.Q = Cs(q); g.St = g.Q.Count > 0 ? "go" : "out"; }
                else { g.Q.Clear(); g.St = "out"; }
                return;
            }
            List<int> path = null; int gate = -1;
            if (pc >= 0)
                foreach (int c in gates)
                {
                    var q = c == pc ? new List<int>() : folk.BfsPath(c, x => x == pc);
                    if (q != null && q.Count <= 90 && (path == null || q.Count < path.Count)) { path = q; gate = c; }
                }
            int st = g.Seat, e = Side(st);
            double lx = g.X + TerraMath.Wdx(g.X, g.Z) - p[0], lz = g.Z + TerraMath.Wdz(g.X, g.Z) - p[2];
            int se = lx < 0 ? -1 : 1;
            if (path == null)
            {
                g.Q = g.St == "in" ? new List<Step>()
                    : g.St == "sit" ? Ls(P(SEAT[st][0], .42), P(0, .36), DOOR)
                    : lz > 1.45 ? Ls(P(se, 1.5), P(se, .42), P(0, .36), DOOR)
                    : Math.Abs(lx) >= .95 ? Ls(P(se, .42), P(0, .36), DOOR)
                    : lz < .3 ? Ls(DOOR)
                    : Ls(P(lx, .42), P(0, .36), DOOR);
                g.St = g.Q.Count > 0 ? "go" : "out";
                return;
            }
            var head = g.St == "in" ? Ls(DOOR, P(0, .36), P(e, .42), P(e, 1.5))
                     : g.St == "sit" ? Ls(P(SEAT[st][0], .42), P(e, .42), P(e, 1.5))
                     : lz > 1.45 ? new List<Step>()
                     : Math.Abs(lx) >= .95 ? Ls(P(se, 1.5))
                     : lz < .3 ? Ls(P(0, .36), P(se, .42), P(se, 1.5))
                     : Ls(P(lx, .42), P(se, .42), P(se, 1.5));
            head.AddRange(Ls(P(GateX(gate, s), 1.7)));
            head.Add(new Step { C = gate });
            head.AddRange(Cs(path));
            g.Q = head; g.St = "go";
        }

        // innDock70: the ship has docked: the travellers staying go back to the pier, and two new ones come off the ship
        void Dock(Building s, double[] p)
        {
            int pc = PierCell();
            var gates = sites.Gate(s.I, s.J, "inn").FindAll(c => sites.GateOk(c, s));
            foreach (var g in List) if (!g.Lv) Leave(g, s, p, pc, gates);
            if (pc < 0 || gates.Count == 0) return;
            var path = gates.Contains(pc) ? new List<int>() : folk.BfsPath(pc, c => gates.Contains(c));
            if (path == null || path.Count > 90) return;
            int gate = path.Count > 0 ? path[path.Count - 1] : pc;
            double ex = GateX(gate, s);
            for (int k = 0; k < 2 && List.Count < MAX; k++)
            {
                var g = New(pc % land.W + .5 + (k != 0 ? .16 : -.16), pc / land.W + .5, k);
                g.Arr = true; g.Delay = k * 1.4;
                var q = new List<Step> { new Step { C = pc } };
                q.AddRange(Cs(path));
                q.AddRange(Ls(P(ex, 1.7), P(Side(k), 1.5), P(Side(k), .42), P(SEAT[k][0], .42), SEAT[k]));
                g.Q = q;
            }
            T = 40;
        }

        // step70(w, p, sp, dt, own): one step along the queue; the distance moved, or −1 when the way is blocked
        double Walk(Guest w, double[] p, double sp, double dt, int own)
        {
            int cc = CellAt(w.X, w.Z);
            if (land.Bld[cc] != 0 && land.Bld[cc] != own) return -1;
            if (w.Q.Count == 0) return 0;
            var s = w.Q[0]; double tx, tz;
            if (!s.L)
            {
                int c = s.C;
                if (!folk.Walkable(c) || land.Bld[c] != 0 || lands.Hidden(c)) return -1;
                tx = c % land.W + .5; tz = c / land.W + .5;
                if (land.Path[c] != 0) sp *= 1.25;
            }
            else Loc(p, s.LX, s.LZ, out tx, out tz);
            double dx = tx - w.X, dz = tz - w.Z, d = Math.Sqrt(dx * dx + dz * dz), st = sp * dt;
            if (d > .001) w.Wa = Math.Atan2(dx, dz);
            if (d <= st) { w.X = tx; w.Z = tz; w.Q.RemoveAt(0); return d; }
            w.X += dx / d * st; w.Z += dz / d * st;
            return st;
        }

        // surf70(x, z, p, own, gal): the yard (and the gallery and its steps) inside the footprint, the land outside it
        public double Surf(double x, double z, double[] p, int own)
        {
            int c = CellAt(x, z);
            double y = land.StandY(x, z);
            if (land.Bld[c] != own) return y;
            double s = .02, lx = x + TerraMath.Wdx(x, z) - p[0], lz = z + TerraMath.Wdz(x, z) - p[2];
            if (Math.Abs(lx) < 1.5 && lz > -.42 && lz < .08) s = .18;
            else if (Math.Abs(lx) < .3 && lz >= .08 && lz < .28) s = .09;
            return Math.Max(y, p[1] + s);
        }

        static double Wrap(double a) { while (a > Math.PI) a -= 6.283; while (a < -Math.PI) a += 6.283; return a; }

        // innSeen70(): a traveller sitting at the table, to look at
        public bool Seen(out double x, out double y, out double z)
        {
            x = y = z = 0;
            var g = List.Find(q => q.St == "sit" && q.K > .9);
            var s = g != null ? B() : null;
            if (s == null) return false;
            var p = Evening.Origin(land, s.I, s.J);
            x = g.X + TerraMath.Wdx(g.X, g.Z); y = p[1] + .5; z = g.Z + TerraMath.Wdz(g.X, g.Z);
            return true;
        }

        // updateInn70(dt, t) without the drawing: the inn drawn this frame, or null
        public Building Update(double dt)
        {
            bool dock = ship != null && ship.St == "dock" && ShipSt != "dock";
            ShipSt = ship != null ? ship.St : "away";
            var s = B();
            if (s == null) { List.Clear(); T = 3; Play = false; return null; }
            var p = Evening.Origin(land, s.I, s.J);
            int own = sites.List.IndexOf(s) + 1;
            bool want = Want();
            if (dock) Dock(s, p);
            if (Guests() < 2 && (T -= dt) <= 0)
            {
                T = 25 + R() * 20;
                int seat = FreeSeat();
                if (seat >= 0)
                {
                    Loc(p, DOOR[0], DOOR[1], out double dx, out double dz);
                    var g = New(dx, dz, seat);
                    if (want) g.St = "in"; else g.Q = FromDoor(seat);
                }
            }
            foreach (var g in List)
            {
                if (g.Delay > 0) { g.Delay -= dt; g.K = Math.Min(1, g.K + dt * 2); continue; }
                if (g.St == "go")
                {
                    double r = Walk(g, p, SPEED, dt, own);
                    if (r < 0) { g.St = "out"; g.Lv = true; }
                    else if (g.Q.Count == 0)
                    {
                        if (g.Next == "sit")
                        {
                            if (want) { g.Q = ToDoor(g.Seat); g.Next = "in"; }
                            else
                            {
                                g.St = "sit";
                                if (g.Arr) { g.Arr = false; Arrived++; folk.ChronOnce("inn70"); }
                            }
                        }
                        else g.St = g.Next;
                    }
                }
                else if (g.St == "sit") { if (want) { g.Q = ToDoor(g.Seat); g.Next = "in"; g.St = "go"; } }
                else if (g.St == "in")
                {
                    if (!want && g.K <= 0 && R() < dt * .4) { Loc(p, DOOR[0], DOOR[1], out g.X, out g.Z); g.Q = FromDoor(g.Seat); g.Next = "sit"; g.St = "go"; }
                }
                if (g.St == "in" || g.St == "out") g.K = Math.Max(0, g.K - dt * 2.2); else g.K = Math.Min(1, g.K + dt * 2);
                g.A += Wrap((g.St == "sit" ? 0 : g.Wa) - g.A) * Math.Min(1, dt * 6);
                g.Sy += ((g.St == "sit" ? 1 : 0) - g.Sy) * Math.Min(1, dt * 7);
            }
            List.RemoveAll(g => g.St == "out" && g.K <= 0);
            // the evening fiddle: the traveller at the first seat plays a dance tune
            Play = (Eve != null ? Eve() : 0) > .3 && !want && List.Exists(g => g.St == "sit" && g.Seat == 0 && g.K > .9);
            if (Play && (TuneT -= dt) <= 0)
            {
                TuneT = 9 + R() * 6;
                if (NearBy != null && NearBy(s.I + 1, s.J + 1, 14)) { Tunes++; Fiddle(FIDDLE_TUNES[Tunes % 3]); folk.ChronOnce("fiddle70"); }
            }
            return s;
        }
    }
}
