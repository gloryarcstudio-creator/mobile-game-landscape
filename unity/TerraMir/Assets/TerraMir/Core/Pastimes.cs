// The moving parts of the pastimes at the decorations (step U51), the prototype's updateChops and updateTelescopes
// without their sound and chips (those come later): the axe a resident swings at the chopping block (up slowly,
// down fast, a hit at each stroke; the first is told once a game, chronOnce chop1), the axe left stuck in a block no one
// uses, and the telescope's tube, low by day, turned up to the sky and slowly round while someone looks through it
// (chronOnce tel1 once it is evening).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Pastimes : IHeard
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public Func<double, double, double> Far { get; set; }
        public Func<double> Zoom { get; set; }
        public readonly Dictionary<int, double[]> TelA = new Dictionary<int, double[]>();   // telA: each tube's {p (tilt), y (turn)}
        public int ChopN;                                   // chopN: strokes so far
        public event Action<int> Chopped;                   // a stroke at the block on cell c (for the chips and the sound later)
        readonly Folk folk; readonly Lands lands;

        public Pastimes(Folk folk, Lands lands) { this.folk = folk; this.lands = lands; }

        // where in its swing the axe is: (t .72 + ct) mod 1
        public static double ChopV(double t, double ct) { double w = t * .72 + ct; return w - Math.Floor(w); }

        // the axe's turn about x in the hands: raised over .55 of the stroke (smoothstepped from .5 to -1.6), brought
        // down over the next .11, then resting on the block at .5
        public static double Swing(double v)
        {
            double sw = v < .55 ? .5 - 2.1 * (v / .55) * (v / .55) * (3 - 2 * v / .55) : v < .66 ? -1.6 + 2.1 * ((v - .55) / .11) : .5;
            return Math.Max(-1.6, Math.Min(.5, sw));
        }

        // updateChops: who is chopping now, and a stroke each time the axe comes down
        public void UpdateChops(double t)
        {
            foreach (var f in folk.People)
            {
                if (!f.Rest || !f.Chop || f.RestC < 0) continue;
                int hit = ChopV(t, f.Ct) >= .66 ? 1 : 0;
                if (hit == 1 && f.Hit == 0)
                {
                    ChopN++;
                    Chopped?.Invoke(f.RestC); if (this.By(f.X, f.Z, 6, 30)) this.Beep(210, .07, .02, "square", 140);
                    folk.ChronOnce("chop1");
                }
                f.Hit = hit;
            }
        }

        // a chopping block with no one at it shows its axe stuck in the top
        public bool Busy(int c) => folk.People.Exists(f => f.Rest && f.Chop && f.RestC == c);

        // updateTelescopes: the tube eases (1.2 a second) to -.75 up while used, else back to -.3, and turns slowly
        // round (.35 at most, by the cell) while used
        public void UpdateTelescopes(double dt, double t, double eve)
        {
            foreach (int c in folk.CellsOf(Folk.T_TELESCOPE))
            {
                if (lands.Hidden(c)) continue;
                if (!TelA.TryGetValue(c, out var a)) { a = new[] { -.3, 0 }; TelA[c] = a; }
                bool used = folk.People.Exists(f => f.Rest && f.Tele && f.RestC == c);
                double e = Math.Min(1, dt * 1.2);
                a[0] += ((used ? -.75 : -.3) - a[0]) * e;
                a[1] += ((used ? Math.Sin(t * .2 + c) * .35 : 0) - a[1]) * e;
                if (used && eve > .5) folk.ChronOnce("tel1");
            }
        }
    }
}
