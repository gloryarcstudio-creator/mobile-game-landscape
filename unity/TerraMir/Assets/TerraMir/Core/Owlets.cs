// Owlets (step U233), the prototype's updateOwlet269, looks only: in early and middle summer (the summer phase under .7), at dusk
// (eve .3 to .88), on the meadow look, no storm, no rain over .3, the camera within 38: 60 s in (counted only while it may; 260 to
// 380 s after a visit, 25 after a failed try) a grown tree within 7 of the view (the nuthatch's rule, not its tree), nobody within
// 1.5, gets a branch at .16 of its size + .03 sticking out sideways (across the camera line, either side, rising .12 rad), long
// enough for 2 or 3 owlets .15 apart and the mother at the tip; the tip's cell holds no other tree or building, the branch is on the
// screen and nothing much stands between it and the camera. One clock: the branch and the owlets fade in over .8 s, the owlets sit
// facing the camera, heads turning and bobbing; the mother flies in 4 to 6 s from the side and behind with a mouse, sits on the tip
// 6 to 7.4 s facing them (they turn their heads to her and hiss), at 6.6 the mouse goes to the outer owlet, which gulps it down by
// 9 (the chronicle and a message the first time near the view); she flies off 7.4 to 9.4; all fade out 24 to 25.5 s. A cut tree
// or the view 14 away ends it. Nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class Owlets : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U632
        public const string CHRON = "owlet1";       // «Сова впервые принесла мышь совятам на ветку»
        public const string MOUSE_T = "Сова принесла мышь совятам, сидящим рядком на ветке";
        public const double SC = 1.9, RISE = .12;   // SOV_SC, SOV_RISE
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // seasonPos .8 to 1.7
        public Func<bool> MeadowLook = () => true;  // biome 'meadow'
        public Func<double> Eve;                    // eve
        public Func<bool> Storm = () => false;      // weather.cur 'storm'
        public Func<double> RainK;                  // weather.k while it rains, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<int, bool> Skip;                // other scenes' trees (the page's goldeneye)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // SOV
        public bool On, Said;
        public double Cool = 60, T, Px, Pz, Base, S = 1, A, Ua, Hb, R, L, G = 1, MoX, MoY, MoZ, MoRot;
        public int N, C = -1, NOwlets = 3, Fed, Hiss;
        // drawn: the branch while Shown at BranchAt [x, y, z (warped), turn, length] tilted -RISE (YXZ); NOwlets owlets at OwletAt [x,
        // y, z (warped), turn, pitch, roll (YXZ), size], their heads at (0, .072, 0) on them turned HeadAt [about y, then x, then z];
        // the mother while MotherOn at MotherAt [x, y, z (warped), turn, pitch, size] (the evening owl's look), her wings while WingOn
        // at (0, .14, 0) on her turned WingA about z; the mouse while PreyOn: in her beak (PreyMode 0) or going down the outer owlet's
        // throat (PreyMode 1, shrunk by PreyE)
        public bool Shown, MotherOn, WingOn, PreyOn;
        public int PreyMode;
        public double WingA, PreyE;
        public readonly double[] BranchAt = new double[5], MotherAt = new double[6];
        public readonly double[][] OwletAt = new double[3][], HeadAt = new double[3][];
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Squirrels sqs; readonly Nuthatch nh;

        public Owlets(LandShape land, Lands lands, Folk folk, Squirrels sqs, Nuthatch nh, int seed = 269)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sqs = sqs; this.nh = nh;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < 3; k++) { OwletAt[k] = new double[7]; HeadAt[k] = new double[3]; }
        }

        public bool Taken(int c) => On && C == c;

        // sovOk()
        bool Ok() { double eve = Eve != null ? Eve() : 0; return Season() && eve >= .3 && eve < .88 && MeadowLook() && !Storm() && !((RainK != null ? RainK() : 0) > .3) && CamDist() < 38; }

        // sovPt(d): the point d along the branch
        double[] Pt(double d) { double cr = Math.Cos(RISE); return new[] { Px + Math.Sin(A) * d * cr, Base + Hb + Math.Sin(RISE) * d, Pz + Math.Cos(A) * d * cr }; }

        // sovStart(false)
        bool Start()
        {
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double u0 = dx / l, u1 = dz / l, ua = Math.Atan2(u0, u1), bs = 0;
            bool found = false; int bc = -1, bn = 0; double[] bp = null; double ba = 0, bhb = 0, br = 0, bl = 0;
            foreach (int c in sqs.Trees((int)Math.Floor(CamX()), (int)Math.Floor(CamZ()), 7))
            {
                if (!nh.TreeOk(c) || nh.Taken(c) || Skip != null && Skip(c)) continue;
                var p = sqs.TrunkAt(c); double s = p[2];
                if (folk.People.Exists(f => Math.Abs(f.X - p[0]) + Math.Abs(f.Z - p[1]) < 1.5)) continue;
                int n = 2 + (int)Math.Floor(Rand() * 2);
                double hb = .16 * s + .03, r = (.1 - .06 * Math.Min(.5, hb / s)) * s * .93 + .004, lb = r + .12 + .15 * (n - 1) + .2;
                foreach (int sd in new[] { 1, -1 })
                {
                    double a = ua + sd * Math.PI / 2, tx = p[0] + Math.Sin(a) * lb, tz = p[1] + Math.Cos(a) * lb; int q = Guide.CellAt(land, tx, tz);
                    if (q != c && (land.Obj[q] == Flora.T_TREE || land.Bld[q] != 0 || lands.Hidden(q))) continue;
                    double mx = p[0] + Math.Sin(a) * lb * .6, mz = p[1] + Math.Cos(a) * lb * .6;
                    var v = Project(mx + TerraMath.Wdx(mx, mz), land.CurY[c] + hb, mz + TerraMath.Wdz(mx, mz));
                    if (v[2] >= 1 || Math.Abs(v[0]) > .6 || Math.Abs(v[1]) > .6) continue;
                    double blk = 0;
                    for (double st = .6; st <= 2.6; st += .5)
                    {
                        int q2 = Guide.CellAt(land, mx + u0 * st, mz + u1 * st);
                        if (land.Bld[q2] != 0) blk += 6; else if (q2 != c && land.Obj[q2] == Flora.T_TREE) blk += 3; else if (land.Obj[q2] != 0 && q2 != c) blk += 1.5;
                    }
                    if (blk >= 3) continue;
                    double sc = TerraMath.JsHypot(p[0] - CamX(), p[1] - CamZ()) * .3 + blk + Rand();
                    if (!found || sc < bs) { found = true; bs = sc; bc = c; bp = p; ba = a; bhb = hb; br = r; bl = lb; bn = n; }
                }
            }
            if (!found) return false;
            On = true; T = 0; C = bc; Px = bp[0]; Pz = bp[1]; Base = land.CurY[bc]; S = bp[2]; A = ba; Ua = ua; Hb = bhb; R = br; L = bl; NOwlets = bn;
            if (land.Boles != null && land.Boles.Middle(C, S, Hb, out double sx, out double sz)) { Px += sx; Pz += sz; R = land.Boles.Bark(C, S, Hb, Math.Sin(A), Math.Cos(A)); }      // step U1009
            G = 1; Fed = 0; Hiss = 0; Said = false; N++;
            return true;
        }

        // sovEnd()
        void End() { On = false; Cool = 260 + Rand() * 120; Hide(); }

        void Hide() { Shown = MotherOn = WingOn = PreyOn = false; }

        // updateOwlet269(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                if (Shown) Hide();
                if (!Ok() || (Cool -= dt) > 0) return;
                Cool = Start() ? 260 + Rand() * 120 : 25;
                return;
            }
            if (land.Obj[C] != Flora.T_TREE || lands.Hidden(C) || TerraMath.JsHypot(Px - CamX(), Pz - CamZ()) > 14) { End(); return; }
            bool near = TerraMath.JsHypot(Px - CamX(), Pz - CamZ()) < 11 && CamDist() < 38;
            double mo = ReducedMotion ? 0 : 1;
            T += dt; double tt = T;
            if (tt > 24) { G = 1 - (tt - 24) / 1.5; if (G <= 0) { End(); return; } } else G = TerraMath.SStep(0, .8, tt);
            double gg = Math.Max(0, G), a = A, ax = Math.Sin(a), az = Math.Cos(a), ua = Ua, ux = Math.Sin(ua), uz = Math.Cos(ua);
            int n = NOwlets;
            // the branch
            var b0 = Pt(0);
            Shown = true; BranchAt[0] = b0[0] + TerraMath.Wdx(b0[0], b0[2]); BranchAt[1] = b0[1]; BranchAt[2] = b0[2] + TerraMath.Wdz(b0[0], b0[2]); BranchAt[3] = a; BranchAt[4] = L * Math.Max(.001, gg);
            // the mother: in 4-6 (from F to the tip), on the tip 6-7.4, off 7.4-9.4
            var tip = Pt(L - .05);
            double[] F = { tip[0] + ax * 2.2 - ux * .8, tip[1] + .9, tip[2] + az * 2.2 - uz * .8 }, Aw = { tip[0] + ax * 2.6 - ux * .6, tip[1] + 1.2, tip[2] + az * 2.6 - uz * .6 };
            bool mvis = false, wingOn = false; double wing = 0, mp = 0;
            if (tt >= 4 && tt < 9.4)
            {
                mvis = true;
                if (tt < 6)
                {
                    double e = (tt - 4) / 2, k = 1 - (1 - e) * (1 - e);
                    MoX = F[0] + (tip[0] - F[0]) * k; MoZ = F[2] + (tip[2] - F[2]) * k; MoY = F[1] + (tip[1] - F[1]) * k + .25 * Math.Sin(Math.PI * e); MoRot = Math.Atan2(tip[0] - F[0], tip[2] - F[2]);
                    wingOn = true; wing = e < .8 ? (mo != 0 ? Math.Sin(tt * 13) * .6 : .2) : .15; mp = .15;
                }
                else if (tt < 7.4)
                {
                    MoX = tip[0]; MoY = tip[1] + .012; MoZ = tip[2];
                    double d = a + Math.PI - MoRot; d = Math.Atan2(Math.Sin(d), Math.Cos(d)); MoRot += d * Math.Min(1, dt * 6);
                    mp = tt > 6.3 && tt < 6.8 ? .35 * Math.Sin(Math.PI * (tt - 6.3) / .5) : 0;
                    if (Fed == 0 && tt >= 6.6)
                    {
                        Fed = 1; if (near) this.Beep(330, .3, .006, "sine", 300);
                        if (near && !Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(MOUSE_T, 3.4f); }
                    }
                }
                else
                {
                    double e = (tt - 7.4) / 2, k = e * e;
                    MoX = tip[0] + (Aw[0] - tip[0]) * k; MoZ = tip[2] + (Aw[2] - tip[2]) * k; MoY = tip[1] + (Aw[1] - tip[1]) * k + .1 * Math.Sin(Math.PI * e); MoRot = Math.Atan2(Aw[0] - tip[0], Aw[2] - tip[2]);
                    wingOn = true; wing = mo != 0 ? Math.Sin(tt * 13) * .7 : .2; mp = .2;
                }
            }
            MotherOn = mvis;
            if (mvis)
            {
                double sc = gg * (tt > 9 ? 1 - (tt - 9) / .4 : 1);
                MotherAt[0] = MoX + TerraMath.Wdx(MoX, MoZ); MotherAt[1] = MoY; MotherAt[2] = MoZ + TerraMath.Wdz(MoX, MoZ); MotherAt[3] = MoRot; MotherAt[4] = mp; MotherAt[5] = Math.Max(.001, sc);
                WingOn = wingOn; WingA = wing;
                if (tt < 6.6) { PreyOn = true; PreyMode = 0; }
            }
            else WingOn = false;
            // the owlets
            bool here = tt >= 4.6 && tt < 7.6;
            for (int k = 0; k < n; k++)
            {
                double d = R + .12 + .15 * k; var p = Pt(d); double ph = k * 2.1 + N;
                double rot = ua, roll = Math.Sin(tt * 1.1 + ph) * .06 * mo, pitch = 0, hy = Math.Sin(tt * .8 + ph) * .55 * mo, hr = Math.Max(0, Math.Sin(tt * 2.3 + ph * 1.7)) * Math.Sin(tt * 9 + ph) * .25 * mo, hp = 0;
                if (here)
                {
                    double dd = Math.Atan2(MoX - p[0], MoZ - p[2]) - rot; dd = Math.Atan2(Math.Sin(dd), Math.Cos(dd));
                    hy = Math.Max(-1.3, Math.Min(1.3, dd)) + Math.Sin(tt * 6 + ph) * .1 * mo; roll += Math.Sin(tt * 7 + ph) * .05 * mo; pitch = .08; hr *= .3;
                }
                bool fk = k == n - 1 && tt >= 6.6 && tt < 9.2;
                if (fk) { double e = (tt - 6.6) / 2.6; hp = -.5 * Math.Sin(Math.PI * Math.Min(1, e * 1.6)) + (mo != 0 ? Math.Sin(tt * 14) * .06 : 0); hy *= .3; }
                var o = OwletAt[k];
                o[0] = p[0] + TerraMath.Wdx(p[0], p[2]); o[1] = p[1] + .016; o[2] = p[2] + TerraMath.Wdz(p[0], p[2]); o[3] = rot; o[4] = pitch; o[5] = roll; o[6] = Math.Max(.001, SC * gg);
                var h = HeadAt[k]; h[0] = hy; h[1] = hp; h[2] = hr;
                if (fk) { double e = TerraMath.SStep(6.6, 9, tt); PreyMode = 1; PreyE = e; PreyOn = e < .98; }
            }
            if (!mvis && !(tt >= 6.6 && tt < 9.2)) PreyOn = false;
            int hs = (int)Math.Floor((tt - 4.4) / .8);
            if (here && hs > Hiss && near) { Hiss = hs; this.Beep(3200, .22, .0015, "sawtooth", 2500); }
        }
    }
}
