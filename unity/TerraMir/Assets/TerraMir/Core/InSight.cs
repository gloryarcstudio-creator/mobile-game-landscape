// Step U769: what the camera sees. The animals, flowers and stones of all lands were handed to the graphics card on every frame, whether they were in the picture or not: up to a million triangles, two
// thirds of them for nothing. This tells for a ball in the world whether it, or the shadow it throws, can be in the picture, and how large it is there. The world's coordinates as drawn, y up.
using System;

namespace TerraMir.Core
{
    public sealed class InSight
    {
        public const double SPARE = 1.06, NEAR = .8;      // the picture is taken a little wider, and by so much more on each side: the camera moves on after the views have drawn
        public const double LOW = -1;                     // shadows end here at the latest
        double px, py, pz, fx, fy, fz, half, far, sx, sy, sz; readonly double[] plane = new double[12];
        public bool Ready { get; private set; }

        // the eye, the way it looks, its right and its up (each one long); the tangents of half the angles of the picture up and across; how far it sees
        public void Set(double x, double y, double z, double lx, double ly, double lz, double rx, double ry, double rz, double ux, double uy, double uz, double up, double across, double reach)
        {
            px = x; py = y; pz = z; fx = lx; fy = ly; fz = lz; half = up; far = reach; double a = across * SPARE, b = up * SPARE, la = 1 / Math.Sqrt(1 + a * a), lb = 1 / Math.Sqrt(1 + b * b);
            void Put(int k, double nx, double ny, double nz, double l) { plane[k * 3] = nx * l; plane[k * 3 + 1] = ny * l; plane[k * 3 + 2] = nz * l; }
            Put(0, lx * a - rx, ly * a - ry, lz * a - rz, la); Put(1, lx * a + rx, ly * a + ry, lz * a + rz, la); Put(2, lx * b - ux, ly * b - uy, lz * b - uz, lb); Put(3, lx * b + ux, ly * b + uy, lz * b + uz, lb); Ready = true;
        }
        // the way the light falls
        public void Sun(double x, double y, double z) { sx = x; sy = Math.Min(-.12, y); sz = z; }

        // a ball at x, y, z with the radius r, on its own or with the shadow it throws
        public bool Sees(double x, double y, double z, double r, bool shadow)
        {
            double dx = x - px, dy = y - py, dz = z - pz, tx = 0, ty = 0, tz = 0; r += NEAR; if (shadow) { double t = Math.Max(0, (y - LOW) / -sy); tx = sx * t; ty = sy * t; tz = sz * t; }
            double ahead = dx * fx + dy * fy + dz * fz, there = ahead + tx * fx + ty * fy + tz * fz; if (ahead < -r && there < -r || ahead > far + r && there > far + r) return false;
            for (int k = 0; k < 12; k += 3) { double d = dx * plane[k] + dy * plane[k + 1] + dz * plane[k + 2]; if (d >= -r) continue; if (!shadow || d + tx * plane[k] + ty * plane[k + 1] + tz * plane[k + 2] < -r) return false; }
            return true;
        }
        // how large it is: its radius as a share of half the picture's height
        public double Large(double x, double y, double z, double r) { double ahead = (x - px) * fx + (y - py) * fy + (z - pz) * fz; return ahead <= r ? 9 : r / (ahead * half); }
    }
}
