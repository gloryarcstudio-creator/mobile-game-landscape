// Step U798: the moon on the sea. The page set a round picture of it upright in the water, like a plate; now it lies on the water, and the small waves cut it into bars that pull apart toward the one who looks and go
// over into the path of light. Here are its picture and the strip of sea it is drawn on; Shaders/Moonlight draws the waves in it. Where the moon stands is MoonPath's business.
using System;

namespace TerraMir.Core
{
    public static class Moonlight
    {
        public const int SIDE = 128;                 // the picture's side; the moon's radius in it is RIM of the whole
        public const double RIM = 30.0 / 64, ROOM = 1.7;        // how many radii of water beside the moon the strip holds

        // the picture as rows of red, green, blue (linear) and how much of it there is, from the top; pixel: MoonPath.Pixel or LunarEclipse.Picture on the page's 64 × 64, 0…1
        public static void Draw(Action<double, double, double[]> pixel, byte[] into)
        {
            var o = new double[4]; var seen = new double[SIDE * SIDE * 3]; for (int y = 0; y < SIDE; y++) for (int x = 0; x < SIDE; x++)
            {
                double r = 0, g = 0, b = 0, a = 0; for (int k = 0; k < 4; k++) { pixel((x + .25 + .5 * (k & 1)) * 64 / SIDE - .5, (y + .25 + .5 * (k >> 1)) * 64 / SIDE - .5, o); r += o[0] * o[3]; g += o[1] * o[3]; b += o[2] * o[3]; a += o[3]; }
                int q = (y * SIDE + x) * 4; if (a > 1e-6) { r /= a; g /= a; b /= a; } int s = q / 4 * 3; seen[s] = r; seen[s + 1] = g; seen[s + 2] = b; into[q + 3] = Byte(a / 4);
            }
            Soften(seen, into);
        }
        // the page's seas of the moon are discs with a sharp edge: each point becomes the mean of those around it that are on the moon
        static void Soften(double[] seen, byte[] into)
        {
            const int R = 4; for (int y = 0; y < SIDE; y++) for (int x = 0; x < SIDE; x++)
            {
                double r = 0, g = 0, b = 0, w = 0; for (int j = Math.Max(0, y - R); j <= Math.Min(SIDE - 1, y + R); j++) for (int i = Math.Max(0, x - R); i <= Math.Min(SIDE - 1, x + R); i++) { int at = j * SIDE + i; double much = into[at * 4 + 3] * (1 - ((i - x) * (i - x) + (j - y) * (j - y)) / (2.0 * R * R + 2)); r += seen[at * 3] * much; g += seen[at * 3 + 1] * much; b += seen[at * 3 + 2] * much; w += much; }
                int q = (y * SIDE + x) * 4; if (w > 0) { r /= w; g /= w; b /= w; } into[q] = Byte(Evening.ToLinear(r)); into[q + 1] = Byte(Evening.ToLinear(g)); into[q + 2] = Byte(Evening.ToLinear(b));
            }
        }
        static byte Byte(double v) => (byte)Math.Max(0, Math.Min(255, Math.Round(v * 255)));

        // the strip: the moon's radius across the view and along it on the water (it lies flat, so it is longer to look round), how far the strip goes beyond the moon and toward the viewer, half its width.
        // high: the eye over the sea; steep: the angle under which the moon is seen; far: the way to it; low: the angle at the lower edge of the picture
        public static void Strip(double high, double steep, double far, double low, out double across, out double along, out double beyond, out double toward, out double wide)
        {
            across = far * .032; along = across * .9 / Math.Sin(steep); beyond = along * ROOM; toward = Math.Max(along * ROOM, high / Math.Tan(steep) - high / Math.Tan(Math.Min(1.5, low))); wide = across * ROOM * 1.5;
        }
    }
}
