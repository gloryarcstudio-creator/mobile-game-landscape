// A whirlwind (step U538), the prototype's updateWhirl146 (VX, vxOk, vxSpawn): on windy days (wind over .5; summer or autumn in the
// prototype, no seasons in the game: any time), not in rain over .15 or a storm, before evening (eve under .6), not the snow look,
// the camera within 46, a dust column (leaves in autumn, sand in the sand look) starts 3 to 5 cells upwind of a land point within 5
// of the view centre and on screen, the line to it free of water, buildings, bridges, trees, orchards and boulders. It moves
// downwind at .6 + .6 of the wind with a wobble, follows the ground smoothly, lives 14 to 20 s (it fades in and out over 1.5 s) and
// dies within 1.2 s when the cell ahead is not free. 80 bits spiral up it (radius .07 + .33 h², leaning with the wind, each in one
// of six colours of its kind). Next one 60 to 120 s later, 15 s when there is no place. The first one near the view goes into the
// chronicle, with a message. Looks only: the hum and the faint cone are not ported, nothing is saved. The bits are given as
// three.js matrices (16 numbers, column by column, prototype coordinates).
using System;

namespace TerraMir.Core
{
    public sealed class WhirlBit
    {
        public double Th, H, W, V, J, Sz, Sp;
        public int C;
    }

    public sealed class Whirlwind : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public const int N = 80;                     // VX_N
        public const string CHRON = "whirl1";        // «Над долиной впервые пронёсся вихрь»
        public const string SAY_DUST = "Ветер закрутил вихрь из пыли", SAY_LEAVES = "Ветер закрутил вихрь из листьев";
        // vxCol: dust, autumn leaves, sand
        public static readonly int[][] COL =
        {
            new[] { 0xe6d8b0, 0xb39a6a, 0xf0e6c8, 0x8a7452, 0x7aa04a, 0xd2c08e },
            new[] { 0xd8862e, 0xc4502a, 0xe8b83a, 0x8a5a2c, 0xb7782c, 0xd9a441 },
            new[] { 0xe0c890, 0xd2b478, 0xc8a868, 0xb89a60, 0xe8d4a4, 0xd0b07a }
        };
        public Func<double> Rand;                    // Math.random
        public Func<bool> Season;                    // summer or autumn, winter under .2, not the snow look (null: yes)
        public Func<int> Kind;                       // 2 in the sand look, 1 in autumn, else 0 (null: 0)
        public Func<double> Eve, RainK;              // eve; weather.k while it rains, else 0
        public Func<bool> Storm;                     // a storm
        public Wind Wind = new Wind();
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double, double, double, double[]> Project;   // a point to the screen
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // VX
        public bool On, Said;
        public double X, Z, Y, A, Ph, Life, Age, K, Cool = 40;
        public int Count, Kd;                        // Count: VX.n, whirlwinds so far; Kd: VX.kind
        public readonly WhirlBit[] P = new WhirlBit[N];
        public readonly double[][] M = new double[N][];
        public int Shown;                            // vxM.count
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Whirlwind(LandShape land, Lands lands, Construction sites, int seed = 146)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int q = 0; q < N; q++) { P[q] = new WhirlBit(); M[q] = new double[16]; }
            Init();
        }

        // the bits as the prototype makes them when the page loads
        public void Init()
        {
            for (int q = 0; q < N; q++)
            {
                var p = P[q];
                p.Th = Rand() * 6.283; p.H = Rand(); p.W = 5 + Rand() * 4; p.V = .22 + Rand() * .22; p.J = Rand() * .05; p.C = q % 6; p.Sz = .9 + Rand() * .9; p.Sp = Rand() * 6;
            }
        }

        static double Hyp(double a, double b) => TerraMath.JsHypot(a, b);
        int CellAt(double x, double z) => Guide.CellAt(land, x, z);
        bool NearCam(int c) => Hyp(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;

        // vxOk()
        public bool Ok() => (Season == null || Season()) && Wind.S > .5 && !((RainK != null ? RainK() : 0) > .15) && !(Storm != null && Storm())
                            && (Eve != null ? Eve() : 0) < .6 && CamDist() < 46;

        // vxFree(c)
        bool Free(int c)
        {
            int o = land.Obj[c];
            return !sites.WaterAt(c) && !lands.Hidden(c) && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && o != Flora.T_BOULDER && o != Flora.T_TREE && o != Flora.T_ORCHARD;
        }

        // vxSpawn(any)
        public bool Spawn(bool any)
        {
            double dx = Math.Sin(Wind.A), dz = Math.Cos(Wind.A);
            for (int q = 0; q < 50; q++)
            {
                double ra = Rand() * 6.283, rd = Rand() * 5, mx = CamX() + Math.Sin(ra) * rd, mz = CamZ() + Math.Cos(ra) * rd, b = 3 + Rand() * 2, x = mx - dx * b, z = mz - dz * b;
                bool free = true;
                for (double u = 0; u <= b + 2 && free; u += .4)
                {
                    int i = (int)Math.Floor(x + dx * u), j = (int)Math.Floor(z + dz * u);
                    if (!land.Inb(i, j)) { free = false; break; }
                    free = Free(land.Idx(i, j));
                }
                if (!free) continue;
                if (!any && Project != null)
                {
                    var v = Project(mx, land.StandY(mx, mz), mz);
                    if (v[2] >= 1 || Math.Abs(v[0]) > .7 || Math.Abs(v[1]) > .65) continue;
                }
                On = true; X = x; Z = z; Y = land.StandY(x, z); A = Wind.A; Ph = Rand() * 6; Life = 14 + Rand() * 6; Age = 0; K = 0; Kd = Kind != null ? Kind() : 0;
                Count++;
                if (any || TerraMath.JsHypot(Math.Floor(x) + .5 - CamX(), Math.Floor(z) + .5 - CamZ()) < 12 && CamDist() < 40) this.Beep(95, 1.6, .004, "sawtooth", 70);
                return true;
            }
            return false;
        }

        // updateWhirl146(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                Shown = 0;
                if (Ok() && (Cool -= dt) <= 0) Cool = Spawn(false) ? 60 + Rand() * 60 : 15;
                return;
            }
            Age += dt; Life -= dt;
            if (Life <= 0) { On = false; Shown = 0; Cool = Math.Max(Cool, 60 + Rand() * 60); return; }
            K = Math.Min(1, Math.Min(Age / 1.5, Life / 1.5));
            A += Math.Atan2(Math.Sin(Wind.A - A), Math.Cos(Wind.A - A)) * Math.Min(1, dt * .3) + Math.Sin(t * .9 + Ph) * .35 * dt;
            double v = .6 + .6 * Wind.S, nx = X + Math.Sin(A) * v * dt, nz = Z + Math.Cos(A) * v * dt;
            int ai = (int)Math.Floor(nx + Math.Sin(A) * .4), aj = (int)Math.Floor(nz + Math.Cos(A) * .4);
            if (!land.Inb(ai, aj) || !Free(land.Idx(ai, aj))) Life = Math.Min(Life, 1.2);
            else { X = nx; Z = nz; }
            Y += (land.StandY(X, Z) - Y) * Math.Min(1, dt * 4);
            if (!Said && Age > 2 && NearCam(CellAt(X, Z)))
            {
                Said = true;
                if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke(Kd == 1 ? SAY_LEAVES : SAY_DUST, 3.2f);
            }
            double k = K, H = 1.3 * k, lx = Math.Sin(Wind.A) * .25, lz = Math.Cos(Wind.A) * .25, bx = X + TerraMath.Wdx(X, Z), bz = Z + TerraMath.Wdz(X, Z), sw = Math.Sin(t * 1.7 + Ph) * .04;
            int n = 0;
            foreach (var p in P)
            {
                p.Th += p.W * dt * (1.3 - p.H * .5); p.H += p.V * dt;
                if (p.H > 1) { p.H -= 1; p.Th = Rand() * 6.283; }
                double h = p.H, r = (.07 + .33 * h * h + p.J) * (.5 + .5 * k) + sw * h;
                double sc = p.Sz * (Kd == 1 ? 1 : .7) * Math.Min(1, k * 1.5) * (h > .9 ? (1 - h) * 10 : 1);
                // rotation (t·6 + sp, th, t·4.3 + 2 sp) in XYZ order
                double rx = t * 6 + p.Sp, rz = t * 4.3 + p.Sp * 2;
                double a = Math.Cos(rx), b = Math.Sin(rx), c = Math.Cos(p.Th), d = Math.Sin(p.Th), e = Math.Cos(rz), f = Math.Sin(rz);
                double ae = a * e, af = a * f, be = b * e, bf = b * f;
                var m = M[n++];
                m[0] = c * e * sc; m[1] = (af + be * d) * sc; m[2] = (bf - ae * d) * sc; m[3] = 0;
                m[4] = -c * f * sc; m[5] = (ae - bf * d) * sc; m[6] = (be + af * d) * sc; m[7] = 0;
                m[8] = d * sc; m[9] = -b * c * sc; m[10] = a * c * sc; m[11] = 0;
                m[12] = bx + Math.Sin(p.Th) * r + lx * h; m[13] = Y + .02 + h * H; m[14] = bz + Math.Cos(p.Th) * r + lz * h; m[15] = 1;
            }
            Shown = n;
        }
    }
}
