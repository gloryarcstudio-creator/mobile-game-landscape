// An aardvark at dusk (step U358), the prototype's updateOry481 (ORY, oryGood, orySite, oryOk, oryHole, oryPick): every 8 s until
// found, the place is looked for: warm-land cells on good ground (as the sunbirds'), away from the other scenes (as the
// mongooses') and 2.5 from the mongooses' mound; 5 or more of its 8 neighbours good ground on its step, no tree within 1, and 6 or
// more forage points of 16 (.85 and 1.4 out by turns, good ground of its step with no tree within .45); the most open, then the
// most points. A burrow (a dirt heap and a dark hole) sits on the cell's middle. By day (eve under .3) the aardvark sleeps in it.
// At dusk it climbs out (1.2 s), sniffs about (1.5–3 s), shuffles (.35 a second) to a forage point, digs (2.5–4 s, the dirt
// flying back), licks up the ants (1.5 s) and sniffs again; when eve drops under .25 it walks home and goes in (1.2 s). Shown
// while land 7 is open, the view under 30 and the place within 14 of it; it fades in and out. The chronicle and a message on the
// first dig seen near. Looks only.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Aardvark
    {
        public const string CHRON = "ory481";       // «В сумерках на тёплой земле из норы вылез трубкозуб: он долго принюхивался длинным пятачком, а потом принялся разрывать муравейник»
        public const string SEEN_T = "Трубкозуб роет муравейник";
        public const double SIZE = 1.4;             // ORY_S
        public double Grown = SIZE;                // step U1119 (Core/Stature): how large it is drawn
        public const int ND = 30, PH3 = 100;        // dirt clods drawn; the warm lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0;          // eve
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.oryHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { In, Out, Sniff, Walk, Dig, Lick, Home, Go }
        public sealed class Clod { public double X, Y, Z, Vx, Vy, Vz; }

        // ORY
        public double K, Chk, X, Z, Y, H, T, U, Ax, Ay, Az, Ah, Ap, Tx, Tz, MaxOff, MaxGap, Tt;
        public int Sites, Lv, Outs, Homes, Digs, Walks, Licks;
        public bool Init, Said;
        public Doing St;
        public List<double[]> F = new List<double[]>();   // the forage points [x, z]
        public List<Clod> D = new List<Clod>();
        public readonly int[] Why = new int[6];     // ORY.why: warm land, good, far, open, no trees, forage points
        // drawn while Shown: the burrow at HoleAt [x, y, z, turn about y, size]; NBody (0 or 1) aardvark at BodyAt [x, y, z, turn
        // about y, about z, size] (Euler YZX); NDirt clods at DirtAt [x, y, z, size]
        public bool Shown;
        public int NBody, NDirt;
        public readonly double[] HoleAt = new double[5], BodyAt = new double[6];
        public readonly double[][] DirtAt = new double[ND][];
        readonly LandShape land; readonly Lands lands; readonly Sunbirds nkt; readonly Mongooses mng;

        public Aardvark(LandShape land, Lands lands, Sunbirds nkt, Mongooses mng, int seed = 481)
        {
            this.land = land; this.lands = lands; this.nkt = nkt; this.mng = mng;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int q = 0; q < ND; q++) DirtAt[q] = new double[4];
        }

        // oryGood(x, z): good warm ground of the burrow's step, no tree within .45
        public bool Good(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            return land.Inb(i, j) && land.Region[land.Idx(i, j)] == 7 && nkt.Good(x, z) && land.Heights[land.Idx(i, j)] == Lv && nkt.Trees(x, z, .45).Count == 0;
        }

        // orySite()
        public bool Site()
        {
            Sites++;
            double bs = -1e9, bx = 0, bz = 0; int blv = 0; List<double[]> bF = null;
            Array.Clear(Why, 0, Why.Length);
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    if (land.Region[land.Idx(i, j)] != 7) continue;
                    Why[0]++;
                    double x = i + .5, z = j + .5;
                    if (!nkt.Good(x, z)) continue;
                    Why[1]++;
                    if (!mng.Far(x, z) || mng.Init && TerraMath.JsHypot(x - mng.X, z - mng.Z) < 2.5) continue;
                    Why[2]++;
                    int lv = land.Heights[land.Idx(i, j)], op = 0;
                    for (int b = -1; b <= 1; b++)
                        for (int a = -1; a <= 1; a++)
                            if ((a != 0 || b != 0) && nkt.Good(x + a, z + b) && land.Heights[land.Idx(i + a, j + b)] == lv) op++;
                    if (op < 5) continue;
                    Why[3]++;
                    if (nkt.Trees(x, z, 1).Count > 0) continue;
                    Why[4]++;
                    Lv = lv;
                    var pts = new List<double[]>();
                    for (int q = 0; q < 16; q++)
                    {
                        double a = q * .3927, r = q % 2 != 0 ? 1.4 : .85, px = x + Math.Cos(a) * r, pz = z + Math.Sin(a) * r;
                        if (Good(px, pz)) pts.Add(new[] { px, pz });
                    }
                    if (pts.Count < 6) continue;
                    Why[5]++;
                    double sc = op + pts.Count * .5 + .01 * TerraMath.Hash(i * 1.7, j * 2.9);
                    if (sc > bs) { bs = sc; bx = x; bz = z; blv = lv; bF = pts; }
                }
            if (bF == null) { Init = false; return false; }   // «Нет места для трубкозуба»
            X = bx; Z = bz; Lv = blv; F = bF;
            Y = land.Underfoot(X, Z); H = TerraMath.Hash(X * 2.2, Z * 1.4) * 6.283; St = Doing.In; D = new List<Clod>(); Init = true;
            return true;
        }

        public bool Ok() => Init && lands.LandOpen(7) && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // oryOk

        // oryHole(): the hole's mouth, .12 out on the burrow's heading
        public double[] Hole() => new[] { X + Math.Cos(H) * .12, Z + Math.Sin(H) * .12 };

        // oryPick(): a forage point more than .35 away (the first when there is none)
        void Pick()
        {
            var fr = F.Where(p => TerraMath.JsHypot(p[0] - Ax, p[1] - Az) > .35).ToList();
            int k = (int)Math.Floor(Rand() * fr.Count);
            var to = k < fr.Count ? fr[k] : F[0];
            Tx = to[0]; Tz = to[1]; St = Doing.Walk; Walks++;
        }

        void Hide() { Shown = false; NBody = NDirt = 0; }

        // updateOry481(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = Grown * K;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                double tt = Tt, eve = Eve();
                bool dusk = eve >= .3, late = eve < .25;
                if (St == Doing.In)
                {
                    if (dusk) { St = Doing.Out; U = 0; Outs++; var h = Hole(); Ax = h[0]; Az = h[1]; Ah = H; }
                }
                else if (St == Doing.Out)
                {
                    U = Math.Min(1, U + d / 1.2); var h = Hole();
                    Ax = h[0] + Math.Cos(H) * .3 * U; Az = h[1] + Math.Sin(H) * .3 * U; Ap = .25 * (1 - U);
                    if (U >= 1) { St = Doing.Sniff; T = 1.5 + Rand() * 1.5; }
                }
                else if (late && St != Doing.Home && St != Doing.Go)
                {
                    St = Doing.Home; var h = Hole(); Tx = h[0] + Math.Cos(H) * .3; Tz = h[1] + Math.Sin(H) * .3;
                }
                else if (St == Doing.Sniff)
                {
                    Ap = -.18 + .05 * Math.Sin(tt * 7); Ah += Math.Sin(tt * 1.3) * .5 * d;
                    if ((T -= d) <= 0) Pick();
                }
                else if (St == Doing.Walk || St == Doing.Home)
                {
                    double dx = Tx - Ax, dz = Tz - Az, len = TerraMath.JsHypot(dx, dz), v = .35 * d;
                    double dh = Math.Atan2(dz, dx) - Ah; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh));
                    Ah += dh * Math.Min(1, d * 4); Ap = -.06 + .03 * Math.Sin(tt * 6);
                    if (len <= v)
                    {
                        Ax = Tx; Az = Tz;
                        if (St == Doing.Home) { St = Doing.Go; U = 0; }
                        else { St = Doing.Dig; T = 2.5 + Rand() * 1.5; }
                    }
                    else if (Math.Abs(dh) < 1.2) { Ax += dx / len * v; Az += dz / len * v; }
                }
                else if (St == Doing.Dig)
                {
                    Ap = -.3 + .06 * Math.Sin(tt * 16);
                    if (Rand() < d * 14 && D.Count < 30)
                    {
                        double a = Ah + 3.14 + (Rand() - .5) * .8, y = land.Underfoot(Ax, Az);
                        D.Add(new Clod { X = Ax + Math.Cos(Ah) * .2, Y = y + .05, Z = Az + Math.Sin(Ah) * .2, Vx = Math.Cos(a) * .7, Vy = .7 + Rand() * .5, Vz = Math.Sin(a) * .7 });
                    }
                    if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    if ((T -= d) <= 0) { St = Doing.Lick; T = 1.5; Digs++; }
                }
                else if (St == Doing.Lick)
                {
                    Ap = -.32 + .03 * Math.Sin(tt * 20);
                    if ((T -= d) <= 0) { Licks++; St = Doing.Sniff; T = 1 + Rand() * 1.5; }
                }
                else if (St == Doing.Go)
                {
                    U = Math.Min(1, U + d / 1.2); var h = Hole();
                    double dh = H + 3.14159 - Ah; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); Ah += dh * Math.Min(1, d * 5);
                    Ax = h[0] + Math.Cos(H) * .3 * (1 - U); Az = h[1] + Math.Sin(H) * .3 * (1 - U); Ap = -.25 * U;
                    if (U >= 1) { St = Doing.In; Homes++; }
                }
                if (St != Doing.In)
                {
                    double gy = land.Underfoot(Ax, Az);
                    Ay = St == Doing.Out ? gy - .25 * (1 - U) : St == Doing.Go ? gy - .25 * U : gy;
                    if (St != Doing.Out && St != Doing.Go) MaxGap = Math.Max(MaxGap, Math.Abs(Ay - gy));
                    MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(Ax - X, Az - Z));
                }
                foreach (var p in D) { p.Vy -= 3 * d; p.X += p.Vx * d; p.Y += p.Vy * d; p.Z += p.Vz * d; }
                D.RemoveAll(p => !(p.Y > land.Underfoot(p.X, p.Z)));
            }
            Shown = true;
            HoleAt[0] = X; HoleAt[1] = Y - .03; HoleAt[2] = Z; HoleAt[3] = -H; HoleAt[4] = K;
            if (St != Doing.In) { BodyAt[0] = Ax; BodyAt[1] = Ay; BodyAt[2] = Az; BodyAt[3] = -Ah; BodyAt[4] = Ap; BodyAt[5] = S; NBody = 1; }
            else NBody = 0;
            int n = 0;
            foreach (var p in D) { var o = DirtAt[n++]; o[0] = p.X; o[1] = p.Y; o[2] = p.Z; o[3] = K; }
            NDirt = n;
        }
    }
}
