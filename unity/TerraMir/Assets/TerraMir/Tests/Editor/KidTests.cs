// Checks the children of step U72 against the prototype's rules: none for a first-level house, one for a second-level
// house and two for a third (eight at most), the first told and in the chronicle; a child appears on free land by its
// house and runs about there; in the evening the children walk to the door and shrink away inside, in the morning they
// come out again; at a festival they run before the hall and cheer facing it; a child whose house is no longer upgraded
// loses its home. Step U73: their games on the playground decorations, where the prototype's kidPose puts them (golden
// poses), the room each takes, the story bench only with a teller on it, and going home when the game is over or gone.
// Step U74: riding the turning carousel and the seesaw (golden poses), the seesaw's beam with none, one and two on it.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class KidTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Kids kids;
        double eve; int toasts; bool rain;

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
            folk = new Folk(land, lands, sites.Hall.I, sites.Hall.J, 7, works.Stock) { Sites = sites };
            sites.Folk = folk;
            eve = 0; toasts = 0; rain = false;
            kids = new Kids(folk, land, lands, sites) { Eve = () => eve, RainNow = () => rain };
            kids.Toast += (msg, secs) => toasts++;
        }

        double t;
        void Run(double secs) { for (double s = 0; s < secs; s += .05) { t += .05; kids.Update(.05, t); } }

        bool NearHouse(Kids.Kid h, Building b) => h.X > b.I - 2 && h.X < b.I + 4 && h.Z > b.J - 2 && h.Z < b.J + 4;

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        Building House(int lvl)
        {
            var h = new Building { T = "house", I = 15, J = 13, Done = true, Prog = 1, Lvl = lvl, Style = "cottage" };
            sites.List.Add(h); sites.IndexBuildings();
            return h;
        }

        // kidPose in the prototype (ph 1.3, t0 10) at 14,16 and, for the boat, at the shore cell 2,1
        [Test]
        public void ThePoses()
        {
            var decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, sites) { Unseat = folk.Unseat };
            folk.ShoreRot = decor.WaterRot;
            var h = kids.List[0]; h.Ph = 1.3; h.T0 = 10;
            const double N = double.NaN;
            void Check(int i, int j, int k, int slot, double tt, double x, double z, double rot, double lift, double hop)
            {
                int c = Put(i, j, k); h.Play = c; h.Pk = k; h.Slot = slot;
                kids.Pose(h, tt, out double l, out double hp);
                string at = k + " slot " + slot + " at " + tt;
                Assert.AreEqual(x, h.X, 1e-9, at); Assert.AreEqual(z, h.Z, 1e-9, at); Assert.AreEqual(rot, h.Rot, 1e-9, at);
                if (double.IsNaN(lift)) Assert.IsTrue(double.IsNaN(l), at); else Assert.AreEqual(lift, l, 1e-9, at);
                Assert.AreEqual(hop, hp, 1e-9, at);
                Put(i, j, 0);
            }
            Check(14, 16, 27, 0, 13.7, 14.38, 16.65, 2.4668517113662407, 1.2300000476837158, 0.0022589089887414785);
            Check(14, 16, 27, 2, 13.7, 14.69, 16.54, 4.504892753949488, 1.2300000476837158, 0.0022589089887414785);
            Check(14, 16, 28, 0, 10.5, 14.08, 16.5, 1.5707963267948966, 1.4800000476837158, 0);
            Check(14, 16, 28, 1, 10.5, 14.924797297297298, 16.77072972972973, -0.2709468503384207, N, 0.049892790175440606);
            Check(14, 16, 28, 0, 11.7, 14.4775, 16.5, 1.5707963267948966, 1.6525000476837164, 0);
            Check(14, 16, 28, 0, 13.9, 14.04, 16.818, 3.141592653589793, N, 0.049984633425103286);
            Check(14, 16, 28, 1, 13.9, 14.53076388888889, 16.5, 1.5707963267948966, 1.606458381017048, 0);
            Check(14, 16, 29, 1, 12.3, 14.25884769769108, 16.8438685316965, 7.242388980384691, N, 0.004458675986541006);
            Check(14, 16, 48, 0, 10.6, 14.93, 16.3, 4.71238898038469, 1.5692308169144848, 0.00933919936580913);
            Check(14, 16, 48, 1, 13, 14.7, 16.44, 2.1699223340196596, 2.0000000476837156, 0.04134327342344723);
            Check(14, 16, 48, 0, 17.5, 14.93, 16.3, 4.71238898038469, 1.520000047683716, 0);
            Check(14, 16, 48, 0, 18.2, 14.96, 16.24, 1.5707963267948966, N, 0.04930949030757281);
            Check(14, 16, 61, 0, 10.5, 14.96, 16.5, 4.71238898038469, 1.2000000476837158, 0.0399930988916053);
            Check(14, 16, 61, 0, 11.3, 14.729999999999999, 16.5, 4.71238898038469, 1.1700000476837158, 0);
            Check(14, 16, 61, 0, 13, 14.5, 16.5, 4.71238898038469, 1.1400000476837158, 0);
            Check(14, 16, 61, 0, 14.7, 14.729999999999999, 16.5, 1.5707963267948966, 1.1700000476837158, 0);
            Check(14, 16, 61, 0, 15.5, 14.96, 16.5, 2.1894586384478734, 1.2000000476837158, 0);
            Check(14, 16, 61, 0, 17.2, 14.056870828061324, 16.268404367534828, 5.8015926535897915, N, 0.020848944311841915);
            Check(14, 16, 65, 0, 11, 15.03, 16.64, 4.91238898038469, 1.1600000476837158, 0);
            Check(14, 16, 65, 1, 14.4, 15.02, 16.32, 4.5123889803846895, 1.1600000476837158, 0);
            Check(14, 16, 88, 2, 12.1, 14.77, 16.79, 4.690984498856951, 1.1500000476837158, 0);
            Check(2, 1, 33, 1, 12.5, 2.5, 1.34, 6.283185307179586, 1.2676491188375187, 0);
            Check(2, 1, 33, 0, 12.5, 2.5, 1.62, 3.141592653589793, 1.2676491188375187, 0);
        }

        [Test]
        public void TheCarouselAndSeesaw()
        {
            var h = kids.List[0]; h.Ph = 1.3; h.T0 = 10;
            int c = Put(14, 16, 35);
            Assert.AreEqual(35, kids.PlayKind(c));
            Assert.AreEqual(15.168435054205368, Kids.CarAng(c, land.W, 12.3), 1e-9);
            h.Play = c; h.Pk = 35; h.Slot = 0;
            kids.Pose(h, 12.3, out double l, out double hp);
            Assert.AreEqual(14.654119383784446, h.X, 1e-9); Assert.AreEqual(16.24261465554173, h.Z, 1e-9); Assert.AreEqual(16.739231381000266, h.Rot, 1e-9);
            Assert.AreEqual(1.4633658737998911, l, 1e-9); Assert.AreEqual(0.0, hp, 1e-12);
            h.Slot = 3;
            kids.Pose(h, 15.1, out l, out hp);
            Assert.AreEqual(14.461206299869765, h.X, 1e-9); Assert.AreEqual(16.20251882609112, h.Z, 1e-9); Assert.AreEqual(23.691620361384956, h.Rot, 1e-9);
            Assert.AreEqual(1.4519406647296234, l, 1e-9);

            // the seesaw: at its end, up or down with the beam, bobbing when alone on it
            Put(14, 16, 47);
            Assert.AreEqual(47, kids.PlayKind(c));
            kids.SawTh[c] = .2; h.Pk = 47; h.Slot = 0;
            kids.Pose(h, 13.3, out l, out hp);
            Assert.AreEqual(14.5, h.X, 1e-9); Assert.AreEqual(16.87, h.Z, 1e-9); Assert.AreEqual(System.Math.PI, h.Rot, 1e-9);
            Assert.AreEqual(1.3764923952895431, l, 1e-9); Assert.AreEqual(0.04837359144477408, hp, 1e-9);
            h.Slot = 1;
            kids.Pose(h, 13.3, out l, out hp);
            Assert.AreEqual(14.5, h.X, 1e-9); Assert.AreEqual(16.13, h.Z, 1e-9); Assert.AreEqual(0.0, h.Rot, 1e-9);
            Assert.AreEqual(1.5235077000778885, l, 1e-9); Assert.AreEqual(0.04837359144477408, hp, 1e-9);

            // the beam: empty it rests on one end (hash .396 here: the near one), tips toward one child, see-saws under two
            kids.SawTh.Clear();
            kids.UpdateSeesaws(.1, 5);
            Assert.AreEqual(-.27, kids.SawTh[c], 1e-12);
            var b = new Building { T = "house", I = 15, J = 13, Done = true, Lvl = 3 };
            h.B = b; h.Ok = true; h.St = "play"; h.Play = c; h.Slot = 0;
            kids.UpdateSeesaws(.1, 5);
            Assert.AreEqual(-.27 + .54 * .4, kids.SawTh[c], 1e-12, "toward the lone child's end");
            Assert.IsFalse(folk.ChronKeys.Contains("saw1"));
            var g = kids.List[1]; g.B = b; g.Ok = true; g.St = "play"; g.Pk = 47; g.Play = c; g.Slot = 1;
            kids.UpdateSeesaws(1, 7);
            Assert.AreEqual(.27 * System.Math.Sin(7 * 1.9 + 0.39631146696046926 * 6), kids.SawTh[c], 1e-9, "up and down under two");
            Assert.IsTrue(folk.ChronKeys.Contains("saw1"));
            hp = 0;
            kids.Pose(h, 13.3, out l, out hp);
            Assert.AreEqual(0.0, hp, 1e-12, "not alone: no bobbing");

            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/playmesh").bytes);
            CollectionAssert.AreEqual(new[] { "cartop", "sawbeam" }, list.Select(m => m.Type).ToArray());
            CollectionAssert.AreEqual(new[] { 1308, 252 }, list.Select(m => m.N).ToArray());
        }

        [Test]
        public void TheGames()
        {
            var b = House(3);
            int c = land.Idx(18, 15);
            Assert.AreEqual(0, kids.PlayKind(c));
            Put(18, 15, 27);
            Assert.AreEqual(27, kids.PlayKind(c));
            Assert.AreEqual(3, Kids.KID_CAP[27]); Assert.AreEqual(2, Kids.KID_CAP[28]); Assert.AreEqual(1, Kids.KID_CAP[82]);

            // both children go to play on the sandbox now and then, each in its own place, and go home when it is over
            bool[] played = new bool[2]; bool left = false;
            string[] was = { "", "" };
            for (int s = 0; s < 3600 && !(played[0] && played[1] && left); s++)
            {
                t += .05; kids.Update(.05, t);
                var ks = kids.List.Where(q => q.B != null).ToList();
                Assert.AreEqual(2, ks.Count);
                for (int k = 0; k < 2; k++)
                {
                    var q = ks[k];
                    if (q.St == "play")
                    {
                        played[k] = true;
                        Assert.AreEqual(c, q.Play); Assert.AreEqual(27, q.Pk); Assert.That(q.Pt, Is.LessThanOrEqualTo(28.0));
                        Assert.AreEqual(c, Guide.CellAt(land, q.X, q.Z), "in the sandbox");
                        if (was[k] == "play") Assert.That(q.Y - land.CurY[c] - .03, Is.InRange(0.0, .1 + 1e-9));   // posed from the frame after it came
                        Assert.AreEqual(TerraMath.Wdx(18.5, 15.5), q.Wx, 1e-12); Assert.AreEqual(TerraMath.Wdz(18.5, 15.5), q.Wz, 1e-12);
                    }
                    else if (was[k] == "play")
                    {
                        Assert.AreEqual(-1, q.Play); Assert.IsTrue(q.St == "walk" && q.Next == "home" || q.St == "home");
                        left = true;
                    }
                    was[k] = q.St;
                }
                if (ks[0].St == "play" && ks[1].St == "play") Assert.AreNotEqual(ks[0].Slot, ks[1].Slot);
            }
            Assert.IsTrue(played[0] && played[1], "both played"); Assert.IsTrue(left, "and went home after");

            // the sandbox taken away: the game is over at once
            for (int s = 0; s < 2400 && !kids.List.Any(q => q.St == "play"); s++) { t += .05; kids.Update(.05, t); }
            var p = kids.List.First(q => q.St == "play");
            Put(18, 15, 0);
            Assert.AreEqual(0, kids.PlayKind(c));
            t += .05; kids.Update(.05, t);
            Assert.AreNotEqual("play", p.St); Assert.AreEqual(-1, p.Play);

            // room: the others playing there or on their way
            var k0 = kids.List[0]; var k1 = kids.List[1];
            k0.B = b; k0.Ok = true; k0.Play = c; k0.St = "play";
            k1.B = b; k1.Ok = true; k1.Play = c; k1.St = "walk"; k1.Next = "play";
            Assert.AreEqual(1, kids.At(c, k0)); Assert.AreEqual(1, kids.At(c, k1)); Assert.AreEqual(2, kids.At(c, kids.List[2]));
            k1.Next = "home";
            Assert.AreEqual(0, kids.At(c, k0));
        }

        [Test]
        public void TheStoryListeners()
        {
            folk.Spawn(3);
            House(3);
            int c = Put(18, 15, Folk.T_STORY);
            Assert.AreEqual(0, kids.PlayKind(c), "no teller on the bench");
            var f = folk.People[0];
            folk.Resting[c] = 1; f.RestC = c; folk.Sit(f);
            Assert.IsTrue(f.Rest && f.Story);
            Assert.AreEqual(88, kids.PlayKind(c));

            Kids.Kid k = null;
            for (int s = 0; s < 3600 && k == null; s++) { t += .05; kids.Update(.05, t); k = kids.List.FirstOrDefault(q => q.St == "play"); }
            Assert.IsNotNull(k, "a child came to listen");
            Assert.AreEqual(88, k.Pk); Assert.That(k.Pt, Is.InRange(26.0, 40.0), "the story keeps them 12 s longer");
            t += .05; kids.Update(.05, t);
            Assert.AreEqual("play", k.St);
            Assert.That(k.Y - (land.CurY[c] - .05), Is.InRange(0.0, .03 + 1e-9));
            folk.EndRest(f);
            Assert.AreEqual(0, kids.PlayKind(c));
            t += .05; kids.Update(.05, t);
            Assert.AreNotEqual("play", k.St);
        }

        // step U79: hard rain (rainNow) sends them in by day too, and they come out again after it
        [Test]
        public void TheRainSendsThemIn()
        {
            House(3);
            Run(8);
            Assert.AreEqual(2, kids.WithHome());
            rain = true;
            Run(25);
            foreach (var q in kids.List.Where(q => q.B != null)) { Assert.AreEqual("in", q.St); Assert.IsFalse(q.Shown); }
            rain = false;
            Run(25);
            foreach (var q in kids.List.Where(q => q.B != null)) { Assert.AreNotEqual("in", q.St); Assert.IsTrue(q.Shown); }
        }

        [Test]
        public void ChildrenOfUpgradedHouses()
        {
            var h = new Building { T = "house", I = 15, J = 13, Done = true, Prog = 1, Lvl = 1, Style = "cottage" };
            sites.List.Add(h); sites.IndexBuildings();
            Assert.AreEqual(Kids.KID_N, kids.List.Count);
            Run(3);
            Assert.AreEqual(0, kids.WithHome(), "a first-level house has none");
            Assert.AreEqual(0, toasts);

            h.Lvl = 2;
            Run(3);
            Assert.AreEqual(1, kids.WithHome());
            var k0 = kids.List.First(q => q.B != null);
            Assert.AreSame(h, k0.B); Assert.IsTrue(k0.Ok);
            Assert.AreEqual(1, toasts); Assert.IsTrue(folk.ChronKeys.Contains("kid1"));
            Assert.IsTrue(k0.Shown); Assert.That(k0.Grow, Is.GreaterThan(.01));
            Assert.IsTrue(NearHouse(k0, h), "by its house");
            Assert.IsTrue(kids.Land(land.Idx((int)System.Math.Floor(k0.X), (int)System.Math.Floor(k0.Z)), h), "on free land");
            Assert.AreEqual(Kids.KID_COL[k0.K], k0.Col);

            // runs about by the house for a while
            for (int k = 0; k < 20; k++)
            {
                Run(1);
                Assert.IsTrue(k0.St == "home" || k0.St == "walk"); Assert.IsTrue(NearHouse(k0, h));
                Assert.AreEqual(land.StandY(k0.X, k0.Z), k0.Gy, 1e-12); Assert.That(k0.Y - k0.Gy, Is.InRange(0.0, .07 + 1e-9));
            }
            Assert.AreEqual(1, toasts, "told once");

            // a third level: two
            h.Lvl = 3;
            Run(3);
            Assert.AreEqual(2, kids.WithHome());
            Assert.IsFalse(folk.ChronKeys.Contains("kid8"));

            // the evening: in at the door, shrinking away
            eve = .8;
            Run(25);
            foreach (var q in kids.List.Where(q => q.B != null))
            {
                Assert.AreEqual("in", q.St); Assert.IsFalse(q.Shown); Assert.AreEqual(0.0, q.Grow, 1e-12);
                Assert.AreEqual(h.I + 1, q.X, .6); Assert.AreEqual(h.J + 2.02, q.Z, .6);
            }
            // the morning: out again
            eve = 0;
            Run(25);
            foreach (var q in kids.List.Where(q => q.B != null)) { Assert.AreNotEqual("in", q.St); Assert.IsTrue(q.Shown); }

            // a festival: before the hall, cheering facing it
            folk.FestT = 60;
            Run(25);
            var hall = sites.Hall;
            foreach (var q in kids.List.Where(q => q.B != null))
            {
                Assert.AreEqual("fest", q.St);
                int c = Guide.CellAt(land, q.X, q.Z), i = c % land.W, j = c / land.W;
                Assert.That(j, Is.InRange(hall.J + 2, hall.J + 3)); Assert.That(i, Is.InRange(hall.I - 1, hall.I + 2));
                Assert.AreEqual(System.Math.Atan2(hall.I + 1 - q.X, hall.J + 1 - q.Z), q.Rot, 1e-9);
            }
            folk.FestT = 0;
            Run(10);
            foreach (var q in kids.List.Where(q => q.B != null)) Assert.AreNotEqual("fest", q.St);

            // back to the first level: no home
            h.Lvl = 1;
            Run(3);
            Assert.AreEqual(0, kids.WithHome());
            Assert.IsTrue(kids.List.All(q => !q.Shown));
        }
    }
}
