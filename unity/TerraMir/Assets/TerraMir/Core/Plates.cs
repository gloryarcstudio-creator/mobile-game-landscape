// Step U828: the plates of the interface. They were flat rectangles with tiny corners; now a sheet is parchment in a wooden frame, a button has an edge to be pressed down, a card lies on the sheet
// with a shadow. Each is drawn for the size of this screen, as a picture whose corners stay and whose middle stretches; the shadow, the edge and the frame lie outside of the place the plate is given.
using System;

namespace TerraMir.Core
{
    public static class Plates
    {
        public sealed class Look
        {
            public int Top, Low, Line, Edge;            // the face from above to below, the line round it, the edge under it
            public float Round = 8, Thick = 2, Blur = 3, Fall = 1, Dark = .26f, Frame, Worn;      // points: corners, the edge's height, the shadow's softness and fall; its strength; the frame's width; how brown the rim of old paper is
            public bool Down, Open;                     // pressed: lower, and no edge; a frame with nothing in it
            public int Glow;                            // step U863: nothing but a line round the place, and light of this colour about it
        }
        public sealed class Picture { public byte[] Px; public int W, H, Side, Up, Low, OutSide, OutUp, OutLow; }      // four bytes a pixel, the lowest row first; the corners' sizes and how far it goes beyond its place

        public static readonly Look
            Paper = new Look { Top = 0xfffdf6, Low = 0xf7ecd5, Line = 0xdfcda5, Edge = 0xc9b283 }, Green = new Look { Top = 0xf4f8e8, Low = 0xe1ecd0, Line = 0xc0d0a5, Edge = 0xa6b98a },
            Teal = new Look { Top = 0x2c8088, Low = 0x1b5f66, Line = 0x16525a, Edge = 0x0f3d44 }, Pressed = new Look { Top = 0x1d666d, Low = 0x226f77, Line = 0x124950, Edge = 0x0f3d44, Down = true },
            Gold = new Look { Top = 0xffe592, Low = 0xf9c856, Line = 0xdd9f33, Edge = 0xb8771d }, Card = new Look { Top = 0xfffdf7, Low = 0xfbf4e3, Line = 0xe5d6b3, Thick = 0, Blur = 2.5f, Dark = .20f },
            Note = new Look { Top = 0x277881, Low = 0x1b6068, Line = 0x15505a, Thick = 0, Dark = .30f }, Brick = new Look { Top = 0xb9503a, Low = 0x9c3a26, Line = 0x7f2b1a, Thick = 0, Dark = .30f },
            Sheet = new Look { Top = 0xf8f0dd, Low = 0xf0e4c9, Line = 0xb8996a, Edge = 0x5c3a1e, Round = 7, Thick = 1.5f, Blur = 7, Fall = 3, Dark = .38f, Frame = 6.5f, Worn = .16f },
            Rim = new Look { Edge = 0x5c3a1e, Round = 7, Thick = 1.5f, Blur = 4, Fall = 2, Dark = .26f, Frame = 4.5f, Open = true },                  // round a map
            Halo = new Look { Glow = 0xffc433, Line = 0xffd452, Thick = 0, Blur = 8, Fall = 0, Dark = 0, Open = true },      // round what is to be pressed next
            Groove = new Look { Top = 0xcfc3a4, Low = 0xe2d8bd, Line = 0xb7a983, Round = 2, Thick = 0, Dark = 0 }, Fill = new Look { Top = 0x3c979f, Low = 0x1f6b73, Line = 0x185860, Round = 2, Thick = 0, Dark = 0 },     // how far something is: its trough, on its way, full
            Full = new Look { Top = 0xf9cb62, Low = 0xe59c2c, Line = 0xc98420, Round = 2, Thick = 0, Dark = 0 }, Thumb = new Look { Top = 0xb98450, Low = 0x94602f, Line = 0x6d4320, Round = 3.5f, Thick = 0, Dark = 0 };           // of a list
        const int WOOD = 0xa9713f, WOOD_LOW = 0x86532b, LIGHT = 0xd9a769, SHADE = 0x2a1c0c, CORE = 8;

        public static Picture Draw(Look k, float u)
        {
            float all = k.Round + k.Frame; int side = Up((k.Frame + k.Blur) * u), up = Up((k.Frame + Math.Max(.5f, k.Blur - k.Fall)) * u), low = Up((k.Frame + k.Thick + k.Blur + k.Fall) * u), r = Up((k.Round + 1) * u), w = 2 * (side + r) + CORE, h = up + low + 2 * r + CORE;
            var o = new Picture { Px = new byte[w * h * 4], W = w, H = h, Side = side + r, Up = up + r, Low = low + r, OutSide = side, OutUp = up, OutLow = low }; float x0 = side, x1 = w - side, y0 = up, y1 = h - low, down = k.Down ? k.Thick * u * .8f : 0, f = k.Frame * u;
            float Away(float x, float y, float wider, float lower, float round) { float cx = (x0 + x1) / 2, cy = (y0 + y1) / 2 + lower, qx = Math.Abs(x - cx) - (x1 - x0) / 2 - wider + round, qy = Math.Abs(y - cy) - (y1 - y0) / 2 - wider + round, ax = Math.Max(qx, 0), ay = Math.Max(qy, 0); return (float)Math.Sqrt(ax * ax + ay * ay) + Math.Min(Math.Max(qx, qy), 0) - round; }
            for (int py = 0; py < h; py++) for (int px = 0; px < w; px++)
            {
                float x = px + .5f, y = py + .5f, a = 0, cr = 0, cg = 0, cb = 0;
                void Lay(int colour, float on) { if (on <= 0) return; float b = a * (1 - on), sum = on + b; cr = ((colour >> 16 & 255) * on + cr * b) / sum; cg = ((colour >> 8 & 255) * on + cg * b) / sum; cb = ((colour & 255) * on + cb * b) / sum; a = sum; }
                if (k.Glow != 0)
                {
                    float d = Away(x, y, 0, 0, k.Round * u) / u, light = Near(d > 0 ? 1 - d / k.Blur : 1 + d / 2.5f); Lay(k.Glow, .8f * light * light); Lay(k.Line, Near(1.3f * u + .5f - Math.Abs(d - 1.4f) * u));
                    int to = ((h - 1 - py) * w + px) * 4; o.Px[to] = (byte)(cr + .5f); o.Px[to + 1] = (byte)(cg + .5f); o.Px[to + 2] = (byte)(cb + .5f); o.Px[to + 3] = (byte)(a * 255 + .5f); continue;
                }
                float e = Away(x, y, 0, down, k.Round * u), face = Near(.5f - e), hole = k.Open ? 1 - face : 1;
                if (k.Dark > 0) { float s = Near(1 - (Away(x, y, f, (k.Down ? 0 : k.Thick * u) + k.Fall * u, all * u) + k.Blur * u * .6f) / (k.Blur * u * 1.6f)); Lay(SHADE, k.Dark * s * s * (3 - 2 * s) * hole); }
                if (k.Thick > 0 && !k.Down) Lay(k.Edge, Near(.5f - Away(x, y, f, k.Thick * u, all * u)) * hole);
                float t = Near((y - y0) / (y1 - y0));
                if (f > 0)
                {
                    float d = Away(x, y, f, 0, all * u), on = Near(.5f - d) * hole; Lay(Mix(WOOD, WOOD_LOW, t), on); Lay(k.Edge, on * .75f * Near(1.5f + d / u)); Lay(LIGHT, on * .55f * Near(1 - Math.Abs(d / u + 1.9f)) * (1 - .8f * t)); Lay(k.Edge, on * .45f * Near(1 - Math.Abs(d / u + k.Frame - .3f)));
                    if (k.Frame > 6) { Lay(k.Edge, on * .26f * Near(1 - Math.Abs(d / u + 3.3f) * 1.7f)); Lay(k.Edge, on * .20f * Near(1 - Math.Abs(d / u + 4.6f) * 2.2f)); Lay(LIGHT, on * .30f * Near(1 - Math.Abs(d / u + 5.6f) * 1.6f)); }      // step U966: the grain of the wood runs along it
                }
                int c = Mix(k.Top, k.Low, t); if (k.Open) { Lay(SHADE, face * .34f * (float)Math.Pow(Near(1 + e / (5 * u)), 2)); face = 0; }     // the frame's shadow on what it holds
                if (k.Worn > 0) c = Mix(c, 0x8a5a2a, k.Worn * (float)Math.Pow(Near(1 + e / (9 * u)), 2)); Lay(c, face); Lay(k.Line, face * .85f * Near(1.4f + e / u)); if (!k.Down && f == 0) Lay(0xffffff, face * (k.Thick > 0 ? .38f : .5f) * Near(1 - Math.Abs(e / u + 1.9f)) * Near(1 - (y - y0) / (k.Round * u)));
                int at = ((h - 1 - py) * w + px) * 4; o.Px[at] = (byte)(cr + .5f); o.Px[at + 1] = (byte)(cg + .5f); o.Px[at + 2] = (byte)(cb + .5f); o.Px[at + 3] = (byte)(a * 255 + .5f);
            }
            return o;
        }

        static int Up(float v) => (int)Math.Ceiling(v - 1e-3f);
        static float Near(float v) => v < 0 ? 0 : v > 1 ? 1 : v;
        static int Mix(int a, int b, float t) => (int)((a >> 16 & 255) + ((b >> 16 & 255) - (a >> 16 & 255)) * t + .5f) << 16 | (int)((a >> 8 & 255) + ((b >> 8 & 255) - (a >> 8 & 255)) * t + .5f) << 8 | (int)((a & 255) + ((b & 255) - (a & 255)) * t + .5f);
    }
}
