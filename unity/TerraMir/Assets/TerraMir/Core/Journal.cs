// The settlement's journal (step U22), the prototype's GOALS, DEEDS, FINDS, goalIdx(), checkDeeds() and openJournal():
// fourteen goals in order (a reached goal stays reached: gDone), thirty-seven deeds of the settlement, each with a gift
// (dDone; a deed done while the game runs gives its gift and a toast), the five collections of finds, and the time
// spent in the valley (playT). What the port does not have yet counts as not done: bridges, decorations, wishes,
// the ship's rarities and the buildings of the new lands. The chronicle row, the notebook of sightings, the
// residents' wishes and the finale come with later steps.
// Step U29: the finds themselves (rollFind, gainFind): a piece of a collection turns up now and then when the ground
// is dug, a building is begun or a ruin restored, a tree or a boulder cleared or a tree felled; a full collection
// gives its gift and a festival. Their toasts wait their turn (noteFind), see Later.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Journal
    {
        public sealed class Goal { public string T; public Func<bool> D; }
        public sealed class Deed { public string T; public int N; public Func<int> V; public string R; public int RN; }
        public sealed class Find { public string Name, Who; public string[] Items; public string R; public int RN; }
        public sealed class Row { public string Mark, Text, Cls = ""; public bool Head; public int Show = -1; public bool Fold, Wish; }   // Wish: the residents' wish, with «Показать» and «Не сейчас» (step U644)

        public const int WISH_FROM = 7;
        static readonly string[] LATE_RUINS = { "light", "pavil", "tower", "obs", "manor", "fort", "lodge", "terem", "apiary", "birdst" };
        static readonly string[] OLD_NEW = { "light", "pavil", "tower" };
        // PLACE without the museum and the big buildings (bigB): the deed «one building of each kind»
        static readonly string[] PLACE = { "house", "bayForest", "bayStone", "bayStilt", "bayAttic", "bayForest2", "bayStone2", "bayStilt2", "lumber", "gather",
                                           "store", "fisher", "pier", "farm", "weaver", "quarry", "sawmill", "carpenter", "market", "bakery", "tools", "explorer" };
        public static string[] EachKind => PLACE;
        // step U838: a finished building of a kind; for a design, a house of its style that has reached its level (the list knows it only as "house")
        public static bool Stands(Construction sites, string kind) => sites.List.Exists(b => b.Done && !b.Ruin && Is(b, kind));
        public static bool Is(Building b, string kind) => Construction.Designs.TryGetValue(kind, out var d) ? b.T == "house" && (b.Style ?? "cottage") == d.Style && Math.Max(1, b.Lvl) >= d.Level : b.T == kind;
        const int OW = 50, OH = 24;   // the old area (oldA): the valley of the first versions

        public readonly Goal[] Goals;
        public readonly Deed[] Deeds;
        public static readonly Find[] FINDS =
        {
            new Find { Name = "Старые монеты", Who = "находят, когда копают землю и открывают тайники", Items = new[] { "медная монета", "серебряная монета", "монета с короной", "золотая монета" }, R = "stone", RN = 10 },
            new Find { Name = "Черепки", Who = "находят строители и в руинах забытых мест", Items = new[] { "осколок кувшина", "расписная плитка", "глиняная птичка", "целая чаша" }, R = "planks", RN = 8 },
            new Find { Name = "Ракушки", Who = "приносят рыбаки", Items = new[] { "ребристая ракушка", "витая ракушка", "морской гребешок", "жемчужина" }, R = "food", RN = 15 },
            new Find { Name = "Перья", Who = "приносят лесорубы", Items = new[] { "перо сойки", "перо совы", "перо цапли", "пустое гнездо" }, R = "wood", RN = 12 },
            new Find { Name = "Камни", Who = "приносят каменотёсы и те, кто расчищает валуны", Items = new[] { "кварц", "агат", "янтарь", "аметист" }, R = "stone", RN = 12 },
        };

        public readonly bool[] GDone, DDone;
        public readonly int[] DeedVals;
        public readonly int[] Finds = new int[5];   // a bit mask of the four finds per collection (fd)
        public readonly int[] FindP = new int[5];   // findP: tries since the last find of each collection (not saved)
        public Func<double> Rand;                   // Math.random() for rollFind; tests may set it
        // a toast that comes later (setTimeout) or waits for the one before it (noteFind's queue): message, seconds, delay, queued
        public bool Heard => Later != null;                    // somebody shows what is said later (step U865)
        public event Action<string, double, double, bool> Later;
        public int WishN;                           // wishes fulfilled (wishN): Core/Wishes (step U644)
        public Wishes Wishes;                       // step U644: what a resident asks for (null: not in the sheet)
        public double PlayT;                        // seconds in the valley (playT)
        public bool Ready;                          // unlockReady: after the first check, deeds give gifts and goals are told
        public int LastGoal = -1;
        public int Version;                         // goes up when a goal or a deed is reached (a save is due)
        public event Action<string> Toast;          // «Дело сделано: …»
        public event Action<string> GoalReached;    // «Цель выполнена: …», shown only when no other toast is on
        double clock;

        readonly LandShape land; readonly Lands lands; readonly Earthworks works; readonly Construction sites; readonly Folk folk;

        public Journal(LandShape land, Lands lands, Earthworks works, Construction sites, Folk folk)
        {
            this.land = land; this.lands = lands; this.works = works; this.sites = sites; this.folk = folk;
            var rnd = new Random(29); Rand = rnd.NextDouble;
            if (works != null) works.Dug += OnDug;
            if (folk != null) folk.Journal = this;
            Goals = new[]
            {
                land.ArtRevision >= 447 ? G("Постройте первый дом", () => HasB("house")) : G("Расширьте террасу в режиме «Земля»", () => works.DidEarth),
                land.ArtRevision >= 447 ? G("Постройте второй жилой дом", () => sites.HouseN() >= 2) : G("Постройте жилой дом: Стройка, затем Здания", () => HasB("house")),
                G("Постройте дом лесорубов рядом с лесом", () => HasB("lumber")),
                G("Постройте хижину собирателя рядом с кустами", () => HasB("gather")),
                G("Проложите путь к острову за облаками: насыпь или мост", () => lands.Found),
                G("Проложите дорожку: по ней жители ходят быстрее", () => Count(land.Path, p => p != 0) > 0),
                G("Постройте лесопилку, чтобы получать доски", () => HasB("sawmill")),
                G("Улучшите жилой дом: нажмите на него в режиме «Осмотр»", () => sites.List.Exists(b => b.T == "house" && b.Lvl >= 2)),
                G("Улучшите рабочее здание, например дом лесорубов", () => sites.List.Exists(b => b.T != "house" && Math.Max(1, b.Lvl) >= 2)),
                G("Восстановите руины: мельницу на холме и домик в старом саду", () => !sites.List.Exists(b => b.Ruin && (b.T == "mill" || b.T == "garden"))),
                G("Постройте дом исследователей, чтобы открыть землю на востоке", () => lands.FoundC || HasB("explorer")),
                G("Проложите исследователям путь к земле на востоке: мост через пролив", () => lands.FoundC),
                G("Восстановите старую каменоломню на нагорье", () => !sites.List.Exists(b => b.Ruin && Array.IndexOf(LATE_RUINS, b.T) < 0)),
                G("Сделайте поселение очень уютным: украшения, мебель и ткань", () => sites.VeryCozy()),
            };
            Deeds = new[]
            {
                D("Соберите 12 жителей", 12, () => folk.People.Count, "food", 10),
                D("Поставьте 12 украшений", 12, () => Count(land.Obj, k => k >= 10), "wood", 10),
                D("Проложите 40 клеток дорожек", 40, () => Count(land.Path, p => p != 0), "stone", 8),
                D("Постройте три моста", 3, () => land.Bridges.Count, "wood", 10),
                D("Найдите три старых тайника под землёй", 3, () => 4 - OldSecrets(), "planks", 6),
                D("Улучшите пять рабочих зданий", 5, () => sites.List.FindAll(b => b.Done && b.T != "house" && Math.Max(1, b.Lvl) >= 2).Count, "wood", 12),
                D("Улучшите три жилых дома до " + (land.ArtRevision >= 455 ? "второго" : "третьего") + " уровня", 3, () => sites.List.FindAll(b => b.T == "house" && b.Lvl >= (land.ArtRevision >= 455 ? 2 : 3)).Count, "stone", 10),   // step U838: houses have two levels
                D("Постройте по одному зданию каждого вида", PLACE.Length, () => Array.FindAll(PLACE, k => land.ArtRevision >= 455 ? Stands(sites, k) : sites.List.Exists(b => b.T == k && b.Done)).Length, "food", 15),
                D("Соберите 20 жителей", 20, () => folk.People.Count, "planks", 10),
                D("Измените форму земли на 60 клетках", 60, () => LandCnt((h, b) => h != b), "stone", 8),
                D("Выкопайте пруд или канал из 6 клеток", 6, () => LandCnt((h, b) => b >= 2 && h <= 1), "food", 12),
                D("Насыпьте холм: поднимите 5 клеток на два уровня", 5, () => LandCnt((h, b) => h - b >= 2), "planks", 8),
                D("Выполните пять просьб жителей", 5, () => WishN, "planks", 8),
                D("Восстановите три забытых места: маяк, беседку и смотровую башню", 3, () => Array.FindAll(OLD_NEW, HasB).Length, "food", 20),
                D("Поставьте три диковины с торгового корабля", 3, () => Count(land.Obj, k => k >= 17 && k <= 21), "stone", 12),
                D("Проведите в долине 18 минут", 18, () => (int)Math.Min(18, Math.Floor(PlayT / 60)), "wood", 15),
                D("Соберите две коллекции находок", 2, SetsDone, "planks", 10),
                D("Соберите все пять коллекций находок", 5, SetsDone, "food", 25),
                D("Восстановите старую обсерваторию на дальнем островке", 1, () => HasB("obs") ? 1 : 0, "planks", 12),
                D("Постройте верфь, главное здание у воды", 1, () => HasB("shipyard") ? 1 : 0, "planks", 10),
                D("Откройте плаваниями три новые земли", 3, LandsOpen, "food", 25),
                D("Заселите Южную землю: постройте там жилой дом", 1, () => HousesIn(1) > 0 ? 1 : 0, "wood", 15),
                D("Восстановите забытые места новых земель: усадьбу, крепость и сторожку", 3, () => Gone("manor") + Gone("fort") + Gone("lodge"), "stone", 25),
                D("Постройте школу и ветряную мельницу", 2, () => (HasB("school") ? 1 : 0) + (HasB("windmill") ? 1 : 0), "planks", 15),
                D("Постройте постоялый двор и конюшню", 2, () => (HasB("inn") ? 1 : 0) + (HasB("stable") ? 1 : 0), "stone", 15),
                D("Откройте плаванием Большой остров на дальнем юге", 1, () => lands.LandOpen(4) ? 1 : 0, "food", 30),
                D("Заселите Большой остров: три жилых дома и старый терем", 4, () => Math.Min(3, HousesIn(4)) + Gone("terem"), "planks", 20),
                D("Постройте Народный дом на новой земле", 1, () => HasB("nhall") ? 1 : 0, "food", 25),
                D("Постройте лодочную станцию", 1, () => HasB("boats") ? 1 : 0, "planks", 15),
                D("Объедините жилой квартал: 12 участков дорожек возле домов", 12, Neighbourhood, "stone", 8),
                D("Разбейте террасный сад: 4 украшения на поднятой земле", 4, TerraceGarden, "food", 10),
                D("Расширьте морскую бухту: 8 выкопанных участков, связанных с морем", 8, SeaCanal, "planks", 12),
                D("Откройте плаваниями Дальнюю землю и Птичий остров", 2, () => (lands.LandOpen(5) ? 1 : 0) + (lands.LandOpen(6) ? 1 : 0), "planks", 20),
                D("Заселите Дальнюю землю: постройте там жилой дом", 1, () => HousesIn(5) > 0 ? 1 : 0, "wood", 20),
                D("Восстановите старую пасеку и птичью станцию на южных землях", 2, () => Gone("apiary") + Gone("birdst"), "food", 30),
                D("Откройте плаваниями Тёплую землю и Коралловый атолл", 2, () => (lands.LandOpen(7) ? 1 : 0) + (lands.LandOpen(8) ? 1 : 0), "stone", 20),
                D("Заселите Тёплую землю: постройте там два жилых дома", 2, () => Math.Min(2, HousesIn(7)), "planks", 25),
            };
            GDone = new bool[Goals.Length]; DDone = new bool[Deeds.Length]; DeedVals = new int[Deeds.Length];
        }

        static Goal G(string t, Func<bool> d) => new Goal { T = t, D = d };
        static Deed D(string t, int n, Func<int> v, string r, int rn) => new Deed { T = t, N = n, V = v, R = r, RN = rn };

        // worksAs(t) / hasB(t): a finished building of that kind that is not a ruin
        bool HasB(string t) => sites.List.Exists(b => b.T == t && b.Done && !b.Ruin);
        // a forgotten place counts once it works again, or when this world does not have it at all
        int Gone(string t) => HasB(t) || !sites.List.Exists(b => b.T == t) ? 1 : 0;
        int HousesIn(int region) => sites.List.FindAll(b => b.T == "house" && b.Done && land.Region[land.Idx(b.I, b.J)] == region).Count;
        int LandsOpen() { int n = 0; for (int k = 1; k <= 8; k++) if (lands.LandOpen(k)) n++; return n; }
        static int Count(byte[] a, Func<byte, bool> fn) { int n = 0; for (int c = 0; c < a.Length; c++) if (fn(a[c])) n++; return n; }
        int LandCnt(Func<int, int, bool> fn) { int n = 0; for (int c = 0; c < land.N; c++) if (fn(land.Heights[c], lands.BaseH[c])) n++; return n; }
        int OldSecrets() { int n = 0; for (int c = 0; c < land.N; c++) if (land.Secret[c] != 0 && c % land.W < OW && c < land.W * OH) n++; return n; }
        static int Bits(int m) => (m & 1) + (m >> 1 & 1) + (m >> 2 & 1) + (m >> 3 & 1);
        public int FindsN() { int n = 0; foreach (int m in Finds) n += Bits(m); return n; }
        public int SetsDone() { int n = 0; foreach (int m in Finds) if (m == 15) n++; return n; }

        // ---------- finds (step U29) ----------

        public void Note(string msg, double seconds, double delay, bool queued) => Later?.Invoke(msg, seconds, delay, queued);

        // rollFind(s, ch, pity): a missing piece of collection s, or -1; `pity` tries in a row guarantee one;
        // the restored observatory doubles the chance and halves the tries
        public int RollFind(int s, double ch, int pity)
        {
            if (Finds[s] == 15) return -1;
            if (sites.WorksAs("obs")) { ch *= 2; pity = (int)Math.Ceiling(pity / 2.0); }
            FindP[s]++;
            if (Rand() >= ch && FindP[s] < pity) return -1;
            FindP[s] = 0;
            var miss = new List<int>();
            for (int i = 0; i < 4; i++) if ((Finds[s] >> i & 1) == 0) miss.Add(i);
            return miss[(int)Math.Floor(Rand() * miss.Count)];
        }

        // gainFind(s, i, who, x, z, delay): the piece goes into its collection; a full one gives its gift and a festival
        public void GainFind(int s, int i, string who, double delay = 0)
        {
            if (i < 0 || i > 3 || (Finds[s] >> i & 1) != 0) return;
            Finds[s] |= 1 << i; Version++;
            var F = FINDS[s]; bool full = Finds[s] == 15;
            string msg; double sec;
            if (full)
            {
                works.Stock.Add(F.R, F.RN); folk?.StartFest(10); sec = 5.6;
                msg = "Коллекция «" + F.Name + "» собрана: " + string.Join(", ", F.Items) + ". Жители празднуют и дарят: " + GiftText(F.R, F.RN)
                      + (sites.WorksAs("museum") ? ". В кабинете находок стало уютнее" : "");
            }
            else { sec = 4.2; msg = who + ": " + F.Items[i] + ". Коллекция «" + F.Name + "»: " + Bits(Finds[s]) + " из 4. Все находки в журнале"; }
            Note(msg, sec, delay, true);
        }

        // confirmOp('earth'): a cache dug up gives a coin for sure, plain digging now and then (6 % a cell, at most 40 %)
        void OnDug(int dug, string loot)
        {
            int q = loot.Length > 0 ? RollFind(0, 1, 1) : dug > 0 ? RollFind(0, Math.Min(.4, dug * .06), 8) : -1;
            if (q >= 0) GainFind(0, q, loot.Length > 0 ? "В тайнике лежала" : "В земле нашлась", loot.Length > 0 ? 2.4 : .7);
        }

        // the deeds are counted twice a second: the same two lists serve each time (step U832)
        bool[] marks; readonly List<int> sea = new List<int>();
        bool[] Marked() { if (marks == null || marks.Length != land.N) marks = new bool[land.N]; else Array.Clear(marks, 0, marks.Length); return marks; }

        // neighbourhood284(): path cells round the finished houses (two cells out, three on the far side)
        int Neighbourhood()
        {
            int W = land.W, H = land.H;
            var near = Marked();
            foreach (var b in sites.List)
                if (b.T == "house" && b.Done)
                    for (int z = Math.Max(0, b.J - 2); z <= Math.Min(H - 1, b.J + 3); z++)
                        for (int x = Math.Max(0, b.I - 2); x <= Math.Min(W - 1, b.I + 3); x++) near[land.Idx(x, z)] = true;
            int n = 0;
            for (int c = 0; c < land.N; c++) if (near[c] && land.Path[c] != 0 && !lands.Hidden(c)) n++;
            return n;
        }

        // terraceGarden284(): decorations (10..16) on land raised to level 3 or more
        int TerraceGarden()
        {
            int n = 0;
            for (int c = 0; c < land.N; c++)
                if (!lands.Hidden(c) && land.Obj[c] >= 10 && land.Obj[c] <= 16 && land.Heights[c] >= 3 && land.Heights[c] > lands.BaseH[c]) n++;
            return n;
        }

        // seaCanal284(): dug cells (land before, under level 2 now) that the sea reaches from the edge of the map
        int SeaCanal()
        {
            int W = land.W, N = land.N, n = 0;
            var seen = Marked(); var q = sea; q.Clear();
            for (int c = 0; c < N; c++)
                if ((c % W == 0 || c % W == W - 1 || c < W || c >= N - W) && land.Heights[c] < 2) { seen[c] = true; q.Add(c); }
            for (int k = 0; k < q.Count; k++)
            {
                int c = q[k], x = c % W, z = c / W;
                if (lands.BaseH[c] >= 2 && !lands.Hidden(c)) n++;
                for (int e = 0; e < 4; e++)
                {
                    int xx = x + (e == 0 ? 1 : e == 1 ? -1 : 0), zz = z + (e == 2 ? 1 : e == 3 ? -1 : 0);
                    if (!land.Inb(xx, zz)) continue;
                    int p = land.Idx(xx, zz);
                    if (!seen[p] && land.Heights[p] < 2) { seen[p] = true; q.Add(p); }
                }
            }
            return n;
        }

        public static string GiftText(string r, int n) => (r == "wood" ? "дерево" : r == "planks" ? "доски" : r == "stone" ? "камень" : "еда") + " +" + n;

        // goalIdx(): the first goal not reached yet; a reached goal stays reached
        public int GoalIdx()
        {
            for (int k = 0; k < Goals.Length; k++)
            {
                if (!GDone[k] && Goals[k].D()) { GDone[k] = true; Version++; }
                if (!GDone[k]) return k;
            }
            return Goals.Length;
        }

        public int DeedsDone() { int n = 0; foreach (bool d in DDone) if (d) n++; return n; }

        // checkDeeds(): marks the deeds that are done (with the gift once the game runs); returns the unfinished deed
        // that is closest to done, or -1
        public int CheckDeeds()
        {
            int best = -1; double bp = -1;
            for (int k = 0; k < Deeds.Length; k++)
            {
                var d = Deeds[k];
                int v = Math.Min(d.N, d.V());
                DeedVals[k] = v;
                if (!DDone[k] && v >= d.N)
                {
                    DDone[k] = true; Version++;
                    if (Ready)
                    {
                        works.Stock.Add(d.R, d.RN);
                        folk?.StartFest(14);   // the residents celebrate by the hall (step U28)
                        Toast?.Invoke("Дело сделано: «" + d.T + "». Жители празднуют " + (HasB("nhall") ? "у ратуши и у Народного дома" : "у ратуши") + " и дарят: " + GiftText(d.R, d.RN));
                    }
                }
                if (!DDone[k] && (double)v / d.N > bp) { bp = (double)v / d.N; best = k; }
            }
            return best;
        }

        // the part of updateUI() that follows the goals: a reached goal is told once the fishers have brought their
        // first basket (bayReady && !bay.deliveries keeps quiet); the last one calls the finale (step U646)
        public void Check()
        {
            var bay = folk != null ? folk.Bay : null;
            if (InCampaign) Reached((bay == null || bay.Deliveries > 0) && Ready && LastGoal >= 0);   // step U708
            int gi = GoalIdx();
            CheckDeeds();
            if (!InCampaign && (bay == null || bay.Deliveries > 0) && Ready && LastGoal >= 0 && gi > LastGoal && gi < Goals.Length)
                GoalReached?.Invoke("Цель выполнена: «" + Goals[gi - 1].T + "»");
            if ((InCampaign || bay == null || bay.Deliveries > 0) && Ready && LastGoal >= 0 && LastGoal < Goals.Length && gi >= Goals.Length) Finished?.Invoke();      // step U852: in the campaign whoever has never sailed to the fishers had no finale at all
            LastGoal = gi;
        }

        // openFinale(): what the sheet tells after the last goal (step U646)
        public event Action Finished;
        public string FinaleText() => "Все " + Goals.Length + " целей выполнены. Долина обжита: у жителей есть дома, работа и уют, а облака над соседними землями разошлись.";
        public const string FINALE_AFTER = "Дальше торопиться некуда. Остались дела поселения с подарками и просьбы жителей, а землю можно менять как хочется.";
        public List<string> FinaleRows()
        {
            CheckDeeds(); int decor = 0, done = 0, built = 0;
            for (int c = 0; c < land.N; c++) if (land.Obj[c] >= 10) decor++;
            foreach (bool d in DDone) if (d) done++;
            foreach (var b in sites.List) if (b.Done && !b.Ruin) built++;
            return new List<string> { "Жителей: " + (folk?.People.Count ?? 0), "Зданий: " + built, "Украшений: " + decor, "Изменено клеток земли: " + LandCnt((h, b) => h != b),
                                      "Дел поселения сделано: " + done + " из " + DDone.Length, "Времени в игре: " + PlayText(PlayT) };
        }
        public static string PlayText(double s) => s < 3600 ? Math.Max(1, Math.Floor(s / 60 + .5)) + " мин" : Math.Floor(s / 3600) + " ч " + Math.Floor(s % 3600 / 60 + .5) + " мин";

        // the animation loop's playT += clamp(raw, 0, 1), and the checks that updateUI() makes after each change
        public void Tick(double dt)
        {
            PlayT += Math.Min(1, Math.Max(0, dt));
            if ((clock += dt) >= .5) { clock = 0; Check(); }
        }

        // openJournal(): the title and the rows of the sheet; showGoals unfolds the goals once they are all done
        public string Title()
        {
            int gi = GoalIdx();
            return gi >= Goals.Length ? "Журнал: цели выполнены" : "Журнал целей: " + gi + " из " + Goals.Length;
        }

        public List<Row> Rows(bool showGoals)
        {
            var L = new List<Row>();
            int gi = GoalIdx(); bool allG = gi >= Goals.Length;
            void head(string t) => L.Add(new Row { Head = true, Text = t });
            void goalsPart()
            {
                for (int k = 0; k < Goals.Length; k++)
                {
                    bool ok = GDone[k] || Goals[k].D();
                    L.Add(new Row { Mark = ok ? "✓" : k == gi ? "→" : "·", Text = Goals[k].T, Cls = ok ? "done" : k == gi ? "cur" : "", Show = k == gi ? k : -1 });
                }
            }
            void deedsPart()
            {
                int di = CheckDeeds();
                head("Дела поселения: " + DeedsDone() + " из " + Deeds.Length + ". За каждое жители дарят подарок");
                var order = new List<int>();
                for (int k = 0; k < Deeds.Length; k++) order.Add(k);
                if (allG) order.Sort((a, b) => { int x = (DDone[a] ? 1 : 0) - (DDone[b] ? 1 : 0); return x != 0 ? x : a - b; });   // unfinished first
                foreach (int k in order)
                {
                    var d = Deeds[k]; bool ok = DDone[k];
                    L.Add(new Row { Mark = ok ? "✓" : "·", Text = d.T + (ok ? "" : " · " + DeedVals[k] + " из " + d.N + " · подарок: " + GiftText(d.R, d.RN)), Cls = ok ? "done" : k == di && allG ? "cur" : "" });
                }
            }
            void findsPart()
            {
                if (FindsN() == 0 && gi < 4) return;
                head("Коллекции находок: " + FindsN() + " из 20, собрано " + SetsDone() + " из 5");
                for (int s = 0; s < FINDS.Length; s++)
                {
                    var F = FINDS[s]; int m = Finds[s]; bool ok = m == 15;
                    var got = new List<string>(); string dots = "";
                    for (int i = 0; i < 4; i++) { if ((m >> i & 1) != 0) got.Add(F.Items[i]); dots += (m >> i & 1) != 0 ? "●" : "○"; }
                    L.Add(new Row { Mark = ok ? "✓" : "·", Text = F.Name + " " + dots + (got.Count > 0 ? ": " + string.Join(", ", got) : "") + (ok ? "" : ". Их " + F.Who + " · подарок: " + GiftText(F.R, F.RN)), Cls = ok ? "done" : "" });
                }
                if (!sites.List.Exists(b => b.T == "museum"))   // step U88
                {
                    string lr = sites.LockReason("museum");
                    L.Add(new Row { Mark = "·", Text = "Кабинет находок: " + (lr != "" ? lr : "можно построить, он в списке «Здания»") });
                }
            }
            if (Wishes != null && gi >= WISH_FROM)
            {
                head(Wishes.Head());
                L.Add(new Row { Mark = Wishes.Now != null ? "→" : "·", Text = Wishes.Line(), Cls = Wishes.Now != null ? "cur" : "", Wish = Wishes.Now != null });
            }
            if (!allG) { if (gi >= WISH_FROM) head("Цели"); goalsPart(); deedsPart(); findsPart(); }
            else
            {
                deedsPart(); findsPart(); head("Цели");
                L.Add(new Row { Mark = "✓", Text = "Все " + Goals.Length + " целей выполнены", Cls = "done", Fold = true });
                if (showGoals) goalsPart();
            }
            return L;
        }
    }
}
