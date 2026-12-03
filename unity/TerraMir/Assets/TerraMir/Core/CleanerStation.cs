// A cleaner station in the atoll's lagoon (step U333), the prototype's updateChs456 (CHS, chsFar, chsSite, chsOk, chsCome, chsSwim):
// each time the reef or the parrotfish's coral list changes (and kept while its coral stays) the place is looked for: of the coral
// spots (Parrotfish.C) 0.5–1.1 deep with the top .25 under the surface, in the lagoon, .8 from the garden eels, the goby, the
// lionfish, the moray, the anemone, the mantis shrimp and the triggerfish (1.2 from the dugong), a side (8 tries) where the hover
// point .35 out is lagoon with no other coral within .25 and the approach points 1.2 and 2.2 out are lagoon .35 deep or more;
// fewest land points 1.2 round and depth nearest .8 first. Two cleaner wrasses (slim, blue back, black side stripe) dance by the
// coral. Every 18–28 s (or on Come()) a coral grouper (red with blue dots, its lower jaw apart) swims in from 2.2 out, stops at
// the hover point, tilts head up, opens its mouth and holds still 7 s while the wrasses pick at its sides and one goes into the
// mouth; then it shakes, shuts its mouth and swims out, and the wrasses dance again. Shown with the reef; it fades in and out.
// The chronicle and a message on the first visit seen near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class CleanerStation
    {
        public const string CHRON = "chs456";       // «В лагуне атолла коралловый окунь приплыл к станции чистки, открыл рот, и рыбки-чистильщики почистили ему зубы»
        public const string SEEN_T = "Чистильщики чистят окуня";
        public const double SIZE = 2.1;             // CHS_S
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.chsHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Away, Come, Clean, Shake, Leave }
        public enum Wrasse { Dance, Pick, Mouth }
        public sealed class Cleaner { public double X, Y, Z, H, T, Tx, Ty, Tz, Ph; public Wrasse St; }

        // CHS
        public double K, X, Z, Top, A, Hx, Hy, Hz, T = 12, U, Gx, Gy, Gz, Gh, Gp, Jaw, Shake, MinY = 9, Tt;
        public int Sites, Visits, Picks, Mouths;
        public bool Init, Said;
        public Doing St;
        public Parrotfish.Coral C;                  // the station's coral (CHS.c)
        public List<Cleaner> W = new List<Cleaner>();
        public readonly int[] Why = new int[4];     // CHS.why: corals, deep enough, far from the others, sides
        List<int> seen; List<Parrotfish.Coral> seenC;   // CHS.ref, CHS.pref
        // drawn while Shown: while GrouperShown the grouper at GrouperAt [x, y, z, turn about y, 0, tilt about z, size] (Euler YXZ),
        // its jaw moved (.068, -.018, 0) on it and turned JawZ about z; each of the NWrasse wrasses at WrasseAt[q] (the same layout)
        public bool Shown, GrouperShown;
        public int NWrasse;
        public double JawZ;
        public readonly double[] GrouperAt = new double[7];
        public readonly double[][] WrasseAt = { new double[7], new double[7] };
        readonly LandShape land; readonly CoralReef reef; readonly ReefShark shark; readonly MorayEel mrn; readonly ClownFish amf; readonly Dugong dgn; readonly Parrotfish prf; readonly GardenEels gel; readonly GobyShrimp gby; readonly Lionfish lnf; readonly MantisShrimp rkb; readonly Triggerfish spn;

        public CleanerStation(LandShape land, CoralReef reef, ReefShark shark, MorayEel mrn, ClownFish amf, Dugong dgn, Parrotfish prf, GardenEels gel, GobyShrimp gby, Lionfish lnf, MantisShrimp rkb, Triggerfish spn, int seed = 456)
        {
            this.land = land; this.reef = reef; this.shark = shark; this.mrn = mrn; this.amf = amf; this.dgn = dgn; this.prf = prf; this.gel = gel; this.gby = gby; this.lnf = lnf; this.rkb = rkb; this.spn = spn;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // chsFar(x, z): away from the lagoon's other scenes
        public bool Far(double x, double z) => !(gel.Init && TerraMath.JsHypot(x - gel.Cx, z - gel.Cz) < .8 || gby.Init && TerraMath.JsHypot(x - gby.X, z - gby.Z) < .8
            || lnf.Init && TerraMath.JsHypot(x - lnf.Cx, z - lnf.Cz) < .8 || mrn.Init && TerraMath.JsHypot(x - mrn.Rx, z - mrn.Rz) < .8 || amf.Init && TerraMath.JsHypot(x - amf.X, z - amf.Z) < .8
            || dgn.Init && TerraMath.JsHypot(x - dgn.Cx, z - dgn.Cz) < 1.2 || rkb.Init && TerraMath.JsHypot(x - rkb.X, z - rkb.Z) < .8 || spn.Init && TerraMath.JsHypot(x - spn.X, z - spn.Z) < .8);

        // chsSite()
        void Site()
        {
            Sites++;
            Parrotfish.Coral bp = null; double ba = 0, bhx = 0, bhz = 0, bs = 1e9;
            Array.Clear(Why, 0, Why.Length);
            foreach (var p in prf.C)
            {
                Why[0]++;
                double dp = LandShape.WATER - p.Y;
                if (dp < .5 || dp > 1.1 || p.Top > LandShape.WATER - .25 || !shark.In(p.X, p.Z)) continue;
                Why[1]++;
                if (!Far(p.X, p.Z)) continue;
                Why[2]++;
                for (int q = 0; q < 8; q++)
                {
                    double a = q * .785 + .2, hx = p.X + Math.Cos(a) * .35, hz = p.Z + Math.Sin(a) * .35;
                    if (!shark.In(hx, hz) || prf.C.Exists(o => o != p && TerraMath.JsHypot(o.X - hx, o.Z - hz) < .25)) continue;
                    bool ok = true;
                    foreach (double r in new[] { 1.2, 2.2 })
                    {
                        double ax = p.X + Math.Cos(a) * r, az = p.Z + Math.Sin(a) * r;
                        if (!shark.In(ax, az) || LandShape.WATER - land.SampleY(ax, az) < .35) ok = false;
                    }
                    if (!ok) continue;
                    Why[3]++;
                    int ln = 0;
                    for (int k = 0; k < 8; k++) { double b = k * .785; if (!shark.In(p.X + Math.Cos(b) * 1.2, p.Z + Math.Sin(b) * 1.2)) ln++; }
                    double sc = ln + Math.Abs(dp - .8) + .01 * TerraMath.Hash(p.X * 2.1 + q, p.Z * 1.7);
                    if (sc < bs) { bs = sc; bp = p; ba = a; bhx = hx; bhz = hz; }
                }
            }
            if (bp == null) { Init = false; C = null; return; }   // «Нет места для станции чистки»
            C = bp; X = bp.X; Z = bp.Z; Top = bp.Top; A = ba; Hx = bhx; Hz = bhz;
            Hy = Math.Min(LandShape.WATER - .24, Math.Max(land.SampleY(bhx, bhz) + .12, bp.Top - .04));
            St = Doing.Away; T = 6 + Rand() * 6; Jaw = 0;
            W = new List<Cleaner>();
            for (int q = 0; q < 2; q++)
            {
                double b = ba + (q != 0 ? .8 : -.8);
                W.Add(new Cleaner { X = bp.X + Math.Cos(b) * .16, Y = Math.Min(bp.Top, LandShape.WATER - .2) - .02, Z = bp.Z + Math.Sin(b) * .16, H = ba + Math.PI / 2, St = Wrasse.Dance, Ph = q * 2 });
            }
            Init = true;
        }

        public bool Ok() => Init && reef.Ok();   // chsOk

        // chsCome() (G.chsCome): false when there is no station or the grouper is already here
        public bool Come()
        {
            if (!Init) return false;                // «Нет станции чистки»
            if (St != Doing.Away) return false;     // «Окунь уже здесь»
            St = Doing.Come; Gx = X + Math.Cos(A) * 2.2; Gz = Z + Math.Sin(A) * 2.2; Gy = land.SampleY(Gx, Gz) + .2; Gh = A + Math.PI; Visits++;
            return true;
        }

        // chsSwim(tx, ty, tz, sp, d): true when there
        bool Swim(double tx, double ty, double tz, double sp, double d)
        {
            double dx = tx - Gx, dy = ty - Gy, dz = tz - Gz, L = TerraMath.JsHypot(dx, dy, dz);
            if (L < .015) return true;
            double v = Math.Min(L, sp * d); Gx += dx / L * v; Gy += dy / L * v; Gz += dz / L * v; Gy = Math.Max(Gy, land.SampleY(Gx, Gz) + .08);
            double hd = TerraMath.JsHypot(dx, dz);
            if (hd > .01) { double dh = Math.Atan2(dz, dx) - Gh; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); Gh += dh * Math.Min(1, d * 3); }
            return false;
        }

        // updateChs456(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!ReferenceEquals(reef.Cells, seen) || !ReferenceEquals(prf.C, seenC))
            {
                seen = reef.Cells; seenC = prf.C;
                if (reef.Cells.Count == 0) Init = false;
                else if (!Init || !prf.C.Exists(o => Math.Abs(o.X - X) < 1e-6 && Math.Abs(o.Z - Z) < 1e-6)) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = GrouperShown = false; NWrasse = 0; return; }
            double S = SIZE * K;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d; Shake = Math.Max(0, Shake - d);
                if (St == Doing.Away) { if ((T -= d) <= 0) { T = 18 + Rand() * 10; Come(); } }
                else if (St == Doing.Come) { if (Swim(Hx, Hy, Hz, .35, d)) { St = Doing.Clean; U = 0; } }
                else if (St == Doing.Clean)
                {
                    U += d;
                    double dh = (A + Math.PI) - Gh; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); Gh += dh * Math.Min(1, d * 3);
                    Gp = Math.Min(.38, Gp + d * .5); Jaw = Math.Min(1, Jaw + d * 1.5);
                    if (U >= 7) { St = Doing.Shake; U = 0; Shake = .8; }
                }
                else if (St == Doing.Shake)
                {
                    U += d; Jaw = Math.Max(0, Jaw - d * 3);
                    if (U >= .8)
                    {
                        St = Doing.Leave;
                        if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                }
                else
                {
                    Gp = Math.Max(0, Gp - d * .8);
                    double tx = X + Math.Cos(A) * 2.4, tz = Z + Math.Sin(A) * 2.4;
                    if (Swim(tx, land.SampleY(tx, tz) + .2, tz, .4, d)) { St = Doing.Away; T = 18 + Rand() * 10; }
                }
                if (St != Doing.Clean && St != Doing.Shake) Gp = Math.Max(0, Gp - d * .8);
                bool gOn = St == Doing.Clean && U > 1.2; double gc = Math.Cos(Gh), gs = Math.Sin(Gh);
                for (int q = 0; q < W.Count; q++)
                {
                    var w = W[q];
                    double b = A + (q != 0 ? .8 : -.8), bx = X + Math.Cos(b) * .16, by = Math.Min(Top, LandShape.WATER - .2) - .02, bz = Z + Math.Sin(b) * .16;
                    if (gOn && U < 6.6)
                    {
                        if (w.St != Wrasse.Pick && w.St != Wrasse.Mouth) { w.St = Wrasse.Pick; w.T = 0; }
                        w.T -= d;
                        if (w.T <= 0)
                        {
                            w.T = .5 + Rand() * .6;
                            if (q == 0 && Rand() < .35)
                            {
                                w.St = Wrasse.Mouth; double cp = Math.Cos(Gp) * .112 * S;
                                w.Tx = Gx + gc * cp; w.Tz = Gz + gs * cp; w.Ty = Gy + Math.Sin(Gp) * .112 * S - .004; Mouths++;
                            }
                            else
                            {
                                w.St = Wrasse.Pick; double u = (Rand() - .4) * .2, sd = Rand() < .5 ? 1 : -1;
                                w.Tx = Gx + gc * u * S - gs * sd * .05 * S; w.Tz = Gz + gs * u * S + gc * sd * .05 * S; w.Ty = Gy + (Rand() - .3) * .05 * S; Picks++;
                            }
                        }
                    }
                    else
                    {
                        w.St = Wrasse.Dance; w.Ph += d * 3;
                        w.Tx = bx + Math.Cos(w.Ph * .7) * .05; w.Ty = by + .03 * Math.Sin(w.Ph * 2); w.Tz = bz + Math.Sin(w.Ph * .7) * .05;
                    }
                    double dx = w.Tx - w.X, dy = w.Ty - w.Y, dz = w.Tz - w.Z, L = TerraMath.JsHypot(dx, dy, dz), v = Math.Min(L, (w.St == Wrasse.Dance ? .25 : .6) * d);
                    if (L > 1e-4)
                    {
                        w.X += dx / L * v; w.Y += dy / L * v; w.Z += dz / L * v;
                        if (TerraMath.JsHypot(dx, dz) > .004) { double wh = Math.Atan2(dz, dx) - w.H; wh = Math.Atan2(Math.Sin(wh), Math.Cos(wh)); w.H += wh * Math.Min(1, d * 10); }
                    }
                    if (w.St == Wrasse.Mouth && L < .01) w.H = Gh + Math.PI;
                }
                if (St != Doing.Away) MinY = Math.Min(MinY, Gy - land.SampleY(Gx, Gz));
            }
            Shown = true;
            GrouperShown = St != Doing.Away;
            if (GrouperShown)
            {
                double sh = .25 * Math.Sin(Tt * 40) * Math.Min(1, Shake / .3);
                GrouperAt[0] = Gx; GrouperAt[1] = Gy; GrouperAt[2] = Gz; GrouperAt[3] = -Gh + sh; GrouperAt[4] = 0; GrouperAt[5] = Gp; GrouperAt[6] = S;
                JawZ = -.55 * Jaw;
            }
            for (int q = 0; q < W.Count && q < 2; q++)
            {
                var w = W[q]; var o = WrasseAt[q];
                double wag = .35 * Math.Sin(Tt * (w.St == Wrasse.Dance ? 9 : 14) + q * 2);
                o[0] = w.X; o[1] = w.Y; o[2] = w.Z; o[3] = -w.H + wag * .4; o[4] = 0; o[5] = w.St == Wrasse.Dance ? .25 * Math.Sin(w.Ph * 2) : 0; o[6] = S;
            }
            NWrasse = Math.Min(2, W.Count);
        }
    }
}
