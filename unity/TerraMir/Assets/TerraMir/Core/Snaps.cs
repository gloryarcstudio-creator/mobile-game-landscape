// Step U1219: «Мои снимки». The photographs the player takes of the valley (Runtime/SnapPanel) stay in the game too, each as two files beside the save: as large as a phone shows it, and a small one for the page with all of them. A name says when
// the photograph was taken and which shape it has. Here: the names, their order, what is told about the day, and how a picture is made smaller.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace TerraMir.Core
{
    public static class Snaps
    {
        public const int MOST = 60, LARGE = 1280, SMALL = 360; public const string MARK = "s-", LESS = ".small", FORM = "yyyyMMdd-HHmmss", FOLDER = "snaps";      // so many are kept, the oldest goes; the longer side of both files
        static readonly string[] MONTHS = { "января", "февраля", "марта", "апреля", "мая", "июня", "июля", "августа", "сентября", "октября", "ноября", "декабря" };

        public static string Name(DateTime taken, Postcard.Of kind) => MARK + taken.ToString(FORM, CultureInfo.InvariantCulture) + "-" + (int)kind;
        public static bool Read(string name, out DateTime taken, out Postcard.Of kind)
        {
            taken = default; kind = Postcard.Of.Screen; if (name == null || name.Length != MARK.Length + FORM.Length + 2 || !name.StartsWith(MARK, StringComparison.Ordinal) || !DateTime.TryParseExact(name.Substring(MARK.Length, FORM.Length), FORM, CultureInfo.InvariantCulture, DateTimeStyles.None, out taken)) return false;
            int k = name[name.Length - 1] - '0'; if (name[name.Length - 2] != '-' || k < 0 || k >= Postcard.ALL.Length) return false; kind = (Postcard.Of)k; return true;
        }
        // the newest first; what is not a photograph of ours is left out
        public static void Order(List<string> names) { names.RemoveAll(n => !Read(n, out _, out _)); names.Sort((a, b) => { int by = string.CompareOrdinal(b, 0, a, 0, MARK.Length + FORM.Length); return by != 0 ? by : string.CompareOrdinal(b, a); }); }

        public static string When(DateTime taken, DateTime now)
        {
            string clock = taken.Hour + ":" + taken.Minute.ToString("00"); int days = (now.Date - taken.Date).Days; if (days == 0) return "Сегодня, " + clock; if (days == 1) return "Вчера, " + clock; return taken.Day + " " + MONTHS[taken.Month - 1] + (taken.Year != now.Year ? " " + taken.Year : "") + ", " + clock;
        }
        public static string Count(int n) => n == 0 ? "Пока ни одного" : n + " " + (n % 10 == 1 && n % 100 != 11 ? "снимок" : n % 10 >= 2 && n % 10 <= 4 && (n % 100 < 12 || n % 100 > 14) ? "снимка" : "снимков") + (n >= MOST ? ", новый займёт место самого старого" : "");

        // as large as it may be, never larger than it is
        public static (int W, int H) Fit(int w, int h, int most) { double k = Math.Min(1, most / (double)Math.Max(w, h)); return (Math.Max(1, (int)Math.Round(w * k)), Math.Max(1, (int)Math.Round(h * k))); }
        // every new point is the mean of all the old ones under it: 4 bytes a point
        public static byte[] Smaller(byte[] px, int w, int h, int wide, int high)
        {
            if (px.Length < w * h * 4) throw new ArgumentException("a picture of " + w + " × " + h + " has more points"); var o = new byte[wide * high * 4]; if (wide == w && high == h) { Buffer.BlockCopy(px, 0, o, 0, o.Length); return o; } double kx = w / (double)wide, ky = h / (double)high; var row = new double[wide * 3]; var from = new int[wide + 1]; for (int i = 0; i <= wide; i++) from[i] = Math.Min(w, (int)(i * kx));
            for (int j = 0; j < high; j++)
            {
                Array.Clear(row, 0, row.Length); int j0 = (int)(j * ky), j1 = Math.Max(j0 + 1, Math.Min(h, (int)((j + 1) * ky))); for (int y = j0; y < j1; y++) for (int i = 0; i < wide; i++) { int i0 = from[i], i1 = Math.Max(i0 + 1, from[i + 1]); int r = 0, g = 0, b = 0; for (int x = i0, at = (y * w + i0) * 4; x < i1; x++, at += 4) { r += px[at]; g += px[at + 1]; b += px[at + 2]; } double n = i1 - i0; row[i * 3] += r / n; row[i * 3 + 1] += g / n; row[i * 3 + 2] += b / n; }
                for (int i = 0, to = j * wide * 4; i < wide; i++, to += 4) { double n = j1 - j0; o[to] = (byte)(row[i * 3] / n + .5); o[to + 1] = (byte)(row[i * 3 + 1] / n + .5); o[to + 2] = (byte)(row[i * 3 + 2] / n + .5); o[to + 3] = 255; }
            }
            return o;
        }
    }
}
