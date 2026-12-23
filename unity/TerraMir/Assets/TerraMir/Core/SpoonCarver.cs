// Carving a wooden spoon by a house (step U572), the prototype's updateCarve261 (RZB, rzbStart): in the summer by day (eve under .6), not in
// rain or a storm over .2, the camera within 44, on a cell round a house (HouseScene). The resident sits on a stool at (−.17, 0) side-on to
// the camera, the block of lime held up before it. States: go → set .8 s → carve 12 s (a stroke every .55 s, a curled shaving flies out and
// lies on the grass, up to 26; the block shrinks as the spoon grows in its place) → blow .8 s → show 1.4 s (stands up toward the camera,
// lifts the spoon, two hops) → place 1 s (the spoon on the stool) → left. The first spoon near the view goes in the chronicle, with a
// message. The sounds are not ported, their random is kept. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class SpoonCarver : HouseScene
    {
        public static readonly string[] STATES = { "off", "go", "set", "carve", "blow", "show", "place", "left" };
        static readonly double[][] PLACES = { new[] { -.17, 0 }, new[] { -.17, .15 }, new[] { .08, 0 }, new[] { .15, .08 }, new[] { .15, -.08 } };
        const int CHIPS = 26;
        protected override string Hook => "carve261";
        protected override double[][] Props => PLACES;
        protected override double Pause => 300;
        public double Ph; public int Strokes;
        public readonly Part Stool, Block, Spoon, Knife, Chip;
        sealed class Bit { public double X, Y, Z, Vx, Vy, Vz, R, S; public bool Down; }   // in the frame
        readonly List<Bit> bits = new List<Bit>();
        public int Bits => bits.Count;

        public SpoonCarver(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 261) : base(land, lands, sites, folk, seed)
        {
            Cool = 100; Stool = NewPart("rs_rzb_stool", 1, true); Block = NewPart("rs_rzb_block", 1, true); Spoon = NewPart("rs_rzb_spoon", 1, true); Knife = NewPart("rs_rzb_knife", 1, false); Chip = NewPart("rs_rzb_chip", CHIPS, false);
        }

        public override bool Ok() => EveNow < .6 && !(Wet > .2) && CamDist() < 44;   // rzbOk
        protected override void Taken(Site s) { Ph = 0; Strokes = 0; bits.Clear(); }
        protected override void End() { base.End(); bits.Clear(); }

        public override void Update(double dt, double t)
        {
            if (Waiting(dt)) return;
            bool near = NearCam(C) && CamDist() < 38 && !Reduced; var f = F; double m = Reduced ? .4 : 1, e = Math.Min(1, U / Dur), fa = Ry + Math.PI / 2, tilt = 0, sit = 0, done = 0, grow = St == "set" ? SStep(0, .7, e) : 1; double? face = null; double[] R = Pt(-.17, 0), front = Pt(-.17, .15), knife = null, spoon = null;
            if (St == "set") { Step(R, SStep(0, 1, e)); face = fa; sit = .1 * SStep(.6, 1, e); if (e >= 1) { Next("carve", 12); Ph = 0; } }
            else if (St == "carve")
            {
                Stand(R); face = fa; sit = .1; done = e; double p0 = Ph; Ph += dt / .55; double v = Ph % 1, push = v < .4 ? SStep(0, .4, v) : 1 - SStep(.4, 1, v);
                tilt = (.12 + .06 * push) * m; knife = new[] { -.005 + .012 * push, .35 - .09 * push, .022 + .014 * push, -.5 - .6 * push };
                if (Math.Floor(p0 + .6) != Math.Floor(Ph + .6) && e < .97)
                {
                    Strokes++; if (near) Beep(1500 + Rand() * 400, .07, .0035, "sawtooth", 700);
                    if (!Reduced)
                    {
                        if (bits.Count >= CHIPS) { int q = bits.FindIndex(c => c.Down); bits.RemoveAt(q < 0 ? bits.Count - 1 : q); }
                        double a = (Rand() - .5) * 1.6; var b = new Bit { X = -.02, Y = .27, Z = .02, Vx = .25 + Rand() * .25, Vz = Math.Sin(a) * .22 + .05 }; b.Vy = .35 + Rand() * .3; b.R = Rand() * 6.28; b.S = Rand() * 8 - 4; bits.Add(b);
                    }
                }
                if (e >= 1) Next("blow", .8);
            }
            else if (St == "blow") { Stand(R); face = fa; sit = .1; done = 1; tilt = .25 * Math.Sin(Math.PI * e) * m; if (near && Due(.4 * Dur, dt)) Beep(300, .25, .003, "sawtooth", 120); if (e >= 1) Next("show", 1.4); }
            else if (St == "show")
            {
                double k = SStep(0, .35, e), up = SStep(.3, .6, e); done = 1; Stand(new[] { R[0] + (front[0] - R[0]) * k, R[1] + (front[1] - R[1]) * k }); sit = .1 * (1 - k); face = e < .3 ? fa : Ry;
                spoon = new[] { -.17 + .13 * (1 - up), .29 + .2 * up - .1 * k * (1 - up), .15 * k + .03 * up, 0 }; if (e > .55) sit = -Math.Abs(Math.Sin((e - .55) / .45 * Math.PI * 2)) * .03 * m; tilt = -.05 * up * m;
                if (!Said && e > .5 && NearCam(C)) { Said = true; if (near) { Beep(880, .12, .006, "triangle"); Beep(1175, .2, .006, "triangle", 0, .12); } Tell("carve1", "Житель вырезал из липы деревянную ложку"); }   // «Житель впервые вырезал деревянную ложку»
                if (e >= 1) Next("place", 1);
            }
            else if (St == "place")
            {
                done = 1; Stand(front); face = Ry + Math.PI; tilt = .3 * Math.Sin(Math.PI * Math.Min(1, e * 1.3)) * m; double k = SStep(.2, .8, e); spoon = new[] { -.11 - .06 * k, .49 - .37 * k, .18 - .18 * k, k };
                if (e >= 1) Leave();
            }
            else if (St == "left") { done = 1; spoon = new[] { -.17, .12, 0, 1 }; }
            Bend(f, face, sit, tilt, dt);

            // the shavings fly, land before the stool and stay
            foreach (var b in bits) { if (b.Down) continue; b.Vy -= 2.4 * dt; b.X += b.Vx * dt; b.Z += b.Vz * dt; b.Y += b.Vy * dt; b.R += b.S * dt; if (b.Y <= .006) { b.Y = .006; b.Down = true; } }
            Hide(); Grown = (St == "left" ? Math.Max(0, G) : 1) * grow; if (!(Grown > .01)) return;
            Stool.Add(Set(-.17, 0, 0, 0, 0, 0, 1));
            if (spoon == null)
            {
                double block = 1 - SStep(.25, .9, done), sp = SStep(.35, .95, done);
                if (block > .02) Block.Add(Set(-.035, .29, 0, 0, 0, -.35, 1.4 * block)); if (sp > .02) Spoon.Add(Set(-.035, .29, 0, 0, Math.PI / 2, -.35, 1.4 * sp));
            }
            else { double flat = spoon[3]; Spoon.Add(Set(spoon[0], spoon[1] + .012 * flat, spoon[2], -Math.PI / 2 * flat, Math.PI / 2 * (1 - flat), 0, 1.4)); }
            if (knife != null && St == "carve") Knife.Add(Set(knife[0], knife[1], knife[2], 0, 0, knife[3], 1.3));
            foreach (var b in bits) Chip.Add(Set(b.X, b.Y, b.Z, b.Down ? Math.PI / 2 : b.R, b.R, 0, 1));
        }
    }
}
