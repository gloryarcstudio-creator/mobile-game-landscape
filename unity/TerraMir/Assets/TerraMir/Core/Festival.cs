// The festival's petals (step U28), the prototype's updateFest: while a festival has more than 2 s left
// (Folk.FestT, startFest), 16 small paper petals a second rise from the hall's roof, at most 80 in the air (with the people's hall 24 a second and up to 120, half from its roof: step U97). Each
// flies out at .6..2.1 cells a second and up at 2.4..4.2, slows down (drag e^-0.9t), falls at most .55 a second,
// sways in the wind, spins, and is gone after 7 s or when it touches the ground. Positions are in prototype cells;
// FolkView draws them as coloured cards (festMesh: PlaneGeometry(.2, .13), MeshBasicMaterial, both faces), the
// k-th one in the k-th colour of six. The residents' side of the festival is in Folk (FestT, StartFest, SeekFest).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Petals
    {
        public const int MAX = 120, CAP = 80; // FEST_N; petals.length < (nb ? FEST_N : 80): more with the people's hall (step U97)
        public const double LIFE = 7;
        public static readonly int[] Cols = { 0xff8fa8, 0xffd166, 0xfff4dc, 0x9ad7f0, 0xf7a072, 0xc8e68a };

        public sealed class Petal { public double X, Y, Z, VX, VY, VZ, Ph, Sp, Life; }

        public readonly List<Petal> List = new List<Petal>();
        double emit;
        readonly Random rnd;

        public Petals(int seed = 28) { rnd = new Random(seed); }
        double R() => rnd.NextDouble();

        // updateFest(dt, t): new petals over the hall while the festival lasts, then every petal moves; with the people's
        // hall nb (step U97) half again as many, half of them from its roof, and up to 120 in the air
        public void Update(double dt, double t, double festT, Building hall, LandShape land, Building nb = null)
        {
            if (festT > 2 && hall != null)
            {
                emit += dt * 16 * (nb != null ? 1.5 : 1);
                double hx = hall.I + 1, hz = hall.J + 1, hy = LandShape.LevelY(land.Heights[land.Idx(hall.I, hall.J)]) + 1.9;
                double nx = nb != null ? nb.I + 1 : 0, nz = nb != null ? nb.J + 1 : 0, ny = nb != null ? LandShape.LevelY(land.Heights[land.Idx(nb.I, nb.J)]) + 2.5 : 0;
                while (emit >= 1 && List.Count < (nb != null ? MAX : CAP))
                {
                    emit -= 1;
                    double a = R() * 6.283, r = .6 + R() * 1.5;
                    bool q = nb != null && R() < .5;
                    List.Add(new Petal { X = q ? nx : hx, Y = q ? ny : hy, Z = q ? nz : hz, VX = Math.Cos(a) * r, VY = 2.4 + R() * 1.8, VZ = Math.Sin(a) * r, Ph = R() * 6.283, Sp = 3 + R() * 4 });
                }
                if (emit >= 1) emit = 0;
            }
            for (int k = List.Count - 1; k >= 0; k--)
            {
                var q = List[k];
                q.Life += dt; q.VY -= 2.6 * dt; if (q.VY < -.55) q.VY = -.55;
                double dr = Math.Exp(-dt * .9); q.VX *= dr; q.VZ *= dr;
                q.X += (q.VX + Math.Sin(t * 2.1 + q.Ph) * .25) * dt;
                q.Z += (q.VZ + Math.Cos(t * 1.7 + q.Ph) * .25) * dt;
                q.Y += q.VY * dt;
                double gx = Math.Min(Math.Max(q.X, 0), land.W - .01), gz = Math.Min(Math.Max(q.Z, 0), land.H - .01);
                if (q.Life > LIFE || q.Y < land.StandY(gx, gz) + .03) { List[k] = List[List.Count - 1]; List.RemoveAt(List.Count - 1); }
            }
        }

        // the card grows in its first .2 s and shrinks in its last .5 s
        public static double Scale(Petal q) => Math.Min(1, q.Life * 5) * Math.Min(1, (LIFE - q.Life) * 2);
    }
}
