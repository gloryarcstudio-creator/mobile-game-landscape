// Step U1271: what stands at an evening with fireworks over the bay (Core/Skyfirelife): the raft with its five tubes, the log on which one sits. y = 0 is the water under the raft, the ground under the log.
using System;
using static TerraMir.Core.Sculpt;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // the mouths of the tubes on the raft: to the side, how high, to the front
        public static readonly double[][] SFTUBES = { new[] { 0.0, .470, 0.0 }, new[] { -.21, .400, .03 }, new[] { .21, .400, .03 }, new[] { -.38, .330, -.02 }, new[] { .38, .330, -.02 } }; public const double SFSEAT = .150, SFLOG = .46, SFDECK = .098;
        static readonly int[] SFBANDS = { 0xffd166, 0xff6b6b, 0x7bdff2, 0xf28ab0, 0xb8f27c };

        internal static void Sfraft(Sculpt m)
        {
            double[] tarred = C(.17, .105, .060), plank = C(.50, .335, .185), paper = C(.66, .50, .32), iron = C(.16, .16, .18); for (int k = 0; k < 6; k++) { double u = -.55 + .22 * k, e = .58 + .035 * (k * 7 % 3 - 1); Timber(m, C(u, .012, -e), C(u, .012, e), .086, .080, 12710 + k, null, .06, 11); }
            foreach (int s in new[] { -1, 1 }) { Beam(m, C(0, .088, s * .36), C(.660, .0160, .042), Lit(tarred, 1.5), 12716 + s, 6, .002); for (int k = 0; k < 6; k++) Orb(m, C(-.55 + .22 * k, .106, s * .36), .011, .007, .011, y => iron, 7, 3); }
            for (int k = 0; k < 4; k++) Beam(m, C(.003 * k, .0975, -.125 + .083 * k), C(.500 - .008 * (k % 2), .0080, .0385), Lit(plank, .9 + .08 * (k * 2 % 3)), 12720 + k, 10, .0016);
            // the rack: a board with holes, out of which the tubes look, on two cheeks
            foreach (int s in new[] { -1, 1 }) Beam(m, C(s * .475, .190, .01), C(.0130, .088, .075), Lit(plank, .74), 12726 + s, 4, .002); foreach (int z in new[] { -1, 1 }) Beam(m, C(0, .245, .01 + z * .072), C(.490, .020, .0100), Lit(plank, .82), 12729 + z, 10, .0018);
            for (int k = 0; k < 5; k++)
            {
                var at = SFTUBES[k]; double r = k == 0 ? .062 : k < 3 ? .054 : .046, top = at[1]; var dye = Evening.Lin(SFBANDS[k]); Turn(m, new[,] { { 0, .104 }, { r, .104 }, { r, top - .100 }, { r + .0035, top - .098 }, { r + .0035, top - .050 }, { r, top - .048 }, { r, top - .016 }, { r + .003, top - .014 }, { r + .003, top }, { r - .010, top }, { r - .012, top - .060 }, { 0, top - .060 } }, 20, (i, w) => i is 3 or 4 ? Lit(dye, .92) : i >= 10 ? C(.022, .020, .020) : i is 7 or 8 or 9 ? Lit(iron, 1.3) : Lit(paper, .86 + .14 * Math.Cos(w * 2 + k)), C(at[0], 0, at[2]));
            }
            // a chest with what comes next, and a pail of water, as it should be
            Beam(m, C(-.36, .150, .40), C(.115, .048, .070), Lit(plank, .80), 12734, 5, .003); Beam(m, C(-.36, .203, .40), C(.122, .0070, .076), Lit(plank, 1.02), 12735, 5, .002); foreach (int s in new[] { -1, 1 }) Beam(m, C(-.36 + s * .075, .152, .472), C(.0080, .050, .0040), iron, 12736 + s, 1, .001);
            Turn(m, new[,] { { 0, .106 }, { .046, .106 }, { .056, .205 }, { .060, .207 }, { .060, .212 }, { .054, .212 }, { .050, .188 }, { 0, .188 } }, 18, (i, w) => i >= 6 ? C(.10, .22, .27) : i is 3 or 4 or 5 ? Lit(iron, 1.5) : Lit(C(.40, .42, .44), .92 + .10 * Math.Cos(w * 3)), C(.34, 0, .42));
            m.Stick(new[] { C(.282, .208, .42), C(.300, .262, .42), C(.34, .280, .42), C(.380, .262, .42), C(.398, .208, .42) }, new[] { .0042, .0038, .0040, .0038, .0042 }, iron, t => 1, 6);
        }
        // a log one sits on, flattened above, between two stones
        internal static void Sflog(Sculpt m)
        {
            int from = m.Count; Timber(m, C(-SFLOG - .05, .078, 0), C(SFLOG + .05, .080, .01), .084, .078, 12740, null, .07, 15); for (int k = from; k < m.Count; k++) if (m.Pos[k * 3 + 1] > SFSEAT - .012) { m.Pos[k * 3 + 1] = SFSEAT - .012 + (m.Pos[k * 3 + 1] - SFSEAT + .012) * .35; }
            Cobble(m, C(-.33, .022, .085), .052, .034, .038, C(.46, .44, .42), 12741); Cobble(m, C(.30, .020, -.088), .056, .032, .040, C(.42, .41, .41), 12742);
        }
        // the small scene for the page: the raft under a golden willow and a red heart of lights
        internal static void Toyfire(Sculpt m)
        {
            Toysea(m, 12750); Ornaments.Put(m, Sfraft, C(0, -.02, .12), .52, -.25);
            void Dots(Salute.Shell kind, double x, double y, double z, double size, int a, int b) { foreach (var p in Salute.Drawn(kind)) { var c = Evening.Lin(Salute.Cols[p[2] > 0 ? b : a]); Orb(m, C(x + p[0] * size, y + p[1] * size, z), .0135, .0135, .0135, t => Lit(c, 1.15), 6, 4); } }
            Dots(Salute.Shell.Heart, -.20, .56, -.10, .155, 0, 4); Dots(Salute.Shell.Flower, .22, .70, -.16, .150, 2, 1); m.Stick(new[] { C(-.05, .235, .12), C(-.11, .33, .02), C(-.19, .44, -.09) }, new[] { .006, .004, .0015 }, Evening.Lin(0xffc45a), t => 1.1, 6); m.Stick(new[] { C(.06, .235, .10), C(.13, .40, -.02), C(.215, .55, -.15) }, new[] { .006, .004, .0015 }, Evening.Lin(0xffc45a), t => 1.1, 6);
        }
    }
}
