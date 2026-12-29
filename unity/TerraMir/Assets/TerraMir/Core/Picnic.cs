// A picnic on a blanket (step U576), the prototype's updatePicnic191 (PN, pnStart, pnBlanket, pnHeld): in the summer by day (eve under .45),
// not in rain or a storm over .2, the camera within 40, on a level patch (x ±.8, z ±.8 by .5) within 7 of the view, +z toward the camera.
// Three residents walk to their seats, the first carries the basket, the second the rolled blanket (they give up after 50 s). States: go →
// step .8 s → spread 1.4 s (the blanket unrolls along x) → unpack 1.6 s (bread, cheese, a jug, apples) → sit .6 s → feast 26 s (each now
// and then lifts an apple and bites it three times; one laughs every 3–6 s) → pack 1.5 s → fold 1.2 s → off. The first picnic near the
// view goes in the chronicle, with a message. Not ported: the sounds (their random is kept), the fog. Looks only.
using System;

namespace TerraMir.Core
{
    public sealed class Picnic : CompanyScene
    {
        public static readonly string[] STATES = { "off", "go", "step", "spread", "unpack", "sit", "feast", "pack", "fold" };
        static readonly double[] SX = { 0, -.64, .64 }, SZ = { -.62, -.02, -.02 }, LX = Steps(-.8, .81, .2), LZ = Steps(-.8, .51, .26);
        static double[] Steps(double a, double b, double by) { var L = new System.Collections.Generic.List<double>(); for (double v = a; v < b; v += by) L.Add(v); return L.ToArray(); }   // no last value falls on the end
        static readonly double[][] FOOD = { new[] { -.06, -.1, .1 }, new[] { .14, -.12, -.5 }, new[] { .2, .1, 0 }, new[] { -.14, .1, .3 } };   // where each lies and its turn
        protected override string Hook => "picnic191";
        public sealed class Eater { public bool Eats; public double T, U; public int Bites; }
        public readonly Eater[] Eaters = { new Eater(), new Eater(), new Eater() };
        public double Lt = 3, Le = 9; public int Lk = -1, Eaten;       // to the next laugh, since the last one, who laughs
        public readonly Part Blanket, Roll, Basket, Bite; readonly Part[] food;
        readonly double[][] at = new double[3][];      // where the last frame drew each

        public Picnic(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 191) : base(land, lands, sites, folk, seed)
        {
            Cool = 70; Blanket = NewPart("rs_pn_blanket", 1, false); Roll = NewPart("rs_pn_roll", 1, true); Basket = NewPart("rs_pn_basket", 1, true);
            food = new[] { NewPart("rs_pn_bread", 1, true), NewPart("rs_pn_cheese", 1, true), NewPart("rs_pn_jug", 1, true), NewPart("rs_pn_plate", 1, true) }; Bite = NewPart("rs_pn_bite", 3, false);
        }

        public override bool Ok() => EveNow < .45 && !(Wet > .2) && CamDist() < 40 && (YardFree == null || YardFree());   // pnOk
        protected override bool Choosy => false;
        protected override bool Moved => true;
        protected override double Patience => 50;
        protected override double Again => 20;
        protected override double Called() => 200 + Rand() * 120;
        protected override double Heading(double cx, double cz) { double dx = CamPX() - cx, dz = CamPZ() - cz, l = Hyp(dx, dz); if (l == 0) l = 1; return Math.Atan2(dx / l, dz / l); }

        public override bool Start(bool any)
        {
            if (St != "off" || !any && !Ok() || !Muster(any, LX, LZ, SX, SZ, 3, 10)) return false;
            Eaten = 0; Lt = 3; Lk = -1; Le = 9; foreach (var E in Eaters) { E.Eats = false; E.T = 1 + Rand() * 2.5; E.Bites = 0; E.U = 0; }
            return true;
        }
        protected override void End() { Dismiss(.5, 1); St = "off"; Hide(); Cool = 40; }

        double Face(Folk.Person f) => Math.Atan2(X - f.X, Z - f.Z);
        // pnHeld: in the k-th's hands; its lean aside does not count
        double[] Held(int k, double lx, double ly, double lz, double rz = 0) => M4.Mul(M4.T(at[k][0], at[k][1], at[k][2]), M4.RY(Band[k].Rot), M4.RX(Band[k].RotX), M4.T(lx, ly, lz), M4.RZ(rz));
        // pnPut: on the ground, or `up` over the middle's
        double[] Lay(double lx, double lz, double r, double sx, double s = 1, double up = double.NaN)
        {
            var p = In(lx, lz); return M4.Mul(M4.T(p[0] + TerraMath.Wdx(p[0], p[1]), (double.IsNaN(up) ? land.StandY(p[0], p[1]) : land.ArtRevision >= 455 ? land.StandY(p[0], p[1]) + up + Carpet.OVER : Gy + up) + .004, p[1] + TerraMath.Wdz(p[0], p[1])), M4.RY(Ry + r), M4.S(sx, s, s));
        }
        void Carry() { Basket.Add(Held(0, .12, .03, .02)); Roll.Put(Held(1, 0, .2, .12, Math.PI / 2), M4.S(.045, .36, .045)); }
        void Spread(double open)
        {
            double k = Math.Max(.06, open), r = .018 + .03 * (1 - k); Blanket.Add(Lay(-.45 + .45 * k, 0, 0, k)); if (k >= .995) return;
            var p = In(-.45 + .9 * k, 0); Roll.Put(M4.T(p[0] + TerraMath.Wdx(p[0], p[1]), Gy + r + .004, p[1] + TerraMath.Wdz(p[0], p[1])), M4.RY(Ry), M4.RX(Math.PI / 2), M4.S(r, .7, r));
        }
        void Food(int q, double s) { var P = FOOD[q]; food[q].Add(Lay(P[0], P[1], P[2], s, s, .006)); }

        public override void Update(double dt, double t)
        {
            bool off = St == "off"; for (int k = 0; k < Band.Count; k++) { Folk.Drawn(Band[k], out double x, out double y, out double z); at[k] = new[] { x, y, z }; }
            if (Meeting(dt, "step", 1)) { if (!off && St == "go") { for (int k = 0; k < 3; k++) if (Here[k]) Band[k].Rot = Face(Band[k]); Carry(); } return; }
            if (Broken) { End(); return; }
            foreach (var f in Band) f.Wait = 99;
            U += dt; bool near = NearCam(C); double e = U; Hide();
            if (St == "step")
            {
                double u = Math.Min(1, e / .8), q = u * u * (3 - 2 * u);
                for (int k = 0; k < 3; k++)
                {
                    var f = Band[k]; var b = In(SX[k], SZ[k]); double dx = b[0] - Ax[k], dz = b[1] - Az[k]; f.X = Ax[k] + dx * q; f.Z = Az[k] + dz * q; f.Rot = u < .8 && Hyp(dx, dz) > .05 ? Math.Atan2(dx, dz) : Face(f);
                }
                Carry(); if (u >= 1) Next("spread", 1); return;
            }
            if (St == "spread")
            {
                double u = Math.Min(1, e / 1.4); for (int k = 0; k < 3; k++) { Band[k].Rot = Face(Band[k]); Band[k].RotX = k > 0 && !Reduced ? .42 * Math.Sin(Math.PI * u) : 0; }
                Spread(u); Basket.Add(Lay(.05, -.4, .3, 1)); if (near && Due(.2, dt)) Beep(180, .35, .006, "sawtooth", 120); if (u >= 1) Next("unpack", 1); return;
            }
            Spread(St == "fold" ? 1 - Math.Min(1, e / 1.2) : 1); if (St == "fold") Basket.Add(Held(0, .12, .03, .02)); else Basket.Add(Lay(.05, -.4, .3, 1));
            if (St == "unpack")
            {
                double u = e / 1.6; for (int k = 0; k < 3; k++) { Band[k].Rot = Face(Band[k]); Band[k].RotX = k == 0 && !Reduced ? .35 * Math.Sin(Math.PI * Math.Min(1, u)) : 0; }
                for (int q = 0; q < 4; q++) { double a = (u - q * .2) / .25; if (near && a >= 0 && a - dt / .4 < 0) Beep(700 + q * 120, .05, .004, "sine", 900 + q * 120); if (a > 0) Food(q, Math.Min(1, a) * (a < 1 ? 1 + .25 * Math.Sin(Math.PI * a) : 1)); }   // each swells a little as it comes
                if (u >= 1) Next("sit", 1); return;
            }
            if (St != "fold") for (int q = 0; q < 4; q++) { double a = St == "pack" ? 1 - (e / 1.5 - (3 - q) * .2) / .25 : 1; if (a > 0) Food(q, Math.Min(1, a)); }
            if (St == "sit") { double u = Math.Min(1, e / .6); foreach (var f in Band) { f.Rot = Face(f); f.RotX = 0; f.SitY = -.1 * u; } if (u >= 1) Next("feast", 26); }
            else if (St == "feast") Feast(dt, near);
            else if (St == "pack") { double u = Math.Min(1, e / 1.5); foreach (var f in Band) { f.Rot = Face(f); f.SitY = -.1 * Math.Max(0, 1 - u * 2.5); f.RotZ = 0; } if (u >= 1) Next("fold", 1); }
            else
            {
                double u = Math.Min(1, e / 1.2); for (int k = 0; k < 3; k++) { var f = Band[k]; f.Rot = Face(f); f.SitY = 0; f.RotX = k == 1 && !Reduced ? .42 * Math.Sin(Math.PI * u) : 0; }
                if (u >= 1) { End(); Cool = 200 + Rand() * 120; }
            }
        }

        void Feast(double dt, bool near)
        {
            if (!Said && near) { Said = true; Tell("blanket1", "Пикник на траве: жители расстелили покрывало"); }   // «Жители впервые устроили пикник на покрывале»
            if ((Lt -= dt) <= 0) { Lt = 3 + Rand() * 3; Lk = (int)Math.Floor(Rand() * 3); Le = 0; if (near) { double b = 440 + Lk * 60 + Rand() * 40; for (int q = 0; q < 3; q++) Beep(b - q * 35, .07, .006, "triangle", b - q * 35 - 50, q * .1); } }   // one laughs
            Le += dt;
            for (int k = 0; k < 3; k++)
            {
                var f = Band[k]; var E = Eaters[k]; f.Rot = Face(f); f.SitY = -.1; double rx = 0, rz = 0, up = -1;
                if (!E.Eats) { if ((E.T -= dt) <= 0) { E.Eats = true; E.U = 0; } }
                else
                {
                    double u = E.U += dt;
                    if (u < .45) up = u / .45;
                    else if (u < 1.65) { up = 1; double bite = (u - .45) / .4; rx = Reduced ? 0 : .07 * Math.Sin(Math.PI * (bite % 1)); if (near && Math.Floor(bite) != Math.Floor(bite - dt / .4) && bite < 3) Beep(1100 + Rand() * 200, .035, .004, "square", 800); }
                    else if (u < 2.1) up = 1 - (u - 1.65) / .45;
                    else { E.Eats = false; E.T = 1.5 + Rand() * 3; E.Bites++; Eaten++; }
                }
                if (Lk == k && Le < .6 && !Reduced) rz = .09 * Math.Sin(Le * Math.PI * 5);
                f.RotX = rx; f.RotZ = rz;
                if (up >= 0) { double s = 1 - .22 * (E.Bites % 3); Bite.Put(Held(k, 0, .15 + .15 * up, .13 - .035 * up), M4.S(s, s, s)); }
            }
            if (U >= 26) { Next("pack", 1); Bite.N = 0; foreach (var f in Band) { f.RotZ = 0; f.RotX = 0; } }
        }
    }
}
