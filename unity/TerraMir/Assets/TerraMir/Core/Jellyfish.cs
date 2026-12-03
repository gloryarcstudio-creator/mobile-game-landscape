// Jellyfish (step U228), the prototype's updateJelly234, looks only: in summer, by day (eve under .65), with no storm over .3, not
// the snow look, the camera within 44: 60 s in (counted only while it may; 150 to 240 s after a bloom, 20 after a failed try) a
// bloom starts at a random sea point 2 to 8 from the view (the 3 × 3 cells round it water, away from the edge, open water, not a
// closed pond), on the screen: 5 to 7 jellies within 1.6 of it, each on such water and .45 apart (at least 4, 60 tries). Each
// jelly pulses every 1.4 to 2 s (a contraction over .3 of it: the bell squeezes, rises .012 and the arms stretch), swims .03 + .1
// × the contraction along a heading that wanders, and turns round (a random half turn and more) where the water ends or 3 from
// the bloom's centre; they sit .045 under the water. The bloom lasts 70 to 100 s and fades in and out over 2.5 s; it ends early
// when the view goes 14 away. Shown in full near the view the first time: the chronicle and a message (once). Nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Jellyfish
    {
        public const string CHRON = "jelly1";       // «У морского берега впервые проплыли медузы»
        public const string JELLY_T = "Под водой у берега плавают медузы";
        public const int MAX = 7;                   // MDZ_N
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // summer after .35 or early autumn, no winter
        public Func<bool> SnowLook = () => false;   // biome 'snow'
        public Func<double> Eve;                    // eve
        public Func<double> StormK;                 // weather.k while it storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Jelly { public double X, Z, H, Per, Ph, Sc; }
        // MDZ
        public bool On, Said;
        public double Cool = 60, K, Life, Cx, Cz;
        public int Visits;
        public readonly List<Jelly> L = new List<Jelly>();
        // drawn: NDrawn jellies: the bell at BellAt and the arms at ArmAt [x, y, z (warped), pitch, turn, roll (YXZ), size x, y, z]
        public int NDrawn;
        public readonly double[][] BellAt = new double[MAX][], ArmAt = new double[MAX][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Jellyfish(LandShape land, Lands lands, Construction sites, int seed = 228)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < MAX; k++) { BellAt[k] = new double[9]; ArmAt[k] = new double[9]; }
        }

        // mdzOk()
        bool Ok() => Season() && (Eve != null ? Eve() : 0) < .65 && !((StormK != null ? StormK() : 0) > .3) && !SnowLook() && CamDist() < 44;

        // mdzWet(x, z): dlpWet (the cell and the eight round it water out of the fog, away from the map's edge) and open water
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
            return sites.OpenWater(land.Idx(i, j));
        }

        // mdzStart()
        bool Start()
        {
            for (int q = 0; q < 60; q++)
            {
                double a = Rand() * 6.283, d = 2 + Rand() * 6, x = CamX() + Math.Sin(a) * d, z = CamZ() + Math.Cos(a) * d;
                if (!Wet(x, z)) continue;
                var v = Project(x, WaterY(), z);
                if (v[2] >= 1 || Math.Abs(v[0]) > .65 || Math.Abs(v[1]) > .6) continue;
                var list = new List<Jelly>(); int want = 5 + (int)Math.Floor(Rand() * 3);
                for (int r = 0; r < 40 && list.Count < want; r++)
                {
                    double b = Rand() * 6.283, e = Rand() * 1.6, jx = x + Math.Sin(b) * e, jz = z + Math.Cos(b) * e;
                    if (!Wet(jx, jz) || list.Exists(o => TerraMath.JsHypot(o.X - jx, o.Z - jz) < .45)) continue;
                    var J = new Jelly { X = jx, Z = jz };
                    J.H = Rand() * 6.283; J.Per = 1.4 + Rand() * .6; J.Ph = Rand() * 2; J.Sc = .8 + Rand() * .45;
                    list.Add(J);
                }
                if (list.Count < 4) continue;
                On = true; K = 0; Life = 70 + Rand() * 30; L.Clear(); L.AddRange(list); Cx = x; Cz = z;
                Visits++;
                return true;
            }
            return false;
        }

        // updateJelly234(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                NDrawn = 0;
                if (!Ok() || (Cool -= dt) > 0) return;
                Cool = Start() ? 150 + Rand() * 90 : 20;
                return;
            }
            Life -= dt;
            bool away = TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()) > 14 || CamDist() > 48;
            if (away || !Ok() && Life > 2.5) Life = Math.Min(Life, 2.5);
            K = Math.Min(Math.Min(1, K + dt / 2.5), Math.Max(0, Life / 2.5));
            if (Life <= 0) { On = false; NDrawn = 0; return; }
            if (!Said && K >= 1 && !away && CamDist() < 38)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(JELLY_T, 3.2f);
            }
            double WL = WaterY(), m = ReducedMotion ? .35 : 1;
            int n = 0;
            foreach (var J in L)
            {
                double u = ((t + J.Ph) % J.Per) / J.Per, con = u < .3 ? Math.Sin(u / .3 * Math.PI * .5) : Math.Cos((u - .3) / .7 * Math.PI * .5), sp = (.03 + .1 * (u < .3 ? 1 : 0) * con) * m * dt;
                J.H += (Math.Sin(t * .13 + J.Ph * 3) * .25) * dt;
                double nx = J.X + Math.Sin(J.H) * sp, nz = J.Z + Math.Cos(J.H) * sp;
                if (Wet(nx, nz) && TerraMath.JsHypot(nx - Cx, nz - Cz) < 3) { J.X = nx; J.Z = nz; } else J.H += Math.PI * (.6 + Rand() * .8);
                double c = con * m, sc = J.Sc * Math.Max(.001, K), x = J.X + TerraMath.Wdx(J.X, J.Z), z = J.Z + TerraMath.Wdz(J.X, J.Z), y = WL - .045 + .012 * c + Math.Sin(t * .7 + J.Ph) * .006;
                double rx = Math.Sin(t * .5 + J.Ph) * .12, rz = Math.Cos(t * .4 + J.Ph) * .1;
                var b = BellAt[n];
                b[0] = x; b[1] = y; b[2] = z; b[3] = rx; b[4] = J.H; b[5] = rz; b[6] = sc * (1 - .16 * c); b[7] = sc * (1 - .28 * c); b[8] = sc * (1 - .16 * c);
                var a = ArmAt[n];
                a[0] = x; a[1] = y - .004; a[2] = z; a[3] = rx + -.25 * c; a[4] = J.H; a[5] = rz; a[6] = sc * (1 - .25 * c); a[7] = sc * (1 + .25 * c); a[8] = sc * (1 - .25 * c);
                n++;
            }
            NDrawn = n;
        }
    }
}
