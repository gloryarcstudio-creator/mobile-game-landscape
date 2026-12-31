// Step U1198 (Core/Joinroom): who works in the joiner's house that is looked into. One planes a board, saws the seat off it, cuts the back out of the rest and puts the chair together on the round stand; another turns the legs on the
// lathe and drops them into their tub. A child paints the chair while the stand goes round, another sprinkles shavings over the cat, and by day somebody comes for a finished one. Whoever is alone does it all by turns.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class HouseLife
    {
        public enum Joinsteps { Plane, Saw, Cut, Ready, Bring, Join, Paint, Lift, Set }
        public sealed class Joinwork
        {
            public Joinsteps Now = Joinsteps.Plane; public double T; public int Strokes, Saws, Taps, Made; internal double Was; internal One By; internal bool Lone;      // Lone: the only one there has gone to the lathe, for legs are wanting
            // the board on the bench and the seat with its back that is made of it; Rest: how much of the board is left beside the seat, Backs: how far the back is cut out
            public double Board = 1, Rest = 1, Backs; public Woven Seat = new Woven { At = Rests.Loom }, Top;      // Top: the seat of the chair that is being put together
            // the chair on the stand: how long it has been put together (-1: nothing there), how many of its parts are painted, in which colour, how far the stand has gone round; From: from where in the tub each leg came
            public double Built = -1, Coat, Round; public int Stain; public readonly int[] From = { -1, -1, -1, -1 }; public bool Paints; public readonly double[] Tip = new double[3], Brush = new double[3];
            // the lathe: how much of the leg is turned, how its stock is put in, the wheel; the leg on its way into the tub; which places in the tub are taken
            public double Leg = .35, Stock = 1, Spun, Speed, Tread, Flown = 1; public int Flies = -1, Turned; public bool Spins, Sands; public double Rests1; public readonly bool[] Tub = new bool[Rooms.TUBBED]; public int Legs { get { int n = 0; foreach (bool b in Tub) if (b) n++; return n; } }
            public readonly List<Woven> Chairs = new List<Woven>(); public Woven Pot = new Woven { At = Rests.Basket }; public double Strewn; public bool Strews;
            public int On(Rests at) => Chairs.FindAll(b => b.At == at).Count; public bool Whole => Built >= JOINED; public bool Painted => Whole && Coat >= COATS;
            // how far along the bench the plane is, and whether it cuts; how far the saw is drawn back
            public double PlaneX { get { double t = T % STROKE; return t < .75 ? -.070 + .140 * Smooth(t / .75) : .070 - .140 * Smooth((t - .75) / (STROKE - .75)); } } public bool Cuts => Now == Joinsteps.Plane && T % STROKE < .75;
            public double SawZ => .5 - .5 * Math.Cos(T * Math.PI * 2 / SAWS); static double Smooth(double t) { t = Math.Max(0, Math.Min(1, t)); return t * t * (3 - 2 * t); }
        }
        public Joinwork Make { get; private set; }
        public const double STROKE = 1.3, SAWS = .62, JOINED = 9.0, COATS = 11, COATTIME = 1.7, LEGTIME = 6.4; const int PLANED = 6; const string WOODCAT = "спит в корзине со стружкой"; const double CHAIRHOLD = .128, CHAIRHIGH = .078;
        // when the mallet falls: on the seat, on the back
        public static readonly double[] BLOWS = { 4.95, 5.35, 5.75, 6.15, 7.75, 8.15 };

        void Joinery1(out double doorU, out double doorW)
        {
            doorU = double.IsNaN(P.Door) ? -.25 : P.Door; doorW = P.B - .07; Aisle = 0; double half = Math.PI / 2, x = Rooms.STANDAT[0], z = Rooms.STANDAT[1];
            void Add(string does, double u, double w, double rot, string place, Figure.Hands h, Figure.Stance st = Figure.Stance.Stand, bool child = false, bool grown = true, double beat = 7, double step = 0) => Spots.Add(new Spot { Does = does, U = u, W = w, Rot = rot, Stance = st, Hands = h, Seat = step > 0 ? Rooms.STEPUP : 0, FromU = u - step, FromW = w, Place = place, Child = child, Grown = grown, Beat = beat });
            Add("строгает доску", Rooms.BENCHAT[0] + .142, Rooms.BENCHAT[1], -half, "bench", Figure.Hands.Work, beat: 5); Add("вытачивает ножку", Rooms.LATHEAT[0] - .132, Rooms.LATHEAT[1], half, "lathe", Figure.Hands.Work); Add("собирает стул", x, z - .155, 0, "stand", Figure.Hands.Work); Add("ставит стул на помост", 0, Rooms.SHOWW + .163, Math.PI, "show", Figure.Hands.Down);
            Add("смотрит, как мастерят", -.310, .150, half, "watch", Figure.Hands.Down); Add("красит стул", x - .160, z + .012, half + .05, "paint", Figure.Hands.Hold, child: true, grown: false, step: .062); Add("подсыпает стружку коту", Rooms.SHAVINGCAT[0] - .118, Rooms.SHAVINGCAT[2] - .030, half - .25, "cat", Figure.Hands.Hold, child: true, grown: false);
            var c = Make = new Joinwork(); for (int k = 0; k < 6; k++) c.Tub[k] = true; for (int k = 0; k < 3; k++) c.Chairs.Add(new Woven { Dye = (k + 1) % Herds.STAINS.Length, At = Rests.Shelf, Slot = k }); c.Stain = 0; Joinlays(0);
        }

        string Joinpost(One o)
        {
            var c = Make; var other = List.Find(x => x != o && !x.Child && !x.Buyer && !x.Leaves); bool joins; if (c.By == o) joins = true; else if (c.By != null) joins = false; else if (other == null) joins = true;
            else { string there = (other.At ?? other.Off)?.Place, here = (o.At ?? o.Off)?.Place; joins = there == "lathe" || there != "bench" && there != "stand" && there != "show" && (here == "bench" || here != "lathe" && List.IndexOf(o) < List.IndexOf(other)); }
            if (!joins) return "lathe"; if (other != null) c.Lone = false; return c.Now <= Joinsteps.Ready ? c.Lone ? "lathe" : "bench" : c.Now == Joinsteps.Set ? "show" : "stand";
        }
        bool Atshow(One but) => List.Exists(x => x != but && (x.At ?? x.Off)?.Place == "show");
        bool Painter => List.Exists(x => x.Child && !x.Leaves && (x.At ?? x.Off)?.Place == "paint");
        Spot Joinshift(One o, List<Spot> free)
        {
            if (o.Child) { var w = free.Find(s => s.Place == "paint"); return w != null && (o.At == null || o.At.Place != "cat") ? w : o.At != null ? null : free.Find(s => s.Place == "cat"); } if (!o.Buyer) { string post = Joinpost(o); return free.Find(s => s.Place == post); }
            return o.At == null || o.At.Place != "watch" ? free.Find(s => s.Place == "watch") : Make.Now != Joinsteps.Lift && Make.Now != Joinsteps.Set && Make.On(Rests.Shelf) >= 2 ? free.Find(s => s.Place == "show") : null;
        }
        // the way: whoever goes to the cat passes before the stand, all others behind it
        void Joinway(One o, double u, double w)
        {
            double fu = o.U, fw = o.W; o.Way.Clear(); bool Front(double a, double b) => a > .10 && b > .16; bool Left(double a) => a < -.15; double[] mid = { -.150, .050 }, behind = { .080, -.055 }, before = { -.110, .312 }, right = { .215, .312 };
            if (Front(fu, fw) != Front(u, w)) { if (Front(fu, fw)) { o.Way.Add(right); o.Way.Add(before); } else { o.Way.Add(before); o.Way.Add(right); } } else if (Left(fu) != Left(u) && !o.Child) { bool Far(double a) => a > .20; if (Far(fu)) o.Way.Add(behind); if (fw > .12 || w > .12 && Left(u) || Far(fu) || Far(u)) o.Way.Add(mid); if (Far(u)) o.Way.Add(behind); } o.Way.Add(new[] { u, w });
        }

        string Joinwalk(One o, Spot to)
        {
            var c = Make; if (o.Child) return to.Place == "paint" ? "бежит к баночке с краской" : "бежит к коту"; if (o.Buyer) return to.Place == "show" ? "идёт к готовым стульям" : "заходит в столярную"; if (to.Place == "lathe") return "идёт к токарному станку"; if (to.Place == "show") return "несёт готовый стул";
            return to.Place == "stand" ? c.Now == Joinsteps.Bring ? "несёт сиденье к кругу" : c.Now == Joinsteps.Lift ? "идёт за готовым стулом" : "идёт к кругу" : "идёт к верстаку";
        }

        // what goes on by itself; whoever was called away leaves nothing in the air: the seat goes back to the bench, the chair is put together, a carried one stands on the stage
        void Joinrun(double dt)
        {
            var c = Make; c.Was = c.T; c.Spins = c.Sands = c.Paints = c.Strews = false; bool at = List.Exists(o => o.Settled && o == c.By && o.At.Place == "stand");
            if (c.By != null && (c.By.Leaves || !List.Contains(c.By))) { c.By = null; var r = c.Chairs.Find(b => b.At == Rests.Arms); if (r != null) Lay(r, Rests.Shelf, Math.Max(0, Freeslot(c.Chairs, Rests.Shelf, Rooms.SHOWN)), .8); if (c.Now == Joinsteps.Bring && c.Seat != null) Lay(c.Seat, Rests.Loom, 0, .8); Benchwards(); }
            if (c.Built >= 0 && !c.Whole && !(at && c.Now == Joinsteps.Join)) Joining(dt * 2.5);
            c.Chairs.RemoveAll(b => b.At == Rests.Sold && !List.Contains(b.Whose)); c.Board = Math.Min(1, c.Board + dt * 1.6); c.Stock = Math.Min(1, c.Stock + dt * 1.8); if (c.Flies >= 0 && (c.Flown = Math.Min(1, c.Flown + dt / .8)) >= 1) { c.Tub[c.Flies] = true; c.Flies = -1; }
        }
        // the joiner goes back to the bench; if the seat for the next chair lies there, all is ready, else a new board is planed
        void Benchwards() { var c = Make; c.By = null; c.T = c.Was = 0; if (c.Seat != null && c.Backs >= 1) { c.Now = Joinsteps.Ready; return; } c.Now = Joinsteps.Plane; if (c.Seat == null) { c.Seat = new Woven { At = Rests.Loom }; c.Board = c.Backs = 0; c.Rest = 1; } }
        void Joining(double dt)
        {
            var c = Make; double was = c.Built; c.Built = Math.Min(JOINED, c.Built + dt); for (int k = 0; k < 4; k++) if (c.From[k] < 0 && c.Built >= Legstart(k)) { int q = Array.LastIndexOf(c.Tub, true); if (q < 0) { c.Built = was; return; } c.Tub[q] = false; c.From[k] = q; } foreach (double t in BLOWS) if (was < t && c.Built >= t) c.Taps++; if (c.Whole && was < JOINED) { c.Top = null; c.Made++; }
        }
        static double Legstart(int k) => k < 4 ? .70 + .58 * k : 3.1;
        static double Between(double t, double a, double b) { t = Math.Max(0, Math.Min(1, (t - a) / (b - a))); return t * t * (3 - 2 * t); }
        // of the chair that is put together: where the foot of each leg is (seen from the middle of the stand's top, the sticks between them come fifth), how high the seat is, how far the back is raised
        public static double Legsway(double built, int k) => Between(built, Legstart(k), Legstart(k) + .8); public static double Seathigh(double built) => Rooms.SEATY + .040 * (1 - Between(built, 4.1, 4.7)); public static double Backup(double built) => Between(built, 6.5, 7.4);
        public static double Blow(double built) { double up = 1; foreach (double t in BLOWS) up = Math.Min(up, Math.Abs(built - t) / .20); return up; }

        void Jointoil(One o, double dt)
        {
            var c = Make; if (!o.Settled) return; string place = o.At.Place; o.Stays = 9; if (o.Buyer) { Joinshop(o, dt, place); return; } bool Past(double t) => c.Was < t && c.T >= t;
            if (o.Child)
            {
                if (place == "cat") { c.Strews = true; c.Strewn += dt; o.Does = c.Strewn % 5 < 1.6 ? "набирает горсть стружки" : "подсыпает стружку коту"; }
                else if (c.Whole && !c.Painted) { if (c.Now == Joinsteps.Paint) { c.Paints = false; Benchwards(); } Coats(o, dt); } else o.Does = c.Painted ? "любуется новым стулом" : "ждёт, когда соберут стул"; return;
            }
            if (Joinpost(o) != place) { Choose(o); return; }
            if (place == "lathe") { Turns1(o, dt); return; }
            if (place == "show")
            {
                c.T += dt; o.Does = "ставит стул на помост"; if (Past(.12)) { var r = c.Chairs.Find(b => b.At == Rests.Arms); if (r != null) { Lay(r, Rests.Shelf, Math.Max(0, Freeslot(c.Chairs, Rests.Shelf, Rooms.SHOWN)), .9); c.Chairs.Remove(r); c.Chairs.Add(r); } } if (c.T < 1.3) return; Benchwards(); Choose(o); return;
            }
            if (place == "bench")
            {
                c.T += dt; switch (c.Now)
                {
                    case Joinsteps.Plane: o.Does = "строгает доску"; if (Math.Floor(c.T / STROKE) > Math.Floor(c.Was / STROKE) || c.Was <= 0) c.Strokes++; if (c.T >= PLANED * STROKE) { c.Now = Joinsteps.Saw; c.T = 0; } break;
                    case Joinsteps.Saw: o.Does = "отпиливает сиденье"; if (Math.Floor(c.T / SAWS) > Math.Floor(c.Was / SAWS) || c.Was <= 0) c.Saws++; if (c.T >= 5 * SAWS) { c.Now = Joinsteps.Cut; c.T = 0; } break;
                    case Joinsteps.Cut: o.Does = "вырезает спинку"; if (Math.Floor(c.T / .42) > Math.Floor(c.Was / .42)) c.Taps++; c.Backs = Math.Min(1, c.T / 2.94); c.Rest = 1 - c.Backs; if (c.T >= 2.94) { c.Backs = 1; c.Rest = 0; c.Now = Joinsteps.Ready; c.T = 0; } break;
                    default: o.Does = "точит рубанок"; Decide(o); break;
                }
                return;
            }
            if (c.Now == Joinsteps.Bring) { c.Now = Joinsteps.Join; c.T = 0; c.Built = 0; c.Coat = 0; c.Round = 0; for (int k = 0; k < 4; k++) c.From[k] = -1; c.Top = c.Seat; c.Seat = null; Lay(c.Top, Rests.Hand, 0, .6); }
            if (c.Now == Joinsteps.Join)
            {
                o.Does = "собирает стул"; Joining(dt); if (!c.Whole) return; if (Painter) { Benchwards(); Choose(o); } else { c.Now = Joinsteps.Paint; c.T = 0; }
            }
            else if (c.Now == Joinsteps.Paint) { if (!c.Painted) { Coats(o, dt); return; } if (Freeslot(c.Chairs, Rests.Shelf, Rooms.SHOWN) >= 0 && !Atshow(o)) { c.Now = Joinsteps.Lift; c.T = c.Was = 0; } else { o.Does = "любуется новым стулом"; c.T += dt; if (c.T > 3) { Benchwards(); Choose(o); } } }
            else if (c.Now == Joinsteps.Lift)
            {
                o.Does = "поднимает готовый стул"; c.T += dt; if (Past(.25) && c.Painted) { var r = new Woven { Dye = c.Stain, U = Rooms.STANDAT[0], Y = Rooms.STANDY, W = Rooms.STANDAT[1], Rot = Stroll.Wrap(c.Round) }; Lay(r, Rests.Arms, 0, .8); c.Chairs.Add(r); c.Built = -1; c.Coat = 0; c.Round = 0; c.Stain = Ordered > 0 ? Ordered - 1 : (c.Stain + 1) % Herds.STAINS.Length; } if (c.T < 1.15) return; if (c.On(Rests.Arms) == 0) { Benchwards(); Choose(o); return; } c.Now = Joinsteps.Set; c.T = c.Was = 0; Choose(o);
            }
        }
        // the seat and the back lie ready on the bench: is the stand free, is there a chair to be taken away or painted, are there legs?
        void Decide(One o)
        {
            var c = Make; bool alone = !List.Exists(x => x != o && !x.Child && !x.Buyer && !x.Leaves); if (c.Painted && Freeslot(c.Chairs, Rests.Shelf, Rooms.SHOWN) >= 0 && !Atshow(o)) c.Now = Joinsteps.Lift; else if (c.Whole && !c.Painted && !Painter) c.Now = Joinsteps.Paint; else if (c.Built < 0 && c.Legs >= 4) { c.Now = Joinsteps.Bring; Lay(c.Seat, Rests.Arms, 0, .7); }
            else { if (alone && c.Built < 0 && c.Legs < 4) { c.Lone = true; Choose(o); } return; } c.By = o; c.T = c.Was = 0; Choose(o);
        }
        // the lathe: the wheel is trodden, the gouge goes along the leg; a done one drops into the tub and a new stick is put in; if the tub is full the last one is rubbed smooth
        void Turns1(One o, double dt)
        {
            var c = Make; if (c.Rests1 > 0) { c.Rests1 -= dt; o.Does = "берёт новую заготовку"; if (c.Rests1 <= 0) { c.Leg = 0; if (c.Lone && c.Legs + (c.Flies >= 0 ? 1 : 0) >= 4) { c.Lone = false; Choose(o); } } return; }
            c.Spins = true; if (c.Leg < 1) { o.Does = "вытачивает ножку"; c.Leg = Math.Min(1, c.Leg + dt / LEGTIME); return; } int slot = c.Flies >= 0 ? -1 : Array.IndexOf(c.Tub, false); if (slot < 0) { o.Does = "шлифует ножку"; c.Sands = true; return; } c.Flies = slot; c.Flown = 0; c.Turned++; c.Rests1 = 1.5; c.Stock = -.9; c.Spins = false;
        }
        // the paint: legs, sticks, seat, posts, the boards of the back, at the end a flower; the stand goes round before the brush
        void Coats(One o, double dt) { var c = Make; c.Paints = true; o.Does = c.Coat >= COATS - 1 ? "рисует цветок на спинке" : "красит стул"; c.Coat = Math.Min(COATS, c.Coat + dt / COATTIME); if (c.Coat < 6) c.Round += dt * .42; else c.Round += Stroll.Wrap(o.Rot + .35 * Math.Sin(c.Coat * 1.6) - c.Round) * Math.Min(1, dt * 1.8); }

        // whoever comes for a chair: looks on for a while, takes one, goes home with it
        void Joinshop(One o, double dt, string place)
        {
            var c = Make; o.Asks += dt; if (place == "watch") { o.Does = "смотрит, как мастерят"; if (o.Asks > 8 && !Atshow(o) && Joinshift(o, Spots) != null) { o.Asks = 0; Choose(o); } return; }
            var held = c.Chairs.Find(b => b.At == Rests.Sold && b.Whose == o); o.Does = "выбирает стул"; if (held == null && o.Asks > 1.6 && c.Chairs.Find(b => b.At == Rests.Shelf) is Woven r) { Lay(r, Rests.Sold, 0, .9); r.Whose = o; } if (o.Asks > 3.2) o.Gone = true;
        }

        // how high the brush is at each part of the chair
        static readonly double[] COATED = { .060, .060, .060, .060, .062, .128, .190, .168, .200, .232, .234 };
        // where everything is just now: the seat on its way, the chairs, the pot and the brush, the wheel
        void Joinlays(double dt)
        {
            var c = Make; double top = Rooms.STANDY; double[] Before(One o, double high) => o == null ? null : new[] { o.U + CHAIRHOLD * Math.Sin(o.Rot), o.Lift + high, o.W + CHAIRHOLD * Math.Cos(o.Rot) };
            c.Speed += ((c.Spins ? 15 : 0) - c.Speed) * Math.Min(1, dt * 2.4); c.Spun = (c.Spun + c.Speed * dt) % (Math.PI * 2000); c.Tread = (c.Tread + c.Speed * .36 * dt) % (Math.PI * 2000);
            if (c.Seat != null) { var b = c.Seat; if (b.At == Rests.Loom) Travel(b, Rooms.Benchspot(.0560, Rooms.BENCHY + Rooms.SEATHICK, .0080), -Math.PI / 2, dt); else Travel(b, Before(c.By, .200), c.By == null ? b.Rot : c.By.Rot, dt); } if (c.Top != null) Travel(c.Top, new[] { Rooms.STANDAT[0], top + Seathigh(c.Built), Rooms.STANDAT[1] }, c.Round, dt);
            foreach (var r in c.Chairs) { var o = r.At == Rests.Arms ? c.By : r.At == Rests.Sold ? r.Whose : null; Travel(r, r.At == Rests.Shelf ? Rooms.Showslot(r.Slot) : Before(o, CHAIRHIGH), o == null ? 0 : Stroll.Wrap(o.Rot + Math.PI), dt); }
            // the brush comes from whoever paints towards the chair; the pot hangs in the other hand
            var by = c.Paints ? List.Find(x => x.Settled && (x.At.Place == "paint" && x.Child || x.At.Place == "stand" && c.By == x)) : null; if (by == null) { if (c.Pot.At != Rests.Basket) Lay(c.Pot, Rests.Basket, 0, .5); Travel(c.Pot, Rooms.POTREST, 0, dt); c.Pot.Dye = c.Stain; return; }
            int part = Math.Min((int)c.Coat, COATED.Length - 1); double far = part == 5 ? .020 : .050, y = top + COATED[part] + (part is 5 ? 0 : .018 * Math.Sin(clock * 5)), sway = .022 * Math.Sin(clock * 3.1), sn = Math.Sin(by.Rot), cs = Math.Cos(by.Rot); double k1 = dt <= 0 ? 1 : Math.Min(1, dt * 7);
            double[] tip = { Rooms.STANDAT[0] - far * sn + sway * cs, y, Rooms.STANDAT[1] - far * cs - sway * sn }, hand = { tip[0] - .050 * sn, y + .012, tip[2] - .050 * cs }; if (c.Tip[1] <= 0) { tip.CopyTo(c.Tip, 0); hand.CopyTo(c.Brush, 0); } for (int q = 0; q < 3; q++) { c.Tip[q] += (tip[q] - c.Tip[q]) * k1; c.Brush[q] += (hand[q] - c.Brush[q]) * k1; }
            if (c.Pot.At != Rests.Hand) Lay(c.Pot, Rests.Hand, 0, .5); double big = by.Child ? .6 : 1; double[] hold = { by.U + big * (.105 * cs + .085 * sn), by.Lift + big * .190 - .040, by.W + big * (.085 * cs - .105 * sn) }; Travel(c.Pot, hold, by.Rot, dt);
        }
        // on its way from where it was laid to where it belongs, in an arc; then it stays with that place
        static void Travel(Woven b, double[] to, double turn, double dt)
        {
            if (to == null) to = new[] { b.U, b.Y, b.W }; b.Near = Math.Min(1, b.Near + dt / b.Takes); double n = b.Near * b.Near * (3 - 2 * b.Near), arc = .045 * Math.Sin(Math.PI * n); bool there = b.Near >= 1; b.U = there ? to[0] : b.Fu + (to[0] - b.Fu) * n; b.Y = there ? to[1] : b.Fy + (to[1] - b.Fy) * n + arc; b.W = there ? to[2] : b.Fw + (to[2] - b.Fw) * n; b.Rot = there ? b.Rot + Stroll.Wrap(turn - b.Rot) * Math.Min(1, dt <= 0 ? 1 : dt * 9) : b.Rot + Stroll.Wrap(turn - b.Rot) * Math.Min(1, dt * 6);
        }

        // where the mallet's grip is: it falls on the corners of the seat, then on both ends of the back
        public static double[] Malletspot(double built)
        {
            int k = 0; while (k < BLOWS.Length - 1 && built > BLOWS[k] + .2) k++; double up = Blow(built), x = Rooms.STANDAT[0], z = Rooms.STANDAT[1]; bool back = k > 3; double e = k % 2 == 0 ? -1 : 1; return new[] { x + e * (back ? .040 : .034), Rooms.STANDY + (back ? .270 : .150) + .012 + .050 * up, z + (back ? -.045 : k < 2 ? -.020 : .020) - .062 };
        }
        public static bool Hammers(double built) => built > 4.6 && built < 6.45 || built > 7.4 && built < 8.45;

        // the hands: at the plane, the saw, the chisel, round the seat and the chair, at the gouge, at brush and pot
        bool Joingrips(One o, out Grips.At right, out Grips.At left)
        {
            right = left = default; var c = Make; double cs = Math.Cos(o.Rot), sn = Math.Sin(o.Rot), big = o.Child ? .6 : 1; Grips.At Local(double[] p) { double du = p[0] - o.U, dw = p[2] - o.W; return new Grips.At((du * cs - dw * sn) / big, (p[1] - o.Lift) / big, (du * sn + dw * cs) / big); } Grips.At Near1(double[] p, int side) { var g = Within(Local(p), side); return g.Z < -.015 ? new Grips.At(g.X, g.Y, -.015) : g; }
            if (o.Child)
            {
                if (!o.Settled) return false; if (o.At.Place == "cat") { double t = c.Strewn % 5, down = t < 1.6 ? Math.Sin(Math.PI * t / 1.6) : 0, shake = t > 1.6 ? .012 * Math.Sin(c.Strewn * 13) : 0; right = new Grips.At(-.030 + shake, .235 - .085 * down, .150); left = new Grips.At(.030 + shake, .235 - .085 * down, .150); return true; }
                if (!c.Paints || c.Now == Joinsteps.Paint) return false; right = Near1(c.Brush, -1); left = Near1(new[] { c.Pot.U, c.Pot.Y + .040, c.Pot.W }, 1); return true;
            }
            var held = c.By == o ? c.Chairs.Find(b => b.At == Rests.Arms) : o.Buyer ? c.Chairs.Find(b => b.At == Rests.Sold && b.Whose == o) : null; if (held == null && c.By == o && o.Place == "show") held = c.Chairs.Find(b => b.At == Rests.Shelf && b.Near < .7); var top = c.By != o ? null : c.Seat != null && c.Seat.At == Rests.Arms ? c.Seat : c.Built < 4.5 ? c.Top : null; bool seat = top != null;
            if (held != null || seat)
            {
                double u = seat ? top.U : held.U, y = seat ? top.Y : held.Y + Rooms.SEATY, w = seat ? top.W : held.W; right = Near1(new[] { u - cs * .054, y - .004, w + sn * .054 }, -1); left = Near1(new[] { u + cs * .054, y - .004, w - sn * .054 }, 1); if (!seat || top.At == Rests.Arms) return true;
                for (int k = 0; k < 5; k++) { double t = Legsway(c.Built, k); if (t > 0 && t < 1) { double hand = Math.Sin(Math.PI * Math.Min(1, t * 1.4)); var to = Rooms.LEGTUB; var g = Near1(new[] { to[0] + (Rooms.STANDAT[0] - to[0]) * t, .150, to[1] + (Rooms.STANDAT[1] - to[1]) * t }, 1); left = new Grips.At(left.X + (g.X - left.X) * hand, left.Y + (g.Y - left.Y) * hand, left.Z + (g.Z - left.Z) * hand); left = Within(left, 1); } } return true;
            }
            if (!o.Settled) return false; if (o.At.Place == "lathe")
            {
                if (c.Rests1 > 0) { double t = c.Rests1 / 1.5; right = Near1(Rooms.Lathespot(.030, Rooms.LATHEY - .030 * Math.Sin(Math.PI * t), .040 + .030 * t), -1); left = Near1(Rooms.Lathespot(-.040, Rooms.LATHEY - .030 * Math.Sin(Math.PI * t), .040 + .030 * t), 1); return true; }
                var g = Gougespot(c); right = Near1(new[] { g[0] - .080, g[1] + .016, g[2] + .006 }, -1); left = Near1(new[] { g[0] - .034, g[1] + .004, g[2] - .010 }, 1); return true;
            }
            if (o.At.Place == "stand")
            {
                if (c.Now == Joinsteps.Paint) { if (!c.Paints) return false; right = Near1(c.Brush, -1); left = Near1(new[] { c.Pot.U, c.Pot.Y + .040, c.Pot.W }, 1); return true; } if (c.Now != Joinsteps.Join) return false;
                double lift = Backup(c.Built); if (Hammers(c.Built)) { right = Near1(Malletspot(c.Built), -1); left = Near1(new[] { Rooms.STANDAT[0] + .052, Rooms.STANDY + (c.Built < 7 ? Rooms.SEATY : .220), Rooms.STANDAT[1] - .010 }, 1); return true; }
                double y = Rooms.STANDY + Rooms.SEATY + .020 + .090 * lift; right = Near1(new[] { Rooms.STANDAT[0] - .046, y, Rooms.STANDAT[1] + .040 - .060 * lift }, -1); left = Near1(new[] { Rooms.STANDAT[0] + .046, y, Rooms.STANDAT[1] + .040 - .060 * lift }, 1); return true;
            }
            if (o.At.Place != "bench") return false; double b0 = Rooms.BENCHY + 2 * Rooms.SEATHICK;
            if (c.Now == Joinsteps.Plane) { double x = c.PlaneX, lift = c.Cuts ? 0 : .010 * Math.Sin(Math.PI * (c.T % STROKE - .75) / (STROKE - .75)); right = Near1(Rooms.Benchspot(x - .030, b0 + .042 + lift, .012), -1); left = Near1(Rooms.Benchspot(x + .030, b0 + .036 + lift, .012), 1); return true; }
            if (c.Now == Joinsteps.Saw) { var s = Sawspot(c); right = Near1(new[] { s[0], s[1], s[2] }, -1); left = Near1(Rooms.Benchspot(.060, b0 + .008, .030), 1); return true; }
            if (c.Now == Joinsteps.Cut) { var foot = Chiselspot(c); left = Near1(new[] { foot[0], foot[1] + .044, foot[2] }, 1); right = Near1(Cutmallet(c), -1); if (right.X > left.X) (right, left) = (left, right); right = Within(right, -1); left = Within(left, 1); return true; }
            { double a = c.T * 5; right = Near1(Rooms.Benchspot(-.060 + .014 * Math.Cos(a), b0 + .010, .020 + .012 * Math.Sin(a)), -1); left = Near1(Rooms.Benchspot(-.005, b0 + .012, .030), 1); } return true;
        }
        // where the saw's handle is; where the gouge touches the leg
        public static double[] Sawspot(Joinwork c) => Rooms.Benchspot(.0030, Rooms.BENCHY + .052 + .016 * c.SawZ - .012 * Math.Min(1, c.T / (5 * SAWS)), .058 + .052 * c.SawZ);
        public static double[] Gougespot(Joinwork c) { double t = c.Sands ? .5 + .42 * Math.Sin(c.Tread * .31) : c.Leg; return Rooms.Lathespot(-.0640 + Rooms.LEGLONG * t, Rooms.LATHEY + .002, .0085); }
        // where the mallet's grip and the chisel are while the back is cut out: the first, how far the mallet is raised
        public static double[] Cutmallet(Joinwork c) { var s = Chiselspot(c); return new[] { s[0] + .062, s[1] + .078 + .046 * Math.Abs(Math.Sin(Math.PI * c.T / .42)), s[2] }; }
        public static double[] Chiselspot(Joinwork c) => Rooms.Benchspot(-.040 + .012 * Math.Floor(c.T / .84) + .010, Rooms.BENCHY + 2 * Rooms.SEATHICK, .022);
    }
}
