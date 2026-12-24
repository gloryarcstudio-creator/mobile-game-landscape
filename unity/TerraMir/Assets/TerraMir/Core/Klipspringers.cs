// Klipspringers on the Smoky Hill (step U352), the prototype's updateKlp475 (KLP, klpSite, klpOk, klpHop): every 8 s until found,
// the place is looked for: warm-land cells, good ground (as the agamas'), 4–9.5 from the crater, flat on their step (agmLvl), away
// from the other warm-land scenes (as the hyraxes') and 3 from the hyraxes, with two more rock points .85 out (good ground within
// .4 in height, away as well) at least 1.5 apart in angle; nearest 6 from the crater. Three tall flat-topped rocks (heights .9, 1.1,
// .8) stand at those points on the lowest ground under them. Two klipspringers (olive-grey, big ears, the male with short horns)
// stand on rock tops on tiptoe, turn and look about (their ears flick), and every 4–7 s (or on Hop()) one bounds to the free rock
// (.55 s, an arc .35 over the higher top) and lands lightly. Shown while land 7 is open, the view under 30 and the place within 14
// of it; it fades in and out. The chronicle and a message on the first hop seen near. Looks and sound.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Klipspringers
    {
        public const string CHRON = "klp475";       // «На склоне Дымной горы пара клипспрингеров перепрыгивала с камня на камень, стоя на самых кончиках копыт»
        public const string SEEN_T = "Клипспрингеры прыгают по камням";
        public const double SIZE = 1.3;             // KLP_S
        public static readonly double[] ROCK_H = { .9, 1.1, .8 };   // KLP_H
        public const int PH3 = 100, N = 2;          // the warm lands' first row; klipspringers
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.klpHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, slide, delay)

        public enum Doing { Stand, Hop }
        public sealed class Rock { public double X, Z, Y, Top; }
        public sealed class Buck { public int Q, Ri; public double X, Y, Z, H, Th, T, U, Ear, Lt; public double[] From, To; public Doing St; }

        // KLP
        public double K, Chk, X, Z, Dc, Ht = 4, MinUp = 9, MaxOff, Tt;
        public int Sites, Hops, Looks;
        public bool Init, Said;
        public List<Rock> R = new List<Rock>();
        public List<Buck> A = new List<Buck>();
        public readonly int[] Why = new int[6];     // KLP.why: warm land, good, 4–9.5 from the crater, flat, far, two rock points
        // drawn while Shown: the three rocks at RockAt [x, y, z, turn about y, size xz, size y]; NBody klipspringers at BodyAt [x, y,
        // z, turn about y, about z, size x, y, z] (Euler YZX); NHorn horns, drawn as BodyAt[0]
        public bool Shown;
        public int NRock, NBody, NHorn;
        public readonly double[][] RockAt = new double[3][], BodyAt = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly Agamas agm; readonly Hyraxes dmn;

        public Klipspringers(LandShape land, Lands lands, Agamas agm, Hyraxes dmn, int seed = 475)
        {
            this.land = land; this.lands = lands; this.agm = agm; this.dmn = dmn;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 3; k++) RockAt[k] = new double[6];
            for (int k = 0; k < N; k++) BodyAt[k] = new double[8];
        }

        // klpSite()
        void Site()
        {
            Sites++;
            double bs = 1e9, bx = 0, bz = 0, bdc = 0; double[][] bp = null;
            Array.Clear(Why, 0, Why.Length);
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 7) continue;
                    Why[0]++;
                    double x = i + .5, z = j + .5;
                    if (!agm.Good(x, z)) continue;
                    Why[1]++;
                    double dc = TerraMath.JsHypot(x - SmokingHill.X, z - SmokingHill.Z);
                    if (dc < 4 || dc > 9.5) continue;
                    Why[2]++;
                    int lv = land.Heights[c];
                    if (!agm.Lvl(x, z, lv)) continue;
                    Why[3]++;
                    if (!dmn.Far(x, z) || dmn.Init && TerraMath.JsHypot(x - dmn.X, z - dmn.Z) < 3) continue;
                    Why[4]++;
                    double yc = land.Underfoot(x, z); var nb = new List<double[]>();
                    for (int q = 0; q < 8; q++)
                    {
                        double t = q * .785, px = x + Math.Cos(t) * .85, pz = z + Math.Sin(t) * .85;
                        if (agm.Good(px, pz) && Math.Abs(land.Underfoot(px, pz) - yc) < .4 && dmn.Far(px, pz)) nb.Add(new[] { Math.Cos(t) * .85, Math.Sin(t) * .85, t });
                    }
                    double[][] pr = null;
                    for (int u = 0; u < nb.Count && pr == null; u++)
                        for (int v = u + 1; v < nb.Count; v++)
                        {
                            double da = Math.Abs(nb[u][2] - nb[v][2]); da = Math.Min(da, 6.283 - da);
                            if (da >= 1.5) { pr = new[] { nb[u], nb[v] }; break; }
                        }
                    if (pr == null) continue;
                    Why[5]++;
                    double sc = Math.Abs(dc - 6) + .01 * TerraMath.Hash(i * 3.3, j * 1.9);
                    if (sc < bs) { bs = sc; bx = x; bz = z; bdc = dc; bp = new[] { new double[] { 0, 0 }, pr[0], pr[1] }; }
                }
            if (bp == null) { Init = false; return; }   // «Нет скал для клипспрингеров»
            X = bx; Z = bz; Dc = bdc;
            R = new List<Rock>();
            for (int q = 0; q < 3; q++)
            {
                double x = X + bp[q][0], z = Z + bp[q][1];
                double y = Math.Min(land.Underfoot(x, z), Math.Min(land.Underfoot(x + .15, z), Math.Min(land.Underfoot(x - .15, z), Math.Min(land.Underfoot(x, z + .15), land.Underfoot(x, z - .15))))) - .04;
                R.Add(new Rock { X = x, Z = z, Y = y, Top = y + .36 * ROCK_H[q] });
            }
            A = new List<Buck>();
            for (int q = 0; q < N; q++)
                A.Add(new Buck { Q = q, Ri = q, X = R[q].X, Y = R[q].Top, Z = R[q].Z, H = q * 2.2 + .5, Th = q * 2.2 + .5, St = Doing.Stand, T = 1 + q, U = 0, Ear = 0, Lt = 2 + q * 1.5 });
            Ht = 4; Init = true;
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // klpOk

        // klpHop() (G.klpHop): false when there are no klipspringers or neither is standing
        public bool Hop()
        {
            if (!Init) return false;                // «Нет клипспрингеров»
            var free = new[] { 0, 1, 2 }.Where(r => !A.Any(o => o.Ri == r)).ToList();
            var stand = A.Where(o => o.St == Doing.Stand).ToList();
            int pick = (int)Math.Floor(Rand() * 2);
            var a = pick < stand.Count ? stand[pick] : stand.FirstOrDefault();
            if (a == null || free.Count == 0) return false;   // «Клипспрингеры заняты»
            var rk = R[free[0]];
            a.From = new[] { a.X, a.Y, a.Z }; a.To = new[] { rk.X, rk.Top, rk.Z }; a.Ri = free[0]; a.St = Doing.Hop; a.U = 0;
            a.H = Math.Atan2(rk.Z - a.From[2], rk.X - a.From[0]); Ht = Math.Max(Ht, 4);
            return true;
        }

        void Hide() { Shown = false; NRock = NBody = NHorn = 0; }

        // updateKlp475(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K;
            bool near = CamDist() < 22 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 9;
            if (!Hold)
            {
                Tt += d;
                if ((Ht -= d) <= 0) { Ht = 4 + Rand() * 3; Hop(); }
                foreach (var a in A)
                {
                    a.Ear = Math.Max(0, a.Ear - d * 4);
                    if (a.St == Doing.Stand)
                    {
                        var rk = R[a.Ri]; a.X = rk.X; a.Y = rk.Top; a.Z = rk.Z;
                        if ((a.Lt -= d) <= 0) { a.Lt = 1.5 + Rand() * 2; a.Th = a.H + (Rand() - .5) * 2.4; a.Ear = 1; Looks++; }
                        double dh = a.Th - a.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); a.H += dh * Math.Min(1, d * 3);
                        MinUp = Math.Min(MinUp, a.Y - rk.Top + .001);
                    }
                    else
                    {
                        a.U = Math.Min(1, a.U + d / .55);
                        double f = a.U; var P = a.From; var B = a.To; double pk = Math.Max(P[1], B[1]) + .35;
                        a.X = P[0] + (B[0] - P[0]) * f; a.Z = P[2] + (B[2] - P[2]) * f; a.Y = P[1] + (B[1] - P[1]) * f + (pk - (P[1] + B[1]) / 2) * 4 * f * (1 - f);
                        if (f >= 1)
                        {
                            a.St = Doing.Stand; a.Th = a.H; Hops++;
                            if (near) Tone?.Invoke(300, .05, .01, "sine", -80, 0);
                            if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        }
                    }
                    MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(a.X - X, a.Z - Z));
                }
            }
            Shown = true;
            for (int q = 0; q < R.Count; q++)
            {
                var rk = R[q]; var o = RockAt[q];
                o[0] = rk.X; o[1] = rk.Y; o[2] = rk.Z; o[3] = q * 2.1 + TerraMath.Hash(rk.X, rk.Z); o[4] = K; o[5] = K * ROCK_H[q];
            }
            NRock = R.Count;
            int n = 0, nh = 0;
            foreach (var a in A)
            {
                bool hop = a.St == Doing.Hop;
                double hp = hop ? Math.Sin(Math.PI * a.U) : 0, pitch = hop ? .4 * (1 - 2 * a.U) : 0;
                var o = BodyAt[n++];
                o[0] = a.X; o[1] = a.Y; o[2] = a.Z; o[3] = -a.H; o[4] = pitch; o[5] = S * (1 + .12 * hp); o[6] = S * (1 - .1 * hp); o[7] = S;
                if (a.Q == 0) nh++;
            }
            NBody = n; NHorn = nh;
        }
    }
}
