// Step U749: the two ships. On the page a hull is a long box and a sail a board; here the hull is bent out of planks that run together at the bow, with a rail, a deck and a cabin with lit windows,
// and the sails are filled by the wind. The ship of the voyages has two masts, a crow's nest and a blue band, the merchant's red stripes and its goods on deck. As large as the exported ones, the bow
// toward +z, the water at 0 (Runtime/ShipView draws them in their place).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Vessels
    {
        static readonly double[] WOOD = { .24, .115, .045 }, DARK = { .10, .045, .02 }, DECK = { .50, .335, .17 }, RAIL = { .42, .23, .09 }, SAIL = { .93, .85, .68 }, RED = { .55, .065, .045 }, BLUE = { .045, .20, .52 }, GOLD = { .86, .52, .09 }, ROPE = { .33, .24, .13 }, PANE = { .15, .26, .29 }, SACK = { .62, .47, .27 }, IRON = { .05, .05, .055 };

        sealed class Yard
        {
            public List<double> Pos, Nor, Col; public List<int> Tri; public double Stern, Bow, Wide, Side, Rise;
            Sculpt own; Sculpt Own => own ??= new Sculpt(Pos, Nor, Col, Tri);      // step U1207: the same lists, for whoever listens for boards (Core/Planks)
            public int Put(double x, double y, double z, double nx, double ny, double nz, double[] c, double light = 1)
            {
                double l = Math.Sqrt(nx * nx + ny * ny + nz * nz); if (l < 1e-9) l = ny = 1; Pos.Add(x); Pos.Add(y); Pos.Add(z); Nor.Add(nx / l); Nor.Add(ny / l); Nor.Add(nz / l); for (int k = 0; k < 3; k++) Col.Add(Math.Min(1, c[k] * light)); return Pos.Count / 3 - 1;
            }
            // a triangle that looks where its corners' light looks
            public void Three(int a, int b, int c)
            {
                double P(int i, int k) => Pos[i * 3 + k]; double ux = P(b, 0) - P(a, 0), uy = P(b, 1) - P(a, 1), uz = P(b, 2) - P(a, 2), vx = P(c, 0) - P(a, 0), vy = P(c, 1) - P(a, 1), vz = P(c, 2) - P(a, 2), x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx; if (x * x + y * y + z * z < 1e-16) return;
                double on = 0; foreach (int i in new[] { a, b, c }) on += Nor[i * 3] * x + Nor[i * 3 + 1] * y + Nor[i * 3 + 2] * z; Tri.Add(a); if (on > 0) { Tri.Add(b); Tri.Add(c); } else { Tri.Add(c); Tri.Add(b); }
            }
            public void Four(int a, int b, int c, int d) { Three(a, b, c); Three(a, c, d); }

            // a sheet of nu by nv fields; at: where it is; out: a way its light looks (its sign counts); both: to be seen from behind too
            public void Sheet(int nu, int nv, Func<double, double, double[]> at, double[] c, double[] outward, bool both = false, Func<double, double, double> light = null)
            {
                for (int side = 0; side < (both ? 2 : 1); side++)
                {
                    int start = Pos.Count / 3;
                    var n = new int[nu + 1, nv + 1]; for (int i = 0; i <= nu; i++) for (int j = 0; j <= nv; j++)
                    {
                        double u = i / (double)nu, v = j / (double)nv; const double E = .01; var p = at(u, v); double[] a = at(Math.Max(0, u - E), v), b = at(Math.Min(1, u + E), v), d = at(u, Math.Max(0, v - E)), e = at(u, Math.Min(1, v + E)); double ux = b[0] - a[0], uy = b[1] - a[1], uz = b[2] - a[2], vx = e[0] - d[0], vy = e[1] - d[1], vz = e[2] - d[2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx;
                        if (x * x + y * y + z * z < 1e-18) { x = outward[0]; y = outward[1]; z = outward[2]; } double s = x * outward[0] + y * outward[1] + z * outward[2] < 0 != (side == 1) ? -1 : 1; n[i, j] = Put(p[0], p[1], p[2], x * s, y * s, z * s, c, light == null ? 1 : light(u, v));
                    }
                    for (int i = 0; i < nu; i++) for (int j = 0; j < nv; j++) Four(n[i, j], n[i + 1, j], n[i + 1, j + 1], n[i, j + 1]); if (!both) Core.Planks.Strake(Own, start, nu, nv, c);
                }
            }

            // a round spar from a to b, so thick at its ends, closed there
            public void Spar(double[] a, double[] b, double ra, double rb, double[] c, int sides = 7, bool ends = true)
            {
                double dx = b[0] - a[0], dy = b[1] - a[1], dz = b[2] - a[2], l = Math.Sqrt(dx * dx + dy * dy + dz * dz); dx /= l; dy /= l; dz /= l; double ux = Math.Abs(dy) < .9 ? dz : 0, uy = Math.Abs(dy) < .9 ? 0 : -dz, uz = Math.Abs(dy) < .9 ? -dx : dy, m = Math.Sqrt(ux * ux + uy * uy + uz * uz); ux /= m; uy /= m; uz /= m; double vx = dy * uz - dz * uy, vy = dz * ux - dx * uz, vz = dx * uy - dy * ux; int first = Pos.Count / 3;
                for (int k = 0; k < 2; k++) for (int i = 0; i < sides; i++) { double w = Math.PI * 2 * i / sides, x = Math.Cos(w), y = Math.Sin(w), nx = ux * x + vx * y, ny = uy * x + vy * y, nz = uz * x + vz * y, r = k == 0 ? ra : rb; var p = k == 0 ? a : b; Put(p[0] + nx * r, p[1] + ny * r, p[2] + nz * r, nx, ny, nz, c); }
                for (int i = 0; i < sides; i++) { int j = (i + 1) % sides; Four(first + i, first + j, first + j + sides, first + i + sides); } Core.Planks.Spar(Own, first, l, sides, ra, rb, c); if (!ends) return;
                for (int k = 0; k < 2; k++) { int at = Pos.Count / 3; double s = k == 0 ? -1 : 1; for (int i = 0; i < sides; i++) Put(Pos[(first + k * sides + i) * 3], Pos[(first + k * sides + i) * 3 + 1], Pos[(first + k * sides + i) * 3 + 2], dx * s, dy * s, dz * s, c, 1.1); for (int i = 1; i + 1 < sides; i++) Three(at, at + i, at + i + 1); }
            }
            public void Rope(double[] a, double[] b) => Spar(a, b, .006, .006, ROPE, 3, false);

            public void Box(double x, double y, double z, double hx, double hy, double hz, double[] c, double turn = 0)
            {
                int start = Pos.Count / 3; double[] h = { hx, hy, hz }; double s = Math.Sin(turn), k = Math.Cos(turn);
                for (int f = 0; f < 6; f++) { int n = f / 2, u = (n + 1) % 3, v = (n + 2) % 3; double w = f % 2 == 0 ? 1 : -1; var at = new int[4]; for (int i = 0; i < 4; i++) { var p = new double[3]; var l = new double[3]; p[n] = h[n] * w; p[u] = h[u] * (i == 0 || i == 3 ? -1 : 1); p[v] = h[v] * (i < 2 ? -1 : 1); l[n] = w; l[u] = .18 * Math.Sign(p[u]); l[v] = .18 * Math.Sign(p[v]); at[i] = Put(x + p[0] * k + p[2] * s, y + p[1], z - p[0] * s + p[2] * k, l[0] * k + l[2] * s, l[1], -l[0] * s + l[2] * k, c); } Four(at[0], at[1], at[2], at[3]); }
                if (turn == 0) Core.Planks.Box(Own, start, new[] { x, y, z }, h, c);
            }
            public void Ball(double x, double y, double z, double hx, double hy, double hz, double[] c) => Features.Ball(new[] { x, y, z }, new[] { 0, hy, 0 }, new[] { hx, 0, 0 }, new[] { 0, 0, hz }, 1, 1, 1, (p, n) => Put(p[0], p[1], p[2], n[0], n[1], n[2], c), Tri, 9, 6);

            // the hull: t from stern to bow
            public double Z(double t) => Stern + (Bow - Stern) * t;
            public double W(double t) => Wide * (t < .38 ? .76 + .24 * Math.Sin(Math.PI / 2 * t / .38) : Math.Pow(1 - Math.Pow((t - .38) / .62, 2.3), .85)) + .008;
            public double Sheer(double t) => Side + (t > .4 ? Rise * Math.Pow((t - .4) / .6, 2) : Rise * .55 * Math.Pow((.4 - t) / .4, 2));
            public double Keel(double t) => -.13 + (Sheer(1) * .55 + .13) * Math.Pow(Math.Max(0, (t - .55) / .45), 2.2);
            public double[] Skin(double t, double s, double side) { double rake = .10 * s * Math.Pow(t, 6); return new[] { side * W(t) * Math.Pow(1 - Math.Pow(1 - s, 2.4), .7), Keel(t) + (Sheer(t) - Keel(t)) * Math.Pow(s, 1.3), Z(t) + rake }; }
            public double Floor(double t) => Sheer(t) - .075;
        }

        // the planks of the hull, the rail, the deck and the stern. band: the colour of the second plank from above
        static void Hull(Yard y, double[] band)
        {
            const int PLANKS = 7, LONG = 14;
            for (int side = -1; side <= 1; side += 2)
            {
                double w = side; for (int k = 0; k < PLANKS; k++) { double from = k / (double)PLANKS, to = (k + 1) / (double)PLANKS; var c = k == PLANKS - 2 ? band : k == PLANKS - 1 ? RAIL : WOOD; double tone = new[] { .85, 1.05, .92, 1.12, .96, 1, 1 }[k]; y.Sheet(LONG, 1, (u, v) => y.Skin(u, from + (to - from) * v, w), c, new[] { w, -.2, .1 }, false, (u, v) => tone * (v < .5 ? .72 : 1.05)); }
                // the inside above the deck, the rail
                y.Sheet(LONG, 1, (u, v) => new[] { w * Math.Max(.002, y.W(u) - .022), y.Floor(u) - .01 + (y.Sheer(u) - y.Floor(u) + .01) * v, y.Skin(u, 1, w)[2] - .02 * u }, WOOD, new[] { -w, 0, 0 }, false, (u, v) => .7 + .3 * v);
                double[] Rail(double u, double i) { var p = y.Skin(u, 1, w); double a = Math.PI * 2 * i, r = Math.Max(0, p[0] * w - .008); return new[] { w * (r + .021 * Math.Cos(a)), p[1] + .012 + .016 * Math.Sin(a), p[2] }; } int n = y.Pos.Count / 3;
                for (int i = 0; i <= LONG; i++) for (int k = 0; k < 6; k++) { double u = i / (double)LONG, a = Math.PI * 2 * k / 6; var p = Rail(u, k / 6.0); y.Put(p[0], p[1], p[2], w * Math.Cos(a), Math.Sin(a), 0, RAIL, 1.15); } for (int i = 0; i < LONG; i++) for (int k = 0; k < 6; k++) y.Four(n + i * 6 + k, n + (i + 1) * 6 + k, n + (i + 1) * 6 + (k + 1) % 6, n + i * 6 + (k + 1) % 6);
            }
            // step U1207: the stern of the same planks as the sides, the painted one goes round it; a gilded moulding above
            for (int k = 0; k < PLANKS; k++) { double from = k / (double)PLANKS, to = (k + 1) / (double)PLANKS, tone = new[] { .92, .84, 1.06, .90, 1.10, 1, 1 }[k]; y.Sheet(4, 1, (u, v) => { var p = y.Skin(0, from + (to - from) * v, 1); return new[] { p[0] * (u * 2 - 1), p[1], p[2] }; }, k == PLANKS - 2 ? band : k == PLANKS - 1 ? RAIL : WOOD, new double[] { 0, 0, -1 }, false, (u, v) => tone * (v < .5 ? .72 : 1.05)); }
            y.Spar(new[] { -y.W(0) + .004, y.Sheer(0) - .030, y.Stern - .006 }, new[] { y.W(0) - .004, y.Sheer(0) - .030, y.Stern - .006 }, .0085, .0085, GOLD, 6);
            const int BOARDS = 8; for (int k = 0; k < BOARDS; k++) { double from = -1 + 2.0 * k / BOARDS, to = -1 + 2.0 * (k + 1) / BOARDS, tone = .9 + .16 * ((k * 5) % 3) / 2; y.Sheet(LONG, 1, (u, v) => new[] { (y.W(u) - .015) * (from + (to - from) * v), y.Floor(u), y.Skin(u, 1, 1)[2] - .02 * u }, DECK, new double[] { 0, 1, 0 }, false, (u, v) => tone * (v < .5 ? .86 : 1.04)); }
            y.Spar(new[] { 0, y.Keel(0) + .02, y.Stern - .015 }, new[] { 0, y.Sheer(0) - .02, y.Stern - .015 }, .016, .016, DARK, 5); y.Box(0, .0, y.Stern - .045, .010, .10, .03, DARK); y.Ball(0, y.Sheer(1) + .02, y.Z(1) + .10, .022, .03, .03, GOLD);
        }

        // the lines of both ships
        static Yard Lines(bool trade) => trade ? new Yard { Stern = -.64, Bow = 1.0, Wide = .265, Side = .225, Rise = .11 } : new Yard { Stern = -.80, Bow = 1.24, Wide = .32, Side = .315, Rise = .15 };
        const double FRONT = -.29, HIGH = .19, FRONT_V = -.40, HIGH_V = .24;      // of the cabins: where they end, how high
        // step U882: the middle of the cabin's roof, where the helmsman stands, and the deck before the mast
        public static double[] Roof(string type) { bool trade = type == "trade"; var y = Lines(trade); return new[] { 0, y.Floor(.1) - .02 + (trade ? HIGH : HIGH_V) + .026, (y.Stern + .02 + (trade ? FRONT : FRONT_V)) / 2 }; }
        public static double Deck(string type) => Lines(type == "trade").Floor(.4);
        // step U1207: the panes of a cabin that reaches from from to z: the middle of each, the way it looks (x, z), half its width and height; the two on the left, on the right and those over the water
        static IEnumerable<double[]> Glazed(double from, double z, double w, double foot, double h)
        {
            double mid = (from + z) / 2, half = (z - from) / 2; for (int s = -1; s <= 1; s += 2) { for (int k = -1; k <= 1; k += 2) yield return new[] { s * (w + .010), foot + h * .62, mid + k * half * .45, s, 0, half * .16, h * .14 }; yield return new[] { s * w * .45, foot + h * .62, from - .010, 0, -1, w * .17, h * .14 }; }
        }
        static void Room(string type, out Yard y, out double from, out double z, out double w, out double foot, out double h) { bool trade = type == "trade"; y = Lines(trade); from = y.Stern + .02; z = trade ? FRONT : FRONT_V; w = y.W(.05) - .035; foot = y.Floor(.1) - .02; h = trade ? HIGH : HIGH_V; }
        public static IEnumerable<double[]> Panes(string type) { Room(type, out _, out double from, out double z, out double w, out double foot, out double h); return Glazed(from, z, w, foot, h); }
        public static double[] Window(string type) { Room(type, out _, out double from, out double z, out double w, out double foot, out double h); return new[] { w + .03, foot + h * .62, (from + z) / 2 }; }      // between the two windows of the right side, a little before them
        public static double[] Stern(string type) { Room(type, out _, out double from, out _, out _, out double foot, out double h); return new[] { 0, foot + h + .095, from + .005 }; }      // where the lantern stands
        const int STRAKES = 5; static double[] Toned(double[] c, double by) => new[] { Math.Min(1, c[0] * by), Math.Min(1, c[1] * by), Math.Min(1, c[2] * by) };
        // the cabin at the stern, h high, its front at z
        static void Cabin(Yard y, double z, double h, double[] roof)
        {
            double from = y.Stern + .02, mid = (from + z) / 2, half = (z - from) / 2, w = y.W(.05) - .035, foot = y.Floor(.1) - .02; for (int k = 0; k < STRAKES; k++) y.Box(0, foot + h * (k + .5) / STRAKES, mid, w - (k % 2) * .0025, h / 2 / STRAKES, half - (k % 2) * .0025, Toned(RAIL, new[] { .92, 1.10, .98, 1.14, 1.02 }[k])); y.Box(0, foot + h + .012, mid, w + .022, .014, half + .022, roof); y.Box(0, foot + h * .42, z + .004, .042, h * .42, .006, DARK); y.Ball(.026, foot + h * .4, z + .012, .006, .006, .006, GOLD);
            for (int s = -1; s <= 1; s += 2) { for (int k = -1; k <= 1; k += 2) { double at = mid + k * half * .45; y.Box(s * (w + .002), foot + h * .62, at, .005, h * .19, half * .22, DARK); } y.Box(s * w * .45, foot + h * .62, from - .002, w * .22, h * .19, .005, DARK); }
            // step U1207: the panes, each a sheet of glass with a cross of bars before it (lit in the evening: Core/ShipLamps)
            foreach (var p in Glazed(from, z, w, foot, h)) { bool side = p[3] != 0; double b = .0032, d = .0022; y.Box(p[0] - p[3] * .003, p[1], p[2] - p[4] * .003, side ? .003 : p[5], p[6], side ? p[5] : .003, PANE); y.Box(p[0] + p[3] * d * .6, p[1], p[2] + p[4] * d * .6, side ? d : p[5], b, side ? p[5] : d, DARK); y.Box(p[0] + p[3] * d * .6, p[1], p[2] + p[4] * d * .6, side ? d : b, p[6], side ? b : d, DARK); }
            y.Spar(new[] { 0, foot + h, from + .02 }, new[] { 0, foot + h + .10, from + .005 }, .007, .006, IRON, 5);
        }

        // a square sail between two spars, filled toward the bow. colour: of each of its cloths, from left to right and from above down
        static void Square(Yard y, double z, double top, double high, double half, double wind, int cloths, Func<int, int, double[]> colour)
        {
            const int ROWS = 4; double Fill(double u, double v) => wind * Math.Sin(Math.PI * (.12 + .80 * v)) * (1 - .8 * u * u);
            for (int k = 0; k < cloths; k++) for (int r = 0; r < ROWS; r++) { int cloth = k, row = r; y.Sheet(2, 2, (a, b) => { double u = -1 + 2 * (cloth + a) / cloths, v = (row + b) / ROWS; return new[] { u * half * (.88 + .12 * v), top - high * v + .10 * high * v * v * (1 - u * u), z + .012 + Fill(u, v) }; }, colour(k, r), new double[] { 0, 0, 1 }, true, (a, b) => cloths > 5 || a > .02 ? 1 : .93); }
            for (int s = -1; s <= 1; s += 2) { y.Spar(new[] { 0, top + .008, z + .012 }, new[] { s * (half * .88 + .04), top + .008, z + .012 }, .017, .010, DARK, 6); y.Rope(new[] { s * half, top - high, z + .012 + Fill(1, 1) }, new[] { s * (y.W(.4) - .01), y.Sheer(.4) + .02, z - .22 }); y.Rope(new[] { s * half * .8, top + .01, z + .012 }, new[] { 0, top + .13, z }); }
        }

        static void Flag(Yard y, double top, double z, double[] c) => y.Sheet(7, 2, (u, v) => new[] { .022 * Math.Sin(u * 6.5) * u, top - .13 * v * (1 - .25 * u) - .02 * u + .008 * Math.Sin(u * 6), z - .015 - .27 * u }, c, new double[] { 1, 0, 0 }, true);
        // a sail with three corners: a above, b in front, c behind
        static void Jib(Yard y, double[] a, double[] b, double[] c) => y.Sheet(5, 6, (u, v) => { double q = .07 * Math.Sin(Math.PI * u) * Math.Sin(Math.PI * Math.Min(1, v * .9)); return new[] { q + a[0] * (1 - v) + v * (b[0] * (1 - u) + c[0] * u), a[1] * (1 - v) + v * (b[1] * (1 - u) + c[1] * u), a[2] * (1 - v) + v * (b[2] * (1 - u) + c[2] * u) }; }, SAIL, new double[] { 1, 0, 0 }, true, (u, v) => .92 + .1 * v);
        static void Mast(Yard y, double z, double foot, double top, double r) { y.Spar(new[] { 0, foot, z }, new[] { 0, top, z }, r, r * .55, DARK, 8); y.Spar(new[] { 0, foot, z }, new[] { 0, foot + .05, z }, r * 1.5, r * 1.3, RAIL, 8); }
        static void Stays(Yard y, double z, double top, double t) { for (int s = -1; s <= 1; s += 2) for (int k = -1; k <= 1; k += 2) y.Rope(new[] { 0, top, z }, new[] { s * (y.W(t) - .005), y.Sheer(t) + .015, z + k * .09 - .03 }); }

        // type: "ship" the voyages', "trade" the merchant's
        public static bool Shape(string type, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            bool trade = type == "trade"; if (!trade && type != "ship") return false; var y = Lines(trade); y.Pos = pos; y.Nor = nor; y.Col = col; y.Tri = tri;
            if (trade)
            {
                Hull(y, RED); Cabin(y, FRONT, HIGH, RED); double deck = y.Floor(.4); Mast(y, .12, deck, 1.36, .028); Square(y, .12, 1.24, .62, .33, .11, 6, (k, r) => k % 2 == 0 ? RED : SAIL); Stays(y, .12, 1.27, .46); foreach (int b in new[] { -1, 1 }) y.Rope(new[] { 0, 1.30, .12 }, new[] { .19 * b, Roof("trade")[1] + .08, -.60 });      // on both sides of the helmsman
                y.Spar(new[] { 0, y.Sheer(1) - .02, .92 }, new[] { 0, y.Sheer(1) + .13, 1.30 }, .018, .010, DARK, 6); Jib(y, new[] { 0, 1.10, .16 }, new[] { 0, y.Sheer(1) + .12, 1.27 }, new[] { 0, y.Sheer(.6) + .09, .42 }); Flag(y, 1.35, .12, RED);
                Barrel(y, -.165, deck, -.10); Barrel(y, -.105, deck, -.185); Barrel(y, -.195, deck, -.21);      // the other goods, the merchant and the helmsman: Core/ShipCompany
            }
            else
            {
                Hull(y, BLUE); Cabin(y, FRONT_V, HIGH_V, BLUE); double deck = y.Floor(.4); Mast(y, .02, deck, 1.84, .032); Mast(y, .60, y.Floor(.68), 1.34, .025);
                double[] Cloth(int k, int r) => r == 1 ? BLUE : SAIL; Square(y, .02, 1.50, .74, .43, .14, 5, Cloth); Square(y, .60, 1.18, .50, .28, .10, 4, (k, r) => SAIL); Stays(y, .02, 1.56, .4); Stays(y, .60, 1.22, .68); y.Rope(new[] { 0, 1.76, .02 }, new[] { 0, 1.32, .60 }); foreach (int b in new[] { -1, 1 }) y.Rope(new[] { 0, 1.70, .02 }, new[] { .23 * b, Roof("ship")[1] + .08, -.77 });
                y.Spar(new[] { 0, 1.60, .02 }, new[] { 0, 1.68, .02 }, .055, .075, RAIL, 9, false); y.Spar(new[] { 0, 1.585, .02 }, new[] { 0, 1.605, .02 }, .062, .062, DARK, 9); y.Spar(new[] { 0, y.Sheer(1) - .03, 1.12 }, new[] { 0, y.Sheer(1) + .20, 1.68 }, .022, .011, DARK, 6); Jib(y, new[] { 0, 1.20, .64 }, new[] { 0, y.Sheer(1) + .19, 1.64 }, new[] { 0, y.Sheer(.8) + .08, .90 }); Flag(y, 1.83, .02, BLUE);
                Barrel(y, -.17, deck, -.24); Barrel(y, .18, deck, -.26); y.Box(.16, deck + .05, .28, .07, .05, .05, RAIL, .1); y.Box(-.02, deck + .012, .32, .09, .014, .07, DARK);
            }
            return true;
        }

        static void Barrel(Yard y, double x, double foot, double z)
        {
            double[] at = { 0, .03, .065, .10, .13 }, r = { .040, .048, .051, .048, .040 }; for (int k = 0; k < 4; k++) y.Spar(new[] { x, foot + at[k], z }, new[] { x, foot + at[k + 1], z }, r[k], r[k + 1], k % 2 == 0 ? RAIL : WOOD, 9, k == 3); foreach (int k in new[] { 1, 3 }) y.Spar(new[] { x, foot + at[k] - .006, z }, new[] { x, foot + at[k] + .006, z }, r[k] + .004, r[k] + .004, IRON, 9, false);
        }
    }
}
