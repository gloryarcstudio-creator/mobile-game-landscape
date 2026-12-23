// The cooper (step U574), the prototype's updateBarrel210 (BND, bndStart): in the summer by day (eve under .5), not in rain over .2, the
// camera within 44. The place: a free open cell of the ring round a finished house within 12 of the view, not by the water, level with its
// four neighbours and with nothing tall toward the camera; scored by the distance to the camera and the house's to the view, +4 a tree
// around, +8 a building and +3 a tree toward the camera, +6 a resident within 1.4; the best twelve are tried. The barrel stands at the
// middle, the resident at (.22, −.04) faces it. States: go → set .9 s → staves (twelve of .6 s, each drops into the top hoop, their feet
// apart) → hoopB 3.2 s (five knocks drive the bottom hoop up, the staves close) → hoopM 2.2 s → done 1.6 s (the lid, a few taps). Three
// barrels at most, each stays 300 s and sinks. The first near the view goes in the chronicle, with a message. The sounds are not ported,
// their random is kept. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Cooper : ResidentScene
    {
        public static readonly string[] STATES = { "off", "go", "set", "staves", "hoopB", "hoopM", "done" };
        const int STAVES = 12;
        static readonly double[][] WOOD = { Evening.Lin(0xb88450), Evening.Lin(0xa47240), Evening.Lin(0xc4935c) };
        protected override string Hook => "barrel210";
        public readonly Part Stave, Hoop, Lid, Mallet;
        // K: how many staves stand; Splay: how far their feet are apart; Hb, Hm: the bottom and the middle hoop's way up (−1: not on)
        public sealed class Barrel { public int C; public double X, Z, Ry, K, Splay = .2, Hb = -1, Hm = -1, Lid, Age, Turn; }
        public readonly List<Barrel> Barrels = new List<Barrel>();
        Barrel cur;

        public Cooper(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 210) : base(land, lands, sites, folk, seed)
        {
            Cool = 60; Stave = NewTinted("rs_bnd_stave", STAVES * 3, true); Hoop = NewPart("rs_bnd_hoop", 9, false); Lid = NewPart("rs_bnd_lid", 3, false); Mallet = NewPart("rs_bnd_mallet", 1, false);
        }

        public bool Ok() => EveNow < .5 && !(Wet > .2) && CamDist() < 44;   // bndOk

        public bool Start(bool any)
        {
            if (St != "off" || !any && !Ok()) return false;
            var u = ToCam(); double px = CamPX(), pz = CamPZ(), tx = CamX(), tz = CamZ(); var L = new List<int>(); var cost = new Dictionary<int, double>();
            var houses = sites.List.FindAll(b => b.T == "house" && b.Done && !lands.Hidden(land.Idx(b.I, b.J)) && Hyp(b.I + 1 - tx, b.J + 1 - tz) < 12);
            Sort(houses, (a, b) => Hyp(a.I + 1 - tx, a.J + 1 - tz) - Hyp(b.I + 1 - tx, b.J + 1 - tz));
            foreach (var b in houses)
                for (int j = b.J - HomeReach; j <= b.J + 1 + HomeReach; j++)
                    for (int i = b.I - HomeReach; i <= b.I + 1 + HomeReach; i++)
                    {
                        if (!land.Inb(i, j)) continue;
                        int c = land.Idx(i, j); if (cost.ContainsKey(c) || !ByHouse(c, b) || !PlCell(c) || folk.IsShore(c) || Barrels.Exists(q => q.C == c) || !Seen(c, u[0], u[1])) continue;
                        if (Array.Exists(DIRS, d => land.Inb(i + d[0], j + d[1]) && land.Heights[land.Idx(i + d[0], j + d[1])] != land.Heights[c])) continue;
                        double k = Hyp(i + .5 - px, j + .5 - pz);
                        for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) if (land.Inb(i + di, j + dj) && land.Obj[land.Idx(i + di, j + dj)] == Flora.T_TREE) k += 4;
                        for (int st = 1; st <= 3; st++) { int q = CellAt(i + .5 + u[0] * st, j + .5 + u[1] * st); if (land.Bld[q] != 0) k += 8; else if (land.Obj[q] == Flora.T_TREE) k += 3; }
                        cost[c] = k + Crowd(i + .5, j + .5, 1.4) * 6 + Hyp(b.I + 1 - tx, b.J + 1 - tz) + FromHouse(c, b) * 3; L.Add(c);
                    }
            Sort(L, (a, b) => cost[a] - cost[b]); SeenFirst(L, 12, c => c);
            for (int s = 0; s < Math.Min(12, L.Count); s++)
            {
                int c = L[s], i = c % land.W, j = c / land.W; var f = Nearest(i + .5, j + .5); if (f == null) { if (folk.Zones) continue; return false; }
                var way = WayTo(f, c); if (way == null) continue;
                if (Barrels.Count >= 3) Barrels.RemoveAt(0);
                X = i + .5; Z = j + .5; Ry = Math.Atan2(u[0], u[1]); Barrels.Add(cur = new Barrel { C = c, X = X, Z = Z, Ry = Ry, Turn = TerraMath.Hash(i, j) * 6.283 }); Call(f, way, c); return true;
            }
            return false;
        }

        void End() { Free(.6, 1); F = null; Mallet.N = 0; St = "off"; Cool = 170 + Rand() * 110; if (cur != null && cur.Lid < 1) Barrels.Remove(cur); cur = null; }

        public override void Update(double dt, double t)
        {
            var body = F != null ? Body(F, true) : null;   // as the last frame drew the resident
            for (int q = Barrels.Count - 1; q >= 0; q--) { var B = Barrels[q]; if (B != cur) B.Age += dt; if (B.Age > 305 || land.Obj[B.C] != 0 || land.Bld[B.C] != 0 || lands.Hidden(B.C)) Barrels.RemoveAt(q); }
            if (St == "off") { if ((Cool -= dt) <= 0) { Cool = 20; if (Ok() && Start(false)) Cool = 200; } }
            else if (cur == null || (St == "go" ? Lost(dt) : Gone || F.State != "idle" || land.Obj[C] != 0 || land.Bld[C] != 0)) End();
            else
            {
                if (St == "go" && Arr) { Next("set", .9); Sx = F.X; Sz = F.Z; }
                if (St != "go") Work(dt, body);
            }
            Draw();
        }

        void Work(double dt, double[] body)
        {
            var f = F; var B = cur; bool near = NearCam(C) && CamDist() < 38; f.Wait = 99; U += dt; double e = Math.Min(1, U / Dur), bend = 0, blow = -1; var p = Pt(.22, -.04);
            if (St == "set") { double k = e * e * (3 - 2 * e); f.X = Sx + (p[0] - Sx) * k; f.Z = Sz + (p[1] - Sz) * k; if (e >= 1) Next("staves", STAVES * .6); }
            else if (St == "staves")
            {
                B.K = Math.Min(STAVES, U / .6); bend = .25; if (near && Math.Floor(B.K) > Math.Floor(B.K - dt / .6) && B.K < STAVES) Beep(420 + Rand() * 80, .04, .006, "triangle", 300);
                if (e >= 1) { B.K = STAVES; B.Hb = 0; Next("hoopB", 3.2); }
            }
            else if (St == "hoopB" || St == "hoopM")
            {
                bool low = St == "hoopB"; int knocks = low ? 5 : 3; double q = U / Dur * knocks, one = Math.Min(1, q % 1 * 1.6), on = Math.Min(1, (Math.Floor(q) + one) / knocks); blow = Math.Sin(Math.PI * one); bend = low ? .45 : .3; if (near && q % 1 * 1.6 >= 1 && (q % 1 - dt / Dur * knocks) * 1.6 < 1) Beep(low ? 520 : 600, .05, .012, "square", 400);
                if (low) { B.Hb = on; B.Splay = .2 * (1 - on); } else B.Hm = on;
                if (e >= 1) { if (low) { B.Hb = 1; B.Splay = 0; B.Hm = 0; Next("hoopM", 2.2); } else { B.Hm = 1; Next("done", 1.6); } }
            }
            else if (St == "done")
            {
                B.Lid = Math.Min(1, e * 2); blow = e < .5 ? 0 : Math.Abs(Math.Sin(e * 12)) * .6; bend = .15;
                if (!Said && near && e > .4) { Said = true; Tell("barrel1", "Бондарь собрал у дома новую бочку"); }   // «Бондарь впервые собрал у дома бочку»
                if (e >= 1) { B.Lid = 1; End(); return; }
            }
            if (St != "set") { f.X += (p[0] - f.X) * Math.Min(1, dt * 8); f.Z += (p[1] - f.Z) * Math.Min(1, dt * 8); }
            f.Rot = B.Ry - Math.PI / 2; f.RotX += ((Reduced ? bend * .6 : bend) - f.RotX) * Math.Min(1, dt * 6);
            Mallet.N = 0; if (blow >= 0) Mallet.Add(M4.Mul(body, M4.T(.12, .22, .1), M4.RX(-f.RotX - .4 + 1.3 * blow)));
        }

        void Draw()
        {
            Stave.N = Hoop.N = Lid.N = 0;
            foreach (var B in Barrels)
            {
                double y = land.StandY(B.X, B.Z) - .22 * Math.Max(0, B.Age - 300) / 5, x = B.X + TerraMath.Wdx(B.X, B.Z), z = B.Z + TerraMath.Wdz(B.X, B.Z);
                for (int q = 0; q < STAVES; q++)
                {
                    double g = Math.Min(1, Math.Max(0, B.K - q)); if (g <= 0) break;
                    double a = B.Turn + q * 2 * Math.PI / STAVES, drop = .12 * (1 - g) * (1 - g);
                    Stave.Add(M4.Mul(M4.T(x + Math.Sin(a) * .082, y + drop + .2, z + Math.Cos(a) * .082), M4.RY(a), M4.RX(-B.Splay), M4.T(0, -.2, 0)), WOOD[q % 3]);
                }
                if (B.K >= 1) Hoop.Add(M4.T(x, y + .175, z));
                if (B.Hb >= 0) { double s = 1 + B.Splay * 2.2; Hoop.Add(M4.Mul(M4.T(x, y + .012 + .02 * B.Hb, z), M4.S(s, 1, s))); }
                if (B.Hm >= 0) Hoop.Add(M4.Mul(M4.T(x, y + .07 + .03 * B.Hm, z), M4.S(1.03, 1, 1.03)));
                if (B.Lid > 0) Lid.Add(M4.Mul(M4.T(x, y + .186, z), M4.S(B.Lid, 1, B.Lid)));
            }
        }
    }
}
