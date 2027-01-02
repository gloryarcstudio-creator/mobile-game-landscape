// Step U1269: stones that hide something (rules: Core/Geode, scene: Core/Geodelife): each is two halves that meet in the plane of its vein. A half lies here with its opened face toward +z and its rough back behind it; what grew or was buried
// inside stands on the face. Besides: the vein, the crack in pieces, the block it lies on, the chisel, the mallet, and the small scene for the page «Занятия».
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const double GDWIDE = .112, GDFLAT = -.078, GDFROM = -25, GDSTEP = 10; public const int GDPARTS = 15;      // how thick a half is; where the stone lies on the block; the crack: from this angle on (0 front, 90 top), so much for each piece
        // the stone in the plane of its vein: how far from its middle, at this angle
        public static double Gdrim(double a) { double c = Math.Cos(a), s = Math.Sin(a), r = 1 / Math.Sqrt(c * c / (.130 * .130) + s * s / (.110 * .110)) * (1 + .035 * Math.Sin(2 * a + .6) + .022 * Math.Sin(3 * a + 2) + .012 * Math.Sin(5 * a + 1)); return s < 0 && r * s < GDFLAT ? GDFLAT / s : r; }
        static double Gdhash(int x, int y, int z) => Sculpt.Dice(x * 73 + y * 179 + z * 283 + 4096, 12690);
        static double Gdnoise(double x, double y, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(y), k = (int)Math.Floor(z); double u = x - i, v = y - j, w = z - k; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v); w = w * w * (3 - 2 * w); double At(int a, int b, int c) => Gdhash(i + a, j + b, k + c); double L(double a, double b, double t) => a + (b - a) * t;
            return L(L(L(At(0, 0, 0), At(1, 0, 0), u), L(At(0, 1, 0), At(1, 1, 0), u), v), L(L(At(0, 0, 1), At(1, 0, 1), u), L(At(0, 1, 1), At(1, 1, 1), u), v), w);
        }
        static double Gdstep(double a, double b, double x) { x = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return x * x * (3 - 2 * x); }
        static double[] Gdmix(double[] a, double[] b, double k) { k = Math.Max(0, Math.Min(1, k)); return C(a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k); }
        static double[] Gdbands(double t, params int[] of) { t -= Math.Floor(t); t *= of.Length; int k = (int)t % of.Length; double f = t - Math.Floor(t); return Gdmix(Evening.Lin(of[k]), Evening.Lin(of[(k + 1) % of.Length]), Gdstep(.55, 1, f)); }

        // the outside of each: grey, brown, sandy, …
        static readonly int[] GDROCK = { 0x8d8a86, 0xa8937a, 0x9a9fa3, 0x7f8478, 0xb5a78f, 0xa79c88, 0x76797f, 0x9b8f84, 0xa07c62, 0x8f8480, 0xc0b296, 0x9aa09a };

        // s: 1 the half at +x of the closed stone, -1 the other one, which is its mirror
        static void Gdhalf(Sculpt m, int kind, int s, int rough = 1)      // rough: 3 a third as many faces each way, for one that is only seen from afar
        {
            double R(double a) => Gdrim(s > 0 ? a : Math.PI - a); double[] rock = Evening.Lin(GDROCK[kind]);
            double[] On(double a, double l)
            {
                double r = R(a), c = Math.Cos(l), d = Math.Sin(l), x = r * c * Math.Cos(a), y = r * c * Math.Sin(a), z = -GDWIDE * Math.Pow(d, .92); double q = Math.Min(1, d * 2.2), n = (Gdnoise(x * 26 + 9 * s, y * 26, z * 26) - .5) * .022 + (Gdnoise(x * 60, y * 60 + 7, z * 60 + s) - .5) * .008, k = 1 + n * q / .11; x *= k; y *= k; z *= k; if (y < GDFLAT) y = GDFLAT; return C(x, y, z);
            }
            int A = 56 / rough, L = 13 / rough; var at = new int[L + 1, A + 1]; for (int i = 0; i <= L; i++) for (int k = 0; k <= A; k++)
            {
                double a = 2 * Math.PI * k / A, l = Math.PI / 2 * Math.Pow(i / (double)L, .9), e = .01; var p = On(a, l); var pa = On(a + e, l); var pb = On(a - e, l); var la = On(a, Math.Min(Math.PI / 2, l + e)); var lb = On(a, Math.Max(0, l - e)); double ax = pa[0] - pb[0], ay = pa[1] - pb[1], az = pa[2] - pb[2], bx = la[0] - lb[0], by = la[1] - lb[1], bz = la[2] - lb[2]; double nx = by * az - bz * ay, ny = bz * ax - bx * az, nz = bx * ay - by * ax, n = Math.Sqrt(nx * nx + ny * ny + nz * nz);
                if (i == L || n < 1e-12) { nx = 0; ny = 0; nz = -1; n = 1; } if (nx * p[0] + ny * p[1] + nz * p[2] < 0) n = -n; double tone = .74 + .42 * Gdnoise(p[0] * 48 + 3, p[1] * 48, p[2] * 48) + .16 * (Gdnoise(p[0] * 150, p[1] * 150, p[2] * 150) - .5), warm = Gdnoise(p[0] * 17 + 31, p[1] * 17, p[2] * 17); var c = Gdmix(C(rock[0] * tone, rock[1] * tone, rock[2] * tone), C(rock[0] * tone * 1.12, rock[1] * tone * .98, rock[2] * tone * .80), warm); at[i, k] = m.Corner(p, C(nx / n, ny / n, nz / n), c);
            }
            for (int i = 0; i < L; i++) for (int k = 0; k < A; k++) { m.Face(at[i, k], at[i + 1, k], at[i + 1, k + 1]); if (i > 0 || true) m.Face(at[i, k], at[i + 1, k + 1], at[i, k + 1]); }
            Gdface(m, kind, s, R, rock, rough);
        }

        static void Gdface(Sculpt m, int kind, int s, Func<double, double> R, double[] rock, int rough)
        {
            bool banded = kind is 1 or 3 or 8 or 9; int A = rough > 1 ? banded ? 64 : 36 : banded ? 168 : 112, N = rough > 1 ? banded ? 18 : 9 : banded ? 52 : 36; double[] cut = C(rock[0] * 1.25, rock[1] * 1.22, rock[2] * 1.18); double High(double x, double y, double t) => kind is 0 or 2 or 11 ? -.046 * Gdstep(.60, .18, t) - .004 * Gdstep(.64, .58, t) : .0035 * (Gdnoise(x * 40, y * 40, kind) - .5) * Gdstep(1, .9, t);
            double[] At(double a, double t) { double r = R(a) * t, x = r * Math.Cos(a), y = r * Math.Sin(a); return C(x, y, High(x, y, t)); } var at = new int[N + 1, A]; for (int i = 0; i <= N; i++) for (int k = 0; k < A; k++)
            {
                double a = 2 * Math.PI * k / A, t = i / (double)N, e = .012; var p = At(a, t); double sx = s * p[0], dt = Math.Max(.02, t), hx = (At(a + e / dt, t)[2] - At(a - e / dt, t)[2]) / (2 * e / dt * R(a) * dt), hr = (At(a, Math.Min(1, t + e))[2] - At(a, Math.Max(0, t - e))[2]) / ((Math.Min(1, t + e) - Math.Max(0, t - e)) * R(a)), nx = -hr * Math.Cos(a) + hx * Math.Sin(a), ny = -hr * Math.Sin(a) - hx * Math.Cos(a), n = Math.Sqrt(nx * nx + ny * ny + 1);
                var c = Gdink(kind, sx, p[1], t, cut); at[i, k] = m.Corner(p, C(nx / n, ny / n, 1 / n), c);
            }
            for (int i = 0; i < N; i++) for (int k = 0; k < A; k++) { int q = (k + 1) % A; if (i > 0) m.Face(at[i, k], at[i + 1, q], at[i, q]); m.Face(at[i, k], at[i + 1, k], at[i + 1, q]); }
            Gdinside(m, kind, s, rough);
        }

        // the colour of the opened face: x to the right in the one half and to the left in the other, t: 0 the middle, 1 the rim
        static double[] Gdink(int kind, double x, double y, double t, double[] cut)
        {
            double wob = Gdnoise(x * 22 + 5, y * 22, kind * 3.1) - .5, fine = Gdnoise(x * 120, y * 120, kind) - .5; var crust = C(cut[0] * (.9 + .5 * fine), cut[1] * (.9 + .5 * fine), cut[2] * (.9 + .5 * fine)); double[] c; switch (kind)
            {
                case 0: case 2: case 11: { double b = t + .05 * wob; c = b > .60 ? kind == 0 ? Gdbands((b - .60) * 8, 0xf2ecf4, 0xbfa9d6, 0xe7dff0, 0x8f79b4) : kind == 2 ? Gdbands((b - .60) * 8, 0xf7f6f1, 0xc4c6c6, 0xe9e7df, 0xa9adb0) : Gdbands((b - .60) * 8, 0xf4f0e2, 0xc9d6de, 0xefe6cf, 0x9fb9cb) : Gdmix(Evening.Lin(kind == 0 ? 0x5b3a8c : kind == 2 ? 0xaebcc4 : 0x6f9cc4), Evening.Lin(kind == 0 ? 0x2e1a52 : kind == 2 ? 0x7f8f9a : 0x3f6a94), Gdstep(.5, .1, t)); break; }
                case 1: { double b = Math.Sqrt(x * x * 1.0 + y * y * 1.5) * 9.0 + .55 * wob + .12 * Math.Sin(x * 60) * Math.Sin(y * 50); c = b < .16 ? Gdmix(Evening.Lin(0xfbf3ea), Evening.Lin(0xd9b8a0), b / .16) : Gdbands(b * 1.55, 0xc4511f, 0xf0b070, 0xf7e6cc, 0xd98238, 0x8a2f14, 0xf3cfa0); break; }
                case 3: { double best = 1e9, second = 1e9; int own = 0; for (int k = 0; k < 7; k++) { double px = .19 * (Sculpt.Dice(k, 12691) - .5), py = .16 * (Sculpt.Dice(k, 12692) - .5), d = Math.Sqrt((x - px) * (x - px) + (y - py) * (y - py)) * (.8 + .5 * Sculpt.Dice(k, 12693)) + .006 * wob; if (d < best) { second = best; best = d; own = k; } else if (d < second) second = d; } c = Gdbands(best * 46 + own * .31, 0x0b4a36, 0x2f9a6a, 0x9fdcb0, 0x1f7a55, 0x0f5c42, 0x63bd8b); if (second - best < .0035) c = Gdmix(Evening.Lin(0x093a2b), c, (second - best) / .0035); break; }
                case 8: { double b = y / .10 + .22 * wob + .10 * Math.Sin(x * 31 + 1) + .05 * Math.Sin(x * 74); c = b > .36 ? Gdmix(Evening.Lin(0xf2d2a0), Evening.Lin(0xe7a777), Gdstep(.3, .9, b + .2 * fine)) : b > .10 ? Gdbands(b * 3.1, 0xc97b4b, 0xd99763, 0xb0603c) : b > -.22 ? Gdbands(b * 4.2, 0x7d3a2c, 0x9c5138, 0x6a2f2b, 0xb06a44) : Gdbands(b * 3.4, 0x4d5b4a, 0x6b7556, 0x3c4540); double sx1 = x - .034, sy1 = y - .062, sun = Math.Sqrt(sx1 * sx1 + sy1 * sy1); if (sun < .0165) c = Gdmix(Evening.Lin(0xfff0cf), c, Gdstep(.0135, .0165, sun)); break; }
                case 9: { double v = 1e9; for (int k = 0; k < 9; k++) { double w = Sculpt.Dice(k, 12694) * 6.28, o = .17 * (Sculpt.Dice(k, 12695) - .5), d = Math.Abs(x * Math.Cos(w) + y * Math.Sin(w) - o + .018 * (Gdnoise(x * 34 + k * 5, y * 34, 2) - .5)) / (.35 + 1.1 * Gdnoise(x * 28, y * 28, k * 4.3)); v = Math.Min(v, d); } c = Gdmix(Evening.Lin(0x261a1c), Gdmix(Evening.Lin(0xd9607f), Evening.Lin(0xf0a5b4), Gdnoise(x * 40, y * 40, 6)), Gdstep(.0012, .0042, v)); break; }
                default: { int hex = kind == 4 ? 0xcfc0a2 : kind == 5 ? 0xbfae8c : kind == 6 ? 0x5d6672 : kind == 7 ? 0xa9a394 : 0xe2d3ae; double k = .90 + .30 * wob + .16 * fine; var q = Evening.Lin(hex); c = C(q[0] * k, q[1] * k, q[2] * k); if (kind is 10 or 5) { double l = .5 + .5 * Math.Sin(y * 210 + 2 * wob); c = C(c[0] * (.93 + .07 * l), c[1] * (.93 + .07 * l), c[2] * (.92 + .08 * l)); } break; }
            }
            return Gdmix(c, crust, Gdstep(.90, .96, t + .03 * wob));
        }

        // a crystal of six sides with a point: it stands at o and grows along the way
        static void Gdcrystal(Sculpt m, double[] o, double[] way, double r, double high, double[] low, double[] top, double turn)
        {
            double n = Math.Sqrt(way[0] * way[0] + way[1] * way[1] + way[2] * way[2]); var w = C(way[0] / n, way[1] / n, way[2] / n); var side = Math.Abs(w[2]) < .9 ? C(-w[1], w[0], 0) : C(1, 0, 0); double sn = Math.Sqrt(side[0] * side[0] + side[1] * side[1] + side[2] * side[2]); side = C(side[0] / sn, side[1] / sn, side[2] / sn); double dot = side[0] * w[0] + side[1] * w[1] + side[2] * w[2]; side = C(side[0] - dot * w[0], side[1] - dot * w[1], side[2] - dot * w[2]); var b = C(w[1] * side[2] - w[2] * side[1], w[2] * side[0] - w[0] * side[2], w[0] * side[1] - w[1] * side[0]);
            double[] P(double a, double y, double q) { double c = Math.Cos(a) * q, s = Math.Sin(a) * q; return C(o[0] + side[0] * c + b[0] * s + w[0] * y, o[1] + side[1] * c + b[1] * s + w[1] * y, o[2] + side[2] * c + b[2] * s + w[2] * y); } double[] D(double a, double y) { double c = Math.Cos(a), s = Math.Sin(a); var d = C(side[0] * c + b[0] * s + w[0] * y, side[1] * c + b[1] * s + w[1] * y, side[2] * c + b[2] * s + w[2] * y); double l = Math.Sqrt(d[0] * d[0] + d[1] * d[1] + d[2] * d[2]); return C(d[0] / l, d[1] / l, d[2] / l); }
            double edge = high * .66; var mid = Gdmix(low, top, .55); for (int k = 0; k < 6; k++) { double a0 = turn + k * Math.PI / 3, a1 = a0 + Math.PI / 3, am = (a0 + a1) / 2, lit = .80 + .36 * Sculpt.Dice(k, (int)(high * 1e5) + 77); double[] T(double[] c, double f) => C(c[0] * lit * f, c[1] * lit * f, c[2] * lit * f); var nor = D(am, 0); int p0 = m.Corner(P(a0, -.004, r), nor, T(low, .85)), p1 = m.Corner(P(a1, -.004, r), nor, T(low, .85)), p2 = m.Corner(P(a1, edge, r), nor, T(mid, 1)), p3 = m.Corner(P(a0, edge, r), nor, T(mid, 1)); m.Face(p0, p1, p2); m.Face(p0, p2, p3); var tip = D(am, .62); int q0 = m.Corner(P(a0, edge, r), tip, T(top, 1.06)), q1 = m.Corner(P(a1, edge, r), tip, T(top, 1.06)), q2 = m.Corner(P(0, high, 0), tip, T(top, 1.22)); m.Face(q0, q1, q2); }
        }

        static void Gdinside(Sculpt m, int kind, int s, int rough)
        {
            double D(int k, int n) => Sculpt.Dice(k, 12700 + n + kind * 7); switch (kind)
            {
                case 0: case 2: case 11:
                {
                    var (low, top) = kind == 0 ? (0x9a7cc8, 0x7a3fc0) : kind == 2 ? (0xc9d6dc, 0xf6fdff) : (0xbcd6ea, 0x6fb0e0); double tall = kind == 2 ? 1.5 : kind == 0 ? 1.0 : .85, wide = kind == 2 ? .85 : 1; int ALL = rough > 1 ? 34 : 96; double broad = rough > 1 ? 1.6 : 1; for (int k = 0; k < ALL; k++)
                    {
                        double a = k * 2.399963, t = .56 * Math.Sqrt((k + .5) / ALL), r = Gdrim(s > 0 ? a : Math.PI - a) * t, x = r * Math.Cos(a), y = r * Math.Sin(a), z = -.046 * Gdstep(.60, .18, t) - .003; double inward = .9 * Gdstep(.15, .55, t), size = (.55 + .75 * D(k, 1)) * (1 - .25 * Gdstep(.3, .56, t)); var way = C(-Math.Cos(a) * inward + .5 * (D(k, 2) - .5), -Math.Sin(a) * inward + .5 * (D(k, 3) - .5), 1); var dark = Evening.Lin(low); var light = Gdmix(Evening.Lin(top), C(1, 1, 1), .22 * D(k, 4)); Gdcrystal(m, C(x, y, z), way, .0078 * size * wide * broad, (.026 + .018 * D(k, 5)) * size * tall, dark, light, D(k, 6) * 3);
                    }
                    break;
                }
                case 1: for (int k = 0; k < 16; k++) { double a = k * 2.399963, r = .013 * Math.Sqrt((k + .5) / 16); Gdcrystal(m, C(r * Math.Cos(a), r * Math.Sin(a) * .8, 0), C(-Math.Cos(a) * .3, -Math.Sin(a) * .3, 1), .0026, .0060, Evening.Lin(0xf1d9c6), Evening.Lin(0xfff6ec), D(k, 1) * 3); } break;
                case 4: Ammonite(m, C(s * .004, .004, -.002), .088, Evening.Lin(0x8a5a30), 72 / rough, rough > 1 ? 6 : 9); break;
                case 5: Gdfern(m, s, -.082, -.052, .078, .050, .022, 16, .0520, 1.25); Gdfern(m, s, -.005, -.066, .076, -.034, .010, 10, .0270, .85); break;
                case 6: for (int k = 0; k < 15; k++) { double a = k * 2.399963 + .4, r = .078 * Math.Sqrt((k + .3) / 15), e = k == 0 ? .0185 : .0070 + .0085 * D(k, 1), x = s * r * Math.Cos(a), y = r * Math.Sin(a) * .85; var up = C(.5 * (D(k, 2) - .5), .5 * (D(k, 3) - .5), 1); double w = D(k, 4) * 1.5; Posed(m, C(x, y, e * .35), up, C(Math.Cos(w), Math.Sin(w), 0), q => Beam(q, C(0, 0, 0), C(e, e, e), Evening.Lin(0xd9b455), 12710 + k, 1, .2)); } break;
                case 7:
                {
                    var brown = Evening.Lin(0x5a4634); var pale = Evening.Lin(0x7d6449); const int RIBS = 11; for (int k = 0; k < RIBS; k++) { double f = k / (RIBS - 1.0), y = .030 - .088 * f, w = .047 * (1 - .62 * f * f), h = .0125 * (1 - .5 * f); m.Stick(new[] { C(-w, y - .006, .000), C(-w * .62, y, h * .8), C(-w * .30, y + .001, h * .45), C(0, y + .002, h * 1.15), C(w * .30, y + .001, h * .45), C(w * .62, y, h * .8), C(w, y - .006, .000) }, new[] { .0022, .0046, .0044, .0050, .0044, .0046, .0022 }, k % 2 == 0 ? brown : pale, t => 1.05, 6); }
                    Orb(m, C(0, .042, .001), .052, .024, .0130, y => Gdmix(brown, pale, .5 + .4 * y), 26, 12); Orb(m, C(0, .044, .007), .019, .021, .0135, y => pale, 18, 10); foreach (int e in new[] { -1, 1 }) { Orb(m, C(e * .027, .044, .010), .0075, .0085, .0070, y => Evening.Lin(0x2f261e), 12, 8); m.Stick(new[] { C(e * .046, .034, .002), C(e * .053, .004, .002), C(e * .046, -.026, .001) }, new[] { .0036, .0030, .0008 }, brown, t => 1, 5); } Orb(m, C(0, -.064, .001), .017, .012, .0070, y => pale, 16, 8); break;
                }
                case 10:
                {
                    var bone = Evening.Lin(0x6d4526); double Y(double x) => .006 * Math.Sin(x * 26 + .5) + .002; double X(double x) => s * x; var spine = new double[15][]; var thick = new double[15]; for (int k = 0; k < 15; k++) { double x = -.040 + .104 * k / 14; spine[k] = C(X(x), Y(x), .0022); thick[k] = .0024 - .0009 * k / 14 + (k % 2) * .0006; } m.Stick(spine, thick, bone, t => 1, 6);
                    for (int k = 0; k < 15; k++) { double x = -.034 + .088 * k / 14, l = .034 * Math.Sin(Math.PI * (.18 + .74 * k / 14)) + .004; foreach (int e in new[] { -1, 1 }) { double q = l * (e > 0 ? .85 : 1); m.Stick(new[] { C(X(x), Y(x), .0020), C(X(x + q * .30), Y(x) + e * q * .55, .0026), C(X(x + q * .42), Y(x) + e * q, .0010) }, new[] { .0012, .0013, .0005 }, bone, t => 1.1, 5); } }
                    Orb(m, C(X(-.056), Y(-.05) + .001, .0005), .024, .0205, .0062, y => Gdmix(bone, Evening.Lin(0x9a6c40), .5 + .5 * y), 20, 10); Orb(m, C(X(-.063), Y(-.05) + .006, .0056), .0052, .0052, .0030, y => Evening.Lin(0x2b1a10), 12, 6); m.Stick(new[] { C(X(-.079), -.004, .0020), C(X(-.066), -.007, .0054), C(X(-.056), -.006, .0060) }, new[] { .0008, .0012, .0006 }, Evening.Lin(0x3a2414), t => 1, 5);
                    for (int k = 0; k < 9; k++) { double w = -.80 + 1.6 * k / 8, x = .064; m.Stick(new[] { C(X(x), Y(x), .0018), C(X(x + .030 * Math.Cos(w) * (1.05 + .25 * Math.Abs(w))), Y(x) + .038 * Math.Sin(w), .0010) }, new[] { .0016, .0006 }, bone, t => 1.1, 5); } for (int k = 0; k < 7; k++) { double x = -.012 + .007 * k; m.Stick(new[] { C(X(x), Y(x) + .024, .0015), C(X(x + .012), Y(x) + .024 + .016 * Math.Sin(Math.PI * (k + 1.5) / 9), .0008) }, new[] { .0010, .0005 }, bone, t => 1.1, 5); } break;
                }
            }
        }

        // a fern pressed flat: a stem from here to there that bows by so much, leaflets to both sides, the longest ones a third of the way up
        static void Gdfern(Sculpt m, int s, double x0, double y0, double x1, double y1, double bow, int pairs, double longest, double thick)
        {
            var ink = Evening.Lin(0x3b3622); var vein = Evening.Lin(0x5f5636); double lx = x1 - x0, ly = y1 - y0, l = Math.Sqrt(lx * lx + ly * ly), ux = lx / l, uy = ly / l; double[] On(double t, double z) { double b = bow * 4 * t * (1 - t) * (1 - .3 * t); return C(s * (x0 + lx * t - uy * b), y0 + ly * t + ux * b, z); } var way = new double[13][]; var wide = new double[13]; for (int k = 0; k < 13; k++) { double t = k / 12.0; way[k] = On(t, .0016); wide[k] = (.0026 - .0018 * t) * thick; } m.Stick(way, wide, vein, t => 1, 5);
            for (int k = 0; k < pairs; k++) { double t = .10 + .86 * k / (pairs - 1), high = longest * Math.Min(1, .45 + 2.6 * t) * Math.Pow(1 - t, .75) + .0035; var a = On(t, .0010); var b = On(Math.Min(1, t + .02), 0); double tx = b[0] - a[0], ty = b[1] - a[1], n = Math.Sqrt(tx * tx + ty * ty); tx /= n; ty /= n; foreach (int e in new[] { -1, 1 }) { double w = 1.08 - .25 * t; double[] P(double f) { double q = w - .34 * f, c = Math.Cos(q), d = Math.Sin(q) * e; return C(a[0] + (tx * c - ty * d) * high * f, a[1] + (ty * c + tx * d) * high * f, .0009 + .0008 * Math.Sin(Math.PI * f)); } int from = m.Count; m.Stick(new[] { P(0), P(.22), P(.5), P(.8), P(1) }, new[] { .0012 * thick, .0036 * thick, .0038 * thick, .0024 * thick, .0004 }, ink, f => 1 + .25 * f, 6); for (int c = from; c < m.Count; c++) m.Pos[c * 3 + 2] = .0008 + (m.Pos[c * 3 + 2] - .0008) * .55; } }
        }

        // what is seen of the vein from outside, and the crack that runs along it: thin strips on the closed stone; z to the front, y up
        static void Gdstrip(Sculpt m, double from, double to, int n, double wide, double up, double zig, double[] c, int seed, double gaps = 0)
        {
            double[] P(double a, double o) { double r = Gdrim(a) + up; return C(o, r * Math.Sin(a), r * Math.Cos(a)); } int was0 = -1, was1 = -1; for (int k = 0; k <= n; k++)
            {
                double a = from + (to - from) * k / n, off = zig * (Gdnoise(a * 9 + seed, 3, 5) - .5) * 2, w = wide * (.55 + .9 * Gdnoise(a * 14 + seed, 8, 1)); bool open = gaps > 0 && Gdnoise(a * 7.5 + seed, 1, 9) < gaps; if (open) w = .0001; var nor = C(0, Math.Sin(a), Math.Cos(a)); int p0 = m.Corner(P(a, off - w), nor, c), p1 = m.Corner(P(a, off + w), nor, c); if (k > 0) { m.Face(was0, p1, was1); m.Face(was0, p0, p1); } was0 = p0; was1 = p1;
            }
        }
        static double Gdrad(double d) => d * Math.PI / 180;
        internal static void Gdvein(Sculpt m) => Gdstrip(m, Gdrad(-34), Gdrad(168), 90, .0032, .0014, .0022, Evening.Lin(0xe9dfc8), 3, .30);
        internal static void Gdcrack(Sculpt m, int k) { double a = Gdrad(GDFROM + GDSTEP * k), b = a + Gdrad(GDSTEP); Gdstrip(m, a - .01, b + .01, 9, .0034, .0024, .0022, Evening.Lin(0x1a1410), 3); }

        // a round of oak with a hide on it, on which the stone lies
        public const double GDBLOCK = .100;
        internal static void Gdblock(Sculpt m)
        {
            double[] bark = C(.165, .110, .070), wood = C(.56, .375, .195); const int TOP = 15, LOW = 6; const double R0 = .1680; var rows = new double[LOW + TOP + 1, 2]; double[,] side = { { 0, .002 }, { .1750, .002 }, { .1830, .012 }, { .1800, .050 }, { .1830, .080 }, { .1760, .0910 } }; for (int k = 0; k < LOW; k++) { rows[k, 0] = side[k, 0]; rows[k, 1] = side[k, 1]; } for (int k = 0; k <= TOP; k++) { rows[LOW + k, 0] = R0 * (TOP - k) / TOP; rows[LOW + k, 1] = GDBLOCK - .0010; }
            Turn(m, rows, 34, (k, w) => k < LOW - 1 ? Lit(bark, .8 + .5 * Sculpt.Dice((int)Math.Round(w * 34 / (2 * Math.PI)) % 34, 12720)) : Lit(wood, k <= LOW ? .66 : k == LOW + TOP ? .62 : (k % 2 == 0 ? .78 : 1.02) - .05 * Math.Sin(w * 2 + k) - (k > LOW + TOP - 4 ? .10 : 0)), (k, w) => k == 0 || k == LOW + TOP ? 1 : 1 + .03 * Math.Sin(w * 3 + 1) + .018 * Math.Sin(w * 11 + Math.Min(k, LOW)));
            // a ring of rope, so that the stone does not roll
            double[] hemp = C(.50, .36, .20); const int N = 60, ROUND = 7; const double WIDE = .074, THICK = .0092; var at = new int[N + 1, ROUND + 1]; for (int i = 0; i <= N; i++) for (int j = 0; j <= ROUND; j++) { double a = 2 * Math.PI * i / N, b = 2 * Math.PI * j / ROUND, c = Math.Cos(b) * Math.Cos(a), d = Math.Cos(b) * Math.Sin(a), tw = Math.Cos(b + 2 * Math.PI * i / 4), r = THICK * (1 + .10 * tw); at[i, j] = m.Corner(C((WIDE + r * Math.Cos(b)) * Math.Cos(a), GDBLOCK + .0070 + r * Math.Sin(b), (WIDE + r * Math.Cos(b)) * Math.Sin(a)), C(c, Math.Sin(b), d), Lit(hemp, .82 + .30 * tw)); }
            for (int i = 0; i < N; i++) for (int j = 0; j < ROUND; j++) { m.Face(at[i, j], at[i, j + 1], at[i + 1, j]); m.Face(at[i, j + 1], at[i + 1, j + 1], at[i + 1, j]); }
        }
        // a low board beside it for what was found: three planks on two cleats, its top at .034
        internal static void Gdboard(Sculpt m)
        {
            double[] pine = C(.60, .42, .235), dark = C(.36, .235, .125); foreach (int s in new[] { -1, 1 }) Beam(m, C(s * .135, .0105, 0), C(.016, .0105, .140), Lit(dark, .95), 12730 + s, 4, .0016); for (int k = 0; k < 3; k++) Beam(m, C(.004 * (k - 1), .0275, .096 * (k - 1)), C(.212 - .006 * (k % 2), .0065, .0455), Lit(pine, .92 + .07 * ((k * 2) % 3)), 12740 + k, 9, .0014);
        }
        // the chisel: its edge at 0, it stands along +y; the mallet: held at 0, its head at +y, it strikes with the side at −z
        public const double GDCHISEL = .118, GDMALLET = .120, GDFACE = .034;
        internal static void Gdchisel(Sculpt m) { double[] iron = C(.30, .31, .33); Turn(m, new[,] { { 0, .0320 }, { .0070, .0330 }, { .0072, .0980 }, { .0092, .1040 }, { .0096, .1150 }, { .0070, GDCHISEL }, { 0, GDCHISEL } }, 8, (k, w) => Lit(iron, k > 3 ? .72 : .9 + .25 * Math.Cos(w * 2))); Posed(m, C(0, .0165, 0), C(0, 1, 0), C(0, 0, 1), q => { foreach (int e in new[] { -1, 1 }) { var n = C(0, .25 * 0, e); int a = q.Corner(C(-.0085, -.0165, 0), n, Lit(iron, 1.7)), b = q.Corner(C(.0085, -.0165, 0), n, Lit(iron, 1.7)), c = q.Corner(C(.0066, .0175, e * .0062), n, iron), d = q.Corner(C(-.0066, .0175, e * .0062), n, iron); if (e > 0) { q.Face(a, b, c); q.Face(a, c, d); } else { q.Face(b, a, d); q.Face(b, d, c); } } foreach (int e in new[] { -1, 1 }) { var n = C(e, 0, 0); int a = q.Corner(C(e * .0085, -.0165, 0), n, iron), b = q.Corner(C(e * .0066, .0175, .0062), n, iron), c = q.Corner(C(e * .0066, .0175, -.0062), n, iron); if (e > 0) q.Face(a, c, b); else q.Face(a, b, c); } }); }
        internal static void Gdmallet(Sculpt m) { double[] wood = C(.50, .33, .17), dark = C(.33, .205, .10); Helve(m, C(0, -.022, 0), C(0, GDMALLET + .020, 0), .0078, dark, 1.1); Posed(m, C(0, GDMALLET, 0), C(0, 0, 1), C(0, 1, 0), q => Turn(q, new[,] { { 0, -GDFACE }, { .0215, -GDFACE }, { .0240, -.0300 }, { .0262, 0 }, { .0240, .0300 }, { .0215, GDFACE }, { 0, GDFACE } }, 18, (k, w) => Lit(wood, k is 0 or 6 ? .80 : .92 + .12 * Math.Cos(w * 9 + k)))); }

        // a gleam: a star of six thin points
        internal static void Gdspark(Sculpt m)
        {
            const double R0 = .11; var at = new[] { C(1, 0, 0), C(-1, 0, 0), C(0, 1, 0), C(0, -1, 0), C(0, 0, .5), C(0, 0, -.5) }; foreach (int x in new[] { -1, 1 }) foreach (int y in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) { var mid = C(x * R0, y * R0, z * R0); var n = Sculpt.Unit(C(x, y, z)); var a = at[x > 0 ? 0 : 1]; var b = at[y > 0 ? 2 : 3]; var c = at[z > 0 ? 4 : 5]; int o = m.Corner(mid, n, C(1, 1, 1)), p = m.Corner(a, n, C(1, 1, 1)), q = m.Corner(b, n, C(1, 1, 1)), r = m.Corner(c, n, C(1, 1, 1)); m.Face(o, p, q); m.Face(o, q, r); m.Face(o, r, p); }
        }

        // the small scene for the page: an opened stone with violet crystals before its other half, the mallet beside it
        internal static void Toygeode(Sculpt m)
        {
            Toylawn(m, 12730); Ornaments.Put(m, q => { int n = q.Count; Gdhalf(q, 0, -1); Gdtip(q, n, -.62); }, C(-.19, .095, .02), 1.95, .25); Ornaments.Put(m, q => { int n = q.Count; Gdhalf(q, 0, 1); Gdtip(q, n, -.62); }, C(.21, .095, -.04), 1.95, -.30);
        }
        // leans a half back on its round side
        static void Gdtip(Sculpt q, int from, double by) { double c = Math.Cos(by), s = Math.Sin(by); for (int k = from; k < q.Count; k++) { foreach (var of in new[] { q.Pos, q.Nor }) { double y = of[k * 3 + 1], z = of[k * 3 + 2]; of[k * 3 + 1] = y * c - z * s; of[k * 3 + 2] = y * s + z * c; } } }
    }
}
