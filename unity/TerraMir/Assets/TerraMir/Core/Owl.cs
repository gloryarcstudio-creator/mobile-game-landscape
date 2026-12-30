// The owl in the evening (step U159), the prototype's updateOwl: once the evening is past .5 (and not in heavy rain), an owl
// flies in from 14 away to the top of a grown tree within 9 × 8 of where the camera looks. It sits there turning its head,
// now and then glancing right round, and hoots every 7..15 s (the first hoot goes into the chronicle; the sound is the
// prototype's, which the port has not). After 18..40 s it flies on to another tree near it; when its tree is felled it flies
// on at once; when the evening ends or the rain comes it flies away. Its wings beat as it flies; its eyes shine (unlit).
// Looks only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Owl : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const string CHRON = "owl1";      // «Вечером на дереве впервые заухала сова»
        public const double SCALE = 1.3;
        public Func<double> Rand;                // Math.random
        public Func<double> Eve;                 // eve
        public Func<double> RainK;               // weather.k while it rains, else 0
        public Func<double> CamX, CamZ;          // cam.tx, cam.tz
        public Func<string, bool> ChronOnce;
        public string St = "off";                // off, fly, sit
        public int C = -1;                       // its tree (-1: flying away)
        public double X, Y, Z, Fx, Fy, Fz, Tx, Ty, Tz, U, T, Hoot = 5, Yaw;
        public int Hoots;                        // owlHoots
        public bool Shown;                       // owlMesh.count
        public double Pitch, Look, Sx;           // this frame's rotation (x, then y in YXZ order) and the body's scale x
        public double Tilt, Wing, Reach = 1;     // step U1168: nose up, the right wing's angle (up), how far the wings are spread: Runtime/HenView draws a flying owl with them
        readonly LandShape land; readonly Lands lands; readonly Folk folk;
        readonly List<int> L = new List<int>();

        public Owl(LandShape land, Lands lands, Folk folk, int seed = 159)
        {
            this.land = land; this.lands = lands; this.folk = folk;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        double Grown(int c) => folk.GrowS != null && folk.GrowS[c] != 0 ? folk.GrowS[c] : 1;   // growS[c] || 1

        // treeTop(c): the top of the tree in cell c (with the wind's sway)
        public double[] TreeTop(int c)
        {
            int i = c % land.W, j = c / land.W;
            double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1), r3 = TerraMath.Hash(i + 13, j + 29);
            double x = land.StandX(i, j, r1), z = land.StandZ(i, j, r2), sc = (.85 + r3 * .4) * Grown(c);
            return new[] { x + TerraMath.Wdx(x, z), land.Treetop(c, sc), z + TerraMath.Wdz(x, z) };
        }

        // step U1180: a fir's top is thin air between needles: whoever sits on it sits a little lower than on a round crown
        public double Upon(int c, double high) => land.Needles(c) ? high - .10 : high;

        // owlTree(near): a grown tree out of the fog within 9 × 8 of near, not the one it is on (-1 when none)
        public int Tree(double nx, double nz)
        {
            int ci = (int)Math.Floor(nx), cj = (int)Math.Floor(nz);
            L.Clear();
            for (int j = cj - 8; j <= cj + 8; j++)
                for (int i = ci - 9; i <= ci + 9; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (land.Obj[c] == Flora.T_TREE && Grown(c) > .85 && !lands.Hidden(c) && c != C) L.Add(c);
                }
            return L.Count > 0 ? L[(int)Math.Floor(Rand() * L.Count)] : -1;
        }

        // owlFly(to): off to tree to, or away (to = -1) 14 from where the camera looks and 7 up
        void Fly(int to, double camX, double camZ)
        {
            Fx = X; Fy = Y; Fz = Z;
            if (to >= 0) { var p = TreeTop(to); Tx = p[0]; Ty = p[1]; Tz = p[2]; }
            else { double a = Rand() * 6.28; Tx = camX + Math.Sin(a) * 14; Ty = 7; Tz = camZ + Math.Cos(a) * 14; }
            C = to; St = "fly"; U = 0; Yaw = Math.Atan2(Tx - Fx, Tz - Fz);
        }

        // step U1168: how it holds itself in flight: strong beats as it leaves, a few beats and a glide on the way, upright with the wings held high and forward before it sits down
        void Beat(double t, out double tilt, out double wing, out double reach)
        {
            double u = Math.Min(1, U), slope = (6 * u * (1 - u)), dx = Tx - Fx, dz = Tz - Fz, d = Math.Sqrt(dx * dx + dz * dz), along = Math.Max(.4, slope * d), climb = slope * (Ty - Fy) + Math.PI * Math.Cos(Math.PI * u) * Math.Min(1.2, (d + Math.Abs(Ty - Fy)) * .15);
            double start = Step(.16, 0, u), end = C >= 0 ? Step(.84, .97, u) : 0, glide = Step(.15, .55, Math.Sin(t * 1.15)) * (1 - start) * (1 - end);
            tilt = Math.Max(-.45, Math.Min(.45, Math.Atan2(climb, along) * .7)) * (1 - end) + .95 * end;
            wing = Flap(t, glide, out reach) * (1 - .35 * end) + .30 * end;
        }
        static double Step(double a, double b, double x) { x = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return x * x * (3 - 2 * x); }
        // a beat: down fast, up more slowly with the wings a little drawn in; glide 1: held out still, a little above the back
        public static double Flap(double t, double glide, out double reach)
        {
            double w = t * 11, s = Math.Sin(w + .45 * Math.Sin(w)), up = Math.Max(0, Math.Cos(w)); reach = 1 - .16 * up * (1 - glide); return (.08 + .72 * s) * (1 - glide) + (.13 + .03 * Math.Sin(t * 2.3)) * glide;
        }

        // updateOwl(dt, t)
        public void Update(double dt, double t)
        {
            double cx = CamX != null ? CamX() : 0, cz = CamZ != null ? CamZ() : 0;
            bool want = (Eve != null ? Eve() : 0) > .5 && !((RainK != null ? RainK() : 0) > .5);
            if (St == "off")
            {
                if (!want) return;
                int c = Tree(cx, cz);
                if (c < 0) return;
                double a = Rand() * 6.28;
                X = cx + Math.Sin(a) * 14; Y = 7; Z = cz + Math.Cos(a) * 14;
                Fly(c, cx, cz);
            }
            if (St == "sit")
            {
                if (land.Obj[C] != Flora.T_TREE || lands.Hidden(C)) Fly(Tree(X, Z), cx, cz);
                else if (!want) Fly(-1, cx, cz);
                else if ((T -= dt) <= 0)
                {
                    int c = Tree(X, Z);
                    if (c >= 0) Fly(c, cx, cz); else T = 10;
                }
                else if ((Hoot -= dt) <= 0) { Hoot = 7 + Rand() * 8; Hoots++; this.Beep(392, .28, .016, "sine", 370); this.Beep(370, .42, .016, "sine", 350, .38); ChronOnce?.Invoke(CHRON); }
            }
            double flap = 1, pitch = 0;
            if (St == "fly")
            {
                double dx = Tx - Fx, dz = Tz - Fz, d = Math.Sqrt(dx * dx + dz * dz) + Math.Abs(Ty - Fy);
                U += dt * 2.2 / Math.Max(1, d);
                double u = Math.Min(1, U), e = u * u * (3 - 2 * u);
                X = Fx + (Tx - Fx) * e; Z = Fz + (Tz - Fz) * e; Y = Fy + (Ty - Fy) * e + Math.Sin(Math.PI * u) * Math.Min(1.2, d * .15);
                flap = .35 + .65 * Math.Abs(Math.Sin(t * 9)); pitch = .25;
                if (u >= 1)
                {
                    if (C >= 0) { St = "sit"; T = 18 + Rand() * 22; Hoot = 2 + Rand() * 3; }
                    else { St = "off"; Shown = false; return; }
                }
            }
            if (St == "fly") Beat(t, out Tilt, out Wing, out Reach);
            Look = St == "sit" ? Yaw + Math.Sin(t * .35) * .9 + (Math.Sin(t * .13) > .92 ? 2.4 : 0) : Yaw;
            Pitch = pitch; Sx = (St == "fly" ? flap * 1.6 : 1) * SCALE; Shown = true;
        }
    }
}
