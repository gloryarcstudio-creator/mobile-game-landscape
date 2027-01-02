// Step U1276: one plays with a dog of the village (scene: Core/Wooflife, models: Core/Woofware, Runtime/WoofPanel). One throws a stick and it brings it back; and it learns tricks: one says what it is to do, and if it did the right thing one strokes it at once. Then it knows
// it better the next time. At first it often does not understand, or does something else it knows. It never forgets, and nothing is lost by a wrong try: after two of them it always gets it right.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace TerraMir.Core
{
    public sealed class Woofing
    {
        public const int DOGS = 6, PAW = 0, LIE = 1, SPEAK = 2, SPIN = 3, BEG = 4, ROLL = 5, TRICKS = 6, PUZZLED = 6; public const double HOPE = 4.5, PRAISE = .8;      // PUZZLED: it does not know what is meant; so long it waits for praise, so long one strokes it
        public static readonly string[] NAMES = { "Дай лапу", "Лежать", "Голос", "Кружись", "Служи", "Кувырок" }; static readonly double[] LONG = { 3.0, 3.0, 1.9, 2.2, 3.0, 2.7, 1.9 }, SURE = { .45, .70, .88, 1 };
        public static readonly string[] ABOUT = { "Золотистый и добрый, готов бежать за палкой хоть целый день.", "Чёрный, с рыжими бровками и белой звёздочкой на груди.", "Белая, с рыжим пятном на глазу. Самая хитрая в деревне.", "Серый, с голубыми глазами и острыми ушами, как у волка.", "Коричневый, в белых носочках. Первым узнаёт все новости.", "Кремовый и мягкий. Любит, когда чешут за ухом." };
        readonly Random dice; public readonly int Dog; public readonly Woofbook.Pal Mine; public Woofing(int dog, Woofbook.Pal mine, int seed = 1276) { Dog = dog; Mine = mine; dice = new Random(seed * 31 + dog); }

        public string St = "wait"; public double T, Hope, Petted, Joy, Idle; public int Asked = -1, Does = -1, Misses, Last = -1;      // wait, trick; what was asked, what it does; so often in a row it was wrong
        public bool Right => Does >= 0 && Does == Asked; public double Long => Does < 0 ? 0 : LONG[Does]; public Action Praised, Begun, Over;
        // one says a trick; false: it is busy
        public bool Ask(int trick)
        {
            if (St != "wait" || trick < 0 || trick >= TRICKS) return false; Asked = trick; Petted = 0; Idle = 0; int k = Mine.Know[trick]; bool right = Misses >= 2 || dice.NextDouble() < SURE[k]; if (right) { Does = trick; Misses = 0; } else { Misses++; Does = PUZZLED; var others = new List<int>(); for (int q = 0; q < TRICKS; q++) if (q != trick && Mine.Know[q] > 0) others.Add(q); if (others.Count > 0 && dice.NextDouble() < .55) Does = others[dice.Next(others.Count)]; }
            St = "trick"; T = 0; Hope = 0; Last = trick; Begun?.Invoke(); return true;
        }
        // a hand strokes it so long
        public void Stroke(double dt)
        {
            Idle = 0; Joy = Math.Min(1, Joy + dt * .5); if (Hope <= 0 || Asked < 0) return; Petted += dt; if (Petted < PRAISE) return; Hope = 0; int k = Asked; Asked = -1; if (Does != k) return; Mine.Know[k] = Math.Min(Woofbook.STARS, Mine.Know[k] + 1); Praised?.Invoke();
        }
        public void Update(double dt)
        {
            T += dt; Idle += dt; Joy = Math.Max(0, Joy - dt * .06); if (St == "trick" && T >= Long) { St = "wait"; T = 0; Hope = Right ? HOPE : 0; Petted = 0; if (!Right) Asked = -1; Over?.Invoke(); } else if (St == "wait" && Hope > 0 && (Hope -= dt) <= 0) { Hope = 0; Asked = -1; }
        }
        // what stands on the card
        public string Tells(string name, bool knows)
        {
            if (St == "trick") return Right ? "«" + NAMES[Asked] + "!» " + (T < .7 ? "Слушает…" : "Получается!") : T < .7 ? "Слушает…" : Does == PUZZLED ? name + " пока не понимает" : name + " делает «" + NAMES[Does] + "»"; if (Hope > 0) return Right && Mine.Know[Asked] >= Woofbook.STARS ? "Вот умница! Погладьте" : "Правильно! Скорее погладьте: так запомнит"; if (Misses > 0 && T < 3) return "Не вышло. Попробуйте ещё раз";
            return !knows ? "Бросьте палочку: возьмите её и взмахните вверх" : Mine.Learnt == 0 ? "Скажите, что сделать, и похвалите, если получилось" : Mine.Learnt == TRICKS ? Mine.Shows > 0 ? "Знает все трюки!" : "Знает все трюки! Пора устроить цирк" : Woofshow.Able(Mine) && Mine.Shows == 0 ? "Знает трюков: " + Mine.Learnt + ". Можно устроить цирк!" : "Знает трюков: " + Mine.Learnt + " из " + TRICKS;
        }
    }

    // what each dog has learnt: PlayerPrefs TerraMir.Dogs
    public sealed class Woofbook
    {
        public const int STARS = 3; public sealed class Pal { public readonly int[] Know = new int[Woofing.TRICKS]; public int Throws, Catches, Shows; public int Learnt { get { int n = 0; foreach (int k in Know) if (k >= STARS) n++; return n; } } public bool Met => Throws > 0 || Begun; public bool Begun { get { foreach (int k in Know) if (k > 0) return true; return false; } } }
        public readonly Pal[] Of = new Pal[Woofing.DOGS]; public Woofbook() { for (int k = 0; k < Of.Length; k++) Of[k] = new Pal(); } public int Tricks { get { int n = 0; foreach (var p in Of) n += p.Learnt; return n; } } public int Friends { get { int n = 0; foreach (var p in Of) if (p.Met) n++; return n; } } public int Throws { get { int n = 0; foreach (var p in Of) n += p.Throws; return n; } } public int Shows { get { int n = 0; foreach (var p in Of) n += p.Shows; return n; } }
        public string Saved { get { var all = new List<string>(); foreach (var p in Of) all.Add(string.Join(".", string.Concat(Array.ConvertAll(p.Know, k => k.ToString(CultureInfo.InvariantCulture))), p.Throws.ToString(CultureInfo.InvariantCulture), p.Catches.ToString(CultureInfo.InvariantCulture)) + (p.Shows > 0 ? "." + p.Shows.ToString(CultureInfo.InvariantCulture) : "")); return string.Join("/", all); } }
        public static Woofbook Read(string s)
        {
            var b = new Woofbook(); if (string.IsNullOrEmpty(s)) return b; var all = s.Split('/'); for (int k = 0; k < all.Length && k < b.Of.Length; k++) { var q = all[k].Split('.'); if (q.Length < 3 || q[0].Length != Woofing.TRICKS || !int.TryParse(q[1], NumberStyles.None, CultureInfo.InvariantCulture, out int throws) || !int.TryParse(q[2], NumberStyles.None, CultureInfo.InvariantCulture, out int catches)) continue; var p = b.Of[k]; for (int i = 0; i < Woofing.TRICKS; i++) p.Know[i] = Math.Max(0, Math.Min(STARS, q[0][i] - '0')); p.Throws = throws; p.Catches = Math.Min(catches, throws); if (q.Length > 3 && int.TryParse(q[3], NumberStyles.None, CultureInfo.InvariantCulture, out int shows)) p.Shows = shows; } return b;
        }
    }

    // a hand on a fur: how hard it lies, where, which way it goes; and where it was just now. In the frame of the whole animal
    public sealed class Furhand
    {
        public double Hand, Wake; public readonly double[] At = { 0, .2, .3 }, Way = new double[3], WakeAt = { 0, .2, .3 }, WakeWay = new double[3];
        // it lies at x, y, z now and came so far (vx, vy, vz)
        public void Go(double x, double y, double z, double vx, double vy, double vz)
        {
            double gone = Math.Sqrt(vx * vx + vy * vy + vz * vz); if (gone > 1e-5) { double k = Math.Min(1, gone * 90); Way[0] += (vx / gone - Way[0]) * k; Way[1] += (vy / gone - Way[1]) * k; Way[2] += (vz / gone - Way[2]) * k; }
            if (Hand > .2) { double wx = x - WakeAt[0], wy = y - WakeAt[1], wz = z - WakeAt[2]; if (wx * wx + wy * wy + wz * wz > .030 * .030) { for (int q = 0; q < 3; q++) { WakeAt[q] += (At[q] - WakeAt[q]) * .5; WakeWay[q] = Way[q]; } Wake = Math.Min(.8, Wake + .3); } } else { Wake = 0; WakeAt[0] = x; WakeAt[1] = y; WakeAt[2] = z; } At[0] = x; At[1] = y; At[2] = z;
        }
        public void Update(bool on, double dt) { Hand += ((on ? 1 : 0) - Hand) * Math.Min(1, dt * (on ? 12 : 5)); Wake = Math.Max(0, Wake - dt * 1.5); }
    }
}
