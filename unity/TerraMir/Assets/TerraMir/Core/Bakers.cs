// Step U1196 (Core/Breadroom): who works in the bakery that is looked into. One kneads and shapes loaves on the board; when it is full another puts them into the oven with the peel, watches them turn brown, takes them out and carries
// the board to the shelves. A customer looks round, takes a loaf, pays at the counter and goes with it, and the next one comes. A child eats a bun on the stool.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class HouseLife
    {
        public enum Lies { Board, Peel, Oven, Rack, Basket, Held }
        // a loaf: which shape, how far it is baked (0 … 1), where it lies; Near: how much of the way there it has gone
        public sealed class Bread { public int Shape, Slot; public double Baked, U, Y, W, Rot; public Lies At; internal double Fu, Fy, Fw, Near = 1, Takes = 1; public int Look => Baked < .30 ? 0 : Baked < .78 ? 1 : 2; }
        public enum Batch { Shape, Load, Bake, Unload, Carry, Put, Back }
        public sealed class Bakework
        {
            public Batch Now = Batch.Shape; public double T, Kneaded, Slide, Peel, Carried; public int N, Sold, Out, Guest; public bool Shoves; public readonly List<Bread> Loaves = new List<Bread>(); internal One By, At; internal double Was; internal int Made;      // T: how long the step takes already, N: how many loaves of the board are done with; Slide: how far the peel is in the oven; Peel, Carried: how far the peel and the board are in somebody's hands; Out: loaves that came out of the oven, Sold: loaves that went away
            public double BoardU, BoardY, BoardW, BoardRot; public readonly double[] Blade = new double[3], Along = new double[3], Face = new double[3];      // the middle of the peel's blade, which way it points, where its upper side looks
            public int On(Lies at) => Loaves.FindAll(b => b.At == at).Count;
        }
        public Bakework Bakes { get; private set; }
        // step U1242: the player bakes here (Bakework.Guest: 1 they knead, 2 they make a loaf of it, 3 it is in the oven; Shoves: it goes in or out on the peel). What was in the oven lies on the shelves now, the one at the table helps and looks on
        public void Host(Bakehour h)
        {
            var c = Bakes; if (c == null) return; if (h == null || !h.On) { if (c.Guest == 0) return; c.Guest = 0; c.Shoves = false; c.Slide = 0; c.T = c.Was = 0; foreach (var o in List) if (o.Child && o.At != null && o.At.Place == "onlook") o.Stays = Math.Min(o.Stays, 1); return; } if (c.Guest == 0)
            {
                foreach (var b in c.Loaves.ToArray()) { bool full = b.At == Lies.Board && (c.By != null || c.On(Lies.Board) >= Rooms.BATCH); if (b.At != Lies.Oven && b.At != Lies.Peel && !full) continue; int slot = Freerack(); if (slot < 0) { c.Loaves.Remove(b); continue; } b.Baked = Math.Max(b.Baked, 1); Lay(b, Lies.Rack, slot, .01); }
                c.By = c.At = null; c.Now = Batch.Shape; c.N = c.On(Lies.Board); int n = 0; foreach (var b in c.Loaves) if (b.At == Lies.Board) b.Slot = n++; c.T = c.Was = c.Slide = 0; c.Guest = 1; foreach (var o in List) if (o.At != null && (o.Child ? o.At.Place == "flour" : o.Buyer && o.At.Place == "rack")) Choose(o);
            }
            c.Guest = h.St == Bakehour.Stage.Knead ? 1 : h.St == Bakehour.Stage.Oven ? 3 : 2; c.Shoves = h.Slides; c.Slide = h.St == Bakehour.Stage.Oven ? h.Slide : 0; if (c.Guest == 1) c.Kneaded = h.Turned / 5.2;
        }
        const double KNEADS = 6, LOADS = 3.0, UNLOADS = 2.8, BAKING = 26, PUTS = 1.15; const double AHEAD = .100, HOLDY = .214, LANEU = .050, FOREW = .100, BACKW = -.252; const string WATCHES = "следит за печью", BREADCAT = "спит на мешке с мукой";
        static readonly double[] TABLEEND = { LANEU, BACKW }, ONLOOK = { -.405, .012 };

        void Ovenmen(out double doorU, out double doorW)
        {
            doorU = double.IsNaN(P.Door) ? -.15 : P.Door; doorW = P.B - .07; Aisle = FOREW; double half = Math.PI / 2, su = Rooms.OVENAT[0] + Rooms.OVENWAY[0] * Rooms.BEFORE, sw = Rooms.OVENAT[1] + Rooms.OVENWAY[1] * Rooms.BEFORE;
            void Add(string does, double u, double w, double rot, string place, Figure.Hands h, Figure.Stance st = Figure.Stance.Stand, double seat = 0, double fu = double.NaN, double fw = double.NaN, bool child = false, bool grown = true, double beat = 7) => Spots.Add(new Spot { Does = does, U = u, W = w, Rot = rot, Stance = st, Hands = h, Seat = seat, FromU = double.IsNaN(fu) ? u : fu, FromW = double.IsNaN(fw) ? w : fw, Place = place, Child = child, Grown = grown, Beat = beat });
            Add("месит тесто", Rooms.DOUGHAT[0], BACKW, 0, "knead", Figure.Hands.Work, beat: 5); Add(WATCHES, su, sw, Math.Atan2(-Rooms.OVENWAY[0], -Rooms.OVENWAY[1]), "oven", Figure.Hands.Down); Add("выкладывает хлеб на полку", Rooms.RACKAT[0] + .176, Rooms.RACKAT[1] + .070, -half, "rack", Figure.Hands.Down);
            Add("выбирает хлеб", Rooms.COUNTER[0] - .030, Rooms.COUNTER[1] - .126, .10, "counter", Figure.Hands.Down); Add("ест тёплую булочку", Rooms.BUNSTOOL[0], Rooms.BUNSTOOL[1], -.55, "bun", Figure.Hands.Hold, Figure.Stance.Sit, .122, Rooms.BUNSTOOL[0] - .055, Rooms.BUNSTOOL[1] + .090, true, false); Add("рисует пальцем по муке", Rooms.KNEADS[0] + .020, Rooms.KNEADS[1] + Rooms.KNEADW + .058, Math.PI - .25, "flour", Figure.Hands.Hold, child: true, grown: false); Add("смотрит, как вы печёте", ONLOOK[0], ONLOOK[1], Math.Atan2(Rooms.OWNBREAD[0] - ONLOOK[0], Rooms.OWNBREAD[2] - ONLOOK[1]), "onlook", Figure.Hands.Down, child: true, grown: false);      // step U1242: that one only while the player bakes
            var w1 = Bakes = new Bakework { N = 2, Made = 2 }; for (int k = 0; k < 2; k++) w1.Loaves.Add(new Bread { Shape = k, At = Lies.Board, Slot = k }); for (int k = 0; k < 6; k++) w1.Loaves.Add(new Bread { Shape = (k / 3 + 1) % 2, Baked = 1, At = Lies.Rack, Slot = 2 + k }); for (int k = 0; k < 2; k++) w1.Loaves.Add(new Bread { Shape = 0, Baked = 1, At = Lies.Basket, Slot = k }); Lays(0);
        }

        public bool Buys(One o) => Bakes != null && !o.Child && o.Buyer;
        void Hire(One o) { if (!o.Child) o.Buyer = List.FindAll(x => x != o && !x.Child && !x.Buyer && !x.Leaves).Count >= Rooms.OVENMEN; }
        public int Hands1 => List.FindAll(o => !o.Child && !o.Buyer).Count;

        // where a baker is wanted: before the oven stands one of two, but while the loaves bake one alone goes on kneading
        string Post(One o)
        {
            var c = Bakes; var other = List.Find(x => x != o && !x.Child && !x.Buyer && !x.Leaves); if (c.By == o) return c.Now == Batch.Back || c.Now == Batch.Unload ? "oven" : "rack"; if (c.By != null) return "knead";
            if (other == null) return c.Guest == 3 ? "oven" : c.Now == Batch.Shape || c.Now == Batch.Bake && c.T < BAKING - 5 ? "knead" : "oven"; string there = (other.At ?? other.Off)?.Place, here = (o.At ?? o.Off)?.Place; if (there == "oven") return "knead"; if (there == "knead") return "oven"; return here == "oven" || here == "knead" ? here : List.IndexOf(o) < List.IndexOf(other) ? "knead" : "oven";
        }
        Spot Shift(One o, List<Spot> free)
        {
            if (o.Child) { free = free.FindAll(s => s.Place != (Bakes.Guest > 0 ? "flour" : "onlook")); return free.Count == 0 ? null : free[rnd.Next(free.Count)]; } if (!o.Buyer) { string post = Post(o); return free.Find(s => s.Place == post); }
            if (Bakes.Guest > 0) return o.At != null && o.At.Place == "counter" ? null : free.Find(s => s.Place == "counter");      // the shelves are beside the table: nobody steps into the picture
            bool has = Bakes.Loaves.Exists(b => b.At == Lies.Held); if (has || o.At == null || o.At.Place != "counter") return free.Find(s => s.Place == "counter"); return Bakes.Now <= Batch.Bake && Bakes.On(Lies.Rack) > 0 ? free.Find(s => s.Place == "rack") : null;
        }
        // the way: from behind the table round its right end, all else is open floor before it
        void Floury(One o, double u, double w)
        {
            double fu = o.Off != null ? o.Off.FromU : o.U, fw = o.Off != null ? o.Off.FromW : o.W; o.Way.Clear(); bool behind = fw < -.03, to = w < -.03; if (behind && !to) { if (fu < LANEU - .02) o.Way.Add(TABLEEND); o.Way.Add(new[] { LANEU, FOREW }); } if (to && !behind) { o.Way.Add(new[] { LANEU, FOREW }); o.Way.Add(TABLEEND); } o.Way.Add(new[] { u, w });
        }

        static void Lay(Bread b, Lies at, int slot, double takes) { b.Fu = b.U; b.Fy = b.Y; b.Fw = b.W; b.Near = 0; b.Takes = takes; b.At = at; b.Slot = slot; }
        bool Past(double t) => Bakes.Was < t && Bakes.T >= t;
        int Freerack() { for (int k = 0; k < Rooms.RACKED; k++) { int slot = (k * 4 + 1) % Rooms.RACKED; if (!Bakes.Loaves.Exists(b => b.At == Lies.Rack && b.Slot == slot)) return slot; } return -1; }

        // what goes on without anybody: the loaves in the oven turn brown; who had the board and is gone has left it on the table
        void Bakery(double dt)
        {
            var c = Bakes; c.Was = c.T; if (c.Now == Batch.Bake) { c.T += dt; foreach (var b in c.Loaves) if (b.At == Lies.Oven) b.Baked = Math.Min(1, b.Baked + dt / BAKING * 1.04); if (c.T >= BAKING) { c.Now = Batch.Unload; c.T = c.Was = 0; c.N = 0; } }
            if (c.By != null && (c.By.Leaves || !List.Contains(c.By))) { c.By = null; if (c.On(Lies.Board) == 0) { c.Now = Batch.Shape; c.N = 0; } else { c.Now = Batch.Unload; c.N = Rooms.BATCH; } c.T = c.Was = 0; } if (c.At != null && (!c.At.Settled || c.At.At == null || c.At.At.Place != "oven")) { c.At = null; if (c.Now == Batch.Load || c.Now == Batch.Unload) Undone(); }
            var held = c.Loaves.Find(b => b.At == Lies.Held); if (held != null && !List.Exists(o => o.Buyer)) { c.Loaves.Remove(held); c.Sold++; }      // the customer has gone out with it
        }
        // called away with a loaf on the peel: it lies where it lay before
        void Undone() { var c = Bakes; c.T = c.Was = 0; c.Slide = 0; foreach (var b in c.Loaves) if (b.At == Lies.Peel) { if (c.Now == Batch.Load) Lay(b, Lies.Board, c.N, .4); else Lay(b, Lies.Oven, c.N, .4); } }

        // whoever has settled at a place does the work of it
        void Toils(One o, double dt)
        {
            var c = Bakes; if (!o.Settled || o.Child) return; string place = o.At.Place; if (o.Buyer) { Shops(o, dt, place); return; } o.Stays = 9; bool busy = place == "oven" && c.Now is Batch.Load or Batch.Unload && c.T > .02 && c.At == o; if (!busy && Post(o) != place) { Choose(o); return; }
            if (c.Guest > 0) { if (place == "oven") c.At = o; if (c.Guest > 1 && place == "knead") o.Hands = Figure.Hands.Down; o.Does = place == "knead" ? c.Guest == 1 ? "месит тесто вместе с вами" : "смотрит, как вы печёте" : c.Shoves ? "держит лопату с вашим хлебом" : c.Guest == 3 ? "следит за вашим хлебом" : WATCHES; return; }      // step U1242
            if (place == "knead")
            {
                c.Kneaded += dt; o.Does = c.Now == Batch.Shape ? c.T > KNEADS * .62 ? "лепит каравай" : "месит тесто" : "замешивает новое тесто"; if (c.Now != Batch.Shape) return; c.T += dt; if (c.T < KNEADS) return; c.T = 0;
                var b = new Bread { Shape = Ordered > 0 ? Ordered - 1 : c.Made++ % 2, U = Rooms.DOUGHAT[0], Y = Rooms.KNEADTOP + .004, W = Rooms.DOUGHAT[1] }; Lay(b, Lies.Board, c.N, .8); c.Loaves.Add(b); if (++c.N < Rooms.BATCH) return; c.Now = Batch.Load; c.N = 0; c.T = -1;
            }
            else if (place == "oven")
            {
                c.At = o; if (c.Now == Batch.Back && c.By == o) { if (c.Carried > .02) return; c.By = null; c.Now = Batch.Shape; c.T = 0; c.N = 0; return; } o.Does = c.Now == Batch.Load ? "сажает хлеб в печь" : c.Now == Batch.Unload ? "достаёт хлеб из печи" : WATCHES;
                double Smooth(double a, double b) { double k = Math.Max(0, Math.Min(1, (c.T - a) / (b - a))); return k * k * (3 - 2 * k); } Bread On(Lies at) => c.Loaves.Find(b => b.At == at && b.Slot == c.N) ?? c.Loaves.Find(b => b.At == at);
                if (c.Now == Batch.Load)
                {
                    if (c.On(Lies.Board) + c.On(Lies.Peel) == 0 && c.T < 1.6) { c.Now = Batch.Bake; c.T = c.Was = 0; return; } c.T += dt; if (Past(.25) && On(Lies.Board) is Bread b) Lay(b, Lies.Peel, 0, .75); c.Slide = Smooth(1.05, 1.75) * (1 - Smooth(1.95, 2.65)); if (Past(1.85) && On(Lies.Peel) is Bread q) Lay(q, Lies.Oven, c.N, .12); if (c.T < LOADS) return; c.T = 0; if (++c.N < Rooms.BATCH) return; c.Now = Batch.Bake; c.N = 0;
                }
                else if (c.Now == Batch.Unload)
                {
                    if (c.N < Rooms.BATCH) { c.T += dt; c.Slide = Smooth(.15, .80) * (1 - Smooth(1.0, 1.7)); if (Past(.90) && On(Lies.Oven) is Bread b) { Lay(b, Lies.Peel, 0, .12); c.Out++; } if (Past(1.80) && On(Lies.Peel) is Bread q) Lay(q, Lies.Board, c.N, .75); if (c.T < UNLOADS) return; c.T = 0; if (++c.N < Rooms.BATCH) return; }
                    if (List.Exists(x => x != o && (x.At ?? x.Off)?.Place == "rack")) { o.Does = WATCHES; return; } c.By = o; c.Now = Batch.Carry; c.T = 0; c.N = 0; Choose(o);
                }
            }
            else if (place == "rack" && c.By == o)
            {
                if (c.Now == Batch.Carry) { c.Now = Batch.Put; c.T = 0; } if (c.Now != Batch.Put) return; bool room = c.On(Lies.Rack) + c.On(Lies.Board) <= Rooms.RACKED || c.On(Lies.Board) == 0; o.Does = room ? "выкладывает хлеб на полку" : "складывает хлеб в корзину"; c.T += dt; if (!Past(.10)) { if (c.T >= PUTS) c.T = 0; return; }
                if (!room) { if (c.On(Lies.Basket) >= Rooms.BASKETED) { c.Sold += c.On(Lies.Basket); c.Loaves.RemoveAll(b => b.At == Lies.Basket); } var old = c.Loaves.Find(b => b.At == Lies.Rack); int slot = 0; while (c.Loaves.Exists(b => b.At == Lies.Basket && b.Slot == slot)) slot++; Lay(old, Lies.Basket, slot, .75); c.Loaves.Remove(old); c.Loaves.Add(old); return; }
                var next = c.Loaves.Find(b => b.At == Lies.Board); if (next == null) { c.Now = Batch.Back; c.T = 0; Choose(o); o.Does = "возвращается к столу"; return; } int to = Freerack(); Lay(next, Lies.Rack, to, .8); c.Loaves.Remove(next); c.Loaves.Add(next);      // (the oldest stand first)
            }
        }

        // a customer: looks round, takes a loaf from the shelves, pays, goes
        void Shops(One o, double dt, string place)
        {
            var c = Bakes; var held = c.Loaves.Find(b => b.At == Lies.Held); o.Stays = 9; o.Asks += dt; if (place == "counter")
            {
                if (held != null) { o.Does = "платит за хлеб"; if (o.Asks > 5) o.Gone = true; return; } o.Does = "выбирает хлеб"; if (o.Asks > 7 && Shift(o, Spots) != null && !List.Exists(x => x != o && (x.At ?? x.Off)?.Place == "rack")) { o.Asks = 0; Choose(o); }
            }
            else { o.Does = "берёт тёплый каравай"; if (held == null && o.Asks > .8) { var b = c.Loaves.FindLast(q => q.At == Lies.Rack && q.Slot % 3 > 0) ?? c.Loaves.FindLast(q => q.At == Lies.Rack); if (b != null) Lay(b, Lies.Held, 0, .8); } if (o.Asks > 2.6) { o.Asks = 0; Choose(o); } }
        }

        // where the board, the peel and every loaf are just now
        void Lays(double dt)
        {
            var c = Bakes; double Soft1(double k) => k * k * (3 - 2 * k); bool carries = c.By != null && c.Now is Batch.Carry or Batch.Put || c.By != null && c.Now == Batch.Back && !(c.By.Settled && c.By.At.Place == "oven"); c.Carried = Math.Max(0, Math.Min(1, c.Carried + (carries ? dt : -dt) * 2.2)); double k1 = Soft1(c.Carried), bu = Rooms.BOARDAT[0], by = Rooms.KNEADTOP + .0085, bw = Rooms.BOARDAT[1], rot = 0;
            if (c.By != null && k1 > 0) { double s = Math.Sin(c.By.Rot), q = Math.Cos(c.By.Rot); bu += (c.By.U + s * AHEAD - bu) * k1; by += (c.By.Lift + HOLDY - by) * k1 + .030 * Math.Sin(Math.PI * k1); bw += (c.By.W + q * AHEAD - bw) * k1; rot = Stroll.Wrap(c.By.Rot + Math.PI / 2) * k1; } c.BoardU = bu; c.BoardY = by; c.BoardW = bw; c.BoardRot = rot;
            bool works = c.Guest > 0 ? c.At != null && c.Shoves : c.At != null && c.Now is Batch.Load or Batch.Unload && c.At != null && c.N < Rooms.BATCH; c.Peel = Math.Max(0, Math.Min(1, c.Peel + (works ? dt : -dt) * 2.4)); double k2 = Soft1(c.Peel); Peeled(k2);
            foreach (var b in c.Loaves)
            {
                double[] to; double turn = 0; switch (b.At)
                {
                    case Lies.Board: { double s = (b.Slot % 3 - 1) * .049; to = new[] { bu + s * Math.Sin(rot), by + .0005, bw + s * Math.Cos(rot) }; turn = rot; break; }
                    case Lies.Peel: to = new[] { c.Blade[0], c.Blade[1] + .0006, c.Blade[2] }; turn = Math.Atan2(c.Along[0], c.Along[2]) - Math.PI / 2; break;
                    case Lies.Oven: to = Rooms.Bakeslot(b.Slot); turn = Math.Atan2(-Rooms.OVENWAY[0], -Rooms.OVENWAY[1]) - Math.PI / 2; break; case Lies.Rack: to = Rooms.Rackslot(b.Slot); break; case Lies.Basket: to = Rooms.Basketslot(b.Slot); turn = .8 + b.Slot; break;
                    default: { var o = List.Find(x => x.Buyer); to = o == null ? new[] { b.U, b.Y, b.W } : new[] { o.U + .112 * Math.Sin(o.Rot), .206, o.W + .112 * Math.Cos(o.Rot) }; turn = o == null ? b.Rot : o.Rot; break; }
                }
                b.Near = Math.Min(1, b.Near + dt / b.Takes); double n = Soft1(b.Near), arc = b.Takes > .3 ? .045 * Math.Sin(Math.PI * n) : 0; b.U = b.Near >= 1 ? to[0] : b.Fu + (to[0] - b.Fu) * n; b.Y = b.Near >= 1 ? to[1] : b.Fy + (to[1] - b.Fy) * n + arc; b.W = b.Near >= 1 ? to[2] : b.Fw + (to[2] - b.Fw) * n; b.Rot = b.Near >= 1 ? turn : b.Rot + Stroll.Wrap(turn - b.Rot) * Math.Min(1, dt * 7);
            }
        }
        // the peel: at rest it leans at the wall between the table and the oven, its blade up; in the hands it goes from before the mouth to the place of the loaf and back
        const double GRIPX = -.094, GRIPY = .238;
        void Peeled(double k)
        {
            var c = Bakes; double fu = -Rooms.OVENWAY[0], fw = -Rooms.OVENWAY[1], su = Rooms.OVENAT[0] - fu * Rooms.BEFORE, sw = Rooms.OVENAT[1] - fw * Rooms.BEFORE; double[] hand = { su + GRIPX * fw + .040 * fu, GRIPY, sw - GRIPX * fu + .040 * fw }, before = Rooms.Ovenpoint(0, Rooms.HEARTHAT + .012, .300), into = c.Guest == 3 ? Rooms.OWNSLOT() : Rooms.Bakeslot(Math.Min(2, c.N)); double s = c.Slide;
            double[] blade = { before[0] + (into[0] - before[0]) * s, before[1] + (into[1] + .0010 - before[1]) * Math.Min(1, s * 2), before[2] + (into[2] - before[2]) * s }, way = Sculpt.Unit(Sculpt.Less(blade, hand)), rest = { .166, .474, -P.B + .022 }, up = Sculpt.Unit(new[] { 0, 1, -.030 });
            for (int q = 0; q < 3; q++) c.Blade[q] = rest[q] + (blade[q] - rest[q]) * k; var a = Sculpt.Unit(new[] { up[0] + (way[0] - up[0]) * k, up[1] + (way[1] - up[1]) * k, up[2] + (way[2] - up[2]) * k }); var f0 = new[] { 0, .030 * (1 - k) + k, 1 - k }; double along = f0[0] * a[0] + f0[1] * a[1] + f0[2] * a[2]; var f = Sculpt.Unit(new[] { f0[0] - along * a[0], f0[1] - along * a[1], f0[2] - along * a[2] }); for (int q = 0; q < 3; q++) { c.Along[q] = a[q]; c.Face[q] = f[q]; }
        }

        // the hands: on the dough, on the peel, at the board, at a loaf, at the bun
        bool Handles(One o, double t, out Grips.At right, out Grips.At left)
        {
            right = left = default; var c = Bakes; double cs = Math.Cos(o.Rot), sn = Math.Sin(o.Rot); Grips.At Local(double u, double y, double w, double dx = 0) { double du = u - o.U, dw = w - o.W; return new Grips.At(du * cs - dw * sn + dx, y - o.Lift, du * sn + dw * cs); }
            if (o.Child) { if (o.Place != "bun") return false; double up = Math.Max(0, Math.Sin(t * .9)) * .5 + .5 * Math.Max(0, Math.Sin(t * .9 + .3)); right = new Grips.At(-.016, .212 + .050 * up, .118 - .012 * up); left = new Grips.At(.016, .212 + .050 * up, .118 - .012 * up); return true; }
            if (o.Buyer) { var b = c.Loaves.Find(q => q.At == Lies.Held); if (b == null) return false; right = new Grips.At(-.034, .212, .112); left = new Grips.At(.034, .212, .112); if (b.Near < 1) { var r = Local(b.U, b.Y + .012, b.W); right = Within(r, -1); } return true; }
            if (c.By == o && c.Carried > .05)
            {
                right = new Grips.At(-.070, HOLDY - .004, AHEAD); left = new Grips.At(.070, HOLDY - .004, AHEAD); if (o.Place == "rack" && c.Loaves.Find(b => (b.At == Lies.Rack || b.At == Lies.Basket) && b.Near < 1) is Bread b) { var r = Local(b.U, b.Y + .014, b.W); if (r.X > .02) { left = Within(r, 1); } else right = Within(r, -1); } return true;
            }
            if (!o.Settled) return false; if (o.At.Place == "knead") { if (c.Guest > 1) return false; double a = c.Kneaded * 5.2; right = Local(Rooms.DOUGHAT[0] - .020, Rooms.KNEADTOP + .030 + .009 * Math.Cos(a), Rooms.DOUGHAT[1] + .020 * Math.Sin(a)); left = Local(Rooms.DOUGHAT[0] + .020, Rooms.KNEADTOP + .030 + .009 * Math.Cos(a + 2.6), Rooms.DOUGHAT[1] + .020 * Math.Sin(a + 2.6)); return true; }
            if (o.At.Place == "oven" && c.At == o && c.Peel > .4)
            {
                double back = .030 - .045 * c.Slide; double[] A(double d) => new[] { c.Blade[0] - c.Along[0] * d, c.Blade[1] - c.Along[1] * d, c.Blade[2] - c.Along[2] * d }; var g = Local(c.Blade[0], c.Blade[1], c.Blade[2]); double l = Math.Sqrt(Math.Pow(g.X - GRIPX, 2) + Math.Pow(g.Z - .040, 2)); var h = A(l + back); right = Within(Local(h[0], h[1], h[2]), -1); var e = A(Math.Max(.050, l - .105 + back)); left = Within(Local(e[0], e[1], e[2]), 1);
                if (c.Loaves.Find(b => (b.At == Lies.Board || b.At == Lies.Peel) && b.Near < 1 && b.Takes > .3) is Bread b1) left = Within(Local(b1.U, b1.Y + .016, b1.W), 1); return true;
            }
            return false;
        }
        // a hand goes no farther than its arm is long
        static Grips.At Within(Grips.At to, int side) { double dx = to.X - side * Grips.ARM_X, dy = to.Y - Grips.ARM_Y, dz = to.Z, l = Math.Sqrt(dx * dx + dy * dy + dz * dz), k = l > Grips.REACH ? Grips.REACH / l : 1; return new Grips.At(side * Grips.ARM_X + dx * k, Grips.ARM_Y + dy * k, dz * k); }
    }
}
