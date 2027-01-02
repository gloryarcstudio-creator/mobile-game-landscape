// Step U1272: the stones that were opened at the quarry (Core/Geode) have their own case in the cabinet of finds (Core/Cabinet): it hangs on the wall over the palm, three shelves with four places each, in every place the half of a stone or, where
// it was not found yet, a card with a question mark. The case is a sight of the room like the others: the sixth one.
using System;

namespace TerraMir.Core
{
    public static partial class Rooms
    {
        public const int STONECASE = 5; internal const double STONEAT = -.218, STONEUP = .432, STONEWIDE = .134, STONETALL = .112, STONEDEEP = .046;      // where it hangs on the left wall: its middle, half its size, how deep
    }

    public static partial class Herds
    {
        static void Stonewall(Sculpt m, Rooms.Plan p, int seed)
        {
            const double S = Rooms.STONEAT, Y = Rooms.STONEUP, H = Rooms.STONEWIDE, V = Rooms.STONETALL, D = Rooms.STONEDEEP, EDGE = .0065; var wood = Lit(OAKEN, 1.25); double[] W(double s, double y, double d) => Onwall(p, 1, s, y, d);
            // the back with cloth, the box round it, a crown above and a moulding below
            Wallpiece(m, p, 1, S - H, S + H, Y - V, Y + V, .0060, (s, y) => { double edge = Math.Min(H - Math.Abs(s - S), V - Math.Abs(y - Y)); return Lit(C(.250, .215, .160), .74 + .34 * Ease(0, .030, edge)); }, .030);
            foreach (int e in new[] { -1, 1 }) { Wallbeam(m, p, 1, S + e * (H + EDGE), Y, D / 2, EDGE, V + EDGE * 2, D / 2, wood, seed + e, 2, .3); Wallbeam(m, p, 1, S, Y + e * (V + EDGE), D / 2, H, EDGE, D / 2, wood, seed + 3 + e, 2, .3); }
            Wallbeam(m, p, 1, S, Y + V + .0185, D / 2 + .004, H + .0210, .0055, D / 2 + .004, Lit(OAKEN, 1.45), seed + 6, 2, .5); Wallbeam(m, p, 1, S, Y - V - .0180, D / 2 + .003, H + .0170, .0050, D / 2 + .003, Lit(OAKEN, 1.40), seed + 7, 2, .5);
            double each = 2 * V / 3, wide = 2 * H / 4; for (int row = 0; row < 3; row++)
            {
                double low = Y + V - each * (row + 1); if (row < 2) Wallbeam(m, p, 1, S, low, D * .46, H, .0030, D * .42, Lit(wood, 1.15), seed + 10 + row, 2, .4); double floor = low + (row < 2 ? .0030 : 0);
                for (int k = 0; k < 4; k++)
                {
                    // seen from the room the first place is the left one: along this wall that is the one farthest to the front
                    int kind = row * 4 + k; double s = S + H - wide * (k + .5); bool has = (p.Stones >> kind & 1) != 0; if (has) { var at = W(s, floor + .0255, D * .36); Posed(m, at, C(-Math.Sin(.16), Math.Cos(.16), 0), C(Math.Cos(.16), Math.Sin(.16), 0), q => Ornaments.Put(q, r => Gdhalf(r, kind, -1, 3), C(0, 0, 0), .255)); foreach (int e in new[] { -1, 1 }) m.Stick(new[] { W(s + e * .0130, floor, D * .62), W(s + e * .0130, floor + .0060, D * .60) }, Even(2, .0016), GILDING, t => 1.1, 5); }
                    else Posed(m, W(s, floor + .0235, D * .32), C(1, 0, 0), C(0, -1, 0), q => { Beam(q, C(0, 0, 0), C(.0165, .0011, .0200), Lit(CHINA, .92), seed + 20 + kind, 1, .2); q.Stick(new[] { C(-.0065, .0018, -.0080), C(-.0038, .0018, -.0122), C(.0032, .0018, -.0122), C(.0065, .0018, -.0080), C(.0046, .0018, -.0026), C(0, .0018, .0010), C(0, .0018, .0052) }, Even(7, .0017), C(.300, .200, .110), t => 1, 5); Orb(q, C(0, .0018, .0112), .0021, .0016, .0021, t => C(.300, .200, .110), 8, 5); });
                    // a brass plate at the edge of the shelf with its name
                    Wallbeam(m, p, 1, s, row < 2 ? low : Y - V - EDGE, row < 2 ? D * .88 + .0006 : D + .0006, .0125, .0022, .0006, has ? LEAFGOLD : Lit(CHINA, .8), seed + 40 + kind, 1, .2);
                }
            }
            // the frame of the glass doors: thin brass, in the middle where they meet
            foreach (double s in new[] { S - H + .0015, S, S + H - .0015 }) m.Stick(new[] { W(s, Y - V, D), W(s, Y + V, D) }, Even(2, .0016), GILDING, t => 1.1, 5); foreach (int e in new[] { -1, 1 }) Orb(m, W(S + e * .0055, Y - .010, D + .0018), .0024, .0024, .0024, t => LEAFGOLD, 8, 6);
            if (p.Stones == (1 << Geode.KINDS) - 1) Posed(m, W(S, Y + V + .0200, D + .0100), C(0, 1, 0), C(1, 0, 0), q => Prizeribbon(q, C(0, 0, 0), seed + 60));
        }
    }
}
