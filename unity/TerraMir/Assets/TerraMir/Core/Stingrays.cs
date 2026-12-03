// Two blue-spotted stingrays in the atoll lagoon (step U319), the prototype's updateHvk442 (HVK, hvkSpots, hvkPick, hvkOk, hvkPuff,
// hvkGo, hvkScare): whenever the coral reef rescans its lagoon the sandy spots are listed again (a 4×4 grid to a cell, depth .35–1.2,
// .8 from the garden eels and the goby's burrow, 1 from the moray's rock and the clownfish's anemone, .35 from the parrotfish's
// coral spots); if there are six or more and a ray has left the lagoon both are placed again. Each ray lies buried 12–25 s (sand over
// its disc, eyes out, breathing), rises in a puff of sand (.5 s), glides .35 a second .08 over the sand on rippling fins to a spot
// .6–2.5 away (not within .5 of the other ray) and settles (.8 s), flapping sand over itself. When the reef shark comes within 1.2
// (or Scare()) a buried ray bursts out; a scared ray, once risen, speeds .9 a second to the spot farthest from the danger. Shown with
// the reef fish (CoralReef.Ok); they fade in and out. The chronicle and a message on the first rise seen near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Stingrays
    {
        public const string CHRON = "hvk442";       // «В лагуне атолла хвостоколы прячутся в песке и вдруг взлетают из-под него»
        public const string SEEN_T = "Хвостокол взлетел из песка";
        public const double SIZE = 2;               // HVK_S
        public const int ND = 30;                   // hvkD's count
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.hvkHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Bur, Rise, Glide, Settle }
        public sealed class Ray
        {
            public double X, Z, Y, H, T, U, Dur = 1, C = 1, Ph, Sp = .35;
            public Doing St;
            public bool Bolt, Cool, Scare;
            public double[] F, To, Flee;            // the glide from and to; what it flees
        }
        public sealed class Puff { public double X, Y, Z, Vx, Vz, Age; }

        // HVK
        public double K, Tt, MaxSp;
        public int Rises, Glides, Settles, Bolts;
        public bool Init, Said;
        public List<double[]> L = new List<double[]>();
        public readonly Ray[] R = { new Ray { H = 0, T = 3, Ph = 0 }, new Ray { H = 3, T = 9, Ph = 2 } };
        public readonly List<Puff> D = new List<Puff>();
        List<int> seen;                             // HVK.ref: the lagoon list the spots were made from
        // drawn while Shown: the two rays at BodyAt [x, y, z, turn about y, 0, pitch about z, size] (Euler YXZ), on each two fins moved
        // (0, 0, ±.025) and turned ±FinA about x (the left one then half round about y); NCover sand covers at CoverAt [x, y, z, turn
        // about y, width, height] (as deep as wide); NPuff puffs at PuffAt [x, y, z, size] (squashed to .6 high)
        public bool Shown;
        public int NCover, NPuff;
        public readonly double[] FinA = new double[2];
        public readonly double[][] BodyAt = { new double[7], new double[7] }, CoverAt = { new double[6], new double[6] }, PuffAt = new double[ND][];
        readonly LandShape land; readonly CoralReef reef; readonly ReefShark shark; readonly MorayEel mrn; readonly ClownFish amf; readonly Parrotfish prf; readonly GardenEels gel; readonly GobyShrimp gby;

        public Stingrays(LandShape land, CoralReef reef, ReefShark shark, MorayEel mrn, ClownFish amf, Parrotfish prf, GardenEels gel, GobyShrimp gby, int seed = 442)
        {
            this.land = land; this.reef = reef; this.shark = shark; this.mrn = mrn; this.amf = amf; this.prf = prf; this.gel = gel; this.gby = gby;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < ND; k++) PuffAt[k] = new double[4];
        }

        // hvkSpots()
        void Spots()
        {
            var l = new List<double[]>();
            foreach (int c in reef.Cells)
                for (int sb = 0; sb < 16; sb++)
                {
                    int i = c % land.W, j = c / land.W;
                    double x = i + .125 + .25 * (sb % 4), z = j + .125 + .25 * (sb / 4), dp = LandShape.WATER - land.SampleY(x, z);
                    if (!shark.In(x, z) || dp < .35 || dp > 1.2) continue;
                    if (gel.Init && TerraMath.JsHypot(x - gel.Cx, z - gel.Cz) < .8) continue;
                    if (gby.Init && TerraMath.JsHypot(x - gby.X, z - gby.Z) < .8) continue;
                    if (mrn.Init && TerraMath.JsHypot(x - mrn.Rx, z - mrn.Rz) < 1) continue;
                    if (amf.Init && TerraMath.JsHypot(x - amf.X, z - amf.Z) < 1) continue;
                    bool coral = false; foreach (var p in prf.C) if (TerraMath.JsHypot(p.X - x, p.Z - z) < .35) { coral = true; break; }
                    if (coral) continue;
                    l.Add(new[] { x, z });
                }
            L = l;
        }

        // hvkPick(r, o, far): a spot .6–2.5 from the ray, .5 from the other and its goal; the farthest from far, else at random
        double[] Pick(Ray r, Ray o, double[] far)
        {
            var c = new List<double[]>();
            foreach (var p in L)
            {
                double d = TerraMath.JsHypot(p[0] - r.X, p[1] - r.Z);
                if (d >= .6 && d <= 2.5 && TerraMath.JsHypot(p[0] - o.X, p[1] - o.Z) >= .5 && !(o.To != null && TerraMath.JsHypot(p[0] - o.To[0], p[1] - o.To[1]) < .5)) c.Add(p);
            }
            if (c.Count == 0) return null;
            if (far != null)
            {
                double[] best = null; double bd = 0;   // a stable sort by distance, farthest first: the first of the farthest
                foreach (var p in c) { double e = TerraMath.JsHypot(p[0] - far[0], p[1] - far[1]); if (best == null || e > bd) { best = p; bd = e; } }
                return best;
            }
            return c[(int)Math.Floor(Rand() * c.Count)];
        }

        public bool Ok() => Init && reef.Ok();   // hvkOk

        // hvkPuff(x, z, n)
        void PuffAround(double x, double z, int n)
        {
            double y = land.SampleY(x, z) + .02;
            for (int q = 0; q < n && D.Count < ND; q++)
            {
                double a = Rand() * 6.283, v = .05 + Rand() * .1;
                D.Add(new Puff { X = x + Math.Cos(a) * .06, Y = y, Z = z + Math.Sin(a) * .06, Vx = Math.Cos(a) * v, Vz = Math.Sin(a) * v });
            }
        }

        // hvkGo(r, q, far)
        bool Go(Ray r, int q, double[] far)
        {
            var o = R[1 - q]; var p = Pick(r, o, far);
            if (p == null) { r.St = Doing.Settle; r.T = .8; r.Bolt = false; return false; }
            r.F = new[] { r.X, r.Z }; r.To = p; r.U = 0; r.Sp = far != null ? .9 : .35; r.Dur = TerraMath.JsHypot(p[0] - r.X, p[1] - r.Z) / r.Sp; r.Bolt = far != null;
            return true;
        }

        // hvkScare(): buried and settling rays burst out; all will flee once risen; false when there are no rays
        public bool Scare()
        {
            if (!Init) return false;
            foreach (var r in R)
            {
                if (r.St == Doing.Bur || r.St == Doing.Settle) { r.St = Doing.Rise; r.T = .3; r.C = Math.Min(r.C, .6); PuffAround(r.X, r.Z, 8); Rises++; }
                r.Flee = shark.Init ? new[] { shark.X, shark.Z } : new[] { r.X - .5, r.Z }; r.Scare = true;
            }
            Bolts++;
            return true;
        }

        // updateHvk442(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!ReferenceEquals(reef.Cells, seen))
            {
                seen = reef.Cells;
                if (reef.Cells.Count == 0) Init = false;
                else
                {
                    Spots();
                    if (!Init || !(shark.In(R[0].X, R[0].Z) && shark.In(R[1].X, R[1].Z)))
                    {
                        Init = L.Count >= 6;
                        if (Init)
                        {
                            var a = L[(int)Math.Floor(L.Count * .3)]; R[0].X = a[0]; R[0].Z = a[1];
                            double[] b = null;
                            foreach (var p in L) { double e = TerraMath.JsHypot(p[0] - a[0], p[1] - a[1]); if (e >= .8 && e <= 2.5) { b = p; break; } }
                            if (b == null) b = L[L.Count - 1];
                            R[1].X = b[0]; R[1].Z = b[1];
                            for (int q = 0; q < 2; q++) { R[q].St = Doing.Bur; R[q].T = 3 + q * 7; R[q].C = 1; R[q].Y = 0; }
                        }
                    }
                }
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = false; NCover = NPuff = 0; return; }
            double kk = K, S = SIZE * kk;
            if (!Hold)
            {
                double dd = d; Tt += dd; double[] sh = shark.Init ? new[] { shark.X, shark.Z } : null;
                for (int q = 0; q < 2; q++)
                {
                    var r = R[q];
                    r.Ph += dd * (r.St == Doing.Glide ? (r.Bolt ? 9 : 5) : 1.2);
                    double ds = sh != null ? TerraMath.JsHypot(sh[0] - r.X, sh[1] - r.Z) : 99;
                    if (ds < 1.2 && !r.Bolt && (r.St == Doing.Bur || r.St == Doing.Glide) && !r.Cool)
                    {
                        r.Cool = true;
                        if (r.St == Doing.Bur) { r.St = Doing.Rise; r.T = .3; PuffAround(r.X, r.Z, 8); Rises++; }
                        r.Scare = true; r.Flee = sh; Bolts++;
                    }
                    if (ds > 2) r.Cool = false;
                    if (r.St == Doing.Bur)
                    {
                        r.C = Math.Min(1, r.C + dd * .5); r.Y = Math.Max(0, r.Y - dd * .2);
                        if ((r.T -= dd) <= 0)
                        {
                            r.St = Doing.Rise; r.T = .5; PuffAround(r.X, r.Z, 7); Rises++;
                            if (!Said && kk > .5 && CamDist() < 22 && TerraMath.JsHypot(r.X - CamX(), r.Z - CamZ()) < 9)
                            {
                                Said = true;
                                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                            }
                        }
                    }
                    else if (r.St == Doing.Rise)
                    {
                        r.C = Math.Max(0, r.C - dd * 3); r.Y = Math.Min(.08, r.Y + dd * .2);
                        if ((r.T -= dd) <= 0) { if (Go(r, q, r.Scare ? r.Flee : null)) { r.St = Doing.Glide; Glides++; } r.Scare = false; }
                    }
                    else if (r.St == Doing.Glide)
                    {
                        r.U = Math.Min(1, r.U + dd / Math.Max(.1, r.Dur));
                        double nx = r.F[0] + (r.To[0] - r.F[0]) * Math.Min(1, r.U), nz = r.F[1] + (r.To[1] - r.F[1]) * Math.Min(1, r.U);
                        double v = TerraMath.JsHypot(nx - r.X, nz - r.Z) / Math.Max(1e-3, dd);
                        if (v > 1e-3)
                        {
                            double dh = Math.Atan2(nz - r.Z, nx - r.X) - r.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh));
                            r.H += dh * Math.Min(1, dd * 6); MaxSp = Math.Max(MaxSp, v);
                        }
                        r.X = nx; r.Z = nz; r.Y = .08 + .015 * Math.Sin(r.Ph * .5);
                        if (r.U >= 1) { r.St = Doing.Settle; r.T = .8; r.Bolt = false; PuffAround(r.X, r.Z, 6); }
                    }
                    else if (r.St == Doing.Settle)
                    {
                        r.Y = Math.Max(0, r.Y - dd * .2); r.C = Math.Min(1, r.C + dd * 1.2);
                        if ((r.T -= dd) <= 0) { r.St = Doing.Bur; r.T = 12 + Rand() * 13; r.C = Math.Max(r.C, .9); Settles++; }
                    }
                }
                foreach (var p in D) { p.Age += dd; p.X += p.Vx * dd; p.Z += p.Vz * dd; p.Y += .04 * dd; p.Vx *= .97; p.Vz *= .97; }
                D.RemoveAll(p => !(p.Age < 1.8));
            }
            Shown = true;
            int nc = 0;
            for (int q = 0; q < 2; q++)
            {
                var r = R[q]; double sy = land.SampleY(r.X, r.Z), br = r.St == Doing.Bur ? .004 * Math.Sin(Tt * 1.3 + q) : 0;
                var o = BodyAt[q]; o[0] = r.X; o[1] = sy + .012 * S * (1 - .8 * r.C) + r.Y + br; o[2] = r.Z; o[3] = -r.H; o[4] = 0; o[5] = r.St == Doing.Glide ? .06 : 0; o[6] = S;
                double fl = r.St == Doing.Glide || r.St == Doing.Rise || r.St == Doing.Settle ? (r.St == Doing.Settle ? .5 : r.Bolt ? .45 : .3) * Math.Sin(r.Ph) : 0;
                FinA[q] = fl - .04;
                if (r.C > .02) { double c = r.C; var w = CoverAt[nc++]; w[0] = r.X; w[1] = sy + .008 * S + r.Y * .3; w[2] = r.Z; w[3] = -r.H; w[4] = S * (.5 + .5 * c); w[5] = S * c; }
            }
            NCover = nc;
            int n = 0;
            foreach (var p in D) { double f = p.Age / 1.8, sc = kk * (.8 + 1.6 * f) * (1 - .7 * f) * SIZE * .7; var o = PuffAt[n++]; o[0] = p.X; o[1] = p.Y; o[2] = p.Z; o[3] = sc; }
            NPuff = n;
        }
    }
}
