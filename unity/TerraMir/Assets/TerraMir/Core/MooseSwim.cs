// A moose swims across (step U206), the prototype's updateMooseSwim237 in summer: by day, not in heavy rain or a storm, with the
// camera within 44, a moose comes (150 s of such time in, then 240 to 360 s after each crossing; every 20 s while there is no place)
// to a crossing: a water point 1.5 to 8 from the view and on screen, a heading (eight tried) where the water runs 2 to 5 in all with
// free low land at .5, 1 and 1.5 past both edges; the best is side-on to the view, with trees near the banks, no buildings, about
// 3.5 long. It walks in from 1.5 before the near edge, sinks as it wades until only its back, head and antlers show, swims (.3 to
// .2 a second), climbs out, .55 past the far edge stops and shakes 2.2 s (rolling, throwing drops), walks on 1.6 past the edge and
// fades. Rings at its chest and behind it while it swims, near the view. The first swim near the view goes into the chronicle,
// with a message. Looks only: the splashes' sounds are not ported, nothing is saved. Positions are on the grid; the drawing adds
// the ground's warp (the drops have it already).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class MooseSwim : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public const string CHRON = "mooseswim1";   // «Лось впервые переплыл воду у поселения»
        public const string SWIM_T = "Лось переплывает воду: над водой только голова и рога";
        public const int DROPS = 60;                // LSW_P
        public const double SCALE = 1.3;
        public static readonly double[] HEAD = { 0, .53, .2 };            // ELK_PV: the neck's pivot
        public static readonly double[] TINT = { .72, .7, .68 };         // ELK_COL[0], linear: the coat times the parts' colours
        static readonly double[][] CROSS = { new double[] { 0, 0 }, new[] { .25, 0 }, new[] { -.25, 0 }, new[] { 0, .25 }, new[] { 0, -.25 } };
        static readonly double[] PAST = { .5, 1, 1.5 };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind)
        public Action<double, double> Ripple;       // ripple(x, z): a ring on the water
        public bool ReducedMotion;                  // reducedMotion: half speed, no roll or spray
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz, T, Fl; }

        // LSW
        public bool On, Shook, InW, Said;
        public string St = "off";                   // off, go, shake
        public double Cool = 150, X0, Z0, Dx, Dz = 1, L, S1, S2, S, W, K, Sh, Rp, Rb, Df, X, Z, Ry;
        public int N;
        public readonly List<Drop> P = new List<Drop>();
        // drawn: the moose (At: warped x, y, z, turn, roll, size, head pitch): turned then rolled (YXZ), sized; the head and the
        // antlers on it at the neck's pivot pitched; the drops (DropAt: x, y, z) stretched 1.6 up
        public bool Shown;
        public double[] At = new double[7];
        public readonly List<double[]> DropAt = new List<double[]>();
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public MooseSwim(LandShape land, Lands lands, Construction sites, int seed = 206)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // lswOk(): by day, not in heavy rain or a storm, the camera within 44 (summer, no ice, the meadow look)
        bool Ok() => (Eve != null ? Eve() : 0) < .6 && !((WetK != null ? WetK() : 0) > .3) && CamDist() < 44;

        // lswLand(x, z): free land, banks less than .7 above the sea
        bool Bank(double x, double z)
        {
            int c = Guide.CellAt(land, x, z);
            return !sites.WaterAt(c) && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.Obj[c] == 0 && land.Rock[c] == 0 && !lands.Hidden(c) && land.BridgeAt[c] == 0 && land.StairCell[c] == 0
                && land.StandY(x, z) - LandShape.WATER < .7;
        }

        // lswWet(x, z): water a quarter round, no bridge, out of the fog
        bool Wet(double x, double z)
        {
            foreach (var o in CROSS)
            {
                int c = Guide.CellAt(land, x + o[0], z + o[1]);
                if (!sites.WaterAt(c) || land.BridgeAt[c] != 0 || lands.Hidden(c)) return false;
            }
            return true;
        }

        // lswTrees(x, z, b): trees (or buildings) within two cells, up to 3
        int Trees(double x, double z, bool b)
        {
            int n = 0, i0 = (int)Math.Floor(x), j0 = (int)Math.Floor(z);
            for (int j = j0 - 2; j <= j0 + 2; j++)
                for (int i = i0 - 2; i <= i0 + 2; i++)
                    if (land.Inb(i, j) && (b ? land.Bld[land.Idx(i, j)] != 0 : land.Obj[land.Idx(i, j)] == Flora.T_TREE)) n++;
            return Math.Min(3, n);
        }

        // lswSpot(): x0, z0, dx, dz, s1, s2
        double[] Spot()
        {
            double ux0 = CamPX() - CamX(), uz0 = CamPZ() - CamZ(), ul = TerraMath.JsHypot(ux0, uz0);
            if (ul == 0) ul = 1;
            double u0 = ux0 / ul, u1 = uz0 / ul, bs = 0;
            double[] best = null;
            for (int q = 0; q < 80; q++)
            {
                double a = Rand() * 6.283, d = 1.5 + Rand() * 6.5, x = CamX() + Math.Sin(a) * d, z = CamZ() + Math.Cos(a) * d;
                if (!Wet(x, z)) continue;
                var v = Project != null ? Project(x + TerraMath.Wdx(x, z), LandShape.WATER, z + TerraMath.Wdz(x, z)) : new double[3];
                if (v[2] >= 1 || Math.Abs(v[0]) > .65 || Math.Abs(v[1]) > .6) continue;
                double h0 = Rand() * 6.283;
                for (int r = 0; r < 8; r++)
                {
                    double h = h0 + r * .785, dx = Math.Sin(h), dz = Math.Cos(h), f = 0, b = 0;
                    while (f < 7 && Wet(x + dx * (f + .25), z + dz * (f + .25))) f += .25;
                    while (b < 7 && Wet(x - dx * (b + .25), z - dz * (b + .25))) b += .25;
                    if (f + b < 2 || f + b > 5) continue;
                    bool ok = true;
                    foreach (double e in PAST)
                        if (!Bank(x + dx * (f + e), z + dz * (f + e)) || !Bank(x - dx * (b + e), z - dz * (b + e))) { ok = false; break; }
                    if (!ok) continue;
                    double sc = Math.Abs(dx * u0 + dz * u1) * 3 - (Trees(x + dx * (f + 1), z + dz * (f + 1), false) + Trees(x - dx * (b + 1), z - dz * (b + 1), false)) * .5
                        + (Trees(x + dx * (f + 1), z + dz * (f + 1), true) + Trees(x - dx * (b + 1), z - dz * (b + 1), true)) * .5 + Math.Abs(f + b - 3.5) * .3;
                    if (best == null || sc < bs) { bs = sc; best = new[] { x - dx * (b + 1.5), z - dz * (b + 1.5), dx, dz, 1.375, b + f + 1.625 }; }
                }
            }
            return best;
        }

        // lswStart()
        bool Start()
        {
            var p = Spot();
            if (p == null) return false;
            On = true; St = "go"; X0 = p[0]; Z0 = p[1]; Dx = p[2]; Dz = p[3]; S1 = p[4]; S2 = p[5]; L = S2 + 1.6;
            S = 0; W = 0; K = 0; Sh = 0; Shook = false; InW = false; Rp = 0; Rb = 0; Df = 0; Ry = Math.Atan2(Dx, Dz); X = X0; Z = Z0;
            N++;
            return true;
        }

        // updateMooseSwim237(dt, t), wy the water's height
        public void Update(double dt, double t, double wy)
        {
            DropAt.Clear();
            for (int q = P.Count - 1; q >= 0; q--)
            {
                var d = P[q];
                d.T += dt; d.Vy -= 3.5 * dt; d.X += d.Vx * dt; d.Z += d.Vz * dt; d.Y += d.Vy * dt;
                if (d.T > 1 || d.Y < d.Fl) { P.RemoveAt(q); continue; }
                DropAt.Add(new[] { d.X, d.Y, d.Z });
            }
            if (!On)
            {
                Shown = false;
                if (!Ok() || (Cool -= dt) > 0) return;
                Cool = Start() ? 240 + Rand() * 120 : 20;
                return;
            }
            double m = ReducedMotion ? .5 : 1, roll = 0;
            bool near = TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 12 && CamDist() < 38;
            if (St == "shake")
            {
                Sh += dt;
                double e = 1 - Sh / 2.2;
                roll = ReducedMotion ? 0 : Math.Sin(Sh * 16) * .2 * e;
                if (near && !ReducedMotion && (Df -= dt) <= 0 && e > .15)
                {
                    Df = .05;
                    for (int q = 0; q < 3 && P.Count < DROPS; q++)
                    {
                        double sd = Rand() < .5 ? 1 : -1, a = Ry + sd * Math.PI / 2 + (Rand() - .5) * .9, v = .5 + Rand() * .6, hgt = (.3 + Rand() * .4) * 1.3, gy = land.StandY(X, Z);
                        P.Add(new Drop { X = X + TerraMath.Wdx(X, Z) + Math.Sin(a) * .08, Y = gy + hgt, Z = Z + TerraMath.Wdz(X, Z) + Math.Cos(a) * .08, Vx = Math.Sin(a) * v, Vz = Math.Cos(a) * v, Vy = .4 + Rand() * .6, Fl = gy });
                    }
                }
                if (Sh >= 2.2) St = "go";
            }
            else
            {
                double sv = (.3 - .1 * W) * m;
                S += sv * dt;
                if (S >= L) { On = false; St = "off"; Shown = false; return; }
                if (!Shook && S >= S2 + .55) { Shook = true; St = "shake"; Sh = 0; if (near) this.Beep(220, .35, .006, "triangle", 160); }
            }
            X = X0 + Dx * S; Z = Z0 + Dz * S;
            double s = S, w = TerraMath.SStep(S1 - .05, S1 + .55, s) * (1 - TerraMath.SStep(S2 - .55, S2 + .05, s));
            W = w;
            K = Math.Min(1, Math.Min(s / .6, (L - s) / .6));
            int c = Guide.CellAt(land, X, Z);
            double g = sites.WaterAt(c) ? wy - .06 : land.StandY(X, Z);
            double y = g + (wy - .72 - g) * w + (w > .5 ? Math.Sin(t * 2.2 + N) * .012 : Math.Abs(Math.Sin(t * 4)) * .01 * (St == "go" ? 1 : 0));
            double wx = TerraMath.Wdx(X, Z), wz = TerraMath.Wdz(X, Z), hd = .25 - .6 * w + (St == "shake" ? .1 : 0);
            Shown = true;
            At = new[] { X + wx, y, Z + wz, Ry, roll, SCALE * Math.Max(.001, K), hd };
            bool inW = w > .25;
            if (inW != InW)
            {
                InW = inW;
                if (near) { Ripple?.Invoke(X + Dx * .3, Z + Dz * .3); this.Beep(300, .18, .007, "sine", 140); }
            }
            if (w > .4)
            {
                if ((Rp -= dt) <= 0) { Rp = .6; if (near) Ripple?.Invoke(X + Dx * .38, Z + Dz * .38); }
                if ((Rb -= dt) <= 0)
                {
                    Rb = 1.2;
                    if (near) foreach (double sd in new double[] { 1, -1 }) Ripple?.Invoke(X - Dx * .3 + Dz * .22 * sd, Z - Dz * .3 - Dx * .22 * sd);
                }
            }
            if (!Said && w > .6 && near)
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SWIM_T, 3.4f);
            }
        }
    }
}
