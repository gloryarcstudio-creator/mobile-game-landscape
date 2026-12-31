// Step U1226 (Core/Smithroom): who works in the smithy that is looked into. The smith takes a bar, heats it in the coals, beats it on the anvil until it cools, heats it once more, and out of the bar come by turns a horseshoe, a weather vane
// and a lantern; then it hisses in the tub and is hung on the wall. Another works the bellows while it heats and files at the vice while it is beaten. A child picks up nails with a magnet, another rubs a horseshoe bright, and by day somebody
// comes for one of the things. Whoever is alone does it all, and then the iron is hot later.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class HouseLife
    {
        public enum Ironsteps { Take, Heat, Beat, Dip, Hang }
        // where something is held, and which way it goes from there: Yaw round the upright, Pitch down from the level
        public sealed class Held
        {
            public readonly double[] At = new double[3]; public double Yaw, Pitch; internal bool Known; }
        public sealed class Ironworks
        {
            public Ironsteps Now = Ironsteps.Heat; public double T, Fire = .7; internal double Was; internal One By;      // Fire: how bright the coals are
            // the piece that is worked: of which kind, how far it is shaped (0 the bar … 4), how hot; Has: there is one; Cold: it has been in the water; Half: how often it has been beaten
            public bool Has = true, Cold; public int Kind, Half = 1, Blows, Dips, Made; public double Shape = 2, Hot = .55, Grown = 1, Since = 9, Steam = 9; public int Stage => Math.Min(4, (int)Math.Floor(Shape + 1e-6)); internal bool Waits;      // Since: seconds since the last blow
            public readonly Held Piece = new Held(), Tongs1 = new Held(), Hammer = new Held(), File = new Held(), Wand = new Held(), Shoe = new Held(); public readonly double[] Magnet = new double[3], Rag = new double[3];
            // the bellows: the turn of the lever, how far the lid is up; the file; the child with the magnet and the one with the rag
            public double Pump, Lid = .20, Filed, Pick, Rub; public int Puffs, Strokes; public bool Pumps, Files, Picks, Rubs, Beats;
            public readonly List<Woven> Wares = new List<Woven>(); public int On(Rests at) => Wares.FindAll(b => b.At == at).Count;
            // where the end of the lid is under the rod, how far the lever is tilted (its end down), where its handle is
            public double Lidend => Rooms.BLASTAT[1] + .0050 + (Rooms.LEVERAT[0] - Rooms.BLASTAT[0]) * Math.Sin(Lid); public double Tilt => Math.Asin(Math.Max(-1, Math.Min(1, (Rooms.LEVERY - Lidend - RODLONG) / Rooms.RODAT)));
            public double[] Handle => new[] { Rooms.LEVERAT[0], Rooms.LEVERY - Rooms.LEVERLONG * Math.Sin(Tilt), Rooms.LEVERAT[1] - .012 - Rooms.LEVERLONG * Math.Cos(Tilt) };
            // which of the three nails the child is after (3: over the tin), and whether the k-th hangs on the magnet, or is on the floor and how large
            public double Round1 => Pick % NAILROUND; public bool Sticks(int k) => Round1 > .72 + k && Round1 < 4.2; public double Lies1(int k) => Round1 < .72 + k ? 1 : Round1 > 5 ? Math.Min(1, (Round1 - 5) / .5) : 0;
        }
        public Ironworks Iron { get; private set; }
        public const double RODLONG = .125, BEAT = .95, NAILROUND = 6, SMITHTURN = -.75; public const int BLOWS1 = 6; const string IRONCATS = "спит на сундуке в тепле"; static readonly string[] FORGES = { "подкову", "флюгер", "фонарь" };
        static readonly double[] IRONDOOR = { .520, .400 }, IRONLANE = { .520, -.060 }, IRONRIGHT = { .150, -.060 }, IRONLEFT = { -.150, -.030 };

        void Smithery(out double doorU, out double doorW)
        {
            doorU = IRONDOOR[0]; doorW = IRONDOOR[1]; Aisle = IRONLEFT[1]; double half = Math.PI / 2; double[] f = Rooms.FORGEAT, a = Rooms.ANVILAT, q = Rooms.QUENCHAT, v = Rooms.VICEAT, k = Rooms.KIDCRATE;
            void Add(string does, double u, double w, double rot, string place, Figure.Hands h, Figure.Stance st = Figure.Stance.Stand, double seat = 0, double fw = double.NaN, bool child = false, bool grown = true, double beat = 7) => Spots.Add(new Spot { Does = does, U = u, W = w, Rot = rot, Stance = st, Hands = h, Seat = seat, FromU = u, FromW = double.IsNaN(fw) ? w : fw, Place = place, Child = child, Grown = grown, Beat = beat });
            Add("греет железо в горне", f[0], f[1] - .205, 0, "forge", Figure.Hands.Work); Add("куёт", a[0], a[1] - .170, 0, "anvil", Figure.Hands.Work, beat: 5); Add("остужает железо в воде", q[0] - .072, q[1] - .125, Math.Atan2(.072, .125), "tub", Figure.Hands.Work); Add("вешает на стену", .150, -.330, Math.PI, "rack", Figure.Hands.Down);
            Add("раздувает мехи", Rooms.LEVERAT[0], .120, 0, "bellows", Figure.Hands.Work); Add("шлифует петлю напильником", v[0] + .121, v[1], -half, "vice", Figure.Hands.Work); Add("смотрит, как куют", .440, -.160, -.70, "watch", Figure.Hands.Down);
            Add("собирает гвозди магнитом", -.135, -.285, -.10, "nails", Figure.Hands.Hold, child: true, grown: false); Add("начищает подкову", k[0], k[1] + .006, .25, "shine", Figure.Hands.Hold, Figure.Stance.Sit, Rooms.CRATEY, k[1] + .095, true, false);
            var c = Iron = new Ironworks(); for (int n = 0; n < 5; n++) c.Wares.Add(new Woven { Dye = n % 3, At = Rests.Shelf, Slot = n }); Ironlays(0);
        }

        // one of those who work here is the smith, the first who came; the other helps
        One Smith() { var c = Iron; if (c.By == null || c.By.Leaves || !List.Contains(c.By)) c.By = List.Find(x => !x.Child && !x.Buyer && !x.Leaves && x.Comes <= 0) ?? List.Find(x => !x.Child && !x.Buyer && !x.Leaves); return c.By; }
        string Ironpost(One o)
        {
            var c = Iron; if (o == Smith()) return c.Now <= Ironsteps.Heat ? "forge" : c.Now == Ironsteps.Beat ? "anvil" : c.Now == Ironsteps.Dip ? "tub" : "rack"; return c.Waits || c.Now > Ironsteps.Beat || c.Now == Ironsteps.Beat && c.Half > 0 && c.T > 1 ? "vice" : "bellows";
        }
        bool Atwall(One but) => List.Exists(x => x != but && (x.At ?? x.Off)?.Place == "rack");
        Spot Ironshift(One o, List<Spot> free)
        {
            if (o.Child) { var w = free.Find(s => s.Place == "nails"); return w != null && (o.At == null || o.At.Place != "shine") ? w : o.At != null ? null : free.Find(s => s.Place == "shine"); } if (!o.Buyer) { string post = Ironpost(o); return free.Find(s => s.Place == post); }
            return o.At == null || o.At.Place != "watch" ? free.Find(s => s.Place == "watch") : Iron.Now < Ironsteps.Dip && Iron.On(Rests.Shelf) >= 2 ? free.Find(s => s.Place == "rack") : null;
        }
        // the way: from the open front past the tub on its right, then before the anvil and the bellows to the left
        void Ironway(One o, double u, double w)
        {
            double fu = o.Off != null ? o.Off.FromU : o.U, fw = o.Off != null ? o.Off.FromW : o.W; o.Way.Clear(); bool Front(double a, double b) => a > .44 && b > .02; int Side(double a) => a > .10 ? 1 : a < -.20 ? -1 : 0; if (Front(fu, fw) && Front(u, w)) { o.Way.Add(new[] { u, w }); return; }
            if (Front(fu, fw)) { o.Way.Add(IRONLANE); fu = IRONLANE[0]; fw = IRONLANE[1]; } int from = Side(fu), to = Side(u); if (from > 0 && to <= 0 && fw > -.25) o.Way.Add(IRONRIGHT); if (from != to && (from < 0 || to < 0)) o.Way.Add(IRONLEFT); if (to > 0 && from <= 0 && w > -.25) o.Way.Add(IRONRIGHT); if (Front(u, w)) o.Way.Add(IRONLANE); o.Way.Add(new[] { u, w });
        }
        string Ironwalk(One o, Spot to)
        {
            var c = Iron; if (o.Child) return to.Place == "nails" ? "бежит собирать гвозди" : "бежит к ящику"; if (o.Buyer) return to.Place == "rack" ? "идёт к готовым вещам" : "заходит в кузницу"; switch (to.Place) { case "anvil": return "несёт раскалённое железо к наковальне"; case "tub": return "несёт " + FORGES[c.Kind] + " к воде"; case "rack": return "несёт " + FORGES[c.Kind] + " на стену"; case "bellows": return "идёт к мехам"; case "vice": return "идёт к верстаку"; } return c.Has ? "снова несёт железо в горн" : "идёт к горну";
        }

        void Ironto(Ironsteps next) { var c = Iron; c.Now = next; c.T = c.Was = 0; }
        void Store() { var c = Iron; int slot = Freeslot(c.Wares, Rests.Shelf, Rooms.HOOKS); if (c.Has && slot >= 0) { var p = c.Piece; var r = new Woven { Dye = c.Kind, U = p.At[0], Y = p.At[1], W = p.At[2], Rot = p.Yaw }; Lay(r, Rests.Shelf, slot, .8); c.Wares.Add(r); c.Made++; } c.Has = false; }
        // what goes on by itself: the coals burn down, the iron grows hot in them and cools outside them; whoever was called away leaves nothing in the air
        void Ironrun(double dt)
        {
            var c = Iron; c.Was = c.T; c.Since += dt; c.Steam += dt; bool pumps = c.Pumps; c.Pumps = c.Files = c.Picks = c.Rubs = c.Beats = false; if (c.By != null && (c.By.Leaves || !List.Contains(c.By))) { c.By = null; if (c.Now >= Ironsteps.Dip) { Store(); Ironto(Ironsteps.Take); } else if (c.Now == Ironsteps.Beat) Ironto(Ironsteps.Heat); }
            c.Fire += ((pumps ? .98 : .40) - c.Fire) * Math.Min(1, dt * .9); if (c.Has) { bool lies = c.Now == Ironsteps.Heat && (c.By == null || c.By.Settled); c.Hot = lies ? Math.Min(c.By == null ? .5 : 1.02, c.Hot + dt * .30 * c.Fire) : Math.Max(c.Cold ? 0 : .10, c.Hot - dt * (c.Now == Ironsteps.Take ? 0 : .072)); }
            c.Wares.RemoveAll(b => b.At == Rests.Sold && !List.Contains(b.Whose));
        }

        void Irontoil(One o, double dt)
        {
            var c = Iron; if (!o.Settled) return; string place = o.At.Place, thing = FORGES[c.Kind]; o.Stays = 9; if (o.Buyer) { Ironshop(o, dt, place); return; } bool Past(double t) => c.Was < t && c.T >= t;
            if (o.Child) { if (place == "nails") { c.Picks = true; c.Pick += dt; o.Does = c.Round1 < 3.2 ? "собирает гвозди магнитом" : c.Round1 < 4.5 ? "ссыпает гвозди в баночку" : "ищет упавшие гвозди"; } else { c.Rubs = true; c.Rub += dt; o.Does = "начищает подкову до блеска"; } return; }
            if (Ironpost(o) != place) { Choose(o); if (o.At == null || Ironpost(o) != o.At.Place) { if (o.At != null && o.At.Place == "tub") o.Does = "ждёт, пока освободится место у стены"; return; } }
            if (o != c.By)
            {
                if (place == "vice") { c.Files = true; double was = c.Filed; c.Filed += dt; if (Math.Floor(c.Filed * 5.6 / (2 * Math.PI)) > Math.Floor(was * 5.6 / (2 * Math.PI))) c.Strokes++; o.Does = "шлифует петлю напильником"; return; }
                bool at = c.By != null && c.By.Settled && c.By.Place == "forge"; if (at && !c.Waits || c.Now == Ironsteps.Beat && c.T > 3) { Pumping(dt); o.Does = "раздувает мехи"; } else o.Does = "отдыхает у мехов"; return;
            }
            c.T += dt; switch (c.Now)
            {
                case Ironsteps.Take:
                    if (!c.Has) { if (Freeslot(c.Wares, Rests.Shelf, Rooms.HOOKS) < 0) { c.Waits = true; c.T = 0; o.Does = "поправляет угли в горне"; return; } c.Waits = false; c.Has = true; c.Cold = false; c.Kind = Ordered > 0 ? Ordered - 1 : (c.Kind + 1) % Herds.IRONKINDS; c.Shape = c.Hot = c.Grown = 0; c.Half = 0; c.Piece.Known = false; }
                    o.Does = "берёт новый прут"; c.Grown = Math.Min(1, c.Grown + dt / .3); if (c.T >= 1.3) Ironto(Ironsteps.Heat); break;
                case Ironsteps.Heat: o.Does = "греет железо в горне"; if (c.Hot >= 1 && c.T > 1) { Ironto(Ironsteps.Beat); Choose(o); } break;
                case Ironsteps.Beat:
                    c.Beats = true; o.Does = "куёт " + thing; if (Math.Floor(c.T / BEAT) > Math.Floor(c.Was / BEAT) && c.T < (BLOWS1 + .9) * BEAT) { c.Blows++; c.Since = 0; c.Shape = Math.Min(2 * (c.Half + 1), c.Shape + 2.0 / BLOWS1); }
                    if (c.T >= BLOWS1 * BEAT + .45) { bool first = c.Half == 0; c.Half = 1; c.Shape = first ? 2 : 4; Ironto(first ? Ironsteps.Heat : Ironsteps.Dip); Choose(o); } break;
                case Ironsteps.Dip:
                    o.Does = "закаляет " + thing + " в воде"; if (Past(.60)) { c.Dips++; c.Steam = 0; } if (c.T > .55) c.Hot = Math.Max(0, c.Hot - dt * 1.3); if (c.T > 1.1) c.Cold = true; if (c.T >= 2.6) { Ironto(Ironsteps.Hang); Choose(o); } break;
                default: o.Does = "вешает " + thing + " на стену"; if (Past(.30)) Store(); if (c.T >= 1.25) { Ironto(Ironsteps.Take); Choose(o); } break;
            }
        }
        void Pumping(double dt) { var c = Iron; c.Pumps = true; double was = c.Pump; c.Pump += dt * 4.0; if (Math.Floor(c.Pump / (2 * Math.PI)) > Math.Floor(was / (2 * Math.PI))) c.Puffs++; }
        void Ironshop(One o, double dt, string place)
        {
            var c = Iron; o.Asks += dt; if (place == "watch") { o.Does = "смотрит, как куют"; if (o.Asks > 8 && !Atwall(o) && Ironshift(o, Spots) != null) { o.Asks = 0; Choose(o); } return; }
            var held = c.Wares.Find(b => b.At == Rests.Sold && b.Whose == o); o.Does = "выбирает, что взять"; if (held == null && o.Asks > 1.6 && c.Wares.Find(b => b.At == Rests.Shelf) is Woven r) { Lay(r, Rests.Sold, 0, .9); r.Whose = o; held = r; } if (held != null) o.Does = "снимает со стены " + FORGES[held.Dye]; if (o.Asks > 3.2) o.Gone = true;
        }

        // a point before somebody, in the room
        static double[] Fromhim(One o, double x, double y, double z) { double cs = Math.Cos(o.Rot), sn = Math.Sin(o.Rot), big = o.Child ? .6 : 1; return new[] { o.U + big * (x * cs + z * sn), o.Lift + big * y, o.W + big * (z * cs - x * sn) }; }
        public static double[] Along1(Held h, double far) { double c = Math.Cos(h.Pitch); return new[] { h.At[0] + far * c * Math.Sin(h.Yaw), h.At[1] - far * Math.Sin(h.Pitch), h.At[2] + far * c * Math.Cos(h.Yaw) }; }
        static void Moves(Held h, double[] to, double yaw, double pitch, double rate, double dt) { double k = h.Known && dt >= 0 ? 1 - Math.Exp(-rate * dt) : 1; if (dt <= 0) k = h.Known ? 0 : 1; for (int i = 0; i < 3; i++) h.At[i] += (to[i] - h.At[i]) * k; h.Yaw = Stroll.Wrap(h.Yaw + Stroll.Wrap(yaw - h.Yaw) * k); h.Pitch += (pitch - h.Pitch) * k; h.Known = true; }
        // where a piece is held whose middle lies there
        static double[] Rested(int kind, int stage, double u, double y, double w, double yaw) { var mid = Herds.Ironmiddle(kind, stage); double cs = Math.Cos(yaw), sn = Math.Sin(yaw); return new[] { u - mid[0] * cs - mid[2] * sn, y + mid[1], w + mid[0] * sn - mid[2] * cs }; }
        // how far the hammer is raised: it falls at the end of each beat
        public static double Raised(double t) { double f = t / BEAT; f -= Math.Floor(f); return f < .50 ? Soft(f / .50) : f < .80 ? 1 : 1 - Math.Pow((f - .80) / .20, 2); }
        void Ironlays(double dt)
        {
            var c = Iron; var by = c.By != null && List.Contains(c.By) ? c.By : null; bool at = by != null && by.Settled; double yaw, pitch; double[] to; double rate = 11;
            // the piece and the tongs that hold it
            if (c.Has)
            {
                if (by == null || c.Now <= Ironsteps.Heat && at) { yaw = .06 * Math.Sin(clock * .9); pitch = .04; to = Rested(c.Kind, c.Stage, Rooms.FORGEAT[0] + .012, Rooms.COALY - .002, Rooms.FORGEAT[1] - .004 + .006 * Math.Sin(clock * 1.7), yaw); if (c.Now == Ironsteps.Take && c.T < .40) { to = new[] { Rooms.BARSAT[0] + .012, .210 + .10 * Math.Max(0, c.T - .15), Rooms.BARSAT[1] }; pitch = Math.PI / 2; yaw = 0; } else if (c.Now == Ironsteps.Take) rate = 7; }
                else if (!at || c.Now == Ironsteps.Hang) { yaw = by.Rot; pitch = c.Cold ? Math.PI / 2 : -.12; to = Fromhim(by, 0, c.Cold ? .262 : .232, c.Cold ? .165 : .180); }
                else if (c.Now == Ironsteps.Beat) { yaw = SMITHTURN + .16 * Math.Sin(c.Blows * 1.9); pitch = 0; to = Rested(c.Kind, c.Stage, Rooms.ANVILAT[0] - .008, Rooms.ANVILY, Rooms.ANVILAT[1] - .002, yaw); rate = 16; }
                else { double low = Soft((c.T - .35) / .30) * (1 - Soft((c.T - 2.15) / .35)); yaw = by.Rot; pitch = 1.16 + (Math.PI / 2 - 1.16) * (c.Cold ? 1 : 0); to = new[] { Rooms.QUENCHAT[0] - .020 * Math.Sin(yaw), .182 - .066 * low + .004 * low * Math.Sin(clock * 14), Rooms.QUENCHAT[1] - .020 * Math.Cos(yaw) }; }
                Moves(c.Piece, to, yaw, pitch, rate, dt);
            }
            if (by == null) Moves(c.Tongs1, new[] { Rooms.FORGEAT[0] + .050, Rooms.COALY + .006, Rooms.FORGEAT[1] - .030 }, .45, .02, 6, dt); else if (c.Has && !(c.Now == Ironsteps.Take && c.T < .40)) Moves(c.Tongs1, c.Piece.At, c.Piece.Yaw, c.Cold ? .10 : c.Piece.Pitch, c.Now == Ironsteps.Take ? 14 : 60, dt);
            else if (at && c.Now == Ironsteps.Take) { double a = clock * 2.2; Moves(c.Tongs1, new[] { Rooms.FORGEAT[0] + .012 + .034 * Math.Cos(a), Rooms.COALY + .016, Rooms.FORGEAT[1] - .030 + .022 * Math.Sin(a) }, .10 * Math.Cos(a), .12, 9, dt); } else Moves(c.Tongs1, Fromhim(by, .104, .098, .100), by.Rot, 1.18, 11, dt);
            // the hammer: on the anvil, or in the smith's hand
            {
                double[] head = { Rooms.ANVILAT[0] - .008, Rooms.ANVILY + .0065 + Herds.HAMMERFACE, Rooms.ANVILAT[1] - .002 }; bool beats = at && c.Now == Ironsteps.Beat; if (beats) { double up = c.T > BLOWS1 * BEAT ? .35 * Soft((c.T - BLOWS1 * BEAT) / .4) : Raised(c.T), turn = .78; Moves(c.Hammer, new[] { head[0] - Herds.HAMMERLONG * Math.Sin(turn), head[1] + .078 * up, head[2] - Herds.HAMMERLONG * Math.Cos(turn) - .018 * up }, turn, -1.12 * up, c.T < .3 ? 14 : 400, dt); }
                else { double turn = -.35; Moves(c.Hammer, new[] { Rooms.ANVILAT[0] - .060 - Herds.HAMMERLONG * Math.Sin(turn), Rooms.ANVILY + Herds.HAMMERFACE, Rooms.ANVILAT[1] - .002 - Herds.HAMMERLONG * Math.Cos(turn) }, turn, 0, 14, dt); }
            }
            { double s = Math.Sin(c.Filed * 5.6), v = Rooms.VICEY + .0145; if (c.Files) Moves(c.File, new[] { Rooms.VICEAT[0] + .052 + .028 * s, v, Rooms.VICEAT[1] + .009 * Math.Sin(c.Filed * .8) }, -Math.PI / 2, 0, 26, dt); else Moves(c.File, new[] { -.505, Rooms.FORGEBENCH + .0065, -.085 }, .45, 0, 9, dt); }
            c.Lid += ((c.Pumps ? .27 + .15 * Math.Cos(c.Pump) : .15) - c.Lid) * (dt <= 0 ? 0 : Math.Min(1, dt * (c.Pumps ? 14 : 1.6)));
            // the magnet on its thread goes from nail to nail and to the tin; the wand comes from the child's hand
            {
                double r = c.Round1; double[] Over(int k) => k < 3 ? Rooms.NAILSAT[k] : Rooms.NAILCAN; int a = r < 3 ? (int)r : r < 4.6 ? 3 : 0, b = r < 1 ? 0 : r < 3 ? (int)r - 1 : r < 4.6 ? 2 : 3; double way = r < 3 ? Soft((r - Math.Floor(r)) / .5) : r < 4.6 ? Soft((r - 3) / .8) : Soft((r - 4.6) / .9), dip = r < 3 ? Math.Sin(Math.PI * Math.Max(0, Math.Min(1, (r - Math.Floor(r) - .35) / .65))) : r < 4.6 ? .30 * Soft((r - 3.7) / .4) : 0; var p0 = Over(b); var p1 = Over(a);
                c.Magnet[0] = p0[0] + (p1[0] - p0[0]) * way + .003 * Math.Sin(clock * 5.1); c.Magnet[1] = Herds.MAGNETLOW + .052 - .044 * dip; c.Magnet[2] = p0[1] + (p1[1] - p0[1]) * way;      // where its thread is tied
                var who = List.Find(x => x.Child && x.Settled && x.At.Place == "nails"); if (who != null) { double du = c.Magnet[0] - who.U, dw = c.Magnet[2] - who.W, turn = Math.Atan2(du, dw), l = Math.Max(.02, Math.Sqrt(du * du + dw * dw) - .0960); Moves(c.Wand, new[] { who.U + l * Math.Sin(turn) - .012, .1120 - .012 * dip, who.W + l * Math.Cos(turn) }, turn, -.22 + .10 * dip, 20, dt); }
                else { c.Magnet[0] = -.052; c.Magnet[1] = Herds.MAGNETLOW; c.Magnet[2] = -.190; Moves(c.Wand, new[] { -.030, .0040, -.250 }, -.62, 0, 6, dt); }      // laid beside the tin
            }
            { var who = List.Find(x => x.Child && x.Settled && x.At.Place == "shine"); if (who != null) { Moves(c.Shoe, Fromhim(who, .030, .245, .150), who.Rot - .5, .95, 20, dt); double a = c.Rub * 7; var g = Along1(c.Shoe, .018 + .014 * Math.Sin(a)); c.Rag[0] = g[0] + .014 * Math.Cos(a); c.Rag[1] = g[1] + .010; c.Rag[2] = g[2] + .006; } else { double[] k = Rooms.KIDCRATE; Moves(c.Shoe, new[] { k[0] - .016, Rooms.CRATEY + .0040, k[1] - .030 }, .3, 0, 6, dt); c.Rag[0] = k[0] + .026; c.Rag[1] = Rooms.CRATEY + .0050; c.Rag[2] = k[1] + .012; } }
            foreach (var r in c.Wares) { var o = r.At == Rests.Sold ? r.Whose : null; Travel(r, r.At == Rests.Shelf ? Rooms.Hookspot(r.Slot) : o == null ? null : Fromhim(o, 0, .268, .150), o == null ? 0 : o.Rot, dt); }
        }

        // the hands: at tongs and hammer, at the bar of the lever, at the file, round what is carried home; the children's at the wand, at rag and shoe
        bool Irongrips(One o, out Grips.At right, out Grips.At left)
        {
            right = left = default; var c = Iron; double cs = Math.Cos(o.Rot), sn = Math.Sin(o.Rot), big = o.Child ? .6 : 1; Grips.At Local(double[] p) { double du = p[0] - o.U, dw = p[2] - o.W; return new Grips.At((du * cs - dw * sn) / big, (p[1] - o.Lift) / big, (du * sn + dw * cs) / big); } Grips.At Near1(double[] p, int side) { var g = Within(Local(p), side); return g.Z < -.015 ? new Grips.At(g.X, g.Y, -.015) : g; } Grips.At Hangs(int side) => new Grips.At(side * .104, .118, .014);
            if (o.Child) { if (!o.Settled) return false; if (o.At.Place == "nails") { right = Near1(c.Wand.At, -1); left = Hangs(1); return true; } right = Near1(c.Rag, -1); left = Near1(Along1(c.Shoe, .004), 1); return true; }
            if (o.Buyer) { var sold = c.Wares.Find(b => b.At == Rests.Sold && b.Whose == o); if (sold == null) return false; right = Near1(new[] { sold.U - cs * .012, sold.Y - .004, sold.W + sn * .012 }, -1); left = Near1(new[] { sold.U + cs * .030, sold.Y - .050, sold.W - sn * .030 }, 1); return true; }
            if (o == c.By)
            {
                bool beats = o.Settled && c.Now == Ironsteps.Beat, both = c.Has || o.Settled && c.Now == Ironsteps.Take; left = Near1(Along1(c.Tongs1, -Herds.TONGHOLD), 1); if (beats) { right = Near1(c.Hammer.At, -1); return true; } if (c.Now == Ironsteps.Hang && o.Settled && c.Wares.Count > 0 && c.T > .3 && c.T < 1.1) { var last = c.Wares[c.Wares.Count - 1]; right = Near1(new[] { last.U, last.Y, last.W }, -1); return true; } right = both ? Near1(Along1(c.Tongs1, -.060), -1) : Hangs(-1); return true;
            }
            if (!o.Settled) return false; if (o.At.Place == "bellows") { var h = c.Handle; right = Near1(new[] { h[0] - .034, h[1], h[2] }, -1); left = Near1(new[] { h[0] + .034, h[1], h[2] }, 1); return true; }
            if (o.At.Place == "vice") { right = Near1(Along1(c.File, -.018), -1); left = Near1(Along1(c.File, .080), 1); return true; } return false;
        }
    }
}
