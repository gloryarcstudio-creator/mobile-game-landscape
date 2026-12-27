// A galago in the warm land's forest (step U342), the prototype's updateGlg465 (GLG, glgTreeOk, glgSpot, glgSite, glgOk): every 8 s,
// until found or (while it sleeps) when one of its trees went, the place is looked for: two grown warm-land trees (as the fish
// eagle's, not its own tree) at a forest edge open toward +z (no tree 1–2 cells that way), their trunks 1.3–2.6 apart (side by
// side first), the middle away from the other scenes (as the porcupine's) and 2 from the leopard's acacia and the pangolin's mound;
// a gap nearest 2 first. A hollow on tree A facing tree B. By day (evening under .3) it sleeps (only the hollow shows). At dusk it
// comes out (1 s), clings to a trunk head up (its eyes shine orange as the evening grows), looks about 2–4 s and leaps (.7 s, an
// arc .35 high) to the other trunk; three moths flutter between the trees, the first within .35 of a leap is caught 45 times in a
// hundred (back 8 s later). When the evening drops under .25 it goes back to tree A and into the hollow. Shown while land 7 is
// open, the view under 30 and the place within 14 of it; it fades in and out. The chronicle and a message on the first leap seen
// near. Looks and sound.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Galago
    {
        public const string CHRON = "glg465";       // «В сумерках в лесу Тёплой земли галаго прыгал с дерева на дерево, и его большие глаза светились»
        public const string SEEN_T = "Галаго прыгает в сумерках";
        public const double SIZE = 1.9;             // GLG_S
        public const int PH3 = 100, NM = 3;         // the warm lands' first row; moths
        public const int EYE_DIM = 0x3a2a10, EYE_GLOW = 0xffa020;   // glgC1, glgC2
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double> Eve = () => 0;          // eve
        public bool Hold;                           // frozen (G.glgHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Sleep, Emerge, Cling, Leap, Enter }
        public sealed class Spot { public double X, Z, Y, A, Y0, Sc; }
        public sealed class Moth { public double Ph, R, W, Off, X, Y, Z; }

        // GLG
        public double K, Chk, T, U, X, Y, Z, H, Pitch, Vis, Look, MaxH, Tt, Mx, Mz;
        public int Sites, A = -1, B = -1, At, Leaps, Catches, Looks, Outs, Ins;
        public bool Init, Said, Cl;
        public Doing St;
        public Spot From, To;
        public List<Moth> M = new List<Moth>();
        public readonly int[] Why = new int[5];     // GLG.why: trees, good, at an edge, pairs, far
        // drawn while Shown: the hollow at HollowAt [x, y, z, turn about y, size]; while BodyShown the body and its eyes at BodyAt [x,
        // y, z, turn about x, about y, about z, size] (Euler YZX), the eyes in EyeCol (linear, unlit); NMoth moths at MothAt [x, y, z,
        // turn about x, about y, size, 1 when YZX]: the prototype's moths share glgEu with the body, and three.js keeps an Euler's
        // order when it is set again without one, so once the body has been drawn (YZX) the moths turn RY·RX, before that RX·RY
        public bool Shown, BodyShown, EuYzx;
        public int NMoth;
        public readonly double[] HollowAt = new double[5], BodyAt = new double[7], EyeCol = new double[3];
        public readonly double[][] MothAt = new double[NM][];
        static readonly int[][] OPEN = { new[] { 0, 1 }, new[] { 0, 2 }, new[] { 1, 1 }, new[] { -1, 1 } };
        readonly LandShape land; readonly Lands lands; readonly FishEagle orl; readonly Porcupine dkb; readonly Leopard leo; readonly Pangolin pgl;

        public Galago(LandShape land, Lands lands, FishEagle orl, Porcupine dkb, Leopard leo, Pangolin pgl, int seed = 465)
        {
            this.land = land; this.lands = lands; this.orl = orl; this.dkb = dkb; this.leo = leo; this.pgl = pgl;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NM; k++) MothAt[k] = new double[7];
        }

        // glgTreeOk(c): a fish eagle's kind of tree, not its own
        public bool TreeOk(int c) => orl.TreeOk(c) && !(orl.Init && orl.C == c);

        // glgSpot(c, o): where it clings on tree c, facing tree o
        public Spot SpotOn(int c, int o)
        {
            var t = orl.TrunkAt(c); var u = orl.TrunkAt(o);
            double a = Math.Atan2(u[1] - t[1], u[0] - t[0]), y0 = land.Below(t[0], t[1]);
            double x = t[0] + Math.Cos(a) * .13 * t[2], z = t[1] + Math.Sin(a) * .13 * t[2]; land.Boles?.Cling(c, t[2], .34 * t[2], .12 * t[2], t[0], t[1], ref x, ref z);
            return new Spot { X = x, Z = z, Y = y0 + .34 * t[2], A = a, Y0 = y0, Sc = t[2] };
        }

        // no tree 1–2 cells toward +z (the view's side)
        bool Open(int i, int j)
        {
            foreach (var o in OPEN)
                if (!land.Inb(i + o[0], j + o[1]) || land.Obj[land.Idx(i + o[0], j + o[1])] == Flora.T_TREE) return false;
            return true;
        }

        // glgSite()
        void Site()
        {
            Sites++;
            int[] best = null; double bs = 1e9;
            Array.Clear(Why, 0, Why.Length);
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 7 || land.Obj[c] != Flora.T_TREE) continue;
                    Why[0]++;
                    if (!TreeOk(c)) continue;
                    Why[1]++;
                    if (!Open(i, j)) continue;
                    Why[2]++;
                    var t = orl.TrunkAt(c);
                    for (int b = -3; b <= 3; b++)
                        for (int a = -3; a <= 3; a++)
                        {
                            int i2 = i + a, j2 = j + b;
                            if (!land.Inb(i2, j2)) continue;
                            int c2 = land.Idx(i2, j2);
                            if (c2 <= c || land.Obj[c2] != Flora.T_TREE || !TreeOk(c2) || !Open(i2, j2)) continue;
                            var u = orl.TrunkAt(c2); double gap = TerraMath.JsHypot(u[0] - t[0], u[1] - t[1]);
                            if (gap < 1.3 || gap > 2.6) continue;
                            Why[3]++;
                            double mx = (t[0] + u[0]) / 2, mz = (t[1] + u[1]) / 2;
                            if (!dkb.Far(mx, mz) || leo.Init && TerraMath.JsHypot(mx - leo.X, mz - leo.Z) < 2 || pgl.Init && TerraMath.JsHypot(mx - pgl.X, mz - pgl.Z) < 2) continue;
                            Why[4]++;
                            double sc = Math.Abs(gap - 2) + .6 * Math.Abs(u[1] - t[1]) + .01 * TerraMath.Hash(mx * 1.3, mz * 2.7);
                            if (sc < bs) { bs = sc; best = new[] { c, c2 }; }
                        }
                }
            if (best == null) { Init = false; return; }   // «Нет деревьев для галаго»
            A = best[0]; B = best[1]; At = 0; St = Doing.Sleep; Vis = 0; From = To = null;
            M = new List<Moth>();
            for (int q = 0; q < NM; q++) M.Add(new Moth { Ph = q * 2.1, R = .25 + .12 * q, W = .9 + .25 * q, Off = 0 });
            Init = true;
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(Mx - CamX(), Mz - CamZ()) < 14;   // glgOk

        int Tree(int q) => q == 0 ? A : B;
        Spot Sp(int q) => SpotOn(Tree(q), Tree(1 - q));

        // clinging to tree q's trunk, looking about by look
        void ClingTo(int q, double look)
        {
            var p = Sp(q);
            X = p.X; Y = p.Y + .04 * Math.Sin(Tt * .7); Z = p.Z; H = p.A + Math.PI; Pitch = 1.35; Look = look;
        }

        // updateGlg465(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Shown = false; return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || St == Doing.Sleep && (!TreeOk(A) || !TreeOk(B))) Site(); }
            if (Init) { var ta = orl.TrunkAt(A); var tb = orl.TrunkAt(B); Mx = (ta[0] + tb[0]) / 2; Mz = (ta[1] + tb[1]) / 2; }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = false; return; }
            double S = SIZE * K, eve = Eve();
            bool near = CamDist() < 22 && TerraMath.JsHypot(Mx - CamX(), Mz - CamZ()) < 9, dusk = eve >= .3, late = eve < .25;
            var H0 = Sp(0); var H1 = Sp(1);
            double midX = (H0.X + H1.X) / 2, midY = H0.Y + .3, midZ = (H0.Z + H1.Z) / 2;
            if (!Hold)
            {
                Tt += d;
                if (St == Doing.Sleep) { Vis = 0; if (dusk) { St = Doing.Emerge; U = 0; At = 0; Outs++; } }
                else if (St == Doing.Emerge) { U = Math.Min(1, U + d); Vis = U; ClingTo(0, 0); if (U >= 1) { St = Doing.Cling; T = 2 + Rand() * 2; } }
                else if (St == Doing.Cling)
                {
                    ClingTo(At, Math.Sin(Tt * 1.7)); T -= d;
                    if (T <= 0)
                    {
                        if (late && At == 0) { St = Doing.Enter; U = 0; }
                        else { St = Doing.Leap; U = 0; Cl = false; From = Sp(At); To = Sp(1 - At); Looks++; }
                    }
                }
                else if (St == Doing.Leap)
                {
                    U = Math.Min(1, U + d / .7);
                    double f = U; var P = From; var Q = To;
                    double x = P.X + (Q.X - P.X) * f, z = P.Z + (Q.Z - P.Z) * f, y = P.Y + (Q.Y - P.Y) * f + .35 * 4 * f * (1 - f);
                    double dy = (Q.Y - P.Y) + .35 * 4 * (1 - 2 * f), dh = TerraMath.JsHypot(Q.X - P.X, Q.Z - P.Z);
                    X = x; Y = y; Z = z; H = Math.Atan2(Q.Z - P.Z, Q.X - P.X); Pitch = Math.Atan2(dy, dh) * .8;
                    MaxH = Math.Max(MaxH, y - Math.Max(P.Y0, Q.Y0));
                    if (f > .3 && f < .7 && !Cl)
                        foreach (var m in M)
                        {
                            if (m.Off > 0 || Cl) continue;
                            if (TerraMath.JsHypot(m.X - x, m.Y - y, m.Z - z) < .35)
                            {
                                Cl = true;
                                if (Rand() < .45) { m.Off = 8; Catches++; }
                                if (near && m.Off > 0) Tone?.Invoke(1400, .04, .008, "sine", -400, 0);
                            }
                        }
                    if (U >= 1)
                    {
                        At = 1 - At; Leaps++; St = Doing.Cling; T = (late ? .8 : 2) + Rand() * 2;
                        if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                }
                else { U = Math.Min(1, U + d); Vis = 1 - U; ClingTo(0, 0); if (U >= 1) { St = Doing.Sleep; Ins++; } }
                foreach (var m in M)
                {
                    if (m.Off > 0) m.Off = Math.Max(0, m.Off - d);
                    double a = Tt * m.W + m.Ph;
                    m.X = midX + Math.Cos(a) * m.R + .06 * Math.Sin(Tt * 7 + m.Ph); m.Y = midY + .12 * Math.Sin(Tt * 1.3 + m.Ph) + .03 * Math.Sin(Tt * 11 + m.Ph); m.Z = midZ + Math.Sin(a) * m.R;
                }
            }
            Shown = true;
            double ef = Math.Max(0, Math.Min(1, (eve - .15) / .5)); var e0 = Evening.Lin(EYE_DIM); var e1 = Evening.Lin(EYE_GLOW);
            for (int k = 0; k < 3; k++) EyeCol[k] = e0[k] + (e1[k] - e0[k]) * ef;
            HollowAt[0] = H0.X - Math.Cos(H0.A) * .005; HollowAt[1] = H0.Y + .02; HollowAt[2] = H0.Z - Math.Sin(H0.A) * .005; HollowAt[3] = -H0.A; HollowAt[4] = K * H0.Sc;
            double vv = Vis != 0 ? Vis : (St == Doing.Cling || St == Doing.Leap ? 1 : 0), vs = S * Math.Max(.01, vv);
            BodyShown = St != Doing.Sleep && vs > .01;
            if (BodyShown) { EuYzx = true; BodyAt[0] = X; BodyAt[1] = Y; BodyAt[2] = Z; BodyAt[3] = Look * .3; BodyAt[4] = -H; BodyAt[5] = Pitch; BodyAt[6] = vs; }
            int n = 0;
            if (dusk || St != Doing.Sleep)
                foreach (var m in M)
                {
                    if (m.Off > 0) continue;
                    var o = MothAt[n++];
                    o[0] = m.X; o[1] = m.Y; o[2] = m.Z; o[3] = .6 * Math.Sin(Tt * 30 + m.Ph); o[4] = Tt * m.W; o[5] = K * 1.3; o[6] = EuYzx ? 1 : 0;
                }
            NMoth = n;
        }
    }
}
