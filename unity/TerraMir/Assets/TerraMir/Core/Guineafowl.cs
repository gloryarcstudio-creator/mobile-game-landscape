// Helmeted guineafowl on the Smoky Hill (step U368), the prototype's updateCsr491 (CSR, csrSite, csrOk, csrPick, csrRun): every 8 s
// until found, the place is looked for as the gazelles' (warm-land cell middles on good ground 3.5–10 from the crater, away from the
// other warm-land scenes, 3 from the hyraxes and the klipspringers) and 4 from the cheetahs and the gazelles; the patch is the .15
// grid within .8 on good ground within .6 in height (at least 60 points); more points first. Seven guineafowl (a round slate body
// with white dots, a blue-white head, red wattles, a brown casque) walk .12 a second between patch points and peck (heads bobbing)
// 1.5–3 s. Every 12–18 s (or on Run()) they look up (.5 s) and dash .55 a second one after another (.15 s apart) to patch points
// about .7 along one way; two of them flutter up (.6 s, .2 high, wings out); then they stand 1 s and go back to pecking. Shown while
// land 7 is open, the view under 30 and the place within 14 of it; it fades in and out. The chronicle and a message on the first
// dash seen near. Looks and sound.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Guineafowl
    {
        public const string CHRON = "csr491";       // «На склоне Дымной горы стайка цесарок в белый горошек клевала зёрнышки, а потом вдруг всполошилась и наперегонки побежала по склону, а две даже вспорхнули»
        public const string SEEN_T = "Цесарки бегут наперегонки";
        public const double SIZE = 1.6;             // CSR_S
        public const int N = 7, PH3 = 100;          // CSR_N; the warm lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.csrHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, slide, delay)

        public enum BDoing { Peck, Walk, Look, Wait, Dash, Stand }
        public sealed class Bird { public int Q; public BDoing St; public double X, Y, Z, Tx, Tz, H, T, U, Pk, Fu, Dl; public bool Fl; }

        // CSR
        public double K, Chk, X, Z, Dc, T = 10, U, A, MaxOff, MaxUp, MaxGap, Tt;
        public int Sites, Runs, Flutters, Pecks, Walks;
        public bool Init, Said, Running;            // Running: CSR.st is 'run'
        public List<double[]> P = new List<double[]>();
        public List<Bird> B = new List<Bird>();
        public readonly int[] Why = new int[4];     // CSR.why: good, 3.5–10 from the crater, far, patch
        // drawn while Shown: NBody birds at BodyAt [x, y, z, turn about y, about z, about x, size] (Euler YZX); NWing wings at WingAt
        // (the same layout)
        public bool Shown;
        public int NBody, NWing;
        public readonly double[][] BodyAt = new double[N][], WingAt = new double[4][];
        readonly LandShape land; readonly Lands lands; readonly Agamas agm; readonly Hyraxes dmn; readonly Klipspringers klp; readonly Cheetahs cht; readonly Gazelles gzl;

        public Guineafowl(LandShape land, Lands lands, Agamas agm, Hyraxes dmn, Klipspringers klp, Cheetahs cht, Gazelles gzl, int seed = 491)
        {
            this.land = land; this.lands = lands; this.agm = agm; this.dmn = dmn; this.klp = klp; this.cht = cht; this.gzl = gzl;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) BodyAt[k] = new double[7];
            for (int k = 0; k < 4; k++) WingAt[k] = new double[7];
        }

        // csrSite()
        public bool Site()
        {
            Sites++;
            double bs = 1e9, bx = 0, bz = 0, bdc = 0; List<double[]> bp = null;
            Array.Clear(Why, 0, Why.Length);
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 7) continue;
                    double x = i + .5, z = j + .5;
                    if (!agm.Good(x, z)) continue;
                    Why[0]++;
                    double dc = TerraMath.JsHypot(x - SmokingHill.X, z - SmokingHill.Z);
                    if (dc < 3.5 || dc > 10) continue;
                    Why[1]++;
                    if (!dmn.Far(x, z) || dmn.Init && TerraMath.JsHypot(x - dmn.X, z - dmn.Z) < 3 || klp.Init && TerraMath.JsHypot(x - klp.X, z - klp.Z) < 3
                        || cht.Init && TerraMath.JsHypot(x - cht.X, z - cht.Z) < 4 || gzl.Init && TerraMath.JsHypot(x - gzl.X, z - gzl.Z) < 4) continue;
                    Why[2]++;
                    double yc = land.Underfoot(x, z); var pts = new List<double[]>();
                    for (int b = -6; b <= 6; b++)
                        for (int a = -6; a <= 6; a++)
                        {
                            if (TerraMath.JsHypot(a, b) * .15 > .8) continue;
                            double px = x + a * .15, pz = z + b * .15;
                            if (agm.Good(px, pz) && Math.Abs(land.Underfoot(px, pz) - yc) < .6) pts.Add(new[] { px, pz });
                        }
                    if (pts.Count < 60) continue;
                    Why[3]++;
                    double sc = -pts.Count * .02 + Math.Abs(dc - 6.5) * .1 + .01 * TerraMath.Hash(i * 2.1, j * 1.7);
                    if (sc < bs) { bs = sc; bx = x; bz = z; bdc = dc; bp = pts; }
                }
            if (bp == null) { Init = false; return false; }   // «Нет места для цесарок»
            X = bx; Z = bz; Dc = bdc; P = bp; B = new List<Bird>();
            for (int q = 0; q < 90 && B.Count < N; q++)
            {
                var p = P[(int)Math.Floor(TerraMath.Hash(q * 1.9, Z) * P.Count) % P.Count];
                if (B.Any(o => TerraMath.JsHypot(o.X - p[0], o.Z - p[1]) < .14)) continue;
                B.Add(new Bird { Q = B.Count, X = p[0], Z = p[1], Y = land.Underfoot(p[0], p[1]), Tx = p[0], Tz = p[1], H = TerraMath.Hash(q, 2.9) * 6.283, St = BDoing.Peck, T = TerraMath.Hash(q, 4.1) * 3 });
            }
            if (B.Count < N) { Init = false; return false; }   // «Мало места для цесарок»
            Running = false; T = 10; Init = true;
            return true;
        }

        public bool Ok() => Init && lands.LandOpen(7) && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // csrOk

        // csrPick(A, r0, r1, ix, iz): the patch point r0–r1 from the bird that no other bird is heading for (within .13), nearest
        // (ix, iz), or with no (ix, iz) the one with the least random draw (one draw for each such point); null with none
        double[] Pick(Bird A, double r0, double r1, double? ix = null, double? iz = null)
        {
            double[] best = null; double bd = 1e9;
            foreach (var p in P)
            {
                double dd = TerraMath.JsHypot(p[0] - A.X, p[1] - A.Z);
                if (dd < r0 || dd > r1 || B.Any(o => o != A && TerraMath.JsHypot(o.Tx - p[0], o.Tz - p[1]) < .13)) continue;
                double sc = ix == null ? Rand() : TerraMath.JsHypot(p[0] - ix.Value, p[1] - iz.Value);
                if (sc < bd) { bd = sc; best = p; }
            }
            return best;
        }

        // csrRun() (G.csrRun): false with no guineafowl («Нет цесарок») or with them already running («Цесарки уже бегут»)
        public bool Run()
        {
            if (!Init || Running) return false;
            Running = true; U = 0; Runs++; A = Rand() * 6.283;
            int f0 = (int)Math.Floor(Rand() * N), f1 = (f0 + 1 + (int)Math.Floor(Rand() * (N - 1))) % N;
            foreach (var b in B) { b.St = BDoing.Look; b.T = .5; b.Dl = b.Q * .15; b.Fl = b.Q == f0 || b.Q == f1; b.Fu = 0; b.Tx = b.X; b.Tz = b.Z; }
            return true;
        }

        Berths room;                                // step U981: they peck beside each other
        void Hide() { Shown = false; NBody = NWing = 0; }

        // updateCsr491(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                if (!Running) { if ((T -= d) <= 0) { T = 12 + Rand() * 6; Run(); } }
                else if (B.All(b => b.St == BDoing.Peck || b.St == BDoing.Walk)) Running = false;
                foreach (var b in B)
                {
                    double up = 0;
                    if (b.St == BDoing.Peck)
                    {
                        b.Pk += d;
                        if ((b.T -= d) <= 0) { var p = Pick(b, .2, .5); if (p != null) { b.Tx = p[0]; b.Tz = p[1]; b.St = BDoing.Walk; Walks++; } else b.T = 1; }
                        if (b.Pk > .45) { b.Pk = 0; Pecks++; }
                    }
                    else if (b.St == BDoing.Walk || b.St == BDoing.Dash)
                    {
                        bool dash = b.St == BDoing.Dash;
                        double sp = dash ? .55 : .12, dx = b.Tx - b.X, dz = b.Tz - b.Z, L = TerraMath.JsHypot(dx, dz), v = sp * d;
                        double dh = Math.Atan2(dz, dx) - b.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); b.H += dh * Math.Min(1, d * (dash ? 10 : 5));
                        if (dash && b.Fl) { b.Fu += d; if (b.Fu < .6) up = .2 * Math.Sin(b.Fu / .6 * 3.14); else if (b.Fu - d < .6) Flutters++; }
                        if (L <= v)
                        {
                            b.X = b.Tx; b.Z = b.Tz;
                            if (dash)
                            {
                                b.St = BDoing.Stand; b.T = 1;
                                if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                            }
                            else { b.St = BDoing.Peck; b.T = 1.5 + Rand() * 1.5; }
                        }
                        else { b.X += dx / L * v; b.Z += dz / L * v; }
                    }
                    else if (b.St == BDoing.Look) { if ((b.T -= d) <= 0) b.St = BDoing.Wait; }
                    else if (b.St == BDoing.Wait)
                    {
                        if ((b.Dl -= d) <= 0)
                        {
                            var p = Pick(b, .4, 1.0, b.X + Math.Cos(A) * .7, b.Z + Math.Sin(A) * .7) ?? Pick(b, .2, .6);
                            if (p != null) { b.Tx = p[0]; b.Tz = p[1]; }
                            b.St = BDoing.Dash;
                            if (near && b.Q == 0) Tone?.Invoke(1300, .05, .006, "square", -200, 0);
                        }
                    }
                    else if (b.St == BDoing.Stand) { if ((b.T -= d) <= 0) { b.St = BDoing.Peck; b.T = 1 + Rand() * 2; } }
                    double gy = land.Underfoot(b.X, b.Z); b.Y = gy + up; MaxUp = Math.Max(MaxUp, up);
                    if (up == 0) MaxGap = Math.Max(MaxGap, Math.Abs(b.Y - gy));
                    MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(b.X - X, b.Z - Z));
                }
            }
            Shown = true;
            int n = 0, nw = 0; double tt = Tt; room ??= new Berths(land, N, .33, .2) { Seen = true };
            foreach (var b in B)
            {
                bool dash = b.St == BDoing.Dash;
                double pk = b.St == BDoing.Peck ? -.5 * Math.Max(0, Math.Sin(tt * 14 + b.Q * 1.3)) : 0, bob = b.St == BDoing.Walk || dash ? .03 * Math.Sin(tt * (dash ? 22 : 12) + b.Q) : 0;
                double gx = b.X, gz = b.Z, up = room.At(b.Q, ref gx, ref gz, Math.PI / 2 - b.H, !(dash && b.Fl && b.Fu < .6), b.St == BDoing.Walk || dash);
                var o = BodyAt[n++]; o[0] = gx; o[1] = b.Y + up; o[2] = gz; o[3] = -b.H; o[4] = pk * .6 + bob + (dash ? -.15 : 0); o[5] = 0; o[6] = S;
                if (dash && b.Fl && b.Fu < .6 && nw < 4)
                {
                    double fa = .8 * Math.Sin(tt * 20 + b.Q);
                    for (int sd = 0; sd < 2; sd++) { var w = WingAt[nw++]; w[0] = gx; w[1] = b.Y + up + .1 * S; w[2] = gz; w[3] = -b.H; w[4] = 0; w[5] = sd == 1 ? Math.PI - fa : fa; w[6] = S; }
                }
            }
            NBody = n; NWing = nw; room.Part(Math.Max(0, dt));
        }
    }
}
