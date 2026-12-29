// A serval in tall grass (step U360), the prototype's updateSrv483 (SRV, srvGood, srvSite, srvOk, srvPounce): every 8 s until
// found, the place is looked for: warm-land cells on good ground (as the sunbirds'), away from the other scenes (as the
// mongooses') and 3 from the mongooses' mound and the aardvark's burrow; 5 or more of its 8 neighbours good ground on its step, no
// tree within 1.1, and 10 or more of 12 points (.5 and .95 out by turns) good ground of its step with no tree within .45; the most
// open, then the most points. A patch of tall grass (16 tufts) grows within .95. The serval (golden with black spots, long legs,
// huge ears) creeps (.22 a second) to points in the patch and listens 1.5–3 s (ears up, head turning); every 7–11 s (or on
// Pounce()) it crouches (.35 s), springs (.7 s, an arc .6 high, .6 forward) and lands front paws first (.5 s); half the time it
// comes up with a mouse (1.5 s), otherwise a little bird flutters off (1.2 s). Shown while land 7 is open, the view under 30 and
// the place within 14 of it; it fades in and out. The chronicle and a message on the first pounce seen near. Looks and sound.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Serval
    {
        public const string CHRON = "srv483";       // «В высокой траве на тёплой земле сервал долго слушал, насторожив огромные уши, а потом высоко подпрыгнул и обрушился на мышь»
        public const string SEEN_T = "Сервал прыгает в траве";
        public const double SIZE = 1.3;             // SRV_S
        public double Grown = SIZE;                // step U1119 (Core/Stature): how large it is drawn
        public const int NT = 16, PH3 = 100;        // grass tufts; the warm lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.srvHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, slide, delay)

        public enum Doing { Listen, Walk, Crouch, Leap, Pin, Eat }
        public sealed class Bird { public bool On; public double U, X, Y, Z, H; }

        // SRV
        public double K, Chk, X, Z, Y, T = 2, Pt = 8, U, Ax, Ay, Az, Ah, Ap, Tx, Tz, MaxUp, MaxOff, MaxGap, Tt;
        public int Sites, Lv, Pounces, Catches, Misses, Walks;
        public bool Init, Said, Catch;
        public Doing St;
        public double[] Fr;                         // where the crouch or leap started [x, y, z]
        public List<double[]> P = new List<double[]>();   // the points in the patch [x, z]
        public List<double[]> Tufts = new List<double[]>();   // SRV.T: [x, y, z, turn about y, height]
        public readonly Bird F = new Bird();
        public readonly int[] Why = new int[6];     // SRV.why: warm land, good, far, open, no trees, points
        // drawn while Shown: the tufts at GrassAt [x, y, z, turn about y, size xz, size y]; the serval at BodyAt [x, y, z, turn about
        // y, about z, size] (Euler YZX); NMouse (0 or 1) mouse at the body's matrix moved (.255, .255, 0) and turned 1.4 about y;
        // NBird (0 or 1) bird at BirdAt [x, y, z, turn about y, about z, about x, size] (Euler YZX)
        public bool Shown;
        public int NGrass, NMouse, NBird;
        public readonly double[][] GrassAt = new double[NT][];
        public readonly double[] BodyAt = new double[6], BirdAt = new double[7];
        readonly LandShape land; readonly Lands lands; readonly Sunbirds nkt; readonly Mongooses mng; readonly Aardvark ory;

        public Serval(LandShape land, Lands lands, Sunbirds nkt, Mongooses mng, Aardvark ory, int seed = 483)
        {
            this.land = land; this.lands = lands; this.nkt = nkt; this.mng = mng; this.ory = ory;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int q = 0; q < NT; q++) GrassAt[q] = new double[6];
        }

        // srvGood(x, z): good warm ground of the place's step, no tree within .45
        public bool Good(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            return land.Inb(i, j) && land.Region[land.Idx(i, j)] == 7 && nkt.Good(x, z) && land.Heights[land.Idx(i, j)] == Lv && nkt.Trees(x, z, .45).Count == 0;
        }

        // srvSite()
        public bool Site()
        {
            Sites++;
            double bs = -1e9, bx = 0, bz = 0; int blv = 0; List<double[]> bP = null;
            Array.Clear(Why, 0, Why.Length);
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    if (land.Region[land.Idx(i, j)] != 7) continue;
                    Why[0]++;
                    double x = i + .5, z = j + .5;
                    if (!nkt.Good(x, z)) continue;
                    Why[1]++;
                    if (!mng.Far(x, z) || mng.Init && TerraMath.JsHypot(x - mng.X, z - mng.Z) < 3 || ory.Init && TerraMath.JsHypot(x - ory.X, z - ory.Z) < 3) continue;
                    Why[2]++;
                    int lv = land.Heights[land.Idx(i, j)], op = 0;
                    for (int b = -1; b <= 1; b++)
                        for (int a = -1; a <= 1; a++)
                            if ((a != 0 || b != 0) && nkt.Good(x + a, z + b) && land.Heights[land.Idx(i + a, j + b)] == lv) op++;
                    if (op < 5) continue;
                    Why[3]++;
                    if (nkt.Trees(x, z, 1.1).Count > 0) continue;
                    Why[4]++;
                    Lv = lv;
                    var pts = new List<double[]>();
                    for (int q = 0; q < 12; q++)
                    {
                        double a = q * .5236, r = q % 2 != 0 ? .95 : .5, px = x + Math.Cos(a) * r, pz = z + Math.Sin(a) * r;
                        if (Good(px, pz)) pts.Add(new[] { px, pz });
                    }
                    if (pts.Count < 10) continue;
                    Why[5]++;
                    double sc = op + pts.Count * .5 + .01 * TerraMath.Hash(i * 3.3, j * 1.1);
                    if (sc > bs) { bs = sc; bx = x; bz = z; blv = lv; bP = pts; }
                }
            if (bP == null) { Init = false; return false; }   // «Нет места для сервала»
            X = bx; Z = bz; Lv = blv; P = bP; Y = land.Underfoot(X, Z);
            Tufts = new List<double[]>();
            for (int q = 0; q < NT; q++)
            {
                double a = q * 2.4 + TerraMath.Hash(q, X) * .5, r = .15 + .8 * Math.Sqrt((q + .5) / 16), x = X + Math.Cos(a) * r, z = Z + Math.Sin(a) * r;
                Tufts.Add(new[] { x, land.Underfoot(x, z), z, TerraMath.Hash(q * 1.7, Z) * 6.283, .8 + .5 * TerraMath.Hash(q * 2.9, X) });
            }
            Ax = X; Az = Z; Ay = Y; Ah = TerraMath.Hash(X, Z) * 6.283; St = Doing.Listen; T = 2; Pt = 8; Init = true;
            return true;
        }

        public bool Ok() => Init && lands.LandOpen(7) && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // srvOk

        // srvPounce() (G.srvPounce): false with no serval («Нет сервала») or one not listening or creeping («Сервал занят»)
        public bool Pounce()
        {
            if (!Init || St != Doing.Listen && St != Doing.Walk) return false;
            double tx = Ax + Math.Cos(Ah) * .6, tz = Az + Math.Sin(Ah) * .6;
            if (!Good(tx, tz) || TerraMath.JsHypot(tx - X, tz - Z) > 1)
            {
                double bd = -1;
                foreach (var p in P)
                {
                    double dd = TerraMath.JsHypot(p[0] - Ax, p[1] - Az);
                    if (dd > .35 && dd < .9 && (bd < 0 || Math.Abs(dd - .6) < bd)) { bd = Math.Abs(dd - .6); tx = p[0]; tz = p[1]; }
                }
                if (bd < 0) { tx = P[0][0]; tz = P[0][1]; }
            }
            Tx = tx; Tz = tz; St = Doing.Crouch; U = 0; Fr = new[] { Ax, Ay, Az }; Pounces++;
            return true;
        }

        void Hide() { Shown = false; NGrass = NMouse = NBird = 0; }

        // updateSrv483(dt, t)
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
                Tt += d; double tt = Tt;
                if (St == Doing.Listen)
                {
                    Ap = .08; Ah += Math.Sin(tt * 1.7) * .4 * d; Pt -= d;
                    if ((T -= d) <= 0)
                    {
                        if (Pt <= 0) { Pt = 7 + Rand() * 4; Pounce(); }
                        else
                        {
                            var C = P.Where(p => TerraMath.JsHypot(p[0] - Ax, p[1] - Az) > .3).ToList();
                            int k = (int)Math.Floor(Rand() * C.Count);
                            var to = k < C.Count ? C[k] : P[0];
                            Tx = to[0]; Tz = to[1]; St = Doing.Walk; Walks++;
                        }
                    }
                }
                else if (St == Doing.Walk)
                {
                    Pt -= d;
                    double dx = Tx - Ax, dz = Tz - Az, len = TerraMath.JsHypot(dx, dz), v = .22 * d;
                    double dh = Math.Atan2(dz, dx) - Ah; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh));
                    Ah += dh * Math.Min(1, d * 4); Ap = -.08;
                    if (len <= v) { Ax = Tx; Az = Tz; St = Doing.Listen; T = 1.5 + Rand() * 1.5; }
                    else if (Math.Abs(dh) < 1.2) { Ax += dx / len * v; Az += dz / len * v; }
                    Ay = land.Underfoot(Ax, Az);
                }
                else if (St == Doing.Crouch)
                {
                    U = Math.Min(1, U + d / .35);
                    double dh = Math.Atan2(Tz - Az, Tx - Ax) - Ah; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh));
                    Ah += dh * Math.Min(1, d * 10); Ap = -.12 * U; Ay = land.Underfoot(Ax, Az) - .05 * U;
                    if (U >= 1) { St = Doing.Leap; U = 0; Fr = new[] { Ax, land.Underfoot(Ax, Az), Az }; }
                }
                else if (St == Doing.Leap)
                {
                    U = Math.Min(1, U + d / .7);
                    double g = U, gy = land.Underfoot(Tx, Tz); var A = Fr;
                    Ax = A[0] + (Tx - A[0]) * g; Az = A[2] + (Tz - A[2]) * g; Ay = A[1] + (gy - A[1]) * g + .6 * 4 * g * (1 - g); Ap = .7 * (1 - g) - .8 * g;
                    MaxUp = Math.Max(MaxUp, Ay - Math.Max(A[1], gy));
                    if (g >= 1)
                    {
                        St = Doing.Pin; T = .5; Ay = gy; Catch = Rand() < .5;
                        if (near) Tone?.Invoke(240, .05, .01, "sine", -60, 0);
                    }
                }
                else if (St == Doing.Pin)
                {
                    Ap = -.55;
                    if ((T -= d) <= 0)
                    {
                        if (Catch) { St = Doing.Eat; T = 1.5; Catches++; }
                        else
                        {
                            St = Doing.Listen; T = 1 + Rand(); Misses++;
                            F.On = true; F.U = 0; F.X = Ax + Math.Cos(Ah) * .25; F.Y = Ay + .05; F.Z = Az + Math.Sin(Ah) * .25; F.H = Ah + (Rand() - .5) * 2;
                        }
                        if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                }
                else if (St == Doing.Eat)
                {
                    Ap = .05;
                    if ((T -= d) <= 0) { St = Doing.Listen; T = 1.5 + Rand(); }
                }
                if (F.On) { F.U += d / 1.2; F.X += Math.Cos(F.H) * 1.6 * d; F.Z += Math.Sin(F.H) * 1.6 * d; F.Y += 1.1 * d; if (F.U >= 1) F.On = false; }
                MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(Ax - X, Az - Z));
                if (St == Doing.Listen || St == Doing.Walk || St == Doing.Eat) MaxGap = Math.Max(MaxGap, Math.Abs(Ay - land.Underfoot(Ax, Az)));
            }
            Shown = true;
            int n = 0;
            foreach (var g in Tufts) { var o = GrassAt[n++]; o[0] = g[0]; o[1] = g[1] - .01; o[2] = g[2]; o[3] = g[3]; o[4] = K; o[5] = K * g[4]; }
            NGrass = n;
            BodyAt[0] = Ax; BodyAt[1] = Ay; BodyAt[2] = Az; BodyAt[3] = -Ah; BodyAt[4] = Ap; BodyAt[5] = S;
            NMouse = St == Doing.Eat ? 1 : 0;
            if (F.On)
            {
                BirdAt[0] = F.X; BirdAt[1] = F.Y; BirdAt[2] = F.Z; BirdAt[3] = -F.H; BirdAt[4] = .3; BirdAt[5] = Math.Sin(Tt * 30) * .6; BirdAt[6] = K * 1.2; NBird = 1;
            }
            else NBird = 0;
        }
    }
}
