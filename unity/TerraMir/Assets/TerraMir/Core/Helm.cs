// Step U1257: a sailing boat that is steered (Core/Regatta). It turns towards the course it is given, the faster it goes the better; the sail goes to the side the wind leaves free, and how well it draws depends on where the wind comes
// from; from ahead the least, from the side the most. At the shore and at whatever floats the boat turns aside by itself and slides along: one never gets stuck.
using System;

namespace TerraMir.Core
{
    public sealed class Helm
    {
        public const double FULL = 1.62, TURN = 1.45, GUST = .62;      // cells a second with a good wind; how fast it comes round; what a gust gives on top
        public double X, Z, Yaw, V, Spin, Boom = .3, Heel, Boost; public double Goal = double.NaN; public bool Bumped { get; private set; }      // Goal: the course one wants, NaN: straight on; Boost: seconds of a gust that are left

        public static double Wrap(double a) { while (a > Math.PI) a -= 2 * Math.PI; while (a < -Math.PI) a += 2 * Math.PI; return a; }
        // off: how far the course is from the wind's eye, 0: it blows from ahead, π: from astern
        public static double Pull(double off) { off = Math.Abs(off); return off < 1.25 ? .74 + .26 * Step01(off / 1.25) : off < 2.1 ? 1 : 1 - .09 * Step01((off - 2.1) / (Math.PI - 2.1)); }
        static double Step01(double k) { k = Math.Max(0, Math.Min(1, k)); return k * k * (3 - 2 * k); }
        // the sail and how much the boat leans, as the trip's boat does it (Core/Cruise); wind: where it blows to
        public void Trim(double dt, double wind, double breeze, double t)
        {
            double rel = Wrap(wind - Yaw), off = Math.PI - Math.Abs(rel), side = rel >= 0 ? 1 : -1; bool slack = V < .12; double boom = slack ? -side * (.60 + .12 * Math.Sin(t * 2.1)) : -side * (.22 + off * .28), heel = slack ? 0 : -side * Math.Sin(Math.Min(off, Math.PI - .3)) * (.045 + breeze * .060 + (Boost > 0 ? .05 : 0)) - Spin * .070;
            Boom += (boom - Boom) * Math.Min(1, dt * 2.2); Heel += (heel - Heel) * Math.Min(1, dt * 2.4);
        }
        // free: a boat's hull has room there; afloat: there is water at least
        public void Sail(double dt, double wind, double breeze, Func<double, double, bool> free, double most = 1, Func<double, double, bool> afloat = null)
        {
            wet = afloat;             Boost = Math.Max(0, Boost - dt); double want = 0; if (!double.IsNaN(Goal)) { double d = Wrap(Goal - Yaw); want = Math.Max(-TURN, Math.Min(TURN, d * 2.6)) * (.45 + .55 * Math.Min(1, V / FULL)); } Spin += (want - Spin) * Math.Min(1, dt * 7); Yaw = Wrap(Yaw + Spin * dt);
            double pull = (FULL * Pull(Math.PI - Math.Abs(Wrap(wind - Yaw))) * (.90 + .10 * Math.Min(1, breeze)) * (1 - .16 * Math.Abs(Spin) / TURN) + (Boost > 0 ? GUST : 0)) * most; V += (pull - V) * Math.Min(1, dt * (pull > V ? Boost > 0 ? 2.2 : .9 : 1.3)); Bumped = false; if (V < .004 || dt <= 0) return;
            if (Goes(Yaw, V * dt, free)) return; Bumped = true; for (int k = 1; k <= 7; k++) foreach (int s in Spin >= 0 ? new[] { 1, -1 } : new[] { -1, 1 }) { double a = s * k * .24; if (!Goes(Yaw + a, V * dt * Math.Max(.25, Math.Cos(a)), free)) continue; Yaw = Wrap(Yaw + s * Math.Min(k * .24, 2.4 * dt)); V *= 1 - .9 * dt; return; }
            V *= Math.Max(0, 1 - 5 * dt); for (int k = 0; k < 16; k++) { double a = (k % 2 == 0 ? 1 : -1) * ((k + 1) / 2) * Math.PI / 8; if (free(X + Math.Sin(Yaw + a) * .5, Z + Math.Cos(Yaw + a) * .5)) { Yaw = Wrap(Yaw + Math.Sign(a) * Math.Min(Math.Abs(a), 2.4 * dt)); break; } }
        }
        // where it has no room (something drove against it) it may leave in every direction where there is water
        Func<double, double, bool> wet;
        bool Goes(double yaw, double far, Func<double, double, bool> free)
        {
            double sx = Math.Sin(yaw), sz = Math.Cos(yaw); double x = X + sx * far, z = Z + sz * far; if (!free(x, z) || !free(x + sx * .10, z + sz * .10)) { if (free(X, Z) || wet != null && !wet(x + sx * .30, z + sz * .30)) return false; } X = x; Z = z; return true;
        }
    }
}
