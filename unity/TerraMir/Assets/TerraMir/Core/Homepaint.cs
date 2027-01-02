// Step U1293: the settlement as it greets the one who comes back (Runtime/WelcomePanel) and the one who comes for the first time (Runtime/HelloPanel): the picture of its stage (Core/Stagepaint) in the light of the hour, with lit
// windows at night, and neighbours who wave from the meadow in front.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Vista
    {
        public const int MORNING = 0, DAY = 1, EVENING = 2, NIGHT = 3, HOURS = 4;
        public static int HourOf(int clock) => clock < 5 || clock >= 22 ? NIGHT : clock < 11 ? MORNING : clock < 17 ? DAY : EVENING;
        public static string Greeting(int hour) => hour == MORNING ? "Доброе утро!" : hour == EVENING ? "Добрый вечер!" : hour == NIGHT ? "Звёздная ночь" : "Добрый день!";

        // stage 0–4: what the settlement has come to (after the feast 4); hour: the light; waves: with neighbours in front
        public static byte[] Home(int stage, int hour, bool waves, int w, int h, float round) { var v = new Vista(w, h); v.Homeward(Math.Max(0, Math.Min(4, stage)), hour); if (waves) v.Greeters(hour); v.Frame(); return v.Bytes(round); }
        List<(float x, float y, float s)> lamps;

        void Homeward(int stage, int hour)
        {
            float m = wide / 2, sea = 60; bool night = hour == NIGHT; if (night) lamps = new List<(float, float, float)>();
            if (hour == MORNING) Sky(sea, 0x8cc4e6, 0xffe3c0, 0x7fcfd0, 0x2f97a6); else if (hour == EVENING) Sky(sea, 0x7f86c0, 0xffc58a, 0xd99a8e, 0x3a6f96); else if (night) Sky(sea, 0x1c2450, 0x4a5f96, 0x35508a, 0x16244e); else Sky(sea, 0x9fd6ea, 0xfaf1d6, 0x57c3c6, 0x1f8799);
            if (night) { for (int n = 0; n < 70; n++) Disc(Dice(n, 31) * wide, Dice(n, 32) * 46, .35f + .4f * Dice(n, 33), .35f + .4f * Dice(n, 33), 0xfff6da, .95f - .010f * n); Disc(wide * .16f, 22, 26, 26, 0xdfe8ff, .30f, 26); Disc(wide * .16f, 22, 7.6f, 7.6f, 0xfff8e2); Disc(wide * .16f - 2, 20.4f, 1.6f, 1.2f, 0xe8dcc0, .8f); Disc(wide * .16f + 2.4f, 24, 1.2f, 1, 0xe8dcc0, .8f); for (int n = 0; n < 9; n++) Line(0xdfe8ff, .8f, .5f, wide * .16f - 7 + 2 * Dice(n, 35), sea + 3 + 3.4f * n, wide * .16f + 7 - 2 * Dice(n, 36), sea + 3 + 3.4f * n); }
            else { float sun = hour == MORNING ? wide * .17f : hour == EVENING ? wide * .84f : wide * .30f, high = hour == DAY ? 26 : 45; int halo = hour == DAY ? 0xfff2bf : hour == MORNING ? 0xffe2a4 : 0xffb469; Disc(sun, high, 40, 40, halo, .9f, 40); Disc(sun, high, 9.5f, 9.5f, hour == EVENING ? 0xffe7b0 : 0xfff8dc); for (int n = 0; n < 8; n++) Line(hour == EVENING ? 0xffd9a0 : 0xfff6cf, .9f, .6f, sun - 9 + 3 * Dice(n, 37), sea + 2 + 3.2f * n, sun + 9 - 3 * Dice(n, 38), sea + 2 + 3.2f * n); }
            float fair = night ? .16f : .85f; Cloud(wide * .43f, 12, .8f, fair); Cloud(wide * .64f, 15, .7f, fair * .9f); Cloud(wide * .74f, 26, .6f, fair * .8f); int far = night ? 0x33406f : hour == EVENING ? 0xa88aa6 : 0xa6cfca, mid = night ? 0x2b3763 : hour == EVENING ? 0x94789c : 0x93c3ba; Hill(wide * .06f, sea, 70, 8, far); Hill(wide * .26f, sea, 52, 11, mid); Hill(wide * .80f, sea, 80, 14, mid); Hill(wide * .97f, sea, 60, 9, far);
            Waves(sea, night ? 0x0f1a40 : 0x1b7485, night ? 0x8fa6dc : hour == EVENING ? 0xffe0c0 : 0xd9f5ee, .9f); var sky = new float[px.Length]; Array.Copy(px, sky, px.Length);
            if (stage == 0) Landing(m, sea); else if (stage == 1) First(m, sea); else if (stage == 2) Square(m, sea); else if (stage == 3) Harbour(m, sea); else Union(m, sea, false); Meadow(0x6fb13a, 0x9ad152, true); if (hour != NIGHT) foreach (var (gx, gy, s) in new[] { (wide * .17f, 27f, .8f), (wide * .215f, 21f, .6f), (wide * .70f, 17f, .7f) }) Gull(gx, gy, s);
            // the light of the hour lies on what stands there, not on the sky and the open sea, which have it already
            float r = hour == MORNING ? 1.02f : hour == EVENING ? 1.02f : .34f, g = hour == MORNING ? .95f : hour == EVENING ? .84f : .42f, b = hour == MORNING ? .88f : hour == EVENING ? .78f : .66f; if (hour != DAY) for (int o = 0; o < px.Length; o += 3) { float on = Near(8 * Math.Max(Math.Abs(px[o] - sky[o]), Math.Max(Math.Abs(px[o + 1] - sky[o + 1]), Math.Abs(px[o + 2] - sky[o + 2])))); if (on <= 0) continue; px[o] = Near(px[o] * (1 + (r - 1) * on)); px[o + 1] = Near(px[o + 1] * (1 + (g - 1) * on)); px[o + 2] = Near(px[o + 2] * (1 + (b - 1) * on) + (night ? .05f * on : 0)); }
            if (!night) return; foreach (var (x, y, s) in lamps) if (s < 0) { Disc(x, y, -15 * s, -13 * s, 0xffe9a0, .7f, -15 * s); foreach (int way in new[] { -1, 1 }) Disc(x - 34 * s * way, y, -32 * s, -3.4f * s, 0xfff0b8, .42f, -4 * s); Disc(x, y, -2.6f * s, -2.6f * s, 0xfffbe0); } else { Disc(x + .2f * s, y, 7.5f * s, 6.5f * s, 0xffc86a, .42f, 6.5f * s); Poly(0xffe9a0, .2f, x - 1.2f * s, y - 1.5f * s, x + 1.2f * s, y - 1.5f * s, x + 1.2f * s, y + 1.5f * s, x - 1.2f * s, y + 1.5f * s); } lamps = null; for (int n = 0; n < 16; n++) Disc(wide * Dice(n, 39), 84 + 9 * Dice(n, 40), 1.9f, 1.9f, 0xe9ff9a, .8f, 2);
        }
        // the first day: five people with their bundles on the sand, the boat, the hall among the trees
        void Landing(float m, float sea)
        {
            Disc(m, sea + 16, 170, 9, 0x8fe0d6, .6f, 6); Poly(0xf4dda6, 2, m - 168, 84, m + 168, 84, m + 138, 74, m - 138, 74); Soil(m - 116, m + 116, 64, 78); Soil(m - 88, m + 94, 53, 66); Soil(m - 30, m + 62, 42, 55); Hall(m + 16, 42.8f, .92f); Tree(m - 17, 42.6f, .8f); Fir(m + 47, 42.6f, .85f); Tree(m - 74, 53.6f, 1.05f); Tree(m - 56, 53.4f, .75f, 1); Bush(m - 41, 54, 1, true); Fir(m + 76, 53.6f, 1); Tree(m + 87, 53.4f, .7f); Bush(m + 67, 54, .9f); Tree(m - 104, 64.6f, 1.05f, 1); Bush(m - 86, 65, 1.1f, true); Tree(m + 104, 64.6f, 1); Bush(m + 86, 65, 1, true); Palm(m - 146, 78, 1.25f); Palm(m + 136, 77, 1.05f);
            Man(m - 126, 82, 1.35f, 0xc9483a, 0x6b3f1e, 1); Man(m - 112, 82.6f, 1.35f, 0x3f7fb0, 0xd8ae5c, 1, -1); Man(m + 108, 82, 1.35f, 0x4fa58c, 0x3a241a, 1, -1); Man(m + 122, 82.6f, 1.3f, SUNNY, 0xa8481f, 1); Man(m - 98, 81, 1.3f, 0xa8643c, 0xc8c4bc, 0); Poly(0xc98a4b, .6f, m - 140, 83, m - 134, 83, m - 134, 79, m - 140, 79); Line(0x8a5428, .6f, 1, m - 140, 81, m - 134, 81); Disc(m + 96, 81.6f, 2.8f, 2.4f, 0x8fb06a); Disc(m + 96, 79.4f, 1, .8f, 0x5b3719); Ship(m + 178, 80, .72f, 0xd9543c, -1);
        }
        // three neighbours and a dog on the meadow before the one who looks
        void Greeters(int hour)
        {
            int Lit(int c) => hour == NIGHT ? Darker(c, .62f) : hour == EVENING ? Mixed(c, 0xffb27a, .18f) : c; float x0 = wide * .075f, x1 = wide * .915f; void One(float x, float s, int cloth, int hair, int way) => Man(x, Rim(x) + 5, s, Lit(cloth), Lit(hair), 1, way);
            One(x0, 2.5f, 0xc9483a, 0x6b3f1e, 1); One(x0 + 17, 1.9f, SUNNY, 0x3a241a, 1); One(x1, 2.5f, 0x3f7fb0, 0xd8ae5c, -1); Hound(x1 - 20, Rim(x1 - 20) + 5, 1.1f, -1, Lit(0xfaf0dc), Lit(0x8a5a34)); if (hour != NIGHT) return; float l = x1 + 11, y = Rim(l) - 6; Disc(l, y, 13, 13, 0xffc86a, .5f, 13); Disc(l, y, 2.1f, 2.6f, 0xfff0b0); Line(0x5b3719, .8f, 1, l - 2.2f, y - 3.2f, l + 2.2f, y - 3.2f); Line(0x5b3719, .8f, 1, l - 2.2f, y + 3, l + 2.2f, y + 3);
        }
        static int Mixed(int a, int b, float q) { int c = 0; for (int s = 16; s >= 0; s -= 8) c |= (int)((a >> s & 255) * (1 - q) + (b >> s & 255) * q) << s; return c; }
        void Hound(float x, float foot, float s, int way, int coat, int patch)
        {
            float X(float a) => x + a * s * way; float Y(float b) => foot - b * s; Line(coat, 1.5f * s, 1, X(-5.4f), Y(7), X(-8), Y(9), X(-7.6f), Y(12)); Legs(x, foot, s, way, coat, Darker(coat, .84f), 1.8f, 3.6f, 4, 3.8f, 2, 4, 1.6f, -4, 4, -4.4f, -5.4f, 4, -6); Disc(X(-.6f), Y(6), 6 * s, 3 * s, coat); Disc(X(-2.4f), Y(7), 2.6f * s, 1.7f * s, patch); Disc(X(5), Y(10), 3.3f * s, 3 * s, coat); Disc(X(7.8f), Y(9), 1.9f * s, 1.4f * s, coat); Disc(X(9.2f), Y(9.5f), .8f * s, .65f * s, 0x2a1c14); Poly(patch, .6f * s, X(3.4f), Y(12.4f), X(5), Y(12), X(3.4f), Y(7.6f), X(2), Y(8.6f)); Disc(X(6.3f), Y(10.9f), .45f * s, .5f * s, 0x2a1c14); Line(0xe2673a, 1.1f * s, 1, X(2.6f), Y(8), X(4.6f), Y(7));
        }
        void Frame() { Line(0x7b4a24, 2.2f, 1, -5, 99.6f, wide + 5, 99.6f); Line(0xd9a769, .6f, .8f, -5, 98.3f, wide + 5, 98.3f); }
    }
}
