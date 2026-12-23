// Churning butter by a house (step U571), the prototype's updateButter226 (PHT, phtStart): in the summer by day (eve under .55), not in rain or a
// storm over .2, the camera within 44, on a cell round a house (HouseScene). The churn stands at the middle, the resident at x −.17 side-on
// to the camera, a stump with a bowl at (.16, .12). States: go → set .8 s (all grows) → churn 13 s (the dasher goes slower and slower as the
// butter comes, the resident dips with it, white flecks fly) → open 1.2 s (the lid and the dasher lean against the churn) → scoop 1.8 s (a
// yellow lump into the bowl) → show 1.2 s (faces the camera, two hops) → left. The first butter near the view goes in the chronicle, with a
// message. The sounds are not ported, their random is kept. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class ButterChurn : HouseScene
    {
        public static readonly string[] STATES = { "off", "go", "set", "churn", "open", "scoop", "show", "left" };
        static readonly double[][] PLACES = { new[] { -.17, 0 }, new[] { -.3, 0 }, new[] { 0, 0.0 }, new[] { .16, .12 }, new[] { -.04, -.2 } };
        protected override string Hook => "butter226";
        protected override double[][] Props => PLACES;
        protected override double Called => 260;
        protected override double Pause => 260;
        public double Ph; public int Strokes;          // the dasher's strokes, whole and by count
        public readonly Part Churn, Lid, Dash, Stump, Butter, Fleck;
        sealed class Bit { public double X, Y, Z, Vx, Vy, Vz, T; }
        readonly List<Bit> bits = new List<Bit>();
        public int Bits => bits.Count;

        public ButterChurn(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 226) : base(land, lands, sites, folk, seed)
        {
            Cool = 80; Churn = NewPart("rs_pht_churn", 1, true); Lid = NewPart("rs_pht_lid", 1, true); Dash = NewPart("rs_pht_dash", 1, true); Stump = NewPart("rs_pht_stump", 1, true); Butter = NewPart("rs_pht_butter", 1, true);
            Fleck = NewPart("rs_pht_fleck", 16, false, 0xfaf6ea);
        }

        public override bool Ok() => EveNow < .55 && !(Wet > .2) && CamDist() < 44;   // phtOk
        protected override void Taken(Site s) { Ph = 0; Strokes = 0; bits.Clear(); }
        protected override void End() { base.End(); bits.Clear(); }

        public override void Update(double dt, double t)
        {
            if (Waiting(dt)) return;
            var f = F; double m = Reduced ? .4 : 1, e = Math.Min(1, U / Dur), fa = Ry + Math.PI / 2, tilt = 0, sit = 0, dy = 0, lid = -1, lump = -1, grow = St == "set" ? SStep(0, .7, e) : 1; double? face = null; var R = Pt(-.17, 0);
            if (St == "set") { Step(R, SStep(0, 1, e)); face = fa; if (e >= 1) { Next("churn", 13); Ph = 0; } }
            else if (St == "churn")
            {
                Stand(R); face = fa; double p0 = Ph; Ph += dt / (.55 + .3 * SStep(.3, 1, e)); double down = 1 - (.5 + .5 * Math.Cos(Ph * Math.PI * 2)); dy = -.075 * down; sit = .022 * down; tilt = .15 * down * m;
                if (Math.Floor(p0 + .5) != Math.Floor(Ph + .5))
                {
                    Strokes++; if (NearCam(C) && CamDist() < 38 && !Reduced) { Beep(140 + Rand() * 25, .06, .012, "triangle", 95); Beep(520 + Rand() * 90, .05, .003, "sine", 260, .03); }
                    if (!Reduced && bits.Count < 14)
                        for (int q = 0; q < 2; q++) { double a = Rand() * 6.28, sp = .05 + Rand() * .08; bits.Add(new Bit { X = X + Math.Cos(a) * .012, Y = Gy + .248, Z = Z + Math.Sin(a) * .012, Vx = Math.Cos(a) * sp, Vz = Math.Sin(a) * sp, Vy = .35 + Rand() * .25 }); }
                }
                if (e >= 1) Next("open", 1.2);
            }
            else if (St == "open") { Stand(R); face = fa; tilt = .12 * Math.Sin(Math.PI * e) * m; lid = e; if (e >= 1) Next("scoop", 1.8); }
            else if (St == "scoop")
            {
                Stand(R); lid = 1; lump = e; double b = Math.Atan2(.33 * Math.Cos(Ry) + .12 * Math.Sin(Ry), -.33 * Math.Sin(Ry) + .12 * Math.Cos(Ry)); face = e < .55 ? fa : fa + (b - fa) * SStep(.55, .8, e);
                tilt = (e < .55 ? .32 * SStep(0, .3, e) : .32 * (1 - SStep(.55, 1, e)) + .1 * Math.Sin(Math.PI * SStep(.6, 1, e))) * m; if (NearCam(C) && CamDist() < 38 && !Reduced && Due(.9 * Dur, dt)) Beep(300, .06, .006, "sine", 180); if (e >= 1) Next("show", 1.2);
            }
            else if (St == "show")
            {
                Stand(R); lid = 1; lump = 1; face = Ry; sit = -Math.Abs(Math.Sin(e * Math.PI * 2)) * .035 * m; tilt = -.06 * m;
                if (e >= 1) { Leave(); if (!Said && NearCam(C)) { Said = true; Tell("butter1", "Житель сбил в маслобойке масло"); } }   // «Житель впервые сбил масло в маслобойке»
            }
            else if (St == "left") { lid = 1; lump = 1; }
            Bend(f, face, sit, tilt, dt);

            Hide(); Grown = (St == "left" ? Math.Max(0, G) : 1) * grow;
            if (Grown > .01)
            {
                Churn.Add(Set(0, 0, 0, 0, 0, 0, 1)); Stump.Add(Set(.16, 0, .12, 0, 0, 0, 1));
                if (lid < 0) { Lid.Add(Set(0, .245, 0, 0, 0, 0, 1)); Dash.Add(Set(0, .245 + dy, 0, 0, 0, 0, 1)); }
                else
                {
                    double k = SStep(.45, 1, lid), ly = .245 + .16 * SStep(0, .45, lid), th = .5 * k; var M = Set(.03 * k, ly + (.1 * Math.Cos(th) - ly) * k, (-.2 + .1 * Math.Sin(th)) * k, th, 0, 0, 1); Lid.Add(M); Dash.Add(M);
                }
                if (lump > .3) { double a = SStep(.3, .6, lump), b = SStep(.6, .9, lump); Butter.Add(Set(.16 * b, (.2 + .13 * a) * (1 - b) + .19 * b + Math.Sin(Math.PI * b) * .06, .12 * b, 0, 0, 0, .85 + .15 * SStep(.3, .9, lump))); }
            }
            for (int q = bits.Count - 1; q >= 0; q--)
            {
                var d = bits[q]; d.T += dt; d.Vy -= 2.6 * dt; d.X += d.Vx * dt; d.Z += d.Vz * dt; d.Y += d.Vy * dt; if (d.T > .7 || d.Y < Gy + .005) { bits.RemoveAt(q); continue; }
                Fleck.Add(M4.T(d.X + TerraMath.Wdx(d.X, d.Z), d.Y, d.Z + TerraMath.Wdz(d.X, d.Z)));
            }
        }
    }
}
