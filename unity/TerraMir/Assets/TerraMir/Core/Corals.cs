// Step U746: the corals of the reef (Core/CoralReef). On the page they are a few sticks, a smooth cap and a round plate; here a bush of forked branches with pale tips, a ball with winding
// ridges, and a fan: a net of ribs one can see through. White, as the scene gives each its colour; as large as the exported ones and at the same place (Runtime/BuildingView takes these shapes).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Corals
    {
        public const string BRANCH = "krl_branch", BRAIN = "krl_brain", FAN = "krl_fan";
        public static bool Is(string type) => type == BRANCH || type == BRAIN || type == FAN;

        public static bool Shape(string type, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            var m = new Model { Pos = pos, Nor = nor, Col = col, Tri = tri }; if (type == BRANCH) Bush(m); else if (type == BRAIN) Brain(m); else if (type == FAN) Fan(m); else return false; return true;
        }

        sealed class Model
        {
            public List<double> Pos, Nor, Col; public List<int> Tri;
            public int Corner(double x, double y, double z, double nx, double ny, double nz, double light)
            {
                double l = Math.Sqrt(nx * nx + ny * ny + nz * nz); if (l < 1e-9) { ny = l = 1; } Pos.Add(x); Pos.Add(y); Pos.Add(z); Nor.Add(nx / l); Nor.Add(ny / l); Nor.Add(nz / l); for (int q = 0; q < 3; q++) Col.Add(Math.Max(0, Math.Min(1, light))); return Pos.Count / 3 - 1;
            }
            public void Face(int a, int b, int c) { Tri.Add(a); Tri.Add(b); Tri.Add(c); }

            // a branch from a to b, so thick at its ends, so light; a round end where it stops
            public void Branch(double[] a, double[] b, double ra, double rb, double la, double lb, bool end)
            {
                const int SIDES = 5; double dx = b[0] - a[0], dy = b[1] - a[1], dz = b[2] - a[2], l = Math.Sqrt(dx * dx + dy * dy + dz * dz); dx /= l; dy /= l; dz /= l; double ux, uy, uz; if (Math.Abs(dy) < .9) { ux = dz; uy = 0; uz = -dx; } else { ux = 0; uy = -dz; uz = dy; }
                double ul = Math.Sqrt(ux * ux + uy * uy + uz * uz); ux /= ul; uy /= ul; uz /= ul; double vx = dy * uz - dz * uy, vy = dz * ux - dx * uz, vz = dx * uy - dy * ux; int first = Pos.Count / 3;
                for (int k = 0; k < 2; k++) for (int i = 0; i < SIDES; i++) { double t = Math.PI * 2 * i / SIDES, c = Math.Cos(t), s = Math.Sin(t), nx = ux * c + vx * s, ny = uy * c + vy * s, nz = uz * c + vz * s, r = k == 0 ? ra : rb; var p = k == 0 ? a : b; Corner(p[0] + nx * r, p[1] + ny * r, p[2] + nz * r, nx, ny + .25, nz, k == 0 ? la : lb); }
                for (int i = 0; i < SIDES; i++) { int p = first + i, q = first + (i + 1) % SIDES; Face(p, q, p + SIDES); Face(q, q + SIDES, p + SIDES); }
                if (end) { int top = Corner(b[0] + dx * rb * .9, b[1] + dy * rb * .9, b[2] + dz * rb * .9, dx, dy, dz, 1); for (int i = 0; i < SIDES; i++) Face(first + SIDES + i, first + SIDES + (i + 1) % SIDES, top); }
            }
        }

        static double Own(int k, double by) { double v = Math.Sin(k * by + 2.1) * 43758.5453; return v - Math.Floor(v); }

        static void Bush(Model m)
        {
            const int STEMS = 5;
            for (int k = 0; k < STEMS; k++)
            {
                double a = Math.PI * 2 * k / STEMS + .5 * Own(k, 3.7), lean = k == 0 ? .15 : .55 + .25 * Own(k, 9.1), high = .085 + .03 * Own(k, 5.3); var foot = new[] { Math.Cos(a) * .012, -.01, Math.Sin(a) * .012 }; var fork = new[] { Math.Cos(a) * high * lean, high * .85, Math.Sin(a) * high * lean };
                m.Branch(foot, fork, .017, .012, .50, .74, false);
                for (int j = -1; j <= 1; j += 2) { double b = a + j * (.55 + .3 * Own(k * 2 + j, 7.7)), l = .055 + .025 * Own(k * 3 + j, 4.1), up = .75 - .25 * lean, side = Math.Sqrt(1 - up * up); m.Branch(fork, new[] { fork[0] + Math.Cos(b) * l * side, fork[1] + l * up, fork[2] + Math.Sin(b) * l * side }, .0115, .0075, .74, .98, true); }
            }
        }

        static void Brain(Model m)
        {
            const int AROUND = 20, UP = 7; const double R = .072, H = .066; int first = m.Pos.Count / 3;
            for (int j = 0; j <= UP; j++) for (int i = 0; i < AROUND; i++)
            {
                double b = Math.PI * .62 * j / UP, a = Math.PI * 2 * i / AROUND, x = Math.Sin(b) * Math.Cos(a), y = Math.Cos(b), z = Math.Sin(b) * Math.Sin(a), ridge = Math.Sin(x * 11 + 2.2 * Math.Sin(z * 7)) * Math.Cos(z * 9 + 2.0 * Math.Sin(y * 6 + x * 4)), r = 1 + .05 * ridge;
                m.Corner(x * R * r, y * H * r, z * R * r, x + ridge * .1, y, z, .70 + .30 * ridge);
            }
            for (int j = 0; j < UP; j++) for (int i = 0; i < AROUND; i++) { int a = first + j * AROUND + i, b = first + j * AROUND + (i + 1) % AROUND; if (j > 0) m.Face(a, b, a + AROUND); m.Face(b, b + AROUND, a + AROUND); }
        }

        // ribs that rise like the fingers of a hand and the bows between them, thin and seen from both sides
        static void Fan(Model m)
        {
            const int RIBS = 9, BOWS = 5; const double W = .1, FOOT = -.008, TOP = .21; double[] At(double rib, double t) { double a = (rib / (RIBS - 1) - .5) * 2.5, r = t * (.9 + .1 * Math.Cos(a * 1.3)); return new[] { Math.Sin(a) * r * W * 1.05, .02 + (TOP - .02) * r * (.42 + .58 * Math.Cos(a * .82)), .004 * Math.Sin(rib * 1.9 + t * 5) }; }
            void Strip(double[] a, double[] b, double wa, double wb, double la, double lb)
            {
                double dx = b[0] - a[0], dy = b[1] - a[1], l = Math.Sqrt(dx * dx + dy * dy), nx = -dy / l, ny = dx / l;
                foreach (int s in new[] { 1, -1 })
                {
                    int p = m.Corner(a[0] + nx * wa, a[1] + ny * wa, a[2] + s * .0012, nx * .4, .35, s, la), q = m.Corner(a[0] - nx * wa, a[1] - ny * wa, a[2] + s * .0012, -nx * .4, .35, s, la), r = m.Corner(b[0] + nx * wb, b[1] + ny * wb, b[2] + s * .0012, nx * .4, .35, s, lb), t = m.Corner(b[0] - nx * wb, b[1] - ny * wb, b[2] + s * .0012, -nx * .4, .35, s, lb);
                    if (s > 0) { m.Face(p, q, r); m.Face(q, t, r); } else { m.Face(p, r, q); m.Face(q, r, t); }
                }
            }
            m.Branch(new[] { 0, FOOT, 0 }, new[] { 0, .026, 0 }, .010, .006, .5, .66, false);
            for (int k = 0; k < RIBS; k++) { double[] was = { 0, .018, 0 }; for (int j = 1; j <= 3; j++) { double t = j / 3.0; var now = At(k, t); Strip(was, now, .0078 - .0015 * (j - 1), .0078 - .0015 * j, .64 + .12 * (j - 1), .64 + .12 * j); was = now; } }
            for (int j = 1; j <= BOWS; j++) for (int k = 0; k + 1 < RIBS; k++) { double t = .22 + .74 * j / BOWS; Strip(At(k, t - .05 * (k % 2)), At(k + 1, t - .05 * ((k + 1) % 2)), .0036, .0036, .62 + .38 * t, .62 + .38 * t); }
        }
    }
}
