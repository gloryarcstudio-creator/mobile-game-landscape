// White terns on an atoll tree (step U376), the prototype's updateWtn500 (WTN, wtnTreeOk, wtnSite, wtnGeom, wtnOk, wtnBack, wtnLoop,
// wtnFlyTo): every 8 s, while none is found or the tree went, the grown atoll trees (not hidden) 2 from the coconut crab's palm and
// crevice, the tropicbirds, the ghost crabs, the hatchlings, the mudskippers and the turnstones are looked at: the sea side is the
// mean way to the sea points (.3 under the water line) on rings 1.5–3 (at least 6), and the fishing circle 2.6 out that way must be
// sea all round; the tree is picked by its hash. A bare twig sticks out of the crown top toward the sea (the turacos' crown spot
// .2 out); the egg lies on it .2 out, the waiting spot .02 out. Two terns (pure white, a black eye ring, a blue-black bill): one
// sits on the egg turning its head; the other circles the fishing circle (radius 1, .6 over the water, dipping to it now and then)
// for 14–20 s (or until Back()), flies back (2 s), hovers by the twig with three little fish across its bill (1 s), lands on the
// waiting spot (.5 s), feeds its mate (1.5 s), they change places (1.2 s) and the other flies out to fish (2 s). Shown while the
// view is under 30 and within 14; they fade in and out. The chronicle and a message on the first change-over seen near. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class WhiteTerns
    {
        public const string CHRON = "wtn500";       // «На верхушке дерева на атолле пара белых крачек высиживает единственное яйцо прямо на голой веточке, без гнезда; одна крачка принесла в клюве рыбок, накормила другую, и они поменялись местами»
        public const string SEEN_T = "Белые крачки поменялись на яйце";
        public const double SIZE = 2.2;             // WTN_S
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.wtnHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        public enum Doing { Sit, Back, Hover, Land, Feed, Swap, Leave }   // WTN.st
        public enum TDoing { Sit, Fish, Fly, Hover, Stand, Step }          // a tern's st
        public sealed class Tern { public double X, Y, Z, H, A, Wph, Dip; public TDoing St; public double[] Fr; }

        // WTN
        public double K, Chk, X, Z, T = 16, U, MinFly = 9, MaxR, Tt;
        public int Sites, C = -1, Sit, Swaps, Feeds, Dips, Laps;
        public bool Init, Fish, Said;
        public Doing St;
        public double[] Sd = { 1, 0 }, Ctr = { 0, 0 }, Br, Egg, Wait;   // the sea side, the fishing circle (WTN.C), the twig [x, y, z, turn], the egg, the waiting spot
        public Tern[] P = new Tern[0];
        public readonly int[] Why = new int[3];     // the last look: trees, far from the others, with sea
        // drawn while Shown: the terns at BirdAt [x, y, z, turn about y, about z, about x, size] (Euler YZX); NWing wings on tern
        // WingOf[k], moved (0, .04, WingZ[k]) and turned WingA[k] about x; the fish (NFish 1) on tern FishOf moved (.088, .044, 0); the
        // twig at TwigAt (Euler YZX, size K) and the egg at EggAt [x, y, z, size]
        public bool Shown;
        public int NBird, NWing, NFish, FishOf;
        public readonly double[][] BirdAt = { new double[7], new double[7] };
        public readonly int[] WingOf = new int[4];
        public readonly double[] WingZ = new double[4], WingA = new double[4], TwigAt = new double[7], EggAt = new double[4];
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly CoconutCrab kkr; readonly Tropicbirds ftn; readonly GhostCrabs ghc;
        readonly Hatchlings htc; readonly Mudskippers mdk; readonly Turnstones kms;

        public WhiteTerns(LandShape land, Lands lands, Folk folk, CoconutCrab kkr, Tropicbirds ftn, GhostCrabs ghc, Hatchlings htc, Mudskippers mdk, Turnstones kms, int seed = 500)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.kkr = kkr; this.ftn = ftn; this.ghc = ghc; this.htc = htc; this.mdk = mdk; this.kms = kms;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        double Grown(int c) => folk.GrowS != null && folk.GrowS[c] != 0 ? folk.GrowS[c] : 1;   // growS[c] || 1

        // trunkAt(c): the trunk's foot [x, z, size]
        public double[] TrunkAt(int c)
        {
            int i = c % land.W, j = c / land.W;
            double r1 = TerraMath.Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = TerraMath.Hash(i * 3.1 + 7, j * 1.3 + 1), r3 = TerraMath.Hash(i + 13, j + 29);
            return new[] { i + .5 + (r1 - .5) * .36, j + .5 + (r2 - .5) * .36, (.85 + r3 * .4) * Grown(c) };
        }

        // treeTop(c): the top of the crown, swayed by the wind
        public double[] TreeTop(int c)
        {
            var tr = TrunkAt(c); double x = tr[0], z = tr[1];
            return new[] { x + TerraMath.Wdx(x, z), land.Treetop(c, tr[2]), z + TerraMath.Wdz(x, z) };
        }

        // trkSpot(c, a, r): a spot on tree c's crown, r out at a (lower further out)
        public double[] Spot(int c, double a, double r)
        {
            var t = TreeTop(c); double sc = TrunkAt(c)[2];
            double x = t[0] + Math.Cos(a) * r * sc, z = t[2] + Math.Sin(a) * r * sc; return new[] { x, land.Perch(c, sc, x, z, .01, t[1] + .02 - .1 * (r / .25) * (r / .25) * sc), z };
        }

        // wtnTreeOk(c)
        public bool TreeOk(int c) => c >= 0 && c < land.N && land.Obj[c] == Flora.T_TREE && !lands.Hidden(c) && Grown(c) > .9 && land.Region[c] == 8;

        // wtnSite(): false with no tree («Нет дерева для белых крачек»)
        public bool Site()
        {
            Sites++; Why[0] = Why[1] = Why[2] = 0;
            var F = new List<double[]>();
            if (kkr.Init) { F.Add(new[] { kkr.P[0], kkr.P[1] }); F.Add(new[] { kkr.B[0], kkr.B[1] }); }
            if (ftn.Init) F.Add(new[] { ftn.X, ftn.Z });
            if (ghc.Init) F.Add(new[] { ghc.X, ghc.Z });
            if (htc.Init) F.Add(new[] { htc.X, htc.Z });
            if (mdk.Init) F.Add(new[] { mdk.X, mdk.Z });
            if (kms.Init) F.Add(new[] { kms.X, kms.Z });
            int bc = -1; double bs = 1e9, bx = 0, bz = 0, bdx = 0, bdz = 0, bcx = 0, bcz = 0;
            for (int c = 0; c < land.N; c++)
            {
                if (!TreeOk(c)) continue;
                Why[0]++;
                var T0 = TrunkAt(c); bool far = true;
                foreach (var p in F) if (TerraMath.JsHypot(p[0] - T0[0], p[1] - T0[1]) < 2) { far = false; break; }
                if (!far) continue;
                Why[1]++;
                double sx = 0, sz = 0; int n = 0;
                foreach (var r in new[] { 1.5, 2, 2.5, 3 })
                    for (int q = 0; q < 16; q++)
                    {
                        double a = q * .3927, x = T0[0] + Math.Cos(a) * r, z = T0[1] + Math.Sin(a) * r;
                        if (land.StandY(x, z) < LandShape.WATER - .3) { sx += Math.Cos(a); sz += Math.Sin(a); n++; }
                    }
                if (n < 6) continue;
                double L = TerraMath.JsHypot(sx, sz); if (L == 0 || double.IsNaN(L)) L = 1;
                double dx = sx / L, dz = sz / L, cx = T0[0] + dx * 2.6, cz = T0[1] + dz * 2.6;
                if (land.StandY(cx, cz) >= LandShape.WATER - .2) continue;
                bool ok = true;
                for (int q = 0; q < 8 && ok; q++) { double a = q * .785; if (land.StandY(cx + Math.Cos(a), cz + Math.Sin(a)) >= LandShape.WATER - .05) ok = false; }
                if (!ok) continue;
                Why[2]++;
                double sc = TerraMath.Hash(c * .37, c * .11);
                if (sc < bs) { bs = sc; bc = c; bx = T0[0]; bz = T0[1]; bdx = dx; bdz = dz; bcx = cx; bcz = cz; }
            }
            if (bc < 0) { Init = false; return false; }
            C = bc; X = bx; Z = bz; Sd = new[] { bdx, bdz }; Ctr = new[] { bcx, bcz };
            Geom(); Sit = 0; St = Doing.Sit; T = 14 + Rand() * 6;
            P = new[] { new Tern { X = Egg[0], Y = Egg[1], Z = Egg[2], St = TDoing.Sit }, new Tern { St = TDoing.Fish, Wph = 1 } };
            P[0].H = Math.Atan2(Sd[1], Sd[0]) + Math.PI; Init = true;
            return true;
        }

        // wtnGeom(): the twig, the egg and the waiting spot
        void Geom()
        {
            double a = Math.Atan2(Sd[1], Sd[0]), dx = Math.Cos(a), dz = Math.Sin(a); var b = Spot(C, a, .2);
            Br = new[] { b[0], b[1] + .03, b[2], a }; Egg = new[] { b[0] + dx * .2, b[1] + .03 + .009, b[2] + dz * .2 }; Wait = new[] { b[0] + dx * .02, b[1] + .03 + .009, b[2] + dz * .02 };
        }

        // wtnOk()
        public bool Ok() => Init && lands.LandOpen(8) && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;

        // wtnBack() (G.wtnBack): false with no terns («Нет белых крачек») or with them busy («Крачки заняты»)
        public bool Back()
        {
            if (!Init || St != Doing.Sit) return false;
            T = 0;
            return true;
        }

        // wtnLoop(B, d): round the fishing circle, dipping now and then
        double[] Loop(Tern b, double d)
        {
            b.A += d * .9;
            if (b.Dip > 0) b.Dip = Math.Max(0, b.Dip - d);
            else if (Rand() < d * .15) { b.Dip = 1.2; Dips++; }
            double dip = b.Dip > 0 ? Math.Sin(Math.PI * (1 - b.Dip / 1.2)) : 0;
            return new[] { Ctr[0] + Math.Cos(b.A), LandShape.WATER + .6 - .55 * dip, Ctr[1] + Math.Sin(b.A) };
        }

        // wtnFlyTo(B, T, u): from B.fr to T in an arc .3 high
        static double[] FlyTo(Tern b, double[] to, double u)
        {
            double e = u * u * (3 - 2 * u);
            return new[] { b.Fr[0] + (to[0] - b.Fr[0]) * e, b.Fr[1] + (to[1] - b.Fr[1]) * e + .3 * Math.Sin(Math.PI * u), b.Fr[2] + (to[2] - b.Fr[2]) * e };
        }

        // B.h = Math.atan2(…) || B.h
        static void Face(Tern b, double[] p) { double h = Math.Atan2(p[2] - b.Z, p[0] - b.X); if (!(h == 0 || double.IsNaN(h))) b.H = h; }

        void Blank() { Shown = false; NBird = NWing = NFish = 0; }

        // updateWtn500(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(8)) { if (Init) { Init = false; K = 0; } Blank(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || !TreeOk(C)) Site(); else if (St == Doing.Sit) Geom(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Blank(); return; }
            double Kk = K, S = SIZE * Kk;
            bool near = CamDist() < 24 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10;
            var A = P[Sit]; var B = P[1 - Sit];
            var hov = new[] { Egg[0] + Sd[0] * .42, Egg[1] + .14, Egg[2] + Sd[1] * .42 }; double ha = Math.Atan2(Sd[1], Sd[0]) + Math.PI;
            if (!Hold)
            {
                Tt += d; double[] p;
                A.X = Egg[0]; A.Y = Egg[1]; A.Z = Egg[2];
                if (St == Doing.Sit)
                {
                    A.St = TDoing.Sit; A.H = ha + .6 * Math.Sin(Tt * .4); B.St = TDoing.Fish; p = Loop(B, d); B.H = B.A + Math.PI / 2; B.X = p[0]; B.Y = p[1]; B.Z = p[2]; B.Wph += d * 14;
                    if ((T -= d) <= 0) { St = Doing.Back; U = 0; B.Fr = new[] { B.X, B.Y, B.Z }; B.St = TDoing.Fly; Fish = true; Laps++; }
                }
                else if (St == Doing.Back)
                {
                    U = Math.Min(1, U + d / 2); p = FlyTo(B, hov, U); Face(B, p); B.X = p[0]; B.Y = p[1]; B.Z = p[2]; B.Wph += d * 14;
                    if (U >= 1) { St = Doing.Hover; U = 0; B.St = TDoing.Hover; }
                }
                else if (St == Doing.Hover)
                {
                    U += d; B.X = hov[0]; B.Y = hov[1] + .02 * Math.Sin(U * 12); B.Z = hov[2]; B.H = ha; B.Wph += d * 22;
                    if (U >= 1) { St = Doing.Land; U = 0; B.Fr = new[] { B.X, B.Y, B.Z }; }
                }
                else if (St == Doing.Land)
                {
                    U = Math.Min(1, U + d / .5); double e = U;
                    B.X = B.Fr[0] + (Wait[0] - B.Fr[0]) * e; B.Y = B.Fr[1] + (Wait[1] - B.Fr[1]) * e; B.Z = B.Fr[2] + (Wait[2] - B.Fr[2]) * e; B.Wph += d * 18;
                    if (U >= 1) { St = Doing.Feed; U = 0; B.St = TDoing.Stand; B.H = Math.Atan2(Egg[2] - Wait[2], Egg[0] - Wait[0]); A.H = B.H + Math.PI; }
                }
                else if (St == Doing.Feed)
                {
                    U += d; if (U >= .9 && Fish) { Fish = false; Feeds++; }
                    if (U >= 1.5) { St = Doing.Swap; U = 0; }
                }
                else if (St == Doing.Swap)
                {
                    U = Math.Min(1, U + d / 1.2); double e = U; A.St = TDoing.Step; B.St = TDoing.Step;
                    A.X = Egg[0] + (Wait[0] - Egg[0]) * e; A.Z = Egg[2] + (Wait[2] - Egg[2]) * e; A.Y = Egg[1] + .04 * Math.Sin(Math.PI * e);
                    B.X = Wait[0] + (Egg[0] - Wait[0]) * e; B.Z = Wait[2] + (Egg[2] - Wait[2]) * e; B.Y = Wait[1] + .06 * Math.Sin(Math.PI * e);
                    if (U >= 1)
                    {
                        Sit = 1 - Sit; Swaps++; var nA = P[Sit]; var nB = P[1 - Sit]; nA.St = TDoing.Sit; nB.St = TDoing.Fly; nB.Fr = new[] { Wait[0], Wait[1], Wait[2] };
                        nB.A = Math.Atan2(Z - Ctr[1], X - Ctr[0]); St = Doing.Leave; U = 0;
                        if (!Said && near && Kk > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                    }
                }
                if (St == Doing.Leave)
                {
                    var L = P[1 - Sit]; U = Math.Min(1, U + d / 2);
                    var to = new[] { Ctr[0] + Math.Cos(L.A), LandShape.WATER + .6, Ctr[1] + Math.Sin(L.A) };
                    p = FlyTo(L, to, U); Face(L, p); L.X = p[0]; L.Y = p[1]; L.Z = p[2]; L.Wph += d * 14;
                    var S2 = P[Sit]; S2.X = Egg[0]; S2.Y = Egg[1]; S2.Z = Egg[2];
                    if (U >= 1) { St = Doing.Sit; T = 14 + Rand() * 6; L.St = TDoing.Fish; L.Dip = 0; }
                }
                foreach (var Q in P)
                    if (Q.St == TDoing.Fish || Q.St == TDoing.Fly)
                    {
                        MinFly = Math.Min(MinFly, Q.Y - Math.Max(LandShape.WATER, land.StandY(Q.X, Q.Z)));
                        MaxR = Math.Max(MaxR, TerraMath.JsHypot(Q.X - X, Q.Z - Z));
                    }
            }
            Shown = true;
            int n = 0, nw = 0; NFish = 0;
            foreach (var Q in P)
            {
                bool fl = Q.St == TDoing.Fish || Q.St == TDoing.Fly || Q.St == TDoing.Hover;
                var o = BirdAt[n]; o[0] = Q.X; o[1] = Q.Y; o[2] = Q.Z; o[3] = -Q.H; o[4] = Q.St == TDoing.Hover ? .5 : (Q.St == TDoing.Sit ? 0 : .05); o[5] = 0; o[6] = S;
                if (fl)
                {
                    double ph = (Q.St == TDoing.Hover ? .2 : .15) + .7 * Math.Sin(Q.Wph);
                    WingOf[nw] = n; WingZ[nw] = .014; WingA[nw] = -ph; nw++;
                    WingOf[nw] = n; WingZ[nw] = -.014; WingA[nw] = Math.PI + ph; nw++;
                }
                if (Fish && Q == P[1 - Sit] && St != Doing.Sit) FishOf = n;
                n++;
            }
            NBird = n; NWing = nw; NFish = Fish && St != Doing.Sit ? 1 : 0;
            TwigAt[0] = Br[0]; TwigAt[1] = Br[1]; TwigAt[2] = Br[2]; TwigAt[3] = -Br[3]; TwigAt[4] = 0; TwigAt[5] = 0; TwigAt[6] = Kk;
            EggAt[0] = Egg[0]; EggAt[1] = Egg[1] - .006; EggAt[2] = Egg[2]; EggAt[3] = Kk;
        }
    }
}
