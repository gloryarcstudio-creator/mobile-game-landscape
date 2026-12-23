// The hot-air balloon (step U543), the prototype's updateBalloon96: on calm clear days (weather under .15, the evening under .4,
// the wind under .8) every 230 to 360 s a striped balloon sets off 17 upwind of the camera's target (give or take 3 to the
// side) and drifts with the wind (.38 + .12 × its strength a second) for 40, turning slowly with it; it keeps 6.8 above the
// land below (at least level 3), swaying .6 up and down, and every 5 to 10 s the burner roars 1.3 s and lifts it a little. It
// grows in over 3 s and shrinks away over the last 2. The first time it passes near the view the chronicle notes it, with a
// message. Looks and sound only: nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class Balloon : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public const string CHRON = "balloon1";       // «Над долиной пролетел пёстрый воздушный шар»
        public const string SAY = "Над долиной летит воздушный шар";
        public const int FLAME = 0xffb347;
        public const double FLAME_OPACITY = .92, SC = .8;

        public Func<double> Rand;                     // Math.random
        public Func<bool> Season;                     // not deep winter (null: yes)
        public Func<double> Eve, WeatherK;            // eve; weather.k
        public Wind Wind = new Wind();
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 35;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public bool Reduced;                          // reducedMotion

        public bool On;
        public double X, Y, Z, Dx, Dz, T, Cool = 90, Burn, Next = 3, Dist, Ry, Bump, K;
        public int N;
        public bool Shown, FlameOn;                   // blM.count, blFlameM.visible
        public readonly double[] M = new double[16];  // the balloon's three.js matrix
        public double Fx, Fy, Fz, Fs = 1;             // the flame: where, how big

        readonly LandShape land;

        public Balloon(LandShape land, int seed = 96)
        {
            this.land = land;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        double Ground(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            return LandShape.LevelY(land.Inb(i, j) ? Math.Max(3, land.Heights[land.Idx(i, j)]) : 3);
        }

        // blStart
        public bool Start()
        {
            double a = Wind.A, dx = Math.Sin(a), dz = Math.Cos(a), off = (Rand() - .5) * 6, back = 17;
            Dx = dx; Dz = dz;
            X = CamX() - dx * back + dz * off; Z = CamZ() - dz * back - dx * off; Y = Ground(X, Z) + 6.8;
            On = true; T = 0; Dist = 0; Bump = 0; Burn = 0; Next = 2 + Rand() * 3; Ry = Rand() * 6.28; N++; K = 0;
            return true;
        }

        public void Update(double dt, double t)
        {
            bool ok = (Season == null || Season()) && (WeatherK != null ? WeatherK() : 0) < .15 && (Eve != null ? Eve() : 0) < .4 && Wind.S < .8;
            if (!On)
            {
                if (ok && (Cool -= dt) <= 0) { Cool = 230 + Rand() * 130; Start(); }
                if (Shown) { Shown = false; FlameOn = false; }
                return;
            }
            T += dt;
            double sp = (.38 + Wind.S * .12) * (Reduced ? .7 : 1);
            X += Dx * sp * dt; Z += Dz * sp * dt; Dist += sp * dt;
            double wa = Math.Atan2(Dx, Dz), wb = wa + Math.Atan2(Math.Sin(Wind.A - wa), Math.Cos(Wind.A - wa)) * Math.Min(1, dt * .05);
            Dx = Math.Sin(wb); Dz = Math.Cos(wb);
            double goal = Ground(X, Z) + 6.8 + Math.Sin(T * .13) * .6;
            Y += (goal - Y) * Math.Min(1, dt * .25); Bump = Math.Max(0, Bump - dt * .06);
            if (Burn > 0) { Burn -= dt; Bump = Math.Min(.7, Bump + dt * .3); }
            else if ((Next -= dt) <= 0)
            {
                Next = 5 + Rand() * 5; Burn = 1.3;
                if (TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 22 && CamDist() < 60) { this.Beep(92, 1.1, .012, "sawtooth", 70); this.Beep(185, 1, .006, "triangle", 150, .05); }
            }
            K = Math.Min(1, Math.Min(T / 3, Math.Max(0, (40 - Dist) / 2))); Ry += dt * .04;
            double y = Y + Bump, rz = Reduced ? 0 : Math.Sin(T * .5) * .025, s = Math.Max(.001, K) * SC;
            // Object3D.updateMatrix with Euler (0, ry, rz, 'XYZ') and a uniform scale
            double c = Math.Cos(Ry), d = Math.Sin(Ry), e = Math.Cos(rz), f = Math.Sin(rz);
            M[0] = c * e * s; M[1] = f * s; M[2] = -e * d * s; M[3] = 0;
            M[4] = -c * f * s; M[5] = e * s; M[6] = f * d * s; M[7] = 0;
            M[8] = d * s; M[9] = 0; M[10] = c * s; M[11] = 0;
            M[12] = X; M[13] = y; M[14] = Z; M[15] = 1;
            Shown = true;
            FlameOn = Burn > 0 && K > .5;
            if (FlameOn) { Fx = X; Fy = y - 1.52 * SC; Fz = Z; Fs = SC * (Reduced ? 1 : .85 + Math.Sin(t * 23) * .2); }
            if (T > 4 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 12 && ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.2f);
            if (Dist >= 40) { On = false; Shown = false; FlameOn = false; }
        }
    }
}
