// A leopard tortoise by the zebras (step U375), the prototype's updateLtr499 (LTR, ltrFar, ltrSite, ltrHide, ltrTurn): shown with
// the zebras (their Ok(), its own fade). The home (looked for again when the zebras' spots change): the middle of the spots A and B
// pushed 1.1, 1.4 or 1.7 to either side (and .4 along), the home and 8 points round it at .55 all on the meerkats' good ground;
// 1.8 from A and B, 1 from the line between them, 1.6 from the elephants' home, shore and calf spot and the lioness, 1.5 from the
// rhino's home and wallow, the warthogs' burrow, the mongooses, the aardvark and the serval, 1.4 from the giraffes' browse spots,
// 1.2 from the dung pat, the scarab's goal and the meerkats' burrows. The tortoise (a tall yellow-tan shell with dark blotches, a
// pale plastron, a grey-brown head and stumpy legs) plods .035 a second to points within .5 of home and nibbles 3–6 s (head down,
// bobbing). When the zebras gallop off (their Runs changes) or one comes within .9 (or on Hide()), it pulls in head and legs (.4 s,
// the shell settles), waits 4–6 s, peeps out (the head 1 s, then the legs .6 s) and goes on. The chronicle and a message on the
// first peep seen near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class LeopardTortoise
    {
        public const string CHRON = "ltr499";       // «На лугу Тёплой земли рядом с зебрами живёт леопардовая черепаха: когда табун промчался мимо, она спрятала голову и лапы в пятнистый панцирь, а потом осторожно выглянула и снова принялась щипать траву»
        public const string SEEN_T = "Черепаха выглянула из панциря";
        public const double SIZE = 1.5;             // LTR_S
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.ltrHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Eat, Walk, Hide, In, Peek }

        // LTR
        public double K, Hx, Hz, X, Z, Y, H, T = 3, U, Hid, Hd, Wob, ZbrMin = 9, MaxOff, Tt;
        public int Runs = -1, Hides, Peeks, Walks, Eats, Off;
        public bool Init, Said;
        public Doing St;
        public double[] To;                         // where it plods to [x, z] or null
        public readonly int[] Why = new int[3];     // the last look: points tried, on good ground all round, far from the others
        public bool Keyed; public double KeyAx, KeyAz, KeyBx, KeyBz;   // LTR.key: the zebras' spots the home was looked for at
        // drawn while Shown: the shell at BodyAt [x, y, z, turn about y, about z, about x, size] (Euler YZX); on it the head moved
        // (HeadAt[0], .04, 0), turned HeadAt[1] about z and sized HeadAt[2]; the legs moved (0, .04, 0) and sized (1, LegY, 1)
        public bool Shown;
        public readonly double[] BodyAt = new double[7], HeadAt = new double[3];
        public double LegY = 1;
        readonly LandShape land; readonly Lands lands; readonly Zebras zbr; readonly Meerkats srk; readonly Elephants ele; readonly Lioness lns;
        readonly Rhino rhn; readonly Warthogs wtg; readonly Mongooses mng; readonly Aardvark ory; readonly Serval srv; readonly Giraffes grf; readonly Scarab scb;

        public LeopardTortoise(LandShape land, Lands lands, Zebras zbr, Meerkats srk, Elephants ele, Lioness lns, Rhino rhn, Warthogs wtg, Mongooses mng, Aardvark ory, Serval srv, Giraffes grf, Scarab scb, int seed = 499)
        {
            this.land = land; this.lands = lands; this.zbr = zbr; this.srk = srk; this.ele = ele; this.lns = lns; this.rhn = rhn; this.wtg = wtg; this.mng = mng; this.ory = ory; this.srv = srv; this.grf = grf; this.scb = scb;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // ltrFar(x, z): off the other scenes
        public bool Far(double x, double z)
        {
            var F = new List<double[]>();
            void Add(double[] w, double rr) { if (w != null && w.Length >= 2 && !double.IsNaN(w[0]) && !double.IsInfinity(w[0])) F.Add(new[] { w[0], w[1], rr }); }
            if (ele.Init) { Add(ele.Hp, 1.6); Add(ele.Sp, 1.6); Add(ele.Cs, 1.6); }
            if (lns.Init) { Add(new[] { lns.X, lns.Z }, 1.6); Add(lns.C, 1.6); }
            if (rhn.Init) { Add(rhn.Hm, 1.5); Add(rhn.P, 1.5); }
            if (wtg.Init) Add(wtg.N, 1.5);
            if (mng.Init) Add(new[] { mng.X, mng.Z }, 1.5);
            if (ory.Init) Add(new[] { ory.X, ory.Z }, 1.5);
            if (srv.Init) Add(new[] { srv.X, srv.Z }, 1.5);
            if (grf.Init) foreach (var p in grf.S) Add(p, 1.4);
            if (scb.Init) { Add(scb.C, 1.2); Add(scb.To, 1.2); }
            if (srk.Init) foreach (var p in srk.M) Add(p, 1.2);
            foreach (var p in F) if (TerraMath.JsHypot(x - p[0], z - p[1]) < p[2]) return false;
            return true;
        }

        void Key() { Keyed = true; KeyAx = zbr.A[0]; KeyAz = zbr.A[1]; KeyBx = zbr.B[0]; KeyBz = zbr.B[1]; }

        // ltrSite(): false with no place («Нет места для черепахи»)
        public bool Site()
        {
            double[] A = zbr.A, B = zbr.B;
            double mx = (A[0] + B[0]) / 2, mz = (A[1] + B[1]) / 2, L = TerraMath.JsHypot(B[0] - A[0], B[1] - A[1]);
            if (L == 0 || double.IsNaN(L)) L = 1;
            double ux = (B[0] - A[0]) / L, uz = (B[1] - A[1]) / L, px = -uz, pz = ux;
            Why[0] = Why[1] = Why[2] = 0;
            foreach (var k in new[] { 1.1, -1.1, 1.4, -1.4, 1.7, -1.7 })
                foreach (var al in new[] { 0, .4, -.4 })
                {
                    double x = mx + px * k + ux * al, z = mz + pz * k + uz * al; Why[0]++;
                    if (TerraMath.JsHypot(x - A[0], z - A[1]) < 1.8 || TerraMath.JsHypot(x - B[0], z - B[1]) < 1.8) continue;
                    double f = Math.Max(0, Math.Min(1, ((x - A[0]) * ux + (z - A[1]) * uz) / L));
                    if (TerraMath.JsHypot(x - A[0] - ux * L * f, z - A[1] - uz * L * f) < 1) continue;
                    if (!srk.Good(x, z)) continue;
                    bool ok = true;
                    for (int q = 0; q < 8 && ok; q++) { double a = q * .785; if (!srk.Good(x + Math.Cos(a) * .55, z + Math.Sin(a) * .55)) ok = false; }
                    if (!ok) continue;
                    Why[1]++;
                    if (!Far(x, z)) continue;
                    Why[2]++;
                    Hx = x; Hz = z; X = x; Z = z; Y = land.Underfoot(x, z); H = Math.Atan2(-pz * Math.Sign(k), -px * Math.Sign(k)); St = Doing.Eat; T = 3; Hid = 0; Hd = 0; Runs = zbr.Runs; Init = true; Key();
                    return true;
                }
            Init = false; Key();
            return false;
        }

        // ltrHide() (G.ltrHide): false with no tortoise («Нет черепахи») or already in its shell («Уже спряталась»)
        public bool Hide()
        {
            if (!Init) return false;
            if (St == Doing.Hide || St == Doing.In) return false;
            St = Doing.Hide; U = 0; Hides++; To = null;
            return true;
        }

        // ltrTurn(th, d, r): how far it still had to turn
        double Turn(double th, double d, double r) { double dh = th - H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); H += dh * Math.Min(1, d * r); return Math.Abs(dh); }

        // updateLtr499(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7) || !zbr.Init) { if (Init) Init = false; K = 0; Shown = false; return; }
            if (!Keyed || KeyAx != zbr.A[0] || KeyAz != zbr.A[1] || KeyBx != zbr.B[0] || KeyBz != zbr.B[1]) Site();
            if (!Init) { Shown = false; return; }
            bool on = zbr.Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0)) { Shown = false; return; }
            double Kk = K, S = SIZE * Kk;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            double zm = 9; foreach (var zb in zbr.Z) zm = Math.Min(zm, TerraMath.JsHypot(zb.X - X, zb.Z - Z));
            if (!Hold)
            {
                Tt += d; ZbrMin = Math.Min(ZbrMin, zm);
                if (Runs != zbr.Runs) { Runs = zbr.Runs; Hide(); }
                else if (zm < .9 && St != Doing.Hide && St != Doing.In && St != Doing.Peek) Hide();
                if (St == Doing.Eat)
                {
                    Hd = .5 + .4 * Math.Max(0, Math.Sin(Tt * 4));
                    if ((T -= d) <= 0)
                    {
                        Hd = 0;
                        for (int q = 0; q < 8; q++)
                        {
                            double a = Rand() * 6.283, r = .2 + Rand() * .3, x = Hx + Math.Cos(a) * r, z = Hz + Math.Sin(a) * r;
                            if (TerraMath.JsHypot(x - X, z - Z) > .15 && srk.Good(x, z)) { To = new[] { x, z }; St = Doing.Walk; Walks++; break; }
                        }
                        if (St == Doing.Eat) T = 2;
                    }
                }
                else if (St == Doing.Walk)
                {
                    double dx = To[0] - X, dz = To[1] - Z, L = TerraMath.JsHypot(dx, dz), dh = Turn(Math.Atan2(dz, dx), d, 1.2); Hd = 0;
                    if (dh < .4)
                    {
                        double v = .035 * d; Wob += d * 5;
                        if (L <= v) { X = To[0]; Z = To[1]; To = null; St = Doing.Eat; T = 3 + Rand() * 3; Eats++; }
                        else { X += dx / L * v; Z += dz / L * v; }
                    }
                }
                else if (St == Doing.Hide) { U += d; Hid = Math.Min(1, U / .4); Hd = 0; if (U >= .4) { St = Doing.In; T = 4 + Rand() * 2; } }
                else if (St == Doing.In) { Hid = 1; if (zm >= .9 && (T -= d) <= 0) { St = Doing.Peek; U = 0; } }
                else if (St == Doing.Peek)
                {
                    U += d; Hid = U < 1 ? 1 : Math.Max(0, 1 - (U - 1) / .6);
                    if (U >= 1.6)
                    {
                        Hid = 0; St = Doing.Eat; T = 2 + Rand() * 2; Peeks++;
                        if (!Said && near && Kk > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                }
                Y = land.Underfoot(X, Z); if (!srk.Good(X, Z)) Off++; MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(X - Hx, Z - Hz));
            }
            double hid = Hid, headIn = St == Doing.Peek ? Math.Max(0, 1 - U) : hid, bob = St == Doing.Walk ? .003 * Math.Abs(Math.Sin(Wob)) : 0;
            Shown = true;
            BodyAt[0] = X; BodyAt[1] = Y - (.025 * hid - bob) * S; BodyAt[2] = Z; BodyAt[3] = -H + (St == Doing.Walk ? .05 * Math.Sin(Wob) : 0); BodyAt[4] = 0; BodyAt[5] = 0; BodyAt[6] = S;
            HeadAt[0] = .07 - .045 * headIn; HeadAt[1] = -.6 * Hd + (St == Doing.Peek && U < 1 ? .15 * Math.Sin(U * 9) : 0); HeadAt[2] = 1 - .5 * headIn;
            LegY = 1 - .85 * hid;
        }
    }
}
