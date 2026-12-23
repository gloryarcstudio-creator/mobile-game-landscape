// The bittern (step U243), the prototype's updateBittern176, looks and sound only: early in summer (the first .3) at dusk (eve over
// .25), not the snow or sand look, no rain or storm over .25, the camera within 42. Every 70 to 130 s (a try every 20 s; 50 s in) it
// picks one of the three reed clumps nearest the view within 9 whose bank cell nothing tall hides from the camera and is not hidden,
// and lands .17 from it toward the camera (wading at the water's level -.05 if that spot is water), side-on to the camera, in a
// 3 s flight from 8 away, 1.6 up. Then it hunches 2 to 3 s, booms three or four times a series (1.8 s each: a .6 s pump, then the
// neck swells and a deep boom with a ripple ring on the water .4 in front, or under it when wading), hunches 4 to 6 s, up to three
// series, and flies off. A resident within 2.6 puts it in the sky pose (pitched up .9, the beak straight up, swaying with the reeds,
// at least 4 s); within 1.1 it flies off. Near the view: the chronicle and a message at a boom (the message again 120 s after).
using System;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Bittern : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public const string CHRON = "bittern1";     // «Весенним вечером в камышах впервые загудела выпь»
        public const string BOOM_T = "В камышах гудит выпь: «бу-у… бу-у»";
        public const double SC = 1.5;               // the bird's size
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // late spring or the first .3 of summer, winter under .1, not the snow or sand look
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> WindS = () => 0;        // wind.s
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // VP: St off, in, hunch, boom, sky, out
        public bool On, Wet;
        public string St = "off", Why = "";
        public int C = -1, K, Ser, N, Booms, Skies, Tones;
        public double Qx, Qz, Wx, Wz = 1, Cool = 50, U, T, Dur = 3, X, Y, Z, Sx, Sy, Sz, Bx, By, Bz, Rot, Wa, ToastT, Rt = 9, Rx, Rz,
            Bp = .15, Np = 1.25, Ny = .6, Nx = 1.1, Pump, SkyT;
        // drawn while Shown, as last set (a frame that flies off keeps the last pose): the bird at At [x, y, z (warped), turn, sway
        // about z (XYZ), the body's pitch about its middle (.17 up), its pump, the neck's pitch, its size up, its size across], size
        // SC; the legs while LegsOn; the neck at (0, .21, .06) on the body; the wings while WingOn, WingW wide. The ring while RingOn
        // at RingAt [x, y, z, size, opacity]
        public bool Shown, LegsOn, WingOn, RingOn;
        public double WingW;
        public readonly double[] At = new double[10], RingAt = new double[5];
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites; readonly Reeds reeds;

        public Bittern(LandShape land, Lands lands, Folk folk, Construction sites, Reeds reeds, int seed = 176)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites; this.reeds = reeds;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // vpWant()
        bool Want()
        {
            double eve = Eve != null ? Eve() : 0;
            return Season() && eve > .25 && !((WetK != null ? WetK() : 0) > .25) && CamDist() < 42;
        }

        // vpNear()
        bool Near() => TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 15 && CamDist() < 36;

        // vkSeen(c, ux, uz): nothing tall between the cell and the camera (ux, uz: from the view centre toward the camera)
        bool Seen(int c, double ux, double uz)
        {
            int i = c % land.W, j = c / land.W;
            for (double st = .7; st <= 3.2; st += .5)
            {
                int q = Guide.CellAt(land, i + .5 + ux * st, j + .5 + uz * st);
                if (land.Bld[q] != 0 || land.Obj[q] == Flora.T_TREE) return false;
            }
            return true;
        }

        // vpStart(any)
        public bool Start(bool any)
        {
            Why = "";
            if (On) { Why = "busy"; return false; }
            if (!any && !Want()) return false;
            double px = CamPX(), pz = CamPZ(), cx = CamX(), cz = CamZ(), vl = TerraMath.JsHypot(px - cx, pz - cz);
            if (vl == 0) vl = 1;
            double vx = (px - cx) / vl, vz = (pz - cz) / vl;
            var L = reeds.List.Where(o => !lands.Hidden(o.C) && TerraMath.JsHypot(o.X - cx, o.Z - cz) < 9 && Seen(o.C, vx, vz))
                .OrderBy(o => TerraMath.JsHypot(o.X - cx, o.Z - cz)).ToList();   // a stable sort, as the page's
            if (L.Count == 0) { Why = "noreeds"; return false; }
            var rd = L[(int)Math.Floor(Rand() * Math.Min(3, L.Count))];
            double ci = rd.C % land.W + .5, cj = rd.C / land.W + .5, wl = TerraMath.JsHypot(rd.X - ci, rd.Z - cj);
            if (wl == 0) wl = 1;
            double wx = (rd.X - ci) / wl, wz = (rd.Z - cj) / wl, lx = rd.X + vx * .17, lz = rd.Z + vz * .17;
            bool wet = sites.WaterAt(Guide.CellAt(land, lx, lz));
            double gx = lx + TerraMath.Wdx(lx, lz), gz = lz + TerraMath.Wdz(lx, lz), a = Math.Atan2(wx, wz) + Math.PI + (Rand() - .5) * 1.2, pd = vz * wx - vx * wz >= 0 ? 1 : -1;
            On = true; St = "in"; C = rd.C; U = 0; Dur = 3; Rx = rd.X; Rz = rd.Z; Bx = gx; By = wet ? WaterY() - .05 : land.StandY(lx, lz); Bz = gz;
            Wa = Math.Atan2(vz * pd, -vx * pd); Wx = wx; Wz = wz; Wet = wet; Why = ""; Ser = 0; K = 0; Rt = 9; SkyT = 0; Bp = 0; Np = 1.4; Ny = .45; Nx = 1; Pump = 0;
            Sx = gx + Math.Sin(a) * 8; Sz = gz + Math.Cos(a) * 8; Sy = By + 1.6; X = Sx; Y = Sy; Z = Sz; Rot = Math.Atan2(Bx - Sx, Bz - Sz); N++;
            return true;
        }

        // vpOut(why)
        void Out(string why)
        {
            if (Why == "") Why = why;
            St = "out"; U = 0; Dur = 3;
            double a = Wa + (Rand() - .5) * 1.4;
            Sx = X; Sy = Y; Sz = Z; Bx = X + Math.Sin(a) * 9; Bz = Z + Math.Cos(a) * 9; By = Y + 2.2; Rot = Math.Atan2(Bx - Sx, Bz - Sz);
        }

        // vpBoom(): a deep tone and its overtone near the view
        void Boom(double t)
        {
            Booms++; Rt = 0; Qx = Bx + Wx * (Wet ? 0 : .4); Qz = Bz + Wz * (Wet ? 0 : .4);
            if (!Near()) return;
            Tones += 2; this.Beep(165, .5, .05, "sine", 118); this.Beep(330, .35, .012, "sine", 236);
            if (ChronOnce != null) ChronOnce(CHRON);
            if (ToastT == 0 || t - ToastT > 120) { ToastT = t; Toast?.Invoke(BOOM_T, 3.2f); }
        }

        // updateBittern176(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                Shown = LegsOn = WingOn = RingOn = false;
                if ((Cool -= dt) > 0) return;
                Cool = Start(false) ? 70 + Rand() * 60 : 20;
                return;
            }
            bool fly = false;
            double tb = .15, tn = 1.25, ty = .6, tx = 1.1, sway = 0;
            if (St == "in" || St == "out")
            {
                U += dt / Dur;
                double e = Math.Min(1, U), k = St == "in" ? e * (2 - e) : e * e;
                fly = St == "out" || e < .92;
                X = Sx + (Bx - Sx) * k; Y = Sy + (By - Sy) * k + (St == "out" ? Math.Sin(Math.PI * e) * .2 : 0); Z = Sz + (Bz - Sz) * k;
                tb = 0; tn = 1.4; ty = .45; tx = 1;
                if (e >= 1)
                {
                    if (St == "out") { On = false; St = "off"; if (Why == "") Why = "flown"; Shown = LegsOn = WingOn = RingOn = false; return; }
                    St = "hunch"; T = 2 + Rand(); Rot = Wa;
                }
            }
            else
            {
                if (lands.Hidden(C)) { Out("hidden"); return; }   // the last pose stays drawn this frame, as the page's
                double dn = 9;
                foreach (var f in folk.People)
                {
                    double d = TerraMath.JsHypot(f.X + TerraMath.Wdx(f.X, f.Z) - X, f.Z + TerraMath.Wdz(f.X, f.Z) - Z);
                    if (d < dn) dn = d;
                }
                if (dn < 1.1) { Out("scared"); return; }
                if (dn < 2.6 && St != "sky") { St = "sky"; SkyT = 4; Skies++; }
                double da = Wa - Rot;
                while (da > Math.PI) da -= 2 * Math.PI;
                while (da < -Math.PI) da += 2 * Math.PI;
                Rot += da * Math.Min(1, dt * 3);
                if (St == "hunch")
                {
                    Rot += Math.Sin(t * .7 + N) * .003;
                    if ((T -= dt) <= 0)
                    {
                        if (Ser >= 3 || !Want() && Ser > 0) { Out("done"); return; }
                        St = "boom"; K = 3 + (Rand() < .5 ? 1 : 0); U = 0; Ser++;
                    }
                }
                else if (St == "boom")
                {
                    U += dt;
                    double u = U;
                    tb = .25; tn = .95; ty = .75; tx = 1.1;
                    if (u < .6)
                    {
                        Pump = Math.Sin(u / .6 * Math.PI * 2) * .5 + .5;
                        if (u - dt <= 0 && Near()) { Tones++; this.Beep(600, .03, .005, "square", 480); }   // the pump's click
                    }
                    else
                    {
                        double v = (u - .6) / 1.2;
                        Pump = 0; tb = -.05; tn = .6; tx = 1.1 + .5 * Math.Sin(Math.PI * Math.Min(1, v * 2.2));
                        if (u - dt < .6) Boom(t);
                    }
                    if (u >= 1.8) { U = 0; if (--K <= 0) { St = "hunch"; T = 4 + Rand() * 2; } }
                }
                else if (St == "sky")
                {
                    SkyT -= dt; tb = -.9; tn = .9; ty = 1.15; tx = .9; sway = ReducedMotion ? 0 : (.04 + WindS() * .07) * Math.Sin(t * 1.7);
                    if (SkyT <= 0 && dn >= 2.6) { St = "hunch"; T = 1.5 + Rand(); }
                }
            }
            double r = Math.Min(1, dt * (fly ? 8 : 4));
            Bp += (tb - Bp) * r; Np += (tn - Np) * r; Ny += (ty - Ny) * r; Nx += (tx - Nx) * Math.Min(1, dt * 10);
            Shown = true; LegsOn = !fly; WingOn = fly;
            At[0] = X; At[1] = Y; At[2] = Z; At[3] = Rot; At[4] = sway; At[5] = Bp; At[6] = Pump; At[7] = Np; At[8] = Ny; At[9] = Nx;
            if (fly) WingW = .35 + .65 * Math.Abs(Math.Sin(t * 5.5));
            if (Rt < 1.4)
            {
                Rt += dt;
                double g = Rt / 1.4;
                RingOn = true; RingAt[0] = Qx; RingAt[1] = WaterY() + .012; RingAt[2] = Qz; RingAt[3] = 1 + g * 5; RingAt[4] = .45 * (1 - g);
            }
            else RingOn = false;
        }
    }
}
