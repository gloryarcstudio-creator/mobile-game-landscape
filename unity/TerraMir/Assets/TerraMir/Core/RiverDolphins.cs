// Pink river dolphins in the Far land lake (step U285), the prototype's updateBto406 (BTO, btoIn, btoPos, btoAim, btoSite, btoUp,
// btoPuff): while the Far land is open, the camera under 34 and the view within 18 of the lake (23.5, 88.8). The lake is the
// capybaras' (looked at every 6 s); its inner cells have all 8 neighbours in the lake, and with fewer than 2 there are none
// ('small'). The mother swims (.45 a second, turning .9 rad a second, straight while up) from one inner point to another, picked
// near the view; a step that would leave the lake (or .35 ahead) is refused and she turns harder (a new aim after 2 s blocked). The
// calf (.62 the size) keeps .2 to her right, .3 behind. Targets: inner cells, or cells with all 4 sides in the lake when there are 3
// or more, away from the lotus pads (-2 for each within .6). Every 3.5–6 s both roll up to breathe (the mother 1.8 s, the calf 1.5
// s, .4 s later): up from under the water and down again, nose up then down (one breath in four higher, the head out); ripples
// where the back breaks and leaves the water, a puff of spray (and a soft breath note when near) at the top. Not when the start or
// .3/.6/.9 ahead is out of the lake, a swimming capybara is within 1.3 or a lotus pad within its size and .15 (the calf .05): then
// again .3 s later; the calf alone may skip. Drawn only while up. The chronicle and a message on the first breath near. Looks and
// sound only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class RiverDolphins
    {
        public const string CHRON = "bto406";       // «В озере Дальней земли живут розовые речные дельфины: мама с детёнышем то и дело выныривают подышать»
        public const string SEEN_T = "Розовые дельфины в заливе";
        public const int PUFFS = 10;
        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        static readonly double[] AHEAD = { 0, .3, .6, .9 };
        public Func<double> Rand;                   // Math.random
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Action<double, double> Ripple;       // ripple(x, z)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        // a dolphin: size, place off the mother (to the right, behind), up, time, the way up (0..1), how long, the delay, the height
        public sealed class Dolphin { public double S, Lat, Bk, T, U, D, Hg, Dl; public bool Act; }
        public sealed class Puff { public double X, Y, Z, Vx, Vy, Vz, T, S; }

        // BTO
        public Capybaras.Lake L;                    // the lake, or null
        public Func<Capybaras.Lake> Water;          // step U673: other water than the capybaras' lake, and its middle
        public double AtX = 23.5, AtZ = 88.8;
        public readonly List<int> Inn = new List<int>(), Tg = new List<int>();   // inner cells; cells with all 4 sides in the lake
        public readonly HashSet<int> InnS = new HashSet<int>();
        public bool Hold, Said;                     // Hold: frozen (G.btoHold)
        public double Chk, X, Z, Ry, Tx, Tz, Blk, Next = 3;
        public string Why = "";
        public int Sites, Ups, Calf, Puffs, Rips, Bad, Out, Wait, HitC, HitP, Held;
        public readonly List<Dolphin> A = new List<Dolphin>();
        public readonly List<Puff> P = new List<Puff>();
        // drawn (YXZ, each [x, y, z, turn about y, then about x, size]): NBody dolphins up at BodyAt [.., nose up], NPuff spray drops
        // at PuffAt [.., 0, 0, size]
        public int NBody, NPuff;
        public readonly double[][] BodyAt = new double[2][], PuffAt = new double[PUFFS][];
        readonly LandShape land; readonly Lands lands; readonly Capybaras cpb; readonly Lotuses lts;

        public RiverDolphins(LandShape land, Lands lands, Capybaras cpb, Lotuses lts, int seed = 406)
        {
            this.land = land; this.lands = lands; this.cpb = cpb; this.lts = lts;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 2; k++) BodyAt[k] = new double[6];
            for (int k = 0; k < PUFFS; k++) PuffAt[k] = new double[6];
        }

        // btoOk()
        public bool Ok() => lands.LandOpen(5) && CamDist() < 34 && TerraMath.JsHypot(CamX() - AtX, CamZ() - AtZ) < 18;

        int CellAt(double x, double z) => Guide.CellAt(land, x, z);

        // btoIn(x, z)
        public bool In(double x, double z) => L != null && land.Inb((int)Math.Floor(x), (int)Math.Floor(z)) && L.Set.Contains(CellAt(x, z));

        // btoPos(q)
        double[] Pos(Dolphin q)
        {
            double sr = Math.Sin(Ry), cr = Math.Cos(Ry);
            return new[] { X + cr * q.Lat + sr * q.Bk, Z - sr * q.Lat + cr * q.Bk };
        }

        // btoAim()
        public void Aim()
        {
            int w = land.W;
            var F = (Tg.Count >= 3 ? Tg : Inn).FindAll(c => TerraMath.JsHypot(c % w + .5 - X, (c - c % w) / w + .5 - Z) >= 1.2);
            var Ps = F.Count > 0 ? F : Inn;
            int b = Ps[0]; double bs = -1e9;
            foreach (int c in Ps)
            {
                double cx = c % w + .5, cz = (c - c % w) / w + .5;
                double sc = Rand() * 3 - TerraMath.JsHypot(cx - CamX(), cz - CamZ()) * .3;
                foreach (var pd in lts.Pads) if (TerraMath.JsHypot(pd.X - cx, pd.Z - cz) < .6) sc -= 2;
                if (sc > bs) { bs = sc; b = c; }
            }
            Tx = b % w + .2 + Rand() * .6; Tz = (b - b % w) / w + .2 + Rand() * .6; Blk = 0;
        }

        // btoSite()
        public bool Site()
        {
            Sites++; Why = "";
            L = Water != null ? Water() : cpb.FindLake(); Inn.Clear(); InnS.Clear(); Tg.Clear();
            if (L == null) { Why = "nolake"; return false; }
            int w = land.W;
            foreach (int c in L.Cells)
            {
                int i = c % w, j = (c - i) / w;
                bool ok = true;
                for (int dj = -1; dj <= 1 && ok; dj++)
                    for (int di = -1; di <= 1; di++)
                        if (!land.Inb(i + di, j + dj) || !L.Set.Contains(land.Idx(i + di, j + dj))) { ok = false; break; }
                if (ok) { Inn.Add(c); InnS.Add(c); }
                bool four = true;
                foreach (var dd in DIRS) if (!land.Inb(i + dd[0], j + dd[1]) || !L.Set.Contains(land.Idx(i + dd[0], j + dd[1]))) { four = false; break; }
                if (four) Tg.Add(c);
            }
            if (Inn.Count < 2) { Why = "small"; L = null; return false; }
            if (!InnS.Contains(CellAt(X, Z)) && !(In(X, Z) && A.Count > 0))
            {
                int c = Inn[(int)Math.Floor(Rand() * Inn.Count)];
                X = c % w + .5; Z = (c - c % w) / w + .5; Ry = Rand() * 6.283; Aim();
                foreach (var q in A) q.Act = false;
            }
            if (A.Count == 0)
            {
                A.Add(new Dolphin { S = 1, Lat = 0, Bk = 0, D = 1.8, Hg = .03 });
                A.Add(new Dolphin { S = .62, Lat = .2, Bk = -.3, D = 1.5, Hg = .02, Dl = .4 });
            }
            return true;
        }

        // btoUp's fine(q): the way ahead clear of the shore, the swimming capybaras and the lotus pads
        bool Fine(Dolphin q, double sr, double cr)
        {
            var p = Pos(q);
            foreach (double f in AHEAD) if (!In(p[0] + sr * f, p[1] + cr * f)) return false;
            foreach (var a in cpb.A)
                if (a.Wet && (TerraMath.JsHypot(a.X - p[0], a.Z - p[1]) < 1.3 || TerraMath.JsHypot(a.X - p[0] - sr * .8, a.Z - p[1] - cr * .8) < 1.3)) return false;
            foreach (var pd in lts.Pads)
                foreach (double f in AHEAD)
                    if (TerraMath.JsHypot(pd.X - p[0] - sr * f, pd.Z - p[1] - cr * f) < pd.R + (q.S < 1 ? .05 : .15)) return false;
            return true;
        }

        // btoUp(): both roll up to breathe
        public bool Up()
        {
            if (L == null || A.Count == 0 || A.Exists(q => q.Act)) return false;
            double sr = Math.Sin(Ry), cr = Math.Cos(Ry);
            if (!Fine(A[0], sr, cr)) { Wait++; return false; }
            Ups++; bool hi = Rand() < .25;
            for (int i = 0; i < A.Count; i++)
            {
                var q = A[i];
                if (i != 0 && !Fine(q, sr, cr)) continue;
                q.Act = true; q.T = 0; q.U = 0; q.Dl = i != 0 ? .4 : 0; q.Hg = i != 0 ? .03 : (hi ? .08 : Rand() * .03);
                if (i != 0) Calf++;
            }
            Next = 3.5 + Rand() * 2.5;
            if (CamDist() < 28 && TerraMath.JsHypot(CamX() - X, CamZ() - Z) < 14 && !Said)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
            }
            return true;
        }

        // btoPuff(q, x, z): a puff of spray at the top
        void Blow(Dolphin q, double x, double z)
        {
            Puffs++;
            double S = q.S * .75, sr = Math.Sin(Ry), cr = Math.Cos(Ry), hx = x + sr * .12 * S, hz = z + cr * .12 * S;
            for (int k = 0; k < (q.S < 1 ? 3 : 5); k++)
            {
                if (P.Count >= PUFFS) P.RemoveAt(0);
                double py = WaterY() + .1 * S, vx = (Rand() - .5) * .12, vz = (Rand() - .5) * .12, vy = .3 + Rand() * .2;
                P.Add(new Puff { X = hx, Z = hz, Y = py, Vx = vx, Vz = vz, Vy = vy, T = 0, S = q.S });
            }
            if (CamDist() < 28 && TerraMath.JsHypot(CamX() - x, CamZ() - z) < 14) Tone?.Invoke(q.S < 1 ? 300 : 200, .35, .007, "triangle", 110, 0);
        }

        // updateBto406(dt, t)
        public void Update(double dt, double t)
        {
            double d = Hold ? 0 : Math.Max(0, dt);
            if (!Ok()) { NBody = NPuff = 0; return; }
            if ((Chk -= d) <= 0) { Chk = 6; Site(); }
            if (L == null) { NBody = NPuff = 0; return; }
            double WL = WaterY(), sp = .45, want = Math.Atan2(Tx - X, Tz - Z), da = want - Ry;
            bool up = A.Exists(q => q.Act);
            da = Math.Atan2(Math.Sin(da), Math.Cos(da));
            double nx = X + Math.Sin(Ry) * sp * d, nz = Z + Math.Cos(Ry) * sp * d;
            if (In(nx, nz) && In(nx + Math.Sin(Ry) * .35, nz + Math.Cos(Ry) * .35)) { Ry += Math.Sign(da) * Math.Min(Math.Abs(da), (up ? 0 : .9) * d); X = nx; Z = nz; Blk = 0; }
            else
            {
                double ad = Math.Abs(da); if (ad == 0) ad = 1;
                Ry += (da < 0 ? -1 : 1) * Math.Min(ad, 2.5 * d); Held++;
                if ((Blk += d) > 2) Aim();
            }
            if (!In(X, Z)) Out++;
            if (TerraMath.JsHypot(Tx - X, Tz - Z) < .4) Aim();
            if ((Next -= d) <= 0) { if (!Up() && !A.Exists(q => q.Act)) Next = .3; }
            int n = 0;
            foreach (var q in A)
            {
                if (!q.Act) continue;
                q.T += d; double tt = q.T - q.Dl;
                if (tt < 0) continue;
                double u0 = q.U; q.U = tt / q.D;
                if (q.U >= 1) { q.Act = false; q.U = 0; continue; }
                var p = Pos(q); double x = p[0], z = p[1];
                if ((u0 < .12 && q.U >= .12) || (u0 < .88 && q.U >= .88)) { Ripple?.Invoke(x, z); Rips++; }
                if (u0 < .42 && q.U >= .42) Blow(q, x, z);
                double S = q.S * .75, y = WL - .3 * S + (.25 * S + q.Hg) * Math.Sin(Math.PI * q.U), rx = -Math.Cos(Math.PI * q.U) * .5;
                var o = BodyAt[n++]; o[0] = x + TerraMath.Wdx(x, z); o[1] = y; o[2] = z + TerraMath.Wdz(x, z); o[3] = Ry; o[4] = rx; o[5] = S;
                if (!In(x, z)) Bad++;
                foreach (var a in cpb.A) if (a.Wet && TerraMath.JsHypot(a.X - x, a.Z - z) < .7) HitC++;
                foreach (var pd in lts.Pads) if (TerraMath.JsHypot(pd.X - x, pd.Z - z) < pd.R + (q.S < 1 ? 0 : .08)) HitP++;
            }
            NBody = n;
            for (int i = P.Count - 1; i >= 0; i--)
            {
                var f = P[i]; f.T += d;
                if (f.T > .9) { P.RemoveAt(i); continue; }
                f.X += f.Vx * d; f.Z += f.Vz * d; f.Y += f.Vy * d; f.Vy *= Math.Max(0, 1 - d * 1.5);
            }
            int m = 0;
            foreach (var f in P)
            {
                var o = PuffAt[m++]; o[0] = f.X + TerraMath.Wdx(f.X, f.Z); o[1] = f.Y; o[2] = f.Z + TerraMath.Wdz(f.X, f.Z); o[3] = 0; o[4] = 0; o[5] = ((.6 + f.T * 1.8) * (1 - f.T / .9) + .01) * f.S;
            }
            NPuff = m;
        }
    }
}
