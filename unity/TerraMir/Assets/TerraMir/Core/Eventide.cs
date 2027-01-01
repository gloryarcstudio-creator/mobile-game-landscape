// Step U1208: an evening at home. Before, those at the table drank their tea by lamplight as they did at noon. When it is dark the one on this side of the table reads aloud from a book and turns a page
// now and then, the one on the other side knits a scarf that grows longer, and the ball of wool lies on the rug, where the cat bats it. A child at the table or on the rug listens. Only in the rooms with a
// table (Core/Furnishings); drawn by Runtime/HomeView, heard through Core/Homely.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class HouseLife
    {
        public bool Evenings => Night && P.Lived && !P.Small;      // step U1243: the book and the knitting wait while a treat is cut
        public bool Reads(One o) => Evenings && !Gathers && o.Settled && !o.Child && o.At == Spots[0];
        public bool Knits(One o) => Evenings && !Gathers && o.Settled && !o.Child && o.At == Spots[1];
        One Reader => List.Find(Reads); public One Handy => List.Find(Knits);

        // ---- the book: it leans toward the reader, a page is turned from the right hand to the left
        public const double LEAF = 9, TURNS = 1.3, BOOKLEANS = .72; public static readonly double[] BOOKAT = { 0, .226, .122 };      // seconds a page is read and those it takes to turn it; how far the book leans back; its middle, from the reader's feet
        public double Leaf { get; private set; }                // 0: the right page lies, 1: it is over on the left; between two pages 0
        public int Leaves1 { get; private set; }
        // a point of the open book (x to the reader's left, y off the page, z up the page) in the reader's frame
        public static double[] Onbook(double x, double y, double z) { double c = Math.Cos(BOOKLEANS), s = Math.Sin(BOOKLEANS); return new[] { BOOKAT[0] + x, BOOKAT[1] + y * c + z * s, BOOKAT[2] - y * s + z * c }; }
        public static double Over(double leaf) => Math.PI * (1 - leaf * leaf * (3 - 2 * leaf));      // the leaf's turn about the spine: from the reader's right over to the left

        // ---- the knitting
        public const double LONGEST = .150, SHORTEST = .018; public static readonly double[] KNITAT = { 0, .232, .112 };
        public double Scarf { get; private set; } = .060; public double Stitch => Math.Sin(clock * 9.8); double page = LEAF * .5;

        // the ball on the rug: batted by the cat it rolls to and fro, else a pull of the thread turns it a little
        public const double WOOL = .021; public double BallU { get; private set; } public double BallW { get; private set; } public double Rolled { get; private set; } double push;
        bool Plays1 => Cat != null && Cat.Rug && Handy != null && Math.Floor(clock / 6.5) % 3 != 2;

        void Eventide(double dt)
        {
            if (!P.Lived || P.Small) return; var reader = Evenings ? Reader : null;
            if (reader == null) { Leaf = 0; page = LEAF * .5; } else if ((page -= dt) < 0) { if (page < -TURNS) { page = LEAF; Leaf = 0; Leaves1++; } else Leaf = Math.Min(1, -page / TURNS); }
            if (Handy != null) { Scarf += dt * .0011; if (Scarf > LONGEST) Scarf = SHORTEST; }      // the next one
            double u = Rooms.RugU(P) - (P.X > 0 ? .030 : -.030), w = Rooms.RugW(P) + .062, off = 0; if (Plays1) { push += dt * 1.9; off = .030 * Math.Sin(push) + .012 * Math.Sin(push * 2.7); } double to = u + off, was = BallU; if (BallU == 0) was = BallU = to; BallU += (to - BallU) * Math.Min(1, dt * 6); BallW = w; Rolled += (BallU - was) / WOOL;
            foreach (var o in List)
            {
                if (!Evenings || !o.Settled) continue; if (Reads(o)) { bool heard = List.Exists(x => x != o && x.Settled && !x.At.Sleeps && (x.Child || x.At.Place == "tea")); o.Does = heard ? "читает вслух" : "читает книгу"; o.Hands = Figure.Hands.Hold; }
                else if (Knits(o)) { o.Does = "вяжет шарф"; o.Hands = Figure.Hands.Hold; } else if (o.Child && reader != null && (o.At.Place == "tea" || o.At.Place == "rug" && !o.At.Sleeps && !Cat1)) o.Does = "слушает сказку";
            }
        }
        bool Cat1 => Cat != null && Cat.Rug;

        // where the hands are: at the lower corners of the book, the right one goes along with the page; on the needles
        bool Homegrips(One o, out Grips.At right, out Grips.At left)
        {
            right = left = default; if (Reads(o))
            {
                var l = Onbook(.053, -.004, -.024); left = new Grips.At(l[0], l[1], l[2]); double a = Over(Leaf); var r = Leaf > 0 && Leaf < .92 ? Onbook(Math.Cos(a) * .046, Math.Sin(a) * .046 + .004, -.016) : Onbook(-.053, -.004, -.024); right = new Grips.At(r[0], r[1], r[2]); return true;
            }
            if (!Knits(o)) return false; double tick = Stitch * .006; right = new Grips.At(-.040, KNITAT[1] + tick, KNITAT[2] - .034); left = new Grips.At(.040, KNITAT[1] - tick, KNITAT[2] - .034); return true;
        }
    }

    public static partial class Herds
    {
        static readonly double[] LEAFWHITE = { .84, .77, .62 }, LETTERS = { .22, .17, .13 };
        static double Pagehigh(double x) => .0030 + .0062 * Math.Pow(Math.Sin(Math.PI * Math.Min(1, x / .0560 * .94 + .06)), .8);
        // a page from the spine at 0 to its edge, on this side; lines of writing on it
        static void Homepage(Sculpt m, int side, double lift, int seed)
        {
            const int N = 8; const double WIDE = .0560, HIGH = .0390; foreach (int face in new[] { 1, -1 }) { int f = m.Count, first = m.Tri.Count; for (int k = 0; k <= N; k++) { double x = WIDE * k / N, d = (Pagehigh(x + .001) - Pagehigh(Math.Max(0, x - .001))) / .002; foreach (int e in new[] { -1, 1 }) m.Corner(C(side * x, lift + Pagehigh(x) + face * .0002, e * HIGH), C(-side * d * face, face, 0), LEAFWHITE, .90 + .14 * k / N); } for (int k = 0; k < N; k++) { int a = f + k * 2; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); } m.Settle(first); }
            for (int k = 0; k < 7; k++) { double z = .0270 - .0088 * k, x0 = k == 0 ? .0150 : .0075, x1 = k == 6 ? .0260 : .0475 - .0040 * Sculpt.Dice(seed, k); var at = new List<double[]>(); for (int i = 0; i <= 4; i++) { double x = x0 + (x1 - x0) * i / 4; at.Add(C(side * x, lift + Pagehigh(x) + .0006, z)); } m.Stick(at.ToArray(), Even(5, .0008), LETTERS, t => 1, 3); }
        }
        // an open book, its spine along z, the pages looking up: two boards in red cloth, the thickness of the pages, a ribbon
        static void Homebook(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 }) { Beam(m, C(s * .0300, -.0022, 0), C(.0300, .0016, .0430), CRIMSON, 8101 + s, 1); Beam(m, C(s * .0285, .0010, 0), C(.0270, .0020, .0388), Lit(LEAFWHITE, .80), 8103 + s, 1); Homepage(m, s, 0, 8110 + s); }
            Beam(m, C(0, -.0030, 0), C(.0040, .0018, .0430), Lit(CRIMSON, .7), 8107, 1); m.Stick(new[] { C(.0010, .0044, .0400), C(.0016, .0046, -.0380), C(.0030, -.0020, -.0470), C(.0050, -.0160, -.0500) }, Even(4, .0016), C(.78, .50, .08), t => 1, 4);
        }
        static void Homeleaf(Sculpt m) => Homepage(m, 1, 0, 8120);
        internal static void Homethread(Sculpt m) => m.Stick(new[] { C(0, 0, 0), C(0, 0, 1) }, Even(2, .0011), C(.70, .055, .050), t => 1, 4);
    }
}
