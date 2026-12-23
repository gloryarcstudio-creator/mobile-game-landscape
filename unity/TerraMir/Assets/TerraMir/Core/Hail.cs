// Hail in a summer thunderstorm (step U550), the prototype's updateHail104 (HL, hls, hlStart): once the storm is over .5, after 5 to
// 25 s, half the time a short hail falls (15 to 20 s; again only after the storm has died under .05). With the camera within 50, up
// to 75 stones a second (easing in over 2 s and out over 3) fall from 2.6 to 4.1 above the ground within 7.5 of the view (not on a
// building or a hidden cell) at 7 to 9 a second under gravity 9; on land they bounce twice (.3 then .18 of the speed, × .6 to 1.2)
// and lie, flattened to .8, for 30 to 42 s (half as long out of summer), shrinking over the last 12; on water they vanish. 320 stones
// in a ring. The first one goes in the chronicle with a message. The rattle is not ported (its random draws are kept). Looks only,
// nothing is saved. Stones are given as three.js matrices (16 numbers, column by column, prototype coordinates).
using System;

namespace TerraMir.Core
{
    public sealed class HailStone
    {
        public int St = -1, B;                        // -1 off, 0 falling, 1 lying; bounces (−1 on water)
        public double X, Y, Z, Vy, G, A, L = 1, R;
    }

    public sealed class Hail : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public const int N = 320;                     // HL_N
        public const string CHRON = "hail1";          // «Летняя гроза принесла град»
        public const string SAY = "Град! Градины прыгают по земле";
        public Func<double> Rand;                     // Math.random
        public Func<double> StormK;                   // stmK
        public Func<bool> Summer;                     // seasonNow === 1 (null: yes)
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 35, WaterY = () => .93;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public bool Reduced;                          // reducedMotion

        // HL
        public bool On, Tried;
        public double T, Dur, Wait = -1, Acc, Tick;
        public int Starts, Made, Live, Count;          // HL.n, HL.made, HL.live, hlM.count
        public readonly HailStone[] Stones = new HailStone[N];
        public readonly double[][] M = new double[N][];
        int next;                                     // hlI
        readonly LandShape land; readonly Lands lands;

        public Hail(LandShape land, Lands lands, int seed = 104)
        {
            this.land = land; this.lands = lands;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { Stones[k] = new HailStone(); M[k] = new double[16]; }
        }

        // hlStart
        public void Start(double sec = 0) { On = true; T = 0; Dur = sec > 0 ? sec : 15 + Rand() * 5; Starts++; }

        public void Update(double dt, double t)
        {
            double sk = StormK != null ? StormK() : 0;
            if (sk < .05) { Tried = false; Wait = -1; }
            else if (!On && !Tried && sk > .5)
            {
                if (Wait < 0) Wait = 5 + Rand() * 20;
                if ((Wait -= dt) <= 0) { Tried = true; if (Rand() < .5) Start(); }
            }
            if (On) { T += dt; if (T >= Dur) On = false; }
            bool near = CamDist() < 50; double env = On ? Math.Min(1, Math.Min(T / 2, (Dur - T) / 3)) : 0;
            if (env > 0 && near)
            {
                Acc += dt * 75 * env * (Reduced ? .4 : 1);
                while (Acc >= 1)
                {
                    Acc--;
                    double a = Rand() * 6.283, r = Math.Sqrt(Rand()) * 7.5, x = CamX() + Math.Cos(a) * r, z = CamZ() + Math.Sin(a) * r;
                    int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (land.Bld[c] != 0 || lands.Hidden(c)) continue;
                    next = (next + 1) % N; var p = Stones[next];
                    bool wet = land.Heights[c] < 2 && land.BridgeAt[c] == 0;
                    p.St = 0; p.X = x + TerraMath.Wdx(x, z); p.Z = z + TerraMath.Wdz(x, z); p.G = wet ? WaterY() : land.StandY(x, z) + .018;
                    p.Y = p.G + 2.6 + Rand() * 1.5; p.Vy = -7 - Rand() * 2; p.B = wet ? -1 : 0; p.A = 0; p.L = 30 + Rand() * 12; p.R = Rand() * 6.283; Made++;
                    if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke(SAY, 3f);
                }
                if ((Tick -= dt) <= 0)
                {
                    Tick = .035 + Rand() * .06;
                    this.Beep(1700 + Rand() * 1900, .03, .004 * env, "square");
                    if (Rand() < .3) this.Beep(600 + Rand() * 500, .05, .003 * env, "triangle");
                }
            }
            int n = 0, live = 0; bool summer = Summer == null || Summer();
            for (int k = 0; k < N; k++)
            {
                var p = Stones[k];
                if (p.St < 0) continue;
                if (p.St == 0)
                {
                    p.Vy -= 9 * dt; p.Y += p.Vy * dt;
                    if (p.Y <= p.G)
                    {
                        if (p.B < 0) { p.St = -1; continue; }
                        p.Y = p.G;
                        if (p.B < 2) { p.Vy = -p.Vy * (p.B != 0 ? .18 : .3) * (.6 + Rand() * .6); p.B++; if (p.Vy < .25) p.St = 1; }
                        else p.St = 1;
                    }
                }
                else { p.A += dt * (summer ? 1 : 1.5); if (p.A >= p.L) { p.St = -1; continue; } }
                double sc = p.St == 1 ? Math.Min(1, (p.L - p.A) / 12) : 1; live++;
                Put(M[n++], p.X, p.Y, p.Z, p.R, p.R * 1.7, sc, sc * (p.St == 1 ? .8 : 1), sc);
            }
            Live = live; Count = n;
        }

        // position, rotation (rx, ry, 0) in XYZ order, scale
        static void Put(double[] m, double px, double py, double pz, double rx, double ry, double sx, double sy, double sz)
        {
            double a = Math.Cos(rx), b = Math.Sin(rx), c = Math.Cos(ry), d = Math.Sin(ry);
            m[0] = c * sx; m[1] = b * d * sx; m[2] = -a * d * sx; m[3] = 0;
            m[4] = 0; m[5] = a * sy; m[6] = b * sy; m[7] = 0;
            m[8] = d * sz; m[9] = -b * c * sz; m[10] = a * c * sz; m[11] = 0;
            m[12] = px; m[13] = py; m[14] = pz; m[15] = 1;
        }
    }
}
