// A rider on a bay horse (step U602), the prototype's updateRide95 (RI, riK, the trail walker trlStart, trlRoute, trlAt, trlStep): by day (eve
// under .6), with the weather at under .4, the camera within 40, every 110..190 s for 80..110 s. The rider comes into sight on open ground 1.5..6.5
// from the view with 1.4 of ground behind, rides over the open cells within 10 of the view to a cell 4..9 steps away (to one of the four nearest to
// the view when over 6 from it), looks around for 2.5..6.5 s and rides on; over 12 from the view it starts again nearer. No resident is called.
// The first ride goes in the chronicle, with a message when it is near. The sounds are not ported, their random is kept. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class HorseRider : ResidentScene
    {
        protected override string Hook => "ride95";
        public Func<double> SkyK;                      // weather.k, whatever the weather (null: rain and storm only)
        public double On, Next1 = 40, Vis, Px, Pz, Wait, Ph, Amp, Ran, Hoof, Snort = 5, Hx, Hy, Hz;   // RI.on, .cyc, riK, .x, .z, .wait, .ph, .amp, .run, .hoof, .snort, the horse's place
        public bool Here, Moves; public int Fail, Rides, Stops, Pi;          // RI.ok, .mv, .fail, .n, .stops, .pi
        public readonly List<double[]> Way = new List<double[]>(), Trail = new List<double[]>();
        public readonly Part Horse, Leg;

        public HorseRider(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 95) : base(land, lands, sites, folk, seed)
        {
            Horse = NewPart("rs_ri_rider", 1, true); Leg = NewPart("rs_bh_leg", 4, true); X = Z = -1e3;   // it holds no place: the other scenes need not keep away
        }

        bool Ground(int c) => land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && !lands.Hidden(c) && land.Obj[c] == 0 && land.Rock[c] == 0 && !land.Thorny(c);   // camGround
        bool Line(double x0, double z0, double x1, double z1)   // camLine
        {
            int n = Math.Max(1, (int)Math.Ceiling(Hyp(x1 - x0, z1 - z0) / .2)), h0 = -1;
            for (int k = 0; k <= n; k++)
            {
                int i = (int)Math.Floor(x0 + (x1 - x0) * k / n), j = (int)Math.Floor(z0 + (z1 - z0) * k / n); if (!land.Inb(i, j)) return false;
                int c = land.Idx(i, j); if (!Ground(c) || h0 >= 0 && Math.Abs(land.Heights[c] - h0) > 1) return false; h0 = land.Heights[c];
            }
            return true;
        }

        bool Come()   // trlStart
        {
            for (int n = 0; n < 30; n++)
            {
                double a = Rand() * 6.283, r = 1.5 + Rand() * 5, x = CamX() + Math.Cos(a) * r, z = CamZ() + Math.Sin(a) * r, b = Rand() * 6.283, s = Math.Sin(b), c = Math.Cos(b);
                if (!Line(x - s * 1.4, z - c * 1.4, x, z) || Taken(x, z, .7) || Taken(x - s * .7, z - c * .7, .7)) continue;
                Px = x; Pz = z; Here = true; Moves = false; Wait = .5; Trail.Clear(); for (int k = 46; k >= 0; k--) Trail.Add(new[] { x - s * k * .03, z - c * k * .03 }); return true;
            }
            return false;
        }

        bool Route()   // trlRoute
        {
            int c0 = CellAt(Px, Pz); var prev = new Dictionary<int, int> { [c0] = -1 }; var dep = new Dictionary<int, int> { [c0] = 0 }; var Q = new List<int> { c0 }; List<int> C1 = new List<int>(), C2 = new List<int>();
            for (int q = 0; q < Q.Count; q++)
            {
                int c = Q[q], i = c % land.W, j = c / land.W, d = dep[c]; if (d >= 4) C1.Add(c); else if (d >= 2) C2.Add(c); if (d >= 9) continue;
                foreach (var D in DIRS)
                {
                    int a = i + D[0], b = j + D[1]; if (!land.Inb(a, b)) continue; int e = land.Idx(a, b);
                    if (dep.ContainsKey(e) || !Ground(e) || Taken(a + .5, b + .5, ROUND) || Math.Abs(land.Heights[e] - land.Heights[c]) > 1 || Hyp(a + .5 - CamX(), b + .5 - CamZ()) > 10) continue; dep[e] = d + 1; prev[e] = c; Q.Add(e);
                }
            }
            if (C1.Count == 0) C1 = C2; if (C1.Count == 0) return false;
            double Off(int c) => Hyp(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()); int g;
            if (Hyp(Px - CamX(), Pz - CamZ()) > 6) { Sort(C1, (p, q) => Off(p) - Off(q)); g = C1[(int)Math.Floor(Rand() * Math.Min(4, C1.Count))]; } else g = C1[(int)Math.Floor(Rand() * C1.Count)];
            var P = new List<int>(); for (int c = g; c >= 0 && c != c0; c = prev[c]) P.Add(c); P.Reverse(); Way.Clear();
            foreach (int c in P) { double x = c % land.W + .5 + (Rand() - .5) * .2, z = c / land.W + .5 + (Rand() - .5) * .2; Way.Add(new[] { x, z }); }
            Pi = 0; Moves = true; return true;
        }

        double[] Back(double dist)   // trlAt: the point of the trail so far behind its head, and the way it looks there
        {
            double acc = 0;
            for (int k = Trail.Count - 1; k > 0; k--)
            {
                double[] A = Trail[k], B = Trail[k - 1]; double d = Hyp(A[0] - B[0], A[1] - B[1]);
                if (acc + d >= dist) { double e = (dist - acc) / Math.Max(d, 1e-5); return new[] { A[0] + (B[0] - A[0]) * e, A[1] + (B[1] - A[1]) * e, Math.Atan2(A[0] - B[0], A[1] - B[1]) }; }
                acc += d;
            }
            double[] L = Trail[0], M = Trail[Math.Min(1, Trail.Count - 1)]; return new[] { L[0], L[1], Math.Atan2(M[0] - L[0], M[1] - L[1]) };
        }

        // step U1005: the page's rider goes through whoever stands in his way. Now he rides round those who stand there when he sets out, and holds the horse for those who come before it
        public const double ROUND = .42, AHEAD = .52, ROOM = .34, PATIENT = 3; public double Held; bool Taken(double x, double z, double r)
        {
            var all = land.ArtRevision >= 455 ? land.Around : null; if (all == null) return false; double y = land.StandY(x, z); x += TerraMath.Wdx(x, z); z += TerraMath.Wdz(x, z);
            for (int k = 0; k < all.Count; k++) { ref readonly var b = ref all[k]; double dx = b.X - x, dz = b.Z - z; if (b.Person && dx * dx + dz * dz < r * r && Math.Abs(b.Y - y) < Bystanders.HIGH) return true; } return false;
        }

        double Step(double dt, double speed)   // trlStep: how far it went
        {
            if (!Moves) { if ((Wait -= dt) <= 0) { if (Route()) Fail = 0; else { Wait = 1.5; if (++Fail >= 2) { Fail = 0; Here = false; } } } return 0; }
            var P = Pi < Way.Count ? Way[Pi] : new[] { Px, Pz }; bool last = Pi >= Way.Count - 1; double dx = P[0] - Px, dz = P[1] - Pz, d = Hyp(dx, dz), sp = Math.Min(d, speed * dt);
            if (d < (last ? .03 : .3)) { if (last) { Moves = false; Wait = 2.5 + Rand() * 4; } else Pi++; return 0; }
            if (Taken(Px + dx / d * AHEAD, Pz + dz / d * AHEAD, ROOM)) { Held += dt; if (Held > PATIENT) { Held = 0; Moves = false; Wait = .2; } return 0; } Held = 0;
            Px += dx / d * sp; Pz += dz / d * sp; var E = Trail[Trail.Count - 1]; if (Hyp(Px - E[0], Pz - E[1]) >= .03) { Trail.Add(new[] { Px, Pz }); if (Trail.Count > 80) Trail.RemoveAt(0); }
            return sp;
        }

        public override void Update(double dt, double t)
        {
            bool ok = EveNow < .6 && (SkyK != null ? SkyK() : Wet) < .4 && CamDist() < 40;
            if (On > 0) On -= dt; else if (ok && (Next1 -= dt) <= 0) { On = 80 + Rand() * 30; Next1 = 110 + Rand() * 80; Here = false; }
            bool on = ok && On > 0; Vis += ((on ? 1 : 0) - Vis) * Math.Min(1, dt * .6); Horse.N = Leg.N = 0; St = "off";
            if (Vis < .02) { if (!on) Here = false; return; }
            if (!Here || Hyp(Px - CamX(), Pz - CamZ()) > 12) { if (!Come()) return; Rides++; }
            bool was = Moves; double sp = Step(dt, .95 * (Reduced ? .6 : 1)); if (was && !Moves) Stops++; Ran += sp; Amp += ((Moves && Held == 0 ? 1 : 0) - Amp) * Math.Min(1, dt * 3); Ph += sp / .06; St = "ride";
            var H = Back(.05); Hx = H[0]; Hz = H[1]; Hy = land.StandY(Hx, Hz); double bob = Amp > .1 ? Math.Abs(Math.Sin(Ph)) * .022 * Amp : 0;
            var M = M4.Yxz(Hx + TerraMath.Wdx(Hx, Hz), Hy + bob, Hz + TerraMath.Wdz(Hx, Hz), 0, H[2], 0, Vis); Horse.Add(M);
            for (int l = 0; l < 4; l++)
            {
                double sw = Math.Sin(Ph + (l == 0 || l == 3 ? 0 : Math.PI)) * .6 * Amp + (Amp < .1 && !Reduced && l == 1 ? Math.Max(0, Math.Sin(t * 1.7)) * .3 : 0);
                Leg.Put(M, M4.T(HorseBath.HIP[l][0], .245, HorseBath.HIP[l][1]), M4.RX(sw));
            }
            bool Near(double r) => Hyp(Hx - CamX(), Hz - CamZ()) < r && CamDist() < 45;   // nearBy58
            if (Vis > .7 && Ran > 3 && ChronOnce != null && ChronOnce("ride1") && Near(14)) Say("По деревне проехал всадник");   // «По дорожкам поселения проехал всадник на гнедой лошади»
            if (!Near(13)) return;
            if (Moves && Held == 0) { if ((Hoof -= dt) <= 0) { Hoof = .19; double q = 1 + Rand() * .1; Beep(610 * q, .035, .0055, "triangle", 420); Beep(520 * q, .035, .0045, "triangle", 380, .09); } }
            else if ((Snort -= dt) <= 0) { Snort = 4 + Rand() * 5; Beep(150, .32, .009, "sawtooth", 95); }
        }
    }
}
