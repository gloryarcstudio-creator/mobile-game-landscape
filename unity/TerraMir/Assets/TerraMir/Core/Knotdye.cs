// Step U1252: a scarf dyed in the vats of the weavers' fair (Core/Vatlife, Runtime/VatPanel). A white cloth is folded in one of six ways and tied with string, then dipped into the vats; the dye creeps up from the end that is in
// the vat, so that what lies deep in the folds stays light, and the string leaves pale lines. After every dip the bundle is turned over. Three dyes, red, blue-green and yellow, give four more where they meet. Here: where a spot of the
// cloth lies in the bundle, what colour it takes, what the scarf is called, and what the phone remembers.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Knotdye
    {
        public const int FOLDS = 6, VATS = 3, DIPS = 4, SETS = 7; public const double FULL = 1.06, FAINT = .05;      // so many dips at most; how high the dye creeps at last; below this a dip leaves nothing
        public static readonly string[] FOLDNAMES = { "Узелок", "Гармошка", "Веер", "Пакетик", "Завиток", "Комок" }, GIVES = { "круги", "полоски", "лучи", "клетка", "спираль", "облака" }, COLOURS = { "Красный", "Бирюзовый", "Жёлтый" };
        public readonly struct Dip { public readonly int Vat; public readonly double Deep; public Dip(int vat, double deep) { Vat = vat; Deep = deep; } }
        public int Fold; public readonly List<Dip> Dips = new List<Dip>();

        // which vats it has been in: 1 red, 2 blue-green, 4 yellow
        public int Set { get { int s = 0; foreach (var d in Dips) if (d.Deep > FAINT) s |= 1 << d.Vat; return s; } }
        public int Kind => Set == 0 ? -1 : Fold * SETS + Set - 1; public const int KINDS = FOLDS * SETS;
        static readonly string[] MANY = { "Белые", "Маковые", "Морские", "Сиреневые", "Солнечные", "Закатные", "Луговые", "Радужные" }, ONE = { "Белая", "Маковая", "Морская", "Сиреневая", "Солнечная", "Закатная", "Луговая", "Радужная" };
        public string Name => Set == 0 ? "Белый платок" : (Fold is 3 or 4 ? ONE : MANY)[Set] + " " + GIVES[Fold];

        // ---- where a spot of the cloth (u, v from −1 to 1) lies in the bundle: 0 at the end that is dipped first, 1 at the other; tied: how much a string presses on it
        static double Fold2(double t) { t -= Math.Floor(t); return Math.Abs(2 * t - 1); }      // to and fro: 1 … 0 … 1
        static double Line(double d, double w) { d = Math.Abs(d) / w; return d >= 1 ? 0 : 1 - d * d * (3 - 2 * d); }
        static double Grain(int i, int j, int n) { uint h = (uint)(i * 374761393 + j * 668265263 + n * 1274126177); h = (h ^ h >> 13) * 1274126177u; return ((h ^ h >> 16) & 0xffff) / 65535.0; }
        static double Cloud(double x, double y, int n) { double a = Math.Floor(x), b = Math.Floor(y), s = x - a, t = y - b; s = s * s * (3 - 2 * s); t = t * t * (3 - 2 * t); int i = (int)a, j = (int)b; return (Grain(i, j, n) * (1 - s) + Grain(i + 1, j, n) * s) * (1 - t) + (Grain(i, j + 1, n) * (1 - s) + Grain(i + 1, j + 1, n) * s) * t; }
        public static double Lies(int fold, double u, double v, out double tied)
        {
            double r = Math.Sqrt(u * u + v * v), w = Math.Atan2(v, u), s; switch (fold)
            {
                case 0: { double q = r * (1 + .030 * Math.Sin(w * 5 + 1) + .018 * Math.Sin(w * 11 + 2.3)); tied = 0; for (int k = 1; k <= 4; k++) tied = Math.Max(tied, Line(q - .27 * k, .034)); s = q / 1.28; break; }
                case 1: { double q = u * 2 + .035 * Math.Sin(v * 4 + 1); s = Fold2(q); tied = 0; for (int k = -2; k <= 2; k++) tied = Math.Max(tied, .8 * Line(v - .4 * k + .012 * Math.Sin(u * 9), .030)); break; }
                case 2: { double q = w / (2 * Math.PI) * 9 + .05 * Math.Sin(r * 7); s = Fold2(q); tied = Math.Max(Line(r - .42, .032), Line(r - .86, .036)); if (r < .16) s += (.5 - s) * (1 - r / .16); break; }
                case 3: { double a = Fold2(u * 1.5 + .5 + .015 * Math.Sin(v * 8)), b = Fold2(v * 1.5 + .5 + .015 * Math.Sin(u * 8 + 1)); s = Math.Max(a, b); tied = .85 * Math.Max(Line(a - b, .060), Line(a + b - 1, .060)); break; }
                case 4: { double q = w / (2 * Math.PI) * 3 + r * 1.9 + .03 * Math.Sin(w * 7); s = Fold2(q); tied = .55 * Line(Fold2(w / (2 * Math.PI) * 4) - .02, .05) * Math.Min(1, r * 1.6); if (r < .10) s += (.5 - s) * (1 - r / .10); break; }
                default: { double e = u * .857 - v * .515; v = u * .515 + v * .857; u = e; double q = .62 * Cloud(u * 2.6 + 9, v * 2.6 + 4, 1) + .38 * Cloud(u * 5.4 + 3, v * 5.4 + 7, 2); s = (q - .5) * 1.75 + .5; double c = Cloud(u * 3.3 + 20, v * 3.3 + 11, 3) - .5; tied = .8 * Line(c, .035); break; }
            }
            return Math.Max(0, Math.Min(1, s));
        }

        // how much of a dye has come to a spot that lies so deep: the edge is soft and frayed, and a little darker where the dye stood last
        static double Soft(double a, double b, double v) { v = Math.Max(0, Math.Min(1, (v - a) / (b - a))); return v * v * (3 - 2 * v); }
        static double Takes(double lies, double tied, double fray, double deep) { double x = lies + (fray - .5) * .16; return Math.Min(1, (1 - Soft(deep - .07, deep + .05, x)) * (.84 + .22 * Line(x - deep + .06, .09))) * (1 - .88 * tied); }

        // red, blue-green and yellow so much of each, as paints mix (sRGB, 0 to 1)
        static readonly double[][] CUBE = { Hex(0xf8f0de), Hex(0xd94b3b), Hex(0x1d9a95), Hex(0x80508f), Hex(0xf5bd38), Hex(0xee7c2c), Hex(0x67ad46), Hex(0x6d4a38) };
        static double[] Hex(int c) => new[] { (c >> 16 & 255) / 255.0, (c >> 8 & 255) / 255.0, (c & 255) / 255.0 };
        public static double[] Mixed(double red, double blue, double yellow)
        {
            var o = new double[3]; for (int k = 0; k < 8; k++) { double w = ((k & 1) != 0 ? red : 1 - red) * ((k & 2) != 0 ? blue : 1 - blue) * ((k & 4) != 0 ? yellow : 1 - yellow); for (int c = 0; c < 3; c++) o[c] += CUBE[k][c] * w; } return o;
        }

        // ---- the cloth as a picture of SIZE × SIZE. Where everything lies is worked out once for each way to fold
        public const int SIZE = 128; sealed class Plan { public float[] Lies, Tied, Fray, Weave; } static readonly Dictionary<int, Plan> plans = new Dictionary<int, Plan>();
        static Plan Of(int fold, int size)
        {
            lock (plans)
            {
                if (plans.TryGetValue(fold * 1000 + size, out var p)) return p; int n = size * size; p = new Plan { Lies = new float[n], Tied = new float[n], Fray = new float[n], Weave = new float[n] }; for (int j = 0; j < size; j++) for (int i = 0; i < size; i++)
                {
                    double u = (i + .5) * 2 / size - 1, v = (j + .5) * 2 / size - 1; int k = j * size + i; p.Lies[k] = (float)Lies(fold, u, v, out double tied); p.Tied[k] = (float)tied; p.Fray[k] = (float)(.65 * Cloud(u * 11 + 30, v * 11 + 30, 4) + .35 * Cloud(u * 24 + 50, v * 24 + 50, 5)); double hem = 1 - Math.Max(Math.Abs(u), Math.Abs(v)); p.Weave[k] = (float)((1 + .045 * (Grain(i, j, 6) - .5) + .020 * ((i + j & 1) - .5)) * (hem > .035 && hem < .055 ? .90 : 1));
                }
                plans[fold * 1000 + size] = p; return p;
            }
        }
        // rows from below. linear: as the shader TerraMir/Canvas wants it (the root of the linear colour, clear 0); otherwise for a button
        public byte[] Picture(int size, bool linear)
        {
            var p = Of(Fold, size); var px = new byte[size * size * 4]; for (int k = 0; k < size * size; k++) { var c = Spot(p.Lies[k], p.Tied[k], p.Fray[k]); for (int q = 0; q < 3; q++) { double v = Math.Max(0, Math.Min(1, c[q] * p.Weave[k])); if (linear) v = Math.Sqrt(Evening.ToLinear(v)); px[k * 4 + q] = (byte)(v * 255 + .5); } px[k * 4 + 3] = (byte)(linear ? 0 : 255); } return px;
        }
        double[] Spot(double lies, double tied, double fray)
        {
            double a = 0, b = 0, c = 0; for (int n = 0; n < Dips.Count; n++) { var d = Dips[n]; if (d.Deep <= 0) continue; double t = Takes(n % 2 == 0 ? lies : 1 - lies, tied, fray, d.Deep); if (d.Vat == 0) a += (1 - a) * t; else if (d.Vat == 1) b += (1 - b) * t; else c += (1 - c) * t; } return Mixed(a, b, c);
        }
        public double[] At(double u, double v) { double s = Lies(Fold, u, v, out double tied); return Spot(s, tied, .5); }

        // ---- kept on the phone: "fold;vat,deep in hundredths;…"
        public string Saved => Fold + string.Concat(Dips.Select(d => ";" + d.Vat + "," + (int)Math.Round(d.Deep * 100)));
        public static Knotdye From(string s)
        {
            var q = (s ?? "").Split(';'); if (!int.TryParse(q[0], out int f) || f < 0 || f >= FOLDS) return null; var k = new Knotdye { Fold = f }; for (int n = 1; n < q.Length && n <= DIPS; n++) { var d = q[n].Split(','); if (d.Length != 2 || !int.TryParse(d[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int vat) || !int.TryParse(d[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int deep) || vat < 0 || vat >= VATS) return null; k.Dips.Add(new Dip(vat, Math.Max(0, Math.Min(FULL, deep / 100.0)))); } return k;
        }

        // ---- the bundle: a tube of cloth from its lower end (0) to its upper (1), as thick and as wide as the fold makes it
        // how high it is; half as wide and half as thick at a height; how deep its pleats are and how many go round
        static readonly double[] HIGH = { .118, .050, .100, .062, .092, .078 };
        public static double High(int fold) => HIGH[fold];
        static void Round(int fold, double s, out double wide, out double thick, out double pleat, out int pleats)
        {
            double belly = Math.Sqrt(Math.Max(0, 1 - (2 * s - 1) * (2 * s - 1))); switch (fold)
            {
                case 0: wide = thick = .006 + .021 * Math.Sqrt(s) + .020 * Soft(.80, 1, s) - .0045 * (Line(s - .22, .06) + Line(s - .44, .06) + Line(s - .66, .06) + Line(s - .84, .05)); pleat = .10 + .16 * s; pleats = 7; return;
                case 1: wide = .068; thick = .019; pleat = 0; pleats = 0; break;
                case 2: wide = .008 + .040 * s; thick = .009 + .011 * s; pleat = 0; pleats = 0; break;
                case 3: wide = .032; thick = .019; pleat = 0; pleats = 0; break;
                case 4: wide = .047 * belly + .001; thick = .0135 * Math.Min(1, belly * 1.6) + .001; pleat = .05; pleats = 9; return;
                default: wide = .040 * belly + .001; thick = .036 * belly + .001; pleat = .13; pleats = 6; return;
            }
            double end = Math.Min(1, Math.Min(s, 1 - s) / .10); end = Math.Sqrt(Math.Max(0, 1 - (1 - end) * (1 - end))); wide *= .80 + .20 * end; thick *= .55 + .45 * end;
        }
        public const int UP = 20, AROUND = 28;
        // pos, nor: x, y, z; uv: where on the cloth that spot is. Its lower end at y 0
        public static void Bundle(int fold, List<double> pos, List<double> nor, List<double> uv, List<int> tri)
        {
            double h = High(fold); double[] P(double s, double a)
            {
                Round(fold, s, out double wide, out double thick, out double pleat, out int pleats); double c = Math.Cos(a), d = Math.Sin(a); if (fold is 1 or 2 or 3) { double e = .34; c = Math.Sign(c) * Math.Pow(Math.Abs(c), e); d = Math.Sign(d) * Math.Pow(Math.Abs(d), e); if (fold != 3) { double zig = Math.Abs(((c + 1) * (fold == 1 ? 3.5 : 2.5)) % 1 - .5) * 2; thick *= .86 + .14 * zig; } } double k = pleats == 0 ? 1 : 1 + pleat * Math.Sin(a * pleats + s * (fold == 5 ? 9 : 2)) + (fold == 5 ? .08 * Math.Sin(a * 3 + s * 13) : 0);
                double x = wide * c * k, z = thick * d * k, y = h * s; if (fold == 1) y += .0035 * Math.Sin(c * 12) * s; return new[] { x, y, z };
            }
            int from = pos.Count / 3; for (int i = 0; i <= UP; i++) for (int j = 0; j <= AROUND; j++)
            {
                double s = (double)i / UP, a = 2 * Math.PI * j / AROUND; var p = P(s, a); var ds = Sub(P(Math.Min(1, s + .01), a), P(Math.Max(0, s - .01), a)); var da = Sub(P(s, a + .02), P(s, a - .02)); double nx = ds[1] * da[2] - ds[2] * da[1], ny = ds[2] * da[0] - ds[0] * da[2], nz = ds[0] * da[1] - ds[1] * da[0], l = Math.Sqrt(nx * nx + ny * ny + nz * nz); if (l < 1e-12) { nx = 0; ny = i == 0 ? -1 : 1; nz = 0; l = 1; } pos.AddRange(p); nor.Add(nx / l); nor.Add(ny / l); nor.Add(nz / l); Spotted(fold, s, (double)j / AROUND, out double u, out double v); uv.Add((u + 1) / 2); uv.Add((v + 1) / 2);
            }
            for (int i = 0; i < UP; i++) for (int j = 0; j < AROUND; j++) { int a = from + i * (AROUND + 1) + j; tri.AddRange(new[] { a, a + AROUND + 1, a + 1, a + 1, a + AROUND + 1, a + AROUND + 2 }); }
            // its ends
            for (int e = 0; e < 2; e++) { double s = e; int mid = pos.Count / 3; var c = new double[3]; for (int j = 0; j < AROUND; j++) { var p = P(s, 2 * Math.PI * j / AROUND); for (int q = 0; q < 3; q++) c[q] += p[q] / AROUND; } pos.AddRange(c); nor.AddRange(new double[] { 0, e == 0 ? -1 : 1, 0 }); Spotted(fold, s, .3, out double u, out double v); uv.Add((u + 1) / 2); uv.Add((v + 1) / 2); for (int j = 0; j <= AROUND; j++) { pos.AddRange(P(s, 2 * Math.PI * j / AROUND)); nor.AddRange(new double[] { 0, e == 0 ? -1 : 1, 0 }); uv.Add((u + 1) / 2); uv.Add((v + 1) / 2); } for (int j = 0; j < AROUND; j++) if (e == 0) tri.AddRange(new[] { mid, mid + 1 + j, mid + 2 + j }); else tri.AddRange(new[] { mid, mid + 2 + j, mid + 1 + j }); }
        }
        static double[] Sub(double[] a, double[] b) => new[] { a[0] - b[0], a[1] - b[1], a[2] - b[2] };
        // a spot of the cloth that lies so high in the bundle; around: 0 to 1
        static void Spotted(int fold, double s, double around, out double u, out double v)
        {
            s = Math.Max(.012, Math.Min(.988, s)); double to = Math.Abs(around * 2 - 1), a = 2 * Math.PI * around; switch (fold)
            {
                case 0: { double r = Math.Min(1.0, s * 1.28) * .99; u = r * Math.Cos(a) * .995; v = r * Math.Sin(a) * .995; return; }
                case 1: u = (1 + s) / 4; v = -.94 + 1.88 * to; return;
                case 2: { double w = (1 + s) / 2 / 9 * 2 * Math.PI, r = .20 + .74 * to; u = r * Math.Cos(w); v = r * Math.Sin(w); return; }
                case 3: u = s / 3; v = (s - .03) / 3 * (2 * to - 1); return;
                case 4: { double r = .12 + .80 * to, w = ((1 + s) / 2 - r * 1.9) / 3 * 2 * Math.PI; u = r * Math.Cos(w); v = r * Math.Sin(w); return; }
                default: u = .9 * Math.Cos(a) * Math.Sin(Math.PI * s); v = .9 * Math.Cos(Math.PI * s); return;
            }
        }
        // where the strings go round it: how high, how wide and thick it is there
        public static List<double[]> Ties(int fold) { var L = new List<double[]>(); foreach (double s in fold == 0 ? new[] { .22, .44, .66, .84 } : fold == 4 || fold == 5 ? new[] { .5 } : fold == 2 ? new[] { .36, .74 } : new double[0]) { Round(fold, s, out double w, out double t, out _, out _); L.Add(new[] { s * High(fold), w, t }); } return L; }
    }

    // what the phone remembers: the scarves on the rail (the last six), all kinds there have been, how many were dyed
    public sealed class Dyebook
    {
        public const int RAIL = 6; public readonly List<Knotdye> Kept = new List<Knotdye>(); public ulong Seen; public int Made, Given;      // Made: so many were hung here, Given: and so many given away (step U1253)
        // what hung there before the player's first ones
        static readonly string[] STOCK = { "0;1,62;2,48", "1;0,55", "2;2,80;0,42", "3;1,70", "4;0,58;2,66", "5;1,55;0,40" };
        public int Kinds { get { int n = 0; for (int k = 0; k < Knotdye.KINDS; k++) if ((Seen >> k & 1) != 0) n++; return n; } }
        public string Saved => Made + "," + Given + "|" + Seen.ToString(CultureInfo.InvariantCulture) + "|" + string.Join("|", Kept.Select(k => k.Saved));
        public static Dyebook From(string s)
        {
            var b = new Dyebook(); var q = (s ?? "").Split('|'); var n = q[0].Split(','); if (int.TryParse(n[0], out int made)) b.Made = Math.Max(0, made); if (n.Length > 1 && int.TryParse(n[1], out int given)) b.Given = Math.Max(0, given); if (q.Length > 1 && ulong.TryParse(q[1], out ulong seen)) b.Seen = seen & (1UL << Knotdye.KINDS) - 1; for (int k = 2; k < q.Length; k++) if (Knotdye.From(q[k]) is Knotdye d && d.Set != 0) b.Kept.Add(d); while (b.Kept.Count > RAIL) b.Kept.RemoveAt(0); return b;
        }
        // a new one: true when there has been none like it
        public bool Keep(Knotdye k) { if (k.Set == 0) return false; Made++; Kept.Add(k); while (Kept.Count > RAIL) Kept.RemoveAt(0); return Saw(k); }
        bool Saw(Knotdye k) { bool first = (Seen >> k.Kind & 1) == 0; Seen |= 1UL << k.Kind; return first; }
        // one that somebody wears now
        public bool Give(Knotdye k) { if (k.Set == 0) return false; Given++; return Saw(k); }
        // where it hangs: a scarf keeps its place, the next one takes that of the oldest
        public Knotdye Rail(int place) { for (int k = Kept.Count - 1; k >= 0; k--) if ((Made - (Kept.Count - k)) % RAIL == place) return Kept[k]; return Knotdye.From(STOCK[place]); }
        public int Newest => Made == 0 ? -1 : (Made - 1) % RAIL;
    }
}
