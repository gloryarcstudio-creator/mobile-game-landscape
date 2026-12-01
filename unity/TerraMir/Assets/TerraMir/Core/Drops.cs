// Drops of water (step U58), the prototype's rbDrops and rbDrop with their fall in updateBarrels: each drop falls
// (4 a second each second) from where it was let go until it is down to its floor; 90 at most, the oldest giving way.
// The well sweep's bucket spills them now; the rain barrel and the watering can come with the weather.
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Drops
    {
        public const int RBD = 90;
        public const int COLOR = 0xbfe2ff;               // the points' colour (opacity .9, .07 across)

        public sealed class Drop { public double X, Y, Z, Vx, Vz, Vy, Y0; }

        public readonly List<Drop> List = new List<Drop>();

        // rbDrop(x, y, z, vx, vz, y0)
        public void Add(double x, double y, double z, double vx, double vz, double y0)
        {
            if (List.Count >= RBD) List.RemoveAt(0);
            List.Add(new Drop { X = x, Y = y, Z = z, Vx = vx, Vz = vz, Y0 = y0 });
        }

        public void Update(double dt)
        {
            for (int q = List.Count - 1; q >= 0; q--)
            {
                var p = List[q]; p.Vy -= 4 * dt; p.X += p.Vx * dt; p.Z += p.Vz * dt; p.Y += p.Vy * dt;
                if (p.Y <= p.Y0) List.RemoveAt(q);
            }
        }
    }
}
