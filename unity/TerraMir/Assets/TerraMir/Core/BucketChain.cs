// A bucket chain from the water (step U568), the prototype's updateVdr319 (VDR, vdrStart, vdrPos, vdrHand): four residents, by day (eve under
// .6), not in rain or a storm over .15, the camera within 44. The site: a cell within 8 of the view (11 when forced) and on screen with water
// beside it, W the middle of that edge; the chain runs inland along u from W, .38 apart and .06 to either side in turn, the barrel at its
// end; all from .2 to 2 along it, .25 to either side, is free and of one height. Scored by distance (×.6), by how far the line runs away from
// the view (×4), +8 a building, +3 a tree toward the camera. States: go → set 1.2 s → chain 13.1 s (six buckets, one every 1.7 s: dipped
// .8 s, handed on three times in .8 s, poured in 1.1 s, gone in .3 s; the barrel fills by a sixth) → cheer 1.8 s (they hop) → fade 1 s
// (they are free, the barrel shrinks) → off. After two seconds of the chain near the view it goes in the chronicle, with a message. No sounds.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class BucketChain : CompanyScene
    {
        public static readonly string[] STATES = { "off", "go", "set", "chain", "cheer", "fade" };
        const int BUCKETS = 6;
        protected override string Hook => "vdr319";
        public double Wx, Wz, Ux = 1, Uz, Vx, Vz = 1, Fill;   // the edge of the water, the way inland, the way across; how full the barrel is
        public int Cs = 1;                             // which side of the line the camera is on
        public readonly Part Barrel, Level, Bucket, Full, Stream;

        public BucketChain(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 319) : base(land, lands, sites, folk, seed)
        {
            Cool = 180; Barrel = NewPart("rs_vdr_barrel", 1, true); Level = NewPart("rs_vdr_level", 1, false); Bucket = NewPart("rs_vdr_bucket", BUCKETS, true); Full = NewPart("rs_vdr_fill", BUCKETS, false);
            Stream = NewPart("rs_vdr_stream", 2, false, 0x5aa2e2, .85);
        }

        public override bool Ok() => EveNow < .6 && base.Ok();
        protected override double Again => 25;

        sealed class Place { public int C, Cs; public double K, Wx, Wz, Ux, Uz, Vx, Vz; }

        // vdrPos: the k-th place of the chain
        double[] Spot(double k) { double d = .25 + .38 * k, side = (k % 2 != 0 ? .06 : -.06) * Cs; return new[] { Wx + Ux * d + Vx * side, Wz + Uz * d + Vz * side }; }
        // vdrHand: a point before the k-th resident on the camera's side, `along` farther down the line
        double[] Hand(int k, double along)
        {
            var p = Spot(k); double x = p[0] + Vx * Cs * .1 + Ux * along, z = p[1] + Vz * Cs * .1 + Uz * along;
            return new[] { x + TerraMath.Wdx(x, z), land.StandY(x, z) + .21, z + TerraMath.Wdz(x, z) };
        }
        double[] Over(double k, double h) { var p = Spot(k); var q = Ground(p); q[1] += h; return q; }

        public override bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            double tx = CamX(), tz = CamZ(), px = CamPX(), pz = CamPZ(), vx = tx - px, vz = tz - pz, vl = Hyp(vx, vz); if (vl == 0) vl = 1; int ci = (int)Math.Floor(tx), cj = (int)Math.Floor(tz), R = any ? 11 : 8; var L = new List<Place>();
            var halls = sites.List.FindAll(b => (b.T == "hall" || b.T == "nhall") && b.Done);
            for (int j = cj - R; j <= cj + R; j++)
                for (int i = ci - R; i <= ci + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j), h = land.Heights[c]; double cx = i + .5, cz = j + .5; if (h < 2 || !Yard(c, h) || Hyp(cx - tx, cz - tz) > R) continue;
                    if (halls.Exists(b => { int g = Construction.Big(b.T) ? 2 : 1; return Hyp(cx - b.I - g, cz - b.J - g) < 3.2; }) || SceneNear != null && SceneNear(cx, cz, 3)) continue;
                    if (!any && !OnView(cx, land.StandY(cx, cz) + .2, cz, .8, .8)) continue;
                    foreach (var d in DIRS)
                    {
                        if (!land.Inb(i + d[0], j + d[1])) continue;
                        int wc = land.Idx(i + d[0], j + d[1]); if (!sites.WaterAt(wc) || lands.Hidden(wc)) continue;
                        var P = new Place { C = c, Wx = cx + d[0] * .5, Wz = cz + d[1] * .5, Ux = -d[0], Uz = -d[1], Vx = d[1], Vz = -d[0] }; bool ok = true;
                        for (double a = .2; a <= 2.01 && ok; a += .3) for (double b = -.25; b <= .25; b += .25) if (!Yard(CellAt(P.Wx + P.Ux * a + P.Vx * b, P.Wz + P.Uz * a + P.Vz * b), h)) { ok = false; break; }
                        if (!ok) continue;
                        double k = Hyp(cx - tx, cz - tz) * .6 + Math.Abs((P.Ux * vx + P.Uz * vz) / vl) * 4, mx = P.Wx + P.Ux, mz = P.Wz + P.Uz, l = Hyp(px - mx, pz - mz); if (l == 0) l = 1; double ux = (px - mx) / l, uz = (pz - mz) / l;
                        for (int st = 1; st <= 3; st++) { int q = CellAt(mx + ux * st, mz + uz * st); if (land.Bld[q] != 0) k += 8; else if (land.Obj[q] == Flora.T_TREE) k += 3; }
                        P.K = k; P.Cs = P.Vx * ux + P.Vz * uz >= 0 ? 1 : -1; L.Add(P);
                    }
                }
            Sort(L, (a, b) => a.K - b.K);
            for (int s = 0; s < Math.Min(4, L.Count); s++)
            {
                var P = L[s]; Wx = P.Wx; Wz = P.Wz; Ux = P.Ux; Uz = P.Uz; Vx = P.Vx; Vz = P.Vz; Cs = P.Cs; var mid = Spot(1);
                if (!Gather(mid[0], mid[1], new[] { Spot(0), mid, Spot(2), Spot(3) }, 4, 9)) continue;
                C = P.C; X = mid[0]; Z = mid[1]; Gy = land.StandY(X, Z); Fill = 0; return true;
            }
            return false;
        }
        protected override void End() { Dismiss(.5, .8); St = "off"; Cool = 360 + Rand() * 160; Hide(); }

        public override void Update(double dt, double t)
        {
            if (Meeting(dt, "set", 1.2)) return;
            if (Broken) { End(); return; }
            foreach (var f in Band) f.Wait = 99;
            U += dt; string st = St; double u = U, e = Math.Min(1, u / Dur), m = Reduced ? .4 : 1, yu = Math.Atan2(Ux, Uz), g = st == "set" ? SStep(.2, 1, e) : st == "fade" ? 1 - e : 1; Hide();
            if (st == "fade" && e >= 1) { End(); return; }
            bool near = NearCam(C) && CamDist() < 38; if (st == "cheer" && near && u - dt <= 0) { Beep(523, .14, .012, "triangle", 660); Beep(659, .16, .012, "triangle", 830, .14); Beep(784, .22, .01, "triangle", 1050, .3); }
            double[] turn = new double[4], lean = { .08, .08, .08, .08 };   // −1 toward the water … +1 toward the barrel
            if (st == "chain")
            {
                int poured = 0;
                for (int i = 0; i < BUCKETS; i++)
                {
                    double q = u - i * 1.7, full = 1, tilt = 0, size = 1; if (q < 0) break;
                    if (near && Due(i * 1.7 + .35, dt)) Hiss(900, 500, .3, .03, 1.2);        // into the water,
                    if (near && Due(i * 1.7 + 3.67, dt)) Hiss(1400, 700, .7, .03, .8);       // into the barrel
                    double[] at;
                    if (q < .8)
                    {
                        double k = Math.Sin(Math.PI * q / .8); full = q > .4 ? 1 : 0; turn[0] = -1.6; lean[0] = .55 * k;
                        at = Lerp(Hand(0, -.1), new[] { Wx - Ux * .08 + TerraMath.Wdx(Wx, Wz), WaterY() + .01, Wz - Uz * .08 + TerraMath.Wdz(Wx, Wz) }, k);
                    }
                    else
                    {
                        q -= .8; int k = 0; while (k < 3 && q >= .8) { q -= .8; k++; }
                        if (k < 3 && q < .25) { at = Hand(k, 0); turn[k] = -.8 + 1.6 * q / .25; }
                        else if (k < 3) { double s = (q - .25) / .55; at = Lerp(Hand(k, 0), Hand(k + 1, 0), s); at[1] += Math.Sin(Math.PI * s) * .08; turn[k] = .8; turn[k + 1] = -.8; }
                        else if (q < 1.1)
                        {
                            double s = Math.Max(0, q - .2) / .9; at = Lerp(Hand(3, 0), Over(3.85, .29), SStep(0, .35, s)); tilt = 1.9 * SStep(.2, .6, s); full = 1 - SStep(.35, .8, s); turn[3] = q < .2 ? -.8 + 4 * q : 1.2; lean[3] = .25 * SStep(0, .3, s);
                            if (s > .3 && s < .85) { var lip = At(M4.Mul(M4.RY(yu), M4.RX(tilt)), 0, .055, .065); for (int n = 0; n < 3; n++) lip[n] += at[n]; Stream.Add(M4.Rod(lip, Over(3.95, .03 + .17 * Fill))); }
                            if (s >= .75) poured++;
                        }
                        else { poured++; if (q >= 1.4) continue; at = Hand(3, .1); size = 1 - (q - 1.1) / .3; full = 0; tilt = 1.9 * (1 - (q - 1.1) / .3); }
                    }
                    size = Math.Max(.001, size); full = Math.Max(.001, full);
                    var M = M4.Mul(M4.T(at[0], at[1] - .045, at[2]), M4.RY(yu), M4.RX(tilt), M4.S(size, size, size)); Bucket.Add(M); Full.Add(M4.Mul(M, M4.T(0, .076, 0), M4.S(full, 1, full)));
                }
                Fill = Math.Min(1, poured / (double)BUCKETS);
                if (!Said && u > 2 && near) { Said = true; Tell("vdr1", "Жители передают вёдра по цепочке и наполняют бочку"); }   // «Жители впервые передавали вёдра по цепочке»
                if (e >= 1) { Next("cheer", 1.8); Fill = 1; }
            }
            // the residents: to their spots, facing the camera's side, turning after the buckets, bending, hopping when the barrel is full
            for (int k = 0; k < Band.Count; k++)
            {
                var f = Band[k]; if (st == "set") { var p = Spot(k); double a = SStep(0, .6, e); f.X = Ax[k] + (p[0] - Ax[k]) * a; f.Z = Az[k] + (p[1] - Az[k]) * a; }
                f.Rot += Wrap(Math.Atan2(Vx * Cs + Ux * turn[k], Vz * Cs + Uz * turn[k]) - f.Rot) * Math.Min(1, dt * (st == "set" ? 8 : 12)); f.RotX += (lean[k] * m - f.RotX) * Math.Min(1, dt * 10); f.RotZ += (0 - f.RotZ) * Math.Min(1, dt * 10);
                f.SitY = st == "cheer" && !Reduced ? Math.Abs(Math.Sin(u * 7 + k * .9)) * .1 * (1 - SStep(.75, 1, e)) : 0;
            }
            if (st == "set" && e >= 1) Next("chain", (BUCKETS - 1) * 1.7 + 4.6); else if (st == "cheer" && e >= 1) { Dismiss(.5, .8); Next("fade", 1); }
            // the barrel and the water in it
            g = Math.Max(.001, g); var B = Over(3.95, 0); Barrel.Add(M4.Xyz(B[0], B[1], B[2], 0, yu, 0, g)); if (Fill > 0) Level.Add(M4.Xyz(B[0], B[1] + (.03 + .17 * Fill) * g, B[2], 0, yu, 0, g));
        }
    }
}
