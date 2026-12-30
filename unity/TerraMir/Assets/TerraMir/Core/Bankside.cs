using System;

namespace TerraMir.Core
{
    // Step U1182: whoever stands at the foot of a bank stands before it and not in it. A scene and a farm put an animal on a free cell, up to a fifth of the cell from its edge; but a dog reaches a quarter of a
    // cell behind itself, and the earth of the bank swells out over the edge: dogs, cats, sheep and turkeys stood with their hind legs in the wall. Here is how far a body has to go so that nothing of it is in
    // the rising ground, nor hangs over the brink of its own terrace; Core/YardRoom and Core/Berths draw it there. Only in Glory's valley (they ask nowhere else).
    public static class Bankside
    {
        public const double SPARE = .04, UP = .08, DOWN = .14, FURTHEST = .6, STEP = .09;     // so much room it keeps; so high and so deep is still flat ground to it; no further from its own place; a higher step it does not take
        // the body, a bar that lies along a (its middle at x, z in the picture, half: to where its round ends begin, thick: how wide), goes aside by dx, dz; the length of that, 0 when nothing rises beside it.
        // Up to SPARE it only stands close: it need not go, but should not come nearer
        public static double Away(LandShape land, double x, double z, double a, double half, double thick, out double dx, out double dz)
        {
            dx = dz = 0; TerraMath.Unwarp(x, z, out double gx, out double gz); int i = (int)Math.Floor(gx), j = (int)Math.Floor(gz); if (!land.Inb(i, j)) return 0; int c = land.Idx(i, j), level = land.Heights[c]; if (land.BridgeAt[c] != 0 || land.StairCell[c] != 0) return 0;
            bool rises = false, falls = false; for (int q = -1; q <= 1; q++) for (int p = -1; p <= 1; p++) if (land.Inb(i + p, j + q)) { int l = land.Heights[land.Idx(i + p, j + q)]; rises |= l > level; falls |= l < level && level > 1; } if (!rises && !falls) return 0;
            double flat = land.StandY(i + .5, j + .5), high = flat + (rises ? UP : 9), low = flat - (falls ? DOWN : 9), sin = Math.Sin(a), cos = Math.Cos(a), along = half + thick / 2 + SPARE, wide = thick / 2 + SPARE, left = 0, right = 0, near = 0, far = 0;
            bool Flat(double px, double pz) { double y = land.Underfoot(x + px, z + pz); return y <= high && y >= low; }
            // its very middle is on the slope: to the nearest flat ground, and as far onto it as it is wide
            if (!Flat(0, 0))
            {
                for (double off = .06; off < FURTHEST; off += .06)
                {
                    double sx = 0, sz = 0; for (int k = 0; k < 12; k++) { double px = Math.Cos(k * Math.PI / 6), pz = Math.Sin(k * Math.PI / 6); if (Flat(px * off, pz * off)) { sx += px; sz += pz; } }
                    double l = Math.Sqrt(sx * sx + sz * sz); if (l < .3) continue; dx = sx / l * (off + wide); dz = sz / l * (off + wide); return off + wide;
                }
                return 0;
            }
            for (int k = 0; k < 8; k++)
            {
                double f = Math.Cos(k * Math.PI / 4) * along, s = Math.Sin(k * Math.PI / 4) * wide, px = f * sin + s * cos, pz = f * cos - s * sin; if (Flat(px, pz)) continue;
                double lo = 0, hi = 1; for (int n = 0; n < 5; n++) { double mid = (lo + hi) / 2; if (Flat(px * mid, pz * mid)) lo = mid; else hi = mid; }
                double back = 1 - lo; left = Math.Min(left, -px * back); right = Math.Max(right, -px * back); near = Math.Min(near, -pz * back); far = Math.Max(far, -pz * back);
            }
            dx = left + right; dz = near + far; return Math.Sqrt(dx * dx + dz * dz);
        }

        // may a body whose own place (gx, gz on the map) lies in a bank or over a brink be drawn so much higher (or lower) than there: only towards the level of its own cell
        public static bool May(LandShape land, double gx, double gz, double up)
        {
            if (Math.Abs(up) <= STEP) return true; int i = (int)Math.Floor(gx), j = (int)Math.Floor(gz); if (!land.Inb(i, j)) return false; double lack = land.StandY(i + .5, j + .5) - land.StandY(gx, gz); return up * lack > 0 && Math.Abs(up) < Math.Abs(lack) + STEP;
        }

        // what is remembered of one body: the ground is asked again only when it has moved or turned
        public struct Stand
        {
            double x, z, a, l, dx, dz; bool known;
            public double Away(LandShape land, double px, double pz, double pa, double half, double thick, out double ox, out double oz)
            {
                if (!known || Math.Abs(px - x) + Math.Abs(pz - z) > .012 || Math.Abs(pa - a) > .06) { known = true; x = px; z = pz; a = pa; l = Bankside.Away(land, px, pz, pa, half, thick, out dx, out dz); }
                ox = dx; oz = dz; return l;
            }
            public void Forget() => known = false;
        }
    }
}
