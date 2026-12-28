// Step U1012: the tall plants of the warm lands part before whoever stands or walks among them. Golden grass and torch ginger came up through the bodies of the beasts that lie in them, and hid a rhinoceros in its
// wallow altogether. Shaders/Lawn bends the plants beside a body away from it and lowers those under it; once it has gone on they stand up again.
using System;

namespace TerraMir.Core
{
    public sealed class Parting
    {
        public const int MOST = Spreads.MOST;                       // as many the shader looks at
        public const double SOFT = .36, LOW = .80, AWAY = .42;      // how far beyond a body plants still give way, how much of its height one under it loses, how far the head of one beside it leans away
        public const double ASIDE = .50;                            // so much farther than the grass the tall plants keep from what lies on the ground (Core/Spreads)
        const double THIN = .07;                                    // nothing gives way to a lizard

        readonly LandShape land; readonly Spreads bodies = new Spreads();      // they are found again from frame to frame as a cloth is
        public Parting(LandShape land) { this.land = land; }
        public int Count => bodies.Count;

        // tall plants grow in this cell
        bool Overgrown(double x, double z) { int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j) || land.Climate == null) return false; int c = land.Climate[land.Idx(i, j)]; return c == Dweller.SAND || c == Dweller.JUNGLE; }

        // once a frame: those round the eye, told to give (the nearest first when there are too many). Returns how many
        public int Step(double x, double z, double far, double dt, Action<int, Spreads.Place> give)
        {
            bodies.Step(dt); var all = land.Around;
            for (int k = 0; k < all.Count; k++)
            {
                ref readonly var b = ref all[k]; double dx = b.X - x, dz = b.Z - z; if (b.Thick < THIN || dx * dx + dz * dz > far * far || !Overgrown(b.X, b.Z)) continue;
                bodies.Tell(b.X, b.Y, b.Z, b.Sin, b.Cos, Math.Max(.021, b.Half), b.Thick / 2, true);
            }
            return bodies.Nearest(x, z, far, give);
        }

        // how much a plant at x, z gives way, 0 to 1, as the shader works it out
        public double At(double x, double z)
        {
            double most = 0; for (int k = 0; k < bodies.Count; k++)
            {
                var b = bodies[k]; double ux = x - b.X, uz = z - b.Z, s = Math.Max(-b.Long, Math.Min(b.Long, ux * b.Cos + uz * b.Sin)); ux -= s * b.Cos; uz -= s * b.Sin; most = Math.Max(most, b.Part * (1 - TerraMath.SStep(b.Wide, b.Wide + SOFT, Math.Sqrt(ux * ux + uz * uz))));
            }
            return most;
        }
    }
}
