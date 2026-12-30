// Colobus monkeys on the warm land's crowns (step U350), the prototype's updateKlb473 (KLB, klbTreeOk, klbSite, klbOk, klbLeap):
// every 8 s, until found or when one of its trees went, three grown warm-land trees are looked for (as the turacos', not the
// turacos' own) whose crown tops are 1.2–2.6 apart each from each, their middle away from the other scenes (as the turacos') and
// 3.5 from the turacos; a spread nearest 1.9 first. Three colobus (black, a white ring round the face, long white capes down their
// sides) sit on the crown tops with their white tails hanging over the crown; now and then one grooms another on the same crown
// (moves beside it, its head bobbing); every 6–10 s (or on Leap()) one leaps to another crown (1 s, an arc .5 high) stretched out,
// capes flared, tail streaming. Shown while land 7 is open, the view under 30 and within 14 of their middle; they fade in and out.
// The chronicle and a message on the first leap seen near. Looks only.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Colobus
    {
        public const string CHRON = "klb473";       // «По кронам леса Тёплой земли прыгали чёрно-белые колобусы, и их белые накидки и хвосты развевались в прыжке»
        public const string SEEN_T = "Колобусы прыгают по кронам";
        public const double SIZE = 1.8;             // KLB_S
        public const int N = 3, PH3 = 100;          // monkeys; the warm lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.klbHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Sit, Leap }
        public sealed class Monkey { public int Q, Ti; public double A, R, X, Y, Z, H, T, U, Gr; public double[] From, To; public Doing St; }

        // KLB
        public double K, Chk, Cx, Cz, Lt = 6, MinUp = 9, MaxOff, Tt;
        public int Sites, Leaps, Grooms;
        public bool Init, Said;
        public int[] Trees = new int[0];            // KLB.T
        public List<Monkey> M = new List<Monkey>();
        public readonly int[] Why = new int[4];     // KLB.why: trees, good, trios, far
        // drawn while Shown: the three at BodyAt [x, y, z, turn about y, about z, size x, y, z] (Euler YZX); their tails at TailAt
        // [leaping, turn about z]: while it sits the tail hangs from the body's point (-.04, .03, 0), turned about z and sized as the
        // body's x, upright; while it leaps it trails on the body, moved (-.04, .03, 0) and turned about z
        public bool Shown;
        public int NBody;
        public readonly double[][] BodyAt = new double[N][], TailAt = new double[N][];
        readonly LandShape land; readonly Lands lands; readonly FishEagle orl; readonly Turacos trk;

        public Colobus(LandShape land, Lands lands, FishEagle orl, Turacos trk, int seed = 473)
        {
            this.land = land; this.lands = lands; this.orl = orl; this.trk = trk;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { BodyAt[k] = new double[8]; TailAt[k] = new double[2]; }
        }

        // klbTreeOk(c)
        public bool TreeOk(int c) => trk.TreeOk(c) && !(trk.Init && trk.Trees.Contains(c));

        // klbSite()
        void Site()
        {
            Sites++;
            int[] best = null; double bs = 1e9, bx = 0, bz = 0;
            Array.Clear(Why, 0, Why.Length);
            var L = new List<int>();
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 7 || land.Obj[c] != Flora.T_TREE) continue;
                    Why[0]++;
                    if (!TreeOk(c)) continue;
                    Why[1]++;
                    L.Add(c);
                }
            var tp = new Dictionary<int, double[]>();
            foreach (int c in L) tp[c] = orl.TreeTop(c);
            Func<int, int, double> dd = (a, b) => { var p = tp[a]; var q = tp[b]; return TerraMath.JsHypot(p[0] - q[0], p[2] - q[2]); };
            foreach (int a in L)
            {
                var pa = tp[a];
                var nb = L.Where(b => b != a && Math.Abs(tp[b][0] - pa[0]) < 2.7 && Math.Abs(tp[b][2] - pa[2]) < 2.7).ToList();
                for (int x = 0; x < nb.Count; x++)
                    for (int y = x + 1; y < nb.Count; y++)
                    {
                        int b = nb[x], c = nb[y];
                        if (!(a < b && b < c)) continue;
                        double d1 = dd(a, b), d2 = dd(b, c), d3 = dd(a, c);
                        if (Math.Min(d1, Math.Min(d2, d3)) < 1.2 || Math.Max(d1, Math.Max(d2, d3)) > 2.6) continue;
                        Why[2]++;
                        double cx = (pa[0] + tp[b][0] + tp[c][0]) / 3, cz = (pa[2] + tp[b][2] + tp[c][2]) / 3;
                        if (!trk.Far(cx, cz) || trk.Init && TerraMath.JsHypot(cx - trk.Cx, cz - trk.Cz) < 3.5) continue;
                        Why[3]++;
                        double sc = Math.Abs((d1 + d2 + d3) / 3 - 1.9) + .01 * TerraMath.Hash(cx * 2.1, cz * 1.3);
                        if (sc < bs) { bs = sc; best = new[] { a, b, c }; bx = cx; bz = cz; }
                    }
            }
            if (best == null) { Init = false; return; }   // «Нет деревьев для колобусов»
            Trees = best; Cx = bx; Cz = bz;
            M = new List<Monkey>();
            for (int q = 0; q < N; q++)
            {
                double a = q * 2.1; var p = trk.Spot(Trees[q], a, .12);
                M.Add(new Monkey { Q = q, Ti = q, A = a, R = .12, X = p[0], Y = p[1], Z = p[2], H = a + Math.PI, St = Doing.Sit, T = 2 + q * 1.5, U = 0, Gr = 0 });
            }
            Lt = 6; Init = true;
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()) < 14;   // klbOk

        // klbLeap() (G.klbLeap): false when there are no colobus or none is sitting
        public bool Leap()
        {
            if (!Init) return false;                // «Нет колобусов»
            var m = M.FirstOrDefault(o => o.St == Doing.Sit);
            if (m == null) return false;            // «Колобусы заняты»
            int ti = new[] { 0, 1, 2 }.Where(t => t != m.Ti).ToList()[(int)Math.Floor(Rand() * 2)];
            double a = Rand() * 6.283, r = .08 + Rand() * .1;
            m.From = new[] { m.X, m.Y, m.Z }; m.To = trk.Spot(Trees[ti], a, r); m.Ti = ti; m.A = a; m.R = r; m.St = Doing.Leap; m.U = 0; m.Gr = 0;
            m.H = Math.Atan2(m.To[2] - m.From[2], m.To[0] - m.From[0]);
            return true;
        }

        void Hide() { Shown = false; NBody = 0; }

        // updateKlb473(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || Trees.Any(c => land.Obj[c] != Flora.T_TREE || !orl.TreeOk(c))) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K;
            bool near = CamDist() < 22 && TerraMath.JsHypot(Cx - CamX(), Cz - CamZ()) < 9;
            if (!Hold)
            {
                Tt += d;
                if ((Lt -= d) <= 0) { Lt = 6 + Rand() * 4; Leap(); }
                foreach (var m in M)
                {
                    if (m.St == Doing.Sit)
                    {
                        m.T -= d;
                        var p = trk.Spot(Trees[m.Ti], m.A, m.R); m.X = p[0]; m.Y = p[1]; m.Z = p[2];
                        m.Gr = Math.Max(0, m.Gr - d);
                        var o = M.FirstOrDefault(w => w != m && w.St == Doing.Sit && w.Ti == m.Ti);
                        if (m.T <= 0)
                        {
                            m.T = 4 + Rand() * 4;
                            if (o != null && m.Gr == 0) { m.Gr = 3; Grooms++; m.A = o.A + .9; m.R = Math.Max(.06, o.R); }
                            else m.A += .8 + Rand();
                        }
                        double hh = m.A + Math.PI;
                        if (m.Gr > 0 && o != null) hh = Math.Atan2(o.Z - m.Z, o.X - m.X);
                        double dh = hh - m.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); m.H += dh * Math.Min(1, d * 3);
                    }
                    else
                    {
                        m.U = Math.Min(1, m.U + d);
                        double f = m.U; var A = m.From; var B = m.To;
                        m.X = A[0] + (B[0] - A[0]) * f; m.Z = A[2] + (B[2] - A[2]) * f; m.Y = A[1] + (B[1] - A[1]) * f + .5 * 4 * f * (1 - f);
                        if (f >= 1)
                        {
                            m.St = Doing.Sit; m.T = 2 + Rand() * 3; Leaps++;
                            if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        }
                    }
                    if (m.St == Doing.Sit) { var top = orl.TreeTop(Trees[m.Ti]); MinUp = Math.Min(MinUp, top[1] + .05 - m.Y); }
                    MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(m.X - Cx, m.Z - Cz));
                }
            }
            Shown = true;
            int n = 0;
            foreach (var m in M)
            {
                bool lp = m.St == Doing.Leap;
                double f = lp ? Math.Sin(Math.PI * m.U) : 0, pitch = -1.25 * f, bob = m.Gr > 0 ? .06 * Math.Sin(Tt * 9) : 0;
                var o = BodyAt[n];
                o[0] = m.X; o[1] = m.Y; o[2] = m.Z; o[3] = -m.H; o[4] = pitch + bob; o[5] = S; o[6] = S * (1 - .1 * f); o[7] = S * (1 + .5 * f);
                var tl = TailAt[n];
                tl[0] = lp ? 1 : 0; tl[1] = lp ? -1.27 : .08 * Math.Sin(Tt * 1.3 + m.Q);
                // step U1167: in the page the tail of a sitting one hangs down through the leaves, and nobody sees it; here it lies on them, behind the monkey
                if (!lp && land.Canopy != null) { double bx = -Math.Cos(m.H), bz = -Math.Sin(m.H); int c = Trees[m.Ti]; tl[0] = 1; tl[1] = -land.Canopy.Laid(c, orl.TrunkAt(c)[2], m.X + bx * .04 * S, m.Y + .03 * S, m.Z + bz * .04 * S, bx, bz, .236 * S) - bob + .05 * Math.Sin(Tt * 1.3 + m.Q); }
                n++;
            }
            NBody = n;
        }
    }
}
