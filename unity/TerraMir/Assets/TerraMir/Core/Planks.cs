// Step U1023: the grain of the wood that is shaped by hand. The page's boards wear a picture of planks (Core/Cladding), but what had been made anew in their place, beams, posts, rails and shelves, was plain
// brown. Whoever shapes a building or a decoration listens for its beams and sticks, as Core/Leafage does for its leaves: those the colour of wood learn where they lie on that picture, along the grain and
// within one of its planks. What is painted, forged, woven or carved keeps its plain skin, and so do the things that are drawn with other shaders, for nobody listens there.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Planks
    {
        sealed class Piece { public List<double> Of; public int At; public double U, V, Shift, Plank; public bool Paint, Clay; }      // a corner: along the grain and across it in cells, from the middle of its plank
        [ThreadStatic] static List<Piece> heard;
        [ThreadStatic] static bool white;                  // meanwhile white is paint on wood; elsewhere it may be marble or lime
        public static void Listen() => heard = new List<Piece>();
        // step U1077: what is drawn meanwhile is no wood, though it may be as brown: the round tiles along a ridge
        internal static void Deaf(bool deaf, Action draw) { var was = heard; if (deaf) heard = null; draw(); heard = was; }
        static void Hear(Sculpt m, int at, double u, double v, double seed, bool paint = false) => heard.Add(new Piece { Of = m.Pos, At = at, U = u, V = v, Paint = paint, Shift = Sculpt.Dice(seed, 7), Plank = Cladding.PLANKS[(int)(Sculpt.Dice(seed, 3) * 2.999)] });

        // brown, not red paint, rope or sand; c: linear
        public static bool Wood(double[] c, double least = .27)
        {
            double r = Evening.ToSrgb(c[0]), g = Evening.ToSrgb(c[1]), b = Evening.ToSrgb(c[2]), v = Math.Max(r, Math.Max(g, b)), d = v - Math.Min(r, Math.Min(g, b)); if (v < .12 || d <= 0 || r < v) return false; double h = 60 * (g - b) / d; return h >= 4 && h <= 46 && d / v > least && v < (h < 18 ? .7 : .92);
        }

        // step U1141: walls, shutters and trims are of painted wood, and from a step away they were as smooth as a toy of plastic. Their fibres show through the paint, so much of them; no stone, no iron, no glass
        public const double VEIL = .30;
        public static bool Painted(double[] c)
        {
            double r = Evening.ToSrgb(c[0]), g = Evening.ToSrgb(c[1]), b = Evening.ToSrgb(c[2]), v = Math.Max(r, Math.Max(g, b)), d = v - Math.Min(r, Math.Min(g, b)); return v > .34 && (d / v > .30 || white && v > .80) && !Wood(c);
        }
        internal static void White(Action draw) { bool was = white; white = true; try { draw(); } finally { white = was; } }
        // step U1142: roof tiles of clay, all corners from this one on: they have no place on the picture (U is CLAY)
        public const double CLAY = -1;
        internal static void Clay(Sculpt m, int from) { if (heard != null) for (int k = from; k < m.Count; k++) heard.Add(new Piece { Of = m.Pos, At = k, Clay = true }); }
        // a round log that lies along y, z up: its bark, not the ends
        internal static void Log(Sculpt m, int from, double seed)
        {
            if (heard != null) for (int k = from; k < m.Count; k++) { double x = m.Nor[k * 3], y = m.Nor[k * 3 + 1], z = m.Nor[k * 3 + 2]; if (y * y < .4 * (x * x + y * y + z * z)) Hear(m, k, m.Pos[k * 3 + 1], (m.Pos[k * 3 + 2] + .35 * m.Pos[k * 3]) * .6, seed); }
        }

        // a beam (Herds.Beam) at o, h its half measures: its corners from this one on; the grain runs along its longest side
        internal static void Beam(Sculpt m, int from, double[] o, double[] h, double[] c, double seed)
        {
            bool paint = heard != null && Painted(c) && Math.Max(h[0], Math.Max(h[1], h[2])) > .03; if (heard == null || !paint && !Wood(c)) return; int l = h[0] >= h[1] && h[0] >= h[2] ? 0 : h[1] >= h[2] ? 1 : 2; for (int k = from; k < m.Count; k++)
            {
                double N(int i) => Math.Abs(m.Nor[k * 3 + i]); int n = N(0) >= N(1) && N(0) >= N(2) ? 0 : N(1) >= N(2) ? 1 : 2, along = n == l ? (l + 1) % 3 : l, across = 3 - n - along; Hear(m, k, m.Pos[k * 3 + along] - o[along], m.Pos[k * 3 + across] - o[across], seed, paint);
            }
        }
        // a stick of rings of so many corners, how far along it each ring is; its two tips come last
        internal static void Stick(Sculpt m, int from, IList<double[]> at, IList<double> wide, double[] c, int sides)
        {
            if (heard == null || wide[0] < .006 || !Wood(c, .44)) return; double far = 0, seed = at[0][0] * 31 + at[0][1] * 17 + at[0][2] * 53; int n = at.Count; for (int k = 0; k < n; k++)
            {
                if (k > 0) { var d = Sculpt.Less(at[k], at[k - 1]); far += Math.Sqrt(Rounding.Dot(d, d)); } for (int s = 0; s < sides; s++) Hear(m, from + k * sides + s, far, wide[k] * 1.5 * Math.Cos(2 * Math.PI * s / sides), seed);
            }
            Hear(m, from + n * sides, -wide[0] * .8, 0, seed); Hear(m, from + n * sides + 1, far + wide[n - 1] * .8, 0, seed);
        }
        // step U1207: a round spar of two rings of so many corners, so long, so thick at its ends (Core/Vessels)
        internal static void Spar(Sculpt m, int from, double length, int sides, double ra, double rb, double[] c)
        {
            if (heard == null || Math.Max(ra, rb) < .006 || !Wood(c, .44)) return; double seed = m.Pos[from * 3] * 31 + m.Pos[from * 3 + 1] * 17 + m.Pos[from * 3 + 2] * 53; for (int k = 0; k < 2; k++) for (int s = 0; s < sides; s++) Hear(m, from + k * sides + s, k * length, (k == 0 ? ra : rb) * 1.5 * Math.Cos(2 * Math.PI * s / sides), seed);
        }
        // a plain box (Herds.Tooth), if it is painted, or a board (step U1145): doors had none of their fibres; a brick or a crumb is shorter
        const double BOARDLIKE = .05;
        internal static void Box(Sculpt m, int from, double[] o, double[] h, double[] c) { if (heard != null && (Painted(c) || Math.Max(h[0], Math.Max(h[1], h[2])) > BOARDLIKE && Wood(c))) Beam(m, from, o, h, c, o[0] * 7 + o[1] * 13 + o[2] * 29); }
        // any other board: its corners from this one on; the grain runs along this way, that one is across it
        internal static void Board(Sculpt m, int from, double[] along, double[] across, double[] middle, double seed, bool paint = false)
        {
            if (heard == null) return; for (int k = from; k < m.Count; k++) { var p = new[] { m.Pos[k * 3] - middle[0], m.Pos[k * 3 + 1] - middle[1], m.Pos[k * 3 + 2] - middle[2] }; Hear(m, k, Rounding.Dot(p, along), Rounding.Dot(p, across), seed, paint); }
        }
        // step U1145: a bent board of so many by so many pieces, its corners from this one on, the first number along it: a strake of a hull, a board of a deck
        internal static void Strake(Sculpt m, int from, int along, int across, double[] c)
        {
            if (heard == null) return; bool wood = Wood(c); if (!wood && !Painted(c)) return; double Far(int a, int b) { double x = m.Pos[a * 3] - m.Pos[b * 3], y = m.Pos[a * 3 + 1] - m.Pos[b * 3 + 1], z = m.Pos[a * 3 + 2] - m.Pos[b * 3 + 2]; return Math.Sqrt(x * x + y * y + z * z); }
            int row = across + 1, mid = across / 2, half = from + along / 2 * row; var wide = new double[row]; for (int j = 1; j < row; j++) wide[j] = wide[j - 1] + Far(half + j - 1, half + j); double far = 0, seed = m.Pos[from * 3] * 31 + m.Pos[from * 3 + 1] * 17 + m.Pos[from * 3 + 2] * 53;
            for (int i = 0; i <= along; i++) { if (i > 0) far += Far(from + i * row + mid, from + (i - 1) * row + mid); for (int j = 0; j <= across; j++) Hear(m, from + i * row + j, far, wide[j] - wide[across] / 2, seed, !wood); }
        }
        // what was drawn by itself first is laid into the whole (Ornaments.Put): its corners have other numbers there, and another size
        internal static void Moved(Sculpt own, Sculpt into, int from, double size)
        {
            if (heard == null) return; for (int k = 0; k < heard.Count; k++) { var q = heard[k]; if (!ReferenceEquals(q.Of, own.Pos)) continue; q.Of = into.Pos; q.At += from; q.U *= size; q.V *= size; }
        }

        // the corners heard since Listen that belong to this model, and where they lie on the picture. fine: how much smaller the thing is than a building
        const double HALF = .098;                                         // of a plank on the picture, in tiles
        public static Barks.Coat Grain(List<double> pos, double fine)
        {
            var all = heard; heard = null; if (all == null) return null; double size = Cladding.STUFF[Cladding.BOARDS].Size * fine; var widest = new Dictionary<double, double>(); var coat = new Barks.Coat();
            foreach (var q in all) if (ReferenceEquals(q.Of, pos) && !q.Clay) { double key = q.Shift * 8 + q.Plank; widest[key] = Math.Max(widest.TryGetValue(key, out double w) ? w : 0, Math.Abs(q.V)); }
            foreach (var q in all) if (ReferenceEquals(q.Of, pos)) if (q.Clay) coat.Add(q.At, CLAY, 0); else coat.Add(q.At, q.U / size + q.Shift + 8, 8 + q.Plank + q.V * Math.Min(1 / size, HALF / Math.Max(1e-6, widest[q.Shift * 8 + q.Plank])), q.Paint); return coat.At.Count == 0 ? null : coat;
        }
    }
}
