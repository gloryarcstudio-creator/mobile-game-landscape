// Step U683: what stands between a place and the camera. The scenes with residents came from the page's flat meadow and look only for a building or a tree
// within three steps; on the U455 island they began behind the crags of the home ridge, under the crowns below a cliff, or inside the plants of the
// headland garden, which are on no list of the map. The views put in what they draw (trees, bushes, rocks, plants) as upright cylinders; a ray from the
// place to the camera meets the ground, a building or one of those, or nothing. In the world's coordinates (as drawn), y up.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class ViewLine
    {
        struct Thing { public double X, Z, R, Lo, Hi; public bool Thin; }
        const double FAR = 14, STEP = .25, WALLS = 1.5, SIDE = .35, OWN = .6;   // how far across the ground a ray is followed, by what; a building's height; between the three rays; the tree they work at does not count
        readonly LandShape land; readonly List<Thing>[] at; readonly bool[] planted; double top;
        public int Count { get; private set; }

        public ViewLine(LandShape land) { this.land = land; at = new List<Thing>[land.N]; planted = new bool[land.N]; }

        public void Clear()
        {
            foreach (var l in at) l?.Clear(); Array.Clear(planted, 0, planted.Length); Count = 0; top = 0;
            foreach (int h in land.Heights) top = Math.Max(top, LandShape.LevelY(h) + WALLS + .3);
        }

        // something round a point as drawn, from lo to hi
        public void Add(double x, double z, double r, double lo, double hi, bool thin = false)
        {
            var t = new Thing { X = x, Z = z, R = r, Lo = lo, Hi = hi, Thin = thin }; Count++; top = Math.Max(top, hi);
            for (int j = (int)Math.Floor(z - r); j <= (int)Math.Floor(z + r); j++)
                for (int i = (int)Math.Floor(x - r); i <= (int)Math.Floor(x + r); i++) if (land.Inb(i, j)) (at[land.Idx(i, j)] ??= new List<Thing>()).Add(t);
        }

        const double LENS = .10;      // step U1091: a post hides nobody from the map, but the camera of a walk does not go through it (Core/Posts)
        // step U969: the crowns that belong to a building or a decoration (Core/Boughs.Tops) and reach over its cells; at: its place as drawn, turned by rot and so large
        public void Crowns(string model, double x, double y, double z, double rot = 0, double size = 1)
        {
            double c = Math.Cos(rot), s = Math.Sin(rot); void Put(double[] t, double more, bool thin) => Add(x + (c * t[0] + s * t[1]) * size, z + (c * t[1] - s * t[0]) * size, (t[2] + more) * size, y + t[3] * size, y + t[4] * size, thin);
            var all = Boughs.Tops(model); if (all != null) foreach (var t in all) Put(t, 0, false); all = Posts.Of(model); if (all != null) foreach (var t in all) Put(t, LENS, true);
        }

        // a plant or a rock of the headland garden: on no list of the map, so its cells are marked here
        public void Plant(double x, double z, double r) => Cells(land, x, z, r, planted);
        public static void Cells(LandShape land, double x, double z, double r, bool[] planted)
        {
            double ux = x - TerraMath.Wdx(x, z), uz = z - TerraMath.Wdz(x, z);
            for (int j = (int)Math.Floor(uz) - 1; j <= Math.Floor(uz) + 1; j++)
                for (int i = (int)Math.Floor(ux) - 1; i <= Math.Floor(ux) + 1; i++)
                    if (land.Inb(i, j) && (i == (int)Math.Floor(ux) && j == (int)Math.Floor(uz) || TerraMath.JsHypot(i + .5 - ux, j + .5 - uz) < r * .8)) planted[land.Idx(i, j)] = true;
        }
        public bool Planted(int c) => planted[c];

        // whether someone at a point of the map, their middle so high above the ground, is seen from the direction (ux, uy, uz): two of three rays get through
        public bool Seen(double x, double z, double up, double ux, double uy, double uz)
        {
            double l = TerraMath.JsHypot(ux, uz); if (l < 1e-6 || uy <= 0) return true;
            ux /= l; uy /= l; uz /= l; double y = land.StandY(x, z) + up, wx = x + TerraMath.Wdx(x, z), wz = z + TerraMath.Wdz(x, z); int clear = 0;
            for (int k = -1; k <= 1; k++) if (Ray(wx, wz, wx + uz * SIDE * k, y, wz - ux * SIDE * k, ux, uy, uz)) clear++;
            return clear >= 2;
        }

        // step U1090: how much of a place for a building, two cells by two from (i, j), a camera turned by yaw and looking down by pitch cannot see: 0 all of it lies open, 1 it is behind something
        public double Covered(int i, int j, double yaw, double pitch)
        {
            double c = Math.Cos(pitch), ux = c * Math.Sin(yaw), uy = Math.Sin(pitch), uz = c * Math.Cos(yaw); int lost = 0; for (int b = 0; b < 3; b++) for (int a = 0; a < 3; a++) if (!Seen(i + .3 + .7 * a, j + .3 + .7 * b, .25, ux, uy, uz)) lost++; return lost / 9.0;
        }

        // step U715: whether a thing drawn at a point is seen from another point: nothing stands in all three rays between them. A house it stands at does not count, a tree it sits in only where it is not deep in the crown.
        public bool Between(double x, double y, double z, double eyeX, double eyeY, double eyeZ, double side)
        {
            double ux = eyeX - x, uy = eyeY - y, uz = eyeZ - z, l = TerraMath.JsHypot(ux, uz); if (l < 1e-6 || uy <= 0) return true; ux /= l; uy /= l; uz /= l;
            for (int k = -1; k <= 1; k++) if (!Ray(x, z, x + uz * side * k, y, z - ux * side * k, ux, uy, uz, l, 1.2, .5, .15)) return false;
            return true;
        }

        // step U875: how far a camera can go from a point as drawn in a direction (a unit vector) before the ground, the water, a building, a plant or what stands on the land is nearer to it than side;
        // high: how high over the ground a cell is taken up, 0 where it is free. The decoration the way begins in does not count, nor does the building, unless
        // it has walls and the beginning is only a little over its edge (step U923): a sheep at a wall has its feet on the house's cells, and the camera went through the wall and looked out of the house
        public double Open(double x, double y, double z, double ux, double uy, double uz, double far, double side, Func<int, double> high, Func<int, bool> walls = null)
        {
            int first = Cell(x, z, out double fx, out double fz), own = first >= 0 ? land.Bld[first] : 0; const double step = .12;
            int i0 = 0, i1 = 0, j0 = 0, j1 = 0; if (own > 0) { i0 = i1 = (int)Math.Floor(fx); j0 = j1 = (int)Math.Floor(fz); while (Of(i0 - 1, j0) == own) i0--; while (Of(i1 + 1, j0) == own) i1++; while (Of(i1, j0 - 1) == own) j0--; while (Of(i1, j1 + 1) == own) j1++; }
            double Deep(double gx, double gz) => Math.Min(Math.Min(gx - i0, i1 + 1 - gx), Math.Min(gz - j0, j1 + 1 - gz)); double deep = own > 0 ? Deep(fx, fz) : 0; deep = own > 0 && deep < EDGE && walls != null && walls(first) ? deep + INSIDE : 99;
            double low = Math.Max(.02, (y - Math.Max(LandShape.WATER, first >= 0 ? land.SampleY(fx, fz) : LandShape.WATER)) * .9);      // step U877: from a hen or a duck the way begins lower than side over the ground, and rises to it
            for (double s = step; s <= far; s += step)
            {
                double px = x + ux * s, py = y + uy * s, pz = z + uz * s; int c = Cell(px, pz, out double gx, out double gz); double floor = LandShape.WATER; if (c >= 0) floor = Math.Max(floor, land.SampleY(gx, gz));
                if (py < floor + Math.Min(side, low + .12 * s)) return s - step; if (py > top + 3) return far; if (c < 0) continue;
                if (own > 0 && land.Bld[c] == own ? Deep(gx, gz) > deep : c != first) { double h = high(c); if (h > 0 && py < land.CurY[c] + h + side * .5) return s - step; }
                for (int j = (int)Math.Floor(pz - side); j <= (int)Math.Floor(pz + side); j++) for (int i = (int)Math.Floor(px - side); i <= (int)Math.Floor(px + side); i++)
                {
                    var l = land.Inb(i, j) ? at[land.Idx(i, j)] : null; if (l == null) continue;
                    foreach (var t in l)
                    {
                        double gap = side * .4; if (y > t.Lo - gap && y < t.Hi + gap && (x - t.X) * (x - t.X) + (z - t.Z) * (z - t.Z) < (t.R + gap) * (t.R + gap)) { if (s < .5) continue; gap = 0; }      // they stand under it or in it: out from under the leaves, but not to stop among them
                        if (py > t.Lo - gap && py < t.Hi + gap && (px - t.X) * (px - t.X) + (pz - t.Z) * (pz - t.Z) < (t.R + gap) * (t.R + gap)) return s - step;
                    }
                }
            }
            return far;
        }
        // step U1091: a post right before an eye at (x, y, z), between it and the one it looks at, who is in the direction away from (ux, uz): a red and white bar from the top of the picture to the bottom
        const double BEFORE = .85, ASIDE = .62;      // so near before the lens, and so far aside (the cosine) as it still sees
        public bool Barred(double x, double y, double z, double ux, double uz)
        {
            double l = TerraMath.JsHypot(ux, uz); if (l < 1e-6) return false; for (int j = (int)Math.Floor(z - BEFORE); j <= (int)Math.Floor(z + BEFORE); j++) for (int i = (int)Math.Floor(x - BEFORE); i <= (int)Math.Floor(x + BEFORE); i++)
            {
                var all = land.Inb(i, j) ? at[land.Idx(i, j)] : null; if (all == null) continue;
                foreach (var t in all) { if (!t.Thin || y < t.Lo - .5 || y > t.Hi + .4) continue; double dx = t.X - x, dz = t.Z - z, d = TerraMath.JsHypot(dx, dz); if (d < BEFORE && -(dx * ux + dz * uz) / l > ASIDE * d) return true; }
            }
            return false;
        }
        // the post next to a point, no farther than NEXT from it across the ground: how far it is; 9: none
        public const double NEXT = .95;
        public double Post(double x, double y, double z, out double px, out double pz)
        {
            double least = 9; px = pz = 0; for (int j = (int)Math.Floor(z - NEXT); j <= (int)Math.Floor(z + NEXT); j++) for (int i = (int)Math.Floor(x - NEXT); i <= (int)Math.Floor(x + NEXT); i++)
            {
                var all = land.Inb(i, j) ? at[land.Idx(i, j)] : null; if (all == null) continue;
                foreach (var t in all) if (t.Thin && y > t.Lo - .5 && y < t.Hi + 1.2) { double d = TerraMath.JsHypot(t.X - x, t.Z - z); if (d < least && d < NEXT) { least = d; px = t.X; pz = t.Z; } }
            }
            return least;
        }
        // what one looks through anyway: posts under an awning, beds, a jetty
        public static readonly string[] AIRY = { "songcourt", "ringyard", "feastgrove", "dyefair", "farm", "pier", "market", "quarry", "pavil", "boats", "shipyard", "fort", "stable" };
        const double EDGE = .2, INSIDE = .1; int Of(int i, int j) => land.Inb(i, j) ? land.Bld[land.Idx(i, j)] : 0;
        // step U907: how high what stands within r of a point as drawn reaches: ground, water, buildings, plants
        public double Over(double x, double z, double r, Func<int, double> high)
        {
            double up = LandShape.WATER;
            for (int j = (int)Math.Floor(z - r); j <= (int)Math.Floor(z + r); j++) for (int i = (int)Math.Floor(x - r); i <= (int)Math.Floor(x + r); i++)
            {
                int c = Cell(Math.Max(x - r, Math.Min(x + r, i + .5)), Math.Max(z - r, Math.Min(z + r, j + .5)), out double gx, out double gz); if (c >= 0) up = Math.Max(up, Math.Max(land.SampleY(gx, gz), land.CurY[c] + high(c)));
                var l = land.Inb(i, j) ? at[land.Idx(i, j)] : null; if (l != null) foreach (var t in l) if (!t.Thin && (x - t.X) * (x - t.X) + (z - t.Z) * (z - t.Z) < (t.R + r) * (t.R + r)) up = Math.Max(up, t.Hi);
            }
            return up;
        }
        int Cell(double x, double z, out double gx, out double gz) { TerraMath.Unwarp(x, z, out gx, out gz); int i = (int)Math.Floor(gx), j = (int)Math.Floor(gz); return land.Inb(i, j) ? land.Idx(i, j) : -1; }

        bool Ray(double x0, double z0, double x, double y, double z, double ux, double uy, double uz, double far = FAR, double house = 0, double own = FAR, double edge = 0)   // edge: how much wider the crowns are taken; house, own: so far on the ray the house and the tree it begins at do not count
        {
            for (double s = STEP; s <= far; s += STEP)
            {
                double px = x + ux * s, py = y + uy * s, pz = z + uz * s; if (py > top) return true;
                int i = (int)Math.Floor(px), j = (int)Math.Floor(pz); if (!land.Inb(i, j)) return true;
                var l = at[land.Idx(i, j)];
                if (l != null) foreach (var t in l) if (!t.Thin && py > t.Lo - edge && py < t.Hi && (s > own || (x0 - t.X) * (x0 - t.X) + (z0 - t.Z) * (z0 - t.Z) > OWN * OWN) && (px - t.X) * (px - t.X) + (pz - t.Z) * (pz - t.Z) < (t.R + edge) * (t.R + edge)) return false;
                double gx = px - TerraMath.Wdx(px, pz), gz = pz - TerraMath.Wdz(px, pz); int gi = (int)Math.Floor(gx), gj = (int)Math.Floor(gz); if (!land.Inb(gi, gj)) return true;
                if (py < land.SampleY(gx, gz) + (land.Bld[land.Idx(gi, gj)] != 0 && s > house ? WALLS : 0)) return false;
            }
            return true;
        }
    }
}
