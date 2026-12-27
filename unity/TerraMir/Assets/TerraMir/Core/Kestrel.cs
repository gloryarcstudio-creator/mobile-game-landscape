// The kestrel (step U186), the prototype's updateKestrel148 in summer: by day, not in rain or a storm, with the camera within
// 46, a kestrel comes (30 s in, then 80 to 140 s after each visit; 15 s when there is no place) over a free cell of grass 3
// from the view toward the camera, within 6, with no resident near, whose hover point (2 to 2.4 up) and ground both show on
// the screen. It flies in from 10 away (3.6 s), hovers facing into the wind with its wings fluttering and its tail fanned,
// drops lower twice and hovers again, then dives (wings folded) to the ground, mantles there (with a vole about half the
// times) and flies off, the vole in its claws. When the conditions end while it hovers it flies off. The first time it hovers
// the chronicle notes it, and near the view a message says so. Looks only: its calls are not ported, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Kestrel : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const string CHRON = "kestrel1";     // «Над лугом впервые зависла в воздухе пустельга»
        public const string HOVER_T = "Пустельга трепещет над лугом, высматривает мышь";
        public const double SCALE = 1.7;            // KS_SC
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> RainK;                  // weather.k while it rains, else 0
        public Func<bool> Storm;                    // weather.cur === 'storm'
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Wind Wind;                           // wind.a: it hovers facing into the wind
        public bool ReducedMotion;                  // reducedMotion: no flutter, no sway
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        // KS
        public bool On, Cat, Got;
        public string St = "off";                   // off, in, hover, shift, dive, ground, out
        public double Cool = 30, U, Dur = 1, X, Y, Z, Gx, Gy, Gz, Sx, Sy, Sz, Tx, Ty, Tz, Hx, Hy, Hz, Top = 2, Rot;
        public int Hov, N, Dives, Catches;
        // drawn: the body T·Ry(rot)·Rx(pitch)·S(1.7); each wing on it at (±.018, .016, .008), turned ±wa about z, wsx wide; the
        // tail at (0, .004, -.06), tipped tp about x, tsx wide; the vole on the ground beside it (1) or in its claws .062 down (2)
        public bool Shown;
        public double Pitch, Wa, Wsx = 1, Tp, Tsx = 1;
        public int Vole;
        readonly LandShape land; readonly Lands lands; readonly Folk folk;

        public Kestrel(LandShape land, Lands lands, Folk folk, int seed = 186)
        {
            this.land = land; this.lands = lands; this.folk = folk;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // ksWant(): by day, not in rain or a storm, the camera within 46
        bool Want() => (Eve != null ? Eve() : 0) < .5 && !((RainK != null ? RainK() : 0) > .25) && !(Storm != null && Storm()) && CamDist() < 46;

        // freeGround58(c) && !pathM[c] && !waterAt(c)
        bool Grass(int c) => land.Heights[c] >= 2 && land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0
                             && land.Rock[c] == 0 && !lands.Hidden(c) && land.Path[c] == 0;

        double[] Screen(double x, double y, double z) => Project != null ? Project(x, y, z) : new double[3];

        // ksStart(): up to 24 free cells of grass tried at random until one shows on the screen
        bool Start()
        {
            double tx = CamX(), tz = CamZ(), dx = CamPX() - tx, dz = CamPZ() - tz, dd = TerraMath.JsHypot(dx, dz);
            if (dd == 0) dd = 1;
            int ci = (int)Math.Floor(tx + dx / dd * 3), cj = (int)Math.Floor(tz + dz / dd * 3);
            var L = new List<int>();
            for (int j = cj - 6; j <= cj + 6; j++)
                for (int i = ci - 6; i <= ci + 6; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (Grass(c) && !folk.People.Exists(f => Math.Abs(f.X - i - .5) + Math.Abs(f.Z - j - .5) < 2)) L.Add(c);
                }
            for (int q = 0; q < 24 && L.Count > 0; q++)
            {
                int k = (int)Math.Floor(Rand() * L.Count), cc = L[k];
                L.RemoveAt(k);
                double cx = cc % land.W + .5, cz = cc / land.W + .5, gx = cx + TerraMath.Wdx(cx, cz), gz = cz + TerraMath.Wdz(cx, cz), gy = land.StandY(cx, cz), top = 2 + Rand() * .4;
                var v = Screen(gx, gy + top, gz);
                if (v[2] >= 1 || Math.Abs(v[0]) > .75 || v[1] > .7 || v[1] < -.6) continue;
                v = Screen(gx, gy, gz);
                if (v[2] >= 1 || Math.Abs(v[0]) > .85 || Math.Abs(v[1]) > .85) continue;
                double a = Rand() * 6.283;
                On = true; St = "in"; U = 0; Dur = 3.6; Gx = gx; Gy = gy; Gz = gz; Top = top;
                Sx = gx + Math.Sin(a) * 10; Sy = gy + top + 2.5; Sz = gz + Math.Cos(a) * 10; Tx = gx; Ty = gy + top; Tz = gz; Hov = 0;
                Cat = Rand() < .55; Got = false;
                X = Sx; Y = Sy; Z = Sz; Rot = Math.Atan2(Tx - Sx, Tz - Sz); N++;
                return true;
            }
            return false;
        }

        // ksTo(st, dur, tx, ty, tz)
        void To(string st, double dur, double tx, double ty, double tz)
        {
            St = st; U = 0; Dur = dur; Sx = X; Sy = Y; Sz = Z; Tx = tx; Ty = ty; Tz = tz;
        }

        // ksFly(e)
        void Fly(double e)
        {
            double s3 = e * e * (3 - 2 * e);
            X = Sx + (Tx - Sx) * s3; Y = Sy + (Ty - Sy) * s3; Z = Sz + (Tz - Sz) * s3;
        }

        // updateKestrel148(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                Shown = false;
                if (!Want() || (Cool -= dt) > 0) return;
                Cool = Start() ? 80 + Rand() * 60 : 15;
                return;
            }
            if (!Want() && (St == "in" || St == "hover" || St == "shift")) To("out", 3.5, X + Math.Sin(Rot) * 10, Y + 3, Z + Math.Cos(Rot) * 10);
            U += dt;
            double e = Math.Min(1, U / Dur), m = ReducedMotion ? 0 : 1, wind = Wind != null ? Wind.A : 0;
            double pitch = 0, tr = Rot, wa = 0, wsx = 1, tp = 0, tsx = 1; int vole = 0;
            if (St == "in" || St == "out")
            {
                Fly(e); tr = Math.Atan2(Tx - Sx, Tz - Sz); pitch = St == "in" ? .12 : -.2;
                wa = St == "in" && e > .55 && e < .85 ? .1 : .1 + .45 * Math.Sin(t * 15) * m;
                if (St == "out" && Got) vole = 2;
                if (e >= 1)
                {
                    if (St == "in")
                    {
                        St = "hover"; U = 0; Dur = 3 + Rand() * 1.5; Hov = 1; Hx = X; Hy = Y; Hz = Z; Call();
                        if (ChronOnce != null && ChronOnce(CHRON) && TerraMath.JsHypot(Gx - CamX(), Gz - CamZ()) < 16) Toast?.Invoke(HOVER_T, 3.2f);
                    }
                    else { On = false; St = "off"; Shown = false; return; }
                }
            }
            else if (St == "hover")
            {
                tr = wind + Math.PI; X = Hx + Math.Sin(t * 1.3) * .03 * m; Y = Hy + Math.Sin(t * 2.1) * .025 * m; Z = Hz + Math.Cos(t * 1.1) * .03 * m;
                pitch = -.75; wa = ReducedMotion ? .4 : .3 + .55 * Math.Sin(t * 34); tp = .35; tsx = 1.7;
                if (e >= 1)
                {
                    if (Hov < 3) { double nx = Gx + (Rand() - .5) * .3, ny = Hy - .5, nz = Gz + (Rand() - .5) * .3; To("shift", 1.3, nx, ny, nz); }
                    else { To("dive", .95, Gx, Gy + .03, Gz); Dives++; }
                }
            }
            else if (St == "shift")
            {
                Fly(e); tr = wind + Math.PI; pitch = -.3; wa = .15 + .2 * Math.Sin(t * 12) * m; tsx = 1.3;
                if (e >= 1) { St = "hover"; U = 0; Dur = 2.5 + Rand() * 1.5; Hov++; Hx = X; Hy = Y; Hz = Z; }
            }
            else if (St == "dive")
            {
                double k = e * e;
                X = Sx + (Tx - Sx) * k; Y = Sy + (Ty - Sy) * k; Z = Sz + (Tz - Sz) * k;
                pitch = e < .85 ? 1.25 : 1.25 - 7.5 * (e - .85); wa = .35; wsx = e < .85 ? .45 : 1; tsx = e < .85 ? .7 : 1.5;
                if (e >= 1) { St = "ground"; U = 0; Dur = 2.6; Got = Cat; if (Got) Catches++; }
            }
            else if (St == "ground")
            {
                X = Gx; Y = Gy + .03; Z = Gz; pitch = .15; wa = -.15 + (U < 1.4 ? .12 * Math.Sin(t * 9) * m : 0); wsx = .85; tsx = 1.4; vole = Got ? 1 : 0;
                if (e >= 1) { double a = Rand() * 6.283; To("out", 3.6, Gx + Math.Sin(a) * 10, Gy + 4.5, Gz + Math.Cos(a) * 10); if (Got) Call(); }
            }
            double da = Math.Atan2(Math.Sin(tr - Rot), Math.Cos(tr - Rot));
            Rot += da * Math.Min(1, dt * 5);
            Shown = true; Pitch = pitch; Wa = wa; Wsx = wsx; Tp = tp; Tsx = tsx; Vole = vole;
        }

        // ksCall(): five sharp notes going up
        void Call()
        {
            if (TerraMath.JsHypot(X - CamX(), Z - CamZ()) > 16 || CamDist() > 42) return;
            for (int k = 0; k < 5; k++) this.Beep(2150 + k * 30, .06, .007, "sawtooth", 2350, k * .11);
        }
    }
}
