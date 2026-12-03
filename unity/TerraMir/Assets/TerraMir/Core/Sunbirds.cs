// Sunbirds at a lion's-ear shrub on the warm land (step U332), the prototype's updateNkt455 (NKT, NKT_ST, nktGood, nktTree,
// nktSite, nktOk, nktAt, nktFly, nktPick, nktChase): every 8 s, until found or when the shrub's ground went bad, the place is looked
// for: open flat ground of the warm land (as the agamas' and the meerkats'), far from the other warm-land scenes (the agamas'
// list) and 3 from the agamas' rocks, with 6 or more of its 8 neighbours open, 2 or more trees within 2.5 and a tree 1.5–4 away
// (the far perch, the one nearest 2.5); the score likes open neighbours and up to 3 trees near, not more than 4: the forest's edge.
// The shrub: five stems .5–.8 high with two or three orange whorls each (12 whorls), turned per place. Two males (green head and
// back, a purple breast band, a yellow belly, long tail streamers) and a female (olive) hover or perch by a whorl, probe 1–2.5 s
// (the bill in, bobbing), then fly a .12-high arc to another whorl no other bird is at. Every 12–20 s (or Chase()) while both
// males are at the shrub, male 0 chases male 1 two loops round the shrub (.55 out, .55 up), then male 1 flies to the far tree's
// top and stays 10–14 s before coming back. Shown while land 7 is open, the view under 30 and the shrub within 14 of it; it fades
// in and out. The chronicle and a message on the first chase seen near. Looks and sound.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Sunbirds
    {
        public const string CHRON = "nkt455";       // «У цветущего куста на Тёплой земле нектарницы пили нектар, и один самец прогнал другого»
        public const string SEEN_T = "Нектарницы гоняются у куста";
        public const double SIZE = 2;               // NKT_S
        public const int PH3 = 100;                 // the warm lands' first row
        public static readonly int[] WING = { 0x237a46, 0x76764e };   // the wings' colours: male, female
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.nktHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { None = -1, Probe, Fly, Back, Away, Chase, Flee }
        public sealed class Bird { public bool Male, Hov; public double X, Y, Z, H, T, U, Dur = 1, Bob; public int F; public double[] From, To; public Doing St, Next = Doing.None; }
        public sealed class Fight { public double T, A; }

        // NKT_ST.F: the whorls on the unturned shrub [x, y, z]
        public static readonly double[][] WHORLS = Whorls();
        static double[][] Whorls()
        {
            var F = new List<double[]>();
            for (int q = 0; q < 5; q++)
            {
                double a = q * 1.2566 + .3, r = q != 0 ? .1 + .05 * (q % 2) : 0, h = .5 + .3 * ((q * .37) % 1), x = Math.Cos(a) * r, z = Math.Sin(a) * r, lean = q != 0 ? .18 : 0;
                double tx = x + Math.Cos(a) * lean * h, tz = z + Math.Sin(a) * lean * h;
                int nw = 2 + q % 2;
                for (int w = 0; w < nw; w++) { double f = .55 + .45 * w / (nw - 1 != 0 ? nw - 1 : 1) * .9; F.Add(new[] { x + (tx - x) * f, h * f, z + (tz - z) * f }); }
            }
            return F.ToArray();
        }

        // NKT
        public double K, Chk, X, Z, Y, Ry, Ct = 15, MaxOff, MinUp = 9, Tt;
        public int Sites, Tree = -1, Probes, Flights, Chases, Aways;
        public bool Init, Said;
        public Fight Ch;                            // NKT.chase or null
        public readonly List<double[]> Fw = new List<double[]>();   // the whorls in the world
        public readonly List<Bird> Birds = new List<Bird>();         // two males, then the female
        // NKT.why from the last look: land 7 cells, open, far, away from the agamas, open round, with trees
        public readonly int[] Why = new int[6];
        // drawn while Shown: the shrub at ShrubAt [x, y, z, turn about y, size]; each bird q at BirdAt[q] [x, y, z, turn about y, about
        // z, size] (the males' mesh for 0 and 1, the female's for 2); its wings moved (.004, .01, ±.012) on, turned WingAt[q] [right
        // about x, about y, left about x, about y], tinted WING
        public bool Shown;
        public readonly double[] ShrubAt = new double[5];
        public readonly double[][] BirdAt = new double[3][], WingAt = new double[3][];
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Meerkats srk; readonly Agamas agm;

        public Sunbirds(LandShape land, Lands lands, Folk folk, Meerkats srk, Agamas agm, int seed = 455)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.srk = srk; this.agm = agm;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int q = 0; q < 3; q++) { BirdAt[q] = new double[6]; WingAt[q] = new double[4]; }
        }

        // nktGood(x, z)
        public bool Good(double x, double z) => agm.Good(x, z) && srk.Good(x, z);

        double Grown(int c) => folk.GrowS != null && folk.GrowS[c] != 0 ? folk.GrowS[c] : 1;   // growS[c] || 1

        // treeTop(c): the top of the crown, swayed by the wind
        double[] TreeTop(int c)
        {
            int i = c % land.W, j = c / land.W;
            double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1), r3 = TerraMath.Hash(i + 13, j + 29);
            double x = i + .5 + (r1 - .5) * .36, z = j + .5 + (r2 - .5) * .36, sc = (.85 + r3 * .4) * Grown(c);
            return new[] { x + TerraMath.Wdx(x, z), land.CurY[c] + 1.31 * sc, z + TerraMath.Wdz(x, z) };
        }

        // nktTree(x, z, R): the trees within R [cell, distance]
        public List<double[]> Trees(double x, double z, double R)
        {
            var o = new List<double[]>(); int n = (int)Math.Ceiling(R);
            for (int b = -n; b <= n; b++)
                for (int a = -n; a <= n; a++)
                {
                    int i = (int)Math.Floor(x) + a, j = (int)Math.Floor(z) + b;
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (land.Obj[c] != Flora.T_TREE || lands.Hidden(c)) continue;
                    double d = TerraMath.JsHypot(i + .5 - x, j + .5 - z);
                    if (d <= R) o.Add(new double[] { c, d });
                }
            return o;
        }

        // nktSite()
        public bool Site()
        {
            Sites++; Array.Clear(Why, 0, Why.Length);
            double[] best = null; double bs = -1e9;
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    if (land.Region[land.Idx(i, j)] != 7) continue;
                    Why[0]++;
                    double x = i + .5, z = j + .5;
                    if (!Good(x, z)) continue;
                    Why[1]++;
                    if (agm.Far(x, z) != 0) continue;
                    Why[2]++;
                    if (agm.Init && TerraMath.JsHypot(x - agm.X, z - agm.Z) < 3) continue;
                    Why[3]++;
                    int op = 0;
                    for (int bb = -1; bb <= 1; bb++) for (int aa = -1; aa <= 1; aa++) if ((aa != 0 || bb != 0) && agm.Good(x + aa, z + bb)) op++;
                    if (op < 6) continue;
                    Why[4]++;
                    int nt = Trees(x, z, 2.5).Count;
                    if (nt < 2) continue;
                    var far = Trees(x, z, 4).Where(e => e[1] >= 1.5).ToList();
                    if (far.Count == 0) continue;
                    Why[5]++;
                    double sc = op + .7 * Math.Min(nt, 3) - .3 * Math.Max(0, nt - 4) + .01 * TerraMath.Hash(i * 1.9, j * 2.1);
                    if (sc > bs) { bs = sc; best = new[] { x, z, far.OrderBy(e => Math.Abs(e[1] - 2.5)).First()[0] }; }   // a stable sort, as the prototype's
                }
            if (best == null) { Init = false; return false; }
            X = best[0]; Z = best[1]; Y = land.StandY(best[0], best[1]); Ry = TerraMath.Hash(best[0] * 2.2, best[1] * 1.3) * 6.283; Tree = (int)best[2];
            double cr = Math.Cos(Ry), sr = Math.Sin(Ry);
            Fw.Clear(); foreach (var w in WHORLS) Fw.Add(new[] { X + w[0] * cr + w[2] * sr, Y + w[1], Z - w[0] * sr + w[2] * cr });
            Birds.Clear();
            for (int q = 0; q < 3; q++)
            {
                int fi = q * 4 % Fw.Count; var f = Fw[fi];
                Birds.Add(new Bird { Male = q < 2, X = f[0] + .08, Y = f[1], Z = f[2], H = Math.PI, St = Doing.Probe, T = 1 + q, F = fi, U = 0, Dur = 1, Hov = q == 1, Bob = 0 });
            }
            Ch = null; Ct = 12 + Rand() * 8; Init = true; return true;
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // nktOk

        // nktAt(f): the point by whorl f a bird probes from
        double[] At(int f)
        {
            var F = Fw[f]; double a = Math.Atan2(F[2] - Z, F[0] - X) + (TerraMath.Hash(f * 3.3, 1.7) - .5) * .8;
            return new[] { F[0] + Math.Cos(a) * .075, F[1] + .005, F[2] + Math.Sin(a) * .075 };
        }

        // nktFly(B, to, st, sp)
        void Fly(Bird b, double[] to, Doing st, double sp = 1.1)
        {
            b.From = new[] { b.X, b.Y, b.Z }; b.To = to; b.U = 0; b.Dur = Math.Max(.25, TerraMath.JsHypot(to[0] - b.X, to[1] - b.Y, to[2] - b.Z) / sp); b.St = Doing.Fly; b.Next = st; Flights++;
        }

        // nktPick(B)
        void Pick(Bird b)
        {
            var busy = new HashSet<int>(Birds.Where(o => o != b && o.St != Doing.Away).Select(o => o.F));
            var fr = new List<int>(); for (int k = 0; k < Fw.Count; k++) if (!busy.Contains(k) && k != b.F) fr.Add(k);
            int f = fr.Count > 0 ? fr[(int)Math.Floor(Rand() * fr.Count)] : b.F;
            b.F = f; Fly(b, At(f), Doing.Probe);
        }

        // nktChase(): male 0 chases male 1; false when there are no birds, they are chasing already or male 1 is away
        public bool Chase()
        {
            if (!Init || Ch != null) return false;
            Bird a = Birds[0], c = Birds[1];
            if (c.St == Doing.Away || c.St == Doing.Back) return false;
            Ch = new Fight { T = 0, A = Math.Atan2(c.Z - Z, c.X - X) }; c.St = Doing.Flee; a.St = Doing.Chase; Chases++;
            return true;
        }

        // the chase's mv(B, x, y, z, sp)
        static void Move(Bird b, double x, double y, double z, double sp, double d)
        {
            double dx = x - b.X, dy = y - b.Y, dz = z - b.Z, L = TerraMath.JsHypot(dx, dy, dz), v = Math.Min(L, sp * d);
            if (L > 1e-4) { b.X += dx / L * v; b.Y += dy / L * v; b.Z += dz / L * v; if (TerraMath.JsHypot(dx, dz) > 1e-3) b.H = Math.Atan2(dz, dx); }
        }

        void Blank() { Shown = false; }

        // updateNkt455(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Blank(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || !Good(X, Z)) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Blank(); return; }
            double kk = K, S = SIZE * kk;
            bool near = CamDist() < 22 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 9;
            Bird A = Birds[0], C = Birds[1];
            if (!Hold)
            {
                Tt += d;
                foreach (var b in Birds)
                {
                    if (b.St == Doing.Probe)
                    {
                        b.T -= d; b.Bob = Math.Sin(Tt * 7 + b.X * 9);
                        var fw = Fw[b.F]; double dh = Math.Atan2(fw[2] - b.Z, fw[0] - b.X) - b.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); b.H += dh * Math.Min(1, d * 8);
                        if (b.T <= 0)
                        {
                            Probes++;
                            if (near && Rand() < .4) { double hz = 4200 + Rand() * 900; Tone?.Invoke(hz, .04, .006, "sine", 600, 0); }   // drawn with or without sound
                            b.Hov = Rand() < .5; Pick(b); b.T = 1 + Rand() * 1.5;
                        }
                    }
                    else if (b.St == Doing.Fly || b.St == Doing.Back || (b.St == Doing.Away && b.To != null))
                    {
                        b.U = Math.Min(1, b.U + d / b.Dur);
                        double e = b.U * b.U * (3 - 2 * b.U); var f = b.From; var g = b.To;
                        double nx = f[0] + (g[0] - f[0]) * e, nz = f[2] + (g[2] - f[2]) * e, ny = f[1] + (g[1] - f[1]) * e + .12 * Math.Sin(Math.PI * b.U);
                        if (TerraMath.JsHypot(nx - b.X, nz - b.Z) > 1e-4) b.H = Math.Atan2(nz - b.Z, nx - b.X);
                        b.X = nx; b.Y = ny; b.Z = nz;
                        if (b.U >= 1)
                        {
                            b.To = null;
                            if (b.St == Doing.Away) b.T = 10 + Rand() * 4;
                            else { b.St = b.Next; b.T = b.T > 0 ? b.T : 1 + Rand() * 1.5; }
                        }
                    }
                    if (b.St == Doing.Away && b.To == null)
                    {
                        b.T -= d;
                        if (b.T <= 0)
                        {
                            b.F = Fw.Count - 1;
                            if (Birds.Any(o => o != b && o.F == b.F)) b.F = 0;
                            Fly(b, At(b.F), Doing.Probe, 1.3); b.St = Doing.Back; b.Next = Doing.Probe; Aways++;
                        }
                    }
                }
                if (Ch != null)
                {
                    var ch = Ch; ch.T += d;
                    double ang = ch.A + ch.T * 2.2, cx = X + Math.Cos(ang) * .55, cz = Z + Math.Sin(ang) * .55, cy = Y + .55 + .1 * Math.Sin(ch.T * 3);
                    Move(C, cx, cy, cz, 2.2, d);
                    double bx = X + Math.Cos(ang - .45) * .55, bz = Z + Math.Sin(ang - .45) * .55;
                    Move(A, bx, cy - .04, bz, 2.2, d);
                    if (ch.T == d && near) for (int q = 0; q < 4; q++) Tone?.Invoke(4600 - q * 300, .05, .008, "square", -800, q * .09);
                    if (ch.T >= 5.7)
                    {
                        Ch = null; var top = TreeTop(Tree);
                        C.St = Doing.Away; Fly(C, new[] { top[0] + .2, top[1] + .05, top[2] }, Doing.Away, 1.6); C.St = Doing.Away; A.St = Doing.Probe; A.T = .01;
                        if (!Said && near && kk > .5)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                        }
                    }
                }
                else if (Birds[1].St != Doing.Away && Birds[1].St != Doing.Back && (Ct -= d) <= 0) { Ct = 12 + Rand() * 8; Chase(); }
                foreach (var b in Birds)
                {
                    if (b.St != Doing.Away && b.St != Doing.Back) MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(b.X - X, b.Z - Z));
                    MinUp = Math.Min(MinUp, b.Y - land.StandY(b.X, b.Z));
                }
            }
            Shown = true;
            ShrubAt[0] = X; ShrubAt[1] = Y - .01; ShrubAt[2] = Z; ShrubAt[3] = Ry; ShrubAt[4] = kk;
            for (int q = 0; q < 3; q++)
            {
                var b = Birds[q];
                bool flying = b.St != Doing.Probe || b.Hov; double pitch = b.St == Doing.Probe ? -.35 + .06 * b.Bob : 0;
                var o = BirdAt[q]; o[0] = b.X; o[1] = b.Y + (flying ? 0 : .004); o[2] = b.Z; o[3] = -b.H; o[4] = pitch; o[5] = S;
                double fl = flying ? .9 * Math.Sin(Tt * (b.St == Doing.Probe ? 60 : 38) + q) : -.15;
                var w = WingAt[q]; w[0] = flying ? -fl : .25; w[1] = flying ? 0 : -.9; w[2] = flying ? fl : -.25; w[3] = flying ? 0 : .9;
            }
        }
    }
}
