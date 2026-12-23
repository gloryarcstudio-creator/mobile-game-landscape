// A dog and a stick (step U583), the prototype's updateSbk291 (SBK, sbkStart, sbkDogPose): in the summer by day (eve under .6), not in rain or
// a storm over .1, the camera within 44. The place: a free level cell off the paths within 10 of the view and on screen, nothing tall toward
// the camera, away from the other scenes, the bear and wild horses, with 3.2 of free land along one of eight ways across the view (the three
// places where the stick lands, and the ways the dog comes and goes). The resident stands at the cell facing that way. The turns: come 2.2 s,
// beg 1.2 s, three times wind .5, fly 1.1, grab .5, ret 1.5 and give .8 s, pat 1.4 s, leave 2 s → off. The stick is in the hand, flies end over
// end .9 high, lies on the ground, rides crosswise in the dog's mouth. A bear within 3.5 sends the dog off. The first throw near the view goes
// in the chronicle, with a message. The barks are not ported. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class StickFetch : YardScene
    {
        static readonly string[] TURN = { "come", "beg", "wind", "fly", "grab", "ret", "give", "wind", "fly", "grab", "ret", "give", "wind", "fly", "grab", "ret", "give", "pat", "leave" };
        static readonly double[] LAST = { 2.2, 1.2, .5, 1.1, .5, 1.5, .8, .5, 1.1, .5, 1.5, .8, .5, 1.1, .5, 1.5, .8, 1.4, 2 };
        static readonly double[] TA = { -.35, .3, 0 }, TD = { 2.4, 2.9, 2.6 }, ENDS = { 1.2, 2.2, 3.2 };
        static readonly int[][] WAYS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 }, new[] { 1, 1 }, new[] { 1, -1 }, new[] { -1, 1 }, new[] { -1, -1 } };
        protected override string Hook => "sbk291";
        public int I = -1, Side = 1;                   // the turn; the side the dog comes from
        public double[] Q = { 0, 1 }, From = new double[2], To = new double[2], Sits = new double[2];   // the throw's way; where the dog comes from, goes to and sits
        public double[][] Falls = { new double[2], new double[2], new double[2] };
        public readonly Part Dog, Tail, Stick;
        sealed class Lane { public int C, Side; public double K; public double[] Q; public double[][] Falls; }

        public StickFetch(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 291) : base(land, lands, sites, folk, seed)
        {
            Cool = 240; Dog = NewPart("rs_sbk_dog", 1, true); Tail = NewPart("rs_sbk_tail", 1, true); Stick = NewPart("rs_sbk_stick", 1, true);
        }

        public override bool Ok() => EveNow < .6 && !(Wet > .1) && CamDist() < 44;   // sbkOk
        protected override double Patience => 60;
        static double[] Turned(double[] q, double a) { double c = Math.Cos(a), s = Math.Sin(a); return new[] { q[0] * c + q[1] * s, -q[0] * s + q[1] * c }; }

        public override bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            var u = ToCam(); double tx = CamX(), tz = CamZ(); int R = any ? 12 : 10, ci = (int)Math.Floor(tx), cj = (int)Math.Floor(tz); var L = new List<Lane>();
            for (int j = cj - R; j <= cj + R; j++)
                for (int i = ci - R; i <= ci + R; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j); double ex = i + .5, ez = j + .5; if (Hyp(ex - tx, ez - tz) > R || land.Path[c] != 0) continue;
                    double y0 = land.StandY(ex, ez); if (!Dry(ex, ez, y0) || Held(c) || SceneNear != null && SceneNear(ex, ez, 4) || BeastNear != null && BeastNear(ex, ez) || !InSight(ex, ez, u[0], u[1])) continue;
                    if (!any && !OnView(ex, y0, ez, .6, .55)) continue;
                    foreach (var D in WAYS)
                    {
                        double l = Hyp(D[0], D[1]); var q = new[] { D[0] / l, D[1] / l }; if (Math.Abs(q[0] * u[0] + q[1] * u[1]) > .72) continue;
                        bool ok = true; for (double s = .4; s <= 3.21 && ok; s += .4) if (!Dry(ex + q[0] * s, ez + q[1] * s, y0)) ok = false;
                        var F3 = new double[3][]; for (int k = 0; k < 3; k++) { var r = Turned(q, TA[k]); F3[k] = new[] { ex + r[0] * TD[k], ez + r[1] * TD[k] }; if (ok && !Dry(F3[k][0], F3[k][1], y0)) ok = false; }
                        int side = 0;
                        for (int sd = 1; sd >= -1 && ok && side == 0; sd -= 2)
                        {
                            double[] a = Turned(q, 1.9 * sd), b = Turned(q, -1.6 * sd); side = sd;
                            foreach (double s in ENDS) if (!Dry(ex + a[0] * s, ez + a[1] * s, y0) || !Dry(ex + b[0] * s, ez + b[1] * s, y0)) side = 0;
                        }
                        if (side != 0) L.Add(new Lane { C = c, Q = q, Side = side, Falls = F3, K = Hyp(ex - tx, ez - tz) * .6 + Math.Abs(q[0] * u[0] + q[1] * u[1]) * 3 + TerraMath.Hash(i + 61, j + 3) });
                    }
                }
            Sort(L, (a, b) => a.K - b.K); var used = new List<int>();
            foreach (var S in L)
            {
                if (used.Count >= 5) break; if (used.Contains(S.C)) continue;
                used.Add(S.C); double ex = S.C % land.W + .5, ez = S.C / land.W + .5; var f = Nearest(ex, ez); if (f == null) { if (folk.Zones) continue; return false; }
                var way = WayTo(f, S.C); if (way == null) continue;
                double[] q = S.Q, a = Turned(q, 1.9 * S.Side), b = Turned(q, -1.6 * S.Side);
                X = ex; Z = ez; Gy = land.StandY(ex, ez); Q = q; Side = S.Side; Falls = S.Falls; I = -1; Sits = new[] { ex + q[0] * .42, ez + q[1] * .42 };
                From = new[] { ex + a[0] * 3.2, ez + a[1] * 3.2 }; To = new[] { ex + b[0] * 3.5, ez + b[1] * 3.5 }; Call(f, way, S.C); return true;
            }
            return false;
        }
        protected override void End() { Free(.4, .5); F = null; Arr = false; St = "off"; I = -1; Cool = 500 + Rand() * 300; Hide(); }
        void Go() { if (++I >= TURN.Length) End(); else Next(TURN[I], LAST[I]); }
        int Throw => I < 2 || I > 16 ? -1 : (I - 2) / 5;

        // sbkDogPose: x, z, the way it looks, the hop, how much it sits, the head down, the size, how fast it wags; it stops .17 short of the stick
        double[] Pose(double t)
        {
            double u = U, e = Math.Min(1, u / Dur), hp = Reduced ? 0 : Math.Abs(Math.Sin(t * 15)) * .035; double[] D = Sits, A = Falls[Math.Max(0, Throw)]; double face = Math.Atan2(X - D[0], Z - D[1]);
            double l = Hyp(A[0] - D[0], A[1] - D[1]); if (l == 0) l = 1; double gx = A[0] - (A[0] - D[0]) / l * .17, gz = A[1] - (A[1] - D[1]) / l * .17;
            switch (St)
            {
                case "come": { double k = 1 - (1 - e) * (1 - e); return new[] { From[0] + (D[0] - From[0]) * k, From[1] + (D[1] - From[1]) * k, e < .92 ? Math.Atan2(D[0] - From[0], D[1] - From[1]) : face, e < .92 ? hp : 0, 0, 0, SStep(0, .2, e), 12 }; }
                case "leave": { double k = SStep(.15, 1, e); return new[] { D[0] + (To[0] - D[0]) * k, D[1] + (To[1] - D[1]) * k, e < .15 ? face : Math.Atan2(To[0] - D[0], To[1] - D[1]), e < .15 ? 0 : hp, 1 - SStep(0, .15, e), 0, 1 - SStep(.75, 1, e), 12 }; }
                case "wind": return new[] { D[0], D[1], face, Reduced ? 0 : Math.Max(0, Math.Sin(u * 14)) * .02, 1 - SStep(0, .4, e), 0, 1, 18 };
                case "fly": { double k = SStep(.12, 1, e); return new[] { D[0] + (gx - D[0]) * k, D[1] + (gz - D[1]) * k, Math.Atan2(gx - D[0], gz - D[1]), k < .97 ? hp : 0, 0, 0, 1, 12 }; }
                case "grab": return new[] { gx, gz, Math.Atan2(A[0] - gx, A[1] - gz), 0, 0, u < .3 ? .5 * SStep(0, .15, u) : .5 * (1 - SStep(.3, .45, u)), 1, 10 };
                case "ret": { double k = SStep(0, 1, e); return new[] { gx + (D[0] - gx) * k, gz + (D[1] - gz) * k, e < .95 ? Math.Atan2(D[0] - gx, D[1] - gz) : face, e < .95 ? hp : 0, 0, 0, 1, 12 }; }
                case "give": return new[] { D[0], D[1], face, 0, SStep(.3, .6, e), 0, 1, 22 };
                default: return new[] { D[0], D[1], face, 0, SStep(0, .3, e), 0, 1, 22 };   // beg, pat
            }
        }

        // m's turn with its place between two others', k of the way
        static double[] Between(double[] m, double[] a, double[] b, double k) { m = (double[])m.Clone(); for (int i = 12; i < 15; i++) m[i] = a[i] + (b[i] - a[i]) * k; return m; }

        int barked = -1;                               // the last bark: 0 begging, then one for each stick given back

        public override void Update(double dt, double t)
        {
            if (St == "off") { if ((Cool -= dt) <= 0) { Cool = 40; if (Ok() && Start(false)) Cool = 500; } return; }
            if (St == "go") { if (Lost(dt)) { End(); return; } if (!Arr) return; Go(); }
            else if (Gone || F.State != "idle" || lands.Hidden(C) || land.Bld[C] != 0 || land.Obj[C] != 0) { End(); return; }
            if (I < TURN.Length - 1 && BearNear != null && BearNear(X, Z, 3.5)) { I = TURN.Length - 2; Go(); }
            F.Wait = 99; U += dt; if (U >= Dur) { Go(); if (St == "off") return; }
            Hide(); var f = F; string st = St; double u = U, e = Math.Min(1, u / Dur);
            int bark = st == "beg" ? 0 : st == "give" && u > .6 ? 1 + I : -1; if (bark != barked) { barked = bark; if (bark >= 0 && NearCam(C) && CamDist() < 38) { Beep(520, .07, .025, "square", 330); Beep(500, .08, .025, "square", 300, .17); } }
            f.X = X; f.Z = Z; f.Rot += Wrap(Math.Atan2(Q[0], Q[1]) - f.Rot) * Math.Min(1, dt * 8);
            double lean = st == "pat" ? .35 * Math.Sin(Math.PI * e) : st == "give" ? .15 * Math.Sin(Math.PI * e) : 0; f.RotX += (lean - f.RotX) * Math.Min(1, dt * 10);
            double[] man = Body(f, false), P = Pose(t), dog = M4.Yxz(P[0] + TerraMath.Wdx(P[0], P[1]), land.StandY(P[0], P[1]) + P[3] - .025 * P[4], P[1] + TerraMath.Wdz(P[0], P[1]), -.38 * P[4] + P[5], P[2], 0, 1.5 * Math.Max(.001, P[6]));
            if (P[6] > .01) { Dog.Add(dog); Tail.Add(M4.Mul(dog, M4.T(0, .15, -.1), M4.RY(Reduced ? 0 : .6 * Math.Sin(t * P[7])), M4.RX(-.75 + .4 * P[4]))); }
            double[] hand = M4.Mul(man, M4.T(.11, .15, .06), M4.RX(-.5)), wound = M4.Mul(man, M4.T(.1, .27, -.06), M4.RX(-1.3)), mouth = M4.Mul(dog, M4.T(0, .165, .235), M4.RY(Math.PI / 2), M4.S(1 / 1.5, 1 / 1.5, 1 / 1.5)), fall = Falls[Math.Max(0, Throw)], stick = hand;
            double lx = fall[0] + TerraMath.Wdx(fall[0], fall[1]), ly = land.StandY(fall[0], fall[1]) + .012, lz = fall[1] + TerraMath.Wdz(fall[0], fall[1]), yaw = Math.Atan2(fall[0] - X, fall[1] - Z) + 1.2; var ground = M4.Yxz(lx, ly, lz, 0, yaw, 0);
            if (st == "leave") { double sc = 1 - SStep(.3, .8, e); stick = sc > .01 ? M4.Mul(hand, M4.S(sc, sc, sc)) : null; }
            else if (st == "wind") { double k = SStep(0, 1, e); stick = Between(k < .5 ? hand : wound, hand, wound, k); }
            else if (st == "fly")
            {
                double k = Math.Min(1, u / .9);
                stick = k >= 1 ? ground : M4.Yxz(wound[12] + (lx - wound[12]) * k, wound[13] + (ly - wound[13]) * k + .9 * 4 * k * (1 - k), wound[14] + (lz - wound[14]) * k, Reduced ? .3 : u * 15, yaw - 1.2, 0);
                if (!Said && I == 3 && u > .3 && NearCam(C)) { Said = true; Tell("sbk1", "Житель бросает собаке палку"); }   // «Житель впервые бросал собаке палку»
            }
            else if (st == "grab") stick = u < .25 ? ground : mouth;
            else if (st == "ret") stick = mouth;
            else if (st == "give") { double k = SStep(.25, .55, u); stick = u < .25 ? mouth : Between(k < .5 ? mouth : hand, mouth, hand, k); }
            if (stick != null) Stick.Add(stick);
        }
    }
}
