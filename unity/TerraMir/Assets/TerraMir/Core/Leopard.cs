// A leopard on an acacia limb at the warm land's forest edge (step U338), the prototype's updateLeo461 (LEO, leoGood, leoFar, leoW,
// leoSite, leoOk, leoDown, leoPts): every 8 s, until found or when its cell's ground went bad, the place is looked for: open flat
// ground of the warm land (as the sunbirds') away from the other scenes (as the pangolin, and 2.5 from its mound), 5 or more of 8
// neighbours open on the same step, no tree within 1.4 and 1–7 trees within 2.8; open neighbours and trees near first. Its own acacia
// (a trunk, a thick limb along its +x, a small flat crown pushed back) faces the open side nearest the default view. The leopard
// lies on the limb (legs and tail hanging, the tail swaying) and yawns every 8–14 s; every 40–60 s (or on Down()) it gets up,
// walks to the trunk, turns and climbs down head first, prowls to 3 spots .8–1.3 out (sniffing 1 s at each), climbs back up, walks
// out along the limb and lies down. Shown while land 7 is open, the view under 30 and the place within 14 of it; it fades in and
// out. The chronicle and a message on the first return to the limb seen near. Looks and sound.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Leopard
    {
        public const string CHRON = "leo461";       // «В лесу Тёплой земли леопард спустился с дерева, обошёл поляну и снова улёгся на толстой ветке»
        public const string SEEN_T = "Леопард вернулся на ветку";
        public const double SIZE = 1.3, TREE = 1.3; // LEO_S, LEO_T
        public const int PH3 = 100;                 // the warm lands' first row
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public bool Hold;                           // frozen (G.leoHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Lie, Rise, ToJ, TurnDown, Down, Land, Prowl, ToBase, Face, ClimbUp, Up, Over, Out, Settle }

        // LEO
        public double K, Chk, X, Z, Y, Ty, Px, Py, Pz, H, Pitch, Lie = 1, T = 45, U, Leg, Jaw, Jt, Yt = 10, MaxOff, MinY = 9, Tt;
        public int Sites, Lv, Pi, Downs, Ups, Yawns, Prowls;
        public bool Init, Said;
        public Doing St;
        // LEO.A: where a smooth move started (HasA false: null)
        public bool HasA;
        public double Ax, Ay, Az, Ah, Ap;
        public List<double[]> P = new List<double[]>();
        public readonly int[] Why = new int[5];     // LEO.why: land 7, open, far, neighbours, trees
        // drawn while Shown: the acacia at TreeAt [x, y, z, turn about y, size]; the body at BodyAt [x, y, z, turn about x, about y,
        // about z, size, size in y] (Euler XYZ); on it the four legs moved (LEGS[q][0], .06, LEGS[q][1]) and turned LegX[q] about x
        // then LegZ[q] about z, the tail moved (-.15, .08, 0) and turned TailX about x then TailZ about z, the jaw moved (.15, .07, 0)
        // and turned JawZ about z
        public bool Shown;
        public double TailX, TailZ, JawZ;
        public readonly double[] TreeAt = new double[5], BodyAt = new double[8], LegX = new double[4], LegZ = new double[4];
        public static readonly double[][] LEGS = { new[] { .11, .045, 1 }, new[] { .11, -.045, -1 }, new[] { -.11, .045, -1 }, new[] { -.11, -.045, 1 } };
        readonly LandShape land; readonly Lands lands; readonly Agamas agm; readonly Sunbirds nkt; readonly Pangolin pgl;

        public Leopard(LandShape land, Lands lands, Agamas agm, Sunbirds nkt, Pangolin pgl, int seed = 461)
        {
            this.land = land; this.lands = lands; this.agm = agm; this.nkt = nkt; this.pgl = pgl;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        // leoGood(x, z): open ground on the tree's step
        public bool Good(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
            return nkt.Good(x, z) && land.Heights[land.Idx(i, j)] == Lv;
        }

        // leoFar(x, z)
        public bool Far(double x, double z) => pgl.Far(x, z) && !(pgl.Init && TerraMath.JsHypot(x - pgl.X, z - pgl.Z) < 2.5);

        // leoW(lx, ly, lz): a point of the tree's own frame in the world
        public double[] W(double lx, double ly, double lz)
        {
            double c = Math.Cos(Ty), sn = Math.Sin(Ty);
            return new[] { X + TREE * (lx * c - lz * sn), Y + ly * TREE, Z + TREE * (lx * sn + lz * c) };
        }

        // leoSite()
        void Site()
        {
            Sites++;
            double[] best = null; double bs = -1e9;
            Array.Clear(Why, 0, Why.Length);
            for (int j = PH3; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    if (land.Region[land.Idx(i, j)] != 7) continue;
                    Why[0]++;
                    double x = i + .5, z = j + .5;
                    if (!nkt.Good(x, z)) continue;
                    Why[1]++;
                    if (!Far(x, z)) continue;
                    Why[2]++;
                    int lv = land.Heights[land.Idx(i, j)], op = 0;
                    for (int b = -1; b <= 1; b++) for (int a = -1; a <= 1; a++) if ((a != 0 || b != 0) && agm.Good(x + a, z + b) && land.Heights[land.Idx(i + a, j + b)] == lv) op++;
                    if (op < 5) continue;
                    Why[3]++;
                    if (nkt.Trees(x, z, 1.4).Count > 0) continue;
                    int nt = nkt.Trees(x, z, 2.8).Count;
                    if (nt < 1 || nt > 7) continue;
                    Why[4]++;
                    double sc = op + Math.Min(nt, 4) + .01 * TerraMath.Hash(i * 2.3, j * 1.7);
                    if (sc > bs) { bs = sc; best = new[] { x, z }; }
                }
            if (best == null) { Init = false; return; }   // «Нет места для леопарда»
            X = best[0]; Z = best[1]; Lv = land.Heights[land.Idx((int)Math.Floor(X), (int)Math.Floor(Z))]; Y = land.Underfoot(X, Z);
            double ba = 0, bo = -1;
            for (int q = 0; q < 8; q++)
            {
                double a = q * .785, ex = X + Math.Cos(a) * 1.1, ez = Z + Math.Sin(a) * 1.1, sx = X + Math.Cos(a + 1.571) * .75, sz = Z + Math.Sin(a + 1.571) * .75;
                double o = (agm.Good(ex, ez) ? 1 : 0) + (Good(sx, sz) ? 2 : 0) + 1.5 * Math.Cos(a - .8) + .01 * TerraMath.Hash(a, X);
                if (o > bo) { bo = o; ba = a; }
            }
            Ty = ba;
            var L = W(.55, .545, 0); Px = L[0]; Pz = L[2]; Py = L[1] - .02 * SIZE; H = Ty; Pitch = 0; Lie = 1; St = Doing.Lie; T = 40 + Rand() * 20; Init = true;
        }

        public bool Ok() => lands.LandOpen(7) && Init && CamDist() < 30 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 14;   // leoOk

        // leoDown() (G.leoDown): false when there is no leopard or it is not lying on the limb
        public bool Down()
        {
            if (!Init) return false;                // «Нет леопарда»
            if (St != Doing.Lie) return false;      // «Леопард занят»
            T = 0;
            return true;
        }

        // leoPts(): up to 3 spots .8–1.3 out on open ground
        List<double[]> Pts()
        {
            var o = new List<double[]>(); double a0 = Rand() * 6.283;
            for (int q = 0; q < 3; q++)
                for (int tr = 0; tr < 6; tr++)
                {
                    double a = a0 + q * 2.1 + (Rand() - .5) * .8, r = .8 + Rand() * .5, x = X + Math.Cos(a) * r, z = Z + Math.Sin(a) * r;
                    if (Good(x, z)) { o.Add(new[] { x, z }); break; }
                }
            return o;
        }

        static double Wr(double a) => Math.Atan2(Math.Sin(a), Math.Cos(a));

        double Turn(double th, double r, double d)
        {
            double dh = Wr(th - H); H += dh * Math.Min(1, d * r);
            return Math.Abs(dh);
        }

        // a step toward (tx, tz) at sp, at the height ty2 when it is given; true when there
        bool Walk(double tx, double tz, double? ty2, double sp, double d)
        {
            double dx = tx - Px, dz = tz - Pz, L = TerraMath.JsHypot(dx, dz);
            if (L < .015) { Px = tx; Pz = tz; if (ty2.HasValue) Py = ty2.Value; return true; }
            if (Turn(Math.Atan2(dz, dx), 5, d) < .7) { double v = Math.Min(L, sp * d); Px += dx / L * v; Pz += dz / L * v; Leg += v * 26; }
            if (ty2.HasValue) Py = ty2.Value;
            return false;
        }

        // a smooth move to B over dur s, to the heading h1 and the pitch p1; true when done
        bool LerpTo(double[] B, double dur, double h1, double p1, double d)
        {
            if (!HasA) { HasA = true; Ax = Px; Ay = Py; Az = Pz; Ah = H; Ap = Pitch; }
            U = Math.Min(1, U + d / dur); double f = U * U * (3 - 2 * U);
            Px = Ax + (B[0] - Ax) * f; Py = Ay + (B[1] - Ay) * f; Pz = Az + (B[2] - Az) * f; H = Ah + Wr(h1 - Ah) * f; Pitch = Ap + (p1 - Ap) * f; Leg += d * 6;
            if (U >= 1) { HasA = false; U = 0; return true; }
            return false;
        }

        void Fresh() { U = 0; HasA = false; }

        // updateLeo461(dt, t)
        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; } Shown = false; return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || !nkt.Good(X, Z)) Site(); }
            bool on = Ok();
            K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Shown = false; return; }
            double S = SIZE * K, ty = Ty, HS = .09 * SIZE, top = Y + .545 * TREE;
            bool near = CamDist() < 22 && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 9;
            if (!Hold)
            {
                Tt += d; Jaw = Jt > 0 ? Math.Sin(Math.Min(1, (1.6 - Jt) / 1.6) * Math.PI) : 0; Jt = Math.Max(0, Jt - d);
                switch (St)
                {
                    case Doing.Lie:
                        Lie = Math.Min(1, Lie + d * 1.6); Turn(ty, 2, d);
                        if ((Yt -= d) <= 0) { Yt = 8 + Rand() * 6; Jt = 1.6; Yawns++; if (near) Tone?.Invoke(180, .5, .02, "sawtooth", -60, 0); }
                        if ((T -= d) <= 0) { St = Doing.Rise; Jt = 0; }
                        break;
                    case Doing.Rise:
                        Lie = Math.Max(0, Lie - d * 1.6); if (Lie == 0) St = Doing.ToJ;
                        break;
                    case Doing.ToJ:
                        { var J = W(.12, .545, 0); if (Walk(J[0], J[2], top + HS, .2, d)) { St = Doing.TurnDown; Fresh(); } }
                        break;
                    case Doing.TurnDown:
                        if (LerpTo(W(0, .5, .23), 1.1, ty + 1.571, -1.3, d)) { St = Doing.Down; Downs++; }
                        break;
                    case Doing.Down:
                        Py -= .3 * d; Leg += d * 8; if (Py <= Y + .12 * TREE) { St = Doing.Land; Fresh(); }
                        break;
                    case Doing.Land:
                        {
                            var G = W(0, 0, .5);
                            if (LerpTo(new[] { G[0], land.Underfoot(G[0], G[2]) + HS, G[2] }, .7, ty + 1.571, 0, d)) { P = Pts(); Pi = 0; St = P.Count > 0 ? Doing.Prowl : Doing.ToBase; T = 0; }
                        }
                        break;
                    case Doing.Prowl:
                        if (T > 0) { T -= d; if (T <= 0) { Pi++; Prowls++; if (Pi >= P.Count) St = Doing.ToBase; } }
                        else { var p = P[Pi]; if (Walk(p[0], p[1], null, .22, d)) T = 1; }
                        break;
                    case Doing.ToBase:
                        { var G = W(0, 0, .5); if (Walk(G[0], G[2], null, .22, d)) St = Doing.Face; }
                        break;
                    case Doing.Face:
                        if (Turn(ty - 1.571, 5, d) < .05) { St = Doing.ClimbUp; Fresh(); }
                        break;
                    case Doing.ClimbUp:
                        if (LerpTo(W(0, .12, .23), .7, ty - 1.571, 1.3, d)) St = Doing.Up;
                        break;
                    case Doing.Up:
                        Py += .35 * d; Leg += d * 8; if (Py >= Y + .5 * TREE) { St = Doing.Over; Fresh(); }
                        break;
                    case Doing.Over:
                        { var J = W(.12, .545, 0); J[1] = top + HS; if (LerpTo(J, 1.1, ty, 0, d)) St = Doing.Out; }
                        break;
                    case Doing.Out:
                        { var L = W(.55, .545, 0); if (Walk(L[0], L[2], top + HS, .2, d)) St = Doing.Settle; }
                        break;
                    case Doing.Settle:
                        Turn(ty, 4, d); Lie = Math.Min(1, Lie + d * 1.6);
                        if (Lie == 1)
                        {
                            St = Doing.Lie; T = 40 + Rand() * 20; Ups++;
                            if (!Said && near && K > .5) { Said = true; if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f); }
                        }
                        break;
                }
                if (St == Doing.Rise || St == Doing.Settle || St == Doing.Lie) Py = top + HS * (1 - Lie) - .02 * SIZE * Lie;
                if (St == Doing.Prowl || St == Doing.ToBase || St == Doing.Face)
                {
                    Py = land.Underfoot(Px, Pz) + HS; MaxOff = Math.Max(MaxOff, TerraMath.JsHypot(Px - X, Pz - Z)); MinY = Math.Min(MinY, Py - land.Underfoot(Px, Pz));
                }
            }
            Shown = true;
            TreeAt[0] = X; TreeAt[1] = Y - .02; TreeAt[2] = Z; TreeAt[3] = -ty; TreeAt[4] = TREE * K;
            double li = Lie, gait = Math.Sin(Leg), br = .012 * Math.Sin(Tt * 1.8) * li;
            BodyAt[0] = Px; BodyAt[1] = Py; BodyAt[2] = Pz; BodyAt[3] = 0; BodyAt[4] = -H; BodyAt[5] = Pitch; BodyAt[6] = S; BodyAt[7] = S * (1 + br);
            for (int q = 0; q < 4; q++)
            {
                double sd = LEGS[q][1] > 0 ? 1 : -1;
                LegX[q] = sd * (.35 + .05 * Math.Sin(Tt * 1.1 + q)) * li; LegZ[q] = .5 * gait * LEGS[q][2] * (1 - li);
            }
            TailZ = li * .18 * Math.Sin(Tt * 1.3) + (1 - li) * (-1.75 + .2 * Math.Sin(Tt * 3));
            TailX = li * .25 * Math.Sin(Tt * .9) + (1 - li) * .15 * Math.Sin(Tt * 2.2);
            JawZ = -.6 * Jaw;
        }
    }
}
