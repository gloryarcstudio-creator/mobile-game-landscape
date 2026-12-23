// Drying herbs under the eaves (step U649), the prototype's updateHerbs193 (HRB, hrStart, hrDraw): by day in the summer (eve under .4), not in
// rain over .2, the camera within 40, at a house's front (FrontScene) with a lawn cell 1.5–5 from the cell before it, its four tufts on level
// free ground. The resident goes to the lawn → pick 4 × (a step .5 s, a bend 1.2 s: the tuft goes into the basket) → go2 to the house → step
// .9 s → tie 1.2 s (the string grows along the front) → hang each bunch (a sidestep .5 s, a reach) → back .9 s. The bunches dry there for 300 s,
// fading to straw and swinging in the wind; new ones take their place. The first time goes in the chronicle; the message comes again after four
// minutes at least. Fog is not looked at. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Herbalist : FrontScene
    {
        public static readonly string[] STATES = { "off", "go", "pick", "go2", "step", "tie", "hang", "back" };
        static readonly double[][] FLOWERS = { Evening.Lin(0xa070c8), Evening.Lin(0xf0c838), Evening.Lin(0xf4f0e8), Evening.Lin(0xe890b0), Evening.Lin(0x8f6ad0) };   // HRB_COL
        static readonly double[] STRAW = Evening.Lin(0xc8b078), WHITE = { 1, 1, 1 };
        static readonly double[] LOW = { -.56, -.42, .42, .56 }, HIGH = { -.5, -.2, .2, .5 }, HUNG = { -.42, -.2, .2, .42 };
        const double LASTS = 300, STANDS = .17;         // how long the bunches hang; how far before the string the resident stands
        protected override string Hook => "herb193";
        protected override double Reach => 9;
        protected override double Off => STANDS;
        protected override double Patience => 70;

        public readonly Part Bunch, Flower, Line, Tuft, Basket, Fill, Sleeve;
        public double E, Dry = -1, Drawn, Fx, Fz, Tx, Tz;        // Drawn: how much of the string is up
        public int Hung, Picked, At, Lc = -1, Times;
        double ly, lz, x0, x1, ry, lift; double[] xs = new double[0], floors = new double[0];   // ry: how the house is turned; floors: the deck where the resident stands at each bunch
        double[][] stand = new double[0][], cols = new double[0][]; readonly double[][] pts = new double[4][]; readonly bool[] taken = new bool[4]; double told = double.NaN, now; double[] sleeve = WHITE;

        public Herbalist(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 193) : base(land, lands, sites, folk, seed)
        {
            Cool = 80; Bunch = NewTinted("rs_hrb_bun", 5, false); Flower = NewTinted("rs_hrb_fl", 9, false); Line = NewPart("rs_hrb_line", 1, false); Tuft = NewPart("rs_hrb_tuft", 4, true);
            Basket = NewPart("rs_hrb_bkt", 1, true); Fill = NewPart("rs_hrb_fill", 1, false); Sleeve = NewTinted("rs_hf_arm", 1, false);
        }

        // HRB_L: the string from the house's origin: its height, z, ends and the places of the bunches; under the eaves, of a tall house above the door
        static double[] Rope(Dim d) => d.L > 1 ? new[] { d.Y + .67, d.Z + .2, -d.W * .38, d.W * .38 } : new[] { d.Y + d.H - .05, d.Z + .1, -d.W * .46, d.W * .46 };
        protected override double[] Aim(Dim d) { var w = Rope(d); return new[] { (w[2] + w[3]) / 2, w[0], w[1] }; }
        protected override double Under(Dim d) { var w = Rope(d); return (w[2] + w[3]) / 2; }
        // step U681: a house with a model of its own has the string under the edge of its porch
        protected override IEnumerable<double[]> Places(OwnHouse h) { var q = h.Porch(); if (q == null || q[2] < .3) yield break; var p = h.At(0, q[1] + .015); yield return new[] { p[0], q[0] - .035, p[1], Math.Sin(h.Turn), Math.Cos(h.Turn), q[2] }; }
        // a point of the string, x0 to x1 along the page's front, turned with the house round its middle
        double[] On(double x) { double u = x - (x0 + x1) / 2; return ry == 0 ? new[] { x, lz } : new[] { (x0 + x1) / 2 + u * Math.Cos(ry), lz - u * Math.Sin(ry) }; }
        public bool Ok() => EveNow < .4 && !(Wet > .2) && CamDist() < 40;   // hrOk

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            var u = ToCam(); int W = land.W;
            foreach (var H in Fronts())
            {
                int fi = H.Fc % W, fj = H.Fc / W; var lawns = new List<KeyValuePair<double, int>>();
                for (int j = fj - 4; j <= fj + 5; j++)
                    for (int i = fi - 5; i <= fi + 5; i++)
                    {
                        if (!land.Inb(i, j)) continue;
                        int c = land.Idx(i, j), h = land.Heights[c]; double d = Hyp(i - fi, j - fj); if (d < 1.5 || d > 5 || !Yard(c, h)) continue;
                        bool level = true; for (int q = 0; q < 4 && level; q++) { var p = Spot(c, q); level = Yard(CellAt(p[0], p[1]), h); }
                        if (level) lawns.Add(new KeyValuePair<double, int>(d + (Seen(c, u[0], u[1]) ? 0 : 3), c));
                    }
                Sort(lawns, (p, q) => p.Key - q.Key);
                for (int s = 0; s < Math.Min(3, lawns.Count); s++)
                {
                    int lc = lawns[s].Value; var back = folk.PathTo(lc, H.Fc, 30); if (back == null || back.Count > 30) continue;
                    var near = Near(lc % W, lc / W, lc); if (near.Count == 0) return false;
                    foreach (var f in near)
                    {
                        var way = WayTo(f, lc); if (way == null || way.Count == 0) continue;
                        var w = H.Own == null ? Rope(H.D) : new[] { H.P[1], H.P[2], H.P[0] - H.P[5] + .04, H.P[0] + H.P[5] - .04 }; B = H.B; M = H.M; Fc = H.Fc; Lc = lc; for (int q = 0; q < 4; q++) { var p = Spot(lc, q); pts[q] = new[] { p[0], p[1], 0 }; taken[q] = false; }
                        Picked = Hung = 0; E = 0; ly = M[1] + w[0]; lz = M[2] + w[1]; x0 = M[0] + w[2]; x1 = M[0] + w[3]; ry = 0; xs = H.Own == null ? Array.ConvertAll(H.D.L > 1 ? HIGH : LOW, v => M[0] + v * H.D.W / 1.3) : Array.ConvertAll(HUNG, v => (x0 + x1) / 2 + v * (x1 - x0));
                        Dry = -1; Drawn = 0; cols = new double[4][]; for (int q = 0; q < 4; q++) cols[q] = FLOWERS[(q + Times) % FLOWERS.Length]; Times++;
                        stand = Array.ConvertAll(xs, x => Solve(x, M[2] + w[1] + STANDS)); floors = new double[xs.Length];
                        if (H.Own != null) { ry = H.Own.Turn; for (int q = 0; q < xs.Length; q++) { var p = On(xs[q]); p[0] += Math.Sin(ry) * STANDS; p[1] += Math.Cos(ry) * STANDS; floors[q] = H.Own.Floor(p[0] - M[0], p[1] - M[2]); stand[q] = Solve(p[0], p[1]); } }
                        sleeve = Evening.Lin(f.Col); X = Fc % W + .5; Z = Fc / W + .5; Call(f, way, lc); return true;
                    }
                }
            }
            return false;
        }
        // the four tufts round the lawn cell's centre
        double[] Spot(int c, int q) => new[] { c % land.W + .5 + Math.Cos(q * 1.57 + .6) * .3, c / land.W + .5 + Math.Sin(q * 1.57 + .6) * .3 };

        void Finish(bool keep)
        {
            Free(.6, 1); F = null; St = "off"; Basket.N = Fill.N = Sleeve.N = Tuft.N = 0;
            if (!keep) { Dry = -1; Drawn = 0; Bunch.N = Flower.N = Line.N = 0; }
        }

        public override void Update(double dt, double t)
        {
            now = t;
            if (St == "off")
            {
                if (Dry >= 0) { Dry += dt; if (Dry > LASTS || NoHouse) { Dry = -1; Drawn = 0; Hung = 0; Bunch.N = Flower.N = Line.N = 0; } else Draw(t); }
                if ((Cool -= dt) <= 0) Cool = Start(false) ? 200 + Rand() * 120 : 20;
                return;
            }
            bool walks = St == "go" || St == "go2";
            if (Gone || NoHouse || walks && ((W += dt) > Patience || !Arr && F.Next != Hook) || !walks && F.State != "idle") { Finish(Hung > 0); if (Hung > 0 && Dry < 0) Dry = 0; Cool = 40; return; }
            Begin(); bool near = NearCam(Fc); double fill = Math.Max(0, Picked - Hung * (double)Picked / Math.Max(1, xs.Length)) / 4, e = E += dt; var f = F; Sleeve.N = 0; if (!walks) f.Wait = 99;
            void Hold()
            {
                Basket.N = Fill.N = 0; Basket.Add(Held(-.12, .03, .03));
                if (fill > .02) Fill.Add(M4.Mul(Basket.M[0], M4.T(0, .05, 0), M4.S(.95, .3 + .9 * fill, .95)));
            }
            void Reach(double x, double y, double z) { Sleeve.N = 0; Sleeve.Add(Arm(x, y, z), sleeve); }
            void From() { Fx = f.X; Fz = f.Z; lift = f.SitY; }
            void To(double[] p, double k) { f.X = Fx + (p[0] - Fx) * k; f.Z = Fz + (p[1] - Fz) * k; }
            if (St == "go") { Hold(); if (Arr) { St = "pick"; E = 0; At = 0; From(); } }
            else if (St == "pick")
            {
                var p = pts[At];
                if (e < .5) { double way = Math.Atan2(p[0] - Fx, p[1] - Fz); f.Rot = way; To(new[] { p[0] - Math.Sin(way) * .16, p[1] - Math.Cos(way) * .16 }, Ease(e / .5)); f.RotX = 0; }
                else
                {
                    double u = Math.Min(1, (e - .5) / 1.2); f.RotX = Reduced ? .3 : .55 * Math.Sin(Math.PI * u); if (u > .45) p[2] = Math.Min(1, (u - .45) / .25);
                    if (u >= .7 && p[2] >= 1 && !taken[At]) { taken[At] = true; Picked++; if (near) Beep(1500, .04, .004, "square", 1100); }
                    if (u > .25 && u < .6) { var g = Ground(p); Reach(g[0], g[1] + .06, g[2]); }
                    if (u >= 1)
                    {
                        At++; E = 0; From();
                        if (At >= 4)
                        {
                            var back = WayTo(f, Fc); if (back == null || back.Count == 0) { Finish(false); Cool = 40; return; }
                            St = "go2"; Arr = false; W = 0; folk.Send(f, back, Hook);
                        }
                    }
                }
                Hold();
            }
            else if (St == "go2") { Hold(); if (Arr) { St = "step"; E = 0; From(); Hung = 0; Drawn = 0; Dry = -1; } }
            else if (St == "step")
            {
                var s = stand[0]; double u = Math.Min(1, e / .9); To(s, Ease(u)); f.SitY = floors[0] * Ease(u); f.Rot = u < .75 ? Math.Atan2(s[0] - Fx, s[1] - Fz) : Math.PI + ry; f.RotX = 0; Hold(); if (u >= 1) { St = "tie"; E = 0; }
            }
            else if (St == "tie") { f.Rot = Math.PI + ry; Drawn = Math.Min(1, e / 1.2); var end = On(x0 + .04); Reach(end[0], ly, end[1]); Hold(); if (Drawn >= 1) { St = "hang"; E = 0; At = 0; From(); } }
            else if (St == "hang")
            {
                f.Rot = Math.PI + ry;
                if (e < .5) { To(stand[At], Ease(e / .5)); f.SitY = lift + (floors[At] - lift) * Ease(e / .5); }
                else
                {
                    var up = On(xs[At]); Reach(up[0], ly - .02, up[1]);
                    if (Hung <= At && e >= .9) { Hung = At + 1; E = 0; if (near) Beep(900 + At * 90, .06, .004, "triangle", 700 + At * 90); }
                    else if (Hung > At && e >= .55)
                    {
                        At++; E = 0; From();
                        if (At >= xs.Length)
                        {
                            St = "back"; Tx = Fc % land.W + .5; Tz = Fc / land.W + .5;
                            if (near && !Said) { Said = true; if (ChronOnce == null || ChronOnce("herbs1") || double.IsNaN(told) || now - told > 240) { told = now; Say("Травница развесила пучки трав сушиться у дома"); } }   // «Житель впервые развесил травы сушиться»
                        }
                    }
                }
                Hold();
            }
            else if (St == "back")
            {
                double u = Math.Min(1, e / .9); To(new[] { Tx, Tz }, Ease(u)); f.SitY = lift * (1 - Ease(u)); f.Rot = u < .15 ? Math.PI + ry : Math.Atan2(Tx - Fx, Tz - Fz); Hold();
                if (u >= 1) { Dry = 0; Finish(true); Cool = 200 + Rand() * 120; return; }
            }
            Draw(t);
        }

        // hrDraw: the string, the bunches as they dry, the tufts still on the lawn
        void Draw(double t)
        {
            Line.N = Bunch.N = Flower.N = Tuft.N = 0;
            if (Drawn > 0) { double end = x0 + (x1 - x0) * Drawn; var p = On((x0 + end) / 2); var at = M4.T(p[0], ly, p[1]); var long1 = M4.S(Math.Max(.01, end - x0), 1, 1); Line.Add(ry == 0 ? M4.Mul(at, long1) : M4.Mul(at, M4.RY(ry), long1)); }
            double dry = Dry < 0 ? 0 : Math.Min(1, Dry / 240), wind = Wind;
            for (int k = 0; k < Hung; k++)
            {
                double pop = k == Hung - 1 && k == At && St == "hang" ? Math.Min(1, E / .35) : 1, rz = Reduced ? 0 : Math.Sin(t * 1.7 + k * 1.9) * .08 * (.4 + wind), sc = (.4 + .6 * pop) * 1.6;
                var p = On(xs[k]); var m = M4.Xyz(p[0], ly - .003, p[1], 0, k * .7, rz, sc); Bunch.Add(m, Lerp(WHITE, STRAW, dry * .75)); Flower.Add(Moved(m, -.112), Lerp(cols[k % 4], STRAW, dry * .6));
            }
            if (St != "go" && St != "pick") return;
            for (int q = 0; q < 4; q++)
            {
                var p = pts[q]; if (p[2] >= 1) continue;
                var g = Ground(p); var m = M4.Xyz(g[0], g[1], g[2], 0, q * 1.3, 0, Math.Max(.05, 1 - p[2]) * 1.3); Tuft.Add(m); Flower.Add(Moved(m, .085), cols[q]);
            }
        }
        // the same turn and size at a point y up its own axis
        static double[] Moved(double[] m, double y) { var p = At(m, 0, y, 0); var r = (double[])m.Clone(); r[12] = p[0]; r[13] = p[1]; r[14] = p[2]; return r; }
    }
}
