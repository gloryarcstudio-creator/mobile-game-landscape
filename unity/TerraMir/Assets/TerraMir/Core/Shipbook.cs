// Step U1260: the ship that grows on the shipyard's slip: what is done in which order, what is done already, its colours and its name, and those that have left the slip (kept by the phone: EarthTool.SHIPS). When the player
// comes for the first time it is half built, as it always stood there.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Shipbook
    {
        public const int FRAME = 0, PLANK = 1, DECK = 2, PAINT = 3; static readonly int[] MANY = { Skiffs.FRAMES, Skiffs.STRAKES * Skiffs.LENGTHS, Skiffs.DECKS + 1, Skiffs.STRAKES };
        public const int ALL = Skiffs.FRAMES + Skiffs.STRAKES * Skiffs.LENGTHS + Skiffs.DECKS + 1 + Skiffs.STRAKES, BEGUN = Skiffs.FRAMES + 17, KEPT = 12, STROKES = 2;      // BEGUN: what is done at first; KEPT: so many ships are remembered by name; STROKES: of the hammer or the brush for one piece
        public static readonly int[] Order = Planned();      // strake · 3 + plank: the lower ones first, each strake a little behind the one below
        static int[] Planned() { var L = new List<int>(); for (int k = 0; k < Skiffs.STRAKES * Skiffs.LENGTHS; k++) L.Add(k); double At(int k) => k / Skiffs.LENGTHS + 3.2 * (k % Skiffs.LENGTHS); L.Sort((a, b) => At(a).CompareTo(At(b))); return L.ToArray(); }

        public readonly struct Hue { public readonly string Name; public readonly int Rgb; public Hue(string name, int rgb) { Name = name; Rgb = rgb; } }
        public static readonly Hue[] SIDES = { new Hue("Бирюзовый", 0x2b9197), new Hue("Синий", 0x2f5f9e), new Hue("Красный", 0xb5432f), new Hue("Жёлтый", 0xe2a63c), new Hue("Зелёный", 0x5a8f4f), new Hue("Белый", 0xf0e5cb), new Hue("Ореховый", 0x8a5730), new Hue("Сиреневый", 0x7d6aa8) };
        public static readonly Hue[] BANDS = { new Hue("Белая", 0xf6ecd4), new Hue("Золотая", 0xe8b23e), new Hue("Красная", 0xb5432f), new Hue("Синяя", 0x2f5f9e), new Hue("Бирюзовая", 0x2b9197), new Hue("Чёрная", 0x3a3230) };      // the uppermost strake, and the stripes of the sail
        public static readonly int[] TAR = { 0x2c211b };
        public static readonly string[] NAMES = { "Попутный ветер", "Утренняя звезда", "Добрая весть", "Синяя птица", "Золотая рыбка", "Ясный день", "Дальний берег", "Северное сияние", "Старый друг", "Морской конёк", "Весёлый кит", "Тихая заводь", "Серебряный парус", "Первый луч", "Семь ветров", "Лунная дорожка" };

        public int Step = BEGUN, Stroke, Side, Band = 1, Name, Gone; public bool Own; public readonly List<string> Log = new List<string>();      // Own: the player has been here; Gone: so many have left the slip; Log: the last of them, name · side · band
        public string Called => "«" + NAMES[Name] + "»"; public bool Ready => Step >= ALL;
        // how many pieces of a kind stand after so many steps; what the next step is, and which of its kind
        public static int Of(int step, int kind) { for (int k = 0; k < kind; k++) step -= MANY[k]; return Math.Max(0, Math.Min(MANY[kind], step)); }
        public int Kind => Kindof(Step); public static int Kindof(int step) { for (int k = 0; k < MANY.Length; k++) { if (step < MANY[k]) return k; step -= MANY[k]; } return -1; }
        public int Nth => Kind < 0 ? 0 : Of(Step, Kind); public static int Many(int kind) => MANY[kind];
        // a stroke of the hammer; true: with it a piece is done
        public bool Strike() { if (Ready) return false; Own = true; if (++Stroke < STROKES) return false; Stroke = 0; Step++; return true; }

        // the colour of a strake: black below the water, the band on top
        public int Rgb(int strake) => strake < Skiffs.TARRED ? TAR[0] : strake == Skiffs.STRAKES - 1 ? BANDS[Band].Rgb : SIDES[Side].Rgb;
        public double[] Paint(int strake) => Evening.Lin(Rgb(strake));

        // it has left the slip: the next keel is laid, in other colours and with another name
        public void Leaves(Func<double> rand) { Log.Add(Name + "." + Side + "." + Band); while (Log.Count > KEPT) Log.RemoveAt(0); Gone++; Step = Stroke = 0; Own = true; Name = Another(rand); int was = Side; while (Side == was) Side = (int)(rand() * SIDES.Length) % SIDES.Length; Matches(rand); }
        int Another(Func<double> rand) { for (int k = 0; k < 40; k++) { int n = (int)(rand() * NAMES.Length) % NAMES.Length; if (n != Name && !Log.Exists(s => s.StartsWith(n + ".", StringComparison.Ordinal))) return n; } return (Name + 1) % NAMES.Length; }
        void Matches(Func<double> rand) { do Band = (int)(rand() * BANDS.Length) % BANDS.Length; while (BANDS[Band].Rgb == SIDES[Side].Rgb || SIDES[Side].Rgb == 0xf0e5cb && Band == 0); }
        public void Rename(Func<double> rand) { Name = Another(rand); Own = true; }
        public static bool Entry(string s, out int name, out int side, out int band) { name = side = band = 0; var q = (s ?? "").Split('.'); return q.Length == 3 && int.TryParse(q[0], out name) && int.TryParse(q[1], out side) && int.TryParse(q[2], out band) && name >= 0 && name < NAMES.Length && side >= 0 && side < SIDES.Length && band >= 0 && band < BANDS.Length; }

        public string Saved => Own ? Step + "," + Side + "," + Band + "," + Name + "," + Gone + "," + string.Join(";", Log) : "";
        public static Shipbook Read(string s)
        {
            var b = new Shipbook(); var q = (s ?? "").Split(','); if (q.Length != 6) return b; var n = new int[5]; for (int k = 0; k < 5; k++) if (!int.TryParse(q[k], out n[k]) || n[k] < 0) return b; if (n[0] > ALL || n[1] >= SIDES.Length || n[2] >= BANDS.Length || n[3] >= NAMES.Length) return b;
            b.Step = n[0]; b.Side = n[1]; b.Band = n[2]; b.Name = n[3]; b.Gone = n[4]; b.Own = true; foreach (var e in q[5].Split(';')) if (Entry(e, out _, out _, out _) && b.Log.Count < KEPT) b.Log.Add(e); return b;
        }

        // the model of all that stands, one for each state (Herds.Shape); what is painted counts only when paint is there
        public const string WHOLE = "own_sy_at:"; public string Model => WHOLE + Step + ":" + (Of(Step, PAINT) > Skiffs.TARRED ? Side : 0) + ":" + (Of(Step, PAINT) >= Skiffs.STRAKES ? Band : 0);
        public static bool Is(string type) => type.StartsWith(WHOLE, StringComparison.Ordinal);
        public static Shipbook Modelled(string type) { var q = type.Substring(WHOLE.Length).Split(':'); return new Shipbook { Step = int.Parse(q[0]), Side = int.Parse(q[1]), Band = int.Parse(q[2]) }; }
    }
}
