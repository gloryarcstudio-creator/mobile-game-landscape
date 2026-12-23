// The juggler (step U580), the prototype's updateJuggler198 (JG, jgStart, jgHand, jgPose, jgWatch): in the summer by day (eve under .5), not
// in rain or a storm over .2, the camera within 40. The nearest free resident within 30 walks to a lawn cell within 6 of the view with a
// house within 6, on screen, nothing tall before it. States: go → prep 1 s (turns three-quarters to the camera) → play 14–19 s → bow 2.3 s.
// Three balls in a cascade: a throw every TAU by each hand in turn, 2.2 TAU in the air; at the end they land and stay in the hands. The
// sleeves run from the shoulders to the hands, in the resident's own colour. Every 1.4 s a free resident within 9 may come to watch (four
// at most, .8 round him); they face him and hop as he bows. The first show near the view goes in the chronicle, with a message. The sounds
// are not ported, their random is kept. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Juggler : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "prep", "play", "bow" };
        const double TAU = .28, FLY = 2.2 * TAU, HIGH = .3, IN = .06, OUT = .16, HY = .26, HZ = .17; const int NEVER = 1000000000;
        static readonly double[][] BALLS = { Evening.Lin(0xe23b2e), Evening.Lin(0xf2c230), Evening.Lin(0x2f6fd6) };
        const string WATCH = "jgwatch";
        protected override string Hook => "juggle198";
        public sealed class Watcher { public Folk.Person F; public double X, Z, E, Fx, Fz; public bool Here, Gone; }
        public readonly List<Watcher> Viewers = new List<Watcher>();
        public double Face, Last, Wt; public int Throws, Catches, Stop = NEVER;      // the way he faces, how long he throws, to the next watcher; the first throw that does not come
        readonly int[] landed = { -1, -1, -1 }; double[] sleeve = { 1, 1, 1 };
        public readonly Part Balls, Arms;

        public Juggler(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 198) : base(land, lands, sites, folk, seed)
        {
            Cool = 60; Balls = NewTinted("rs_jg_ball", 3, true); Arms = NewTinted("rs_jg_arm", 2, false);
        }

        public bool Ok() => EveNow < .5 && !(Wet > .2) && CamDist() < 40;   // jgOk

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            double tx = CamX(), tz = CamZ(); var u = ToCam(); int ci = (int)Math.Floor(tx), cj = (int)Math.Floor(tz); var L = new List<int>(); var cost = new Dictionary<int, double>(); var houses = sites.List.FindAll(b => b.T == "house" && b.Done);
            for (int j = cj - 6; j <= cj + 6; j++)
                for (int i = ci - 6; i <= ci + 6; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j); if (!Lawn(c) || !houses.Exists(b => Math.Abs(b.I + 1 - i) <= 6 && Math.Abs(b.J + 1 - j) <= 6) || !OnView(i + .5, land.StandY(i + .5, j + .5), j + .5, .75, .75)) continue;
                    cost[c] = Hyp(i + .5 - tx, j + .5 - tz) + Rand() * 1.5 + (Seen(c, u[0], u[1]) ? 0 : 5); L.Add(c);
                }
            Sort(L, (a, b) => cost[a] - cost[b]); SeenFirst(L, 4, c => c);
            for (int s = 0; s < Math.Min(4, L.Count); s++)
            {
                int c = L[s]; double cx = c % land.W + .5, cz = c / land.W + .5; Folk.Person f = null; double least = 30;
                foreach (var p in folk.People) { if (!folk.SceneFree(p) || folk.CellOf(p) == c) continue; double d = Hyp(p.X - cx, p.Z - cz); if (d < least) { least = d; f = p; } }
                if (f == null) return false;
                var way = WayTo(f, c); if (way == null || way.Count == 0) continue;
                U = 0; Throws = Catches = 0; Wt = 2; Viewers.Clear(); Stop = NEVER; landed[0] = landed[1] = landed[2] = -1; sleeve = Evening.Lin(f.Col); Call(f, way, c); return true;
            }
            return false;
        }

        public override bool Holds(Folk.Person f) => base.Holds(f) || Viewers.Exists(o => o.F == f && !o.Gone);
        public override bool Arrive(Folk.Person f)
        {
            if (f.Next != WATCH) return base.Arrive(f);
            f.State = "idle"; f.Next = "idle"; f.Wait = 99; var o = Viewers.Find(q => q.F == f && !q.Gone); if (o != null) { o.Here = true; o.Fx = f.X; o.Fz = f.Z; o.E = 0; }
            return true;
        }

        void Let(Folk.Person f, string next)
        {
            if (f == null || !folk.People.Contains(f)) return;
            f.RotX = 0; f.SitY = 0; f.Wait = Math.Min(f.Wait, .5 + Rand()); if (f.Next == next && f.State == "walk") f.Next = "idle";
        }
        void End() { Let(F, Hook); foreach (var o in Viewers) if (!o.Gone) Let(o.F, WATCH); F = null; Viewers.Clear(); St = "off"; Cool = Math.Max(Cool, 220 + Rand() * 120); Hide(); }

        // jgWatch: the next place round him, for the nearest free resident who can get there in 25 steps
        void CallWatcher()
        {
            int k = Viewers.Count; if (k >= 4) return;
            double a = Face + (k % 2 != 0 ? -1 : 1) * (1.2 + (k >> 1) * .55); var o = new Watcher { X = X + Math.Sin(a) * .8, Z = Z + Math.Cos(a) * .8 }; int c = CellAt(o.X, o.Z);
            if (!Yard(c, land.Heights[C])) { o.Gone = true; Viewers.Add(o); return; }
            var L = folk.People.FindAll(w => w != F && folk.SceneFree(w) && folk.CellOf(w) != c && Hyp(w.X - X, w.Z - Z) < 9); Sort(L, (p, q) => Hyp(p.X - X, p.Z - Z) - Hyp(q.X - X, q.Z - Z));
            for (int s = 0; s < Math.Min(3, L.Count); s++)
            {
                var way = folk.PathTo(folk.CellOf(L[s]), c, 25); if (way == null || way.Count == 0 || way.Count > 25) continue;
                o.F = L[s]; Viewers.Add(o); folk.Send(o.F, way, WATCH); return;
            }
        }

        // jgHand: a hand (0 left, 1 right) in his frame: out with the ball it caught, back inside to throw
        static double[] Hand(int side, double tt)
        {
            double sg = side != 0 ? 1 : -1, p = ((tt / TAU - side) % 2 + 2) % 2; if (p < 1.2) { double u = p / 1.2; return new[] { sg * (IN + (OUT - IN) * u), HY + .03 * Math.Sin(Math.PI * u) }; }
            double v = (p - 1.2) / .8; return new[] { sg * (OUT + (IN - OUT) * v), HY - .035 * Math.Sin(Math.PI * v) };
        }

        // jgPose: where the hands and the balls are tt after the first throw (under 0: at rest)
        void Pose(double tt, double[][] hands, double[][] balls)
        {
            double T = tt / TAU; var held = new[] { new List<int>(), new List<int>() };
            for (int sd = 0; sd < 2; sd++)
            {
                double rx = (sd != 0 ? 1 : -1) * .1, ry = HY - .03; if (tt < 0) { hands[sd] = new[] { rx, ry }; continue; }
                var h = Hand(sd, tt); double k = Stop < NEVER ? Math.Max(0, Math.Min(1, (T - Stop - 1.25) / 1.2)) : 0; hands[sd] = new[] { h[0] + (rx - h[0]) * k, h[1] + (ry - h[1]) * k };
            }
            for (int b = 0; b < 3; b++)
            {
                int n = -1; if (tt >= 0) { n = Math.Min((int)Math.Floor(T), Stop - 1); n -= ((n - b) % 3 + 3) % 3; }
                if (n < 0) { held[b == 1 ? 1 : 0].Add(b); continue; }
                double s = tt - n * TAU; int from = n % 2, sa = from != 0 ? 1 : -1;
                if (s < FLY) { double u = s / FLY; balls[b] = new[] { sa * IN + (-sa * OUT - sa * IN) * u, HY + .02 + 4 * HIGH * u * (1 - u) }; }
                else { held[1 - from].Add(b); if (landed[b] != n) { landed[b] = n; Catches++; if (NearCam(C)) Beep(300 + b * 25, .035, .004, "triangle", 240); } }
            }
            for (int sd = 0; sd < 2; sd++) for (int k = 0; k < held[sd].Count; k++) balls[held[sd][k]] = new[] { hands[sd][0] + (sd != 0 ? 1 : -1) * .034 * k, hands[sd][1] + .02 - .01 * k };   // two in a hand lie side by side
        }

        public override void Update(double dt, double t)
        {
            if (St == "off") { Hide(); if (Ok() && (Cool -= dt) <= 0) Cool = Start(false) ? 220 + Rand() * 120 : 25; return; }
            var f = F; if (St == "go" ? Lost(dt) : Gone || f.State != "idle") { End(); return; }
            Folk.Drawn(f, out double x, out double y, out double z);   // as the last frame drew him
            if (St == "go") { if (!Arr) return; St = "prep"; U = 0; X = f.X; Z = f.Z; Last = 14 + Rand() * 5; Face = Math.Atan2(CamPX() - f.X, CamPZ() - f.Z) + (Rand() < .5 ? .45 : -.45); }
            f.Wait = 99; U += dt; double e = U, tt = -1, size = 1; bool near = NearCam(C); f.Rot += Wrap(Face - f.Rot) * Math.Min(1, dt * 6);
            if (St == "prep") { f.RotX = 0; size = Math.Min(1, e / .4); if (e >= 1) { St = "play"; U = 0; } }
            else if (St == "play")
            {
                tt = e; f.RotX = -.04; if (Stop == NEVER && e > Last) Stop = (int)Math.Floor(e / TAU) + 1; Throws = Math.Min(Stop, (int)Math.Floor(e / TAU) + 1);
                if (!Said && e > 4 && near) { Said = true; Tell("juggle1", "Жонглёр подбрасывает три мячика, жители собираются посмотреть"); }   // «К домам пришёл жонглёр»
                if ((Wt -= dt) <= 0) { Wt = 1.4; CallWatcher(); }
                if (Stop < NEVER && e > (Stop + 1.25) * TAU + 1.4) { St = "bow"; U = 0; if (near) for (int q = 0; q < 16; q++) Beep(1500 + Rand() * 900, .012, .004, "square", 1100, .15 + q * .07 + Rand() * .03); }   // the claps
            }
            else { tt = (Stop + 4) * TAU; f.RotX = Reduced ? 0 : .55 * Math.Sin(Math.PI * Math.Min(1, e / 1.3)); if (e >= 2.3) { End(); return; } }
            foreach (var o in Viewers)
            {
                var w = o.F; if (w == null || o.Gone) continue; if (!folk.People.Contains(w) || (o.Here ? w.State != "idle" : w.Next != WATCH)) { o.Gone = true; continue; }
                if (!o.Here) continue;
                w.Wait = 99; o.E += dt; double u = Math.Min(1, o.E / .6), q = u * u * (3 - 2 * u), dx = o.X - o.Fx, dz = o.Z - o.Fz; w.X = o.Fx + dx * q; w.Z = o.Fz + dz * q;
                w.Rot = u < .7 && Hyp(dx, dz) > .05 ? Math.Atan2(dx, dz) : Math.Atan2(X - w.X, Z - w.Z); w.SitY = St == "bow" && !Reduced ? .05 * Math.Abs(Math.Sin(Math.PI * U / .22)) : 0;
            }

            double[][] hands = new double[2][], balls = new double[3][]; Pose(tt, hands, balls); Hide(); var M = M4.Mul(M4.T(x, y, z), M4.RY(f.Rot), M4.RX(f.RotX));
            for (int b = 0; b < 3; b++) { var p = At(M, balls[b][0], balls[b][1], HZ); Balls.Add(M4.Mul(M4.T(p[0], p[1], p[2]), M4.S(size, size, size)), BALLS[b]); }
            for (int sd = 0; sd < 2; sd++) Arms.Add(M4.Stick(At(M, (sd != 0 ? 1 : -1) * .075, .27, .02), At(M, hands[sd][0], hands[sd][1] - .012, HZ - .01)), sleeve);
        }
    }
}
