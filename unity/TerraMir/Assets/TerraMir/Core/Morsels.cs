// Step U1103: what animals carry in their bills and jaws and what crawls before them. On the page a fish in a kingfisher's bill is a small box with a smaller one behind it, a mouse two balls, an ant three boxes. One
// stands close to them on a walk: here fish have fins, eyes and a silver belly, mice ears, feet and a tail, ants legs and feelers. As large as before and round the same middle, so that bills and claws still hold them.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // ---- fish: o its middle, head: where it looks, half its length without the tail
        static readonly double[] FISHBACK = { .120, .200, .260 }, FISHSIDE = { .56, .64, .70 }, FISHPALE = { .88, .89, .86 }, FISHFIN = { .30, .37, .42 };
        static void Catch(Sculpt m, double[] o, double[] head, double half, double w, double h, double tail, double lean = 0) => Posed(m, o, C(0, 1, lean), head, q => Fry(q, half, w, h, FISHBACK, FISHSIDE, FISHPALE, FISHFIN, tail));
        static void KingfishersFish(Sculpt m) => Catch(m, C(0, .0620, .1285), C(0, 0, -1), .0235, .0060, .0078, .0140);
        static void OttersFish(Sculpt m) => Catch(m, C(0, 0, 0), C(0, 0, 1), .0400, .0105, .0160, .0210);
        static void PelicansFish(Sculpt m) => Catch(m, C(0, 0, .0050), C(0, 0, 1), .0240, .0080, .0115, .0115);
        static void TernsFish(Sculpt m) => Catch(m, C(.0060, 0, 0), C(1, 0, 0), .0250, .0052, .0082, .0135);
        static void SkuasFish(Sculpt m) => Catch(m, C(0, 0, 0), C(0, 0, 1), .0510, .0140, .0178, .0310);
        static void NoddysFish(Sculpt m) => Catch(m, C(0, 0, .0020), C(0, 0, 1), .0125, .0021, .0027, .0045);
        static void PelagicFish(Sculpt m) => Catch(m, C(0, 0, 0), C(1, 0, 0), .0230, .0042, .0070, .0100);
        static void RiverFish(Sculpt m) => Catch(m, C(0, 0, 0), C(1, 0, 0), .0150, .0031, .0043, .0075);
        static void HerdedFish(Sculpt m) => Catch(m, C(.0040, 0, 0), C(1, 0, 0), .0210, .0032, .0043, .0095);
        // sand eels, side by side across the bill, heads this way and that
        static void PuffinsFish(Sculpt m) { for (int k = 0; k < 3; k++) { int s = k == 1 ? -1 : 1; Catch(m, C(.0020 * s, .0880 - .0052 * k, .0460 + (k == 1 ? .0022 : -.0008 * k)), Sculpt.Unit(C(s, -.05 - .04 * k, 0)), .0265, .0030, .0043, .0090); } }
        static void WhiteTernsFish(Sculpt m) { for (int k = 0; k < 3; k++) { int s = k == 1 ? -1 : 1; Catch(m, C(k == 1 ? .0012 : -.0006, -.0024 * k, .0015 * s), Sculpt.Unit(C(0, -.06 * k, s)), .0130, .0015, .0021, .0045); } }
        static void BlueReefFish(Sculpt m) => Posed(m, C(0, 0, 0), C(0, 1, 0), C(1, 0, 0), q => Fry(q, .0150, .0042, .0098, C(.012, .090, .42), C(.020, .250, .81), C(.26, .52, .90), C(.060, .48, .87), .0080));
        static void PaleReefFish(Sculpt m) => Posed(m, C(0, 0, 0), C(0, 1, 0), C(1, 0, 0), q => Fry(q, .0460, .0130, .0235, C(.66, .66, .68), C(1, 1, 1), C(1, 1, 1), C(.80, .80, .82), .0400, C(.42, .42, .46)));      // the scene colours it

        // ---- mice and voles: it looks along z; nose, rump, tip of its tail; w and h half as wide and high; y its middle
        static readonly double[] MOUSEPINK = { .50, .27, .22 };
        static void Mouselet(Sculpt m, double nose, double rump, double tail, double w, double h, double y, double[] coat, double[] belly, double ear = 1)
        {
            double L = nose - rump; var hide = new Hide(new[,] { { rump, y - .10 * h, .30 * w, .34 * h, .34 * h }, { rump + .12 * L, y, .78 * w, .82 * h, .84 * h }, { rump + .34 * L, y, w, h, .96 * h }, { rump + .58 * L, y - .06 * h, .80 * w, .78 * h, .80 * h }, { rump + .73 * L, y - .06 * h, .64 * w, .62 * h, .60 * h }, { rump + .88 * L, y - .20 * h, .40 * w, .36 * h, .36 * h }, { nose, y - .32 * h, .13 * w, .12 * h, .12 * h } });
            hide.Draw(m, 12, 2, (u, a) => { double s = Math.Sin(a); var c = Mix(belly, coat, Ease(-.72, -.30, s)); return Lit(c, .88 + .20 * Sculpt.Dice(Math.Round(u * 2) * 13 + Math.Round(a * 3), 3501)); });
            foreach (int s in new[] { -1, 1 })
            {
                double[] o = C(.46 * w * s, y + .56 * h, rump + .72 * L), up = Sculpt.Unit(C(.55 * s, 1, -.25)); double r = .36 * ear * Math.Min(w, h); Posed(m, o, up, C(.35 * s, 0, 1), q => { Orb(q, C(0, r * .75, 0), r * .92, r, r * .26, t => Lit(coat, .92), 8, 5); Orb(q, C(0, r * .72, r * .14), r * .64, r * .72, r * .20, t => MOUSEPINK, 7, 4); });
                Ball(m, .37 * w * s, y + .04 * h, rump + .875 * L, .085 * w, .105 * h, .035 * L, C(.012, .010, .010));
                // feet: the fore ones small, the hind ones long
                Ball(m, .40 * w * s, y - .82 * h, rump + .66 * L, .12 * w, .10 * h, .050 * L, MOUSEPINK); Ball(m, .62 * w * s, y - .88 * h, rump + .24 * L, .14 * w, .11 * h, .085 * L, MOUSEPINK);
            }
            Ball(m, 0, y - .30 * h, nose, .10 * w, .10 * h, .018 * L, MOUSEPINK);
            double T = rump - tail; m.Stick(Strung(9, t => C(.30 * w * Math.Sin(t * 5.2) * t, y - .15 * h - .25 * h * Math.Sin(Math.PI * t), rump + .05 * L - (T + .05 * L) * t)), Swelling(9, t => w * (.135 - .10 * t)), Lit(MOUSEPINK, .80), t => .85 + .3 * t, 6);
        }
        static void FoxsMouse(Sculpt m) => Mouselet(m, .0460, -.0360, -.0900, .0235, .0190, 0, C(.25, .205, .165), C(.50, .45, .39));
        static void KestrelsVole(Sculpt m) => Mouselet(m, .0275, -.0250, -.0680, .0150, .0130, .0120, C(.21, .150, .095), C(.42, .36, .29), .7);
        static void OwlsPrey(Sculpt m) => Mouselet(m, .0230, -.0220, -.0520, .0140, .0112, 0, C(.19, .155, .125), C(.44, .40, .35));
        static void LongearsMouse(Sculpt m) => Mouselet(m, .0290, -.0280, -.0730, .0160, .0140, 0, C(.21, .175, .150), C(.46, .42, .37), 1.1);
        static void ServalsMouse(Sculpt m) => Posed(m, C(0, 0, 0), C(0, 1, 0), C(1, 0, 0), q => Mouselet(q, .0270, -.0250, -.0650, .0130, .0130, 0, C(.25, .205, .165), C(.50, .45, .39)));

        // ---- small birds: it looks along z; wing: how far its wings reach to each side
        static void Preybird(Sculpt m, double nose, double rump, double tail, double beak, double w, double h, double wing, double[] coat, double[] breast, double[] dark)
        {
            double L = nose - rump; var hide = new Hide(new[,] { { rump, 0, .24 * w, .24 * h, .24 * h }, { rump + .22 * L, 0, .72 * w, .72 * h, .74 * h }, { rump + .50 * L, 0, w, h, h }, { rump + .70 * L, .08 * h, .80 * w, .84 * h, .82 * h }, { rump + .84 * L, .22 * h, .66 * w, .74 * h, .68 * h }, { nose, .16 * h, .26 * w, .30 * h, .30 * h } });
            hide.Draw(m, 12, 2, (u, a) => { double s = Math.Sin(a); return Lit(Mix(breast, coat, Ease(-.35, .10, s)), .86 + .26 * Sculpt.Dice(Math.Round(u * 2) * 17 + Math.Round(a * 3), 3511)); });
            m.Stick(new[] { C(0, .16 * h, nose - .05 * L), C(0, .10 * h, .5 * (nose + beak)), C(0, .02 * h, beak) }, new[] { .20 * w, .13 * w, .03 * w }, C(.050, .040, .034), t => 1 + .3 * t, 6);
            foreach (int s in new[] { -1, 1 })
            {
                Ball(m, .56 * w * s, .34 * h, rump + .88 * L, .10 * w, .12 * h, .030 * L, C(.010, .009, .008));
                Fin(m, new[] { C(.62 * w * s, .52 * h, rump + .74 * L), C(.5 * (w + wing) * s, .74 * h, rump + .72 * L), C(wing * s, .56 * h, rump + .34 * L) }, new[] { C(.50 * w * s, .50 * h, rump + .24 * L), C(.46 * (w + wing) * s, .62 * h, rump + .10 * L), C(.94 * wing * s, .50 * h, rump + .02 * L) }, .16 * h, (a, b) => Lit(Mix(coat, dark, Ease(.30, .85, b)), .84 + .30 * Math.Abs(Math.Sin(a * 13))), 6);
            }
            Fin(m, new[] { C(-.22 * w, 0, rump + .10 * L), C(.22 * w, 0, rump + .10 * L) }, new[] { C(-.62 * w, -.10 * h, tail), C(0, -.06 * h, tail + .10 * (rump - tail)), C(.62 * w, -.10 * h, tail) }, .12 * h, (a, b) => Lit(dark, .85 + .35 * Math.Abs(Math.Sin(a * 11))), 5);
        }
        static void ServalsBird(Sculpt m) => Posed(m, C(0, 0, 0), C(0, 1, 0), C(1, 0, 0), q => Preybird(q, .0300, -.0300, -.0400, .0480, .0145, .0145, .0440, C(.25, .140, .060), C(.52, .37, .22), C(.120, .064, .030)));
        static void FalconsPrey(Sculpt m) => Preybird(m, .0250, -.0230, -.0380, .0320, .0135, .0120, .0215, C(.150, .105, .066), C(.36, .28, .20), C(.075, .052, .034));

        // ---- ants and their like: it looks along z, y its feet; six legs, two feelers; long_: half its length
        static void Antlet(Sculpt m, double y, double long_, double[] skin, double[] sheen, double[] head, double wide = 1, bool thorns = false)
        {
            double k = long_ / .020, r = k * wide; Orb(m, C(0, y + .0074 * k, .0098 * k - .005 * k), .0046 * r, .0040 * k, .0052 * k, t => Mix(head, sheen, Ease(.2, 1, t) * .5), 7, 4); Orb(m, C(0, y + .0068 * k, -.0030 * k), .0028 * r, .0030 * k, .0052 * k, t => Mix(skin, sheen, Ease(.3, 1, t) * .4), 6, 4);
            Orb(m, C(0, y + .0058 * k, -.0090 * k), .0014 * r, .0020 * k, .0016 * k, t => skin, 5, 3); var tail = new Hide(new[,] { { -.0238 * k, y + .0060 * k, .0010 * r, .0010 * k, .0010 * k }, { -.0205 * k, y + .0068 * k, .0045 * r, .0036 * k, .0038 * k }, { -.0160 * k, y + .0076 * k, .0062 * r, .0050 * k, .0050 * k }, { -.0118 * k, y + .0070 * k, .0046 * r, .0038 * k, .0038 * k }, { -.0092 * k, y + .0060 * k, .0012 * r, .0012 * k, .0012 * k } });
            tail.Draw(m, 7, 1, (u, a) => Mix(skin, sheen, (Math.Round(u) % 2 == 0 ? .65 : 0) * Ease(-.2, .8, Math.Sin(a))));
            foreach (int s in new[] { -1, 1 })
            {
                for (int i = -1; i <= 1; i++) { double z = (-.0025 + .0030 * i) * k, away = (i == 0 ? .0118 : .0100) * k, on = z + .0075 * i * k; m.Stick(new[] { C(.0015 * s * r, y + .0058 * k, z), C(.55 * away * s, y + .0092 * k, z + .45 * (on - z)), C(away * s, y + .0004 * k, on) }, new[] { .00075 * k, .00060 * k, .00035 * k }, skin, t => 1.25, 3); }
                m.Stick(new[] { C(.0018 * s * r, y + .0098 * k, .0086 * k), C(.0050 * s * k, y + .0128 * k, .0118 * k), C(.0062 * s * k, y + .0096 * k, .0170 * k) }, new[] { .00055 * k, .00045 * k, .00050 * k }, skin, t => 1.3, 3);
                if (thorns) m.Stick(new[] { C(.0014 * s * r, y + .0088 * k, -.0040 * k), C(.0034 * s * r, y + .0128 * k, -.0056 * k) }, new[] { .0007 * k, .0002 * k }, skin, t => 1.4, 3);
                Orb(m, C(.0036 * s * r, y + .0084 * k, .0070 * k), .0010 * k, .0011 * k, .0012 * k, t => C(.010, .009, .009), 4, 2);
            }
        }
        static void WoodAnt(Sculpt m) => Antlet(m, 0, .0200, C(.030, .014, .010), C(.19, .120, .085), C(.055, .018, .010));
        static void LeafAnt(Sculpt m) => Antlet(m, 0, .0290, C(.090, .022, .011), C(.33, .125, .060), C(.105, .026, .012), 1.05, true);
        static void Termite(Sculpt m) => Antlet(m, -.0052, .0130, C(.72, .58, .36), C(.90, .82, .62), C(.50, .27, .095), 1.25);

        // ---- grubs and caterpillars along z, from tail to head; bow: how high its back is arched
        static void Grublet(Sculpt m, double tail, double head, double r, double y, double bow, double[] skin, double[] crease, double[] face, int rings)
        {
            int n = rings * 2 + 1; var row = new double[n, 5]; for (int k = 0; k < n; k++) { double t = k / (n - 1.0), fat = r * Math.Pow(Math.Sin(Math.PI * (.09 + .80 * t)), .45) * (k % 2 == 0 ? .86 : 1); row[k, 0] = tail + (head - tail) * t; row[k, 1] = y + bow * Math.Sin(Math.PI * t); row[k, 2] = fat; row[k, 3] = fat; row[k, 4] = .90 * fat; }
            new Hide(row).Draw(m, 9, 1, (u, a) => Mix((int)Math.Round(u) % 2 == 0 ? crease : skin, Lit(skin, 1.12), .4 * Math.Max(0, Math.Sin(a)))); double f = .80 * r; Orb(m, C(0, y - .05 * r, head + .35 * f), .82 * f, .82 * f, .70 * f, t => Lit(face, .9 + .5 * Math.Max(0, t)), 8, 5);
            foreach (int s in new[] { -1, 1 }) { Ball(m, .52 * f * s, y + .18 * f, head + .80 * f, .14 * f, .16 * f, .12 * f, C(.010, .009, .008)); for (int k = 0; k < 3; k++) Orb(m, C(.46 * r * s, y - .82 * r + bow * .4, head - (.10 + .11 * k) * (head - tail)), .13 * r, .22 * r, .13 * r, t => Lit(face, .8), 5, 3); }
        }
        static void BeetleGrub(Sculpt m) => Posed(m, C(0, 0, 0), C(0, 1, 0), C(1, 0, 0), q => Grublet(q, -.0130, .0120, .0052, .0062, .0010, C(.88, .81, .58), C(.62, .50, .30), C(.35, .140, .040), 6));
        static void HoopoesGrub(Sculpt m) => Posed(m, C(0, -.0010, 0), C(0, 1, 0), C(1, 0, 0), q => Grublet(q, -.0135, .0100, .0052, 0, .0022, C(.89, .82, .68), C(.63, .51, .36), C(.40, .180, .060), 6));
        static void CaveLarva(Sculpt m) => Grublet(m, -.0130, .0100, .0040, 0, .0008, C(.21, .155, .080), C(.105, .074, .038), C(.115, .080, .040), 7);
        static void GreenCaterpillar(Sculpt m) => Grublet(m, -.0168, .0140, .0038, 0, .0012, C(.23, .42, .050), C(.105, .230, .030), C(.31, .30, .060), 7);
        // the blackbird's worm: 1 long, for the scene draws it out
        static void Earthworm(Sculpt m)
        {
            const int N = 34; int from = m.Count, first = m.Tri.Count; double[] pink = C(.60, .215, .200), dark = C(.36, .115, .110), band = C(.70, .33, .24);
            for (int k = 0; k <= N; k++) for (int q = 0; q < 8; q++) { double t = (double)k / N, w = 2 * Math.PI * q / 8, r = .0100 * Math.Min(1, .25 + 9 * Math.Min(t, 1 - t)) * (k % 2 == 0 ? .90 : 1) * (t > .62 && t < .74 ? 1.12 : 1); m.Corner(C(r * Math.Cos(w), r * Math.Sin(w), t), C(Math.Cos(w), Math.Sin(w), 0), t > .62 && t < .74 ? band : k % 2 == 0 ? dark : pink, .92 + .18 * Math.Max(0, Math.Sin(w))); }
            for (int k = 0; k < N; k++) for (int q = 0; q < 8; q++) { int a = from + k * 8 + q, b = from + k * 8 + (q + 1) % 8; m.Lay(a, b, a + 8); m.Lay(b, b + 8, a + 8); }
            for (int e = 0; e < 2; e++) { int ring = from + e * N * 8, tip = m.Corner(C(0, 0, e), C(0, 0, e * 2 - 1), pink); for (int q = 0; q < 8; q++) m.Lay(ring + (q + 1 - e) % 8, ring + (q + e) % 8, tip); }
            m.Settle(first);
        }

        // ---- flies: it looks along z, s: half its length
        static void Housefly(Sculpt m, double s, double span)
        {
            double[] black = C(.022, .024, .030), sheen = C(.10, .13, .15), pane = C(.70, .77, .82); Orb(m, C(0, 0, .18 * s), .42 * s, .44 * s, .44 * s, t => Mix(black, sheen, Ease(0, 1, t)), 9, 6); Orb(m, C(0, -.05 * s, -.48 * s), .40 * s, .38 * s, .52 * s, t => Mix(black, C(.13, .115, .095), Ease(-.6, .6, Math.Sin(t * 14))), 9, 8); Orb(m, C(0, .02 * s, .72 * s), .36 * s, .32 * s, .26 * s, t => black, 8, 5);
            foreach (int k in new[] { -1, 1 })
            {
                Ball(m, .25 * s * k, .06 * s, .78 * s, .17 * s, .24 * s, .20 * s, C(.26, .040, .024));
                Fin(m, new[] { C(.16 * s * k, .40 * s, .30 * s), C(.62 * span * k, .62 * s, .08 * s), C(span * k, .56 * s, -.62 * s) }, new[] { C(.12 * s * k, .38 * s, .02 * s), C(.30 * span * k, .46 * s, -.60 * s), C(.72 * span * k, .50 * s, -1.02 * s) }, .03 * s, (a, b) => Lit(pane, Math.Abs(Math.Sin(a * 9)) > .93 ? .62 : 1), 5);
                for (int i = -1; i <= 1; i++) m.Stick(new[] { C(.22 * s * k, -.25 * s, (.16 + .18 * i) * s), C(.56 * s * k, -.24 * s, (.16 + .38 * i) * s), C(.70 * s * k, -.72 * s, (.14 + .56 * i) * s) }, new[] { .055 * s, .045 * s, .030 * s }, black, t => 1.3, 3);
            }
        }
        static void ChameleonsFly(Sculpt m) => Posed(m, C(0, 0, 0), C(0, 1, 0), C(1, 0, 0), q => Housefly(q, .0180, .0190));
        static void GeckosFly(Sculpt m) => Posed(m, C(0, 0, 0), C(0, 1, 0), C(1, 0, 0), q => Housefly(q, .0066, .0110));
        static void SnatchedHopper(Sculpt m) => Posed(m, C(0, 0, 0), C(0, 1, 0), C(1, 0, 0), q =>
        {
            double[] green = C(.150, .335, .042), pale = C(.33, .47, .110), dark = C(.075, .190, .024); new Hide(new[,] { { -.0175, .0006, .0012, .0012, .0012 }, { -.0100, .0002, .0032, .0032, .0032 }, { .0000, .0004, .0038, .0040, .0036 }, { .0080, .0008, .0036, .0044, .0036 }, { .0130, .0010, .0024, .0030, .0030 } }).Draw(q, 10, 2, (u, a) => Mix(pale, green, Ease(-.4, .1, Math.Sin(a))));
            Orb(q, C(0, .0012, .0162), .0032, .0044, .0030, t => Mix(pale, green, Ease(-.6, .4, t)), 9, 6);
            foreach (int s in new[] { -1, 1 })
            {
                Ball(q, .0026 * s, .0034, .0172, .0010, .0014, .0013, C(.090, .045, .018)); q.Stick(new[] { C(.0008 * s, .0050, .0182), C(.0036 * s, .0080, .0220), C(.0056 * s, .0076, .0255) }, new[] { .0004, .0003, .0002 }, dark, t => 1, 3);
                Fin(q, new[] { C(.0030 * s, .0036, .0090), C(.0040 * s, .0040, -.0040), C(.0014 * s, .0034, -.0200) }, new[] { C(.0004 * s, .0052, .0080), C(.0004 * s, .0058, -.0040), C(.0002 * s, .0044, -.0210) }, .0006, (a, b) => Lit(green, .80 + .25 * b), 5);      // its wings, folded like a roof
                q.Stick(new[] { C(.0032 * s, .0000, .0030), C(.0070 * s, .0052, -.0060), C(.0096 * s, .0098, -.0140) }, new[] { .0018, .0021, .0008 }, green, t => 1.05, 6); q.Stick(new[] { C(.0096 * s, .0098, -.0140), C(.0110 * s, .0020, -.0110), C(.0125 * s, -.0045, -.0085) }, new[] { .0007, .0006, .0005 }, dark, t => 1.1, 4);
                foreach (double z in new[] { .0060, .0110 }) q.Stick(new[] { C(.0026 * s, -.0014, z), C(.0066 * s, .0010, z + .0016), C(.0080 * s, -.0048, z + .0024) }, new[] { .0006, .0005, .0004 }, dark, t => 1.1, 3);
            }
        });

        // ---- and what is no longer alive: a crayfish for the raccoon, a bone, a piece of cheese, an acorn
        static void RaccoonsCrayfish(Sculpt m) => Ornaments.Put(m, Crayfish, C(0, 0, 0), .42, 0);
        static void ChewedBone(Sculpt m)
        {
            double[] bone = C(.84, .77, .62), end = C(.70, .58, .42); new Hide(new[,] { { -.0400, 0, .0100, .0078, .0078 }, { -.0280, 0, .0068, .0060, .0060 }, { 0, .0008, .0060, .0056, .0056 }, { .0280, 0, .0068, .0060, .0060 }, { .0400, 0, .0100, .0078, .0078 } }).Draw(m, 11, 3, (u, a) => Lit(bone, .92 + .12 * Sculpt.Dice(Math.Round(u * 3) + Math.Round(a * 2) * 9, 3521)));
            foreach (int s in new[] { -1, 1 }) foreach (int x in new[] { -1, 1 }) Orb(m, C(.0088 * x, .0008 * x * s, .0430 * s), .0094, .0088, .0098, t => Mix(end, bone, .55 + .45 * Math.Abs(t)), 11, 7);
        }
        static void RavensCheese(Sculpt m)
        {
            double[] paste = C(.90, .60, .115), rind = C(.62, .270, .035), hole = C(.60, .34, .045); double[] A = C(-.0205, 0, -.0118), B = C(.0205, 0, -.0118), T = C(0, 0, .0240); double Bulge(double s) => .0022 * Math.Sin(Math.PI * s);
            Plate(m, 8, 6, (u, v) => { var back = C(A[0] + (B[0] - A[0]) * u, 0, A[2] - Bulge(u)); double t = v * .96; return C(back[0] + (T[0] - back[0]) * t, 0, back[2] + (T[2] - back[2]) * t); }, (u, v) => .0078, (u, v, up) => v < .05 ? rind : Lit(paste, .94 + .12 * Sculpt.Dice(Math.Round(u * 8), 3531 + Math.Round(v * 6))));
            foreach (var (x, z, r) in new[] { (-.0070, -.0040, .0030), (.0065, -.0060, .0022), (.0015, .0060, .0024), (-.0010, -.0085, .0016) }) foreach (int s in new[] { -1, 1 }) Orb(m, C(x * s, .0076 * s, z), r, .0006, r, t => hole, 9, 3);
            foreach (int s in new[] { -1, 1 }) { double[] n = Sculpt.Unit(C(.0350 * s, 0, .0205)); Orb(m, C(.0105 * s + n[0] * .0002, .0010 * s, .0056), .0020, .0026, .0020, t => hole, 8, 4); }
        }
        static void JaysAcorn(Sculpt m)
        {
            double[] nut = C(.36, .175, .036), pale = C(.60, .40, .150), cup = C(.120, .068, .026); Turn(m, new[,] { { 0, -.0172 }, { .0014, -.0160 }, { .0030, -.0150 }, { .0085, -.0118 }, { .0115, -.0060 }, { .0125, .0020 }, { .0122, .0110 } }, 14, (k, w) => Lit(k < 2 ? C(.10, .055, .020) : Mix(nut, pale, .45 * Math.Max(0, Math.Cos(w * 1 + .6)) + (k > 5 ? .3 : 0)), .92 + .12 * Math.Abs(Math.Sin(w * 7))));
            Turn(m, new[,] { { .0122, .0080 }, { .0142, .0076 }, { .0148, .0104 }, { .0136, .0142 }, { .0100, .0172 }, { .0050, .0188 }, { 0, .0192 } }, 18, (k, w) => Lit(cup, ((int)Math.Round(w / (2 * Math.PI) * 18) + k) % 2 == 0 ? 1.75 : .85), (k, w) => 1 + (((int)Math.Round(w / (2 * Math.PI) * 18) + k) % 2 == 0 ? .035 : -.030)); m.Stick(new[] { C(0, .0185, 0), C(.0010, .0225, .0004), C(.0030, .0255, .0010) }, new[] { .0016, .0013, .0015 }, cup, t => 1.4, 5);
        }
    }
}
