// Step U1093: the way of a wheel from place to place: straight in between and round at the corners, where the page turns on the spot and the bicycle slid on sideways until it looked the new way. Where the way goes
// back on itself it is a small loop.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Wheeltrack
    {
        public const double BEND = .42, BACK = -.9; const double WIDE = .42, DEEP = .58;      // so long before a corner it begins to turn; from there on it is a way back; the loop of that
        readonly List<double> xs = new List<double>(), zs = new List<double>(); double on;
        public int Next { get; private set; } = 1;                  // the place it goes to, 0: where it began
        public int Count => xs.Count;
        public double X { get; private set; } public double Z { get; private set; }

        public void Begin(double x, double z) { xs.Clear(); zs.Clear(); xs.Add(X = x); zs.Add(Z = z); on = 0; Next = 1; }
        public void Add(double x, double z) { int n = xs.Count - 1; if (Math.Abs(xs[n] - x) + Math.Abs(zs[n] - z) > 1e-3) { xs.Add(x); zs.Add(z); } }
        double Long(int k) { double dx = xs[k] - xs[k - 1], dz = zs[k] - zs[k - 1]; return Math.Sqrt(dx * dx + dz * dz); }      // from the place before k to k
        double Bend(int k) => k <= 0 || k >= Count - 1 ? 0 : Math.Min(BEND, Math.Min(Long(k), Long(k + 1)) / 2);
        // how far it is to the end, up to so far
        public double Left(double most) { double sum = -on; for (int k = Next; k < Count && sum < most; k++) sum += Long(k); return Math.Max(0, Math.Min(most, sum)); }

        // goes on by so much, in a loop or a sharp corner by less; false: it has come to the end
        public bool Go(double by)
        {
            double x = X, z = Z, was = on, part = by; int next = Next;
            for (int k = 0; ; k++) { if (!Step(part)) return false; double d = Math.Sqrt((X - x) * (X - x) + (Z - z) * (Z - z)); if (d <= by * 1.02 || k == 3) return true; on = was; Next = next; part *= by / d; }
        }
        bool Step(double by)
        {
            on += by; while (Next < Count && on >= Long(Next)) { on -= Long(Next); Next++; }
            if (Next >= Count) { on = 0; Next = Count; X = xs[Count - 1]; Z = zs[Count - 1]; return false; }
            double l = Long(Next), before = Bend(Next - 1), after = Bend(Next); if (on < before) Round(Next - 1, before, .5 + on / before / 2); else if (l - on < after) Round(Next, after, .5 - (l - on) / after / 2); else { double t = on / l; X = xs[Next - 1] + (xs[Next] - xs[Next - 1]) * t; Z = zs[Next - 1] + (zs[Next] - zs[Next - 1]) * t; }
            return true;
        }

        // round the corner k, t from 0 to 1
        void Round(int k, double r, double t)
        {
            double a = Long(k), b = Long(k + 1), ux = (xs[k] - xs[k - 1]) / a, uz = (zs[k] - zs[k - 1]) / a, vx = (xs[k + 1] - xs[k]) / b, vz = (zs[k + 1] - zs[k]) / b, s = 1 - t;
            if (ux * vx + uz * vz < BACK) { double k3 = 3 * s * t * r / BEND, ahead = k3 * DEEP, side = k3 * (s - t) * WIDE; X = xs[k] + (vx * t - ux * s) * r + ux * ahead + uz * side; Z = zs[k] + (vz * t - uz * s) * r + uz * ahead - ux * side; return; }
            X = xs[k] - ux * r * s * s + vx * r * t * t; Z = zs[k] - uz * r * s * s + vz * r * t * t;
        }
    }
}
