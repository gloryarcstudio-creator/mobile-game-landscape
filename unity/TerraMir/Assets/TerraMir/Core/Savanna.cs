// Step U804: zebras, impalas, gazelles and the roe with her fawn, drawn anew like the herds (Core/Herds). On the page their bodies are eggs on sticks. They come in parts that the scenes move: a body, a
// neck with its head that turns about the shoulders, legs that swing about the hip; every part keeps the place it turns about. Zebra, impala and gazelle look along +x: they are drawn along +z like all the
// others and turned at the end.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // drawn along +z, wanted along +x
        static Action<Sculpt> Turned(Action<Sculpt> draw) => m =>
        {
            int from = m.Count; draw(m); for (int k = from; k < m.Count; k++) { double x = m.Pos[k * 3], z = m.Pos[k * 3 + 2], nx = m.Nor[k * 3], nz = m.Nor[k * 3 + 2]; m.Pos[k * 3] = z; m.Pos[k * 3 + 2] = -x; m.Nor[k * 3] = nz; m.Nor[k * 3 + 2] = -nx; }
        };

        // ---- zebra: black stripes on white, across the body, turning along the rump; across the legs
        static void ZebraTail(Sculpt m) => Tassel(m, .95, ZWHITE, BLACK, 1);

        // ---- impala: red above, pale on the flanks, white below, black lines on the rump
        static void ImpalaHorns(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 }) { var at = new List<double[]>(); var wide = new List<double>(); for (int k = 0; k <= 16; k++) { double t = k / 16.0; at.Add(C((.018 + .046 * Math.Sin(Math.PI * Math.Min(1, t * 1.16)) + .012 * t) * s, .258 + .240 * t, .062 - .062 * Math.Sin(Math.PI * Math.Min(1, t * 1.05)) + .012 * t)); wide.Add(k == 16 ? .0014 : (.0108 - .0070 * t) * (t < .72 && k % 2 == 0 ? 1.13 : 1)); } m.Stick(at, wide, C(.060, .044, .034), t => 1 + .7 * t, 8); }
        }

        // ---- gazelle: small, a dark band along the flank, a striped face
        static void GazelleHorns(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 }) { var at = new List<double[]>(); var wide = new List<double>(); for (int k = 0; k <= 14; k++) { double t = k / 14.0; at.Add(C((.0070 + .0125 * Math.Sin(Math.PI * Math.Min(1, t * 1.1))) * s, .100 + .104 * t, .057 - .026 * Math.Sin(Math.PI * t * .92) + .006 * t)); wide.Add(k == 14 ? .0008 : (.0053 - .0033 * t) * (t < .75 && k % 2 == 0 ? 1.14 : 1)); } m.Stick(at, wide, C(.060, .044, .034), t => 1 + .7 * t, 7); }
        }
    }
}
