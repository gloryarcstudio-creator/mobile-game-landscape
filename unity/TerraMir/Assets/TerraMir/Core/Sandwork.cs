// Step U1285 «Замок из песка»: the rules. A castle stands on a mound of seven by five cells. Towers, walls, gates and roofs come out of moulds and can stand on one another; flags, shells, pebbles and twigs adorn it. A child wishes for a certain
// castle; whatever is built, it is finished when the player says so, and the wish that it has met gives it its name. What is seen of it: Core/Sandlife, the models: Core/Sandware, the look: Runtime/SandPanel.
using System;
using System.Collections.Generic;
using System.Text;

namespace TerraMir.Core
{
    public sealed class Sandwork
    {
        public const int COLS = 7, ROWS = 5, CELLS = COLS * ROWS, HIGH = 4, LEAST = 8; public const double CELL = .0920;      // so many cells, so many moulded pieces on one another (a roof comes on top of them), so many pieces make a castle
        public enum Is { Round, Square, Wall, Gate, Cone, Dome, Flag, Shell, Pebbles, Sprig }
        public static readonly int KINDS = Enum.GetValues(typeof(Is)).Length; public const int MOULDS = 6;
        public static readonly string[] NAMES = { "Башня", "Квадратная", "Стена", "Ворота", "Крыша", "Купол", "Флажок", "Ракушка", "Камешки", "Веточка" };
        static readonly double[] TALL = { .0900, .0840, .0530, .0660, .0860, .0560, 0, 0, 0, 0 };
        public static bool Moulded(Is w) => (int)w < MOULDS; static bool Roof(Is w) => w == Is.Cone || w == Is.Dome; static bool Tower(Is w) => w == Is.Round || w == Is.Square;
        // what stands higher is a little smaller
        public static double Size(int level) => 1 - .07 * level; public static double Tall(Is w, int level) => TALL[(int)w] * Size(level);

        // Level: on so many moulded pieces; Foot: so high over the mound; T: how long it has been there
        public sealed class Piece { public int Cell, Level; public Is What; public double Foot, T = 99; public int Dye; }
        public readonly List<Piece> All = new List<Piece>(); public string St = "build"; public double T; public int Wish = -1;

        // ---- a cell
        public int Count(int cell) { int n = 0; foreach (var p in All) if (p.Cell == cell && Moulded(p.What)) n++; return n; }
        public double Top(int cell) { double y = 0; foreach (var p in All) if (p.Cell == cell && Moulded(p.What)) y = Math.Max(y, p.Foot + Tall(p.What, p.Level)); return y; }
        public Piece Last(int cell) { Piece best = null; foreach (var p in All) if (p.Cell == cell && Moulded(p.What) && (best == null || p.Level > best.Level)) best = p; return best; }
        public bool Has(int cell, Is w) => All.Exists(p => p.Cell == cell && p.What == w);
        public Piece First(int cell) => All.Find(p => p.Cell == cell && Moulded(p.What) && p.Level == 0);
        // why not; "": it can be put there
        public string Refuses(int cell, Is w)
        {
            if (St != "build") return "Замок уже готов"; if (cell < 0 || cell >= CELLS) return "Здесь уже не холмик"; var last = Last(cell); int n = Count(cell); if (Has(cell, Is.Sprig)) return "Здесь растёт веточка"; if (Moulded(w) && Has(cell, Is.Flag)) return "Здесь уже стоит флажок"; if (!Moulded(w) && Has(cell, w)) return "Здесь уже есть: " + NAMES[(int)w].ToLowerInvariant();
            if (Moulded(w) && last == null && (Has(cell, Is.Shell) || Has(cell, Is.Pebbles))) return "Здесь уже лежат украшения";
            switch (w)
            {
                case Is.Round: case Is.Square: if (last != null && Roof(last.What)) return "На крышу башню не поставить"; return n >= HIGH ? "Выше песок не удержится" : "";
                case Is.Wall: return last == null || last.What == Is.Wall && n < 2 ? "" : "Стене нужно место на песке"; case Is.Gate: return last == null ? "" : "Воротам нужно место на песке";
                case Is.Cone: case Is.Dome: return last == null || !Roof(last.What) ? "" : "Крыша уже есть"; case Is.Flag: return last == null ? "Флажку нужна башня, стена или крыша" : ""; case Is.Sprig: return last == null && !Has(cell, Is.Shell) && !Has(cell, Is.Pebbles) ? "" : "Веточке нужно место на песке";
                default: return "";
            }
        }
        public Piece Put(int cell, Is w) { if (Refuses(cell, w) != "") return null; var p = new Piece { Cell = cell, What = w, Level = Moulded(w) ? Count(cell) : 0, Foot = Moulded(w) ? Top(cell) : 0, T = 0, Dye = All.Count }; All.Add(p); return p; }
        // the spade takes what is uppermost there: the flag, then what was moulded last, then what lies round it
        public Piece Take(int cell)
        {
            if (St != "build") return null; var p = All.Find(q => q.Cell == cell && q.What == Is.Flag) ?? All.Find(q => q.Cell == cell && q.What == Is.Sprig) ?? (Count(cell) <= 1 ? All.Find(q => q.Cell == cell && (q.What == Is.Shell || q.What == Is.Pebbles)) : null) ?? Last(cell); if (p != null) All.Remove(p); return p;
        }
        public Piece Undo() { if (St != "build" || All.Count == 0) return null; var p = All[All.Count - 1]; All.RemoveAt(All.Count - 1); return p; }

        // ---- walls reach out to what stands beside them; a gate turns so that its sides do
        static readonly int[] DU = { 1, 0, -1, 0 }, DV = { 0, 1, 0, -1 };
        public static int Beside(int cell, int side) { int u = cell % COLS + DU[side], v = cell / COLS + DV[side]; return u < 0 || v < 0 || u >= COLS || v >= ROWS ? -1 : v * COLS + u; }      // side: 0 right, 1 front, 2 left, 3 back
        bool Joins(int cell, int side, Piece p) { int o = Beside(cell, side); return o >= 0 && First(o) != null && (p == null || Top(o) > p.Foot + .02 && First(o).What != Is.Dome && First(o).What != Is.Cone); }
        // which halves of a wall there are, a bit for each side; alone it runs from left to right
        public int Arms(Piece p) { int arms = 0, n = 0, one = 0; for (int s = 0; s < 4; s++) if (Joins(p.Cell, s, p)) { arms |= 1 << s; n++; one = s; } return n == 0 ? 5 : n == 1 ? 1 << one | 1 << (one + 2) % 4 : arms; }
        public bool Across(Piece p) { bool sides = Joins(p.Cell, 0, null) || Joins(p.Cell, 2, null), ends = Joins(p.Cell, 1, null) || Joins(p.Cell, 3, null); return ends && !sides; }      // the gate looks to the side

        // ---- the wishes
        public struct Plan { public string Name, Wish, Counts, Says; public int Need; public Plan(string name, string wish, string counts, int need, string says) { Name = name; Wish = wish; Counts = counts; Need = need; Says = says; } }
        public static readonly Plan[] PLANS =
        {
            new Plan("Крепость с воротами", "Хочу крепость: ворота и пять стен!", "ворота и стены", 6, "Ворота закрываются ракушкой. Ключ знает краб."),
            new Plan("Башня до неба", "Башню в четыре ведёрка! Одно на другом.", "ведёрок друг на друге", 4, "Чайка присела на верхушку и осталась довольна видом."),
            new Plan("Город под крышами", "Пусть у всех будут крыши! Пять острых крыш.", "острых крыш", 5, "Под каждой крышей живёт по одной очень важной песчинке."),
            new Plan("Замок с двором", "Хочу двор, закрытый со всех сторон.", "мест во дворе", 2, "Во дворе тихо: волны вежливо ждут за стеной."),
            new Plan("Ракушечный дворец", "Украсим ракушками! Нужно шесть.", "ракушек", 6, "Приложите ухо к стене: весь дворец шумит, как море."),
            new Plan("Дворец с куполами", "Круглые купола, как пирожные. Четыре!", "куполов", 4, "Один купол чуть не съели. Он и правда похож на кекс."),
            new Plan("Замок в саду", "Пусть вокруг растёт сад: шесть веточек.", "веточек", 6, "Садовник здесь муравей. Он просит не шуметь после обеда."),
            new Plan("Праздничный замок", "Шесть флажков, чтобы видели с моря!", "флажков", 6, "С корабля помахали в ответ всем шести флажкам."),
            new Plan("Лестница великана", "Ступеньки великана: одно, два, три, четыре ведёрка в ряд!", "ступеней подряд", 4, "Великан поднялся, посмотрел на закат и ушёл на цыпочках."),
        };
        int Of(Is w) { int n = 0; foreach (var p in All) if (p.What == w) n++; return n; }
        // how much of it is there
        public int Have(int plan)
        {
            switch (plan)
            {
                case 0: return Math.Min(1, Of(Is.Gate)) + Math.Min(5, Of(Is.Wall)); case 1: { int most = 0; for (int c = 0; c < CELLS; c++) { int n = 0; foreach (var p in All) if (p.Cell == c && Tower(p.What)) n++; most = Math.Max(most, n); } return most; }
                case 2: return Of(Is.Cone); case 3: return Yard(); case 4: return Of(Is.Shell); case 5: return Of(Is.Dome); case 6: return Of(Is.Sprig); case 7: return Of(Is.Flag); default: return Stairs();
            }
        }
        public bool Meets(int plan) => plan >= 0 && plan < PLANS.Length && Have(plan) >= PLANS[plan].Need;
        // the cells nothing stands on and that no way leads to from outside, not even between two corners
        int Yard() { var open = new bool[CELLS]; var go = new List<int>(); void In(int u, int v) { if (u < 0 || v < 0 || u >= COLS || v >= ROWS) return; int c = v * COLS + u; if (open[c] || First(c) != null) return; open[c] = true; go.Add(c); } for (int u = 0; u < COLS; u++) { In(u, 0); In(u, ROWS - 1); } for (int v = 0; v < ROWS; v++) { In(0, v); In(COLS - 1, v); } for (int k = 0; k < go.Count; k++) for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) In(go[k] % COLS + a, go[k] / COLS + b); int n = 0; for (int c = 0; c < CELLS; c++) if (!open[c] && First(c) == null) n++; return n; }
        int Stairs() { int best = 0; for (int c = 0; c < CELLS; c++) for (int s = 0; s < 4; s++) { int n = 0, at = c; while (at >= 0 && n < HIGH && Towers(at) == n + 1) { n++; at = Beside(at, s); } best = Math.Max(best, n); } return best; } int Towers(int c) { int n = 0; foreach (var p in All) if (p.Cell == c && Tower(p.What)) n++; return n; }
        public int Pieces => All.Count; public bool Enough => All.Count >= LEAST;
        // it is finished; known: which castles have been built before. Returns which one it is, −1: one of its own
        public int Finish(Func<int, bool> known) { if (St != "build" || !Enough) return -1; St = "done"; T = 0; if (Meets(Wish)) return Wish; int any = -1; for (int k = 0; k < PLANS.Length; k++) if (Meets(k)) { if (!known(k)) return k; if (any < 0) any = k; } return any; }
        public void Update(double dt) { T += dt; foreach (var p in All) if (p.T < 99) p.T += dt; }

        // ---- kept as three letters for each piece, in the order they were put
        const string LETTERS = "0123456789abcdefghijklmnopqrstuvwxyz";
        public string Saved { get { var s = new StringBuilder(); foreach (var p in All) s.Append(LETTERS[p.Cell]).Append((int)p.What).Append(p.Dye % 10); return s.ToString(); } }
        public static Sandwork Read(string saved, bool done) { var w = new Sandwork(); saved ??= ""; for (int k = 0; k + 2 < saved.Length; k += 3) { int c = LETTERS.IndexOf(saved[k]), what = saved[k + 1] - '0', dye = saved[k + 2] - '0'; if (c < 0 || what < 0 || what >= KINDS || dye < 0 || dye > 9) continue; var p = w.Put(c, (Is)what); if (p != null) { p.T = 99; p.Dye = dye; } } if (done) { w.St = "done"; w.T = 99; } return w; }
    }

    // which castles were built so far, and how many in all
    public sealed class Sandbook
    {
        public readonly int[] Times = new int[Sandwork.PLANS.Length]; public int Castles;
        public int Kinds { get { int n = 0; foreach (int t in Times) if (t > 0) n++; return n; } }
        public string Saved => Castles + ":" + string.Join(",", Times);
        public static Sandbook Read(string saved) { var b = new Sandbook(); var q = (saved ?? "").Split(':'); if (q.Length != 2) return b; int.TryParse(q[0], out b.Castles); b.Castles = Math.Max(0, b.Castles); var t = q[1].Split(','); for (int k = 0; k < b.Times.Length && k < t.Length; k++) if (int.TryParse(t[k], out int n)) b.Times[k] = Math.Max(0, n); return b; }
        // returns whether it is the first of its kind
        public bool Built(int plan) { Castles++; return plan >= 0 && plan < Times.Length && Times[plan]++ == 0; }
        // what a child wishes for next: one that has not been built, as long as there is one; but: not this one
        public int Next(Func<double> dice, int but = -1) { var left = new List<int>(); for (int k = 0; k < Times.Length; k++) if (Times[k] == 0 && k != but) left.Add(k); if (left.Count == 0) for (int k = 0; k < Times.Length; k++) if (k != but) left.Add(k); return left[Math.Min(left.Count - 1, (int)(dice() * left.Count))]; }
    }
}
