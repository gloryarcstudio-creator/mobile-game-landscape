// Step U856: houses and workshops can be painted («Покрасить» on their card, Runtime/PaintPanel): the walls one colour, the roof another. What of a model is its wall and what its
// roof is found by its own colours: the one that covers most of its boarded or plastered walls, the one that covers most of its tiles or thatch. The island's own houses also have
// darker shades of both under the eaves, at the foot of the walls and along the gables; they go with their colour. The choice belongs to the building (Building.Wall, Building.Roof:
// 0 its own colour, else the place in the lists below, from 1), is saved with it, and goes with it when it is taken to another place or made larger.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Paintwork
    {
        public static readonly int[] WALLS = { 0xfff1d6, 0xffd66b, 0xffb03c, 0xff8a66, 0xf59bb0, 0xb9a4ea, 0x74b9ee, 0x22c4c4, 0x8fd39a, 0xc9905c };
        public static readonly int[] ROOFS = { 0xf2603f, 0xf0a041, 0xe07a96, 0x8468ae, 0x4a7fc0, 0x1f9da6, 0x5fa05f, 0x9a5c3c, 0x5c6f80, 0xefe0bd };
        public enum Stuff : byte { Other, Wall, Roof, Plain, Cloth }      // what a face is made of; Plain: a colour without a pattern, Cloth: shutters and awnings

        // of the island's own houses: by the tile of their picture (VillageSurfaces: eight across, four down)
        public static Stuff Tile(int col, int row) => row == 0 ? col == 0 ? Stuff.Wall : col == 6 || col == 2 ? Stuff.Roof : col == 5 ? Stuff.Cloth : Stuff.Other : row == 3 && col == 0 ? Stuff.Plain : Stuff.Other;
        // the same by a place in the picture; a face without one lies in its lowest corner, which is plain (step U1061: tiles and boards laid on later)
        public static Stuff At(double u, double v) => Tile(Math.Max(0, Math.Min(7, (int)(u * 8))), Math.Max(0, Math.Min(3, (int)((1 - v) * 4))));
        // of the others: by what they are faced with (Core/Cladding)
        public static Stuff Faced(int what) => what == Cladding.TILES || what == Cladding.THATCH ? Stuff.Roof : what == Cladding.BOARDS || what == Cladding.SIDING || what == Cladding.PLASTER || what == Cladding.PAINTED ? Stuff.Wall : what == Cladding.LEAVES ? Stuff.Other : Stuff.Plain;

        // the hall is the settlement's sign, the old places keep the look they were built with, a farm, a quarry or a pier has no walls to speak of
        static readonly HashSet<string> KINDS = new HashSet<string> { "house", "lumber", "gather", "store", "fisher", "portbank", "teahouse", "sawmill", "bakery", "carpenter", "weaver", "tools", "museum", "school", "windmill", "inn", "stable", "nhall", "boats", "shipyard" };
        public static bool Can(Building b) => b != null && b.Done && !b.Ruin && KINDS.Contains(b.T);
        public static bool Painted(Building b) => Colour(WALLS, b.Wall) >= 0 || Colour(ROOFS, b.Roof) >= 0;
        // the colour a building has been given; −1: its own (a number this version does not know as well)
        public static int Colour(int[] all, int k) => k > 0 && k <= all.Length ? all[k - 1] : -1;

        // the colours to choose from: its own before the others, without one that is almost the same; null: there is nothing to paint
        public static int[] Choice(int own, int[] all) { if (own < 0) return null; var L = new List<int> { own }; foreach (int c in all) if (Apart(own, c) > 60) L.Add(c); return L.ToArray(); }

        public sealed class Plan
        {
            public int Wall = -1, Roof = -1;                 // the colours it came with, −1: it has none
            public bool Trim;                                // it has a flat roof, so what is painted instead are its shutters and its awning
            internal byte[] Part; internal float[] Shade;    // of every corner: 0 nothing, 1 wall, 2 roof; how much darker than its colour
            public int Corners(int part) { int n = 0; foreach (byte p in Part) if (p == part) n++; return n; }
        }

        // rgb: three numbers a corner, as painted (sRGB, 0..1); stuff and area: of every triangle; shades: the model has darker shades of its colours
        public static Plan Of(IReadOnlyList<float> rgb, IReadOnlyList<int> tri, IReadOnlyList<Stuff> stuff, IReadOnlyList<double> area, bool shades, int roof = -1)
        {
            var plan = new Plan { Part = new byte[rgb.Count / 3], Shade = new float[rgb.Count / 3] }; plan.Wall = Most(Stuff.Wall); plan.Roof = roof >= 0 ? roof : Most(Stuff.Roof); if (plan.Roof < 0) { plan.Roof = Most(Stuff.Cloth); plan.Trim = plan.Roof >= 0; } if (plan.Roof == plan.Wall) plan.Roof = -1;
            for (int t = 0; t * 3 + 2 < tri.Count; t++)
            {
                if (stuff[t] == Stuff.Other) continue;
                for (int q = 0; q < 3; q++)
                {
                    int k = tri[t * 3 + q]; if (plan.Part[k] != 0) continue; float shade;
                    if (Goes(plan.Wall, k, out shade)) plan.Part[k] = 1; else if (Goes(plan.Roof, k, out shade)) plan.Part[k] = 2; else continue; plan.Shade[k] = shade;
                }
            }
            return plan;

            int Of(int k) => Byte(rgb[k * 3]) << 16 | Byte(rgb[k * 3 + 1]) << 8 | Byte(rgb[k * 3 + 2]);
            int Most(Stuff what)
            {
                var sum = new SortedDictionary<int, double>(); for (int t = 0; t < stuff.Count; t++) if (stuff[t] == what) { int c = Of(tri[t * 3]); sum.TryGetValue(c, out double was); sum[c] = was + area[t]; }
                int best = -1; double most = 0; foreach (var s in sum) if (s.Value > most) { most = s.Value; best = s.Key; } return best;
            }
            bool Goes(int colour, int k, out float shade)
            {
                shade = 1; if (colour < 0) return false; float r = rgb[k * 3] * 255, g = rgb[k * 3 + 1] * 255, b = rgb[k * 3 + 2] * 255; int cr = colour >> 16 & 255, cg = colour >> 8 & 255, cb = colour & 255;
                const float NEAR = 1.7f; if (shades) { float most = 0, near = 1; void Try(float v, int c) { if (v < 254.5f && c > most) { most = c; near = v / c; } } Try(r, cr); Try(g, cg); Try(b, cb); shade = near; if (shade < .45f || shade > 1.12f) return false; }      // by its strongest colour that is not at its brightest
                return Math.Abs(r - Math.Min(255, cr * shade)) <= NEAR && Math.Abs(g - Math.Min(255, cg * shade)) <= NEAR && Math.Abs(b - Math.Min(255, cb * shade)) <= NEAR;
            }
        }
        static int Byte(float v) => Math.Max(0, Math.Min(255, (int)Math.Round(v * 255)));

        // the corner's new colour (0xrrggbb, 0..1 each); false: it keeps its own
        public static bool New(Plan plan, int corner, int wall, int roof, out float r, out float g, out float b)
        {
            int c = plan.Part[corner] == 1 ? Colour(WALLS, wall) : plan.Part[corner] == 2 ? Colour(ROOFS, roof) : -1; r = g = b = 0; if (c < 0) return false; float s = plan.Shade[corner] / 255;
            r = Math.Min(1, (c >> 16 & 255) * s); g = Math.Min(1, (c >> 8 & 255) * s); b = Math.Min(1, (c & 255) * s); return true;
        }

        // a wall and a roof that go together: neither what it has now, and the roof stands out against the wall
        public static void Chance(Plan plan, Building b, Random luck)
        {
            int wall = b.Wall, roof = b.Roof; for (int n = 0; n < 40; n++) { wall = plan.Wall < 0 ? 0 : 1 + luck.Next(WALLS.Length); roof = plan.Roof < 0 ? 0 : 1 + luck.Next(ROOFS.Length); if (wall != b.Wall && (plan.Roof < 0 || roof != b.Roof && Apart(WALLS[Math.Max(0, wall - 1)], ROOFS[roof - 1]) > 150)) break; } b.Wall = wall; b.Roof = roof;
        }
        // how unlike two colours are, 0 to about 760
        public static double Apart(int a, int b) { double m = ((a >> 16 & 255) + (b >> 16 & 255)) / 2.0, r = (a >> 16 & 255) - (b >> 16 & 255), g = (a >> 8 & 255) - (b >> 8 & 255), l = (a & 255) - (b & 255); return Math.Sqrt((2 + m / 256) * r * r + 4 * g * g + (2 + (255 - m) / 256) * l * l); }
    }
}
