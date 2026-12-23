// A shepherd's horn (step U596), the prototype's updateShep119 (SHP, shpStart, shpCall): in the morning, 8..18 s after dawn, and by day (eve under
// .2), not in rain or a storm over .3, the camera within 40. The herd: the sheep within 5 of the middle of a home's sheep, two at least, within 16
// of the view, the bigger the better. The nearest free resident within 30 walks to an open cell of their meadow 1..3 from the middle: go → play:
// it faces the herd and plays the tune twice, the bell of the horn swinging with each note; every 2 s the sheep that are over 1.05 away set off
// to a place .5..0.9 from it, over their own meadow only; 1.6 s after the last note it goes → off. The first time near the view goes in the
// chronicle, with a message. The tune itself is not ported. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class ShepherdHorn : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "play" };
        protected override string Hook => "shep";
        // SHP_TUNE: how long each note lasts, minus: a rest
        static readonly double[] TUNE = { .35, .18, .18, .35, .35, .7, -.5, .25, .25, .5, .25, .25, .9, -.9, .3, .2, .2, .3, .3, 1 };
        static readonly int[] PITCH = { 880, 988, 880, 740, 659, 587, 0, 740, 880, 988, 880, 740, 880, 0, 1175, 988, 880, 740, 880, 587 };
        static readonly int[][] ROUND = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 }, new[] { 1, 1 }, new[] { 1, -1 }, new[] { -1, 1 }, new[] { -1, -1 } };
        public double Dawn = -1, WasEve, Gt, Nt, Bob, Face, Ends; public int Notes, Ni, Rep;   // to the dawn's try (−1: none); the evening last frame; to the next call and note; the horn's swing; the way to the herd; when it is over; notes played, the one that comes, the tunes played
        Building home; readonly List<Sheep> herd = new List<Sheep>(); readonly Flock flock; bool told;
        public readonly Part Horn;
        sealed class Fold { public Building B; public double X, Z, K; public List<Sheep> Near; }

        public ShepherdHorn(LandShape land, Lands lands, Construction sites, Folk folk, Flock flock, int seed = 119) : base(land, lands, sites, folk, seed) { this.flock = flock; Cool = 90; Horn = NewPart("rs_shp_horn", 1, false); }

        static bool Out(Sheep h) => h.B != null && h.Ok;
        List<Sheep> Herd() => herd.FindAll(Out);       // shpHerd
        static double Mean(List<Sheep> L, Func<Sheep, double> f) { double s = 0; foreach (var h in L) s += f(h); return s / L.Count; }

        public bool Start(bool any)
        {
            if (St != "off" || !any && CamDist() > 40) return false;
            var folds = new List<Fold>();
            foreach (var h in flock.List)
            {
                if (!Out(h) || !h.B.Done || folds.Exists(o => o.B == h.B)) continue;
                var own = flock.List.FindAll(q => q.B == h.B && q.Ok); double cx = Mean(own, q => q.X), cz = Mean(own, q => q.Z);
                var near = flock.List.FindAll(q => Out(q) && Hyp(q.X - cx, q.Z - cz) < 5); double d = Hyp(cx - CamX(), cz - CamZ());
                folds.Add(new Fold { B = h.B, X = cx, Z = cz, Near = near, K = near.Count >= 2 && (any || d < 16) ? d - 2 * near.Count : double.NaN });
            }
            folds.RemoveAll(o => double.IsNaN(o.K)); Sort(folds, (a, b) => a.K - b.K);
            for (int n = 0; n < folds.Count && n < 3; n++)
            {
                var o = folds[n]; int ci = (int)Math.Floor(o.X), cj = (int)Math.Floor(o.Z); var L = new List<double[]>();   // score, cell
                for (int j = cj - 3; j <= cj + 3; j++)
                    for (int i = ci - 3; i <= ci + 3; i++)
                    {
                        if (!land.Inb(i, j)) continue;
                        int c = land.Idx(i, j), open = 0; double d = Hyp(i + .5 - o.X, j + .5 - o.Z); if (d < 1 || d > 3 || land.Obj[c] != 0 || !flock.Land(c, o.B) || Held(c)) continue;
                        foreach (var q in ROUND) if (land.Inb(i + q[0], j + q[1])) { int e = land.Idx(i + q[0], j + q[1]); if (flock.Land(e, o.B) && land.Obj[e] == 0) open++; }
                        L.Add(new[] { d - .3 * open - .05 * Hyp(i + .5 - CamPX(), j + .5 - CamPZ()), c });
                    }
                Sort(L, (a, b) => a[0] - b[0]);
                for (int s = 0; s < L.Count && s < 4; s++)
                {
                    int c = (int)L[s][1]; var f = Nearest(c % land.W + .5, c / land.W + .5, 30); if (f == null) return false;
                    var way = WayTo(f, c); if (way == null) continue;
                    home = o.B; herd.Clear(); herd.AddRange(o.Near); Notes = 0; Gt = 0; Call(f, way, c); return true;
                }
            }
            return false;
        }

        void End() { Free(.6, 1); F = null; home = null; herd.Clear(); St = "off"; Hide(); }   // shpFinish

        // shpCall: the sheep that are far set off to the player
        void Come()
        {
            foreach (var h in Herd())
            {
                if (Hyp(h.X - F.X, h.Z - F.Z) < 1.05 && Hyp(h.Tx - F.X, h.Tz - F.Z) < 1.05) continue;
                for (int n = 0; n < 6; n++)
                {
                    double a = Math.Atan2(h.X - F.X, h.Z - F.Z) + (Rand() - .5) * (.8 + n * .4), r = .5 + Rand() * .4, x = F.X + Math.Sin(a) * r, z = F.Z + Math.Cos(a) * r; bool ok = true;
                    for (double q = .25; q <= 1 && ok; q += .25) ok = flock.Land(CellAt(h.X + (x - h.X) * q, h.Z + (z - h.Z) * q), h.B);
                    if (!ok) continue;
                    h.Tx = x; h.Tz = z; h.Wait = 5 + Rand() * 4; break;
                }
            }
        }

        public override void Update(double dt, double t)
        {
            double eve = EveNow; if (WasEve > .35 && eve <= .35 && eve < WasEve) Dawn = 8 + Rand() * 10;
            WasEve = eve;
            if (St == "off")
            {
                Hide(); bool ok = eve < .35 && !(Wet > .3);
                if (Dawn >= 0) { Dawn -= dt; if (Dawn < 0) { Dawn = -1; if (ok && Start(false)) Cool = 150 + Rand() * 90; } return; }
                if (ok && eve < .2 && (Cool -= dt) <= 0) Cool = Start(false) ? 150 + Rand() * 90 : 20;
                return;
            }
            var f = F; if (St == "go") W += dt;
            if (Gone || W > 60 || St == "go" && !Arr && f.Next != Hook || St == "play" && f.State != "idle" || home == null || !home.Done || Herd().Count == 0) { End(); return; }
            if (St == "go")
            {
                Hide(); if (!Arr) return;
                Arr = false; St = "play"; U = 0; Ni = 0; Nt = .9; Rep = 0; Gt = .4; Ends = 0; var L = Herd(); Face = Math.Atan2(Mean(L, h => h.X) - f.X, Mean(L, h => h.Z) - f.Z);
            }
            U += dt; Hide(); f.Rot += Wrap(Face - f.Rot) * Math.Min(1, dt * 5);
            if (Rep < 2)
            {
                f.RotX = -.07; if ((Gt -= dt) <= 0) { Gt = 2; Come(); }
                if ((Nt -= dt) <= 0)
                {
                    double q = TUNE[Ni]; if (q > 0) { Notes++; Bob = 1; if (NearCam(C)) { Beep(PITCH[Ni], q * .95, .012, "triangle"); Beep(PITCH[Ni] * 2, q * .9, .0025, "sawtooth"); } }
                    Nt += Math.Abs(q); if (++Ni >= TUNE.Length) { Ni = 0; Nt += 1.2; if (++Rep >= 2) Ends = U + 1.6; }
                }
                Bob = Math.Max(0, Bob - dt * 5);
                Folk.Drawn(f, out double x, out double y, out double z); var p = At(M4.Yxz(x, y, z, -.07, f.Rot, 0), 0, .355, .07); Horn.Add(M4.Yxz(p[0], p[1], p[2], -.42 - .07 * Bob, f.Rot, 0));
                if (!told && Notes >= 6 && NearCam(C)) { told = true; Tell("shep1", "Пастух играет на рожке, овцы идут к нему"); }   // «Утром пастух впервые сзывал овец рожком»
            }
            else { f.RotX = 0; if (U > Ends) { End(); return; } }
            if (U > 45) End();
        }
    }
}
