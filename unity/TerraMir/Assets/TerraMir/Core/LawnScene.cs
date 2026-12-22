// The resident scenes that need a patch of grass (step U559; the scythe of step U556 too): what scyStart, arbStart and mlkStart share.
// An open cell within 12 of the view and on screen, the frame facing F, the way to the camera turned a radian either way, local x R =
// (Fz, −Fx). Scored by distance to the view (×.6) and the camera (×.3), +6 when something tall stands before it, +2.5 a resident within
// 1.6, +8 a building, +4 an object on the line toward the camera (none right before it), and what the scene adds; the best five are tried.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public abstract class LawnScene : ResidentScene
    {
        public double Fx, Fz = 1, Rx = 1, Rz, Age, G = 1;      // the frame; since the resident was let go; the size of what is left

        protected LawnScene(LandShape land, Lands lands, Construction sites, Folk folk, int seed) : base(land, lands, sites, folk, seed) { }

        sealed class Site { public int C; public double K, Fx, Fz, Rx, Rz; }

        // whether the frame fits: ok(x, z) of a local point, open grass level with the middle
        protected abstract bool Fits(Func<double, double, bool> ok);
        protected static bool Grid(double[] xs, double[] zs, Func<double, double, bool> ok) { foreach (double x in xs) foreach (double z in zs) if (!ok(x, z)) return false; return true; }
        protected virtual bool Skip(double cx, double cz) => false;
        protected virtual double Worse(double cx, double cz) => (KidsNear != null ? KidsNear(cx, cz, 2) : 0) * 2;   // the children in the way

        // finds the place and sends the nearest free resident there
        protected bool Seek(bool any)
        {
            var u = ToCam(); double px = CamPX(), pz = CamPZ(), tx = CamX(), tz = CamZ(); int R = any ? 18 : 12; var L = new List<Site>();
            for (int j = (int)Math.Floor(tz) - R; j <= tz + R; j++)
                for (int i = (int)Math.Floor(tx) - R; i <= tx + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j); if (!PlCell(c)) continue;
                    double cx = i + .5, cz = j + .5, d = Hyp(cx - tx, cz - tz); if (d > R) continue;
                    double y0 = land.StandY(cx, cz); if (!any && !OnView(cx, y0, cz, .8, .8) || Skip(cx, cz)) continue;
                    for (int sg = 1; sg >= -1; sg -= 2)
                    {
                        double ca = Math.Cos(sg), sa = Math.Sin(sg), fx = u[0] * ca - u[1] * sa, fz = u[0] * sa + u[1] * ca, rx = fz, rz = -fx;
                        if (!Fits((lx, lz) => Open(cx + rx * lx + fx * lz, cz + rz * lx + fz * lz, y0))) continue;
                        double k = d * .6 + Hyp(cx - px, cz - pz) * .3 + (Seen(c, u[0], u[1]) ? 0 : 6) + Crowd(cx, cz, 1.6) * 2.5 + Worse(cx, cz);
                        if (Before(cx, cz, u, ref k)) L.Add(new Site { C = c, K = k, Fx = fx, Fz = fz, Rx = rx, Rz = rz });
                    }
                }
            Sort(L, (a, b) => a.K - b.K);
            for (int s = 0; s < Math.Min(5, L.Count); s++)
            {
                var S = L[s]; double cx = S.C % land.W + .5, cz = S.C / land.W + .5;
                var f = Nearest(cx, cz); if (f == null) return false;
                var way = WayTo(f, S.C); if (way == null) continue;
                X = cx; Z = cz; Gy = land.StandY(cx, cz); Fx = S.Fx; Fz = S.Fz; Rx = S.Rx; Rz = S.Rz; Age = 0; G = 1;
                Call(f, way, S.C); return true;
            }
            return false;
        }

        // a point of the frame in the world
        protected double[] Spot(double lx, double lz) => new[] { X + Rx * lx + Fx * lz, Z + Rz * lx + Fz * lz };

        // the resident's own frame, as three.js draws it: moving (walking there, or let go) or where the scene has put it
        protected double[] Body(Folk.Person f, bool walks)
        {
            double x, y, z; if (walks) Folk.Drawn(f, out x, out y, out z); else { x = f.X + TerraMath.Wdx(f.X, f.Z); y = land.StandY(f.X, f.Z) + f.SitY; z = f.Z + TerraMath.Wdz(f.X, f.Z); }
            return M4.Yxz(x, y, z, f.RotX, f.Rot, 0);
        }
        // a point (x, y, z) of a frame
        protected static double[] At(double[] m, double x, double y, double z) =>
            new[] { m[0] * x + m[4] * y + m[8] * z + m[12], m[1] * x + m[5] * y + m[9] * z + m[13], m[2] * x + m[6] * y + m[10] * z + m[14] };
        protected static double[] Lerp(double[] a, double[] b, double k) => new[] { a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k };
        protected static double Turn(double a, double b, double k) => a + Wrap(b - a) * k;
        protected double[] Ground(double[] p) => new[] { p[0] + TerraMath.Wdx(p[0], p[1]), land.StandY(p[0], p[1]), p[1] + TerraMath.Wdz(p[0], p[1]) };
    }
}
