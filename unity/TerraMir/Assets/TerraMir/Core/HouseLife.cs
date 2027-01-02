// Step U1187 (Core/Rooms): who is at home in the house whose roof is off, and what they do there: they drink tea, cook at the stove, look out of the window, sit on the bed; the children play on the rug or
// warm themselves on the stove. Step U1188: in the evening the children go to sleep in the bed and on the stove, the others hear a tale; in most houses a cat lies in a ring. Whoever is called away goes out of the door, whoever comes home comes in by it. In the room's own frame (Rooms.Plan): u to the right, w to the front.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class HouseLife
    {
        // what can be done where. At: the place; From: where one stands before it, beside the aisle; Seat: how high one sits
        public sealed class Spot { public string Does; public double U, W, Rot, Seat, FromU, FromW, Base; public Figure.Stance Stance; public Figure.Hands Hands; public bool Child, Grown = true, Sleeps; public double Beat = 7, Leans = 1.449; public string Place = ""; public double[][] Via = NONE; }      // Base: the floor it stands on (Core/Keepers); Leans: how far back one lies there; Via: in a round room the way from its middle
        static readonly double[][] NONE = new double[0][];
        public sealed class One
        {
            public Folk.Person F; public Kids.Kid H; public Inn.Guest G; public int K; public bool Child => H != null; public object Who => (object)F ?? (object)H ?? G; public string Place => Settled && At != null ? At.Place : "";
            public double U, W, Rot, Lift, Beat; public Figure.Stance Stance; public Figure.Hands Hands; public string Does = ""; public bool Leaves, Settled; public double Foot, Comes; public bool Drinks => Settled && At != null && At.Place == "tea"; public bool Chalks => Settled && At != null && At.Stance == Figure.Stance.Stand && At.Hands == Figure.Hands.Up; public double Greets, Tilt; public bool Buyer, Gone; internal double Asks, Bow; internal int Deal, Wish;      // Foot: how high the floor is under it (Core/Keepers); Greets: so long it still waves to the player; Tilt: how far it lies on its back
            internal Spot At, Off; internal readonly List<double[]> Way = new List<double[]>(); internal double Stays, Sank;
        }
        // the cat: where it lies, which way, how far awake (0 … 1) and where it looks
        public sealed class Puss { public string Lair; public double Size = CATSIZE; public double U, W, Lift, Rot, Awake, Look, Breath; public int Coat; public string Name, Does; public bool Rug; internal double Up; public bool Bird; public double Wings, Flap; public bool Calls => Bird ? Up > 0 && Up < WAKES - .9 : Awake > .6; }      // step U1189: in a round hut it is a parrot (Bird) on its perch: how far its wings are open, and how they beat (-1 … 1)
        public Puss Cat { get; private set; } public bool Night;      // Night: the children go to sleep
        static readonly string[] POLLIES = { "попугай Кеша", "попугай Гоша", "попугай Рио", "попугай Чико", "попугай Жорик", "попугай Лимон" }; const string PREENS = "чистит пёрышки"; static readonly string[] CATS = { "кошка Мурка", "кот Барсик", "кот Васька", "кот Пушок", "кошка Маруся", "кот Тимофей", "кот Кузя", "кошка Дуся" }; static readonly string[] KITTENS = { "котёнок Персик", "котёнок Рыжик", "котёнок Лучик", "котёнок Абрикос" };      // step U1210: the one from the housewarming
        public const double KITTEN = .62, POLLYSIZE = 1.3, CATSIZE = .85, WAKES = 4.5;
        public readonly List<One> List = new List<One>(); public readonly List<Spot> Spots = new List<Spot>(); public readonly Rooms.Plan P;
        public double Aisle { get; private set; }      // how far to the front the free way through the room lies
        const double PACE = .42, SMALLPACE = .52, TURN = 7; readonly Random rnd; readonly double inU, inW, passU, farU; double clock;

        public HouseLife(Rooms.Plan p, int seed = 1187, bool dusk = false)
        {
            P = p; rnd = new Random(seed); if (p.Class) { Lessons(out inU, out inW); return; } if (p.Show) { Exhibits(out inU, out inW); return; } if (p.Tap) { Revels(out inU, out inW); return; } if (p.Rule) { Audience(out inU, out inW); return; } if (p.Plays) { Programme(out inU, out inW); return; } if (p.Horses) { Stalls(out inU, out inW, dusk); uint luck4 = (uint)seed * 2654435761u; luck4 ^= luck4 >> 15; Cat = new Puss { U = Rooms.BALECAT[0], Lift = Rooms.BALECAT[1], W = Rooms.BALECAT[2], Rot = -.6, Coat = (int)(luck4 / 7 % Cats.N), Name = CATS[luck4 / 97 % CATS.Length], Does = BARNCAT }; return; } if (p.Irons) { Smithery(out inU, out inW); uint luck5 = (uint)seed * 2654435761u; luck5 ^= luck5 >> 15; Cat = new Puss { U = Rooms.IRONCAT[0], Lift = Rooms.IRONCAT[1], W = Rooms.IRONCAT[2], Rot = .5, Coat = (int)(luck5 / 7 % Cats.N), Name = CATS[luck5 / 97 % CATS.Length], Does = IRONCATS }; return; } if (p.Boards) { Sawmen(out inU, out inW); uint luck6 = (uint)seed * 2654435761u; luck6 ^= luck6 >> 15; Cat = new Puss { U = Rooms.SAWCATAT[0], Lift = Rooms.SAWCATAT[1], W = Rooms.SAWCATAT[2], Rot = .9, Coat = (int)(luck6 / 7 % Cats.N), Name = CATS[luck6 / 97 % CATS.Length], Does = SAWCAT }; return; } if (p.Stores) { Storemen(out inU, out inW); uint luck7 = (uint)seed * 2654435761u; luck7 ^= luck7 >> 15; Cat = new Puss { U = Rooms.STORECATAT[0], Lift = Rooms.STORECATAT[1], W = Rooms.STORECATAT[2], Rot = -.7, Coat = (int)(luck7 / 7 % Cats.N), Name = CATS[luck7 / 97 % CATS.Length], Does = STORECAT }; return; } if (p.Tills) { Bankers(out inU, out inW); uint luck8 = (uint)seed * 2654435761u; luck8 ^= luck8 >> 15; dealt = (int)(luck8 / 13 % 2); Cat = new Puss { U = Rooms.BANKCATAT[0], Lift = Rooms.BANKCATAT[1], W = Rooms.BANKCATAT[2], Rot = .6, Coat = (int)(luck8 / 7 % Cats.N), Name = CATS[luck8 / 97 % CATS.Length], Does = SAFECAT }; return; } if (p.Carves) { Joinery1(out inU, out inW); uint luck3 = (uint)seed * 2654435761u; luck3 ^= luck3 >> 15; Cat = new Puss { U = Rooms.SHAVINGCAT[0], Lift = Rooms.SHAVINGCAT[1], W = Rooms.SHAVINGCAT[2], Rot = -.7, Coat = (int)(luck3 / 7 % Cats.N), Name = CATS[luck3 / 97 % CATS.Length], Does = WOODCAT }; return; } if (p.Weaves) { Weavery(out inU, out inW); uint luck2 = (uint)seed * 2654435761u; luck2 ^= luck2 >> 15; Cat = new Puss { U = Rooms.WOOLCAT[0], Lift = Rooms.WOOLCAT[1], W = Rooms.WOOLCAT[2], Rot = -.7, Coat = (int)(luck2 / 7 % Cats.N), Name = CATS[luck2 / 97 % CATS.Length], Does = WOOLCATS }; return; } if (p.Bakes) { Ovenmen(out inU, out inW); uint luck1 = (uint)seed * 2654435761u; luck1 ^= luck1 >> 15; Cat = new Puss { U = Rooms.FLOURCAT[0], Lift = Rooms.FLOURCAT[1], W = Rooms.FLOURCAT[2], Rot = 1.1, Coat = (int)(luck1 / 7 % Cats.N), Name = CATS[luck1 / 97 % CATS.Length], Does = BREADCAT }; return; } if (p.Stars) { Gazes(out inU, out inW); uint which = (uint)seed * 2654435761u; which ^= which >> 15; Cat = new Puss { U = Rooms.SKYCAT[0], W = Rooms.SKYCAT[2], Lift = Rooms.SKYCAT[1], Rot = .5, Coat = (int)(which / 7 % Cats.N), Name = CATS[which / 97 % CATS.Length], Does = STARCAT }; return; } if (p.Mill) { Mills(out inU, out inW); uint whom = (uint)seed * 2654435761u; whom ^= whom >> 15; Cat = new Puss { U = Rooms.MILLCAT[0], W = Rooms.MILLCAT[2], Lift = Rooms.MILLCAT[1], Rot = .9, Coat = (int)(whom / 7 % Cats.N), Name = CATS[whom / 97 % CATS.Length], Does = SACKCAT }; return; } if (p.Tower) { Watches(out inU, out inW); uint whose = (uint)seed * 2654435761u; whose ^= whose >> 15; var on = Rooms.Lightat(184, .268, .158); Cat = new Puss { U = on[0], W = on[2], Lift = on[1], Rot = .5, Coat = (int)(whose / 7 % Cats.N), Name = CATS[whose / 97 % CATS.Length], Does = "спит на бочке" }; return; } if (p.Round) { Settle(out inU, out inW); uint luck = (uint)seed * 2654435761u; luck ^= luck >> 15; if (luck % 6 > 0) Cat = new Puss { Bird = true, U = Rooms.PERCH[0], W = Rooms.PERCH[2], Lift = Rooms.PERCHTOP, Rot = Rooms.PERCHES, Coat = (int)(luck / 7 % Herds.POLLIES), Name = POLLIES[luck / 97 % POLLIES.Length], Does = PREENS }; return; } double s = p.X, half = Math.PI / 2; double bed = -p.B + 2 * Rooms.BEDWIDE + .008, stove = -p.B + .275; inU = double.IsNaN(p.Door) ? 0 : p.Door; inW = p.B - .07;
            void Add(string does, double u, double w, double rot, Figure.Stance st, Figure.Hands h, double seat = 0, double fu = double.NaN, double fw = double.NaN, bool child = false, bool grown = true, double beat = 7, string place = "", bool sleeps = false) => Spots.Add(new Spot { Place = place, Sleeps = sleeps, Does = does, U = u, W = w, Rot = rot, Stance = st, Hands = h, Seat = seat, FromU = double.IsNaN(fu) ? u : fu, FromW = double.IsNaN(fw) ? Aisle : fw, Child = child, Grown = grown, Beat = beat });
            double cook = s * (p.A - Rooms.STOVE - .035);
            if (p.Small)
            {
                Aisle = stove + .09; passU = inU; double left = Rooms.BedU(p); Add("готовит у печи", cook, stove + .085, Math.PI, Figure.Stance.Stand, Figure.Hands.Work, beat: 3.2);
                foreach (int e in new[] { 1, -1 }) Add(e > 0 ? "отдыхает на кровати" : "штопает на кровати", left + s * e * .105, bed - .055, 0, Figure.Stance.Sit, e > 0 ? Figure.Hands.Knees : Figure.Hands.Hold, Rooms.BED + .012, fw: bed + .10, child: true, place: "bed");
                Add("смотрит в дверь", inU + .02, inW - .06, 0, Figure.Stance.Stand, Figure.Hands.Down);
            }
            else
            {
                double t = Rooms.TableU(p), tw = Rooms.TableW(p); Aisle = (bed + tw - .125) / 2; passU = s * (p.A - .275); double edge = farU = -s * (p.A - .085);
                Add("пьёт чай", t - s * .32, tw, s * half, Figure.Stance.Sit, Figure.Hands.Hold, .12, edge, tw - .11, place: "tea"); Add("пьёт чай", t + s * .32, tw, -s * half, Figure.Stance.Sit, Figure.Hands.Hold, .12, passU, tw, child: true, place: "tea");
                Add("готовит у печи", cook, stove + .105, Math.PI, Figure.Stance.Stand, Figure.Hands.Work, beat: 3.2);
                double bu = Rooms.BedU(p) + s * .06; Add("отдыхает на кровати", bu, bed - .055, 0, Figure.Stance.Sit, Figure.Hands.Knees, Rooms.BED + .012, child: true, place: "bed"); Add("смотрит в окно", edge, Aisle, -s * half, Figure.Stance.Stand, Figure.Hands.Down);
            }
            uint chance = (uint)seed * 2654435761u; chance ^= chance >> 15; int own = p.Given(2) ? 4 : (int)(chance % 6); bool stove1 = own == 1 || own == 2 || own == 3 || p.Small && own > 0; double rug = Rooms.RugU(p), rw = Rooms.RugW(p), top = -p.B + Rooms.STOVETOP;
            if (own > 0) Cat = stove1 ? new Puss { U = s * (p.A - Rooms.STOVE + .050), W = top, Lift = .392, Rot = s > 0 ? 1.57 : 3.15, Does = "спит на печи" } : new Puss { U = rug + s * .055, W = rw, Rot = s > 0 ? .8 : 2.36, Rug = true, Does = "спит на коврике" };
            if (p.Given(2) && (p.Small || !dusk)) Cat = new Puss { U = Rooms.BedU(p) + s * (Rooms.BedHalf(p) - .078), W = -p.B + .078, Lift = Rooms.BED + .026, Rot = s > 0 ? 2.5 : 4.0, Lair = "спит на кровати" };
            if (Cat != null) { Cat.Coat = (int)(chance / 7 % Cats.N); Cat.Name = CATS[chance / 97 % CATS.Length]; if (p.Given(2)) { Cat.Coat = 0; Cat.Size = KITTEN; Cat.Name = KITTENS[chance / 97 % KITTENS.Length]; } }
            if (Cat != null && Cat.Rug) Add(p.Given(2) ? "гладит котёнка" : "гладит кошку", rug - s * .085, rw + .01, s * half, Figure.Stance.Ground, Figure.Hands.Hold, 0, child: true, grown: false, beat: 14, place: "rug"); else Add("играет на коврике", rug + (p.Small ? 0 : -s * .02), rw + .02, -s * .5, Figure.Stance.Ground, Figure.Hands.Hold, 0, child: true, grown: false, place: "rug");
            Add("спит в кровати", Rooms.BedU(p) - s * (Rooms.BedHalf(p) - .058 - LYING), -p.B + Rooms.BEDWIDE + .004, s * half, Figure.Stance.Lie, Figure.Hands.Down, Rooms.BED + .022 + BACK, Rooms.BedU(p), p.Small ? bed + .10 : Aisle, child: true, grown: false, place: "bed", sleeps: true);
            if (!stove1) { Add("греется на печи", s * (p.A - Rooms.STOVE + .035), top, 0, Figure.Stance.Sit, Figure.Hands.Knees, .392, cook, Aisle, child: true, grown: false, place: "stove"); Add("спит на печи", s * (p.A - Rooms.STOVE - Rooms.NAPE + LYING), top, s * half, Figure.Stance.Lie, Figure.Hands.Down, .392 + BACK, cook, Aisle, child: true, grown: false, place: "stove", sleeps: true); }
        }

        public const double LYING = .263, BACK = .036;      // from a child's feet to the middle of its head as it is drawn, and how thick its back is
        // how far the child in this place is under its blanket
        public double Under(string place) { foreach (var o in List) { var s = o.At ?? o.Off; if (s != null && s.Sleeps && s.Place == place) return Math.Max(0, Math.Min(1, (o.Sank - .55) / .45)); } return 0; }
        // somebody strokes the cat, or the player touches it
        public void Stroke(double seconds = WAKES) { if (Cat != null) Cat.Up = Math.Max(Cat.Up, seconds); }

        public One Of(object who) { foreach (var o in List) if (o.Who == who) return o; return null; }

        // somebody is at home as the roof comes off (at once), or comes home now
        public One Enter(Folk.Person f, Kids.Kid h, int k, bool already)
            => Come(new One { F = f, H = h, K = k }, already);
        // step U1206: a whole class came in by the door in one and the same place. Now one comes after another; Comes: in how many seconds, until then nobody sees him
        const double GAP = .62; double last = -9;
        One Come(One o, bool already)
        {
            if (!already) { last = Math.Max(clock, last + GAP); o.Comes = last - clock; } o.U = inU; o.W = inW; o.Rot = Math.PI; o.Beat = rnd.NextDouble() * 40; List.Add(o); if (P.Plays) Enlist(o); if (P.Bakes || P.Weaves || P.Carves || P.Horses || P.Irons || P.Boards || P.Stores || P.Tills) Hire(o); Choose(o); if (already && o.At != null) { o.Way.Clear(); Sit(o, 1); o.Stays = 6 + rnd.NextDouble() * 14; } return o;
        }

        // here: those who belong in the room just now; the others go out
        public void Update(double dt, Func<object, bool> here)
        {
            clock += dt; Doze(dt); if (P.Plays) Perform(dt); if (P.Stars) Wheels(dt); else if (P.Mill) Grind(dt); else if (P.Tower) Runs(dt); if (P.Bakes) Bakery(dt); if (P.Weaves) Loomrun(dt); if (P.Carves) Joinrun(dt); if (P.Horses) Barnrun(dt); if (P.Irons) Ironrun(dt); if (P.Boards) Sawrun(dt); if (P.Stores) Depotrun(dt); if (P.Tills) Bankrun(dt); for (int q = List.Count - 1; q >= 0; q--)
            {
                var o = List[q]; bool stays = here(o.Who) && !o.Gone; if (o.Comes > 0) { if (!stays) { List.RemoveAt(q); continue; } if ((o.Comes -= dt) > 0) { o.Does = P.Class ? "идёт на урок" : "подходит к двери"; continue; } o.Comes = 0; if (o.Way.Count == 0) Choose(o); } if (!stays && !o.Leaves) { o.Leaves = true; Rise(o); Lead(o, inU, inW); o.Does = P.Tills ? o.Gone && o.Deal == 1 ? "уходит с распиской" : "выходит из банка" : P.Stores ? o.Gone && o.Deal == 2 ? "уносит, за чем приходил" : "выходит со склада" : P.Boards ? o.Gone ? "уносит новую доску" : "выходит с лесопилки" : P.Irons ? o.Gone ? "уносит обновку от кузнеца" : "выходит из кузницы" : P.Horses ? "выходит из конюшни" : P.Carves ? o.Gone ? "уносит новый стул" : "выходит из столярной" : P.Weaves ? o.Gone ? "уносит новый половик" : "выходит из ткацкой" : P.Bakes ? o.Gone ? "уносит тёплый хлеб" : "выходит из пекарни" : P.Stars ? "выходит из обсерватории" : P.Mill ? "выходит из мельницы" : P.Tower ? "выходит из маяка" : P.Class ? "выходит из школы" : P.Show ? "выходит из кабинета" : P.Tap ? "выходит во двор" : P.Rule || P.Plays ? "выходит на площадь" : "выходит из дома"; } else if (stays && o.Leaves) { o.Leaves = false; o.Way.Clear(); Choose(o); }
                if (o.Greets > 0) o.Greets -= dt; double pace = o.Child ? SMALLPACE : PACE; o.Beat += dt * (o.Way.Count > 0 ? 11 : o.At != null ? o.At.Beat : 7);
                if (o.Off != null) { o.Sank -= dt * 3; if (o.Sank > 0) { Part(o, o.Off); continue; } Part(o, o.Off); o.Off = null; o.Sank = 0; }
                if (o.Way.Count > 0)
                {
                    o.Settled = false; o.Stance = Figure.Stance.Stand; o.Hands = Figure.Hands.Down; if (!P.Tower) o.Lift = P.Plays ? Rooms.Deckat(o.U, o.W) : 0; var to = o.Way[0]; double du = to[0] - o.U, dw = to[1] - o.W, l = Math.Sqrt(du * du + dw * dw); if (l > 1e-6) Face(o, Math.Atan2(du, dw), dt);
                    if (P.Tower && (Math.Abs(to[2] - o.Lift) > .004)) pace *= .62; double step = pace * dt * Math.Max(.25, Math.Cos(Math.Min(1.4, Math.Abs(Stroll.Wrap(Math.Atan2(du, dw) - o.Rot))))); if (P.Tower) { o.Lift += (to[2] - o.Lift) * (l <= step ? 1 : step / l); o.Foot = o.Lift; } if (l <= step) { o.U = to[0]; o.W = to[1]; o.Way.RemoveAt(0); if (o.Way.Count == 0) { if (o.Leaves) { List.RemoveAt(q); continue; } o.Stays = (12 + rnd.NextDouble() * 16) * (P.Class ? 2 : Evenings && !o.Child && o.At != null && o.At.Place == "tea" ? 3 : 1); } } else { o.U += du / l * step; o.W += dw / l * step; }
                    continue;
                }
                if (o.At == null) { if ((o.Stays -= dt) < 0) { o.Stays = 2; Choose(o); } continue; }
                if (P.Plays && Dances(o)) { Prance(o, dt); continue; } Sit(o, dt); if (P.Class && o.Settled) Attend(o); if (P.Plays) Turnout(o); if (P.Stars) Starwork(o); else if (P.Mill) Millwork(o); else if (P.Tower) Tends(o); if (P.Bakes) { Toils(o, dt); if (o.At == null) continue; } if (P.Weaves) { Loomtoil(o, dt); if (o.At == null) continue; } if (P.Carves) { Jointoil(o, dt); if (o.At == null) continue; } if (P.Horses) { Barntoil(o, dt); if (o.At == null) continue; } if (P.Irons) { Irontoil(o, dt); if (o.At == null) continue; } if (P.Boards) { Sawtoil(o, dt); if (o.At == null) continue; } if (P.Stores) { Depottoil(o, dt); if (o.At == null) continue; } if (P.Tills) { Banktoil(o, dt); if (o.At == null) continue; } if (!Evenings && o.Settled && o.At.Place == "tea" && List.Exists(x => x != o && x.Settled && x.At.Place == "tea")) { bool talks = Math.Floor(clock / 3.4) % 2 == (o.At == Spots[0] ? 0 : 1); if (talks) o.Hands = Figure.Hands.Talk; o.Does = "беседует за чаем"; }
                if (Night && !Evenings && o.Settled && o.At.Place == "rug" && !o.At.Sleeps && !(Cat != null && Cat.Rug)) o.Does = "слушает сказку"; if (Night && !Evenings && o.Settled && o.At.Place == "tea" && Listener(o)) { o.Does = "рассказывает сказку"; o.Hands = Figure.Hands.Talk; }
                if (o.Greets > 0 && o.Settled && !o.At.Sleeps) o.Hands = Figure.Hands.Wave; if (!o.Settled) continue; o.Stays -= dt;
                if (o.At.Sleeps) { if (!Night) Choose(o); } else if (o.Child && Night && o.Stays < 8 && Pillow(o) != null || !o.Child && Night && o.At.Place == "bed" && List.Exists(x => x.Child)) Choose(o); else if (o.Stays < 0) { o.Stays = 5; if (rnd.NextDouble() < .8) Choose(o); }
            }
            if (P.Bakes) Lays(dt); if (P.Weaves) Loomlays(dt); if (P.Carves) Joinlays(dt); if (P.Horses) Barnlays(dt); if (P.Irons) Ironlays(dt); if (P.Boards) Sawlays(dt); if (P.Stores) Depotlays(dt); if (P.Tills) Banklays(dt); Eventide(dt); Picturing(dt); if (Treat != null) foreach (var o in List) Relish(o);
        }

        // somebody at the table tells the child on the rug a tale: the first of them
        bool Listener(One o) => List.Exists(x => x.Child && x.Settled && x.At.Place == "rug" && !x.At.Sleeps) && !List.Exists(x => x != o && x.Settled && x.At.Place == "tea" && !x.Child && List.IndexOf(x) < List.IndexOf(o)) && !o.Child;
        // step U1189 (Core/Hutroom): a round hut. Everyone goes by the middle of the room; to the door, and to the far side of the table, round its front
        public const double SLUNG = .165, FEET = .185, LEANS = 1.19; public static readonly double[][] HUTSEATS = { new[] { .350, .045 }, new[] { .118, -.138 } }; static readonly double[] MID = { -.045, .050 }, FRONT = { .100, .262 };
        void Settle(out double doorU, out double doorW)
        {
            doorU = Rooms.HUTR * .90 * Math.Sin(Rooms.Facing(0)); doorW = Rooms.HUTR * .90 * Math.Cos(Rooms.Facing(0)); Aisle = MID[1]; var T = Rooms.BOARD; double lean = Math.Tan(Math.PI / 2 - LEANS), child = -.246 + .307 * Math.Sin(LEANS);
            void Add(string does, double u, double w, double rot, Figure.Stance st, Figure.Hands h, double seat, double fu, double fw, string place = "", bool child1 = false, bool grown = true, bool sleeps = false, double beat = 7, double leans = 1.449, params double[][] via) => Spots.Add(new Spot { Does = does, U = u, W = w, Rot = rot, Stance = st, Hands = h, Seat = seat, FromU = fu, FromW = fw, Place = place, Child = child1, Grown = grown, Sleeps = sleeps, Beat = beat, Leans = leans, Via = via });
            double[] a = HUTSEATS[0], b = HUTSEATS[1]; Add("угощается фруктами", a[0], a[1], Math.Atan2(T[0] - a[0], T[2] - a[1]), Figure.Stance.Ground, Figure.Hands.Hold, .014, .300, .165, "tea", true, via: FRONT); Add("пьёт из кокоса", b[0], b[1], Math.Atan2(T[0] - b[0], T[2] - b[1]), Figure.Stance.Ground, Figure.Hands.Hold, .014, .040, -.110, "tea");
            Add("варит уху на очаге", -.200, .006, -Math.PI / 2, Figure.Stance.Stand, Figure.Hands.Work, 0, -.200, .006, beat: 3.2); double w0 = 234 * Math.PI / 180; Add("смотрит в окно", .315 * Math.Sin(w0), .315 * Math.Cos(w0), w0 - 2 * Math.PI, Figure.Stance.Stand, Figure.Hands.Down, 0, .315 * Math.Sin(w0), .315 * Math.Cos(w0));
            Add("качается в гамаке", FEET, Rooms.SLING[2], Math.PI / 2, Figure.Stance.Lie, Figure.Hands.Down, SLUNG, .020, -.245, "bed", leans: LEANS); Add("спит в гамаке", child, Rooms.SLING[2], Math.PI / 2, Figure.Stance.Lie, Figure.Hands.Down, SLUNG + (FEET - child) * lean, -.040, -.245, "bed", true, false, true, leans: LEANS);
            Rooms.Plan p = P; Add("играет с ракушками", Rooms.RugU(p) - .030, Rooms.RugW(p) + .020, 1.9, Figure.Stance.Ground, Figure.Hands.Hold, 0, Rooms.RugU(p) - .030, Rooms.RugW(p) + .020, "rug", true, false); Add("спит на циновке", Rooms.RugU(p) - .040, Rooms.RugW(p) - .130, Math.PI * .93, Figure.Stance.Lie, Figure.Hands.Down, .010 + BACK, Rooms.RugU(p) + .020, Rooms.RugW(p) - .060, "rug", true, false, true);
        }
        // the way through a round room, without going back and forth
        void Rounds(One o, double u, double w)
        {
            var way = new List<double[]>(); double fu = o.Off != null ? o.Off.FromU : o.U, fw = o.Off != null ? o.Off.FromW : o.W; double Far(double[] q) => TerraMath.JsHypot(q[0] - fu, q[1] - fw);
            if (o.Off != null) for (int k = o.Off.Via.Length - 1; k >= 0; k--) way.Add(o.Off.Via[k]); else if (Far(FRONT) < Far(MID)) way.Add(FRONT); way.Add(MID); if (o.At != null) way.AddRange(o.At.Via); else way.Add(FRONT);      // without a place it goes to the door
            for (int k = 0; k < way.Count; k++) { int again = way.LastIndexOf(way[k]); if (again > k) way.RemoveRange(k + 1, again - k); } way.Add(new[] { u, w }); o.Way.Clear(); o.Way.AddRange(way);
        }

        // a free place to sleep
        Spot Pillow(One o) { foreach (var s in Spots) if (s.Sleeps && s != o.At && Free(s, o)) return s; return null; }
        // nobody else is there or on the way; one bed holds one who sleeps or those who sit
        bool Free(Spot s, One o) => !List.Exists(x => x != o && (Meet(x.At, s) || Meet(x.Off, s))); static bool Meet(Spot a, Spot b) => a != null && (a == b || a.Place != "" && a.Place == b.Place && (a.Sleeps || b.Sleeps));

        // the cat breathes; stroked, it raises its head and looks round
        void Doze(double dt)
        {
            var c = Cat; if (c == null) return; c.Breath += dt * (1.5 + .5 * c.Awake); c.Up = Math.Max(0, c.Up - dt);
            if (c.Bird)
            {
                double since = WAKES - c.Up; c.Awake += ((Night && c.Up <= 0 ? 0 : 1) - c.Awake) * Math.Min(1, dt * 2.4); c.Wings += ((c.Up > 0 && since < 1.5 ? 1 : 0) - c.Wings) * Math.Min(1, dt * 11); c.Flap = Math.Sin(since * 21);
                double turn = c.Up > 0 ? .10 * Math.Sin(clock * 3) : c.Awake < .3 ? 0 : .55 * Math.Sin(Math.Floor(clock / 2.3) * 2.4); c.Look += (turn - c.Look) * Math.Min(1, dt * 7); c.Does = c.Up > 0 && since > .9 ? "говорит «Привет!»" : c.Awake < .5 ? "дремлет на жёрдочке" : PREENS; return;
            }
            bool hand = c.Rug && List.Exists(x => x.Settled && x.At.Place == "rug"); if (hand && Math.Floor(clock / 9) % 2 == 0 || Plays1) c.Up = Math.Max(c.Up, .2);
            c.Awake += ((c.Up > 0 ? 1 : 0) - c.Awake) * Math.Min(1, dt * 3.2); c.Look = .55 * Math.Sin(clock * .7) * c.Awake; c.Does = c.Awake > .5 ? Plays1 ? "играет с клубком" : "мурлычет" : c.Lair != null ? c.Lair : c.Rug ? "спит на коврике" : P.Stars ? STARCAT : P.Mill ? SACKCAT : P.Tower ? "спит на бочке" : P.Bakes ? BREADCAT : P.Weaves ? WOOLCATS : P.Horses ? BARNCAT : P.Irons ? IRONCATS : P.Tills ? SAFECAT : P.Stores ? STORECAT : P.Boards ? SAWCAT : P.Carves ? WOODCAT : P.Tap ? HEARTHSIDE : "спит на печи";
        }

        static void Face(One o, double to, double dt) { double off = Stroll.Wrap(to - o.Rot); o.Rot = Stroll.Wrap(o.Rot + Math.Max(-TURN * dt, Math.Min(TURN * dt, off))); }
        // it turns to what it does and takes its seat there
        void Sit(One o, double dt)
        {
            var s = o.At; Face(o, s.Rot, dt); if (Math.Abs(Stroll.Wrap(s.Rot - o.Rot)) > .5) return; o.Sank = Math.Min(1, o.Sank + dt * 3); Part(o, s); o.Does = s.Does; o.Settled = o.Sank >= 1;
        }
        // how far it is on the way from the floor before the place to the place itself, and back
        void Part(One o, Spot s) { double k = Math.Max(0, o.Sank); k = k * k * (3 - 2 * k); o.U = s.FromU + (s.U - s.FromU) * k; o.W = s.FromW + (s.W - s.FromW) * k; double from = P.Tower ? o.Foot = s.Base : P.Plays ? Rooms.Deckat(s.FromU, s.FromW) : 0; o.Lift = from + (s.Seat - from) * k; o.Tilt = s.Stance == Figure.Stance.Lie ? s.Leans * k : 0; o.Stance = o.Sank >= .5 ? s.Stance : Figure.Stance.Stand; o.Hands = o.Sank >= .5 ? s.Hands : Figure.Hands.Down; }
        static void Rise(One o) { if (o.At != null && o.Sank > 0) o.Off = o.At; else if (o.Off == null) o.Sank = 0; o.At = null; o.Settled = false; }

        // another free place in the room; those who are at the table together talk with one another (Hands)
        void Choose(One o)
        {
            var free = new List<Spot>(); foreach (var s in Spots) if (s != o.At && !s.Sleeps && (o.Child ? s.Child : s.Grown && !(Night && s.Place == "bed" && List.Exists(x => x.Child))) && Free(s, o)) free.Add(s); var pillow = o.Child && Night ? Pillow(o) : null; if (free.Count == 0 && pillow == null) return;
            if (P.Show) { if (Visit(o, free) is Spot next) { Rise(o); o.At = next; Lead(o, next.FromU, next.FromW); o.Does = Keeps(o) ? "обходит витрины" : "идёт к витрине"; } return; }
            if (P.Tap) { if (Table(o, free) is Spot by) { Rise(o); o.At = by; Lead(o, by.FromU, by.FromW); o.Does = Hosts(o) ? "разносит угощение" : by.Place == "board" ? "идёт к столу" : "проходит в зал"; } return; }
            if (P.Rule) { if (Call(o, free) is Spot to1) { Rise(o); o.At = to1; Lead(o, to1.FromU, to1.FromW); o.Does = to1.Place == "ask" ? "идёт со своей просьбой" : "проходит в зал"; } return; }
            if (P.Plays) { if (Part2(o, free) is Spot next1) { Rise(o); o.At = next1; Lead(o, next1.FromU, next1.FromW); o.Does = Acts(o) ? "идёт на сцену" : "проходит в зал"; } return; }
            if (P.Horses) { if (Barnshift(o, free) is Spot stall && stall != o.At) { Rise(o); o.At = stall; Lead(o, stall.FromU, stall.FromW); o.Does = Barnwalk(o, stall); } return; }
            if (P.Tills) { if (Bankshift(o, free) is Spot till && till != o.At) { Rise(o); o.At = till; Lead(o, till.FromU, till.FromW); o.Does = Bankwalk(o, till); } return; }
            if (P.Stores) { if (Depotshift(o, free) is Spot store && store != o.At) { Rise(o); o.At = store; Lead(o, store.FromU, store.FromW); o.Does = Depotwalk(o, store); } return; }
            if (P.Boards) { if (Sawshift(o, free) is Spot saw && saw != o.At) { Rise(o); o.At = saw; Lead(o, saw.FromU, saw.FromW); o.Does = Sawwalk(o, saw); } return; }
            if (P.Irons) { if (Ironshift(o, free) is Spot forge && forge != o.At) { Rise(o); o.At = forge; Lead(o, forge.FromU, forge.FromW); o.Does = Ironwalk(o, forge); } return; }
            if (P.Carves) { if (Joinshift(o, free) is Spot post && post != o.At) { Rise(o); o.At = post; Lead(o, post.FromU, post.FromW); o.Does = Joinwalk(o, post); } return; }
            if (P.Weaves) { if (Loomshift(o, free) is Spot work && work != o.At) { Rise(o); o.At = work; Lead(o, work.FromU, work.FromW); o.Does = o.Child ? "бежит к моткам пряжи" : o.Buyer ? work.Place == "rack" ? "идёт к полке с половиками" : "заходит в ткацкую" : Web.By == o ? Web.Now == Webs.Back ? "возвращается к станку" : "несёт половик на полку" : work.Place == "loom" ? "идёт к станку" : "идёт к прялке"; } return; }
            if (P.Bakes) { if (Shift(o, free) is Spot task && task != o.At) { Rise(o); o.At = task; Lead(o, task.FromU, task.FromW); o.Does = o.Child ? "бегает по пекарне" : o.Buyer ? task.Place == "rack" ? "идёт к полке с хлебом" : Bakes.On(Lies.Held) > 0 ? "идёт платить" : "заходит за хлебом" : Bakes.By == o ? Bakes.Now == Batch.Back ? "возвращается к столу" : "несёт хлеб на полку" : "хлопочет в пекарне"; } return; }
            if (P.Tower) { if ((P.Stars ? Watch(o, free) : P.Mill ? Errand(o, free) : Station(o, free)) is Spot post) { Rise(o); o.At = post; Lead(o, post.FromU, post.FromW); o.Does = o.Way.Exists(q => q[2] > .05 && q[2] < (P.Stars ? Rooms.SKYUP : P.Mill ? Rooms.MILLUP : Rooms.LIGHTUP) - .05) ? post.Base > o.Lift ? "поднимается по лестнице" : "спускается по лестнице" : P.Stars ? o.Child ? "бегает по обсерватории" : "хлопочет в обсерватории" : P.Mill ? o.Child ? "бегает по мельнице" : "хлопочет на мельнице" : o.Child ? "бегает по маяку" : "хлопочет на маяке"; } return; }
            if (P.Class) { if (Seat(o, free) is Spot at) { Rise(o); o.At = at; Lead(o, at.FromU, at.FromW); o.Does = "идёт по классу"; } return; }
            if (Gazing(o)) { o.Stays = 5; return; } if (Gathers && o.At != null && (o.At.Place == "tea" || o.At.Place == TREATED)) { o.Stays = 5; return; } if (Gazers(o, free) is List<Spot> looks) free = looks; else if (Treats(free) is List<Spot> served) free = served; else if (o.Child) { var own = free.FindAll(s => !s.Grown); if (own.Count > 0 && rnd.NextDouble() < .7) free = own; } else if (Evenings) { var table = free.FindAll(s => s.Place == "tea"); if (table.Count > 0 && rnd.NextDouble() < .8) free = table; } var to = pillow ?? free[rnd.Next(free.Count)]; Rise(o); o.At = to; Lead(o, to.FromU, to.FromW); o.Does = pillow != null ? "идёт спать" : o.Child ? "бегает по дому" : "хлопочет по дому";
        }

        // the way through the room: to the aisle, along it, and to the place; from and to the door between the table and the chest
        void Lead(One o, double u, double w)
        {
            if (P.Round) { Rounds(o, u, w); return; } if (P.Show) { Aisles(o, u, w); return; } if (P.Tap) { Byways(o, u, w); return; } if (P.Rule) { Around(o, u, w); return; } if (P.Plays) { Backstage(o, u, w); return; } if (P.Bakes) { Floury(o, u, w); return; } if (P.Weaves) { Loomway(o, u, w); return; } if (P.Carves) { Joinway(o, u, w); return; } if (P.Horses) { Barnway(o, u, w); return; } if (P.Irons) { Ironway(o, u, w); return; } if (P.Boards) { Sawway(o, u, w); return; } if (P.Stores) { Depotway(o, u, w); return; } if (P.Tills) { Bankway(o, u, w); return; } if (P.Stars) { Heavenwards(o, u, w, o.At != null ? o.At.Base : 0); return; } if (P.Mill) { Treads(o, u, w, o.At != null ? o.At.Base : 0); return; } if (P.Tower) { Climbs(o, u, w, o.At != null ? o.At.Base : 0); return; } if (P.Class) { double cu = o.Off != null ? o.Off.FromU : o.U, cw = o.Off != null ? o.Off.FromW : o.W; o.Way.Clear(); if (Math.Abs(cw) > .02) o.Way.Add(new[] { cu, 0.0 }); o.Way.Add(new[] { u, 0.0 }); if (Math.Abs(w) > .02) o.Way.Add(new[] { u, w }); return; }
            double Lane(double x) => P.Small ? x : Math.Abs(x - inU) > 1e-6 && Math.Abs(x - farU) < Math.Abs(x - passU) ? farU : passU;      // on which side of the table
            double fu = o.Off != null ? o.Off.FromU : o.U, fw = o.Off != null ? o.Off.FromW : o.W; o.Way.Clear(); bool door = fw > Aisle + .06, there = w > Aisle + .06; if (door) { double at = Lane(fu); if (Math.Abs(at - fu) > 1e-6) o.Way.Add(new[] { at, fw }); o.Way.Add(new[] { at, Aisle }); } else if (fw < Aisle - .02) o.Way.Add(new[] { fu, Aisle });
            if (there) { double by = Lane(u); o.Way.Add(new[] { by, Aisle }); o.Way.Add(new[] { by, w }); } else o.Way.Add(new[] { u, Aisle }); o.Way.Add(new[] { u, w });
        }

        // what the card says of them
        public string Words()
        {
            if (P.Class) return Register(); if (P.Show) return Catalogue(); if (P.Tap) return Reckoning(); if (P.Rule) return Minutes(); if (P.Plays) return Announce(); var by = new List<string>(); foreach (var o in List) by.Add((o.Child ? Doings.NameOf(o.H) : Folk.Name(o.K)) + " " + o.Does); if (Cat != null && !((P.Tower || P.Bakes || P.Weaves || P.Carves || P.Horses || P.Irons || P.Boards || P.Stores || P.Tills) && List.Count > 2)) by.Add(Cat.Name + " " + Cat.Does); return string.Join(", ", by);
        }
    }
}
