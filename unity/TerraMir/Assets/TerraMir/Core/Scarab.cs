// A dung beetle on the warm land's meadow (step U312), the prototype's updateScb435 (SCB, scbFar, scbSite, scbRoute, scbOk, scbNow):
// every 6 s while no beetle is about the dung pat is checked: the open flat cell of the warm land (as the meerkats' srkGood) with the
// most such cells in its 3×3 (7 or more), kept 3 from the zebras', elephants', giraffes', meerkats', rhino's and warthogs' spots, 2.5
// from the weavers' tree and the warm spring, 6 from the smoking hill and 5 from the lake. A beetle (2.2 times true size) flies in
// from 3 away, lands by the pat and shapes a ball (it grows over 5 s while the beetle circles it), then rolls it .1 a second to a
// spot 1.2–1.8 away (open ground, a clear walk), head down and walking backwards behind the turning ball; every 4–6 s it climbs on
// top and turns round once (2 s); at the spot it digs 4 s (ball and beetle sink, earth specks fly). 12–20 s later (or Now()) a new
// beetle flies in. Shown while land 7 is open, the view under 22 and the pat within 10 of it; it fades in and out. The chronicle
// and a message on the first roll seen near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Scarab
    {
        public const string CHRON = "scb435";       // «На лугу Тёплой земли жук-скарабей катит навозный шарик»
        public const string SEEN_T = "Скарабей катит шарик!";
        public const double SIZE = 2.2;             // SCB_S
        public const int ND = 16, PH3 = 100;        // scbD's count; the warm lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool ReducedMotion, Hold;            // Hold: frozen (G.scbHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Gone, Fly, Make, Roll, Dance, Dig }
        public sealed class Speck { public double X, Y, Z, Vx, Vy, Vz, Age; }

        // SCB
        public double K, Chk, T = 2, Tt, X, Y, Z, H, Pitch, Bx, Bz, Br, Ba, Ax, Az, Grow, Sink, U, Dn = 4;
        public int Sites, Balls, Dances, Buried;
        public bool Init, Said;
        public Doing St;
        public double[] C = { 0, 0 }, To = { 0, 0 }, F;   // the pat, where the ball goes (SCB.T), where it flies in from
        public List<Speck> D = new List<Speck>();
        // drawn while Shown: the pat at PatAt [x, y, z, size]; while BallShown the ball at BallAt [x, y, z, turn about y, 0, roll about
        // z, size] (Euler YXZ); while BodyShown the beetle at BodyAt [x, y, z, turn about y, 0, pitch about z, size] (Euler YXZ), and
        // while flying its two wings moved (0, .03, ±.008) and turned ±WingA about x (the left one then moved -.028 along x and turned
        // half round about y); NSpeck specks at SpeckAt [x, y, z] sized SpeckS
        public bool Shown, BallShown, BodyShown, Wings;
        public int NSpeck;
        public double WingA, SpeckS;
        public readonly double[] PatAt = new double[4], BallAt = new double[7], BodyAt = new double[7];
        public readonly double[][] SpeckAt = new double[ND][];
        readonly LandShape land; readonly Lands lands; readonly Elephants ele; readonly Zebras zbr; readonly Giraffes grf; readonly Meerkats srk; readonly Rhino rhn; readonly Warthogs wtg; readonly Weavers wvr; readonly WarmSpring spring;

        public Scarab(LandShape land, Lands lands, Elephants ele, Zebras zbr, Giraffes grf, Meerkats srk, Rhino rhn, Warthogs wtg, Weavers wvr, WarmSpring spring, int seed = 435)
        {
            this.land = land; this.lands = lands; this.ele = ele; this.zbr = zbr; this.grf = grf; this.srk = srk; this.rhn = rhn; this.wtg = wtg; this.wvr = wvr; this.spring = spring;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < ND; k++) SpeckAt[k] = new double[3];
        }

        // scbFar(x, z)
        public bool Far(double x, double z)
        {
            var P = new List<double[]>();
            if (zbr.Init) { P.Add(zbr.A); P.Add(zbr.B); }
            if (ele.Init) { P.Add(ele.Hp); P.Add(ele.Sp); }
            if (grf.Init) P.AddRange(grf.S);
            if (srk.Init) P.AddRange(srk.M);
            if (rhn.Init) { P.Add(rhn.Hm); P.Add(rhn.P); }
            if (wtg.Init) P.Add(wtg.N);
            foreach (var p in P) if (TerraMath.JsHypot(x - p[0], z - p[1]) < 3) return false;
            if (wvr.Init && TerraMath.JsHypot(x - wvr.Tx, z - wvr.Tz) < 2.5) return false;
            double tx = spring.C != null ? spring.C[0] : 36.5, tz = spring.C != null ? spring.C[1] : 115.5;
            return TerraMath.JsHypot(x - tx, z - tz) > 2.5 && TerraMath.JsHypot(x - SmokingHill.X, z - SmokingHill.Z) > 6 && TerraMath.JsHypot(x - Elephants.LX, z - Elephants.LZ) > 5;
        }

        // scbSite()
        public bool Site()
        {
            Sites++;
            double[] best = null; double bn = 0;
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    if (land.Region[land.Idx(i, j)] != 7) continue;
                    double x = i + .5, z = j + .5;
                    if (!srk.Good(x, z) || !Far(x, z)) continue;
                    double n = .01 * TerraMath.Hash(i * 2.7, j * 1.1);
                    for (int b = -1; b <= 1; b++) for (int a = -1; a <= 1; a++) if (srk.Good(x + a, z + b)) n++;
                    if (n > bn) { bn = n; best = new[] { x, z }; }
                }
            if (best == null || bn < 7) { Init = false; return false; }
            C = best; St = Doing.Gone; T = 2; Init = true;
            return true;
        }

        // scbRoute(): where the ball goes, 1.2–1.8 from the pat over open ground
        void Route()
        {
            for (int n = 0; n < 14; n++)
            {
                double a = Rand() * 6.283, r = n < 10 ? 1.2 + Rand() * .6 : .8, x = C[0] + Math.Cos(a) * (r + .22), z = C[1] + Math.Sin(a) * (r + .22);
                if (srk.Good(x, z) && grf.Path(C[0], C[1], x, z)) { To = new[] { x, z }; return; }
            }
            To = new[] { C[0] + .5, C[1] };
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 22 && TerraMath.JsHypot(C[0] - CamX(), C[1] - CamZ()) < 10;   // scbOk

        // scbNow(): a beetle flies in now
        public bool Now()
        {
            if (!Init || St != Doing.Gone) return false;
            T = 0;
            return true;
        }

        void Hide() { Shown = BallShown = BodyShown = Wings = false; NSpeck = 0; }

        // updateScb435(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; D.Clear(); } Hide(); return; }
            if ((Chk -= d) <= 0)
            {
                Chk = 6;
                if (!Init || (St == Doing.Gone && !srk.Good(C[0], C[1]))) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double kk = K, m = ReducedMotion ? 0 : 1, S = SIZE * kk, R = .045 * S;
            if (!Hold)
            {
                double dd = d * m; Tt += dd;
                if (St == Doing.Gone)
                {
                    if ((T -= d) <= 0)
                    {
                        double a = Rand() * 6.283;
                        F = new[] { C[0] + Math.Cos(a) * 3, land.Underfoot(C[0], C[1]) + 1.2, C[1] + Math.Sin(a) * 3 }; U = 0; St = Doing.Fly; Grow = 0; Sink = 0; Route();
                        Ax = Math.Cos(a) * .16; Az = Math.Sin(a) * .16; Bx = C[0] + Ax; Bz = C[1] + Az; H = a + Math.PI;
                    }
                }
                else if (St == Doing.Fly)
                {
                    U = Math.Min(1, U + dd / 2.5);
                    double e = U, tx = C[0] + Ax * 1.6, tz = C[1] + Az * 1.6, ty = land.Underfoot(tx, tz);
                    X = F[0] + (tx - F[0]) * e; Z = F[2] + (tz - F[2]) * e; Y = F[1] + (ty - F[1]) * e + Math.Sin(Math.PI * e) * .3; H = Math.Atan2(tz - F[2], tx - F[0]); Pitch = 0;
                    if (e >= 1) { St = Doing.Make; T = 5; }
                }
                else if (St == Doing.Make)
                {
                    Grow = Math.Min(1, Grow + dd / 5);
                    double a = Tt * 1.3, r = R * Grow + .035 * S;
                    X = Bx + Math.Cos(a) * r; Z = Bz + Math.Sin(a) * r; Y = land.Underfoot(X, Z); H = a + Math.PI; Pitch = -.2;
                    if ((T -= d) <= 0) { St = Doing.Roll; Balls++; Dn = 4 + Rand() * 2; }
                }
                else if (St == Doing.Roll || St == Doing.Dance)
                {
                    double dx = To[0] - Bx, dz = To[1] - Bz, L = TerraMath.JsHypot(dx, dz);
                    if (St == Doing.Roll)
                    {
                        if (L < .03) { St = Doing.Dig; T = 4; }
                        else
                        {
                            double v = Math.Min(L, .1 * dd), ux = dx / L, uz = dz / L;
                            Bx += ux * v; Bz += uz * v; Ba += v / R; Br = Math.Atan2(uz, ux);
                            X = Bx - ux * (R + .03 * S); Z = Bz - uz * (R + .03 * S); Y = land.Underfoot(X, Z); H = Math.Atan2(-uz, -ux); Pitch = -.75;
                            if ((Dn -= d) <= 0) { St = Doing.Dance; T = 2; Dances++; }
                            if (!Said && CamDist() < 16 && TerraMath.JsHypot(Bx - CamX(), Bz - CamZ()) < 6)
                            {
                                Said = true;
                                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                            }
                        }
                    }
                    else
                    {
                        X = Bx; Z = Bz; Y = land.Underfoot(Bx, Bz) + 2 * R * .94; H += dd * Math.PI; Pitch = 0;
                        if ((T -= d) <= 0) { St = Doing.Roll; Dn = 4 + Rand() * 2; }
                    }
                }
                else if (St == Doing.Dig)
                {
                    Sink = Math.Min(1, Sink + dd / 4);
                    X = Bx + Math.Cos(Tt * 2) * .02; Z = Bz + Math.Sin(Tt * 2) * .02; Y = land.Underfoot(X, Z) + R * .5; Pitch = -.5;
                    if (Rand() < dd * 8 && D.Count < ND)
                    {
                        double a = Rand() * 6.283;
                        var p = new Speck { X = Bx, Y = land.Underfoot(Bx, Bz) + .01, Z = Bz, Vx = Math.Cos(a) * .25 };
                        p.Vy = .4 + Rand() * .3; p.Vz = Math.Sin(a) * .25; D.Add(p);
                    }
                    if ((T -= d) <= 0) { St = Doing.Gone; T = 12 + Rand() * 8; Buried++; }
                }
                foreach (var p in D) { p.Age += dd; p.Vy -= 2.5 * dd; p.X += p.Vx * dd; p.Y += p.Vy * dd; p.Z += p.Vz * dd; }
                D.RemoveAll(p => !(p.Age < 1 && p.Y > land.Underfoot(p.X, p.Z) - .01));
            }
            Shown = true;
            PatAt[0] = C[0]; PatAt[1] = land.Underfoot(C[0], C[1]) + .004; PatAt[2] = C[1]; PatAt[3] = kk * 1.2;
            BallShown = BodyShown = Wings = false;
            if (St != Doing.Gone)
            {
                double sk = Sink, gy = land.Underfoot(Bx, Bz), br = R * Math.Max(.05, Grow);
                if (Grow > 0)
                {
                    BallShown = true;
                    BallAt[0] = Bx; BallAt[1] = gy + br * .92 - sk * 2.2 * br; BallAt[2] = Bz; BallAt[3] = -Br; BallAt[4] = 0; BallAt[5] = -Ba; BallAt[6] = 2 * br;
                }
                if (!(St == Doing.Dig && sk > .7))
                {
                    double bob = St == Doing.Roll ? .004 * S * Math.Abs(Math.Sin(Tt * 12)) : 0, ys = Y - (St == Doing.Dig ? sk * R * 1.5 : 0) + bob;
                    BodyShown = true;
                    BodyAt[0] = X; BodyAt[1] = ys; BodyAt[2] = Z; BodyAt[3] = -H; BodyAt[4] = 0; BodyAt[5] = Pitch; BodyAt[6] = S;
                    if (St == Doing.Fly) { Wings = true; WingA = .9 * Math.Sin(Tt * 60); }
                }
            }
            int n = 0;
            foreach (var p in D) { var o = SpeckAt[n++]; o[0] = p.X; o[1] = p.Y; o[2] = p.Z; }
            NSpeck = n; SpeckS = kk;
        }
    }
}
