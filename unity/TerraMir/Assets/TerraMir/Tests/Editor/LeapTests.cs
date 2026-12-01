// Checks the leapfrog of step U108 against the running prototype: kidLeap's place (with a grown child at home close by to
// a free cell of its own, the friend following; to a friend's game near), its refusals (no friend, a pair already, late in
// the day, in the rain), lfStay, and lfPose: one bends over, the other leaps its back and lands in front, two leaps and
// both turn round, the cell's game moving on once a frame, the fourth landing told; alone, a child just waits and hops.
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class LeapTests
    {
        const double N = double.NaN;
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Kids kids;
        double eve, rainK; int toasts;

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
            eve = 0; rainK = 0; toasts = 0;
            kids = new Kids(folk, land, lands, sites) { Eve = () => eve, RainNow = () => false, Rain = over => rainK > over, Leapfrog = true };
            kids.Toast += (msg, secs) => { if (msg == Kids.LEAP_TOAST) toasts++; };
        }

        string Cell(int c) => c % land.W + "," + c / land.W;

        Kids.Kid At(int k, Building b, double x, double z)
        {
            var h = kids.List[k]; h.B = b; h.Ok = true; h.X = x; h.Z = z; h.St = "home"; h.Grow = 1;
            return h;
        }

        [Test]
        public void WithAFriendToAFreeCell()
        {
            var house = new Building { T = "house", I = 15, J = 13, Done = true, Prog = 1, Lvl = 2, Style = "cottage" };
            sites.List.Add(house); sites.IndexBuildings();
            var h0 = At(0, house, 16.3, 15.6);
            Assert.IsFalse(kids.Leap(h0), "no friend at home");
            var h1 = At(1, house, 13.4, 15.2);
            eve = .63; Assert.IsFalse(kids.Leap(h0), "late in the day"); eve = .61;
            rainK = .31; Assert.IsFalse(kids.Leap(h0), "in the rain"); rainK = 0; eve = 0;
            int c = land.Idx(16, 15);
            kids.LF[c] = new Kids.LeapGame { Dir = -1 };
            Assert.IsTrue(kids.Leap(h0));
            Assert.AreEqual("16,15", Cell(h0.Play)); Assert.AreEqual(0, h0.Path.Count); Assert.AreEqual(Kids.PK_LEAP, h0.Pk); Assert.AreEqual("walk", h0.St); Assert.AreEqual("play", h0.Next);
            Assert.AreEqual("16,15", Cell(h1.Play), "its friend follows"); Assert.AreEqual(3, h1.Path.Count); Assert.AreEqual(Kids.PK_LEAP, h1.Pk); Assert.AreEqual("walk", h1.St);
            Assert.IsFalse(kids.LF.ContainsKey(c), "a new game");
            var h2 = At(2, house, 17.5, 16.5);
            Assert.IsFalse(kids.Leap(h2), "a pair already");
            h1.St = "home"; h1.Pk = 0;
            Assert.IsTrue(kids.Leap(h2));
            Assert.AreEqual("16,15", Cell(h2.Play), "to its friend's game"); Assert.AreEqual(2, h2.Path.Count);
            // away from them: the first grown child at home within 5 comes along
            h0.St = "home"; h0.Pk = 0; h2.St = "home"; h2.Pk = 0;
            var h3 = At(3, house, 20.5, 14.5); h1.X = 19.6; h1.Z = 14.2; h1.Grow = .95;
            Assert.IsTrue(kids.Leap(h3));
            Assert.AreEqual("20,14", Cell(h3.Play)); Assert.AreEqual(0, h3.Path.Count);
            Assert.AreEqual("20,14", Cell(h0.Play)); Assert.AreEqual(5, h0.Path.Count); Assert.AreEqual(Kids.PK_LEAP, h0.Pk);
            Assert.AreEqual("16,15", Cell(h1.Play)); Assert.AreEqual(0, h1.Pk); Assert.AreEqual("home", h1.St);
        }

        // lfPose in the prototype for a pair at 16,15 (ph 1.3 and 3.6, t0 10), frames of .05, every tenth: t, leap 0 / turn 1,
        // e, leaps, way, who leaps, the two places, then for each child x, z, rot, tilt, lift (N: none), hop; leaps landed
        static readonly double[][] TRACE =
        {
            new[] { 10.5, 0.0, 0.49999999999999994, 0.0, 1.0, 0.0, -0.51, -0.17, 16.216209246926578, 15.076251479683975, 0.5901100409029169, 0.2500875, N, 0.0, 16.405403082308858, 15.358750493227992, 0.5901100409029169, 0.8478469911219872, 1.1700760362323515, 0.0, 0.0 },
            new[] { 11.0, 0.0, 1.0000000000000002, 0.0, 1.0, 0.0, -0.51, -0.17, 16.585783981707895, 15.628090273984833, 0.5901100409029169, 0.2575699066939784, 1.2760678380309016, 0.0, 16.405403082308858, 15.358750493227992, 0.5901100409029169, 0.8499945465326719, 1.1700002401590333, 0.0, 0.0 },
            new[] { 11.5, 0.0, 1.5000000000000007, 0.0, 1.0, 0.0, -0.51, -0.17, 16.594596917691142, 15.641249506772008, 0.5901100409029169, 0.8408845628011827, 1.1703217689966152, 0.0, 16.405403082308858, 15.358750493227992, 0.5901100409029169, 0.0021529950646437855, N, 0.0, 1.0 },
            new[] { 12.0, 0.0, 0.3, 1.0, 1.0, 1.0, 0.17, -0.17, 16.594596917691142, 15.641249506772008, 0.5901100409029169, 0.8499769110385693, 1.170000862588237, 0.0, 16.405403082308858, 15.358750493227992, 0.5901100409029169, 5.453432339406573e-06, N, 0.026757859528601387, 1.0 },
            new[] { 12.5, 0.0, 0.8000000000000002, 1.0, 1.0, 1.0, 0.17, -0.17, 16.594596917691142, 15.641249506772008, 0.5901100409029169, 0.8499999415167777, 1.1700000497478296, 0.0, 16.62032500499707, 15.679665976682953, 0.5901100409029169, 0.45664717850357106, 1.4672518369915677, 0.0, 1.0 },
            new[] { 13.0, 0.0, 1.3000000000000005, 1.0, 1.0, 1.0, 0.17, -0.17, 16.594596917691142, 15.641249506772008, 0.5901100409029169, 0.023528544383114823, N, 0.0, 16.783790753073422, 15.923748520316025, 0.5901100409029169, 0.7503845399017492, 1.1735158874518894, 0.0, 2.0 },
            new[] { 13.5, 1.0, 0.1, 2.0, 1.0, 1.0, 0.17, 0.51, 16.594596917691142, 15.641249506772008, 0.5901100409029169, 5.9596664639484626e-05, N, 0.0, 16.783790753073422, 15.923748520316025, 0.5901100409029169, 0.1411664288588484, N, 0.0, 2.0 },
            new[] { 14.0, 1.0, 0.6, 2.0, 1.0, 1.0, 0.17, 0.51, 16.594596917691142, 15.641249506772008, 2.1609063676978133, 1.509554683161831e-07, N, 0.0, 16.783790753073422, 15.923748520316025, 2.1609063676978133, 0.00035756773483582114, N, 0.0, 2.0 },
            new[] { 14.5, 1.0, 1.1000000000000003, 2.0, 1.0, 1.0, 0.17, 0.51, 16.594596917691142, 15.641249506772008, 3.73170269449271, 0.8072208285073629, 1.1715099007952205, 0.0, 16.783790753073422, 15.923748520316025, 3.73170269449271, 9.057017736381319e-07, N, 0.0, 2.0 },
            new[] { 15.0, 0.0, 0.2, 2.0, -1.0, 1.0, 0.17, 0.51, 16.594596917691142, 15.641249506772008, 3.73170269449271, 0.8498916424282145, 1.1700038720686023, 0.0, 16.783790753073422, 15.923748520316025, 3.73170269449271, 2.2940987758526373e-09, N, 0.018863790720554056, 2.0 },
            new[] { 15.5, 0.0, 0.7000000000000001, 2.0, -1.0, 1.0, 0.17, 0.51, 16.594596917691142, 15.641249506772008, 3.73170269449271, 0.849999725535513, 1.1700000573706977, 0.0, 16.670075450063788, 15.753951968223452, 3.73170269449271, 0.36841962590437444, 1.4456006864294357, 0.0, 2.0 },
            new[] { 16.0, 0.0, 1.2000000000000004, 2.0, -1.0, 1.0, 0.17, 0.51, 16.594596917691142, 15.641249506772008, 3.73170269449271, 0.07778031180479472, N, 0.0, 16.405403082308858, 15.358750493227992, 3.73170269449271, 0.5206926937744305, 1.1816226584916771, 0.0, 3.0 },
            new[] { 16.5, 0.0, 0.0, 3.0, -1.0, 0.0, 0.17, -0.17, 16.594596917691142, 15.641249506772008, 3.73170269449271, 0.0001970137668827278, N, 0.0, 16.405403082308858, 15.358750493227992, 3.73170269449271, 0.8491658805248258, 1.1700294871946044, 0.0, 3.0 },
            new[] { 17.0, 0.0, 0.49999999999999994, 3.0, -1.0, 0.0, 0.17, -0.17, 16.594596917691142, 15.641249506772008, 3.73170269449271, 0.2500879990263402, N, 0.0, 16.405403082308858, 15.358750493227992, 3.73170269449271, 0.8499978872157231, 1.1700001222525727, 0.0, 3.0 },
            new[] { 17.5, 0.0, 1.0000000000000002, 3.0, -1.0, 0.0, 0.17, -0.17, 16.225022182909825, 15.08941071247115, 3.73170269449271, 0.25756990795798795, 1.2760678380309016, 0.0, 16.405403082308858, 15.358750493227992, 3.73170269449271, 0.8499999946484196, 1.1700000478725952, 0.0, 3.0 },
            new[] { 18.0, 0.0, 1.5000000000000007, 3.0, -1.0, 0.0, 0.17, -0.17, 16.216209246926578, 15.076251479683975, 3.73170269449271, 0.8408845628043844, 1.1703217689965022, 0.0, 16.405403082308858, 15.358750493227992, 3.73170269449271, 0.0021530088644574003, N, 0.0, 4.0 },
            new[] { 18.5, 1.0, 0.3, 4.0, -1.0, 0.0, -0.51, -0.17, 16.216209246926578, 15.076251479683975, 3.73170269449271, 0.012917610530764992, N, 0.0, 16.405403082308858, 15.358750493227992, 3.73170269449271, 5.45346729366684e-06, N, 0.0, 4.0 },
            new[] { 19.0, 1.0, 0.8000000000000002, 4.0, -1.0, 0.0, -0.51, -0.17, 16.216209246926578, 15.076251479683975, 6.640584781149927, 3.271968253582035e-05, N, 0.0, 16.405403082308858, 15.358750493227992, 6.640584781149927, 1.3813368822607729e-08, N, 0.0, 4.0 },
            new[] { 19.5, 1.0, 1.3000000000000005, 4.0, -1.0, 0.0, -0.51, -0.17, 16.216209246926578, 15.076251479683975, 6.873295348082503, 8.28773729239743e-08, N, 0.0, 16.405403082308858, 15.358750493227992, 6.873295348082503, 0.8460854384386018, 1.1701382086800005, 0.0, 4.0 },
            new[] { 20.0, 0.0, 0.39999999999999997, 4.0, 1.0, 0.0, -0.51, -0.17, 16.216209246926578, 15.076251479683975, 0.5901100409029169, 0.13500000020992436, N, 0.0, 16.405403082308858, 15.358750493227992, 0.5901100409029169, 0.8499900846049467, 1.1700003976388353, 0.0, 4.0 },
            new[] { 20.5, 0.0, 0.9000000000000002, 4.0, 1.0, 0.0, -0.51, -0.17, 16.525514871112787, 15.538098101375772, 0.5901100409029169, 0.42074638097417427, 1.4040524327593653, 0.0, 16.405403082308858, 15.358750493227992, 0.5901100409029169, 0.8499999748847841, 1.1700000485701352, 0.0, 4.0 },
            new[] { 21.0, 0.0, 1.4000000000000006, 4.0, 1.0, 0.0, -0.51, -0.17, 16.594596917691142, 15.641249506772008, 0.5901100409029169, 0.8198663233096964, 1.1710635892139618, 0.0, 16.405403082308858, 15.358750493227992, 0.5901100409029169, 0.007117384657087496, N, 0.0, 5.0 },
            new[] { 21.5, 0.0, 0.2, 5.0, 1.0, 1.0, 0.17, -0.17, 16.594596917691142, 15.641249506772008, 0.5901100409029169, 0.8499236728547748, 1.170002741582959, 0.0, 16.405403082308858, 15.358750493227992, 0.5901100409029169, 1.802799100581261e-05, N, 0.018863790720554056, 5.0 },
            new[] { 22.0, 0.0, 0.7000000000000001, 5.0, 1.0, 1.0, 0.17, -0.17, 16.594596917691142, 15.641249506772008, 0.5901100409029169, 0.8499998066670338, 1.1700000545072322, 0.0, 16.519118385318496, 15.528547045320563, 0.5901100409029169, 0.36841967156259264, 1.4456006864294357, 0.0, 5.0 },
            new[] { 22.5, 0.0, 1.2000000000000004, 5.0, 1.0, 1.0, 0.17, -0.17, 16.594596917691142, 15.641249506772008, 0.5901100409029169, 0.07778031201029693, N, 0.0, 16.783790753073422, 15.923748520316025, 0.5901100409029169, 0.5206926938900807, 1.1816226584875953, 0.0, 6.0 },
            new[] { 23.0, 1.0, 0.0, 6.0, 1.0, 1.0, 0.17, 0.51, 16.594596917691142, 15.641249506772008, 0.5901100409029169, 0.00019701376740325496, N, 0.0, 16.783790753073422, 15.923748520316025, 0.5901100409029169, 0.4666658805251187, N, 0.0, 6.0 },
            new[] { 23.5, 1.0, 0.49999999999999994, 6.0, 1.0, 1.0, 0.17, 0.51, 16.594596917691142, 15.641249506772008, 1.404597025166937, 4.990263415411012e-07, N, 0.0, 16.783790753073422, 15.923748520316025, 1.404597025166937, 0.0011820420986308137, N, 0.0, 6.0 },
            new[] { 24.0, 1.0, 1.0000000000000002, 6.0, 1.0, 1.0, 0.17, 0.51, 16.594596917691142, 15.641249506772008, 3.73170269449271, 0.7085812512640096, 1.1749912976391037, 0.0, 16.783790753073422, 15.923748520316025, 3.73170269449271, 2.994055450043411e-06, N, 0.0, 6.0 },
            new[] { 24.5, 0.0, 0.1, 6.0, -1.0, 1.0, 0.17, 0.51, 16.594596917691142, 15.641249506772008, 3.73170269449271, 0.8496417931511223, 1.170012690278382, 0.0, 16.783790753073422, 15.923748520316025, 3.73170269449271, 7.583797606124422e-09, N, 0.0, 6.0 },
            new[] { 25.0, 0.0, 0.6, 6.0, -1.0, 1.0, 0.17, 0.51, 16.594596917691142, 15.641249506772008, 3.73170269449271, 0.8499990926793815, 1.1700000797067964, 0.0, 16.750813315200627, 15.874507520209178, 3.73170269449271, 0.23216005660584568, 1.345973068396727, 0.0, 6.0 },
        };

        [Test]
        public void LeapingOverEachOther()
        {
            var house = new Building { T = "house", I = 15, J = 13, Done = true, Prog = 1, Lvl = 2, Style = "cottage" };
            int c = land.Idx(16, 15);
            var a = kids.List[4]; var b = kids.List[5];
            for (int k = 0; k < 2; k++)
            {
                var o = kids.List[4 + k]; o.B = house; o.Ok = true; o.Play = c; o.Pk = Kids.PK_LEAP; o.Slot = k; o.Ph = k == 1 ? 3.6 : 1.3; o.T0 = 10; o.St = "play"; o.Grow = 1; o.Pt = 20;
            }
            Assert.IsTrue(kids.LfStay(a, 17), "with its friend");
            b.St = "home";
            Assert.IsTrue(kids.LfStay(a, 15.9), "waiting for one"); Assert.IsFalse(kids.LfStay(a, 16.1), "no one came");
            b.St = "play";
            land.Obj[c] = 27; Assert.IsFalse(kids.LfStay(a, 12), "a decoration put there"); land.Obj[c] = 0;
            double t = 10; int e = 0;
            for (int q = 0; q < 300; q++)
            {
                t += .05;
                kids.Pose(a, t, out double la, out double ha);
                kids.Pose(b, t, out double lb, out double hb);
                if (q == 0) { Assert.AreEqual(28.0, a.Pt, 1e-12, "eight seconds more"); Assert.AreEqual(28.0, b.Pt, 1e-12); }
                if (q % 10 != 9) continue;
                var p = TRACE[e++]; string at = " at " + p[0];
                var g = kids.LF[c];
                Assert.AreEqual(p[1] == 0 ? "leap" : "turn", g.St, "st" + at); Assert.AreEqual(p[2], g.E, 1e-9, "e" + at); Assert.AreEqual((int)p[3], g.N, "n" + at);
                Assert.AreEqual((int)p[4], g.Dir, "dir" + at); Assert.AreEqual((int)p[5], g.J, "j" + at);
                Assert.AreEqual(p[6], g.S[0], 1e-9, "s0" + at); Assert.AreEqual(p[7], g.S[1], 1e-9, "s1" + at);
                Check(a, la, ha, p, 8, "a" + at); Check(b, lb, hb, p, 14, "b" + at);
                Assert.AreEqual((int)p[20], kids.LfN, "leaps" + at);
                Assert.AreEqual(p[20] >= 4, folk.ChronKeys.Contains(Kids.LEAP_CHRON), "chronicle" + at);
            }
            Assert.AreEqual(30, e); Assert.AreEqual(6, kids.LfN); Assert.AreEqual(1, toasts, "told once");
            // alone, it waits for a friend: no game, a hop now and then, standing up slowly
            b.St = "home";
            kids.Pose(a, 31.0, out double l1, out double h1);
            var g1 = kids.LF[c];
            Assert.AreEqual(16.594596917691142, a.X, 1e-9); Assert.AreEqual(15.641249506772008, a.Z, 1e-9); Assert.AreEqual(3.73170269449271, a.Rot, 1e-9);
            Assert.AreEqual(0.4674995009736598, a.Tilt, 1e-9); Assert.IsTrue(double.IsNaN(l1)); Assert.AreEqual(0, h1);
            Assert.IsFalse(g1.Go); Assert.AreEqual("leap", g1.St); Assert.AreEqual(0, g1.E);
            kids.Pose(a, 33.5, out l1, out h1);
            Assert.AreEqual(0.005387148755235571, h1, 1e-9); Assert.AreEqual(0.2571247255355129, a.Tilt, 1e-9);
        }

        static void Check(Kids.Kid h, double lift, double hop, double[] p, int k, string at)
        {
            Assert.AreEqual(p[k], h.X, 1e-9, "x " + at); Assert.AreEqual(p[k + 1], h.Z, 1e-9, "z " + at); Assert.AreEqual(p[k + 2], h.Rot, 1e-9, "rot " + at);
            Assert.AreEqual(p[k + 3], h.Tilt, 1e-9, "tilt " + at);
            if (double.IsNaN(p[k + 4])) Assert.IsTrue(double.IsNaN(lift), "no lift " + at); else Assert.AreEqual(p[k + 4], lift, 1e-6, "lift " + at);
            Assert.AreEqual(p[k + 5], hop, 1e-9, "hop " + at);
        }
    }
}
