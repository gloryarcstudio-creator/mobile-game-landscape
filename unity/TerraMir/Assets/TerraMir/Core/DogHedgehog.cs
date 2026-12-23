// The dog and the hedgehog (step U225), the prototype's updateEzh295: in late summer or autumn, by day (eve under .7), dry, the
// camera within 44: 280 s in (each try 40 s apart; 700 to 1000 s after a visit) a cell of open land (kdrLand) within 9 of the view,
// on the screen, nothing tall toward the camera (gagSeen), nobody within 2.5, the bear not within 7 and no other dog scene on:
// the hedgehog's way A -> M (1.2) and on to A2 across the view, the dog's way in from O (3 from M) to D (.36 from M) and out to O2,
// each checked every .45 and taken from a few directions; the nearest (with a little of the cell's hash) wins. One clock: walk 3,
// come 1.8, curl .6, sniff 2, poke .5, yelp .6 (the dog jumps back .4, front up), sneeze 1.2 (it shakes its head), leave 2, wait 2,
// uncurl .8, go 3. The hedgehog curls into a ball (head tucked, squashed long-ways). The bear within 3.5 before the dog leaves
// ends it. The first yelp near the view goes to the chronicle, with a message (once a visit). Looks only: the yelp and the
// sneeze are not ported, nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class DogHedgehog : IVoiced, IRustling
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U631
        public Action<double, double, double, double, double> Rustle { get; set; }
        public const string CHRON = "ezh1";         // «Собака впервые укололась о ёжика»
        public const string PRICK_T = "Собака укололась о ёжика";
        public static readonly string[] SEQ = { "walk", "come", "curl", "sniff", "poke", "yelp", "sneeze", "leave", "wait", "uncurl", "go" };   // EZH_SEQ
        static readonly double[] DUR = { 3, 1.8, .6, 2, .5, .6, 1.2, 2, 2, .8, 3 };
        public static readonly double[] T0 = new double[11];                       // EZH_T
        static DogHedgehog() { double T = 0; for (int i = 0; i < 11; i++) { T0[i] = T; T += DUR[i]; } }
        public Func<double> Rand;                   // Math.random
        public Func<bool> Season = () => true;      // late summer or autumn, no winter or snow
        public Func<double> Eve;                    // eve
        public Func<double> WetK;                   // weather.k while it rains or storms, else 0
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public Func<double> CamPX = () => 0, CamPZ = () => 1;   // camera.position.x, .z (the page's z)
        public Func<double, double, double, double[]> Project;   // a point to the screen (x, y in -1..1; z 1 or more: behind or too far)
        public Func<bool> Busy = () => false;       // another dog scene on (the cat up a tree, the dog's swim)
        public Func<int, bool> NearCam;             // nearCam(c)
        public Func<double, double, double, bool> BearWithin;    // the bear about and within r of a point
        public bool ReducedMotion;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;

        // EZH
        public string St = "off";
        public int I = -1, C = -1, Visits;
        public double Cool = 280, U, Dur = 1;
        public double[] A = new double[2], M = new double[2], A2 = new double[2], O = new double[2], D = new double[2], O2 = new double[2];
        public bool Said; bool yelped, sneezed;
        // drawn: the hedgehog while HogShown at HogAt [x, y, z (warped), pitch, turn, size x, y, z] (YXZ); the dog while DogShown at
        // DogAt [x, y, z, pitch, turn, roll, size] (YXZ) with its tail at (0, .15, -.1) on it turned DogTail about y, then TailUp
        // about x
        public bool HogShown, DogShown;
        public readonly double[] HogAt = new double[8], DogAt = new double[7];
        public double DogTail, TailUp = -.75;
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Construction sites;

        public DogHedgehog(LandShape land, Lands lands, Folk folk, Construction sites, int seed = 225)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // ezhOk()
        bool Ok() => Season() && (Eve != null ? Eve() : 0) < .7 && !((WetK != null ? WetK() : 0) > .1) && CamDist() < 44;

        // kdrLand(x, z, y0): free dry land (level 2 or more, no tree, boulder, orchard, fruit tree or arch) within .35 of y0
        bool Land(double x, double z, double y0)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            if (!land.Inb(i, j)) return false;
            int c = land.Idx(i, j), o = land.Obj[c];
            return land.Heights[c] >= 2 && !sites.WaterAt(c) && land.Bld[c] == 0 && land.Rock[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !lands.Hidden(c)
                   && o != Flora.T_TREE && o != Flora.T_BOULDER && o != Flora.T_ORCHARD && o != Flora.T_FRUIT && o != Flora.T_ARCH && Math.Abs(land.StandY(x, z) - y0) < .35;
        }

        // gagSeen(x, z, ux, uz): nothing tall within 5 toward the camera
        bool Seen(double x, double z, double ux, double uz)
        {
            for (double st = .5; st <= 5.01; st += .5)
            {
                int q = Guide.CellAt(land, x + ux * st, z + uz * st), o = land.Obj[q];
                if (land.Bld[q] != 0 || o == Flora.T_TREE || o == Flora.T_BOULDER || o == Flora.T_ORCHARD || o == Flora.T_FRUIT || o == Flora.T_ARCH) return false;
            }
            return true;
        }

        static double Wrap(double a) => Math.Atan2(Math.Sin(a), Math.Cos(a));

        // ezhStart(false)
        bool Start()
        {
            double dx = CamPX() - CamX(), dz = CamPZ() - CamZ(), l = TerraMath.JsHypot(dx, dz);
            if (l == 0) l = 1;
            double u0 = dx / l, u1 = dz / l, ua = Math.Atan2(u0, u1), bk = 1e9;
            int R = 9, ci = (int)Math.Floor(CamX()), cj = (int)Math.Floor(CamZ()), bc = -1;
            double bmx = 0, bmz = 0, bhA = 0, bdA = 0, boA = 0;
            for (int j = cj - R; j <= cj + R; j++)
                for (int i = ci - R; i <= ci + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    double mx = i + .5, mz = j + .5;
                    if (TerraMath.JsHypot(mx - CamX(), mz - CamZ()) > R) continue;
                    double y0 = land.StandY(mx, mz);
                    if (!Land(mx, mz, y0)) continue;
                    if (folk.People.Exists(f => TerraMath.JsHypot(f.X - mx, f.Z - mz) < 2.5) || BearWithin != null && BearWithin(mx, mz, 7) || Busy()) continue;
                    var v = Project(mx + TerraMath.Wdx(mx, mz), y0, mz + TerraMath.Wdz(mx, mz));
                    if (v[2] >= 1 || Math.Abs(v[0]) > .6 || Math.Abs(v[1]) > .55) continue;
                    if (!Seen(mx, mz, u0, u1)) continue;
                    bool Lane(double a, double r0, double r1)
                    {
                        for (double r = r0; r <= r1 + .01; r += .45) if (!Land(mx + Math.Sin(a) * r, mz + Math.Cos(a) * r, y0)) return false;
                        return true;
                    }
                    double hA = double.NaN;
                    foreach (double a in new[] { ua + 1.57, ua - 1.57, ua + 2.4, ua - 2.4 }) if (Lane(a, .45, 1.25) && Lane(a + Math.PI, .45, 1.4)) { hA = a; break; }
                    if (double.IsNaN(hA)) continue;
                    double dA = double.NaN;
                    foreach (double a in new[] { ua + 3.74, ua + 2.54, ua + 4.14, ua + 2.14, ua + 1.05, ua - 1.05 })
                        if (Seen(mx + Math.Sin(a) * 1.4, mz + Math.Cos(a) * 1.4, u0, u1) && Math.Abs(Wrap(a - hA)) > .6 && Math.Abs(Wrap(a - hA - Math.PI)) > .6 && Lane(a, .45, 3)) { dA = a; break; }
                    if (double.IsNaN(dA)) continue;
                    double oA = double.NaN;
                    foreach (double a in new[] { dA + 1.3, dA - 1.3, dA + 1.9, dA - 1.9 }) if (Lane(a, .45, 2.6)) { oA = a; break; }
                    if (double.IsNaN(oA)) continue;
                    double k = TerraMath.JsHypot(mx - CamX(), mz - CamZ()) + TerraMath.Hash(i + 29, j + 83) * 2;
                    if (k < bk) { bk = k; bc = c; bmx = mx; bmz = mz; bhA = hA; bdA = dA; boA = oA; }
                }
            if (bc < 0) return false;
            C = bc;
            A = new[] { bmx + Math.Sin(bhA) * 1.2, bmz + Math.Cos(bhA) * 1.2 };
            M = new[] { bmx, bmz };
            A2 = new[] { bmx - Math.Sin(bhA) * 1.35, bmz - Math.Cos(bhA) * 1.35 };
            O = new[] { bmx + Math.Sin(bdA) * 3, bmz + Math.Cos(bdA) * 3 };
            D = new[] { bmx + Math.Sin(bdA) * .36, bmz + Math.Cos(bdA) * .36 };
            O2 = new[] { bmx + Math.Sin(boA) * 2.6, bmz + Math.Cos(boA) * 2.6 };
            Said = false; yelped = sneezed = false; I = -1;
            Visits++;
            Next();
            return true;
        }

        // ezhNext()
        void Next()
        {
            I++;
            if (I >= SEQ.Length) { End(); return; }
            St = SEQ[I]; U = 0; Dur = DUR[I];
        }

        // ezhEnd()
        void End() { St = "off"; I = -1; Cool = 700 + Rand() * 300; HogShown = DogShown = false; }

        // ezhClock()
        public double Clock() => T0[Math.Max(0, I)] + U;

        // ezhHogAt(st, u, dur, t): [x, z, turn, curl 0..1, bob, size]
        public double[] HogPose(string st, double u, double dur, double t)
        {
            double e = Math.Min(1, u / dur); bool m = !ReducedMotion;
            double step = m ? Math.Abs(Math.Sin(t * 14)) * .01 : 0, yIn = Math.Atan2(M[0] - A[0], M[1] - A[1]), yOut = Math.Atan2(A2[0] - M[0], A2[1] - M[1]);
            if (st == "walk") { double k2 = e; return new[] { A[0] + (M[0] - A[0]) * k2, A[1] + (M[1] - A[1]) * k2, yIn, 0, step, TerraMath.SStep(0, .15, e) }; }
            if (st == "come") return new[] { M[0], M[1], yIn, 0, u < 1 ? step * .5 : 0, 1 };
            if (st == "curl") return new[] { M[0], M[1], yIn, TerraMath.SStep(0, 1, e), 0, 1 };
            if (st == "uncurl") return new[] { M[0], M[1], yIn + (yOut - yIn) * 0, 1 - TerraMath.SStep(.2, 1, e), 0, 1 };
            if (st == "go")
            {
                double k2 = e, dy = Wrap(yOut - yIn);
                return new[] { M[0] + (A2[0] - M[0]) * TerraMath.SStep(.15, 1, k2), M[1] + (A2[1] - M[1]) * TerraMath.SStep(.15, 1, k2), yIn + dy * TerraMath.SStep(0, .2, e), 0, step, 1 - TerraMath.SStep(.75, 1, e) };
            }
            return new[] { M[0], M[1], yIn, 1, m && st == "poke" && u > .3 ? .012 * Math.Sin(u * 60) : 0, 1 };
        }

        // ezhDogAt(st, u, dur, t): [x, z, turn, hop, pitch, roll, size, wag]
        public double[] DogPose(string st, double u, double dur, double t)
        {
            double e = Math.Min(1, u / dur); bool m = !ReducedMotion;
            double hp = m ? Math.Abs(Math.Sin(t * 15)) * .035 : 0, toM = Math.Atan2(M[0] - D[0], M[1] - D[1]), bx = D[0] - (M[0] - D[0]) / .36 * .4, bz = D[1] - (M[1] - D[1]) / .36 * .4;
            if (st == "walk") return new double[] { O[0], O[1], 0, 0, 0, 0, 0, 0 };
            if (st == "come") { double k2 = 1 - (1 - e) * (1 - e); return new[] { O[0] + (D[0] - O[0]) * k2, O[1] + (D[1] - O[1]) * k2, Math.Atan2(D[0] - O[0], D[1] - O[1]), e < .92 ? hp : 0, 0, 0, TerraMath.SStep(0, .2, e), 12 }; }
            if (st == "curl") return new[] { D[0], D[1], toM, 0, .2, 0, 1, 14 };
            if (st == "sniff") { double f = .08 * TerraMath.SStep(.2, .8, e); return new[] { D[0] + (M[0] - D[0]) * f, D[1] + (M[1] - D[1]) * f, toM + (m ? .25 * Math.Sin(u * 3) : 0), 0, .35 + (m ? .06 * Math.Sin(u * 14) : 0), 0, 1, 10 }; }
            if (st == "poke") { double f = .08 + .22 * Math.Sin(Math.PI * Math.Min(1, e / .7)); return new[] { D[0] + (M[0] - D[0]) * f, D[1] + (M[1] - D[1]) * f, toM, 0, .45, 0, 1, 6 }; }
            if (st == "yelp") { double k2 = TerraMath.SStep(0, .6, e); return new[] { D[0] + (bx - D[0]) * k2, D[1] + (bz - D[1]) * k2, toM, m ? .08 * Math.Sin(Math.PI * Math.Min(1, e / .6)) : 0, -.45 * Math.Sin(Math.PI * e), 0, 1, 0 }; }
            if (st == "sneeze") return new[] { bx, bz, toM, 0, u < .5 ? .25 * Math.Sin(Math.PI * u / .5) : 0, m && u > .3 && u < 1.1 ? .35 * Math.Sin((u - .3) * 30) * (1 - (u - .3) / .8) : 0, 1, 4 };
            if (st == "leave")
            {
                double k2 = TerraMath.SStep(.1, 1, e);
                return new[] { bx + (O2[0] - bx) * k2, bz + (O2[1] - bz) * k2, e < .1 ? toM : Math.Atan2(O2[0] - bx, O2[1] - bz), k2 > 0 && k2 < 1 ? hp : 0, 0, 0, 1 - TerraMath.SStep(.7, 1, e), 9 };
            }
            return new double[] { O[0], O[1], 0, 0, 0, 0, 0, 0 };
        }

        // updateEzh295(dt, t)
        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                if ((Cool -= dt) <= 0) { Cool = 40; if (Ok() && Start()) Cool = 700; }
                return;
            }
            if (BearWithin != null && BearWithin(M[0], M[1], 3.5) && I < Array.IndexOf(SEQ, "leave")) { End(); return; }
            U += dt;
            if (U >= Dur) { Next(); if (St == "off") return; }
            string st = St; double u = U;
            var h = HogPose(st, u, Dur, t); double cu = h[3], hs = 1.4 * h[5];
            HogAt[0] = h[0] + TerraMath.Wdx(h[0], h[1]); HogAt[1] = land.StandY(h[0], h[1]) + h[4] + .015 * cu; HogAt[2] = h[1] + TerraMath.Wdz(h[0], h[1]);
            HogAt[3] = .95 * cu; HogAt[4] = h[2]; HogAt[5] = hs * (1 + .15 * cu); HogAt[6] = hs * (1 + .3 * cu); HogAt[7] = hs * (1 - .2 * cu);
            HogShown = h[5] > .01;
            var g = DogPose(st, u, Dur, t);
            DogAt[0] = g[0] + TerraMath.Wdx(g[0], g[1]); DogAt[1] = land.StandY(g[0], g[1]) + g[3]; DogAt[2] = g[1] + TerraMath.Wdz(g[0], g[1]);
            DogAt[3] = g[4]; DogAt[4] = g[2]; DogAt[5] = g[5]; DogAt[6] = 1.5 * Math.Max(.001, g[6]);
            DogShown = g[6] > .01;
            DogTail = ReducedMotion || g[7] == 0 ? 0 : .6 * Math.Sin(t * g[7]);
            TailUp = st == "yelp" || st == "sneeze" ? -.2 : -.75;
            if (NearCam != null && NearCam(C) && CamDist() < 38 && !ReducedMotion)
            {
                if (st == "yelp" && !yelped) { yelped = true; this.Beep(950, .13, .03, "triangle", 620); this.Beep(880, .1, .02, "triangle", 600, .16); }
                if (st == "sneeze" && U > .45 && !sneezed) { sneezed = true; this.Hiss(3200, 1200, .14, .022, 1.5); }
            }
            if (!Said && st == "yelp" && NearCam != null && NearCam(C))
            {
                Said = true;
                if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(PRICK_T, 3.2f);
            }
        }
    }
}
