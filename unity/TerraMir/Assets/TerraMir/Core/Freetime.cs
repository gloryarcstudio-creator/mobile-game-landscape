// Step U1241: «Занятия»: everything the player can do with own hands, on one page. Since step U1217 there are a dozen such things (a flight in the balloon, a trip under sail, fishing, the kite, a pot, an own flower bed …), each behind the card
// of some building, child or decoration. Here each has its line: how far one has come with it, whether it can be begun just now, and if not, what it takes: a building, a decoration, dry weather, an expedition at sea.
// Runtime/FreetimePanel draws the page and leads there; the pictures are Core/Toybox.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Freetime
    {
        public enum What { Fly, Sail, Fish, Kite, Clay, Bed, Tube, Stars, Horses, Log, Rooms, Style, Bake, Harp, Tale, Rings, Dinner, Scarf, Stall, Boat, Regatta, Freesail, Ship, Walls, Berries, Jam, Mow, Stones, Skyfire, Honey, Cat, Dog, Beacon, Seek, Paint, Sand, Garland, Skim }
        public static readonly int ALL = Enum.GetValues(typeof(What)).Length;
        // Go: it can be begun; Wait: not just now; Show: its building is being built or lies in ruins; Build: it can be built; Lay: a decoration is missing; Shut: what it needs cannot be built yet
        public enum Way { Go, Wait, Show, Build, Lay, Shut }
        public struct Row { public What What; public Way Way; public string Words; public int Done, Of; public bool Fresh; public Building At; }      // Of: 0 where nothing is counted; Fresh: it has become possible since the page was last open

        static readonly string[] NAMES = { "Воздушный шар", "Прогулка под парусом", "Рыбалка", "Воздушный змей", "Гончарный круг", "Свой цветник", "Подзорная труба", "Телескоп", "Лошади в конюшне", "Корабль экспедиции", "Заглянуть в дома", "Убранство дома", "Свой каравай", "Гусли", "Двор сказителей", "Площадка для колец", "Праздничная роща", "Ярмарка ткачей", "Рынок", "Ваша лодка", "Регата", "Под своим парусом", "Верфь", "Помочь на стройке", "По ягоды", "Сварить варенье", "На сенокос", "Что внутри камня", "Салют над заливом", "Свой мёд", "Погладить кошку", "Поиграть с собакой", "На маяке", "Прятки", "Картина красками", "Замок из песка", "Сплести венок", "Пускать блинчики" };
        static readonly string[] ACTS = { "Взлететь", "Отплыть", "Порыбачить", "Запустить", "Лепить", "К цветам", "Смотреть", "Смотреть", "Угостить", "На борт", "Заглянуть", "Обставить", "Испечь", "Сыграть", "Послушать", "Сыграть", "Угощать", "Покрасить", "Взвесить", "К лодке", "На старт", "Отчалить", "Построить", "За молоток", "Собирать", "Варить", "Косить", "Открыть", "Запустить", "За мёдом", "Погладить", "Позвать", "На вахту", "Искать", "Рисовать", "Строить", "Сплести", "Бросить" };
        static readonly string[] KINDS = { "explorer", "boats", "fisher", "", "", "", "explorer", "obs", "stable", "", "", "house", "bakery", "", Fableyard.KIND, Ringyard.KIND, Grovetable.KIND, Vatyard.KIND, Marketstall.KIND, "pier", "pier", "pier", Shipwrights.KIND, "", "", "", "", "quarry", "", "", "", "", Rooms.BEACON, "", "", "", "", "" };
        static readonly string[] NEEDS = { "Нужен дом исследователей", "Нужна лодочная станция", "Нужна рыбацкая хижина", "", "Нужен гончарный круг: он среди украшений", "Нужна клумба: она среди украшений", "Нужен дом исследователей", "Нужна обсерватория", "Нужна конюшня", "", "", "Нужен жилой дом", "Нужна пекарня", "", "Нужен двор сказителей", "Нужна площадка для колец", "Нужна праздничная роща", "Нужна ярмарка ткачей", "Нужен рынок", "Нужен причал", "Нужен причал", "Нужен причал", "Нужна верфь", "", "", "", "", "Нужна каменоломня", "", "Нужен улей: он среди украшений", "", "Нужна собачья будка", "Нужен старый маяк", "", "Нужен мольберт: он среди украшений", "", "", "" };
        static readonly string[] FIRST = { "Над всеми островами, с соседями в корзине", "Вокруг островов, с соседями на борту", "С берега у рыбацкой хижины", "На лужайке, вместе с ребёнком", "Слепить, расписать и подарить соседям", "Посадить цветы и собрать букет", "Чужие берега и их звери вблизи", "Луна, планеты и туманности", "Дать яблоко и подружиться", "Палуба, рулевой и судовой журнал", "Чем заняты жители дома и на работе", "Стены, шторы и ковёр по вашему вкусу", "Замесить, украсить и достать румяным", "Семь мелодий, а соседи пляшут в такт", "Сказки с расписными куклами, смех и хлопки", "Пять колец и соперник из соседей", "Загадки гостей и угощение", "Платок с вашим узором", "За прилавком, у весов с гирьками", "Парус, картинка, цвет борта и имя", "Гонка на лодках с соседями", "Плыть куда захочется", "Корабль: от киля до паруса", "Подобрать доски и забить гвозди", "Калина, облепиха и другие ягоды", "Из собранных ягод, с сахаром и пенкой", "Коса, грабли и стог на лугу", "Аметист, аммонит или что-то ещё?", "Вечер, плот с ракетами и желания соседей", "Дымок, соты, медогонка и баночка", "Где приятнее: за ушком или лобик?", "Палочка, шесть трюков и похвала", "Луч, вспышки и корабли в темноте", "Дети прячутся, вы считаете и ищете", "Краски, кисти и двенадцать рисунков", "Ведёрки, башни и пожелания детей", "Девять цветов и счастливый сосед", "Камешки, буйки и счёт вслух" };
        static readonly string[] COUNTED = { "Земель с высоты: ", "", "Поймано видов: ", "Показано фигур: ", "Слеплено горшков: ", "", "", "Найдено на небе: ", "Сердечек: ", "Новых записей: ", "Осмотрено: ", "", "Испечено хлебов: ", "Сыграно мелодий: ", "Услышано сказок: ", "Лучший счёт: ", "Угадано подряд: ", "Узоров: ", "Покупок взвешено: ", "", "Побед: ", "Мест на карте: ", "Спущено кораблей: ", "Сколочено стен: ", "Полных корзин: ", "Банок варенья: ", "Сложено стогов: ", "Открыто камней: ", "Больших финалов: ", "Баночек мёда: ", "Кошек в друзьях: ", "Выучено трюков: ", "Кораблей приведено: ", "Найдено детей: ", "Нарисовано картин: ", "Построено замков: ", "Сплетено венков: ", "Брошено камешков: " };

        public static string Name(What w) => NAMES[(int)w]; public static string Act(What w) => ACTS[(int)w]; public static string Kind(What w) => KINDS[(int)w]; public static string Picture(What w) => "own_toy_" + Herds.TOYS[(int)w];

        // step U1266: where one looks for it: on the water, at a craft, among games and feasts, on a walk
        public const int GROUPS = 4, WATER = 0, CRAFTS = 1, GAMES = 2, WALKS = 3; public static readonly string[] GROUP = { "У воды", "Мастерить", "Играть", "Гулять" };
        static readonly int[] GROUPED = { WALKS, WATER, WATER, GAMES, CRAFTS, CRAFTS, WALKS, WALKS, WALKS, WATER, WALKS, CRAFTS, CRAFTS, GAMES, GAMES, GAMES, GAMES, CRAFTS, GAMES, WATER, WATER, WATER, WATER, CRAFTS, WALKS, CRAFTS, WALKS, CRAFTS, GAMES, WALKS, GAMES, GAMES, WATER, WALKS, CRAFTS, WATER, CRAFTS, WATER }; public static int Group(What w) => GROUPED[(int)w];
        // what stands at the head of the page: of all that can be begun one that was never tried, another one each day; −1: nothing. It does not change because something else can be begun meanwhile
        public static int Offer(List<Row> rows, Func<What, bool> tried, int day) { int best = -1, least = int.MaxValue; for (int k = 0; k < rows.Count; k++) { if (rows[k].Way != Way.Go) continue; int w = (int)rows[k].What, n = ((w * 11 + Math.Abs(day) * 17) % 53 * 64 + w) + (tried(rows[k].What) ? 1 << 20 : 0); if (n < least) { least = n; best = k; } } return best; }

        readonly Construction town; long seen;
        public Func<What, int> Count = w => 0;            // how many of them are found, caught, met …
        public Func<What, int> Most = w => 0;              // and how many there are; 0: nobody counts
        public Func<bool> Dry = () => true, Child = () => false, Aboard = () => false, Moored = () => true, Site = () => false, Bush = () => false, Picked = () => false, Hays = () => false, Geodes = () => false, Shore = () => false;      // no rain; a child who can fly the kite; the expedition's ship can be boarded
        public Func<bool> Skims1 = () => false;            // step U1290: there is a shore from which a stone can hop
        public Func<bool> Meadow1 = () => false;           // step U1289: there is a lawn for weaving a wreath
        public Func<bool> Beach1 = () => false;            // step U1285: there is a level beach by the water and somebody to build with
        public Func<bool> Easel1 = () => false;            // step U1283: an easel stands in the village
        public Func<bool> Kennel1 = () => false;           // step U1276: a dog lives in the village
        public Func<bool> Puss = () => false;              // step U1275: a cat lives in the village
        public Func<int> Comb = () => -1;                 // step U1273: whether one can go for honey: −1 there is no beehive, 0 not just now, 1 yes
        public Func<int> Wheel = () => -1;                 // the cell of a potter's wheel, −1: none
        public Func<(int call, int left)> Beds = () => (-1, 0);      // a flower bed: 2 in bloom, 1 dry, 0 one could be planted, 3 it grows (left: seconds), −1 none
        public Func<What, bool> Tried = w => false;
        public Func<Building, bool> Shown = b => true;     // whether it stands on land one can see
        public Freetime(Construction town, int seen = 0, int more = 0) { this.town = town; this.seen = (uint)seen | (long)more << 32; }      // more (step U1277): the bits of what came after the first 32
        public int Saved => (int)(seen & 0xffffffffL); public int More => (int)(seen >> 32);

        // the building it is done at: one that is ready comes before one that is not
        public Building At(What w) { string kind = KINDS[(int)w]; if (kind == "") return null; Building any = null; foreach (var b in town.List) if (b.T == kind && Shown(b)) { if (b.Done && !b.Ruin) return b; if (any == null || any.Ruin && !b.Ruin) any = b; } return any; }

        // step U1282: no child comes: there is none yet, and the way leads to a house that can grow (Kids: they live in houses of the second level), or all of them have something to do
        void Young(ref Row r)
        {
            Building low = null; bool any = false; foreach (var b in town.List) if (b.T == "house" && b.Done && !b.Ruin && Shown(b)) { any |= b.Lvl >= 2; if (b.Lvl < 2) low ??= b; }
            if (any || low == null) { r.Way = Way.Wait; r.Words = any ? "Детям некогда: загляните чуть позже" : "Нужны дети: постройте жилой дом"; } else { r.Way = Way.Show; r.At = low; r.Words = "Нужны дети: улучшите жилой дом"; }
        }

        public Row Of(What w)
        {
            int k = (int)w; var r = new Row { What = w, Done = Math.Max(0, Count(w)), Of = Most(w), Words = FIRST[k] }; if (r.Of > 0) r.Done = Math.Min(r.Of, r.Done); if (r.Done > 0 && COUNTED[k] != "") r.Words = COUNTED[k] + r.Done + (r.Of > 0 ? " из " + r.Of : "");
            if (KINDS[k] != "")
            {
                r.At = At(w); if (r.At == null)
                {
                    string kind = KINDS[k], why = town.LockReason(kind); bool far = town.List.Exists(b => b.T == kind), made = !far && Array.IndexOf(Construction.Menu, kind) >= 0;      // it stands on land that is still under clouds; one can build it oneself
                    r.Way = made && why == "" ? Way.Build : Way.Shut; r.Words = NEEDS[k] + (far ? ": " + (NEEDS[k].StartsWith("Нужен") ? "он" : "она") + " на неоткрытой земле" : made ? Also(NEEDS[k], why) : ""); return r;
                }
                if (r.At.Ruin) { r.Way = Way.Show; r.Words = "Можно восстановить: " + Lower(Construction.DisplayName(r.At)); return r; } if (!r.At.Done) { r.Way = Way.Show; r.Words = "Скоро: " + Lower(Construction.DisplayName(r.At)) + " строится"; return r; }
            }
            switch (w)
            {
                case What.Fly: if (!Dry()) { r.Way = Way.Wait; r.Words = "Идёт дождь. Дождитесь ясного неба"; } break;
                case What.Kite: if (!Child()) Young(ref r); else if (!Dry()) { r.Way = Way.Wait; r.Words = "Идёт дождь. Дождитесь ясного неба"; } break;
                case What.Harp: if (!Dry()) { r.Way = Way.Wait; r.Words = "Идёт дождь. Дождитесь ясного неба"; } break;
                case What.Clay: if (Wheel() < 0) { r.Way = Way.Lay; r.Words = NEEDS[k]; } break;
                case What.Bed:
                    var (call, left) = Beds(); if (call < 0) { r.Way = Way.Lay; r.Words = NEEDS[k]; } else if (call > 0) r.Words = call == 2 ? "Расцвёл: можно срезать букет" : call == 1 ? "Земля сухая, пора полить" : "Растёт, расцветёт через " + Construction.LeftText(Math.Max(1, left)); break;
                case What.Freesail: case What.Regatta: case What.Boat: if (!Moored()) { r.Way = Way.Wait; r.Words = "Лодке пока негде встать на якорь"; } break;
                case What.Seek: if (!Child()) Young(ref r); break;      // step U1278
                case What.Dog: if (!Kennel1()) { r.Way = Way.Lay; r.Words = NEEDS[k]; } break;
                case What.Skim: if (!Skims1()) { r.Way = Way.Wait; r.Words = "Нужен берег с видом на открытую воду"; } break;      // step U1290
                case What.Garland: if (!Meadow1()) { r.Way = Way.Wait; r.Words = "Когда найдётся свободная лужайка"; } break;      // step U1289
                case What.Sand: if (!Beach1()) { r.Way = Way.Wait; r.Words = "Когда найдётся ровный пляж у воды"; } break;      // step U1285
                case What.Paint: if (!Easel1()) { r.Way = Way.Lay; r.Words = NEEDS[k]; } break;      // step U1283
                case What.Cat: if (!Puss()) { r.Way = Way.Wait; r.Words = "Когда в деревне поселится кошка"; } break;
                case What.Honey: int comb = Comb(); if (comb < 0) { r.Way = Way.Lay; r.Words = NEEDS[k]; } else if (comb == 0) { r.Way = Way.Wait; r.Words = "Когда возле улья будет место"; } break;
                case What.Skyfire: if (!Shore()) { r.Way = Way.Wait; r.Words = "Когда найдётся берег с видом на море"; } break;
                case What.Stones: if (!Geodes()) { r.Way = Way.Wait; r.Words = "Когда возле каменоломни будет место"; } break;
                case What.Mow: if (!Hays()) { r.Way = Way.Wait; r.Words = "Когда найдётся ровная лужайка"; } break;
                case What.Jam: if (!Picked()) { r.Way = Way.Wait; r.Words = "Когда наберёте корзину ягод"; } break;
                case What.Berries: if (!Bush()) { r.Way = Way.Wait; r.Words = "Когда на кустах поспеют ягоды"; } break;
                case What.Walls: if (!Site()) { r.Way = Way.Wait; r.Words = "Когда жители что-нибудь строят"; } break;
                case What.Log: if (!Aboard()) { r.Way = Way.Wait; r.Words = "Когда экспедиция выйдет в море"; } break;
            }
            return r;
        }
        // «Нужна конюшня, а для неё ферма и 16 жителей»
        static string Also(string need, string why) { if (why == "") return ""; int at = why.IndexOf(' '); return at > 0 && at < 6 && why.StartsWith("Нуж") ? (need.StartsWith("Нужен") ? ", а для него " : ", а для неё ") + why.Substring(at + 1) : ". " + why; }
        static string Lower(string s) => s.Length == 0 ? s : char.ToLowerInvariant(s[0]) + s.Substring(1);

        // what can be begun comes first, then what has to wait, then what is missing; among them always in the same order, so that one finds it again
        public List<Row> Rows()
        {
            var all = new List<Row>(); for (int pass = 0; pass < 3; pass++) for (int k = 0; k < ALL; k++) { var r = Of((What)k); if ((r.Way == Way.Go ? 0 : r.Way == Way.Wait || r.Way == Way.Show ? 1 : 2) != pass) continue; r.Fresh = r.Way == Way.Go && (seen >> k & 1) == 0 && !Tried((What)k); all.Add(r); } return all;
        }
        // the page is open: what can be begun on it is not new any more (true: something was)
        public bool See(List<Row> rows) { long was = seen; foreach (var r in rows) if (r.Way == Way.Go) seen |= 1L << (int)r.What; return seen != was; }
        // the button under the map: there when a few of them can be begun
        public const int FEW = 3; public static bool Worth(List<Row> rows) { int n = 0; foreach (var r in rows) if (r.Way == Way.Go) n++; return n >= FEW; }
    }
}
