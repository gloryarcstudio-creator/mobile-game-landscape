// Monarch butterflies (step U250), the prototype's updateMnr386, looks only: while the Far land (land 5) is open and the view's cell is
// on it, before the evening (eve under .7), no rain or storm over .2, the camera within 40. Every 60 to 100 s of that (the first after
// 20 s) a band 1.2 wide crosses the view along a heading near the wind (± .6), from 9 before the view to 9 past it. 110 butterflies
// enter over 12 s, each flying .85 to 1.15 a second along the band with its own side offset, .5 to 1.3 above the ground or the water
// (looking .7 ahead; 1.2 higher over a tree cell under it or up to 1.4 ahead), eased 4 a second, wobbling, turning and flapping
// (± .2 to 1.1 about z); they grow in over the first .8 and shrink over the last .8 of the 18 run. Drawn as a dark body and two
// wings (black edges, orange inside). The chronicle and a message on the first stream with over 40 in the air near the view (under
// 30). Nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Monarchs
    {
        public const string CHRON = "mnr386";       // «Над Дальней землёй пролетела стая бабочек-монархов»
        public const string SEEN_T = "Над лугом тянется река оранжевых бабочек-монархов";
        public const int N = 110;                   // MNR_N
        public const double RUN = 18, PITCH = -.15; // the band's length; the bodies' tilt about x
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> WindA = () => 0;        // wind.a
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Fly { public double S0, V, Off, H, Ph, W, Y, S = -1; }

        // MNR
        public string St = "off";
        public double T, Next = 20, MinClr = 9;
        public double Ux, Uz, Ax, Az;               // MNR.u (the heading), MNR.A (the band's start)
        public int Streams, MaxN;
        public bool Said;
        public readonly List<Fly> List = new List<Fly>();
        // drawn: NFly butterflies at At [x, y, z (warped), turn about y, size, flap]: the body turned YXZ (turn, PITCH, 0) and sized;
        // the right wing turned about z by the flap on the body, the left by minus the flap
        public int NFly;
        public readonly double[][] At = new double[N][];
        readonly LandShape land; readonly Lands lands;

        public Monarchs(LandShape land, Lands lands, int seed = 386)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) At[k] = new double[6];
        }

        // mnrHere(): the view's cell is on the Far land
        public bool Here()
        {
            int i = (int)Math.Floor(CamX()), j = (int)Math.Floor(CamZ());
            return land.Inb(i, j) && land.Region[land.Idx(i, j)] == 5;
        }

        // mnrOk()
        bool Ok() => lands.LandOpen(5) && Here() && (Eve != null ? Eve() : 0) < .7 && !((WetK != null ? WetK() : 0) > .2) && CamDist() < 40;

        // mnrTree(x, z)
        bool Tree(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            return land.Inb(i, j) && land.Obj[land.Idx(i, j)] == Flora.T_TREE;
        }

        double Lift => land.Canopy != null ? 1.75 : 1.2;       // over a tree; step U770: the drawn ones are higher

        // mnrGround(x, z)
        double Ground(double x, double z) => Math.Max(land.SampleY(x, z), WaterY());

        // mnrGo()
        public bool Go()
        {
            if (!lands.LandOpen(5)) return false;
            double a = WindA() + (Rand() - .5) * 1.2;
            Ux = Math.Sin(a); Uz = Math.Cos(a); Ax = CamX() - Ux * 9; Az = CamZ() - Uz * 9;
            St = "on"; T = 0; Streams++; List.Clear();
            for (int n = 0; n < N; n++)
            {
                var q = new Fly();
                q.S0 = -Rand() * 12; q.V = .85 + Rand() * .3; q.Off = (Rand() - .5) * 1.2; q.H = .5 + Rand() * .8; q.Ph = Rand() * 6.283; q.W = Rand() * 6.283;
                double x = Ax - Uz * q.Off, z = Az + Ux * q.Off;
                q.Y = Ground(x, z) + q.H + (Tree(x, z) ? Lift : 0);
                List.Add(q);
            }
            return true;
        }

        // updateMnr386(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (St == "off")
            {
                NFly = 0;
                if (Ok() && (Next -= d) <= 0) { Next = 60 + Rand() * 40; Go(); }
                return;
            }
            T += d;
            double m = ReducedMotion ? 0 : 1, hd = Math.Atan2(Ux, Uz);
            int n = 0, alive = 0;
            foreach (var q in List)
            {
                double s = q.S0 + q.V * T;
                q.S = s;
                if (s < 0 || s > RUN) continue;
                alive++;
                double wob = Math.Sin(T * 1.3 + q.Ph) * .25 * m, x = Ax + Ux * s - Uz * (q.Off + wob), z = Az + Uz * s + Ux * (q.Off + wob);
                double gy = Ground(x, z), gA = Ground(x + Ux * .7, z + Uz * .7);
                double tp = Tree(x, z) || Tree(x + Ux * .7, z + Uz * .7) || Tree(x + Ux * 1.4, z + Uz * 1.4) ? Lift : 0;
                double ty = Math.Max(gy, gA) + q.H + tp + .12 * Math.Sin(T * 2.1 + q.W) * m;
                q.Y += (ty - q.Y) * Math.Min(1, d * 4);
                MinClr = Math.Min(MinClr, q.Y - gy);
                double sc = 2.2 * Math.Min(1, Math.Min(s / .8, (RUN - s) / .8));
                var o = At[n++];
                o[0] = x + TerraMath.Wdx(x, z); o[1] = q.Y; o[2] = z + TerraMath.Wdz(x, z);
                o[3] = hd + .3 * Math.Sin(T * 1.7 + q.Ph) * m; o[4] = sc;
                o[5] = (.2 + .9 * Math.Abs(Math.Sin(T * 13 + q.Ph))) * (m != 0 ? 1 : .4);
            }
            MaxN = Math.Max(MaxN, alive);
            NFly = n;
            if (!Said && alive > 40 && CamDist() < 30)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.4f);
            }
            if (T > 4 && alive == 0) { St = "off"; List.Clear(); NFly = 0; }
        }
    }
}
