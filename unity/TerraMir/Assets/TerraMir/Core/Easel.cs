// The easel (step U61), the prototype's paintStart, paintFolk and updatePaintings' bands. A resident (one at a time,
// 14..22 s, not late in the evening; the rain comes with the weather) paints, swaying a little; a new painting is begun
// when the last one is done, of the season (spring while the prototype keeps the seasons off) or, late in the day, of
// the evening over the valley. It fills over 40 s of work, band by band (the meadow, the hills, the sky, the sun) and
// stays on the canvas. A finished painting is told by its name, the first always and the others near the camera. The
// place is in Core/Folk.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Easel
    {
        public static readonly int[][] PAINT_COL = {
            new[] { 0x9fd17a, 0xe9a7c3, 0xc9e8f8, 0xfff0a0 }, new[] { 0xe7d36a, 0x4f9a56, 0x8fcdf0, 0xffd23f }, new[] { 0xc79a4a, 0xe0732c, 0xc6d3df, 0xf3b24e },
            new[] { 0xf2f5f8, 0xc9d6e2, 0x9fb4c8, 0xf8eed0 }, new[] { 0x4f6a4a, 0x2f4d3f, 0x6a5a9e, 0xffe59a } };
        public static readonly string[] PAINT_NAME = { "Весенний сад", "Летний луг", "Осенний лес", "Зимняя тишина", "Вечер над долиной" };
        public static readonly double[][] PAINT_BAND = { new[] { 0, 0, .3 }, new[] { .055, .3, .6 }, new[] { .115, .55, .92 }, new[] { 0, .9, 1 } };   // each band's height on the canvas, and when it is painted

        public sealed class Painting { public double P; public int K; }   // paintS: how far it is painted, which picture

        public readonly Dictionary<int, Painting> PaintS = new Dictionary<int, Painting>();
        public int PaintN;
        public Func<int, bool> NearCam;                  // nearCam(c)
        public Func<int> Season = () => -1;              // seasonNow: off in the prototype
        public Func<int, int, int> Subject;              // step U1029: what is painted next on this cell's easel after that picture (Core/Canvases.Next); null: the page's four seasons and the evening
        public Func<int, bool> Own = c => false;         // step U1283: a picture of the player's stands on this cell's easel: whoever comes looks at it and begins no other
        public event Action<string, float> Toast;
        readonly Folk folk;

        public Easel(Folk folk)
        {
            this.folk = folk;
            folk.PaintSat = PaintStart; folk.PaintFolk = PaintFolk;
        }

        double Eve() => folk.Eve != null ? folk.Eve() : 0;

        // paintStart(c)
        public void PaintStart(int c)
        {
            if (Own(c) && PaintS.ContainsKey(c)) return;
            if (!PaintS.TryGetValue(c, out var q) || q.P >= 1) PaintS[c] = new Painting { K = Subject != null ? Subject(c, q == null ? -1 : q.K) : Eve() > .55 ? 4 : Math.Max(0, Season()) };
        }

        public static string Told(int k) => "У мольберта готова картина «" + Canvases.NAME[k] + "»";

        // paintFolk(f, dt, t)
        public void PaintFolk(Folk.Person f, double dt, double t)
        {
            if (!PaintS.TryGetValue(f.RestC, out var q)) return;
            f.RotZ = Math.Sin(t * 1.3 + f.Ph) * .05;
            if (q.P >= 1 || Own(f.RestC)) return;
            q.P = Math.Min(1, q.P + dt / 40);
            if (q.P >= 1)
            {
                PaintN++;
                if (folk.ChronOnce("paint1") || NearCam != null && NearCam(f.RestC)) Toast?.Invoke(Told(q.K), 3.6f);
            }
        }

        // how far band k of the painting is done (updatePaintings)
        public static double Band(Painting q, int k) { var b = PAINT_BAND[k]; return Math.Max(0, Math.Min(1, (q.P - b[1]) / (b[2] - b[1]))); }

        // the brush's turn in the painter's hand (updatePaintings)
        public static double BrushA(double t, double ph) => -.55 + Math.Sin(t * 5 + ph) * .35 + (Math.Sin(t * 1.7 + ph) > .3 ? .25 : 0);
    }
}
