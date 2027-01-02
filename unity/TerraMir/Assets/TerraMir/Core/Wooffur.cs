// Step U1276: the hair of the dogs one plays with (Core/Woofware), and the skin that goes with the bones (Core/Woofpose): four bones for each corner. The shader TerraMir/Fur draws the skin and, one over the other, shells of it that are cut up into hairs.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    // a skin with bones in it: Rest: how it lies as the dog stands; Bone, Much: four bones for each corner and how much of each
    public sealed class Woofskin { public Pussskin Rest; public int[] Bone; public double[] Much; }

    public static partial class Herds
    {
        public const int WOOFHEAD = 0, WOOFCHIN = 1, WOOFEARL = 2, WOOFEARR = 3, WOOFLIDU = 4, WOOFLIDD = 5, WOOFPIECES = 6;
        static double WoofShag(int kind) => kind switch { 0 => 1.20, 1 => .92, 2 => 1.05, 3 => 1.25, 4 => .95, _ => 1.15 };      // how long its hair is
        static Pussskin WoofCombed(Sculpt m, Func<double[], double[], double[], double> hair)
        {
            var r = new Pussskin { Pos = m.Pos, Nor = m.Nor, Col = m.Col, Tri = m.Tri, Comb = new double[m.Count * 4] }; double[] p = new double[3], n = new double[3], way = new double[3]; for (int k = 0; k < m.Count; k++)
            {
                for (int q = 0; q < 3; q++) { p[q] = m.Pos[k * 3 + q]; n[q] = m.Nor[k * 3 + q]; way[q] = 0; } double far = hair(p, n, way), into = way[0] * n[0] + way[1] * n[1] + way[2] * n[2]; for (int q = 0; q < 3; q++) way[q] -= n[q] * into; double w = Math.Sqrt(way[0] * way[0] + way[1] * way[1] + way[2] * way[2]); for (int q = 0; q < 3; q++) r.Comb[k * 4 + q] = w < 1e-6 ? 0 : way[q] / w; r.Comb[k * 4 + 3] = far;
            }
            return r;
        }
        static Sculpt WoofSculpt() => new Sculpt(new List<double>(), new List<double>(), new List<double>(), new List<int>());
        // trunk, neck and legs
        public static Woofskin Woofhide(int kind, double cell = .0068)
        {
            var m = WoofSculpt(); WoofHideshape(m, kind, cell); double shag = WoofShag(kind); var r = new Woofskin { Rest = WoofCombed(m, (p, n, way) => WoofHair(p, n, way) * shag) }; Woofweights(m, out r.Bone, out r.Much); return r;
        }
        static void WoofHideshape(Sculpt m, int kind, double cell) { var field = WoofHide(); Flesh(m, field, C(-.072, -.008, -.146), C(.072, .285, .156), cell, WoofHidecoat(kind), (p, n) => Open(field, p, n, .026, .66)); for (int k = 0; k < m.Count; k++) if (m.Pos[k * 3 + 1] < .0012) m.Pos[k * 3 + 1] = 0; }
        // from the nape over the back to the tail, down the breast and the thighs; short on the legs, hardly any on the paws
        static double WoofHair(double[] p, double[] n, double[] way)
        {
            double x = Math.Abs(p[0]), y = p[1], z = p[2], leg = Ease(.118, .096, y), chest = Ease(.2, .8, n[2]) * Ease(.040, .070, z) * (1 - leg), belly = Ease(.3, .8, -n[1]) * (1 - leg), thigh = Ease(-.1, -.8, n[2]) * Ease(-.060, -.090, z) * Ease(.060, .100, y), neck = Ease(.185, .215, y) * Ease(.05, .08, z);
            way[0] = p[0] * 2; way[1] = -.55 - 1.2 * chest - leg * 3 - .8 * neck; way[2] = -1 + .6 * chest + .9 * leg * Ease(.2, .8, n[2]); return (.0092 + .0085 * chest + .0040 * belly + .0060 * thigh + .0040 * neck) * (1 - leg) + leg * (.0052 * Ease(.022, .046, y) + .0026 * Ease(.046, .070, y) + .0012);
        }
        static double WoofHeadhair(double[] p, double[] n, double[] way)
        {
            double x = Math.Abs(p[0]), y = p[1], z = p[2], eye = Round1(x, y, z, WOOFEYE[0], WOOFEYE[1], WOOFEYE[2]); way[0] = p[0]; way[1] = y - .0180; way[2] = z - .0900; double l = Math.Sqrt(way[0] * way[0] + way[1] * way[1] + way[2] * way[2]) + 1e-9; for (int q = 0; q < 3; q++) way[q] /= l; way[1] -= .55 * Ease(.030, .004, y) + .2;
            double far = .0076 + .0080 * Ease(.022, .036, x) * Ease(.036, .012, y) * Ease(.044, .018, z) + .0060 * Ease(.000, -.022, y); far = .0021 + (far - .0021) * Ease(.0170, .0265, eye) * Ease(.062, .030, z + .2 * Math.Max(0, .03 - y)); far *= Ease(.0148, .0162, eye); double nose = Round1(p[0], y, z, 0, .0200, .0890); far *= Ease(.0125, .0160, nose); return far * (1 - .9 * Ease(.45, .8, -n[1]) * Ease(.046, .054, z) * Ease(.0135, .0100, x));
        }
        public static Pussskin Woofpiece(int piece, int kind)
        {
            var m = WoofSculpt(); double shag = WoofShag(kind); switch (piece)
            {
                case WOOFHEAD: WoofHead(m, kind); return WoofCombed(m, (p, n, way) => WoofHeadhair(p, n, way) * (.6 + .4 * shag));
                case WOOFCHIN: WoofJaw(m, kind); return WoofCombed(m, (p, n, way) => { way[1] = -.5; way[2] = -1; return n[1] > .25 ? 0 : .0034 * Ease(.25, -.2, n[1]) * Ease(.058, .046, p[2]) + .0008; });
                case WOOFLIDU: case WOOFLIDD: WoofLid(m, kind, piece == WOOFLIDD); return WoofCombed(m, (p, n, way) => { way[0] = p[0] * 12; way[1] = piece == WOOFLIDU ? 1 : -1; return .0017 * Ease(.18, .38, Math.Abs(Math.Atan2(p[1], Math.Max(1e-4, p[2])))); });
                default: { int s = piece == WOOFEARL ? 1 : -1; bool stands = Pricked(kind); WoofEar(m, kind, s); return WoofCombed(m, (p, n, way) => { if (stands) { way[0] = .2 * s; way[1] = 1; return n[2] > .05 ? 0 : .0046 * Ease(.0480, .0300, p[1]); } way[1] = -1; way[0] = .2 * s * Ease(-.005, .005, p[1]); return n[0] * s < -.05 ? 0 : (.0054 + .0035 * Ease(-.020, -.045, p[1])) * shag; }); }
            }
        }
        // the tail, bent anew in each frame like a cat's (Pussbend), but bushy
        public static double Woofwide(double t) => .0120 - .0050 * t - (t > .90 ? .0040 * (t - .90) / .10 : 0);
        public static Pussskin Wooftail(int kind)
        {
            double[] coat = WoofBase(kind), dim = WoofDim(kind), pale = WoofPale(kind); var r = Pusstail(0); double shag = WoofShag(kind); for (int k = 0; k < r.Comb.Length / 4; k++) { double t = Math.Min(1, k / TAILW / (TAILS - 1.0)); double[] c = kind switch { 2 => Mix(dim, coat, Ease(.25, .40, t)), 3 => Mix(dim, pale, Ease(.72, .90, t)), 4 => Mix(coat, pale, Ease(.70, .80, t)), 1 => Mix(coat, C(.80, .76, .70), Ease(.90, .97, t)), _ => Mix(Mix(coat, dim, .3), pale, .65 * Ease(.3, .9, t)) }; for (int q = 0; q < 3; q++) r.Col[k * 3 + q] = c[q]; r.Comb[k * 4 + 3] = (.0085 + .0130 * Math.Sin(Math.PI * Math.Min(1, .12 + t * .80))) * shag; } return r;
        }

        // where the corners of the skin are with the bones so: places, normals and the way the hair lies (three numbers each)
        public static void Woofbend(Woofskin s, double[][] bones, double[] pos, double[] nor, double[] way)
        {
            var rp = s.Rest.Pos; var rn = s.Rest.Nor; var rc = s.Rest.Comb; int n = s.Much.Length / 4; for (int k = 0; k < n; k++)
            {
                double x = rp[k * 3], y = rp[k * 3 + 1], z = rp[k * 3 + 2], a = rn[k * 3], b = rn[k * 3 + 1], c = rn[k * 3 + 2], u = rc[k * 4], v = rc[k * 4 + 1], w = rc[k * 4 + 2], px = 0, py = 0, pz = 0, nx = 0, ny = 0, nz = 0, wx = 0, wy = 0, wz = 0; for (int q = 0; q < 4; q++)
                {
                    double g = s.Much[k * 4 + q]; if (g <= 0) continue; var m = bones[s.Bone[k * 4 + q]]; px += g * (m[0] * x + m[4] * y + m[8] * z + m[12]); py += g * (m[1] * x + m[5] * y + m[9] * z + m[13]); pz += g * (m[2] * x + m[6] * y + m[10] * z + m[14]); nx += g * (m[0] * a + m[4] * b + m[8] * c); ny += g * (m[1] * a + m[5] * b + m[9] * c); nz += g * (m[2] * a + m[6] * b + m[10] * c); wx += g * (m[0] * u + m[4] * v + m[8] * w); wy += g * (m[1] * u + m[5] * v + m[9] * w); wz += g * (m[2] * u + m[6] * v + m[10] * w);
                }
                double l = Math.Sqrt(nx * nx + ny * ny + nz * nz); if (l < 1e-9) l = 1; int o = k * 3; pos[o] = px; pos[o + 1] = py; pos[o + 2] = pz; nor[o] = nx / l; nor[o + 1] = ny / l; nor[o + 2] = nz / l; way[o] = wx; way[o + 1] = wy; way[o + 2] = wz;
            }
        }

        // ---- the whole dog holding itself so, without its hair: for shelves and lists
        public static void WoofWhole(Sculpt m, int kind, Woofpose pose, double cell = .0076, double shut = .12)
        {
            var b = new Woofbones(); b.Set(pose); var skin = Woofhide(kind, cell); int n = skin.Much.Length / 4, first = m.Count; double[] pos = new double[n * 3], nor = new double[n * 3]; Woofbend(skin, b.At, pos, nor, new double[n * 3]); for (int k = 0; k < n; k++) m.Corner(C(pos[k * 3], Math.Max(0, pos[k * 3 + 1]), pos[k * 3 + 2]), C(nor[k * 3], nor[k * 3 + 1], nor[k * 3 + 2]), C(skin.Rest.Col[k * 3], skin.Rest.Col[k * 3 + 1], skin.Rest.Col[k * 3 + 2])); foreach (int t in skin.Rest.Tri) m.Tri.Add(first + t);
            var tail = Wooftail(kind); double[] tp = new double[tail.Comb.Length / 4 * 3], tn = new double[tp.Length]; Pussbend(b.Tail, tp, tn, tail.Comb, t => Woofwide(t) + .0060 * Math.Sin(Math.PI * Math.Min(1, .1 + t * .85))); first = m.Count; for (int k = 0; k < tp.Length / 3; k++) m.Corner(C(tp[k * 3], tp[k * 3 + 1], tp[k * 3 + 2]), C(tn[k * 3], tn[k * 3 + 1], tn[k * 3 + 2]), C(tail.Col[k * 3], tail.Col[k * 3 + 1], tail.Col[k * 3 + 2])); foreach (int t in tail.Tri) m.Tri.Add(first + t);
            void Put(double[] at, Action<Sculpt> draw) { var o = C(at[12], at[13], at[14]); Posed(m, o, C(at[4], at[5], at[6]), C(at[8], at[9], at[10]), draw); } Put(b.Head, q => WoofHeadset(q, kind, shut, .0054)); Put(b.Jaw, q => { WoofJaw(q, kind, .0050); if (pose[Woofpose.MOUTH] > .2) WoofTongue(q); }); foreach (int s in new[] { -1, 1 }) Put(b.Ear[s > 0 ? 0 : 1], q => WoofEar(q, kind, s));
        }
        // for «Занятия»: a dog with its stick in the grass
        public static void Toydog(Sculpt m) { Toylawn(m, 1276); Toy(m, "own_dg_dog0", C(-.05, .004, -.05), 2.3, .45, 0, 0); Toy(m, "own_dg_stick", C(.20, .020, .22), 2.3, .35, 0, 0); }
        // for the shelf each holds itself in its own way
        static Woofpose WoofPlaced(int kind) { var p = kind switch { 1 => Woofpose.Give(1), 2 => Woofpose.Sit(), 3 => Woofpose.Stand(), 4 => Woofpose.Bow(), 5 => Woofpose.Lie(), _ => Woofpose.Sit() }; p[Woofpose.MOUTH] = kind is 0 or 4 ? .8 : 0; return p; }
        static double[] WoofLook(int s) => Sculpt.Unit(C(.40 * s, .06, 1));
        static void WoofHeadset(Sculpt m, int kind, double shut, double cell)
        {
            WoofHead(m, kind, cell); WoofFace(m, kind); foreach (int s in new[] { -1, 1 }) { var look = WoofLook(s); var side = Sculpt.Unit(Rounding.Cross(C(0, 1, 0), look)); var up = Rounding.Cross(look, side); var at = C(WOOFEYE[0] * s, WOOFEYE[1], WOOFEYE[2]); Posed(m, at, up, look, q => { WoofEye(q, kind); WoofGlint(q); }); double o = 1.10 * (1 - shut); Posed(m, at, Tilted(up, look, o), Tilted(look, up, -o), q => WoofLid(q, kind, false)); double l = .72 - .3 * shut; Posed(m, at, Tilted(up, look, -l), Tilted(look, up, l), q => WoofLid(q, kind, true)); }
        }
    }
}
