// The swallows' nest under a roof (step U651), the prototype's updateNest156 (LS, lsWant, lsPick): in the summer before the dusk (eve under .7), not in
// rain over .5. Every 3 s, when there is no nest or its house is gone, hidden or over 14 from the view, a finished house within 12 is taken and its
// wall that faces the camera best: a level ray toward the house's middle a little under the eave finds the wall, and nothing of the house may be
// between the nest and the camera (.1, .18 or .26 under the eave). Two birds take turns: a loop before the wall, 4.5–6.5 s, then .9 s at the rim
// while the three chicks rise and gape. The first nest near the view goes in the chronicle, with a message. Houses on stilts have none. No
// resident is called: the scene's state stays "off". Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class SwallowNest : ResidentScene
    {
        public sealed class Bird { public bool Feeds; public double U, T, R, S, H, Ry; public int Side; }
        public readonly Bird[] Birds = { new Bird { T = 5, R = 1.5, S = 1.2, H = .5, Side = 1 }, new Bird { U = .5, T = 5.6, R = 1.8, S = 1.4, H = .6, Side = -1 } };
        public Func<Building, float[]> Walls;          // a house's mesh round its origin, three vertices a triangle (null: no nests)
        public Func<Building, OwnHouse> Own;           // step U680: a house with a model of its own, whose places under the eaves are known; null: the page's houses, looked at with Walls
        public readonly Part Nest, Chick, Swallow;
        public bool On; public Building B; public double Beg, Y, Nx, Nz; public int Feedings;
        protected override string Hook => "nest156";
        static readonly int[][] SIDES = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        static readonly double[] UNDER = { .1, .18, .26 };

        public SwallowNest(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 156) : base(land, lands, sites, folk, seed)
        {
            Nest = NewPart("rs_ls_nest", 1, true); Chick = NewPart("rs_ls_chick", 3, false); Swallow = NewPart("swallow", 2, true);
        }

        public bool Ok() => EveNow < .7 && !(Wet > .5);   // lsWant

        // Raycaster.intersectObject: how far along a ray (a unit way) a mesh's nearest face turned to it is, up to `far`; −1: none
        public static double Ray(float[] tri, double ox, double oy, double oz, double dx, double dy, double dz, double far, List<int> some = null)   // some: only the triangles that begin there (step U955)
        {
            double best = -1; int count = some == null ? tri.Length / 9 : some.Count;
            for (int n = 0; n < count; n++)
            {
                int k = some == null ? n * 9 : some[n];
                double ax = tri[k], ay = tri[k + 1], az = tri[k + 2], ux = tri[k + 3] - ax, uy = tri[k + 4] - ay, uz = tri[k + 5] - az, vx = tri[k + 6] - ax, vy = tri[k + 7] - ay, vz = tri[k + 8] - az;
                double nx = uy * vz - uz * vy, ny = uz * vx - ux * vz, nz = ux * vy - uy * vx, dn = -(dx * nx + dy * ny + dz * nz); if (dn <= 0) continue;
                double qx = ox - ax, qy = oy - ay, qz = oz - az;
                double b1 = -(dx * (qy * vz - qz * vy) + dy * (qz * vx - qx * vz) + dz * (qx * vy - qy * vx)); if (b1 < 0) continue;
                double b2 = -(dx * (uy * qz - uz * qy) + dy * (uz * qx - ux * qz) + dz * (ux * qy - uy * qx)); if (b2 < 0 || b1 + b2 > dn) continue;
                double qn = qx * nx + qy * ny + qz * nz; if (qn < 0) continue;
                double d = qn / dn; if (d <= far && (best < 0 || d < best)) best = d;
            }
            return best;
        }

        // lsPick
        bool Pick()
        {
            double tx = CamX(), tz = CamZ(), px = CamPX(), py = CamPY(), pz = CamPZ(), least = 1e9; if (Walls == null && Own == null) return false;
            Building got = null;
            foreach (var b in sites.List)
            {
                if (b.T != "house" || Construction.Stilt(b) || !b.Done || b.Ruin || lands.Hidden(land.Idx(b.I, b.J))) continue;
                var m = Evening.Origin(land, b.I, b.J); double d = Hyp(m[0] - tx, m[2] - tz); if (d > 12) continue;
                if (Own != null)
                {
                    var h = Own(b); if (h == null || h.Flue == null) continue; if (!h.Searched()) { Cool = 0; return false; } double cl = Hyp(px - m[0], pz - m[2]); if (cl == 0) cl = 1;
                    foreach (var q in h.Nests())
                    {
                        double dot = (q[3] * (px - m[0]) + q[4] * (pz - m[2])) / cl, k = d + (1 - dot) * 3; if (dot < .35 || k >= least) continue;
                        double x = q[0] + q[3] * .055, z = q[2] + q[4] * .055; if (h.Hides(x + q[3] * .03, q[1] + .05, z + q[4] * .03, px - m[0], py - m[1], pz - m[2])) continue;
                        least = k; got = b; X = m[0] + x; Y = m[1] + q[1]; Z = m[2] + z; Nx = q[3]; Nz = q[4];
                    }
                    continue;
                }
                var tri = Walls(b); if (tri == null) continue;
                var D = new FrontScene.Dim(b.Style, b.Lvl); double eave = m[1] + D.Y + D.H - .07, vl = Hyp(px - m[0], pz - m[2]); if (vl == 0) vl = 1;
                foreach (var s in SIDES)
                {
                    int nx = s[0], nz = s[1]; double dot = (nx * (px - m[0]) + nz * (pz - m[2])) / vl; if (dot < .35) continue;
                    double k = d + (1 - dot) * 3; if (k >= least) continue;
                    foreach (double under in UNDER)
                    {
                        double y = eave - under, far = Ray(tri, nx * 1.8, y - m[1], nz * 1.8, -nx, 0, -nz, 1.8); if (far < .45) continue;
                        double x = m[0] + nx * (1.8 - far) + nx * .055, z = m[2] + nz * (1.8 - far) + nz * .055, ex = px - x, ey = py - y - .05, ez = pz - z, l = Math.Sqrt(ex * ex + ey * ey + ez * ez);
                        if (Ray(tri, x + nx * .03 - m[0], y + .05 - m[1], z + nz * .03 - m[2], ex / l, ey / l, ez / l, Math.Sqrt(ex * ex + (py - y) * (py - y) + ez * ez)) >= 0) continue;
                        least = k; got = b; X = x; Y = y; Z = z; Nx = nx; Nz = nz; break;
                    }
                }
            }
            if (got != null) B = got;
            return got != null;
        }

        public override void Update(double dt, double t)
        {
            if ((Cool -= dt) <= 0)
            {
                Cool = 3;
                if (!Ok()) On = false;
                else if (!On || !sites.List.Contains(B) || !B.Done || lands.Hidden(land.Idx(B.I, B.J)) || Far()) { On = Pick(); if (On) for (int i = 0; i < 2; i++) { Birds[i].Feeds = false; Birds[i].U = i * .5; } }
            }
            Hide(); if (!On) return;
            double ry = Math.Atan2(Nx, Nz); double sx = -Nz, sz = Nx; bool near = NearCam(CellAt(X, Z)), feeding = false;
            if (near && CamDist() < 30 && ChronOnce != null && ChronOnce("lsnest1")) Say("Под крышей дома ласточки свили гнездо");
            Nest.Put(M4.T(X, Y, Z), M4.RY(ry));
            foreach (var c in Birds)
            {
                double x = 0, y = 0, z = 0, wings = 1, roll = 0, pitch = 0; bool there = false;
                if (!c.Feeds)
                {
                    c.U += dt / c.T;
                    if (c.U >= 1) { c.Feeds = true; c.U = 0; Feedings++; if (near && !Reduced) { Beep(3600, .05, .004, "sine", 4200); Beep(3900, .05, .004, "sine", 4500, .12); Beep(3500, .05, .004, "sine", 4100, .24); } }
                    else
                    {
                        double a = c.U * 6.2832; Loop(c, a, out x, out y, out z); Loop(c, a + .05, out double x2, out double y2, out double z2); there = true;
                        c.Ry = Math.Atan2(x2 - x, z2 - z); pitch = -Math.Atan2(y2 - y, Hyp(x2 - x, z2 - z)); roll = -c.Side * Math.Cos(a) * .6; wings = Math.Sin(t * 1.7 + c.T * 3) > .3 ? 1 : .55 + .45 * Math.Abs(Math.Sin(t * 22 + c.T));
                    }
                }
                if (c.Feeds)
                {
                    c.U += dt; feeding = there = true; x = X + Nx * .08; z = Z + Nz * .08; y = Y + .06; c.Ry = ry + Math.PI; pitch = -.5; wings = .5 + .5 * Math.Abs(Math.Sin(t * 30));
                    if (c.U >= .9) { c.Feeds = false; c.U = 0; c.T = 4.5 + Rand() * 2; c.R = 1.2 + Rand() * .9; c.S = .9 + Rand() * .8; c.H = .3 + Rand() * .5; c.Side = Rand() < .5 ? -1 : 1; }
                }
                if (there) Swallow.Put(M4.T(x, y, z), M4.RY(c.Ry), M4.RX(pitch), M4.RZ(roll), M4.S(1.5 * wings, 1.5, 1.5));
            }
            Beg += ((feeding ? 1 : 0) - Beg) * Math.Min(1, dt * (feeding ? 10 : 3));
            for (int i = 0; i < 3; i++)
            {
                double lx = (i - 1) * .034, up = .004 + Beg * (.03 + .01 * Math.Sin(t * 14 + i * 2));
                Chick.Put(M4.T(X + Nx * .012 + sx * lx, Y + up, Z + Nz * .012 + sz * lx), M4.RY(ry + (i - 1) * .25), M4.RX(-Beg * .7), M4.S(1, 1 + Beg * 1.4, 1));
            }
        }
        bool Far() { var m = Evening.Origin(land, B.I, B.J); return Hyp(m[0] - CamX(), m[2] - CamZ()) > 14; }
        // the bird's loop before the wall: out, aside, up and back
        void Loop(Bird c, double a, out double x, out double y, out double z)
        {
            double o = c.R * (1 - Math.Cos(a)) + .08, s = c.Side * c.S * Math.Sin(a);
            x = X + Nx * o - Nz * s; z = Z + Nz * o + Nx * s; y = Y + (c.H * Math.Sin(a * .5) + .15 * Math.Sin(a));
        }
    }
}
