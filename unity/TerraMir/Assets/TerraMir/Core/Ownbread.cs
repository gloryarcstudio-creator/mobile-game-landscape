// Step U1242 «Испечь каравай»: a loaf as the player makes it in the bakery. A base (a high round loaf, a pie with berries, a ring-shaped kalach) and on it rounds of ornaments of dough: whatever the finger puts somewhere stands all
// round the middle at once, as many of them as there is room for, so that it is always a pattern. In the oven the dough goes from pale to golden to brown, the ornaments a little slower than what they lie on.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Ownbread
    {
        public enum Base { Loaf, Pie, Kalach }
        public enum Bit { Leaf, Flower, Rose, Ear, Bird, Curl, Berry, Plait, Cut, Poppy }
        // a round of ornaments: which, how far from the middle, where the first of them is, how many
        public sealed class Round { public Bit What; public double R, A; public int N; }

        public const double WIDE = .0580, CROWN = .0400, TUBE = .0185; public const int MOST = 8, BITS = 10, BASES = 3;      // how wide it is; the kalach: its ring and how thick it is; how many rounds there is room for
        public static readonly string[] BASENAMES = { "Каравай", "Пирог", "Калач" }, BITNAMES = { "Листья", "Цветы", "Розы", "Колосья", "Птички", "Завитки", "Ягоды", "Косичка", "Надрезы", "Мак" };
        static readonly string[] WITH = { "с листьями", "с цветами", "с розами", "с колосьями", "с птичками", "с завитками", "с ягодами", "с косичкой", "с надрезами", "с маком" }, AND = { "листьями", "цветами", "розами", "колосьями", "птичками", "завитками", "ягодами", "косичкой", "надрезами", "маком" };
        static readonly double[] ROOM = { .0122, .0138, .0160, .0112, .0210, .0165, .0112, .0068, .0150, .0118 }, LONG = { .0210, .0130, .0150, .0250, .0110, .0140, .0100, .0100, .0180, .0110 };      // how much of a round one of them takes, and how far it reaches outwards
        static readonly int[] COUNTS = { 4, 6, 8, 12, 16, 20, 24, 32, 40, 48 };

        public Base Kind; public double Baked; public int Nth; public readonly List<Round> Rounds = new List<Round>();

        // ---- its upper side: how high it is so far from the middle, and how steep
        public static double Top(Base kind, double r)
        {
            if (kind == Base.Loaf) { double q = Math.Min(1, r / WIDE); return .0120 + .0240 * Math.Pow(Math.Max(0, 1 - Math.Pow(q, 2.4)), .62); }
            if (kind == Base.Pie) { double q = (r - .0500) / .0078; return Math.Abs(q) < 1 ? Math.Max(.0120, .0100 + .0078 * Math.Sqrt(1 - q * q)) : .0120; }
            double d = (r - CROWN) / TUBE; return .0130 + .0165 * Math.Sqrt(Math.Max(0, 1 - d * d));
        }
        static double Steep(Base kind, double r) { const double e = .0015; double a = Math.Max(0, r - e), b = r + e; return Math.Max(-1.4, Math.Min(1.4, (Top(kind, b) - Top(kind, a)) / (b - a))); }
        // where ornaments can be put: not on the very edge; the kalach has a hole
        public static double Within(Base kind, double r) => kind == Base.Kalach ? Math.Max(CROWN - .0105, Math.Min(CROWN + .0105, r)) : Math.Max(0, Math.Min(kind == Base.Pie ? .0500 : .0520, r));

        // what would stand there if the finger let go: the round through this place
        public Round Laid(Bit what, double r, double a)
        {
            r = Within(Kind, r); double room = ROOM[(int)what]; if (Kind != Base.Kalach && r < room * .62 && what != Bit.Plait) return new Round { What = what, R = 0, A = a, N = 1 };
            double least = room * COUNTS[0] / (2 * Math.PI) * 1.05; if (r < least) r = least; int n = COUNTS[0]; foreach (int c in COUNTS) if (c * room <= 2 * Math.PI * r * 1.03) n = c;
            double step = 2 * Math.PI / n; foreach (var o in Rounds)      // it falls in with the last rounds: one under the other, or between two of them
            {
                if (o.N < 4) continue; double other = 2 * Math.PI / Math.Max(o.N, n), off = Wrap(a - o.A, other / 2); if (Math.Abs(off) < other * .11) a -= off;
            }
            return new Round { What = what, R = r, A = a % (2 * Math.PI), N = n };
            double Wrap(double x, double per) { x %= per; if (x > per / 2) x -= per; if (x < -per / 2) x += per; return x; }
        }
        public bool Put(Round o) { if (Rounds.Count >= MOST || o == null) return false; Rounds.Add(o); return true; }

        // where one of a round stands: a matrix whose y looks up from the loaf and whose z looks outwards
        public void Stand(Round o, int k, double[] m, Ownbread under = null)
        {
            double a = o.A + 2 * Math.PI * k / Math.Max(1, o.N), s = Math.Sin(a), c = Math.Cos(a), g = o.N == 1 ? 0 : Steep(Kind, o.R), l = Math.Sqrt(1 + g * g), y = Top(Kind, o.R) - .0008; int at = Rounds.IndexOf(o), before = at < 0 ? Rounds.Count : at;
            for (int q = 0; q < before; q++) { var b = Rounds[q]; double near = (LONG[(int)b.What] + LONG[(int)o.What]) / 2 * .72; if (Math.Abs(b.R - o.R) < near && b.What != Bit.Cut && b.What != Bit.Poppy) y += .0019; }
            double[] up = { -g * s / l, 1 / l, -g * c / l }, outward = { s / l, g / l, c / l }, side = { up[1] * outward[2] - up[2] * outward[1], up[2] * outward[0] - up[0] * outward[2], up[0] * outward[1] - up[1] * outward[0] };
            for (int i = 0; i < 3; i++) { m[i] = side[i]; m[4 + i] = up[i]; m[8 + i] = outward[i]; } m[12] = o.R * s; m[13] = y; m[14] = o.R * c; m[3] = m[7] = m[11] = 0; m[15] = 1;
        }
        // how high the whole of it stands
        public double High => Kind == Base.Loaf ? .0400 : Kind == Base.Pie ? .0210 : .0330;

        // ---- what it is called
        public string Name
        {
            get
            {
                string kind = BASENAMES[(int)Kind]; var seen = new List<Bit>(); foreach (var o in Rounds.OrderByDescending(o => o.What == Bit.Cut || o.What == Bit.Poppy ? 0 : 1)) if (!seen.Contains(o.What)) seen.Add(o.What);
                if (Kind == Base.Pie) { seen.Remove(Bit.Berry); if (seen.Count == 0) return "Пирог с ягодами"; } return seen.Count == 0 ? kind : seen.Count == 1 ? kind + " " + WITH[(int)seen[0]] : kind + " " + WITH[(int)seen[0]] + " и " + AND[(int)seen[1]];
            }
        }
        // how it has come out: 0 … 3
        public const double GOLDEN = .72, BROWN = 1.14, BURNT = 1.40; public int Done => Baked < .34 ? 0 : Baked < GOLDEN ? 1 : Baked <= BROWN ? 2 : 3;
        static readonly string[] OUT = { "Совсем светлый, мягкий, как облако", "Нежный, с тонкой корочкой", "Румяный, в самый раз!", "Поджаристый, с хрустящей корочкой" }; public string Crust => OUT[Done];

        // ---- kept as text: base, how far it is baked, then the rounds
        static string N(double x, int k) => Math.Round(x * k).ToString(CultureInfo.InvariantCulture);
        public string Saved => (int)Kind + "," + N(Baked, 100) + string.Concat(Rounds.Select(o => "," + (int)o.What + "." + N(o.R, 10000) + "." + N((o.A % (2 * Math.PI) + 2 * Math.PI) % (2 * Math.PI), 1000) + "." + o.N));
        public static Ownbread Read(string s)
        {
            if (string.IsNullOrEmpty(s)) return null; var q = s.Split(','); if (q.Length < 2 || !int.TryParse(q[0], out int kind) || kind < 0 || kind >= BASES || !int.TryParse(q[1], out int baked)) return null; var b = new Ownbread { Kind = (Base)kind, Baked = Math.Max(0, Math.Min(BURNT, baked / 100.0)) };
            for (int k = 2; k < q.Length && b.Rounds.Count < MOST; k++) { var w = q[k].Split('.'); if (w.Length != 4 || !int.TryParse(w[0], out int what) || what < 0 || what >= BITS || !int.TryParse(w[1], out int r) || !int.TryParse(w[2], out int a) || !int.TryParse(w[3], out int n) || n < 1 || n > COUNTS[COUNTS.Length - 1]) return null; b.Rounds.Add(new Round { What = (Bit)what, R = n == 1 ? 0 : Within(b.Kind, r / 10000.0), A = a / 1000.0, N = n }); } return b;
        }
    }

    public static partial class Herds
    {
        // the colour of dough in the oven: how far it is baked, 0 … 1.4
        static double[] Obcrust(double b) { double[][] tone = { C(.880, .790, .610), C(.860, .640, .330), C(.760, .430, .130), C(.560, .265, .070), C(.270, .110, .038) }; double[] at = { 0, .35, .72, 1.0, 1.4 }; for (int k = 1; k < at.Length; k++) if (b <= at[k]) return Mix(tone[k - 1], tone[k], Math.Max(0, (b - at[k - 1]) / (at[k] - at[k - 1]))); return tone[tone.Length - 1]; }
        const double OBSLOW = .74;      // what lies on it stays so much paler

        // the base by itself
        public static void Obbase(Sculpt m, Ownbread.Base kind, double baked)
        {
            double[] crust = Obcrust(baked), low = Lit(Obcrust(baked * .8), .86); if (kind == Ownbread.Base.Kalach)
            {
                const int ALONG = 44, ROUND = 14; int from = m.Count, first = m.Tri.Count; for (int k = 0; k < ALONG; k++) for (int q = 0; q < ROUND; q++)
                    {
                        double a = 2 * Math.PI * k / ALONG, w = 2 * Math.PI * q / ROUND, x = Math.Cos(w), y = Math.Sin(w), r = Ownbread.CROWN + Ownbread.TUBE * x, h = y > 0 ? .0130 + .0165 * y : .0130 + .0130 * y; m.Corner(C(r * Math.Sin(a), Math.Max(0, h), r * Math.Cos(a)), C(x / Ownbread.TUBE * Math.Sin(a), y / .0160, x / Ownbread.TUBE * Math.Cos(a)), Mix(low, crust, Ease(-.5, .35, y)));
                    }
                for (int k = 0; k < ALONG; k++) for (int q = 0; q < ROUND; q++) { int a = from + k * ROUND + q, b = from + k * ROUND + (q + 1) % ROUND, c = from + (k + 1) % ALONG * ROUND + q, d = from + (k + 1) % ALONG * ROUND + (q + 1) % ROUND; m.Lay(a, b, c); m.Lay(b, d, c); } m.Settle(first); return;
            }
            bool pie = kind == Ownbread.Base.Pie; var rows = new List<double[]> { new[] { 0, 0.0 }, new[] { .0480, 0.0 }, new[] { .0550, .0030 }, new[] { pie ? .0575 : .0578, pie ? .0070 : .0080 } };
            if (pie) for (int k = 0; k <= 8; k++) { double a = Math.PI * (k / 8.0) * .92, x = Math.Cos(a), y = Math.Sin(a); rows.Add(new[] { .0500 + .0078 * x, .0100 + .0078 * y }); } else for (int k = 0; k < 12; k++) { double r = Ownbread.WIDE * Math.Cos(Math.PI / 2 * k / 12); rows.Add(new[] { r, Ownbread.Top(kind, r) }); }
            if (pie) { rows.Add(new[] { .0418, .0110 }); rows.Add(new[] { .0418, .0110 }); for (int k = 1; k <= 4; k++) rows.Add(new[] { .0418 * (1 - k / 4.0), .0112 + .0012 * k / 4.0 }); } else rows.Add(new[] { 0, Ownbread.Top(kind, 0) });
            var form = new double[rows.Count, 2]; for (int k = 0; k < rows.Count; k++) { form[k, 0] = rows[k][0]; form[k, 1] = rows[k][1]; } double[] jam = Mix(C(.460, .028, .050), C(.240, .014, .030), Math.Min(1, baked)); int edge = pie ? 13 : 99;
            Turn(m, form, pie ? 48 : 36, (k, w) => k < 2 ? Lit(low, .8) : k < 4 ? low : k > edge ? Lit(jam, .80 + .50 * Sculpt.Dice(k * 7 + Math.Round(w * 9), 41)) : pie ? Mix(crust, low, .5 + .5 * Math.Cos(w * 24)) : Mix(low, crust, Ease(4, 7, k)), (k, w) => pie && k > 2 && k < 12 ? 1 + .012 * Math.Cos(w * 24) : 1);
            if (!pie) return; for (int k = 0; k < 34; k++) { double a = k * 2.39996, r = .0385 * Math.Sqrt((k + .6) / 34); double s = .0033 + .0012 * Sculpt.Dice(k, 42); Orb(m, C(r * Math.Sin(a), .0110, r * Math.Cos(a)), s, s * .52, s, y => Mix(jam, C(.720, .100, .090), Ease(.2, 1, y) * (1 - .4 * Math.Min(1, baked))), 7, 4); }
        }

        // one ornament, as it lies on the loaf: y up, z outwards
        public static void Obbit(Sculpt m, int what, double baked)
        {
            double b = baked * OBSLOW; double[] c = Obcrust(b), deep = Lit(Obcrust(Math.Min(1.4, b + .30)), baked <= 0 ? .84 : .92), pale = Lit(Obcrust(b * .7), 1.06); var up = C(0, 1, 0);
            switch ((Ownbread.Bit)what)
            {
                case Ownbread.Bit.Leaf:
                    Plate(m, 6, 8, (s, t) => { double x = s * 2 - 1, w = .0052 * Math.Pow(Math.Sin(Math.PI * Math.Min(1, .05 + .95 * Math.Pow(t, .85))), .80); return C(x * w, .0014 + .0024 * (1 - x * x) * Math.Sin(Math.PI * (.1 + .8 * t)) - .0011 * Math.Exp(-x * x * 40), -.0100 + .0205 * t); }, (s, t) => .0009, (s, t, side) => { double x = Math.Abs(s * 2 - 1); return x < .2 ? deep : Mix(c, deep, .55 * Math.Max(0, Math.Sin((t * 5.5 - x * 1.6) * Math.PI * 2) - .35)); }); break;
                case Ownbread.Bit.Flower:
                    for (int k = 0; k < 5; k++) { double a = 2 * Math.PI * k / 5; Posed(m, C(.0042 * Math.Sin(a), .0022, .0042 * Math.Cos(a)), C(-.25 * Math.Sin(a), 1, -.25 * Math.Cos(a)), C(Math.Sin(a), 0, Math.Cos(a)), q => Orb(q, C(0, 0, 0), .0031, .0017, .0038, y => Mix(c, pale, Ease(0, 1, y)), 8, 5)); } Orb(m, C(0, .0034, 0), .0021, .0018, .0021, y => Mix(Lit(C(.860, .480, .080), 1 - .35 * Math.Min(1, b)), deep, Ease(.1, -.6, y)), 8, 5); break;
                case Ownbread.Bit.Rose:
                    for (int k = 0; k < 6; k++) { double a = 2 * Math.PI * k / 6; Petal(a, .0052, .0026, .95, .0040, .0034); } for (int k = 0; k < 4; k++) { double a = 2 * Math.PI * (k + .5) / 4; Petal(a, .0028, .0044, .55, .0032, .0032); } Orb(m, C(0, .0052, 0), .0019, .0031, .0019, y => Mix(deep, c, Ease(-.2, .9, y)), 8, 5); break;
                    void Petal(double a, double r, double y, double lean, double wide, double tall) => Posed(m, C(r * Math.Sin(a), y, r * Math.Cos(a)), C(Math.Sin(a), lean, Math.Cos(a)), up, q => Orb(q, C(0, 0, 0), wide, .0010, tall, v => v > 0 ? Mix(c, pale, .4) : deep, 8, 4));
                case Ownbread.Bit.Ear:
                    m.Stick(new[] { C(0, .0012, -.0125), C(.0006, .0016, -.0060), C(0, .0018, .0040) }, new[] { .0010, .0011, .0009 }, deep, t => 1, 6); for (int k = 0; k < 4; k++) foreach (int e in new[] { -1, 1 }) { double z = -.0050 + .0040 * k; Posed(m, C(e * .0022, .0026, z + .0012), C(e * .62, .12, 1), up, q => Orb(q, C(0, 0, 0), .0017, .0036, .0017, y => Mix(c, deep, Ease(-.2, -1, y)), 7, 5)); } Posed(m, C(0, .0026, .0122), C(0, .05, 1), up, q => Orb(q, C(0, 0, 0), .0017, .0036, .0017, y => c, 7, 5)); break;
                case Ownbread.Bit.Bird:
                    foreach (int k in new[] { -1, 0, 1 }) m.Stick(new[] { C(-.0030, .0030, .0006 * k), C(-.0078, .0030, .0017 * k), C(-.0112, .0036, .0034 * k) }, new[] { .0016, .0018, .0015 }, k == 0 ? c : Mix(c, deep, .4), t => 1, 7); Orb(m, C(0, .0034, 0), .0064, .0036, .0040, y => Mix(c, deep, Ease(0, -1, y)), 10, 6); Orb(m, C(.0062, .0052, 0), .0029, .0028, .0027, y => c, 9, 6); m.Stick(new[] { C(.0084, .0050, 0), C(.0112, .0044, 0) }, new[] { .0010, .0002 }, deep, t => 1, 6);
                    foreach (int e in new[] { -1, 1 }) { Posed(m, C(-.0012, .0050, e * .0026), C(-.10, 1, e * .75), C(-1, 0, 0), q => Orb(q, C(0, 0, 0), .0021, .0010, .0046, y => pale, 8, 4)); Orb(m, C(.0072, .0066, e * .0016), .0006, .0006, .0006, y => C(.040, .024, .018), 6, 4); } break;
                case Ownbread.Bit.Curl:
                    { const int N = 20; var at = new List<double[]>(); var wide = new List<double>(); for (int k = 0; k <= N; k++) { double t = (double)k / N, a = t * Math.PI * 2 * 1.75, r = .0008 + .0056 * t; at.Add(C(r * Math.Sin(a), .0018 + .0012 * (1 - t), -r * Math.Cos(a))); wide.Add(.0017 * (1 - .55 * Ease(.75, 1, t))); } m.Stick(at, wide, c, t => .92 + .12 * t, 7); } break;
                case Ownbread.Bit.Berry:
                    { double[] red = Mix(C(.720, .035, .035), C(.360, .018, .022), Math.Min(1, baked * .9)); Orb(m, C(0, .0044, 0), .0046, .0045, .0046, y => Mix(red, C(.980, .330, .270), .55 * Ease(.55, 1, y)), 11, 7); Orb(m, C(0, .0087, 0), .0011, .0005, .0011, y => C(.120, .050, .020), 6, 4); } break;
                case Ownbread.Bit.Plait:
                    foreach (int e in new[] { -1, 1 }) Posed(m, C(0, .0022, e * .0021), C(1, 0, -e * .80), up, q => Orb(q, C(0, 0, 0), .0025, .0055, .0024, y => Mix(c, deep, Ease(.35, 1, Math.Abs(y))), 8, 6)); break;
                case Ownbread.Bit.Cut:
                    { double[] crumb = baked <= 0 ? Lit(c, .80) : Mix(C(.930, .830, .640), c, .18 + .16 * Math.Min(1, baked)); Posed(m, C(0, 0, 0), up, C(.55, 0, .84), q => Plate(q, 8, 8, (s, t) => { double x = s * 2 - 1, w = .0034 * Math.Pow(Math.Sin(Math.PI * (.03 + .94 * t)), .7); return C(x * w, .0006 + .0017 * Math.Pow(Math.Abs(x), 2.2) * Math.Sin(Math.PI * t), -.0100 + .0200 * t); }, (s, t) => .0006, (s, t, side) => Math.Abs(s * 2 - 1) > .7 || side == 0 ? c : crumb)); } break;
                default: for (int k = 0; k < 11; k++) { double a = k * 2.39996, r = .0050 * Math.Sqrt((k + .5) / 11); Orb(m, C(r * Math.Sin(a), .0012, r * Math.Cos(a)), .00072, .00058, .00072, y => C(.030, .030, .046), 6, 4); } break;
            }
        }

        // the whole of it
        public static void Ownloaf(Sculpt m, Ownbread b, double baked)
        {
            Obbase(m, b.Kind, baked); var at = new double[16]; foreach (var o in b.Rounds)
            {
                int from = m.Count, first = m.Tri.Count; Obbit(m, (int)o.What, baked); int n = m.Count - from, tri = m.Tri.Count - first; var pos = m.Pos.GetRange(from * 3, n * 3); var nor = m.Nor.GetRange(from * 3, n * 3); var col = m.Col.GetRange(from * 3, n * 3); var faces = m.Tri.GetRange(first, tri);
                for (int k = 0; k < o.N; k++)
                {
                    b.Stand(o, k, at); int start = k == 0 ? from : m.Count; if (k > 0) { m.Pos.AddRange(pos); m.Nor.AddRange(nor); m.Col.AddRange(col); foreach (int t in faces) m.Tri.Add(t - from + start); }
                    for (int q = 0; q < n; q++) { int i = (start + q) * 3; double x = pos[q * 3], y = pos[q * 3 + 1], z = pos[q * 3 + 2], u = nor[q * 3], v = nor[q * 3 + 1], w = nor[q * 3 + 2]; for (int j = 0; j < 3; j++) { m.Pos[i + j] = at[j] * x + at[4 + j] * y + at[8 + j] * z + at[12 + j]; m.Nor[i + j] = at[j] * u + at[4 + j] * v + at[8 + j] * w; } }
                }
            }
        }
        // a round cloth of linen with a stitched border, which the loaf lies on when it is done
        public static void Obcloth(Sculpt m) => Turn(m, new[,] { { .0740, .0004 }, { .0742, .0012 }, { .0700, .0015 }, { .0700, .0015 }, { .0660, .0015 }, { .0660, .0015 }, { .0640, .0015 }, { .0640, .0015 }, { .0300, .0013 }, { 0, .0013 } }, 64, (k, w) => k is 3 or 4 ? Math.Cos(w * 32) > 0 ? C(.700, .110, .075) : C(.900, .860, .770) : C(.900, .860, .770), (k, w) => k < 2 ? 1 + .022 * Math.Abs(Math.Cos(w * 16)) : 1);
        // models of their own: each ornament on a little piece of dough for its button, the three bases, and a loaf to look at
        static void Obtile(Sculpt m, int what) { double[] c = Obcrust(.86); Turn(m, new[,] { { 0, 0 }, { .0120, 0 }, { .0150, .0016 }, { .0146, .0036 }, { .0110, .0048 }, { 0, .0052 } }, 26, (k, w) => k < 2 ? Lit(c, .8) : c); Ornaments.Put(m, q => { if (what == (int)Ownbread.Bit.Plait) for (int k = -1; k <= 1; k++) Ornaments.Put(q, x => Obbit(x, what, .55), C(k * .0068, 0, 0), 1); else Obbit(q, what, .55); }, C(0, .0046, 0), what == (int)Ownbread.Bit.Berry || what == (int)Ownbread.Bit.Poppy ? 1.35 : 1.12); }
        static Ownbread Obshown(int kind)
        {
            var b = new Ownbread { Kind = (Ownbread.Base)kind, Baked = .95 }; void On(Ownbread.Bit what, double r, double a) => b.Put(b.Laid(what, r, a)); if (kind == 0) { On(Ownbread.Bit.Plait, .050, 0); On(Ownbread.Bit.Leaf, .034, 0); On(Ownbread.Bit.Flower, .022, .4); On(Ownbread.Bit.Rose, 0, 0); } else if (kind == 1) { On(Ownbread.Bit.Leaf, .030, 0); On(Ownbread.Bit.Curl, .016, .3); On(Ownbread.Bit.Flower, 0, 0); } else { On(Ownbread.Bit.Plait, .040, 0); On(Ownbread.Bit.Berry, .040, .1); } return b;
        }
        static void Obmodel(Sculpt m, int kind) { var b = Obshown(kind); Ownloaf(m, b, b.Baked); }
    }
}
