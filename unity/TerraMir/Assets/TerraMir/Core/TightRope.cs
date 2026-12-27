// The tightrope walker (step U555), the prototype's updateRope220 (TRP, trpStart, trpWork, trpOk): in the summer, by day (eve under
// .6), not in rain or a storm over .2, the wind under .9, the camera within 44, a free resident (nearest within 25, a way of at most 40
// steps) goes to two trees (TreePairs), ties a rope between them at height .24 and walks along it with a long pole. A = trunk 1 + d (r +
// .12), B the same by trunk 2; the rope sags .035 sin(πq) under the walker. States: go (walking; the scene starts on arrival) → set .8 s
// (to A) → tie 1.6 s (faces the tree, the rope unrolls to tree 2) → climb .8 s (hops up) → balance 1.2 s → walk at .16 a second, rolling;
// past 55 % a scare: 1.4 s of a big sway on the spot → down .7 s at B → bow 1.4 s toward the camera → untie 1.6 s (the rope rolls back)
// → the resident is free. The scene ends early when a tree is felled. Other scenes leave its two trees alone meanwhile (Holds). The
// first crossing near the view goes in the chronicle, with a message. The sounds are not ported, their random is kept. Looks only,
// nothing is saved. The bands round the trunks, the rope's two parts and the pole are given as three.js matrices (16 numbers, column by
// column, prototype coordinates).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class TightRope : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public const string NEXT = "rope220";          // f.next while walking there
        public const string CHRON = "rope1";           // «Житель впервые прошёл по канату между деревьями»
        public const string SAY = "Канатоходец прошёл по канату между деревьями!";
        const double H = .24, SPEED = .16;             // TRP_H
        public static readonly string[] STATES = { "off", "go", "set", "tie", "climb", "balance", "walk", "down", "bow", "untie" };
        public Func<double> Rand;                      // Math.random
        public Func<bool> Season;                      // late spring to early autumn (null: yes; the game keeps the summer)
        public Func<double> Eve, WetK, WindS;          // eve; weather.k in rain or a storm, else 0; wind.s
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 35;
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public bool Reduced;                           // reducedMotion

        // TRP
        public string St = "off";
        public double Cool = 70, U, Dur = 1, W, Gl, Roll, At, Sc, Sx, Sz, Ax, Az, Bx, Bz, L = 1;   // At: p, how far along the rope
        public int K;
        public bool Arr, Said, Scared;
        public Folk.Person F;
        public TreePairs.Pair P;
        // drawn
        public int Bands, Ropes;
        public bool PoleOn;
        public readonly double[][] Band = { new double[16], new double[16] }, Rope = { new double[16], new double[16] };
        public readonly double[] Pole = new double[16];

        readonly LandShape land; readonly Lands lands; readonly Folk folk; readonly TreePairs pairs;

        public TightRope(LandShape land, Lands lands, Folk folk, TreePairs pairs, int seed = 220)
        {
            this.land = land; this.lands = lands; this.folk = folk; this.pairs = pairs;
            var r = new Random(seed); Rand = r.NextDouble;
        }

        static double SStep(double a, double b, double v) { double k = Math.Max(0, Math.Min(1, (v - a) / (b - a))); return k * k * (3 - 2 * k); }
        static double Hyp(double a, double b) => TerraMath.JsHypot(a, b);
        static double Sag(double q) => .035 * Math.Sin(Math.PI * Math.Max(0, Math.Min(1, q)));   // trpSag
        bool NearCam(int c) => Hyp(c % land.W + .5 - CamX(), c / land.W + .5 - CamZ()) < 12 && CamDist() < 40;
        bool Standing(int c) => land.Obj[c] == Flora.T_TREE && !lands.Hidden(c);

        // a tree the rope is tied to
        public bool Holds(int c) => St != "off" && P != null && (P.C1 == c || P.C2 == c);

        // trpOk
        public bool Ok() => (Season == null || Season()) && (Eve != null ? Eve() : 0) < .6 && !((WetK != null ? WetK() : 0) > .2) && (WindS != null ? WindS() : 0) < .9 && CamDist() < 44;

        // the folk's arrival (Folk.SceneArrive): true when it was ours
        public bool Arrive(Folk.Person f)
        {
            if (f.Next != NEXT) return false;
            f.State = "idle"; f.Next = "idle"; f.Wait = 99; if (f == F) Arr = true;
            return true;
        }

        // trpStart
        public bool Start(bool any)
        {
            if (St != "off") return false;
            if (!any && !Ok()) return false;
            var list = pairs.Find(any);
            for (int s = 0; s < Math.Min(5, list.Count); s++)
            {
                var S = list[s]; double cx = S.Cn % land.W + .5, cz = S.Cn / land.W + .5;
                Folk.Person w = null;   // the first of the nearest, as the stable sort gives
                foreach (var f in folk.People) if (Hyp(f.X - cx, f.Z - cz) < 25 && (w == null || Hyp(f.X - cx, f.Z - cz) - Hyp(w.X - cx, w.Z - cz) < 0) && !folk.CutOff(folk.CellOf(f), S.Cn) && folk.SceneFree(f)) w = f;
                if (w == null) { if (folk.Zones) continue; return false; }
                int goal = S.Cn; var path = folk.PathTo(folk.CellOf(w), goal, 40);
                if (path == null || path.Count > 40) continue;
                Ax = S.Ax + S.Dx * (S.R1 + .12); Az = S.Az + S.Dz * (S.R1 + .12); Bx = S.Bx - S.Dx * (S.R2 + .12); Bz = S.Bz - S.Dz * (S.R2 + .12);
                St = "go"; F = w; Arr = false; P = S; L = Hyp(Bx - Ax, Bz - Az); At = 0; U = 0; Dur = 1; Gl = 0; Roll = 0; Sc = 0; Scared = false; Said = false; W = 0; K++;
                folk.Send(w, path, NEXT);
                return true;
            }
            return false;
        }

        // trpRelease, trpEnd
        void End()
        {
            var f = F;
            if (f != null && folk.People.Contains(f))
            {
                f.RotX = 0; f.RotZ = 0; f.SitY = 0; f.Wait = Math.Min(f.Wait, .6 + Rand());
                if (f.Next == NEXT && f.State == "walk") f.Next = "idle";
            }
            F = null; St = "off"; Cool = 300 + Rand() * 120; Bands = Ropes = 0; PoleOn = false;
        }
        void Next(string st, double dur) { St = st; U = 0; Dur = dur; }

        double Span => Hyp(P.Bx - P.Ax, P.Bz - P.Az) - P.R1 - P.R2;                              // Lr: trunk to trunk
        double QOf(double x, double z) => ((x - P.Ax) * P.Dx + (z - P.Az) * P.Dz - P.R1) / Span;   // how far along the rope a point is
        double RopeY(double x, double z) => P.Y0 + H - Sag(QOf(x, z)) - land.StandY(x, z);

        // trpWork
        void Work(Folk.Person f, double dt, double t)
        {
            U += dt;
            double e = Math.Min(1, U / Dur), sk = e * e * (3 - 2 * e), m = Reduced ? .4 : 1, fa = Math.Atan2(P.Dx, P.Dz), roll = 0, tilt = 0, ry = f.Rot, sit = 0;
            bool near = NearCam(P.Cn) && CamDist() < 36;
            if (St == "set")
            {
                f.X = Sx + (Ax - Sx) * sk; f.Z = Sz + (Az - Sz) * sk; ry = Math.Atan2(Ax - Sx, Az - Sz); if (ry == 0) ry = fa + Math.PI;
                if (e >= 1) Next("tie", 1.6);
            }
            else if (St == "tie")
            {
                ry = fa + Math.PI; tilt = .12; Gl = SStep(.15, 1, e);
                if (m > .5 && Math.Floor(U / .4) != Math.Floor((U - dt) / .4) && near) this.Beep(420 + Rand() * 80, .04, .004, "triangle");   // a knot
                if (e >= 1) Next("climb", .8);
            }
            else if (St == "climb")
            {
                ry = fa; sit = RopeY(f.X, f.Z) * sk + Math.Sin(Math.PI * e) * .07 * m; tilt = e < .3 ? .2 * (1 - e / .3) : 0;
                if (e >= 1) Next("balance", 1.2);
            }
            else if (St == "balance")
            {
                ry = fa; sit = RopeY(f.X, f.Z); roll = (.14 * Math.Sin(t * 4.2) * (1 - e) + .05 * Math.Sin(t * 2.3)) * m;
                if (e >= 1) { Next("walk", L / SPEED); At = 0; }
            }
            else if (St == "walk")
            {
                ry = fa;
                if (Sc > 0) { Sc -= dt; double k = Sc / 1.4; roll = .3 * Math.Sin(t * 7) * Math.Sin(Math.PI * (1 - k)) * m; }
                else
                {
                    At = Math.Min(1, At + dt * SPEED / L);
                    if (!Scared && At > .55) { Scared = true; Sc = 1.4; if (near) this.Beep(700, .25, .008, "sine", 420); }
                    roll = (.08 * Math.Sin(t * 2.3 + 1) + .05 * Math.Sin(t * 5.1)) * m;
                }
                f.X = Ax + (Bx - Ax) * At; f.Z = Az + (Bz - Az) * At; sit = RopeY(f.X, f.Z) + Math.Abs(Math.Sin(At * L / .09 * Math.PI)) * .006 * m;
                if (At >= 1 && Sc <= 0)
                {
                    Next("down", .7);
                    if (!Said && NearCam(P.Cn)) { Said = true; if (ChronOnce == null || ChronOnce(CHRON)) Toast?.Invoke(SAY, 3.2f); }
                }
            }
            else if (St == "down")
            {
                ry = fa; f.X = Bx; f.Z = Bz; sit = RopeY(f.X, f.Z) * (1 - sk) + Math.Sin(Math.PI * e) * .06 * m; tilt = e > .7 ? .25 * (e - .7) / .3 : 0;
                if (e >= 1) { Next("bow", 1.4); if (near) { this.Beep(660, .12, .01, "triangle"); this.Beep(880, .2, .01, "triangle", 0, .13); } }
            }
            else if (St == "bow")
            {
                var u = pairs.U(); ry = Math.Atan2(u[0], u[1]); tilt = .55 * Math.Sin(Math.PI * Math.Min(1, e * 1.4)) * m + .25 * (1 - Math.Min(1, e * 4));
                if (e >= 1) Next("untie", 1.6);
            }
            else if (St == "untie")
            {
                ry = fa; tilt = .1; Gl = 1 - SStep(0, .85, e);
                if (e >= 1) { End(); return; }
            }
            f.SitY = Math.Max(0, sit);
            double d = ry - f.Rot; d = Math.Atan2(Math.Sin(d), Math.Cos(d)); f.Rot += d * Math.Min(1, dt * (St == "walk" || St == "balance" ? 12 : 7));
            Roll += (roll - Roll) * Math.Min(1, dt * 10); f.RotZ = Roll; f.RotX += (tilt - f.RotX) * Math.Min(1, dt * 8);
        }

        public void Update(double dt, double t)
        {
            if (St == "off")
            {
                if ((Cool -= dt) <= 0) { Cool = 25; if (Ok() && Start(false)) Cool = 300; }
                return;
            }
            if (!Standing(P.C1) || !Standing(P.C2)) { End(); return; }
            var f = F; bool gone = f == null || !folk.People.Contains(f);
            double gx = 0, gy = 0, gz = 0; if (!gone) Folk.Drawn(f, out gx, out gy, out gz);   // f.g.position: where the figure stood when the frame began
            if (St == "go")
            {
                if (gone || (W += dt) > 60 || !Arr && f.Next != NEXT) { End(); return; }
                if (Arr) { Sx = f.X; Sz = f.Z; Next("set", .8); W = 0; }
            }
            else
            {
                if (gone || f.State != "idle") { End(); return; }
                Work(f, dt, t); if (St == "off") return;
            }
            // the bands round the trunks, the rope (two parts, sagging under the walker), the pole
            double w1x = P.Ax + TerraMath.Wdx(P.Ax, P.Az), w1z = P.Az + TerraMath.Wdz(P.Ax, P.Az), w2x = P.Bx + TerraMath.Wdx(P.Bx, P.Bz), w2z = P.Bz + TerraMath.Wdz(P.Bx, P.Bz), yR = P.Y0 + H, r1 = P.R1, r2 = P.R2;
            if (land.Boles != null)      // step U1009: round the drawn trunks
            {
                double s1 = Flora.Place(land, P.C1, 1).Scale, s2 = Flora.Place(land, P.C2, 1).Scale; if (land.Boles.Middle(P.C1, s1, H, out double mx, out double mz)) { w1x += mx; w1z += mz; r1 = land.Boles.Bark(P.C1, s1, H, P.Dx, P.Dz); } if (land.Boles.Middle(P.C2, s2, H, out mx, out mz)) { w2x += mx; w2z += mz; r2 = land.Boles.Bark(P.C2, s2, H, -P.Dx, -P.Dz); }
            }
            double e1x = w1x + P.Dx * r1, e1z = w1z + P.Dz * r1, e2x = w2x - P.Dx * r2, e2z = w2z - P.Dz * r2;
            bool tied = St != "go" && St != "set"; Bands = Ropes = 0;
            if (tied) { Ring(Band[Bands++], w1x, yR, w1z, r1 + .006); if (!(Gl < .98)) Ring(Band[Bands++], w2x, yR, w2z, r2 + .006); }
            if (Gl > .01 && tied)
            {
                double q = .5, sg = .012;
                if (St == "climb" || St == "balance" || St == "walk" || St == "down")
                {
                    q = QOf(f.X, f.Z); double k = Math.Min(1, U / Dur * 1.5); sg = Sag(q) * (St == "climb" ? k : St == "down" ? 1 - k : 1);
                    sg = Math.Max(sg, .012 * Math.Sin(Math.PI * Math.Max(0, Math.Min(1, q))));
                }
                double qq = Math.Min(q, Gl), px = e1x + (e2x - e1x) * qq, pz = e1z + (e2z - e1z) * qq;
                Seg(new[] { e1x, yR, e1z }, new[] { px, yR - sg * (qq / Math.Max(q, .001)), pz });
                if (Gl > q) Seg(new[] { px, yR - sg, pz }, new[] { e1x + (e2x - e1x) * Gl, yR - sg * (1 - (Gl - q) / Math.Max(1 - q, .001)), e1z + (e2z - e1z) * Gl });
            }
            PoleOn = tied;
            if (PoleOn)
            {
                bool low = St == "bow" || St == "tie" || St == "untie";
                double fx = Math.Sin(f.Rot), fz = Math.Cos(f.Rot), rx = fz, rz = -fx, ro = f.RotZ, hy = low ? .2 : .27;
                double cx = gx + fx * .05 - rx * Math.Sin(ro) * hy, cz = gz + fz * .05 - rz * Math.Sin(ro) * hy, cy = gy + Math.Cos(ro) * hy, ph = -ro * 1.6 + (Reduced ? 0 : Math.Sin(t * 3.1) * .03);
                double[] v = low ? new[] { fx * .3 + rx * .95, -.25, fz * .3 + rz * .95 } : new[] { rx * Math.Cos(ph), Math.Sin(ph), rz * Math.Cos(ph) };
                MushroomString.Seg(Pole, new[] { cx, cy, cz }, new[] { cx + v[0], cy + v[1], cz + v[2] }, 1, .8);
            }
        }

        void Seg(double[] a, double[] b)
        {
            double dx = b[0] - a[0], dy = b[1] - a[1], dz = b[2] - a[2];
            if (Math.Sqrt(dx * dx + dy * dy + dz * dz) < .01) return;
            MushroomString.Seg(Rope[Ropes++], a, b, 1);
        }

        static void Ring(double[] m, double x, double y, double z, double s)
        {
            Array.Clear(m, 0, 16); m[0] = m[10] = s; m[5] = m[15] = 1; m[12] = x; m[13] = y; m[14] = z;
        }
    }
}
