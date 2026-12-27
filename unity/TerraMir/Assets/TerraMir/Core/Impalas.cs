// Impalas on the warm land's meadow (step U316), the prototype's updateImp439 (IMP, impFar, impOpen, impSlots, impSite, impPick,
// impStep, impOk, impScare): two grazing grounds, checked every 6 s while they graze: A the open flat cell of the warm land (as the
// meerkats' srkGood) with the most such points in its 5×5 (13 or more), B one with 10 or more 2.5–4.5 away with a clear walk
// (grfPath) both ways; both 3 from the zebras', elephants', giraffes', meerkats', rhino's, warthogs', dung pat's, lioness's and
// weavers' spots, 2.5 from the warm spring, 6 from the smoking hill and 5 from the lake; six open slots round each. A ram (horns)
// and five ewes graze head down 4–8 s and step .08 a second to a spot near their slot. Every 30–45 s (or Scare()) one snorts and they
// all run 1.1 a second to their slots at the other ground (by its middle when the straight way is not clear), leaping every .5–1 s:
// arcs .3–.55 high with the legs tucked, or stiff-legged bounces; dust puffs where they land. Shown while land 7 is open, the view
// under 30 and the herd within 14 of it; they fade in and out. The chronicle and a message on the first run seen near. Looks and
// sound only.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Impalas
    {
        public const string CHRON = "imp439";       // «На лугу Тёплой земли стадо импал уносится огромными прыжками»
        public const string SEEN_T = "Импалы скачут!";
        public const double SIZE = 1;               // IMP_S
        public const int NA = 6, ND = 30, PH3 = 100;   // the herd, impD's count, the warm lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.impHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Graze, Step, Run }
        // an impala: the ram or a ewe, its place, heading, target, lift, what it does and its time, the step phase, the head's
        // pitch, its way, the leap (progress, time to the next, length in time, height, a stiff-legged bounce), moving speed
        public sealed class Impala { public bool Ram; public double X, Z, H, Tx, Tz, Y, T, Wph, Hd, Lj, Lt, Ld = .55, Lh, Mv; public Doing St; public bool Pr; public List<double[]> Route = new List<double[]>(); }
        public sealed class Dust { public double X, Y, Z, Age; }

        // IMP
        public double K, Chk, T = 35, Tt, MaxH;
        public int Sites, At, Runs, Leaps, Pronks;
        public bool Init, Said, Running;            // Running: IMP.st is 'run'
        public double[][] G = { new double[] { 0, 0 }, new double[] { 0, 0 } };   // the two grounds
        public double[][][] SL = { new double[0][], new double[0][] };            // their slots
        public readonly Impala[] A = new Impala[NA];
        public List<Dust> D = new List<Dust>();
        // drawn while Shown: each impala at BodyAt [x, y, z, turn about y, 0, pitch about z, size] (Euler YXZ), its neck and head moved
        // (.22, .43, 0) and turned HeadZ about z (the ram's horns the same), its legs (four each, in the order of LEGS) moved
        // (lx, .36, lz) and turned LegZ about z; NDust puffs at DustAt [x, y, z, size] (squashed to .7 high)
        public bool Shown;
        public int NDust;
        public readonly double[][] BodyAt = new double[NA][], DustAt = new double[ND][];
        public readonly double[] HeadZ = new double[NA], LegZ = new double[NA * 4];
        public static readonly double[][] LEGS = { new[] { .17, .06, 1 }, new[] { .17, -.06, -1 }, new[] { -.17, .06, -1 }, new[] { -.17, -.06, 1 } };
        readonly LandShape land; readonly Lands lands; readonly Elephants ele; readonly Zebras zbr; readonly Giraffes grf; readonly Meerkats srk; readonly Rhino rhn; readonly Warthogs wtg; readonly Weavers wvr; readonly Scarab scb; readonly Lioness lns; readonly WarmSpring spring;

        public Impalas(LandShape land, Lands lands, Elephants ele, Zebras zbr, Giraffes grf, Meerkats srk, Rhino rhn, Warthogs wtg, Weavers wvr, Scarab scb, Lioness lns, WarmSpring spring, int seed = 439)
        {
            this.land = land; this.lands = lands; this.ele = ele; this.zbr = zbr; this.grf = grf; this.srk = srk; this.rhn = rhn; this.wtg = wtg; this.wvr = wvr; this.scb = scb; this.lns = lns; this.spring = spring;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int q = 0; q < NA; q++) { A[q] = new Impala { Ram = q == 0, H = q, St = Doing.Graze, T = 2 + q, Wph = q }; BodyAt[q] = new double[7]; }
            for (int k = 0; k < ND; k++) DustAt[k] = new double[4];
        }

        // impFar(x, z)
        public bool Far(double x, double z)
        {
            var P = new List<double[]>();
            if (zbr.Init) { P.Add(zbr.A); P.Add(zbr.B); }
            if (ele.Init) { P.Add(ele.Hp); P.Add(ele.Sp); }
            if (grf.Init) P.AddRange(grf.S);
            if (srk.Init) P.AddRange(srk.M);
            if (rhn.Init) { P.Add(rhn.Hm); P.Add(rhn.P); }
            if (wtg.Init) P.Add(wtg.N);
            if (scb.Init) P.Add(scb.C);
            if (lns.Init) { P.Add(new[] { lns.X, lns.Z }); P.Add(lns.C); }
            if (wvr.Init) P.Add(new[] { wvr.Tx, wvr.Tz });
            foreach (var p in P) if (TerraMath.JsHypot(x - p[0], z - p[1]) < 3) return false;
            double tx = spring.C != null ? spring.C[0] : 36.5, tz = spring.C != null ? spring.C[1] : 115.5;
            return TerraMath.JsHypot(x - tx, z - tz) > 2.5 && TerraMath.JsHypot(x - SmokingHill.X, z - SmokingHill.Z) > 6 && TerraMath.JsHypot(x - Elephants.LX, z - Elephants.LZ) > 5;
        }

        // impOpen(x, z): open points in the 5×5 round
        int Open(double x, double z)
        {
            int n = 0;
            for (int b = -2; b <= 2; b++) for (int a = -2; a <= 2; a++) if (srk.Good(x + a, z + b)) n++;
            return n;
        }

        // impSlots(C): six open spots round C, .3 apart, each with a clear walk from C; null if fewer
        public double[][] Slots(double[] c) => land.ArtRevision >= 455 ? Slots(c, .45, 1.15, .56) ?? Slots(c, .3, .75, .3) : Slots(c, .3, .75, .3);   // step U1003: in the valley as far apart as an impala is long, where there is room
        double[][] Slots(double[] c, double near, double wide, double apart)
        {
            var L = new List<double[]>();
            for (int q = 0; q < 40 && L.Count < 6; q++)
            {
                double a = q * 2.399 + TerraMath.Hash(c[0], c[1]) * 6, r = near + (wide - near) * ((q * 7) % 5) / 4, x = c[0] + Math.Cos(a) * r, z = c[1] + Math.Sin(a) * r;
                if (srk.Good(x, z) && grf.Path(c[0], c[1], x, z) && !L.Exists(p => TerraMath.JsHypot(p[0] - x, p[1] - z) < apart)) L.Add(new[] { x, z });
            }
            return L.Count == 6 ? L.ToArray() : null;
        }

        // impSite()
        public bool Site()
        {
            Sites++;
            var C = new List<double[]>();
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    if (land.Region[land.Idx(i, j)] != 7) continue;
                    double x = i + .5, z = j + .5;
                    if (!srk.Good(x, z) || !Far(x, z)) continue;
                    int n = Open(x, z);
                    if (n >= 10) C.Add(new[] { x, z, n + .01 * TerraMath.Hash(i * 1.1, j * 2.3) });
                }
            C = C.OrderByDescending(p => p[2]).ToList();   // a stable sort, as the prototype's
            foreach (var a in C)
            {
                if (a[2] < 13) break;
                var sa = Slots(a); if (sa == null) continue;
                foreach (var b in C)
                {
                    double dd = TerraMath.JsHypot(b[0] - a[0], b[1] - a[1]);
                    if (dd < 2.5 || dd > 4.5 || !grf.Path(a[0], a[1], b[0], b[1]) || !grf.Path(b[0], b[1], a[0], a[1])) continue;
                    var sb = Slots(b); if (sb == null) continue;
                    G = new[] { new[] { a[0], a[1] }, new[] { b[0], b[1] } }; SL = new[] { sa, sb }; At = 0; Running = false; T = 30 + Rand() * 15;
                    for (int q = 0; q < NA; q++)
                    {
                        var m = A[q]; m.X = sa[q][0]; m.Z = sa[q][1]; m.Tx = m.X; m.Tz = m.Z; m.St = Doing.Graze; m.T = 1 + q; m.Y = 0; m.H = TerraMath.Hash(q, a[0]) * 6.283;
                    }
                    Init = true;
                    return true;
                }
            }
            Init = false;
            return false;
        }

        // impPick(a, q): a spot within .3 of its slot with a clear walk
        void Pick(Impala m, int q)
        {
            var s = SL[At][q];
            for (int n = 0; n < 6; n++)
            {
                double g = Rand() * 6.283, r = Rand() * .3, x = s[0] + Math.Cos(g) * r, z = s[1] + Math.Sin(g) * r;
                if (srk.Good(x, z) && grf.Path(m.X, m.Z, x, z)) { m.Tx = x; m.Tz = z; return; }
            }
            m.Tx = m.X; m.Tz = m.Z;
        }

        // impStep(a, tx, tz, sp, d): true when there
        static bool Step(Impala m, double tx, double tz, double sp, double d)
        {
            double dx = tx - m.X, dz = tz - m.Z, L = TerraMath.JsHypot(dx, dz);
            if (L < .04) { m.Mv = 0; return true; }
            double dh = Math.Atan2(dz, dx) - m.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh));
            m.H += dh * Math.Min(1, d * 5);
            if (Math.Abs(dh) < .8) { double v = Math.Min(L, sp * d); m.X += dx / L * v; m.Z += dz / L * v; m.Wph += v * 12; m.Mv = sp; }
            else m.Mv = 0;
            return false;
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(A[0].X - CamX(), A[0].Z - CamZ()) < 14;   // impOk

        // step U1003: those that cannot run straight all ran to the middle of the ground first, six to one point; now each to its own side of it
        double[] Via(Impala m, double[] g, double[] s)
        {
            if (land.ArtRevision < 455) return g; for (double k = .6; k > .1; k -= .2) { var v = new[] { g[0] + (s[0] - g[0]) * k, g[1] + (s[1] - g[1]) * k }; if (srk.Good(v[0], v[1]) && grf.Path(m.X, m.Z, v[0], v[1]) && grf.Path(v[0], v[1], s[0], s[1])) return v; } return g;
        }

        // impScare(): they all run to the other ground; false when there is no herd or it runs already
        public bool Scare()
        {
            if (!Init || Running) return false;
            Running = true; Runs++; At = 1 - At; var g = G[At];
            for (int q = 0; q < NA; q++)
            {
                var m = A[q]; var s = SL[At][q];
                m.Route = grf.Path(m.X, m.Z, s[0], s[1]) ? new List<double[]> { s } : new List<double[]> { Via(m, g, s), s };
                m.St = Doing.Run; m.Lt = .2 + Rand() * .6; m.Lj = 0;
            }
            if (K > .5 && CamDist() < 24 && TerraMath.JsHypot(A[0].X - CamX(), A[0].Z - CamZ()) < 10)
            {
                Tone?.Invoke(320, .15, .025, "sawtooth", -150, 0);
                if (!Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
            }
            return true;
        }

        Berths room;                                // step U1003: they graze and run beside each other

        // updateImp439(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; D.Clear(); } Shown = false; NDust = 0; return; }
            if ((Chk -= d) <= 0)
            {
                Chk = 6;
                if (!Init || (!Running && (!srk.Good(G[0][0], G[0][1]) || !srk.Good(G[1][0], G[1][1])))) Site();
            }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = false; NDust = 0; return; }
            double kk = K, S = SIZE * kk;
            if (!Hold)
            {
                double dd = d; Tt += dd;
                if (!Running)
                {
                    if ((T -= d) <= 0) Scare();
                    else
                        for (int q = 0; q < NA; q++)
                        {
                            var m = A[q];
                            if (m.St == Doing.Graze) { m.Mv = 0; if ((m.T -= d) <= 0) { m.St = Doing.Step; Pick(m, q); } }
                            else if (m.St == Doing.Step && Step(m, m.Tx, m.Tz, .08, dd)) { m.St = Doing.Graze; m.T = 4 + Rand() * 4; }
                        }
                }
                else
                {
                    bool all = true;
                    foreach (var m in A)
                    {
                        if (m.St != Doing.Run) continue;
                        all = false; var to = m.Route[0];
                        if (m.Lj > 0)
                        {
                            m.Lj = Math.Min(1, m.Lj + dd / m.Ld); m.Y = Math.Sin(Math.PI * m.Lj) * m.Lh;
                            if (m.Lj >= 1)
                            {
                                m.Lj = 0; m.Y = 0; m.Lt = .5 + Rand() * .5;
                                for (int k = 0; k < 3 && D.Count < 30; k++)
                                {
                                    double x = m.X + (Rand() - .5) * .2, y = land.Underfoot(m.X, m.Z) + .03, z = m.Z + (Rand() - .5) * .2;
                                    D.Add(new Dust { X = x, Y = y, Z = z });
                                }
                            }
                        }
                        else if ((m.Lt -= dd) <= 0 && TerraMath.JsHypot(to[0] - m.X, to[1] - m.Z) > .6)
                        {
                            m.Lj = .001; m.Pr = Rand() < .3; m.Lh = (m.Pr ? .3 + .1 * Rand() : .35 + .2 * Rand()) * kk; m.Ld = m.Pr ? .5 : .65;
                            Leaps++; if (m.Pr) Pronks++; MaxH = Math.Max(MaxH, m.Lh);
                        }
                        if (Step(m, to[0], to[1], m.Lj > 0 ? (m.Pr ? .5 : 2.2) : 1.1, dd))
                        {
                            m.Route.RemoveAt(0);
                            if (m.Route.Count == 0 && m.Lj == 0) { m.St = Doing.Graze; m.T = 1 + Rand() * 3; m.Y = 0; }
                            else if (m.Route.Count == 0) m.Route = new List<double[]> { new[] { m.X, m.Z } };
                        }
                    }
                    if (all) { Running = false; T = 30 + Rand() * 15; }
                }
                while (D.Count > 30) D.RemoveAt(0);
                foreach (var p in D) { p.Age += dd; p.Y += .1 * dd; }
                D.RemoveAll(p => !(p.Age < 1));
            }
            Shown = true;
            int nl = 0; room ??= new Berths(land, NA, .55, .18) { Seen = true };
            for (int q = 0; q < NA; q++)
            {
                var m = A[q];
                double hd = m.St == Doing.Graze ? -1.9 + .1 * Math.Sin(Tt * 3 + q) : m.St == Doing.Run ? .15 : -1.5;
                m.Hd += (hd - m.Hd) * Math.Min(1, d * 4);
                bool air = m.Lj > 0; double tuck = air && !m.Pr ? Math.Sin(Math.PI * m.Lj) : 0, pitch = air && !m.Pr ? .25 * Math.Cos(Math.PI * m.Lj) : 0;
                var u = BodyAt[q]; double gx = m.X, gz = m.Z; room.At(q, ref gx, ref gz, Math.PI / 2 - m.H, true, m.Mv > 0 || air);
                u[0] = gx; u[1] = land.Underfoot(gx, gz) + m.Y + (m.Mv > 0 && !air ? .01 * S * Math.Abs(Math.Sin(m.Wph)) : 0); u[2] = gz; u[3] = -m.H; u[4] = 0; u[5] = pitch; u[6] = S;
                HeadZ[q] = m.Hd;
                double sw = m.Mv > 0 && !air ? Math.Sin(m.Wph) * .55 : 0;
                foreach (var L in LEGS) LegZ[nl++] = L[2] * sw + (L[0] > 0 ? 1.2 : -1.1) * tuck;
            }
            room.Part(d); int n = 0;
            foreach (var p in D) { double f = p.Age, sc = kk * (.6 + 1.8 * f) * (1 - .6 * f); var o = DustAt[n++]; o[0] = p.X; o[1] = p.Y; o[2] = p.Z; o[3] = sc; }
            NDust = n;
        }
    }
}
