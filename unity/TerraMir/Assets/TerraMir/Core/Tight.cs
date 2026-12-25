// Step U868: numbers in fewer bytes, as graphics chips read them (Runtime/Slim): a float in 16 bits, a direction or a share in 8 or 16. All one way and back, so that a test can say how much is lost.
using System;

namespace TerraMir.Core
{
    public static class Tight
    {
        // a float of 16 bits (IEEE 754 binary16), to the nearest; what is too large becomes the largest there is
        public static ushort Half(float x)
        {
            int b = BitConverter.SingleToInt32Bits(x), sign = b >> 16 & 0x8000, a = b & 0x7fffffff; if (a > 0x7f800000) return 0; if (a >= 0x477ff000) return (ushort)(sign | 0x7bff);
            if (a < 0x38800000) return (ushort)(sign | (int)(Math.Abs(x) * 16777216f + .5f));      // below 2⁻¹⁴: even steps of 2⁻²⁴
            return (ushort)(sign | (a - 0x38000000 + 0x1000 >> 13));
        }
        public static float Full(ushort h) { int e = h >> 10 & 31, m = h & 1023; double v = e == 0 ? m * Math.Pow(2, -24) : (1 + m / 1024.0) * Math.Pow(2, e - 15); return (float)((h & 0x8000) != 0 ? -v : v); }

        // −1..1 in a byte (SNorm8), 0..1 in two (UNorm16)
        public static byte Side(float x) => (byte)(sbyte)(x <= -1 ? -127 : x >= 1 ? 127 : (int)(x * 127 + (x < 0 ? -.5f : .5f)));
        public static float Side(byte b) => Math.Max(-1, (sbyte)b / 127f);
        public static ushort Share(float x) => (ushort)(x <= 0 ? 0 : x >= 1 ? 65535 : (int)(x * 65535 + .5f));
        public static float Share(ushort s) => s / 65535f;

        // side by side in 32 bits, the first in the lowest
        public static uint Pair(ushort a, ushort b) => (uint)(a | b << 16);
        public static uint Way(float x, float y, float z) => (uint)(Side(x) | Side(y) << 8 | Side(z) << 16);
    }
}
