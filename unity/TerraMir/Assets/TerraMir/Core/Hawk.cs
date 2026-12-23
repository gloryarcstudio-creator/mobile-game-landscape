// The hawk over the farm (step U521), the prototype's updateHawk174 in summer: by day (the evening short of .45, no rain or
// storm over .2) every 150 to 260 s (20 s on when there is none) it picks the finished farm nearest the view (within 12) that
// keeps at least two hens, glides in for 3.2 s from 11 away and 5.5 up, and circles 9 to 11 s at 2.4 over the field (the circle
// moved towards the camera so it stays on screen), crying every 2.2 to 3.8 s and banking into the turn. After 1.2 s the alarm:
// the farm's hens cackle, lose a few feathers and run to the end of a furrow between the crop rows, along it to a spot and
// crouch there (Core/Hens); the brood hen sits on her chicks (Core/Brood). Then one swoop down to .75 over the field and up
// beyond it (2.4 s, a second cackle and feathers), then it flies off (3 s), and 3.5 s later the hens walk out again. A blob
// shadow follows it on the ground. The first time close by the chronicle notes it, with a message (at most every 120 s).
// Looks only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class HawkFeather
    {
        public double X, Y, Z, Vx, Vz, Vy, Gy, T, Ph;
    }

    public sealed class Hawk : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const int FEATHERS = 12;
        public const double SCALE = 1.5;
        public const string CHRON = "hawk1";       // «Над фермой впервые кружил ястреб, и куры попрятались между грядками»
        public const string SAY = "Над фермой кружит ястреб — куры прячутся между грядками";
        public const int SHADOW = 0x000000;
        public Func<double> Rand;                  // Math.random
        public Func<double> Eve;                   // eve
        public Func<double> WetK;                  // weather.k in rain or storm, else 0
        public Func<double> CamX, CamZ, CamDist, CamPitch;   // cam.tx, cam.tz, cam.dist, cam.pitch
        public Func<double> CamPX, CamPZ;          // camera.position x and z (prototype z)
        public Func<double> Clock;                 // time (the message's 120 s)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // HK
        public bool On, Alarm;
        public string St = "off", Why = "";
        public Building B;
        public double Cool = 90, U, Dur = 3, T, A, R = 2, Dir = 1, W = .8, Alt = 2.4, Cx, Cy, Cz, Ox, Oz, Sx, Sy, Sz, Bx, By, Bz, Qx, Qy, Qz;
        public double X, Y, Z, Rot, Roll, Cdur = 10, Calm, Low = 9, ToastT;
        public int Id, HensHid, Launches, Dives, Cries, Cackles;
        public readonly List<HawkFeather> Feathers = new List<HawkFeather>();   // HK_F
        // this frame: drawn; the body's matrix as three.js has it (elements 0, 1, 2, 4, 5, 6, 8, 9, 10, 12, 13, 14; the wings' is
        // the same with the first column times WingX); the pitch (Euler YXZ: pitch, Rot, Roll); the shadow
        public bool Shown, ShadowShown;
        public readonly double[] M = new double[12];
        public double Pitch, WingX = 1, ShadowX, ShadowY, ShadowZ, ShadowW, ShadowOpacity;

        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Hens hens;
        static readonly double[] G = { -.495, -.165, .165, .495 }, XS = { -.42, -.05, .3 };

        public Hawk(LandShape land, Lands lands, Construction sites, Hens hens, int seed = 174)
        {
            this.land = land; this.lands = lands; this.sites = sites; this.hens = hens;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // HK.alarm at that farm: what the hens and the brood hen go by
        public bool AlarmAt(Building b) => Alarm && B == b;
        public bool Hides(Hen h) => Alarm && h.B == B && h.Hid == Id;

        // hkWant(), summer
        public bool Want() => (Eve != null ? Eve() : 0) < .45 && !((WetK != null ? WetK() : 0) > .2);

        // hkNear()
        public bool Near() => TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()) < 16 && (CamDist != null ? CamDist() : 99) < 38;

        void Cry()   // hkCry: «кьяк»
        {
            Cries++; if (!Near()) return;
            this.Beep(2450, .3, .022, "triangle", 1850); this.Beep(2400, .26, .018, "triangle", 1800, .38);
        }

        // hkCackle(v): the hens' cackle; its notes draw a chance each, close by only
        void Cackle(double v)
        {
            if (!Near()) return;
            Cackles++;
            for (int e = 0; e < 5; e++) this.Beep(560 + Rand() * 120, .05, .018 * v, "square", 440, e * .075);
            this.Beep(760, .14, .02 * v, "square", 560, .42);
        }

        // hkPuff(h, n): feathers off a hen, at most twelve in the air
        void Puff(Hen h, int n)
        {
            for (int e = 0; e < n && Feathers.Count < FEATHERS; e++)
            {
                double x = h.X + TerraMath.Wdx(h.X, h.Z), z = h.Z + TerraMath.Wdz(h.X, h.Z), g = land.StandY(h.X, h.Z);
                var f = new HawkFeather { X = x, Y = g + .15, Z = z };
                f.Vx = (Rand() - .5) * .5; f.Vz = (Rand() - .5) * .5; f.Vy = .35 + Rand() * .2; f.Gy = g + .006; f.T = 0; f.Ph = Rand() * 6.28;
                Feathers.Add(f);
            }
        }

        // hkAlarm(): each of the farm's hens gets the nearest furrow, a spot along it and the furrow's end on its side
        void RaiseAlarm()
        {
            var b = B; Alarm = true; Id++;
            double fx = b.I + 1, fz = b.J + 1, wx = fx + TerraMath.Wdx(fx, fz), wz = fz + TerraMath.Wdz(fx, fz); int m = 0;
            foreach (var h in hens.List)
            {
                if (h.B != b || !h.Ok) continue;
                double rz = h.Z - fz, rx = h.X - fx, gz = G[0];
                for (int k = 1; k < G.Length; k++) if (Math.Abs(G[k] - rz) < Math.Abs(gz - rz)) gz = G[k];
                double ox = XS[m % 3] + (m >= 3 ? .12 : 0) + (Rand() - .5) * .08;
                Sol(wx, wz, fx, fz, ox, gz, out h.Hx, out h.Hz);
                Sol(wx, wz, fx, fz, rx < ox ? -.97 : .97, gz, out h.Ex, out h.Ez);
                h.Hs = 0; h.Hid = Id; h.Hr = rx < ox ? Math.PI / 2 : -Math.PI / 2; h.Out = 0; m++;
                Puff(h, 2);
            }
            HensHid = m; Cackle(1);
            if (Near())
            {
                if (ChronOnce != null) ChronOnce(CHRON);
                double now = Clock != null ? Clock() : 0;
                if (ToastT == 0 || now - ToastT > 120) { ToastT = now; Toast?.Invoke(SAY, 3.2f); }
            }
        }

        // the point that lands at (ox, oz) from the farm's wobbled middle once wobbled itself
        static void Sol(double wx, double wz, double fx, double fz, double ox, double oz, out double x, out double z)
        {
            x = fx + ox; z = fz + oz;
            for (int e = 0; e < 4; e++) { x = wx + ox - TerraMath.Wdx(x, z); z = wz + oz - TerraMath.Wdz(x, z); }
        }

        int HensOk(Building b)
        {
            int n = 0;
            foreach (var h in hens.List) if (h.B == b && h.Ok) n++;
            return n;
        }

        // hkStart(any)
        public bool Start(bool any)
        {
            Why = "";
            if (On) { Why = "busy"; return false; }
            if (!any && !Want()) return false;
            double cx = CamX(), cz = CamZ();
            Building b = null; double bd = 0;
            foreach (var f in sites.List)
            {
                if (f.T != "farm" || !f.Done || lands.Hidden(land.Idx(f.I, f.J))) continue;
                double d = TerraMath.JsHypot(f.I + 1 - cx, f.J + 1 - cz);
                if (d >= 12 || HensOk(f) < 2) continue;
                if (b == null || d < bd) { b = f; bd = d; }   // the first of the nearest, as the stable sort has it
            }
            if (b == null) { Why = "nofarm"; return false; }
            var p = Evening.Origin(land, b.I, b.J);
            double vx = (CamPX != null ? CamPX() : cx) - cx, vz = (CamPZ != null ? CamPZ() : cz) - cz, vl = TerraMath.JsHypot(vx, vz);
            if (vl == 0) vl = 1;
            double alt = 2.4, sh = Math.Min(1.8, alt * .5 / Math.Tan(Math.Max(.35, CamPitch != null ? CamPitch() : .72))), a0 = Rand() * 6.283, r = 1.7 + Rand() * .4;
            On = true; St = "in"; B = b; Cx = p[0]; Cy = p[1]; Cz = p[2]; Ox = p[0] + vx / vl * sh; Oz = p[2] + vz / vl * sh; Alt = alt; R = r; A = a0;
            Dir = Rand() < .5 ? 1 : -1; W = 1.5 / r; U = 0; Dur = 3.2; T = .8; Cdur = 9 + Rand() * 2; Calm = 0; Low = 9; Roll = 0; Why = "";
            Sx = Ox + Math.Sin(a0) * 11; Sz = Oz + Math.Cos(a0) * 11; Sy = p[1] + 5.5; X = Sx; Y = Sy; Z = Sz; Rot = Math.Atan2(-Math.Sin(a0), -Math.Cos(a0)); Launches++;
            return true;
        }

        // hkOut()
        void FlyOut()
        {
            St = "out"; U = 0; Dur = 3; Calm = Alarm ? 3.5 : 0;
            double a = Rot; Sx = X; Sy = Y; Sz = Z; Bx = X + Math.Sin(a) * 10; Bz = Z + Math.Cos(a) * 10; By = Y + 2.5;
        }

        // hkFeathers(dt, t): they rise, drift down rocking and lie on the ground until 3.2 s old
        void UpdateFeathers(double dt, double t)
        {
            for (int k = Feathers.Count - 1; k >= 0; k--) if ((Feathers[k].T += dt) > 3.2) Feathers.RemoveAt(k);
            foreach (var f in Feathers)
            {
                if (f.Y > f.Gy)
                {
                    f.Vy = Math.Max(-.16, f.Vy - dt * .9); f.X += (f.Vx + Math.Sin(t * 3.3 + f.Ph) * .12) * dt; f.Z += f.Vz * dt; f.Y = Math.Max(f.Gy, f.Y + f.Vy * dt);
                    f.Vx *= 1 - Math.Min(1, dt * .8); f.Vz *= 1 - Math.Min(1, dt * .8);
                }
            }
        }

        // a feather's turn (Euler YXZ: x, y, 0): rocking in the air, still on the ground
        public static void FeatherTurn(HawkFeather f, double t, out double rx, out double ry)
        {
            bool air = f.Y > f.Gy;
            rx = air ? Math.Sin(t * 4 + f.Ph) * .5 : 0; ry = f.Ph + (air ? t * .6 : 0);
        }

        void Hide() { Shown = false; ShadowShown = false; }

        // updateHawk174(dt, t)
        public void Update(double dt, double t)
        {
            UpdateFeathers(dt, t);
            if (Alarm && Calm > 0 && (Calm -= dt) <= 0) { Alarm = false; Calm = 0; }
            if (!On)
            {
                Hide();
                if ((Cool -= dt) > 0) return;
                Cool = Start(false) ? 150 + Rand() * 110 : 20;
                return;
            }
            var b = B;
            if ((St == "in" || St == "circle") && (!sites.List.Contains(b) || !b.Done || lands.Hidden(land.Idx(b.I, b.J)))) { Why = "farm"; FlyOut(); }
            double x = X, y = Y, z = Z; int flap = 0;
            if (St == "in" || St == "out")
            {
                U += dt / Dur; double e = Math.Min(1, U), k = St == "in" ? e * (2 - e) : e * e;
                if (St == "in") { Bx = Ox + Math.Sin(A) * R; Bz = Oz + Math.Cos(A) * R; By = Cy + Alt; }
                x = Sx + (Bx - Sx) * k; y = Sy + (By - Sy) * k; z = Sz + (Bz - Sz) * k; flap = St == "out" ? 1 : (Math.Sin(U * Dur * 1.7) > .6 ? 1 : 0);
                if (e >= 1)
                {
                    if (St == "out") { On = false; St = "off"; if (Why == "") Why = "flown"; Hide(); return; }
                    St = "circle"; U = 0;
                }
            }
            else if (St == "circle")
            {
                U += dt; A += Dir * W * dt; x = Ox + Math.Sin(A) * R; z = Oz + Math.Cos(A) * R; y = Cy + Alt - .3 * Math.Min(1, U / 8) + Math.Sin(U * .9) * .08;
                flap = Math.Sin(U * 1.6) > .8 ? 1 : 0;
                if ((T -= dt) <= 0) { T = 2.2 + Rand() * 1.6; Cry(); }
                if (!Alarm && U > 1.2) RaiseAlarm();
                if (U > Cdur)
                {
                    double hx = Cx - x, hz = Cz - z, hl = TerraMath.JsHypot(hx, hz), ey = Cy + 3.2;
                    if (hl == 0) hl = 1;
                    St = "dive"; U = 0; Dur = 2.4; Sx = x; Sy = y; Sz = z;
                    Bx = Cx + hx / hl * 3.5; Bz = Cz + hz / hl * 3.5; By = ey; Qx = Cx; Qz = Cz; Qy = 2 * (Cy + .75) - .5 * (y + ey); Dives++; Cry();
                }
            }
            else if (St == "dive")
            {
                double u0 = U; U += dt / Dur; double k = Math.Min(1, U), m = 1 - k;
                x = m * m * Sx + 2 * m * k * Qx + k * k * Bx; y = m * m * Sy + 2 * m * k * Qy + k * k * By; z = m * m * Sz + 2 * m * k * Qz + k * k * Bz;
                flap = k < .45 ? -1 : k < .6 ? 0 : 1; Low = Math.Min(Low, y - Cy);
                if (u0 < .5 && U >= .5)
                {
                    Cackle(.8);
                    var L = new List<Hen>();
                    foreach (var h in hens.List) if (h.B == b && h.Hid == Id) L.Add(h);
                    if (L.Count > 0) Puff(L[(int)Math.Floor(Rand() * L.Count)], 2);
                }
                if (k >= 1) FlyOut();
            }
            double vx = x - X, vy = y - Y, vz = z - Z, hv = TerraMath.JsHypot(vx, vz), yr = 0;
            if (hv > 1e-4)
            {
                double da = Math.Atan2(vx, vz) - Rot;
                while (da > Math.PI) da -= 2 * Math.PI;
                while (da < -Math.PI) da += 2 * Math.PI;
                double st = da * Math.Min(1, dt * 5); Rot += st; yr = dt > 0 ? st / dt : 0;
            }
            Roll += (-TerraMath.Clamp(yr * .45, -.55, .55) - Roll) * Math.Min(1, dt * 3);
            double pitch = hv > 1e-4 ? TerraMath.Clamp(Math.Atan2(-vy, hv), -.6, .9) : 0;
            X = x; Y = y; Z = z; Pitch = pitch;
            // three.js makeRotationFromEuler, order YXZ, times the scale
            double ca = Math.Cos(pitch), sa = Math.Sin(pitch), cc = Math.Cos(Rot), sd = Math.Sin(Rot), ce = Math.Cos(Roll), sf = Math.Sin(Roll), S = SCALE;
            double cece = cc * ce, cf = cc * sf, de = sd * ce, df = sd * sf;
            M[0] = (cece + df * sa) * S; M[3] = (de * sa - cf) * S; M[6] = ca * sd * S;
            M[1] = ca * sf * S; M[4] = ca * ce * S; M[7] = -sa * S;
            M[2] = (cf * sa - de) * S; M[5] = (df + cece * sa) * S; M[8] = ca * cc * S;
            M[9] = x; M[10] = y; M[11] = z;
            Shown = true;
            WingX = flap < 0 ? .5 : flap > 0 ? .35 + .65 * Math.Abs(Math.Sin(t * 9)) : 1;
            double g = land.StandY(x, z), hh = y - g;
            ShadowShown = hh > 0; ShadowX = x; ShadowY = g + .035; ShadowZ = z; ShadowW = 2.2 * WingX; ShadowOpacity = .24 * TerraMath.Clamp(1 - hh / 8, .25, 1);
        }
    }
}
