// Step U1223: the round huts of palm leaves as the player likes them (Core/Homestyle): the canes of the walls, the hammock, the cushions, the mat, and what is painted on the board under the roof. A hut keeps
// its choice in the same digits as a house does; they only mean other things there.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        internal static double[] Owncane() => CANEWALL; internal static double[] Ownsling() => ROOMROSE; internal static double[] Owncushion() => ROOMOCHRE; internal static double[] Ownmat() => Lit(PINEGREEN, 1.35);

        // the mat by the door: three colours of the runner that was chosen, straw between them
        static double[][] Matdyes(Rooms.Plan p) { int n = Homestyle.Get(p.Taste, Homestyle.Part.Runner); if (n == 0) return new[] { ROOMOCHRE, CANEWALL, PINEGREEN, CANEWALL, ROOMROSE, CANEWALL, ROOMOCHRE }; double[] a = Evening.Lin(RUGS[n - 1][0]), c = Evening.Lin(RUGS[n - 1][2]); return new[] { a, CANEWALL, c, CANEWALL, a, CANEWALL, a }; }

        // the board under the roof with its waves, flowers or fish, one wall of the ten; l: half of its width
        static void Hutboard(Sculpt q, Rooms.Plan p, int kind, double l, double[] dye, int seed)
        {
            double mid = Rooms.TALL - .052; const double HIGH = .036, OUT = .0205; Wallbeam(q, p, 3, 0, mid, .014, l, HIGH, .0050, dye, seed, 1); var g = Inward(3);
            // a flat piece, its corners given round about it
            void Piece(double[] c, double light, params (double s, double y)[] at) { int f = q.Count, from = q.Tri.Count; foreach (var (s, y) in at) q.Corner(Onwall(p, 3, s, mid + y, OUT), g, c, light); for (int k = 2; k < at.Length; k++) q.Lay(f, f + k - 1, f + k); q.Settle(from); }
            const int EACH = 4; double step = 2 * l / EACH; for (int k = 0; k < EACH; k++)
            {
                double s = -l + step * (k + .5); if (kind == 1)      // waves: a white band that rises and falls, a drop over each trough
                {
                    const int CUTS = 6; double Wave(double t) => .0115 * Math.Cos(2 * Math.PI * t); for (int i = 0; i < CUTS; i++) { double a = (double)i / CUTS, b = (i + 1.0) / CUTS, x0 = s + step * (a - .5), x1 = s + step * (b - .5); Piece(CHINA, 1, (x0, Wave(a) - .0045), (x0, Wave(a) + .0045), (x1, Wave(b) + .0045), (x1, Wave(b) - .0045)); }
                    Piece(CHINA, 1, (s - .0055, .0125), (s, .0195), (s + .0055, .0125), (s, .0065));
                }
                else if (kind == 2)      // flowers with five leaves, a leaf of green between them
                {
                    for (int i = 0; i < 5; i++) { double w = 2 * Math.PI * i / 5, x = Math.Sin(w), y = Math.Cos(w), r = .0225; Piece(CHINA, 1, (s + x * .004, y * .004), (s + x * r * .62 - y * .0082, y * r * .62 + x * .0082), (s + x * r, y * r), (s + x * r * .62 + y * .0082, y * r * .62 - x * .0082)); }
                    var disc = new (double, double)[8]; for (int i = 0; i < 8; i++) disc[i] = (s + .0062 * Math.Sin(i * Math.PI / 4), .0062 * Math.Cos(i * Math.PI / 4)); int f = q.Count, from = q.Tri.Count; foreach (var (a, b) in disc) q.Corner(Onwall(p, 3, a, mid + b, OUT + .0008), g, ROOMOCHRE, 1.15); for (int i = 2; i < 8; i++) q.Lay(f, f + i - 1, f + i); q.Settle(from);
                }
                else      // small fish, one behind another; each second one swims a little lower
                {
                    double y = k % 2 == 0 ? .006 : -.007; var body = new (double, double)[10]; for (int i = 0; i < 10; i++) { double w = 2 * Math.PI * i / 10; body[i] = (s + .0215 * Math.Cos(w), y - .0105 * Math.Sin(w)); } Piece(CHINA, 1, body); Piece(CHINA, 1, (s + .0185, y), (s + .0320, y + .0110), (s + .0290, y), (s + .0320, y - .0110));
                    int f = q.Count, from = q.Tri.Count; foreach (var (a, b) in new[] { (-.0135, .0052), (-.0105, .0052), (-.0105, .0018), (-.0135, .0018) }) q.Corner(Onwall(p, 3, s + a, mid + y + b, OUT + .0008), g, WROUGHT); q.Lay(f, f + 1, f + 2); q.Lay(f, f + 2, f + 3); q.Settle(from);
                }
            }
        }
    }
}
