// The pelicans (step U211), the prototype's updatePelican275, in summer by day (eve under .7), not in rain or a storm stronger
// than .2, with the camera within 44: 90 s in (each try 30 s apart; 7 to 10 minutes after a visit) five pelicans come to open
// water within 10 of the view where a disc of 1.9 round the spot is all water, nothing tall stands toward the camera from it or
// from 1.1 nearer, and the swans (within 3) and the grebes (within 3.5) are not about. They make a horseshoe with its gap toward
// the view. States: land (3.6 s: they glide in from 6.5 behind, staggered, and touch down on a ring of 1.7 with a ripple and
// splashes) -> ring (2.6 s: swim to 1.05, face the middle) -> herd (3 s: the ring closes to .6, half-open wings slap the water,
// two small fish jump in the middle) -> dip (1 s: all bills under at once) -> lift (1.5 s: heads up, pouches swell, water drips)
// -> gulp (1.2 s: bills up, pouches empty); a second herd (2.2 s), dip, lift, gulp -> rest (1.4 s) -> away (4.5 s: they swim off
// from the view) -> fly (3.2 s: they flap, rise and go). After 70 s, or 30 s once the conditions end, they swim away; if the
// spot stops being water they are gone. The first catch near the view goes to the chronicle, with a message. Looks only: the
// sounds are not ported (the beat of their slaps still draws its chances near the view), nothing is saved. The loon (v272) is
// not ported. Positions are on the grid; the drawing adds the ground's warp.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Pelicans : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public const string CHRON = "pelican1";     // «Пеликаны впервые ловили рыбу всей стайкой»
        public const string FISH_T = "Пеликаны встали подковой и разом окунули клювы";
        public const int N = 5;                     // PLK_N
        public const double SCALE = 1.3;
        public static readonly double[] ANG = { -1.75, -.88, 0, .88, 1.75 };   // PLK_ANG
        public static readonly string[] SEQ = { "land", "ring", "herd", "dip", "lift", "gulp", "rest", "away", "fly" };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<bool> Summer = () => true;      // seasonNow === 1
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, bool> Busy;     // the swans within 3 or the grebes within 3.5 of (x, z)
        public Action<double, double> Ripple;       // ripple(x, z)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Bird
        {
            public double X, Z, Y, Ry, P, Nk, Pch, Wg, Fl, Sx, Sz, Lx, Lz, Ox, Oz, D;
            public bool Wet;
        }
        sealed class Drop { public double X, Z, Y, Vx, Vz, Vy, T; }

        // PLK
        public string St = "off";
        public double Cool = 90, U, Dur = 1, Cx, Cz, Ux, Uz = 1, Life, Tk;
        public int Visits, Rd;                      // PLK.n, PLK.rd (the second round)
        public bool Said;
        public readonly List<Bird> B = new List<Bird>();
        readonly List<Drop> sp = new List<Drop>();
        // drawn: the birds while Shown (BodyAt; heads, pouches and wings on them), the jumping fish [x, y, z, turn, pitch] and the
        // drops [x, y, z, size]
        public bool Shown;
        public readonly List<double[]> FishAt = new List<double[]>(), DropAt = new List<double[]>();
        readonly LandShape land; readonly Lands lands; readonly Construction sites;
        double wl;

        public Pelicans(LandShape land, Lands lands, Construction sites, int seed = 211)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        public int Drops => sp.Count;

        // plkOk(): summer by day, not in rain or a storm over .2, the camera within 44 (not the snow look)
        bool Ok() => Summer() && (Eve != null ? Eve() : 0) < .7 && !((WetK != null ? WetK() : 0) > .2) && CamDist() < 44;

        // plkDir(th): the way away from the camera turned by th
        double[] Dir(double th)
        {
            double c = Math.Cos(th), s = Math.Sin(th), x = -Ux, z = -Uz;
            return new[] { x * c - z * s, x * s + z * c };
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

        // plkSite()
        double[] Site()
        {
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double u0 = dx / l, u1 = dz / l;
            int ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ());
            double[] best = null; double bk = 1e9;
            double[] RS = { .6, 1.2, 1.9 };
            for (int j = cj - 10; j <= cj + 10; j++)
                for (int i = ci - 10; i <= ci + 10; i++)
                {
                    if (!land.Inb(i, j) || !sites.Navigable(land.Idx(i, j))) continue;
                    double x = i + .5, z = j + .5, d = TerraMath.JsHypot(x - CamX(), z - CamZ());
                    if (d > 10) continue;
                    bool ok = Wet(x, z);
                    foreach (double r in RS)
                        for (int a = 0; a < 12 && ok; a++)
                            if (!Wet(x + Math.Cos(a * .5236) * r, z + Math.Sin(a * .5236) * r)) ok = false;
                    if (!ok || !Seen(x, z, u0, u1) || !Seen(x + u0 * 1.1, z + u1 * 1.1, u0, u1)) continue;
                    if (Busy != null && Busy(x, z)) continue;
                    double k = d + TerraMath.Hash(i + 11, j + 29) * 1.5;
                    if (k < bk) { bk = k; best = new[] { x, z, u0, u1 }; }
                }
            return best;
        }

        void Set(string st, double dur) { St = st; U = 0; Dur = dur; }

        // plkStart(false)
        bool Start()
        {
            var p = Site();
            if (p == null) return false;
            Cx = p[0]; Cz = p[1]; Ux = p[2]; Uz = p[3]; B.Clear(); sp.Clear();
            double ax = Uz, az = -Ux;
            for (int i = 0; i < N; i++)
            {
                var L = Dir(ANG[i]);
                double sx = Cx - Ux * 6.5 + ax * (i - 2) * .55, sz = Cz - Uz * 6.5 + az * (i - 2) * .55, lx = Cx + L[0] * 1.7, lz = Cz + L[1] * 1.7;
                B.Add(new Bird { X = sx, Z = sz, Y = 1, Ry = Math.Atan2(lx - sx, lz - sz), P = 0, Nk = -.25, Pch = 0, Wg = 1, Fl = i * 1.3, Sx = sx, Sz = sz, Lx = lx, Lz = lz, Ox = sx, Oz = sz,
                                 D = Math.Abs(i - 2) * .06 + TerraMath.Hash(i, Visits) * .05, Wet = false });
            }
            Visits++; Rd = 0; Life = 0; Tk = 0; Said = false; Set("land", 3.6);
            return true;
        }

        // plkEnd()
        void End() { St = "off"; Cool = 420 + Rand() * 180; Shown = false; FishAt.Clear(); }

        // plkSplash(x, z, n): up to 24 drops
        void Splash(double x, double z, int n)
        {
            for (int q = 0; q < n && sp.Count < 24; q++)
            {
                double a = Rand() * 6.283, r = .2 + Rand() * .35;
                sp.Add(new Drop { X = x, Z = z, Y = .02, Vx = Math.Sin(a) * r, Vz = Math.Cos(a) * r, Vy = .5 + Rand() * .5, T = 0 });
            }
        }

        void Face(Bird b, double ry, double dt, double spd)
        {
            double d = ry - b.Ry;
            d = Math.Atan2(Math.Sin(d), Math.Cos(d));
            b.Ry += d * Math.Min(1, dt * spd);
        }

        // updatePelican275(dt, t), wy: water.position.y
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
                if ((Cool -= dt) <= 0) { Cool = 30; if (Ok() && Start()) Cool = 420; }
                return;
            }
            Life += dt;
            if (!Wet(Cx, Cz)) { End(); return; }
            if ((Life > 70 || !Ok() && Life > 30) && St != "away" && St != "fly") Set("away", 4.5);
            U += dt;
            double e = Math.Min(1, U / Dur), k = TerraMath.SStep(0, 1, e);
            string st = St;
            bool m = !ReducedMotion, near = TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()) < 12 && CamDist() < 40;
            for (int i = 0; i < B.Count; i++)
            {
                var b = B[i];
                double bob = m ? Math.Sin(t * 1.7 + i * 1.9) * .005 : 0, toC = Math.Atan2(Cx - b.X, Cz - b.Z);
                if (st == "land")
                {
                    double q = TerraMath.SStep(b.D, b.D + .82, e);
                    b.X = b.Sx + (b.Lx - b.Sx) * q; b.Z = b.Sz + (b.Lz - b.Sz) * q; b.Y = Math.Pow(1 - q, 1.4) * 1; b.P = -.12 * (1 - q); b.Nk = -.25 * (1 - q);
                    b.Wg = 1 - TerraMath.SStep(.9, 1, q); b.Fl = m ? Math.Sin(t * (q < .75 ? 3 : 7) + i * 1.3) * (q < .75 ? .35 : .6) : 0;
                    if (q > .97 && !b.Wet) { b.Wet = true; Ripple?.Invoke(b.X, b.Z); if (m) Splash(b.X, b.Z, 4); if (near) this.Beep(170, .09, .02, "sine", 90); }
                    if (q > .98) b.Y = bob;
                }
                else if (st == "ring")
                {
                    var R1 = Dir(ANG[i]);
                    double r1x = Cx + R1[0] * 1.05, r1z = Cz + R1[1] * 1.05;
                    b.X = b.Ox + (r1x - b.Ox) * k; b.Z = b.Oz + (r1z - b.Oz) * k; b.Y = bob; b.Wg = 0; b.P = 0; b.Nk = m ? Math.Sin(t * 3 + i) * .05 : 0;
                    Face(b, e < .6 ? Math.Atan2(r1x - b.Ox, r1z - b.Oz) : toC, dt, 4);
                }
                else if (st == "herd")
                {
                    double r = Rd != 0 ? .6 - .08 * k : 1.05 - .45 * k;
                    var R = Dir(ANG[i]);
                    b.X = Cx + R[0] * r; b.Z = Cz + R[1] * r; b.Y = bob; Face(b, toC, dt, 6); b.P = 0; b.Nk = .15;
                    bool on = e > .12 && e < .88;
                    b.Wg = on ? .55 : 0; b.Fl = on && m ? Math.Sin(U * 14 + i * 1.3) : 0;
                    if (on && m && Rand() < dt * 3) { Splash(b.X, b.Z, 2); if (Rand() < .4) Ripple?.Invoke(b.X, b.Z); }
                }
                else if (st == "dip")
                {
                    b.Wg = 0; b.Nk = .15 + 1.6 * TerraMath.SStep(0, .35, e); b.P = .14 * TerraMath.SStep(0, .35, e); b.Y = bob;
                    if (e > .33 && !b.Wet) { b.Wet = true; var D = Dir(ANG[i]); Ripple?.Invoke(b.X - D[0] * .25, b.Z - D[1] * .25); }
                }
                else if (st == "lift")
                {
                    b.Nk = 1.75 - 1.75 * TerraMath.SStep(0, .45, e); b.P = .14 * (1 - TerraMath.SStep(0, .4, e)); b.Pch = TerraMath.SStep(.15, .45, e) * (1 - .25 * TerraMath.SStep(.6, 1, e)); b.Y = bob;
                    if (m && e > .3 && e < .9 && Rand() < dt * 5) { var D = Dir(ANG[i]); Splash(b.X - D[0] * .2, b.Z - D[1] * .2, 1); }
                }
                else if (st == "gulp")
                {
                    b.Nk = -.7 * Math.Sin(Math.PI * Math.Min(1, e * 1.25)); b.Pch = .75 * (1 - TerraMath.SStep(.2, .8, e)); b.Y = bob;
                }
                else if (st == "rest")
                {
                    b.Nk = m ? Math.Sin(t * 2 + i * 2) * .12 : 0; b.Pch = 0; b.Y = bob; b.Wg = e > .3 && e < .6 && i % 2 == 0 ? .35 : 0; b.Fl = m ? Math.Sin(U * 9 + i) : 0;
                }
                else if (st == "away")
                {
                    var D = Dir(ANG[i] * .35);
                    double s = .26 * dt * Math.Min(1, e * 3);
                    b.X += D[0] * s; b.Z += D[1] * s; Face(b, Math.Atan2(D[0], D[1]), dt, 3); b.Y = bob; b.Nk = m ? Math.Sin(t * 4 + i) * .06 : 0; b.Pch = 0; b.Wg = 0;
                }
                else if (st == "fly")
                {
                    double q = TerraMath.SStep(b.D, b.D + .8, e), s = (.4 + 2.4 * q) * dt;
                    var D = Dir(ANG[i] * .35);
                    b.X += D[0] * s; b.Z += D[1] * s; b.Y = 1.3 * Math.Pow(q, 1.5); b.Wg = 1; b.Fl = m ? Math.Sin(U * (9 - 4 * q) + i * 1.3) * (.7 - .35 * q) : 0; b.P = -.1 * q; b.Nk = -.25 * q;
                    if (m && q > 0 && q < .35 && Rand() < dt * 10) { Splash(b.X, b.Z, 1); if (Rand() < .3) Ripple?.Invoke(b.X, b.Z); }
                }
            }
            if (st == "land" && e >= 1) { foreach (var b in B) { b.Ox = b.X; b.Oz = b.Z; } Set("ring", 2.6); }
            else if (st == "ring" && e >= 1) Set("herd", Rd != 0 ? 2.2 : 3);
            else if (st == "herd")
            {
                if (near && e > .12 && e < .88 && (Tk -= dt) <= 0) { Tk = .11 + Rand() * .12; this.Beep(120 + Rand() * 40, .07, .018, "sine", 70); }
                if (e >= 1) { foreach (var b in B) b.Wet = false; Set("dip", 1); }
            }
            else if (st == "dip" && e >= 1)
            {
                Set("lift", 1.5); if (near) this.Beep(260, .12, .016, "sine", 150);
                if (!Said && near)
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(FISH_T, 3.2f);
                }
            }
            else if (st == "lift" && e >= 1) Set("gulp", 1.2);
            else if (st == "gulp") { if (near && U < dt * 1.5) this.Beep(150, .14, .02, "sine", 110, .3); if (e >= 1) { if (Rd == 0) { Rd = 1; Set("herd", 2.2); } else Set("rest", 1.4); } }
            else if (st == "rest" && e >= 1) Set("away", 4.5);
            else if (st == "away" && e >= 1) Set("fly", 3.2);
            else if (st == "fly" && e >= 1) { End(); return; }
            // the fish jumping in the middle of the ring while the birds drive them
            FishAt.Clear();
            if (st == "herd" && e > .25 && e < .95)
                for (int j = 0; j < 2; j++)
                {
                    double h = ((U + j * .47) % .9) / .9;
                    if (h >= .6) continue;
                    double hh = h / .6, a = Visits * 2.1 + j * 2.6 + Math.Floor((U + j * .47) / .9) * 1.7, rr = .12 + .1 * j, fx = Cx + Math.Cos(a) * rr, fz = Cz + Math.Sin(a) * rr;
                    FishAt.Add(new[] { fx + TerraMath.Wdx(fx, fz), wy - .02 + .2 * Math.Sin(Math.PI * hh), fz + TerraMath.Wdz(fx, fz), a, -Math.Cos(Math.PI * hh) * 1.1 });
                }
            Shown = true;
        }

        // the body's matrix: at the warped place on the water, turned, pitched, 1.3 big
        public double[] BodyAt(int i)
        {
            var b = B[i];
            return new[] { b.X + TerraMath.Wdx(b.X, b.Z), wl + b.Y, b.Z + TerraMath.Wdz(b.X, b.Z), b.Ry, b.P };
        }
    }
}
