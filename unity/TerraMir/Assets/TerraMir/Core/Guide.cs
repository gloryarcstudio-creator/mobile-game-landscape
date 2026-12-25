// The «Синий пролив» guide (step U15): the prototype's next-step card for the chapters Unity already has.
// phaseInfo() names the chapter (the first change of the shore, the first house, the woodcutters' lodge, the
// gatherer's hut, the pier (U18), the crossing to the fishers and their first basket (U20), the harbour office
// (U21), then the open harbour, whose journal comes later), waiting122() finds its building site while it is being
// built, and syncBayUI() writes the card: «СЛЕДУЮЩИЙ ШАГ» with a short task, or «ИДЁТ СТРОЙКА» with the site's
// progress. earthDemo() finds a shore cell near the hall with shallow water beside it; the card's first press
// drags the shore out there once, so the player sees how it works (nextStep122).
using System;

namespace TerraMir.Core
{
    public static class Guide
    {
        public const int HallI = 12, HallJ = 13;   // HALL
        static readonly int[,] DIRS = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } };

        // phaseInfo(): title, text, the chapter button, key
        public static string[] Phase(Earthworks works, Construction sites)
        {
            if (sites.Land.ArtRevision < 447 && !works.DidEarth) return new[] { "Родная бухта", "Зажмите край берега и проведите к воде. Земля вытянется на той же высоте. Первый участок до четырёх клеток мелководья бесплатный.", "Изменить берег", "earth" };
            if (!Complete(sites, "house")) return new[] { "Первый дом", "Поставьте дом с крыльцом. Готовая площадка уже подобрана. Можно коснуться другого места на карте.", "Выбрать место · 4 бревна", "house" };
            if (!Complete(sites, "lumber")) return new[] { "Лес у берега", "Поставьте дом лесорубов возле деревьев. Первый работник начнёт приносить брёвна на склад.", "Выбрать место · 3 бревна", "lumber" };
            if (!Complete(sites, "gather")) return new[] { "Еда для соседей", "Собиратель пополняет запасы ягодами. Когда в готовом доме есть место и в ратуше есть еда, приходит новый житель.", "Выбрать место · 3 бревна", "gather" };
            if (sites.Campaign.Active && sites.Campaign.Stage >= 1 && !sites.List.Exists(b => b.Done && !b.Ruin && IslandCampaign.Venue(b.T) != null))
            {
                var underway = sites.List.Find(b => !b.Done && !b.Ruin && IslandCampaign.Venue(b.T) != null);
                return new[] { "Первое место досуга", "Двор сказителей приносит 4 монеты каждые две минуты. Накопленные монеты можно забрать, нажав на здание.", "Выбрать площадку", underway?.T ?? "songcourt" };
            }
            if (!Complete(sites, "pier")) return new[] { "Гавань в проливе", "Поставьте причал на берегу открытого моря. На лесорубах и домах можно назначать работу и улучшения.", "Выбрать место · 8 брёвен", "pier" };
            if (sites.Campaign.Active && !works.DidEarth && EarthDemo(sites.Land, sites.Lands, works, out _, out _, out _, out _, true))
                return new[] { "Расширить берег", "Посмотрите, как меняется берег, и подтвердите новую линию суши.", "Попробовать", "earth" };
            var bay = sites.Folk?.Bay;
            if (bay == null || bay.Phase == "home") return new[] { "Плыть к рыбакам", "С причала видны три рыбацких дома. Ваша лодка готова к первому переходу.", "Пересечь пролив", "sail" };
            if (bay.Deliveries == 0 && bay.Moving) return new[] { "Лодка в пути", bay.Phase == "outbound" ? "Лодка огибает отмели на пути к рыбакам." : "Рыбаки везут в город первую корзину.", "Показать лодку", "boat" };
            if (bay.Phase == "visit") return new[] { "Просьба рыбаков", "У мыса сломан настил. Помогите соседям — они поделятся чертежом дома на сваях и привезут рыбу.", "Починить · 4 бревна", "sail" };
            if (bay.Deliveries == 0) return new[] { "Рыбаки у причала", "Свободный житель заберёт корзину рыбы и отнесёт её на склад. Если все заняты, освободите одного работника.", "Показать причал", "port" };
            if (sites.Campaign.Active && sites.Campaign.Stage >= 2)
            {
                if (!sites.Lands.LandOpen(1)) return new[] { "Открыть Южную землю", "Отправьте экспедицию с причала. За проливом есть место для новой деревни.", "Выбрать экспедицию", "archipelago" };
                if (!sites.Campaign.Known(0)) return new[] { "Исследовать Круг солнцестояния", "На Южной земле сохранился каменный календарь. Снарядите исследователей.", "Посмотреть памятник", "stonecircle" };
            }
            if (!bay.HasProject) return new[] { "Большая гавань", "Маршрут открыт. Можно заложить портовую контору у причала: 10 камня, 10 минут. Стройка продолжится после выхода.", "Заложить · 10 камня", "office" };
            if (!bay.ProjectDone) return new[] { "Портовая контора", "До открытия осталось " + bay.OfficeMinutes() + " мин. Пока идёт работа, можно строить жильё и благоустраивать улицы.", "Показать гавань", "port" };
            // step U478: in campaign worlds the last card follows the campaign's next goal
            if (sites.Campaign.Active && !sites.Campaign.FestivalHeld)
            {
                string miss = sites.Campaign.Missing();
                return new[] { IslandCampaign.Chapters[sites.Campaign.Stage], sites.Campaign.NextGoal + (miss.Length > 0 ? ". " + miss : ""), "Открыть кампанию", "campaign" };
            }
            return new[] { "Гавань открыта", "Рыбаки возвращаются с уловом. Посмотрите другие берега, продолжайте стройку и открывайте земли из журнала поселения.", "Открыть журнал поселения", "journal" };
        }

        static bool Complete(Construction sites, string t)
        {
            foreach (var b in sites.List) if (b.T == t && b.Done && !b.Ruin) return true;
            return false;
        }

        // waiting122(k): the site of this chapter's building while it is being built
        public static Building Waiting(Construction sites, string key)
        {
            if (key != "house" && key != "lumber" && key != "gather" && key != "pier" && IslandCampaign.Venue(key) == null) return null;
            foreach (var b in sites.List) if (b.T == key && !b.Done && !b.Ruin) return b;
            return null;
        }

        // the card's short task (syncBayUI)
        public static string Task(string title)
        {
            switch (title)
            {
                case "Родная бухта": return "Расширить берег";
                case "Первый дом": return "Построить первый дом";
                case "Лес у берега": return "Поставить дом лесорубов";
                case "Еда для соседей": return "Поставить хижину собирателя";
                case "Гавань в проливе": return "Построить причал";
                default: return title;
            }
        }

        // the card: its small label and its line
        public static string[] Card(Earthworks works, Construction sites, out string label, out string line)   // step U832: returns the Phase it told of
        {
            var info = Phase(works, sites);
            var wait = Waiting(sites, info[3]);
            if (wait != null)
            {
                label = "ИДЁТ СТРОЙКА";
                line = (Construction.Kinds.TryGetValue(wait.T, out var d) ? d.Name : wait.T) + " · " + (int)Math.Floor(100 * wait.Prog + .5) + "%";
                if (sites.Campaign.Active)   // step U460: a stalled site says so on the card itself
                {
                    string why = sites.SiteWhy(wait);
                    if (wait.BuildSince > 0) line += " · осталось " + Construction.LeftText(sites.LeftSeconds(wait));   // step U503: the clock is running
                    else if (why == Construction.WHY_NOFREE) { label = "СТРОЙКА СТОИТ"; line += " · нет свободных жителей"; }
                    else if (why == Construction.WHY_NOWAY) { label = "СТРОЙКА СТОИТ"; line += " · строителям не дойти"; }
                }
            }
            else if ((info[3] == "archipelago" || info[3] == "campaign") && sites.TripInfo?.Invoke() is string trip && trip != "") { label = "ИДЁТ ЭКСПЕДИЦИЯ"; line = trip; }   // step U700
            else { label = "СЛЕДУЮЩИЙ ШАГ"; line = Task(info[0]); }
            return info;
        }

        // earthDemo(): a shore cell near the hall (a) and the shallow water to drag it to (b); any: whether there is one at all, the first will do (step U832)
        public static bool EarthDemo(LandShape land, Lands lands, Earthworks works, out double ax, out double az, out double bx, out double bz, bool any = false)
        {
            ax = az = bx = bz = 0;
            int W = land.W, H = land.H; double bd = 1e9; bool found = false;
            for (int j = 1; j < H - 1; j++)
                for (int i = 1; i < W - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Heights[c] != 2 || land.Obj[c] != 0 || land.Rock[c] != 0 || land.Bld[c] != 0 || lands.Hidden(c)) continue;
                    double d = Hypot(i - HallI - .5, j - HallJ - .5);
                    if (d >= bd || d > 11) continue;
                    for (int q = 0; q < 4; q++)
                    {
                        int qi = DIRS[q, 0], qj = DIRS[q, 1], n1 = land.Idx(i + qi, j + qj);
                        if (land.Heights[n1] != 1 || works.EarthReason(n1, 2).Length > 0) continue;
                        int i2 = i + qi * 2, j2 = j + qj * 2;
                        bool two = land.Inb(i2, j2) && land.Heights[land.Idx(i2, j2)] == 1 && works.EarthReason(land.Idx(i2, j2), 2).Length == 0;
                        double s = two ? 2 : 1.2;
                        ax = i + .5; az = j + .5; bx = i + .5 + qi * s; bz = j + .5 + qj * s;
                        bd = d; found = true; if (any) return true;
                        break;
                    }
                }
            return found;
        }

        static double Hypot(double x, double y) => Math.Sqrt(x * x + y * y);

        // cellAt(x, z)
        public static int CellAt(LandShape land, double x, double z) =>
            land.Idx(Math.Min(Math.Max((int)Math.Floor(x), 0), land.W - 1), Math.Min(Math.Max((int)Math.Floor(z), 0), land.H - 1));
    }
}
