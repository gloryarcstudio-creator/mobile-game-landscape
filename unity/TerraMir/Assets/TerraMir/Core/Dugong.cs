// A dugong in the atoll's lagoon (step U308), the prototype's updateDgn431 (DGN, dgnIn, dgnSite, dgnPick, dgnBreath): its seagrass
// patch is round the lagoon cell whose depth is nearest .45 (.28–1.3), 1.5 or more from the moray's rock and 1.2 from the anemone,
// chosen again whenever the lagoon list is made anew; 48 swaying blades within .9 of it on lagoon spots at least .3 deep. The
// dugong (1.2 times true size) creeps .06 a second between spots of the patch near the floor, head down, puffing sand from its
// muzzle; blades within .2 of its mouth are grazed short (to .3) and grow back .02 a second. Every 30–45 s (or Breath()) it swims
// up, fluke beating and nose up, lies at the surface 2.5 s breathing (a soft puff and spray), then dives back. Shown with the reef
// fish (CoralReef.Ok); it fades in and out. The chronicle and a message when first seen breathing near. Looks and sound only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Dugong
    {
        public const string CHRON = "dgn431";       // «В лагуне атолла дюгонь пасётся на подводном лугу и всплывает подышать»
        public const string SEEN_T = "Дюгонь всплыл подышать!";
        public const double SIZE = 1.2;             // DGN_S
        public const int NG = 48, NP = 16, NS = 14; // dgnG's, dgnD's and dgnS's counts
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.dgnHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Graze, Up, Breathe, Down }
        // a seagrass blade: where, the floor's height there, how long (1 full) and its sway's phase
        public sealed class Blade { public double X, Z, Y, Len, Ph; }
        public sealed class Puff { public double X, Y, Z, Vx, Vy, Vz, Age; }

        // DGN
        public double K, Cx, Cz, Dep, X, Z, H, Tx, Tz, Y, Pitch, T, Bn = 30, Tt, Fluke, Em;
        public Doing St;
        public int Breaths, Grazed;
        public bool Init, Said;
        public readonly List<Blade> G = new List<Blade>();
        public readonly List<Puff> Pf = new List<Puff>(), Sp = new List<Puff>();   // sand puffs and spray
        List<int> seen;                             // DGN.ref: the lagoon list the patch was placed from
        // drawn while Shown: the body at BodyAt [x, y, z, turn about y, 0, pitch about z, size]; on it the fluke moved (-.22, 0, 0)
        // and beaten TailA about z; NBlade blades at BladeAt [x, y, z, turn about y, tilt about x, tilt about z, width, height, depth]
        // (turned about y, then x, then z); NPuff sand puffs at PuffAt [x, y, z, size] (flattened to .6 high); NSpray spray drops at
        // SprayAt [x, y, z, size]
        public bool Shown;
        public int NBlade, NPuff, NSpray;
        public double TailA;
        public readonly double[] BodyAt = new double[7];
        public readonly double[][] BladeAt = new double[NG][], PuffAt = new double[NP][], SprayAt = new double[NS][];
        readonly LandShape land; readonly CoralReef reef; readonly ReefShark shark; readonly MorayEel moray; readonly ClownFish amf;

        public Dugong(LandShape land, CoralReef reef, ReefShark shark, MorayEel moray, ClownFish amf, int seed = 431)
        {
            this.land = land; this.reef = reef; this.shark = shark; this.moray = moray; this.amf = amf;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NG; k++) BladeAt[k] = new double[9];
            for (int k = 0; k < NP; k++) PuffAt[k] = new double[4];
            for (int k = 0; k < NS; k++) SprayAt[k] = new double[4];
        }

        // dgnIn(x, z): in the lagoon and at least .3 deep
        public bool In(double x, double z) => shark.In(x, z) && LandShape.WATER - land.SampleY(x, z) >= .3;

        // dgnSite()
        public void Site()
        {
            int best = -1, w = land.W; double bd = 1e9;
            foreach (int c in reef.Cells)
            {
                int i = c % w, j = c / w; double x = i + .5, z = j + .5, dp = LandShape.WATER - land.SampleY(x, z);
                double sc = (dp < .28 || dp > 1.3 ? 10 : 0) + Math.Abs(dp - .45) + (moray.Init && TerraMath.JsHypot(x - moray.Rx, z - moray.Rz) < 1.5 ? 10 : 0)
                    + (amf.Init && TerraMath.JsHypot(x - amf.X, z - amf.Z) < 1.2 ? 10 : 0) + .002 * TerraMath.Hash(i * 3.1, j * .7);
                if (sc < bd) { bd = sc; best = c; }
            }
            if (best < 0) { Init = false; return; }
            Cx = best % w + .5; Cz = Math.Floor((double)best / w) + .5; Dep = LandShape.WATER - land.SampleY(Cx, Cz); G.Clear();
            for (int q = 0; q < 160 && G.Count < NG; q++)
            {
                double a = TerraMath.Hash(q * 1.7, 3.1) * 6.283, r = Math.Sqrt(TerraMath.Hash(q * 2.3, 5.7)) * .9, x = Cx + Math.Cos(a) * r, z = Cz + Math.Sin(a) * r;
                if (!In(x, z)) continue;
                G.Add(new Blade { X = x, Z = z, Y = land.SampleY(x, z), Len = .7 + .3 * TerraMath.Hash(q, 9.1), Ph = q * 1.3 });
            }
            X = Cx; Z = Cz; H = TerraMath.Hash(best, 1.1) * 6.283; Tx = X; Tz = Z; St = Doing.Graze; Init = true;
        }

        // dgnPick(): a spot of the patch to creep to
        void Pick()
        {
            for (int n = 0; n < 8; n++)
            {
                double a = Rand() * 6.283, r = Rand() * .7, x = Cx + Math.Cos(a) * r, z = Cz + Math.Sin(a) * r;
                if (In(x, z)) { Tx = x; Tz = z; return; }
            }
            Tx = Cx; Tz = Cz;
        }

        // dgnBreath(): up to breathe, while grazing
        public bool Breath()
        {
            if (!Init || St != Doing.Graze) return false;
            St = Doing.Up; Bn = 30 + Rand() * 15; Breaths++;
            return true;
        }

        void Hide() { Shown = false; NBlade = NPuff = NSpray = 0; }

        // updateDgn431(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!ReferenceEquals(reef.Cells, seen))
            {
                seen = reef.Cells;
                if (seen.Count == 0) Init = false;
                else if (!Init || !In(Cx, Cz)) Site();
            }
            bool on = Init && reef.Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double kk = K, m = ReducedMotion ? 0 : 1, S = SIZE * kk, fl = land.SampleY(X, Z), low = fl + .09 * S, top = LandShape.WATER - .05 * S;
            double ty = low, tp = -.12, beat = .6;
            if (!Hold)
            {
                double dd = d * m; Tt += dd;
                if (St == Doing.Graze)
                {
                    if ((Bn -= d) <= 0) Breath();
                    double dx = Tx - X, dz = Tz - Z, L = TerraMath.JsHypot(dx, dz);
                    if (L < .05) Pick();
                    else
                    {
                        double dh = Math.Atan2(dz, dx) - H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); H += dh * Math.Min(1, d * 1.2);
                        if (Math.Abs(dh) < .8)
                        {
                            double v = Math.Min(L, .06 * dd), nx = X + dx / L * v, nz = Z + dz / L * v;
                            if (In(nx, nz)) { X = nx; Z = nz; } else Pick();
                        }
                    }
                    Em += dd * 2.5;
                    while (Em >= 1)
                    {
                        Em--;
                        if (Pf.Count < NP) { double c = Math.Cos(H), s = Math.Sin(H); Pf.Add(new Puff { X = X + c * .33 * S, Y = fl + .03, Z = Z + s * .33 * S, Age = 0 }); }
                    }
                }
                else if (St == Doing.Up)
                {
                    ty = top; tp = .45; beat = 2.2;
                    if (Y > top - .03)
                    {
                        St = Doing.Breathe; T = 2.5;
                        if (CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10) Tone?.Invoke(180, .35, .03, "triangle", -60, 0);
                        for (int q = 0; q < 10; q++)
                        {
                            double a = Rand() * 6.283, c = Math.Cos(H), s = Math.Sin(H), vy = .5 + Rand() * .4;
                            Sp.Add(new Puff { X = X + c * .3 * S, Y = LandShape.WATER + .02, Z = Z + s * .3 * S, Vx = Math.Cos(a) * .15, Vy = vy, Vz = Math.Sin(a) * .15, Age = 0 });
                        }
                        if (!Said && CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                        }
                    }
                }
                else if (St == Doing.Breathe) { ty = top; tp = 0; beat = .3; if ((T -= d) <= 0) St = Doing.Down; }
                else { ty = low; tp = -.5; beat = 1.6; if (Y < low + .03) { St = Doing.Graze; Pick(); } }
                if (St == Doing.Up || St == Doing.Breathe) ty = top;
                double y0 = Y != 0 ? Y : low; Y = y0 + (ty - y0) * Math.Min(1, dd * (St == Doing.Graze ? 2 : .9));
                Pitch += (tp - Pitch) * Math.Min(1, dd * 2); Fluke += dd * beat * 3;
                double mx = X + Math.Cos(H) * .33 * S, mz = Z + Math.Sin(H) * .33 * S;
                foreach (var g in G)
                {
                    if (St == Doing.Graze && TerraMath.JsHypot(g.X - mx, g.Z - mz) < .2)
                    {
                        if (g.Len > .35) { g.Len = Math.Max(.3, g.Len - dd * .5); if (g.Len <= .35) Grazed++; }
                    }
                    else g.Len = Math.Min(1, g.Len + dd * .02);
                }
                foreach (var p in Pf) { p.Age += dd; p.Y += .05 * dd; }
                Pf.RemoveAll(p => !(p.Age < 2));
                foreach (var p in Sp) { p.Age += dd; p.Vy -= 3 * dd; p.X += p.Vx * dd; p.Y += p.Vy * dd; p.Z += p.Vz * dd; }
                Sp.RemoveAll(p => !(p.Age < 1 && p.Y > LandShape.WATER - .02));
            }
            if (Y == 0) Y = low;
            double y = Math.Max(fl + .07 * S, Math.Min(top, Y)), ox = TerraMath.Wdx(X, Z), oz = TerraMath.Wdz(X, Z);
            BodyAt[0] = X + ox; BodyAt[1] = y; BodyAt[2] = Z + oz; BodyAt[3] = -H; BodyAt[4] = 0; BodyAt[5] = Pitch; BodyAt[6] = S;
            TailA = .35 * Math.Sin(Fluke);
            int n = 0;
            foreach (var g in G)
            {
                var o = BladeAt[n++];
                o[0] = g.X + TerraMath.Wdx(g.X, g.Z); o[1] = g.Y - .01; o[2] = g.Z + TerraMath.Wdz(g.X, g.Z);
                o[3] = g.Ph; o[4] = .25 * Math.Sin(Tt * 1.1 + g.Ph); o[5] = .2 * Math.Sin(Tt * .8 + g.Ph * .7); o[6] = kk * 1.3; o[7] = kk * 1.3 * g.Len; o[8] = kk * 1.3;
            }
            NBlade = n; n = 0;
            foreach (var p in Pf)
            {
                double f = p.Age / 2, sc = kk * (.6 + 1.6 * f) * (1 - f * .7);
                var o = PuffAt[n++]; o[0] = p.X + ox; o[1] = p.Y; o[2] = p.Z + oz; o[3] = sc;
            }
            NPuff = n; n = 0;
            foreach (var p in Sp)
            {
                if (n >= NS) break;
                var o = SprayAt[n++]; o[0] = p.X + ox; o[1] = p.Y; o[2] = p.Z + oz; o[3] = kk;
            }
            NSpray = n;
            Shown = true;
        }
    }
}
