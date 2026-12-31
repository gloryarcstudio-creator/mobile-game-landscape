// Step U882: who and what comes on the trade ship. The merchant stands on deck in a long red coat and a cap with a rim of fur and lifts his hand to those on the pier, the helmsman has his wheel
// on the roof of the cabin, before the mast lie crates, sacks, jars and a rolled carpet; the ship of the voyages has a helmsman too. Drawn as the village's own people are (Core/Townsfolk,
// Core/Wayfarers), so they are as large as the residents. Runtime/ShipView sets them on the ships and beside the merchant the rarity itself, the one thing he offers (Core/TradeShip.Off).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] CRIMSON = { .56, .045, .050 }, FURRY = { .30, .175, .085 }, BURLAP = { .66, .50, .28 };

        // ---- the merchant; his right arm is a model of its own (shp_wave), it hangs from its shoulder at 0, 0, 0
        static void MerchantFigure(Sculpt m)
        {
            var s = new Suit(); var b = new Cut { Rows = new[,] { { .030, .0900 }, { .050, .0920 }, { .090, .0885 }, { .130, .0870 }, { .165, .0880 }, { .215, .0850 }, { .245, .0780 }, { .268, .0690 }, { .286, .0560 }, { .300, .0400 }, { .318, .0290 } }, Arms = true, Pleat = .030, Pleats = 9, PleatFrom = .130, PleatTo = .040 };
            bool Sash(double y) => y > .1345 && y < .1595; double Front(double a) => Math.Abs(Math.Atan2(Math.Sin(a), Math.Cos(a)));
            Dressed(s, b, new[] { .0300, .0420, .0425, .0560, .0565, .0850, .1100, .1340, .1350, .1470, .1590, .1600, .1800, .2050, .2200, .2360, .2430, .2500, .2580, .2670, .2760, .2850, .2910, .2980, .3180 }, 24, y => Sash(y) ? .0042 : 0, (y, a) => Own(Sash(y) ? Lit(SAFFRON, Math.Round(a * 24 / (2 * Math.PI)) % 3 == 0 ? .72 : 1) : y > .0421 && y < .0561 ? SAFFRON : Lit(CRIMSON, 1 - .16 * Ease(.15, .03, y))));
            // the coat is trimmed with gold where it closes, and has clasps; a collar of fur
            Piece(s, b, -.16, .16, a => .032, a => .131, .0026, 2, 8, (u, t) => Own(u < .1 || u > .9 ? SAFFRON : Lit(CRIMSON, .62))); Piece(s, b, -.12, .12, a => .162, a => .290, .0026, 2, 8, (u, t) => Own(u < .1 || u > .9 ? SAFFRON : Lit(CRIMSON, .62))); foreach (double y in new[] { .182, .212, .242 }) { var p = b.At(y, 0, .0040); s.M.Stick(new[] { C(-.0170, y, p[2] - .0010), C(0, y, p[2] + .0012), C(.0170, y, p[2] - .0010) }, Even(3, .0026), CLASP, t => 1.1, 5); }
            Piece(s, b, -Math.PI, Math.PI, a => .286 + .012 * Math.Pow(Math.Sin(a), 2) - .050 * Math.Pow(Math.Max(0, Math.Cos(a)), 5), a => .315, .0110, 32, 3, (u, t) => Own(Lit(FURRY, .80 + .45 * Sculpt.Dice(Math.Round(u * 32) * 3.1, Math.Round(t * 3))))); { var p = b.At(.1470, .62, .0070); foreach (double q in new[] { -.0060, .0070 }) s.M.Stick(new[] { p, C(p[0] + q, .1120, p[2] + .0050), C(p[0] + q * 1.7, .0880, p[2] + .0040) }, new[] { .0050, .0062, .0078 }, SAFFRON, t => 1 - .25 * t, 5); } s.Mark(1);
            double[] white = C(1, 1, 1), grey = C(.62, .57, .50), o = C(0, 0, 0); Limb(m, s.Done("merchant"), white, o, 0, 0); Limb(m, Visage(false), FAIRSKIN, o, 0, 0); Limb(m, Locks(FigureShape.BEARD), grey, o, 0, 0);
            foreach (int q in new[] { -1, 1 }) Limb(m, Trouser(), C(.16, .11, .08), C(FigureShape.HIP_X * q, FigureShape.HIP_Y, 0), 0, 0); { var at = C(-FigureShape.ARM_X, FigureShape.ARM_Y, 0); Limb(m, Sleeve(), CRIMSON, at, .92, .50); Limb(m, Palm(), FAIRSKIN, at, .92, .50); }
            // the cap: a rim of fur in tufts, a crown of velvet with a button
            Turn(m, new[,] { { .0700, .4180 }, { .0900, .4190 }, { .0965, .4290 }, { .0935, .4410 }, { .0800, .4450 } }, 26, (k, w) => Lit(FURRY, .74 + .42 * Sculpt.Dice(Math.Round(w * 26 / 6.2832) * 2.3, k)), (k, w) => 1 + .030 * Math.Sin(w * 13 + k * 2)); Turn(m, new[,] { { .0830, .4420 }, { .0800, .4600 }, { .0640, .4830 }, { .0340, .4980 }, { 0, .5030 } }, 20, (k, w) => Lit(CRIMSON, 1.05 - .14 * Math.Pow(Math.Sin(w * 3), 2)), (k, w) => 1 + .018 * Math.Cos(w * 6)); Orb(m, C(0, .5060, 0), .0095, .0080, .0095, y => CLASP, 10, 6);
        }
        static void MerchantArm(Sculpt m) { var o = C(0, 0, 0); Limb(m, Sleeve(), CRIMSON, o, 0, 0); Limb(m, Palm(), FAIRSKIN, o, 0, 0); Turn(m, new[,] { { .0200, -.0985 }, { .0262, -.0975 }, { .0272, -.0900 }, { .0240, -.0830 } }, 14, (k, w) => Lit(FURRY, .80 + .40 * Sculpt.Dice(Math.Round(w * 14 / 6.2832), k))); }

        // ---- the helmsman at his wheel on the roof of the cabin: 0, 0, 0 is the middle of the roof, half as wide as w, half as long as d; size: how large a resident is in the ship's own measure
        static void HelmDeck(Sculpt m, double w, double d, double size, int garb, double[] cloth, double[] locks)
        {
            double top = .085, wheel = d * .52; var post = new List<double[]> { C(-w, 0, d * .72), C(-w, 0, 0), C(-w, 0, -d), C(0, 0, -d), C(w, 0, -d), C(w, 0, 0), C(w, 0, d * .72) }; foreach (var p in post) Posed(m, p, C(0, 1, 0), null, q => Turn(q, new[,] { { .0085, 0 }, { .0060, .0140 }, { .0095, .0400 }, { .0060, .0620 }, { .0085, top } }, 7, (k, a) => Lit(OAKEN, .9 + .08 * k)));
            m.Stick(new[] { C(-w, top, d * .78), C(-w, top, -d), C(-w, top, -d), C(w, top, -d), C(w, top, -d), C(w, top, d * .78) }, Even(6, .0095), OAKEN, t => 1.25, 6); m.Stick(new[] { C(-w, top * .5, d * .72), C(-w, top * .5, -d), C(-w, top * .5, -d), C(w, top * .5, -d), C(w, top * .5, -d), C(w, top * .5, d * .72) }, Even(6, .0035), C(.66, .53, .30), t => 1, 4);
            // the wheel on its stand, with eight spokes that go on as handles
            Beam(m, C(0, .0620, wheel + .0230), C(.0150, .0620, .0120), DARKWOOD, 3001, 2); Beam(m, C(0, .0050, wheel + .0200), C(.0300, .0050, .0240), DARKWOOD, 3003, 1);
            Posed(m, C(0, .1240, wheel), C(0, 0, 1), C(0, 1, 0), q => { q.Stick(Ring(.0560, .0560, 0, 20), Even(21, .0062), OAKEN, t => 1.15, 6); for (int k = 0; k < 8; k++) { double a = Math.PI * k / 4, x = Math.Cos(a), z = Math.Sin(a); q.Stick(new[] { C(x * .0100, 0, z * .0100), C(x * .0560, 0, z * .0560), C(x * .0640, 0, z * .0640), C(x * .0790, 0, z * .0790) }, new[] { .0036, .0036, .0050, .0040 }, PINEWOOD, t => 1, 5); } Turn(q, new[,] { { 0, -.0090 }, { .0140, -.0080 }, { .0150, .0060 }, { .0060, .0110 }, { 0, .0115 } }, 12, (k, a) => CLASP); });
            Sized(m, C(0, 0, wheel - .1450 * size), size, 0, 0, q => { Somebody(q, garb, FigureShape.BEARD, cloth, C(.24, .20, .16), locks, new Manner { ArmL = 1.22, ArmR = 1.40, OutL = -.10, OutR = -.10, Apart = .10 }); PeakedCap(q, .4240, .0850, C(.05, .12, .34)); });
        }
        static void TradeHelm(Sculpt m) => HelmDeck(m, .196, .172, .80, 3, C(.88, .86, .78), C(.30, .145, .050));
        static void VoyageHelm(Sculpt m) => HelmDeck(m, .238, .200, .74, 1, C(.10, .22, .50), C(.70, .66, .58));

        // ---- step U1205: the explorers of a voyage, between its two masts, on the ship's own deck (y 0), z as on the ship: one looks at the shore through a spyglass, the other shows what is seen there
        static void Outheld(Sculpt m, int side, double[] cloth, double lift, double inward) => Posed(m, C(FigureShape.ARM_X * side, FigureShape.ARM_Y, 0), C(0, 1, 0), C(-side * Math.Sin(inward), 0, Math.Cos(inward)), q => { var o = C(0, 0, 0); Limb(q, Sleeve(), cloth, o, lift, 0); Limb(q, Palm(), FAIRSKIN, o, lift, 0); });
        static void VoyageLookout(Sculpt m)
        {
            double[] coat = C(.13, .34, .20), trunks = C(.20, .15, .10);
            Sized(m, C(-.1050, 0, .2700), .74, .10, 0, q =>
            {
                Somebody(q, 1, FigureShape.BEARD, coat, trunks, C(.38, .17, .060), new Manner { NoArms = true, Apart = .10 }); TravelHat(q); Outheld(q, 1, coat, 2.12, .52); Outheld(q, -1, coat, 1.92, .66);
                Posed(q, C(.0330, .3700, .0920), C(-.10, -.05, 1), C(0, 1, 0), t => Turn(t, new[,] { { 0, 0 }, { .0085, 0 }, { .0095, .0050 }, { .0072, .0110 }, { .0078, .0600 }, { .0078, .0600 }, { .0108, .0610 }, { .0108, .1150 }, { .0108, .1150 }, { .0140, .1160 }, { .0150, .1840 }, { .0168, .1860 }, { .0168, .1950 }, { .0140, .1960 }, { .0130, .1900 }, { 0, .1890 } }, 14, (k, w) => k < 3 || k > 12 ? DARKWOOD : k is > 5 and < 9 ? C(.42, .15, .055) : Lit(CLASP, 1 + .25 * Math.Cos(w))));
            });
        }
        static void VoyageMate(Sculpt m)
        {
            double[] shirt = C(.72, .30, .060); Sized(m, C(.1080, 0, .3900), .74, -.12, 0, q => { Somebody(q, 1, 0, shirt, C(.10, .17, .30), C(.62, .36, .10), new Manner { NoArms = true, Apart = .08 }); Outheld(q, 1, shirt, 1.86, -.05); Outheld(q, -1, shirt, .32, -.25); });
        }

        // ---- the goods before the mast, on the trade ship's deck (y 0), z as on the ship
        static void Crate(Sculpt m, double[] o, double hx, double hy, double hz, double turn, int seed, bool open) => Posed(m, o, C(0, 1, 0), C(Math.Sin(turn), 0, Math.Cos(turn)), q =>
        {
            double b = .0050; Beam(q, C(0, open ? hy * .80 : hy, 0), C(hx - 2.4 * b, open ? hy * .78 : hy - b, hz - 2.4 * b), open ? C(.62, .47, .16) : Lit(DARKWOOD, .7), seed, 1); foreach (int s in new[] { -1, 1 }) foreach (int t in new[] { -1, 1 }) Beam(q, C((hx - b) * s, hy, (hz - b) * t), C(b * 1.3, hy, b * 1.3), OAKEN, seed + s + 3 * t, 1);
            for (int k = 0; k < 3; k++) { double y = hy * (.30 + .70 * k), h = hy * .29; foreach (int s in new[] { -1, 1 }) { var c = Lit(PINEWOOD, .82 + .34 * Sculpt.Dice(k + s, seed)); Beam(q, C(0, y, (hz + b * .4) * s), C(hx, h, b * .7), c, seed + k * 5 + s, 2); Beam(q, C((hx + b * .4) * s, y, 0), C(b * .7, h, hz), c, seed + k * 7 + s, 2); } }
            if (!open) for (int k = 0; k < 4; k++) Beam(q, C(-hx * .75 + hx * .5 * k, 2 * hy, 0), C(hx * .235, b * .8, hz), Lit(PINEWOOD, .86 + .30 * Sculpt.Dice(k, seed + 9)), seed + 30 + k, 2);
        });
        static void Sack(Sculpt m, double[] o, double r, double h, double seed, double[] c) => Posed(m, o, C(.10 * Math.Sin(seed), 1, .10 * Math.Cos(seed)), null, q =>
        {
            Turn(q, new[,] { { 0, 0 }, { r * .78, 0 }, { r, h * .14 }, { r * 1.04, h * .36 }, { r * .90, h * .60 }, { r * .50, h * .77 }, { r * .26, h * .83 }, { r * .30, h * .87 }, { r * .46, h * .99 }, { r * .40, h }, { 0, h * .90 } }, 16, (k, w) => Lit(c, (k == 6 || k == 7 ? .70 : 1) * (.93 + .09 * Math.Sin(w * 5 + seed + k))), (k, w) => k > 7 ? 1 + .16 * Math.Sin(w * 5 + seed) : 1 + .035 * Math.Sin(w * 3 + seed + k * .6)); q.Stick(Ring(r * .31, r * .31, h * .85, 10), Even(11, r * .055), C(.50, .10, .06), t => 1, 5);
        });
        static void WineJar(Sculpt m, double[] o, double h, double lean, double seed, double[] clay) => Posed(m, o, C(lean * Math.Sin(seed), 1, lean * Math.Cos(seed)), null, q =>
        {
            Turn(q, new[,] { { 0, 0 }, { h * .13, 0 }, { h * .16, h * .04 }, { h * .30, h * .34 }, { h * .32, h * .50 }, { h * .32, h * .50 }, { h * .31, h * .60 }, { h * .31, h * .60 }, { h * .20, h * .75 }, { h * .11, h * .82 }, { h * .10, h * .92 }, { h * .15, h * .97 }, { h * .14, h }, { h * .10, h * .985 } }, 16, (k, w) => k == 5 || k == 6 ? C(.90, .80, .58) : Lit(clay, .82 + .03 * k)); Orb(q, C(0, h * .985, 0), h * .10, h * .045, h * .10, y => C(.44, .27, .12), 10, 5);
            foreach (int s in new[] { -1, 1 }) q.Stick(new[] { C(h * .10 * s, h * .90, 0), C(h * .27 * s, h * .90, 0), C(h * .30 * s, h * .74, 0), C(h * .23 * s, h * .68, 0) }, Even(4, h * .032), clay, t => .95, 6);
        });
        // rolled up, its ends show the turns of the roll; c, e: the ground and the pattern
        static void CarpetRoll(Sculpt m, double[] a, double[] b, double r, double[] c, double[] e)
        {
            var d = Sculpt.Less(b, a); double l = Math.Sqrt(Rounding.Dot(d, d)); Posed(m, a, d, null, q =>
            {
                var row = new List<(double r, double y, double[] c)> { (0, 0, e), (r * .30, 0, e), (r * .30, 0, c), (r * .62, 0, c), (r * .62, 0, e), (r * .94, 0, e) }; int n = 9; for (int k = 0; k <= n; k++) { double y = .004 + (l - .008) * k / n; var t = k == 0 || k == n ? SAFFRON : k == 1 || k == n - 1 ? e : c; if (k > 0) row.Add((r, y, t)); row.Add((r, y, k == n ? e : k == 0 ? SAFFRON : k == 1 ? e : c)); } row.Add((r * .94, l, e)); row.Add((r * .62, l, e)); row.Add((r * .62, l, c)); row.Add((r * .30, l, c)); row.Add((r * .30, l, e)); row.Add((0, l, e));
                var at = new double[row.Count, 2]; for (int k = 0; k < row.Count; k++) { at[k, 0] = row[k].r; at[k, 1] = row[k].y; } Turn(q, at, 16, (k, w) => row[k].r < r * .97 || k % 2 == 0 && (int)Math.Round(w * 16 / 6.2832) % 4 != 0 ? row[k].c : Mix(row[k].c, e, (int)Math.Round(w * 16 / 6.2832) % 4 == 0 ? .85 : 0)); foreach (double y in new[] { l * .28, l * .72 }) q.Stick(Ring(r * 1.03, r * 1.03, y, 12), Even(13, r * .07), C(.74, .56, .28), t => 1, 5);
            });
        }
        static void ShipGoods(Sculpt m)
        {
            Crate(m, C(-.1150, 0, .2700), .0620, .0480, .0520, .12, 3101, true); for (int k = 0; k < 9; k++) { double x = -.1480 + .0330 * (k % 3) + .004 * (k / 3), z = .2400 + .0300 * (k / 3); Orb(m, C(x, .0960 + .0060 * Sculpt.Dice(k, 3105), z), .0165, .0155, .0165, y => Lit(C(.90, .36, .030), .86 + .20 * y), 10, 7); if (k % 2 == 0) Ball(m, x + .003, .1160, z, .0035, .0025, .0035, C(.12, .30, .05)); }
            Crate(m, C(.1200, 0, .2650), .0600, .0520, .0560, -.10, 3111, false); Crate(m, C(.1160, .1080, .2600), .0400, .0330, .0400, .35, 3121, false); Sack(m, C(-.0300, 0, .3900), .0560, .1250, 1.3, BURLAP); Sack(m, C(-.1150, 0, .4300), .0500, .1100, 3.9, C(.74, .62, .42)); Sack(m, C(.0250, 0, .4900), .0470, .1050, 5.2, BURLAP);
            WineJar(m, C(.1080, 0, .4000), .1450, .05, 1.0, C(.60, .23, .09)); WineJar(m, C(.1250, 0, .4900), .1250, .08, 4.0, C(.44, .15, .07)); CarpetRoll(m, C(-.1350, .0240, .5400), C(.0850, .0240, .5900), .0235, C(.09, .26, .50), C(.92, .82, .62)); CarpetRoll(m, C(-.0900, .0640, .5700), C(.0900, .0640, .5650), .0190, CRIMSON, SAFFRON);
        }
    }
}
