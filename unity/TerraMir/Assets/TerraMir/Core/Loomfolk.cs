// Step U1197 (Core/Loomroom): who works in the weaver's house that is looked into. One throws the shuttle to and fro and beats the row home; when the runner is done it is rolled up and carried to the shelf, a ball of yarn is taken from the
// basket, and the next runner has its colour. Another spins at the wheel. A child winds balls from the swift, another rolls one over the floor, and by day somebody comes for a runner.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class HouseLife
    {
        public enum Webs { Weave, Roll, Carry, Put, Back, Wind }
        public enum Rests { Arms, Shelf, Sold, Hand, Basket, Loom }
        // a runner rolled up or a ball of yarn: its colour, where it lies, how large it is (0 … 1); Near: how much of the way there it has gone
        public sealed class Woven { public int Dye, Slot; public double Size = 1, U, Y, W, Rot, Up = 1; public Rests At; internal double Fu, Fy, Fw, Near = 1, Takes = 1, Asked; internal One Whose; }      // Whose: the customer who takes it along (step U1226: two of them may be here at a time)
        public sealed class Webwork
        {
            public Webs Now = Webs.Weave; public double T, Rows = 4, Beat, Boat = -1, Rolled; public int Dye, Passes, Made, Side = 1; internal double Was, Goal = 4; internal One By; internal int Next;      // Rows: how many of the runner are woven; Beat: how far the beater is swung; Boat: where the shuttle is, from one side (-1) to the other; Rolled: how far the runner is rolled up
            public readonly List<Woven> Rugs = new List<Woven>(), Balls = new List<Woven>();
            public double Spun, Speed, Drawn, Bobbin = .4, Changes; internal double Pull; public bool Spins; public readonly double[] Hand = new double[3];      // the wheel's angle, how far the thread is drawn out, how full the bobbin is, where the hand with the thread is
            public double Swung, Skein = .8, Wound, Renews; public int SkeinDye = 1; public Woven Held; public bool Winds; internal double Turns;      // the swift's angle, how much is left on it, how far the ball in the child's hands is wound
            public double ToyU = Rooms.ROLLFROM[0], ToyW = Rooms.ROLLFROM[1], ToyTurn, Toy; public bool Plays;
            public int On(Rests at) => Rugs.FindAll(b => b.At == at).Count + Balls.FindAll(b => b.At == at).Count;
            public double Fell => .12 - Rows * .019; public double BeaterZ => Fell - .060 * (1 - Beat);      // on the loom, in its own frame (Core/Distaff)
        }
        public Webwork Web { get; private set; }
        public const double PASS = 1.25, BALLTIME = 30, ROLLUP = 2.4; const double SEATED = .030, ARMFUL = .116, ARMHIGH = .200; const string WOOLCATS = "спит в корзине с шерстью"; public const int KEPT = 3;
        static readonly double[] LOOMLANE = { -.140, .055 }, WHEELLANE = { -.135, -.225 };

        void Weavery(out double doorU, out double doorW)
        {
            doorU = double.IsNaN(P.Door) ? -.15 : P.Door; doorW = P.B - .07; Aisle = LOOMLANE[1]; double half = Math.PI / 2; double[] bench = Rooms.Loomspot(0, .1600, .2600), stool = Rooms.Wheelspot(0, .1320, -.3200);
            void Add(string does, double u, double w, double rot, string place, Figure.Hands h, Figure.Stance st = Figure.Stance.Stand, double seat = 0, double fu = double.NaN, double fw = double.NaN, bool child = false, bool grown = true, double beat = 7) => Spots.Add(new Spot { Does = does, U = u, W = w, Rot = rot, Stance = st, Hands = h, Seat = seat, FromU = double.IsNaN(fu) ? u : fu, FromW = double.IsNaN(fw) ? w : fw, Place = place, Child = child, Grown = grown, Beat = beat });
            Add("ткёт половик", bench[0], bench[2], half, "loom", Figure.Hands.Work, Figure.Stance.Sit, bench[1], bench[0] - .110, bench[2], beat: 5); Add("прядёт шерсть", stool[0], stool[2], Rooms.WHEELTURN, "spin", Figure.Hands.Work, Figure.Stance.Sit, stool[1], stool[0] + .125, stool[2] - .010); Add("укладывает половик на полку", Rooms.RUGSHELF[0] + .164, Rooms.RUGSHELF[1], -half, "rack", Figure.Hands.Down);
            Add("смотрит, как ткут", .012, .128, 2.75, "watch", Figure.Hands.Down); Add("сматывает клубок", Rooms.WINDAT[0], Rooms.WINDAT[1], Math.Atan2(Rooms.SWIFTAT[0] - Rooms.WINDAT[0], Rooms.SWIFTAT[1] - Rooms.WINDAT[1]), "wind", Figure.Hands.Hold, Figure.Stance.Sit, .122, Rooms.WINDAT[0] - .050, Rooms.WINDAT[1] + .062, true, false); Add("катает клубок по полу", Rooms.ROLLFROM[0] + .085, Rooms.ROLLFROM[1], -half, "roll", Figure.Hands.Hold, Figure.Stance.Ground, child: true, grown: false);
            var c = Web = new Webwork(); for (int k = 0; k < 4; k++) c.Rugs.Add(new Woven { Dye = (k + 1) % Herds.RUGS.Length, At = Rests.Shelf, Slot = k }); for (int k = 0; k < 3; k++) c.Balls.Add(new Woven { Dye = (k + 2) % Herds.RUGS.Length, At = Rests.Basket, Slot = k }); Loomlays(0);
        }

        string Loompost(One o)
        {
            var c = Web; if (c.By == o) return c.Now == Webs.Carry || c.Now == Webs.Put ? "rack" : "loom"; if (c.By != null) return "spin"; var other = List.Find(x => x != o && !x.Child && !x.Buyer && !x.Leaves); if (other == null) return "loom"; string there = (other.At ?? other.Off)?.Place, here = (o.At ?? o.Off)?.Place;
            if (there == "loom") return "spin"; if (there == "spin") return "loom"; return here == "loom" || here == "spin" ? here : List.IndexOf(o) < List.IndexOf(other) ? "loom" : "spin";
        }
        bool Atrack(One but) => List.Exists(x => x != but && (x.At ?? x.Off)?.Place == "rack");
        Spot Loomshift(One o, List<Spot> free)
        {
            if (o.Child) { var w = free.Find(s => s.Place == "wind"); return w != null && (o.At == null || o.At.Place != "roll") ? w : o.At != null ? null : free.Find(s => s.Place == "roll"); } if (!o.Buyer) { string post = Loompost(o); return free.Find(s => s.Place == post); }
            return o.At == null || o.At.Place != "watch" ? free.Find(s => s.Place == "watch") : Web.Now is Webs.Weave or Webs.Wind && Web.On(Rests.Shelf) >= KEPT ? free.Find(s => s.Place == "rack") : null;
        }
        // the way: between the wheel and the loom to the back, all else is open floor in front
        void Loomway(One o, double u, double w)
        {
            double fu = o.Off != null ? o.Off.FromU : o.U, fw = o.Off != null ? o.Off.FromW : o.W; o.Way.Clear(); bool Far(double a, double b) => a < -.19 && b < -.10; bool Deep(double b) => b < 0; if (Far(fu, fw)) o.Way.Add(WHEELLANE); if (Deep(fw) != Deep(w)) o.Way.Add(LOOMLANE); if (Far(u, w) && !Far(fu, fw)) o.Way.Add(WHEELLANE); o.Way.Add(new[] { u, w });
        }

        static void Lay(Woven b, Rests at, int slot, double takes) { b.Fu = b.U; b.Fy = b.Y; b.Fw = b.W; b.Near = 0; b.Takes = takes; b.At = at; b.Slot = slot; }
        static int Freeslot(List<Woven> of, Rests at, int most) { for (int k = 0; k < most; k++) if (!of.Exists(b => b.At == at && b.Slot == k)) return k; return -1; }

        // what goes on by itself: the wheel runs out, the shuttle comes to rest; whoever carried a runner and is gone has laid it on the shelf
        void Loomrun(double dt)
        {
            var c = Web; c.Was = c.T; c.Spins = c.Winds = c.Plays = false; bool at = List.Exists(o => o.Settled && !o.Child && o.At.Place == "loom");
            if (c.By != null && (c.By.Leaves || !List.Contains(c.By))) { c.By = null; var r = c.Rugs.Find(b => b.At == Rests.Arms); if (r != null) Lay(r, Rests.Shelf, Math.Max(0, Freeslot(c.Rugs, Rests.Shelf, Rooms.SHELVED)), .5); c.Now = Webs.Wind; c.T = c.Was = 0; }
            if (!at && c.Now == Webs.Weave) { c.Beat = Math.Max(0, c.Beat - dt * 3); } if (!at && c.Now == Webs.Roll) { c.Rolled = Math.Max(0, c.Rolled - dt); if (c.Rolled <= 0) { c.Now = Webs.Weave; c.T = c.Was = 0; } } if (!at && c.Now == Webs.Wind) { c.T = c.Was = 0; var b = c.Balls.Find(q => q.At == Rests.Loom); if (b != null) { b.Size = Math.Min(1, b.Size + dt); int k = Freeslot(c.Balls, Rests.Basket, Rooms.BASKETS); if (k < 0) c.Balls.Remove(b); else Lay(b, Rests.Basket, k, .5); } }
            c.Rugs.RemoveAll(b => b.At == Rests.Sold && !List.Contains(b.Whose)); c.Rows += Math.Max(0, Math.Min(c.Goal - c.Rows, dt * .9));
        }

        void Loomtoil(One o, double dt)
        {
            var c = Web; if (!o.Settled) return; string place = o.At.Place; o.Stays = 9; if (o.Buyer) { Loomshop(o, dt, place); return; } bool Past(double t) => c.Was < t && c.T >= t;
            if (o.Child)
            {
                if (place == "wind") Winding(o, dt); else if (place == "roll") { c.Plays = true; double was = c.Toy; c.Toy = (c.Toy + dt / 5.5) % 1; double At(double t) => .5 - .5 * Math.Cos(2 * Math.PI * t); double k = At(c.Toy); c.ToyTurn += (k - At(was)) * TerraMath.JsHypot(Rooms.ROLLTO[0] - Rooms.ROLLFROM[0], Rooms.ROLLTO[1] - Rooms.ROLLFROM[1]) / Rooms.CLEWR; c.ToyU = Rooms.ROLLFROM[0] + (Rooms.ROLLTO[0] - Rooms.ROLLFROM[0]) * k; c.ToyW = Rooms.ROLLFROM[1] + (Rooms.ROLLTO[1] - Rooms.ROLLFROM[1]) * k; }
                return;
            }
            if (Loompost(o) != place) { Choose(o); return; }
            if (place == "loom")
            {
                if (c.Now == Webs.Back) { c.By = null; c.Now = Webs.Wind; c.T = c.Was = 0; }
                if (c.Now == Webs.Weave)
                {
                    if (c.Goal >= Rooms.RUGROWS && c.T <= 0 && c.Rows >= Rooms.RUGROWS - 1e-6) { o.Does = "любуется готовым половиком"; if (c.On(Rests.Shelf) >= Rooms.SHELVED || Atrack(o)) return; c.Now = Webs.Roll; c.T = c.Was = 0; return; }
                    o.Does = "ткёт половик"; c.T += dt; double t = Math.Min(1, c.T / .52); c.Boat = -c.Side + 2 * c.Side * t * t * (3 - 2 * t); c.Beat = c.T < .55 || c.T > 1.10 ? 0 : Math.Sin(Math.PI * (c.T - .55) / .55); if (Past(.80)) { c.Goal = Math.Min(Rooms.RUGROWS, c.Goal + .25); c.Passes++; } if (c.T >= PASS) { c.T = 0; c.Side = -c.Side; }
                }
                else if (c.Now == Webs.Roll)
                {
                    o.Does = "сворачивает готовый половик"; c.T += dt; double k = Math.Min(1, c.T / (ROLLUP - .3)); c.Rolled = k * k * (3 - 2 * k); if (c.T < ROLLUP || Atrack(o)) return; var at = Rooms.Loomspot(0, Weaving.LoomY(Weaving.ROLLED) + .036, Weaving.ROLLED);
                    var r = new Woven { Dye = c.Dye, U = at[0], Y = at[1], W = at[2] }; Lay(r, Rests.Arms, 0, .7); c.Rugs.Add(r); c.Made++; c.Rows = c.Goal = c.Rolled = 0; c.By = o; c.Now = Webs.Carry; c.T = c.Was = 0; Choose(o);
                }
                else if (c.Now == Webs.Wind)
                {
                    o.Does = "заправляет новую нить"; c.T += dt; if (Past(.15)) { var b = c.Balls.Find(q => q.At == Rests.Basket); c.Next = Threaded(b, (c.Dye + 1) % Herds.RUGS.Length); if (b != null) Lay(b, Rests.Loom, 0, .7); } var used = c.Balls.Find(q => q.At == Rests.Loom); if (used != null && c.T > .95) used.Size = Math.Max(0, 1 - (c.T - .95) / 1.6);
                    if (c.T < 2.7) return; if (used != null) c.Balls.Remove(used); c.Dye = c.Next; c.Now = Webs.Weave; c.T = c.Was = 0; c.Rows = c.Goal = 0;
                }
            }
            else if (place == "spin")
            {
                if (c.Changes > 0) { c.Changes -= dt; o.Does = "меняет катушку"; if (c.Changes < 1.4) c.Bobbin = Math.Max(.06, c.Bobbin - dt * 1.6); return; } o.Does = "прядёт шерсть"; c.Spins = true; c.Pull += dt; double t = c.Pull % 3.2, k = t < 2.3 ? t / 2.3 : 1 - (t - 2.3) / .9; c.Drawn = k * k * (3 - 2 * k); c.Bobbin += dt / 48; if (c.Bobbin >= 1) { c.Bobbin = 1; c.Changes = 2.6; }
            }
            else if (place == "rack" && c.By == o)
            {
                if (c.Now == Webs.Carry) { c.Now = Webs.Put; c.T = c.Was = 0; } c.T += dt; if (Past(.12)) { var r = c.Rugs.Find(b => b.At == Rests.Arms); if (r != null) { Lay(r, Rests.Shelf, Freeslot(c.Rugs, Rests.Shelf, Rooms.SHELVED), .8); c.Rugs.Remove(r); c.Rugs.Add(r); } } if (c.T < 1.2) return; c.Now = Webs.Back; c.T = c.Was = 0; Choose(o); o.Does = "возвращается к станку";
            }
        }

        // the child at the swift: it turns, the ball grows; a full one goes into the basket, an empty swift gets a new skein
        void Winding(One o, double dt)
        {
            var c = Web; if (c.Renews > 0) { c.Renews -= dt; o.Does = "надевает новый моток"; c.Skein = Math.Min(1, c.Skein + dt * .55); return; } if (c.Held == null) { c.Held = new Woven { Dye = c.SkeinDye, At = Rests.Hand, Size = .2 }; c.Wound = 0; }
            if (c.Wound >= 1) { int slot = Freeslot(c.Balls, Rests.Basket, Rooms.BASKETS); if (slot < 0) { o.Does = "держит готовый клубок"; return; } Lay(c.Held, Rests.Basket, slot, .7); c.Balls.Add(c.Held); c.Held = null; if (c.Skein < .22) { c.SkeinDye = Ordered > 0 ? Ordered - 1 : (c.SkeinDye + 1) % Herds.RUGS.Length; c.Skein = .02; c.Renews = 2.0; } return; }
            o.Does = "сматывает клубок"; c.Winds = true; c.Turns += dt; c.Wound = Math.Min(1, c.Wound + dt / BALLTIME); c.Skein = Math.Max(.1, c.Skein - dt / BALLTIME * .30); c.Held.Size = Math.Pow(.10 + .90 * c.Wound, 1 / 3.0);
        }

        // whoever comes for a runner: looks on for a while, takes one from the shelf, goes home with it
        void Loomshop(One o, double dt, string place)
        {
            var c = Web; o.Asks += dt; if (place == "watch") { o.Does = "смотрит, как ткут"; if (o.Asks > 8 && !Atrack(o) && Loomshift(o, Spots) != null) { o.Asks = 0; Choose(o); } return; }
            var held = c.Rugs.Find(b => b.At == Rests.Sold && b.Whose == o); o.Does = "выбирает половик"; if (held == null && o.Asks > 1.4 && c.Rugs.Find(b => b.At == Rests.Shelf) is Woven r) { Lay(r, Rests.Sold, 0, .8); r.Whose = o; } if (o.Asks > 3) o.Gone = true;
        }

        // where every roll and ball is just now
        void Loomlays(double dt)
        {
            var c = Web; c.Speed += ((c.Spins ? 6.4 : 0) - c.Speed) * Math.Min(1, dt * 1.8); c.Spun = (c.Spun + c.Speed * dt) % (Math.PI * 2000); c.Swung += (c.Winds ? 1.9 : 0) * dt; double[] a = Rooms.Wheelspot(.050, .3100, -.1650), z = Rooms.Wheelspot(-.075, .4350, -.1900); for (int q = 0; q < 3; q++) c.Hand[q] = a[q] + (z[q] - a[q]) * c.Drawn;
            double[] Before(One o) => o == null ? null : new[] { o.U + ARMFUL * Math.Sin(o.Rot), o.Lift + ARMHIGH, o.W + ARMFUL * Math.Cos(o.Rot) };
            void Move(Woven b, double[] to, double turn) { if (to == null) to = new[] { b.U, b.Y, b.W }; b.Near = Math.Min(1, b.Near + dt / b.Takes); double n = b.Near * b.Near * (3 - 2 * b.Near), arc = .045 * Math.Sin(Math.PI * n); b.U = b.Near >= 1 ? to[0] : b.Fu + (to[0] - b.Fu) * n; b.Y = b.Near >= 1 ? to[1] : b.Fy + (to[1] - b.Fy) * n + arc; b.W = b.Near >= 1 ? to[2] : b.Fw + (to[2] - b.Fw) * n; b.Rot = b.Near >= 1 ? turn : b.Rot + Stroll.Wrap(turn - b.Rot) * Math.Min(1, dt * 7); }
            foreach (var r in c.Rugs) { var o = r.At == Rests.Arms ? c.By : r.At == Rests.Sold ? r.Whose : null; Move(r, r.At == Rests.Shelf ? Rooms.Rugslot(r.Slot) : Before(o), o == null ? 0 : Stroll.Wrap(o.Rot + Math.PI / 2)); }
            foreach (var b in c.Balls) Move(b, b.At == Rests.Basket ? Rooms.Clewslot(b.Slot) : Rooms.Loomspot(.02, Weaving.LoomY(.05) + .040, .05), b.Slot * 1.7); if (c.Held != null) { var o = List.Find(x => x.Child && x.Settled && x.At.Place == "wind"); if (o != null) { var h = Handspot(o, .018, .215, .122); c.Held.U = h[0]; c.Held.Y = h[1]; c.Held.W = h[2]; c.Held.Rot = c.Turns * 1.3; } }
        }
        // a point of a child's own frame, unscaled as its hands are, in the room; it sits
        static double[] Handspot(One o, double x, double y, double z) { const double K = .6; double cs = Math.Cos(o.Rot), sn = Math.Sin(o.Rot); return new[] { o.U + K * (x * cs + z * sn), o.Lift + K * (y - SEATED), o.W + K * (z * cs - x * sn) }; }

        // the hands: at the shuttle and the beater, at the thread and the wool, round a runner, round the ball
        bool Loomgrips(One o, out Grips.At right, out Grips.At left)
        {
            right = left = default; var c = Web; double cs = Math.Cos(o.Rot), sn = Math.Sin(o.Rot), low = o.Settled && o.Stance == Figure.Stance.Sit ? SEATED : 0; Grips.At Local(double[] p) { double du = p[0] - o.U, dw = p[2] - o.W; return new Grips.At(du * cs - dw * sn, p[1] - o.Lift + low, du * sn + dw * cs); }
            if (o.Child)
            {
                if (!o.Settled) return false; if (o.At.Place == "wind") { double a = c.Turns * 5.5, r = .030; left = new Grips.At(.020, .200, .112); right = c.Winds ? new Grips.At(.004 + r * Math.Cos(a), .222 + r * .8 * Math.Sin(a), .128) : c.Renews > 0 ? new Grips.At(-.050, .250, .165) : new Grips.At(-.012, .206, .116); return true; }
                double push = Math.Pow(.5 + .5 * Math.Cos(2 * Math.PI * c.Toy), 3); right = new Grips.At(-.045, .150 - .030 * push, .100 + .062 * push); left = new Grips.At(.045, .150 - .030 * push, .100 + .062 * push); return true;
            }
            var held = c.By == o ? c.Rugs.Find(b => b.At == Rests.Arms) : o.Buyer ? c.Rugs.Find(b => b.At == Rests.Sold && b.Whose == o) : null; if (held == null && c.By == o && o.Place == "rack") held = c.Rugs.Find(b => b.At == Rests.Shelf && b.Near < 1);
            if (held != null) { double s = Math.Sin(held.Rot), q = Math.Cos(held.Rot); var a = Local(new[] { held.U - s * .060, held.Y - .006, held.W - q * .060 }); var b = Local(new[] { held.U + s * .060, held.Y - .006, held.W + q * .060 }); if (a.X > b.X) (a, b) = (b, a); right = Within(a, -1); left = Within(b, 1); return true; }
            if (!o.Settled) return false; if (o.At.Place == "spin") { double fan = .5 + .5 * Math.Sin(c.Pull * 3.1); right = Within(Local(c.Hand), -1); left = Within(Local(Rooms.Wheelspot(Herds.WOOL_X + .010, Herds.WOOL_Y - .012 - .010 * fan, Herds.WOOL_Z - .030)), 1); return true; } if (o.At.Place != "loom") return false;
            if (c.Now == Webs.Wind) { var used = c.Balls.Find(q => q.At == Rests.Loom); double[] mid = used != null && used.Near >= .5 ? new[] { used.U, used.Y, used.W } : Rooms.Loomspot(.02, Weaving.LoomY(.05) + .040, .05); double a = c.T * 6; var a1 = Local(new[] { mid[0], mid[1], mid[2] - .022 }); var b1 = Local(new[] { mid[0] + .014 * Math.Cos(a), mid[1] + .014 * Math.Sin(a), mid[2] + .024 }); if (a1.X > b1.X) (a1, b1) = (b1, a1); right = Within(a1, -1); left = Within(b1, 1); return true; }
            if (c.Now == Webs.Roll) { double z = .12 + (Weaving.ROLLED - .12) * c.Rolled; foreach (int e in new[] { -1, 1 }) { var g = Within(Local(Rooms.Loomspot(e * .110, Weaving.LoomY(z) + .030, z)), 0); if (g.X < 0) right = g; else left = g; } return true; }
            // the hand that throws goes a little way with the shuttle, the other waits for it; then both at the beater
            double beat = Math.Max(0, Math.Min(1, c.T < .8 ? (c.T - .44) / .14 : (1.24 - c.T) / .14)); if (c.Now != Webs.Weave) beat = 0; beat = beat * beat * (3 - 2 * beat); double far = c.Fell - .040;
            foreach (int e in new[] { -1, 1 }) { double side = Math.Max(.190, Math.Min(.255, e * c.Boat * .250)); if (e * c.Boat < 0) side = .215; double[] at = Rooms.Loomspot(e * side, Weaving.LoomY(far) + .020, far), bar = Rooms.Loomspot(e * .130, Weaving.LoomY(c.BeaterZ) + .062, c.BeaterZ + .012); for (int q = 0; q < 3; q++) at[q] += (bar[q] - at[q]) * beat; var g = Local(at); if (g.X < 0) right = Within(g, -1); else left = Within(g, 1); }
            return true;
        }
    }
}
