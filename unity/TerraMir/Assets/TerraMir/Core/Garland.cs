// Step U1289: a wreath of flowers that the player weaves for a neighbour (the scene: Core/Garlandlife, the flowers: Core/Garlandware, the look: Runtime/GarlandPanel). Eighteen places round a willow ring; the finger goes round it, and a flower
// of the chosen kind stays in each. There is no wrong wreath: what it is made of gives it its name, and ten names are to be collected. The neighbour wears it afterwards (Core/Wardrobe).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Garland
    {
        public const int PLACES = 18, KINDS = 9, LEAST = 9, BUNCH = 3, NAMED = 10;      // so many places, flowers to choose from, flowers that make a wreath, kinds at once in the hand, names
        public const int DAISY = 0, CORNFLOWER = 1, POPPY = 2, BUTTERCUP = 3, CLOVER = 4, BELL = 5, LAVENDER = 6, EARS = 7, LEAVES = 8;
        public static readonly string[] FLOWERS = { "Ромашка", "Василёк", "Мак", "Лютик", "Клевер", "Колокольчик", "Лаванда", "Колосья", "Листья" };

        // ---- the ten wreaths: what each is called, what it is like, how one comes to it, what its wearer says; SAMPLES: one of each
        public const int ROUND = 0, RAINBOW = 1, WHITE = 2, SKY = 3, GOLD = 4, SUNSET = 5, DUSK = 6, BREAD = 7, WOOD = 8, MEADOW = 9;
        public static readonly string[] NAMES = { "Хоровод", "Радуга", "Ромашковый венок", "Васильковое небо", "Солнечный венок", "Закатный венок", "Сиреневые сумерки", "Хлебный венок", "Лесной венок", "Луговой венок" };
        public static readonly string[] SAYS =
        {
            "Цветы стоят через один и держатся за руки, как на празднике.", "Семь цветов сразу. Дождя не было, а радуга получилась.", "Почти одни ромашки. Гадать на нём жалко, зато носить радостно.", "Синий, как полдень. Бабочки путают его с небом.", "Весь золотой. В пасмурный день заменяет солнце.",
            "Маки горят, как последние лучи над заливом.", "Пахнет тихим вечером и немножко сном.", "Колосья шуршат при каждом шаге. Кажется, где-то пекут каравай.", "Один зелёный шелест. Птицы принимают его за свой куст.", "Всего понемногу, как на настоящем лугу. Двух одинаковых не бывает.",
        };
        public static readonly string[] HINTS =
        {
            "Чередуйте цветы по всему кругу", "Вплетите семь разных цветов", "Почти одни ромашки", "Васильки и колокольчики", "Побольше лютиков", "Половина маков, остальное тёплое", "Лаванда, клевер и колокольчики", "Половина венка из колосьев", "Почти одни листья", "Соберите цветы, какие захочется",
        };
        static readonly string[] WORN =
        {
            "Цветы взялись за руки! Теперь и мне хочется в хоровод.", "Все цвета сразу! Дождя не было, а радуга у меня на голове.", "Теперь со мной гуляет целая поляна ромашек.", "Будто кусочек неба надели. И совсем не тяжёлое!", "Теперь солнце всегда при мне, даже вечером.",
            "В таком венке и закат провожать не страшно.", "Пахнет тихим вечером. Только бы не уснуть на ходу!", "Так и хочется испечь каравай. Пойду, пока не передумаю.", "Если на меня сядет птица, не пугайте её: она перепутала.", "Иду, а со мной идёт весь луг!",
        };
        public static readonly string[] SAMPLES = { "010101010101010101", "012345670123456701", "000000800000000080", "111511115111151111", "333083333308333330", "223242232232422322", "664665664566465664", "777177707771777077", "888888088888884888", "041508410350418053" };
        // what the neighbour would like, one for each flower; what they say when there was enough of it
        public static readonly string[] WISHES =
        {
            "Вот бы в нём были ромашки: с ними всегда солнечно.", "Мне нравятся васильки. Они цвета полудня.", "А маки можно? Пусть меня видно издалека!", "Лютики блестят, как намазанные маслом. Вплетёте?", "Клевер пахнет мёдом. Пчёлы, надеюсь, не обидятся.",
            "Колокольчики! Вдруг они зазвенят, когда я пойду.", "Лаванды бы немного: от неё и сны хорошие.", "Вплетите колоски, пожалуйста. К доброму хлебу.", "Побольше листьев! Люблю, когда пахнет лесом.",
        };
        static readonly string[] THANKS = { "Ромашки, как мне и мечталось!", "Мои васильки! Спасибо, что запомнили.", "Маки! Теперь меня не потеряют даже в тумане.", "Лютики сияют! Спасибо.", "Клевер! Уже слышу, как летят пчёлы.", "Колокольчики! Тише… Кажется, звенят.", "Лаванда! Сегодня буду спать как младенец.", "Колоски на месте! Хлеб удастся.", "Сколько листьев! Совсем как в роще." };
        public const int ENOUGH = 4;      // so many flowers of the wished kind make the neighbour happy
        public static IEnumerable<string> Words { get { foreach (var s in new[] { WORN, WISHES, THANKS }) foreach (string t in s) yield return t; } }

        // ---- the ring: what stands in each place, −1: nothing. 0 is at the top as one looks at it, then to the right
        public readonly int[] At = new int[PLACES]; public readonly List<int> Bunch = new List<int> { DAISY }; public bool Mixed, Clears; public int Wish = -1; int next;
        readonly List<List<(int place, int was)>> deeds = new List<List<(int, int)>>(); readonly HashSet<int> touched = new HashSet<int>(); int last = -1;
        public Garland() { for (int k = 0; k < PLACES; k++) At[k] = -1; }
        public int Count { get { int n = 0; foreach (int k in At) if (k >= 0) n++; return n; } }
        public int Of(int kind) { int n = 0; foreach (int k in At) if (k == kind) n++; return n; }
        public int Different { get { int n = 0; for (int k = 0; k < KINDS; k++) if (Of(k) > 0) n++; return n; } }
        public bool Enough => Count >= LEAST; public bool Undoes => deeds.Count > 0; public bool Pleased => Wish >= 0 && Of(Wish) >= ENOUGH;

        // ---- the hand: one kind, or up to three that take turns
        public void Choose(int kind)
        {
            if (kind < 0 || kind >= KINDS) return; if (Clears) { Clears = false; if (Mixed && Bunch.Contains(kind)) return; } if (!Mixed) { Bunch.Clear(); Bunch.Add(kind); next = 0; return; }
            if (Bunch.Contains(kind)) { if (Bunch.Count > 1) Bunch.Remove(kind); } else { if (Bunch.Count == BUNCH) Bunch.RemoveAt(0); Bunch.Add(kind); } next = 0;
        }
        public void Mix(bool on) { Mixed = on; Clears = false; next = 0; if (!on && Bunch.Count > 1) Bunch.RemoveRange(0, Bunch.Count - 1); }
        public int Next => Clears ? -1 : Bunch[next % Bunch.Count];

        // ---- the finger: Begin as it comes down, Draw for each place it is over (those it jumped over are filled too), then one step of Undo takes all of it back
        public void Begin() { touched.Clear(); last = -1; fresh = true; } bool fresh = true;
        public int Draw(int place, Action<int, int> set = null)      // set: place, what came there; how many changed
        {
            if (place < 0 || place >= PLACES || place == last) return 0; int n = 0; if (last < 0) n += Put(place, set); else { int way = (place - last + PLACES + PLACES / 2) % PLACES - PLACES / 2, s = Math.Sign(way); if (Math.Abs(way) > 4) n += Put(place, set); else for (int k = 1; k <= Math.Abs(way); k++) n += Put((last + s * k + PLACES) % PLACES, set); } last = place; return n;
        }
        int Put(int p, Action<int, int> set)
        {
            if (!touched.Add(p)) return 0; int to = Next; if (!Clears) next = (next + 1) % Bunch.Count; if (At[p] == to) return 0; if (fresh) { deeds.Add(new List<(int, int)>()); fresh = false; } deeds[deeds.Count - 1].Add((p, At[p])); At[p] = to; set?.Invoke(p, to); return 1;
        }
        public bool Undo(Action<int, int> set = null) { if (deeds.Count == 0) return false; var d = deeds[deeds.Count - 1]; deeds.RemoveAt(deeds.Count - 1); for (int k = d.Count - 1; k >= 0; k--) { At[d[k].place] = d[k].was; set?.Invoke(d[k].place, d[k].was); } next = 0; Begin(); return true; }

        // ---- what it is called
        public int Name
        {
            get
            {
                double n = Math.Max(1, Count); double Share(params int[] kinds) { int o = 0; foreach (int k in kinds) o += Of(k); return o / n; }
                if (Turns) return ROUND; if (Different >= 7) return RAINBOW; if (Share(DAISY) >= .78) return WHITE; if (Share(CORNFLOWER, BELL) >= .78) return SKY; if (Share(BUTTERCUP) >= .6) return GOLD; if (Share(POPPY) >= .5 && Share(POPPY, BUTTERCUP, CLOVER) >= .88) return SUNSET;
                if (Share(LAVENDER) >= .4 && Share(LAVENDER, CLOVER, BELL) >= .78) return DUSK; if (Share(EARS) >= .5) return BREAD; if (Share(LEAVES) >= .7) return WOOD; return MEADOW;
            }
        }
        // the same two, three or six flowers over and over, all the way round
        bool Turns { get { if (Count < PLACES || Different < 2) return false; foreach (int p in new[] { 2, 3, 6 }) { bool all = true; for (int k = 0; k < PLACES && all; k++) all = At[k] == At[(k + p) % PLACES]; if (all) return true; } return false; } }
        public string Worn() => Pleased ? THANKS[Wish] : WORN[Name];

        // ---- as it is kept with whoever wears it: a sign for each place
        public string Saved { get { var c = new char[PLACES]; for (int k = 0; k < PLACES; k++) c[k] = At[k] < 0 ? '-' : (char)('0' + At[k]); return new string(c); } }
        public static Garland From(string s)
        {
            if (s == null || s.Length != PLACES) return null; var g = new Garland(); for (int k = 0; k < PLACES; k++) { if (s[k] == '-') continue; int kind = s[k] - '0'; if (kind < 0 || kind >= KINDS) return null; g.At[k] = kind; } return g.Enough ? g : null;
        }
    }

    // what was woven so far: how often each of the ten (PlayerPrefs)
    public sealed class Garlandbook
    {
        public readonly int[] Times = new int[Garland.NAMED]; public int Woven { get { int n = 0; foreach (int k in Times) n += k; return n; } } public int Kinds { get { int n = 0; foreach (int k in Times) if (k > 0) n++; return n; } }
        public bool Add(int name) { if (name < 0 || name >= Times.Length) return false; Times[name] = Math.Min(9999, Times[name] + 1); return Times[name] == 1; }
        public string Saved => string.Join(",", Times);
        public static Garlandbook Read(string s) { var b = new Garlandbook(); var p = (s ?? "").Split(','); for (int k = 0; k < p.Length && k < b.Times.Length; k++) if (int.TryParse(p[k], out int n)) b.Times[k] = Math.Max(0, Math.Min(9999, n)); return b; }
    }
}
