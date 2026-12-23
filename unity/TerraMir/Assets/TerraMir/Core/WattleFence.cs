// A wattle fence by a house (step U659), the prototype's updateWattle208 (WTL, wtlOk, wtlStart, wtlFinish): by day (eve under .5), not in rain over .2, the
// camera within 44 (on the page in the middle of spring, which this game does not have), on a level cell by a house (HomePatch; +8 a building and +3 a
// tree within 3 toward the camera). The resident works .17 behind the line of the fence, facing the camera: set .9 s → stakes 6 s (five, each driven in
// by three knocks of the mallet) → weave 16 s (eight rows of four rods, each row the other way, in and out between the stakes; the lower the row, the
// lower the resident bends) → done 1.4 s → off. A fence stays 300 s, then sinks in 5; at most three stand. The first one near the view goes in the
// chronicle, with a message. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class WattleFence : HomePatch
    {
        public static readonly string[] STATES = { "off", "go", "set", "stakes", "weave", "done" };
        const int STAKES = 5, ROWS = 8, MOST = 3; const double BACK = -.17;
        static readonly double[] AT = { -.36, -.18, 0, .18, .36 };   // WTL_X: the stakes along the fence
        static readonly double[][] ROD = { Evening.Lin(0x9a7a4c), Evening.Lin(0xb48e5c), Evening.Lin(0x86683e) };
        protected override string Hook => "wattle208";
        public sealed class Fence { public int C; public double X, Z, Ry, P, Age; public readonly double[] K = new double[STAKES]; }   // P: how much is woven; K: how far each stake is in
        public readonly List<Fence> Fences = new List<Fence>();
        public Fence Cur;
        public readonly Part Stake, Rod, Mallet;

        public WattleFence(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 208) : base(land, lands, sites, folk, seed)
        {
            Cool = 50; Stake = NewPart("rs_wt_stake", STAKES * MOST, true); Rod = NewTinted("rs_wt_rod", ROWS * 4 * MOST, true); Mallet = NewPart("rs_wt_mallet", 1, false);
        }

        public override bool Ok() => EveNow < .5 && !(Wet > .2) && CamDist() < 44;   // wtlOk

        protected override bool Spare(int c) => !Fences.Exists(q => q.C == c);
        protected override double Beyond(int i, int j, double[] u) => Behind(i, j, u[0], u[1]);
        protected override void Taken(double[] u)
        {
            if (Fences.Count >= MOST) Fences.RemoveAt(0);
            Ry = Math.Atan2(u[0], u[1]); Cur = new Fence { C = C, X = X, Z = Z, Ry = Ry }; Fences.Add(Cur);
        }

        void End()                                     // wtlFinish: what has been driven in stays
        {
            Free(.6, 1); F = null; St = "off"; Cool = 160 + Rand() * 100;
            if (Cur != null && Cur.P < 1 && Array.TrueForAll(Cur.K, v => v < .01)) Fences.Remove(Cur);
            Cur = null;
        }

        public override void Update(double dt, double t)
        {
            var was = F != null && St != "off" ? Body(F, true) : null;   // the resident as last drawn: the mallet is in its hands
            Hide();
            for (int q = Fences.Count - 1; q >= 0; q--)
            {
                var w = Fences[q]; if (w != Cur) w.Age += dt;
                if (w.Age > 305 || land.Obj[w.C] != 0 || land.Bld[w.C] != 0 || lands.Hidden(w.C)) Fences.RemoveAt(q);
            }
            if (St == "off") { if ((Cool -= dt) <= 0) { Cool = 20; if (Ok() && Start(false)) Cool = 200; } }
            else if (St == "go" ? Lost(dt) : Gone || F.State != "idle" || land.Obj[C] != 0 || land.Bld[C] != 0) End();
            else { if (St == "go" && Arr) { Next("set", .9); Sx = F.X; Sz = F.Z; } if (St != "go") Work(F, dt, was); }
            Draw();
        }

        void Work(Folk.Person f, double dt, double[] was)
        {
            U += dt; double e = Math.Min(1, U / Dur), x = 0, bend = 0, swing = -1; bool near = NearCam(C) && CamDist() < 38, walks = St == "set";
            if (St == "set")
            {
                var p = Pt(AT[0], BACK); double k = e * e * (3 - 2 * e); f.X = Sx + (p[0] - Sx) * k; f.Z = Sz + (p[1] - Sz) * k;
                if (e >= 1) { Next("stakes", 6); walks = false; }
            }
            else if (St == "stakes")
            {
                int s = Math.Min(STAKES - 1, (int)Math.Floor(U / 1.2)); double su = U - s * 1.2, from = AT[Math.Max(0, s - 1)]; x = from + (AT[s] - from) * (s > 0 ? Math.Min(1, su / .25) : 1);
                double knock = su < .3 ? 0 : Math.Min(3, Math.Floor((su - .3) / .3) + 1), ph = su < .3 ? 0 : (su - .3) % .3 / .3;
                Cur.K[s] = Math.Max(Cur.K[s], su < .25 ? .02 : Math.Min(1, (knock - 1 + Math.Min(1, ph * 3)) / 3 + .02)); for (int q = 0; q < s; q++) Cur.K[q] = 1;
                swing = su < .3 ? 0 : Math.Sin(Math.PI * ph); bend = .08; if (near && su >= .3 && ph < dt / .3 * 1.2 && knock <= 3) Beep(170 + s * 6, .05, .012, "square", 120);
                if (e >= 1) { for (int q = 0; q < STAKES; q++) Cur.K[q] = 1; Next("weave", 16); }
            }
            else if (St == "weave")
            {
                Cur.P = e; double g = Math.Min(31.999, e * 32), part = g % 1; int row = (int)Math.Floor(g / 4), s = (int)Math.Floor(g % 4); if (row % 2 != 0) s = 3 - s;
                x = AT[s] + (AT[s + 1] - AT[s]) * (row % 2 != 0 ? 1 - part : part); bend = .48 - .05 * row;
                if (near && part < dt / .5 * 1.5 && Rand() < .6) { double tone = 1200 + Rand() * 400; Beep(tone, .05, .002, "sawtooth", 900); }
                if (!Said && near && row >= 4) { Said = true; Tell("wattle1", "У дома плетут плетень из прутьев"); }   // «Житель впервые сплёл у дома плетень»
                if (e >= 1) { Cur.P = 1; Next("done", 1.4); }
            }
            else if (e >= 1) { End(); return; }
            if (!walks) { var p = Pt(x, BACK - (St == "done" ? .12 * e : 0)); f.X += (p[0] - f.X) * Math.Min(1, dt * 8); f.Z += (p[1] - f.Z) * Math.Min(1, dt * 8); }
            f.Rot = Ry; f.RotX += ((Reduced ? bend * .6 : bend) - f.RotX) * Math.Min(1, dt * 6);
            if (swing >= 0) Mallet.Add(M4.Mul(was, M4.T(.12, .22, .1), M4.RX(-f.RotX - .4 + 1.3 * swing)));
        }

        void Draw()
        {
            foreach (var w in Fences)
            {
                double down = .26 * Math.Max(0, w.Age - 300) / 5, y0 = land.StandY(w.X, w.Z), wx = TerraMath.Wdx(w.X, w.Z), wz = TerraMath.Wdz(w.X, w.Z), sn = Math.Sin(w.Ry), cs = Math.Cos(w.Ry);
                double[] On(double lx, double lz) => new[] { w.X + lx * cs + lz * sn + wx, w.Z - lx * sn + lz * cs + wz };
                for (int q = 0; q < STAKES; q++) { if (w.K[q] <= 0) continue; var p = On(AT[q], 0); Stake.Add(M4.Mul(M4.T(p[0], y0 + .1 * (1 - w.K[q]) - down, p[1]), M4.RY(w.Ry + q))); }
                for (int row = 0; row < ROWS; row++)
                    for (int n = 0; n < 4; n++)
                    {
                        double k = Math.Min(1, Math.Max(0, w.P * 32 - (row * 4 + n))); if (k <= 0) continue; bool back = row % 2 != 0; int s = back ? 3 - n : n, side = (row + s) % 2 != 0 ? 1 : -1;
                        double a = AT[s] - .01, b = AT[s + 1] + .01, l = (b - a) * k + (s == 0 || s == 3 ? .03 * k : 0), mid = back ? b + (s == 3 ? .03 : 0) - l / 2 : a - (s == 0 ? .03 : 0) + l / 2; var p = On(mid, side * .011);
                        Rod.Add(M4.Mul(M4.T(p[0], y0 + .04 + .027 * row - down, p[1]), M4.RY(w.Ry), M4.RZ(side * .03), M4.S(Math.Max(.001, l), 1, 1)), ROD[(row + n) % 3]);
                    }
            }
        }
    }
}
