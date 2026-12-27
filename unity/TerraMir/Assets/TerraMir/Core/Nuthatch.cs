// The nuthatch (step U230), the prototype's updateNuthatch254, looks only: all year, on the meadow look, by day (eve under .6), no
// storm, no rain over .3, the camera within 34: 30 s in (counted only while it may; 60 to 120 s after a visit, 12 after a failed
// try) a grown tree within 7 of the view (not the woodpecker's, the owl's or a squirrel's), nobody within 2, its trunk on the
// screen; houses, trees, objects and horses on the line toward the camera score badly, the nearest with a little chance wins. The
// bird clings 57 to 75 degrees off the camera line, so it shows in profile, between .27 and .1 of the tree's size up the trunk.
// Plan: in (1.8 s, flies in and flips head down at the end), 3 or 4 hops down (.42 s each, .03 to .045 of the size, a little round
// the trunk), look (1.5 s: raises the head and calls; the chronicle and a message the first time near the view), wedge (.8 s:
// pushes its seed into the bark), hammer (1.8 s, 6 blows a second; every other blow chips a bark flake that falls and lives up to
// 1.1 s or until it drops below the tree's foot), 2 hops, look, out (1.8 s, flies off outward). Leaving the meadow mood, 60 s on
// the tree or a resident within 1.4 sends it out at once. Nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Nuthatch : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U630
        public const string CHRON = "nuthatch1";    // «На стволе у вида впервые показался поползень»
        public const string NUT_T = "Поползень бежит по стволу вниз головой";
        public const double SC = 1.8;               // PPZ_SC
        public const int NFL = 8;                   // flakes at most
        public Func<double> Rand;                   // Math.random
        public Func<bool> MeadowLook = () => true;  // biome 'meadow'
        public Func<double> Eve;                    // eve
        public Func<bool> Storm = () => false;      // weather.cur 'storm'
        public Func<double> RainK;                  // weather.k while it rains, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<int, bool> Skip;                // other scenes' trees (the page's nest boxes and sap)
        public Func<List<double[]>> Horses;         // the horses' x, z (hrs)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public sealed class Flake { public double X, Y, Z, Vx, Vy, Vz, T, R; }
        // PPZ
        public bool On, Said;
        public string St = "off";
        public double Cool = 30, U, Dur = 1, Px, Pz, Base, S = 1, A, H, A0, H0, A1, H1, X, Y, Z, Sx, Sy, Sz, Tx, Ty, Tz, Life;
        public int C = -1, N, K, Hops, Hits, Calls, Seed, Ph;
        public double[] Sp;
        public readonly List<string> Plan = new List<string>();
        public readonly List<Flake> Fl = new List<Flake>();
        // drawn: the bird while Shown at BodyAt [x, y, z (warped by the trunk's place), pitch, turn, roll (YXZ)], size SC; its wings
        // while WingOn, turned WingA about z; the seed while SeedShown at SeedAt [x, y, z, turn]; NFlakes flakes at FlakeAt [x, y, z,
        // spin: turn r × .7, then tilt r (YXZ)]
        public bool Shown, WingOn, SeedShown;
        public double WingA;
        public int NFlakes;
        public readonly double[] BodyAt = new double[6], SeedAt = new double[4];
        public readonly double[][] FlakeAt = new double[NFL][];
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Squirrels sqs; readonly Owl owl; readonly Woodpecker wp;

        public Nuthatch(LandShape land, Lands lands, Folk folk, Squirrels sqs, Owl owl, Woodpecker wp, int seed = 254)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sqs = sqs; this.owl = owl; this.wp = wp;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NFL; k++) FlakeAt[k] = new double[4];
        }

        public bool Taken(int c) => On && C == c;

        double Grown(int c) => folk.GrowS != null && folk.GrowS[c] != 0 ? folk.GrowS[c] : 1;   // growS[c] || 1

        // ppzOk()
        bool Ok() => MeadowLook() && (Eve != null ? Eve() : 0) < .6 && !Storm() && !((RainK != null ? RainK() : 0) > .3) && CamDist() < 34;

        // ppzTree(c): a grown tree out of the fog, not the woodpecker's, the owl's, a squirrel's or another scene's
        public bool TreeOk(int c) => land.Obj[c] == Flora.T_TREE && !land.Needles(c) && Grown(c) > .9 && !lands.Hidden(c) && !(wp.On && wp.C == c) && c != owl.C
            && !sqs.List.Exists(o => o.On && o.C == c) && !(Skip != null && Skip(c));

        // ppzR(h): the trunk's radius at height h
        double Rad(double h) => (.1 - .06 * Math.Min(.5, h / S)) * S * .93 + .004;

        // ppzP(a, h): the spot on the bark at angle a, height h
        double[] At(double a, double h) { double r = Rad(h); return new[] { Px + Math.Sin(a) * r, Base + h, Pz + Math.Cos(a) * r }; }

        // ppzStart(false)
        bool Start()
        {
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double u0 = dx / l, u1 = dz / l, bs = 0;
            int bc = -1; double[] bp = null;
            var hrs = Horses != null ? Horses() : null;
            foreach (int c in sqs.Trees((int)Math.Floor(CamX()), (int)Math.Floor(CamZ()), 7))
            {
                if (!TreeOk(c)) continue;
                var p = sqs.TrunkAt(c);
                if (folk.People.Exists(f => Math.Abs(f.X - p[0]) + Math.Abs(f.Z - p[1]) < 2)) continue;
                var v = Project(p[0] + TerraMath.Wdx(p[0], p[1]), land.CurY[c] + .2 * p[2], p[1] + TerraMath.Wdz(p[0], p[1]));
                if (v[2] >= 1 || Math.Abs(v[0]) > .65 || Math.Abs(v[1]) > .6) continue;
                double sc = TerraMath.JsHypot(p[0] - CamX(), p[1] - CamZ()) * .3 + Rand() * 1.5;
                for (double st = .6; st <= 2.6; st += .5)
                {
                    int q = Guide.CellAt(land, p[0] + u0 * st, p[1] + u1 * st);
                    if (land.Bld[q] != 0) sc += 6; else if (land.Obj[q] == Flora.T_TREE) sc += 3; else if (land.Obj[q] != 0) sc += 1.5;
                }
                if (hrs != null)
                    foreach (var h in hrs)
                        for (double st = 0; st <= 2.6; st += .45)
                            if (TerraMath.JsHypot(h[0] - p[0] - u0 * st, h[1] - p[1] - u1 * st) < .8) { sc += 8; break; }
                if (bc < 0 || sc < bs) { bs = sc; bc = c; bp = p; }
            }
            if (bc < 0) return false;
            double a = Math.Atan2(u0, u1) + (Rand() < .5 ? 1 : -1) * (1 + Rand() * .3), s = bp[2];
            On = true; C = bc; Px = bp[0]; Pz = bp[1]; Base = land.CurY[bc]; S = s; A = a; H = .27 * s; Hops = Hits = Calls = 0; Seed = 1; Sp = null;
            K = 0; Life = 0; Said = false; Ph = 0;
            int n1 = 3 + (Rand() < .5 ? 1 : 0);
            Plan.Clear();
            for (int q = 0; q < n1; q++) Plan.Add("hop");
            Plan.AddRange(new[] { "look", "wedge", "hammer", "hop", "hop", "look", "out" });
            var L0 = At(a, H); double b = a + (Rand() - .5) * 1.2;
            St = "in"; U = 0; Dur = 1.8; Sx = L0[0] + Math.Sin(b) * 3.5; Sy = L0[1] + 1.2; Sz = L0[2] + Math.Cos(b) * 3.5; Tx = L0[0]; Ty = L0[1]; Tz = L0[2];
            X = Sx; Y = Sy; Z = Sz; N++;
            return true;
        }

        // ppzCall(near): «тви-тви-тви»
        void Call(bool near) { Calls++; if (near) for (int q = 0; q < 5; q++) this.Beep(2150 + q * 90, .06, .01, "sine", 2350 + q * 90, q * .11); }

        // ppzNext()
        void Next()
        {
            string st = K < Plan.Count ? Plan[K] : "out"; K++;
            U = 0; St = st;
            if (st == "hop") { double lo = .1 * S, dh = (.03 + Rand() * .015) * S; A0 = A; H0 = H; H1 = Math.Max(lo, H - dh); A1 = A + (Rand() - .5) * .24; Dur = .42; Hops++; }
            else if (st == "look") { Dur = 1.5; Ph = 0; }
            else if (st == "wedge") Dur = .8;
            else if (st == "hammer") { Dur = 1.8; Ph = 0; }
            else if (st == "out") { double b = A + (Rand() - .5) * 1; Dur = 1.8; Sx = X; Sy = Y; Sz = Z; Tx = X + Math.Sin(b) * 5; Ty = Y + 1.6; Tz = Z + Math.Cos(b) * 5; Seed = 0; }
        }

        // ppzHide()
        void Hide() { Shown = WingOn = SeedShown = false; NFlakes = 0; Fl.Clear(); }

        // updateNuthatch254(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                if (Shown || NFlakes > 0) Hide();
                if (!Ok() || (Cool -= dt) > 0) return;
                Cool = Start() ? 60 + Rand() * 60 : 12;
                return;
            }
            bool near = TerraMath.JsHypot(Px - CamX(), Pz - CamZ()) < 10 && CamDist() < 30;
            double m = ReducedMotion ? 0 : 1;
            Life += dt;
            if (land.Obj[C] != Flora.T_TREE || lands.Hidden(C)) { On = false; St = "off"; Hide(); return; }
            if (St != "in" && St != "out" && (!Ok() || Life > 60 || folk.People.Exists(f => Math.Abs(f.X - Px) + Math.Abs(f.Z - Pz) < 1.4))) { Plan.Clear(); K = 0; Next(); if (near) this.Beep(2600, .05, .01, "sine", 2300); }
            U += dt;
            double e = Math.Min(1, U / Dur), pitch = Math.PI / 2, rot = A, roll = 0, lift = 0; bool wingOn = false; double wing = 0;
            if (St == "in")
            {
                double k = TerraMath.SStep(0, 1, e);
                X = Sx + (Tx - Sx) * k; Z = Sz + (Tz - Sz) * k; Y = Sy + (Ty - Sy) * k + Math.Sin(Math.PI * k) * .25;
                double fa = Math.Atan2(Tx - Sx, Tz - Sz), f = TerraMath.SStep(.72, 1, e);
                rot = f > 0 ? fa + (((A - fa + Math.PI) % (2 * Math.PI) + 2 * Math.PI) % (2 * Math.PI) - Math.PI) * f : fa; pitch = Math.PI / 2 * f;
                if (e < .97) { wingOn = true; wing = m != 0 ? Math.Sin(U * 44) * .8 + .2 : .4; }
                if (e >= 1) { X = Tx; Y = Ty; Z = Tz; Next(); }
            }
            else if (St == "hop")
            {
                double k = TerraMath.SStep(0, .42, e);
                A = A0 + (A1 - A0) * k; H = H0 + (H1 - H0) * k; lift = Math.Sin(Math.PI * Math.Min(1, e / .42)) * .012; rot = A;
                roll = e > .5 ? Math.Sin((e - .5) * 2 * Math.PI) * .25 * m : 0;
                if (e >= 1) Next();
            }
            else if (St == "look")
            {
                double up = TerraMath.SStep(0, .2, e) * (1 - TerraMath.SStep(.85, 1, e));
                pitch = Math.PI / 2 - .8 * up; roll = Math.Sin(e * Math.PI * 2) * .2 * m;
                if (Ph == 0 && e >= .25)
                {
                    Ph = 1; Call(near);
                    if (near && !Said) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(NUT_T, 3.2f); }
                }
                if (e >= 1) Next();
            }
            else if (St == "wedge") { pitch = Math.PI / 2 + .3 * TerraMath.SStep(.15, .6, e); if (e >= 1) Next(); }
            else if (St == "hammer")
            {
                double ph = U * 6, hit = Math.Max(0, Math.Sin(ph * 2 * Math.PI));
                pitch = Math.PI / 2 + .12 + (m != 0 ? .3 * hit : .15);
                if (Math.Floor(ph) > Ph - 1 && ph >= Ph + .25)
                {
                    Ph++; Hits++; if (near) this.Beep(950, .02, .008, "square", 650);
                    if (Hits % 2 != 0 && Sp != null && Fl.Count < NFL)
                    {
                        var fl = new Flake { X = Sp[0], Y = Sp[1], Z = Sp[2] };
                        fl.Vx = Math.Sin(A + (Rand() - .5)) * .35; fl.Vy = .25 + Rand() * .2; fl.Vz = Math.Cos(A + (Rand() - .5)) * .35; fl.T = 0; fl.R = Rand() * 6;
                        Fl.Add(fl);
                    }
                }
                if (e >= 1) { Seed = 0; Sp = null; Next(); }
            }
            else if (St == "out")
            {
                double k = TerraMath.SStep(0, 1, e);
                X = Sx + (Tx - Sx) * k; Z = Sz + (Tz - Sz) * k; Y = Sy + (Ty - Sy) * (k * k);
                rot = Math.Atan2(Tx - Sx, Tz - Sz); pitch = Math.PI / 2 * (1 - TerraMath.SStep(0, .15, e)) - .2 * TerraMath.SStep(.15, .3, e);
                wingOn = true; wing = m != 0 ? Math.Sin(U * 44) * .8 + .2 : .4;
                if (e >= 1) { On = false; St = "off"; Hide(); return; }
            }
            if (St != "in" && St != "out") { var p = At(A, H); X = p[0] + Math.Sin(A) * lift; Y = p[1]; Z = p[2] + Math.Cos(A) * lift; }
            // draw
            double ox = X, oz = Z; land.Boles?.Cling(C, S, Y - Base, Rad(Y - Base), Px, Pz, ref ox, ref oz); double bx = ox + TerraMath.Wdx(Px, Pz), bz = oz + TerraMath.Wdz(Px, Pz);
            Shown = true; BodyAt[0] = bx; BodyAt[1] = Y; BodyAt[2] = bz; BodyAt[3] = pitch; BodyAt[4] = rot; BodyAt[5] = roll;
            WingOn = wingOn; WingA = wing;
            // the beak's tip (0, .029, .083) through the bird's matrix (three.js YXZ: turn, pitch, roll; then the size)
            double ca = Math.Cos(pitch), sa = Math.Sin(pitch), cc = Math.Cos(rot), sd = Math.Sin(rot), ce = Math.Cos(roll), sf = Math.Sin(roll);
            double m4 = (sd * ce) * sa - cc * sf, m8 = ca * sd, m5 = ca * ce, m9 = -sa, m6 = sd * sf + (cc * ce) * sa, m10 = ca * cc;
            double vy = .029 * SC, vz = .083 * SC;
            double[] V = { m4 * vy + m8 * vz + bx, m5 * vy + m9 * vz + Y, m6 * vy + m10 * vz + bz };
            if (St == "wedge" && e >= 1 && Sp == null) Sp = V;
            if (St == "hammer" && Sp == null) Sp = V;
            SeedShown = Seed != 0;
            if (SeedShown) { var q = Sp ?? V; SeedAt[0] = q[0]; SeedAt[1] = q[1]; SeedAt[2] = q[2]; SeedAt[3] = A + 1.3; }
            int n = 0;
            for (int q = Fl.Count - 1; q >= 0; q--)
            {
                var f = Fl[q]; f.T += dt; f.Vy -= 2.2 * dt; f.X += f.Vx * dt; f.Y += f.Vy * dt; f.Z += f.Vz * dt; f.R += dt * 9;
                if (f.T > 1.1 || f.Y < Base) { Fl.RemoveAt(q); continue; }
                var o = FlakeAt[n++]; o[0] = f.X; o[1] = f.Y; o[2] = f.Z; o[3] = f.R;
            }
            NFlakes = n;
        }
    }
}
