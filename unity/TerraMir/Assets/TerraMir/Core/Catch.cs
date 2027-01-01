// Step U1232: what can be caught from the boat (Core/Angling) and what has been: the kinds of fish with where they live, when they bite and how long they grow, and the log of the largest of each. A fish is let go again;
// nothing is paid for it.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace TerraMir.Core
{
    public sealed class Catch
    {
        public sealed class Kind
        {
            public string Name, Says; public int Least, Most; public double Shore, Deep, Dusk = 1, Warm = 1, Snout, Patience = 1.8; public int Land;      // from so long to so long, cm; how often near the shore and out at sea; so many times as often in the evening and near the warm lands; how far its snout is from the middle of its model; so long it holds the bait; Land: it lives by this land only (Voyage.LANDS; step U1262), 0: everywhere
        }
        public static readonly Kind[] KINDS =
        {
            new Kind { Name = "Кефаль", Least = 18, Most = 58, Shore = 1.3, Deep = .3, Snout = .1025, Says = "Кефаль гуляет стайками у самого берега и любит выпрыгивать из воды." },
            new Kind { Name = "Ставрида", Least = 12, Most = 34, Shore = .8, Deep = 1.2, Snout = .0975, Says = "Вдоль бока у ставриды ряд колючих щитков, похожий на молнию на куртке." },
            new Kind { Name = "Скумбрия", Least = 18, Most = 42, Shore = .4, Deep = 1.4, Snout = .1075, Patience = 1.5, Says = "Скумбрия плавает всю жизнь без остановки: замрёт и начнёт тонуть." },
            new Kind { Name = "Барабулька", Least = 10, Most = 28, Shore = 1.2, Deep = .2, Snout = .0850, Says = "Усиками барабулька ищет еду в песке, а рыбки поменьше ходят за ней следом." },
            new Kind { Name = "Морской карась", Least = 12, Most = 36, Shore = 1.1, Deep = .5, Snout = .0825, Says = "Серебряный, с чёрным колечком у хвоста. Держится возле камней." },
            new Kind { Name = "Зеленушка", Least = 10, Most = 26, Shore = 1.2, Deep = .2, Snout = .0920, Says = "Гнездо из водорослей зеленушка строит сама, а сторожит его папа." },
            new Kind { Name = "Морской окунь", Least = 15, Most = 46, Shore = .3, Deep = 1.1, Snout = .0850, Says = "Огромные глаза помогают морскому окуню видеть в темноте на глубине." },
            new Kind { Name = "Камбала", Least = 20, Most = 54, Shore = .9, Deep = .5, Snout = .0900, Patience = 2.1, Says = "Камбала лежит на боку, поэтому оба глаза у неё сверху." },
            new Kind { Name = "Сарган", Least = 30, Most = 76, Shore = .5, Deep = 1, Snout = .1590, Patience = 1.5, Says = "Косточки у саргана зелёные. Честное слово!" },
            new Kind { Name = "Горбыль", Least = 20, Most = 62, Shore = .6, Deep = .6, Dusk = 4, Snout = .0950, Says = "По вечерам горбыль ворчит и барабанит, его слышно даже над водой." },
            new Kind { Name = "Морской петух", Least = 15, Most = 44, Shore = .5, Deep = .8, Snout = .0950, Says = "По дну морской петух ходит на плавниках, будто на пальчиках." },
            new Kind { Name = "Пеламида", Least = 35, Most = 76, Shore = .1, Deep = .9, Snout = .1175, Patience = 1.4, Says = "Пеламида самая быстрая в проливе. Как только удочка выдержала!" },
            new Kind { Name = "Корифена", Least = 50, Most = 120, Shore = .1, Deep = .4, Warm = 4, Snout = .1250, Patience = 1.4, Says = "Её зовут золотой макрелью. Цвета у неё меняются прямо на глазах." },
            new Kind { Name = "Старый башмак", Least = 42, Most = 42, Shore = .22, Deep = .22, Patience = 3, Says = "Размер сорок второй. Второй такой же, наверное, тоже где-то плавает." },
            new Kind { Name = "Дорада", Land = 1, Least = 20, Most = 60, Snout = .0925, Says = "Между глаз у дорады золотая полоска, словно корона." },
            new Kind { Name = "Треска", Land = 2, Least = 30, Most = 90, Snout = .1125, Patience = 2.1, Says = "Усиком на подбородке треска пробует еду на вкус, прежде чем съесть." },
            new Kind { Name = "Лосось", Land = 3, Least = 40, Most = 100, Snout = .1275, Patience = 1.5, Says = "Родную речку лосось находит по запаху, даже через всё море." },
            new Kind { Name = "Зубатка", Land = 4, Least = 50, Most = 120, Snout = .1350, Patience = 2.1, Says = "Зубы у зубатки страшные, а грызёт она ими только ракушки." },
            new Kind { Name = "Красный люциан", Land = 5, Least = 25, Most = 80, Snout = .1000, Says = "Маленькие люцианы прячутся в корнях деревьев, которые растут прямо в воде." },
            new Kind { Name = "Пинагор", Land = 6, Least = 20, Most = 50, Snout = .0825, Patience = 2.2, Says = "На брюшке у пинагора присоска: прилип к камню, и волны ему не страшны." },
            new Kind { Name = "Рыба-попугай", Land = 7, Least = 25, Most = 70, Snout = .1025, Says = "Рыба-попугай грызёт кораллы клювом, и получается белый песок." },
            new Kind { Name = "Рыба-бабочка", Land = 8, Least = 10, Most = 22, Snout = .0910, Patience = 1.5, Says = "Пятно у хвоста похоже на глаз. Сразу и не поймёшь, где у неё голова!" },
        };
        public const int BOOT = 13; const int SHOAL = 1, BLUE = 4;      // so near the shore it is shallow, so far from it deep: cells

        public readonly int[] Best = new int[KINDS.Length], Times = new int[KINDS.Length]; public int Last { get; private set; } = -1;
        // the fish only: the boot is not counted
        public int Met { get { int n = 0; for (int k = 0; k < KINDS.Length; k++) if (k != BOOT && Times[k] > 0) n++; return n; } }
        public static int Of => KINDS.Length - 1;
        // which one lives by this land only; −1: none
        public static int Native(int land) => Array.FindIndex(KINDS, q => q.Land == land && land > 0);

        // who bites: near: how many cells it is to the shore; eve: 0 by day … 1 in the evening; warm: 0 … 1 near the lands of the south; roll: 0 … 1; lives: how many of its own fish there are by a land, null: no land is near
        public int Who(int near, double eve, double warm, double roll, Func<int, double> lives = null)
        {
            var w = new double[KINDS.Length]; double all = 0; double deep = Math.Max(0, Math.Min(1, (near - SHOAL) / (double)(BLUE - SHOAL))); for (int k = 0; k < w.Length; k++) { var q = KINDS[k]; if (q.Land > 0) { w[k] = lives == null ? 0 : lives(q.Land) * (Times[k] == 0 ? 2.6 : k == Last ? .4 : 1); all += w[k]; continue; } w[k] = (q.Shore + (q.Deep - q.Shore) * deep) * (1 + (q.Dusk - 1) * eve) * (1 + (q.Warm - 1) * warm); if (k == BOOT) { if (Met < 2 || Times[k] > 0 && Times[k] * 12 > Met + Sum()) w[k] = 0; } else if (Times[k] == 0) w[k] *= 1.8; if (k == Last) w[k] *= .3; all += w[k]; }
            double at = roll * all; for (int k = 0; k < w.Length; k++) if ((at -= w[k]) < 0) return k; return 0;
        }
        int Sum() { int n = 0; foreach (int k in Times) n += k; return n; }
        // most are of middling length; a very long one is rare
        public static int Long(int k, double roll) { var q = KINDS[k]; return q.Least + (int)Math.Round((q.Most - q.Least) * (.12 + .88 * Math.Pow(Math.Max(0, Math.Min(1, roll)), 1.9))); }
        // how large the model of one so long is drawn
        public static double Size(int k, int cm) { var q = KINDS[k]; return q.Most == q.Least ? 1 : .84 + .40 * (cm - q.Least) / (q.Most - q.Least); }

        // writes it down; fresh: the first of its kind; was: how long the longest had been until now
        public void Note(int k, int cm, out bool fresh, out int was) { fresh = Times[k] == 0; was = Best[k]; Times[k]++; Best[k] = Math.Max(was, cm); Last = k; }
        public static string Words(int k, int cm, bool fresh, int was) => k == BOOT ? KINDS[k].Says : fresh || cm <= was ? KINDS[k].Says : "Такой большой ещё не было! Прежняя была " + was + " см.";
        public static string Title(int k, int cm) => k == BOOT ? KINDS[k].Name : KINDS[k].Name + ", " + cm + " см";

        public string Saved { get { var s = new StringBuilder(); for (int k = 0; k < Best.Length; k++) if (Times[k] > 0) s.Append(s.Length > 0 ? "," : "").Append(k).Append(':').Append(Best[k]).Append(':').Append(Times[k]); return s.ToString(); } }
        public static Catch Read(string s)
        {
            var o = new Catch(); foreach (string part in (s ?? "").Split(',')) { var q = part.Split(':'); if (q.Length == 3 && int.TryParse(q[0], NumberStyles.None, CultureInfo.InvariantCulture, out int k) && int.TryParse(q[1], NumberStyles.None, CultureInfo.InvariantCulture, out int best) && int.TryParse(q[2], NumberStyles.None, CultureInfo.InvariantCulture, out int n) && k < KINDS.Length && n > 0) { o.Best[k] = Math.Max(KINDS[k].Least, Math.Min(KINDS[k].Most, best)); o.Times[k] = n; } } return o;
        }
    }
}
