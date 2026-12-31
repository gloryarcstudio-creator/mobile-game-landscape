// Step U1213: a birthday (Core/Birthdays tells whose and when). Friends and those of the house come to the yard before the house, children among them; one brings a cake with burning candles, the others
// flowers, balloons, parcels tied with ribbon. Between two birch posts hangs a string of little flags. They go round in a ring to the old song «Каравай», the one it is all about in a wreath in the
// middle, then stand round the table; the candles are blown out, everybody cheers, and each gets a slice of the cake on a plate. What is left stands there for a while longer.
// Whoever has work takes the hour off. Where the house has no yard they meet on the nearest free lawn.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class BirthdayFeast : Gathering
    {
        public const int MOST = 6, LEAST = 2, KIDS = 2, SLICES = 8;                             // the guests, so many of them children where a grown-up has the birthday; the cake's slices, a candle on each
        public const double PATIENCE = 45, LINGER = 45, GIVING = 1.2, BEAT = .30, SINGS = 56 * BEAT, BLOWS = 5.0, CAKE = 8.6, PASSES = .45, EATS = 13, BOWS = 1.8;      // seconds
        const double WIDE = .74, KEEP = .25, BACK = .27, CLOSE = .215, HOLD = .200, AHEAD = .135;      // the table by the housewarming's; nobody goes nearer to its middle; where the one behind it stands, and while blowing; how high and how far before them they hold a thing
        public const double POST = .50, POSTV = 1.02, HIGH = 1.16;                              // the posts: how far from the middle, how far before the house, by the housewarming's
        public enum Gift { Cake, Flowers, Balloons, Parcel, Parcel2, Small }
        static readonly int[] KINDS = { 0, 3, 2, 1, 4, 5 };                                      // the first guest brings the cake
        // by what they bring: where they wait, from where they put it down, and where
        static readonly double[][] SPOT = { new[] { .09, 1.90 }, new[] { -.32, 1.66 }, new[] { .56, 1.50 }, new[] { .44, 1.80 }, new[] { -.56, 1.42 }, new[] { -.22, 1.90 } }, FROM = { new[] { .09, 1.76 }, new[] { -.36, 1.34 }, new[] { .58, 1.28 }, new[] { .62, 1.46 }, new[] { -.58, 1.46 }, new[] { -.20, 1.26 } },
            DOWN = { new[] { MIDDLE, Herds.HWTABLE + .001, RV }, new[] { -.45, 0, 1.11 }, new[] { MIDDLE + POST, .40, POSTV + .022 }, new[] { .72, 0, 1.18 }, new[] { -.64, 0, 1.20 }, new[] { -.30, 0, 1.02 } };
        static readonly string[] BRINGS = { "несёт торт со свечами", "несёт цветы на день рождения", "несёт воздушные шары", "несёт подарок на день рождения", "несёт подарок на день рождения", "несёт подарок на день рождения" };
        // the song: its tune (pitch, beats), where each line begins (beats) and its words, as children have always sung them
        static readonly double[] TUNE = { 587, 1, 784, 1, 784, 1, 740, 1, 784, 1, 880, 1, 988, 2, 988, 1, 880, 1, 784, 1, 740, 1, 659, 1, 740, 1, 784, 2, 784, 1, 880, 1, 988, 1, 1175, 3, 784, 1, 659, 1, 587, 1, 494, 3, 587, 1, 740, 1, 880, 1, 988, 3, 988, 1, 880, 1, 784, 1, 740, 3, 587, 1, 784, 1, 784, 1, 740, 1, 784, 1, 880, 1, 988, 2, 988, 1, 880, 1, 784, 1, 740, 1, 659, 1, 740, 1, 784, 2 };
        static readonly int[] LINES = { 0, 16, 22, 28, 34, 40, 56 };
        static readonly string[] WORDS = { "Как на день рожденья испекли мы каравай!", "Вот такой вышины!", "Вот такой нижины!", "Вот такой ширины!", "Вот такой ужины!", "Каравай, каравай, кого хочешь выбирай!" };

        public sealed class Present { public Gift Kind; public Actor By; public string At = "hand"; public double X, Y, Z, Yaw, T; internal double fx, fy, fz, fyaw; }      // At: hand, move, down
        public sealed class Slice { public Actor By; public double T, Left = 1; public double X, Y, Z, Yaw; }      // T: since it left the cake (before: < 0); Left: what is not eaten yet
        public readonly List<Present> Presents = new List<Present>(); public readonly List<Slice> Slices = new List<Slice>(); public Actor Star;
        public readonly List<double[]> Flames = new List<double[]>(); readonly Points wisps;      // x, y, z, size: the candles that burn; the smoke of those that have just gone out
        public override string Title => "День рождения"; public int Count; public int StarK = -1; public bool StarKid;
        public Birthdays Calendar; public Lifestory Lives; public Func<Folk.Person, Building> Home = f => null; public Func<bool> Ready;      // Ready: the player is there to see it (null: always)
        public event Action<int, bool> Kept;                                                     // it was held: whose
        public readonly Part Posts, Flags, Table, Dish, Wedges, Candles, Flowers, Balloons, Parcels, Boxes, Plates, Spoons, Wreath, Stool; readonly Light glow; readonly Kids kids;
        double look, grown, turn, spin, r, sang; int note; bool dances, inside, sung; readonly double[] arc = new double[MOST + 2]; double candle; int blown;

        protected override string Hook => "birthday";
        public BirthdayFeast(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids) : base(land, lands, sites, folk, 1213)
        {
            this.kids = kids; if (kids != null) kids.Invited = h => St != "off" && St != "after" && Of(h) != null; Posts = NewPart("own_hw_post", 2, true); Flags = NewPart("own_bd_flags", 1, true); Table = NewPart("own_hw_table", 1, true); Stool = NewPart("own_bd_step", 1, true); Dish = NewPart("own_bd_stand", 1, true); Wedges = NewPart("own_bd_wedge", SLICES, true); Candles = NewPart("own_bd_candle", SLICES, false); Flowers = NewPart("own_hw_flowers", 1, true); Balloons = NewPart("own_bd_balloons", 1, true); Parcels = NewPart("own_bd_parcel", 2, true); Boxes = NewPart("own_bd_box", 2, true); Plates = NewPart("own_bd_plate", MOST + 1, true); Spoons = NewPart("own_bd_spoon", MOST + 1, false); Wreath = NewPart("rs_wr_ring", 1, true); glow = NewLight(0xffb45a, false); glow.Far = 1.7; wisps = NewPoints(SLICES * 3, .05); wisps.Close = true;
        }

        // ---- it begins
        // whoever has no load and no errand, at work or not: on such a day they take an hour off
        bool Able(Folk.Person f) => !f.Away && f.State == "idle" && f.CarryR == null && !f.Load && f.JobKind == null && !f.Rest && !f.Hw && !f.Ham && !(folk.SceneHolds != null && folk.SceneHolds(f));
        string Called(int k, bool kid) => kid ? Doings.KidName(k) : Folk.Name(k);
        void Waits(double dt)
        {
            if (Calendar == null || (look -= dt) > 0) return; if (!Calendar.Due(out int k, out bool kid) || Wet > .15 || Ready != null && !Ready()) { look = 1; return; } look = 2; if (!Begin(k, kid) && !kid && k < folk.People.Count && !Able(folk.People[k])) look = .1;
        }
        // the party of the k-th resident or child; false: not now
        public bool Begin(int k, bool kid)
        {
            Folk.Person f = null; Kids.Kid h = null; if (kid) { h = kids?.List.Find(q => q.K == k); if (h == null || !kids.Idle(h) || EveNow > .7) return false; } else { if (k >= folk.People.Count) return false; f = folk.People[k]; if (!Able(f)) return false; }
            double x = kid ? h.X : f.X, z = kid ? h.Z : f.Z; var b = kid ? h.B : Home(f); if (b != null && (!b.Done || Construction.Stilt(b) || lands.Hidden(land.Idx(b.I, b.J)))) b = null;
            // before the house if its yard is level, else on the nearest lawn, else before the house all the same
            int side = b == null ? -1 : Side(b, true), i = 0, j = 0; if (side < 0 && !Clearing(x, z, 9, out i, out j)) { side = b == null ? -1 : Side(b); if (side < 0 && (sites.Hall == null || !Clearing(sites.Hall.I + 1, sites.Hall.J + 1, 12, out i, out j))) return false; } if (side >= 0) { i = b.I; j = b.J; } else b = null;
            Yards(i, j, Math.Max(0, side), out int ai, out int aj, out int ei, out int ej); int a = land.Idx(ai, aj), e = land.Idx(ei, ej), high = land.Heights[a]; double mx = (ai + ei + 1) / 2.0, mz = (aj + ej + 1) / 2.0;
            List<int> Way(Folk.Person p, int goal) { var way = folk.PathTo(folk.CellOf(p), goal, 60); return way == null || way.Count > 60 || way.Count > 0 && way[way.Count - 1] != goal ? null : way; } var mine = kid ? null : Way(f, e); if (!kid && mine == null) return false;

            // who is asked: friends, those of the house, then whoever is near
            var home = kid ? h.B : Home(f); var friends = Lives?.Friends(k, kid) ?? new List<int>(); var near = new List<(double d, int n, Folk.Person f, Kids.Kid h)>(); int n = 0; foreach (var p in folk.People) { n++; if (p == f) continue; bool close = !kid && friends.Contains(n - 1) || home != null && Home(p) == home; double d = Hyp(p.X - mx, p.Z - mz); if (d < (close ? 34 : 24) && (close ? Able(p) : folk.SceneFree(p))) near.Add((d - (close ? 100 : 0), n, p, null)); }
            var young = new List<(double d, int n, Folk.Person f, Kids.Kid h)>(); if (kids != null && EveNow < .7) foreach (var q in kids.List) { n++; if (q == h || !kids.Idle(q)) continue; double d = Hyp(q.X - mx, q.Z - mz); if (d < 24) young.Add((d - (kid && friends.Contains(q.K) || q.B == home ? 100 : 0), n, null, q)); }
            near.Sort((p, q) => p.d != q.d ? p.d.CompareTo(q.d) : p.n.CompareTo(q.n)); young.Sort((p, q) => p.d != q.d ? p.d.CompareTo(q.d) : p.n.CompareTo(q.n)); int most = Math.Min(MOST, Math.Max(LEAST, (folk.People.Count + 1) / 2)), small = Math.Min(young.Count, kid ? most - 2 : Math.Min(KIDS, most / 3)), asked = 0;
            Actors.Clear(); Presents.Clear(); Slices.Clear(); var ways = new List<List<int>>(); Star = new Actor { F = f, H = h, Host = true, K = -1 }; Actors.Add(Star); ways.Add(mine);
            foreach (var p in near) { if (Actors.Count > most - small || asked++ >= 16) break; int kind = KINDS[Actors.Count - 1]; var way = Way(p.f, SPOT[kind][0] < 0 ? a : e); if (way == null) continue; Actors.Add(new Actor { F = p.f, K = kind }); ways.Add(way); }
            if (Actors.Count < 2) { Actors.Clear(); Star = null; return false; } int elders = Actors.Count; if (kid && !kids.Invite(h, e)) { Actors.Clear(); Star = null; return false; }
            foreach (var p in young) { if (Actors.Count > most || Actors.Count - elders >= Math.Max(small, 1)) break; int kind = KINDS[Actors.Count - 1]; if (!kids.Invite(p.h, SPOT[kind][0] < 0 ? a : e)) continue; Actors.Add(new Actor { H = p.h, K = kind }); ways.Add(null); }
            if (Actors.Count < LEAST + 1) { Actors.Clear(); Star = null; return false; }
            House = b; F = f; StarK = k; StarKid = kid; dances = inside = sung = greeted = false; thanks = 0; Settle(i, j, Math.Max(0, side), high, b != null, b != null ? Deck(b) : 0); St = "go"; U = W = 0; Dur = 1; K++; grown = turn = spin = nearer = lean = candle = 0; note = blown = eaten = 0; Message = "";
            string name = Called(k, kid); Whose = name + (kid ? " зовёт друзей на торт" : " собирает друзей"); for (int q = 0; q < Actors.Count; q++) { var o = Actors[q]; if (!o.Host) Presents.Add(new Present { Kind = (Gift)o.K, By = o }); if (o.H != null) continue; if (ways[q].Count > 0) folk.Send(o.F, ways[q], Hook); else Come(o); } return true;
        }
        public override bool Arrive(Folk.Person f) { if (f.Next != Hook) return false; f.State = "idle"; f.Next = "idle"; f.Wait = 99; if (Of(f) is Actor a) Come(a); return true; }

        // nearer to the table when the candles are blown out
        public override void Middle(out double x, out double y, out double z, out double turn) { double k = SStep(0, 1, nearer); Out(MIDDLE + .05 * (1 - k), 1.26 + .10 * k, out x, out z); y = y0 + .42 - .05 * k; turn = dir; }
        public override double Broad => .94 - .42 * SStep(0, 1, nearer); double nearer;

        // ---- on their feet
        // to a place, but not through the table: round it where it stands in the way
        bool Walk(Actor a, double u, double v, double dt, double pace = PACE)
        {
            double x = a.U - MIDDLE, z = a.V - RV, tx = u - MIDDLE, tz = v - RV, dx = tx - x, dz = tz - z, l = dx * dx + dz * dz, q = l < 1e-9 ? 0 : Math.Max(0, Math.Min(1, -(x * dx + z * dz) / l)), near = Hyp(x + dx * q, z + dz * q); if (near > KEEP - .015 || q <= 0 || q >= 1) return Go(a, u, v, dt, pace);
            double at = Math.Atan2(x, z), way = Wrap(Math.Atan2(tx, tz) - at), r0 = Math.Max(KEEP + .05, Math.Min(Hyp(x, z), .42)), to = at + Math.Sign(way == 0 ? 1 : way) * Math.Min(.45, Math.Abs(way)); Go(a, MIDDLE + r0 * Math.Sin(to), RV + r0 * Math.Cos(to), dt, pace); return false;
        }
        // the child whose day it is stands on a footstool behind the table
        protected override double Lift(double u, double v) => Math.Max(base.Lift(u, v), StarKid && grown > .5 ? Herds.BDSTEP * SStep(0, 1, (.135 - Hyp(u - MIDDLE, v - RV + BACK)) / .060) : 0);
        double Pace(Actor a) => a.H != null ? PACE * 1.15 : PACE;

        public override void Update(double dt, double t)
        {
            Hide(); Board = null; Flames.Clear(); wisps.N = 0; glow.On = false; clock += dt; if (St == "off") { Waits(dt); return; } Clear(dt); U += dt; nearer += ((St == "cake" || St == "slices" ? 1 : 0) - nearer) * Math.Min(1, dt * .9); if (House != null && (!House.Done || !sites.List.Contains(House))) { Over(); St = "off"; House = null; Presents.Clear(); Slices.Clear(); C = left = -1; return; }
            if (St == "after") { grown = U < LINGER ? 1 : Math.Max(0, 1 - (U - LINGER) / .8); Shows(t, dt); if (grown <= 0) { St = "off"; House = null; Presents.Clear(); Slices.Clear(); C = left = -1; } return; }
            for (int k = Actors.Count - 1; k >= 0; k--)
            {
                var a = Actors[k]; a.T += dt; if (a.H != null) { if (a.St == "way" && a.H.St == Kids.GUEST) Come(a); if (a.H.Ok && Kids.Asked(a.H)) continue; } else if (folk.People.Contains(a.F) && (a.St == "way" ? a.F.Next == Hook : a.F.State == "idle")) continue; Leave(a); if (a.Host) { End(); return; }
            }
            if (Actors.Count < 2) { End(); return; }
            switch (St) { case "go": Gathers(dt); break; case "gifts": Gives(dt); break; case "ring": Rings(dt); break; case "cake": Blows(dt); break; case "slices": Eats(dt); break; case "bow": Bows(dt); break; }
            if (St == "off" || St == "after") return; if (Actors.Exists(a => a.St != "way")) grown = Math.Min(1, grown + dt / .7); foreach (var p in Presents) Carried(p, dt); Shows(t, dt);
        }
        void Leave(Actor a) { Actors.Remove(a); Presents.RemoveAll(p => p.By == a && p.At == "hand"); Slices.RemoveAll(s => s.By == a); Frees(a, .2, .8); }
        void Frees(Actor a, double from, double to) { if (a.H != null) { a.H.Hop = 0; return; } a.F.Hw = false; a.F.SitY = 0; Free(a.F, from, to); }      // a child goes home by itself: it is asked no longer
        void Over() { foreach (var a in Actors) Frees(a, .2, 1.4); Actors.Clear(); Star = null; F = null; }
        void End() { Over(); Slices.RemoveAll(s => s.T >= 0); if (sung) Next("after", 0); else { St = "off"; House = null; Presents.Clear(); Slices.Clear(); C = left = -1; look = 20; } }

        // they come one by one to their places; the one it is all about stands behind the table
        void Gathers(double dt)
        {
            bool all = true; W += dt; foreach (var a in Actors)
            {
                if (a.St == "way") { all = false; continue; } double u = a.Host ? MIDDLE : SPOT[a.K][0], v = a.Host ? RV - BACK : SPOT[a.K][1];
                if (a.St == "come") { all = false; if (Walk(a, u, v, dt, Pace(a))) { a.St = "here"; a.T = 0; } } else if (a.Host) Turned(a, 0, dt); else Look(a, MIDDLE, RV - BACK, dt); Stand(a);
            }
            if (!all && W > PATIENCE) { if (Star.St != "here" || !Presents.Exists(p => p.Kind == Gift.Cake && p.By.St != "way")) { End(); return; } foreach (var a in Actors.FindAll(q => q.St == "way")) Leave(a); if (Actors.Count < 3) { End(); return; } all = Actors.TrueForAll(q => q.St == "here"); } if (!all) return;
            Next("gifts", 1); Count++; folk.ChronOnce("bd1"); Calendar?.Keep(StarK, StarKid); Message = Called(StarK, StarKid) + " празднует день рождения"; Say(Message); double[] f = { 523, 659, 784 }; for (int k = 0; k < f.Length; k++) Beep(f[k], .18, .016, "triangle", 0, k * .12); foreach (var a in Actors) a.T = 0;
        }

        // the presents all at once, the cake last
        void Gives(double dt)
        {
            bool others = false, all = true; foreach (var p in Presents) if (p.Kind != Gift.Cake && p.At != "down") others = true; foreach (var a in Actors)
            {
                if (a.Host) { var c = Presents.Find(q => q.By.St == "give" || q.By.St == "step"); if (c != null) Look(a, c.By.U, c.By.V, dt); else Turned(a, 0, dt); Stand(a); continue; }
                var p = Presents.Find(q => q.By == a); bool cake = a.K == 0; if (a.St == "here" && p != null && p.At == "hand" && (!cake || !others) && a.T > .25 * a.K) { a.St = "step"; a.T = 0; }
                if (a.St == "step") { if (Walk(a, FROM[a.K][0], FROM[a.K][1], dt, Pace(a))) { a.St = "give"; a.T = 0; } }
                else if (a.St == "give")
                {
                    Look(a, DOWN[a.K][0], DOWN[a.K][2], dt); if (a.T > .3 && p != null && p.At == "hand") { p.At = "move"; p.T = 0; p.fx = p.X; p.fy = p.Y; p.fz = p.Z; p.fyaw = p.Yaw; } if (a.T > GIVING) { a.St = "back"; a.T = 0; Beep(cake ? 784 : 587 + 49 * a.K, .12, .010, "triangle"); }
                }
                else if (a.St == "back") { if (Walk(a, SPOT[a.K][0], SPOT[a.K][1], dt, Pace(a))) { a.St = "done"; a.T = 0; } } else Look(a, MIDDLE, RV - BACK, dt);
                if (a.St != "done" && (a.St != "back" || !cake)) all = false; Stand(a);
            }
            if (!all) return; Next("ring", SINGS); var ring = Actors.FindAll(a => !a.Host); inside = Span(ring) >= 4.4; if (!inside) ring.Add(Star); ring.Sort((a, b) => Around(a).CompareTo(Around(b))); double sum = Span(ring), at = 0; for (int k = 0; k < ring.Count; k++) { ring[k].K = 10 + k; at += k == 0 ? 0 : (Arm(ring[k - 1]) + Arm(ring[k])) / (2 * sum) * 2 * Math.PI; arc[k] = at; } if (inside) Star.K = -1; ringed = ring.Count;
            r = Math.Max(.32, Math.Min(.46, sum * .086)); turn = Math.Atan2(ring[0].U - MIDDLE, ring[0].V - RV); spin = 0; note = 0; sang = 0; dances = false; foreach (var a in Actors) { a.St = "ring"; a.T = 0; }
        }
        int ringed; static double Arm(Actor a) => a.H != null ? .60 : 1; static double Span(List<Actor> l) { double o = 0; foreach (var a in l) o += Arm(a); return o; }
        double Around(Actor a) { double w = Math.Atan2(a.U - MIDDLE, a.V - RV); return w < 0 ? w + 2 * Math.PI : w; }

        // ---- «Каравай»
        public bool Dancing => St == "ring" && dances; int Line => Dancing ? Math.Max(0, Array.FindLastIndex(LINES, q => U >= q * BEAT)) : -1;
        public override string Words => thanks > 0 ? THANKS : Dancing && Line < WORDS.Length ? WORDS[Line] : "";
        // step U1214: the player may congratulate too, once, while the cake is eaten: they jump for joy and give thanks
        public const string THANKS = "Спасибо, что пришли!"; public const double JOY = 2.2, THANKED = 3.4; double thanks; bool greeted;
        public bool Greets => !greeted && St == "slices" && U > .4 && U < EATS - THANKED; public event Action<int, bool> Greeted;
        public void Greet() { if (!Greets) return; greeted = true; thanks = THANKED; Joy(); Greeted?.Invoke(StarK, StarKid); }
        void Joy() { Out(MIDDLE, RV, out double x, out double z); folk.Cheer(x, y0 + .52, z); double[] f = { 523, 659, 784, 1047 }; for (int k = 0; k < f.Length; k++) Beep(f[k], k == 3 ? .5 : .16, .020, "triangle", 0, k * .12); }
        // how far a line's move is made: it comes at its beginning and goes at its end
        double Move(int line) { double from = LINES[line] * BEAT, to = LINES[line + 1] * BEAT; return SStep(from, from + .55, U) * (1 - SStep(to - .30, to + .10, U)); }
        double Up => Dancing ? Move(1) : 0; double Low => Dancing ? Move(2) : 0;
        void Rings(double dt)
        {
            double wide = dances ? r + .075 * Move(3) - (inside ? .035 : .05) * Move(4) : r; bool ready = true; foreach (var a in Actors)
            {
                bool star = a.K < 10; double w = star ? Math.PI : turn + arc[a.K - 10], u = MIDDLE + (star ? .235 : wide) * Math.Sin(w), v = RV + (star ? .235 : wide) * Math.Cos(w); if (!dances) { if (Hyp(u - a.U, v - a.V) > .02) ready &= Walk(a, u, v, dt, Pace(a)); else if (star) Turned(a, 0, dt); else Look(a, MIDDLE, RV, dt); }
                else { a.U += (u - a.U) * Math.Min(1, dt * 12); a.V += (v - a.V) * Math.Min(1, dt * 12); if (star) Turned(a, .5 * Math.Sin(U * .9), dt, 4); else Look(a, MIDDLE, RV, dt); }
                bool goes = dances && (Line == 0 || Line == 5); double hop = !dances || Reduced ? 0 : goes ? Math.Abs(Math.Sin(U * Math.PI / BEAT / 2)) * (star ? .018 : .030) : .02 * Up * Math.Abs(Math.Sin(U * Math.PI / BEAT / 2)); Stand(a, hop - .075 * (a.H != null ? CHILD : 1) * Low);
            }
            if (!dances) { U = 0; if (ready || Star.T > 12) { dances = true; U = 0; } else return; }
            double way = Line == 0 ? 1 : Line == 5 ? -1 : 0; spin += (way * .62 - spin) * Math.Min(1, dt * 3); turn += spin * dt;
            for (; note + 1 < TUNE.Length && U >= sang * BEAT; note += 2) { Beep(TUNE[note], TUNE[note + 1] * BEAT * .9, .016, "triangle"); if (sang % 2 == 0) { Beep(TUNE[note] / 4, .10, .012, "sine"); Hiss(1800, 900, .05, .005, 1.4); } sang += TUNE[note + 1]; }
            if (U < SINGS) return; dances = false; sung = true; Next("cake", CAKE); Gather();
        }
                // round the table, the side toward the player left open: the one it is all about behind it, the others by turns on both sides
        void Gather()
        {
            var l = Actors.FindAll(a => !a.Host); double Beside(Actor a) => Wrap(Math.Atan2(a.U - MIDDLE, a.V - RV) - Math.PI); l.Sort((a, b) => Beside(a).CompareTo(Beside(b))); int m = l.Count, less = m / 2; Star.K = 20; for (int k = 0; k < m; k++) { bool minus = k < less; int c = minus ? less : m - less, q = minus ? less - 1 - k : k - less; arc[k + 1] = Math.PI + (minus ? -1 : 1) * (c == 1 ? 1.15 : .86 + 1.22 * q / (c - 1)); l[k].K = 21 + k; }
            foreach (var a in Actors) { a.St = "come"; a.T = 0; }
        }
        // each to its place round the table; true: all are there
        bool Stands(double dt, double hops = 0)
        {
            bool all = true; foreach (var a in Actors)
            {
                double w = a.Host ? Math.PI : arc[a.K - 20], far = a.Host ? BACK + (CLOSE - BACK) * lean : a.H != null ? .30 : .34; double u = MIDDLE + far * Math.Sin(w), v = RV + far * Math.Cos(w); if (a.St == "come") { if (Walk(a, u, v, dt, Pace(a))) { a.St = "here"; a.T = 0; } else all = false; } else { a.U += (u - a.U) * Math.Min(1, dt * 6); a.V += (v - a.V) * Math.Min(1, dt * 6); Look(a, MIDDLE, RV, dt); } Stand(a, hops > 0 ? Hop(a) * hops : 0);
            }
            return all;
        }
        double lean;

        // the candles: a wish, a breath, everybody cheers
        void Blows(double dt)
        {
            lean = SStep(BLOWS - 1.2, BLOWS - .3, U) * (1 - SStep(BLOWS + .7, BLOWS + 1.3, U)); double cheer = U > BLOWS + 1 ? 1 : 0; if (!Stands(dt, cheer) && U > 2.6 && Star.T < 9) U = 2.6;
            if (Due(BLOWS - .1, dt)) Hiss(900, 400, .8, .022, .8); for (; blown < SLICES && U >= BLOWS + .07 * blown; blown++) { }
            if (Due(BLOWS + 1, dt)) { Joy(); for (int k = 0; k < 9; k++) Hiss(1500, 1100, .04, .010, 1.2); }
            if (U < CAKE) return; Next("slices", EATS); Kept?.Invoke(StarK, StarKid); Slices.Clear(); var l = Actors.FindAll(a => !a.Host); l.Insert(0, Star); for (int k = 0; k < l.Count; k++) Slices.Add(new Slice { By = l[k], T = -1 - PASSES * k });
        }
        // a slice for each, on a plate; they eat it with a spoon
        const double EATEN = 1.55, FLIES = .8;
        void Eats(double dt)
        {
            thanks = Math.Max(0, thanks - dt); Stands(dt, thanks > THANKED - JOY ? 1 : 0); foreach (var s in Slices)
            {
                double was = s.T; s.T += dt; if (was < 0 && s.T >= 0) { Beep(700 + 40 * Slices.IndexOf(s), .07, .007, "sine", 500); } if (s.T > FLIES + .3) { double q = (s.T - FLIES - .3) / EATEN; s.Left = Math.Max(0, 1 - .18 * Math.Floor(q + .35)); }
            }
            if (U >= EATS) { Next("bow", BOWS); foreach (var a in Actors) a.T = 0; }
        }
        void Bows(double dt) { Stands(dt, 1); if (U >= BOWS) End(); }

        // ---- the things
        double Scale(Actor a) => a.H != null ? .68 : 1;
        void Before(Actor a, double high, double ahead, double[] to) { Drawn(a, out double x, out double y, out double z); double k = Scale(a), s = Math.Sin(a.Rot), c = Math.Cos(a.Rot); to[0] = x + s * ahead * k; to[1] = y + high * k; to[2] = z + c * ahead * k; to[3] = a.Rot; }
        static readonly double[] HELD = { HOLD, HOLD - .040, .235, HOLD - .012, HOLD - .012, HOLD }, OUT = { AHEAD + .015, AHEAD, .105, AHEAD, AHEAD, AHEAD };
        readonly double[] q0 = new double[4];
        void Carried(Present p, double dt)
        {
            p.T += dt; int k = (int)p.Kind; if (p.At == "hand") { Before(p.By, HELD[k], OUT[k], q0); p.X = q0[0]; p.Y = q0[1]; p.Z = q0[2]; p.Yaw = q0[3]; return; } if (p.At != "move") return;
            var d = DOWN[k]; Out(d[0], d[2], out double x, out double z); double y = y0 + d[1], yaw = dir + (k == 1 ? .5 : k == 3 ? -.30 : k == 4 ? .35 : k == 5 ? .15 : 0), q = SStep(0, 1, p.T / .9); p.X = p.fx + (x - p.fx) * q; p.Z = p.fz + (z - p.fz) * q; p.Y = p.fy + (y - p.fy) * q + .03 * Math.Sin(Math.PI * q); p.Yaw = p.fyaw + Wrap(yaw - p.fyaw) * q; if (p.T >= .9) { p.At = "down"; Hiss(700, 400, .08, .007, 1.2); }
        }
        // a slice on its plate before whoever has it; the slice's own middle
        const double MX = .043;
        void Shows(double t, double dt)
        {
            if (grown <= 0) return; double g = Math.Max(.001, SStep(0, 1, grown)), wind = Reduced ? 0 : Math.Sin(t * 1.7) * .06; foreach (int s in new[] { -1, 1 }) { Out(MIDDLE + s * POST, POSTV, out double px, out double pz); Posts.Put(M4.T(px, y0, pz), M4.RY(dir + s * .6), M4.S(1, HIGH * g, 1)); } Out(MIDDLE, POSTV, out double fx, out double fz); Flags.Put(M4.T(fx, y0 + Herds.HWPOST * HIGH * g - .03, fz), M4.RY(dir), M4.RX(wind), M4.S(g, g, g));
            Out(MIDDLE, RV, out double tx, out double tz); Table.Put(M4.T(tx, y0, tz), M4.RY(dir), M4.S(WIDE * g, g, WIDE * g)); Board = new[] { tx, y0, tz }; if (StarKid) { Out(MIDDLE, RV - BACK, out double sx, out double sz); Stool.Put(M4.T(sx, y0, sz), M4.RY(dir), M4.S(g, g, g)); } if (St != "after") candle = Math.Min(1, candle + dt);
            foreach (var p in Presents)
            {
                double q = St == "after" ? g : 1, sz = p.At == "hand" ? Scale(p.By) : p.At == "move" ? Scale(p.By) + (1 - Scale(p.By)) * SStep(0, 1, p.T / .9) : 1; var part = p.Kind == Gift.Flowers ? Flowers : p.Kind == Gift.Balloons ? Balloons : p.Kind == Gift.Parcel || p.Kind == Gift.Small ? Parcels : Boxes; if (p.Kind == Gift.Cake) { Cake(p, q * sz, t); continue; }
                double less = p.Kind == Gift.Small ? .72 : 1, k = q * sz * less; if (p.Kind == Gift.Balloons) { double sway = Reduced ? 0 : Math.Sin(t * 1.1 + .4) * .10; part.Put(M4.T(p.X, p.Y, p.Z), M4.RY(p.Yaw), M4.RX(sway * .7), M4.RZ(sway), M4.S(k, k, k)); } else part.Put(M4.T(p.X, p.Y, p.Z), M4.RY(p.Yaw), M4.S(k, k, k));
            }
            if (Star != null && Star.St != "way") Crown();
        }
        void Cake(Present p, double g, double t)
        {
            Dish.Put(M4.T(p.X, p.Y, p.Z), M4.S(g, g, g)); double top = p.Y + Herds.BDSTAND * g; int gone = 0; for (int k = 0; k < SLICES; k++)
            {
                double way = p.Yaw + (2 * k + 1) * Math.PI / SLICES + Math.PI; var s = k < Slices.Count ? Slices[Slices.Count - 1 - k] : null; if (Slices.Count > 0 && s == null || Slices.Count == 0 && St == "after" && k < eaten) { if (St == "after") gone++; else Wedges.Put(M4.T(p.X, top, p.Z), M4.RY(way), M4.S(g, g, g)); if (St != "after") Candle(k, p, top, way, g, t); continue; }
                if (s == null || s.T < 0) { Wedges.Put(M4.T(p.X, top, p.Z), M4.RY(way), M4.S(g, g, g)); Candle(k, p, top, way, g, t); continue; } eaten = Slices.Count; Served(s, p, top, way);
            }
            if (Flames.Count > 0 && EveNow > .15) { glow.On = true; glow.X = p.X; glow.Y = top + .11; glow.Z = p.Z; glow.Size = .70; glow.Alpha = .42 * EveNow; glow.Power = 1.25 * EveNow * Flames.Count / SLICES; }
        }
        int eaten;
        void Candle(int k, Present p, double top, double yaw, double g, double t)
        {
            double keep = St == "slices" ? 1 - SStep(.1, .7, U) : St == "cake" || St == "go" || St == "gifts" || St == "ring" ? 1 : 0; if (keep <= 0) return; double far = Herds.BDCANDLE * g, x = p.X + Math.Cos(yaw) * far, z = p.Z - Math.Sin(yaw) * far, y = top + Herds.BDCAKE * g; Candles.Put(M4.T(x, y - .004, z), M4.S(g, g * keep, g)); y += Herds.BDTALL * g;
            if (St == "cake" && k < blown || St == "slices") { double e = U - BLOWS - .07 * k; if (St == "cake" && e < 1.5) for (int q = 0; q < 3; q++) { double o = e - q * .16; if (o > 0 && o < 1.1) { double l = .30 * (1 - o / 1.1); wisps.Add(x + .008 * Math.Sin(o * 6 + k), y + .07 * o, z, l, l, l, .5 + .9 * o); } } return; }
            double flick = Reduced ? 1 : 1 + .10 * Math.Sin(t * 11 + k * 2.1) + .06 * Math.Sin(t * 17 + k); if (St == "cake" && U > BLOWS - .1) flick *= .55; Flames.Add(new[] { x, y - .002, z, g * candle * flick });
        }
        void Served(Slice s, Present p, double top, double yaw)
        {
            double k = Scale(s.By), show = SStep(0, .3, s.T) * (1 - SStep(EATS - .5, EATS - .1, U)); if (St != "slices" || show <= 0) return; Before(s.By, .186, .130, q0); s.X = q0[0]; s.Y = q0[1]; s.Z = q0[2]; s.Yaw = q0[3]; double e = SStep(0, 1, s.T / FLIES); Plates.Put(M4.T(s.X, s.Y, s.Z), M4.S(k * show, k * show, k * show));
            if (s.Left > .05) { double x = p.X + (s.X - p.X) * e, z = p.Z + (s.Z - p.Z) * e, y = top + (s.Y + .006 * k - top) * e + .06 * Math.Sin(Math.PI * e), sz = 1 + (k * .92 - 1) * e, turned = yaw + Wrap(s.Yaw + 2.4 - yaw) * e; Wedges.Put(M4.T(x, y, z), M4.RY(turned), M4.T(-MX * sz * e, 0, 0), M4.S(sz * (.25 + .75 * s.Left), sz, sz * (.45 + .55 * s.Left))); }
            if (e < 1) return; Spoon(s, out double ux, out double uy, out double uz, out double up); Spoons.Put(M4.T(ux, uy, uz), M4.RY(s.Yaw + .9), M4.RX(-.25 - .35 * up), M4.S(k, k, k));
        }
        // the spoon goes from the plate to the mouth and back
        void Spoon(Slice s, out double x, out double y, out double z, out double up)
        {
            double q = (s.T - FLIES - .3) / EATEN, c = s.Left > .05 && q > 0 ? q - Math.Floor(q) : 0; up = SStep(.15, .5, c) * (1 - SStep(.68, .95, c)); Drawn(s.By, out double bx, out double by, out double bz); double k = Scale(s.By), sn = Math.Sin(s.By.Rot), co = Math.Cos(s.By.Rot), u = -.062 + .030 * up, v = .215 + (s.By.H != null ? .080 : .105) * up, w = .110 + .012 * up; x = bx + (u * co + w * sn) * k; z = bz + (-u * sn + w * co) * k; y = by + v * k;
        }
        // the wreath of the one it is all about
        void Crown()
        {
            Drawn(Star, out double x, out double y, out double z); double k = Star.H != null ? .76 * Star.H.Grow : 1, high = Star.H != null ? -.05 + .76 * .425 : .425; Wreath.Put(M4.T(x, y + high, z), M4.RY(Star.Rot), M4.RX(.1), M4.S(k, k, k));
        }

        // ---- the card, how they stand, where their hands are
        public string Says(Folk.Person f) => Says(Of(f));
        public string Says(Kids.Kid h) => Says(Of(h));
        string Says(Actor a)
        {
            if (a == null) return null; bool way = a.St == "way"; if (St == "go") return a.Host ? way ? "спешит на свой день рождения" : "ждёт гостей на день рождения" : way ? BRINGS[a.K] : "поздравляет с днём рождения"; if (St == "gifts") return a.Host ? "принимает подарки, сегодня день рождения" : "дарит подарок на день рождения";
            return St == "ring" ? "водит «Каравай» на дне рождения" : St == "cake" ? a.Host ? "задувает свечи на торте" : "ждёт, когда погаснут свечи" : St == "slices" ? "ест праздничный торт" : "радуется празднику";
        }
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) => Pose(Of(f), ref stance, ref hands);
        public void Pose(Kids.Kid h, ref Figure.Stance stance, ref Figure.Hands hands) => Pose(Of(h), ref stance, ref hands);
        void Pose(Actor a, ref Figure.Stance stance, ref Figure.Hands hands)
        {
            if (a == null || a.St == "way") return; stance = Figure.Stance.Stand; hands = Figure.Hands.Down; if (St == "bow" || St == "cake" && U > BLOWS + 1 || St == "ring" && a.K < 10 && Up > .5) hands = Figure.Hands.Up; else if (St == "go" && a.Host && a.St == "here" && Actors.Exists(q => q.St == "come")) hands = Figure.Hands.Wave;
        }
        public void Grasp(Folk.Person f, out Grips.At? right, out Grips.At? left) => Grasp(Of(f), out right, out left);
        public void Grasp(Kids.Kid h, out Grips.At? right, out Grips.At? left) => Grasp(Of(h), out right, out left);
        void Grasp(Actor a, out Grips.At? right, out Grips.At? left)
        {
            right = left = null; if (a == null) return; Drawn(a, out double x, out double y, out double z);
            if (Dancing && a.K >= 10 && U > .1 && U < SINGS - .1)      // hand in hand, up with the crust and down with it
            {
                foreach (int d in new[] { 1, -1 })
                {
                    var o = Actors.Find(q => q.K == 10 + ((a.K - 10 + d) % ringed + ringed) % ringed); if (o == null || o == a) continue; Drawn(o, out double ox, out double oy, out double oz); double mine = a.H != null ? .60 : 1, its = o.H != null ? .60 : 1, k = mine / (mine + its), low = Math.Min(mine, its);
                    double ground = y0 + (.185 + .215 * Up - .085 * Low) * (.35 + .65 * low); Reach(a, x, y, z, x + (ox - x) * k, ground, z + (oz - z) * k, ref right, ref left, .44);
                }
                return;
            }
            double size = Scale(a), s, c; foreach (var p in Presents)
            {
                if (p.By != a || p.At != "hand" && !(p.At == "move" && p.T < .8)) continue; s = Math.Sin(p.Yaw); c = Math.Cos(p.Yaw); if (p.Kind == Gift.Balloons) { Reach(a, x, y, z, p.X, p.Y, p.Z, ref right, ref left, .24); return; }
                double gx = (p.Kind == Gift.Cake ? .078 : p.Kind == Gift.Flowers ? .044 : p.Kind == Gift.Small ? .042 : .056) * size, gy = p.Kind == Gift.Flowers ? .040 * size : -.004; foreach (int e in new[] { -1, 1 }) Reach(a, x, y, z, p.X + c * gx * e, p.Y + gy, p.Z - s * gx * e, ref right, ref left, .30); return;
            }
            if (St != "slices") return; var served = Slices.Find(q => q.By == a); if (served == null || served.T < 0 || U > EATS - .4) return; s = Math.Sin(a.Rot); c = Math.Cos(a.Rot); left = null; right = null;
            if (served.T > FLIES) { Spoon(served, out double sx, out double sy, out double sz, out _); Reach(a, x, y, z, sx, sy, sz, ref right, ref left, .40); } Before(a, .182, .126, q0); Reach(a, x, y, z, q0[0] + c * .046 * size, q0[1], q0[2] - s * .046 * size, ref right, ref left, .40);
        }
    }
}
