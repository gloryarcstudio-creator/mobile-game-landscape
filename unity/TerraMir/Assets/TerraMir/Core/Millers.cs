// Step U1216 (Core/Gristroom): who works in the great windmill that is cut open. Below one hooks a sack of grain on the rope and pulls it up, one holds a sack under the spout and ties it when it is full, one sifts flour; above one takes
// the sacks in, one pours the grain into the hopper, one dresses the furrows of the other stone. A child draws with its finger on the floured boards or sits on the stair. All of it hangs together: what is hoisted is poured, what is
// poured is ground, what is ground fills the sacks. They use the stair one at a time, as in the lighthouse (Core/Keepers).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class HouseLife
    {
        // Grain: how full the hopper is; Meal: how full the sack under the spout; Height: how far the hook is up; Full, Above: how many sacks of flour stand below, how many of grain above
        public sealed class Milling { public double Grain = .72, Meal = .40, Height = .30; public int Full = 3, Above = 1; public bool Hooked = true, Pours; public bool Grinds => Grain > 0 && Meal < 1; internal double Waits, Ties; }
        public double Clock;       // the time of what is drawn, for hands and sounds that keep step (Runtime/HomeView)
        public Milling Mill { get; private set; }
        public const int MOSTFULL = 6, MOSTABOVE = 3; const double EATEN = 1 / 95.0, FILLED = 1 / 62.0, HOISTED = 1 / 6.5, LOWERED = 1 / 4.5, POURED = 1 / 12.0; const string SACKCAT = "спит на мешках";
        static readonly double[] MILLFRONT = { -.185, .150 }, MILLBACK = { -.205, -.265 }, MILLFOOT = { -.425, -.450 }, MILLHEAD = { .335, -.440 }, LANERIGHT = { .345, -.275 }, LANELEFT = { -.205, -.275 }, BYSTONES = { .455, -.250 }, BYHATCH = { -.205, -.080 };

        void Mills(out double doorU, out double doorW)
        {
            doorU = .760 * Math.Sin(P.Gate); doorW = .760 * Math.Cos(P.Gate); Mill = new Milling(); double up = Rooms.MILLUP, half = Math.PI / 2;
            void Add(string does, double u, double w, double y, double rot, Figure.Stance st, Figure.Hands h, string place, double seat = 0, bool child = false, bool grown = true, double beat = 7) => Spots.Add(new Spot { Does = does, U = u, W = w, Base = y, Rot = rot, Stance = st, Hands = h, Seat = y + seat, FromU = u, FromW = w, Place = place, Child = child, Grown = grown, Beat = beat });
            Add("поднимает мешок с зерном", -.120, .078, 0, -half, Figure.Stance.Stand, Figure.Hands.Hold, "hoist"); Add("набирает муку в мешок", Rooms.SPOUT[0] - .140, .070, 0, half, Figure.Stance.Stand, Figure.Hands.Hold, "spout"); Add("просеивает муку", Rooms.SIFTER[0], Rooms.SIFTER[1] - .128, 0, 0, Figure.Stance.Stand, Figure.Hands.Hold, "sift");
            Add("следит за жерновами", .470, -.040, up, -half, Figure.Stance.Stand, Figure.Hands.Down, "hopper"); Add("принимает мешки", -.160, .058, up, -half, Figure.Stance.Stand, Figure.Hands.Down, "catch"); Add("насекает жёрнов", Rooms.DRESSED[0] + .200, Rooms.DRESSED[1] - .004, up, -half, Figure.Stance.Stand, Figure.Hands.Hold, "dress");
            Add("рисует пальцем на муке", .045, .255, 0, -.5, Figure.Stance.Ground, Figure.Hands.Hold, "draw", child: true, grown: false); var s = Rooms.Stairat(6); Add("сидит на ступеньках", s[0], s[2] + .012, s[1], -.10, Figure.Stance.Sit, Figure.Hands.Knees, ONSTAIR, .012, true, false);
        }

        One At(string place) => List.Find(o => o.Settled && o.At != null && o.At.Place == place);
        bool Upfloor(One o) => o.Lift > .02 && o.Lift < Rooms.MILLUP - .02 || o.At != null && o.Way.Count > 0 && Math.Abs(o.At.Base - o.Lift) > .02;
        // where one is wanted: a full sack, an empty hopper, no sacks above; over the stair only while nobody else is on it
        Spot Errand(One o, List<Spot> free)
        {
            bool busy = List.Exists(x => x != o && (Upfloor(x) || (x.At ?? x.Off)?.Place == ONSTAIR)); double here = o.Off != null ? o.Off.Base : o.At != null ? o.At.Base : o.Lift; if (busy) free.RemoveAll(s => Math.Abs(s.Base - here) > .02); if (free.Count == 0) return null; if (o.Child) return free[rnd.Next(free.Count)];
            Spot Free(string place) => free.Find(s => s.Place == place); bool above = List.Exists(x => x != o && !x.Child && x.At != null && x.At.Base > .1), below = List.Exists(x => x != o && !x.Child && x.At != null && x.At.Base < .1);
            if (Mill.Meal > .85 && Free("spout") is Spot full) return full; if (Mill.Grain < .5 && Mill.Above > 0 && Free("hopper") is Spot empty) return empty; if (!above) { var up = free.FindAll(s => s.Base > .1); if (up.Count > 0) return up[rnd.Next(up.Count)]; } if (Mill.Above < 2 && Free("hoist") is Spot rope) return rope; if (!below && Free("spout") is Spot at) return at; return free[rnd.Next(free.Count)];
        }

        // the ways: below round the trough by the left, from the front to the back; above along the lane behind the stones
        void Treads(One o, double u, double w, double y)
        {
            double fu = o.Off != null ? o.Off.FromU : o.U, fw = o.Off != null ? o.Off.FromW : o.W, fy = o.Off != null ? o.Off.Base : o.Lift, up = Rooms.MILLUP; o.Way.Clear(); void Go(double[] at, double h) { var l = o.Way.Count > 0 ? o.Way[o.Way.Count - 1] : new[] { fu, fw, fy }; if (TerraMath.JsHypot(l[0] - at[0], l[1] - at[1]) > .03) o.Way.Add(new[] { at[0], at[1], h }); }
            int Step(double h, double x) { if (h < .012) return -1; if (h > up - .012) return Rooms.FLIGHT; int best = 0; double least = 9; for (int k = 0; k < Rooms.FLIGHT; k++) { double d = Math.Abs(Rooms.Stairat(k)[0] - x); if (d < least) { least = d; best = k; } } return best; }
            int from = Step(fy, fu), to = Step(y, u); bool Front(double z) => z > .03;
            void Aside(double x, double z, bool leaves) { var L = new List<double[]>(); if (x > .2) { L.Add(BYSTONES); L.Add(LANERIGHT); } else { if (z > -.10) L.Add(BYHATCH); L.Add(LANELEFT); } if (!leaves) L.Reverse(); foreach (var q in L) Go(q, up); }      // between a place above and the lane
            if (from == to && from < 0) { if (Front(fw) != Front(w)) { bool ahead = Front(fw); double x = ahead ? fu : u; if (ahead) { if (x > -.05) Go(MILLFRONT, 0); Go(MILLBACK, 0); } else { Go(MILLBACK, 0); if (x > -.05) Go(MILLFRONT, 0); } } Go(new[] { u, w }, 0); if (o.Way.Count == 0) o.Way.Add(new[] { u, w, 0.0 }); return; }
            if (from == to && from == Rooms.FLIGHT) { Aside(fu, fw, true); Aside(u, w, false); Go(new[] { u, w }, up); if (o.Way.Count == 0) o.Way.Add(new[] { u, w, up }); return; }
            if (from < 0) { if (Front(fw)) { if (fu > -.05) Go(MILLFRONT, 0); } Go(MILLBACK, 0); Go(MILLFOOT, 0); } else if (from == Rooms.FLIGHT) { Aside(fu, fw, true); Go(LANERIGHT, up); Go(MILLHEAD, up); }
            if (to > from) for (int k = Math.Max(0, from); k < Math.Min(Rooms.FLIGHT, to + 1); k++) { var p = Rooms.Stairat(k); o.Way.Add(new[] { p[0], p[2], p[1] }); } else for (int k = Math.Min(Rooms.FLIGHT - 1, from); k >= Math.Max(0, to); k--) { var p = Rooms.Stairat(k); o.Way.Add(new[] { p[0], p[2], p[1] }); }
            if (to < 0) { Go(MILLFOOT, 0); Go(MILLBACK, 0); if (Front(w) && u > -.05) Go(MILLFRONT, 0); Go(new[] { u, w }, 0); } else if (to == Rooms.FLIGHT) { Go(MILLHEAD, up); Go(LANERIGHT, up); Aside(u, w, false); Go(new[] { u, w }, up); } else o.Way.Add(new[] { u, w, y });
        }

        // the grain goes down through the mill
        void Grind(double dt)
        {
            var m = Mill; if (m.Grinds) { m.Grain = Math.Max(0, m.Grain - dt * EATEN); m.Meal = Math.Min(1, m.Meal + dt * FILLED); }
            if (m.Meal >= 1 && At("spout") != null) { if ((m.Ties += dt) > 4) { m.Ties = 0; m.Meal = 0; m.Full = m.Full >= MOSTFULL ? 2 : m.Full + 1; } } else m.Ties = 0;      // (now and then a cart takes them away)
            if (m.Pours) { m.Grain = Math.Min(1, m.Grain + dt * POURED); if (m.Grain >= 1 || At("hopper") == null) m.Pours = false; } else if (m.Grain < .5 && m.Above > 0 && At("hopper") != null) { m.Pours = true; m.Above--; }
            if (m.Hooked) { if (m.Height < 1) { if (m.Height > 0 || At("hoist") != null) m.Height = Math.Min(1, m.Height + dt * HOISTED); m.Waits = 0; } else if ((m.Waits += dt) > (At("catch") != null ? 1.6 : 5)) { m.Hooked = false; m.Above = Math.Min(MOSTABOVE, m.Above + 1); m.Waits = 0; } }
            else if (m.Height > 0) { m.Height = Math.Max(0, m.Height - dt * LOWERED); m.Waits = 0; } else if (m.Above < MOSTABOVE && At("hoist") != null) { if ((m.Waits += dt) > 2.4) { m.Hooked = true; m.Waits = 0; } }
        }
        void Millwork(One o)
        {
            if (!o.Settled) return; var m = Mill; switch (o.At.Place)
            {
                case "hoist": bool ropes = m.Hooked && m.Height < 1; o.Does = ropes ? "поднимает мешок с зерном" : m.Height > 0 ? "опускает верёвку" : m.Above < MOSTABOVE ? "цепляет мешок на крюк" : "ждёт у верёвки"; if (ropes) o.Stays = Math.Max(o.Stays, 3); break;
                case "spout": o.Does = m.Meal >= 1 ? "завязывает мешок" : m.Grinds ? "набирает муку в мешок" : "ждёт муку"; if (m.Meal > .9) o.Stays = Math.Max(o.Stays, 5); break;
                case "hopper": o.Does = m.Pours ? "засыпает зерно" : m.Grain <= 0 ? "ждёт зерно" : "следит за жерновами"; if (m.Pours) o.Stays = Math.Max(o.Stays, 3); break;
                case "catch": o.Does = m.Hooked && m.Height > .7 ? "принимает мешок" : "смотрит, как крутятся колёса"; break;
            }
        }

        // where the sieve is just now, and the pick of whoever dresses the stone: how far it is lifted
        public static double[] Sieveat(double t) => new[] { Rooms.SIFTER[0] + .020 * Math.Sin(t * 8.4), .262 + .004 * Math.Sin(t * 16.8), Rooms.SIFTER[1] + .006 * Math.Cos(t * 8.4) };
        public static double Picking(double t) { double k = t * 1.7 % 1; return k < .62 ? Soft(k / .62) : 1 - Soft((k - .62) / .16); }
        public static double[] Pickat(double t) => new[] { Rooms.DRESSED[0] + .098, Rooms.MILLUP + .150 + .060 * Picking(t), Rooms.DRESSED[1] + .012 };
        public static double[] Hookat(double height) => new[] { Rooms.HOIST[0], .205 + (Rooms.MILLUP + .012) * height, Rooms.HOIST[1] };
        // hands on what they hold
        bool Millgrips(One o, double t, out Grips.At right, out Grips.At left)
        {
            right = left = default; if (!o.Settled) return false; double c = Math.Cos(o.Rot), s = Math.Sin(o.Rot); Grips.At To(double u, double y, double w) { double du = u - o.U, dw = w - o.W; return new Grips.At(du * c - dw * s, y - o.Lift, du * s + dw * c); } var m = Mill;
            switch (o.At.Place)
            {
                case "sift": var q = Sieveat(t); right = To(q[0] - .056, q[1] + .014, q[2] - .012); left = To(q[0] + .056, q[1] + .014, q[2] - .012); return true;
                case "hoist": { double u = Rooms.HOIST[0] + .058, w = Rooms.HOIST[1]; bool pulls = m.Hooked && m.Height < 1; double a = pulls ? .062 * Math.Sin(t * 3.4) : .030; right = To(u, .305 + a, w + .004); left = To(u, .305 - a, w - .004); return true; }
                case "spout": { double y = Rooms.SPOUT[0] > 0 ? .024 + .2150 * Sackhigh(m.Meal) : 0; right = To(Rooms.SPOUT[0] - .050, y, Rooms.SPOUT[1] + .026); left = To(Rooms.SPOUT[0] - .050, y, Rooms.SPOUT[1] - .026); return true; }
                case "hopper": if (!m.Pours) return false; right = To(Rooms.STONES[0] + .082, Rooms.MILLUP + .430, .046); left = To(Rooms.STONES[0] + .082, Rooms.MILLUP + .430, -.046); return true;
                case "catch": if (!m.Hooked || m.Height < .85) return false; { double y = Hookat(m.Height)[1] - .060; right = To(Rooms.HOIST[0] + .046, y, Rooms.HOIST[1] + .030); left = To(Rooms.HOIST[0] + .046, y, Rooms.HOIST[1] - .030); return true; }
                case "dress": { var p = Pickat(t); right = To(p[0], p[1], p[2]); left = To(Rooms.DRESSED[0] + .110, Rooms.MILLUP + .104, Rooms.DRESSED[1] - .050); return true; }
                case "draw": right = To(o.U + s * .100 - c * .030 + .012 * Math.Sin(t * 1.9), o.Lift + .012, o.W + c * .100 + s * .030 + .010 * Math.Cos(t * 2.6)); left = To(o.U + s * .060 + c * .070, o.Lift + .020, o.W + c * .060 - s * .070); return true;
            }
            return false;
        }
        // how high the sack under the spout stands: it is slack while it is empty
        public static double Sackhigh(double meal) => .74 + .26 * meal;
    }
}
