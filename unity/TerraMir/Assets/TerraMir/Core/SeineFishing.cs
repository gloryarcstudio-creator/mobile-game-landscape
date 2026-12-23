// Fishing with a seine (step U586), the prototype's updateSeine188 (SNV, nvStart, nvSlot, nvY): in the summer by day (eve under .55), not in rain
// or a storm over .2, the camera within 40. The place: three cells of a straight low bank within 10 of the view with 1.8 of water before
// them, nothing tall toward the camera. Two residents come (CompanyScene), .6 aside of the middle. States: go → set 1 s (the net lies in a
// heap) → wade 3 s (out to .9 aside, .8 into the water, up to the chest) → sweep 7 s (they walk back, the bag of the net shrinks, fish leap
// in it) → haul 3 s (out on the bank, leaning back; five fish come out) → pick 4.5 s (both bend down, the fish go one by one) → off. The net: 14
// floats and 13 ropes on a curve from hand to hand. The first catch near the view goes in the chronicle, with a message. The sounds
// are not ported. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class SeineFishing : CompanyScene
    {
        public static readonly string[] STATES = { "off", "go", "set", "wade", "sweep", "haul", "pick" };
        public const int NK = 14, NF = 5;
        protected override string Hook => "seine188";
        public Action<double, double> Ripple;          // a ring on the water
        public Action<double, double, double, double, double> Leap;   // a fish leaps from x, z to x, z, so high
        public double A, Bx, Bz, Nt;                   // the way into the water; the far point of the net; to the next splash
        public int Leaps, Caught;
        double toldAt = -1e9; readonly bool[] wet = new bool[2];
        public readonly Part Float, Rope, Heap, Fish;
        sealed class Catch { public double X, Z, Ry, Ph, Sp; public bool On; }
        readonly List<Catch> fish = new List<Catch>();
        public int Got => fish.Count;
        public int Lying => fish.FindAll(q => q.On).Count;

        public SeineFishing(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 188) : base(land, lands, sites, folk, seed)
        {
            Cool = 80; Float = NewPart("rs_snv_float", NK, false); Rope = NewPart("rs_snv_rope", NK - 1, false); Heap = NewPart("rs_snv_heap", 1, true); Fish = NewPart("rs_snv_fish", NF, true);
        }

        public override bool Ok() => EveNow < .55 && !(Wet > .2) && CamDist() < 40;   // nvOk
        protected override double Patience => 60;
        protected override double Again => 25;
        protected override double Called() => 220 + Rand() * 120;

        bool Water(double x, double z) => sites.WaterAt(CellAt(x, z));
        // waterRot: the way to the water next to a cell
        double Shore(int c)
        {
            int i = c % land.W, j = c / land.W;
            for (int k = 0; k < 4; k++) { int x = i + (k == 1 ? 1 : k == 3 ? -1 : 0), y = j + (k == 0 ? 1 : k == 2 ? -1 : 0); if (land.Inb(x, y) && sites.WaterAt(land.Idx(x, y))) return k == 3 ? -Math.PI / 2 : k * Math.PI / 2; }
            return Math.Floor(TerraMath.Hash(i + 5, j + 9) * 4 + .5) * Math.PI / 2;
        }
        // nvSlot: `side` along the bank from the middle and `deep` into the water, for the first (left) or the second
        double[] Slot(int k, double side, double deep) { int s = k != 0 ? 1 : -1; double c = Math.Cos(A), n = Math.Sin(A); return new[] { X + s * side * c + deep * n, Z - s * side * n + deep * c }; }

        public override bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            var u = ToCam(); double tx = CamX(), tz = CamZ(); var L = new List<Site>();
            for (int j = (int)Math.Floor(tz) - 10; j <= tz + 10; j++)
                for (int i = (int)Math.Floor(tx) - 10; i <= tx + 10; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j); double bx = i + .5, bz = j + .5, d = Hyp(bx - tx, bz - tz); if (d > 10 || !Bank(c) || BankTaken != null && BankTaken(bx, bz)) continue;
                    double a = Shore(c), wx = Math.Sin(a), wz = Math.Cos(a), px = wz, pz = -wx; bool ok = true;
                    for (int s = -1; s <= 1 && ok; s++)
                    {
                        double x = bx + s * px, z = bz + s * pz; int q = CellAt(x, z); if (s != 0 && (!Bank(q) || Math.Abs(Shore(q) - a) > .01)) ok = false;
                        if (!Water(x + wx, z + wz) || !Water(x + wx * 1.8, z + wz * 1.8)) ok = false;
                    }
                    if (!ok || !Water(bx - .9 * px + .8 * wx, bz - .9 * pz + .8 * wz) || !Water(bx + .9 * px + .8 * wx, bz + .9 * pz + .8 * wz) || !Water(bx + 1.6 * wx, bz + 1.6 * wz)) continue;
                    if (InSight(bx, bz, u[0], u[1], 3.01) && InSight(bx + 1.2 * wx, bz + 1.2 * wz, u[0], u[1], 3.01)) L.Add(new Site { C = c, K = d, X = bx, Z = bz, Ry = a });
                }
            Sort(L, (p, q) => p.K - q.K);
            for (int n = 0; n < Math.Min(4, L.Count); n++)
            {
                var S = L[n]; double px = Math.Cos(S.Ry) * .6, pz = -Math.Sin(S.Ry) * .6; if (!Gather(S.X, S.Z, new[] { new[] { S.X - px, S.Z - pz }, new[] { S.X + px, S.Z + pz } }, 2, 8)) continue;
                C = S.C; X = S.X; Z = S.Z; A = S.Ry; Gy = land.StandY(X, Z); Leaps = Caught = 0; Nt = 1; fish.Clear(); wet[0] = wet[1] = false; return true;
            }
            return false;
        }
        void Finish()                                  // nvFinish: whoever is in the water is put back on the bank
        {
            for (int k = 0; k < Band.Count; k++) if (wet[k] && folk.People.Contains(Band[k])) { var p = Slot(k, .6, 0); Band[k].X = p[0]; Band[k].Z = p[1]; }
            wet[0] = wet[1] = false; Dismiss(.6, 1); St = "off"; fish.Clear(); Hide();
        }
        protected override void End() { Finish(); Cool = 60; }

        // nvY: a point of the net on the water or on the ground
        double Lies(double x, double z, double t, int k) => Water(x, z) ? WaterY() + .008 + .008 * Math.Sin(t * 2.3 + k * .9) : land.StandY(x, z) + .02;

        public override void Update(double dt, double t)
        {
            if (Meeting(dt, "set", 1)) return;
            if (Broken) { End(); return; }
            Hide(); U += dt; bool near = NearCam(C) && CamDist() < 36; double wx = Math.Sin(A), wz = Math.Cos(A), chest = WaterY() - .17, bag = .1, lean = 0, bow = 0, depth = 0, s0, d0, s1, d1, k3 = 0;   // from (s0, d0) to (s1, d1), k3 of the way
            if (St == "set") { s0 = s1 = .6; d0 = d1 = 0; if (U >= 1) Next("wade", 3); }
            else if (St == "wade")
            {
                double e = Math.Min(1, U / 3); k3 = e * e * (3 - 2 * e); s0 = .6; d0 = 0; s1 = .9; d1 = .8; bag = .1 + 1.5 * k3; depth = k3;
                if ((Nt -= dt) <= 0) { Nt = .4; if (e > .3) for (int k = 0; k < 2; k++) { var p = Way(k, s0, d0, s1, d1, k3); Ripple?.Invoke(p[0], p[1]); } if (near && e > .3) Beep(230, .12, .005, "sawtooth", 120); }
                if (e >= 1) { Next("sweep", 7); Nt = .8; }
            }
            else if (St == "sweep")
            {
                double e = Math.Min(1, U / 7); k3 = e * e * (3 - 2 * e); s0 = .9; d0 = .8; s1 = .5; d1 = .15; bag = 1.6 - .7 * k3; depth = 1 - k3 * .85;
                if (!Said && near && U > 1) { Said = true; if (ChronOnce == null || ChronOnce("seine1") || t - toldAt > 240) { toldAt = t; Say("Рыбаки тянут невод — в нём плещется рыба!"); } }   // «Жители впервые ловили рыбу неводом»
                if ((Nt -= dt) <= 0)
                {
                    Nt = .35 + Rand() * .45; double r = .25 + Rand() * .45, s = (Rand() - .5) * .8, x = X + wx * (.3 + r * bag * .7) + wz * s, z = Z + wz * (.3 + r * bag * .7) - wx * s, a = Rand() * 6.283, x1 = x + Math.Sin(a) * .3, z1 = z + Math.Cos(a) * .3;
                    if (Water(x, z) && Water(x1, z1)) { double h = .16 + Rand() * .1; Leap?.Invoke(x, z, x1, z1, h); Leaps++; if (near) Beep(520, .06, .004, "sine", 300); }
                }
                if (e >= 1) Next("haul", 3);
            }
            else if (St == "haul")
            {
                double e = Math.Min(1, U / 3); k3 = e * e * (3 - 2 * e); s0 = .5; d0 = .15; s1 = .45; d1 = -.25; bag = .9 - .9 * k3; lean = -.3; depth = .15 * (1 - k3);
                if (near && Due(.55 * 3, dt)) { Beep(523, .12, .01, "triangle", 660); Beep(784, .16, .01, "triangle", 988, .14); }
                if (e >= .55 && fish.Count == 0) for (int q = 0; q < NF; q++) { double s = (Rand() - .5) * .6, d = .02 + Rand() * .22, ry = Rand() * 6.283, ph = Rand() * 6; fish.Add(new Catch { X = X + wz * s + wx * d, Z = Z - wx * s + wz * d, Ry = ry, Ph = ph, Sp = 6 + Rand() * 5, On = true }); }
                if (e >= 1) { Next("pick", 4.5); Nt = 1.2; }
            }
            else
            {
                s0 = s1 = .45; d0 = d1 = -.25; bag = 0; bow = 1; if ((Nt -= dt) <= 0) { Nt = .8; var q = fish.Find(o => o.On); if (q != null) { q.On = false; Caught++; if (near) Beep(880, .04, .004, "square", 700); } }
                if (U >= 4.5) { Finish(); Cool = 220 + Rand() * 120; return; }
            }
            var H = new double[2][];                   // the hands
            for (int k = 0; k < 2; k++)
            {
                var f = Band[k]; var p = Way(k, s0, d0, s1, d1, k3); f.X += (p[0] - f.X) * .3; f.Z += (p[1] - f.Z) * .3; wet[k] = sites.WaterAt(folk.CellOf(f)); f.SitY = wet[k] ? (chest - land.StandY(f.X, f.Z)) * Math.Min(1, depth * 1.4) : 0;
                f.Rot = St == "sweep" ? Math.Atan2(Bx - f.X, Bz - f.Z) : A; f.RotX += ((Reduced ? .5 : 1) * (lean + bow * .55 * (.6 + .4 * Math.Sin(t * 4 + k * 2))) - f.RotX) * Math.Min(1, dt * 6); f.Wait = 99;
                H[k] = new[] { f.X + Math.Sin(f.Rot) * .07, f.Z + Math.Cos(f.Rot) * .07 };
            }
            Bx = (H[0][0] + H[1][0]) / 2 + wx * bag; Bz = (H[0][1] + H[1][1]) / 2 + wz * bag;
            if (St == "set" || St == "pick" || St == "haul" && U > 2.2)
            {
                double hs = St == "set" ? Math.Min(1, U * 2) : St == "haul" ? Math.Min(1, (U - 2.2) * 2) : 1, hx = X + wx * .05, hz = Z + wz * .05;
                Heap.Add(M4.Mul(M4.T(hx + TerraMath.Wdx(hx, hz), land.StandY(hx, hz) - .01, hz + TerraMath.Wdz(hx, hz)), M4.RY(A), M4.S(1.2 * hs, .35 * hs, .8 * hs)));
            }
            else
            {
                double[] last = null;
                for (int k = 0; k < NK; k++)
                {
                    double v = k / (NK - 1.0), a0 = (1 - v) * (1 - v), a1 = 2 * v * (1 - v), a2 = v * v, x = a0 * H[0][0] + a1 * Bx + a2 * H[1][0], z = a0 * H[0][1] + a1 * Bz + a2 * H[1][1]; bool tip = k == 0 || k == NK - 1; var f = Band[k == 0 ? 0 : 1];
                    var P = new[] { x + TerraMath.Wdx(x, z), tip ? land.StandY(f.X, f.Z) + f.SitY + .19 : Lies(x, z, t, k), z + TerraMath.Wdz(x, z) }; double sc = tip ? .01 : 1;
                    Float.Add(M4.Mul(M4.T(P[0], P[1], P[2]), M4.S(sc, sc, sc))); if (last != null) Rope.Add(M4.Beam(last, P, .008)); last = P;
                }
            }
            foreach (var q in fish)
            {
                if (!q.On) continue;
                double hop = Math.Max(0, Math.Sin(t * q.Sp + q.Ph)); Fish.Add(M4.Xyz(q.X + TerraMath.Wdx(q.X, q.Z), land.StandY(q.X, q.Z) + .03 + hop * .05 * (Reduced ? .4 : 1), q.Z + TerraMath.Wdz(q.X, q.Z), 0, q.Ry, 1.35 + hop * .5, .9));
            }
        }
        double[] Way(int k, double s0, double d0, double s1, double d1, double e) { double[] a = Slot(k, s0, d0), b = Slot(k, s1, d1); return new[] { a[0] + (b[0] - a[0]) * e, a[1] + (b[1] - a[1]) * e }; }
    }
}
