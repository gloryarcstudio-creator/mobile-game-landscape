// The wild boars (step U179), the prototype's updateBoar91 in the meadow look, late in the summer (seasonPos() from 1.5) by day:
// a sow with four striped piglets comes out (6 s in at first, 15 s on when there is nowhere to go or the bear is within 8 cells,
// 60 to 120 s after they have gone) at a forest edge near the view (brSpot, the bear's place-finder of step U178). She walks
// the region (.3 a second, to cells within about 3), and at most stops (seven in ten) she roots with her snout for 3 to 5.5 s:
// earth flies and a dug patch stays 45 s. The piglets follow her trail, rooting beside her. A resident walking within 2.2
// cells startles them: they run (.95 a second) to the far side of the region and into the wood. After 60 to 95 s, or when the
// evening comes or something is put on her cell, they go into the wood and fade. The first time they are seen near the view,
// and the first time they are startled, the chronicle notes it, with a message. Looks only. (Their grunts and squeals are not
// ported. The clods turn in the order the prototype's shared dummy has then, XYZ in its tests.)
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Clod
    {
        public double X, Y, Z, Vx, Vy, Vz, T;
    }

    public sealed class DugPatch
    {
        public double X, Z, T, R, S;
    }

    public sealed class Boar : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public const string CHRON = "boar1", STARTLED = "boar2";
        public const string SEEN_T = "У опушки роется кабаниха с полосатыми поросятами", STARTLED_T = "Кабаны испугались и убежали в лес";
        public const int DIRT = 30, PATCHES = 12;
        public Func<double> Rand;               // Math.random
        public Func<double> Phase;              // summerPhase325(): seasonPos() is 1 + it in summer
        public Func<double> Eve;                // eve
        public bool ReducedMotion;              // reducedMotion: no bob, no rooting nods
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        // BB
        public string St = "off";               // off, walk, dig, run, leave
        public double T = 6, X, Z, Ry, Vis, Pitch, Life, Chk, DirtT, Gr;
        public int Cur = -1;
        public HashSet<int> Set; public List<int> SetList;
        public List<int> Path;
        public readonly List<double[]> Tr = new List<double[]>();   // the sow's trail, 60 points at most
        public readonly List<Clod> Dirt = new List<Clod>();
        public readonly List<DugPatch> Patches = new List<DugPatch>();
        public bool Said;
        public int Visits, Scares, Digs;        // bbN, bbScares, bbDigs
        // drawn: the sow and the piglets (x, y, z, turn, size, head down), the clods (x, y, z, turn about x and y, size), the
        // patches (x, y, z, turn, size across and along)
        public bool Shown;
        public readonly double[] SowAt = new double[6];
        public readonly double[][] PigAt = { new double[6], new double[6], new double[6], new double[6] };
        public int DirtN, PatchN;
        public readonly double[][] DirtAt = new double[DIRT][], PatchAt = new double[PATCHES][];
        readonly LandShape land; readonly Folk folk; readonly Bear bear;

        public Boar(LandShape land, Folk folk, Bear bear, int seed = 179)
        {
            this.land = land; this.folk = folk; this.bear = bear;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < DIRT; k++) DirtAt[k] = new double[6];
            for (int k = 0; k < PATCHES; k++) PatchAt[k] = new double[6];
        }

        bool NearCam(int c) => TerraMath.JsHypot(c % land.W + .5 - bear.CamX(), c / land.W + .5 - bear.CamZ()) < 12 && bear.CamDist() < 40;

        // bbOk(): late summer by day
        bool Ok() { double s = 1 + (Phase != null ? Phase() : 0); return s >= 1.5 && s < 3.05 && (Eve != null ? Eve() : 0) < .5; }

        void Go(int c) { Path = bear.Way(Cur, c, Set) ?? new List<int>(); }

        // bbWander(): a cell of the region within 3.2 of hers (any, when none)
        void Wander()
        {
            int ci = Cur % land.W, cj = Cur / land.W;
            var a = new List<int>();
            foreach (int c in SetList) if (c != Cur && TerraMath.JsHypot(c % land.W - ci, c / land.W - cj) <= 3.2) a.Add(c);
            var pool = a.Count > 0 ? a : SetList;
            Go(pool[(int)Math.Floor(Rand() * pool.Count)]);
        }

        void Trail()
        {
            var L = Tr.Count > 0 ? Tr[Tr.Count - 1] : null;
            if (L == null || TerraMath.JsHypot(X - L[0], Z - L[1]) > .03) { Tr.Add(new[] { X, Z }); if (Tr.Count > 60) Tr.RemoveAt(0); }
        }

        // bbStep(dt, sp): true when the way is done
        bool Step(double dt, double sp)
        {
            if (Path == null || Path.Count == 0) return true;
            int c = Path[0], i = c % land.W, j = c / land.W;
            double tx = i + .5 + (TerraMath.Hash(i + 7, j) - .5) * .4, tz = j + .5 + (TerraMath.Hash(j + 5, i + 2) - .5) * .4, dx = tx - X, dz = tz - Z, d = TerraMath.JsHypot(dx, dz);
            if (d < .05) { Cur = c; Path.RemoveAt(0); return Path.Count == 0; }
            double st = Math.Min(d, sp * dt); X += dx / d * st; Z += dz / d * st;
            double da = Math.Atan2(dx, dz) - Ry; da = Math.Atan2(Math.Sin(da), Math.Cos(da)); Ry += da * Math.Min(1, dt * 5);
            Trail();
            return false;
        }

        // bbStartle(fx, fz): off to the cell of the region farthest from the resident
        void Startle(double fx, double fz)
        {
            int best = Cur; double bd = -1;
            foreach (int c in SetList) { double d = TerraMath.JsHypot(c % land.W + .5 - fx, c / land.W + .5 - fz); if (d > bd) { bd = d; best = c; } }
            Go(best); St = "run"; T = 8; Scares++;
            if (NearCam(Cur)) { this.Beep(880, .22, .03, "sawtooth", 1250); this.Beep(1040, .18, .02, "sawtooth", 1400, .12); }
            if (ChronOnce != null && ChronOnce(STARTLED)) Toast?.Invoke(STARTLED_T, 3f);
        }

        // bbDirt(): two clods thrown up from before her snout
        void ThrowDirt()
        {
            double sx = X + Math.Sin(Ry) * .38, sz = Z + Math.Cos(Ry) * .38;
            for (int k = 0; k < 2; k++)
            {
                if (Dirt.Count >= DIRT) Dirt.RemoveAt(0);
                double a = Ry + (Rand() - .5) * 3, v = .35 + Rand() * .5;
                Dirt.Add(new Clod { X = sx, Z = sz, Y = land.Underfoot(sx, sz) + .04, Vx = Math.Sin(a) * v, Vz = Math.Cos(a) * v, Vy = .9 + Rand() * .7, T = 1.3 });
            }
        }

        // bbPatch(): the dug ground left before her snout
        void Dig()
        {
            double x = X + Math.Sin(Ry) * .36, z = Z + Math.Cos(Ry) * .36;
            if (Patches.Count >= PATCHES) Patches.RemoveAt(0);
            Patches.Add(new DugPatch { X = x, Z = z, T = 45, R = Rand() * 6.28, S = .8 + Rand() * .5 });
        }

        // bbParticles(dt): the clods fall and lie; the patches fade over their last 8 s
        void Particles(double dt)
        {
            int n = 0;
            foreach (var p in Dirt)
            {
                if (p.T <= 0) continue;
                p.T -= dt; p.Vy -= dt * 4; p.X += p.Vx * dt; p.Z += p.Vz * dt; p.Y += p.Vy * dt;
                double gy = land.Underfoot(p.X, p.Z) + .015;
                if (p.Y < gy) { p.Y = gy; p.Vx = p.Vz = p.Vy = 0; }
                var D = DirtAt[n++];
                D[0] = p.X; D[1] = p.Y; D[2] = p.Z; D[3] = p.T * 5; D[4] = p.T * 3; D[5] = Math.Min(1, p.T * 3);
            }
            DirtN = n;
            int m = 0;
            foreach (var p in Patches)
            {
                if ((p.T -= dt) <= 0) continue;
                double f = Math.Min(1, p.T / 8);
                var A = PatchAt[m++];
                A[0] = p.X; A[1] = land.Underfoot(p.X, p.Z) + .012; A[2] = p.Z; A[3] = p.R; A[4] = p.S * f; A[5] = p.S * .8 * f;
            }
            PatchN = m;
            while (Patches.Count > 0 && Patches[0].T <= 0) Patches.RemoveAt(0);
        }

        static void Put(double[] P, double x, double y, double z, double ry, double sc, double pitch)
        {
            P[0] = x; P[1] = y; P[2] = z; P[3] = ry; P[4] = sc; P[5] = pitch;
        }

        // updateBoar91(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                Vis = 0;
                if (Ok() && (T -= dt) <= 0)
                {
                    int c = bear.Spot(Rand, out var region);
                    if (c < 0 || bear.St != "off" && TerraMath.JsHypot(bear.X - (c % land.W + .5), bear.Z - (c / land.W + .5)) < 8) T = 15;
                    else
                    {
                        SetList = region; Set = new HashSet<int>(region); Cur = c; X = c % land.W + .5; Z = c / land.W + .5; Ry = Rand() * 6.28; Tr.Clear();
                        Life = 60 + Rand() * 35; St = "walk"; Said = false; Chk = 1; Wander(); Visits++;
                    }
                }
            }
            else
            {
                if (St != "leave" && St != "run" && (!Ok() || land.Obj[Cur] != 0 || land.Bld[Cur] != 0)) St = "leave";
                Life -= dt;
                if (St != "leave") Vis = Math.Min(1, Vis + dt);
                if (St != "run" && St != "leave" && (Chk -= dt) <= 0)
                {
                    Chk = .4;
                    var f = folk.People.Find(o => o.State == "walk" && TerraMath.JsHypot(o.X - X, o.Z - Z) < 2.2);
                    if (f != null) Startle(f.X, f.Z);
                }
                if (St == "walk")
                {
                    if (Step(dt, .3))
                    {
                        if (Life <= 0) St = "leave";
                        else if (Rand() < .7) { St = "dig"; T = 3 + Rand() * 2.5; Gr = .3; DirtT = 0; Digs++; }
                        else Wander();
                    }
                }
                else if (St == "dig")
                {
                    T -= dt;
                    if ((DirtT -= dt) <= 0) { DirtT = .22; ThrowDirt(); }
                    if ((Gr -= dt) <= 0) { Gr = 1.3 + Rand(); if (NearCam(Cur) && bear.CamDist() <= 34) { this.Beep(150, .1, .03, "square", 118); this.Beep(132, .13, .024, "square", 100, .16); } }   // bbGrunt()
                    if (T <= 0) { Dig(); St = "walk"; Wander(); }
                }
                else if (St == "run") { T -= dt; if (Step(dt, .95) || T <= 0) St = "leave"; }
                else if (St == "leave")
                {
                    Vis -= dt * .7; X += Math.Sin(Ry) * dt * .3; Z += Math.Cos(Ry) * dt * .3; Trail();
                    if (Vis <= 0) { St = "off"; T = 60 + Rand() * 60; Vis = 0; }
                }
                if (!Said && Vis > .9 && NearCam(Cur))
                {
                    Said = true;
                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.6f);
                }
            }
            Particles(dt);
            if (St == "off" || Vis <= 0) { Shown = false; return; }
            bool moving = St == "walk" || St == "run" || St == "leave", fast = St == "run", rm = !ReducedMotion, dig = St == "dig";
            double sc = 1.15 * Math.Max(.01, Vis), pT = dig ? .32 + (rm ? Math.Sin(t * 9) * .07 : 0) : 0;
            Pitch += (pT - Pitch) * Math.Min(1, dt * 6);
            double bob = moving && rm ? Math.Abs(Math.Sin(t * (fast ? 16 : 9))) * (fast ? .025 : .01) : 0;
            Put(SowAt, X, land.Underfoot(X, Z) + bob, Z, Ry, sc, Pitch);
            for (int k = 1; k <= 4; k++)
            {
                int q = Math.Max(0, Tr.Count - 1 - k * (fast ? 5 : 7)), q2 = Math.Min(Tr.Count - 1, q + 2);
                var p = q < Tr.Count ? Tr[q] : new[] { X - Math.Sin(Ry) * .3 * k, Z - Math.Cos(Ry) * .3 * k };
                var p2 = q2 >= 0 ? Tr[q2] : new[] { X, Z };
                double ry = TerraMath.JsHypot(p2[0] - p[0], p2[1] - p[1]) > .01 ? Math.Atan2(p2[0] - p[0], p2[1] - p[1]) : Ry, side = (k % 2 != 0 ? 1 : -1) * .07;
                double px = p[0] + Math.Cos(ry) * side, pz = p[1] - Math.Sin(ry) * side;
                double pp = dig && rm ? .3 + Math.Sin(t * 11 + k * 1.7) * .12 : 0, b = rm && !dig && moving ? Math.Abs(Math.Sin(t * (fast ? 18 : 13) + k)) * (fast ? .03 : .012) : 0;
                Put(PigAt[k - 1], px, land.Underfoot(px, pz) + b, pz, ry + (dig && rm ? Math.Sin(t * 1.3 + k) * .4 : 0), .8 * Math.Max(.01, Vis), pp);
            }
            Shown = true;
        }
    }
}
