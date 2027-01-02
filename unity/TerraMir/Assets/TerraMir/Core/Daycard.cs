// Step U1279: «Приглашение дня»: each day one of the neighbours asks the player to one of the things on the page «Занятия», and after it a postcard comes: a picture in front, a few words on the back, a stamp with the date. Whom one gets it from, which
// of them it is and what has come so far is decided here; the pictures are painted by Core/Daycardart, Runtime/DaycardPanel shows them. Nothing is lost when a day is left out: who was not visited asks again another time.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace TerraMir.Core
{
    public sealed class Daycard
    {
        // Call: how one is asked; Front: what stands on the picture; Note: what is written on the back. In the order of Freetime.What
        public struct Words { public string Call, Front, Note; public Words(string call, string front, string note) { Call = call; Front = front; Note = note; } }
        public static readonly Words[] ALL =
        {
            new Words("Шар уже надули. Не хватает только вас.", "Привет с высоты!", "Сверху наш посёлок похож на пирог с черникой. Хорошо, что вы были рядом."),
            new Words("Ветер ровный, парус поднят. Прокатимся?", "Попутного ветра!", "Волны, соль на губах и вы у борта. Такие дни стоит отправлять почтой."),
            new Words("Клюёт с самого утра. Удочка для вас готова.", "Ни хвоста, ни чешуи!", "Рыба сказала, что вы ей понравились. Мы перевели как могли."),
            new Words("Змей хвостом машет, в небо просится!", "Держу небо за нитку", "Змей спит под кроватью. Ему снится, что мы его опять запускаем."),
            new Words("Глина размята, круг скучает. Слепим что-нибудь?", "Вылеплено вместе", "Ваш горшок стоит на окне. В нём уже живут два карандаша и солнце."),
            new Words("Земля тёплая, лейка полная. Пойдёмте к цветам?", "Цветы для вас", "Засушили один цветок между страниц. Книга теперь пахнет садом."),
            new Words("Видно далеко-далеко. Загляните в трубу!", "Вижу вас отсюда!", "В трубу видно всё: три острова, двух чаек и то, что вы улыбаетесь."),
            new Words("Небо сегодня ясное. Посмотрим на звёзды?", "Ночь полна звёзд", "Одну звезду мы не нашли в атласе. Решили, что она ваша."),
            new Words("Лошади спрашивают, где их яблоки.", "Иго-го!", "Лошади передают привет и просят писать разборчиво: «яблоки, побольше»."),
            new Words("Экспедиция в море. Заглянем на борт?", "С борта экспедиции", "Писать в качку трудно, поэтому буквы пляшут. Зато горизонт ровный."),
            new Words("Чайник на плите. Заходите посмотреть, как мы живём.", "Двери открыты", "После вас в доме стало уютнее. Чашку не убрали, она теперь ваша."),
            new Words("Хотим сменить шторы. Поможете выбрать?", "Дом, милый дом", "Новые шторы так хороши, что солнце приходит на них посмотреть."),
            new Words("Тесто подошло, печь горячая. Испечём каравай?", "С пылу, с жару", "От каравая осталась одна крошка. Мы её бережём."),
            new Words("Струны настроены, соседи ждут музыку.", "Музыка на лужайке", "Весь вечер напевали вашу мелодию. Даже петух сбился на неё."),
            new Words("Куклы вышли на сцену. Занимайте лавку!", "Жили-были…", "Лиса из сказки просит передать: в следующий раз она победит."),
            new Words("Пять колец и один колышек. Сыграем?", "Точно в цель", "Мы до сих пор спорим, было ли последнее кольцо волшебным."),
            new Words("Стол накрыт, гости голодны. Похозяйничаете?", "Приятного аппетита!", "Гости разошлись только к закату. Пирог не пережил вечера."),
            new Words("Краски разведены. Покрасим платок?", "Все краски радуги", "Руки синие, нос зелёный, платок чудесный. Всё как надо."),
            new Words("Покупателей много, рук мало. Встанете за прилавок?", "Утро на рынке", "Весы считают, что вы на вес золота. Гирьки согласны."),
            new Words("Лодку пора нарядить. Есть мысли?", "Красавица у причала", "Ваша лодка так хороша, что чайки садятся только на неё."),
            new Words("Паруса на старт! Место на воде свободно.", "Полный вперёд!", "Мы почти догнали вас. Почти: оставалось всего три буя."),
            new Words("Ветер зовёт. Куда поплывём сегодня?", "Куда глаза глядят", "На карте стало меньше белых мест, зато рассказов стало больше."),
            new Words("На верфи стучат молотки. Поможете?", "Семь футов под килем", "Корабль скрипит по-новому: говорит, что запомнил ваши руки."),
            new Words("Стена сама себя не соберёт. Подержите доску?", "Построено вместе", "В той стене один гвоздь ваш. Мы никому не говорим который."),
            new Words("Кусты ломятся. Корзина уже у порога.", "Полная корзина", "Язык синий, корзина полная. Кажется, наоборот тоже бывало."),
            new Words("Ягоды собраны, таз начищен. Варим варенье?", "Сладкая пора", "Пенку съели сразу. Банку спрятали так, что сами не нашли."),
            new Words("Трава подсохла, грабли ждут.", "Привет с сенокоса!", "В стоге до сих пор кто-то шуршит. Надеемся, это ёж."),
            new Words("В каменоломне нашли странный камень. Расколем?", "Внутри чудо", "Снаружи серый, внутри целое небо. Люди, говорят, тоже такие."),
            new Words("Вечером над заливом будет светло. Приходите!", "Огни над заливом", "Последний залп загадали на вас. Он был самый громкий."),
            new Words("Пчёлы сегодня добрые. Попробуем мёд?", "Мёд этого лета", "Пчёлы пересчитали соты и сказали, что не в обиде."),
            new Words("Кошка пришла и легла на письмо. Погладите?", "Мур", "Здесь было длинное письмо, но на него легла кошка. Она передаёт привет."),
            new Words("Палку принесли. И ещё раз принесли. Выходите!", "Гав!", "Палка погрызена, хвост цел, все счастливы. Ждём вас снова."),
            new Words("Туман поднимается. Посветите кораблям?", "Свет на маяке", "Капитан говорит, ваш свет видно даже с закрытыми глазами."),
            new Words("Раз, два, три! Мы уже знаем, где спрячемся.", "Кто не спрятался?", "Одно место вы так и не нашли. Расскажем, когда вырастем."),
            new Words("Мольберт стоит, краски развели. Нарисуете что-нибудь?", "Всё в красках", "Повесили вашу картину у окна. Теперь непонятно, где окно, а где картина."),
            new Words("Песок тёплый, ведёрки собраны. Построим замок?", "Замок у моря", "В главной башне поселился краб. За жильё платит ракушками, мы не против."),
            new Words("Луг весь в цвету. Сплетём венок?", "Венок на память", "Венок висит над кроватью. Сны теперь пахнут лугом, и в них никто не спешит."),
            new Words("Вода гладкая, камешки плоские. Пойдём?", "Семь раз подряд!", "Один камешек ускакал за горизонт. Рыбы до сих пор обсуждают."),
        };
        static readonly Freetime.What[] YOUNG = { Freetime.What.Kite, Freetime.What.Seek, Freetime.What.Sand };      // here it is a child who asks

        public const int LATELY = 6; public const double LEAST = 12;      // so many days nobody asks to the same again; who leaves sooner was not there (seconds)
        public int Day = -1, What = -1, Who; public bool Done;             // today's: Who: a resident, or −1 − K: a child
        public readonly int[] First = new int[Freetime.ALL], Times = new int[Freetime.ALL], From = new int[Freetime.ALL];      // the day the card first came, counted from 1, 0: not yet; how often; from whom
        readonly List<int> lately = new List<int>();
        public int Cards { get { int n = 0; foreach (int d in First) if (d > 0) n++; return n; } }
        // those that have come, the oldest first
        public List<int> Album() { var all = new List<int>(); for (int k = 0; k < First.Length; k++) if (First[k] > 0) all.Add(k); all.Sort((a, b) => First[a] != First[b] ? First[a].CompareTo(First[b]) : a.CompareTo(b)); return all; }

        static int Mixed(int day, int w) { unchecked { uint h = (uint)(day * 73856093) ^ (uint)((w + 1) * 19349663); h ^= h >> 13; h *= 0x5bd1e995; h ^= h >> 15; return (int)(h & 0xffff); } }
        // a new day, or what somebody asked to cannot be begun just now (opens: the player opens the page); true: something has changed
        public bool Ask(int day, List<Freetime.Row> rows, int people, IReadOnlyList<int> kids, bool opens = false)
        {
            bool fresh = day != Day; if (!fresh && (Done || What >= 0 && !(opens && !rows.Exists(r => (int)r.What == What && r.Way == Freetime.Way.Go)))) return false; int can = 0; foreach (var r in rows) if (r.Way == Freetime.Way.Go) can++; int was = What; if (fresh) { Day = day; Done = false; What = -1; }
            if (can < Freetime.FEW || people <= 0) return fresh; int best = -1; long least = long.MaxValue; foreach (var r in rows)
            {
                if (r.Way != Freetime.Way.Go) continue; int w = (int)r.What; if (Array.IndexOf(YOUNG, r.What) >= 0 && (kids == null || kids.Count == 0)) continue; long n = Mixed(day, w) + ((long)Math.Min(Times[w], 1000) << 18) + (lately.Contains(w) || w == was ? 1L << 40 : 0); if (n < least) { least = n; best = w; }
            }
            if (best < 0 || best == What) return fresh; What = best; Who = Array.IndexOf(YOUNG, (Freetime.What)best) >= 0 ? -1 - kids[Mixed(day, 101) % kids.Count] : Mixed(day, 57) % people; return true;
        }
        // the player was there: the postcard comes
        public bool Finish() { if (What < 0 || Done) return false; Done = true; if (First[What] == 0) { First[What] = Day + 1; From[What] = Who; } Times[What]++; lately.Remove(What); lately.Add(What); while (lately.Count > LATELY) lately.RemoveAt(0); return true; }
        public static string Name(int who) => who >= 0 ? Folk.Name(who) : Doings.KidName(-1 - who);

        // the day a card came: for the postmark, and in words
        static DateTime Of(int first) => new DateTime(2020, 1, 1).AddDays(Math.Max(0, Math.Min(200000, first - 1)));
        static readonly string[] MONTHS = { "января", "февраля", "марта", "апреля", "мая", "июня", "июля", "августа", "сентября", "октября", "ноября", "декабря" };
        public static string Stamped(int first) { var d = Of(first); return d.Day.ToString("00", C) + "." + d.Month.ToString("00", C); } public static string Year(int first) => Of(first).Year.ToString(C); public static string Written(int first) { var d = Of(first); return d.Day + " " + MONTHS[d.Month - 1] + " " + d.Year; }

        static readonly CultureInfo C = CultureInfo.InvariantCulture;
        public string Saved { get { var all = new string[First.Length]; for (int k = 0; k < all.Length; k++) all[k] = First[k] == 0 ? "" : First[k].ToString(C) + "." + Times[k].ToString(C) + "." + From[k].ToString(C); return Day.ToString(C) + "." + What.ToString(C) + "." + Who.ToString(C) + "." + (Done ? "1" : "0") + "/" + string.Join(".", lately) + "/" + string.Join(",", all); } }
        public static Daycard Read(string s)
        {
            var d = new Daycard(); var q = (s ?? "").Split('/'); if (q.Length != 3) return d; var a = q[0].Split('.'); var n = new int[4]; if (a.Length != 4) return d; for (int k = 0; k < 4; k++) if (!int.TryParse(a[k], NumberStyles.AllowLeadingSign, C, out n[k])) return d;
            if (n[1] >= -1 && n[1] < Freetime.ALL) { d.Day = n[0]; d.What = n[1]; d.Who = n[2]; d.Done = n[3] == 1; } foreach (string t in q[1].Split('.')) if (int.TryParse(t, NumberStyles.None, C, out int w) && w < Freetime.ALL && d.lately.Count < LATELY) d.lately.Add(w);
            var all = q[2].Split(','); for (int k = 0; k < all.Length && k < Freetime.ALL; k++) { var p = all[k].Split('.'); if (p.Length == 3 && int.TryParse(p[0], NumberStyles.None, C, out int first) && int.TryParse(p[1], NumberStyles.None, C, out int times) && int.TryParse(p[2], NumberStyles.AllowLeadingSign, C, out int from) && first > 0) { d.First[k] = first; d.Times[k] = Math.Max(1, times); d.From[k] = from; } } return d;
        }
    }
}
