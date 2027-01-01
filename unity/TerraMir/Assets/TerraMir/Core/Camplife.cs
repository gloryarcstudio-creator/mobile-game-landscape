// Step U1229: life in the explorers' camp. By day and in the evening, while it does not rain, up to four residents meet at the tent: two stand at the board of the travellers (Core/Wayboard) and tell by turns of the lands on
// their side of the map: one shows the way with a pointer, takes down what the ship has brought from there, holds it out to the others and puts it back. Another looks through the telescope, one sits on the log and writes
// the diary; after a while they change places. What was brought stands in its hole from the day its land is found, and while an expedition is under way a little ship moves over the map. Looks only: nothing is paid or saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Camplife : ResidentScene
    {
        public const double FIRST = 16, OPEN = 190, MORE = 120, SHUT = 70, PACE = .46, STAY = 26;      // seconds: until they meet for the first time, how long they are there, how long nobody is; how fast they walk there; how long one stays at a place, at least
        protected override string Hook => "camplife";
        // whoever is there: walks on the map (way), in the camp (go), is at a place (at), sits down (sit), writes (write), gets up (up), leaves (out)
        public sealed class Actor { public Folk.Person F; public int Post = -1, At; public string St = "way"; public double T, U, V, Rise, Stay, Look; public List<double[]> Via = new List<double[]>(); }
        public readonly List<Actor> Actors = new List<Actor>(); public Building Camp { get; private set; } int gate; double next, clock, cx, cz, y0; readonly Part[] finds = new Part[Wayboard.LANDS + 1], pins = new Part[Wayboard.LANDS + 1]; readonly Part rod, diary, pencil, ship, dots;
        public double Left { get; private set; }
        // the story that is told: who, of which land, for how long; Tales: how many there have been; Wish: the player has touched what was brought from there
        public Actor Teller { get; private set; } public int Land { get; private set; } public double Told { get; private set; } public int Tales { get; private set; } public int Wish; int last = -1; double rest = 3;
        // the expedition that is under way: to which land, how much of its time is over (null: none); and whether a land has been found
        public Func<(int Land, double Part)> Trip; public Func<int, bool> Found;
        public bool Mapped;      // the land is the one that the map shows (of an older world only the people are there)
        public bool Watched;      // the player looks on (Runtime/TentPanel)

        public Camplife(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 1229) : base(land, lands, sites, folk, seed)
        {
            Cool = FIRST; Mapped = land.W == Wayboard.ACROSS && land.H == Wayboard.DOWN; for (int k = 1; k <= Wayboard.LANDS; k++) { finds[k] = NewPart("own_ex_find" + k, 1, true); pins[k] = NewPart("own_ex_pin" + k, 1, false); } rod = NewPart("own_ex_rod", 2, true); diary = NewPart("own_ex_diary", 1, true); pencil = NewPart("own_ex_pencil", 1, false); ship = NewPart("own_ex_ship", 1, false); dots = NewPart("own_ex_dot", 10, false); Found = lands.LandOpen;
        }

        public Building Stand => sites.List.Find(b => b.T == Wayboard.KIND && b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J)));
        bool Fine => Wet < .3; public bool On => St == "on";
        public override bool Holds(Folk.Person f) => f != null && Of(f) != null;
        public Actor Of(Folk.Person f) { foreach (var a in Actors) if (a.F == f) return a; return null; }
        public Actor Posted(int post) => Actors.Find(a => a.Post == post && a.St is not ("way" or "go" or "out"));
        public override bool Takes(int c) => On && c == C;
        void Placed(Building b) { var o = Evening.Origin(land, b.I, b.J); cx = o[0]; y0 = o[1]; cz = o[2]; X = b.I + 1; Z = b.J + 1; Gy = y0; }

        // somebody comes to the camp: the free one who lives nearest
        public bool Start()
        {
            Why = "no camp"; var b = Stand; if (On || b == null) return false; Why = "no way"; bool comes = false; Camp = b; Placed(b); for (int g = 0; !comes && g < Wayboard.GATE.Length; g++) { C = Spot(b, Wayboard.GATE[g][0], Wayboard.GATE[g][1], 1); if (C < 0) continue; gate = g; Why = "nobody free"; comes = Invite(true); }      // another side when nobody gets to this one (step U1250)
            if (!comes) { C = -1; Camp = null; return false; } Why = ""; St = "on"; Left = OPEN + Rand() * MORE; next = 3 + Rand() * 4; clock = 0; Teller = null; rest = 3; Tales = 0; K++; return true;
        }
        // step U1246: would somebody get from the land to a camp at this place?
        public bool Reached(int i, int j) { var b = new Building { I = i, J = j }; foreach (var g in Wayboard.GATE) if (Spot(b, g[0], g[1], 1) >= 0) return true; return false; }
        public bool Invite(bool first = false)
        {
            if (Camp == null) return false; int post = Vacant(); if (post < 0) return false; if (!first) { int free = 0; foreach (var f in folk.People) if (folk.SceneFree(f)) free++; if (Actors.Count >= Math.Max(2, Math.Min(Wayboard.POSTS, (free + Actors.Count + 1) / 2))) return false; }
            var who = Watched && Actors.Count < 2 ? Summon(Camp.I + 1, Camp.J + 1, 60, C) : Nearest(Camp.I + 1, Camp.J + 1, 32, false); if (who == null) return false; var path = folk.PathTo(folk.CellOf(who), C, 120); if (path == null) return false; Actors.Add(new Actor { F = who, Post = post }); folk.Send(who, path, Hook); return true;
        }
        // a place nobody has: first those at the board, where there is something to tell
        int Vacant() { bool Free(int p) => !Actors.Exists(a => a.Post == p && a.St != "out"); if (Free(Wayboard.LEFT) && Free(Wayboard.RIGHT)) return Actors.Count == 0 || Rand() < .7 ? Wayboard.LEFT + (Rand() < .5 ? 1 : 0) : Free(Wayboard.SCOPE) ? Wayboard.SCOPE : Wayboard.LEFT; if (Free(Wayboard.LEFT)) return Wayboard.LEFT; if (Free(Wayboard.RIGHT)) return Wayboard.RIGHT; int k = Rand() < .5 ? Wayboard.SCOPE : Wayboard.LOG; return Free(k) ? k : Free(5 - k) ? 5 - k : -1; }
        public override bool Arrive(Folk.Person f)
        {
            if (f.Next != Hook) return false; f.State = "idle"; f.Next = "idle"; var a = Of(f); if (a == null) { f.Wait = .3; return true; } f.Wait = 99; double x = f.X + TerraMath.Wdx(f.X, f.Z), z = f.Z + TerraMath.Wdz(f.X, f.Z); a.U = x - cx; a.V = z - cz; int from = Wayboard.FIRST[gate]; Along(a, from, true); a.St = "go"; a.T = 0; return true;
        }
        void Along(Actor a, int from, bool there) { a.Via.Clear(); a.At = 0; if (there) a.Via.Add(Wayboard.POINT[from]); foreach (int k in Wayboard.Path(from, a.Post)) a.Via.Add(Wayboard.POINT[k]); }

        // ---- where they stand
        void Out(double u, double w, out double x, out double z) { x = cx + u; z = cz + w; }
        void Stands(Actor a) { Out(a.U, a.V, out double wx, out double wz); var g = FrontScene.Solve(wx, wz); double lift = Foot(a); var f = a.F; f.X = g[0]; f.Z = g[1]; f.Wait = 99; f.Set = false; f.DX = f.DZ = f.DY = 0; f.SitY = lift > .001 ? y0 + lift - land.StandY(g[0], g[1]) : 0; }
        static double Foot(Actor a) => Wayboard.Lift(a.U, a.V) + a.Rise * Wayboard.SEAT;
        void Turned(Actor a, double yaw, double dt, double quick = 6) => a.F.Rot += Wrap(yaw - a.F.Rot) * Math.Min(1, dt * quick);
        bool Go(Actor a, double u, double w, double dt)
        {
            double du = u - a.U, dw = w - a.V, d = Hyp(du, dw), s = PACE * dt; if (d > .02) Turned(a, Math.Atan2(du, dw), dt, 10); if (d <= s || d < 1e-6) { a.U = u; a.V = w; return true; } a.U += du / d * s; a.V += dw / d * s; return false;
        }
        bool Walked(Actor a, double dt) { if (a.At >= a.Via.Count) return true; if (Go(a, a.Via[a.At][0], a.Via[a.At][1], dt)) a.At++; return a.At >= a.Via.Count; }
        double[] Ground() { double x = C % land.W + .5, z = C / land.W + .5; return new[] { x + TerraMath.Wdx(x, z) - cx, z + TerraMath.Wdz(x, z) - cz }; }
        void Leave(Actor a) { int from = a.Post; a.Via.Clear(); a.At = 0; foreach (int k in Wayboard.Path(from, Wayboard.FIRST[gate])) a.Via.Add(Wayboard.POINT[k]); a.Via.Add(Ground()); a.St = "out"; a.T = 0; }

        void Free(Actor a) { a.F.SitY = 0; a.F.RotX = 0; if (folk.People.Contains(a.F)) { if (a.F.State == "idle") a.F.Wait = .4 + Rand() * 1.4; } Actors.Remove(a); if (a == Teller) Teller = null; }
        void Finish() { for (int k = Actors.Count - 1; k >= 0; k--) { var a = Actors[k]; if (a.St == "way" && a.F.Next == Hook) { a.F.Next = "idle"; a.F.State = "idle"; } Free(a); } St = "off"; Camp = null; Teller = null; C = -1; Hide(); Cool = SHUT + Rand() * 40; }

        public override void Update(double dt, double t)
        {
            Hide(); clock += dt; if (St == "off") { var b = Stand; if (b != null) { Placed(b); Things(b); } if ((Cool -= dt) <= 0) Cool = Fine && Start() ? 5 : 15; return; }
            if (Camp == null || !sites.List.Contains(Camp) || !Camp.Done) { Finish(); return; }
            for (int k = Actors.Count - 1; k >= 0; k--) { var a = Actors[k]; if (!folk.People.Contains(a.F) || (a.St == "way" ? a.F.Next != Hook || a.F.State != "walk" : a.F.State != "idle")) { a.F.SitY = 0; a.F.RotX = 0; Actors.Remove(a); if (a == Teller) Teller = null; } }
            if (!Fine) Left = Math.Min(Left, 0); else if (Watched && Left > 0) Left = Math.Max(Left, 40); Left -= dt; if (Left > 12 && Actors.Exists(a => a.St != "way") && (next -= dt) <= 0) next = Invite() ? Watched ? 4 + Rand() * 4 : 7 + Rand() * 12 : 3;
            for (int k = Actors.Count - 1; k >= 0; k--) { var a = Actors[k]; if (a.St == "way") continue; a.T += dt; Does(a, dt); if (Actors.Contains(a)) Stands(a); }
            if (Actors.Count == 0) { Finish(); return; } Tale(dt); Things(Camp);
        }

        // ---- one of them
        void Does(Actor a, double dt)
        {
            var p = Wayboard.POINT[Wayboard.LOG]; switch (a.St)
            {
                case "go": if (Walked(a, dt)) { a.St = a.Post == Wayboard.LOG ? "sit" : "at"; a.T = 0; a.Stay = STAY + Rand() * 22; a.Look = 6 + Rand() * 6; if (a.Post < 2) Tell("camplife", "У шатра исследователей собрались путешественники: рассказывают о дальних землях"); } break;
                case "sit": case "up":
                    {
                        double q = a.St == "sit" ? a.T / 1.1 : 1 - a.T / 1.0, over = SStep(0, .75, q); a.U = p[0] + (Wayboard.SITS[0] - p[0]) * over; a.V = p[1] + (Wayboard.SITS[1] - p[1]) * over; a.Rise = SStep(.35, 1, q); Turned(a, 0, dt, a.St == "sit" ? 9 : 3);
                        if (a.St == "sit" && q >= 1) { a.St = "write"; a.T = 0; } else if (a.St == "up" && q <= 0) { a.Rise = 0; Next(a); } break;
                    }
                case "write": Turned(a, .10 * Math.Sin(clock * .23 + a.F.Ph), dt, 2); if (Over(a, dt)) { a.St = "up"; a.T = 0; } break;
                case "at":
                    if (a.Post == Wayboard.SCOPE) { if ((a.Look -= dt) < -3.2) a.Look = 8 + Rand() * 7; Turned(a, a.Look > 0 ? 0 : Teller != null && Told > SHOW ? Math.Atan2(Teller.U - a.U, Teller.V - a.V) : .55 * Math.Sin((a.Look + 3.2) / 3.2 * 2 * Math.PI), dt, 5); if (Over(a, dt)) Next(a); break; }
                    if (a != Teller) { Turned(a, Listens(a), dt, 4); if (Teller == null && Over(a, dt)) Next(a); } break;
                case "out": if (Walked(a, dt)) Free(a); break;
            }
        }
        bool Over(Actor a, double dt) => (a.Stay -= dt) <= 0 || Left <= 0;
        // on to another place, or home
        void Next(Actor a)
        {
            int post = -1; if (Left > 0) { int k = (int)(Rand() * Wayboard.POSTS); for (int n = 0; n < Wayboard.POSTS && post < 0; n++, k = (k + 1) % Wayboard.POSTS) if (!Actors.Exists(o => o.Post == k && o.St != "out")) post = k; if (post < 0 && Rand() < .6) { a.Stay = 12; if (a.St == "up") { a.St = "sit"; a.T = 0; } return; } }
            if (post < 0) { Leave(a); return; } int from = a.Post; a.Post = post; Along(a, from, false); a.St = "go"; a.T = 0;
        }
        // where one looks who stands at the board while the other tells, or nobody does
        double Listens(Actor a)
        {
            int e = a.Post == Wayboard.LEFT ? 1 : -1; if (Teller != null) return Told > SHOW - .6 && Told < BACK ? Math.Atan2(Teller.U - a.U, Teller.V - a.V) - e * .25 : e * 2.15; return e * (1.9 + .3 * Math.Sin(clock * .35 + a.F.Ph));
        }

        // ---- the story: the pointer is taken, shows the land, is hung up; what was brought from there is taken down, shown, put back
        public const double TAKE = .7, POINT = 1.5, HANG = 5.4, HUNG = 6.1, REACH = 6.9, SHOW = 8.0, HOLD = 9.6, HELD = 11.4, BACK = 12.8, LAID = 13.9, OVER = 14.6;
        void Tale(double dt)
        {
            if (Teller == null)
            {
                if (Wish > 0 && Watched) rest = Math.Min(rest, .6); if ((rest -= dt) > 0) return; rest = 1; int k = Wish; if (k > 0) { if (Ready(k)) Begin(k); else if (Posted(Side(k)) == null && !Actors.Exists(a => a.Post == Side(k) && a.St is not ("way" or "out"))) Called(Side(k)); if (Teller != null) Wish = 0; return; }
                if (!Watched && Actors.FindAll(a => a.St is "at" or "write").Count < 2) return; int from = (int)(Rand() * Wayboard.LANDS); int best = 0; for (int n = 0; n < Wayboard.LANDS; n++) { int q = 1 + (from + n) % Wayboard.LANDS; if (q == last || !Ready(q)) continue; if (best == 0 || Found(q) && !Found(best) || Found(q) == Found(best) && last > 0 && Wayboard.West(q) != Wayboard.West(last) && Wayboard.West(best) == Wayboard.West(last)) best = q; } if (best > 0) Begin(best); return;
            }
            Told += dt; var a0 = Teller; int e = a0.Post == Wayboard.LEFT ? 1 : -1; double was = Told - dt; Turned(a0, e * (Told < HUNG ? 1.95 : Told < REACH + .3 ? 2.05 : Told < BACK - .5 ? 1.05 : 2.05), dt, 5); bool At(double x) => was < x && Told >= x; if (At(POINT) || At(HUNG)) Beep(1250, .05, .006, "sine", 1500); if (At(REACH) || At(LAID)) Beep(620, .06, .010, "sine", 520);
            if (Told >= (Found(Land) ? OVER : HUNG + .5)) { Teller = null; Tales++; last = Land; rest = 2.5 + Rand() * 4; }
        }
        static int Side(int k) => Wayboard.West(k) ? Wayboard.LEFT : Wayboard.RIGHT;
        bool Ready(int k) { var a = Posted(Side(k)); return a != null && a.T > 1; }
        void Begin(int k) { Teller = Posted(Side(k)); Land = k; Told = 0; }
        // the player has asked for a story of the other side, where nobody stands: whoever is free of those who are there goes there
        void Called(int post) { var a = Posted(1 - post) ?? Posted(Wayboard.SCOPE); if (a == null) return; int from = a.Post; foreach (var o in Actors) if (o.Post == post && o.St == "way") o.Post = from; a.Post = post; Along(a, from, false); a.St = "go"; a.T = 0; }

        // ---- what they have in their hands: x to the left hand, y up from the feet, z ahead
        static void Mine(Actor a, double x, double z, out double u, out double w) { double s = Math.Sin(a.F.Rot), c = Math.Cos(a.F.Rot); u = a.U + x * c + z * s; w = a.V - x * s + z * c; }
        static double Way(double a, double b, double k) => a + (b - a) * k; static double[] Way(double[] a, double[] b, double k) => new[] { Way(a[0], b[0], k), Way(a[1], b[1], k), Way(a[2], b[2], k) };
        // the pointer: where its grip is and where its tip, .20 apart; one hangs at either post
        static readonly double[] HOOK = { Wayboard.U - Wayboard.SIDE - .009, .4300, Wayboard.W + Wayboard.FRONT + .0130 };
        double[] Hung(int e) => new[] { Wayboard.U - e * (Wayboard.SIDE + .009), HOOK[1], HOOK[2] };
        void Rod(int e, out double[] grip, out double[] tip)
        {
            var hang = Hung(e); grip = hang; tip = new[] { hang[0], hang[1] - .200, hang[2] }; if (Teller == null || (Teller.Post == Wayboard.LEFT ? 1 : -1) != e) return; double q = SStep(TAKE, POINT, Told) * (1 - SStep(HANG, HUNG, Told)); if (q <= 0) return;
            Wayboard.Pin(Land, out double s, out double y); double turn = Told * 2.4, wide = .0060; var pin = new[] { Wayboard.U + s + wide * Math.Sin(turn), y - .0008 + wide * Math.Cos(turn), Wayboard.W + Wayboard.FACE + .0125 }; Mine(Teller, e * .079, 0, out double su, out double sw); var from = new[] { su, .268, sw }; var d = Sculpt.Unit(Sculpt.Less(pin, from)); var hand = new[] { pin[0] - d[0] * .200, pin[1] - d[1] * .200, pin[2] - d[2] * .200 };
            grip = Way(hang, hand, q); tip = Way(tip, pin, q); var g = Sculpt.Unit(Sculpt.Less(tip, grip)); tip = new[] { grip[0] + g[0] * .200, grip[1] + g[1] * .200, grip[2] + g[2] * .200 };
        }
        // what was brought: how far it is out of its hole, and where it is; yaw: which way it looks
        public double Shown => Teller == null || !Found(Land) ? 0 : SStep(REACH, SHOW, Told) * (1 - SStep(BACK, LAID, Told));
        double[] FindAt(int k, out double yaw)
        {
            var hole = Wayboard.Hole(k); yaw = 0; double q = k == Land ? Shown : 0; if (q <= 0) return hole; var a = Teller; int e = a.Post == Wayboard.LEFT ? 1 : -1; double far = SStep(HOLD - .5, HOLD, Told) * (1 - SStep(HELD, HELD + .5, Told)); Mine(a, e * (.030 - .020 * far), .150 + .050 * far, out double u, out double w); double y = .255 + .035 * far + .004 * Math.Sin(clock * 2); yaw = Wrap(a.F.Rot) * q;
            double lift = SStep(0, .35, q); return new[] { Way(hole[0], u, SStep(.15, 1, q)), Way(hole[1], y, SStep(.15, 1, q)) + .012 * lift * (1 - q), Way(hole[2], w, SStep(0, .85, q)) };
        }

        void Things(Building b)
        {
            if (!NearCam(land.Idx(b.I, b.J)) || !Mapped) return; double x, z; Out(Wayboard.U, Wayboard.W, out double bx, out double bz);
            for (int k = 1; k <= Wayboard.LANDS; k++) { if (!Found(k)) continue; pins[k].Add(M4.Xyz(bx, y0, bz, 0, 0, 0, 1)); var p = FindAt(k, out double yaw); Out(p[0], p[2], out x, out z); finds[k].Add(M4.Xyz(x, y0 + p[1], z, 0, yaw, 0, 1)); }
            foreach (int e in new[] { 1, -1 }) { Rod(e, out var grip, out var tip); var d = Sculpt.Unit(Sculpt.Less(tip, grip)); Out(grip[0], grip[2], out x, out z); rod.Add(M4.Yxz(x, y0 + grip[1], z, -Math.Asin(Math.Max(-1, Math.Min(1, d[1]))), Math.Abs(d[0]) + Math.Abs(d[2]) < 1e-6 ? 0 : Math.Atan2(d[0], d[2]), 0)); }
            var trip = Trip?.Invoke() ?? (0, 0); if (trip.Item1 > 0 && !Found(trip.Item1)) Voyages(trip.Item1, trip.Item2, bx, bz);
            foreach (var a in Actors) if (a.St is "write" || a.St is "sit" or "up" && a.Rise > .5) { Book(a, out var o); Out(o[0], o[2], out x, out z); diary.Add(M4.Yxz(x, y0 + o[1], z, -TILT, a.F.Rot, 0)); var n = Nib(a); Out(n[0], n[2], out x, out z); pencil.Add(M4.Yxz(x, y0 + n[1], z, -.35, a.F.Rot, .45)); }
        }
        // the way of the expedition over the map: small dots from home, the ship where it is
        void Voyages(int k, double part, double bx, double bz)
        {
            Wayboard.Pin(0, out double s0, out double r0); Wayboard.Pin(k, out double s1, out double r1); part = Math.Max(0, Math.Min(1, part)); double out1 = part < .5 ? part * 2 : 2 - part * 2, z = bz + Wayboard.FACE + .0030; for (int n = 1; n <= 9; n++) { double t = n / 10.0; dots.Add(M4.Xyz(bx + s0 + (s1 - s0) * t, y0 + r0 + (r1 - r0) * t, z, 0, 0, 0, t < out1 ? 1.25 : .8)); }
            double at = .08 + .84 * out1; ship.Add(M4.Xyz(bx + s0 + (s1 - s0) * at, y0 + r0 + (r1 - r0) * at + .0020 + .0008 * Math.Sin(clock * 2.1), z + .0040, 0, 0, .10 * Math.Sin(clock * 1.7), 1.15));
        }

        // the diary on the knees, and the point of the pencil: along five lines, then to the first again
        const double TILT = .50; static void Book(Actor a, out double[] o) { Mine(a, .004, .118, out double u, out double w); o = new[] { u, Foot(a) + .098, w }; }
        double[] Nib(Actor a)
        {
            Book(a, out var o); double t = clock * .30 + a.F.Ph, line = Math.Floor(t) % 5, q = t - Math.Floor(t), run = SStep(0, .82, q) * (1 - SStep(.86, 1, q)), x = -.012 - .030 * run, z = .020 - .0095 * (line + SStep(.86, 1, q)), y = .0080 + .0016 * Math.Abs(Math.Sin(clock * 9)) * (q < .84 ? 1 : 0) + .010 * Math.Sin(Math.PI * Math.Max(0, (q - .84) / .16)); double s = Math.Sin(TILT), c = Math.Cos(TILT); Mine(a, .004 + x, .118 + z * c - y * s, out double u, out double w); return new[] { u, Foot(a) + .098 + z * s + y * c, w };
        }

        // ---- for the figures (Runtime/FolkView)
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands)
        {
            var a = Of(f); if (a == null || a.St == "way") return; stance = a.Rise > .3 ? Figure.Stance.Sit : Figure.Stance.Stand; hands = Figure.Hands.Down; if (a == Teller && (Told > POINT && Told < HANG || Told > SHOW && Told < BACK)) hands = Figure.Hands.Talk; else if (a.St is "write") hands = Figure.Hands.Knees; else if (a.Post == Wayboard.SCOPE && a.St == "at" && a.Look < -.8 && a.Look > -2.6 && Trip?.Invoke().Item1 > 0) hands = Figure.Hands.Wave;
        }
        Grips.At Hand(Actor a, double u, double y, double w) { double s = Math.Sin(a.F.Rot), c = Math.Cos(a.F.Rot), du = u - a.U, dw = w - a.V; return new Grips.At(du * c - dw * s, y - Foot(a), du * s + dw * c); }
        public void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left)
        {
            right = left = null; var a = Of(f); if (a == null || a.St == "way") return;
            if (a == Teller)
            {
                Grips.At? held = null; bool found = Found(Land); if (Told > TAKE - .5 && Told < HUNG + .2) { Rod(a.Post == Wayboard.LEFT ? 1 : -1, out var grip, out _); held = Hand(a, grip[0], grip[1], grip[2]); } else if (found && Told > REACH - .6 && Told < LAID + .25) { var p = FindAt(Land, out _); var h = Hand(a, p[0], p[1], p[2]); held = new Grips.At(h.X, h.Y + .006 * (1 - Shown), h.Z - .014 - .010 * (1 - Shown)); } if (a.Post == Wayboard.LEFT) left = held; else right = held; return;
            }
            if (a.Post == Wayboard.SCOPE && a.St == "at" && a.Look > .3 && a.T > .5 && Math.Abs(Wrap(a.F.Rot)) < .35) { var e = Wayboard.EYE; left = Hand(a, e[0] + .030, e[1] + .030, e[2] + .110); right = Hand(a, e[0] - .030, e[1] + .004, e[2] + .045); return; }
            if (a.St == "write") { var n = Nib(a); right = Hand(a, n[0], n[1] + .020, n[2]); Book(a, out var o); Mine(a, .050, .108, out double u, out double w); left = Hand(a, u, o[1] - .004, w); }
        }

        // the line under the name of the camp (−1), of the board (0), the telescope (1) or the log (2) while the player looks at it
        public string Says(int at)
        {
            string Named(Actor a) => Folk.Name(folk.People.IndexOf(a.F)); string Line(Actor a) => Named(a) + " " + Says(a.F); if (!On) return Wet >= .3 ? "В дождь путешественники сидят по домам" : "Путешественники разошлись по делам"; var here = Actors.FindAll(a => a.St is not ("way" or "out"));
            if (at == 1 || at == 2) { var a = here.Find(q => q.Post == (at == 1 ? Wayboard.SCOPE : Wayboard.LOG)); return a != null ? Line(a) : at == 1 ? "Труба свободна" : "Дневник пока закрыт"; } if (Teller != null) return Line(Teller); if (here.Count == 0) return "Кто-то уже идёт в лагерь"; return Line(here[(int)(clock / 6) % here.Count]);
        }
        // what the card says of them
        public string Says(Folk.Person f)
        {
            var a = Of(f); if (a == null) return null; if (a.St is "way" or "go") return "идёт в лагерь исследователей"; if (a.St == "out") return "уходит из лагеря"; if (a.Post == Wayboard.LOG) return "пишет путевой дневник"; if (a.Post == Wayboard.SCOPE) return Trip != null && Trip().Land > 0 ? "высматривает корабль в подзорную трубу" : "смотрит в подзорную трубу на дальние острова";
            if (a == Teller) return !Found(Land) ? "гадает, что скрыто за облаками" : Told < HUNG ? "показывает на карте: " + Voyage.LANDS[Land].Name.ToLowerInvariant() : "показывает находку: " + Wayboard.FINDS[Land].ToLowerInvariant(); return Teller != null ? "слушает рассказ о дальних землях" : "рассматривает карту архипелага";
        }
    }
}
