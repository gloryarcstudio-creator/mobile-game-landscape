// Sea otters by the shore of the southern lands (step U435), the prototype's updateKln369 (KLN, klnOk, klnShore, klnSpot,
// klnSite, klnPos): with land 5 or 6 open, the view south of row PH2 + 1, the camera under 38, eve under .85 and no storm over .3,
// a raft of four floats on its back in open water near a shore (a point within 9 of the view, on screen if it can be, whose cell
// and the eight round it are water out of the fog, with land 1.8 to 3.2 away in some of twelve directions); it fades in over
// 1.5 s, surfacing from .2 under, while the view is within 14, and once faded with the view 12 away it is sited again near the
// view (tried every 2 s). The raft turns .03 rad/s and drifts on a .25 circle: the mother with the pup on her chest (.48, rocking),
// a pair side by side holding paws, and a diver. Every 10 to 16 s (the first 6 to 10 s after it is in full) the diver rolls over
// and dives (.9 s), stays under 3 to 5 s, comes up .25 off its place with a shell and cracks it with a stone on its chest for 4 to
// 6 s (a tap every .32 to .42 s, a click near the view); every 7 to 12 s (the first 4 to 8) one of the others rolls over once to
// clean its fur. Ripples where one rolls back, dives, or comes up. Drawn 1.5 times as big, all bobbing. The chronicle on the
// third tap near the view. Looks and sound only: nothing is saved. Drawn: the otters (and the pup) and the stone as three.js
// matrices.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class SeaOtters
    {
        public const string CHRON = "kln369";       // «У южных берегов в воде на спине лежат каланы»
        public const string SEEN_T = "Каланы лежат на спине в воде, а один колет ракушку камнем на животе";
        public const int N = 5;                     // KLN_N: four otters and the pup
        public enum Doing { Float, Roll, Dive, Under, Up, Crack }

        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, StormK = () => 0;   // eve; weather.k while it storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, bool> Taken = (x, z) => false;   // step U824: something else floats at this place already
        public Func<double> WaterY = () => LandShape.WATER;   // water.position.y
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Action<double, double> Ripple;       // ripple(x, z)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double> Tone;   // tone(f, dur, vol, type, end f)
        public bool ReducedMotion;

        // an otter of the raft (KLN.o): its number, its place in the raft and turn, its part, what it does and the clock, where it
        // is, its height, holding a shell, the tap clock, how long the stay under or the cracking lasts, the offset after a dive
        public sealed class Otter { public int I; public double Fx, Fz, A; public string Role; public Doing St; public double U, X, Z, Y, Tap, Dur, Ox, Oz; public bool Shell; }

        // KLN
        public double K, Ga, Dr, Chk, DiveT = 6, RollT = 5;
        public double[] P;                          // the raft's middle (x, z); null before a site
        public int Dives, Taps, Rolls, Cracks, Sites;
        public bool Said;
        public string Why = "";                     // why the last siting failed: closed, nosea
        public readonly List<Otter> O = new List<Otter>();
        // drawn: NB otters (the pup after its mother) at BM, NS stones at SM
        public int NB, NS;
        public readonly double[][] BM = new double[N][], SM = new double[1][];
        readonly double[] tm = new double[16];
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public SeaOtters(LandShape land, Lands lands, Construction sites, int seed = 369)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) BM[k] = new double[16];
            SM[0] = new double[16];
        }

        bool Open() => lands.LandOpen(5) || lands.LandOpen(6);

        // klnOk()
        public bool Ok() => Open() && CamZ() > Albatross.PH2 + 1 && CamDist() < 38 && Eve() < .85 && !(StormK() > .3);

        // klnShore(x, z): in how many of twelve directions there is land 1.8, 2.5 or 3.2 away
        public int Shore(double x, double z)
        {
            int n = 0;
            for (int q = 0; q < 12; q++)
            {
                double a = q * .5236;
                foreach (var r in new[] { 1.8, 2.5, 3.2 })
                {
                    int i = (int)Math.Floor(x + Math.Sin(a) * r), j = (int)Math.Floor(z + Math.Cos(a) * r);
                    if (land.Inb(i, j) && !sites.WaterAt(land.Idx(i, j))) { n++; break; }
                }
            }
            return n;
        }

        // klnSpot(): of 80 tries within 9 of the view, the first on screen, else the first that will do
        public double[] Spot()
        {
            double[] fb = null; double camX = CamX(), camZ = CamZ();
            for (int q = 0; q < 80; q++)
            {
                double a = Rand() * 6.283, d = Rand() * 9, x = camX + Math.Sin(a) * d, z = camZ + Math.Cos(a) * d;
                if (!Orcas.Wet(land, lands, sites, x, z) || !sites.OpenWater(Guide.CellAt(land, x, z))) continue;
                if (Shore(x, z) == 0 || Taken(x, z) || land.ArtRevision >= 455 && !land.Around.Free(x + TerraMath.Wdx(x, z), z + TerraMath.Wdz(x, z), .9)) continue;
                var v = Project(x, WaterY(), z);
                if (v[2] < 1 && Math.Abs(v[0]) < .6 && Math.Abs(v[1]) < .5) return new[] { x, z };
                if (fb == null) fb = new[] { x, z };
            }
            return fb;
        }

        // klnSite()
        public bool Site()
        {
            Why = "";
            if (!Open()) { Why = "closed"; return false; }
            var p = Spot();
            if (p == null) { Why = "nosea"; return false; }
            P = p; K = 0; Ga = Rand() * 6.283; Dr = Rand() * 6.283; Sites++; DiveT = 6 + Rand() * 4; RollT = 4 + Rand() * 4;
            O.Clear();
            Add(0, 0, 0, 0, "mom"); Add(1, .45, .18, .25, "pair"); Add(2, .45, .35, .25, "pair"); Add(3, -.42, .3, -.6, "diver");
            return true;
        }

        void Add(int i, double fx, double fz, double a, string role) =>
            O.Add(new Otter { I = i, Fx = fx, Fz = fz, A = a + (Rand() - .5) * .3, Role = role, St = Doing.Float });

        // klnPos(q): the otter's place, turned with the raft about its drifting middle
        public double[] Pos(Otter q)
        {
            double cg = Math.Cos(Ga), sg = Math.Sin(Ga), cx = P[0] + Math.Cos(Dr) * .25, cz = P[1] + Math.Sin(Dr) * .25, fx = q.Fx + q.Ox, fz = q.Fz + q.Oz;
            return new[] { cx + fx * cg - fz * sg, cz + fx * sg + fz * cg };
        }

        // step U981: orcas and sharks came up in the middle of the raft: it swims aside from whoever is large and comes near, over open water only
        const double LARGE = .4, WAY = 1.15, FLEE = .95; double vx, vz;
        void Shy(double dt)
        {
            double cx = P[0] + Math.Cos(Dr) * .25, cz = P[1] + Math.Sin(Dr) * .25, x = cx + TerraMath.Wdx(cx, cz), z = cz + TerraMath.Wdz(cx, cz), wx = 0, wz = 0; var round = land.Around;
            for (int k = 0; k < round.Count; k++)
            {
                ref readonly var b = ref round[k]; if (b.Person || b.Half + b.Thick / 2 < LARGE) continue; double ux = x - b.X, uz = z - b.Z, along = b.Half + .4, t = Math.Max(-along, Math.Min(along, ux * b.Sin + uz * b.Cos)), ex = ux - b.Sin * t, ez = uz - b.Cos * t, far = WAY + b.Thick / 2, d = Math.Sqrt(ex * ex + ez * ez);
                if (d >= far) continue; if (d < .05) { ex = b.Cos; ez = -b.Sin; d = 1; } double s = Math.Min(1, 2 * (far - d) / far); wx += ex / d * s; wz += ez / d * s;
            }
            double l = Math.Sqrt(wx * wx + wz * wz), f = l > 1 ? FLEE / l : FLEE, go = Math.Min(1, dt * 3); vx += (wx * f - vx) * go; vz += (wz * f - vz) * go; if (vx * vx + vz * vz < 1e-6) return;
            if (Sails(P[0] + vx * dt, P[1] + vz * dt)) { P[0] += vx * dt; P[1] += vz * dt; } else if (Sails(P[0] + vx * dt, P[1])) P[0] += vx * dt; else if (Sails(P[0], P[1] + vz * dt)) P[1] += vz * dt;
        }
        bool Sails(double x, double z) => Orcas.Wet(land, lands, sites, x, z) && sites.OpenWater(Guide.CellAt(land, x, z));

        // three.js Matrix4 helpers (column-major): a = a · b as Matrix4.multiply; the make* setters
        static void Mul(double[] a, double[] b)
        {
            double a11 = a[0], a12 = a[4], a13 = a[8], a14 = a[12], a21 = a[1], a22 = a[5], a23 = a[9], a24 = a[13];
            double a31 = a[2], a32 = a[6], a33 = a[10], a34 = a[14], a41 = a[3], a42 = a[7], a43 = a[11], a44 = a[15];
            double b11 = b[0], b12 = b[4], b13 = b[8], b14 = b[12], b21 = b[1], b22 = b[5], b23 = b[9], b24 = b[13];
            double b31 = b[2], b32 = b[6], b33 = b[10], b34 = b[14], b41 = b[3], b42 = b[7], b43 = b[11], b44 = b[15];
            a[0] = a11 * b11 + a12 * b21 + a13 * b31 + a14 * b41; a[4] = a11 * b12 + a12 * b22 + a13 * b32 + a14 * b42;
            a[8] = a11 * b13 + a12 * b23 + a13 * b33 + a14 * b43; a[12] = a11 * b14 + a12 * b24 + a13 * b34 + a14 * b44;
            a[1] = a21 * b11 + a22 * b21 + a23 * b31 + a24 * b41; a[5] = a21 * b12 + a22 * b22 + a23 * b32 + a24 * b42;
            a[9] = a21 * b13 + a22 * b23 + a23 * b33 + a24 * b43; a[13] = a21 * b14 + a22 * b24 + a23 * b34 + a24 * b44;
            a[2] = a31 * b11 + a32 * b21 + a33 * b31 + a34 * b41; a[6] = a31 * b12 + a32 * b22 + a33 * b32 + a34 * b42;
            a[10] = a31 * b13 + a32 * b23 + a33 * b33 + a34 * b43; a[14] = a31 * b14 + a32 * b24 + a33 * b34 + a34 * b44;
            a[3] = a41 * b11 + a42 * b21 + a43 * b31 + a44 * b41; a[7] = a41 * b12 + a42 * b22 + a43 * b32 + a44 * b42;
            a[11] = a41 * b13 + a42 * b23 + a43 * b33 + a44 * b43; a[15] = a41 * b14 + a42 * b24 + a43 * b34 + a44 * b44;
        }
        static void Make(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0;
            e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }
        static void Move(double[] e, double x, double y, double z) => Make(e, 1, 0, 0, 0, 1, 0, 0, 0, 1, x, y, z);
        static void Size(double[] e, double s) => Make(e, s, 0, 0, 0, s, 0, 0, 0, s, 0, 0, 0);
        static void RotY(double[] e, double a) { double c = Math.Cos(a), s = Math.Sin(a); Make(e, c, 0, -s, 0, 1, 0, s, 0, c, 0, 0, 0); }
        static void RotX(double[] e, double a) { double c = Math.Cos(a), s = Math.Sin(a); Make(e, 1, 0, 0, 0, c, s, 0, -s, c, 0, 0, 0); }
        static void RotZ(double[] e, double a) { double c = Math.Cos(a), s = Math.Sin(a); Make(e, c, s, 0, -s, c, 0, 0, 0, 1, 0, 0, 0); }

        // updateKln369(dt, t)
        public void Update(double dt, double t)
        {
            bool ok = Ok(); double WL = WaterY(), m = ReducedMotion ? 0 : 1;
            if (P != null)
            {
                double d = TerraMath.JsHypot(P[0] - CamX(), P[1] - CamZ()); bool want = ok && d < 14;
                K = Math.Max(0, Math.Min(1, K + (want ? dt : -dt) / 1.5));
                if (K <= 0 && (!want || !ok))
                {
                    NB = NS = 0;
                    if (ok && d > 12 && (Chk -= dt) <= 0) { Chk = 2; Site(); }
                    if (!ok) return;
                }
            }
            else
            {
                NB = NS = 0;
                if (ok && (Chk -= dt) <= 0) { Chk = 2; Site(); }
                return;
            }
            if (K <= 0) return;
            Ga += dt * .03; Dr += dt * .1; if (land.ArtRevision >= 455) Shy(dt);
            bool near = TerraMath.JsHypot(P[0] - CamX(), P[1] - CamZ()) < 12 && CamDist() < 32;
            var dv = O.Count > 3 ? O[3] : null;
            if (K >= 1 && dv != null && dv.St == Doing.Float && (DiveT -= dt) <= 0) { dv.St = Doing.Dive; dv.U = 0; Dives++; DiveT = 10 + Rand() * 6; }
            if (K >= 1 && (RollT -= dt) <= 0)
            {
                RollT = 7 + Rand() * 5;
                var c = O.FindAll(o => o.St == Doing.Float && o.Role != "mom");
                if (c.Count > 0) { var r = c[(int)Math.Floor(Rand() * c.Count)]; r.St = Doing.Roll; r.U = 0; Rolls++; }
            }
            int n = 0, ns = 0;
            foreach (var q in O)
            {
                q.U += dt;
                double y = WL + .004 + .008 * Math.Sin(t * 1.4 + q.I * 1.7) * m, pitch = 0, rz = 0, yaw = Ga + q.A + .15 * Math.Sin(t * .3 + q.I) * m;
                bool show = true;
                if (q.St == Doing.Roll)
                {
                    rz = Math.PI * 2 * TerraMath.SStep(0, 1, q.U / 1.6);
                    if (q.U >= 1.6) { q.St = Doing.Float; Ripple?.Invoke(q.X, q.Z); }
                }
                else if (q.St == Doing.Dive)
                {
                    double k = q.U / .9;
                    rz = Math.PI * Math.Min(1, k * 2); pitch = 1.1 * Math.Max(0, k * 2 - 1); y -= .35 * Math.Max(0, k * 2 - 1);
                    if (q.U >= .9)
                    {
                        q.St = Doing.Under; q.U = 0; q.Dur = 3 + Rand() * 2; Ripple?.Invoke(q.X, q.Z);
                        double a = Rand() * 6.283; q.Ox = Math.Sin(a) * .25; q.Oz = Math.Cos(a) * .25;
                    }
                }
                else if (q.St == Doing.Under)
                {
                    show = false;
                    if (q.U >= q.Dur) { q.St = Doing.Up; q.U = 0; q.Shell = true; }
                }
                else if (q.St == Doing.Up)
                {
                    double k = Math.Min(1, q.U / .7);
                    rz = Math.PI * (1 - k); y -= .2 * (1 - k);
                    if (q.U >= .7) { q.St = Doing.Crack; q.U = 0; q.Dur = 4 + Rand() * 2; q.Tap = 0; Ripple?.Invoke(q.X, q.Z); }
                }
                else if (q.St == Doing.Crack)
                {
                    if ((q.Tap -= dt) <= 0)
                    {
                        q.Tap = .32 + Rand() * .1; Taps++;
                        if (near) { double f = 1900 + Rand() * 300; Tone?.Invoke(f, .03, .006, "square", 1500); }
                        if (near && !Said && Taps > 2)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.4f);
                        }
                    }
                    if (q.U >= q.Dur) { q.St = Doing.Float; q.Shell = false; Cracks++; }
                }
                var p = Pos(q); q.X = p[0]; q.Z = p[1];
                if (!show) continue;
                double sk = 1.5 * Math.Max(.01, K), wx = p[0] + TerraMath.Wdx(p[0], p[1]), wz = p[1] + TerraMath.Wdz(p[0], p[1]);
                y -= .2 * (1 - K); q.Y = y;
                var b = BM[n++];
                Move(b, wx, y, wz); RotY(tm, yaw); Mul(b, tm); RotX(tm, pitch); Mul(b, tm); RotZ(tm, rz); Mul(b, tm); Size(tm, sk); Mul(b, tm);
                if (q.Role == "mom")
                {
                    var pb = BM[n++];
                    Array.Copy(b, pb, 16); Move(tm, 0, .042, .02); Mul(pb, tm); RotZ(tm, .15 * Math.Sin(t * .8) * m); Mul(pb, tm); Size(tm, .48); Mul(pb, tm);
                }
                if (q.St == Doing.Crack || q.St == Doing.Up)
                {
                    double tp = q.St == Doing.Crack ? Math.Abs(Math.Sin(Math.PI * Math.Max(0, q.Tap) / .36)) : 0;
                    var sb = SM[ns++];
                    Array.Copy(b, sb, 16); Move(tm, 0, .05 + .035 * tp * m, .07); Mul(sb, tm);
                }
            }
            NB = n; NS = ns;
        }
    }
}
