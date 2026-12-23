// The whale (step U520), the prototype's updateWhale98 in summer: by day (the evening short of .6, no rain over .3, the camera
// closer than 55), when no dolphins are out, now and then (the first after 75 s, then every 170 to 290 s; 15 s on when no place is
// found) a whale crosses the open sea near the view: somewhere in open water 3 to 17 from the camera's target and on screen, along a
// straight run through water (16 ahead, 6 behind, 11 or more in all). It rises and blows a spout (drops thrown up with the wind),
// shows its back for 3 s with ripples beside it, then arches and dives with its flukes out of the water (a splash where they go
// in), swims on under water for 4.2 s and rises again further along, until the run ends. The first time close by the chronicle
// notes it, with a message. Looks only: nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class Whale : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public const double SPEED = .42;
        public const string CHRON = "whale1";      // «В море у долины проплыл кит»
        public const string BLOW = "В море кит пускает фонтан";
        public const int SPOUT = 0xf4f8fa;         // ktSpMat: see-through white
        public Func<double> Rand;                  // Math.random
        public Func<double> Eve;                   // eve
        public Func<double> RainK;                 // weather.k while it rains, else 0
        public Func<double> CamX, CamZ, CamDist;   // cam.tx, cam.tz, cam.dist
        public Func<double> WindA, WindS;          // wind.a, wind.s
        public Func<bool> DolphinsOut;             // dlpPod
        public Func<bool> SailOn;                  // SB.on (the sailing boat is not in the game yet)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Action<double, double> Ripple;      // ripple(x, z)
        public Drops Drops;                        // rbDrop
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // KT
        public bool On;
        public double X0, Z0, Dx, Dz = 1, L, S, U, Cool = 75, Rip, Y, P, Bx, By = -9, Bz, Sp, SpX, SpY, SpZ;
        public int Ph, Launches, Blows, Dives;
        public bool Blown, Splashed;
        // this frame: the body shown (ktM.count) and its matrix as three.js has it (elements 0, 1, 2, 4, 5, 6, 8, 9, 10, 12, 13,
        // 14); where it is, its pitch, turn and roll (Euler YXZ)
        public bool Shown;
        public readonly double[] M = new double[12];
        public double AtX, AtY, AtZ, AtP, AtRy, AtRoll;
        // the spout (ktSp): shown, where, its width and height, its lean about x and z (Euler XYZ), how opaque
        public bool SpoutShown;
        public double SpoutX, SpoutY, SpoutZ, SpoutW, SpoutH, SpoutRx, SpoutRz, SpoutOpacity;

        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Whale(LandShape land, Lands lands, Construction sites, int seed = 98)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        static double E(double e) => e * e * (3 - 2 * e);   // ktE

        // dlpWet(x, z): the cell and the eight round it are water out of the fog, away from the map's edge
        bool WetAt(double x, double z)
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

        // ktWet(x, z): wet and not under a bridge
        public bool Wet(double x, double z)
        {
            if (!WetAt(x, z)) return false;
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            for (int b = -1; b <= 1; b++)
                for (int a = -1; a <= 1; a++)
                    if (land.BridgeAt[land.Idx(i + a, j + b)] != 0) return false;
            return true;
        }

        // ktSpot(): forty tries at a wet point 3 to 17 from the camera's target, on screen and in open water, with the longest run
        // (11 or more) of eight ways through it; the run's length leaves room for the head and a last breath
        public bool Spot(double wl, out double x0, out double z0, out double dx0, out double dz0, out double l0)
        {
            x0 = z0 = dx0 = dz0 = l0 = 0;
            for (int q = 0; q < 40; q++)
            {
                double a = Rand() * 6.283, d = 3 + Rand() * 14, x = CamX() + Math.Sin(a) * d, z = CamZ() + Math.Cos(a) * d;
                if (!Wet(x, z)) continue;
                var v = Project != null ? Project(x, wl, z) : new double[3];
                if (v[2] >= 1 || Math.Abs(v[0]) > .7 || Math.Abs(v[1]) > .6) continue;
                if (!sites.OpenWater(land.Idx((int)Math.Floor(x), (int)Math.Floor(z)))) continue;
                bool found = false; double h0 = Rand() * 6.283;
                for (int r = 0; r < 8; r++)
                {
                    double h = h0 + r * .785, dx = Math.Sin(h), dz = Math.Cos(h), f = 0, bk = 0;
                    while (f < 16 && Wet(x + dx * (f + .5), z + dz * (f + .5))) f += .5;
                    while (bk < 6 && Wet(x - dx * (bk + .5), z - dz * (bk + .5))) bk += .5;
                    if (f + bk >= 11 && (!found || f + bk > l0))   // as the prototype has it: the new sum against the kept length
                    {
                        found = true;
                        x0 = x - dx * bk; z0 = z - dz * bk; dx0 = dx; dz0 = dz; l0 = f + bk - 5.3;
                    }
                }
                if (found) return true;
            }
            return false;
        }

        // ktLaunch()
        public bool Launch(double wl)
        {
            if (!Spot(wl, out var x0, out var z0, out var dx, out var dz, out var l)) return false;
            X0 = x0; Z0 = z0; Dx = dx; Dz = dz; L = l;
            On = true; S = 0; Ph = 0; U = 0; Blown = false; Splashed = false; Launches++;
            return true;
        }

        double Hyp(double x, double z) => TerraMath.JsHypot(x - CamX(), z - CamZ());

        // ktBlow(x, y, z): the spout starts, twelve drops thrown up and blown with the wind; the first time close by, the chronicle
        void BlowAt(double x, double y, double z, double wl)
        {
            Sp = .001; SpX = x; SpY = y; SpZ = z; Blows++;
            if (Hyp(x, z) < 20 && (CamDist != null ? CamDist() : 99) < 60) { this.Beep(130, .55, .012, "triangle", 70); this.Beep(640, .4, .003, "sine", 260, .03); }
            if (!ReducedMotion)
                for (int k = 0; k < 12; k++)
                {
                    double a = Rand() * 6.283, v = .05 + Rand() * .15, wa = WindA != null ? WindA() : 0, ws = WindS != null ? WindS() : .5;
                    Drops?.Add(x, y + .05, z, Math.Sin(a) * v + Math.Sin(wa) * ws * .3, Math.Cos(a) * v + Math.Cos(wa) * ws * .3, wl);
                    double vy = 2.2 + Rand() * .9;
                    if (Drops != null) Drops.List[Drops.List.Count - 1].Vy = vy;
                }
            if (Hyp(x, z) < 18 && ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(BLOW, 3.2f);
        }

        // dlpSplash(x, z): two ripples and eight drops thrown up and out
        void Splash(double x, double z, double wl)
        {
            Ripple?.Invoke(x, z); Ripple?.Invoke(x + .1, z - .07);
            if (ReducedMotion) return;
            for (int k = 0; k < 8; k++)
            {
                double a = Rand() * 6.283, sp = .15 + Rand() * .35;
                Drops?.Add(x + Math.Sin(a) * .05, wl + .03, z + Math.Cos(a) * .05, Math.Sin(a) * sp, Math.Cos(a) * sp, wl);
                double vy = .8 + Rand() * .9;
                if (Drops != null) Drops.List[Drops.List.Count - 1].Vy = vy;
            }
        }

        // a point of the whale's frame (origin the tail stock, +Z forward) where this frame's matrix puts it
        void Apply(double x, double y, double z, out double ox, out double oy, out double oz)
        {
            ox = M[0] * x + M[3] * y + M[6] * z + M[9];
            oy = M[1] * x + M[4] * y + M[7] * z + M[10];
            oz = M[2] * x + M[5] * y + M[8] * z + M[11];
        }

        // updateWhale98(dt, t) with the water's level now (water.position.y)
        public void Update(double dt, double t, double wl)
        {
            if (Sp > 0)
            {
                Sp += dt; double g = Sp, k = Math.Min(1, g / .35), f = Math.Max(0, 1 - (g - .35) / 1.4);
                if (f <= 0) { Sp = 0; SpoutShown = false; }
                else
                {
                    SpoutShown = true; SpoutX = SpX; SpoutY = SpY; SpoutZ = SpZ;
                    double ws = WindS != null ? WindS() : .5, wa = WindA != null ? WindA() : 0;
                    SpoutW = (.5 + k * .5) * (1 + Math.Max(0, g - .35) * .45); SpoutH = k * (1 + Math.Max(0, g - .35) * .15);
                    double lean = Math.Min(.45, .12 + ws * .3); SpoutRx = Math.Cos(wa) * lean; SpoutRz = -Math.Sin(wa) * lean;
                    SpoutOpacity = .9 * f * (.4 + .6 * k);
                }
            }
            if (!On)
            {
                Shown = false;
                bool ok = (Eve != null ? Eve() : 0) < .6 && !((RainK != null ? RainK() : 0) > .3) && (CamDist != null ? CamDist() : 99) < 55;
                if (ok && (Cool -= dt) <= 0)
                    Cool = !(SailOn != null && SailOn()) && !(DolphinsOut != null && DolphinsOut()) && Launch(wl) ? 170 + Rand() * 120 : 15;
                return;
            }
            double sp = SPEED * (ReducedMotion ? .8 : 1); S += sp * dt; U += dt;
            double x = X0 + Dx * S, z = Z0 + Dz * S, ry = Math.Atan2(Dx, Dz), y = wl - 1.2, p = 0; bool show = true;
            if (Ph == 0)
            {
                double e = Math.Min(1, U / 1.6); y = wl - .85 + .75 * E(e); p = -.16 * (1 - e);
                if (U >= 1.6) { Ph = 1; U = 0; }
            }
            else if (Ph == 1)
            {
                y = wl - .08 + (ReducedMotion ? 0 : Math.Sin(t * 1.4) * .015); p = ReducedMotion ? 0 : Math.Sin(U * 1.2) * .03;
                if (U >= 3) { Ph = 2; U = 0; Splashed = false; Dives++; }
            }
            else if (Ph == 2)
            {
                double e = Math.Min(1, U / 2.6); p = 1.3 * E(Math.Min(1, e / .7));
                y = e < .45 ? wl - .08 + .22 * Math.Sin(e / .45 * Math.PI / 2) : wl + .14 - Math.Pow((e - .45) / .55, 1.6);
                if (U >= 2.6)
                {
                    Ph = 3; U = 0;
                    if (Hyp(x, z) < 20 && (CamDist != null ? CamDist() : 99) < 60 && Rand() < .6) { this.Beep(260, 1.6, .005, "sine", 390); this.Beep(390, 1.2, .003, "sine", 250, 1.3); }   // a soft call as it goes down
                }
            }
            else
            {
                show = false;
                if (U >= 4.2 || S >= L)
                {
                    if (S >= L) { On = false; Shown = false; By = -9; return; }
                    Ph = 0; U = 0; Blown = false;
                }
            }
            Y = y; P = p;
            if (!show) { Shown = false; By = -9; return; }
            double roll = ReducedMotion ? 0 : Math.Sin(t * .9) * .03;
            AtX = x; AtY = y; AtZ = z; AtP = p; AtRy = ry; AtRoll = roll;
            // three.js makeRotationFromEuler, order YXZ
            double ca = Math.Cos(p), sa = Math.Sin(p), cc = Math.Cos(ry), sd = Math.Sin(ry), ce = Math.Cos(roll), sf = Math.Sin(roll);
            double cece = cc * ce, cf = cc * sf, de = sd * ce, df = sd * sf;
            M[0] = cece + df * sa; M[3] = de * sa - cf; M[6] = ca * sd;
            M[1] = ca * sf; M[4] = ca * ce; M[7] = -sa;
            M[2] = cf * sa - de; M[5] = df + cece * sa; M[8] = ca * cc;
            M[9] = x; M[10] = y; M[11] = z;
            Shown = true;
            Apply(0, .08, 1.15, out Bx, out By, out Bz);
            if (Ph == 0 && !Blown)
            {
                Apply(0, .165, 1.85, out var hx, out var hy, out var hz);
                if (hy > wl - .01 || U > 1.5) { Blown = true; BlowAt(hx, wl + .02, hz, wl); Ripple?.Invoke(hx, hz); }
            }
            if (Ph == 2 && !Splashed && U > 2.1)
            {
                Splashed = true; Apply(0, 0, -.27, out var fx, out _, out var fz); Splash(fx, fz, wl);
            }
            if (Ph == 1 && (Rip -= dt) <= 0)
            {
                Rip = .55; double rx = Bx + (Rand() - .5) * .3, rz = Bz + (Rand() - .5) * .3; Ripple?.Invoke(rx, rz);
            }
        }
    }
}
