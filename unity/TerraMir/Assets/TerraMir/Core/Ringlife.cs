// Step U1250: neighbours throw rings in the yard for rings (Core/Quoits: the posts, how a ring flies). Two of them take five rings each and throw by turns: the post in front counts one, those behind count two; others and children look on
// from behind the sand and from the sides, clap and jump when a ring stays on a post. After a game whoever has fewer goes round the posts and gathers the rings. When the player comes (Runtime/RingPanel), the one on the right throws
// where the player points, the neighbour on the left plays against them. Nothing is paid for it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Ringlife : Squarelife
    {
        public const double FIRST = 34, TAKES = .95, SWINGS = .46, WINS = 4.4, WAITS = 11, LAYS = .95, PICKS = .24, FETCH = .42;      // seconds: until it begins for the first time; a ring is taken, thrown, a game is won, so long the two wait for the player to play again; rings go back on the piles, are gathered one by one
        public readonly Ringmatch Match = new Ringmatch(); public string Show { get; private set; } = "none"; public double ShowT { get; private set; } public int Games { get; private set; } public int Lately { get; private set; } = -1;      // Lately: what the last ring counted
        public bool Mine { get; private set; } public event Action<int, int> Ended;      // the player throws for the one on the right; a game of theirs is over: their points, the neighbour's
        public Quoit Ring { get; private set; } double think, fuss, claps, shown, tx, tz, held; bool again, fire; readonly double[] skill = { .050, .050 }; readonly Part[] rings = new Part[2]; readonly Part stump, hook, lamp, flame; readonly Light glow;
        sealed class Move { public Quoit Q; public double X, Y, Z, Lean, T; public bool Arm; } readonly List<Move> moves = new List<Move>(); readonly List<Quoit> arm = new List<Quoit>(); Actor fetcher; double pick;

        public Ringlife(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids, int nth = 0) : base(land, lands, sites, folk, kids, nth, Ringyard.SEATS, Ringyard.GATES.Length, 1257)
        {
            Cool = FIRST + nth * 41; for (int k = 0; k < 2; k++) rings[k] = NewPart(k == 0 ? "own_quoit_0" : "own_quoit_1", 40, true); stump = NewPart("own_quoit_stump", 10, true); hook = NewPart("own_ob_hook", 10, true); lamp = NewPart("own_stl_lamp", 20, true); flame = NewPart("rs_wm_core", 20, false, 0xffd27a); glow = NewLight(0xffb45a, false);
        }
        protected override string Hook => Nth == 0 ? "rings" : "rings2"; public override string Title => "Площадка для колец"; protected override string Kind => Ringyard.KIND; protected override double[][] Ins => Ringyard.GATES; protected override double[][] Road(int gate, int place, out double far) => Ringyard.Way(gate, place, out far); protected override int Youngest => Ringyard.KIDS;
        protected override double Lift(double u, double v) => Ringyard.Lift(u, v); protected override double Opens => 190;

        // the two who throw first, then those who look on; children stand behind the sand, in front of nobody
        static readonly int[] ADULTS = { 1, 0, 6, 5, 4, 7, 9, 8, 3, 2 }, SMALL = { 2, 3, 4, 5 };
        protected override int Vacant(bool kid) { foreach (int k in kid ? SMALL : ADULTS) if (seats[k] == null) return k; return -1; }
        public Actor Thrower(int k) => seats[k] is Actor a && a.St is "stand" or "round" ? seats[k] : null; public bool Both => Thrower(0) != null && Thrower(1) != null;
        public int Looking { get { int n = 0; foreach (var a in Actors) if (a.K >= Ringyard.THROWERS && a.St == "watch") n++; return n; } }
        protected override void Put(Actor a) { var p = Ringyard.PLACES[a.K]; a.U = p[0]; a.V = p[1]; a.Rot = Ringyard.Facing(a.K); a.St = a.K < Ringyard.THROWERS ? "stand" : "watch"; a.Stays = 2 + (int)(Rand() * 3); }
        protected override void Begins() { Clean(); Show = "none"; ShowT = 0; Games = 0; Mine = again = fire = false; } protected override void Ends() { Clean(); Show = "none"; Mine = false; glow.On = false; } protected override void Freed(Actor a) { if (a.K >= Ringyard.THROWERS) return; if (a == fetcher) { fetcher = null; foreach (var q in arm) q.St = "pile"; arm.Clear(); } if (Show is not ("none" or "lay")) Lay(); }
        void Clean() { Match.Begin(0); Ring = null; moves.Clear(); arm.Clear(); fetcher = null; Lately = -1; claps = shown = 0; }

        // ---- the player
        // the player plays from now on: the rings go back on the piles and a game begins. now: nobody has seen yet how it stood
        public void Play(bool now = false)
        {
            if (!On) return; Mine = true; again = true; fire = false; if (!now) { if (Show is "over" or "fly" or "after" or "aim" or "turn") { if (Show == "turn" && Match.Thrown == 0) { again = false; return; } Lay(); } return; }
            foreach (var a in Actors) if (a.St == "round") Put(a); Clean(); Show = "none"; ShowT = 9;
        }
        public void Quit() { Mine = false; again = false; fire = false; }
        public bool Aims => Mine && Show == "aim" && Match.Turn == 1 && !fire; public double AimT => Show == "aim" ? ShowT : 0;
        // where the ring would come down: the finger's point, and the hand that is never quite still
        double Shaky => .010 + .024 * (1 - Math.Exp(-ShowT / 5)); public double Aimx => Keep(tx, .50) + (Reduced ? 0 : Shaky * Math.Sin(ShowT * 1.9 + .6)); public double Aimz => Math.Max(-.56, Math.Min(.06, tz)) + (Reduced ? 0 : 1.25 * Shaky * Math.Sin(ShowT * 1.37 + 2.1));
        static double Keep(double v, double most) => Math.Max(-most, Math.Min(most, v));
        public void Aim(double x, double z) { if (!Aims) return; tx = Keep(x, .50); tz = Math.Max(-.56, Math.Min(.06, z)); } public double Tox => tx; public double Toz => tz;
        public void Fire() { if (Aims && ShowT > .15) fire = true; }
        // the way the ring would go, in the building's frame: after so long
        public double[] Path(double t) { var a = Thrower(1); if (a == null) return null; double yaw = Math.Atan2(Aimx - a.U, Aimz - a.V); return Quoit.Along(Off(a, yaw, LOOSE[0], LOOSE[1], LOOSE[2] + Quoit.R), Aimx, Aimz, t); }

        // ---- the game
        static readonly double[] LOOSE = { -.079, .392, .122 }, AIMS = { -.084, .222, .142 }, BACK = { -.112, .135, -.070 }, HANGS = { -.094, .086, .018 };
        double[] Off(Actor a, double yaw, double x, double y, double z) { double c = Math.Cos(yaw), s = Math.Sin(yaw); return new[] { a.U + x * c + z * s, Ringyard.FLOOR + y, a.V - x * s + z * c }; }
        double Yaw(Actor a) => a.Rot - dir;
        static double[] Slot(Quoit q) { var p = Ringyard.PILES[q.Whose]; return new[] { p[0] + .005 * Math.Sin(q.Nth * 2.4 + q.Whose), p[2] + q.Nth * 2 * Quoit.THICK * .96, p[1] + .005 * Math.Cos(q.Nth * 2.4) }; }
        double Gauss() => Math.Sqrt(-2 * Math.Log(1 - Math.Min(.9999, Rand()))) * Math.Cos(2 * Math.PI * Rand());
        void Lay() { Ring = null; fire = false; foreach (var q in Match.Rings) if (q.St != "pile" && !arm.Contains(q) && !moves.Exists(m => m.Q == q)) Goes(q, false, moves.Count * .05); foreach (var m in moves) if (m.Arm && fetcher == null) m.Arm = false; if (fetcher == null) foreach (var q in arm.ToArray()) { arm.Remove(q); Goes(q, false, moves.Count * .05); } Show = "lay"; ShowT = 0; }
        void Goes(Quoit q, bool toarm, double wait) { moves.Add(new Move { Q = q, X = q.X, Y = q.Y, Z = q.Z, Lean = q.Lean, T = -wait, Arm = toarm }); q.St = "go"; q.Post = -1; }
        void Choose(int who)
        {
            // the one in front mostly, or what is needed yet
            double r = Rand(); int post = r < .48 ? 0 : r < .80 ? who == 0 ? 1 : 2 : who == 0 ? 2 : 1, lacks = Match.Score[1 - who] - Match.Score[who]; if (lacks > 1 && Match.Left(who) < lacks && post == 0) post = who == 0 ? 1 : 2; var p = Ringyard.POSTS[post]; tx = p[0] + skill[who] * Gauss(); tz = Math.Max(-.56, p[1] + skill[who] * Gauss());
        }
        protected override void Goes(double dt)
        {
            ShowT += dt; shown -= dt; for (int k = moves.Count - 1; k >= 0; k--) { var m = moves[k]; m.T += dt; double q = Math.Max(0, Math.Min(1, m.T / FETCH)), s = q * q * (3 - 2 * q); double[] to = m.Arm && fetcher != null ? Armed(arm.Count) : Slot(m.Q); double top = Math.Max(m.Y, to[1]) + .05, up = Ringyard.TOP + .04; if (m.Y > Ringyard.STAND && !m.Arm || m.Arm && m.Y > Ringyard.STAND) top = Math.Max(top, up); double h = 4 * q * (1 - q) * Math.Max(0, top - (m.Y + to[1]) / 2); m.Q.X = m.X + (to[0] - m.X) * s; m.Q.Y = m.Y + (to[1] - m.Y) * s + h; m.Q.Z = m.Z + (to[2] - m.Z) * s; m.Q.Lean = m.Lean * (1 - s); if (q < 1) continue; moves.RemoveAt(k); if (m.Arm && fetcher != null) { m.Q.St = "arm"; arm.Add(m.Q); Hiss(900, 500, .05, .010, .8); } else { m.Q.St = "pile"; m.Q.Lean = 0; Hiss(700, 420, .05, .010, .8); } }
            if (Show is not ("none" or "lay") && !Both) { Lay(); return; } switch (Show)
            {
                case "none": if (!Both || Left <= 0 || Thrower(0).St != "stand" || Thrower(1).St != "stand") break; if (ShowT < 1.2) break; Match.Begin(Mine ? 1 : Games % 2); again = false; Turns(); break;
                case "turn": if (ShowT >= TAKES) { Show = "aim"; ShowT = 0; think = .55 + .9 * Rand(); if (Mine && Match.Turn == 1) { tx = .07; tz = .02; } else Choose(Match.Turn); } break;
                case "aim": { bool player = Mine && Match.Turn == 1; if (!player && ShowT >= think || player && fire) { if (player) { double x = Aimx, z = Aimz; tx = x; tz = z; } fire = false; Show = "swing"; ShowT = 0; } break; }
                case "swing": if (ShowT >= SWINGS) { var a = Thrower(Match.Turn); Hold(a, 1, out var at, out _); Ring.X = at[0]; Ring.Y = at[1]; Ring.Z = at[2]; Ring.Throw(tx, tz); Show = "fly"; ShowT = 0; Hiss(420, 1150, .26, .010, .7); } break;
                case "fly":
                    {
                        Ring.Update(dt, Match.Rings); if (Mine && Ring.Hit != 0) Press(Ring.Hit == 1 ? Sound.Feel.Firm : Ring.Hit == 2 ? Sound.Feel.Tap : Sound.Feel.Cell); if (Ring.Hit == 1) { Beep(560, .07, .020, "triangle", 300); Hiss(1500, 600, .03, .014, 1.2); } else if (Ring.Hit == 2) { Beep(330, .07, .016, "triangle", 210); Hiss(800, 400, .04, .014, .9); } else if (Ring.Hit == 3) Hiss(620, 260, .09, .022, .7);
                        if (Ring.Moves && !(Ring.St == "over" && Ring.Calm > .25)) break; if (Ring.Moves) { if (shown <= 0) Cheer(Ringyard.COUNTS[Ring.Post]); break; } int n = Match.Counted(Ring); if (n > 0 && shown <= 0) Cheer(n); Lately = n; Show = "after"; ShowT = 0; break;
                    }
                case "after": if (ShowT < (Lately > 0 ? 1.0 : .55)) break; if (!Match.Over) { Turns(); break; } Show = "over"; ShowT = 0; Ring = null; Games++; claps = .1; foreach (var a in Actors) a.Stays--; if (Mine) Ended?.Invoke(Match.Score[1], Match.Score[0]); Beep(523, .22, .012, "triangle"); Beep(659, .22, .012, "triangle"); Beep(784, .40, .012, "triangle"); break;
                case "over": if (again) { Lay(); break; } if (ShowT < (Mine ? WINS + WAITS : WINS)) break; Mine = false; Fetches(); break;
                case "gather": if (fetcher == null) Lay(); break;
                case "lay": if (fetcher != null || moves.Count > 0 || ShowT < .3) break; if (arm.Count > 0) { Lay(); break; } Match.Begin(Mine ? 1 : Games % 2); Lately = -1; if (again || Left > 0 && Both) { again = false; if (Both) Turns(); else { Show = "none"; ShowT = 0; } } else { Show = "none"; ShowT = 0; } break;
            }
            if ((shown > 0 || Show == "over" && ShowT < WINS - .4) && Looking > 0 && (claps -= dt) <= 0) { int n = Looking; claps = .035 + .05 * Rand() + .30 / Math.Max(2, n) * Rand(); double f = 1050 + Rand() * 700; Hiss(f, f * .8, .022, .018 * (.6 + .6 * Rand()), .9); }
            if (!Mine && Nth == 0 && Show == "after" && Lately == 2 && ShowT - dt <= 0 && Rand() < .12 && Thrower(1 - Match.Turn) is Actor w && w.H == null) Tell("rings", "На площадке для колец точный бросок: кольцо на дальнем столбике");
        }
        void Turns() { Ring = Match.Next(); Lately = -1; shown = 0; fire = false; if (Ring == null) { Lay(); return; } var at = Slot(Ring); Ring.X = at[0]; Ring.Y = at[1]; Ring.Z = at[2]; Ring.St = "hand"; Ring.Lean = 0; Show = "turn"; ShowT = 0; }
        void Cheer(int n) { shown = n > 1 ? 1.9 : 1.3; claps = .15; Beep(660, .16, .016, "sine"); Beep(n > 1 ? 1108 : 880, .30, .014, "sine"); }
        // whoever has fewer goes round the posts
        void Fetches() { int who = Match.Winner < 0 ? (int)(Rand() * 2) : 1 - Match.Winner; var a = Thrower(who); if (a == null) { Lay(); return; } fetcher = a; a.St = "round"; a.At = 0; a.T = 0; pick = 0; Show = "gather"; ShowT = 0; }
        // the rings nearest to that post, those on it from the top
        Quoit Lying(int post) { Quoit best = null; double high = -1; foreach (var q in Match.Rings) { if (q.St is not ("post" or "sand")) continue; int near = q.Post; if (near < 0) { double least = 9; for (int k = 0; k < Ringyard.POSTS.Length; k++) { double d = Quoit.Hyp(q.X - Ringyard.POSTS[k][0], q.Z - Ringyard.POSTS[k][1]); if (d < least) { least = d; near = k; } } } if (near == post && q.Y > high) { high = q.Y; best = q; } } return best; }
        double[] Armed(int n) { var a = fetcher; return a == null ? new double[3] : Off(a, Yaw(a), .004 * Math.Sin(n * 2.2), .158 + n * .0185, .132); }

        // the ring in somebody's hand: its middle, how it is held; q: how far the swing has come (−1: as the show goes)
        void Hold(Actor a, double swing, out double[] at, out double[] hand)
        {
            double[] L(double[] p, double[] q, double k) => new[] { p[0] + (q[0] - p[0]) * k, p[1] + (q[1] - p[1]) * k, p[2] + (q[2] - p[2]) * k }; double pitch, yaw = Yaw(a); if (Show == "turn" && swing < 0)
            {
                double k = ShowT / TAKES; var s = Slot(Ring); double dx = s[0] - a.U, dz = s[2] - a.V, c = Math.Cos(yaw), n = Math.Sin(yaw); var take = new[] { dx * c - dz * n, s[1] - Ringyard.FLOOR, dx * n + dz * c - Quoit.R }; double r = Quoit.Hyp(Quoit.Hyp(take[0] + Grips.ARM_X, take[1] - Grips.ARM_Y), take[2]); pitch = 0; if (k < .36) { hand = L(HANGS, take, SStep(0, .34, k)); at = s; return; } double e = SStep(.36, 1, k); hand = L(take, AIMS, e); hand[1] += .05 * Math.Sin(Math.PI * e); pitch = .30 * e;
            }
            else if (Show == "swing" || swing >= 0) { double k = swing >= 0 ? swing : Math.Min(1, ShowT / SWINGS); if (k < .52) { double e = SStep(0, 1, k / .52); hand = L(AIMS, BACK, e); hand[1] -= .03 * Math.Sin(Math.PI * e); pitch = .30 - 1.45 * e; } else { double e = (k - .52) / .48; e = e * e * (1.9 - .9 * e); hand = L(BACK, LOOSE, e); hand[1] -= .035 * Math.Sin(Math.PI * e); pitch = -1.15 + 1.25 * e; } }
            else { hand = (double[])AIMS.Clone(); pitch = .30; if (!Reduced) { hand[1] += .006 * Math.Sin(clock * 2.2); hand[0] += .004 * Math.Sin(clock * 1.7); } }
            held = pitch; at = Off(a, yaw, hand[0], hand[1] + Quoit.R * Math.Sin(pitch), hand[2] + Quoit.R * Math.Cos(pitch));
        }

        // ---- each of them
        protected override void Acts(Actor a, double dt) { if (a.K < Ringyard.THROWERS) Throws(a, dt); else Watches(a, dt); }
        void Throws(Actor a, double dt)
        {
            double hop = 0, bend = 0; var place = Ringyard.PLACES[a.K]; bool turn = Match.Turn == a.K && Ring != null; switch (a.St)
            {
                case "come": if (Along(a, dt, false)) { a.St = "stand"; a.T = 0; } break;
                case "stand":
                    {
                        Go(a, place[0], place[1], dt, WALKS); if (turn && Show is "aim" or "swing" && Match.Turn == a.K) { double x = Mine && a.K == 1 && Show == "aim" ? Aimx : tx, z = Mine && a.K == 1 && Show == "aim" ? Aimz : tz; Turned(a, Math.Atan2(x - a.U, z - a.V), dt, 12); }
                        else if (Ring != null && Ring.Moves) Turned(a, Math.Atan2(Ring.X - a.U, Ring.Z - a.V), dt, 5); else if (Show == "over") Turned(a, a.K == 0 ? 2.3 : -2.3, dt, 4); else Turned(a, Math.PI + .12 * Math.Sin(clock * .5 + a.K * 2), dt, 5);
                        if (Show == "turn" && turn) bend = .16 * Math.Sin(Math.PI * Math.Min(1, ShowT / (TAKES * .72))); if (!Reduced && (Show == "over" && Match.Winner == a.K && ShowT < WINS - .6 || Show == "after" && Lately == 2 && Match.Turn == 1 - a.K)) hop = Math.Abs(Math.Sin(clock * 7.5)) * .045;
                        if (Left <= 0 && Show == "none" && ShowT > .8 + a.K * .9 && moves.Count == 0) Leaves(a); break;
                    }
                case "round":
                    {
                        var way = Ringyard.ROUND[a.K]; if (pick > 0) { pick -= dt; var post = Ringyard.POSTS[way[a.At].post]; Turned(a, Math.Atan2(post[0] - a.U, post[1] - a.V), dt, 8); if (pick > 0) break; } if (a.At >= way.Length) { if (Go(a, place[0], place[1], dt, WALKS)) { Turned(a, Math.PI, dt, 8); if (moves.Count == 0) { a.St = "stand"; a.T = 0; fetcher = null; Lay(); } } break; }
                        var to = way[a.At]; if (!Go(a, to.u, to.v, dt, again ? WALKS * 2 : WALKS * 1.15)) break; if (to.post >= 0 && Lying(to.post) is Quoit q) { Goes(q, true, 0); pick = PICKS; break; } if (to.post >= 0 && moves.Count > 0) break; a.At++; break;
                    }
                case "out": if (Along(a, dt, true)) { Frees(a); return; } break;
            }
            Rise(a, hop); if (a.H == null) a.F.RotX = bend;
        }
        void Watches(Actor a, double dt)
        {
            double face = Ringyard.Facing(a.K), hop = 0; switch (a.St)
            {
                case "come": if (Along(a, dt, false)) { a.St = "watch"; a.T = 0; a.Stays = 2 + (int)(Rand() * 3); } break;
                case "watch":
                    if (Ring != null && Ring.Moves) face = Math.Atan2(Ring.X - a.U, Ring.Z - a.V); else if (Ring != null && Show is "turn" or "aim" or "swing" && Thrower(Match.Turn) is Actor t) face = Math.Atan2(t.U - a.U, t.V - a.V); Turned(a, face + .06 * Math.Sin(clock * .6 + a.Ph * 3), dt, 4); if (!Reduced && Cheers) hop = Math.Abs(Math.Sin(clock * 7.2 + a.Ph * 2)) * (a.H != null ? .050 : .016);
                    if (!Watched && (Left <= 0 || a.Stays <= 0) && Show is "none" or "over" or "gather" && !Watched && a.T > .5 * a.K || Wet > .5 && !Watched) Leaves(a); break;
                case "out": if (Along(a, dt, true)) { Frees(a); return; } break;
            }
            Rise(a, hop); if (a.H == null) a.F.RotX = 0;
        }
        bool Cheers => shown > 0 || Show == "over" && ShowT < WINS - .4;

        // ---- what is drawn: the rings, and the stump under those of the left one; where nobody plays they lie on the piles
        double counts; List<Building> courts = new List<Building>();
        protected override void Always(double dt)
        {
            glow.On = false; if (Nth != 0) return; if ((counts -= dt) <= 0) { counts = 1; courts = Courts(); } double ax = cx, ay = y0, az = cz; foreach (var b in courts) { var o = Evening.Origin(land, b.I, b.J); cx = o[0]; y0 = o[1]; cz = o[2]; var p = Ringyard.PILES[0]; stump.Put(M4.T(cx + p[0], y0 + Ringyard.FLOOR - .004, cz + p[1]), M4.RY(.4)); Lamps(); if (!At(b) && !(Mate is Ringlife o1 && o1.At(b))) foreach (var q in Match.Rings) { var s = Slot(q); rings[q.Whose].Put(M4.T(cx + s[0], y0 + s[1], cz + s[2]), M4.RY(q.Nth * 1.3)); } } cx = ax; y0 = ay; cz = az;
        }
        // two lanterns for the evening: under the canopy's pole, and on a hook at the fence
        void Lamps()
        {
            double eve = EveNow; hook.Put(M4.T(cx + .632, y0 + .285, cz - .224), M4.RY(Math.PI)); for (int k = 0; k < 2; k++) { double x = k == 0 ? -.235 : .566, y = k == 0 ? .838 : .585, z = k == 0 ? .404 : -.224, sway = Reduced ? 0 : .035 * Math.Sin(clock * 1.2 + k * 2 + cx); lamp.Put(M4.T(cx + x, y0 + y, cz + z), M4.RY(.5 + k), M4.RX(sway), M4.S(1.25, 1.25, 1.25)); if (eve > .30) flame.Put(M4.T(cx + x, y0 + y, cz + z), M4.RY(.5 + k), M4.RX(sway), M4.S(1.25, 1.25, 1.25)); }
        }
        protected override void Things(double dt)
        {
            for (int k = 0; k < arm.Count; k++) { var p = Armed(k); arm[k].X = p[0]; arm[k].Y = p[1]; arm[k].Z = p[2]; arm[k].Lean = 0; } foreach (var q in Match.Rings)
            {
                double x = q.X, y = q.Y, z = q.Z, lean = q.Lean, way = q.Way; if (q.St == "pile") { var s = Slot(q); x = s[0]; y = s[1]; z = s[2]; lean = 0; q.Turn = q.Nth * 1.3; } else if (q.St == "hand" && Thrower(Match.Turn) is Actor a) { held = 0; Hold(a, -1, out var at, out _); x = at[0]; y = at[1]; z = at[2]; lean = held; way = Yaw(a); if (Show == "turn" && ShowT < TAKES * .36) lean = 0; q.X = x; q.Y = y; q.Z = z; q.Lean = lean; q.Way = way; }
                Out(x, z, out double wx, out double wz); rings[q.Whose].Put(M4.T(wx, y0 + y, wz), M4.RY(way + dir), M4.RX(-lean), M4.RY(q.Turn));
            }
            double eve = EveNow; if (eve > .35) { glow.On = true; glow.Walks = Watched; glow.Far = Watched ? 3.0 : 1.8; Out(Watched ? .20 : .10, .30, out double x, out double z); glow.X = x; glow.Y = y0 + (Watched ? .92 : .80); glow.Z = z; glow.Power = SStep(.35, .75, eve) * (Watched ? 1.8 : 1.1); }
        }

        // ---- how they stand and where their hands are
        public override void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(f); if (a == null || a.St == "way") return; Poses(a, ref stance, ref hands); }
        public override void Pose(Kids.Kid h, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(h); if (a == null || a.St == "way") return; Poses(a, ref stance, ref hands); }
        void Poses(Actor a, ref Figure.Stance stance, ref Figure.Hands hands) { stance = Figure.Stance.Stand; hands = Figure.Hands.Down; if (a.St == "stand" && Show == "over" && Match.Winner == a.K && ShowT < WINS - .6) hands = Figure.Hands.Wave; }
        public override void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left) { right = left = null; var a = Of(f); if (a != null) Grasps(a, ref right, ref left); }
        public override void Grasp(Kids.Kid h, out Grips.At? right, out Grips.At? left) { right = left = null; var a = Of(h); if (a != null) Grasps(a, ref right, ref left); }
        void Grasps(Actor a, ref Grips.At? right, ref Grips.At? left)
        {
            if (a.St == "way") return; if (a == fetcher && arm.Count > 0) { right = new Grips.At(-.075, .150, .118); left = new Grips.At(.075, .150, .118); return; }
            if (a.K < Ringyard.THROWERS && a.St == "stand" && Match.Turn == a.K && Ring != null && Show is "turn" or "aim" or "swing") { Hold(a, -1, out _, out var h); right = Within1(h); return; }
            // the arm goes on a little after the throw and sinks
            if (Ring != null && Ring.Whose == a.K && a.St == "stand" && Show == "fly" && ShowT < .62) { double k = SStep(.05, .62, ShowT); double on = .030 * Math.Sin(Math.PI * Math.Min(1, ShowT / .30)); right = Within1(new[] { LOOSE[0] + (HANGS[0] - LOOSE[0]) * k, LOOSE[1] + on + (HANGS[1] - LOOSE[1]) * k, LOOSE[2] + (HANGS[2] - LOOSE[2]) * k + .06 * Math.Sin(Math.PI * k) }); return; }
            bool claps1 = a.K >= Ringyard.THROWERS ? a.St == "watch" && Cheers : a.St == "stand" && Show == "over" && Match.Winner == 1 - a.K && ShowT < WINS - .6; if (claps1) { double c = .012 + .040 * Math.Abs(Math.Sin(clock * 8.5 + a.Ph * 5)); right = new Grips.At(-c, .262, .118); left = new Grips.At(c, .262, .118); }
        }
        static Grips.At Within1(double[] p) { double dx = p[0] + Grips.ARM_X, dy = p[1] - Grips.ARM_Y, l = Math.Sqrt(dx * dx + dy * dy + p[2] * p[2]), k = l > Grips.REACH * .98 ? Grips.REACH * .98 / l : 1; return new Grips.At(-Grips.ARM_X + dx * k, Grips.ARM_Y + dy * k, p[2] * k); }

        // ---- what is said
        public override string Says(Folk.Person f) { var a = Of(f); return a == null ? null : Words1(a); }
        public override string Says(Kids.Kid h) { var a = Of(h); return a == null ? null : Words1(a); }
        string Words1(Actor a)
        {
            if (a.St is "up" or "out") return "уходит с площадки для колец"; if (a.K >= Ringyard.THROWERS) return a.St is "way" or "come" ? "идёт смотреть, как бросают кольца" : Cheers ? "хлопает меткому броску" : "смотрит, как бросают кольца"; if (a.St is "way" or "come") return "идёт бросать кольца"; if (a.St == "round") return "собирает кольца"; return Show == "over" ? Match.Winner == a.K ? "радуется победе" : Match.Winner < 0 ? "играет вничью" : "хлопает победителю" : Ring != null && Match.Turn == a.K && Show is "turn" or "aim" or "swing" ? "целится кольцом в столбик" : "играет в кольца";
        }
        public string Score(bool named = true) => !Both ? Title : (Mine ? "Вы" : Called(Thrower(1))) + " " + Match.Score[1] + " : " + Match.Score[0] + " " + Called(Thrower(0));
        // under the score while the player looks on; at: 1, those who look on
        public string Tells(int at)
        {
            if (!On || Actors.Count == 0) return Wet >= .3 ? "В дождь кольца не бросают" : "Здесь тихо: соседи заняты, игра начнётся позже"; if (at == 1) { var here = Actors.FindAll(a => a.K >= Ringyard.THROWERS && a.St == "watch"); if (here.Count == 0) return "Смотреть пока некому: первыми подойдут дети"; var s = Called(here[0]); for (int k = 1; k < here.Count && k < 3; k++) s += (k == here.Count - 1 ? " и " : ", ") + Called(here[k]); if (here.Count > 3) s += " и ещё " + (here.Count - 3); return s + (here.Count == 1 ? " " + Words1(here[0]) : Cheers ? ": хлопают меткому броску" : ": смотрят, как бросают кольца"); }
            if (!Both) return Wet >= .3 ? "Дождь: игру отложили" : "Ждём второго игрока"; string who = Called(Thrower(Match.Turn)); bool mine = Mine && Match.Turn == 1; switch (Show)
            {
                case "over": if (Mine) return Match.Winner == 1 ? "Вы выиграли! Можно сыграть ещё раз" : Match.Winner < 0 ? "Ничья! Можно сыграть ещё раз" : "В этот раз удачливее сосед. Сыграем ещё?"; return Match.Winner < 0 ? "Ничья! Оба довольны игрой" : Called(Thrower(Match.Winner)) + " выигрывает";
                case "gather": return (fetcher != null ? Called(fetcher) + " собирает кольца" : "Кольца собраны"); case "lay": case "none": return "Кольца снова на местах";
                case "fly": case "after": if (Lately > 0 || Ring != null && Ring.St is "over" or "post" && Ring.Post >= 0) { int n = Lately > 0 ? Lately : Ringyard.COUNTS[Ring.Post]; return n > 1 ? "Есть! Дальний столбик: плюс 2" : "Есть! Ближний столбик: плюс 1"; } return Lately == 0 ? "Мимо" : mine ? "Кольцо летит" : who + " бросает"; default: return mine ? "Ведите пальцем к столбику и отпустите. Колец: " + (Match.Left(1) + (Ring != null ? 1 : 0)) : who + " целится. Колец: " + (Match.Left(Match.Turn) + (Ring != null ? 1 : 0));
            }
        }
    }
}
