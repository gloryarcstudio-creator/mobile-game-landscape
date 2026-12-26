// Step U691: residents who have come to one place stand beside each other and not in each other, and two who meet pass with a step aside. It only
// moves where they are drawn (Folk.Person.DX, DZ, DY, which Folk.Drawn adds): where they are, for the scenes, the ways and the page's tests, stays.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Elbows
    {
        public const double APART = .2, MOST = .22;      // as far apart as two of them are wide; no further than this from their own place
        const double PACE = .9;                          // cells a second
        readonly LandShape land; double[] px = new double[0], pz = new double[0];
        public Elbows(LandShape land) { this.land = land; }

        // step U917: who is on their feet steps onto a bed of flowers and not into its boards
        double Kerb(Folk.Person f) => f.SitY != 0 || f.Y > land.StandY(f.X, f.Z) + .06 ? 0 : land.Kerb(f.X + f.DX, f.Z + f.DZ);

        // still: the k-th keeps its place (at work, on a seat, in a scene): the others go round it
        public void Update(double dt, List<Folk.Person> L, Func<int, bool> still)
        {
            int n = L.Count; if (px.Length < n) { px = new double[n + 16]; pz = new double[n + 16]; } Array.Clear(px, 0, n); Array.Clear(pz, 0, n);
            for (int a = 0; a < n; a++) for (int b = a + 1; b < n; b++)
            {
                double x = L[a].X - L[b].X, z = L[a].Z - L[b].Z; if (x > 1 || x < -1 || z > 1 || z < -1) continue; x += L[a].DX - L[b].DX; z += L[a].DZ - L[b].DZ;
                double d = Math.Sqrt(x * x + z * z); if (d >= APART || Math.Abs(L[a].Y - L[b].Y) > .3) continue; bool sa = still(a), sb = still(b); if (sa && sb) continue;
                if (d < 1e-4) { x = Math.Sin(a * 2.4 + b); z = Math.Cos(a * 2.4 + b); } else { x /= d; z /= d; }
                double push = APART - d; if (!sa) { px[a] += x * push * (sb ? 1 : .5); pz[a] += z * push * (sb ? 1 : .5); } if (!sb) { px[b] -= x * push * (sa ? 1 : .5); pz[b] -= z * push * (sa ? 1 : .5); }
            }
            var round = land.Around; if (round.Count > 0) for (int k = 0; k < n; k++)      // step U890: nobody stands in a cow or a cat either
            {
                if (still(k)) continue; var f = L[k]; Folk.Drawn(f, out double x, out double y, out double z);
                for (int o = 0; o < round.Count; o++) { if (round[o].Person) continue; double deep = round.In(o, this, x, y, z, 0, 1, 0, APART * .8, out double nx, out double nz, out double share); px[k] += nx * deep * share; pz[k] += nz * deep * share; }
            }
            for (int k = 0; k < n; k++)
            {
                var f = L[k]; if (f.Builds != 0) continue; if (f.DX == 0 && f.DZ == 0 && px[k] == 0 && pz[k] == 0) { f.DY = Kerb(f); continue; } double go = Math.Min(.5, dt * 7), back = Math.Max(0, 1 - dt * (still(k) ? 5 : px[k] != 0 || pz[k] != 0 ? 0 : .5));
                double x = (f.DX + px[k] * go) * back, z = (f.DZ + pz[k] * go) * back, sx = x - f.DX, sz = z - f.DZ, s = Math.Sqrt(sx * sx + sz * sz), l; if (s > PACE * dt) { x = f.DX + sx * PACE * dt / s; z = f.DZ + sz * PACE * dt / s; } l = Math.Sqrt(x * x + z * z); if (l > MOST) { x *= MOST / l; z *= MOST / l; } else if (l < 1e-3) x = z = 0;
                double y = land.StandY(f.X + x, f.Z + z) - land.StandY(f.X, f.Z); if (Math.Abs(y) > .09) { double q = Math.Max(0, 1 - dt * 6); x = f.DX * q; z = f.DZ * q; y = land.StandY(f.X + x, f.Z + z) - land.StandY(f.X, f.Z); }   // no step off a bank
                f.DX = x; f.DZ = z; f.DY = y + Kerb(f);
            }
            if (land.ArtRevision >= 455) for (int k = 0; k < n; k++) { Folk.Drawn(L[k], out double x, out double y, out double z); round.Tell(still(k) ? null : this, x, y, z, 0, 1, 0, APART * .8, true); }
        }
    }
}
