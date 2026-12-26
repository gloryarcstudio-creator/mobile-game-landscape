// Step U942: the white ptarmigans of the snowy valley, the page's updatePtarmigans (v60) that never came to this game (Core/Dweller). A covey of seven walks about on the snow, stops, looks round and
// pecks; twice a minute it whirs up and comes down again a little further on, one after another, and at once goes on pecking. In flight they beat short white wings. The models are this game's own.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Ptarmigans : Dweller
    {
        public static readonly string[] MADE = { "own_pta_bird", "own_pta_fly", "own_pta_wing" };
        public const int N = 7; const double SIZE = 1.6, ROUND = 5; public static readonly double[] WING = { .020, .075, .012 };   // where a wing turns on the body
        public enum Does { Stands, Walks, Flies }
        public sealed class Bird { public Does Does; public double X, Z, A, X0, Z0, X1, Z1, E, Far, T, Ph, Peck, Nod, High; }
        public readonly List<Bird> Covey = new List<Bird>(); double up, call = 12; public int Flights;
        public readonly Part Down, Up, Wings;

        public Ptarmigans(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 943) : base(land, lands, sites, folk, seed, SNOW, 6, 12, 18) { Down = NewPart(MADE[0], N, true); Up = NewPart(MADE[1], N, true); Wings = NewPart(MADE[2], 2 * N, true); }
        protected override void Gone() => Covey.Clear();

        bool Room(Bird me, double x, double z) => Covey.TrueForAll(o => o == me || Hyp(o.X - x, o.Z - z) > .24 && Hyp(o.X1 - x, o.Z1 - z) > .24);
        bool Near(Bird me, out double x, out double z)
        {
            for (int q = 0; q < 14; q++) { double a = Rand() * 2 * Math.PI, r = Math.Sqrt(Rand()) * 1.0; x = Mx + Math.Sin(a) * r; z = Mz + Math.Cos(a) * r; if (land.Inb((int)Math.Floor(x), (int)Math.Floor(z)) && Life(CellAt(x, z)) && Room(me, x, z) && Straight(Mx, Mz, x, z)) return true; }
            x = Mx; z = Mz; return false;
        }

        public override void Update(double dt, double t)
        {
            Hide(); bool on = Here(dt, 18, 38, .8); Fade += ((on ? 1 : 0) - Fade) * Math.Min(1, dt * .8); if (Fade < .02) { if (!on && Covey.Count > 0) Gone(); return; }
            if (Covey.Count == 0) { if (!on) return; Mx = Hx; Mz = Hz; up = 16 + Rand() * 12; for (int k = 0; k < N; k++) if (Near(null, out double x, out double z)) Covey.Add(new Bird { X = x, Z = z, X1 = x, Z1 = z, A = Rand() * 2 * Math.PI, T = Rand() * 3, Ph = Rand() * 2 * Math.PI }); }
            if ((up -= dt) <= 0) Rise();
            foreach (var b in Covey) if (b.Does == Does.Flies) Fly(b, dt, t); else Go(b, dt, t);
            if (Fade < .7) return; Tell("ptarmigan1", "По снежной долине бродят белые куропатки");
            if ((call -= dt) <= 0) { call = 9 + Rand() * 12; if (NearBy(Mx, Mz, 12)) for (int q = 0; q < 4; q++) Beep(430 - 25 * q, .07, .008, "square", 360, q * .11); }
        }

        // the whole covey: another place is found first, then each has a spot of its own there
        void Rise()
        {
            up = 1; if (Covey.Exists(b => b.Does == Does.Flies)) return; double ox = Mx, oz = Mz; bool found = false;
            for (int q = 0; q < 14 && !found; q++) { double a = Rand() * 2 * Math.PI, r = 2 + Rand() * 2.4, x = ox + Math.Sin(a) * r, z = oz + Math.Cos(a) * r; if (Hyp(x - Hx, z - Hz) < ROUND && land.Inb((int)Math.Floor(x), (int)Math.Floor(z)) && Life(CellAt(x, z))) { Mx = x; Mz = z; found = true; } }
            if (!found) return; up = 24 + Rand() * 14; Flights++; double wait = 0;
            foreach (var b in Covey) { Near(b, out double x, out double z); b.X0 = b.X; b.Z0 = b.Z; b.X1 = x; b.Z1 = z; b.Does = Does.Flies; b.E = -wait; wait += .06 + Rand() * .12; b.Far = Hyp(x - b.X, z - b.Z); b.High = Math.Max(land.StandY(b.X, b.Z), land.StandY(x, z)); }
            if (NearBy(ox, oz, 14)) for (int q = 0; q < 5; q++) Beep(250 + Rand() * 70, .06, .006, "triangle", 210, q * .06);
        }
        void Fly(Bird b, double dt, double t)
        {
            b.E += dt / (.55 + b.Far * .28); double want = Math.Atan2(b.X1 - b.X0, b.Z1 - b.Z0); b.A += Swing(want - b.A) * Math.Min(1, dt * 9); double e = Math.Max(0, Math.Min(1, b.E)), k = e * e * (3 - 2 * e);
            b.X = b.X0 + (b.X1 - b.X0) * k; b.Z = b.Z0 + (b.Z1 - b.Z0) * k; double y0 = land.StandY(b.X0, b.Z0), y1 = land.StandY(b.X1, b.Z1), y = y0 + (y1 - y0) * k, lift = Math.Sin(Math.PI * Math.Pow(k, .85)) * (.42 + b.Far * .10), size = SIZE * Fade;
            if (b.E >= 1) { b.Does = Does.Stands; b.T = .5 + Rand() * 2; b.Nod = 0; }
            if (b.E <= 0) { Down.Put(Stand(b.X, b.Z, 0, b.A, 0, 0, size), M4.RX(0)); return; }
            double over = Math.Max(0, land.StandY(b.X, b.Z) + .05 - y - lift), pitch = -.30 * Math.Cos(Math.PI * k); var body = M4.Yxz(b.X + TerraMath.Wdx(b.X, b.Z), y + lift + over, b.Z + TerraMath.Wdz(b.X, b.Z), pitch, b.A, 0, size); Up.Add(body);
            // short round wings beat fast on the way up, then it glides in on them, held low
            double beat = k < .72 ? Math.Sin(t * 34 + b.Ph) * .85 + .15 : -.22 + .10 * Math.Sin(t * 20 + b.Ph); foreach (int s in new[] { -1, 1 }) Wings.Put(body, M4.T(WING[0] * s, WING[1], WING[2]), M4.RZ(s * beat), M4.S(s, 1, 1));
        }
        void Go(Bird b, double dt, double t)
        {
            double step = 0;
            if (b.Does == Does.Walks)
            {
                b.E += dt / b.Far; double e = Math.Min(1, b.E), k = e * e * (3 - 2 * e); b.X = b.X0 + (b.X1 - b.X0) * k; b.Z = b.Z0 + (b.Z1 - b.Z0) * k; b.A += Swing(Math.Atan2(b.X1 - b.X0, b.Z1 - b.Z0) - b.A) * Math.Min(1, dt * 7); step = 1; if (e >= 1) { b.Does = Does.Stands; b.T = .8 + Rand() * 2; }
            }
            else if ((b.T -= dt) <= 0)
            {
                if (Rand() < .55) { b.Peck = .5 + Rand() * 1.4; b.T = b.Peck + .5 + Rand(); }
                else
                {
                    double a = b.A + (Rand() - .5) * 2.2, r = .16 + Rand() * .26, x = b.X + Math.Sin(a) * r, z = b.Z + Math.Cos(a) * r; bool far = Hyp(x - Mx, z - Mz) > 1.3; if (far) { a = Math.Atan2(Mx - b.X, Mz - b.Z); x = b.X + Math.Sin(a) * r; z = b.Z + Math.Cos(a) * r; }
                    if (land.Inb((int)Math.Floor(x), (int)Math.Floor(z)) && Room(b, x, z) && Straight(b.X, b.Z, x, z)) { b.Does = Does.Walks; b.E = 0; b.X0 = b.X; b.Z0 = b.Z; b.X1 = x; b.Z1 = z; b.Far = r / .20; } else { b.A += 1.3; b.T = .5; }
                }
            }
            if (b.Peck > 0) b.Peck -= dt; double nod = b.Peck > 0 ? .42 + .30 * Math.Max(0, Math.Sin(t * 11 + b.Ph)) : 0; b.Nod += (nod - b.Nod) * Math.Min(1, dt * 14);
            Down.Add(Stand(b.X, b.Z, step * Math.Abs(Math.Sin(t * 13 + b.Ph)) * .012, b.A + step * Math.Sin(t * 13 + b.Ph) * .07, b.Nod, step * Math.Sin(t * 13 + b.Ph) * .05, SIZE * Fade));
        }
    }

    public static partial class Herds
    {
        static readonly double[] PTAWHITE = { .88, .895, .92 }, PTASHADE = { .70, .735, .80 }, PTARED = { .70, .045, .030 }, PTABLACK = { .030, .028, .030 };
        static Bird Ptarmigan(bool flying) => new Bird
        {
            Y = .056, W = .0365, H = .0355, Back = -.060, Front = .052, HeadY = .1010, HeadZ = .0500, HeadR = .0225, Top = PTAWHITE, Under = PTASHADE, Breast = PTAWHITE, Crown = PTAWHITE, Cheek = PTAWHITE, Throat = PTAWHITE, Wing = PTAWHITE, Edge = PTASHADE, Tail = PTABLACK, TailEnd = PTASHADE, Bill = PTABLACK,
            BillLong = .0095, BillThick = .0060, BillDrop = .0030, TailLong = .030, TailWide = .0100, TailSpread = flying ? .42 : .20, TailLift = .10, Foot = flying ? double.NaN : 0, LegX = .0165, LegThick = .0042, Leg = PTASHADE, Folded = !flying,
            // a black line from the bill to the eye
            Face = (u, w, c) => { double s = Math.Sin(w); return Mix(c, PTABLACK, Ease(3.3, 3.6, u) * Ease(-.10, .05, s) * Ease(.42, .30, s)); }
        };
        // red over each eye
        static void Brows(Sculpt m) { foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0150 * s, .1135, .0480), C(.0158 * s, .1172, .0560), C(.0140 * s, .1150, .0640) }, new[] { .0016, .0036, .0014 }, PTARED, t => 1.1, 6); }
        static void PtarmiganBird(Sculpt m) { Songbird(m, Ptarmigan(false)); Brows(m); }
        static void PtarmiganFly(Sculpt m) { Songbird(m, Ptarmigan(true)); Brows(m); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.012 * s, .026, -.014), C(.013 * s, .021, -.040), C(.013 * s, .024, -.056) }, new[] { .0085, .0060, .0022 }, PTASHADE, t => 1, 6); }
        // the right wing, spread: ten long feathers from its hand to its elbow, two rows of small ones over them
        static void PtarmiganWing(Sculpt m)
        {
            double[] At(double t) => C(.010 + .062 * Math.Min(1, t * 1.6) - .0 * t, .004 * Math.Sin(Math.PI * t), .012 + .016 * Math.Sin(Math.PI * Math.Min(1, t * 1.15)));
            for (int k = 0; k < 11; k++) { double t = k / 10.0, a = 1.42 - 1.34 * Math.Pow(1 - t, 1.0), l = .052 + .026 * Math.Sin(Math.PI * (.25 + .62 * t)); var o = At(t); var d = C(Math.Sin(a), 0, -Math.Cos(a)); Quill(m, new[] { o, Plus(o, d, l * .5), Plus(Plus(o, d, l), C(0, 1, 0), .004) }, C(d[2], 0, -d[0]), .0125, u => Mix(PTAWHITE, PTASHADE, .5 * u + .3 * (k % 2))); }
            for (int row = 0; row < 2; row++) for (int k = 0; k < 8; k++) { double t = (k + .5 * row) / 8, a = 1.30 - 1.2 * (1 - t); var o = At(t); var d = C(Math.Sin(a), 0, -Math.Cos(a)); double l = .030 - .010 * row; o = Plus(o, C(0, 1, 0), .003 + .002 * row); Quill(m, new[] { o, Plus(o, d, l * .5), Plus(o, d, l) }, C(d[2], 0, -d[0]), .0105, u => Mix(PTAWHITE, PTASHADE, .35 * u)); }
            m.Stick(new[] { C(0, 0, .010), At(.3), At(.7), At(1) }, new[] { .0085, .0065, .0048, .0024 }, PTAWHITE, t => 1, 7);
        }
    }
}
