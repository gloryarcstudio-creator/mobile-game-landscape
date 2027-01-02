// Step U1275: a cat of the village from close by, for whom one strokes (Core/Purring). It sits with its tail round its paws: the body, the forelegs that knead, the head that leans into the hand, ears that turn, eyes with lids that close by themselves, and
// the collar. Each piece is a model of its own about the place where it turns; Pussfur says how long the fur is where (Runtime/Fur grows it). The six coats are those of the cats on the map (Cats.COL).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const int PUSSES = 6; public static readonly double[] PUSSNECK = { 0, .1400, .0180 }, PUSSARM = { .0220, .0900, .0340 }, PUSSEAR = { .0268, .0610, .0120 }, PUSSEYE = { .0220, .0388, .0548 };      // where the head turns on the body, a foreleg (the right one: −x), and on the head an ear and an eye
        public const double PUSSBALL = .0142; static double[] PussLook(int s) => Sculpt.Unit(C(.36 * s, .05, 1));      // how large an eye is, and where it looks

        // ---- the coats: 0 ginger, 1 grey, 2 black, 3 white, 4 brown, 5 cream
        static double[] PussBase(int k) => k switch { 0 => C(.800, .350, .085), 1 => C(.330, .345, .370), 2 => C(.052, .046, .045), 3 => C(.900, .880, .840), 4 => C(.400, .215, .095), _ => C(.760, .590, .400) };
        static double[] PussDim(int k) => k switch { 0 => C(.520, .165, .030), 1 => C(.120, .128, .145), 2 => C(.026, .023, .024), 3 => C(.820, .780, .720), 4 => C(.130, .060, .026), _ => C(.520, .330, .190) };
        static double[] PussPale(int k) => k switch { 0 => C(.930, .760, .520), 1 => C(.780, .790, .800), 2 => C(.075, .066, .064), 3 => C(.960, .950, .930), 4 => C(.720, .540, .350), _ => C(.920, .850, .740) };
        static double[] PussIris(int k) => k switch { 0 => C(.780, .430, .030), 1 => C(.320, .620, .130), 2 => C(.830, .720, .060), 3 => C(.140, .450, .760), 4 => C(.420, .560, .080), _ => C(.200, .520, .720) };
        static double PussBand(int k) => k switch { 2 => .25, 3 => .18, 5 => .55, _ => .92 };      // how plain its stripes are

        // ---- the body: it sits, its haunches beside its hind feet, its back a long line up to the neck
        static Sinew[] PussTorso() => Sinews(C2(0, .0480, -.0360, .0470), C2(0, .0760, -.0220, .0440), C2(0, .1040, -.0020, .0395), C2(0, .1260, .0110, .0340), C2(0, .1440, .0200, .0300));
        internal static Func<double, double, double, double> PussTrunk()
        {
            var torso = PussTorso(); Sinew breast = new Sinew(0, .0840, .0220, .0300, 0, .1180, .0260, .0310), ham = new Sinew(.0330, .0430, -.0180, .0350, .0450, .0300, .0100, .0250), shank = new Sinew(.0450, .0240, .0140, .0200, .0435, .0120, .0330, .0125), foot = new Sinew(.0435, .0105, .0330, .0116, .0415, .0100, .0530, .0124), shoulder = new Sinew(.0190, .1040, .0200, .0250, .0218, .0640, .0410, .0172);
            return (x, y, z) => { x = Math.Abs(x); double d = Melted(Far(torso, x, y, z, .022), breast.Far(x, y, z), .022); d = Melted(d, shoulder.Far(x, y, z), .014); double leg = Melted(Melted(ham.Far(x, y, z), shank.Far(x, y, z), .016), foot.Far(x, y, z), .010); return Math.Max(Melted(d, leg, .008), -y); };
        }
        static Func<double[], double[], double[]> PussBodycoat(int kind)
        {
            double[] coat = PussBase(kind), dim = PussDim(kind), pale = PussPale(kind); double much = PussBand(kind); return (p, n) =>
            {
                double x = Math.Abs(p[0]), chest = Ease(.15, .75, n[2]) * Ease(.030, .018, x) * Ease(.030, .060, p[1]), belly = Ease(.030, .012, p[1]) * Ease(.5, 1, n[2]), toes = Ease(.030, .044, p[2]) * Ease(.030, .016, p[1]); var c = Mix(coat, pale, Math.Max(Math.Max(chest, belly), toes * .9));
                double a = Math.Atan2(p[0], -(p[2] + .010)), along = p[1] + .018 * Math.Cos(a * 2) - .004 * Math.Sin(x * 190), band = Ease(.05, .75, Math.Sin(along * 300 + .7)) * Ease(.95, .30, n[2]), spine = Ease(.0095, .0045, x) * Ease(.1, -.35, n[2]), hip = Ease(.0, .7, Math.Sin(Math.Sqrt((p[1] - .040) * (p[1] - .040) + (p[2] + .006) * (p[2] + .006)) * 420 + 1.1)) * Ease(.028, .036, x) * Ease(.075, .060, p[1]);
                return Mix(c, dim, much * Math.Max(spine, Math.Max(band * Ease(.072, .084, p[1]), hip) * (1 - chest)) * (1 - toes));
            };
        }
        public static void PussBody(Sculpt m, int kind, double cell = .0058)
        {
            var field = PussTrunk(); Flesh(m, field, C(-.082, -.006, -.092), C(.082, .178, .074), cell, PussBodycoat(kind), (p, n) => Open(field, p, n, .024, .62)); for (int k = 0; k < m.Count; k++) if (m.Pos[k * 3 + 1] < .0010) m.Pos[k * 3 + 1] = 0; foreach (int s in new[] { -1, 1 }) PussToes(m, field, s * .0415, .0530, .0124, kind);
        }
        // dark lines between the toes, rosy pads would lie below
        static void PussToes(Sculpt m, Func<double, double, double, double> field, double x, double z, double r, int kind, double y = 0) { var line = Lit(PussDim(kind), .7); foreach (int t in new[] { -1, 1 }) { var at = new double[4][]; for (int k = 0; k < 4; k++) at[k] = Skin(field, C(x + t * .0046, y + r * .72, z), C(t * .10, 1.15 - .52 * k, .50 + .30 * k)); at[3][1] = Math.Max(at[3][1], y + .0012); m.Stick(at, new[] { .0004, .0009, .0010, .0005 }, line, q => 1, 5); } }

        // ---- a foreleg from its shoulder (PUSSARM) down to the paw; the same for both sides
        internal static Func<double, double, double, double> PussFore() { var leg = Sinews(C2(0, .0020, -.0060, .0170), C2(0, -.0260, .0080, .0156), C2(-.0008, -.0560, .0170, .0124), C2(-.0010, -.0760, .0190, .0122), C2(-.0010, -.0800, .0280, .0128)); return (x, y, z) => Math.Max(Far(leg, x, y, z, .010), -(y + .0900)); }
        public static void PussLeg(Sculpt m, int kind, double cell = .0050)
        {
            double[] coat = PussBase(kind), dim = PussDim(kind), pale = PussPale(kind); double much = PussBand(kind); var field = PussFore(); Flesh(m, field, C(-.026, -.096, -.032), C(.026, .030, .048), cell, (p, n) => Mix(Mix(coat, pale, Math.Max(Ease(-.060, -.074, p[1]), .55 * Ease(-.040, .010, p[1]) * Ease(0, .8, n[2]))), dim, much * .8 * Ease(.25, .85, Math.Sin(p[1] * 340 + 1.0)) * Ease(-.066, -.056, p[1]) * Ease(.004, -.006, p[1])), (p, n) => Open(field, p, n, .010, .80)); PussToes(m, field, -.0010, .0280, .0128, kind, -PUSSARM[1]);
        }

        // ---- the head about the place where it turns on the neck
        internal static Func<double, double, double, double> PussSkull()
        {
            Sinew neck = new Sinew(0, -.0120, -.0060, .0270, 0, .0140, .0100, .0320), skull = new Sinew(0, .0400, .0060, .0415, 0, .0370, .0240, .0415), cheek = new Sinew(.0210, .0220, .0210, .0280, .0180, .0180, .0360, .0225), bridge = new Sinew(0, .0350, .0420, .0220, 0, .0235, .0590, .0108), pad = new Sinew(.0068, .0140, .0560, .0124, .0084, .0138, .0585, .0116), chin = new Sinew(0, .0040, .0500, .0098, 0, .0046, .0540, .0086), brow = new Sinew(.0170, .0570, .0380, .0120, .0300, .0530, .0270, .0110);
            return (x, y, z) => { x = Math.Abs(x); double h = Melted(Melted(skull.Far(x, y, z), cheek.Far(x, y, z), .022), bridge.Far(x, y, z), .016); h = Melted(h, brow.Far(x, y, z), .014); h = Melted(h, Math.Min(pad.Far(x, y, z), chin.Far(x, y, z)), .007); return Melted(h, neck.Far(x, y, z), .018); };
        }
        static Func<double[], double[], double[]> PussHeadcoat(int kind)
        {
            double[] coat = PussBase(kind), dim = PussDim(kind), pale = PussPale(kind); double much = PussBand(kind); return (p, n) =>
            {
                double x = Math.Abs(p[0]), front = p[2] - .10 * (p[1] - .020), muzzle = Math.Max(Ease(.046, .056, front) * Ease(.040, .028, p[1]), Ease(.25, .8, -n[1]) * Ease(.020, .036, p[2])), round = Ease(.0200, .0160, Math.Sqrt((x - .0188) * (x - .0188) + (p[1] - .0385) * (p[1] - .0385))) * Ease(.030, .044, p[2]); var c = Mix(coat, pale, Math.Max(muzzle, .72 * round));
                double brows = Ease(.050, .058, p[1]) * Ease(.05, .6, Math.Cos(x * 430)) * Ease(-.020, .010, p[2]), sides = Ease(.028, .034, x) * Ease(.052, .040, p[2]) * Ease(-.2, .8, Math.Sin((p[1] + .30 * p[2]) * 300 + 1.6)) * Ease(.004, .012, p[1]), back = Ease(.004, -.012, p[2]) * Ease(.2, .8, Math.Cos(x * 300)) * .8; return Mix(c, dim, much * Math.Max(Math.Max(brows, back), sides) * (1 - muzzle) * (1 - .6 * round));
            };
        }
        public static void PussHead(Sculpt m, int kind, double cell = .0046)
        {
            var field = PussSkull(); Flesh(m, field, C(-.060, -.042, -.044), C(.060, .096, .080), cell, PussHeadcoat(kind), (p, n) => Open(field, p, n, .014, .76));
        }
        // the rest of the face, on which no fur grows: nose, lips, whiskers, the dark corners of the eyes
        public static void PussFace(Sculpt m, int kind)
        {
            var field = PussSkull(); double[] line = kind == 2 ? C(.010, .008, .008) : Mix(PussDim(kind), C(.12, .06, .05), .6), rose = kind is 2 or 4 ? C(.240, .090, .080) : C(.800, .300, .290); var at = Skin(field, C(0, .0220, .0480), C(0, .02, 1));
            Orb(m, C(0, at[1] + .0004, at[2] - .0002), .0066, .0044, .0036, y => Lit(rose, .95 + .25 * y), 14, 8); foreach (int s in new[] { -1, 1 }) { Ball(m, s * .0030, at[1] - .0010, at[2] + .0026, .0013, .0008, .0008, Lit(rose, .35)); Orb(m, C(s * .0016, at[1] - .0030, at[2] - .0004), .0030, .0026, .0026, y => Lit(rose, .9), 9, 6); }
            m.Stick(new[] { C(0, at[1] - .0050, at[2] + .0016), Skin(field, C(0, at[1] - .0095, .050), C(0, 0, 1)) }, new[] { .0006, .0008 }, line, t => 1, 5); foreach (int s in new[] { -1, 1 })
            {
                var lip = new double[7][]; for (int k = 0; k < 7; k++) { double t = k / 6.0; lip[k] = Skin(field, C(s * (.0002 + .0150 * t), at[1] - .0095 - .0034 * Math.Sin(Math.PI * Math.Min(1, t * 1.25)) + .0022 * t * t, .0450), C(s * .34 * t, 0, 1)); } m.Stick(lip, new[] { .0007, .0008, .0008, .0008, .0007, .0006, .0003 }, line, t => 1, 5);
                for (int k = 0; k < 5; k++) { double y = .0178 - .0026 * k, x = .0120 + .0008 * (k % 2), long1 = .050 - .0026 * Math.Abs(k - 2); var root = Skin(field, C(x * s, y, .0480), C(s * .5, 0, 1)); m.Stick(new[] { root, C(root[0] + s * long1 * .34, root[1] + .0036 - .0010 * k, root[2] + .0052), C(root[0] + s * long1 * .70, root[1] + .0044 - .0030 * k, root[2] + .0036), C(root[0] + s * long1, root[1] + .0026 - .0052 * k, root[2] - .0030) }, new[] { .00048, .00040, .00030, .00014 }, kind == 3 ? C(.80, .78, .74) : C(.96, .95, .92), t => 1, 4); if (k < 3) Ball(m, root[0], root[1], root[2], .0007, .0007, .0005, line); }
            }
        }
        // an eye about its middle, looking along +z: the ball with its iris, without the pupil, which grows and shrinks
        public static void PussEye(Sculpt m, int kind)
        {
            double[] iris = PussIris(kind), rim = Lit(iris, .32), deep = Lit(iris, .78), glow = Mix(iris, C(1, .98, .80), .35); const int U = 14, A = 28; int first = m.Count; for (int i = 0; i <= U; i++) for (int k = 0; k < A; k++) { double a = .62 * Math.PI * i / U, b = 2 * Math.PI * k / A, x = Math.Sin(a) * Math.Sin(b), y = Math.Sin(a) * Math.Cos(b), z = Math.Cos(a), r = a / .90; double[] c = r > 1 ? C(.020, .014, .012) : Mix(Mix(glow, deep, Ease(.15, .75, r) * (.55 + .45 * y / Math.Max(.05, Math.Sin(a)))), rim, Ease(.80, .98, r)); c = Lit(c, 1 + .10 * Math.Sin(b * 17 + 3 * Math.Sin(b * 5)) * Ease(.2, .5, r) * Ease(1, .8, r)); m.Corner(C(x * PUSSBALL, y * PUSSBALL, z * PUSSBALL), C(x, y, z), c); } for (int i = 0; i < U; i++) for (int k = 0; k < A; k++) { int p = first + i * A + k, q = first + i * A + (k + 1) % A; if (i > 0) m.Face(p, q, q + A); m.Face(p, q + A, p + A); }
        }
        // the pupil, a slit of the ball's own shape: as wide as its height; the eye narrows it. And the two lights in the eye
        public static void PussPupil(Sculpt m) { const int U = 5, A = 20; int first = m.Count; for (int i = 0; i <= U; i++) for (int k = 0; k < A; k++) { double a = .70 * i / U, b = 2 * Math.PI * k / A, x = Math.Sin(a) * Math.Sin(b), y = Math.Sin(a) * Math.Cos(b), z = Math.Cos(a), r = PUSSBALL * 1.022; m.Corner(C(x * r, y * r, z * r), C(x, y, z), C(.010, .008, .010)); } for (int i = 0; i < U; i++) for (int k = 0; k < A; k++) { int p = first + i * A + k, q = first + i * A + (k + 1) % A; if (i > 0) m.Face(p, q, q + A); m.Face(p, q + A, p + A); } }
        public static void PussGlint(Sculpt m) { foreach (var (x, y, r) in new[] { (.0042, .0058, .0026), (-.0036, -.0044, .0012) }) { double z = Math.Sqrt(PUSSBALL * PUSSBALL - x * x - y * y); Orb(m, C(x, y, z - .0002), r, r, r * .42, q => C(.98, .98, .96), 12, 6); } }
        // an upper lid about the middle of the eye: half a shell, its edge (dark) lies level and looks to +z when it is half shut; turned up it goes into the brow
        public static void PussLid(Sculpt m, int kind, bool lower)
        {
            double[] skin = Mix(PussBase(kind), kind is 2 or 3 ? PussPale(kind) : PussPale(kind), .45), line = C(.030, .018, .016); const int U = 9, A = 18; int first = m.Count; double R = PUSSBALL * (lower ? 1.025 : 1.055), full = lower ? .62 : 1.60; for (int i = 0; i <= U; i++) for (int k = 0; k <= A; k++) { double up = full * i / U * (lower ? -1 : 1), b = Math.PI * (k / (double)A - .5), x = Math.Sin(b), q = Math.Cos(b), y = q * Math.Sin(up), z = q * Math.Cos(up); m.Corner(C(x * R, y * R, z * R), C(x, y, z), Mix(line, skin, Ease(.02, .16, i / (double)U))); } for (int i = 0; i < U; i++) for (int k = 0; k < A; k++) { int p = first + i * (A + 1) + k; m.Face(p, p + 1, p + A + 2); m.Face(p, p + A + 2, p + A + 1); }
            var arc = new double[A + 1][]; var wide = new double[A + 1]; for (int k = 0; k <= A; k++) { double b = Math.PI * (k / (double)A - .5); arc[k] = C(Math.Sin(b) * R, 0, Math.Cos(b) * R); wide[k] = .00035 + .00085 * Math.Cos(b); } m.Stick(arc, wide, line, t => 1, 6);
        }
        // an ear about its root, s: −1 the right one. A leaf of fur, hollow and rosy inside, with a few long hairs
        public static void PussEar(Sculpt m, int kind, int s)
        {
            double[] coat = PussBase(kind), dim = PussDim(kind), rose = kind == 2 ? C(.240, .120, .110) : C(.850, .450, .400), pale = PussPale(kind); const int V = 10, A = 12; var up = Sculpt.Unit(C(.34 * s, 1, -.04)); var front = Sculpt.Unit(C(.26 * s, .04, 1)); var side = Rounding.Cross(up, front); side = Sculpt.Unit(side); front = Rounding.Cross(side, up); double long1 = .0470, wide = .0225;
            double[] At(double v, double w, double deep) { double half = wide * (v < .18 ? .86 + .14 * Math.Sin(v / .18 * Math.PI / 2) : Math.Pow(Math.Max(0, 1 - (v - .18) / .82), .78)), bow = Math.Cos(w * Math.PI / 2), x = half * Math.Sin(w * 1.15) / Math.Sin(1.15), z = -.0125 * bow * (1 - .5 * v) + deep * (1 - .8 * v) - .0040 * v * v; double y = long1 * v; return C(side[0] * x + up[0] * y + front[0] * z, side[1] * x + up[1] * y + front[1] * z, side[2] * x + up[2] * y + front[2] * z); }
            for (int face = 0; face < 2; face++) { int first = m.Count; for (int i = 0; i <= V; i++) for (int k = 0; k <= A; k++) { double v = .97 * i / V, w = k / (A / 2.0) - 1; var p = At(v, w, face == 0 ? 0 : .0030 * Math.Cos(w * Math.PI / 2)); double e = .01; double[] a = Sculpt.Less(At(v, Math.Min(1, w + e), 0), At(v, Math.Max(-1, w - e), 0)), b = Sculpt.Less(At(Math.Min(.99, v + e), w, 0), At(Math.Max(0, v - e), w, 0)); var n = Rounding.Cross(a, b); double l = Math.Sqrt(Rounding.Dot(n, n)); n = l < 1e-12 ? front : C(n[0] / l, n[1] / l, n[2] / l); if (Rounding.Dot(n, front) > 0 != (face == 1)) n = C(-n[0], -n[1], -n[2]); m.Corner(p, n, face == 0 ? Mix(coat, dim, PussBand(kind) * (.35 + .5 * Ease(.55, 1, v))) : Mix(rose, Mix(coat, pale, .5), Math.Max(Ease(.62, .95, Math.Abs(w)), Ease(.72, .98, v)))); } for (int i = 0; i < V; i++) for (int k = 0; k < A; k++) { int p = first + i * (A + 1) + k; m.Face(p, p + 1, p + A + 2); m.Face(p, p + A + 2, p + A + 1); } }
            for (int k = 0; k < 15; k++) { double q = k / 14.0, root = .04 + .44 * q, w = -s * (.86 - .22 * q * q), h = root + .24 + .20 * Sculpt.Dice(k, 981), over = .55 + .55 * Sculpt.Dice(k, 982); double[] a = At(root, w, .0032), b = At(root + (h - root) * .55, w + s * over * .55, .0095 - .003 * q), c = At(Math.Min(.90, h), w + s * over, .0105 - .004 * q); m.Stick(new[] { a, b, c }, new[] { .00070, .00055, .00012 }, Mix(Mix(pale, C(1, 1, 1), .35), rose, .18 * Sculpt.Dice(k, 983)), t => 1, 4); }
        }
        // the tail along these places, as thick as it is there; its rings
        public static void PussTail(Sculpt m, int kind, IList<double[]> at)
        {
            double[] coat = PussBase(kind), dim = PussDim(kind), pale = PussPale(kind); int n = at.Count; var wide = new double[n]; for (int k = 0; k < n; k++) { double t = k / (n - 1.0); wide[k] = .0118 - .0022 * t - (t > .93 ? .0052 * (t - .93) / .07 : 0); } int from = m.Count; m.Stick(at, wide, C(1, 1, 1), t => 1, 14); int ring = Math.Max(1, (m.Count - from) / n);
            for (int k = from; k < m.Count; k++) { double best = 1e9, t = 0; for (int q = 0; q < n; q++) { double x = m.Pos[k * 3] - at[q][0], y = m.Pos[k * 3 + 1] - at[q][1], z = m.Pos[k * 3 + 2] - at[q][2], d = x * x + y * y + z * z; if (d < best) { best = d; t = q / (n - 1.0); } } var c = Mix(coat, dim, PussBand(kind) * Math.Max(Ease(.0, .6, Math.Sin(t * 44)), Ease(.86, .92, t))); if (kind is 3 or 5) c = Mix(c, pale, .3); for (int q = 0; q < 3; q++) m.Col[k * 3 + q] = c[q]; }
        }
        // where it lies, from its root behind round the left side to before the paws; sway: how far its tip is lifted
        public static double[][] PussCurl(double sway, double lift = 0) { const int N = 22; var r = new double[N][]; for (int k = 0; k < N; k++) { double t = k / (N - 1.0), a = -2.75 + 3.55 * t, R = .0790 - .0080 * Math.Sin(t * Math.PI) + .0020 * t, end = Ease(.62, 1, t); r[k] = C(R * Math.Cos(a) * .92 - .012 * end, .0125 + lift * end * end + .012 * (1 - Ease(0, .18, t)), .0020 - R * Math.Sin(a) * -1 * .98 + sway * end * .030); } return r; }

        // ---- the collar with what hangs on it, about the place where the head turns; white where it takes its dye
        public static double[] Pussneck(double a) => Skin(PussTrunk(), C(0, NECKY - .0120 * Math.Cos(a), .0120), C(Math.Sin(a), -.10 * Math.Cos(a), Math.Cos(a))); public const double NECKY = .1330;      // the place on the skin where the collar lies, at this angle from the front
        public static void PussCollar(Sculpt m) { const int A = 40; var at = new double[A + 1][]; for (int k = 0; k <= A; k++) { double a = 2 * Math.PI * k / A; var p = Pussneck(a); at[k] = C(p[0] + .0030 * Math.Sin(a), p[1], p[2] + .0030 * Math.Cos(a)); } m.Stick(at, Even(A + 1, .0034), C(.95, .95, .95), t => 1, 8); }
        // the same collar for the small cat of the map (Herds.Cat): its place at the throat, and the ring
        public static double[] Pussthroat(double a) { double co = Math.Cos(a), si = Math.Sin(a); var p = Skin(CatField(), C(0, .1120, .0420), Sculpt.Unit(C(si, -.40 * co, .92 * co))); return C(p[0] + .0014 * si, p[1] - .0006 * co, p[2] + .0012 * co); }
        public static void PussRing(Sculpt m) { const int A = 24; var at = new double[A + 1][]; for (int k = 0; k <= A; k++) at[k] = Pussthroat(2 * Math.PI * k / A); m.Stick(at, Even(A + 1, .0046), C(.95, .95, .95), t => 1, 6); }
        public static readonly double[] CHARMAT = { 0, .1180, .0610 };      // where it hangs on the collar
        // what hangs there, about that place: a bell, a bow, a fish, a heart; the bow and the heart take the dye of the collar
        public static void PussCharm(Sculpt m, int kind)
        {
            double[] gold = C(.900, .620, .130), dark = C(.16, .10, .03), white = C(.95, .95, .95); if (kind != 1) m.Stick(new[] { C(0, .0030, -.0010), C(0, .0000, .0016), C(0, -.0030, .0010) }, Even(3, .0008), gold, t => 1, 6); switch (kind)
            {
                case 0: Turn(m, new double[,] { { .0006, -.0150 }, { .0042, -.0140 }, { .0062, -.0105 }, { .0066, -.0082 }, { .0062, -.0060 }, { .0042, -.0032 }, { .0006, -.0022 } }, 16, (k, w) => Lit(gold, k == 3 ? 1.15 : 1)); m.Stick(new[] { C(0, -.0098, .0060), C(0, -.0138, .0042) }, Even(2, .0009), dark, t => 1, 5); Ball(m, 0, -.0096, .0060, .0015, .0015, .0010, dark); break;
                case 1: foreach (int s in new[] { -1, 1 }) { for (int e = 0; e < 2; e++) { var at = new double[9][]; for (int k = 0; k < 9; k++) { double a = Math.PI * 2 * k / 8; at[k] = C(s * (.0065 - .0065 * Math.Cos(a)) * 1.25, .0052 * Math.Sin(a) * (e == 0 ? 1 : .55) + .0008, .0012 * (e == 0 ? 1 : 2) + .0010 * Math.Sin(a * .5)); } m.Stick(at, Even(9, e == 0 ? .0016 : .0013), e == 0 ? white : Lit(white, .8), t => 1, 6); } m.Stick(new[] { C(s * .0010, -.0008, .0010), C(s * .0046, -.0070, .0022), C(s * .0066, -.0128, .0016) }, new[] { .0014, .0022, .0026 }, Lit(white, .94), t => 1, 6); } Ball(m, 0, 0, .0022, .0030, .0030, .0024, white); break;
                case 2: { var skin = C(.300, .620, .760); Orb(m, C(0, -.0100, .0006), .0052, .0086, .0026, y => Mix(skin, C(.92, .95, .95), .35 - .35 * y), 14, 10); foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(0, -.0178, .0004), C(s * .0034, -.0216, .0004), C(s * .0046, -.0238, .0004) }, new[] { .0014, .0018, .0006 }, Lit(skin, .8), t => 1, 6); } Ball(m, 0, -.0058, .0029, .0010, .0010, .0006, dark); break; }
                default: { var at = new double[25][]; for (int k = 0; k < 25; k++) { double a = Math.PI * 2 * k / 24, q = .00046; at[k] = C(q * 16 * Math.Pow(Math.Sin(a), 3), -.0098 + q * (13 * Math.Cos(a) - 5 * Math.Cos(2 * a) - 2 * Math.Cos(3 * a) - Math.Cos(4 * a)), .0006); } m.Stick(at, Even(25, .0013), white, t => 1, 6); int first = m.Count; foreach (int f in new[] { 1, -1 }) { int mid = m.Count; m.Corner(C(0, -.0094, .0006 + f * .0022), C(0, 0, f), white); for (int k = 0; k < 24; k++) m.Corner(C(at[k][0], at[k][1], .0006 + f * .0008), C(0, 0, f), white); for (int k = 0; k < 24; k++) m.Face(mid, mid + 1 + k, mid + 1 + (k + 1) % 24); } break; }
            }
        }
        // a little round mat, plaited and sewn together in rounds
        public static void PussMat(Sculpt m)
        {
            double[][] dye = { C(.060, .290, .285), C(.800, .700, .520), C(.560, .150, .070), C(.800, .700, .520), C(.700, .380, .060), C(.060, .290, .285) }; const int ROUNDS = 12; Orb(m, C(0, .0035, 0), .0100, .0042, .0100, y => dye[2], 12, 6); for (int r = 1; r < ROUNDS; r++)
            {
                double R = .0130 * r, wide = .0074; int n = Math.Max(14, (int)(R * 330)); var at = new double[n + 1][]; for (int k = 0; k <= n; k++) { double a = 2 * Math.PI * k / n; at[k] = C(R * Math.Sin(a), .0032 + .0008 * Math.Sin(a * 3 + r * 1.7) * r / ROUNDS, R * Math.Cos(a)); } int from = m.Count; m.Stick(at, Even(n + 1, wide), C(1, 1, 1), t => 1, 7); double[] own = dye[r % dye.Length], next = dye[(r + 1) % dye.Length];
                for (int k = from; k < m.Count; k++) { double x = m.Pos[k * 3], z = m.Pos[k * 3 + 2], y = m.Pos[k * 3 + 1] - .0032, a = Math.Atan2(x, z), deep = Math.Sin(a * n * .5 + (Math.Sqrt(x * x + z * z) - R) * 420); var c = Lit(Mix(own, next, .5 * Ease(.45, .8, deep)), .80 + .20 * Math.Abs(Math.Cos(a * n * .5))); for (int q = 0; q < 3; q++) m.Col[k * 3 + q] = c[q]; m.Pos[k * 3 + 1] = Math.Max(.0002, .0032 + y * .52); }
            }
        }
        // for «Занятия»: a cat in the grass
        public static void Toycat(Sculpt m) { Toylawn(m, 1275); Toy(m, "own_ps_cat0", C(0, .004, -.04), 3.1, .50, 0, 0); }
        // the whole cat, for shelves and lists, at rest; half shut: how far the eyes are closed
        public static void PussWhole(Sculpt m, int kind, double shut = .25) { PussBody(m, kind, .0066); foreach (int s in new[] { -1, 1 }) Ornaments.Put(m, q => PussLeg(q, kind, .0058), C(PUSSARM[0] * s, PUSSARM[1], PUSSARM[2]), 1); PussTail(m, kind, PussCurl(0)); Posed(m, PUSSNECK, C(0, 1, 0), C(0, 0, 1), q => PussHeadset(q, kind, shut)); }
        static void PussHeadset(Sculpt m, int kind, double shut)
        {
            PussHead(m, kind, .0052); PussFace(m, kind); foreach (int s in new[] { -1, 1 }) { Ornaments.Put(m, q => PussEar(q, kind, s), C(PUSSEAR[0] * s, PUSSEAR[1], PUSSEAR[2]), 1); var look = PussLook(s); var side = Sculpt.Unit(Rounding.Cross(C(0, 1, 0), look)); var up = Rounding.Cross(look, side); var at = C(PUSSEYE[0] * s, PUSSEYE[1], PUSSEYE[2]); Posed(m, at, up, look, q => { PussEye(q, kind); int f = q.Count; PussPupil(q); for (int k = f; k < q.Count; k++) q.Pos[k * 3] *= .45; PussGlint(q); }); double o = .95 * (1 - shut); Posed(m, at, Tilted(up, look, o), Tilted(look, up, -o), q => PussLid(q, kind, false)); double l = .62 - .25 * shut; Posed(m, at, Tilted(up, look, -l), Tilted(look, up, l), q => PussLid(q, kind, true)); }
        }
        static double[] Tilted(double[] a, double[] b, double w) { double c = Math.Cos(w), s = Math.Sin(w); return C(a[0] * c - b[0] * s, a[1] * c - b[1] * s, a[2] * c - b[2] * s); }
    }
}
