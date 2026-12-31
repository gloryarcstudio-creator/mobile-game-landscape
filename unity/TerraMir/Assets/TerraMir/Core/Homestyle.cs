// Step U1222 (Core/Interiors, Core/Homegoods): the rooms of a house as the player likes them: the colour of the walls and of the boards below them, the curtains, a pattern over the plaster, the painted chairs and the runner once they have
// come from the workshops. A choice is a digit from 0 to 7 in one number of the building (Building.Taste); 0: as the house has it by itself, so an old game looks as before.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Homestyle
    {
        public enum Part { Walls, Panels, Curtains, Pattern, Chairs, Runner }
        public const int PARTS = 6; public static readonly string[] NAMES = { "Стены", "Панели", "Шторы", "Узор", "Стулья", "Половик" }, PATTERNS = { "Кайма", "Горох", "Цветы", "Полосы" };
        static readonly string[] HUTNAMES = { "Стены", "Гамак", "Подушки", "Узор", "", "Циновка" }, HUTPATTERNS = { "Ромбы", "Волны", "Цветы", "Рыбки" };      // step U1223: what they are in a round hut (Core/Hutstyle)
        public static string[] Names(Rooms.Plan p) => p.Round ? HUTNAMES : NAMES; public static string[] Patterns(Rooms.Plan p) => p.Round ? HUTPATTERNS : PATTERNS;
        public static bool Goes(Rooms.Plan p) => p != null && (p.Lived || p.Round);      // rooms somebody lives in
        static readonly int[] WALLS = { 0xf4e6cc, 0xcfe6d2, 0xc8dfef, 0xf7cdb2, 0xdccbea, 0xf6e09a }, PANELS = { 0x35909a, 0x5a9a50, 0x4f74b5, 0xc8664a, 0x8c5c94, 0xefe4cf }, CURTAINS = { 0xd2604c, 0xe2a634, 0x4a9fbb, 0x79ad52, 0xa47fc6, 0xf5edda };
        static readonly int[] RUGS = Array.ConvertAll(Herds.RUGS, r => r[0]);      // the ground of each runner

        // the colours there are of a part, in the order of its digits (1, 2, …)
        public static int[] Colours(Part part) => part == Part.Walls ? WALLS : part == Part.Panels ? PANELS : part == Part.Curtains ? CURTAINS : part == Part.Chairs ? Herds.STAINS : part == Part.Runner ? RUGS : new int[0];
        // the digit that counts in this room: the house's own, else what the joiner and the weaver were asked for (step U1224, Core/Orders)
        public static int Of(Rooms.Plan p, Part part) { int n = Get(p.Taste, part); return n > 0 || !p.Lived ? n : Get(p.Common, part); }
        public static int Choices(Part part) => part == Part.Pattern ? PATTERNS.Length - 1 : Colours(part).Length;
        public static int Get(int taste, Part part) { int n = taste >> 3 * (int)part & 7; return n > Choices(part) ? 0 : n; }
        public static int With(int taste, Part part, int pick) { int at = 3 * (int)part; return taste & ~(7 << at) | (pick < 0 || pick > Choices(part) ? 0 : pick) << at; }
        // what a room has of these: a house of logs has no boards and no plaster, chairs and runners come with time
        public static bool Has(Rooms.Plan p, Part part)
        {
            if (!Goes(p)) return false; if (p.Round) return part != Part.Chairs; switch (part) { case Part.Panels: case Part.Pattern: return !p.Logs; case Part.Chairs: return p.Furn > 0 && !p.Small; case Part.Runner: return p.Cloth > 0; default: return true; }
        }
        // the colour a part has in this room now, 0xRRGGBB, and the one it has by itself
        public static int Now(Rooms.Plan p, Part part) { int n = Get(p.Taste, part); return n > 0 ? Colours(part)[n - 1] : Own(p, part); }
        public static int Own(Rooms.Plan p, Part part) => p.Round ? Evening.Hex(part == Part.Walls ? Herds.Owncane() : part == Part.Panels ? Herds.Ownsling() : part == Part.Curtains ? Herds.Owncushion() : Herds.Ownmat()) : part == Part.Walls ? Evening.Hex(p.Logs ? Herds.Logtone() : p.Lime) : part == Part.Panels ? Evening.Hex(Herds.Ownpanel(p)) : part == Part.Curtains ? Evening.Hex(Herds.Owncurtain(p)) : (part == Part.Chairs || part == Part.Runner) && Get(p.Common, part) is int asked && asked > 0 ? Colours(part)[asked - 1] : part == Part.Chairs ? Herds.STAINS[p.Seed % Herds.STAINS.Length] : part == Part.Runner ? RUGS[p.Seed % RUGS.Length] : 0;
        // the row of colours for a part: its own first, then the others that are not the same
        public static int[] Row(Rooms.Plan p, Part part) { var row = new List<int> { Own(p, part) }; foreach (int c in Colours(part)) if (!Alike(c, row[0]) || c == Now(p, part)) if (!row.Contains(c)) row.Add(c); return row.ToArray(); }
        // two colours nobody tells apart on a small disc
        static bool Alike(int a, int b) { int far = 0; for (int k = 0; k < 24; k += 8) far += Math.Abs((a >> k & 255) - (b >> k & 255)); return far < 36; }
        // which digit a colour of the row is
        public static int Pick(Rooms.Plan p, Part part, int colour) => colour == Own(p, part) ? 0 : Array.IndexOf(Colours(part), colour) + 1;
        // by chance: walls, boards and curtains that are not of one colour family
        public static int Chance(Rooms.Plan p, Random luck)
        {
            int taste = 0; var bare = p.With(p.Furn, p.Cloth, p.Gifts); bare.Taste = 0;      // (one of the colours that are offered: two greens nobody tells apart would stand side by side)
            for (int k = 0; k < PARTS; k++) { var part = (Part)k; if (!Has(p, part)) continue; if (part == Part.Pattern) { taste = With(taste, part, luck.Next(Choices(part) + 1)); continue; } var row = Row(bare, part); taste = With(taste, part, Pick(bare, part, row[luck.Next(row.Length)])); }
            int panel = Get(taste, Part.Panels), cloth = Get(taste, Part.Curtains); if (panel > 0 && KIN[panel - 1] == cloth) { int other = cloth % CURTAINS.Length + 1; taste = With(taste, Part.Curtains, Alike(CURTAINS[other - 1], Own(bare, Part.Curtains)) ? 0 : other); } return taste;
        }
        static readonly int[] KIN = { 3, 4, 3, 1, 5, 6 };      // for each colour of the boards the curtains that would be lost before them
    }

    public static partial class Herds
    {
        internal static double[] Logtone() => Lit(HONEYWOOD, .80); internal static double[] Ownpanel(Rooms.Plan p) => Roompaint(p.Seed); internal static double[] Owncurtain(Rooms.Plan p) => p.Seed % 2 == 0 ? ROOMROSE : C(.780, .480, .110);
        static double[] Liked(Rooms.Plan p, Homestyle.Part part, double[] own) { int n = Homestyle.Goes(p) ? Homestyle.Get(p.Taste, part) : 0; return n > 0 ? Evening.Lin(Homestyle.Colours(part)[n - 1]) : own; }
        static int Likedrug(Rooms.Plan p, int more) { int n = p.Lived ? Homestyle.Of(p, Homestyle.Part.Runner) : 0; return ((n > 0 ? n - 1 : p.Seed) + more) % RUGS.Length; }

        // the pattern over the plaster, between the rail and the band: spots, small flowers or stripes, a little darker than the wall or in the colour of the boards; flat pieces of their own, as the band is
        static void Wallpattern(Sculpt m, Rooms.Plan p, int side, double low, double high, double half, double[] wall, double[] dye, Func<double, double, double> shade)
        {
            int kind = p.Lived ? Homestyle.Get(p.Taste, Homestyle.Part.Pattern) : 0; if (kind == 0) return; var g = Inward(side); bool Free(double s, double y, double r) => Math.Abs(s) < half - r && y > low + r && y < high - r && !p.Holes[side].Exists(h => s > h[0] - .030 - r && s < h[1] + .030 + r && y > h[2] - .030 - r && y < h[3] + .040 + r); double[] tone = Mix(wall, dye, .55), pale = Mix(wall, C(1, 1, 1), .55);
            void Leaf(double s, double y, double du, double dy, double wide, double[] c) { double l = Math.Sqrt(du * du + dy * dy), nu = -dy / l * wide, ny = du / l * wide; int f = m.Count; m.Corner(Onwall(p, side, s, y, .0011), g, c, shade(s, y)); m.Corner(Onwall(p, side, s + du * .55 + nu, y + dy * .55 + ny, .0011), g, c, shade(s, y)); m.Corner(Onwall(p, side, s + du, y + dy, .0011), g, c, shade(s, y)); m.Corner(Onwall(p, side, s + du * .55 - nu, y + dy * .55 - ny, .0011), g, c, shade(s, y)); int from = m.Tri.Count; m.Lay(f, f + 1, f + 2); m.Lay(f, f + 2, f + 3); m.Settle(from); }
            if (kind == 3)
            {
                int n = (int)Math.Round(2 * half / .080); double wide = half / n * .42; for (int k = 0; k < n; k++)
                {
                    double s = -half + 2 * half * (k + .5) / n, y0 = low + .004; void Strip(double a, double b) { if (b - a < .012) return; const int CUTS = 4; int f = m.Count; for (int q = 0; q <= CUTS; q++) foreach (int e in new[] { -1, 1 }) { double y = a + (b - a) * q / CUTS; m.Corner(Onwall(p, side, s + e * wide, y, .0011), g, tone, shade(s, y)); } int from = m.Tri.Count; for (int q = 0; q < CUTS; q++) { m.Lay(f + 2 * q, f + 2 * q + 1, f + 2 * q + 3); m.Lay(f + 2 * q, f + 2 * q + 3, f + 2 * q + 2); } m.Settle(from); }
                    var hole = p.Holes[side].Find(h => s + wide > h[0] - .026 && s - wide < h[1] + .026); if (hole == null) Strip(y0, high); else { Strip(y0, hole[2] - .034); Strip(hole[3] + .046, high); }
                }
                return;
            }
            double step = kind == 1 ? .062 : .094; int across = (int)Math.Floor(2 * half / step), rows = (int)Math.Floor((high - low) / (step * .80)); for (int r = 0; r < rows; r++) for (int k = 0; k < across; k++)
            {
                double s = (k - (across - 1) / 2.0 + (r % 2 == 0 ? -.25 : .25)) * step, y = low + (r + .5) * (high - low) / rows; if (!Free(s, y, .017)) continue; if (kind == 1) { const double R = .0095; int f = m.Corner(Onwall(p, side, s, y, .0011), g, tone, shade(s, y)); for (int q = 0; q < 8; q++) { double a = 2 * Math.PI * q / 8; m.Corner(Onwall(p, side, s + R * Math.Cos(a), y + R * Math.Sin(a), .0011), g, tone, shade(s, y)); } int from = m.Tri.Count; for (int q = 0; q < 8; q++) m.Lay(f, f + 1 + q, f + 1 + (q + 1) % 8); m.Settle(from); continue; }
                double turn = 6.28 * Sculpt.Dice(r * 31 + k, 14001 + side); var petal = (r + k) % 2 == 0 ? tone : Mix(wall, ROOMROSE, .68); for (int q = 0; q < 5; q++) { double a = turn + 2 * Math.PI * q / 5; Leaf(s, y, .0165 * Math.Cos(a), .0165 * Math.Sin(a), .0068, petal); } { const double R = .0046; int f = m.Corner(Onwall(p, side, s, y, .0018), g, pale, 1); for (int q = 0; q < 6; q++) { double a = 2 * Math.PI * q / 6; m.Corner(Onwall(p, side, s + R * Math.Cos(a), y + R * Math.Sin(a), .0018), g, pale, 1); } int from = m.Tri.Count; for (int q = 0; q < 6; q++) m.Lay(f, f + 1 + q, f + 1 + (q + 1) % 6); m.Settle(from); }
            }
        }
    }
}
