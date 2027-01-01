// Step U1224: what the player asks of those who work in a room one looks into: the colour of the joiner's chairs, the pattern of the weaver's runners, what the bakers bake, the next number on the stage of the
// people's hall, what the lesson in the school is about. The choice is kept in the building (Building.Taste); 0: as they do it by themselves. Chairs and runners look the same in the houses that have no wish
// of their own (Core/Homestyle). A number on the stage is asked for once.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Orders
    {
        public sealed class List1 { public string Glyph, Asks, Title; public string[] Names, Now, Says; public int[] Colours; public bool Once, Shown; }      // Names: on the buttons, Now: after the title, Says: the answer; Colours: a disc for each choice but the first; Once: it is done and forgotten; Shown: the walls change with it
        static readonly List1 CHAIRS = new List1 { Glyph = "furn", Asks = "Заказать", Title = "Цвет стульев", Colours = Herds.STAINS, Names = new[] { "Разные", "", "", "", "" }, Now = new[] { "каждый раз другой", "морской", "медовый", "коралловый", "луговой" },
            Says = new[] { "Столяр снова красит каждый стул в свой цвет", "Заказ принят: новые стулья будут морского цвета, и в домах тоже", "Заказ принят: новые стулья будут медового цвета, и в домах тоже", "Заказ принят: новые стулья будут кораллового цвета, и в домах тоже", "Заказ принят: новые стулья будут лугового цвета, и в домах тоже" } };
        static readonly List1 RUNNERS = new List1 { Glyph = "cloth", Asks = "Заказать", Title = "Рисунок половиков", Colours = Array.ConvertAll(Herds.RUGS, r => r[0]), Names = new[] { "Разные", "", "", "", "" }, Now = new[] { "каждый раз другой", "«Морской»", "«Черепичный»", "«Луговой»", "«Лавандовый»" },
            Says = new[] { "Ткачиха снова выбирает рисунок сама", "Заказ принят: дальше ткут половики «Морской», такие же лягут в домах", "Заказ принят: дальше ткут половики «Черепичный», такие же лягут в домах", "Заказ принят: дальше ткут половики «Луговой», такие же лягут в домах", "Заказ принят: дальше ткут половики «Лавандовый», такие же лягут в домах" } };
        static readonly List1 BREAD = new List1 { Glyph = "bread", Asks = "Заказать", Title = "Что испечь", Names = new[] { "Разный хлеб", "Караваи", "Батоны", "Крендели" }, Now = new[] { "разный хлеб", "караваи", "батоны", "крендели" }, Says = new[] { "Пекари снова пекут понемногу всего", "Пекари лепят караваи", "Пекари лепят батоны", "Пекари крутят крендели и посыпают их солью" } };
        static readonly List1 STAGE = new List1 { Glyph = "music", Asks = "Заказать", Title = "Следующий номер", Once = true, Names = new[] { "По программе", "Песня о луне", "Пляска", "Песня о море" }, Now = new[] { "по программе", "песня о луне", "пляска у забора", "песня о море" }, Says = new[] { "Концерт идёт по программе", "Следующим номером споют песню о луне", "Следующим номером будет пляска", "Следующим номером споют песню о море" } };
        static readonly List1 LESSON = new List1 { Glyph = "board", Asks = "Тема урока", Title = "Урок", Shown = true, Names = new[] { "Буквы и счёт", "Небо", "Море", "Ноты" }, Now = new[] { "буквы и счёт", "звёзды и планеты", "кто живёт в море", "ноты и песни" }, Says = new[] { "Доску вытерли: снова буквы и примеры", "Доску вытерли: сегодня урок о звёздах и планетах", "Доску вытерли: сегодня урок о тех, кто живёт в море", "Доску вытерли: сегодня дети учат ноты" } };

        static readonly List1 IRON = new List1 { Glyph = "horseshoe", Asks = "Заказать", Title = "Что ковать", Names = new[] { "Разное", "Подковы", "Флюгеры", "Фонари" }, Now = new[] { "разное", "подковы", "флюгеры", "фонари" }, Says = new[] { "Кузнец снова куёт всё по очереди", "Заказ принят: дальше куют подковы на счастье", "Заказ принят: дальше куют флюгеры с петушком", "Заказ принят: дальше куют фонари" } };

        static readonly List1 TIMBER = new List1 { Glyph = "planks", Asks = "Заказать", Title = "Что пилить", Names = new[] { "Всё подряд", "Сосна", "Берёза", "Дуб" }, Now = new[] { "всё подряд", "сосна", "берёза", "дуб" }, Says = new[] { "На лесопилке снова пилят всё подряд", "Заказ принят: дальше пилят сосну", "Заказ принят: дальше пилят берёзу", "Заказ принят: дальше пилят дуб" } };      // step U1246

        public static List1 Iron => IRON;      // step U1227

        // null: nothing can be asked for in this room
        public static List1 Of(Rooms.Plan p) => p == null ? null : p.Carves ? CHAIRS : p.Weaves ? RUNNERS : p.Bakes ? BREAD : p.Plays ? STAGE : p.Class ? LESSON : p.Irons ? IRON : p.Boards ? TIMBER : null;
        public static int Get(int taste, List1 of) { int n = taste & 7; return of == null || n >= of.Names.Length ? 0 : n; }
        // how the joiner and the weaver make their things now, as a house keeps its own wishes; the first of each that has an order
        public static int Fashion(Construction town)
        {
            int all = 0; if (town != null) foreach (var b in town.List) if (b.Done && b.Taste > 0) { if (b.T == "carpenter" && Homestyle.Get(all, Homestyle.Part.Chairs) == 0) all = Homestyle.With(all, Homestyle.Part.Chairs, Get(b.Taste, CHAIRS)); if (b.T == "weaver" && Homestyle.Get(all, Homestyle.Part.Runner) == 0) all = Homestyle.With(all, Homestyle.Part.Runner, Get(b.Taste, RUNNERS)); } return all;
        }
        public static readonly string[] TOPICS = { "объясняет урок", "рассказывает о звёздах", "рассказывает о море", "учит петь по нотам" };
    }

    public sealed partial class HouseLife
    {
        public int Ordered { get; private set; }      // what they have been asked for, 0: nothing
        // before: it was asked for some time ago, so there is some of it here already
        public void Order(int n, bool before = false)
        {
            Ordered = n; if (n <= 0) return; int k = n - 1;
            if (Make != null) { if (Make.Coat <= 0) Make.Stain = k; if (before) for (int q = 0; q < 2; q++) Make.Chairs[q].Dye = k; }
            if (Web != null) { if (before) { Web.Dye = Web.SkeinDye = k; for (int q = 0; q < 3; q++) Web.Rugs[q].Dye = k; Web.Balls[0].Dye = k; } else if (Web.SkeinDye != k && Web.Held == null && Web.Renews <= 0) { Web.SkeinDye = k; Web.Skein = .02; Web.Renews = 2; } }
            if (Gang != null) { for (int q = 0; q < 3; q++) if (Gang.Deck[q] != k) { Gang.Deck[q] = k; if (!before) Gang.Fresh[q] = 0; } if (before) for (int q = 0; q < 2; q++) { Gang.Boards[q].Dye = k; Gang.Boards[q].Slot = k * Rooms.BINFUL + 2 + q; } }
            if (Iron != null) { if (Iron.Shape <= 0) Iron.Kind = k; if (before) for (int q = 0; q < 2; q++) Iron.Wares[q].Dye = k; }
            if (Bakes != null && before) foreach (var b in Bakes.Loaves) if (b.At == Lies.Rack && b.Slot % 3 < 2 || b.At == Lies.Board) b.Shape = k;
            if (Show != null && Show.Is == Scene.Making) Nextact();
        }
        // the next number; the players of the last one leave the stage, those of the next come. What was asked for is done once
        void Nextact() { bool asked = Ordered > 0; Show.Act = asked ? Ordered - 1 : (Show.Act + 1) % 3; Show.T = 0; if (asked) Ordered = 0; Cast(); foreach (var o in List.ToArray()) if (!o.Leaves && (Acts(o) || o == Band || o.At != null && o.At.Place.StartsWith("act") || rnd.NextDouble() < .4)) Choose(o); }
        // the dye of the ball that is taken for the next runner
        int Threaded(Woven ball, int by) { if (Ordered <= 0) return ball?.Dye ?? by; if (ball != null) ball.Dye = Ordered - 1; return Ordered - 1; }
    }

    public static partial class Herds
    {
        // the blackboard on a day when the lesson is not about letters and sums; p: a place on it, x from its left edge (-.43) to the right one, y from -.14 to .14
        static void Boardpicture(int topic, Func<double, double, double[]> p, Action<double[], double[][]> chalk, Action<double, double, string> line)
        {
            void Way(double[] c, params double[] at) { var way = new double[at.Length / 2][]; for (int k = 0; k < way.Length; k++) way[k] = p(at[2 * k], at[2 * k + 1]); chalk(c, way); }
            void Arc(double[] c, double x, double y, double rx, double ry, double from, double to, int n = 14) { var way = new double[n + 1][]; for (int k = 0; k <= n; k++) { double a = from + (to - from) * k / n; way[k] = p(x + rx * Math.Cos(a), y + ry * Math.Sin(a)); } chalk(c, way); }
            void Star(double[] c, double x, double y, double r) { var way = new double[6][]; for (int k = 0; k < 6; k++) { double a = Math.PI / 2 + k * 4 * Math.PI / 5; way[k] = p(x + r * Math.Cos(a), y + r * Math.Sin(a)); } chalk(c, way); }
            double[] blue = Lit(LAGOON, 2.2), green = C(.420, .720, .300); const double TURN = 2 * Math.PI; if (topic == 1)
            {
                line(-.400, .070, "НЕБО"); Arc(ROOMOCHRE, -.330, -.040, .056, .056, 1.0, 5.28); Arc(ROOMOCHRE, -.302, -.040, .046, .046, 1.35, 4.93);      // the moon
                double[] bear = { -.190, .000, -.128, .022, -.076, .010, -.022, -.022, -.012, -.082, .066, -.088, .078, -.026 }; Way(CHALKED, bear); Way(CHALKED, bear[6], bear[7], bear[12], bear[13]); for (int k = 0; k < 7; k++) Star(ROOMOCHRE, bear[2 * k], bear[2 * k + 1], .017);
                Arc(ROOMROSE, .230, .030, .046, .046, 0, TURN, 18); Arc(CHALKED, .230, .030, .092, .022, Math.PI - 1.0, TURN + 1.0, 20); foreach (var (x, y) in new[] { (.020, .096), (.140, .100), (.360, .090), (.390, -.050), (.150, -.090), (-.105, .100) }) { Way(CHALKED, x - .009, y, x + .009, y); Way(CHALKED, x, y - .009, x, y + .009); } Arc(blue, .310, -.090, .021, .021, 0, TURN, 12);
            }
            else if (topic == 2)
            {
                line(-.400, .070, "МОРЕ"); for (int r = 0; r < 2; r++) { var wave = new double[41][]; for (int k = 0; k <= 40; k++) wave[k] = p(-.400 + .020 * k, -.098 - .022 * r + .006 * Math.Sin(k * 1.35 + r * 2)); chalk(blue, wave); }
                // a whale with its fountain
                Way(CHALKED, -.195, -.060, -.190, -.015, -.155, .018, -.095, .026, -.035, .010, .010, -.022, .040, -.020, .065, .012, .073, -.016, .099, -.022, .065, -.044, .025, -.062, -.045, -.074, -.135, -.074, -.195, -.060); Arc(CHALKED, -.157, -.018, .006, .006, 0, TURN, 7); Arc(blue, -.141, .040, .022, .036, 0, 2.2, 7); Arc(blue, -.097, .040, .022, .036, Math.PI, Math.PI - 2.2, 7);
                foreach (var (x, y, c) in new[] { (.130, .070, ROOMOCHRE), (.170, -.010, ROOMROSE) }) { Arc(c, x, y, .034, .018, .45, TURN - .45, 12); Way(c, x + .030, y + .008, x + .056, y + .020, x + .056, y - .020, x + .030, y - .008); Way(CHALKED, x - .020, y + .004, x - .017, y + .004); }
                Arc(ROOMROSE, .310, .092, .012, .012, 0, TURN, 9); Way(CHALKED, .310, .080, .310, -.056); Way(CHALKED, .284, .056, .336, .056); Arc(CHALKED, .310, -.008, .048, .048, Math.PI + .25, TURN - .25, 9); Way(green, .392, -.080, .380, -.040, .396, .000, .382, .040);
            }
            else
            {
                line(-.400, .070, "НОТЫ"); for (int k = 0; k < 5; k++) Way(CHALKED, -.400, -.078 + .026 * k, .400, -.078 + .026 * k);
                Way(ROOMOCHRE, -.352, -.026, -.340, -.044, -.360, -.056, -.380, -.036, -.366, -.002, -.340, .030, -.346, .056, -.358, .036, -.350, -.060, -.348, -.098, -.364, -.104);      // the clef
                int n = 0; foreach (var (x, step) in new[] { (-.250, 2), (-.170, 4), (-.090, 6), (-.010, 4), (.070, 3), (.110, 5), (.200, 2), (.310, 6) }) { double y = -.078 + .013 * step; var c = n % 3 == 0 ? ROOMROSE : n % 3 == 1 ? CHALKED : blue; Arc(c, x, y, .012, .009, 0, TURN, 9); Arc(c, x, y, .006, .004, 0, TURN, 6); Way(c, x + .012, y, x + .012, y + .062); if (n is 1 or 6) Way(c, x + .012, y + .062, x + .030, y + .042, x + .026, y + .026); n++; } Way(blue, .082, .023, .122, .049);
            }
        }
        // one rope of dough, crossed twice, lying on the board; salt on it once it is baked
        static void Knotbread(Sculpt m, double[] c, double[] pale, double up, bool salt)
        {
            double[] At(double w) { double t = w * 8 - 4, a = Math.Abs(t); return C((3.3 - .4 * t * t) * Math.Sin(t) / 2.62 * .0345, (.0074 + (a < 2.4 ? 0 : (t > 0 ? .0062 : .0034) + (a > 3.6 ? .0016 : 0))) * up, -((2.5 - .3 * t * t) * Math.Cos(t) - .95) / 1.62 * .0320); }
            const int N = 44; var way = new List<double[]>(); var wide = new double[N + 1]; for (int k = 0; k <= N; k++) { way.Add(At((double)k / N)); wide[k] = (.0040 + .0036 * Math.Sin(Math.PI * k / N)) * (.9 + .1 * up); } m.Stick(way, wide, c, t => 1.05, 9);
            if (salt) for (int k = 0; k < 18; k++) { var q = At(.10 + .80 * k / 17); double r = .0040 + .0036 * Math.Sin(Math.PI * (.10 + .80 * k / 17)); Dab(m, C(q[0] + .0022 * Math.Sin(k * 2.4), q[1] + r * .99, q[2] + .0022 * Math.Cos(k * 2.4)), C(0, 1, 0), .0012, pale); }
        }
    }
}
