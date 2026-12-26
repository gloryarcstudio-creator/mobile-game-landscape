using System;

namespace TerraMir.Core
{
    // Step U903: the sky over a walk. The game is looked at from above, where no sky is in the picture, so behind the houses of a walk there was one even colour. Now there are clouds that drift, a sun that
    // sinks, a warm evening, stars and a sickle moon. The colours follow the hour and the weather as the mist's and the light's do (Core/Dusk, Core/Weather); here they are as the screen has them (sRGB).
    public static class Heaven
    {
        public const int W = 1024, H = 128, STARS = 420, GROUPS = 3;
        public const double TOP = 60, DRIFT = 1 / 2600.0;                      // how high the picture of the clouds goes, in degrees; what part of the round they go in a second

        static double Gold(double e) => 4 * e * (1 - e);
        static double Night(double e) => Evening.Sstep(.42, 1, e);
        static double[] Of(double r, double g, double b) => new[] { r, g, b };
        public static double[] Mix(double[] a, double[] b, double k) => new[] { a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k };
        static double[] Hour(double e, double[] day, double[] gold, double[] night) => Mix(Mix(day, gold, Gold(e)), night, Night(e));

        // the sky overhead; low: the mist's colour, wet and fog: how much of a rain and of a fog there is, 0 to 1
        public static double[] High(double e, double[] low, double wet, double fog) => Mix(Mix(Hour(e, Of(.27, .60, .93), Of(.36, .48, .80), Of(.055, .085, .25)), Mix(low, Of(.30, .36, .44), .45), wet * .85), low, fog * .9);
        // the clouds where the light falls on them and where it does not
        public static double[] Lit(double e, double wet) { var c = Hour(e, Of(1, 1, 1), Of(1, .83, .68), Of(.40, .47, .70)); return Mix(c, Of(c[0] * .66, c[1] * .70, c[2] * .74), wet); }
        public static double[] Dim(double e, double wet) { var c = Hour(e, Of(.70, .82, .94), Of(.72, .56, .68), Of(.13, .17, .36)); return Mix(c, Of(c[0] * .56, c[1] * .56, c[2] * .56), wet); }
        // step U908: how much the low clouds over the land take of these two: none by a fine day, when they are white
        public static double LowK(double e, double wet) => 1 - (1 - Math.Min(1, 1.15 * Gold(e))) * (1 - Night(e)) * (1 - .85 * wet);
        // the light round a low sun, and how strong it is
        public static double[] Glow(double e) => Mix(Of(1, .95, .80), Of(1, .60, .32), Math.Min(1, Gold(e) * 1.6));
        public static double GlowK(double e, double wet, double fog) => (.14 + .72 * Gold(e)) * (1 - Night(e)) * (1 - .8 * wet) * (1 - fog);
        // the mist on a walk: the evening warms it, or a grey strip would lie between the sea and the sky
        public static double[] Haze(double[] low, double e, double wet, double fog) => Mix(low, Glow(e), .34 * Gold(e) * (1 - Night(e)) * (1 - .8 * wet) * (1 - fog));
        // the sun until it is night, then the moon: which of them, and how much of it is there
        public static bool Moon(double e) => e > .7;
        public static double Disc(double e, double wet, double fog) => (Moon(e) ? Evening.Sstep(.72, .95, e) : 1) * (1 - wet) * (1 - .8 * fog);
        public static double[] DiscColour(double e) => Moon(e) ? Of(1, .97, .86) : Mix(Of(1, .99, .86), Of(1, .80, .45), Gold(e));
        // where it stands: over the same side as the light of the land comes from (Core/SunPath, way), but the sun as low as an evening's is, and then it goes down
        public static double[] Way(double[] way, double e)
        {
            double high = Math.Asin(TerraMath.Clamp(way[1], -1, 1)) * 180 / Math.PI, down = Evening.Sstep(.25, .68, e), to = (Moon(e) ? 17 + (high - 30) * .3 : 9 + (high - 30) * 1.3 * (1 - down) - 18 * down) * Math.PI / 180, l = Math.Sqrt(way[0] * way[0] + way[2] * way[2]);
            return new[] { way[0] / l * Math.Cos(to), Math.Sin(to), way[2] / l * Math.Cos(to) };
        }
        // step U905: how strong the light's path on the sea is: a low sun's, less of a high one's; the moon's
        public static double PathK(double e, double up, double wet, double fog) => Disc(e, wet, fog) * (Moon(e) ? .5 : (.25 + .75 * (1 - Evening.Sstep(.12, .6, up))) * Evening.Sstep(-.15, -.05, up));
        // step U940: only for an eye near the water: while the camera rose from a walk back over the island the glints under it were pale blots all over the sea
        public static double Near(double height) => 1 - Evening.Sstep(9, 16, height);
        // from which depth on a point is cloud, over how much more it grows dense, the thin clouds
        public static double[] Cover(double wet, double fog) => new[] { .40 - .30 * wet + .5 * fog, .10 + .25 * wet, .75 * (1 - wet) * (1 - fog) };
        public static double StarsK(double e, double wet, double fog) => Evening.Sstep(.62, .98, e) * (1 - wet) * (1 - fog);

        // rows of the picture: more of them near the horizon, where a walk looks
        public static double RowOf(double degrees) => Math.Sqrt(TerraMath.Clamp(degrees / TOP, 0, 1));
        public static double DegreesOf(double row) => row * row * TOP;

        struct Puff { public double A, E, R, Low, Tall; }

        // the picture of the clouds, four bytes a point, from the horizon up; it closes round
        public static byte[] Clouds(int seed = 903)
        {
            var rnd = new Random(seed); double R(double a, double b) => a + (b - a) * rnd.NextDouble(); var puffs = new System.Collections.Generic.List<Puff>();
            void Cloud(double a, double low, double wide, double r)
            {
                int n = (int)(wide / r * 1.5) + 3; double tall = r * R(1.7, 2.5);
                for (int k = 0; k < n; k++)
                {
                    double u = n == 1 ? .5 : (k + R(-.3, .3)) / (n - 1), hill = Math.Max(0, 1 - Math.Pow(Math.Abs(2 * u - 1), 1.7)), s = r * (.45 + .6 * hill) * R(.8, 1.2);
                    puffs.Add(new Puff { A = a + (u - .5) * wide, E = low + s * .45 + tall * hill * R(.1, .62), R = s, Low = low, Tall = tall + r });
                }
            }
            for (int k = 0; k < 24; k++) Cloud((k + R(.1, .9)) * 15, R(1.3, 4.2), R(5, 13), R(.8, 1.7));           // far away, over the horizon
            for (int k = 0; k < 13; k++) Cloud((k + R(.1, .9)) * 27.7, R(6.5, 13), R(13, 25), R(2.1, 3.6));
            for (int k = 0; k < 9; k++) Cloud((k + R(.1, .9)) * 40, R(20, 40), R(20, 38), R(3.6, 6.2));

            var depth = new double[W * H]; var light = new double[W * H]; var sum = new double[W * H];
            foreach (var p in puffs)
            {
                double reach = p.R * 1.6, thin = Math.Cos(p.E * Math.PI / 180); int from = (int)(RowOf(p.E - reach) * H), to = Math.Min(H - 1, (int)(RowOf(p.E + reach) * H) + 1), side = (int)(reach / thin / 360 * W) + 2, mid = (int)Math.Floor(p.A / 360 * W);
                for (int j = from; j <= to; j++)
                {
                    double e = DegreesOf((j + .5) / H), dy = e - p.E;
                    for (int q = -side; q <= side; q++)
                    {
                        double dx = ((mid + q + .5) / W * 360 - p.A) * thin, d = Math.Sqrt(dx * dx + dy * dy) / reach; if (d >= 1) continue;
                        double f = (1 - d) * TerraMath.Clamp((e - p.Low) / (p.R * .5) + .75, 0, 1); if (f <= 0) continue;
                        int c = j * W + ((mid + q) % W + W) % W; double w = f * f; w *= w; light[c] += w * TerraMath.Clamp(.30 + .42 * (e - p.Low) / p.Tall + .40 * dy / p.R - .10 * dx / p.R, 0, 1); sum[c] += w; if (f > depth[c]) depth[c] = f;
                    }
                }
            }
            var o = new byte[W * H * 4];
            for (int j = 0; j < H; j++)
            {
                double e = DegreesOf((j + .5) / H);
                for (int i = 0; i < W; i++)
                {
                    int c = j * W + i, at = c * 4; double rough = depth[c] > 0 ? (Noise(i, e * 4, 256, 4, 7) - .5) * .16 + (Noise(i, e * 9, 512, 2, 11) - .5) * .08 : 0;
                    double wisp = Noise(i, e * 1.1, 32, 32, 3) * .5 + Noise(i, e * 2.6, 64, 16, 5) * .3 + Noise(i, e * 6, 128, 8, 9) * .2;
                    o[at] = Byte(depth[c] > 0 ? depth[c] + rough * Math.Min(1, depth[c] * 5) : 0); o[at + 1] = Byte(sum[c] > 0 ? light[c] / sum[c] : .5); o[at + 2] = Byte(Evening.Sstep(.52, .80, wisp) * Evening.Sstep(9, 26, e)); o[at + 3] = 255;
                }
            }
            return o;
        }
        static byte Byte(double v) => (byte)Math.Floor(TerraMath.Clamp(v, 0, 1) * 255 + .5);

        // smooth noise, 0 to 1, that closes round after so many steps of so many points
        static double Noise(int i, double y, int round, int step, int seed)
        {
            double x = i / (double)step; int a = (int)x, b = (int)Math.Floor(y); double u = x - a, v = y - b; u *= u * (3 - 2 * u); v *= v * (3 - 2 * v);
            double At(int p, int q) { uint h = (uint)(p % round) * 374761393u + (uint)q * 668265263u + (uint)seed * 2246822519u; h = (h ^ h >> 13) * 1274126177u; return ((h ^ h >> 16) & 0xFFFF) / 65535.0; }
            double lo = At(a, b) + (At(a + 1, b) - At(a, b)) * u, hi = At(a, b + 1) + (At(a + 1, b + 1) - At(a, b + 1)) * u; return lo + (hi - lo) * v;
        }

        // the stars: the way to each (x, y, z), its size and its light; none where a cloud of the picture stands. The k-th belongs to the group k % GROUPS: the groups twinkle by turns
        public static double[][] Stars(byte[] clouds, int seed = 904)
        {
            var rnd = new Random(seed); var o = new double[STARS][];
            for (int k = 0; k < STARS;)
            {
                double u = rnd.NextDouble(), y = .035 + .93 * Math.Pow(rnd.NextDouble(), 1.5), e = Math.Asin(y) * 180 / Math.PI, big = Math.Pow(rnd.NextDouble(), 5);
                if (e < TOP && clouds[((int)(RowOf(e) * (H - 1)) * W + (int)(u * W)) * 4] > 60) continue;
                double a = u * 2 * Math.PI, r = Math.Sqrt(1 - y * y); o[k++] = new[] { Math.Sin(a) * r, y, Math.Cos(a) * r, .0022 + .0034 * big, (.45 + .55 * big) * Math.Min(1, y * 7) };
            }
            return o;
        }
    }
}
