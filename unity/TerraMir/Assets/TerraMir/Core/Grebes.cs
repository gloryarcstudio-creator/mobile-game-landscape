// Great crested grebes (step U205), the prototype's updateGrebe205 in early summer (the summer phase below .35): in the meadow
// look, before night, not in a heavy storm, with the camera within 44, a pair comes (40 s in, then 200 to 320 s after each visit;
// every 20 s while there is no place) to open water within 10 of the view where a strip 2.4 long across the view and .7 wide is
// all water, nothing tall toward the camera and the swans not within 2.2. They surface 1.05 apart (1.2 s), swim together nodding
// (2.6 s), call (1.4 s), shake their heads face to face with ruffs spread (4.8 s), dive (.8 s), swim under (2.2 s), come up with
// weed in their bills (1 s), rush at each other splashing (1.6 s), dance breast to breast (2.8 s), drop the weed (it floats 8 s)
// and sink back (.9 s), swim off side by side away from the camera (5.5 s) and dive away (.9 s). They leave after 60 s, or 30 s
// once the conditions end, or when their water goes. The first dance near the view goes into the chronicle, with a message.
// Looks only: the calls are not ported (the dance ticks' pitches still draw from the generator), nothing is saved. Positions
// are on the grid; the drawing adds the ground's warp.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Grebes : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public const string CHRON = "grebe1";       // «На пруду станцевали чомги»
        public const string DANCE_T = "Чомги танцуют на воде грудь к груди";
        static readonly double[] WIDE = { -.35, 0, .35 };
        public Func<double> Rand;                   // Math.random
        public Func<double> Phase;                  // summerPhase325(): seasonPos() is 1 + it in summer
        public Func<double> Eve;                    // eve
        public Func<double> StormK;                 // weather.k in a storm, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, bool> SwanNear; // the swans are about (not off or gone) and one is within 2.2 of (x, z)
        public Action<double, double> Ripple;       // ripple(x, z): a ring on the water
        public bool ReducedMotion;                  // reducedMotion: no nods, sways or splashes
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // a bird (CHG.b): its place, turn, pitch, height on the water, head shake, nod, weed in the bill, ruff width, side (±1)
        public sealed class Bird { public double X, Z, Ry, P, Y, Sh, Nod, Weed, Hs = 1, S; }
        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz, T; }
        public sealed class Weedling { public double X, Z, Ry, T; }

        // CHG
        public string St = "off";                   // off, up, swim, call, shake, dive, under, weed, rush, dance, down, pair, gone
        public double Cool = 40, U, Dur = 1, Life, Cx, Cz, Ax = 1, Az, Ux, Uz = 1, Tk, Rip, Dx, Dz = 1;
        public int N, Dances;
        public bool Said;
        public readonly Bird[] B = { new Bird { S = -1 }, new Bird { S = 1 } };
        public readonly List<Drop> Sp = new List<Drop>();
        public Weedling Fw;                         // the dropped weed floating
        // drawn: each shown bird (BodyAt: warped x, the water's height + y, warped z, turn, pitch, nod, shake, ruff, weed): the body
        // turned then pitched; the head at (0, .04, .085) on it turned -.85 × pitch + nod about x, the shake about y, widened by the
        // ruff; the weed at the head's (0, .128, .095) turned the bird's turn + shake; the floating weed (FwAt: x, y, z, turn, size)
        // turned, laid flat (π/2 about x) and sized; the drops (DropAt: x, y, z, size)
        public readonly List<double[]> BodyAt = new List<double[]>();
        public double[] FwAt;
        public readonly List<double[]> DropAt = new List<double[]>();
        readonly LandShape land; readonly Lands lands; readonly Construction sites;

        public Grebes(LandShape land, Lands lands, Construction sites, int seed = 205)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // chgOk(): early summer, before night, not in a heavy storm, the camera within 44 (the meadow look, no ice)
        bool Ok() => (Phase != null ? Phase() : 0) < .35 && (Eve != null ? Eve() : 0) < .8 && !((StormK != null ? StormK() : 0) > .2) && CamDist() < 44;

        // chgWet(x, z): open water, not hidden
        bool Wet(double x, double z)
        {
            int c = Guide.CellAt(land, x, z);
            return sites.Navigable(c) && !lands.Hidden(c);
        }

        // bhSeen(x, z, ux, uz)
        bool Seen(double x, double z, double ux, double uz)
        {
            for (double st = .5; st <= 3.01; st += .5)
            {
                int q = Guide.CellAt(land, x + ux * st, z + uz * st), o = land.Obj[q];
                if (land.Bld[q] != 0 || o == Flora.T_TREE || o == Flora.T_BOULDER || o == Flora.T_ORCHARD || o == Flora.T_FRUIT || o == Flora.T_ARCH) return false;
            }
            return true;
        }

        // chgSite(): x, z, the strip's direction (ax, az) and the camera's (ux, uz)
        double[] Site()
        {
            double tx = CamX(), tz = CamZ(), dx = CamPX() - tx, dz = CamPZ() - tz, l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double ux = dx / l, uz = dz / l, ax = uz, az = -ux;
            int ci = (int)Math.Floor(tx), cj = (int)Math.Floor(tz);
            double[] best = null;
            double bk = 1e9;
            for (int j = cj - 10; j <= cj + 10; j++)
                for (int i = ci - 10; i <= ci + 10; i++)
                {
                    if (!land.Inb(i, j) || !sites.Navigable(land.Idx(i, j))) continue;
                    double x = i + .5, z = j + .5, d = TerraMath.JsHypot(x - tx, z - tz);
                    if (d > 10) continue;
                    bool ok = true;
                    for (int q = -6; q <= 6 && ok; q++)
                        foreach (double w in WIDE)
                            if (!Wet(x + ax * q * .2 + ux * w, z + az * q * .2 + uz * w)) { ok = false; break; }
                    if (!ok || !Seen(x, z, ux, uz)) continue;
                    if (SwanNear != null && SwanNear(x, z)) continue;
                    double k = d + TerraMath.Hash(i + 3, j + 11) * 1.5;
                    if (k < bk) { bk = k; best = new[] { x, z, ax, az, ux, uz }; }
                }
            return best;
        }

        void Set(string st, double dur) { St = st; U = 0; Dur = dur; }

        void At(Bird b, double d) { b.X = Cx + Ax * b.S * d; b.Z = Cz + Az * b.S * d; }

        static void Face(Bird b, double dt, double ry)
        {
            double da = ry - b.Ry;
            da = Math.Atan2(Math.Sin(da), Math.Cos(da));
            b.Ry += da * Math.Min(1, dt * 4);
        }

        void Rings() { foreach (var b in B) Ripple?.Invoke(b.X, b.Z); }

        // chgStart(any)
        bool Start()
        {
            var p = Site();
            if (p == null) return false;
            Cx = p[0]; Cz = p[1]; Ax = p[2]; Az = p[3]; Ux = p[4]; Uz = p[5];
            foreach (var b in B)
            {
                At(b, 1.05); b.Ry = Math.Atan2(-Ax * b.S, -Az * b.S); b.P = .9; b.Y = -.16; b.Sh = 0; b.Nod = 0; b.Weed = 0; b.Hs = 1;
                Ripple?.Invoke(b.X, b.Z);
            }
            Said = false; Sp.Clear(); Life = 0; Tk = 0; N++;
            Set("up", 1.2);
            return true;
        }

        // chgEnd()
        void End() { St = "off"; Cool = 200 + Rand() * 120; BodyAt.Clear(); }

        // chgSplash(b, n)
        void Splash(Bird b)
        {
            if (Sp.Count >= 16) return;
            double a = Rand() * 6.283, r = .25 + Rand() * .35, vy = .55 + Rand() * .45;
            Sp.Add(new Drop { X = b.X + Math.Sin(b.Ry) * .04, Z = b.Z + Math.Cos(b.Ry) * .04, Y = 0, Vx = Math.Sin(a) * r, Vz = Math.Cos(a) * r, Vy = vy });
        }

        // updateGrebe205(dt, t), wy the water's height
        public void Update(double dt, double t, double wy)
        {
            for (int q = Sp.Count - 1; q >= 0; q--)
            {
                var d = Sp[q];
                d.T += dt; d.Vy -= 3.2 * dt; d.X += d.Vx * dt; d.Z += d.Vz * dt; d.Y += d.Vy * dt;
                if (d.T > .6 || d.Y < -.01) Sp.RemoveAt(q);
            }
            DropAt.Clear();
            foreach (var d in Sp) DropAt.Add(new[] { d.X + TerraMath.Wdx(d.X, d.Z), wy + .02 + d.Y, d.Z + TerraMath.Wdz(d.X, d.Z), 1 - d.T / .7 });
            FwAt = null;
            if (Fw != null)
            {
                Fw.T += dt;
                if (Fw.T > 8) Fw = null;
                else
                {
                    double kw = Math.Max(.01, 1 - Math.Max(0, Fw.T - 5) / 3);
                    FwAt = new[] { Fw.X + TerraMath.Wdx(Fw.X, Fw.Z), wy + .006, Fw.Z + TerraMath.Wdz(Fw.X, Fw.Z), Fw.Ry, kw };
                }
            }
            if (St == "off")
            {
                BodyAt.Clear();
                if ((Cool -= dt) <= 0) { Cool = 20; if (Ok() && Start()) Cool = 200; }
                return;
            }
            Life += dt;
            if (!Wet(Cx, Cz)) { End(); return; }
            if ((Life > 60 || !Ok() && Life > 30) && St != "gone" && St != "under") { foreach (var b in B) b.Weed = 0; Set("gone", .9); }
            U += dt;
            double e = Math.Min(1, U / Dur), k = e * e * (3 - 2 * e);
            bool near = TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()) < 12 && CamDist() < 40, m = !ReducedMotion;
            string st = St;
            foreach (var b in B)
            {
                double fr = Math.Atan2(-Ax * b.S, -Az * b.S), bob = Math.Sin(t * 2.1 + b.S) * .004;
                if (st == "up") { b.Y = -.16 * (1 - k); b.P = .9 * (1 - k); }
                else if (st == "swim") { At(b, 1.05 - .65 * k); b.Y = bob; b.P = 0; b.Nod = m ? Math.Sin(t * 7 + b.S) * .14 : 0; Face(b, dt, fr); }
                else if (st == "call") { b.Y = bob; b.Nod = -.28 * Math.Sin(Math.PI * e); b.Sh = 0; }
                else if (st == "shake")
                {
                    b.Y = bob; b.Hs = 1 + .18 * Math.Min(1, e * 4);
                    double c = (U + (b.S > 0 ? 0 : .4)) % 1.6;
                    if (c > 1.15) { double q = Math.Sin(Math.PI * (c - 1.15) / .45); b.Sh = b.S * 2.3 * q; b.Nod = .35 * q; }
                    else { b.Sh = m ? Math.Sin(U * 11 + (b.S > 0 ? 0 : 1.3)) * .5 : .2 * b.S; b.Nod = 0; }
                }
                else if (st == "dive") { b.Sh = 0; b.Nod = 0; b.Hs = 1; b.P = .95 * k; b.Y = -.17 * k; }
                else if (st == "under") { At(b, .4 + .45 * k); b.Y = -.17; }
                else if (st == "weed") { b.Weed = 1; b.Y = -.16 * (1 - k); b.P = .9 - .95 * k; b.Nod = 0; }
                else if (st == "rush")
                {
                    At(b, .85 - .775 * k); b.P = -.1 - .5 * Math.Max(0, (k - .5) * 2); b.Y = .03 * k + bob;
                    if (m && Rand() < dt * 14) Splash(b);
                }
                else if (st == "dance")
                {
                    At(b, .075); b.P = -1.2; b.Y = .075 + (m ? Math.Sin(U * 18 + b.S) * .007 : 0); b.Sh = m ? Math.Sin(U * 5 + b.S) * .3 : 0;
                    if (m && Rand() < dt * 26) Splash(b);
                }
                else if (st == "down")
                {
                    b.P = -1.2 * (1 - k); b.Y = .075 * (1 - k); b.Sh *= .9;
                    if (e > .4 && b.Weed != 0) { b.Weed = 0; if (b.S > 0) Fw = new Weedling { X = Cx, Z = Cz, Ry = Math.Atan2(Ax, Az) }; }
                }
                else if (st == "pair")
                {
                    double ry = Math.Atan2(Dx, Dz), px = Dz, pz = -Dx, tx = Cx + Dx * .6 * e + px * b.S * .09, tz = Cz + Dz * .6 * e + pz * b.S * .09;
                    if (Wet(tx + Dx * .3, tz + Dz * .3)) { b.X += (tx - b.X) * Math.Min(1, dt * 2); b.Z += (tz - b.Z) * Math.Min(1, dt * 2); }
                    Face(b, dt, ry); b.Y = bob; b.P = 0; b.Nod = m ? Math.Sin(t * 6 + b.S * 2) * .1 : 0; b.Sh = e > .5 && e < .62 ? Math.Sin(U * 12) * .4 : 0;
                }
                else if (st == "gone") { b.Weed = 0; b.P = .95 * k; b.Y = -.17 * k; b.Hs = 1; }
            }
            if (st == "up" && e >= 1) Set("swim", 2.6);
            else if (st == "swim" && e >= 1) { Set("call", 1.4); if (near) { this.Beep(520, .14, .012, "sawtooth", 380); this.Beep(560, .14, .01, "sawtooth", 400, .22); this.Beep(500, .14, .01, "sawtooth", 370, .5); } }
            else if (st == "call" && e >= 1) Set("shake", 4.8);
            else if (st == "shake")
            {
                if (near && (Tk -= dt) <= 0) { Tk = .55 + Rand() * .4; this.Beep(900, .04, .005, "square", 700); }
                if (e >= 1) { Set("dive", .8); Rings(); }
            }
            else if (st == "dive" && e >= 1) Set("under", 2.2);
            else if (st == "under" && e >= 1) { Set("weed", 1); foreach (var b in B) { b.Weed = 1; Ripple?.Invoke(b.X, b.Z); } }
            else if (st == "weed" && e >= 1) { Set("rush", 1.6); if (near) this.Beep(340, .5, .008, "sawtooth", 420); }
            else if (st == "rush")
            {
                if ((Rip -= dt) <= 0) { Rip = .3; Rings(); }
                if (e >= 1)
                {
                    Set("dance", 2.8); Dances++; Tk = 0;
                    if (!Said && near)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(DANCE_T, 3.2f);
                    }
                }
            }
            else if (st == "dance")
            {
                if (near && (Tk -= dt) <= 0) { Tk = .22; this.Beep(260 + Rand() * 60, .07, .006, "square", 220); }   // a tick
                if ((Rip -= dt) <= 0) { Rip = .35; Ripple?.Invoke(Cx, Cz); }
                if (e >= 1) Set("down", .9);
            }
            else if (st == "down" && e >= 1)
            {
                double sg = TerraMath.Hash(N, 7) < .5 ? 1 : -1, ddx = Ax * sg * .6 - Ux * .8, ddz = Az * sg * .6 - Uz * .8, dl = TerraMath.JsHypot(ddx, ddz);
                Dx = ddx / dl; Dz = ddz / dl;
                Set("pair", 5.5);
            }
            else if (st == "pair" && e >= 1) { Set("gone", .9); Rings(); }
            else if (st == "gone" && e >= 1) { End(); return; }
            BodyAt.Clear();
            if (St != "under")
                foreach (var b in B)
                {
                    if (b.Y < -.1) continue;
                    BodyAt.Add(new[] { b.X + TerraMath.Wdx(b.X, b.Z), wy + b.Y, b.Z + TerraMath.Wdz(b.X, b.Z), b.Ry, b.P, b.Nod, b.Sh, b.Hs, b.Weed });
                }
        }
    }
}
