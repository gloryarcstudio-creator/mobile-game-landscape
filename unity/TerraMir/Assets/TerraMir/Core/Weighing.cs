// Step U1255: what is weighed at the market (Core/Marketlife: who buys and who sells, Runtime/StallPanel: the player behind the counter). Apples, carrots, cabbages and pumpkins weigh one, two, three and five pounds; the buyer says what they
// would like and how much of it, brass weights for so much lie in one pan, the goods go into the other, and the beam swings as a real one does. It is right when it stands level and everything that was asked for, and nothing else, lies there.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Weighing
    {
        public const int APPLE = 0, CARROT = 1, CABBAGE = 2, PUMPKIN = 3, ALL = 4, MOST = 8, BUYERS = 5;      // kinds of goods; so many pieces lie in the pan at most; so many buyers in one turn behind the counter
        public static readonly int[] POUNDS = { 1, 2, 3, 5 }, BRASS = { 5, 2, 1 }; public static readonly double[] SIZES = { .0225, .0250, .0370, .0440 };      // what each weighs, the brass weights, how large a piece is
        static readonly string[] SOME = { "яблок", "моркови", "капусты", "тыквы" }, ONE = { "яблоко", "пучок моркови", "кочан капусты", "тыква" }, LACK = { "яблок", "моркови", "капусты", "тыквы" }, OVER = { "Яблоки", "Морковь", "Капусту", "Тыкву" };
        public struct Piece { public int Kind; public double X, Y, Z, Turn; }      // Y: its middle over the pan

        public readonly List<Piece> Pan = new List<Piece>(), Coming = new List<Piece>(); public readonly bool[] Want = new bool[ALL]; public readonly int[] Plan = new int[ALL]; public readonly List<int> Brass = new List<int>();      // Plan: one way to do it
        public int Total { get; private set; } public int Laid { get; private set; } public bool Spoilt { get; private set; }      // pounds asked for, pounds of brass that lie there by now; something had to be taken off again
        public double Tilt { get; private set; } = 0; public double Spin { get; private set; } double still, clock; public bool Calmly;      // the beam: over 0, the goods hang lower
        public int Load { get { int n = 0; foreach (var p in Pan) n += POUNDS[p.Kind]; return n; } }

        // ---- what the buyer would like: first one kind, later two and three
        static readonly int[] KINDS = { 1, 1, 2, 2, 3 }; int last = -1;
        public void Ask(int nth, Func<double> rand)
        {
            Pan.Clear(); Coming.Clear(); Brass.Clear(); Laid = 0; Spoilt = Lifted = false; still = 0; int many = KINDS[Math.Min(nth, KINDS.Length - 1)]; for (int go = 0; go < 30; go++)
            {
                Array.Clear(Want, 0, ALL); Array.Clear(Plan, 0, ALL); int left = many; while (left > 0) { int k = (int)(rand() * ALL); if (Want[k] || nth == 0 && k > CARROT) continue; Want[k] = true; left--; } int pieces = 0; Total = 0;
                for (int k = 0; k < ALL; k++) { if (!Want[k]) continue; int n = many == 1 ? k == APPLE ? 2 + (int)(rand() * 3) : 2 + (int)(rand() * (k == PUMPKIN ? 1 : 2)) : many == 2 ? 1 + (int)(rand() * (k == APPLE ? 3 : 2)) : 1 + (int)(rand() * (k <= CARROT ? 2 : 1)); Plan[k] = n; pieces += n; Total += n * POUNDS[k]; } int key = Total; for (int k = 0; k < ALL; k++) if (Want[k]) key += 100 << k; if (pieces <= 5 && Total <= 12 && key != last) { last = key; break; }
            }
            int rest = Total; foreach (int b in BRASS) while (rest >= b) { Brass.Add(b); rest -= b; }
        }
        public void Clear() { Pan.Clear(); Coming.Clear(); Brass.Clear(); Laid = Total = 0; Lifted = false; still = 0; Array.Clear(Want, 0, ALL); Array.Clear(Plan, 0, ALL); }
        // the goods go into the basket, the weights back where they stood
        public bool Lifted { get; private set; } public void Lift() { Pan.Clear(); Laid = 0; Lifted = true; }
        public void Lay(int pounds) { Laid += pounds; Spin -= .35 * pounds / 5; }

        // ---- the pan
        // where the next piece comes to lie: as low as it can, rather in the middle
        public static Piece Place(int kind, double wide, params List<Piece>[] there)
        {
            double r = SIZES[kind], best = 1e9; var at = new Piece { Kind = kind, Y = r }; int n = 0; foreach (var L in there) n += L.Count; for (int ring = 0; ring < 4; ring++) for (int k = 0; k < (ring == 0 ? 1 : 12); k++)
            {
                double far = ring * .30 * wide, w = k * Math.PI / 6 + n * .9, x = far * Math.Cos(w), z = far * Math.Sin(w), y = r; if (far + r * .62 > wide && ring > 0) continue; foreach (var L in there) foreach (var p in L) { double s = (r + SIZES[p.Kind]) * .94, d2 = (x - p.X) * (x - p.X) + (z - p.Z) * (z - p.Z); if (d2 < s * s) y = Math.Max(y, p.Y + Math.Sqrt(s * s - d2)); } double cost = y + .10 * far; if (cost < best - 1e-9) { best = cost; at.X = x; at.Y = y; at.Z = z; }
            }
            at.Turn = n * 2.4 + kind; return at;
        }
        public bool Full => Pan.Count + Coming.Count >= MOST;
        // on its way to the pan; false: there is no more room
        public bool Send(int kind, double wide, out Piece piece) { piece = default; if (Full) return false; piece = Place(kind, wide, Pan, Coming); Coming.Add(piece); return true; }
        // the first of those on their way has come down
        public void Land() { if (Coming.Count == 0) return; var p = Coming[0]; Coming.RemoveAt(0); Pan.Add(p); Spin += .30 * Math.Sqrt(POUNDS[p.Kind]); still = 0; }
        public bool Back(out Piece piece) { piece = default; if (Pan.Count == 0 || Coming.Count > 0) return false; piece = Pan[Pan.Count - 1]; Pan.RemoveAt(Pan.Count - 1); Spoilt = true; still = 0; return true; }

        // ---- the beam
        public const double STEEP = .24, SWINGS = 6.2; static double Aim(int d) => STEEP * Math.Tanh(d * .45);
        public void Update(double dt)
        {
            clock += dt; double damp = Calmly ? 1 : .24, aim = Aim(Load - Laid); for (double left = Math.Min(dt, .5); left > 1e-9;) { double h = Math.Min(left, .016); left -= h; Spin += ((aim - Tilt) * SWINGS * SWINGS - 2 * damp * SWINGS * Spin) * h; Tilt += Spin * h; if (Math.Abs(Tilt) > STEEP * 1.12) { Tilt = Math.Sign(Tilt) * STEEP * 1.12; Spin *= -.3; } }
            if (Coming.Count == 0 && Laid == Total && Load == Total && Math.Abs(Tilt) < .020 && Math.Abs(Spin) < .10) still += dt; else still = 0;
        }
        // it stands level for a moment; and: everything that was asked for lies there, and nothing else
        public bool Level => still > .30; public int Lacks { get { for (int k = 0; k < ALL; k++) if (Want[k] && !Pan.Exists(p => p.Kind == k)) return k; return -1; } } public int Extra { get { foreach (var p in Pan) if (!Want[p.Kind]) return p.Kind; return -1; } }
        public bool Right => Level && Lacks < 0 && Extra < 0;

        // ---- in words
        public static string Pounds(int n) { int t = n % 100, o = n % 10; return n + (t is > 10 and < 15 || o == 0 || o > 4 ? " фунтов" : o == 1 ? " фунт" : " фунта"); }
        static string Listed(string[] names, bool[] want, string and) { var L = new List<string>(); for (int k = 0; k < ALL; k++) if (want[k]) L.Add(names[k]); string s = L.Count > 0 ? L[0] : ""; for (int k = 1; k < L.Count; k++) s += (k == L.Count - 1 ? and : ", ") + L[k]; return s; }
        public string Wish { get { int n = 0; foreach (bool w in Want) if (w) n++; string s = Listed(SOME, Want, " и "); return s.Length == 0 ? "" : char.ToUpperInvariant(s[0]) + s.Substring(1) + (n > 1 ? ", всего на " : " на ") + Pounds(Total); } }
        public string Weigh { get { string s = ""; for (int k = 0; k < ALL; k++) if (Want[k]) s += (s.Length > 0 ? ", " : "") + ONE[k] + " " + POUNDS[k]; return s.Length == 0 ? "" : "В фунтах: " + s; } }
        // what the scales say to whoever stands behind them
        public string Hint { get { int d = Load - Total; if (Pan.Count == 0 && Coming.Count == 0) return "Коснитесь товара, и он ляжет на чашу"; if (Coming.Count > 0) return "Чаша качается"; if (d > 0) return "Перевесило: коснитесь чаши, и верхнее вернётся"; if (d < 0) return Extra >= 0 ? OVER[Extra] + " не просили" : "Пока легче: добавьте ещё"; return Extra >= 0 ? "Вес верный, но " + OVER[Extra].ToLowerInvariant() + " не просили" : Lacks >= 0 ? "Вес верный, но нет " + LACK[Lacks] : "Ровно!"; } }
    }

    // what is remembered of it: turns behind the counter, buyers served, most of them in one turn without taking anything off again
    public sealed class Weighbook
    {
        public int Turns { get; private set; } public int Served { get; private set; } public int Best { get; private set; }
        public void Serve() => Served++; public bool Note(int neat) { Turns++; if (neat <= Best) return false; Best = neat; return true; }
        public string Saved => Turns + "," + Served + "," + Best; public static Weighbook From(string s) { var b = new Weighbook(); var p = (s ?? "").Split(','); if (p.Length == 3 && int.TryParse(p[0], out int t) && int.TryParse(p[1], out int n) && int.TryParse(p[2], out int m) && t >= 0 && n >= 0) { b.Turns = t; b.Served = n; b.Best = Math.Max(0, Math.Min(Weighing.BUYERS, m)); } return b; }
    }
}
