// An okapi at the warm land's forest edge (step U346), the prototype's updateOkp469 (OKP, okpPt, okpFar, okpSite, okpOk, okpCome):
// every 8 s, until found or (while it is hidden) when its tree went, the place is looked for: a grown warm-land tree (as the fish
// eagle's, not its own tree nor the galago's two) at a forest edge open toward +z (no tree 1–2 cells that way), with a browse point B
// beside the trunk (.55 to one side, .25 toward +z), a side point S (.6 aside, .3 back) and a hidden point H (.2 aside, 1.1 back
// under the crowns): each on warm-land ground (trees allowed), within .25 in height of B, .35 from other trunks (.4 from its own);
// B away from the other scenes (as the leopard's) and 2.5 from the leopard, the hyraxes and the galago's trees; more trees behind
// first. Hidden 10–16 s (or until Come()) it walks H to S to B (.25 a second, fading in), browses 10–14 s (the neck up, the tongue
// flicking every 1.5–2.5 s and two leaves falling, a look round once), walks back and fades. Shown while land 7 is open, the view
// under 30 and B within 14 of it; it fades in and out. The chronicle and a message on the first flick seen near. Looks.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Okapi
    {
        public const string CHRON = "okp469";       // «На опушке леса Тёплой земли из чащи вышел окапи и длинным языком обрывал листья»
        public const string SEEN_T = "Окапи щиплет листья на опушке";
        public const double SIZE = 1;               // OKP_S
        public const int PH3 = 100, NF = 8;         // the warm lands' first row; leaves
        public static readonly double[][] LEGS = { new[] { .15, .06, 0 }, new[] { .15, -.06, Math.PI }, new[] { -.15, .06, Math.PI }, new[] { -.15, -.06, 0 } };   // x, z, phase
        static readonly int[][] OPEN = { new[] { 0, 1 }, new[] { 0, 2 }, new[] { 1, 1 }, new[] { -1, 1 } };
        static readonly int[][] BACK = { new[] { -1, -1 }, new[] { 0, -1 }, new[] { 1, -1 }, new[] { -1, -2 }, new[] { 0, -2 }, new[] { 1, -2 } };
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.okpHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Hidden, Out, Browse, Back, Fade }
        public sealed class Leaf { public double X, Y, Z, R, Ph; }

        // OKP
        public double K, Chk, X, Y, Z, H, T = 4, U, Vis, Neck, Tg, Ft = 1, Look, Lk, Ph, MaxOff, Tt;
        public int Sites, C = -1, Sx = 1, Seg, Visits, Flicks, Leaves, Looks;
        public bool Init, Said, Walking;
        public Doing St;
        public double[] B, S2, Hp;                  // the browse, side and hidden points [x, z]
        public List<Leaf> F = new List<Leaf>();
        public readonly int[] Why = new int[5];     // OKP.why: trees, good, at an edge, points, far
        // drawn while BodyShown: the body at BodyAt [x, y, z, turn about y, size]; on it the legs swung LegSw, the neck and head turned
        // HeadY about y and HeadZ about z, while TongueShown the tongue stretched TongueE; NLeaf leaves at LeafAt [x, y, z, turn about
        // x, about y, size, 1 when YZX]: the leaves share okpEu with the head, and three.js keeps an Euler's order when it is set
        // again without one, so once the head has been drawn (YZX) the leaves turn RY·RX, before that RX·RY
        public bool BodyShown, TongueShown, EuYzx;
        public int NLeaf;
        public double HeadY, HeadZ, TongueE;
        public readonly double[] BodyAt = new double[5], LegSw = new double[4];
        public readonly double[][] LeafAt = new double[NF][];
        readonly LandShape land; readonly Lands lands; readonly FishEagle orl; readonly Leopard leo; readonly Hyraxes dmn; readonly Galago glg;

        public Okapi(LandShape land, Lands lands, FishEagle orl, Leopard leo, Hyraxes dmn, Galago glg, int seed = 469)
        {
            this.land = land; this.lands = lands; this.orl = orl; this.leo = leo; this.dmn = dmn; this.glg = glg;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NF; k++) LeafAt[k] = new double[7];
        }

        // lifeGround68(c, 7, true)
        bool Life(int c)
        {
            int o = land.Obj[c];
            return !land.Thorny(c) && land.Region[c] == 7 && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && land.Path[c] == 0
                && (o == 0 || o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY || o == Flora.T_TREE) && !lands.Hidden(c);
        }

        // okpPt(x, z, c0, ownR): warm-land ground, .35 from the trunks around (ownR from tree c0's)
        bool Pt(double x, double z, int c0, double ownR)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            if (!Life(land.Idx(i, j))) return false;
            for (int b = -1; b <= 1; b++)
                for (int a = -1; a <= 1; a++)
                {
                    int i2 = i + a, j2 = j + b;
                    if (!land.Inb(i2, j2)) continue;
                    int c2 = land.Idx(i2, j2);
                    if (land.Obj[c2] != Flora.T_TREE) continue;
                    var t = orl.TrunkAt(c2);
                    if (TerraMath.JsHypot(t[0] - x, t[1] - z) < (c2 == c0 ? ownR : .35)) return false;
                }
            return true;
        }

        // okpFar(x, z)
        public bool Far(double x, double z)
        {
            if (!leo.Far(x, z)) return false;
            if (leo.Init && TerraMath.JsHypot(x - leo.X, z - leo.Z) < 2.5) return false;
            if (dmn.Init && TerraMath.JsHypot(x - dmn.X, z - dmn.Z) < 2.5) return false;
            if (glg.Init && TerraMath.JsHypot(x - glg.Mx, z - glg.Mz) < 2.5) return false;
            return true;
        }

        bool Open(int i, int j)
        {
            foreach (var o in OPEN)
                if (!land.Inb(i + o[0], j + o[1]) || land.Obj[land.Idx(i + o[0], j + o[1])] == Flora.T_TREE) return false;
            return true;
        }

        // okpSite()
        void Site()
        {
            Sites++;
            double bs = 1e9; int bc = -1, bsx = 1; double[] bB = null, bS = null, bH = null;
            Array.Clear(Why, 0, Why.Length);
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 7 || land.Obj[c] != Flora.T_TREE) continue;
                    Why[0]++;
                    if (!orl.TreeOk(c) || orl.Init && orl.C == c || glg.Init && (glg.A == c || glg.B == c)) continue;
                    Why[1]++;
                    if (!Open(i, j)) continue;
                    Why[2]++;
                    var t = orl.TrunkAt(c);
                    foreach (int sx in new[] { 1, -1 })
                    {
                        double[] pb = { t[0] + sx * .55, t[1] + .25 }, ps = { t[0] + sx * .6, t[1] - .3 }, ph = { t[0] + sx * .2, t[1] - 1.1 };
                        double yb = land.Underfoot(pb[0], pb[1]);
                        bool all = true;
                        foreach (var p in new[] { pb, ps, ph }) if (!(Pt(p[0], p[1], c, .4) && Math.Abs(land.Underfoot(p[0], p[1]) - yb) < .25)) { all = false; break; }
                        if (!all) continue;
                        Why[3]++;
                        if (!Far(pb[0], pb[1])) continue;
                        Why[4]++;
                        int back = 0; foreach (var o in BACK) if (land.Inb(i + o[0], j + o[1]) && land.Obj[land.Idx(i + o[0], j + o[1])] == Flora.T_TREE) back++;
                        double sc = -back + .01 * TerraMath.Hash(i * 1.3 + sx, j * 2.1);
                        if (sc < bs) { bs = sc; bc = c; bsx = sx; bB = pb; bS = ps; bH = ph; }
                    }
                }
            if (bB == null) { Init = false; return; }   // «Нет опушки для окапи»
            C = bc; Sx = bsx; B = bB; S2 = bS; Hp = bH;
            St = Doing.Hidden; T = 4; Vis = 0; X = Hp[0]; Z = Hp[1]; F = new List<Leaf>(); Init = true;
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(B[0] - CamX(), B[1] - CamZ()) < 14;   // okpOk

        // okpCome() (G.okpCome): false when there is no okapi or it is already out
        public bool Come()
        {
            if (!Init) return false;                // «Нет окапи»
            if (St != Doing.Hidden) return false;   // «Окапи уже вышел»
            T = 0;
            return true;
        }

        double[] Pts(int q) => q == 0 ? Hp : q == 1 ? S2 : B;

        // walk(dir): along H, S, B (or back); true at the end
        bool Walk(int dir, double d)
        {
            var a = dir > 0 ? Pts(Seg) : Pts(2 - Seg); var b = dir > 0 ? Pts(Seg + 1) : Pts(1 - Seg);
            double L = TerraMath.JsHypot(b[0] - a[0], b[1] - a[1]);
            U = Math.Min(L, U + .25 * d);
            double f = L > 0 ? U / L : 1;
            X = a[0] + (b[0] - a[0]) * f; Z = a[1] + (b[1] - a[1]) * f;
            double dh = Math.Atan2(b[1] - a[1], b[0] - a[0]) - H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); H += dh * Math.Min(1, d * 5);
            Ph += d * 7; Walking = true;
            if (U >= L) { U = 0; Seg++; }
            return Seg >= 2;
        }

        // updateOkp469(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } BodyShown = TongueShown = false; NLeaf = 0; return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || St == Doing.Hidden && (land.Obj[C] != Flora.T_TREE || !orl.TreeOk(C))) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { BodyShown = TongueShown = false; NLeaf = 0; return; }
            double S = SIZE * K;
            bool near = CamDist() < 22 && TerraMath.JsHypot(B[0] - CamX(), B[1] - CamZ()) < 9;
            var tr = orl.TrunkAt(C);
            Walking = false;
            if (!Hold)
            {
                Tt += d;
                if (St == Doing.Hidden)
                {
                    Vis = 0;
                    if ((T -= d) <= 0) { St = Doing.Out; Seg = 0; U = 0; X = Hp[0]; Z = Hp[1]; H = Math.Atan2(S2[1] - Hp[1], S2[0] - Hp[0]); Visits++; }
                }
                else if (St == Doing.Out)
                {
                    Vis = Math.Min(1, Vis + d / 1.5);
                    if (Walk(1, d)) { St = Doing.Browse; T = 10 + Rand() * 4; Ft = .8; Lk = 4 + Rand() * 3; }
                }
                else if (St == Doing.Browse)
                {
                    double th = Math.Atan2(tr[1] - Z, tr[0] - X) + Sx * .35, dh = th - H; dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); H += dh * Math.Min(1, d * 3);
                    T -= d; Lk -= d;
                    if (Lk <= 0 && Lk > -1.6) Look = Math.Min(1, Look + d * 3); else Look = Math.Max(0, Look - d * 3);
                    if (Lk <= -1.6) { Lk = 99; Looks++; }
                    Neck = Math.Min(1, Neck + d * 1.5) * (1 - Look * .8);
                    if (Look < .1 && (Ft -= d) <= 0)
                    {
                        Ft = 1.5 + Rand(); Tg = .6; Flicks++;
                        for (int q = 0; q < 2 && F.Count < NF; q++)
                        {
                            double hx = X + Math.Cos(H) * .36, hz = Z + Math.Sin(H) * .36;
                            var f = new Leaf { X = hx + (Rand() - .5) * .1, Y = Y + .78 };
                            f.Z = hz + (Rand() - .5) * .1; f.R = Rand() * 6.283; f.Ph = Rand() * 6.283;
                            F.Add(f); Leaves++;
                        }
                        if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                    if (T <= 0) { St = Doing.Back; Seg = 0; U = 0; }
                }
                else if (St == Doing.Back)
                {
                    Neck = Math.Max(0, Neck - d * 2); Look = Math.Max(0, Look - d * 3);
                    if (Walk(-1, d)) St = Doing.Fade;
                }
                else
                {
                    Vis = Math.Max(0, Vis - d / 1.2);
                    if (Vis <= 0) { St = Doing.Hidden; T = 10 + Rand() * 6; }
                }
                if (St == Doing.Out || St == Doing.Back) Neck = Math.Max(0, Neck - d * 2);
                Tg = Math.Max(0, Tg - d);
                foreach (var f in F) { f.Y -= .25 * d; f.X += .05 * Math.Sin(Tt * 3 + f.Ph) * d; f.R += d * 3; }
                F.RemoveAll(f => !(f.Y > land.Underfoot(f.X, f.Z) + .01));
                if (St != Doing.Hidden) MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(X - B[0], Z - B[1]));
            }
            else Walking = St == Doing.Out || St == Doing.Back;
            Y = land.Underfoot(X, Z);
            BodyShown = !(St == Doing.Hidden || Vis <= .01);
            TongueShown = false;
            if (BodyShown)
            {
                EuYzx = true;
                double v = S * Vis, bob = Walking ? .008 * Math.Abs(Math.Sin(Ph)) : 0;
                BodyAt[0] = X; BodyAt[1] = Y + bob * v; BodyAt[2] = Z; BodyAt[3] = -H; BodyAt[4] = v;
                for (int k = 0; k < 4; k++) LegSw[k] = Walking ? .35 * Math.Sin(Ph + LEGS[k][2]) : 0;
                HeadY = Look * .9 * -Sx; HeadZ = .35 * Neck;
                if (Tg > 0) { TongueShown = true; TongueE = Math.Max(.05, Math.Sin(Math.PI * Tg / .6)); }
            }
            int n = 0;
            foreach (var f in F)
            {
                if (n >= NF) break;
                var o = LeafAt[n++];
                o[0] = f.X; o[1] = f.Y; o[2] = f.Z; o[3] = .6 * Math.Sin(f.R); o[4] = f.R; o[5] = K; o[6] = EuYzx ? 1 : 0;
            }
            NLeaf = n;
        }
    }
}
