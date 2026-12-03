// A lionfish by a coral in the atoll lagoon (step U321), the prototype's updateLnf444 (LNF, lnfSite, lnfMid, lnfPos, lnfOk,
// lnfHunt): whenever the coral reef rescans its lagoon and the fish has no coral or its coral is gone, a parrotfish coral spot in the
// lagoon is chosen with .5–1.4 of water over its foot, 1.2 from the moray's rock, the clownfish's anemone, the garden eels, the
// goby's burrow and the dugong's seagrass, with the fewest other corals within .4 (depth nearest .9). The lionfish (1.8 times)
// hovers .2–.4 round it at mid depth, turning slowly, its fans and spines waving; a small silver fish swims round the coral the other
// way. Every 9–14 s (or Hunt()) it stalks the small fish with its fans spread (.08 a second), lunges in .15 s and gulps it; the fish
// comes back 6 s later. Both keep .1 over the sand and under the surface. When the reef shark comes within 1.1 it tips head down and
// turns its spines towards it for 2 s. Shown with the reef fish (CoralReef.Ok); it fades in and out. The chronicle and a message on
// the first gulp seen near. Looks only.
using System;

namespace TerraMir.Core
{
    public sealed class Lionfish
    {
        public const string CHRON = "lnf444";       // «В лагуне атолла рыба-крылатка раскрыла веер плавников и проглотила рыбку»
        public const string SEEN_T = "Крылатка поймала рыбку";
        public const double SIZE = 1.8;             // LNF_S
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.lnfHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Hover, Stalk, Lunge, Rest, Warn }
        public sealed class Prey { public double X, Y, Z, A, Back; public bool On = true; }

        // LNF
        public double K, Cx, Cz, Cy, Dep, X, Y, Z, H, A, R = .3, T = 6, Fan, Pitch, Lunge, Tt, Cool;
        public int Hunts, Gulps, Warns, Sites;
        public bool Init, Said;
        public Doing St;
        public readonly Prey Y0 = new Prey();       // the small fish
        System.Collections.Generic.List<int> seen;  // LNF.ref: the lagoon list the coral was chosen from
        // drawn while Shown: the lionfish at BodyAt [x, y, z, turn about y, 0, pitch about z, size] (Euler YXZ); its spines on it
        // stretched SpineH high; two fans moved (.03, -.005, ±.02), turned FinX[w] about x then FinY[w] about y (the left one then half
        // round about x); the tail moved (-.065, 0, 0) and turned TailY about y; while PreyShown the small fish at PreyAt [x, y, z, turn
        // about y] sized as the lionfish
        public bool Shown, PreyShown;
        public double SpineH, TailY;
        public readonly double[] BodyAt = new double[7], FinX = new double[2], FinY = new double[2], PreyAt = new double[4];
        readonly LandShape land; readonly CoralReef reef; readonly ReefShark shark; readonly MorayEel mrn; readonly ClownFish amf; readonly Dugong dgn; readonly Parrotfish prf; readonly GardenEels gel; readonly GobyShrimp gby;

        public Lionfish(LandShape land, CoralReef reef, ReefShark shark, MorayEel mrn, ClownFish amf, Dugong dgn, Parrotfish prf, GardenEels gel, GobyShrimp gby, int seed = 444)
        {
            this.land = land; this.reef = reef; this.shark = shark; this.mrn = mrn; this.amf = amf; this.dgn = dgn; this.prf = prf; this.gel = gel; this.gby = gby;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // lnfSite()
        void Site()
        {
            Sites++;
            Parrotfish.Coral best = null; double bs = 1e9;
            foreach (var c in prf.C)
            {
                if (!shark.In(c.X, c.Z)) continue;
                double dp = LandShape.WATER - c.Y;
                if (dp < .5 || dp > 1.4) continue;
                if (mrn.Init && TerraMath.JsHypot(c.X - mrn.Rx, c.Z - mrn.Rz) < 1.2 || amf.Init && TerraMath.JsHypot(c.X - amf.X, c.Z - amf.Z) < 1.2 || gel.Init && TerraMath.JsHypot(c.X - gel.Cx, c.Z - gel.Cz) < 1.2
                    || gby.Init && TerraMath.JsHypot(c.X - gby.X, c.Z - gby.Z) < 1.2 || dgn.Init && TerraMath.JsHypot(c.X - dgn.Cx, c.Z - dgn.Cz) < 1.2) continue;
                int n = 0; foreach (var o in prf.C) if (!ReferenceEquals(o, c) && TerraMath.JsHypot(o.X - c.X, o.Z - c.Z) < .4) n++;
                double sc = n + Math.Abs(dp - .9) + .01 * TerraMath.Hash(c.X * 3.1, c.Z * 1.7);
                if (sc < bs) { bs = sc; best = c; }
            }
            if (best == null) { Init = false; return; }
            Cx = best.X; Cz = best.Z; Cy = best.Top; Dep = LandShape.WATER - best.Y; A = 0; R = .3; St = Doing.Hover; T = 6; Lunge = 0;
            var p = Pos(A, R); X = p[0]; Y = p[1]; Z = p[2];
            Y0.A = Math.PI; Y0.On = true; Y0.Back = 0; Init = true;
        }

        double Mid() => Math.Min(LandShape.WATER - .12, Math.Max(Cy + .02, (Cy + LandShape.WATER) / 2 - .05));   // lnfMid
        double[] Pos(double a, double r) => new[] { Cx + Math.Cos(a) * r * SIZE * .55, Mid(), Cz + Math.Sin(a) * r * SIZE * .55 };   // lnfPos

        public bool Ok() => Init && reef.Ok();   // lnfOk

        // lnfHunt(): it stalks the small fish; false when there is no lionfish, or it is busy or the small fish is away
        public bool Hunt()
        {
            if (!Init || St != Doing.Hover || !Y0.On) return false;
            St = Doing.Stalk; T = 4; Hunts++;
            return true;
        }

        static double Wrap(double a) => Math.Atan2(Math.Sin(a), Math.Cos(a));

        bool OnCoral()
        {
            foreach (var c in prf.C) if (c.X == Cx && c.Z == Cz) return true;
            return false;
        }

        // updateLnf444(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!ReferenceEquals(reef.Cells, seen))
            {
                seen = reef.Cells;
                if (reef.Cells.Count == 0) Init = false; else if (!Init || !shark.In(Cx, Cz) || !OnCoral()) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = PreyShown = false; return; }
            double kk = K, S = SIZE * kk, my = Mid(), fan = .25, pitch = 0; var Yf = Y0;
            if (!Hold)
            {
                double dd = d; Tt += dd; Cool = Math.Max(0, Cool - dd);
                // the small fish wanders round the coral the other way
                if (!Yf.On) { if ((Yf.Back -= dd) <= 0) { Yf.On = true; Yf.A = A + Math.PI; } }
                else Yf.A -= dd * .25;
                double yr = .5 * SIZE * .55, yx = Cx + Math.Cos(Yf.A) * yr, yz = Cz + Math.Sin(Yf.A) * yr, yy = my + .04 * Math.Sin(Tt * 1.3);
                if (Yf.On) { Yf.X = yx; Yf.Z = yz; Yf.Y = yy; }
                double dS = shark.Init ? TerraMath.JsHypot(shark.X - X, shark.Z - Z) : 99;
                if (dS < 1.1 && St == Doing.Hover && Cool <= 0) { St = Doing.Warn; T = 2; Warns++; Cool = 6; }
                if (St == Doing.Hover)
                {
                    A += dd * .12; var p = Pos(A, R + .03 * Math.Sin(Tt * .4));
                    X += (p[0] - X) * Math.Min(1, dd * .8); Z += (p[2] - Z) * Math.Min(1, dd * .8); Y += (p[1] + .02 * Math.Sin(Tt * .7) - Y) * Math.Min(1, dd * .8);
                    double dh = Wrap(A + Math.PI / 2 - H); H += dh * Math.Min(1, dd * .8);
                    if ((T -= dd) <= 0) { if (Yf.On) Hunt(); else T = 3; }
                }
                else if (St == Doing.Stalk)
                {
                    fan = 1; double dx = Yf.X - X, dz = Yf.Z - Z, L = TerraMath.JsHypot(dx, dz), dh = Wrap(Math.Atan2(dz, dx) - H); H += dh * Math.Min(1, dd * 1.5);
                    if (L > .12) { double v = Math.Min(L - .12, .08 * dd); X += dx / L * v; Z += dz / L * v; }
                    Y += (Yf.Y - Y) * Math.Min(1, dd); Yf.A += dd * .1;
                    if ((T -= dd) <= 0 || L <= .13) { St = Doing.Lunge; T = .15; Lunge = 0; }
                }
                else if (St == Doing.Lunge)
                {
                    fan = 1; Lunge = Math.Min(1, Lunge + dd / .15);
                    double dx = Yf.X - X, dz = Yf.Z - Z, L = TerraMath.JsHypot(dx, dz);
                    if (L > .01) { double v = Math.Min(L, 1.2 * dd); X += dx / L * v; Z += dz / L * v; }
                    if ((T -= dd) <= 0)
                    {
                        Yf.On = false; Yf.Back = 6; Gulps++; St = Doing.Rest; T = 2; A = Math.Atan2(Z - Cz, X - Cx); R = Math.Min(.4, Math.Max(.2, TerraMath.JsHypot(X - Cx, Z - Cz) / (SIZE * .55)));
                        if (!Said && kk > .5 && CamDist() < 22 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 9)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                        }
                    }
                }
                else if (St == Doing.Rest) { fan = .4; if ((T -= dd) <= 0) { St = Doing.Hover; T = 9 + Rand() * 5; R = .3; } }
                else if (St == Doing.Warn)
                {
                    fan = .8; pitch = -.5;
                    if (shark.Init) { double dh = Wrap(Math.Atan2(shark.Z - Z, shark.X - X) + Math.PI - H); H += dh * Math.Min(1, dd * 2); }
                    if ((T -= dd) <= 0) { St = Doing.Hover; T = Math.Max(T, 3); }
                }
                Y = Math.Min(LandShape.WATER - .12, Math.Max(land.SampleY(X, Z) + .1, Y));
                if (Yf.On) Yf.Y = Math.Min(LandShape.WATER - .1, Math.Max(land.SampleY(Yf.X, Yf.Z) + .08, Yf.Y));
                Fan += (fan - Fan) * Math.Min(1, dd * 3); Pitch += (pitch - Pitch) * Math.Min(1, dd * 3);
            }
            Shown = true;
            BodyAt[0] = X; BodyAt[1] = Y; BodyAt[2] = Z; BodyAt[3] = -H; BodyAt[4] = 0; BodyAt[5] = Pitch; BodyAt[6] = S;
            SpineH = .85 + .2 * Fan;
            double wv = .12 * Math.Sin(Tt * 2.2);
            for (int w = 0; w < 2; w++) { int sg = w == 1 ? -1 : 1; FinX[w] = sg * (.25 + wv); FinY[w] = -sg * (.15 + .55 * Fan); }
            TailY = .3 * Math.Sin(Tt * 3);
            PreyShown = Yf.On;
            if (PreyShown) { PreyAt[0] = Yf.X; PreyAt[1] = Yf.Y; PreyAt[2] = Yf.Z; PreyAt[3] = -(Yf.A - Math.PI / 2 + (St == Doing.Stalk ? .4 * Math.Sin(Tt * 6) : 0)); }
        }
    }
}
