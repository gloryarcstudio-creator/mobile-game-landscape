// Mending a fishing net by a house (step U573), the prototype's updateNets270 (NTS, ntsStart, ntsMid): in the summer by day (eve under .6),
// not in rain or a storm over .2, the camera within 44, on a cell round a house (HouseScene); one with water within 4 is better, one with a
// building or a tree right before it is out. The net hangs on a rack at z −.15, 11 lines by 6 with a hole of 12 threads right of the middle;
// the resident stands at x .3 side-on to the camera. The whole may be mirrored (Mx) and moved along x (Ox, up to ±.18) to find level ground.
// States: go → set .8 s (the rack grows) → mend 9 s (a thread every .75 s, the needle loops round its middle) → check 1.4 s (steps back,
// nods twice) → left. The first mended net near the view goes in the chronicle, with a message. The sounds are not ported. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class NetMender : HouseScene
    {
        public static readonly string[] STATES = { "off", "go", "set", "mend", "check", "left" };
        static readonly double[][] PLACES = { new[] { -.36, .02 }, new[] { -.2, .05 }, new[] { .2, .05 } }, RACK = { new[] { -.28, -.15 }, new[] { .28, -.15 }, new[] { 0, -.15 } }, FEET = { new[] { AT, 0 }, new[] { AT + .02, .13 } };
        static readonly double[] MOVES = { 0, -.1, .1, -.18, .18 };
        const double S = .05, X0 = -.25, Y0 = .12, BACK = -.15, AT = .3, KNOT = .75;
        protected override string Hook => "nets270";
        protected override double[][] Props => PLACES;
        protected override bool Shut => true;
        protected override double Pause => 300;
        public int Mx = 1, Knots; public double Ox;
        public readonly Part Rack, Across, Along, Basket, Needle;

        // the missing threads from the top down: along x (h) in row r between lines i and i + 1, or along y in line i between rows r and r + 1
        struct Thread { public bool H; public int I, R; public double Mid => X0 + (H ? I + .5 : I) * S; public double High => Y0 + (H ? R : R + .5) * S; public int Key => (H ? 1000 : 0) + R * 100 + I; }
        static readonly List<Thread> HOLE = Hole();
        static List<Thread> Hole()
        {
            var L = new List<Thread>();
            for (int r = 3; r >= 2; r--) for (int i = 5; i <= 7; i++) L.Add(new Thread { H = true, I = i, R = r });
            for (int r = 3; r >= 1; r--) for (int i = 6; i <= 7; i++) L.Add(new Thread { I = i, R = r });
            Sort(L, (a, b) => { double ya = a.H ? a.R : a.R + .5, yb = b.H ? b.R : b.R + .5; return yb != ya ? yb - ya : (a.H ? a.I + .5 : a.I) - (b.H ? b.I + .5 : b.I); });
            return L;
        }

        public NetMender(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 270) : base(land, lands, sites, folk, seed)
        {
            Cool = 120; Rack = NewPart("rs_nts_rack", 1, true); Across = NewPart("rs_nts_h", 60, false); Along = NewPart("rs_nts_v", 60, false); Basket = NewPart("rs_nts_basket", 1, true); Needle = NewPart("rs_nts_needle", 1, false);
        }

        public override bool Ok() => EveNow < .6 && !(Wet > .2) && CamDist() < 44;   // ntsOk
        protected override bool Fits(Site s, Func<double, double, double> off)
        {
            foreach (double o in MOVES)
                for (int m = 1; m >= -1; m -= 2)
                    if (Array.TrueForAll(RACK, q => off(q[0] * m + o, q[1]) <= .07) && Array.TrueForAll(FEET, q => off(q[0] * m + o, q[1]) <= .05)) { s.Mx = m; s.Ox = o; return true; }
            return false;
        }
        protected override double Bonus(int i, int j)
        {
            for (int dj = -4; dj <= 4; dj++) for (int di = -4; di <= 4; di++) if (land.Inb(i + di, j + dj)) { int c = land.Idx(i + di, j + dj); if (sites.WaterAt(c) && !lands.Hidden(c)) return -4; }
            return 0;
        }
        protected override void Taken(Site s) { Mx = s.Mx; Ox = s.Ox; Knots = 0; }

        double[] Np(double lx, double lz) => Pt(lx * Mx + Ox, lz);   // ntsPt
        readonly HashSet<int> miss = new HashSet<int>();
        void Hang(Part p, double lx, double ly, double lz, double rz, double sc) => Set(p, lx * Mx + Ox, ly, lz, 0, 0, rz, sc);

        public override void Update(double dt, double t)
        {
            if (Waiting(dt)) return;
            bool near = NearCam(C) && CamDist() < 38 && !Reduced;
            var f = F; double m = Reduced ? .4 : 1, e = Math.Min(1, U / Dur), tilt = 0, grow = St == "set" ? SStep(0, .7, e) : 1, hole = Ry + Math.Atan2((.075 - AT) * Mx, BACK); double? face = null; double[] R = Np(AT, 0), needle = null;
            if (St == "set") { Step(R, SStep(0, 1, e)); face = hole; if (e >= 1) { Next("mend", HOLE.Count * KNOT); Knots = 0; } }
            else if (St == "mend")
            {
                Stand(R); var q = HOLE[Math.Min(HOLE.Count - 1, (int)Math.Floor(U / KNOT))]; double v = U / KNOT % 1, a = v * Math.PI * 4, r = .022 * (1 - SStep(.75, .85, v)); face = hole + Math.Sin(v * Math.PI * 2) * .08 * m; tilt = (.1 + .04 * Math.Sin(v * Math.PI * 4)) * m;
                needle = new[] { q.Mid + Math.Cos(a) * r + .01, q.High + Math.Sin(a) * r - .02, BACK + .025, Math.Sin(a) * .6 }; int had = Knots; Knots = Math.Max(Knots, Math.Min(HOLE.Count, (int)Math.Floor(U / KNOT + .15)));
                if (Knots > had && near) Beep(1250 + Knots * 30, .05, .003, "triangle", 900);
                if (e >= 1) { Knots = HOLE.Count; Next("check", 1.4); }
            }
            else if (St == "check")
            {
                double k = SStep(0, .35, e); var b = Np(AT + .02, .13); Stand(new[] { R[0] + (b[0] - R[0]) * k, R[1] + (b[1] - R[1]) * k }); face = Ry + Math.Atan2(-(AT + .02) * Mx, BACK - .13); tilt = (e > .4 ? Math.Max(0, Math.Sin((e - .4) / .6 * Math.PI * 2)) * .18 : 0) * m;
                if (!Said && e > .45 && NearCam(C)) { Said = true; if (near) { Beep(784, .12, .006, "triangle"); Beep(1047, .2, .006, "triangle", 0, .12); } Tell("nets1", "Житель залатал дыру в рыболовной сети"); }   // «Житель впервые залатал рыболовную сеть»
                if (e >= 1) Leave();
            }
            Bend(f, face, 0, tilt, dt);

            Hide(); Grown = (St == "left" ? Math.Max(0, G) : 1) * grow; if (!(Grown > .01)) return;
            Hang(Rack, 0, 0, BACK, 0, 1); Hang(Basket, -.36, 0, .02, 0, 1);
            miss.Clear(); for (int k = St == "mend" ? Knots : St == "set" ? 0 : HOLE.Count; k < HOLE.Count; k++) miss.Add(HOLE[k].Key);
            for (int r = 0; r <= 5; r++) for (int i = 0; i < 10; i++) if (!miss.Contains(1000 + r * 100 + i)) Hang(Across, X0 + (i + .5) * S, Y0 + r * S + Math.Sin(i * 1.7 + r * 2.3) * .004, BACK, 0, 1);
            for (int i = 0; i <= 10; i++) for (int r = 0; r < 5; r++) if (!miss.Contains(r * 100 + i)) Hang(Along, X0 + i * S + Math.Sin(r * 1.7 + i * 2.3) * .004, Y0 + (r + .5) * S, BACK, 0, 1);
            if (needle != null) Hang(Needle, needle[0], needle[1], needle[2], needle[3] * Mx, 1.3);
        }
    }
}
