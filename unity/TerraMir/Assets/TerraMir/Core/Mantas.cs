// Manta rays leap off the southern shores (step U253), the prototype's updateMnt376, looks and sound only: while the Far land or the
// Bird Island is open, the view south of row PH2 + 1, before the evening (eve under .85), no rain or storm over .3, the camera within
// 45. Every 35 to 60 s (the first after 25; another try 7 s after a failed one) it takes a sea point within 10 of the view, on the
// screen, in open water, the sea round it and 2.2 away in eight directions open. Three rays near it (± 1.2) on one heading each leap
// once, starting at 0, 1.2 to 2 and 2.6 to 3.8 s: a dark shape under the surface for .6 s, then a leap of 1 to 1.3 s, .6 to 1 high
// and .8 to 1.4 forward, fins flapping; about half turn a full back somersault, the others rise nose up and come down flat with a
// slap. Drops and a ripple as they leave the water, more drops and two ripples as they land, a low slap near the view; under the
// water again they sink and fade in .5 s. Drawn 2.2 times their size. They leave when the lands close, the camera goes past 60 or
// the view 25 from their sea point. The chronicle and a message on the first landing near the view. Nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Mantas : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U635
        public const string CHRON = "mnt376";       // «У южных берегов скаты-манты выпрыгивали из воды и шлёпались обратно»
        public const string SEEN_T = "Скат-манта выпрыгнул из воды и со шлепком упал обратно";
        public const int RAYS = 3, MAX_DROPS = 60;
        public const double S = 2.2;                // the rays' size
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Action<double, double> Ripple;       // ripple(x, z)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Ray { public double T0, X, Z, D, H, L, Fl; public bool Flip; public int Ph; }
        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz, T; }

        // MNT
        public string St = "off", Why = "";
        public double Cool = 25, T, Px, Pz, H, MaxH, End;
        public int N, Leaps, Flips, Splash, Dry, Tones;
        public bool Hold, Said;
        public readonly List<Ray> R = new List<Ray>();
        public readonly List<Drop> Dr = new List<Drop>();
        // drawn: ray k while Shown[k] at At[k] [x, y, z (warped), pitch about x (after the turn H about y), size, flap]: each fin on it
        // at (± .035, 0, 0), the left turned half round, both turned about z by the flap; NDrop drops at DropAt [x, y, z (warped)]
        public bool Drawn;                          // the three rays and six fins are drawn (mntB.count 3), some maybe hidden
        public readonly bool[] Shown = new bool[RAYS];
        public readonly double[][] At = new double[RAYS][];
        public int NDrop;
        public readonly double[][] DropAt = new double[MAX_DROPS][];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Mantas(LandShape land, Lands lands, Construction sites, int seed = 376)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < RAYS; k++) At[k] = new double[6];
            for (int k = 0; k < MAX_DROPS; k++) DropAt[k] = new double[3];
        }

        bool Open() => lands.LandOpen(5) || lands.LandOpen(6);

        // mntOk()
        bool Ok() => Open() && CamZ() > Albatross.PH2 + 1 && (Eve != null ? Eve() : 0) < .85 && !((WetK != null ? WetK() : 0) > .3) && CamDist() < 45;

        // dlpWet(x, z)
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
            return true;
        }

        // mntStart()
        public bool Start()
        {
            Why = "";
            if (St != "off") { Why = "busy"; return false; }
            if (!Open()) { Why = "closed"; return false; }
            for (int q = 0; q < 60; q++)
            {
                double a = Rand() * 6.283, d = Rand() * 10, x = CamX() + Math.Sin(a) * d, z = CamZ() + Math.Cos(a) * d;
                if (!Wet(x, z)) continue;
                if (Project != null)
                {
                    var v = Project(x + TerraMath.Wdx(x, z), WaterY(), z + TerraMath.Wdz(x, z));
                    if (v[2] >= 1 || Math.Abs(v[0]) > .7 || Math.Abs(v[1]) > .6) continue;
                }
                if (!sites.OpenWater(Guide.CellAt(land, x, z))) continue;
                bool ok = true;
                for (int k = 0; k < 8 && ok; k++) ok = Wet(x + Math.Sin(k * .785) * 2.2, z + Math.Cos(k * .785) * 2.2);
                if (!ok) continue;
                double h = Rand() * 6.283, t1 = 1.2 + Rand() * .8, t2 = t1 + 1.4 + Rand() * 1.2;
                R.Clear();
                foreach (double t0 in new[] { 0, t1, t2 })
                {
                    var r = new Ray { T0 = t0, D = 1 + Rand() * .3 };
                    r.X = x + (Rand() - .5) * 2.4; r.Z = z + (Rand() - .5) * 2.4; r.H = .6 + Rand() * .4; r.L = .8 + Rand() * .6; r.Flip = Rand() < .5; r.Ph = 0; r.Fl = Rand() * 6;
                    R.Add(r);
                }
                St = "on"; T = 0; Px = x; Pz = z; H = h; Said = false; Leaps = 0; Flips = 0; Splash = 0; MaxH = 0; Dry = 0; End = t2 + .6 + 1.3 + .5 + 1.5;
                N++;
                return true;
            }
            Why = "nosea";
            return false;
        }

        // mntEnd()
        void Stop()
        {
            St = "off"; Cool = 35 + Rand() * 25; Hold = false; Dr.Clear(); NDrop = 0; Drawn = false;
            for (int k = 0; k < RAYS; k++) Shown[k] = false;
        }

        // mntXZ(r, f)
        void XZ(Ray r, double f, out double x, out double z)
        {
            x = r.X + Math.Sin(H) * (f * r.L - .3); z = r.Z + Math.Cos(H) * (f * r.L - .3);
        }

        // mntRay(r, T): [x, y, z, pitch, flap, size, phase] or null
        double[] RayAt(Ray r, double now)
        {
            double wl = WaterY(), t = now - r.T0, x, z;
            if (t < 0) return null;
            if (t < .6) { XZ(r, -(.6 - t) * .5, out x, out z); return new[] { x, wl - .07, z, 0, .15 * Math.Sin(t * 6), Math.Min(1, t / .3), 1 }; }
            if (t < .6 + r.D)
            {
                double u = (t - .6) / r.D;
                XZ(r, u, out x, out z);
                double y = wl - .06 + (r.H + .06) * Math.Sin(Math.PI * u);
                double p = r.Flip ? -2 * Math.PI * TerraMath.SStep(.05, .95, u) : (u < .75 ? -.45 + .6 * u / .75 : .15 * (1 - (u - .75) / .25));
                return new[] { x, y, z, p, .5 * Math.Sin(u * Math.PI * 4), 1, 2 };
            }
            if (t < 1.1 + r.D)
            {
                double k = (t - .6 - r.D) / .5;
                XZ(r, 1 + k * .3, out x, out z);
                return new[] { x, wl - .06 - .08 * k, z, 0, 0, 1 - k, 3 };
            }
            return null;
        }

        // mntDrops(x, y, z, n, up)
        void Drops(double x, double y, double z, int n, double up)
        {
            if (ReducedMotion) return;
            for (int k = 0; k < n && Dr.Count < MAX_DROPS; k++)
            {
                double a = Rand() * 6.283, r = .1 + Rand() * .25;
                Dr.Add(new Drop { X = x, Y = y, Z = z, Vx = Math.Sin(a) * r, Vz = Math.Cos(a) * r, Vy = up * (.7 + Rand() * .6), T = 0 });
            }
        }

        // updateMnt376(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                if ((Cool -= Math.Max(0, dt)) <= 0) { Cool = 7; if (Ok() && Start()) Cool = 0; }
                return;
            }
            double cx = CamX(), cz = CamZ();
            if (!Open() || CamDist() > 60 || TerraMath.JsHypot(cx - Px, cz - Pz) > 25) { Stop(); return; }
            double h = Hold ? 0 : Math.Max(0, dt);
            T += h;
            double wl = WaterY(), m = ReducedMotion ? 0 : 1;
            bool near = CamDist() < 38 && TerraMath.JsHypot(cx - Px, cz - Pz) < 14;
            if (T >= End) { Stop(); return; }
            for (int i = 0; i < R.Count; i++)
            {
                var r = R[i];
                var q = RayAt(r, T);
                int ph = q != null ? (int)q[6] : (T < r.T0 ? 0 : 4);
                if (ph != r.Ph)
                {
                    XZ(r, ph == 2 ? 0 : 1, out double ex, out double ez);
                    if (ph == 2) { Drops(ex, wl, ez, 4, .8); Ripple?.Invoke(ex, ez); Leaps++; if (r.Flip) Flips++; }
                    else if (ph == 3)
                    {
                        Drops(ex, wl, ez, 10, 1); Ripple?.Invoke(ex, ez); Ripple?.Invoke(ex + .2, ez - .15); Splash++;
                        if (near) { Tones += 2; this.Beep(210, .09, .012, "triangle", 120); this.Beep(900, .05, .004, "sine", 300, .03); }
                        if (near && !Said)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.4f);
                        }
                    }
                    r.Ph = ph;
                }
                if (q == null) { Shown[i] = false; continue; }
                if (q[6] == 2) { MaxH = Math.Max(MaxH, q[1] - wl); if (!Wet(q[0], q[2])) Dry++; }
                var o = At[i];
                o[0] = q[0] + TerraMath.Wdx(q[0], q[2]); o[1] = q[1]; o[2] = q[2] + TerraMath.Wdz(q[0], q[2]); o[3] = q[3]; o[4] = S * Math.Max(.001, q[5]); o[5] = q[4] * m;
                Shown[i] = true;
            }
            Drawn = true;
            for (int j = Dr.Count - 1; j >= 0; j--)
            {
                var d = Dr[j];
                d.T += h; d.X += d.Vx * h; d.Z += d.Vz * h; d.Y += d.Vy * h; d.Vy -= 4 * h;
                if (d.Y < wl - .02 || d.T > 1.3) Dr.RemoveAt(j);
            }
            int n = 0;
            foreach (var d in Dr) { var a = DropAt[n++]; a[0] = d.X + TerraMath.Wdx(d.X, d.Z); a[1] = d.Y; a[2] = d.Z + TerraMath.Wdz(d.X, d.Z); }
            NDrop = n;
        }
    }
}
