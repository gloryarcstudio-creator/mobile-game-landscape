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
        protected override string Hook => "csw"; protected override double Eyes => 1.5;   // on the roof
        public Func<string, double[]> Flue;            // CHIMNEY[key]: the chimney's top from the house's origin (Core/Chimneys)
        public Func<Building, bool> Plain;             // a house that looks as hkDim measures it (null: any)
        public Func<Building, OwnHouse> Own;           // step U680: the way over the roof is found on the house's own model, from the side it can be reached from; null: the page's houses, whose roofs FrontScene.Dim knows
        OwnHouse own; int side = -1; double eaves, rise, path, stop;   // which side the ladder is on; the roof's edge, its height, the way's z and its end at the chimney, from the origin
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
                if (h.T != "house" || Construction.Stilt(h) || !h.Done || h.Ruin || !land.Inb(h.I - 1, h.J) || Own == null && (Plain != null && !Plain(h) || Flue == null || Flue(Evening.Key(h)) == null)) continue;
                if (Own != null) { double w = Hyp(h.I + .5 - CamX(), h.J + .5 - CamZ()); if (w < bd && !lands.Hidden(land.Idx(h.I, h.J)) && (any || NearCam(land.Idx(h.I, h.J))) && Way(h) != 0) { bd = w; b = h; } continue; }
                int c = land.Idx(h.I, h.J), l = land.Idx(h.I - 1, h.J); if (lands.Hidden(c) || land.Bld[l] != 0 || land.Heights[l] != land.Heights[c] || !any && !NearCam(c)) continue;
                double q = Hyp(h.I + .5 - CamX(), h.J + .5 - CamZ()); if (q < bd) { bd = q; b = h; }
            }
            if (b == null) return false;
            var f = Nearest(b.I + .5, b.J + .5, 30); if (f == null) return false;
            d = new FrontScene.Dim(b.Style, b.Lvl); own = null; side = -1;
            if (Own != null) { side = Way(b); own = Own(b); top = own.Flue; } else { top = Flue(Evening.Key(b)); eaves = -d.Hx - .02; rise = d.Base; path = top[2] + .24; stop = top[0] + .2; }
            int by = land.Idx(side < 0 ? b.I - 1 : b.I + 2, b.J); var way = WayTo(f, by); if (way == null) return false;
            B = b; m = Evening.Origin(land, b.I, b.J); X = b.I + 1; Z = b.J + 1; Ladder = 0; Round = -1; colour = f.Col; f.Col = BLACK; Call(f, way, by); return true;
        }

        // the side of the house, −1 or 1, on which the cell beside it is free and level and an even way leads over the roof from its edge to the chimney; 0: none
        int Way(Building h)
        {
            var w = Own(h); var q = w?.Flue; if (q == null) return 0; int c = land.Idx(h.I, h.J);
            foreach (int s in new[] { -1, 1 })
            {
                int i = s < 0 ? h.I - 1 : h.I + 2; if (!land.Inb(i, h.J)) continue; int l = land.Idx(i, h.J); if (land.Bld[l] != 0 || land.Heights[l] != land.Heights[c]) continue;
                foreach (double off in new[] { .24, -.24 })
                {
                    double z = q[2] + off, end = q[0] + s * .05, edge = double.NaN, was = 0; bool even = true;
                    for (double x = s * 1.05; even && (x - end) * s > 0; x -= s * .05)
                    {
                        double y = w.Height(x, z); if (double.IsNaN(edge)) { if (y > .5) { edge = x; was = y; rise = y; } continue; }
                        even = Math.Abs(y - was) < .14; was = y;
                    }
                    if (double.IsNaN(edge) || !even || q[1] - was > .5) continue;   // or over a lower roof than the chimney's
                    eaves = edge + s * .02; path = z; stop = end; return s;
                }
            }
            return 0;
        }

        void Finish(bool ok)                           // csFinish
        {
            if (F != null) F.Col = colour;
            Free(.6, 1); if (ok) Tell("sweep1", "Трубочист прочистил трубу — к удаче!");   // «Трубочист прочистил трубу на крыше дома — говорят, к удаче»
            F = null; Arr = false; St = Ladder > 0 ? "away" : "off"; U = 0;
        }

        void Put(double x, double z, double y)
        {
            if (own != null) { var g = FrontScene.Solve(x, z); x = g[0]; z = g[1]; }   // the page leaves out the bend of the ground
            F.X = x; F.Z = z; F.SitY = m[1] + y - land.StandY(x, z);
        }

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
                double h = rise + .06, a = Math.Atan2(.3, h), len = Hyp(.3, h);
                Steps.Add(M4.Mul(M4.T(m[0] + eaves + side * .3, m[1], m[2] + path), M4.RZ(side * a), M4.S(1, len * Ladder, 1)));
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
            double e = U, z = m[2] + path, eave = m[0] + eaves, foot = eave + side * .3, by = m[0] + stop, cx = m[0] + top[0], o = -side, into = o * Math.PI / 2;   // the ladder's head and foot, beside the chimney, its middle
            double Roof(double x) => own != null ? Math.Max(rise, own.Height(x - m[0], path)) : d.RoofY(x - m[0], z - m[2]);
            if (e < .5) { double k = e / .5; Put(Sx + (foot - o * .13 - Sx) * k, Sz + (z - Sz) * k, 0); f.Rot = into; }
            else if (e < 2.5) { double k = (e - .5) / 2; Put(foot + (eave - foot) * k - o * .13, z, k * (rise - .06) + (Reduced ? 0 : Math.Abs(Math.Sin(k * Math.PI * 6)) * .03)); f.Rot = into; f.RotX = .14; }
            else if (e < 3.5) { double x = eave + o * .06 + (by - eave - o * .06) * (e - 2.5); Put(x, z, Roof(x)); f.Rot = into; f.RotX = .1; }
            else if (e < 11)
            {
                St = "roof"; Put(by, z, Roof(by)); f.Rot = own != null ? Math.Atan2(cx - by, top[2] - path) : Math.Atan2(-.2, -.24); double q = Reduced ? .5 : (e - 3.5) / 1.5 % 1; f.RotX = .08 + (q < .5 ? q : 1 - q) * .16;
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
            else if (e < 12) { St = "down"; double x = by + (eave + o * .06 - by) * (e - 11); Put(x, z, Roof(x)); f.Rot = -into; f.RotX = .04; }
            else if (e < 14) { double k = 1 - (e - 12) / 2; Put(foot + (eave - foot) * k - o * .13, z, k * (rise - .06)); f.Rot = into; f.RotX = .14; }
            else if (e < 14.4) { Put(foot - o * (.13 + (e - 14)), z, 0); f.Rot = -into; f.RotX = 0; }
            else Finish(true);
        }
    }
}
