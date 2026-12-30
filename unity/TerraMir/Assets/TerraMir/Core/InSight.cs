// Step U769: what the camera sees. The animals, flowers and stones of all lands were handed to the graphics card on every frame, whether they were in the picture or not: up to a million triangles, two
// thirds of them for nothing. This tells for a ball in the world whether it, or the shadow it throws, can be in the picture, and how large it is there. The world's coordinates as drawn, y up.
using System;

namespace TerraMir.Core
{
    public sealed class InSight
    {
        public const double SPARE = 1.06, NEAR = .8;      // the picture is taken a little wider, and by so much more on each side: the camera moves on after the views have drawn
        public const double LOW = 0;                      // shadows end here at the latest: on the bed of the shallows
        public const double SHADE = .35;                  // step U1151: of a thing beside the picture only the shadow is seen, which has soft edges: so much of its size counts
        double px, py, pz, fx, fy, fz, half, far, sx, sy, sz; readonly double[] plane = new double[12], edge = new double[12];      // edge: the picture as it is, without the spare room
        public bool Ready { get; private set; }
        public double Reach = double.MaxValue;            // how far from the eye shadows are drawn
        public const double GRAIN = .05;                  // and what is smaller than this no shadow shows, however near it falls: the picture they are cast into has no finer points
        public double Most = double.MaxValue;             // so a thing of which only the shadow is seen counts for no more than so many times its radius

        // the eye, the way it looks, its right and its up (each one long); the tangents of half the angles of the picture up and across; how far it sees
        public void Set(double x, double y, double z, double lx, double ly, double lz, double rx, double ry, double rz, double ux, double uy, double uz, double up, double across, double reach)
        {
            px = x; py = y; pz = z; fx = lx; fy = ly; fz = lz; half = up; far = reach; Sides(plane, across * SPARE, up * SPARE); Sides(edge, across, up); Ready = true;
            void Sides(double[] to, double a, double b)
            {
                double la = 1 / Math.Sqrt(1 + a * a), lb = 1 / Math.Sqrt(1 + b * b); void Put(int k, double nx, double ny, double nz, double l) { to[k * 3] = nx * l; to[k * 3 + 1] = ny * l; to[k * 3 + 2] = nz * l; }
                Put(0, lx * a - rx, ly * a - ry, lz * a - rz, la); Put(1, lx * a + rx, ly * a + ry, lz * a + rz, la); Put(2, lx * b - ux, ly * b - uy, lz * b - uz, lb); Put(3, lx * b + ux, ly * b + uy, lz * b + uz, lb);
            }
        }
        // the way the light falls
        public void Sun(double x, double y, double z) { sx = x; sy = Math.Min(-.12, y); sz = z; }

        // a ball at x, y, z with the radius r, on its own or with the shadow it throws. Step U1151: its way with the light down to the lowest ground is cut by the sides of the picture one after the other, and
        // something must be left of it. Before, a house was drawn as soon as its shadow's two ends were beside two different sides: on a walk every second thing beside the picture was there for nothing
        public bool Sees(double x, double y, double z, double r, bool shadow)
        {
            double dx = x - px, dy = y - py, dz = z - pz, ahead = dx * fx + dy * fy + dz * fz; r += NEAR; if (Within(plane, dx, dy, dz, ahead, r)) return true; if (!shadow) return false;
            double way = sx * fx + sy * fy + sz * fz, t0 = 0, t1 = Math.Max(0, (y + r - LOW) / -sy); if (!Cut(ahead + r, way, ref t0, ref t1) || !Cut(Math.Min(far, Reach) + r - ahead, -way, ref t0, ref t1)) return false;
            for (int k = 0; k < 12; k += 3) if (!Cut(dx * plane[k] + dy * plane[k + 1] + dz * plane[k + 2] + r, sx * plane[k] + sy * plane[k + 1] + sz * plane[k + 2], ref t0, ref t1)) return false;
            return true;
        }
        bool Within(double[] sides, double dx, double dy, double dz, double ahead, double r)
        {
            if (ahead < -r || ahead > far + r) return false; for (int k = 0; k < 12; k += 3) if (dx * sides[k] + dy * sides[k + 1] + dz * sides[k + 2] < -r) return false; return true;
        }
        // of the way from t0 to t1 what is on the right side of a plane: a is how far within it is at the start, b by how much more with every step
        static bool Cut(double a, double b, ref double t0, ref double t1)
        {
            if (b > 1e-9) t0 = Math.Max(t0, -a / b); else if (b < -1e-9) t1 = Math.Min(t1, -a / b); else if (a < 0) return false; return t0 <= t1;
        }
        // how large it is: its radius as a share of half the picture's height. When the camera turns, what comes into the picture has the detail of its shadow for one frame at most, at the very edge
        public double Large(double x, double y, double z, double r)
        {
            double dx = x - px, dy = y - py, dz = z - pz, ahead = dx * fx + dy * fy + dz * fz; return !Within(edge, dx, dy, dz, ahead, r) ? Shade(x, y, z, r) : ahead <= r ? 9 : r / (ahead * half);
        }
        // how large it counts when only its shadow is in the picture
        public double Shade(double x, double y, double z, double r)
        {
            double dx = x - px, dy = y - py, dz = z - pz; return Math.Min(SHADE * r / (Math.Max(Math.Sqrt(dx * dx + dy * dy + dz * dz), r) * half), r * Most);
        }
        // whether a box is in the picture itself: its middle and half its sides, along the world. A house's ball is half as wide again as the house
        public bool Holds(double x, double y, double z, double a, double b, double c)
        {
            double dx = x - px, dy = y - py, dz = z - pz; if (dx * fx + dy * fy + dz * fz < -(Math.Abs(fx) * a + Math.Abs(fy) * b + Math.Abs(fz) * c)) return false;
            for (int k = 0; k < 12; k += 3) if (dx * edge[k] + dy * edge[k + 1] + dz * edge[k + 2] < -(Math.Abs(edge[k]) * a + Math.Abs(edge[k + 1]) * b + Math.Abs(edge[k + 2]) * c)) return false; return true;
        }
    }
}
