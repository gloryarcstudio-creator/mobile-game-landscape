// Step U795: the five birds that wheel over the village (Core/SkyBirds). On the page each is a thin box with two boards, one mesh that grows narrow and wide again for the beat of its wings; from
// afar that is enough, but when the camera is low they pass right in front of it. Here they are rooks: a body with a beak, eyes and a tail that opens, and wings of two parts (the arm, and the hand
// with its fingers spread) that beat one after the other. They beat for a while and glide for a while, lean into their circle, keep away from the camera and go to roost in the evening.
// The model looks along +z, its left wing lies along +x; lengths as in the page's model (.52 from tip to tip).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Corvids
    {
        public static readonly double[] SHOULDER = { .013, .009, .034 }, WRIST = { .112, .002, .016 };      // where the arm begins on the body and the hand on the arm (the left one's)
        public const double AWAY = 4.2, LOW = 4.4, OVER = 1.4, NEAR = 1.0, CLEAR = 1.9;      // how far under the camera they stay, how low they may fly for it, how far over it they go otherwise; nearer than this one is not drawn, from here on it is whole
        static readonly double[] BLACK = { .022, .024, .038 }, SHEEN = { .040, .046, .092 }, QUILL = { .017, .018, .026 }, EDGE = { .034, .037, .058 }, BEAK = { .20, .19, .18 }, NIB = { .055, .053, .055 };
        static double[] C(params double[] c) => c;

        public static void Body(List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            var m = new Sculpt(pos, nor, col, tri); const int N = 12;
            // along the body from the tail to the forehead: where, how high its middle, half its width, half its height
            double[][] at = { C(-.092, .004, .009, .005), C(-.074, .003, .0165, .010), C(-.044, .000, .0255, .0195), C(-.008, -.002, .0310, .0265), C(.026, -.001, .0300, .0265), C(.054, .003, .0235, .0215), C(.074, .007, .0190, .0180), C(.092, .010, .0195, .0185), C(.108, .010, .0165, .0155), C(.119, .008, .0095, .0090) };
            int from = m.Count, begin = m.Tri.Count; for (int k = 0; k < at.Length; k++) for (int i = 0; i < N; i++)
            {
                double w = 2 * Math.PI * i / N, x = Math.Cos(w), y = Math.Sin(w); var c = Mixed(BLACK, SHEEN, Math.Max(0, y) * (k > 1 && k < 8 ? .75 : .35));
                m.Corner(C(x * at[k][2], at[k][1] + y * at[k][3], at[k][0]), C(x, y, 0), c, y < -.4 ? .82 : 1);
            }
            for (int k = 0; k + 1 < at.Length; k++) for (int i = 0; i < N; i++) { int a = from + k * N + i, b = from + k * N + (i + 1) % N; m.Face(a, b, a + N); m.Face(b, b + N, a + N); }
            m.Light(from, begin);
            foreach (int e in new[] { 0, at.Length - 1 }) { int mid = m.Corner(C(0, at[e][1], at[e][0] + (e == 0 ? -.004 : .004)), C(0, 0, e == 0 ? -1 : 1), BLACK); for (int i = 0; i < N; i++) m.Face(mid, from + e * N + i, from + e * N + (i + 1) % N); }
            m.Stick(new List<double[]> { C(0, .0075, .112), C(0, .0065, .132), C(0, .0020, .153) }, new List<double> { .0078, .0052, .0008 }, BEAK, k => k > .4 ? .45 : 1, 7);
            foreach (int s in new[] { 1, -1 }) { Fowl.Ball(m, C(s * .0158, .0145, .101), C(.0030, .0034, .0034), C(.010, .009, .010), 7, 5); Fowl.Ball(m, C(s * .0180, .0163, .1022), C(.0009, .0009, .0009), C(.95, .95, .95), 5, 3); }
            for (int k = 0; k < 9; k++)   // the tail: a wedge that is a little open, the middle feathers uppermost
            {
                int i = (k + 1) / 2 * ((k & 1) == 0 ? -1 : 1); double u = i / 4.0, a = u * .46, l = .098 * (1 - .13 * Math.Abs(u)), sn = Math.Sin(a), cs = Math.Cos(a), y = .006 - .0011 * Math.Abs(i);
                Fowl.Feather(m, Fowl.Bow(C(u * .010, y, -.070), C(u * .012 + sn * l * .5, y + .002, -.070 - cs * l * .5), C(u * .012 + sn * l, y - .002, -.070 - cs * l), 4), C(cs, 0, sn), .0125, i == 0 ? BLACK : QUILL, EDGE, .5, 1.4);
            }
        }

        // the wing's inner part from the shoulder (0, 0, 0) to the wrist: a full front edge, over it two rows of small feathers, behind it the long ones. side 1: the left one
        public static void Arm(int side, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            int start = pos.Count, first = tri.Count; var m = new Sculpt(pos, nor, col, tri);
            for (int k = 0; k < 9; k++)
            {
                double u = k / 8.0, x = .004 + .112 * u, back = -.092 + .010 * u - .008 * Math.Sin(Math.PI * u), lean = -.016 + .030 * u, y = -.0010 * k;
                Fowl.Feather(m, Fowl.Bow(C(x, y + .001, -.004), C(x + lean * .5, y + .005, -.050), C(x + lean, y - .003, back), 4), C(1, 0, .12), .0118, QUILL, EDGE, .8, 1.3);
            }
            Plate(m, C(-.006, .002, 0), WRIST, .021, .026, .052, .040, .0088, .0066);
            Turn(pos, nor, tri, start, first, side);
        }

        // the outer part from the wrist (0, 0, 0): the front edge and eight long feathers, the outer six of them apart like fingers
        public static void Hand(int side, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            int start = pos.Count, first = tri.Count; var m = new Sculpt(pos, nor, col, tri);
            double[] turn = { 78, 66, 55, 45, 36, 27.5, 19.5, 12 }, far = { .080, .087, .098, .113, .126, .133, .131, .118 };
            for (int k = 0; k < 8; k++)
            {
                double a = turn[k] * Math.PI / 180, dx = Math.Cos(a), dz = -Math.Sin(a), l = far[k], rise = k < 2 ? .002 : .004 + .0012 * k, y = -.0010 * k; var foot = C(.002 + .0045 * k, y, -.012 + .0028 * k);
                Fowl.Feather(m, Fowl.Bow(foot, C(foot[0] + dx * l * .55, y + .002, foot[2] + dz * l * .55), C(foot[0] + dx * l + .004 * dz, y + rise, foot[2] + dz * l - .006), 5), C(-dz, 0, dx), k < 2 ? .0125 : .0098, QUILL, k < 2 ? EDGE : BLACK, .55, 1.6);
            }
            Plate(m, C(-.004, 0, 0), C(.058, .001, -.010), .010, .003, .034, .012, .0066, .0024);
            Turn(pos, nor, tri, start, first, side);
        }

        // the section of a wing's front, from the back edge over the top to the front and back below: how far back, how high, how blue, how far the small feathers' ends stand out of the edge
        static readonly double[][] RIM = { C(1, .02, .25, 1), C(.74, .40, .45, 0), C(.475, .58, .40, .6), C(.46, .78, .80, .6), C(.20, 1, .90, 0), C(.05, .62, .70, 0), C(0, 0, .40, 0), C(.25, -.34, 0, 0), C(1, -.03, 0, 1) };

        // the front of a wing from a to b: so far before the line between them and behind it at both ends, so thick; its small feathers end in two rows
        static void Plate(Sculpt m, double[] a, double[] b, double foreA, double foreB, double backA, double backB, double thickA, double thickB)
        {
            const int ALONG = 14; int from = m.Count, begin = m.Tri.Count, w = RIM.Length;
            for (int i = 0; i <= ALONG; i++)
            {
                double u = i / (double)ALONG, fore = foreA + (foreB - foreA) * u, back = backA + (backB - backA) * u, thick = thickA + (thickB - thickA) * u, comb = .10 * Math.Abs(Math.Sin(u * Math.PI * 5));
                foreach (var r in RIM) m.Corner(C(a[0] + (b[0] - a[0]) * u, a[1] + (b[1] - a[1]) * u + thick * r[1], a[2] + (b[2] - a[2]) * u + fore - (fore + back) * r[0] * (1 + comb * r[3])), C(0, r[1] >= 0 ? 1 : -1, r[0] < .1 ? 1 : 0), Mixed(BLACK, SHEEN, r[2]));
            }
            for (int i = 0; i < ALONG; i++) for (int j = 0; j + 1 < w; j++) { int p = from + i * w + j; m.Face(p, p + 1, p + w); m.Face(p + 1, p + w + 1, p + w); } m.Light(from, begin);
        }
        static void Turn(List<double> pos, List<double> nor, List<int> tri, int start, int first, int side)
        {
            if (side > 0) return; for (int k = start; k < pos.Count; k += 3) { pos[k] = -pos[k]; nor[k] = -nor[k]; } for (int t = first; t + 2 < tri.Count; t += 3) (tri[t + 1], tri[t + 2]) = (tri[t + 2], tri[t + 1]);
        }

        // how the bird k holds its wings at t: the arm, the hand (up is more than 0), how far the beat lifts its body. It beats for a while, then glides on wings held a little up
        public static void Beat(double t, int k, out double arm, out double hand, out double lift)
        {
            double e = Smooth((Math.Sin(t * .62 + k * 2.3) + .35) / .7), p = t * 11.5 + k * 1.7; arm = .13 + e * .58 * Math.Sin(p) + (1 - e) * .035 * Math.Sin(t * 2.1 + k); hand = -.10 + e * (.42 * Math.Sin(p - 1.15) + .02) + (1 - e) * .16; lift = -e * .014 * Math.Sin(p - .3);
        }
        // the turn about y along the way of the bird k (its place is SkyBirds.Update's)
        public static double Way(double t, int k)
        {
            const double H = .02; var a = Place(t - H, k); var b = Place(t + H, k); return Math.Atan2(b[0] - a[0], b[1] - a[1]);
        }
        static double[] Place(double t, int k) { double a = t * .33 + k * .42, r = 6.5 + k * .45; return C(13 + Math.Sin(t * .021) * 9 + Math.Cos(a) * r, 12 + Math.Cos(t * .017) * 4 + Math.Sin(a) * r * .7); }
        // how high they should fly when the page has them at y and the camera is at eye: as on the page, lower, or over the camera where it does not see them
        public static double Level(double y, double eye) => eye - y >= AWAY ? y : eye - AWAY >= LOW ? eye - AWAY : Math.Max(y, eye + OVER);
        // how large a bird is drawn that is so far from the camera
        public static double Shown(double far) => Smooth((far - NEAR) / (CLEAR - NEAR));
        static double Smooth(double u) { u = Math.Max(0, Math.Min(1, u)); return u * u * (3 - 2 * u); }
        static double[] Mixed(double[] a, double[] b, double k) => C(a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k);
    }
}
