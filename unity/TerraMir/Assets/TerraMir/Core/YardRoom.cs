// Step U775: hens, roosters, turkeys and sheep of the farms choose their places each for itself, so two of them, or a sheep and a hen, could stand in each other. As with the residents (Core/Elbows) only
// where they are drawn moves: each asks here every frame for its place, and those who stand too close part gently, no further than MOST from their own place and never off a bank.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class YardRoom
    {
        public const double MOST = .45, PACE = .35, HURRY = .95;      // cells; cells a second; and when somebody comes along who will not wait (step U1100)
        sealed class Beast { public double X, Y, Z, R, DX, DZ, DY, LX = double.NaN, LZ, VX, VZ, Turn, Half, Thick, A; public bool Here, Still, Off; public Bankside.Stand Foot; }
        readonly Dictionary<int, Beast> all = new Dictionary<int, Beast>(); readonly List<Beast> near = new List<Beast>(); readonly Func<double, double, double> ground; readonly Bystanders round;
        readonly Func<double, double, double> kerb;
        // kerb: how much higher than the ground feet are at a place (step U917, Core/Kerbs)
        // beds (step U1133): their ways led straight through the flowers, a sheep had a foot in a bed a third of the time. They pass beside it now (Kerbs.Round), and turn as they do so
        readonly Func<Kerbs> beds; const double ROUND = Kerbs.FAR, ACROSS = .92, SOON = 6, JUMP = .5;      // how far aside they go for that; how soon they are used to a new pace; one that is further from where it was did not walk there
        public YardRoom(Func<double, double, double> ground, Bystanders round = null, Func<double, double, double> kerb = null, Func<Kerbs> beds = null) { this.ground = ground; this.round = round; this.kerb = kerb; this.beds = beds; }

        public LandShape Banks;      // step U1182: whoever stands at the foot of a bank goes before it (Core/Bankside), or null

        // once a frame, before the animals are drawn; from where they stood in the last one
        public void Step(double dt)
        {
            near.Clear(); foreach (var q in all.Values) { if (q.Here) near.Add(q); else { q.DX = q.DZ = q.DY = q.VX = q.VZ = q.Turn = 0; q.LX = double.NaN; q.Foot.Forget(); q.Off = false; } q.Here = false; }
            var flowers = beds?.Invoke(); if (flowers != null && dt > 0) foreach (var q in near)
            {
                double x = q.X - q.LX, z = q.Z - q.LZ, k = Math.Min(1, dt * SOON); if (double.IsNaN(x) || x * x + z * z > JUMP * JUMP) { q.VX = q.VZ = 0; } else { q.VX += (x / dt - q.VX) * k; q.VZ += (z / dt - q.VZ) * k; } q.LX = q.X; q.LZ = q.Z;
            }
            foreach (var q in near)
            {
                double px = 0, pz = 0; bool hurry = false;
                foreach (var o in near)
                {
                    if (o == q || q.Still) continue; double x = q.X + q.DX - o.X - o.DX, z = q.Z + q.DZ - o.Z - o.DZ, room = q.R + o.R; if (x > room || x < -room || z > room || z < -room || Math.Abs(q.Y - o.Y) > .35) continue; double d = Math.Sqrt(x * x + z * z); if (d >= room) continue;
                    if (d < 1e-4) { double w = q.X * 7 + q.R * 40 + near.IndexOf(q) * 2.4; x = Math.Sin(w); z = Math.Cos(w); } else { x /= d; z /= d; } double part = o.Still ? 1 : o.R / room; px += x * (room - d) * part; pz += z * (room - d) * part;      // the smaller one gives way more
                }
                if (round != null && !q.Still) for (int k = 0; k < round.Count; k++) { double deep = round.In(k, this, q.X + q.DX, q.Y + q.DY, q.Z + q.DZ, 0, 1, 0, q.R * 2, out double nx, out double nz, out double share); if (deep > 0) { px += nx * deep * share; pz += nz * deep * share; hurry |= round[k].Ahead > 0; } }      // step U890
                bool wall = false; if (Banks != null && !q.Still && q.Thick > 0) { double l = q.Foot.Away(Banks, q.X + q.DX, q.Z + q.DZ, q.A + q.Turn, q.Half, q.Thick, out double bx, out double bz); wall = l > 0; q.Off = wall || q.Off && (q.DX != 0 || q.DZ != 0); if (l > Bankside.SPARE) { double k = (l - Bankside.SPARE / 2) / l; px += bx * k; pz += bz * k; } }
                double tx = q.DX + px, tz = q.DZ + pz; if (px == 0 && pz == 0 && !wall) { double back = Math.Max(0, 1 - dt * .4); tx *= back; tz *= back; } double pace = hurry ? HURRY : PACE, most = wall ? Bankside.FURTHEST : MOST;
                if (flowers != null && !q.Still)
                {
                    TerraMath.Unwarp(q.X, q.Z, out double gx, out double gz); if (flowers.Round(gx, gz, q.VX, q.VZ, q.R, q.DX, q.DZ, out double ax, out double az)) { most = Math.Max(most, ROUND); if (ax != 0) tx = ax > 0 ? Math.Max(tx, ax) : Math.Min(tx, ax); if (az != 0) tz = az > 0 ? Math.Max(tz, az) : Math.Min(tz, az); pace = Math.Max(pace, Math.Sqrt(q.VX * q.VX + q.VZ * q.VZ) * 1.3); }
                }
                double far = Math.Sqrt(tx * tx + tz * tz); if (far > most) { tx *= most / far; tz *= most / far; }
                double sx = tx - q.DX, sz = tz - q.DZ, s = Math.Sqrt(sx * sx + sz * sz), go = pace * dt; if (s > go) { tx = q.DX + sx * go / s; tz = q.DZ + sz * go / s; }
                if (flowers != null && !q.Still)      // and its way back to its own place does not lead through the flowers either: it waits on this side until its way goes on
                {
                    TerraMath.Unwarp(q.X + tx, q.Z + tz, out double gx, out double gz); if (flowers.Leave(gx, gz, q.R * .6, out double ex, out double ez)) { double el = Math.Sqrt(ex * ex + ez * ez), k = Math.Min(1, (go + s) / el), nx = tx + ex * k, nz = tz + ez * k; if (nx * nx + nz * nz < ACROSS * ACROSS) { tx = nx; tz = nz; } }
                }
                double up = ground(q.X + tx, q.Z + tz) - ground(q.X, q.Z); if (q.Off ? !May(q, up) : up > .09 || up < -.09) { double k = Math.Max(0, 1 - dt * 4); tx = q.DX * k; tz = q.DZ * k; up = ground(q.X + tx, q.Z + tz) - ground(q.X, q.Z); if (Math.Abs(up) > .2 && !(q.Off && May(q, up))) tx = tz = up = 0; }
                if (flowers != null && dt > 0)      // it looks where it goes, not where its way goes
                {
                    double v = Math.Sqrt(q.VX * q.VX + q.VZ * q.VZ), ux = q.VX + (tx - q.DX) / dt, uz = q.VZ + (tz - q.DZ) / dt, turn = v < .06 ? 0 : Math.Atan2(ux * q.VZ - uz * q.VX, ux * q.VX + uz * q.VZ); q.Turn += (Math.Max(-1, Math.Min(1, turn)) - q.Turn) * Math.Min(1, dt * 5);
                }
                q.DX = tx; q.DZ = tz; q.DY = up;
            }
        }

        // step U1133: how far it is turned from its own way, round y as Math.Atan2(x, z) counts
        bool May(Beast q, double up) { TerraMath.Unwarp(q.X, q.Z, out double gx, out double gz); return Bankside.May(Banks, gx, gz, up); }
        public double Turn(int key) => all.TryGetValue(key, out var q) ? q.Turn : 0;
        // the animal's place as it is drawn; key: which one, r: how much room it takes, still: it keeps its place and the others go round it (a sheep being shorn); a: which way it faces, long and thick: its body, for a bank behind it (0: as if there were none)
        public void Of(int key, ref double x, ref double y, ref double z, double r, bool still = false, double a = 0, double length = 0, double thick = 0)
        {
            if (!all.TryGetValue(key, out var q)) all[key] = q = new Beast(); q.X = x; q.Y = y; q.Z = z; q.R = r; q.A = a; q.Thick = thick; q.Half = Math.Max(0, length - thick) / 2; q.Here = true; q.Still = still; x += q.DX; y += q.DY; z += q.DZ; if (kerb != null) y += kerb(x, z); round?.Tell(this, x, y, z, 0, 1, 0, r * 2);
        }
    }
}
