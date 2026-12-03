// A watchman goby and a pistol shrimp sharing a burrow in the atoll lagoon's sand (step U317), the prototype's updateGby440 (GBY,
// gbySite, gbyDanger, gbyOk, gbyHide): whenever the coral reef rescans its lagoon and the burrow is unset or has left the lagoon, it
// is placed again: of the lagoon points (3×3 to a cell) the one whose depth is nearest .6 (.4–1.2), 1.2 from the garden eels, the
// moray's rock, the clownfish's anemone and the dugong's seagrass, with no parrotfish coral spot within .32 and few within .55; its
// mouth faces the way (of eight) whose sand lies nearest its depth. The goby (twice true size) props itself by the hole facing out;
// the shrimp works: after 1.5–3 s it comes out pushing a sand ball, dumps it on the pile (sand puffs; the pile grows and slowly
// washes flat), backs in; while out one feeler touches the goby; every 8–14 s it snaps its big claw (a click and a flash bubble).
// When the reef shark comes within 1 or a parrotfish within .8 (or Hide()) the goby flicks its tail, both dive in, stay 3 s after it
// has gone, the goby peeks out and the shrimp goes back to work. Shown with the reef fish (CoralReef.Ok); they fade in and out. The
// chronicle and a message on the first load dumped near. Looks and sound only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class GobyShrimp
    {
        public const string CHRON = "gby440";       // «В лагуне атолла бычок сторожит норку, которую чистит рак-щелкун»
        public const string SEEN_T = "Бычок и рак-щелкун";
        public const double SIZE = 2;               // GBY_S
        public const int ND = 16;                   // gbyD's count
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.gbyHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Watch { Ok, Flick, Hide, Peek }   // GBY.st
        public enum Work { In, Out, Dump, Back }       // GBY.ss
        public sealed class Puff { public double X, Y, Z, Vx, Vz, Age; }

        // GBY
        public double K, X, Z, Dep, A, Pile = .4, T, Gy = 1, Flick, So, Stt = 2, Sn = 10, Ub = -1, Ux, Uy, Uz, Tt;
        public int Load, Dumps, Snaps, Hides, ByShark, Sites;
        public bool Init, Said;
        public Watch St;
        public Work Ss;
        public readonly List<Puff> D = new List<Puff>();
        List<int> seen;                             // GBY.ref: the lagoon list the burrow was placed from
        // drawn while Shown: the burrow at BurrowAt [x, y, z, size]; the pile at PileAt [x, y, z, turn about y, size, height]; while
        // GobyShown the goby at GobyAt [x, y, z, turn about y, 0, pitch about z, size] (Euler YXZ) then turned GobyFlick about y; while
        // ShrimpShown the shrimp at ShrimpAt (as GobyAt), while BallShown its sand ball moved (.1, .012, 0) on from it; while Feel1 a
        // feeler from Feel1At [x, y, z] along the prototype's way [vx, vy, vz] (turned from +x), Feel1At[6] long and Feel1At[7] thick;
        // while Feel2 one at Feel2At [x, y, z, turn about y, pitch about z, length, thickness]; NPuff puffs at PuffAt [x, y, z, size]
        // (squashed to .6 high); while BubbleShown the flash bubble at BubbleAt [x, y, z, size], white at BubbleA
        public bool Shown, GobyShown, ShrimpShown, BallShown, Feel1, Feel2, BubbleShown;
        public int NPuff;
        public double GobyFlick, BubbleA;
        public readonly double[] BurrowAt = new double[4], PileAt = new double[6], GobyAt = new double[7], ShrimpAt = new double[7], Feel1At = new double[8], Feel2At = new double[7], BubbleAt = new double[4];
        public readonly double[][] PuffAt = new double[ND][];
        readonly LandShape land; readonly CoralReef reef; readonly ReefShark shark; readonly MorayEel mrn; readonly ClownFish amf; readonly Dugong dgn; readonly Parrotfish prf; readonly GardenEels gel;

        public GobyShrimp(LandShape land, CoralReef reef, ReefShark shark, MorayEel mrn, ClownFish amf, Dugong dgn, Parrotfish prf, GardenEels gel, int seed = 440)
        {
            this.land = land; this.reef = reef; this.shark = shark; this.mrn = mrn; this.amf = amf; this.dgn = dgn; this.prf = prf; this.gel = gel;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < ND; k++) PuffAt[k] = new double[4];
        }

        // gbySite()
        void Site()
        {
            Sites++;
            double bd = 1e9, bx = 0, bz = 0;
            foreach (int c in reef.Cells)
                for (int sb = 0; sb < 9; sb++)
                {
                    int i = c % land.W, j = c / land.W;
                    double x = i + .17 + .33 * (sb % 3), z = j + .17 + .33 * (sb / 3), dp = LandShape.WATER - land.SampleY(x, z);
                    if (!shark.In(x, z)) continue;
                    int nc = 0, nb = 0;
                    foreach (var p in prf.C) { double e = TerraMath.JsHypot(p.X - x, p.Z - z); if (e < .55) nc++; if (e < .32) nb++; }
                    double sc = (dp < .4 || dp > 1.2 ? 10 : 0) + Math.Abs(dp - .6) + (gel.Init && TerraMath.JsHypot(x - gel.Cx, z - gel.Cz) < 1.2 ? 10 : 0)
                        + (mrn.Init && TerraMath.JsHypot(x - mrn.Rx, z - mrn.Rz) < 1.2 ? 10 : 0) + (amf.Init && TerraMath.JsHypot(x - amf.X, z - amf.Z) < 1.2 ? 10 : 0)
                        + (dgn.Init && TerraMath.JsHypot(x - dgn.Cx, z - dgn.Cz) < 1.2 ? 10 : 0) + (nb != 0 ? 10 : 0) + nc * .5 + .002 * TerraMath.Hash(i * 1.7 + sb, j * 1.3);
                    if (sc < bd) { bd = sc; bx = x; bz = z; }
                }
            if (bd >= 10) { Init = false; return; }
            X = bx; Z = bz; Dep = LandShape.WATER - land.SampleY(bx, bz);
            double ba = 0, bs = -1e9;
            for (int q = 0; q < 8; q++)
            {
                double a = q * .785, x = bx + Math.Cos(a) * .15, z = bz + Math.Sin(a) * .15;
                double v = shark.In(x, z) ? (LandShape.WATER - land.SampleY(x, z)) - Math.Abs(LandShape.WATER - land.SampleY(x, z) - Dep) * 3 : -9;
                if (v > bs) { bs = v; ba = a; }
            }
            A = ba; St = Watch.Ok; Gy = 1; So = 0; Ss = Work.In; Stt = 1.5; Load = 0; Init = true;
        }

        // gbyDanger(): 1 for the shark within 1, 2 for a parrotfish within .8, else 0
        public int Danger()
        {
            if (shark.Init && TerraMath.JsHypot(shark.X - X, shark.Z - Z) < 1) return 1;
            if (prf.Init) foreach (var f in prf.F) if (TerraMath.JsHypot(f.X - X, f.Z - Z) < .8) return 2;
            return 0;
        }

        public bool Ok() => Init && reef.Ok();   // gbyOk

        // gbyHide(why): the goby flicks its tail and both dive in; false when there is no burrow or they hide already
        public bool Hide(int why = 0)
        {
            if (!Init || St != Watch.Ok) return false;
            St = Watch.Flick; T = .35; Hides++; if (why == 1) ByShark++;
            return true;
        }

        void Blank() { Shown = GobyShown = ShrimpShown = BallShown = Feel1 = Feel2 = BubbleShown = false; NPuff = 0; }

        // updateGby440(dt, t)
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
            double kk = K, S = SIZE * kk, ca = Math.Cos(A), sa = Math.Sin(A), sy = LandShape.WATER - Dep;
            if (!Hold)
            {
                double dd = d; Tt += dd; Pile = Math.Max(.3, Pile - .004 * dd);
                int dz = Danger(); if (dz != 0 && St == Watch.Ok) Hide(dz);
                if (St == Watch.Flick) { Flick += dd * 40; if ((T -= dd) <= 0) { St = Watch.Hide; T = 3; } }
                else if (St == Watch.Hide) { Gy = Math.Max(0, Gy - dd * 5); if ((T -= dd) <= 0 && dz == 0) St = Watch.Peek; }
                else if (St == Watch.Peek) { Gy = Math.Min(1, Gy + dd * .8); if (Gy >= 1) { St = Watch.Ok; Ss = Work.In; Stt = 1; } }
                if (St != Watch.Ok) { So = Math.Max(0, So - dd * (St == Watch.Flick ? .6 : 2.5)); Load = 0; if (St != Watch.Flick) Ss = Work.In; }
                else if (Ss == Work.In) { if ((Stt -= dd) <= 0) { Ss = Work.Out; Load = 1; } }
                else if (Ss == Work.Out)
                {
                    So = Math.Min(1, So + dd * .45);
                    if (So >= 1)
                    {
                        Ss = Work.Dump; Stt = .6; Load = 0; Dumps++; Pile = Math.Min(1, Pile + .12);
                        double px = X + ca * .14 * SIZE, pz = Z + sa * .14 * SIZE;
                        for (int q = 0; q < 6 && D.Count < 16; q++)
                        {
                            double x = px + (Rand() - .5) * .08, y = LandShape.WATER - Dep + .02, z = pz + (Rand() - .5) * .08, vx = (Rand() - .5) * .08, vz = (Rand() - .5) * .08;
                            D.Add(new Puff { X = x, Y = y, Z = z, Vx = vx, Vz = vz });
                        }
                        if (!Said && kk > .5 && CamDist() < 20 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 8)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                        }
                    }
                }
                else if (Ss == Work.Dump) { if ((Stt -= dd) <= 0) Ss = Work.Back; }
                else if (Ss == Work.Back) { So = Math.Max(0, So - dd * .35); if (So <= 0) { Ss = Work.In; Stt = 1.5 + Rand() * 1.5; } }
                if ((Sn -= dd) <= 0)
                {
                    if (So > .3 && St == Watch.Ok)
                    {
                        Sn = 8 + Rand() * 6; Snaps++; Ub = 0; double r = (.13 * So + .09) * SIZE; Ux = X + ca * r; Uz = Z + sa * r; Uy = sy + .02 * SIZE;
                        if (kk > .5 && CamDist() < 16 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 6) Tone?.Invoke(2600, .025, .03, "square", 0, 0);
                    }
                    else Sn = .5;
                }
                if (Ub >= 0) { Ub += dd; if (Ub > .3) Ub = -1; }
                foreach (var p in D) { p.Age += dd; p.X += p.Vx * dd; p.Z += p.Vz * dd; p.Y += .03 * dd; }
                D.RemoveAll(p => !(p.Age < 1.6));
            }
            Shown = true;
            BurrowAt[0] = X; BurrowAt[1] = sy; BurrowAt[2] = Z; BurrowAt[3] = S;
            double pk = SIZE * (.6 + .5 * Pile) * kk;
            PileAt[0] = X + ca * .14 * SIZE; PileAt[1] = sy; PileAt[2] = Z + sa * .14 * SIZE; PileAt[3] = -A; PileAt[4] = pk; PileAt[5] = pk * (.5 + Pile);
            // the goby: at the side of the hole, facing out; it flicks, and sinks into the hole when hiding
            double gA = A + 1.6, gr = .06 * SIZE * Math.Min(1, Gy * 1.5), gx = X + Math.Cos(gA) * gr, gz = Z + Math.Sin(gA) * gr, gh = gA + .5 + .08 * Math.Sin(Tt * .7), gyy = sy + .022 * S - (1 - Gy) * .16 * SIZE;
            GobyShown = Gy > .02;
            GobyAt[0] = gx; GobyAt[1] = gyy; GobyAt[2] = gz; GobyAt[3] = -gh; GobyAt[4] = 0; GobyAt[5] = Gy < 1 ? -.9 * (1 - Gy) : .12; GobyAt[6] = S;
            GobyFlick = St == Watch.Flick ? .25 * Math.Sin(Flick) : 0;
            // the shrimp: out along A, sinking into the hole near the mouth
            double rr = .13 * So * SIZE, sx = X + ca * rr, sz = Z + sa * rr, shy = sy + .012 * S - (So < .25 ? (.25 - So) * .5 * SIZE : 0), wob = Ss == Work.Out || Ss == Work.Back ? .08 * Math.Sin(Tt * 14) : 0;
            ShrimpShown = So > .02;
            ShrimpAt[0] = sx; ShrimpAt[1] = shy; ShrimpAt[2] = sz; ShrimpAt[3] = -A + wob; ShrimpAt[4] = 0; ShrimpAt[5] = So < .25 ? -.5 : 0; ShrimpAt[6] = S;
            BallShown = Load != 0 && So > .15;
            // the feelers: one on the goby, one waving ahead
            double hx = sx + ca * .06 * S, hz = sz + sa * .06 * S, hy = shy + .02 * S;
            Feel1 = So > .2 && Gy > .8;
            if (Feel1)
            {
                double tx = gx - Math.Cos(gh) * .02 * S, tz = gz - Math.Sin(gh) * .02 * S, L = TerraMath.JsHypot(tx - hx, tz - hz, gyy - hy);
                double vx = tx - hx, vy = gyy - hy, vz = tz - hz, ln = Math.Sqrt(vx * vx + vy * vy + vz * vz), f = 1 / (ln != 0 ? ln : 1);   // Vector3.normalize
                Feel1At[0] = hx; Feel1At[1] = hy; Feel1At[2] = hz; Feel1At[3] = vx * f; Feel1At[4] = vy * f; Feel1At[5] = vz * f; Feel1At[6] = L; Feel1At[7] = kk;
            }
            Feel2 = So > .2;
            if (Feel2) { Feel2At[0] = hx; Feel2At[1] = hy; Feel2At[2] = hz; Feel2At[3] = -A - .4 + .3 * Math.Sin(Tt * 3); Feel2At[4] = .25; Feel2At[5] = .12 * S; Feel2At[6] = kk; }
            int n = 0;
            foreach (var p in D) { double f = p.Age / 1.6, sc = kk * (.8 + 1.6 * f) * (1 - .7 * f) * SIZE * .7; var o = PuffAt[n++]; o[0] = p.X; o[1] = p.Y; o[2] = p.Z; o[3] = sc; }
            NPuff = n;
            BubbleShown = Ub >= 0;
            if (BubbleShown) { double f = Ub / .3; BubbleAt[0] = Ux; BubbleAt[1] = Uy + .05 * f; BubbleAt[2] = Uz; BubbleAt[3] = kk * SIZE * (.5 + 1.5 * f); BubbleA = .8 * (1 - f); }
        }
    }
}
