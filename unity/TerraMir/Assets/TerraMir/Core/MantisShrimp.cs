// A peacock mantis shrimp in the atoll lagoon (step U323), the prototype's updateRkb446 (RKB, rkbFree, rkbSnail, rkbSite, rkbOk,
// rkbFeed): whenever the coral reef rescans its lagoon and the shrimp has no place or its place left the lagoon, a lagoon point on a
// 4×4 grid in each cell is chosen with .35–1 of water, 1 from the garden eels, the goby's burrow, the lionfish's coral, the moray's
// rock, the clownfish's anemone and the dugong's seagrass, .35 from the corals and with free sand .65 away in three or more of eight
// ways (the most such ways, depth nearest .6). A burrow with a rubble ring; the shrimp (2.8 times) sits in it with its head and eyes
// out, the eyes swivelling on their own. A cone snail crawls .03 a second to the hole from a fresh point each time (8 s after the
// last, or Feed()). Within .14 the shrimp shoots out (.3 s), strikes three times (.45 s each: clubs flick, a crack, a flash, shell
// chips), the shell breaks on the third, then it drags the snail in (.8 s). With the reef shark within 1 it ducks in for 3 s. Shown
// with the reef fish (CoralReef.Ok); it fades in and out. The chronicle and a message on the first shell broken near. Looks and
// sound only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class MantisShrimp
    {
        public const string CHRON = "rkb446";       // «В лагуне атолла рак-богомол разбил раковину улитки ударом клешни»
        public const string SEEN_T = "Рак-богомол разбил раковину";
        public const double SIZE = 2.8;             // RKB_S
        public const int NK = 14;                   // rkbK's count
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.rkbHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { In, Duck, Out, Strike, Drag }
        public sealed class Snail { public double X, Z, Back = 2, H; public int Crack; public bool On; }
        public sealed class Chip { public double X, Y, Z, Vx, Vy, Vz, Age, R; }

        // RKB
        public double K, X, Z, Dep, H, Out = .3, T, Strike, Cool, Ub = -1, Ux, Uy, Uz, Et = 2, Tt;
        public int Hit, Hits, Meals, Ducks, Sites;
        public bool Init, Said;
        public Doing St;
        public readonly Snail Sn = new Snail();
        public readonly double[] Eye = new double[2];
        public readonly List<Chip> Chips = new List<Chip>();
        List<int> seen;                             // RKB.ref: the lagoon list last seen
        // drawn while Shown: the burrow at BurrowAt [x, y, z, turn about y, size]; while BodyShown the shrimp at BodyAt [x, y, z, turn
        // about y, 0, tilt about z, size] (Euler YXZ) with two clubs moved (.06, .006, ±.012) and turned ClubZ about z; while EyesShown
        // two eyes on it moved (.07, .022, ±.008), turned EyeY[e] about y, then -.2 about z; while SnailShown the snail at SnailAt
        // [x, y, z, turn about y] sized as the shrimp; NChip chips at ChipAt [x, y, z, turn about y, about x, size] (Euler YXZ); while
        // FlashShown the flash at FlashAt [x, y, z, size], white at FlashA
        public bool Shown, BodyShown, EyesShown, SnailShown, FlashShown;
        public int NChip;
        public double ClubZ, FlashA;
        public readonly double[] BurrowAt = new double[5], BodyAt = new double[7], EyeY = new double[2], SnailAt = new double[4], FlashAt = new double[4];
        public readonly double[][] ChipAt = new double[NK][];
        readonly LandShape land; readonly CoralReef reef; readonly ReefShark shark; readonly MorayEel mrn; readonly ClownFish amf; readonly Dugong dgn; readonly Parrotfish prf; readonly GardenEels gel; readonly GobyShrimp gby; readonly Lionfish lnf;

        public MantisShrimp(LandShape land, CoralReef reef, ReefShark shark, MorayEel mrn, ClownFish amf, Dugong dgn, Parrotfish prf, GardenEels gel, GobyShrimp gby, Lionfish lnf, int seed = 446)
        {
            this.land = land; this.reef = reef; this.shark = shark; this.mrn = mrn; this.amf = amf; this.dgn = dgn; this.prf = prf; this.gel = gel; this.gby = gby; this.lnf = lnf;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NK; k++) ChipAt[k] = new double[6];
        }

        // rkbFree(x, z, r): in the lagoon, .3–1.1 of water, r from the corals
        public bool Free(double x, double z, double r)
        {
            if (!shark.In(x, z)) return false;
            double dp = LandShape.WATER - land.SampleY(x, z);
            if (dp < .3 || dp > 1.1) return false;
            foreach (var p in prf.C) if (TerraMath.JsHypot(p.X - x, p.Z - z) < r) return false;
            return true;
        }

        // rkbSnail(): a fresh snail .55–.75 out on free sand (16 tries, else again in 3 s)
        bool NewSnail()
        {
            for (int n = 0; n < 16; n++)
            {
                double a = Rand() * 6.283, r = .55 + Rand() * .2, x = X + Math.Cos(a) * r, z = Z + Math.Sin(a) * r;
                if (Free(x, z, .25) && Free(X + Math.Cos(a) * r * .5, Z + Math.Sin(a) * r * .5, .2)) { Sn.X = x; Sn.Z = z; Sn.On = true; Sn.Crack = 0; Sn.H = Math.Atan2(Z - z, X - x); return true; }
            }
            Sn.Back = 3;
            return false;
        }

        // rkbSite()
        void Site()
        {
            Sites++;
            double[] best = null; double bs = 1e9;
            foreach (int c in reef.Cells)
                for (int sb = 0; sb < 16; sb++)
                {
                    int i = c % land.W, j = c / land.W;
                    double x = i + .125 + .25 * (sb % 4), z = j + .125 + .25 * (sb / 4);
                    if (!Free(x, z, .35)) continue;
                    double dp = LandShape.WATER - land.SampleY(x, z);
                    if (dp < .35 || dp > 1) continue;
                    if (gel.Init && TerraMath.JsHypot(x - gel.Cx, z - gel.Cz) < 1 || gby.Init && TerraMath.JsHypot(x - gby.X, z - gby.Z) < 1 || lnf.Init && TerraMath.JsHypot(x - lnf.Cx, z - lnf.Cz) < 1
                        || mrn.Init && TerraMath.JsHypot(x - mrn.Rx, z - mrn.Rz) < 1 || amf.Init && TerraMath.JsHypot(x - amf.X, z - amf.Z) < 1 || dgn.Init && TerraMath.JsHypot(x - dgn.Cx, z - dgn.Cz) < 1) continue;
                    int fr = 0;
                    for (int q = 0; q < 8; q++) { double a = q * .785; if (Free(x + Math.Cos(a) * .65, z + Math.Sin(a) * .65, .25)) fr++; }
                    if (fr < 3) continue;
                    double sc = -fr + Math.Abs(dp - .6) + .01 * TerraMath.Hash(x * 2.7, z * 1.9);
                    if (sc < bs) { bs = sc; best = new[] { x, z }; }
                }
            if (best == null) { Init = false; return; }
            X = best[0]; Z = best[1]; Dep = LandShape.WATER - land.SampleY(best[0], best[1]); St = Doing.In; Out = .3; Sn.On = false; Sn.Back = 2; Init = true;
        }

        public bool Ok() => Init && reef.Ok();   // rkbOk

        // rkbFeed(): a snail put .15 from the hole; false when there is no shrimp, it is busy or there is no room for a snail
        public bool Feed()
        {
            if (!Init || St != Doing.In || Cool > 0) return false;
            if (!Sn.On && !NewSnail()) return false;
            double a = Math.Atan2(Sn.Z - Z, Sn.X - X); Sn.X = X + Math.Cos(a) * .15; Sn.Z = Z + Math.Sin(a) * .15;
            return true;
        }

        bool Near(double r, double dist) => CamDist() < dist && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < r;

        void Blank() { Shown = BodyShown = EyesShown = SnailShown = FlashShown = false; NChip = 0; }

        // updateRkb446(dt, t)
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
            double kk = K, S = SIZE * kk, sy = LandShape.WATER - Dep;
            if (!Hold)
            {
                double dd = d; Tt += dd; Cool = Math.Max(0, Cool - dd);
                if ((Et -= dd) <= 0) { Et = 1 + Rand() * 2.5; Eye[0] = (Rand() - .5) * 1.6; Eye[1] = (Rand() - .5) * 1.6; }
                if (!Sn.On && St == Doing.In) { if ((Sn.Back -= dd) <= 0) NewSnail(); }
                double dS = shark.Init ? TerraMath.JsHypot(shark.X - X, shark.Z - Z) : 99;
                if (dS < 1 && St == Doing.In && Cool <= 0) { St = Doing.Duck; T = 3; Ducks++; Cool = 8; }
                if (Sn.On && (St == Doing.In || St == Doing.Duck))
                {
                    double dx = X - Sn.X, dz = Z - Sn.Z, L = TerraMath.JsHypot(dx, dz);
                    if (L > .14 && St == Doing.In) { double v = Math.Min(L - .14, .03 * dd); Sn.X += dx / L * v; Sn.Z += dz / L * v; Sn.H = Math.Atan2(dz, dx); }
                }
                if (St == Doing.In)
                {
                    Out += (.3 - Out) * Math.Min(1, dd * 3);
                    if (Sn.On) { H = Math.Atan2(Sn.Z - Z, Sn.X - X); if (TerraMath.JsHypot(Sn.X - X, Sn.Z - Z) <= .145) { St = Doing.Out; T = .3; } }
                }
                else if (St == Doing.Duck) { Out = Math.Max(0, Out - dd * 3); if ((T -= dd) <= 0 && dS >= 1) St = Doing.In; }
                else if (St == Doing.Out) { Out = Math.Min(1, Out + dd * 3); if ((T -= dd) <= 0) { St = Doing.Strike; T = 1.35; Hit = 0; } }
                else if (St == Doing.Strike)
                {
                    T -= dd; double u = (1.35 - T) / .45, k = Math.Floor(u), f = u - k; Strike = f < .25 ? f / .25 : Math.Max(0, 1 - (f - .25) / .15);
                    if (f >= .25 && Hit <= k && k < 3)
                    {
                        Hit = (int)k + 1; Hits++; Sn.Crack = (int)k + 1; double cx = Sn.X, cz = Sn.Z; Ub = 0; Ux = cx; Uz = cz; Uy = land.SampleY(cx, cz) + .03;
                        for (int q = 0; q < (k == 2 ? 8 : 3) && Chips.Count < NK; q++)
                        {
                            double a = Rand() * 6.283, v = .06 + Rand() * .1, vy = .08 + Rand() * .08, rr = Rand() * 3;
                            Chips.Add(new Chip { X = cx, Y = Uy, Z = cz, Vx = Math.Cos(a) * v, Vy = vy, Vz = Math.Sin(a) * v, R = rr });
                        }
                        if (kk > .5 && Near(6, 16)) Tone?.Invoke(k == 2 ? 1800 : 2400, .03, .035, "square", 0, 0);
                        if (k == 2 && !Said && kk > .5 && Near(9, 22))
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                        }
                    }
                    if (T <= 0) { St = Doing.Drag; T = .8; Strike = 0; }
                }
                else if (St == Doing.Drag)
                {
                    T -= dd; Out = Math.Max(0, Out - dd * 1.25); double r = .15 * Out; Sn.X = X + Math.Cos(H) * r; Sn.Z = Z + Math.Sin(H) * r;
                    if (T <= 0) { Sn.On = false; Sn.Back = 8; Meals++; St = Doing.In; Out = 0; }
                }
                if (Ub >= 0) { Ub += dd; if (Ub > .25) Ub = -1; }
                foreach (var p in Chips)
                {
                    p.Age += dd; p.X += p.Vx * dd; p.Z += p.Vz * dd; p.Vy -= .25 * dd; p.Y = Math.Max(land.SampleY(p.X, p.Z) + .004, p.Y + p.Vy * dd); p.Vx *= .96; p.Vz *= .96;
                }
                Chips.RemoveAll(p => !(p.Age < 2.4));
            }
            Shown = true;
            BurrowAt[0] = X; BurrowAt[1] = sy; BurrowAt[2] = Z; BurrowAt[3] = -H; BurrowAt[4] = S;
            // the shrimp slides out of the hole along its heading; below out .5 its back half is under the sand
            double o = Out, rs = (o - .55) * .1 * SIZE;
            BodyAt[0] = X + Math.Cos(H) * rs; BodyAt[1] = sy + .002 * S - (o < .5 ? (.5 - o) * .06 * SIZE : 0); BodyAt[2] = Z + Math.Sin(H) * rs;
            BodyAt[3] = -H; BodyAt[4] = 0; BodyAt[5] = o < .5 ? .35 * (.5 - o) * 2 : 0; BodyAt[6] = S;
            for (int e = 0; e < 2; e++) EyeY[e] = Eye[e] + .3 * Math.Sin(Tt * .9 + e * 2);
            ClubZ = -2.6 * (1 - Strike) - .1;
            BodyShown = o > .05; EyesShown = o > .02;
            SnailShown = Sn.On && Sn.Crack < 3;
            if (SnailShown) { SnailAt[0] = Sn.X; SnailAt[1] = land.SampleY(Sn.X, Sn.Z) + .002; SnailAt[2] = Sn.Z; SnailAt[3] = -Sn.H; }
            int n = 0;
            foreach (var p in Chips) { double f = Math.Min(1, p.Age / 2.4), sc = S * (1 - .6 * f); var c = ChipAt[n++]; c[0] = p.X; c[1] = p.Y; c[2] = p.Z; c[3] = p.R * 2; c[4] = p.R; c[5] = sc; }
            NChip = n;
            FlashShown = Ub >= 0;
            if (FlashShown) { double f = Ub / .25; FlashAt[0] = Ux; FlashAt[1] = Uy + .03 * f; FlashAt[2] = Uz; FlashAt[3] = kk * SIZE * (.5 + 1.5 * f); FlashA = .85 * (1 - f); }
        }
    }
}
