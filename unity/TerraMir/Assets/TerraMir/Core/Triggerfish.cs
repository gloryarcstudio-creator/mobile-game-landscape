// A Picasso triggerfish in the atoll's lagoon (step U329), the prototype's updateSpn452 (SPN, spnFree, spnSite, spnOk, spnGo,
// spnSwim, spnPuff): each time the reef looks at the lagoon again (and kept while it stays in it) the place is looked for: lagoon
// points (4×4 per reef cell) .4–1 deep, no coral within .3, .8 from the garden eels, the goby, the lionfish's coral, the moray's
// rock, the anemone, the dugong's meadow and the mantis shrimp, with 3 or more of 8 points .45 out free; depth nearest .65 and
// fewest land points 1.2 out first. Urchin spots: free points .2–.45 from the middle. The fish (cream, a black mask band, blue
// stripes, yellow lips; drawn 2.2 times true size) patrols a .25 loop .14 over the sand; every 15–25 s (or on Go()) it swims to
// the urchin, tips head down and blows 3 jets .6 s apart (sand puffs, the urchin rocks), the urchin rolls over in .5 s, the fish
// bites for 3 s (the urchin shrinks, bits of spine fall) and swims off; a new urchin grows on the next spot 15 s later. Shown
// with the reef; it fades in and out. The chronicle and a message on the first flip seen near. Looks and sound only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Triggerfish
    {
        public const string CHRON = "spn452";       // «Рыба-спинорог в лагуне атолла струёй воды перевернула морского ежа и съела его»
        public const string SEEN_T = "Спинорог перевернул морского ежа";
        public const double SIZE = 2.2;             // SPN_S
        public const int ND = 14;                   // spnD's count
        public static readonly int DUST = 0xe8dcc0; // spnD's colour (at .7)
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.spnHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Patrol, Go, Blow, Roll, Bite }
        public sealed class Urchin { public bool On = true; public double G = 1, Flip, Rock, Eat, Back; }
        public sealed class Puff { public double X, Y, Z, Vx, Vy, Vz, L = 1.4; }

        // SPN
        public double K, X, Z, Dep, T = 18, A, Fx, Fy, Fz, H, Bt, Tt, MinY = 9, MaxY = -9;
        public int Sites, Ui, N, Blows, Flips, Meals, Puffs;
        public bool Init, Said;
        public Doing St;
        public List<double[]> U = new List<double[]>();   // the urchin spots [x, z]
        public readonly Urchin Ur = new Urchin();
        public List<Puff> Dust = new List<Puff>();
        List<int> seen;                             // SPN.ref: the lagoon list last seen
        // drawn while Shown: the fish at BodyAt [x, y, z, turn about y, 0, tilt about z, size] (Euler YXZ); its two fins moved (.01,
        // -.005, ±.024) and turned ±(.4 + Fin) about y; the tail moved (-.075, 0, 0) and turned TailY about y; while UrchinShown the
        // urchin at UrchinAt [x, y, z, turn about x, about z, size] (Euler XYZ), then moved (0, -.022, 0); NDust puffs at DustAt [x,
        // y, z, size]
        public bool Shown, UrchinShown;
        public int NDust;
        public double Fin, TailY;
        public readonly double[] BodyAt = new double[7], UrchinAt = new double[6];
        public readonly double[][] DustAt = new double[ND][];
        readonly LandShape land; readonly CoralReef reef; readonly ReefShark shark; readonly MorayEel mrn; readonly ClownFish amf; readonly Dugong dgn; readonly Parrotfish prf; readonly GardenEels gel; readonly GobyShrimp gby; readonly Lionfish lnf; readonly MantisShrimp rkb;

        public Triggerfish(LandShape land, CoralReef reef, ReefShark shark, MorayEel mrn, ClownFish amf, Dugong dgn, Parrotfish prf, GardenEels gel, GobyShrimp gby, Lionfish lnf, MantisShrimp rkb, int seed = 452)
        {
            this.land = land; this.reef = reef; this.shark = shark; this.mrn = mrn; this.amf = amf; this.dgn = dgn; this.prf = prf; this.gel = gel; this.gby = gby; this.lnf = lnf; this.rkb = rkb;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < ND; k++) DustAt[k] = new double[4];
        }

        // spnFree(x, z, r): in the lagoon, .3–1.1 of water, r from the corals
        public bool Free(double x, double z, double r)
        {
            if (!shark.In(x, z)) return false;
            double dp = LandShape.WATER - land.SampleY(x, z);
            if (dp < .3 || dp > 1.1) return false;
            foreach (var p in prf.C) if (TerraMath.JsHypot(p.X - x, p.Z - z) < r) return false;
            return true;
        }

        // spnSite()
        void Site()
        {
            Sites++;
            double[] best = null; double bs = 1e9;
            foreach (int c in reef.Cells)
                for (int sb = 0; sb < 16; sb++)
                {
                    int i = c % land.W, j = c / land.W;
                    double x = i + .125 + .25 * (sb % 4), z = j + .125 + .25 * (sb / 4);
                    if (!Free(x, z, .3)) continue;
                    double dp = LandShape.WATER - land.SampleY(x, z);
                    if (dp < .4 || dp > 1) continue;
                    if (gel.Init && TerraMath.JsHypot(x - gel.Cx, z - gel.Cz) < .8 || gby.Init && TerraMath.JsHypot(x - gby.X, z - gby.Z) < .8 || lnf.Init && TerraMath.JsHypot(x - lnf.Cx, z - lnf.Cz) < .8
                        || mrn.Init && TerraMath.JsHypot(x - mrn.Rx, z - mrn.Rz) < .8 || amf.Init && TerraMath.JsHypot(x - amf.X, z - amf.Z) < .8 || dgn.Init && TerraMath.JsHypot(x - dgn.Cx, z - dgn.Cz) < .8
                        || rkb.Init && TerraMath.JsHypot(x - rkb.X, z - rkb.Z) < .8) continue;
                    int fr = 0;
                    for (int q = 0; q < 8; q++) { double a = q * .785; if (Free(x + Math.Cos(a) * .45, z + Math.Sin(a) * .45, .25)) fr++; }
                    if (fr < 3) continue;
                    int ln = 0;
                    for (int q = 0; q < 8; q++) { double a = q * .785; if (!shark.In(x + Math.Cos(a) * 1.2, z + Math.Sin(a) * 1.2)) ln++; }
                    double sc = Math.Abs(dp - .65) - fr * .02 + .25 * ln + .01 * TerraMath.Hash(x * 3.1, z * 1.7);
                    if (sc < bs) { bs = sc; best = new[] { x, z }; }
                }
            if (best == null) { Init = false; return; }   // «Нет места для спинорога»
            X = best[0]; Z = best[1]; Dep = LandShape.WATER - land.SampleY(best[0], best[1]);
            U = new List<double[]>();
            for (int q = 0; q < 10; q++)
            {
                double a = q * 2.39996, r = .22 + .2 * ((q * .618) % 1), x = X + Math.Cos(a) * r, z = Z + Math.Sin(a) * r;
                if (Free(x, z, .2)) U.Add(new[] { x, z });
            }
            if (U.Count < 2) { Init = false; return; }   // «Нет места для ежей»
            Ui = 0; Ur.On = true; Ur.G = 1; Ur.Flip = 0; Ur.Rock = 0; Ur.Eat = 0; Ur.Back = 0; St = Doing.Patrol; T = 18; A = 0;
            Fx = X + .25; Fz = Z; Fy = land.SampleY(Fx, Fz) + .14; MinY = 9; MaxY = -9; Init = true;
        }

        public bool Ok() => Init && reef.Ok();   // spnOk

        // spnGo() (G.spnGo): false when there is no fish, it is busy or there is no grown urchin
        public bool Go()
        {
            if (!Init) return false;                // «Нет спинорога»
            if (St != Doing.Patrol) return false;   // «Занят»
            if (!Ur.On || Ur.G < 1) return false;   // «Нет ежа»
            St = Doing.Go; Bt = 0;
            return true;
        }

        // spnSwim(tx, ty, tz, sp, d): true when there
        bool Swim(double tx, double ty, double tz, double sp, double d)
        {
            double dx = tx - Fx, dy = ty - Fy, dz = tz - Fz, L = TerraMath.JsHypot(dx, dy, dz);
            if (L < .02) return true;
            double v = Math.Min(L, sp * d); Fx += dx / L * v; Fy += dy / L * v; Fz += dz / L * v; Fy = Math.Max(Fy, land.SampleY(Fx, Fz) + .08);
            double hd = TerraMath.JsHypot(dx, dz);
            if (hd > .005) { double dh = Math.Atan2(dz, dx) - H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); H += dh * Math.Min(1, d * 4); }
            return false;
        }

        // spnPuff(x, z, n)
        void Blow(double x, double z, int n)
        {
            for (int q = 0; q < n; q++)
            {
                double a = Rand() * 6.283;
                var p = new Puff { X = x, Y = land.SampleY(x, z) + .02, Z = z, Vx = Math.Cos(a) * .12 };
                p.Vy = .08 + Rand() * .08; p.Vz = Math.Sin(a) * .12;
                Dust.Add(p);
            }
            Puffs++;
        }

        void Blank() { Shown = UrchinShown = false; NDust = 0; }

        // updateSpn452(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!ReferenceEquals(reef.Cells, seen))
            {
                seen = reef.Cells;
                if (reef.Cells.Count == 0) Init = false; else if (!Init || !shark.In(X, Z)) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Blank(); return; }
            double S = SIZE * K; var Us = U[Ui]; var u = Ur; double uy = land.SampleY(Us[0], Us[1]);
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            double pitch = 0;
            if (!Hold)
            {
                Tt += d; u.Rock = Math.Max(0, u.Rock - d * 3);
                if (St == Doing.Patrol)
                {
                    A += d * .12 / .25;
                    double tx = X + Math.Cos(A) * .25, tz = Z + Math.Sin(A) * .25;
                    Swim(tx, land.SampleY(tx, tz) + .14 + .03 * Math.Sin(Tt * .7), tz, .2, d);
                    if ((T -= d) <= 0) { T = 15 + Rand() * 10; Go(); }
                }
                else if (St == Doing.Go)
                {
                    Bt += d;
                    if (Bt > 12) { St = Doing.Patrol; T = 10; }
                    double a = Math.Atan2(Fz - Us[1], Fx - Us[0]), gx = Us[0] + Math.Cos(a) * .13, gz = Us[1] + Math.Sin(a) * .13;
                    if (Swim(gx, Math.Max(uy, land.SampleY(gx, gz)) + .09, gz, .2, d)) { St = Doing.Blow; N = 0; Bt = 0; }
                }
                else if (St == Doing.Blow)
                {
                    double pb = Bt; Bt += d;
                    if (pb < .25 && Bt >= .25) { Blows++; u.Rock = 1; Blow(Us[0], Us[1], 4); if (near) Tone?.Invoke(520, .08, .012, "sine", -260, 0); }
                    if (Bt >= .6) { Bt = 0; N++; if (N >= 3) { St = Doing.Roll; Bt = 0; } }
                }
                else if (St == Doing.Roll)
                {
                    u.Flip = Math.Min(1, u.Flip + d / .5);
                    if (u.Flip >= 1)
                    {
                        St = Doing.Bite; Bt = 0; Flips++;
                        if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                }
                else
                {
                    Bt += d; u.Eat = Math.Min(1, Bt / 3);
                    if (Rand() < d * 3) Blow(Us[0], Us[1], 1);
                    if (Bt >= 3) { Meals++; u.On = false; u.Back = 15; St = Doing.Patrol; T = 15 + Rand() * 10; A = Math.Atan2(Fz - Z, Fx - X); }
                }
                if (!u.On && (u.Back -= d) <= 0) { Ui = (Ui + 1) % U.Count; u.On = true; u.G = 0; u.Flip = 0; u.Rock = 0; u.Eat = 0; }
                if (u.On && u.G < 1) u.G = Math.Min(1, u.G + d / 3);
                foreach (var p in Dust) { p.L -= d; p.X += p.Vx * d; p.Y += p.Vy * d; p.Z += p.Vz * d; p.Vx *= 1 - d; p.Vz *= 1 - d; p.Vy *= 1 - d * .8; }
                Dust.RemoveAll(p => !(p.L > 0));
                if (Dust.Count > ND) Dust.RemoveRange(0, Dust.Count - ND);
                MinY = Math.Min(MinY, Fy - land.SampleY(Fx, Fz)); MaxY = Math.Max(MaxY, Fy - LandShape.WATER);
            }
            if (St == Doing.Blow) pitch = -.55 - .1 * Math.Sin(Bt * 10);
            else if (St == Doing.Roll || St == Doing.Bite) pitch = -.7 + (St == Doing.Bite ? .15 * Math.Sin(Tt * 12) : 0);
            Shown = true;
            BodyAt[0] = Fx; BodyAt[1] = Fy; BodyAt[2] = Fz; BodyAt[3] = -H; BodyAt[4] = 0; BodyAt[5] = pitch; BodyAt[6] = S;
            Fin = .6 * Math.Sin(Tt * 9); TailY = .35 * Math.Sin(Tt * 3);
            UrchinShown = false;
            if (u.On)
            {
                double g = u.G * (1 - u.Eat * .92), rk = .25 * u.Rock * Math.Sin(Tt * 25);
                UrchinAt[0] = Us[0]; UrchinAt[1] = uy + (.022 + (u.Flip > 0 && u.Flip < 1 ? .025 * Math.Sin(Math.PI * u.Flip) : 0)) * S * g; UrchinAt[2] = Us[1];
                UrchinAt[3] = Math.PI * u.Flip + rk; UrchinAt[4] = rk * .6; UrchinAt[5] = S * g;
                UrchinShown = g > .01;
            }
            int n = 0;
            foreach (var p in Dust)
            {
                double f = Math.Min(1, p.L) * K, sz = f * (1.5 - p.L * .5); var o = DustAt[n++];
                o[0] = p.X; o[1] = p.Y; o[2] = p.Z; o[3] = sz;
                if (n >= ND) break;
            }
            NDust = n;
        }
    }
}
