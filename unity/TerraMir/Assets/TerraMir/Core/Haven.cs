// Step U784: the pier in one piece. The building painted for it (bld_pier) is a pier of its own with two small boats, and the prototype's landing (DockMesh.Build) went right through it: two
// jetties, white slabs over the grass and boats stuck in the boards. Now one structure is made for the place it stands on: a deck of planks on the bank with a rail, a crane and goods, a gangway
// down to the water, a jetty along the ferry's berth and a small head with the lantern. The ferry lies between the crane and the jetty, as before. With the harbour office (Bay.ProjectDone) the
// back of the deck stays free for it. HavenModel is a shorter one without its mast on a bank of its own, for the menus and while it is being built.
using System;

namespace TerraMir.Core
{
    public sealed partial class DockMesh
    {
        public const double DECK = .085, OFFSET = .71;      // the top of the deck over the ground; how far beside the berth the jetty runs
        const int BEAM = 0x81583d, IRON = 0x485b5c, ROPE = 0xd8c08a, RED = 0xc8503c, WHITE = 0xf2ead8;

        // for a finished pier at bi, bj; null when it has no open water beside it
        public static DockMesh Haven(LandShape land, Construction sites, int bi, int bj, bool office, Sculpt fine = null)
        {
            int best = sites.PierBerth(bi, bj, out double angle); if (best < 0) return null; double x = bi + 1, z = bj + 1, wi = best % land.W + .5, wj = best / land.W + .5;
            var o = new V3(x + TerraMath.Wdx(x, z), land.SampleY(x, z), z + TerraMath.Wdz(x, z)); double vx = wi + TerraMath.Wdx(wi, wj) - o.X, vz = wj + TerraMath.Wdz(wi, wj) - o.Z;
            var whole = new DockMesh(land); var m = new DockMesh(land) { fine = fine, Stands = o, Turn = angle, sea = WATER - o.Y, bed = (a, b) => { var p = RotY(new V3(a, 0, b), angle) + o; return whole.Ground(p.X, p.Z) - o.Y; } }; m.Raise(Math.Sqrt(vx * vx + vz * vz), office); return m;
        }
        // its middle in the world and how it is turned (its corners are its own: x to the side of the jetty, z out to the water)
        public V3 Stands { get; private set; }
        public double Turn { get; private set; }

        // looks along +z, the middle of its deck over 0, 0 and the ground at 0
        public static DockMesh HavenModel(Sculpt fine = null) { var m = new DockMesh(null) { fine = fine, bed = (x, z) => z < .9 ? 0 : Math.Max(-.75, (.9 - z) * 1.4), sea = -.27 }; m.Raise(.95, false, false); return m; }

        // the same with a sailing boat on the outer side of the jetty, turned with the water toward the one who looks: the picture in the menus
        public static DockMesh HavenPicture(Sculpt fine = null)
        {
            var m = new DockMesh(null) { fine = fine, bed = (x, z) => z < .9 ? 0 : -.5, sea = -.27 }; m.Raise(1.25, false, false); if (fine != null) for (int k = 0; k < fine.Pos.Count; k += 3) { fine.Pos[k] = -fine.Pos[k]; fine.Pos[k + 2] = -fine.Pos[k + 2]; fine.Nor[k] = -fine.Nor[k]; fine.Nor[k + 2] = -fine.Nor[k + 2]; } m.fine = null; if (fine != null) Ornaments.Put(fine, Skiffs.Fishboat, new[] { -OFFSET - .74, m.sea + .03, -1.42 }, .88, .12); else m.Ferry(OFFSET + .74, 1.42); for (int k = 0; k < m.Pos.Count; k++) m.Pos[k] = new V3(-m.Pos[k].X, m.Pos[k].Y, -m.Pos[k].Z); return m;
        }
        void Ferry(double x, double z)
        {
            const int N = 8; const double LONG = .74, WIDE = .27; double[] t = new double[N + 1], w = new double[N + 1]; for (int k = 0; k <= N; k++) { t[k] = 2.0 * k / N - 1; w[k] = WIDE * Math.Pow(Math.Max(0, 1 - Math.Pow(Math.Abs(t[k]), 2.4)), .7) + .012; }
            V3 P(int k, int e, double wide, double y) => new V3(x + e * w[k] * wide, sea + y + .09 * t[k] * t[k], z + t[k] * LONG); void Quad(V3 a, V3 b, V3 c, V3 d, int col, bool turned) { if (turned) { Tri(a, c, b, col); Tri(a, d, c, col); } else { Tri(a, b, c, col); Tri(a, c, d, col); } }
            for (int k = 0; k < N; k++)
            {
                foreach (int e in new[] { -1, 1 }) { Quad(P(k, e, .55, -.08), P(k + 1, e, .55, -.08), P(k + 1, e, .96, .10), P(k, e, .96, .10), 0x9a5a38, e < 0); Quad(P(k, e, .96, .10), P(k + 1, e, .96, .10), P(k + 1, e, 1, .19), P(k, e, 1, .19), 0x2f6b73, e < 0); Quad(P(k, e, .90, .19), P(k + 1, e, .90, .19), P(k + 1, e, .90, .08), P(k, e, .90, .08), BEAM, e > 0); Quad(P(k, e, 1, .19), P(k + 1, e, 1, .19), P(k + 1, e, .90, .19), P(k, e, .90, .19), 0xd2a775, e < 0); }
                Quad(P(k, -1, .9, .08), P(k + 1, -1, .9, .08), P(k + 1, 1, .9, .08), P(k, 1, .9, .08), Timber[k % 6], false);
            }
            double top = sea + 1.52; Cyl(.018, .030, 1.50, new V3(x, sea + .81, z + .20), BEAM); Bx(.026, .028, .84, x, sea + .38, z - .20, BEAM);
            for (int k = 0; k < 5; k++) { double a = k / 5.0, b = (k + 1) / 5.0; V3 S(double up, double far) => new V3(x + .05 * far, sea + .40 + (top - sea - .40) * up, z + .18 - .78 * (1 - up) * far); V3 p = S(a, 0), q = S(a, 1), r = S(b, 1), u = S(b, 0); int c = k % 2 == 0 ? WHITE : RED; Quad(p, q, r, u, c, false); Quad(p, q, r, u, c, true); }
        }

        void Raise(double len, bool office, bool mast = true)
        {
            const double top = DECK; double low = sea + .28; V3 At(double f, double s, double y) => new V3(s, y, f); void Put(double w, double h, double d, double f, double s, double y, int c, double turn = 0) => Bx(w, h, d, s, y, f, c, turn);

            for (int k = 0; k < 13; k++) Put(1.70 + .035 * Math.Sin(k * 2.3), .05, .112, -.735 + k * .1185, .012 * Math.Sin(k * 1.7), top - .025, Timber[k * 5 % 6]);      // the deck
            if (fine != null) for (int k = 0; k < 13; k++) Herds.Piernails(fine, D(At(-.735 + k * .1185, 0, top)), new[] { 0, 1.0, 0 }, new[] { 0, 0, 1.0 }, .76, .030, 0);
            foreach (int e in new[] { -1, 1 }) { Put(.08, .11, 1.50, -.025, e * .76, top - .105, BEAM); Put(1.60, .11, .08, e * .70 - .025, 0, top - .105, BEAM); }
            Put(.95, .045, .20, -.93, .10, .022, Timber[2]);                  // a step at the back
            double rail = office ? .20 : -.02; foreach (double f in new[] { -.74, rail, .70 }) { Pile(At(f, -.81, top), .056, f < -.5 ? .12 : .40); Pile(At(f == rail ? -.02 : f, .81, top), .056, f > .5 ? .40 : .12); } Pile(At(.70, -.34, top), .050, .40); Pile(At(.70, .14, top), .050, .40);
            foreach (double y in new[] { .19, .34 }) { Beam(At(rail, -.81, top + y), At(.70, -.81, top + y), .038, .046, 0xbb975e); Beam(At(.70, -.81, top + y), At(.70, .14, top + y), .038, .046, 0xbb975e); }

            // the gangway: level as far as the bank reaches, then down to the jetty
            var foot = At(len - .10, OFFSET, low); double from = .66; while (from < len - .55 && Buried(from)) from += .08; if (from > .66) from = Math.Max(from, Math.Min(len - .45, 1.0)); var brink = At(from, Side(from), top - .044);
            if (from > .70) Boardwalk(At(.66, .475, top - .044), brink, .60, true); Boardwalk(brink, foot, .60, true); Boardwalk(foot, At(len + .93, OFFSET, low), .62, false);
            double Side(double f) => .475 + (OFFSET - .475) * Math.Max(0, Math.Min(1, (f - .66) / Math.Max(.2, len - .76)));
            bool Buried(double a) { for (double t = 0; t < 1; t += .1) { double f = a + (len - .10 - a) * t, y = top - .044 + (low - top + .044) * t; foreach (int e in new[] { -1, 0, 1 }) if (Ground(Side(f) + e * .30, f) > y - .10) return true; } return false; }
            var head = At(len + 1.18, OFFSET + .14, low); bool wet = Ground(head.X, head.Z) < sea - .05;
            if (wet)
            {
                for (int k = 0; k < 5; k++) Put(.92 + .02 * Math.Sin(k * 2.9), .088, .108, len + .955 + k * .114, OFFSET + .14, low, Timber[(k * 5 + 1) % 6]); if (fine != null) for (int k = 0; k < 5; k++) Herds.Piernails(fine, D(At(len + .955 + k * .114, OFFSET + .14, low + .044)), new[] { 0, 1.0, 0 }, new[] { 0, 0, 1.0 }, .38, .028, 0); Put(.09, .12, .54, len + 1.18, OFFSET + .52, low - .09, BEAM); Put(.09, .12, .54, len + 1.18, OFFSET - .24, low - .09, BEAM);
                foreach (double s in new[] { OFFSET - .28, OFFSET + .56 }) Pile(At(len + 1.42, s, low), .062, .22); Pile(At(len + .97, OFFSET + .56, low), .062, .16); Barrel(At(len + 1.05, OFFSET + .36, low + .044), .058, .15, 0xa06a42); Coil(At(len + 1.30, OFFSET + .02, low + .044), .085);
            }
            Lantern(wet ? At(len + 1.34, OFFSET + .42, low + .044) : At(len + .84, OFFSET + .20, low + .044));

            // a crane over the water beside the berth, with a crate on its hook
            if (fine != null) Herds.Quaycrane(fine, -.52, .52, top, 1.12, top + .52); else {
            var post = At(.52, -.52, top); Bx(.085, 1.00, .085, post.X, top + .50, post.Z, BEAM); Put(.17, .06, .17, .52, -.52, top + .03, IRON); Beam(At(.34, -.52, top + .86), At(1.16, -.52, top + 1.10), .06, .07, 0xbf9166); Beam(At(.54, -.52, top + .58), At(.86, -.52, top + .99), .045, .05, BEAM);
            Beam(At(.30, -.52, top + .58), At(.36, -.52, top + .88), .03, .03, ROPE); Put(.11, .09, .11, .52, -.52, top + 1.02, IRON); double hook = top + .52; Put(.014, top + 1.07 - hook, .014, 1.12, -.52, (top + 1.07 + hook) / 2, ROPE); Crate(1.12, -.52, hook - .13, .19, .35, 0xd2a273); }

            // goods and what a harbour master needs
            Crate(.34, -.60, top + .105, .21, .12, 0xcba172); if (!office) Crate(.09, -.62, top + .085, .17, -.2, 0xbe8c62); Crate(.33, -.61, top + .285, .15, .5, 0xd2a775); Coil(At(.36, -.16, top), .10); Buoy();
            if (!office)
            {
                Barrel(At(-.52, .60, top), .078, .20, 0x9a6440); Barrel(At(-.64, .40, top), .070, .18, 0xb07a4c); Barrel(At(-.34, .66, top), .062, .15, 0xa06a42);
                if (mast) { var pole = At(-.66, -.70, top); if (fine != null) { Herds.Pierpole(fine, D(pole), 1.42); Herds.Pennon(fine, new[] { pole.X, top + 1.33, pole.Z }, .15, .30, new[] { .60, .10, .06 }); Herds.Pennon(fine, new[] { pole.X, top + 1.13, pole.Z }, .13, .24, new[] { .05, .26, .30 }); } else { Cyl(.016, .026, 1.42, new V3(pole.X, top + .71, pole.Z), WHITE); Cyl(.034, .034, .034, new V3(pole.X, top + 1.43, pole.Z), 0xe7b84c); Pennant(1.33, .26, RED); Pennant(1.13, .20, 0x3f7f9c); } }
                if (fine != null) Herds.Pierseat(fine, -.64, top + .179, -.40, .26, .118); else {
                for (int k = 0; k < 2; k++) Put(.115, .028, .52, -.40, -.70 + k * .122, top + .165, Timber[k + 1]); foreach (double f in new[] { -.60, -.20 }) Put(.22, .15, .045, f, -.64, top + .076, BEAM); }      // a bench
                void Pennant(double y, double l, int c) { V3 a = At(-.66, -.70, top + y), b = At(-.66, -.70, top + y - .13), e = At(-.66 + l * .55, -.70 + l, top + y - .075); Tri(a, b, e, c); Tri(a, e, b, c); }
            }

            void Crate(double f, double s, double y, double r, double turn, int c)
            {
                if (fine != null) { Herds.Piercrate(fine, D(At(f, s, y)), r, turn, 9700 + own++); return; }
                Put(r, r, r, f, s, y, c, turn); var mid = At(f, s, y); double q = r / 2, t = r * .13;
                for (int k = 0; k < 4; k++) { double w = turn + Math.PI / 2 * k; foreach (int e in new[] { -1, 1 }) { var p = RotY(new V3(0, e * (q - t / 2), q + .004), w) + mid; Box(r + .016, t, .012, v => RotY(v, w) + p, BEAM); } }
                foreach (int e in new[] { -1, 1 }) { var p = RotY(new V3(e * (q - t / 2), q + .003, 0), turn) + mid; Box(t, .010, r + .01, v => RotY(v, turn) + p, BEAM); }
            }
            // a lifebuoy on the rail, red and white by turns
            void Buoy() { if (fine != null) { Herds.Pierbuoy(fine, D(At(.745, -.57, top + .25))); return; } for (int k = 0; k < 12; k++) { double w = Math.PI * 2 * k / 12; var p = At(.735, -.57 + Math.Cos(w) * .092, top + .25 + Math.Sin(w) * .092); Box(.034, .052, .036, v => RotZ(v, w) + p, k % 3 == 0 ? RED : WHITE); } }
        }

        void Barrel(V3 foot, double r, double h, int c)
        {
            if (fine != null) { Herds.Pierkeg(fine, D(foot), r, h, c, 9750 + own++); return; }
            Cyl(r, r * .84, h * .5, new V3(foot.X, foot.Y + h * .25, foot.Z), c); Cyl(r * .84, r, h * .5, new V3(foot.X, foot.Y + h * .75, foot.Z), c); foreach (double y in new[] { .16, .84 }) Cyl(r * .93, r * .93, h * .09, new V3(foot.X, foot.Y + h * y, foot.Z), IRON); Cyl(r * .70, r * .70, .008, new V3(foot.X, foot.Y + h + .001, foot.Z), 0x6b452c);
        }
        void Coil(V3 foot, double r) { if (fine != null) { Herds.Piercoil(fine, D(foot), r); return; } for (int k = 0; k < 3; k++) Cyl(r * (1 - .07 * k), r * (1 - .05 * k), .026, new V3(foot.X, foot.Y + .014 + k * .025, foot.Z), k == 1 ? 0xc2a76f : ROPE); Cyl(r * .42, r * .42, .006, new V3(foot.X, foot.Y + .080, foot.Z), 0x7b6238); }
        static V3 RotZ(V3 p, double a) { double c = Math.Cos(a), s = Math.Sin(a); return new V3(p.X * c - p.Y * s, p.X * s + p.Y * c, p.Z); }
    }
}
