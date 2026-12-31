// The shipyard's ship (step U86), the prototype's voy with nextLand, voyPath, voyStart, updateVoy, landFound and
// yardInfo: the next voyage goes to the first land still under the clouds in the order 1, 4, 2, 3, 5, 6, 7, 8 and costs
// its supplies; the ship leaves the slipway along the shortest water route (it passes under bridges and keeps out of
// other buildings' wet cells unless there is no other way) to a cell more than two from the yard beside that land,
// sails there at 1.25 a second turning smoothly, and when it gets there the clouds part: the land opens, its gift comes
// to the store, the residents feast, the chronicle and a toast tell it (and, later, of the old ruin standing there).
// After 3 s by the shore the ship sails back the same way. A voyage under way when the game was saved sets out again,
// free, 2.5 s after loading; if it cannot, its supplies come back.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Voyage
    {
        public sealed class LandInfo { public string Name, To; public double Cx, Cz; }

        // LANDS: name, where the voyage goes, the middle the camera flies to
        public static readonly LandInfo[] LANDS =
        {
            null,
            new LandInfo { Name = "Южная земля", To = "на юг", Cx = 22, Cz = 33.6 },
            new LandInfo { Name = "Горный остров", To = "на северо-восток", Cx = 60.6, Cz = 11 },
            new LandInfo { Name = "Лесной остров", To = "на юго-восток", Cx = 59.4, Cz = 33.4 },
            new LandInfo { Name = "Большой остров", To = "на дальний юг", Cx = 35, Cz = 53.2 },
            new LandInfo { Name = "Дальняя земля", To = "далеко на юг", Cx = 28, Cz = 87.6 },
            new LandInfo { Name = "Птичий остров", To = "на дальний юго-восток", Cx = 61.4, Cz = 87 },
            new LandInfo { Name = "Тёплая земля", To = "на самый юг", Cx = 27, Cz = 114.5 },
            new LandInfo { Name = "Коралловый атолл", To = "на самый юго-восток", Cx = 61.5, Cz = 116 },
        };

        // VOY_COST and VOY_GIFT: wood, planks, stone, food
        public static readonly int[][] VOY_COST =
        {
            null, new[] { 10, 12, 0, 16 }, new[] { 0, 16, 8, 20 }, new[] { 14, 20, 0, 24 }, new[] { 12, 16, 6, 20 },
            new[] { 16, 22, 8, 26 }, new[] { 0, 18, 10, 24 }, new[] { 18, 24, 12, 28 }, new[] { 0, 20, 12, 26 },
        };
        public static readonly int[][] VOY_GIFT =
        {
            null, new[] { 12, 0, 0, 12 }, new[] { 0, 0, 20, 0 }, new[] { 16, 0, 0, 10 }, new[] { 0, 14, 0, 18 },
            new[] { 14, 12, 0, 20 }, new[] { 0, 0, 24, 12 }, new[] { 16, 0, 16, 20 }, new[] { 0, 16, 0, 24 },
        };
        public static readonly int[] ORDER = { 1, 4, 2, 3, 5, 6, 7, 8 };
        public const double SPEED = 1.25, SCALE = 1.35;
        public const string NO_ROUTE = "Кораблю не выйти в море: вода у верфи закрыта мостами или плотиной";
        public const string BACK_HOME = "Корабль не смог снова выйти в море, припасы вернулись на склад";
        static readonly string[] COST_NAMES = { "Дерево", "Доски", "Камень", "Еда" }, LACK_NAMES = { "дерева", "досок", "камня", "еды" }, GIFT_NAMES = { "дерево", "доски", "камень", "еда" };
        static readonly int[] DX = { 1, -1, 0, 0 }, DZ = { 0, 0, 1, -1 };   // DIRS

        public string St = "none";                       // none, out, land, back
        public int K, Pi;
        public List<int> Path;
        public double X, Z, Rot, Wait;
        public int Pend;                                 // voyPend: the voyage to set out again after loading
        double pendT = 2.5, ruinT;
        // Step U700: in the campaign the shore is explored by the clock, which goes on with the game closed. The boat gets there in a minute, lies off
        // the shore, and the clouds part when the time is up. Unix seconds; 0: when the ship arrives, as on the page (and in older saves)
        public long Due;
        int Bound => St == "out" ? K : St == "none" ? Pend : 0;
        public bool Exploring => Due > 0 && Bound > 0 && !lands.LandOpen(Bound);
        public int Goal => Bound;                        // the land it is bound for, 0: none (step U704)
        public int LeftSeconds => Exploring ? (int)Math.Max(0, Due - sites.NowSeconds()) : 0;
        public double Over => Exploring ? Math.Max(0, Math.Min(1, 1 - LeftSeconds / (double)Math.Max(1, Pace.Trip(Bound, Charter)))) : 0;      // step U1229: how much of its time is behind it
        public int SkipCost => Pace.Coins(LeftSeconds, Pace.TripCoin);
        public bool CanSkip => Exploring && stock.Coins >= SkipCost;
        public bool Skip()
        {
            if (!CanSkip) return false;
            stock.Coins -= SkipCost; Due = sites.NowSeconds(); return true;
        }
        public bool AdBoost()                            // as at a building site: half an hour less, out of the day's ads
        {
            if (!Exploring || !sites.SpendAd()) return false;
            Due = Math.Max(1, Due - Construction.AdSkipSeconds); return true;
        }
        void SetClock(int k) { int s = sites.Campaign.Active ? Pace.Trip(k, Charter) : 0; Due = s > 0 ? sites.NowSeconds() + s : 0; }
        public string TripLine() => Exploring ? LANDS[Bound].Name + " · осталось " + Construction.LeftText(Math.Max(1, LeftSeconds)) : "";

        public event Action<string, bool, float> Toast;  // message, bad, seconds
        public const string BROUGHT = " Корабль привёз: "; public Func<int, bool> Nears;                    // step U1205: a land is found: before it is told; true: the player is shown it and reads its name there
        public bool Lies;                                // the ship stays off the shore while it is shown
        public const double OFF = 1.95, GLIDES = 2.6;     // cells: how far from the last of its way the ship is shown, and how far it still comes while the player looks on
        // where the ship lies, or lay, off that land, and how it is turned; false: no way there is known
        public bool Offing(int k, out double x, out double z, out double rot)
        {
            x = z = rot = 0; if (k < 1 || k >= LANDS.Length) return false; var p = K == k && St != "none" ? Path : null; if (p != null && St == "back") { p = new List<int>(p); p.Reverse(); } if (p == null) { var b = Charter ? sites.Of70("pier") ?? Yard() : Yard() ?? sites.Of70("pier"); p = b == null ? null : Route(b, k); } if (p == null || p.Count == 0) return false;
            course = p; Sails(OFF, out x, out z, out rot); return true;
        }
        List<int> course;
        // so many cells before the end of that way, its corners rounded, turned as it goes on there
        public void Sails(double back, out double x, out double z, out double rot)
        {
            (double x, double z) At(double s) { s = Math.Max(0, Math.Min(course.Count - 1, s)); int n = Math.Min(course.Count - 1, (int)s), a = course[course.Count - 1 - n], b = course[Math.Max(0, course.Count - 2 - n)]; double t = s - n; return (a % land.W + .5 + (b % land.W - a % land.W) * t, a / land.W + .5 + (b / land.W - a / land.W) * t); }
            (double x, double z) Mean(double s) { double u = 0, v = 0; for (int k = -3; k <= 3; k++) { var q = At(s + k * .45); u += q.x / 7; v += q.z / 7; } return (u, v); }
            var here = Mean(back); var on = Mean(back - .8); var was = Mean(back + .8); x = here.x; z = here.z; rot = course.Count < 2 ? 0 : Math.Atan2(on.x - was.x, on.z - was.z);
        }
        // the ship under way to that land has come to where it was shown; from there it sails home
        public void Anchor(int k, double x, double z, double rot) { if (K != k || St != "out" && St != "land") return; X = x; Z = z; Rot = rot; anchored = true; if (St == "out") Pi = Path.Count; }
        bool anchored;
        public Action<double, double> FlyTo;             // flyTo(L.cx, L.cz) in camera mode

        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Stock stock; readonly Folk folk;

        public Voyage(LandShape land, Lands lands, Construction sites, Stock stock, Folk folk)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.stock = stock; this.folk = folk;
        }

        // nextLand() and landsOpen()
        public bool Charter;
        public int Fare(int k) => 8+2*Array.IndexOf(ORDER,k);
        public string CharterReason(int k)
        {
            if(!sites.Campaign.Active || sites.Campaign.Stage<2)return "Нужен этап «Поселковая площадь»";
            if(sites.Of70("pier")==null)return "Постройте причал";
            if(k<=0 || k>8 || k!=NextLand())return "Сначала исследуйте предыдущий берег";
            if(St!="none" || Pend!=0)return "Экспедиция уже в пути";
            if(stock.Coins<Fare(k) || stock.Food<4)return "Нужно "+Fare(k)+" монет и 4 еды · не хватает "+   // step U471: say exactly what is short
                (stock.Coins<Fare(k) ? (Fare(k)-stock.Coins)+" "+IslandCampaign.CoinGen(Fare(k)-stock.Coins)+(stock.Food<4?" и ":"") : "")+(stock.Food<4 ? (4-stock.Food)+" еды" : "");
            return "";
        }

        public string SendCharter(int k)
        {
            string reason=CharterReason(k); if(reason!="")return reason;
            if(Start(k,true,true)!="ok")return "Нет прохода к берегу. Проверьте выход из бухты";
            stock.Coins-=Fare(k);stock.Food-=4;SetClock(k);return "";
        }

        public int NextLand() { foreach (int k in ORDER) if (!lands.LandOpen(k)) return k; return 0; }
        public int LandsOpen() { int n = 0; for (int k = 1; k <= 8; k++) if (lands.LandOpen(k)) n++; return n; }

        // what the save keeps (vy): the land of a voyage under way
        public int SaveK => St == "out" ? K : Pend;

        int Have(int n) => n == 0 ? stock.Wood : n == 1 ? stock.Planks : n == 2 ? stock.Stone : stock.Food;
        void Add(int n, int v) { if (n == 0) stock.Wood += v; else if (n == 1) stock.Planks += v; else if (n == 2) stock.Stone += v; else stock.Food += v; }

        // vCost(d)
        public static string CostText(int[] d)
        {
            var a = new List<string>();
            for (int n = 0; n < 4; n++) if (d[n] != 0) a.Add(COST_NAMES[n] + " " + d[n]);
            return string.Join(" · ", a);
        }

        // vLack(d)
        public string Lack(int[] d)
        {
            for (int n = 0; n < 4; n++) if (d[n] > Have(n)) return "Не хватает " + LACK_NAMES[n] + ": нужно " + d[n] + ", есть " + Have(n);
            return "";
        }

        // giftText(r)
        public static string GiftText(int[] d)
        {
            var a = new List<string>();
            for (int n = 0; n < 4; n++) if (d[n] != 0) a.Add(GIFT_NAMES[n] + " +" + d[n]);
            return string.Join(", ", a);
        }

        public Building Yard() => sites.List.Find(b => b.T == "shipyard" && b.Done);

        // voyPath(b, k, any): from the water round the yard (or, when there is none, up to three cells further out)
        // to a cell more than two steps away beside land k on level 0 or higher
        public List<int> Route(Building b, int k, bool any = false)
        {
            int own = sites.List.IndexOf(b) + 1, n = land.N;
            bool Sea(int c) => land.Heights[c] <= 1 && (any || land.Bld[c] == 0 || land.Bld[c] == own);
            var dist = new int[n]; var prev = new int[n];
            for (int c = 0; c < n; c++) dist[c] = -1;
            var q = new List<int>();
            sites.Ring(b.T, b.I, b.J, c => { if (Sea(c)) { dist[c] = 0; prev[c] = -1; q.Add(c); } return false; });
            for (int d = 2; d <= 3 && q.Count == 0; d++)
            {
                int g = 1 + d;
                for (int y = b.J - g; y <= b.J + 1 + g; y++)
                    for (int x = b.I - g; x <= b.I + 1 + g; x++)
                    {
                        if (!land.Inb(x, y)) continue;
                        int c = land.Idx(x, y);
                        if (Sea(c) && dist[c] < 0) { dist[c] = 0; prev[c] = -1; q.Add(c); }
                    }
            }
            bool Goal(int c)
            {
                int ci = c % land.W, cj = c / land.W;
                for (int e = 0; e < 4; e++)
                {
                    int x = ci + DX[e], y = cj + DZ[e];
                    if (land.Inb(x, y) && land.Region[land.Idx(x, y)] == k && land.Heights[land.Idx(x, y)] >= 2) return true;
                }
                return false;
            }
            for (int h = 0; h < q.Count; h++)
            {
                int c = q[h];
                if (dist[c] > 2 && Goal(c))
                {
                    var p = new List<int>();
                    for (int e = c; e >= 0; e = prev[e]) p.Add(e);
                    p.Reverse();
                    return p;
                }
                int i = c % land.W, j = c / land.W;
                for (int e = 0; e < 4; e++)
                {
                    int x = i + DX[e], y = j + DZ[e];
                    if (!land.Inb(x, y)) continue;
                    int nc = land.Idx(x, y);
                    if (dist[nc] >= 0 || !Sea(nc)) continue;
                    dist[nc] = dist[c] + 1; prev[nc] = c; q.Add(nc);
                }
            }
            return any ? null : Route(b, k, true);
        }

        // voyStart(k, free): "none", "no route", "lack" or "ok"
        public string Start(int k, bool free = false, bool charter=false)
        {
            var b = charter ? sites.Of70("pier") : Yard();
            if (b == null || (!free && Pend!=0) || k <= 0 || k > 8 || lands.LandOpen(k) || St != "none") return "none";
            var p = Route(b, k);
            if (p == null) { if (!free) Toast?.Invoke(NO_ROUTE, true, 4.2f); return "no route"; }
            if (!free)
            {
                var d = VOY_COST[k]; string miss = Lack(d);
                if (miss.Length > 0) { Toast?.Invoke(miss, true, 2.6f); return "lack"; }
                for (int n = 0; n < 4; n++) Add(n, -d[n]);
                Charter = charter; SetClock(k);
                Toast?.Invoke("Корабль сошёл со стапеля и поплыл " + LANDS[k].To + ". " + (Due > 0 ? "Разведка займёт " + Construction.LeftText(Pace.Trip(k, charter)) : "Следите за облаками!"), false, 4.2f);
            }
            Charter=charter; St = "out"; K = k; Path = p; Pi = 0;
            if (free && Due > 0 && sites.NowSeconds() > Due - Pace.Trip(k, charter) + 60) Pi = p.Count - 1;   // it set out before the game was closed and lies off the shore
            X = p[Pi] % land.W + .5; Z = p[Pi] / land.W + .5;
            Rot = double.IsNaN(b.Rot) ? 0 : b.Rot; Wait = 1.2;
            return "ok";
        }

        // updateVoy(dt, t), and the voyage set out again after loading
        public void Update(double dt)
        {
            if (RuinNote != null && (ruinT -= dt) <= 0) { Toast?.Invoke(RuinNote, false, 6f); RuinNote = null; }
            if (Pend > 0)
            {
                if (lands.LandOpen(Pend)) { Pend = 0; Due = 0; }
                else if ((pendT -= dt) <= 0)
                {
                    int k = Pend; Pend = 0;
                    if (Start(k, true, Charter) != "ok")
                    {
                        var d = VOY_COST[k];
                        if(Charter) {stock.Coins+=Fare(k);stock.Food+=4;}
                        else for (int n = 0; n < 4; n++) Add(n, d[n]);
                        Due = 0; Toast?.Invoke(BACK_HOME, true, 4.6f);
                    }
                }
            }
            if (St == "none") return;
            if (St == "out" && Due > 0 && sites.NowSeconds() >= Due) { Due = 0; Found(K); }
            if (St == "land")
            {
                if (Lies) return; if ((Wait -= dt) <= 0) { St = "back"; Path.Reverse(); Pi = anchored ? Math.Min(3, Path.Count - 1) : 0; anchored = false; }
                return;
            }
            if ((Wait -= dt) > 0) return;
            if (Pi >= Path.Count)
            {
                if (St == "out") { if (Due > 0) return; St = "land"; Wait = 3; Found(K); }
                else St = "none";
                return;
            }
            int c = Path[Pi];
            double tx = c % land.W + .5, tz = c / land.W + .5, dx = tx - X, dz = tz - Z, dd = Math.Sqrt(dx * dx + dz * dz), sp = SPEED * dt;
            if (dd <= sp) { X = tx; Z = tz; Pi++; }
            else { X += dx / dd * sp; Z += dz / dd * sp; }
            if (dd > .01)
            {
                double a = Math.Atan2(dx, dz) - Rot;
                a = Math.Atan2(Math.Sin(a), Math.Cos(a));
                Rot += a * Math.Min(1, dt * 2.2);
            }
        }

        // where the ship is drawn: bobbing on the water, rocking a little (its turn about y is Rot)
        public static double Bob(double t) => LandShape.WATER - .08 + Math.Sin(t * 1.6) * .03;
        public static double Roll(double t) => Math.Sin(t * 1.1) * .04;
        public static double Pitch(double t) => Math.Sin(t * 1.3 + 1) * .05;

        // landFound(k): the clouds part over the land
        public void Found(int k)
        {
            if (lands.LandOpen(k)) return;
            var L = LANDS[k]; var g = VOY_GIFT[k];
            lands.Open[k] = true; land.ObjVersion++; sites.Version++;   // revealLand: the trees and the ruins there show
            for (int n = 0; n < 4; n++) Add(n, g[n]);
            folk?.StartFest(10);
            folk?.ChronOnce("land" + k); if (Nears != null && Nears(k)) return;      // a page tells it then (Core/Newfound)
            Toast?.Invoke("Корабль доплыл до новой земли «" + L.Name + "»: облака расходятся! " + (sites.Campaign.Active ? "На открытом острове можно строить жильё и места досуга. Мост откроет дорогу работникам." : "Проложите туда мост, чтобы жители могли там строить.") + BROUGHT + GiftText(g), false, 7f);
            FlyTo?.Invoke(L.Cx, L.Cz);
            if (k - 1 < Construction.NewRuins.Length)
            {
                string rt = Construction.NewRuins[k - 1];
                if (sites.List.Exists(b => b.T == rt && b.Ruin)) { RuinNote = "На земле «" + L.Name + "» видны руины: " + Construction.Kinds[rt].Name.ToLowerInvariant() + ". Когда туда проведут мост, их можно восстановить"; ruinT = 7.6; }
            }
        }

        // the ruin's toast, told 7.6 s after the land's
        public string RuinNote;

        // step U514: where the campaign boat is, for the islands tab and the pier's panel; "" when it is home
        public string BoatLine() => St == "none" && Pend == 0 ? "" : St != "none" && K > 0 && K < LANDS.Length
            ? (St == "back" ? "Лодка возвращается домой" : (Due > 0 && Pi >= Path.Count ? "Разведчики изучают берег «" : "Лодка идёт к берегу «") + LANDS[K].Name + "»" + (Due > 0 ? " · осталось " + Construction.LeftText(Math.Max(1, LeftSeconds)) : ""))
            : Exploring ? "Разведчики изучают берег «" + LANDS[Pend].Name + "» · осталось " + Construction.LeftText(Math.Max(1, LeftSeconds)) : "Корабль выполняет рейс";

        // yardInfo()
        public string Info()
        {
            int k = NextLand();
            if (St == "out") return "Корабль в плавании: плывёт " + LANDS[K].To + (Due > 0 ? " · осталось " + Construction.LeftText(Math.Max(1, LeftSeconds)) : "");
            if (St == "land") return "Корабль у берега новой земли";
            if (St == "back") return "Корабль возвращается на верфь";
            if (k == 0) return "Все новые земли открыты: Южная, Дальняя и Тёплая земля, Горный, Лесной, Большой и Птичий остров, Коралловый атолл";
            return "Открыто земель " + LandsOpen() + " из 8. Следующее плавание " + LANDS[k].To + ": " + CostText(VOY_COST[k]);
        }

        // the panel's «Снарядить плавание»: shown for the finished yard while no voyage is under way and a land is left
        public bool CanSail(Building b) => b != null && b.T == "shipyard" && b.Done && St == "none" && Pend == 0 && NextLand() != 0;
    }
}
