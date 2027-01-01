// Step U1251: dinner for everybody in the festive grove (places, dishes and wishes: Core/Grovetable, models: Core/Groveware). Somebody is the host and stands at the head of the two tables; neighbours and children sit down, one after
// another says in a riddle what they would like, and it is passed to them; they eat, drink, lift their mugs to the host's toast and talk, then the tables are laid again. When the player comes (Runtime/GrovePanel) the player is the host:
// takes a pie, a mug or a bun from the table and gives it to whoever asks. Nothing is paid for it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Grovelife : Squarelife
    {
        public const double FIRST = 27, THINKS = 3.2, PASSES = .78, THANKS = 1.1, TOASTS = 5.4, TALKS = 11, WAITS = 14, SIPS = 2.9, SHAKES = 1.3; public const int BITES = 5, ASKS = 8;      // seconds: until it begins for the first time, a wish is heard, something is passed, … ; a helping is eaten in so many bites; so many wishes in one dinner at most
        // the show: none (the tables are laid), ask, pass, thanks, toast, over, clear
        public string Show { get; private set; } = "none"; public double ShowT { get; private set; } public Actor Who { get; private set; } public int Want { get; private set; } = -1; public int Missed { get; private set; } public int Asked { get; private set; } public int Guessed { get; private set; } public int Dinners { get; private set; } public int Toast { get; private set; }
        public bool Mine { get; private set; } public event Action<bool> Gave; public event Action<int, int> Ended;      // the player is the host; a guest has got what they wished (at once?), a dinner of the player's is over: guessed at once, asked
        sealed class Helping { public int Kind = -1, Bites, Nth; public double Sip = -1, Wait, Age; } readonly Helping[] has = new Helping[Grovetable.SEATS]; readonly bool[] had = new bool[Grovetable.SEATS];
        sealed class Move { public int Kind, Seat, Nth; public double X, Y, Z, T; } readonly List<Move> moves = new List<Move>();      // Seat −1: back to where it came from
        public int Held { get; private set; } = -1; double hx, hy, hz, shake, chime; bool again; int line, opener, fruit; readonly int[] used = new int[Grovefare.ALL]; readonly List<int> bag = new List<int>();
        readonly Part bench, stool, blue, red, spoon; readonly Part[] food; readonly Light glow;

        public Grovelife(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids, int nth = 0) : base(land, lands, sites, folk, kids, nth, Grovetable.SEATS, Grovetable.GATES.Length, 1263)
        {
            Cool = FIRST + nth * 43; for (int k = 0; k < has.Length; k++) has[k] = new Helping(); bench = NewPart("own_gv_bench", 32, true); stool = NewPart("own_gv_stool", 32, true); blue = NewPart("own_gv_plate0", 32, false); red = NewPart("own_gv_plate1", 32, false); spoon = NewPart("own_bd_spoon", 16, false);
            food = new Part[Grovefare.ALL + 1]; for (int k = 0; k < Grovefare.ALL; k++) food[k] = NewPart("own_gv_" + k, 20, true); food[Grovefare.ALL] = NewPart("own_gv_2b", 20, true); glow = NewLight(0xffb45a, false);
        }
        protected override string Hook => Nth == 0 ? "dinner" : "dinner2"; public override string Title => "Праздничная роща"; protected override string Kind => Grovetable.KIND; protected override double[][] Ins => Grovetable.GATES; protected override double[][] Road(int gate, int place, out double far) => Grovetable.Way(gate, place, out far);
        protected override int Youngest => Grovetable.KIDS; protected override bool Fronts => true; protected override double Lift(double u, double v) => Grovetable.Lift(u, v); protected override double Opens => 200; protected override int Wanted(int free) => Math.Max(4, Math.Min(Grovetable.ADULTS, free / 2));
        static double High(Actor a) => a.H != null ? Grovetable.KIDSIT : Grovetable.SITS; protected override double Seated(Actor a) => a.Rise * High(a);

        static readonly int[] ADULTS = { 0, 1, 3, 2, 5, 4, 7, 6 }, SMALL = { 8, 9, 10, 11 };
        protected override int Vacant(bool kid) { foreach (int k in kid ? SMALL : ADULTS) if (seats[k] == null) return k; return -1; }
        public int Dining { get { int n = 0; foreach (var a in Actors) if (a.St == "dine") n++; return n; } }
        public bool Hosted => Lead != null && Lead.St == "stand";
        protected override void Put(Actor a) { if (a.Host) { a.U = Grovetable.HOST[0]; a.V = Grovetable.HOST[1]; a.Rot = 0; a.St = "stand"; return; } var s = Grovetable.SEAT[a.K]; a.U = s[0]; a.V = s[1]; a.Rise = 1; a.St = "dine"; a.Rot = Grovetable.Facing(a.K); a.Stays = 1 + (int)(Rand() * 3); }
        protected override void Begins() { Clean(); Dinners = 0; Mine = again = false; } protected override void Ends() { Clean(); Mine = false; glow.On = false; }
        protected override void Freed(Actor a) { if (a.K >= 0) { has[a.K].Kind = -1; had[a.K] = false; } if (a == Who) { Who = null; if (Show is "ask" or "thanks") Next(); } if (a == Lead && Show != "none") { foreach (var h in has) h.Kind = -1; moves.Clear(); Show = "none"; ShowT = 0; Who = null; } }
        void Clean() { Show = "none"; ShowT = 0; Who = null; Want = -1; Held = -1; moves.Clear(); Asked = Guessed = Missed = 0; shake = 0; foreach (var h in has) { h.Kind = -1; h.Sip = -1; } Array.Clear(had, 0, had.Length); }

        // ---- the player
        // the player is the host from now on, a dinner begins. now: nobody has seen yet how it stood
        public void Play(bool now = false) { if (!On) return; if (Mine && Show is "ask" or "pass" or "thanks" && !now) return; Mine = true; again = true; if (now) { Clean(); ShowT = 9; } else if (Show is "ask" or "pass" or "thanks" or "toast" or "over") Clears(); }
        public void Quit() { Mine = false; again = false; if (Held >= 0) Drop(); }
        public bool Asks => Mine && Show == "ask" && Who != null && shake <= 0;
        // something is taken from the table and carried about; where it is, in the building's frame
        public void Carry(int kind, double x, double y, double z) { if (kind != Held) { Held = kind; if (kind == Grovefare.FRUIT) fruit++; Beep(740, .05, .012, "sine", 900); } hx = x; hy = y; hz = z; }
        public void Drop() { if (Held < 0) return; moves.Add(new Move { Kind = Held, Seat = -1, Nth = fruit & 1, X = hx, Y = hy, Z = hz }); Held = -1; }
        // given to somebody: 1 that was the wish, 0 it was not, −1 they asked for nothing
        public int Give(int kind, int seat)
        {
            if (Held != kind) { var d = Grovefare.DISH[kind]; if (kind == Grovefare.FRUIT) fruit++; Held = kind; hx = d[0]; hy = d[1]; hz = d[2]; } if (!Asks || Who.K != seat) { Drop(); return -1; } if (kind != Want) { Missed++; shake = SHAKES; Drop(); Beep(330, .14, .018, "triangle", 262); Beep(262, .22, .016, "triangle", 220, .15); return 0; }
            if (Missed == 0) Guessed++; Passed(hx, hy, hz); Held = -1; Gave?.Invoke(Missed == 0); return 1;
        }

        // ---- the dinner
        void Passed(double x, double y, double z) { moves.Add(new Move { Kind = Want, Seat = Who.K, Nth = fruit & 1, X = x, Y = y, Z = z }); Show = "pass"; ShowT = 0; Hiss(500, 1100, .22, .008, .8); }
        void Next()
        {
            Who = null; Want = -1; Missed = 0; shake = 0; ShowT = 0; if (Held >= 0) Drop(); if (Asked < ASKS) { int n = 0; foreach (var a in Actors) if (a.St == "dine" && !had[a.K] && Rand() * ++n < 1) Who = a; } if (Who == null) { if (Asked == 0) { Show = "none"; return; } Show = "toast"; Toast = (Toast + 1) % Grovefare.TOASTS.Length; chime = 0; if (Mine) Ended?.Invoke(Guessed, Asked); return; }
            had[Who.K] = true; Asked++; if (bag.Count == 0) { for (int k = 0; k < Grovefare.ALL; k++) bag.Insert((int)(Rand() * (bag.Count + 1)), k); } Want = bag[bag.Count - 1]; bag.RemoveAt(bag.Count - 1); var W = Grovefare.WISHES[Want]; line = (used[Want]++ + Nth * 2 + Want) % (W.Length - 1); opener = (int)(Rand() * 2); Show = "ask"; Beep(494, .11, .014, "triangle"); Beep(659, .18, .014, "triangle", 0, .11);
        }
        void Clears() { if (Held >= 0) Drop(); int n = 0; for (int k = 0; k < has.Length; k++) { var h = has[k]; if (h.Kind < 0) continue; if (!Gone(h)) { var p = Grovetable.PLATES[k]; moves.Add(new Move { Kind = h.Kind, Seat = -1, Nth = h.Nth, X = p[0], Y = Grovetable.PLATE, Z = p[1], T = -.07 * n++ }); } h.Kind = -1; h.Sip = -1; } Who = null; Want = -1; Show = "clear"; ShowT = 0; }
        static bool Gone(Helping h) => h.Kind < 0 || h.Bites >= BITES && !Grovefare.Drink(h.Kind) && h.Kind != Grovefare.SOUP;
        protected override void Goes(double dt)
        {
            ShowT += dt; if (shake > 0) shake -= dt; for (int k = moves.Count - 1; k >= 0; k--) { var m = moves[k]; if ((m.T += dt) < PASSES) continue; moves.RemoveAt(k); if (m.Seat < 0) continue; var h = has[m.Seat]; h.Kind = m.Kind; h.Nth = m.Nth; h.Bites = 0; h.Sip = -1; h.Age = 0; h.Wait = 1.0 + Rand(); Beep(m.Kind is Grovefare.BUN or Grovefare.FRUIT ? 300 : 1250, .05, .012, "triangle"); }
            if (!Hosted && Show != "none") return; switch (Show)
            {
                case "none": if (!Hosted || Left <= 0 || Dining < (Watched ? 1 : 2) || ShowT < (Mine ? 1 : 4) || moves.Count > 0) break; Asked = Guessed = 0; Array.Clear(had, 0, had.Length); again = false; Next(); if (Show == "ask" && !Mine && Nth == 0 && Dinners == 0) Tell("dinner", "В праздничной роще накрыли столы: соседи собираются на общий обед"); break;
                case "ask": if (Who == null || Who.St != "dine") { Next(); break; } if (Mine || ShowT < THINKS) break; { var d = Grovefare.DISH[Want]; if (Want == Grovefare.FRUIT) fruit++; Passed(d[0], d[1], d[2]); } break;
                case "pass": if (moves.Exists(m => m.Seat >= 0)) break; Show = "thanks"; ShowT = 0; Beep(660, .14, .014, "sine"); Beep(988, .26, .013, "sine", 0, .12); break;
                case "thanks": if (ShowT >= THANKS) Next(); break;
                case "toast": if (ShowT > 1.2 && ShowT < 1.75 && (chime -= dt) <= 0) { chime = .05 + .09 * Rand(); Beep(1900 + 900 * Rand(), .16, .008, "sine"); } if (ShowT >= 1.2 && ShowT - dt < 1.2) { Beep(523, .30, .011, "triangle"); Beep(659, .30, .011, "triangle"); Beep(784, .50, .011, "triangle"); } if (ShowT < TOASTS) break; Show = "over"; ShowT = 0; Dinners++; foreach (var a in Actors) a.Stays--; break;
                case "over": if (ShowT < (Mine ? WAITS : TALKS)) break; Mine = false; Clears(); break;
                case "clear": if (moves.Count == 0 && ShowT > .5) { Show = "none"; ShowT = again ? 9 : 0; } break;
            }
        }

        // ---- each of them
        protected override void Acts(Actor a, double dt) { if (a.Host) Hosts(a, dt); else Dines(a, dt); }
        void Hosts(Actor a, double dt)
        {
            double bow = 0; switch (a.St)
            {
                case "come": if (Along(a, dt, false)) { a.St = "stand"; a.T = 0; } break;
                case "stand": Go(a, Grovetable.HOST[0], Grovetable.HOST[1], dt, WALKS); Turned(a, Who != null && Show is "ask" or "pass" or "thanks" ? Toward(a, Who.U, Who.V, 0, 1.15) : .14 * Math.Sin(clock * .6), dt, 5); if (Show == "pass") bow = .12 * Math.Sin(Math.PI * Math.Min(1, ShowT / PASSES)); if (Left <= 0 && Show == "none" && ShowT > 2 && Actors.Count == 1) Leaves(a); break;
                case "out": if (Along(a, dt, true)) { Frees(a); return; } break;
            }
            Rise(a); if (a.H == null) a.F.RotX = bow;
        }
        // the yaw towards a point, so far from its own at most
        static double Toward(Actor a, double u, double v, double face, double most) { double d = Math.Atan2(u - a.U, v - a.V) - face; d -= 2 * Math.PI * Math.Round(d / (2 * Math.PI)); return face + Math.Max(-most, Math.Min(most, d)); }
        void Dines(Actor a, double dt)
        {
            var s = Grovetable.SEAT[a.K]; var from = a.Via[a.Via.Length - 1]; double face = Grovetable.Facing(a.K), hop = 0, bow = 0; switch (a.St)
            {
                case "come": if (Along(a, dt, false)) { a.St = "sit"; a.T = 0; } break;
                case "sit": case "up":
                    {
                        double q = a.St == "sit" ? a.T / 1.2 : 1 - a.T / 1.1, over = SStep(0, .85, q); a.U = from[0] + (s[0] - from[0]) * over; a.V = from[1] + (s[1] - from[1]) * over; a.Rise = SStep(.10, .80, q); if (a.St == "sit" || q > .5) Turned(a, face, dt, 9);
                        if (a.St == "sit" && q >= 1) { a.St = "dine"; a.T = 0; a.Rise = 1; a.Stays = 1 + (int)(Rand() * 3); } else if (a.St == "up" && q <= 0) { a.Rise = 0; Leaves(a); } break;
                    }
                case "dine":
                    {
                        var h = has[a.K]; h.Age += dt; double to = face + .10 * Math.Sin(clock * .5 + a.Ph * 3); if (Show == "toast" && Lead != null) to = Toward(a, Lead.U, Lead.V, face, .45); else if (Who != null && Who != a && Show is "ask" or "thanks") to = Toward(a, Who.U, Who.V, face, .28); else if (Show == "over") to = face + .26 * Math.Sin(clock * .8 + a.K * 2.1);
                        if (a == Who && shake > 0 && !Reduced) to = face + .32 * Math.Sin((SHAKES - shake) * 11) * Math.Min(1, shake * 2); Turned(a, to, dt, a == Who && shake > 0 ? 16 : 5);
                        if (h.Kind >= 0 && Show != "toast") { if (h.Sip < 0) { if ((h.Wait -= dt) <= 0 && h.Bites < BITES && a != Who) h.Sip = 0; } else { bool was = h.Sip < 1.5; h.Sip += dt; if (was && h.Sip >= 1.5) { h.Bites++; if (Watched) Hiss(900, 500, .05, .005, .8); } if (h.Sip > SIPS) { h.Sip = -1; h.Wait = 1.0 + 2.6 * Rand(); } } } else h.Sip = -1; bow = h.Sip >= 0 ? .09 * Tealife.Raised(h.Sip) + .03 : 0;
                        if (!Reduced) hop = a == Who && Show == "thanks" ? Math.Abs(Math.Sin(ShowT * 8)) * (a.H != null ? .030 : .014) : Show == "toast" && ShowT > 1.2 && ShowT < 2.3 && a.H != null ? Math.Abs(Math.Sin(ShowT * 8 + a.Ph)) * .030 : 0;
                        if (!Watched && Show == "none" && ShowT > .5 + .5 * a.K && (a.Stays <= 0 || Left <= 0) || Lead == null && a.T > 2 || Wet > .5 && !Watched) { h.Kind = -1; a.St = "up"; a.T = 0; } break;
                    }
                case "out": if (Along(a, dt, true)) { Frees(a); return; } break;
            }
            Rise(a, hop); if (a.H == null) a.F.RotX = bow;
        }

        // ---- what they eat: where it is, how high it is lifted
        static double Sized(Actor a) => a.H != null ? CHILD : 1; double Foot(Actor a) => Lift(a.U, a.V) + Seated(a);
        void Mine1(Actor a, double x, double z, out double u, out double v) { double yaw = a.Rot - dir, c = Math.Cos(yaw), s = Math.Sin(yaw); u = a.U + x * c + z * s; v = a.V - x * s + z * c; }
        static double Lifts(double t) => SStep(.15, .95, t) * (1 - SStep(TOASTS - .9, TOASTS - .15, t)); static double Drinks(double t) => SStep(2.5, 3.0, t) * (1 - SStep(3.7, 4.2, t));
        // the mug of a toast: whoever drinks already lifts that one, the others take one from beside their plate
        bool Cheers(Actor a) => Show == "toast" && (a.Host ? a.St == "stand" : a.St == "dine");
        void Cup(Actor a, out double u, out double y, out double v, out double tilt, out double size, out int kind)
        {
            double t = ShowT, k = Sized(a), up = Lifts(t), dr = Drinks(t); bool own = !a.Host && Grovefare.Drink(has[a.K].Kind); kind = own ? has[a.K].Kind : (a.Host ? 1 : a.K) % 2 == 0 ? Grovefare.KVASS : Grovefare.MEAD; size = own ? 1 : SStep(0, .22, t) * (1 - SStep(TOASTS - .25, TOASTS - .02, t)); double rx, ry, rz; if (a.Host) { Mine1(a, -.115, .070, out rx, out rz); ry = Foot(a) + .135; } else { var p = Grovetable.PLATES[a.K]; rx = p[0]; rz = p[1]; ry = Grovetable.PLATE; if (!own) { double f = Grovetable.Facing(a.K); rx -= Math.Cos(f) * .052 * (a.H != null ? .8 : 1); rz += Math.Sin(f) * .052 * (a.H != null ? .8 : 1); ry = Grovetable.CLOTH + .002; } }
            Mine1(a, -.085 * k, .120 * k, out double hu, out double hv); Mine1(a, -.004 * k, (Handwork.MOUTH_Z + .016) * k, out double mu, out double mv); double high = Foot(a) + .375 * k + (Reduced ? 0 : .010 * Math.Sin(t * 9) * (t > 1.1 && t < 2.2 ? 1 : 0)), mouth = Foot(a) + Handwork.MOUTH_Y * k - .030, tu = hu + (mu - hu) * dr, ty = high + (mouth - high) * dr, tv = hv + (mv - hv) * dr; u = rx + (tu - rx) * up; y = ry + (ty - ry) * up; v = rz + (tv - rz) * up; tilt = .75 * dr;
        }
        // a bite: the thing itself goes up to the mouth, or the spoon does; up: how far
        void Bite(Actor a, out double u, out double y, out double v, out double up)
        {
            var h = has[a.K]; var p = Grovetable.PLATES[a.K]; double k = Sized(a); up = Tealife.Raised(h.Sip); bool soup = h.Kind == Grovefare.SOUP, cup = Grovefare.Drink(h.Kind); Mine1(a, -.004 * k, (Handwork.MOUTH_Z + (cup ? .016 : soup ? -.004 : .006)) * k, out double mu, out double mv); double my = Foot(a) + Handwork.MOUTH_Y * k - (cup ? .030 : soup ? .004 : .016), py = Grovetable.PLATE + (soup ? .022 : 0); u = p[0] + (mu - p[0]) * up; y = py + (my - py) * up + (soup ? .012 * Math.Sin(Math.PI * up) : 0); v = p[1] + (mv - p[1]) * up;
        }
        static readonly double SPOONYAW = 1.25, SPOONDIP = .38;
        void Drawn(int kind, int nth, double u, double y, double v, double yaw, double tilt, double size) { Out(u, v, out double x, out double z); food[kind == Grovefare.FRUIT && nth == 1 ? Grovefare.ALL : kind].Put(M4.T(x, y0 + y, z), M4.RY(yaw), M4.RX(tilt), M4.S(size, size, size)); }

        double counts; List<Building> courts = new List<Building>();
        // the benches, the stools and the plates stand in every grove
        protected override void Always(double dt)
        {
            glow.On = false; if (Nth != 0) return; if ((counts -= dt) <= 0) { counts = 1; courts = Courts(); } double ax = cx, ay = y0, az = cz; foreach (var b in courts)
            {
                var o = Evening.Origin(land, b.I, b.J); cx = o[0]; y0 = o[1]; cz = o[2]; foreach (var p in Grovetable.BENCHES) bench.Put(M4.T(cx + p[0], y0 + Grovetable.DECK, cz + p[1]), M4.RY(p[2]), M4.S(p[3], 1, 1)); for (int k = 0; k < Grovetable.SEATS; k++) { var p = Grovetable.PLATES[k]; if (Grovetable.Own(k)) (p[0] < 0 ? blue : red).Put(M4.T(cx + p[0], y0 + Grovetable.CLOTH + .0020, cz + p[1]), M4.RY(k)); if (k >= Grovetable.ADULTS) { var s = Grovetable.SEAT[k]; stool.Put(M4.T(cx + s[0], y0 + Grovetable.DECK, cz + s[1]), M4.RY(.06 * (k - 9.5))); } }
            }
            cx = ax; y0 = ay; cz = az;
        }
        protected override void Things(double dt)
        {
            foreach (var a in Actors)
            {
                if (Cheers(a)) { Cup(a, out double u, out double y, out double v, out double tilt, out double size, out int kind); if (size > .02) Drawn(kind, 0, u, y, v, a.Rot, -tilt, size); } if (a.K < 0 || a.St != "dine") continue; var h = has[a.K]; if (Gone(h) || Cheers(a) && Grovefare.Drink(h.Kind)) continue;
                if (h.Kind == Grovefare.SOUP) { var p = Grovetable.PLATES[a.K]; Drawn(h.Kind, 0, p[0], Grovetable.PLATE, p[1], a.K, 0, 1); double tu = p[0], ty = Grovetable.PLATE + .022, tv = p[1]; if (h.Sip >= 0) Bite(a, out tu, out ty, out tv, out _); double yaw = a.Rot - dir + SPOONYAW; Out(tu - .039 * Math.Sin(yaw) * Math.Cos(SPOONDIP), tv - .039 * Math.Cos(yaw) * Math.Cos(SPOONDIP), out double sx, out double sz); spoon.Put(M4.T(sx, y0 + ty + .039 * Math.Sin(SPOONDIP), sz), M4.RY(yaw + dir), M4.RX(SPOONDIP)); continue; }
                Bite(a, out double bu, out double by, out double bv, out double up); bool cup = Grovefare.Drink(h.Kind); Drawn(h.Kind, h.Nth, bu, by, bv, a.Rot + (cup ? 0 : h.Kind == Grovefare.PIE ? Math.PI : a.K), cup ? -.7 * SStep(.6, 1, up) : 0, cup ? 1 : 1 - .13 * h.Bites);
            }
            foreach (var m in moves)
            {
                double q = Math.Max(0, Math.Min(1, m.T / PASSES)), s = q * q * (3 - 2 * q); double[] to = m.Seat < 0 ? Grovefare.DISH[m.Kind] : new[] { Grovetable.PLATES[m.Seat][0], Grovetable.PLATE, Grovetable.PLATES[m.Seat][1] }; double size = m.Seat < 0 ? 1 - SStep(.70, 1, q) : m.X == Grovefare.DISH[m.Kind][0] && m.Z == Grovefare.DISH[m.Kind][2] ? SStep(0, .25, q) : 1 + .25 * (1 - s);
                if (size > .02) Drawn(m.Kind, m.Nth, m.X + (to[0] - m.X) * s, m.Y + (to[1] - m.Y) * s + .42 * q * (1 - q), m.Z + (to[2] - m.Z) * s, .4 + 2 * q, 0, size);
            }
            if (Held >= 0) Drawn(Held, fruit & 1, hx, hy + (Reduced ? 0 : .004 * Math.Sin(clock * 4)), hz, .4, 0, 1.25);
            double eve = EveNow; if (eve > .35) { glow.On = true; glow.Walks = Watched; glow.Far = Watched ? 3.0 : 1.8; Out(0, Watched ? .22 : .10, out double x, out double z); glow.X = x; glow.Y = y0 + (Watched ? .78 : .72); glow.Z = z; glow.Power = SStep(.35, .75, eve) * (Watched ? 1.7 : 1.0); }
        }
        // what steams: soup and honey drink on the plates, for Runtime; in the world
        public int Steams(double[][] at) { int n = 0; foreach (var a in Actors) { if (a.K < 0 || a.St != "dine" || n >= at.Length) continue; var h = has[a.K]; if (h.Kind is not (Grovefare.SOUP or Grovefare.MEAD) || h.Age > 40 || h.Kind == Grovefare.MEAD && (h.Sip >= 0 || Cheers(a))) continue; var p = Grovetable.PLATES[a.K]; Out(p[0], p[1], out double x, out double z); at[n][0] = x; at[n][1] = y0 + Grovetable.PLATE + .034; at[n][2] = z; at[n++][3] = Math.Min(1, h.Age) * (1 - h.Age / 40); } return n; }
        // over whose head, in the building's frame
        public double[] Head(Actor a) => new[] { a.U, Foot(a) + .46 * Sized(a) + (a.H != null ? .02 : 0), a.V };
        public Actor Guest(int seat) => seat >= 0 && seat < seats.Length && seats[seat] is Actor a && a.St == "dine" ? a : null;

        // ---- how they sit and where their hands are
        public override void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(f); if (a == null || a.St == "way") return; Poses(a, ref stance, ref hands); }
        public override void Pose(Kids.Kid h, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(h); if (a == null || a.St == "way") return; Poses(a, ref stance, ref hands); }
        void Poses(Actor a, ref Figure.Stance stance, ref Figure.Hands hands)
        {
            stance = Figure.Stance.Stand; hands = Figure.Hands.Down; if (a.Host) { if (a.St == "stand" && (Show == "none" && ShowT > 2 || Show == "over")) hands = Figure.Hands.Talk; return; } if (a.Rise > .45) { stance = Figure.Stance.Sit; hands = Figure.Hands.Knees; } if (a.St == "dine" && a == Who && Show == "ask" && shake <= 0) hands = Figure.Hands.Wave; else if (Chats(a)) hands = Figure.Hands.Talk;
        }
        bool Chats(Actor a) => a.St == "dine" && Show == "over" && has[a.K].Sip < 0 && Math.Sin(clock * .7 + a.K * 1.9) > .35;
        public override void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left) { right = left = null; var a = Of(f); if (a != null) Grasps(a, ref right, ref left); }
        public override void Grasp(Kids.Kid h, out Grips.At? right, out Grips.At? left) { right = left = null; var a = Of(h); if (a != null) Grasps(a, ref right, ref left); }
        void Grasps(Actor a, ref Grips.At? right, ref Grips.At? left)
        {
            if (a.St == "way") return; if (Cheers(a) && ShowT > .05 && ShowT < TOASTS - .05) { Cup(a, out double u, out double y, out double v, out _, out _, out _); right = Handed(a, u, y + .020, v, -.030, 0); if (!a.Host) left = Rests(a, 1); return; }
            if (a.Host) { if (a.St == "stand" && Show == "pass" && Who != null) right = new Grips.At(-.055, .300 + .02 * Math.Sin(ShowT * 5), .165); return; } if (a.St != "dine") return; var h = has[a.K]; if (a == Who && Show == "ask") { left = Rests(a, 1); return; }
            if (h.Sip >= 0 && !Gone(h)) { Bite(a, out double u, out double y, out double v, out _); double yaw = SPOONYAW; right = h.Kind == Grovefare.SOUP ? Handed(a, u, y + .060 * Math.Sin(SPOONDIP), v, -.060 * Math.Sin(yaw), -.060 * Math.Cos(yaw)) : Handed(a, u, y + (Grovefare.Drink(h.Kind) ? .020 : .012), v, Grovefare.Drink(h.Kind) ? -.030 : -.026, 0); left = Rests(a, 1); return; }
            if (Chats(a)) return; right = Rests(a, -1); left = Rests(a, 1);
        }
        // on the table at the edge of the cloth
        Grips.At Rests(Actor a, int side) { double k = Sized(a); return Within2(side, side * .058, (Grovetable.CLOTH + .012 - Foot(a)) / k, (a.H != null ? .100 : .122) / k); }
        // a point of the building's frame, moved by dx, dz in the figure's own, as its right hand finds it
        Grips.At Handed(Actor a, double u, double y, double v, double dx, double dz) { double k = Sized(a), yaw = a.Rot - dir, c = Math.Cos(yaw), s = Math.Sin(yaw), du = u - a.U, dv = v - a.V; return Within2(-1, (du * c - dv * s + dx) / k, (y - Foot(a)) / k, (du * s + dv * c + dz) / k); }
        static Grips.At Within2(int side, double x, double y, double z) { double dx = x - side * Grips.ARM_X, dy = y - Grips.ARM_Y, l = Math.Sqrt(dx * dx + dy * dy + z * z), k = l > Grips.REACH * .98 ? Grips.REACH * .98 / l : 1; return new Grips.At(side * Grips.ARM_X + dx * k, Grips.ARM_Y + dy * k, z * k); }

        // ---- what is said
        public override string Says(Folk.Person f) { var a = Of(f); return a == null ? null : Words2(a); }
        public override string Says(Kids.Kid h) { var a = Of(h); return a == null ? null : Words2(a); }
        string Words2(Actor a)
        {
            if (a.Host) return a.St is "way" or "come" ? "идёт накрывать столы в роще" : a.St == "out" ? "убирает со столов и уходит" : Show == "toast" ? "поднимает кружку за гостей" : "угощает гостей в праздничной роще"; if (a.St is "way" or "come") return "идёт на общий обед"; if (a.St is "up" or "out") return "уходит с обеда сытым и довольным"; if (Cheers(a)) return "поднимает кружку вместе со всеми";
            var h = has[a.K]; return a == Who && Show == "ask" ? "просит угощения" : h.Kind < 0 ? "ждёт угощения за общим столом" : h.Bites >= BITES ? "беседует за общим столом" : h.Kind == Grovefare.SOUP ? "ест похлёбку" : h.Kind == Grovefare.PIE ? "ест ягодный пирог" : h.Kind == Grovefare.BUN ? "ест булочку" : h.Kind == Grovefare.FRUIT ? "хрустит яблоком" : h.Kind == Grovefare.KVASS ? "пьёт квас" : "пьёт горячий сбитень";
        }
        // the wish in words
        public string Wished { get { if (Want < 0) return ""; var w = Grovefare.WISHES[Want]; string s = Missed > 0 ? w[w.Length - 1] : w[line]; return (opener == 0 ? "Хочу " : "Мне бы ") + char.ToLowerInvariant(s[0]) + s.Substring(1); } }
        public string Score => Mine && Asked > (Show == "ask" && Missed == 0 ? 1 : 0) ? "Угадано: " + Guessed + " из " + (Asked - (Show == "ask" && Missed == 0 ? 1 : 0)) : Title;
        static readonly string[] THANKED = { "Спасибо, то самое!", "Ах, как вкусно пахнет!", "Вот это угощение!", "Именно этого и хотелось!" };
        public string Tells(int at)
        {
            if (!On || Lead == null) return Wet >= .3 ? "В дождь за столы не садятся" : "Здесь тихо: соседи заняты, обед начнётся позже"; if (at == 1) { var here = Actors.FindAll(a => !a.Host && a.St is "sit" or "dine"); if (here.Count == 0) return "За столами пока никого"; var s = Called(here[0]); for (int k = 1; k < here.Count && k < 3; k++) s += (k == here.Count - 1 ? " и " : ", ") + Called(here[k]); if (here.Count > 3) s += " и ещё " + (here.Count - 3); return s + (here.Count == 1 ? " " + Words2(here[0]) : Show == "toast" ? ": поднимают кружки" : Show == "over" ? ": едят и беседуют" : ": ждут угощения и едят"); }
            if (!Hosted) return Called(Lead) + " " + Words2(Lead); switch (Show)
            {
                case "ask": return shake > 0 ? Called(Who) + ": «Нет, я не об этом»" : Called(Who) + ": «" + Wished + "»"; case "pass": return Called(Who) + " получает " + Grovefare.GIVES[Want]; case "thanks": return Who == null ? "Гости довольны" : Called(Who) + ": «" + THANKED[(Who.K + Asked) % THANKED.Length] + "»";
                case "toast": return Called(Lead) + ": «" + Grovefare.TOASTS[Toast] + "»"; case "over": return !Mine ? "Гости едят и беседуют" : Guessed == Asked ? "Все сыты, и каждое желание угадано сразу!" : "Все сыты. Угадано сразу: " + Guessed + " из " + Asked; case "clear": return "Столы накрывают снова"; default: return Dining == 0 ? "Столы накрыты, ждут гостей" : "Гости садятся за столы";
            }
        }
    }
}
