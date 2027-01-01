// Step U1234 «Гончарный круг»: a pot as the player shapes it. Nine rings of clay one over the other, each so wide, and how high the whole of it is. The wall goes where the finger leads it, and the rings near by go along; what
// is drawn up gets narrower, what is pressed out gets lower, for there is only so much clay. What it has become is read from its outline: a bowl, a jug, a vase. Afterwards it is glazed and painted.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Claypot
    {
        public const int RINGS = 9; public const double LEAST = .0140, MOST = .0780, LOW = .0420, HIGH = .1650, WALL = .0055;
        public readonly double[] R = new double[RINGS]; public double H; public int Glaze, Motif, Nth;      // Nth: which of the player's it is
       
        public double Wide { get { double w = 0; foreach (double r in R) w = Math.Max(w, r); return w; } }

        public struct Paint { public string Name; public int Hex, With; }      // With: what is painted on it
        public static readonly Paint[] GLAZES =
        {
            new Paint { Name = "Терракота", Hex = 0xb9683c, With = 0xf3e6cc }, new Paint { Name = "Сливки", Hex = 0xf1e5cb, With = 0x3f6f9c }, new Paint { Name = "Небо", Hex = 0x86b9dc, With = 0xfbf5e6 }, new Paint { Name = "Лагуна", Hex = 0x2f9a98, With = 0xf6e7b8 },
            new Paint { Name = "Трава", Hex = 0x86a95c, With = 0xfaf3da }, new Paint { Name = "Мёд", Hex = 0xdf9f38, With = 0x7c3d1e }, new Paint { Name = "Вишня", Hex = 0xab3a42, With = 0xf7dfc0 }, new Paint { Name = "Ночь", Hex = 0x2f4379, With = 0xf2d58a },
        };
        public static readonly string[] MOTIFS = { "Гладкий", "Полоски", "Волны", "Горошек", "Цветы", "Потёки" };

        // a lump on the wheel, just opened with the thumbs
        public static Claypot Lump() { var p = new Claypot { H = .0640 }; for (int k = 0; k < RINGS; k++) { double t = (double)k / (RINGS - 1); p.R[k] = .0500 + .0050 * Math.Sin(Math.PI * t) - .0060 * t * t; } return p; }

        // how wide it is so high up, 0 … 1
        public double At(double t)
        {
            double q = Math.Max(0, Math.Min(1, t)) * (RINGS - 1); int k = Math.Min(RINGS - 2, (int)q); double f = q - k, a = R[Math.Max(0, k - 1)], b = R[k], c = R[k + 1], d = R[Math.Min(RINGS - 1, k + 2)];
            double r = b + .5 * f * (c - a + f * (2 * a - 5 * b + 4 * c - d + f * (3 * (b - c) + d - a))); return Math.Max(LEAST * .8, Math.Min(MOST * 1.03, r));
        }

        // the finger holds the wall so high up and has gone so far outwards and upwards
        public void Draw(double t, double outward, double up)
        {
            t = Math.Max(0, Math.Min(1, t)); double Mean() { double s = 0; foreach (double r in R) s += r; return s / RINGS; } double mean = Mean();
            if (outward != 0) { for (int k = 0; k < RINGS; k++) { double d = ((double)k / (RINGS - 1) - t) / .19; R[k] = Hold(R[k] + outward * Math.Exp(-d * d), k); } H = Math.Max(LOW, Math.Min(HIGH, H * Math.Pow(mean / Mean(), .30))); }
            if (up != 0) { double was = H; H = Math.Max(LOW, Math.Min(HIGH, H + up / Math.Max(.35, t))); double thin = Math.Pow(was / H, .30); for (int k = 0; k < RINGS; k++) R[k] = Hold(R[k] * thin, k); }
            Settle();
        }
        static double Hold(double r, int k) => Math.Max(k == 0 ? .0240 : LEAST, Math.Min(k == 0 ? .0620 : MOST, r));
        // wet clay stands, but no wall hangs in the air: two rings that are too far apart come nearer to each other
        void Settle() { double most = 1.30 * H / (RINGS - 1); for (int n = 0; n < 3; n++) for (int k = 0; k < RINGS - 1; k++) { double d = R[k + 1] - R[k], over = Math.Abs(d) - most; if (over <= 0) continue; over *= .5 * Math.Sign(d); R[k] = Hold(R[k] + over, k); R[k + 1] = Hold(R[k + 1] - over, k + 1); } }

        // ---- what it has become
        public string Name
        {
            get
            {
                double wide = Wide, high = H / (2 * wide), neck = double.MaxValue, mouth = R[RINGS - 1] / wide; for (int k = RINGS / 2; k < RINGS; k++) neck = Math.Min(neck, R[k] / wide); int at = Array.FindIndex(R, r => r >= wide - 1e-9); bool she = false; string what;
                double stem = double.MaxValue; for (int k = 1; k < RINGS - 3; k++) stem = Math.Min(stem, R[k] / wide); if (high > .80 && stem < .52 && mouth > .78 && R[0] / wide > stem + .12) what = "кубок"; else if (high < .62) { what = mouth > .86 ? high < .34 ? "тарелка" : "миска" : "плошка"; she = true; } else if (high < 1.12) { if (mouth > .93) { what = "чаша"; she = true; } else what = neck < .62 ? "кувшинчик" : "горшок"; }
                else if (neck < .46) { what = high > 1.5 ? "бутыль" : "кувшин"; she = high > 1.5; } else if (high < 1.45 && neck < .80) what = "кувшин"; else if (neck > .88) what = "стакан"; else { what = "ваза"; she = true; }
                double least = double.MaxValue; int thin = 0; for (int k = 0; k < RINGS; k++) if (R[k] < least) { least = R[k]; thin = k; } string how = high > 1.75 ? "стройн" : thin > 1 && thin < RINGS - 2 && mouth > .8 && neck < .75 ? "расклёшенн" : at >= 1 && at <= 3 && mouth < .72 ? "пузат" : at >= 5 && at < RINGS - 1 && R[0] / wide < .7 ? "плечист" : high < .5 ? "широк" : neck > .93 && R[0] / wide > .93 ? "ровн" : "ладн";
                string end = how == "широк" ? she ? "ая" : "ий" : she ? "ая" : "ый"; return char.ToUpperInvariant(how[0]) + how.Substring(1) + end + " " + what;
            }
        }

        // a bowl: one sees what is in it
        public bool Open => H / (2 * Wide) < .62 && R[RINGS - 1] > .80 * Wide;

        // ---- kept: tenths of a millimetre, then the glaze and the pattern
        public string Saved => string.Join(".", R.Concat(new[] { H }).Select(v => ((int)Math.Round(v * 1e4)).ToString(CultureInfo.InvariantCulture))) + "." + Glaze + "." + Motif;
        public static Claypot Read(string s)
        {
            var q = (s ?? "").Split('.'); if (q.Length != RINGS + 3) return null; var v = new int[q.Length]; for (int k = 0; k < q.Length; k++) if (!int.TryParse(q[k], NumberStyles.Integer, CultureInfo.InvariantCulture, out v[k]) || v[k] < 0) return null;
            var p = new Claypot { H = Math.Max(LOW, Math.Min(HIGH, v[RINGS] * 1e-4)), Glaze = Math.Min(GLAZES.Length - 1, v[RINGS + 1]), Motif = Math.Min(MOTIFS.Length - 1, v[RINGS + 2]) }; for (int k = 0; k < RINGS; k++) p.R[k] = Hold(v[k] * 1e-4, k); return p;
        }

        // ---- its form: always the same corners and triangles, so that it can be shaped anew on every frame. v of the picture goes from the foot up to the rim (RIM), then down on the inside
        public const int AROUND = 44, UP = 34, DOWN = 12, ROWS = 3 + UP + 2 + DOWN + 1; public const double RIM = .80;
        public static int Corners => ROWS * (AROUND + 1);
        // for Unity: its z looks the other way, which a thing that is the same all round does not show; only the triangles turn about
        public void Form(float[] at, float[] normal)
        {
            var r = new double[ROWS]; var y = new double[ROWS]; int n = 0; void Row(double a, double b) { r[n] = Math.Max(0, a); y[n++] = b; } double foot = .0030; Row(0, .0006); Row(At(0) * .90, 0); Row(At(0) * .975, foot * .35);
            for (int k = 0; k < UP; k++) { double t = (double)k / (UP - 1); Row(At(t), foot + (H - foot) * t); } double top = At(1); Row(top - WALL * .22, H + WALL * .30); Row(top - WALL * .78, H + WALL * .26);
            for (int k = 0; k < DOWN; k++) { double t = 1 - .88 * k / (DOWN - 1); Row(Math.Max(.0050, At(t) - WALL), foot + (H - foot) * t - (k == 0 ? WALL * .2 : 0)); } Row(0, foot + (H - foot) * .10);
            for (int k = 0, c = 0; k < ROWS; k++)
            {
                int a = Math.Max(0, k - 1), b = Math.Min(ROWS - 1, k + 1); double dr = r[b] - r[a], dy = y[b] - y[a], l = Math.Sqrt(dr * dr + dy * dy) + 1e-12; dr /= l; dy /= l; if (k == 0) { dy = 0; dr = 1; } if (k == ROWS - 1) { dy = 0; dr = -1; }
                for (int q = 0; q <= AROUND; q++, c += 3) { double w = 2 * Math.PI * (q % AROUND) / AROUND, co = Math.Cos(w), si = Math.Sin(w); at[c] = (float)(r[k] * co); at[c + 1] = (float)y[k]; at[c + 2] = (float)(r[k] * si); normal[c] = (float)(dy * co); normal[c + 1] = (float)-dr; normal[c + 2] = (float)(dy * si); }
            }
        }
        public static float[] Places() { var uv = new float[Corners * 2]; for (int k = 0, c = 0; k < ROWS; k++) for (int q = 0; q <= AROUND; q++, c += 2) { uv[c] = (float)q / AROUND; uv[c + 1] = (float)(k < 3 ? .004 * k : k < 3 + UP ? .01 + (RIM - .01) * (k - 3) / (UP - 1) : RIM + .01 + (1 - RIM - .01) * (k - 3 - UP) / (ROWS - 4 - UP)); } return uv; }
        public static int[] Faces()
        {
            var f = new List<int>(); for (int k = 0; k < ROWS - 1; k++) for (int q = 0; q < AROUND; q++) { int a = k * (AROUND + 1) + q, b = a + 1, c = a + AROUND + 1, d = c + 1; if (k > 0) { f.Add(a); f.Add(c); f.Add(b); } if (k < ROWS - 2) { f.Add(b); f.Add(c); f.Add(d); } } return f.ToArray();
        }

        // ---- its picture: bytes of sRGB with the shine as the fourth, rows from below. fired: not yet, or after the kiln
        public byte[] Skin(int wide, int high, bool fired)
        {
            var px = new byte[wide * high * 4]; var g = GLAZES[Glaze]; double belt = Belt(), half = Math.Min(.0300, H * .26); double size = At(belt / H);
            for (int j = 0, c = 0; j < high; j++)
            {
                double v = (j + .5) / high, t = v < RIM ? v / RIM : 1, y = t * H, r = At(t); bool inside = v >= RIM; double deep = inside ? (v - RIM) / (1 - RIM) : 0;
                for (int i = 0; i < wide; i++, c += 4)
                {
                    double w = 2 * Math.PI * (i + .5) / wide, grain = Dice(i, j); int hex = g.Hex; double shine = .9, clay = 0, with = 0, heart = 0;
                    if (Motif == MOTIFS.Length - 1) { double edge = .36 * H - .15 * H * Runs(w); clay = inside ? 0 : Step(edge + .0012, edge - .0012, y); shine *= 1 - .9 * clay; with = inside ? 0 : Step(edge + .0050, edge + .0016, y) * (1 - clay) * .35; }
                    else if (Motif > 0 && !inside) Ink(Motif, w, y - belt, half, r, size, out with, out heart);
                    if (!inside && y < .0040) { clay = Math.Max(clay, Step(.0040, .0026, y)); shine *= 1 - clay; } double light = (inside ? .86 - .42 * deep : 1) * (.965 + .07 * grain) * (1 + .05 * Math.Sin(y * 900));
                    for (int q = 0; q < 3; q++)
                    {
                        int s = 16 - 8 * q; double a = (hex >> s & 255) / 255.0, b = (g.With >> s & 255) / 255.0, m = (0xe0a63c >> s & 255) / 255.0, e = (0xb9683c >> s & 255) / 255.0; a += (b - a) * with; a += (m - a) * heart; a += (e - a) * clay; if (!fired) a = a * .62 + .30 * ((0xd8c9b4 >> s & 255) / 255.0) + .02; px[c + q] = (byte)Math.Max(0, Math.Min(255, a * light * 255));
                    }
                    px[c + 3] = (byte)(255 * (fired ? shine : .12));
                }
            }
            return px;
        }
        // a piece of the belt, for the button: with its glaze and its pattern
        public static byte[] Sample(int glaze, int motif, int wide, int high)
        {
            var px = new byte[wide * high * 4]; var g = GLAZES[glaze]; const double R = .0500, HALF = .0190; double tall = .0500, across = tall * wide / high; for (int j = 0, c = 0; j < high; j++) for (int i = 0; i < wide; i++, c += 4)
            {
                double y = ((j + .5) / high - .5) * tall, w = ((i + .5) / wide - .5) * across / R + 2 * Math.PI, with = 0, heart = 0, clay = 0; if (motif == MOTIFS.Length - 1) clay = Step(.0012, -.0012, y + .0110 + .0160 * Runs(w * 1.4) - .0060); else if (motif > 0) Ink(motif, w, y, HALF, R, R, out with, out heart);
                for (int q = 0; q < 3; q++) { int s = 16 - 8 * q; double a = (g.Hex >> s & 255) / 255.0; a += ((g.With >> s & 255) / 255.0 - a) * with; a += ((0xe0a63c >> s & 255) / 255.0 - a) * heart; a += ((0xb9683c >> s & 255) / 255.0 - a) * clay; px[c + q] = (byte)Math.Max(0, Math.Min(255, a * 255 * (1 + .10 * y / tall))); } px[c + 3] = 255;
            }
            return px;
        }
        // wet clay with the furrows of the fingers
        public static byte[] Wet(int wide, int high)
        {
            var px = new byte[wide * high * 4]; for (int j = 0, c = 0; j < high; j++) { double v = (j + .5) / high, deep = v < RIM ? 0 : (v - RIM) / (1 - RIM); for (int i = 0; i < wide; i++, c += 4) { double w = 2 * Math.PI * (i + .5) / wide, furrow = Math.Sin(v * 118 + .7 * Math.Sin(w) + w) * .5 + .5, light = (1 - .45 * deep) * (.88 + .15 * furrow + .05 * Dice(i, j)); px[c] = (byte)(202 * light); px[c + 1] = (byte)(134 * light); px[c + 2] = (byte)(94 * light); px[c + 3] = (byte)(255 * (.34 + .22 * furrow)); } }
            return px;
        }
        // where the painted belt goes: round the widest place, but neither at the foot nor at the rim
        double Belt() { double best = -1, at = .5; for (int k = 0; k <= 20; k++) { double t = .30 + .40 * k / 20, r = At(t) - .004 * Math.Abs(t - .55); if (r > best) { best = r; at = t; } } return at * H; }
        static double Runs(double w) { double a = .5 + .5 * Math.Sin(w * 5 + .8 * Math.Sin(w * 2)), b = .5 + .5 * Math.Sin(w * 8 + 2); return Math.Pow(a, 3) + .45 * Math.Pow(b, 4); }
        static double Step(double a, double b, double x) { double t = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t); }
        static double Dice(int i, int j) { uint h = (uint)(i * 374761393 + j * 668265263); h = (h ^ h >> 13) * 1274126177; return ((h ^ h >> 16) & 1023) / 1023.0; }
        static void Ink(int motif, double w, double y, double half, double r, double size, out double with, out double heart)
        {
            heart = 0; const double SOFT = .0007; double Line(double at, double thick) => Step(thick + SOFT, thick - SOFT, Math.Abs(y - at)); with = 0;
            if (motif == 1) { with = Math.Max(Math.Max(Line(half, .0016), Line(-half, .0016)), Math.Max(Line(half * .52, .0032), Line(-half * .52, .0032))); with = Math.Max(with, Line(0, .0010)); return; }
            if (motif == 2) { int n = Math.Max(5, (int)Math.Round(2 * Math.PI * size / .032)); double wave = half * .42 * Math.Sin(w * n); with = Math.Max(Line(wave, .0028), Math.Max(Line(half, .0015), Line(-half, .0015))); with = Math.Max(with, Line(wave + half * .34, .0011) * Step(0, 1, half * 1.0 - Math.Abs(y) > .002 ? 1 : 0)); return; }
            int many = Math.Max(5, (int)Math.Round(2 * Math.PI * size / (motif == 3 ? .0230 : .0420))); double step = 2 * Math.PI / many;
            if (motif == 3) { for (int row = -1; row <= 1; row++) { double a = w / step + (row & 1) * .5, u = (a - Math.Round(a)) * step * r, d = Math.Sqrt(u * u + (y - row * half * .68) * (y - row * half * .68)); with = Math.Max(with, Step(.0048 + SOFT, .0048 - SOFT, d)); } return; }
            double k = Math.Round(w / step), x = (w / step - k) * step * r, far = Math.Sqrt(x * x + y * y), angle = Math.Atan2(y, x), petal = .0150 * (.42 + .58 * Math.Sqrt(Math.Abs(Math.Cos(2.5 * angle + .6 * k)))); with = Step(petal + SOFT, petal - SOFT, far); heart = Step(.0042 + SOFT, .0042 - SOFT, far);
            double between = (w / step - Math.Floor(w / step) - .5) * step * r, leaf = Math.Sqrt(between * between * 5 + y * y); with = Math.Max(with, Step(.0075 + SOFT, .0075 - SOFT, leaf)); with = Math.Max(with, Math.Max(Line(half * .92, .0012), Line(-half * .92, .0012)));
        }
    }
}
