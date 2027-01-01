// Step U1240 «Полёт на воздушном шаре»: from a lawn by the explorers' camp up into the air and round all the lands that have been found. The way is a closed line over what is worth seeing (the village's own places, the houses of those
// aboard, each land); the balloon follows it slowly where something is told of and quicker over the open sea. The player makes fire to rise and opens the vent to sink; over hills and roofs it rises by itself. Up to two residents who
// have time stand in the basket and tell what they see. In the evening the fire shines through the cloth. Runtime/SkyridePanel shows it. No rewards: only the lands that were seen from above are counted (Skylog).
using System;
using System.Collections.Generic;
using System.Globalization;

namespace TerraMir.Core
{
    // which lands have been seen from the air, and how the balloon is painted
    public sealed class Skylog
    {
        public const int LANDS = 9; public Aircloth Cloth; public int Bits { get; private set; }
        public bool Has(int land) => (Bits >> land & 1) != 0;
        public bool Note(int land) { if (land < 0 || land >= LANDS || Has(land)) return false; Bits |= 1 << land; return true; }
        public int Count { get { int n = 0; for (int k = 0; k < LANDS; k++) if (Has(k)) n++; return n; } }
        public string Saved => Cloth.Saved + "," + Bits.ToString(CultureInfo.InvariantCulture);
        public static Skylog Read(string s) { var q = (s ?? "").Split(','); var l = new Skylog { Cloth = Aircloth.Read(s) }; if (q.Length == 3 && int.TryParse(q[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int bits)) l.Bits = bits & (1 << LANDS) - 1; return l; }
    }

    public sealed class Skyride : ResidentScene
    {
        public const string KIND = "explorer"; public const int SEATS = 2;
        public const double STEP = .5, PACE = 1.55, SEAPACE = 3.1, GAZES = .80, LOW = 4.4, HIGH = 16.4, FIRST = 7.4, TAP = 2.4, METRES = 3.47, AHEAD = 4.5, AFTER = 3.2, WITHIN = 9, APART = 9, AROUND = 45;      // the line's points; cells a second, over the open sea, where something is told of; how high it goes, cells over the sea; one burst of fire; metres in a cell; so long before and after the nearest point it is told of, and from how far; how far apart; from how far the guests are called
        const double CLEAR = 1.15, CLOUDED = 9.3;                                              // so high the basket stays over what stands below; the clouds over a land nobody has found
        public static readonly double[][] POST = { new[] { -.155, -.150 }, new[] { .155, -.150 } };      // where they stand in the basket; before them, in the middle, is the player
        public sealed class Sight { public string Key, Name, Says; public double X, Y, Z, S, Worth; public int Land = -1, Who = -1; public bool Told; }
        public readonly List<Sight> Sights = new List<Sight>(); public List<double[]> Line { get; private set; } public readonly List<Folk.Person> Guests = new List<Folk.Person>(); public Skylog Log = new Skylog();
        public Func<Folk.Person, Building> Home; public Action<int> Found;                      // where somebody lives; a land is seen from the air for the first time
        public Building Camp { get; private set; } public Sight Now { get; private set; } public double Bx, By, Bz, Yaw, S, V, Vy, Long, Goal = FIRST; public bool Halts; public int Flights, Seen;
        public double Burn { get; private set; } public double Fire { get; private set; } public double Blows { get; private set; }      // for so long the fire still roars; how high it stands, 0…1; the vent, likewise
        readonly Part[] first = new Part[Aircloth.DESIGNS.Length], second = new Part[Aircloth.DESIGNS.Length]; readonly Part trim, car; readonly Light glow; readonly double[] M = new double[16]; double since, next, roars, pads; int over = -1;

        protected override string Hook => "skyride";
        public Skyride(LandShape land, Lands lands, Construction sites, Folk folk) : base(land, lands, sites, folk, 1240)
        {
            for (int k = 0; k < first.Length; k++) { first[k] = NewTinted("own_air_a" + k, 1, true); second[k] = NewTinted("own_air_b" + k, 1, true); } trim = NewPart("own_air_trim", 1, true); car = NewPart("own_air_car", 1, true); glow = NewLight(0xffa840, false); glow.Far = 3.6; glow.Walks = true; X = Z = -1e3;
        }
        public override bool Holds(Folk.Person f) => f != null && Guests.Contains(f);
        public override bool Takes(int c) => On && c == C;
        public bool On => St != "off"; public bool Over => St == "home"; public bool Rises => St == "rise"; public bool Descends => St == "down"; public bool Ends => Descends || Over;
        public double Metres => Math.Max(0, By - Base(Bx, Bz)) * METRES; public double Deck => By + Aircloth.FLOOR;
        double Base(double x, double z) => Math.Max(LandShape.WATER, land.StandY(x, z));

        // ---- the lawn it rises from: open round about, near the camp
        bool Bare(int i, int j) { if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); return land.Bld[c] == 0 && land.Obj[c] == 0 && land.Rock[c] == 0 && land.BridgeAt[c] == 0 && !land.Drowned(c) && !folk.Antique(c); }
        public int Pad(Building b)
        {
            int best = -1; double most = -1e9; for (int dj = -9; dj <= 10; dj++) for (int di = -9; di <= 10; di++)
            {
                int i = b.I + di, j = b.J + dj; if (!land.Inb(i, j) || i < 2 || j < 2 || i > land.W - 3 || j > land.H - 3) continue; int c = land.Idx(i, j); if (!Bare(i, j) || land.Path[c] != 0 || land.StairCell[c] != 0 || lands.Hidden(c) || !folk.Walkable(c) || Held(c)) continue;
                double far = Hyp(di - .5, dj - .5), score = -.16 * far; for (int q = -2; q <= 2; q++) for (int p = -2; p <= 2; p++) { if (p == 0 && q == 0 || !land.Inb(i + p, j + q)) continue; int o = land.Idx(i + p, j + q); bool near = Math.Abs(p) < 2 && Math.Abs(q) < 2; if (land.Bld[o] != 0) score -= near ? 2.4 : .5; else if (land.Obj[o] == Flora.T_TREE || land.Obj[o] == Flora.T_ORCHARD || land.Obj[o] == Flora.T_FRUIT) score -= near ? 1.5 : .2; else if (near && land.Obj[o] != 0) score -= .35; if (near && land.Heights[o] != land.Heights[c]) score -= land.Heights[o] > land.Heights[c] ? .9 : .3; }
                if (score > most) { most = score; best = c; }
            }
            return most > -7 ? best : -1;
        }
        public bool Can(Building b) => b != null && b.T == KIND && b.Done && !b.Ruin && Pad(b) >= 0;

        public bool Begin(Building b)
        {
            if (On) End(); if (!Can(b)) return false; C = Pad(b); X = C % land.W + .5; Z = C / land.W + .5; Gy = land.StandY(X, Z); Camp = b; Call(b); var all = Places(b); Line = Round(Tour(Stops(all))); if (Line == null) { Free(); C = -1; X = Z = -1e3; Camp = null; return false; } Long = (Line.Count - 1) * STEP; Choose(all);
            St = "rise"; U = S = V = Vy = since = Fire = Blows = pads = 0; Burn = 3.4; next = 4; roars = 0; Goal = FIRST; over = -1; Halts = false; Now = null; Seen = 0; Flights++; By = Gy; var d = Course(1); Yaw = Math.Atan2(d[0], d[1]); Place(0); Crew(0, 0); return true;
        }
        void Call(Building b)
        {
            Guests.Clear(); var free = new List<(double d, Folk.Person f)>(); foreach (var f in folk.People) { double d = Hyp(f.X - X, f.Z - Z); if (d < AROUND && Comes(f, X, Z, false) && folk.SceneFree(f)) free.Add((d, f)); }
            free.Sort((p, q) => p.d != q.d ? p.d.CompareTo(q.d) : folk.People.IndexOf(p.f).CompareTo(folk.People.IndexOf(q.f))); for (int k = 0; k < free.Count && k < SEATS; k++) { var f = free[k].f; f.Path = null; f.State = "idle"; f.Next = "idle"; f.Wait = 99; Guests.Add(f); }
        }

        // ---- what there is to see from above
        static readonly Dictionary<string, (double worth, string says)> AIRTALES = new Dictionary<string, (double, string)>
        {
            { "hall", (3, "Отсюда начинался посёлок. Сверху видно, как расходятся во все стороны тропинки.") }, { "light", (2.8, "Маяк! С земли он великан, а отсюда похож на шахматную фигуру.") }, { "windmill", (2.6, "Крылья мельницы крутятся. Тот же ветер, что и нас несёт.") }, { "pier", (2, "У причала лодки отсюда крошечные, будто скорлупки ореха.") },
            { "shipyard", (2, "На верфи запах смолы и стружки. Кажется, он долетает даже сюда.") }, { "teahouse", (2.2, "Чайная у пролива! Расскажем там вечером, как всё выглядит сверху.") }, { "obs", (2.4, "Обсерватория. Обычно оттуда смотрят вверх, а сегодня и на нас посмотрят.") }, { "nhall", (2, "Народный дом. Когда там играют и поют, сверху слышно не хуже, чем в зале.") },
            { "museum", (1.8, "Музей. Может быть, когда-нибудь там повесят и картину с нашим шаром.") }, { "school", (1.9, "Школа. Там как раз объясняли, почему шар летает: тёплый воздух легче холодного.") }, { "inn", (1.6, "Постоялый двор. Путники любят проснуться и увидеть шар прямо над крышей.") }, { "stable", (1.9, "Конюшня. Лошади на шар смотрят спокойно, а вот куры волнуются.") },
            { "fisher", (1.5, "Рыбацкая хижина. Сети сушатся, сверху они тонкие, как кружево.") }, { "bayStilt", (1.7, "Дом на сваях. Сверху видно, как вода под ним меняет цвет.") }, { "bayStilt2", (1.7, "Галерея над водой. Смотреть закат лучше только отсюда, из корзины.") }, { "market", (1.9, "Рынок! Навесы сверху как лоскутное одеяло.") },
            { "bakery", (1.8, "Пахнет свежим хлебом! Тёплый воздух поднимается, и запах вместе с ним.") }, { "farm", (1.9, "Поле сверху такое ровное, будто его причесали гребёнкой.") }, { "mill", (1.8, "Старая мельница. Колесо и жёлоб отсюда видно целиком.") }, { "fort", (2.3, "Крепость! Только сверху понятно, какой её задумали строители.") },
            { "tower", (1.9, "Башня. С неё всегда смотрели вниз, а теперь сверху смотрят на неё.") }, { "manor", (1.8, "Усадьба. С высоты понятно, почему её поставили именно здесь.") }, { "terem", (2.1, "Терем! У него и крыши нарядные, снизу этого не разглядеть.") }, { "birdst", (1.9, "Станция птиц. Там, наверное, уже записали: пролетела очень большая птица.") },
            { "portbank", (1.4, "Банк у порта. Солидный даже с высоты птичьего полёта.") }, { "pavil", (1.3, "Беседка. Отсюда она размером с напёрсток.") },
        };
        static readonly string[] AIRLANDS =
        {
            "Весь посёлок как на ладони: крыши, сады, тропинки.", "Смотрите на луга! Там пасутся дикие лошади, сверху они как игрушечные.", "Держимся повыше: тут вершины, и у орлов свои дороги.", "Кроны сверху как зелёные волны. Где-то под ними бродят лоси.", "За лесом белеет снежная долина. Чувствуете, как похолодало?",
            "Под нами джунгли. Там всегда кто-нибудь шумит, слышно даже здесь.", "Летим осторожно: у птиц тут свои порядки и гнёзда на каждой скале.", "Саванна до самого горизонта. Ищите слонов, они большие!", "Только сверху и видно, что атолл похож на кольцо, а внутри тихая лагуна.",
        };
        public const string HOMELY = "А это наш дом! Надо будет помахать соседям.", VILLAGE = "Наш остров";
        // who is told of when there is time: birds in the air, and whoever is large enough to be seen from up here
        public static readonly HashSet<string> AIRLIFE = new HashSet<string> { "geese108", "crane", "stork", "swan85", "eagles", "murmur", "pel275", "gull", "rook115", "swallow", "hawk174", "kestrel148", "osp283", "tern277", "alb375", "gnt361", "frg391", "bcl346", "cnd392", "mcw404", "ibs396", "gyp477", "orl449", "flamingo", "fbt448", "balloon96", "horse", "deer", "moose", "bison", "reindeer", "dogsled", "camel", "ibex", "bear84", "sheep", "cow106", "goat", "mfl370", "rha390", "cpb389", "drf378", "deer347", "ele424", "grf426", "zbr425", "rhn430", "gzl487", "imp439", "ost511", "bbn447", "cht485", "lns437", "leo461", "bgm422", "wtg432", "whale98", "dolph77", "kas367", "vrt468", "grn512", "mnt376", "wsh387", "dgn431", "sail97", "ship", "boats", "ride95", "hay", "reap900", "plough159", "kitefest81", "gsl358", "png385", "gey380", "vlk412" };
        public static bool Tells(string type) => AIRTALES.ContainsKey(type); public static string Tale(string type) => AIRTALES[type].says; public static string Lore(int k) => AIRLANDS[k]; public static string Called(int k) => k == 0 ? VILLAGE : Voyage.LANDS[k].Name;
        public bool Idle => St == "fly" && Now == null && since > 1.5 && !Sights.Exists(p => !p.Told && p.S - AHEAD - S < 5);

        bool Flown(int k) => k == 0 || lands.LandOpen(k);
        int Where(Building b) => land.Region[land.Idx(b.I, b.J)];
        List<Sight> Places(Building camp)
        {
            var all = new List<Sight>(); void Add(Building b, string says, double worth, int who) { var o = Evening.Origin(land, b.I, b.J); all.Add(new Sight { Key = b.T, Name = Construction.DisplayName(b), Says = says, X = b.I + 1, Y = o[1] + .5, Z = b.J + 1, Worth = worth, Who = who }); }
            for (int k = 0; k < Guests.Count; k++) if (Home?.Invoke(Guests[k]) is Building own && !all.Exists(p => p.X == own.I + 1 && p.Z == own.J + 1)) { Add(own, HOMELY, 2.5, k); all[all.Count - 1].Name = "Наш дом"; }
            foreach (var b in sites.List) if (b != camp && b.Done && !b.Ruin && AIRTALES.TryGetValue(b.T, out var tale) && !lands.Hidden(land.Idx(b.I, b.J)) && !all.Exists(p => p.X == b.I + 1 && p.Z == b.J + 1)) Add(b, tale.says, tale.worth, -1); return all;
        }
        // over what it shall go: of each land the dearest places, well apart, and where there are too few of them the middle of the land and its far ends
        List<double[]> Stops(List<Sight> all)
        {
            var to = new List<double[]>(); int open = 0; for (int k = 0; k < Skylog.LANDS; k++) if (Flown(k)) open++; for (int k = 0; k < Skylog.LANDS; k++)
            {
                if (!Flown(k)) continue; int most = k == 0 ? open < 3 ? 6 : 4 : open < 4 ? 3 : 2; var mine = new List<double[]>(); var here = all.FindAll(p => land.Region[land.Idx((int)p.X, (int)p.Z)] == k); here.Sort((a, b) => b.Worth != a.Worth ? b.Worth.CompareTo(a.Worth) : a.X != b.X ? a.X.CompareTo(b.X) : a.Z.CompareTo(b.Z));
                foreach (var p in here) { if (mine.Count >= most) break; if (!mine.Exists(q => Hyp(q[0] - p.X, q[1] - p.Z) < 6)) mine.Add(new[] { p.X, p.Z, 1.0 }); }
                if (k > 0 && mine.Count == 0) { var l = Voyage.LANDS[k]; mine.Add(new[] { l.Cx, l.Cz, 0.0 }); }
                while (mine.Count < most) { int best = -1; double far = 7.5; for (int j = 3; j < land.H - 3; j++) for (int i = 3; i < land.W - 3; i++) { int c = land.Idx(i, j); if (land.Region[c] != k || land.Heights[c] < 2 || !Inner(i, j, k)) continue; double least = 1e9; foreach (var q in mine) least = Math.Min(least, Hyp(q[0] - i - .5, q[1] - j - .5)); if (least < 1e8 && least > far) { far = least; best = c; } } if (best < 0) break; mine.Add(new[] { best % land.W + .5, best / land.W + .5, 0.0 }); }
                to.AddRange(mine);
            }
            return to;
        }
        bool Inner(int i, int j, int k) { foreach (int q in new[] { -3, 0, 3 }) foreach (int p in new[] { -3, 0, 3 }) { int c = land.Idx(i + p, j + q); if (land.Region[c] != k || land.Heights[c] < 2) return false; } return true; }

        // ---- the way: a round through all of them, from the lawn and back to it
        List<double[]> Tour(List<double[]> stops)
        {
            var left = new List<double[]>(stops); var way = new List<double[]> { new[] { X, Z, 0.0 } }; while (left.Count > 0) { var at = way[way.Count - 1]; int best = 0; double least = 1e9; for (int k = 0; k < left.Count; k++) { double d = Hyp(left[k][0] - at[0], left[k][1] - at[1]); if (d < least) { least = d; best = k; } } way.Add(left[best]); left.RemoveAt(best); }
            double D(int a, int b) { var p = way[a % way.Count]; var q = way[b % way.Count]; return Hyp(p[0] - q[0], p[1] - q[1]); } bool better = true; for (int round = 0; better && round < 40; round++) { better = false; for (int a = 0; a < way.Count - 1; a++) for (int b = a + 2; b < way.Count; b++) { if (a == 0 && b == way.Count - 1) continue; if (D(a, a + 1) + D(b, b + 1) > D(a, b) + D(a + 1, b + 1) + 1e-6) { way.Reverse(a + 1, b - a); better = true; } } }
            // not right over a house but beside it, so that it can be seen past the basket: outside of the round
            double mx = 0, mz = 0; foreach (var p in way) { mx += p[0] / way.Count; mz += p[1] / way.Count; } var to = new List<double[]>(); for (int k = 0; k < way.Count; k++) { var p = way[k]; if (k == 0 || p[2] == 0) { to.Add(p); continue; } var a = way[k - 1]; var b = way[(k + 1) % way.Count]; double dx = b[0] - a[0], dz = b[1] - a[1], l = Hyp(dx, dz); if (l < 1e-6) { to.Add(p); continue; } double nx = dz / l, nz = -dx / l; if (nx * (p[0] - mx) + nz * (p[1] - mz) < 0) { nx = -nx; nz = -nz; } to.Add(new[] { Math.Max(2, Math.Min(land.W - 2, p[0] + nx * 2.6)), Math.Max(2, Math.Min(land.H - 2, p[1] + nz * 2.6)), p[2] }); }
            return to;
        }
        // the closed curve through them, a point each STEP
        List<double[]> Round(List<double[]> way)
        {
            int n = way.Count; if (n < 3) return null; var fine = new List<double[]>(); for (int k = 0; k < n; k++)
            {
                var a = way[(k + n - 1) % n]; var b = way[k]; var c = way[(k + 1) % n]; var d = way[(k + 2) % n]; double l = Hyp(c[0] - b[0], c[1] - b[1]); int parts = Math.Max(4, (int)(l * 6)); double ta = Math.Min(1, l / Math.Max(.5, Hyp(c[0] - a[0], c[1] - a[1]))), tb = Math.Min(1, l / Math.Max(.5, Hyp(d[0] - b[0], d[1] - b[1])));
                for (int i = 0; i < parts; i++) { double t = i / (double)parts, t2 = t * t, t3 = t2 * t, h0 = 2 * t3 - 3 * t2 + 1, h1 = t3 - 2 * t2 + t, h2 = -2 * t3 + 3 * t2, h3 = t3 - t2; var p = new double[2]; for (int q = 0; q < 2; q++) p[q] = h0 * b[q] + h1 * (c[q] - a[q]) * ta + h2 * c[q] + h3 * (d[q] - b[q]) * tb; p[0] = Math.Max(1.5, Math.Min(land.W - 1.5, p[0])); p[1] = Math.Max(1.5, Math.Min(land.H - 1.5, p[1])); fine.Add(p); }
            }
            fine.Add(new[] { way[0][0], way[0][1] }); var line = new List<double[]> { fine[0] }; double left = STEP; for (int k = 1; k < fine.Count; k++) { var a = fine[k - 1]; var b = fine[k]; double l = Hyp(b[0] - a[0], b[1] - a[1]), at = 0; while (l - at >= left) { at += left; left = STEP; line.Add(new[] { a[0] + (b[0] - a[0]) * at / l, a[1] + (b[1] - a[1]) * at / l }); } left -= l - at; } line.Add(new[] { way[0][0], way[0][1] }); return line.Count < 30 ? null : line;
        }
        // where on the way each is told of: first the lands, where it comes over them, then the dearest places between
        void Choose(List<Sight> all)
        {
            Sights.Clear(); var seen = new bool[Skylog.LANDS]; for (int q = 6; q < Line.Count - 20; q++) { int c = CellAt(Line[q][0], Line[q][1]), k = land.Region[c]; if (k >= Skylog.LANDS || seen[k] || land.Heights[c] < 2 || !Flown(k)) continue; if (k == 0 && q * STEP < 9) continue; seen[k] = true; double x = k == 0 ? 0 : Voyage.LANDS[k].Cx, z = k == 0 ? 0 : Voyage.LANDS[k].Cz; if (k == 0) { int to = Math.Min(Line.Count - 1, q + 12); x = Line[to][0]; z = Line[to][1]; } Sights.Add(new Sight { Key = "land" + k, Name = Called(k), Says = AIRLANDS[k], Land = k, X = x, Z = z, Y = Base(x, z) + .3, S = q * STEP + (k == 0 ? 0 : 1.5), Worth = 9 }); }
            foreach (var p in all) { double least = 1e9; for (int q = 12; q < Line.Count - 12; q++) { double d = Hyp(Line[q][0] - p.X, Line[q][1] - p.Z); if (d < least) { least = d; p.S = q * STEP; } } p.Worth = least > WITHIN ? 0 : p.Worth - .05 * least; }
            all.Sort((a, b) => b.Worth != a.Worth ? b.Worth.CompareTo(a.Worth) : a.S.CompareTo(b.S)); foreach (var p in all) if (p.Worth > 0 && !Sights.Exists(q => Math.Abs(q.S - p.S) < APART || q.Key == p.Key && q.Says == p.Says)) Sights.Add(p);
            Sights.Sort((a, b) => a.S.CompareTo(b.S)); int who = 0; foreach (var p in Sights) if (p.Who < 0) p.Who = Guests.Count == 0 ? -1 : who++ % Guests.Count;
        }

        // ---- in the air
        double[] Point(double s) { double q = Math.Max(0, Math.Min(Line.Count - 1.001, s / STEP)); int k = (int)q; double t = q - k; return new[] { Line[k][0] + (Line[k + 1][0] - Line[k][0]) * t, Line[k][1] + (Line[k + 1][1] - Line[k][1]) * t }; }
        static double[] Drawn(double[] p) => new[] { p[0] + TerraMath.Wdx(p[0], p[1]), p[1] + TerraMath.Wdz(p[0], p[1]) };
        double[] Course(double s) { var a = Drawn(Point(Math.Max(0, s - .8))); var b = Drawn(Point(Math.Min(Long, s + 1.2))); return new[] { b[0] - a[0], b[1] - a[1] }; }
        // how high the land with all that stands on it is round about a point
        public double Top(double x, double z)
        {
            double most = LandShape.WATER; int i0 = (int)Math.Floor(x), j0 = (int)Math.Floor(z); for (int j = j0 - 1; j <= j0 + 1; j++) for (int i = i0 - 1; i <= i0 + 1; i++) { if (!land.Inb(i, j)) continue; int c = land.Idx(i, j); double y = lands.Hidden(c) ? CLOUDED : LandShape.LevelY(land.Heights[c]) + (land.Bld[c] != 0 ? 2.1 : land.Obj[c] == Flora.T_TREE ? 1.7 : land.Obj[c] != 0 ? .8 : 0); if (y > most) most = y; } return most;
        }
        bool Seaward(double s) { for (double d = -2; d <= 8; d += 2) { var p = Point(s + d); int c = CellAt(p[0], p[1]); if (land.Heights[c] >= 2) return false; } return true; }
        public double Bearing(Sight p) => Math.Atan2(p.X + TerraMath.Wdx(p.X, p.Z) - Bx, p.Z + TerraMath.Wdz(p.X, p.Z) - Bz);
        public double Course() { var d = Course(S); return Math.Atan2(d[0], d[1]); }

        // the player: a burst of fire, or the vent
        public bool Lift(int way) { if (St != "fly") return false; double to = Math.Max(LOW, Math.Min(HIGH, Goal + way * TAP)); if (Math.Abs(to - Goal) < .01) return false; Goal = to; if (way > 0) { Burn = 1.9; } else { Burn = 0; Blows = 1; Hiss(900, 420, 1.1, .030, .7); } return true; }

        public override void Update(double dt, double t)
        {
            Hide(); glow.On = false; if (!On) return; Guests.RemoveAll(f => !folk.People.Contains(f)); if (Camp == null || !sites.List.Contains(Camp) || !Camp.Done) { End(); return; } dt = Math.Min(dt, .1); U += dt; since += dt;
            Flies(dt); Fires(dt); Place(t); Crew(dt, t); Shows(t);
        }
        void Flies(double dt)
        {
            if (St == "fly") { foreach (var p in Sights) if (!p.Told && S >= p.S - AHEAD) { p.Told = true; Now = p; Seen++; since = 0; if (p.Land >= 0 && Log.Note(p.Land)) Found?.Invoke(p.Land); } if (Now != null && S > Now.S + AFTER) { Now = null; since = 0; } }
            double pace = Halts || Over || St == "down" ? 0 : Now != null ? PACE * GAZES : Seaward(S) ? SEAPACE : PACE; if (St == "rise") pace *= SStep(Gy + 1.6, Gy + 4.4, By); if (St != "down" && !Over) pace = Math.Min(pace, .12 + (Long - S) * .32); V += (pace - V) * Math.Min(1, dt * (pace < V ? 1.1 : .55)); S = Math.Min(Long, S + V * dt);
            double want; if (St == "down" || Over) want = Gy; else { want = Goal; double left = Long - S; for (double d = 0; d <= 8; d += 1) { var p = Point(S + d); want = Math.Max(want, Top(p[0], p[1]) + CLEAR - Math.Max(0, d - 4) * .25); } if (left < 16 && St == "fly") { var p = Point(S); want = Math.Min(want, Math.Max(Gy + 1.6 + left * .45, left > 2.5 ? Top(p[0], p[1]) + .7 : 0)); } }
            double to = Over ? 0 : Math.Max(St == "down" ? -Math.Max(.16, Math.Min(.85, (By - Gy) * .8)) : -.85, Math.Min(St == "rise" ? 1.5 : 1.25, (want - By) * .75)); if (Burn > .4 && want > By + .3) to = Math.Max(to, .5); Vy += (to - Vy) * Math.Min(1, dt * 1.3); By += Vy * dt; if (St != "rise" && St != "down" && !Over) { var p = Point(S); double least = Top(p[0], p[1]) - .4; if (By < least) { By += (least - By) * Math.Min(1, dt * 3); } }
            if (St == "rise" && By > Gy + 4.2) { St = "fly"; since = 0; } if (St == "fly" && S >= Long - .12) { St = "down"; Now = null; Burn = 0; Hiss(900, 420, 1.3, .030, .7); } if (St == "down" && By <= Gy + .012) { By = Gy; Vy = V = 0; St = "home"; U = 0; } if (By < Gy && (St == "rise" || Over)) By = Gy;
            double turn = Wrap(Course() - Yaw); if (!Ends) Yaw = Wrap(Yaw + Math.Max(-.30, Math.Min(.30, turn * .5)) * dt); if (want > By + .8 && Burn <= 0 && (next -= dt) <= 0 && !Ends) { Burn = 1.1; next = 2.2 + Rand() * 1.5; } else if (!Ends && Burn <= 0 && (next -= dt) <= -5) { Burn = .8; next = 1 + Rand() * 3; }      // it is kept warm
        }
        void Fires(double dt)
        {
            Burn = Math.Max(0, Burn - dt); Blows = Math.Max(0, Blows - dt * .9); double to = Burn > .15 ? 1 : 0; Fire += (to - Fire) * Math.Min(1, dt * (to > Fire ? 9 : 4)); if (Burn > 0 && (roars -= dt) <= 0) { roars = .34; Hiss(260 + 60 * Rand(), 190, .55, .034, .6); Hiss(1500, 1100, .40, .010, .8); } if (Burn <= 0) roars = 0;
        }
        void Place(double t)
        {
            var p = Drawn(Point(S)); Bx = p[0]; Bz = p[1]; double air = SStep(.1, 1.5, By - Gy) * (Reduced ? 0 : 1); M4.Yxz(Bx, By + .030 * Math.Sin(t * .9) * air, Bz, (.012 * Math.Sin(t * .83) + .012 * (V - 1)) * air, Yaw, .014 * Math.Sin(t * .67 + 1) * air, 1, M);
        }
        static double[] At(double[] m, double x, double y, double z) => new[] { m[0] * x + m[4] * y + m[8] * z + m[12], m[1] * x + m[5] * y + m[9] * z + m[13], m[2] * x + m[6] * y + m[10] * z + m[14] };
        public double[] Inside(double x, double y, double z) => At(M, x, y, z);      // a point of the balloon's own measure as things are drawn
        // those in the basket: whoever tells turns to what they tell of, the other looks there, too
        void Crew(double dt, double t)
        {
            for (int k = 0; k < Guests.Count; k++)
            {
                var f = Guests[k]; var p = At(M, POST[k][0], Aircloth.FLOOR, POST[k][1]); double look = Now != null ? Bearing(Now) : Yaw + (k == 0 ? -1 : 1) * 1.15 + (Reduced ? 0 : .35 * Math.Sin(t * .37 + k * 2.2)), was = f.Rot; if (dt <= 0) was = look;
                f.State = "idle"; f.Next = "idle"; f.Wait = 99; f.Set = true; f.SetX = f.SetZ = 0; f.DX = f.DZ = f.DY = 0; f.X = p[0]; f.Z = p[2]; f.Y = p[1]; f.SitY = p[1] - land.StandY(f.X, f.Z); f.Rot = Wrap(was + Wrap(look - was) * Math.Min(1, dt * 2.2)); f.RotX = f.RotZ = 0;
            }
        }
        public Folk.Person Teller => Now != null && Now.Who >= 0 && Now.Who < Guests.Count ? Guests[Now.Who] : null;
        public string Says(Folk.Person f) => !Guests.Contains(f) ? null : f == Teller ? "рассказывает, что видно с высоты" : "летит на воздушном шаре";
        public void Pose(Folk.Person f, ref Figure.Stance stance, ref Figure.Hands hands) { stance = Figure.Stance.Stand; hands = f == Teller ? since < 1.6 ? Figure.Hands.Wave : Figure.Hands.Talk : St == "rise" && By > Gy + .4 && U < 7 ? Figure.Hands.Wave : Figure.Hands.Down; }

        // the flame: where its foot is, how wide and high it stands
        public double[] Flame { get; } = new double[5];
        void Shows(double t)
        {
            int d = Log.Cloth.Design; double e = Evening.Sstep(.28, .58, EveNow); first[d].In(Evening.Lin(Log.Cloth.Colour(false))).Add(M); second[d].In(Evening.Lin(Log.Cloth.Colour(true))).Add(M); trim.Add(M); car.Add(M); var at = At(M, 0, Aircloth.FIRE, 0); double flicker = Reduced ? 1 : .93 + .07 * Math.Sin(t * 23) * Math.Sin(t * 7.1); Flame[0] = at[0]; Flame[1] = at[1]; Flame[2] = at[2]; Flame[3] = .022 + .135 * Fire; Flame[4] = .040 + .68 * Fire * flicker;
            first[d].Alpha = second[d].Alpha = 1 + e * (.20 + .56 * Fire * flicker);      // over 1: so much the fire shines through the cloth (Shaders/SmoothTint)
            if (e <= 0) return; glow.On = true; glow.X = at[0]; glow.Y = at[1] + .10 + .16 * Fire; glow.Z = at[2]; glow.Size = .8 + 2.0 * Fire; glow.Alpha = (.16 + .26 * Fire) * e; glow.Power = (.34 + .70 * Fire) * e;
        }

        // ---- the eye: from outside, behind the balloon and over it, or from the basket over the rail. g: the point that is looked at, from how far, how steeply, which way, the angle of the lens, where the picture begins (CameraRig.Glass)
        public const double BACK = 10.5, EYE = .450;
        public void Eye(bool within, double yaw, double pitch, double[] g)
        {
            double s = Math.Sin(yaw), c = Math.Cos(yaw), cp = Math.Cos(pitch), sp = Math.Sin(pitch); if (within) { const double D = .6; double lean = -.060 + .360 * SStep(.38, 1.08, pitch), fore = .020; var at = new[] { Bx + s * lean + Math.Sin(Yaw) * fore, By + Aircloth.FLOOR + EYE + .02 * SStep(.3, 1, pitch), Bz + c * lean + Math.Cos(Yaw) * fore }; g[0] = at[0] + s * cp * D; g[1] = at[1] - sp * D; g[2] = at[2] + c * cp * D; g[3] = D; g[4] = pitch; g[5] = yaw; g[6] = 58; g[7] = D - .05; return; }
            double y = By + 1.45, x = Bx - s * BACK * cp, z = Bz - c * BACK * cp, least = Top(x - TerraMath.Wdx(x, z), z - TerraMath.Wdz(x, z)) + .5, need = (least - y) / BACK; if (sp < need) pitch = Math.Asin(Math.Min(.9, need)); g[0] = Bx; g[1] = y; g[2] = Bz; g[3] = BACK; g[4] = pitch; g[5] = yaw; g[6] = 40; g[7] = BACK - .5;
        }
        // so far along the way at once, for the rehearsal and the stand
        public void Skip(double s) { if (Line == null) return; St = "fly"; S = Math.Max(0, Math.Min(Long, s)); foreach (var p in Sights) { p.Told = S > p.S + AFTER; if (p.Told && p.Land >= 0) Log.Note(p.Land); } Now = null; V = PACE; Yaw = Course(); var at = Point(S); By = Math.Max(Goal, Top(at[0], at[1]) + CLEAR); Vy = 0; Place(U); Crew(0, U); }

        public void End() { if (!On) return; Free(); St = "off"; Now = null; Camp = null; Line = null; Sights.Clear(); Hide(); glow.On = false; X = Z = -1e3; C = -1; }
        void Free()
        {
            int n = 0; foreach (var f in Guests) { f.X = X + (n == 0 ? -.34 : .34); f.Z = Z + .30; f.SitY = 0; f.Set = false; f.RotX = f.RotZ = 0; f.State = "idle"; f.Next = "idle"; f.Wait = .4 + .5 * n; n++; } Guests.Clear();
        }
    }
}
