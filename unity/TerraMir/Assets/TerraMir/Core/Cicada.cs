// A cicada leaves its nymph skin on a tree of the Far land (step U267), the prototype's updateCcd384 (CCD, ccdSite): while the Far
// land is open, before evening (eve < .75), without rain over .3 and the camera under 30. The place (looked for every 3 s when there
// is none, or the view is 12 away, or the tree is gone, and it has faded): a grown tree of the Far land within 10 of the view, on
// screen preferred, not the last one; the spot is on its trunk at .2 of the tree's size, on the side facing the camera (± .5). Its
// time T (s): to 4 the brown skin clings to the bark; 4–10 the pale cicada climbs out (leans back to 1.1, then swings up and climbs
// above the skin); 10–20 its crumpled wings unfold; 20–36 it darkens from pale green to black-green; 36–40 it sings (the wings shiver,
// a buzz near the view); 40–43 it flies up into the crown; the empty skin stays till 65, then a new place. Drawn 2.2 times its size.
// The chronicle and a message when the wings are out near the view. Looks and sound only, nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class Cicada
    {
        public const string CHRON = "ccd384";       // «На стволе дерева на Дальней земле из шкурки вылезла цикада»
        public const string SEEN_T = "Из старой шкурки вылезла цикада и расправила крылья";
        public static readonly string[] STATES = { "none", "nymph", "emerge", "wings", "dry", "sing", "fly", "gone" };
        public static readonly double[] PALE = Evening.Lin(0xd4ecc0), DARK = Evening.Lin(0x323e28), WP = Evening.Lin(0xe6f4dc), WD = Evening.Lin(0xb8ccc4);   // linear
        public Func<double> Rand;                   // Math.random
        public Func<double> Eve = () => 0, WetK = () => 0;   // eve; weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double> CamPX = () => 0, CamPZ = () => 0;   // camera.position.x, .z
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        // CCD
        public double K, A, T, Chk, Sp, U, W, Dk;
        public int C = -1, Sites, Cycles, Songs;
        public string Why = "", St = "none";
        public bool Said;
        public double[] F, FlyP;                    // the spot on the trunk [x, y, z], the point in the crown it flies to
        // drawn while Shown: the skin at SkinAt [x, y, z, turn about y, size]; while NA is 1 the cicada at AdultAt [x, y, z, turn about y,
        // then pitch about x, size] in AdultCol, its two wings on it at (∓ .006, .022, .016), turned about z by ∓ WingAt[0], then .12
        // about x, scaled WingAt[1] × WingAt[2] × 1, in WingCol (colours linear)
        public bool Shown;
        public int NA;
        public readonly double[] SkinAt = new double[5], AdultAt = new double[6], WingAt = new double[3], AdultCol = new double[3], WingCol = new double[3];
        readonly LandShape land; readonly Lands lands; readonly Folk folk;

        public Cicada(LandShape land, Lands lands, Folk folk, int seed = 384)
        {
            this.land = land; this.lands = lands; this.folk = folk;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        public bool Ok() => lands.LandOpen(5) && Eve() < .75 && !(WetK() > .3) && CamDist() < 30;   // ccdOk

        double Grown(int c) => folk != null && folk.GrowS != null && folk.GrowS[c] != 0 ? folk.GrowS[c] : 1;   // growS[c] || 1

        // ccdTree(c)
        public bool Tree(int c) => c >= 0 && land.Obj[c] == Flora.T_TREE && land.Region[c] == 5 && !lands.Hidden(c) && Grown(c) > .8;

        // trunkAt(c): the trunk's x, z and the tree's size
        double[] TrunkAt(int c)
        {
            int i = c % land.W, j = c / land.W;
            double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1), r3 = TerraMath.Hash(i + 13, j + 29);
            return new[] { land.StandX(i, j, r1), land.StandZ(i, j, r2), (.85 + r3 * .4) * Grown(c) };
        }

        // treeTop(c): the top of the tree (with the wind's sway)
        double[] TreeTop(int c)
        {
            var p = TrunkAt(c);
            return new[] { p[0] + TerraMath.Wdx(p[0], p[1]), land.Treetop(c, p[2]), p[1] + TerraMath.Wdz(p[0], p[1]) };
        }

        // ccdSite()
        public bool Site()
        {
            Why = "";
            if (!lands.LandOpen(5)) { Why = "closed"; return false; }
            int best = -1; double bs = -1e9, cx = CamX(), cz = CamZ();
            int ci = (int)Math.Floor(cx), cj = (int)Math.Floor(cz);
            for (int j = cj - 10; j <= cj + 10; j++)
                for (int i = ci - 10; i <= ci + 10; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!Tree(c)) continue;
                    double d = TerraMath.JsHypot(i + .5 - cx, j + .5 - cz);
                    if (d > 10) continue;
                    bool onScr = false;
                    if (Project != null)
                    {
                        var v = Project(i + .5, land.CurY[c] + .3, j + .5);
                        onScr = v[2] < 1 && Math.Abs(v[0]) < .7 && Math.Abs(v[1]) < .65;
                    }
                    double sc = -d + (onScr ? 8 : 0) + TerraMath.Hash(i + 384, j) * .5 + (c == C ? -20 : 0);
                    if (sc > bs) { bs = sc; best = c; }
                }
            if (best < 0) { Why = "notree"; return false; }
            var p = TrunkAt(best);
            double ts = p[2], bx = p[0] + TerraMath.Wdx(p[0], p[1]), bz = p[1] + TerraMath.Wdz(p[0], p[1]), h = .2 * ts, r = .1 * ts - .06 * h + .004;
            double a = Math.Atan2(CamPX() - bx, CamPZ() - bz) + (Rand() - .5);
            C = best; A = a; F = new[] { bx + Math.Sin(a) * r, land.CurY[best] + h, bz + Math.Cos(a) * r }; land.Boles?.Cling(best, ts, h, r - .004, bx, bz, ref F[0], ref F[2]); T = 0; K = 0; Sites++; FlyP = null; Sp = 0;
            return true;
        }

        // updateCcd384(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if ((Chk -= d) <= 0)
            {
                Chk = 3;
                if (Ok() && K < .01)
                {
                    bool far = F == null || TerraMath.JsHypot(CamX() - F[0], CamZ() - F[2]) > 12 || !Tree(C);
                    if (far) Site();
                }
            }
            bool show = Ok() && F != null && TerraMath.JsHypot(CamX() - F[0], CamZ() - F[2]) < 12 && Tree(C);
            K = F == null ? 0 : Math.Max(0, Math.Min(1, K + (show ? 1 : -1) * d));
            if (!(K > 0)) { Shown = false; NA = 0; return; }
            double m = ReducedMotion ? 0 : 1, sz = 2.2 * K, tt = T += d;
            bool near = CamDist() < 24 && TerraMath.JsHypot(CamX() - F[0], CamZ() - F[2]) < 10;
            if (tt >= 65) { Cycles++; if (!Site()) T = 0; return; }   // the skin and the cicada stay as last drawn this frame
            St = tt < 4 ? "nymph" : tt < 10 ? "emerge" : tt < 20 ? "wings" : tt < 36 ? "dry" : tt < 40 ? "sing" : tt < 43 ? "fly" : "gone";
            double u = Math.Max(0, Math.Min(1, (tt - 4) / 6)), w = TerraMath.SStep(10, 20, tt), dk = TerraMath.SStep(20, 36, tt);
            U = u; W = w; Dk = dk;
            SkinAt[0] = F[0]; SkinAt[1] = F[1]; SkinAt[2] = F[2]; SkinAt[3] = A; SkinAt[4] = sz;
            Shown = true;
            if (tt < 4 || tt >= 43) { NA = 0; return; }
            double up, outD, pitch;
            if (u < .6) { double v = u / .6; up = .03 * v; outD = .006 + .008 * v; pitch = 1.1 * TerraMath.SStep(0, 1, v); }
            else { double v = (u - .6) / .4; up = .03 + .025 * v; outD = .014 - .006 * v; pitch = 1.1 * (1 - TerraMath.SStep(0, 1, v)); }
            bool sing = St == "sing", fly = St == "fly";
            double sa = Math.Sin(A), ca = Math.Cos(A);
            // F · turn · size · (0, up, out) · pitch, the same as moving to F + turn · (0, up, out) · size
            double x0 = F[0] + sa * outD * sz, y0 = F[1] + up * sz, z0 = F[2] + ca * outD * sz;
            if (fly)
            {
                if (FlyP == null) { var q = TreeTop(C); FlyP = new[] { q[0] + sa * .25, q[1] - .15, q[2] + ca * .25 }; }
                double f = (tt - 40) / 3, e = TerraMath.SStep(0, 1, f), arc = .3 * Math.Sin(Math.PI * f);
                AdultAt[0] = x0 + (FlyP[0] - x0) * e + sa * arc; AdultAt[1] = y0 + (FlyP[1] - y0) * e; AdultAt[2] = z0 + (FlyP[2] - z0) * e + ca * arc;
                AdultAt[3] = A; AdultAt[4] = .9; AdultAt[5] = sz * (1 - .6 * TerraMath.SStep(.7, 1, f));
            }
            else { AdultAt[0] = x0; AdultAt[1] = y0; AdultAt[2] = z0; AdultAt[3] = A; AdultAt[4] = pitch; AdultAt[5] = sz; }
            for (int c = 0; c < 3; c++) { AdultCol[c] = PALE[c] + (DARK[c] - PALE[c]) * dk; WingCol[c] = WP[c] + (WD[c] - WP[c]) * dk; }
            WingAt[0] = fly ? .7 + .5 * Math.Sin(t * 70) * m : sing ? .35 + .08 * Math.Sin(t * 90) * m : .18;
            WingAt[1] = .45 + .55 * w; WingAt[2] = .25 + .75 * w;
            NA = 1;
            if (w >= .99 && near && !Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
            if (sing && near && (Sp -= d) <= 0) { Sp = .3; Songs++; Tone?.Invoke(4200, .18, .004, "sawtooth", 3800, 0); }
        }
    }
}
