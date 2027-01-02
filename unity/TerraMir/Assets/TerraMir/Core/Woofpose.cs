// Step U1276: how a dog holds itself (Core/Woofware): a few numbers for the trunk, the neck, the head, where each paw stands and the tail; from them come the matrices of its bones. A leg finds its own knee. Two ways to hold itself can be mixed.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Woofpose
    {
        // the pelvis (across, up, along), the trunk raised in front, the chest raised more than the pelvis, turned aside, leant over; the neck raised and turned; the head turned, raised, leant over; then each paw: out to its side, up, along, how far the wrist or hock lies back, the toes down
        public const int X = 0, Y = 1, Z = 2, RISE = 3, BEND = 4, ASIDE = 5, ROLL = 6, NECK = 7, NECKTURN = 8, TURN = 9, NOD = 10, TILT = 11, PAWS = 12, EACH = 5, TAIL = 32, CURL = 33, WAG = 34, MOUTH = 35, EARS = 36, N = 37;
        public readonly double[] V = new double[N]; public double this[int k] { get => V[k]; set => V[k] = value; }
        public Woofpose Copy() { var p = new Woofpose(); Array.Copy(V, p.V, N); return p; }
        public void Toward(Woofpose to, double k) { for (int q = 0; q < N; q++) V[q] += (to.V[q] - V[q]) * k; }
        public void Paw(int leg, double x, double y, double z, double back, double down = 0) { int o = PAWS + leg * EACH; V[o] = x; V[o + 1] = y; V[o + 2] = z; V[o + 3] = back; V[o + 4] = down; }
        static Woofpose Held(double y, double z, double rise, double bend, double neck, double nod, double tail, double curl) { var p = new Woofpose(); p[Y] = y; p[Z] = z; p[RISE] = rise; p[BEND] = bend; p[NECK] = neck; p[NOD] = nod; p[TAIL] = tail; p[CURL] = curl; return p; }
        static Woofpose Legs(Woofpose p, double fx, double fz, double fb, double hx, double hz, double hb) { for (int k = 0; k < 2; k++) { p.Paw(k, fx, .0150, fz, fb); p.Paw(k + 2, hx, .0150, hz, hb); } return p; }

        public static Woofpose Stand() => Legs(Held(.1700, -.0700, 0, 0, 1.05, 0, .55, .9), .0360, .0800, .464, .0370, -.0840, .372);
        public static Woofpose Sit() => Legs(Held(.0600, -.0500, .90, -.28, 1.25, 0, .18, .5), .0330, .0640, .30, .0520, .0100, 1.45);
        public static Woofpose Lie() => Legs(Held(.0520, -.0700, .05, .05, 1.10, 0, .10, .3), .0380, .1620, 1.50, .0640, -.0300, 1.50);
        public static Woofpose Bow() => Legs(Held(.1620, -.0850, -.56, .10, 1.25, .10, .95, 1.0), .0440, .1280, 1.35, .0420, -.1000, .372);
        public static Woofpose Give(int leg) { var p = Sit(); p.Paw(leg, .0380, .1180, .1480, 1.15, -.45); p[X] = leg == 0 ? -.006 : .006; p[TILT] = leg == 0 ? .12 : -.12; return p; }      // one paw in the hand
        public static Woofpose Beg() { var p = Legs(Held(.0580, -.0200, 1.36, -.10, 1.50, 0, .12, .4), .0330, .0900, .62, .0560, .0340, 1.45); for (int k = 0; k < 2; k++) p.Paw(k, .0300, .1680, .0880, .70, .95); return p; }
        public static Woofpose Nose() => Legs(Held(.1640, -.0720, -.34, .04, -.55, -.55, .75, .8), .0400, .0900, .50, .0380, -.0860, .372);      // its nose at the ground
        public static Woofpose Leap() { var p = Held(.1700, -.0700, .22, .12, .95, .18, .75, .4); for (int k = 0; k < 2; k++) { p.Paw(k, .0330, .1050, .1480, .95, .5); p.Paw(k + 2, .0360, .0700, -.1750, -.60, .9); } return p; }
        public static Woofpose Back() { var p = Held(.0520, -.0700, .05, .02, .90, .35, .25, .5); for (int k = 0; k < 2; k++) { p.Paw(k, .0340, .0200, .1020, -.30, .9); p.Paw(k + 2, .0480, .0180, -.0560, .9, .5); } return p; }      // rolled over: its paws drawn in; the whole dog is turned by who draws it

        // a step of the trot (two legs crosswise together) or a bound of the gallop; w: how far on, 0..1 is once round; much: 0 it stands
        public static Woofpose Trot(double w, double much = 1)
        {
            var p = Stand(); double a = 2 * Math.PI * w; p[Y] += .0045 * Math.Cos(2 * a) * much; p[RISE] = .02 * Math.Sin(2 * a) * much; p[ROLL] = .025 * Math.Sin(a) * much; p[ASIDE] = .05 * Math.Sin(a) * much; for (int leg = 0; leg < 4; leg++) { double b = a + (leg is 0 or 3 ? 0 : Math.PI), swing = Math.Cos(b), lift = Math.Max(0, Math.Sin(b)); Step(p, leg, swing * .046 * much, lift * .030 * much, lift * .9 * much - swing * .30 * much); } return p;
        }
        public static Woofpose Gallop(double w)
        {
            var p = Stand(); double a = 2 * Math.PI * w, open = Math.Cos(a); p[Y] = .1660 + .0140 * Math.Sin(a + .6); p[RISE] = .15 * Math.Sin(a - .3); p[BEND] = -.20 * open + .04; p[NECK] = .80 - .12 * open; p[NOD] = -.02; p[TAIL] = .62; p[CURL] = .2 + .3 * Math.Sin(a); for (int leg = 0; leg < 4; leg++) { bool fore = leg < 2; double b = a + (leg % 2 == 0 ? .28 : -.28) + (fore ? .25 : Math.PI - .30), swing = Math.Cos(b), lift = Math.Max(0, Math.Sin(b)); Step(p, leg, swing * .082 + (fore ? .012 : 0), lift * .046, lift * 1.1 - swing * .45); } return p;
        }
        static void Step(Woofpose p, int leg, double along, double up, double back) { int o = PAWS + leg * EACH; p[o + 1] += up; p[o + 2] += along; p[o + 3] += back * .55; p[o + 4] += Math.Max(0, back) * .8; }
    }

    // the bones of a dog that holds itself so: where each has gone from where it is as the dog stands (Herds.WOOFBONES of them), the head and the tail. Everything in the dog's own frame: it stands on y 0 and looks along +z
    public sealed class Woofbones
    {
        public readonly double[][] At = new double[Herds.WOOFBONES][]; public readonly double[] Head = new double[16], Jaw = new double[16]; public readonly double[][] Ear = { new double[16], new double[16] }, Tail = new double[Herds.TAILS][];
        readonly double[] m1 = new double[16], m2 = new double[16]; static readonly double[][] REST = Rest();
        public Woofbones() { for (int k = 0; k < At.Length; k++) At[k] = new double[16]; for (int k = 0; k < Tail.Length; k++) Tail[k] = new double[3]; }
        static double[] V3(double x, double y, double z) => new[] { x, y, z };
        public static double[] Of(double[] m, double x, double y, double z) => V3(m[0] * x + m[4] * y + m[8] * z + m[12], m[1] * x + m[5] * y + m[9] * z + m[13], m[2] * x + m[6] * y + m[10] * z + m[14]);
        // a frame at p: y up the bone from q to p, x as near as may be to side
        static void Framed(double[] p, double[] q, double[] side, double[] r) { double[] y = Sculpt.Unit(Sculpt.Less(p, q)); double into = Rounding.Dot(side, y); double[] x = Sculpt.Unit(V3(side[0] - y[0] * into, side[1] - y[1] * into, side[2] - y[2] * into)), z = Rounding.Cross(x, y); for (int k = 0; k < 3; k++) { r[k] = x[k]; r[4 + k] = y[k]; r[8 + k] = z[k]; r[12 + k] = p[k]; } r[3] = r[7] = r[11] = 0; r[15] = 1; }
        static void Undone(double[] m, double[] r) { for (int a = 0; a < 3; a++) { for (int b = 0; b < 3; b++) r[a * 4 + b] = m[b * 4 + a]; r[12 + a] = -(m[a * 4] * m[12] + m[a * 4 + 1] * m[13] + m[a * 4 + 2] * m[14]); } r[3] = r[7] = r[11] = 0; r[15] = 1; }
        static double[] Joint(int leg, int k) { var j = (leg < 2 ? Herds.WOOFFORE : Herds.WOOFHIND)[k]; return V3(leg % 2 == 0 ? j[0] : -j[0], j[1], j[2]); }
        static double[][] Rest() { var all = new double[12][]; var f = new double[16]; for (int leg = 0; leg < 4; leg++) for (int k = 0; k < 3; k++) { Framed(Joint(leg, k), Joint(leg, k + 1), V3(1, 0, 0), f); Undone(f, all[leg * 3 + k] = new double[16]); } return all; }
        static double Far(double[] a, double[] b) { var d = Sculpt.Less(a, b); return Math.Sqrt(Rounding.Dot(d, d)); }

        // wag: where the tail is just now, −1..1; flap: how far the ears swing out
        public void Set(Woofpose p, double wag = 0, double flap = 0)
        {
            double[] hip = Herds.WOOFHIP, chest = Herds.WOOFCHEST, nape = Herds.WOOFNAPE, poll = Herds.WOOFPOLL, rump = Herds.WOOFRUMP; double rise = p[Woofpose.RISE], bend = p[Woofpose.BEND], aside = p[Woofpose.ASIDE], roll = p[Woofpose.ROLL]; double len = chest[2] - hip[2];
            M4.Into(At[0], M4.T(p[Woofpose.X], p[Woofpose.Y], p[Woofpose.Z]), M4.RY(-aside), M4.RX(-(rise - bend)), M4.RZ(roll), M4.T(-hip[0], -hip[1], -hip[2])); M4.Into(At[1], M4.T(p[Woofpose.X], p[Woofpose.Y] + .0020 + len * Math.Sin(rise), p[Woofpose.Z] + len * Math.Cos(rise)), M4.RY(aside), M4.RX(-(rise + bend)), M4.RZ(roll), M4.T(-chest[0], -chest[1], -chest[2]));
            var n = Of(At[1], nape[0], nape[1], nape[2]); M4.Into(At[2], M4.T(n[0], n[1], n[2]), M4.RY(p[Woofpose.NECKTURN] + aside), M4.RX(-(p[Woofpose.NECK] - Math.Atan2(poll[1] - nape[1], poll[2] - nape[2]))), M4.T(-nape[0], -nape[1], -nape[2])); var h = Of(At[2], poll[0], poll[1], poll[2]); M4.Into(Head, M4.T(h[0], h[1], h[2]), M4.RY(p[Woofpose.TURN]), M4.RX(-p[Woofpose.NOD]), M4.RZ(p[Woofpose.TILT]));
            M4.Into(Jaw, Head, M4.T(Herds.WOOFJAW[0], Herds.WOOFJAW[1], Herds.WOOFJAW[2]), M4.RX(.50 * p[Woofpose.MOUTH])); for (int k = 0; k < 2; k++) { int s = k == 0 ? 1 : -1; double[] e = Herds.WOOFEAR; double back = p[Woofpose.EARS]; M4.Into(Ear[k], Head, M4.T(e[0] * s, e[1], e[2]), M4.RY(s * .45 * back), M4.RZ(s * (.10 + flap - .12 * back)), M4.RX(.10 - .35 * back)); }
            for (int leg = 0; leg < 4; leg++) Leg(p, leg); var from = Of(At[0], rump[0], rump[1], rump[2]); double lift = p[Woofpose.TAIL], a = -1.05 + 2.25 * lift + (rise - bend) * -.6, step = .1180 / (Herds.TAILS - 1), x = from[0], y = from[1], z = from[2]; for (int k = 0; k < Herds.TAILS; k++) { Tail[k][0] = x; Tail[k][1] = Math.Max(.0110, y); Tail[k][2] = z; double t = k / (Herds.TAILS - 1.0), up = a + p[Woofpose.CURL] * 1.9 * t, side = -aside + wag * p[Woofpose.WAG] * (.35 + .65 * t), c = Math.Cos(up); x += step * c * Math.Sin(side); z -= step * c * Math.Cos(side); y += step * Math.Sin(up); }
        }
        void Leg(Woofpose p, int leg)
        {
            int o = Woofpose.PAWS + leg * Woofpose.EACH, s = leg % 2 == 0 ? 1 : -1, first = 3 + leg * 4; bool fore = leg < 2; var body = At[fore ? 1 : 0]; double[] j0 = Joint(leg, 0), j1 = Joint(leg, 1), j2 = Joint(leg, 2), j3 = Joint(leg, 3), top = Of(body, j0[0], j0[1], j0[2]), paw = V3(p[o] * s + p[Woofpose.X] * (p[o + 1] > .03 ? 1 : 0), p[o + 1], p[o + 2]); double a = Far(j0, j1), b = Far(j1, j2), c = Far(j2, j3), back = p[o + 3];
            double[] wrist = V3(paw[0], paw[1] + c * Math.Cos(back), paw[2] - c * Math.Sin(back)), d = Sculpt.Less(wrist, top); double l = Math.Sqrt(Rounding.Dot(d, d)), most = (a + b) * .995, least = Math.Abs(a - b) + .004; if (l > most || l < least) { double k = (l > most ? most : least) / Math.Max(1e-6, l); for (int q = 0; q < 3; q++) { double g = d[q] * (k - 1); wrist[q] += g; paw[q] += g; d[q] *= k; } l = l > most ? most : least; if (paw[1] < .0140) { wrist[1] += .0140 - paw[1]; paw[1] = .0140; } } for (int q = 0; q < 3; q++) d[q] /= l;
            double[] to = fore ? V3(.55 * s, 0, -1) : V3(.45 * s, .15, 1), pole = V3(body[0] * to[0] + body[4] * to[1] + body[8] * to[2], body[1] * to[0] + body[5] * to[1] + body[9] * to[2], body[2] * to[0] + body[6] * to[1] + body[10] * to[2]); double into = Rounding.Dot(pole, d); pole = Sculpt.Unit(V3(pole[0] - d[0] * into, pole[1] - d[1] * into, pole[2] - d[2] * into)); double co = Math.Max(-1, Math.Min(1, (a * a + l * l - b * b) / (2 * a * l))), si = Math.Sqrt(1 - co * co);
            var knee = V3(top[0] + a * (d[0] * co + pole[0] * si), top[1] + a * (d[1] * co + pole[1] * si), top[2] + a * (d[2] * co + pole[2] * si)); var side = V3(body[0], body[1], body[2]); double[][] j = { top, knee, wrist, paw }; for (int k = 0; k < 3; k++) { Framed(j[k], j[k + 1], k == 0 ? side : V3(1, 0, 0), m1); M4.Into(At[first + k], m1, REST[leg * 3 + k]); } M4.Into(At[first + 3], M4.T(paw[0], paw[1], paw[2]), M4.RX(p[o + 4]), M4.T(-j3[0], -j3[1], -j3[2]));
        }
    }
}
