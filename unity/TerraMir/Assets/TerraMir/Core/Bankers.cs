// Step U1248 (Core/Bankroom): who works in the port bank that is looked into. The teller takes a bag from the safe or from a visitor, pours it out, counts the coins into stacks, writes them down, packs them up, weighs the bag every
// other time and puts it into the safe. The minter works at the press; the piece there is as far as the next mark really is, and a mark that is ready goes to the tray. Whoever is alone does both. A visitor brings a bag and gets a
// receipt, or opens a box of his own; while the teller is busy he waits on the bench. A child feeds the clay pig, another builds a tower of wooden coins.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class HouseLife
    {
        public enum Tellings { Rest, Fetch, Back, Pour, Count, Write, Pack, Weigh, Stow } public enum Gives { None, Take, Bring }
        public const int BAG = 0, MARK = 1, KEEP = 2, NOTE = 3, COINS = 16, WEIGHTS = 3, DISCS = 8;
        public sealed class Bankwork
        {
            // the things: Dye is what it is (a bag, a mark, what somebody keeps here, a receipt), Slot which one. A bag lies in the safe (Shelf), on the counter (Basket), on the scales (Loom) or in somebody's arms; a mark on the press
            // (Basket), in the tray (Shelf) or on the velvet (Loom)
            public readonly List<Woven> Goods = new List<Woven>(); public int Coins, Marks, Ready; public double Part, Pile; public bool Known, Shown;      // Pile: how many pairs of stacks are seen; Shown: the player looks at the safe
            // what the teller does just now, with which bag; for whom; how often it was done
            public Tellings Now; public double T; internal double Was, Rested; internal One Teller, Minter, Client; public Woven Item; public int Rounds;
            public double Opened, Lean; internal double Leans;      // the leaves of the safe; the beam of the scales, over 0 its right arm is down
            // the press: where in its round the minter is; what he carries to the tray; whoever is alone is now there, now here
            public double Mint; public Gives Give; internal double Given, Missing, Gone; internal Woven Newest; internal bool There; public bool Turns, Cleans;
            public readonly Held Quill = new Held(), Brush = new Held(); public double Drawer; public int Cell = 7; public double Fed, Wobble = 9, Toyed; public bool Feeds, Toys; public int Saved;
            // what sounds: a coin, a stroke of the press, the quill, a bag, the box, the pig, a wooden coin, the tower that falls, a mark in the tray, the leaves of the safe
            public int Clinks, Strokes, Scratches, Bagged, Slides, Jingles, Clacks, Falls, Laid1, Doors; internal int Placed; internal bool Wide;
            public int Of(int kind, Rests at) => Goods.FindAll(b => b.Dye == kind && b.At == at).Count;
        }
        public Bankwork Bank { get; private set; }
        const string SAFECAT = "спит на сейфе"; public const double COINTIME = .85, POURS = 2.6, PACKS = 2.3, WRITTEN = 5.2, WEIGHED = 6.6, STRIKE = 2.2, MINTROUND = 13.4, TOYTIME = 1.5, TOYROUND = DISCS * TOYTIME + 7.0, FEEDS = 7.5;
        static readonly string[] KEPTS = { "письмо", "ракушку", "колечко", "ключик", "картинку" }, MINTED = { "выравнивает заготовку для марки", "чеканит на марке якорь", "покрывает марку эмалью" };
        static readonly double[] BANKDOOR = { -.1115, .345 }, BANKPASS = { .205, .045 }, BANKTURN = { .175, .115 }, BANKMID = { .030, .150 }, BANKTOYS = { .215, .310 }, BAGAT = { -.1450, .0200 }, INKAT = { -.3000, .0530 };

        void Bankers(out double doorU, out double doorW)
        {
            doorU = BANKDOOR[0]; doorW = BANKDOOR[1]; Aisle = .170; double half = Math.PI / 2; void Add(string place, string does, double u, double w, double rot, Figure.Hands h, Figure.Stance st = Figure.Stance.Stand, bool child = false, double beat = 5, double seat = 0, double fu = double.NaN) => Spots.Add(new Spot { Does = does, U = u, W = w, Rot = rot, Stance = st, Hands = h, FromU = double.IsNaN(fu) ? u : fu, FromW = w, Place = place, Child = child, Grown = !child, Beat = beat, Seat = seat });
            Add("till", "встаёт за прилавок", Rooms.POUCHAT[0], -.0580, 0, Figure.Hands.Work, beat: 3.5); Add("scale", "подходит к весам", Rooms.SCALESAT[0], -.0580, 0, Figure.Hands.Work); Add("safe", "открывает сейф", Rooms.SAFEU, -.1260, Math.PI, Figure.Hands.Work); Add("tray", "подходит к лотку", Rooms.TRAYAT[0], -.0580, 0, Figure.Hands.Work); Add("press", "встаёт к прессу", Rooms.PRESSAT[0] - .1330, Rooms.PRESSAT[1], half, Figure.Hands.Work);
            Add("window", "подходит к окошку", Rooms.POUCHAT[0], .1500, Math.PI, Figure.Hands.Down); Add("cell", "подходит к своей ячейке", -.2620, .3050, -half, Figure.Hands.Down); Add("bench", "садится на скамью", Rooms.SETTLEAT[0] - .0040, Rooms.SETTLEAT[1], -half, Figure.Hands.Knees, Figure.Stance.Sit, seat: Rooms.SETTLEY + .0060, fu: .3160);
            Add("pig", "подходит к копилке", Rooms.PIGAT[0] - .0920, Rooms.PIGAT[1], half, Figure.Hands.Hold, child: true); Add("toys", "садится к деревянным монетам", Rooms.DISCAT[0], Rooms.DISCAT[1], -half, Figure.Hands.Hold, Figure.Stance.Ground, true); Bank = new Bankwork(); Bank.Goods.Add(new Woven { Dye = BAG, Slot = 1, At = Rests.Shelf }); Banklays(0);
        }

        bool Staffs(One x) => x != null && !x.Child && !x.Buyer && !x.Leaves && List.Contains(x);
        // the first who came is the teller, the next the minter; whoever is alone is both
        void Bankstaff()
        {
            var c = Bank; if (!Staffs(c.Teller)) c.Teller = List.Find(x => Staffs(x) && x.Comes <= 0 && x != c.Minter) ?? List.Find(x => Staffs(x) && x.Comes <= 0); if (!Staffs(c.Minter) || c.Minter == c.Teller) { var other = List.Find(x => Staffs(x) && x.Comes <= 0 && x != c.Teller); if (!Staffs(c.Minter) || other != null && c.Give == Gives.None) { c.Minter = other ?? c.Teller; c.There = false; } }
        }
        bool Alone => Bank.Teller != null && Bank.Teller == Bank.Minter;
        string Bankpost(One o)
        {
            var c = Bank; Bankstaff(); if (o == c.Minter && (!Alone || c.There || c.Give != Gives.None)) return c.Give == Gives.Bring ? "tray" : "press"; return c.Now == Tellings.Fetch || c.Now == Tellings.Stow ? "safe" : c.Now == Tellings.Weigh ? "scale" : "till";
        }
        // the one whose bag may be next: nobody else is at the window or on the way there, and the teller has nothing in hand
        bool Served(One o) => Bank.Client == null && Bank.Now == Tellings.Rest && !List.Exists(x => x != o && (x.At ?? x.Off) is Spot s && s.Place == "window");
        Spot Bankshift(One o, List<Spot> free)
        {
            Spot To(string place) => free.Find(s => s.Place == place); var c = Bank; if (o.Child) { if (o.At != null) return null; return o.K % 2 == 0 ? To("pig") ?? To("toys") : To("toys") ?? To("pig"); }
            if (o.Buyer) { if (o.Deal == 0) Bankdeal(o); if (o.Deal == 2) return To("cell") ?? (o.At == null ? To("bench") : null); return Served(o) && To("window") is Spot now ? now : o.At == null ? To("bench") ?? To("window") : null; }
            return To(Bankpost(o));
        }
        int dealt;
        void Bankdeal(One o)
        {
            var c = Bank; o.Deal = dealt++ % 2 == 0 ? 1 : 2; Woven b; if (o.Deal == 1) b = new Woven { Dye = BAG, Slot = 2 }; else { if (c.Drawer <= 0) c.Cell = (2 + rnd.Next(3)) * Rooms.CELLCOLS + rnd.Next(3); b = new Woven { Dye = KEEP, Slot = rnd.Next(Herds.KEEPS) }; }
            b.At = Rests.Sold; b.Whose = o; c.Goods.Add(b); var at = Bankhold(o, b); b.U = at[0]; b.Y = at[1]; b.W = at[2]; b.Rot = o.Rot; o.Wish = b.Slot;
        }
        static double[] Bankhold(One o, Woven b) => b.Dye == BAG ? Fromhim(o, 0, .135, .108) : b.Dye == MARK ? Fromhim(o, 0, .170, .105) : b.Dye == NOTE ? Fromhim(o, -.050, .190, .100) : Fromhim(o, -.020, .172, .112);
        static bool Behind(double w) => w < .010;
        void Bankway(One o, double u, double w)
        {
            double fw = o.Off != null ? o.Off.FromW : o.W; o.Way.Clear(); if (Behind(fw) && !Behind(w)) { o.Way.Add(BANKPASS); o.Way.Add(BANKTURN); o.Way.Add(BANKMID); } else if (!Behind(fw) && Behind(w)) { o.Way.Add(BANKMID); o.Way.Add(BANKTURN); o.Way.Add(BANKPASS); } else if (o.Child) { string place = (o.At ?? o.Off)?.Place ?? ""; o.Way.Add(place == "pig" ? BANKMID : BANKTOYS); } o.Way.Add(new[] { u, w });
        }
        string Bankwalk(One o, Spot to)
        {
            var c = Bank; if (o.Child) return to.Place == "pig" ? "бежит к копилке" : "бежит к деревянным монетам"; if (o.Buyer) return to.Place == "bench" ? "идёт к скамье" : to.Place == "cell" ? "несёт " + KEPTS[o.Wish] + " в свою ячейку" : "несёт мешочек монет"; if (o == c.Minter && c.Give == Gives.Bring && to.Place == "tray") return "несёт готовую марку"; return to.Place == "press" ? "идёт к прессу" : to.Place == "safe" ? c.Now == Tellings.Stow ? "несёт мешочек в сейф" : "идёт к сейфу" : to.Place == "scale" ? "несёт мешочек на весы" : to.Place == "tray" ? "идёт к лотку" : c.Now == Tellings.Back ? "несёт мешочек к прилавку" : "идёт к прилавку";
        }

        // what the settlement has now: coins, marks, marks that are ready, how far the next one is (0 … 1)
        public void Banked(int coins, int marks, int ready, double part)
        {
            var c = Bank; if (c == null) return; int was = c.Marks; c.Coins = coins; c.Marks = marks; c.Ready = Math.Max(0, Math.Min(Rooms.TRAYED, ready)); c.Part = Math.Max(0, Math.Min(1, part)); if (c.Known) return; c.Known = true; c.Pile = Rooms.Hoard(coins);
            for (int k = 0; k < c.Ready; k++) Newmark(Rests.Shelf, k, 1); for (int k = 0; k < Math.Min(Rooms.PEGS, marks); k++) Newmark(Rests.Loom, k, 1); Banklays(0);
        }
        Woven Newmark(Rests at, int slot, double size) { var b = new Woven { Dye = MARK, Slot = slot, At = at, Size = size }; var to = Markspot(b); b.U = to[0]; b.Y = to[1]; b.W = to[2]; b.Up = at == Rests.Loom ? 1 : 0; Bank.Goods.Add(b); return b; }
        double[] Markspot(Woven b) => b.At == Rests.Loom ? Rooms.Pegspot(P, b.Slot) : b.At == Rests.Shelf ? Rooms.Trayspot(b.Slot) : new[] { Rooms.PRESSAT[0], Rooms.DIEY, Rooms.PRESSAT[1] };
        int Markfree(Rests at, int most) { for (int k = 0; k < most; k++) { int q = k; if (!Bank.Goods.Exists(b => b.Dye == MARK && b.At == at && b.Slot == q)) return k; } return -1; }
        // how far the piece on the press is; −1 when there is none
        public static int Pieced(Bankwork c) => c.Ready >= Rooms.TRAYED || c.Give != Gives.None ? -1 : Math.Min(Rooms.MARKSTEPS - 1, (int)Math.Floor(c.Part * Rooms.MARKSTEPS));

        void Tellto(Tellings next) { var c = Bank; c.Now = next; c.T = c.Was = 0; if (next == Tellings.Rest) c.Item = null; }
        // what goes on by itself
        void Bankrun(double dt)
        {
            var c = Bank; c.Was = c.T; c.Turns = c.Cleans = c.Feeds = c.Toys = false; var teller = c.Teller; var minter = c.Minter; Bankstaff(); c.Goods.RemoveAll(b => b.At == Rests.Sold && !List.Contains(b.Whose)); if (c.Client != null && (c.Client.Leaves || !List.Contains(c.Client))) c.Client = null;
            // somebody was called away with something in his arms: it goes where it belongs
            if (teller != c.Teller && c.Item != null && (c.Item.At == Rests.Arms || c.Now is Tellings.Fetch or Tellings.Stow or Tellings.Weigh)) { if (c.Item.At != Rests.Shelf) Lay(c.Item, Rests.Shelf, c.Item.Slot, .9); Tellto(Tellings.Rest); } if (minter != c.Minter && c.Give != Gives.None) { if (c.Newest != null && c.Newest.At != Rests.Shelf) Lay(c.Newest, Rests.Shelf, Math.Max(0, Markfree(Rests.Shelf, Rooms.TRAYED)), .9); c.Give = Gives.None; c.Newest = null; }
            // the safe opens for the teller and for the player
            bool wide = c.Shown || c.Teller != null && c.Teller.Settled && c.Teller.At.Place == "safe"; if (wide != c.Wide) { c.Wide = wide; c.Doors++; } c.Opened = Math.Max(0, Math.Min(1, c.Opened + (wide ? dt : -dt) / .75)); double want = Rooms.Hoard(c.Coins); c.Pile += Math.Max(-dt * 7, Math.Min(dt * 7, want - c.Pile));
            // a mark that is ready goes from the press to the tray; those that were fetched fly to the velvet
            int tray = c.Of(MARK, Rests.Shelf), pegs = c.Of(MARK, Rests.Loom), hang = Math.Min(Rooms.PEGS, c.Marks); if (tray > c.Ready) { c.Gone += dt; if (c.Gone > .22) { c.Gone = 0; Woven top = null; foreach (var b in c.Goods) if (b.Dye == MARK && b.At == Rests.Shelf && (top == null || b.Slot > top.Slot)) top = b; int peg = pegs < hang ? Markfree(Rests.Loom, Rooms.PEGS) : -1; if (peg >= 0) Lay(top, Rests.Loom, peg, 1.15); else Lay(top, Rests.Hand, 0, 1); } } else c.Gone = .22;
            if (tray <= c.Ready) { c.Missing = pegs == hang ? 0 : c.Missing + dt; if (c.Missing > .5) { c.Missing = .3; if (pegs < hang) Newmark(Rests.Loom, Markfree(Rests.Loom, Rooms.PEGS), .05); else { Woven last = null; foreach (var b in c.Goods) if (b.Dye == MARK && b.At == Rests.Loom && (last == null || b.Slot > last.Slot)) last = b; if (last != null) last.At = Rests.Hand; } } }
            if (c.Known && tray < c.Ready && c.Give == Gives.None && (!Alone || c.Now == Tellings.Rest)) { if (c.Minter == null) { Newmark(Rests.Shelf, Markfree(Rests.Shelf, Rooms.TRAYED), .05); c.Laid1++; } else { c.Newest = Newmark(Rests.Basket, 0, 1); c.Give = Gives.Take; c.Given = 0; Choose(c.Minter); } }
            foreach (var b in c.Goods) if (b.Dye == BAG && b.Slot == 2 && b.At == Rests.Shelf && b != c.Item && (b.Asked += dt) > 7) b.At = Rests.Hand;
            foreach (var b in c.Goods) if (b.At == Rests.Hand) b.Size -= dt * 1.6; else if (b.Size < 1) b.Size = Math.Min(1, b.Size + dt * 1.8); c.Goods.RemoveAll(b => b.At == Rests.Hand && b.Size <= .05 || b.Dye == KEEP && b.At == Rests.Shelf && c.Drawer <= 0); c.Wobble += dt;
            // nobody is at the box: it shuts
            if (c.Drawer > 0 && !List.Exists(x => x.Buyer && x.Settled && x.At.Place == "cell" && !x.Leaves)) c.Drawer = Math.Max(0, c.Drawer - dt / .6);
        }
        // a finger on the pig: it shakes and jingles
        public void Jingle() { var c = Bank; if (c == null || c.Wobble < .5) return; c.Wobble = 0; c.Jingles++; }

        void Banktoil(One o, double dt)
        {
            var c = Bank; if (!o.Settled) return; string place = o.At.Place; o.Stays = 9; if (o.Buyer) { Bankguest(o, dt, place); return; }
            if (o.Child)
            {
                if (place == "pig") { double was = c.Fed % FEEDS; c.Feeds = true; c.Fed += dt; double t = c.Fed % FEEDS; if (was < 1.5 && t >= 1.5) { c.Saved++; c.Jingles++; c.Wobble = 0; } o.Does = t < 1.5 ? "бросает монетку в копилку" : t < 4.6 ? "слушает, как звенит копилка" : "ищет в кармане ещё монетку"; }
                else { c.Toys = true; c.Toyed += dt; double t = Toytime(c); o.Does = t < DISCS * TOYTIME ? "строит башню из деревянных монет" : t < TOYROUND - 3.2 ? "любуется башней" : t < TOYROUND - 1.9 ? "смеётся: башня рассыпалась" : "собирает деревянные монеты"; int n = t < DISCS * TOYTIME ? (int)(t / TOYTIME + .22) : t > TOYROUND - 3.2 ? 99 : c.Placed; if (n != c.Placed) { if (n == 99) c.Falls++; else if (n > 0) c.Clacks++; c.Placed = n; } } return;
            }
            string post = Bankpost(o); if (post != place) { Choose(o); if (o.Settled) { o.Hands = Figure.Hands.Down; o.Does = "ждёт, пока освободится место"; } return; }
            if (place == "press" || place == "tray") { Mints(o, dt); return; } Tells(o, dt);
        }
        void Mints(One o, double dt)
        {
            var c = Bank; if (c.Give != Gives.None)
            {
                double was = c.Given; c.Given += dt; bool Past(double t) => was < t && c.Given >= t; if (c.Give == Gives.Take) { o.Does = "снимает готовую марку с пресса"; if (Past(.45)) Lay(c.Newest, Rests.Arms, 0, .7); if (c.Given > 1.3) { c.Give = Gives.Bring; c.Given = 0; Choose(o); } } else { o.Does = "кладёт марку в лоток"; if (Past(.15)) Lay(c.Newest, Rests.Shelf, Math.Max(0, Markfree(Rests.Shelf, Rooms.TRAYED)), .8); if (Past(.90)) c.Laid1++; if (c.Given > 1.4) { c.Give = Gives.None; c.Newest = null; Choose(o); } } return;
            }
            double m = c.Mint; c.Mint += dt; int piece = Pieced(c); if (piece < 0) { o.Does = c.Mint % 9 < 5 ? "протирает пресс: обе марки готовы" : "ждёт, пока заберут марки"; c.Cleans = c.Mint % 9 < 5; if (c.Mint > MINTROUND) { c.Mint = 0; Nextpost(o); } return; }
            for (int k = 0; k < 3; k++) { double hit = k * STRIKE + 1.05; if (m < hit && c.Mint >= hit) c.Strokes++; } c.Turns = c.Mint < 3 * STRIKE; c.Cleans = c.Mint >= 3 * STRIKE + .3 && c.Mint < 3 * STRIKE + 4.2; o.Does = c.Turns ? MINTED[piece] : c.Cleans || c.Mint < 3 * STRIKE + .3 ? "чистит марку щёткой" : "разглядывает марку"; if (c.Mint > MINTROUND) { c.Mint = 0; Nextpost(o); }
        }
        void Nextpost(One o) { if (Alone && Bank.There) { Bank.There = false; Bank.Rested = 1; Choose(o); } }
        // how far the screw is down at this moment of the minter's round
        public static double Screwed(Bankwork c) { double t = c.Mint; if (!c.Turns || t >= 3 * STRIKE) return 0; t %= STRIKE; return t < .70 ? 0 : t < 1.05 ? Math.Pow((t - .70) / .35, 2) : t < 1.18 ? 1 : 1 - Soft((t - 1.18) / .90); }

        void Tells(One o, double dt)
        {
            var c = Bank; c.T += dt; bool Past(double t) => c.Was < t && c.T >= t; if ((c.Now is Tellings.Fetch or Tellings.Stow) && c.Opened < .8 && c.T > .05) c.T = c.Was = .05; switch (c.Now)
            {
                case Tellings.Rest:
                    o.Does = c.Client != null ? "берёт у посетителя мешочек" : "ждёт посетителей"; var theirs = c.Client == null ? null : c.Goods.Find(b => b.Dye == BAG && b.Slot == 2 && b.At == Rests.Basket); if (theirs != null && theirs.Near >= 1) { c.Rested = 0; Tellto(Tellings.Pour); c.Item = theirs; break; }
                    if (Alone && c.Rested <= 0 && c.Client == null && !List.Exists(x => x.Buyer && x.Deal == 1 && !x.Leaves)) { c.There = true; c.Mint = 0; Choose(o); break; } bool comes = List.Exists(x => x.Buyer && x.Deal == 1 && !x.Gone && !x.Leaves); if (c.T > (comes ? 14 : 3.2)) { c.Rested = 0; var own = c.Goods.Find(b => b.Dye == BAG && b.Slot == 1); Tellto(Tellings.Fetch); c.Item = own; Choose(o); } break;
                case Tellings.Fetch: o.Does = c.Opened < .8 ? "открывает сейф" : "достаёт мешочек из сейфа"; if (Past(.35)) Lay(c.Item, Rests.Arms, c.Item.Slot, .8); if (c.T > 1.25) { var b = c.Item; Tellto(Tellings.Back); c.Item = b; Choose(o); } break;
                case Tellings.Back: o.Does = "ставит мешочек на прилавок"; if (Past(.12)) Lay(c.Item, Rests.Basket, c.Item.Slot, .7); if (Past(.78)) c.Bagged++; if (c.T > 1.0) Next(Tellings.Pour); break;
                case Tellings.Pour: o.Does = "высыпает монеты"; if (Math.Floor(c.T / .16) > Math.Floor(c.Was / .16)) c.Clinks++; if (c.T > POURS) Next(Tellings.Count); break;
                case Tellings.Count: { int n = Math.Min(COINS, (int)(c.T / COINTIME + .15)); if (n > (int)(c.Was / COINTIME + .15)) c.Clinks++; o.Does = n > 0 ? "считает монеты: " + n : "считает монеты"; if (c.T > COINS * COINTIME + .5) Next(Tellings.Write); break; }
                case Tellings.Write:
                    o.Does = c.Client != null ? "пишет расписку" : "записывает в книгу"; if (Math.Floor(c.T / .42) > Math.Floor(c.Was / .42) && c.T < WRITTEN - .9) c.Scratches++; if (Past(WRITTEN - .8) && c.Client != null) { var l = Rooms.LEDGERAT; var note = new Woven { Dye = NOTE, At = Rests.Sold, Whose = c.Client, U = l[0] + .030, Y = l[1] + .012, W = l[2], Size = .4 }; c.Goods.Add(note); Lay(note, Rests.Sold, 0, 1.0); } if (c.T > WRITTEN) Next(Tellings.Pack); break;
                case Tellings.Pack: o.Does = "складывает монеты в мешочек"; if (Math.Floor(c.T / .14) > Math.Floor(c.Was / .14) && c.T < PACKS - .3) c.Clinks++; if (Past(PACKS - .05)) { c.Rounds++; Lay(c.Item, Rests.Arms, c.Item.Slot, .6); } if (c.T > PACKS + .5) { if (c.Rounds % 2 == 1) Next(Tellings.Weigh); else Next(Tellings.Stow); Choose(o); } break;
                case Tellings.Weigh: o.Does = c.T < 4.7 ? "взвешивает мешочек" : "записывает вес"; if (Past(.12)) Lay(c.Item, Rests.Loom, c.Item.Slot, .7); if (Past(.80)) c.Bagged++; for (int k = 0; k < WEIGHTS; k++) if (Past(1.3 + k + .55)) c.Clinks++; if (Past(WEIGHED - .8)) Lay(c.Item, Rests.Arms, c.Item.Slot, .7); if (c.T > WEIGHED) { Next(Tellings.Stow); Choose(o); } break;
                default: o.Does = "убирает мешочек в сейф"; if (Past(.15)) Lay(c.Item, Rests.Shelf, c.Item.Slot, .9); if (Past(1.0)) c.Bagged++; if (c.T > 1.35) { Tellto(Tellings.Rest); Choose(o); } break;
            }
        }
        void Next(Tellings next) { var item = Bank.Item; Tellto(next); Bank.Item = item; }
        void Bankguest(One o, double dt, string place)
        {
            var c = Bank; o.Asks += dt; var own = c.Goods.Find(b => b.At == Rests.Sold && b.Whose == o && b.Dye != NOTE); if (place == "bench") { o.Does = "ждёт своей очереди"; o.Hands = Figure.Hands.Hold; if (o.Asks > 75) o.Gone = true; else if (o.Deal == 2 ? !List.Exists(x => x != o && (x.At ?? x.Off) is Spot s && s.Place == "cell") : Served(o)) { o.Asks = 0; Choose(o); } return; }
            if (place == "cell")
            {
                double t = o.Asks; if (t - dt <= 0) c.Slides++; if (t < 4.4) c.Drawer = Math.Min(1, c.Drawer + dt / .6); else { if (c.Drawer >= 1) c.Slides++; c.Drawer = Math.Max(0, c.Drawer - dt / .6); } if (own != null && t > .85) { Lay(own, Rests.Shelf, own.Slot, .9); own.Whose = null; }
                o.Does = t < .85 ? "открывает свою ячейку" : t < 1.9 ? "кладёт " + KEPTS[o.Wish] + " на хранение" : t < 4.4 ? "любуется: " + KEPTS[o.Wish] + " на месте" : "запирает ячейку"; o.Hands = Figure.Hands.Down; if (t > 5.5) o.Gone = true; return;
            }
            if (own != null) { o.Does = "отдаёт мешочек на хранение"; if (c.Client == null && o.Asks > .4) { Lay(own, Rests.Basket, own.Slot, .8); own.Whose = null; c.Client = o; } return; }
            var note = c.Goods.Find(b => b.Dye == NOTE && b.Whose == o); if (note != null) { o.Does = "получает расписку"; if (note.Near >= 1 && (note.Asked += dt) > .8) { c.Client = null; o.Gone = true; } return; } o.Hands = Figure.Hands.Down; o.Does = c.Now == Tellings.Count ? "следит, как считают монеты" : "ждёт расписку"; if (o.Asks > 90) { c.Client = null; o.Gone = true; }
        }

        // ---- where things are
        static double[] Bagmouth(Woven b) => new[] { b.U, b.Y + .046, b.W };
        static double[] Heapspot(int k) { double a = k < 7 ? (k - 1) * Math.PI / 3 + .2 : k < 13 ? (k - 7) * Math.PI / 3 + .7 : (k - 13) * 2 * Math.PI / 3, r = k == 0 ? 0 : k < 7 ? .0178 : k < 13 ? .0120 : .0070; return new[] { -.1920 + r * Math.Cos(a), Rooms.TILLY + .0006 + (k < 7 ? .0004 * k : k < 13 ? .0052 + .0009 * (k - 7) : .0118 + .0012 * (k - 13)), .0240 + r * .85 * Math.Sin(a) }; }
        static double[] Stackspot(int order) => new[] { -.3000 + .0205 * (order / 4) + .0006 * (order % 3 - 1), Rooms.TILLY + .0005 + .0037 * (order % 4), .0215 + .0006 * (order % 2) };
        static double[] Flies(double[] a, double[] b, double n, double high) { n = Soft(n); return new[] { a[0] + (b[0] - a[0]) * n, a[1] + (b[1] - a[1]) * n + high * 4 * n * (1 - n), a[2] + (b[2] - a[2]) * n }; }
        // the k-th coin on the counter; null while it is in the bag
        public static double[] Coinspot(Bankwork c, int k)
        {
            int order = COINS - 1 - k; double t = c.T; if (c.Item == null) return null; switch (c.Now)
            {
                case Tellings.Pour: { double n = (t - .15 - .115 * k) / .50; return n <= 0 ? null : Flies(Bagmouth(c.Item), Heapspot(k), n, .020); }
                case Tellings.Count: return Flies(Heapspot(k), Stackspot(order), (t - order * COINTIME - .15) / .60, .030);
                case Tellings.Write: return Stackspot(order);
                case Tellings.Pack: { double n = (t - .15 - .105 * (COINS - 1 - order)) / .45; return n >= 1 ? null : Flies(Stackspot(order), Bagmouth(c.Item), n, .030); }
                default: return null;
            }
        }
        static int Coinheld(Bankwork c) { if (c.Now != Tellings.Count) return -1; int n = (int)(c.T / COINTIME); return n < COINS && c.T - n * COINTIME < .78 ? COINS - 1 - n : -1; }
        // the pans: where the cords are tied to the beam (side −1 or 1); the weights, before the scales or on the left pan
        public static double[] Panspot(Bankwork c, int side) { var s = Rooms.SCALESAT; return new[] { s[0] + side * Rooms.SCALEARM * Math.Cos(c.Lean), s[1] + Rooms.SCALEUP - .0010 - side * Rooms.SCALEARM * Math.Sin(c.Lean), s[2] }; }
        public static double[] Weightspot(Bankwork c, int k)
        {
            var s = Rooms.SCALESAT; double[] rest = { s[0] - .0180 + .0180 * k, Rooms.TILLY, .0760 }; if (c.Now != Tellings.Weigh) return rest; var pan = Panspot(c, -1); double a = k * 2.1; double[] on = { pan[0] + .0075 * Math.Cos(a), pan[1] - Rooms.SCALELOW + .0016, pan[2] + .0075 * Math.Sin(a) }; double t = c.T, up = Math.Max(0, Math.Min(1, (t - 1.3 - k) / .55)), down = Math.Max(0, Math.Min(1, (t - WEIGHED + 1.2 - .2 * k) / .55)); return down > 0 ? Flies(on, rest, down, .018) : Flies(rest, on, up, .018);
        }
        static double Toytime(Bankwork c) => c.Toyed % TOYROUND;
        // the k-th wooden coin: on the floor before the child, on the tower, or as it fell; Tilt: how it lies then
        public static double[] Discspot(Bankwork c, int k)
        {
            double t = Toytime(c); var s = Rooms.DISCAT; double a = k * .72 - 1.35 - (k % 2) * .06, r = k % 2 == 0 ? .0620 : .0980; double[] heap = { s[0] - .0120 - r * Math.Cos(a) * .55 - (k % 2) * .0120, .0005, s[1] + r * Math.Sin(a) * .78 }, top = { s[0] - .0840 + .0011 * ((k * 5) % 3 - 1), .0005 + .0079 * k, s[1] + .0011 * ((k * 7) % 3 - 1) };
            double n = (t - k * TOYTIME - .25) / .95, fall = (t - (TOYROUND - 3.2) - .03 * (DISCS - 1 - k)) / .55; if (fall > 0) { double b = k * 2.4, far = .012 + .0052 * k, n1 = Math.Max(0, Math.Min(1, fall)), home = Math.Max(0, Math.Min(1, (t - TOYROUND + 1.9 - .10 * k) / .85)); double[] lies = { top[0] + far * Math.Cos(b), .0005 + (k > 5 ? .0078 : 0), top[2] + far * Math.Sin(b) }; var at = new[] { top[0] + (lies[0] - top[0]) * n1, top[1] + (lies[1] - top[1]) * n1 * n1, top[2] + (lies[2] - top[2]) * n1 }; return home > 0 ? Flies(lies, heap, home, .020) : at; } return Flies(heap, top, n, .028 + .004 * k);
        }
        static int Discheld(Bankwork c) { double t = Toytime(c); int k = (int)(t / TOYTIME); return k < DISCS && t - k * TOYTIME is > .05 and < 1.35 ? k : -1; }
        // the coin that the child drops into the pig; null when there is none
        public static double[] Pigcoin(Bankwork c) { double t = c.Fed % FEEDS; if (!c.Feeds || t > 1.75) return null; var g = Rooms.PIGAT; double slot = Rooms.PIGY + Rooms.PIGSLOT; double[] hand = { g[0] - .0560, .0960, g[1] + .0180 }, over = { g[0], slot, g[1] }; if (t < 1.35) return Flies(hand, over, t / 1.25, .012); return new[] { over[0], slot - .0300 * (t - 1.35) / .40, over[2] }; }

        void Banklays(double dt)
        {
            var c = Bank; var l = Rooms.LEDGERAT; bool writes = c.Now == Tellings.Write && c.Teller != null && c.Teller.Settled && c.Teller.At.Place == "till" && c.T < WRITTEN - .8; double w = c.T * 5.5;
            if (writes) Moves(c.Quill, new[] { l[0] + .006 + .026 * (c.T / 1.7 % 1), l[1] + .0062 + .0014 * Math.Max(0, Math.Sin(w * 1.7)), l[2] - .012 + .009 * Math.Floor(c.T / 1.7 % 3) + .0014 * Math.Sin(w * 3) }, .6, .50, 15, dt); else Moves(c.Quill, new[] { INKAT[0], Rooms.TILLY + .0040, INKAT[1] }, .3, .18, 9, dt);
            var p = Rooms.PRESSAT; if (c.Cleans && c.Minter != null && c.Minter.Settled && c.Minter.At.Place == "press") { bool piece = Pieced(c) >= 0; double t = c.Mint * 4.2; Moves(c.Brush, piece ? new[] { p[0] + .009 * Math.Cos(t), Rooms.DIEY + .0040, p[1] + .009 * Math.Sin(t) } : new[] { p[0] - .020, Rooms.PRESSY + .0160 + .0500 * (.5 + .5 * Math.Sin(t * .35)), p[1] + .0420 + .004 * Math.Sin(t * 2) }, -Math.PI / 2, .55, 12, dt); } else Moves(c.Brush, new[] { p[0] + .0380, Rooms.PRESSY + .0050, p[1] + .0620 }, 0, .10, 8, dt);
            // the scales lean to the bag until the weights are on the other pan
            double weight = c.Goods.Exists(b => b.Dye == BAG && b.At == Rests.Loom && b.Near > .8) ? 1 : 0, on = 0; if (c.Now == Tellings.Weigh) for (int k = 0; k < WEIGHTS; k++) if (c.T > 1.3 + k + .5 && c.T < WEIGHED - 1.2 + .2 * k) on += 1.0 / WEIGHTS; double lean = .24 * Math.Max(-1, Math.Min(1, weight - on)); double left = Math.Min(.05, Math.Max(0, dt)); c.Leans += ((lean - c.Lean) * 46 - c.Leans * 5.2) * left; c.Lean = Math.Max(-.26, Math.Min(.26, c.Lean + c.Leans * left));
            foreach (var o in List) { double bow = o.Settled && o == c.Teller && o.At.Place == "safe" && c.Opened >= .8 ? .22 * Math.Sin(Math.PI * Math.Min(1, c.T / 1.3)) : o.Settled && o == c.Minter && o.At.Place == "press" && c.Turns ? .10 * Screwed(c) : o.Settled && o.Buyer && o.At.Place == "window" && c.Goods.Exists(b => b.Dye == BAG && b.Slot == 2 && b.At == Rests.Basket && b.Near < 1) ? .10 : 0; o.Bow += (bow - o.Bow) * Math.Min(1, dt * 7); if (!o.Child) o.Tilt = -o.Bow; }
            foreach (var b in c.Goods)
            {
                var o = b.At == Rests.Sold ? b.Whose : b.At == Rests.Arms ? b.Dye == MARK ? c.Minter : c.Teller : null; double[] to; double turn = 0, up = b.Dye == MARK ? 0 : 1; if (o != null) { to = Bankhold(o, b); turn = o.Rot; if (b.Dye == MARK) up = .45; else if (b.Dye == NOTE) up = .6; }
                else if (b.Dye == BAG) { if (b.At == Rests.Hand) to = new[] { b.U, b.Y, b.W }; else if (b.At == Rests.Shelf) to = Rooms.Bagspot(b.Slot); else if (b.At == Rests.Loom) { var q = Panspot(c, 1); to = new[] { q[0], q[1] - Rooms.SCALELOW + .0016, q[2] }; } else { to = b.Slot == 2 && c.Item != b ? Rooms.POUCHAT : new[] { BAGAT[0], Rooms.TILLY, BAGAT[1] }; } }
                else if (b.Dye == MARK) { to = b.At == Rests.Hand ? new[] { b.U, b.Y, b.W } : Markspot(b); up = b.At == Rests.Loom ? 1 : b.At == Rests.Hand ? b.Up : 0; } else if (b.Dye == KEEP && b.At == Rests.Shelf) { var q = Rooms.Cellspot(P, c.Cell); to = new[] { q[0] - .0240 + .0520 * Soft(c.Drawer), q[1] - .0180, q[2] }; turn = Math.PI / 2; } else to = new[] { b.U, b.Y, b.W };
                b.Up += (up - b.Up) * Math.Min(1, dt <= 0 ? 1 : dt * 5); if (b.Dye == BAG && b.At == Rests.Basket && b.Near >= 1 && dt > 0) { double k = Math.Min(1, dt * 6); to = new[] { b.U + (to[0] - b.U) * k, to[1], b.W + (to[2] - b.W) * k }; } Travel(b, to, turn, dt);
            }
        }

        // the hands: at the bag, at the coin that is counted, at the quill, at a weight, at the ball of the press, at the brush; a visitor's at what he brings and at the knob of his box; a child's at its coin
        bool Bankgrips(One o, out Grips.At right, out Grips.At left)
        {
            right = left = default; var c = Bank; double cs = Math.Cos(o.Rot), sn = Math.Sin(o.Rot), big = o.Child ? .6 : 1, cb = Math.Cos(o.Tilt), sb = Math.Sin(o.Tilt); Grips.At Near1(double[] p, int side) { double du = p[0] - o.U, dw = p[2] - o.W, x = (du * cs - dw * sn) / big, y = (p[1] - o.Lift) / big, z = (du * sn + dw * cs) / big; var g = Within(new Grips.At(x, y * cb - z * sb, z * cb + y * sb), side); return g.Z < -.015 ? new Grips.At(g.X, g.Y, -.015) : g; }
            if (o.Child) { if (!o.Settled) return false; if (o.At.Place == "toys") { int k = Discheld(c); if (k < 0) return false; var d = Discspot(c, k); right = Near1(new[] { d[0] + .004, d[1] + .012, d[2] + .004 }, -1); left = new Grips.At(.075, .120, .060); return true; } var coin = Pigcoin(c); if (coin == null || c.Fed % FEEDS > 1.3) return false; right = Near1(new[] { coin[0] - .006, coin[1] + .008, coin[2] }, -1); left = new Grips.At(.080, .150, .070); return true; }
            Woven own = null; foreach (var b in c.Goods) if (b.Dye != NOTE && (b.At == Rests.Sold && b.Whose == o || b.At == Rests.Arms && (b.Dye == MARK ? o == c.Minter && b == c.Newest : o == c.Teller) || o.Settled && b.Near < 1 && (b == c.Item && o == c.Teller && (b.Dye == BAG && c.Now is Tellings.Fetch or Tellings.Back or Tellings.Weigh or Tellings.Stow) || b == c.Newest && o == c.Minter || b.Dye == BAG && b.Slot == 2 && b.At == Rests.Basket && o == c.Client && b != c.Item))) own = b;
            if (own != null) { if (own.Dye == BAG) { right = Near1(new[] { own.U - cs * .027, own.Y + .018, own.W + sn * .027 }, -1); left = Near1(new[] { own.U + cs * .027, own.Y + .018, own.W - sn * .027 }, 1); } else { right = Near1(new[] { own.U - cs * .016, own.Y - .004, own.W + sn * .016 }, -1); left = Near1(new[] { own.U + cs * .016, own.Y - .004, own.W - sn * .016 }, 1); } return true; }
            foreach (var b in c.Goods) if (b.Dye == NOTE && b.Whose == o) { right = Near1(new[] { b.U, b.Y - .002, b.W }, -1); left = new Grips.At(.095, .090, .020); return true; }
            if (!o.Settled) return false; string place = o.At.Place; if (o.Buyer) { if (place != "cell" || c.Drawer <= 0 || o.Asks > .85 && o.Asks < 4.3) return false; var q = Rooms.Cellspot(P, c.Cell); left = Near1(new[] { q[0] + .0520 * Soft(c.Drawer) + .012, q[1] - .006, q[2] }, 1); right = new Grips.At(-.095, .100, .030); return true; }
            if (place == "till" && o == c.Teller)
            {
                int k = Coinheld(c); if (c.Now == Tellings.Count) { var at = k >= 0 ? Coinspot(c, k) : new[] { -.2100, Rooms.TILLY + .030, .020 }; right = Near1(new[] { at[0], at[1] + .012, at[2] - .006 }, -1); left = Near1(new[] { -.1800, Rooms.TILLY + .010, .004 }, 1); return true; }
                if (c.Now == Tellings.Write) { var q = c.Quill.At; right = Near1(new[] { q[0] + .004, q[1] + .022, q[2] - .010 }, -1); left = Near1(new[] { Rooms.LEDGERAT[0] + .050, Rooms.TILLY + .008, .004 }, 1); return true; } if ((c.Now == Tellings.Pour || c.Now == Tellings.Pack) && c.Item != null) { var b = c.Item; left = Near1(new[] { b.U + .022, b.Y + .030, b.W - .006 }, 1); right = Near1(new[] { b.U - .024, b.Y + .034, b.W - .006 }, -1); return true; }
                right = Near1(new[] { o.U - .060, Rooms.TILLY + .006, .010 }, -1); left = Near1(new[] { o.U + .060, Rooms.TILLY + .006, .010 }, 1); return true;
            }
            if (place == "scale") { int k = (int)Math.Floor(c.T - 1.3); bool puts = k >= 0 && k < WEIGHTS && c.T - 1.3 - k < .7; var at = puts ? Weightspot(c, k) : new[] { o.U - .050, Rooms.TILLY + .008, .010 }; right = Near1(new[] { at[0], at[1] + .016, at[2] }, -1); left = Near1(new[] { o.U + .060, Rooms.TILLY + .006, .010 }, 1); return true; }
            if (place == "press" && o == c.Minter)
            {
                var p = Rooms.PRESSAT; if (c.Turns) { double k = Screwed(c), a = Screwangle(k), l = Rooms.ARMLONG; double[] ball = { p[0] - l * Math.Cos(a), Rooms.SCREWUP - Rooms.SCREWFALL * k + .1180, p[1] + l * Math.Sin(a) }; right = Near1(new[] { ball[0] - .004, ball[1] + .004, ball[2] + .010 }, -1); left = Near1(new[] { ball[0] - .004, ball[1] - .002, ball[2] - .012 }, 1); return true; }
                if (c.Cleans) { var q = c.Brush; double s = Math.Sin(q.Pitch); right = Near1(new[] { q.At[0] - .034 * s, q.At[1] + .030, q.At[2] }, -1); left = Near1(new[] { p[0] - .046, Rooms.PRESSY + .008, p[1] - .050 }, 1); return true; } right = Near1(new[] { p[0] - .050, Rooms.PRESSY + .008, p[1] + .050 }, -1); left = Near1(new[] { p[0] - .050, Rooms.PRESSY + .008, p[1] - .050 }, 1); return true;
            }
            return false;
        }
        public static double Screwangle(double k) => -Rooms.SCREWTURN / 2 + Rooms.SCREWTURN * k;
    }
}
