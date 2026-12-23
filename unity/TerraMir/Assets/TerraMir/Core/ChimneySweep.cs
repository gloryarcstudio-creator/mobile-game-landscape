// The chimney sweep (step U657), the prototype's updateSweep94 (CS, csPick, csStart, csFinish): by day (eve under .2), not in rain or a storm over .3 (on
// the page in autumn and winter, which this game does not have), at the finished house nearest to the view (within 12, the camera within 40), not on
// stilts, with a free cell as high on its left. The nearest free resident within 30 puts on black clothes and a top hat, a coil of rope on the shoulder.
// go → climb 3.5 s (a ladder grows against the eave behind the chimney, up it and along the slope) → roof 7.5 s (a brush ball on a rope is let down the
// chimney and pulled up every 1.5 s, soot puffs out and drifts with the wind) → down 3.4 s → away (the ladder is taken) → off. The first cleaning goes in
// the chronicle, with a message: meeting a sweep brings luck. Looks only.
using System;

namespace TerraMir.Core
{
    public sealed class ChimneySweep : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "climb", "roof", "down", "away" };
        const int PUFFS = 30, BLACK = 0x2b2b31;        // CS_SN
        protected override string Hook => "csw";
        public Func<string, double[]> Flue;            // CHIMNEY[key]: the chimney's top from the house's origin (Core/Chimneys)
        public Func<Building, bool> Plain;             // a house that looks as hkDim measures it (null: any)
        public sealed class Puff { public double A = 9, L = 1, X, Y, Z; }
        public readonly Puff[] Soot = new Puff[PUFFS];
        public Building B; public double Ladder; public int Round = -1;   // the house; how far the ladder is up; the time the ball went down last
        double[] m, top; FrontScene.Dim d; int next, colour; double gx, gy, gz;
        public readonly Part Hat, Steps, Ball, Rope, Dust;

        public ChimneySweep(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 94) : base(land, lands, sites, folk, seed)
        {
            Cool = 50; for (int k = 0; k < PUFFS; k++) Soot[k] = new Puff();
            Hat = NewPart("rs_cs_hat", 1, false); Steps = NewPart("rs_cs_ladder", 1, true); Ball = NewPart("rs_cs_brush", 1, false); Rope = NewPart("rs_cs_rope", 1, false); Dust = NewPart("rs_cs_soot", PUFFS, false, 0x2e2c2c, .72);
        }

        bool Ok() => EveNow < .2 && Wet < .3;
        bool NoHouse => B == null || !sites.List.Contains(B) || !B.Done;

        public bool Start(bool any)
        {
            if (St != "off") return false;
            Building b = null; double bd = 1e9;        // csPick
            foreach (var h in sites.List)
            {
                if (h.T != "house" || Construction.Stilt(h) || !h.Done || h.Ruin || !land.Inb(h.I - 1, h.J) || Plain != null && !Plain(h) || Flue == null || Flue(Evening.Key(h)) == null) continue;
                int c = land.Idx(h.I, h.J), l = land.Idx(h.I - 1, h.J); if (lands.Hidden(c) || land.Bld[l] != 0 || land.Heights[l] != land.Heights[c] || !any && !NearCam(c)) continue;
                double q = Hyp(h.I + .5 - CamX(), h.J + .5 - CamZ()); if (q < bd) { bd = q; b = h; }
            }
            if (b == null) return false;
            var f = Nearest(b.I + .5, b.J + .5, 30); if (f == null) return false;
            int side = land.Idx(b.I - 1, b.J); var way = WayTo(f, side); if (way == null) return false;
            B = b; m = Evening.Origin(land, b.I, b.J); top = Flue(Evening.Key(b)); d = new FrontScene.Dim(b.Style, b.Lvl); X = b.I + 1; Z = b.J + 1; Ladder = 0; Round = -1; colour = f.Col; f.Col = BLACK; Call(f, way, side); return true;
        }

        void Finish(bool ok)                           // csFinish
        {
            if (F != null) F.Col = colour;
            Free(.6, 1); if (ok) Tell("sweep1", "Трубочист прочистил трубу — к удаче!");   // «Трубочист прочистил трубу на крыше дома — говорят, к удаче»
            F = null; Arr = false; St = Ladder > 0 ? "away" : "off"; U = 0;
        }

        void Put(double x, double z, double y) { F.X = x; F.Z = z; F.SitY = m[1] + y - land.StandY(x, z); }

        public override void Update(double dt, double t)
        {
            if (St == "off" && Ok() && (Cool -= dt) <= 0) Cool = Start(false) ? 150 + Rand() * 90 : 10;
            if (F != null) Folk.Drawn(F, out gx, out gy, out gz);
            Ball.N = Rope.N = 0;
            if (St == "go" && Arr) { St = "climb"; U = 0; Sx = F.X; Sz = F.Z; }
            if (St == "go") { if (NoHouse || Lost(dt)) Finish(false); }
            else if (F != null) { if (Gone || NoHouse || F.State != "idle") Finish(false); else Work(dt); }

            // the ladder leans on the eave while the sweep works, then is taken away
            if (St == "away" || St == "off") { Ladder = Math.Max(0, Ladder - dt * 2); if (Ladder <= 0 && St == "away") St = "off"; }
            Steps.N = 0;
            if (Ladder > 0 && St != "go" && !NoHouse)
            {
                double h = d.Base + .06, a = Math.Atan2(.3, h), len = Hyp(.3, h);
                Steps.Add(M4.Mul(M4.T(m[0] - d.Hx - .02 - .3, m[1], m[2] + top[2] + .24), M4.RZ(-a), M4.S(1, len * Ladder, 1)));
            }
            Hat.N = 0; if (F != null) Hat.Add(M4.Yxz(gx, gy, gz, F.RotX, F.Rot, F.RotZ));

            // the soot rises, spreads and drifts with the wind
            Dust.N = 0; if (!Array.Exists(Soot, p => p.A < p.L)) return;
            foreach (var p in Soot)
            {
                double size = 0;
                if (p.A < p.L)
                {
                    p.A += dt; p.Y += dt * .3; p.X += dt * (.02 + Math.Sin(WindA()) * Wind * .2); p.Z += dt * Math.Cos(WindA()) * Wind * .2;
                    double u = p.A / p.L; size = (.5 + u * 1.4) * Math.Min(1, (1 - u) * 2.2);
                }
                Dust.Add(M4.Xyz(p.X, p.Y, p.Z, 0, 0, 0, Math.Max(size, .0001)));
            }
        }

        void Work(double dt)
        {
            var f = F; f.Wait = 99; U += dt; Ladder = Math.Min(1, Ladder + dt * 2.5);
            double e = U, z = m[2] + top[2] + .24, eave = m[0] - d.Hx - .02, foot = eave - .3, by = m[0] + top[0] + .2, cx = m[0] + top[0];   // the ladder's head and foot, beside the chimney, its middle
            double Roof(double x) => d.RoofY(x - m[0], z - m[2]);
            if (e < .5) { double k = e / .5; Put(Sx + (foot - .13 - Sx) * k, Sz + (z - Sz) * k, 0); f.Rot = Math.PI / 2; }
            else if (e < 2.5) { double k = (e - .5) / 2; Put(foot + (eave - foot) * k - .13, z, k * (d.Base - .06) + (Reduced ? 0 : Math.Abs(Math.Sin(k * Math.PI * 6)) * .03)); f.Rot = Math.PI / 2; f.RotX = .14; }
            else if (e < 3.5) { double x = eave + .06 + (by - eave - .06) * (e - 2.5); Put(x, z, Roof(x)); f.Rot = Math.PI / 2; f.RotX = .1; }
            else if (e < 11)
            {
                St = "roof"; Put(by, z, Roof(by)); f.Rot = Math.Atan2(-.2, -.24); double q = Reduced ? .5 : (e - 3.5) / 1.5 % 1; f.RotX = .08 + (q < .5 ? q : 1 - q) * .16;
                double y = top[1] + (q < .55 ? .34 - .5 * (q / .55) : -.16 + .5 * ((q - .55) / .45));   // the ball drops into the chimney, then is pulled up again
                int round = (int)Math.Floor((e - 3.5) / 1.5);
                if (q > .45 && q < .7 && Round != round)
                {
                    Round = round;
                    for (int n = 0; n < 4; n++)
                    {
                        var p = Soot[next = (next + 1) % PUFFS]; p.A = 0; p.L = 1.6 + Rand() * 1.1; p.X = cx + (Rand() - .5) * .08; p.Y = m[1] + top[1]; p.Z = m[2] + top[2] + (Rand() - .5) * .08;
                    }
                    if (NearCam(land.Idx(B.I, B.J))) Beep(170, .32, .008, "sawtooth", 120);
                }
                double[] ball = { cx, m[1] + y, m[2] + top[2] }, hand = At(M4.Yxz(gx, gy, gz, f.RotX, f.Rot, f.RotZ), .09, .36, .1);
                Ball.Add(M4.T(ball[0], ball[1], ball[2])); Rope.Add(M4.Stick(ball, hand));
            }
            else if (e < 12) { St = "down"; double x = by + (eave + .06 - by) * (e - 11); Put(x, z, Roof(x)); f.Rot = -Math.PI / 2; f.RotX = .04; }
            else if (e < 14) { double k = 1 - (e - 12) / 2; Put(foot + (eave - foot) * k - .13, z, k * (d.Base - .06)); f.Rot = Math.PI / 2; f.RotX = .14; }
            else if (e < 14.4) { Put(foot - .13 - (e - 14), z, 0); f.Rot = -Math.PI / 2; f.RotX = 0; }
            else Finish(true);
        }
    }
}
