// Where a forged thing belongs on a house (step U1227): the horseshoe over the entrance, the lantern under the edge of the roof beside it, the weathercock on
// the ridge away from the chimney. Every kind of house looks different, so the places are found on its own model with rays, as OwnHouse finds the nests.
// All of it from the house's origin; a fit's Yaw is the way it looks (sin, cos), like that of a figure.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Ironfits
    {
        public const int KINDS = 3, SHOE = 0, VANE = 1, LAMP = 2;
        public const double SHOESIZE = 1.45, LAMPSIZE = 1.30, VANESIZE = 1.80, VANEPOLE = .105, ENTRY = .09;      // ENTRY: the middle of the steps and the door, to the right of the house's own middle
        public sealed class Fit
        {
            public int Kind; public double[] At; public double Yaw, Size, Hang;      // Hang: how long the chain over the lantern is
            public double U, W, Under;                                               // the same place in the house's own frame, and the floor under it
        }

        // the three places, null where the model has none
        public static Fit[] Of(OwnHouse h, string mesh)
        {
            var L = new Fit[KINDS]; if (h == null) return L; L[SHOE] = Shoe(h); L[LAMP] = Lamp(h); L[VANE] = Vane(h, mesh); return L;
        }

        // how far to the front (w) the foremost face is that one sees over a point of the front at a height; NaN: none
        static double Front(OwnHouse h, double u, double y) { var o = h.At(u, 1.3); var d = h.At(0, -1); double far = SwallowNest.Ray(h.Walls, o[0], y, o[1], d[0], 0, d[1], 1.6); return far < 0 ? double.NaN : 1.3 - far; }
        static double Ground(OwnHouse h, double u, double w) { var o = h.At(u, w); return h.Floor(o[0], o[1]); }
        static double Top(OwnHouse h, double u, double w) { var o = h.At(u, w); return h.Height(o[0], o[1]); }
        static Fit Place(OwnHouse h, int kind, double u, double w, double y, double yaw, double size) { var o = h.At(u, w); return new Fit { Kind = kind, At = new[] { o[0], y, o[1] }, Yaw = yaw, Size = size, U = u, W = w }; }

        // over the steps: on the board along the edge of a porch or on the gable that stands out over a head, else (a round wall under straw) over the frame of the door
        static Fit Shoe(OwnHouse h)
        {
            double low = Ground(h, ENTRY, .5) + .38, was = Front(h, ENTRY, low), frame = double.NaN;
            for (double y = low + .01; y < .95; y += .01)
            {
                double w = Front(h, ENTRY, y), step = w - was; was = w; if (double.IsNaN(step)) continue; if (step < -.015) frame = y; if (step < .10) continue;
                double more = Front(h, ENTRY, y + .025); if (double.IsNaN(more) || Math.Abs(more - w) > .012) break; double up = Front(h, ENTRY, y + .11); bool high = !double.IsNaN(up) && Math.Abs(up - w) < .02;
                return Nailed(h, w, y + (high ? .075 : .012));
            }
            return double.IsNaN(frame) ? null : Nailed(h, Front(h, ENTRY, frame + .06), frame + .06);
        }
        static Fit Nailed(OwnHouse h, double w, double y)
        {
            double a = Front(h, ENTRY - .03, y), b = Front(h, ENTRY + .03, y), turn = double.IsNaN(a) || double.IsNaN(b) || Math.Abs(a - b) > .03 ? 0 : Math.Atan2(a - b, .06);
            var f = Place(h, SHOE, ENTRY, w, y, h.Turn + turn, SHOESIZE); f.Under = Math.Max(Ground(h, ENTRY, w + .02), Ground(h, ENTRY, w + .12)); return f;
        }

        // under the edge of the roof beside the steps, as far down as hands reach
        static Fit Lamp(OwnHouse h)
        {
            foreach (double u in new[] { .42, -.42, .37, -.37, .32, -.32, .28, -.24 })
            {
                double w = double.NaN, y = Ground(h, u, .5) + .38, was = Front(h, u, y); for (y += .01; y < .95; y += .01) { double f = Front(h, u, y), step = double.IsNaN(was) ? (f > .4 ? 1 : 0) : f - was; was = f; if (step >= .10) { w = f - .020; break; } }
                if (double.IsNaN(w)) continue; double floor = Ground(h, u, w), at = Math.Min(y - .014, floor + .47), low = at - .083 * LAMPSIZE; bool free = true;
                foreach (double e in new[] { -.05, 0, .05 }) foreach (double q in new[] { low, (low + at) / 2, at }) { double f = Front(h, u + e, q); if (!double.IsNaN(f) && f > w - .045) free = false; }
                if (!free) continue; var p = Place(h, LAMP, u, w, at, h.Turn, LAMPSIZE); p.Hang = y - at; p.Under = floor; return p;
            }
            return null;
        }

        // a point of the ridge: in one direction the roof falls away on both sides, along the other it goes on. On a flat roof near the front of it, where one can walk up to it
        static Fit Vane(OwnHouse h, string mesh)
        {
            if (Topknot.Has(mesh)) return Place(h, VANE, Topknot.X, Topknot.Z, Topknot.Ring(mesh) + .12, h.Turn, VANESIZE);
            const int N = 37; const double G = .04; var top = new double[N, N]; double P(int k) => (k - N / 2) * G; for (int i = 0; i < N; i++) for (int j = 0; j < N; j++) top[i, j] = Top(h, P(i), P(j));
            double[] flue = h.Flue; double roof = 0; for (int i = 0; i < N; i++) for (int j = 0; j < N; j++) { var o = h.At(P(i), P(j)); if (top[i, j] > roof && (flue == null || TerraMath.JsHypot(o[0] - flue[0], o[1] - flue[2]) > .2)) roof = top[i, j]; }
            int bi = -1, bj = 0, along = 0; double most = 0;
            for (int i = 4; i < N - 4; i++) for (int j = 4; j < N - 4; j++)
            {
                double y = top[i, j]; if (y < roof - .45) continue; var o = h.At(P(i), P(j)); double off = flue == null ? 1 : TerraMath.JsHypot(o[0] - flue[0], o[1] - flue[2]); if (off < .18) continue;
                for (int way = 0; way < 3; way++)
                {
                    int a = way == 0 ? 2 : 0, b = way == 0 ? 0 : 2; double l = top[i - a, j - b], r = top[i + a, j + b], f = top[i - b * 3 / 2, j - a * 3 / 2], g = top[i + b * 3 / 2, j + a * 3 / 2]; bool goes = Math.Abs(f - y) < .035 && Math.Abs(g - y) < .035; if (!goes) continue;
                    double value = 3 * y + .5 * Math.Min(.8, off); if (way < 2 && y < roof - .22) continue; if (way == 2) { bool flat = true; for (int e = -3; e < 4 && flat; e++) for (int q = -3; q < 4; q++) flat &= Math.Abs(top[i + e, j + q] - y) < .02; if (!flat) continue; value += .6 * P(j) - 2.8 * y; }
                    else { if (l < .5 || r < .5 || y - l < .02 || y - r < .02 || y - l > .16 || y - r > .16) continue; value += .15 * P(j) - 2 * Math.Abs(l - r); }
                    if (value > most) { most = value; bi = i; bj = j; along = way; }
                }
            }
            if (bi < 0) return null; double u = P(bi), v = P(bj), high = top[bi, bj];
            if (along < 2) for (int k = -4; k < 5; k++) { double x = P(bi) + (along == 0 ? .008 * k : 0), z = P(bj) + (along == 1 ? .008 * k : 0), y = Top(h, x, z); if (y > high) { high = y; u = x; v = z; } }      // the very top of it
            return Place(h, VANE, u, v, high, h.Turn, VANESIZE);
        }

        // ---- how somebody gets to it ----

        public const double ARMS = .145;      // how far from the thing they stand
        public sealed class Climb
        {
            public List<double[]> Way = new List<double[]>();      // from the ground before the house to the place where they work, x, y, z from its origin
            public double Face, Lift;                              // where they look there; how high they stand over the floor
            public double[] Stool, Ladder;                         // x, y, z of the stool that is so high; the ladder: its foot x, y, z, its head x, y, z
            public double Long { get { double l = 0; for (int k = 1; k < Way.Count; k++) l += Span(Way[k - 1], Way[k]); return l; } }
            // a point of the way, and whether it goes up there
            public double[] At(double l, out bool up, out double yaw)
            {
                up = false; yaw = Face; for (int k = 1; k < Way.Count; k++)
                {
                    double[] a = Way[k - 1], b = Way[k]; double d = Span(a, b); if (l > d && k < Way.Count - 1) { l -= d; continue; } double t = d < 1e-9 ? 1 : Math.Min(1, l / d), flat = TerraMath.JsHypot(b[0] - a[0], b[2] - a[2]);
                    up = Math.Abs(b[1] - a[1]) > 1.6 * flat; if (flat > .004) yaw = Math.Atan2(b[0] - a[0], b[2] - a[2]); return new[] { a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t };
                }
                return Way[Way.Count - 1];
            }
            static double Span(double[] a, double[] b) => Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1]) + (a[2] - b[2]) * (a[2] - b[2]));
        }

        // side: for the vane, from which side of the house the ladder goes up (0 left, 1 right, 2 behind, 3 before); null: not from there
        public static Climb Reach(OwnHouse h, Fit f, int side = 0) => f == null ? null : f.Kind == VANE ? Over(h, f, side) : f.Kind == SHOE ? Before(h, f, f.U, f.W, .450) : Inside(h, f) ?? Before(h, f, f.U, f.W, .415);

        static double[] On(OwnHouse h, double u, double w, double y) { var o = h.At(u, w); return new[] { o[0], y, o[1] }; }
        // from the front: they stand before it on the ground or a step, on a stool, or a ladder leans on the gable under it
        static Climb Before(OwnHouse h, Fit f, double u, double w, double high)
        {
            var c = new Climb { Face = (f.Kind == SHOE ? f.Yaw : h.Turn) + Math.PI }; double g = Ground(h, u, w + ARMS), lift = f.At[1] - high - g; c.Way.Add(On(h, u, Math.Max(w + .30, .90), Ground(h, u, Math.Max(w + .30, .90))));
            if (lift > .13)
            {
                if (f.Kind != SHOE) return null; const double FOOT = .150; double foot = Ground(h, u, w + FOOT), top = f.At[1] - .075, k = (g + lift - foot) / (top - foot), off = .012 + (FOOT - .012) * (1 - k) + .052;
                c.Ladder = new double[6]; On(h, u, w + FOOT, foot).CopyTo(c.Ladder, 0); On(h, u, w + .012, top).CopyTo(c.Ladder, 3); c.Way.Add(On(h, u, w + FOOT + .056, foot)); c.Way.Add(On(h, u, w + off, g + lift)); c.Lift = lift; return c;
            }
            if (lift > .02) { c.Stool = On(h, u, w + ARMS, g); c.Way.Add(On(h, u, w + ARMS + .130, Ground(h, u, w + ARMS + .130))); c.Way.Add(On(h, u, w + ARMS + .075, g + lift)); c.Lift = lift; } else lift = 0;
            c.Way.Add(On(h, u, w + ARMS, g + lift)); return c;
        }
        // on the deck of the porch, up the steps and along behind the lantern, a little to its side, so that one sees who hangs it; null: there is no room for that
        const double ASIDE = .085;
        static Climb Inside(OwnHouse h, Fit f)
        {
            double s = Math.Sign(f.U - ENTRY), w = f.W - ARMS + .025, end = f.U - s * ASIDE, deck = f.Under; if (deck < .05) return null; for (int k = 0; k <= 8; k++) { double u = ENTRY + (end - ENTRY) * k / 8, wall = Front(h, u, deck + .26); if (!double.IsNaN(wall) && wall > w - .075 || Math.Abs(Ground(h, u, w) - deck) > .03) return null; }
            double lift = f.At[1] - .415 - deck; if (lift > .13) return null; if (lift < .02) lift = 0; var c = new Climb { Face = h.Turn + s * .45, Lift = lift };
            foreach (double q in new[] { f.W + .30, f.W + .18, f.W + .08, f.W - .04 }) c.Way.Add(On(h, ENTRY, q, Ground(h, ENTRY, q))); c.Way.Add(On(h, ENTRY + s * .04, w, deck));
            if (lift > 0) { c.Stool = On(h, end, w, deck); c.Way.Add(On(h, end - s * .13, w, deck)); c.Way.Add(On(h, end - s * .075, w, deck + lift)); } c.Way.Add(On(h, end, w, deck + lift)); return c;
        }
        // up a ladder against the edge of the roof and straight on to the vane, if the roof goes up evenly there
        static Climb Over(OwnHouse h, Fit f, int side)
        {
            double sx = side == 0 ? -1 : side == 1 ? 1 : 0, sz = side == 2 ? -1 : side == 3 ? 1 : 0, vx = f.At[0], vz = f.At[2], from = sx != 0 ? vx * sx : vz * sz, edge = double.NaN, was = 0, rise = 0; var roof = new List<double[]>();      // from: how far out the vane itself is
            for (double q = 1.10, end = from + ARMS; q > end - 1e-9; q = q > end + 1e-9 ? Math.Max(end, q - .05) : q - 1)      // the last step ends exactly there
            {
                double x = sx != 0 ? sx * q : vx, z = sx != 0 ? vz : sz * q, y = h.Height(x, z); if (double.IsNaN(edge)) { if (y > .5) { edge = q; rise = was = y; } else continue; }
                if (Math.Abs(y - was) > .14) return null; was = y; roof.Add(new[] { x, y, z });
            }
            if (double.IsNaN(edge) || roof.Count == 0 || Math.Abs(f.At[1] - was) > .30) return null; double e = edge + .02, away = .055, foot = e + .30; double[] P(double q, double y) => new[] { sx != 0 ? sx * q : vx, y, sx != 0 ? vz : sz * q };
            var c = new Climb { Face = Math.Atan2(-sx, -sz), Lift = was, Ladder = new double[6] }; P(foot, 0).CopyTo(c.Ladder, 0); P(e, rise + .06).CopyTo(c.Ladder, 3);
            c.Way.Add(P(foot + .10, 0)); c.Way.Add(P(foot + away, 0)); c.Way.Add(P(e + away * .6, rise)); foreach (var q in roof) c.Way.Add(q); return c;
        }
    }

    // ---- the forged things themselves, as they are nailed, hung and set up; in the smithy they hang on the wall (Core/Smithroom) ----
    public static partial class Herds
    {
        // the horseshoe on a wall, ends up so that luck stays in it; its middle at 0, z to the front
        public static void Fitshoe(Sculpt m) => Sized(m, C(0, 0, 0), Ironfits.SHOESIZE, 0, 0, q => Posed(q, C(0, -.0155, .0030), C(0, 0, 1), C(0, 1, 0), x => Ironware(x, 0)));
        // where its two nails are driven in, from its middle
        public static double[] Shoenail(int side) => new[] { side * .0275 * Ironfits.SHOESIZE, .0130 * Ironfits.SHOESIZE, .0062 * Ironfits.SHOESIZE };
        // the lantern that hangs from 0
        public static void Fitlamp(Sculpt m) => Sized(m, C(0, 0, 0), Ironfits.LAMPSIZE, 0, 0, q => Forgedlantern(q, true));
        // what it hangs on: a hook for a low board, a chain where the roof is high
        static void Fitchain(Sculpt m, double[] at, double yaw, double high)
        {
            var c = Lit(FORGED, 1.7); double s = Math.Sin(yaw), k = Math.Cos(yaw); double[] P(double x, double y) => C(at[0] + x * k, at[1] + y, at[2] - x * s); if (high < .030) { m.Stick(new[] { P(0, high + .012), P(0, high), P(.0060, high * .5), P(.0040, -.0040), P(-.0040, -.0040) }, Even(5, .0026), c, t => 1.1, 6); return; }
            int n = Math.Max(1, (int)Math.Round((high - .006) / .0165)); double each = (high + .002) / n; for (int q = 0; q < n; q++)
            {
                double y0 = q * each - .004, y1 = y0 + each + .004, mid = (y0 + y1) / 2, a = (y1 - y0) / 2, b = .0056; var ring = new double[11][]; for (int j = 0; j < 11; j++) { double w = Math.PI * j / 5, x = b * Math.Cos(w), y = mid + a * Math.Sin(w); ring[j] = q % 2 == 0 ? P(x, y) : C(at[0] + x * s, at[1] + y, at[2] + x * k); } m.Stick(ring, Even(11, .0017), c, t => 1.1, 5);
            }
            m.Stick(new[] { P(0, high - .004), P(0, high + .012) }, new[] { .0050, .0036 }, c, t => 1.1, 7);
        }
        // the pole of the weathercock: a boot on the ridge, the four winds halfway up
        public static void Fitpole(Sculpt m)
        {
            var c = Lit(FORGED, 1.7); const double H = Ironfits.VANEPOLE; Turn(m, new[,] { { 0, -.0420 }, { .0240, -.0420 }, { .0205, -.0120 }, { .0110, .0060 }, { .0075, .0180 }, { .0050, .0200 }, { .0044, H - .010 }, { .0044, H - .008 }, { .0074, H - .004 }, { .0060, H }, { 0, H + .001 } }, 12, (k, w) => k < 5 ? Lit(FORGED, 2.1) : c);
            for (int k = 0; k < 4; k++) { double a = Math.PI / 2 * k, x = Math.Sin(a), z = Math.Cos(a); m.Stick(new[] { C(x * .003, H * .58, z * .003), C(x * .040, H * .58, z * .040) }, Even(2, .0021), c, t => 1, 6); Orb(m, C(x * .043, H * .58, z * .043), .0052, .0052, .0052, y => k == 0 ? Lit(LEAFGOLD, 1) : c, 8, 6); }
        }
        // what turns on it: the arrow points along z, the cockerel looks there too
        public static void Fitcock(Sculpt m)
        {
            Sized(m, C(0, .0060, 0), Ironfits.VANESIZE, 0, 0, q =>
            {
                Posed(q, C(0, 0, -.0500), C(1, 0, 0), C(0, 0, 1), x => Vanearrow(x, Lit(FORGED, 1.9), false)); Posed(q, C(0, 0, 0), C(1, 0, 0), C(0, 1, 0), x => Vanecock(x, LEAFGOLD, C(.700, .110, .060))); q.Stick(new[] { C(0, -.0050, 0), C(0, .0040, 0) }, new[] { .0042, .0036 }, Lit(FORGED, 1.9), t => 1, 8);
            });
        }
        // all that a house has of it and that stands still (bits: Ironfits' kinds), in the house's own place
        public static void Fitted(Sculpt m, Ironfits.Fit[] fits, int bits)
        {
            foreach (var f in fits)
            {
                if (f == null || (bits >> f.Kind & 1) == 0) continue; if (f.Kind == Ironfits.SHOE) Sized(m, f.At, 1, f.Yaw, 0, Fitshoe); else if (f.Kind == Ironfits.VANE) Sized(m, f.At, 1, f.Yaw, 0, Fitpole); else { Sized(m, f.At, 1, f.Yaw, 0, Fitlamp); Fitchain(m, f.At, f.Yaw, f.Hang); }
            }
        }
    }
}
