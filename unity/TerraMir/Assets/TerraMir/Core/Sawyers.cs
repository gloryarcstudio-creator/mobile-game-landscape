// Step U1246 (Core/Sawroom): who works in the sawmill that is looked into. The sawyer lets a log roll from the slope on the carriage, moves it on with the lever, tooth by tooth, while another turns the flywheel; then the slabs are thrown
// aside and the boards carried one by one to the bin of their wood. While the saw stands still the other sharpens the spare blade. Whoever is alone turns the wheel himself and the log goes by its own weight. A child sweeps up the sawdust,
// another builds a tower of the odd ends until it falls, and by day somebody comes for a board.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class HouseLife
    {
        public enum Sawsteps { Roll, Saw, Take, Put }
        public sealed class Gangwork
        {
            public Sawsteps Now = Sawsteps.Saw; public double T; internal double Was; internal One By;
            // the log on the carriage: of which wood, how far it has been sawn (0 … 1), how far it has rolled from the slope (1: it lies there); Left: how many boards of it still lie there, Slabs: so do its two slabs; Open: how far they have come apart
            public int Kind, Left = 3, Cut; public double Feed = .36, Rolls = 1, Open; public bool Has = true, Slabs = true; internal bool Gone, Carried;
            // the slope: which logs, how large each is (a new one grows out of the wall), how far they still have to roll; Tips: how far the slabs have fallen beside the track, then how large they still are
            public readonly int[] Deck = { 1, 2, 0 }; public readonly double[] Fresh = { 1, 1, 1 }; public double Slide, Stop = 1, Tips, Shown; public int Tipped;
            // the wheel's angle and speed; the lever: its tilt, how far in its stroke; what sounds
            public double Angle, Speed = 3, Tilt, Pull, Filed, Since = 9; public double Crank => Angle * Rooms.SAWGEAR; public int Strokes, Rolled, Clacks, Strokes1, Clicks; internal double Filing; public bool Turns, Pulls, Files, Sweeps, Builds;
            public readonly List<Woven> Boards = new List<Woven>(); public int On(Rests at) => Boards.FindAll(b => b.At == at).Count; public int Of(int kind) => Boards.FindAll(b => b.At == Rests.Shelf && b.Dye == kind).Count;
            public readonly Held File = new Held(); public double Dust = .8, Swept, Tower; public readonly double[] Broom = new double[3], Stick = new double[3];      // Stick: which way the broom leans
            // where the sash is, where the carriage
            public double Sash { get { double x = Rooms.SAWSTROKE * Math.Sin(Crank), y = Rooms.SAWSHAFT + Rooms.SAWSTROKE * Math.Cos(Crank); return y - Math.Sqrt(Rooms.SAWROD * Rooms.SAWROD - x * x) - Rooms.SASHHIGH; } } public double Carriage => Rooms.SAWRUN * (2 * Feed - 1); public bool Cuts => Now == Sawsteps.Saw && Has && Feed > .05 && Feed < .95 && Speed > 1;
            public double[] Grip => new[] { Rooms.FLYAT[0] + Rooms.FLYCRANK * Math.Sin(Angle), Rooms.FLYAT[1] + Rooms.FLYCRANK * Math.Cos(Angle) }; public double[] Lever => new[] { Rooms.SAWLEVER[0] + Rooms.LEVERUP * Math.Sin(Tilt), Rooms.SAWLEVER[1] + Rooms.LEVERUP * Math.Cos(Tilt) };
        }
        public Gangwork Gang { get; private set; }
        public const double WHEELPACE = 3.5, LEVERTIME = 1.5, BLOCKTIME = 1.5; const double SAWTIME = 12.5; public const int BLOCKS = 5; const string SAWCAT = "спит на мешках с опилками"; public static readonly string[] WOODS = { "сосну", "берёзу", "дуб" }, WOODEN = { "сосновую", "берёзовую", "дубовую" };
        static readonly double[] SAWDOOR = { .672, 0 }, SAWBACK = { .640, -.200 }, SAWFRONT = { .615, .228 }, SAWAISLE = { .080, .325 }, SAWLEFT = { -.630, .325 }, SAWSIDE = { -.665, .060 }, SAWRIM = { -.670, .205 };      // (SAWRIM: round the flywheel)

        void Sawmen(out double doorU, out double doorW)
        {
            doorU = SAWDOOR[0]; doorW = SAWDOOR[1]; Aisle = SAWFRONT[1]; double half = Math.PI / 2; var v = Rooms.SAWVICE; var d = Rooms.DUSTSACK; var t = Rooms.TOWERAT;
            void Add(string does, double u, double w, double rot, string place, Figure.Hands h, Figure.Stance st = Figure.Stance.Stand, bool child = false, bool grown = true, double beat = 7) => Spots.Add(new Spot { Does = does, U = u, W = w, Rot = rot, Stance = st, Hands = h, FromU = u, FromW = w, Place = place, Child = child, Grown = grown, Beat = beat });
            Add("подаёт бревно под пилу", Rooms.SAWLEVER[0] + .145, -.176, -half, "lever", Figure.Hands.Work); Add("крутит маховик", Rooms.FLYAT[0] - .134, .214, half, "wheel", Figure.Hands.Work, beat: 5); Add("снимает доску", .262, Rooms.SAWLINE - .150, 0, "take", Figure.Hands.Work);
            for (int k = 0; k < Rooms.BINS; k++) Add("ставит доску в стойку", Rooms.Binat(k), -.222, Math.PI, "bin" + k, Figure.Hands.Hold); Add("точит запасную пилу", v[0] + .128, v[2], -half, "file", Figure.Hands.Work); Add("выбирает доску", Rooms.Binat(0) + .118, -.232, -2.43, "bin0b", Figure.Hands.Hold);      // (bin0b: to the first bin from the side, its own place is beside the one at the lever)
            Add("смотрит, как пилят", .650, .330, -2.06, "watch", Figure.Hands.Down); Add("подметает опилки", .035, .222, Math.PI, "sweep", Figure.Hands.Hold, child: true, grown: false); Add("строит башню из чурбачков", t[0] + .105, t[1], -half, "tower", Figure.Hands.Hold, Figure.Stance.Ground, true, false);
            var c = Gang = new Gangwork(); foreach (int slot in new[] { 0, 1, 4, 8, 9 }) c.Boards.Add(new Woven { Dye = slot / Rooms.BINFUL, At = Rests.Shelf, Slot = slot }); Sawlays(0);
        }

        // the sawyer is the first who came; the other helps
        One Sawyer() { var c = Gang; if (c.By == null || c.By.Leaves || !List.Contains(c.By)) c.By = List.Find(x => !x.Child && !x.Buyer && !x.Leaves && x.Comes <= 0) ?? List.Find(x => !x.Child && !x.Buyer && !x.Leaves); return c.By; }
        bool Sawalone => !List.Exists(x => x != Gang.By && !x.Child && !x.Buyer && !x.Leaves && x.Comes <= 0);
        string Sawpost(One o)
        {
            var c = Gang; if (o == Sawyer()) return c.Now == Sawsteps.Roll ? "lever" : c.Now == Sawsteps.Saw ? Sawalone ? "wheel" : "lever" : c.Now == Sawsteps.Take || !c.Carried ? "take" : "bin" + c.Kind; return c.Now == Sawsteps.Saw || c.Now == Sawsteps.Roll && c.Gone ? "wheel" : "file";
        }
        bool Atbins(One but) => List.Exists(x => x != but && (x.At ?? x.Off) != null && (x.At ?? x.Off).Place.StartsWith("bin"));
        // the wood of which there is most
        int Mostof() { int best = 0; for (int k = 1; k < Rooms.BINS; k++) if (Gang.Of(k) > Gang.Of(best)) best = k; return best; }
        Spot Sawshift(One o, List<Spot> free)
        {
            if (o.Child) { var w = free.Find(s => s.Place == "sweep"); return w != null && (o.At == null || o.At.Place != "tower") ? w : o.At != null ? null : free.Find(s => s.Place == "tower"); } if (!o.Buyer) { string post = Sawpost(o); return free.Find(s => s.Place == post); }
            return o.At == null || o.At.Place != "watch" ? free.Find(s => s.Place == "watch") : Gang.Now < Sawsteps.Take && Gang.Feed < .42 && Gang.On(Rests.Shelf) >= 3 ? free.Find(s => s.Place == "bin" + (Mostof() == 0 ? "0b" : Mostof() + "")) : null;
        }
        // the way: behind the track on the right, the door, the front, the flywheel, the bench: they lie one after another round the track
        static int Sawpart(double u, double w) => u < -.53 ? w < .12 ? 4 : 3 : w < -.10 ? 0 : u > .60 && Math.Abs(w) <= .12 ? 1 : 2;
        void Sawway(One o, double u, double w)
        {
            double fu = o.Off != null ? o.Off.FromU : o.U, fw = o.Off != null ? o.Off.FromW : o.W; o.Way.Clear(); int a = Sawpart(fu, fw), b = Sawpart(u, w); void Past(int k) { if (k == 0) o.Way.Add(SAWBACK); else if (k == 1) o.Way.Add(SAWFRONT); else if (k == 2) { foreach (var q in b > a ? new[] { SAWAISLE, SAWLEFT } : new[] { SAWLEFT, SAWAISLE }) o.Way.Add(q); } else foreach (var q in b > a ? new[] { SAWRIM, SAWSIDE } : new[] { SAWSIDE, SAWRIM }) o.Way.Add(q); }
            for (int k = a; k < b; k++) Past(k); for (int k = a; k > b; k--) Past(k - 1); o.Way.Add(new[] { u, w });
        }
        string Sawwalk(One o, Spot to)
        {
            var c = Gang; if (o.Child) return to.Place == "sweep" ? "бежит за метлой" : "бежит к чурбачкам"; if (o.Buyer) return to.Place == "watch" ? "заходит на лесопилку" : "идёт к доскам"; switch (to.Place) { case "wheel": return "идёт к маховику"; case "file": return "идёт точить запасную пилу"; case "take": return "идёт за доской"; case "lever": return "идёт к брёвнам"; } return "несёт " + WOODEN[c.Kind] + " доску";
        }

        void Sawto(Sawsteps next) { var c = Gang; c.Now = next; c.T = c.Was = 0; if (next == Sawsteps.Saw) c.Pull = Math.Ceiling(c.Pull); }
        static int Binfree(List<Woven> all, int kind) { for (int k = 0; k < Rooms.BINFUL; k++) { int slot = kind * Rooms.BINFUL + k; if (!all.Exists(b => b.At == Rests.Shelf && b.Slot == slot)) return slot; } return -1; }
        void Bin(Woven b) { var c = Gang; int slot = Binfree(c.Boards, b.Dye); if (slot < 0) { c.Boards.Remove(b); return; } Lay(b, Rests.Shelf, slot, .75); c.Clacks++; }
        // what goes on by itself: the wheel runs down, the log rolls, the slabs fall, the carriage comes back; whoever was called away leaves nothing in the air
        void Sawrun(double dt)
        {
            var c = Gang; c.Was = c.T; c.Since += dt; bool turns = c.Turns; c.Turns = c.Pulls = c.Files = c.Sweeps = c.Builds = false; if (c.By != null && (c.By.Leaves || !List.Contains(c.By))) { c.By = null; foreach (var b in c.Boards.FindAll(x => x.At == Rests.Arms)) Bin(b); if (c.Now == Sawsteps.Put) Sawto(Sawsteps.Take); }
            c.Speed += ((turns ? WHEELPACE : 0) - c.Speed) * Math.Min(1, dt * (turns ? 1.5 : .55)); if (c.Speed < .05 && !turns) c.Speed = 0; double was = c.Crank; c.Angle += dt * c.Speed; if (Math.Floor(c.Crank / Math.PI) > Math.Floor(was / Math.PI)) c.Strokes++;
            if (c.Cuts) c.Dust = Math.Min(1.15, c.Dust + dt * .018); if (c.Has && c.Feed >= 1) c.Open = Math.Min(1, c.Open + dt * 1.6); for (int k = 0; k < 3; k++) c.Fresh[k] = Math.Min(1, c.Fresh[k] + dt / .5);
            if (!c.Has && c.Feed > 0) c.Feed = Math.Max(0, c.Feed - dt / 1.7); if (c.Rolls < 1) { double before = c.Rolls; c.Rolls = Math.Min(1, c.Rolls + dt / 1.0); if (c.Rolls >= 1 && before < 1) c.Rolled++; } if (c.Slide > 0) { double before = c.Slide; c.Slide = Math.Max(0, c.Slide - dt / 1.25); if (c.Slide <= 0 && before > 0) c.Rolled++; } bool open = c.Now == Sawsteps.Roll && c.T > .25 && c.T < 1.1; c.Stop += ((open ? 0 : 1) - c.Stop) * Math.Min(1, dt * 9);
            if (c.Tips > 0 && c.Tips < 1) { c.Tips = Math.Min(1, c.Tips + dt / .7); if (c.Tips >= 1) c.Clacks++; } else if (c.Tips >= 1 && c.Now == Sawsteps.Saw && c.Feed > .3) { c.Shown = Math.Max(0, c.Shown - dt * .9); if (c.Shown <= 0) c.Tips = 0; }
            foreach (var b in c.Boards) if (b.At == Rests.Basket) b.Size -= dt * 1.4; c.Boards.RemoveAll(b => b.At == Rests.Sold && !List.Contains(b.Whose) || b.At == Rests.Basket && b.Size <= .05);
        }
        // the next log: the first of the slope goes, the others follow, a new one comes in behind
        void Release()
        {
            var c = Gang; c.Kind = c.Deck[0]; c.Deck[0] = c.Deck[1]; c.Deck[1] = c.Deck[2]; c.Deck[2] = Ordered > 0 ? Ordered - 1 : (c.Deck[1] + 1 + rnd.Next(2)) % Herds.LOGKINDS; c.Fresh[0] = c.Fresh[1]; c.Fresh[1] = c.Fresh[2]; c.Fresh[2] = 0; c.Slide = 1; c.Rolls = 0; c.Has = c.Slabs = true; c.Left = 3; c.Open = c.Feed = 0; c.Gone = true;
        }

        void Sawtoil(One o, double dt)
        {
            var c = Gang; if (!o.Settled) return; string place = o.At.Place; o.Stays = 9; if (o.Buyer) { Sawshop(o, dt, place); return; } bool Past(double t) => c.Was < t && c.T >= t;
            if (o.Child)
            {
                if (place == "sweep") { c.Sweeps = true; c.Swept += dt; c.Dust = Math.Max(.45, c.Dust - dt * .012); o.Does = "подметает опилки"; }
                else { c.Builds = true; c.Tower += dt; double t = Towertime(c); o.Does = t < 0 ? "снова собирает чурбачки" : t < BLOCKS * BLOCKTIME ? "строит башню из чурбачков" : t < BLOCKS * BLOCKTIME + 2.2 ? "любуется башней" : "смеётся: башня рассыпалась"; } return;
            }
            string post = Sawpost(o); if (post != place) { Choose(o); if (o.Settled) o.Does = o == c.By ? "ждёт, пока освободится место" : "отдыхает"; return; }
            if (o != c.By)
            {
                if (place == "file") { c.Files = true; double was = c.Filed; c.Filed += dt; if (Math.Floor(c.Filed * 5.6 / (2 * Math.PI)) > Math.Floor(was * 5.6 / (2 * Math.PI))) c.Strokes1++; o.Does = "точит запасную пилу"; } else if (c.Has && c.Feed < 1) { c.Turns = true; o.Does = "крутит маховик"; } else o.Does = "ждёт у маховика"; return;
            }
            c.T += dt; switch (c.Now)
            {
                case Sawsteps.Roll:
                    if (c.Has && c.Gone) { o.Does = "смотрит, как катится бревно"; if (c.Rolls >= 1 && c.Slide < .3) { c.Gone = false; Sawto(Sawsteps.Saw); Choose(o); } } else if (c.Feed > 0) { c.T = 0; o.Does = "возвращает тележку"; } else { o.Does = "спускает бревно с горки"; c.Tilt += (.34 - c.Tilt) * Math.Min(1, dt * 7); if (Past(.45)) Release(); } break;
                case Sawsteps.Saw:
                    bool runs = c.Speed > 1.6; if (place == "wheel") { c.Turns = true; o.Does = "крутит маховик, пилит " + WOODS[c.Kind]; if (runs) c.Feed = Math.Min(1, c.Feed + dt / (SAWTIME * 1.25)); }
                    else { o.Does = runs ? "подаёт под пилу " + WOODS[c.Kind] : "ждёт, пока разгонится пила"; if (runs) { c.Pulls = true; double was = c.Pull; c.Pull += dt / LEVERTIME; double p = c.Pull - Math.Floor(c.Pull); if (p < .58) c.Feed = Math.Min(1, c.Feed + dt / (SAWTIME * .58)); if (Math.Floor(c.Pull - .05) > Math.Floor(was - .05)) c.Clicks++; } }
                    if (c.Feed >= 1) { Sawto(Sawsteps.Take); Choose(o); } break;
                case Sawsteps.Take:
                    o.Does = c.Slabs ? "сбрасывает горбыль" : "снимает " + WOODEN[c.Kind] + " доску"; if (c.Slabs) { if (c.T >= .45) { c.Slabs = false; c.Tips = .001; c.Shown = 1; c.Tipped = c.Kind; c.T = -.7; } return; }
                    if (c.Left <= 0) { c.Has = false; Sawto(Sawsteps.Roll); Choose(o); return; } if (c.T < .25) return;
                    { if (Binfree(c.Boards, c.Kind) < 0) foreach (var old in c.Boards.FindAll(x => x.At == Rests.Shelf && x.Dye == c.Kind && x.Slot % Rooms.BINFUL < 2)) old.At = Rests.Basket; var from = Boardspot(c, 3 - c.Left); var b = new Woven { Dye = c.Kind, U = from[0], Y = from[1], W = from[2], Up = 0 }; Lay(b, Rests.Arms, 0, .85); c.Boards.Add(b); c.Left--; c.Carried = false; Sawto(Sawsteps.Put); } break;
                default:
                    if (place == "take") { if (c.T >= .8) { c.Carried = true; Sawto(Sawsteps.Put); Choose(o); } return; }
                    o.Does = "ставит " + WOODEN[c.Kind] + " доску в стойку"; if (Past(.20)) foreach (var b in c.Boards.FindAll(x => x.At == Rests.Arms)) Bin(b); if (c.T >= 1.0) { if (c.Left <= 0) c.Has = false; Sawto(c.Left > 0 ? Sawsteps.Take : Sawsteps.Roll); Choose(o); } break;
            }
        }
        void Sawshop(One o, double dt, string place)
        {
            var c = Gang; o.Asks += dt; if (place == "watch") { o.Does = "смотрит, как пилят"; if (o.Asks > 8 && !Atbins(o) && Sawshift(o, Spots) != null) { o.Asks = 0; Choose(o); } return; }
            var held = c.Boards.Find(b => b.At == Rests.Sold && b.Whose == o); int kind = place[3] - '0'; o.Does = "выбирает доску"; if (held == null && o.Asks > 1.4) { foreach (var b in c.Boards) if (b.At == Rests.Shelf && b.Dye == kind && b.Near >= 1 && (held == null || b.Slot > held.Slot)) held = b; if (held != null) { Lay(held, Rests.Sold, 0, .9); held.Whose = o; } } if (held != null) o.Does = "берёт " + WOODEN[held.Dye] + " доску"; if (o.Asks > 3) o.Gone = true;
        }

        // where the j-th board lies on the carriage, from behind to the front
        public static double[] Boardspot(Gangwork c, int j) => new[] { c.Carriage, Rooms.LOGY - .0040, Rooms.SAWLINE + (j - 1) * (Rooms.BLADEGAP + .0045 * c.Open) };
        // the tower: seconds since its first block was taken; below 0 they are put back, after the last it stands, then it falls
        const double TOWERROUND = BLOCKS * BLOCKTIME + 2.2 + 2.4; public static double Towertime(Gangwork c) => c.Tower % TOWERROUND;
        // the k-th block: where, how far it is turned
        static readonly double[][] BLOCKSAT = { new[] { -.052, .046, .3 }, new[] { -.060, -.040, 1.1 }, new[] { .034, -.062, .7 }, new[] { .040, .058, 2.0 }, new[] { -.012, .078, 1.5 } };
        public static double[] Blockspot(Gangwork c, int k, out double turn)
        {
            double b = Herds.BLOCK, t = Towertime(c), from = k * BLOCKTIME + .25, falls = BLOCKS * BLOCKTIME + 2.2; var p = BLOCKSAT[k]; double[] floor = { Rooms.TOWERAT[0] + p[0], b, Rooms.TOWERAT[1] + p[1] }, top = { Rooms.TOWERAT[0] + .0030 * Math.Sin(k * 2.3), b + 2 * b * k, Rooms.TOWERAT[1] + .0030 * Math.Cos(k * 1.7) }; turn = p[2]; double yaw = .18 * Math.Sin(k * 2.9);
            if (t <= from) return floor; if (t < falls) { double n = Soft((t - from) / .9), lift = .030 * Math.Sin(Math.PI * n) + (1 - n) * 2 * b * k * Math.Min(1, 3 * n); turn = p[2] + (yaw - p[2]) * n; var at = new double[3]; for (int i = 0; i < 3; i++) at[i] = floor[i] + (top[i] - floor[i]) * n; at[1] += lift; if (t > falls - 1.1 && n >= 1) { double sway = Math.Pow((t - falls + 1.1) / 1.1, 2) * .016 * Math.Sin((t - falls) * 13) * k / BLOCKS; at[0] += sway; } return at; }
            double f = Math.Min(1, (t - falls) / (.28 + .09 * k)), s = Math.Min(1, (t - falls) / .75); s = 1 - (1 - s) * (1 - s); turn = yaw + (p[2] - yaw) * s; return new[] { top[0] + (floor[0] - top[0]) * s, Math.Max(b, top[1] + (b - top[1]) * f * f + (f >= 1 ? .012 * Math.Max(0, Math.Sin(Math.PI * Math.Min(1, (t - falls - .28 - .09 * k) / .22))) : 0)), top[2] + (floor[2] - top[2]) * s };
        }
        // which block the child has in its hand, -1 none
        public static int Blockheld(Gangwork c) { double t = Towertime(c); int k = (int)Math.Floor(t / BLOCKTIME); return t < BLOCKS * BLOCKTIME && t - k * BLOCKTIME > .05 && t - k * BLOCKTIME < 1.25 ? k : -1; }

        void Sawlays(double dt)
        {
            var c = Gang; if (c.Pulls) { double p = c.Pull - Math.Floor(c.Pull); c.Tilt += (-.20 + .54 * (p < .58 ? Soft(p / .58) : 1 - Soft((p - .58) / .42)) - c.Tilt) * Math.Min(1, dt * 14); } else if (c.Now != Sawsteps.Roll || c.Gone) c.Tilt += (-.10 - c.Tilt) * Math.Min(1, dt * 3);
            { double s = Math.Sin(c.Filed * 5.6), y = Rooms.SAWVICE[1] + .0026; c.Filing = c.Files ? c.Filing + dt : 0; if (c.Files) Moves(c.File, new[] { Rooms.SAWVICE[0] + .040 + .026 * s, y, Rooms.SAWVICE[2] + .060 * Math.Sin(c.Filed * .30) }, -Math.PI / 2, 0, Math.Min(26, 5 + 16 * c.Filing), dt); else Moves(c.File, new[] { -.668, .1535, -.040 }, .25, 0, 9, dt); }
            // the broom: to and fro over the floor before the track; at rest it leans at the frame of the track
            {
                var who = List.Find(x => x.Child && x.Settled && x.At.Place == "sweep"); double t = c.Swept * 3.4; double[] foot, lean; if (who != null) { foot = new[] { who.U - .020 + .060 * Math.Sin(t * .5), .0010 + .012 * Math.Max(0, Math.Cos(t)), who.W - .100 - .022 * Math.Sin(t) }; lean = new[] { who.U - .012 - foot[0], .165, who.W - .052 - foot[2] }; } else { foot = new[] { .105, .0010, .100 }; lean = new[] { -.030, .165, -.042 }; }
                double k = dt <= 0 || c.Stick[1] <= 0 ? 1 : 1 - Math.Exp(-12 * dt); for (int i = 0; i < 3; i++) { c.Broom[i] += (foot[i] - c.Broom[i]) * k; c.Stick[i] += (lean[i] - c.Stick[i]) * k; }
            }
            foreach (var b in c.Boards) { var o = b.At == Rests.Sold ? b.Whose : b.At == Rests.Arms ? c.By : null; double was = b.Near; Travel(b, b.At == Rests.Shelf ? Rooms.Binspot(b.Slot) : o == null ? null : Fromhim(o, 0, .258, .122), o == null ? 0 : o.Rot, dt); b.Up = Math.Min(1, b.Up + dt / .7); }
        }

        // the hands: at the crank, at the lever, at the board, at the file; the children's at the broom and at the block
        bool Sawgrips(One o, out Grips.At right, out Grips.At left)
        {
            right = left = default; var c = Gang; double cs = Math.Cos(o.Rot), sn = Math.Sin(o.Rot), big = o.Child ? .6 : 1; Grips.At Local(double[] p) { double du = p[0] - o.U, dw = p[2] - o.W; return new Grips.At((du * cs - dw * sn) / big, (p[1] - o.Lift) / big, (du * sn + dw * cs) / big); } Grips.At Near1(double[] p, int side) { var g = Within(Local(p), side); return g.Z < -.015 ? new Grips.At(g.X, g.Y, -.015) : g; }
            if (o.Child)
            {
                if (!o.Settled) return false; if (o.At.Place == "sweep") { double l = Math.Sqrt(c.Stick[0] * c.Stick[0] + c.Stick[1] * c.Stick[1] + c.Stick[2] * c.Stick[2]); double[] On(double y) => new[] { c.Broom[0] + c.Stick[0] / l * y, c.Broom[1] + c.Stick[1] / l * y, c.Broom[2] + c.Stick[2] / l * y }; right = Near1(On(.118), -1); left = Near1(On(.178), 1); return true; }
                int held = Blockheld(c); if (held < 0) return false; var at = Blockspot(c, held, out _); right = Near1(new[] { at[0] + .004, at[1] + Herds.BLOCK, at[2] }, -1); left = new Grips.At(.075, .120, .060); return true;
            }
            var board = c.Boards.Find(b => b.At == Rests.Sold && b.Whose == o || b.At == Rests.Arms && o == c.By); if (board != null) { double e = Rooms.BOARDHALF * (1 - .3 * Math.Max(0, 1 - board.Up)); right = Near1(new[] { board.U - cs * e, board.Y - .030, board.W + sn * e }, -1); left = Near1(new[] { board.U + cs * e, board.Y + .030, board.W - sn * e }, 1); return true; }
            if (!o.Settled) return false; switch (o.At.Place)
            {
                case "wheel": { var g = c.Grip; right = Near1(new[] { g[0], g[1], Rooms.BELTW + .098 }, -1); left = Near1(new[] { g[0], g[1], Rooms.BELTW + .058 }, 1); return true; }
                case "lever": { var g = c.Lever; right = Near1(new[] { g[0], g[1], Rooms.SAWLEVER[2] - .098 }, -1); left = Near1(new[] { g[0], g[1], Rooms.SAWLEVER[2] - .034 }, 1); return true; }
                case "take": { double lift = c.Slabs ? .020 : 0; right = Near1(new[] { o.U - .066, Rooms.LOGY + .030 + lift, Rooms.SAWLINE - .030 }, -1); left = Near1(new[] { o.U + .066, Rooms.LOGY + .030 + lift, Rooms.SAWLINE - .030 }, 1); return true; }
                case "file": right = Near1(Along1(c.File, -.018), -1); left = Near1(Along1(c.File, .076), 1); return true;
            }
            if (o.At.Place.StartsWith("bin") && o == c.By && c.Now == Sawsteps.Put && c.T < .8) { Woven last = null; foreach (var b in c.Boards) if (b.At == Rests.Shelf && b.Near < 1) last = b; if (last != null) { right = Near1(new[] { last.U - cs * .040, last.Y - .020, last.W }, -1); left = Near1(new[] { last.U + cs * .040, last.Y + .020, last.W }, 1); return true; } } return false;
        }
    }
}
