// Poplar fluff (step U229), the prototype's updateFluff229, looks only: in the middle of summer (the summer phase .35 to .7, its
// density ramping over .35-.42 and .62-.7), with weather on, not the snow, sand or jungle look, the camera within 40; rain or a
// storm over .15 brings it to nothing and drops the tufts in the air. Air: up to 220 tufts in a 6.6 box round the view, .15 to
// 1.65 above the ground or the water; they drift with the wind (.07 + .28 × its strength) with a sideways wobble and sink about
// .035 a second; one leaving the box, or flying into a building, comes back on the upwind edge; one that reaches the ground or
// the water becomes a ground tuft and a new one starts upwind. Ground: up to 320 flattened tufts live 25 to 45 s; in a wind over
// .35 they creep downwind in gusts and stop for good against a building, an object, a rock, a step, a change of level or the
// water's edge (and live 25 s more), so drifts build up there; on the water they float and drift; rain soaks them away 4 times
// as fast. When it first thickens near the view: the chronicle and a message (once). Nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class PoplarFluff
    {
        public const string CHRON = "fluff1";       // «Впервые полетел тополиный пух»
        public const string FLUFF_T = "Летит тополиный пух";
        public const int NA = 220, NG = 320;        // TPH_A, TPH_G
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // summer, weather on, not the snow, sand or jungle look
        public Func<double> Sp = () => .5;          // the summer phase (seasonPos() % 1)
        public Func<double> RainK;                  // weather.k while it rains or storms, else 0
        public Func<double> WindS = () => 0, WindA = () => 0;
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public bool ReducedMotion;
        public double Much = 1;                     // step U750: 1: as much of it as on the page; less: fewer tufts, and those on the water are small and soon soaked
        public Func<int, bool> Here;                // step U976: over which cells it flies and lies (null: everywhere, as on the page)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Tuft { public double X, Y, Z, Ph, S = 1, A, In; }
        public sealed class Lying { public double X, Z, A, Life, S; public int C; public bool Wet, Stuck; }
        // TPH
        public double K;
        public int N, Landed, Stuck, St;
        public bool Said;
        public readonly Tuft[] Air = new Tuft[NA];
        public readonly List<Lying> Gr = new List<Lying>();
        // drawn: NAir tufts at AirAt [x, y, z (warped), tilt about x, then turn about y (XYZ), size]; NGround at GroundAt [x, y, z,
        // turn, size x, y, z]
        public int NAir, NGround;
        public readonly double[][] AirAt = new double[NA][], GroundAt = new double[NG][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public PoplarFluff(LandShape land, Lands lands, Construction sites, int seed = 229)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int q = 0; q < NA; q++) { Air[q] = new Tuft(); AirAt[q] = new double[6]; }
            for (int q = 0; q < NG; q++) GroundAt[q] = new double[7];
        }

        // tphOk()
        bool Ok() { double sp = Sp(); return Season() && sp > .35 && sp < .7 && CamDist() < 40; }

        // tphSpawn(p, edge)
        void Spawn(Tuft p, bool edge)
        {
            double R = 6.4, ux = Math.Sin(WindA()), uz = Math.Cos(WindA()), x, z;
            if (edge) { double o = (Rand() * 2 - 1) * R; x = CamX() - ux * R + uz * o; z = CamZ() - uz * R - ux * o; }
            else { x = CamX() + (Rand() * 2 - 1) * R; z = CamZ() + (Rand() * 2 - 1) * R; }
            int c = Guide.CellAt(land, x, z); double gy = sites.WaterAt(c) ? WaterY() : land.StandY(x, z);
            p.X = x; p.Z = z; p.Y = gy + .15 + Rand() * 1.5; p.Ph = Rand() * 6.283; p.S = .7 + Rand() * .6; p.A = p.In = 0;
        }

        // updateFluff229(dt, t)
        public void Update(double dt, double t)
        {
            double sp = Sp(); bool rain = (RainK != null ? RainK() : 0) > .15, on = Ok();
            double want = on && !rain ? TerraMath.SStep(.35, .42, sp) * (1 - TerraMath.SStep(.62, .7, sp)) : 0;
            K += (want - K) * Math.Min(1, dt * .5);
            if (K < .02 && Gr.Count == 0) { if (NAir != 0 || NGround != 0) { NAir = NGround = 0; N = 0; } return; }
            if (!Said && K > .5 && CamDist() < 38 && (Here == null || NAir > 20))
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(FLUFF_T, 3f);
            }
            double ux = Math.Sin(WindA()), uz = Math.Cos(WindA()), vw = .07 + WindS() * .28, WL = WaterY(), m = ReducedMotion ? .4 : 1;
            int nW = (int)Math.Floor(NA * K * Much + .5);
            while (N < nW) { Spawn(Air[N], false); N++; }
            int n = 0;
            for (int q = 0; q < N; q++)
            {
                var p = Air[q]; p.A += dt;
                if (q >= nW && p.A > 2) { var l = Air[N - 1]; Air[N - 1] = p; Air[q] = l; N--; q--; continue; }
                double wb = Math.Sin(t * .6 + p.Ph) * .05 * m;
                p.X += (ux * vw + uz * wb) * dt; p.Z += (uz * vw - ux * wb) * dt; p.Y += (rain ? -.45 : -.035 + Math.Sin(t * 1.3 + p.Ph * 2) * .045 * m) * dt;
                if (Math.Abs(p.X - CamX()) > 6.6 || Math.Abs(p.Z - CamZ()) > 6.6) { Spawn(p, true); continue; }
                int c = Guide.CellAt(land, p.X, p.Z); bool wet = sites.WaterAt(c); double gy = wet ? WL : land.StandY(p.X, p.Z);
                if (land.Bld[c] != 0 && p.Y < gy + 1) { Spawn(p, true); continue; }
                bool here = Here == null || Here(c); p.In = Here == null ? 1 : Math.Max(0, Math.Min(1, p.In + (here ? dt : -dt)));
                if (p.Y < gy + .012)
                {
                    if (here && Gr.Count < NG && !lands.Hidden(c) && (Much >= 1 || Rand() < Much * 1.4)) { Gr.Add(new Lying { X = p.X, Z = p.Z, C = c, A = 0, Life = (25 + Rand() * 20) * (wet && Much < 1 ? .4 : 1), S = p.S * (wet && Much < 1 ? .6 : 1), Wet = wet, Stuck = false }); Landed++; }
                    Spawn(p, true); continue;
                }
                if (n < NA && p.In > 0)
                {
                    double f = Math.Min(1, p.A * 2) * p.In; var o = AirAt[n++];
                    o[0] = p.X + TerraMath.Wdx(p.X, p.Z); o[1] = p.Y; o[2] = p.Z + TerraMath.Wdz(p.X, p.Z); o[3] = t * .7 + p.Ph; o[4] = p.Ph; o[5] = p.S * f;
                }
            }
            NAir = n;
            int g = 0, st = 0; double gust = .6 + .4 * Math.Sin(t * 1.7), cr = WindS() > .35 ? (WindS() - .35) * .12 * gust * m : 0;
            for (int q = Gr.Count - 1; q >= 0; q--)
            {
                var d = Gr[q]; d.A += dt * (rain ? 4 : 1);
                if (d.A > d.Life || Math.Abs(d.X - CamX()) > 9 || Math.Abs(d.Z - CamZ()) > 9 || lands.Hidden(d.C)) { Gr.RemoveAt(q); continue; }
                if (!d.Stuck)
                {
                    double v = (d.Wet ? .05 : 0) + cr;
                    if (v > 0)
                    {
                        double nx = d.X + ux * v * dt, nz = d.Z + uz * v * dt; int nc = Guide.CellAt(land, nx, nz);
                        if (nc != d.C && (Here != null && !Here(nc) || (d.Wet ? !sites.WaterAt(nc) : (land.Bld[nc] != 0 || land.Obj[nc] != 0 || land.Rock[nc] != 0 || land.StairCell[nc] != 0 || sites.WaterAt(nc) || land.Heights[nc] != land.Heights[d.C]))))
                        { d.Stuck = true; d.Life = Math.Max(d.Life, d.A + 25); Stuck++; }
                        else { d.X = nx; d.Z = nz; d.C = nc; }
                    }
                }
                if (d.Stuck) st++;
                double f = Math.Min(1, d.A * 2) * Math.Min(1, (d.Life - d.A) / 3), y = d.Wet ? WL + .004 : land.StandY(d.X, d.Z) + .006, ss = d.S * (d.Stuck ? 1.5 : 1) * f;
                var o = GroundAt[g++];
                o[0] = d.X + TerraMath.Wdx(d.X, d.Z); o[1] = y; o[2] = d.Z + TerraMath.Wdz(d.X, d.Z); o[3] = d.S * 9; o[4] = ss * 1.25; o[5] = ss * .38; o[6] = ss * 1.25;
            }
            NGround = g; St = st;
        }
    }
}
