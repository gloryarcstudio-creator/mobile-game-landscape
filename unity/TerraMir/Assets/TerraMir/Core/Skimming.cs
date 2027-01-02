// Step U1290: flat stones that hop over the water of the bay (the scene: Core/Skimlife, models: Core/Skimware, the look: Runtime/SkimPanel). The finger draws back: so strong and that way the throw goes; meanwhile the stone rocks in
// the hand, and let go when it lies even it hops on for a long time. Somebody wishes for something: so many hops, the bell on a buoy, a ring of rope, a gate of two casks, the far flag. Whoever grants it is brought another stone by a wave.
// Nothing here knows the engine; the frame: v out over the water, u to one side, heights over the water.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Skimming
    {
        public const int KINDS = 10, HOLED = 7, GLASS = 8, AMBER = 9, LONGEST = 24; public const double ROCKS = 1.9, EVEN = .20, FLOPS = .93, SWINGS = .30, RESTS = 2.0, TAKES = .75, FEEBLE = .07;      // how long the stone rocks there and back; so far off even still counts as even, from here on it goes under at once; seconds: the arm swings, one looks after it, the next stone is taken; a draw that is none
        public const int COUNT = 0, BELL = 1, HOOP = 2, GATE = 3, FLAG = 4; public const double BELLWIDE = .25, BELLHIGH = .62, HOOPWIDE = .62, GATEWIDE = .58;
        public static readonly string[] NAMES = { "Серый сланец", "Полосатая галька", "Сахарный кварц", "Красная яшма", "Крапчатый гранит", "Зелёный змеевик", "Чёрный базальт", "Камешек с дырочкой", "Морское стекло", "Янтарь" };
        public static readonly string[] SAYS = { "Плоский и лёгкий: такие на берегу ищут в первую очередь.", "Белая жилка обходит её кругом, как нитка клубок.", "Белый, с искрами, будто его обваляли в сахаре.", "Тяжёлая и гладкая. Летит далеко.", "Весь в крапинку, как яйцо перепёлки.", "Скользкий на ощупь, как рыбка.", "Родом из остывшей лавы. Самый дальний бросок за ним.", "Дырочку проточила вода. В полёте он тихонько свистит.", "Осколок бутылки, который море катало много лет.", "Почти не тонет: волна принесёт его обратно." };
        // how well each keeps hopping, how far it flies, how much it turns aside with each hop
        static readonly double[] KEEPS = { .800, .795, .780, .785, .775, .815, .770, .800, .840, .820 }, FLIES = { 1, 1.02, 1.03, 1.12, .96, .98, 1.20, .94, .95, .88 }, BENDS = { 0, .004, 0, 0, .008, 0, 0, .020, -.006, -.004 };
        public static readonly int[] FOUNDAT = { 0, 1, 2, 3, 5, 7, 9, 12, 15, 18 };      // after so many wishes granted the wave brings it

        public sealed class Hop { public double U, V, At, T, High, Long; public int Nth; public bool Sinks, Rings, Inside; }      // where it touches, when it set off, how long and how high it flew there
        public sealed class Throw
        {
            public int Kind; public double U0, V0, Y0, Aim, Power, Tilt, Lasts; public readonly List<Hop> Path = new List<Hop>(); public bool Rang, Hooped, Gated; public double Far; public int Count { get { int n = 0; foreach (var h in Path) if (!h.Sinks && !h.Rings) n++; return n; } }
            // where the stone is so long after it was let go; false: it is under water
            public bool At(double t, out double u, out double v, out double y)
            {
                u = U0; v = V0; y = Y0; double a = U0, b = V0, high = Y0; foreach (var h in Path) { if (t < h.At + h.T) { double q = Math.Max(0, (t - h.At) / h.T); u = a + (h.U - a) * q; v = b + (h.V - b) * q; double end = h.Rings ? BELLHIGH * .55 : 0; y = high + (end - high) * q + 4 * h.High * q * (1 - q); return true; } a = h.U; b = h.V; high = h.Rings ? BELLHIGH * .55 : 0; u = a; v = b; y = high; } return false;
            }
        }
        public sealed class Goal { public int Kind, Many; public double U, V; }

        readonly Func<double> rand; readonly Func<Goal, bool> fits; public Func<double, double, bool> Wet; public double U0 = .1, V0, Y0 = .30; public string St { get; private set; } = "hold"; public double T { get; private set; } public int Kind { get; private set; } public Goal Wish { get; private set; } public Throw Now { get; private set; } public int Casts { get; private set; } public int Met { get; private set; } public int Best { get; private set; }
        public double Aim { get; private set; } public double Power { get; private set; } public bool Granted { get; private set; } public bool Record { get; private set; } public int Asks { get; private set; } int told, lately = -1;
        public Action<Hop> Hops; public Action<Hop> Sinks; public Action<Hop> Bells; public Action Lets; public Action<bool> Ends;
        // fits: whether there is water where that would float
        public Skimming(int met, int best, Func<double> rand, Func<Goal, bool> fits = null) { this.rand = rand; this.fits = fits; Met = met; Best = best; if (fits == null) Ask(); }
        public void Again() => Ask();      // once it is known where the stones are thrown from

        // ---- the stone in the hand: −1 nose down, 0 even, 1 nose up
        public double Rock => St == "wind" ? -Math.Cos(T * 2 * Math.PI / ROCKS) : 0; public bool Lies => Math.Abs(Rock) <= EVEN;
        public bool Pick(int kind) { if (St != "hold" && St != "rest" && St != "take" || kind < 0 || kind >= Skimbook.Finds(Met)) return false; Kind = kind; return true; }
        // the finger is down; it draws so strong (0 to 1) and that way (radians, to the right above 0)
        public bool Wind() { if (St == "rest" && T > .5 || St == "take") Next(); if (St != "hold") return false; St = "wind"; T = 0; Power = 0; return true; }
        public void Draw(double aim, double power) { if (St != "wind") return; Aim = Math.Max(-.45, Math.Min(.45, aim)); Power = Math.Max(0, Math.Min(1, power)); }
        // let go; false: it was no throw
        public bool Loose() { if (St != "wind") return false; if (Power < FEEBLE) { St = "hold"; T = 0; return false; } double tilt = Rock; Now = Cast(Kind, Aim, Power, tilt, true); St = "swing"; T = 0; told = 0; return true; }
        // for a throw that is known beforehand (tests, the stand)
        public bool Loose(double aim, double power, double tilt) { if (!Wind()) return false; Draw(aim, power); Now = Cast(Kind, Aim, Power, tilt, true); St = "swing"; T = 0; told = 0; return true; }

        public Throw Cast(int kind, double aim, double power, double tilt, bool real)
        {
            var o = new Throw { Kind = kind, U0 = U0, V0 = V0, Y0 = Y0, Aim = aim, Power = power, Tilt = tilt }; double off = Math.Max(0, Math.Abs(tilt) - EVEN) / (1 - EVEN), keeps = KEEPS[kind] - .42 * Math.Pow(1 - power, 1.5) - .40 * Math.Pow(off, 1.3), l = (.95 + 1.35 * power) * FLIES[kind], a = aim, u = U0, v = V0, at = 0, up = Math.Max(0, tilt - EVEN); bool flops = Math.Abs(tilt) > FLOPS;
            for (int k = 0; k < LONGEST; k++)
            {
                double nu = u + l * Math.Sin(a), nv = v + l * Math.Cos(a); var h = new Hop { U = nu, V = nv, At = at, T = .17 + .125 * l, High = k == 0 ? .05 : .03 + (.085 + .09 * up) * l, Long = l, Nth = k + 1 };
                if (Wish != null && Wish.Kind == BELL && !o.Rang)
                {
                    double du = nu - u, dv = nv - v, q = Math.Max(0, Math.Min(1, ((Wish.U - u) * du + (Wish.V - v) * dv) / (du * du + dv * dv))), d = Hyp(u + du * q - Wish.U, v + dv * q - Wish.V), y = (k == 0 ? Y0 * (1 - q) : 0) + 4 * h.High * q * (1 - q); if (d < BELLWIDE && y < BELLHIGH && q > 0) { h.U = Wish.U; h.V = Wish.V - .06; h.T *= Math.Max(.15, q); h.Rings = true; o.Rang = true; o.Path.Add(h); at += h.T; o.Path.Add(new Hop { U = Wish.U + (a < 0 ? .30 : -.30), V = Wish.V - .25, At = at, T = .34, High = .10, Long = .4, Nth = k + 2, Sinks = true }); at += .34; o.Far = Math.Max(o.Far, Wish.V); break; }
                }
                if (Wish != null && Wish.Kind == GATE && v < Wish.V && nv >= Wish.V) { double q = (Wish.V - v) / (nv - v); if (Math.Abs(u + (nu - u) * q - Wish.U) < GATEWIDE) o.Gated = true; }
                bool dry = Wet != null && !Wet(nu, nv), ends = flops || dry || l < .17 || k == LONGEST - 1; h.Sinks = ends; if (Wish != null && Wish.Kind == HOOP && Hyp(nu - Wish.U, nv - Wish.V) < HOOPWIDE) h.Inside = o.Hooped = true; o.Path.Add(h); at += h.T; o.Far = Math.Max(o.Far, nv); if (ends) break; u = nu; v = nv; a += BENDS[kind] * (1 + .25 * k); l *= Math.Max(.12, keeps + (real ? (rand() - .5) * .03 : 0));
            }
            o.Lasts = at; return o;
        }

        // ---- what somebody wishes for
        static double Hyp(double a, double b) => Math.Sqrt(a * a + b * b); public int Hardest => Math.Min(11, 3 + Met / 2);
        void Ask() { var was = lately; for (int k = 0; k < 7; k++) { lately = was; Ask1(k == 6); if (fits == null || fits(Wish)) break; } Asks++; }
        void Ask1(bool count)
        {
            int kind = Met == 0 ? COUNT : Met == 1 ? BELL : lately == COUNT ? 1 + (int)(rand() * .999 * 4) : rand() < .42 ? COUNT : 1 + (int)(rand() * .999 * 4); if (kind == lately && kind != COUNT || count) kind = COUNT; lately = kind; var g = new Goal { Kind = kind }; double side = rand() < .5 ? -1 : 1, more = Math.Min(1, Met / 12.0);
            if (kind == COUNT) g.Many = Math.Max(3, Hardest - (int)(rand() * .999 * 3)); else if (kind == BELL) { g.V = V0 + 2.6 + 1.5 * more + .5 * rand(); g.U = side * (.15 + .75 * rand()); } else if (kind == HOOP) { g.V = V0 + 2.5 + 2.2 * more + .5 * rand(); g.U = side * (.1 + .6 * rand()); } else if (kind == GATE) { g.V = V0 + 3.1 + 1.8 * more + .4 * rand(); g.U = side * (.2 + .9 * rand()); } else { g.V = V0 + 4.6 + 2.4 * more + .5 * rand(); g.U = side * 1.15; } Wish = g;
        }
        // for the stand and the tests
        public void Ask(int kind, int many, double u, double v) { Wish = new Goal { Kind = kind, Many = many, U = u, V = v }; lately = kind; }
        public bool Meets(Throw o) => Wish != null && (Wish.Kind == COUNT ? o.Count >= Wish.Many : Wish.Kind == BELL ? o.Rang : Wish.Kind == HOOP ? o.Hooped : Wish.Kind == GATE ? o.Gated : o.Far > Wish.V);
        static readonly string[] TELLS = { "", "Попадите в колокольчик на буйке. Он так звонко поёт!", "Пусть камешек коснётся воды внутри верёвочного круга!", "А если между двумя бочонками?", "Перекиньте камешек дальше красного флажка!" }, AGAIN = { "", "Колокольчик ждёт. Чуть точнее!", "Чуть ближе к кругу, и получится!", "Бочонки стоят смирно. Ещё разок!", "До флажка совсем немного. Оттяните сильнее!" };
        static readonly string[] MANY = { "ноль", "один", "два", "три", "четыре", "пять", "шесть", "семь", "восемь", "девять", "десять", "одиннадцать", "двенадцать" };
        public static string Times(int n) { int d = n % 10, h = n % 100; return d is >= 2 and <= 4 && h is not (>= 12 and <= 14) ? "раза" : "раз"; }
        public string Tells() { if (Wish == null) return ""; if (Wish.Kind == COUNT) return "Пусть камешек прыгнет хотя бы " + MANY[Math.Min(12, Wish.Many)] + " " + Times(Wish.Many) + "!"; return TELLS[Wish.Kind]; }
        public string Answers()
        {
            if (Now == null) return ""; int n = Now.Count; if (Granted) return Now.Rang ? "Дзынь! Слышали? Прямо в колокольчик!" : Now.Hooped && Wish.Kind == HOOP ? "Прямо в круг! Вот это глаз!" : Wish.Kind == GATE && Now.Gated ? "Проскочил между ними, как рыбка!" : Wish.Kind == FLAG ? "Дальше флажка! Ничего себе!" : n >= 9 ? "Он и не думал тонуть! " + n + " " + Times(n) + "!" : "Ура! " + n + " " + Times(n) + "!";
            if (Math.Abs(Now.Tilt) > FLOPS) return "Бульк! Отпускайте, когда камешек лежит ровно."; if (Wish.Kind == COUNT) return n == 0 ? "Бульк! Бывает. Попробуйте ещё." : Math.Abs(Now.Tilt) > .5 ? "Прыгнул " + n + " " + Times(n) + ". Ровнее камешек, и будет больше!" : Now.Power < .6 ? "Прыгнул " + n + " " + Times(n) + ". Оттяните сильнее!" : "Прыгнул " + n + " " + Times(n) + ". Почти!"; return AGAIN[Wish.Kind];
        }

        // ---- time
        void Next() { if (Granted) { Granted = false; Ask(); } Record = false; Now = null; St = "hold"; T = 0; }
        public void Update(double dt)
        {
            T += dt; if (St == "swing" && T >= SWINGS) { St = "fly"; T -= SWINGS; Casts++; Lets?.Invoke(); }
            if (St == "fly") { while (told < Now.Path.Count && T >= Now.Path[told].At + Now.Path[told].T) { var h = Now.Path[told++]; if (h.Rings) Bells?.Invoke(h); else if (h.Sinks) Sinks?.Invoke(h); else Hops?.Invoke(h); } if (told >= Now.Path.Count) { St = "rest"; T = 0; Granted = Meets(Now); Record = Now.Count > Best; if (Record) Best = Now.Count; if (Granted) Met++; Ends?.Invoke(Granted); } }
            if (St == "rest" && T > (Granted ? RESTS + .9 : RESTS)) { St = "take"; T = 0; } if (St == "take" && T > TAKES) Next();
        }
        public int Hopped => Now == null || St == "swing" ? 0 : Math.Min(Now.Count, told);
    }

    // what the player has thrown so far: throws, the longest row of hops, wishes granted; the stones come from these
    public sealed class Skimbook
    {
        public int Throws, Best, Met; public static int Finds(int met) { int n = 0; foreach (int k in Skimming.FOUNDAT) if (met >= k) n++; return n; } public int Kinds => Throws == 0 && Met == 0 ? 0 : Finds(Met); public bool Has(int kind) => kind >= 0 && kind < Kinds; public static int Left(int met) { foreach (int k in Skimming.FOUNDAT) if (k > met) return k - met; return 0; }
        public string Saved => Throws + "." + Best + "." + Met;
        public static Skimbook Read(string s) { var b = new Skimbook(); var q = (s ?? "").Split('.'); if (q.Length != 3 || !int.TryParse(q[0], out int a) || !int.TryParse(q[1], out int c) || !int.TryParse(q[2], out int d) || a < 0 || c < 0 || d < 0) return b; b.Throws = a; b.Best = Math.Min(c, Skimming.LONGEST); b.Met = d; return b; }
    }
}
