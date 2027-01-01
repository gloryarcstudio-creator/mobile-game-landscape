// Step U1250: what they play with in the yard for rings (Core/Ringlife): the rings of the one on the left and of the one on the right, a cream strand of rope wound with a teal or a red one; the stump the left one's rings lie on; the small
// scene for «Занятия» and «Что нового».
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static void Quoitring(Sculpt m, int whose)
        {
            const int N = 8; double t = Quoit.THICK, r = Quoit.R; var row = new double[N + 1, 2]; for (int k = 0; k <= N; k++) { double a = Math.PI - 2 * Math.PI * k / N; row[k, 0] = r + t * Math.Cos(a); row[k, 1] = -t * Math.Sin(a); } double[] cream = C(.86, .76, .56), c = whose == 0 ? C(.030, .380, .380) : C(.700, .095, .050);
            Turn(m, row, 30, (k, w) => { double q = (w * 10 / (2 * Math.PI) + k / (double)N) % 1; if (q < 0) q += 1; return q < .34 ? cream : Lit(c, q is > .45 and < .88 ? 1.10 : .72); });
        }
        // as high as the other one's rings lie: its foot is at 0
        static void Quoitstump(Sculpt m)
        {
            double[] bark = C(.230, .130, .060), wood = C(.700, .470, .220), ring = C(.520, .310, .130); Turn(m, new[,] { { 0, -.004 }, { .108, -.004 }, { .104, .012 }, { .096, .034 }, { .094, .066 }, { .097, .084 }, { .093, .090 }, { .090, .0915 }, { .068, .0922 }, { .066, .0922 }, { .042, .0925 }, { .040, .0925 }, { .012, .0928 }, { 0, .0928 } }, 26, (k, w) => k < 6 ? Lit(bark, .80 + .35 * Math.Abs(Math.Sin(w * 6.5 + k * .4)) + (k == 5 ? .25 : 0)) : k == 8 || k == 10 || k > 11 ? ring : Lit(wood, .96 + .08 * Math.Sin(w * 3)), (k, w) => k < 7 && k > 0 ? 1 + .022 * Math.Sin(w * 6.5) + .015 * Math.Sin(w * 11 + 1) : 1);
        }
        static void Quoitpost(Sculpt m, double high)
        {
            Turn(m, new[,] { { 0, 0 }, { .0240, 0 }, { .0230, high * .3 }, { .0210, high - .090 }, { .0180, high - .065 }, { .0130, high - .058 }, { .0130, high - .050 }, { .0240, high - .038 }, { .0290, high - .018 }, { .0240, high + .002 }, { .0100, high + .013 }, { 0, high + .015 } }, 16, (k, w) => k is > 3 and < 7 ? Sailcream() : C(.660, .100, .050)); foreach (double y in new[] { .050, .120 }) Turn(m, new[,] { { .0228, y }, { .0246, y + .002 }, { .0242, y + .024 }, { .0222, y + .026 } }, 16, (k, w) => Sailcream());
        }
        // a post on its stand with two rings on it, one that flies to it
        static void Toyrings(Sculpt m)
        {
            Toylawn(m, 12); double[] sand = C(.760, .560, .270); Turn(m, new[,] { { .360, .002 }, { .352, .016 }, { .320, .021 }, { .160, .020 }, { 0, .020 } }, 30, (k, w) => Lit(sand, .90 + .10 * Math.Sin(w * 7 + k * 2) + (k == 0 ? -.15 : 0)), (k, w) => k < 3 ? 1 + .030 * Math.Sin(w * 4) + .020 * Math.Sin(w * 9) : 1); const double S = 1.55;
            Ornaments.Put(m, q => { Ringfoot(q, 0, 0); Posed(q, C(0, .196, 0), C(0, 1, 0), C(0, 0, 1), p => Quoitpost(p, .310)); Posed(q, C(.012, .209, .006), C(.03, 1, .02), C(0, 0, 1), p => Quoitring(p, 0)); Posed(q, C(-.016, .236, .010), C(-.10, 1, .08), C(.3, 0, 1), p => Quoitring(p, 1)); }, C(-.060, .020 - .070 * S, -.040), S, 0);
            Posed(m, C(.235, .640, .120), C(-.42, 1, .20), C(0, 0, 1), q => Ornaments.Put(q, p => Quoitring(p, 1), C(0, 0, 0), S, .3)); Posed(m, C(.215, .0400, .190), C(.02, 1, .03), C(0, 0, 1), q => Ornaments.Put(q, p => Quoitring(p, 0), C(0, 0, 0), S, 1)); foreach (double k in new[] { 0, 1, 2.0 }) m.Stick(new[] { C(.330 + .040 * k, .560 - .075 * k, .165 + .025 * k), C(.345 + .042 * k, .505 - .080 * k, .172 + .025 * k), C(.354 + .043 * k, .445 - .082 * k, .178 + .025 * k) }, new[] { .0030, .0060, .0020 }, Sailcream(), t => 1, 6);
        }
    }
}
