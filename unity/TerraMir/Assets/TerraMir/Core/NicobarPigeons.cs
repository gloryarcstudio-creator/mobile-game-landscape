// Nicobar pigeons under an atoll tree (step U395), the prototype's updateNpg518 (NPG, npgSite, npgOk, npgLine, npgFree, npgFly):
// every 8 s while they are on the ground and unset or their tree went, a grown tree of the atoll 2 from the white terns' and the
// lorikeets' trees, the coconut crab's palm and crevice, the flying foxes' camp, the tropicbirds, the ghost crabs, the hatchlings,
// the mudskippers, the turnstones and the fiddler crabs (SKR; the prototype's note says the sea krait); ground points on a .25 grid
// .45–1.3 from the trunk that are free atoll ground, dry and within .15 of the trunk foot's height, at least 8; the most points wins
// (with a little hash). Three pigeons walk .15/s to free points under .9 away along a straight line of free ground, nodding, and
// peck 1–3 s. Every 25–40 s (or on Fly()) they clatter up onto the crown top (1 s arcs), sit there 6–10 s looking about and glide
// down one by one (1.2 s) to free points. Shown when the view is within 30 and 14 of the tree; fades. The chronicle and a message
// on the first fly-up seen near.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class NicobarPigeons
    {
        public const string CHRON = "npg518";       // «Под деревом на Коралловом атолле кормились никобарские голуби…»
        public const string SEEN_T = "Никобарские голуби взлетели на дерево!";
        public const double SIZE = 1.6;             // NPG_S
        public const int N = 3;
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.npgHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Phase { Ground, Up, Tree, Down }
        public enum Doing { Peck, Walk, Fly, Glide, Perch, Wait }
        public sealed class Pigeon
        {
            public int Q; public Doing St;
            public double X, Y, Z, H, T, Tx, Tz, Hd, Nod, Fl, U, Dl; public double[] Fr, To;
        }

        // NPG
        public double K, Chk, X, Z, Y0, T = 30, U, MaxOff, MinUp = 9, Tt;
        public int Sites, C = -1, Flights, Downs, Pecks, Walks, Off;
        public bool Init, Said;
        public Phase St = Phase.Ground;
        public List<double[]> P = new List<double[]>();   // the ground points [x, z]
        public List<Pigeon> A = new List<Pigeon>();
        public readonly int[] Why = new int[3];     // NPG.why: trees, far from the others, with points enough
        // drawn while Shown: the three.js matrices (16 numbers, column by column) of the NBird bodies and heads and the NWing wings
        public bool Shown;
        public int NBird, NWing;
        public readonly double[][] BodyM = new double[N][], HeadM = new double[N][], WingM = new double[N * 2][];
        readonly double[] m = new double[16], x4 = new double[16];
        readonly LandShape land; readonly Lands lands; readonly WhiteTerns wtn; readonly Lorikeets lrk; readonly CoconutCrab kkr; readonly FlyingFoxes fbt;
        readonly Tropicbirds ftn; readonly GhostCrabs ghc; readonly Hatchlings htc; readonly Mudskippers mdk; readonly Turnstones kms; readonly FiddlerCrabs skr;

        public NicobarPigeons(LandShape land, Lands lands, WhiteTerns wtn, Lorikeets lrk, CoconutCrab kkr, FlyingFoxes fbt, Tropicbirds ftn, GhostCrabs ghc,
            Hatchlings htc, Mudskippers mdk, Turnstones kms, FiddlerCrabs skr, int seed = 518)
        {
            this.land = land; this.lands = lands; this.wtn = wtn; this.lrk = lrk; this.kkr = kkr; this.fbt = fbt; this.ftn = ftn; this.ghc = ghc;
            this.htc = htc; this.mdk = mdk; this.kms = kms; this.skr = skr;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { BodyM[k] = new double[16]; HeadM[k] = new double[16]; }
            for (int k = 0; k < WingM.Length; k++) WingM[k] = new double[16];
        }

        // three.js's Matrix4.multiply (a = a · b), column by column
        static void Mul(double[] a, double[] b)
        {
            var c = (double[])a.Clone();
            for (int j = 0; j < 4; j++)
                for (int r = 0; r < 4; r++)
                    a[j * 4 + r] = c[r] * b[j * 4] + c[4 + r] * b[j * 4 + 1] + c[8 + r] * b[j * 4 + 2] + c[12 + r] * b[j * 4 + 3];
        }

        static void Set(double[] e, double a0, double a1, double a2, double a4, double a5, double a6, double a8, double a9, double a10, double a12, double a13, double a14)
        {
            e[0] = a0; e[1] = a1; e[2] = a2; e[3] = 0; e[4] = a4; e[5] = a5; e[6] = a6; e[7] = 0; e[8] = a8; e[9] = a9; e[10] = a10; e[11] = 0; e[12] = a12; e[13] = a13; e[14] = a14; e[15] = 1;
        }
        void Move(double x, double y, double z) { Set(x4, 1, 0, 0, 0, 1, 0, 0, 0, 1, x, y, z); Mul(m, x4); }
        void TurnX(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, 1, 0, 0, 0, c, s, 0, -s, c, 0, 0, 0); Mul(m, x4); }
        void TurnZ(double a) { double c = Math.Cos(a), s = Math.Sin(a); Set(x4, c, s, 0, -s, c, 0, 0, 0, 1, 0, 0, 0); Mul(m, x4); }

        // compose(position, the quaternion of Euler (ex, ey, ez, 'YZX'), (s, s, s)) into m
        void Compose(double px, double py, double pz, double ex, double ey, double ez, double s)
        {
            double c1 = Math.Cos(ex / 2), c2 = Math.Cos(ey / 2), c3 = Math.Cos(ez / 2), s1 = Math.Sin(ex / 2), s2 = Math.Sin(ey / 2), s3 = Math.Sin(ez / 2);
            double qx = s1 * c2 * c3 + c1 * s2 * s3, qy = c1 * s2 * c3 + s1 * c2 * s3, qz = c1 * c2 * s3 - s1 * s2 * c3, qw = c1 * c2 * c3 - s1 * s2 * s3;
            double x2 = qx + qx, y2 = qy + qy, z2 = qz + qz, xx = qx * x2, xy = qx * y2, xz = qx * z2, yy = qy * y2, yz = qy * z2, zz = qz * z2, wx = qw * x2, wy = qw * y2, wz = qw * z2;
            Set(m, (1 - (yy + zz)) * s, (xy + wz) * s, (xz - wy) * s, (xy - wz) * s, (1 - (xx + zz)) * s, (yz + wx) * s, (xz + wy) * s, (yz - wx) * s, (1 - (xx + yy)) * s, px, py, pz);
        }

        // npgSite(): false with no tree («Нет дерева для никобарских голубей»)
        public bool Site()
        {
            Sites++;
            Array.Clear(Why, 0, Why.Length);
            var F = new List<double[]>();
            if (wtn.Init) F.Add(new[] { wtn.X, wtn.Z });
            if (lrk.Init) F.Add(new[] { lrk.X, lrk.Z });
            if (kkr.Init) { F.Add(new[] { kkr.P[0], kkr.P[1] }); F.Add(new[] { kkr.B[0], kkr.B[1] }); }
            if (fbt.Init) F.Add(new[] { fbt.C.X, fbt.C.Z });
            if (ftn.Init) F.Add(new[] { ftn.X, ftn.Z });
            if (ghc.Init) F.Add(new[] { ghc.X, ghc.Z });
            if (htc.Init) F.Add(new[] { htc.X, htc.Z });
            if (mdk.Init) F.Add(new[] { mdk.X, mdk.Z });
            if (kms.Init) F.Add(new[] { kms.X, kms.Z });
            if (skr.Init) F.Add(new[] { skr.X, skr.Z });
            int best = -1; double bs = 1e9, bx = 0, bz = 0, by0 = 0; List<double[]> bP = null;
            for (int c = 0; c < land.N; c++)
            {
                if (!wtn.TreeOk(c)) continue;
                Why[0]++;
                var tr = wtn.TrunkAt(c);
                bool near = false;
                foreach (var p in F) if (TerraMath.JsHypot(p[0] - tr[0], p[1] - tr[1]) < 2) { near = true; break; }
                if (near) continue;
                Why[1]++;
                double y0 = land.Underfoot(tr[0], tr[1]);
                var Pc = new List<double[]>();
                for (double a = -1.25; a <= 1.26; a += .25)
                    for (double b = -1.25; b <= 1.26; b += .25)
                    {
                        double x = tr[0] + a, z = tr[1] + b, r = TerraMath.JsHypot(a, b);
                        if (r < .45 || r > 1.3 || !ftn.Good(x, z)) continue;
                        double y = land.Underfoot(x, z);
                        if (y < LandShape.WATER + .06 || Math.Abs(y - y0) > .15) continue;
                        Pc.Add(new[] { x, z });
                    }
                if (Pc.Count < 8) continue;
                Why[2]++;
                double sc = -Pc.Count + TerraMath.Hash(c * .29, c * .53) * 3;
                if (sc < bs) { bs = sc; best = c; bx = tr[0]; bz = tr[1]; by0 = y0; bP = Pc; }
            }
            if (best < 0) { Init = false; return false; }
            C = best; X = bx; Z = bz; Y0 = by0; P = bP;
            St = Phase.Ground; T = 25 + Rand() * 15;
            A = new List<Pigeon>();
            for (int q = 0; q < N; q++)
            {
                var p = P[(q * 5) % P.Count];
                A.Add(new Pigeon { Q = q, X = p[0], Y = land.Underfoot(p[0], p[1]), Z = p[1], H = q * 2.1, St = Doing.Peck, T = 1 + q, Tx = p[0], Tz = p[1] });
            }
            Init = true;
            return true;
        }

        // npgOk()
        public bool Ok() => Init && lands.LandOpen(8) && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;

        // npgLine(x0, z0, x1, z1): free atoll ground all along, .04 to either side too
        bool Line(double x0, double z0, double x1, double z1)
        {
            double L = TerraMath.JsHypot(x1 - x0, z1 - z0); if (L == 0) L = 1;   // ||1
            double n = Math.Ceiling(L / .03), nx = -(z1 - z0) / L * .04, nz = (x1 - x0) / L * .04;
            for (int q = 1; q <= n; q++)
            {
                double u = q / n, x = x0 + (x1 - x0) * u, z = z0 + (z1 - z0) * u;
                if (!ftn.Good(x, z) || !ftn.Good(x + nx, z + nz) || !ftn.Good(x - nx, z - nz)) return false;
            }
            return true;
        }

        // npgFree(A, air): a point no other pigeon is going to (and, on foot, under .9 away along free ground), or null; a random number
        // is drawn even with none
        double[] Free(Pigeon o, bool air)
        {
            var fr = new List<double[]>();
            foreach (var p in P)
            {
                bool ok = true;
                foreach (var b in A) if (b != o && !(TerraMath.JsHypot(b.Tx - p[0], b.Tz - p[1]) > .3)) { ok = false; break; }
                if (!ok) continue;
                if (air || TerraMath.JsHypot(p[0] - o.X, p[1] - o.Z) < .9 && Line(o.X, o.Z, p[0], p[1])) fr.Add(p);
            }
            int i = (int)Math.Floor(Rand() * fr.Count);
            return i < fr.Count ? fr[i] : null;
        }

        // npgFly() (G.npgFly): false with no pigeons («Нет голубей») or not on the ground («Голуби уже на дереве»)
        public bool Fly()
        {
            if (!Init || St != Phase.Ground) return false;
            St = Phase.Up; Flights++;
            double a0 = Rand() * 6.283;
            foreach (var o in A)
            {
                o.St = Doing.Fly; o.U = 0; o.Dl = o.Q * .15; o.Fr = new[] { o.X, o.Y, o.Z };
                o.To = wtn.Spot(C, a0 + o.Q * 2.1, .17); o.To[1] += .07;
            }
            if (CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10)
                for (int q = 0; q < 5; q++) Tone?.Invoke(140 + q * 12, .04, .03, "square", -40, q * .07);
            return true;
        }

        void Hide() { Shown = false; NBird = NWing = 0; }

        static bool All(List<Pigeon> L, Func<Pigeon, bool> f) { foreach (var o in L) if (!f(o)) return false; return true; }

        // updateNpg518(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(8)) { if (Init) { Init = false; K = 0; } Hide(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (St == Phase.Ground && (!Init || !wtn.TreeOk(C))) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Hide(); return; }
            double kk = K, S = SIZE * kk;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            if (!Hold)
            {
                Tt += d;
                if (St == Phase.Ground && (T -= d) <= 0) { T = 25 + Rand() * 15; Fly(); }
                if (St == Phase.Up && All(A, o => o.St == Doing.Perch))
                {
                    St = Phase.Tree; U = 6 + Rand() * 4;
                    if (!Said && near && kk > .5)
                    {
                        Said = true;
                        if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                    }
                }
                if (St == Phase.Tree && (U -= d) <= 0)
                {
                    St = Phase.Down;
                    for (int i = 0; i < A.Count; i++) { A[i].St = Doing.Wait; A[i].Dl = i * .9 + Rand() * .4; }
                }
                if (St == Phase.Down && All(A, o => o.St == Doing.Peck || o.St == Doing.Walk)) St = Phase.Ground;
                foreach (var o in A)
                {
                    if (o.St == Doing.Peck)
                    {
                        o.Hd = Math.Max(0, Math.Sin(Tt * 9 + o.Q)) * 1;
                        if ((o.T -= d) <= 0)
                        {
                            Pecks++;
                            var p = Free(o, false);
                            if (p != null) { o.Tx = p[0]; o.Tz = p[1]; o.St = Doing.Walk; Walks++; }
                            else o.T = 1 + Rand();
                        }
                    }
                    else if (o.St == Doing.Walk)
                    {
                        o.Hd = 0;
                        double dx = o.Tx - o.X, dz = o.Tz - o.Z, L = TerraMath.JsHypot(dx, dz), v = .15 * d, dh = Math.Atan2(dz, dx) - o.H;
                        dh = Math.Atan2(Math.Sin(dh), Math.Cos(dh)); o.H += dh * Math.Min(1, d * 6); o.Nod += d * 14;
                        if (L <= v) { o.X = o.Tx; o.Z = o.Tz; o.St = Doing.Peck; o.T = 1 + Rand() * 2; }
                        else { o.X += dx / L * v; o.Z += dz / L * v; }
                        o.Y = land.Underfoot(o.X, o.Z);
                        if (!ftn.Good(o.X, o.Z)) Off++;
                        MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(o.X - X, o.Z - Z));
                    }
                    else if (o.St == Doing.Fly || o.St == Doing.Glide)
                    {
                        if (o.Dl > 0) { o.Dl -= d; o.Hd = -.3; continue; }
                        bool fly = o.St == Doing.Fly;
                        double Tf = fly ? 1 : 1.2;
                        o.U = Math.Min(1, o.U + d / Tf);
                        double e = o.U * o.U * (3 - 2 * o.U), px = o.X, pz = o.Z;
                        o.X = o.Fr[0] + (o.To[0] - o.Fr[0]) * e; o.Z = o.Fr[2] + (o.To[2] - o.Fr[2]) * e;
                        o.Y = o.Fr[1] + (o.To[1] - o.Fr[1]) * (fly ? Math.Sin(e * Math.PI / 2) : e) + (!fly ? .15 * Math.Sin(Math.PI * o.U) : 0);
                        if (TerraMath.JsHypot(o.X - px, o.Z - pz) > 1e-4) o.H = Math.Atan2(o.Z - pz, o.X - px);
                        o.Fl += d * (fly ? 30 : 6);
                        MinUp = Math.Min(MinUp, o.Y - land.Underfoot(o.X, o.Z));
                        if (o.U >= 1)
                        {
                            if (fly) { o.St = Doing.Perch; o.H = Math.Atan2(o.Z - Z, o.X - X); }
                            else { o.St = Doing.Peck; o.T = 1 + Rand() * 2; o.Y = land.Underfoot(o.X, o.Z); Downs++; }
                        }
                    }
                    else if (o.St == Doing.Perch)
                    {
                        o.Hd = -.2 + .25 * Math.Sin(Tt * .9 + o.Q * 2); o.H += Math.Sin(Tt * .7 + o.Q) * .4 * d;
                    }
                    else if (o.St == Doing.Wait)
                    {
                        if ((o.Dl -= d) <= 0)
                        {
                            var p = Free(o, true) ?? P[o.Q];
                            o.Tx = p[0]; o.Tz = p[1]; o.Fr = new[] { o.X, o.Y, o.Z }; o.To = new[] { p[0], land.Underfoot(p[0], p[1]), p[1] };
                            o.St = Doing.Glide; o.U = 0; o.Dl = 0;
                        }
                    }
                }
            }
            Shown = true;
            int n = 0, nw = 0;
            foreach (var o in A)
            {
                bool fly = (o.St == Doing.Fly || o.St == Doing.Glide) && !(o.Dl > 0);
                double nod = o.St == Doing.Walk ? .012 * Math.Sin(o.Nod) : 0;
                Compose(o.X, o.Y, o.Z, 0, -o.H, fly ? (o.St == Doing.Fly ? .35 : -.1) : 0, S);
                var body = BodyM[n]; Array.Copy(m, body, 16);
                Move(.085 + nod, .135 - .06 * o.Hd, 0); TurnZ(-.9 * o.Hd); Array.Copy(m, HeadM[n], 16);
                if (fly)
                {
                    double ph = o.St == Doing.Fly ? .9 * Math.Sin(o.Fl) : .15 + .1 * Math.Sin(o.Fl);
                    Array.Copy(body, m, 16); Move(0, .11, .03); TurnX(-ph); Array.Copy(m, WingM[nw++], 16);
                    Array.Copy(body, m, 16); Move(0, .11, -.03); TurnX(Math.PI + ph); Array.Copy(m, WingM[nw++], 16);
                }
                n++;
            }
            NBird = n; NWing = nw;
        }
    }
}
