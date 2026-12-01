// Checks the puddles of step U83 against the prototype's pudCell, makePuddles, updatePuddles, kidPuddle and the puddle in
// kidPose: the level cells they may lie on (the start world's, golden from the prototype), eight at most and three cells
// apart, on the paths or round the houses; growing .07 a second in hard rain, drying in 85 s, gone with their ground; the
// children going to one after the rain (not in it, nor late, four at most), jumping round it (golden poses) with a splash
// each jump, told once in the chronicle, and leaving it as it dries. And the clods: thrown up, falling and shrinking.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class PuddleTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Kids kids; Puddles pd; Clods cl;
        bool hard; double rainK, eve, t;

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            land = LandShape.FromWorld(w);
            lands = Lands.FromWorld(w, land);
            works = new Earthworks(land, lands, new LandSurface(land));
            sites = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes))
                if (b.I >= 0) sites.AddStart(b.Type, b.I, b.J, b.Ruin);
            sites.IndexBuildings();
            folk = new Folk(land, lands, sites.Hall.I, sites.Hall.J, 7, works.Stock) { Sites = sites };
            sites.Folk = folk;
            hard = false; rainK = 0; eve = 0; t = 0;
            pd = new Puddles(land, lands, sites) { RainNow = () => hard };
            cl = new Clods();
            kids = new Kids(folk, land, lands, sites) { Eve = () => eve, RainNow = () => hard, Rain = over => rainK > over, Puddles = pd, Clods = cl };
        }

        void Run(double secs) { for (double s = 0; s < secs; s += .05) { t += .05; kids.Update(.05, t); } }

        Building House(int lvl)
        {
            var h = new Building { T = "house", I = 15, J = 13, Done = true, Prog = 1, Lvl = lvl, Style = "cottage" };
            sites.List.Add(h); sites.IndexBuildings();
            return h;
        }

        int Dist(int a, int b) => Mathf.Abs(a % land.W - b % land.W) + Mathf.Abs(a / land.W - b / land.W);

        [Test]
        public void TheCells()
        {
            // pudCell in the prototype's start world, i 10..25, j 10..20
            var want = new[] {
                "16,10", "17,10", "18,10", "19,10", "20,10", "16,11", "17,11", "18,11", "19,11", "20,11",
                "11,12", "12,12", "13,12", "14,12", "15,12", "16,12", "17,12", "18,12", "19,12", "20,12",
                "11,13", "14,13", "15,13", "16,13", "17,13", "18,13", "19,13", "11,14", "14,14", "15,14", "16,14", "17,14", "18,14", "19,14",
                "10,15", "11,15", "12,15", "13,15", "14,15", "15,15", "16,15", "17,15", "18,15", "10,16", "11,16", "12,16", "13,16", "14,16", "15,16", "16,16", "17,16",
                "10,17", "11,17", "12,17", "13,17", "10,18", "11,18", "12,18" };
            var got = new List<string>();
            for (int j = 10; j <= 20; j++) for (int i = 10; i <= 25; i++) if (pd.Cell(land.Idx(i, j))) got.Add(i + "," + j);
            CollectionAssert.AreEquivalent(want, got);

            int c = land.Idx(14, 16), n = land.Idx(15, 17);
            Assert.AreEqual(2, land.Heights[c]);
            land.Obj[c] = 12; Assert.IsFalse(pd.Cell(c), "a decoration"); land.Obj[c] = 0;
            land.Bld[c] = 1; Assert.IsFalse(pd.Cell(c), "a building"); land.Bld[c] = 0;
            land.BridgeAt[c] = 1; Assert.IsFalse(pd.Cell(c), "a bridge"); land.BridgeAt[c] = 0;
            land.StairCell[c] = 1; Assert.IsFalse(pd.Cell(c), "stairs"); land.StairCell[c] = 0;
            land.Heights[n] = 3; Assert.IsFalse(pd.Cell(c), "a neighbour higher"); land.Heights[n] = 2;
            Assert.IsTrue(pd.Cell(c));
        }

        [Test]
        public void OnThePathsAndByTheHouses()
        {
            hard = true; pd.Update(.1);
            Assert.AreEqual(0, pd.List.Count, "no paths and no houses: none");

            // one on a path: where the prototype puts it (hash), just begun
            int a = land.Idx(14, 16), b = land.Idx(15, 16), f = land.Idx(18, 13);
            land.Path[a] = 1;
            pd.Update(.1);
            var p0 = pd.List.Single();
            Assert.AreEqual(a, p0.C);
            Assert.AreEqual(14.586584533072891, p0.X, 1e-12); Assert.AreEqual(16.542104536210537, p0.Z, 1e-12);
            Assert.AreEqual(0.6685765399234423, p0.Sx, 1e-12); Assert.AreEqual(0.6230119883774023, p0.Sz, 1e-12); Assert.AreEqual(1.1145342470945616, p0.R, 1e-12);
            Assert.AreEqual(.007, p0.S, 1e-12);
            Assert.AreEqual(.007, pd.At(a), 1e-12); Assert.AreEqual(0.0, pd.At(b)); Assert.AreSame(p0, pd.Find(a));

            // three cells apart at least
            pd.List.Clear(); land.Path[b] = 1; land.Path[f] = 1;
            pd.Update(.1);
            Assert.AreEqual(2, pd.List.Count);
            Assert.IsTrue(pd.List.Exists(p => p.C == f)); Assert.AreEqual(1, pd.List.Count(p => p.C == a || p.C == b));

            // round a house: eight at most, all in reach of it
            land.Path[a] = 0; land.Path[b] = 0; land.Path[f] = 0; pd.List.Clear();
            House(1);
            pd.Update(.1);
            Assert.That(pd.List.Count, Is.InRange(3, 8));
            foreach (var p in pd.List)
            {
                int i = p.C % land.W, j = p.C / land.W;
                Assert.That(i, Is.InRange(12, 19)); Assert.That(j, Is.InRange(10, 17)); Assert.IsTrue(pd.Cell(p.C));
                foreach (var q in pd.List) if (q != p) Assert.That(Dist(p.C, q.C), Is.GreaterThanOrEqualTo(3));
            }

            // paths everywhere: still eight at most
            pd.List.Clear();
            for (int c = 0; c < land.N; c++) land.Path[c] = 1;
            pd.Update(.1);
            Assert.AreEqual(8, pd.List.Count);
        }

        [Test]
        public void GrowingAndDrying()
        {
            int a = land.Idx(14, 16); land.Path[a] = 1;
            hard = true; pd.Update(.1);
            var p = pd.List.Single();
            for (int s = 0; s < 10; s++) pd.Update(1);
            Assert.AreEqual(.707, p.S, 1e-9, ".07 a second");
            for (int s = 0; s < 10; s++) pd.Update(1);
            Assert.AreEqual(1.0, p.S, 1e-12, "full");
            hard = false;
            pd.Update(8.5); Assert.AreEqual(.9, p.S, 1e-12, "dry in 85 s");
            pd.Update(76); Assert.AreEqual(1, pd.List.Count);
            pd.Update(.6); Assert.AreEqual(0, pd.List.Count, "dried up");

            // gone with its ground
            hard = true; pd.Update(.1);
            Assert.AreEqual(1, pd.List.Count);
            land.Obj[a] = 12; pd.Update(.1);
            Assert.AreEqual(0, pd.List.Count, "a decoration put on it");

            Assert.AreEqual(.001, Puddles.Grow(0), 1e-12); Assert.AreEqual(.65, Puddles.Grow(.5), 1e-12); Assert.AreEqual(1.0, Puddles.Grow(.9), 1e-12);
            Assert.AreEqual(1.0, Puddles.Ripple(false, 2, .5)); Assert.AreEqual(1 + System.Math.Sin(18 + 3.5) * .03, Puddles.Ripple(true, 2, .5), 1e-12);
        }

        [Test]
        public void JumpingRoundThePuddle()
        {
            // kidPose in the prototype (ph 1.3, t0 10) by this puddle at 14,16
            int c = land.Idx(14, 16);
            pd.List.Add(new Puddles.Puddle { C = c, X = 14.586584533072891, Z = 16.542104536210537, S = .8, Sx = 0.6685765399234423, Sz = 0.6230119883774023, R = 1.1145342470945616 });
            var h = kids.List[0]; h.Ph = 1.3; h.T0 = 10; h.Play = c; h.Pk = Kids.PK_PUDDLE; h.Slot = 0; h.Pn = double.NaN;
            kids.Pose(h, 13.7, out double lift, out double hop);
            Assert.IsTrue(double.IsNaN(lift));
            Assert.AreEqual(14.585239373494147, h.X, 1e-9); Assert.AreEqual(16.382110190855123, h.Z, 1e-9);
            Assert.AreEqual(4.720796326794896, h.Rot, 1e-9); Assert.AreEqual(0.16142644179061633, hop, 1e-9);
            Assert.AreEqual(19.0, h.Pn); Assert.AreEqual(0, kids.PudJumps, "counted from the first jump on");
            h.Slot = 1;
            kids.Pose(h, 13.9, out lift, out hop);
            Assert.AreEqual(14.603895754597708, h.X, 1e-9); Assert.AreEqual(16.701165284383425, h.Z, 1e-9);
            Assert.AreEqual(7.96238898038469, h.Rot, 1e-9); Assert.AreEqual(0.06176822153436604, hop, 1e-9);
            Assert.AreEqual(0, kids.PudJumps, "the same jump");

            // the next jump splashes
            h.Pn = 18;
            kids.Pose(h, 13.9, out lift, out hop);
            Assert.AreEqual(1, kids.PudJumps); Assert.IsTrue(folk.ChronKeys.Contains(Puddles.CHRON)); Assert.AreEqual(19.0, h.Pn);
            var sp = cl.P.Where(q => q.A == 0).ToList();
            Assert.AreEqual(5, sp.Count);
            foreach (var q in sp)
            {
                Assert.AreEqual(Clods.SPLASH_COL, q.Col);
                Assert.AreEqual(h.X + TerraMath.Wdx(14.5, 16.5), q.X, 1e-12); Assert.AreEqual(land.StandY(h.X, h.Z) + .03, q.Y, 1e-12); Assert.AreEqual(h.Z + TerraMath.Wdz(14.5, 16.5), q.Z, 1e-12);
                Assert.That(q.Vy, Is.InRange(.8, 1.6)); Assert.That(q.L, Is.InRange(.35, .55)); Assert.That(q.S, Is.InRange(.3, .6));
                Assert.That(System.Math.Sqrt(q.Vx * q.Vx + q.Vz * q.Vz), Is.InRange(.3 - 1e-9, .8 + 1e-9));
            }
            Assert.AreEqual(.8, cl.Live, 1e-12);

            // a puddle dried to .25 makes none
            pd.List[0].S = .25; h.Pn = 18;
            kids.Pose(h, 13.9, out lift, out hop);
            Assert.AreEqual(1, kids.PudJumps);
        }

        [Test]
        public void ToThePuddleAfterTheRain()
        {
            House(2); Run(3);
            var h = kids.List.First(k => k.B != null);
            Assert.IsTrue(h.Ok);
            int c = land.Idx(14, 16);
            Assert.IsFalse(kids.Puddle(h), "no puddle");
            var p = new Puddles.Puddle { C = c, X = 14.5, Z = 16.5, S = .45, Sx = .7, Sz = .6 };
            pd.List.Add(p);
            Assert.IsFalse(kids.Puddle(h), "too small yet");
            p.S = .5;
            hard = true; Assert.IsFalse(kids.Puddle(h), "in hard rain"); hard = false;
            rainK = .31; Assert.IsFalse(kids.Puddle(h), "while it still rains"); rainK = .3;
            eve = .61; Assert.IsFalse(kids.Puddle(h), "late in the evening"); eve = .6;
            var others = kids.List.Where(k => k != h).Take(4).ToList();
            foreach (var o in others) { o.Pk = Kids.PK_PUDDLE; o.St = "play"; }
            Assert.IsFalse(kids.Puddle(h), "four at the puddles already");
            foreach (var o in others) { o.Pk = 0; o.St = "home"; }

            Assert.IsTrue(kids.Puddle(h));
            Assert.AreEqual(Kids.PK_PUDDLE, h.Pk); Assert.AreEqual(c, h.Play); Assert.AreEqual("walk", h.St); Assert.AreEqual("play", h.Next);
            Assert.IsTrue(double.IsNaN(h.Pn));

            // there it jumps round the puddle, splashing
            Run(10);
            Assert.AreEqual("play", h.St); Assert.AreEqual(c, h.Play);
            double dx = h.X - 14.5, dz = h.Z - 16.5;
            Assert.AreEqual(.16, System.Math.Sqrt(dx * dx + dz * dz), 1e-9);
            Assert.That(kids.PudJumps, Is.GreaterThanOrEqualTo(3));
            Assert.IsTrue(folk.ChronKeys.Contains(Puddles.CHRON));

            // the puddle drying: home
            p.S = .2; Run(.05);
            Assert.AreEqual(-1, h.Play); Assert.AreNotEqual("play", h.St);
        }

        [Test]
        public void TheClods()
        {
            Assert.IsTrue(cl.Update(.1), "a first frame puts them all away");
            Assert.IsTrue(cl.P.All(q => q.Sc == 0));
            Assert.IsFalse(cl.Update(.1), "then none flies");

            int c = land.Idx(14, 16);
            cl.Spawn(land, c);
            Assert.AreEqual(1.2, cl.Live, 1e-12);
            var five = cl.P.Where(q => q.A == 0).ToList();
            Assert.AreEqual(5, five.Count);
            foreach (var q in five)
            {
                CollectionAssert.Contains(Clods.CLOD_COLS, q.Col);
                Assert.AreEqual(System.Math.Max(land.CurY[c], LandShape.WATER) + .05, q.Y, 1e-12);
                Assert.That(q.X, Is.InRange(14.2 - .28, 14.8 + .28)); Assert.That(q.Z, Is.InRange(16.2 - .28, 16.8 + .28));
                Assert.That(q.Vy, Is.InRange(2.0, 3.8)); Assert.That(q.L, Is.InRange(.55, .9)); Assert.That(q.S, Is.InRange(.7, 1.6));
            }
            var q0 = five[0]; double y0 = q0.Y, vy0 = q0.Vy, x0 = q0.X;
            cl.Update(.1);
            Assert.AreEqual(vy0 - .75, q0.Vy, 1e-12); Assert.AreEqual(y0 + (vy0 - .75) * .1, q0.Y, 1e-12); Assert.AreEqual(x0 + q0.Vx * .1, q0.X, 1e-12);
            Assert.AreEqual(q0.S, q0.Sc, 1e-12, "full size at first");
            for (int s = 0; s < 10; s++) cl.Update(.1);
            cl.Update(.01);
            Assert.IsTrue(five.All(q => q.Sc == 0), "all down after a second");
            int more = 0;
            while (cl.Update(.1)) { more++; Assert.That(more, Is.LessThan(3)); }
            Assert.That(cl.Live, Is.LessThanOrEqualTo(0.0), "1.2 s and done");

            // from a cell under water: spray
            int wc = Enumerable.Range(0, land.N).First(x => land.Heights[x] < 2);
            cl.Spawn(land, wc);
            Assert.IsTrue(cl.P.Where(q => q.A == 0).All(q => q.Col == Clods.SPLASH_COL && System.Math.Abs(q.Y - (System.Math.Max(land.CurY[wc], LandShape.WATER) + .05)) < 1e-12));
            // a splash never cuts the clods short
            cl.Puff(1, 2, 3);
            Assert.AreEqual(1.2, cl.Live, 1e-12);
            Assert.AreEqual(96, Clods.CLOD_N);
        }
    }
}
