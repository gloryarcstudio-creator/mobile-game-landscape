// Step U1249: fables are told in the storytellers' court. A resident goes up on the stage, stands behind the painted screen and moves the wooden figures over it, line after line (Core/Fables); neighbours who are free and children sit
// down on the benches, listen, laugh where it is funny, clap at the end, and some of them go again. After a while the teller goes home, and later somebody else comes. When the player looks at it (Runtime/FablePanel) all of them are
// there at once, a fable can be asked for and a line cut short. Nothing is paid for it. Places and ways: Core/Fableyard.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Fablelife : Gathering
    {
        public const double FIRST = 20, OPEN = 210, MORE = 110, SHUT = 60, WALKS = .50, HUSH = 1.5, BOWS = 4.6, RESTS = 7; public const int KIDS = 4, EACH = 8;      // seconds: until it begins for the first time, how long it goes on, how long it is quiet; how fast one walks there; the hush before a fable, the bows after it, the pause; children at most, the most of one figure in all the courts
        public readonly int Nth; protected override string Hook => Nth == 0 ? "fables" : "fables2"; public override string Title => "Двор сказителей";
        // the show: none (the teller is not there yet), rest, hush, tell, bow
        public string Show { get; private set; } = "none"; public double ShowT { get; private set; } public int Tale { get; private set; } = -1; public int Wish = -1; public readonly Playlet Play = new Playlet(); public Actor Teller { get; private set; }
        public double Left { get; private set; } public bool Watched; public int Told { get; private set; } public event Action<int> Ended;      // Ended: a fable was told to its end
        readonly Kids kids; readonly Part[] dolls = new Part[Herds.CUTS]; readonly int[] gates = new int[3]; readonly Light glow; double next, claps, laughs, knock; int last = -1; readonly Actor[] seats = new Actor[Fableyard.SEATS];
        // the one after that (the ones the player has not heard come first)
        public Func<int, int> Chooses = k => (k + 1) % Fables.ALL.Length;

        public Fablelife(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids, int nth = 0) : base(land, lands, sites, folk, 1249 + nth)
        {
            Nth = nth; this.kids = kids; Invites(kids); Cool = FIRST + nth * 35; for (int k = 0; k < dolls.Length; k++) dolls[k] = NewPart(Herds.Cutname(k), EACH, true); glow = NewLight(0xffb45a, false); glow.Far = 1.9; last = nth * 4 - 1;
        }

        // two troupes go round the courts, never both in the same one
        public Fablelife Mate; readonly List<Building> courts = new List<Building>(); double counts;
        bool Stands(Building b) => b.T == Fableyard.KIND && b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J));
        public List<Building> Courts() { courts.Clear(); foreach (var b in sites.List) if (Stands(b)) courts.Add(b); return courts; }
        public bool At(Building b) => On && b != null && House == b;
        Building Choose() { var L = Courts().FindAll(b => Mate == null || !Mate.At(b)); return L.Count == 0 || Nth > 0 && L.Count < 2 && Mate != null && !Mate.On ? null : L[(K + Nth) % L.Count]; }
        bool Fine => Wet < .3; public bool On => St == "on"; public double Yard => y0;
        public bool Ready => Show is "rest" or "hush" or "tell" or "bow";
        public int Listening { get { int n = 0; foreach (var a in Actors) if (!a.Host && a.St is "sit" or "hear") n++; return n; } }
        public override bool Takes(int c) => On && (c == C || c == gates[1] || c == gates[2]) && c >= 0;

        void Settle(Building b) { House = b; var o = Evening.Origin(land, b.I, b.J); cx = o[0]; y0 = o[1]; cz = o[2]; dir = 0; X = b.I + 1; Z = b.J + 1; Gy = y0; for (int k = 0; k < 3; k++) gates[k] = Spot(b, Fableyard.GATES[k][0], Fableyard.GATES[k][1], 1); C = gates[0] >= 0 ? gates[0] : gates[1] >= 0 ? gates[1] : gates[2]; }
        public bool Reached(int i, int j) { var b = new Building { I = i, J = j }; foreach (var g in Fableyard.GATES) if (Spot(b, g[0], g[1], 1) >= 0) return true; return false; }

        // somebody begins: the free one who lives nearest. now: the player waits for it, all of them are there at once
        public bool Start(bool now = false, Building at = null)
        {
            if (On && !now) return false; Why = "no court"; var b = at ?? Choose(); if (b == null || !Stands(b)) return false; if (On && House != b) Finish(); if (!On) { Settle(b); St = "on"; Left = OPEN + MORE * Rand(); next = 3 + Rand() * 3; Show = "none"; ShowT = 0; Teller = null; Told = 0; claps = laughs = 0; } Why = "";
            if (now) { Seats(); return Teller != null || Fail(); } Why = "no way"; if (C < 0) return Fail(); var f = Nearest(X, Z, 34, false); Why = "nobody free"; if (f == null) return Fail(); Why = "too far"; if (!Calls(f, -1)) return Fail(); Why = ""; K++; return true;
        }
        bool Fail() { if (Actors.Count == 0) { St = "off"; House = null; C = -1; } return false; }
        // over the map to the gate from which it is the shortest way, then over the boards
        bool Calls(Folk.Person f, int seat)
        {
            var order = Gates(f.X, f.Z, seat); foreach (int g in order) { var path = folk.PathTo(folk.CellOf(f), gates[g], 120); if (path == null) continue; var a = new Actor { F = f, K = seat, Host = seat < 0, Gate = g, Via = Fableyard.Way(g, seat, out _), At = -1 }; Actors.Add(a); if (seat < 0) Teller = a; else seats[seat] = a; folk.Send(f, path, Hook); return true; } return false;
        }
        List<int> Gates(double x, double z, int seat)
        {
            var d = new double[3]; var order = new List<int>(); for (int g = 0; g < 3; g++) { if (gates[g] < 0) continue; Fableyard.Way(g, seat, out double far); d[g] = Hyp(gates[g] % land.W + .5 - x, gates[g] / land.W + .5 - z) + far; order.Add(g); } order.Sort((p, q) => d[p].CompareTo(d[q])); return order;
        }
        public override bool Arrive(Folk.Person f) { if (f.Next != Hook) return false; f.State = "idle"; f.Next = "idle"; var a = Of(f); if (a == null) { f.Wait = .3; return true; } Come(a); a.At = -1; return true; }

        // a seat that is free, the front ones first; −1: none
        int Seat(bool kid) { int best = -1; for (int k = 0; k < seats.Length; k++) if (seats[k] == null && (Watched || Open) && (best < 0 || !kid && Rand() < .35)) best = k; return best; }
        bool Open => C >= 0;
        int Adults { get { int n = 0; foreach (var a in Actors) if (!a.Host && a.H == null) n++; return n; } }
        int Small { get { int n = 0; foreach (var a in Actors) if (a.H != null) n++; return n; } }
        // a neighbour or a child comes to listen
        public bool Invite()
        {
            if (!On || !Open) return false; if (Small < KIDS && Rand() < .6 && Child() is Kids.Kid h) { int s = Seat(true); if (s >= 0) foreach (int g in Gates(h.X, h.Z, s)) if (kids.Invite(h, gates[g], 50)) { var a = new Actor { H = h, K = s, Gate = g, Via = Fableyard.Way(g, s, out _), At = -1 }; seats[s] = a; Actors.Add(a); return true; } }
            int free = 0; foreach (var p in folk.People) if (folk.SceneFree(p)) free++; int n = Adults; if (n >= Math.Max(2, (free + n + 1) / 2)) return false; int seat = Seat(false); if (seat < 0) return false; var f = Nearest(X, Z, 26, false); return f != null && Calls(f, seat);
        }
        Kids.Kid Child() { if (kids == null) return null; Kids.Kid best = null; double least = 20; foreach (var h in kids.List) { if (!kids.Idle(h) || Of(h) != null) continue; double d = Hyp(h.X - X, h.Z - Z); if (d < least) { least = d; best = h; } } return best; }

        // ---- the player comes: whoever has time sits there already
        static bool Eligible(Folk.Person f) => !f.Away && f.CarryR == null && !f.Load && !f.Rest && !f.Hw && !f.Ham && f.Builds == 0;
        void Seats()
        {
            foreach (var a in Actors.ToArray()) if (a.St is "way" or "come") { if (a.H != null) { Take(a); continue; } a.F.Path = null; Take(a); }
            // those who have time first, then those who can leave their work for a while
            var near = new List<(double d, Folk.Person f)>(); int free = 0; foreach (var f in folk.People) { if (Of(f) != null || !Eligible(f)) continue; bool idle = folk.SceneFree(f); if (idle) free++; else if (folk.SceneHolds != null && folk.SceneHolds(f)) continue; near.Add((Hyp(f.X - X, f.Z - Z) + (idle ? 0 : 14), f)); } near.Sort((p, q) => p.d.CompareTo(q.d)); int want = Math.Max(3, Math.Min(6, free / 2)), at = 0;
            Folk.Person Next() { while (at < near.Count) { var f = near[at++].f; if (folk.SceneFree(f) || folk.Leaves(f)) return f; } return null; }
            if (Teller == null) { var who = Next(); if (who == null) return; var t = new Actor { F = who, K = -1, Host = true }; Actors.Add(t); Teller = t; Take(t); } while (Adults < want) { int s = Seat(false); if (s < 0 || !(Next() is Folk.Person f)) break; var a = new Actor { F = f, K = s }; seats[s] = a; Actors.Add(a); Take(a); }
            while (Small < KIDS && Child() is Kids.Kid h) { int s = Seat(true); if (s < 0) break; h.Ok = true; h.St = Kids.GUEST; h.Next = null; h.Path = null; h.Play = -1; h.Grow = 1; h.Hop = 0; var a = new Actor { H = h, K = s }; seats[s] = a; Actors.Add(a); Take(a); }
        }
        // at its place at once
        void Take(Actor a)
        {
            a.High = double.NaN; if (a.Via == null) { double x = a.H != null ? a.H.X : a.F.X, z = a.H != null ? a.H.Z : a.F.Z; int c = a.H != null ? land.Idx((int)Math.Floor(x), (int)Math.Floor(z)) : folk.CellOf(a.F), g = Gates(x, z, a.K).Find(q => folk.PathTo(c, gates[q], 120) != null || c == gates[q]); a.Gate = g; a.Via = Fableyard.Way(g, a.K, out _); if (gates[g] < 0 || c != gates[g] && folk.PathTo(c, gates[g], 120) == null) a.From = c; } a.At = a.Via.Length - 1; a.T = 0; if (a.H == null) { var f = a.F; f.Path = null; f.State = "idle"; f.Next = "idle"; f.Wait = 99; f.Hw = true; } else { a.H.St = Kids.GUEST; a.H.Next = null; a.H.Path = null; }
            if (a.Host) { a.U = Fableyard.TELLS[0]; a.V = Fableyard.TELLS[1]; a.St = "stand"; a.Rot = 0; Show = "rest"; ShowT = RESTS; } else { var s = Fableyard.SEAT[a.K]; a.U = s[0]; a.V = s[1]; a.Rise = 1; a.St = "hear"; a.Stays = 1 + (int)(Rand() * 3); a.Rot = Fableyard.Facing(a.K); } Stand(a);
        }

        protected override double Lift(double u, double v) => Fableyard.Lift(u, v);
        // the way up to the boards or down from them takes its time where the ground lies a step higher or lower
        const double CLIMBS = 1.5; double tick; new void Stand(Actor a, double hop = 0)
        {
            base.Stand(a, a.Rise * (a.H != null ? Fableyard.SITS + .018 : Fableyard.SITS) + hop); double x = a.H != null ? a.H.X : a.F.X, z = a.H != null ? a.H.Z : a.F.Z, ground = land.StandY(x, z), up = a.H != null ? a.H.Hop : a.F.SitY, y = ground + up; if (a.St is "come" or "out" && !double.IsNaN(a.High)) y = a.High + Math.Max(-CLIMBS * tick, Math.Min(CLIMBS * tick, y - a.High)); a.High = y; if (a.H != null) a.H.Hop = y - ground; else a.F.SitY = y - ground;
        }
        double[] Ground(int g) { double x = gates[g] % land.W + .5, z = gates[g] / land.W + .5; return new[] { x + TerraMath.Wdx(x, z) - cx, z + TerraMath.Wdz(x, z) - cz }; }
        // along its way, forwards or back; true: at the end of it
        bool Along(Actor a, double dt, bool back)
        {
            double pace = a.H != null ? WALKS * 1.25 : WALKS; if (!back) { if (a.At + 1 >= a.Via.Length) return true; var p = a.Via[a.At + 1]; if (Go(a, p[0], p[1], dt, pace)) a.At++; return a.At + 1 >= a.Via.Length; }
            if (a.From >= 0 || gates[a.Gate] < 0) return true; var q = a.At >= 0 ? a.Via[a.At] : Ground(a.Gate); if (Go(a, q[0], q[1], dt, pace)) { if (a.At < 0) return true; a.At--; } return false;
        }

        void Frees(Actor a) { if (a.K >= 0 && seats[a.K] == a) seats[a.K] = null; if (a == Teller) Teller = null; a.Rise = 0; if (a.From >= 0) { double x = a.From % land.W + .5, z = a.From / land.W + .5; if (a.H != null) { a.H.X = x; a.H.Z = z; } else { a.F.X = x; a.F.Z = z; } } Frees(a, .4, 1.6); Actors.Remove(a); if (a.H == null) a.F.RotX = 0; }
        void Finish() { for (int k = Actors.Count - 1; k >= 0; k--) { var a = Actors[k]; if (a.H == null && a.St == "way" && a.F.Next == Hook) { a.F.Next = "idle"; a.F.State = "idle"; } Frees(a); } for (int k = 0; k < seats.Length; k++) seats[k] = null; St = "off"; Show = "none"; House = null; Teller = null; C = -1; Play.End(); Play.Dolls.Clear(); Wish = -1; glow.On = false; Hide(); Cool = SHUT + Rand() * 40; }

        public override void Update(double dt, double t)
        {
            Hide(); glow.On = false; clock += dt; tick = dt; Play.Reduced = Reduced; if (Nth == 0) Waiting(dt); if (St == "off") { if ((Cool -= dt) <= 0) Cool = Fine && EveNow < .98 && Start() ? 5 : 14; return; }
            if (House == null || !sites.List.Contains(House) || !House.Done) { Finish(); return; } for (int k = Actors.Count - 1; k >= 0; k--) { var a = Actors[k]; if (!Stays(a)) { if (a == Teller) { Play.End(); Show = "none"; } Lose(a); } }
            if (!Fine && !Watched) Left = Math.Min(Left, 0); if (Teller == null) Left = Math.Min(Left, 0); else if (Watched) Left = Math.Max(Left, 60); Left -= dt; if (Left > 25 && Ready && (next -= dt) <= 0) next = Invite() ? Watched ? 2.5 + Rand() * 3 : 4 + Rand() * 8 : 3; Shows(dt);
            for (int k = Actors.Count - 1; k >= 0; k--) { var a = Actors[k]; if (a.St == "way") continue; a.T += dt; if (a.Host) Keeps(a, dt); else Hears(a, dt); }
            if (Actors.Count == 0) { Finish(); return; } Play.Update(dt); Things(); Sounds(dt);
        }
        // called away: nobody is set down where it stands
        void Lose(Actor a) { if (a.K >= 0 && seats[a.K] == a) seats[a.K] = null; if (a == Teller) Teller = null; if (a.H == null) { a.F.SitY = 0; a.F.RotX = 0; a.F.Hw = false; } Actors.Remove(a); }

        // ---- the show
        public void Ask(int tale) { Wish = tale; if (Show is "tell" or "bow") { Play.End(); Show = "hush"; ShowT = 0; } else if (Show == "rest") ShowT = RESTS; }
        // the line is cut short, or the next fable begins
        public void Skip() { if (Show == "tell") { Play.Step(); Steps(); } else if (Show is "bow" or "rest") { Play.End(); Show = "rest"; ShowT = RESTS; } }
        void Shows(double dt)
        {
            ShowT += dt; if (Teller == null || Teller.St != "stand") return; switch (Show)
            {
                case "none": Show = "rest"; ShowT = 0; break;
                case "rest": if (Left <= 0) break; if (ShowT >= RESTS || ShowT > 2.5 && Listening >= 3) if (Watched || Listening > 0 || ShowT > 26) { Show = "hush"; ShowT = 0; } break;
                case "hush": if (ShowT < HUSH) break; Tale = Wish >= 0 ? Wish % Fables.ALL.Length : Watched ? Chooses(last) : (last + 1) % Fables.ALL.Length; Wish = -1; last = Tale; Play.Begin(Fables.ALL[Tale]); Play.Step(); Show = "tell"; ShowT = 0; Steps(); if (!Watched) Tell("fables", "Во дворе сказителей собираются слушать сказку"); break;
                case "tell": if (Play.Left <= 0) { Play.Step(); Steps(); } break;
                case "bow": if (ShowT >= BOWS) { Play.End(); Show = "rest"; ShowT = 0; } break;
            }
        }
        void Steps() { if (Play.Over) { Show = "bow"; ShowT = 0; Told++; claps = .2; Ended?.Invoke(Tale); foreach (var a in Actors) a.Stays--; return; } knock = .01; laughs = Play.Now.Fun ? Math.Min(Fables.Lasts(Play.Now) * .62, 4.2) : -1; Beep(392, .30, .010, "triangle"); Beep(Play.Line % 2 == 0 ? 587 : 494, .42, .010, "triangle", 0, .10); }
        bool Laughs => Show == "tell" && laughs > -2.6 && laughs <= 0 && Play.Now != null && Play.Now.Fun; bool Claps => Show == "bow" && ShowT > .3 && ShowT < BOWS - .6;
        void Sounds(double dt)
        {
            if (Show == "tell" && laughs > -3) { bool was = laughs > 0; laughs -= dt; if (Play.Now != null && Play.Now.Fun && laughs <= 0 && laughs > -1.9 && Listening > 0 && (was || (int)(laughs * 5.5) != (int)((laughs + dt) * 5.5))) { double f = 430 + 330 * Rand(); Beep(f, .07, .006, "triangle", f * .86); } }
            if (Claps && Listening > 0 && (claps -= dt) <= 0) { claps = .035 + .05 * Rand() + .30 / Math.Max(2, Listening) * Rand(); double f = 1050 + Rand() * 700; Hiss(f, f * .8, .022, .018 * (.6 + .6 * Rand()), .9); }
            if (Show == "tell" && (knock -= dt) <= 0) { knock = .6; foreach (var d in Play.Dolls) if (d.Now != null && d.Now.Does == "hop" && d.Up > .9) { Beep(620 + 90 * d.Kind % 7, .030, .0045, "sine", 380); break; } }
        }

        // ---- the teller
        void Keeps(Actor a, double dt)
        {
            switch (a.St)
            {
                case "come": if (Along(a, dt, false)) { a.St = "stand"; a.T = 0; } break;
                case "stand": Go(a, Fableyard.TELLS[0], Fableyard.TELLS[1], dt, WALKS); Turned(a, .10 * Math.Sin(clock * .6), dt, 5); if (Left <= 0 && Show == "rest" && ShowT > 3 && Actors.Count == 1) { a.St = "out"; a.T = 0; a.At = a.Via.Length - 2; Show = "none"; } break;
                case "out": if (Along(a, dt, true)) { Frees(a); return; } break;
            }
            Stand(a); if (a.H == null) a.F.RotX = a.St != "stand" ? 0 : Show == "bow" ? .26 * Math.Max(0, Math.Sin(Math.PI * Math.Min(1, ShowT % 1.9 / 1.3))) : Show == "tell" ? .05 + .025 * Math.Sin(clock * 2.3) : 0;
        }
        // ---- somebody who listens
        void Hears(Actor a, double dt)
        {
            var s = Fableyard.SEAT[a.K]; var from = a.Via[a.Via.Length - 1]; double face = Fableyard.Facing(a.K), hop = 0; switch (a.St)
            {
                case "come": if (Along(a, dt, false)) { a.St = "sit"; a.T = 0; } break;
                case "sit": case "up":
                    {
                        double q = a.St == "sit" ? a.T / 1.15 : 1 - a.T / 1.05, over = SStep(0, .80, q); a.U = from[0] + (s[0] - from[0]) * over; a.V = from[1] + (s[1] - from[1]) * over; a.Rise = SStep(.15, .85, q); if (a.St == "sit" || q > .5) Turned(a, face, dt, 8);
                        if (a.St == "sit" && q >= 1) { a.St = "hear"; a.T = 0; a.Rise = 1; a.Stays = 1 + (int)(Rand() * 3); } else if (a.St == "up" && q <= 0) { a.Rise = 0; a.St = "out"; a.At = a.Via.Length - 2; } break;
                    }
                case "hear":
                    Turned(a, face + .10 * Math.Sin(clock * .5 + a.Ph * 3), dt, 4); if (!Reduced) hop = Laughs ? Math.Abs(Math.Sin(clock * 11 + a.Ph * 2)) * .012 : Claps && a.H != null ? Math.Abs(Math.Sin(clock * 7 + a.Ph)) * .030 : 0;
                    if (!Watched && Show is "rest" && ShowT > 1 + .6 * a.K && (a.Stays <= 0 || Left <= 0) || Teller == null && a.T > 2 || Wet > .5 && !Watched) { a.St = "up"; a.T = 0; } break;
                case "out": if (Along(a, dt, true)) { Frees(a); return; } break;
            }
            Stand(a, hop); if (a.H == null) a.F.RotX = Laughs && a.St == "hear" ? -.08 : 0;
        }

        // ---- the figures
        void Things()
        {
            foreach (var d in Play.Dolls) Put(d.Kind, d.X, Playlet.High(d), d.Lane, d.Yaw, d.Tilt, d.Size * d.Grown); double eve = EveNow; if (eve > .35 && Ready) { glow.On = true; Out(Fableyard.MIDU, Fableyard.SCREENW + .30, out double x, out double z); glow.X = x; glow.Y = y0 + Fableyard.TOP + .16; glow.Z = z; glow.Power = SStep(.35, .75, eve) * 1.25; }
        }
        void Put(int kind, double x, double high, int lane, double yaw, double tilt, double size) { Out(Fableyard.MIDU + x, Fableyard.SCREENW - .016 - Playlet.DEEP * lane - .055 * Math.Abs(Math.Sin(yaw)) * size, out double wx, out double wz); dolls[kind].Put(M4.T(wx, y0 + Fableyard.TOP - .004 + .006 * lane + high, wz), M4.RY(yaw), M4.RZ(tilt), M4.S(size, size, size)); }
        // nobody is there: three of them look over the screen, waiting
        static readonly (int kind, double x, double tilt)[] WAITS = { (Herds.CUT_FOX, -.095, .05), (Herds.CUT_OWL, .012, -.04), (Herds.CUT_CRAB, .108, .03) };
        void Waiting(double dt)
        {
            if ((counts -= dt) <= 0) { counts = 1; Courts(); } double ax = cx, ay = y0, az = cz; foreach (var b in courts) { double up = At(b) ? Waits : Mate != null && Mate.At(b) ? Mate.Waits : 1; if (up < .03) continue; var o = Evening.Origin(land, b.I, b.J); cx = o[0]; y0 = o[1]; cz = o[2]; for (int k = 0; k < WAITS.Length; k++) Put(WAITS[k].kind, WAITS[k].x, -.17 * (1 - up), k, 0, WAITS[k].tilt + (Reduced ? 0 : .02 * Math.Sin(clock * .7 + k * 2.1)), .82 * Math.Min(1, .35 + up)); } cx = ax; y0 = ay; cz = az;
        }
        double Waits => Show switch { "none" => 1, "rest" => Told > 0 ? SStep(0, .7, ShowT) : 1, "hush" => 1 - SStep(.2, .9, ShowT), _ => 0 };

        // ---- how they stand and where their hands are
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(f); if (a == null || a.St == "way") return; Poses(a, ref stance, ref hands); }
        public override void Pose(Kids.Kid h, ref Figure.Stance stance, ref Figure.Hands hands) { var a = Of(h); if (a == null || a.St == "way") return; Poses(a, ref stance, ref hands); }
        void Poses(Actor a, ref Figure.Stance stance, ref Figure.Hands hands)
        {
            stance = Figure.Stance.Stand; hands = Figure.Hands.Down; if (a.Host) { if (a.St == "stand") hands = Show == "hush" ? Figure.Hands.Wave : Show is "tell" ? Figure.Hands.Hold : Figure.Hands.Down; return; } if (a.Rise > .45) { stance = Figure.Stance.Sit; hands = Figure.Hands.Knees; }
        }
        public void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left) { right = left = null; var a = Of(f); if (a != null) Grasps(a, ref right, ref left); }
        public override void Grasp(Kids.Kid h, out Grips.At? right, out Grips.At? left) { right = left = null; var a = Of(h); if (a != null) Grasps(a, ref right, ref left); }
        void Grasps(Actor a, ref Grips.At? right, ref Grips.At? left)
        {
            if (a.St == "way") return; if (a.Host) { if (a.St != "stand" || Show is not ("tell" or "bow")) return; right = Held(Play.Hand(0), -1); left = Held(Play.Hand(1), 1); return; }
            if (a.St == "hear" && Claps) { double c = .012 + .040 * Math.Abs(Math.Sin(clock * 8.5 + a.Ph * 5)); right = new Grips.At(-c, .262, .118); left = new Grips.At(c, .262, .118); }
        }
        // at the stick of a figure behind the screen, else on the screen's edge
        static Grips.At Held(Playlet.Doll d, int side)
        {
            double x = d != null ? Fableyard.MIDU + d.X - Fableyard.TELLS[0] : side * .095, y = Fableyard.TOP - .030 + (d != null ? Math.Min(0, Playlet.High(d)) + .3 * Math.Max(0, Playlet.High(d)) : .012) - Fableyard.STAGE, z = Fableyard.SCREENW - .020 - (d != null ? Playlet.DEEP * d.Lane : 0) - Fableyard.TELLS[1]; double dx = x - side * Grips.ARM_X, dy = y - Grips.ARM_Y, l = Math.Sqrt(dx * dx + dy * dy + z * z), k = l > Grips.REACH * .98 ? Grips.REACH * .98 / l : 1; return new Grips.At(side * Grips.ARM_X + dx * k, Grips.ARM_Y + dy * k, z * k);
        }

        // ---- what is said
        string Called(Actor a) => a.H != null ? Doings.KidName(a.H.K) : Folk.Name(folk.People.IndexOf(a.F)); public string Name => Tale >= 0 ? Fables.ALL[Tale].Name : "";
        public string Says(Folk.Person f) { var a = Of(f); return a == null ? null : Words(a); }
        public override string Says(Kids.Kid h) { var a = Of(h); return a == null ? null : Words(a); }
        string Words(Actor a)
        {
            if (a.Host) return a.St is "way" or "come" ? "идёт рассказывать сказки" : a.St == "out" ? "уходит со двора сказителей" : Show == "tell" || Show == "bow" ? "рассказывает сказку «" + Name + "»" : "выбирает, какую сказку рассказать"; return a.St is "way" or "come" ? "идёт слушать сказку" : a.St is "up" or "out" ? "уходит, улыбаясь сказке" : Laughs ? "смеётся над сказкой" : Claps ? "хлопает рассказчику" : Show == "tell" ? "слушает сказку" : "ждёт следующую сказку";
        }
        // under the name of the place while the player looks at it; who: 1, those on the benches
        public string Tells(int at)
        {
            if (!On || Teller == null) return Wet >= .3 ? "В дождь сказок не рассказывают" : "Здесь тихо: соседи заняты, сказка начнётся позже"; if (at == 1) { var here = Actors.FindAll(a => !a.Host && a.St is "sit" or "hear"); if (here.Count == 0) return "На скамьях пока никого: садитесь первыми"; var s = Called(here[0]); for (int k = 1; k < here.Count && k < 3; k++) s += (k == here.Count - 1 ? " и " : ", ") + Called(here[k]); if (here.Count > 3) s += " и ещё " + (here.Count - 3); return s + (here.Count == 1 ? " " + Words(here[0]) : Laughs ? ": смеются над сказкой" : Claps ? ": хлопают рассказчику" : Show == "tell" ? ": слушают сказку" : ": ждут следующую сказку"); }
            return !Ready || Teller.St != "stand" ? Called(Teller) + " " + Words(Teller) : Show == "tell" && Play.Now != null ? Play.Now.Text : Show == "hush" ? "Тише, сказка начинается" : Show == "bow" ? "Вот и сказке конец. Зрители хлопают" : Called(Teller) + " выбирает следующую сказку";
        }
    }
}
