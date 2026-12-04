// A sea cucumber with a pearlfish lodger on the atoll lagoon's floor (step U411), the prototype's updateGlt535 (GLT, gltFree, gltSite,
// gltOut): each new set of reef cells or of parrotfish corals, a lagoon point on a .25 grid and one of 8 headings giving a 1.2 strip
// whose points every .1 are free (the jellyfish's floor with no coral within .15, .35 from the other lagoon scenes, .4 from the
// lobsters' corals, .3 from the eagle ray's dig points); the least hash + 2 |the middle's depth - .4| + 1 near another scene wins. The
// cucumber crawls .025 a second along the strip with a body wave, turns round at each end (4 s) and leaves a sand cast every 5–8 s (8
// at most, fading after 60 s). Every 15–25 s (or Out()) the pearlfish slides out of its rear end (1.5 s), swims loops .1–.25 round it
// (6–8 s), comes back and slides in tail first (2 s). Shown with the reef; fades. The chronicle and a message on the first slide-in
// near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class SeaCucumber
    {
        public const string CHRON = "glt535";       // «В лагуне атолла маленькая рыбка-жемчужница вернулась домой — задом наперёд заползла в голотурию»
        public const string SEEN_T = "Рыбка вернулась в свой домик!";
        public const double SIZE = 2.6;             // GLT_S
        public const int NC = 8;                    // sand casts at most
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.gltHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Crawl, Turn }
        public enum Swim { In, Out, Loop, Home, Enter }   // the pearlfish: in, sliding out, swimming loops, coming back, sliding in
        public sealed class Cast { public double X, Z, A, R; }
        // the pearlfish: what it does, its clock to come out, its clock, where it is, its heading, its angle and radius round the
        // cucumber, how long it swims
        public sealed class Pearlfish { public Swim St = Swim.In; public double T = 12, U, X, Y, Z, H, A, R = .15, Dur; }

        // GLT
        public double K, Len = 1.2, S, Dir = 1, H, H0, X, Y, Z, U, Ct = 5, MaxF, MinWet = 9, Tt;
        public double[] Pa = { 0, 0 }, Pb = { 0, 0 };   // the strip's two ends (GLT.a, GLT.b)
        public int Sites, Outs, Ins, Turns, Casts;
        public bool Init, Said;
        public Doing St = Doing.Crawl;
        public List<Cast> C = new List<Cast>();
        public Pearlfish F = new Pearlfish();
        public int[] Why;                           // GLT.why: grid points, free, strips (null until searched)
        // drawn while Shown: the cucumber at BodyM, with FishShown the pearlfish at FishM, the casts at CastM (the three.js matrices, 16
        // numbers column by column)
        public bool Shown, FishShown;
        public int NCast;
        public readonly double[] BodyM = new double[16], FishM = new double[16];
        public readonly double[][] CastM = new double[NC][];
        object seen, cref;                          // GLT.ref (the reef's cells), GLT.cref (the parrotfish's corals)
        readonly LandShape land; readonly CoralReef reef; readonly ReefShark shark; readonly Parrotfish prf; readonly Cassiopea csp; readonly SpinyLobsters lng; readonly EagleRay aet;

        public SeaCucumber(LandShape land, CoralReef reef, ReefShark shark, Parrotfish prf, Cassiopea csp, SpinyLobsters lng, EagleRay aet, int seed = 535)
        {
            this.land = land; this.reef = reef; this.shark = shark; this.prf = prf; this.csp = csp; this.lng = lng; this.aet = aet;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < NC; k++) CastM[k] = new double[16];
        }

        static void Set(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0; e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }

        // compose(position, the quaternion of Euler (0, ey, 0, 'YZX'), (sx, sy, sz)) into e
        static void Compose(double[] e, double px, double py, double pz, double ey, double sx, double sy, double sz)
        {
            double c1 = Math.Cos(0 / 2.0), c2 = Math.Cos(ey / 2), c3 = Math.Cos(0 / 2.0), s1 = Math.Sin(0 / 2.0), s2 = Math.Sin(ey / 2), s3 = Math.Sin(0 / 2.0);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 + s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 - s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(e, (1 - (yy + zz)) * sx, (xy + wz) * sx, (xz - wy) * sx, (xy - wz) * sy, (1 - (xx + zz)) * sy, (yz + wx) * sy, (xz + wy) * sz, (yz - wx) * sz, (1 - (xx + yy)) * sz, px, py, pz);
        }

        // gltFree(x, z)
        public bool Free(double x, double z)
        {
            if (!csp.Free(x, z, .15) || !lng.Far(x, z, .35)) return false;
            if (lng.Init) foreach (var c in lng.C) if (TerraMath.JsHypot(c.X - x, c.Z - z) < .4) return false;
            if (aet.Init) foreach (var p in aet.Sd) if (TerraMath.JsHypot(p[0] - x, p[1] - z) < .3) return false;
            return true;
        }

        // gltSite(): false with no place («Нет песка для голотурии»)
        public bool Site()
        {
            Sites++;
            Why = new int[3];
            bool found = false; double bs = 1e9, bh = 0; double[] ba = null, bb = null;
            foreach (int c in reef.Cells)
            {
                int i = c % land.W, j = (int)Math.Floor((double)c / land.W);
                for (int b = 0; b < 4; b++)
                    for (int a = 0; a < 4; a++)
                    {
                        double x = i + .125 + a * .25, z = j + .125 + b * .25;
                        Why[0]++;
                        if (!Free(x, z)) continue;
                        Why[1]++;
                        for (int q = 0; q < 8; q++)
                        {
                            double h = q * .7854, ux = Math.Cos(h), uz = Math.Sin(h); bool ok = true;
                            for (double r = .1; r <= 1.2 + 1e-6 && ok; r += .1) if (!Free(x + ux * r, z + uz * r)) ok = false;
                            if (!ok) continue;
                            Why[2]++;
                            double ex = x + ux * .6, ez = z + uz * .6;
                            double sc = TerraMath.Hash(x * 1.7 + q, z * .9) + 2 * Math.Abs(LandShape.WATER - land.SampleY(ex, ez) - .4) + (lng.Far(ex, ez, .7) ? 0 : 1);
                            if (sc < bs) { bs = sc; found = true; ba = new[] { x, z }; bb = new[] { x + ux * 1.2, z + uz * 1.2 }; bh = h; }
                        }
                    }
            }
            if (!found) { Init = false; return false; }
            Pa = ba; Pb = bb; H = bh; S = .3; Dir = 1; St = Doing.Crawl; Ct = 4; C = new List<Cast>();
            F.St = Swim.In; F.T = 10 + Rand() * 5;
            Init = true;
            return true;
        }

        public bool Ok() => Init && reef.Ok();   // gltOk

        // gltRear(): the cucumber's rear end [x, y, z]
        double[] Rear() => new[] { X - Math.Cos(H) * .058 * SIZE, Y + .016 * SIZE, Z - Math.Sin(H) * .058 * SIZE };

        // gltOut() (G.gltOut): false with no cucumber («Нет голотурии») or when the pearlfish is already out («Жемчужница уже снаружи»)
        public bool Out()
        {
            if (!Init) return false;
            if (F.St != Swim.In) return false;
            F.St = Swim.Out; F.U = 0; Outs++;
            return true;
        }

        void Hide() { Shown = false; FishShown = false; NCast = 0; }

        // updateGlt535(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            var pc = prf != null ? prf.C : null;
            if (!ReferenceEquals(reef.Cells, seen) || !ReferenceEquals(pc, cref))
            {
                bool moved = !ReferenceEquals(reef.Cells, seen); seen = reef.Cells; cref = pc;
                if (reef.Cells.Count == 0) Init = false;
                else if (!Init || !moved || !shark.In(Pa[0], Pa[1])) Site();
            }
            bool on = Ok(); K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double sz = SIZE * K;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                if (St == Doing.Crawl)
                {
                    S += Dir * .025 * d;
                    if (S >= Len - .05 || S <= .05) { S = Math.Max(.05, Math.Min(Len - .05, S)); St = Doing.Turn; U = 0; H0 = H; Turns++; }
                    if ((Ct -= d) <= 0)
                    {
                        Ct = 5 + Rand() * 3; var r0 = Rear();
                        if (C.Count >= NC) C.RemoveAt(0);
                        C.Add(new Cast { X = r0[0] - Math.Cos(H) * .02, Z = r0[2] - Math.Sin(H) * .02, A = 0, R = Rand() * 3 });
                        Casts++;
                    }
                }
                else
                {
                    U += d; H = H0 + Math.PI * Math.Min(1, U / 4);
                    if (U >= 4) { St = Doing.Crawl; Dir = -Dir; }
                }
                double f = S / Len; X = Pa[0] + (Pb[0] - Pa[0]) * f; Z = Pa[1] + (Pb[1] - Pa[1]) * f; Y = land.SampleY(X, Z);
                foreach (var c in C) c.A += d;
                C.RemoveAll(c => !(c.A < 60));
                var R = Rear(); double bh = H + Math.PI;
                if (F.St == Swim.In)
                {
                    F.X = R[0]; F.Y = R[1]; F.Z = R[2]; F.H = bh;
                    if ((F.T -= d) <= 0) { F.T = 15 + Rand() * 10; Out(); }
                }
                else if (F.St == Swim.Out)
                {
                    F.U += d; double e = Math.Min(1, F.U / 1.5) * .06;
                    F.X = R[0] + Math.Cos(bh) * e; F.Z = R[2] + Math.Sin(bh) * e; F.Y = R[1]; F.H = bh;
                    if (F.U >= 1.5) { F.St = Swim.Loop; F.U = 0; F.A = Math.Atan2(F.Z - Z, F.X - X); F.R = TerraMath.JsHypot(F.X - X, F.Z - Z); F.Dur = 6 + Rand() * 2; }
                }
                else if (F.St == Swim.Loop)
                {
                    F.U += d; F.R += ((.12 + .08 * Math.Sin(F.U * .9)) - F.R) * Math.Min(1, d * 1.5); F.A += .9 * d;
                    double tx = X + Math.Cos(F.A) * F.R, tz = Z + Math.Sin(F.A) * F.R, ty = Y + .05 + .03 * Math.Sin(F.U * 1.3);
                    F.H = Math.Atan2(tz - F.Z, tx - F.X); F.X = tx; F.Z = tz; F.Y = Math.Min(LandShape.WATER - .04, ty);
                    MaxF = Math.Max(MaxF, TerraMath.JsHypot(F.X - X, F.Z - Z));
                    if (F.U >= F.Dur) { F.St = Swim.Home; F.U = 0; }
                }
                else if (F.St == Swim.Home)
                {
                    double tx = R[0] + Math.Cos(bh) * .07, tz = R[2] + Math.Sin(bh) * .07, dx = tx - F.X, dz = tz - F.Z, dy = R[1] - F.Y, L = TerraMath.JsHypot(dx, dz, dy);
                    if (L > .01)
                    {
                        double v = Math.Min(L, .25 * d); F.X += dx / L * v; F.Z += dz / L * v; F.Y += dy / L * v;
                        double dh = Math.Atan2(dz, dx) - F.H; F.H += Math.Atan2(Math.Sin(dh), Math.Cos(dh)) * Math.Min(1, d * 6);
                    }
                    else { F.St = Swim.Enter; F.U = 0; }
                }
                else
                {
                    F.U += d; double dh = bh - F.H; F.H += Math.Atan2(Math.Sin(dh), Math.Cos(dh)) * Math.Min(1, d * 8);
                    double e = .07 * (1 - Math.Min(1, F.U / 2)); F.X = R[0] + Math.Cos(bh) * e; F.Z = R[2] + Math.Sin(bh) * e; F.Y = R[1];
                    if (F.U >= 2)
                    {
                        F.St = Swim.In; Ins++;
                        if (!Said && near)
                        {
                            Said = true;
                            if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                        }
                    }
                }
                MinWet = Math.Min(MinWet, LandShape.WATER - Y - .04);
            }
            double wv = St == Doing.Crawl ? Math.Sin(Tt * 1.6) : 0;
            Compose(BodyM, X, Y, Z, -H, sz * (1 + .06 * wv), sz * (1 - .05 * wv), sz);
            if (F.St != Swim.In)
            {
                double vis = F.St == Swim.Out ? Math.Min(1, F.U / .5) : F.St == Swim.Enter ? Math.Max(.2, 1 - F.U / 2) : 1, fs = sz * vis, w = Math.Sin(Tt * 12) * .25;
                Compose(FishM, F.X, F.Y, F.Z, -F.H + (F.St == Swim.Loop || F.St == Swim.Home ? w : 0), fs, fs, fs);
                FishShown = true;
            }
            else FishShown = false;
            int n = 0;
            foreach (var c in C)
            {
                double g = K * SIZE * .5 * Math.Min(1, c.A / 1) * (c.A > 50 ? Math.Max(0, (60 - c.A) / 10) : 1);
                Compose(CastM[n++], c.X, land.SampleY(c.X, c.Z) + .004, c.Z, c.R, g, g, g);
            }
            NCast = n;
            Shown = true;
        }
    }
}
