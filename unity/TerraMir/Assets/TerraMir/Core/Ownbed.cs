// Step U1238: «Свой цветник». A flower bed of the catalogue (Core/Flowerbeds) stood as it was; here the player chooses what grows in its nine plots, of eight kinds of flowers (Core/Ownflowers). They come up by the clock
// (Core/Pace), a little sooner when they are watered, by the player or by the rain; once they bloom a nosegay can be cut there and given to a household, and the bed comes into bloom again from its buds.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Ownbed
    {
        public const int PLOTS = 9, SORTS = 8, BARE = -1, SPROUTS = 0, LEAVES = 1, BUDS = 2, BLOOM = 3; public const double STEP = .172;      // BARE: nothing grows in that plot
        public static readonly string[] NAMES = { "Розы", "Тюльпаны", "Ромашки", "Маки", "Васильки", "Лаванда", "Бархатцы", "Подсолнухи" };
        static readonly double[] FROM = { 0, .22, .58, 1 };      // the part of the time after which each age begins

        public sealed class Bed
        {
            public int C, Waters, Moist = -1, Cuts; public long Sown; public readonly int[] Kinds = new int[PLOTS];      // Moist: the last of its ages in which it was watered
            internal Bed Copy(int c) { var b = new Bed { C = c, Waters = Waters, Moist = Moist, Cuts = Cuts, Sown = Sown }; Kinds.CopyTo(b.Kinds, 0); return b; }
        }

        readonly LandShape land; readonly Func<long> now; readonly Dictionary<int, Bed> all = new Dictionary<int, Bed>();
        public int Version { get; private set; } public IEnumerable<Bed> All => all.Values.Where(b => Can(land, b.C));
        public Ownbed(LandShape land, Func<long> now) { this.land = land; this.now = now; }

        public static bool Can(LandShape land, int c) => c >= 0 && c < land.N && land.Obj[c] == Flowerbeds.KIND && land.ArtRevision >= 455;
        public Bed At(int c) => Can(land, c) && all.TryGetValue(c, out var b) ? b : null;
        // the middle of a plot in the bed's own measure: three rows of three
        public static void Plot(int k, out double x, out double z) { x = (k % 3 - 1) * STEP; z = (k / 3 - 1) * STEP; }

        // what was chosen is sown; nothing at all: the village plants the bed again as it was
        public Bed Plant(int c, int[] kinds)
        {
            if (!Can(land, c)) return null; Version++; if (!kinds.Any(Flower)) { all.Remove(c); return null; } var b = new Bed { C = c, Sown = now(), Cuts = At(c)?.Cuts ?? 0 }; for (int k = 0; k < PLOTS; k++) b.Kinds[k] = Flower(kinds[k]) ? kinds[k] : BARE; return all[c] = b;
        }
        static bool Flower(int k) => k >= 0 && k < SORTS;

        // how far it has grown: 0 … 1; a clock that was put back does not hold it up
        public double Grown(Bed b) { long t = now(); if (b.Sown > t) b.Sown = t; return Math.Min(1, (t - b.Sown + (double)b.Waters * Pace.BedWater) / Pace.Bed); }
        public int Stage(Bed b) => StageOf(Grown(b));
        static int StageOf(double t) { int s = 0; while (s < BLOOM && t >= FROM[s + 1] - 1e-9) s++; return s; }
        // how far it has come within its age, 0 … 1
        public double Within(Bed b) { double t = Grown(b); int s = StageOf(t); return s == BLOOM ? 1 : (t - FROM[s]) / (FROM[s + 1] - FROM[s]); }
        public int Left(Bed b) => (int)Math.Ceiling((1 - Grown(b)) * Pace.Bed);
        public bool Thirsty(Bed b) { int s = Stage(b); return s < BLOOM && s > b.Moist; }
        public bool Water(Bed b) { if (b == null || !Thirsty(b)) return false; b.Waters++; b.Moist = Stage(b); Version++; return true; }
        // the rain waters them all
        public bool Rain() { bool any = false; foreach (var b in All.ToList()) any |= Water(b); return any; }

        // a nosegay of what grows there; its buds open later. null: it is not in bloom yet
        public string Cut(Bed b)
        {
            if (b == null || Stage(b) < BLOOM) return null; b.Sown = now() - (long)Math.Ceiling(FROM[BUDS] * Pace.Bed); b.Waters = 0; b.Moist = LEAVES; b.Cuts++; Version++; return Posy(b.Kinds);
        }
        public static string Posy(int[] kinds) => new string(kinds.Where(Flower).OrderBy(k => k).Select(k => (char)('0' + k)).ToArray());
        public static string Read(string posy) => !string.IsNullOrEmpty(posy) && posy.Length <= PLOTS && posy.All(c => c >= '0' && c < '0' + SORTS) ? posy : null;

        // what the eye can tell apart from above: which beds there are, how old, dry or wet
        public int Seen() { int h = Version; foreach (var b in All) h = h * 31 + b.C * 8 + Stage(b) * 2 + (Thirsty(b) ? 1 : 0); return h; }

        // step U54's hand moves a bed with everything in it; a new one laid down starts as the village plants it
        public void Moved(int from, int to) { if (!all.TryGetValue(from, out var b)) { Laid(to); return; } all.Remove(from); all[to] = b.Copy(to); Version++; }
        public void Laid(int c) { if (all.Remove(c)) Version++; }

        // which one calls for the player: 2 in bloom, 1 dry, 0 none (then c is a bed to begin with, −1: there is no flower bed)
        public int Calls(out int c)
        {
            c = -1; int best = 0; foreach (var b in All) { int call = Stage(b) == BLOOM ? 2 : Thirsty(b) ? 1 : 0; if (call > best || c < 0) { best = Math.Max(best, call); c = b.C; } } if (c >= 0) return best;
            for (int q = 0; q < land.N; q++) if (Can(land, q) && Open(q)) { c = q; break; } return 0;
        }
        public Func<int, bool> Open = c => true;      // whether the cell can be seen

        // a planting that looks well: a middle, its corners and its sides, or rows, or a chequerboard; never the one before
        public static int[] Mixed(int seed)
        {
            int Pick(int q, params int[] not) { int k = (int)(Sculpt.Dice(seed, 7431 + q) * SORTS) % SORTS; while (Array.IndexOf(not, k) >= 0) k = (k + 1) % SORTS; return k; }
            int a = Pick(0), b = Pick(1, a), c = Pick(2, a, b), way = (int)((uint)seed % 4); var all = new int[PLOTS]; for (int k = 0; k < PLOTS; k++) { bool mid = k == 4, side = k % 2 == 1; all[k] = way == 0 ? mid ? a : side ? b : c : way == 1 ? k / 3 == 0 ? a : k / 3 == 1 ? b : c : way == 2 ? side ? a : b : (k % 3 + k / 3) % 3 == 0 ? a : (k % 3 + k / 3) % 3 == 1 ? b : c; } return all;
        }

        // ---- words
        public string Headline(Bed b) { int s = Stage(b); return s == SPROUTS ? "Первые ростки" : s == LEAVES ? "Листья подросли" : s == BUDS ? "Бутоны" : "Цветник в цвету"; }
        public string Tells(Bed b) => Stage(b) == BLOOM ? b.Cuts > 0 ? "Снова расцвёл. Букетов из него: " + b.Cuts : "Можно срезать букет и подарить соседям" : (Thirsty(b) ? "Земля сухая. " : "Земля влажная. ") + "Расцветёт через " + Construction.LeftText(Math.Max(1, Left(b)));
        // who could be given a nosegay: as with the pots (Pottery.Neighbours), but first those that have none
        public static List<Building> Neighbours(Construction town, Func<Building, int> living, Func<Building, bool> room, double x, double z, int most = 6) => town.List.Where(b => b.T == "house" && b.Done && !b.Ruin && living(b) > 0 && room(b)).OrderBy(b => b.Posy != null ? 1 : 0).ThenBy(b => (b.I + 1 - x) * (b.I + 1 - x) + (b.J + 1 - z) * (b.J + 1 - z)).Take(most).ToList();
        // «розы, маки и васильки»
        public static string Words(string posy)
        {
            var L = (Read(posy) ?? "").Distinct().Select(c => NAMES[c - '0'].ToLowerInvariant()).ToList(); if (L.Count > 3) return L[0] + ", " + L[1] + " и другие цветы"; return L.Count < 2 ? string.Concat(L) : string.Join(", ", L.Take(L.Count - 1)) + " и " + L[L.Count - 1];
        }
        public const string NOSEGAY = "Букет из вашего цветника";
        public static string Given(string posy) { string w = Words(posy); return w.Length == 0 ? "" : char.ToUpperInvariant(w[0]) + w.Substring(1); }
        static readonly string[] THANKS = { "Какой аромат! Поставим на сундук", "Свежие цветы! В доме сразу праздник", "Это нам? Вот спасибо!", "Прямо с грядки! Какая радость" };
        public static string Thanks(int k) => THANKS[((k % THANKS.Length) + THANKS.Length) % THANKS.Length];

        // ---- in the save: cell, what grows, when it was sown, how often and when it was watered, how many nosegays
        public string[] Save() { var L = All.OrderBy(b => b.C).Select(b => b.C + ":" + string.Concat(b.Kinds.Select(k => Flower(k) ? (char)('0' + k) : '-')) + ":" + b.Sown + ":" + b.Waters + ":" + b.Moist + ":" + b.Cuts).ToArray(); return L.Length == 0 ? null : L; }
        public void Load(string[] s)
        {
            all.Clear(); Version++; foreach (string one in s ?? new string[0])
            {
                var q = (one ?? "").Split(':'); if (q.Length < 6 || q[1].Length != PLOTS || !int.TryParse(q[0], out int c) || !Can(land, c) || !long.TryParse(q[2], out long sown)) continue; var b = new Bed { C = c, Sown = sown }; for (int k = 0; k < PLOTS; k++) b.Kinds[k] = Flower(q[1][k] - '0') ? q[1][k] - '0' : BARE; if (!b.Kinds.Any(Flower)) continue;
                int N(int k, int lo, int hi) => int.TryParse(q[k], out int v) ? Math.Max(lo, Math.Min(hi, v)) : lo; b.Waters = N(3, 0, 3); b.Moist = N(4, -1, BLOOM); b.Cuts = N(5, 0, int.MaxValue); all[c] = b;
            }
        }
    }

    // the bed the player stands at (Runtime/BedPanel): what is chosen for it, how its plants come up one after the other, the can that goes over it
    public sealed class Bedplay
    {
        public const double POURS = 2.9, WETS = .8, SOAKS = 2.1; public const int DROPS = 42;      // how long the can pours, when the earth grows dark, when the plants have drunk
        public double Side;      // from which side one looks at it
        public readonly Ownbed Beds; public readonly int C; public int[] Plan; public bool Plans => Plan != null; public double Pour { get; private set; } = -1;
        public readonly int[] Kind = new int[Ownbed.PLOTS], Stage = new int[Ownbed.PLOTS]; readonly double[] since = new double[Ownbed.PLOTS], gone = new double[Ownbed.PLOTS]; readonly bool[] goes = new bool[Ownbed.PLOTS]; bool drunk; const double GOES = .16;      // since: when it sprang up; gone: how long the one before it has been going, below 0 it waits its turn
        public Ownbed.Bed Bed => Beds.At(C);
        public Bedplay(Ownbed beds, int c) { Beds = beds; C = c; if (Bed == null) Plan = Ownbed.Mixed(c); for (int k = 0; k < Ownbed.PLOTS; k++) { Goal(k, out Kind[k], out Stage[k]); since[k] = 9; } }

        void Goal(int k, out int kind, out int stage) { var b = Bed; kind = Plans ? Plan[k] : b == null ? Ownbed.BARE : b.Kinds[k]; stage = Plans || b == null ? Ownbed.BLOOM : Beds.Stage(b); }
        // how large a plant is just now: it shrinks away, and the next one springs up
        public double Size(int k)
        {
            if (Kind[k] == Ownbed.BARE) return 0; double t = since[k], b = goes[k] && gone[k] > 0 ? Math.Max(0, 1 - gone[k] / GOES) : t >= .6 ? 1 : 1 - Math.Exp(-9 * t) * Math.Cos(11 * t); var bed = Bed; return b * (Plans || bed == null || Stage[k] == Ownbed.BLOOM ? 1 : .84 + .16 * Beds.Within(bed));
        }
        public void Update(double dt)
        {
            for (int k = 0; k < Ownbed.PLOTS; k++)
            {
                since[k] += dt; Goal(k, out int kind, out int stage); if (kind == Kind[k] && (stage == Stage[k] || kind == Ownbed.BARE)) { Stage[k] = stage; goes[k] = false; continue; } if (!goes[k]) { goes[k] = true; gone[k] = Plans ? 0 : -.05 * k; }
                gone[k] += dt; if (gone[k] < (Kind[k] == Ownbed.BARE ? 0 : GOES)) continue; Kind[k] = kind; Stage[k] = stage; since[k] = 0; goes[k] = false;
            }
            if (Pour < 0) return; Pour += dt; if (Pour > SOAKS && !drunk) { drunk = true; Beds.Water(Bed); } if (Pour > POURS) Pour = -1;
        }
        // a touch on a plot: the chosen kind goes there, or out of it when it stood there and the finger has only begun
        public bool Put(int k, int kind, bool begins) { if (!Plans || k < 0 || k >= Ownbed.PLOTS) return false; if (Plan[k] == kind) { if (!begins) return false; Plan[k] = Ownbed.BARE; return true; } Plan[k] = kind; return true; }
        public void Mix(int seed) { if (Plans) { var next = Ownbed.Mixed(seed); if (next.SequenceEqual(Plan)) next = Ownbed.Mixed(seed + 1); Plan = next; } }
        public bool Empty => Plans && Plan.All(k => k == Ownbed.BARE);
        // the plan is sown
        public bool Sow() { if (!Plans) return false; Beds.Plant(C, Plan); Plan = null; return true; }
        public void Replan() { if (Bed != null && Pour < 0) Plan = (int[])Bed.Kinds.Clone(); }
        public void Leave() { Plan = null; if (Pour >= 0 && !drunk) Beds.Water(Bed); Pour = -1; }
        public bool Begin() { if (Plans || Bed == null || Pour >= 0 || !Beds.Thirsty(Bed)) return false; Pour = 0; drunk = false; return true; }
        public bool Wet => Bed != null && !Plans && (!Beds.Thirsty(Bed) || Pour > WETS);

        public const double BIG = 1.30, ROSEY = .068, ROSEZ = .146;      // how large the can is here, and where its rose is in the model lv_can
        // the can: where its middle is and how far it leans, in the bed's own measure; it comes from the right, goes over the rows and back
        public void Can(double t, out double x, out double y, out double z, out double tip)
        {
            double come = Ease(t / .45), go = Ease((t - POURS + .45) / .45); x = .20 + .17 * Math.Sin((t - .45) * 3.1) + .34 * (1 - come) + .34 * go; z = .12 * Math.Cos((t - .45) * 1.9); y = .40 + .10 * (1 - come) + .10 * go; tip = .62 * Ease((t - .30) / .35) * (1 - Ease((t - POURS + .65) / .30));
        }
        static double Ease(double t) { t = Math.Max(0, Math.Min(1, t)); return t * t * (3 - 2 * t); }
        // the drop k: where it is now; false: it is not there
        public bool Drop(int k, out double x, out double y, out double z)
        {
            const double FALL = .34; double at = (Pour / FALL + Sculpt.Dice(k, 7451)) % 1, left = Pour - at * FALL; x = y = z = 0; if (left < .55 || left > POURS - .70) return false; Can(left, out double cx, out double cy, out double cz, out double tip); double down = BIG * (ROSEY * Math.Cos(tip) - ROSEZ * Math.Sin(tip)), ahead = BIG * (ROSEY * Math.Sin(tip) + ROSEZ * Math.Cos(tip)), a = k * 2.39996, r = .030 * Math.Sqrt((k + .5) / DROPS);
            x = cx - ahead + r * Math.Cos(a) * (.35 + at) - .050 * at; z = cz + r * Math.Sin(a) * (.35 + at); y = cy + down - .020 * at - .30 * at * at; return y > Herds.Obearth(x, z);
        }
    }
}
