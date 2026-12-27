// Fiddler crabs on the atoll's beach (step U327), the prototype's updateSkr450 (SKR, skrGood, skrSite, skrOk, skrScare): every 6 s
// while all are out the place is checked: a free beach cell of the atoll with a water cell beside it, 1.8 from the coconut crab's
// palm and crevice, whose 7×7 points .1 apart (centred .12 back from the water, each with .06 of good sand round it; 11 of 12
// points .32 out good too, for the sand patch) give 6–8 burrows .2 or more apart, nearest the middle first; most burrows, then most
// good points. Crabs (drawn twice true size; 2, 5 and 7 are females with two small claws, the rest males with one huge orange
// claw and a small one) shuffle sideways round their burrows (within .1), scoop sand at the mouth (every 4th scoop leaves a pellet,
// 40 kept) and the males wave the big claw in runs of 3–5. A scare (every 25–40 s, the coconut crab within .9 or Scare()) sends
// them all running .5 a second to their burrows and in; 3–6 s later they come out again (1.2 s). Shown while land 8 is open, the
// view under 26 and the colony within 12 of it; they fade in and out. The chronicle and a message on the first wave seen near.
// Looks and sound only.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class FiddlerCrabs
    {
        public const string CHRON = "skr450";       // «На берегу атолла крабы-скрипачи машут огромными клешнями у своих норок»
        public const string SEEN_T = "Крабы-скрипачи машут клешнями";
        public const double SIZE = 2;               // SKR_S
        public const int NB = 8, ND = 40, PH3 = 100;   // the most burrows; pellets kept; the warm lands' first row
        public static readonly int MALE = 0x3a86b8, FEMALE = 0x9a7a58;   // the carapaces' colours
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.skrHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Mood { Calm, Scare }
        public enum Doing { Out, Run, Sink, Hide }
        public sealed class Crab { public int Q; public bool Male; public double X, Z, H, Tx, Tz, Mt, Out = 1, T, Wv, Wt, Sc; public int Wn; public Doing St; }
        public sealed class Pellet { public double X, Z, L; }

        // SKR
        public double K, Chk, X, Z, Sa, ST = 30, Tt;
        public int Sites, Waves, Scoops, Scares, Hides, Emerges;
        public bool Init, Said;
        public Mood St;
        public List<double[]> P = new List<double[]>();   // the burrows [x, z]
        public List<Crab> C = new List<Crab>();
        public readonly List<Pellet> D = new List<Pellet>();
        // drawn while Shown: the sand patch at PatchAt [x, y, z, turn about y, size across] (1 high); NBurrow burrows at BurrowAt [x,
        // y, z, size]; NBody crabs at BodyAt [x, y, z, turn about y, size], each a carapace (Male's or a female's colour) and legs;
        // a male's big claw moved (.035, .03, .05), turned -.5 about y and ClawZ about z, and his small one moved (.04, .028, -.03),
        // turned .3 about y and PinZ[0] about z; a female's two small claws moved (.04, .028, ±.03), turned ∓.3 about y and PinZ[0]
        // (the + one) and PinZ[1] about z; NPellet pellets at PelletAt [x, y, z, size]
        public bool Shown;
        public int NBurrow, NBody, NPellet;
        public readonly double[] PatchAt = new double[5];
        public readonly double[][] BurrowAt = new double[NB][], BodyAt = new double[NB][], PinZ = new double[NB][], PelletAt = new double[ND][];
        public readonly double[] ClawZ = new double[NB];
        public readonly bool[] BodyMale = new bool[NB];
        readonly LandShape land; readonly Lands lands; readonly CoconutCrab kkr;

        public FiddlerCrabs(LandShape land, Lands lands, CoconutCrab kkr, int seed = 450)
        {
            this.land = land; this.lands = lands; this.kkr = kkr;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int q = 0; q < NB; q++) { BurrowAt[q] = new double[4]; BodyAt[q] = new double[5]; PinZ[q] = new double[2]; }
            for (int q = 0; q < ND; q++) PelletAt[q] = new double[4];
        }

        // lifeGround68(c, 8)
        bool Life(int c)
        {
            int o = land.Obj[c];
            return !land.Thorny(c) && land.Region[c] == 8 && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && land.Path[c] == 0
                && (o == 0 || o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY) && !lands.Hidden(c);
        }

        // skrGood(x, z): free atoll ground on the cell's flat level, above the water
        public bool Good(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j);
            if (!Life(c) || land.Obj[c] != 0) return false;
            double y = land.Underfoot(x, z);
            return y > LandShape.WATER + .05 && Math.Abs(y - land.Heights[c] * LandShape.STEP) < .02;
        }

        static readonly int[][] SIDES = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };

        // skrSite()
        public bool Site()
        {
            Sites++;
            double bs = 0, bx = 0, bz = 0, bSa = 0; List<double[]> bB = null;
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 8) continue;
                    double x = i + .5, z = j + .5;
                    if (!Life(c) || land.Obj[c] != 0) continue;
                    bool wet = false; double wx = 0, wz = 0;
                    foreach (var o in SIDES)
                        if (land.Inb(i + o[0], j + o[1]) && land.Heights[land.Idx(i + o[0], j + o[1])] < 2) { wet = true; wx += o[0]; wz += o[1]; }
                    if (!wet || (wx == 0 && wz == 0)) continue;
                    double wl = TerraMath.JsHypot(wx, wz), ex = x - wx / wl * .12, ez = z - wz / wl * .12;
                    Sa = Math.Atan2(wz, wx);
                    if (kkr.Init && (TerraMath.JsHypot(x - kkr.P[0], z - kkr.P[1]) < 1.8 || TerraMath.JsHypot(x - kkr.B[0], z - kkr.B[1]) < 1.8)) continue;
                    var G = new List<double[]>();
                    for (int b = -3; b <= 3; b++)
                        for (int a = -3; a <= 3; a++)
                        {
                            double px = ex + a * .1, pz = ez + b * .1;
                            if (Good(px, pz) && Good(px + .06, pz) && Good(px - .06, pz) && Good(px, pz + .06) && Good(px, pz - .06))
                                G.Add(new[] { px, pz, TerraMath.JsHypot(a, b) + .01 * TerraMath.Hash(px * 7, pz * 3) });
                        }
                    if (G.Count < 6) continue;
                    var B = new List<double[]>();
                    foreach (var p in G.OrderBy(g => g[2]))   // a stable sort, as the page's
                    {
                        if (B.Count >= 8) break;
                        if (B.All(q => TerraMath.JsHypot(p[0] - q[0], p[1] - q[1]) >= .2)) B.Add(p);
                    }
                    if (B.Count < 6) continue;
                    int fl = 0;
                    for (int q = 0; q < 12; q++) { double a = q * .5236; if (Good(ex + Math.Cos(a) * .32, ez + Math.Sin(a) * .32)) fl++; }
                    if (fl < 11) continue;
                    double sc = B.Count * 10 + G.Count + .01 * TerraMath.Hash(i * 1.1, j * 3.3);
                    if (sc > bs) { bs = sc; bx = ex; bz = ez; bB = B; bSa = Sa; }
                }
            if (bB == null) { Init = false; return false; }   // «Нет мокрого песка для крабов»
            X = bx; Z = bz; Sa = bSa;
            P = bB.Select(p => new[] { p[0], p[1] }).ToList();
            C = P.Select((p, k) => new Crab
            {
                Q = k, Male = k != 2 && k != 5 && k != 7, X = p[0], Z = p[1], H = TerraMath.Hash(p[0] * 5, p[1] * 7) * 6.283, Tx = p[0], Tz = p[1],
                Mt = 1 + k * .3, St = Doing.Out, Out = 1, T = 0, Wv = 0, Wn = 0, Wt = 2 + k * .7, Sc = 0
            }).ToList();
            D.Clear(); St = Mood.Calm; ST = 30; Init = true;
            return true;
        }

        public bool Ok() => lands.LandOpen(8) && Init && CamDist() < 26 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 12;   // skrOk

        // skrScare() (G.skrScare): false when there are no crabs or they are already hiding
        public bool Scare()
        {
            if (!Init) return false;                // «Нет крабов»
            if (St != Mood.Calm) return false;      // «Уже прячутся»
            St = Mood.Scare; Scares++; ST = 25 + Rand() * 15;
            foreach (var c in C) { c.St = Doing.Run; c.Wn = 0; c.Wv = 0; }
            return true;
        }

        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(8)) { if (Init) { Init = false; K = 0; } Blank(); return; }
            if ((Chk -= d) <= 0) { Chk = 6; if (!Init || (St == Mood.Calm && !P.All(p => Good(p[0], p[1])))) Site(); }
            bool on = Ok(); K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Blank(); return; }
            double S = SIZE * K;
            bool near = CamDist() < 20 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 8;
            if (!Hold)
            {
                Tt += d;
                if (St == Mood.Calm) { if ((ST -= d) <= 0 || (kkr.Init && TerraMath.JsHypot(kkr.X - X, kkr.Z - Z) < .9)) Scare(); }
                else if (C.All(c => c.St == Doing.Out)) { St = Mood.Calm; Emerges++; }
                foreach (var c in C)
                {
                    var b = P[c.Q];
                    if (c.St == Doing.Out)
                    {
                        c.Out = Math.Min(1, c.Out + d / 1.2);
                        if ((c.Mt -= d) <= 0)
                        {
                            c.Mt = 1.5 + Rand() * 3;
                            double sh = (Rand() - .5) * .2, px = -Math.Sin(c.H), pz = Math.Cos(c.H), tx = b[0] + px * sh, tz = b[1] + pz * sh;
                            if (Good(tx, tz)) { c.Tx = tx; c.Tz = tz; }
                            c.H += (Rand() - .5) * .6;
                        }
                        double dx = c.Tx - c.X, dz = c.Tz - c.Z, L = TerraMath.JsHypot(dx, dz);
                        if (L > .005) { double v = Math.Min(L, .06 * d); c.X += dx / L * v; c.Z += dz / L * v; }
                        if (c.Male && c.Out >= 1)
                        {
                            if (c.Wn > 0)
                            {
                                c.Wv += d / .7;
                                if (c.Wv >= 1)
                                {
                                    c.Wv = 0; c.Wn--; Waves++;
                                    if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                                }
                            }
                            else if ((c.Wt -= d) <= 0)
                            {
                                c.Wt = 3 + Rand() * 5; c.Wn = 3 + (int)Math.Floor(Rand() * 3);
                                if (near) Tone?.Invoke(2400 + c.Q * 90, .03, .008, "sine", 200, 0);
                            }
                        }
                        c.Sc += d * 2.2;
                        if (c.Sc >= 1)
                        {
                            c.Sc -= 1; Scoops++;
                            if (Scoops % 4 == 0)
                            {
                                double a = Rand() * 6.283, r = .04 + Rand() * .06, x = c.X + Math.Cos(a) * r, z = c.Z + Math.Sin(a) * r;
                                if (Good(x, z)) { D.Add(new Pellet { X = x, Z = z, L = 40 }); if (D.Count > ND) D.RemoveAt(0); }
                            }
                        }
                    }
                    else if (c.St == Doing.Run)
                    {
                        double dx = b[0] - c.X, dz = b[1] - c.Z, L = TerraMath.JsHypot(dx, dz);
                        if (L < .01) c.St = Doing.Sink;
                        else { double v = Math.Min(L, .5 * d); c.X += dx / L * v; c.Z += dz / L * v; }
                    }
                    else if (c.St == Doing.Sink)
                    {
                        c.Out = Math.Max(0, c.Out - d / .3);
                        if (c.Out <= 0) { c.St = Doing.Hide; c.T = 3 + Rand() * 3; Hides++; }
                    }
                    else if ((c.T -= d) <= 0) { c.St = Doing.Out; c.Tx = b[0]; c.Tz = b[1]; }
                }
                foreach (var p in D) p.L -= d;
                D.RemoveAll(p => !(p.L > 0));
            }
            Shown = true;
            PatchAt[0] = X; PatchAt[1] = land.Underfoot(X, Z) + .004; PatchAt[2] = Z; PatchAt[3] = -Sa; PatchAt[4] = K;
            int nb = 0;
            foreach (var c in C)
            {
                var b = P[c.Q]; var h = BurrowAt[c.Q];
                h[0] = b[0]; h[1] = land.Underfoot(b[0], b[1]); h[2] = b[1]; h[3] = S;
                if (c.Out <= .001) continue;
                double y = land.Underfoot(c.X, c.Z) - (1 - c.Out) * .075 * S, bob = c.St == Doing.Run ? .004 * Math.Abs(Math.Sin(Tt * 30 + c.Q)) : 0;
                var o = BodyAt[nb]; o[0] = c.X; o[1] = y + bob * S; o[2] = c.Z; o[3] = -c.H; o[4] = S;
                BodyMale[nb] = c.Male;
                double sw = Math.Sin(Math.PI * c.Sc) * .9;
                if (c.Male) { double w = c.Wn > 0 || c.Wv > 0 ? Math.Sin(Math.PI * c.Wv) : 0; ClawZ[nb] = -.25 + 1.55 * w; PinZ[nb][0] = -.5 + sw; }
                else { PinZ[nb][0] = -.5 + sw; PinZ[nb][1] = -.5 + Math.Sin(Math.PI * ((c.Sc + .5) % 1)) * .9; }
                nb++;
            }
            NBody = nb; NBurrow = C.Count;
            int n = 0;
            foreach (var p in D)
            {
                double f = Math.Min(1, p.L / 5); var o = PelletAt[n++];
                o[0] = p.X; o[1] = land.Underfoot(p.X, p.Z) + .004 * S; o[2] = p.Z; o[3] = S * f;
            }
            NPellet = n;
        }

        void Blank() { Shown = false; NBurrow = NBody = NPellet = 0; }
    }
}
