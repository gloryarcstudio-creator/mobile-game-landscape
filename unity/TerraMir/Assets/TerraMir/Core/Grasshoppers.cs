// The grasshoppers in the summer grass (step U165), the prototype's updateGrasshop: on summer days (the evening short of .55,
// no rain heavier than .25) with the camera within 34, sixteen grasshoppers fade in on free ground (not paths) .8..5.8 from
// where the camera looks. Each sits a while, then jumps .3 to .75 in an arc (turning a little; back the other way if the landing
// is not free ground); one more than 8.5 from the view comes back in near it. Now and then, close up, they chirp (the
// prototype's sound, which the port has not); the first chirp goes into the chronicle. Looks only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Grasshopper
    {
        public double X, Z, T, A, X0, Z0, X1, Z1;
        public int St;                           // 0 sitting, 1 jumping
        public bool Ok;
    }

    public sealed class Grasshoppers : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const int N = 16;                 // GRS
        public const string CHRON = "grs1";      // «Летним днём в траве застрекотали кузнечики»
        public readonly List<Grasshopper> List = new List<Grasshopper>();
        public Func<double> Rand;                // Math.random
        public Func<double> Eve;                 // eve
        public Func<double> RainK;               // weather.k while it rains, else 0
        public Func<double> CamX, CamZ, CamDist; // cam.tx, cam.tz, cam.dist
        public Func<string, bool> ChronOnce;
        public double K;                         // grsK: how far in they are (their size)
        public int Jumps;                        // grsJumps
        public double Chirp = 2;                 // grsChirp
        public int Shown;                        // grsM.count
        // this frame's grasshoppers in draw order: where (x, y, z), the turn about y, the tilt about z, the size
        public readonly double[][] At = new double[N][];
        readonly LandShape land; readonly Lands lands;

        public Grasshoppers(LandShape land, Lands lands, int seed = 165)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) At[k] = new double[6];
        }

        // freeGround58(c): open level ground
        public bool Free(int c) => land.Heights[c] >= 2 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && !lands.Hidden(c) && land.Green(c) && !land.Burns(c);

        // grsSpot(g): somewhere on free ground .8..5.8 from where the camera looks
        bool Spot(Grasshopper g, double cx, double cz)
        {
            for (int n = 0; n < 10; n++)
            {
                double a = Rand() * 6.283, r = .8 + Rand() * 5, x = cx + Math.Cos(a) * r, z = cz + Math.Sin(a) * r;
                int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
                if (!land.Inb(i, j)) continue;
                int c = land.Idx(i, j);
                if (!Free(c) || land.Path[c] != 0 || land.Drowned(x, z)) continue;
                g.X = x; g.Z = z; g.St = 0; g.T = .5 + Rand() * 3; g.A = Rand() * 6.283;
                return true;
            }
            return false;
        }

        // updateGrasshop(dt, t): seasonNow is summer here
        Berths room;
        public void Update(double dt, double t)
        {
            double cx = CamX != null ? CamX() : 0, cz = CamZ != null ? CamZ() : 0, dist = CamDist != null ? CamDist() : 99;
            bool on = (Eve != null ? Eve() : 0) < .55 && !((RainK != null ? RainK() : 0) > .25) && dist < 34;
            K += ((on ? 1 : 0) - K) * Math.Min(1, dt * .6);
            if (K < .02) { Shown = 0; if (!on) List.Clear(); return; }
            while (List.Count < N) List.Add(new Grasshopper());
            int n = 0; room ??= new Berths(land, N, .11, .045);
            foreach (var g in List)
            {
                double ox = g.X - cx, oz = g.Z - cz;
                if (!g.Ok || Math.Sqrt(ox * ox + oz * oz) > 8.5 || land.ArtRevision >= 455 && !Free(Guide.CellAt(land, g.X, g.Z))) {      // step U923: nor inside a house that was built where it sat
                    g.Ok = Spot(g, cx, cz); if (!g.Ok) continue; }
                if (g.St == 0)
                {
                    if ((g.T -= dt) <= 0)
                    {
                        g.St = 1; g.T = 0; g.A += (Rand() - .5) * 2;
                        double d = .3 + Rand() * .45;
                        g.X0 = g.X; g.Z0 = g.Z; g.X1 = g.X + Math.Cos(g.A) * d; g.Z1 = g.Z - Math.Sin(g.A) * d;
                        int c = Guide.CellAt(land, g.X1, g.Z1);
                        if (c < 0 || !Free(c) || land.Drowned(g.X1, g.Z1)) { g.A += Math.PI; g.X1 = g.X; g.Z1 = g.Z; }
                        Jumps++;
                    }
                }
                else
                {
                    g.T += dt / .42;
                    if (g.T >= 1) { g.X = g.X1; g.Z = g.Z1; g.St = 0; g.T = .6 + Rand() * 3.2; }
                    else { g.X = g.X0 + (g.X1 - g.X0) * g.T; g.Z = g.Z0 + (g.Z1 - g.Z0) * g.T; }
                }
                var A = At[n++];
                double hx = g.X, hz = g.Z; room.At(n - 1, ref hx, ref hz, Math.Atan2(Math.Cos(g.A), -Math.Sin(g.A)), g.St == 0);   // step U889
                A[0] = hx + TerraMath.Wdx(hx, hz); A[1] = land.StandY(hx, hz) + (g.St == 1 ? Math.Sin(Math.PI * g.T) * .2 : 0); A[2] = hz + TerraMath.Wdz(hx, hz);
                A[3] = g.A; A[4] = g.St == 1 ? .5 - g.T : 0; A[5] = 1.15 * K;
            }
            Shown = n; room.Part(dt);
            if (K > .6 && dist < 26 && (Chirp -= dt) <= 0)
            {
                Chirp = 2.5 + Rand() * 4;
                double f0 = 4300 + Rand() * 700; for (int k = 0; k < 6; k++) this.Beep(f0, .03, .0028, "square", 0, k * .06);
                ChronOnce?.Invoke(CHRON);
            }
        }
    }
}
