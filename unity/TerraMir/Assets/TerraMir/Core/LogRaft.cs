// The log raft (step U546), the prototype's updateRaft233: on calm dry days (the wind under .65, the evening under .55, no rain
// or storm over .2, no ice, the camera nearer than 44) every 200 to 320 s a raftsman poles a raft of five logs along a stretch
// of shallow water near the view: a point 1 to 7.5 from it, on screen, with land within 2.2 (the pole reaches the bottom); of
// eight headings, a line of 4.5 or more cells, the most side-on to the camera. The pole cycle is 2.4 s: plant (.4 s, the tip
// slides down, a ring and a splash), push (1.2 s, the pole tilts back, the man leans, the raft surges), recover (.8 s). It runs
// the line once at .18 + .32 × surge a second, growing in and out over .8 at the ends, with a wake ring every 1.4 s. The first
// time it passes near the view the chronicle notes it, with a message. Looks and sound only: nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class LogRaft : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U635
        public const string CHRON = "raft1";          // «По тихой воде впервые проплыл плот»
        public const string SAY = "По воде плывёт плот с плотогоном";

        public Func<double> Rand;                     // Math.random
        public Func<bool> Season;                     // summer, late spring or early autumn (null: yes)
        public Func<bool> Ice, SnowLook;              // iceReady(); biome === 'snow' (null: no)
        public Func<double> Eve, WetK;                // eve; weather.k in rain or a storm, else 0
        public Wind Wind = new Wind();
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 35, CamPX = () => 0, CamPZ = () => 30, WaterY = () => .93;
        public Func<double, double, double, double[]> Project;   // a point to the screen
        public Action<double, double> Ripple;
        public Action Splash;                         // the pole's plop (a tone)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public bool Reduced;                          // reducedMotion

        public bool On, Said;
        public double Cool = 90, X0, Z0, Dx, Dz = 1, L, S, K, U, Ry, X, Z, Wk;
        public int N, Pushes, Ph = -1;
        public bool Shown;                            // pltM.count
        public readonly double[] Raft = new double[16], Man = new double[16], Pole = new double[16];   // three.js matrices

        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public LogRaft(LandShape land, Lands lands, Construction sites, int seed = 233)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        public bool Ok() => (Season == null || Season()) && !(Ice != null && Ice()) && (Eve != null ? Eve() : 0) < .55 && !((WetK != null ? WetK() : 0) > .2)
                            && Wind.S < .65 && !(SnowLook != null && SnowLook()) && CamDist() < 44;

        int CellAt(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            return land.Inb(i, j) ? land.Idx(i, j) : -1;
        }

        static readonly double[][] CROSS = { new[] { 0.0, 0 }, new[] { .35, 0 }, new[] { -.35, 0 }, new[] { 0, .35 }, new[] { 0, -.35 } };

        // pltWet: the point and its ±.35 cross are water, not bridged or hidden
        public bool Wet(double x, double z)
        {
            foreach (var o in CROSS)
            {
                int c = CellAt(x + o[0], z + o[1]);
                if (c < 0 || !sites.WaterAt(c) || land.BridgeAt[c] != 0 || lands.Hidden(c)) return false;
            }
            return true;
        }

        // pltSpot
        bool Spot(out double x0, out double z0, out double sdx, out double sdz, out double sl)
        {
            x0 = z0 = sdx = sdz = sl = 0;
            double ux = CamPX() - CamX(), uz = CamPZ() - CamZ(), ul = TerraMath.JsHypot(ux, uz); if (ul == 0) ul = 1; ux /= ul; uz /= ul;
            bool found = false; double bestSc = 0;
            for (int q = 0; q < 70 && !found; q++)
            {
                double a = Rand() * 6.283, d = 1 + Rand() * 6.5, x = CamX() + Math.Sin(a) * d, z = CamZ() + Math.Cos(a) * d;
                if (!Wet(x, z)) continue;
                var v = Project != null ? Project(x + TerraMath.Wdx(x, z), WaterY(), z + TerraMath.Wdz(x, z)) : new double[] { 0, 0, 0 };
                if (v[2] >= 1 || Math.Abs(v[0]) > .6 || Math.Abs(v[1]) > .6) continue;
                double bank = 9;
                for (double r = .5; r <= 2.2 && bank > 8; r += .5)
                    for (int k = 0; k < 8; k++)
                    {
                        int c = CellAt(x + Math.Sin(k * .785) * r, z + Math.Cos(k * .785) * r);
                        if (c >= 0 && !sites.WaterAt(c) && land.Heights[c] >= 2) { bank = r; break; }
                    }
                if (bank > 8) continue;
                for (int r = 0; r < 8; r++)
                {
                    double h = r * .785, dx = Math.Sin(h), dz = Math.Cos(h), f = 0, bk = 0;
                    while (f < 6 && Wet(x + dx * (f + .5), z + dz * (f + .5))) f += .5;
                    while (bk < 6 && Wet(x - dx * (bk + .5), z - dz * (bk + .5))) bk += .5;
                    if (f + bk < 4.5) continue;
                    double sc = Math.Abs(dx * ux + dz * uz) * 3 - (f + bk) * .2 + bank * .5;
                    if (!found || sc < bestSc) { found = true; bestSc = sc; x0 = x - dx * bk; z0 = z - dz * bk; sdx = dx; sdz = dz; sl = f + bk; }
                }
            }
            return found;
        }

        // pltStart
        public bool Start()
        {
            if (!Spot(out double x0, out double z0, out double dx, out double dz, out double l)) return false;
            On = true; X0 = x0; Z0 = z0; Dx = dx; Dz = dz; L = l; S = 0; K = 0; U = 0; Ry = Math.Atan2(dx, dz); X = x0; Z = z0; Wk = 0; Ph = -1;
            N++;
            return true;
        }

        // Object3D.updateMatrix with Euler (rx, ry, rz, 'YXZ') and a uniform scale
        static void PutYXZ(double[] m, double px, double py, double pz, double rx, double ry, double rz, double s)
        {
            double a = Math.Cos(rx), b = Math.Sin(rx), c = Math.Cos(ry), d = Math.Sin(ry), e = Math.Cos(rz), f = Math.Sin(rz);
            double ce = c * e, cf = c * f, de = d * e, df = d * f;
            m[0] = (ce + df * b) * s; m[1] = a * f * s; m[2] = (cf * b - de) * s; m[3] = 0;
            m[4] = (de * b - cf) * s; m[5] = a * e * s; m[6] = (df + ce * b) * s; m[7] = 0;
            m[8] = a * d * s; m[9] = -b * s; m[10] = a * c * s; m[11] = 0;
            m[12] = px; m[13] = py; m[14] = pz; m[15] = 1;
        }
        // m × translate(x, y, z)
        static void Move(double[] m, double x, double y, double z) { for (int i = 0; i < 3; i++) m[12 + i] += m[i] * x + m[4 + i] * y + m[8 + i] * z; }
        // m × rotateX(a)
        static void TurnX(double[] m, double a)
        {
            double c = Math.Cos(a), s = Math.Sin(a);
            for (int i = 0; i < 3; i++) { double m1 = m[4 + i], m2 = m[8 + i]; m[4 + i] = m1 * c + m2 * s; m[8 + i] = m2 * c - m1 * s; }
        }

        public void Update(double dt, double t)
        {
            if (!On)
            {
                if (Shown) Shown = false;
                if (!Ok() || (Cool -= dt) > 0) return;
                Cool = Start() ? 200 + Rand() * 120 : 15;
                return;
            }
            double m = Reduced ? .5 : 1;
            bool near = TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 12 && CamDist() < 38 && !Reduced;
            U += dt; double u = U % 2.4; int cyc = (int)Math.Floor(U / 2.4);
            double surge = 0, th, d, lean;
            if (u < .4) { double k = TerraMath.SStep(0, .4, u); th = -.5 + .25 * k; d = .3 * (1 - k); lean = .05; }
            else if (u < 1.6) { double k = TerraMath.SStep(.4, 1.6, u); th = -.25 + .85 * k; d = 0; lean = .05 + .25 * Math.Sin(Math.PI * k); surge = Math.Sin(Math.PI * k); }
            else { double k = TerraMath.SStep(1.6, 2.4, u); th = .6 - 1.1 * k; d = .3 * Math.Sin(Math.PI * Math.Min(1, k * 1.6)); lean = .05 * k; }
            S += (.18 + .32 * surge * m) * dt;
            if (S >= L) { On = false; Shown = false; return; }
            X = X0 + Dx * S; Z = Z0 + Dz * S; K = Math.Min(1, Math.Min(S / .8, (L - S) / .8));
            if (!Said && K >= 1 && near) { Said = true; if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.2f); }
            double wl = WaterY(), bob = Reduced ? 0 : Math.Sin(t * 1.6 + N) * .008, wx = TerraMath.Wdx(X, Z), wz = TerraMath.Wdz(X, Z);
            PutYXZ(Raft, X + wx, wl - .012 + bob, Z + wz, Reduced ? 0 : Math.Sin(t * 1.1) * .015, Ry, Reduced ? 0 : Math.Sin(t * .9 + 1) * .02, Math.Max(.001, K));
            Array.Copy(Raft, Man, 16); Move(Man, -.02, .05, -.22); TurnX(Man, lean * m);
            Array.Copy(Raft, Pole, 16); Move(Pole, .13, .32, -.16); TurnX(Pole, th); Move(Pole, 0, d, 0);
            Shown = true;
            if (u >= .3 && cyc != Ph)
            {
                Ph = cyc; Pushes++;
                double px = Pole[12] - .36 * Pole[4], pz = Pole[14] - .36 * Pole[6];
                if (near) { Ripple?.Invoke(px - wx, pz - wz); Splash?.Invoke(); this.Beep(420, .05, .005, "sine", 260); }
            }
            if ((Wk += dt) > 1.4) { Wk = 0; if (near) Ripple?.Invoke(X - Dx * .45, Z - Dz * .45); }
        }
    }
}
