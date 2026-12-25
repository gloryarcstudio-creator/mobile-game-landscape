// Step U842: words painted into a picture, without Unity's text. The letters are those of the headings (Lora), kept at one size in Resources/TerraMir/caption.bytes (unity/tools/fonts/caption.py)
// and drawn smaller by taking the mean of the points that fall into one. A sign that is not among them is left out.
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace TerraMir.Core
{
    public sealed class Caption
    {
        struct Letter { public int Left, Top, Wide, High, At; public double Step; }      // Top: from the line down, so above it is negative; At: its first point
        readonly Dictionary<char, Letter> letters = new Dictionary<char, Letter>(); readonly byte[] points; public readonly int Size;

        public Caption(byte[] packed)
        {
            byte[] raw; using (var to = new MemoryStream()) { using (var from = new DeflateStream(new MemoryStream(packed), CompressionMode.Decompress)) from.CopyTo(to); raw = to.ToArray(); }
            if (raw.Length < 8 || raw[0] != 'T' || raw[1] != 'M' || raw[2] != 'C' || raw[3] != '1') throw new InvalidDataException("not the letters of a caption");
            int U(int k) => raw[k] | raw[k + 1] << 8; int S(int k) => (short)U(k); Size = U(4); int n = U(6), at = 0, body = 8 + n * 12; points = new byte[(raw.Length - body) * 2]; for (int k = 0; k < points.Length; k++) points[k] = (byte)((raw[body + k / 2] >> (k & 1) * 4 & 15) * 17);
            for (int k = 0; k < n; k++) { int o = 8 + k * 12; var l = new Letter { Left = S(o + 2), Top = S(o + 4), Wide = U(o + 6), High = U(o + 8), Step = U(o + 10) / 64.0, At = at }; letters[(char)U(o)] = l; at += l.Wide * l.High; }
        }

        public bool Has(char c) => letters.ContainsKey(c);
        public double Width(string s, double size) { double w = 0; foreach (char c in s) if (letters.TryGetValue(c, out var l)) w += l.Step; return w * size / Size; }
        // the largest size up to `size` at which the words are no wider than `wide`
        public double Fit(string s, double size, double wide) { double w = Width(s, size); return w > wide ? size * wide / w : size; }

        // into a picture of w × h points of four bytes, its lowest row first; x and line are counted from the left and from ABOVE, ink 0xRRGGBB
        public void Write(byte[] img, int w, int h, string s, double x, double line, double size, int ink, double strong = 1)
        {
            double k = Size / size, pen = x;
            foreach (char c in s)
            {
                if (!letters.TryGetValue(c, out var l)) continue; double left = pen + l.Left / k, top = line + l.Top / k; pen += l.Step / k; if (l.Wide == 0) continue;
                for (int j = (int)Math.Floor(top); j <= top + l.High / k; j++) for (int i = (int)Math.Floor(left); i <= left + l.Wide / k; i++) if (i >= 0 && j >= 0 && i < w && j < h) { double a = Mean(l, (i - left) * k, (j - top) * k, k); if (a > .004) Mix(img, ((h - 1 - j) * w + i) * 4, ink, a * strong); }
            }
        }
        // how much of the letter lies in the square of k × k of its points at (u, v)
        double Mean(Letter l, double u, double v, double k)
        {
            double sum = 0; for (int y = Math.Max(0, (int)Math.Floor(v)); y < l.High && y < v + k; y++) { double b = Math.Min(y + 1, v + k) - Math.Max(y, v); for (int x = Math.Max(0, (int)Math.Floor(u)); x < l.Wide && x < u + k; x++) sum += b * (Math.Min(x + 1, u + k) - Math.Max(x, u)) * points[l.At + y * l.Wide + x]; } return sum / (k * k * 255);
        }
        public static void Mix(byte[] img, int at, int ink, double a)
        {
            if (a <= 0) return; if (a > 1) a = 1;
            if (img[at + 3] < 255) { double under = img[at + 3] / 255.0 * (1 - a), all = a + under; for (int c = 0; c < 3; c++) img[at + c] = (byte)(((ink >> (16 - 8 * c) & 255) * a + img[at + c] * under) / all + .5); img[at + 3] = (byte)(all * 255 + .5); return; }      // over what is seen through
            img[at] = (byte)(img[at] + ((ink >> 16 & 255) - img[at]) * a + .5); img[at + 1] = (byte)(img[at + 1] + ((ink >> 8 & 255) - img[at + 1]) * a + .5); img[at + 2] = (byte)(img[at + 2] + ((ink & 255) - img[at + 2]) * a + .5);
        }
    }
}
