// Step U1220 (Core/Horsebarn): who is in the stable that is looked into. The horses eat from their troughs, look round and listen; the foal goes from its mother's milk to the door of the box and back. One of the grown-ups brushes the grey,
// the other forks hay from the stack into whichever trough grows empty and rakes the straw between; a visitor strokes the mare. A child gives the bay an apple, another strokes the foal, one sits on the hayloft. In the evening the grey is in her
// box again and a strap is mended by the light of the lantern.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class HouseLife
    {
        public enum Hay { Rest, Fork, Carry, Tip }
        // a horse: where it stands and which way it looks; Pitch: how far its head is down, Yaw: how far it is turned; Asked: so long it still answers the player;
        // step U1221: Fed: so long ago the player gave it an apple (under 0: it has none), Left: how much of that apple there still is, Side: the way the player stands
        public sealed class Mount { public string Name; public double U, W, Rot, Size = Rooms.RIDESIZE, Pitch = .2, Yaw, Asked, Fed = -1, Left, Side; public bool Eats; internal double ToPitch, ToYaw; }
        public sealed class Barnwork
        {
            public readonly Mount[] Horses = { new Mount { Name = "Ромашка" }, new Mount { Name = "Василёк" }, new Mount { Name = "Тучка" } }; public readonly Mount Foal = new Mount { Name = "Мотылёк", Size = Rooms.FOALSIZE }; public bool Dusk;
            // how full the troughs are; the trip with the fork: what is done, for how long, to which trough; how much hay lies on the fork, how far it is in somebody's hands
            public readonly double[] Full = { .62, .30, .74 }; public Hay Now; public double T, Load, Held; public int To, Tips, Asks; public One Forks { get; internal set; } internal One By; internal bool Tipped;
            public readonly double[] Tip = new double[3], Along = new double[3], Brush = new double[5], Apple = new double[3]; internal readonly double[] At = { 0, .30, .27 }, Dir = { .2, .4, .9 };      // Tip, Along: the fork in the room; At, Dir: in the frame of whoever holds it
            public bool Brushes, Offers; public double Strokes, Treat, Whole; public int Bites, Goal; public double Stays; public bool Walks; public bool Milk => Goal == 0 && !Walks;      // Whole: how much of the apple is left; Goal: where the foal wants to be (GOALS)
        }
        public Barnwork Barn { get; private set; }
        public const double LANEW = .410, PASSW = .055, FORKS = 2.6, TIPS = 1.7, HUNGRY = .36, FORKFUL = .62, TREATING = 9.5, FOALPACE = .17; const string BARNCAT = "спит на тюках сена"; static readonly double[] INGATE = { .520, .410 }, INPASS = { .520, PASSW };
        // the foal: at its mother's flank, at the door, beside her head
        public static readonly double[][] GOALS = { new[] { -1.188, -.128, Math.PI, 13 }, new[] { -1.345, -.215, 0, 10 }, new[] { -1.370, -.350, .85, 6 } };

        void Stalls(out double doorU, out double doorW, bool dusk)
        {
            doorU = INGATE[0]; doorW = P.B - .07; Aisle = LANEW; double half = Math.PI / 2; var c = Barn = new Barnwork { Dusk = dusk, Stays = 7 };
            void Add(string does, double u, double w, double rot, string place, Figure.Hands h, Figure.Stance st = Figure.Stance.Stand, double seat = 0, double fu = double.NaN, double fw = double.NaN, bool child = false, bool grown = true, double beat = 7) => Spots.Add(new Spot { Does = does, U = u, W = w, Rot = rot, Stance = st, Hands = h, Seat = seat, FromU = double.IsNaN(fu) ? u : fu, FromW = double.IsNaN(fw) ? w : fw, Place = place, Child = child, Grown = grown, Beat = beat });
            void Put(Mount h, double[] at) { h.U = at[0]; h.W = at[1]; h.Rot = at[2]; } Put(c.Horses[0], Rooms.MARE); Put(c.Horses[1], Rooms.BAYHORSE); Put(c.Horses[2], dusk ? Rooms.GREYHOME : Rooms.GREYOUT); Put(c.Foal, GOALS[0]); var g = c.Horses[2]; double du = Math.Sin(g.Rot), dw = Math.Cos(g.Rot);
            if (!dusk) Add("чистит Тучку щёткой", Rooms.BRUSHSTOOL[0], Rooms.BRUSHSTOOL[1], Math.Atan2(dw, -du), "brush", Figure.Hands.Hold, Figure.Stance.Stand, Rooms.STOOLY, .950, .060); else Add("чинит уздечку", Rooms.MENDBENCH[0], Rooms.MENDBENCH[1], 0, "mend", Figure.Hands.Hold, Figure.Stance.Sit, Rooms.MENDY, Rooms.MENDBENCH[0], Rooms.MENDBENCH[1] + .120);
            Add("берёт вилы", Rooms.FORKREST[0] + .040, .105, Math.PI, "lean", Figure.Hands.Hold); Add("набирает сено на вилы", Rooms.HAYSTACK[0], Rooms.HAYSTACK[1] + .345, Math.PI, "stack", Figure.Hands.Hold); for (int k = 0; k < 3; k++) Add("кладёт сено в кормушку", Rooms.TROUGHS[k], Rooms.TROUGHW + .165, Math.PI, "feed" + k, Figure.Hands.Hold); Add("сгребает солому", .140, .350, -half, "rake", Figure.Hands.Hold, beat: 5);
            Add("гладит Ромашку", -1.190, .168, 2.2, "visit", Figure.Hands.Hold); Add("угощает Василька яблоком", Rooms.APPLESTOOL[0], Rooms.APPLESTOOL[1], 2.72, "apple", Figure.Hands.Hold, Figure.Stance.Stand, Rooms.STOOLY, Rooms.APPLESTOOL[0], Rooms.APPLESTOOL[1] + .085, true, false);
            Add("гладит жеребёнка", GOALS[1][0], Rooms.BOXFRONT + .090, Math.PI, "foal", Figure.Hands.Hold, child: true, grown: false); Add("болтает ногами на сеновале", .800, Rooms.LOFTW + .004, 0, "loft", Figure.Hands.Knees, Figure.Stance.Sit, Rooms.LOFTY, .800, .040, true, false); Barnlays(0);
        }

        bool Trough(int k) => k < 2 || Barn.Dusk; bool Lacks() { for (int k = 0; k < 3; k++) if (Trough(k) && Barn.Full[k] < HUNGRY) return true; return false; }
        // where one of those who work here is wanted: the first with the brush or the strap, the second with the fork; whoever is alone does both. The fork is taken from its post and brought back there
        string Barnpost(One o) { string post = Barnwork1(o); return post == "brush" || post == "mend" ? Barn.Forks == o ? "lean" : post : Barn.Forks == o ? post : Barn.Forks == null ? "lean" : null; }      // (null: somebody else still has it)
        string Barnwork1(One o)
        {
            var c = Barn; if (c.By == o) return c.Now is Hay.Carry or Hay.Tip ? "feed" + c.To : "stack"; string main = c.Dusk ? "mend" : "brush"; var other = List.Find(x => x != o && !x.Child && !x.Buyer && !x.Leaves); if (other == null) return c.By == null && Lacks() ? "stack" : main;
            return List.IndexOf(o) < List.IndexOf(other) ? main : c.By == null && Lacks() ? "stack" : "rake";
        }
        Spot Barnshift(One o, List<Spot> free) { if (o.Child) return free.Count == 0 ? null : free[rnd.Next(free.Count)]; string post = o.Buyer ? "visit" : Barnpost(o); return free.Find(s => s.Place == post); }
        string Barnwalk(One o, Spot to) => o.Child ? to.Place == "loft" ? "лезет на сеновал" : "бегает по конюшне" : o.Buyer ? "пришёл проведать лошадей" : Barn.By == o && Barn.Now == Hay.Carry ? "несёт сено" : to.Place == "stack" ? "идёт за сеном" : "хлопочет в конюшне";
        // the ways: along the lane before the troughs; past the gate; between the loft and the grey
        void Barnway(One o, double u, double w)
        {
            double fu = o.Off != null ? o.Off.FromU : o.U, fw = o.Off != null ? o.Off.FromW : o.W; o.Way.Clear(); void Go(double x, double z) { var l = o.Way.Count > 0 ? o.Way[o.Way.Count - 1] : new[] { fu, fw }; if (TerraMath.JsHypot(l[0] - x, l[1] - z) > 1e-3) o.Way.Add(new[] { x, z }); } int Zone(double x, double z) => x < .46 ? 0 : z > .30 ? 1 : 2;
            int from = Zone(fu, fw), to = Zone(u, w); if (from == 0 && to == 0) { if (Math.Abs(fu - u) > .03) { Go(fu, LANEW); Go(u, LANEW); } } else { if (from == 0) { Go(fu, LANEW); Go(INGATE[0], INGATE[1]); } if (from == 2) Go(fu, PASSW); if (from == 2 && to != 2 || from != 2 && to == 2) Go(INPASS[0], INPASS[1]); if (from == 2 && to != 2) Go(INGATE[0], INGATE[1]); if (to == 2) Go(u, PASSW); if (to == 0) { Go(INGATE[0], INGATE[1]); Go(u, LANEW); } }
            Go(u, w); if (o.Way.Count == 0) o.Way.Add(new[] { u, w });
        }

        // the player touches a horse: 0 the mare with her foal, 1 the bay, 2 the grey
        public void Hail(int k) { if (Barn == null || k < 0 || k > 2) return; Barn.Horses[k].Asked = 2.4; if (k == 0) Barn.Foal.Asked = 3.1; Barn.Asks++; }

        // step U1221: an apple from the player: it flies up in an arc (FLIES seconds), is bitten three times and chewed, and the horse is glad (GLAD). side: how far it turns to where the player looks from
        public const double FLIES = .75, GLAD = 2.9, FEASTS = 4.6; static readonly double[] BITES = { .95, 1.40, 1.90 }; public int Crunched { get; private set; } public int Glad { get; private set; }
        public bool Feed(int k, double side) { if (Barn == null || k < 0 || k > 2 || Barn.Horses[k].Fed >= 0) return false; var h = Barn.Horses[k]; h.Fed = 0; h.Left = 1; h.Asked = 0; h.Side = Math.Max(-.6, Math.Min(.6, side)); return true; }
        // where the lips of a horse are
        public static double[] Mouth(Mount h) { double y = .080, z = .262, cp = Math.Cos(h.Pitch), sp = Math.Sin(h.Pitch), y1 = (y * cp - z * sp + Stable.HEAD[1]) * h.Size, z1 = y * sp + z * cp, x = z1 * Math.Sin(h.Yaw) * h.Size, f = (z1 * Math.Cos(h.Yaw) + Stable.HEAD[2]) * h.Size, cs = Math.Cos(h.Rot), sn = Math.Sin(h.Rot); return new[] { h.U + x * cs + f * sn, .004 + y1, h.W - x * sn + f * cs }; }
        void Feasts(Mount h, double dt)
        {
            double was = h.Fed, t = h.Fed += dt; h.Eats = false; h.ToYaw = h.Side; for (int q = 0; q < 3; q++) if (was < BITES[q] && t >= BITES[q]) { Crunched++; h.Left = q == 2 ? 0 : .70 - .32 * q; } if (was < GLAD && t >= GLAD) Glad++;
            h.ToPitch = t < FLIES ? .30 : t < BITES[2] ? .34 + .10 * Math.Sin(t * 11) : t < GLAD ? .16 + .06 * Math.Sin(t * 10) : -.16 + .22 * Math.Sin((t - GLAD) * 8.5); if (t >= FEASTS) h.Fed = -1;
        }

        // what goes on without anybody
        void Barnrun(double dt)
        {
            var c = Barn; if (c.By != null && (c.By.Leaves || !List.Contains(c.By))) { c.By = null; c.Now = Hay.Rest; c.T = c.Load = 0; } if (c.Forks != null && (c.Forks.Leaves || !List.Contains(c.Forks))) c.Forks = null;
            var gives = List.Find(x => x.Child && x.Place == "apple"); c.Offers = gives != null; if (gives == null) { c.Treat = 0; c.Whole = 1; } else { double was = c.Treat; c.Treat += c.Horses[1].Fed >= 0 ? 0 : dt; for (int k = 0; k < 3; k++) { double at = 3.0 + .9 * k; if (was < at && c.Treat >= at) { c.Whole = k == 2 ? 0 : .72 - .30 * k; c.Bites++; } } if (c.Treat >= TREATING) { c.Treat = 0; c.Whole = 1; } }
            c.Brushes = List.Exists(x => x.Place == "brush"); if (c.Brushes) c.Strokes += dt;
            for (int k = 0; k < 3; k++)
            {
                var h = c.Horses[k]; double phase = (clock + k * 5.3) % 17, look = Math.Sin(Math.Floor((clock + k * 1.7) / 3.6) * 2.4 + k); h.Eats = false; h.ToPitch = .16 + .10 * Math.Sin(clock * .5 + k * 2); h.ToYaw = .42 * look; bool home = k < 2 || c.Dusk;
                if (h.Fed >= 0) Feasts(h, dt); else if (h.Asked > 0) { h.Asked -= dt; h.ToPitch = -.22 + .10 * Math.Sin(clock * 9); h.ToYaw = 0; } else if (k == 1 && c.Offers && c.Treat < 7.6) { h.ToPitch = c.Treat < 1.1 ? .40 : c.Treat < 5.2 ? .85 : .55 + .05 * Math.Sin(clock * 8); h.ToYaw = -.24; } else if (k == 0 && List.Exists(x => x.Place == "visit")) { h.ToPitch = .80 + .03 * Math.Sin(clock * 1.3); h.ToYaw = -.34; }
                else if (k == 2 && c.Brushes) { h.ToPitch = .34 + .05 * Math.Sin(clock * .9); h.ToYaw = Math.Floor(clock / 7) % 3 == 0 ? -.35 : .05; } else if (home && phase < 9 && c.Full[k] > .03) { h.Eats = true; h.ToPitch = 1.30 + .045 * Math.Sin(clock * 6.5); h.ToYaw = Math.Asin(Math.Max(-.5, Math.Min(.5, (Rooms.TROUGHS[k] - h.U) / .28))); c.Full[k] = Math.Max(0, c.Full[k] - dt * .020); }
                else if (k == 0 && c.Milk) { h.ToPitch = .30; h.ToYaw = -.72; } else if (c.Dusk) { h.ToPitch = .52 + .03 * Math.Sin(clock * .8 + k); h.ToYaw *= .3; } Nod(h, dt);
            }
            Colt(dt);
        }
        static void Nod(Mount h, double dt) { h.Pitch += (h.ToPitch - h.Pitch) * Math.Min(1, dt * 2.6); h.Yaw += (h.ToYaw - h.Yaw) * Math.Min(1, dt * 2.0); }
        // the foal: it turns to where it wants to go, goes there, turns as one stands there
        void Colt(double dt)
        {
            var c = Barn; var f = c.Foal; bool friend = List.Exists(x => x.Child && (x.Place == "foal" || x.At != null && x.At.Place == "foal")); if (friend && c.Goal != 1) { c.Goal = 1; c.Stays = 6; } else if ((c.Stays -= c.Walks ? 0 : dt) < 0 && !(friend && c.Goal == 1)) { int next = c.Dusk ? c.Goal == 0 ? 2 : 0 : (c.Goal + 1) % 3; c.Goal = next; c.Stays = GOALS[next][3]; }
            var g = GOALS[c.Goal]; double du = g[0] - f.U, dw = g[1] - f.W, l = Math.Sqrt(du * du + dw * dw), to = l > .012 ? Math.Atan2(du, dw) : g[2], off = Stroll.Wrap(to - f.Rot); f.Rot = Stroll.Wrap(f.Rot + Math.Max(-1.7 * dt, Math.Min(1.7 * dt, off))); c.Walks = l > .012 || Math.Abs(off) > .12; if (l > .012 && Math.Abs(off) < .6) { double step = Math.Min(l, FOALPACE * dt); f.U += du / l * step; f.W += dw / l * step; }
            if (f.Asked > 0) f.Asked -= dt; if (c.Walks) { f.ToPitch = .12; f.ToYaw = 0; } else if (f.Asked > 0) { f.ToPitch = -.10; f.ToYaw = .3 * Math.Sin(clock * 3); } else if (c.Goal == 0) { f.ToPitch = .42 + .05 * Math.Sin(clock * 5); f.ToYaw = -.72; } else if (friend) { f.ToPitch = .34 + .05 * Math.Sin(clock * 1.7); f.ToYaw = .08 * Math.Sin(clock); } else { f.ToPitch = .12 + .10 * Math.Sin(clock * .7); f.ToYaw = .55 * Math.Sin(Math.Floor(clock / 2.4) * 2.1); } Nod(f, dt);
        }

        void Barntoil(One o, double dt)
        {
            var c = Barn; if (!o.Settled || o.Child) return; string place = o.At.Place; o.Stays = 9; if (o.Buyer) { o.Asks += dt; if (o.Asks > 15) o.Gone = true; return; } if (place == "lean")
            {
                bool takes = Barnwork1(o) is not ("brush" or "mend"); o.Does = takes ? "берёт вилы" : "ставит вилы на место"; if (takes && c.Forks == null) c.Forks = o; else if (!takes && c.Forks == o) c.Forks = null; if (takes ? c.Forks != o || c.Held > .95 : c.Forks != null || c.Held < .4) Choose(o); return;
            }
            if (Barnpost(o) != place) { Choose(o); return; } if (place == "stack")
            {
                if (c.By == null) { c.By = o; c.Now = Hay.Fork; c.T = 0; c.Load = 0; } if (c.Held < .95) return; c.T += dt; c.Load = Soft((c.T - .9) / .5); if (c.T < FORKS) return; int low = 0; for (int k = 1; k < 3; k++) if (Trough(k) && c.Full[k] < c.Full[low]) low = k; c.To = low; c.Now = Hay.Carry; c.T = 0; Choose(o);
            }
            else if (place == "feed" + c.To && c.By == o)
            {
                if (c.Now == Hay.Carry) { c.Now = Hay.Tip; c.T = 0; c.Tipped = false; } c.T += dt; c.Load = 1 - Soft((c.T - .7) / .4); if (!c.Tipped && c.T > .9) { c.Tipped = true; c.Tips++; } if (c.Tipped) c.Full[c.To] = Math.Min(1, c.Full[c.To] + dt * FORKFUL / (TIPS - .9)); if (c.T >= TIPS) { c.By = null; c.Now = Hay.Rest; c.T = c.Load = 0; Choose(o); }
            }
        }

        // where the fork, the brush and the apple are just now
        void Barnlays(double dt)
        {
            var c = Barn; var o = c.Forks; c.Held = Math.Max(0, Math.Min(1, c.Held + (o != null ? dt : -dt) * 2.4)); if (o != null)
            {
                string at = o.Place; double[] to, way; if (at == "stack" && c.Now == Hay.Fork && c.T < 1.15) { double dig = Soft(c.T / .5); to = new[] { .020, .150 - .030 * dig, .240 + .070 * dig }; way = new[] { .30, -.42, .90 }; } else if (at.StartsWith("feed") && c.Now == Hay.Tip && c.T > .25 && c.T < 1.25) { to = new[] { .010, .235, .165 }; way = new[] { .36, -.50, .80 }; }
                else if (at == "rake") { double pull = .5 - .5 * Math.Cos(clock * 2.6); to = new[] { .050, .014 + .012 * Math.Max(0, -Math.Sin(clock * 2.6)), .290 - .090 * pull }; way = new[] { .40, -.66, .66 }; } else { to = new[] { .012, .345, .280 }; way = new[] { .30, .36, .90 }; }
                double k = dt <= 0 ? 1 : Math.Min(1, dt * 5.5); for (int q = 0; q < 3; q++) { c.At[q] += (to[q] - c.At[q]) * k; c.Dir[q] += (way[q] - c.Dir[q]) * k; }
            }
            double[] rest = { Rooms.FORKREST[0] - .020, .385, Rooms.FORKREST[1] - .026 }, up = Sculpt.Unit(new[] { -.050, 1, -.075 }); double s = Soft(c.Held); double[] tip = rest, dir = up; if (o != null) { double cs = Math.Cos(o.Rot), sn = Math.Sin(o.Rot); double[] Out(double[] v) => new[] { v[0] * cs + v[2] * sn, v[1], -v[0] * sn + v[2] * cs }; var a = Out(c.At); tip = new[] { a[0] + o.U, a[1] + o.Lift, a[2] + o.W }; dir = Out(Sculpt.Unit(c.Dir)); last1 = tip; last2 = dir; } else if (s > 0 && last1 != null) { tip = last1; dir = last2; }
            // it goes to where it is wanted, but never faster than arms can swing it
            void Swing(double[] now, double[] aim, double most) { double far = Math.Sqrt((aim[0] - now[0]) * (aim[0] - now[0]) + (aim[1] - now[1]) * (aim[1] - now[1]) + (aim[2] - now[2]) * (aim[2] - now[2])), part = dt <= 0 || far <= most ? 1 : most / far; for (int q = 0; q < 3; q++) now[q] += (aim[q] - now[q]) * part; }
            Swing(c.Tip, new[] { rest[0] + (tip[0] - rest[0]) * s, rest[1] + (tip[1] - rest[1]) * s, rest[2] + (tip[2] - rest[2]) * s }, dt * 1.35); var d = Sculpt.Unit(new[] { up[0] + (dir[0] - up[0]) * s, up[1] + (dir[1] - up[1]) * s, up[2] + (dir[2] - up[2]) * s }); Swing(c.Along, d, dt * 6); d = Sculpt.Unit(c.Along); for (int q = 0; q < 3; q++) c.Along[q] = d[q];
            // the brush goes in rounds over the grey's flank and back, tilted as they are; at rest it lies on the ledge of the loft's post
            var g = c.Horses[2]; if (!c.Dusk) { double du = Math.Sin(g.Rot), dw = Math.Cos(g.Rot), a = c.Strokes * 3.1, along = .035 + .075 * Math.Sin(c.Strokes * .31) + .030 * Math.Sin(a), over = .5 + .5 * Math.Cos(a), high = .345 + .068 * over, wide = .096 - .050 * over * over; c.Brush[4] = 1.05 * over * over; c.Brush[0] = g.U + along * du - wide * dw; c.Brush[1] = high; c.Brush[2] = g.W + along * dw + wide * du; c.Brush[3] = Math.Atan2(-dw, du); }
            var child = List.Find(x => x.Child && x.Place == "apple"); if (child != null) { double r = Soft((c.Treat - .4) / .9) * (1 - Soft((c.Treat - 6.0) / .8)); double[] low1 = { child.U + .055 * Math.Sin(child.Rot), child.Lift + .135, child.W + .055 * Math.Cos(child.Rot) }, high1 = { -.684, .283, .180 }; for (int q = 0; q < 3; q++) c.Apple[q] = low1[q] + (high1[q] - low1[q]) * r; }
        }
        double[] last1, last2;

        bool Barngrips(One o, double t, out Grips.At right, out Grips.At left)
        {
            right = left = default; var c = Barn; double cs = Math.Cos(o.Rot), sn = Math.Sin(o.Rot), size = o.Child ? .6 : 1; Grips.At Local(double u, double y, double w) { double du = u - o.U, dw = w - o.W; return new Grips.At((du * cs - dw * sn) / size, (y - o.Lift) / size, (du * sn + dw * cs) / size); }
            if (o == c.Forks && c.Held > .3) { Grips.At On(double back) => Local(c.Tip[0] - c.Along[0] * back, c.Tip[1] - c.Along[1] * back, c.Tip[2] - c.Along[2] * back); Grips.At Fore(Grips.At h) => h.Z < -.040 ? new Grips.At(h.X, h.Y, -.040) : h; right = Fore(Within(On(.270), -1)); left = Fore(Within(On(.140), 1)); return true; } if (!o.Settled) return false;
            switch (o.At.Place)
            {
                case "brush": right = Within(Local(c.Brush[0] + .018 * Math.Cos(c.Brush[4]) * Math.Sin(c.Brush[3]), c.Brush[1] + .018 * Math.Sin(c.Brush[4]), c.Brush[2] + .018 * Math.Cos(c.Brush[4]) * Math.Cos(c.Brush[3])), -1); left = new Grips.At(.092, .290 + .006 * Math.Sin(t), .100); return true;
                case "visit": right = Within(Local(-1.128, .372 + .022 * Math.Sin(t * 1.7), .108), -1); left = new Grips.At(.086, .110, .020); return true;
                case "apple": right = Within(Local(c.Apple[0], c.Apple[1] - .014, c.Apple[2]), -1); left = new Grips.At(.070, .150, .070); return true;
                case "foal": right = Within(Local(GOALS[1][0] - .012, .276 + .010 * Math.Sin(t * 2.3), .050 + .012 * Math.Cos(t * 2.3)), -1); left = Within(Local(GOALS[1][0] - .055, Rooms.BOXDOOR + .012, Rooms.BOXFRONT + .008), 1); return true;
                case "mend": { double pull = Math.Max(0, Math.Sin(t * 1.9)); right = new Grips.At(-.030 - .050 * pull, .215 + .055 * pull, .130 + .010 * pull); left = new Grips.At(.036, .200, .130); return true; }
            }
            return false;
        }
    }
}
