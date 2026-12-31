// Step U1189 (Core/Hutroom, HouseLife): a parrot on its perch in a hut of palm leaves. By day it looks about and preens; touched, it opens its wings and says «Привет!»; in the evening it sleeps, its feathers puffed up.
// Three kinds: green with a yellow face, scarlet, blue and gold. The wings that beat are a model of their own round the shoulders (WINGED): they are drawn higher and lower.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const int POLLIES = 3; public const double WINGED = .0400;
        static Bird Polly(int k, bool folded)
        {
            double[] green = C(.018, .27, .036), sky = C(.030, .165, .62), gold = C(.88, .54, .020), night = C(.022, .020, .020), white = C(.90, .87, .80);
            var b = new Bird { Y = .029, W = .0235, H = .0260, Back = -.026, Front = .026, HeadY = .0600, HeadZ = .012, HeadR = .0180, Upright = true, Neck = .0155, Bill = night, BillEnd = night, Hook = .0170, Ring = C(.88, .86, .78), TailLong = k == 0 ? .036 : .062, TailWide = k == 0 ? .0052 : .0046, TailSpread = k == 0 ? .24 : .10, TailLift = -.45, Leg = C(.20, .19, .17), Foot = 0, LegX = .0085, LegThick = .0022, Folded = folded };
            if (k == 0) { b.Top = green; b.Under = C(.10, .50, .060); b.Crown = C(.88, .58, .030); b.Cheek = C(.90, .64, .05); b.Throat = C(.38, .54, .05); b.Wing = green; b.Edge = C(.080, .48, .070); b.Bar = C(.68, .035, .030); b.Barred = u => u > .55 ? C(.022, .070, .36) : green; b.Tail = green; b.TailEnd = C(.68, .44, .050); }
            else if (k == 1) { b.Top = ARARED; b.Under = C(.62, .022, .018); b.Crown = b.Cheek = ARARED; b.Throat = C(.64, .024, .018); b.Wing = ARARED; b.Edge = C(.84, .080, .032); b.Bar = ARAGOLD; b.Barred = u => u < .24 ? ARAGOLD : Mix(ARABLUE, sky, u); b.Tail = ARARED; b.TailEnd = ARABLUE; b.Bill = white; }
            else { b.Top = sky; b.Under = gold; b.Breast = gold; b.Crown = C(.050, .30, .62); b.Cheek = sky; b.Throat = night; b.Wing = sky; b.Edge = C(.060, .36, .78); b.Bar = C(.040, .28, .66); b.Barred = u => Mix(sky, C(.016, .060, .34), u); b.Tail = sky; b.TailEnd = C(.022, .090, .42); }
            if (k > 0) { double[] own = b.Cheek; b.Face = (u, w, c) => { double s = Math.Sin(w); return u > 2.7 && s < .46 && s > -.60 ? white : c; }; }      // a macaw's bare white cheek
            return b;
        }
        static void PollySits(Sculpt m, int k) => Songbird(m, Polly(k, true));
        static void PollyBare(Sculpt m, int k) => Songbird(m, Polly(k, false));
        // both wings wide open and raised, their shoulders at the origin
        static void PollyWings(Sculpt m, int k)
        {
            var b = Polly(k, true); foreach (int s in new[] { -1, 1 })
            {
                double[] At(double t, double lift = 0) => C(s * (.012 + .040 * Math.Min(1, t * 1.6) + .006 * t), .034 * Math.Min(1, t * 1.6) + .004 * Math.Sin(Math.PI * t) + lift, .004 + .013 * Math.Sin(Math.PI * Math.Min(1, t * 1.15)));
                double[] Way(double a) => Sculpt.Unit(C(s * Math.Sin(a), .62 * Math.Sin(a), -Math.Cos(a))); double[] Side(double a) => Sculpt.Unit(C(-s * Math.Cos(a), -.62 * Math.Cos(a), -Math.Sin(a)));
                for (int q = 0; q < 11; q++) { double t = q / 10.0, a = 1.40 - 1.30 * (1 - t), l = .040 + .024 * Math.Sin(Math.PI * (.22 + .62 * t)); var o = At(t); var d = Way(a); double dark = 1 - .14 * (q % 2); Quill(m, new[] { o, Plus(o, d, l * .5), Plus(Plus(o, d, l), C(0, 1, 0), .003) }, Side(a), .0100, u => Lit(b.Barred(Math.Min(1, .25 + .75 * u)), dark)); }
                for (int row = 0; row < 3; row++) for (int q = 0; q < 8; q++) { double t = (q + .5 * (row % 2)) / 8, a = 1.30 - 1.2 * (1 - t), l = .027 - .007 * row; var o = At(t, .0024 + .0018 * row); var d = Way(a); var c = row == 0 ? b.Bar : Mix(b.Wing, b.Edge, .35 * (row - 1) + .2 * (q % 2)); Quill(m, new[] { o, Plus(o, d, l * .5), Plus(o, d, l) }, Side(a), .0086, u => Mix(c, b.Edge, .4 * u)); }
                m.Stick(new[] { C(s * .004, 0, .004), At(.3), At(.7), At(1) }, new[] { .0080, .0060, .0046, .0022 }, b.Wing, t => 1.05, 7);
            }
        }
        // its perch: a pole of bamboo on a round foot, a bar with a bowl for grain and one for water, a ring to play with
        static void Perch(Sculpt m, double[] at, double turn, int seed) => Posed(m, at, C(0, 1, 0), C(Math.Sin(turn), 0, Math.Cos(turn)), q =>
        {
            double top = Rooms.PERCHTOP; Turn(q, new[,] { { 0, 0 }, { .056, 0 }, { .058, .006 }, { .050, .012 }, { .018, .015 }, { 0, .016 } }, 20, (k, w) => Lit(OAKEN, 1.25), C(0, 0, 0)); Bamboo(q, C(0, .010, 0), C(0, top - .004, 0), .0085, seed); q.Stick(new[] { C(-.074, top - .0065, 0), C(.074, top - .0065, 0) }, Even(2, .0065), Lit(CANEWALL, 1.12), t => 1, 9);
            foreach (int s in new[] { -1, 1 }) { var bowl = C(s * .078, top - .010, 0); Turn(q, new[,] { { 0, 0 }, { .012, 0 }, { .0185, .010 }, { .0190, .016 }, { .0165, .016 }, { .0150, .0115 }, { 0, .0110 } }, 16, (k, w) => k > 4 ? s < 0 ? ROOMOCHRE : LAGOON : Lit(FIRECLAY, k == 3 ? 1.2 : .95), bowl); }
            for (int k = -1; k <= 1; k += 2) q.Stick(new[] { C(k * .0050, top - .055, 0), C(k * .030, top - .012, 0) }, Even(2, .0030), NETCORD, t => 1, 5);
        });
    }
}
