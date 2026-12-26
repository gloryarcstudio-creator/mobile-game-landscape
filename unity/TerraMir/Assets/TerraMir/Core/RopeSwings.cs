// The rope swing over the pond (step U620), the prototype's updateRopeSwings, rsSplash and the kidPose of its decoration: on a warm day (Fine, the
// swimming of step U619) a child takes the rope at the bank, pulls it back for 1.2 s, swings out over the water twice, lets go and splashes in, swims
// back, climbs out and walks round; then the other one, who has been jumping up and down on the bank, has the next turn. The rope swings on by itself and
// comes to rest. The first jump goes in the chronicle, with a message, then near the view once in 80 s. The sounds are not ported.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class RopeSwings : ResidentScene
    {
        public const int T_SWING = 89, MANY = 60, DROPS = 48;
        const double PY = 1.2, PZ = .5, L = .96, TH0 = -.42, K0 = 6;   // RS_PY, RS_PZ, RS_L, RS_TH0: where the rope hangs, how long it is, how far it is pulled back
        protected override string Hook => "swing89";
        public enum Stage { Idle, Pull, Swing, Fly, Swim, Climb, Walk }
        public sealed class Rope { public double Th, W, T, Kz = .1, Ky = .1, Vz, Vy; public Stage At = Stage.Idle; public Kids.Kid Who, Last; public int N; }   // rsGet
        public sealed class Drop { public double X, Y, Z, Vx, Vy, Vz, T; }
        public readonly Dictionary<int, Rope> Ropes = new Dictionary<int, Rope>();
        public readonly List<Drop> Spray = new List<Drop>();
        public Action<double, double> Ripple;          // ripple(x, z)
        public Func<bool> Warm = () => true;           // swimOk
        public int Jumps;                              // rsJumps
        public double Quiet;                          // rsSay: how long it says nothing more
        readonly Kids kids;
        public readonly Part Line, Bar, Drip;

        public RopeSwings(LandShape land, Lands lands, Construction sites, Folk folk, Kids kids, int seed = 89) : base(land, lands, sites, folk, seed)
        {
            this.kids = kids; kids.RopeSwings = this; X = Z = -1e3;
            Line = NewPart("rs_rsw_rope", MANY, false); Bar = NewPart("rs_rsw_bar", MANY, false); Drip = NewPart("rs_rsw_drop", DROPS, false, 0xe4f6ff);
        }

        public Rope Get(int c) { if (!Ropes.TryGetValue(c, out var s)) Ropes[c] = s = new Rope(); return s; }

        static bool Plays(Kids.Kid h, int c) => h.St == "play" && h.Pk == T_SWING && h.Play == c;

        readonly double[] at = new double[16];
        void Splash(int c, double lz, double wl)   // rsSplash
        {
            folk.BanLocal(c, 0, lz, out double x, out double z); double y = land.CurY[c] + wl; Ripple?.Invoke(x, z);
            for (int k = 0; k < 10 && Spray.Count < DROPS; k++)
            {
                double a = Rand() * 6.283, sp = .2 + Rand() * .4;
                Spray.Add(new Drop { X = x + TerraMath.Wdx(x, z), Y = y, Z = z + TerraMath.Wdz(x, z), Vx = Math.Cos(a) * sp, Vz = Math.Sin(a) * sp, Vy = .9 + Rand() * .7 });
            }
            if (NearCam(c)) { Beep(220, .3, .02, "sine", 70); Beep(900, .12, .006, "triangle", 300, .03); }
            Jumps++; if (ChronOnce == null || ChronOnce("rs1") || NearCam(c) && Quiet <= 0) { Quiet = 80; Say("Дети прыгают с тарзанки в пруд"); }
        }

        public override void Update(double dt, double t)
        {
            Hide(); if (Quiet > 0) Quiet -= dt; double wy = WaterY();
            foreach (int c in folk.CellsOf(T_SWING))
            {
                if (lands.Hidden(c) || Line.N >= MANY) continue;
                var s = Get(c); double wl = wy - land.CurY[c];
                if (s.Who != null && !(Plays(s.Who, c) && kids.List.Contains(s.Who))) { s.Who = null; s.At = Stage.Idle; }
                if (s.Who == null)
                {
                    Kids.Kid first = null, other = null; foreach (var h in kids.List) if (Plays(h, c)) { first ??= h; if (h != s.Last) { other = h; break; } } if (first != null) { s.Who = other ?? first; s.At = Stage.Pull; s.T = 0; s.Kz = .1; s.Ky = .1; }
                }
                Move(s, c, wl, dt, t);
                double hy = PY - L * Math.Cos(s.Th), hz = PZ + L * Math.Sin(s.Th), x = c % land.W + .5, z = c / land.W + .5;
                M4.Into(at, M4.T(x + TerraMath.Wdx(x, z), land.CurY[c], z + TerraMath.Wdz(x, z)), M4.RY(folk.DecRot(c)));   // decW58
                double top = PY - .02; if (Line.N < Line.M.Length) M4.Stick(at[4] * top + at[8] * PZ + at[12], at[5] * top + at[9] * PZ + at[13], at[6] * top + at[10] * PZ + at[14], at[4] * hy + at[8] * hz + at[12], at[5] * hy + at[9] * hz + at[13], at[6] * hy + at[10] * hz + at[14], 0, Line.Next()); Bar.Put(at, M4.T(0, hy, hz), M4.RX(s.Th));
            }
            for (int k = Spray.Count - 1; k >= 0; k--)
            {
                var p = Spray[k]; p.T += dt; p.Vy -= 4.5 * dt; p.X += p.Vx * dt; p.Y += p.Vy * dt; p.Z += p.Vz * dt; if (p.T > .7 || p.Y < wy - .02) Spray.RemoveAt(k);
            }
            foreach (var p in Spray) Drip.Add(M4.T(p.X, p.Y, p.Z));
            St = Line.N > 0 ? "on" : "off";
        }

        void Move(Rope s, int c, double wl, double dt, double t)
        {
            bool free = s.At != Stage.Pull && s.At != Stage.Swing;
            if (free || s.At == Stage.Swing)
            {
                double pw = s.W; s.W += (-K0 * Math.Sin(s.Th) - (free ? .5 : .12) * s.W) * dt; s.Th += s.W * dt;
                if (s.At == Stage.Swing)
                {
                    s.Kz = PZ + L * Math.Sin(s.Th); s.Ky = PY - L * Math.Cos(s.Th) - .24;
                    if (pw > 0 && s.W <= 0 && s.Th > 0 && ++s.N >= 2) { s.At = Stage.Fly; s.Vz = .55; s.Vy = .35; if (NearCam(c)) Beep(660, .35, .012, "sine", 1100); }   // lets go at the far end of the second swing
                }
            }
            if (s.At == Stage.Pull)
            {
                s.T += dt; s.Th += (TH0 - s.Th) * Math.Min(1, dt * 3); s.W = 0; s.Kz = .1; s.Ky = .1; if (s.T > 1.2) { s.At = Stage.Swing; s.N = 0; s.Th = TH0; if (NearCam(c)) Beep(520, .2, .008, "triangle", 700); }
            }
            else if (s.At == Stage.Fly)
            {
                s.Kz += s.Vz * dt; s.Vy -= 6 * dt; s.Ky += s.Vy * dt; if (s.Ky <= wl - .15) { s.Ky = wl - .15; s.At = Stage.Swim; s.T = 0; Splash(c, s.Kz, wl); }
            }
            else if (s.At == Stage.Swim)
            {
                s.T += dt; s.Kz = Math.Max(.64, s.Kz - .22 * dt); s.Ky = wl - .15 + (Reduced ? 0 : Math.Sin(t * 5) * .012); if (s.Kz <= .64 && s.T > 1.5) { s.At = Stage.Climb; s.T = 0; }
            }
            else if (s.At == Stage.Climb)
            {
                s.T += dt; double e = Math.Min(1, s.T / .7); s.Ky = (wl - .15) * (1 - e); s.Kz = .64 - .22 * e; if (e >= 1) { s.At = Stage.Walk; s.T = 0; s.Ky = 0; }
            }
            else if (s.At == Stage.Walk)
            {
                s.T += dt; double e = Math.Min(1, s.T / .9); s.Kz = .42 - .32 * e; s.Ky = .1 * e; if (e >= 1) { s.Last = s.Who; s.Who = null; s.At = Stage.Idle; }
            }
        }

        // kidPose at the rope swing: how high it is and its hop
        public void Pose(Kids.Kid h, double t, out double lift, out double hop)
        {
            int c = h.Play; var s = Get(c); double r = folk.DecRot(c); hop = 0; lift = land.CurY[c];
            if (s.Who != h)   // waits its turn on the bank
            {
                bool odd = h.Slot % 2 == 1; folk.BanLocal(c, odd ? .3 : -.3, .04, out h.X, out h.Z); h.Rot = r + (odd ? -.5 : .5);
                if (!Reduced && Math.Sin(t * 1.3 + h.Ph) > .4) hop = Math.Abs(Math.Sin(t * 9 + h.Ph)) * .06;
                return;
            }
            if (s.At == Stage.Fly || s.At == Stage.Swim || s.At == Stage.Climb) h.Pt = Math.Max(h.Pt, 1.5);   // not home before it is out of the water
            folk.BanLocal(c, 0, s.Kz, out h.X, out h.Z); h.Rot = s.At == Stage.Swim || s.At == Stage.Climb || s.At == Stage.Walk ? r + Math.PI : r;
            h.Tilt = s.At == Stage.Swing ? -s.Th * .5 : s.At == Stage.Fly ? .35 : s.At == Stage.Swim ? -.5 : 0; lift += s.Ky; if (s.At == Stage.Walk) hop = Math.Abs(Math.Sin(t * 12 + h.Ph)) * .04;
        }
    }
}
