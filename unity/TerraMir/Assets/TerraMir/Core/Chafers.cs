// The cockchafers (step U241), the prototype's updateChafer158, looks and sound only: early in summer (the first .15) at dusk (eve
// over .2), on the meadow look, no rain or storm over .25, the camera within 40. The cool-down runs only while they may: 25 s in
// (then a try every 15 s; 80 to 130 s after a swarm). A grown tree within 6 of the view, its crown on the screen and no tree in the
// next cell toward the camera; trees with a tree two cells toward the camera or more than five round them score worse; one of the
// best three. Six to eight beetles fly in from three tree sizes away and loop round the crown (.62 to .87 of its size out, .62 to
// 1.22 up), each easing toward its moving mark; now and then one settles on the crown (up to three at a time) for 1.5 to 4 s with
// folded wings. After 45 to 70 s, or when the dusk, the season or the tree goes, all fly off outward and are gone in 5 s. Body
// nose up .55 in flight; the wings are pale see-through plates beating fast. A low buzz near the view; the chronicle and a message
// once they have circled 3 s near it.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public sealed class Chafers : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U635
        public const string CHRON = "chafer1";      // «В весенних сумерках впервые загудели майские жуки»
        public const string BUZZ_T = "Над деревом с гудением кружат майские жуки";
        public const int N = 8;                     // ZH_N
        public const double SC = 2.4;               // ZH_SC
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // late spring or the first .15 of summer, the meadow look, no winter
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // one of zhs: St 0 circling, 1 settled, 2 flying off
        public sealed class Beetle { public double A, W, R0, Y0, Ph, T, Rt, Lx, Ly, Lz, X, Y, Z, Yaw, P, Fp, Gone; public int St; }

        // ZH
        public bool On, Said;
        public string St = "off", Why = "";
        public double Cool = 25, X, Z, Gy, S = 1, U, Life, Bz;
        public int C = -1, Runs, Tones;
        public readonly List<Beetle> B = new List<Beetle>();
        // drawn: NBodies beetles at BodyAt [x, y, z (warped by the tree's place), turn, nose up], size SC; NWings wings, each on the
        // body WingOf, the side WingSd (1 right, -1 left: mirrored), beating WingFl about z
        public int NBodies, NWings;
        public readonly double[][] BodyAt = new double[N][];
        public readonly int[] WingOf = new int[2 * N], WingSd = new int[2 * N];
        public readonly double[] WingFl = new double[2 * N];
        readonly LandShape land; readonly Lands lands; readonly Squirrels sqs;

        public Chafers(LandShape land, Lands lands, Squirrels sqs, int seed = 158)
        {
            this.land = land; this.lands = lands; this.sqs = sqs;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) BodyAt[k] = new double[5];
        }

        // zhWant()
        bool Want()
        {
            double eve = Eve != null ? Eve() : 0;
            return Season() && eve > .2 && !((WetK != null ? WetK() : 0) > .25) && CamDist() < 40;
        }

        // brTreeN(c): trees round the cell
        int TreeN(int c)
        {
            int i = c % land.W, j = c / land.W, n = 0;
            for (int y = j - 1; y <= j + 1; y++)
                for (int x = i - 1; x <= i + 1; x++)
                    if ((x != i || y != j) && land.Inb(x, y) && land.Obj[land.Idx(x, y)] == Flora.T_TREE) n++;
            return n;
        }

        sealed class Pick { public int C; public double[] P; public bool Ok; public double K; }

        // zhStart(any)
        public bool Start(bool any)
        {
            Why = "";
            if (On) { Why = "busy"; return false; }
            if (!any && !Want()) return false;
            double px = CamPX(), pz = CamPZ(), cx = CamX(), cz = CamZ();
            var L = sqs.Trees((int)Math.Floor(cx), (int)Math.Floor(cz), 6).Select(c =>
            {
                var p = sqs.TrunkAt(c); double dx = px - p[0], dz = pz - p[1], d = TerraMath.JsHypot(dx, dz);
                if (d == 0) d = 1;
                int n1 = Guide.CellAt(land, p[0] + dx / d * 1.1, p[1] + dz / d * 1.1), n2 = Guide.CellAt(land, p[0] + dx / d * 2.1, p[1] + dz / d * 2.1);
                var v = Project(p[0] + TerraMath.Wdx(p[0], p[1]), land.CurY[c] + .9 * p[2], p[1] + TerraMath.Wdz(p[0], p[1]));
                return new Pick
                {
                    C = c, P = p, Ok = Math.Abs(v[0]) < .75 && v[1] > -.6 && v[1] < .75 && v[2] < 1 && land.Obj[n1] != Flora.T_TREE,
                    K = TerraMath.JsHypot(p[0] - cx, p[1] - cz) + (land.Obj[n2] == Flora.T_TREE ? 3 : 0) + (TreeN(c) > 5 ? 2 : 0)
                };
            }).Where(o => o.Ok).OrderBy(o => o.K).ToList();   // a stable sort, as the page's
            if (L.Count == 0) { Why = "notree"; return false; }
            var pk = L[(int)Math.Floor(Rand() * Math.Min(3, L.Count))];
            On = true; St = "fly"; C = pk.C; X = pk.P[0]; Z = pk.P[1]; Gy = land.CurY[pk.C]; S = pk.P[2]; U = 0; Life = 45 + Rand() * 25; Said = false; Bz = .5;
            Runs++; B.Clear();
            int n = 6 + (int)Math.Floor(Rand() * 3);
            for (int k = 0; k < n; k++)
            {
                double a = Rand() * 6.28, ia = a + (Rand() - .5);
                var q = new Beetle { A = a };
                q.W = (.8 + Rand() * .8) * (Rand() < .5 ? -1 : 1); q.R0 = .62 + Rand() * .25; q.Y0 = .62 + Rand() * .6; q.Ph = Rand() * 6.28; q.St = 0; q.T = 3 + Rand() * 8;
                q.X = X + Math.Sin(ia) * 3 * S; q.Y = Gy + (1.6 + Rand()) * S; q.Z = Z + Math.Cos(ia) * 3 * S; q.Yaw = ia + Math.PI; q.P = .55; q.Fp = Rand() * 6.28;
                B.Add(q);
            }
            return true;
        }

        // zhOut()
        void Out() { St = "out"; foreach (var q in B) { q.St = 2; q.Gone = 0; } }

        // updateChafer158(dt, t)
        public void Update(double dt, double t)
        {
            if (!On)
            {
                NBodies = NWings = 0;
                if (Want() && (Cool -= dt) <= 0) Cool = Start(false) ? 80 + Rand() * 50 : 15;
                return;
            }
            U += dt;
            if (St == "fly" && (U > Life || !Want() || land.Obj[C] != Flora.T_TREE || lands.Hidden(C))) Out();
            double s = S, ox = TerraMath.Wdx(X, Z), oz = TerraMath.Wdz(X, Z), m = Math.Min(1, dt * 2.2), rm = ReducedMotion ? .3 : 1;
            int n = 0, w = 0, landed = 0;
            foreach (var q in B) if (q.St == 1) landed++;
            for (int i = B.Count - 1; i >= 0; i--)
            {
                var q = B[i]; double tx, ty, tz;
                if (q.St == 0)
                {
                    q.A += q.W * dt * rm;
                    double r = (q.R0 + .08 * Math.Sin(U * 1.7 + q.Ph)) * s;
                    tx = X + Math.Sin(q.A) * r; tz = Z + Math.Cos(q.A) * r; ty = Gy + (q.Y0 + .12 * Math.Sin(U * 2.3 + q.Ph * 1.3)) * s;
                    if ((q.T -= dt) <= 0)
                    {
                        if (landed < 3 && St == "fly" && Rand() < .6)
                        {
                            q.St = 1; landed++; q.Rt = 1.5 + Rand() * 2.5; q.Lx = X + Math.Sin(q.A) * .5 * s; q.Lz = Z + Math.Cos(q.A) * .5 * s; q.Ly = Gy + (.72 + Rand() * .25) * s;
                        }
                        else q.T = 2 + Rand() * 4;
                    }
                }
                else if (q.St == 1)
                {
                    tx = q.Lx; ty = q.Ly; tz = q.Lz;
                    if ((q.Rt -= dt) <= 0) { q.St = 0; q.T = 5 + Rand() * 7; if (Rand() < .3) q.W = -q.W; }
                }
                else
                {
                    q.Gone += dt; tx = q.X + Math.Sin(q.A) * .6; tz = q.Z + Math.Cos(q.A) * .6; ty = q.Y + .25;
                    if (q.Gone > 5) { B.RemoveAt(i); continue; }
                }
                double k = q.St == 1 ? Math.Min(1, dt * 3) : m, dx = (tx - q.X) * k, dz = (tz - q.Z) * k;
                q.X += dx; q.Y += (ty - q.Y) * k; q.Z += dz;
                if (q.St != 1 && TerraMath.JsHypot(dx, dz) > .004 * dt * 60)
                {
                    double da = Math.Atan2(dx, dz) - q.Yaw; da = Math.Atan2(Math.Sin(da), Math.Cos(da)); q.Yaw += da * Math.Min(1, dt * 8);
                }
                q.P += ((q.St == 1 ? 0 : .55) - q.P) * Math.Min(1, dt * 5);
                var o = BodyAt[n];
                o[0] = q.X + ox; o[1] = q.Y; o[2] = q.Z + oz; o[3] = q.Yaw; o[4] = q.P;
                if (q.St != 1)
                {
                    q.Fp += dt * 47 * rm;
                    double fl = .25 + Math.Sin(q.Fp) * .75;
                    for (int sd = 1; sd >= -1; sd -= 2) { WingOf[w] = n; WingSd[w] = sd; WingFl[w] = fl; w++; }
                }
                n++;
            }
            if (B.Count == 0) { On = false; St = "off"; NBodies = NWings = 0; return; }
            NBodies = n; NWings = w;
            bool near = TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14 && CamDist() < 38;
            if (near && St == "fly" && !Said && U > 3) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(BUZZ_T, 3.2f); }
            if (near && (Bz -= dt) <= 0)
            {
                Bz = 1.2 + Rand() * 1.6; double f = 100 + Rand() * 45; Tones += 2;   // the buzz: a low sawtooth and its overtone
                this.Beep(f, .8 + Rand() * .6, .004, "sawtooth", f * (.85 + Rand() * .3)); this.Beep(f * 2, .6, .0015, "triangle", f * 2 * (.9 + Rand() * .2), .05);
            }
        }
    }
}
