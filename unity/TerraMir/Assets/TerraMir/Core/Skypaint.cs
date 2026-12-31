// Step U1218: what the telescope of the observatory shows (Core/Eyepiece), painted by the game itself: the Moon as it stands in the sky tonight, with her seas where they are and light that comes from the side where the Sun is; Saturn whose
// rings throw a shadow on it and it on them; Jupiter's belts and its spot; a comet; the great cloud in Orion; the galaxy in Andromeda; the Pleiades in the haze round them; the gold and blue star in the Swan. Rows from below upwards, 4 bytes a point.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Skypaint
    {
        public const int MOON = 768, FIELD = 1024, GIANT = 384, WIDE = 768, HIGH = 512, RINGED = 384, CLOUD = 640, PAIR = 256, SPARK = 128, RIM = 1024, BANDW = 512, BANDH = 320, CHARTW = 1280, CHARTH = 640; public const double OVER = 1.3;      // the chart is so many times as high as the ring
        const double RAD = Math.PI / 180;

        // ---- noise: smooth between the points of a net, 0…1
        static double At(int i, int j, int seed) { unchecked { uint h = (uint)(i * 374761393 + j * 668265263 + seed * 1442695041); h = (h ^ h >> 13) * 1274126177; return ((h ^ h >> 16) & 0xffffff) / 16777215.0; } }
        static double Noise(double x, double y, int seed)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(y); double u = x - i, v = y - j; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v); double a = At(i, j, seed), b = At(i + 1, j, seed), c = At(i, j + 1, seed), d = At(i + 1, j + 1, seed); return a + (b - a) * u + (c - a + (a - b - c + d) * u) * v;
        }
        static double Many(double x, double y, int seed, int times) { double s = 0, k = .5, all = 0; for (int n = 0; n < times; n++) { s += k * Noise(x, y, seed + n * 17); all += k; k *= .5; double t = x * 1.6 - y * 1.2; y = x * 1.2 + y * 1.6; x = t; } return s / all; }
        static double Step(double a, double b, double x) { double t = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t); }
        static byte Lit(double light) => (byte)Math.Round(255 * Math.Pow(Math.Max(0, Math.Min(1, light)), 1 / 2.2));
        static void Put(byte[] px, int k, double r, double g, double b, double a) { k *= 4; px[k] = Lit(r); px[k + 1] = Lit(g); px[k + 2] = Lit(b); px[k + 3] = (byte)Math.Round(255 * Math.Max(0, Math.Min(1, a))); }
        // light that is added up: its colour, and how much of what is behind it hides
        static void Glow(byte[] px, int k, double r, double g, double b) { double most = Math.Max(1e-6, Math.Max(r, Math.Max(g, b))); Put(px, k, r / most, g / most, b / most, Math.Pow(1 - Math.Exp(-most), 1 / 1.6)); }

        // ---- the Moon
        // how long after the new moon, 0…1 of a round of 29.53 days (days since 1970)
        public static double Phase(double days) { double t = (days - 10962.7597) / 29.530588853; return t - Math.Floor(t); }
        public static double Share(double phase) => (1 - Math.Cos(phase * 2 * Math.PI)) / 2;      // how much of her is lit
        // seas: longitude, latitude, radius in degrees, how dark, how much wider than high
        static readonly double[][] SEAS =
        {
            new[] { -16, 33, 18.5, 1.0, 1.05 }, new[] { 17.5, 28, 11.5, 1.0, 1 }, new[] { 31, 8.5, 14, 1.05, 1.1 }, new[] { 59, 17, 8, 1.1, 1.2 }, new[] { 51, -6, 11, .9, .85 }, new[] { 35, -15, 5.6, .95, 1 }, new[] { -58, 20, 17, .95, .9 }, new[] { -52, 2, 14, .95, 1.1 },
            new[] { -39, -24, 6.6, 1.05, 1 }, new[] { -17, -20, 10.5, .85, 1.1 }, new[] { -24, -9, 8, .85, 1.1 }, new[] { -31, 7, 8.5, .7, 1.2 }, new[] { 3.6, 13, 4.2, .62, 1.3 }, new[] { 24, 18, 6, .95, 1 }, new[] { 41, 0, 6.5, .9, 1 }, new[] { -44, 38, 7, .8, 1.3 }, new[] { -40, -4, 7, .75, 1.1 }, new[] { -28, 57, 5, .7, 3 }, new[] { 10, 56.5, 4.4, .75, 4.6 }, new[] { -68, -5, 2.9, 1.2, .8 }, new[] { -9.4, 51.6, 1.9, 1.15, 1 }, new[] { 86, 13, 6, .7, .7 }, new[] { 87, -2, 5, .7, .7 },
        };
        // craters that everybody knows: longitude, latitude, radius in degrees, how bright, how far its rays reach
        static readonly double[][] KNOWN =
        {
            new[] { -11.2, -43.3, 1.5, .55, 62 }, new[] { -20, 9.6, 1.6, .42, 17 }, new[] { -38, 8.1, .75, .40, 11 }, new[] { -47.5, 23.7, .8, .55, 8 }, new[] { 61, -8.9, 2.2, .16, 9 }, new[] { 46.8, 16.1, .6, .4, 7 }, new[] { -2, -9.2, 2.6, 0, 0 }, new[] { -14.4, -58.4, 3.9, 0, 0 }, new[] { 60.4, -25.1, 2.9, .05, 0 }, new[] { 26.4, -11.4, 1.7, .08, 4 },
            new[] { 24, -13, 1.6, 0, 0 }, new[] { -3, -13.4, 2.0, 0, 0 }, new[] { -2, -18.2, 1.6, 0, 0 }, new[] { 14.5, -41.1, 2.1, 0, 0 }, new[] { -40.1, -17.5, 1.9, 0, 0 }, new[] { 16.3, 50.2, 1.5, .05, 0 }, new[] { 17.4, 44.3, 1.4, 0, 0 }, new[] { 39.1, 46.7, 1.4, 0, 0 }, new[] { 44, 31.8, .7, .2, 6 }, new[] { -4, 29.7, 1.4, 0, 0 }, new[] { -11.3, 14.5, 1.0, .06, 0 }, new[] { -22, -49.6, 2.4, 0, 0 }, new[] { 33.5, -21.5, 1.6, 0, 0 }, new[] { 9.2, 51.8, .7, .1, 0 },
        };
        static double[] Way(double lon, double lat) => new[] { Math.Sin(lon * RAD) * Math.Cos(lat * RAD), Math.Sin(lat * RAD), Math.Cos(lon * RAD) * Math.Cos(lat * RAD) };

        // what the glass shows where nothing is, dark blue by night and blue by day: it lies before the Moon too, so her dark side has the colour of the sky
        public static double Sky(int part, double day) { double dark = part == 0 ? .028 : part == 1 ? .045 : .125, light = part == 0 ? .12 : part == 1 ? .27 : .50; return dark + (light - dark) * day; }
        public static byte[] Moon(double phase, double day = 0)
        {
            double air0 = Math.Pow(Sky(0, day), 2.2), air1 = Math.Pow(Sky(1, day), 2.2), air2 = Math.Pow(Sky(2, day), 2.2);
            const int n = MOON; double R = n * .485; var px = new byte[n * n * 4]; var h = new double[n * n]; var pale = new double[n * n]; var sea = new double[n * n]; var seas = new double[SEAS.Length][]; for (int k = 0; k < seas.Length; k++) seas[k] = Way(SEAS[k][0], SEAS[k][1]);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
                {
                    double x = (i + .5 - n / 2.0) / R, y = (j + .5 - n / 2.0) / R, rr = x * x + y * y; if (rr >= 1.02) continue; double z = Math.Sqrt(Math.Max(.0004, 1 - rr)); int at = j * n + i; double wild = (Many(x * 4.2 + 9, y * 4.2 + z * 2, 31, 6) - .5) * 1.75, most = 0;
                    for (int k = 0; k < seas.Length; k++)
                    {
                        var s = seas[k]; double dx = x - s[0], dy = y - s[1], dz = z - s[2], r = SEAS[k][2] * RAD; if (dx * dx + dy * dy + dz * dz > r * r * 26) continue; double flat = SEAS[k][4]; if (dx * dx + dz * dz > r * r * flat * flat * 2.4 || dy * dy > r * r * 2.4) continue;
                        double d = Math.Sqrt((dx * dx + dz * dz) / (flat * flat) + dy * dy) / r + wild * Math.Min(1, 9 / SEAS[k][2] + .35); most = Math.Max(most, (1 - Step(.84, 1.10, d)) * SEAS[k][3]);
                    }
                    sea[at] = Math.Min(1.15, most); double fine = Many(x * 22, y * 22 + 5, 47, 3); pale[at] = .74 + .34 * (Many(x * 7, y * 7 + 3, 61, 5) - .5) + .12 * (fine - .5); pale[at] += (.225 + .30 * (Many(x * 6 + 4, y * 6, 77, 5) - .5) - pale[at]) * Math.Min(1.06, most); h[at] = (1 - Math.Min(1, most)) * (.0130 * Many(x * 13, y * 13, 83, 4) + .0032 * fine) + .0011 * Many(x * 30, y * 9, 91, 2);
                }
            void Crater(double[] c, double r, double deep, bool peak)
            {
                int i0 = (int)((c[0] - r * 1.8) * R + n / 2.0), i1 = (int)((c[0] + r * 1.8) * R + n / 2.0) + 1, j0 = (int)((c[1] - r * 1.8) * R + n / 2.0), j1 = (int)((c[1] + r * 1.8) * R + n / 2.0) + 1; for (int j = Math.Max(0, j0); j <= Math.Min(n - 1, j1); j++) for (int i = Math.Max(0, i0); i <= Math.Min(n - 1, i1); i++)
                    {
                        double x = (i + .5 - n / 2.0) / R, y = (j + .5 - n / 2.0) / R, rr = x * x + y * y; if (rr >= 1) continue; double z = Math.Sqrt(1 - rr), q = Math.Sqrt((x - c[0]) * (x - c[0]) + (y - c[1]) * (y - c[1]) + (z - c[2]) * (z - c[2])) / r; if (q > 1.8) continue; q += .10 * (Noise(x / r * 2.2, y / r * 2.2, 5) - .5);
                        double floor = q < 1 ? -deep * Math.Min(1, (1 - q * q) * (r > .035 ? 2.6 : 1.5)) : 0, rim = deep * .52 * Math.Exp(-(q - 1) * (q - 1) / (q < 1 ? .020 : .075)); if (peak && q < .22) floor += deep * .55 * (1 - q / .22); int at = j * n + i; if (q < .8) h[at] *= .5 + .6 * q; h[at] += floor + rim;
                    }
            }
            for (int k = 0; k < 2600; k++)
            {
                double u = At(k, 1, 7) * 2 - 1, a = At(k, 2, 7) * Math.PI, r = Math.Min(.058, .0068 * Math.Pow(Math.Max(1e-4, At(k, 3, 7)), -.44)); double[] c = { Math.Cos(a) * Math.Sqrt(1 - u * u), u, Math.Sin(a) * Math.Sqrt(1 - u * u) }; int at = (int)(c[1] * R * .999 + n / 2.0) * n + (int)(c[0] * R * .999 + n / 2.0); double m = Math.Min(1, sea[at]); if (m > .4 && (r > .018 || At(k, 4, 7) < .74)) continue; Crater(c, r, r * (.16 + .08 * At(k, 5, 7)) * (r > .045 ? .72 : 1), r > .03 && At(k, 6, 7) < .5);
            }
            foreach (var q in KNOWN)
            {
                var c = Way(q[0], q[1]); double r = q[2] * RAD * 1.15; Crater(c, r, r * (q[2] > 2.5 ? .12 : .22), q[2] < 2.4 && q[2] > 1); if (q[3] <= 0) continue; double far = Math.Max(q[4], q[2] * 2.2) * RAD; var e1 = new[] { c[2], 0, -c[0] }; double e = Math.Sqrt(e1[0] * e1[0] + e1[2] * e1[2]); e1[0] /= e; e1[2] /= e; var e2 = new[] { c[1] * e1[2], c[2] * e1[0] - c[0] * e1[2], -c[1] * e1[0] };
                for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
                    {
                        double x = (i + .5 - n / 2.0) / R, y = (j + .5 - n / 2.0) / R, rr = x * x + y * y; if (rr >= 1) continue; double z = Math.Sqrt(1 - rr), dx = x - c[0], dy = y - c[1], dz = z - c[2], d = Math.Sqrt(dx * dx + dy * dy + dz * dz); if (d > far) continue; double a = Math.Atan2(dx * e2[0] + dy * e2[1] + dz * e2[2], dx * e1[0] + dz * e1[2]);
                        double ray = q[4] > 0 ? Math.Pow(Noise(a * 3.1 + 40, q[0], 13), 2.6) * 1.7 + Math.Pow(Noise(a * 11 + 90, q[1], 14), 4) * .9 : 0, fall = 1 - d / far, near = Math.Exp(-Math.Pow(d / (r * 2.1), 2)); pale[j * n + i] += q[3] * (near * .8 + ray * fall * fall * (.55 + .45 * Noise(x * 40, y * 40, 15)) * Step(r * .8, r * 1.8, d)) * (1.02 - .55 * Math.Min(1, pale[j * n + i]));
                    }
            }
            double E = Math.Max(.115, Math.Min(.885, phase)) * 2 * Math.PI; double[] sun = { Math.Sin(E) * .995, Math.Sin(E) * .06 + .05, -Math.Cos(E) }; { double l = Math.Sqrt(sun[0] * sun[0] + sun[1] * sun[1] + sun[2] * sun[2]); for (int k = 0; k < 3; k++) sun[k] /= l; }
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
                {
                    double x = (i + .5 - n / 2.0) / R, y = (j + .5 - n / 2.0) / R, r = Math.Sqrt(x * x + y * y); int at = j * n + i; if (r > 1 + 1.5 / R) continue; double z = Math.Sqrt(Math.Max(.0009, 1 - r * r)); int i0 = Math.Max(0, i - 1), i1 = Math.Min(n - 1, i + 1), j0 = Math.Max(0, j - 1), j1 = Math.Min(n - 1, j + 1);
                    double gx = r > .985 ? 0 : (h[j * n + i1] - h[j * n + i0]) * R / 2, gy = r > .985 ? 0 : (h[j1 * n + i] - h[j0 * n + i]) * R / 2, dot = gx * x + gy * y, ease = 1.05 * Step(.0, .30, z), nx = x - ease * (gx - dot * x), ny = y - ease * (gy - dot * y), nz = z + ease * dot * z, l = Math.Sqrt(nx * nx + ny * ny + nz * nz), low = (nx * sun[0] + ny * sun[1] + nz * sun[2]) / l, plain = x * sun[0] + y * sun[1] + z * sun[2];
                    double light = low > 0 ? low / (low + .55 * z + .16) * 1.42 * Step(-.05, .07, plain) : 0, a = pale[at] * light, back = pale[at] * .016 * (1 - Share(E / 2 / Math.PI) * .6) * (1 - .8 * day); Put(px, at, air0 + a * 1.0 + back * .75, air1 + a * (.955 + .02 * Math.Min(1, sea[at])) + back * .95, air2 + a * (.865 + .07 * Math.Min(1, sea[at])) + back * 1.35, Math.Max(0, Math.Min(1, (1 - r) * R + .8)));
                }
            return px;
        }

        // ---- Saturn: 2 wide and 1 high, its own radius .30 of the half width
        const double SATR = .600, SATB = .40;
        static double Ring(double q, out double there)
        {
            there = 0; if (q < 1.24 || q > 2.275) return 0; double fine = .72 * Noise(q * 70, 3.5, 21) + .28 * Noise(q * 210, 7.5, 22); if (q < 1.525) { double t = (q - 1.24) / .285; there = .16 + .34 * t; return .20 + .18 * t + .10 * (fine - .5); }
            if (q < 1.95) { double t = (q - 1.525) / .425; there = .97; return (.50 + .38 * Step(0, .55, t)) * (.66 + .50 * fine); } if (q < 2.027) { there = .10; return .12; } if (Math.Abs(q - 2.214) < .009) { there = .30; return .16; } there = .90 * (1 - Step(2.262, 2.275, q)); return (.60 - .06 * (q - 2.027) / .25) * (.86 + .20 * fine);
        }
        static readonly double[] SATLAT = { -1, -.80, -.55, -.38, -.22, -.06, .08, .22, .36, .50, .62, .76, .90, 1 }, SATLIGHT = { .52, .58, .66, .60, .74, .80, .92, .84, .70, .78, .66, .72, .58, .50 }, SATWARM = { .10, .16, .24, .34, .28, .22, .10, .18, .34, .22, .30, .16, .06, .02 };
        static double Along(double[] at, double[] what, double x) { for (int k = 1; k < at.Length; k++) if (x <= at[k]) { double t = Step(0, 1, (x - at[k - 1]) / (at[k] - at[k - 1])); return what[k - 1] + (what[k] - what[k - 1]) * t; } return what[what.Length - 1]; }
        public static byte[] Saturn()
        {
            int w = WIDE, hi = RINGED; var px = new byte[w * hi * 4]; double B = Math.Asin(SATB), cb = Math.Cos(B), sb = SATB, roll = -7 * RAD, cr = Math.Cos(roll), sr = Math.Sin(roll); double[] sun = { -.330, .300, .895 }; { double l = Math.Sqrt(sun[0] * sun[0] + sun[1] * sun[1] + sun[2] * sun[2]); for (int k = 0; k < 3; k++) sun[k] /= l; } double sunup = sun[1] * cb + sun[2] * sb;
            for (int j = 0; j < hi; j++) for (int i = 0; i < w; i++)
                {
                    double R = 0, G = 0, Bl = 0, A = 0; for (int s = 0; s < 4; s++)
                    {
                        double X = (i + .25 + .5 * (s & 1) - w / 2.0) / (hi / 2.0) / SATR * .86, Y = (j + .25 + .5 * (s >> 1) - hi / 2.0) / (hi / 2.0) / SATR * .86, x = X * cr + Y * sr, y = -X * sr + Y * cr, yy = y / .912, rr = x * x + yy * yy, r = 0, g = 0, b = 0, a = 0;
                        if (rr < 1)
                        {
                            double z = Math.Sqrt(1 - rr), up = yy * cb + z * sb, d = x * sun[0] + yy * sun[1] + z * sun[2], wave = up + .012 * (Noise(x * 4 + 3, up * 30, 24) - .5), light = Along(SATLAT, SATLIGHT, wave) * (.965 + .07 * Noise(2.5, wave * 46, 25)), warm = Along(SATLAT, SATWARM, wave), sh = d > 0 ? Math.Pow(d, .62) * Math.Pow(z, .16) : 0;
                            double t = -up / sunup; if (t > 0) { double qx = x + t * sun[0], qy = yy + t * sun[1], qz = z + t * sun[2]; Ring(Math.Sqrt(qx * qx + qy * qy + qz * qz), out double dark); sh *= 1 - .74 * dark; } sh = Math.Max(sh, .006); r = light * sh; g = light * sh * (.90 - .30 * warm); b = light * sh * (.66 - .92 * warm); if (up > .90) { b += .05 * sh; r -= .03 * sh; } a = 1;
                        }
                        double v = y / sb, q = Math.Sqrt(x * x + v * v); double c = Ring(q, out double there); if (there > 0 && (rr >= 1 || y < 0))
                        {
                            double qx = x, qy = v * sb, qz = -v * cb, along = qx * sun[0] + qy * sun[1] + qz * sun[2], off = q * q - along * along, shade = along < 0 ? Step(.94, 1.03, Math.Sqrt(Math.Max(0, off))) : 1; c *= .045 + .955 * shade; r += (c * 1.0 - r) * there; g += (c * .880 - g) * there; b += (c * .675 - b) * there; a += (1 - a) * there;
                        }
                        R += r * (a > 0 && rr >= 1 ? there : 1); G += g * (a > 0 && rr >= 1 ? there : 1); Bl += b * (a > 0 && rr >= 1 ? there : 1); A += a;
                    }
                    if (A > 0) Put(px, j * w + i, R / A * 1.12, G / A * 1.12, Bl / A * 1.12, A / 4);
                }
            return px;
        }

        // ---- Jupiter
        static readonly double[] JUPLAT = { -1, -.86, -.70, -.60, -.52, -.40, -.33, -.24, -.15, -.10, -.02, .06, .11, .16, .28, .34, .42, .50, .58, .72, .86, 1 }, JUPLIGHT = { .38, .46, .58, .46, .74, .86, .80, .40, .36, .74, .92, .95, .60, .30, .36, .84, .90, .56, .78, .58, .46, .36 }, JUPWARM = { .10, .16, .20, .34, .18, .10, .26, .78, .84, .30, .10, .10, .55, .95, .82, .20, .12, .46, .20, .24, .14, .08 };
        public static byte[] Jupiter()
        {
            const int n = GIANT; var px = new byte[n * n * 4]; double R = n * .475; for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
                {
                    double r = 0, g = 0, b = 0, a = 0; for (int s = 0; s < 4; s++)
                    {
                        double X = (i + .25 + .5 * (s & 1) - n / 2.0) / R, Y = (j + .25 + .5 * (s >> 1) - n / 2.0) / R, x = X * .9986 + Y * .052, y = (Y * .9986 - X * .052) / .935, rr = x * x + y * y; if (rr >= 1) continue; double z = Math.Sqrt(1 - rr), lon = Math.Atan2(x, z), storm = Many(lon * 7, y * 26, 33, 4) - .5, curl = Many(lon * 15 + storm * 3, y * 34 + storm * 2, 35, 3) - .5;
                        double sx = (lon + .34) / .235, sy = (y + .365) / .092, spot = Math.Sqrt(sx * sx + sy * sy), bend = spot < 2.2 ? (y > -.365 ? 1 : -1) * .045 * (1 - Step(1, 2.2, spot)) : 0, at = y + bend + .050 * storm + .030 * curl, light = Along(JUPLAT, JUPLIGHT, at) * (1 + .62 * curl + .30 * storm), warm = Math.Max(0, Along(JUPLAT, JUPWARM, at) + .25 * storm), blue = 0, red = 0;
                        { double hook = Noise(lon * 5.2 + .8, 4.5, 37); if (at > .02 && at < .125) blue = Step(.60, .85, hook) * .5 * (1 - Math.Abs(at - .075) / .055); } if (blue > 0) { light *= 1 - .45 * blue; warm *= 1 - blue; }
                        if (spot < 1.42) { double inside = 1 - Step(.86, 1.02, spot), swirl = .5 + .5 * Math.Sin(spot * 11 - Math.Atan2(sy, sx) * 1.0 + storm * 4); light += (.93 - light) * (1 - Step(1.10, 1.42, spot)) * .75; warm *= 1 - (1 - Step(1.10, 1.42, spot)) * .7; light += (.50 + .10 * swirl - light) * inside; warm += (1.12 - warm) * inside; red = inside; }
                        double d = x * -.16 + y * .06 + z * .985, sh = d > 0 ? Math.Pow(d, .68) : 0; r += light * sh; g += light * sh * (.925 - .37 * warm - .10 * red); b += light * sh * (.80 - .60 * warm + .16 * blue); a += 1;
                    }
                    if (a > 0) Put(px, j * n + i, r / a * 1.05, g / a * 1.05, b / a * 1.05, a / 4);
                }
            return px;
        }

        // ---- the comet: its head at a quarter of the width; the bent tail of dust, the straight one of gas
        public static byte[] Comet()
        {
            int w = WIDE, hi = HIGH; var px = new byte[w * hi * 4]; double ca = Math.Cos(27 * RAD), sa = Math.Sin(27 * RAD); for (int j = 0; j < hi; j++) for (int i = 0; i < w; i++)
                {
                    double x = (i + .5) / hi - .27, y = (j + .5) / hi - .24, t = x * ca + y * sa, s = -x * sa + y * ca, r = Math.Sqrt(x * x + y * y), edge = Math.Min(Math.Min(i, w - 1 - i), Math.Min(j, hi - 1 - j)) / 60.0; edge = Step(0, 1, edge); double coma = .0011 / (r * r + .00042) + .050 * Math.Exp(-r / .052), dust = 0, gas = 0;
                    if (t > -.05) { double tt = Math.Max(0, t), mid = -.20 * tt * tt - .015 * tt, wide = .022 + .200 * tt, q = (s - mid) / wide, rays = .72 + .56 * (Noise((s - mid) / (.05 + tt) * 9 + 20, tt * 1.4, 41) - .5) + .24 * (Noise((s - mid) / (.05 + tt) * 26, tt * 2, 42) - .5); dust = Math.Exp(-q * q * (q > 0 ? 2.3 : 1.0)) * Math.Exp(-tt * 1.75) * rays * Step(-.05, .06, t) * .86; double sway = .075 * tt + .010 * Math.Sin(tt * 17) * tt, thin = .008 + .030 * tt, p = (s - sway) / thin; gas = Math.Exp(-p * p) * Math.Exp(-tt * 1.15) * Step(-.02, .05, t) * (.55 + .55 * Noise(tt * 13, s * 34, 43)); p = (s - sway * 1.75) / (thin * .55); gas += .45 * Math.Exp(-p * p) * Math.Exp(-tt * 1.8) * Step(.0, .10, t); }
                    Glow(px, j * w + i, (coma * .80 + dust * 1.30 + gas * .16) * edge, (coma * 1.0 + dust * 1.05 + gas * .42) * edge, (coma * .86 + dust * .62 + gas * 1.05) * edge);
                }
            return px;
        }

        // ---- the cloud in Orion
        public static byte[] Nebula()
        {
            const int n = CLOUD; var add = new double[n * n * 3]; for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
                {
                    double x = (i + .5) * 2 / n - 1, y = (j + .5) * 2 / n - 1, wx = Many(x * 1.7 + 3, y * 1.7 + 8, 51, 4) - .5, wy = Many(x * 1.7 + 11, y * 1.7 + 1, 52, 4) - .5, u = x + .55 * wx, v = y + .55 * wy, veil = Many(u * 3.1 + 5, v * 3.1 + 2, 53, 6), thread = 1 - Math.Abs(2 * Many(u * 4.3, v * 4.3 + 9, 54, 5) - 1), r = Math.Sqrt(x * x + y * y), a = Math.Atan2(y - .02, x + .02);
                    double fan = .5 + .5 * Math.Cos(a - 2.45), body = Math.Exp(-Math.Pow(Math.Sqrt((x + .05) * (x + .05) * .9 + (y - .03) * (y - .03)) / (.24 + .22 * fan + .10 * wx), 2)), wing = Math.Exp(-Math.Pow(Math.Sqrt(x * x + y * y * 1.25) / (.56 + .35 * wx), 4)), core = Math.Exp(-((x - .02) * (x - .02) + (y - .03) * (y - .03)) / .014), edge = 1 - Step(.72, .98, r);
                    double bx = x - .19 + .85 * wx, by = y - .20 + .75 * wy, bay = Math.Exp(-(bx * bx * 3.4 + by * by * 14) * 6) * Step(-.02, .12, x + .10 * wx), dark = 1 - .90 * bay, light = (body * (.40 + 1.25 * veil * veil) * (.55 + .9 * Math.Pow(thread, 3)) + wing * .34 * veil * (.4 + 1.1 * Math.Pow(thread, 4))) * dark * edge, hot = (core * 1.15 + body * body * .30 * thread) * (.4 + .6 * dark) * edge;
                    double mx = x - .20, my = y - .44, small = Math.Exp(-(mx * mx + my * my) / .010) * .55 * (.5 + veil) * edge; int k = (j * n + i) * 3; double teal = wing * (1 - body) * veil * .34 * edge; add[k] = light * 1.12 + hot * .95 + small * .85; add[k + 1] = light * (.24 + .26 * veil) + hot * .90 + small * .40 + teal * .50; add[k + 2] = light * (.46 + .42 * (1 - thread)) + hot * .90 + small * .70 + teal * .80;
                }
            void Sun(double x, double y, double big, double r, double g, double b) => Shine(add, n, n, (x + 1) * n / 2, (y + 1) * n / 2, big, r, g, b); Sun(.012, .040, 1.7, .9, .95, 1.1); Sun(.034, .030, 1.9, .95, 1, 1.15); Sun(.022, .014, 1.5, .9, .95, 1.1); Sun(.046, .048, 1.4, .9, .95, 1.1); Sun(-.115, -.105, 2.2, .85, .95, 1.2); Sun(-.165, -.130, 1.8, .85, .95, 1.2); Sun(-.215, -.150, 1.4, .9, .97, 1.1); Sun(.20, .44, 1.9, .9, .95, 1.1);
            for (int k = 0; k < 90; k++) { double x = At(k, 1, 58) * 1.9 - .95, y = At(k, 2, 58) * 1.9 - .95; if (x * x + y * y < .85) Sun(x, y, .55 + .7 * Math.Pow(At(k, 3, 58), 4), 1, .9 + .1 * At(k, 4, 58), .8 + .4 * At(k, 5, 58)); } return Added(add, n, n);
        }
        // a star among other light: a sharp middle and a soft ring of light round it
        static void Shine(double[] add, int w, int hi, double x, double y, double big, double r, double g, double b)
        {
            int far = (int)(big * 13 + 4); for (int j = Math.Max(0, (int)y - far); j <= Math.Min(hi - 1, (int)y + far); j++) for (int i = Math.Max(0, (int)x - far); i <= Math.Min(w - 1, (int)x + far); i++) { double d2 = (i + .5 - x) * (i + .5 - x) + (j + .5 - y) * (j + .5 - y), d = Math.Sqrt(d2), l = 3.2 * Math.Exp(-d2 / (big * big * 1.5)) + .34 * Math.Exp(-d / (big * 2.2)); l *= 1 - Step(far * .6, far, d); int k = (j * w + i) * 3; add[k] += l * r; add[k + 1] += l * g; add[k + 2] += l * b; }
        }
        static byte[] Added(double[] add, int w, int hi) { var px = new byte[w * hi * 4]; for (int k = 0; k < w * hi; k++) Glow(px, k, add[k * 3], add[k * 3 + 1], add[k * 3 + 2]); return px; }

        // ---- the galaxy in Andromeda, with its two small companions
        public static byte[] Galaxy()
        {
            int w = WIDE, hi = HIGH; var add = new double[w * hi * 3]; double ca = Math.Cos(31 * RAD), sa = Math.Sin(31 * RAD); for (int j = 0; j < hi; j++) for (int i = 0; i < w; i++)
                {
                    double x = (i + .5 - w / 2.0) / (hi / 2.0), y = (j + .5 - hi / 2.0) / (hi / 2.0), u = x * ca + y * sa, v = -x * sa + y * ca, q = v / .27, r = Math.Sqrt(u * u + q * q), a = Math.Atan2(q, u), rough = Many(u * 7 + 3, q * 3.5, 61, 4), edge = Step(0, 1, Math.Min(Math.Min(i, w - 1 - i), Math.Min(j, hi - 1 - j)) / 44.0), rb = Math.Sqrt(u * u + v * v * 3.2);
                    double bulge = 1.55 * Math.Exp(-rb / .062) + .55 * Math.Exp(-rb / .17), turn = 2 * a + 7.4 * Math.Log(r + .06) + 2.4 * (rough - .5), arm = .5 + .5 * Math.Cos(turn), dust = Math.Pow(.5 + .5 * Math.Cos(turn + 1.9), 3) * Step(.14, .34, r) * (1 - Step(.95, 1.25, r)) * (v < 0 ? 1 : .55), disk = .98 * Math.Exp(-r / .40) * (.50 + .72 * arm * (.5 + rough)) * (1 - Step(1.15, 1.62, r)); disk *= 1 - .84 * dust; bulge *= 1 - .45 * dust;
                    double blue = Step(.35, 1.0, r); double mx = x + .10, my = y - .245, m32 = .75 * Math.Exp(-Math.Sqrt(mx * mx + my * my) / .022), nx = x - .27, ny = y + .36, nu = nx * .5 + ny * .866, nv = -nx * .866 + ny * .5, m110 = .30 * Math.Exp(-Math.Sqrt(nv * nv * 3 + nu * nu) / .060); int k = (j * w + i) * 3;
                    add[k] = (bulge * 1.0 + disk * (.92 - .42 * blue) + m32 + m110 * .95) * edge; add[k + 1] = (bulge * .86 + disk * (.80 - .22 * blue) + m32 * .92 + m110 * .90) * edge; add[k + 2] = (bulge * .62 + disk * (.72 + .22 * blue) + m32 * .76 + m110 * .84) * edge;
                }
            for (int k = 0; k < 900; k++) { double r = .34 + .86 * At(k, 1, 66), a = At(k, 2, 66) * 2 * Math.PI, arm = .5 + .5 * Math.Cos(2 * a + 7.4 * Math.Log(r + .06)); if (At(k, 3, 66) > arm * arm) continue; double u = r * Math.Cos(a), v = r * Math.Sin(a) * .27, f = .20 + .35 * At(k, 4, 66); bool rose = At(k, 5, 66) < .3; Shine(add, w, hi, w / 2.0 + (u * ca - v * sa) * hi / 2, hi / 2.0 + (u * sa + v * ca) * hi / 2, .62, f * (rose ? .9 : .55), f * (rose ? .45 : .72), f * (rose ? .62 : 1.1)); }
            for (int k = 0; k < 120; k++) { double x = At(k, 1, 68), y = At(k, 2, 68); if (x > .04 && x < .96 && y > .05 && y < .95) Shine(add, w, hi, x * w, y * hi, .5 + .8 * Math.Pow(At(k, 3, 68), 5), 1, .92 + .08 * At(k, 4, 68), .78 + .4 * At(k, 5, 68)); } return Added(add, w, hi);
        }

        // ---- the Pleiades: right ascension and declination in degrees, brightness as astronomers count it
        static readonly double[][] SISTERS = { new[] { 56.871, 24.105, 2.87 }, new[] { 57.291, 24.053, 3.62 }, new[] { 56.219, 24.113, 3.70 }, new[] { 56.457, 24.368, 3.87 }, new[] { 56.582, 23.948, 4.18 }, new[] { 56.302, 24.467, 4.30 }, new[] { 57.297, 24.137, 5.05 }, new[] { 56.201, 24.290, 5.45 }, new[] { 56.477, 24.555, 5.76 } };
        public static byte[] Pleiades()
        {
            const int n = CLOUD; var add = new double[n * n * 3]; double Px(double ra) => n / 2.0 - (ra - 56.76) * .9128 * n / 1.42; double Py(double dec) => n / 2.0 + (dec - 24.23) * n / 1.42;
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
                {
                    double x = (i + .5) / n, y = (j + .5) / n, wx = Many(x * 5, y * 5 + 3, 71, 4) - .5, l = 0; foreach (var s in SISTERS) { double dx = (i + .5 - Px(s[0])) / n, dy = (j + .5 - Py(s[1])) / n, d = Math.Sqrt(dx * dx + dy * dy), k = Math.Pow(10, -.4 * (s[2] - 3.4)); l += Math.Min(1.3, k) * (.30 * Math.Exp(-d / .040) + .22 * Math.Exp(-d * d / .010)); } double combed = .35 + 1.15 * Noise((x + y * .45 + wx * .10) * 46, (y - x * .45) * 5, 72) * Many(x * 7 + 2, y * 7, 73, 3), edge = 1 - Step(.36, .49, Math.Sqrt((x - .5) * (x - .5) + (y - .5) * (y - .5))); l *= combed * edge; int at = (j * n + i) * 3; add[at] = l * .34; add[at + 1] = l * .58; add[at + 2] = l * 1.05;
                }
            foreach (var s in SISTERS) Shine(add, n, n, Px(s[0]), Py(s[1]), 1.3 + 2.0 * Math.Pow(10, -.2 * (s[2] - 2.9)), .78, .90, 1.2); for (int k = 0; k < 130; k++) { double a = At(k, 1, 78) * Math.PI * 2, r = .47 * Math.Pow(At(k, 2, 78), .7); Shine(add, n, n, (.5 + r * Math.Cos(a)) * n, (.5 + r * Math.Sin(a)) * n, .55 + .8 * Math.Pow(At(k, 3, 78), 3), .85 + .15 * At(k, 4, 78), .92, 1.1); } return Added(add, n, n);
        }

        // ---- the gold and blue star in the Swan
        public static byte[] Albireo() { const int n = PAIR; var add = new double[n * n * 3]; Shine(add, n, n, n * .44, n * .47, 7.0, 1.15, .70, .22); Shine(add, n, n, n * .44, n * .47, 3.4, .5, .9, 1.2); Shine(add, n, n, n * .625, n * .60, 4.6, .26, .58, 1.35); Shine(add, n, n, n * .625, n * .60, 2.2, 1.1, .8, .2); return Added(add, n, n); }

        // ---- the field of small stars: it goes on over its edges. White where nothing is
        public static byte[] Field()
        {
            const int n = FIELD; var px = new byte[n * n * 4]; for (int k = 0; k < px.Length; k += 4) px[k] = px[k + 1] = px[k + 2] = 255; for (int s = 0; s < 2500; s++)
            {
                double x = At(s, 1, 81) * n, y = At(s, 2, 81) * n, u = At(s, 3, 81), light = .16 + .84 * Math.Pow(u, 6), big = .62 + .95 * Math.Pow(u, 14), t = At(s, 4, 81), r = t < .3 ? .74 : 1, g = t < .3 ? .86 : t < .7 ? .97 : t < .9 ? .88 : .74, b = t < .3 ? 1 : t < .7 ? .95 : t < .9 ? .66 : .46; int far = (int)(big * 4 + 2);
                for (int j = (int)y - far; j <= (int)y + far; j++) for (int i = (int)x - far; i <= (int)x + far; i++) { double d2 = (i + .5 - x) * (i + .5 - x) + (j + .5 - y) * (j + .5 - y), a = light * (Math.Exp(-d2 / (big * big)) + .12 * Math.Exp(-Math.Sqrt(d2) / big)); int k = (((j % n + n) % n) * n + (i % n + n) % n) * 4; byte now = (byte)(255 * Math.Min(1, a)); if (now <= px[k + 3]) continue; px[k] = (byte)(255 * r); px[k + 1] = (byte)(255 * g); px[k + 2] = (byte)(255 * b); px[k + 3] = now; }
            }
            return px;
        }
        // the Milky Way over all of the sky, with its dark lanes
        public static byte[] Milky()
        {
            var px = new byte[BANDW * BANDH * 4]; for (int j = 0; j < BANDH; j++) for (int i = 0; i < BANDW; i++)
                {
                    double x = (i + .5) / BANDH, y = (j + .5) / BANDH, s = (y - .02 - x * .42) / 1.085, warp = Many(x * 3, y * 3, 91, 4) - .5, band = Math.Exp(-Math.Pow((s + .13 * warp) / .17, 2)), clouds = Many(x * 6 + 2, y * 6, 93, 5), lane = Math.Exp(-Math.Pow((s + .02 + .22 * (Many(x * 5, y * 5 + 7, 95, 4) - .5)) / .035, 2)), a = band * (.30 + 1.0 * clouds * clouds) * (1 - .72 * lane), t = Step(.2, .9, band * clouds * 1.5); Put(px, j * BANDW + i, .32 + .38 * t, .36 + .24 * t, .60 + .02 * t, a * .46);
                }
            return px;
        }
        // one bright star: a sharp middle, a soft light and four thin rays; its colour is given where it is drawn
        public static byte[] Spark()
        {
            const int n = SPARK; var px = new byte[n * n * 4]; for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { double x = Math.Abs((i + .5) * 2 / n - 1), y = Math.Abs((j + .5) * 2 / n - 1), r = Math.Sqrt(x * x + y * y), a = Math.Exp(-r * r / .0045) + .30 * Math.Exp(-r / .085) + .22 * Math.Exp(-y / .012) * Math.Exp(-x / .20) + .22 * Math.Exp(-x / .012) * Math.Exp(-y / .20); a *= 1 - Step(.70, 1, r); Put(px, j * n + i, 1, 1, 1, a); } return px;
        }

        // ---- round the ring: an old chart of the sky, thin gold lines on dark blue, drawn round the same middle; where the ring is it has a hole
        static readonly double[] NIGHT = { .0028, .0042, .0128 };
        public static byte[] Backdrop()
        {
            const int w = CHARTW, hi = CHARTH; var px = new byte[w * hi * 4]; var add = new double[w * hi * 3]; double Line(double d, double thick) => Math.Exp(-d * d / (thick * thick)); for (int s = 0; s < 260; s++) Shine(add, w, hi, At(s, 1, 111) * w, At(s, 2, 111) * hi, .55 + .9 * Math.Pow(At(s, 3, 111), 4), .30, .24, .13);
            // figures of stars: from point to point
            var figures = new List<double[]>(); for (int f = 0; f < 14; f++) { double x = (f % 7 < 3 ? .015 + .075 * (f % 7) : .76 + .062 * (f % 7 - 3)) * w + 20 * At(f, 1, 112), y = (f < 7 ? .22 : .70) * hi + (At(f, 2, 112) - .5) * .30 * hi, a = At(f, 3, 112) * 6.28; int n = 4 + (int)(At(f, 4, 112) * 3); Shine(add, w, hi, x, y, 1.5, .62, .46, .20); for (int k = 0; k < n; k++) { double l = 24 + 30 * At(f * 9 + k, 5, 112), x1 = x + l * Math.Cos(a), y1 = y + l * Math.Sin(a); figures.Add(new[] { x, y, x1, y1 }); Shine(add, w, hi, x1, y1, 1.5, .62, .46, .20); x = x1; y = y1; a += (At(f * 9 + k, 6, 112) - .5) * 2.4; } }
            foreach (var q in figures) { double lx = q[2] - q[0], ly = q[3] - q[1], l2 = lx * lx + ly * ly; for (int j = Math.Max(0, (int)Math.Min(q[1], q[3]) - 3); j <= Math.Min(hi - 1, (int)Math.Max(q[1], q[3]) + 3); j++) for (int i = Math.Max(0, (int)Math.Min(q[0], q[2]) - 3); i <= Math.Min(w - 1, (int)Math.Max(q[0], q[2]) + 3); i++) { double t = Math.Max(0, Math.Min(1, ((i + .5 - q[0]) * lx + (j + .5 - q[1]) * ly) / l2)), dx = i + .5 - q[0] - t * lx, dy = j + .5 - q[1] - t * ly, g = .055 * Line(Math.Sqrt(dx * dx + dy * dy), .8); int k = (j * w + i) * 3; add[k] += g; add[k + 1] += g * .72; add[k + 2] += g * .30; } }
            for (int j = 0; j < hi; j++) for (int i = 0; i < w; i++)
                {
                    double x = i + .5 - w / 2.0, y = j + .5 - hi / 2.0, one = hi / 2.0 / OVER, r = Math.Sqrt(x * x + y * y) / one, a = Math.Atan2(y, x) / RAD, gold = 0; if (r < .96) { Put(px, j * w + i, NIGHT[0], NIGHT[1], NIGHT[2], 0); continue; } foreach (double ring in new[] { 1.10, 1.125, 1.36, 1.62, 1.65, 1.95, 2.25 }) gold += .050 * Line((r - ring) * one, .80); if (r > 1.125) { double off = Math.Abs(a / 15 - Math.Round(a / 15)) * 15 * RAD * r * one; gold += .026 * Line(off, .75); }
                    if (r > 1.10 && r < 1.125 || r > 1.62 && r < 1.65) { double off = Math.Abs(a / 3 - Math.Round(a / 3)) * 3 * RAD * r * one; gold += .05 * Line(off, .9); } int at = j * w + i; double cloud = .75 + .9 * (Many(i / 120.0, j / 120.0, 113, 4) - .5) + .5 * Math.Exp(-Math.Pow((r - 1.0) / .55, 2)); cloud *= .35 + .65 * Step(.98, 1.10, r); int k = at * 3; Put(px, at, NIGHT[0] * cloud + gold + add[k], NIGHT[1] * cloud + gold * .72 + add[k + 1], NIGHT[2] * cloud + gold * .30 + add[k + 2], Step(.965, .980, r));
                }
            return px;
        }

        // ---- what one sees round it: the dark tube, the brass ring with its marks, the glass that darkens towards its edge. SEEN: the radius of the free glass (the half side is 1)
        public const double SEEN = .905;
        public static byte[] Rim()
        {
            const int n = RIM; var px = new byte[n * n * 4]; for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
                {
                    double x = (i + .5) * 2 / n - 1, y = (j + .5) * 2 / n - 1, r = Math.Sqrt(x * x + y * y), soft = 1.4 * 2 / n; if (r < SEEN) { double dim = Math.Pow(Step(.52, SEEN, r), 2) * .80, near = Step(SEEN - .018, SEEN, r); double shine = Math.Exp(-Math.Pow((r - .80) / .035, 2)) * Math.Pow(Math.Max(0, (-x + y) / 1.414 / Math.Max(.01, r)), 10) * .10; double a = Math.Max(dim, near); Put(px, j * n + i, shine * .30 / Math.Max(.05, a + shine), shine * .36 / Math.Max(.05, a + shine), shine * .45 / Math.Max(.05, a + shine), Math.Min(1, a + shine)); continue; }
                    double t = (r - SEEN) / (.985 - SEEN), a1 = 1 - Step(.985 - soft, .985 + soft, r), light = Math.Max(0, Math.Min(1, .5 + .5 * ((-x + y) / 1.41422 / r))), round = Math.Sin(Math.PI * Math.Max(0, Math.Min(1, t))), gold = .10 + .55 * Math.Pow(light, 1.6) * (.35 + .65 * round) + .75 * Math.Exp(-Math.Pow((t - .24) / .055, 2)) * Math.Pow(light, 3) + .35 * Math.Exp(-Math.Pow((t - .86) / .05, 2)) * Math.Pow(1 - light, 3), ang = Math.Atan2(y, x) / RAD, tick = Math.Abs(ang / 5 - Math.Round(ang / 5)) * 5 * RAD * r; bool tall = Math.Abs(ang / 30 - Math.Round(ang / 30)) * 6 < .5;
                    if (t > (tall ? .36 : .48) && t < .74) gold *= 1 - .72 * (1 - Step(.0022, .0040, tick)); gold *= .94 + .10 * Noise(ang * 3, r * 30, 97); gold *= Step(0, .05, t); Put(px, j * n + i, gold * .92, gold * .60, gold * .20, a1);
                }
            return px;
        }
    }
}
