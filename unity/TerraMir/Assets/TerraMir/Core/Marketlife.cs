// Step U1255: trade at the market (places: Core/Marketstall, the scales: Core/Weighing, models: Core/Marketware). Somebody stands behind the counter, neighbours and children come with baskets, step up one after another and say what they would
// like and how much of it; brass weights go into one pan, apples, carrots, cabbages and pumpkins into the other until the beam stands level, and the basket is filled. When the player comes (Runtime/StallPanel) they weigh: a touch on the
// goods sends a piece into the pan, a touch on the pan takes the last one back. Nothing is paid for it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Marketlife : Squarelife
    {
        public const double FIRST = 20, FLIES = .42, LAYS = .30, NODS = 1.25, CLAPS = 4.2, WAITS = 14, SHAKES = 1.1, PICKS = .34;      // seconds: until it begins for the first time, a piece flies, a weight follows the one before, they are glad that it is right, …
        // the show: none, call (somebody steps up), ask (the wish, the weights), weigh, right, pack, over
        public string Show { get; private set; } = "none"; public double ShowT { get; private set; } public Actor Who { get; private set; } public readonly Weighing Scale = new Weighing(); public Weighbook Book = new Weighbook();
        public int Done { get; private set; } public int Neat { get; private set; } public bool Mine { get; private set; } public event Action<int, int> Ended; public event Action<bool> Served;      // how many were served in this turn, how many of them at once; the player's turn is over; somebody has got theirs (at once?)
        enum Goal { Pan, Home, Bag, Brass, Chest } sealed class Fly { public Goal To; public int Kind, Seat; public double X, Y, Z, T, Size = 1; public Weighing.Piece P; } readonly List<Fly> flies = new List<Fly>();
        sealed class Bag { public readonly List<Weighing.Piece> In = new List<Weighing.Piece>(); public double On, Fade; public int Got, Leg; } readonly Bag[] bags = new Bag[Marketstall.SEATS];      // On: 1 it stands on the counter; Fade: what was in it is put away; Got: so often served; Leg: how far on the way to the counter
        double shake, claps; bool again, told; int laid, stage, hand = -1; double work; double[] source; readonly List<int> todo = new List<int>();      // stage … source: the seller by themselves: to the goods, take, to the pan, put in
        readonly Part foot, beam, pan, box, basket, hook, lamp, flame; readonly Part[] brass = new Part[3], goods = new Part[Weighing.ALL]; readonly Light glow;

        public Marketlife(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids, int nth = 0) : base(land, lands, sites, folk, kids, nth, Marketstall.SEATS, Marketstall.GATES.Length, 1269)
        {
            Cool = FIRST + nth * 45; for (int k = 0; k < bags.Length; k++) bags[k] = new Bag(); foot = NewPart("own_mk_base", 8, true); beam = NewPart("own_mk_beam", 8, true); pan = NewPart("own_mk_pan", 16, true); box = NewPart("own_mk_box", 8, true); basket = NewPart("own_mk_basket", 8, true); hook = NewPart("own_ob_hook", 16, true); lamp = NewPart("own_stl_lamp", 16, true); flame = NewPart("rs_wm_core", 16, false, 0xffd27a); glow = NewLight(0xffb45a, false);
            for (int k = 0; k < 3; k++) brass[k] = NewPart(k == 0 ? "own_mk_w1" : k == 1 ? "own_mk_w2" : "own_mk_w5", 10, true); for (int k = 0; k < goods.Length; k++) goods[k] = NewPart("own_mk_" + k, 60, true);
        }
        protected override string Hook => Nth == 0 ? "stall" : "stall2"; public override string Title => "Рынок"; protected override string Kind => Marketstall.KIND; protected override double[][] Ins => Marketstall.GATES; protected override double[][] Road(int gate, int place, out double far) => Marketstall.Way(gate, place, out far); protected override int Youngest => Marketstall.KIDS;
        protected override bool Fronts => true; protected override double Aslant => Marketstall.SLANT; protected override double Lift(double u, double v) => Marketstall.Lift(u, v); protected override double Opens => 220; protected override int Wanted(int free) => Math.Max(2, Math.Min(Marketstall.ADULTS, free / 2)); protected override double Seated(Actor a) => a.H != null ? a.Rise * Marketstall.STEP : 0;
        protected override int Vacant(bool kid) { for (int k = kid ? Marketstall.ADULTS : 0; k < (kid ? Marketstall.SEATS : Marketstall.ADULTS); k++) if (seats[k] == null) return k; return -1; }
        static double Face(double u, double v) => Math.Atan2(-u * .6, .10 - v); static double Sized(Actor a) => a.H != null ? CHILD : 1;
        protected override void Put(Actor a) { var p = a.Host ? Marketstall.SELLER : Marketstall.WAITS[a.K]; a.U = p[0]; a.V = p[1]; a.Rise = 0; a.Rot = dir + (a.Host ? 0 : Face(p[0], p[1])); a.St = a.Host ? "stand" : "wait"; a.Stays = 1 + (int)(Rand() * 2); }
        protected override void Begins() { Clean(); } protected override void Ends() { Clean(); glow.On = false; }
        protected override void Freed(Actor a) { if (a.K >= 0) Empty(bags[a.K]); if (a == Who || a == Lead) { Who = null; Clears(); Show = "none"; ShowT = 0; } }
        static void Empty(Bag b) { b.In.Clear(); b.On = b.Fade = 0; b.Got = b.Leg = 0; }
        void Clears() { flies.Clear(); Scale.Clear(); stage = 0; hand = -1; todo.Clear(); laid = 0; shake = 0; told = false; }
        void Clean() { Clears(); foreach (var b in bags) Empty(b); Show = "none"; ShowT = 0; Who = null; Done = Neat = 0; Mine = again = false; claps = 0; }
        public bool Hosted => Lead != null && Lead.St == "stand"; public int Waiting { get { int n = 0; foreach (var a in Actors) if (a.St == "wait") n++; return n; } }

        // ---- the player
        // the player weighs from now on, a turn of so many buyers begins. now: nobody has seen yet how it stood
        public void Play(bool now = false) { if (!On) return; if (Mine && Show is not ("none" or "over") && !now) return; if (now) { foreach (var a in Actors) if (!a.Host && a.St != "wait" && a.St != "way" && a.St != "come") Put(a); Clean(); ShowT = 9; } else if (Show == "over") { Show = "none"; ShowT = 0; } else if (Show == "weigh" && !Mine) { stage = 0; if (hand >= 0) { Starts(Goal.Home, hand, source[0], Marketstall.TOP, source[1]); hand = -1; } todo.Clear(); } Mine = true; again = true; if (!now && Show != "none") { again = false; Done = Neat = 0; } }
        public void Quit() { if (Mine && Show == "weigh") Plans(); Mine = false; again = false; }
        public bool Serves => Mine && Show == "weigh" && Hosted; public bool Takes1 => Serves && Scale.Pan.Count > 0 && Scale.Coming.Count == 0;
        // a piece of a kind goes into the pan, from the place nearest to x; false: it holds no more
        public bool Send(int kind, double x, int row = 1)
        {
            if (!Serves) return false; if (!Scale.Send(kind, Marketstall.PAN - .006, out var p)) { Beep(262, .14, .012, "triangle", 220); return false; } var from = Marketstall.Goods(kind, x, row); flies.Add(new Fly { To = Goal.Pan, Kind = kind, P = p, X = from[0], Y = Marketstall.TOP + .030, Z = from[1] }); told = false; Beep(620, .05, .010, "sine", 820); return true;
        }
        public bool Return() { if (!Takes1 || !Scale.Back(out var p)) return false; var at = Dish(1); Starts(Goal.Home, p.Kind, at[0] + p.X, at[1] + p.Y - Weighing.SIZES[p.Kind], at[2] + p.Z); told = false; Beep(520, .06, .010, "sine", 400); return true; }
        void Starts(Goal to, int kind, double x, double y, double z, double later = 0) => flies.Add(new Fly { To = to, Kind = kind, X = x, Y = y, Z = z, T = -later });

        // ---- the scales: where a pan hangs (1: the goods, −1: the weights): its floor
        double[] Arm(int side, double tilt) => new[] { Marketstall.SCALEX + side * Marketstall.ARM * Math.Cos(tilt), Marketstall.TOP + Marketstall.PIVOT - side * Marketstall.ARM * Math.Sin(tilt) - .011, Marketstall.SCALEZ };
        public double[] Dish(int side) { var p = Arm(side, Scale.Tilt); p[1] -= Marketstall.CORD; return p; }
        static double[] Slot(int k, int n) { double w = 2 * Math.PI * k / Math.Max(1, n) + .5, r = n < 2 ? 0 : n == 2 ? .023 : .030; return new[] { r * Math.Cos(w), r * Math.Sin(w) }; }
        static readonly double[] CHEST = { Marketstall.SCALEX - .03, Marketstall.TOP + .024, .050 };      // where the weights stand when nobody needs them
        double[] Ends1(Fly f)
        {
            switch (f.To)
            {
                case Goal.Pan: { var d = Dish(1); return new[] { d[0] + f.P.X, d[1] + f.P.Y - Weighing.SIZES[f.Kind], d[2] + f.P.Z }; }
                case Goal.Brass: { var d = Dish(-1); var s = Slot(f.Seat, Scale.Brass.Count); return new[] { d[0] + s[0], d[1], d[2] + s[1] }; }
                case Goal.Bag: { var b = Bagged(seats[f.Seat], out _, out double size); return new[] { b[0] + f.P.X * size, b[1] + (.006 + f.P.Y - Weighing.SIZES[f.Kind]) * size, b[2] + f.P.Z * size }; }
                case Goal.Chest: return CHEST; default: { var g = Marketstall.Goods(f.Kind, f.X); return new[] { g[0], Marketstall.TOP + .010, g[1] }; }
            }
        }

        // ---- what goes on
        protected override void Goes(double dt)
        {
            ShowT += dt; if (shake > 0) shake -= dt; Scale.Calmly = Reduced; Scale.Update(dt); for (int k = 0; k < flies.Count; k++)
            {
                var f = flies[k]; f.T += dt; if (f.T < FLIES) continue; if (f.To == Goal.Pan && !(Scale.Coming.Count > 0 && Scale.Coming[0].Equals(f.P))) { f.T = FLIES; continue; } flies.RemoveAt(k--); switch (f.To) { case Goal.Pan: Scale.Land(); Hiss(620, 320, .06, .012, .9); Beep(1180 - 120 * f.Kind, .05, .006, "triangle"); break; case Goal.Brass: Scale.Lay(f.Kind); laid++; Beep(1560 - 90 * f.Kind, .10, .010, "triangle", 1480); break; case Goal.Bag: bags[f.Seat].In.Add(f.P); Hiss(500, 260, .05, .010, .8); break; case Goal.Home: Hiss(560, 300, .05, .008, .8); break; }
            }
            if (!Hosted && Show != "none") { if (Show is not "over") return; } switch (Show)
            {
                case "none": if (!Hosted || Left <= 0 || Waiting == 0 || ShowT < (Mine ? .5 : 2.5) || flies.Count > 0) break; if (again || Done >= Weighing.BUYERS) { Done = Neat = 0; again = false; } Next(); break;
                case "call": if (Who == null) { Show = "none"; ShowT = 0; break; } if (Who.St != "buy" || bags[Who.K].On < 1 || flies.Count > 0) break; Scale.Ask(Done, Rand); laid = 0; told = false; Show = "ask"; ShowT = 0; for (int k = 0; k < Scale.Brass.Count; k++) flies.Add(new Fly { To = Goal.Brass, Kind = Scale.Brass[k], Seat = k, X = CHEST[0], Y = CHEST[1], Z = CHEST[2], T = -.55 - LAYS * k }); Beep(494, .11, .012, "triangle"); Beep(659, .18, .012, "triangle", 0, .11); if (!Mine && !Watched && Nth == 0 && Done == 0) Tell("stall", "На рынке открыли торговлю: соседи приходят с корзинами"); break;
                case "ask": if (laid < Scale.Brass.Count) break; Show = "weigh"; ShowT = 0; if (!Mine) Plans(); break;
                case "weigh":
                    if (!Mine) Sells(dt); if (Scale.Right) { Show = "right"; ShowT = 0; Done++; bool neat = !Scale.Spoilt; if (neat) Neat++; if (Mine) { Book.Serve(); Served?.Invoke(neat); } claps = .1; Beep(659, .14, .014, "sine"); Beep(880, .14, .014, "sine", 0, .11); Beep(1109, .32, .013, "sine", 0, .22); break; }
                    if (Scale.Level && !told) { told = true; shake = SHAKES; Beep(330, .14, .016, "triangle", 262); Beep(262, .22, .014, "triangle", 220, .15); } break;
                case "right": if (ShowT >= NODS) Packs(); break;
                case "pack": if (flies.Count > 0 || ShowT < .2) break; { var a = Who; Who = null; if (a != null) { bags[a.K].Got++; bags[a.K].Leg = 0; a.St = "back"; a.T = 0; } Scale.Clear(); if (Done >= Weighing.BUYERS) { Show = "over"; ShowT = 0; claps = .1; if (Mine) { Ended?.Invoke(Neat, Done); } Beep(523, .22, .011, "triangle"); Beep(659, .22, .011, "triangle", 0, .1); Beep(784, .40, .011, "triangle", 0, .2); } else { Show = "none"; ShowT = Mine ? .2 : 0; } } break;
                case "over": if (again && flies.Count == 0) { Show = "none"; ShowT = 0; break; } if (ShowT < (Mine ? CLAPS + WAITS : CLAPS)) break; Mine = false; Show = "none"; ShowT = 0; break;
            }
            if ((Show == "right" || Show == "over" && ShowT < CLAPS - .5) && Waiting > 0 && (claps -= dt) <= 0) { claps = .05 + .32 / Math.Max(2, Waiting) * Rand(); double f = 1050 + Rand() * 700; Hiss(f, f * .8, .022, .014 * (.6 + .6 * Rand()), .9); }
        }
        // whoever was served least steps up
        void Next()
        {
            Actor best = null; int n = 0; foreach (var a in Actors) { if (a.St != "wait") continue; int g = bags[a.K].Got; if (best == null || g < bags[best.K].Got) { best = a; n = 1; } else if (g == bags[best.K].Got && Rand() * ++n < 1) best = a; } if (best == null) { ShowT = 0; return; } Who = best; best.St = "go"; best.T = 0; bags[best.K].Leg = 0; Show = "call"; ShowT = 0;
        }
        void Packs()
        {
            Show = "pack"; ShowT = 0; if (Who == null) return; var b = bags[Who.K]; b.In.Clear(); b.Fade = 0; var at = Dish(1); var inside = new List<Weighing.Piece>(); int n = 0; var L = new List<Weighing.Piece>(Scale.Pan); L.Sort((p, q) => Weighing.POUNDS[q.Kind].CompareTo(Weighing.POUNDS[p.Kind])); foreach (var p in L) { var to = Weighing.Place(p.Kind, .046, inside); inside.Add(to); flies.Add(new Fly { To = Goal.Bag, Kind = p.Kind, Seat = Who.K, P = to, X = at[0] + p.X, Y = at[1] + p.Y - Weighing.SIZES[p.Kind], Z = at[2] + p.Z, T = -.13 * n++ }); }
            var w = Dish(-1); for (int k = 0; k < Scale.Brass.Count; k++) { var s = Slot(k, Scale.Brass.Count); Starts(Goal.Chest, Scale.Brass[k], w[0] + s[0], w[1], w[2] + s[1], .10 * k); } Scale.Lift();
        }

        // ---- the seller by themselves: what is wanted is fetched piece by piece
        void Plans() { todo.Clear(); stage = 0; hand = -1; var have = new int[Weighing.ALL]; foreach (var p in Scale.Pan) have[p.Kind]++; foreach (var p in Scale.Coming) have[p.Kind]++; bool over = false; for (int k = 0; k < Weighing.ALL; k++) if (have[k] > Scale.Plan[k]) over = true; if (over) { while (Scale.Coming.Count > 0) { flies.RemoveAll(f => f.To == Goal.Pan); Scale.Coming.Clear(); } while (Scale.Back(out var p)) { var at = Dish(1); Starts(Goal.Home, p.Kind, at[0] + p.X, at[1] + p.Y - Weighing.SIZES[p.Kind], at[2] + p.Z); } Array.Clear(have, 0, have.Length); } for (int k = Weighing.ALL - 1; k >= 0; k--) for (int n = have[k]; n < Scale.Plan[k]; n++) todo.Add(k); }
        static double Beside(double x) => Math.Max(-.46, Math.Min(.46, x));
        void Sells(double dt)
        {
            var a = Lead; if (a == null || flies.Count > 0 && stage == 0) return; switch (stage)
            {
                case 0: if (todo.Count == 0) return; source = Marketstall.Goods(todo[0], a.U, 0); stage = 1; break;
                case 1: if (Go(a, Beside(source[0]), Marketstall.SELLER[1], dt, WALKS * .9)) { stage = 2; work = 0; hand = todo[0]; Beep(560, .05, .008, "sine", 720); } break;
                case 2: Turned(a, 0, dt, 9); if ((work += dt) >= PICKS) stage = 3; break;
                case 3: if (Go(a, Marketstall.SCALEX + Marketstall.ARM, Marketstall.SELLER[1], dt, WALKS * .9)) { stage = 4; work = 0; } break;
                case 4: Turned(a, 0, dt, 9); if ((work += dt) < .18) break; { Held1(a, out double x, out double y, out double z); if (Scale.Send(hand, Marketstall.PAN - .006, out var p)) flies.Add(new Fly { To = Goal.Pan, Kind = hand, P = p, X = x, Y = y, Z = z }); hand = -1; todo.RemoveAt(0); stage = 0; } break;
            }
        }
        // what the seller carries: from the goods into the hands
        void Held1(Actor a, out double x, out double y, out double z) { double yaw = a.Rot - dir, c = Math.Cos(yaw), s = Math.Sin(yaw); x = a.U + .118 * s; y = Marketstall.DECK + .205; z = a.V + .118 * c; if (stage == 2 && source != null) { double k = SStep(0, 1, work / PICKS); x = source[0] + (x - source[0]) * k; y = Marketstall.TOP + .010 + (y - Marketstall.TOP - .010) * k + .05 * Math.Sin(Math.PI * k); z = source[1] + (z - source[1]) * k; } }

        // ---- each of them
        protected override void Acts(Actor a, double dt) { if (a.Host) Keeps1(a, dt); else Buys(a, dt); }
        void Keeps1(Actor a, double dt)
        {
            double hop = 0; switch (a.St)
            {
                case "come": if (Along(a, dt, false)) { a.St = "stand"; a.T = 0; } break;
                case "stand":
                    if (stage > 0) break; Go(a, Show == "weigh" && !Mine ? Marketstall.SCALEX + Marketstall.ARM * .6 : Marketstall.SELLER[0], Marketstall.SELLER[1], dt, WALKS * .8); { double to = Who != null ? Math.Atan2(Who.U - a.U, Who.V - a.V) * .8 : .25 * Math.Sin(clock * .45); if (Show == "weigh" && Mine) to = Math.Atan2(Dish(1)[0] - a.U, .4); Turned(a, to, dt, 5); } if (!Reduced && Show == "over" && ShowT < CLAPS - .5) hop = Math.Abs(Math.Sin(clock * 7)) * .012;
                    if (Left <= 0 && Show == "none" && ShowT > 2 && Actors.Count == 1) Leaves(a); break;
                case "out": if (Along(a, dt, true)) { Frees(a); return; } break;
            }
            Rise(a, hop); if (a.H == null) a.F.RotX = 0;
        }
        void Buys(Actor a, double dt)
        {
            var b = bags[a.K]; bool kid = a.H != null; var spot = Marketstall.WAITS[a.K]; var at = kid ? Marketstall.CHILD : Marketstall.BUYER; double hop = 0; if (b.Fade > 0 && (b.Fade += dt / .35) >= 1) { b.In.Clear(); b.Fade = 0; } bool up = a.St == "buy" || a.St == "go" && b.Leg > 0 || a.St == "back" && b.Leg == 0; if (kid) a.Rise = Math.Max(0, Math.Min(1, a.Rise + (up ? dt : -dt) / .38)); switch (a.St)
            {
                case "come": if (Along(a, dt, false)) { a.St = "wait"; a.T = 0; a.Stays = 1 + (int)(Rand() * 2); } break;
                case "wait":
                    Go(a, spot[0], spot[1], dt, WALKS); { double to = Face(a.U, a.V); if (Who != null && Show is "ask" or "right" or "call" && Who != null) to = Math.Atan2(Who.U - a.U, Who.V - a.V - .12); to += .10 * Math.Sin(clock * .55 + a.Ph * 3); Turned(a, to, dt, 4); } if (!Reduced && Show == "over" && ShowT < CLAPS - .5) hop = Math.Abs(Math.Sin(clock * 7.4 + a.Ph * 2)) * (kid ? .040 : .012);
                    if (!Watched && (b.Got > 0 || Left <= 0) && a.T > .6 && Show is "none" or "call" or "over" && !Watched || Lead == null && a.T > 3 || Wet > .5 && !Watched) Leaves(a); break;
                case "go": if (b.In.Count > 0 && b.Fade <= 0) b.Fade = 1e-3; if (b.Leg == 0) { if (Go(a, at[0], .612, dt, WALKS)) b.Leg = 1; } else if (Go(a, at[0], at[1], dt, WALKS * (kid ? .5 : .8))) { a.St = "buy"; a.T = 0; } break;
                case "buy": Turned(a, Math.PI + (a == Who && shake > 0 && !Reduced ? .34 * Math.Sin((SHAKES - shake) * 12) * Math.Min(1, shake * 2) : .05 * Math.Sin(clock * .7)), dt, shake > 0 ? 16 : 7); b.On = Math.Min(1, b.On + dt / .45); if (!Reduced && Show == "right") hop = Math.Abs(Math.Sin(ShowT * 8)) * (kid ? .035 : .016); break;
                case "back": if (b.On > 0) { b.On = Math.Max(0, b.On - dt / .45); Turned(a, Math.PI, dt, 7); break; } if (b.Leg == 0) { if (Go(a, at[0], .612, dt, WALKS * .8)) b.Leg = 1; } else if (Go(a, spot[0], spot[1], dt, WALKS)) { a.St = "wait"; a.T = 0; } break;
                case "out": if (Along(a, dt, true)) { Frees(a); return; } break;
            }
            Rise(a, hop); if (a.H == null) a.F.RotX = 0;
        }

        // ---- the baskets: on the arm, or on the counter; yaw: how it is turned, size: a child's is smaller
        double[] Bagged(Actor a, out double yaw, out double size)
        {
            double k = a != null ? Sized(a) : 1; size = a != null && a.H != null ? .80 : 1; yaw = 0; if (a == null) return new[] { Marketstall.BAG[0], Marketstall.TOP, Marketstall.BAG[1] }; var b = bags[a.K]; yaw = a.Rot - dir; double c = Math.Cos(yaw), s = Math.Sin(yaw), y = Lift(a.U, a.V) + Seated(a) + .108 * k, x = a.U + .112 * k * s, z = a.V + .112 * k * c; if (b.On <= 0) return new[] { x, y, z };
            double e = SStep(0, 1, b.On); var to = a.H != null ? Marketstall.KIDBAG : Marketstall.BAG; return new[] { x + (to[0] - x) * e, y + (Marketstall.TOP - y) * e + .07 * Math.Sin(Math.PI * e), z + (to[1] - z) * e };
        }

        // ---- what is drawn
        double counts; List<Building> courts = new List<Building>();
        void Scales(double x0, double yy, double z0, double tilt)
        {
            double wx = cx, wy = y0, wz = cz, d0 = dir; cx = x0; y0 = yy; cz = z0; dir = Marketstall.SLANT; Out(Marketstall.SCALEX, Marketstall.SCALEZ, out double x, out double z); foot.Put(M4.T(x, y0 + Marketstall.TOP, z), M4.RY(dir)); beam.Put(M4.T(x, y0 + Marketstall.TOP + Marketstall.PIVOT, z), M4.RY(dir), M4.RZ(-tilt)); foreach (int s in new[] { -1, 1 }) { var p = Arm(s, tilt); Out(p[0], p[2], out x, out z); pan.Put(M4.T(x, y0 + p[1], z), M4.RY(dir + s * .35), M4.RZ(Reduced ? 0 : -.10 * Scale.Spin * .2)); } cx = wx; y0 = wy; cz = wz; dir = d0;
        }
        protected override void Always(double dt)
        {
            glow.On = false; if (Nth != 0) return; if ((counts -= dt) <= 0) { counts = 1; courts = Courts(); } double ax = cx, ay = y0, az = cz, ad = dir, eve = EveNow; foreach (var b in courts)
            {
                var o = Evening.Origin(land, b.I, b.J); if (!At(b) && !(Mate is Marketlife m && m.At(b))) Scales(o[0], o[1], o[2], 0); cx = o[0]; y0 = o[1]; cz = o[2]; dir = Marketstall.SLANT; Out(Marketstall.BOXX, Marketstall.BOXZ, out double x, out double z); box.Put(M4.T(x, y0 + Marketstall.DECK, z), M4.RY(dir + .05));
                foreach (int s in new[] { -1, 1 }) { double sway = Reduced ? 0 : .035 * Math.Sin(clock * 1.2 + s + cx); Out(s * .400, .300, out x, out z); lamp.Put(M4.T(x, y0 + .955, z), M4.RY(.5 + s), M4.RX(sway), M4.S(1.25, 1.25, 1.25)); if (eve > .30) flame.Put(M4.T(x, y0 + .955, z), M4.RY(.5 + s), M4.RX(sway), M4.S(1.25, 1.25, 1.25)); }
            }
            cx = ax; y0 = ay; cz = az; dir = ad;
        }
        void Piece1(int kind, double u, double y, double v, double turn, double size) { Out(u, v, out double x, out double z); goods[kind].Put(M4.T(x, y0 + y, z), M4.RY(turn + dir), M4.S(size, size, size)); }
        void Brass1(int pounds, double u, double y, double v) { Out(u, v, out double x, out double z); brass[pounds == 1 ? 0 : pounds == 2 ? 1 : 2].Put(M4.T(x, y0 + y, z), M4.RY(pounds)); }
        protected override void Things(double dt)
        {
            Scales(cx, y0, cz, Scale.Tilt); var d = Dish(1); foreach (var p in Scale.Pan) Piece1(p.Kind, d[0] + p.X, d[1] + p.Y - Weighing.SIZES[p.Kind], d[2] + p.Z, p.Turn, 1); var w = Dish(-1); if (!Scale.Lifted) for (int k = 0; k < Math.Min(laid, Scale.Brass.Count); k++) { var s = Slot(k, Scale.Brass.Count); Brass1(Scale.Brass[k], w[0] + s[0], w[1], w[2] + s[1]); }
            foreach (var f in flies)
            {
                if (f.T < 0 && f.To == Goal.Brass) continue; double q = Math.Max(0, Math.Min(1, f.T / FLIES)), e = q * q * (3 - 2 * q); var to = Ends1(f); double top = Math.Max(f.Y, to[1]) + (f.To is Goal.Pan or Goal.Bag ? .090 : .060), x = f.X + (to[0] - f.X) * e, z = f.Z + (to[2] - f.Z) * e, y = f.Y + (to[1] - f.Y) * e + 4 * q * (1 - q) * Math.Max(0, top - (f.Y + to[1]) / 2), size = f.To == Goal.Home ? 1 - SStep(.8, 1, q) : f.To == Goal.Chest ? 1 - SStep(.75, 1, q) : f.To == Goal.Pan ? .6 + .4 * SStep(0, .25, q) : f.To == Goal.Bag && seats[f.Seat] is Actor o && o.H != null ? 1 - .2 * e : 1; if (size < .02) continue;
                if (f.To is Goal.Brass or Goal.Chest) { if (f.To == Goal.Chest && size < 1) continue; Brass1(f.Kind, x, y, z); } else Piece1(f.Kind, x, y, z, f.P.Turn * e, size);
            }
            foreach (var a in Actors)
            {
                if (a.Host || a.St == "way") continue; var at = Bagged(a, out double yaw, out double size); var b = bags[a.K]; Out(at[0], at[2], out double x, out double z); basket.Put(M4.T(x, y0 + at[1], z), M4.RY(yaw + dir), M4.S(size, size, size)); double left = 1 - b.Fade, c = Math.Cos(b.On > 0 ? 0 : yaw), s = Math.Sin(b.On > 0 ? 0 : yaw); foreach (var p in b.In) { double k = size * left; Piece1(p.Kind, at[0] + (p.X * c + p.Z * s) * size, at[1] + (.006 + p.Y - Weighing.SIZES[p.Kind]) * size, at[2] + (-p.X * s + p.Z * c) * size, p.Turn + (b.On > 0 ? 0 : yaw), k); }
            }
            if (hand >= 0 && Lead != null) { Held1(Lead, out double x, out double y, out double z); Piece1(hand, x, y, z, Lead.Rot - dir, 1); }
            double eve = EveNow; if (eve > .35) { glow.On = true; glow.Walks = Watched; glow.Far = Watched ? 2.8 : 1.8; Out(.10, .30, out double x, out double z); glow.X = x; glow.Y = y0 + .86; glow.Z = z; glow.Power = SStep(.35, .75, eve) * (Watched ? 1.7 : 1.1); }
        }

        // ---- how they stand and where their hands are
        public override void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(f); if (a == null || a.St == "way") return; stance = Figure.Stance.Stand; hands = a == Who && Show is "ask" && ShowT < 2.2 ? Figure.Hands.Talk : Figure.Hands.Down; }
        public override void Pose(Kids.Kid h, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(h); if (a == null || a.St == "way") return; stance = Figure.Stance.Stand; hands = a == Who && Show is "ask" && ShowT < 2.2 ? Figure.Hands.Talk : a == Who && Show == "right" ? Figure.Hands.Up : Figure.Hands.Down; }
        public override void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left) { right = left = null; var a = Of(f); if (a != null) Grasps(a, ref right, ref left); }
        public override void Grasp(Kids.Kid h, out Grips.At? right, out Grips.At? left) { right = left = null; var a = Of(h); if (a != null) Grasps(a, ref right, ref left); }
        void Grasps(Actor a, ref Grips.At? right, ref Grips.At? left)
        {
            if (a.St == "way") return; if (a.Host)
            {
                if (hand >= 0) { double k = stage == 2 ? SStep(.3, 1, work / PICKS) : 1, r = Weighing.SIZES[hand] * .9; right = new Grips.At(-.079 + (.079 - r) * k, .30 - .070 * k, .150 - .032 * k); left = new Grips.At(.079 - (.079 - r) * k, .30 - .070 * k, .150 - .032 * k); return; }
                if (Show == "over" && ShowT < CLAPS - .5 || Show == "right" && Mine) { double c = .012 + .040 * Math.Abs(Math.Sin(clock * 8.3)); right = new Grips.At(-c, .262, .118); left = new Grips.At(c, .262, .118); } else if (a.St == "stand" && stage == 0) { double e = Math.Cos(a.Rot - dir); if (e > .9) { right = new Grips.At(-.088, .372, .112); left = new Grips.At(.088, .372, .112); } } return;      // the hands lie on the counter's edge
            }
            var b = bags[a.K]; if (b.On < .45) { double size = a.H != null ? .8 / CHILD : 1, e = SStep(0, .45, b.On); right = new Grips.At(-.048 * size, .150 + .10 * e, .112 + .05 * e); left = new Grips.At(.048 * size, .150 + .10 * e, .112 + .05 * e); return; }
            if (a == Who && Show == "right") { double c = .012 + .040 * Math.Abs(Math.Sin(clock * 8.5 + a.Ph * 5)); right = new Grips.At(-c, .262, .118); left = new Grips.At(c, .262, .118); }
        }

        // ---- what is said
        public override string Says(Folk.Person f) { var a = Of(f); return a == null ? null : Words3(a); }
        public override string Says(Kids.Kid h) { var a = Of(h); return a == null ? null : Words3(a); }
        string Words3(Actor a)
        {
            if (a.St == "out") return "идёт с рынка домой"; if (a.Host) return a.St is "way" or "come" ? "идёт на рынок торговать" : Show is "ask" or "weigh" ? "взвешивает покупку" : "стоит за прилавком"; if (a.St is "way" or "come") return "идёт на рынок с корзиной"; if (a == Who) return Show is "ask" or "weigh" ? "ждёт у весов свою покупку" : Show is "right" or "pack" ? "складывает покупку в корзину" : "подходит к прилавку"; return bags[a.K].Got > 0 ? "разглядывает покупку" : "ждёт своей очереди на рынке";
        }
        public bool Wishes => Show is "ask" or "weigh" && Who != null;
        public string Buyer => Who == null ? "" : Called(Who);
        // under the name while the player looks on; at: 1, those who wait
        public string Tells(int at)
        {
            if (!On || Actors.Count == 0) return Wet >= .3 ? "В дождь прилавки пусты" : "Здесь тихо: соседи заняты, торговля начнётся позже"; if (at == 1) { var here = Actors.FindAll(a => !a.Host && a.St is "wait" or "back"); if (here.Count == 0) return "Очереди нет"; var s = Called(here[0]); for (int k = 1; k < here.Count && k < 3; k++) s += (k == here.Count - 1 ? " и " : ", ") + Called(here[k]); if (here.Count > 3) s += " и ещё " + (here.Count - 3); return s + (here.Count == 1 ? " " + Words3(here[0]) : ": пришли за покупками"); }
            if (!Hosted) return "Продавец скоро подойдёт"; switch (Show)
            {
                case "call": return (Who != null ? Called(Who) : "Сосед") + " подходит к прилавку"; case "ask": return Mine ? Scale.Weigh : Called(Who) + " называет, что нужно"; case "weigh": return Mine ? Scale.Hint : Called(Lead) + " взвешивает покупку"; case "right": case "pack": return Mine ? "Ровно! Покупка в корзине" : "Весы сошлись"; case "over": return Mine ? "Покупателей: " + Done + ", с первого раза: " + Neat : "Торговля идёт хорошо"; default: return Waiting > 0 ? "Сейчас подойдёт следующий" : "Покупателей пока нет";
            }
        }
    }
}
