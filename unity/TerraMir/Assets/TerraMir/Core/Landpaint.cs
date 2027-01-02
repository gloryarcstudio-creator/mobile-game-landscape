// Step U1292: the eight lands across the sea as painted pictures, for the page of a new land (Runtime/NewfoundPanel): each with its own ground and light and with those who live there (Core/Newfound). The brushes are those of
// Core/Vista and Core/Stagepaint; lengths in hundredths of the picture's height, y downwards. A figure stands on `foot` and looks to the right (way 1) or to the left (−1).
using System;

namespace TerraMir.Core
{
    public sealed partial class Vista
    {
        public const int LANDS = 8;

        // the picture of a land of Core/Voyage, 1–8, with round upper corners
        public static byte[] Shore(int land, int w, int h, float round) { var v = new Vista(w, h); v.Lands(Math.Max(1, Math.Min(LANDS, land))); return v.Bytes(round); }

        // a figure by itself, for tests and for looking at it closely
        public static byte[] Creature(int which, int n) => Alone(n, n, v => v.Dweller(which, 50, 88, 2.4f, 1));
        public const int CREATURES = 22;
        void Dweller(int which, float x, float foot, float s, int way)
        {
            switch (which)
            {
                case 0: Horse(x, foot, s, way, 0xa8663a, 0x5b3719, false); break; case 1: Horse(x, foot, s, way, 0xd9b27a, 0xf6e6c2, true); break; case 2: Ibex(x, foot, s, way); break; case 3: Bear(x, foot, s, way); break; case 4: Eagle(x, foot - 14 * s, s, way); break;
                case 5: Moose(x, foot, s * .9f, way); break; case 6: Boar(x, foot, s, way); break; case 7: Bison(x, foot, s, way); break; case 8: Crane(x, foot, s, way); break; case 9: Deer(x, foot, s, way); break; case 10: Toucan(x, foot - 10 * s, s, way); break;
                case 11: Capybara(x, foot, s, way); break; case 12: Ibis(x, foot, s, way); break; case 13: Penguin(x, foot, s, way); break; case 14: Tortoise(x, foot, s, way); break; case 15: Frigate(x, foot - 14 * s, s, way); break; case 16: Elephant(x, foot, s * .8f, way); break;
                case 17: Giraffe(x, foot, s * .8f, way); break; case 18: Horse(x, foot, s, way, 0xf7f1e4, 0x3a322e, false, true); break; case 19: Turtle(x, foot - 10 * s, s, way); break; case 20: Ray(x, foot - 10 * s, s, way); break; default: Fish(x, foot - 10 * s, s * 2, way, 0xffb03a, 0xfff3d6); break;
            }
        }

        // ---- who lives there
        void Legs(float x, float foot, float s, int way, int near, int far, float wide, params float[] at)      // at: where a leg begins (x, height) and where it stands
        {
            for (int pass = 0; pass < 2; pass++) for (int i = 0; i + 2 < at.Length; i += 3) if ((i / 3) % 2 == 1 - pass) { float top = at[i], high = at[i + 1], low = at[i + 2]; Line(pass == 0 ? far : near, wide * s, 1, x + top * s * way, foot - high * s, x + (top + low) * .5f * s * way, foot - high * .5f * s, x + low * s * way, foot - .6f * wide * s); }
        }
        void Horse(float x, float foot, float s, int way, int coat, int mane, bool grazes, bool striped = false)
        {
            float X(float a) => x + a * s * way; float Y(float b) => foot - b * s; int shade = Darker(coat, .82f), line = Darker(coat, .70f); Line(mane, 1.9f * s, 1, X(-9.4f), Y(14), X(-12), Y(10.5f), X(-11.8f), Y(5)); Legs(x, foot, s, way, coat, line, 1.9f, 6, 9, 6.2f, 4, 9, 2.6f, -6, 9, -7.2f, -8, 9, -9);
            Disc(X(-.5f), Y(11.3f), 8 * s, 4 * s, coat); Disc(X(5.4f), Y(12), 4.1f * s, 4.3f * s, coat); Disc(X(-6), Y(12.2f), 4.3f * s, 4.3f * s, coat); Disc(X(-.5f), Y(8.9f), 6.4f * s, 1.5f * s, shade, .8f);
            if (grazes) { Line(mane, 1.9f * s, 1, X(5.4f), Y(16.2f), X(10.6f), Y(12.6f), X(14.2f), Y(8.6f)); Poly(coat, .7f * s, X(4), Y(15.4f), X(7.4f), Y(9.4f), X(11.6f), Y(6.4f), X(14), Y(8.4f), X(10.4f), Y(12.2f)); Poly(coat, .9f * s, X(11.4f), Y(7.4f), X(14.4f), Y(8.6f), X(15.6f), Y(2), X(13.6f), Y(1.6f)); Disc(X(14.6f), Y(1.7f), 1.4f * s, 1.2f * s, striped ? mane : shade); Poly(coat, .25f * s, X(13.4f), Y(8.8f), X(15), Y(8.6f), X(15.6f), Y(11)); Disc(X(14), Y(6), .45f * s, .5f * s, 0x2a1c14); }
            else
            {
                Line(mane, 2 * s, 1, X(4.5f), Y(16.6f), X(7.4f), Y(20.4f), X(10), Y(23)); Poly(coat, .6f * s, X(4), Y(15), X(9), Y(12.4f), X(12.4f), Y(20.6f), X(9.8f), Y(22.6f)); Poly(coat, .9f * s, X(10), Y(22.6f), X(12.6f), Y(22.4f), X(17.2f), Y(18), X(15.8f), Y(16.8f), X(11), Y(19.6f)); Disc(X(16.4f), Y(17.6f), 1.5f * s, 1.25f * s, striped ? mane : shade); Poly(coat, .3f * s, X(9.8f), Y(23), X(11.4f), Y(23), X(10.8f), Y(25.6f)); Disc(X(13.2f), Y(21), .5f * s, .55f * s, 0x2a1c14);
            }
            if (striped) { for (int n = 0; n < 9; n++) { float a = -9 + 2.05f * n; Line(mane, .85f * s, 1, X(a), Y(15.6f - .5f * Math.Abs(n - 4) * .5f), X(a + .7f), Y(12), X(a + (n < 4 ? 1.5f : -.4f)), Y(8.6f)); } for (int n = 0; n < 4; n++) { float q = n / 4f; Line(mane, .75f * s, 1, X(5.4f + 4.6f * q), Y(16.6f + 5 * q), X(8.8f + 3 * q), Y(14 + 6 * q)); } foreach (float a in new[] { 5.9f, -7 }) for (int n = 0; n < 3; n++) Line(mane, .6f * s, 1, X(a - .9f), Y(6.6f - 2 * n), X(a + .9f), Y(6.4f - 2 * n)); }
        }
        static int Darker(int c, float q) => (int)((c >> 16 & 255) * q) << 16 | (int)((c >> 8 & 255) * q) << 8 | (int)((c & 255) * q);

        void Ibex(float x, float foot, float s, int way)
        {
            float X(float a) => x + a * s * way; float Y(float b) => foot - b * s; const int COAT = 0xa9855c; Legs(x, foot, s, way, 0x8a6a46, 0x6b5136, 1.6f, 4.6f, 7, 5.2f, 3, 7, 2, -4.6f, 7, -5.6f, -6, 7, -7.4f); Disc(X(-.5f), Y(9), 7 * s, 3.7f * s, COAT); Disc(X(4), Y(9.8f), 3.5f * s, 3.8f * s, COAT); Disc(X(-.5f), Y(6.8f), 5.6f * s, 1.3f * s, 0xe3cfa8);
            Poly(COAT, .7f * s, X(3.4f), Y(12), X(6.8f), Y(9.6f), X(9), Y(15), X(6.8f), Y(16.4f)); Poly(COAT, .7f * s, X(7), Y(16.4f), X(9), Y(16.4f), X(12.4f), Y(13.2f), X(11.4f), Y(12.4f), X(8), Y(13.6f)); Line(0x6b5136, .9f * s, 1, X(10.8f), Y(12.2f), X(10.6f), Y(10)); foreach (float q in new[] { 0f, 1.1f }) Line(q == 0 ? 0x5a4632 : 0x7d654a, 1.3f * s, 1, X(8 - q), Y(17), X(7.6f - q), Y(21.4f), X(4.4f - q), Y(24.4f), X(.4f - q), Y(24)); Disc(X(9.6f), Y(15.2f), .45f * s, .5f * s, 0x2a1c14); Line(COAT, 1.1f * s, 1, X(-7), Y(11), X(-8.6f), Y(12));
        }
        void Bear(float x, float foot, float s, int way)
        {
            float X(float a) => x + a * s * way; float Y(float b) => foot - b * s; const int COAT = 0x8a5a34, DEEP = 0x6b4426; Legs(x, foot, s, way, COAT, DEEP, 3.6f, 5, 7, 5.8f, 2.4f, 7, 1.6f, -6, 7, -6.2f, -8.4f, 7, -9.4f); Disc(X(-1), Y(9.4f), 9.4f * s, 5.2f * s, COAT); Disc(X(3.6f), Y(11.2f), 5 * s, 4.8f * s, COAT); Disc(X(-1), Y(6), 7 * s, 1.6f * s, DEEP, .6f);
            Disc(X(10.4f), Y(11), 4.2f * s, 3.8f * s, COAT); Disc(X(8.4f), Y(14.6f), 1.5f * s, 1.5f * s, COAT); Disc(X(11.6f), Y(14.8f), 1.4f * s, 1.4f * s, COAT); Disc(X(8.4f), Y(14.5f), .7f * s, .7f * s, DEEP); Disc(X(13.4f), Y(9.8f), 2.3f * s, 1.8f * s, 0xc69a6a); Disc(X(15), Y(10.6f), .9f * s, .7f * s, 0x2a1c14); Disc(X(11.8f), Y(12), .5f * s, .55f * s, 0x2a1c14);
        }
        void Eagle(float x, float y, float s, int way)      // soaring
        {
            float X(float a) => x + a * s * way; float Y(float b) => y - b * s; Poly(0x5b3f28, .4f * s, X(2), Y(1), X(-2), Y(1), X(-10), Y(6.4f), X(-16.4f), Y(6), X(-19), Y(3.4f), X(-11), Y(2), X(-3), Y(-2)); Poly(0x6f4f33, .4f * s, X(3), Y(1), X(-1), Y(1), X(6), Y(7.6f), X(13), Y(8.6f), X(17.4f), Y(7), X(10), Y(3.6f), X(4), Y(-1)); for (int n = 0; n < 4; n++) Line(0x3f2b1b, .7f * s, 1, X(-14 - 1.2f * n), Y(5.4f - .5f * n), X(-17 - .8f * n), Y(4 - 1.1f * n));
            Poly(0xf3ead4, .3f * s, X(-5), Y(-.4f), X(-5), Y(-2), X(-10), Y(-3.4f), X(-9.6f), Y(-.6f)); Disc(X(0), Y(-.6f), 5.4f * s, 1.9f * s, 0x5b3f28); Disc(X(5.2f), Y(.2f), 2 * s, 1.6f * s, 0xf7f0e2); Poly(0xf0b53c, .2f * s, X(6.6f), Y(.8f), X(8.6f), Y(-.4f), X(6.8f), Y(-.6f));
        }
        void Moose(float x, float foot, float s, int way)
        {
            float X(float a) => x + a * s * way; float Y(float b) => foot - b * s; const int COAT = 0x6f4a2e, DEEP = 0x553722; Legs(x, foot, s, way, 0xb09a80, 0x8d7860, 1.9f, 6, 11, 6.4f, 3.6f, 11, 2.6f, -6, 11, -7, -8, 11, -9.4f); Disc(X(-1), Y(14), 9 * s, 4.6f * s, COAT); Disc(X(5), Y(16), 5 * s, 5.2f * s, COAT); Disc(X(-1), Y(11), 6.6f * s, 1.5f * s, DEEP, .7f);
            Poly(COAT, .9f * s, X(6), Y(20), X(9), Y(14.6f), X(12.6f), Y(18), X(10.6f), Y(21.4f)); Poly(COAT, 1.2f * s, X(10.6f), Y(21), X(13), Y(20.6f), X(17.4f), Y(15.6f), X(15.6f), Y(14), X(11.4f), Y(17)); Disc(X(16.8f), Y(14.8f), 2 * s, 1.6f * s, DEEP); Line(DEEP, 1.3f * s, 1, X(11), Y(16), X(10.8f), Y(13)); Disc(X(12.6f), Y(20), .5f * s, .55f * s, 0x1c120c); Poly(COAT, .3f * s, X(8.8f), Y(21.6f), X(10.2f), Y(20.4f), X(6.6f), Y(22.4f));
            foreach (var (o, c) in new[] { (-1.6f, 0xb08a58), (1.2f, 0xd9b681) }) { Poly(c, .7f * s, X(10.6f + o), Y(22.4f), X(8 + o), Y(26), X(3.4f + o), Y(26.4f), X(1.4f + o), Y(29.6f), X(7 + o), Y(29), X(10.4f + o), Y(26.6f)); foreach (float a in new[] { 2f, 4.6f, 7.2f }) Line(c, 1 * s, 1, X(a + 1 + o), Y(28), X(a + o), Y(31.4f)); Line(c, 1 * s, 1, X(10.2f + o), Y(25), X(13 + o), Y(27.6f)); }
        }
        void Boar(float x, float foot, float s, int way)
        {
            float X(float a) => x + a * s * way; float Y(float b) => foot - b * s; const int COAT = 0x6b5142, DEEP = 0x4c382c; Legs(x, foot, s, way, DEEP, 0x3a2a20, 1.5f, 3.6f, 4, 3.8f, 2, 4, 1.4f, -4.6f, 4, -5, -6, 4, -6.8f); Disc(X(-1), Y(6.4f), 7 * s, 3.9f * s, COAT); Disc(X(3), Y(7), 4.4f * s, 4.2f * s, COAT); for (int n = 0; n < 7; n++) Line(DEEP, .8f * s, 1, X(-5 + 1.5f * n), Y(9.4f + .25f * n), X(-5.6f + 1.5f * n), Y(11.2f + .3f * n));
            Poly(COAT, .8f * s, X(5), Y(9.4f), X(5.4f), Y(4), X(11), Y(3.4f), X(11.2f), Y(5)); Disc(X(11.3f), Y(4.2f), .9f * s, 1.2f * s, 0xc99a86); Poly(DEEP, .2f * s, X(5), Y(10), X(7), Y(9.4f), X(5), Y(12.4f)); Disc(X(7.6f), Y(7), .45f * s, .45f * s, 0x1c120c); Poly(0xfff6e0, .15f * s, X(9.4f), Y(4.4f), X(10.4f), Y(4.4f), X(10.2f), Y(6.6f)); Line(DEEP, .7f * s, 1, X(-7.6f), Y(7.4f), X(-9.4f), Y(6), X(-9), Y(4.4f));
        }
        void Bison(float x, float foot, float s, int way)
        {
            float X(float a) => x + a * s * way; float Y(float b) => foot - b * s; const int COAT = 0x8a5c36, DEEP = 0x4a2f1d; Legs(x, foot, s, way, 0x5f3e26, DEEP, 2.1f, 5, 7, 5.4f, 3, 7, 2.4f, -6, 7, -6.6f, -8, 7, -9); Disc(X(-3.5f), Y(10), 7.6f * s, 4.5f * s, COAT); Disc(X(3.5f), Y(12.4f), 6.4f * s, 6.4f * s, 0x6f4729); Disc(X(3.4f), Y(16), 4.4f * s, 3 * s, 0x7c5230); Disc(X(-3.5f), Y(7), 5.6f * s, 1.4f * s, DEEP, .5f);
            Disc(X(10), Y(10), 4 * s, 4.6f * s, DEEP); Disc(X(11.4f), Y(6.6f), 2.3f * s, 2.6f * s, DEEP); Poly(DEEP, .6f * s, X(9), Y(5), X(12), Y(5), X(10.8f), Y(1.8f)); Line(0xe9dcc0, 1 * s, 1, X(8.4f), Y(14), X(7.6f), Y(16.2f), X(9), Y(17.8f)); Line(0xf7ecd2, 1 * s, 1, X(12), Y(13.6f), X(13.6f), Y(15.4f), X(12.8f), Y(17.4f)); Disc(X(12), Y(10.6f), .5f * s, .55f * s, 0xf7ecd2); Line(DEEP, .9f * s, 1, X(-10.6f), Y(12), X(-12.6f), Y(9), X(-12.2f), Y(6));
        }
        void Crane(float x, float foot, float s, int way)
        {
            float X(float a) => x + a * s * way; float Y(float b) => foot - b * s; Line(0x4b4b50, .7f * s, 1, X(.6f), Y(8), X(1), Y(0)); Line(0x35353a, .7f * s, 1, X(-1), Y(8), X(-2.6f), Y(4.4f), X(-1.6f), Y(.2f)); Disc(X(-.6f), Y(10), 4.6f * s, 2.9f * s, 0xe6e9ea); Poly(0x4d535a, .5f * s, X(-3), Y(10.6f), X(-3.4f), Y(8.4f), X(-7.4f), Y(5.6f), X(-7), Y(9)); Line(0xe6e9ea, 1.5f * s, 1, X(2.8f), Y(11), X(5), Y(14), X(4.2f), Y(18), X(5), Y(20)); Line(0x35353a, 1.1f * s, 1, X(4.6f), Y(13.6f), X(4.2f), Y(17));
            Disc(X(5.3f), Y(20.4f), 1.35f * s, 1.15f * s, 0xe6e9ea); Disc(X(5), Y(21.3f), .9f * s, .5f * s, 0xd9412f); Poly(0x8a8264, .15f * s, X(6.2f), Y(20.8f), X(6.2f), Y(20), X(9.6f), Y(19.6f));
        }
        void Deer(float x, float foot, float s, int way)
        {
            float X(float a) => x + a * s * way; float Y(float b) => foot - b * s; const int COAT = 0xc07a42; Legs(x, foot, s, way, 0xa8683a, 0x7f4d2a, 1.3f, 4.6f, 8, 5, 3, 8, 2, -5, 8, -5.8f, -6.4f, 8, -7.8f); Disc(X(-.6f), Y(10), 6.6f * s, 3.2f * s, COAT); Disc(X(4), Y(10.8f), 3 * s, 3.2f * s, COAT); Disc(X(-.6f), Y(8), 5 * s, 1.1f * s, 0xf0d9b0); Disc(X(-7), Y(11.4f), 1.2f * s, 1.4f * s, 0xfff3dc); for (int n = 0; n < 7; n++) Disc(X(-5 + 1.5f * n), Y(11.4f + .8f * (n % 2)), .5f * s, .45f * s, 0xf6dfb6);
            Poly(COAT, .6f * s, X(3.6f), Y(13), X(6.4f), Y(10.8f), X(8.4f), Y(17.4f), X(6.8f), Y(18.4f)); Poly(COAT, .7f * s, X(6.8f), Y(18.4f), X(8.6f), Y(18.2f), X(11.8f), Y(15.8f), X(11), Y(14.9f), X(7.8f), Y(16)); Disc(X(11.6f), Y(15.5f), .6f * s, .5f * s, 0x2a1c14); Disc(X(9), Y(17.2f), .4f * s, .45f * s, 0x2a1c14); Poly(COAT, .25f * s, X(6.8f), Y(18.6f), X(5), Y(20.2f), X(7.6f), Y(19)); foreach (float q in new[] { -.8f, .6f }) { Line(0x8a6a46, .7f * s, 1, X(7.6f + q), Y(19), X(5.8f + 2 * q), Y(23), X(7.4f + 3 * q), Y(26.4f)); Line(0x8a6a46, .6f * s, 1, X(6 + 2 * q), Y(22.6f), X(8.6f + 2 * q), Y(24)); }
        }
        void Toucan(float x, float y, float s, int way)      // on a branch at y
        {
            float X(float a) => x + a * s * way; float Y(float b) => y - b * s; Poly(0x1d2530, .5f * s, X(-2.4f), Y(1.6f), X(-.4f), Y(.4f), X(-5.4f), Y(-5.6f), X(-7), Y(-4.6f)); Disc(X(0), Y(3.8f), 3.2f * s, 4.4f * s, 0x232c39); Disc(X(1.4f), Y(5.8f), 2 * s, 2.5f * s, 0xfff6e6); Disc(X(1), Y(8.8f), 2.5f * s, 2.2f * s, 0x232c39); Disc(X(1.9f), Y(9.2f), 1 * s, 1 * s, 0x6fc1e0); Disc(X(2), Y(9.2f), .5f * s, .5f * s, 0x10161e);
            Poly(0xff9a2e, .5f * s, X(3), Y(10.2f), X(3), Y(7.6f), X(9), Y(6.4f), X(8.6f), Y(8.6f), X(6), Y(10.4f)); Disc(X(8.8f), Y(7.1f), .8f * s, .8f * s, 0x2b1a14); Line(0xe0702a, .5f * s, 1, X(3), Y(8.5f), X(8.4f), Y(7.5f)); foreach (float a in new[] { -.8f, 1 }) Line(0x5f86a8, .7f * s, 1, X(a), Y(.4f), X(a + .5f), Y(-.7f));
        }
        void Capybara(float x, float foot, float s, int way)
        {
            float X(float a) => x + a * s * way; float Y(float b) => foot - b * s; const int COAT = 0xa9713f; Legs(x, foot, s, way, 0x8f5c31, 0x6f4524, 1.6f, 3.6f, 3.4f, 3.8f, 2, 3.4f, 1.6f, -4.4f, 3.4f, -4.6f, -5.8f, 3.4f, -6.2f); Disc(X(-1), Y(5.4f), 6.8f * s, 3.7f * s, COAT); Disc(X(-1), Y(3.4f), 5.2f * s, 1.2f * s, 0x8a5830, .7f); Poly(COAT, 1.5f * s, X(3.4f), Y(7.4f), X(6), Y(9.2f), X(9.4f), Y(8.4f), X(9.4f), Y(6), X(5), Y(5)); Disc(X(10), Y(7.2f), 1.1f * s, 1.5f * s, 0x7f522d); Disc(X(7.6f), Y(9), .45f * s, .5f * s, 0x2a1c14); Disc(X(5.4f), Y(10.6f), .8f * s, .8f * s, 0x8a5830);
        }
        void Ibis(float x, float foot, float s, int way)
        {
            float X(float a) => x + a * s * way; float Y(float b) => foot - b * s; foreach (float a in new[] { -.6f, .9f }) Line(0xd98a78, .6f * s, 1, X(a), Y(6), X(a + .2f), Y(0)); Disc(X(-.6f), Y(7.4f), 4 * s, 2.4f * s, 0xe8432e); Poly(0xc22f20, .4f * s, X(-2), Y(8), X(-3), Y(6.2f), X(-6.8f), Y(5.4f)); Line(0xe8432e, 1.3f * s, 1, X(2), Y(8.6f), X(3.8f), Y(11), X(3.2f), Y(13.2f)); Disc(X(3.5f), Y(13.7f), 1.2f * s, 1.1f * s, 0xf0573e); Line(0x8a4a3c, .6f * s, 1, X(4.4f), Y(13.8f), X(6.8f), Y(12.8f), X(7.6f), Y(10.8f)); Disc(X(3.9f), Y(13.9f), .3f * s, .3f * s, 0x1c120c);
        }
        void Penguin(float x, float foot, float s, int way)
        {
            float X(float a) => x + a * s * way; float Y(float b) => foot - b * s; foreach (float a in new[] { -1.3f, 1.3f }) Disc(X(a + .3f), Y(.4f), 1.3f * s, .6f * s, 0xf0a23a); Disc(X(0), Y(5.6f), 3.5f * s, 5.2f * s, 0x2c3a48); Disc(X(.7f), Y(5), 2.6f * s, 4.3f * s, 0xfffaf0); Disc(X(0), Y(11.4f), 2.5f * s, 2.3f * s, 0x2c3a48); Disc(X(1.1f), Y(11), 1.5f * s, 1.3f * s, 0xfffaf0); Poly(0xf0a23a, .2f * s, X(2.2f), Y(11.8f), X(2.2f), Y(10.8f), X(4.4f), Y(11)); Disc(X(1.2f), Y(11.8f), .4f * s, .45f * s, 0x10161e);
            Poly(0x223040, .5f * s, X(-2.6f), Y(8.8f), X(-3.4f), Y(8), X(-5), Y(3.6f), X(-3.4f), Y(4.4f)); Poly(0x223040, .5f * s, X(2.8f), Y(8.8f), X(3.4f), Y(8), X(4.4f), Y(4.4f), X(3.2f), Y(4.8f));
        }
        void Tortoise(float x, float foot, float s, int way)
        {
            float X(float a) => x + a * s * way; float Y(float b) => foot - b * s; foreach (float a in new[] { -5f, 3.6f }) Line(0x7d8455, 2.4f * s, 1, X(a), Y(3), X(a + .4f), Y(1.2f)); Line(0x8f9662, 2 * s, 1, X(5), Y(4), X(8.4f), Y(5.6f), X(9), Y(7.6f)); Disc(X(9.8f), Y(8.2f), 1.7f * s, 1.4f * s, 0x8f9662); Disc(X(10.4f), Y(8.6f), .4f * s, .4f * s, 0x1c120c); Hill(X(-.6f), Y(2.4f), 7.4f * s, 7.2f * s, 0x6f5a3a); Hill(X(-1), Y(3.4f), 6.2f * s, 5.6f * s, 0x8c744a); foreach (var (a, b) in new[] { (-4f, 5f), (-1f, 7f), (2f, 5f), (-1.2f, 4.2f) }) Disc(X(a), Y(b), 1.3f * s, .9f * s, 0xa98e5c); Line(0x564429, 1 * s, 1, X(-8), Y(2.4f), X(6.8f), Y(2.4f));
        }
        void Frigate(float x, float y, float s, int way)
        {
            float X(float a) => x + a * s * way; float Y(float b) => y - b * s; Poly(0x28303c, .3f * s, X(2), Y(.6f), X(-2), Y(.4f), X(-7), Y(5.6f), X(-16), Y(3.4f), X(-8), Y(3), X(-3), Y(-1)); Poly(0x343e4c, .3f * s, X(3), Y(.6f), X(-1), Y(.6f), X(4), Y(6.4f), X(14), Y(6), X(6), Y(4)); Disc(X(0), Y(-.4f), 4.4f * s, 1.4f * s, 0x28303c); foreach (float a in new[] { -.8f, .6f }) Line(0x28303c, .8f * s, 1, X(-3.6f), Y(-.4f), X(-10), Y(-1.4f + a * 1.6f)); Disc(X(4.2f), Y(-.9f), 1.5f * s, 1.5f * s, 0xe23b2c); Disc(X(4.8f), Y(.5f), 1.3f * s, 1.1f * s, 0x28303c); Line(0xcfd6d8, .6f * s, 1, X(5.8f), Y(.6f), X(8.6f), Y(.2f));
        }
        void Elephant(float x, float foot, float s, int way)
        {
            float X(float a) => x + a * s * way; float Y(float b) => foot - b * s; const int SKIN = 0x9aa3ab, DEEP = 0x7c858e; Legs(x, foot, s, way, SKIN, DEEP, 4.4f, 7, 12, 7.4f, 3, 12, 2.6f, -7, 12, -7.2f, -11, 12, -11.4f); Disc(X(-2), Y(17), 12 * s, 7.6f * s, SKIN); Disc(X(-2), Y(11.4f), 9.6f * s, 1.8f * s, DEEP, .7f); Line(DEEP, .9f * s, 1, X(-13.4f), Y(19), X(-15.6f), Y(13), X(-15), Y(9)); Disc(X(11), Y(21), 6 * s, 6 * s, SKIN);
            Line(SKIN, 4 * s, 1, X(15), Y(20), X(17.6f), Y(14), X(17.4f), Y(9)); Line(SKIN, 3 * s, 1, X(17.4f), Y(10), X(17.8f), Y(5), X(20.4f), Y(3.2f), X(22), Y(5)); Line(0xfff6e0, 1.4f * s, 1, X(14), Y(15.6f), X(17), Y(12.4f), X(20.4f), Y(12.8f)); Disc(X(7), Y(20), 4.6f * s, 6 * s, 0x8a939c); Disc(X(7.2f), Y(20), 3.4f * s, 4.7f * s, 0xc4a8a4, .65f); Disc(X(13), Y(22.4f), .7f * s, .75f * s, 0x2a2a2e); foreach (float a in new[] { 7.4f, -7.2f }) for (int n = 0; n < 3; n++) Disc(X(a - 1.2f + 1.2f * n), Y(.9f), .5f * s, .5f * s, 0xe6dccb);
        }
        void Giraffe(float x, float foot, float s, int way)
        {
            float X(float a) => x + a * s * way; float Y(float b) => foot - b * s; const int COAT = 0xf0c46c, SPOT = 0xb06a30; Legs(x, foot, s, way, 0xe6b45c, 0xc08e42, 1.7f, 4.6f, 14, 5, 3, 14, 2, -4.6f, 13, -5.2f, -6, 13, -7); Poly(COAT, 2.4f * s, X(-5.4f), Y(16.4f), X(-5), Y(13.6f), X(4.4f), Y(14.4f), X(4.6f), Y(18.4f)); Poly(COAT, .8f * s, X(2), Y(19), X(6.4f), Y(16), X(11.4f), Y(33), X(9.4f), Y(34)); Line(0x9a5a2a, .9f * s, 1, X(1.4f), Y(20), X(8.8f), Y(34)); Poly(COAT, .9f * s, X(9.2f), Y(34.4f), X(11.4f), Y(35), X(15.6f), Y(32.4f), X(15), Y(31.4f), X(10.6f), Y(32)); Disc(X(15.4f), Y(32), 1.1f * s, .9f * s, 0xd9a050);
            foreach (float a in new[] { 9.4f, 10.8f }) { Line(0x9a5a2a, .6f * s, 1, X(a), Y(35), X(a - .2f), Y(37.4f)); Disc(X(a - .2f), Y(37.6f), .5f * s, .5f * s, 0x5b3719); } Disc(X(12), Y(33.8f), .45f * s, .5f * s, 0x2a1c14); foreach (var (a, b, r) in new[] { (-6f, 16f, 1.2f), (-3.4f, 17.6f, 1.3f), (-3.8f, 14f, 1.2f), (-.8f, 15.6f, 1.4f), (1.8f, 17.8f, 1.3f), (2f, 14.6f, 1.2f), (4.4f, 17f, 1.2f), (5f, 20.6f, 1f), (6.2f, 23.6f, 1f), (7.4f, 26.6f, .9f), (8.4f, 29.4f, .8f), (9.4f, 31.8f, .7f) }) Disc(X(a), Y(b), r * s, r * .9f * s, SPOT); Line(0x9a5a2a, .6f * s, 1, X(-7.4f), Y(16), X(-8.8f), Y(10.6f)); Disc(X(-8.8f), Y(10), .7f * s, 1.1f * s, 0x5b3719);
        }
        void Turtle(float x, float y, float s, int way)      // swimming, from the side and a little from above
        {
            float X(float a) => x + a * s * way; float Y(float b) => y - b * s; Poly(0x5f9c7a, .7f * s, X(3), Y(-1), X(6), Y(0), X(4), Y(-8), X(1.6f), Y(-8.4f)); Poly(0x5f9c7a, .6f * s, X(-6), Y(0), X(-4), Y(-1), X(-9.4f), Y(-4.4f), X(-10), Y(-2.8f)); Disc(X(8.8f), Y(1.6f), 2.4f * s, 1.9f * s, 0x6fae88); Disc(X(9.8f), Y(2.2f), .5f * s, .5f * s, 0x14302c); Disc(X(0), Y(1.2f), 7.4f * s, 4.2f * s, 0x3f6f4a); Disc(X(0), Y(1.9f), 6.4f * s, 3.2f * s, 0x6d9a4a); foreach (var (a, b) in new[] { (-3.6f, 2f), (0f, 2.9f), (3.4f, 2f), (-1.6f, .6f), (1.8f, .6f) }) Disc(X(a), Y(b), 1.4f * s, .8f * s, 0x9cc062); Disc(X(0), Y(-2), 6 * s, .9f * s, 0xe6dca8);
        }
        void Ray(float x, float y, float s, int way)
        {
            float X(float a) => x + a * s * way; float Y(float b) => y - b * s; Line(0x2c4f66, .6f * s, 1, X(-5), Y(0), X(-10), Y(-1.2f), X(-15.4f), Y(.2f)); Poly(0x35607a, 1 * s, X(6), Y(.6f), X(0), Y(2.4f), X(-6), Y(8.4f), X(-5), Y(1), X(-9), Y(-5.6f), X(1), Y(-2)); Disc(X(1), Y(.2f), 5.6f * s, 2 * s, 0x447590); foreach (float q in new[] { 1.1f, -1.3f }) Line(0x35607a, 1 * s, 1, X(6), Y(q), X(8.4f), Y(q * .9f)); Disc(X(5), Y(1.1f), .45f * s, .45f * s, 0xf0f6f4);
        }
        void Fish(float x, float y, float s, int way, int body, int band) { float X(float a) => x + a * s * way; Poly(body, .3f * s, X(-2), y, X(-5), y - 1.9f * s, X(-5), y + 1.9f * s); Disc(X(0), y, 3 * s, 1.9f * s, body); Line(band, .8f * s, 1, X(.5f), y - 1.5f * s, X(.5f), y + 1.5f * s); Disc(X(1.9f), y - .4f * s, .36f * s, .36f * s, 0x1c120c); }

        // ---- the ground and what grows on it
        void Peak(float x, float foot, float half, float high, int lit, int shade, float snow)
        {
            float top = foot - high; Poly(lit, .5f, x - half, foot, x - half * .46f, foot - high * .52f, x - half * .30f, foot - high * .60f, x, top, x + half * .24f, foot - high * .66f, x + half * .5f, foot - high * .44f, x + half, foot); Poly(shade, .3f, x, top, x + half * .24f, foot - high * .66f, x + half * .5f, foot - high * .44f, x + half, foot, x + half * .1f, foot, x + half * .16f, foot - high * .38f, x - half * .02f, foot - high * .62f);
            if (snow <= 0) return; float b = high * snow; Poly(0xffffff, .4f, x, top, x + half * .9f * snow * .62f, top + b * .8f, x + half * .17f * snow, top + b * .62f, x + half * .02f, top + b * 1.05f, x - half * .22f * snow, top + b * .70f, x - half * .52f * snow, top + b * .98f); Poly(0xd3e4ef, .2f, x, top, x + half * .9f * snow * .62f, top + b * .8f, x + half * .17f * snow, top + b * .62f, x + half * .05f, top + b * .7f);
        }
        void Rolling(float y, float swing, float waves, float shift, int c) => Fill(0, y - swing - 1, wide, 100, c, 1, 0, (a, b) => y + swing * (float)Math.Sin(a / wide * waves * 2 * Math.PI + shift) - b);
        void Acacia(float x, float foot, float s, int crown = 0x6f9a3a, int light = 0x9cc452) { Line(0x6b4a2c, 1.5f * s, 1, x, foot, x + .6f * s, foot - 8 * s, x - 3.4f * s, foot - 14.6f * s); Line(0x6b4a2c, 1.2f * s, 1, x + .5f * s, foot - 7.4f * s, x + 4.6f * s, foot - 14.4f * s); Disc(x, foot - 16 * s, 11.4f * s, 2.9f * s, crown); Disc(x - 1.6f * s, foot - 17 * s, 9 * s, 1.9f * s, light); Disc(x + 5.6f * s, foot - 14.4f * s, 5 * s, 1.5f * s, crown); }
        void Tuft(float x, float foot, float s, int c, int seed) { for (int n = 0; n < 5; n++) { float a = (n - 2) * .9f + Dice(n, seed) - .5f; Line(c, .7f * s, 1, x + a * .4f * s, foot, x + a * 1.5f * s, foot - (3 + 2.4f * Dice(n, seed + 1)) * s); } }
        void Frond(float x, float y, float s, double turn, int c, int rib) { float co = (float)Math.Cos(turn), si = (float)Math.Sin(turn); float U(float a, float b) => x + (a * co - b * si) * s; float V(float a, float b) => y + (a * si + b * co) * s; Poly(c, .6f * s, U(0, 0), V(0, 0), U(5, -4), V(5, -4), U(12, -4.4f), V(12, -4.4f), U(18, 0), V(18, 0), U(12, 4.4f), V(12, 4.4f), U(5, 4), V(5, 4)); Line(rib, .6f * s, .9f, U(0, 0), V(0, 0), U(16, 0), V(16, 0)); for (int n = 1; n < 5; n++) foreach (int side in new[] { -1, 1 }) Line(rib, .4f * s, .7f, U(3 * n, 0), V(3 * n, 0), U(3 * n + 2.2f, 3 * side), V(3 * n + 2.2f, 3 * side)); }
        void Jungletree(float x, float foot, float s, int deep, int mid, int sun) { Poly(0x6f5334, .8f * s, x - 2.4f * s, foot, x + 2.4f * s, foot, x + 1.2f * s, foot - 24 * s, x - 1.2f * s, foot - 24 * s); Line(0x8a6a44, .8f * s, .8f, x - 1.2f * s, foot - 1, x - .5f * s, foot - 22 * s); Disc(x, foot - 29 * s, 15 * s, 8 * s, deep); Disc(x - 7 * s, foot - 27 * s, 8 * s, 5 * s, mid); Disc(x + 6 * s, foot - 31 * s, 9 * s, 5.6f * s, mid); Disc(x - 2 * s, foot - 34 * s, 7.6f * s, 4 * s, sun, .9f); Disc(x + 9 * s, foot - 33 * s, 3.6f * s, 1.9f * s, sun, .7f); }
        void Flower(float x, float y, float s, int c) { for (int q = 0; q < 5; q++) { double a = q * Math.PI * .4 + x; Disc(x + 1.05f * s * (float)Math.Cos(a), y + .95f * s * (float)Math.Sin(a), .85f * s, .8f * s, c); } Disc(x, y, .6f * s, .55f * s, 0xffe08a); }
        void Butterfly(float x, float y, float s) { foreach (int w0 in new[] { -1, 1 }) { Disc(x + 1.7f * s * w0, y - 1 * s, 1.7f * s, 1.5f * s, 0x2f7fe0); Disc(x + 1.3f * s * w0, y + .9f * s, 1.2f * s, 1.1f * s, 0x5aa6f2); Disc(x + 2.2f * s * w0, y - 1.3f * s, .7f * s, .6f * s, 0xa9dcff); } Line(0x24304a, .6f * s, 1, x, y - 1.6f * s, x, y + 1.6f * s); }
        void Boulder(float x, float foot, float s, int lit, int shade) { Poly(shade, 1.2f * s, x - 6 * s, foot, x + 6 * s, foot, x + 4 * s, foot - 6 * s, x - 2 * s, foot - 7.6f * s, x - 5.4f * s, foot - 4 * s); Poly(lit, .8f * s, x - 5.6f * s, foot - 1, x + 1.4f * s, foot - 1, x + 1 * s, foot - 6 * s, x - 2 * s, foot - 7.4f * s, x - 5 * s, foot - 4 * s); }
        // the rim the one who looks stands on, in any colour; hidden in the middle behind the ribbon
        float Rim(float x) => 92 - 5.5f * (float)Math.Cos((x / wide - .5f) * 2 * Math.PI + Math.PI) - 1.2f * (float)Math.Sin(x * .11f);
        void Shoreline(int c) => Fill(0, 84, wide, 100, c, 1, 0, (x, y) => Rim(x) - y);

        // ---- the eight pictures
        void Lands(int land)
        {
            switch (land) { case 1: Southern(); break; case 2: Mountain(); break; case 3: Woods(); break; case 4: Great(); break; case 5: Jungle(); break; case 6: Birds(); break; case 7: Warm(); break; default: Atoll(); break; }
            int frame = land == 7 ? 0x7b3f24 : 0x7b4a24; Line(frame, 2.2f, 1, -5, 99.6f, wide + 5, 99.6f); Line(0xd9a769, .6f, .8f, -5, 98.3f, wide + 5, 98.3f);
        }
        void Sunny(float x, float y, float r, int halo, float on = .85f) { Disc(x, y, r * 3.6f, r * 3.6f, halo, on, r * 3.6f); Disc(x, y, r, r, 0xfff8dc); }

        // meadows with flowers, horses, blue butterflies
        void Southern()
        {
            float m = wide / 2; Sky(58, 0x8fd0ec, 0xfdf2d4, 0x57c3c6, 0x2f97a6); Sunny(wide * .30f, 24, 8, 0xfff2bf); Cloud(wide * .13f, 17, .9f, .85f); Cloud(wide * .55f, 12, .75f, .8f); Cloud(wide * .78f, 25, .6f, .7f); Waves(50, 0x1b7485, 0xd9f5ee, .6f);
            Hill(wide * .80f, 62, 110, 20, 0xa9d3a4); Hill(wide * .12f, 62, 90, 15, 0x9fcf9c); Rolling(62, 4, 1.4f, .6f, 0x93c95c); foreach (var (x, y, s) in new[] { (.05f, 62f, .75f), (.10f, 64f, 1f), (.62f, 60f, .6f), (.90f, 63f, 1f), (.955f, 65f, 1.2f) }) Tree(wide * x, y, s, x > .5f ? 1 : 0); Rolling(72, 3, 1.1f, 2.4f, 0x7fbf45); Rolling(82, 3.4f, 1.3f, 4.2f, 0x6bb038);
            Disc(m + 118, 80, 34, 4.4f, 0xe7d79f); Disc(m + 118, 80.4f, 31, 3.6f, 0x63c6cf); Disc(m + 110, 79.4f, 15, 1.1f, 0xc6f0ec, .7f); Horse(m - 78, 79, 1.15f, 1, 0xa8663a, 0x4a2c18, false); Horse(m - 128, 82, 1.1f, 1, 0xd9b27a, 0xf7ead0, true); Horse(m - 42, 80, .62f, -1, 0xb87848, 0x5b3719, false); Horse(m + 62, 76, .82f, -1, 0x6f4a35, 0x3a241a, true);
            Meadow(0x5fa530, 0x93cf4c, true); foreach (var (x, c, s) in new[] { (.03f, 0xff6f61, 1.5f), (.075f, 0xfff4d8, 1.2f), (.13f, 0xa88be0, 1.4f), (.19f, 0xffb03a, 1.1f), (.82f, 0xa88be0, 1.3f), (.87f, 0xff8fa3, 1.5f), (.925f, 0xfff4d8, 1.2f), (.975f, 0xff6f61, 1.5f) }) { float y = Rim(wide * x) - 3; Line(0x3f8a2c, .7f, 1, wide * x, y + 6, wide * x, y); Flower(wide * x, y, s, c); }
            Butterfly(m + 20, 50, 1.25f); Butterfly(m + 34, 58, .9f); Butterfly(m - 166, 60, 1.2f); Butterfly(m + 168, 56, 1);
        }
        // snow on the tops, a waterfall, an ibex on a ledge, a bear below
        void Mountain()
        {
            float m = wide / 2; Sky(66, 0x7fbfe6, 0xf3f4e6, 0x57c3c6, 0x1f8799); Sunny(wide * .17f, 22, 7.5f, 0xfff6d6, .7f); Cloud(wide * .06f, 34, .8f, .8f); Cloud(wide * .93f, 16, .8f, .85f); foreach (var (x, half, high) in new[] { (.10f, 58f, 30f), (.32f, 70f, 42f), (.72f, 84f, 46f), (.94f, 60f, 34f) }) Peak(wide * x, 72, half, high, 0xb4cbd8, 0x98b4c6, .34f);
            Peak(m + 6, 80, 96, 72, 0x9aa9b4, 0x74858f, .40f); Peak(m - 84, 82, 74, 52, 0xa8b4bc, 0x82929c, .34f); Peak(m + 96, 82, 78, 56, 0x8fa0ab, 0x6c7e89, .34f); Poly(0xe4f6fb, .8f, m + 44, 46, m + 48, 46, m + 51, 66, m + 53, 80, m + 43, 80, m + 44.6f, 64); Line(0xffffff, 1, .9f, m + 46, 48, m + 47.6f, 78); Disc(m + 48, 80, 9, 2.6f, 0xf4fbfc, .7f, 2); Cloud(m - 30, 42, .6f, .75f);
            Poly(0x7d8a92, 1, m - 150, 86, m - 84, 86, m - 92, 66, m - 128, 64, m - 146, 72); Poly(0x97a5ad, .8f, m - 148, 86, m - 104, 86, m - 114, 74, m - 108, 66, m - 128, 64.4f, m - 145, 72); Poly(0x8cc748, .8f, m - 129, 64.6f, m - 92, 66.4f, m - 92, 68.2f, m - 129, 66.6f); Ibex(m - 110, 65.2f, 1.15f, 1); Rolling(86, 2.6f, 1.2f, 1.1f, 0x6fae45); foreach (var (x, y, s) in new[] { (.035f, 88f, 1.5f), (.085f, 86f, 1.15f), (.125f, 88f, .9f), (.70f, 83f, .7f), (.90f, 85f, 1.2f), (.945f, 87f, 1.5f), (.985f, 86f, 1.1f) }) Fir(wide * x, y, s);
            Bear(m + 122, 87, 1.05f, -1); Boulder(m + 92, 87, 1, 0xa9b4ba, 0x7d8a92); Meadow(0x5c9f3c, 0x86c052, true); Eagle(m - 46, 26, 1.1f, 1); Eagle(m + 150, 36, .62f, -1);
        }
        // a dark wood with a glade, a moose, a boar, mushrooms
        void Woods()
        {
            float m = wide / 2; Sky(60, 0xa4d6e0, 0xf6f2d0, 0x57c3c6, 0x1f8799); Sunny(m, 28, 8, 0xfff2bf); Cloud(wide * .16f, 12, .7f, .7f); Cloud(wide * .80f, 15, .8f, .75f); for (int n = 0; n < 34; n++) { float x = wide * (n + .5f) / 34, d = Math.Abs(x - m) / m; if (d > .12f) Fir(x + 4 * Dice(n, 51), 66 - 3 * Dice(n, 52), 1.15f + .9f * d + .3f * Dice(n, 53)); } Rolling(66, 2, 1, 1, 0x5e9a44);
            for (int y = 0; y < h; y++) { float t = (y + .5f) / k, mist = .30f * Near((t - 30) / 30) * Near((74 - t) / 10); if (mist > 0) for (int x = 0; x < w; x++) Lay((y * w + x) * 3, 0xf3f3cf, mist); }
            foreach (var (x, y, s, kind) in new[] { (.02f, 82f, 2.1f, 0), (.075f, 79f, 1.7f, 1), (.13f, 82f, 1.9f, 0), (.20f, 77f, 1.25f, 2), (.255f, 76f, 1.2f, 0), (.74f, 76f, 1.2f, 0), (.795f, 77f, 1.35f, 2), (.86f, 82f, 1.9f, 0), (.92f, 79f, 1.7f, 1), (.975f, 82f, 2.1f, 0) }) if (kind == 0) Fir(wide * x, y, s); else Tree(wide * x, y, s, kind == 1 ? 1 : 0); Rolling(80, 2.6f, 1, 2.6f, 0x6fae45); Disc(m, 79, 76, 5, 0xa6d86a, .8f, 6);
            Moose(m - 44, 82, 1.12f, 1); Boar(m + 52, 82.6f, 1.15f, -1); Boar(m + 76, 84, .6f, -1); Boar(m + 90, 83.4f, .58f, -1); Meadow(0x4f9638, 0x7cbf48, true); foreach (var (x, s) in new[] { (.06f, 1.3f), (.085f, .9f), (.17f, 1.1f), (.84f, 1.1f), (.93f, 1.4f), (.955f, 1f) }) { float a = wide * x, y = Rim(a) + 1; Line(0xfaf0dc, 2 * s, 1, a, y, a, y - 4 * s); Hill(a, y - 3.4f * s, 4 * s, 3.6f * s, 0xc9563a); foreach (var (q, b) in new[] { (-1.7f, 4.4f), (.3f, 5.6f), (2f, 4.3f) }) Disc(a + q * s, y - b * s, .55f * s, .45f * s, 0xfff3dc); }
        }
        // wide golden hills with a bison herd, cranes, an old tower-house
        void Great()
        {
            float m = wide / 2; Sky(58, 0x93cfe8, 0xfdeec6, 0x57c3c6, 0x2f97a6); Sunny(wide * .68f, 26, 8.5f, 0xffeeb0); Cloud(wide * .12f, 15, .9f, .85f); Cloud(wide * .42f, 10, .7f, .75f); Cloud(wide * .90f, 20, .7f, .75f); Hill(wide * .20f, 64, 120, 24, 0xa4cf9e); Hill(wide * .66f, 64, 150, 18, 0xb5d69b); Rolling(64, 3.4f, 1.2f, 3, 0xcfd46a); Rolling(72, 3, 1.6f, .4f, 0xdcc759);
            // the tower-house on its hill
            float q = m + 128; Hill(q, 72, 46, 14, 0xa9c552); House(q - 13, 60.4f, 1.05f, 0xc98a4f, 0xc9563a, 0xa96c3c); House(q + 15, 60.6f, .9f, 0xb97844, 0xc9563a, 0x9c5f35); Poly(0xb97844, .3f, q - 7, 60, q + 7, 60, q + 7, 40, q - 7, 40); Poly(0x9c5f35, .2f, q + 2.4f, 60, q + 7, 60, q + 7, 40, q + 2.4f, 40); for (int n = 0; n < 5; n++) Line(0x83502c, .5f, .8f, q - 7, 43 + 3.6f * n, q + 7, 43 + 3.6f * n); Poly(0xb84a30, .6f, q - 9.4f, 40.4f, q + 9.4f, 40.4f, q + 5, 31, q - 5, 31); Poly(0xd9683f, .5f, q - 5.4f, 31.4f, q + 5.4f, 31.4f, q, 19); Line(0x7b4a24, .9f, 1, q, 19, q, 12.6f); Poly(0x2c8f96, .2f, q + .4f, 12.6f, q + 6.4f, 13.4f, q + 4.8f, 14.8f, q + 6.4f, 16.2f, q + .4f, 16.6f); Poly(0xfdf3dc, .4f, q - 4.2f, 50.4f, q + 1.6f, 50.4f, q + 1.6f, 45, q - 4.2f, 45); Poly(0x5b3719, .2f, q - 3.2f, 49.6f, q + .6f, 49.6f, q + .6f, 46, q - 3.2f, 46); Line(0xfdf3dc, .5f, 1, q - 1.3f, 46, q - 1.3f, 49.6f); Line(0x8a5428, 1.2f, 1, q - 9, 53.4f, q + 9, 53.4f); for (int n = 0; n < 7; n++) Line(0xd9a769, .7f, 1, q - 8.4f + 2.8f * n, 53.4f, q - 8.4f + 2.8f * n, 57.6f); Line(0xd9a769, .8f, 1, q - 9, 57.8f, q + 9, 57.8f); Fir(q - 32, 64, .9f); Tree(q + 33, 65, .9f);
            foreach (var (x, y, s, way) in new[] { (-150f, 70f, .42f, 1), (-122f, 69f, .4f, 1), (-20f, 69.6f, .42f, -1), (8f, 70f, .4f, 1), (40f, 69f, .42f, 1) }) Bison(m + x, y, s, way); Rolling(81, 3, 1.1f, 5.2f, 0xb9c04c); for (int n = 0; n < 40; n++) Tuft(wide * (n + Dice(n, 61)) / 40, 80 + 6 * Dice(n, 62), .8f, n % 2 == 0 ? 0xe9d877 : 0xa9ad3e, n); Bison(m - 98, 82, 1.15f, 1); Bison(m - 140, 84, .95f, 1); Bison(m - 62, 78.6f, .6f, 1);
            Crane(m + 72, 80, 1.1f, 1); Crane(m + 90, 81, 1, -1); Deer(m - 188, 83, .9f, 1); Meadow(0x93ab3c, 0xd6cf60, true); foreach (var (x, y, s) in new[] { (.44f, 24f, .8f), (.475f, 21f, .8f), (.51f, 19f, .8f), (.545f, 21.6f, .8f), (.58f, 25f, .8f) }) Gull(wide * x, y, s);
        }
        // big leaves, a brook that falls, a toucan, capybaras, scarlet ibises
        void Jungle()
        {
            float m = wide / 2; Sky(70, 0xa9e0d8, 0xf4f6cc, 0x57c3c6, 0x1f8799); Sunny(m + 30, 24, 8, 0xfdf7c4, .8f); for (int n = 0; n < 16; n++) Jungletree(wide * (n + .5f) / 16 + 6 * Dice(n, 71), 74, .9f + .25f * Dice(n, 72), 0x8fc9a0, 0xa6d8ae, 0xc2e6bc); for (int y = 0; y < h; y++) { float mist = .34f * Near(((y + .5f) / k - 14) / 30); if (mist > 0) for (int x = 0; x < w; x++) Lay((y * w + x) * 3, 0xe6f6d6, mist); }
            // a ledge with the fall
            Poly(0x6f8a64, 1.5f, m - 34, 80, m + 66, 80, m + 58, 50, m + 40, 44, m - 4, 44, m - 26, 52); Poly(0x86a276, 1, m - 32, 78, m + 2, 78, m + 6, 46, m - 4, 45, m - 25, 53); Poly(0x5faf4a, 1.4f, m - 27, 51, m - 5, 43, m + 41, 43, m + 59, 50, m + 58, 53, m + 40, 47, m - 4, 47, m - 26, 55); Poly(0xd6f2f2, 1, m + 10, 44, m + 30, 44, m + 33, 80, m + 7, 80); foreach (float a in new[] { 13f, 18f, 24f, 28f }) Line(0xffffff, 1.1f, .9f, m + a, 46, m + a + .4f, 78);
            foreach (var (x, s, tone) in new[] { (.06f, 1.9f, 0), (.20f, 1.5f, 1), (.80f, 1.5f, 1), (.95f, 1.95f, 0) }) Jungletree(wide * x, 86, s, tone == 0 ? 0x2f7a3c : 0x3f8f48, tone == 0 ? 0x47994a : 0x5fae54, tone == 0 ? 0x7cc25a : 0x9ad46a); Rolling(84, 2, 1, 1.4f, 0x4f9e42); Poly(0x54bfc4, 2, m - 60, 100, m + 104, 100, m + 60, 84, m + 42, 80, m + 2, 80, m - 22, 85); Disc(m + 20, 81, 16, 3, 0xf2fbf8, .85f, 2); for (int n = 0; n < 9; n++) Line(0xd9f5ee, .8f, .7f, m - 30 + 12 * n, 87 + 3 * Dice(n, 73), m - 22 + 12 * n, 87 + 3 * Dice(n, 73));
            Capybara(m - 62, 85.6f, 1.2f, 1); Capybara(m - 92, 84.6f, 1, 1); Capybara(m - 42, 86.4f, .55f, 1); Ibis(m + 82, 87, 1.1f, -1); Ibis(m + 100, 85.6f, 1, -1); Ibis(m + 64, 84, .8f, 1);
            // a branch from the left with the toucan, lianas, leaves in front
            Line(0x6f5334, 2.6f, 1, -4, 30, 40, 37, 76, 35); Line(0x8a6a44, .9f, .8f, -4, 29.2f, 40, 36.2f, 76, 34.4f); Toucan(60, 34.6f, 1.35f, 1); foreach (var (x, l) in new[] { (22f, 22f), (92f, 30f), (wide - 90, 26f), (wide - 30, 32f) }) { Line(0x3f8f48, .9f, 1, x, 0, x + 1.6f, l * .5f, x - .6f, l); for (int n = 1; n < 6; n++) Disc(x + (n % 2 == 0 ? 1.8f : -1.2f), l * n / 6, 1.7f, 1, n % 2 == 0 ? 0x5fae54 : 0x3f8f48); }
            Shoreline(0x3f8a3a); foreach (var (x, s, turn, c) in new[] { (-2f, 2.1f, -.95, 0x2f7f3e), (4f, 1.9f, -.35, 0x3f9648), (30f, 1.4f, -1.25, 0x57ac50), (62f, 1.2f, -.7, 0x3f9648), (wide + 2, 2.1f, Math.PI + .95, 0x2f7f3e), (wide - 4, 1.9f, Math.PI + .35, 0x3f9648), (wide - 34, 1.4f, Math.PI + 1.25, 0x57ac50), (wide - 66, 1.2f, Math.PI + .7, 0x3f9648) }) Frond(x, 99, s, turn, c, 0x8fcf6a); foreach (var (x, c) in new[] { (44f, 0xff6f8a), (52f, 0xff8fa3), (wide - 48, 0xffb03a), (wide - 56, 0xffc65a) }) Flower(x, Rim(x) - 1, 1.7f, c);
        }
        // white cliffs full of birds, penguins on the stones, a tortoise
        void Birds()
        {
            float m = wide / 2; Sky(64, 0x8accea, 0xf6f4de, 0x4fbcc8, 0x1a7f96); Sunny(wide * .80f, 24, 8, 0xfff2bf); Cloud(wide * .30f, 12, .8f, .85f); Cloud(wide * .66f, 18, .6f, .75f); Cloud(wide * .94f, 34, .7f, .7f); Waves(64, 0x1b7485, 0xd9f5ee, 1);
            void Cliff(float x0, float x1, float top, float foot, int seed)
            {
                Poly(0xcfd3cc, 1, x0 - 3, foot, x1 + 3, foot, x1, top + 2, x0, top + 2); Poly(0xb2b8b2, .8f, x0 + (x1 - x0) * .62f, foot, x1 + 3, foot, x1, top + 2, x0 + (x1 - x0) * .7f, top + 2); int rows = (int)((foot - top) / 7); for (int n = 1; n <= rows; n++) { float y = top + 2 + 6.6f * n, a = x0 + 2 + 5 * Dice(n, seed), b = x1 - 2 - 5 * Dice(n, seed + 1); Line(0x8f9790, .9f, .8f, a, y, b, y); for (int q = 0; q < (b - a) / 6; q++) if (Dice(q, seed + n) < .72f) { float e = a + 2 + 6 * q + 2 * Dice(q, seed + n + 9); Disc(e, y - 1.5f, 1.25f, 1.5f, 0xfffdf6); Disc(e + .7f, y - 3, .85f, .8f, 0xfffdf6); Disc(e - .7f, y - 1.3f, .8f, .9f, 0x59646c); } }
                Poly(0x6fae45, 1.4f, x0 - 1, top + 1, x1 + 1, top + 1, x1, top + 3, x0, top + 3); Poly(0x9ad152, 1, x0, top, x1, top, x1, top + 1, x0, top + 1);
            }
            Cliff(m - 190, m - 128, 30, 74, 81); Cliff(m - 130, m - 96, 46, 76, 85); Cliff(m + 92, m + 130, 48, 76, 89); Cliff(m + 128, m + 196, 36, 74, 93); Palm(m - 168, 31, .9f); Tree(m + 172, 36.6f, .8f); Bush(m + 150, 37, .9f, true); Disc(m, 80, 180, 7, 0x8fe0d6, .6f, 6);
            Poly(0xf4dda6, 2.4f, m - 84, 90, m + 86, 90, m + 62, 73, m - 58, 73); Disc(m, 76, 50, 2.6f, 0xfdeec6, .8f, 3); Boulder(m - 52, 78, 1.25f, 0xa3aaa4, 0x7c847e); Boulder(m + 56, 78, 1.05f, 0xa3aaa4, 0x7c847e); Penguin(m - 52, 69.4f, 1, 1); Penguin(m - 34, 80, 1.25f, 1); Penguin(m - 20, 79, 1.05f, -1); Penguin(m - 8, 80.6f, .72f, 1); Tortoise(m + 28, 80.6f, 1.2f, -1);
            Frigate(m + 4, 30, 1.15f, 1); Frigate(m + 74, 20, .7f, -1); foreach (var (x, y, s) in new[] { (.24f, 20f, .9f), (.28f, 27f, .7f), (.36f, 36f, .8f), (.60f, 40f, .8f), (.70f, 30f, .7f), (.74f, 44f, .9f), (.415f, 20f, .6f) }) { Gull(wide * x, y, s); Line(0xffffff, .6f * s, .9f, wide * x - 4.6f * s, y - 2.2f * s, wide * x - 2 * s, y - 3.1f * s, wide * x, y - .5f * s, wide * x + 2 * s, y - 3.1f * s, wide * x + 4.6f * s, y - 2 * s); } Meadow(0x6fb13a, 0x9ad152, true);
        }
        // the volcano, golden grass, acacias, an elephant with its calf, giraffes, zebras
        void Warm()
        {
            float m = wide / 2; Sky(70, 0xf6b56a, 0xfff0c4, 0x57c3c6, 0x2f97a6); Sunny(wide * .22f, 34, 10, 0xfff2b8, .9f); foreach (var (x, y, s) in new[] { (.40f, 14f, .8f), (.90f, 22f, .7f) }) Cloud(wide * x, y, s, .55f); Hill(wide * .10f, 70, 90, 12, 0xd9a468); Hill(wide * .45f, 70, 90, 9, 0xdba86c);
            float q = m + 84; for (int n = 0; n < 7; n++) { float t = n / 6f; Disc(q + 4 + 26 * t * t + 3 * Dice(n, 101), 24 - 21 * t, 5 + 8 * t, 4 + 4.6f * t, n % 2 == 0 ? 0xb99a92 : 0xcfb2a4, .75f - .3f * t, 4); } Poly(0x8d5f4c, 1, q - 74, 74, q - 30, 46, q - 11, 24, q + 11, 24, q + 32, 46, q + 78, 74); Poly(0x74493c, .8f, q + 2, 24, q + 11, 24, q + 32, 46, q + 78, 74, q + 14, 74, q + 18, 52); Disc(q, 24.4f, 11, 2.2f, 0x4f2f2a); Disc(q, 24.8f, 8, 1.3f, 0xff8a3a); Disc(q, 22, 15, 8, 0xffa04a, .45f, 8); Line(0xff7a2e, 2.2f, 1, q - 3, 25, q - 7, 36, q - 4, 46, q - 12, 58); Line(0xffd26a, .9f, 1, q - 3, 25, q - 7, 36, q - 4, 46, q - 11.6f, 57);
            Rolling(72, 2, 1.2f, 2, 0xe6b954); foreach (var (x, y, s) in new[] { (.30f, 72f, .55f), (.47f, 72f, .5f), (.62f, 73f, .55f) }) Acacia(wide * x, y, s, 0x93a04a, 0xb6bb5a); Rolling(80, 2.6f, 1, .6f, 0xeac45c); Acacia(m - 166, 84, 1.75f); Acacia(m + 176, 85, 1.6f); for (int n = 0; n < 46; n++) Tuft(wide * (n + Dice(n, 103)) / 46, 79 + 7 * Dice(n, 104), .85f, n % 2 == 0 ? 0xf6dc85 : 0xc79a3c, n + 5);
            Elephant(m - 64, 83, 1.12f, 1); Elephant(m - 106, 84, .55f, 1); Giraffe(m + 30, 81, 1, 1); Giraffe(m + 2, 80, .72f, 1); Horse(m + 92, 83, .92f, -1, 0xf9f3e6, 0x3a322e, false, true); Horse(m + 126, 84.4f, .9f, -1, 0xf9f3e6, 0x3a322e, true, true); Shoreline(0xd9a840); for (int n = 0; n < (int)(wide / 4); n++) { float x = 4 * n + 3 * Dice(n, 105); Tuft(x, Rim(x) + 2.4f, 1.15f, n % 3 == 0 ? 0xfbe69a : n % 3 == 1 ? 0xe9bf58 : 0xb98a34, n + 60); }
        }
        // a ring of sand with palms round a lagoon; below the water corals, a turtle, a ray, fishes
        void Atoll()
        {
            float m = wide / 2; Sky(40, 0x7fcbec, 0xf6f6e0, 0x3fb9cf, 0x0f6f92); Sunny(wide * .74f, 18, 7, 0xfff2bf); Cloud(wide * .16f, 12, .8f, .85f); Cloud(wide * .50f, 9, .6f, .8f); Cloud(wide * .90f, 22, .6f, .75f); Disc(m, 46, 196, 8.4f, 0x9be9dc, .8f, 3); Disc(m, 45.4f, 176, 6.4f, 0xf6e2ae); Disc(m, 44.6f, 176, 5.4f, 0xfdf0cc); Disc(m, 45.4f, 142, 3.8f, 0x5fd6cf); Disc(m - 20, 44.6f, 80, 1.2f, 0xbdf3e9, .8f);
            foreach (var (x, s) in new[] { (-168f, 1f), (-158f, 1.25f), (-146f, .85f), (-96f, .6f), (-88f, .7f), (92f, .7f), (100f, .6f), (148f, .9f), (158f, 1.3f), (170f, 1f) }) { float y = 45 - (Math.Abs(x) < 120 ? 3.4f : 0) + 1; Bush(m + x + 4, y, .55f * s); Palm(m + x, y, s); } Ship(m + 34, 44.4f, .34f, 0xd9543c, -1);
            // the edge of the water and what is under it
            for (int y = 0; y < h; y++) { float t = (y + .5f) / k; if (t < 50) continue; for (int x = 0; x < w; x++) { float a = (x + .5f) / k, edge = 55 + 1.1f * (float)Math.Sin(a * .09f) + .6f * (float)Math.Sin(a * .21f + 1); if (t < edge) continue; float deep = Near((t - edge) / (100 - edge)), ray = .10f * Near((float)Math.Sin(a * .045f + t * .03f) * 1.4f - .3f) * (1 - deep); int at = (y * w + x) * 3; Lay(at, 0x35b4c6, 1); Lay(at, 0x0f6a90, .82f * deep); Lay(at, 0xd9fbf4, ray); if (t < edge + 1.1f) Lay(at, 0xe9fffa, .85f); } }
            Shoreline(0xe9d3a0); for (int n = 0; n < 26; n++) { float x = wide * (n + Dice(n, 111)) / 26, d = Math.Abs(x - m) / m; if (d < .44f) continue; float y = Rim(x) + 1, s = .9f + .8f * Dice(n, 112); int c = n % 4 == 0 ? 0xff7f7a : n % 4 == 1 ? 0xffb35a : n % 4 == 2 ? 0xc98be0 : 0xff9fc0; if (n % 3 == 0) { for (int q = 0; q < 5; q++) { float a = (q - 2) * .42f; Line(c, 1.5f * s, 1, x, y, x + 4 * s * (float)Math.Sin(a), y - 5 * s * (float)Math.Cos(a), x + 6.4f * s * (float)Math.Sin(a * 1.25f), y - 9 * s * (float)Math.Cos(a)); } } else if (n % 3 == 1) { Disc(x, y - 2 * s, 5 * s, 4 * s, c); for (int q = 0; q < 4; q++) Line(Darker(c, .84f), .6f * s, .8f, x + (-3 + 2 * q) * s, y - 4.6f * s, x + (-3.6f + 2.4f * q) * s, y - .4f * s); } else for (int q = 0; q < 4; q++) Line(q % 2 == 0 ? 0x3f9a62 : 0x5fb86e, 1.2f * s, 1, x + 1.6f * q, y, x + 1.6f * q + 1.4f * (float)Math.Sin(q + n), y - 4 * s, x + 1.6f * q - .6f, y - (7 + 2 * Dice(q, n)) * s); }
            Turtle(m - 116, 69, 1.35f, 1); Ray(m + 118, 71, 1.5f, -1); foreach (var (x, y, c, s) in new[] { (-40f, 68f, 0xffb03a, 1f), (-28f, 73f, 0xffb03a, .9f), (-50f, 75f, 0xffb03a, .85f), (38f, 66f, 0x5a7fe0, 1f), (50f, 70f, 0x5a7fe0, .9f), (58f, 65f, 0x5a7fe0, .8f), (-168f, 63f, 0xff7f9a, .9f), (-156f, 67f, 0xff7f9a, .8f), (166f, 66f, 0xffd24a, 1f) }) Fish(m + x, y, s, x < 0 ? 1 : -1, c, 0xfff6e0); foreach (var (x, y) in new[] { (-100f, 62f), (-97f, 59.6f), (-99f, 57.6f), (30f, 62f) }) { Disc(m + x, y, 1, 1, 0xe9fffa, .7f); Disc(m + x, y, .55f, .55f, 0x6fd0d8, .8f); }
        }
    }
}
