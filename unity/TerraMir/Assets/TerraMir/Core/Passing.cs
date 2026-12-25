// Step U825: what flies between the camera and the place it looks at. Close to the ground a condor, a swallow or a crow that crossed the view filled half of the picture, or all of it for a moment. Now such
// a flier grows see-through as it comes near and is gone before it covers the place; its shadow goes on over the ground. The camera looks down at the plane y = AIM; the measure is the part of the way to that place
// at which something is: 0 at the camera, 1 at the place. Runtime/Draws finds the fliers, Shaders/SmoothPassing draws them.
using System;

namespace TerraMir.Core
{
    public static class Passing
    {
        public const double AIM = 1.2;                    // the camera's place is held at this height (CameraRig.Apply)
        public const double GONE = .42, WHOLE = .52;      // nearer than GONE nothing is left of it, beyond WHOLE all of it is there
        public const double ABOVE = 1.7;                  // so high over the ground it flies or sits on a tree's crown: never a thing that stands on the ground
        public const double FAR = 34;                     // from farther away no flier comes so near

        // how much of it is there at this part of the way
        public static double Kept(double part) => Soft((part - GONE) / (WHOLE - GONE)); static double Soft(double k) { k = Math.Max(0, Math.Min(1, k)); return k * k * (3 - 2 * k); }
        public const double SEA = .9;                     // over the water the measure is its surface, not the sea floor
        public const double LOW = .7;                     // on a walk (Core/Stroll) the camera is so low itself
        public static bool Flies(double y, double ground, double above = ABOVE) => y - Math.Max(ground, SEA) > above;
        // what belongs to the tree or the roof it is on stays with it: nests and the young in them, twigs, houses on poles
        static readonly string[] STAY = { "nest", "chick", "twig", "branch", "stone", "tel", "straw" };
        public static bool Meant(string model) { foreach (var s in STAY) if (model.Contains(s)) return false; return true; }
        // the way from a camera at height y that looks down by `down` (the y of its direction, one long); 0: it looks past the ground
        public static double Way(double y, double down) => down < -.1 && y > AIM ? (y - AIM) / -down : 0;
        // for the shader: x·a + y·b + z·c + d is 0 at GONE and 1 at WHOLE, for a camera at p that looks along f; the shader makes it soft
        public static double Kept(double[] plane, double x, double y, double z) => Soft(x * plane[0] + y * plane[1] + z * plane[2] + plane[3]);
        public static double[] Plane(double px, double py, double pz, double fx, double fy, double fz, double way)
        {
            double k = 1 / (way * (WHOLE - GONE)); return new[] { fx * k, fy * k, fz * k, -(px * fx + py * fy + pz * fz) * k - GONE / (WHOLE - GONE) };
        }
        // so far the camera must be to see a flier at height y whole, in the middle of the picture
        public static double Room(double y, double pitch) => (y - AIM) / Math.Max(.2, Math.Sin(pitch)) / (1 - WHOLE - .10);
    }
}
