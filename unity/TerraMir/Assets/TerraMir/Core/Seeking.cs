// Step U1278: hide-and-seek with the children of the village (scene: Core/Seeklife, Runtime/SeekPanel). One counts to five with the eyes shut; meanwhile each of them slips into or behind something in the village. Then one looks for them on the map, as it
// was built: now and then a lid rises, a bush takes a step, somebody giggles. There is no hurry and nothing is lost; who cannot find them calls, and the nearest one answers.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace TerraMir.Core
{
    public sealed class Seeking
    {
        public const int KINDS = 8, COUNTS = 5; public const double MEETS = 2.6, EACH = .95, GOES = 1.1, ANSWERS = 3.2, CALMS = 2.5, GLAD = 1.6;      // seconds: they stand together first; for each number; «я иду искать»; a call is answered so long; between two calls; until the last one has been laughed at
        // what they hide in: its name, where somebody was, what is told of it, what stands on the shelf as long as it has not been found
        public sealed class Place { public string Name, In, Says, Hint; }
        public static readonly Place[] PLACES =
        {
            new Place { Name = "Бочка", In = "в бочке", Says = "Внутри пахнет огурцами, и крышка сама себя приподнимает.", Hint = "У неё иногда подпрыгивает крышка." },
            new Place { Name = "Куст с ножками", In = "под кустом", Says = "Единственный куст, который сам переходит дорожку.", Hint = "Вчера он рос немного левее." },
            new Place { Name = "Копна", In = "в сене", Says = "Сено щекочет нос. Поэтому копна чихает.", Hint = "Сено не чихает. Обычно." },
            new Place { Name = "Пугало", In = "вместо пугала", Says = "Вороны поверили. Одна даже поделилась семечкой.", Hint = "Стоит, раскинув руки, и старается не моргать." },
            new Place { Name = "Простыня", In = "за простынёй", Says = "У бельевой верёвки выросли ноги и любопытный нос.", Hint = "Бельё сохнет молча. Это хихикает." },
            new Place { Name = "Ящик", In = "под ящиком", Says = "Рыбный ящик с окошком: в нём можно гулять по посёлку.", Hint = "Ящик, который дышит." },
            new Place { Name = "Мухомор", In = "под мухомором", Says = "Грибов ростом с ребёнка не бывает. Почти.", Hint = "Такой большой вырос за одну минуту." },
            new Place { Name = "Лодочка", In = "под лодкой", Says = "Килем вверх плавать нельзя, зато прятаться удобно.", Hint = "Из-под неё торчат сапоги." },
        };
        public static readonly string[] RHYME = { "Раз", "Два", "Три", "Четыре", "Пять" };

        // one child: K: which one, Kind: where it hides; T: since it was found; Tell: how far it shows itself just now, 0 … 1; Calls: so long it still answers
        public sealed class Child { public int K, Kind; public bool Found; public double T, Tell, Next, Calls; internal double tell = -1; }
        public readonly List<Child> Children = new List<Child>(); public string St = "meet"; public double T, Clock; public int Said, Calls, Peeped; public bool Peeps; public Action<string, Child> Heard; readonly Random dice; double calm;      // Said: so many numbers; Calls: how often one has called; Peeps: the finger lifts the hand from the eyes
        public Seeking(IReadOnlyList<Child> children, int seed = 1278) { dice = new Random(seed); foreach (var c in children) { c.Next = 3 + 4 * dice.NextDouble(); Children.Add(c); } }
        public int Found { get { int n = 0; foreach (var c in Children) if (c.Found) n++; return n; } } public int All => Children.Count; public bool Over => St == "over"; public bool Seeks => St == "seek"; public bool Calm => calm <= 0;
        // the eyes are shut, 0 … 1
        public double Shut { get { double k = St == "count" ? Math.Min(1, T / .55) : St == "opens" ? Math.Max(0, 1 - Math.Max(0, T - GOES + .35) / .7) : 0; return k; } }

        public void Update(double dt)
        {
            Clock += dt; calm = Math.Max(0, calm - dt); switch (St)
            {
                case "meet": T += dt; if (T > MEETS) { St = "count"; T = 0; Said = 0; Heard?.Invoke("shut", null); } break;
                case "count": if (Peeps) { if (T > .6 && ++Peeped == 1) Heard?.Invoke("peeps", null); break; } Peeped = 0; T += dt; { int n = Math.Min(COUNTS, (int)((T - .7) / EACH) + 1); if (T > .7 && n > Said) { Said = n; Heard?.Invoke("number", null); } if (T > .7 + COUNTS * EACH) { St = "opens"; T = 0; Peeps = false; Heard?.Invoke("opens", null); } } break;
                case "opens": T += dt; if (T > GOES + .4) { St = "seek"; T = 0; } break;
                case "seek": T += dt; if (Found == All) { double last = 99; foreach (var c in Children) last = Math.Min(last, c.T); if (last > GLAD) { St = "over"; T = 0; Heard?.Invoke("over", null); } } break;
                default: T += dt; break;
            }
            if (St is "meet" or "count") return; foreach (var c in Children)
            {
                if (c.Found) { c.T += dt; c.Tell = 0; continue; } c.Calls = Math.Max(0, c.Calls - dt); if (c.tell >= 0) { c.tell += dt / LASTS; if (c.tell >= 1) { c.tell = -1; c.Next = 3.4 + 4.2 * dice.NextDouble(); } } else if ((c.Next -= dt) <= 0) { c.tell = 0; Heard?.Invoke("tells", c); } double q = c.tell < 0 ? 0 : c.tell; c.Tell = q <= 0 ? 0 : Math.Min(1, Math.Min(q / .22, (1 - q) / .22)); c.Tell = c.Tell * c.Tell * (3 - 2 * c.Tell);
            }
        }
        public const double LASTS = 1.9;
        public bool Find(Child c) { if (St != "seek" && St != "opens" || c == null || c.Found || !Children.Contains(c)) return false; c.Found = true; c.T = 0; c.Calls = 0; Heard?.Invoke("found", c); return true; }
        // one calls: this one answers and shows itself at once
        public bool Call(Child c) { if (St != "seek" || calm > 0 || c == null || c.Found) return false; calm = CALMS; Calls++; c.Calls = ANSWERS; c.tell = 0; Heard?.Invoke("answers", c); return true; }
        public static string Many(int n) => n == 1 ? "одного" : n == 2 ? "двоих" : n == 3 ? "троих" : n == 4 ? "четверых" : "пятерых";
        public string Tells() => St switch { "meet" => "Считайте до пяти, а мы спрячемся", "count" => "", "opens" => "", "over" => "Нашлись все", _ => All - Found == 0 ? "Нашлись все" : Found == 0 ? "Ищем " + Many(All) + ". Двигайте и поворачивайте карту" : "Осталось найти " + Many(All - Found) };
    }

    // where they have been found: PlayerPrefs TerraMir.Seek
    public sealed class Seekbook
    {
        public int Rounds, Finds; public readonly int[] Times = new int[Seeking.KINDS]; public int Found { get { int n = 0; foreach (int k in Times) if (k > 0) n++; return n; } } public int Most => Rounds == 0 ? 3 : Rounds < 3 ? 4 : 5; public double Far => Rounds == 0 ? 9 : Rounds < 3 ? 12 : 16;      // so many hide at most, so far off (cells)
        // which of the hiding places are taken: first those where nobody has been found yet
        public List<int> Order(Func<double> rand) { var all = new List<int>(); var key = new double[Seeking.KINDS]; for (int k = 0; k < key.Length; k++) { all.Add(k); key[k] = Math.Min(6, Times[k]) + rand() * 1.6; } all.Sort((a, b) => key[a].CompareTo(key[b])); return all; }
        public void Came(int kind) { if (kind < 0 || kind >= Times.Length) return; Times[kind]++; Finds++; }
        public string Saved => Rounds.ToString(CultureInfo.InvariantCulture) + "." + string.Join(".", Array.ConvertAll(Times, k => k.ToString(CultureInfo.InvariantCulture)));
        public static Seekbook Read(string s) { var b = new Seekbook(); var q = (s ?? "").Split('.'); if (q.Length != 1 + Seeking.KINDS) return b; var n = new int[q.Length]; for (int k = 0; k < q.Length; k++) if (!int.TryParse(q[k], NumberStyles.None, CultureInfo.InvariantCulture, out n[k])) return b; b.Rounds = n[0]; for (int k = 0; k < Seeking.KINDS; k++) { b.Times[k] = n[k + 1]; b.Finds += n[k + 1]; } return b; }
    }
}
