// Midge columns (step U214), the prototype's updateTlk296, from late spring to the start of autumn in the warm hour (eve .1 to
// .85), calm (wind under .6), dry (rain or storm under .1), with the camera within 44: 240 s in (each try 12 s apart; 10 to 15
// minutes after a visit) a column of 140 midges rises over open land 1.5 to 4 from the view point (sixty random tries) with no
// tree, bush, orchard, fruit tree or boulder in the 3 × 3 round it nor within 4 toward the camera, nothing tall toward the
// camera, on the screen. One clock over the states: rise (3 s: they lift out of the grass one after another), dance (9 s), gust
// (2.2 s: a breath of wind along the wind's way at the start carries them sideways and apart), reform (3 s: they gather back),
// dance2 (8 s), sink (3 s: they drop into the grass and fade). Each midge has its place in the column (radius .32, 1 to 2.3 up)
// and its own bob and sway; the column pumps and drifts. Drawn as dark specks and golden glints a couple of pixels across
// (larger when the camera is close), the glints stronger as the evening grows. The first dance near the view goes to the
// chronicle, with a message. Looks only: the whine is not ported (it still draws its chances close by), nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class Midges : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public const string CHRON = "tlk1";         // «Над травой впервые толклись мошки»
        public const string DANCE_T = "Над травой толкутся мошки";
        public const int N = 140;                   // TLK_N
        public static readonly string[] SEQ = { "rise", "dance", "gust", "reform", "dance2", "sink" };   // TLK_SEQ
        static readonly double[] DUR = { 3, 9, 2.2, 3, 8, 3 };
        public static readonly double[] T0 = new double[6];                        // TLK_T: each state's start on the clock
        static Midges() { double T = 0; for (int i = 0; i < 6; i++) { T0[i] = T; T += DUR[i]; } }
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> WindA = () => 0, WindS = () => 0;   // wind.a, wind.s
        public Func<bool> Season = () => true;      // summer, late spring or early autumn
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPY = () => 30, CamPZ = () => 1;   // camera.position (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Midge { public double A, R, Yb, Amp, F, Ph, Sw, Gx, Gz, Q, W, Sp, Sy; }

        // TLK
        public string St = "off";
        public int I = -1, Visits;
        public double Cool = 240, U, Dur = 1, Cx, Cz, Gy, Wa, Hum;
        public bool Said;
        public readonly Midge[] M = new Midge[N];
        // drawn: tlkPos (each midge's x, y, z on the page's grid, not warped) while Visible; the specks' and glints' opacities and
        // sizes in pixels (as the materials keep them)
        public readonly double[] Pos = new double[N * 3];
        public bool Visible;
        public double DotOpacity, GlintOpacity, DotSize = 2, GlintSize = 1.6;
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Midges(LandShape land, Lands lands, Construction sites, int seed = 214)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) M[k] = new Midge();
        }

        // tlkOk()
        bool Ok()
        {
            double eve = Eve != null ? Eve() : 0;
            return Season() && eve > .1 && eve < .85 && WindS() < .6 && !((WetK != null ? WetK() : 0) > .1) && CamDist() < 44;
        }

        // kdrLand(x, z, y0): free dry land (level 2 or more, no tree, boulder, orchard, fruit tree or arch) within .35 of y0
        bool Land(double x, double z, double y0)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j), o = land.Obj[c];
            return land.Heights[c] >= 2 && !sites.WaterAt(c) && land.Bld[c] == 0 && land.Rock[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !lands.Hidden(c)
                   && o != Flora.T_TREE && o != Flora.T_BOULDER && o != Flora.T_ORCHARD && o != Flora.T_FRUIT && o != Flora.T_ARCH && Math.Abs(land.Underfoot(x, z) - y0) < .35;
        }

        // gagSeen(x, z, ux, uz): nothing tall within 5 toward the camera
        bool Seen(double x, double z, double ux, double uz)
        {
            for (double st = .5; st <= 5.01; st += .5)
            {
                int q = Guide.CellAt(land, x + ux * st, z + uz * st), o = land.Obj[q];
                if (land.Bld[q] != 0 || o == Flora.T_TREE || o == Flora.T_BOULDER || o == Flora.T_ORCHARD || o == Flora.T_FRUIT || o == Flora.T_ARCH) return false;
            }
            return true;
        }

        // the page's tall(x, z): a tree, bush, orchard, fruit tree or boulder in that cell
        bool Tall(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int o = land.Obj[land.Idx(i, j)];
            return o == Flora.T_TREE || o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY || o == Flora.T_ORCHARD || o == Flora.T_FRUIT || o == Flora.T_BOULDER;
        }

        // the page's tree(x, z): something tall in the 3 × 3 round it or within 4 toward the camera
        bool Tree(double x, double z, double u0, double u1)
        {
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                    if (Tall(x + di, z + dj)) return true;
            for (int st = 1; st <= 4; st++)
                if (Tall(x + u0 * st, z + u1 * st)) return true;
            return false;
        }

        // tlkStart(false)
        bool Start()
        {
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double u0 = dx / l, u1 = dz / l;
            bool found = false; double bx = 0, bz = 0, by = 0;
            for (int q = 0; q < 60 && !found; q++)
            {
                double a = Rand() * 6.283, r = 1.5 + Rand() * 2.5, x = CamX() + Math.Sin(a) * r, z = CamZ() + Math.Cos(a) * r, y0 = land.Underfoot(x, z);
                if (!Land(x, z, y0) || Tree(x, z, u0, u1) || !Seen(x, z, u0, u1)) continue;
                var v = Project != null ? Project(x, y0 + 1.7, z) : new double[3];
                if (v[2] >= 1 || Math.Abs(v[0]) > .6 || Math.Abs(v[1]) > .55) continue;
                found = true; bx = x; bz = z; by = y0;
            }
            if (!found) return false;
            for (int k = 0; k < N; k++)
            {
                var m = M[k];
                double ga = Rand() * 6.283, gr = .25 + Rand() * .85;
                m.A = Rand() * 6.283; m.R = .32 * Math.Sqrt(Rand()); m.Yb = Rand() * 1.3; m.Amp = .06 + Rand() * .2; m.F = 2 + Rand() * 3; m.Ph = Rand() * 6.283; m.Sw = .2 + Rand() * .4;
                m.Gx = Math.Sin(ga) * gr; m.Gz = Math.Cos(ga) * gr; m.Q = Rand(); m.W = .6 + Rand() * .9; m.Sp = (Rand() - .5) * 1.2; m.Sy = (Rand() - .4) * .6;
            }
            Cx = bx; Cz = bz; Gy = by; Wa = WindA(); Said = false; Hum = 0; I = -1; Visits++;
            Next();
            return true;
        }

        // tlkNext()
        void Next()
        {
            I++;
            if (I >= SEQ.Length) { End(); return; }
            St = SEQ[I]; U = 0; Dur = DUR[I];
        }

        // tlkEnd()
        void End() { St = "off"; I = -1; Cool = 600 + Rand() * 300; Visible = false; }

        // tlkClock()
        public double Clock() => T0[Math.Max(0, I)] + U;

        // tlkAt(k, T, t): the column's place + bob + sway, blown aside in the gust, lifted from / dropped to the grass
        void At(int k, double T, double t, out double x, out double y, out double z)
        {
            var m = M[k];
            bool mo = !ReducedMotion;
            double cx = Cx + (mo ? .12 * Math.Sin(T * .37) : 0), cz = Cz + (mo ? .1 * Math.Cos(T * .29) : 0), cy = Gy + 1 + (mo ? .18 * Math.Sin(T * .8) : 0), a = m.A + (mo ? m.Sw * Math.Sin(T * .9 + m.Ph) : 0);
            x = cx + Math.Sin(a) * m.R + (mo ? .03 * Math.Sin(t * 17 + m.Ph) : 0);
            y = cy + m.Yb + (mo ? m.Amp * Math.Sin(T * m.F + m.Ph) + .035 * Math.Sin(t * 23 + m.Ph * 3) : 0);
            z = cz + Math.Cos(a) * m.R + (mo ? .03 * Math.Cos(t * 19 + m.Ph) : 0);
            double G0 = T0[2], lag = m.Q * .5, g = TerraMath.SStep(G0 + lag, G0 + .9 + lag, T) * (1 - TerraMath.SStep(G0 + 2.2 + lag * .6, G0 + 4.9 + lag * .6, T));
            if (g > 0)
            {
                double wx = Math.Sin(Wa), wz = Math.Cos(Wa), d = 1.3 * m.W * g;
                x += wx * d - wz * m.Sp * g; z += wz * d + wx * m.Sp * g; y += m.Sy * g;
            }
            double e = 1;
            if (T < T0[1]) e = TerraMath.SStep(m.Q * 1.6, m.Q * 1.6 + 1.3, T);
            else if (T >= T0[5]) e = 1 - TerraMath.SStep(T0[5] + m.Q * 1.4, T0[5] + m.Q * 1.4 + 1.5, T);
            if (e < 1)
            {
                double gx = Cx + m.Gx, gz = Cz + m.Gz, gy = Gy + .06;
                x = gx + (x - gx) * e; z = gz + (z - gz) * e; y = gy + (y - gy) * e + (mo ? Math.Sin(e * Math.PI) * .15 : 0);
            }
        }

        // updateTlk296(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                if ((Cool -= dt) <= 0) { Cool = 12; if (Ok() && Start()) Cool = 600; }
                return;
            }
            U += dt;
            if (U >= Dur) { Next(); if (St == "off") return; }
            double T = Clock();
            for (int k = 0; k < N; k++)
            {
                At(k, T, t, out double x, out double y, out double z);
                Pos[k * 3] = x; Pos[k * 3 + 1] = y; Pos[k * 3 + 2] = z;
            }
            double eve = Eve != null ? Eve() : 0;
            double fo = TerraMath.SStep(0, .8, T) * (1 - TerraMath.SStep(T0[5] + 1.8, T0[5] + 3, T)), gl = .35 + .55 * Math.Min(1, eve * 2.2);
            DotOpacity = .85 * fo; GlintOpacity = .7 * gl * fo; Visible = fo > .005;
            double d = TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()), ex = CamPX() - Cx, ey = CamPY() - (Gy + 1.7), ez = CamPZ() - Cz, cd = Math.Sqrt(ex * ex + ey * ey + ez * ez),
                   zk = Math.Max(0, Math.Min(1, (30 - cd) / 20));
            DotSize = 1.9 + .8 * zk; GlintSize = 1.5 + .6 * zk;
            if (d < 12 && CamDist() < 30 && !ReducedMotion && (St == "dance" || St == "dance2") && (Hum -= dt) <= 0) { Hum = 3 + Rand() * 3; this.Beep(610 + Rand() * 40, 1.4, .0035, "sine", 600 + Rand() * 30); }
            if (!Said && St == "dance" && U > 1 && d < 14 && CamDist() < 40)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(DANCE_T, 3.2f);
            }
        }
    }
}
