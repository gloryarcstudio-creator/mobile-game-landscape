// Step U1194 (Core/Concert): who plays and who looks on in the people's hall. One of the grown-ups plays the accordion at the foot of the stage all evening, two others make each number, the rest sit on the benches. A number is
// made ready behind the curtain, it opens, a song of the game is played to its end (Core/Minstrel), all clap, the curtain closes, and two others get up.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed partial class HouseLife
    {
        public enum Scene { Making, Opening, Playing, Bowing, Closing }
        // Act: which number (Rooms.MOON, FENCE, SHIP); T: seconds since the scene began; Curtain: 0 closed … 1 open; Played: how many numbers have begun; Lasts: how long the one that is played goes on
        public sealed class Stagework { public Scene Is; public int Act, Played; public double T, Curtain, Lasts = 30, Cheer; public One A, B; internal readonly Dictionary<object, int> Turns = new Dictionary<object, int>(); }
        public Stagework Show { get; private set; }
        public const double DRAWS = 1.5, CLAPS = 4.6; const double RING = .170, RINGW = -.370; static readonly string[] NUMBERS = { "поёт песню", "пляшет", "играет сценку" };

        void Programme(out double doorU, out double doorW)
        {
            doorU = 0; doorW = P.B - .070; Aisle = 0; Show = new Stagework { Act = Rooms.SHIP }; void Add(string does, double u, double w, double rot, Figure.Stance st, Figure.Hands h, string place, double seat = 0, double fu = double.NaN, double fw = double.NaN, bool child = false, bool grown = true, double beat = 6) => Spots.Add(new Spot { Does = does, U = u, W = w, Rot = rot, Stance = st, Hands = h, Seat = seat, FromU = double.IsNaN(fu) ? u : fu, FromW = double.IsNaN(fw) ? w : fw, Child = child, Grown = grown, Place = place, Beat = beat });
            Add("играет на аккордеоне", Rooms.BAND[0], Rooms.BAND[1], .42, Figure.Stance.Sit, Figure.Hands.Hold, "band", .122, fw: Rooms.BAND[1] + .100);
            foreach (int e in new[] { -1, 1 }) Add(NUMBERS[Rooms.MOON], e * .115, -.330, e * -.10, Figure.Stance.Stand, Figure.Hands.Talk, "act0", Rooms.DECK, beat: 3); foreach (int e in new[] { -1, 1 }) Add(NUMBERS[Rooms.FENCE], e * RING, RINGW, 0, Figure.Stance.Stand, Figure.Hands.Hold, "act1", Rooms.DECK); foreach (int e in new[] { -1, 1 }) Add(NUMBERS[Rooms.SHIP], e * .170, Rooms.SHIPW - .062, 0, Figure.Stance.Stand, e < 0 ? Figure.Hands.Up : Figure.Hands.Work, "act2", Rooms.DECK, beat: 2.4);
            foreach (double w in Rooms.ROWS) foreach (double b in Rooms.BENCHES) for (int k = -1; k <= 1; k++) Add("ждёт начала", b + k * Rooms.NEXTSEAT, w, Math.PI, Figure.Stance.Sit, Figure.Hands.Knees, "seat", .124, fw: w == Rooms.ROWS[0] ? Rooms.FIRSTLANE : Rooms.LASTLANE, child: true);
            foreach (int e in new[] { -1, 1 }) Add("пьёт чай из самовара", Rooms.TEATABLE[0] + e * .110, Rooms.TEATABLE[1] + .235, Math.PI, Figure.Stance.Stand, Figure.Hands.Hold, "tea-room", child: true); Add("читает афишу", -1.290, .390, -Math.PI / 2, Figure.Stance.Stand, Figure.Hands.Down, "playbill", child: true); Add("выбирает костюм", Rooms.RACK[0] - .040, Rooms.RACK[1] + .300, Math.PI, Figure.Stance.Stand, Figure.Hands.Work, "costumes", child: true, beat: 3);
        }

        One Band => List.Find(o => !o.Child && !o.Leaves); bool Acts(One o) => Show.A == o || Show.B == o;
        // who makes the next number: those who have done so least often
        void Cast()
        {
            var band = Band; Show.A = Show.B = null; var by = List.FindAll(o => !o.Child && !o.Leaves && o != band).OrderBy(o => Show.Turns.TryGetValue(o.Who, out int n) ? n : 0).Take(2).ToList(); if (by.Count > 0) Show.A = by[0]; if (by.Count > 1) Show.B = by[1]; foreach (var o in by) Show.Turns[o.Who] = (Show.Turns.TryGetValue(o.Who, out int n) ? n : 0) + 1;
        }
        // the first who are here as the roof comes off have their parts at once
        void Enlist(One o) { if (o.Child || o == Band || Show.Is != Scene.Making || Show.T > 0 || Show.B != null) return; if (Show.A == null) Show.A = o; else Show.B = o; Show.Turns[o.Who] = 1; }

        Spot Part2(One o, List<Spot> free)
        {
            string at = o == Band ? "band" : Acts(o) ? "act" + Show.Act : ""; if (at != "") { if (o.At != null && o.At.Place == at) return null; var own = free.FindAll(s => s.Place == at); return own.Count == 0 ? null : at == "band" ? own[0] : own.Find(s => s.U < 0 == (o == Show.A)) ?? own[0]; }
            bool on = Show.Is == Scene.Opening || Show.Is == Scene.Playing || Show.Is == Scene.Bowing; free.RemoveAll(s => s.Place == "band" || s.Place.StartsWith("act")); var seats = free.FindAll(s => s.Place == "seat"); if (o.At != null && o.At.Place == "seat" && (on || rnd.NextDouble() < .7)) return null;
            if (seats.Count > 0 && (on || clock < .5 || rnd.NextDouble() < .55)) { var first = seats.FindAll(s => s.W < .2 == o.Child); if (first.Count > 0 && rnd.NextDouble() < .75) seats = first; return seats[rnd.Next(seats.Count)]; } free.RemoveAll(s => s.Place == "seat"); return free.Count > 0 ? free[rnd.Next(free.Count)] : null;
        }

        void Perform(double dt)
        {
            var s = Show; s.T += dt; s.Cheer = Math.Max(0, s.Cheer - dt); if (s.A != null && (s.A.Leaves || !List.Contains(s.A))) s.A = null; if (s.B != null && (s.B.Leaves || !List.Contains(s.B))) s.B = null; void To(Scene next) { s.Is = next; s.T = 0; }
            switch (s.Is)
            {
                case Scene.Making:
                    if (s.A == null && s.B == null && s.T > .5) { Cast(); if (s.A != null) { Choose(s.A); if (s.B != null) Choose(s.B); } } bool ready = s.A != null || s.B != null; foreach (var o in List) if (o == Band || Acts(o)) ready &= o.Settled; if (s.T > 1.1 && ready || s.T > 24 && s.A != null) { To(Scene.Opening); foreach (var o in List.ToArray()) if (!o.Leaves && o.Settled && o != Band && !Acts(o) && o.At.Place != "seat") Choose(o); } break;
                case Scene.Opening: s.Curtain = Math.Min(1, s.Curtain + dt / DRAWS); if (s.Curtain >= 1) { To(Scene.Playing); s.Played++; s.Lasts = Minstrel.Lasts(Songbook.CONCERT[s.Act]); } break;
                case Scene.Playing: if (s.T >= s.Lasts) To(Scene.Bowing); break;
                case Scene.Bowing: if (s.T >= CLAPS) To(Scene.Closing); break;
                default:
                    s.Curtain = Math.Max(0, s.Curtain - dt / DRAWS); if (s.Curtain > 0) break; To(Scene.Making); Nextact(); break;
            }
        }
        // the player touches the stage: they clap at once
        public void Applaud() { if (Show != null) Show.Cheer = 2.6; }
        public bool Clapping(One o) => Show != null && o.Settled && o.At.Place == "seat" && (Show.Is == Scene.Bowing || Show.Cheer > 0 || Intime(o)); bool Intime(One o) => Show.Is == Scene.Playing && Show.Act == Rooms.FENCE && Show.T > 5 && Show.T < Show.Lasts - 1; bool Dances(One o) => Show != null && Show.Is == Scene.Playing && Show.Act == Rooms.FENCE && o.Settled && o.At.Place == "act1";

        // what they do in their places just now
        void Turnout(One o)
        {
            var s = Show; bool plays = s.Is == Scene.Playing, bows = s.Is == Scene.Bowing; if (!o.Settled) return; switch (o.At.Place)
            {
                case "band": o.Does = plays ? "играет на аккордеоне" : bows ? "кланяется" : "листает ноты"; break;
                case "act0": case "act1": case "act2": o.Hands = bows ? Figure.Hands.Wave : plays || s.Is == Scene.Opening ? o.At.Hands : Figure.Hands.Down; o.Does = plays ? NUMBERS[s.Act] : bows ? "кланяется" : "готовится к выходу"; if (plays && s.Act == Rooms.MOON) o.Rot = o.At.Rot + .15 * Math.Sin(s.T * 1.15 + (o == s.A ? 0 : .6)) * Math.Min(1, s.T); else if (plays && s.Act == Rooms.SHIP) o.Lift = Rooms.DECK + Rolling(s.T) * .009 + .009; break;
                case "seat": o.Does = bows || s.Cheer > 0 ? "хлопает артистам" : !plays && s.Is != Scene.Opening ? "ждёт начала" : s.Act == Rooms.MOON ? "слушает песню" : s.Act == Rooms.SHIP ? "смотрит сценку" : "хлопает в такт"; break;
            }
        }
        // how the ship lies on the waves: −1 … 1
        public static double Rolling(double t) => .65 * Math.Sin(t * 1.55) + .35 * Math.Sin(t * 2.35 + .8);

        // two dance in a ring, each now and then round itself; at the end they are where they began
        void Prance(One o, double dt)
        {
            var s = Show; double all = s.Lasts, x = Math.Min(1, s.T / all), way = x * x * (3 - 2 * x), beat = Songbook.CONCERT[Rooms.FENCE].Tempo / 60, side = o == s.A || s.A == null ? Math.PI : 0, a = 2 * Math.PI * Math.Round(all / 7.5) * way + side, on = Soft(s.T / 1.2) * Soft((all - s.T) / 1.4); o.Does = NUMBERS[Rooms.FENCE]; o.Stance = Figure.Stance.Stand; o.Beat += dt * 7;
            o.U = RING * Math.Cos(a); o.W = RINGW + RING * .84 * Math.Sin(a); o.Lift = Rooms.DECK + .024 * on * Math.Abs(Math.Sin(Math.PI * beat * s.T)); double turn = s.T / 5.8 + (side > 0 ? .5 : 0), round = turn - Math.Floor(turn), spin = on > .99 && round < .30 ? 2 * Math.PI * Soft(round / .30) : 0, to = Math.Atan2(-Math.Sin(a), .84 * Math.Cos(a)); Face(o, Stroll.Wrap((on > .3 ? to : 0) + spin), dt * 1.5);
        }
        static double Soft(double x) { x = Math.Max(0, Math.Min(1, x)); return x * x * (3 - 2 * x); }

        // how far the accordion is open (Core/Strangers), and where the hands are of those who play, clap or dance; false: as their place has them
        public double Bellows(double t) => Show != null && Show.Is == Scene.Playing ? 1.02 + .36 * Math.Sin(t * 2.4) + .08 * Math.Sin(t * 5.3) : .66;
        public bool Grasp(One o, double t, out Grips.At right, out Grips.At left)
        {
            right = left = default; if (Works != null) return Turns(o, out right, out left); if (Sky != null) return Stargrips(o, t, out right, out left); if (Mill != null) return Millgrips(o, t, out right, out left); if (Bakes != null) return Handles(o, t, out right, out left); if (Web != null) return Loomgrips(o, out right, out left); if (Make != null) return Joingrips(o, out right, out left); if (Barn != null) return Barngrips(o, t, out right, out left); if (Iron != null) return Irongrips(o, out right, out left); if (Gang != null) return Sawgrips(o, out right, out left); if (Depot != null) return Depotgrips(o, out right, out left); if (Bank != null) return Bankgrips(o, out right, out left); if (Eats(o)) return Nibbles(o, t, out right, out left); if (Evenings) return Homegrips(o, out right, out left); if (Show == null || !o.Settled) return false; if (o.At.Place == "band") { double wide = Bellows(t); right = Strangers.Squeezes(wide, -1); left = Strangers.Squeezes(wide, 1); return true; }
            if (Clapping(o)) { bool time = Show.Is == Scene.Playing && Show.Cheer <= 0; double beat = time ? Songbook.CONCERT[Rooms.FENCE].Tempo / 60 : 3.1 + (o.K * 7 % 10) * .11, open = time ? Math.Abs(Math.Sin(Math.PI * beat * Show.T)) : .5 + .5 * Math.Sin(2 * Math.PI * beat * t + o.K * 2.1), x = .010 + .052 * open; right = new Grips.At(-x, .232 + .010 * open, .132 - .020 * open); left = new Grips.At(x, .232 + .010 * open, .132 - .020 * open); return true; }
            if (Dances(o)) { double k = Soft(Show.T / 1.2) * Soft((Show.Lasts - Show.T) / 1.4), swing = Math.Sin(t * 6.6 + (o == Show.A ? 0 : 1.6)); right = new Grips.At(-.110 - .020 * k + .018 * swing * k, .165 + .265 * k, .030 + .020 * swing * k); left = new Grips.At(.108, .165, .012); return true; }
            return false;
        }

        // the ways: along the lane before the benches or behind them, between the benches or past them on the right, and up the steps
        void Backstage(One o, double u, double w)
        {
            double fu = o.Off != null ? o.Off.FromU : o.U, fw = o.Off != null ? o.Off.FromW : o.W; o.Way.Clear(); void Go(double x, double z) { var l = o.Way.Count > 0 ? o.Way[o.Way.Count - 1] : new[] { fu, fw }; if (TerraMath.JsHypot(l[0] - x, l[1] - z) > 1e-3) o.Way.Add(new[] { x, z }); }
            bool On(double x, double z) => z < Rooms.STAGEFRONT && x < Rooms.STAIREND && x > -Rooms.STAGEHALF; bool from = On(fu, fw), to = On(u, w); double x0 = fu, z0 = fw < .25 ? Rooms.FIRSTLANE : Rooms.LASTLANE, z1 = w < .25 ? Rooms.FIRSTLANE : Rooms.LASTLANE; const double TOPSTEP = .700;
            if (from && to) { Go(u, w); if (o.Way.Count == 0) o.Way.Add(new[] { u, w }); return; } if (from) { Go(TOPSTEP, Rooms.STAIRW); Go(Rooms.ASIDE, Rooms.STAIRW); Go(Rooms.ASIDE, Rooms.FIRSTLANE); x0 = Rooms.ASIDE; z0 = Rooms.FIRSTLANE; } else Go(x0, z0); double x1 = to ? Rooms.ASIDE : u; if (to) z1 = Rooms.FIRSTLANE;
            if (z0 != z1) { double best = Math.Abs(x0) + Math.Abs(x1) <= Math.Abs(Rooms.ASIDE - x0) + Math.Abs(Rooms.ASIDE - x1) ? 0 : Rooms.ASIDE; Go(best, z0); Go(best, z1); } Go(x1, z1); if (to) { Go(Rooms.ASIDE, Rooms.STAIRW); Go(TOPSTEP, Rooms.STAIRW); } Go(u, w); if (o.Way.Count == 0) o.Way.Add(new[] { u, w });
        }

        static string Named(One o) => o.Child ? Doings.NameOf(o.H) : Folk.Name(o.K);
        string Announce()
        {
            var s = Show; var who = new List<string>(); foreach (var o in new[] { s.A, s.B }) if (o != null) who.Add(Named(o)); bool two = who.Count > 1; string names = string.Join(" и ", who); int seen = List.Count(o => !Acts(o) && o != Band && !o.Leaves); string rest = seen > 0 ? ". Зрителей:\u00a0" + seen : ""; var band = Band;
            if (who.Count == 0) return (band != null ? Named(band) + " " + (band.Settled ? band.Does : "идёт к сцене") : "Сцена пока пуста") + rest; switch (s.Is)
            {
                case Scene.Opening: case Scene.Playing: return names + (s.Act == Rooms.MOON ? two ? " поют песню о луне" : " поёт песню о луне" : s.Act == Rooms.FENCE ? two ? " пляшут" : " пляшет" : two ? " играют сценку о море" : " играет сценку о море") + (band != null ? ", " + Named(band) + " играет на аккордеоне" : "") + rest;
                case Scene.Bowing: case Scene.Closing: return names + (two ? " кланяются, зал хлопает" : " кланяется, зал хлопает") + rest;
                default: return "Занавес закрыт: " + names + (two ? " готовят" : " готовит") + (s.Act == Rooms.MOON ? " песню" : s.Act == Rooms.FENCE ? " пляску" : " сценку о море") + rest;
            }
        }
        // the numbers as the playbill gives them
        public static readonly string[] BILL = { "«Лодочка», песня о луне", "«У плетня», пляска", "«Попутный ветер», сценка о море" };
    }
}
