// Step U1105: the reef of the cove (Core/CoralReef). There single corals lay all over the sand like toys: three to a cell, each by itself. A reef grows in heads: a lump of old limestone, overgrown with purple crust, and on it
// thickets of staghorn, tables, brain corals, sea fans and tube sponges; round its foot sea grass and a few young corals, and bare sand between one head and the next.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public static class Reefbeds
    {
        public const int KINDS = 4, MOST = 18, YOUNG = 5;                   // models of a head (own_reef_0…), heads in the cove, young corals round each
        public const double WIDE = .52, HIGH = .54, FREE = .12, APART = 1.30, DIM = 2.3, DEEPEST = 3.4;   // how far a head of size 1 reaches to the side and up; the water that stays over it; from head to head; deeper than this one hardly sees them, and here not at all
        const double LEAN = .72;
        public static string Name(int kind) => "own_reef_" + kind;
        public struct Head { public double X, Z, Y, Turn, Size, Nx, Nz; public int Kind; }     // x and z on the page's grid, y the floor there; how far it leans out from the slope: up is (Nx, 1, Nz)

        // where heads grow: in the lagoon where it is deep enough and not so deep that nobody sees them, each in the middle of a cell. The floor of the cove falls steeply, so a head leans out with the slope and has a long foot
        public static List<Head> Lay(LandShape land, IReadOnlyList<int> cells)
        {
            var spots = new List<(double rank, Head head)>(); foreach (int c in cells)
            {
                int i = c % land.W, j = c / land.W; double x = i + .44 + .12 * TerraMath.Hash(i * 3.3, j + .7), z = j + .44 + .12 * TerraMath.Hash(i + .4, j * 2.1), y = land.SampleY(x, z), most = y; for (int k = 0; k < 8; k++) most = Math.Max(most, land.SampleY(x + .5 * Math.Cos(k * Math.PI / 4), z + .5 * Math.Sin(k * Math.PI / 4)));
                double depth = LandShape.WATER - y, size = Math.Min(.84 + .26 * TerraMath.Hash(i * 5.1, j * 3.7), (depth - FREE) / HIGH); if (size < .66 || depth > DEEPEST || most > LandShape.WATER - .12) continue;
                spots.Add((TerraMath.Hash(i * 1.7 + 3, j * 2.9 + 1) + (depth < DIM ? 1 : 0), new Head { X = x, Z = z, Y = y, Size = size, Turn = 6.283 * TerraMath.Hash(i * 2.2, j * 1.3), Nx = LEAN * (land.SampleY(x - .45, z) - land.SampleY(x + .45, z)) / .9, Nz = LEAN * (land.SampleY(x, z - .45) - land.SampleY(x, z + .45)) / .9 }));
            }
            var heads = new List<Head>(); foreach (var (_, spot) in spots.OrderByDescending(q => q.rank).ThenBy(q => q.head.X).ThenBy(q => q.head.Z))
            {
                if (heads.Count == MOST) break; if (heads.Exists(o => TerraMath.JsHypot(o.X - spot.X, o.Z - spot.Z) < APART)) continue; var h = spot; h.Kind = heads.Count % KINDS; heads.Add(h);
            }
            return heads;
        }

        // the way out of a place, as near as may be to the wanted one, on which no head stands and the water stays deep enough
        public static double Clear(LandShape land, List<Head> heads, double x, double z, double reach, double wanted)
        {
            double best = wanted, most = double.MinValue; for (int k = 0; k < 16; k++)
            {
                double way = wanted + (k + 1) / 2 * (k % 2 == 0 ? -.35 : .35), room = 0; for (int s = 1; s <= 4; s++) { double px = x + Math.Cos(way) * reach * s / 4, pz = z + Math.Sin(way) * reach * s / 4; room += Math.Min(0, LandShape.WATER - .32 - land.SampleY(px, pz)) * 4; foreach (var h in heads) room += Math.Min(0, TerraMath.JsHypot(h.X + .22 * h.Size * h.Nx - px, h.Z + .22 * h.Size * h.Nz - pz) - WIDE * h.Size - .12); }
                if (room > -1e-9) return way; if (room > most + 1e-9) { most = room; best = way; }
            }
            return best;
        }

        // how high a head stands over the floor at a place: what swims there goes over it
        public static double Over(List<Head> heads, double x, double z)
        {
            double most = 0; foreach (var h in heads) { double d = TerraMath.JsHypot(h.X + h.Nx * .22 * h.Size - x, h.Z + h.Nz * .22 * h.Size - z) / (WIDE * h.Size * 1.25); if (d < 1) most = Math.Max(most, HIGH * h.Size * .92 * Math.Min(1, 2.2 * (1 - d * d))); } return most;
        }
    }

    public static partial class Herds
    {
        static readonly double[] REEFLIME = { .60, .46, .29 }, REEFCRUST = { .62, .125, .36 }, WEED = { .30, .33, .085 }, PALECRUST = { .92, .62, .66 }, MURK = { .120, .115, .060 };

        const double REEFFOOT = .52;      // how far a lump goes on under the floor in its middle: down the slope one sees it

        // one piece of a branching coral, from a to b; the caller settles the skin
        static void Coralbranch(Sculpt m, double[] a, double[] b, double ra, double rb, double[] ca, double[] cb, int sides, bool end)
        {
            var d = Sculpt.Unit(C(b[0] - a[0], b[1] - a[1], b[2] - a[2])); var side = Sculpt.Unit(Rounding.Cross(d, Math.Abs(d[1]) < .9 ? C(0, 1, 0) : C(1, 0, 0))); var up = Rounding.Cross(d, side); int from = m.Count;
            for (int k = 0; k < 2; k++) for (int s = 0; s < sides; s++) { double w = 2 * Math.PI * s / sides, c = Math.Cos(w), z = Math.Sin(w), r = k == 0 ? ra : rb; var g = C(side[0] * c + up[0] * z, side[1] * c + up[1] * z, side[2] * c + up[2] * z); var p = k == 0 ? a : b; m.Corner(C(p[0] + g[0] * r, p[1] + g[1] * r, p[2] + g[2] * r), g, k == 0 ? ca : cb); }
            for (int s = 0; s < sides; s++) { int p = from + s, q = from + (s + 1) % sides; m.Lay(p, q, p + sides); m.Lay(q, q + sides, p + sides); } if (!end) return;
            int tip = m.Corner(C(b[0] + d[0] * rb * .9, b[1] + d[1] * rb * .9, b[2] + d[2] * rb * .9), d, cb); for (int s = 0; s < sides; s++) m.Lay(from + sides + s, from + sides + (s + 1) % sides, tip);
        }
        // a thicket of staghorn: stems that lean out, each with side branches, darker at the foot and pale at the growing tips
        static void Staghorn(Sculpt m, double[] at, double size, double[] col, int stems, int seed)
        {
            int first = m.Tri.Count; double[] foot = Mix(col, MURK, .55), tip = Mix(col, C(1, .96, .86), .62);
            for (int k = 0; k < stems; k++)
            {
                double a = 2 * Math.PI * k / Math.Max(1, stems - 1) + .7 * Sculpt.Dice(k, seed), lean = k == 0 ? .08 : .45 + .55 * Sculpt.Dice(k, seed + 1), l = size * (k == 0 ? .52 : .40 + .16 * Sculpt.Dice(k, seed + 2)), ox = Math.Cos(a), oz = Math.Sin(a); var way = Sculpt.Unit(C(ox * lean, 1, oz * lean)); var rise = Sculpt.Unit(C(way[0] * .75, way[1] + .25, way[2] * .75));
                double off = k == 0 ? 0 : size * .11; double[] p0 = C(at[0] + ox * off, at[1] - size * .05, at[2] + oz * off), p1 = Plus(p0, way, l), p2 = Plus(p1, rise, l * .85); Coralbranch(m, p0, p1, size * .070, size * .058, foot, col, 5, false); Coralbranch(m, p1, p2, size * .058, size * .034, col, tip, 5, true);
                for (int j = 0; j < 4; j++)
                {
                    double w = a + (j - 1.5) * 1.35 + .6 * Sculpt.Dice(k * 5 + j, seed + 3), t = .25 + .22 * j; var p = t < .5 ? Plus(p0, way, l * (.55 + t * .8)) : Plus(p1, rise, l * .85 * (t - .35)); var d = Sculpt.Unit(C(rise[0] * .5 + .85 * Math.Cos(w), .75, rise[2] * .5 + .85 * Math.Sin(w)));
                    Coralbranch(m, p, Plus(p, d, l * (.34 + .22 * Sculpt.Dice(k * 7 + j, seed + 4))), size * .044, size * .026, Mix(foot, col, .7), tip, 4, true);
                }
            }
            m.Settle(first);
        }
        // a table: a short stalk and a wide plate with a pale rim, set with small knobs
        static void Tablecoral(Sculpt m, double[] at, double r, double high, double[] col, int seed)
        {
            const int A = 26, R = 6; double[] rim = Mix(col, C(1, .95, .85), .55), under = Mix(col, MURK, .62); double Reach(double w) => r * (1 + .09 * Math.Sin(3 * w + seed) + .05 * Math.Sin(7 * w + seed * 2) + .035 * Math.Sin(13 * w)); double Lift(double f, double w) => at[1] + high + r * (.13 * f * f + .045 * Math.Sin(2 * w + seed) * f + .03 * Math.Sin(5 * w + seed) * f * f);
            Ornaments.Put(m, q => Turn(q, new[,] { { r * .34, -.030 }, { r * .20, high * .30 }, { r * .19, high * .62 }, { r * .42, high * .93 } }, 11, (k, w) => Lit(under, .8 + .2 * k), (k, w) => 1 + .10 * Math.Sin(w * 3 + k)), at, 1);
            foreach (int up in new[] { 1, -1 })
            {
                int from = m.Count, first = m.Tri.Count; for (int j = 0; j <= R; j++) for (int s = 0; s < A; s++) { double w = 2 * Math.PI * s / A, f = (double)j / R, d = Reach(w) * f, thick = r * (.10 - .075 * f); m.Corner(C(at[0] + d * Math.Cos(w), Lift(f, w) - (up > 0 ? 0 : thick), at[2] + d * Math.Sin(w)), C(-.25 * f * Math.Cos(w) * up, up, -.25 * f * Math.Sin(w) * up), up > 0 ? Lit(Mix(col, rim, Ease(.72, 1, f)), .84 + .32 * Sculpt.Dice(s * 7 + j, seed)) : under); }
                for (int j = 0; j < R; j++) for (int s = 0; s < A; s++) { int a = from + j * A + s, b = from + j * A + (s + 1) % A; if (j > 0) m.Lay(a, b, a + A); m.Lay(b, b + A, a + A); } m.Settle(first);
            }
            int start = m.Tri.Count; for (int k = 0; k < 34; k++) { double w = k * 2.39996, f = Math.Sqrt((k + .5) / 34) * .97, d = Reach(w) * f, y = Lift(f, w); var p = C(at[0] + d * Math.Cos(w), y - .002, at[2] + d * Math.Sin(w)); Coralbranch(m, p, C(p[0] + .02 * r * Math.Cos(w), y + r * (.055 + .05 * Sculpt.Dice(k, seed + 1)), p[2] + .02 * r * Math.Sin(w)), r * .040, r * .024, col, rim, 4, true); } m.Settle(start);
        }
        // a ball with winding walls and dark valleys between them
        static void Braincoral(Sculpt m, double[] at, double r, double high, double[] wall, double[] valley, int seed, int around = 40)
        {
            int up = around * 2 / 5, from = m.Count, first = m.Tri.Count; double scale = around / 46.0;
            for (int j = 0; j <= up; j++) for (int i = 0; i < around; i++)
            {
                double b = Math.PI * .60 * j / up, a = 2 * Math.PI * i / around, x = Math.Sin(b) * Math.Cos(a), y = Math.Cos(b), z = Math.Sin(b) * Math.Sin(a), way = Math.Sin((x * 11 + 2.4 * Math.Sin(z * 5 + seed) + 1.6 * Math.Sin(y * 6)) * scale) * .75 + Math.Sin((z * 10 + 2.6 * Math.Sin(x * 6 + seed * 2) + y * 3) * scale) * .55, ridge = Ease(-.45, .45, way), q = 1 - .055 * (1 - ridge);
                m.Corner(C(at[0] + x * r * q, at[1] + y * high * q, at[2] + z * r * q), C(x, y * r / high, z), Mix(valley, wall, ridge), .80 + .28 * ridge);
            }
            for (int j = 0; j < up; j++) for (int i = 0; i < around; i++) { int a = from + j * around + i, b = from + j * around + (i + 1) % around; if (j > 0) m.Lay(a, b, a + around); m.Lay(b, b + around, a + around); } m.Settle(first);
        }
        // a sea fan: a stem that forks and forks again, all in one plane, a little hollow like a hand
        static void Seafan(Sculpt m, double[] at, double high, double[] col, double turn, int seed, int forks = 5)
        {
            int first = m.Tri.Count, n = 0; double ex = Math.Cos(turn), ez = Math.Sin(turn); double[] stem = Mix(col, MURK, .45), tip = Mix(col, C(1, .95, .9), .35); double[] At(double u, double v) { double hollow = .55 * u * u / high; return C(at[0] + ex * u - ez * hollow, at[1] + v, at[2] + ez * u + ex * hollow); }
            void Grow(double u, double v, double lean, double l, double r, int left)
            {
                int k = n++; double u1 = u + Math.Sin(lean) * l, v1 = v + Math.Cos(lean) * l, t = left / (double)forks; Coralbranch(m, At(u, v), At(u1, v1), r, r * .72, Mix(tip, stem, t), Mix(tip, stem, Math.Max(0, t - 1.0 / forks)), 4, left == 0); if (left == 0) return;
                double open = .30 + .16 * Sculpt.Dice(k, seed); Grow(u1, v1, lean * .86 - open, l * (.76 + .16 * Sculpt.Dice(k, seed + 1)), r * .72, left - 1); Grow(u1, v1, lean * .86 + open * (.8 + .4 * Sculpt.Dice(k, seed + 2)), l * (.76 + .16 * Sculpt.Dice(k, seed + 3)), r * .72, left - 1);
            }
            Grow(0, -.02, .10 * (Sculpt.Dice(seed, 7) - .5), high * .27, high * .040, forks); m.Settle(first);
        }
        // sponges like organ pipes, open and dark within
        static void Tubesponge(Sculpt m, double[] at, double high, double[] col, int tubes, int seed)
        {
            double[] rim = Mix(col, C(1, .95, .8), .45), dark = Mix(col, MURK, .80);
            for (int k = 0; k < tubes; k++)
            {
                double a = k * 2.4 + seed, off = k == 0 ? 0 : high * .26, h = high * (k == 0 ? 1 : .55 + .35 * Sculpt.Dice(k, seed)), r = high * (.115 + .03 * Sculpt.Dice(k, seed + 1)); Posed(m, C(at[0] + off * Math.Cos(a), at[1] - .015, at[2] + off * Math.Sin(a)), C(.22 * Math.Cos(a) * Math.Min(1, k), 1, .22 * Math.Sin(a) * Math.Min(1, k)), C(0, 0, 1), q =>
                    Turn(q, new[,] { { r * .72, 0 }, { r * .92, h * .35 }, { r, h * .80 }, { r * 1.06, h * .97 }, { r * .92, h }, { r * .74, h * .96 }, { r * .62, h * .70 }, { 0, h * .62 } }, 11, (i, w) => i > 5 ? dark : i > 2 ? rim : Lit(col, .72 + .13 * i + .10 * Math.Sin(w * 5)), (i, w) => 1 + .05 * Math.Sin(w * 5 + i)));
            }
        }
        // old reef at a place: grey lime, brown and green algae, purple crust in patches with a pale rim, dark pits; deep: how far down in a hollow or under an edge
        static double[] Reefpaint(double x, double y, double z, double deep, double seed)
        {
            double a = Math.Sin(x * 13 + seed * 2 + 2 * Math.Sin(z * 9)) * Math.Cos(z * 15 - seed + y * 11), b = Math.Sin(x * 17 - seed + y * 7) * Math.Sin(z * 12 + seed * 3 + 1.5 * Math.Sin(x * 11)), c = Math.Sin(x * 61 + seed) * Math.Sin(z * 57 + y * 49 + seed), crust = Ease(.12, .34, a + .18 * c), rim = Ease(.02, .14, a + .18 * c) * (1 - crust);
            return Mix(Mix(Mix(Mix(REEFLIME, WEED, .80 * Ease(-.05, .45, b)), PALECRUST, .7 * rim), REEFCRUST, .9 * crust), MURK, Math.Min(.8, .70 * deep + .55 * Ease(.35, .85, c)));
        }
        // a boulder of it
        static void Reefstone(Sculpt m, double[] at, double rx, double ry, double rz, int seed, int fine)
        {
            int from = m.Count; Mossstone(m, at, rx, ry, rz, REEFLIME, 0, seed, fine); for (int k = from; k < m.Count; k++) { double x = m.Pos[k * 3], y = m.Pos[k * 3 + 1], z = m.Pos[k * 3 + 2], old = m.Col[k * 3] / REEFLIME[0]; var c = Reefpaint(x * 1.6, y * 1.6, z * 1.6, Ease(.1, -.8, m.Nor[k * 3 + 1]), seed); for (int i = 0; i < 3; i++) m.Col[k * 3 + i] = Math.Min(1, c[i] * old); }
        }
        // the moray's rock: its hole looks along x
        static void Morayrock(Sculpt m)
        {
            // it stands on the slope: more of it goes on under the floor, and down the slope one sees it
            Reefstone(m, C(.020, -.075, .006), .146, .125, .140, 7209, 3); Reefstone(m, C(.035, -.165, -.010), .120, .110, .125, 7219, 2);
            Reefstone(m, C(-.004, .040, 0), .150, .102, .146, 7201, 3); Reefstone(m, C(-.075, .092, .072), .074, .058, .066, 7203, 2); Reefstone(m, C(.018, .094, -.086), .070, .052, .062, 7205, 2); Reefstone(m, C(.085, .100, .030), .062, .046, .070, 7207, 2);
            var ring = new List<double[]>(); for (int k = 0; k <= 14; k++) { double w = k * 2 * Math.PI / 14, r = .050 + .004 * Math.Sin(k * 2.3); ring.Add(C(.146 + .004 * Math.Sin(k * 1.7), .057 + r * Math.Sin(w), r * Math.Cos(w))); } int from = m.Count; m.Stick(ring, Swelling(15, t => .0185 + .0035 * Math.Sin(t * 29)), REEFLIME, t => 1, 7); for (int k = from; k < m.Count; k++) { var c = Reefpaint(m.Pos[k * 3] * 1.6, m.Pos[k * 3 + 1] * 1.6, m.Pos[k * 3 + 2] * 1.6, 0, 7); for (int i = 0; i < 3; i++) m.Col[k * 3 + i] = c[i]; }
            Orb(m, C(.140, .057, 0), .012, .050, .050, y => C(.012, .012, .014), 14, 8);
            Tubesponge(m, C(-.015, .128, .060), .075, C(1, .30, .020), 4, 7211); Braincoral(m, C(-.100, .132, .060), .034, .032, C(.52, .070, .66), C(.20, .03, .26), 7213, 26); Staghorn(m, C(.020, .132, -.085), .075, C(1, .24, .42), 5, 7215); Seafan(m, C(-.060, .118, -.040), .110, C(.98, .56, .030), .5, 7217, 4);
        }

        // a lump of old reef: bumpy, with patches of purple crust and dark hollows; it tells how high it is at a place
        static Func<double, double, double> Reeflump(Sculpt m, double cx, double cz, double rx, double rz, double high, int seed)
        {
            const int A = 36, R = 11; double Reach(double w) => 1 + .10 * Math.Sin(2 * w + seed) + .07 * Math.Sin(3 * w + seed * 1.7) + .045 * Math.Sin(7 * w + seed * .6);
            double Bump(double x, double z) => Math.Sin(x * 21 + seed) * Math.Sin(z * 19 + seed * 1.3) * .55 + Math.Sin(x * 47 + z * 17 + seed) * Math.Cos(z * 41 - x * 9) * .6; double High(double x, double z) { double u = (x - cx) / rx, v = (z - cz) / rz, f = Math.Sqrt(u * u + v * v) / Reach(Math.Atan2(v, u)); return f >= 1 ? -.06 : (high + .06) * Math.Pow(1 - Math.Pow(f, 2.8), .72) * (1 + .13 * Bump(x, z)) - .06; }
            int from = m.Count, first = m.Tri.Count; for (int j = 0; j <= R; j++) for (int s = 0; s < A; s++)
            {
                double w = 2 * Math.PI * s / A, f = 1 - Math.Pow(1 - (double)j / R, 1.5), g = Reach(w) * f, x = cx + rx * g * Math.Cos(w), z = cz + rz * g * Math.Sin(w), b = Bump(x, z), y = j == R ? -.06 : High(x, z), low = Ease(.10, -.04, y);
                double e = .004, dx = (High(x + e, z) - High(x - e, z)) / (2 * e), dz = (High(x, z + e) - High(x, z - e)) / (2 * e), l = Math.Max(1, Math.Sqrt(dx * dx + dz * dz) / 2.5); m.Corner(C(x, y, z), j == R ? C(Math.Cos(w), .1, Math.Sin(w)) : C(-dx / l, 1, -dz / l), Reefpaint(x, y, z, .45 * low + .6 * Ease(0, -.8, b), seed), .88 + .24 * Sculpt.Dice(j * 31 + s, seed));
            }
            for (int k = 1; k <= 4; k++) for (int s = 0; s < A; s++)
            {
                double w = 2 * Math.PI * s / A, g = Reach(w) * (1 + .035 * k + .05 * Math.Sin(w * 5 + k * 2.1 + seed)), x = cx + rx * g * Math.Cos(w), z = cz + rz * g * Math.Sin(w), y = -.06 - REEFFOOT * k / 4; m.Corner(C(x, y, z), C(Math.Cos(w), .12, Math.Sin(w)), Reefpaint(x, y, z, .35 + .10 * k, seed), .86 + .24 * Sculpt.Dice(k * 37 + s, seed));
            }
            for (int j = 0; j < R + 4; j++) for (int s = 0; s < A; s++) { int a = from + j * A + s, b = from + j * A + (s + 1) % A; if (j > 0) m.Lay(a, b, a + A); m.Lay(b, b + A, a + A); } m.Settle(first); return High;
        }

        // the corals that stand by themselves, white
        internal static void Youngcoral(Sculpt m, string type)
        {
            double[] white = C(1, 1, 1), foot = C(0, 0, 0); if (type == Corals.BRANCH) Staghorn(m, foot, .185, white, 7, 7091); else if (type == Corals.FAN) Seafan(m, foot, .205, white, 0, 7093, 4); else Braincoral(m, foot, .072, .066, white, C(.40, .42, .38), 5, 30);
        }

        // the four heads; every coral stands on the rock where it is
        static Action<Sculpt> Reefhead(int kind) => m =>
        {
            double[] violet = C(.25, .20, .86), gold = C(.98, .56, .030), tan = C(.66, .46, .130), green = C(.20, .56, .10), red = C(.92, .065, .035), pink = C(1, .24, .42), plum = C(.52, .070, .66), orange = C(1, .30, .020), teal = C(.030, .56, .52);
            int s = 7100 + kind * 40; Func<double, double, double> a = null, b = null, c = null; double Top(double x, double z) => Math.Max(a(x, z), Math.Max(b(x, z), c(x, z))); double[] On(double x, double z, double sunk = .012) => C(x, Top(x, z) - sunk, z);
            if (kind == 0)
            {
                a = Reeflump(m, 0, 0, .34, .28, .17, s); b = Reeflump(m, .27, .10, .19, .17, .10, s + 1); c = Reeflump(m, -.25, -.12, .17, .15, .09, s + 2); Staghorn(m, On(-.10, .03), .27, violet, 8, s); Tablecoral(m, On(.15, -.06), .165, .12, tan, s + 3); Braincoral(m, On(.30, .13, .04), .095, .090, green, Mix(green, MURK, .8), s); Seafan(m, On(-.27, -.13), .27, red, .5, s + 4);
                Tubesponge(m, On(.07, .20), .125, gold, 5, s + 5); Staghorn(m, On(.03, -.23), .15, pink, 6, s + 6); Braincoral(m, On(-.27, .10, .03), .055, .050, pink, plum, s + 7, 30);
            }
            else if (kind == 1)
            {
                a = Reeflump(m, .02, 0, .32, .30, .10, s); b = Reeflump(m, -.26, .08, .18, .17, .12, s + 1); c = Reeflump(m, .24, -.18, .18, .15, .12, s + 2); Braincoral(m, On(.03, .03, .05), .205, .200, gold, Mix(gold, MURK, .80), s, 48); Staghorn(m, On(-.28, .08), .20, pink, 7, s + 3); Seafan(m, On(.24, -.20), .32, plum, 2.6, s + 4); Seafan(m, On(.32, -.12), .22, plum, 2.2, s + 5);
                Tubesponge(m, On(-.08, -.23), .15, orange, 6, s + 6); Tablecoral(m, On(-.22, -.14), .105, .07, green, s + 7); Staghorn(m, On(.15, .25), .13, teal, 5, s + 8);
            }
            else if (kind == 2)
            {
                a = Reeflump(m, 0, 0, .33, .27, .14, s); b = Reeflump(m, .25, .13, .18, .16, .09, s + 1); c = Reeflump(m, -.24, -.14, .19, .17, .11, s + 2); Tablecoral(m, On(.0, .0), .225, .20, green, s + 3); Tablecoral(m, On(.25, .14), .150, .11, tan, s + 4); Tablecoral(m, On(-.26, -.13), .140, .12, tan, s + 5); Staghorn(m, On(-.17, .17), .19, gold, 7, s + 6); Tubesponge(m, On(.14, -.21), .165, plum, 6, s + 7);
                Braincoral(m, On(.33, -.03, .03), .070, .065, pink, plum, s, 34); Seafan(m, On(-.36, .02), .17, orange, 1.2, s + 8, 4);
            }
            else
            {
                a = Reeflump(m, 0, 0, .30, .25, .15, s); b = Reeflump(m, .23, -.08, .20, .18, .12, s + 1); c = Reeflump(m, -.20, .14, .19, .16, .10, s + 2); Seafan(m, On(-.03, -.05), .33, gold, .2, s + 3); Seafan(m, On(.24, -.10), .28, red, -.4, s + 4); Seafan(m, On(-.22, .06), .23, plum, .9, s + 5); Staghorn(m, On(.09, .13), .20, orange, 8, s + 6); Braincoral(m, On(-.25, .19, .03), .080, .075, teal, Mix(teal, MURK, .8), s, 36);
                Braincoral(m, On(.31, .06, .03), .065, .060, green, Mix(green, MURK, .8), s + 1, 32); Tubesponge(m, On(-.16, -.18), .12, violet, 5, s + 7); Tablecoral(m, On(.05, -.24), .100, .06, pink, s + 8);
            }
            // sea grass round the foot
            for (int k = 0; k < 9; k++) { double w = k * .698 + .4 * Sculpt.Dice(k, s), r = .27 + .10 * Sculpt.Dice(k, s + 1), x = r * Math.Cos(w), z = .9 * r * Math.Sin(w); Courtyard.Tuft(m, x, Math.Max(-.05, Top(x, z) - .01), z, .10 + .08 * Sculpt.Dice(k, s + 2), 6, k % 3 == 0 ? C(.19, .36, .06) : C(.065, .30, .09), s + k * 3.1); }
        };
    }
}
