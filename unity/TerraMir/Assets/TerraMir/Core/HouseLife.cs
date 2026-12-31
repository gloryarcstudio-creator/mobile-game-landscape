// Step U1187 (Core/Rooms): who is at home in the house whose roof is off, and what they do there: they drink tea, cook at the stove, look out of the window, sit on the bed; the children play on the rug or
// warm themselves on the stove. Whoever is called away goes out of the door, whoever comes home comes in by it. In the room's own frame (Rooms.Plan): u to the right, w to the front.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class HouseLife
    {
        // what can be done where. At: the place; From: where one stands before it, beside the aisle; Seat: how high one sits
        public sealed class Spot { public string Does; public double U, W, Rot, Seat, FromU, FromW; public Figure.Stance Stance; public Figure.Hands Hands; public bool Child, Grown = true; public double Beat = 7; }
        public sealed class One
        {
            public Folk.Person F; public Kids.Kid H; public int K; public bool Child => H != null; public object Who => (object)F ?? H;
            public double U, W, Rot, Lift, Beat; public Figure.Stance Stance; public Figure.Hands Hands; public string Does = ""; public bool Leaves, Settled; public double Greets;      // Greets: so long it still waves to the player
            internal Spot At, Off; internal readonly List<double[]> Way = new List<double[]>(); internal double Stays, Sank;
        }
        public readonly List<One> List = new List<One>(); public readonly List<Spot> Spots = new List<Spot>(); public readonly Rooms.Plan P;
        public double Aisle { get; private set; }      // how far to the front the free way through the room lies
        const double PACE = .42, SMALLPACE = .52, TURN = 7; readonly Random rnd; readonly double inU, inW, passU, farU; double clock;

        public HouseLife(Rooms.Plan p, int seed = 1187)
        {
            P = p; rnd = new Random(seed); double s = p.X, half = Math.PI / 2; double bed = -p.B + 2 * Rooms.BEDWIDE + .008, stove = -p.B + .275; inU = double.IsNaN(p.Door) ? 0 : p.Door; inW = p.B - .07;
            void Add(string does, double u, double w, double rot, Figure.Stance st, Figure.Hands h, double seat = 0, double fu = double.NaN, double fw = double.NaN, bool child = false, bool grown = true, double beat = 7) => Spots.Add(new Spot { Does = does, U = u, W = w, Rot = rot, Stance = st, Hands = h, Seat = seat, FromU = double.IsNaN(fu) ? u : fu, FromW = double.IsNaN(fw) ? Aisle : fw, Child = child, Grown = grown, Beat = beat });
            double cook = s * (p.A - Rooms.STOVE - .035);
            if (p.Small)
            {
                Aisle = stove + .09; passU = inU; double left = Rooms.BedU(p); Add("готовит у печи", cook, stove + .085, Math.PI, Figure.Stance.Stand, Figure.Hands.Work, beat: 3.2);
                foreach (int e in new[] { 1, -1 }) Add(e > 0 ? "отдыхает на кровати" : "штопает на кровати", left + s * e * .105, bed - .055, 0, Figure.Stance.Sit, e > 0 ? Figure.Hands.Knees : Figure.Hands.Hold, Rooms.BED + .012, fw: bed + .10, child: true);
                Add("смотрит в дверь", inU + .02, inW - .06, 0, Figure.Stance.Stand, Figure.Hands.Down);
            }
            else
            {
                double t = Rooms.TableU(p), tw = Rooms.TableW(p); Aisle = (bed + tw - .125) / 2; passU = s * (p.A - .275); double edge = farU = -s * (p.A - .085);
                Add("пьёт чай", t - s * .32, tw, s * half, Figure.Stance.Sit, Figure.Hands.Hold, .12, edge, tw - .11); Add("пьёт чай", t + s * .32, tw, -s * half, Figure.Stance.Sit, Figure.Hands.Hold, .12, passU, tw, child: true);
                Add("готовит у печи", cook, stove + .105, Math.PI, Figure.Stance.Stand, Figure.Hands.Work, beat: 3.2);
                double bu = Rooms.BedU(p) + s * .06; Add("отдыхает на кровати", bu, bed - .055, 0, Figure.Stance.Sit, Figure.Hands.Knees, Rooms.BED + .012, child: true); Add("смотрит в окно", edge, Aisle, -s * half, Figure.Stance.Stand, Figure.Hands.Down);
            }
            Add("играет на коврике", Rooms.RugU(p) + (p.Small ? 0 : -s * .02), Rooms.RugW(p) + .02, -s * .5, Figure.Stance.Ground, Figure.Hands.Hold, 0, child: true, grown: false);
            Add("греется на печи", s * (p.A - Rooms.STOVE + .035), -p.B + .185, 0, Figure.Stance.Sit, Figure.Hands.Knees, .392, cook, Aisle, child: true, grown: false);
        }

        public One Of(object who) { foreach (var o in List) if (o.Who == who) return o; return null; }

        // somebody is at home as the roof comes off (at once), or comes home now
        public One Enter(Folk.Person f, Kids.Kid h, int k, bool already)
        {
            var o = new One { F = f, H = h, K = k, U = inU, W = inW, Rot = Math.PI, Beat = rnd.NextDouble() * 40 }; List.Add(o); Choose(o); if (already && o.At != null) { o.Way.Clear(); Sit(o, 1); o.Stays = 6 + rnd.NextDouble() * 14; } return o;
        }

        // here: those who belong in the room just now; the others go out
        public void Update(double dt, Func<object, bool> here)
        {
            clock += dt; for (int q = List.Count - 1; q >= 0; q--)
            {
                var o = List[q]; bool stays = here(o.Who); if (!stays && !o.Leaves) { o.Leaves = true; Rise(o); Lead(o, inU, inW); o.Does = "выходит из дома"; } else if (stays && o.Leaves) { o.Leaves = false; o.Way.Clear(); Choose(o); }
                if (o.Greets > 0) o.Greets -= dt; double pace = o.Child ? SMALLPACE : PACE; o.Beat += dt * (o.Way.Count > 0 ? 11 : o.At != null ? o.At.Beat : 7);
                if (o.Off != null) { o.Sank -= dt * 3; if (o.Sank > 0) { Part(o, o.Off); continue; } Part(o, o.Off); o.Off = null; o.Sank = 0; }
                if (o.Way.Count > 0)
                {
                    o.Settled = false; o.Stance = Figure.Stance.Stand; o.Hands = Figure.Hands.Down; o.Lift = 0; var to = o.Way[0]; double du = to[0] - o.U, dw = to[1] - o.W, l = Math.Sqrt(du * du + dw * dw); if (l > 1e-6) Face(o, Math.Atan2(du, dw), dt);
                    double step = pace * dt * Math.Max(.25, Math.Cos(Math.Min(1.4, Math.Abs(Stroll.Wrap(Math.Atan2(du, dw) - o.Rot))))); if (l <= step) { o.U = to[0]; o.W = to[1]; o.Way.RemoveAt(0); if (o.Way.Count == 0) { if (o.Leaves) { List.RemoveAt(q); continue; } o.Stays = 12 + rnd.NextDouble() * 16; } } else { o.U += du / l * step; o.W += dw / l * step; }
                    continue;
                }
                if (o.At == null) { if ((o.Stays -= dt) < 0) { o.Stays = 2; Choose(o); } continue; }
                Sit(o, dt); if (o.Settled && o.At.Seat == .12 && List.Exists(x => x != o && x.Settled && x.At.Seat == .12)) { bool talks = Math.Floor(clock / 3.4) % 2 == (o.At == Spots[0] ? 0 : 1); if (talks) o.Hands = Figure.Hands.Talk; o.Does = "беседует за чаем"; }
                if (o.Greets > 0 && o.Settled) o.Hands = Figure.Hands.Wave; if (o.Settled && (o.Stays -= dt) < 0) { o.Stays = 5; if (rnd.NextDouble() < .8) Choose(o); }
            }
        }

        static void Face(One o, double to, double dt) { double off = Stroll.Wrap(to - o.Rot); o.Rot = Stroll.Wrap(o.Rot + Math.Max(-TURN * dt, Math.Min(TURN * dt, off))); }
        // it turns to what it does and takes its seat there
        void Sit(One o, double dt)
        {
            var s = o.At; Face(o, s.Rot, dt); if (Math.Abs(Stroll.Wrap(s.Rot - o.Rot)) > .5) return; o.Sank = Math.Min(1, o.Sank + dt * 3); Part(o, s); o.Does = s.Does; o.Settled = o.Sank >= 1;
        }
        // how far it is on the way from the floor before the place to the place itself, and back
        static void Part(One o, Spot s) { double k = Math.Max(0, o.Sank); k = k * k * (3 - 2 * k); o.U = s.FromU + (s.U - s.FromU) * k; o.W = s.FromW + (s.W - s.FromW) * k; o.Lift = s.Seat * k; o.Stance = o.Sank >= .5 ? s.Stance : Figure.Stance.Stand; o.Hands = o.Sank >= .5 ? s.Hands : Figure.Hands.Down; }
        static void Rise(One o) { if (o.At != null && o.Sank > 0) o.Off = o.At; else if (o.Off == null) o.Sank = 0; o.At = null; o.Settled = false; }

        // another free place in the room; those who are at the table together talk with one another (Hands)
        void Choose(One o)
        {
            var free = new List<Spot>(); foreach (var s in Spots) if (s != o.At && (o.Child ? s.Child : s.Grown) && !List.Exists(x => x != o && (x.At == s || x.Off == s))) free.Add(s); if (free.Count == 0) return;
            if (o.Child) { var own = free.FindAll(s => !s.Grown); if (own.Count > 0 && rnd.NextDouble() < .7) free = own; } var to = free[rnd.Next(free.Count)]; Rise(o); o.At = to; Lead(o, to.FromU, to.FromW); o.Does = o.Child ? "бегает по дому" : "хлопочет по дому";
        }

        // the way through the room: to the aisle, along it, and to the place; from and to the door between the table and the chest
        void Lead(One o, double u, double w)
        {
            double Lane(double x) => P.Small ? x : Math.Abs(x - inU) > 1e-6 && Math.Abs(x - farU) < Math.Abs(x - passU) ? farU : passU;      // on which side of the table
            double fu = o.Off != null ? o.Off.FromU : o.U, fw = o.Off != null ? o.Off.FromW : o.W; o.Way.Clear(); bool door = fw > Aisle + .06, there = w > Aisle + .06; if (door) { double at = Lane(fu); if (Math.Abs(at - fu) > 1e-6) o.Way.Add(new[] { at, fw }); o.Way.Add(new[] { at, Aisle }); } else if (fw < Aisle - .02) o.Way.Add(new[] { fu, Aisle });
            if (there) { double by = Lane(u); o.Way.Add(new[] { by, Aisle }); o.Way.Add(new[] { by, w }); } else o.Way.Add(new[] { u, Aisle }); o.Way.Add(new[] { u, w });
        }

        // what the card says of them
        public string Words()
        {
            var by = new List<string>(); foreach (var o in List) by.Add((o.Child ? Doings.NameOf(o.H) : Folk.Name(o.K)) + " " + o.Does); return string.Join(", ", by);
        }
    }
}
