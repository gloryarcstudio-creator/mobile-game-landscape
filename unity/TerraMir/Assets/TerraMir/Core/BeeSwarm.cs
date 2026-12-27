// The bee swarm (step U607), the prototype's updateRoj75 (rojStart, rojSeek, rojSit, rojFolk, rojAway): in the first third of the summer, by day (eve
// under .4), not in rain over .3, once in four to six minutes the bees leave a hive as a cloud (out, 5 s), fly to a tree 1.5..6.5 cells away (fly,
// 8 s) and hang under its crown (hang). A resident within 26 who is free, or is about to wander, comes in a veiled hat, holds a wicker box up and the
// cluster shrinks into it (catch, 5 s), then carries the box about for a while. Nobody in 70 s, the evening, rain or a felled tree: the swarm flies
// off (away, 7 s). The first swarm and the first catch go in the chronicle; the messages come for those near the view. The sounds are not ported, nor
// is driving the swarm away with a tap. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class BeeSwarm : OutingScene
    {
        public const int N = 36;                       // ROJ_N
        public static readonly string[] STATES = { "off", "out", "fly", "hang", "catch", "away" };
        static readonly int[][] ROUND = { new[] { 0, 1 }, new[] { 1, 0 }, new[] { 0, -1 }, new[] { -1, 0 }, new[] { 1, 1 }, new[] { -1, 1 }, new[] { 1, -1 }, new[] { -1, -1 } };
        protected override string Hook => "roj75";
        public Func<List<int>> Hives = () => null;     // hiveCells: the beehives out of the fog, in cell order
        public double Next = 90, Mute, Buzz;           // rojNext, rojSay, rojBuzz
        public int Turn, Swarms, Caught, Flown;        // t75s, rojN, rojCaught, rojGone
        // the swarm: how long the stage lasts, its hive, tree and the cell to stand on, how big the cluster is, where the cloud is, when it looks for somebody
        public double T, Big, Big0, Cx, Cy, Cz, Seeks;
        public int Hive = -1, Tree = -1, Stand = -1;
        public Folk.Person By;                         // who comes for it
        double hx, hy, hz; double[] at = new double[4];   // the hive; where it hangs and which way
        readonly Dictionary<Folk.Person, double> boxes = new Dictionary<Folk.Person, double>();   // rjBoxT: who carries a box, until when
        readonly List<double[]> bodies = new List<double[]>();
        public readonly Part Bee, Cluster, Box, Hat;

        public BeeSwarm(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 75) : base(land, lands, sites, folk, seed)
        {
            Bee = NewPart("rs_roj_bee", N, false); Cluster = NewPart("rs_roj_cluster", 1, true); Box = NewPart("rs_roj_box", 2, true); Hat = NewPart("rs_roj_hat", 12, false);
        }

        bool Room(int c, int tree) => land.Obj[c] == 0 && !land.Thorny(c) && land.Bld[c] == 0 && land.Heights[c] >= 2 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && !lands.Hidden(c) && land.Heights[c] == land.Heights[tree];   // rojStand
        int Beside(int tree)   // rojKc
        {
            int i = tree % land.W, j = tree / land.W;
            foreach (var d in ROUND) if (land.Inb(i + d[0], j + d[1]) && Room(land.Idx(i + d[0], j + d[1]), tree)) return land.Idx(i + d[0], j + d[1]);
            return -1;
        }
        int TreeFor(int hive)   // rojTree
        {
            int hi = hive % land.W, hj = hive / land.W, best = -1; double bd = 99;
            for (int j = hj - 6; j <= hj + 6; j++)
                for (int i = hi - 6; i <= hi + 6; i++)
                {
                    if (!land.Inb(i, j)) continue; int c = land.Idx(i, j); if (land.Obj[c] != Flora.T_TREE || lands.Hidden(c) || folk.Reserved.Contains(c)) continue;
                    double d = Hyp(i - hi, j - hj); if (d < 1.5 || d > 6.5 || Beside(c) < 0) continue;
                    int near = 0; foreach (var q in DIRS) if (land.Inb(i + q[0], j + q[1]) && land.Obj[land.Idx(i + q[0], j + q[1])] == Flora.T_TREE) near++;
                    double e = d + near * 1.2 + TerraMath.Hash(i * .7 + 3, j * 1.9 + Turn) * 1.5; if (e < bd) { bd = e; best = c; }
                }
            return best;
        }
        double[] Under(int tree, int k)   // rojHang
        {
            var a = TrunkAt(tree); double dx = k % land.W + .5 - a[0], dz = k / land.W + .5 - a[1], l = Hyp(dx, dz); if (l == 0) l = 1;
            if (land.Canopy != null && land.Canopy.Rim(tree, a[2], Math.Atan2(dz, dx), .74) is double[] rim) return new[] { rim[0], rim[1] + .02, rim[2], Math.Atan2(dx, dz) };     // step U770
            double o = .3 * a[2], px = a[0] + dx / l * o, pz = a[1] + dz / l * o;
            return new[] { px + TerraMath.Wdx(px, pz), land.CurY[tree] + .6 * a[2], pz + TerraMath.Wdz(px, pz), Math.Atan2(dx, dz) };
        }

        bool Good() { var h = Hives(); return h != null && h.Count > 0 && Summer < .35 && EveNow < .4 && !(Wet > .3); }   // rojOk
        public override bool Start(bool any)   // rojStart
        {
            var h = Hives(); if (St != "off" || h == null || h.Count == 0) return false;
            Turn = (Turn + 1) % 97; var L = new List<int>(h);
            if (L.Count <= 12) TerraMath.CoinSort(L, Rand); else for (int k = L.Count - 1; k > 0; k--) { int o = (int)Math.Floor(Rand() * (k + 1)); int c = L[k]; L[k] = L[o]; L[o] = c; }
            foreach (int c in L)
            {
                if (lands.Hidden(c)) continue; int tree = TreeFor(c); if (tree < 0) continue;
                St = "out"; T = 0; Hive = c; Tree = tree; Stand = Beside(tree); hx = c % land.W + .5; hy = land.CurY[c] + .3; hz = c / land.W + .5; at = Under(tree, Stand);
                By = null; Seeks = 4; Big = Big0 = 0; Cx = hx; Cy = hy; Cz = hz; Swarms++; Next = 240 + Rand() * 120;
                if ((ChronOnce == null || ChronOnce("roj1")) || NearCam(c) && Mute <= 0) { Mute = 60; Say("Пчёлы роятся: рой вылетел из улья"); }   // «Из улья впервые вылетел пчелиный рой»
                return true;
            }
            if (!any) Next = 30;
            return false;
        }

        bool Seek()   // rojSeek: the nearest of those with nothing to do
        {
            double x = Tree % land.W + .5, z = Tree / land.W + .5, bd = 1e9; Folk.Person best = null;
            foreach (var f in folk.People) { if (!folk.SceneFree(f)) continue; double d = Hyp(f.X - x, f.Z - z); if (d < bd && d < 26) { bd = d; best = f; } }
            return best != null && Send(best);
        }
        bool Send(Folk.Person f)   // rojSeekF
        {
            int ti = Tree % land.W, tj = Tree / land.W, tree = Tree; if (Hyp(f.X - ti - .5, f.Z - tj - .5) >= 26) return false;
            int k = Room(Stand, tree) && Empty(Stand) ? Stand : -1;
            var way = folk.BfsPath(folk.CellOf(f), c => k >= 0 ? c == k : Room(c, tree) && Empty(c) && Math.Abs(c % land.W - ti) <= 1 && Math.Abs(c / land.W - tj) <= 1 && c != tree);
            if (way == null || way.Count > 40) return false;
            By = f; SetOut(new Goer(), f, way); return true;
        }
        public override bool Wander(Folk.Person f) => St == "hang" && By == null && T > 2 && Send(f);

        protected override bool Settle(Goer g)   // rojSit
        {
            if (St != "hang" || By != g.F || land.Obj[g.C] != 0) return false;
            var f = g.F; double x = g.C % land.W + .5, z = g.C / land.W + .5;
            f.X = x + (at[0] - x) * .45; f.Z = z + (at[2] - z) * .45; f.Rot = Math.Atan2(at[0] - f.X, at[2] - f.Z); f.SitY = 0; g.T = 0; g.Stay = 9.5; St = "catch"; T = 0; return true;
        }

        void Away()   // rojAway
        {
            St = "away"; T = 0; Big0 = Big; Flown++; var g = By != null ? Of(By) : null;
            if (g != null && !g.There) { if (By.Next == Hook) By.Next = "idle"; Drop(g); }
            if (NearCam(Tree)) Say("Рой не дождался пасечника и улетел в лес");
        }

        public override void Update(double dt, double t)
        {
            bodies.Clear(); foreach (var f in folk.People) bodies.Add(Of(f) != null || boxes.ContainsKey(f) ? Body(f, true) : null);   // where the last frame has drawn them
            Keep(dt, true); foreach (var p in Parts) p.N = 0;
            foreach (var g in Goers) if (g.There)   // rojFolk
                {
                    g.T += dt; if (!(St == "catch" && By == g.F) && g.T < 5) g.Stay = Math.Min(g.Stay, .3); g.F.RotX = g.T < 6 ? -.12 : 0;
                }
            if (Mute > 0) Mute -= dt;
            if (St == "off") { if (Next > 0) Next -= dt; else if (Good()) Start(false); else Next = 8; }
            if (St != "off") { T += dt; Stage(dt, t); }
            if (St != "off") Cloud(dt, t);
            for (int k = 0; k < folk.People.Count; k++)
            {
                var f = folk.People[k]; var g = Of(f); if (bodies[k] == null) continue;
                bool there = g != null && g.There, carries = g == null && boxes.TryGetValue(f, out double until) && until > t;
                if (g == null && !carries) { boxes.Remove(f); continue; }
                if (Hat.N < 12) Hat.Add(bodies[k]);
                if (Box.N >= 2 || !there && !carries) continue;
                double up = there ? Math.Min(1, g.T / 1.2) * (g.T < 6.5 ? 1 : Math.Max(0, 1 - (g.T - 6.5) / 1)) : 0;
                Box.Put(bodies[k], there ? M4.T(0, .3 + .24 * up, .15 + .02 * up) : M4.T(0, .24, .16));   // held up, then under the arm
            }
        }

        void Stage(double dt, double t)
        {
            if (St == "out" && T >= 5) { St = "fly"; T = 0; }
            else if (St == "fly" && T >= 8) { St = "hang"; T = 0; }
            else if (St == "hang")
            {
                bool comes = By != null && Of(By) != null;
                if (land.Obj[Tree] != Flora.T_TREE || EveNow > .7 || Wet > .5 || T > 70 && !comes) Away();
                else if (By != null && !comes) By = null;
                else if (By == null && T > 3 && (Seeks -= dt) <= 0) { Seeks = 2.5; Seek(); }
            }
            else if (St == "catch" && T >= 5)
            {
                Caught++; if (ChronOnce == null || ChronOnce("roj2") || NearCam(Tree)) Say("Пасечник поймал рой в роевню");   // «Житель впервые поймал пчелиный рой в роевню»
                if (By != null) { var g = Of(By); boxes[By] = t + Math.Max(1, g != null ? g.Stay : 0) + 9; }
                if (NearCam(Tree)) { Beep(660, .16, .008, "triangle", 880); Beep(990, .2, .006, "sine", 1320, .1); }
                St = "off"; By = null; Hive = Tree = Stand = -1;
            }
            else if (St == "away" && T >= 7) { St = "off"; By = null; Hive = Tree = Stand = -1; }
        }

        void Hanging() { if (Big > .02) Cluster.Add(M4.Xyz(at[0], at[1], at[2], 0, at[3], 0, Big * 1.3)); }
        void Cloud(double dt, double t)
        {
            double u = T, r; int n;
            if (St == "hang" || St == "catch") { Big = St == "hang" ? Math.Min(1, u / 3) : 1 - Math.Min(1, Math.Max(0, (u - 1.5) / 3)); Hanging(); }
            if (St == "out") { double a = Math.Min(1, u / 5); Cx = hx; Cz = hz; Cy = hy + .1 + a * .55; r = .08 + .4 * a; n = (int)Math.Ceiling(N * Math.Min(1, u / 2.5)); }
            else if (St == "fly") { double a = u / 8, e = a * a * (3 - 2 * a); Cx = hx + (at[0] - hx) * e; Cz = hz + (at[2] - hz) * e; Cy = hy + .65 + (at[1] - .1 - hy - .65) * e + Math.Sin(Math.PI * e) * .5; r = .48; n = N; }
            else if (St == "hang") { double a = Math.Min(1, u / 3); Cx = at[0]; Cy = at[1] - .12; Cz = at[2]; r = .48 - .3 * a; n = (int)Math.Floor(N - (N - 8) * a + .5); }
            else if (St == "catch") { Cx = at[0]; Cy = at[1] - .18; Cz = at[2]; r = .2; n = Math.Max(0, (int)Math.Floor(8 * (1 - Math.Max(0, u - 3) / 2) + .5)); }
            else
            {
                double dx = at[0] - hx, dz = at[2] - hz, l = Hyp(dx, dz); if (l == 0) l = 1;
                Cx = at[0] + dx / l * u * 1.1; Cz = at[2] + dz / l * u * 1.1; Cy = at[1] + u * .7; r = .45 + u * .08; n = (int)Math.Floor(N * (1 - Math.Max(0, u - 4) / 3) + .5);
                Big = Math.Max(0, Big0 * (1 - u / 1.2)); Hanging();
            }
            double[] box = null; if (St == "catch" && By != null && u > 1.5) { int k = folk.People.IndexOf(By); if (k >= 0 && bodies[k] != null) box = M4.Mul(bodies[k], M4.T(0, .5, .14)); }
            for (int q = 0; q < n && Bee.N < N; q++)
            {
                double a = q * 2.39996 + t * (1.6 + q % 5 * .35) * (q % 2 != 0 ? 1 : -1), h = q * .618 % 1 - .5, w = r * (.45 + .55 * (q * .377 % 1)), x = Cx + Math.Cos(a) * w, y = Cy + h * r * 1.1 + Math.Sin(t * 6 + q) * .03, z = Cz + Math.Sin(a) * w;
                if (box != null) { double v = Math.Min(1, (u - 1.5) / 2.5) * .7; x += (box[12] - x) * v; y += (box[13] + .05 - y) * v; z += (box[14] - z) * v; }
                Bee.Add(M4.Xyz(x, y, z, 0, a + 1.57 * (q % 2 != 0 ? 1 : -1), 0, 1));
            }
            if (NearCam(Tree) && St != "away" && (Buzz -= dt) <= 0) { Buzz = .18 + Rand() * .2; Beep(185 + Rand() * 45, .16, .0016, "sawtooth", 200 + Rand() * 40); }
        }
    }
}
