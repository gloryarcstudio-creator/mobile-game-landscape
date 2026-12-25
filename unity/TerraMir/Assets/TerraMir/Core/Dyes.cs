// Step U867: a decoration can be painted («Цвет» on its card, Runtime/DyePanel). Each kind that can has one part that gives it its colour: the boards of a bench, the roof of a
// bird house, the blossoms of a tree. That part is found in the model by its hue; every shade of it takes the new colour, as much lighter or darker as it was. The choice belongs to
// the cell (LandShape.Dye: 0 the colour it came with, else the place in COLOURS, from 1), is saved, and goes with the decoration when it is moved. A fence is painted as long as it is.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Dyes
    {
        public static readonly int[] COLOURS = { 0xfff1d6, 0xffd152, 0xf39a3c, 0xe0503f, 0xf08cab, 0xa98be0, 0x4f9be0, 0x22b8b2, 0x6cc070, 0x5c6f80 };
        public const int FENCE = 14;

        public sealed class Part { public int Own; public double From, To, Least; }      // the colour it has, the hues that belong to it (degrees), and how much colour a corner must have to be one of them
        static Part P(int own, double from, double to, double least = .3) => new Part { Own = own, From = from, To = to, Least = least };
        public static readonly Dictionary<int, Part> KINDS = new Dictionary<int, Part>
        {
            [12] = P(0xb48a5c, 15, 48), [FENCE] = P(0x9a7650, 15, 48), [16] = P(0xd491a5, 325, 355, .06), [19] = P(0xc8553d, 0, 14, .5), [21] = P(0x4479be, 205, 225), [23] = P(0x6d91bb, 200, 225),
            [28] = P(0xe0533f, 0, 14, .5), [33] = P(0x538bcc, 200, 225), [38] = P(0xc8553d, 0, 14, .5), [39] = P(0x4f86c6, 200, 225), [41] = P(0xc8553d, 0, 14, .5), [44] = P(0xd44b3f, 0, 20, .5), [48] = P(0xc8553d, 0, 14, .5),
            [49] = P(0x3569a2, 200, 225), [50] = P(0xc8553d, 0, 14, .5), [55] = P(0x6f8c9d, 190, 215, .15), [78] = P(0xc0343c, 340, 368, .5), [81] = P(0x4a8a5e, 125, 155), [85] = P(0xc83c3c, 350, 372, .5), [88] = P(0xb8453a, 0, 14, .5),
        };
        public static bool Can(int t) => KINDS.ContainsKey(t);
        public static int Colour(int k) => k > 0 && k <= COLOURS.Length ? COLOURS[k - 1] : -1;      // −1: its own, and a colour of a later version
        // to choose from: its own first, without one that is almost the same
        public static int[] Choice(int t) => KINDS.TryGetValue(t, out var p) ? Paintwork.Choice(p.Own, COLOURS) : null;

        // a corner's new colour (sRGB, 0..1); false: it keeps its own
        public static bool New(int t, int dye, ref float r, ref float g, ref float b)
        {
            int c = Colour(dye); if (c < 0 || !KINDS.TryGetValue(t, out var p)) return false; double most = Math.Max(r, Math.Max(g, b)), least = Math.Min(r, Math.Min(g, b)), d = most - least; if (most < .02 || d / most < p.Least) return false;
            double hue = 60 * (most == r ? (g - b) / d : most == g ? 2 + (b - r) / d : 4 + (r - g) / d); if (hue < 0) hue += 360; if ((hue < p.From || hue > p.To) && (hue + 360 < p.From || hue + 360 > p.To)) return false;
            int own = Math.Max(p.Own >> 16 & 255, Math.Max(p.Own >> 8 & 255, p.Own & 255)); double s = Math.Min(1.25, most * 255 / own) / 255; r = (float)Math.Min(1, (c >> 16 & 255) * s); g = (float)Math.Min(1, (c >> 8 & 255) * s); b = (float)Math.Min(1, (c & 255) * s); return true;
        }

        // the cells painted together: a fence with all the fences it is joined to, anything else by itself
        public static List<int> Whole(LandShape land, int c)
        {
            var all = new List<int> { c }; if (land.Obj[c] != FENCE) return all; var seen = new HashSet<int> { c };
            for (int q = 0; q < all.Count; q++) { int i = all[q] % land.W, j = all[q] / land.W; foreach (var (x, y) in new[] { (i + 1, j), (i - 1, j), (i, j + 1), (i, j - 1) }) if (land.Inb(x, y) && land.Obj[land.Idx(x, y)] == FENCE && seen.Add(land.Idx(x, y))) all.Add(land.Idx(x, y)); }
            return all;
        }
        public static bool Paint(LandShape land, int c, int dye)
        {
            if (c < 0 || c >= land.N || !Can(land.Obj[c]) || dye < 0 || dye > COLOURS.Length) return false; bool any = false; foreach (int q in Whole(land, c)) if (land.Dye[q] != dye) { land.Dye[q] = (byte)dye; any = true; } if (any) land.ObjVersion++; return any;
        }
        // a new piece of a fence takes the colour of the one it is joined to
        public static byte Beside(LandShape land, int c)
        {
            int i = c % land.W, j = c / land.W; foreach (var (x, y) in new[] { (i + 1, j), (i - 1, j), (i, j + 1), (i, j - 1) }) if (land.Inb(x, y) && land.Obj[land.Idx(x, y)] == FENCE && land.Dye[land.Idx(x, y)] > 0) return land.Dye[land.Idx(x, y)]; return 0;
        }

        // saved: cell * 16 + the colour
        public static int[] Save(LandShape land) { List<int> l = null; for (int c = 0; c < land.N; c++) if (land.Dye[c] > 0 && Can(land.Obj[c])) (l ??= new List<int>()).Add(c * 16 + land.Dye[c]); return l?.ToArray(); }
        public static void Load(LandShape land, int[] saved) { Array.Clear(land.Dye, 0, land.N); if (saved != null) foreach (int q in saved) if (q > 0 && q / 16 < land.N && Can(land.Obj[q / 16])) land.Dye[q / 16] = (byte)(q % 16); }
    }
}
