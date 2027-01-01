// Step U1263: a wall for a house that is being built, board by board (Core/Wallcrew shows it, Runtime/WallcrewPanel plays it). A frame with a window or a door has empty places, one after another from below; of three boards one has
// the right length; two nails hold it, one at each end, hit in turns. However short the swing was, a few more blows drive a nail home: nothing can go wrong for good.
// Places are the wall's: x to the right from its middle, y from the ground.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Boardwall
    {
        public const double HALF = .66, LOW = .045, ROW = .130, TOP = .565; public const int ROWS = 4, NAILS = 2, CHOICE = 3;      // half the wall's width; the sill; how high a board is; where the last one ends
        public readonly struct Gap { public readonly int Row; public readonly double From, To; public Gap(int row, double from, double to) { Row = row; From = from; To = to; } public double Long => To - From; public double Middle => (From + To) / 2; public double Y => LOW + (Row + .5) * ROW; }
        // what stays open: from, to, the lowest row, so many rows; a door begins at the sill
        public readonly struct Hole { public readonly double From, To; public readonly int Row, Rows; public Hole(double from, double to, int row, int rows) { From = from; To = to; Row = row; Rows = rows; } public bool Door => Row == 0; }
        public sealed class Plan { public string Name; public Hole[] Holes; public double[] Joints; public Gap[] Gaps; }      // Joints: where the boards of each row meet, NaN: in one piece

        static Plan Made(string name, Hole[] holes, double[] joints)
        {
            var all = new List<Gap>(); for (int r = 0; r < ROWS; r++)
            {
                var ends = new List<double> { -HALF }; foreach (var h in holes) if (r >= h.Row && r < h.Row + h.Rows) { ends.Add(h.From); ends.Add(h.To); } ends.Add(HALF);
                for (int k = 0; k + 1 < ends.Count; k += 2) { double a = ends[k], b = ends[k + 1]; if (!double.IsNaN(joints[r]) && joints[r] > a + .1 && joints[r] < b - .1) { all.Add(new Gap(r, a, joints[r])); a = joints[r]; } all.Add(new Gap(r, a, b)); }
            }
            return new Plan { Name = name, Holes = holes, Joints = joints, Gaps = all.ToArray() };
        }
        const double NO = double.NaN;
        public static readonly Plan[] PLANS =
        {
            Made("Стена с окном", new[] { new Hole(-.08, .32, 1, 2) }, new[] { NO, NO, NO, NO }), Made("Стена с дверью", new[] { new Hole(-.40, -.06, 0, 3) }, new[] { NO, NO, NO, .20 }),
            Made("Стена с двумя окнами", new[] { new Hole(-.44, -.16, 1, 2), new Hole(.16, .44, 1, 2) }, new[] { .10, NO, NO, NO }), Made("Стена с широким окном", new[] { new Hole(-.36, .26, 1, 2) }, new[] { -.22, NO, NO, .10 }),
        };

        public int At { get; private set; } public int Done { get; private set; } public int Built { get; private set; }      // the plan; so many boards are in their places; so many walls so far
        public Plan Now => PLANS[At]; public bool Whole => Done >= Now.Gaps.Length; public Gap Next => Now.Gaps[Math.Min(Done, Now.Gaps.Length - 1)];
        public readonly double[] Lies = new double[CHOICE]; public int Right { get; private set; } public bool Put { get; private set; } readonly double[] deep = new double[NAILS]; readonly Func<double> dice;      // how long the three boards are; the one that fits; it is in its place; how deep its nails are, 0 … 1

        public Boardwall(Func<double> dice, int first = 0) { this.dice = dice; At = first % PLANS.Length; Lay(); }
        public double Deep(int nail) => deep[nail]; public static double Nailx(Gap g, int nail) => nail == 0 ? g.From + .045 : g.To - .045;
        // whose turn it is: the one whose nail is less deep, the left one first; −1: both are in
        public int Hand { get { if (!Put) return -1; bool a = deep[0] >= 1, b = deep[1] >= 1; return a && b ? -1 : a ? 1 : b ? 0 : deep[0] <= deep[1] ? 0 : 1; } }

        // three boards: one that fits, and two that are clearly longer or shorter. Their lengths differ by a hand at least, and none of them is longer than the wall
        void Lay()
        {
            Put = false; deep[0] = deep[1] = 0; if (Whole) return; double fits = Next.Long; Right = (int)(dice() * CHOICE) % CHOICE; var others = new List<double>(); foreach (double d in new[] { -.24, -.13, .13, .24, .36 }) if (fits + d >= .20 && fits + d <= 2 * HALF + .01) others.Add(fits + d); while (others.Count < CHOICE - 1) others.Add(fits - .24 - .11 * (others.Count + 1));
            int p = (int)(dice() * others.Count) % others.Count, q = (p + 1 + (int)(dice() * (others.Count - 1))) % others.Count; if (q == p) q = (p + 1) % others.Count; int n = 0; for (int k = 0; k < CHOICE; k++) Lies[k] = k == Right ? fits : others[n++ == 0 ? p : q];
        }
        // one of the three is taken: 0 it fits, −1 it is too short, 1 it is too long
        public int Pick(int k) { if (Put || Whole || k < 0 || k >= CHOICE) return 0; if (k == Right) { Put = true; return 0; } return Lies[k] < Next.Long ? -1 : 1; }
        // a blow on the nail whose turn it is, swing 0 … 1: a full swing drives it home at once; true: it is in
        public bool Hit(double swing)
        {
            int h = Hand; if (h < 0) return false; deep[h] = Math.Min(1, deep[h] + .34 + .66 * Math.Max(0, Math.Min(1, swing))); if (deep[h] > .985) deep[h] = 1; return deep[h] >= 1;
        }
        // both nails are in: on to the next place
        public void Goes() { if (Hand >= 0 || !Put) return; Done++; Lay(); }
        // a new frame for the one they had begun
        public void Clean() { Done = 0; Lay(); }
        // the wall is carried away, the next one is another
        public void Another() { if (!Whole) return; Built++; At = (At + 1) % PLANS.Length; Done = 0; Lay(); }
    }
}
