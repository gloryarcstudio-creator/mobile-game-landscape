// Step U785: the hipped roofs of the page's plain buildings stand straight. The page flattened a cone of four sides and turned it by 45 degrees afterwards, so that the base of the roof is not the
// rectangle it was meant to be but a rhombus: two of its corners reach out over the walls and the other two are drawn in, and every eave runs askew (sawmill, bakery, weaver, carpenter, museum, the
// gardener's house, the roof of the well). The lengths are those of the rectangle: here its corners are put where they belong. A roof whose base is a rectangle already stays as it is.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Hips
    {
        const double EVEN = .012, ASKEW = .03;         // corners as far as that from their diagonal still lie on it; a base whose diagonals differ by more than that share is a rhombus
        const double EAVES = .10;                      // the museum's beam and columns stand before its wall: its roof reaches over them

        // p: the corners of the model, three to a triangle, changed in place. Says which corners belong to a roof that was put right (null: none did)
        public static List<int> Straighten(string type, float[] p)
        {
            List<int> moved = null; foreach (var q in Sculpt.Split(p, new float[p.Length])) if (Rhombus(p, q, out double x, out double z, out double wide, out double deep))
            {
                double more = type.StartsWith("bld_museum", StringComparison.Ordinal) ? EAVES : 0; if (moved == null) moved = new List<int>(); moved.AddRange(q.At);
                foreach (int k in q.At) { double dx = p[k * 3] - x, dz = p[k * 3 + 2] - z; if (Math.Abs(dx) < .02 && Math.Abs(dz) < .02) continue; p[k * 3] = (float)(x + Math.Sign(dx) * (wide + more)); p[k * 3 + 2] = (float)(z + Math.Sign(dz) * (deep + more)); }
            }
            return moved;
        }

        // a tip over four corners that lie on the two diagonals, two far ones across from each other and two near ones; wide, deep: halves of the sides that were meant
        static bool Rhombus(float[] p, Sculpt.Part q, out double x, out double z, out double wide, out double deep)
        {
            x = z = wide = deep = 0; if (q.Faces < 6 || q.Faces > 16 || q.Hi[1] - q.Lo[1] < .1) return false; int tips = 0; foreach (int k in q.At) if (p[k * 3 + 1] > q.Hi[1] - .001) { if (tips++ > 0 && (Math.Abs(p[k * 3] - x) > .001 || Math.Abs(p[k * 3 + 2] - z) > .001)) return false; x = p[k * 3]; z = p[k * 3 + 2]; }
            var far = new double[4]; foreach (int k in q.At)
            {
                double dx = p[k * 3] - x, dz = p[k * 3 + 2] - z; if (Math.Abs(dx) < .02 && Math.Abs(dz) < .02) continue; if (p[k * 3 + 1] > q.Lo[1] + .001 || Math.Abs(Math.Abs(dx) - Math.Abs(dz)) > EVEN) return false;
                int at = (dx > 0 ? 1 : 0) + (dz > 0 ? 2 : 0); if (far[at] == 0) far[at] = Math.Abs(dx); else if (Math.Abs(far[at] - Math.Abs(dx)) > .002) return false;
            }
            if (far[0] == 0 || far[1] == 0 || Math.Abs(far[0] - far[3]) > .002 || Math.Abs(far[1] - far[2]) > .002 || Math.Abs(far[0] - far[1]) < ASKEW * Math.Max(far[0], far[1])) return false; wide = Math.Max(far[0], far[1]); deep = Math.Min(far[0], far[1]); return true;
        }
    }
}
