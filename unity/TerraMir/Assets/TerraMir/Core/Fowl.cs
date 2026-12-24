// Step U766: the birds of the farm and of the pond. On the page a hen is a ball with a smaller ball on it, a beak and a board for a tail: she has no eyes and no wings, the rooster and the turkey neither.
// This adds what is missing to the models as they are (their bodies stay, Core/Skins joins them): eyes with a ring, folded wings with rows of feathers that lie along the body, a collar of pointed
// neck feathers, tails of single feathers in place of the boards, wattles, toes, the coloured mirror on a duck's wing. The models look along +z; lengths as in them.
// Step U767: eyes for about forty beasts and birds that have none, folded wings for the small birds, a bat's wings with fingers.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Fowl
    {
        sealed class Bird
        {
            public double[] Head, Eye = { .012, .010, .010 }, Ring;          // the head: height, forward, its radius
            public double Look = .20, Big = 1;                               // how high on the head the eyes are, how large
            public double[] Body, Cover, Tip, Mirror; public double Front, Back, Low = 1;      // the body: height, forward, half its width, height and length; the wings' colours, where they begin and end
            public double[] Neck, Hackle;                                    // the collar: from height, forward, radius to height, forward, radius; its colour
            public double[] Feet, Leg;                                       // to the side, forward, how long the toes are; their colour
            public double[] Wattle;                                          // height, forward, size
            public int Tail; public double Cut = -9;                         // 1 a hen's, 2 a rooster's, 3 a drake's, 4 a blackcock's; boards behind this place are taken away for it
            // step U767: a head that is no ball (half its width, height, length), where on it the eyes look, a model that looks along +x, boards farther from the middle than this are taken away, a bat's wings in their place
            public double[] Half, Way; public bool X, Bat, Strip; public double Shed = 9;    // Strip: also what is no board is taken away behind Cut
        }
        static Bird Look(double height, double forward, double radius, double[] ring = null, double big = 1, double[] way = null, bool x = false, double[] half = null) => new Bird { Head = C(height, forward, radius), Ring = ring, Big = big, Way = way, X = x, Half = half };
        static double[] C(params double[] c) => c;
        static readonly double[] RED = { .69, .05, .04 }, AMBER = { .85, .42, .04 }, YELLOW = { .90, .68, .05 }, WOOL = { .78, .58, .24 };
        static readonly Dictionary<string, Bird> THESE = new Dictionary<string, Bird>
        {
            ["hen"] = new Bird { Head = C(.185, .085, .042), Ring = AMBER, Body = C(.10, 0, .075, .0675, .0975), Cover = C(.93, .87, .74), Tip = C(.80, .70, .52), Front = .055, Back = -.115, Neck = C(.180, .080, .037, .122, .048, .066), Hackle = C(.95, .89, .76), Feet = C(.03, 0, .034), Leg = C(.87, .40, .06), Wattle = C(.158, .122, .013), Tail = 1, Cut = -.09 },
            ["rooster"] = new Bird { Head = C(.215, .095, .047), Ring = AMBER, Body = C(.125, 0, .085, .081, .1065), Neck = C(.208, .092, .042, .135, .052, .082), Hackle = C(.78, .30, .03), Feet = C(.032, 0, .038), Leg = C(.75, .40, .06), Wattle = C(.176, .134, .016), Tail = 2, Cut = -.10 },
            ["ptb_black"] = new Bird { Head = C(.215, .095, .047), Ring = AMBER, Body = C(.125, 0, .085, .081, .1065), Neck = C(.208, .092, .042, .135, .052, .082), Hackle = C(.74, .42, .07), Feet = C(.032, 0, .038), Leg = C(.75, .40, .06), Wattle = C(.176, .134, .016), Tail = 2, Cut = -.10 },
            ["turkey"] = new Bird { Head = C(.32, .12, .029), Ring = C(.62, .70, .80), Body = C(.15, 0, .1, .095, .125), Feet = C(.04, 0, .042), Leg = C(.58, .28, .26) },
            ["duck"] = new Bird { Head = C(.15, .11, .055), Body = C(.05, 0, .10, .062, .145), Cover = C(.74, .69, .60), Tip = C(.44, .38, .31), Mirror = C(.03, .10, .55), Front = .075, Back = -.155, Neck = C(.118, .094, .042, .104, .088, .050), Hackle = C(.95, .94, .90), Tail = 3, Cut = -.10 },
            ["duckling"] = new Bird { Head = C(.085, .05, .032), Big = 1.15, Body = C(.03, 0, .05, .0375, .065), Cover = C(.80, .52, .07), Tip = C(.62, .36, .05), Front = .022, Back = -.050 },
            ["swan"] = new Bird { Body = C(.055, -.015, .062, .055, .118), Cover = C(.93, .92, .88), Tip = C(.84, .82, .77), Front = .075, Back = -.165 },
            ["coot"] = new Bird { Body = C(.03, 0, .07, .0505, .1225), Cover = C(.045, .045, .05), Tip = C(.02, .02, .025), Front = .05, Back = -.135 },
            ["grebe"] = new Bird { Body = C(.03, 0, .064, .042, .13), Cover = C(.13, .10, .07), Tip = C(.07, .05, .035), Front = .055, Back = -.125 },
            ["tt_hen"] = new Bird { Head = C(.17, .095, .033), Body = C(.10, 0, .07, .0595, .0875), Cover = C(.24, .135, .055), Tip = C(.11, .055, .025), Front = .045, Back = -.105, Feet = C(.026, 0, .030), Leg = C(.16, .13, .10) },
            ["eid_duck"] = new Bird { Head = C(.10, .085, .042), Body = C(.035, 0, .07, .0505, .105), Cover = C(.24, .125, .06), Tip = C(.10, .05, .025), Front = .045, Back = -.125 },
            ["eid_drake"] = new Bird { Head = C(.105, .085, .043), Body = C(.04, 0, .072, .052, .108), Cover = C(.92, .90, .85), Tip = C(.03, .03, .03), Front = .045, Back = -.120 },
            // step U767: beasts and birds that have no eyes on the page
            ["hare"] = Look(.135, .085, .046, null, 1.1, C(.86, .26, .44), false, C(.046, .046, .053)), ["deer"] = Look(.56, .24, .052, null, 1.05, C(.90, .42, .10), false, C(.040, .044, .070)), ["squirrel"] = Look(.09, .065, .034, null, 1.35, C(.80, .28, .52)), ["fox"] = Look(.17, .14, .05, null, .95, C(.62, .34, .70), false, C(.050, .045, .0525)),
            ["sheep"] = Look(.22, .17, .046, WOOL, 1, C(.86, .36, .36), false, C(.042, .046, .060)), ["rs_sh_sheep"] = Look(.22, .17, .046, WOOL, 1, C(.86, .36, .36), false, C(.042, .046, .060)),
            ["swim_dog"] = Look(.18, .13, .0475, null, .95, C(.56, .36, .74)), ["stick_dog"] = Look(.18, .13, .0475, null, .95, C(.56, .36, .74)), ["rs_sbk_dog"] = Look(.18, .13, .0475, null, .95, C(.56, .36, .74)),
            ["heron"] = Look(.60, .14, .033, YELLOW), ["gull"] = Look(.028, .085, .034, YELLOW, .9), ["stork"] = Look(.33, .075, .028, C(.03, .03, .03)), ["stork_flying"] = Look(0, .20, .026, C(.03, .03, .03)), ["tern"] = Look(.012, .066, .022, null, 1.1), ["kite"] = Look(.012, .10, .032, YELLOW),
            ["mob_crow"] = Look(.008, .06, .022, C(.10, .09, .09), 1.1), ["kry_crow"] = Look(.056, .058, .022, C(.10, .09, .09), 1.1), ["magpie"] = Look(.03, .058, .030, C(.10, .08, .07)), ["jy_body"] = Look(.03, .058, .032, C(.62, .66, .72)), ["lark"] = Look(.03, .055, .027, C(.72, .60, .42)), ["hunt_sparrow"] = Look(.042, .022, .014, null, 1.1),
            ["swallow"] = Look(.004, .06, .0165, null, 1.2), ["dove"] = Look(.025, .05, .024, C(.80, .36, .10)), ["ppz_body"] = Look(.030, .036, .0195, null, 1.2), ["bgv_body"] = Look(0, 0, .024, null, .8, C(.62, .30, .76), false, C(.024, .021, .048)), ["ggl_duckling"] = Look(.045, .022, .016, null, 1.1), ["hk_body"] = Look(.022, .08, .032, AMBER, 1, C(.82, .10, .56)),
            ["bittern_neck"] = Look(.14, 0, .029, YELLOW, .95, C(.80, .14, .58)), ["glh_head"] = Look(.09, .015, .029, C(.30, .24, .16), 1.1, C(.84, .06, .54), false, C(.029, .029, .037)), ["tt_male"] = new Bird { Head = C(.19, .11, .038), Way = C(.84, .10, .54), Body = C(.11, 0, .08, .068, .104), Cover = C(.055, .040, .032), Tip = C(.028, .020, .016), Mirror = C(.92, .92, .92), Front = .050, Back = -.115, Feet = C(.03, 0, .032), Leg = C(.12, .10, .09), Tail = 4, Cut = -.10, Strip = true, Shed = .06 }, ["rs_og_parrot"] = Look(.06, .012, .017, C(.92, .92, .88), 1.1),
            ["jcn_chick"] = Look(.145, .045, .024, null, 1.1, null, true), ["qla_body"] = Look(.006, .016, .008, null, 1.2, null, true), ["kms_body"] = Look(.074, .036, .016, C(.70, .10, .03), 1.1, null, true), ["ftn_body"] = Look(.022, .075, .036, null, 1, C(.85, .16, .50), true), ["shk_bird"] = Look(.016, .045, .019, null, 1, null, true, C(.017, .018, .020)),
            ["feeder_bird"] = new Bird { Head = C(.07, .035, .0235), Big = 1.1, Ring = C(.10, .09, .09), Body = C(.035, 0, .034, .0315, .0445), Cover = C(.40, .42, .46), Tip = C(.10, .10, .12), Front = .018, Back = -.048, Shed = .03 },
            ["goldfinch"] = new Bird { Head = C(.056, .035, .021), Big = 1.1, Body = C(.026, 0, .025, .024, .043), Cover = C(.05, .045, .04), Tip = C(.02, .02, .02), Mirror = C(.92, .60, .02), Front = .020, Back = -.050, Shed = .02 },
            ["nh_hen"] = new Bird { Head = C(.19, .09, .044), Ring = AMBER, Body = C(.10, 0, .08, .072, .104), Cover = C(.40, .15, .045), Tip = C(.15, .05, .02), Front = .055, Back = -.120, Neck = C(.186, .085, .039, .126, .050, .070), Hackle = C(.62, .27, .07), Feet = C(.03, 0, .034), Leg = C(.87, .40, .06), Wattle = C(.163, .128, .013), Tail = 1, Cut = -.09, Shed = .065 },
            ["bat"] = new Bird { Head = C(.004, .006, .025), Half = C(.031, .028, .040), Way = C(.48, .36, .80), Big = 1.1, Shed = .05, Bat = true },
        };
        public static bool Is(string type) => THESE.ContainsKey(type);

        // step U767: another thing may bear the same name (a toy kite, the bat of the game of gorodki): there is a head where one is looked for
        public static bool Fits(string type, float[] p)
        {
            if (!THESE.TryGetValue(type, out var b)) return false; if (b.Head == null) return true; int n = 0; var h = Half(b); for (int k = 0; k + 2 < p.Length; k += 3) { double x = b.X ? p[k + 2] : p[k], z = b.X ? p[k] : p[k + 2], u = x / h[0], v = (p[k + 1] - b.Head[0]) / h[1], w = (z - b.Head[1]) / h[2], far = Math.Sqrt(u * u + v * v + w * w); if (far > .5 && far < 1.35) n++; } return n >= 24;
        }
        static double[] Half(Bird b) => b.Half ?? C(b.Head[2], b.Head[2], b.Head[2]);

        // rest: the corners of the model that stay; the others as in Dugouts: what is added
        public static bool Dress(string type, float[] p, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            if (!THESE.TryGetValue(type, out var b)) return false; var m = new Sculpt(pos, nor, col, tri); double[] o = new double[3], x = new double[3], y = new double[3], z = new double[3]; int n = p.Length / 3, k = 0;
            var off = new HashSet<int>(); if (b.Strip) foreach (var q in Sculpt.Split(p, p)) if (q.Mid(2) < b.Cut) off.UnionWith(q.At);
            while (k + 2 < n) { bool box = Rounding.Box(p, k, o, x, y, z), gone = box && (o[2] < b.Cut || Math.Abs(o[0]) > b.Shed); for (int i = box ? Rounding.CORNERS : 3; i > 0; i--, k++) if (!gone && !off.Contains(k)) rest.Add(k); }
            foreach (int s in new[] { 1, -1 })
            {
                if (b.Head != null) Eye(m, b, s); if (b.Cover != null) Wing(m, b, s); if (b.Feet != null) Toes(m, b, s);
                if (b.Wattle != null) Ball(m, C(s * b.Wattle[2] * .42, b.Wattle[0], b.Wattle[1]), C(b.Wattle[2] * .36, b.Wattle[2] * .95, b.Wattle[2] * .6), RED, 8, 5);
            }
            if (b.Hackle != null) Collar(m, b); if (b.Tail == 1) Hen(m, b); else if (b.Tail == 2) Rooster(m); else if (b.Tail == 3) Drake(m); else if (b.Tail == 4) Lyre(m);
            if (b.Bat) foreach (int s in new[] { 1, -1 }) Leaflets.Bat(m, C(s * .012, .002, .030), C(s * .180, .002, -.046), C(.055, .038, .048));
            if (b.X) for (int i = 0; i + 2 < pos.Count; i += 3) { (pos[i], pos[i + 2]) = (pos[i + 2], -pos[i]); (nor[i], nor[i + 2]) = (nor[i + 2], -nor[i]); }
            return true;
        }

        static void Ball(Sculpt m, double[] at, double[] half, double[] c, int around, int rows)
        {
            int from = m.Count; for (int r = 0; r <= rows; r++) for (int k = 0; k < around; k++) { double u = Math.PI * r / rows, w = 2 * Math.PI * k / around, s = Math.Sin(u); double[] d = { s * Math.Cos(w), Math.Cos(u), s * Math.Sin(w) }; m.Corner(C(at[0] + d[0] * half[0], at[1] + d[1] * half[1], at[2] + d[2] * half[2]), C(d[0] / half[0], d[1] / half[1], d[2] / half[2]), c); }
            for (int r = 0; r < rows; r++) for (int k = 0; k < around; k++) { int a = from + r * around + k, b = from + r * around + (k + 1) % around; m.Face(a, b, a + around); m.Face(b, b + around, a + around); }
        }

        static void Eye(Sculpt m, Bird b, int s)
        {
            double r = b.Head[2], big = r * .20 * b.Big; var h = Half(b); var d = Sculpt.Unit(b.Way == null ? C(s * .80, b.Look, .55) : C(s * b.Way[0], b.Way[1], b.Way[2])); double[] On(double far) => C(d[0] * h[0] * far, b.Head[0] + d[1] * h[1] * far, b.Head[1] + d[2] * h[2] * far); var q = Sculpt.Unit(C(d[0] / h[0], d[1] / h[1], d[2] / h[2]));
            if (b.Ring != null) Disc(m, On(.985), q, big * 1.5, b.Ring); var at = On(.97); Ball(m, at, C(big, big, big), b.Eye, 8, 5);
            var g = Sculpt.Unit(C(q[0], q[1] + .5, q[2] + .25)); Ball(m, C(at[0] + g[0] * big * .86, at[1] + g[1] * big * .86, at[2] + g[2] * big * .86), C(big * .24, big * .24, big * .24), C(.95, .95, .95), 5, 3);
        }
        static void Disc(Sculpt m, double[] at, double[] d, double r, double[] c)
        {
            var side = Sculpt.Unit(Rounding.Cross(C(0, 1, 0), d)); var up = Rounding.Cross(d, side); int mid = m.Corner(C(at[0] + d[0] * r * .35, at[1] + d[1] * r * .35, at[2] + d[2] * r * .35), d, c); const int N = 10;
            for (int k = 0; k < N; k++) { double w = 2 * Math.PI * k / N, cs = Math.Cos(w) * r, sn = Math.Sin(w) * r; m.Corner(C(at[0] + side[0] * cs + up[0] * sn - d[0] * r * .15, at[1] + side[1] * cs + up[1] * sn - d[1] * r * .15, at[2] + side[2] * cs + up[2] * sn - d[2] * r * .15), d, c); }
            for (int k = 0; k < N; k++) m.Face(mid, mid + 1 + k, mid + 1 + (k + 1) % N);
        }

        // a folded wing over the side of the body: s along it (0 at the shoulder, 1 at the tip), v across it (0 on the back, 1 below). Three rows of feathers lie one over the other
        static void Wing(Sculpt m, Bird b, int side)
        {
            const int ALONG = 14, ACROSS = 6; double y0 = b.Body[0], z0 = b.Body[1], hx = b.Body[2], hy = b.Body[3], hz = b.Body[4]; int from = m.Count, begin = m.Tri.Count;
            for (int i = 0; i <= ALONG; i++) for (int j = 0; j <= ACROSS; j++)
            {
                double s = i / (double)ALONG, v = j / (double)ACROSS, z = b.Front + (b.Back - b.Front) * s, round = Math.Sqrt(Math.Max(0, 1 - Math.Pow(1 - Math.Min(1, s / .30), 2))), taper = s < .35 ? 1 : 1 - .86 * Math.Pow((s - .35) / .65, 1.5);
                double middle = (74 - 14 * s) * Math.PI / 180, half = (36 * round * taper + 1.5) * Math.PI / 180, a = middle + (v - .5) * 2 * half; double t = Math.Max(-1, Math.Min(1, (z - z0) / hz)), r = Math.Max(.36 + .1 * (1 - s), Math.Sqrt(Math.Max(0, 1 - t * t)));
                double edge = Math.Min(1, 5 * Math.Min(v, 1 - v) + (i == ALONG ? 1 : 0)), lift = 1.02 + (.115 - .03 * s) * edge * Math.Min(1, s * 6 + .1), row = s * 3.4, comb = Math.Abs(Math.Sin(v * Math.PI * (s < .34 ? 3 : s < .62 ? 4 : 5))), step = row + .30 * comb; step -= Math.Floor(step); lift += edge * .030 * (step - .5);
                var c = Mixed(b.Cover, b.Tip, Math.Min(1, .15 + .85 * s * s + (s > .4 ? .12 * (1 - comb) : 0))); double shade = (.90 + .16 * step) * (.86 + .14 * edge); if (b.Mirror != null && s > .50 && s < .72 && v > .45) c = s < .54 || s > .68 ? C(.92, .92, .9) : b.Mirror;
                m.Corner(C(side * Math.Sin(a) * hx * r * lift, y0 + Math.Cos(a) * hy * r * lift, z), C(side * Math.Sin(a), Math.Cos(a) * hx / hy, 0), c, shade);
            }
            int w = ACROSS + 1; for (int i = 0; i < ALONG; i++) for (int j = 0; j < ACROSS; j++) { int a = from + i * w + j; m.Face(a, a + 1, a + w); m.Face(a + 1, a + w + 1, a + w); } m.Light(from, begin);
        }
        static double[] Mixed(double[] a, double[] b, double k) => C(a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k);

        // pointed feathers that hang from the neck over the shoulders; a short one is a plain ring
        static void Collar(Sculpt m, Bird b)
        {
            var q = b.Neck; const int N = 32; int from = m.Count, begin = m.Tri.Count; double drop = q[0] - q[3]; bool ring = drop < .03; double[] at = { 0, .35, .72, 1 };
            for (int r = 0; r < 4; r++) for (int k = 0; k < N; k++)
            {
                double w = 2 * Math.PI * k / N, u = at[r], tooth = ring || r < 3 ? 0 : (k & 1) == 0 ? .16 : -.10, e = u + tooth, wide = q[2] + (q[5] - q[2]) * Math.Pow(Math.Max(0, e), .8) + (r == 3 && !ring ? .002 : 0), y = q[0] - drop * e, z = q[1] + (q[4] - q[1]) * e; double cs = Math.Cos(w), sn = Math.Sin(w);
                m.Corner(C(cs * wide, y + (ring ? 0 : .012 * sn * u), z + sn * wide), C(cs, .5, sn), b.Hackle, ring ? 1 : (r == 3 ? .86 : 1.04 - .06 * u) * ((k & 1) == 0 ? 1.04 : .94));
            }
            for (int r = 0; r < 3; r++) for (int k = 0; k < N; k++) { int a = from + r * N + k, c = from + r * N + (k + 1) % N; m.Face(a, c, a + N); m.Face(c, c + N, a + N); } m.Light(from, begin);
        }

        // one feather along these points, seen from both sides; way: across it
        static void Feather(Sculpt m, IList<double[]> at, double[] way, double wide, double[] c, double[] tip, double blunt = .45)
        {
            int n = at.Count; for (int up = 1; up >= -1; up -= 2)
            {
                int from = m.Count, begin = m.Tri.Count; for (int k = 0; k < n; k++)
                {
                    double u = k / (n - 1.0), w = wide * (u < .7 ? .45 + .55 * Math.Sin(Math.PI / 2 * u / .7) : Math.Max(blunt * .5, Math.Sqrt(Math.Max(0, 1 - Math.Pow((u - .7) / (.3 + blunt * .12), 2))))); var d = Sculpt.Unit(Sculpt.Less(at[Math.Min(n - 1, k + 1)], at[Math.Max(0, k - 1)])); var g = Sculpt.Unit(Rounding.Cross(way, d));
                    for (int e = -1; e <= 1; e++) { double fold = (e == 0 ? wide * .16 : 0) + up * wide * .03; m.Corner(C(at[k][0] + way[0] * e * w + g[0] * fold, at[k][1] + way[1] * e * w + g[1] * fold, at[k][2] + way[2] * e * w + g[2] * fold), C(g[0] * up, g[1] * up, g[2] * up), Mixed(c, tip, u * u), e == 0 ? .82 : 1.04); }
                }
                for (int k = 0; k + 1 < n; k++) for (int e = 0; e < 2; e++) { int a = from + k * 3 + e; m.Face(a, a + 1, a + 3); m.Face(a + 1, a + 4, a + 3); } m.Light(from, begin);
            }
        }
        static List<double[]> Bow(double[] a, double[] b, double[] c, int n) { var r = new List<double[]>(); for (int k = 0; k <= n; k++) { double u = k / (double)n, p = (1 - u) * (1 - u), q = 2 * u * (1 - u), s = u * u; r.Add(C(a[0] * p + b[0] * q + c[0] * s, a[1] * p + b[1] * q + c[1] * s, a[2] * p + b[2] * q + c[2] * s)); } return r; }

        // a fan of upright feathers that leans back
        static void Hen(Sculpt m, Bird b)
        {
            for (int k = -4; k <= 4; k++) { double a = k * .17, x = Math.Sin(a), far = Math.Abs(k) / 4.0; Feather(m, Bow(C(x * .030, .118, -.068), C(x * .050, .165 - .012 * far, -.108), C(x * .118, .214 - .034 * far * far, -.128 + .012 * far), 5), Sculpt.Unit(C(Math.Cos(a), -.55 * Math.Sin(a), .25 * Math.Sin(a))), .0155, Mixed(b.Cover, C(1, 1, 1), .25), b.Tip); }
        }
        // long feathers in bows, green in the light, the uppermost ones the longest
        static void Rooster(Sculpt m)
        {
            double[] dark = { .012, .050, .040 }, green = { .02, .17, .12 }, blue = { .02, .08, .20 };
            for (int k = 0; k < 11; k++)
            {
                int s = k == 0 ? 0 : (k & 1) == 0 ? -1 : 1; double r = (k + 1) / 2 / 5.0, x = s * (.006 + .026 * r), up = 1 - .62 * r; Feather(m, Bow(C(x, .165, -.070), C(s * .040 * r + x, .235 + .105 * up, -.115 - .02 * r), C(s * (.050 * r + .012), .245 + .030 * up - .085 * r, -.205 - .050 * up + .035 * r), 8), Sculpt.Unit(C(1, -.35 * s * r, s * .25)), .0135, dark, k % 3 == 2 ? blue : green, .25);
            }
            for (int s = -1; s <= 1; s += 2) for (int k = 0; k < 3; k++) Feather(m, Bow(C(s * (.018 + .014 * k), .178 - .012 * k, -.052), C(s * (.040 + .016 * k), .180 - .02 * k, -.105), C(s * (.044 + .016 * k), .105 - .010 * k, -.128), 5), Sculpt.Unit(C(1, 0, -.4 * s)), .0085, C(.70, .22, .03), C(.85, .42, .06), .2);
        }
        // a short pointed tail and two black curls
        static void Drake(Sculpt m)
        {
            for (int k = -2; k <= 2; k++) Feather(m, Bow(C(k * .014, .072, -.120), C(k * .019, .086, -.158), C(k * .026, .094 - .003 * k * k, -.196 + .007 * k * k), 4), Sculpt.Unit(C(1, 0, .12 * k)), .0155, C(.90, .87, .79), C(.72, .67, .58), .3);
            for (int s = -1; s <= 1; s += 2) Feather(m, new List<double[]> { C(s * .010, .092, -.128), C(s * .012, .108, -.152), C(s * .014, .126, -.158), C(s * .015, .134, -.146), C(s * .015, .128, -.136) }, C(1, 0, 0), .0085, C(.02, .03, .03), C(.02, .06, .05), .5);
        }
        // step U768: a white fan behind, in front of it black feathers that bend out to both sides
        static void Lyre(Sculpt m)
        {
            for (int k = -3; k <= 3; k++) { double a = k * .30, x = Math.Sin(a), y = Math.Cos(a); Feather(m, Bow(C(x * .030, .118, -.085), C(x * .060, .130 + .040 * y, -.125), C(x * .098, .132 + .085 * y, -.142), 5), Sculpt.Unit(C(Math.Cos(a), -Math.Sin(a), 0)), .0195, C(.93, .93, .91), C(.97, .97, .95), .5); }
            for (int s = -1; s <= 1; s += 2) for (int k = 0; k < 4; k++) Feather(m, Bow(C(s * (.008 + .009 * k), .140 - .004 * k, -.080), C(s * (.016 + .014 * k), .262 - .022 * k, -.122), C(s * (.088 + .016 * k), .262 - .036 * k, -.112), 8), Sculpt.Unit(C(1, -.55 * s, 0)), .0125, C(.016, .016, .022), C(.022, .022, .030), .4);
        }
        static void Toes(Sculpt m, Bird b, int s)
        {
            double x = s * b.Feet[0], z = b.Feet[1], l = b.Feet[2]; foreach (double w in new[] { -.55, 0, .55, Math.PI }) { double far = w > 2 ? l * .5 : l, dx = Math.Sin(w), dz = Math.Cos(w); m.Stick(new List<double[]> { C(x, l * .20, z), C(x + dx * far * .55, l * .17, z + dz * far * .55), C(x + dx * far, l * .05, z + dz * far) }, new List<double> { l * .13, l * .11, l * .05 }, b.Leg, _ => 1, 4); }
        }
    }
}
