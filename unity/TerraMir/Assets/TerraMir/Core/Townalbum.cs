// Step U1211: photographs in the settlement's history (Core/History). What the settlement did itself is photographed the first time the player is near the place, as the notebook does with what is seen: the landing at the
// fire, the first housewarming while they dance, a new building, a monument, a newly found land, and the whole village at the beginning of each stage, so that one can see how it has grown. Here: what is in
// the picture and from where it is taken; Runtime/TownalbumView chooses the moment, Runtime/AlbumView takes it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Townalbum
    {
        // X, Y, Z: the middle of the picture on the drawn map; Wide: so much of the land is in it; Up: how high one looks from, Yaw: from which side (0: from the front); Sides: how far round one may go for a clear view
        public struct Shot { public string Key; public double X, Y, Z, Wide, Up, Yaw, Sides; }
        public const string LANDING = "c:0", FEAST = "hw1", BIRTHDAY = "bd1", STAGES = "c:s", MARK = "t-";
        public const double FRESH = 2, FRONT = .48, LENS = 30, CLEAR = 1.2;      // seconds after an event before it is photographed; a little from the side; the lens in degrees; so far round the eye there is nothing

        // what is higher than it is wide: how much must be in the picture
        static readonly Dictionary<string, double> TALL = new Dictionary<string, double> { ["light"] = 5.6, ["tower"] = 5.0, ["windmill"] = 5.4, ["mill"] = 4.4, ["obs"] = 4.8, ["nhall"] = 5.6, ["hall"] = 4.6, ["shipyard"] = 6.6, ["inn"] = 4.8, ["school"] = 4.8 };

        // the file's name; ":" is not allowed in one everywhere
        public static string File(string key) => MARK + key.Replace(':', '-');

        // step U1214: the photograph of somebody's birthday, on their own page (Runtime/LifePanel); there is one, of the last party
        public static string Own(int k, bool kid) => "bd-" + (kid ? "k" : "") + k;

        // whether this entry can have a photograph at all
        public static bool Wants(Chronicle.Entry e) => e.Key != null && Chronicle.Own(e) && (e.Key == LANDING || e.Key == FEAST || e.Key == BIRTHDAY || e.Key.StartsWith(STAGES, StringComparison.Ordinal) || e.Key.StartsWith("b:", StringComparison.Ordinal) || e.Key.StartsWith("c:w", StringComparison.Ordinal) || e.Key.StartsWith("c:m", StringComparison.Ordinal) || e.Key == "c:f" || e.Key.StartsWith("land", StringComparison.Ordinal));

        // the picture of an event whose place stays as it is; false: there is none, or it must be taken while it goes on (the landing, the housewarming, the birthday)
        public static bool Of(Chronicle ch, LandShape land, Construction town, Chronicle.Entry e, out Shot s)
        {
            s = default; if (!Wants(e) || e.Key == LANDING || e.Key == FEAST || e.Key == BIRTHDAY) return false; s.Key = e.Key;
            if (e.Key.StartsWith(STAGES, StringComparison.Ordinal))
            {
                for (int k = ch.List.Count - 1; k >= 0; k--) { var o = ch.List[k]; if (o.Key != null && o.Key.StartsWith(STAGES, StringComparison.Ordinal)) { if (o != e) return false; break; } }      // an earlier stage is over: the village looks another way by now
                return Village(land, town, 13, .66, ref s);
            }
            if (e.Key == "c:f") return Village(land, town, 7, .50, ref s);
            if (!ch.Place(e, out var b, out double x, out double z)) return false; double wide, up = .40, sides = 1.7;
            if (b != null)
            {
                int i0 = int.MaxValue, i1 = 0, j0 = int.MaxValue, j1 = 0; foreach (int c in town.Cells(b.T, b.I, b.J)) { int i = c % land.W, j = c / land.W; i0 = Math.Min(i0, i); i1 = Math.Max(i1, i); j0 = Math.Min(j0, j); j1 = Math.Max(j1, j); }
                x = (i0 + i1 + 1) / 2.0; z = (j0 + j1 + 1) / 2.0; wide = Math.Max(i1 - i0, j1 - j0) + 2.7; if (TALL.TryGetValue(b.T, out double tall)) wide = Math.Max(wide, tall);
            }
            else if (e.Key[0] == 'l') { wide = 15; up = .72; sides = 0; }
            else wide = 4.2;
            At(land, x, z, wide, up, sides, ref s); return true;
        }
        static bool Village(LandShape land, Construction town, double wide, double up, ref Shot s) { if (town.Hall == null) return false; At(land, town.Hall.I + 1, town.Hall.J + 1.6, wide, up, 0, ref s); return true; }
        static void At(LandShape land, double x, double z, double wide, double up, double sides, ref Shot s)
        {
            s.X = x + TerraMath.Wdx(x, z); s.Z = z + TerraMath.Wdz(x, z); int i = Math.Max(0, Math.Min(land.W - 1, (int)Math.Floor(x))), j = Math.Max(0, Math.Min(land.N / land.W - 1, (int)Math.Floor(z))); s.Y = Math.Max(LandShape.WATER, land.Heights[land.Idx(i, j)] * LandShape.STEP) + (wide > 9 ? 0 : wide * .17); s.Wide = wide; s.Up = up; s.Yaw = sides > 0 ? FRONT : 0; s.Sides = sides;
        }

        // people who stand together, or a scene: all of it in the picture. turn: the way it looks
        public static Shot Scene(string key, double x, double y, double z, double wide, double turn) => new Shot { Key = key, X = x, Y = y, Z = z, Wide = wide, Up = .40, Yaw = turn + FRONT, Sides = 1.2 };

        // step U1214: a cake on a table and those who stand round it: from higher up, over the heads of those in front, and hardly from the side: the one it is all about looks to the front
        public static Shot Table(string key, double x, double y, double z, double wide, double turn) => new Shot { Key = key, X = x, Y = y, Z = z, Wide = wide, Up = .66, Yaw = turn + .16, Sides = .4 };

        // from where: a few steps off, round to the side from which least stands between; open: how far one sees from a point in a direction (LandView.Open), floor: the ground there
        public static Album.Pose From(Shot s, Func<double, double, double, double, double, double, double, double> open, Func<double, double, double> floor)
        {
            double far = s.Wide / 2 / Math.Tan(LENS * Math.PI / 360), best = 1e9; var p = new Album.Pose { Wide = s.Wide, Angle = LENS, Far = far + 60 };      // not Near: nothing is sifted out before the lens, it would eat into the house itself
            for (int round = 0; round < (s.Sides > 0 ? 2 : 1); round++) for (double d = 0; d <= s.Sides + 1e-9; d += .4) foreach (int e in new[] { 1, -1 })
            {
                double yaw = s.Yaw + d * e, up = s.Up + round * .28, sy = Math.Sin(yaw), cy = Math.Cos(yaw), cu = Math.Cos(up), su = Math.Sin(up), x = s.X + sy * cu * far, y = s.Y + su * far, z = s.Z + cy * cu * far, under = floor(x, z), cost = d * .16 + round * .30; if (!double.IsNaN(under)) y = Math.Max(y, under + CLEAR);
                double lx = s.X - x, ly = s.Y - y, lz = s.Z - z, l = Math.Sqrt(lx * lx + ly * ly + lz * lz), from = s.Wide * .55; if (s.Sides > 0) for (int k = -1; k <= 1; k++)      // the middle of the picture, its left and its right
                {
                    double ax = s.X + cy * k * s.Wide * .3, az = s.Z - sy * k * s.Wide * .3, ux = x - ax, uy = y - s.Y, uz = z - az, w = Math.Sqrt(ux * ux + uy * uy + uz * uz); ux /= w; uy /= w; uz /= w; double way = w - from; cost += (k == 0 ? 1.4 : .7) * (1 - Math.Min(1, open(ax + ux * from, s.Y + uy * from, az + uz * from, ux, uy, uz, way) / way));
                }
                if (cost >= best - 1e-9) continue; best = cost; p.X = x; p.Y = y; p.Z = z;
            }
            return p;
        }
    }
}
