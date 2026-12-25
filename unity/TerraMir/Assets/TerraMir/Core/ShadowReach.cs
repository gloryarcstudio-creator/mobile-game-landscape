// Step U869: how far from the camera the shadows have to reach. The shadow map is spread over all of that way: too far, and near the camera shadows are coarse; too near, and the farther half of the
// picture has none. So it follows the camera: the farthest ground in the picture and a little more, in steps, because each change moves the edges of the shadows a little.
using System;

namespace TerraMir.Core
{
    public static class ShadowReach
    {
        public const double LEAST = 24, STEP = 1.18, SPARE = 1.12;      // so far at least; the next step; more than the farthest ground, since Unity lets shadows fade before they end

        // the farthest ground in a corner of the picture, from a camera dist from the place it looks at and pitch above it; angle: from the picture's lower edge to its upper; aspect: width / height
        public static double Ground(double dist, double pitch, double angle, double aspect)
        {
            double t = Math.Tan(angle / 2), s = Math.Sin(pitch), c = Math.Cos(pitch), down = s - t * c; if (down < .05) return double.PositiveInfinity;      // the horizon is in the picture, or nearly
            return dist * s / down * Math.Sqrt(1 + t * t * (1 + aspect * aspect));
        }

        public static double For(double dist, double pitch, double angle, double aspect, double most)
        {
            double far = Ground(dist, pitch, angle, aspect) * SPARE, reach = LEAST; while (reach < far && reach < most) reach *= STEP; return Math.Min(reach, most);
        }
    }
}
