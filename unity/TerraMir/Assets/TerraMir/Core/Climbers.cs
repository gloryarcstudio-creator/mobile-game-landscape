// Step U949: the climbers of the rocks, the page's updateClimbers (v66) that never came to this game (Core/Dweller). There one climber went up a wall and the partner held the rope below. Here two of them, roped
// together, go up a whole hill, ledge by ledge: one climbs with hands and feet on the rock, the other stands and gives out the rope; then the first takes the rope in from above and the second follows. At the top
// they put up a small flag, wave and look about, take it down again and climb back the same way; at the foot they change places. The way is found anew wherever the rock rises in ledges. The figures have two-part
// arms and legs: a hand or a foot stays where it holds until it is moved to the next hold. The models are this game's own.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Climbers : Dweller
    {
        public static readonly string[] MADE = { "own_clm_lead", "own_clm_mate", "own_clm_leadhead", "own_clm_matehead", "own_clm_uparm", "own_clm_forearm", "own_clm_hand", "own_clm_thigh", "own_clm_shin", "own_clm_boot", "own_clm_rope", "own_clm_flag" };
        // the joints over the feet as of any resident (Core/FigureShape), the parts of the limbs; how far apart the holds are; how fast they walk and climb
        public const double HIP = FigureShape.HIP_Y, NECK = .322, UPARM = .062, FOREARM = .062, THIGH = .046, SHIN = .046, ANKLE = .024, STRIDE = .20, STANCE = .60, WALK = .30, CLIMB = .125; public const int ROPE = 18, FEWEST = 3; const double STEP = STRIDE * STANCE / 2, SIDE = .105, FINE = .02;
        static readonly double[][] COATS = { new[] { .68, .110, .055 }, new[] { .040, .270, .290 } }, TROUSERS = { new[] { .105, .115, .150 }, new[] { .300, .215, .120 } }; static readonly double[] ORANGE = { .93, .33, .06 };
        public enum Does { Waits, Goes }
        public sealed class One { public int K; public Does Does; public double S, To, Side, A, Hard, Grip, Sink, Lean, Go, T, X, Y, Z; public bool Holds, Looks, Waves; public readonly double[] Hip = new double[16], Knot = new double[3], Arm = new double[6]; public bool Set; }
        public readonly List<One> Team = new List<One>(); public readonly List<double> Stops = new List<double>(); readonly Dictionary<int, List<int>> ways = new Dictionary<int, List<int>>();
        readonly List<double> wx = new List<double>(), wz = new List<double>(), wy = new List<double>(), along = new List<double>();                  // the way: places on the ground, and how long it is up to there, up the walls too
        public int At, Dir = 1, First, Tops, Walls; public double Pause, Flag; int part; double spot; public double Length => along.Count == 0 ? 0 : along[along.Count - 1]; double click;
        public readonly Part Leads, Mates, LeadHeads, MateHeads, UpArms, ForeArms, Hands, Thighs, Shins, Boots, Rope, Flags; readonly double[] link = new double[16], a3 = new double[3], b3 = new double[3], e3 = new double[3], p3 = new double[3], g3 = new double[3], low = new double[3], high = new double[3];

        public Climbers(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 950) : base(land, lands, sites, folk, seed, ROCK, 5, 9)
        {
            Leads = NewPart(MADE[0], 1, true); Mates = NewPart(MADE[1], 1, true); LeadHeads = NewPart(MADE[2], 1, true); MateHeads = NewPart(MADE[3], 1, true); UpArms = NewTinted(MADE[4], 4, true); ForeArms = NewTinted(MADE[5], 4, true); Hands = NewPart(MADE[6], 4, true); Thighs = NewTinted(MADE[7], 4, true); Shins = NewTinted(MADE[8], 4, true); Boots = NewPart(MADE[9], 4, true); Rope = NewPart(MADE[10], ROPE, true); Flags = NewPart(MADE[11], 1, true);
        }
        bool any; protected override bool Mine(int c) => any && land.Climate != null && land.Region[c] != BIRDS || High(c);       // a top is of the rocks, the way up to it may begin on other ground
        bool Walkable(int c) { any = true; bool r = Life(c); any = false; return r; }
        protected override void Gone() { Team.Clear(); Flag = 0; }

        // a home is a top of the rocks from which a way leads down over at least so many ledges
        protected override List<(double good, int cell)> Found()
        {
            ways.Clear(); var all = new List<(double good, int cell)>(); for (int c = 0; c < land.N; c++)
            {
                if (!Life(c) || land.Heights[c] < FEWEST + 2) continue; int i = c % land.W, j = c / land.W; bool top = true; for (int y = j - 1; y <= j + 1 && top; y++) for (int x = i - 1; x <= i + 1; x++) if (land.Inb(x, y) && land.Heights[land.Idx(x, y)] > land.Heights[c] && Walkable(land.Idx(x, y))) { top = false; break; }
                if (!top) continue; var way = Way(c); if (way == null) continue; ways[c] = way; int up = land.Heights[c] - land.Heights[way[0]]; all.Add((3 * up - .5 * way.Count + Sculpt.Dice(c, 950), c));
            }
            return all;
        }
        // the way up to a top, from its foot: down from the top cell by cell, never up again, over the fewest cells, and rather on the side that lies towards the player (+z)
        List<int> Way(int top)
        {
            var from = new Dictionary<int, int> { [top] = -1 }; var far = new Dictionary<int, int> { [top] = 0 }; var queue = new Queue<int>(); queue.Enqueue(top); int best = -1; double good = -1e9; while (queue.Count > 0)
            {
                int c = queue.Dequeue(), i = c % land.W, j = c / land.W, down = land.Heights[top] - land.Heights[c]; if (down >= FEWEST) { double v = 2 * down - .8 * (far[c] - down) + .5 * Sculpt.Dice(c, 951) + .7 * Math.Min(4, j - top / land.W); if (v > good) { good = v; best = c; } } if (far[c] >= 9) continue;
                for (int d = 0; d < 4; d++) { int x = i + (d == 0 ? 1 : d == 1 ? -1 : 0), y = j + (d == 2 ? 1 : d == 3 ? -1 : 0); if (!land.Inb(x, y)) continue; int o = land.Idx(x, y), s = land.Heights[c] - land.Heights[o]; if (from.ContainsKey(o) || s < 0 || s > 2 || !Walkable(o) || !Straight(i + .5, j + .5, x + .5, y + .5)) continue; from[o] = c; far[o] = far[c] + 1; queue.Enqueue(o); }
            }
            if (best < 0) return null; var way = new List<int>(); for (int c = best; c >= 0; c = from[c]) way.Add(c); return way;
        }
        // the ground they need: the cells of their ways and those round a top. The goats of the same rocks leave it to them
        readonly HashSet<int> theirs = new HashSet<int>(); bool settled;
        public override void Settle()
        {
            settled = true; base.Settle(); theirs.Clear(); foreach (int h in Homes) { theirs.UnionWith(ways[h]); int i = h % land.W, j = h / land.W; for (int d = 0; d < 4; d++) { int x = i + (d == 0 ? 1 : d == 1 ? -1 : 0), y = j + (d == 2 ? 1 : d == 3 ? -1 : 0); if (land.Inb(x, y)) theirs.Add(land.Idx(x, y)); } }
        }
        public bool Theirs(int c) { if (!settled) Settle(); return theirs.Contains(c); }
        public bool Close(double x, double z, double near) => Team.Exists(o => Hyp(o.X - x - TerraMath.Wdx(x, z), o.Z - z - TerraMath.Wdz(x, z)) < near);
        protected override bool Stands(int home) => ways.TryGetValue(home, out var way) && way.TrueForAll(Walkable);

        // the places along the way, its corners rounded, and the stops: before a wall and after it, one for both where the ledge is narrow
        void Lay()
        {
            wx.Clear(); wz.Clear(); wy.Clear(); along.Clear(); Stops.Clear(); var way = ways[Home]; var px = new List<double>(); var pz = new List<double>(); int n = way.Count; int[] at = way.ToArray();
            void Go(double x0, double z0, double x1, double z1) { int m = (int)Math.Round(Hyp(x1 - x0, z1 - z0) / FINE); for (int k = 0; k < m; k++) { px.Add(x0 + (x1 - x0) * k / m); pz.Add(z0 + (z1 - z0) * k / m); } }
            double X(int k) => at[k] % land.W + .5; double Z(int k) => at[k] / land.W + .5; double bx = X(0) - X(1), bz = Z(0) - Z(1); int behind = CellAt(X(0) + bx, Z(0) + bz); double run = Walkable(behind) && land.Heights[behind] == land.Heights[at[0]] ? .6 : .32;
            Go(X(0) + bx * run, Z(0) + bz * run, X(0), Z(0)); for (int k = 0; k + 1 < n; k++) Go(X(k), Z(k), X(k + 1), Z(k + 1)); Go(X(n - 1), Z(n - 1), X(n - 1) + (X(n - 1) - X(n - 2)) * .12, Z(n - 1) + (Z(n - 1) - Z(n - 2)) * .12); const int R = 11; for (int k = 0; k < px.Count; k++) { double x = 0, z = 0; int r = Math.Min(R, Math.Min(k, px.Count - 1 - k)); for (int q = -r; q <= r; q++) { x += px[k + q]; z += pz[k + q]; } wx.Add(x / (2 * r + 1)); wz.Add(z / (2 * r + 1)); }
            double sum = 0; for (int k = 0; k < wx.Count; k++) { wy.Add(land.StandY(wx[k], wz[k])); if (k > 0) sum += Math.Sqrt((wx[k] - wx[k - 1]) * (wx[k] - wx[k - 1]) + (wz[k] - wz[k - 1]) * (wz[k] - wz[k - 1]) + (wy[k] - wy[k - 1]) * (wy[k] - wy[k - 1])); along.Add(sum); }
            // the walls
            Walls = 0; double end = -1; Stops.Add(0); for (double s = 0; s < sum; s += .01) { if (Steep(s) < .5) continue; double a = s; while (s < sum && Steep(s) >= .3) s += .01; Walls++; double b = Math.Min(sum - .02, s + .10); a = Math.Max(.02, a - .06); if (end < 0) { Stops[0] = Math.Max(0, a - .02); } else if (a - end > .34) { Stops.Add(end); Stops.Add(a); } else Stops.Add(Math.Max(end, (a + end) / 2)); end = b; }
            if (end >= 0) Stops.Add(Math.Max(end, sum - .10));
            // the flag stands beside them, on the side where the ground is more level
            double Off(double side) => Math.Abs(Place(sum - .06, side, p3, out _, out _) - Level(sum - .10)); spot = Off(-.30) <= Off(.30) ? -.30 : .30;
        }
        // the place on the ground so far along the way and so far to its right, and which way it leads there
        double Place(double s, double side, double[] r, out double ax, out double az)
        {
            s = Math.Max(0, Math.Min(Length, s)); int k = along.BinarySearch(s); if (k < 0) k = ~k; k = Math.Max(1, Math.Min(along.Count - 1, k)); double q = (s - along[k - 1]) / Math.Max(1e-9, along[k] - along[k - 1]); int u = Math.Max(0, k - 6), v = Math.Min(along.Count - 1, k + 5); ax = wx[v] - wx[u]; az = wz[v] - wz[u]; double l = Math.Max(1e-9, Hyp(ax, az)); ax /= l; az /= l;
            double x = wx[k - 1] + (wx[k] - wx[k - 1]) * q + az * side, z = wz[k - 1] + (wz[k] - wz[k - 1]) * q - ax * side; r[0] = x + TerraMath.Wdx(x, z); r[1] = land.StandY(x, z); r[2] = z + TerraMath.Wdz(x, z); return r[1];
        }
        double Level(double s) { s = Math.Max(0, Math.Min(Length, s)); int k = along.BinarySearch(s); if (k < 0) k = ~k; k = Math.Max(1, Math.Min(along.Count - 1, k)); double q = (s - along[k - 1]) / Math.Max(1e-9, along[k] - along[k - 1]); return wy[k - 1] + (wy[k] - wy[k - 1]) * q; }
        // 0: they walk there, 1: they climb, with their hands on the rock before them
        public double Steep(double s) => Soft(.30, .60, (Level(s + .22) - Level(s - .02)) / .24);
        static double Soft(double a, double b, double x) { double t = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t); }

        public override void Update(double dt, double t)
        {
            Hide(); bool on = Here(dt, 20, 44, .75); Fade += ((on ? 1 : 0) - Fade) * Math.Min(1, dt * .8); if (Fade < .02) { if (!on && Team.Count > 0) Gone(); return; }
            if (Team.Count == 0) { if (!on || !ways.ContainsKey(Home)) return; Lay(); if (Stops.Count < 3) return; At = (int)(Rand() * (Stops.Count - 1)); Dir = 1; First = Rand() < .5 ? 0 : 1; part = 0; Pause = 1; Flag = 0; for (int k = 0; k < 2; k++) Team.Add(new One { K = k, S = Stops[At], To = Stops[At], Side = SIDE * (k == 0 ? -1 : 1) }); }
            Lead(dt); foreach (var o in Team) Go(o, dt); foreach (var o in Team) Draw(o, dt, t); Line(t); if (Flag > .01) { double y = Place(Length - .06, spot, p3, out double ax, out double az), q = Fade * Soft(0, 1, Flag); Flags.Put(M4.T(p3[0], y, p3[2]), M4.RY(Math.Atan2(ax, az) + 1.2 + .10 * Math.Sin(t * 2.3)), M4.S(q, q, q)); }
        }

        // whose turn it is: one goes and the other holds the rope, over level ground both go
        void Lead(double dt)
        {
            One f = Team[First], s = Team[1 - First]; if (Dir < 0) (f, s) = (s, f); bool top = At == Stops.Count - 1, foot = At == 0; f.Holds = s.Holds = f.Waves = s.Waves = false;
            if (part == 0)      // both are at a stop
            {
                if (top && Dir > 0) { Flag = Math.Min(1, Flag + dt * 1.4); f.Waves = Pause > 5 && Pause < 11; s.Waves = Pause > 2.5 && Pause < 8.5; } else if (top) Flag = Math.Max(0, Flag - dt * 1.6); f.Looks = s.Looks = top; if ((Pause -= dt) > 0) return;
                if (top && Dir > 0) { Dir = -1; Pause = 1.4; return; } if (foot && Dir < 0) { Dir = 1; First = 1 - First; Pause = 5 + Rand() * 4; return; }
                f.Looks = s.Looks = false; At += Dir; f.To = Stops[At]; f.Does = Does.Goes; part = Wall(Stops[At - Dir], Stops[At]) ? 1 : 2; return;
            }
            if (part == 1) { if (f.Does == Does.Goes) { s.Holds = true; return; } part = 3; Pause = .7; return; }
            if (part == 2) { if (s.Does != Does.Goes && s.To != Stops[At] && Math.Abs(f.S - s.S) > .30) { s.To = Stops[At]; s.Does = Does.Goes; } if (f.Does == Does.Goes || s.To != Stops[At] && Math.Abs(f.S - s.S) > .02) { if (f.Does != Does.Goes && s.To != Stops[At]) { s.To = Stops[At]; s.Does = Does.Goes; } return; } if (s.Does == Does.Goes) return; Arrived(f); return; }
            if (part == 3) { f.Holds = true; if ((Pause -= dt) > 0) return; s.To = Stops[At]; s.Does = Does.Goes; part = 4; return; }
            f.Holds = true; if (s.Does != Does.Goes) Arrived(f);
        }
        void Arrived(One f)
        {
            part = 0; bool top = At == Stops.Count - 1 && Dir > 0; Pause = top ? 13 : .8; if (!top) return; Tops++; Tell("climb1", "Скалолазы поднялись на вершину скалы"); if (NearBy(f.X, f.Z, 14)) { Beep(988, .20, .008, "triangle", 1320); Beep(1320, .24, .007, "triangle", 1568, .18); }
        }
        bool Wall(double a, double b) { if (a > b) (a, b) = (b, a); for (double s = a; s < b; s += .03) if (Steep(s) > .5) return true; return false; }

        void Go(One o, double dt)
        {
            double hard = Steep(o.S), on = 0; int way = o.To >= o.S ? 1 : -1; o.Hard += (Math.Max(hard, way < 0 && o.Does == Does.Goes ? Steep(o.S - .07) : 0) - o.Hard) * Math.Min(1, dt * 7); o.Grip += (Math.Max(o.Hard, Steep(o.S - .13)) - o.Grip) * Math.Min(1, dt * 7);     // the hands hold on until the feet are over the edge too
            Place(o.S, 0, p3, out double ax, out double az); double up = Math.Atan2(ax, az), want; var q = Team[1 - o.K];
            if (o.Does == Does.Goes) want = way > 0 || o.Hard > .4 ? up : up + Math.PI;
            else if (o.Holds) want = q.S >= o.S ? up + (q.S - o.S < .15 ? .5 * Math.Sign(q.Side - o.Side) : 0) : up + Math.PI; else if (o.Looks) want = up + Math.PI + .8 * Math.Sin(Pause * .55 + o.K * 1.7); else want = up + (Dir > 0 ? 0 : Math.PI);
            if (!o.Set) o.A = want; double da = Swing(want - o.A); o.A += da * Math.Min(1, dt * (o.Hard > .4 ? 5 : 4));
            if (o.Does == Does.Goes) { double left = Math.Abs(o.To - o.S), pace = WALK + (CLIMB - WALK) * Soft(.2, .7, o.Hard); if (o.Hard > .5) pace *= 1 + .55 * Math.Cos(4 * Math.PI * o.S / STRIDE); on = Math.Min(left, pace * dt * Math.Max(0, Math.Min(1, 1.5 - 1.3 * Math.Abs(da)))); Place(o.S, o.Side, p3, out _, out _); double ox = p3[0], oy = p3[1], oz = p3[2]; Place(o.S + way * on, o.Side, p3, out _, out _); double far = Math.Sqrt((p3[0] - ox) * (p3[0] - ox) + (p3[1] - oy) * (p3[1] - oy) + (p3[2] - oz) * (p3[2] - oz)); if (far > 1.35 * on) on *= 1.35 * on / far;     // the one on the outside of a bend is not whirled round it
                o.S += way * on; if (left <= on + 1e-6) { o.S = o.To; o.Does = Does.Waits; } }
            o.Go += ((on > 0 ? 1 : 0) - o.Go) * Math.Min(1, dt * 6); if (o.Holds && q.Go > .3 && (click -= dt) <= 0) { click = 1.6 + Rand() * 1.4; if (NearBy(o.X, o.Z, 9)) Beep(1900, .025, .006, "square", 1500); }
        }

        // where the joint is between two places when the parts are so long and it bends that way; what cannot be reached is drawn nearer
        public static void Bend(double[] a, double[] b, double l1, double l2, double px, double py, double pz, double[] e)
        {
            double dx = b[0] - a[0], dy = b[1] - a[1], dz = b[2] - a[2], d = Math.Sqrt(dx * dx + dy * dy + dz * dz), most = (l1 + l2) * .999; if (d < 1e-9) { dy = -1; d = 1; } dx /= d; dy /= d; dz /= d; if (d > most) { d = most; b[0] = a[0] + dx * d; b[1] = a[1] + dy * d; b[2] = a[2] + dz * d; }
            double m = (l1 * l1 - l2 * l2 + d * d) / (2 * d), h = Math.Sqrt(Math.Max(0, l1 * l1 - m * m)), on = px * dx + py * dy + pz * dz; px -= dx * on; py -= dy * on; pz -= dz * on; double l = Math.Sqrt(px * px + py * py + pz * pz); if (l < 1e-9) { px = dz; py = 0; pz = -dx; l = Math.Max(1e-9, Math.Sqrt(px * px + pz * pz)); }
            e[0] = a[0] + dx * m + px / l * h; e[1] = a[1] + dy * m + py / l * h; e[2] = a[2] + dz * m + pz / l * h;
        }
        static void Tread(double c, out double z, out double up) { c -= Math.Floor(c); if (c < STANCE) { z = STEP * (1 - 2 * c / STANCE); up = 0; return; } double u = (c - STANCE) / (1 - STANCE); z = STEP * (2 * u * u * (3 - 2 * u) - 1); up = Math.Sin(Math.PI * u); }
        static void On(double[] m, double x, double y, double z, double[] r) { for (int i = 0; i < 3; i++) r[i] = m[i] * x + m[4 + i] * y + m[8 + i] * z + m[12 + i]; }
        void Bone(Part part, double[] tint, double[] a, double[] b, double length, double size) { M4.Stick(a[0], a[1], a[2], b[0], b[1], b[2], 0, link); M4.Scaled(link, size, 1 / length, size, (tint == null ? part : part.In(tint)).Next()); }

        void Draw(One o, double dt, double t)
        {
            double size = Fade, hard = o.Hard, sn = Math.Sin(o.A), cs = Math.Cos(o.A), beat = o.S / STRIDE; var q = Team[1 - o.K]; double y = Place(o.S, o.Side, g3, out double ax, out double az); o.X = g3[0]; o.Z = g3[2]; bool holds = o.Holds, pulls = holds && q.Go > .2;
            // where the ledge falls to one side it stands as low as the lower foot asks, the other knee bent
            double sink = 0; for (int l = -1; l < 2; l += 2) sink = Math.Min(sink, Math.Max(-.05, Place(o.S, o.Side + l * FigureShape.HIP_X * size, b3, out _, out _) + .004 - y) * (1 - hard)); o.Sink = o.Set ? o.Sink + (sink - o.Sink) * Math.Min(1, dt * 6) : sink; y += o.Sink;
            // the body: a little back from the wall and leaning to it, the knees bent
            double lean = .40 * hard + .62 * Math.Max(0, o.Grip - hard) + (holds ? -.10 : 0) + .05 * o.Go * (1 - hard); o.Lean = o.Set ? o.Lean + (lean - o.Lean) * Math.Min(1, dt * 6) : lean; double seat = HIP - .004 - .012 * hard - .004 * o.Go - (holds ? .006 : 0) + .003 * Math.Abs(Math.Sin(2 * Math.PI * beat)) * o.Go; y = o.Set ? o.Y + (y - o.Y) * Math.Min(1, dt * 14) : y; o.Y = y; o.Set = true;
            M4.Yxz(g3[0] - ax * .030 * hard, y + seat * size, g3[2] - az * .030 * hard, o.Lean, o.A, .05 * hard * Math.Sin(2 * Math.PI * beat), size, o.Hip); Array.Copy(o.Hip, (o.K == 0 ? Leads : Mates).Next(), 16); On(o.Hip, 0, .034, .070, o.Knot); land.Around.Tell(this, g3[0], y, g3[2], sn, cs, .05 * size, .16 * size, true);
            // the head: to the other one up there or down here
            double look = holds || o.Does == Does.Waits && !o.Looks ? Math.Max(-.62, Math.Min(.42, -Math.Atan2(q.Y - o.Y, Math.Max(.12, Hyp(q.X - o.X, q.Z - o.Z))))) : hard > .5 ? -.38 : 0, turn = o.Waves || o.Looks ? .35 * Math.Sin(t * .9 + o.K * 2) : 0; o.T += (look - o.T) * Math.Min(1, dt * 4); (o.K == 0 ? LeadHeads : MateHeads).Put(o.Hip, M4.T(0, NECK - HIP, 0), M4.RX(-o.Lean * .8), M4.RY(turn), M4.RX(o.T));
            for (int l = 0; l < 2; l++)
            {
                // a foot: where it stands on the way, or is on its way to the next hold
                double s = l == 0 ? -1 : 1; Tread(beat + l * .5, out double fz, out double lift); double go = Math.Max(o.Go, hard) * size; int facing = cs * az + sn * ax >= 0 ? 1 : -1; double side = o.Side + facing * s * (FigureShape.HIP_X + .012 * hard) * size; Place(o.S + fz * go, side, b3, out double fx, out double fzz); double slope = Math.Atan2(Level(o.S + fz * go + .05) - Level(o.S + fz * go - .03), .07);
                b3[1] += (ANKLE + .026 * lift * go) * size; b3[0] -= ax * .020 * lift * hard * size; b3[2] -= az * .020 * lift * hard * size;
                On(o.Hip, FigureShape.HIP_X * s, 0, 0, a3); Bend(a3, b3, THIGH * size, SHIN * size, sn * .9 + cs * s * .45 * (.25 + hard), .2, cs * .9 - sn * s * .45 * (.25 + hard), e3); Bone(Thighs, TROUSERS[o.K], a3, e3, THIGH, size); Bone(Shins, TROUSERS[o.K], e3, b3, SHIN, size); M4.Yxz(b3[0], b3[1], b3[2], facing * -Math.Max(-.5, Math.Min(.75, slope * (hard > .5 ? .55 : 1))) + .35 * lift * go * (1 - hard), o.A + s * .12, 0, size, Boots.Next());
                // a hand: on the rock, at the rope, waving or at its side
                double hx = .014 * s, hy = -.112, hz = .016 + .045 * Math.Sin(2 * Math.PI * (beat + l * .5)) * o.Go * -1; if (holds) { double c = 2 * Math.PI * (t * .62 + l * .5) * (pulls ? 1 : 0) + (pulls ? 0 : l * 2.2); hx = -.044 * s; hy = -.074 + .034 * Math.Cos(c); hz = .078 + .030 * Math.Sin(c); } else if (o.Waves && l == 1) { hx = .034 + .034 * Math.Sin(t * 8.5); hy = .114; hz = .012; }
                int at = l * 3; o.Arm[at] += (hx - o.Arm[at]) * Math.Min(1, dt * 9); o.Arm[at + 1] += (hy - o.Arm[at + 1]) * Math.Min(1, dt * 9); o.Arm[at + 2] += (hz - o.Arm[at + 2]) * Math.Min(1, dt * 9); double up = FigureShape.ARM_Y - HIP; On(o.Hip, FigureShape.ARM_X * s + o.Arm[at], up + o.Arm[at + 1], o.Arm[at + 2], b3);
                if (o.Grip > .01) { Tread(beat + .5 + l * .5, out double gz, out double off); double hold = .008 * (Sculpt.Dice(Math.Floor(beat + .5 + l * .5), 953 + l) - .5) * 6; 
                    // no further than the arm is long: over an edge the hold is nearer
                    On(o.Hip, FigureShape.ARM_X * s, up, 0, a3); double least = .10, best = .275 + gz, reach = (UPARM + FOREARM) * .985 * size; for (int n = 0; n < 7; n++) { double to = n == 0 ? best : (least + best) / 2; Place(o.S + to, o.Side + facing * s * (.066 + hold * .5), low, out _, out _); low[1] += (.010 + .014 * off) * size; low[0] -= ax * (.004 + .030 * off) * size; low[2] -= az * (.004 + .030 * off) * size; double dx = low[0] - a3[0], dy = low[1] - a3[1], dz = low[2] - a3[2]; if (dx * dx + dy * dy + dz * dz <= reach * reach) { if (n == 0) break; least = to; } else best = to; }
                    double h = Soft(.15, .60, o.Grip); for (int i = 0; i < 3; i++) b3[i] += (low[i] - b3[i]) * h; }
                On(o.Hip, FigureShape.ARM_X * s, up, 0, a3); Bend(a3, b3, UPARM * size, FOREARM * size, cs * s * .8 - sn * .5, -.8, -sn * s * .8 - cs * .5, e3); Bone(UpArms, COATS[o.K], a3, e3, UPARM, size); Bone(ForeArms, COATS[o.K], e3, b3, FOREARM, size); M4.Stick(e3[0], e3[1], e3[2], b3[0], b3[1], b3[2], 0, link); var hand = M4.Scaled(link, size, 1 / FOREARM, size, Hands.Next()); hand[12] = b3[0]; hand[13] = b3[1]; hand[14] = b3[2];
            }
        }
        // the rope from one to the other: straight where it is held, else hanging, and over the edges of the ledges
        void Line(double t)
        {
            One a = Team[0], b = Team[1]; if (a.S > b.S) (a, b) = (b, a); bool tight = a.Holds || b.Holds; double far = b.S - a.S, sag = far < .25 ? .055 : tight ? .012 + .02 * far : .05; for (int i = 0; i < 3; i++) high[i] = a.Knot[i]; for (int k = 1; k <= ROPE; k++)
            {
                double u = k / (double)ROPE, near = Math.Min(1, 6 * u * (1 - u)); if (k == ROPE) for (int i = 0; i < 3; i++) low[i] = b.Knot[i];
                else { double ground = Place(a.S + far * u, a.Side + (b.Side - a.Side) * u, p3, out _, out _); for (int i = 0; i < 3; i++) low[i] = a.Knot[i] + (b.Knot[i] - a.Knot[i]) * u; if (far > .25) { low[0] += (p3[0] - low[0]) * near; low[2] += (p3[2] - low[2]) * near; } low[1] = Math.Max(low[1] - sag * 4 * u * (1 - u), ground + .010); }
                M4.Stick(high[0], high[1], high[2], low[0], low[1], low[2], 0, link); M4.Scaled(link, Math.Min(1, Fade), 1, Math.Min(1, Fade), Rope.Next()); for (int i = 0; i < 3; i++) high[i] = low[i];
            }
        }
    }

    public static partial class Herds
    {
        static readonly double[] CLMSTEEL = { .56, .58, .60 }, CLMSLING = { .93, .62, .08 };
        static double[] CLMHIP => C(0, -FigureShape.HIP_Y, 0); static double[] CLMNECK => C(0, -Climbers.NECK, 0);
        static void Lowered(Sculpt m, int from, double by) { for (int k = from; k < m.Count; k++) m.Pos[k * 3 + 1] -= by; }
        // the harness: a belt with loops for the legs, and what hangs from it
        static void ClimbingBelt(Sculpt m, double[] c)
        {
            var g = new Cut { Rows = SHIRT }; int from = m.Count; double[][] Ring(double y, double off) { var p = new double[21][]; for (int k = 0; k <= 20; k++) p[k] = g.At(y, k * Math.PI / 10, off); return p; } m.Stick(Ring(.1500, .0050), Even(21, .0068), c, t => 1, 6); m.Stick(Ring(.1500, .0110), Even(21, .0024), Lit(c, 2.2), t => 1, 4);
            Orb(m, g.At(.1420, 0, .0130), .0105, .0125, .0080, y => ORANGEROPE, 9, 6); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 3; k++) { double w = s * (1.05 + .42 * k); var p = g.At(.1450, w, .0100); var q = C(p[0] * 1.05, .1120 - .0050 * k, p[2] * 1.05); m.Stick(new[] { p, q }, Even(2, .0030), k % 2 == 0 ? CLMSLING : C(.10, .30, .62), t => 1, 4); m.Stick(new[] { C(q[0], q[1], q[2]), C(q[0] * 1.06, q[1] - .0090, q[2] * 1.06), C(q[0] * 1.02, q[1] - .0190, q[2] * 1.02), C(q[0], q[1] - .0060, q[2]) }, Even(4, .0019), CLMSTEEL, t => 1.1, 4); }
            Lowered(m, from, FigureShape.HIP_Y);
        }
        static readonly double[] ORANGEROPE = { .93, .33, .06 };
        // the first one: a coil of rope over the shoulder
        static void ClimberLead(Sculpt m)
        {
            Limb(m, Garb(0), C(.68, .110, .055), CLMHIP, 0, 0); ClimbingBelt(m, C(.060, .062, .070)); int from = m.Count; var g = new Cut { Rows = SHIRT }; for (int q = 0; q < 3; q++) { var p = new double[25][]; for (int k = 0; k <= 24; k++) { double w = k * Math.PI / 12, y = .2230 + .0620 * Math.Sin(w); p[k] = g.At(y - .0060 * q, w, .0070 + .0035 * (q % 2)); } m.Stick(p, Even(25, .0046), ORANGEROPE, t => .86 + .28 * (.5 + .5 * Math.Sin(t * 90 + q)), 6); } Lowered(m, from, FigureShape.HIP_Y);
        }
        // the second one: a small pack with a bottle at its side
        static void ClimberMate(Sculpt m)
        {
            Limb(m, Garb(1), C(.040, .270, .290), CLMHIP, 0, 0); ClimbingBelt(m, C(.130, .050, .120)); int from = m.Count; double[] pack = C(.78, .46, .070); Posed(m, C(0, .1640, -.0880), C(0, 1, 0), C(0, 0, 1), q => { Turn(q, new[,] { { 0, 0 }, { .0400, 0 }, { .0475, .0080 }, { .0500, .0500 }, { .0450, .0950 }, { .0330, .1140 }, { 0, .1180 } }, 18, (k, w) => Lit(pack, .80 + .05 * k), (k, w) => Math.Pow(Math.Pow(Math.Abs(Math.Cos(w)), 4) + Math.Pow(Math.Abs(Math.Sin(w)), 4), -.25), .46); Beam(q, C(0, .0360, -.0225), C(.0280, .0200, .0060), Lit(pack, .82), 3201, 1, .5); });
            Posed(m, C(.0560, .1700, -.0820), C(0, 1, 0), null, q => Turn(q, new[,] { { 0, 0 }, { .0120, .0010 }, { .0125, .0420 }, { .0070, .0500 }, { .0070, .0570 }, { 0, .0580 } }, 11, (k, w) => k > 2 ? C(.07, .07, .08) : C(.30, .52, .62))); var g = new Cut { Rows = SHIRT }; foreach (int s in new[] { -1, 1 }) { var at = new List<double[]>(); for (int k = 0; k <= 5; k++) at.Add(g.At(.1800 + .1100 * k / 5, s * (.95 - .10 * k), .0075)); m.Stick(at, Even(6, .0052), Lit(pack, .55), t => 1.1, 5); } Lowered(m, from, FigureShape.HIP_Y);
        }
        // a helmet with ridges and vents, a lamp before it, a strap under the chin
        static void ClimbingHelmet(Sculpt m, double[] c)
        {
            int from = m.Count; Turn(m, new[,] { { .0790, .4220 }, { .0850, .4190 }, { .0885, .4250 }, { .0890, .4420 }, { .0815, .4640 }, { .0620, .4830 }, { .0330, .4935 }, { 0, .4960 } }, 36, (k, w) => k < 1 ? C(.05, .05, .055) : (k == 4 || k == 5) && Math.Cos(w * 6) < -.72 ? C(.055, .055, .060) : Lit(c, k == 1 ? .80 : 1), (k, w) => k > 1 && k < 6 ? 1 + .026 * Math.Cos(w * 6) : 1);
            Beam(m, C(0, .4420, .0905), C(.0130, .0090, .0060), C(.07, .07, .08), 3211, 1, .4); Orb(m, C(0, .4420, .0960), .0068, .0068, .0036, y => C(.96, .93, .78), 9, 6); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0790 * s, .4240, .0060), C(.0745 * s, .3950, .0100), C(.0600 * s, .3560, .0200), C(.0330 * s, .3220, .0330), C(0, .3110, .0370) }, Even(5, .0028), C(.06, .06, .07), t => 1, 5); Lowered(m, from, Climbers.NECK);
        }
        static void ClimberLeadHead(Sculpt m) { Limb(m, Visage(false), FAIRSKIN, CLMNECK, 0, 0); Limb(m, Locks(FigureShape.BEARD), C(.30, .140, .050), CLMNECK, 0, 0); ClimbingHelmet(m, C(.90, .88, .82)); }
        static void ClimberMateHead(Sculpt m) { Limb(m, Visage(false), Lit(FAIRSKIN, .82), CLMNECK, 0, 0); Limb(m, Locks(FigureShape.PLAITS), C(.085, .045, .025), CLMNECK, 0, 0); ClimbingHelmet(m, C(.95, .66, .07)); }
        // the parts of the limbs, from the upper joint along y, as long as they are; white, for the colour is the scene's
        static void ClimberUpArm(Sculpt m) { double l = Climbers.UPARM; m.Stick(new[] { C(0, -.0190, 0), C(0, -.0110, 0), C(0, .0060, 0), C(0, l * .6, 0), C(0, l, 0), C(0, l + .0120, 0) }, new[] { .0060, .0200, .0245, .0222, .0212, .0100 }, C(1, 1, 1), t => 1 - .08 * Math.Pow(Math.Sin(t * 17), 2), 11); }
        static void ClimberForeArm(Sculpt m) { double l = Climbers.FOREARM; m.Stick(new[] { C(0, -.0120, 0), C(0, 0, 0), C(0, l * .5, 0), C(0, l * .74, 0) }, new[] { .0100, .0212, .0206, .0196 }, C(1, 1, 1), t => 1 - .08 * Math.Pow(Math.Sin(t * 15), 2), 11); m.Stick(new[] { C(0, l * .72, 0), C(0, l * .74, 0), C(0, l * .86, 0), C(0, l * .88, 0) }, new[] { .0150, .0222, .0222, .0140 }, C(.70, .70, .70), t => 1, 11); }
        static void ClimberHand(Sculpt m) { double[] skin = Lit(FAIRSKIN, .95); Orb(m, C(0, .0020, 0), .0145, .0150, .0118, y => skin, 10, 7); for (int k = 0; k < 4; k++) m.Stick(new[] { C(-.0096 + .0064 * k, .0070, 0), C(-.0100 + .0066 * k, .0165, .0030), C(-.0096 + .0064 * k, .0230 - .0016 * Math.Abs(k - 1.6), .0080) }, new[] { .0044, .0041, .0032 }, k % 2 == 0 ? skin : Lit(skin, .92), t => 1, 5); m.Stick(new[] { C(-.0120, -.0020, .0020), C(-.0190, .0060, .0050), C(-.0200, .0120, .0080) }, new[] { .0048, .0043, .0032 }, skin, t => 1, 5); }
        static void ClimberThigh(Sculpt m) { double l = Climbers.THIGH; m.Stick(new[] { C(0, -.0240, 0), C(0, -.0140, 0), C(0, .0040, 0), C(0, l * .7, 0), C(0, l, 0), C(0, l + .0130, 0) }, new[] { .0080, .0260, .0300, .0262, .0245, .0120 }, C(1, 1, 1), t => 1 - .08 * Math.Pow(Math.Sin(t * 14), 2), 12); }
        static void ClimberShin(Sculpt m) { double l = Climbers.SHIN; m.Stick(new[] { C(0, -.0130, 0), C(0, 0, 0), C(0, l * .6, 0), C(0, l * .96, 0), C(0, l + .0020, 0) }, new[] { .0120, .0245, .0238, .0232, .0150 }, C(1, 1, 1), t => 1 - .08 * Math.Pow(Math.Sin(t * 12), 2), 12); }
        // a boot, the ankle at its origin
        static void ClimberBoot(Sculpt m)
        {
            double[] boot = C(.200, .115, .055), sole = C(.050, .046, .044); m.Stick(new[] { C(0, .0120, -.0020), C(0, .0060, -.0020), C(0, -.0080, -.0010) }, new[] { .0150, .0212, .0205 }, boot, t => 1.1 - .15 * t, 11); m.Stick(new[] { C(0, .0090, -.0020), C(0, .0130, -.0020) }, Even(2, .0225), C(.42, .40, .38), t => 1, 11);
            m.Stick(new[] { C(0, -.0100, -.0200), C(0, -.0090, -.0100), C(0, -.0080, .0100), C(0, -.0110, .0320), C(0, -.0135, .0460) }, new[] { .0110, .0180, .0192, .0165, .0070 }, boot, t => 1, 10); Beam(m, C(0, -.0205, .0130), C(.0205, .0042, .0380), sole, 3221, 2, .45); for (int k = 0; k < 3; k++) m.Stick(new[] { C(-.0090, .0040 - .0060 * k, .0170 + .0060 * k), C(0, .0066 - .0060 * k, .0200 + .0060 * k), C(.0090, .0040 - .0060 * k, .0170 + .0060 * k) }, Even(3, .0016), C(.80, .16, .08), t => 1, 4);
        }
        // a piece of rope, one long along y, with a thread of another colour in it
        static void ClimbingRope(Sculpt m) => m.Stick(new[] { C(0, -.01, 0), C(0, .25, 0), C(0, .5, 0), C(0, .75, 0), C(0, 1.01, 0) }, Even(5, .0052), ORANGEROPE, t => .82 + .36 * (Math.Round(t * 4) % 2), 6);
        // a red flag on a stick, held by a few stones
        static void SummitFlag(Sculpt m)
        {
            Timber(m, C(0, -.0100, 0), C(0, .5900, 0), .0068, .0052, 3231, (t, w) => C(.50, .31, .130), .04, 8); Orb(m, C(0, .5940, 0), .0092, .0092, .0092, y => C(.90, .66, .16), 9, 6); double[] P(double s, double t) => C(.0040 + .2050 * s, .5780 - .0660 * t - .0660 * s * .85 + .0660 * t * s * .7, .0170 * Math.Sin(s * 7) * s + .0040 * Math.Sin(t * 5 + s * 4));
            foreach (int side in new[] { -1, 1 }) { int from = m.Count; for (int u = 0; u <= 10; u++) for (int v = 0; v <= 3; v++) { double s = u / 10.0, t = 2 * v / 3.0; var p = P(s, t); m.Corner(C(p[0], p[1], p[2] + .0006 * side), C(-.25 * Math.Cos(s * 7) * side, .05, side), Lit(C(.80, .075, .045), .90 + .16 * Math.Sin(s * 7 + .8))); } for (int u = 0; u < 10; u++) for (int v = 0; v < 3; v++) { int a = from + u * 4 + v; m.Face(a, a + 1, a + 4); m.Face(a + 1, a + 5, a + 4); } }
            for (int k = 0; k < 6; k++) { double a = k * 1.0472, r = .0230 + .0060 * Sculpt.Dice(k, 3233); Orb(m, C(r * Math.Cos(a), .0060, r * Math.Sin(a)), .0170, .0130 + .0040 * Sculpt.Dice(k, 3235), .0155, y => Lit(C(.50, .47, .42), .78 + .30 * y + .15 * Sculpt.Dice(k, 3237)), 8, 6); }
        }
    }
}
