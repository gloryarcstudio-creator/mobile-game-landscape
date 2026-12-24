// Rock hyraxes on the Smoky Hill (step U344), the prototype's updateDmn467 (DMN, dmnFar, dmnSite, dmnCrev, dmnOk, dmnEagle): every
// 8 s until found, the place is looked for: warm-land cells 4–9.5 from the crater, good ground (as the agamas') on one step and flat
// (agmLvl), away from the other warm-land scenes (agmFar), 3 from the agamas' rocks and 2.5 from the pangolin, the porcupine, the
// sunbirds and the leopard, with one same-step flat neighbour of 8 at least; nearest 6.5 from the crater and with more such
// neighbours first. A pile of three warm rocks with a dark crevice. Four hyraxes bask on the rock tops; the sentinel sits up and
// looks about. Every 25–35 s (or on Eagle()) a black eagle glides in (from 6 out to 2.2, 1.8 over the highest ground within 7.5, 2.6
// over the rocks at least) and circles twice; 3 s after it comes the sentinel squeaks, they all run into the crevice and vanish; 2 s
// after the eagle has gone the sentinel peeks out (2 s, toward the view), then they climb back. Shown while land 7 is open, the view
// under 30 and the place within 14 of it; it fades in and out. The chronicle and a message on the first hide seen near. Looks and
// sound.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Hyraxes
    {
        public const string CHRON = "dmn467";       // «На склоне Дымной горы даманы грелись на камнях, а когда над ними закружил орёл, разом юркнули в щель»
        public const string SEEN_T = "Даманы спрятались от орла";
        public const double SIZE = 1.2;             // DMN_S
        public const int PH3 = 100, N = 4;          // the warm lands' first row; hyraxes
        public static readonly double[][] ROCKS = { new[] { 0, 0, .3, .7 }, new[] { .33, -.08, .21, .8 }, new[] { -.24, -.2, .18, .85 } };   // DMN_R: x, z, size, height
        static readonly double[] HEAD = { .5, 1.1, 2.6, 3.6 };   // their headings on the rocks
        static readonly int[][] NB = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 }, new[] { 1, 1 }, new[] { -1, 1 }, new[] { 1, -1 }, new[] { -1, -1 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public bool Hold;                           // frozen (G.dmnHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Bask, Alarm, Run, Hidden, Peek, Back }
        public enum Flying { None, In, Circle, Out }
        public sealed class Hyrax { public int Q; public double HomeX, HomeY, HomeZ, X, Y, Z, H, Vis = 1, Sit, Ph; }
        public sealed class Bird { public bool On; public double U, A, R = 6, H, Y0, T; public Flying St; }

        // DMN
        public double K, Chk, X, Z, Y, Dc, T, Et = 25, MaxOff, MinUp = 9, EMin = 9, Tt;
        public int Sites, Lv, Nb, Alarms, Hides, Peeks, Backs;
        public bool Init, Said;
        public Doing St;
        public List<Hyrax> H = new List<Hyrax>();
        public readonly Bird E = new Bird();
        public readonly int[] Why = new int[6];     // DMN.why: warm land, good, 4–9.5 from the crater, flat, far, a flat neighbour
        // drawn while Shown: the rocks at RockAt [x, y, z, size]; NBody hyraxes at BodyAt [x, y, z, turn about y, about z, size x, y,
        // z] (Euler XYZ); while EagleShown the eagle at EagleAt [x, y, z, turn about y, about x, size] (Euler YXZ)
        public bool Shown, EagleShown;
        public int NBody;
        public readonly double[] RockAt = new double[4], EagleAt = new double[6];
        public readonly double[][] BodyAt = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly Agamas agm; readonly Pangolin pgl; readonly Porcupine dkb; readonly Sunbirds nkt; readonly Leopard leo;

        public Hyraxes(LandShape land, Lands lands, Agamas agm, Pangolin pgl, Porcupine dkb, Sunbirds nkt, Leopard leo, int seed = 467)
        {
            this.land = land; this.lands = lands; this.agm = agm; this.pgl = pgl; this.dkb = dkb; this.nkt = nkt; this.leo = leo;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) BodyAt[k] = new double[8];
        }

        // dmnFar(x, z)
        public bool Far(double x, double z)
        {
            if (agm.Far(x, z) != 0) return false;
            if (agm.Init && TerraMath.JsHypot(x - agm.X, z - agm.Z) < 3) return false;
            if (pgl.Init && TerraMath.JsHypot(x - pgl.X, z - pgl.Z) < 2.5) return false;
            if (dkb.Init && TerraMath.JsHypot(x - dkb.X, z - dkb.Z) < 2.5) return false;
            if (nkt.Init && TerraMath.JsHypot(x - nkt.X, z - nkt.Z) < 2.5) return false;
            if (leo.Init && TerraMath.JsHypot(x - leo.X, z - leo.Z) < 2.5) return false;
            return true;
        }

        // dmnSite()
        void Site()
        {
            Sites++;
            double bs = 1e9; double[] best = null;
            Array.Clear(Why, 0, Why.Length);
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 7) continue;
                    Why[0]++;
                    double x = i + .5, z = j + .5;
                    if (!agm.Good(x, z)) continue;
                    Why[1]++;
                    double dc = TerraMath.JsHypot(x - SmokingHill.X, z - SmokingHill.Z);
                    if (dc < 4 || dc > 9.5) continue;
                    Why[2]++;
                    int lv = land.Heights[c];
                    if (!agm.Lvl(x, z, lv)) continue;
                    Why[3]++;
                    if (!Far(x, z)) continue;
                    Why[4]++;
                    int n = 0; foreach (var o in NB) if (agm.Lvl(x + o[0], z + o[1], lv)) n++;
                    if (n < 1) continue;
                    Why[5]++;
                    double sc = Math.Abs(dc - 6.5) - .3 * n + .01 * TerraMath.Hash(i * 1.9, j * 2.9);
                    if (sc < bs) { bs = sc; best = new[] { x, z, lv, dc, n }; }
                }
            if (best == null) { Init = false; return; }   // «Нет камней для даманов»
            X = best[0]; Z = best[1]; Lv = (int)best[2]; Dc = best[3]; Nb = (int)best[4]; Y = land.Underfoot(X, Z);
            H = new List<Hyrax>();
            for (int q = 0; q < N; q++)
            {
                var r = ROCKS[q == 3 ? 0 : q]; double top = Y - .04 + r[2] * r[3] * 1.45;
                double px = q == 3 ? X + r[0] - .2 : X + r[0] + (q != 0 ? .03 : 0), py = q == 3 ? Y - .04 + r[2] * r[3] * 1.05 : top, pz = q == 3 ? Z + r[1] - .12 : Z + r[1];
                H.Add(new Hyrax { Q = q, HomeX = px, HomeY = py, HomeZ = pz, X = px, Y = py, Z = pz, H = HEAD[q], Vis = 1, Sit = 0, Ph = q * 1.9 });
            }
            St = Doing.Bask; T = 0; Et = 25; E.On = false; Init = true;
        }

        // dmnCrev(): the crevice's mouth
        public double[] Crev()
        {
            double x = X + .2, z = Z + .26;
            return new[] { x, Math.Max(Y, land.Underfoot(x, z)) + .02, z };
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // dmnOk

        // dmnEagle() (G.dmnEagle): false when there are no hyraxes or the eagle is already here
        public bool Eagle()
        {
            if (!Init) return false;                // «Нет даманов»
            if (E.On || St != Doing.Bask) return false;   // «Орёл уже здесь»
            double g = Y;
            for (int q = 0; q < 24; q++)
                foreach (double r in new[] { 2.2, 3.5, 5, 6.5, 7.5 }) g = Math.Max(g, land.Underfoot(X + Math.Cos(q * .2618) * r, Z + Math.Sin(q * .2618) * r));
            E.On = true; E.U = 0; E.A = Rand() * 6.283; E.R = 6; E.H = 0; E.Y0 = Math.Max(Y + 2.6, g + 1.8); E.St = Flying.In;
            return true;
        }

        // go(f, tx, ty, tz, sp): a step toward there; true when there
        static bool Go(Hyrax f, double tx, double ty, double tz, double sp, double d)
        {
            double dx = tx - f.X, dy = ty - f.Y, dz = tz - f.Z, L = TerraMath.JsHypot(dx, dy, dz);
            if (L < .01) return true;
            double v = Math.Min(L, sp * d); f.X += dx / L * v; f.Y += dy / L * v; f.Z += dz / L * v;
            if (TerraMath.JsHypot(dx, dz) > .01) f.H = Math.Atan2(dz, dx);
            return false;
        }

        // updateDmn467(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Shown = EagleShown = false; NBody = 0; return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = EagleShown = false; NBody = 0; return; }
            double S = SIZE * K; var C = Crev();
            bool near = CamDist() < 22 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 9;
            if (!Hold)
            {
                Tt += d;
                if (E.On)
                {
                    E.U += d;
                    if (E.St == Flying.In) { E.R = Math.Max(2.2, 6 - E.U * 1.4); if (E.R <= 2.2) { E.St = Flying.Circle; E.T = 0; } }
                    else if (E.St == Flying.Circle) { E.T += d; if (E.T >= 2 * 6.283 / .9) { E.St = Flying.Out; E.T = 0; } }
                    else { E.T += d; E.R += 1.6 * d; E.H += .5 * d; if (E.T >= 3) E.On = false; }
                    E.A += (.9 * 2.2 / Math.Max(2.2, E.R)) * d;
                }
                if (St == Doing.Bask)
                {
                    foreach (var f in H)
                    {
                        f.Vis = 1; f.X = f.HomeX; f.Y = f.HomeY; f.Z = f.HomeZ; f.Sit = f.Q == 0 ? .5 + .5 * Math.Sin(Tt * .4) : 0;
                        f.H += (f.Q == 0 ? .5 * Math.Sin(Tt * .6) : .08 * Math.Sin(Tt * .3 + f.Ph)) * d;
                    }
                    if (!E.On && (Et -= d) <= 0) { Et = 25 + Rand() * 10; Eagle(); }
                    if (E.On && E.U >= 3 && E.St != Flying.Out) { St = Doing.Alarm; T = .6; Alarms++; if (near) Tone?.Invoke(2400, .08, .02, "square", 600, 0); }
                }
                else if (St == Doing.Alarm)
                {
                    T -= d; H[0].Sit = 1;
                    if (T <= 0) { St = Doing.Run; if (near) Tone?.Invoke(2600, .06, .015, "square", 500, .12); }
                }
                else if (St == Doing.Run)
                {
                    bool all = true;
                    foreach (var f in H)
                    {
                        if (f.Vis <= 0) continue;
                        all = false; f.Sit = 0;
                        if (Go(f, C[0], C[1], C[2], .9, d)) f.Vis = Math.Max(0, f.Vis - d * 4);
                        else if (TerraMath.JsHypot(f.X - C[0], f.Z - C[2]) < .12) f.Vis = Math.Max(0, f.Vis - d * 3);
                    }
                    if (all)
                    {
                        St = Doing.Hidden; T = 2; Hides++;
                        if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                }
                else if (St == Doing.Hidden)
                {
                    if (!E.On) { T -= d; if (T <= 0) { St = Doing.Peek; T = 2; Peeks++; } }
                    else T = 2;
                }
                else if (St == Doing.Peek)
                {
                    T -= d; var f = H[0];
                    f.X = C[0]; f.Y = C[1]; f.Z = C[2]; f.H = Math.Atan2(CamPZ() - C[2], CamPX() - C[0]); f.Vis = Math.Min(.6, f.Vis + d);
                    if (T <= 0) { St = Doing.Back; foreach (var g in H) { g.X = C[0]; g.Y = C[1]; g.Z = C[2]; } }
                }
                else
                {
                    bool all = true;
                    foreach (var f in H) { f.Vis = Math.Min(1, f.Vis + d * 2); if (!Go(f, f.HomeX, f.HomeY, f.HomeZ, .5, d)) all = false; }
                    if (all) { St = Doing.Bask; Backs++; foreach (var f in H) f.H = HEAD[f.Q]; }
                }
                foreach (var f in H)
                    if (f.Vis > 0) { MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(f.X - X, f.Z - Z)); MinUp = Math.Min(MinUp, f.Y - land.Underfoot(f.X, f.Z)); }
                if (E.On) EMin = Math.Min(EMin, E.Y0 + E.H - land.Underfoot(X + Math.Cos(E.A) * E.R, Z + Math.Sin(E.A) * E.R));
            }
            Shown = true;
            RockAt[0] = X; RockAt[1] = Y - .04; RockAt[2] = Z; RockAt[3] = K;
            int n = 0;
            foreach (var f in H)
            {
                if (f.Vis <= .02 || n >= N) continue;
                double v = S * f.Vis; var o = BodyAt[n++];
                o[0] = f.X; o[1] = f.Y; o[2] = f.Z; o[3] = -f.H; o[4] = .5 * f.Sit; o[5] = v; o[6] = v * (1 + .1 * f.Sit); o[7] = v;
            }
            NBody = n;
            EagleShown = E.On;
            if (E.On)
            {
                double fd = Math.Min(1, E.U / 1.5) * (E.St == Flying.Out ? Math.Max(0, 1 - E.T / 3) : 1);
                EagleAt[0] = X + Math.Cos(E.A) * E.R; EagleAt[1] = E.Y0 + E.H; EagleAt[2] = Z + Math.Sin(E.A) * E.R; EagleAt[3] = -(E.A + Math.PI / 2); EagleAt[4] = -.35; EagleAt[5] = 1.6 * K * fd;
            }
        }
    }
}
