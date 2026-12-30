// Step U1162 (Core/Flesh): the elephants and the hippopotamus of one skin: shoulder blades, hips and a domed skull under the elephant's hide; the hippo's eyes and nostrils on their mounds, thick lips.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // ---- the elephant
        static readonly double[] EGREY = { .215, .190, .170 }, EDUST = { .335, .290, .245 }, ELINE = { .115, .098, .088 };
        static double[] Dusty(double[] p, double[] n, double seed) => Mix(EGREY, EDUST, TerraMath.Clamp((.52 + .26 * Math.Sin(p[2] * 13 + 1.7 * Math.Sin(p[1] * 11 + seed) + seed) + .20 * Math.Sin(p[1] * 21 - p[2] * 17 + p[0] * 9 + 2 * seed)) * (.45 + .60 * Ease(-.3, .8, n[1])), 0, 1));
        // folds behind the shoulder, before the hip and round the neck
        static double ElephantFold(double x, double y, double z)
        {
            double up = y - .330; return Math.Max(Math.Max(Groove(z - .052 - .9 * up * up + .14 * up, .0170, .8) * Ease(-.13, -.06, up) * Ease(.115, .060, up), Groove(z + .070 + .8 * up * up + .18 * up, .0170, .8) * Ease(-.13, -.05, up) * Ease(.080, .030, up)), Math.Max(Groove(z - .186 + .10 * up, .0120, .9), Groove(z - .208 + .10 * up, .0110, .7)) * Ease(-.080, -.030, up));
        }
        internal static Func<double, double, double, double> ElephantField()
        {
            var trunk = Along(new[,] { { -.226, .330, .100, .106, .120 }, { -.190, .334, .142, .138, .146 }, { -.150, .332, .158, .148, .152 }, { -.060, .322, .168, .142, .166 }, { .030, .324, .166, .146, .164 }, { .110, .342, .146, .150, .150 }, { .170, .366, .114, .130, .130 }, { .215, .388, .096, .106, .106 } }); Sinew[] haunch = Sinews(C2(.0660, .3340, -.1660, .0980), C2(.0880, .2650, -.1560, .0780), C2(.0900, .2200, -.1500, .0620)), blade = Sinews(C2(.0640, .3560, .1280, .0930), C2(.0880, .2750, .1460, .0720), C2(.0900, .2200, .1500, .0610));
            Sinew crown = new Sinew(0, .4400, .2280, .0800, 0, .4460, .2640, .0780), dome = new Sinew(.0270, .4860, .2460, .0440, .0260, .4840, .2760, .0410), face = new Sinew(0, .4240, .2840, .0820, 0, .3860, .3480, .0580), nose = new Sinew(0, .3860, .3400, .0560, 0, .3500, .3900, .0410), cheek = new Sinew(.0500, .3780, .2480, .0560, .0440, .3560, .3220, .0400), socket = new Sinew(.0400, .3760, .3200, .0310, .0450, .3480, .3580, .0240), brow = new Sinew(.0640, .4420, .3120, .0180, .0640, .4320, .3380, .0140), chin = new Sinew(0, .3420, .2800, .0380, 0, .3040, .3660, .0135);
            return (x, y, z) =>
            {
                x = Math.Abs(x); double d = Melted(trunk(x, y, z), Far(z < 0 ? haunch : blade, x, y, z, .014), .040) + .0055 * ElephantFold(x, y, z); if (z < .10) return d; double h = Melted(Melted(crown.Far(x, y, z), dome.Far(x, y, z), .024), Melted(face.Far(x, y, z), cheek.Far(x, y, z), .030), .030); h = Melted(Melted(h, nose.Far(x, y, z), .022), socket.Far(x, y, z), .014); h = Melted(Melted(h, brow.Far(x, y, z), .014), chin.Far(x, y, z), .016);
                double a = x - .092, b = y - .462, c = z - .296; h += .010 * Math.Exp(-(a * a + b * b + c * c) / (.030 * .030)); return Melted(d, h, .030);      // the hollow of the temple
            };
        }
        static void ElephantBody(Sculpt m)
        {
            var field = ElephantField(); double[] Hide(double[] p, double[] n) => Mix(Dusty(p, n, 1), ELINE, .45 * ElephantFold(p[0], p[1], p[2])); const double NECK = .180; Flesh(m, field, C(-.210, .120, -.372), C(.210, .560, NECK + .024), .0236, Hide, (p, n) => Open(field, p, n, .060, .72)); Flesh(m, field, C(-.205, .130, NECK), C(.205, .560, .450), .0150, Hide, (p, n) => Open(field, p, n, .036, .72));
            foreach (int s in new[] { -1, 1 })
            {
                // creases of the hide: short, thin, none like the next
                for (int k = 0; k < 16; k++) { const int N = 9; var from = new double[N][]; var way = new double[N][]; var wide = new double[N]; double z = -.235 + .026 * k + .012 * (Sculpt.Dice(k, 331) - .5), a0 = .70 - 1.1 * Sculpt.Dice(k, 332), a1 = a0 - .45 - .45 * Sculpt.Dice(k, 333), bow = .030 * (Sculpt.Dice(k, 334) - .5); for (int q = 0; q < N; q++) { double t = q / (N - 1.0), a = a0 + (a1 - a0) * t; from[q] = C(0, .330, z + bow * Math.Sin(Math.PI * t) + .005 * Math.Sin(t * 9 + k)); way[q] = C(Math.Cos(a) * s, Math.Sin(a), z < -.20 ? -.5 : 0); wide[q] = .0024 * Math.Sin(Math.PI * Math.Min(1, .06 + t * .92)) + .0002; } Ribbon(m, field, from, way, wide, Mix(ELINE, EGREY, .35), .0014); }
                // across the root of the trunk
                for (int k = 0; k < 4; k++) { const int N = 6; var from = new double[N][]; var way = new double[N][]; var wide = new double[N]; for (int q = 0; q < N; q++) { double t = q / (N - 1.0); from[q] = C(0, .4080 - .0150 * k, .318 + .014 * k); way[q] = C(s * 1.5 * t, .55 - .30 * t, 1 - .5 * t); wide[q] = .0021 * Math.Cos(t * 1.45) + .0002; } Ribbon(m, field, from, way, wide, Mix(ELINE, EGREY, .25), .0012); }
            }
            Peepers(m, field, C(.0400, .4260, .3180), C(.93, .06, .36), .0104, C(.115, .060, .024), .60, Mix(ELINE, EGREY, .3)); var eye = Skin(field, C(.0400, .4260, .3180), Sculpt.Unit(C(.93, .06, .36))); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 5; k++) Lock(m, C((eye[0] + .0010) * s, eye[1] + .0085, eye[2] - .006 + .0035 * k), Sculpt.Unit(C(s, -.15, .15 * (k - 2))), C(0, 1, 0), .0130, .0012, INK, 1, .2, true);
            m.Stick(new[] { C(0, .388, -.262), C(0, .350, -.296), C(.002, .285, -.302), C(-.002, .232, -.298) }, new[] { .0200, .0125, .0082, .0062 }, EGREY, t => 1, 8); for (int k = 0; k < 14; k++) { double w = k * 2.4; Lock(m, C(Math.Cos(w) * .003, .238, -.298 + Math.Sin(w) * .003), Sculpt.Unit(C(Math.Cos(w) * .14, -1, Math.Sin(w) * .14)), C(Math.Cos(w), 0, Math.Sin(w)), .046 + .014 * Sculpt.Dice(k, 371), .0040, C(.035, .028, .025), .9 + .4 * Sculpt.Dice(k, 372), 0, true); }
        }
        // an ear like a great leaf, its root in front, its upper edge rolled over; seen from both sides (drawn as it lies on the page: x forward, y up)
        static void ElephantEar(Sculpt m)
        {
            double[,] rim = { { .030, .060 }, { -.010, .098 }, { -.070, .112 }, { -.135, .104 }, { -.186, .070 }, { -.210, .018 }, { -.206, -.040 }, { -.184, -.092 }, { -.146, -.138 }, { -.104, -.170 }, { -.068, -.150 }, { -.034, -.104 }, { .000, -.062 }, { .028, -.030 } }; const int R = 14, N = 2 * R - 1, B = 7;
            double[] Rim(int k) { int i = k / 2; if (k % 2 == 0) return C(rim[i, 0], rim[i, 1], 0); int a = Math.Max(0, i - 1), d = Math.Min(R - 1, i + 2); double At(int c) => (9 * (rim[i, c] + rim[i + 1, c]) - rim[a, c] - rim[d, c]) / 16; return C(At(0), At(1), 0); }
            for (int face = 0; face < 2; face++)
            {
                int side = face == 0 ? 1 : -1, from = m.Count, first = m.Tri.Count; for (int b = 0; b <= B; b++) for (int k = 0; k < N; k++)
                {
                    var r = Rim(k); double t = b / (double)B, far = Math.Pow(t, .85), x = .028 + (r[0] - .028) * far, y = .012 + (r[1] - .012) * far, q = k * .5, top = Ease(0, 2, q) * Ease(5.6, 4, q), roll = Ease(.80, 1, t) * top; if (b == 0) y = .012 + (r[1] - .012) * .10;
                    double z = .010 * Math.Sin(q * 1.9) * t * t + .014 * Math.Sin(Math.PI * t * .8) + roll * .015 + (b == B ? -.004 : 0) + side * (.0050 - .0034 * t); y -= roll * .012; double vein = (1 - Ease(0, .42, Math.Abs(Math.Sin(q * 1.55 + .8 * t)))) * .20 * Ease(.12, .5, t) * Ease(1, .85, t);
                    m.Corner(C(x, y, z), C(0, 0, side), Mix(Mix(EGREY, EDUST, .30 + .4 * Dust(q * .7, t * 3, 3)), C(.46, .29, .24), Ease(.70, 1, t) * .50 + (side < 0 ? .14 : 0)), 1 - vein);
                }
                for (int b = 0; b < B; b++) for (int k = 0; k + 1 < N; k++) { int a = from + b * N + k; m.Face(a, a + 1, a + N); m.Face(a + 1, a + N + 1, a + N); } m.Light(from, first);
            }
        }
        static double Kneefold(double y, double z) => Math.Max(Math.Max(Groove(y + .104, .0090, 1), Groove(y + .134, .0085, .9)), Groove(y + .164, .0085, .8)) * Ease(-.030, .020, z);
        static void ElephantLeg(Sculpt m)
        {
            const double SOLE = -.2485; var bone = Sinews(C2(0, .0060, -.002, .0620), C2(0, -.0500, .000, .0570), C2(0, -.1100, .003, .0490), C2(0, -.1550, .004, .0460), C2(0, -.1950, .004, .0480), C2(0, -.2220, .006, .0530), C2(0, -.2560, .007, .0540)); double Pillar(double x, double y, double z) => Math.Max(Far(bone, x, y, z, .005) + .0036 * Kneefold(y, z), SOLE - y);
            int from = m.Count; Flesh(m, Pillar, C(-.074, -.2600, -.074), C(.074, .078, .080), .0136, (p, n) => Mix(Mix(Dusty(p, n, 5), ELINE, .5 * Kneefold(p[1], p[2])), EDUST, .6 * Ease(-.17, -.23, p[1])), (p, n) => .82 + .18 * Ease(SOLE, -.15, p[1])); for (int k = from; k < m.Count; k++) if (m.Pos[k * 3 + 1] < SOLE + .0012) m.Pos[k * 3 + 1] = SOLE; Nails(m, -.2345, .008, .0520, .0135, C(.58, .51, .42), 4);
        }
        // one piece of the trunk, as long, as high and as wide as 1; seven of them, one in the other, make it
        static void ElephantTrunk(Sculpt m)
        {
            var h = new Hide(new[,] { { -.46, 0, .16, .16, .16 }, { -.42, 0, .36, .36, .36 }, { -.30, 0, .480, .480, .480 }, { 0, 0, .497, .497, .497 }, { .30, 0, .480, .480, .480 }, { .42, 0, .36, .36, .36 }, { .46, 0, .16, .16, .16 } }); h.Draw(m, 14, 2, (u, w) => Mix(EGREY, EDUST, .25 + .45 * Ease(-.2, .9, Math.Sin(w)))); for (int k = 0; k < 4; k++) Crease(m, h, 2.35 + .43 * k, -.35, Math.PI + .35, .012, .045, ELINE, 397 + k, 14, .010);
        }
        static void ElephantTusks(Sculpt m) { foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0450 * s, .350, .352), C(.0530 * s, .322, .378), C(.0600 * s, .296, .408), C(.0655 * s, .281, .440), C(.0680 * s, .280, .468) }, new[] { .0135, .0130, .0112, .0080, .0030 }, C(.90, .84, .70), t => .82 + .20 * t, 9); }

        // ---- the giraffe: patches with pale lanes between them, laid over shoulder and haunch
        // round each of these places on a skin a patch that ends half a lane before the middle between it and the next place; a place of four numbers has none, it only bounds the others
        static void Mosaic(Sculpt m, Func<double, double, double, double> field, System.Collections.Generic.List<double[]> places, double lane, double most, Func<double[], double[]> paint, double off = .0014)
        {
            foreach (var p in places)
            {
                if (p.Length > 3) continue; var g = Slope(field, p); var a = Sculpt.Unit(Math.Abs(g[2]) < .9 ? C(-g[0] * g[2], -g[1] * g[2], 1 - g[2] * g[2]) : C(1 - g[0] * g[0], -g[1] * g[0], -g[2] * g[0])); var b = Rounding.Cross(g, a); var ring = new System.Collections.Generic.List<(double U, double V)>(); for (int k = 0; k < 8; k++) ring.Add((Math.Cos(k * Math.PI / 4) * most, Math.Sin(k * Math.PI / 4) * most));
                foreach (var q in places)
                {
                    if (q == p) continue; var d = Sculpt.Less(q, p); double far = Math.Sqrt(Rounding.Dot(d, d)), u = Rounding.Dot(d, a), v = Rounding.Dot(d, b), l = Math.Sqrt(u * u + v * v); if (far > 2.4 * most || l < far * .3) continue; u /= l; v /= l; double at = far / 2 - lane / 2; var cut = new System.Collections.Generic.List<(double U, double V)>();
                    for (int k = 0; k < ring.Count; k++) { var x = ring[k]; var y = ring[(k + 1) % ring.Count]; double dx = x.U * u + x.V * v - at, dy = y.U * u + y.V * v - at; if (dx <= 0) cut.Add(x); if (dx < 0 != dy < 0 && dx != dy) { double t = dx / (dx - dy); cut.Add((x.U + (y.U - x.U) * t, x.V + (y.V - x.V) * t)); } } ring = cut; if (ring.Count < 3) break;
                }
                if (ring.Count < 3) continue; double cu = 0, cv = 0; foreach (var x in ring) { cu += x.U / ring.Count; cv += x.V / ring.Count; } var edge = new System.Collections.Generic.List<(double U, double V)>(); for (int k = 0; k < ring.Count; k++) { var x = ring[k]; var y = ring[(k + 1) % ring.Count]; double du = y.U - x.U, dv = y.V - x.V; if (du * du + dv * dv < .0040 * .0040) { edge.Add((x.U + du * .5, x.V + dv * .5)); continue; } edge.Add((x.U + du * .16, x.V + dv * .16)); edge.Add((x.U + du * .84, x.V + dv * .84)); }      // the corners rounded off
                int On(double u, double v) { var o = C(p[0] + a[0] * u + b[0] * v, p[1] + a[1] * u + b[1] * v, p[2] + a[2] * u + b[2] * v); double[] n = g; for (int i = 0; i < 4; i++) { n = Slope(field, o); o = Plus(o, n, -field(o[0], o[1], o[2])); } return m.Corner(Plus(o, n, off), n, paint(o)); }
                int mid = On(cu, cv), inner = m.Count, N = edge.Count; foreach (var x in edge) On(cu + (x.U - cu) * .55, cv + (x.V - cv) * .55); foreach (var x in edge) On(x.U, x.V); for (int k = 0; k < N; k++) { int q = (k + 1) % N; m.Face(mid, inner + k, inner + q); m.Face(inner + k, inner + N + k, inner + q); m.Face(inner + q, inner + N + k, inner + N + q); }
            }
        }
        // a place more, unless it is too near to another
        static void Strew(System.Collections.Generic.List<double[]> places, double[] p, double apart) { foreach (var q in places) { var d = Sculpt.Less(p, q); if (Rounding.Dot(d, d) < apart * apart) return; } places.Add(p); }
        // all places from `held` on move away from their neighbours along the skin, so that their patches are of one size
        static void Spaced(Func<double, double, double, double> field, System.Collections.Generic.List<double[]> places, int held, double apart)
        {
            for (int round = 0; round < 6; round++) for (int k = held; k < places.Count; k++)
            {
                var p = places[k]; var push = C(0, 0, 0); foreach (var q in places) { if (q == p) continue; var d = Sculpt.Less(p, q); double far = Math.Sqrt(Rounding.Dot(d, d)); if (far < apart * 1.5 && far > 1e-9) push = Plus(push, d, (1 - far / (apart * 1.5)) / far); }
                p = Plus(p, push, .22 * apart); for (int i = 0; i < 3; i++) p = Plus(p, Slope(field, p), -field(p[0], p[1], p[2])); places[k] = p;
            }
        }
        internal static Func<double, double, double, double> GiraffeField()
        {
            var trunk = Along(new[,] { { -.166, .662, .058, .058, .064 }, { -.130, .670, .080, .078, .084 }, { -.070, .678, .090, .088, .092 }, { .000, .684, .092, .092, .100 }, { .070, .698, .088, .098, .110 }, { .125, .722, .070, .086, .100 }, { .155, .742, .054, .068, .080 } }); var chest = new Sinew(0, .6760, .1300, .0720, 0, .7500, .1690, .0620); Sinew[] haunch = Sinews(C2(.0340, .6800, -.1240, .0760), C2(.0560, .6050, -.1220, .0540), C2(.0600, .5500, -.1200, .0420)), blade = Sinews(C2(.0320, .7150, .1080, .0740), C2(.0550, .6350, .1180, .0520), C2(.0600, .5700, .1200, .0410));
            return (x, y, z) => { x = Math.Abs(x); double d = trunk(x, y, z); if (z > .05) d = Melted(d, chest.Far(x, y, z), .030); return Melted(d, Far(z < 0 ? haunch : blade, x, y, z, .010), .032); };
        }
        static double[] Patched(double[] p, double pale) => Mix(GPATCH, C(.50, .23, .075), pale);
        static void GiraffeBody(Sculpt m)
        {
            var field = GiraffeField(); Flesh(m, field, C(-.130, .480, -.255), C(.130, .850, .264), .0178, (p, n) => Mix(GCREAM, GSOCK, Ease(.3, .9, -n[1])), (p, n) => Open(field, p, n, .034, .76)); var at = new System.Collections.Generic.List<double[]>();
            foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) for (int k = 0; k < 4; k++) { var d = C(s * Math.Cos(k * 1.5 - 1.5), 0, Math.Sin(k * 1.5 - 1.5)); at.Add(Skin(field, C(.060 * s, .588, .120 * e), d)); var low = Skin(field, C(.060 * s, .548, .120 * e), d); at.Add(C2(low[0], low[1], low[2], 1)); } int held = at.Count;
            for (int k = 0; k < 700; k++) { double z = -.175 + .350 * ((k * .7548777 + .3) % 1), a = 2 * Math.PI * ((k * .5698403 + .7) % 1), on = z < -.10 ? -1.6 * Sculpt.Dice(k, 301) : z > .10 ? 1.6 * Sculpt.Dice(k, 301) : 0; Strew(at, Skin(field, C(0, .690 + .25 * Math.Max(0, z), z), C(Math.Cos(a), Math.Sin(a), on)), .0500); }
            Spaced(field, at, held, .0560); at.RemoveAll(p => p.Length < 4 && p[1] < .572); Mosaic(m, field, at, .0090, .040, p => Patched(p, Ease(.640, .560, p[1])), .0021);
            m.Stick(new[] { C(0, .706, -.190), C(0, .690, -.226), C(0, .600, -.226), C(0, .515, -.220) }, new[] { .0130, .0090, .0062, .0045 }, GCREAM, t => 1, 7); for (int k = 0; k < 16; k++) { double w = k * 2.4; Lock(m, C(Math.Cos(w) * .004, .520 - .003 * (k % 4), -.220 + Math.Sin(w) * .004), Sculpt.Unit(C(Math.Cos(w) * .16, -1, Math.Sin(w) * .16)), C(Math.Cos(w), 0, Math.Sin(w)), .062 + .016 * Sculpt.Dice(k, 305), .0052, C(.030, .018, .012), .9 + .4 * Sculpt.Dice(k, 306), 0, true); }
        }
        internal static Func<double, double, double, double> GiraffeSkull()
        {
            Sinew crown = new Sinew(0, .6620, -.0160, .0330, 0, .6620, .0280, .0335), nape = new Sinew(0, .6480, .0000, .0300, 0, .6080, .0100, .0275), cheek = new Sinew(.0120, .6400, .0180, .0250, .0080, .6240, .0720, .0190), bridge = new Sinew(0, .6590, .0480, .0280, 0, .6220, .1480, .0180), muzzle = new Sinew(.0060, .6180, .1380, .0180, .0080, .6060, .1760, .0170), chin = new Sinew(0, .6060, .1080, .0140, 0, .5930, .1720, .0110), brow = new Sinew(.0225, .6740, .0400, .0110, .0235, .6700, .0620, .0085), root = new Sinew(.0170, .6880, -.0060, .0130, .0190, .7000, -.0080, .0110), bump = new Sinew(0, .6830, .0440, .0110, 0, .6790, .0560, .0090);
            return (x, y, z) => { x = Math.Abs(x); double h = Melted(Melted(crown.Far(x, y, z), nape.Far(x, y, z), .016), Melted(cheek.Far(x, y, z), bridge.Far(x, y, z), .016), .018); h = Melted(Melted(h, muzzle.Far(x, y, z), .014), chin.Far(x, y, z), .008); return Melted(h, Math.Min(brow.Far(x, y, z), Math.Min(root.Far(x, y, z), bump.Far(x, y, z))), .010); };
        }
        static void GiraffeHead(Sculpt m)
        {
            var field = GiraffeSkull(); double[] tan = C(.64, .40, .165), look = C(.88, .10, .42); var eye = Skin(field, C(.0140, .6600, .0560), Sculpt.Unit(look)); double Off(double[] p) { double a = Math.Abs(p[0]) - eye[0], b = p[1] - eye[1], c = p[2] - eye[2]; return Math.Sqrt(a * a + b * b + c * c); }
            Flesh(m, field, C(-.052, .568, -.060), C(.052, .722, .204), .0076, (p, n) => Mix(Mix(Mix(tan, C(.42, .20, .070), .7 * Ease(.55, .95, n[1]) * Ease(.120, .060, p[2])), GSOCK, Math.Max(.85 * Ease(.1, .8, -n[1]), .7 * Ease(.022, .012, Off(p)))), C(.60, .46, .34), Ease(.140, .172, p[2])), (p, n) => Open(field, p, n, .013, .78));
            Peepers(m, field, C(.0140, .6600, .0560), look, .0098, null, 0, C(.16, .085, .045), .82); foreach (int s in new[] { -1, 1 })
            {
                for (int k = 0; k < 6; k++) Lock(m, C((eye[0] + .0020) * s, eye[1] + .0085 - .0004 * k, eye[2] - .008 + .0032 * k), Sculpt.Unit(C(s, .20, .16 * (k - 2.5))), C(0, 1, 0), .0125, .0016, INK, 1, .2, true);
                var hole = Skin(field, C(.0070 * s, .6120, .1720), C(s * .75, .55, .55)); var g = Slope(field, hole); for (int k = 0; k < 2; k++) Ball(m, hole[0] - g[0] * .0026, hole[1] - g[1] * .0026, hole[2] - g[2] * .0026, .0030, .0034 - .0008 * k, .0062 - .0014 * k, k == 0 ? C(.20, .12, .08) : INK);
                m.Stick(new[] { C(.0180 * s, .688, -.007), C(.0215 * s, .716, -.012), C(.0235 * s, .744, -.016) }, new[] { .0110, .0084, .0086 }, C(.56, .32, .12), t => 1, 9); Ball(m, .0236 * s, .7490, -.0165, .0118, .0110, .0118, INK); for (int k = 0; k < 10; k++) { double w = k * 2.4; Lock(m, C(.0236 * s + Math.Cos(w) * .008, .7500, -.0165 + Math.Sin(w) * .008), Sculpt.Unit(C(Math.Cos(w) * .5, 1, Math.Sin(w) * .5)), C(Math.Cos(w), 0, Math.Sin(w)), .0110, .0042, INK, 1.2, 0, true); }
                var lip = new double[7][]; for (int k = 0; k < 7; k++) { double t = k / 6.0; lip[k] = Skin(field, C(0, .5985 + .0040 * t, .1760 - .0520 * t), C(s * Math.Min(1, 2.6 * t), -.10, 1.2 * (1 - t) * (1 - t))); } m.Stick(lip, new[] { .0010, .0014, .0014, .0013, .0012, .0010, .0004 }, C(.16, .09, .06), t => 1, 4);
                for (int k = 0; k < 6; k++) { var p = Skin(field, C(.006 * s, .634 + .012 * (k % 2) - .004 * (k / 2), .008 + .020 * (k / 2)), C(s, -.25, 0)); if (Off(p) > .019) Splash(m, field, p, .0072 - .0008 * (k / 2), 1.2, C(.42, .19, .06), .0008, 320 + k, 8); }
            }
            Ears(m, C(.0270, .6720, -.0200), C(1, .30, -.30), C(0, .25, 1), .052, .0165, C(.66, .43, .19), C(.80, .66, .48));
        }
        static void GiraffeLeg(Sculpt m)
        {
            var bone = Sinews(C2(0, .0150, .000, .0440), C2(0, -.0700, -.001, .0390), C2(0, -.1700, -.003, .0275), C2(0, -.2450, .001, .0240), C2(0, -.2850, .004, .0262), C2(0, -.3150, .002, .0215), C2(0, -.3700, -.002, .0160), C2(0, -.4900, -.002, .0155), C2(0, -.5360, .001, .0192), C2(0, -.5520, .004, .0195)); double Leg(double x, double y, double z) => Far(bone, x, y, z, .005); Flesh(m, Leg, C(-.056, -.585, -.056), C(.056, .072, .056), .0116, (p, n) => Mix(GCREAM, GSOCK, Ease(-.20, -.36, p[1])), (p, n) => .84 + .16 * Ease(-.56, -.42, p[1])); var at = new System.Collections.Generic.List<double[]>(); int o = 0;
            for (int row = 0; row < 8; row++) for (int k = 0; k < 4; k++, o++) { double y = -.020 - .0400 * row + .012 * (Sculpt.Dice(o, 321) - .5), a = Math.PI / 2 * (k + row % 2 * .5 + .3 * (Sculpt.Dice(o, 322) - .5)); at.Add(Skin(Leg, C(0, y, 0), C(Math.Cos(a), 0, Math.Sin(a)))); } Mosaic(m, Leg, at, .0085, .026, p => Patched(p, Ease(-.16, -.30, p[1])), .0012);
            foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0095 * s, -.548, .004), C(.0115 * s, -.566, .006), C(.0125 * s, -.5795, .009) }, new[] { .0125, .0140, .0148 }, C(.045, .030, .022), t => 1, 8);
        }

        // ---- the hippopotamus: the upper head and the jaw part at the lips
        static readonly double[] BGMHIDE = { .235, .175, .215 }, BGMPINK = { .47, .285, .300 }, BGMLINE = { .135, .095, .120 };
        static double[] Hippoed(double[] p, double[] n, double seed) => Mix(BGMHIDE, C(.33, .265, .325), TerraMath.Clamp((.50 + .30 * Math.Sin(p[2] * 15 + 1.6 * Math.Sin(p[0] * 17 + seed)) + .20 * Math.Sin(p[0] * 27 - p[2] * 21 + seed)) * Ease(-.3, .8, n[1]), 0, 1));
        static double HippoFold(double x, double y, double z) => Math.Max(Math.Max(Groove(z - .168 - .35 * y, .0140, 1), Groove(z - .206 - .30 * y, .0130, 1)), Groove(z - .242 - .25 * y, .0120, .9)) * Ease(-.06, -.01, y);
        internal static Func<double, double, double, double> HippoField()
        {
            var trunk = Along(new[,] { { -.246, .000, .088, .072, .078 }, { -.210, .002, .124, .098, .104 }, { -.155, .004, .142, .108, .114 }, { -.020, .002, .152, .108, .120 }, { .100, .010, .142, .106, .118 }, { .190, .018, .118, .092, .104 }, { .270, .020, .094, .072, .080 } }); Sinew haunch = new Sinew(.0800, .0020, -.1900, .0800, .0900, -.0340, -.1500, .0700), blade = new Sinew(.0700, .0240, .1150, .0800, .0880, -.0300, .1300, .0680);
            return (x, y, z) => { x = Math.Abs(x); return Melted(trunk(x, y, z), (z < 0 ? haunch : blade).Far(x, y, z), .034) + .0060 * HippoFold(x, y, z); };
        }
        static void HippoBody(Sculpt m)
        {
            var field = HippoField(); Flesh(m, field, C(-.195, -.165, -.366), C(.195, .150, .355), .0195, (p, n) => Mix(Mix(Hippoed(p, n, 1), BGMPINK, .75 * Ease(.30, .85, -n[1])), BGMLINE, .55 * HippoFold(p[0], p[1], p[2])), (p, n) => Open(field, p, n, .050, .74));
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 10; k++) { const int N = 8; var from = new double[N][]; var way = new double[N][]; var wide = new double[N]; double z = -.230 + .036 * k, a0 = 1.1 - .7 * Sculpt.Dice(k, 541), a1 = a0 - .4 - .4 * Sculpt.Dice(k, 542); for (int q = 0; q < N; q++) { double t = q / (N - 1.0), a = a0 + (a1 - a0) * t; from[q] = C(0, .004, z + .012 * Math.Sin(t * 3 + k)); way[q] = C(Math.Cos(a) * s, Math.Sin(a), 0); wide[q] = .0020 * Math.Sin(Math.PI * Math.Min(1, .06 + t * .92)) + .0002; } Ribbon(m, field, from, way, wide, Mix(BGMLINE, BGMHIDE, .4), .0013); }
            m.Stick(new[] { C(0, .034, -.320), C(0, .016, -.346), C(0, -.014, -.348) }, new[] { .018, .012, .007 }, BGMHIDE, t => 1, 8);
        }
        const double HIPLIP = -.0240;
        internal static Func<double, double, double, double> HippoSkull(bool whole = false)
        {
            Sinew crown = new Sinew(.0200, .0140, -.0200, .0580, .0220, .0160, .0500, .0520), cheek = new Sinew(.0440, -.0020, -.0100, .0460, .0420, -.0060, .0500, .0420), bridge = new Sinew(.0200, .0140, .0700, .0420, .0260, .0100, .1500, .0400), muzzle = new Sinew(.0420, -.0020, .1760, .0500, .0460, -.0060, .2120, .0460), lip = new Sinew(0, -.0020, .1900, .0480, 0, -.0060, .2160, .0420), nose = new Sinew(.0330, .0440, .1960, .0200, .0350, .0460, .2180, .0180), mound = new Sinew(.0530, .0620, .0180, .0250, .0540, .0640, .0420, .0220);
            return (x, y, z) => { x = Math.Abs(x); double h = Melted(Melted(crown.Far(x, y, z), cheek.Far(x, y, z), .024), bridge.Far(x, y, z), .028); h = Melted(h, Melted(muzzle.Far(x, y, z), lip.Far(x, y, z), .020), .026); h = Melted(Melted(h, nose.Far(x, y, z), .012), mound.Far(x, y, z), .012); return whole ? h : Math.Max(h, HIPLIP - y); };
        }
        static void HippoHead(Sculpt m)
        {
            double[] gum = C(.62, .235, .240); var field = HippoSkull(); var whole = HippoSkull(true); double Pit(double[] p) { double a = Math.Abs(p[0]) - .054, b = p[1] - .066, c = p[2] - .034; return Math.Sqrt(a * a + b * b + c * c); }
            Flesh(m, field, C(-.110, -.040, -.095), C(.110, .106, .274), .0112, (p, n) => n[1] < -.80 && p[1] < HIPLIP + .003 && p[2] > .030 ? gum : Mix(Hippoed(p, n, 2), BGMPINK, Math.Max(.60 * Ease(.120, .215, p[2]) * Ease(.050, .010, p[1]), Math.Max(.45 * Ease(.010, -.020, p[1]), .55 * Ease(.030, .018, Pit(p)) * Ease(.075, .062, p[1])))), (p, n) => Open(field, p, n, .022, .74));
            Peepers(m, field, C(.0530, .0660, .0320), C(.86, .20, .46), .0118, C(.34, .17, .075), .62, Mix(BGMLINE, BGMHIDE, .4)); foreach (int s in new[] { -1, 1 })
            {
                var hole = Skin(field, C(.0350 * s, .0460, .2160), C(s * .25, .75, .62)); var g = Slope(field, hole); for (int k = 0; k < 2; k++) Ball(m, hole[0] - g[0] * .0062, hole[1] - g[1] * .0062, hole[2] - g[2] * .0062, .0098 - .0016 * k, .0078, .0078 + .0002 * k, k == 0 ? BGMLINE : C(.045, .025, .030));
                m.Stick(new[] { C(.0680 * s, -.0180, .2150), C(.0700 * s, -.0420, .2200), C(.0680 * s, -.0560, .2160) }, new[] { .0115, .0095, .0040 }, C(.90, .85, .70), t => 1, 8); m.Stick(new[] { C(.0230 * s, -.0180, .2300), C(.0230 * s, -.0380, .2350) }, new[] { .0080, .0050 }, C(.90, .85, .70), t => 1, 7);
                for (int k = 0; k < 16; k++) { double u = (k * .7549) % 1, w = (k * .5698) % 1; var p = Skin(whole, C(.034 * s, -.012 + .026 * u, .196), C(s * (.1 + 1.3 * w), 0, 1)); var o = Slope(whole, p); Lock(m, p, Sculpt.Unit(C(o[0], o[1] - .35, o[2])), C(0, 1, 0), .0170, .0011, C(.10, .070, .070), 1, .3, true); }
            }
            Dish(m, C(.0620, .0560, -.0260), C(.62, 1, -.20), C(.55, .10, 1), .0400, .0165, .0070, BGMHIDE, C(.52, .30, .30));
        }
        static void HippoJaw(Sculpt m)
        {
            Sinew back = new Sinew(.0500, -.0360, -.0040, .0300, .0540, -.0380, .1600, .0330), front = new Sinew(.0540, -.0360, .1700, .0360, .0500, -.0340, .2120, .0360), floor = new Sinew(0, -.0400, .0040, .0310, 0, -.0400, .2140, .0330); double Whole(double x, double y, double z) { x = Math.Abs(x); return Melted(Melted(back.Far(x, y, z), front.Far(x, y, z), .020), floor.Far(x, y, z), .030); } double Field(double x, double y, double z) => Math.Max(Whole(x, y, z), y - HIPLIP - .0010);
            double[] gum = C(.62, .235, .240); Flesh(m, Field, C(-.102, -.088, -.046), C(.102, -.012, .262), .0112, (p, n) => n[1] > .80 && p[1] > HIPLIP - .003 ? Mix(BGMPINK, gum, Ease(-.006, -.013, Whole(p[0], p[1], p[2]))) : Mix(Hippoed(p, n, 4), BGMPINK, .50 + .30 * Ease(.1, .8, -n[1])), (p, n) => .80 + .20 * Ease(-.6, .2, n[1])); Orb(m, C(0, -.0230, .110), .0420, .0100, .0800, y => C(.70, .29, .29), 12, 6);
            foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(.0640 * s, -.0300, .1990), C(.0700 * s, .0020, .2100), C(.0690 * s, .0220, .2080), C(.0650 * s, .0340, .2000) }, new[] { .0130, .0120, .0088, .0026 }, C(.90, .85, .70), t => .86 + .16 * t, 8); m.Stick(new[] { C(.0200 * s, -.0280, .2220), C(.0200 * s, -.0040, .2360), C(.0200 * s, .0060, .2400) }, new[] { .0078, .0066, .0026 }, C(.90, .85, .70), t => 1, 7); for (int k = 0; k < 4; k++) Ball(m, .0600 * s, -.0215, .062 + .024 * k, .0090, .0080, .0105, C(.86, .80, .66)); }
        }
    }
}
