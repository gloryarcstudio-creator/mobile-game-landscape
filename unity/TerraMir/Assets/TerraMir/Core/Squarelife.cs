// Step U1250: what the scenes in the places of leisure have in common (Core/Fablelife: the storytellers' court, step U1249; Core/Ringlife: the yard for rings). Two troupes go round the places of one kind, never both in the same one.
// Neighbours who are free and children come over the map to a gate, step up on the boards and take one of the places; afterwards they go back the same way. When the player looks at it all of them are there at once: whoever has time,
// then those who can leave their work for a while.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public abstract class Squarelife : Gathering
    {
        public const double WALKS = .50;                        // how fast one walks there
        public readonly int Nth; public Squarelife Mate; public bool Watched; public double Left { get; protected set; }
        protected readonly Kids kids; protected readonly int[] gates; protected readonly Actor[] seats; protected double next, tick; readonly List<Building> courts = new List<Building>();

        // the kind of the place, where one steps up (from the building's middle), the way over the boards from there to a place (−1: the one in front), how high the floor is
        protected abstract string Kind { get; } protected abstract double[][] Ins { get; } protected abstract double[][] Road(int gate, int place, out double far); protected virtual double Aslant => 0; protected virtual int Youngest => 4;      // Aslant: how the building is turned on its cells; Youngest: so many children at most
        // somebody stands at its place at once; what is set back when it begins, and when it is over; where there is room (−1: nowhere)
        protected abstract void Put(Actor a); protected abstract void Begins(); protected abstract void Ends(); protected abstract int Vacant(bool kid);
        protected virtual bool Fronts => false;                 // one of them has a part of its own (place −1): without that one nothing begins
        protected virtual double Seated(Actor a) => 0;          // how much higher than the floor it is drawn
        public Actor Lead { get; protected set; }
        // how somebody stands, where the hands are, what they do just now (Runtime/FolkView, Core/Doings)
        public abstract void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands); public abstract void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left); public abstract string Says(Folk.Person f);
        protected string Called(Actor a) => a.H != null ? Doings.KidName(a.H.K) : Folk.Name(folk.People.IndexOf(a.F));

        protected Squarelife(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids, int nth, int places, int ins, int seed) : base(land, lands, sites, folk, seed + nth) { Nth = nth; this.kids = kids; Invites(kids); gates = new int[ins]; seats = new Actor[places]; for (int k = 0; k < ins; k++) gates[k] = -1; }

        bool Stands(Building b) => b.T == Kind && b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J));
        public List<Building> Courts() { courts.Clear(); foreach (var b in sites.List) if (Stands(b)) courts.Add(b); return courts; }
        public bool At(Building b) => On && b != null && House == b;
        Building Choose() { var L = Courts().FindAll(b => Mate == null || !Mate.At(b)); return L.Count == 0 || Nth > 0 && L.Count < 2 && Mate != null && !Mate.On ? null : L[(K + Nth) % L.Count]; }
        protected bool Fine => Wet < .3; public bool On => St == "on"; public double Yard => y0; protected bool Open => C >= 0;
        public override bool Takes(int c) => On && c >= 0 && Array.IndexOf(gates, c) >= 0;

        void Settle(Building b) { House = b; var o = Evening.Origin(land, b.I, b.J); cx = o[0]; y0 = o[1]; cz = o[2]; dir = Aslant; X = b.I + 1; Z = b.J + 1; Gy = y0; C = -1; for (int k = 0; k < gates.Length; k++) { gates[k] = Gate(b, Ins[k]); if (C < 0) C = gates[k]; } }
        protected virtual int Gate(Building b, double[] at) => Spot(b, at[0], at[1], 1);      // step U1260: the cell from which one steps up there, −1: none
        public bool Reached(int i, int j) { var b = new Building { I = i, J = j }; foreach (var g in Ins) if (Spot(b, g[0], g[1], 1) >= 0) return true; return false; }

        // somebody begins: the free one who lives nearest. now: the player waits for it, all of them are there at once
        public bool Start(bool now = false, Building at = null)
        {
            if (On && !now) return false; Why = "no court"; var b = at ?? Choose(); if (b == null || !Stands(b)) return false; if (On && House != b) Finish(); if (!On) { Settle(b); St = "on"; Left = Opens + More * Rand(); next = 3 + Rand() * 3; Lead = null; Begins(); } Why = "";
            if (now) { Fills(); return Actors.Count > 0 && (!Fronts || Lead != null) || Fail(); } Why = "no way"; if (C < 0) return Fail(); var f = Nearest(X, Z, 34, false); Why = "nobody free"; if (f == null) return Fail(); Why = "too far"; if (!Calls(f, Fronts ? -1 : Vacant(false))) return Fail(); Why = ""; K++; return true;
        }
        protected virtual double Opens => 210; protected virtual double More => 110; protected virtual double Shut => 60;      // seconds: how long it goes on, how long it is quiet
        bool Fail() { if (Actors.Count == 0) { St = "off"; House = null; C = -1; } return false; }
        // over the map to the gate from which it is the shortest way, then over the boards
        protected bool Calls(Folk.Person f, int seat)
        {
            foreach (int g in Gates(f.X, f.Z, seat)) { var path = folk.PathTo(folk.CellOf(f), gates[g], 120); if (path == null) continue; var a = new Actor { F = f, K = seat, Host = seat < 0, Gate = g, Via = Road(g, seat, out _), At = -1 }; Seat(a); folk.Send(f, path, Hook); return true; } return false;
        }
        protected void Seat(Actor a) { if (!Actors.Contains(a)) Actors.Add(a); if (a.K < 0) Lead = a; else seats[a.K] = a; }
        List<int> Gates(double x, double z, int seat)
        {
            var d = new double[gates.Length]; var order = new List<int>(); for (int g = 0; g < gates.Length; g++) { if (gates[g] < 0) continue; Road(g, seat, out double far); d[g] = Hyp(gates[g] % land.W + .5 - x, gates[g] / land.W + .5 - z) + far; order.Add(g); } order.Sort((p, q) => d[p].CompareTo(d[q])); return order;
        }
        public override bool Arrive(Folk.Person f) { if (f.Next != Hook) return false; f.State = "idle"; f.Next = "idle"; var a = Of(f); if (a == null) { f.Wait = .3; return true; } Come(a); a.At = -1; return true; }

        protected int Adults { get { int n = 0; foreach (var a in Actors) if (!a.Host && a.H == null) n++; return n; } }
        protected int Small { get { int n = 0; foreach (var a in Actors) if (a.H != null) n++; return n; } }
        // a neighbour or a child comes too
        public bool Invite()
        {
            if (!On || !Open) return false; if (Small < Youngest && Rand() < .6 && Child() is Kids.Kid h) { int s = Vacant(true); if (s >= 0) foreach (int g in Gates(h.X, h.Z, s)) if (kids.Invite(h, gates[g], 50)) { Seat(new Actor { H = h, K = s, Gate = g, Via = Road(g, s, out _), At = -1 }); return true; } }
            int free = 0; foreach (var p in folk.People) if (folk.SceneFree(p)) free++; int n = Adults; if (n >= Math.Max(2, (free + n + 1) / 2)) return false; int seat = Vacant(false); if (seat < 0) return false; var f = Nearest(X, Z, 26, false); return f != null && Calls(f, seat);
        }
        Kids.Kid Child() { if (kids == null) return null; Kids.Kid best = null; double least = 20; foreach (var h in kids.List) { if (!kids.Idle(h) || Of(h) != null) continue; double d = Hyp(h.X - X, h.Z - Z); if (d < least) { least = d; best = h; } } return best; }

        // ---- the player comes: whoever has time is there already
        static bool Eligible(Folk.Person f) => !f.Away && f.CarryR == null && !f.Load && !f.Rest && !f.Hw && !f.Ham && f.Builds == 0;
        protected virtual int Wanted(int free) => Math.Max(3, Math.Min(6, free / 2));
        void Fills()
        {
            foreach (var a in Actors.ToArray()) if (a.St is "way" or "come") { if (a.H == null) a.F.Path = null; Take(a); }
            // those who have time first, then those who can leave their work for a while
            var near = new List<(double d, Folk.Person f)>(); int free = 0; foreach (var f in folk.People) { if (Of(f) != null || !Eligible(f)) continue; bool idle = folk.SceneFree(f); if (idle) free++; else if (folk.SceneHolds != null && folk.SceneHolds(f)) continue; near.Add((Hyp(f.X - X, f.Z - Z) + (idle ? 0 : 14), f)); } near.Sort((p, q) => p.d.CompareTo(q.d)); int want = Wanted(free), at = 0;
            Folk.Person Next() { while (at < near.Count) { var f = near[at++].f; if (folk.SceneFree(f) || folk.Leaves(f)) return f; } return Actors.Count < 3 ? folk.Yields?.Invoke() : null; }
            if (Fronts && Lead == null) { var who = Next(); if (who == null) return; var t = new Actor { F = who, K = -1, Host = true }; Seat(t); Take(t); } while (Adults < want) { int s = Vacant(false); if (s < 0 || !(Next() is Folk.Person f)) break; var a = new Actor { F = f, K = s }; Seat(a); Take(a); }
            while (Small < Youngest && Child() is Kids.Kid h) { int s = Vacant(true); if (s < 0) break; h.Ok = true; h.St = Kids.GUEST; h.Next = null; h.Path = null; h.Play = -1; h.Grow = 1; h.Hop = 0; var a = new Actor { H = h, K = s }; Seat(a); Take(a); }
        }
        // at its place at once; who finds no way home from there goes back to where it was
        protected void Take(Actor a)
        {
            a.High = double.NaN; if (a.Via == null) { double x = a.H != null ? a.H.X : a.F.X, z = a.H != null ? a.H.Z : a.F.Z; int c = a.H != null ? land.Idx((int)Math.Floor(x), (int)Math.Floor(z)) : folk.CellOf(a.F), g = Gates(x, z, a.K).Find(q => folk.PathTo(c, gates[q], 120) != null || c == gates[q]); a.Gate = g; a.Via = Road(g, a.K, out _); if (gates[g] < 0 || c != gates[g] && folk.PathTo(c, gates[g], 120) == null) a.From = c; }
            a.At = a.Via.Length - 1; a.T = 0; if (a.H == null) { var f = a.F; f.Path = null; f.State = "idle"; f.Next = "idle"; f.Wait = 99; f.Hw = true; } else { a.H.St = Kids.GUEST; a.H.Next = null; a.H.Path = null; } Put(a); Rise(a);
        }

        // ---- over the boards. The way up to them or down from them takes its time where the ground lies a step higher or lower
        const double CLIMBS = 1.5;
        protected void Rise(Actor a, double hop = 0)
        {
            Stand(a, Seated(a) + hop); double x = a.H != null ? a.H.X : a.F.X, z = a.H != null ? a.H.Z : a.F.Z, ground = land.StandY(x, z), up = a.H != null ? a.H.Hop : a.F.SitY, y = ground + up; if (a.St is "come" or "out" && !double.IsNaN(a.High)) y = a.High + Math.Max(-CLIMBS * tick, Math.Min(CLIMBS * tick, y - a.High)); a.High = y; if (a.H != null) a.H.Hop = y - ground; else a.F.SitY = y - ground;
        }
        double[] Ground(int g) { double x = gates[g] % land.W + .5, z = gates[g] / land.W + .5; double u = x + TerraMath.Wdx(x, z) - cx, v = z + TerraMath.Wdz(x, z) - cz; if (dir == 0) return new[] { u, v }; double co = Math.Cos(dir), si = Math.Sin(dir); return new[] { u * co - v * si, u * si + v * co }; }
        // along its way, forwards or back; true: at the end of it
        protected bool Along(Actor a, double dt, bool back)
        {
            double pace = a.H != null ? WALKS * 1.25 : WALKS; if (!back) { if (a.At + 1 >= a.Via.Length) return true; var p = a.Via[a.At + 1]; if (Go(a, p[0], p[1], dt, pace)) a.At++; return a.At + 1 >= a.Via.Length; }
            if (a.From >= 0 || gates[a.Gate] < 0) return true; var q = a.At >= 0 ? a.Via[a.At] : Ground(a.Gate); if (Go(a, q[0], q[1], dt, pace)) { if (a.At < 0) return true; a.At--; } return false;
        }
        protected void Leaves(Actor a) { a.St = "out"; a.T = 0; a.At = a.Via.Length - 2; }

        protected virtual void Freed(Actor a) { }
        protected void Frees(Actor a) { Freed(a); if (a.K >= 0 && seats[a.K] == a) seats[a.K] = null; if (a == Lead) Lead = null; a.Rise = 0; if (a.From >= 0) { double x = a.From % land.W + .5, z = a.From / land.W + .5; if (a.H != null) { a.H.X = x; a.H.Z = z; } else { a.F.X = x; a.F.Z = z; } } Frees(a, .4, 1.6); Actors.Remove(a); if (a.H == null) a.F.RotX = 0; }
        protected void Finish() { for (int k = Actors.Count - 1; k >= 0; k--) { var a = Actors[k]; if (a.H == null && a.St == "way" && a.F.Next == Hook) { a.F.Next = "idle"; a.F.State = "idle"; } Frees(a); } for (int k = 0; k < seats.Length; k++) seats[k] = null; St = "off"; House = null; Lead = null; C = -1; Ends(); Hide(); Cool = Shut + Rand() * 40; }
        // the player waits for somebody elsewhere (Folk.Yields): one of those who look on here goes there, from the gate; while the player looks at this place nobody does
        public Folk.Person Yield()
        {
            if (!On || Watched) return null; Actor a = null; foreach (var q in Actors) if (q.H == null && (q.From >= 0 || gates[q.Gate] >= 0) && (a == null || q.K > a.K)) a = q; if (a == null) return null;
            if (a.St == "way") { a.F.Path = null; a.F.Next = "idle"; a.F.State = "idle"; } else if (a.From < 0) { a.F.X = gates[a.Gate] % land.W + .5; a.F.Z = gates[a.Gate] / land.W + .5; } Frees(a); return a.F;
        }
        // called away: nobody is set down where it stands
        void Lose(Actor a) { Freed(a); if (a.K >= 0 && seats[a.K] == a) seats[a.K] = null; if (a == Lead) Lead = null; if (a.H == null) { a.F.SitY = 0; a.F.RotX = 0; a.F.Hw = false; } Actors.Remove(a); }

        // ---- each frame: what is there always, what goes on, what each of them does, what is drawn
        protected virtual void Always(double dt) { } protected virtual bool Calling => true; protected abstract void Goes(double dt); protected abstract void Acts(Actor a, double dt); protected abstract void Things(double dt);
        public override void Update(double dt, double t)
        {
            Hide(); clock += dt; tick = dt; Always(dt); if (St == "off") { if ((Cool -= dt) <= 0) Cool = Fine && EveNow < .98 && Start() ? 5 : 14; return; }
            if (House == null || !sites.List.Contains(House) || !House.Done) { Finish(); return; } for (int k = Actors.Count - 1; k >= 0; k--) if (!Stays(Actors[k])) Lose(Actors[k]);
            if (!Fine && !Watched || Fronts && Lead == null) Left = Math.Min(Left, 0); else if (Watched) Left = Math.Max(Left, 60); Left -= dt; if (Left > 25 && Calling && (next -= dt) <= 0) next = Invite() ? Watched ? 2.5 + Rand() * 3 : 4 + Rand() * 8 : 3; Goes(dt);
            for (int k = Actors.Count - 1; k >= 0; k--) { var a = Actors[k]; if (a.St == "way") continue; a.T += dt; Acts(a, dt); } if (Actors.Count == 0) { Finish(); return; } Things(dt);
        }
    }
}
