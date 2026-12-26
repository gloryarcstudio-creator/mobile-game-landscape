// The rainbow after the rain (step U82), the prototype's rbGeo colours and updateRainbow: once it has rained hard
// (k > .6), when the rain is clearing (the next weather clear, k below .45) and it is not evening (eve < .4), a rainbow
// stands over the place the camera looks at for 42 s and is told. It fades in over 5 s and out over the last 7 s,
// paler in the evening, and keeps 3 cells beyond that place as the camera turns, at the sea's level less .4. The arc
// (inner radius 5.4, outer 7, half a ring) goes from violet inside to red outside through seven bands, its colours
// blending in linear light; it fades at its rims and toward the ground at both ends.
using System;

namespace TerraMir.Core
{
    public sealed class Rainbow
    {
        public const double LEN = 42, R0 = 5.4, R1 = 7;   // RB_LEN; RingGeometry(5.4, 7, 56, 7, 0, PI)
        public const int SEG = 56, RINGS = 7;
        public const string TOAST = "Дождь прошёл, над поселением радуга";
        public static readonly int[] BAND = { 0x8a5cf0, 0x4f86e8, 0x49c2e0, 0x5fcf6a, 0xf5e04a, 0xf7a23c, 0xef5a4a };

        public double T, X, Z;   // rbT: seconds left; rbX, rbZ: the point the camera looked at when it came
        public bool Ready;       // rbReady: it has rained hard enough
        public double[] Top;     // step U902: the top of the campaign's bow (Core/Bow) as last drawn; null: the page's ring
        public event Action<string, float> Toast;

        // updateRainbow(dt)
        public void Update(double dt, Weather w, double eve, double camX, double camZ)
        {
            if (w.Rain(.6)) Ready = true;
            if (Ready && w.Cur == "rain" && w.Kind == "clear" && w.K < .45 && eve < .4)
            {
                Ready = false; T = LEN; X = camX; Z = camZ;
                Toast?.Invoke(TOAST, 3.4f);
            }
            if (T <= 0) return;
            T -= dt;
        }

        public bool On => T > 0;

        // a: in over 5 s, out over the last 7, paler in the evening; the material's opacity is .85 a, shown while a > .01
        public static double Fade(double t, double eve) => Math.Min(1, (LEN - t) / 5) * Math.Min(1, t / 7) * (1 - eve * .8);

        // where it stands (in the prototype's coordinates) and its turn: 3 beyond the point, facing the camera's yaw
        public void Place(double yaw, out double x, out double y, out double z)
        {
            x = X + Math.Sin(yaw) * 3; y = LandShape.WATER - .4; z = Z + Math.Cos(yaw) * 3;
        }

        // the colour (linear r, g, b) and alpha at (x, y) in the arc's plane
        public static double[] Color(double x, double y)
        {
            double r = Math.Sqrt(x * x + y * y), u = TerraMath.Clamp((r - R0) / (R1 - R0), 0, 1), th = Math.Atan2(y, x), f = u * (BAND.Length - 1);
            int q = Math.Min(BAND.Length - 2, (int)Math.Floor(f));
            var c = Evening.Mix(BAND[q], BAND[q + 1], f - q);
            return new[] { c[0], c[1], c[2], Math.Sin(u * Math.PI) * Math.Min(1, Math.Sin(th) * 2.2) };
        }
    }
}
