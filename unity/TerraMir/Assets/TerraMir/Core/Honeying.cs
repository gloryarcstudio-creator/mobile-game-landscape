// Step U1273: honey from a beehive, with a neighbour (scene: Core/Honeylife, models: Core/Honeyware, Runtime/HoneyPanel). First the bees are calmed with smoke, then a comb is taken out, its wax is cut off with a warm knife, and it goes into the
// drum: who turns the crank fills the jar. What the honey is like depends on what blooms round about the hive, as far as its bees fly (Core/Bees): eight kinds, and other flowers beside it give another one.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Honeying
    {
        public const int KINDS = 8, BEES = 14, COLS = 15, ROWS = 11, CELLS = COLS * ROWS, PUFFS = 26, REACH = 3; public const double PITCH = .0166, STEEP = PITCH * .8660254, BLADE = .0255, LIFTS = 3.0, CARRIES = 2.6, TIES = 1.5, TURNS = 9;      // the comb: cells in a row, rows, how far apart; how far beside the middle of the knife it still cuts; seconds: the comb is taken out, goes into the drum, the jar is tied; so many turns fill the jar
        public static readonly string[] NAMES = { "Луговой мёд", "Цветочный мёд", "Подсолнечный мёд", "Яблоневый мёд", "Вишнёвый мёд", "Розовый мёд", "Рябиновый мёд", "Лесной мёд" }, BLOOMS = { "луговые травы", "клумбы", "подсолнухи", "яблони", "вишни", "розы на арке", "рябины", "лесные деревья" };
        public static readonly string[] LINES =
        {
            "Тёплый и душистый, как полдень на лугу", "В нём понемногу от каждой клумбы", "Яркий, как сам подсолнух, и застывает первым", "Почти прозрачный и самый нежный", "Чуть терпкий, с ноткой вишнёвой косточки", "Розоватый, пахнет летним вечером", "Красноватый и с лёгкой горчинкой", "Самый тёмный: в нём смола, хвоя и малина"
        };
        public static readonly string[] HINTS = { "Поставьте улей там, где вокруг только луг", "Поставьте рядом с ульем клумбы", "Посадите рядом с ульем подсолнухи", "Посадите рядом с ульем яблони", "Посадите рядом с ульем цветущие деревья", "Поставьте рядом с ульем цветочную арку", "Посадите рядом с ульем рябины", "Поставьте улей среди деревьев" };
        static readonly int[] DYES = { 0xf0a818, 0xf6bd3c, 0xffc60a, 0xf3cc70, 0xd8741c, 0xe88352, 0xb04a16, 0x6a3208 };
        public static double[] Dye(int kind) => Evening.Lin(DYES[kind]); public static int Hex(int kind) => DYES[kind];

        // ---- what blooms about a hive
        static readonly double[] WORTH = { 0, 1, 1.5, 1.5, 1.5, 1.6, 1.5, .34 }; public const double MEADOW = .9;
        public static int Gives(int obj) => obj == 10 || obj == 31 || obj == 55 ? 1 : obj == 40 ? 2 : obj == 56 || obj == Flora.T_ORCHARD ? 3 : obj == 16 ? 4 : obj == 24 ? 5 : obj == 52 ? 6 : obj == Flora.T_TREE || obj == Flora.T_BUSH || obj == Flora.T_BUSH_EMPTY || obj == 43 ? 7 : 0;
        public static int Blooms(LandShape land, int hive)
        {
            var sum = new double[KINDS]; sum[0] = MEADOW; int i = hive % land.W, j = hive / land.W; for (int y = j - REACH; y <= j + REACH; y++) for (int x = i - REACH; x <= i + REACH; x++) if (land.Inb(x, y)) { int k = Gives(land.Obj[land.Idx(x, y)]); if (k > 0) sum[k] += WORTH[k]; } int best = 0; for (int k = 1; k < KINDS; k++) if (sum[k] > sum[best]) best = k; return best;
        }

        // ---- the bees: round about the hive, or sitting on it; the place in the hive's frame: to the right, up, to the front
        public sealed class Bee { public double Calm, Angle, Speed, Wide, High, Ph, X, Y, Z, Sits, Seat, Rise, Yaw; public bool Sat => Calm >= 1; }
        public readonly Bee[] Bees = new Bee[BEES]; public int Calmed { get { int n = 0; foreach (var b in Bees) if (b.Sat) n++; return n; } }
        public sealed class Puff { public double X, Y, T = 9, Ph; } public readonly Puff[] Puffs = new Puff[PUFFS]; int nextPuff; double puffs, smoked; public const double LASTS = 1.5; public double Ax = .16, Ay = .34; public bool Smoking { get; private set; }      // where the smoke goes: to the right of the hive's middle, up
        public static double Girth(double t) => .045 + .075 * Math.Min(1, t / LASTS);

        public readonly int Kind; public string St { get; private set; } = "smoke"; public double T { get; private set; } readonly Func<double> rand; double idle;
        public readonly double[] Gone = new double[CELLS]; public int Open { get; private set; } public double Nx { get; private set; } = .16; public double Ny { get; private set; } = .02; public bool Cutting { get; private set; } public double Slant { get; private set; } public double Roll { get; private set; } public double Heap { get; private set; } double rollT;      // Gone: 0 a cell has its wax yet, else how long ago it was cut; the knife on the comb; the wax that lies on it, 0 … 1, and that which fell into the tray
        public double Angle { get; private set; } public double Speed { get; private set; } public double Level { get; private set; } double? hand; double wants;      // the crank; the honey in the jar
        public double Flow => St == "spin" ? Ease(Math.Abs(Speed) / 5.5) * (Level >= 1 ? 0 : 1) : 0; public double Tied => St == "tie" ? Ease(T / TIES) : St == "done" ? 1 : 0;
        public Action Settled, Cut, Dropped, Ready, Taken, Hung, Dry;      // a bee sits down; wax is cut; a roll of it falls into the tray; the jar is done; the comb comes out, stands on the table, goes into the drum

        public Honeying(int kind, Func<double> rand)
        {
            Kind = ((kind % KINDS) + KINDS) % KINDS; this.rand = rand; for (int k = 0; k < BEES; k++) { Bees[k] = new Bee { Angle = rand() * 6.28, Speed = (2.0 + 1.6 * rand()) * (rand() < .5 ? -1 : 1), Wide = .19 + .12 * rand(), High = .24 + .32 * rand(), Ph = rand() * 6.28, Seat = -1.15 + 2.3 * (k + .5) / BEES, Rise = .275 + .205 * rand(), Yaw = rand() * 6.28 }; Fly(Bees[k], 0); } for (int k = 0; k < PUFFS; k++) Puffs[k] = new Puff();
        }
        static double Ease(double k) { k = Math.Max(0, Math.Min(1, k)); return k * k * (3 - 2 * k); }
        void Turn(string st) { St = st; T = 0; idle = 0; Cutting = false; hand = null; }

        // ---- the finger: where the smoke goes, null: it is lifted; along the comb; round the crank
        public void Smoke(double? x, double? y) { Smoking = St == "smoke" && x.HasValue; if (!Smoking) return; Ax = Math.Max(-.34, Math.Min(.34, x.Value)); Ay = Math.Max(.12, Math.Min(.66, y.Value)); idle = 0; }
        public static void Cell(int k, out double x, out double y) { int row = k / COLS, col = k % COLS; x = (col - (COLS - 1) / 2.0 + (row % 2 == 0 ? -.25 : .25)) * PITCH; y = ((ROWS - 1) / 2.0 - row) * STEEP; }
        // along the comb from where the knife is to there; first: the finger is set down, the knife comes without cutting
        public void Slide(double x, double y, bool first)
        {
            if (St != "uncap") return; idle = 0; x = Math.Max(-.150, Math.Min(.150, x)); y = Math.Max(-.090, Math.Min(.090, y)); double ox = first ? x : Nx, oy = first ? y : Ny; Nx = x; Ny = y; Cutting = true; int n = 0; double dx = x - ox, dy = y - oy, l = Math.Sqrt(dx * dx + dy * dy); if (l > .0015) { double a = Math.Atan2(dx, -dy); while (a > Math.PI / 2) a -= Math.PI; while (a <= -Math.PI / 2) a += Math.PI; Slant += (Math.Max(-1, Math.Min(1, a)) - Slant) * Math.Min(1, l / .05); }
            for (int k = 0; k < CELLS; k++) { if (Gone[k] > 0) continue; Cell(k, out double cx, out double cy); double q = l < 1e-9 ? 0 : Math.Max(0, Math.Min(1, ((cx - ox) * dx + (cy - oy) * dy) / (l * l))), ex = cx - ox - dx * q, ey = cy - oy - dy * q; if (ex * ex + ey * ey < BLADE * BLADE) { Off(k); n++; } }
            if (n > 0) { Cut?.Invoke(); Roll = Math.Min(1, Roll + n / 26.0); rollT = 0; if (Roll >= 1) Drop(); } if (CELLS - Open <= CELLS * .05) for (int k = 0; k < CELLS; k++) if (Gone[k] <= 0) Off(k);
        }
        public void Lift1() { Cutting = false; }
        void Off(int k) { Gone[k] = 1e-3; Open++; } void Drop() { if (Roll <= 0) return; Heap = Math.Min(1, Heap + Roll / 6.5); Roll = 0; Dropped?.Invoke(); }
        // the finger on the crank: at this angle now; null: it lets go
        public void Crank(double? a)
        {
            if (St != "spin" || a == null) { hand = null; return; } idle = 0; if (hand is double was) { double d = a.Value - was; while (d > Math.PI) d -= 2 * Math.PI; while (d < -Math.PI) d += 2 * Math.PI; wants += d; } hand = a;
        }
        public bool Hints => (St == "smoke" || St == "uncap" || St == "spin") && idle > 5;
        // where the knife would still find wax, for the hint
        public bool Left(out double x, out double y) { x = y = 0; int best = -1, most = 0; for (int k = 0; k < CELLS; k++) { if (Gone[k] > 0) continue; int n = 0; for (int d = -2; d <= 2; d++) { int q = k + d; if (q >= 0 && q < CELLS && q / COLS == k / COLS && Gone[q] <= 0) n++; q = k + d * COLS; if (q >= 0 && q < CELLS && Gone[q] <= 0) n++; } if (n > most) { most = n; best = k; } } if (best < 0) return false; Cell(best, out x, out y); return true; }

        void Fly(Bee b, double dt)
        {
            b.Angle += b.Speed * dt; double w = b.Wide * (1 + .18 * Math.Sin(b.Angle * 2.3 + b.Ph)), x = w * Math.Cos(b.Angle), z = w * .85 * Math.Sin(b.Angle) + .03, y = b.High + .05 * Math.Sin(b.Angle * 1.7 + b.Ph * 2); if (b.Sat) b.Sits = Math.Min(1, b.Sits + dt / .9); double k = Ease(b.Sits), sx, sy, sz; Seat(b, out sx, out sy, out sz); double ox = b.X, oz = b.Z; b.X = x + (sx - x) * k; b.Y = y + (sy - y) * k; b.Z = z + (sz - z) * k; if (k < .98 && (Math.Abs(b.X - ox) > 1e-6 || Math.Abs(b.Z - oz) > 1e-6)) b.Yaw = Math.Atan2(b.X - ox, b.Z - oz);
        }
        // the round of straw: how wide it is so high up (Core/Honeyware has the same)
        public static double Skep(double y) { double k = Math.Max(0, Math.Min(1, (y - STOOL) / .320)); return .178 * Math.Sqrt(Math.Max(0, 1 - Math.Pow(k, 2.7))) + .005; } public const double STOOL = .229;
        static void Seat(Bee b, out double x, out double y, out double z) { y = b.Rise; double r = Skep(y) + .006; x = r * Math.Sin(b.Seat); z = r * Math.Cos(b.Seat); }

        public void Update(double dt)
        {
            T += dt; idle += dt; foreach (var b in Bees) Fly(b, dt); foreach (var p in Puffs) if (p.T < LASTS) { p.T += dt; p.Y += .060 * dt; p.X += .020 * Math.Sin(p.Ph + p.T * 2) * dt; } for (int k = 0; k < CELLS; k++) if (Gone[k] > 0 && Gone[k] < 9) Gone[k] += dt; switch (St)
            {
                case "smoke":
                    if (Smoking) { smoked += dt; if ((puffs -= dt) <= 0) { puffs = .085; var p = Puffs[nextPuff++ % PUFFS]; p.X = Ax + .02 * (rand() - .5); p.Y = Ay + .02 * (rand() - .5); p.T = 0; p.Ph = rand() * 6.28; } } else puffs = 0;
                    foreach (var b in Bees) { if (b.Sat) continue; foreach (var p in Puffs) if (p.T < LASTS && (b.X - p.X) * (b.X - p.X) + (b.Y - p.Y) * (b.Y - p.Y) < (Girth(p.T) + .02) * (Girth(p.T) + .02)) { b.Calm += dt * 1.5; if (b.Sat) Settled?.Invoke(); break; } }
                    if (BEES - Calmed is > 0 and < 3 && smoked > 4 || smoked > 14) foreach (var b in Bees) if (!b.Sat) { b.Calm = 1; Settled?.Invoke(); break; } if (Calmed == BEES && T > 1) { bool all = true; foreach (var b in Bees) all &= b.Sits > .6; if (all) { Smoking = false; Turn("lift"); Taken?.Invoke(); } } break;
                case "lift": if (T >= LIFTS) { Turn("uncap"); Hung?.Invoke(); } break;
                case "uncap": if (Roll > 0 && (rollT += dt) > 1.1) Drop(); if (Open >= CELLS && (rollT += dt) > .7) { Drop(); Turn("carry"); Dry?.Invoke(); } break;
                case "carry": if (T >= CARRIES) { Turn("spin"); wants = 0; } break;
                case "spin":
                    double was = Angle; if (Level >= 1) { hand = null; wants = 0; } if (hand != null || Math.Abs(wants) > .02) { double go = wants * (1 - Math.Exp(-dt * 12)), most = 14 * dt; go = Math.Max(-most, Math.Min(most, go)); wants -= go; if (Math.Abs(wants) > 3) wants = Math.Sign(wants) * 3; Angle += go; double v = go / Math.Max(1e-4, dt); Speed += (v - Speed) * (1 - Math.Exp(-dt * (Math.Abs(v) > Math.Abs(Speed) ? 9 : 2.2))); } else { Speed *= Math.Exp(-dt * .9); Angle += Speed * dt; }
                    Level = Math.Min(1, Level + Flow * dt * 5.5 / (TURNS * 2 * Math.PI)); if (Level >= 1 && Math.Abs(Speed *= Math.Exp(-dt * 1.5)) < 2.5) Turn("tie"); break;
                case "tie": Speed *= Math.Exp(-dt * 2); Angle += Speed * dt; if (T >= TIES) { Turn("done"); Ready?.Invoke(); } break;
                case "done": Speed *= Math.Exp(-dt * 2); Angle += Speed * dt; break;
            }
        }
        public double Share => St == "smoke" ? Calmed / (double)BEES : St == "uncap" ? Open / (double)CELLS : St == "spin" ? Level : 0;
        public string Title => St == "done" ? NAMES[Kind] : "Свой мёд";
        public string Tells()
        {
            switch (St)
            {
                case "smoke": return Calmed == 0 && smoked < .2 ? "Ведите дымок пальцем туда, где кружат пчёлы. Вокруг цветут " + BLOOMS[Kind] : Calmed < BEES ? "Пчёлы садятся отдохнуть: " + Calmed + " из " + BEES : "Пчёлы успокоились"; case "lift": return "Пчёлы тихие. Достаём соты";
                case "uncap": return Open == 0 ? "Мёд закрыт воском. Проведите по сотам тёплым ножом" : Open < CELLS ? "Воск снимается завитками: " + (int)Math.Round(100.0 * Open / CELLS) + "%" : "Все соты открыты!"; case "carry": return "Соты едут в медогонку";
                case "spin": return Level < .01 ? "Ведите пальцем по кругу и крутите ручку" : Level >= 1 ? "Баночка полная!" : Flow < .15 ? "Крутите ещё: мёд почти не течёт" : "Мёд течёт в баночку: " + (int)Math.Round(100 * Level) + "%"; case "tie": return "Завязываем баночку"; default: return LINES[Kind];
            }
        }
    }

    // the honey the player has made: how many jars of each
    public sealed class Honeybook
    {
        public readonly int[] Of = new int[Honeying.KINDS]; public int Found { get { int n = 0; foreach (int k in Of) if (k > 0) n++; return n; } } public int Jars { get { int n = 0; foreach (int k in Of) n += k; return n; } }
        public string Saved => string.Join(".", Of); public static Honeybook Read(string s) { var b = new Honeybook(); if (string.IsNullOrEmpty(s)) return b; var all = s.Split('.'); for (int k = 0; k < all.Length && k < b.Of.Length; k++) if (int.TryParse(all[k], out int n) && n > 0 && n < 1000000) b.Of[k] = n; return b; }
        public bool Add(int kind) => Of[kind]++ == 0; public int Missing(int after) { for (int d = 1; d <= Of.Length; d++) { int k = (after + d) % Of.Length; if (Of[k] == 0) return k; } return -1; }
    }
}
