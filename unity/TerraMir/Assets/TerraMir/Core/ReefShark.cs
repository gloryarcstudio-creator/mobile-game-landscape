// A blacktip reef shark in the atoll's lagoon (step U295), the prototype's updateAkl418 (AKL, aklIn, aklTarget, aklNear): it keeps
// to the lagoon cells of the coral reef (CoralReef.Cells, looked at again whenever that list is made anew) and cruises .32 a second
// toward random lagoon spots, turning at most 1.3 rad a second (straight at the spot when its next step would leave the lagoon), its
// tail swaying; drawn 1.3 times true size. Mostly just under the surface with its dorsal fin out and a small white wake; every
// 14–26 s it dives to the floor for 4–8 s. When it comes within .9 of a school of reef fish, the school scatters (it spreads and its
// leader swims three times faster, easing off .45 a second) toward the lagoon cell farthest from the shark. Shown with the reef
// fish (CoralReef.Ok); it fades in and out. The chronicle and a message on the first scatter near. Looks only, nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class ReefShark
    {
        public const string CHRON = "akl418";       // «В лагуне атолла показалась рифовая акула, и стайки рыбок бросились врассыпную»
        public const string SEEN_T = "В лагуне рифовая акула: рыбки бросились врассыпную";
        public const double SIZE = 1.3;             // AKL_S
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.aklHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // AKL
        public double K, X, Z, H, Tx, Tz, Y, Dive, Dt = 18, Tt;
        public int Dives, Scat, Out;
        public bool Said, Init;
        List<int> seen;                             // AKL.ref: the lagoon list the set was made from
        readonly HashSet<int> set = new HashSet<int>();   // AKL.set
        // drawn while Shown: the body at BodyAt and the tail at TailAt [x, y, z, turn, 0, size]; the wake while WakeShown at WakeAt
        // [x, y, z, turn, 0, width, height, length]
        public bool Shown, WakeShown;
        public readonly double[] BodyAt = new double[6], TailAt = new double[6], WakeAt = new double[8];
        readonly LandShape land; readonly CoralReef reef;

        public ReefShark(LandShape land, CoralReef reef, int seed = 418)
        {
            this.land = land; this.reef = reef;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // aklIn(x, z): in the lagoon
        public bool In(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            return seen != null && land.Inb(i, j) && set.Contains(land.Idx(i, j));
        }

        // aklTarget(): a random lagoon spot to swim to
        void Target()
        {
            int c = reef.Pick(); if (c < 0) return;
            int w = land.W;
            Tx = c % w + .2 + .6 * Rand(); Tz = Math.Floor((double)c / w) + .2 + .6 * Rand();
        }

        // aklNear(): put the shark .6 from the first school, heading for it
        public bool Near()
        {
            if (reef.S.Count == 0 || seen == null) return false;
            var s = reef.S[0]; double[] best = null;
            for (int q = 0; q < 16 && best == null; q++)
            {
                double a = q / 16.0 * 6.283, x = s.X + Math.Cos(a) * .6, z = s.Z + Math.Sin(a) * .6;
                if (In(x, z)) best = new[] { x, z };
            }
            if (best == null) return false;
            X = best[0]; Z = best[1]; Tx = s.X; Tz = s.Z; H = Math.Atan2(s.Z - Z, s.X - X); Dive = 0; Init = true;
            return true;
        }

        // updateAkl418(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt); int w = land.W;
            if (!ReferenceEquals(reef.Cells, seen))
            {
                seen = reef.Cells; set.Clear(); foreach (int c in seen) set.Add(c);
                if (seen.Count == 0) Init = false;
                else if (!Init || !In(X, Z))
                {
                    int c = reef.Pick(); X = c % w + .5; Z = Math.Floor((double)c / w) + .5; H = Rand() * 6.28; Target(); Init = true;
                }
            }
            bool on = Init && reef.Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = WakeShown = false; return; }
            double kk = K, m = ReducedMotion ? 0 : 1;
            if (!Hold)
            {
                Tt += d * m;
                double dx = Tx - X, dz = Tz - Z, L = TerraMath.JsHypot(dx, dz);
                if (L < .25) { Target(); dx = Tx - X; dz = Tz - Z; L = TerraMath.JsHypot(dx, dz); if (L == 0) L = 1; }
                double want = Math.Atan2(dz, dx), dh = want - H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); H += Math.Max(-1.3 * d, Math.Min(1.3 * d, dh));
                double v = .32 * d * m, nx = X + Math.Cos(H) * v, nz = Z + Math.Sin(H) * v;
                if (!In(nx, nz)) { H = want; nx = X + dx / L * v; nz = Z + dz / L * v; }
                if (In(nx, nz)) { X = nx; Z = nz; } else { Out++; Target(); }
                if (Dive > 0) Dive -= d;
                else if ((Dt -= d) <= 0) { Dive = 4 + Rand() * 4; Dt = 14 + Rand() * 12; Dives++; }
                foreach (var s in reef.S)
                {
                    s.Sc = Math.Max(0, s.Sc - d * .45);
                    if (TerraMath.JsHypot(s.X - X, s.Z - Z) < .9 && s.Sc < .5)
                    {
                        s.Sc = 1; Scat++;
                        double[] far = null; double fd = -1;
                        foreach (int c in reef.Cells)
                        {
                            double cx = c % w + .5, cz = Math.Floor((double)c / w) + .5, q = TerraMath.JsHypot(cx - X, cz - Z);
                            if (q > fd) { fd = q; far = new[] { cx, cz }; }
                        }
                        if (far != null) { s.Tx = far[0]; s.Tz = far[1]; }
                        if (!Said && CamDist() < 24 && TerraMath.JsHypot(reef.Lc[0] - CamX(), reef.Lc[1] - CamZ()) < 10)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                        }
                    }
                }
            }
            double fl = land.SampleY(X, Z), top = LandShape.WATER - .055, deep = Math.Min(top, fl + .1 * SIZE), dv = TerraMath.SStep(0, 1, Math.Min(Dive, 1)) * (Dive > 0 ? 1 : 0),
                   y = top + (deep - top) * dv, px = X + TerraMath.Wdx(X, Z), pz = Z + TerraMath.Wdz(X, Z);
            Y = y;
            double sw = Math.Sin(Tt * 4.2) * .35 * m, ry = -H + Math.Sin(Tt * 4.2 - .8) * .06 * m, aks = kk * SIZE;
            BodyAt[0] = px; BodyAt[1] = y; BodyAt[2] = pz; BodyAt[3] = ry; BodyAt[4] = 0; BodyAt[5] = aks;
            // the tail's root, (-.2, 0, 0) turned with the body
            double tx = -.2 * Math.Cos(ry), tz = .2 * Math.Sin(ry);
            TailAt[0] = px + tx * aks; TailAt[1] = y; TailAt[2] = pz + tz * aks; TailAt[3] = ry + sw; TailAt[4] = 0; TailAt[5] = aks;
            Shown = true;
            WakeShown = y + .112 * SIZE > LandShape.WATER + .005;
            if (WakeShown) { WakeAt[0] = px; WakeAt[1] = LandShape.WATER + .004; WakeAt[2] = pz; WakeAt[3] = ry; WakeAt[4] = 0; WakeAt[5] = aks; WakeAt[6] = aks; WakeAt[7] = aks * (.8 + .2 * Math.Sin(Tt * 6) * m); }
        }
    }
}
