// Step U1164: the tapir and her calf, the giant anteater, the baboon and the bat-eared fox are of one skin each. Until now each was a barrel with a head stuck to it: the tapir's thighs were balls glued to its flanks,
// the anteater's black band lay on it like tape. The tapir has a crest from its brow over an arched neck and a nose that hangs over its lip, the anteater a head that runs out of the neck into a long tube and forelegs of a
// bear, the baboon shoulders, a brow and two ridges along its muzzle. As large as before, turning about the same points.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // ---- tapirs: the mother dark, her calf in light dashes and dots
        internal static Func<double, double, double, double> TapirField()
        {
            var trunk = Along(new[,] { { -.316, .452, .130, .122, .140 }, { -.240, .456, .156, .142, .164 }, { -.060, .438, .164, .146, .174 }, { .120, .430, .152, .144, .164 }, { .230, .448, .120, .126, .140 }, { .320, .470, .088, .104, .112 } });
            Sinew haunch = new Sinew(.0800, .4400, -.2500, .1080, .0960, .3200, -.2520, .0700), blade = new Sinew(.0740, .4300, .1960, .0960, .0960, .3200, .2360, .0660), neck = new Sinew(0, .4640, .2700, .1060, 0, .4740, .3900, .0840), skull = new Sinew(0, .4800, .4060, .0800, 0, .4560, .4900, .0610), face = new Sinew(0, .4380, .5000, .0560, 0, .3960, .5840, .0390),
                nose = new Sinew(0, .3900, .5860, .0370, 0, .3480, .6330, .0260), tip = new Sinew(0, .3480, .6330, .0250, 0, .3250, .6390, .0200), cheek = new Sinew(.0320, .4300, .4400, .0560, .0200, .4000, .5200, .0420), jaw = new Sinew(0, .3960, .4700, .0440, 0, .3500, .5760, .0240), crest = new Sinew(0, .5480, .4100, .0180, 0, .5820, .3000, .0170), nape = new Sinew(0, .5820, .3000, .0170, 0, .5720, .1800, .0140), brow = new Sinew(.0560, .4860, .4500, .0170, .0480, .4800, .4760, .0150);
            return (x, y, z) =>
            {
                x = Math.Abs(x); double d = Melted(trunk(x, y, z), (z < 0 ? haunch : blade).Far(x, y, z), .044); if (z < .10) return d; double h = Melted(Melted(skull.Far(x, y, z), cheek.Far(x, y, z), .030), face.Far(x, y, z), .030); h = Melted(Melted(h, Melted(nose.Far(x, y, z), tip.Far(x, y, z), .012), .022), jaw.Far(x, y, z), .014); h = Melted(h, brow.Far(x, y, z), .014);
                return Melted(Melted(Melted(d, neck.Far(x, y, z), .050), h, .030), Math.Min(crest.Far(x, y, z), nape.Far(x, y, z)), .050);
            };
        }
        static void TapirOf(Sculpt m, double[] fur, double[] dark, double[] pale, bool calf)
        {
            var field = TapirField(); double[] Coat(double[] p, double[] n) { double head = Ease(.34, .42, p[2]), dust = .5 + .5 * Math.Sin(p[2] * 23 + 2 * Math.Sin(p[1] * 19) + p[0] * 7); return Mix(Mix(Mix(fur, dark, .22 * dust + .45 * Ease(.2, .9, -n[1]) * (1 - head)), Mix(fur, pale, .30), head * Ease(.440, .385, p[1]) * Ease(.60, .54, p[2])), dark, .65 * Ease(.560, .625, p[2])); }
            Flesh(m, field, C(-.200, .232, -.486), C(.196, .612, .378), calf ? .0322 : .0290, Coat, (p, n) => Open(field, p, n, .060, .74), p => p[2] - .336); Flesh(m, field, C(-.110, .296, .316), C(.110, .600, .664), .0170, Coat, (p, n) => Open(field, p, n, .026, .78), p => .336 - p[2]);
            Peepers(m, field, C(.0600, .4680, .4600), C(1, .12, .42), .0125, C(.10, .055, .030), .52, Mix(dark, C(.02, .014, .012), .4)); Dish(m, C(.0560, .5320, .3600), C(.46, 1, -.16), C(.62, .05, 1), .0820, .0310, .0130, fur, C(.30, .21, .17));
            foreach (int s in new[] { -1, 1 })
            {
                for (int k = 0; k < 6; k++) Lock(m, C((.0920 + .0052 * (k - 2.5)) * s, .6030 - .0016 * Math.Abs(k - 2.5), .3470), Sculpt.Unit(C(s * (.40 + .10 * (k - 2.5)), 1, -.1)), C(0, 0, 1), .0150, .0062, C(.86, .81, .72), 1, 0, true);
                var hole = Skin(field, C(.0085 * s, .3330, .6330), C(s * .40, -.30, 1)); var g = Slope(field, hole); Ball(m, hole[0] - g[0] * .003, hole[1] - g[1] * .003, hole[2] - g[2] * .003, .0062, .0050, .0052, C(.010, .008, .008));
                var from = new double[8][]; var way = new double[8][]; var wide = new double[8]; for (int k = 0; k < 8; k++) { double t = k / 7.0; from[k] = C(0, .3440 + .050 * t, .5880 - .110 * t); way[k] = C(s, -.10, .30 * (1 - t)); wide[k] = .0024 * Math.Sin(Math.PI * Math.Min(1, .10 + .86 * t)); } Ribbon(m, field, from, way, wide, C(.012, .009, .008), .0008);
            }
            // the short upright mane along the crest
            for (int k = 0; k < 74; k++) { double z = .180 + .240 * k / 73, s = k % 2 * 2 - 1; var p = Skin(field, C(0, .500, z), C(s * .10, 1, 0)); Lock(m, C(p[0] + s * .002, p[1] - .006, p[2]), Sculpt.Unit(C(s * (.10 + .22 * Sculpt.Dice(k, 756)), 1, -.55)), C(s, .2, 0), .034, .0062, dark, .8 + .8 * Sculpt.Dice(k, 757), .05, true); }
            m.Stick(new[] { C(0, .496, -.424), C(0, .458, -.462), C(0, .420, -.464) }, new[] { .026, .017, .008 }, fur, t => 1, 8); if (!calf) return;
            // dashes in five rows along each flank, dots between them
            int n1 = 0; foreach (int s in new[] { -1, 1 }) for (int line = 0; line < 6; line++) for (int k = 0; k < 10; k++, n1++)
            {
                double z0 = -.350 + .062 * k + .030 * (line % 2) + .012 * (Sculpt.Dice(n1, 761) - .5), a = 1.22 - .34 * line, length = line % 2 == 0 ? .040 : .012; if (z0 > .270 - .010 * line) continue; const int N = 4; var from = new double[N][]; var way = new double[N][]; var wide = new double[N]; double fat = (line % 2 == 0 ? .0105 : .0095) * (.8 + .4 * Sculpt.Dice(n1, 762));
                for (int q = 0; q < N; q++) { double t = q / (N - 1.0); from[q] = C(0, .444, z0 + length * t); way[q] = C(Math.Cos(a) * s, Math.Sin(a) + .03 * t, 0); wide[q] = fat * Math.Sin(Math.PI * (.12 + .76 * t)); } Ribbon(m, field, from, way, wide, pale, .0020);
            }
        }
        // nothing of a leg goes deeper than its sole
        static void Flattened(Sculpt m, double sole) { for (int k = 0; k < m.Count; k++) m.Pos[k * 3 + 1] = Math.Max(m.Pos[k * 3 + 1], sole); }
        // a leg with its hip in the belly: three hoofs before, a pad behind them
        static void TapirLeg(Sculpt m)
        {
            double[] dark = C(.046, .034, .027), claw = C(.026, .020, .017); var bone = Sinews(C2(0, .010, 0, .0600), C2(0, -.090, -.004, .0540), C2(0, -.165, -.010, .0400), C2(0, -.235, -.006, .0335), C2(0, -.278, .006, .0370)); var toe = new Sinew[3]; for (int k = 0; k < 3; k++) toe[k] = new Sinew((k - 1) * .0190, -.2860, .0240, .0190, (k - 1) * .0235, -.2900, .0480 - .008 * Math.Abs(k - 1), .0165);
            double Field(double x, double y, double z) { double d = Far(bone, x, y, z, .010); if (y < -.22) { double e = 9; foreach (var one in toe) e = Math.Min(e, one.Far(x, y, z)); d = Melted(d, e, .012); } return Math.Max(d, -(y + .306)); }
            Flesh(m, Field, C(-.074, -.313, -.074), C(.074, .076, .078), .0130, (p, n) => Mix(dark, C(.075, .056, .044), .5 * Ease(-.30, .30, n[1]) + .3 * Ease(-.20, 0, p[1])), (p, n) => .80 + .20 * Ease(-.306, -.250, p[1])); for (int k = -1; k <= 1; k++) Orb(m, C(k * .0240, -.2925, .0560 - .008 * Math.Abs(k)), .0135, .0130, .0135, y => claw, 9, 6);
            Flattened(m, -.3060);
        }

        // ---- the giant anteater
        static readonly double[] ATRFUR = { .215, .175, .140 }, ATRLIGHT = { .43, .37, .29 }, ATRDARK = { .030, .024, .020 }, ATRWHITE = { .82, .77, .67 };
        internal static Func<double, double, double, double> AnteaterField()
        {
            var trunk = Along(new[,] { { -.360, .316, .050, .058, .066 }, { -.318, .316, .088, .090, .100 }, { -.200, .314, .122, .122, .132 }, { -.020, .308, .128, .124, .142 }, { .140, .318, .114, .122, .134 }, { .250, .332, .088, .100, .108 }, { .340, .344, .066, .078, .080 }, { .420, .350, .058, .064, .062 }, { .490, .344, .052, .054, .054 }, { .560, .328, .043, .044, .046 }, { .640, .310, .034, .035, .037 }, { .740, .295, .027, .027, .029 }, { .820, .287, .022, .021, .023 }, { .852, .284, .017, .016, .017 } });
            Sinew haunch = new Sinew(.0640, .3180, -.2200, .0860, .0800, .2500, -.2200, .0600), blade = new Sinew(.0600, .3260, .2060, .0820, .0860, .2500, .2360, .0600), brow = new Sinew(.0420, .3640, .4760, .0130, .0380, .3580, .5060, .0110);
            return (x, y, z) => { x = Math.Abs(x); double d = trunk(x, y, z); if (z < .36) d = Melted(d, (z < 0 ? haunch : blade).Far(x, y, z), .040); return z > .40 && z < .60 ? Melted(d, brow.Far(x, y, z), .014) : d; };
        }
        // how far inside the black band that runs from the chest up to the back, its middle line .044 wide with white edges; along: 0 at the chest, 1 where it ends
        static double AnteaterBand(double[] p, out double along) { double dy = .2200, dz = -.3700, l = dy * dy + dz * dz, y = p[1] - .2100, z = p[2] - .3300; along = (y * dy + z * dz) / l; double off = Math.Abs(y * dz - z * dy) / Math.Sqrt(l), half = .0620 * Math.Min(1, 1.08 - along); return along > 1.05 ? -off : half - off; }
        static void AnteaterBody(Sculpt m)
        {
            var field = AnteaterField(); double[] Coat(double[] p, double[] n)
            {
                double inside = AnteaterBand(p, out double along), tick = .5 + .5 * Math.Sin(p[2] * 130 + 5 * Math.Sin(p[1] * 60) + p[1] * 90); var c = Mix(Mix(ATRFUR, ATRLIGHT, .30 * tick + .25 * Ease(.42, .60, p[2])), ATRDARK, .55 * Ease(.25, .85, -n[1]) * Ease(.30, .20, p[2]) + .45 * Ease(.76, .85, p[2]));
                return p[2] < .36 && p[2] > -.12 && inside > 0 ? ATRDARK : c;
            }
            Flesh(m, field, C(-.158, .146, -.436), C(.158, .458, .428), .0272, Coat, (p, n) => Open(field, p, n, .050, .74), p => p[2] > .37 || p[2] < -.14 ? 1 : AnteaterBand(p, out _)); Flesh(m, field, C(-.070, .230, .384), C(.070, .426, .878), .0150, Coat, (p, n) => Open(field, p, n, .020, .80), p => p[2] - .392);
            Peepers(m, field, C(.0440, .3560, .4960), C(1, .16, .30), .0080, C(.10, .060, .034), .52, ATRDARK); Dish(m, C(.0430, .3960, .4120), C(.72, 1, -.36), C(.62, .10, 1), .0440, .0205, .0090, ATRFUR, C(.27, .20, .16));
            foreach (int s in new[] { -1, 1 })
            {
                var hole = Skin(field, C(.0070 * s, .2900, .8540), C(s * .35, .20, 1)); Ball(m, hole[0], hole[1], hole[2] - .0020, .0040, .0044, .0036, C(.008, .006, .006));
                // the white edges of the band
                for (int e = -1; e <= 1; e += 2) { const int N = 14; var from = new double[N][]; var way = new double[N][]; var wide = new double[N]; for (int q = 0; q < N; q++) { double t = .14 + .92 * q / (N - 1), l = Math.Sqrt(.2200 * .2200 + .3700 * .3700), half = .0620 * Math.Min(1, 1.08 - t) + .0050, y = .2100 + .2200 * t + e * half * .3700 / l, z = .3300 - .3700 * t + e * half * .2200 / l; while (field(0, y, z) > -.014 && y < .32) y += .003; while (field(0, y, z) > -.014 && y > .32) y -= .003; from[q] = C(0, y, z); way[q] = C(s, 0, 0); wide[q] = .0072 * Math.Min(1, .25 + 1.5 * (q + .2) / N) * (q == N - 1 ? .4 : 1); } Ribbon(m, field, from, way, wide, ATRWHITE, .0022); }
                // long hair over the hind half, and a fringe under it
                for (int k = 0; k < 120; k++) { double z = -.350 + .330 * ((k * .7548777 + .3) % 1), w = -.30 + 1.70 * ((k * .5698403 + .2) % 1); var g = C(Math.Cos(w) * s, Math.Sin(w), 0); var p = Skin(field, C(0, .312, z), g); if (AnteaterBand(p, out double on) > -.040 && on < 1.2) continue; var o = Slope(field, p); Lock(m, Plus(p, o, -.004), Sculpt.Unit(C(o[0] * .25, o[1] * .12 - .55, -.85)), o, .060 + .030 * Sculpt.Dice(k, 771), .0072, Mix(ATRFUR, Sculpt.Dice(k, 772) > .5 ? ATRLIGHT : ATRDARK, .6 * Sculpt.Dice(k, 773)), .86 + .3 * Sculpt.Dice(k, 774), .10); }
                for (int k = 0; k < 40; k++) { double z = -.330 + .440 * k / 39; var p = Skin(field, C(0, .300, z), C(s, -.62, 0)); var o = Slope(field, p); Lock(m, Plus(p, o, -.004), Sculpt.Unit(C(o[0] * .20, -1, -.35)), o, .074, .0092, Mix(ATRFUR, ATRDARK, .3 + .7 * Sculpt.Dice(k, 775)), .8 + .5 * Sculpt.Dice(k, 776), 0, true); }
            }
            // the mane on its back
            for (int k = 0; k < 84; k++) { double z = .330 - .690 * k / 83; int s = k % 2 * 2 - 1; var p = Skin(field, C(0, .330, z), C(s * .10, 1, 0)); Lock(m, C(p[0], p[1] - .006, p[2]), Sculpt.Unit(C(s * (.10 + .35 * Sculpt.Dice(k, 778)), .62, -1)), C(s, .3, 0), .046 + .036 * Ease(.30, -.10, z), .0086, Mix(ATRDARK, ATRLIGHT, .75 * Sculpt.Dice(k, 779)), .95, .15, true); }
            m.Stick(new[] { C(-.0120, .2740, .846), C(0, .2720, .858), C(.0120, .2740, .846) }, new[] { .0016, .0022, .0016 }, ATRDARK, t => 1, 4);
        }
        // a foreleg as strong as a bear's, white with a black ring, on whose outer edge it walks, its claws turned in; a hind one dark, flat on its sole
        static void AnteaterLeg(Sculpt m, bool front)
        {
            var bone = front ? Sinews(C2(0, .010, 0, .0520), C2(0, -.080, -.004, .0490), C2(0, -.150, .000, .0420), C2(0, -.205, .006, .0410), C2(0, -.226, .014, .0390)) : Sinews(C2(0, .010, 0, .0540), C2(0, -.080, .004, .0480), C2(0, -.155, -.008, .0370), C2(0, -.215, -.010, .0340), C2(0, -.232, .012, .0320)); var sole = new Sinew(0, -.2360, front ? .0100 : -.0060, .0330, 0, -.2380, front ? .0380 : .0420, .0290);
            double Field(double x, double y, double z) => Math.Max(Melted(Far(bone, x, y, z, .010), sole.Far(x, y, z), .014), -(y + .256)); double[] hind = Mix(ATRDARK, ATRFUR, .40);
            Flesh(m, Field, C(-.066, -.263, -.066), C(.066, .070, .080), .0118, (p, n) => !front ? hind : p[1] > -.030 || p[1] < -.224 || p[1] < -.150 && p[1] > -.190 ? ATRDARK : ATRWHITE, (p, n) => .82 + .18 * Ease(-.256, -.20, p[1]), p => !front ? 1 : p[1] > -.090 ? -(p[1] + .030) : p[1] < -.207 ? p[1] + .224 : p[1] < -.170 ? -(p[1] + .190) : p[1] + .150);
            for (int k = 0; k < 54; k++) { double y = -.005 - (front ? .130 : .180) * ((k * .7548777) % 1), w = 2 * Math.PI * ((k * .5698403) % 1); var p = Skin(Field, C(0, y, 0), C(Math.Cos(w), 0, Math.Sin(w))); var o = Slope(Field, p); Lock(m, Plus(p, o, -.003), Sculpt.Unit(C(o[0] * .22, -1, o[2] * .22 - .12)), o, .034, .0066, front ? Mix(ATRWHITE, ATRLIGHT, .5 * Sculpt.Dice(k, 781)) : Mix(ATRDARK, ATRFUR, .3 + .5 * Sculpt.Dice(k, 782)), .84 + .24 * Sculpt.Dice(k, 783), .05); }
            for (int k = -1; k <= 1; k++) { double x = k * .0200; if (front) m.Stick(new[] { C(x, -.2330, .0600), C(x * 1.05, -.2420, .0800), C(x, -.2520, .0800), C(x * .9, -.2540, .0620) }, new[] { .0090, .0085, .0060, .0016 }, C(.075, .060, .050), t => 1, 6); else m.Stick(new[] { C(x, -.2440, .0600), C(x * 1.04, -.2540, .0780) }, new[] { .0070, .0020 }, C(.075, .060, .050), t => 1, 5); }
            Flattened(m, -.2560);
        }

        // ---- baboons
        static readonly double[] BBNFUR = { .275, .215, .105 }, BBNLIGHT = { .46, .37, .19 }, BBNSKIN = { .085, .062, .048 };
        internal static Func<double, double, double, double> BaboonField()
        {
            var trunk = Along(new[,] { { -.130, .206, .026, .028, .032 }, { -.106, .206, .042, .042, .046 }, { -.050, .202, .044, .045, .050 }, { .010, .207, .050, .052, .058 }, { .066, .220, .057, .063, .068 }, { .108, .232, .049, .057, .060 }, { .134, .246, .036, .042, .044 }, { .150, .254, .029, .032, .034 } });
            Sinew haunch = new Sinew(.0300, .2020, -.0980, .0370, .0480, .1700, -.0960, .0270), blade = new Sinew(.0320, .2180, .0880, .0380, .0480, .1760, .0980, .0260); return (x, y, z) => { x = Math.Abs(x); return Melted(trunk(x, y, z), (z < 0 ? haunch : blade).Far(x, y, z), .020); };
        }
        static void BaboonBody(Sculpt m)
        {
            var field = BaboonField(); Flesh(m, field, C(-.082, .132, -.164), C(.082, .300, .190), .0098, (p, n) => Mix(BBNFUR, BBNLIGHT, .40 * Ease(.2, .9, -n[1]) + .20 * (.5 + .5 * Math.Sin(p[2] * 150 + 4 * Math.Sin(p[1] * 70)))), (p, n) => Open(field, p, n, .022, .74));
            Shag(m, field, -.112, .206, .020, .207, -.30, 1.45, 90, .022, .0046, p => Mix(BBNFUR, BBNLIGHT, .7 * Sculpt.Dice(p[2] * 900, p[1] * 700)), 701, .9, .10); Shag(m, field, -.010, .208, .124, .238, -.75, 1.50, 190, .044, .0060, p => Mix(BBNFUR, BBNLIGHT, .15 + .75 * Sculpt.Dice(p[2] * 900, p[1] * 700)), 705, .8, .22);
            foreach (int s in new[] { -1, 1 }) Orb(m, C(.0180 * s, .1900, -.1360), .0165, .0200, .0120, y => C(.60, .27, .25), 10, 6);
        }
        internal static Func<double, double, double, double> BaboonSkull()
        {
            Sinew nape = new Sinew(0, -.0100, -.0260, .0290, 0, .0200, -.0040, .0340), crown = new Sinew(0, .0300, .0020, .0355, 0, .0270, .0230, .0330), brow = new Sinew(.0020, .0520, .0460, .0095, .0200, .0490, .0430, .0090), cheek = new Sinew(.0190, .0120, .0240, .0200, .0120, .0080, .0480, .0165), muzzle = new Sinew(0, .0200, .0520, .0215, 0, .0110, .1140, .0165), ridge = new Sinew(.0095, .0330, .0640, .0070, .0085, .0215, .1100, .0070), nose = new Sinew(0, .0160, .1150, .0125, 0, .0140, .1270, .0115), jaw = new Sinew(0, -.0020, .0420, .0150, 0, -.0040, .1140, .0110);
            return (x, y, z) => { x = Math.Abs(x); double h = Melted(Melted(nape.Far(x, y, z), crown.Far(x, y, z), .020), cheek.Far(x, y, z), .018); h = Melted(h, Melted(Melted(muzzle.Far(x, y, z), nose.Far(x, y, z), .010), ridge.Far(x, y, z), .007), .014); h = Melted(h, jaw.Far(x, y, z), .008); return Melted(h, brow.Far(x, y, z), .008); };
        }
        static void BaboonHead(Sculpt m)
        {
            var field = BaboonSkull(); double Face(double[] p) => Math.Max(Ease(.060, .068, p[2] + .10 * Math.Max(0, p[1] - .030)), Ease(.034, .042, p[2]) * Ease(.049, .045, p[1]) * Ease(.0300, .0250, Math.Abs(p[0])) * Ease(.004, .012, p[1]));
            Flesh(m, field, C(-.046, -.046, -.060), C(.046, .070, .144), .0062, (p, n) => Mix(Mix(BBNFUR, BBNLIGHT, .25 + .45 * Ease(.012, -.006, p[1])), Mix(BBNSKIN, C(.20, .150, .120), .75 * Ease(.55, .95, n[1])), Face(p)), (p, n) => Open(field, p, n, .012, .74)); Peepers(m, field, C(.0145, .0385, .0560), C(.30, .02, 1), .0068, C(.42, .22, .055), .50, C(.060, .044, .036), .80);
            foreach (int s in new[] { -1, 1 })
            {
                Ball(m, .0058 * s, .0180, .1372, .0034, .0040, .0034, C(.010, .007, .007)); m.Stick(new[] { Skin(field, C(0, .0030, .1100), C(0, 0, 1)), Skin(field, C(0, .0030, .1100), C(s * .8, 0, .7)), Skin(field, C(0, .0030, .0980), C(s, 0, 0)), Skin(field, C(0, .0040, .0720), C(s, 0, 0)) }, new[] { .0011, .0014, .0014, .0006 }, C(.020, .014, .012), t => 1, 4);
                Dish(m, C(.0320 * s, .0300, -.0020), C(s, .35, -.30), C(s * .55, 0, 1), .0130, .0095, .0040, BBNSKIN, C(.14, .10, .080)); if (s > 0) continue;
            }
            // whiskers of the cheeks and the hair of the nape, swept back
            for (int k = 0; k < 64; k++) { int s = k % 2 * 2 - 1; double t = (k * .7548777 + .1) % 1, w = -1.05 + 2.3 * ((k * .5698403 + .3) % 1); var p = Skin(field, C(0, .018, -.020 + .040 * t), C(Math.Cos(w) * s, Math.Sin(w), 0)); var o = Slope(field, p); Lock(m, Plus(p, o, -.003), Sculpt.Unit(C(o[0] * .35, o[1] * .30 - .25, -1)), o, .026 + .014 * Sculpt.Dice(k, 711), .0052, Mix(BBNFUR, BBNLIGHT, .25 + .65 * Sculpt.Dice(k, 712)), .88 + .25 * Sculpt.Dice(k, 713), .06); }
        }
        // a hind leg of one that sits: from the rump up to the knee and down to the foot, which stands flat before it. On the page the straight leg of a walking one lay on the ground beside the body
        static void BaboonSquat(Sculpt m)
        {
            var bone = Sinews(C2(0, .0350, -.0680, .0310), C2(0, .0620, -.0120, .0240), C2(0, .0790, .0280, .0170), C2(0, .0420, .0350, .0135), C2(0, .0020, .0240, .0112)); var foot = Sinews(C2(0, -.0080, .0200, .0125), C2(0, -.0110, .0500, .0108), C2(0, -.0120, .0700, .0092));
            double Field(double x, double y, double z) => Math.Max(Melted(Far(bone, x, y, z, .006), Far(foot, x, y, z, .004), .008), -(y + .0200)); int first = m.Count;
            Flesh(m, Field, C(-.036, -.0240, -.106), C(.036, .102, .086), .0072, (p, n) => Mix(Mix(BBNFUR, BBNLIGHT, .25 * Ease(.2, .9, n[1])), BBNSKIN, Ease(.022, .006, p[1])), (p, n) => .82 + .18 * Ease(-.02, .03, p[1])); for (int k = first; k < m.Count; k++) if (m.Pos[k * 3 + 1] < -.0184) m.Pos[k * 3 + 1] = -.0200;
            for (int k = -1; k <= 1; k++) m.Stick(new[] { C(k * .0052, -.0050, .0560), C(k * .0062, -.0060, .0700), C(k * .0060, -.0120, .0790) }, new[] { .0004, .0010, .0006 }, C(.030, .022, .018), t => 1, 4);
        }
        static void BaboonTail(Sculpt m) { Trail(m, new[,] { { .006, -.004, .0130 }, { -.018, .036, .0125 }, { -.040, .070, .0115 }, { -.064, .084, .0105 }, { -.084, .074, .0095 }, { -.093, .036, .0085 }, { -.093, -.020, .0075 }, { -.090, -.070, .0060 } }, (u, w) => Mix(BBNFUR, BBNLIGHT, .25 * Math.Sin(u * 9))); for (int k = 0; k < 14; k++) { double w = k * 2.4; Lock(m, C(Math.Cos(w) * .004, -.050 - .0012 * k, -.090 + Math.Sin(w) * .004), Sculpt.Unit(C(Math.Cos(w) * .28, -1, Math.Sin(w) * .28)), C(Math.Cos(w), 0, Math.Sin(w)), .030, .0050, BBNSKIN, .9 + .6 * Sculpt.Dice(k, 715), 0, true); } }

        // ---- bat-eared foxes
        static readonly double[] OTCFUR = { .33, .245, .150 }, OTCPALE = { .66, .55, .38 }, OTCDARK = { .036, .026, .020 };
        internal static Func<double, double, double, double> BatFoxField()
        {
            var trunk = Along(new[,] { { -.088, .101, .016, .018, .020 }, { -.068, .101, .028, .029, .031 }, { -.018, .100, .0310, .033, .036 }, { .036, .104, .0310, .035, .039 }, { .068, .114, .0260, .031, .034 }, { .092, .128, .0190, .021, .023 } }); Sinew haunch = new Sinew(.0170, .1000, -.0600, .0240, .0300, .0800, -.0630, .0170), blade = new Sinew(.0170, .1040, .0560, .0220, .0300, .0800, .0640, .0150);
            var tail = Sinews(C2(0, .102, -.080, .0120), C2(0, .096, -.105, .0165), C2(0, .080, -.138, .0185), C2(0, .062, -.166, .0140), C2(0, .052, -.182, .0070)); return (x, y, z) => { x = Math.Abs(x); double d = Melted(trunk(x, y, z), (z < 0 ? haunch : blade).Far(x, y, z), .014); return z < -.05 ? Melted(d, Far(tail, x, y, z, .004), .010) : d; };
        }
        static void BatFoxBody(Sculpt m)
        {
            var field = BatFoxField(); Flesh(m, field, C(-.052, .036, -.194), C(.052, .154, .118), .0064, (p, n) => p[2] < -.148 ? OTCDARK : Mix(Mix(OTCFUR, OTCPALE, .20 * (.5 + .5 * Math.Sin(p[2] * 210 + 4 * Math.Sin(p[1] * 90)))), OTCPALE, Ease(.30, .85, -n[1]) * Ease(-.09, -.07, p[2])), (p, n) => Open(field, p, n, .016, .76), p => p[2] + .148);
            Shag(m, field, -.078, .101, .086, .122, -.60, 1.50, 190, .021, .0036, p => Mix(OTCFUR, OTCPALE, .10 + .65 * Sculpt.Dice(p[2] * 900, p[1] * 700)), 731, .9, .12);
            for (int k = 0; k < 90; k++) { double t = (k * .7548777 + .1) % 1, w = 2 * Math.PI * ((k * .5698403) % 1), z = -.096 - .074 * t, y = .099 - .036 * Math.Pow(t, 1.3); var p = Skin(field, C(0, y, z), C(Math.Cos(w), Math.Sin(w), 0)); var o = Slope(field, p); Lock(m, Plus(p, o, -.003), Sculpt.Unit(C(o[0] * .45, o[1] * .45 - .45, -1)), o, .024, .0046, p[2] < -.148 ? OTCDARK : Mix(OTCFUR, OTCPALE, .15 + .5 * Sculpt.Dice(k, 735)), .86 + .28 * Sculpt.Dice(k, 736), .05); }
        }
        const double BATUP = .0100, BATON = .0260, BATBIG = .66, BATSLIM = .80;
        internal static Func<double, double, double, double> BatFoxSkull() { var head = DogHead(BATUP, BATON, BATBIG, BATSLIM); Sinew nape = new Sinew(0, -.0060, -.0180, .0185, 0, .0080, .0060, .0220); return (x, y, z) => Melted(head(x, y, z), nape.Far(x, y, z), .012); }
        static void BatFoxHead(Sculpt m)
        {
            var field = BatFoxSkull(); Flesh(m, field, C(-.036, -.032, -.042), C(.036, .042, .100), .0048, (p, n) => { double x = Math.Abs(p[0]), mask = Math.Max(Ease(.046, .058, p[2]), Ease(.030, .036, p[2]) * Ease(.024, .017, p[1]) * Ease(-.010, -.003, p[1])); return Mix(Mix(Mix(OTCFUR, OTCPALE, .55 * Ease(.022, .030, p[1])), OTCPALE, Ease(-.002, -.012, p[1])), OTCDARK, mask * Ease(-.020, -.012, p[1] + .10 * Math.Max(0, .070 - p[2]))); }, (p, n) => Open(field, p, n, .009, .78));
            DogFace(m, field, BATUP, BATON, BATBIG, BATSLIM, .0056, C(.05, .036, .028)); Dish(m, C(.0135, .0260, .0060), C(.42, 1, -.10), C(.32, 0, 1), .0800, .0230, .0105, OTCDARK, OTCPALE);
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 8; k++) Lock(m, C((.0125 + .0022 * k) * s, .0290 + .0010 * k, .0110), Sculpt.Unit(C(s * (.16 + .08 * k), 1, .10)), C(0, 0, 1), .024, .0028, C(.80, .72, .56), .95, 0, true);
        }
    }
}
