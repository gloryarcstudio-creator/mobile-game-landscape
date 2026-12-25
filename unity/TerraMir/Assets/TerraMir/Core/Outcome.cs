// Step U852: what the sheet after the last goal shows of a settlement: up to eight numbers, each with its picture, without the ones that are still nought, and the spot the camera looks at for its postcard.
// The page's list of six lines (Journal.FinaleRows) told «Украшений: 0» as well.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Outcome
    {
        public struct Tile { public string Picture, Text, Words; public int N; }      // Text: instead of the number, when it is not one alone; Picture: as on the journal's cards

        public static string Word(int n, string one, string few, string many) { int a = Math.Abs(n) % 100, b = a % 10; return b == 1 && a != 11 ? one : b >= 2 && b <= 4 && (a < 12 || a > 14) ? few : many; }

        public static List<Tile> Of(LandShape land, Construction town, int residents, Journal journal, Notebook book)
        {
            var o = new List<Tile>(); void Add(int n, string picture, string one, string few, string many, string text = null) { if (n > 0) o.Add(new Tile { Picture = picture, N = n, Text = text, Words = Word(n, one, few, many) }); }
            int built = 0, decor = 0, changed = 0; foreach (var b in town.List) if (b.Done && !b.Ruin) built++; for (int c = 0; c < land.N; c++) { if (land.Obj[c] >= 10) decor++; if (land.Heights[c] != town.Lands.BaseH[c]) changed++; }
            Add(residents, "@people", "житель", "жителя", "жителей"); Add(built, "house", "здание", "здания", "зданий"); Add(decor, "fountain", "украшение", "украшения", "украшений"); Add(changed, "@land", "клетка земли", "клетки земли", "клеток земли");
            if (journal != null) { int done = journal.DeedsDone(); Add(done, "@gift", "дел поселения", "дел поселения", "дел поселения", done + " из " + journal.Deeds.Length); Add(journal.FindsN(), "%" + First(journal), "находка", "находки", "находок"); }
            if (book != null) Add(book.Count, "@paw", "наблюдение", "наблюдения", "наблюдений"); if (journal != null) Add(1, "@clock", "в игре", "", "", Journal.PlayText(journal.PlayT)); return o;
        }
        static string First(Journal j) { for (int s = 0; s < j.Finds.Length; s++) for (int i = 0; i < 4; i++) if ((j.Finds[s] >> i & 1) != 0) return s + "" + i; return "00"; }

        // how the tiles lie: so many beside each other, in one or two rows
        public static int Across(int n) => n <= 4 ? Math.Max(1, n) : (n + 1) / 2;

        // the middle of the houses about the hall, and how far off the camera stands to have them on the postcard
        public const double REACH = 17, NEAR = 19, FAR = 30;
        public static (double X, double Z, double Dist) Middle(Construction town, double hallX, double hallZ)
        {
            double x = 0, z = 0, off = 0; int n = 0; var near = town.List.FindAll(b => b.Done && !b.Ruin && Math.Max(Math.Abs(b.I + 1 - hallX), Math.Abs(b.J + 1 - hallZ)) <= REACH);
            foreach (var b in near) { x += b.I + 1; z += b.J + 1; n++; } if (n == 0) return (hallX, hallZ, NEAR); x /= n; z /= n; foreach (var b in near) off += (b.I + 1 - x) * (b.I + 1 - x) + (b.J + 1 - z) * (b.J + 1 - z);
            return (x, z, Math.Max(NEAR, Math.Min(FAR, 13 + 1.7 * Math.Sqrt(off / n))));
        }
    }
}
