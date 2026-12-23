// The sun shower (step U248), the prototype's updateSunRain231, looks and sound only: in summer with the weather on and clear (now and
// coming), by day (eve under .45), the camera within 44. Every 240 to 420 s of such weather (the first try after 120 s) a shower comes
// half the time: 24 s, up over 3 s and down over the last 4 (cut to those 4 when the weather or the hour turns). 240 sunlit streaks
// (as many as its strength allows) fall 5 to 6.2 a second in a 7-cell box round the view, slanted with the wind; at the ground or the
// water they start again at the top; up to 6 ripple rings a second where they hit water. A soft patter of tiny high ticks near the
// view. When it ends, a rainbow in 70 % of showers if none is up and it is not evening. The chronicle and a message the first time.
// Nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class SunShower : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U635
        public const string CHRON = "sunrain1";     // «Впервые прошёл грибной дождь»
        public const string SEEN_T = "Грибной дождь: капли блестят на солнце";
        public const int N = 240;                   // GRD_N
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // summer (or late spring, early autumn), the weather on, not the snow or sand look
        public Func<bool> Clear = () => true;       // weather.cur and weather.kind both 'clear'
        public Func<double> Eve;                    // eve
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> WindA = () => 0, WindS = () => .5;   // wind.a, wind.s
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Action<double, double> Ripple;       // ripple(x, z)
        public Rainbow Rainbow;                     // rbT, startRainbow()
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Drop { public double X, Y, Z, V = 5.5; }

        // GRD
        public string St = "off";
        public double T, Dur = 24, K, Cool = 120, RipT;
        public int Count, Rip, Bows, Tones;   // GRD.n (showers), rip, bows; tones
        public bool Said;
        public readonly Drop[] Dr = new Drop[N];
        // drawn: NStreak streaks at StreakAt [x, y, z (warped)], all tilted Lean [about x, about z] (XYZ), size 1
        public int NStreak;
        public readonly double[][] StreakAt = new double[N][];
        public readonly double[] Lean = new double[2];
        readonly LandShape land; readonly Construction sites;

        public SunShower(LandShape land, Construction sites, int seed = 231)
        {
            this.land = land; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { Dr[k] = new Drop(); StreakAt[k] = new double[3]; }
        }

        // grdOk()
        bool Ok() => Season() && Clear() && (Eve != null ? Eve() : 0) < .45 && CamDist() < 44;

        // grdDrop(p, top): somewhere in the box, at the top (3.2 to 4.4 up) or anywhere below 4.4
        void Put(Drop p, bool top)
        {
            double x = CamX() + (Rand() * 2 - 1) * 7, z = CamZ() + (Rand() * 2 - 1) * 7;
            int c = Guide.CellAt(land, x, z);
            double gy = sites.WaterAt(c) ? WaterY() : land.StandY(x, z);
            p.X = x; p.Z = z; p.Y = gy + (top ? 3.2 + Rand() * 1.2 : Rand() * 4.4); p.V = 5 + Rand() * 1.2;
        }

        // grdStart()
        public void Start()
        {
            St = "on"; T = 0; Dur = 24; Count++;
            foreach (var p in Dr) Put(p, false);
        }

        // updateSunRain231(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                K = 0; NStreak = 0;
                if (!Ok()) return;
                if ((Cool -= dt) > 0) return;
                Cool = 240 + Rand() * 180;
                if (Rand() < .5) Start();
                return;
            }
            T += dt;
            if (!Ok() && T < Dur - 4) T = Dur - 4;
            K = Math.Min(1, T / 3) * Math.Min(1, Math.Max(0, (Dur - T) / 4));
            double eve = Eve != null ? Eve() : 0;
            if (T >= Dur)
            {
                St = "off"; NStreak = 0;
                if (Rainbow != null && !Rainbow.On && eve < .4 && Rand() < .7) { Rainbow.T = Rainbow.LEN; Rainbow.X = CamX(); Rainbow.Z = CamZ(); Bows++; }
                return;
            }
            if (!Said && K > .6 && CamDist() < 40)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
            }
            int n0 = (int)Math.Floor(N * K + .5);
            double wa = WindA(), ws = WindS(), sx = Math.Sin(wa) * ws * .6, sz = Math.Cos(wa) * ws * .6, wl = WaterY(), lean = Math.Atan2(TerraMath.JsHypot(sx, sz), 5.5);
            bool near = CamDist() < 38 && !ReducedMotion;
            RipT += dt;
            if (RipT > 1) { RipT = 0; Rip = 0; }
            Lean[0] = lean * Math.Cos(wa); Lean[1] = -lean * Math.Sin(wa);
            int n = 0;
            double cx = CamX(), cz = CamZ();
            for (int q = 0; q < n0; q++)
            {
                var p = Dr[q];
                p.Y -= p.V * dt; p.X += sx * dt; p.Z += sz * dt;
                int c = Guide.CellAt(land, p.X, p.Z);
                if (Math.Abs(p.X - cx) > 7.4 || Math.Abs(p.Z - cz) > 7.4) { Put(p, true); continue; }
                bool wet = sites.WaterAt(c);
                double gy = wet ? wl : land.StandY(p.X, p.Z);
                if (p.Y < gy)
                {
                    if (wet && Rip < 6 * K && Rand() < .25) { Rip++; Ripple?.Invoke(p.X, p.Z); }
                    Put(p, true);
                    continue;
                }
                var a = StreakAt[n++]; a[0] = p.X + TerraMath.Wdx(p.X, p.Z); a[1] = p.Y + .065; a[2] = p.Z + TerraMath.Wdz(p.X, p.Z);
            }
            NStreak = n;
            if (near && K > .2 && Rand() < dt * 14 * K) { this.Beep(2300 + Rand() * 1600, .012, .0012 + .001 * K, "sine", 1800 + Rand() * 600); Tones++; }
        }
    }
}
