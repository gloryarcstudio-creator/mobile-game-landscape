// Step U840: the whole game as a text, to be sent to another phone (the page's «Перенести сохранение» gave its JSON of seventy thousand signs, which no messenger takes in one piece).
// The save is packed (gzip, which also has its check sum) and written in lines of sixty-four signs between two marks. Reading is patient: a messenger that cuts the text puts names, dates and
// empty lines between its parts, and those are left out.
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace TerraMir.Core
{
    public static class WorldCopy
    {
        public const string HEAD = "TERRAMIR-1", END = "TERRAMIR-END"; public const int LINE = 64, MOST = 8 << 20;      // no save is as large as MOST bytes; a text that unpacks to more is not one

        public static string Pack(string json)
        {
            byte[] raw = Encoding.UTF8.GetBytes(json); string all;
            using (var to = new MemoryStream()) { using (var zip = new GZipStream(to, CompressionLevel.Optimal, true)) zip.Write(raw, 0, raw.Length); all = Convert.ToBase64String(to.ToArray()); }
            var s = new StringBuilder(all.Length * 66 / 64 + 40).Append(HEAD).Append('\n');
            for (int k = 0; k < all.Length; k += LINE) s.Append(all, k, Math.Min(LINE, all.Length - k)).Append('\n');
            return s.Append(END).ToString();
        }

        // the save's JSON, or null and in `why` what is wrong with the text
        public static string Open(string text, out string why)
        {
            why = "В буфере нет текста мира. Скопируйте присланный текст целиком"; if (string.IsNullOrEmpty(text)) return null;
            int a = text.IndexOf(HEAD, StringComparison.Ordinal); if (a < 0) return Bare(text); int z = text.LastIndexOf(END, StringComparison.Ordinal);
            if (z < a) { why = "Текст скопирован не до конца: последняя строка в нём " + END; return null; }
            string body = text.Substring(a + HEAD.Length, z - a - HEAD.Length), json = Unzip(Lines(body, false, 1)) ?? Unzip(Lines(body, true, 1)) ?? Unzip(Lines(body, true, 16));
            why = json == null ? "Текст мира повреждён. Скопируйте его ещё раз целиком" : ""; return json;
        }

        // a save as it lies on the device
        static string Bare(string text) { text = text.Trim(); return text.Length > 1000 && text[0] == '{' && text[text.Length - 1] == '}' ? text : null; }

        // the parts that are of the packed save and of nothing else: whole lines, or what stands between any gaps where the line ends were lost; with `least`, no short words
        static string Lines(string body, bool gaps, int least)
        {
            var s = new StringBuilder(body.Length); string last = ""; foreach (string part in gaps ? body.Split('\n', '\r', ' ', '\t', '\u00a0') : body.Split('\n', '\r'))
            {
                string p = part.Trim(); bool ok = p.Length > 0; foreach (char c in p) if (!(c >= 'A' && c <= 'Z' || c >= 'a' && c <= 'z' || c >= '0' && c <= '9' || c == '+' || c == '/' || c == '=')) { ok = false; break; }
                if (!ok) continue; if (p.Length >= least) { s.Append(p); last = ""; } else last = p;       // the last line may be a short one
            }
            return s.Append(last).ToString();
        }

        static string Unzip(string all)
        {
            try
            {
                using (var zip = new GZipStream(new MemoryStream(Convert.FromBase64String(all)), CompressionMode.Decompress)) using (var to = new MemoryStream())
                {
                    var part = new byte[65536]; int n; while ((n = zip.Read(part, 0, part.Length)) > 0) { to.Write(part, 0, n); if (to.Length > MOST) return null; }
                    return to.Length > 0 ? new UTF8Encoding(false, true).GetString(to.ToArray()) : null;
                }
            }
            catch (Exception) { return null; }      // cut off, mixed up or not ours
        }

        // «Терем у воды · Поселковая площадь · домов 5, жителей 14 · 1 ч 20 мин в игре»
        public static string Tells(SaveData s)
        {
            var L = new List<string>(); if (!string.IsNullOrEmpty(s.nm)) L.Add(s.nm); int homes = 0; if (s.b != null) foreach (var b in s.b) if (b != null && b.t == "house" && b.done && !b.ruin) homes++;
            if (s.campaignRevision >= 455) L.Add(IslandCampaign.Chapters[Math.Min(Math.Max(s.chapter, 0), IslandCampaign.Chapters.Length - 1)]);
            L.Add("домов " + homes + ", жителей " + s.pop); L.Add(Journal.PlayText(s.pt) + " в игре"); return string.Join(" · ", L);
        }
    }
}
