// Step U896: the presents of the neighbouring islands (Core/Neighbours), four from each: what the fishers of the Quiet Harbour, the shepherds of the High Meadow and the glassblowers of the Glass Cape
// make. There is one of each, like the statues: it costs nothing, lies in the store until it is put down and goes back there when it is taken away. The models are made here.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Souvenir { public string Key, Name, Says; public int From, At, T; }      // From: whose present; At: after so many letters

    public static class Souvenirs
    {
        public const string SHELF = "Подарки соседей"; public const int FIRST = Statues.FIRST + 10;
        public static readonly int[] STEPS = { 1, 3, 6, 10 };
        public static readonly Souvenir[] LIST =
        {
            new Souvenir { Key = "ks_anchor", From = 0, Name = "Старый якорь", Says = "Держал шхуну в три шторма. Теперь отдыхает на камнях." },
            new Souvenir { Key = "ks_helm", From = 0, Name = "Штурвал", Says = "Крутите куда угодно: дома вы уже на месте." },
            new Souvenir { Key = "ks_flowerboat", From = 0, Name = "Лодка с цветами", Says = "В море больше не ходит, зато цветёт до самых бортов." },
            new Souvenir { Key = "ks_beacon", From = 0, Name = "Маячок", Says = "Точная копия маяка Тихой Гавани. Вечером он светит." },
            new Souvenir { Key = "ks_cairn", From = 1, Name = "Каменный тур", Says = "Каждый путник кладёт по камню, и никто не сбивается с тропы." },
            new Souvenir { Key = "ks_horn", From = 1, Name = "Горный рог", Says = "Его слышно за три долины. Коровы узнают мотив." },
            new Souvenir { Key = "ks_yurt", From = 1, Name = "Войлочный шатёр", Says = "Тёплый в холод, прохладный в жару, пахнет травами." },
            new Souvenir { Key = "ks_gate", From = 1, Name = "Ворота перевала", Says = "Кто пройдёт под синим камнем, вернётся с добром." },
            new Souvenir { Key = "ks_globes", From = 2, Name = "Стеклянные шары", Says = "В каждом вся долина, только вверх ногами." },
            new Souvenir { Key = "ks_lamp", From = 2, Name = "Цветной фонарь", Says = "Вечером цветные стёкла в нём загораются тёплым огнём." },
            new Souvenir { Key = "ks_catcher", From = 2, Name = "Ловец солнца", Says = "Ловит луч утром и отпускает на закате." },
            new Souvenir { Key = "ks_pavilion", From = 2, Name = "Витражная беседка", Says = "Лучшая работа Стеклянного Мыса: внутри всегда лето." },
        };
        static Souvenirs() { for (int k = 0; k < LIST.Length; k++) { LIST[k].T = FIRST + k; LIST[k].At = STEPS[k % STEPS.Length]; } }

        public static int Of(string key) { for (int k = 0; k < LIST.Length; k++) if (LIST[k].Key == key) return k; return -1; }
        public static bool Is(int t) => t >= FIRST && t < FIRST + LIST.Length;
        // the next present of that neighbour after so many letters, −1: all are given
        public static int Next(int from, int letters) { for (int k = 0; k < LIST.Length; k++) if (LIST[k].From == from && letters < LIST[k].At) return k; return -1; }
        public static void Join(Decor decor) { foreach (var s in LIST) { var d = new DecorKind { k = s.Key, name = s.Name, desc = s.Says, t = s.T, rare = true }; decor.Kinds[d.k] = d; decor.ByT[d.t] = d; } }

        // what the letters have earned and is neither in the store nor in the valley; returns those that came
        public static List<int> Give(Decor decor, LandShape land, int[] letters)
        {
            List<int> came = null; if (!decor.Kinds.ContainsKey(LIST[0].Key)) return came; bool any = false; foreach (int n in letters) any |= n >= STEPS[0]; if (!any) return came;
            var stands = new bool[LIST.Length]; for (int c = 0; c < land.N; c++) if (Is(land.Obj[c])) stands[land.Obj[c] - FIRST] = true;
            for (int k = 0; k < LIST.Length; k++) if (letters[LIST[k].From] >= LIST[k].At && !stands[k] && decor.Rare(LIST[k].Key) == 0) { decor.RareN[LIST[k].Key] = 1; (came ??= new List<int>()).Add(k); }
            return came;
        }

        // ---- the models. They look along +z, as the statues do

        static double[] C(params double[] c) => c;
        static double[] Mul(double[] c, double f) => C(c[0] * f, c[1] * f, c[2] * f);
        static double[] Mix(double[] a, double[] b, double t) => C(a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t);
        static readonly double[] OAK = { .42, .215, .085 }, PALE = { .66, .43, .20 }, DARK = { .17, .080, .035 }, IRON = { .060, .070, .080 }, ROPE = { .62, .47, .25 }, STONE = { .43, .41, .37 }, SLATE = { .235, .245, .265 }, MOSS = { .16, .30, .055 },
            LIME = { .80, .77, .68 }, RED = { .60, .085, .045 }, TEAL = { .022, .29, .31 }, GOLDEN = { .85, .50, .08 }, FELT = { .74, .66, .51 }, BRASS = { .66, .41, .10 }, SOIL = { .10, .055, .030 }, GLOW = { 1, .80, .40 };
        static readonly double[][] GLASS = { new[] { .02, .42, .52 }, new[] { .92, .50, .04 }, new[] { .66, .05, .09 }, new[] { .10, .47, .13 }, new[] { .36, .11, .50 }, new[] { .90, .78, .16 } };

        // a turned shape: (radius, height) from below to above, each ring with its colour; bend moves its corners afterwards
        static void Turned(Sculpt m, double[][] line, Func<int, double[]> col, int sides = 18, double x = 0, double z = 0, Func<double[], double[]> bend = null, bool sharp = false)
        {
            void Ring(double r, double y, double[] c) { for (int k = 0; k < sides; k++) { double w = 2 * Math.PI * (k + .5) / sides; var p = C(Math.Cos(w) * r, y, Math.Sin(w) * r); if (bend != null) p = bend(p); m.Corner(C(p[0] + x, p[1], p[2] + z), C(Math.Cos(w), .2, Math.Sin(w)), c); } }
            void Band(int from) { for (int k = 0; k < sides; k++) { int a = from + k, b = from + (k + 1) % sides; m.Face(a, b, a + sides); m.Face(b, b + sides, a + sides); } }
            if (!sharp) { int from = m.Count, first = m.Tri.Count; for (int u = 0; u < line.Length; u++) Ring(line[u][0], line[u][1], col(u)); for (int u = 0; u + 1 < line.Length; u++) Band(from + u * sides); m.Light(from, first); return; }
            for (int u = 0; u + 1 < line.Length; u++) { int from = m.Count, first = m.Tri.Count; Ring(line[u][0], line[u][1], col(u)); Ring(line[u + 1][0], line[u + 1][1], col(u)); Band(from); m.Light(from, first); }
        }
        static void Ball(Sculpt m, double x, double y, double z, double r, Func<double, double[]> col, double flat = 1, int sides = 14) { const int U = 8; var line = new double[U + 1][]; for (int u = 0; u <= U; u++) { double w = Math.PI * u / U - Math.PI / 2; line[u] = C(Math.Max(1e-4, Math.Cos(w) * r), y + Math.Sin(w) * r * flat); } Turned(m, line, u => col((double)u / U), sides, x, z); }
        // a stone: a ball pressed flat, its sides knocked about
        static void Stone(Sculpt m, double x, double y, double z, double r, double flat, double[] c, int seed, double long_ = 1, double turn = 0)
        {
            const int N = 9, U = 5; int from = m.Count, first = m.Tri.Count; double ct = Math.Cos(turn), st = Math.Sin(turn);
            for (int u = 0; u <= U; u++) for (int k = 0; k < N; k++)
                {
                    double t = (double)u / U, w = 2 * Math.PI * (k + .35 * Sculpt.Dice(k, seed)) / N, h = t * 2 - 1, wide = Math.Pow(Math.Max(0, 1 - Math.Pow(Math.Abs(h), 3.2)), .5) * (1 + .22 * (Sculpt.Dice(k * 3 + 1, seed) - .5)), px = Math.Cos(w) * r * wide * long_, pz = Math.Sin(w) * r * wide;
                    m.Corner(C(x + px * ct - pz * st, y + h * r * flat, z + px * st + pz * ct), C(Math.Cos(w + turn), h, Math.Sin(w + turn)), Mul(c, .80 + .30 * t + .14 * (Sculpt.Dice(k, seed + u) - .5)));
                }
            for (int u = 0; u < U; u++) for (int k = 0; k < N; k++) { int a = from + u * N + k, b = from + u * N + (k + 1) % N; m.Face(a, b, a + N); m.Face(b, b + N, a + N); } m.Light(from, first);
        }
        // a flat piece of the corners p, seen from both sides
        static void Sheet(Sculpt m, double[] c, double light, params double[][] p)
        {
            var n = Sculpt.Unit(Rounding.Cross(Sculpt.Less(p[1], p[0]), Sculpt.Less(p[p.Length - 1], p[0]))); for (int side = -1; side <= 1; side += 2) { int q = m.Count; foreach (var a in p) m.Corner(C(a[0] + n[0] * side * .003, a[1] + n[1] * side * .003, a[2] + n[2] * side * .003), C(n[0] * side, n[1] * side, n[2] * side), c, light); for (int k = 1; k + 1 < p.Length; k++) m.Face(q, q + k, q + k + 1); }
        }
        static void Rod(Sculpt m, double[] a, double[] b, double r0, double r1, double[] c, int sides = 8) => m.Stick(new[] { a, Mix(a, b, .5), b }, new[] { r0, (r0 + r1) / 2, r1 }, c, t => .88 + .20 * t, sides);
        // a ring of a rope or an iron band in the plane of the vectors p and q
        static void Hoop(Sculpt m, double[] at, double r, double thick, double[] p, double[] q, double[] c, int around = 20, int sides = 6, double from = 0, double to = 1)
        {
            int n = around + 1; var line = new double[n][]; var wide = new double[n]; for (int k = 0; k < n; k++) { double w = 2 * Math.PI * (from + (to - from) * k / around); line[k] = C(at[0] + (p[0] * Math.Cos(w) + q[0] * Math.Sin(w)) * r, at[1] + (p[1] * Math.Cos(w) + q[1] * Math.Sin(w)) * r, at[2] + (p[2] * Math.Cos(w) + q[2] * Math.Sin(w)) * r); wide[k] = thick; }
            m.Stick(line, wide, c, t => 1, sides);
        }
        // a small flower: petals round a middle, looking up
        static void Flower(Sculpt m, double x, double y, double z, double r, double[] c, int seed)
        {
            double lean = (Sculpt.Dice(seed, 3) - .5) * .7, side = (Sculpt.Dice(seed, 5) - .5) * .7; Rod(m, C(x - lean * .05, y - .07, z - side * .05), C(x, y, z), .006, .004, MOSS, 4); double[] P(double a, double far, double up) => C(x + Math.Cos(a) * far, y + up + lean * Math.Cos(a) * far + side * Math.Sin(a) * far, z + Math.Sin(a) * far);
            for (int k = 0; k < 5; k++) { double w = 2 * Math.PI * (k + Sculpt.Dice(seed, 9)) / 5; Sheet(m, c, .92 + .16 * (k % 2), P(w, r * .15, .004), P(w - .50, r * .72, .010), P(w, r, .002), P(w + .50, r * .72, .010)); }
            Ball(m, x, y + .008, z, r * .26, t => GOLDEN, .7, 6);
        }

        // the two that shine in the evening: how far beside the middle and how high
        public static bool Shines(int t, out double beside, out double up) { bool lamp = t == FIRST + 9; beside = lamp ? LAMP_X : 0; up = lamp ? LAMP_Y : BEACON_Y; return lamp || t == FIRST + 3; }

        public const double DEEP_IN = Statues.DEEP_IN;
        const double CELL = .495;      // so far from the middle at most
        public static void Model(int k, List<double> pos, List<double> nor, List<double> col, List<int> tri, double under = .06)
        {
            int from = pos.Count; var m = new Sculpt(pos, nor, col, tri);
            switch (LIST[k].Key)
            {
                case "ks_anchor": Anchor(m, under); break; case "ks_helm": Helm(m, under); break; case "ks_flowerboat": FlowerBoat(m, under); break; case "ks_beacon": Beacon(m, under); break;
                case "ks_cairn": Cairn(m, under); break; case "ks_horn": Horn(m, under); break; case "ks_yurt": Yurt(m, under); break; case "ks_gate": Gate(m, under); break;
                case "ks_globes": Globes(m, under); break; case "ks_lamp": Lamp(m, under); break; case "ks_catcher": Catcher(m, under); break; default: Pavilion(m, under); break;
            }
            double wide = 0; for (int q = from; q < pos.Count; q++) if ((q - from) % 3 != 1) wide = Math.Max(wide, Math.Abs(pos[q])); if (wide > CELL) for (int q = from; q < pos.Count; q++) if ((q - from) % 3 != 1) pos[q] *= CELL / wide;      // it stays in its cell
        }

        static void Anchor(Sculpt m, double under)
        {
            Stone(m, 0, -under * .5 + .03, 0, .33, .22 + under * .9, Mul(STONE, .9), 3); Stone(m, .17, .07, .10, .15, .55, STONE, 5, 1.2); Stone(m, -.19, .06, .08, .14, .6, SLATE, 8, 1.1, .8); Stone(m, .02, .08, -.16, .17, .6, STONE, 12, 1.25);
            // it leans back a little and to the side
            double[] L(double x, double y, double z) { double a = .20, b = .26, y1 = y * Math.Cos(b) - z * Math.Sin(b), z1 = y * Math.Sin(b) + z * Math.Cos(b), x2 = x * Math.Cos(a) - y1 * Math.Sin(a), y2 = x * Math.Sin(a) + y1 * Math.Cos(a); return C(x2 + .05, y2 + .13, .07 - z1); }
            Rod(m, L(0, 0, 0), L(0, .62, 0), .034, .024, IRON, 10); Rod(m, L(-.20, .54, 0), L(.20, .54, 0), .024, .024, OAK, 8); foreach (int s in new[] { -1, 1 }) Ball(m, L(.20 * s, .54, 0)[0], L(.20 * s, .54, 0)[1], L(.20 * s, .54, 0)[2], .031, t => OAK, 1, 8);
            var arm = new List<double[]>(); var wide = new List<double>(); for (int k = 0; k <= 14; k++) { double w = Math.PI * (.10 + .80 * k / 14); arm.Add(L(-Math.Cos(w) * .24, .235 - Math.Sin(w) * .24, 0)); wide.Add(.017 + .017 * Math.Sin(Math.PI * k / 14)); } m.Stick(arm, wide, IRON, t => .95 + .3 * Math.Abs(t - .5), 8);
            foreach (int s in new[] { -1, 1 }) Sheet(m, IRON, 1.5, L(.175 * s, .165, 0), L(.285 * s, .175, 0), L(.262 * s, .325, 0), L(.165 * s, .235, 0));
            var up = Sculpt.Unit(Sculpt.Less(L(0, 1, 0), L(0, 0, 0))); var x_ = Sculpt.Unit(Sculpt.Less(L(1, 0, 0), L(0, 0, 0))); var z_ = Rounding.Cross(x_, up); Hoop(m, L(0, .675, 0), .052, .0125, z_, up, IRON, 16); 
            // the rope through its ring, wound down the shank and off over the stones
            var rope = new List<double[]>(); for (int k = 0; k <= 34; k++) { double t = k / 34.0, w = t * Math.PI * 2 * 3.2; rope.Add(L(Math.Sin(w) * .044, .50 - .26 * t, Math.Cos(w) * .044)); } var end = rope[rope.Count - 1]; rope.Add(C(end[0] + .07, .19, end[2] + .06)); rope.Add(C(.24, .155, .17)); rope.Add(C(.31, .05, .22)); rope.Add(C(.27, .012, .31)); rope.Add(C(.13, .012, .35)); var rw = new double[rope.Count]; for (int k = 0; k < rw.Length; k++) rw[k] = .0125; m.Stick(rope, rw, ROPE, t => .95, 5);
        }

        static void Helm(Sculpt m, double under)
        {
            Statues.Block(m, .24, .19, -under, .05, .012, Mul(OAK, .75), 3); for (int k = -1; k <= 1; k++) Statues.Block(m, .235, .056, .05, .066, .006, Mul(PALE, .95 + .06 * k), 5 + k); 
            Turned(m, new[] { C(.095, .06), C(.10, .09), C(.070, .12), C(.058, .20), C(.066, .30), C(.060, .40), C(.050, .46) }, u => Mul(OAK, .86 + .05 * u), 12, 0, -.03);
            Rod(m, C(0, .50, -.10), C(0, .50, .075), .050, .042, BRASS, 12); const double Y = .50, Z = .055, R = .205;
            Hoop(m, C(0, Y, Z), R, .024, C(1, 0, 0), C(0, 1, 0), OAK, 28, 8); Hoop(m, C(0, Y, Z + .020), R, .0075, C(1, 0, 0), C(0, 1, 0), BRASS, 28, 5);
            for (int k = 0; k < 8; k++)
            {
                double w = 2 * Math.PI * (k + .25) / 8, c = Math.Cos(w), s = Math.Sin(w); double[] P(double r) => C(c * r, Y + s * r, Z); m.Stick(new[] { P(.03), P(.09), P(.13), P(.20), P(.235), P(.262), P(.292), P(.318) }, new[] { .012, .017, .012, .013, .012, .020, .017, .012 }, PALE, t => .9 + .15 * t, 7);
            }
            Ball(m, 0, Y, Z + .012, .048, t => BRASS, 1, 12);
        }

        static void FlowerBoat(Sculpt m, double under)
        {
            // the hull: cross-sections from the stern to the stem, its keel along z
            const int S = 15, N = 9; double Half(double t) => .20 * Math.Pow(Math.Max(0, 1 - Math.Pow(Math.Abs((t - .42) / .58), t > .42 ? 2.3 : 5)), .75); double Rim(double t) => .235 + .13 * Math.Pow(Math.Max(0, t - .35) / .65, 2.2) + .03 * Math.Pow(Math.Max(0, .3 - t) / .3, 2); double Keel(double t) => .035 + .16 * Math.Pow(Math.Max(0, t - .62) / .38, 2.4);
            double[] P(double t, double a, double inn) { double h = Math.Max(0, Half(t) - inn), low = Keel(t) + inn * .8, high = Rim(t), q = Math.Sin(a); return C(h * Math.Sign(Math.Cos(a)) * Math.Pow(Math.Abs(Math.Cos(a)), .62), high + (low - high) * Math.Pow(Math.Max(0, q), .8), -.44 + .92 * t + (inn > 0 ? 0 : 0)); }
            for (int skin = 0; skin < 2; skin++)
            {
                int from = m.Count, first = m.Tri.Count; double inn = skin == 0 ? 0 : .022;
                for (int i = 0; i <= S; i++) for (int k = 0; k <= N; k++) { double t = (double)i / S, a = Math.PI * k / N; var p = P(t, a, inn); double up = (p[1] - Keel(t)) / Math.Max(.02, Rim(t) - Keel(t)); m.Corner(p, C(p[0] * (skin == 0 ? 1 : -1), -.2, 0), skin == 1 ? Mul(OAK, .8) : up > .80 ? LIME : up > .62 ? RED : Mul(TEAL, (k % 2 == 0 ? 1.12 : .92))); }
                for (int i = 0; i < S; i++) for (int k = 0; k < N; k++) { int a = from + i * (N + 1) + k; m.Face(a, a + 1, a + N + 1); m.Face(a + 1, a + N + 2, a + N + 1); } m.Light(from, first); 
            }
            foreach (int s in new[] { -1, 1 }) { var rail = new List<double[]>(); var w = new List<double>(); for (int i = 0; i <= S; i++) { double t = (double)i / S; rail.Add(C(s * Math.Max(.004, Half(t)), Rim(t) + .004, -.44 + .92 * t)); w.Add(.0135); } m.Stick(rail, w, PALE, t => 1, 6); }
            Rod(m, C(0, Keel(1) - .01, .478), C(0, Rim(1) + .035, .487), .015, .017, PALE, 6);      // the stem
            Sheet(m, OAK, .9, C(-Half(0), Rim(0), -.44), C(Half(0), Rim(0), -.44), C(Half(0) * .55, Keel(0), -.44), C(-Half(0) * .55, Keel(0), -.44));
            foreach (double z in new[] { -.20, .16 }) foreach (int s in new[] { -1, 1 }) Rod(m, C(s * .20, -under, z), C(s * .13, .13, z), .024, .020, DARK, 6);      // the props it stands on
            // soil heaped to the rim, and what grows there
            { const int A = 9; int from = m.Count, first = m.Tri.Count; for (int i = 0; i <= S; i++) for (int k = 0; k <= A; k++) { double t = .03 + .90 * i / S, q = 2.0 * k / A - 1; m.Corner(C(q * Math.Max(0, Half(t) - .018), Rim(t) - .045 + .035 * (1 - q * q), -.44 + .92 * t), C(0, 1, 0), Mul(SOIL, .8 + .6 * Sculpt.Dice(i, k))); } for (int i = 0; i < S; i++) for (int k = 0; k < A; k++) { int a = from + i * (A + 1) + k; m.Face(a, a + 1, a + A + 1); m.Face(a + 1, a + A + 2, a + A + 1); } m.Light(from, first); }
            var kinds = new[] { C(.86, .10, .16), C(.93, .62, .07), C(.88, .84, .76), C(.45, .14, .56), C(.90, .32, .42) };
            for (int k = 0; k < 34; k++)
            {
                double t = .07 + .80 * ((k * .618034) % 1), q = (Sculpt.Dice(k, 21) - .5) * 1.75, x = q * Math.Max(0, Half(t) - .03), z = -.44 + .92 * t, y = Rim(t) + .02 + .05 * Sculpt.Dice(k, 4);
                for (int l = 0; l < 3; l++) { double w = 2 * Math.PI * Sculpt.Dice(k, 30 + l), r = .055; Sheet(m, MOSS, .8 + .5 * Sculpt.Dice(l, k), C(x, y - .055, z), C(x + Math.Cos(w - .4) * r * .6, y - .02, z + Math.Sin(w - .4) * r * .6), C(x + Math.Cos(w) * r, y - .015, z + Math.Sin(w) * r), C(x + Math.Cos(w + .4) * r * .6, y - .02, z + Math.Sin(w + .4) * r * .6)); }
                Flower(m, x, y + .012, z, .040 + .012 * Sculpt.Dice(k, 8), kinds[k % kinds.Length], k);
            }
        }

        public const double BEACON_Y = .855, LAMP_Y = .640, LAMP_X = .165;       // where they shine in the evening
        static void Beacon(Sculpt m, double under)
        {
            Stone(m, 0, -under * .5 + .02, 0, .32, .20 + under * .9, STONE, 3); for (int k = 0; k < 7; k++) { double w = 2 * Math.PI * (k + .3 * Sculpt.Dice(k, 2)) / 7; Stone(m, Math.Cos(w) * .245, .055, Math.Sin(w) * .245, .085 + .04 * Sculpt.Dice(k, 6), .75, k % 3 == 0 ? SLATE : STONE, 20 + k, 1.2, w); }
            double R(double y) => .175 - .080 * Math.Pow((y - .06) / .70, .8); var band = new[] { .06, .20, .33, .455, .575, .69, .76 };
            for (int b = 0; b + 1 < band.Length; b++) { double y0 = band[b], y1 = band[b + 1]; Turned(m, new[] { C(R(y0), y0), C(R((y0 + y1) / 2), (y0 + y1) / 2), C(R(y1), y1) }, u => b % 2 == 0 ? LIME : RED, 20); }
            Turned(m, new[] { C(.09, .75), C(.135, .765), C(.140, .785), C(.05, .787) }, u => IRON, 20, 0, 0, null, true); for (int k = 0; k < 10; k++) { double w = 2 * Math.PI * k / 10; Rod(m, C(Math.Cos(w) * .128, .785, Math.Sin(w) * .128), C(Math.Cos(w) * .128, .850, Math.Sin(w) * .128), .0045, .0045, LIME, 4); } Hoop(m, C(0, .850, 0), .128, .0055, C(1, 0, 0), C(0, 0, 1), LIME, 20, 5);
            Turned(m, new[] { C(.074, .785), C(.078, .80), C(.078, .905), C(.070, .92) }, u => GLOW, 12); for (int k = 0; k < 6; k++) { double w = 2 * Math.PI * k / 6; Rod(m, C(Math.Cos(w) * .080, .787, Math.Sin(w) * .080), C(Math.Cos(w) * .080, .918, Math.Sin(w) * .080), .0065, .0065, IRON, 4); }
            Turned(m, new[] { C(.108, .912), C(.104, .925), C(.075, .965), C(.030, 1.005), C(.010, 1.020) }, u => u == 0 ? Mul(RED, .7) : RED, 18); Ball(m, 0, 1.032, 0, .017, t => BRASS, 1, 8); Rod(m, C(0, 1.04, 0), C(0, 1.095, 0), .004, .002, IRON, 4);
            // the door with its frame, two windows above each other
            void Window(double w, double y, double wide, double high, double[] c) { double r = R(y) + .004, half = wide / r / 2; double[] P(double a, double yy) => C(Math.Sin(w + a) * (R(yy) + .006), yy, Math.Cos(w + a) * (R(yy) + .006)); Sheet(m, c, 1, P(-half, y - high / 2), P(half, y - high / 2), P(half, y + high * .3), P(0, y + high / 2), P(-half, y + high * .3)); }
            Window(0, .150, .100, .175, LIME); Window(0, .148, .078, .150, Mul(TEAL, 1.0)); foreach (double y in new[] { .39, .62 }) { Window(.25, y, .055, .075, Mul(LIME, .9)); Window(.25, y, .036, .052, C(.05, .10, .13)); }
        }

        static void Cairn(Sculpt m, double under)
        {
            Stone(m, 0, -under * .5 + .05, 0, .30, .28 + under * .95, SLATE, 4, 1.1); var r = new[] { .245, .215, .180, .150, .118, .085, .052 }; double y = .125, dx = 0, dz = 0;
            for (int k = 0; k < r.Length; k++) { double flat = .30 + .08 * Sculpt.Dice(k, 7), h = r[k] * flat; y += h; dx += (Sculpt.Dice(k, 1) - .5) * .06; dz += (Sculpt.Dice(k, 2) - .5) * .05; Stone(m, dx, y, dz, r[k], flat, k % 3 == 1 ? STONE : k % 3 == 2 ? Mix(STONE, C(.50, .36, .24), .5) : SLATE, 40 + k, 1.16, k * 1.3); y += h * .90; }
            Stone(m, .27, .03, .13, .075, .8, STONE, 60); Stone(m, -.24, .03, .17, .060, .8, SLATE, 61); for (int k = 0; k < 9; k++) { double w = .3 + 2 * Math.PI * k / 9, f = .27 + .05 * Sculpt.Dice(k, 5); Flower(m, Math.Cos(w) * f, .055 + .03 * Sculpt.Dice(k, 6), Math.Sin(w) * f, .034, k % 3 == 0 ? C(.88, .84, .78) : C(.16, .28, .74), 70 + k); }
        }

        static void Horn(Sculpt m, double under)
        {
            foreach (var (x, z, h) in new[] { (-.20, -.16, .50), (.10, .10, .23) }) { Rod(m, C(x - .13, -under, z + .10), C(x + .045, h + .06, z - .035), .017, .015, OAK, 6); Rod(m, C(x + .13, -under, z - .10), C(x - .045, h + .06, z + .035), .017, .015, OAK, 6); Hoop(m, C(x, h - .005, z), .030, .009, Sculpt.Unit(C(1, 0, -.77)), C(0, 1, 0), ROPE, 12, 5); }
            // from the mouthpiece high behind down to the ground in front, where it opens upward
            var line = new List<double[]>(); var wide = new List<double>(); const int N = 26;
            for (int k = 0; k <= N; k++) { double t = (double)k / N, u = Math.Max(0, t - .72) / .28; line.Add(C(-.34 + .64 * t, .665 - .610 * t + .24 * u * u, -.29 + .54 * t)); wide.Add(.016 + .034 * t + .060 * Math.Pow(u, 2.6)); }
            m.Stick(line, wide, PALE, t => .92 + .10 * Math.Sin(t * 60), 12); var a = line[N]; var d = Sculpt.Unit(Sculpt.Less(line[N], line[N - 2])); var side = Sculpt.Unit(Rounding.Cross(d, C(0, 1, 0))); var up = Rounding.Cross(side, d); Hoop(m, a, wide[N], .010, side, up, OAK, 18, 6);
            { int from = m.Count; for (int k = 0; k < 16; k++) { double w = 2 * Math.PI * k / 16; m.Corner(C(a[0] + (side[0] * Math.Cos(w) + up[0] * Math.Sin(w)) * wide[N] * .93 + d[0] * .088, a[1] + (side[1] * Math.Cos(w) + up[1] * Math.Sin(w)) * wide[N] * .93 + d[1] * .088, a[2] + (side[2] * Math.Cos(w) + up[2] * Math.Sin(w)) * wide[N] * .93 + d[2] * .088), d, DARK, .9); } for (int k = 1; k + 1 < 16; k++) m.Face(from, from + k, from + k + 1); }
            foreach (int k in new[] { 3, 9, 15, 20 }) { var q = Sculpt.Unit(Sculpt.Less(line[k + 1], line[k - 1])); var s1 = Sculpt.Unit(Rounding.Cross(q, C(0, 1, 0))); Hoop(m, line[k], wide[k] + .002, .0085, s1, Rounding.Cross(s1, q), k == 9 || k == 20 ? RED : DARK, 14, 5); }
            Ball(m, line[0][0], line[0][1], line[0][2], .024, t => BRASS, 1, 8);
            for (int k = 0; k < 7; k++) { double w = 2 * Math.PI * k / 7; Flower(m, .24 + Math.Cos(w) * .13, .045 + .02 * Sculpt.Dice(k, 2), .24 + Math.Sin(w) * .10, .032, k % 2 == 0 ? C(.88, .84, .78) : C(.92, .62, .08), 90 + k); }
        }

        static void Yurt(Sculpt m, double under)
        {
            Turned(m, new[] { C(.44, -under), C(.445, .035), C(.41, .05), C(.30, .052) }, u => Mul(PALE, .75), 24, 0, 0, null, true); const double R = .375, W = .30; var red = Mul(RED, .95);
            Turned(m, new[] { C(R, .045), C(R + .008, .10), C(R + .006, .17), C(R, .235) }, u => FELT, 24); Turned(m, new[] { C(R + .003, .235), C(R + .004, W) }, u => red, 24); 
            for (int k = 0; k < 24; k++) { double w0 = 2 * Math.PI * k / 24, w1 = w0 + Math.PI / 24, w2 = w0 + Math.PI / 12; double[] P(double w, double y) => C(Math.Cos(w) * (R + .009), y, Math.Sin(w) * (R + .009)); Sheet(m, k % 2 == 0 ? LIME : GOLDEN, 1, P(w0, .268), P(w1, .245), P(w2, .268), P(w1, .291)); }
            Turned(m, new[] { C(R + .035, W - .012), C(R + .030, W + .008), C(.29, .400), C(.185, .478), C(.100, .520), C(.075, .528) }, u => u < 2 ? Mul(FELT, .92) : Mul(FELT, 1.10), 24);
            for (int k = 0; k < 12; k++) { double w = 2 * Math.PI * (k + .5) / 12; double[] P(double r, double y) => C(Math.Cos(w) * r, y, Math.Sin(w) * r); m.Stick(new[] { P(R + .036, W + .004), P(.292, .406), P(.187, .484), P(.090, .528) }, new[] { .0065, .0065, .0065, .0065 }, ROPE, t => .9, 4); }
            Turned(m, new[] { C(.090, .515), C(.094, .545), C(.078, .552) }, u => red, 16); Ball(m, 0, .540, 0, .076, t => Mul(DARK, .8), .30, 12); foreach (double w in new[] { 0, Math.PI / 2 }) Rod(m, C(Math.Cos(w) * .085, .553, Math.Sin(w) * .085), C(-Math.Cos(w) * .085, .553, -Math.Sin(w) * .085), .008, .008, OAK, 5);
            // the painted door in its frame, a mat before it
            double[] D(double x, double y, double off) => C(x, y, Math.Sqrt(Math.Max(0, R * R - x * x)) + off); Sheet(m, OAK, 1, D(-.105, .045, .020), D(.105, .045, .020), D(.105, .285, .020), D(-.105, .285, .020)); Sheet(m, Mul(TEAL, 1.15), 1, D(-.082, .050, .028), D(-.004, .050, .034), D(-.004, .262, .034), D(-.082, .262, .028)); Sheet(m, Mul(TEAL, 1.15), 1.1, D(.004, .050, .034), D(.082, .050, .028), D(.082, .262, .028), D(.004, .262, .034));
            foreach (int s in new[] { -1, 1 }) Sheet(m, GOLDEN, 1, D(s * .043, .115, .040), D(s * .043 + .024, .155, .040), D(s * .043, .195, .040), D(s * .043 - .024, .155, .040));
            Sheet(m, red, 1, C(-.09, .040, .43), C(.09, .040, .43), C(.09, .016 - under * .02, .53), C(-.09, .016 - under * .02, .53));
        }

        static void Gate(Sculpt m, double under)
        {
            foreach (int s in new[] { -1, 1 })
            {
                double x = s * .315; Stone(m, x, -under * .5 + .03, 0, .185, .30 + under * 1.6, SLATE, 5 + s); var r = new[] { .150, .140, .135, .128 }; double y = .09;
                for (int k = 0; k < 4; k++) { double h = .105; y += h * .5; Stone(m, x + (Sculpt.Dice(k, 3 + s) - .5) * .025, y + h * .35, (Sculpt.Dice(k, 8 + s) - .5) * .02, r[k], h * .92 / r[k], k % 2 == 0 ? STONE : Mul(STONE, .84), 100 + k * 3 + s, 1.05, k * .9); y += h * 1.12; }
                Stone(m, x + s * .16, .03, .10, .07, .8, STONE, 130 + s); for (int k = 0; k < 4; k++) Flower(m, x + s * (.03 + .05 * k), .05 + .02 * (k % 2), .19 + .02 * k, .034, k % 2 == 0 ? C(.16, .28, .74) : C(.88, .84, .78), 140 + k * 2 + s);
            }
            // the great stone across, worn hollow by the wind, and what stands on it
            { const int U = 12, N = 10; int from = m.Count, first = m.Tri.Count; for (int u = 0; u <= U; u++) for (int k = 0; k < N; k++) { double t = (double)u / U, q = 2 * t - 1, w = 2 * Math.PI * (k + .2) / N, end = Math.Pow(Math.Max(0, 1 - Math.Pow(Math.Abs(q), 7)), .5), rough = 1 + .10 * (Sculpt.Dice(k, 200 + u / 2) - .5); m.Corner(C(q * .54, .885 + .035 * q * q + Math.Sin(w) * .075 * end * rough, Math.Cos(w) * .135 * end * rough), C(q, Math.Sin(w), Math.Cos(w)), Mul(STONE, (.86 + .20 * Math.Max(0, Math.Sin(w))) * (.94 + .12 * Sculpt.Dice(u, k)))); } for (int u = 0; u < U; u++) for (int k = 0; k < N; k++) { int a = from + u * N + k, b = from + u * N + (k + 1) % N; m.Face(a, b, a + N); m.Face(b, b + N, a + N); } m.Light(from, first); }
            Stone(m, 0, 1.005, 0, .115, .42, SLATE, 160, 1.3); for (int k = 0; k < 6; k++) { double w0 = 2 * Math.PI * k / 6, w1 = w0 + Math.PI / 3; double[] P(double w, double r, double y) => C(Math.Cos(w) * r, y, Math.Sin(w) * r); var blue = C(.03, .30, .62); Sheet(m, blue, .80 + .5 * (k % 2), P(w0, .050, 1.03), P(w1, .050, 1.03), P(w1, .058, 1.09), P(w0, .058, 1.09)); Sheet(m, blue, 1.15 + .6 * (k % 3) / 2, P(w0, .058, 1.09), P(w1, .058, 1.09), C(0, 1.175, 0)); }
            // a bell under the stone, on a rope
            Rod(m, C(0, .83, 0), C(0, .74, 0), .008, .008, ROPE, 5); Turned(m, new[] { C(.012, .748), C(.036, .738), C(.046, .700), C(.053, .665), C(.070, .645), C(.064, .640) }, u => BRASS, 14); Ball(m, 0, .636, 0, .016, t => IRON, 1, 6);
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 3; k++) { double x = s * (.10 + .075 * k); Rod(m, C(x, .82, .02), C(x, .755 - .02 * k, .02), .003, .003, ROPE, 3); Sheet(m, k == 0 ? RED : k == 1 ? GOLDEN : TEAL, 1.05, C(x - .022, .755 - .02 * k, .02), C(x + .022, .755 - .02 * k, .02), C(x + .018, .665 - .02 * k, .032), C(x - .018, .672 - .02 * k, .012)); }
        }

        static void Globes(Sculpt m, double under)
        {
            foreach (var (x, z, h, r, g) in new[] { (-.17, .06, .30, .108, 0), (.15, -.09, .44, .122, 2), (.12, .19, .19, .088, 1) })
            {
                Turned(m, new[] { C(.070, -under), C(.070, .03), C(.045, .06), C(.034, h * .55), C(.040, h - .05), C(.030, h - .03), C(.062, h - .008), C(.058, h + .010), C(.02, h + .012) }, u => u < 2 ? DARK : u > 5 ? BRASS : OAK, 12, x, z);
                // clear glass is darker in the middle, holds the light below and shines above
                var c = GLASS[g]; Ball(m, x, h + r * .93, z, r, t => t < .30 ? Mix(Mul(c, 1.9), LIME, .18) : t < .75 ? Mul(c, .72 + .5 * Math.Abs(t - .55)) : Mix(c, LIME, (t - .75) * 2.2), 1, 18); Ball(m, x - r * .42, h + r * 1.40, z + r * .60, r * .20, t => C(1, 1, 1), .8, 8);
            }
            for (int k = 0; k < 11; k++) { double w = 2 * Math.PI * k / 11, f = .24 + .08 * Sculpt.Dice(k, 5); Flower(m, Math.Cos(w) * f, .05 + .03 * Sculpt.Dice(k, 6), Math.Sin(w) * f, .033, k % 3 == 0 ? C(.88, .84, .78) : k % 3 == 1 ? C(.90, .34, .44) : C(.92, .62, .08), 170 + k); }
        }

        static void Lamp(Sculpt m, double under)
        {
            Turned(m, new[] { C(.13, -under), C(.13, .035), C(.095, .05), C(.080, .085), C(.034, .10) }, u => Mul(STONE, .9), 14, -.10, 0, null, true); const double X = -.10;
            // an iron post that bends over like a fern
            var line = new List<double[]>(); var wide = new List<double>(); line.Add(C(X, .08, 0)); wide.Add(.026); line.Add(C(X, .30, 0)); wide.Add(.021); line.Add(C(X, .64, 0)); wide.Add(.018); for (int k = 1; k <= 12; k++) { double w = Math.PI * k / 12; line.Add(C(X + .1325 - Math.Cos(w) * .1325, .83 + Math.Sin(w) * .125, 0)); wide.Add(.017 - .004 * k / 12); } m.Stick(line, wide, IRON, t => 1.1, 8);
            var curl = new List<double[]>(); var cw = new List<double>(); for (int k = 0; k <= 18; k++) { double t = k / 18.0, w = Math.PI * (1 + 2.6 * t), r = .075 * (1 - .75 * t); curl.Add(C(X + .085 + Math.Cos(w) * r, .70 - Math.Sin(w) * r, 0)); cw.Add(.0085); } m.Stick(curl, cw, IRON, t => 1.1, 6); Rod(m, C(LAMP_X, .83, 0), C(LAMP_X, .79, 0), .006, .006, IRON, 5);
            // the lantern: six panes, each of its colour, between iron ribs
            double Y0 = LAMP_Y - .115, Y1 = LAMP_Y + .070; double[] P(int k, double r, double y) { double w = 2 * Math.PI * k / 6 + Math.PI / 6; return C(LAMP_X + Math.Cos(w) * r, y, Math.Sin(w) * r); }
            for (int k = 0; k < 6; k++) { var c = Mix(GLASS[k], GLOW, .16); Sheet(m, c, 1.15, P(k, .082, Y0), P(k + 1, .082, Y0), P(k + 1, .122, Y1), P(k, .122, Y1)); Rod(m, P(k, .084, Y0), P(k, .125, Y1), .008, .008, IRON, 4); Rod(m, P(k, .125, Y1), P(k + 1, .125, Y1), .008, .008, IRON, 4); Rod(m, P(k, .084, Y0), P(k + 1, .084, Y0), .008, .008, IRON, 4); Sheet(m, IRON, 1.4 + .3 * (k % 2), P(k, .148, Y1 - .008), P(k + 1, .148, Y1 - .008), C(LAMP_X, Y1 + .085, 0)); }
            Ball(m, LAMP_X, Y1 + .090, 0, .017, t => BRASS, 1, 8); Turned(m, new[] { C(.084, Y0), C(.066, Y0 - .020), C(.016, Y0 - .040), C(.002, Y0 - .062) }, u => IRON, 6, LAMP_X, 0);
        }

        static void Catcher(Sculpt m, double under)
        {
            Statues.Block(m, .30, .13, -under, .045, .012, Mul(OAK, .72), 3); foreach (int s in new[] { -1, 1 }) { Rod(m, C(s * .25, .03, 0), C(s * .285, .50, 0), .028, .022, OAK, 8); Rod(m, C(s * .25, .05, .10), C(s * .262, .22, 0), .015, .013, OAK, 6); Rod(m, C(s * .25, .05, -.10), C(s * .262, .22, 0), .015, .013, OAK, 6); }
            const double Y = .56, R = .285; Hoop(m, C(0, Y, 0), R, .022, C(1, 0, 0), C(0, 1, 0), PALE, 32, 8); Hoop(m, C(0, Y, 0), .062, .010, C(1, 0, 0), C(0, 1, 0), BRASS, 16, 6);
            double[] P(double w, double r) => C(Math.Sin(w) * r, Y + Math.Cos(w) * r, 0); const int N = 12;
            for (int k = 0; k < N; k++)
            {
                double w = 2 * Math.PI * k / N, h = Math.PI / N; var c = GLASS[(k * 5) % 6]; var c2 = GLASS[(k * 5 + 2) % 6]; Sheet(m, c, 1.12, P(w - h * .82, .125), P(w, .068), P(w + h * .82, .125), P(w, .190)); Sheet(m, c2, 1.05, P(w + h - h * .72, .205), P(w + h, .140), P(w + h + h * .72, .205), P(w + h + .055, .262), P(w + h - .055, .262));
                Rod(m, P(w, .062), P(w, .266), .0035, .0035, IRON, 4); Rod(m, P(w + h, .062), P(w + h, .266), .0035, .0035, IRON, 4);
            }
            Ball(m, 0, Y, 0, .050, t => Mix(GLASS[5], C(1, .95, .7), t), .95, 14);
            for (int k = -2; k <= 2; k++) { double x = k * .085, y = Y - Math.Sqrt(R * R - x * x) - .02, low = y - .055 - .022 * (2 - Math.Abs(k)); Rod(m, C(x, y, 0), C(x, low, 0), .003, .003, ROPE, 3); var c = GLASS[k + 2]; double[] Q(double a, double b) => C(x + a, low - .030 + b, 0); Sheet(m, c, 1.2, Q(0, .032), Q(.018, 0), Q(0, -.038), Q(-.018, 0)); }
            foreach (int s in new[] { -1, 1 }) Ball(m, s * .287, .512, 0, .030, t => BRASS, 1, 8);
        }

        static void Pavilion(Sculpt m, double under)
        {
            const double R = .43; double[] P(double k, double r, double y) { double w = 2 * Math.PI * k / 6; return C(Math.Cos(w) * r, y, Math.Sin(w) * r); }
            Turned(m, new[] { C(.505, -under), C(.505, .03) }, u => Mul(STONE, .8), 6, 0, 0, w => Six(w), true); Turned(m, new[] { C(.505, .03), C(.47, .032), C(.47, .065), C(.001, .068) }, u => u == 2 ? LIME : Mul(STONE, 1.05), 6, 0, 0, w => Six(w), true);
            for (int k = 0; k < 6; k++)
            {
                var foot = P(k, R - .02, 0); Turned(m, new[] { C(.036, .065), C(.036, .090), C(.022, .105), C(.020, .36), C(.022, .60), C(.034, .625), C(.034, .645) }, u => u < 2 || u > 4 ? BRASS : Mul(LIME, 1.05), 10, foot[0], foot[2]);
                if (k != 1)      // the side towards the player is the way in
                {
                    double[] A(double t, double y) => Mix(P(k, R - .02, y), P(k + 1, R - .02, y), t); Rod(m, A(.07, .235), A(.93, .235), .012, .012, OAK, 6); for (int q = 1; q < 6; q++) Rod(m, A(q / 6.0, .07), A(q / 6.0, .235), .0065, .0065, OAK, 4);
                    if (k == 4 || k == 5 || k == 3) Pane(k, .245, .615);
                }
                // a coloured band under the roof all round, with an arch of glass
                { double[] A(double t, double y) => Mix(P(k, R - .02, y), P(k + 1, R - .02, y), t); for (int q = 0; q < 6; q++) { double t0 = .05 + .15 * q, t1 = t0 + .15, y0 = .545 + .055 * (1 - Math.Pow(2 * t0 - 1, 2)), y1 = .545 + .055 * (1 - Math.Pow(2 * t1 - 1, 2)); Sheet(m, GLASS[(k + q) % 6], 1.12, A(t0, y0), A(t1, y1), A(t1, .640), A(t0, .640)); } Rod(m, A(0, .652), A(1, .652), .017, .017, BRASS, 6); }
            }
            void Pane(int k, double y0, double y1)
            {
                double[] A(double t, double y) => Mix(P(k, R - .02, y), P(k + 1, R - .02, y), t); double yc = (y0 + y1) / 2 - .03;
                for (int q = 0; q < 4; q++) for (int j = 0; j < 2; j++) { double t0 = .06 + .22 * q, t1 = t0 + .22, a = j == 0 ? y0 : yc, b = j == 0 ? yc : .545; Sheet(m, GLASS[(q * 2 + j * 3 + k) % 6], .95 + .2 * ((q + j) % 2), A(t0 + .012, a + .008), A(t1 - .012, a + .008), A(t1 - .012, b - .008), A(t0 + .012, b - .008)); }
                for (int q = 0; q <= 4; q++) Rod(m, A(.06 + .22 * q, y0), A(.06 + .22 * q, .545), .0055, .0055, IRON, 4); Rod(m, A(.05, yc), A(.95, yc), .0055, .0055, IRON, 4);
            }
            // the dome: twelve segments of glass between brass ribs, a lantern on top
            const int U = 7; for (int k = 0; k < 12; k++)
            {
                double[] D(double q, int u) { double t = (double)u / U, a = Math.PI / 2 * t * .93, r = (R + .055) * Math.Cos(a); double w = 2 * Math.PI * q / 12, edge = 1 / Math.Cos(((q / 2 % 1) - .5) * Math.PI / 3) * Math.Cos(Math.PI / 6); return C(Math.Cos(w) * r * (edge + (1 - edge) * t), .665 + .335 * Math.Sin(a), Math.Sin(w) * r * (edge + (1 - edge) * t)); }
                for (int u = 0; u < U; u++) { int band = u < 1 ? -1 : (u - 1) / 2; var c = band < 0 ? TEAL : band == 1 ? GLASS[k % 2 == 0 ? 2 : 4] : k % 2 == 0 ? Mix(GLASS[0], GLASS[3], band == 2 ? .5 : 0) : Mix(GLASS[1], GLASS[5], band == 2 ? .8 : .15); Sheet(m, c, 1.02 + .16 * (u % 2), D(k, u), D(k + 1, u), D(k + 1, u + 1), D(k, u + 1)); }
                var rib = new List<double[]>(); var rw = new List<double>(); for (int u = 0; u <= U; u++) { rib.Add(D(k, u)); rw.Add(.0085); } m.Stick(rib, rw, BRASS, t => .95, 5); Rod(m, D(k, 0), D(k + 1, 0), .012, .012, BRASS, 5);
            }
            Turned(m, new[] { C(.060, .985), C(.064, 1.005), C(.042, 1.02), C(.040, 1.055), C(.056, 1.062), C(.030, 1.095), C(.006, 1.13) }, u => u == 3 || u == 2 ? GLOW : BRASS, 12); Ball(m, 0, 1.140, 0, .018, t => BRASS, 1, 8);
            // the corners of a six-sided slab where the columns stand
            double[] Six(double[] p) { double w = Math.PI / 6, c = Math.Cos(w), s = Math.Sin(w); return C(p[0] * c + p[2] * s, p[1], p[2] * c - p[0] * s); }
        }
    }
}
