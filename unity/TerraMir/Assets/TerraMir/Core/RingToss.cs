// The ring toss (step U78), as the prototype's updateRingToss has it. Two children at the throwing line take turns,
// three rings each: after .8 s of waiting the thrower swings (.35 s) and a ring flies .7 s in an arc toward one of the
// five pegs, dropping onto it (45 %, stacking on the rings already there) or beside it, on the board or off it. A ring
// on a peg makes the other child cheer (1.6 s); the first one goes into the chronicle and is told, later ones near the
// camera are told once in 90 s. Six rings out and they are gathered up; with no one playing the board is cleared. The
// whoosh, the clink and the cheer come with the sounds.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class RingToss : IVoiced
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public const int T_RINGTOSS = 92;
        public static readonly double[][] RT_PEG = { new[] { 0, .3 }, new[] { -.14, .2 }, new[] { .14, .2 }, new[] { -.14, .4 }, new[] { .14, .4 } };
        public static readonly int[] RT_COL = { 0xc8453c, 0x3a8ad0, 0xf2c230, 0x3a8a5a, 0xd84a8a };
        public const string HIT = "Кольцо наделось на колышек!";

        public sealed class Ring { public double Sx, Sz, Ex, Ez, U, H, Rot; public bool Hit; public int Peg, Col; }   // Col: the index into RT_COL
        public sealed class Board
        {
            public int Turn, N; public string Ph = "wait"; public double T, Cheer; public bool Flying;
            public readonly List<Ring> Rings = new List<Ring>();
        }

        public readonly Dictionary<int, Board> Boards = new Dictionary<int, Board>();   // rtS
        public int Throws, Hits; public double Say;                                    // rtThrows, rtHits, rtSay
        public Func<int, bool> NearCam;
        public event Action<string, float> Toast;
        readonly Folk folk; readonly Lands lands; readonly Random rnd;

        public RingToss(Folk folk, Lands lands, int seed = 89) { this.folk = folk; this.lands = lands; rnd = new Random(seed); }

        double R() => rnd.NextDouble();
        public Board BoardAt(int c) { if (!Boards.TryGetValue(c, out var s)) Boards[c] = s = new Board(); return s; }   // rtGet

        public void Update(double dt, Kids kids)
        {
            if (Say > 0) Say -= dt;
            var on = new List<Kids.Kid>();
            foreach (int c in folk.CellsOf(T_RINGTOSS))
            {
                if (lands.Hidden(c)) continue;
                var s = BoardAt(c);
                on.Clear(); foreach (var h in kids.List) if (h.St == "play" && h.Pk == T_RINGTOSS && h.Play == c) on.Add(h);
                if (s.Cheer > 0) s.Cheer -= dt;
                if (on.Count == 0) { s.Ph = "wait"; s.T = 0; s.Rings.Clear(); s.N = 0; continue; }
                if (!on.Exists(h => h.Slot % 2 == s.Turn)) s.Turn = on[0].Slot % 2;
                s.T += dt;
                if (s.Ph == "wait" && s.T > .8) { s.Ph = "throw"; s.T = 0; }
                if (s.Ph == "throw" && s.T >= .35 && !s.Flying)
                {
                    int k = (int)Math.Floor(R() * RT_PEG.Length); bool hit = R() < .45; var tg = RT_PEG[k];
                    double mx = hit ? tg[0] : tg[0] + (R() - .5) * .2, mz = hit ? tg[1] : tg[1] + (R() < .5 ? -.09 : .09);
                    bool onB = Math.Abs(mx) < .22 && mz > .13 && mz < .47;
                    int stacked = s.Rings.FindAll(r => r.Hit && r.Peg == k).Count;
                    s.Rings.Add(new Ring { Sx = s.Turn == 1 ? .12 : -.12, Sz = -.34, Ex = mx, Ez = mz, Hit = hit, Peg = k, H = hit ? .044 + stacked * .028 : onB ? .044 : .014, Col = (s.N + s.Turn * 3) % 5, Rot = R() * 3 });
                    s.Flying = true; Throws++; if (NearCam != null && NearCam(c)) this.Beep(420, .2, .004, "sine", 700);
                }
                for (int q = 0; q < s.Rings.Count; q++)   // by index: gathering the rings up ends the loop, as in the prototype
                {
                    var r = s.Rings[q];
                    if (r.U >= 1) continue;
                    r.U = Math.Min(1, r.U + dt / .7);
                    if (r.U < 1) continue;
                    s.Flying = false; s.N++; s.T = 0;
                    if (NearCam != null && NearCam(c)) { if (r.Hit) { this.Beep(1320, .15, .012, "triangle"); this.Beep(1760, .2, .008, "sine", 0, .08); } else this.Beep(200, .08, .006, "triangle", 150); }
                    if (r.Hit)
                    {
                        Hits++; s.Cheer = 1.6;
                        if (folk.ChronOnce("ring1") || NearCam != null && NearCam(c) && Say <= 0) { Say = 90; Toast?.Invoke(HIT, 2.8f); }
                    }
                    if (s.N >= 3) { s.N = 0; s.Turn = 1 - s.Turn; s.Ph = "wait"; if (s.Rings.Count >= 6) s.Rings.Clear(); }
                }
                if (s.Ph == "wait" && s.T > .8) { s.Ph = "throw"; s.T = 0; }
            }
        }

        // a ring on its way (or landed), on the decoration: along from the line to where it lands, up in an arc, wobbling
        // in the air and spinning; flat on a peg, a little tipped beside one
        public static void Pose(Ring r, out double x, out double y, out double z, out double pitch, out double yaw)
        {
            double u = r.U;
            x = r.Sx + (r.Ex - r.Sx) * u; z = r.Sz + (r.Ez - r.Sz) * u; y = .2 + (r.H - .2) * u + Math.Sin(Math.PI * u) * .32;
            pitch = u < 1 ? Math.Sin(u * 9 + r.Rot) * .5 : r.Hit ? 0 : .12; yaw = u * 12 + r.Rot;
        }
    }
}
