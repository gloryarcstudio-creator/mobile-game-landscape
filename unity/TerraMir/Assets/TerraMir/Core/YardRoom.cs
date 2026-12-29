// Step U775: hens, roosters, turkeys and sheep of the farms choose their places each for itself, so two of them, or a sheep and a hen, could stand in each other. As with the residents (Core/Elbows) only
// where they are drawn moves: each asks here every frame for its place, and those who stand too close part gently, no further than MOST from their own place and never off a bank.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class YardRoom
    {
        public const double MOST = .45, PACE = .35, HURRY = .95;      // cells; cells a second; and when somebody comes along who will not wait (step U1100)
        sealed class Beast { public double X, Y, Z, R, DX, DZ, DY; public bool Here, Still; }
        readonly Dictionary<int, Beast> all = new Dictionary<int, Beast>(); readonly List<Beast> near = new List<Beast>(); readonly Func<double, double, double> ground; readonly Bystanders round;
        readonly Func<double, double, double> kerb;
        // kerb: how much higher than the ground feet are at a place (step U917, Core/Kerbs)
        public YardRoom(Func<double, double, double> ground, Bystanders round = null, Func<double, double, double> kerb = null) { this.ground = ground; this.round = round; this.kerb = kerb; }

        // once a frame, before the animals are drawn; from where they stood in the last one
        public void Step(double dt)
        {
            near.Clear(); foreach (var q in all.Values) { if (q.Here) near.Add(q); else q.DX = q.DZ = q.DY = 0; q.Here = false; }
            foreach (var q in near)
            {
                double px = 0, pz = 0; bool hurry = false;
                foreach (var o in near)
                {
                    if (o == q || q.Still) continue; double x = q.X + q.DX - o.X - o.DX, z = q.Z + q.DZ - o.Z - o.DZ, room = q.R + o.R; if (x > room || x < -room || z > room || z < -room || Math.Abs(q.Y - o.Y) > .35) continue; double d = Math.Sqrt(x * x + z * z); if (d >= room) continue;
                    if (d < 1e-4) { double w = q.X * 7 + q.R * 40 + near.IndexOf(q) * 2.4; x = Math.Sin(w); z = Math.Cos(w); } else { x /= d; z /= d; } double part = o.Still ? 1 : o.R / room; px += x * (room - d) * part; pz += z * (room - d) * part;      // the smaller one gives way more
                }
                if (round != null && !q.Still) for (int k = 0; k < round.Count; k++) { double deep = round.In(k, this, q.X + q.DX, q.Y + q.DY, q.Z + q.DZ, 0, 1, 0, q.R * 2, out double nx, out double nz, out double share); if (deep > 0) { px += nx * deep * share; pz += nz * deep * share; hurry |= round[k].Ahead > 0; } }      // step U890
                double tx = q.DX + px, tz = q.DZ + pz; if (px == 0 && pz == 0) { double back = Math.Max(0, 1 - dt * .4); tx *= back; tz *= back; } double far = Math.Sqrt(tx * tx + tz * tz); if (far > MOST) { tx *= MOST / far; tz *= MOST / far; }
                double sx = tx - q.DX, sz = tz - q.DZ, s = Math.Sqrt(sx * sx + sz * sz), go = (hurry ? HURRY : PACE) * dt; if (s > go) { tx = q.DX + sx * go / s; tz = q.DZ + sz * go / s; }
                double up = ground(q.X + tx, q.Z + tz) - ground(q.X, q.Z); if (Math.Abs(up) > .09) { double k = Math.Max(0, 1 - dt * 4); tx = q.DX * k; tz = q.DZ * k; up = ground(q.X + tx, q.Z + tz) - ground(q.X, q.Z); if (Math.Abs(up) > .2) tx = tz = up = 0; }
                q.DX = tx; q.DZ = tz; q.DY = up;
            }
        }

        // the animal's place as it is drawn; key: which one, r: how much room it takes, still: it keeps its place and the others go round it (a sheep being shorn)
        public void Of(int key, ref double x, ref double y, ref double z, double r, bool still = false)
        {
            if (!all.TryGetValue(key, out var q)) all[key] = q = new Beast(); q.X = x; q.Y = y; q.Z = z; q.R = r; q.Here = true; q.Still = still; x += q.DX; y += q.DY; z += q.DZ; if (kerb != null) y += kerb(x, z); round?.Tell(this, x, y, z, 0, 1, 0, r * 2);
        }
    }
}
