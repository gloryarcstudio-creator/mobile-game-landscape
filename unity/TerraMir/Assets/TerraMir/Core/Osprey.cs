// The osprey (step U199), the prototype's updateOsprey283 in summer: by day, not in rain or a storm, with the camera within 50,
// an osprey comes (150 s in, then 7 to 11 minutes after each visit; every 30 s while there is no place) to open water within 10
// of the view: a disc of radius 2.4 all water, nothing tall toward the camera, away from the swans and the terns. Every pose is
// a function of the state and its clock: it glides in from 8 behind (3 s), circles at 1.9 and calls (7 s), hovers lower with
// fast beats, the head down (1.6 s), stoops with its wings swept back and its feet thrust forward (.7 s), hits the water with
// its wings raised (a splash and a ring, .6 s), lifts off with heavy beats and a fish (1.6 s), shakes the water off in the air
// (.5 s) and carries the fish away from the camera, head first (5 s). It leaves when the water goes. The first catch near the
// view goes into the chronicle, with a message. Looks only: its calls and the splash are not ported, nothing is saved.
// Positions are on the grid; the drawing adds the ground's warp (wdx, wdz).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Osprey : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public Action<double, double, double, double, double> Rustle { get; set; }
        public const string CHRON = "osp1";         // «Над водой впервые ловила рыбу скопа»
        public const string CATCH_T = "Скопа выхватила рыбу из воды";
        public const double SCALE = 1.25;           // OSP_SC
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, bool> Crowded;  // swans within 3 or the terns within 4 of (x, z) (grebes, goldeneyes, pelicans and the waterspout are not ported)
        public Action<double, double> Ripple;       // ripple(x, z): a ring on the water
        public bool ReducedMotion;                  // reducedMotion: set wings, no rolls, no drops
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // a drop off the splash or the shake
        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz, T; }
        // the bird's pose (ospPose)
        public sealed class Pose { public double X, Y, Z, Yaw, Pitch, Roll, Flap, Fold, Up, Feet, Fish; }

        // OSP
        public string St = "off";                   // off, in, circle, hover, stoop, splash, lift, shake, carry
        public double Cool = 150, U, Dur = 1, Cx, Cz, Ux, Uz = 1, Th0;
        public int Dir = 1, N;
        public bool Said, Called, Spl, Shk;
        public readonly List<Drop> Sp = new List<Drop>();
        // drawn: the bird (P, at the warped place: the turn, roll, pitch: Ry·Rz·Rx, 1.25); its wings at (±.03, .014, .02), turned (π
        // for the left one) + swept back, raised about z, narrowed when swept; the feet at (0, -.02, .02 + .05 × feet) swung -1.2 ×
        // feet about x while out or with a fish; the fish at (0, -.07, .01); the drops at their places, scaled
        public bool Shown;
        public Pose P = new Pose();
        public double Px, Pz;                       // the bird's warped place
        public readonly List<double[]> DropAt = new List<double[]>();   // x, y, z, scale
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Osprey(LandShape land, Lands lands, Construction sites, int seed = 199)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // ospOk(): by day, not in rain or a storm, the camera within 50 (summer, not the snow look)
        bool Ok() => (Eve != null ? Eve() : 0) < .65 && !((WetK != null ? WetK() : 0) > .2) && CamDist() < 50;

        // gagWet(x, z)
        bool Wet(double x, double z)
        {
            int c = Guide.CellAt(land, x, z);
            return sites.Navigable(c) && !lands.Hidden(c);
        }

        // gagSeen(x, z, ux, uz)
        bool Seen(double x, double z, double ux, double uz)
        {
            for (double st = .5; st <= 5.01; st += .5)
            {
                int q = Guide.CellAt(land, x + ux * st, z + uz * st), o = land.Obj[q];
                if (land.Bld[q] != 0 || o == Flora.T_TREE || o == Flora.T_BOULDER || o == Flora.T_ORCHARD || o == Flora.T_FRUIT || o == Flora.T_ARCH) return false;
            }
            return true;
        }

        // nearCam(c)
        bool NearCam(int c) => TerraMath.JsHypot(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;

        // ospSite()
        double[] Site()
        {
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double u0 = dx / l, u1 = dz / l, bk = 1e9;
            double[] best = null;
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            for (int j = cj - 10; j <= cj + 10; j++)
                for (int i = ci - 10; i <= ci + 10; i++)
                {
                    if (!land.Inb(i, j) || !sites.Navigable(land.Idx(i, j))) continue;
                    double x = i + .5, z = j + .5, d = TerraMath.JsHypot(x - CamX(), z - CamZ());
                    if (d > 10) continue;
                    bool ok = Wet(x, z);
                    foreach (double r in new[] { .8, 1.6, 2.4 })
                        for (int a = 0; a < 12 && ok; a++)
                            if (!Wet(x + Math.Cos(a * .524) * r, z + Math.Sin(a * .524) * r)) ok = false;
                    if (!ok || !Seen(x, z, u0, u1)) continue;
                    if (Crowded != null && Crowded(x, z)) continue;
                    double k = d + TerraMath.Hash(i + 9, j + 61) * 1.5;
                    if (k < bk) { bk = k; best = new[] { x, z, u0, u1 }; }
                }
            return best;
        }

        void Set(string st, double dur) { St = st; U = 0; Dur = dur; }

        // ospStart()
        bool Start()
        {
            var p = Site();
            if (p == null) return false;
            Cx = p[0]; Cz = p[1]; Ux = p[2]; Uz = p[3]; Dir = Rand() < .5 ? 1 : -1; Th0 = Math.Atan2(-Uz, -Ux); N++; Said = false; Sp.Clear(); Called = false;
            Set("in", 3);
            return true;
        }

        // ospEnd()
        void End() { St = "off"; Cool = 420 + Rand() * 240; Shown = false; }

        // ospCirc(th)
        double[] Circ(double th) => new[] { Cx + Math.Cos(th) * 1.2, Cz + Math.Sin(th) * 1.2 };

        // gmkTurn(a, b, k)
        static double Turn(double a, double b, double k)
        {
            double d = b - a;
            d = Math.Atan2(Math.Sin(d), Math.Cos(d));
            return a + d * k;
        }

        // ospPose(st, u, t): the bird for the state at its clock
        public Pose PoseAt(string st, double u, double t, double wl)
        {
            bool m = !ReducedMotion;
            int D = Dir;
            double w = .5, th1 = Th0 + D * w * 7;
            var C1 = Circ(th1);
            double yaw1 = Math.Atan2(-Math.Sin(th1) * D, Math.Cos(th1) * D), fx = Math.Sin(yaw1), fz = Math.Cos(yaw1);
            double[] H = { C1[0], wl + 1.5, C1[1] }, Pw = { C1[0] + fx * .45, wl - .02, C1[1] + fz * .45 };
            double[] L = { Pw[0] + fx * 1.1, wl + 1.1, Pw[2] + fz * 1.1 };
            double[] S = { L[0] + fx * .35, wl + 1.18, L[2] + fz * .35 };
            var o = new Pose { Yaw = yaw1 };
            double glide = m ? .12 * Math.Sin(t * 1.3) : .1;
            Func<double, double, double> beat = (f, a) => m ? a * Math.Sin(t * f) : a * .3;
            if (st == "in")
            {
                double th0 = Th0;
                var C0 = Circ(th0);
                double[] F = { C0[0] + Ux * 8, wl + 2.4, C0[1] + Uz * 8 };
                double k = TerraMath.SStep(0, 1, Math.Min(1, u / 3));
                o.X = F[0] + (C0[0] - F[0]) * k; o.Y = F[1] + (wl + 1.9 - F[1]) * k; o.Z = F[2] + (C0[1] - F[2]) * k; o.Yaw = Math.Atan2(C0[0] - F[0], C0[1] - F[2]);
                o.Flap = u < 1.2 ? beat(9, .5) : glide; o.Roll = 0;
                return o;
            }
            if (st == "circle")
            {
                double th = Th0 + D * w * u;
                var C = Circ(th);
                o.X = C[0]; o.Z = C[1]; o.Y = wl + 1.9 + (m ? .05 * Math.Sin(u * 1.1) : 0); o.Yaw = Math.Atan2(-Math.Sin(th) * D, Math.Cos(th) * D); o.Roll = -.35 * D;
                o.Flap = Math.Floor(u / 2.3) % 2 != 0 ? beat(8, .45) : glide;
                return o;
            }
            if (st == "hover")
            {
                double k = TerraMath.SStep(0, 1, u / 1.6);
                o.X = H[0]; o.Z = H[2]; o.Y = wl + 1.9 + (1.5 - 1.9) * k + (m ? .02 * Math.Sin(t * 11) : 0); o.Pitch = .35 * k; o.Flap = beat(19, .7);
                o.Roll = -.35 * D * (1 - TerraMath.SStep(0, .3, u / 1.6));
                return o;
            }
            if (st == "stoop")
            {
                double k = u / .7, q = k * k;
                o.X = H[0] + (Pw[0] - H[0]) * q; o.Z = H[2] + (Pw[2] - H[2]) * q; o.Y = H[1] + (Pw[1] + .06 - H[1]) * q;
                o.Pitch = .35 + 1.05 * TerraMath.SStep(0, .35, k) - .9 * TerraMath.SStep(.7, 1, k);
                o.Fold = TerraMath.SStep(0, .3, k) * (1 - TerraMath.SStep(.75, 1, k) * .6); o.Up = TerraMath.SStep(.75, 1, k) * .6; o.Feet = TerraMath.SStep(.6, .95, k);
                return o;
            }
            if (st == "splash")
            {
                double k = u / .6;
                o.X = Pw[0]; o.Z = Pw[2]; o.Y = wl + .03 + .02 * Math.Sin(k * Math.PI * 2); o.Pitch = -.35; o.Up = .9; o.Flap = beat(6, .15); o.Feet = 1; o.Fish = k > .5 ? 1 : 0;
                return o;
            }
            if (st == "lift")
            {
                double k = TerraMath.SStep(0, 1, u / 1.6);
                o.X = Pw[0] + (L[0] - Pw[0]) * k; o.Z = Pw[2] + (L[2] - Pw[2]) * k; o.Y = wl + .03 + (L[1] - wl - .03) * k; o.Pitch = -.35 * (1 - k); o.Flap = beat(13, .85);
                o.Feet = 1 - TerraMath.SStep(.3, 1, u / 1.6) * .6; o.Fish = 1;
                return o;
            }
            if (st == "shake")
            {
                double k = u / .5;
                o.X = L[0] + (S[0] - L[0]) * k; o.Z = L[2] + (S[2] - L[2]) * k; o.Y = L[1] + (S[1] - L[1]) * k; o.Roll = m ? .45 * Math.Sin(k * Math.PI * 6) * (1 - k) : 0;
                o.Flap = glide; o.Fold = .4 * Math.Sin(Math.PI * k); o.Feet = .4; o.Fish = 1;
                return o;
            }
            double kc = TerraMath.SStep(0, 1, u / 5);
            double[] E = { S[0] - Ux * 9 + fx * 2, wl + 3.2, S[2] - Uz * 9 + fz * 2 };
            o.X = S[0] + (E[0] - S[0]) * kc; o.Y = S[1] + (E[1] - S[1]) * kc; o.Z = S[2] + (E[2] - S[2]) * kc;
            o.Yaw = Turn(yaw1, Math.Atan2(E[0] - S[0], E[2] - S[2]), TerraMath.SStep(0, .3, u / 5)); o.Flap = beat(9, .55); o.Feet = .4; o.Fish = 1;
            return o;
        }

        static readonly Dictionary<string, KeyValuePair<string, double>> NX = new Dictionary<string, KeyValuePair<string, double>>
        {
            { "in", new KeyValuePair<string, double>("circle", 7) }, { "circle", new KeyValuePair<string, double>("hover", 1.6) },
            { "hover", new KeyValuePair<string, double>("stoop", .7) }, { "stoop", new KeyValuePair<string, double>("splash", .6) },
            { "splash", new KeyValuePair<string, double>("lift", 1.6) }, { "lift", new KeyValuePair<string, double>("shake", .5) },
            { "shake", new KeyValuePair<string, double>("carry", 5) }
        };

        // updateOsprey283(dt, t), wy the water's height
        public void Update(double dt, double t, double wy)
        {
            for (int q = Sp.Count - 1; q >= 0; q--)
            {
                var d = Sp[q];
                d.T += dt; d.Vy -= 3.2 * dt; d.X += d.Vx * dt; d.Z += d.Vz * dt; d.Y += d.Vy * dt;
                if (d.T > .8 || d.Y < wy - .01) Sp.RemoveAt(q);
            }
            DropAt.Clear();
            foreach (var d in Sp) DropAt.Add(new[] { d.X, d.Y, d.Z, 1 - d.T / .9 });
            if (St == "off")
            {
                Shown = false;
                if ((Cool -= dt) <= 0) { Cool = 30; if (Ok() && Start()) Cool = 420; }
                return;
            }
            if (!Wet(Cx, Cz) && St != "carry") { End(); return; }
            U += dt;
            if (U >= Dur)
            {
                if (St == "carry") { End(); return; }
                var nx = NX[St];
                Set(nx.Key, nx.Value);
            }
            string st = St;
            double u = U;
            bool m = !ReducedMotion, near = TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()) < 13 && CamDist() < 42;
            var p = PoseAt(st, u, t, wy);
            double px = p.X + TerraMath.Wdx(p.X, p.Z), pz = p.Z + TerraMath.Wdz(p.X, p.Z);
            if (st == "circle" && !Called && u > .5) { Called = true; if (near) for (int q = 0; q < 4; q++) this.Beep(1900 - q * 40, .09, .008, "sine", 1500, q * .17); }   // ospCall()
            if (st == "stoop") Spl = false;
            if (st == "splash" && !Spl)
            {
                Spl = true;
                Ripple?.Invoke(p.X, p.Z); if (near) { this.Hiss(1200, 300, .3, .035, .8); this.Beep(300, .12, .02, "sine", 110); }
                if (m)
                    for (int q = 0; q < 12 && Sp.Count < 30; q++)
                    {
                        double a = Rand() * 6.283, r = .2 + Rand() * .4, vy = .7 + Rand() * .6;
                        Sp.Add(new Drop { X = px, Y = wy + .03, Z = pz, Vx = Math.Sin(a) * r, Vz = Math.Cos(a) * r, Vy = vy });
                    }
            }
            if (st == "lift" && m && Rand() < dt * 10 && Sp.Count < 30)
            {
                double vx = (Rand() - .5) * .2, vz = (Rand() - .5) * .2;
                Sp.Add(new Drop { X = px, Y = p.Y - .04, Z = pz, Vx = vx, Vz = vz, Vy = -.1 });
            }
            if (st == "shake" && !Shk)
            {
                Shk = true;
                if (m)
                    for (int q = 0; q < 10 && Sp.Count < 30; q++)
                    {
                        double a = Rand() * 6.283, vy = .3 + Rand() * .3;
                        Sp.Add(new Drop { X = px, Y = p.Y, Z = pz, Vx = Math.Sin(a) * .6, Vz = Math.Cos(a) * .6, Vy = vy });
                    }
            }
            if (st == "lift") Shk = false;
            if (!Said && st == "lift" && u > .4 && NearCam(Guide.CellAt(land, Cx, Cz)))
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(CATCH_T, 3.2f);
            }
            Shown = true; P = p; Px = px; Pz = pz;
        }
    }
}
