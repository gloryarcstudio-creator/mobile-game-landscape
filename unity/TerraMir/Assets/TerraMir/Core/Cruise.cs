// Step U1231 «Прогулка под парусом»: from the boat station out to sea and round the shores, in the boat under sail that brings the newcomers (Core/Ferryboat). Up to three residents who have time sit in it already when the
// picture opens; the way (Core/Seaway) leads past what is worth seeing from the water, and at each such place one of them says something about it. The boat waits when another one is in its way, or when the player asks it to.
// In the evening its lantern burns. Runtime/CruisePanel shows it; whoever was aboard stands by the station afterwards.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Cruise : Angling
    {
        public const string KIND = "boats"; public const int SEATS = 3;
        public const double SPEED = 1.10, GAZES = .62, MOST = 190, WITHIN = 7.5, APART = 7, AHEAD = 1.8, AFTER = 4, AROUND = 45;      // cells a second, and so much of it before a sight; what a trip may cost (Seaway); how far off something is still told of; so far apart at least; so long before the nearest point it begins, and after it it ends; from how far the guests are called
        const double DRAUGHT = .060, PATIENCE = 9, LETS = 7;                                   // how deep the boat lies; so long it waits for another one, then for so long it does not look
        static readonly double[][] SEAT = { new[] { -.115, .075, -.110 }, new[] { .115, .075, -.110 }, new[] { 0, .075, .150 } };
        public sealed class Sight { public string Key, Name, Says; public double X, Y, Z, S, Worth, Far; public bool Told; public int Who; }
        public readonly List<Sight> Sights = new List<Sight>();
        public readonly Part Hull, Prow, Sail, Man, Lamp, Flame; public readonly Light Glow, Pool;
        public Func<Folk.Person, Building> Home; public Func<List<double[]>> Posts; public Func<double, double, bool> Before;      // where somebody lives; what lies at anchor: x, z, how far one keeps off; what sails there just now
        public Building Quay { get; private set; } public Sight Now { get; private set; } public List<double[]> Line { get; private set; }
        public double Bx, By, Bz, Yaw, Boom, Heel, S, V, Long; public bool Halts, Waits; public int Trips, Seen;
        double since, held, lets, rip, laps; readonly double[] M = new double[16];

        protected override string Hook => "cruise";
        public Cruise(LandShape land, Lands lands, Construction sites, Folk folk) : base(land, lands, sites, folk, 1231)
        {
            Hull = NewPart("own_ferry_hull", 1, true); Prow = NewPart(Figureheads.Model(0), 1, true); Sail = NewPart("own_ferry_sail", 1, true); Man = NewPart("own_ferry_man", 1, true); Lamp = NewPart("own_stl_lamp", 1, true); Flame = NewPart("rs_wm_core", 1, false, 0xffd27a); Glow = NewLight(0xffa840, false); Glow.Far = 3.6; Glow.Walks = true; Pool = NewLight(0xffb850, true); X = Z = -1e3; Tackle();
        }
        public override bool Holds(Folk.Person f) => f != null && Guests.Contains(f);
        public override bool Takes(int c) => false;
        public bool On => St == "sail" || St == "home"; public bool Over => St == "home";

        // ---- the way
        readonly List<double[]> moors = new List<double[]>();
        bool Open(int c)
        {
            if (!sites.Navigable(c) || land.Obj[c] != 0 || land.Planked(c)) return false; double x = c % land.W + .5, z = c / land.W + .5; foreach (var q in moors) if (Hyp(x - q[0], z - q[1]) < q[2]) return false; return true;
        }
        Seaway sea; double[] Front(Building b) { double r = Rowing.Rot0(b); return new[] { b.I + 1 + 3.2 * Math.Sin(r), b.J + 1 + 3.2 * Math.Cos(r) }; }
        void Survey()
        {
            moors.Clear(); foreach (var b in sites.List) if (b.T == "pier" || b.T == "shipyard") { int q = b.T == "pier" ? sites.PierBerth(b.I, b.J, out _) : -1; if (q >= 0) moors.Add(new[] { q % land.W + .5, q / land.W + .5, 1.7 }); } sea = new Seaway(land, Open, Posts?.Invoke());
        }
        // whether a boat gets out to sea from there
        public bool Can(Building b) { if (b == null || b.T != KIND || !b.Done || b.Ruin) return false; Survey(); var f = Front(b); return sea.Berth(f[0], f[1]) >= 0; }

        public bool Begin(Building b)
        {
            if (On) End(); if (!Can(b)) return false; var f = Front(b); int home = sea.Berth(f[0], f[1]); Call(b); var all = Places(b); var stops = new List<double[]>(); foreach (var p in all) stops.Add(new[] { p.X, p.Z, p.Worth });
            var cells = sea.Loop(home, stops, MOST); Line = cells == null ? null : sea.Line(cells); if (Line == null || Line.Count < 20) { Free(null); return false; } Long = Line[Line.Count - 1][2]; Choose(all);
            Quay = b; S = V = held = lets = since = 0; Now = null; Halts = Waits = false; Seen = 0; Trips++; St = "sail"; U = 0; X = b.I + 1; Z = b.J + 1; C = land.Idx(b.I, b.J); var d = Course(0); Yaw = Math.Atan2(d[0], d[1]); Boom = .3; Heel = 0; Place(0); Seats(0, 0); return true;
        }
        // those who are nearest and have time; whoever lives alone in a scene of another kind is left there
        void Call(Building b)
        {
            Guests.Clear(); var free = new List<(double d, Folk.Person f)>(); foreach (var f in folk.People) { double d = Hyp(f.X - b.I - 1, f.Z - b.J - 1); if (d < AROUND && Comes(f, b.I + 1, b.J + 1, false) && folk.SceneFree(f)) free.Add((d, f)); }
            free.Sort((p, q) => p.d != q.d ? p.d.CompareTo(q.d) : folk.People.IndexOf(p.f).CompareTo(folk.People.IndexOf(q.f))); for (int k = 0; k < free.Count && k < SEATS; k++) { var f = free[k].f; f.Path = null; f.State = "idle"; f.Next = "idle"; f.Wait = 99; Guests.Add(f); }
        }

        // ---- what there is to see
        static readonly Dictionary<string, (double worth, string says)> TALES = new Dictionary<string, (double, string)>
        {
            { "light", (3, "По его огню лодки находят дорогу домой даже в туман.") }, { "hall", (2.4, "Здесь всё начиналось: первые пятеро сошли на берег и развели костёр.") }, { "pier", (2, "Сюда приходит торговый корабль. Дети первыми замечают его парус.") }, { "shipyard", (2, "Здесь строят корабли для дальних походов. Пахнет смолой и стружкой.") },
            { "teahouse", (2, "Самовар уже кипит. Вернёмся и сразу туда!") }, { "windmill", (2, "Когда ветер хороший, мельница мелет муку для всей пекарни.") }, { "obs", (2, "Ночью оттуда смотрят на звёзды. Луну видно так близко, будто её можно потрогать.") }, { "nhall", (1.8, "По вечерам там поют и танцуют. Над водой музыку слышно далеко.") },
            { "museum", (1.6, "Там хранят всё, что нашли на островах. После прогулки можно зайти.") }, { "school", (1.5, "Когда ветер с берега, на воде слышно школьный звонок.") }, { "inn", (1.4, "Там останавливаются путники, и у каждого своя история.") }, { "stable", (1.4, "Лошади уже узнают наш парус и поднимают головы.") },
            { "explorer", (1.6, "Оттуда смотрят на острова в подзорную трубу. Может, и нас сейчас видят!") }, { "fisher", (1.2, "Рыбаки выходят на рассвете. К полудню корзины уже полные.") }, { "bayStilt", (1.5, "Дом на сваях! Утром там можно здороваться с рыбами прямо с крыльца.") }, { "bayStilt2", (1.5, "С такой галереи удобно смотреть на закат. И на лодки тоже.") },
            { "market", (1.2, "В базарный день оттуда пахнет яблоками и пряниками.") }, { "bakery", (1.3, "Чувствуете? Хлеб только что из печи.") }, { "farm", (1.2, "Вблизи поле большое, а с воды это просто золотистая полоска.") }, { "mill", (1.6, "Эту мельницу построили ещё до нас. Теперь она снова работает.") }, { "fort", (1.8, "Этим стенам много лет. Они помнят самые первые корабли.") },
            { "tower", (1.6, "С её верхней площадки видно все острова сразу.") }, { "manor", (1.5, "Говорят, раньше оттуда по вечерам доносился рояль.") }, { "terem", (1.6, "Каждый наличник на нём вырезан вручную, ни один не повторяется.") }, { "birdst", (1.4, "Там считают птиц и отмечают, кто когда прилетел.") }, { "portbank", (1.2, "Самое солидное крыльцо на всём берегу.") }, { "pavil", (1.2, "В беседке хорошо переждать дождь или просто посидеть вдвоём.") },
        };
        static readonly string[] SHORES =
        {
            null, "Там пасутся дикие лошади. Иногда они выходят к самой воде.", "На этих скалах живут орлы. Посмотрите повыше, может, один кружит.", "Лес там подходит к самому берегу. Лоси иногда переплывают пролив.", "Дальше от берега начинается снежная долина. Там бродят северные олени.",
            "Слышите? Это ревуны. Значит, джунгли совсем близко.", "Столько птиц сразу больше нигде не увидишь.", "За тем берегом саванна. Там гуляют слоны и жирафы.", "Под водой там коралловый риф. В тихую погоду видно рыбок."
        };
        public const string HOMELY = "А это наш дом! С воды он кажется совсем игрушечным.";
        // who is met on the water and over it, by the notebook of sightings: they are told of between the places
        public static readonly HashSet<string> LIFE = new HashSet<string> { "dolph", "whale", "kln369", "lrb373", "mnt376", "wsh387", "jelly234", "pel275", "gull", "cormorant199", "puffin267", "alb375", "bto406", "kas367", "gsl358", "swan85", "duckling", "goldeneye264", "rgt338", "sail97", "raft233", "vrt468", "grn512", "tern277", "osp283", "heron", "otter118", "loon272", "grebe205", "mooseswim237", "dtp310", "flamingo", "dgn431", "eid362", "whb340", "swim", "boats" };
        public bool Idle => On && !Over && Fishing == Bout.None && Now == null && since > 1.5 && !Sights.Exists(p => !p.Told && p.S - AHEAD - S < 5);      // there is time for somebody else
        public static bool Tells(string type) => TALES.ContainsKey(type); public static string Tale(string type) => TALES[type].says; public static string Shores(int k) => SHORES[k];

        List<Sight> Places(Building station)
        {
            var all = new List<Sight>(); void Add(Building b, string says, double worth, int who) { var o = Evening.Origin(land, b.I, b.J); all.Add(new Sight { Key = b.T, Name = Construction.DisplayName(b), Says = says, X = b.I + 1, Y = o[1] + .5, Z = b.J + 1, Worth = worth, Far = WITHIN, Who = who }); }
            for (int k = 0; k < Guests.Count; k++) if (Home?.Invoke(Guests[k]) is Building own && !all.Exists(p => p.X == own.I + 1 && p.Z == own.J + 1)) { Add(own, HOMELY, 1.6, k); all[all.Count - 1].Name = "Наш дом"; }
            foreach (var b in sites.List) if (b != station && b.Done && !b.Ruin && TALES.TryGetValue(b.T, out var tale) && !lands.Hidden(land.Idx(b.I, b.J)) && !all.Exists(p => p.X == b.I + 1 && p.Z == b.J + 1)) Add(b, tale.says, tale.worth, -1);
            for (int k = 1; k < SHORES.Length; k++) if (lands.LandOpen(k)) { int best = -1; double least = 40; for (int c = 0; c < land.N; c++) if (land.Region[c] == k && land.Heights[c] >= 2) { double d = Hyp(c % land.W + .5 - station.I - 1, c / land.W + .5 - station.J - 1); if (d < least) { least = d; best = c; } } if (best >= 0) all.Add(new Sight { Key = "land" + k, Name = Voyage.LANDS[k].Name, Says = SHORES[k], X = best % land.W + .5, Y = land.StandY(best % land.W + .5, best / land.W + .5) + .5, Z = best / land.W + .5, Worth = 2.3, Far = WITHIN + 1, Who = -1 }); }
            return all;
        }
        // from the way itself: where each of them is nearest and nothing stands before it; the dearest first, and none right after another; of one kind only one
        void Choose(List<Sight> all)
        {
            Sights.Clear(); foreach (var p in all)
            {
                double least = 1e9; if (p.Key.StartsWith("land")) Shore(p); for (int q = 8; q < Line.Count - 8; q += 2) { double d = Hyp(Line[q][0] - p.X, Line[q][1] - p.Z); if (d < least && d < p.Far && Clear(land, Line[q][0], Line[q][1], p)) { least = d; p.S = Line[q][2]; } } if (least > 1e8) p.Worth = 0; else p.Worth -= least * .06;
            }
            all.Sort((a, b) => b.Worth != a.Worth ? b.Worth.CompareTo(a.Worth) : a.S.CompareTo(b.S)); foreach (var p in all) if (p.Worth > 0 && !Sights.Exists(q => Math.Abs(q.S - p.S) < APART || q.Key == p.Key && q.Says == p.Says)) Sights.Add(p);
            Sights.Sort((a, b) => a.S.CompareTo(b.S)); int next = 0; foreach (var p in Sights) if (p.Who < 0) p.Who = Guests.Count == 0 ? -1 : next++ % Guests.Count;
        }
        // of a land its shore where the way comes nearest to it
        void Shore(Sight p)
        {
            int k = p.Key[4] - '0', best = -1; double least = p.Far; for (int q = 8; q < Line.Count - 8; q += 4) { int i0 = (int)Line[q][0], j0 = (int)Line[q][1], r = (int)p.Far; for (int j = Math.Max(0, j0 - r); j <= Math.Min(land.H - 1, j0 + r); j++) for (int i = Math.Max(0, i0 - r); i <= Math.Min(land.W - 1, i0 + r); i++) { int c = land.Idx(i, j); if (land.Region[c] != k || land.Heights[c] < 2) continue; double d = Hyp(i + .5 - Line[q][0], j + .5 - Line[q][1]); if (d < least) { least = d; best = c; } } } if (best < 0) return; p.X = best % land.W + .5; p.Z = best / land.W + .5; p.Y = land.StandY(p.X, p.Z) + .5;
        }
        // the ground does not hide it from the boat
        internal static bool Clear(LandShape land, double x, double z, Sight p)
        {
            double l = Hyp(p.X - x, p.Z - z), y = LandShape.WATER + .7; for (double d = .6; d < l - 1.4; d += .4) { double t = d / l; if (land.StandY(x + (p.X - x) * t, z + (p.Z - z) * t) > y + (p.Y + .3 - y) * t) return false; } return true;
        }

        // ---- somebody fishes from it (Core/Angling), over the side where the sail is not; the others keep their seats
        const double FLOOR = .066; bool away; Folk.Person stood; double sits;      // the boat's floor; stood: who has just laid the cane down and sits down again
        public override bool Crewed => On && !Over && Guests.Count > 0; protected override string Called => "Рыбалка с лодки"; protected override double[] Base => Point(S); protected override double[] Seat => new[] { Bx, Bz }; protected override bool Still => V < .14;
        int Edge => Math.Sin(side - Yaw) > 0 ? 1 : -1; protected override double[] Sides() { double to = (Boom > 0 ? 1 : -1) * Math.PI / 2; return new[] { Yaw + to, Yaw - to }; } protected override Folk.Person Whom(double yaw) => Guests[Math.Min(Edge < 0 ? 0 : 1, Guests.Count - 1)];
        protected override bool Wets(double x, double z) { int i = (int)Math.Floor(x), j = (int)Math.Floor(z); return land.Inb(i, j) && sea.Near[j * land.W + i] != 0; } protected override bool Opens(double x, double z) => sea.Free(x, z); protected override int Near { get { var p = Point(S); int i = (int)Math.Floor(p[0]), j = (int)Math.Floor(p[1]); return land.Inb(i, j) ? sea.Near[j * land.W + i] : 1; } }
        protected override double Dislike(double yaw) => -.45 * Math.Cos(yaw - Yaw);      // from behind, the back of the one who steers fills the picture
        protected override IEnumerable<double[]> Heads() { var man = At(M, Skiffs.FERRYMANS[0], 0, Skiffs.FERRYMANS[2]); yield return new[] { man[0], man[2] }; foreach (var f in Guests) yield return new[] { f.X, f.Z }; }
        protected override void Begun() { away = false; Halts = true; Now = null; } protected override void Laid() { stood = Angler; sits = .6; if (away) Halts = away = false; }
        // the cane is laid down, and they sail on
        public void Away() { away = true; if (Fishing == Bout.None) Halts = away = false; else Lay(); }
        double[] Standing(double[] s, double up) => At(M, s[0] + (Edge * .105 - s[0]) * up, s[1] + (FLOOR - s[1]) * up, s[2] + (.022 - s[2]) * up);
        protected override void Stands(Folk.Person f, double dt)
        {
            var p = Standing(SEAT[Guests.IndexOf(f)], Fishing == Bout.Rise ? Ease01(Bouts / .55) : 1); double turn = Wrap(Aims(p[0], p[2]) - f.Rot); f.X = p[0]; f.Z = p[2]; f.Y = p[1]; f.SitY = p[1] - land.StandY(f.X, f.Z); f.Rot = Wrap(f.Rot + turn * Math.Min(1, dt * 5)); f.RotX = Leans; f.RotZ = 0;
        }

        // ---- the boat
        double[] Point(double s) { double q = Math.Max(0, Math.Min(Line.Count - 1.001, s / Seaway.STEP)); int k = (int)q; double t = q - k; return new[] { Line[k][0] + (Line[k + 1][0] - Line[k][0]) * t, Line[k][1] + (Line[k + 1][1] - Line[k][1]) * t }; }
        double[] Course(double s) { var a = Drawn(Point(Math.Max(0, s - .35))); var b = Drawn(Point(Math.Min(Long, s + .55))); return new[] { b[0] - a[0], b[1] - a[1] }; }
        static double[] Drawn(double[] p) => new[] { p[0] + TerraMath.Wdx(p[0], p[1]), p[1] + TerraMath.Wdz(p[0], p[1]) };
        void Place(double t)
        {
            var p = Drawn(Point(S)); Bx = p[0]; Bz = p[1]; By = WaterY() - DRAUGHT + (Reduced ? 0 : Math.Sin(t * 1.7) * .014); M4.Yxz(Bx, By, Bz, Reduced ? 0 : Math.Sin(t * 1.3) * .018, Yaw, Heel + (Reduced ? 0 : Math.Sin(t * 1.1) * .018), 1, M);
        }
        public double Bearing(Sight p) => Math.Atan2(p.X + TerraMath.Wdx(p.X, p.Z) - Bx, p.Z + TerraMath.Wdz(p.X, p.Z) - Bz);
        // from which side one looks at the boat: as near to the wanted one as there is open water under the eye and between; most: so far from it at the utmost; now: where one looks from already, NaN: nowhere
        public double From(double want, double most, double now)
        {
            if (sea == null || Line == null) return want; var p = Point(S); double best = want, least = 1e9; for (int k = -8; k <= 8; k++)
            {
                double off = k * .175; if (Math.Abs(off) > most + 1e-9) continue; double yaw = want + off, cost = Math.Abs(off) + (!double.IsNaN(now) && Math.Abs(Wrap(yaw - now)) < .1 ? -.16 : 0); foreach (double d in EYES) if (!sea.Free(p[0] + Math.Sin(yaw) * d, p[1] + Math.Cos(yaw) * d)) cost += .55;
                if (cost < least - 1e-9) { least = cost; best = yaw; }
            }
            return Wrap(best);
        }
        static readonly double[] EYES = { 1.5, 2.3, 3.1, 3.9, 4.7 };
        // where it is from the boat, in words
        public string Side(Sight p) { double a = Wrap(Bearing(p) - Yaw); return Math.Abs(a) < .5 ? "впереди" : Math.Abs(a) > 2.5 ? "позади" : a > 0 ? "слева" : "справа"; }

        public override void Update(double dt, double t)
        {
            Hide(); Glow.On = Pool.On = false; if (St == "off") return; Guests.RemoveAll(f => !folk.People.Contains(f)); if (!sites.List.Contains(Quay) || !Quay.Done) { End(); return; } U += dt; since += dt; Sails(dt, t); if (Fishing != Bout.None) { Halts = true; Now = null; } Angles(dt, t); Seats(dt, t); Shows(t); Rigs(t); Spray(dt);
        }
        void Sails(double dt, double t)
        {
            foreach (var p in Sights) if (!p.Told && S >= p.S - AHEAD) { p.Told = true; Now = p; Seen++; since = 0; } if (Now != null && S > Now.S + AFTER) { Now = null; since = 0; } double pace = Halts || Over ? 0 : SPEED * (Now != null ? GAZES : 1) * Math.Min(1, .35 + (Long - S) / 3);
            lets -= dt; bool way = lets > 0 || Before == null; if (!way) { way = true; for (double d = 1.2; way && d < 2.8; d += .5) { var q = Drawn(Point(S + d)); if (Before(q[0], q[1])) way = false; } } Waits = !way && !Halts; if (Waits) { pace = 0; if ((held += dt) > PATIENCE) { held = 0; lets = LETS; } } else held = Math.Max(0, held - dt);
            var to = Course(S); double turn = Wrap(Math.Atan2(to[0], to[1]) - Yaw); pace *= Math.Max(.12, Math.Cos(Math.Min(1.45, Math.Abs(turn)))); V += (pace - V) * Math.Min(1, dt * (pace < V ? 1.6 : .7)); S = Math.Min(Long, S + V * dt); Yaw = Wrap(Yaw + turn * Math.Min(1, dt * (.5 + 1.6 * V))); if (S >= Long - .02 && St == "sail") { St = "home"; Now = null; }
            double wind = WindA() - Yaw, rel = Math.Atan2(Math.Sin(wind), Math.Cos(wind)), off = Math.PI - Math.Abs(rel), side = rel >= 0 ? 1 : -1; bool slack = Halts || Over; double boom = Fishing != Bout.None ? Edge * (1.0 + .05 * Math.Sin(t * 1.7)) : slack ? -side * (.95 + .16 * Math.Sin(t * 2.1)) : -side * (.25 + off * .30), heel = slack ? 0 : -side * Math.Sin(Math.Min(off, Math.PI - .3)) * (.030 + Wind * .070); Boom += (boom - Boom) * Math.Min(1, dt * (Fishing != Bout.None ? 2.4 : 1.2));      // the sail goes to the other side of whoever fishes
            Heel += (heel - Heel) * Math.Min(1, dt * 1.2);
            if ((laps -= dt) <= 0) { laps = 1.9 + Rand() * 1.3; Hiss(420 + 160 * Rand(), 260, .8, .004 + .005 * Math.Min(1, V), 1.1); }      // the water along the planks
            Place(t); if (V > .15 && (rip -= dt) <= 0) { rip = .42; Ripple?.Invoke(Bx - Math.Sin(Yaw) * .7, Bz - Math.Cos(Yaw) * .7); }
        }
        // so far along the way at once, for the rehearsal and the stand
        public void Skip(double s) { if (Line == null) return; S = Math.Max(0, Math.Min(Long, s)); foreach (var p in Sights) p.Told = S > p.S + AFTER; Now = null; var d = Course(S); Yaw = Math.Atan2(d[0], d[1]); V = SPEED; Place(U); }
        // the guests on their benches: whoever tells turns to what they tell of, the others look there too
        void Seats(double dt, double t)
        {
            for (int k = 0; k < Guests.Count; k++)
            {
                var f = Guests[k]; if (f == Angler && Fishing != Bout.None) { Stands(f, dt); continue; } var s = SEAT[k]; var p = f == stood && (sits -= dt) > 0 ? Standing(s, Ease01(sits / .6)) : At(M, s[0], s[1], s[2]); double look = Fishing != Bout.None ? Math.Max(-1.25, Math.Min(1.25, Wrap(Facing - Yaw))) : Now != null ? Math.Max(-1.15, Math.Min(1.15, Wrap(Bearing(Now) - Yaw))) * (k == Now.Who ? 1 : .7) : .16 * Math.Sin(t * .31 + k * 2.2), was = dt > 0 ? Wrap(f.Rot - Yaw) : 0;
                f.State = "idle"; f.Next = "idle"; f.Wait = 99; f.Set = true; f.SetX = f.SetZ = 0; f.DX = f.DZ = f.DY = 0; f.X = p[0]; f.Z = p[2]; f.SitY = p[1] - land.StandY(f.X, f.Z); f.Y = p[1]; f.Rot = Yaw + was + (look - was) * Math.Min(1, dt * 2.6); f.RotX = 0; f.RotZ = Heel;
            }
        }
        public Folk.Person Teller => Now != null && Now.Who >= 0 && Now.Who < Guests.Count ? Guests[Now.Who] : null;
        public string Says(Folk.Person f) => !Guests.Contains(f) ? null : f == Angler && Fishing != Bout.None ? "ловит рыбу с лодки" : f == Teller ? "рассказывает, что видно с воды" : "катается под парусом";
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) { if (Angled(f, ref stance, ref hands)) return; stance = Figure.Stance.Sit; hands = f == Teller ? since < 1.4 ? Figure.Hands.Wave : Figure.Hands.Talk : Figure.Hands.Knees; }

        public Ownboat Craft;      // step U1256: the player's boat; null on the page
        void Shows(double t)
        {
            if (Craft != null) { Hull.Mesh = Craft.Dressed ? Craft.Hullmodel : "own_ferry_hull"; Sail.Mesh = Craft.Dressed ? Ownboat.BOOM : "own_ferry_sail"; } Hull.Add(M); if (Craft != null && Craft.Dressed && Craft.Prow >= 0) { Prow.Mesh = Figureheads.Model(Craft.Prow); Prow.Add(M); } Man.Put(M, M4.T(Skiffs.FERRYMANS[0], Skiffs.FERRYMANS[1], Skiffs.FERRYMANS[2])); Sail.Put(M, M4.T(0, 0, Skiffs.FERRYMAST - .008), M4.RY(Boom + (Reduced ? 0 : Math.Sin(t * 2.3) * .02))); bool lit = EveNow > .30; Glow.On = Pool.On = lit; double lx = Skiffs.FERRYLAMP[0], ly = Skiffs.FERRYLAMP[1], lz = Skiffs.FERRYLAMP[2]; var at = At(M, lx, ly, lz);
            Lamp.Add(M4.Yxz(at[0], at[1], at[2], 0, Yaw, Reduced ? 0 : Math.Sin(t * 2.6) * .10, 1.15, Lamp.Next())); if (!lit) return; Flame.Add(Lamp.M[0]); double e = Evening.Sstep(.30, .55, EveNow); var over = At(M, lx, 0, lz - .20); Glow.X = at[0]; Glow.Y = at[1] - .06; Glow.Z = at[2]; Glow.Size = .85; Glow.Alpha = .45 * e; Glow.Power = 1.5 * e; Pool.X = over[0]; Pool.Y = WaterY() + .012; Pool.Z = over[2]; Pool.Ry = Yaw; Pool.Wide = .8; Pool.Long = 1.5; Pool.Alpha = .32 * e;
        }

        // everybody is ashore again, before the station
        public void End() { if (St == "off") return; Stow(); Free(Quay); St = "off"; Quay = null; Now = null; Line = null; Sights.Clear(); Hide(); Glow.On = Pool.On = false; X = Z = -1e3; C = -1; }
        void Free(Building b)
        {
            int c = -1; if (b != null) { double r = Rowing.Rot0(b); c = Spot(b, -1.4 * Math.Sin(r), -1.4 * Math.Cos(r)); if (c < 0) c = Spot(b, 1.4 * Math.Cos(r), -1.4 * Math.Sin(r)); } int n = 0; foreach (var f in Guests)
            {
                if (b != null) { if (c >= 0) { f.X = c % land.W + .5 + (n % 2 == 0 ? -.2 : .2); f.Z = c / land.W + .5 + (n - 1) * .22; } else { folk.HallSpot(folk.People.IndexOf(f) * 3 + 1, out double x, out double z); f.X = x; f.Z = z; } f.SitY = 0; } f.Set = false; f.RotZ = 0; f.State = "idle"; f.Next = "idle"; f.Wait = .4 + .5 * n; n++;
            }
            Guests.Clear();
        }
    }
}
