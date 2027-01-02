// Step U1271: «Салют над заливом», the rules of an evening. The player picks a shell and a colour and touches the sky; the rocket goes up from the raft and opens there. Those who look on wish for something, one after the other; when
// six wishes have come true the great finale is ready. Every evening with a finale brings one more shell, until all ten are there. Nothing is paid for it. The neighbours on the shore: Core/Skyfirelife, the sparks: Core/Rockets, Runtime/SkyfirePanel.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Skyfire
    {
        public const int KINDS = 10, FIRST = 6, WISHES = 6, AIRBORNE = 6, GOLD = 1; public const double FLIES = 1.05, AGAIN = .26, REST = 2.4, WIDE = 6.4, LOW = 2.4, HIGH = 8.2, GRAND = 9.4;      // the shells there are and those of the first evening; seconds: how long a rocket climbs, between two of them, between two wishes, the finale; where they open, over the water
        public static readonly string[] NAMES = { "Шар", "Ива", "Кольцо", "Хлопушка", "Пальма", "Сердце", "Звезда", "Цветок", "Бабочка", "Рыбка" }, WHOM = { "шар", "иву", "кольцо", "хлопушку", "пальму", "сердце", "звезду", "цветок", "бабочку", "рыбку" };
        static readonly int[] GENDER = { 0, 1, 2, 1, 1, 2, 1, 0, 1, 1 }; static readonly string[][] DYED = { new[] { "красный", "красную", "красное" }, new[] { "золотой", "золотую", "золотое" }, new[] { "голубой", "голубую", "голубое" }, new[] { "зелёный", "зелёную", "зелёное" }, new[] { "розовый", "розовую", "розовое" }, new[] { "лиловый", "лиловую", "лиловое" } };      // in the order of Salute.Cols
        public static readonly string[] COLOURS = { "Красный", "Золотой", "Голубой", "Зелёный", "Розовый", "Лиловый" }; public static readonly Salute.Shell[] SHELLS = { Salute.Shell.Ball, Salute.Shell.Willow, Salute.Shell.Ring, Salute.Shell.Crackle, Salute.Shell.Palm, Salute.Shell.Heart, Salute.Shell.Star, Salute.Shell.Flower, Salute.Shell.Butterfly, Salute.Shell.Fish };
        static readonly string[] ASKS = { "Вот бы {0}!", "А теперь {0}!", "Можно {0}?", "Покажите {0}!", "Хочу {0}!" };

        // a rocket: what opens, in which colours, where (u along the shore, y over the water), its age, which tube it leaves
        public sealed class Shot { public int Kind, Tint, Other, Tube; public double U, Y, T; public bool Finale; }
        public readonly List<Shot> Air = new List<Shot>(); public int Wish = -1, Dye = -1, Who, Granted, Fired, Missed; public readonly int Open; public string St { get; private set; } = "wish"; public double T, Since; string asks = ""; readonly Func<double> rand; readonly int fresh; readonly List<Shot> plan = new List<Shot>(); int tube, was = -1; double again;      // fresh: the shell that is new tonight, −1: none
        public Action<Shot> Leaves, Opens; public Action Grants, Ends; public Func<int> Crowd = () => 1;

        public Skyfire(int evenings, Func<double> rand) { this.rand = rand; Open = Kinds(evenings); fresh = evenings > 0 && evenings <= KINDS - FIRST ? Open - 1 : -1; Asks(); }
        public static int Kinds(int evenings) => Math.Min(KINDS, FIRST + Math.Max(0, evenings)); public int Fresh => fresh;
        static int Die(Func<double> rand, int n) => Math.Min(n - 1, (int)(rand() * n));
        void Asks()
        {
            if (Granted == 1 && fresh >= 0) Wish = fresh; else do Wish = Die(rand, Open); while (Wish == was || Granted == 0 && Wish == fresh); was = Wish; Dye = Wish == 1 || rand() < .4 ? -1 : Die(rand, Salute.Cols.Length); Who = Die(rand, Math.Max(1, Crowd())); Missed = 0; Since = 0;
            asks = string.Format(ASKS[Die(rand, ASKS.Length)], Called(Wish, Dye));
        }
        public static string Called(int kind, int dye) => dye < 0 || kind == 1 ? kind == 1 ? "золотую иву" : WHOM[kind] : DYED[dye][GENDER[kind]] + " " + WHOM[kind];
        public bool Asking => St == "wish" && Wish >= 0; public string Words => Asking ? asks : "";
        public bool Fits(Shot s) => Asking && !s.Finale && s.Kind == Wish && (Dye < 0 || s.Tint == Dye);

        // the player touches the sky there
        public bool Fire(int kind, int tint, double u, double y)
        {
            if (St == "finale" || again > 0 || kind < 0 || kind >= Open || Air.Count >= AIRBORNE) return false; again = AGAIN; Fired++; Send(new Shot { Kind = kind, Tint = kind == 1 ? GOLD : tint, Other = (tint + 1 + Die(rand, Salute.Cols.Length - 1)) % Salute.Cols.Length, U = Math.Max(-WIDE, Math.Min(WIDE, u)), Y = Math.Max(LOW, Math.Min(HIGH, y)) }); return true;
        }
        void Send(Shot s) { s.Tube = tube = (tube + 1) % 5; s.T = 0; Air.Add(s); Leaves?.Invoke(s); }

        // the great finale: T holds here when each one leaves
        public bool Finale()
        {
            if (St != "last") return false; St = "finale"; T = 0; plan.Clear(); void Add(double at, int kind, int tint, double u, double y) => plan.Add(new Shot { Kind = kind, Tint = kind == 1 ? GOLD : tint, Other = (tint + 2) % Salute.Cols.Length, U = u, Y = y, T = at, Finale = true });
            void Both(double at, int kind, int tint, double u, double y) { Add(at, kind, tint, -u, y); Add(at + .06, kind, tint, u, y); }
            // rings at the sides, balls above them, a heart; then the pictures, a row of golden willows from one side to the other, and everything at once
            Both(.1, 2, 2, 4.8, 4.4); Both(.7, 0, 0, 2.6, 6.2); Both(1.2, 3, 1, 5.6, 5.6); Add(1.8, 5, 4, 0, 5.4); Both(2.3, 4, 3, 3.6, 5.0); Both(2.8, 2, 5, 5.4, 6.8); int k = 6; foreach (double u in new[] { -3.0, 3.0 }) { Add(3.4, k < Open ? k : 0, k == 6 ? GOLD : 4, u, 6.2); k++; } Add(4.0, Open > 8 ? 8 : 5, 5, 0, 6.6); Both(4.3, 4, 2, 5.2, 4.2);
            for (int n = 0; n < 6; n++) Add(4.9 + .15 * n, 1, GOLD, -5.5 + 2.2 * n, 6.8); Both(6.1, 3, 1, 1.9, 4.2); Both(6.4, 0, 3, 4.6, 4.6); Both(6.8, 0, 5, 3.4, 7.0); Both(7.1, 2, GOLD, 5.6, 6.6); Add(7.3, 2, 2, 0, 6.8); Add(7.4, 0, 0, 0, 6.8); Both(7.7, 3, 1, 3.2, 5.2); Add(7.9, 1, GOLD, 0, 7.6); Both(8.0, 1, GOLD, 2.6, 7.2); return true;
        }

        public void Update(double dt)
        {
            T += dt; Since += dt; if (again > 0) again -= dt; for (int k = Air.Count - 1; k >= 0; k--) { var s = Air[k]; if ((s.T += dt) < FLIES) continue; Air.RemoveAt(k); Opens?.Invoke(s); Judges(s); }
            if (St == "finale") { for (int k = 0; k < plan.Count; k++) if (plan[k].T <= T) { var s = plan[k]; plan.RemoveAt(k--); Send(s); } if (T > GRAND && plan.Count == 0 && Air.Count == 0) { St = "done"; T = 0; Ends?.Invoke(); } return; }
            if (St == "wish" && Wish < 0 && Since > REST) { if (Granted >= WISHES) { St = "last"; T = 0; } else Asks(); }
        }
        void Judges(Shot s) { if (s.Finale) return; if (Fits(s)) { Granted++; Wish = -1; Dye = -1; Since = 0; Grants?.Invoke(); } else if (Asking) Missed++; }

        public string Tells() => St == "last" ? "Все желания сбылись. Пора запускать большой финал!" : St == "finale" ? "Большой финал!" : St == "done" ? Open < KINDS ? "Какой вечер! К следующему салюту готовят новый заряд: " + NAMES[Open].ToLowerInvariant() : "Какой вечер! Таких огней над заливом ещё не было" : !Asking ? "Сбылось! Исполнено желаний: " + Granted + " из " + WISHES : asks;
    }

    // the evenings so far: finales, wishes that came true, rockets
    public sealed class Skybook
    {
        public int Evenings, Wishes, Rockets; public string Saved => Evenings + "." + Wishes + "." + Rockets;
        public static Skybook Read(string s) { var b = new Skybook(); var q = (s ?? "").Split('.'); int N(int k) => k < q.Length && int.TryParse(q[k], out int n) && n > 0 && n < 1000000 ? n : 0; b.Evenings = N(0); b.Wishes = N(1); b.Rockets = N(2); return b; }
    }
}
