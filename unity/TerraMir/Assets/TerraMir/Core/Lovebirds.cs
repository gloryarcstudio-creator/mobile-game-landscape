// Lovebirds on a warm-land crown (step U366), the prototype's updateLvb489 (LVB, lvbTreeOk, lvbSite, lvbSpot, lvbOk, lvbFlush):
// every 8 s, until found or when its tree went, a grown warm-land tree is looked for (as the colobus's, not the colobus's or the
// vultures' trees) whose top is away from the other scenes (as the turacos') and 3.5 from the turacos', the colobus's and the
// vultures' middles; the lowest hash first. Eight lovebirds (green, a blue rump, a peach face, a pale bill) sit in four pairs on the
// crown top (the turacos' crown spot .2 out, raised .12 to sit on the leaves, mates .5 apart, turned to each other); every 3–6 s
// one bird of a pair leans over and preens its mate (1.2 s). Every 10–16 s (or on Flush()) the flock bursts off one after another
// (.08 s apart), whirls round the tree (1–1.3 out, .5–.9 above the top, 2.2 rad a second, wings flapping) for 3.5–5 s and lands
// back on its spots (.7 s). Shown while land 7 is open, the view under 30 and the tree within 14 of it; it fades in and out. The
// chronicle and a message on the first flush seen near. Looks and sound.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Lovebirds
    {
        public const string CHRON = "lvb489";       // «В кроне дерева на тёплой земле парочками сидели неразлучники — зелёные попугайчики с персиковыми щёчками; они чистили друг другу пёрышки, а потом всей стайкой сорвались и закружили вокруг дерева»
        public const string SEEN_T = "Неразлучники кружат вокруг дерева";
        public const double SIZE = 2.2;             // LVB_S
        public const int N = 8, PH3 = 100;          // LVB_N; the warm lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.lvbHold)
        public Func<string, bool> ChronOnce;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, slide, delay)
        public event Action<string, float> Toast;

        public enum Doing { Perch, Wait, Up, Circle, Down }
        public sealed class Bird
        {
            public int Q, P, M; public Doing St;
            public double A, H, X, Y, Z, Lean, Pt, Pu = -1, U, Fa, R, Hy, Dl, Fl;
            public double[] Fr;
        }

        // LVB
        public double K, Chk, T = 10, U, MaxUp, MaxOff, Tt;
        public int Sites, C = -1, Flushes, Lands, Preens;
        public bool Init, Said, Flying;             // Flying: LVB.st is 'fly'
        public double[] Top = { 0, 0, 0 };
        public List<Bird> B = new List<Bird>();
        public readonly int[] Why = new int[3];     // LVB.why: trees, ok, far
        // drawn while Shown: NBody birds at BodyAt [x, y, z, turn about y, about z, about x, size] (Euler YZX); NWing wings at WingAt
        // (the same layout)
        public bool Shown;
        public int NBody, NWing;
        public readonly double[][] BodyAt = new double[N][], WingAt = new double[N * 2][];
        readonly LandShape land; readonly Lands lands; readonly FishEagle orl; readonly Turacos trk; readonly Colobus klb; readonly Vultures gyp;

        public Lovebirds(LandShape land, Lands lands, FishEagle orl, Turacos trk, Colobus klb, Vultures gyp, int seed = 489)
        {
            this.land = land; this.lands = lands; this.orl = orl; this.trk = trk; this.klb = klb; this.gyp = gyp;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) BodyAt[k] = new double[7];
            for (int k = 0; k < N * 2; k++) WingAt[k] = new double[7];
        }

        // lvbTreeOk(c)
        public bool TreeOk(int c) => klb.TreeOk(c) && !(klb.Init && klb.Trees.Contains(c)) && !(gyp.Init && gyp.Trees.Contains(c));

        // lvbSite()
        public bool Site()
        {
            Sites++;
            int best = -1; double bs = 1e9;
            Array.Clear(Why, 0, Why.Length);
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 7 || land.Obj[c] != Flora.T_TREE) continue;
                    Why[0]++;
                    if (!TreeOk(c)) continue;
                    Why[1]++;
                    var p = orl.TreeTop(c);
                    if (!trk.Far(p[0], p[2]) || trk.Init && TerraMath.JsHypot(p[0] - trk.Cx, p[2] - trk.Cz) < 3.5 || klb.Init && TerraMath.JsHypot(p[0] - klb.Cx, p[2] - klb.Cz) < 3.5
                        || gyp.Init && TerraMath.JsHypot(p[0] - gyp.Mx, p[2] - gyp.Mz) < 3.5) continue;
                    Why[2]++;
                    double sc = TerraMath.Hash(i * 1.3, j * 2.9);
                    if (sc < bs) { bs = sc; best = c; }
                }
            if (best < 0) { Init = false; return false; }   // «Нет дерева для неразлучников»
            C = best; Top = orl.TreeTop(best); double a0 = TerraMath.Hash(Top[0], Top[2]) * 6.283;
            B = new List<Bird>();
            for (int q = 0; q < N; q++)
            {
                int p = q >> 1, m = q & 1; double a = a0 + p * 1.571 + (m == 1 ? .25 : -.25);
                B.Add(new Bird { Q = q, P = p, M = m, A = a, H = a + (m == 1 ? -.6 : .6), St = Doing.Perch, Pt = 2 + Rand() * 4, R = 1 + .15 * (q % 3), Hy = .5 + .1 * (q % 5) });
            }
            foreach (var b in B) { var sp = Spot(b); b.X = sp[0]; b.Y = sp[1]; b.Z = sp[2]; }
            Flying = false; T = 10; Init = true;
            return true;
        }

        // lvbSpot(b)
        public double[] Spot(Bird b) { var p = trk.Spot(C, b.A, .2); p[1] += .12; return p; }

        public bool Ok() => Init && lands.LandOpen(7) && CamDist() < 30 && TerraMath.JsHypot(Top[0] - CamX(), Top[2] - CamZ()) < 14;   // lvbOk

        // lvbFlush() (G.lvbFlush): false with no lovebirds («Нет неразлучников») or with the flock already up («Стайка уже в воздухе»)
        public bool Flush()
        {
            if (!Init || Flying) return false;
            Flying = true; U = 0; Flushes++; double fu = 3.5 + Rand() * 1.5;
            foreach (var b in B) { b.St = Doing.Wait; b.Dl = b.Q * .08; b.Fl = fu; b.U = 0; b.Lean = 0; b.Pu = -1; }
            return true;
        }

        void Hide() { Shown = false; NBody = NWing = 0; }

        // updateLvb489(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || land.Obj[C] != Flora.T_TREE) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double S = SIZE * K; var T0 = Top;
            bool near = CamDist() < 24 && TerraMath.JsHypot(Top[0] - CamX(), Top[2] - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d; double tt = Tt;
                if (!Flying) { if ((T -= d) <= 0) { T = 10 + Rand() * 6; Flush(); } }
                else { U += d; if (B.All(b => b.St == Doing.Perch)) Flying = false; }
                foreach (var b in B)
                {
                    var sp = Spot(b);
                    if (b.St == Doing.Perch)
                    {
                        b.X = sp[0]; b.Y = sp[1]; b.Z = sp[2];
                        if (b.M == 0)
                        {
                            if (b.Pu >= 0) { b.Pu += d; if (b.Pu >= 1.2) b.Pu = -1; }
                            else if ((b.Pt -= d) <= 0) { b.Pt = 3 + Rand() * 3; b.Pu = 0; Preens++; }
                        }
                        var P = b.M == 0 ? b : B[b.Q - 1];
                        b.Lean = P.Pu >= 0 && (b.M == 0) == (P.Q % 4 == 0) ? Math.Sin(Math.Min(1, P.Pu / 1.2) * 3.14) : 0;
                    }
                    else if (b.St == Doing.Wait)
                    {
                        b.X = sp[0]; b.Y = sp[1]; b.Z = sp[2];
                        if ((b.Dl -= d) <= 0) { b.St = Doing.Up; b.U = 0; b.Fr = new[] { b.X, b.Y, b.Z }; b.Fa = Math.Atan2(b.Z - T0[2], b.X - T0[0]); }
                    }
                    else if (b.St == Doing.Up || b.St == Doing.Circle)
                    {
                        b.U += d; b.Fa += 2.2 * d;
                        double cx = T0[0] + Math.Cos(b.Fa) * b.R, cz = T0[2] + Math.Sin(b.Fa) * b.R, cy = T0[1] + b.Hy + .12 * Math.Sin(tt * 2 + b.Q);
                        if (b.St == Doing.Up)
                        {
                            double g = Math.Min(1, b.U / .5), e = g * g * (3 - 2 * g);
                            b.X = b.Fr[0] + (cx - b.Fr[0]) * e; b.Y = b.Fr[1] + (cy - b.Fr[1]) * e; b.Z = b.Fr[2] + (cz - b.Fr[2]) * e;
                            if (g >= 1) { b.St = Doing.Circle; b.U = 0; }
                        }
                        else
                        {
                            b.X = cx; b.Y = cy; b.Z = cz;
                            if (b.U >= b.Fl) { b.St = Doing.Down; b.U = 0; b.Fr = new[] { b.X, b.Y, b.Z }; }
                        }
                        b.H = b.Fa + 1.571; MaxUp = Math.Max(MaxUp, b.Y - T0[1]); MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(b.X - T0[0], b.Z - T0[2]));
                    }
                    else
                    {
                        b.U += d; double g = Math.Min(1, b.U / .7), e = g * g * (3 - 2 * g);
                        b.X = b.Fr[0] + (sp[0] - b.Fr[0]) * e; b.Y = b.Fr[1] + (sp[1] - b.Fr[1]) * e + .15 * Math.Sin(g * 3.14); b.Z = b.Fr[2] + (sp[2] - b.Fr[2]) * e;
                        b.H = Math.Atan2(sp[2] - b.Fr[2], sp[0] - b.Fr[0]);
                        if (g >= 1) { b.St = Doing.Perch; b.H = b.A + (b.M == 1 ? -.6 : .6); Lands++; if (near && b.Q == 0) Tone?.Invoke(2400, .04, .004, "sine", 300, 0); }
                    }
                }
                if (Flying && !Said && near && K > .5 && U > .6) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
            }
            Shown = true;
            int n = 0, nw = 0; double t2 = Tt;
            foreach (var b in B)
            {
                bool fly = b.St == Doing.Up || b.St == Doing.Circle || b.St == Doing.Down;
                var mate = B[b.Q ^ 1]; double tw = b.Lean > 0 ? Math.Atan2(mate.Z - b.Z, mate.X - b.X) : b.H, hh = b.H;
                if (b.Lean > 0) { double dh = tw - b.H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); hh = b.H + dh * .6 * b.Lean; }
                var o = BodyAt[n++]; o[0] = b.X; o[1] = b.Y; o[2] = b.Z; o[3] = -hh; o[4] = fly ? .15 : -.35 * b.Lean; o[5] = fly ? .2 * Math.Sin(t2 * 3 + b.Q) : 0; o[6] = S;
                if (fly)
                {
                    double fa = .9 * Math.Sin(t2 * 18 + b.Q * .7);
                    for (int sd = 0; sd < 2; sd++) { var w = WingAt[nw++]; w[0] = b.X; w[1] = b.Y + .045 * S; w[2] = b.Z; w[3] = -hh; w[4] = 0; w[5] = sd == 1 ? Math.PI - fa : fa; w[6] = S; }
                }
            }
            NBody = n; NWing = nw;
        }
    }
}
