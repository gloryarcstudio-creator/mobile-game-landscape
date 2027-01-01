// Step U1027: the residents at their crafts hold what they work with. The page's residents have no arms, so its hammer, axe, brush, bow or balalaika moves by itself beside them; with arms (step U690) that
// looked as if the hands had nothing to do with it. From ArtRevision 455 a tool has a new place here, by the hand that holds it, together with the points where the hands are on it (`Held.Of`); the views
// draw the tool there and Runtime/FolkView puts the hands there. What is worked at in one place (the plane, the clay, the shuttle, the basket, the rope of the well, the telescope, the cups) is found in
// the decoration's space. Some stood too far or too high for an arm: `Fit` moves those parts of the models (the workbench is lower, stools stand nearer), Core/Folk seats the residents there.
// In a resident's space: from the feet, y up, z where they look, the right hand at -x.
using System;
using At = TerraMir.Core.Grips.At;

namespace TerraMir.Core
{
    public sealed class Handwork
    {
        public static bool On(LandShape land) => land.ArtRevision >= 455;

        // where a tool is: turned about z, then y, then x, so large
        public readonly struct Held
        {
            public readonly double X, Y, Z, Ax, Ay, Az, K; public Held(double x, double y, double z, double ax = 0, double ay = 0, double az = 0, double k = 1) { X = x; Y = y; Z = z; Ax = ax; Ay = ay; Az = az; K = k; }
            // the tool's point g is in the hand
            public static Held By(At hand, At g, double ax, double ay, double az, double k = 1) { var o = new Held(0, 0, 0, ax, ay, az, k).Of(g.X, g.Y, g.Z); return new Held(hand.X - o.X, hand.Y - o.Y, hand.Z - o.Z, ax, ay, az, k); }
            public At Of(double x, double y, double z)
            {
                x *= K; y *= K; z *= K; double c = Math.Cos(Az), s = Math.Sin(Az), a = x * c - y * s, b = x * s + y * c; c = Math.Cos(Ay); s = Math.Sin(Ay); double u = a * c + z * s, w = -a * s + z * c;
                c = Math.Cos(Ax); s = Math.Sin(Ax); return new At(X + u, Y + b * c - w * s, Z + b * s + w * c);
            }
        }

        // step U1036: how far whoever drinks tea has lifted the cup, 0..1, at the pace of Tables.TeaLean; the cup itself, on the table or at the mouth
        public static double Sip(double t, double ph) { double p = t * .16 + ph * .3; p -= Math.Floor(p); double up = Math.Max(0, Math.Min(1, (p - .68) / .12)), down = Math.Max(0, Math.Min(1, (1 - p) / .09)); return up * up * (3 - 2 * up) * down * down * (3 - 2 * down); }
        public static double Leaning(double t, double ph) => .04 - .17 * Sip(t, ph);
        public static Held Cup(Decor decor, Folk.Person f, double t)
        {
            double e = Sip(t, f.Ph), s = f.Teas == 1 ? 1 : -1, near = 1 - e; At a = Spot(decor, f, f.RestC, s * Teatime.CUP_X, Teatime.CLOTH + .0032, Teatime.CUP_Z), b = new At(s * .010, MOUTH_Y, MOUTH_Z);
            return new Held(a.X * near + b.X * e, a.Y * near + b.Y * e, a.Z * near + b.Z * e, -f.RotX * near - .62 * e, Math.PI / 2 - s * 1.15 * e);
        }
        public const double MOUTH_Y = .290, MOUTH_Z = .112;

        // the tools, each as its model lies: the handles of the hammer, the axe, the brush, the blade and the peel run from 0 along z
        public static Held Hammer(Folk.Person f, double t) { double a = Smithy.HamAngle(f, t), up = (.1 - a) / 1.05; return new Held(-.080, .345 + .045 * up, .090 - .030 * up, a, .20); }
        public static Held Tongs => new Held(.070, .298, .100, -.07, -.337);
        public static Held Blade(Folk.Person f) => f.GrOn ? new Held(-.300, .2180, .0770, .44, Math.PI / 2) : new Held(-.270, .262, .120, -.35, 1.30);      // step U1033: the handle along the axle, the edge on the stone
        public static Held Axe(Folk.Person f, double t) { double up = (.5 - Pastimes.Swing(Pastimes.ChopV(t, f.Ct))) / 2.1; return new Held(0, .255 + .120 * up, .070 + .040 * up, .15 - 2.0 * up, 0, Math.PI); }
        public static Held Brush(Folk.Person f, double t) => new Held(-.060 + .045 * Math.Sin(t * 1.3 + f.Ph), .410 + .035 * Math.Sin(t * .7 + f.Ph * 2), .112, Easel.BrushA(t, f.Ph));
        public static readonly Held Palette = new Held(.105, .272, .105, .18, -.35);
        public static Held Can(Folk.Person f, double t) => new Held(-.110, .200, .090, Greenhouse.Pour(t, f.Ph));
        public static Held WateringCan(Folk.Person f) => new Held(-.110, .200, .120, f.Pour ? .75 : 0);
        public static Held Peel(Folk.Person f, double t) => new Held(-.100, .235, .8 * Oven.PeelIn(t, f.Ph), 0, .15);
        public static Held Cone(Folk.Person f, double t) { double lick = Math.Max(0, Math.Sin(t * 1.1 + f.Ph)); return new Held(-.055 + .020 * lick, .245 + .040 * lick, .140 - .015 * lick, .15 * lick, 0, 0, 1.6); }
        public static Held Bow(Folk.Person f) => f.Aw ? new Held(-.040, .300, .030) : new Held(.110, .250, .040, .95);
        // step U1035: the long spoon goes round in the jam, its bowl .30 from the hand
        public static Held Spoon(double w) => new Held(-.020, .272, .092, .46 + Math.Cos(w) * .06, Math.Sin(w) * .30);
        public static readonly Held Rod = new Held(-.070, 0, 0);
        public static Held Balalaika(double t) => new Held(0, .235, .115, -.25, 0, -.8 - Math.Sin(t * 38) * .03);
        public static readonly Held Book = new Held(0, .240, .130, -.55);
        public static Held Accordion(Folk.Person f, double t) => new Held(0, .220, .130);
        // the bat of the gorodki: held by its wrapped end, first down before them, then swung back over the shoulder
        public static Held Bat(double back) => Held.By(new At(-.110 - .040 * back, .200 + .110 * back, .100 - .150 * back), new At(.120, 0, 0), .90 - 2.3 * back, Math.PI / 2, 0);

        // what does not fit the length of an arm: the workbench's top (it was as high as their eyes), the stools of the potter and of the weaver, the ground under a basket that is being made
        public const double BENCH = .2475, BENCH_LOW = .4925 - BENCH, PLANE_Z = .0160, STAND = .1000;
        public static bool Fits(string type) => Bare(type) is "74" or "59" or "79" or "84";
        static string Bare(string type) => type.StartsWith("dec_") ? type.Substring(4) : type.StartsWith("bare_") ? type.Substring(5) : "";
        public static void Fit(string type, ref double x, ref double y, ref double z)
        {
            switch (Bare(type))
            {
                case "74": if (y < .04) return; y -= y > .22 ? BENCH_LOW : .080; z *= .8; return;
                case "59": if (z < -.16 && Math.Abs(x) < .08 && y < .14) z += .070; return;
                case "79": if (z > .29 && Math.Abs(x) < .22 && y < .17) z -= .100; return;
                case "84": if (Math.Abs(x) < .16 && Math.Abs(z) < .16 && y > .021) y += STAND; return;
            }
        }

        readonly Decor decor; readonly LandShape land;
        public Workbench Bench; public Weaving Weaving; public Pastimes Pastimes; public Sweep Well; public Crafts Crafts; public FishRacks Racks; public Gorodki Gorodki; public Tables Tables;
        public Handwork(LandShape land, Decor decor) { this.land = land; this.decor = decor; }

        // where the fingers lead the thread, in the spinning wheel's space
        public static double[] Thread(Folk.Person f, double t) { double w = Math.Sin(t * 1.7 + f.Ph); return new[] { .040 - .020 * w, .325 + .020 * w, -.155 }; }

        // the hands of whoever is at a craft; false: that one holds nothing
        public bool Find(Folk.Person f, double t, out At? right, out At? left)
        {
            right = left = null; int c = f.RestC; if (!f.Rest || c < 0) return false;
            if (f.Smith) { right = Hammer(f, t).Of(0, 0, .025); left = Tongs.Of(.012, 0, .010); }
            else if (f.Grind) { var q = Blade(f); right = q.Of(0, 0, .190); left = q.Of(0, -.020, .325); }
            else if (f.Chop) { var q = Axe(f, t); right = q.Of(0, 0, .120); left = q.Of(0, 0, .040); }
            else if (f.Paint) { right = Brush(f, t).Of(0, 0, .030); left = Palette.Of(.020, -.010, -.030); }
            else if (f.Gh) right = Can(f, t).Of(0, .070, -.010);
            else if (f.Water) right = WateringCan(f).Of(0, .117, -.010);
            else if (f.Oven) { var q = Peel(f, t); right = q.Of(0, 0, .060); left = q.Of(0, 0, .130); }
            else if (f.Cone) right = Cone(f, t).Of(0, -.010, -.006);
            else if (f.Arch) { var q = Bow(f); left = q.Of(0, 0, .140); if (f.AN) right = q.Of(0, 0, .0536 - f.Ad); }
            else if (f.Acc) { var q = Accordion(f, t); double w = .098 * FirePits.Squeeze(t, f.Ph); right = q.Of(-w, 0, .005); left = q.Of(w, 0, .005); }
            else if (f.Jam) { var q = Spoon(JamPot.Round(f, t)); right = q.Of(0, 0, .014); left = q.Of(0, 0, .080); }
            else if (f.Fishing) { right = Rod.Of(.050, .222, .116); left = Rod.Of(.050, .270, .172); }
            else if (f.Bal) { var q = Balalaika(t); right = q.Of(.004 + .020 * Math.Sin(t * 9), .020, .020); left = q.Of(0, .200, .010); }
            else if (f.Story) { right = Book.Of(-.086, .016, -.030); left = Book.Of(.086, .016, -.030); }
            else if (f.Gor) { if (Gorodki != null && Gorodki.GorS.TryGetValue(c, out var S) && S.Bat.St == 1 && S.Hand == f) right = Bat(f.Gw).Of(.120, 0, 0); }
            else if (f.Wb && Bench != null) { var P = Bench.Get(c); right = Spot(f, c, P.Px - .035, BENCH + P.Py + .060, PLANE_Z); left = Spot(f, c, P.Px + .045, BENCH + P.Py + .058, PLANE_Z); }
            else if (f.Potter && Crafts != null)      // round the clay, higher as it grows
            {
                if (Crafts.Lent(c)) { Crafts.Lesson.Hands(t, out var r, out var l); right = Spot(f, c, r[0], r[1], r[2]); left = Spot(f, c, l[0], l[1], l[2]); }
                else { double g = Crafts.PotS.TryGetValue(c, out var q) ? Crafts.ClayG(q.P) : .25, y = .222 + .080 * g + .008 * Math.Sin(t * 2.1), w = .053 + .003 * Math.Sin(t * 3.3); right = Spot(f, c, -w, y, .055); left = Spot(f, c, w, y, .055); }
            }
            else if (f.Spin) { double w = Math.Sin(t * 1.7 + f.Ph); var p = Thread(f, t); right = Spot(f, c, p[0], p[1], p[2]); left = Spot(f, c, .092, .420 - .010 * w, -.108); }      // the thread between the wool and the spool
            else if (f.Loom && Weaving != null && Weaving.LoomS.TryGetValue(c, out var L))      // the reed in both hands, or the shuttle in the hand on its side and the other one on the beam
            {
                double bz = Weaving.BeaterZ(L), sz = Weaving.ShuttleZ(L); bool pack = L.Bt > .02 || L.Done > 0;
                if (L.Done > 0) { double edge = Weaving.Edge(L), y = Weaving.LoomY(edge) + .078; right = Spot(f, c, .100, y, edge); left = Spot(f, c, -.100, y, edge); return true; }      // step U1031: on the rug as it is rolled up
                right = pack ? Spot(f, c, .100, Weaving.LoomY(bz) + .056, bz) : L.Sh > .04 ? Spot(f, c, L.Sh, Weaving.LoomY(sz) + .030, sz) : Spot(f, c, .150, .452, .128); left = pack ? Spot(f, c, -.100, Weaving.LoomY(bz) + .056, bz) : L.Sh < -.04 ? Spot(f, c, L.Sh, Weaving.LoomY(sz) + .030, sz) : Spot(f, c, -.150, .452, .128);
            }
            else if (f.Bask && Weaving != null && Weaving.BskS.TryGetValue(c, out var B))      // one hand leads the twig round, the other one holds the rim
            {
                double y = STAND + .044 + B.N * .014, r = .082 + B.N * .0017; right = Spot(f, c, Math.Sin(B.Ang) * r * .8 + .020, y, .045 + .040 * Math.Cos(B.Ang)); left = Spot(f, c, -r * .85, y - .004, r * .52);
            }
            else if (f.Shd && Well != null) { var S = Well.Get(c); Sweep.Tip(S.Th, out _, out double z); double way = .045 * Math.Sin(S.Th * 14); right = Spot(f, c, .006, .335 + way, z - .006); left = Spot(f, c, .006, .335 - way, z + .006); }      // hand over hand
            else if (f.Tele && Pastimes != null)
            {
                double p = -.3, yaw = 0; if (Pastimes.TelA.TryGetValue(c, out var a)) { p = a[0]; yaw = a[1]; } var q = new Held(0, 0, 0, p); At r = q.Of(-.036, -.012, -.070), l = q.Of(.036, -.014, -.020); double s = Math.Sin(yaw), k = Math.Cos(yaw);
                right = Spot(f, c, r.X * k + r.Z * s, .37 + r.Y, -r.X * s + r.Z * k); left = Spot(f, c, l.X * k + l.Z * s, .37 + l.Y, -l.X * s + l.Z * k);
            }
            else if (f.Tea) { bool far = f.Teas == 1; At cup = Cup(decor, f, t).Of(.0340, .0170, 0), edge = Spot(f, c, far ? .172 : -.172, .276, -.070); right = far ? edge : cup; left = far ? cup : edge; }      // step U1036: the hand holds the cup by its ear
            else if (f.Chk && Tables != null && Tables.Moves(c, f.Chs, out double px, out double py, out double pz)) { bool far = f.Chs == 1; At piece = Spot(f, c, px, py + .016, pz), rest = Spot(f, c, far ? .150 : -.150, .256, far ? .075 : -.075); right = piece; left = rest; }      // step U1035: the hand goes with the piece
            else if (f.Chk) { double x = f.Chs == 1 ? .150 : -.150, s = f.Chs == 1 ? -1 : 1, on = Math.Max(0, Math.Min(1, (f.RotX - .10) / .12)); right = Spot(f, c, x * (1 - .55 * on), .258 + .012 * on, s * .070 * (1 - .4 * on)); left = Spot(f, c, x, .256, -s * .075); }
            else if (f.Rack && Racks != null && Racks.S.TryGetValue(c, out var R))      // the fish that was hung last, for a while
            {
                int last = -1; for (int k = 0; k < R.Length; k++) if (R[k] >= 0 && (last < 0 || R[k] < R[last])) last = k; if (last < 0 || f.Rk < .9 || f.RkN == 0) return true;
                var at = FishRacks.SLOT[last]; var hand = Spot(f, c, at[0], at[1] - .150, at[2] - .014); if (at[0] < 0) right = hand; else left = hand;
            }
            else return false;
            if (right is At i) right = Near(i, -Grips.ARM_X); if (left is At j) left = Near(j, Grips.ARM_X); return true;
        }

        public const double FAR = .29;      // no hand goes farther than this from its shoulder
        static At Near(At p, double x)
        {
            double a = p.X - x, b = p.Y - Grips.ARM_Y, d = Math.Sqrt(a * a + b * b + p.Z * p.Z); if (d <= FAR) return p; double k = FAR / d; return new At(x + a * k, Grips.ARM_Y + b * k, p.Z * k);
        }

        // a point of the decoration c as it lies for the resident f, who may lean and sway
        At Spot(Folk.Person f, int c, double lx, double ly, double lz) => Spot(decor, f, c, lx, ly, lz);
        static At Spot(Decor decor, Folk.Person f, int c, double lx, double ly, double lz)
        {
            decor.Local(c, lx, ly, lz, out double x, out double y, out double z); Folk.Drawn(f, out double gx, out double gy, out double gz); x -= gx; y -= gy; z -= gz;
            double s = Math.Sin(f.Rot), k = Math.Cos(f.Rot), u = x * k - z * s, w = x * s + z * k; s = Math.Sin(f.RotX); k = Math.Cos(f.RotX); double v = y * k + w * s; w = -y * s + w * k; s = Math.Sin(f.RotZ); k = Math.Cos(f.RotZ); return new At(u * k + v * s, -u * s + v * k, w);
        }
    }

    public static partial class Herds
    {
        static readonly double[] FORGED = { .085, .088, .100 };

        // the smith's tongs: from the hand along z to the horseshoe, two bars that cross at a rivet
        internal static void SmithTongs(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 })
            {
                m.Stick(new[] { C(s * .0130, 0, -.0200), C(s * .0140, 0, .0500), C(s * .0050, s * .0016, .1280), C(-s * .0040, s * .0016, .1520), C(-s * .0110, 0, .1760), C(-s * .0030, 0, .2080) }, new[] { .0044, .0042, .0046, .0050, .0040, .0032 }, FORGED, t => .9 + .3 * t, 7);
                m.Stick(new[] { C(s * .0130, 0, -.0230), C(s * .0140, 0, .0300) }, Even(2, .0058), LEATHER, t => 1, 8);
            }
            m.Stick(new[] { C(0, -.0066, .1400), C(0, .0066, .1400) }, Even(2, .0052), FORGED, t => 1.5, 8);
        }

        // the low round table on which a basket is made, in place of a board on the ground
        internal static void WithyTable(Sculpt m)
        {
            const double TOP = Handwork.STAND + .0200; Turn(m, new[,] { { .0010, TOP - .0170 }, { .1160, TOP - .0170 }, { .1230, TOP - .0120 }, { .1230, TOP - .0040 }, { .1180, TOP }, { .0010, TOP } }, 26, (k, w) => Lit(HONEYWOOD, k < 2 ? .70 : .94 + .05 * Math.Sin(w * 3 + k)), (k, w) => 1);
            for (int k = 0; k < 3; k++) { double w = 2 * Math.PI * k / 3 + .5, x = Math.Cos(w), z = Math.Sin(w); m.Stick(new[] { C(x * .0800, TOP - .0120, z * .0800), C(x * .1060, 0, z * .1060) }, new[] { .0110, .0084 }, HONEYWOOD, t => .80, 8); }
        }
    }
}
