// Armadillos on a meadow of the Far land (step U273), the prototype's updateArm394 (ARM, armSite, armGo, armPick, armCurl, armNext):
// while the Far land is open, before night (eve < .95), without rain over .3 and the camera under 34, the place within 14 of the view
// (and still a meadow); they fade in and out. The place (looked for every 3 s when there is none, or the view is 14 away, and they
// have faded): a meadow cell within 12 of the view with 12 or more of the 5 × 5 round it meadow at its height, 3 or more from the
// bustards' and the rheas' places (4.5 from the anteaters'), on screen preferred. An adult (drawn 1.6 times its size) and a young one
// (1.2) walk (.15 a second) to points within 2.2 of the place, sniff 1–2 s or dig 2–4 s (nose down, dirt flying, a scratch near the
// view) leaving a small hole that fades over 20 s. Startled (the camera under 10 and the view within 2.5, 20 s apart each, or one of
// them every 35–50 s, the first after 15) one rolls up into a banded ball in .4 s, stays 3–5 s, unrolls and scurries off (.5 a
// second) away from the view. The chronicle and a message on the first roll-up near the view. Looks and sound only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Armadillos
    {
        public const string CHRON = "arm394";       // «На Дальней земле броненосец свернулся в шар»
        public const string SEEN_T = "Броненосец испугался и свернулся в шар";
        public const int HOLES = 8, DIRT = 16;
        public static readonly string[] STATES = { "idle", "walk", "dig", "curl", "ball", "uncurl", "flee" };
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<double[]> AnteatersAt = () => null;   // ATR.C, the anteaters' place [x, z], or null
        public bool ReducedMotion, Calm;            // ARM.calm: no startles
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public sealed class Animal { public int N; public string St = "idle"; public double S, X, Z, Ry, T, Dur, Fx, Fz, Tx, Tz, C, Cool, Ph, Puff; }
        public sealed class Hole { public double X, Z, T, S; }
        public sealed class Clod { public double X, Y, Z, Vx, Vy, Vz, T; }

        // ARM
        public double K, Chk, Rnd = 15;
        public bool Has; public double Cx, Cz; public int Ch;   // ARM.C: the place's middle and height
        public int Sites, Digs, Curls, Bad;
        public string Why = "";
        public bool Said;
        public readonly List<Animal> A = new List<Animal>();
        public readonly List<Hole> Holes = new List<Hole>();
        public readonly List<Clod> Dirt = new List<Clod>();
        // drawn while Shown: each animal k with BodyOn[k] at BodyAt[k] [x, y, z, turn about y, pitch about x, size] (YXZ), with BallOn[k]
        // rolled up at BallAt[k] [x, y, z, turn about y, pitch about x, size]; NHole holes at HoleAt [x, y, z, size]; NDirt clods at
        // DirtAt [x, y, z, turn about y, then about x, size] (YXZ)
        public bool Shown;
        public int NHole, NDirt;
        public readonly bool[] BodyOn = new bool[2], BallOn = new bool[2];
        public readonly double[][] BodyAt = { new double[6], new double[6] }, BallAt = { new double[6], new double[6] };
        public readonly double[][] HoleAt = new double[HOLES][], DirtAt = new double[DIRT][];
        readonly LandShape land; readonly Lands lands; readonly Bustards drf; readonly Rheas rha;

        public Armadillos(LandShape land, Lands lands, Bustards drf, Rheas rha, int seed = 394)
        {
            this.land = land; this.lands = lands; this.drf = drf; this.rha = rha;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < HOLES; k++) HoleAt[k] = new double[4];
            for (int k = 0; k < DIRT; k++) DirtAt[k] = new double[6];
        }

        public bool Ok() => lands.LandOpen(5) && Eve() < .95 && !(WetK() > .3) && CamDist() < 34;   // armOk

        bool Cell(double x, double z, int h) => drf.Cell((int)Math.Floor(x), (int)Math.Floor(z), h);   // drfCell(floor x, floor z, h)

        // armSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            bool found = false; double bs = -1e9, bx = 0, bz = 0, cx = CamX(), cz = CamZ(); int bh = 0;
            var at = AnteatersAt != null ? AnteatersAt() : null;
            int ci = (int)Math.Floor(cx), cj = (int)Math.Floor(cz);
            for (int j = cj - 12; j <= cj + 12; j++)
                for (int i = ci - 12; i <= ci + 12; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!drf.Meadow(c)) continue;
                    double d = TerraMath.JsHypot(i + .5 - cx, j + .5 - cz);
                    if (d > 12) continue;
                    if (drf.Has && TerraMath.JsHypot(i + .5 - drf.Cx, j + .5 - drf.Cz) < 3) continue;
                    if (rha != null && rha.Has && TerraMath.JsHypot(i + .5 - rha.Cx, j + .5 - rha.Cz) < 3) continue;
                    if (at != null && TerraMath.JsHypot(i + .5 - at[0], j + .5 - at[1]) < 4.5) continue;
                    int o = 0;
                    for (int b = j - 2; b <= j + 2; b++)
                        for (int a = i - 2; a <= i + 2; a++)
                            if (drf.Cell(a, b, land.Heights[c])) o++;
                    if (o < 12) continue;
                    bool onScr = false;
                    if (Project != null)
                    {
                        var v = Project(i + .5, land.SampleY(i + .5, j + .5), j + .5);
                        onScr = v[2] < 1 && Math.Abs(v[0]) < .8 && Math.Abs(v[1]) < .75;
                    }
                    double sc = -d + (onScr ? 8 : 0) + o * .3 + TerraMath.Hash(i + 394, j) * .3;
                    if (sc > bs) { bs = sc; found = true; bx = i + .5; bz = j + .5; bh = land.Heights[c]; }
                }
            if (!found) { Why = "nomeadow"; return false; }
            if (!Has || TerraMath.JsHypot(bx - Cx, bz - Cz) > .01)
            {
                Has = true; Cx = bx; Cz = bz; Ch = bh; K = 0; Sites++; Holes.Clear(); Dirt.Clear(); A.Clear();
                for (int n = 0; n < 2; n++)
                {
                    double a = n * 3.1 + Rand(), r = .3 + Rand() * .5;
                    var q = new Animal { N = n, S = n != 0 ? 1.2 : 1.6, X = bx + Math.Sin(a) * r, Z = bz + Math.Cos(a) * r };
                    q.Ry = Rand() * 6.283; q.Dur = 1 + Rand(); q.Ph = Rand() * 6.283;
                    if (!Cell(q.X, q.Z, bh)) { q.X = bx + (n - .5) * .4; q.Z = bz; }
                    A.Add(q);
                }
            }
            return true;
        }

        // armGo(q, p, v)
        static void Go(Animal q, double px, double pz, double v)
        {
            q.Fx = q.X; q.Fz = q.Z; q.Tx = px; q.Tz = pz; q.T = 0;
            q.Dur = Math.Max(.4, TerraMath.JsHypot(px - q.X, pz - q.Z) / v); q.Ry = Math.Atan2(px - q.X, pz - q.Z);
        }

        // armPick(q, R): a meadow point within R of the place, reachable in a straight line
        bool Pick(Animal q, double rr, out double px, out double pz)
        {
            for (int k = 0; k < 14; k++)
            {
                double a = Rand() * 6.283, r = Rand() * rr, x = Cx + Math.Sin(a) * r, z = Cz + Math.Cos(a) * r;
                if (TerraMath.JsHypot(x - q.X, z - q.Z) > .3 && Cell(x, z, Ch) && drf.Line(q.X, q.Z, x, z, Ch)) { px = x; pz = z; return true; }
            }
            px = pz = 0; return false;
        }

        // armCurl(n)
        public bool Curl(int n)
        {
            var q = n >= 0 && n < A.Count ? A[n] : null;
            if (q == null || q.St == "curl" || q.St == "ball" || q.St == "uncurl") return false;
            q.St = "curl"; q.T = 0; q.Dur = .4; q.Cool = 20; Curls++;
            return true;
        }

        // armNext(q)
        void Next(Animal q)
        {
            int h = Ch;
            if (q.St == "curl") { q.St = "ball"; q.T = 0; q.Dur = 3 + Rand() * 2; return; }
            if (q.St == "ball") { q.St = "uncurl"; q.T = 0; q.Dur = .4; return; }
            if (q.St == "uncurl")
            {
                double d0 = TerraMath.JsHypot(q.X - CamX(), q.Z - CamZ()), bs = -1e9, fx = 0, fz = 0; bool got = false;
                for (int k = 0; k < 24; k++)
                {
                    double a = Rand() * 6.283, r = .8 + Rand() * 1.4, x = q.X + Math.Sin(a) * r, z = q.Z + Math.Cos(a) * r, e = TerraMath.JsHypot(x - CamX(), z - CamZ()) - d0;
                    if (TerraMath.JsHypot(x - Cx, z - Cz) <= 2.4 && Cell(x, z, h) && drf.Line(q.X, q.Z, x, z, h) && e > bs) { bs = e; fx = x; fz = z; got = true; }
                }
                if (got) { q.St = "flee"; Go(q, fx, fz, .5); } else { q.St = "idle"; q.T = 0; q.Dur = 1; }
                return;
            }
            if (q.St == "walk" || q.St == "flee")
            {
                if (Rand() < .6) { q.St = "dig"; q.T = 0; q.Dur = 2 + Rand() * 2; }
                else { q.St = "idle"; q.T = 0; q.Dur = 1 + Rand(); }
                return;
            }
            if (q.St == "dig")
            {
                Holes.Add(new Hole { X = q.X + Math.Sin(q.Ry) * .2 * q.S, Z = q.Z + Math.Cos(q.Ry) * .2 * q.S, T = 0, S = q.S });
                if (Holes.Count > HOLES) Holes.RemoveAt(0);
                Digs++;
            }
            if (Pick(q, 2.2, out double px, out double pz)) { q.St = "walk"; Go(q, px, pz, .15); } else { q.St = "idle"; q.T = 0; q.Dur = 1; }
        }

        // updateArm394(dt, t)
        Berths room;
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if ((Chk -= d) <= 0)
            {
                Chk = 3;
                if (Ok())
                {
                    bool far = !Has || TerraMath.JsHypot(CamX() - Cx, CamZ() - Cz) > 14;
                    if (far && K < .01) Site();
                }
            }
            bool show = Ok() && Has && TerraMath.JsHypot(CamX() - Cx, CamZ() - Cz) < 14 && Cell(Cx, Cz, Ch);
            K = !Has ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * d));
            if (!(K > 0)) { Shown = false; NHole = NDirt = 0; return; }
            double m = ReducedMotion ? 0 : 1;
            bool near = CamDist() < 30 && TerraMath.JsHypot(CamX() - Cx, CamZ() - Cz) < 12;
            int h = Ch;
            if (!Calm && (Rnd -= d) <= 0) { Rnd = 35 + Rand() * 15; Curl(Rand() < .7 ? 0 : 1); }
            room ??= new Berths(land, A.Count, .80, .20);
            for (int i = 0; i < A.Count; i++)
            {
                var q = A[i]; q.T += d;
                if (q.Cool > 0) q.Cool -= d;
                if (!Calm && q.Cool <= 0 && CamDist() < 10 && TerraMath.JsHypot(CamX() - q.X, CamZ() - q.Z) < 2.5 && (q.St == "walk" || q.St == "idle" || q.St == "dig")) Curl(i);
                double pitch = 0, bob = 0;
                if (q.St == "walk" || q.St == "flee")
                {
                    double k = Math.Min(1, q.T / q.Dur);
                    q.X = q.Fx + (q.Tx - q.Fx) * k; q.Z = q.Fz + (q.Tz - q.Fz) * k;
                    bob = Math.Abs(Math.Sin(t * (q.St == "flee" ? 26 : 16) + q.Ph)) * .006 * q.S * m; pitch = .04;
                }
                else if (q.St == "dig")
                {
                    pitch = .32 + .06 * Math.Sin(t * 14 + q.Ph) * m;
                    if ((q.Puff -= d) <= 0)
                    {
                        q.Puff = .25;
                        double x = q.X + Math.Sin(q.Ry) * .2 * q.S, z = q.Z + Math.Cos(q.Ry) * .2 * q.S, a = q.Ry + Math.PI + (Rand() - .5) * 1.4;
                        var o = new Clod { X = x, Y = land.StandY(x, z) + .03, Z = z, Vx = Math.Sin(a) * .5, Vz = Math.Cos(a) * .5 };
                        o.Vy = .8 + Rand() * .5;
                        Dirt.Add(o);
                        if (Dirt.Count > DIRT) Dirt.RemoveAt(0);
                        if (near && Rand() < .4) Tone?.Invoke(150, .05, .004, "sawtooth", 90, 0);
                    }
                }
                else if (q.St == "idle") pitch = .12 + .1 * Math.Sin(t * 5 + q.Ph) * m;
                q.C = q.St == "curl" ? Math.Min(1, q.T / .4) : q.St == "ball" ? 1 : q.St == "uncurl" ? Math.Max(0, 1 - q.T / .4) : 0;
                if (q.St == "curl" && q.T < d + 1e-6 && near)
                {
                    Tone?.Invoke(620, .08, .006, "triangle", 300, 0);
                    if (!Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                }
                if (q.T >= q.Dur) Next(q);
                if (!Cell(q.X, q.Z, h)) Bad++;
                double gx = q.X, gz = q.Z; room.At(i, ref gx, ref gz, q.Ry, true, q.St == "walk" || q.St == "flee", q.S);   // step U889
                double s = q.S * K, wx = gx + TerraMath.Wdx(gx, gz), wz = gz + TerraMath.Wdz(gx, gz), gy = land.StandY(gx, gz);
                BodyOn[i] = q.C < 1;
                if (BodyOn[i]) { var b = BodyAt[i]; b[0] = wx; b[1] = gy + bob; b[2] = wz; b[3] = q.Ry; b[4] = pitch; b[5] = s * (1 - .6 * q.C); }
                BallOn[i] = q.C > 0;
                if (BallOn[i]) { var b = BallAt[i]; b[0] = wx; b[1] = gy + .1 * s * q.C; b[2] = wz; b[3] = q.Ry; b[4] = q.St == "ball" ? .05 * Math.Sin(t * 1.3 + q.Ph) * m : 0; b[5] = s * q.C; }
            }
            room.Part(d);
            Holes.RemoveAll(o => (o.T += d) >= 20);
            int n = 0;
            foreach (var o in Holes)
            {
                var u = HoleAt[n++]; u[0] = o.X + TerraMath.Wdx(o.X, o.Z); u[1] = land.StandY(o.X, o.Z) + .012; u[2] = o.Z + TerraMath.Wdz(o.X, o.Z);
                u[3] = .05 * o.S * Math.Min(1, (20 - o.T) / 3) * K;
            }
            NHole = n;
            Dirt.RemoveAll(o => (o.T += d) >= .6);
            n = 0;
            foreach (var o in Dirt)
            {
                o.X += o.Vx * d; o.Z += o.Vz * d; o.Vy -= 4 * d; o.Y += o.Vy * d;
                var u = DirtAt[n++]; u[0] = o.X + TerraMath.Wdx(o.X, o.Z); u[1] = Math.Max(o.Y, land.StandY(o.X, o.Z)); u[2] = o.Z + TerraMath.Wdz(o.X, o.Z);
                u[3] = o.T * 9; u[4] = o.T * 7; u[5] = 1.4 * K;
            }
            NDirt = n;
            Shown = true;
        }
    }
}
