// The boulder perch shared by the boulder scenes from step U527 (the prototype's kryRock, kryTop, kryClear and kdrLand, written for
// the crow and the fox of step U526): a boulder cell's rock as placeInst draws it, a ray cast down on its mesh (Rock: the drawn
// boulder in the game, v540's in the tests), the strip toward the camera free of tall things, free level land.
using System;

namespace TerraMir.Core
{
    public sealed class BoulderPerch
    {
        static readonly double[] LANE = { -.7, 0, .7 };
        public float[] Rock;                        // the boulder's mesh: every three vertices (x, y, z each) one triangle, three.js winding
        readonly LandShape land; readonly Lands lands; readonly Construction sites;
        double rx, rz, rs = 1, rth, rgy, ra, rb;            // the raycast rock (kryRM's matrix)

        public BoulderPerch(LandShape land, Lands lands, Construction sites) { this.land = land; this.lands = lands; this.sites = sites; }

        static bool Blocks(int o) => o == Flora.T_TREE || o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY || o == Flora.T_ORCHARD || o == Flora.T_FRUIT || o == Flora.T_BOULDER || o == Flora.T_ARCH;

        // kryClear(x, z, u, c)
        public bool Clear(double x, double z, double ux, double uz, int c)
        {
            for (double st = 1; st <= 4.6; st += .6)
                foreach (double l in LANE)
                {
                    int q = Guide.CellAt(land, x + ux * st + uz * l, z + uz * st - ux * l);
                    if (q == c) continue;
                    if (land.Bld[q] != 0 || Blocks(land.Obj[q])) return false;
                }
            return true;
        }

        // kdrLand(x, z, y0)
        public bool Free(double x, double z, double y0)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j), o = land.Obj[c];
            return land.Heights[c] >= 2 && !sites.WaterAt(c) && land.Bld[c] == 0 && land.Rock[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !lands.Hidden(c)
                   && o != Flora.T_TREE && o != Flora.T_BOULDER && o != Flora.T_ORCHARD && o != Flora.T_FRUIT && o != Flora.T_ARCH && Math.Abs(land.StandY(x, z) - y0) < .35;
        }

        // kryRock(i, j): the rock in cell (i, j) as placeInst draws it (x, z unwarped); sets the raycast rock
        public void PlaceRock(int i, int j, out double x, out double z, out double s, out double th, out double wx, out double wz, out double gy)
        {
            double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1), r3 = TerraMath.Hash(i + 13, j + 29);
            x = land.StandX(i, j, r1); z = land.StandZ(i, j, r2); s = .85 + r3 * .4; th = r3 * 6.28;
            wx = TerraMath.Wdx(x, z); wz = TerraMath.Wdz(x, z); gy = land.SampleY(x, z) - .012; ra = rb = 0; if (land.Scree != null) { var at = Flora.Place(land, land.Idx(i, j), 1); th = at.Rot; gy = at.Y; ra = at.A; rb = at.B; TerraMath.Unwarp(at.X, at.Z, out x, out z); wx = at.X - x; wz = at.Z - z; }      // step U1108
            rx = x + wx; rz = z + wz; rs = s; rth = th; rgy = gy;
        }

        // kryTop(x, z, gy): the first hit of a ray down from gy + 4 (to 8 below) on the rock's front faces, or -99
        public double Top(double x, double z, double gy)
        {
            if (Rock == null) return -99;
            double cs = Math.Cos(rth), sn = Math.Sin(rth);
            // the ray in the rock's own space: undo the move, the turn about y and the size
            double wx = x - rx, wy = gy + 4 - rgy, wz = z - rz;
            double ox = (cs * wx - sn * wz) / rs, oy = wy / rs, oz = (sn * wx + cs * wz) / rs;
            double best = double.MaxValue, by = -99;
            var t = Rock;
            for (int k = 0; k + 8 < t.Length; k += 9)
            {
                double ax = t[k], ay = t[k + 1], az = t[k + 2];
                double e1x = t[k + 3] - ax, e1y = t[k + 4] - ay, e1z = t[k + 5] - az, e2x = t[k + 6] - ax, e2y = t[k + 7] - ay, e2z = t[k + 8] - az;
                // Ray.intersectTriangle with the direction (0, -1, 0) and back faces culled
                double nx = e1y * e2z - e1z * e2y, ny = e1z * e2x - e1x * e2z, nz = e1x * e2y - e1y * e2x;
                double ddn = -ny;
                if (ddn > 0) continue;
                if (ddn == 0) continue;
                ddn = -ddn;
                double dx = ox - ax, dy = oy - ay, dz = oz - az;
                // sign = -1: dir · (diff × edge2) and dir · (edge1 × diff), dir = (0, -1, 0)
                double qe2 = (dz * e2x - dx * e2z), e1q = (e1z * dx - e1x * dz);
                if (qe2 < 0 || e1q < 0 || qe2 + e1q > ddn) continue;
                double qdn = dx * nx + dy * ny + dz * nz;
                if (qdn < 0) continue;
                double tt = qdn / ddn, py = oy - tt;
                double hx = ox, hz = oz;
                // back to the world
                double Wx = rx + rs * (cs * hx + sn * hz), Wz = rz + rs * (-sn * hx + cs * hz), Wy = rgy + rs * py + ra * (Wx - rx) + rb * (Wz - rz);
                double dist = TerraMath.JsHypot(Wx - x, Wy - (gy + 4), Wz - z);
                if (dist > 8) continue;
                if (dist < best) { best = dist; by = Wy; }
            }
            return by;
        }
    }
}
