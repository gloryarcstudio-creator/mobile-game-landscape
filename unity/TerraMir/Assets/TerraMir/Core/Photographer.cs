// A photographer by a house (step U581), the prototype's updatePhoto157 (FG, fgStart, fgW): in the summer by day (eve under .5), not in rain
// or a storm over .2, the camera within 44. The place: the first cell of the ring round a finished house within 12 of the view (the nearest
// house first) with nothing tall toward the camera, where all the spots are on free ground of one height: three sitters at z −.4, −.1, .2
// facing along x, the photographer at (−1, .62) behind the camera on its tripod at (−.8, .5), or all that mirrored (Side −1). The four nearest free
// residents within 30 come. States: go → set .8 s → pose 2.6 s (he bends under the cloth) → hold .8 s (the flash, six puffs of smoke that
// drift with the wind) → cheer 1.4 s (they hop) → off. The first picture near the view goes in the chronicle, with a message. The sounds
// are not ported. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Photographer : CompanyScene
    {
        public static readonly string[] STATES = { "off", "go", "set", "pose", "hold", "cheer" };
        static readonly double[] SX = { -1, 0, 0, 0 }, SZ = { .62, -.4, -.1, .2 };
        protected override string Hook => "photo157";
        public int Side = 1; public double Lit = 9;    // the layout; since the flash
        public readonly Part Tripod, Hat, Smoke; public readonly Light Flash;
        sealed class Puff { public double X, Y, Z, Vx, Vz, S, A; }
        readonly List<Puff> puffs = new List<Puff>();
        public int Puffs => puffs.Count;

        public Photographer(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 157) : base(land, lands, sites, folk, seed)
        {
            Cool = 90; Tripod = NewPart("rs_fg_tripod", 1, true); Hat = NewPart("rs_fg_hat", 1, false); Smoke = NewPart("rs_fg_smoke", 18, false, 0xdcd8d0, .7); Flash = NewLight(0xfffbe8, false);
        }

        public override bool Ok() => EveNow < .5 && !(Wet > .2) && CamDist() < 44;   // fgOk
        protected override double Heading(double cx, double cz) => Math.Atan2(CamPZ() - CamZ(), CamX() - CamPX());

        // fgCell: free ground at height h, not a rock
        bool Ground(int c, int h) => Yard(c, h) && land.Rock[c] == 0;
        double[] Spot(double lx, double lz) => In(lx, lz * Side);

        public override bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            var u = ToCam(); double tx = CamX(), tz = CamZ(), ry = Heading(0, 0); var ways = new List<List<int>>(); var goals = new int[4];
            var houses = sites.List.FindAll(b => b.T == "house" && b.Done && !lands.Hidden(land.Idx(b.I, b.J)) && Hyp(b.I + 1 - tx, b.J + 1 - tz) < 12);
            Sort(houses, (a, b) => Hyp(a.I + 1 - tx, a.J + 1 - tz) - Hyp(b.I + 1 - tx, b.J + 1 - tz));
            foreach (var b in houses)
                for (int j = b.J - 1; j <= b.J + 2; j++)
                    for (int i = b.I - 1; i <= b.I + 2; i++)
                    {
                        if (!land.Inb(i, j)) continue;
                        int c = land.Idx(i, j), h = land.Heights[c], side = 0; if (!sites.InRing(c, b) || !Ground(c, h) || !Seen(c, u[0], u[1])) continue;
                        double cx = i + .5, cz = j + .5;
                        for (int g = 1; g >= -1 && side == 0; g -= 2)
                        {
                            bool ok = true; for (int k = 0; k < 4; k++) { var p = KnW(SX[k], SZ[k] * g, cx, cz, ry); goals[k] = CellAt(p[0], p[1]); if (!Ground(goals[k], h)) ok = false; }
                            var stand = KnW(-.8, .5 * g, cx, cz, ry); if (ok && Ground(CellAt(stand[0], stand[1]), h)) side = g;
                        }
                        if (side == 0) continue;
                        close.Clear(); foreach (var f in folk.People) if (Hyp(f.X - cx, f.Z - cz) < 30 && Comes(f, cx, cz) && folk.SceneFree(f)) close.Add(f);
                        Sort(close, (a, q) => Hyp(a.X - cx, a.Z - cz) - Hyp(q.X - cx, q.Z - cz)); if (close.Count < 4) continue;
                        ways.Clear(); for (int k = 0; k < 4; k++) { int goal = goals[k]; var way = folk.PathTo(folk.CellOf(close[k]), goal, 40); if (way == null || way.Count > 40) break; ways.Add(way); }
                        if (ways.Count < 4) continue;
                        C = c; X = cx; Z = cz; Gy = land.StandY(cx, cz); Ry = ry; Side = side; Lit = 9; Band.Clear(); Band.AddRange(close.GetRange(0, 4)); SetOff(ways); return true;
                    }
            return false;
        }
        protected override void End() { Dismiss(.6, 1); St = "off"; Hide(); }

        public override void Update(double dt, double t)
        {
            Hide(); var hat = Band.Count > 0 ? Body(Band[0], true) : null;   // as the last frame drew him
            Flash.On = false; if (Lit < 2) { Lit += dt; if (Lit < .6) { Flash.On = true; Ball = Reduced ? .15 : .06 + .3 * Math.Min(1, Lit / .12); Flash.Size = Ball * 2 / .2867; Flash.Alpha = (Reduced ? .5 : 1) * Math.Max(0, 1 - Lit / .6); } }
            Drift(dt); if (St == "off") { if (Ok() && (Cool -= dt) <= 0) Cool = Start(false) ? 200 + Rand() * 100 : 20; return; }
            if (St == "go") { bool all = !Meeting(dt, "set", .8); Drift(0); if (!all) return; }   // Meeting hides the smoke of the last picture too
            else if (Broken) { End(); return; }
            U += dt; double[] tw = Spot(-.8, .5), gc = Spot(0, -.1); double tr = Math.Atan2(gc[0] - tw[0], gc[1] - tw[1]), wx = tw[0] + TerraMath.Wdx(tw[0], tw[1]), wz = tw[1] + TerraMath.Wdz(tw[0], tw[1]);
            if (St == "set") { if (U >= .8) Next("pose", 2.6); }
            else if (St == "pose")
            {
                if (U >= 2.6)
                {
                    Next("hold", .8); Lit = 0; Flash.X = wx; Flash.Y = Gy + .68; Flash.Z = wz; double sx = Wind * .05 * Math.Sin(WindA()), sz = Wind * .05 * Math.Cos(WindA());
                    for (int k = 0; k < 6; k++) { double a = Rand() * 6.28; puffs.Add(new Puff { X = wx + Math.Cos(a) * .04, Y = Gy + .68 + Rand() * .05, Z = wz + Math.Sin(a) * .04, Vx = Math.Cos(a) * .05 + sx, Vz = Math.Sin(a) * .05 + sz, S = .05 + Rand() * .04 }); }
                    if (puffs.Count > 18) puffs.RemoveRange(0, puffs.Count - 18);
                    if (NearCam(C)) { Beep(1800, .04, .02, "square", 600); Beep(220, .3, .012, "sawtooth", 80, .03); }
                }
            }
            else if (St == "hold") { if (U >= .8) Next("cheer", 1.4); }
            else if (U >= 1.4) { if (NearCam(C)) Tell("photo1", "Фотограф снял жителей у дома"); else ChronOnce?.Invoke("photo1"); End(); Drift(0); return; }
            for (int k = 0; k < 4; k++)
            {
                var f = Band[k]; var p = Spot(SX[k], SZ[k]); double m = Math.Min(1, dt * 8); f.X += (p[0] - f.X) * m; f.Z += (p[1] - f.Z) * m;
                if (k == 0) { f.Rot = Math.Atan2(gc[0] - f.X, gc[1] - f.Z); f.RotX = !Reduced && St == "pose" ? .42 * Math.Min(1, U / .4) : 0; }
                else { var to = Spot(-3, SZ[k]); f.Rot = Math.Atan2(to[0] - f.X, to[1] - f.Z); f.SitY = St == "cheer" && !Reduced ? Math.Abs(Math.Sin(U * 7 + k)) * .09 : 0; }
            }
            Tripod.Add(M4.Mul(M4.T(wx, Gy, wz), M4.RY(tr))); Hat.Add(hat);
        }
        public double Ball;                            // the flash's radius

        // the smoke, dt later
        void Drift(double dt)
        {
            Smoke.N = 0; if (dt > 0) { foreach (var q in puffs) q.A += dt; puffs.RemoveAll(q => q.A > 4); }
            foreach (var q in puffs)
            {
                q.Y += dt * .12; q.X += q.Vx * dt; q.Z += q.Vz * dt; double s = q.S * (.4 + .6 * Math.Min(1, q.A / .8)) * (1 - Math.Max(0, q.A - 2.5) / 1.5); Smoke.Add(M4.Mul(M4.T(q.X, q.Y, q.Z), M4.S(s, s, s)));
            }
        }
    }
}
