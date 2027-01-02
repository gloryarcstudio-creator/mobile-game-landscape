// Building (step U11): the first three buildings of a new game from the prototype's quick menu (v122):
// «Дом с крыльцом» (house, cottage style), «Дом лесорубов» (lumber) and «Хижина собирателя» (gather).
// A port of lockReason, placeCheck (the parts a 2×2 building on open land uses), reach / bReached, lack / pay,
// suggestSpot and the 'place' branch of confirmOp: the place is paid for at once and becomes a building site;
// free residents walk to it (assignWork) and build it in time × BUILD_K seconds, two at a time (finishBuilding).
// Step U12: a finished workplace takes its first worker (finishBuilding), see Folk for the work itself.
// Step U26: restoring the ruins (restoreRuin): the panel's «Восстановить» pays B[t].restore and the ruin becomes a
// building site the residents restore; a restored place then works (worksAs): see Restore, Finish, PopCap, Comfort.
// Step U27: taking a building down in the «Убрать» mode (demolishAsk, demolish): half of its price comes back.
// Not here yet: the other buildings and 4×4 ones, finds and caches under a new building.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    // one entry of the prototype's buildings[]: the hall and the ruins of a new game come first, in their order
    public sealed class Building
    {
        public long VenueSince;
        public bool LocalCrew;
        public int Pic;              // step U1284: the player's picture on its wall (Core/Artbook: Id); 0: none
        public int Taste;            // step U1222: how the player likes its rooms (Core/Homestyle)
        public string Pot;           // step U1235: what the player has shaped at the potter's wheel and given to this house (Claypot.Saved); null: nothing
        public string Posy;          // step U1238: the nosegay from the player's own flower bed that stands there (Ownbed.Cut); null: none
        public string Loaf;          // step U1243: the player's own loaf on the table, and when it was brought (Core/Treatloaf)
        public int Gifts;            // step U1210: what the neighbours brought to the housewarming, a bit for each of Housewarming.GIFTS: it stays in the house
        public int Iron;             // step U1227: what the smith has put up on it, a bit for each kind of Core/Ironfits
        public double Quiet;         // when builders are called again, by the residents' clock (step U701; not saved)
        public int Helped;           // step U1263: so many times the player has helped here
        public long BuildSince;      // step U499: campaign sites run on the clock from the first builder's work, 0 until then
        public string T;             // b.t
        public string Style;         // b.style: "cottage" for a house
        public int I, J;             // corner cell
        public int Lvl = 1;
        public bool Done, Ruin;
        public bool NewTier;         // b.newTier: a house design built straight at level 2, not lived in until it is finished (step U100)
        public double Prog;          // 0..1 while building
        public int Nb;               // b.nb: residents on their way to build it or building it
        public int KeepW;            // b.keepW: workers to take back after an upgrade (upgrades come later)
        public double Pop = -1;      // seconds left of the little jump when it is finished (pops, .55 s), -1 when none
        public int Look;             // step U898: which of the three houses of its style it is, plus one; 0: by its place, as on the page (HouseVariant). A house that moves keeps its own
        public int Wall, Roof;       // step U856: the colours it was painted with (Core/Paintwork), 0: its own
        public double Rot = double.NaN;   // b.rot: where the shipyard's slipway looks (yardRot, step U85); NaN works it out
    }

    public sealed class BuildKind
    {
        public string Name;
        public int Wood, Stone, Planks;
        public double Time;
        public int Max;              // workers it takes (B[t].max), 0 for a house
        public string Desc = "";
        public int[] Restore;        // wood, planks, stone to restore a ruin
        public bool One;             // B[t].one: only one in the settlement
        public string Ok = "";       // B[t].ok: the panel line of a finished building that takes no workers
    }

    public sealed class Construction
    {
        public const double BUILD_K = 1.5;
        public static readonly Dictionary<string, BuildKind> Kinds = new Dictionary<string, BuildKind>
        {
            { "house", new BuildKind { Name = "Дом с крыльцом", Wood = 4, Time = 5, Desc = "Два места для жителей. Можно надстроить мансарду." } },
            // the bay house designs (step U100): B[k] as the prototype makes it from bayDesigns, bayStyleNames and bayUp
            { "bayForest", new BuildKind { Name = "Лесной сруб", Wood = 5, Time = 6, Desc = "Два места. Дом можно улучшить." } },
            { "bayStone", new BuildKind { Name = "Дом каменщика", Stone = 6, Time = 6, Desc = "Два места. Дом можно улучшить." } },
            { "bayStilt", new BuildKind { Name = "Дом на сваях", Wood = 8, Time = 6, Desc = "Два места. Ставится на границе берега и мелководья." } },   // step U101
            { "bayAttic", new BuildKind { Name = "Дом с мансардой", Wood = 10, Time = 6, Desc = "Готовый улучшенный дом на четверых." } },
            { "bayForest2", new BuildKind { Name = "Лесной теремок", Wood = 12, Time = 6, Desc = "Готовый улучшенный дом на четверых." } },
            { "bayStone2", new BuildKind { Name = "Каменный особняк", Stone = 14, Time = 6, Desc = "Готовый улучшенный дом на четверых." } },
            { "bayStilt2", new BuildKind { Name = "Дом с галереей", Wood = 16, Time = 6, Desc = "Готовый улучшенный дом на четверых." } },
            { "teahouse", new BuildKind { Name = "Чайная у пролива", Wood = 6, Time = 5, One = true, Desc = "Уют +2. За портовую марку можно открыть летнюю террасу.", Ok = "Уют +2" } },
            { "portbank", new BuildKind { Name = "Портовый банк", Wood = 6, Stone = 4, Time = 7, One = true, Desc = "Копит одну портовую марку за 30 минут. В кассе помещаются две." } },
            { "lumber", new BuildKind { Name = "Дом лесорубов", Wood = 3, Time = 4, Max = 2, Desc = "Лесорубы сами рубят деревья поблизости и носят дерево на склад." } },
            { "gather", new BuildKind { Name = "Хижина собирателя", Wood = 3, Time = 3, Max = 2, Desc = "Собиратели сами собирают ягоды с кустов и приносят еду." } },
            { "sawmill", new BuildKind { Name = "Лесопилка", Wood = 6, Stone = 2, Time = 6, Max = 1, Desc = "Делает 2 доски из 2 дерева, пока на складе не меньше 12 дерева и меньше 20 досок." } },
            { "pier", new BuildKind { Name = "Причал", Wood = 8, Time = 5, One = true, Desc = "Причал с лодкой. Отсюда можно отправиться к рыбакам.", Ok = "Работает: рыбаки приносят на 1 еды больше" } },
            { "store", new BuildKind { Name = "Склад", Wood = 5, Stone = 3, Time = 5, Desc = "Сюда тоже несут ресурсы, путь короче. Каждый склад вмещает ещё 30 каждого ресурса." } },   // step U37
            { "fisher", new BuildKind { Name = "Рыбацкая хижина", Wood = 4, Time = 4, Max = 2, Desc = "Рыбаки ловят рыбу у берега и приносят еду. Ставится у воды." } },   // step U35
            { "farm", new BuildKind { Name = "Ферма", Wood = 5, Time = 5, Max = 2, Desc = "Фермеры растят урожай прямо на поле. Колодец рядом прибавляет еды." } },   // step U36
            { "bakery", new BuildKind { Name = "Пекарня", Wood = 4, Planks = 2, Stone = 3, Time = 6, Max = 1, One = true, Desc = "Пекарь берёт 2 еды со склада и печёт из них 5. Работает, пока на складе не меньше 6 еды." } },   // step U39
            { "carpenter", new BuildKind { Name = "Столярная", Wood = 5, Planks = 3, Time = 5, Max = 1, One = true, Desc = "Столяр делает мебель из 2 досок. Каждая мебель добавляет уют, до 2 на дом." } },   // step U41
            { "weaver", new BuildKind { Name = "Ткацкая мастерская", Wood = 5, Planks = 2, Time = 5, Max = 1, One = true, Desc = "Ткач делает ткань изо льна с фермы. Каждая ткань добавляет уют, до 2 на дом." } },   // step U41
            { "tools", new BuildKind { Name = "Мастерская инструментов", Planks = 4, Stone = 4, Time = 6, One = true, Desc = "С хорошими инструментами любая работа идёт на четверть быстрее.", Ok = "Работает: любая работа идёт на четверть быстрее" } },   // step U40
            { "market", new BuildKind { Name = "Рынок", Planks = 4, Stone = 2, Time = 6, Desc = "Обмен излишков на то, чего не хватает." } },   // step U38
            { "quarry", new BuildKind { Name = "Каменоломня", Wood = 5, Time = 5, Max = 2, Desc = "Каменотёсы добывают камень из скалы. Ставится рядом со скалой." } },   // step U34
            { "explorer", new BuildKind { Name = "Дом исследователей", Wood = 6, Planks = 12, Time = 6, Max = 2, One = true, Desc = "Исследователи идут к краю облаков и открывают скрытую землю на востоке." } },   // step U31
            { "museum", new BuildKind { Name = "Кабинет находок", Wood = 8, Planks = 8, Stone = 6, Time = 7, One = true, Desc = "Здесь хранят находки жителей, и свободные жители приходят их рассматривать. Каждая собранная коллекция добавляет 1 уют." } },   // step U88
            { "shipyard", new BuildKind { Name = "Верфь", Wood = 14, Planks = 18, Stone = 10, Time = 10, One = true, Desc = "Главное здание у воды, площадка 4×4. На верфи строят корабль, и он уплывает к далёким землям под облаками." } },   // step U85
            { "school", new BuildKind { Name = "Школа", Wood = 16, Planks = 22, Stone = 8, Time = 12, One = true, Desc = "Главное здание, площадка 4×4. Днём сюда ходят дети: на уроках они в классе, а на переменке бегают по двору. Добавляет 3 уюта.", Ok = "Днём дети ходят сюда на уроки, а по звонку выбегают на перемену. Школа добавляет 3 уюта" } },   // step U90
            { "windmill", new BuildKind { Name = "Ветряная мельница", Wood = 20, Planks = 16, Stone = 12, Time = 12, One = true, Desc = "Главное здание, площадка 4×4. Мельница поворачивает крылья навстречу ветру. Каждая доставка еды с ферм даёт на 1 больше.", Ok = "Мельница мелет зерно с ферм: каждая доставка еды с ферм даёт на 1 больше" } },   // step U89
            { "inn", new BuildKind { Name = "Постоялый двор", Wood = 18, Planks = 20, Stone = 10, Time = 12, One = true, Desc = "Главное здание, площадка 4×4. Здесь останавливаются путники с торговых кораблей. При дворе есть место ещё для 3 жителей.", Ok = "Путники с кораблей сидят за длинным столом во дворе. При дворе есть место ещё для 3 жителей" } },   // step U92
            { "stable", new BuildKind { Name = "Конюшня", Wood = 20, Planks = 12, Stone = 6, Time = 12, One = true, Desc = "Главное здание, площадка 4×4. В загоне пасётся лошадь, а телега подвозит брёвна и камень на стройки: строительство идёт на четверть быстрее.", Ok = "Телега подвозит материалы на стройки: строительство идёт на четверть быстрее" } },   // step U94
            { "nhall", new BuildKind { Name = "Народный дом", Wood = 22, Planks = 24, Stone = 12, Time = 12, One = true, Desc = "Главное здание, площадка 4×4, строят только на новой земле. Второе место для праздников: жители и дети с новых земель празднуют здесь, а не у далёкой ратуши. Над площадью вьётся флаг, а тёплыми вечерами у крыльца играет гармонист. Уют поселения +2.", Ok = "Жители с новых земель празднуют у Народного дома, а тёплыми вечерами у крыльца играет гармонист. Уют поселения +2" } },   // step U96
            { "boats", new BuildKind { Name = "Лодочная станция", Wood = 18, Planks = 20, Stone = 6, Time = 10, One = true, Desc = "Главное здание у воды, площадка 4×4. Её ставят на низком берегу у открытой воды, как верфь, и мостки смотрят на воду. Днём жители берут лодки и катаются по воде, а к вечеру возвращаются к мосткам. Уют поселения +2.", Ok = "Днём жители катаются на лодках, а к вечеру возвращаются к мосткам. Уют поселения +2" } },   // step U98
            // the buildings of a new game: names, what restoring a ruin costs (wood, planks, stone), how long it takes
            // and what the restored place does (B[t].restore, time, ok; step U26)
            { "hall", new BuildKind { Name = "Дом управления" } },
            { "oldq", new BuildKind { Name = "Старая каменоломня", Restore = new[] { 6, 10, 0 }, Time = 8, Ok = "Работает: каждая доставка камня даёт на 1 больше" } },
            { "mill", new BuildKind { Name = "Старая мельница", Restore = new[] { 0, 10, 6 }, Time = 8, Ok = "Работает: каждая доставка еды даёт на 1 больше" } },
            { "garden", new BuildKind { Name = "Садовый домик", Restore = new[] { 0, 8, 4 }, Time = 6, Ok = "Сад плодоносит: фрукты собирают собиратели" } },
            { "light", new BuildKind { Name = "Старый маяк", Restore = new[] { 0, 20, 30 }, Time = 12, Ok = "Маяк светит по вечерам: рыбаки приносят на 1 еды больше" } },
            { "pavil", new BuildKind { Name = "Старая беседка", Restore = new[] { 20, 14, 0 }, Time = 10, Ok = "В беседке собираются по вечерам: уют +2" } },
            { "obs", new BuildKind { Name = "Старая обсерватория", Restore = new[] { 20, 18, 30 }, Time = 12, Ok = "Звездочёт помогает искать: находки попадаются вдвое чаще" } },
            { "tower", new BuildKind { Name = "Смотровая башня", Restore = new[] { 30, 20, 20 }, Time = 12, Ok = "С башни видно всю долину: в поселении есть место ещё для 2 жителей" } },
            { "manor", new BuildKind { Name = "Старая усадьба", Restore = new[] { 24, 22, 14 }, Time = 14, Ok = "В усадьбе снова живут: в поселении есть место ещё для 4 жителей" } },
            { "fort", new BuildKind { Name = "Горная крепость", Restore = new[] { 0, 18, 40 }, Time = 16, Ok = "По вечерам на башне горит сигнальный огонь: торговый корабль приходит вдвое чаще" } },
            { "lodge", new BuildKind { Name = "Лесная сторожка", Restore = new[] { 18, 14, 8 }, Time = 12, Ok = "Лесник бережёт лес: каждая доставка дерева даёт на 1 больше" } },
            { "terem", new BuildKind { Name = "Старый терем", Restore = new[] { 30, 26, 12 }, Time = 16, Ok = "В тереме снова собираются по вечерам: уют поселения +3" } },
            { "apiary", new BuildKind { Name = "Старая пасека", Restore = new[] { 22, 18, 6 }, Time = 12, Ok = "Пчёлы снова носят мёд: собиратели приносят на 1 еды больше" } },
            { "birdst", new BuildKind { Name = "Птичья станция", Restore = new[] { 16, 20, 8 }, Time = 12, Ok = "Наблюдатели снова ведут журнал птиц: уют поселения +2" } },
        };
        // the quick menu (showSimple122): a building other than the house is left out while it is locked
        // (step U25: the sawmill, which the prototype lists under «Все здания», joins it until the catalogue is ported;
        // step U31: so does the house of explorers; step U34: the quarry, which is in the quick menu; step U35: the
        // fishers' hut; step U36: the farm; step U37: the store; step U38: the market; step U39: the bakery;
        // step U40: the tools workshop; step U41: the weaver's and the carpenter's; step U85: the shipyard)
        static Construction()
        {
            foreach (var v in IslandCampaign.Venues)
                Kinds.Add(v.Key,new BuildKind { Name=v.Name, Wood=v.Wood, Stone=v.Stone, Time=7, Desc=v.Offer+". Копит до трёх праздников." });
        }

        public readonly IslandCampaign Campaign;
        internal void NotifyChapter(string message) => Toast?.Invoke(message,false);
        public static readonly string[] Menu = { "house", "bayForest", "bayStone", "bayStilt", "bayAttic", "bayForest2", "bayStone2", "bayStilt2", "lumber", "gather", "teahouse", "portbank", "songcourt", "ringyard", "feastgrove", "dyefair", "store", "fisher", "pier", "farm", "weaver", "quarry", "sawmill", "carpenter", "market", "bakery", "tools", "explorer", "museum", "shipyard", "school", "windmill", "inn", "stable", "nhall", "boats" };

        // upgrades (step U16): UP as the running prototype has it (wood, planks, stone per level), the house by its
        // style (bayUp), what an upgrade gives when it is not one more worker (UP_TXT), and the house names (bayStyleNames)
        public static readonly Dictionary<string, int[][]> UP = new Dictionary<string, int[][]>
        {
            { "lumber", new[] { new[] { 7, 0, 0 } } },
            { "gather", new[] { new[] { 6, 0, 0 } } },
            { "sawmill", new[] { new[] { 0, 6, 6 } } },
            { "quarry", new[] { new[] { 0, 0, 8 } } },
            { "fisher", new[] { new[] { 4, 5, 0 } } },
            { "farm", new[] { new[] { 0, 6, 3 } } },
            { "store", new[] { new[] { 0, 6, 6 } } },
            { "market", new[] { new[] { 0, 8, 6 } } },
        };
        public static readonly Dictionary<string, int[]> BayUp = new Dictionary<string, int[]>
        {
            { "cottage", new[] { 6, 0, 0 } }, { "forest", new[] { 7, 0, 0 } }, { "stone", new[] { 0, 0, 8 } }, { "stilt", new[] { 8, 0, 0 } },
        };
        public static readonly Dictionary<string, string> UpTxt = new Dictionary<string, string>
        {
            { "house", "+2 жителя" }, { "farm", "+1 еда с урожая" }, { "market", "новые обмены" }, { "store", "ещё +30 вместимости" },
        };
        public static readonly Dictionary<string, string[]> StyleNames = new Dictionary<string, string[]>
        {
            { "cottage", new[] { "Дом с крыльцом", "Дом с мансардой" } }, { "forest", new[] { "Лесной сруб", "Лесной теремок" } },
            { "stone", new[] { "Дом каменщика", "Каменный особняк" } }, { "stilt", new[] { "Дом на сваях", "Дом с галереей" } },
        };

        public readonly List<Building> List = new List<Building>();
        public readonly LandShape Land;
        public readonly Lands Lands;
        public readonly Earthworks Works;
        public Stock Stock => Works.Stock;
        public Folk Folk;                                   // set by the owner; wakes residents and checks who is free
        public Func<string> MarketInfo;                     // step U517: the trade ship (TradeShip.MarketLine)
        public Func<string> TripInfo;                       // step U700: the land being explored and the time left, "" when there is none (Voyage.TripLine)
        public Func<string> PierInfo;                       // step U514: the campaign boat's whereabouts (Voyage.BoatLine)
        public Func<string> YardInfo;                       // yardInfo(): the shipyard's line in the panel (Core/Voyage, step U86)
        public event Action<string, bool> Toast;
        public event Action<Building> Finished;
        public int Version;                                 // goes up when a building is added or finished

        // Level pads on the starting island. Each is still checked against the live settlement.
        public static readonly int[,] StarterLots = {
            { 15, 13 }, { 10, 15 }, { 16, 10 }, { 8, 12 }, { 18, 13 }, { 8, 17 }, { 12, 16 }, { 4, 12 }, { 9, 19 }, { 4, 18 }, { 7, 20 }, { 3, 21 }, { 4, 9 }, { 6, 5 }, { 2, 6 }, { 9, 3 }, { 13, 4 }, { 3, 3 }, { 13, 10 }, { 6, 23 }, { 10, 24 }, { 13, 25 }
        };

        static readonly int[,] StraitLots = {
            {15, 13}, {15, 10}, {18, 13}, {12, 10}, {10, 13}, {18, 10}, {10, 16}, {15, 15}, {18, 16}, {10, 10}, {8, 13}, {12, 16}, {16, 7}, {19, 7}, {10, 7}, {7, 10}, {17, 19}, {9, 18}, {13, 19}, {7, 15}, {5, 12}, {12, 5}, {9, 4}, {6, 7}, {4, 16}, {16, 4}, {5, 18}, {8, 20}
        };
        public int[,] HomeLots => Land.ArtRevision >= 448 ? StraitLots : StarterLots;

        public const int SealInterval = 1800;
        public static Func<long> Clock = () => DateTimeOffset.UtcNow.ToUnixTimeSeconds();   // the wall clock; the headless stand sets its own before the game is loaded
        public Func<long> NowSeconds = () => Clock();
        public long BankSince;
        public int ReadySeals(long now)
        {
            if (BankSince <= 0 || !WorksAs("portbank") || now <= BankSince) return 0;
            return (int)Math.Min(2L, (now - BankSince) / SealInterval);
        }

        public int CollectSeals()
        {
            long now = NowSeconds();
            int amount = ReadySeals(now);
            if (amount == 0) return 0;
            BankSince = amount == 2 ? now : BankSince + SealInterval;
            Stock.Seals += amount;
            return amount;
        }

        public bool OpenTeaTerrace(Building tea)
        {
            if (tea == null || tea.T != "teahouse" || !tea.Done || tea.Ruin || tea.Lvl != 1
                || !List.Contains(tea) || Stock.Seals < 1) return false;
            Stock.Seals--;
            tea.Lvl = 2;
            Version++;
            return true;
        }

        public Construction(LandShape land, Lands lands, Earthworks works)
        {
            Land = land; Lands = lands; Works = works;
            Campaign=new IslandCampaign(this); works.LayerLock=Campaign.EarthLock;
            works.GateLast = cs => GateLast(cs);   // earthReason's gate rule (step U92)
        }

        public Func<int> InnGuests;   // the travellers staying at the inn now (gst without lv), from the inn's yard (step U93)
        public Func<bool, string> CartInfo;   // info70('stable'): where the stable's cart is, given whether its way out is shut (step U95)
        public Func<string> BoatsInfo;        // rwInfo73: where the boats are (step U99)

        // the buildings of a new game, in the prototype's order (bld cells hold their number + 1)
        public void AddStart(string t, int i, int j, bool ruin)
        {
            List.Add(new Building { T = t, I = i, J = j, Ruin = ruin, Done = true, Prog = 1, Style = t == "house" ? "cottage" : null });
        }

        public Building Hall => List.Count > 0 ? List[0] : null;

        // bOf70(t): the finished building of a kind, not under the clouds
        public Building Of70(string t)
        {
            var b = List.Find(x => x.T == t && x.Done && !x.Ruin);
            return b != null && !Lands.Hidden(Land.Idx(b.I, b.J)) ? b : null;
        }

        // festHall72(x, z): the hall or the people's hall, whichever is nearer (step U97); null when neither stands
        public Building FestHall(double x, double z)
        {
            Building h = Hall, nb = Of70("nhall");
            if (h == null || nb == null) return nb ?? h;
            return Math.Sqrt((nb.I + 1 - x) * (nb.I + 1 - x) + (nb.J + 1 - z) * (nb.J + 1 - z)) < Math.Sqrt((h.I + 1 - x) * (h.I + 1 - x) + (h.J + 1 - z) * (h.J + 1 - z)) ? nb : h;
        }

        // indexBuildings(): bld holds each building's number + 1 on the cells it covers
        public void IndexBuildings()
        {
            Array.Clear(Land.Bld, 0, Land.Bld.Length);
            // step U980: the houses of the neighbouring settlements are on no list, and bears, deer and armadillos stood in the huts: nobody who looks for a place on the map asked about them. Taken, but by no building of ours
            if (Land.ArtRevision >= 455) for (int c = 0; c < Land.N; c++) if (Land.NeighbourAt(c)) Land.Bld[c] = LandShape.THEIRS;
            for (int k = 0; k < List.Count; k++)
                foreach (int c in Cells(List[k].T, List[k].I, List[k].J)) Land.Bld[c] = (byte)(k + 1);
            Version++;
        }

        static readonly int[] DX = { 1, -1, 0, 0 }, DZ = { 0, 0, 1, -1 };

        public static bool Big(string t) => t == "manor" || t == "fort" || t == "lodge" || t == "terem" || t == "apiary" || t == "birdst"
                                            || t == "shipyard" || t == "school" || t == "windmill" || t == "inn" || t == "stable" || t == "nhall" || t == "boats";

        // bCells(b): the cells under a building
        public List<int> Cells(string t, int i, int j)
        {
            int g = Big(t) ? 1 : 0; var a = new List<int>();
            for (int dj = -g; dj < 2 + g; dj++)
                for (int di = -g; di < 2 + g; di++)
                    if (Land.Inb(i + di, j + dj)) a.Add(Land.Idx(i + di, j + dj));
            return a;
        }

        // ring(b, fn): the cells around a building (its own cells left out)
        public bool Ring(string t, int bi, int bj, Func<int, bool> fn)
        {
            int g = Big(t) ? 1 : 0;
            for (int j = bj - 1 - g; j <= bj + 2 + g; j++)
                for (int i = bi - 1 - g; i <= bi + 2 + g; i++)
                {
                    if (!Land.Inb(i, j)) continue;
                    if (i >= bi - g && i <= bi + 1 + g && j >= bj - g && j <= bj + 1 + g) continue;
                    if (fn(Land.Idx(i, j))) return true;
                }
            return false;
        }

        // storeCap(): the hall's 40 and 30 for each store, 60 once it is upgraded (a store being upgraded keeps its 30)
        public const int STORE_ADD = 30;
        public int StoreCap()
        {
            int n = Folk.STORE_BASE;
            foreach (var b in List)
                if (b.T == "store") n += b.Done ? STORE_ADD * (b.Lvl >= 2 ? 2 : 1) : b.Lvl >= 2 ? STORE_ADD : 0;
            return n;
        }

        // inRing(c, b)
        public bool InRing(int c, Building b)
        {
            int g = Big(b.T) ? 1 : 0, i = c % Land.W, j = c / Land.W;
            return i >= b.I - 1 - g && i <= b.I + 2 + g && j >= b.J - 1 - g && j <= b.J + 2 + g && Land.Bld[c] == 0;
        }

        bool Walkable(int c) => !Land.NeighbourAt(c) && (Land.Heights[c] >= 2 || Land.BridgeAt[c] == 1);   // walkable(c, realH)

        // reach(realH): every cell the residents can walk to from the hall (clouds do not stop it, as in the prototype)
        public Approach Access;       // step U887: ways up to what is cut off; null on the page
        public byte[] Reach()
        {
            var r = new byte[Land.N]; var q = new List<int>();
            var h = Hall;
            if (h == null) return r;
            Ring(h.T, h.I, h.J, c => { if (Walkable(c) && Land.Bld[c] == 0) { r[c] = 1; q.Add(c); } return false; });
            while (q.Count > 0)
            {
                int c = q[q.Count - 1]; q.RemoveAt(q.Count - 1);
                int i = c % Land.W, j = c / Land.W; double l = Land.Lvl(c);
                for (int d = 0; d < 4; d++)
                {
                    int ni = i + DX[d], nj = j + DZ[d];
                    if (!Land.Inb(ni, nj)) continue;
                    int nc = Land.Idx(ni, nj);
                    if (r[nc] != 0 || Land.Bld[nc] != 0 || !Walkable(nc)) continue;
                    if (Math.Abs(Land.Lvl(nc) - l) > 1.01 && !Land.StairJoins(c, nc)) continue;
                    r[nc] = 1; q.Add(nc);
                }
            }
            return r;
        }

        bool Reached(string t, int i, int j, byte[] r) => Ring(t, i, j, c => r[c] == 1);
        public bool Reached(Building b, byte[] reach) => Reached(b.T, b.I, b.J, reach);

        // lockReason(kind) for the quick menu: one pier, after the first woodcutters' lodge (step U18)
        // bayDesigns: the house designs of the quick menu, their style and level (step U100; the stilt houses step U101)
        public sealed class Design { public string Style; public int Level; }
        public static readonly Dictionary<string, Design> Designs = new Dictionary<string, Design>
        {
            { "house", new Design { Style = "cottage", Level = 1 } }, { "bayForest", new Design { Style = "forest", Level = 1 } },
            { "bayStone", new Design { Style = "stone", Level = 1 } }, { "bayAttic", new Design { Style = "cottage", Level = 2 } },
            { "bayForest2", new Design { Style = "forest", Level = 2 } }, { "bayStone2", new Design { Style = "stone", Level = 2 } },
            { "bayStilt", new Design { Style = "stilt", Level = 1 } }, { "bayStilt2", new Design { Style = "stilt", Level = 2 } },
        };

        public static bool Stilt(Building b) => b.T == "house" && b.Style == "stilt";

        // stiltShore117(b): where the stilt house's boardwalk meets the shore, the dry free cell around it nearest the house
        // (one the residents reach now and a low one preferred), and the house turns its door that way (step U101)
        public bool StiltShore(int bi, int bj, byte[] r, out V3 home, out V3 foot)
        {
            double hx = bi + 1, hz = bj + 1;
            var h0 = new V3(hx + TerraMath.Wdx(hx, hz), Land.SampleY(hx, hz), hz + TerraMath.Wdz(hx, hz));
            var best = default(V3); bool found = false; double score = double.PositiveInfinity;
            Ring("house", bi, bj, c =>
            {
                if (Land.Heights[c] < 2 || Land.Bld[c] != 0 || Land.Rock[c] != 0 || Land.Obj[c] == Flora.T_TREE) return false;
                double fx = c % Land.W + .5, fz = c / Land.W + .5;
                var f = new V3(fx + TerraMath.Wdx(fx, fz), Land.SampleY(fx, fz), fz + TerraMath.Wdz(fx, fz));
                double d = Math.Sqrt((h0.X - f.X) * (h0.X - f.X) + (h0.Z - f.Z) * (h0.Z - f.Z)) + (r != null && r[c] != 0 ? 0 : .25) + Math.Max(0, f.Y - LandShape.WATER - .36);
                if (d < score) { score = d; best = f; found = true; }
                return false;
            });
            home = h0; foot = best;
            return found;
        }

        // stiltShore117(b).angle: the stilt house's turn
        public double StiltRot(int bi, int bj, byte[] r) => StiltShore(bi, bj, r, out var home, out var foot) ? Math.Atan2(foot.X - home.X, foot.Z - home.Z) : 0;

        // bayLock(k): a level-2 design once such a house was upgraded on the map; the forest house with the lodge, the stone
        // house once stone is known, the stilt house with the fishers' plan
        public string BayLock(string kind)
        {
            if (!Designs.TryGetValue(kind, out var d)) return "";
            var bay = Folk?.Bay;
            if (d.Level == 2 && !(bay != null && bay.Licensed.Contains(d.Style))) return "Сначала улучшите такой дом на карте";
            if (d.Style == "forest" && !List.Exists(b => b.T == "lumber" && b.Done)) return "Откроется у лесорубов";
            if (d.Style == "stone" && !(bay != null && bay.Stones)) return "Сначала постройте каменоломню";
            if (d.Style == "stilt" && !(bay != null && (bay.StiltPlan || bay.Licensed.Contains(d.Style)))) return "Чертёж подарят рыбаки за ремонт настила";
            return "";
        }

        public string LockReason(string kind)
        {
            if (List.Count >= 254) return "Поселение достигло предела сохранения";
            var venue = IslandCampaign.Venue(kind);
            if(venue!=null) return Campaign.VenueLock(venue);
            if (Designs.ContainsKey(kind)) return BayLock(kind);   // lockReason: if (bayDesigns[kind]) return bayLock(kind)
            if (Kinds.TryGetValue(kind, out var lk) && lk.One && List.Exists(b => b.T == kind)) return "Уже построено";
            if (kind == "teahouse") return HouseN() >= 1 ? "" : "Нужен один готовый дом";
            if (kind == "portbank") return HouseN() >= 3 ? "" : "Нужны три готовых жилых дома";
            if (kind == "pier") return List.Exists(b => b.T == "lumber" && b.Done) ? "" : "Сначала постройте дом лесорубов";
            if (kind == "store") return List.Exists(b => b.T == "house" && b.Done) ? "" : "Нужен жилой дом";
            if (kind == "carpenter") return List.Exists(b => b.T == "sawmill" && b.Done) && List.Exists(b => b.T == "house" && b.Done) ? "" : "Нужны лесопилка и жилой дом";
            if (kind == "weaver") return List.Exists(b => b.T == "farm" && b.Done) ? "" : "Нужна ферма: лён растёт на её поле";
            if (kind == "tools") return List.Exists(b => b.T == "sawmill" && b.Done) && List.Exists(b => b.T == "quarry" && b.Done) ? "" : "Нужны лесопилка и каменоломня";
            if (kind == "bakery") return WorksAs("mill") ? "" : "Нужна восстановленная мельница";
            if (kind == "market") return List.Exists(b => b.T == "store" && b.Done) && List.Exists(b => b.T == "sawmill" && b.Done) ? "" : "Нужны склад и лесопилка";
            if (kind == "farm") return (Folk != null ? Folk.People.Count : 0) >= 8 ? "" : "Нужно 8 жителей";
            if (kind == "fisher") return (Folk != null ? Folk.People.Count : 0) >= 6 ? "" : "Нужно 6 жителей";
            if (kind == "quarry") return List.Exists(b => b.T == "lumber" && b.Done) ? "" : "Нужен дом лесорубов";
            if (kind == "sawmill") return List.Exists(b => b.T == "lumber" && b.Done) && (Folk != null ? Folk.People.Count : 0) >= 7 ? "" : "Нужны дом лесорубов и 7 жителей";
            if (kind == "explorer") return Lands.Found && (Folk != null ? Folk.People.Count : 0) >= 12 ? "" : "Нужны открытый остров и 12 жителей";
            if (kind == "museum") { int fn = FindsN(); return fn >= 4 ? "" : "Нужно 4 находки, сейчас " + fn + ". Они записаны в журнале"; }   // step U88
            if (kind == "school") return List.Exists(b => b.T == "house" && b.Done && Math.Max(1, b.Lvl) >= 2) && (Folk != null ? Folk.People.Count : 0) >= 16 ? "" : "Нужны дом второго уровня, где растут дети, и 16 жителей";   // step U90
            if (kind == "windmill") return List.Exists(b => b.T == "farm" && b.Done) && (Folk != null ? Folk.People.Count : 0) >= 16 ? "" : "Нужны ферма и 16 жителей";   // step U89
            if (kind == "inn") return List.Exists(b => b.T == "pier" && b.Done) && List.Exists(b => b.T == "market" && b.Done) && (Folk != null ? Folk.People.Count : 0) >= 18 ? "" : "Нужны причал, рынок и 18 жителей";   // step U92
            if (kind == "stable") return Lands.LandOpen(1) && List.Exists(b => b.T == "farm" && b.Done) && (Folk != null ? Folk.People.Count : 0) >= 16 ? "" : "Нужны открытая Южная земля, где пасутся лошади, ферма и 16 жителей";   // step U94
            if (kind == "nhall") { int lo = 0; for (int k = 1; k <= 8; k++) if (Lands.LandOpen(k)) lo++; return lo >= 1 && (Folk != null ? Folk.People.Count : 0) >= 20 ? "" : "Нужны открытая новая земля и 20 жителей"; }   // step U96
            if (kind == "boats") return List.Exists(b => b.T == "shipyard" && b.Done) && (Folk != null ? Folk.People.Count : 0) >= 18 ? "" : "Нужны верфь и 18 жителей";   // step U98
            if (kind == "shipyard") return Lands.FoundC && (Folk != null ? Folk.People.Count : 0) >= 14 ? "" : "Нужны открытая земля на востоке и 14 жителей";   // step U85
            return "";
        }

        // waterAt(c) and navigableCell119(c): water a boat can float on (no bridges yet); an earth change being drawn
        // counts as land already
        public bool WaterAt(int c) => Land.Heights[c] <= 1 && Land.BridgeAt[c] == 0 && Land.Bld[c] == 0;

        public bool Navigable(int c) => Land.Heights[c] <= 1 && Land.BridgeAt[c] == 0 && Land.Bld[c] == 0 && !Lands.Hidden(c) && !(Works.Op != null && Works.Op.Cells.ContainsKey(c));

        // openWater(c0): the water at c0 is not a small closed pond: it reaches near the map's edge or 40 cells
        readonly List<int> pond = new List<int>();
        public bool OpenWater(int c0)
        {
            var q = pond; q.Clear(); q.Add(c0);   // step U675: the same list each time (the pier's boat asks in every frame); it never grows past 43
            for (int h = 0; h < q.Count; h++)
            {
                int c = q[h], i = c % Land.W, j = c / Land.W;
                if (i <= 1 || j <= 1 || i >= Land.W - 2 || j >= Land.H - 2 || q.Count >= 40) return true;
                for (int d = 0; d < 4; d++)
                {
                    int ni = i + DX[d], nj = j + DZ[d];
                    if (!Land.Inb(ni, nj)) continue;
                    int nc = Land.Idx(ni, nj);
                    if (q.Contains(nc) || !Navigable(nc)) continue;
                    q.Add(nc);
                }
            }
            return false;
        }

        // pierLayout(b): the open-water cell of the ring the pier faces (the nearest, with a clear approach) and the
        // rotation.y that turns the pier towards it, measured between the warped points as the prototype does; -1 and 0 when there is none
        public int PierBerth(int bi, int bj, out double angle)
        {
            double x = bi + 1, z = bj + 1, ox = x + TerraMath.Wdx(x, z), oz = z + TerraMath.Wdz(x, z);
            int best = -1; double bestScore = double.PositiveInfinity;
            Ring("pier", bi, bj, c =>
            {
                if (!WaterAt(c) || !OpenWater(c)) return false;
                int i = c % Land.W, j = c / Land.W; double dx = i + .5 - x, dz = j + .5 - z;
                int clear = 0;
                for (int d = 0; d < 4; d++) { int ni = i + DX[d], nj = j + DZ[d]; if (Land.Inb(ni, nj) && WaterAt(Land.Idx(ni, nj))) clear++; }
                double score = Math.Sqrt(dx * dx + dz * dz) - clear * .065 + Math.Sqrt((i - 26.0) * (i - 26.0) + (j - 18.0) * (j - 18.0)) * .001;
                if (score < bestScore) { bestScore = score; best = c; }
                return false;
            });
            angle = 0;
            if (best < 0) return -1;
            double wi = best % Land.W + .5, wj = best / Land.W + .5;
            double vx = wi + TerraMath.Wdx(wi, wj) - ox, vz = wj + TerraMath.Wdz(wi, wj) - oz, len = Math.Sqrt(vx * vx + vz * vz);
            angle = Math.Atan2(vx / len, vz / len);
            return best;
        }

        // lack(d)
        public string Lack(string kind) { var d = Kinds[kind]; return Lack(d.Wood, d.Planks, d.Stone); }

        public string Lack(int wood, int planks, int stone)
        {
            if (wood > Stock.Wood) return "Не хватает дерева: нужно " + wood + ", есть " + Stock.Wood;
            if (planks > Stock.Planks) return "Не хватает досок: нужно " + planks + ", есть " + Stock.Planks + Whence("planks", ". Их делают на лесопилке");
            if (stone > Stock.Stone) return "Не хватает камня: нужно " + stone + ", есть " + Stock.Stone + Whence("stone", ". Его добывают в каменоломне");
            return "";
        }
        // step U898: who brings such a good, said as long as the settlement has nobody who does
        string Whence(string res, string words) => Campaign.Active && !Purchase.Sold(this, res) ? words : "";

        // step U463: the build menu's short note on what a kind still lacks, "" when it can be paid
        public string ShortText(string kind)
        {
            if (!Kinds.TryGetValue(kind, out var d)) return "";
            if (d.Wood > Stock.Wood) return "ещё " + (d.Wood - Stock.Wood) + " дерева";
            if (d.Planks > Stock.Planks) return "ещё " + (d.Planks - Stock.Planks) + " досок";
            if (d.Stone > Stock.Stone) return "ещё " + (d.Stone - Stock.Stone) + " камня";
            return "";
        }

        // simpleCost122(k): "4 бревна" when only wood is needed
        public static string CostText(string kind)
        {
            var d = Kinds[kind];
            if (d.Wood > 0 && d.Stone == 0 && d.Planks == 0) return d.Wood + " " + Plur(d.Wood, "бревно", "бревна", "брёвен");
            return CostText(d.Wood, d.Planks, d.Stone);
        }

        public static string Plur(int n, string one, string few, string many)
        {
            int a = Math.Abs(n) % 100, b = a % 10;
            return a > 10 && a < 20 ? many : b == 1 ? one : b >= 2 && b <= 4 ? few : many;
        }

        // placeCheck(i, j, kind) for the buildings of the quick menu (2×2, on open land)
        public string PlaceCheck(int i, int j, string kind) => PlaceCheck(i, j, kind, null);

        public string PlaceCheck(int i, int j, string kind, byte[] reachNow)
        {
            int bg = Big(kind) ? 1 : 0;
            if (!Land.Inb(i - bg, j - bg) || !Land.Inb(i + 1 + bg, j + 1 + bg)) return "Здесь край карты";
            var cs = Cells(kind, i, j);
            int h = Land.Heights[Land.Idx(i, j)];
            // wetOk: the shipyard's (and the boat station's, step U98) outer ring may stand in the water (not its middle 2×2) when the middle is on level 0
            int c00 = Land.Idx(i, j), c10 = Land.Idx(i + 1, j), c01 = Land.Idx(i, j + 1), c11 = Land.Idx(i + 1, j + 1);
            bool WetOk(int c) => (kind == "shipyard" || kind == "boats") && h == 2 && c != c00 && c != c10 && c != c01 && c != c11 && Land.Heights[c] <= 1 && Land.BridgeAt[c] == 0 && Land.Obj[c] == 0;
            foreach (int c in cs) if (Land.NeighbourAt(c)) return "Здесь стоит дом соседнего поселения";
            foreach (int c in cs) if (Land.Protected[c] != 0) return "Основание природного памятника нужно оставить свободным";
            foreach (int c in cs) if (Works.VillageCell(c)) return "Здесь стоят рыбацкие дома";
            if (Designs.TryGetValue(kind, out var sd) && sd.Style == "stilt")   // the stilt house stands on the border of shore and shallows (step U101)
            {
                foreach (int c in cs)
                    if (Lands.Hidden(c) || Land.Bld[c] != 0 || Land.Obj[c] != 0 || Land.Rock[c] != 0 || Land.StairCell[c] != 0 || Land.BridgeAt[c] != 0 || Land.BridgeEnd[c] != 0 || Land.Heights[c] > 2 || Land.Heights[c] < 1)
                        return "Нужен свободный низкий берег с мелководьем";
                var rn = reachNow ?? Reach();
                if (!cs.Exists(c => Land.Heights[c] == 1) || !cs.Exists(c => Land.Heights[c] == 2) || !Ring("house", i, j, c => rn[c] == 1)) return "Край дома должен стоять на воде, вход — у суши";
                foreach (int c in cs) Land.Bld[c] = 255;
                var rs = Reach();
                bool cutS = !Reached("house", i, j, rs) || List.Exists(o => Reached(o.T, o.I, o.J, rn) && !Reached(o.T, o.I, o.J, rs));
                foreach (int c in cs) Land.Bld[c] = 0;
                return cutS ? "Здесь дом перекроет тропу" : "";
            }
            if (Kinds.TryGetValue(kind, out var one) && one.One && List.Exists(o => o.T == kind)) return "Такое здание уже есть";
            foreach (int c in cs) if (Lands.Hidden(c)) return "Эта земля ещё скрыта облаками";
            if (kind == "nhall") foreach (int c in cs) if (Land.Region[c] == 0) return "Народный дом строят только на новых землях: на Южной, Дальней или Тёплой земле, на островах или на атолле";   // step U96
            if (kind == "boats" && h > 2) return "Лодочную станцию ставят на низком берегу, вровень с водой";   // step U98
            foreach (int c in cs) if (Land.Heights[c] < 2 && !WetOk(c)) return kind == "shipyard" || kind == "boats" ? "Середина площадки должна быть на суше" : bg == 1 ? "Вся площадка 4×4 должна быть на суше" : "На воде строить нельзя";
            foreach (int c in cs) if (Land.Bld[c] != 0) return "Место занято";
            foreach (int c in cs) if (Land.Rock[c] != 0) return "На скале строить нельзя";
            foreach (int c in cs) if (Land.Obj[c] != 0 && !(bg == 1 && NatObj(Land.Obj[c]))) return "Сначала расчистите место";   // a big place is cleared of trees, bushes and boulders
            foreach (int c in cs) if (Land.BridgeEnd[c] != 0) return "Здесь выход с моста";   // step U32
            foreach (int c in cs) if (Land.StairCell[c] != 0) return "Здесь стоит лестница";   // step U33
            foreach (int c in cs) if (Land.Heights[c] != h && !WetOk(c)) return bg == 1 ? "Нужна ровная площадка 4×4: выровняйте землю" : "Нужна ровная площадка 2×2: выровняйте землю";
            var r0 = reachNow ?? Reach();
            bool any = false; foreach (int c in cs) if (r0[c] != 0) { any = true; break; }
            bool regional=Campaign.Regional(kind,i,j) && !any && Ring(kind,i,j,c=>Walkable(c) && Land.Bld[c]==0 && !Lands.Hidden(c));
            if (!regional && !any && !(bg == 1 && Ring(kind, i, j, c => r0[c] == 1))) return "Жители не смогут сюда дойти";
            if (kind == "shipyard")
            {
                int w0 = -1;
                Around(i, j, bg, 1, c => { if (WaterAt(c) && !Lands.Hidden(c)) { w0 = c; return true; } return false; });
                if (w0 < 0) return "Верфь ставят у самой воды";
                if (!OpenWater(w0)) return "Верфи нужна открытая вода, а не пруд";
            }
            if (kind == "boats")   // step U98: open water beside it, not counting its own wet cells, which it will stand on
            {
                var wo = new List<int>();
                Around(i, j, bg, 1, c => { if (WaterAt(c) && !Lands.Hidden(c) && !cs.Contains(c)) wo.Add(c); return false; });
                if (wo.Count == 0) return "Лодочную станцию ставят у самой воды";
                foreach (int c in cs) Land.Bld[c] = 255;
                bool open = wo.Exists(OpenWater);
                foreach (int c in cs) Land.Bld[c] = 0;
                if (!open) return "Лодкам нужна открытая вода, а не маленький пруд";
            }
            if (kind == "fisher" && !Around(i, j, bg, 2, WaterAt)) return "Рыбацкую хижину ставят у воды";
            if (kind == "pier" && !Around(i, j, bg, 1, c => WaterAt(c) && OpenWater(c))) return "Причалу нужна открытая вода Синего пролива";
            if (kind == "quarry" && !Around(i, j, bg, 4, c => Land.Rock[c] == 1)) return "Каменоломню ставят рядом со скалой";
            // would it cut the way to a building the residents reach now, or leave itself out of reach?
            foreach (int c in cs) Land.Bld[c] = 255;
            var r = Reach();
            bool cut = !regional && !Reached(kind, i, j, r);
            foreach (var b in List) if (!cut && Reached(b.T, b.I, b.J, r0) && !Reached(b.T, b.I, b.J, r)) cut = true;
            foreach (int c in cs) Land.Bld[c] = 0;
            if (cut) return "Здание перекроет проход";
            // the last open gate of the inn or the stable stays free, and each needs one in front of it (steps U92, U94)
            string gw = GateLast(cs, r, r0);
            if (gw.Length > 0) return gw;
            if ((kind == "inn" || kind == "stable") && !Gate(i, j, kind).Exists(c => r[c] == 1 && Land.Heights[c] >= 2 && Math.Abs(Land.Heights[c] - h) <= 1 && Land.BridgeAt[c] == 0 && Land.StairCell[c] == 0
                                                             && Land.Rock[c] == 0 && Land.Bld[c] == 0 && !Lands.Hidden(c) && !(Land.Obj[c] != 0 && !NatObj(Land.Obj[c]))))
                return kind == "inn" ? "Перед постоялым двором нужна свободная ровная земля у входа, куда могут дойти путники" : "Перед конюшней нужна свободная ровная земля, чтобы выезжала телега";
            // the school needs a yard in front of its door: at least two usable cells the residents reach (step U90)
            if (kind == "school" && SchYardUse(i, j, c => r[c] == 1 && Land.Heights[c] >= 2 && Math.Abs(Land.Heights[c] - h) <= 1 && Land.BridgeAt[c] == 0 && Land.StairCell[c] == 0
                                                         && Land.Rock[c] == 0 && Land.Bld[c] == 0 && !Lands.Hidden(c) && !(Land.Obj[c] != 0 && !NatObj(Land.Obj[c]))).Count < 2)
                return "Перед школой нужен двор: ровная свободная земля перед входом, куда могут дойти дети";
            return "";
        }

        public const string SCHOOL_OPEN = "Школа открыта. Дети приходят сюда днём на уроки, а на переменках бегают по двору. Школа добавляет поселению 3 уюта";

        public const string INN_OPEN = "Постоялый двор открыт. Путники с торговых кораблей идут сюда от причала и сидят за длинным столом во дворе, а вечером один из них играет на скрипке. При дворе есть место ещё для 3 жителей";

        public const string NHALL_OPEN = "Народный дом открыт. Теперь жители и дети с новых земель празднуют здесь, а тёплыми вечерами у крыльца играет гармонист. Уют поселения +2";

        public const string BOATS_OPEN = "Лодочная станция готова. Днём жители берут лодки и катаются по воде, а к вечеру возвращаются к мосткам. Уют поселения +2";

        public const string STABLE_OPEN = "Конюшня готова: в загоне пасётся лошадь, а телега подвозит брёвна и камень на стройки. Строительство теперь идёт на четверть быстрее";

        // GATE70: the cells in front of the inn where the travellers come in, and the stable's where its cart drives out
        static readonly Dictionary<string, int[][]> GATE = new Dictionary<string, int[][]> { { "inn", new[] { new[] { 0, 3 }, new[] { 1, 3 } } }, { "stable", new[] { new[] { 1, 3 }, new[] { 2, 3 } } } };

        // gate70(S, t)
        public List<int> Gate(int i, int j, string t)
        {
            var a = new List<int>();
            foreach (var g in GATE[t]) if (Land.Inb(i + g[0], j + g[1])) a.Add(Land.Idx(i + g[0], j + g[1]));
            return a;
        }

        // gateOk70(c, S): open level ground by the building's own level
        public bool GateOk(int c, Building s) => !Land.NeighbourAt(c) && Land.Heights[c] >= 2 && Land.Bld[c] == 0 && !Lands.Hidden(c) && Land.BridgeAt[c] == 0 && Land.StairCell[c] == 0
                                                && Land.Rock[c] == 0 && Land.Obj[c] == 0 && Math.Abs(Land.Heights[c] - Land.Heights[Land.Idx(s.I, s.J)]) <= 1;

        // gateLast70(cs, r): the last open gate (gateUse70: one the residents reach now) of the inn or the stable stays free:
        // no building, decoration, earthwork or staircase may take it (cs), nor cut the way to it (r, the reach after the
        // change); "" when it may
        public string GateLast(List<int> cs, byte[] r = null, byte[] now = null)
        {
            foreach (var b in List)
            {
                if ((b.T != "inn" && b.T != "stable") || b.Ruin) continue;
                if (r == null && !Gate(b.I, b.J, b.T).Exists(cs.Contains)) continue;      // step U851: nothing of the gate is touched
                if (now == null) now = Reach();
                var rn = now;
                var ok = Gate(b.I, b.J, b.T).FindAll(c => GateOk(c, b) && rn[c] == 1);
                if (ok.Count == 0 || !ok.TrueForAll(c => cs.Contains(c) || r != null && r[c] != 1)) continue;
                bool at = ok.Exists(c => cs.Contains(c));
                return b.T == "inn" ? (at ? "Здесь вход на постоялый двор: оставьте его свободным" : "Так путники не дойдут до входа на постоялый двор")
                                    : (at ? "Здесь выезд из конюшни: оставьте его свободным" : "Так телега не сможет выехать из конюшни");
            }
            return "";
        }

        // whether the residents reach one of its gates now (info70's shut, the other way round)
        public bool GateOpen(Building b)
        {
            var now = Reach();
            return Gate(b.I, b.J, b.T).Exists(c => GateOk(c, b) && now[c] == 1);
        }

        // schYard(S): the row in front of the school (+z), one cell wider on each side, and the two cells beside its front row
        public List<int> SchYard(int i, int j)
        {
            var a = new List<int>();
            for (int x = i - 2; x <= i + 3; x++) if (Land.Inb(x, j + 3)) a.Add(Land.Idx(x, j + 3));
            foreach (int x in new[] { i - 2, i + 3 }) if (Land.Inb(x, j + 2)) a.Add(Land.Idx(x, j + 2));
            return a;
        }

        // schYardUse(S, ok): the usable yard cells; a front corner counts only beside a usable neighbour, since the walk
        // from it crosses that corner
        public List<int> SchYardUse(int i, int j, Func<int, bool> ok)
        {
            var A = SchYard(i, j).FindAll(c => ok(c));
            int h0 = Land.Heights[Land.Idx(i, j)];
            bool Near(int c) => Land.Heights[c] >= 1 && Math.Abs(Land.Heights[c] - h0) <= 1;
            bool Corner(int p, int q) => (A.Contains(p) || A.Contains(q)) && Near(p) && Near(q);
            return A.FindAll(c =>
            {
                int ci = c % Land.W, cj = c / Land.W;
                if (cj == j + 3 && ci == i - 2) return Corner(Land.Idx(i - 1, j + 3), Land.Idx(i - 2, j + 2));
                if (cj == j + 3 && ci == i + 3) return Corner(Land.Idx(i + 2, j + 3), Land.Idx(i + 3, j + 2));
                return true;
            });
        }

        // natObj(k): what a big building's place is cleared of by itself
        public static bool NatObj(int k) => k == Flora.T_TREE || k == Flora.T_BUSH || k == Flora.T_BUSH_EMPTY || k == Flora.T_BOULDER;

        // yardRot(i, j): the side of a 4×4 place with the most water in front of it (the near two rows count double),
        // where the shipyard's slipway looks: 0 to +z, π/2 to +x, π to −z, −π/2 to −x
        public double YardRot(int i, int j)
        {
            int[] sx = { 0, 1, 0, -1 }, sz = { 1, 0, -1, 0 };
            double[] rots = { 0, Math.PI / 2, Math.PI, -Math.PI / 2 };
            double best = 0; int bn = -1;
            for (int s = 0; s < 4; s++)
            {
                int dx = sx[s], dz = sz[s], n = 0;
                for (int d = 1; d <= 4; d++)
                    for (int q = -1; q <= 2; q++)
                    {
                        int x = dx != 0 ? (dx > 0 ? i + 1 + d : i - d) : i + q, y = dz != 0 ? (dz > 0 ? j + 1 + d : j - d) : j + q;
                        if (Land.Inb(x, y) && Land.Heights[Land.Idx(x, y)] <= 1) n += d <= 2 ? 2 : 1;
                    }
                if (n > bn) { bn = n; best = rots[s]; }
            }
            return best;
        }

        // around(d, fn) in placeCheck: the cells within d of the place
        bool Around(int i, int j, int bg, int d, Func<int, bool> fn)
        {
            for (int y = j - d - bg; y <= j + 1 + d + bg; y++)
                for (int x = i - d - bg; x <= i + 1 + d + bg; x++)
                    if (Land.Inb(x, y) && fn(Land.Idx(x, y))) return true;
            return false;
        }

        // suggestSpot(kind): a free flat 2×2 place near the hall, next to trees (lumber) or bushes (gather)
        public const double ASIDE = 4.5;      // step U1090: so many cells farther from the hall is a place in full view still as good as one that is hidden behind a house or a wood
        public bool SuggestSpot(string kind, out int si, out int sj) => SuggestSpot(kind, null, out si, out sj);
        // hidden: how much of a place (0 to 1) the player does not see just now
        public bool SuggestSpot(string kind, Func<int, int, double> hidden, out int si, out int sj)
        {
            si = sj = -1;
            var hall = Hall; if (hall == null) return false;
            int need = kind == "lumber" ? Flora.T_TREE : kind == "gather" ? Flora.T_BUSH : 0;
            double bd = 1e9;
            var r0 = Reach();
            if (Land.ArtRevision >= 447 && Designs.TryGetValue(kind, out var design) && design.Style != "stilt")
                for (int p = 0; p < HomeLots.GetLength(0); p++)
                {
                    int x = HomeLots[p, 0], z = HomeLots[p, 1];
                    if (PlaceCheck(x, z, kind, r0).Length != 0) continue;
                    si = x; sj = z; return true;
                }
            for (int j = 0; j < Land.H - 1; j++)
                for (int i = 0; i < Land.W - 1; i++)
                {
                    double d = Math.Sqrt((double)(i - hall.I) * (i - hall.I) + (double)(j - hall.J) * (j - hall.J));
                    if (d >= bd || d < 2.9) continue;
                    if (need != 0)
                    {
                        bool ok = false;
                        for (int y = j - 3; y <= j + 4 && !ok; y++)
                            for (int x = i - 3; x <= i + 4; x++)
                                if (Land.Inb(x, y) && Land.Obj[Land.Idx(x, y)] == need) { ok = true; break; }
                        if (!ok) continue;
                    }
                    if (PlaceCheck(i, j, kind, r0).Length > 0) continue;
                    if (hidden != null && (d += ASIDE * hidden(i, j)) >= bd) continue;
                    si = i; sj = j; bd = d;
                }
            return si >= 0;
        }

        // step U858: the same on one of the new lands: beside the buildings that stand there, or by its middle
        public bool SuggestOn(int region, string kind, out int si, out int sj)
        {
            si = sj = -1; double x = 0, z = 0; int n = 0; foreach (var b in List) if (!b.Ruin && Land.Region[Land.Idx(b.I, b.J)] == region) { x += b.I; z += b.J; n++; }
            if (n == 0) for (int c = 0; c < Land.N; c++) if (Land.Region[c] == region && Land.Heights[c] >= 2 && !Lands.Hidden(c)) { x += c % Land.W; z += c / Land.W; n++; }
            if (n == 0) return false; x /= n; z /= n; double bd = 1e9; var r0 = Reach();
            for (int c = 0; c < Land.N; c++)
            {
                if (Land.Region[c] != region) continue; int i = c % Land.W, j = c / Land.W; double d = (i - x) * (i - x) + (j - z) * (j - z); if (d >= bd || PlaceCheck(i, j, kind, r0).Length > 0) continue; si = i; sj = j; bd = d;
            }
            return si >= 0;
        }

        // the 'place' branch of confirmOp: pay, add the site, wake the residents
        public Building Place(int i, int j, string kind)
        {
            string why = LockReason(kind);
            if (why.Length == 0) why = PlaceCheck(i, j, kind);
            if (why.Length == 0) why = Lack(kind);
            if (why.Length > 0) { Toast?.Invoke(why, true); return null; }
            var d = Kinds[kind];
            Stock.Wood -= d.Wood; Stock.Planks -= d.Planks; Stock.Stone -= d.Stone;
            Designs.TryGetValue(kind, out var dz);   // a house design builds a house of its style and level (step U100)
            var b = new Building { T = dz != null ? "house" : kind, I = i, J = j, Style = dz?.Style, Lvl = dz != null ? dz.Level : 1, NewTier = dz != null && dz.Level > 1, Look = NextLook(kind) };
            if(Campaign.Regional(kind,i,j))
            {
                var access=Reach();
                b.LocalCrew=!Ring(kind,i,j,c=>access[c]!=0);
            }
            if (kind == "shipyard" || kind == "boats") b.Rot = YardRot(i, j);   // addBuildingMesh: b.rot = yardRot(b.i, b.j); the boat station too (step U98)
            if (Stilt(b)) b.Rot = StiltRot(i, j, Reach());   // and stiltShore117(b).angle for a stilt house (step U101)
            List.Add(b);
            ClearFor(kind, i, j);
            byte no = (byte)Math.Min(254, List.Count);       // indexBuildings: bld = number + 1
            Founded(kind, i, j, undug == 0); if (undug > 0) undug--;      // step U850: after a site was called off the next one brings no find
            foreach (int c in Cells(kind, i, j)) { Land.Bld[c] = no; Land.Path[c] = 0; }
            Version++;
            bool free = Folk != null && Folk.FreeFolk() > 0;
            Toast?.Invoke(b.LocalCrew ? "Местные мастера взялись за стройку" : free ? "Стройка начата: жители уже идут" : "Стройка начата, но свободных жителей нет", false);
            Folk?.Wake();
            return b;
        }

        void ClearFor(string kind, int i, int j)
        {
            if (Big(kind))
            {
                // a big place is cleared of its trees, bushes and boulders, the trees' wood going to the store
                int wd = 0, n = 0;
                var clear = Cells(kind, i, j);
                if (kind == "school") foreach (int y in SchYard(i, j)) if (Land.Bld[y] == 0) clear.Add(y);   // and the school's yard (step U90)
                if (kind == "inn" || kind == "stable") foreach (int y in Gate(i, j, kind)) if (Land.Bld[y] == 0) clear.Add(y);   // and the gate (step U92)
                foreach (int c in clear)
                {
                    int k = Land.Obj[c];
                    if (Folk != null) Folk.RegrowT[c] = 0;
                    if (!NatObj(k)) continue;
                    Land.Obj[c] = 0; n++;
                    if (Folk != null) { Folk.Mark[c] = 0; Folk.Reserved.Remove(c); }
                    if (k == Flora.T_TREE) wd += Folk.GAIN_TREE;
                }
                if (n > 0)
                {
                    Stock.Wood += wd; Land.ObjVersion++;
                    if (wd > 0) Toast?.Invoke("Площадку под стройку расчистили: дерево +" + wd, false);
                }
            }
        }

        void Founded(string kind, int i, int j, bool dug = true)      // dug: a new foundation, where the builders may find something
        {
            // a buried cache under the foundation, and now and then a piece of the second collection (step U29)
            string cache = "";
            foreach (int c in Cells(kind, i, j)) { string got = Works.OpenCache(c); if (got.Length > 0) cache = got; }
            var jr = Folk?.Journal;
            if (jr != null)
            {
                if (cache.Length > 0) jr.Note("Строители нашли под фундаментом старый тайник: " + cache, 4.4, 1.1, false);
                int fi = dug ? jr.RollFind(1, .18, 7) : -1;
                if (fi >= 0) jr.GainFind(1, fi, "Строители нашли в земле", cache.Length > 0 ? 5.8 : 1.4);
            }
        }

        // the building part of the residents' work step; true at 100 %, then the builder lets go and calls Finish
        public bool AddWork(Building b, double dt)
        {
            if (b.Done) return true;
            if (Campaign.Active)   // step U499: a campaign site, once started, keeps building by the clock, even with the game closed
            {
                long now = NowSeconds();
                if (b.BuildSince <= 0) b.BuildSince = now;
                b.Prog = Math.Min(1, ClockProg(b, now));
                return b.Prog >= 1;
            }
            b.Prog += dt / (Kinds[b.T].Time * BUILD_K) * (WorksAs("stable") ? 1.25 : 1);   // the stable's cart brings the materials (step U94)
            return b.Prog >= 1;
        }

        // ---------- step U499: build timers in campaign worlds, sped up with coins or a rewarded ad ----------
        public static int TimerSeconds(string kind) => Pace.Build(Kinds.TryGetValue(kind, out var d) ? d.Time : 5);
        // step U700: the very first house, woodcutters' lodge, gatherer's hut and storytellers' yard are ready in minutes (Pace.First)
        public int TimerSeconds(Building b) =>
            Campaign.Active && b.Lvl <= 1 && Pace.First.TryGetValue(b.T, out int quick) && List.Find(x => x.T == b.T && !x.Ruin) == b ? quick : TimerSeconds(b.T);
        public int NextTimer(string kind)   // what a building placed now would take
        {
            string t = Designs.TryGetValue(kind, out var dz) ? "house" : kind;
            return Campaign.Active && (dz == null || dz.Level <= 1) && Pace.First.TryGetValue(t, out int quick) && !List.Exists(x => x.T == t && !x.Ruin) ? quick : TimerSeconds(t);
        }
        double ClockProg(Building b, long now) => b.BuildSince <= 0 ? b.Prog : Math.Max(b.Prog, (now - b.BuildSince) / (double)TimerSeconds(b));
        public int LeftSeconds(Building b)
        {
            if (b.Done || !Campaign.Active) return 0;
            long now = NowSeconds();
            if (b.BuildSince <= 0) return (int)Math.Ceiling((1 - b.Prog) * TimerSeconds(b));
            return (int)Math.Max(0, b.BuildSince + TimerSeconds(b) - now);
        }
        public static string LeftText(int secs)
        {
            if (secs < 60) return secs + " с";
            int m = (secs + 59) / 60;
            return m < 60 ? m + " мин" : m / 60 + " ч" + (m % 60 > 0 ? " " + m % 60 + " мин" : "");
        }
        public int SkipCost(Building b) => Pace.Coins(LeftSeconds(b), Pace.SiteCoin);
        public bool CanSkip(Building b) => Campaign.Active && b != null && !b.Done && !b.Ruin && List.Contains(b) && Stock.Coins >= SkipCost(b);
        public bool Skip(Building b)
        {
            if (!CanSkip(b)) return false;
            Stock.Coins -= SkipCost(b);
            b.Prog = 1; Finish(b); return true;
        }
        // a rewarded ad takes 30 minutes off; no ad network is in the game yet, so the button is a stand-in with the planned daily limit
        public const int AdSkipSeconds = 1800, AdsPerDay = 8;
        public int AdsDay, AdsUsed;   // the day (unix days) the count is for, and ads watched that day
        public int AdsLeft { get { long day = NowSeconds() / 86400; return day == AdsDay ? Math.Max(0, AdsPerDay - AdsUsed) : AdsPerDay; } }
        public bool CanAdBoost(Building b) => Campaign.Active && b != null && !b.Done && !b.Ruin && List.Contains(b) && AdsLeft > 0;
        public bool AdBoost(Building b)
        {
            if (!CanAdBoost(b)) return false;
            UseAd();
            long now = NowSeconds();
            if (b.BuildSince <= 0) b.BuildSince = now - (long)(b.Prog * TimerSeconds(b));
            b.BuildSince -= AdSkipSeconds;
            b.Prog = Math.Min(1, ClockProg(b, now)); Version++;
            if (b.Prog >= 1) Finish(b);
            return true;
        }
        // step U1263: the player has helped there (Core/Wallcrew): so many seconds sooner; 0: it has been helped enough, or it is nearly ready
        public int Quicken(Building b)
        {
            if (!Campaign.Active || b == null || b.Done || b.Ruin || !List.Contains(b) || b.Helped >= Pace.Helps) return 0; int by = Math.Min(Pace.Help(TimerSeconds(b)), LeftSeconds(b) - 3); if (by <= 0) return 0; long now = NowSeconds(); if (b.BuildSince <= 0) b.BuildSince = now - (long)(b.Prog * TimerSeconds(b)); b.BuildSince -= by; b.Prog = Math.Min(1, ClockProg(b, now)); b.Helped++; Version++; return by;
        }
        public bool SpendAd() { if (!Campaign.Active || AdsLeft <= 0) return false; UseAd(); return true; }   // step U508
        void UseAd() { int day = (int)(NowSeconds() / 86400); if (day != AdsDay) { AdsDay = day; AdsUsed = 0; } AdsUsed++; }

        // ---------- step U501: double output for an hour, for coins or a rewarded ad (campaign only) ----------
        public const int OutputBoostSeconds = 3600, OutputBoostCoins = 10, OutputBoostMax = 4 * 3600;
        public long OutputBoostUntil;   // unix seconds; 0 = none
        public int OutputBoostLeft => Campaign.Active ? (int)Math.Max(0, OutputBoostUntil - NowSeconds()) : 0;
        public bool OutputBoosted => OutputBoostLeft > 0;
        public bool CanBoostOutput => Campaign.Active && OutputBoostLeft + OutputBoostSeconds <= OutputBoostMax;
        void AddOutputBoost() { OutputBoostUntil = Math.Max(NowSeconds(), OutputBoostUntil) + OutputBoostSeconds; Version++; }
        public bool BuyOutputBoost()
        {
            if (!CanBoostOutput || Stock.Coins < OutputBoostCoins) return false;
            Stock.Coins -= OutputBoostCoins; AddOutputBoost(); return true;
        }
        public bool AdOutputBoost()
        {
            if (!CanBoostOutput || AdsLeft <= 0) return false;
            UseAd(); AddOutputBoost(); return true;
        }
        // what a gatherer brings home: wood, stone, food and planks count twice while the boost runs
        public static readonly string[] BoostedWork = { "lumber", "gather", "fisher", "quarry", "farm" };   // step U513: their panels say «Добыча ×2»
        public int Boosted(string r, int n) => OutputBoosted && (r == "wood" || r == "stone" || r == "food" || r == "planks") ? 2 * n : n;

        // the clock goes on while nobody stands at the site: finish what is due (called each frame from TickCrews)
        public void TickClocks()
        {
            if (!Campaign.Active) return;
            bool running = false; foreach (var b in List) if (!b.Done && !b.Ruin && b.BuildSince > 0) { running = true; break; }
            if (!running) return;   // step U675: nothing new in memory while no site is at work
            long now = NowSeconds();
            var due = List.FindAll(b => !b.Done && !b.Ruin && b.BuildSince > 0 && ClockProg(b, now) >= 1);
            foreach (var b in List.ToArray())
            {
                if (b.Done || b.Ruin || b.BuildSince <= 0) continue;
                b.Prog = Math.Min(1, ClockProg(b, now));
            }
            if (due.Count == 0) return;
            // step U506: several sites done at once (the game was closed): one toast names them all instead of the last one only
            var say = Toast; if (due.Count > 1) Toast = null;
            var names = new List<string>();
            foreach (var b in due) { Finish(b); names.Add(DisplayName(b)); }
            Toast = say;
            if (due.Count > 1) Toast?.Invoke("Достроено: " + string.Join(", ", names), false);
        }

        // finishBuilding(k)
        public void Finish(Building b)
        {
            if (!b.Done && IslandCampaign.Venue(b.T)!=null) b.VenueSince=NowSeconds();
            if (b.T == "portbank" && !b.Done) BankSince = NowSeconds();
            b.Done = true; b.NewTier = false; b.Prog = 1; b.Nb = 0; b.Pop = .55;
            if (b.T == "house" && b.Lvl >= 2 && Folk?.Bay != null) Folk.Bay.Licensed.Add(b.Style ?? "cottage");   // bay.licensed[style] (step U100)
            Version++;
            var d = Kinds[b.T];
            if (b.T == "house" && b.Lvl <= 1) Folk?.HwStart(b);   // a new house gets a housewarming (step U17)
            if (b.T == "pier") Toast?.Invoke("Причал готов. Нажмите на него, чтобы отправиться через Синий пролив", false);
            if (b.T == "quarry" && Folk?.Bay != null) Folk.Bay.Stones = true;   // bay.stones (step U42)
            if (d.Max > 0)
            {
                int need = Math.Max(1, b.KeepW); b.KeepW = 0;
                int got = Folk != null ? Folk.Staff(b, need, MaxW(b)) : 0;
                Toast?.Invoke((b.Lvl > 1 ? "Улучшено: " : "Готово: ") + d.Name + (got > 0 ? ". Работников: " + got : ". Свободных жителей нет"), false);
            }
            else if (b.T == "market" && b.Lvl > 1) Toast?.Invoke("Рынок расширен: у торговца новые обмены", false);   // step U38
            else if (b.T == "tools") Toast?.Invoke("Мастерская готова: любая работа теперь идёт быстрее", false);   // step U40
            else if (b.T == "museum") { Folk?.StartFest(10); Toast?.Invoke("Кабинет находок открыт: жители приходят посмотреть на коллекции. Каждая собранная коллекция добавляет 1 уют", false); }   // step U88
            else if (b.T == "shipyard") Toast?.Invoke("Готово: " + d.Name, false);   // step U85
            else if (b.T == "windmill") { Folk?.StartFest(10); Toast?.Invoke(Windmill.READY, false); }   // step U89
            else if (b.T == "school") { Folk?.StartFest(12); Toast?.Invoke(SCHOOL_OPEN, false); }   // step U90
            else if (b.T == "inn") { Folk?.StartFest(12); Toast?.Invoke(INN_OPEN, false); }   // step U92
            else if (b.T == "stable") { Folk?.StartFest(10); Toast?.Invoke(STABLE_OPEN, false); }   // step U94
            else if (b.T == "nhall")   // step U96: the deed's toast of the same moment goes first
            {
                Folk?.StartFest(14);
                var jr = Folk?.Journal;
                int k72 = jr != null ? Array.FindIndex(jr.Deeds, x => x.T.Contains("Народный дом")) : -1;
                if (jr == null || k72 < 0 || jr.DDone[k72]) Toast?.Invoke(NHALL_OPEN, false); else jr.Note(NHALL_OPEN, 6, 5.4, false);
            }
            else if (b.T == "boats")   // step U98: the deed's toast of the same moment goes first, as for the people's hall
            {
                Folk?.StartFest(10);
                var jr = Folk?.Journal;
                int k73 = jr != null ? Array.FindIndex(jr.Deeds, x => x.T.Contains("лодочную станцию")) : -1;
                if (jr == null || k73 < 0 || jr.DDone[k73]) Toast?.Invoke(BOATS_OPEN, false); else jr.Note(BOATS_OPEN, 6, 5.4, false);
            }
            else if (d.Restore != null)
            {
                if (b.T == "garden") Folk?.GardenBlooms();   // every orchard bears fruit in 2..10 s
                if (b.T != "mill" && b.T != "oldq" && b.T != "garden") Folk?.StartFest(12);   // a festival for the old places (step U28)
                Toast?.Invoke(RestoredText(b.T), false);
                // a piece of the second collection for sure; after the watchtower it waits for the islet's news (step U29)
                var jr = Folk?.Journal;
                if (jr != null)
                {
                    int fi = jr.RollFind(1, 1, 1);
                    bool isle = List.Exists(x => x.T == "obs");
                    if (fi >= 0) jr.GainFind(1, fi, "В руинах нашли", b.T == "tower" && isle && !Lands.FoundD ? 12 : 5.2);
                }
            }
            Finished?.Invoke(b);
        }

        // ---------- restoring the ruins (step U26) ----------

        // NEW_RUINS: the forgotten places of version 35 on the new lands; their builders must be able to walk there
        public static readonly string[] NewRuins = { "manor", "fort", "lodge", "terem", "apiary", "birdst" };
        public const string NoWayText = "Строителям сюда не дойти: сначала проложите мост на эту землю";

        // worksAs(t): a finished building of this kind stands (a ruin or a site does not count)
        public bool WorksAs(string t) => List.Exists(b => b.T == t && b.Done && !b.Ruin);

        // step U858: in the campaign that goes for every old place: the observatory on its islet took the goods, and nobody ever came
        // restoreRuin(): pay B[t].restore; the ruin becomes a building site the residents restore in time × BUILD_K s
        public bool Restore(Building b)
        {
            if (b == null || !b.Ruin || !Kinds.TryGetValue(b.T, out var d) || d.Restore == null) return false;
            if ((Array.IndexOf(NewRuins, b.T) >= 0 || Land.ArtRevision >= 455) && !Reached(b.T, b.I, b.J, Reach())) { Toast?.Invoke(NoWayText, true); return false; }
            var r = d.Restore;
            string miss = Lack(r[0], r[1], r[2]);
            if (miss.Length > 0) { Toast?.Invoke(miss, true); return false; }
            Stock.Wood -= r[0]; Stock.Planks -= r[1]; Stock.Stone -= r[2];
            b.Ruin = false; b.Done = false; b.Prog = 0; b.BuildSince = 0; b.Nb = 0; b.Pop = -1;
            Version++;
            Toast?.Invoke("Восстановление начато", false);
            Folk?.Wake();
            return true;
        }

        // finishBuilding(k) for a restored place (a find in the ruins and the islet the watchtower shows come with
        // later steps)
        public static string RestoredText(string t)
        {
            switch (t)
            {
                case "mill": return "Мельница снова работает: каждая доставка еды даёт на 1 больше";
                case "oldq": return "Старая каменоломня снова работает: каждая доставка камня даёт на 1 больше";
                case "light": return "Маяк снова светит: вечером его видно издалека, а рыбаки приносят на 1 еды больше";
                case "pavil": return "Беседка восстановлена: поселение стало уютнее";
                case "tower": return "Смотровая башня стоит: в поселении есть место ещё для 2 жителей";
                case "obs": return "Обсерватория снова открыта. Звездочёт помогает жителям искать: находки теперь попадаются вдвое чаще";
                case "garden": return "Сад ожил: постройте рядом хижину собирателя, чтобы собирать фрукты";
            }
            var d = Kinds[t];
            return Array.IndexOf(NewRuins, t) >= 0 ? d.Name + (t == "terem" ? " восстановлен. " : " восстановлена. ") + d.Ok : "Готово: " + d.Name;
        }

        // what an old place gives once it is restored, for the card of its ruins (step U921): before, a player saw only the price
        public static string Promise(string t)
        {
            switch (t)
            {
                case "oldq": return "Когда отстроите, каждая доставка камня даст на 1 больше";
                case "mill": return "Когда отстроите, каждая доставка еды даст на 1 больше";
                case "lodge": return "Когда отстроите, каждая доставка дерева даст на 1 больше";
                case "garden": return "Когда отстроите, собиратели станут носить из сада фрукты";
                case "light": return "Когда отстроите, рыбаки станут приносить на 1 еды больше";
                case "apiary": return "Когда отстроите, собиратели станут приносить на 1 еды больше";
                case "pavil": return "Когда отстроите, соседи будут собираться здесь по вечерам: уют +2";
                case "terem": return "Когда отстроите, жители будут собираться здесь по вечерам: уют +3";
                case "birdst": return "Когда отстроите, наблюдатели снова заведут журнал птиц: уют +2";
                case "obs": return "Когда отстроите, находки будут попадаться вдвое чаще";
                case "tower": return "Когда отстроите, в поселении станет на 2 места больше, а с башни увидят дальний островок";
                case "manor": return "Когда отстроите, в поселении станет на 4 места больше";
                case "fort": return "Когда отстроите, торговый корабль будет приходить вдвое чаще";
            }
            return "";
        }

        // ---------- taking a building down (step U27) ----------

        // demolishAsk(k): the hall and the old places stay; "" when the building may be taken down
        public static string DemolishRefusal(Building b) =>
            b.T == "hall" ? "Дом управления разобрать нельзя" : Kinds.TryGetValue(b.T, out var d) && d.Restore != null ? "Старые места разбирать нельзя" : "";

        // demolishAsk(k): half of each part of B[t]'s price comes back (wood, planks, stone, rounded down)
        public static int[] DemolishBack(Building b)
        {
            var d = Kinds.TryGetValue(b.T, out var k) ? k : null;
            return d == null ? new[] { 0, 0, 0 } : new[] { d.Wood / 2, d.Planks / 2, d.Stone / 2 };
        }

        // demolish(k, back): the pier's boat goes home, half the price comes back, the builders stop, the workers go
        // free, and the building is gone
        public bool Demolish(Building b)
        {
            int k = List.IndexOf(b);
            if (k < 0 || DemolishRefusal(b).Length > 0) return false;
            var back = DemolishBack(b);
            int till = IslandCampaign.Venue(b.T) != null ? Campaign.Collect(b) : 0;   // step U481: the till is emptied before the building goes
            int seals = b.T == "portbank" && Campaign.Active ? CollectSeals() : 0;
            if (b.T == "portbank") BankSince = 0;
            if (b.T == "pier") Folk?.Bay?.PierGone();
            Stock.Wood += back[0]; Stock.Planks += back[1]; Stock.Stone += back[2];
            Folk?.Forget(b);
            List.RemoveAt(k);
            IndexBuildings();
            Toast?.Invoke("Здание разобрано" + (till > 0 ? " · выручка +" + till + " " + IslandCampaign.CoinWord(till) : "") + (seals > 0 ? " · марок +" + seals : ""), false);
            return true;
        }

        // ---------- a building goes to another place (step U847) ----------

        public Action<Building, Building> Moved;             // the one that stood there, the one that stands now
        // the hall, the old places and what belongs to the water's edge stay; "" when the building may go
        public static string MoveRefusal(Building b) =>
            b.T == "hall" ? "Дом управления остаётся на своём месте" : Kinds.TryGetValue(b.T, out var d) && d.Restore != null ? "Старые места остаются там, где стоят"
            : b.T == "pier" || b.T == "shipyard" || b.T == "boats" ? "Постройки у воды остаются у своего берега" : "";

        // what is chosen in the menu for such a building: a house has a design of its style and level
        public static string KindOf(Building b)
        {
            if (b.T != "house") return b.T; string kind = "house"; foreach (var p in Designs) if (p.Value.Style == (b.Style ?? "cottage") && p.Value.Level <= b.Lvl) kind = p.Key; return kind;
        }

        // whether it fits there: its own place counts as free
        public string MoveCheck(Building b, int i, int j) =>
            !List.Contains(b) ? "Этого здания уже нет" : i == b.I && j == b.J ? "Здание уже стоит здесь" : Without(b, () => PlaceCheck(i, j, KindOf(b)));
        // the same for a building of any kind; gone: the one that is being moved or null; reach: ReachWithout(gone)
        public bool Fits(string kind, Building gone, int i, int j, byte[] reach) => !(gone != null && i == gone.I && j == gone.J) && Without(gone, () => PlaceCheck(i, j, kind, reach)) == "";
        public byte[] ReachWithout(Building gone) => Without(gone, Reach);

        T Without<T>(Building b, Func<T> ask)
        {
            int k = b == null ? -1 : List.IndexOf(b); if (k < 0) return ask(); var own = Cells(b.T, b.I, b.J); List.RemoveAt(k); foreach (int c in own) Land.Bld[c] = 0;
            try { return ask(); } finally { List.Insert(k, b); foreach (int c in own) Land.Bld[c] = (byte)Math.Min(254, k + 1); }
        }

        // the nearest place where it could go, not across its own; false when there is none within 30 cells
        public bool SuggestMove(Building b, out int si, out int sj)
        {
            int apart = Big(b.T) ? 4 : 2; string kind = KindOf(b); var reach = ReachWithout(b); si = sj = -1; double best = 1e9;
            for (int r = apart; r <= 30 && r < best; r++) for (int j = b.J - r; j <= b.J + r; j++) for (int i = b.I - r; i <= b.I + r; i += Math.Abs(j - b.J) == r ? 1 : 2 * r)
            {
                double d = Math.Sqrt((double)(i - b.I) * (i - b.I) + (double)(j - b.J) * (j - b.J)); if (d >= best || !Land.Inb(i, j) || !Land.Inb(i + 1, j + 1) || !Fits(kind, b, i, j, reach)) continue; best = d; si = i; sj = j;
            }
            return si >= 0;
        }

        // it stands there at once, with its level, its till, those who live and those who work in it. For everything else in the valley it is as if one building had gone and another had come
        public Building Move(Building b, int i, int j)
        {
            string why = MoveRefusal(b); if (why == "") why = MoveCheck(b, i, j); if (why != "") { Toast?.Invoke(why, true); return null; }
            var crew = new List<Folk.Person>(); if (Folk != null) foreach (var f in Folk.People) if (f.Role == b) crew.Add(f); string from = b.I + "," + b.J, to = i + "," + j, kind = KindOf(b); int k = List.IndexOf(b); Folk?.Forget(b);
            var n = new Building { T = b.T, Style = b.Style, I = i, J = j, Lvl = b.Lvl, Done = b.Done, NewTier = b.NewTier, Gifts = b.Gifts, Taste = b.Taste, Iron = b.Iron, Pot = b.Pot, Posy = b.Posy, Loaf = b.Loaf, Pic = b.Pic, BuildSince = b.BuildSince, Prog = b.Prog, KeepW = b.KeepW, VenueSince = b.VenueSince, Wall = b.Wall, Roof = b.Roof, Look = b.T == "house" ? 1 + LookOf(b) : 0, Pop = b.Done ? .55 : -1 }; List.RemoveAt(k); IndexBuildings(); if (!b.Done && Campaign.Regional(kind, i, j)) { var access = Reach(); n.LocalCrew = !Ring(kind, i, j, c => access[c] != 0); } if (Stilt(n)) n.Rot = StiltRot(i, j, Reach());
            List.Insert(k, n); ClearFor(kind, i, j); Founded(kind, i, j, false); IndexBuildings(); foreach (int c in Cells(kind, i, j)) Land.Path[c] = 0;
            if (Folk != null) { foreach (var f in crew) Folk.Employ(f, n, Math.Max(crew.Count, MaxW(n))); foreach (int f in new List<int>(Folk.Homes.Keys)) if (Folk.Homes[f] == from) Folk.Homes[f] = to; Folk.Wake(); }
            Moved?.Invoke(b, n); Toast?.Invoke(DisplayName(n) + (n.Done ? ": теперь на новом месте" : ": стройка теперь на новом месте"), false); return n;
        }

        // ---------- a site is called off (step U850) ----------

        int undug;
        static bool Raised(Building b) => b.Lvl > 1 && !b.NewTier;      // a finished building being made larger
        // only what has been begun by mistake or is no longer wanted; what is being restored goes on
        public static bool CanCancel(Building b) => !b.Done && !b.Ruin && b.T != "hall" && Kinds.TryGetValue(b.T, out var d) && d.Restore == null;
        // everything that was given for it: wood, planks, stone
        public static int[] CancelBack(Building b)
        {
            if (Raised(b)) return b.T == "house" ? BayUp[b.Style ?? "cottage"] : UP[b.T][b.Lvl - 2]; var d = Kinds[KindOf(b)]; return new[] { d.Wood, d.Planks, d.Stone };
        }

        // the price comes back; a new building is gone, one that was being made larger is what it was
        public bool Cancel(Building b)
        {
            int k = List.IndexOf(b); if (k < 0 || !CanCancel(b)) return false; var back = CancelBack(b); Stock.Wood += back[0]; Stock.Planks += back[1]; Stock.Stone += back[2]; Folk?.Forget(b); b.BuildSince = 0; b.Nb = 0;
            if (Raised(b)) { int crew = b.KeepW; b.KeepW = 0; b.Lvl--; b.Done = true; b.Prog = 1; Version++; if (crew > 0) Folk?.Staff(b, crew, MaxW(b)); Toast?.Invoke("Перестройка отменена, материалы вернулись на склад", false); }
            else { undug++; List.RemoveAt(k); IndexBuildings(); Toast?.Invoke("Стройка отменена, материалы вернулись на склад", false); }
            Folk?.Wake(); return true;
        }

        // ---------- residents and comfort (step U13) ----------

        // findsN(), setsDone(): the journal's finds, for the museum (step U88)
        int FindsN() => Folk?.Journal != null ? Folk.Journal.FindsN() : 0;
        int SetsDone() => Folk?.Journal != null ? Folk.Journal.SetsDone() : 0;

        public int HouseN() { int n = 0; foreach (var b in List) if (b.T == "house" && b.Done) n++; return n; }

        // comfort(): with a finished house, furniture and cloth (up to 2 a house each; step U41), the restored
        // pavilion (+2), terem (+3) and bird station (+2), the museum (+1 a collection; step U88), the school (+3; U90), the people's hall (+2; U96), the boat station (+2; U98), and every decoration
        // near a house (step U42) add to it
        public int Comfort()
        {
            int hn = HouseN();
            if (hn == 0) return 0;
            return Math.Min(Stock.Furn, 2 * hn) + Math.Min(Stock.Cloth, 2 * hn) + (WorksAs("pavil") ? 2 : 0) + (WorksAs("terem") ? 3 : 0) + (WorksAs("birdst") ? 2 : 0)
                   + (WorksAs("museum") ? SetsDone() : 0) + (WorksAs("school") ? 3 : 0) + (WorksAs("nhall") ? 2 : 0) + (WorksAs("boats") ? 2 : 0) + TeaComfort() + Decor.NearHouses(Land, List);
        }

        int TeaComfort()
        {
            var tea = List.Find(b => b.T == "teahouse" && b.Done && !b.Ruin);
            return tea == null ? 0 : tea.Lvl >= 2 ? 5 : 2;
        }

        // goodsCap(): the workshops make furniture and cloth up to 2 a finished house
        public int GoodsCap() => 2 * HouseN();
        public int ComfortNeed() => Math.Max(2, 2 * HouseN());
        public bool VeryCozy() => HouseN() > 0 && Comfort() >= 2 * ComfortNeed();

        // popCap(): five, two more for every finished house (and one more each when very cozy), two more with the
        // watchtower restored, four with the manor and three with the inn (step U92)
        public int PopCap()
        {
            int n = Folk.START_FOLK;
            foreach (var b in List) if (b.T == "house" && !(b.NewTier && !b.Done)) n += 2 * (b.Lvl - (b.Done ? 0 : 1));   // a new-tier design gives its places when finished (step U100)
            return n + (VeryCozy() ? HouseN() : 0) + (WorksAs("tower") ? 2 : 0) + (WorksAs("manor") ? 4 : 0) + (WorksAs("inn") ? 3 : 0);
        }

        // folkPrice(): food a new resident costs
        public int FolkPrice()
        {
            int n = Folk != null ? Folk.People.Count : Folk.START_FOLK;
            bool house = HouseN() > 0;
            return Folk.FOOD_PER_FOLK + Math.Max(0, n - Folk.START_FOLK) / 4 - (Comfort() >= ComfortNeed() && house ? 1 : 0);
        }

        // maxW(b): upgrades add one more later
        // maxW(b): a workplace upgraded to level 2 takes one worker more
        public static int MaxW(Building b) => (Kinds.TryGetValue(b.T, out var d) ? d.Max : 0) + (b.Lvl >= 2 && UP.ContainsKey(b.T) && !UpTxt.ContainsKey(b.T) ? 1 : 0);

        // upCost(b): wood, planks, stone for the next level, null when there is none
        public static int[] UpCost(Building b)
        {
            if (!b.Done || b.Ruin) return null;
            if (b.T == "house") return b.Lvl == 1 && BayUp.TryGetValue(b.Style ?? "cottage", out var c) ? c : null;
            return UP.TryGetValue(b.T, out var u) && b.Lvl >= 1 && b.Lvl - 1 < u.Length ? u[b.Lvl - 1] : null;
        }

        // upgradeB(k): pay, let the workers go (they come back when it is done, keepW), and build the next level
        public bool Upgrade(Building b)
        {
            var cost = b != null ? UpCost(b) : null;
            if (cost == null) return false;
            string miss = Lack(cost[0], cost[1], cost[2]);
            if (miss.Length > 0) { Toast?.Invoke(miss, true); return false; }
            Stock.Wood -= cost[0]; Stock.Planks -= cost[1]; Stock.Stone -= cost[2];
            b.KeepW = Folk != null ? Folk.ReleaseWorkers(b) : 0;
            b.Lvl++; b.Done = false; b.Prog = 0; b.BuildSince = 0; b.Nb = 0; b.Pop = -1;
            Version++;
            Toast?.Invoke("Перестройка начата", false);
            Folk?.Wake();
            return true;
        }

        // the panel's name: a finished house goes by its style and level (bayName in syncBayUI)
        public static string DisplayName(Building b)
        {
            if (b.T == "house" && b.Done && StyleNames.TryGetValue(b.Style ?? "cottage", out var n)) return n[b.Lvl > 1 ? 1 : 0];
            return Kinds.TryGetValue(b.T, out var d) ? d.Name : b.T;
        }

        // settlePeople(): the newcomers (from the sixth resident on) keep their home while it has room,
        // otherwise they take the first house with room; a house has 2 places per level
        public void Settle()
        {
            if (Folk == null) return;
            var keys = new List<string>(); var rooms = new Dictionary<string, int>();
            foreach (var b in List)
                if (b.T == "house" && (b.Done || b.Lvl > 1 && !b.NewTier))
                {
                    string key = b.I + "," + b.J;
                    if (!rooms.ContainsKey(key)) keys.Add(key);
                    rooms[key] = 2 * b.Lvl;
                }
            for (int i = Folk.START_FOLK; i < Folk.People.Count; i++)
            {
                if (Folk.Homes.TryGetValue(i, out string id) && rooms.TryGetValue(id, out int left) && left > 0) { rooms[id] = left - 1; continue; }
                foreach (string key in keys) if (rooms[key] > 0) { Folk.Homes[i] = key; rooms[key]--; break; }
            }
        }

        // homePeople(b): the names of the residents who live in this house
        public List<string> HomePeople(Building b)
        {
            var names = new List<string>(); foreach (int i in HomeFolk(b)) names.Add(Folk.Name(i)); return names;
        }
        // who lives there, by their place among the residents
        public List<int> HomeFolk(Building b)
        {
            var who = new List<int>(); if (Folk == null) return who; string key = b.I + "," + b.J;
            for (int i = 0; i < Folk.People.Count; i++) if (Folk.Homes.TryGetValue(i, out string id) && id == key) who.Add(i); return who;
        }

        // costText(d): "Дерево 6 · Доски 10"
        public static string CostText(int wood, int planks, int stone)
        {
            var parts = new List<string>();
            if (wood > 0) parts.Add("Дерево " + wood);
            if (planks > 0) parts.Add("Доски " + planks);
            if (stone > 0) parts.Add("Камень " + stone);
            return string.Join(" · ", parts);
        }

        // step U456 (campaign worlds only): why a building site is or is not moving, so a stalled site explains itself
        public const string WHY_CREW = " · строит местная бригада", WHY_NOFREE = " · нет свободных жителей: поставьте дом или снимите работника с мастерской",
                            WHY_NOWAY = " · строителям сюда не дойти: нужен мост или лестница", WHY_SOON = " · строители уже в пути";
        public string SiteWhy(Building b)
        {
            if (b.Done || b.Ruin) return "";
            if (b.LocalCrew) return WHY_CREW;
            if (b.Nb > 0) return " · строителей " + Math.Min(b.Nb, 2) + " из 2";
            if (Folk == null) return "";
            if (Folk.FreeFolk() == 0) return WHY_NOFREE;
            return Reached(b.T, b.I, b.J, Reach()) ? WHY_SOON : WHY_NOWAY;
        }

        // step U461 (campaign worlds only): a finished workplace nobody works at says why and what to do
        public const string IDLE_PLUS = " · никто не работает: нажмите «+»", IDLE_NOFREE = " · никто не работает: нет свободных жителей, нужен ещё дом";
        public string IdleWhy(Building b)
        {
            if (!Campaign.Active || Folk == null || !b.Done || b.Ruin || Folk.WorkersOf(b) > 0) return "";
            return Folk.FreeFolk() > 0 ? IDLE_PLUS : IDLE_NOFREE;
        }

        // the info line of the building panel (pInfo) for what a new game has
        public string Info(Building b)
        {
            if (!Kinds.TryGetValue(b.T, out var d)) return "";
            if (b.Ruin) return d.Restore != null ? "Руины. Восстановление: " + CostText(d.Restore[0], d.Restore[1], d.Restore[2]) : "Руины";
            if (!b.Done) return "Строится: " + Math.Round(b.Prog * 100, MidpointRounding.AwayFromZero) + "%" + (Campaign.Active ? (b.BuildSince > 0 ? " · осталось " + LeftText(LeftSeconds(b)) : SiteWhy(b)) : "");   // step U499
            var venue=IslandCampaign.Venue(b.T);
            if(venue!=null && b.Done) return venue.Offer+" · накоплено праздников: "+Campaign.Batches(b,NowSeconds())+" из 3"+(b.Lvl==2?" · двойной доход":Stock.Coins>=IslandCampaign.FestivalUpgrade?" · можно улучшить за "+IslandCampaign.FestivalUpgrade+" монет":"")+   /* step U487 */(Campaign.NextText(b,NowSeconds()) is var next && next.Length>0 ? ". "+next : "");   // step U466
            if (b.T == "teahouse") return b.Lvl >= 2 ? "Летняя терраса открыта · уют +5" : "Уют +2. Летняя терраса даст ещё 3 уюта за одну портовую марку."+(Stock.Seals==0 && Campaign.Active ? " Марки дают портовый банк и изучение памятников." : "");   // step U477
            if (b.T == "portbank")
            {
                long now = NowSeconds();
                int ready = ReadySeals(now);
                int mins = (int)Math.Ceiling((SealInterval - Math.Max(0L, now - BankSince) % SealInterval) / 60d);
                return "В кассе " + ready + " из 2 · в запасах " + Stock.Seals + " марок. " + (ready == 2 ? "Заберите марки, чтобы банк продолжил работу." : "Следующая марка через " + mins + " мин.");
            }
            if (b.T == "shipyard") return YardInfo != null ? YardInfo() : d.Ok;   // step U86
            var up = UpCost(b);
            string upText = up != null && b.T != "market" ? ". Улучшение, " + (UpTxt.TryGetValue(b.T, out string ut) ? ut : "+1 работник") + ": " + CostText(up[0], up[1], up[2]) : "";
            if (b.T == "explorer")   // step U31
                return Lands.FoundC ? "Все земли вокруг открыты" : "Исследователи " + (Folk != null ? Folk.WorkersOf(b) : 0) + " из " + d.Max + ". Им нужен путь к земле на востоке: мост через пролив";
            if (d.Max > 0)
                return (OutputBoosted && Array.IndexOf(BoostedWork, b.T) >= 0 ? "Добыча ×2 · " : "") + "Работники " + (Folk != null ? Folk.WorkersOf(b) : 0) + " из " + MaxW(b) + " · свободны " + (Folk != null ? Folk.FreeFolk() : 0)
                       + (Folk != null && Folk.FullOf(b.T) ? " · склад полон" : b.T == "sawmill" && Stock.Planks >= 20 ? " · досок достаточно" : b.T == "sawmill" && Stock.Wood < 12 ? " · ждёт 12 дерева" : "")
                       + (b.T == "carpenter" ? " · мебель " + Math.Min(Stock.Furn, GoodsCap()) + " из " + GoodsCap() : b.T == "weaver" ? " · ткань " + Math.Min(Stock.Cloth, GoodsCap()) + " из " + GoodsCap() : "") + IdleWhy(b) + upText;
            if (b.T == "inn")   // info70('inn'), step U92: the travellers, and whether the way to the gate is shut
            {
                int gn = InnGuests != null ? InnGuests() : 0;
                bool shut = !Lands.Hidden(Land.Idx(b.I, b.J)) && !GateOpen(b);
                return d.Ok + (gn > 0 ? ". Сейчас здесь путников: " + gn : ". Путников пока нет: они приходят с торговым кораблём") + (shut ? ". Вход перед постоялым двором занят: путники с корабля не дойдут" : "");
            }
            if (b.T == "stable")   // info70('stable'), step U94: where the cart is, and whether the way out is shut
            {
                bool shut = !Lands.Hidden(Land.Idx(b.I, b.J)) && !GateOpen(b);
                return d.Ok + (CartInfo != null ? CartInfo(shut) : shut ? ". Телега стоит у конюшни: выезд перед ней занят" : ". Телега стоит у конюшни");
            }
            if (b.T == "boats") return d.Ok + (BoatsInfo != null ? BoatsInfo() : "");   // step U99: and rwInfo73
            if (b.T == "museum") return "Находок " + FindsN() + " из 20, собрано коллекций " + SetsDone() + " из 5 · уют +" + SetsDone();   // step U88
            if (b.T == "house")
            {
                // syncBayUI: who lives here, the places, and the upgrade
                Settle();
                var owners = HomePeople(b);
                return (owners.Count > 0 ? "Живут: " + string.Join(", ", owners) : "Свободные места для новосёлов" + (Campaign.Active ? " (новосёл стоит " + FolkPrice() + " еды)" : "")) + " · " + 2 * b.Lvl + " места"   // step U518
                       + (up != null ? " · Улучшить: " + CostText(up[0], up[1], up[2]) : "");
            }
            if (b.T == "hall")
            {
                int hn = HouseN(), need = ComfortNeed();
                return (Campaign.Active ? "Этап «" + IslandCampaign.Chapters[Math.Min(4, Campaign.Stage)] + "», " + Campaign.Stage + " из 4 · " : "")   // step U515
                       + "Склад " + StoreCap() + " · жителей " + (Folk != null ? Folk.People.Count : 0) + " из " + PopCap() + " · уют " + Comfort() + " из " + need
                       + " · житель стоит " + FolkPrice() + " еды" + (VeryCozy() ? ". Очень уютно: +1 место в каждом доме" : hn > 0 ? ". Уют " + 2 * need + " даст +1 место в каждом доме" : "");
            }
            if (b.T == "store") return "Все склады вместе вмещают " + StoreCap() + " каждого ресурса" + upText   // step U37
                + (Campaign.Active ? ". Сейчас: дерево " + Stock.Wood + ", камень " + Stock.Stone + ", еда " + Stock.Food + ", доски " + Stock.Planks : "");   // step U516
            if (b.T == "market") return "Торговец меняет излишки" + (Campaign.Active && MarketInfo != null ? ". " + MarketInfo() : "");   // steps U38, U517
            if (b.T == "pier" && Campaign.Active)   // step U514: the pier says where the boat is
            {
                string boat = PierInfo != null ? PierInfo() : "";
                return d.Ok + (boat.Length > 0 ? ". " + boat : ". Лодка у причала");
            }
            return d.Ok;   // the pier: B.pier.ok
        }

        // geoFor(b), as a name in meshes.bytes: GEO.bay_cottage<lvl>_v<n> for a house, GEO[t + '2'] for an upgraded
        // workplace (step U16)
        public static string MeshName(string t, int i, int j, int lvl = 1, string style = null, int look = 0)
        {
            var key = (t, style, lvl >= 2, t != "house" ? 0 : look > 0 ? look - 1 : HouseVariant(i, j));   // step U675: asked for every building in every frame, so each name is put together once
            return meshNames.TryGetValue(key, out string n) ? n : meshNames[key] = NewMeshName(t, key.Item4, lvl, style);
        }
        static readonly Dictionary<(string, string, bool, int), string> meshNames = new Dictionary<(string, string, bool, int), string>();
        static string NewMeshName(string t, int v, int lvl, string style)
        {
            if (t != "house" && Designs.TryGetValue(t, out var d)) return HouseMesh(d.Style, d.Level, 0);   // a design's outline: GEO[k] = GEO['bay_' + style + level] (v0)
            return t == "house" ? HouseMesh(style, lvl, v) : "bld_" + t + (lvl >= 2 ? "2" : "");
        }

        // the cottage as before (meshes.bytes), the other styles from housemesh.bytes (step U100)
        public static string HouseMesh(string style, int lvl, int v) =>
            style == null || style == "cottage" ? "bld_house" + (lvl >= 2 ? "2" : "") + "_v" + v : "bld_house_" + style + (lvl >= 2 ? 2 : 1) + "_v" + v;

        // the house variant the prototype draws: GEO['bay_cottage1_v' + floor(hash(i+283, j+71) * 3)]
        // step U898: on the page a house gets its colours by its place, so that the picture in the menu and the outline showed another one than was built. In the campaign the three
        // looks of a style come by turns: this is the next one's, plus one; 0: by its place, or no house
        public int NextLook(string kind)
        {
            if (!Campaign.Active) return 0; string style = kind == "house" ? "cottage" : Designs.TryGetValue(kind, out var d) ? d.Style : ""; if (style == "") return 0;
            int n = 0; foreach (var b in List) if (b.T == "house" && !b.Ruin && (string.IsNullOrEmpty(b.Style) ? "cottage" : b.Style) == style) n++; return 1 + n % 3;
        }
        public static int LookOf(Building b) => b.Look > 0 ? b.Look - 1 : HouseVariant(b.I, b.J);
        public static int HouseVariant(int i, int j) => (int)Math.Floor(TerraMath.Hash(i + 283, j + 71) * 3);
    }
}
