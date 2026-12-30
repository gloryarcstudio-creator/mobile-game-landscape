// Step U944: the caravan of the warm sands, the page's updateCamels (v61) that never came to this game (Core/Convoy). A guide in a white turban leads three camels with two humps on a rope, one behind the other: the
// first wears a bright rug with tassels and a bell, the second carries bales and a rolled carpet, the third tall jars, and a calf goes loose at the end. They go as camels go, both legs of a side almost together,
// rocking, and leave their round prints in the sand. At the end of a few ways the guide turns round to them and one after another they kneel: down on the fore knees first, then behind; before they go on they get
// up again. The models are this game's own.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class CamelTrain : Convoy
    {
        public static readonly string[] MADE = { "own_cml_body", "own_cml_calf", "own_cml_head", "own_cml_calfhead", "own_cml_upfore", "own_cml_lowfore", "own_cml_uphind", "own_cml_lowhind", "own_cml_rug", "own_cml_packs", "own_cml_jars", "own_cml_man", "own_cml_shoe", "own_cml_print" };
        public const int N = 4, CALF = 3, PRINTS = 128; const double SIZE = 1.08, STAY = 26;
        // the joints of a leg: how high the hip is, how long the upper and the lower part are; a stride, how much of it the foot is on the ground, how far down they kneel
        public const double HIP = .375, UPPER = .183, LOWER = .197; const double STRIDE = .28, STANCE = .62, DOWN = .335, FORE = .125, REAR = -.135, SIDE = .052, STEP = STRIDE * STANCE / 2;
        static readonly double[] BACK = { .86, 1.84, 2.82, 3.52 }, LARGE = { 1, .95, .98, .56 }, OFF = { .88, .38, 0, .5 };      // how far behind the guide each goes; when in a stride each foot comes down
        static readonly double[][] COLS = { new[] { 1.0, 1, 1 }, new[] { .84, .78, .72 }, new[] { 1.12, 1.10, 1.06 }, new[] { 1.16, 1.12, 1.05 } };
        public static readonly double[] NECK = { 0, .480, .150 };
        public struct Print { public double X, Y, Z, A, T; }
        public readonly Part Bodies, Calf, Heads, Small, UpFore, LowFore, UpHind, LowHind, Rug, Packs, Jars, Man, Shoes, Marks, Ropes; public readonly List<Print> Prints = new List<Print>();
        public readonly double[] Kneel = new double[N]; readonly double[][] at = new double[N + 1][], place = new double[N + 1][], body = new double[N][]; readonly double[,] was = new double[N, 2]; double quiet, bell = 2, turned; public int Rests; bool resting;

        public CamelTrain(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 945) : base(land, lands, sites, folk, seed, SAND, 4, 19, N + 1, new Habit { Fast = .34, Gain = .25, Brake = .55, Bend = .75, Wide = .16, Round = 9.5, Long = 4.1, Ahead = .5, Field = 110, Ways = 1, Cut = .42, Loop = 1.1 })
        {
            Bodies = NewTinted(MADE[0], N, true); Calf = NewTinted(MADE[1], 1, true); Heads = NewTinted(MADE[2], N, true); Small = NewTinted(MADE[3], 1, true); UpFore = NewTinted(MADE[4], 2 * N, true); LowFore = NewTinted(MADE[5], 2 * N, true); UpHind = NewTinted(MADE[6], 2 * N, true); LowHind = NewTinted(MADE[7], 2 * N, true);
            Rug = NewPart(MADE[8], 1, true); Packs = NewPart(MADE[9], 1, true); Jars = NewPart(MADE[10], 1, true); Man = NewPart(MADE[11], 1, true); Shoes = NewPart(MADE[12], 2, true); Marks = NewPart(MADE[13], PRINTS, false, 0x9a7038, .42); Ropes = NewPart("own_dsg_line", 12, false);
            for (int k = 0; k <= N; k++) { at[k] = new double[4]; place[k] = new double[16]; if (k < N) body[k] = new double[16]; }
        }
        protected override void Gone() { base.Gone(); Prints.Clear(); Array.Clear(Kneel, 0, N); quiet = turned = 0; resting = false; }
        protected override void Begin() { for (int k = 0; k < N; k++) was[k, 0] = was[k, 1] = 0; }
        protected override double Rest() => 13 + Rand() * 10;
        protected override bool Ready() => Array.TrueForAll(Kneel, k => k <= 0);
        protected override bool Ours(double wx, double wz) { for (int k = 1; k <= N; k++) if (Hyp(at[k][0] + TerraMath.Wdx(at[k][0], at[k][1]) - wx, at[k][1] + TerraMath.Wdz(at[k][0], at[k][1]) - wz) < .35) return true; return false; }

        // the way of a foot in a stride: on the ground it goes back under the body, then it is lifted and swings forward
        static void Tread(double c, out double z, out double up) { c -= Math.Floor(c); if (c < STANCE) { z = STEP * (1 - 2 * c / STANCE); up = 0; return; } double u = (c - STANCE) / (1 - STANCE); z = STEP * (2 * u * u * (3 - 2 * u) - 1); up = .042 * Math.Sin(Math.PI * u); }
        // the angles of the upper and the lower part of a leg whose foot stands z before its hip and y below it; the knee always goes forward
        public static void Bend(double y, double z, out double upper, out double lower)
        {
            double d = Math.Min(UPPER + LOWER - .0005, Math.Max(LOWER - UPPER + .002, Hyp(y, z))), on = Math.Atan2(z, y); upper = on + Math.Acos(Math.Max(-1, Math.Min(1, (UPPER * UPPER + d * d - LOWER * LOWER) / (2 * UPPER * d))));
            lower = on - Math.Acos(Math.Max(-1, Math.Min(1, (LOWER * LOWER + d * d - UPPER * UPPER) / (2 * LOWER * d))));
        }
        static double Soft(double a, double b, double x) { double t = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t); }

        public override void Update(double dt, double t)
        {
            Hide(); bool on = Here(dt, 22, 46, .85); Fade += ((on ? 1 : 0) - Fade) * Math.Min(1, dt * .7); if (Fade < .02) { if (!on && there) Gone(); return; }
            if (!there) { if (on) Start(); if (!there) return; }
            Go(dt); if (!there) return; double go = Math.Min(1, V / .16); quiet = V > 0 ? 0 : quiet + dt; Lead(dt, t, go); var hand = new double[3]; Tip(place[N], -.094, .175, -.056, hand);
            if (!resting && Kneel[0] > .3) { resting = true; Rests++; } else if (resting && V > .1) resting = false;
            for (int k = 0; k < N; k++) Animal(k, dt, t, go, hand);
            for (int k = Prints.Count - 1; k >= 0; k--) { var q = Prints[k]; q.T += dt; if (q.T > STAY) Prints.RemoveAt(k); else Prints[k] = q; }
            foreach (var q in Prints) { double s = SIZE * Math.Min(1, (STAY - q.T) / 6) * Fade; Marks.Put(M4.T(q.X, q.Y, q.Z), M4.RY(q.A), M4.S(s, 1, s)); }
            if (V > .1 && Fade > .6 && (bell -= dt) <= 0) { bell = 1.1 + Rand() * 1.2; if (NearBy(at[1][0], at[1][1], 13)) { Beep(1700, .35, .005, "sine", 1650); Beep(2550, .25, .003, "sine", 2500, .05); } }
            if (Fade > .7) Tell("camel1", "По тёплым пескам прошёл караван верблюдов");
        }

        void Animal(int k, double dt, double t, double go, double[] rope)
        {
            var p = at[k + 1]; double old = p[2]; Behind(BACK[k], p); p[2] = there && old != 0 && dt > 0 ? old + Swing(p[2] - old) * Math.Min(1, dt * 4) : p[2]; p[3] = Level(k + 1, p[0], p[1], dt);
            // it kneels a while after the others stopped and gets up before they go on
            bool rest0 = !Runs && V <= 0 && quiet > 1.4 + .9 * k && rest > 3.6 + .5 * k; double kn = Kneel[k]; Kneel[k] = Math.Max(0, Math.Min(1, kn + (rest0 ? dt : -dt) / 2.6)); if ((kn <= 0 && rest0 || kn >= 1 && !rest0) && dt > 0 && Rand() < .6 && NearBy(p[0], p[1], 13)) Beep(k == CALF ? 150 : 95, .8, .012, "sawtooth", k == CALF ? 120 : 76);
            kn = Kneel[k]; double large = LARGE[k] * SIZE, c = Run / (STRIDE * large) + k * .37, size = large * Fade, bob = (.007 * Math.Sin(4 * Math.PI * c) - .004) * go, fore = HIP - DOWN * Soft(0, .6, kn) + bob, hind = HIP - DOWN * Soft(.35, 1, kn) + bob, pit = Math.Atan2(hind - fore, FORE - REAR);
            M4.Yxz(p[0] + TerraMath.Wdx(p[0], p[1]), p[3], p[1] + TerraMath.Wdz(p[0], p[1]), 0, p[2], 0, size, place[k]); double breath = .004 * Math.Sin(t * 1.6 + k), mid = (FORE + REAR) / 2; var col = COLS[k];
            M4.Into(body[k], place[k], M4.T(0, (fore + hind) / 2 + breath * kn, mid), M4.RX(pit), M4.RZ(.030 * Math.Sin(2 * Math.PI * c) * go), M4.T(0, -HIP, -mid)); (k == CALF ? Calf : Bodies).In(col).Add(body[k]);
            double look = (1 - go) * (.42 * Math.Sin(t * .31 + k * 2.1) + .16 * Math.Sin(t * .83 + k)) + go * .06 * Math.Sin(t * .7 + k), nod = go * .055 * Math.Sin(4 * Math.PI * c + .8) - pit * .85 + (1 - go) * .05 * Math.Sin(t * .47 + k * 1.7);
            var head = (k == CALF ? Small : Heads).In(col); head.Put(body[k], M4.T(NECK[0], NECK[1], NECK[2]), M4.RY(look), M4.RX(nod)); var h = head.M[head.N - 1];
            for (int l = 0; l < 4; l++)
            {
                double x = (l % 2 == 0 ? -1 : 1) * (SIDE + .022 * kn), z = l < 2 ? FORE - .078 * Soft(.1, .6, kn) : REAR + .080 * Soft(.4, 1, kn), high = l < 2 ? fore : hind; Tread(c + OFF[l], out double fz, out double up); Bend(high - up * go, fz * go, out double a, out double b);
                (l < 2 ? UpFore : UpHind).In(col).Put(place[k], M4.T(x, high, z), M4.RX(-a)); (l < 2 ? LowFore : LowHind).In(col).Put(place[k], M4.T(x, high - UPPER * Math.Cos(a), z + UPPER * Math.Sin(a)), M4.RX(-b));
                if (l < 2 || k > 1 || dt <= 0) continue; double q = c + OFF[l], n = Math.Floor(q); if (was[k, l - 2] != 0 && n > was[k, l - 2] && go > .3) Tramp(p, x * large, (z + STEP) * large); was[k, l - 2] = n;
            }
            if (k == 0) Rug.Add(body[k]); else if (k == 1) Packs.Add(body[k]); else if (k == 2) Jars.Add(body[k]);
            if (k == CALF) return; var ring = new double[3]; Tip(h, 0, .168, .300, ring); for (int q = 0; q < 4; q++) M4.Stick(On(rope, ring, 0, q / 4.0), On(rope, ring, 1, q / 4.0), On(rope, ring, 2, q / 4.0), On(rope, ring, 0, (q + 1) / 4.0), On(rope, ring, 1, (q + 1) / 4.0), On(rope, ring, 2, (q + 1) / 4.0), 0, Ropes.Next()); Tip(body[k], 0, .552, -.165, rope);
        }
        // a slack rope between two places
        static double On(double[] a, double[] b, int i, double u) => a[i] + (b[i] - a[i]) * u - (i == 1 ? .28 * u * (1 - u) : 0);
        static void Tip(double[] m, double x, double y, double z, double[] r) { for (int i = 0; i < 3; i++) r[i] = m[i] * x + m[4 + i] * y + m[8 + i] * z + m[12 + i]; }
        void Tramp(double[] p, double x, double z)
        {
            double gx = p[0] + Math.Cos(p[2]) * x + Math.Sin(p[2]) * z, gz = p[1] - Math.Sin(p[2]) * x + Math.Cos(p[2]) * z; if (Prints.Count >= PRINTS) Prints.RemoveAt(0); Prints.Add(new Print { X = gx + TerraMath.Wdx(gx, gz), Y = land.StandY(gx, gz) + .005, Z = gz + TerraMath.Wdz(gx, gz), A = p[2] });
        }

        // the guide goes before them; while they rest he looks after them
        void Lead(double dt, double t, double go)
        {
            var p = at[0]; Behind(0, p); p[2] = A; p[3] = Level(0, X, Z, dt); bool back = !Runs && quiet > .6 && rest > 1.6; turned += ((back ? 1 : 0) - turned) * Math.Min(1, dt * 2.2); double c = Run / .30, size = SIZE * Fade, a = A + (Math.PI - .35) * turned + (1 - go) * .10 * Math.Sin(t * .5);
            M4.Yxz(p[0] + TerraMath.Wdx(p[0], p[1]), p[3], p[1] + TerraMath.Wdz(p[0], p[1]), 0, a, 0, size, place[N]); Man.Put(place[N], M4.T(0, .004 * Math.Sin(4 * Math.PI * c) * go, 0), M4.RZ(.030 * Math.Sin(2 * Math.PI * c) * go), M4.RX(.03 * go));
            for (int s = 0; s < 2; s++) { Tread(c + .5 * s, out double z, out double up); Shoes.Put(place[N], M4.T((s - .5) * .076, up * .7 * go, z * .8 * go)); }
        }
    }

    public static partial class Herds
    {
        static readonly double[] CMLSAND = { .50, .295, .125 }, CMLWOOL = { .215, .108, .042 }, CMLPALE = { .66, .46, .255 }, CMLPAD = { .20, .125, .070 }, TASSEL = { .82, .58, .13 };

        static Hide CamelHide() => new Hide(new[,] { { -.205, .478, .016, .020, .028 }, { -.187, .478, .050, .050, .060 }, { -.140, .474, .076, .064, .082 }, { -.070, .468, .090, .068, .092 }, { 0, .465, .095, .068, .098 }, { .070, .468, .090, .072, .100 }, { .135, .476, .074, .074, .094 }, { .172, .486, .052, .058, .068 }, { .194, .490, .026, .030, .038 } });
        static void CamelBody(Sculpt m) => CamelOf(m, 1);
        static void CamelCalf(Sculpt m) => CamelOf(m, .62);
        static void CamelHead(Sculpt m) => CamelHeadOf(m, false);
        static void CamelCalfHead(Sculpt m) => CamelHeadOf(m, true);

        // a cloth between the humps, hanging down on both sides and broader there; stripes along its edges and tassels
        static void Saddlecloth(Sculpt m, Func<double, double, double[]> colour, double low, double[] tassel)
        {
            const int U = 8, W = 30; var h = CamelHide(); int from = m.Count, first = m.Tri.Count; double[] P(double e, double q, double off) { double w = Math.PI / 2 + q * (Math.PI / 2 + low), wide = .034 + .042 * Ease(.15, .75, Math.Abs(q)), u = 4 + e * wide / .070 - .06; return Plus(h.At(u, w), h.Out(u, w), off); }
            for (int i = 0; i <= U; i++) for (int j = 0; j <= W; j++) { double e = 2.0 * i / U - 1, q = 2.0 * j / W - 1; bool rim = i == 0 || i == U || j == 0 || j == W; double w = Math.PI / 2 + q * (Math.PI / 2 + low); m.Corner(P(e, q, rim ? .001 : .0085 + .0015 * Math.Sin(j * 1.9 + i)), h.Out(4, w), colour(e, q)); }
            for (int i = 0; i < U; i++) for (int j = 0; j < W; j++) { int a = from + i * (W + 1) + j; m.Face(a, a + 1, a + W + 1); m.Face(a + 1, a + W + 2, a + W + 1); } m.Light(from, first);
            if (tassel != null) foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 7; k++) { var p = P((k - 3) / 3.2, s, .005); m.Stick(new[] { p, C(p[0] + .002 * s, p[1] - .012, p[2]), C(p[0] + .003 * s, p[1] - .034, p[2]) }, new[] { .0030, .0058, .0072 }, tassel, t => t < .3 ? .7 : 1.05, 7); }
        }
        static void CamelRug(Sculpt m)
        {
            double[] red = C(.60, .055, .045), blue = C(.060, .150, .400), gold = TASSEL, cream = C(.86, .76, .56);
            Saddlecloth(m, (e, q) => { double x = Math.Abs(e), y = Math.Abs(q); if (x > .80 || y > .95) return gold; if (x > .55 || y > .86) return blue; if (y > .40 && y < .82) { double d = Math.Abs(x) / .5 + Math.Abs(y - .61) / .17; if (d < .55) return cream; if (d < 1.05) return gold; } return red; }, .62, gold);
        }
        // two bales in sackcloth under ropes and a rolled carpet across between the humps
        static void CamelPacks(Sculpt m)
        {
            double[] sack = C(.58, .43, .255), rope = C(.33, .205, .100), wool = C(.075, .235, .240), cream = C(.84, .74, .54), red = C(.58, .085, .050); Saddlecloth(m, (e, q) => Math.Abs(e) > .72 ? cream : wool, .25, null);
            foreach (int s in new[] { -1, 1 })
            {
                Orb(m, C(.128 * s, .462, .000), .0460, .0740, .0900, y => Lit(sack, .80 + .26 * y), 18, 12); foreach (double z in new[] { -.040, .040 }) { var ring = new List<double[]>(); for (int k = 0; k <= 14; k++) { double w = 2 * Math.PI * k / 14, r = .93; ring.Add(C(.128 * s + Math.Cos(w) * .0480 * r, .462 + Math.Sin(w) * .0765 * r, z)); } m.Stick(ring, Even(15, .0034), rope, t => 1, 5); }
                m.Stick(new[] { C(.0400 * s, .552, .000), C(.0880 * s, .540, .000), C(.1180 * s, .520, .000) }, Even(3, .0046), rope, t => 1, 6);
            }
            for (int k = 0; k < 9; k++) { double a = -.108 + .024 * k; m.Stick(new[] { C(a, .582, -.008), C(a + .024, .582, -.008) }, Even(2, .0285), k % 4 == 0 ? cream : k % 2 == 0 ? wool : red, t => 1, 16); } foreach (int s in new[] { -1, 1 }) { Sized(m, C(.1085 * s, .582, -.008), 1, 0, 0, q => { var coil = new List<double[]>(); for (int k = 0; k <= 22; k++) { double r = .004 + .022 * k / 22, w = k * .8; coil.Add(C(0, Math.Cos(w) * r, Math.Sin(w) * r)); } q.Stick(coil, Even(23, .0026), Lit(red, .75), t => 1, 5); }); }
        }
        // a tall jar in a net on either side, waterskins behind
        static void CamelJars(Sculpt m)
        {
            double[] clay = C(.62, .270, .120), rope = C(.34, .215, .105), skin = C(.30, .170, .085), cloth = C(.72, .50, .16), edge = C(.50, .10, .055); Saddlecloth(m, (e, q) => Math.Abs(e) > .72 || Math.Abs(q) > .93 ? edge : cloth, .30, null);
            foreach (int s in new[] { -1, 1 })
            {
                Sized(m, C(.134 * s, .380, .034), 1, 0, 0, q => { Turn(q, new[,] { { 0, 0 }, { .018, .002 }, { .034, .030 }, { .045, .070 }, { .045, .105 }, { .034, .138 }, { .019, .156 }, { .0165, .172 }, { .0230, .186 }, { .0230, .190 }, { .0150, .188 }, { .0130, .170 } }, 20, (k, w) => Lit(clay, k == 5 || k == 3 ? .72 : k > 9 ? .45 : 1)); foreach (int e in new[] { -1, 1 }) q.Stick(new[] { C(0, .172, .0165 * e), C(0, .176, .0340 * e), C(0, .154, .0400 * e), C(0, .134, .0345 * e) }, Even(4, .0050), clay, t => .92, 7); });
                for (int k = 0; k < 8; k++) { double w0 = 2 * Math.PI * k / 8; foreach (int d in new[] { -1, 1 }) { var line = new List<double[]>(); foreach (var a in new[] { C(.030, .020, 0), C(.0460, .062, .25), C(.0470, .102, .5), C(.0360, .136, .75) }) { double w = w0 + d * a[2]; line.Add(C(.134 * s + Math.Cos(w) * a[0], .380 + a[1], .034 + Math.Sin(w) * a[0])); } m.Stick(line, Even(4, .0019), rope, t => 1, 4); } }
                m.Stick(new[] { C(.040 * s, .552, .006), C(.095 * s, .548, .020), C(.134 * s, .520, .034) }, Even(3, .0042), rope, t => 1, 6); Orb(m, C(.112 * s, .432, -.075), .0300, .0520, .0380, y => Lit(skin, .8 + .35 * y), 14, 9); m.Stick(new[] { C(.106 * s, .476, -.075), C(.095 * s, .505, -.070), C(.060 * s, .540, -.050) }, new[] { .0110, .0060, .0040 }, skin, t => 1, 7);
            }
        }
        // the guide: a blue robe down to the ankles, a red sash, a white turban with its end over the shoulder, a staff
        static void CamelGuide(Sculpt m)
        {
            double[] robe = C(.060, .165, .340), linen = C(.88, .84, .75), sash = C(.60, .090, .050), wood = C(.30, .165, .070); Somebody(m, 1, FigureShape.BALD, robe, robe, C(.050, .030, .020), new Manner { ArmL = -.52, ArmR = .80, OutL = .14, OutR = .16, NoLegs = true });
            Turn(m, new[,] { { .0800, .1560 }, { .0860, .1360 }, { .0920, .1000 }, { .0985, .0600 }, { .1030, .0240 }, { .1030, .0240 }, { .0960, .0240 }, { .0860, .0800 } }, 27, (k, w) => k == 4 ? Lit(TASSEL, .9) : Lit(robe, k > 5 ? .5 : 1 + .12 * Math.Sin(w * 9)), (k, w) => 1 + (k < 2 ? 0 : .030 * Math.Sin(w * 9)), .92);
            Turn(m, new[,] { { .0830, .1360 }, { .0905, .1400 }, { .0915, .1500 }, { .0890, .1600 }, { .0790, .1640 } }, 24, (k, w) => Lit(sash, k % 2 == 0 ? .8 : 1.1), null, .93); m.Stick(new[] { C(.052, .148, .074), C(.060, .110, .086), C(.058, .080, .092) }, new[] { .0085, .0090, .0110 }, sash, t => 1, 7);
            // the turban: turns of linen laid over one another
            Turn(m, new[,] { { .0700, .4060 }, { .0840, .4100 }, { .0905, .4260 }, { .0865, .4430 }, { .0700, .4600 }, { .0420, .4720 }, { .0160, .4760 }, { 0, .4760 } }, 26, (k, w) => Lit(linen, .84 + .05 * k)); for (int b = 0; b < 5; b++) { var at = new List<double[]>(); double tilt = (b - 2) * .22, spin = b * 1.25; for (int k = 0; k <= 15; k++) { double w = 2 * Math.PI * k / 15; at.Add(C(Math.Cos(w) * .0830, .4300 + .0065 * (b - 2) + Math.Sin(w + spin) * (.012 + .010 * Math.Abs(tilt)), Math.Sin(w) * .0830)); } m.Stick(at, Even(16, .0125), linen, t => .90 + .05 * (b % 3), 5); }
            m.Stick(new[] { C(.052, .4200, -.066), C(.068, .3600, -.072), C(.066, .3020, -.066), C(.058, .2500, -.072) }, new[] { .0110, .0130, .0135, .0160 }, linen, t => .93, 7); Orb(m, C(0, .4420, .0920), .0085, .0085, .0060, y => Lit(C(.05, .40, .36), .9 + .5 * y), 10, 6);
            m.Stick(new[] { C(.112, .010, .086), C(.108, .200, .084), C(.106, .400, .082), C(.106, .432, .090), C(.106, .442, .112), C(.106, .430, .130) }, new[] { .0072, .0070, .0068, .0066, .0064, .0050 }, wood, t => 1, 8);
        }
        static void CamelShoe(Sculpt m) { Orb(m, C(0, .0165, .0120), .0225, .0165, .0400, y => Lit(C(.40, .160, .060), y < .25 ? .55 : 1), 12, 8); m.Stick(new[] { C(0, .020, 0), C(0, .070, -.004) }, new[] { .0190, .0180 }, C(.80, .74, .62), t => .8, 8); m.Stick(new[] { C(0, .0170, .0440), C(0, .0270, .0540), C(0, .0350, .0500) }, new[] { .0090, .0055, .0030 }, C(.40, .160, .060), t => 1, 6); }
        // the print of a pad in the sand: two broad toes
        static void CamelPrint(Sculpt m) { foreach (int s in new[] { -1, 1 }) { int o = m.Corner(C(.0135 * s, 0, .004), C(0, 1, 0), C(1, 1, 1)), at = m.Count; for (int k = 0; k < 12; k++) { double w = 2 * Math.PI * k / 12; m.Corner(C(.0135 * s + Math.Cos(w) * .0125, 0, .004 + Math.Sin(w) * .0260), C(0, 1, 0), C(1, 1, 1)); } for (int k = 0; k < 12; k++) m.Face(o, at + (k + 1) % 12, at + k); } }
    }
}
