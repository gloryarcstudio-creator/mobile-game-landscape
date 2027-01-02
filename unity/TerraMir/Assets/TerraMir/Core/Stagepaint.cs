// Step U1291: the pictures of the sheet that tells of a new stage (Runtime/StagePanel). One for each: the first neighbours at a fire, the square with its hall, the harbour, the union of the islands, and the feast in the evening with its
// fireworks: the settlement on them grows as the player's does. Painted like the strait at the head of other sheets (Core/Vista), in hundredths of the height. Also the ribbon with the name of the stage, the medals of the way and what flutters down.
using System;

namespace TerraMir.Core
{
    public sealed partial class Vista
    {
        public const int SCENES = 5; const int WOOD = 0x8a5428, DARK = 0x5b3719, CREAM = 0xfdf3dc, CORAL = 0xe2673a, TEALED = 0x2c8f96, SUNNY = 0xf0c050;
        // stage 1…4, and 5: the feast; round: how round its upper corners are, in pixels
        public static byte[] Scene(int stage, int w, int h, float round)
        {
            var v = new Vista(w, h); v.Stages(Math.Max(1, Math.Min(SCENES, stage))); return v.Bytes(round);
        }
        byte[] Bytes(float round)
        {
            var o = new byte[w * h * 4]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                int from = (y * w + x) * 3, to = ((h - 1 - y) * w + x) * 4; for (int i = 0; i < 3; i++) o[to + i] = (byte)(Near(px[from + i]) * 255 + .5f);
                float cx = Math.Max(round - x - .5f, x + .5f - w + round), cy = round - y - .5f, a = 1; if (cx > 0 && cy > 0) a = Near(round - (float)Math.Sqrt(cx * cx + cy * cy) + .5f); o[to + 3] = (byte)(a * 255 + .5f);
            }
            return o;
        }
        // a thing by itself, clear round it: painted once over black and once over white
        static byte[] Alone(int w, int h, Action<Vista> paint)
        {
            var a = new Vista(w, h); var b = new Vista(w, h); for (int q = 0; q < b.px.Length; q++) b.px[q] = 1; paint(a); paint(b); var o = new byte[w * h * 4]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                int from = (y * w + x) * 3, to = ((h - 1 - y) * w + x) * 4; float on = 1 - ((b.px[from] - a.px[from]) + (b.px[from + 1] - a.px[from + 1]) + (b.px[from + 2] - a.px[from + 2])) / 3; for (int i = 0; i < 3; i++) o[to + i] = (byte)(Near(on > .002f ? a.px[from + i] / on : 1) * 255 + .5f); o[to + 3] = (byte)(Near(on) * 255 + .5f);
            }
            return o;
        }

        // ---- the sky, the sea and what is far off
        void Sky(float sea, int high, int low, int near, int deep)
        {
            for (int y = 0; y < h; y++)
            {
                float t = (y + .5f) / k; bool sky = t < sea; float u = sky ? t / sea : (t - sea) / (100 - sea); int a = sky ? high : near, b = sky ? low : deep;
                for (int x = 0; x < w; x++) { int at = (y * w + x) * 3; for (int i = 0; i < 3; i++) { int s = 16 - 8 * i; float p = (a >> s & 255) / 255f, q = (b >> s & 255) / 255f; px[at + i] = p + (q - p) * (sky ? u * u : u); } }
            }
        }
        void Waves(float sea, int dark, int light, float on) { for (int n = 0; n < (int)(wide / 7); n++) { float x = Dice(n, 1) * wide, y = sea + 3 + Dice(n, 2) * (96 - sea), far = (y - sea) / (100 - sea), l = (2 + 5 * Dice(n, 3)) * (.5f + far); Line(n % 3 == 0 ? dark : light, .5f + .6f * far, n % 3 == 0 ? .28f * on : .42f * on, x - l, y, x, y - .5f, x + l, y); } }

        // ---- what stands on the islands
        void Soil(float x0, float x1, float top, float foot) { Poly(0xf4dda6, 2, x0 - 9, foot + .6f, x1 + 9, foot + .6f, x1 + 4, foot - 2.4f, x0 - 4, foot - 2.4f); Terrace(x0, x1, top, foot); }
        void Bush(float x, float foot, float s, bool flowers = false) { Disc(x, foot - 1.8f * s, 4 * s, 2.5f * s, 0x4f8a2c); Disc(x - .6f * s, foot - 2.5f * s, 3.2f * s, 2 * s, 0x74b53a); Disc(x - 1.3f * s, foot - 3.2f * s, 1.5f * s, .9f * s, 0xa9d95a, .9f); if (flowers) for (int n = 0; n < 5; n++) Disc(x + (-2.8f + 1.3f * n) * s, foot - (1.6f + 1.5f * Dice(n, 7)) * s, .55f * s, .55f * s, n % 2 == 0 ? 0xff8fa3 : 0xfff4d8); }
        void Tent(float x, float foot, float s, int cloth, int shade) { Poly(cloth, .4f, x - 8 * s, foot, x + 8 * s, foot, x, foot - 11 * s); Poly(shade, .3f, x + 1.6f * s, foot, x + 8 * s, foot, x, foot - 11 * s); Poly(DARK, .2f, x - 2.6f * s, foot, x + 1.4f * s, foot, x - .2f * s, foot - 7 * s); Poly(CREAM, .2f, x - 2.6f * s, foot, x - 1.2f * s, foot, x - .2f * s, foot - 7 * s); Line(WOOD, .8f * s, 1, x - 1.2f * s, foot - 12.6f * s, x + .2f * s, foot - 10.6f * s); Line(WOOD, .8f * s, 1, x + 1.2f * s, foot - 12.6f * s, x - .2f * s, foot - 10.6f * s); }
        void Fire(float x, float foot, float s, float glow = .55f)
        {
            Disc(x, foot - 4 * s, 15 * s, 11 * s, 0xffc35a, glow, 11 * s); foreach (int way in new[] { -1, 1 }) Line(0x6b3f1e, 1.7f * s, 1, x - 4.6f * s * way, foot - .2f, x + 3.8f * s * way, foot - 2.4f * s); for (int n = 0; n < 7; n++) Disc(x + (-5.4f + 1.8f * n) * s, foot + .5f * s + (n % 2) * .3f, 1 * s, .7f * s, n % 2 == 0 ? 0x9aa0a0 : 0x7f8788);
            Poly(0xf2683c, 1.3f * s, x - 2.6f * s, foot - 2.4f * s, x + 2.6f * s, foot - 2.4f * s, x + .6f * s, foot - 9.5f * s); Poly(0xffb03a, 1 * s, x - 1.7f * s, foot - 2.4f * s, x + 1.7f * s, foot - 2.4f * s, x - .3f * s, foot - 7 * s); Poly(0xfff0a8, .6f * s, x - .8f * s, foot - 2.4f * s, x + .8f * s, foot - 2.4f * s, x, foot - 4.6f * s);
        }
        // somebody: a round head, clothes of one colour; arm: 0 down, 1 up; looks to the right (1) or to the left (−1)
        void Man(float x, float foot, float s, int cloth, int hair, float arm = 0, int way = 1)
        {
            Line(0x4a5a78, 1.15f * s, 1, x - .9f * s, foot, x - .8f * s, foot - 2.2f * s); Line(0x4a5a78, 1.15f * s, 1, x + .9f * s, foot, x + .8f * s, foot - 2.2f * s); Poly(cloth, .8f * s, x - 1.5f * s, foot - 2.2f * s, x + 1.5f * s, foot - 2.2f * s, x + 1 * s, foot - 5.6f * s, x - 1 * s, foot - 5.6f * s);
            Line(cloth, 1.15f * s, 1, x + 1.4f * s * way, foot - 5.3f * s, x + (1.4f + 1.9f) * s * way, foot - (3.4f + 4.6f * arm) * s); Disc(x + 3.3f * s * way, foot - (3.4f + 4.6f * arm) * s, .65f * s, .65f * s, 0xf3c9a0); if (arm > .5f) { Line(cloth, 1.15f * s, 1, x - 1.4f * s * way, foot - 5.3f * s, x - 2.8f * s * way, foot - 7.4f * s); Disc(x - 2.9f * s * way, foot - 7.5f * s, .6f * s, .6f * s, 0xf3c9a0); }
            Disc(x, foot - 8.2f * s, 2.25f * s, 2.3f * s, hair); Disc(x + .55f * s * way, foot - 7.8f * s, 1.75f * s, 1.75f * s, 0xf3c9a0); Disc(x - .2f * s * way, foot - 9.5f * s, 2 * s, 1 * s, hair); Disc(x + 1.2f * s * way, foot - 8 * s, .26f * s, .34f * s, 0x3a2a20);
        }
        void Stall(float x, float foot, float s, int cloth)
        {
            Poly(0xb97844, .2f, x - 7.5f * s, foot, x + 7.5f * s, foot, x + 7.5f * s, foot - 3.6f * s, x - 7.5f * s, foot - 3.6f * s); Poly(0x9c5f35, .1f, x - 7.5f * s, foot, x + 7.5f * s, foot, x + 7.5f * s, foot - 1.1f * s, x - 7.5f * s, foot - 1.1f * s); for (int n = 0; n < 6; n++) Disc(x + (-5.9f + 2.3f * n) * s, foot - 4.3f * s, 1.15f * s, 1 * s, n % 3 == 0 ? 0xe2573a : n % 3 == 1 ? 0xf3b93c : 0x79b43c); foreach (int q in new[] { -1, 1 }) Line(WOOD, .9f * s, 1, x + 7 * s * q, foot, x + 7 * s * q, foot - 11.5f * s);
            for (int n = 0; n < 6; n++) { float a = x + (-8.4f + 2.8f * n) * s, b = a + 2.8f * s, c = x + (a - x) * .78f, d = x + (b - x) * .78f; Poly(n % 2 == 0 ? cloth : CREAM, .15f, a, foot - 10 * s, b, foot - 10 * s, d, foot - 13.6f * s, c, foot - 13.6f * s); Disc((a + b) / 2, foot - 10 * s, 1.4f * s, 1 * s, n % 2 == 0 ? cloth : CREAM); }
        }
        // the hall: two storeys and a tower with a clock
        void Hall(float x, float foot, float s)
        {
            House(x, foot, 1.35f * s, 0x2f9a97, CORAL, 0x237b7c); float y = foot - 19 * s; Poly(CREAM, .2f, x - 4 * s, y + 2, x + 4 * s, y + 2, x + 4 * s, y - 9 * s, x - 4 * s, y - 9 * s); Poly(0xe2d2b0, .1f, x + 1.4f * s, y + 2, x + 4 * s, y + 2, x + 4 * s, y - 9 * s, x + 1.4f * s, y - 9 * s); Disc(x - .4f * s, y - 4.6f * s, 2.5f * s, 2.5f * s, WOOD); Disc(x - .4f * s, y - 4.6f * s, 1.95f * s, 1.95f * s, 0xfffbec); Line(DARK, .45f * s, 1, x - .4f * s, y - 4.6f * s, x - .4f * s, y - 6 * s); Line(DARK, .45f * s, 1, x - .4f * s, y - 4.6f * s, x + .7f * s, y - 4.1f * s);
            Poly(TEALED, .5f, x - 5.4f * s, y - 8.8f * s, x + 5.4f * s, y - 8.8f * s, x, y - 15.5f * s); Line(WOOD, .7f * s, 1, x, y - 15 * s, x, y - 21 * s); Poly(SUNNY, .2f, x + .3f * s, y - 21 * s, x + .3f * s, y - 17.4f * s, x + 6 * s, y - 19.2f * s);
        }
        void Beam(float x, float foot, float s)      // the lighthouse
        {
            lamps?.Add((x, foot - 30.8f * s, -s));
            Poly(0xf7f0e2, .3f, x - 5 * s, foot, x + 5 * s, foot, x + 3.2f * s, foot - 28 * s, x - 3.2f * s, foot - 28 * s); foreach (float at in new[] { 4f, 15f }) { float a = 5 - 1.8f * at / 28, b = 5 - 1.8f * (at + 6.5f) / 28; Poly(0xcf4331, .1f, x - a * s, foot - at * s, x + a * s, foot - at * s, x + b * s, foot - (at + 6.5f) * s, x - b * s, foot - (at + 6.5f) * s); Poly(0xa93526, .1f, x + a * .35f * s, foot - at * s, x + a * s, foot - at * s, x + b * s, foot - (at + 6.5f) * s, x + b * .35f * s, foot - (at + 6.5f) * s); }
            Disc(x, foot - 31.4f * s, 8 * s, 8 * s, 0xfff0a8, .7f, 8 * s); Poly(0xffe48a, .2f, x - 2.4f * s, foot - 28.6f * s, x + 2.4f * s, foot - 28.6f * s, x + 2.4f * s, foot - 33 * s, x - 2.4f * s, foot - 33 * s); Line(0x7b4a24, 1.2f * s, 1, x - 4.6f * s, foot - 28 * s, x + 4.6f * s, foot - 28 * s); Poly(0xcf4331, .5f, x - 3.6f * s, foot - 33 * s, x + 3.6f * s, foot - 33 * s, x, foot - 37.6f * s);
        }
        void Ship(float x, float y, float s, int stripe, int way = 1, bool dusk = false)
        {
            float X(float a) => x + a * s * way; float Y(float b) => y + b * s; int sail = dusk ? 0xd9c8c8 : CREAM, jib = dusk ? 0xc4b2b8 : 0xf0dfba; Disc(x, Y(4.6f), 21 * s, 2 * s, 0x17697a, dusk ? .6f : .45f, 3 * s); Line(0x6b4522, 1.4f * s, 1, X(1), y, X(1), Y(-34)); Poly(sail, .6f * s, X(-1), Y(-32), X(-1), Y(-6), X(-17), Y(-6)); Poly(stripe, 0, X(-1), Y(-24.5f), X(-1), Y(-18.5f), X(-9), Y(-18.5f), X(-5.4f), Y(-24.5f)); Poly(stripe, 0, X(-1), Y(-12.5f), X(-1), Y(-6.5f), X(-16.4f), Y(-6.5f), X(-12.8f), Y(-12.5f)); Poly(jib, .6f * s, X(3.4f), Y(-28), X(3.4f), Y(-6), X(14), Y(-6));
            Poly(stripe, .2f * s, X(1.4f), Y(-34), X(1.4f), Y(-31), X(8), Y(-32.8f)); Poly(0x8a4f26, 1 * s, X(-19), Y(-3), X(19), Y(-3), X(13), Y(4), X(-14), Y(4)); Line(0xc98a4b, 1.2f * s, 1, X(-19), Y(-3), X(19.4f), Y(-3)); Line(dusk ? 0xa9b6d8 : 0xe9fbf6, 1.1f * s, .8f, X(-24), Y(5.2f), X(-8), Y(4.4f), X(6), Y(5.2f), X(24), Y(4.6f));
        }
        // small flags on a cord that sags
        void Flags(float x0, float y0, float x1, float y1, float sag, float s = 1)
        {
            int n = Math.Max(4, (int)(Math.Abs(x1 - x0) / (4.4f * s))); float X(float t) => x0 + (x1 - x0) * t; float Y(float t) => y0 + (y1 - y0) * t + 4 * sag * t * (1 - t); for (int q = 0; q < n; q++) { float a = q / (float)n, b = (q + 1f) / n; Line(0x7b5a3a, .45f * s, .9f, X(a), Y(a), X(b), Y(b)); }
            int[] c = { CORAL, SUNNY, TEALED, CREAM, 0x79b43c }; for (int q = 0; q < n; q++) { float t = (q + .5f) / n, x = X(t), y = Y(t); Poly(c[q % c.Length], .15f * s, x - 1.5f * s, y, x + 1.5f * s, y, x, y + 3.6f * s); }
        }
        void Mast(float x, float foot, float high, float s = 1) { Line(WOOD, 1.1f * s, 1, x, foot, x, foot - high); Disc(x, foot - high, 1.1f * s, 1.1f * s, SUNNY); }
        void Palm(float x, float foot, float s) { float qx = x + 3 * s, qy = foot - 15 * s; Line(0x8a5c30, 1.6f * s, 1, x, foot, x + 1.4f * s, foot - 8 * s, qx, qy); for (int n = 0; n < 7; n++) { double a = (-200 + 36 * n) * Math.PI / 180; float ex = qx + 9 * s * (float)Math.Cos(a), ey = qy + 6 * s * (float)Math.Sin(a) + 1.6f * s; Line(n % 2 == 0 ? 0x5fa838 : 0x86c94c, 1.7f * s, 1, qx, qy, (qx + ex) / 2, (qy + ey) / 2 - 2 * s, ex, ey + 1.6f * s); } }
        void Gull(float x, float y, float s) => Line(0x5d7f86, 1.1f * s, .9f, x - 5 * s, y - 1.8f * s, x - 2 * s, y - 2.6f * s, x, y, x + 2 * s, y - 2.6f * s, x + 5 * s, y - 1.6f * s);
        // the meadow the one who looks stands on: hidden in the middle behind the ribbon
        void Meadow(int grass, int light, bool flowers)
        {
            Fill(0, 84, wide, 100, grass, 1, 0, (x, y) => 92 - 5.5f * (float)Math.Cos((x / wide - .5f) * 2 * Math.PI + Math.PI) - 1.2f * (float)Math.Sin(x * .11f) - y); for (int n = 0; n < (int)(wide / 2.6f); n++) { float x = n * 2.6f + 2 * Dice(n, 5), e = 92 - 5.5f * (float)Math.Cos((x / wide - .5f) * 2 * Math.PI + Math.PI) - 1.2f * (float)Math.Sin(x * .11f), l = 2.2f + 2.6f * Dice(n, 6); Line(n % 3 == 0 ? light : grass, .9f, 1, x, e + 1.5f, x + 1.4f * (Dice(n, 8) - .5f), e - l); }
            if (flowers) for (int n = 0; n < (int)(wide / 9); n++) { float x = n * 9 + 7 * Dice(n, 11), e = 92 - 5.5f * (float)Math.Cos((x / wide - .5f) * 2 * Math.PI + Math.PI), y = e - .5f + 4.5f * Dice(n, 12); int c = n % 4 == 0 ? 0xff8fa3 : n % 4 == 1 ? 0xfff4d8 : n % 4 == 2 ? 0xffd24a : 0xa88be0; for (int q = 0; q < 5; q++) { double a = q * Math.PI * .4 + n; Disc(x + .95f * (float)Math.Cos(a), y + .85f * (float)Math.Sin(a), .8f, .72f, c); } Disc(x, y, .6f, .55f, c == 0xffd24a ? 0xb97a2a : 0xffc93c); }
        }
        // a star of sparks in the evening sky
        void Burst(float x, float y, float r, int c, int seed) { Disc(x, y, r * .9f, r * .9f, c, .22f, r * .9f); const int RAYS = 18; for (int n = 0; n < RAYS; n++) { double a = 2 * Math.PI * (n + .35 * Dice(n, seed)) / RAYS; float l = r * (.78f + .26f * Dice(n, seed + 1)), co = (float)Math.Cos(a), si = (float)Math.Sin(a); Line(c, .55f, .75f, x + co * r * .24f, y + si * r * .24f, x + co * l, y + si * l + r * .05f); Disc(x + co * l, y + si * l + r * .05f, .95f, .95f, 0xffffff, .9f); Disc(x + co * l * .62f, y + si * l * .62f, .55f, .55f, c); } Disc(x, y, r * .12f, r * .12f, 0xffffff, .9f, r * .1f); }

        // ---- the five pictures; m: the middle
        void Stages(int stage, int hour = DAY)
        {
            if (hour != DAY || stage == 0) { Homeward(stage, hour); return; } bool dusk = stage == SCENES; float m = wide / 2, sea = 60; if (dusk) Sky(sea, 0x2b2f63, 0xc98aa2, 0x4a5f9a, 0x1d2a5c); else Sky(sea, 0x9fd6ea, 0xfaf1d6, 0x57c3c6, 0x1f8799);
            if (dusk) { for (int n = 0; n < 60; n++) Disc(Dice(n, 31) * wide, Dice(n, 32) * 40, .35f + .35f * Dice(n, 33), .35f + .35f * Dice(n, 33), 0xfff6da, .9f - .012f * n); Disc(wide * .085f, 20, 22, 22, 0xf6e7c0, .25f, 22); Disc(wide * .085f, 20, 6.4f, 6.4f, 0xfff4d6); Disc(wide * .085f - 1.8f, 18.6f, 1.3f, 1, 0xe6d6ae, .7f); Disc(wide * .085f + 2.1f, 21.6f, 1, .8f, 0xe6d6ae, .7f); }
            else { float sun = stage == 1 ? wide * .30f : stage == 2 ? wide * .74f : stage == 3 ? wide * .36f : wide * .5f; Disc(sun, 30, 32, 32, 0xfff2bf, .85f, 32); Disc(sun, 30, 9, 9, 0xfff8dc); Cloud(wide * .11f, 15, .95f, .85f); Cloud(wide * .58f, 10, .7f, .8f); Cloud(wide * .86f, 27, .85f, .8f); Cloud(wide * .33f, 20, .55f, .6f); Disc(sun, sea + 1.5f, 24, 2.6f, 0xfff6cf, .5f, 5); }
            int far = dusk ? 0x4d5388 : 0xa6cfca, mid = dusk ? 0x3f467c : 0x93c3ba; Hill(wide * .06f, sea, 70, 8, far); Hill(wide * .26f, sea, 52, 11, mid); Hill(wide * .80f, sea, 80, 14, mid); Hill(wide * .97f, sea, 60, 9, far); Waves(sea, dusk ? 0x141d48 : 0x1b7485, dusk ? 0x9fb0e0 : 0xd9f5ee, 1);
            if (stage == 1) First(m, sea); else if (stage == 2) Square(m, sea); else if (stage == 3) Harbour(m, sea); else Union(m, sea, dusk); if (dusk) Meadow(0x23404a, 0x35585a, false); else Meadow(0x6fb13a, 0x9ad152, true);
            if (!dusk) foreach (var (gx, gy, s) in new[] { (wide * .17f, 31f, .8f), (wide * .215f, 25f, .6f), (wide * .70f, 19f, .7f) }) Gull(gx, gy, s); Line(dusk ? 0x4a2f22 : 0x7b4a24, 2.2f, 1, -5, 99.6f, wide + 5, 99.6f); Line(0xd9a769, .6f, .8f, -5, 98.3f, wide + 5, 98.3f);
        }
        // the first neighbours: two houses, a tent, a fire, and a boat that lands
        void First(float m, float sea)
        {
            Disc(m, sea + 14, 118, 9, 0x8fe0d6, .6f, 6); Soil(m - 96, m + 96, 64, 79); Soil(m + 14, m + 84, 52, 66); Fir(m + 78, 52.6f, .85f); Tree(m + 24, 52.6f, .9f); House(m + 50, 52.8f, 1, SUNNY, TEALED, 0xd39c36); Bush(m + 68, 53, .9f, true); Tree(m - 88, 64.6f, 1.05f); Tree(m - 74, 64.4f, .75f, 1); House(m - 52, 64.8f, 1.05f, 0xe07a5c, TEALED, 0xbe5d42); Bush(m - 34, 65, .8f, true); Tent(m + 74, 65.6f, 1, CREAM, 0xe3d2ab); Bush(m + 88, 65.4f, .9f);
            Fire(m + 14, 66, 1.05f); Man(m - 2, 66.2f, 1.05f, 0xc9483a, 0x6b3f1e, 1); Man(m + 29, 66.2f, 1.05f, 0x3f7fb0, 0xd8ae5c, 1, -1); Man(m - 14, 66.4f, .8f, SUNNY, 0x3a241a, 0); Man(m + 41, 66.4f, 1, 0x4fa58c, 0xc8c4bc, 0, -1); Ship(m - 138, 78, .78f, 0xd9543c); Palm(m + 104, 79, .9f); for (int n = 0; n < 3; n++) Poly(n == 1 ? 0xc98a4b : 0xb97844, .3f, m - 96 + 7 * n, 80, m - 91 + 7 * n, 80, m - 91 + 7 * n, 75.6f, m - 96 + 7 * n, 75.6f);
        }
        // the square: the hall, two stalls, flags from post to post
        void Square(float m, float sea)
        {
            Disc(m, sea + 14, 160, 9, 0x8fe0d6, .6f, 6); Soil(m - 138, m + 138, 64, 79); Soil(m - 124, m + 128, 51, 66); foreach (var (x, s, wall, roof, shade) in new[] { (-104f, .8f, SUNNY, CORAL, 0xd39c36), (-74f, .86f, 0xe07a5c, TEALED, 0xbe5d42), (74f, .86f, SUNNY, TEALED, 0xd39c36), (106f, .8f, 0x2f9a97, CORAL, 0x237b7c) }) House(m + x, 51.8f, s, wall, roof, shade); Tree(m - 118, 51.6f, .7f); Tree(m - 89, 51.6f, .6f, 1); Fir(m + 90, 51.6f, .7f); Tree(m + 120, 51.4f, .7f); Tree(m - 54, 51.6f, .75f); Fir(m + 54, 51.6f, .75f);
            Poly(0xd8c49a, 1.5f, m - 62, 67.4f, m + 62, 67.4f, m + 78, 73, m - 78, 73); for (int n = 0; n < 22; n++) Disc(m - 66 + 6.3f * n + 2 * Dice(n, 41), 68.6f + 3.2f * Dice(n, 42), 1.9f, .7f, n % 2 == 0 ? 0xc4ad80 : 0xe8d8b2); Hall(m, 67, 1.16f); Mast(m - 62, 68, 27); Mast(m + 62, 68, 27); Flags(m - 62, 41.5f, m - 6, 34, 5); Flags(m + 6, 34, m + 62, 41.5f, 5); Stall(m - 42, 70.6f, .98f, CORAL); Stall(m + 42, 70.6f, .98f, TEALED);
            Man(m - 24, 72, 1, 0x3f7fb0, 0x6b3f1e, 1); Man(m - 16, 72.4f, .78f, SUNNY, 0xa8481f, 1, -1); Man(m + 21, 72, 1, 0xc9483a, 0xd8ae5c, 1, -1); Man(m + 58, 72.4f, 1, 0x4fa58c, 0x3a241a, 0, -1); Man(m - 62, 72.4f, 1, 0xa8643c, 0xc8c4bc, 0); Bush(m - 84, 65.4f, 1, true); Bush(m + 86, 65.4f, 1, true); Tree(m - 124, 65, .95f); Tree(m + 124, 65, .95f); House(m - 104, 65.2f, .95f, 0xe07a5c, CORAL, 0xbe5d42); House(m + 104, 65.2f, .95f, SUNNY, TEALED, 0xd39c36); Ship(m - 176, 76, .6f, TEALED); Ship(m + 178, 74, .5f, 0xd9543c, -1);
        }
        // the harbour: a pier, ships that leave, the lighthouse
        void Harbour(float m, float sea)
        {
            Ship(m + 30, 64.5f, .42f, TEALED, -1); Disc(m + 120, sea + 10, 90, 8, 0x8fe0d6, .6f, 6); Soil(m + 66, m + 196, 60, 76); Soil(m + 92, m + 190, 47, 62); House(m + 108, 47.8f, .84f, SUNNY, CORAL, 0xd39c36); Tree(m + 124, 47.6f, .75f); House(m + 142, 47.8f, .9f, 0x2f9a97, CORAL, 0x237b7c); Fir(m + 160, 47.6f, .8f); House(m + 177, 47.8f, .8f, 0xe07a5c, TEALED, 0xbe5d42); House(m + 120, 61, 1, 0xe07a5c, TEALED, 0xbe5d42); Stall(m + 148, 61.2f, .9f, TEALED); Tree(m + 172, 60.8f, .9f); Beam(m + 76, 61, .98f); Bush(m + 92, 61, .9f, true); Man(m + 101, 62, .95f, 0x3f7fb0, 0x6b3f1e, 1, -1); Man(m + 134, 62, .78f, SUNNY, 0x3a241a, 1);
            Disc(m - 130, sea + 12, 76, 8, 0x8fe0d6, .6f, 6); Soil(m - 196, m - 84, 60, 78); Soil(m - 190, m - 124, 47, 62); Hall(m - 158, 47.9f, .92f); Tree(m - 184, 47.6f, .8f); Fir(m - 132, 47.6f, .8f); House(m - 176, 61, 1, SUNNY, TEALED, 0xd39c36); House(m - 144, 61, .95f, 0x2f9a97, CORAL, 0x237b7c); Tree(m - 120, 60.8f, .8f); Man(m - 106, 61.6f, .95f, 0xc9483a, 0xd8ae5c, 1);
            for (int n = 0; n < 7; n++) Line(0x6b4522, 1.5f, 1, m - 92 + 11 * n, 66, m - 92 + 11 * n, 75.5f); Poly(0xb97844, .5f, m - 98, 67.4f, m - 20, 67.4f, m - 20, 64.6f, m - 98, 64.6f); Line(0xd9a769, .9f, 1, m - 98, 64.8f, m - 20, 64.8f); for (int n = 0; n < 15; n++) Line(0x8a5428, .4f, .8f, m - 95 + 5.2f * n, 65.2f, m - 95 + 5.2f * n, 67.2f); foreach (var (x, c) in new[] { (-84f, 0xc98a4b), (-77f, 0xb97844) }) Poly(c, .3f, m + x - 3, 64.6f, m + x + 3, 64.6f, m + x + 3, 59.4f, m + x - 3, 59.4f); Poly(0xc98a4b, .3f, m - 83.5f, 59.4f, m - 78, 59.4f, m - 78, 54.8f, m - 83.5f, 54.8f); Man(m - 62, 64.6f, 1, 0x4fa58c, 0x3a241a, 1); Man(m - 50, 64.6f, .8f, SUNNY, 0xa8481f, 1); Mast(m - 24, 64.6f, 13); Flags(m - 84, 47, m - 24, 52, 4, .9f); Mast(m - 84, 60, 13);
            Ship(m + 2, 76, .98f, 0xd9543c); Ship(m - 222 + 14, 79, .5f, SUNNY, 1);
        }
        // the union: an island with the hall, others round it, each with its flag, ships from one to the other; in the evening with lights and fireworks
        void Union(float m, float sea, bool dusk)
        {
            void Isle(float x, float y, float s, int flag, int kind)
            {
                Disc(x, y + 1, 34 * s, 4.4f * s, dusk ? 0x6f86c0 : 0x8fe0d6, .6f, 4); Soil(x - 24 * s, x + 24 * s, y - 9 * s, y); if (kind == 0) { Palm(x - 17 * s, y - 8.6f * s, .8f * s); House(x + 2 * s, y - 8.6f * s, .8f * s, SUNNY, CORAL, 0xd39c36); } else if (kind == 1) { Fir(x - 15 * s, y - 8.6f * s, .8f * s); Fir(x - 6 * s, y - 8.6f * s, .6f * s); House(x + 6 * s, y - 8.6f * s, .74f * s, 0xe07a5c, TEALED, 0xbe5d42); } else if (kind == 2) { Beam(x - 10 * s, y - 8.4f * s, .62f * s); House(x + 7 * s, y - 8.6f * s, .7f * s, 0x2f9a97, CORAL, 0x237b7c); } else { Tree(x - 15 * s, y - 8.6f * s, .8f * s); Tent(x + 2 * s, y - 8.6f * s, .8f * s, CREAM, 0xe3d2ab); }
                Mast(x + 19 * s, y - 8.6f * s, 15 * s, .8f * s); Poly(flag, .2f, x + 19.4f * s, y - 23 * s, x + 19.4f * s, y - 18 * s, x + 27.4f * s, y - 19.5f * s, x + 27.4f * s, y - 24.2f * s);
            }
            void Route(float x0, float y0, float x1, float y1, float up) { for (int n = 1; n < 12; n++) { float t = n / 12f; Disc(x0 + (x1 - x0) * t, y0 + (y1 - y0) * t - 4 * up * t * (1 - t), 1.15f, .62f, dusk ? 0xffe2a0 : 0xffffff, .85f); } }
            Isle(m - 104, 66, .78f, SUNNY, 1); Isle(m + 104, 65.5f, .78f, CORAL, 2); Route(m - 82, 66, m - 50, 74, 1); Route(m + 82, 66, m + 50, 74, 1); Isle(m - 176, 76, 1.05f, CORAL, 0); Isle(m + 176, 76, 1.05f, 0x79b43c, 3); Route(m - 146, 78, m - 72, 79, 3); Route(m + 146, 78, m + 72, 79, 3);
            Disc(m, sea + 18, 74, 8, dusk ? 0x6f86c0 : 0x8fe0d6, .6f, 6); Soil(m - 58, m + 58, 65, 80); Soil(m - 40, m + 40, 54, 67); Hall(m, 54.8f, 1.06f); Tree(m - 30, 54.6f, .85f); Tree(m + 30, 54.6f, .85f); House(m - 42, 65.8f, .9f, SUNNY, TEALED, 0xd39c36); House(m + 42, 65.8f, .9f, 0xe07a5c, TEALED, 0xbe5d42); Mast(m - 24, 66, 11); Mast(m + 24, 66, 11); Flags(m - 24, 55.5f, m + 24, 55.5f, 4, .9f); Man(m - 15, 67.4f, .95f, 0xc9483a, 0x6b3f1e, 1); Man(m - 5, 67.6f, .78f, SUNNY, 0xa8481f, 1, -1); Man(m + 5, 67.4f, .95f, 0x3f7fb0, 0xd8ae5c, 1); Man(m + 15, 67.4f, .95f, 0x4fa58c, 0xc8c4bc, 1, -1);
            Ship(m - 112, 80.5f, .52f, 0xd9543c, 1, dusk); Ship(m + 114, 81, .52f, TEALED, -1, dusk); Ship(m + 62, 63.5f, .26f, 0xd9543c, 1, dusk); Ship(m - 62, 63.5f, .26f, TEALED, -1, dusk); if (!dusk) return;
            // the evening lies over everything, then the lights
            for (int y = 0; y < h; y++) { float q = Near(((y + .5f) / k - 4) / 50); q = q * q * (3 - 2 * q); for (int x = 0; x < w; x++) { int at = (y * w + x) * 3; px[at] *= 1 - .40f * q; px[at + 1] *= 1 - .40f * q; px[at + 2] = px[at + 2] * (1 - .26f * q) + .06f * q; } } foreach (var (x, y, r) in new[] { (m, 52f, 20f), (m - 42, 62f, 13f), (m + 42, 62f, 13f), (m - 174, 64f, 13f), (m + 178, 65f, 13f), (m - 99, 57f, 9f), (m + 97, 43f, 13f), (m + 109, 57f, 8f), (m - 24, 56f, 6f), (m + 24, 56f, 6f) }) { Disc(x, y, r, r * .8f, 0xffc46a, .62f, r); Disc(x, y, 1, .9f, 0xfff2c4, .95f); } for (int n = 0; n < 16; n++) { float t = (n + .5f) / 16, x = m - 58 + 116 * t; Disc(x, 64.2f - 1.2f * (float)Math.Sin(n * 1.7f), .8f, .8f, 0xffdf8a); Disc(x, 64.2f, 2.4f, 2.4f, 0xffb84a, .35f, 2.4f); }
            Burst(m - 64, 21, 17, 0xff8a6a, 1); Burst(m + 58, 17, 15, 0xffd76a, 4); Burst(m + 122, 25, 12, 0x8ad8ff, 7); Burst(m - 132, 27, 11, 0xa8f0a0, 9); Burst(m - 4, 13, 9, 0xe6a8ff, 12); foreach (var (x, c) in new[] { (m - 64, 0xff8a6a), (m + 58, 0xffd76a), (m + 122, 0x8ad8ff), (m - 132, 0xa8f0a0) }) Disc(x, 84, 13, 3, c, .30f, 6);
        }

        // ---- the ribbon, the medals, what flutters down
        // a ribbon of cloth, its ends folded behind it; w, h: pixels
        public static byte[] Ribbon(int w, int h) => Alone(w, h, v => { float r = v.wide, tail = 46, top = 8, low = 78; foreach (bool left in new[] { true, false }) { float X(float a) => left ? a : r - a; v.Poly(0x17646a, 1, X(2), top + 18, X(tail + 14), top + 18, X(tail + 14), low + 18, X(2), low + 18, X(16), (top + low) / 2 + 18); v.Poly(0x0d4448, .5f, X(tail - 4), low, X(tail + 14), low, X(tail + 14), low + 18); } v.Poly(0x217d83, 3, tail - 1, top, r - tail + 1, top, r - tail + 1, low, tail - 1, low); v.Poly(0x2c929a, 2, tail, top + 1, r - tail, top + 1, r - tail, top + 22, tail, top + 22); v.Line(0xf0c86a, 1.8f, .95f, tail + 2, top + 4.5f, r - tail - 2, top + 4.5f); v.Line(0xf0c86a, 1.8f, .95f, tail + 2, low - 4.5f, r - tail - 2, low - 4.5f); });
        // a medal of the way: 0 to come, 1 reached, 2 this one; 3–5 the same for the feast at the end, with a pennant on it
        public static byte[] Medal(int sort, int n) => Alone(n, n, v =>
        {
            int kind = sort % 3;
            if (kind == 2) for (int q = 0; q < 16; q++) { double a = q * Math.PI / 8; v.Disc(50 + 40 * (float)Math.Cos(a), 50 + 40 * (float)Math.Sin(a), 8.4f, 8.4f, 0xd99a2b); } v.Disc(50, 51.5f, 41, 41, kind == 0 ? 0xc9b48c : kind == 1 ? 0x17646a : 0xc98a22); v.Disc(50, 49, 40, 40, kind == 0 ? 0xe6d6b4 : kind == 1 ? 0x2c8f96 : 0xf2bd48); v.Disc(50, 49, 32.5f, 32.5f, kind == 0 ? 0xd3bf98 : kind == 1 ? 0x1f757b : 0xd99a2b); v.Disc(50, 50, 31, 31, kind == 0 ? 0xefe3c8 : kind == 1 ? 0x35a0a6 : 0xffd873); v.Disc(40, 36, 15, 9, 0xffffff, kind == 0 ? .25f : .35f, 9); if (sort < 3) return; int ink = kind == 0 ? 0x94794e : kind == 1 ? 0xfffaeb : 0x6b3d10; v.Line(ink, 4.6f, 1, 41, 31, 41, 71); v.Poly(ink, 1, 42, 31, 67, 41, 42, 52);
        });
        // what flutters down: petals, a leaf, slips of paper and a curl; kind 0–5, turned by a step of TURNS
        public const int FLUTTERS = 6, TURNS = 6;
        public static byte[] Flutter(int kind, int turn, int n) => Alone(n, n, v =>
        {
            double a = turn * Math.PI / TURNS; float co = (float)Math.Cos(a), si = (float)Math.Sin(a); float[] At(params float[] p) { var o = new float[p.Length]; for (int q = 0; q + 1 < p.Length; q += 2) { o[q] = 50 + p[q] * co - p[q + 1] * si; o[q + 1] = 50 + p[q] * si + p[q + 1] * co; } return o; }
            if (kind < 2) { int c = kind == 0 ? 0xff9fb2 : 0xfff3dc, d = kind == 0 ? 0xe8738c : 0xe9cf9c; v.Poly(c, 11, At(-20, 6, -8, -15, 14, -12, 22, 6, 2, 15)); v.Poly(d, 4, At(-22, 9, -12, 3, 0, 13)); v.Line(d, 3, .6f, At(-14, 6, 2, 0, 16, -3)); }
            else if (kind == 2) { v.Poly(0x79b43c, 5, At(-32, 2, -12, -12, 14, -10, 34, 0, 12, 12, -12, 12)); v.Poly(0xa4d458, 3, At(-28, 0, -10, -11, 14, -9, 31, -1)); v.Line(0x4f8a2c, 2.6f, 1, At(-40, 3, 32, 0)); }
            else if (kind == 5) { var p = new float[18]; for (int q = 0; q < 9; q++) { p[q * 2] = -36 + 9 * q; p[q * 2 + 1] = 13 * (float)Math.Sin(q * Math.PI / 2.6); } p = At(p); v.Line(0xb8402c, 11, 1, p); v.Line(0xf0694e, 8, 1, p); }
            else { v.Poly(kind == 3 ? 0xffce4d : 0x2c8f96, 3, At(-25, -14, 25, -14, 25, 14, -25, 14)); v.Poly(kind == 3 ? 0xffe59a : 0x58b3b8, 2, At(-25, -14, 25, -14, -25, 4)); }
        });
    }
}
