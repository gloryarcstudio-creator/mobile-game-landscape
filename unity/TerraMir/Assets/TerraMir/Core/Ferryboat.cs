// Step U1202: the boat that brings the newcomers (Core/Landfall): roomy, with two benches, a tall mast, a boom that swings, an old skipper at the tiller; its bow toward +z, the water at y .06. And what the
// newcomers carry: a suitcase with belts and a bag of carpet, each hanging from its handle at the origin.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Skiffs
    {
        static readonly Form FERRY = new Form { Stern = -.68, Bow = .86, Half = .275, Low = -.030, High = .205, Rise = .085, Flat = .76 };
        static readonly double[] SEAGREEN = { .022, .290, .310 }, TILERED = { .560, .110, .050 }, SAILCREAM = { .930, .870, .720 }, SUNNY = { .880, .500, .090 };
        public static readonly double[] FERRYLAMP = { -.070, .540, -.700 };      // where its lantern hangs
        public const double FERRYMAST = .400, FERRYBOOM = .640;       // where the mast stands, how high the boom hangs: over the heads of those who sit

        internal static void Ferryhull(Sculpt m) => Ferryhull(m, SEAGREEN, CREAM, TILERED, true);
        // step U1256: the player's own (Core/Ownboat): its side in other colours, its small sail and its pennant are painted ones, a board for the name on either side of the bow
        internal static void Ownhull(Sculpt m, int nth) { var s = Ownboat.SIDES[nth]; Ferryhull(m, Ownboat.Paint(s.Top), Ownboat.Paint(s.Middle), Ownboat.Paint(s.Low), false); foreach (int side in new[] { -1, 1 }) { var n = Boardat(.5, .5, side, 1); var o = Boardat(.5, .5, side, 0); Patch(m, 10, 2, (u, v) => { double q = v * 2 - 1, edge = Math.Abs(q) > .99 || u < .01 || u > .99 ? -.004 : .0050; return Boardat(-.022 + 1.044 * u, .5 + .60 * q, side, edge); }, C(n[0] - o[0], n[1] - o[1], n[2] - o[2]), (u, v) => PALE, (u, v) => .82); } }
        internal static double[] Boardat(double u, double v, int side, double over) { double t = .580 + .242 * u, e = .004; var a = FERRY.Skin(t, FERRY.At(t, FERRY.Sheer(t) - .016 - .058 * (1 - v)), side); var b = FERRY.Skin(t + e, FERRY.At(t + e, FERRY.Sheer(t + e) - .016 - .058 * (1 - v)), side); double dx = b[0] - a[0], dz = b[2] - a[2], l = Math.Sqrt(dx * dx + dz * dz); return C(a[0] + side * dz / l * (over + .0075), a[1], a[2] - side * dx / l * (over + .0075)); }
        static void Ferryhull(Sculpt m, double[] top, double[] middle, double[] low, bool sails)
        {
            Planks(m, FERRY, 0, 1, 7, .006, k => k == 6 ? top : k == 5 ? middle : k < 2 ? low : OAK); Inside(m, FERRY, .060, 8); Rail(m, FERRY, PALE, .0125); Stern(m, FERRY, top); Deck(m, FERRY, .84, 1, .012, 7, PALE);
            Bench(m, FERRY, -.440, .145, .120); Bench(m, FERRY, -.110, .145, .115); Bench(m, FERRY, .160, .145, .110);
            // the mast in its bench, the stays, a pennant
            Bench(m, FERRY, FERRYMAST, .165, .070); var tip = C(0, 1.720, FERRYMAST - .030); m.Stick(new[] { C(0, .062, FERRYMAST), C(0, .800, FERRYMAST - .010), tip }, new[] { .0215, .0190, .0100 }, OAK, t => 1.05 + .25 * t, 9);
            Ornaments.Egg(m, Up(tip, .012), C(.017, .017, .017), SUNNY, 10, 7); foreach (double y in new[] { .180, .690, 1.500 }) Fittings.Drum(m, C(0, y, FERRYMAST - .010 * y), C(0, 1, 0), .022, .0245 - .006 * y / 1.7, .0240 - .006 * y / 1.7, IRON, 10);
            var bow = Up(FERRY.Skin(1, 1, 0), -.006); Rope(m, C(0, 1.520, FERRYMAST - .026), bow); foreach (int s in new[] { -1, 1 }) foreach (double t in new[] { .60, .68 }) Rope(m, C(0, 1.500, FERRYMAST - .026), FERRY.Skin(t, 1, s));
            if (sails) Trinkets.Sheet(m, 9, 3, Pennantat, (u, v) => Dim(v < .5 ? SUNNY : SEAGREEN, .95 + .2 * Math.Cos(u * 6.2)));
            // the small sail before the mast
            double[] clew = JIBCLEW; if (sails) Trinkets.Sheet(m, 7, 12, Jibat, (u, v) => Dim(SAILCREAM, .92 + .08 * ((int)(v * 9 + .5) & 1)));
            Rope(m, clew, FERRY.Skin(.52, 1, 1));
            // the hook at the stern for the lantern (Core/Landfall)
            double lx = FERRYLAMP[0], ly = FERRYLAMP[1], lz = FERRYLAMP[2]; m.Stick(new[] { C(lx - .060, .190, lz + .006), C(lx - .060, ly - .060, lz), C(lx - .048, ly + .010, lz), C(lx - .020, ly + .026, lz), C(lx, ly + .004, lz) }, new[] { .0085, .0070, .0058, .0052, .0046 }, IRON, t => 1.2, 7);
            // the rudder with its tiller
            Slab(m, C(-.012, -.040, -.790), C(.012, .215, -.690), OAK); m.Stick(new[] { C(0, .222, -.735), C(.030, .245, -.640), C(.080, .262, -.545) }, new[] { .0115, .0105, .0090 }, PALE, t => 1.1, 7);
            // a coil of rope, a small barrel, an anchor on the fore deck, two rope fenders on each side
            Coil(m, C(.110, .064, .560), .062, .0100, PALE); Fittings.Drum(m, C(-.110, .118, .575), C(0, 1, 0), .110, .055, .055, OAK, 14); foreach (double y in new[] { .080, .158 }) Fittings.Drum(m, C(-.110, y, .575), C(0, 1, 0), .012, .0575, .0575, IRON, 14);
            foreach (int s in new[] { -1, 1 }) foreach (double t in new[] { .26, .54 }) { var p = FERRY.Skin(t, 1, s); var a = C(p[0] + s * .012, p[1] + .004, p[2]); var b = C(p[0] + s * .026, p[1] - .060, p[2]); Rope(m, a, b); m.Stick(new[] { b, C(b[0], b[1] - .035, b[2]), C(b[0] - s * .004, b[1] - .075, b[2]) }, new[] { .0150, .0210, .0140 }, Dim(PALE, 1.15), x => .8 + .3 * x, 8); }
        }

        static readonly double[] JIBCLEW = { .060, .400, FERRYMAST + .060 };
        internal static double[] Pennantat(double u, double v) => C(.012 + .230 * u, 1.690 - .070 * v * (1 - .85 * u) - .030 * u, FERRYMAST - .030 + .022 * Math.Sin(u * 6.2) * u);
        internal static double[] Jibat(double u, double v) { double[] head = { 0, 1.440, FERRYMAST - .004 }, tack = { 0, .345, FERRY.Skin(1, 1, 0)[2] - .030 }, clew = JIBCLEW; double q = .060 * Math.Sin(Math.PI * u) * Math.Sin(Math.PI * Math.Pow(v, .8)), a = 1 - v, b = v * (1 - u), c = v * u; return C(head[0] * a + tack[0] * b + clew[0] * c + q, head[1] * a + tack[1] * b + clew[1] * c, head[2] * a + tack[2] * b + clew[2] * c); }

        // step U1256: the rope of its anchor: over the bow and down into the water
        internal static void Anchorrope(Sculpt m) { var bow = FERRY.Skin(1, 1, 0); var a = C(0, bow[1] + .004, bow[2] - .030); m.Stick(new[] { a, C(0, a[1] + .006, bow[2] + .012), C(0, a[1] - .070, bow[2] + .080), C(0, .090, bow[2] + .190), C(0, -.060, bow[2] + .330), C(0, -.160, bow[2] + .440) }, new[] { .0062, .0062, .0062, .0062, .0062, .0062 }, PALE, t => .80, 7); }
        internal static void Ferryman(Sculpt m) => Herds.Helmsman(m, C(0, 0, 0), 1);
        public static readonly double[] FERRYMANS = { 0, .078, -.445 };      // where he sits

        // the large sail on its boom, the mast at the origin: cut full, sewn of cloths, a broad band and a sun over it
        internal static void Ferrysail(Sculpt m)
        {
            const double LOW = SAILLOW, HIGH = SAILHIGH; double Chord(double v) => Ownboat.Chord(v); double[] At(double u, double v) => Sailat(u, v);
            // three cloths of one colour each; the sun is sewn on, on both sides
            double Up1(double y) => (y - LOW) / (HIGH - LOW); var edge = new[] { 0, Up1(.755), Up1(.850), 1 }; for (int k = 0; k < 3; k++) { double a = edge[k], b = edge[k + 1]; int band = k; Trinkets.Sheet(m, 12, k == 2 ? 16 : 3, (u, v) => At(u, a + (b - a) * v), (u, v) => Dim(band == 1 ? SEAGREEN : SAILCREAM, .90 + .10 * ((int)((a + (b - a) * v) * 9 + .5) & 1))); }
            const double SZ = .270, SY = 1.040; double[] Sewn(double r, double q, double side) { double y = SY + r * Math.Sin(q), v = Up1(y), u = (SZ + r * Math.Cos(q)) / Chord(v); var p = At(u, v); p[0] += side * .0045; return p; }
            foreach (int side in new[] { -1, 1 })
            {
                var n = C(side, 0, 0); int mid = m.Count; m.Corner(Sewn(0, 0, side), n, SUNNY, 1.08); const int N = 26; for (int k = 0; k <= N; k++) m.Corner(Sewn(.082, 2 * Math.PI * k / N, side), n, SUNNY, 1);
                for (int k = 0; k < N; k++) if (side > 0) m.Face(mid, mid + 1 + k, mid + 2 + k); else m.Face(mid, mid + 2 + k, mid + 1 + k);
                for (int k = 0; k < 10; k++) { double q = 2 * Math.PI * k / 10; int a = m.Count; m.Corner(Sewn(.100, q - .20, side), n, SUNNY, 1); m.Corner(Sewn(.100, q + .20, side), n, SUNNY, 1); m.Corner(Sewn(k % 2 == 0 ? .165 : .142, q, side), n, SUNNY, 1); if (side > 0) m.Face(a, a + 1, a + 2); else m.Face(a, a + 2, a + 1); }
            }
            Boom(m);
        }
        const double SAILLOW = FERRYBOOM + .025, SAILHIGH = 1.560; internal static double[] Sailat(double u, double v) => C(.085 * Math.Sin(Math.PI * Math.Pow(u, .75)) * (1 - .55 * v) * Math.Min(1, .25 + 3 * v), SAILLOW + (SAILHIGH - SAILLOW) * v + .040 * u * (1 - v), -.020 - u * Ownboat.Chord(v));
        internal static void Boom(Sculpt m)
        {
            const double LOW = SAILLOW, HIGH = SAILHIGH; m.Stick(new[] { C(0, FERRYBOOM, .012), C(0, FERRYBOOM - .008, -.420), C(0, FERRYBOOM, -.860) }, new[] { .0155, .0170, .0120 }, OAK, t => 1.1, 7); for (int k = 0; k < 6; k++) { double v = .04 + .16 * k; Fittings.Drum(m, C(0, LOW + (HIGH - LOW) * v, 0), C(0, 1, 0), .007, .0250 - .0080 * v, .0250 - .0080 * v, PALE, 9); }
        }
    }

    public static partial class Herds
    {
        static readonly double[] CASEHIDE = { .330, .140, .045 }, CASESTRAP = { .110, .050, .022 };
        static void Baghandle(Sculpt m, double half, double low, double r, double[] c) { var line = new double[7][]; for (int k = 0; k < 7; k++) { double a = Math.PI * k / 6; line[k] = C(-half * Math.Cos(a), low * (1 - Math.Sin(a)), 0); } m.Stick(line, Even(7, r), c, t => 1.05, 6); }

        internal static void Suitcase(Sculpt m)
        {
            Baghandle(m, .026, -.024, .0062, CASESTRAP); Beam(m, C(0, -.080, 0), C(.0880, .0560, .0290), CASEHIDE, 8801, 1, .22); Beam(m, C(0, -.064, 0), C(.0892, .0022, .0302), CASESTRAP, 8802, 1, .3);
            foreach (int s in new[] { -1, 1 })
            {
                Beam(m, C(s * .050, -.080, 0), C(.0075, .0578, .0308), CASESTRAP, 8803 + s, 1, .3); Beam(m, C(s * .050, -.056, .0312), C(.0092, .0080, .0022), Ornaments.BRASS, 8806 + s, 1, .3);
                foreach (int e in new[] { -1, 1 }) foreach (int f in new[] { -1, 1 }) Orb(m, C(s * .0800, -.080 + e * .0480, f * .0215), .0092, .0092, .0085, y => Lit(Ornaments.BRASS, .9 + .2 * y), 9, 6);
            }
            // where it has been: two labels
            Beam(m, C(-.012, -.096, .0296), C(.0190, .0120, .0010), CREAM, 8811, 1, .2); Orb(m, C(.018, -.088, .0296), .0135, .0135, .0016, y => C(.022, .290, .310), 14, 7);
        }
        internal static void Carpetbag(Sculpt m)
        {
            Baghandle(m, .030, -.030, .0065, CASESTRAP); m.Stick(new[] { C(-.066, -.034, 0), C(0, -.030, 0), C(.066, -.034, 0) }, new[] { .0070, .0076, .0070 }, Ornaments.BRASS, t => 1.05, 7);
            double[] rose = { .560, .110, .075 }, leaf = { .030, .250, .240 }, straw = { .860, .640, .260 };
            Turn(m, new[,] { { 0, -.150 }, { .050, -.150 }, { .072, -.142 }, { .079, -.124 }, { .079, -.124 }, { .080, -.114 }, { .080, -.114 }, { .078, -.092 }, { .078, -.092 }, { .076, -.082 }, { .076, -.082 }, { .066, -.050 }, { .056, -.030 }, { .056, -.030 }, { 0, -.027 } }, 28, (k, w) => { return k == 4 || k == 5 || k == 8 || k == 9 ? straw : k == 6 || k == 7 ? leaf : rose; }, null, .52);
        }
    }
}
