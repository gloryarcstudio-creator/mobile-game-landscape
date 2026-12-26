// Step U914: a building that is being built. The page draws the finished house pressed flat, which rises like dough in a wooden cage; a site is looked at for hours, so from ArtRevision 455 it is built as
// houses are: a plot with stakes, a string and what the builders have brought; the floor; posts and beams; rafters where the roof will lie; then the model itself, course by course from the ground, inside a
// scaffold that climbs with it. All of it is worked out from the finished model, whatever that is: where its walls stand, how its roof lies, what of it comes in one piece (a window, a lantern, a flower pot)
// and what is laid in courses. A house that is made larger stands as it was behind the scaffold and is taken over by the new one later.
// Places are the page's (z not mirrored), round the model's origin; colours 0xRRGGBB, one to a triangle.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Worksite
    {
        // ---- the course of the work
        public const double PLOT = .04, FLOOR = .12, POSTS = .20, RAFTERS = .28, CLOSED = .97, OLD = .30, COURSE = .05;
        const int PARTS = 12;      // a post or a rafter goes up in so many steps
        public struct Stage
        {
            public bool Old;             // the smaller house still stands
            public int Course;           // so many courses of the model are laid; all of them: Whole
            public bool Whole;
            public int Posts, Roof;      // of PARTS
            public int Decks;            // floors of the scaffold
            public int Heap;             // 0..4, how much of the boards and stones still lies there
            public bool Pegs;            // stakes and string
            public int Key => (Old ? 1 : 0) | (Whole ? 2 : 0) | (Pegs ? 4 : 0) | Heap << 3 | Decks << 6 | Posts << 10 | Roof << 14 | Course << 18;
        }

        public Stage At(double p, bool larger)
        {
            p = Math.Max(0, Math.Min(1, p)); var s = new Stage { Heap = p >= .9 ? 0 : 4 - (int)(p / .9 * 4) }; double y;
            if (larger && p < OLD) { s.Old = true; s.Decks = (int)Math.Ceiling(Floors * p / OLD); return s; }
            if (larger) { double from = High * .45; y = from + (High - from) * (p - OLD) / (CLOSED - OLD); s.Posts = s.Roof = Walled ? PARTS : 0; }
            else
            {
                double floor = Walled ? Floor + .02 : 0, begin = Walled ? RAFTERS : PLOT; s.Pegs = p < POSTS;
                y = p < PLOT ? 0 : p < begin ? floor * Math.Min(1, (p - PLOT) / (FLOOR - PLOT)) : floor + (High - floor) * (p - begin) / (CLOSED - begin);
                if (Walled) { s.Posts = Share(p, FLOOR, POSTS); s.Roof = Share(p, POSTS, RAFTERS); }
            }
            s.Whole = p >= CLOSED; s.Course = s.Whole ? 0 : (int)Math.Floor(y / COURSE + 1e-9); if (s.Whole) s.Posts = s.Roof = 0;
            s.Decks = larger ? Floors : p < POSTS ? 0 : Math.Max(0, Math.Min(Floors, 1 + (int)Math.Floor((y - .42) / STOREY))); return s;
        }
        static int Share(double p, double a, double b) => p <= a ? 0 : p >= b ? PARTS : (int)Math.Ceiling((p - a) / (b - a) * PARTS);

        // an awning on posts, a field, a landing: nobody climbs there, so there is no scaffold
        static readonly string[] OPEN = { "farm", "market", "quarry", "oldq", "pier", "pavil", "apiary", "songcourt", "feastgrove", "ringyard", "dyefair" };

        // how high the site is, for the sign over it
        public double Top(in Stage s) => s.Whole || s.Old || s.Roof > 0 ? High : Math.Max(Math.Max(s.Course * COURSE, Eaves * s.Posts / PARTS), Math.Max(.45, s.Decks * STOREY + .3));

        // ---- the finished model
        readonly float[] laid, soup; readonly double cos = 1, sin; readonly int[] piece; readonly List<Piece> pieces = new List<Piece>();
        sealed class Piece { public double X0 = 1e9, X1 = -1e9, Y0 = 1e9, Y1 = -1e9, Z0 = 1e9, Z1 = -1e9; public bool Entire; }
        public double X0 { get; private set; } = 1e9; public double X1 { get; private set; } = -1e9; public double Z0 { get; private set; } = 1e9; public double Z1 { get; private set; } = -1e9; public double High { get; private set; }
        public bool Walled { get; private set; } public double Floor { get; private set; }      // four walls square to each other; the floor inside them
        public double Wx0 { get; private set; } public double Wx1 { get; private set; } public double Wz0 { get; private set; } public double Wz1 { get; private set; } public double Eaves { get; private set; }
        public int Floors { get; private set; } double bx0, bx1, bz0, bz1;      // of the scaffold, and what it goes round
        public const double STOREY = .58; const double CELL = .05, UNDER = .08; float[] top; int nx, nz;

        // soup: nine numbers a triangle. The page turned some of its houses a little to one side: what is worked out here is as if the walls ran along x and z, and Make turns it back
        public Worksite(float[] soup, string type = null)
        {
            int n = soup.Length / 9; laid = soup; double aim = Aim(soup); if (Math.Abs(aim) > .004) { cos = Math.Cos(aim); sin = Math.Sin(aim); soup = (float[])soup.Clone(); for (int k = 0; k < soup.Length; k += 3) { double x = soup[k], z = soup[k + 2]; soup[k] = (float)(x * cos + z * sin); soup[k + 2] = (float)(z * cos - x * sin); } } this.soup = soup; piece = new int[n]; for (int k = 0; k < soup.Length; k += 3) { X0 = Math.Min(X0, soup[k]); X1 = Math.Max(X1, soup[k]); High = Math.Max(High, soup[k + 1]); Z0 = Math.Min(Z0, soup[k + 2]); Z1 = Math.Max(Z1, soup[k + 2]); }
            if (n == 0) { X0 = Z0 = -.5; X1 = Z1 = .5; High = .1; } Pieces(n); Envelope(n); Walls(n); double lowest = Walled ? Lowest() : 0; if (lowest < High * .35) Walled = false; Eaves = Walled ? Math.Max(Floor + .2, lowest - UNDER - .02) : High * .5;      // at the corners of a round tower there is nothing
            double low = Walled ? Eaves - .10 : High * .4; bx0 = bz0 = 1e9; bx1 = bz1 = -1e9; for (int i = 0; i < nx; i++) for (int j = 0; j < nz; j++) if (top[i * nz + j] >= low) { double x = X0 + (i + .5) * CELL, z = Z0 + (j + .5) * CELL; bx0 = Math.Min(bx0, x); bx1 = Math.Max(bx1, x); bz0 = Math.Min(bz0, z); bz1 = Math.Max(bz1, z); }
            Floors = High < .95 || Array.IndexOf(OPEN, type) >= 0 ? 0 : Math.Max(1, Math.Min(7, (int)Math.Floor((High - .35) / STOREY)));
        }

        // how far the upright faces are turned from the axes, less than an eighth of a circle; 0: they look all ways, as those of a round tower do
        static double Aim(float[] p)
        {
            double re = 0, im = 0, all = 0; for (int e = 0; e + 8 < p.Length; e += 9)
            {
                double ax = p[e + 3] - p[e], ay = p[e + 4] - p[e + 1], az = p[e + 5] - p[e + 2], bx = p[e + 6] - p[e], by = p[e + 7] - p[e + 1], bz = p[e + 8] - p[e + 2], x = ay * bz - az * by, y = az * bx - ax * bz, z = ax * by - ay * bx, flat = Math.Sqrt(x * x + z * z); if (flat < 1e-9 || Math.Abs(y) > flat * .15) continue;
                double a = 4 * Math.Atan2(z, x); re += flat * Math.Cos(a); im += flat * Math.Sin(a); all += flat;
            }
            return all <= 0 || Math.Sqrt(re * re + im * im) < all * .35 ? 0 : Math.Atan2(im, re) / 4;
        }

        // what hangs together is one piece; a small one is set in place whole
        void Pieces(int n)
        {
            var known = new Dictionary<(int, int, int), int>(); var up = new List<int>(); int Root(int a) { while (up[a] != a) a = up[a] = up[up[a]]; return a; }
            var corner = new int[n]; for (int t = 0; t < n; t++)
            {
                int first = -1; for (int k = 0; k < 3; k++)
                {
                    int e = t * 9 + k * 3; var at = ((int)Math.Round(soup[e] * 500), (int)Math.Round(soup[e + 1] * 500), (int)Math.Round(soup[e + 2] * 500)); if (!known.TryGetValue(at, out int c)) { c = known[at] = up.Count; up.Add(c); }
                    if (first < 0) first = c; else { int a = Root(first), b = Root(c); if (a != b) up[b] = a; }
                }
                corner[t] = first;
            }
            var of = new Dictionary<int, int>(); for (int t = 0; t < n; t++)
            {
                int r = Root(corner[t]); if (!of.TryGetValue(r, out int c)) { c = of[r] = pieces.Count; pieces.Add(new Piece()); } piece[t] = c; var q = pieces[c];
                for (int e = t * 9; e < t * 9 + 9; e += 3) { q.X0 = Math.Min(q.X0, soup[e]); q.X1 = Math.Max(q.X1, soup[e]); q.Y0 = Math.Min(q.Y0, soup[e + 1]); q.Y1 = Math.Max(q.Y1, soup[e + 1]); q.Z0 = Math.Min(q.Z0, soup[e + 2]); q.Z1 = Math.Max(q.Z1, soup[e + 2]); }
            }
            foreach (var q in pieces) { double high = q.Y1 - q.Y0, wide = Math.Max(q.X1 - q.X0, q.Z1 - q.Z0); q.Entire = high <= .12 || high <= .45 && wide <= .6; }
        }

        // how high the model is over each place, without chimneys, flag poles and lamps: what is narrower than five cells is taken off
        void Envelope(int n)
        {
            nx = Math.Max(1, (int)Math.Ceiling((X1 - X0) / CELL)); nz = Math.Max(1, (int)Math.Ceiling((Z1 - Z0) / CELL)); top = new float[nx * nz];
            for (int t = 0; t < n; t++)
            {
                int e = t * 9; double ax = soup[e], ay = soup[e + 1], az = soup[e + 2], bx = soup[e + 3], by = soup[e + 4], bz = soup[e + 5], cx = soup[e + 6], cy = soup[e + 7], cz = soup[e + 8], d = (bz - cz) * (ax - cx) + (cx - bx) * (az - cz); if (Math.Abs(d) < 1e-9) continue;
                int i0 = In((Math.Min(ax, Math.Min(bx, cx)) - X0) / CELL - .5, nx), i1 = In((Math.Max(ax, Math.Max(bx, cx)) - X0) / CELL + .5, nx), j0 = In((Math.Min(az, Math.Min(bz, cz)) - Z0) / CELL - .5, nz), j1 = In((Math.Max(az, Math.Max(bz, cz)) - Z0) / CELL + .5, nz);
                for (int i = i0; i <= i1; i++) for (int j = j0; j <= j1; j++)
                    {
                        double x = X0 + (i + .5) * CELL, z = Z0 + (j + .5) * CELL, u = ((bz - cz) * (x - cx) + (cx - bx) * (z - cz)) / d, v = ((cz - az) * (x - cx) + (ax - cx) * (z - cz)) / d; if (u < -1e-6 || v < -1e-6 || u + v > 1 + 1e-6) continue;
                        float y = (float)(u * ay + v * by + (1 - u - v) * cy); if (y > top[i * nz + j]) top[i * nz + j] = y;
                    }
            }
            Spread(true); Spread(false);
        }
        static int In(double v, int n) => Math.Max(0, Math.Min(n - 1, (int)Math.Floor(v)));
        void Spread(bool least)
        {
            for (int way = 0; way < 2; way++)
            {
                var was = (float[])top.Clone(); for (int i = 0; i < nx; i++) for (int j = 0; j < nz; j++)
                    {
                        float y = was[i * nz + j]; for (int k = -2; k <= 2; k++) { int a = way == 0 ? i + k : i, b = way == 0 ? j : j + k; float q = a < 0 || b < 0 || a >= nx || b >= nz ? (least ? 0 : y) : was[a * nz + b]; y = least ? Math.Min(y, q) : Math.Max(y, q); } top[i * nz + j] = y;
                    }
            }
        }
        public double Over(double x, double z)
        {
            double u = Math.Max(0, Math.Min(nx - 1, (x - X0) / CELL - .5)), v = Math.Max(0, Math.Min(nz - 1, (z - Z0) / CELL - .5)); int i = (int)u, j = (int)v, a = Math.Min(nx - 1, i + 1), b = Math.Min(nz - 1, j + 1); u -= i; v -= j;
            return (top[i * nz + j] * (1 - u) + top[a * nz + j] * u) * (1 - v) + (top[i * nz + b] * (1 - u) + top[a * nz + b] * u) * v;
        }

        // the four walls: the planes to the left, right, back and front in which most of the model's upright faces lie. A round tower or an awning on posts has none
        void Walls(int n)
        {
            const double BIN = .04; var area = new double[4][]; for (int k = 0; k < 4; k++) area[k] = new double[(int)Math.Ceiling(((k < 2 ? X1 - X0 : Z1 - Z0) + .01) / BIN) + 1]; var flat = new SortedDictionary<int, double>();
            for (int t = 0; t < n; t++)
            {
                int e = t * 9; double ax = soup[e + 3] - soup[e], ay = soup[e + 4] - soup[e + 1], az = soup[e + 5] - soup[e + 2], bx = soup[e + 6] - soup[e], by = soup[e + 7] - soup[e + 1], bz = soup[e + 8] - soup[e + 2], x = ay * bz - az * by, y = az * bx - ax * bz, z = ax * by - ay * bx, l = Math.Sqrt(x * x + y * y + z * z); if (l < 1e-9) continue;
                double mid = (soup[e + 1] + soup[e + 4] + soup[e + 7]) / 3, s = l / 2; if (y / l > .98 && mid > .02 && mid < High * .4) { int f = (int)Math.Round(mid / .02); flat[f] = (flat.TryGetValue(f, out double was) ? was : 0) + s; }
                if (mid < High * .15 || mid > High * .75) continue; int k = x / l < -.985 ? 0 : x / l > .985 ? 1 : z / l < -.985 ? 2 : z / l > .985 ? 3 : -1; if (k < 0) continue; double at = k < 2 ? (soup[e] + soup[e + 3] + soup[e + 6]) / 3 - X0 : (soup[e + 2] + soup[e + 5] + soup[e + 8]) / 3 - Z0; area[k][(int)(at / BIN)] += s;
            }
            double most = 0; foreach (var f in flat) if (f.Value > most) { most = f.Value; Floor = f.Key * .02; }
            var found = new double[4]; Walled = High > .7; for (int k = 0; k < 4 && Walled; k++)
            {
                double best = 0; for (int b = 0; b < area[k].Length; b++) { double sum = area[k][b] + (b > 0 ? area[k][b - 1] * .5 : 0) + (b + 1 < area[k].Length ? area[k][b + 1] * .5 : 0); if (sum > best) { best = sum; found[k] = (b + .5) * BIN + (k < 2 ? X0 : Z0); } }
                if (best < .11 * High * (k < 2 ? Z1 - Z0 : X1 - X0)) Walled = false;
            }
            Wx0 = found[0]; Wx1 = found[1]; Wz0 = found[2]; Wz1 = found[3]; if (Wx1 - Wx0 < .5 || Wz1 - Wz0 < .5) Walled = false;
        }
        double Lowest() { double y = 1e9; foreach (double x in new[] { Wx0 + .06, Wx1 - .06 }) foreach (double z in new[] { Wz0 + .06, Wz1 - .06 }) y = Math.Min(y, Over(x, z)); return y; }

        // ---- the model as far as it is laid. Each corner lies between two of the soup's corners; Turned: the same faces from within, of what has been cut or can be looked into
        public struct Corner { public int A, B; public float T; }
        public void Laid(int course, List<Corner> to, List<V3> within = null)
        {
            double y = course * COURSE; var poly = new List<Corner>(4); for (int t = 0; t < piece.Length; t++)
            {
                var q = pieces[piece[t]]; if (q.Entire ? q.Y1 > y + 1e-4 : q.Y0 >= y) continue; int c = t * 3; poly.Clear();
                if (q.Entire || q.Y1 <= y) for (int k = 0; k < 3; k++) poly.Add(new Corner { A = c + k, B = c + k });
                else for (int k = 0; k < 3; k++)
                    {
                        int a = c + k, b = c + (k + 1) % 3; double ya = soup[a * 3 + 1], yb = soup[b * 3 + 1]; if (ya <= y) poly.Add(new Corner { A = a, B = a }); if (ya <= y != yb <= y) poly.Add(new Corner { A = a, B = b, T = (float)((y - ya) / (yb - ya)) });
                    }
                for (int k = 1; k + 1 < poly.Count; k++)
                {
                    to.Add(poly[0]); to.Add(poly[k]); to.Add(poly[k + 1]); if (within == null || q.Entire || Low(poly[0]) && Low(poly[k]) && Low(poly[k + 1])) continue;      // the underside lies on the ground
                    within.Add(Place(poly[0])); within.Add(Place(poly[k + 1])); within.Add(Place(poly[k]));
                }
            }
        }
        bool Low(Corner c) => soup[c.A * 3 + 1] < .03f && soup[c.B * 3 + 1] < .03f;
        V3 Place(Corner c) { int a = c.A * 3, b = c.B * 3; return new V3(laid[a] + (laid[b] - laid[a]) * c.T, laid[a + 1] + (laid[b + 1] - laid[a + 1]) * c.T, laid[a + 2] + (laid[b + 2] - laid[a + 2]) * c.T); }

        // ---- what the builders have put up round it and in it
        public sealed class Gear { public readonly List<V3> Pos = new List<V3>(); public readonly List<int> Col = new List<int>(); }
        static readonly int[] FRESH = { 0xd9ad70, 0xcfa064, 0xe0b87c, 0xd4a768 }, GREY = { 0xb08a5c, 0xa47e52, 0xba9566, 0xad8557 }, STONES = { 0xb9b4a8, 0xa9a498, 0xc6c1b5 };
        const int WITHIN = 0xc89c62, STRING = 0xf3e6c8, STAKE = 0xc84a34;

        // ground: how high the ground lies at a place round the model, against its own
        public Gear Make(in Stage s, Func<double, double, double> ground = null)
        {
            var g = new Gear(); if (s.Pegs) Pegs(g); if (!s.Old && !s.Whole) { if (s.Posts > 0) Timber(g, s.Posts / (double)PARTS, s.Roof / (double)PARTS); if (s.Heap > 0) Heap(g, s); }
            if (s.Decks > 0) Scaffold(g, s.Decks, (x, z) => ground == null ? 0 : Math.Max(-1.8, ground(x * cos - z * sin, z * cos + x * sin))); if (sin != 0) for (int k = 0; k < g.Pos.Count; k++) { var p = g.Pos[k]; g.Pos[k] = new V3(p.X * cos - p.Z * sin, p.Y, p.Z * cos + p.X * sin); } return g;
        }
        public static int Inside => WITHIN;
        // where the boards lie, inside the walls or on the bare plot (Heap)
        public void Pile(out double x, out double z) { x = Walled ? (Wx0 + Wx1) / 2 : (X0 + X1) / 2; z = (Walled ? (Wz0 + Wz1) / 2 : (Z0 + Z1) / 2) - (Walled ? Wz1 - Wz0 : Z1 - Z0) * .16; }
        public double Turned => Math.Atan2(sin, cos);

        static void Quad(Gear g, V3 a, V3 b, V3 c, V3 d, int col) { g.Pos.Add(a); g.Pos.Add(b); g.Pos.Add(c); g.Pos.Add(a); g.Pos.Add(c); g.Pos.Add(d); g.Col.Add(col); g.Col.Add(col); }
        // a beam from a to b, so wide to the side and so high
        static void Beam(Gear g, V3 a, V3 b, double wide, double high, int col)
        {
            double x = b.X - a.X, y = b.Y - a.Y, z = b.Z - a.Z, l = Math.Sqrt(x * x + y * y + z * z); if (l < 1e-6) return; x /= l; y /= l; z /= l; double sx = -z, sz = x, q = Math.Sqrt(sx * sx + sz * sz); if (q < 1e-6) { sx = 1; sz = 0; } else { sx /= q; sz /= q; }
            var side = new V3(sx, 0, sz) * (wide / 2); var up = new V3(-sz * y, sz * x - sx * z, sx * y) * (high / 2); // side × along
            if (q < 1e-6) up = new V3(0, 0, 1) * (high / 2); else if (up.Y < 0) up = up * -1;
            V3 P(V3 o, int s, int u) => o + side * s + up * u; var n = new V3(side.Y * up.Z - side.Z * up.Y, side.Z * up.X - side.X * up.Z, side.X * up.Y - side.Y * up.X); if (n.X * x + n.Y * y + n.Z * z < 0) (a, b) = (b, a);      // side, up and along turn like x, y and z
            Quad(g, P(b, -1, -1), P(b, 1, -1), P(b, 1, 1), P(b, -1, 1), col); Quad(g, P(a, 1, -1), P(a, -1, -1), P(a, -1, 1), P(a, 1, 1), col);
            Quad(g, P(a, 1, -1), P(a, 1, 1), P(b, 1, 1), P(b, 1, -1), col); Quad(g, P(a, -1, 1), P(a, -1, -1), P(b, -1, -1), P(b, -1, 1), col);
            Quad(g, P(a, -1, 1), P(b, -1, 1), P(b, 1, 1), P(a, 1, 1), col); Quad(g, P(a, -1, -1), P(a, 1, -1), P(b, 1, -1), P(b, -1, -1), col);
        }
        static double Dice(int k) => Sculpt.Dice(k, k * .37 + 3); static int Of(int[] c, int k) => c[(int)(Dice(k) * c.Length) % c.Length];

        void Pegs(Gear g)
        {
            double a = X0 + .04, b = X1 - .04, c = Z0 + .04, d = Z1 - .04;
            var at = new[] { new V3(a, 0, c), new V3(b, 0, c), new V3(b, 0, d), new V3(a, 0, d) }; for (int k = 0; k < 4; k++)
            {
                var p = at[k]; var q = at[(k + 1) % 4]; Beam(g, p, p + new V3(0, .21, 0), .045, .045, Of(FRESH, k)); Beam(g, p + new V3(0, .21, 0), p + new V3(0, .25, 0), .05, .05, STAKE); Beam(g, p + new V3(0, .17, 0), q + new V3(0, .17, 0), .012, .012, STRING);
            }
        }

        void Timber(Gear g, double posts, double roof)
        {
            const double IN = .06, POST = .075; double a = Wx0 + IN, b = Wx1 - IN, c = Wz0 + IN, d = Wz1 - IN, foot = Floor, y = foot + (Eaves - foot) * posts; int col = 20;
            void Row(V3 p, V3 q, bool last) { double l = Math.Abs(q.X - p.X) + Math.Abs(q.Z - p.Z); int n = Math.Max(1, (int)Math.Round(l / .55)); for (int k = 0; k < n + (last ? 1 : 0); k++) { var o = p.Lerp(q, k / (double)n); Beam(g, new V3(o.X, foot, o.Z), new V3(o.X, y, o.Z), POST, POST, Of(FRESH, col++)); } }
            Row(new V3(a, 0, c), new V3(b, 0, c), false); Row(new V3(b, 0, c), new V3(b, 0, d), false); Row(new V3(b, 0, d), new V3(a, 0, d), false); Row(new V3(a, 0, d), new V3(a, 0, c), false); if (posts < 1) return;
            var at = new[] { new V3(a, Eaves, c), new V3(b, Eaves, c), new V3(b, Eaves, d), new V3(a, Eaves, d) }; for (int k = 0; k < 4; k++)
            {
                V3 p = at[k], q = at[(k + 1) % 4], u = (q - p) * (1 / Math.Max(.01, Math.Abs(q.X - p.X) + Math.Abs(q.Z - p.Z))); Beam(g, p - u * .04, q + u * .04, .07, .08, Of(FRESH, col++));
                double arm = Math.Min(.26, (Eaves - foot) * .4); Beam(g, p - new V3(0, arm, 0), p + u * arm, .04, .05, Of(FRESH, col++)); Beam(g, q - new V3(0, arm, 0), q - u * arm, .04, .05, Of(FRESH, col++));
            }
            if (roof <= 0) return; bool along = Ridge(a, b, c, d); double r0 = along ? a : c, r1 = along ? b : d, s0 = along ? c : a, s1 = along ? d : b; int many = Math.Max(2, (int)Math.Round((r1 - r0) / .27)), shown = (int)Math.Ceiling(roof * (many + 1)); V3? peak = null, first = null;
            for (int k = 0; k <= many && k < shown; k++)
            {
                double r = r0 + (r1 - r0) * k / many; int n = Math.Max(4, (int)Math.Ceiling((s1 - s0) / CELL)); var line = new List<V3>(); for (int q = 0; q <= n; q++) { double z = s0 + (s1 - s0) * q / n, h = Math.Max(Eaves, (along ? Over(r, z) : Over(z, r)) - UNDER); line.Add(along ? new V3(r, h, z) : new V3(z, h, r)); }
                line = Plain(line, .035); for (int q = 0; q + 1 < line.Count; q++) Beam(g, line[q], line[q + 1], .045, .055, Of(FRESH, 60 + k)); V3 high = line[0]; foreach (var p in line) if (p.Y > high.Y) high = p; if (first == null) first = high; peak = high;
            }
            if (peak is V3 to && first is V3 from && to.Y > Eaves + .12 && from.Y > Eaves + .12) Beam(g, from, to, .05, .07, FRESH[2]);
        }
        // the roof changes less from left to right than from front to back: its ridge runs from left to right
        bool Ridge(double a, double b, double c, double d)
        {
            double dx = 0, dz = 0; for (double x = a; x < b - .1; x += .1) for (double z = c; z < d - .1; z += .1) { dx += Math.Abs(Over(x + .1, z) - Over(x, z)); dz += Math.Abs(Over(x, z + .1) - Over(x, z)); } return dx <= dz;
        }
        // a bent line with fewer corners, nowhere further from the old one than that
        static List<V3> Plain(List<V3> line, double off)
        {
            var keep = new SortedSet<int> { 0, line.Count - 1 }; void Part(int a, int b)
            {
                double most = off; int at = -1; for (int k = a + 1; k < b; k++) { double t = (k - a) / (double)(b - a), y = Math.Abs(line[a].Y + (line[b].Y - line[a].Y) * t - line[k].Y); if (y > most) { most = y; at = k; } } if (at < 0) return; keep.Add(at); Part(a, at); Part(at, b);
            }
            Part(0, line.Count - 1); var to = new List<V3>(); foreach (int k in keep) to.Add(line[k]); return to;
        }

        // boards in a stack and hewn stones, on the floor of the house or on the bare plot
        void Heap(Gear g, in Stage s)
        {
            bool room = Walled; double x = room ? (Wx0 + Wx1) / 2 : (X0 + X1) / 2, z = room ? (Wz0 + Wz1) / 2 : (Z0 + Z1) / 2, w = room ? Wx1 - Wx0 : X1 - X0, d = room ? Wz1 - Wz0 : Z1 - Z0, y = room && s.Course * COURSE >= Floor ? Floor : .01; if (!room && s.Course * COURSE > .2) return;
            double l = Math.Min(.95, w * .62), z0 = z - d * .16; foreach (int e in new[] { -1, 1 }) Beam(g, new V3(x + e * l * .32, y + .015, z0 - .16), new V3(x + e * l * .32, y + .015, z0 + .16), .04, .03, GREY[0]);
            for (int r = 0; r < s.Heap; r++) for (int k = 0; k < 3; k++) { double o = (Dice(r * 7 + k + 200) - .5) * .07, q = z0 + (k - 1) * .105; Beam(g, new V3(x - l / 2 + o, y + .05 + r * .042, q), new V3(x + l / 2 + o, y + .05 + r * .042, q), .098, .034, Of(FRESH, r * 5 + k + 90)); }
            double z1 = z + d * .20; int many = s.Heap * 3; for (int k = 0; k < many; k++) { int row = k < 6 ? 0 : k < 10 ? 1 : 2, i = row == 0 ? k : row == 1 ? k - 6 : k - 10; double wide = row == 0 ? 3 : 2; double px = x - l * .22 + ((i % (int)wide) - (wide - 1) / 2) * .15, pz = z1 + (i / (int)wide - .5) * .115 * (row == 2 ? 0 : 1); Beam(g, new V3(px - .066, y + .045 + row * .085, pz), new V3(px + .066, y + .045 + row * .085, pz), .10, .08, Of(STONES, k + 130)); }
            double tx = x + l * .33; Tub(g, tx, y, z1, .085, .15, 0xa9743f, 0xe9e4d6);      // lime
        }
        static void Tub(Gear g, double x, double y, double z, double r, double high, int wood, int fill)
        {
            const int N = 10; V3 P(int k, double rad, double h) { double a = 2 * Math.PI * k / N; return new V3(x + Math.Cos(a) * rad, y + h, z - Math.Sin(a) * rad); }
            for (int k = 0; k < N; k++) { Quad(g, P(k, r * .86, 0), P(k + 1, r * .86, 0), P(k + 1, r, high), P(k, r, high), wood); Quad(g, P(k, r, high), P(k + 1, r, high), P(k + 1, r * .84, high), P(k, r * .84, high), GREY[2]); g.Pos.Add(new V3(x, y + high - .02, z)); g.Pos.Add(P(k, r * .86, high - .02)); g.Pos.Add(P(k + 1, r * .86, high - .02)); g.Col.Add(fill); }
        }

        // the scaffold as those who climb it know it (Core/Builders): from the walls to its middle line; its inner edges; the hill stands where the side 0 (back), 1 (left) or 2 (right) would be; the ladders are on
        // the right, 1, or on the left, -1, where the hill is on the right; how far to the front the ladder of a floor stands
        public const double AWAY = .06, WIDE = .15, LEAN = .16; public double Left => bx0 - AWAY; public double Right => bx1 + AWAY; public double Back => bz0 - AWAY; public double Front => bz1 + AWAY;
        public bool Hill(int side, Func<double, double, double> ground)
        {
            double sum = 0; for (int k = 0; k < 5; k++) { double t = k / 4.0; sum += side == 0 ? ground(Left + (Right - Left) * t, Back - WIDE) : ground(side == 1 ? Left - WIDE : Right + WIDE, Back + (Front - Back) * t); } return sum / 5 > STOREY * .6;
        }
        public bool Ladders(Func<double, double, double> ground, out int turn)
        {
            double z = (Back + Front) / 2, right = Hill(2, ground) ? 9 : Math.Abs(ground(Right + WIDE + .05, z)), left = Hill(1, ground) ? 9 : Math.Abs(ground(Left - WIDE - .05, z)); turn = right > .2 && left < .2 || right == 9 ? -1 : 1; return Math.Min(right, left) < 9;
        }
        public double Rung(int floor) => Back + (Front - Back) * (floor % 2 == 0 ? .68 : .32);

        void Scaffold(Gear g, int decks, Func<double, double, double> ground)
        {
            const double POLE = .032; double a = Left, b = Right, c = Back, d = Front, high = decks * STOREY + .30; int col = 300;
            // at the back, on the left and on the right (the front with its door stays open): an inner and an outer row of poles, boards between them
            for (int side = 0; side < 3; side++)
            {
                bool x = side == 0; double o = side == 0 ? c : side == 1 ? a : b, way = side == 2 ? 1 : -1, from = x ? a - WIDE : c, to = x ? b + WIDE : d; int bays = Math.Max(1, (int)Math.Round((to - from) / .8));
                V3 P(double s, double y, double off) => x ? new V3(s, y, o + way * off) : new V3(o + way * off, y, s);
                if (Hill(side, ground)) continue;      // they work from its edge
                for (int k = 0; k <= bays; k++) { if (!x && k == 0) continue; double s = from + (to - from) * k / bays; foreach (double off in new[] { 0, WIDE }) Beam(g, P(s, Math.Min(0, ground(P(s, 0, off).X, P(s, 0, off).Z)) - .03, off), P(s, high + (Dice(col) - .5) * .08, off), POLE, POLE, Of(GREY, col++)); }
                for (int f = 1; f <= decks; f++)
                {
                    double y = f * STOREY; foreach (double off in new[] { 0, WIDE }) Beam(g, P(from - .03, y - .03, off), P(to + .03, y - .03, off), .026, .03, Of(GREY, col++));
                    for (int n = 0; n < 2; n++) { double off = WIDE * (.27 + .46 * n), slip = (Dice(col) - .5) * .06; Beam(g, P(from - .02 + slip, y, off), P(to + .02 + slip, y, off), WIDE * .43, .022, Of(FRESH, col++)); }
                    Beam(g, P(from - .03, y + .21, WIDE), P(to + .03, y + .21, WIDE), .022, .026, Of(GREY, col++));
                }
                for (int f = 0; f < decks; f++) { int k = (f + side) % bays; double s0 = from + (to - from) * k / bays, s1 = from + (to - from) * (k + 1) / bays; Beam(g, P(s0, f * STOREY + .05, WIDE + .02), P(s1, (f + 1) * STOREY - .06, WIDE + .02), .022, .026, Of(GREY, col++)); }
            }
            if (!Ladders(ground, out int turn)) return; double at = turn > 0 ? b + WIDE + .05 : a - WIDE - .05;      // one over the other
            for (int f = 0; f < decks; f++)
            {
                double x = at, z = Rung(f), y0 = f * STOREY, y1 = y0 + STOREY + .16, lean = f == 0 ? LEAN * turn : 0; if (f > 0) x -= .12 * turn; else y0 = Math.Min(0, ground(x + lean, z));
                foreach (int e in new[] { -1, 1 }) Beam(g, new V3(x + lean, y0, z + e * .075), new V3(x, y1, z + e * .075), .024, .026, FRESH[1]); for (int k = 1; k < 7; k++) { double t = k / 7.0; Beam(g, new V3(x + lean * (1 - t), y0 + (y1 - y0) * t, z - .085), new V3(x + lean * (1 - t), y0 + (y1 - y0) * t, z + .085), .018, .018, FRESH[0]); }
            }
        }
    }
}
