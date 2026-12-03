// An African fish eagle by the warm land's lake (step U326), the prototype's updateOrl449 (ORL, orlTreeOk, orlTop, orlSite, orlOk,
// orlCall, orlFly, orlBez, orlHunt): every 8 s while it perches the place is checked: its tree is a grown tree of the warm land
// (not the weavers' or the lioness's, 1.5 from the hornbill's two trees and the bee-eaters' snag) whose trunk is 1.2–6 from the
// lake's fishing points (the lake's cells as the hippo's, 4×4 points each, .15 deep or more, 1.8 from the elephants' shore spot);
// 4 or more are needed; scored by the nearest point and .8 for each tree beside it. It stands on the crown top (swaying with it)
// and looks about; every 9–14 s it calls (head thrown back, a yelp and three short notes when near). Every 18–28 s it hunts: a
// fishing point 1.2 from the hippo (and not by the jacanas), a curving dive (1.5 a second, wings spread), the feet thrust at the
// water (.35 s, a splash of ten drops, a fish in the talons), a flapping climb back in a side loop (1.1 a second) and 5 s eating
// on the crown (the fish shrinks). Shown while land 7 is open, the view under 30 and the tree within 14 of it; it fades in and
// out. The chronicle and a message on the first catch seen near. Looks and sound only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class FishEagle
    {
        public const string CHRON = "orl449";       // «Орлан-крикун на Тёплой земле выхватил рыбу из озера»
        public const string SEEN_T = "Орлан поймал рыбу";
        public const double SIZE = 1.3;             // ORL_S
        public const int ND = 12;                   // orlD's count
        public Func<double> Rand;                   // Math.random
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;   // cam.tx, cam.tz, cam.dist
        public Func<double, double, bool> NearJacanas = (x, z) => false;          // JCN.init && within 1 of the jacanas (not yet here)
        public bool Hold;                           // frozen (G.orlHold)
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public Action<double, double, double, string, double, double> Tone;      // tone(f, dur, vol, type, end f, delay)

        public enum Doing { Perch, Dive, Grab, Climb, Eat }
        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz, L; }

        // ORL
        public double K, Chk, T = 4, Ht = 12, Ct = 5, U, Dur = 1, X, Y, Z, H, Pitch, Look, Lt = 2, Call, Fish, MinY = 99, HipD = 99, Tt;
        public int Sites, C = -1, Calls, Dives, Catches, Eats;
        public bool Init, Said;
        public Doing St;
        public List<double[]> F = new List<double[]>();   // the fishing points [x, z] in reach of the tree
        public double[] Fp, Fr, To, Mid;            // the point fished; the flight: from, to, the curve's middle
        public readonly List<Drop> Dr = new List<Drop>();
        // drawn while Shown: the body at BodyAt [x, y, z, turn about y, 0, tilt about z, size] (Euler YXZ); the head moved (.115,
        // .065, 0) on it, turned HeadY about y and HeadZ about z; while WingsShown the two wings moved (.01, .03, 0), the right
        // turned -WingA about x and the left WingA; while FishShown the fish moved (.01, -.09, 0), turned FishZ about z and sized
        // FishS; NDrop drops at DropAt [x, y, z, size]
        public bool Shown, WingsShown, FishShown;
        public int NDrop;
        public double HeadY, HeadZ, WingA, FishZ, FishS;
        public readonly double[] BodyAt = new double[7];
        public readonly double[][] DropAt = new double[ND][];
        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly Elephants ele; readonly Hippo bgm; readonly Weavers wvr; readonly Lioness lns; readonly Hornbill klo; readonly BeeEaters shk;

        public FishEagle(LandShape land, Lands lands, Folk folk, Elephants ele, Hippo bgm, Weavers wvr, Lioness lns, Hornbill klo, BeeEaters shk, int seed = 449)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.ele = ele; this.bgm = bgm; this.wvr = wvr; this.lns = lns; this.klo = klo; this.shk = shk;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int q = 0; q < ND; q++) DropAt[q] = new double[4];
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
            return new[] { x + TerraMath.Wdx(x, z), land.CurY[c] + 1.31 * tr[2], z + TerraMath.Wdz(x, z) };
        }

        // orlTreeOk(c)
        public bool TreeOk(int c)
        {
            if (land.Obj[c] != Flora.T_TREE || lands.Hidden(c) || Grown(c) <= .9 || land.Region[c] != 7) return false;
            if (wvr.Init && wvr.C == c) return false;
            if (lns.Init && Guide.CellAt(land, lns.Tree[0], lns.Tree[1]) == c) return false;
            var t = TrunkAt(c);
            if (klo.Init)
                foreach (int q in new[] { klo.C, klo.Fc })
                {
                    if (q < 0) continue;
                    var u = TrunkAt(q); if (TerraMath.JsHypot(t[0] - u[0], t[1] - u[1]) < 1.5) return false;
                }
            if (shk.Init && TerraMath.JsHypot(t[0] - shk.X, t[1] - shk.Z) < 1.5) return false;
            return true;
        }

        // orlTop(): where it stands, on the crown top
        public double[] Top()
        {
            var t = TreeTop(C); double sc = TrunkAt(C)[2];
            return new[] { t[0], t[1] + .16 * sc, t[2] };
        }

        // orlSite()
        public bool Site()
        {
            Sites++;
            double LX = Elephants.LX, LZ = Elephants.LZ;
            var pts = new List<double[]>();
            for (int j = (int)Math.Floor(LZ - 5); j <= (int)Math.Ceiling(LZ + 5); j++)
                for (int i = (int)Math.Floor(LX - 5); i <= (int)Math.Ceiling(LX + 5); i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (land.Region[c] != 7 || land.Heights[c] >= 2 || land.BridgeAt[c] != 0 || TerraMath.JsHypot(i + .5 - LX, j + .5 - LZ) >= 4.6) continue;
                    for (int b = 0; b < 4; b++)
                        for (int a = 0; a < 4; a++)
                        {
                            double x = i + .125 + a * .25, z = j + .125 + b * .25;
                            if (LandShape.WATER - land.SampleY(x, z) < .15) continue;
                            if (ele.Init && TerraMath.JsHypot(x - ele.Sp[0], z - ele.Sp[1]) < 1.8) continue;
                            pts.Add(new[] { x, z });
                        }
                }
            int best = -1; double bs = 1e9; List<double[]> bF = null;
            for (int j = (int)Math.Floor(LZ - 9); j <= (int)Math.Ceiling(LZ + 9); j++)
                for (int i = (int)Math.Floor(LX - 9); i <= (int)Math.Ceiling(LX + 9); i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (!TreeOk(c)) continue;
                    var t = TrunkAt(c);
                    var near = pts.FindAll(p => { double d = TerraMath.JsHypot(p[0] - t[0], p[1] - t[1]); return d >= 1.2 && d <= 6; });
                    if (near.Count < 4) continue;
                    double md = 9;
                    foreach (var p in near) md = Math.Min(md, TerraMath.JsHypot(p[0] - t[0], p[1] - t[1]));
                    int tn = 0;
                    for (int b = -1; b <= 1; b++)
                        for (int a = -1; a <= 1; a++)
                            if ((a != 0 || b != 0) && land.Inb(i + a, j + b) && land.Obj[land.Idx(i + a, j + b)] == Flora.T_TREE) tn++;
                    double sc = md + .8 * tn + .01 * TerraMath.Hash(i * 1.9, j * 2.7);
                    if (sc < bs) { bs = sc; best = c; bF = near; }
                }
            if (best < 0) { Init = false; return false; }   // «Нет дерева у озера для орлана»
            C = best; F = bF;
            var tp = Top(); X = tp[0]; Y = tp[1]; Z = tp[2];
            var tr = TrunkAt(best); H = Math.Atan2(LZ - tr[1], LX - tr[0]);
            St = Doing.Perch; T = 4; Fish = 0; Init = true;
            return true;
        }

        public bool Ok()   // orlOk
        {
            if (!lands.LandOpen(7) || !Init || CamDist() >= 30) return false;
            var t = TrunkAt(C); return TerraMath.JsHypot(t[0] - CamX(), t[1] - CamZ()) < 14;
        }

        // orlCall() (G.orlCall): false when there is no eagle or it is busy
        public bool CallOut()
        {
            if (!Init) return false;                // «Нет орлана»
            if (St != Doing.Perch || Call > 0) return false;   // «Занят»
            Call = 1.6; Calls++;
            if (K > .5 && CamDist() < 24)
            {
                Tone?.Invoke(1500, .32, .022, "triangle", -700, 0);
                for (int q = 0; q < 3; q++) Tone?.Invoke(1150, .09, .02, "triangle", -250, .45 + .17 * q);
            }
            return true;
        }

        // orlFly(to, lift, side, sp, st)
        void Fly(double[] to, double lift, double side, double sp, Doing st)
        {
            var f = new[] { X, Y, Z };
            double mx = (f[0] + to[0]) / 2, mz = (f[2] + to[2]) / 2, dx = to[0] - f[0], dz = to[2] - f[2], L = TerraMath.JsHypot(dx, dz);
            if (L == 0) L = 1;
            Fr = f; To = to; Mid = new[] { mx - dz / L * side, Math.Max(f[1], to[1]) + lift, mz + dx / L * side };
            U = 0; Dur = Math.Max(.8, (L + lift) / sp); St = st;
        }

        // orlBez(u)
        public double[] Bez(double u)
        {
            double[] a = Fr, m = Mid, b = To; double v = 1 - u;
            return new[] { v * v * a[0] + 2 * v * u * m[0] + u * u * b[0], v * v * a[1] + 2 * v * u * m[1] + u * u * b[1], v * v * a[2] + 2 * v * u * m[2] + u * u * b[2] };
        }

        // orlHunt() (G.orlHunt): false when there is no eagle, it is busy or the hippo is in the way of every point
        public bool Hunt()
        {
            if (!Init) return false;                // «Нет орлана»
            if (St != Doing.Perch) return false;    // «Занят»
            double hx = bgm.Init ? bgm.X : -99, hz = bgm.Init ? bgm.Z : -99;
            var ok = F.FindAll(p => TerraMath.JsHypot(p[0] - hx, p[1] - hz) >= 1.2 && !NearJacanas(p[0], p[1]));
            if (ok.Count == 0) return false;        // «Мешает бегемот»
            var pt = ok[(int)Math.Floor(Rand() * ok.Count)];
            Fp = pt; HipD = Math.Min(HipD, TerraMath.JsHypot(pt[0] - hx, pt[1] - hz)); Call = 0; Dives++;
            Fly(new[] { pt[0], LandShape.WATER + .05 * SIZE, pt[1] }, .5, 0, 1.5, Doing.Dive);
            return true;
        }

        public void Update(double dt, double t)
        {
            double d = Math.Max(0, dt);
            if (!lands.LandOpen(7)) { if (Init) { Init = false; K = 0; Dr.Clear(); } Blank(); return; }
            if ((Chk -= d) <= 0) { Chk = 8; if (!Init || (St == Doing.Perch && !TreeOk(C))) Site(); }
            bool on = Ok(); K = Math.Max(0, Math.Min(1, K + (on ? d : -d) * .9));
            if (!(K > 0) || !Init) { Blank(); return; }
            double S = SIZE * K, flap = 0, hp = 0, hy = 0, feet = 0; bool spread = false;
            if (!Hold)
            {
                Tt += d; Call = Math.Max(0, Call - d);
                if (St == Doing.Perch)
                {
                    var p = Top(); X = p[0]; Y = p[1]; Z = p[2]; Pitch = 0;
                    if ((Lt -= d) <= 0) { Lt = 1.5 + Rand() * 2.5; Look = (Rand() - .5) * 2.2; }
                    if ((Ct -= d) <= 0) { Ct = 9 + Rand() * 5; CallOut(); }
                    if ((Ht -= d) <= 0 && Call <= 0) { Ht = 18 + Rand() * 10; Hunt(); }
                }
                else if (St == Doing.Dive || St == Doing.Climb)
                {
                    U = Math.Min(1, U + d / Dur);
                    double[] p = Bez(U), qa = Bez(Math.Min(1, U + .02)), ra = Bez(Math.Max(0, U - .02));
                    X = p[0]; Y = p[1]; Z = p[2];
                    double hd = TerraMath.JsHypot(qa[0] - ra[0], qa[2] - ra[2]);
                    if (hd > 1e-4) H = Math.Atan2(qa[2] - ra[2], qa[0] - ra[0]);
                    Pitch = Math.Max(-.6, Math.Min(.6, Math.Atan2(qa[1] - ra[1], hd != 0 ? hd : 1e-4)));
                    if (St == Doing.Dive && U < .97) MinY = Math.Min(MinY, Y - Math.Max(LandShape.WATER, land.StandY(X, Z)));
                    if (U >= 1)
                    {
                        if (St == Doing.Dive)
                        {
                            St = Doing.Grab; T = .35; Fish = 1; Catches++;
                            for (int q = 0; q < 10; q++)
                            {
                                double a = q * .628;
                                Dr.Add(new Drop { X = X, Y = LandShape.WATER + .02, Z = Z, Vx = Math.Cos(a) * .5, Vy = .8 + Rand() * .5, Vz = Math.Sin(a) * .5, L = .7 });
                            }
                            if (K > .5 && CamDist() < 24)
                            {
                                Tone?.Invoke(260, .16, .03, "sine", -120, 0);
                                if (!Said && TerraMath.JsHypot(X - CamX(), Z - CamZ()) < 10)
                                {
                                    Said = true;
                                    if (ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(SEEN_T, 3.2f);
                                }
                            }
                        }
                        else { St = Doing.Eat; T = 5; Eats++; }
                    }
                }
                else if (St == Doing.Grab)
                {
                    if ((T -= d) <= 0) { var p = Top(); Fly(p, .9, (Rand() < .5 ? -1 : 1) * .8, 1.1, Doing.Climb); }
                }
                else
                {
                    var p = Top(); X = p[0]; Y = p[1]; Z = p[2]; Pitch = 0; Fish = Math.Max(0, T / 5);
                    if ((T -= d) <= 0) { St = Doing.Perch; Fish = 0; Ct = 4 + Rand() * 4; }
                }
                foreach (var q in Dr) { q.L -= d; q.Vy -= 3 * d; q.X += q.Vx * d; q.Y += q.Vy * d; q.Z += q.Vz * d; }
                Dr.RemoveAll(q => !(q.L > 0 && q.Y > LandShape.WATER - .05));
            }
            bool sits = St == Doing.Perch || St == Doing.Eat;
            if (sits)
            {
                hy = St == Doing.Perch ? Look : 0;
                if (Call > 0) { double e = Math.Sin(Math.PI * Math.Min(1, (1.6 - Call) / 1.6)); hp = 1.2 * e; hy = 0; }
                if (St == Doing.Eat) hp = -.9 + .35 * Math.Abs(Math.Sin(Tt * 4));
            }
            else if (St == Doing.Dive) { spread = true; flap = U > .8 ? .6 : .1 * Math.Sin(Tt * 3); feet = U > .75 ? 1 : 0; }
            else if (St == Doing.Grab) { spread = true; flap = .9; feet = 1; }
            else { spread = true; flap = .7 * Math.Sin(Tt * 9); feet = 0; }
            double tilt = St == Doing.Grab ? .9 : feet != 0 ? .5 * feet : 0;
            Shown = true;
            BodyAt[0] = X; BodyAt[1] = Y + (sits ? .075 * S : 0); BodyAt[2] = Z; BodyAt[3] = -H; BodyAt[4] = 0; BodyAt[5] = Pitch + tilt + (sits ? .35 : 0); BodyAt[6] = S;
            HeadY = hy; HeadZ = hp - (sits ? .35 : 0);
            WingsShown = spread; WingA = flap;
            FishShown = Fish > 0;
            if (FishShown) { FishS = Math.Max(.2, Fish); FishZ = .2 * Math.Sin(Tt * 9); }
            int n = 0;
            foreach (var q in Dr)
            {
                var o = DropAt[n++]; o[0] = q.X; o[1] = q.Y; o[2] = q.Z; o[3] = K;
                if (n >= ND) break;
            }
            NDrop = n;
        }

        void Blank() { Shown = WingsShown = FishShown = false; NDrop = 0; }
    }
}
