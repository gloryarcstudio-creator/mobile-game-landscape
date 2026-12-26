// Step U865: statues of the animals of the valley. The notebook of sightings gives them: so many entries, and one more stands in the store, on a shelf of its own in the catalogue of decorations.
// They cost nothing and are no currency; one that is taken away goes back to the store. Nothing is saved for them but where they stand and what the store holds (ra): a statue is owed while the
// notebook holds enough and there is none in the valley. The models are those of Core/Herds, carved in wood or stone, cast in bronze, the last one in gold, on a foot made here.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Statue
    {
        public enum Stuff { Wood, Stone, Bronze, Gold }
        public string Key, Name, Says; public int At, T;          // At: so many entries of the notebook, 0: all of them
        public Stuff Of; public double Size, Up = .23, Wide = .27, Deep = .27, Pitch, Back, Turn; public string[] Parts;        // Up: how high its foot is; Back: how far the animal is moved along itself; Turn: how far it looks aside
    }

    public static class Statues
    {
        public const string SHELF = "Статуи"; public const int FIRST = 95;
        public static readonly Statue[] LIST =
        {
            new Statue { Key = "st_hedgehog", Name = "Деревянный ёж", Says = "Вырезан из старого пня. Охраняет яблоки.", At = 10, Of = Statue.Stuff.Wood, Size = 2.0, Wide = .27, Up = .15, Turn = .5, Parts = new[] { "hedgehog" } },
            new Statue { Key = "st_hare", Name = "Деревянный заяц", Says = "Насторожил уши и слушает, что говорят соседи.", At = 25, Of = Statue.Stuff.Wood, Size = 1.75, Wide = .27, Up = .18, Turn = .7, Parts = new[] { "hare" } },
            new Statue { Key = "st_fox", Name = "Деревянная лиса", Says = "Хитрая хозяйка поляны, хвост до самой земли.", At = 50, Of = Statue.Stuff.Wood, Size = 1.22, Wide = .33, Up = .16, Back = .03, Turn = .95, Parts = new[] { "fox" } },
            new Statue { Key = "st_owl", Name = "Каменная сова", Says = "Не спит ни днём, ни ночью.", At = 80, Of = Statue.Stuff.Stone, Size = 1.75, Up = .36, Wide = .20, Deep = .20, Parts = new[] { "owl" } },
            new Statue { Key = "st_cat", Name = "Каменный кот", Says = "Говорят, если погладить, день будет удачным.", At = 120, Of = Statue.Stuff.Stone, Size = 2.0, Wide = .33, Deep = .23, Back = .05, Turn = 1.25, Parts = new[] { "cat", "cat_tail" } },
            new Statue { Key = "st_deer", Name = "Каменный олень", Says = "Стоит на самом виду, рога до крыш.", At = 170, Of = Statue.Stuff.Stone, Size = 1.12, Wide = .35, Deep = .23, Back = -.06, Turn = 1.3, Parts = new[] { "deer", "deer_antlers" } },
            new Statue { Key = "st_bear", Name = "Бронзовый медведь", Says = "Нос у него блестит: его трут на счастье.", At = 230, Of = Statue.Stuff.Bronze, Size = 1.30, Wide = .25, Deep = .40, Back = -.09, Parts = new[] { "bear" } },
            new Statue { Key = "st_heron", Name = "Бронзовая цапля", Says = "Терпеливая: ждёт рыбу уже который год.", At = 300, Of = Statue.Stuff.Bronze, Size = 1.25, Wide = .26, Deep = .22, Back = -.05, Turn = 1.05, Parts = new[] { "heron" } },
            new Statue { Key = "st_dolphin", Name = "Бронзовый дельфин", Says = "Выпрыгнул из волны да так и остался.", At = 400, Of = Statue.Stuff.Bronze, Size = 1.15, Up = .20, Wide = .32, Deep = .25, Pitch = .72, Turn = 1.3, Parts = new[] { "dolphin" } },
            new Statue { Key = "st_firebird", Name = "Золотая жар-птица", Says = "Награда тому, кто заметил в долине всё.", At = 0, Of = Statue.Stuff.Gold, Size = 1.45, Up = .26, Wide = .27, Deep = .27, Back = .06, Parts = new[] { "peacock" } },
        };
        static Statues() { for (int k = 0; k < LIST.Length; k++) LIST[k].T = FIRST + k; }

        public static int Of(string key) { for (int k = 0; k < LIST.Length; k++) if (LIST[k].Key == key) return k; return -1; }
        public static bool Is(int t) => t >= FIRST && t < FIRST + LIST.Length;
        public static int Asks(int k, int all) => LIST[k].At > 0 ? Math.Min(LIST[k].At, all) : all;
        // the first one the notebook does not hold enough for yet, −1: all are given
        public static int Next(int count, int all) { for (int k = 0; k < LIST.Length; k++) if (count < Asks(k, all)) return k; return -1; }

        // the first one that lies in the store, −1: none does
        public static int Waits(Decor decor) { for (int k = 0; k < LIST.Length; k++) if (decor.Rare(LIST[k].Key) > 0) return k; return -1; }

        // so that they can be put down, taken away and moved as the other decorations are
        public static void Join(Decor decor) { foreach (var s in LIST) { var d = new DecorKind { k = s.Key, name = s.Name, desc = s.Says, t = s.T, rare = true }; decor.Kinds[d.k] = d; decor.ByT[d.t] = d; } }

        // puts into the store what the notebook has earned and is nowhere in the valley; returns those that came
        public static List<int> Give(Decor decor, LandShape land, int count, int all)
        {
            List<int> came = null; if (!decor.Kinds.ContainsKey(LIST[0].Key) || count < Asks(0, all)) return came; var stands = new bool[LIST.Length]; for (int c = 0; c < land.N; c++) if (Is(land.Obj[c])) stands[land.Obj[c] - FIRST] = true;
            for (int k = 0; k < LIST.Length; k++) if (count >= Asks(k, all) && !stands[k] && decor.Rare(LIST[k].Key) == 0) { decor.RareN[LIST[k].Key] = 1; (came ??= new List<int>()).Add(k); }
            return came;
        }
        public static string Said(List<int> came) => came.Count == 1 ? "За записи в блокноте у вас новая статуя: «" + LIST[came[0]].Name + "»" : "За записи в блокноте у вас новые статуи: " + came.Count;
        public static string Left(int k, int count, int all) { int n = Asks(k, all) - count; return n <= 0 ? "" : "ещё " + n + " " + Outcome.Word(n, "запись", "записи", "записей"); }

        // ---- the models

        static double[] C(params double[] c) => c;
        static double[] Mix(double[] a, double[] b, double t) { t = Math.Max(0, Math.Min(1, t)); return C(a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t); }
        static readonly double[] OAK = { .47, .25, .10 }, OAKDARK = { .20, .095, .035 }, BARK = { .19, .105, .05 }, CUT = { .66, .43, .20 }, STONE = { .56, .54, .48 }, STONEDARK = { .11, .115, .11 },
            BRONZE = { .58, .33, .10 }, PATINA = { .085, .235, .19 }, DEEP = { .09, .085, .06 }, GOLD = { 1.0, .62, .10 }, GOLDDARK = { .50, .22, .02 };

        // under: how deep its foot goes into the ground, so that it does not hang in the air on a slope
        public const double DEEP_IN = .55;
        public static void Model(int k, List<double> pos, List<double> nor, List<double> col, List<int> tri, double under = .06)
        {
            var s = LIST[k]; var m = new Sculpt(pos, nor, col, tri); if (s.Of == Statue.Stuff.Wood) Stump(m, s.Wide, s.Up, k, under); else Foot(m, s, under); int own = m.Count; if (s.Key == "st_dolphin") Wave(m, s);
            double co = Math.Cos(s.Pitch), si = Math.Sin(s.Pitch); double up = s.Up + (s.Key == "st_dolphin" ? .385 : 0) - (s.Key == "st_owl" ? -.02 * s.Size : 0);
            foreach (var part in s.Parts)
            {
                var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Herds.Shape(part, p, n, c, t); int from = m.Count; double mean = 0; for (int i = 0; i < c.Count; i += 3) mean += Lum(c, i); mean = mean * 3 / Math.Max(1, c.Count);
                double[] off = part == "cat_tail" ? C(0, .075, -.11) : C(0, 0, 0);
                for (int i = 0; i < p.Count; i += 3)
                {
                    double x = (p[i] + off[0]) * s.Size, y = (p[i + 1] + off[1]) * s.Size, z = (p[i + 2] + off[2]) * s.Size, ny = n[i + 1] * co + n[i + 2] * si, nz = n[i + 2] * co - n[i + 1] * si;
                    var at = C(x, up + y * co + z * si, z * co - y * si + s.Back); m.Corner(at, C(n[i], ny, nz), Paint(s.Of, Math.Sqrt(Lum(c, i) / Math.Max(1e-3, mean)), at, C(n[i], ny, nz)));
                }
                foreach (int q in t) tri.Add(from + q);
            }
            double ct = Math.Cos(s.Turn), st = Math.Sin(s.Turn); foreach (var l in new[] { pos, nor }) for (int i = own * 3; i < l.Count; i += 3) { double x = l[i], z = l[i + 2]; l[i] = x * ct + z * st; l[i + 2] = z * ct - x * st; }
            if (s.Of == Statue.Stuff.Gold) Tail(m, s);
        }
        static double Lum(List<double> c, int i) => .3 * c[i] + .59 * c[i + 1] + .11 * c[i + 2];

        // tone: how light the animal's own coat is there beside the rest of it; what lies below is darker, what looks up is worn bright
        static double[] Paint(Statue.Stuff of, double tone, double[] at, double[] n)
        {
            double t = Math.Max(.35, Math.Min(1.45, tone)), open = .5 + .5 * n[1];
            switch (of)
            {
                case Statue.Stuff.Wood: { double ring = .5 + .5 * Math.Sin(at[1] * 150 + 9 * at[0] + 6 * Math.Sin(at[2] * 11)); return Mul(Mix(OAKDARK, OAK, .30 + .55 * t - .12 * ring), .80 + .26 * open); }
                case Statue.Stuff.Stone: return Mul(Mix(STONEDARK, STONE, .02 + .80 * t + .10 * (Sculpt.Dice(Math.Round(at[0] * 60), Math.Round(at[1] * 60 + at[2] * 90)) - .5)), .72 + .34 * open);
                case Statue.Stuff.Bronze: { double worn = Math.Max(0, Math.Min(1, open * 1.25 - .42 + .30 * (t - 1))); return Mul(Mix(t < .6 ? DEEP : PATINA, BRONZE, worn), .72 + .42 * open); }
                default: return Mul(Mix(GOLDDARK, GOLD, .25 + .60 * t), .70 + .48 * open);
            }
        }
        static double[] Mul(double[] c, double f) => C(c[0] * f, c[1] * f, c[2] * f);

        // a stump with its bark, two roots' worth of swelling at the ground and the rings of its cut
        static void Stump(Sculpt m, double r, double high, int seed, double under)
        {
            const int N = 22, U = 5; int from = m.Count, first = m.Tri.Count; double R(double w, double t) => r * (1 + .05 * Math.Sin(3 * w + seed) + .16 * (1 - t) * (1 - t) * (.6 + .4 * Math.Cos(5 * w + seed)));
            for (int u = 0; u <= U; u++) for (int k = 0; k < N; k++) { double w = 2 * Math.PI * k / N, t = Math.Max(0, (u - 1) / (U - 1.0)), rough = k % 2 == 0 ? 1 : .955, a = R(w, t) * rough; m.Corner(C(Math.Cos(w) * a, u == 0 ? -under : high * (u - 1) / (U - 1.0), Math.Sin(w) * a), C(Math.Cos(w), 0, Math.Sin(w)), BARK, (k % 2 == 0 ? 1.2 : .72) * (.8 + .3 * t)); }
            for (int u = 0; u < U; u++) for (int k = 0; k < N; k++) { int a = from + u * N + k, b = from + u * N + (k + 1) % N; m.Face(a, b, a + N); m.Face(b, b + N, a + N); } m.Light(from, first);
            double[] rings = { 0, .16, .18, .34, .36, .54, .56, .74, .76, .93, .96, 1 }; int top = m.Count; for (int q = 0; q < rings.Length; q++) for (int k = 0; k < N; k++) { double w = 2 * Math.PI * k / N, a = R(w, 1) * rings[q] * (k % 2 == 0 || q < rings.Length - 2 ? 1 : .96); m.Corner(C(Math.Cos(w) * a, high + (q == rings.Length - 1 ? -.004 : 0), Math.Sin(w) * a), C(0, 1, 0), q >= rings.Length - 2 ? BARK : CUT, q >= rings.Length - 2 ? 1.1 : q % 4 == 1 || q % 4 == 2 ? .72 : 1); }
            for (int q = 0; q + 1 < rings.Length; q++) for (int k = 0; k < N; k++) { int a = top + q * N + k, b = top + q * N + (k + 1) % N; m.Face(a, b, a + N); m.Face(b, b + N, a + N); }
        }

        // a step and a block of stone with cut edges
        static void Foot(Sculpt m, Statue s, double under)
        {
            bool gold = s.Of == Statue.Stuff.Gold; var c = gold ? C(.035, .20, .21) : s.Of == Statue.Stuff.Stone ? C(.33, .27, .19) : C(.36, .33, .29); double low = Math.Min(.07, s.Up * .4);
            Block(m, s.Wide + .055, s.Deep + .055, -under, low, .014, Mul(c, .88), 3); Block(m, s.Wide, s.Deep, low, s.Up - .035, .008, c, 5); Block(m, s.Wide + .024, s.Deep + .024, s.Up - .035, s.Up, .010, gold ? C(.60, .52, .38) : Mul(c, 1.16), 7);
            // the plate with the name, on the side the animal looks to
            double y0 = low + (s.Up - .035 - low) * .22, y1 = low + (s.Up - .035 - low) * .80, w = Math.Min(.12, s.Wide * .55); Plate(m, w, y0, y1, s.Deep + .006, gold ? GOLD : BRONZE, .9); Plate(m, w - .012, y0 + .010, y1 - .010, s.Deep + .010, gold ? GOLDDARK : DEEP, 1); Plate(m, w * .62, (y0 + y1) / 2 + .008, (y0 + y1) / 2 + .015, s.Deep + .013, gold ? GOLD : BRONZE, 1.1); Plate(m, w * .42, (y0 + y1) / 2 - .015, (y0 + y1) / 2 - .008, s.Deep + .013, gold ? GOLD : BRONZE, 1.1);
        }
        static void Plate(Sculpt m, double w, double y0, double y1, double z, double[] c, double light) { var n = C(0, 0, 1); int q = m.Corner(C(-w, y0, z), n, c, light); m.Corner(C(w, y0, z), n, c, light); m.Corner(C(w, y1, z), n, c, light); m.Corner(C(-w, y1, z), n, c, light); m.Face(q, q + 1, q + 2); m.Face(q, q + 2, q + 3); }
        internal static void Block(Sculpt m, double x, double z, double y0, double y1, double cut, double[] c, int seed)
        {
            void Quad(double[] a, double[] b, double[] d, double[] e, double light) { var n = Sculpt.Unit(Rounding.Cross(Sculpt.Less(b, a), Sculpt.Less(e, a))); var mid = C((a[0] + d[0]) / 2, 0, (a[2] + d[2]) / 2); if (n[0] * mid[0] + n[2] * mid[2] + n[1] < 0) n = C(-n[0], -n[1], -n[2]); int q = m.Corner(a, n, c, light * .90); m.Corner(b, n, c, light * .90); m.Corner(d, n, c, light); m.Corner(e, n, c, light); m.Face(q, q + 1, q + 2); m.Face(q, q + 2, q + 3); }
            double[] P(int k, double y, double inn) => C((k == 0 || k == 3 ? -1 : 1) * (x - inn), y, (k < 2 ? -1 : 1) * (z - inn));
            for (int k = 0; k < 4; k++) { int e = (k + 1) % 4; double own = .94 + .10 * Sculpt.Dice(k, seed); Quad(P(k, y0, 0), P(e, y0, 0), P(e, y1 - cut, 0), P(k, y1 - cut, 0), own); Quad(P(k, y1 - cut, 0), P(e, y1 - cut, 0), P(e, y1, cut), P(k, y1, cut), 1.12); }
            int t = m.Count; for (int k = 0; k < 4; k++) m.Corner(P(k, y1, cut), C(0, 1, 0), c, 1.04); m.Face(t, t + 1, t + 2); m.Face(t, t + 2, t + 3);
        }

        // the wave the dolphin leaps from
        static void Wave(Sculpt m, Statue s)
        {
            const int N = 20, U = 7; int from = m.Count, first = m.Tri.Count;
            for (int u = 0; u <= U; u++) for (int k = 0; k < N; k++)
                {
                    double w = 2 * Math.PI * k / N, t = (double)u / U, r = (.205 - .145 * Math.Pow(t, .7)) * (1 + .10 * Math.Sin(4 * w + 5 * t)), y = s.Up + .26 * t; var at = C(Math.Cos(w) * r, y, Math.Sin(w) * r - .13 * t * t - .02);
                    m.Corner(at, C(Math.Cos(w), .3, Math.Sin(w)), Mix(PATINA, C(.42, .62, .54), t * .6 + .4 * Math.Max(0, Math.Sin(4 * w + 5 * t))));
                }
            for (int u = 0; u < U; u++) for (int k = 0; k < N; k++) { int a = from + u * N + k, b = from + u * N + (k + 1) % N; m.Face(a, b, a + N); m.Face(b, b + N, a + N); } m.Light(from, first);
        }

        // the firebird's tail: a fan of long feathers, each with an eye
        static void Tail(Sculpt m, Statue s)
        {
            const int N = 11, U = 9; double y0 = s.Up + Peacock.PV[1] * s.Size, z0 = Peacock.PV[2] * s.Size + s.Back; double[] ember = { .95, .20, .02 }, blue = { .02, .30, .42 };
            for (int f = 0; f < N; f++)
            {
                double a = (f - (N - 1) / 2.0) * .245, l = .57 - .05 * Math.Abs(f - 5) / 5.0, tilt = .30 + (f % 2) * .05; double[] up = C(Math.Sin(a), Math.Cos(a) * Math.Cos(tilt), -Math.Cos(a) * Math.Sin(tilt)), side = Sculpt.Unit(C(Math.Cos(a), -Math.Sin(a), 0)), face = Sculpt.Unit(Rounding.Cross(side, up)); if (face[2] < 0) face = C(-face[0], -face[1], -face[2]);
                double[] At(double t, double w, double n) => C(up[0] * l * t + side[0] * w + face[0] * n, y0 + up[1] * l * t + side[1] * w + face[1] * n, z0 + up[2] * l * t + side[2] * w + face[2] * n);
                foreach (int look in new[] { 1, -1 })
                {
                    int from = m.Count, first = m.Tri.Count; var g = C(face[0] * look, face[1] * look, face[2] * look);
                    for (int u = 0; u <= U; u++) { double t = (double)u / U, w = .012 + .066 * Math.Pow(Math.Sin(Math.PI * Math.Min(1, .10 + .86 * t * t)), 1.2) * (u == U ? .25 : 1); for (int q = -1; q <= 1; q++) m.Corner(At(t, q * w, q == 0 ? .010 * look : 0), C(g[0] + side[0] * q * .5, g[1] + side[1] * q * .5, g[2] + side[2] * q * .5), Mix(GOLDDARK, GOLD, .35 + .65 * t), q == 0 ? 1.12 : .86 + .10 * (u % 2)); }
                    for (int u = 0; u < U; u++) for (int q = 0; q < 2; q++) { int b = from + u * 3 + q; m.Face(b, b + 1, b + 3); m.Face(b + 1, b + 4, b + 3); }
                    foreach (var (r, c, n) in new[] { (.034, ember, .0125), (.017, blue, .0145) }) { int mid = m.Corner(At(.80, 0, n * look), g, c, 1.15); for (int k = 0; k < 10; k++) { double w = 2 * Math.PI * k / 10; m.Corner(At(.80 + Math.Sin(w) * r * 1.25 / l, Math.Cos(w) * r, (n - .003) * look), g, c, .85); } for (int k = 0; k < 10; k++) m.Face(mid, mid + 1 + k, mid + 1 + (k + 1) % 10); }
                }
            }
        }
    }
}
