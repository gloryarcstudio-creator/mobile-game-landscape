// Step U1276: a dog of the village from close by, with whom one plays (Core/Woofing). One skin over trunk, neck and legs, with bones in it, so that it can sit, lie, run and roll over (Woofpose, Woofbones); the head with its jaw, its ears and eyelids are pieces
// of their own about the place where they turn. Wooffur says how long the fur is where (Runtime/FurView grows it). The six coats are those of the dogs on the map (Dogs.COL): each has markings of its own, one has pricked ears.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const int WOOFS = 6; public const double WOOFBALL = .0142; public static readonly double[] WOOFEYE = { .0214, .0335, .0452 }, WOOFJAW = { 0, -.0010, .0240 }, WOOFEAR = { .0330, .0620, -.0020 };      // on the head: an eye, where the jaw turns, an ear
        // the joints as it stands, of the left side (+x): a foreleg and a hind leg: shoulder or hip, elbow or knee, wrist or hock, the ball of the paw
        internal static readonly double[][] WOOFFORE = { new[] { .0300, .1600, .0800 }, new[] { .0360, .1080, .0560 }, new[] { .0360, .0430, .0660 }, new[] { .0360, .0150, .0800 } }, WOOFHIND = { new[] { .0290, .1620, -.0760 }, new[] { .0390, .1060, -.0480 }, new[] { .0370, .0560, -.1000 }, new[] { .0370, .0150, -.0840 } };
        internal static readonly double[] WOOFHIP = { 0, .1700, -.0700 }, WOOFCHEST = { 0, .1720, .0300 }, WOOFNAPE = { 0, .1850, .0720 }, WOOFPOLL = { 0, .2350, .1060 }, WOOFRUMP = { 0, .1860, -.1080 };      // pelvis, chest, where the neck begins, where the head turns on it, the root of the tail

        // ---- the coats: 0 golden, 1 black and tan, 2 white with patches, 3 grey like a wolf, 4 brown and white, 5 cream
        static double[] WoofBase(int k) => k switch { 0 => C(.760, .410, .130), 1 => C(.050, .044, .044), 2 => C(.900, .875, .825), 3 => C(.360, .365, .385), 4 => C(.390, .180, .066), _ => C(.840, .660, .410) };
        static double[] WoofDim(int k) => k switch { 0 => C(.560, .255, .066), 1 => C(.024, .021, .022), 2 => C(.370, .165, .060), 3 => C(.105, .108, .122), 4 => C(.210, .086, .030), _ => C(.640, .420, .200) };
        static double[] WoofPale(int k) => k switch { 0 => C(.910, .730, .460), 1 => C(.640, .290, .075), 2 => C(.945, .930, .900), 3 => C(.900, .895, .880), 4 => C(.930, .900, .850), _ => C(.940, .860, .700) };
        static double[] WoofIris(int k) => k switch { 0 => C(.300, .130, .030), 1 => C(.330, .140, .030), 2 => C(.250, .110, .030), 3 => C(.160, .430, .740), 4 => C(.420, .200, .040), _ => C(.240, .100, .025) };
        public static bool Pricked(int k) => k == 3;      // its ears stand
        static double Round1(double x, double y, double z, double a, double b, double c) => Math.Sqrt((x - a) * (x - a) + (y - b) * (y - b) + (z - c) * (z - c));

        // ---- trunk, neck and legs as it stands
        static Sinew[] WoofTorso() => Sinews(C2(0, .1640, -.0820, .0440), C2(0, .1660, -.0400, .0440), C2(0, .1640, .0060, .0490), C2(0, .1640, .0420, .0520), C2(0, .1680, .0680, .0470));
        static Sinew WoofNeck() => new Sinew(0, .1860, .0740, .0400, 0, .2380, .1060, .0350);
        static Sinew[] WoofFore(int s) => Sinews(C2(.0300 * s, .1560, .0780, .0300), C2(.0355 * s, .1080, .0580, .0200), C2(.0360 * s, .0780, .0610, .0166), C2(.0360 * s, .0430, .0660, .0142), C2(.0360 * s, .0170, .0760, .0148)); static Sinew WoofForepaw(int s) => new Sinew(.0360 * s, .0140, .0780, .0150, .0365 * s, .0118, .0900, .0126);
        static Sinew[] WoofHindleg(int s) => Sinews(C2(.0270 * s, .1540, -.0760, .0400), C2(.0370 * s, .1120, -.0560, .0270), C2(.0385 * s, .0860, -.0720, .0180), C2(.0370 * s, .0560, -.0990, .0128), C2(.0370 * s, .0180, -.0880, .0138)); static Sinew WoofHindpaw(int s) => new Sinew(.0370 * s, .0140, -.0860, .0146, .0375 * s, .0116, -.0740, .0124);
        internal static Func<double, double, double, double> WoofHide()
        {
            Sinew[] torso = WoofTorso(), fore = WoofFore(1), hind = WoofHindleg(1); Sinew neck = WoofNeck(), fp = WoofForepaw(1), hp = WoofHindpaw(1), breast = new Sinew(0, .1420, .0700, .0330, 0, .1760, .0860, .0320);
            return (x, y, z) => { x = Math.Abs(x); double d = Melted(Far(torso, x, y, z, .030), Melted(neck.Far(x, y, z), breast.Far(x, y, z), .020), .024), a = Melted(Far(fore, x, y, z, .010), fp.Far(x, y, z), .008), b = Melted(Far(hind, x, y, z, .012), hp.Far(x, y, z), .008); return Math.Max(Melted(Melted(d, a, .016), b, .018), -y); };
        }
        static Func<double[], double[], double[]> WoofHidecoat(int kind)
        {
            double[] coat = WoofBase(kind), dim = WoofDim(kind), pale = WoofPale(kind); return (p, n) =>
            {
                double x = Math.Abs(p[0]), y = p[1], z = p[2], belly = Ease(.25, .75, -n[1]) * Ease(.090, .110, y), chest = Ease(.25, .75, n[2]) * Ease(.040, .070, z) * Ease(.034, .020, x), socks = Ease(.062, .046, y + .006 * Math.Sin(p[0] * 260 + z * 120)), back = Ease(.25, .80, n[1] + .12 * Math.Sin(z * 90 + p[0] * 60)) * Ease(.150, .175, y); switch (kind)
                {
                    case 0: return Mix(Mix(coat, pale, Math.Max(Math.Max(belly, chest) * .85, .5 * Ease(-.3, -.9, n[2]) * Ease(-.060, -.090, z) * Ease(.150, .120, y))), dim, .55 * back);
                    case 1: { double star = Ease(.030, .016, Round1(x, y, z, 0, .150, .112)), tan = Math.Max(socks * Ease(.060, .030, y), Ease(.014, .008, Round1(x, y, z, .020, .150, .108) - .006)); return Mix(Mix(coat, pale, tan), C(.90, .88, .84), star); }
                    case 2: { double saddle = Ease(.014, .004, Round1(p[0] * .8, y, z * .72, .034, .190, -.020) - .044 + .006 * Math.Sin(z * 170) + .004 * Math.Sin(p[0] * 210)), rump = Ease(.012, .004, Round1(p[0], y, z, -.020, .192, -.108) - .034 + .005 * Math.Sin(y * 190)); return Mix(coat, dim, Math.Max(saddle, rump)); }
                    case 3: { double low = Math.Max(Math.Max(belly, chest), Ease(.120, .085, y + .010 * Math.Sin(z * 60))); return Mix(Mix(coat, dim, .85 * back + .25 * Ease(0, .6, n[1])), pale, low); }
                    case 4: { double bib = Math.Max(Ease(.10, .55, n[2]) * Ease(.040, .060, z) * Ease(.036, .026, x + .006 * Math.Sin(y * 130)), Math.Max(belly * .9, socks)); return Mix(Mix(coat, dim, .55 * back), pale, bib); }
                    default: return Mix(Mix(coat, pale, Math.Max(belly, chest * .9)), dim, .30 * back);
                }
            };
        }

        // ---- the bones in the skin: 0 pelvis, 1 chest, 2 neck, then for each leg (left and right foreleg, left and right hind leg) its four parts
        public const int WOOFBONES = 19; static Sinew[][] woofLimbs; static readonly object WOOFLOCK = new object();
        static Sinew[][] WoofLimbs()
        {
            lock (WOOFLOCK) { if (woofLimbs != null) return woofLimbs; var all = new Sinew[WOOFBONES][]; all[0] = Sinews(C2(0, .1640, -.0820, .0440), C2(0, .1655, -.0360, .0440)); all[1] = Sinews(C2(0, .1650, -.0120, .0470), C2(0, .1640, .0420, .0520), C2(0, .1680, .0680, .0470)); all[2] = new[] { new Sinew(0, .1980, .0840, .0370, 0, .2380, .1060, .0350) }; for (int leg = 0; leg < 4; leg++) { int s = leg % 2 == 0 ? 1 : -1; var j = leg < 2 ? WOOFFORE : WOOFHIND; double[] r = leg < 2 ? new[] { .0270, .0185, .0148, .0148 } : new[] { .0370, .0230, .0130, .0140 }; for (int k = 0; k < 3; k++) all[3 + leg * 4 + k] = new[] { new Sinew(j[k][0] * s, j[k][1], j[k][2], r[k], j[k + 1][0] * s, j[k + 1][1] + (k == 2 ? .006 : 0), j[k + 1][2], r[k + 1]) }; all[6 + leg * 4] = new[] { leg < 2 ? WoofForepaw(s) : WoofHindpaw(s) }; } return woofLimbs = all; }
        }
        // for each corner four bones and how much of each
        static void Woofweights(Sculpt m, out int[] bone, out double[] much)
        {
            var limbs = WoofLimbs(); int n = m.Count; bone = new int[n * 4]; much = new double[n * 4]; var d = new double[WOOFBONES]; for (int k = 0; k < n; k++)
            {
                double x = m.Pos[k * 3], y = m.Pos[k * 3 + 1], z = m.Pos[k * 3 + 2], least = 9; for (int b = 0; b < WOOFBONES; b++) { d[b] = 9; if (b > 2) { int leg = (b - 3) / 4; if (leg % 2 == 0 != x > 0 || leg < 2 != z > -.005) continue; } foreach (var s in limbs[b]) d[b] = Math.Min(d[b], s.Far(x, y, z)); least = Math.Min(least, d[b]); }
                double sum = 0; for (int q = 0; q < 4; q++) { int best = 0; double most = -1; for (int b = 0; b < WOOFBONES; b++) { if (d[b] > 8) continue; double soft = b < 3 ? .0100 : .0062, w = Math.Exp(-(d[b] - least) / soft); if (w > most) { most = w; best = b; } } if (most < 0) { bone[k * 4 + q] = 0; continue; } if (most < .02) most = 0; bone[k * 4 + q] = best; much[k * 4 + q] = most; sum += most; d[best] = 9; }
                for (int q = 0; q < 4; q++) much[k * 4 + q] /= sum;
            }
        }

        // ---- the head about the place where it turns on the neck
        internal static Func<double, double, double, double> WoofSkull()
        {
            Sinew neck = new Sinew(0, -.0180, -.0140, .0320, 0, .0140, .0020, .0370), skull = new Sinew(0, .0380, -.0060, .0430, 0, .0350, .0140, .0425), cheek = new Sinew(.0200, .0160, .0160, .0300, .0150, .0100, .0400, .0205), muzzle = new Sinew(0, .0190, .0420, .0235, 0, .0140, .0720, .0172), flew = new Sinew(.0075, .0040, .0500, .0140, .0088, .0052, .0740, .0128), brow = new Sinew(.0160, .0520, .0340, .0118, .0270, .0480, .0250, .0110);
            return (x, y, z) => { x = Math.Abs(x); double h = Melted(Melted(skull.Far(x, y, z), cheek.Far(x, y, z), .024), muzzle.Far(x, y, z), .016); h = Melted(h, brow.Far(x, y, z), .012); h = Melted(h, flew.Far(x, y, z), .009); return Melted(h, neck.Far(x, y, z), .020); };
        }
        internal static Func<double, double, double, double> WoofChin() { Sinew a = new Sinew(0, .0000, .0060, .0150, 0, -.0060, .0360, .0125), b = new Sinew(0, -.0060, .0360, .0125, 0, -.0070, .0480, .0108); return (x, y, z) => Math.Max(Melted(a.Far(x, y, z), b.Far(x, y, z), .006), y - .0020 - .05 * z); }      // the jaw, about the place where it turns
        static Func<double[], double[], double[]> WoofHeadcoat(int kind)
        {
            double[] coat = WoofBase(kind), dim = WoofDim(kind), pale = WoofPale(kind), gum = C(.240, .060, .055); return (p, n) =>
            {
                double x = Math.Abs(p[0]), y = p[1], z = p[2], muzzle = Ease(.046, .060, z - .15 * (y - .020)), throat = Ease(.15, .75, -n[1]) * Ease(.010, .030, z), mouth = Ease(.45, .8, -n[1]) * Ease(.0120, .0085, x) * Ease(.048, .056, z) * Ease(.006, .001, y), stop = Ease(.0080, .0046, x - .05 * (z - .040)) * Ease(.020, .045, z + .3 * (y - .050)) * Ease(-.1, .3, n[1] + n[2]), eye = Round1(x, y, z, WOOFEYE[0], WOOFEYE[1], WOOFEYE[2]); double[] c; switch (kind)
                {
                    case 0: c = Mix(Mix(coat, pale, .75 * Math.Max(muzzle * Ease(.036, .018, y), throat)), dim, .40 * Ease(.050, .070, y) * Ease(.030, .006, z)); break;
                    case 1: c = Mix(coat, pale, Math.Max(Math.Max(Ease(.0085, .0060, Round1(x, y, z, .0165, .0560, .0420)), muzzle * Ease(.022, .013, y + .25 * (x - .012))), Ease(.030, .024, y) * Ease(.020, .030, x) * Ease(.020, .034, z))); break;
                    case 2: { double patch = Ease(.0330, .0290, Round1(p[0], y, z * .8, .0270, .0440, .0230) + .003 * Math.Sin(p[0] * 300 + y * 210)); c = Mix(coat, dim, patch); break; }
                    case 3: { double mask = Math.Max(Math.Max(muzzle * Ease(.030, .016, y - .1 * (z - .06)), throat), Math.Max(Ease(.034, .022, y) * Ease(.014, .026, x), Ease(.0100, .0070, Round1(x, y, z, .0150, .0530, .0440)))); c = Mix(Mix(coat, dim, .8 * Ease(.046, .062, y + .2 * x) + .5 * stop), pale, mask); break; }
                    case 4: c = Mix(Mix(coat, dim, .35 * Ease(.050, .070, y)), pale, Math.Max(Math.Max(Ease(.0105, .0070, x - .09 * (z - .030) + .0016 * Math.Sin(y * 300)) * Ease(-.030, .0, z), muzzle), throat)); break;
                    default: c = Mix(Mix(coat, pale, .8 * Math.Max(muzzle, throat)), dim, .25 * Ease(.050, .070, y)); break;
                }
                c = Mix(c, Lit(dim, .55), .55 * Ease(.0175, .0145, eye)); return Mix(c, gum, mouth);
            };
        }
        // nose, lips and a few whiskers
        public static void WoofFace(Sculpt m, int kind)
        {
            var field = WoofSkull(); double[] dark = kind == 2 ? C(.110, .050, .045) : C(.020, .016, .017), line = C(.050, .026, .024); var tip = Skin(field, C(0, .0200, .0700), C(0, .10, 1)); Orb(m, C(0, tip[1] + .0012, tip[2] - .0012), .0112, .0084, .0068, y => Lit(dark, .8 + .9 * Math.Max(0, y)), 20, 12); foreach (int s in new[] { -1, 1 }) { Ball(m, s * .0052, tip[1] - .0008, tip[2] + .0042, .0024, .0019, .0013, Lit(dark, .25)); Ball(m, s * .0030, tip[1] + .0050, tip[2] + .0030, .0020, .0011, .0011, Lit(C(.30, .28, .28), 1)); }
            m.Stick(new[] { C(0, tip[1] - .0066, tip[2] + .0020), Skin(field, C(0, tip[1] - .0110, .060), C(0, 0, 1)), Skin(field, C(0, tip[1] - .0165, .060), C(0, -.25, 1)) }, new[] { .0007, .0009, .0007 }, line, t => 1, 5); foreach (int s in new[] { -1, 1 })
            {
                var lip = new double[10][]; for (int k = 0; k < 10; k++) { double t = k / 9.0; lip[k] = Skin(field, C(s * .0060 * Math.Min(1, t * 2), .0015 - .0030 * Math.Sin(t * Math.PI) + .0115 * t * t, .0700 - .0400 * t), C(s * Math.Min(1, .25 + t * 1.6), -.42 + .30 * t, 1 - 1.15 * t)); } m.Stick(lip, new[] { .0006, .0009, .0010, .0010, .0010, .0010, .0010, .0009, .0008, .0004 }, line, t => 1, 5);
                for (int k = 0; k < 5; k++) { var at = Skin(field, C(s * .004, .0125 - .0028 * (k % 3), .0640 + .0040 * (k / 2)), C(s, 0, .25)); Ball(m, at[0], at[1], at[2], .0008, .0008, .0008, Lit(line, .7)); if (k < 3) m.Stick(new[] { at, C(at[0] + s * .010, at[1] + .001 - .002 * k, at[2] + .004), C(at[0] + s * .019, at[1] - .002 - .003 * k, at[2] + .004) }, new[] { .00040, .00030, .00012 }, kind is 1 or 3 ? C(.10, .09, .09) : C(.75, .70, .62), t => 1, 4); }
            }
        }
        public static void WoofHead(Sculpt m, int kind, double cell = .0048) { var field = WoofSkull(); Flesh(m, field, C(-.062, -.056, -.056), C(.062, .092, .100), cell, WoofHeadcoat(kind), (p, n) => Open(field, p, n, .014, .78)); }
        public static void WoofJaw(Sculpt m, int kind, double cell = .0042)
        {
            var field = WoofChin(); double[] coat = kind switch { 1 => WoofPale(1), 3 => WoofPale(3), 4 => WoofPale(4), 2 => WoofBase(2), _ => Mix(WoofBase(kind), WoofPale(kind), .7) }, gum = C(.330, .070, .065); Flesh(m, field, C(-.022, -.030, -.014), C(.022, .010, .066), cell, (p, n) => Mix(coat, gum, Ease(.35, .7, n[1])), (p, n) => 1 - .25 * Ease(.4, .8, n[1]));
        }
        // the tongue, about the same place; it hangs over the lower teeth when the mouth is open
        public static void WoofTongue(Sculpt m) { const int U = 12, A = 10; int first = m.Count; for (int i = 0; i <= U; i++) for (int k = 0; k <= A; k++) { double t = i / (double)U, w = k / (A / 2.0) - 1, end = Math.Sqrt(Math.Max(0, 1 - Math.Pow(Math.Max(0, (t - .72) / .28), 2))), wide = .0092 * (1 - .15 * t) * end, z = .0060 + .0500 * Math.Min(1, t * 1.25) + .0040 * Math.Max(0, t - .8), y = .0042 + .0030 * Math.Sin(t * 2.6) - .020 * Math.Pow(Math.Max(0, t - .70) / .30, 1.5) - .0018 * (1 - w * w) * end; m.Corner(C(w * wide, y, z), C(w * .25, 1, Ease(.7, 1, t) * 1.2), Mix(C(.860, .330, .340), C(.600, .180, .200), .8 * Ease(.25, 0, Math.Abs(w)))); } int back = m.Count; for (int i = 0; i < back - first; i++) { int q = (first + i) * 3; m.Corner(C(m.Pos[q], m.Pos[q + 1] - .0016, m.Pos[q + 2] - .0004), C(0, -1, -.3), C(.620, .190, .210)); } for (int i = 0; i < U; i++) for (int k = 0; k < A; k++) { int p = first + i * (A + 1) + k; m.Face(p, p + 1, p + A + 2); m.Face(p, p + A + 2, p + A + 1); p += back - first; m.Face(p, p + 1, p + A + 2); m.Face(p, p + A + 2, p + A + 1); } void Edge(int a, int b) { int d = back - first; m.Tri.Add(a); m.Tri.Add(b); m.Tri.Add(b + d); m.Tri.Add(a); m.Tri.Add(b + d); m.Tri.Add(a + d); } for (int i = 0; i < U; i++) { Edge(first + i * (A + 1) + A, first + (i + 1) * (A + 1) + A); Edge(first + (i + 1) * (A + 1), first + i * (A + 1)); } for (int k = 0; k < A; k++) Edge(first + k, first + k + 1); }

        // an ear about its root, s: −1 the right one: a soft flap that hangs, or one that stands
        public static void WoofEar(Sculpt m, int kind, int s)
        {
            double[] coat = kind == 2 ? s > 0 ? WoofDim(2) : Mix(WoofBase(2), WoofDim(2), .12) : Mix(WoofBase(kind), WoofDim(kind), kind is 1 ? .2 : kind == 3 ? .55 : .75), rose = kind == 1 ? C(.240, .110, .095) : C(.780, .420, .360); const int V = 12, A = 12; bool stands = Pricked(kind); double long1 = stands ? .0480 : .0620, wide = stands ? .0210 : .0205;
            // the line down its middle, and across it
            double[] Mid(double v) => stands ? C(s * .20 * long1 * v, long1 * v, -.02 * v * long1) : C(s * (.0200 * Math.Sin(Math.Min(1, v * 1.7) * 1.35)), .0075 * Math.Sin(Math.Min(1, v * 3.2) * Math.PI) - long1 * Math.Pow(Math.Max(0, v - .08) / .92, 1.12) * .98, .0060 * v);
            double[] At(double v, double w, double deep) { var a = Mid(v); double half = stands ? wide * (v < .2 ? .88 + .12 * v / .2 : Math.Pow(Math.Max(0, 1 - (v - .2) / .8), .70)) : wide * (.72 + .42 * Math.Sin(Math.Min(1, v * 1.25) * Math.PI * .5)) * Math.Sqrt(Math.Max(0, 1 - Math.Pow(Math.Max(0, (v - .55) / .45), 2.2))), bow = Math.Cos(w * Math.PI / 2); return stands ? C(a[0] + half * Math.Sin(w) * 1.05 * .96, a[1], a[2] - .0120 * bow * (1 - .5 * v) + deep * (1 - .8 * v)) : C(a[0] + s * (.0050 * bow - deep * 1), a[1], a[2] + half * w); }
            for (int face = 0; face < 2; face++) { int first = m.Count; for (int i = 0; i <= V; i++) for (int k = 0; k <= A; k++) { double v = .985 * i / V, w = k / (A / 2.0) - 1, thick = stands ? .0030 : .0034; var p = At(v, w, face == 0 ? 0 : thick * Math.Cos(w * Math.PI / 2)); double e = .01; double[] a = Sculpt.Less(At(v, Math.Min(1, w + e), 0), At(v, Math.Max(-1, w - e), 0)), b = Sculpt.Less(At(Math.Min(.99, v + e), w, 0), At(Math.Max(0, v - e), w, 0)); var n = Rounding.Cross(a, b); double l = Math.Sqrt(Rounding.Dot(n, n)); var front = stands ? C(.2 * s, 0, 1) : C(-s, 0, 0); n = l < 1e-12 ? front : C(n[0] / l, n[1] / l, n[2] / l); if (Rounding.Dot(n, front) > 0 != (face == 1)) n = C(-n[0], -n[1], -n[2]); m.Corner(p, n, face == 0 ? Lit(coat, 1 - .12 * v) : Mix(rose, coat, Math.Max(Ease(.55, .90, Math.Abs(w)), Ease(.70, .95, v)))); } for (int i = 0; i < V; i++) for (int k = 0; k < A; k++) { int p = first + i * (A + 1) + k; m.Face(p, p + 1, p + A + 2); m.Face(p, p + A + 2, p + A + 1); } }
        }
        // ---- the eye about its middle, looking along +z: dark and warm, with a wide round pupil and two lights
        public static void WoofEye(Sculpt m, int kind)
        {
            double[] iris = WoofIris(kind), rim = Lit(iris, .25), glow = Mix(iris, C(1, .80, .50), .30); if (kind == 3) glow = Mix(iris, C(.9, 1, 1), .45); const int U = 14, A = 26; int first = m.Count; for (int i = 0; i <= U; i++) for (int k = 0; k < A; k++) { double a = .62 * Math.PI * i / U, b = 2 * Math.PI * k / A, x = Math.Sin(a) * Math.Sin(b), y = Math.Sin(a) * Math.Cos(b), z = Math.Cos(a), r = a / .88; double[] c = r > 1 ? C(.030, .020, .018) : r < .50 ? C(.008, .006, .007) : Mix(Mix(glow, iris, Ease(.52, .74, r) * (.55 + .45 * y / Math.Max(.05, Math.Sin(a)))), rim, Ease(.80, .98, r)); m.Corner(C(x * WOOFBALL, y * WOOFBALL, z * WOOFBALL), C(x, y, z), c); } for (int i = 0; i < U; i++) for (int k = 0; k < A; k++) { int p = first + i * A + k, q = first + i * A + (k + 1) % A; if (i > 0) m.Face(p, q, q + A); m.Face(p, q + A, p + A); }
        }
        public static void WoofGlint(Sculpt m) { foreach (var (x, y, r) in new[] { (.0042, .0058, .0028), (-.0038, -.0044, .0013) }) { double z = Math.Sqrt(WOOFBALL * WOOFBALL - x * x - y * y); Orb(m, C(x, y, z - .0002), r, r, r * .42, q => C(.98, .98, .96), 12, 6); } }
        public static void WoofLid(Sculpt m, int kind, bool lower)
        {
            double[] skin = kind switch { 1 => Lit(WoofBase(1), 1.1), 2 => WoofBase(2), 3 => Mix(WoofBase(3), WoofDim(3), .4), _ => Mix(WoofBase(kind), WoofDim(kind), .25) }, line = C(.026, .016, .015); const int U = 9, A = 18; int first = m.Count; double R = WOOFBALL * (lower ? 1.025 : 1.055), full = lower ? .62 : 1.60; for (int i = 0; i <= U; i++) for (int k = 0; k <= A; k++) { double up = full * i / U * (lower ? -1 : 1), b = Math.PI * (k / (double)A - .5), x = Math.Sin(b), q = Math.Cos(b), y = q * Math.Sin(up), z = q * Math.Cos(up); m.Corner(C(x * R, y * R, z * R), C(x, y, z), Mix(line, skin, Ease(.03, .20, i / (double)U))); } for (int i = 0; i < U; i++) for (int k = 0; k < A; k++) { int p = first + i * (A + 1) + k; m.Face(p, p + 1, p + A + 2); m.Face(p, p + A + 2, p + A + 1); }
            var arc = new double[A + 1][]; var wide = new double[A + 1]; for (int k = 0; k <= A; k++) { double b = Math.PI * (k / (double)A - .5); arc[k] = C(Math.Sin(b) * R, 0, Math.Cos(b) * R); wide[k] = .00035 + .00080 * Math.Cos(b); } m.Stick(arc, wide, line, t => 1, 6);
        }
        // ---- the stick: a bit crooked, with a fork and two leaves, its middle where the dog takes it, lying along x
        public static void WoofStick(Sculpt m)
        {
            double[] bark = C(.300, .180, .095), wood = C(.820, .640, .400); var at = new double[9][]; for (int k = 0; k < 9; k++) { double t = k / 8.0 * 2 - 1; at[k] = C(.105 * t, .0035 * Math.Sin(t * 4.2), .0040 * Math.Sin(t * 3.1 + .8)); } m.Stick(at, new[] { .0072, .0074, .0070, .0072, .0068, .0068, .0062, .0060, .0056 }, bark, t => .9 + .15 * Math.Sin(t * 40), 9); Ball(m, at[0][0] - .0002, at[0][1], at[0][2], .0012, .0062, .0062, wood); Ball(m, at[8][0] + .0002, at[8][1], at[8][2], .0012, .0048, .0048, wood);
            m.Stick(new[] { at[6], C(at[6][0] + .016, .0120, .0100), C(at[6][0] + .024, .0230, .0120) }, new[] { .0042, .0034, .0024 }, bark, t => 1, 7); foreach (var (y, turn) in new[] { (.0225, .5), (.0180, -1.3) }) { int first = m.Count; double c = Math.Cos(turn), s = Math.Sin(turn); double[] root = C(at[6][0] + .022, y, .0115), leaf = C(.150, .430, .060); for (int side = 0; side < 2; side++) for (int k = 0; k <= 6; k++) { double t = k / 6.0, w = .0062 * Math.Sin(Math.PI * Math.Pow(t, .8)); foreach (int e in new[] { -1, 0, 1 }) m.Corner(C(root[0] + .024 * t * c - e * w * s * .4, root[1] + .010 * t + (e == 0 ? -.0010 : .0008) + side * -.0004, root[2] + .024 * t * s + e * w * c), C(0, side == 0 ? 1 : -1, 0), Lit(leaf, e == 0 ? 1.15 : .95)); } for (int side = 0; side < 2; side++) for (int k = 0; k < 6; k++) for (int e = 0; e < 2; e++) { int p = first + side * 21 + k * 3 + e; m.Face(p, p + 1, p + 4); m.Face(p, p + 4, p + 3); } }
        }
    }
}
