// The surf on the southern shores (step U252), the prototype's updatePrb377, looks and sound only: while the Far land or the Bird
// Island is open, the view south of row PH2 + 1, the camera within 40, before the night (eve under .9). Every 4 s it takes up to 6
// shore cells within 12 of the view, 1.6 apart, the best first (near, on the screen): land of those two lands out of the fog, with a
// water cell beside it and open sea two cells out (every such shore is a beach). Each sends a wave every 3 to 7 s (1.5 to 2.5 in a
// strong wind over .75, rain over .4 or when forced): a line of ten overlapping foam puffs runs in from .9 out to the shore in 1.2 s,
// swelling, then breaks: 10 drops (18 when strong) leap .15 to .45 (strong × 1.4), a ripple, a soft rumble near the view, and the
// foam spreads flat and fades in .8 s. The chronicle and a message after 3 waves break near the view. Nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Surf : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U635
        public const string CHRON = "prb377";       // «У южных берегов волна за волной набегали на пляж и рассыпались пеной и брызгами»
        public const string SEEN_T = "Волна набежала на берег и рассыпалась пеной";
        public const int MAX_DROPS = 120, MAX_WAVES = 12, PUFFS = 10;
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> RainK;                  // weather.k while it rains, else 0
        public Func<double> WindS = () => .5;       // wind.s
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Action<double, double> Ripple;       // ripple(x, z)
        public Func<Spot, bool, Spot> Shore;        // step U762: where such a wave breaks on the new island and the lace of foam that stands for its balls (Core/Breakers.Take); null: as in the page
        public bool ReducedMotion, Force;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Spot { public int C; public double Ex, Ez, Dx, Dz, Sc, T; }
        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz, T; }
        public sealed class Wave { public Spot P; public double T, S; public bool Storm, Fired, Lace; public readonly double[][] J = new double[PUFFS][]; }

        // PRB
        public double Chk, MaxH;
        public int Waves, Breaks, Seen, Tones;
        public bool Said;
        public List<Spot> Sp = new List<Spot>();
        public readonly List<Drop> Dr = new List<Drop>();
        public readonly List<Wave> Wv = new List<Wave>();
        // drawn: NDrop drops at DropAt [x, y, z (warped)]; NFoam puffs at FoamAt [x, y, z (warped), turn about y, size along x, y, z]
        public int NDrop, NFoam;
        public readonly double[][] DropAt = new double[MAX_DROPS][], FoamAt = new double[MAX_WAVES * PUFFS][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Surf(LandShape land, Lands lands, Construction sites, int seed = 377)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < MAX_DROPS; k++) DropAt[k] = new double[3];
            for (int k = 0; k < FoamAt.Length; k++) FoamAt[k] = new double[7];
        }

        // prbOk()
        bool Ok() => (lands.LandOpen(5) || lands.LandOpen(6)) && CamZ() > Albatross.PH2 + 1 && CamDist() < 40 && (Eve != null ? Eve() : 0) < .9;

        // dlpWet(x, z)
        bool Wet(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (i < 1 || j < 1 || i > land.W - 2 || j > land.H - 2) return false;
            for (int b = -1; b <= 1; b++)
                for (int a = -1; a <= 1; a++)
                {
                    int c = land.Idx(i + a, j + b);
                    if (!sites.WaterAt(c) || lands.Hidden(c)) return false;
                }
            return true;
        }

        static readonly int[][] SIDES = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };

        // prbSpots()
        public int Spots()
        {
            var found = new List<Spot>();
            double cx = CamX(), cz = CamZ();
            int ci = (int)Math.Floor(cx), cj = (int)Math.Floor(cz);
            for (int j = cj - 12; j <= cj + 12; j++)
                for (int i = ci - 12; i <= ci + 12; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if ((land.Region[c] != 5 && land.Region[c] != 6) || lands.Hidden(c) || sites.WaterAt(c)) continue;
                    double d = TerraMath.JsHypot(i + .5 - cx, j + .5 - cz);
                    if (d > 12) continue;
                    foreach (var q in SIDES)
                    {
                        int a = i + q[0], b = j + q[1];
                        if (!land.Inb(a, b) || !sites.WaterAt(land.Idx(a, b)) || lands.Hidden(land.Idx(a, b)) || !Wet(i + .5 + q[0] * 2, j + .5 + q[1] * 2)) continue;
                        double ex = i + .5 + q[0] * .5, ez = j + .5 + q[1] * .5;
                        bool on = false;
                        if (Project != null)
                        {
                            var v = Project(ex + TerraMath.Wdx(ex, ez), WaterY(), ez + TerraMath.Wdz(ex, ez));
                            on = v[2] < 1 && Math.Abs(v[0]) < .9 && Math.Abs(v[1]) < .85;
                        }
                        found.Add(new Spot { C = c, Ex = ex, Ez = ez, Dx = -q[0], Dz = -q[1], Sc = -d + (on ? 6 : 0) + TerraMath.Hash(i + 377, j) * .5, T = .5 + Rand() * 4 });
                        break;
                    }
                }
            // out.sort((a, b) => b.sc - a.sc): stable, the best first
            for (int k = 1; k < found.Count; k++)
            {
                var o = found[k]; int m = k;
                while (m > 0 && found[m - 1].Sc < o.Sc) { found[m] = found[m - 1]; m--; }
                found[m] = o;
            }
            var pick = new List<Spot>();
            foreach (var o in found)
            {
                if (pick.Count >= 6) break;
                if (pick.TrueForAll(p => TerraMath.JsHypot(p.Ex - o.Ex, p.Ez - o.Ez) > 1.6)) pick.Add(o);
            }
            foreach (var p in pick) { var old = Sp.Find(o => o.C == p.C); if (old != null) p.T = old.T; }
            Sp = pick;
            return pick.Count;
        }

        // prbBreak(w, near)
        void Break(Wave w, bool near)
        {
            var p = w.P;
            double up = w.Storm ? 1.4 : 1, wl = WaterY(), ex = p.Ex, ez = p.Ez, dx = p.Dx, dz = p.Dz, sx = -dz, sz = dx;
            int n = w.Storm ? 18 : 10;
            Breaks++;
            if (near) Seen++;
            if (!ReducedMotion)
                for (int k = 0; k < n && Dr.Count < MAX_DROPS; k++)
                {
                    double o = (Rand() - .5) * 1.5, f = Rand();
                    var q = new Drop { X = ex - dx * .12 + sx * o, Y = wl + .02, Z = ez - dz * .12 + sz * o, T = 0 };
                    q.Vx = dx * (.1 + .3 * f) + sx * (Rand() - .5) * .3;
                    q.Vz = dz * (.1 + .3 * f) + sz * (Rand() - .5) * .3;
                    q.Vy = (1.2 + Rand() * .7) * up;
                    Dr.Add(q);
                }
            Ripple?.Invoke(ex - dx * .2, ez - dz * .2);
            if (near) { this.Beep(80 + Rand() * 25, .35, .007, "triangle", 50); Tones++; }
        }

        // updatePrb377(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt), wl = WaterY();
            if ((Chk -= d) <= 0) { Chk = 4; if (Ok()) Spots(); else Sp = new List<Spot>(); }
            if (Ok())
            {
                bool storm = Force || WindS() > .75 || (RainK != null ? RainK() : 0) > .4;
                foreach (var p in Sp)
                    if ((p.T -= d) <= 0)
                    {
                        p.T = storm ? 1.5 + Rand() : 3 + Rand() * 4;
                        if (Wv.Count < MAX_WAVES)
                        {
                            var w = new Wave { P = p, T = 0, Storm = storm, Fired = false };
                            w.S = (.85 + Rand() * .3) * (storm ? 1.35 : 1);
                            for (int k = 0; k < PUFFS; k++) { double a = (Rand() - .5) * .08; w.J[k] = new[] { a, .8 + Rand() * .4 }; }
                            if (Shore != null) { var at = Shore(p, storm); if (at == null) continue; w.P = at; w.Lace = true; }
                            Wv.Add(w); Waves++;
                        }
                    }
            }
            if (!Said && Seen >= 3)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
            }
            if (Dr.Count == 0 && Wv.Count == 0) { NDrop = NFoam = 0; return; }
            for (int j = Dr.Count - 1; j >= 0; j--)
            {
                var q = Dr[j];
                q.T += d; q.X += q.Vx * d; q.Z += q.Vz * d; q.Y += q.Vy * d; q.Vy -= 4 * d;
                MaxH = Math.Max(MaxH, q.Y - wl);
                if (q.Y < wl - .03 || q.T > 1.5) Dr.RemoveAt(j);
            }
            int n = 0;
            foreach (var q in Dr) { var a = DropAt[n++]; a[0] = q.X + TerraMath.Wdx(q.X, q.Z); a[1] = q.Y; a[2] = q.Z + TerraMath.Wdz(q.X, q.Z); }
            NDrop = n;
            n = 0;
            for (int j = Wv.Count - 1; j >= 0; j--)
            {
                var w = Wv[j];
                w.T += d;
                if (!w.Fired && w.T >= 1.2) { w.Fired = true; Break(w, CamDist() < 34 && TerraMath.JsHypot(CamX() - w.P.Ex, CamZ() - w.P.Ez) < 12); }
                if (w.T >= 2) { Wv.RemoveAt(j); continue; }
                if (w.Lace) continue;
                double ex = w.P.Ex, ez = w.P.Ez, dx = w.P.Dx, dz = w.P.Dz, sx = -dz, sz = dx, u = Math.Min(1, w.T / 1.2), v = Math.Max(0, (w.T - 1.2) / .8);
                double off = .9 * (1 - u) + .05, sc = w.S * (w.T < 1.2 ? .7 + .5 * u : 1.2 * (1 - v) + .001), fl = w.T < 1.2 ? .4 : .4 * (1 - v * .6), sp = 1 + v * .35;
                double rise = w.T < 1.2 ? .03 * Math.Sin(Math.PI * u) : 0, turn = Math.Atan2(-sz, sx);
                for (int q = 0; q < PUFFS; q++)
                {
                    var J = w.J[q];
                    double o = (q - 4.5) * .165 * sp, x = ex - dx * (off + J[0]) + sx * o, z = ez - dz * (off + J[0]) + sz * o, c2 = sc * J[1];
                    var a = FoamAt[n++];
                    a[0] = x + TerraMath.Wdx(x, z); a[1] = wl + .01 + rise; a[2] = z + TerraMath.Wdz(x, z); a[3] = turn;
                    a[4] = c2 * 2.6 * (1 + v * .3); a[5] = c2 * fl; a[6] = c2 * (.7 + v * .6);
                }
            }
            NFoam = n;
        }
    }
}
