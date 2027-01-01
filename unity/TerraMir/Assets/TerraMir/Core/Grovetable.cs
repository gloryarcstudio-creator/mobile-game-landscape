// Step U1251: the festive grove as those who eat there see it (Core/Grovelife): two laid tables under the awning, six things on them, benches round them and high stools for the children in front. Where everybody sits, where their
// plates are, how one gets there; what the guests wish for, in riddles; what the phone remembers. In the building's frame: x to the right, z to the front, from its middle, as it is drawn (Core/Festivities.Rise is in it).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Grovetable
    {
        public const string KIND = "feastgrove"; public const double DECK = .080, CLOTH = .351, PLATE = .357, SITS = .135, KIDSIT = .200, BENCH = SITS + .020, HIGHCHAIR = KIDSIT + .012;      // the boards, the tables, what lies on a plate; how high over the boards one sits, and how high the bench and the children's stools are
        // who sits where: four behind the tables, two at the left and two at the right, four children in front; their plates (those at the sides lie there anyway)
        public const int ADULTS = 8, KIDS = 4, SEATS = ADULTS + KIDS; public static readonly double[][] SEAT = { new[] { -.190, -.285 }, new[] { .190, -.285 }, new[] { -.612, -.055 }, new[] { .612, -.030 }, new[] { -.395, -.285 }, new[] { .395, -.285 }, new[] { -.612, .165 }, new[] { .612, .155 }, new[] { -.200, .560 }, new[] { .200, .560 }, new[] { -.405, .560 }, new[] { .405, .560 } };
        public static readonly double[][] PLATES = { new[] { -.150, -.109 }, new[] { .150, -.109 }, new[] { -.448, -.055 }, new[] { .448, -.005 }, new[] { -.385, -.115 }, new[] { .385, -.115 }, new[] { -.448, .177 }, new[] { .448, .127 }, new[] { -.200, .406 }, new[] { .200, .406 }, new[] { -.405, .404 }, new[] { .405, .404 } };
        public static bool Own(int seat) => seat is not (2 or 3 or 6 or 7); public static readonly double[] HOST = { 0, -.400 };
        public static double Facing(int seat) => seat < 0 || seat is 0 or 1 or 4 or 5 ? 0 : seat >= ADULTS ? Math.PI : SEAT[seat][0] < 0 ? Math.PI / 2 : -Math.PI / 2;
        // the benches: two behind, two at the sides; x, z, how they are turned, how long against the model
        public static readonly double[][] BENCHES = { new[] { -.290, -.290, 0, .86 }, new[] { .290, -.290, 0, .86 }, new[] { -.616, .050, Math.PI / 2, 1 }, new[] { .616, .050, Math.PI / 2, 1 } }; public const double BENCHL = .232, BENCHD = .050;      // half as long and as deep as a bench is

        // ---- the ways. Gates: from the front, from the left, from the right, from behind. Round the tables it goes along the edge of the boards; between them nobody gets through
        public static readonly double[][] GATES = { new[] { .0, 1.120 }, new[] { -1.120, .050 }, new[] { 1.120, .050 }, new[] { .0, -1.120 } };
        const int G = 4, N0 = 8, SIDE = 15, S0 = N0 + 2 * SIDE; static readonly double[][] P; static readonly List<int[]> JOINED = new List<int[]>();
        static Grovetable()
        {
            var L = new List<double[]>(GATES) { new[] { .0, .800 }, new[] { .0, .690 }, new[] { .0, -.800 }, new[] { .0, -.480 } }; void Join(int a, int b) => JOINED.Add(new[] { a, b }); foreach (int s in new[] { -1, 1 })
            {
                int o = L.Count; foreach (var p in new[] { new[] { .200, .690 }, new[] { .405, .690 }, new[] { .502, .600 }, new[] { .537, .502 }, new[] { .612, .415 }, new[] { .745, .408 }, new[] { .758, .165 }, new[] { .758, .050 }, new[] { .758, -.050 }, new[] { .758, -.250 }, new[] { .628, -.285 }, new[] { .548, -.385 }, new[] { .395, -.412 }, new[] { .190, -.412 }, new[] { .060, -.450 } }) L.Add(new[] { s * p[0], p[1] });
                Join(5, o); for (int k = 1; k < SIDE; k++) Join(o + k - 1, o + k); Join(o + SIDE - 1, 7); Join(s < 0 ? 1 : 2, o + 7);
            }
            Join(0, 4); Join(4, 5); Join(3, 6); Join(6, 7); L.Add(HOST); L.AddRange(SEAT); P = L.ToArray(); Join(7, S0);
            for (int k = 0; k < SEATS; k++) { int o = N0 + (SEAT[k][0] < 0 ? 0 : SIDE); Join(S0 + 1 + k, o + (k < 2 ? 13 : k is 4 or 5 ? 12 : k is 2 or 3 ? 8 : k < ADULTS ? 6 : k < 10 ? 0 : 1)); }
        }
        // the shortest way from a gate to where one sits down (−1: where the host stands) without the last step, and how long it is
        public static double[][] Way(int gate, int seat, out double far)
        {
            int n = P.Length, to = S0 + 1 + seat; var d = new double[n]; var from = new int[n]; var done = new bool[n]; for (int k = 0; k < n; k++) { d[k] = 1e9; from[k] = -1; } d[gate] = 0; for (; ; )
            {
                int at = -1; for (int k = 0; k < n; k++) if (!done[k] && d[k] < 1e9 && (at < 0 || d[k] < d[at])) at = k; if (at < 0 || at == to) break; done[at] = true; if (at < G && at != gate || at >= S0) continue;      // not down and up again, not over a bench
                foreach (var j in JOINED) { if (j[0] != at && j[1] != at) continue; int q = j[0] == at ? j[1] : j[0]; double l = d[at] + Hyp(P[at][0] - P[q][0], P[at][1] - P[q][1]); if (l < d[q]) { d[q] = l; from[q] = at; } }
            }
            far = d[to]; var L = new List<double[]>(); for (int k = seat < 0 ? to : from[to]; k >= 0; k = from[k]) L.Insert(0, P[k]); return L.ToArray();
        }
        public static double Hyp(double a, double b) => Math.Sqrt(a * a + b * b);
        static double Soft(double a, double b, double v) { double k = Math.Max(0, Math.Min(1, (v - a) / (b - a))); return k * k * (3 - 2 * k); }
        public static double Lift(double u, double v) => DECK * (1 - Soft(.84, 1.0, Math.Max(Math.Abs(u), Math.Abs(v))));
    }

    // what stands on the tables and how the guests ask for it
    public static class Grovefare
    {
        public const int PIE = 0, KVASS = 1, FRUIT = 2, BUN = 3, SOUP = 4, MEAD = 5, ALL = 6; public static bool Drink(int kind) => kind is KVASS or MEAD;      // MEAD: сбитень, hot water with honey and herbs
        public static readonly string[] NAMES = { "Пирог", "Квас", "Фрукты", "Булочки", "Похлёбка", "Сбитень" }, GIVES = { "кусок пирога", "кружку кваса", "яблоко", "булочку", "миску похлёбки", "кружку сбитня" };
        // where it stands, how high it is there
        public static readonly double[][] DISH = { new[] { -.300, .385, -.030 }, new[] { -.300, .440, .150 }, new[] { -.300, .430, .330 }, new[] { .300, .405, -.030 }, new[] { .300, .415, .150 }, new[] { .300, .440, .330 } };
        // the wishes; the last one of each says it so that nobody can mistake it
        public static readonly string[][] WISHES =
        {
            new[] { "Сладкого, с ягодами и решёткой сверху", "Того, что режут треугольниками", "Чего-нибудь печёного, а внутри красного", "Того, от чего варенье остаётся на щеках", "Чего-нибудь с ягодами, но не из корзины", "Кусочек ягодного пирога" },
            new[] { "Холодного и чуть кислого, жажда замучила", "Напитка из ржаного хлеба", "Тёмного и с пузырьками", "Чего-нибудь из глиняного кувшина", "Попить прохладного после работы", "Кружку кваса" },
            new[] { "Чего-нибудь прямо с ветки", "Того, что росло в саду и не видело печи", "Свежего и сочного, чтобы хрустело", "Лёгкого: впереди ещё танцы", "Сладкого, но без муки", "Яблоко из корзины" },
            new[] { "Мягкого и круглого, ещё тёплого из печи", "Мучного, но без начинки", "Румяного, с крестиком на макушке", "Того, что можно взять в карман на дорогу", "Хлебного, и чтобы корочка хрустела", "Булочку" },
            new[] { "Горячего, и ложку к нему", "Наваристого, с грибами", "Того, что едят первым", "Сытного, из самой большой посуды на столе", "Горячего и густого, чтобы ложка стояла", "Миску похлёбки" },
            new[] { "Горячего, но без ложки", "Питья с мёдом", "Сладкого и душистого, чтобы шёл пар над кружкой", "Чего-нибудь из синего кувшина", "Горло согреть: медового", "Кружку сбитня" }
        };
        public static readonly string[] TOASTS = { "За добрых соседей!", "За тех, кто сейчас в пути под парусом!", "За хлеб на столе и друзей рядом!", "За остров, который стал домом!", "За тех, кто строил, сажал и чинил!", "За тех, кто приплывёт завтра!", "За детей и за долгие тёплые дни!" };
    }

    // what the phone remembers: the most wishes in a row guessed at once, how many guests were served, how many dinners there were
    public sealed class Hostbook
    {
        public int Best, Fed, Dinners, Row; public string Saved => Best + "," + Fed + "," + Dinners + "," + Row;
        public static Hostbook From(string s) { var b = new Hostbook(); var p = (s ?? "").Split(','); int N(int k) => k < p.Length && int.TryParse(p[k], out int v) ? Math.Max(0, v) : 0; b.Best = N(0); b.Fed = N(1); b.Dinners = N(2); b.Row = Math.Min(N(3), b.Best); return b; }
        // a guest has what they asked for; true: a longer row than ever
        public bool Served(bool atonce) { Fed++; Row = atonce ? Row + 1 : 0; if (Row <= Best) return false; Best = Row; return true; }
    }
}
