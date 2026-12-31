// Step U1195 (Core/Lightroom): who keeps the lighthouse that is cut open: one boils the kettle, one plaits a rope, above one keeps the log and one winds up the clockwork that turns the light; a child sails a toy ship over the floor or
// sits on the stair. They go up and down the winding stair, one at a time. The clockwork runs as long as its weight sinks.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class HouseLife
    {
        // Wound: how far the weight is up, 0 … 1; Crank: how far the crank has been turned; Turned: how far the light has
        public sealed class Clockwork { public double Wound = .55, Crank, Turned; public bool Winds; }
        public Clockwork Works { get; private set; }
        const double RUNS = 1 / 150.0, WINDS = 1 / 14.0, SPIN = .70; const string WINDING = "заводит механизм маяка", LISTENS = "слушает, как идёт механизм", ONSTAIR = "stair"; static readonly double[] UNDER1 = { 0, .135 }, ABOVE = { .010, .040 }, FOOTSTAIR = { .232, .092 }, HEADSTAIR = { -.205, .045 };

        void Watches(out double doorU, out double doorW)
        {
            doorU = .470 * Math.Sin(P.Gate); doorW = .470 * Math.Cos(P.Gate); Works = new Clockwork(); double up = Rooms.LIGHTUP, half = Math.PI / 2, e = Math.Sin(P.Gate) > .05 ? -1 : 1;
            void Add(string does, double u, double w, double y, double rot, Figure.Stance st, Figure.Hands h, double seat = 0, double fu = double.NaN, double fw = double.NaN, string place = "", bool child = false, bool grown = true, double beat = 7) => Spots.Add(new Spot { Does = does, U = u, W = w, Base = y, Rot = rot, Stance = st, Hands = h, Seat = y + seat, FromU = double.IsNaN(fu) ? u : fu, FromW = double.IsNaN(fw) ? w : fw, Place = place, Child = child, Grown = grown, Beat = beat });
            Add("кипятит чайник", -.135, .050, 0, -half - .15, Figure.Stance.Stand, Figure.Hands.Work, place: "stove", beat: 3); Add("плетёт канат", Rooms.TOWERSTOOL[0], Rooms.TOWERSTOOL[1], 0, -.35, Figure.Stance.Sit, Figure.Hands.Hold, .122, fu: Rooms.TOWERSTOOL[0] - .040, fw: Rooms.TOWERSTOOL[1] + .105, place: "rope", child: true);
            Add("ведёт вахтенный журнал", .135, .018, up, half, Figure.Stance.Stand, Figure.Hands.Hold, place: "log"); Add(WINDING, -.136, -.060, up, half + .38, Figure.Stance.Stand, Figure.Hands.Work, place: "crank", beat: 5);
            Add("пускает кораблик по полу", e * .130, .235, 0, e * -.7, Figure.Stance.Ground, Figure.Hands.Hold, place: "toy", child: true, grown: false); var s = Rooms.Stepat(8); Add("сидит на ступеньках", s[0], s[2], s[1], -.45, Figure.Stance.Sit, Figure.Hands.Knees, .012, place: ONSTAIR, child: true, grown: false);
        }

        bool Upstairs1(One o) => o.Lift > .02 && o.Lift < Rooms.LIGHTUP - .02 || o.At != null && o.Way.Count > 0 && Math.Abs(o.At.Base - o.Lift) > .02;      // on the stair, or on the way over it
        // a free place; over the stair only while nobody else is on it
        Spot Station(One o, List<Spot> free)
        {
            bool busy = List.Exists(x => x != o && (Upstairs1(x) || (x.At ?? x.Off)?.Place == ONSTAIR)); double here = o.Off != null ? o.Off.Base : o.At != null ? o.At.Base : o.Lift; if (busy) free.RemoveAll(s => Math.Abs(s.Base - here) > .02); if (free.Count == 0) return null;
            if (!o.Child && Works.Wound < .30) { var turn = free.Find(s => s.Place == "crank"); if (turn != null && !List.Exists(x => x.At != null && x.At.Place == "crank")) return turn; } if (!o.Child && !List.Exists(x => x != o && !x.Child && x.At != null && x.At.Base > .1)) { var above = free.FindAll(s => s.Base > .1); if (above.Count > 0) return above[rnd.Next(above.Count)]; } return free[rnd.Next(free.Count)];
        }

        // the way over the two floors and the stair; each of its points has a height
        void Climbs(One o, double u, double w, double y)
        {
            double fu = o.Off != null ? o.Off.FromU : o.U, fw = o.Off != null ? o.Off.FromW : o.W, fy = o.Off != null ? o.Off.Base : o.Lift; o.Way.Clear(); void Go(double x, double z, double h) => o.Way.Add(new[] { x, z, h }); double up = Rooms.LIGHTUP; int Step(double h, double x, double z) { if (h < .012) return -1; if (h > up - .012) return Rooms.STEPS; int best = 0; double least = 9; for (int k = 0; k < Rooms.STEPS; k++) { var p = Rooms.Stepat(k); double d = TerraMath.JsHypot(p[0] - x, p[2] - z); if (d < least) { least = d; best = k; } } return best; }
            int from = Step(fy, fu, fw), to = Step(y, u, w); bool Near(double[] hub, double x, double z) => TerraMath.JsHypot(hub[0] - x, hub[1] - z) < .06; double Straight(double[] hub) => TerraMath.JsHypot(fu - u, fw - w);
            if (from == to && (from < 0 || from == Rooms.STEPS)) { var hub = from < 0 ? UNDER1 : ABOVE; if (Straight(hub) > .12 && !Near(hub, fu, fw) && !Near(hub, u, w)) Go(hub[0], hub[1], y); Go(u, w, y); return; }
            if (from < 0) { if (!Near(UNDER1, fu, fw) && fu < .12) Go(UNDER1[0], UNDER1[1], 0); Go(FOOTSTAIR[0], FOOTSTAIR[1], 0); } else if (from == Rooms.STEPS) { if (!Near(ABOVE, fu, fw)) Go(ABOVE[0], ABOVE[1], up); Go(HEADSTAIR[0], HEADSTAIR[1], up); }
            if (to > from) for (int k = Math.Max(0, from); k < Math.Min(Rooms.STEPS, to + 1); k++) { var p = Rooms.Stepat(k); Go(p[0], p[2], p[1]); } else for (int k = Math.Min(Rooms.STEPS - 1, from); k >= Math.Max(0, to); k--) { var p = Rooms.Stepat(k); Go(p[0], p[2], p[1]); }
            if (to < 0) { Go(FOOTSTAIR[0], FOOTSTAIR[1], 0); if (!Near(UNDER1, u, w) && u < .12) Go(UNDER1[0], UNDER1[1], 0); Go(u, w, 0); } else if (to == Rooms.STEPS) { Go(HEADSTAIR[0], HEADSTAIR[1], up); if (!Near(ABOVE, u, w)) Go(ABOVE[0], ABOVE[1], up); Go(u, w, up); }
        }

        // the weight sinks and turns the light; whoever stands at the crank winds it up again
        void Runs(double dt)
        {
            var c = Works; var by = List.Find(o => o.Settled && o.At.Place == "crank"); if (by != null && !c.Winds && c.Wound < .92) c.Winds = true; if (by == null || c.Wound >= 1) c.Winds = false;
            if (c.Winds) { c.Wound = Math.Min(1, c.Wound + dt * WINDS); c.Crank += dt * 3.6; } else c.Wound = Math.Max(0, c.Wound - dt * RUNS); if (c.Wound > 0) c.Turned += dt * SPIN;
        }
        // whoever has wound it up listens for a while, then goes about something else
        void Tends(One o) { if (!o.Settled || o.At.Place != "crank") return; o.Does = Works.Winds ? WINDING : LISTENS; if (Works.Winds) o.Stays = Math.Max(o.Stays, 5); else o.Hands = Figure.Hands.Down; }
        // the hands of whoever turns the crank go round with it
        bool Turns(One o, out Grips.At right, out Grips.At left)
        {
            right = left = default; if (!o.Settled || o.At.Place != "crank" || !Works.Winds) return false; double c = Math.Cos(o.Rot), s = Math.Sin(o.Rot), a = Works.Crank, y = Rooms.CRANK[1] - .046 * Math.Cos(a), u = Rooms.CRANK[0] - .046, w = Rooms.CRANK[2] - .046 * Math.Sin(a), du = u - o.U, dw = w - o.W; double x = du * c - dw * s, z = du * s + dw * c, h = y - o.Lift; right = new Grips.At(x - .016, h, z); left = new Grips.At(x + .016, h, z); return true;
        }
    }
}
