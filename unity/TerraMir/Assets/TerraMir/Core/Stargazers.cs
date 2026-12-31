// Step U1217 (Core/Astroroom): who is at work in the observatory that is cut open. On the deck one looks through the telescope, another writes down what is seen; below one draws a chart, one winds the model of the planets, which runs down slowly;
// a child turns the globe of the stars or reads in the nook under the deck, beside the cat. By day they look at the spots of the sun through a dark glass, in the evening at the moon, at Saturn and its rings, at the moons of Jupiter, and seek a comet.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class HouseLife
    {
        // Spring: how far the model of the planets is wound up; Ran: how far it has run; Spun: how far the globe is turned; Sees: which of the things in the sky is in the telescope
        public sealed class Heavens { public double Spring = .70, Ran = 3, Spun, Crank, Speed; public int Sees; internal double Next = 14; public bool Winds; }
        public Heavens Sky { get; private set; }
        public static readonly string[] BYNIGHT = { "разглядывает кратеры на Луне", "любуется кольцами Сатурна", "считает спутники Юпитера", "ищет в небе комету", "разглядывает Млечный Путь" }, BYDAY = { "считает пятна на Солнце", "разглядывает дневную Луну", "протирает линзы телескопа" };
        const double RUNSDOWN = 1 / 130.0, WOUNDUP = 1 / 9.0; const string STARCAT = "спит под телескопом";
        static readonly double[] ASTROLEFT = { -.165, -.045 }, ASTROBACK = { -.170, -.300 }, ASTROFOOT = { -.262, -.430 }, ASTROFRONT = { -.115, .125 }, ASTRORIGHT = { .085, .150 }, ASTRONOOK = { .250, .090 }, ASTROHEAD = { .215, -.415 }, ASTROTURN = { .310, -.350 }, ASTROEYE = { .425, -.200 };

        void Gazes(out double doorU, out double doorW)
        {
            doorU = -.720; doorW = 0; Sky = new Heavens(); double up = Rooms.SKYUP, half = Math.PI / 2;
            void Add(string does, double u, double w, double y, double rot, Figure.Stance st, Figure.Hands h, string place, double seat = 0, bool child = false, bool grown = true, double beat = 7) => Spots.Add(new Spot { Does = does, U = u, W = w, Base = y, Rot = rot, Stance = st, Hands = h, Seat = y + seat, FromU = u, FromW = w, Place = place, Child = child, Grown = grown, Beat = beat });
            var eye = Rooms.Tubeat(Rooms.EYE); Add(BYDAY[0], eye[0] + .112, .004, up, -half, Figure.Stance.Stand, Figure.Hands.Hold, "gaze", beat: 12); Add("записывает наблюдения", Rooms.SKYDESK[0] + .122, Rooms.SKYDESK[1], up, -half, Figure.Stance.Stand, Figure.Hands.Hold, "note");
            Add("чертит карту звёздного неба", Rooms.CHARTDESK[0], Rooms.CHARTDESK[1] - .142, 0, 0, Figure.Stance.Stand, Figure.Hands.Hold, "chart"); Add("заводит модель планет", Rooms.PLANETS[0] + .222, Rooms.PLANETS[1] + .012, 0, -half, Figure.Stance.Stand, Figure.Hands.Hold, "planets");
            Add("крутит звёздный глобус", Rooms.STARGLOBE[0] - .150, Rooms.STARGLOBE[1], 0, half, Figure.Stance.Stand, Figure.Hands.Hold, "globe", child: true, grown: false); Add("читает про созвездия", .318, -.075, 0, -.15, Figure.Stance.Ground, Figure.Hands.Hold, "nook", child: true, grown: false);
        }

        bool Upstep(One o) => o.Lift > .02 && o.Lift < Rooms.SKYUP - .02 || o.At != null && o.Way.Count > 0 && Math.Abs(o.At.Base - o.Lift) > .02;
        // somebody is always at the telescope in the evening; on the stair only one at a time
        Spot Watch(One o, List<Spot> free)
        {
            double here = o.Off != null ? o.Off.Base : o.At != null ? o.At.Base : o.Lift; if (List.Exists(x => x != o && Upstep(x))) free.RemoveAll(s => Math.Abs(s.Base - here) > .02); if (free.Count == 0) return null; if (o.Child) return free[rnd.Next(free.Count)];
            Spot Free(string place) => free.Find(s => s.Place == place); if (Free("gaze") is Spot at && (Night || rnd.NextDouble() < .55)) return at; if (Sky.Spring < .35 && Free("planets") is Spot wind) return wind; return free[rnd.Next(free.Count)];
        }

        void Heavenwards(One o, double u, double w, double y)
        {
            double fu = o.Off != null ? o.Off.FromU : o.U, fw = o.Off != null ? o.Off.FromW : o.W, fy = o.Off != null ? o.Off.Base : o.Lift, up = Rooms.SKYUP; o.Way.Clear(); void Go(double[] at, double h) { var l = o.Way.Count > 0 ? o.Way[o.Way.Count - 1] : new[] { fu, fw, fy }; if (TerraMath.JsHypot(l[0] - at[0], l[1] - at[1]) > .03 || Math.Abs(l[2] - h) > .01) o.Way.Add(new[] { at[0], at[1], h }); }
            int Step(double h, double x) { if (h < .012) return -1; if (h > up - .012) return Rooms.RUNGS; int best = 0; double least = 9; for (int k = 0; k < Rooms.RUNGS; k++) { double d = Math.Abs(Rooms.Rungat(k)[0] - x); if (d < least) { least = d; best = k; } } return best; } int from = Step(fy, fu), to = Step(y, u);
            // from a place below to the middle of it all, left of the pier; and back again
            List<double[]> Lane(double x, double z) { var L = new List<double[]>(); if (z < -.24 && x < .1) L.Add(ASTROBACK); else if (x > .20 && z < .20) { L.Add(ASTRONOOK); L.Add(ASTRORIGHT); L.Add(ASTROFRONT); } else if (x > .04) { L.Add(ASTRORIGHT); L.Add(ASTROFRONT); } else if (z > .10) L.Add(ASTROFRONT); return L; }
            void Out(double x, double z) { foreach (var q in Lane(x, z)) Go(q, 0); } void Back(double x, double z) { var L = Lane(x, z); L.Reverse(); foreach (var q in L) Go(q, 0); } void Over(double x, double z, bool leaves) { var L = new List<double[]>(); if (x > .36) L.Add(ASTROEYE); L.Add(ASTROTURN); L.Add(ASTROHEAD); if (!leaves) L.Reverse(); foreach (var q in L) Go(q, up); }
            if (from < 0 && to < 0) { var a = Lane(fu, fw); var b = Lane(u, w); int same = 0; while (same < a.Count && same < b.Count && a[a.Count - 1 - same] == b[b.Count - 1 - same]) same++; for (int k = 0; k < a.Count - Math.Max(0, same - 1); k++) Go(a[k], 0); if (same == 0) Go(ASTROLEFT, 0); for (int k = b.Count - 1 - same; k >= 0; k--) Go(b[k], 0); Go(new[] { u, w }, 0); if (o.Way.Count == 0) o.Way.Add(new[] { u, w, 0.0 }); return; }
            if (from == to && from == Rooms.RUNGS) { if (fu > .36 != u > .36) Go(ASTROEYE, up); Go(new[] { u, w }, up); if (o.Way.Count == 0) o.Way.Add(new[] { u, w, up }); return; }
            if (from < 0) { Out(fu, fw); if (!(fw < -.24 && fu < .1)) Go(ASTROLEFT, 0); Go(ASTROBACK, 0); Go(ASTROFOOT, 0); } else if (from == Rooms.RUNGS) Over(fu, fw, true);
            if (to > from) for (int k = Math.Max(0, from); k < Math.Min(Rooms.RUNGS, to + 1); k++) { var q = Rooms.Rungat(k); o.Way.Add(new[] { q[0], q[2], q[1] }); } else for (int k = Math.Min(Rooms.RUNGS - 1, from); k >= Math.Max(0, to); k--) { var q = Rooms.Rungat(k); o.Way.Add(new[] { q[0], q[2], q[1] }); }
            if (to < 0) { Go(ASTROFOOT, 0); Go(ASTROBACK, 0); if (!(w < -.24 && u < .1)) { Go(ASTROLEFT, 0); Back(u, w); } Go(new[] { u, w }, 0); } else if (to == Rooms.RUNGS) { Over(u, w, false); Go(new[] { u, w }, up); } else o.Way.Add(new[] { u, w, y });
        }

        void Wheels(double dt)
        {
            var s = Sky; s.Winds = List.Exists(o => o.Settled && o.At != null && o.At.Place == "planets") && (s.Spring < .97 && s.Winds || s.Spring < .60); if (s.Winds) { s.Spring = Math.Min(1, s.Spring + dt * WOUNDUP); s.Crank += dt * 4.6; } else s.Spring = Math.Max(0, s.Spring - dt * RUNSDOWN);
            double want = s.Winds ? .35 : Math.Min(1, s.Spring * 5); s.Speed += (want - s.Speed) * Math.Min(1, dt * 1.6); s.Ran += dt * s.Speed; if (List.Exists(o => o.Settled && o.At != null && o.At.Place == "globe")) s.Spun += dt * (.55 + .45 * Math.Sin(Clock * .7)); if ((s.Next -= dt) <= 0) { s.Next = 12 + 8 * rnd.NextDouble(); s.Sees++; }
        }
        void Starwork(One o)
        {
            if (!o.Settled) return; switch (o.At.Place) { case "gaze": { var L = Night ? BYNIGHT : BYDAY; o.Does = L[Sky.Sees % L.Length]; break; } case "planets": o.Does = Sky.Winds ? "заводит модель планет" : "смотрит, как бегут планеты"; if (Sky.Winds) o.Stays = Math.Max(o.Stays, 3); break; }
        }

        // what the crank of the model is at just now, and the pen on the chart
        public double[] Crankat() => new[] { Rooms.CRANKED[0] + .004, Rooms.CRANKED[1] + .022 * Math.Sin(Sky.Crank), Rooms.CRANKED[2] + .022 * Math.Cos(Sky.Crank) };
        bool Stargrips(One o, double t, out Grips.At right, out Grips.At left)
        {
            right = left = default; if (!o.Settled) return false; double c = Math.Cos(o.Rot), s = Math.Sin(o.Rot); Grips.At To(double u, double y, double w) { double du = u - o.U, dw = w - o.W; return new Grips.At(du * c - dw * s, y - o.Lift, du * s + dw * c); }
            switch (o.At.Place)
            {
                case "gaze": { var q = Rooms.Tubeat(Rooms.EYE + .070); var l = Rooms.Tubeat(-.585); right = To(q[0] + .006, q[1] - .026, .050 + .003 * Math.Sin(t * .9)); left = To(l[0] + .012, l[1] - .044, -.034); return true; }
                case "note": right = To(Rooms.SKYDESK[0] + .014, o.At.Base + .206 + .002 * Math.Sin(t * 7), Rooms.SKYDESK[1] - .018 + .012 * Math.Sin(t * 1.3)); left = To(Rooms.SKYDESK[0] + .030, o.At.Base + .200, Rooms.SKYDESK[1] + .044); return true;
                case "chart": right = To(Rooms.CHARTDESK[0] - .022 + .020 * Math.Sin(t * 1.1), .226 + .002 * Math.Sin(t * 6), Rooms.CHARTDESK[1] - .010 + .010 * Math.Sin(t * 1.7)); left = To(Rooms.CHARTDESK[0] + .060, .224, Rooms.CHARTDESK[1] - .030); return true;
                case "planets": if (!Sky.Winds) return false; { var q = Crankat(); right = To(q[0] + .008, q[1], q[2]); left = To(Rooms.PLANETS[0] + .096, .166, Rooms.PLANETS[1] - .060); return true; }
                case "globe": right = To(Rooms.STARGLOBE[0] - .052, .186, Rooms.STARGLOBE[1] + .036 + .016 * Math.Sin(t * 1.4)); left = To(Rooms.STARGLOBE[0] - .058, .158, Rooms.STARGLOBE[1] - .046); return true;
                case "nook": right = To(o.U + s * .098 - c * .040, .150, o.W + c * .098 + s * .040); left = To(o.U + s * .098 + c * .040, .150, o.W + c * .098 - s * .040); return true;
            }
            return false;
        }
    }
}
