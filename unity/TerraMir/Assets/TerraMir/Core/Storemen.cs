// Step U1247 (Core/Storeroom): who works in the store that is looked into. What lies there follows what the settlement really has (Stocked): somebody brings a thing when there is more than is seen, or comes for one; it goes over the
// pallet by the door, and the loader carries it to its place or from there. The keeper writes in the book and goes round to count; whoever is alone does both. A child sorts apples by their colour, another keeps still before the mouse's
// hole; the cat sleeps on top of the shelves, and when it wakes the mouse is gone.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class HouseLife
    {
        public enum Hauls { None, Fetch, Carry, Take, Bring }
        public sealed class Depotwork
        {
            // the things: Dye is the kind, Slot the place; on the pallet they are in the basket
            public readonly List<Woven> Goods = new List<Woven>(); public readonly int[] Have = new int[Rooms.GOODS], Want = new int[Rooms.GOODS]; public readonly double[] Part = new double[Rooms.GOODS], Bars = new double[Rooms.GOODS]; internal readonly double[] Late = new double[Rooms.GOODS]; public bool Known;
            // what the loader does just now, with which thing; what stands on the pallet and where it goes; for whom something is fetched, and of which kind
            public Hauls Haul; public double T; internal double Was; internal One By, Keeps; public Woven Item; internal Woven Inward, Outward; internal One For; internal int Ask = -1;
            // the keeper: he writes (Round −1) or counts that kind; then how far he has counted; the loader tidies where
            public int Round = -1, Counted, Tidies; internal int Turns; public double Wrote, Counts, Tidy; public bool Writes, Slated, Dusts;
            public readonly Held Quill = new Held(), Slate = new Held(); internal bool Hasslate; internal double Slating; public double Sorted;      // Hasslate: he has the slate with him, until he is back at the desk
             public bool Sorts;
            // the mouse: how far on its way from the hole to the crumb (0 … 1), which way it looks (1 to the crumb, −1 home), what it does
            public double Mouse, Mouseway = 1, Mousetime; public int Mousedoes; public bool Nibbles => Mousedoes == 3;
            // what sounds: a thing put down (of which kind), the quill, the mouse, an apple
            public int Puts, Putkind, Scratches, Squeaks, Drops; internal int Dropped;
            public int On(Rests at) => Goods.FindAll(b => b.At == at).Count; public int Shelved(int kind) => Goods.FindAll(b => b.At == Rests.Shelf && b.Dye == kind).Count;
            // how many of a kind belong here: those that go out do not count, those that come in do
            internal int Seen(int kind) => Goods.FindAll(b => b.Dye == kind && b.At != Rests.Hand && b != Outward && !(b.At == Rests.Sold && b.Whose != null && b.Whose.Deal == 2)).Count; internal bool Busy(int kind) => Ask == kind || Goods.Exists(b => b.Dye == kind && b.At != Rests.Shelf && b.At != Rests.Hand);
        }
        public Depotwork Depot { get; private set; }
        const string STORECAT = "спит на самой верхней полке"; public const int APPLES = 10; const double APPLETIME = 1.5, SORTROUND = APPLES * APPLETIME + 5.0, WRITES = 11, COUNTS = 4.6, TIDIES = 7;
        static readonly string[] COUNTED = { "дерево", "камень", "еду", "доски", "мебель", "ткань" }, TIDIED = { "ровняет брёвна", "перебирает камни", "протирает полку", "ровняет доски", "поправляет стулья", "складывает ткань" }, FOODS = { "ящик яблок", "ящик хлеба", "ящик капусты", "ящик моркови", "ящик рыбы", "ящик груш", "горшочки с мёдом", "ящик сыра", "ящик ягод" };
        public static string Warename(int kind, int slot) => kind == Rooms.WOOD ? "бревно" : kind == Rooms.STONE ? "камень" : kind == Rooms.FOOD ? FOODS[slot % FOODS.Length] : kind == Rooms.PLANKS ? "доску" : kind == Rooms.FURN ? slot < 3 ? "стул" : "табурет" : "рулон ткани";
        static readonly double[] STOREDOOR = { .125, .340 }, STORE01 = { -.095, -.060 }, STORE12 = { .020, .195 }, STORE23 = { .135, .170 }, STORE34 = { .165, -.060 };
        static string Standname(int kind, int slot) => kind == Rooms.FOOD ? "food" + slot % 3 : kind == Rooms.FURN ? "rack" + slot % 3 : kind == Rooms.CLOTH ? "rack" + (slot % 4 * 3 + 1) / 4 : "pile" + kind;

        void Storemen(out double doorU, out double doorW)
        {
            doorU = STOREDOOR[0]; doorW = STOREDOOR[1]; Aisle = .195; double half = Math.PI / 2; void Add(double[] at, string place, Figure.Hands h, Figure.Stance st = Figure.Stance.Stand, bool child = false, double beat = 7) => Spots.Add(new Spot { Does = place == "desk" ? "открывает книгу учёта" : place == "sort" ? "садится к яблокам" : place == "mouse" ? "крадётся к мышиной норке" : place == "wait" ? "ждёт своей очереди" : place == "load" || place == "give" ? "подходит к поддону" : "подходит к полкам", U = at[0], W = at[1], Rot = at[2], Stance = st, Hands = h, FromU = at[0], FromW = at[1], Place = place, Child = child, Grown = !child, Beat = beat });
            foreach (int k in new[] { Rooms.WOOD, Rooms.STONE, Rooms.PLANKS }) Add(Rooms.Storestand(k, 0), "pile" + k, Figure.Hands.Work); for (int k = 0; k < 3; k++) { Add(Rooms.Storestand(Rooms.FOOD, k), "food" + k, Figure.Hands.Work); Add(Rooms.Storestand(Rooms.FURN, k), "rack" + k, Figure.Hands.Work); }
            var p = Rooms.PALLETAT; var s = Rooms.SORTAT; Add(new[] { p[0], p[1] - .112, 0 }, "load", Figure.Hands.Work); Add(new[] { p[0] + .126, p[1] + .004, -half }, "give", Figure.Hands.Hold); Add(new[] { .150, .232, -1.9 }, "wait", Figure.Hands.Down); Add(new[] { Rooms.DESKAT[0] - .110, Rooms.DESKAT[1], half }, "desk", Figure.Hands.Work, beat: 4);
            Add(new[] { s[0], s[1], -half }, "sort", Figure.Hands.Hold, Figure.Stance.Ground, true); Add(new[] { Rooms.CRUMBAT[0] + .008, -.085, Math.PI }, "mouse", Figure.Hands.Knees, Figure.Stance.Ground, true, 14); Depot = new Depotwork(); Depotlays(0);
        }

        // the keeper is the first who came, the loader the next; whoever is alone is both
        One Storekeeper() { var c = Depot; bool Works(One x) => x != null && !x.Child && !x.Buyer && !x.Leaves && List.Contains(x); if (!Works(c.Keeps)) c.Keeps = List.Find(x => Works(x) && x.Comes <= 0 && x != c.By) ?? List.Find(x => Works(x) && x.Comes <= 0); if (!Works(c.By) || c.By == c.Keeps) { var other = List.Find(x => Works(x) && x.Comes <= 0 && x != c.Keeps); if (c.By != other && c.Haul == Hauls.None || !Works(c.By)) c.By = other ?? c.Keeps; } return c.Keeps; }
        string Depotpost(One o)
        {
            var c = Depot; Storekeeper(); if (o == c.By && c.Haul != Hauls.None) return c.Haul == Hauls.Fetch || c.Haul == Hauls.Bring ? "load" : Standname(c.Item.Dye, c.Item.Slot); if (o == c.Keeps) return c.Round < 0 ? "desk" : Standname(c.Round, c.Round == Rooms.FOOD ? 1 : c.Round == Rooms.CLOTH ? 1 : 0); return Standname(c.Tidies, c.Tidies == Rooms.FOOD ? c.Turns : c.Tidies == Rooms.CLOTH ? 2 : 0);
        }
        Spot Depotshift(One o, List<Spot> free)
        {
            var c = Depot; if (o.Child) { if (o.At != null) return null; var sort = free.Find(s => s.Place == "sort"); return o.K % 2 == 0 && sort != null ? sort : free.Find(s => s.Place == "mouse") ?? sort; }
            if (o.Buyer) { if (o.Deal == 0) Deals(o); string to = o.Deal == 3 || o.At == null && free.Find(s => s.Place == "give") == null ? "wait" : "give"; return free.Find(s => s.Place == to) ?? (o.At == null ? free.Find(s => s.Place == "wait") : null); }
            string post = Depotpost(o); var at = free.Find(s => s.Place == post); if (at == null && (o.At == null || o.At.Place != post) && c.Haul == Hauls.None) { if (o == c.Keeps) { c.Round = -1; c.Wrote = 0; at = free.Find(s => s.Place == "desk"); } else Nexttidy(); } return at;
        }
        void Nexttidy() { var c = Depot; c.Tidy = 0; for (int k = 0; k < Rooms.GOODS; k++) { c.Tidies = (c.Tidies + (rnd.Next(2) == 0 ? 1 : 5)) % Rooms.GOODS; if (c.Shelved(c.Tidies) > 0 && c.Tidies != c.Round) break; } c.Turns++; }
        // the floor in five parts, one after the other round what stands in the middle: before the food, before the logs and the pallet, the door, before the boards, before the cloth
        static int Storepart(double u, double w) => w < -.08 ? u < .060 ? 0 : 4 : u < .002 ? 1 : w > .185 || u < .120 ? 2 : 3; static readonly double[][] STOREWAYS = { STORE01, STORE12, STORE23, STORE34 };
        void Depotway(One o, double u, double w)
        {
            double fu = o.Off != null ? o.Off.FromU : o.U, fw = o.Off != null ? o.Off.FromW : o.W; o.Way.Clear(); if (o.Child) { if (Storepart(fu, fw) == 2 && u > .02 && w < 0) { o.Way.Add(STORE23); o.Way.Add(new[] { .140, -.040 }); } else if (Storepart(u, w) == 2 && fw < 0) { o.Way.Add(new[] { .140, -.040 }); o.Way.Add(STORE23); } o.Way.Add(new[] { u, w }); return; }
            int a = Storepart(fu, fw), b = Storepart(u, w); for (int k = a; k < b; k++) o.Way.Add(STOREWAYS[k]); for (int k = a; k > b; k--) o.Way.Add(STOREWAYS[k - 1]); o.Way.Add(new[] { u, w });
        }
        string Depotwalk(One o, Spot to)
        {
            var c = Depot; if (o.Child) return to.Place == "sort" ? "бежит к яблокам" : "крадётся к мышиной норке"; if (o.Buyer) { var own = c.Goods.Find(b => b.At == Rests.Sold && b.Whose == o); return own != null ? "несёт " + Warename(own.Dye, own.Slot) + " на склад" : "заходит на склад"; }
            if (o == c.By && c.Haul != Hauls.None) { string what = Warename(c.Item.Dye, c.Item.Slot); return c.Haul == Hauls.Fetch ? "идёт к поддону" : c.Haul == Hauls.Take ? "идёт достать " + what : "несёт " + what + (c.Haul == Hauls.Bring ? " к выходу" : " на место"); } return to.Place == "desk" ? "идёт к книге учёта" : o == c.Keeps ? "идёт считать " + COUNTED[c.Round] : "обходит склад";
        }

        // the numbers as they are now: how many of each, how full (0 … 1). What is far from it changes by itself, the last piece somebody brings or takes
        public void Stocked(int[] have, double[] part)
        {
            var c = Depot; if (c == null) return; for (int k = 0; k < Rooms.GOODS; k++) { c.Have[k] = have[k]; c.Part[k] = Math.Max(0, Math.Min(1, part[k])); c.Want[k] = Rooms.Stacks(have[k], part[k], k); } if (c.Known) return; c.Known = true;
            for (int k = 0; k < Rooms.GOODS; k++) { c.Bars[k] = c.Part[k]; for (int q = 0; q < c.Want[k]; q++) Shelve(k, 1); } Depotlays(0);
        }
        int Shelffree(int kind) { for (int slot = 0; slot < Rooms.STACKED[kind]; slot++) { int q = slot; if (!Depot.Goods.Exists(b => b.Dye == kind && b.Slot == q && b != Depot.Outward && b.At != Rests.Hand && !(b.At == Rests.Sold && b.Whose != null && b.Whose.Deal == 2))) return slot; } return -1; }
        Woven Shelve(int kind, double size) { int slot = Shelffree(kind); if (slot < 0) return null; var at = Rooms.Storespot(kind, slot); var b = new Woven { Dye = kind, Slot = slot, At = Rests.Shelf, Size = size, U = at[0], Y = at[1], W = at[2], Rot = Rooms.Storeyaw(kind, slot) }; Depot.Goods.Add(b); return b; }
        Woven Topmost(int kind) { Woven top = null; foreach (var b in Depot.Goods) if (b.Dye == kind && b.At == Rests.Shelf && b.Near >= 1 && (top == null || b.Slot > top.Slot)) top = b; return top; }

        // what a visitor comes for: he brings of what is missing here, or takes of what there is too much of; when all is right he takes something
        void Deals(One o)
        {
            var c = Depot; o.Deal = 3; int best = -1, gap = 0; for (int k = 0; k < Rooms.GOODS; k++) { int d = c.Want[k] - c.Seen(k); if (!c.Busy(k) && Math.Abs(d) > Math.Abs(gap)) { best = k; gap = d; } } if (best < 0) { int from = rnd.Next(Rooms.GOODS); for (int k = 0; k < Rooms.GOODS && best < 0; k++) { int q = (from + k) % Rooms.GOODS; if (!c.Busy(q) && c.Shelved(q) > 1) best = q; } gap = -1; }
            if (best < 0) return; if (gap < 0) { if (Topmost(best) == null) return; o.Deal = 2; o.Wish = best; return; } var b = Shelve(best, 1); if (b == null) return; o.Deal = 1; o.Wish = best; b.At = Rests.Sold; b.Whose = o; var at = Fromhim(o, 0, Armheight(best), .125); b.U = at[0]; b.Y = at[1]; b.W = at[2]; b.Rot = o.Rot + Armturn(best); b.Near = 1;
        }

        void Haulto(Hauls next) { var c = Depot; c.Haul = next; c.T = c.Was = 0; if (next == Hauls.None) { c.Item = null; c.Tidy = 0; } }
        // what goes on by itself
        void Depotrun(double dt)
        {
            var c = Depot; c.Was = c.T; c.Writes = c.Slated = c.Sorts = c.Dusts = false; c.Goods.RemoveAll(b => b.At == Rests.Sold && !List.Contains(b.Whose)); var by = c.By; Storekeeper();
            // the loader was called away: what he had in his arms goes where it belongs
            if (c.Haul != Hauls.None && (c.By == null || c.By != by)) { if (c.Item != null && c.Item.At == Rests.Arms) { if (c.Item == c.Outward) { c.Item.At = Rests.Hand; c.Outward = null; } else { Lay(c.Item, Rests.Shelf, c.Item.Slot, .9); c.Inward = null; } } else if (c.Haul == Hauls.Take) c.Outward = null; Haulto(Hauls.None); }
            if (c.For != null && (c.For.Leaves || !List.Contains(c.For))) { c.For = null; c.Ask = -1; if (c.Outward != null && c.Haul == Hauls.Take) { c.Outward = null; Haulto(Hauls.None); } else if (c.Outward != null && c.Haul == Hauls.None) { c.Inward = c.Outward; c.Outward = null; } }
            if (c.Haul == Hauls.None && c.By != null)
            {
                if (c.Inward != null && c.Inward.At == Rests.Basket) { c.Item = c.Inward; c.Haul = Hauls.Fetch; c.T = 0; Choose(c.By); } else if (c.Ask >= 0 && c.Outward == null && c.Inward == null && Topmost(c.Ask) is Woven top) { c.Item = c.Outward = top; c.Haul = Hauls.Take; c.T = 0; Choose(c.By); }
            }
            // the numbers have moved on: what is far from them grows or dwindles; the last piece waits for somebody to bring or fetch it
            for (int k = 0; k < Rooms.GOODS; k++)
            {
                c.Bars[k] += (c.Part[k] - c.Bars[k]) * Math.Min(1, dt * 2); if (c.Busy(k)) { c.Late[k] = 0; continue; } int seen = c.Seen(k), gap = c.Want[k] - seen; c.Late[k] = gap == 0 ? 0 : c.Late[k] + dt; if (gap == 0 || c.Late[k] < (Math.Abs(gap) > 1 || c.Want[k] == 0 || seen == 0 ? .5 : 45)) continue; c.Late[k] = 0;
                if (gap > 0) Shelve(k, .05); else if (Topmost(k) is Woven top) top.At = Rests.Hand;
            }
            foreach (var b in c.Goods) if (b.At == Rests.Hand) b.Size -= dt * 1.8; else if (b.Size < 1) b.Size = Math.Min(1, b.Size + dt * 1.8); c.Goods.RemoveAll(b => b.At == Rests.Hand && b.Size <= .05); Mouserun(dt);
        }
        // the mouse: it waits, peeps out, runs to the crumb, nibbles, runs home. Whoever walks by or the cat that wakes sends it home
        void Mouserun(double dt)
        {
            var c = Depot; bool scared = Cat != null && Cat.Awake > .35 || List.Exists(x => x.Way.Count > 0 && x.Comes <= 0 && TerraMath.JsHypot(x.U - Rooms.CRUMBAT[0], x.W - Rooms.CRUMBAT[1]) < .17); c.Mousetime += dt; void Now(int next) { c.Mousedoes = next; c.Mousetime = 0; }
            switch (c.Mousedoes)
            {
                case 0: c.Mouse = 0; c.Mouseway = 1; if (c.Mousetime > 3.5 && !scared) Now(1); break;
                case 1: if (scared) { Now(4); break; } c.Mouse += (.16 - c.Mouse) * Math.Min(1, dt * 5); if (c.Mousetime > 2.2) { Now(2); c.Squeaks++; } break;
                case 2: if (scared) { c.Squeaks++; Now(4); break; } c.Mouse = Math.Min(1, c.Mouse + dt * 2.1); if (c.Mouse >= 1) Now(3); break;
                case 3: if (scared || c.Mousetime > 8) { if (scared) c.Squeaks++; Now(4); } break;
                default: c.Mouseway = Math.Max(-1, c.Mouseway - dt * 9); if (c.Mouseway <= -1 || c.Mouse < .25) c.Mouse = Math.Max(0, c.Mouse - dt * 3.2); if (c.Mouse <= 0) Now(0); break;
            }
        }
        // a finger on the mouse: it squeaks and is gone
        public void Shoo() { var c = Depot; if (c == null || c.Mouse < .05 || c.Mousedoes == 4) return; c.Squeaks++; c.Mousedoes = 4; c.Mousetime = 0; }
        public static double[] Mousespot(Depotwork c) { double k = c.Mouse; var h = Rooms.MOUSEHOLE; var e = Rooms.CRUMBAT; double end = e[1] - .030; return new[] { h[0] + (e[0] - h[0]) * k + .006 * Math.Sin(k * 9) * (1 - k) * k * 4, .0004, h[1] - .012 + (end - h[1] + .012) * k }; }

        void Depottoil(One o, double dt)
        {
            var c = Depot; if (!o.Settled) return; string place = o.At.Place; o.Stays = 9; if (o.Buyer) { Storeguest(o, dt, place); return; }
            if (o.Child)
            {
                if (place == "sort") { c.Sorts = true; c.Sorted += dt; double t = Sorttime(c); o.Does = t < APPLES * APPLETIME ? "раскладывает яблоки: красные и зелёные" : t < SORTROUND - 2.4 ? "любуется: всё разложено" : "высыпает яблоки обратно"; int n = t < APPLES * APPLETIME ? (int)(t / APPLETIME + .25) : t > SORTROUND - .6 ? -1 : c.Dropped; if (n != c.Dropped) { c.Dropped = n; c.Drops++; } }
                else o.Does = c.Nibbles ? "не дышит: мышка ест сыр" : c.Mousedoes == 0 ? "ждёт мышку" : c.Mousedoes == 4 ? "смотрит, как мышка удирает" : "видит мышку"; return;
            }
            string post = Depotpost(o); if (post != place) { Choose(o); if (o.Settled) { o.Hands = Figure.Hands.Down; o.Does = "ждёт, пока освободится место"; } return; }
            if (o == c.By && c.Haul != Hauls.None)
            {
                c.T += dt; var b = c.Item; string what = Warename(b.Dye, b.Slot); bool Past(double t) => c.Was < t && c.T >= t; switch (c.Haul)
                {
                    case Hauls.Fetch: o.Does = "берёт " + what; if (Past(.25)) Lay(b, Rests.Arms, b.Slot, .8); if (c.T >= 1.1) { Haulto2(Hauls.Carry); Choose(o); } break;
                    case Hauls.Carry: o.Does = (b.Dye == Rooms.FOOD || b.Dye == Rooms.FURN ? "ставит " : "укладывает ") + what; if (Past(.20)) Lay(b, Rests.Shelf, b.Slot, .9); if (Past(1.05)) { c.Puts++; c.Putkind = b.Dye; } if (c.T >= 1.5) { c.Inward = null; Haulto(Hauls.None); } break;
                    case Hauls.Take: o.Does = "достаёт " + what; if (Past(.35)) Lay(b, Rests.Arms, b.Slot, .9); if (c.T >= 1.35) { Haulto2(Hauls.Bring); Choose(o); } break;
                    default: o.Does = "ставит на поддон " + what; if (Past(.20)) Lay(b, Rests.Basket, b.Slot, .8); if (Past(.95)) { c.Puts++; c.Putkind = b.Dye; } if (c.T >= 1.2) Haulto(Hauls.None); break;
                } return;
            }
            if (o == c.Keeps)
            {
                if (c.Round < 0)
                {
                    c.Writes = true; double was = c.Wrote; c.Wrote += dt; if (Math.Floor(c.Wrote / .45) > Math.Floor(was / .45)) c.Scratches++; o.Does = "записывает в книгу учёта"; if (c.Wrote > WRITES) { c.Wrote = 0; c.Counts = 0; int from = c.Turns; c.Turns++; c.Round = -1; for (int k = 0; k < Rooms.GOODS && c.Round < 0; k++) { int q = (from * 5 + k) % Rooms.GOODS; if (c.By == o || q != c.Tidies || c.Haul != Hauls.None) c.Round = q; } Choose(o); }
                }
                else { c.Slated = true; c.Counts += dt; int all = c.Have[c.Round]; c.Counted = (int)Math.Min(all, Math.Ceiling(all * Math.Min(1, c.Counts / (COUNTS - 1.3)))); o.Does = all <= 0 ? "видит: " + COUNTED[c.Round] + " пора подвезти" : "считает " + COUNTED[c.Round] + ": " + c.Counted; if (c.Counts > COUNTS) { c.Counts = 0; c.Round = c.Turns % 3 == 2 ? -1 : (c.Round + 1) % Rooms.GOODS; c.Turns++; c.Wrote = 0; Choose(o); } } return;
            }
            c.Dusts = true; c.Tidy += dt; o.Does = TIDIED[c.Tidies]; if (c.Tidy > TIDIES) { Nexttidy(); Choose(o); }
        }
        void Haulto2(Hauls next) { var item = Depot.Item; Haulto(next); Depot.Item = item; }
        void Storeguest(One o, double dt, string place)
        {
            var c = Depot; o.Asks += dt; if (o.Deal == 3) { o.Does = "смотрит, что есть на складе"; if (o.Asks > 7) o.Gone = true; return; } if (place == "wait") { o.Does = "ждёт своей очереди"; o.Hands = o.Deal == 1 ? Figure.Hands.Hold : Figure.Hands.Down; if (o.Asks > 60) o.Gone = true; else if (!List.Exists(x => x != o && (x.At ?? x.Off) is Spot s && s.Place == "give")) { o.Asks = 0; Choose(o); } return; }
            bool clear = c.Inward == null && c.Outward == null; if (o.Deal == 1)
            {
                var own = c.Goods.Find(b => b.At == Rests.Sold && b.Whose == o); if (own != null) { o.Does = clear ? "ставит на поддон " + Warename(own.Dye, own.Slot) : "ждёт, пока освободится поддон"; if (clear && o.Asks > .35) { Lay(own, Rests.Basket, own.Slot, .8); own.Whose = null; c.Inward = own; o.Asks = -99; } else if (o.Asks > 60) o.Gone = true; return; }
                o.Does = "отдаёт, что принёс"; if (o.Asks > -98.15 && o.Asks < -98.15 + dt + 1e-9) { c.Puts++; c.Putkind = o.Wish; } if (o.Asks > -97.4) o.Gone = true; return;
            }
            var mine = c.Goods.Find(b => b.At == Rests.Sold && b.Whose == o); if (mine != null) { o.Does = "забирает " + Warename(mine.Dye, mine.Slot); if (mine.Near >= 1) o.Gone = true; return; } o.Hands = Figure.Hands.Down; o.Does = "просит " + Warename(o.Wish, c.Outward != null ? c.Outward.Slot : Topmost(o.Wish)?.Slot ?? 0);
            if (c.Outward != null && c.For == o && c.Outward.At == Rests.Basket && c.Outward.Near >= 1 && c.Haul == Hauls.None) { var b = c.Outward; Lay(b, Rests.Sold, b.Slot, .9); b.Whose = o; c.Outward = null; c.For = null; c.Ask = -1; return; }
            if (c.For == null && clear && c.By != null) { if (c.Busy(o.Wish) || Topmost(o.Wish) == null) { o.Deal = 3; o.Asks = 0; return; } c.For = o; c.Ask = o.Wish; } if (o.Asks > 60) o.Gone = true;
        }

        // how the apples lie: seconds of this round; the k-th is red or green; where it is
        public static double Sorttime(Depotwork c) => c.Sorted % SORTROUND; public static bool Redapple(int k) => (k * 7 + 3) % 10 % 2 == 0;
        public static double[] Applespot(Depotwork c, int k)
        {
            double t = Sorttime(c), a = k * 2.4; var s = Rooms.SORTAT; double[] heap = k < 5 ? new[] { .0190 * Math.Cos(k * 1.257), .0085, .0190 * Math.Sin(k * 1.257) } : k < 9 ? new[] { .0125 * Math.Cos(k * 1.571), .0275, .0125 * Math.Sin(k * 1.571) } : new[] { 0, .0440, 0.0 }; int order = APPLES - 1 - k, place = 0; for (int q = APPLES - 1; q > k; q--) if (Redapple(q) == Redapple(k)) place++; double side = Redapple(k) ? 1 : -1, b = place > 2 ? Math.PI * place + .9 : 2 * Math.PI * place / 3 + .4;
            double[] from = { s[0] - .0750 + heap[0], heap[1], s[1] + heap[2] }, to = { s[0] - .0520 + (place > 2 ? .0095 : .0115) * Math.Cos(b), place > 2 ? .0270 : .0080, s[1] + side * .0620 + (place > 2 ? .0095 : .0115) * Math.Sin(b) }; double n = Math.Max(0, Math.Min(1, (t - order * APPLETIME - .25) / .95)), home = Math.Max(0, Math.Min(1, (t - (SORTROUND - 2.2) - .05 * k) / .9)); n = Soft(n) * (1 - Soft(home)); double lift = (home > 0 ? .050 : .055) * 4 * n * (1 - n); return new[] { from[0] + (to[0] - from[0]) * n, from[1] + (to[1] - from[1]) * n + lift, from[2] + (to[2] - from[2]) * n };
        }
        // which apple the child has in its hand, −1 none
        public static int Appleheld(Depotwork c) { double t = Sorttime(c); int k = (int)(t / APPLETIME); double q = t - k * APPLETIME; return k < APPLES && q > .05 && q < 1.3 ? APPLES - 1 - k : -1; }

        // how high a thing is held, how it is turned, how far from its middle the hands are and how high on it
        static double Armheight(int kind) => kind == Rooms.FURN ? .075 : kind == Rooms.FOOD || kind == Rooms.STONE ? .135 : .170; static double Armturn(int kind) => kind == Rooms.CLOTH ? Math.PI / 2 : kind == Rooms.FURN ? Math.PI : 0; static readonly double[][] ARMED = { new[] { .062, -.014 }, new[] { .038, .012 }, new[] { .060, .022 }, new[] { .062, -.006 }, new[] { .052, .080 }, new[] { .042, -.014 } };
        void Depotlays(double dt)
        {
            var c = Depot; var pen = c.Keeps; var d = Rooms.DESKAT; var k0 = Rooms.BOOKAT; double write = c.Wrote * 5.5;
            if (c.Writes) Moves(c.Quill, new[] { k0[0] + .022 - .011 * Math.Floor(c.Wrote / 1.8 % 4), k0[1] + .0075 + .0016 * Math.Max(0, Math.Sin(write * 1.7)), k0[2] + .008 + .030 * (c.Wrote / 1.8 % 1) + .0016 * Math.Sin(write * 3) }, .5, .55, 16, dt); else Moves(c.Quill, new[] { d[0] - .0300, Rooms.DESKY + .0040, d[1] - .0460 }, .2, .16, 9, dt);
            bool works = pen != null && !pen.Leaves && List.Contains(pen); if (!works || c.Hasslate && c.Round < 0 && pen.Settled && pen.At.Place == "desk") c.Hasslate = false; else if (c.Round >= 0 && pen.Way.Count > 0) c.Hasslate = true;
            { c.Slating = Math.Max(0, Math.Min(1, c.Slating + (c.Hasslate ? dt : -dt) / .7)); double n = Soft(c.Slating); double[] rest = { d[0] - .020, .002, d[1] - .0700 }, hand = works ? Fromhim(pen, .034, .150, .088) : c.Slate.At; for (int i = 0; i < 3; i++) c.Slate.At[i] = rest[i] + (hand[i] - rest[i]) * n; c.Slate.Yaw = Math.PI + (works ? Stroll.Wrap(pen.Rot) : 0) * n; c.Slate.Pitch = -.16 - .39 * n; }
            foreach (var o in List) { double bow = 0; if (o.Settled && o == c.By && c.Item != null && o.At.Place != "load" && Rooms.Storespot(c.Item.Dye, c.Item.Slot)[1] < .11) bow = .20 * Math.Sin(Math.PI * Math.Min(1, c.T / (c.Haul == Hauls.Take ? 1.3 : 1.5))); else if (o.Settled && (o == c.By && o.At.Place == "load" || o.Buyer && o.At.Place == "give" && c.On(Rests.Basket) > 0)) bow = .14; o.Bow += (bow - o.Bow) * Math.Min(1, dt * 7); if (!o.Child) o.Tilt = -o.Bow; }
            foreach (var b in c.Goods)
            {
                var o = b.At == Rests.Sold ? b.Whose : b.At == Rests.Arms ? c.By : null; double[] to; double turn; if (o != null) { to = Fromhim(o, 0, Armheight(b.Dye), b.Dye == Rooms.FURN ? .135 : .118); turn = o.Rot + Armturn(b.Dye); } else if (b.At == Rests.Basket) { var p = Rooms.PALLETAT; to = new[] { p[0], Rooms.PALLETY + (b.Dye == Rooms.WOOD ? Rooms.LOGR * Rooms.STACKLOG : b.Dye == Rooms.PLANKS ? .0068 : b.Dye == Rooms.CLOTH ? .0285 : 0), p[1] }; turn = b.Dye == Rooms.CLOTH ? Math.PI / 2 : b.Dye == Rooms.FURN ? Math.PI : 0; } else { to = Rooms.Storespot(b.Dye, b.Slot); turn = Rooms.Storeyaw(b.Dye, b.Slot); }
                Travel(b, to, turn, dt);
            }
        }

        // the hands: at what they carry, at the quill, at the slate, at the shelf that is wiped; the child's at its apple
        bool Depotgrips(One o, out Grips.At right, out Grips.At left)
        {
            right = left = default; var c = Depot; double cs = Math.Cos(o.Rot), sn = Math.Sin(o.Rot), big = o.Child ? .6 : 1, cb = Math.Cos(o.Tilt), sb = Math.Sin(o.Tilt); Grips.At Near1(double[] p, int side) { double du = p[0] - o.U, dw = p[2] - o.W, x = (du * cs - dw * sn) / big, y = (p[1] - o.Lift) / big, z = (du * sn + dw * cs) / big; var g = Within(new Grips.At(x, y * cb - z * sb, z * cb + y * sb), side); return g.Z < -.015 ? new Grips.At(g.X, g.Y, -.015) : g; }
            if (o.Child) { if (!o.Settled || o.At.Place != "sort") return false; int held = Appleheld(c); if (held < 0) return false; var at = Applespot(c, held); right = Near1(new[] { at[0] + .006, at[1] + .012, at[2] }, -1); left = new Grips.At(.075, .120, .060); return true; }
            Woven own = null; foreach (var b in c.Goods) if (b.At == Rests.Sold && b.Whose == o || b.At == Rests.Arms && o == c.By || b == c.Item && o == c.By && o.Settled && b.Near < 1 || b.At == Rests.Basket && b.Near < 1 && o.Settled && o.Buyer && o.At.Place == "give" && b == c.Inward) own = b;
            if (own == null && o.Settled && o == c.By && c.Item != null && (c.Haul == Hauls.Fetch || c.Haul == Hauls.Take) && c.T < .4) own = c.Item; if (own != null) { var h = ARMED[own.Dye]; right = Near1(new[] { own.U - cs * h[0], own.Y + h[1], own.W + sn * h[0] }, -1); left = Near1(new[] { own.U + cs * h[0], own.Y + h[1], own.W - sn * h[0] }, 1); return true; }
            if (o == c.Keeps && c.Hasslate) { var s = c.Slate.At; left = Near1(new[] { s[0] + cs * .030, s[1] + .018, s[2] - sn * .030 }, 1); double tick = c.Slated ? .010 * Math.Max(0, Math.Sin(c.Counts * 7)) : 0; right = c.Slated ? Near1(new[] { s[0] - cs * .012, s[1] + .052 + tick, s[2] + sn * .012 }, -1) : new Grips.At(-.095, .085, .020); return true; }
            if (!o.Settled) return false; if (o == c.Keeps && o.At.Place == "desk") { var q = c.Quill.At; right = Near1(new[] { q[0] - .012, q[1] + .024, q[2] + .004 }, -1); left = Near1(new[] { Rooms.BOOKAT[0] - .020, Rooms.BOOKAT[1] + .010, Rooms.BOOKAT[2] - .036 }, 1); return true; }
            if (o == c.By && c.Dusts && !o.At.Place.StartsWith("desk")) { double t = c.Tidy, x = .050 * Math.Sin(t * 3.1), high = o.At.Place[0] == 'p' ? .125 : .185 + .035 * Math.Sin(t * .9); right = Within(new Grips.At(-.050 + x, high, .135), -1); left = Within(new Grips.At(.055 + .3 * x, high - .020, .125), 1); return true; } return false;
        }
    }
}
