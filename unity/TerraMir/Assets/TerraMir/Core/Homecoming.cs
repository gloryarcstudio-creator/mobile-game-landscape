// Step U1261: a ship that was built on the slip (Core/Shipbook: the last dozen) comes back to have a look at its yard. Every now and then one of them sails in from where the map ends, in its own colours and under its name, drops anchor
// near the shipyard with something on its deck, and those aboard have a tale of the neighbours far off; it swings round at its anchor and sails away again. A touch on it, or the eye on the message, leads there (Runtime/HomecomingPanel).
// Nothing is paid for it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Homecoming : ResidentScene
    {
        public const double FIRST = 140, EACH = 540, LIES = 80, FURLS = 2.4, CRUISES = 1.05, NEW = 150, REACH = 10, KEEP = 1.30, WAY = 1.55, TURNS = 26;      // seconds but for the last ones: when the first comes, and the next; how long it lies; NEW: one that has just left the slip does not come back at once; cells: how far from the yard it looks for a place, how much free water it needs there, how far it keeps off the ways of the other ships
        static readonly double[] MIDDLE1 = { 0, .40, .70 };
        // what lies on the deck, and the tales that go with it
        public static readonly string[][] TALES =
        {
            new[] { "Везём яблоки на Высокий Луг. Пастух Захар обещал взамен круг сыра.", "По дороге один ящик съели. Яблоки были уж очень хороши.", "На Высоком Лугу варят повидло в котле величиной с нашу палубу." },
            new[] { "В бочках солёная рыба из Тихой Гавани. Рыбачка Устинья шлёт поклон.", "От Тихой Гавани нас провожали дельфины, до самого поворота.", "Устинья посмотрела, как корабль держит волну, и сказала: строили мастера." },
            new[] { "Идём с мукой к Стеклянному Мысу. Там к празднику пекут сто пирогов.", "На Стеклянном Мысу окна цветные, и ночью волны под ними цветные тоже.", "Попали в туман, а вышли к самому причалу. Ветер сам знал дорогу." },
            new[] { "Сыр с Высокого Луга лежит на палубе, и чайки глаз с него не сводят.", "Захар учил нас трубить в рожок. Овцы пришли, а рыба уплыла.", "Видели издали снежные горы. Они светились и после заката." },
            new[] { "Везём полотно на паруса. Хватит ещё на два таких корабля.", "В шторм убрали парус и пели песни, пока волна не улеглась.", "На всех пристанях спрашивают, где построен корабль. Мы отвечаем: дома." },
            new[] { "Набрали корабельного леса. Сосна звенит, если по ней постучать.", "Встретили кита. Он был длиннее корабля и очень вежливый.", "За дальним мысом нашли остров с одним деревом. Назвали его Скамейка." },
        };

        protected override string Hook => "shipback"; public Func<Shipbook> Book = () => null; public Func<bool> Leaves = () => false; public Func<List<double[]>> Posts; public Func<double, double, bool> Before; public Func<IEnumerable<List<int>>> Ways; public Action<double, double> Ripple; public Func<bool> Busy; public bool Watched;      // Busy: the player's boat or the trip of the neighbours is on the water, no ship comes in then; Leaves: one of them sails away from the slip just now; Before: something sails there; Ways: of the other ships
        // off; come: it sails in; lies: at anchor; goes: it sails away
        public string St { get; private set; } = "off"; public double T { get; private set; } public Shipbook Ship { get; private set; } = new Shipbook(); public int Cargo1 { get; private set; } public int Tale { get; private set; } public int Visits { get; private set; } public bool On => St != "off"; public string Why { get; private set; } = "";
        public double Cool = FIRST; double since = 1e9, s, v, yaw, turned, spread, held, lets, rip, clock; int gone = -1; string last = ""; bool bids; readonly List<double[]> way = new List<double[]>(); readonly double[] hull = new double[16]; readonly Part whole, goods; readonly Shiprig rig; readonly Light glow, pool; public Building Yard1 { get; private set; }

        public Homecoming(LandShape land, Lands lands, Construction sites, Folk folk) : base(land, lands, sites, folk, 1291)
        {
            whole = NewPart(new Shipbook { Step = Shipbook.ALL }.Model, 1, true); goods = NewPart("own_sr_0", 1, true); rig = new Shiprig(this); glow = NewLight(0xffb45a, false); pool = NewLight(0xffb850, true);
        }

        // ---- where it lies: near the slip, or else near the pier; on open water, off the ways of the others, not before a slip
        bool Open(double x, double z) { int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); return sites.Navigable(c) && land.Obj[c] == 0 && !land.Planked(c) && !Shipwrights.Lane(sites, land, c); }
        bool Anchorage(List<double[]> posts, out double x, out double z)
        {
            x = z = 0; var ways = new List<int>(); if (Ways != null) foreach (var w in Ways()) if (w != null) ways.AddRange(w); foreach (string kind in new[] { Shipwrights.KIND, "pier" }) foreach (var b in sites.List)
            {
                if (b.T != kind || !b.Done || b.Ruin) continue; double r = kind == "pier" ? Rowing.Rot0(b) : double.IsNaN(b.Rot) ? sites.YardRot(b.I, b.J) : b.Rot, fx = b.I + 1 + 4.4 * Math.Sin(r), fz = b.J + 1 + 4.4 * Math.Cos(r), best = 1e9; var near = ways.FindAll(c => Hyp(c % land.W + .5 - fx, c / land.W + .5 - fz) < REACH + 3);
                for (double dz = -REACH; dz <= REACH; dz += .5) for (double dx = -REACH; dx <= REACH; dx += .5)
                {
                    double d = Hyp(dx, dz), cost = Math.Abs(d - 2.6); if (d > REACH || cost >= best) continue; double px = fx + dx, pz = fz + dz; if (!Open(px, pz) || posts.Exists(q => Hyp(px - q[0], pz - q[1]) < q[2] + .8) || near.Exists(c => Hyp(c % land.W + .5 - px, c / land.W + .5 - pz) < WAY)) continue;
                    bool free = true; for (int k = 0; k < 12 && free; k++) { double a = k * Math.PI / 6; free = Open(px + Math.Sin(a) * KEEP, pz + Math.Cos(a) * KEEP) && Open(px + Math.Sin(a) * KEEP * .5, pz + Math.Cos(a) * KEEP * .5); } if (free) { best = cost; x = px; z = pz; }
                }
                if (best < 1e9) { Yard1 = b; return true; }
            }
            return false;
        }

        // one of them comes; entry: which (Shipbook.Log), null: chosen by chance, another one than the last time. False: there is none, or no place for it
        public bool Comes1(string entry = null)
        {
            if (On) return false; var book = Book(); if (book == null || book.Log.Count == 0) { Why = "no ship has left the slip"; return false; } var L = new List<string>(book.Log); if (Leaves()) L.RemoveAt(L.Count - 1); if (L.Count > 1) L.Remove(last); if (entry == null && L.Count > 0) entry = L[(int)(Rand() * L.Count) % L.Count]; if (!Shipbook.Entry(entry, out int name, out int side, out int band)) { Why = "only the one that leaves"; return false; }
            var posts = Posts?.Invoke() ?? new List<double[]>(); if (!Anchorage(posts, out double ax, out double az)) { Why = "no place to lie"; return false; } var far = posts.ConvertAll(p => new[] { p[0], p[1], p[2] + .40 }); var sea = new Seaway(land, c => sites.Navigable(c) && land.Obj[c] == 0 && !land.Planked(c), far); var line = sea.Away(ax, az); if (line == null) { Why = "no way to the open sea"; return false; }
            way.Clear(); void Goes1(double x, double z) { if (way.Count == 0) { way.Add(new[] { x, z, 0 }); return; } var b = way[way.Count - 1]; double l = Hyp(x - b[0], z - b[1]); if (l > .2) way.Add(new[] { x, z, b[2] + l }); } Goes1(ax + TerraMath.Wdx(ax, az), az + TerraMath.Wdz(ax, az)); foreach (var q in line) Goes1(q[0] + TerraMath.Wdx(q[0], q[1]), q[1] + TerraMath.Wdz(q[0], q[1])); if (way.Count < 3) { Why = "no way"; return false; }
            { var a = way[way.Count - 2]; var b = way[way.Count - 1]; double l = Math.Max(1e-6, Hyp(b[0] - a[0], b[1] - a[1])); Goes1(b[0] + (b[0] - a[0]) / l * 9, b[1] + (b[1] - a[1]) / l * 9); }
            last = entry; Ship = new Shipbook { Step = Shipbook.ALL, Side = side, Band = band, Name = name }; Cargo1 = (name + Visits * 5) % TALES.Length; Tale = 0; Visits++; whole.Mesh = Ship.Model; goods.Mesh = "own_sr_" + Cargo1; St = "come"; T = 0; s = Long; v = CRUISES; spread = 1; turned = held = lets = 0; bids = false; var at = way[0]; X = at[0]; Z = at[1]; C = CellAt(ax, az); yaw = Heading(s) + Math.PI; Why = ""; return true;
        }
        double Long => way.Count == 0 ? 0 : way[way.Count - 1][2];
        double[] On1(double k) { k = Math.Max(0, Math.Min(Long, k)); int a = 0, b = way.Count - 1; while (b - a > 1) { int m = (a + b) / 2; if (way[m][2] <= k) a = m; else b = m; } var p = way[a]; var q = way[b]; double t = (k - p[2]) / Math.Max(1e-9, q[2] - p[2]); return new[] { p[0] + (q[0] - p[0]) * t, p[1] + (q[1] - p[1]) * t }; }
        double[] Mean(double k) { double x = 0, z = 0; for (int i = -4; i <= 4; i++) { var p = On1(k + i * .32); x += p[0] / 9; z += p[1] / 9; } return new[] { x, z }; }
        // where the way leads at a place on it, seen from the anchorage outward
        double Heading(double k) { var a = Mean(k - .5); var b = Mean(k + .5); return Math.Atan2(b[0] - a[0], b[1] - a[1]); }

        // ---- what the player does
        public string Says => TALES[Cargo1][Tale]; public void Next1() { Tale = (Tale + 1) % TALES[Cargo1].Length; Beep(587, .10, .012, "sine", 659); }
        // a good journey: it swings round and sails away
        public bool Bids() { if (St != "lies" || bids) return false; bids = true; Beep(587, 1.1, .024, "sine", 587); Beep(880, .7, .010, "sine", 880); Beep(587, 1.1, .018, "sine", 587, .7); return true; } public bool Bidden => bids || St == "goes";
        public double[] Of(double x, double y, double z) => At(hull, x, y, z);
        public bool Here(out double x, out double z) { x = z = 0; if (!On) return false; var p = At(hull, 0, 0, MIDDLE1[2]); x = p[0]; z = p[2]; return true; }
        public double Yaw => yaw;
        // where it lies at anchor: others sail round it (not warped)
        public const double OFF1 = 1.30; public bool Lies(out double x, out double z) { x = z = 0; if (St != "lies" || !Here(out double a, out double b)) return false; TerraMath.Unwarp(a, b, out x, out z); return true; }
        // the water is wanted for a race: it is gone at once, and the next one comes later
        public void Vanish() { if (!On) return; St = "off"; Hide(); glow.On = pool.On = false; Cool = Math.Max(Cool, EACH * .5); }

        public override void Update(double dt, double t)
        {
            Hide(); glow.On = pool.On = false; clock += dt; var book = Book(); if (book == null) return; if (gone < 0) gone = book.Gone; if (book.Gone != gone) { gone = book.Gone; since = 0; } since += dt;
            if (!On) { if ((Cool -= dt) > 0 || since < NEW || Leaves() || Busy != null && Busy()) return; Cool = Comes1() ? EACH + Rand() * EACH * .6 : 60; if (!On) return; }
            if (Yard1 == null || !sites.List.Contains(Yard1)) { Yard1 = null; foreach (var b in sites.List) if (b.Done && (b.T == Shipwrights.KIND || b.T == "pier")) Yard1 = b; if (Yard1 == null) { St = "off"; return; } } T += dt; switch (St)
            {
                case "come": { double most = Math.Min(CRUISES, .10 + .40 * s); bool free = Free(-1, dt); v = free ? Math.Min(most, v + .30 * dt) : Math.Max(0, v - .9 * dt); s = Math.Max(0, s - v * dt); Turns(Heading(s) + Math.PI, dt); spread = Math.Max(0, Math.Min(spread, spread - (s < 2.6 ? dt / FURLS : 0))); if (s <= 0) { St = "lies"; T = 0; v = 0; yaw = Heading(0) + Math.PI; Beep(587, 1.4, .026, "sine", 587); Beep(1408, .9, .010, "sine", 1408); Hiss(500, 200, .5, .030, .8); Say("Корабль " + Ship.Called + " зашёл проведать верфь"); } } break;
                case "lies": { spread = Math.Max(0, spread - dt / FURLS); if (T > 6) turned = Math.Min(1, turned + dt / (bids ? 8 : TURNS)); double k = SStep(0, 1, turned); yaw = Heading(0) + Math.PI * (1 + k); if (turned >= 1 && (bids || T > LIES && !Watched)) { St = "goes"; T = 0; v = 0; yaw = Heading(0); } } break;
                case "goes": { spread = Math.Min(1, spread + dt / FURLS); bool free = Free(1, dt); v = free ? Math.Min(CRUISES, v + (spread > .5 ? .22 : .04) * dt) : Math.Max(0, v - .9 * dt); s += v * dt; Turns(Heading(s), dt); if (s >= Long - .1) { St = "off"; return; } } break;
            }
            if (v > .3 && (rip -= dt) <= 0) { rip = .30; var w = At(hull, (Rand() - .5) * .5, .385, .2 + 1.2 * Rand()); Ripple?.Invoke(w[0], w[2]); }
            var p = Mean(s); double Swell(double a, double w) => Reduced ? 0 : a * Math.Sin(clock * w); double heel = Math.Max(-.08, Math.Min(.08, Helm.Wrap((St == "come" ? Heading(s - 1.2) + Math.PI : St == "goes" ? Heading(s + 1.2) : yaw) - yaw) * -.16)); double low = WaterY() - Shipwrights.DRAUGHT + MIDDLE1[1]; M4.Into(hull, M4.T(p[0], low + Swell(.012, 1.5), p[1]), M4.RY(yaw), M4.RX(Swell(.016, 1.2)), M4.RZ(heel + Swell(.014, .9)), M4.T(0, -MIDDLE1[1], -MIDDLE1[2]));
            whole.Add(hull); goods.Add(hull); rig.Crew(hull, 1); rig.Lantern(hull, EveNow, true, glow, pool, WaterY()); rig.Draw(hull, Ship, 1, spread, clock, Reduced);
        }
        void Turns(double to, double dt) { double d = Helm.Wrap(to - yaw); yaw += Math.Max(-1.1 * dt, Math.Min(1.1 * dt, d)); }
        // does nothing sail before it? It waits, but not for ever
        bool Free(int way1, double dt)
        {
            bool free = true; if (Before != null && (lets -= dt) <= 0) foreach (double d in new[] { 1.5, 2.1, 2.7 }) { var q = On1(s + way1 * d); if (Before(q[0], q[1])) free = false; } held = free ? Math.Max(0, held - dt) : held + dt; if (held > 7) { held = 0; lets = 8; } return free;
        }
    }
}
