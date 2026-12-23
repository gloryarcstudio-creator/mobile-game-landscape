// The black-throated loon (step U213), the prototype's updateLoon272, in summer (or late spring) in the evening light (eve .2 to
// .9), not in rain or a storm stronger than .2, with the camera within 44: 60 s in (each try 25 s apart; 4 to 6 minutes after a
// visit) a loon surfaces on open water within 10 of the view where a strip 3 long across the view and .8 wide is all water,
// nothing tall stands within 5 toward the camera from its start, middle and end, and the swans (within 2.4) and the grebes
// (within 3) are not about. States: up (1 s: it surfaces at -1.1 along the strip, a ripple) -> swim (3 s: to -.6, head bobbing)
// -> call (2.6 s: neck up, the long wail) -> dive (.7 s, a ripple) -> under (3.2 s: hidden, a ripple every 1.1 s along the way)
// -> pop (.9 s: up at +1.1, head shake) -> rear (1.7 s: upright on the water, wings beating, splashes, ripples) -> settle (.8 s)
// -> away (4.5 s: it swims off from the view) -> gone (.9 s: it dives). After 40 s, or 20 s once the conditions end, it dives
// away; if its water goes it is gone. The first call near the view goes to the chronicle, with a message. Looks only: the sounds
// are not ported (its laughing tremolo still draws its chances near the view), nothing is saved. Positions are on the grid; the
// drawing adds the ground's warp.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Loon : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const string CHRON = "loon1";        // «На тихой вечерней воде впервые закричала гагара»
        public const string CALL_T = "На воде кричит гагара";
        public static readonly string[] SEQ = { "up", "swim", "call", "dive", "under", "pop", "rear", "settle", "away", "gone" };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<bool> Summer = () => true;      // seasonNow === 1, or late spring
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, bool> Busy;     // the swans within 2.4 or the grebes within 3 of (x, z)
        public Action<double, double> Ripple;       // ripple(x, z)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        sealed class Drop { public double X, Z, Y, Vx, Vz, Vy, T; }

        // GAG
        public string St = "off";
        public double Cool = 60, U, Dur = 1, Life, Cx, Cz, Ax = 1, Az, Ux, Uz = 1, X, Z, Ry, P, Y, Nod, Sh, Wg, Fl, Tk, Rip, Dx, Dz = 1;
        public int N;
        public bool Said;
        readonly List<Drop> sp = new List<Drop>();
        // drawn while Shown: the body at BodyAt, the head on it, the wings while Wg > .05; the drops [x, y, z, size]
        public bool Shown;
        public readonly List<double[]> DropAt = new List<double[]>();
        readonly LandShape land; readonly Lands lands; readonly Construction sites;
        double wl;

        public Loon(LandShape land, Lands lands, Construction sites, int seed = 213)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        public int Drops => sp.Count;

        // gagOk()
        bool Ok()
        {
            double eve = Eve != null ? Eve() : 0;
            return Summer() && eve > .2 && eve < .9 && !((WetK != null ? WetK() : 0) > .2) && CamDist() < 44;
        }

        // gagWet(x, z)
        bool Wet(double x, double z)
        {
            int c = Guide.CellAt(land, x, z);
            return sites.Navigable(c) && !lands.Hidden(c);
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

        // gagSite()
        double[] Site()
        {
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double u0 = dx / l, u1 = dz / l, ax = u1, az = -u0;
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            double[] best = null; double bk = 1e9;
            double[] WS = { -.4, 0, .4 };
            for (int j = cj - 10; j <= cj + 10; j++)
                for (int i = ci - 10; i <= ci + 10; i++)
                {
                    if (!land.Inb(i, j) || !sites.Navigable(land.Idx(i, j))) continue;
                    double x = i + .5, z = j + .5, d = TerraMath.JsHypot(x - CamX(), z - CamZ());
                    if (d > 10) continue;
                    bool ok = true;
                    for (int q = -7; q <= 7 && ok; q++)
                        foreach (double w in WS)
                            if (!Wet(x + ax * q * .21 + u0 * w, z + az * q * .21 + u1 * w)) { ok = false; break; }
                    if (!ok || !Seen(x - ax * 1.1, z - az * 1.1, u0, u1) || !Seen(x, z, u0, u1) || !Seen(x + ax * 1.1, z + az * 1.1, u0, u1)) continue;
                    if (Busy != null && Busy(x, z)) continue;
                    double k = d + TerraMath.Hash(i + 5, j + 17) * 1.5;
                    if (k < bk) { bk = k; best = new[] { x, z, ax, az, u0, u1 }; }
                }
            return best;
        }

        void Set(string st, double dur) { St = st; U = 0; Dur = dur; }
        void At(double d) { X = Cx + Ax * d; Z = Cz + Az * d; }
        void Face(double dt, double ry)
        {
            double da = ry - Ry;
            da = Math.Atan2(Math.Sin(da), Math.Cos(da));
            Ry += da * Math.Min(1, dt * 4);
        }

        // gagStart(false)
        bool Start()
        {
            var p = Site();
            if (p == null) return false;
            Cx = p[0]; Cz = p[1]; Ax = p[2]; Az = p[3]; Ux = p[4]; Uz = p[5];
            At(-1.1); Ry = Math.Atan2(Ax, Az); P = .9; Y = -.16; Nod = Sh = Wg = Fl = 0; Ripple?.Invoke(X, Z);
            Said = false; sp.Clear(); Life = 0; Tk = 0; N++; Set("up", 1);
            return true;
        }

        // gagEnd()
        void End() { St = "off"; Cool = 240 + Rand() * 120; Shown = false; }

        // gagSplash(n): up to 16 drops
        void Splash(int n)
        {
            for (int q = 0; q < n && sp.Count < 16; q++)
            {
                double a = Rand() * 6.283, r = .25 + Rand() * .4;
                sp.Add(new Drop { X = X, Z = Z, Y = .02, Vx = Math.Sin(a) * r, Vz = Math.Cos(a) * r, Vy = .6 + Rand() * .5, T = 0 });
            }
        }

        // updateLoon272(dt, t), wy: water.position.y
        public void Update(double dt, double t, double wy)
        {
            wl = wy;
            for (int q = sp.Count - 1; q >= 0; q--)
            {
                var p = sp[q];
                p.T += dt; p.Vy -= 3.2 * dt; p.X += p.Vx * dt; p.Z += p.Vz * dt; p.Y += p.Vy * dt;
                if (p.T > .6 || p.Y < -.01) sp.RemoveAt(q);
            }
            DropAt.Clear();
            foreach (var p in sp) DropAt.Add(new[] { p.X + TerraMath.Wdx(p.X, p.Z), wy + p.Y, p.Z + TerraMath.Wdz(p.X, p.Z), 1 - p.T / .7 });
            if (St == "off")
            {
                Shown = false;
                if ((Cool -= dt) <= 0) { Cool = 25; if (Ok() && Start()) Cool = 240; }
                return;
            }
            Life += dt;
            if (!Wet(Cx, Cz)) { End(); return; }
            if ((Life > 40 || !Ok() && Life > 20) && St != "gone" && St != "under") { Wg = 0; Set("gone", .9); }
            U += dt;
            double e = Math.Min(1, U / Dur), k = e * e * (3 - 2 * e), bob = Math.Sin(t * 1.9) * .004, fr = Math.Atan2(Ax, Az);
            bool near = TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()) < 12 && CamDist() < 40, m = !ReducedMotion;
            string st = St;
            if (st == "up") { Y = -.16 * (1 - k); P = .9 * (1 - k); }
            else if (st == "swim") { At(-1.1 + .5 * k); Y = bob; P = 0; Nod = m ? Math.Sin(t * 5) * .1 : 0; Face(dt, fr); }
            else if (st == "call") { Y = bob; Nod = -.5 * Math.Sin(Math.PI * Math.Min(1, e * 1.15)); Sh = m ? Math.Sin(U * 1.6) * .25 : 0; }
            else if (st == "dive") { Nod = Sh = 0; P = 1 * k; Y = -.18 * k; }
            else if (st == "under") { At(-.6 + 1.7 * k); Y = -.18; }
            else if (st == "pop") { Y = -.16 * (1 - Math.Min(1, k * 1.6)); P = .9 * (1 - Math.Min(1, k * 1.6)); Sh = m && e > .5 ? Math.Sin(U * 30) * .45 * (1 - e) : 0; Face(dt, fr + Math.PI * .12); }
            else if (st == "rear")
            {
                double r = Math.Min(1, e * 3) * (1 - TerraMath.SStep(.8, 1, e));
                P = -1.15 * r; Y = .07 * r + bob; Wg = r; Fl = m ? Math.Sin(U * 19) : .3; Nod = .2 * r; Sh = 0;
                if (m && r > .5 && Rand() < dt * 24) Splash(1);
            }
            else if (st == "settle") { P = 0; Y = bob; Wg = 0; Nod = 0; }
            else if (st == "away")
            {
                double tx = X + Dx * .22 * dt * 1.6, tz = Z + Dz * .22 * dt * 1.6;
                if (Wet(tx + Dx * .3, tz + Dz * .3)) { X = tx; Z = tz; }
                Face(dt, Math.Atan2(Dx, Dz)); Y = bob; P = 0; Nod = m ? Math.Sin(t * 5) * .1 : 0;
            }
            else if (st == "gone") { Wg = 0; P = 1 * k; Y = -.18 * k; }
            if (st == "up" && e >= 1) Set("swim", 3);
            else if (st == "swim" && e >= 1)
            {
                Set("call", 2.6);
                if (near) { this.Beep(440, .55, .06, "sine", 700); this.Beep(700, .75, .05, "sine", 620, .5); this.Beep(560, .5, .05, "sine", 470, 1.2); }   // gagWail()
                if (!Said && near)
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(CALL_T, 3.2f);
                }
            }
            else if (st == "call" && e >= 1) { Set("dive", .7); Ripple?.Invoke(X, Z); if (near) this.Beep(300, .08, .01, "sine", 180); }
            else if (st == "dive" && e >= 1) { Set("under", 3.2); Rip = 1.1; }
            else if (st == "under")
            {
                if ((Rip -= dt) <= 0) { Rip = 1.1; Ripple?.Invoke(X, Z); }
                if (e >= 1) { Set("pop", .9); Ripple?.Invoke(X, Z); }
            }
            else if (st == "pop" && e >= 1) { Set("rear", 1.7); Tk = 0; Ripple?.Invoke(X, Z); }
            else if (st == "rear")
            {
                if (near && (Tk -= dt) <= 0 && e < .8) { Tk = .13; this.Beep(780 + Rand() * 90, .08, .006, "sine", 700); }
                if ((Rip -= dt) <= 0) { Rip = .3; Ripple?.Invoke(X, Z); }
                if (e >= 1) Set("settle", .8);
            }
            else if (st == "settle" && e >= 1)
            {
                double sg = TerraMath.Hash(N, 9) < .5 ? 1 : -1, dx = Ax * sg * .5 - Ux, dz = Az * sg * .5 - Uz, l = TerraMath.JsHypot(dx, dz);
                if (l == 0) l = 1;
                Dx = dx / l; Dz = dz / l; Set("away", 4.5);
            }
            else if (st == "away" && e >= 1) { Set("gone", .9); Ripple?.Invoke(X, Z); }
            else if (st == "gone" && e >= 1) { End(); return; }
            Shown = St != "under" && Y > -.12;
        }

        // the body's place and turn: at the warped place on the water, turned, pitched
        public double[] BodyAt() => new[] { X + TerraMath.Wdx(X, Z), wl + Y, Z + TerraMath.Wdz(X, Z), Ry, P };
    }
}
