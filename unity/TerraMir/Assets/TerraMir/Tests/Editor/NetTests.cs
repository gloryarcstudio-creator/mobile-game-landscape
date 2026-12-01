// Checks the butterfly nets of step U106 against the running prototype: kidNet's place (a free cell of meadow with no
// other child), its refusals (two already, in the afternoon, in the rain), kidPose's net branch (running after the
// butterfly in a figure of eight, the butterfly flying before it and coming in, the swing every 5.2 s, a caught one
// staying in the net, then fluttering off, a new one coming), a swing counted and told, and updateNets' net and butterfly.
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class NetTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Kids kids; Nets nets;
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
            nets = new Nets { ChronOnce = folk.ChronOnce };
            nets.Toast += (msg, secs) => toasts++;
            kids = new Kids(folk, land, lands, sites) { Eve = () => eve, RainNow = () => false, Rain = over => rainK > over, Nets = nets };
        }

        string Cell(int c) => c % land.W + "," + c / land.W;

        Kids.Kid At(int k, Building b, double x, double z)
        {
            var h = kids.List[k]; h.B = b; h.Ok = true; h.X = x; h.Z = z; h.St = "home"; h.Grow = 1;
            return h;
        }

        [Test]
        public void ToAFreeCellOfMeadow()
        {
            int rocks = 0;
            for (int c = 0; c < land.N; c++) if (land.Rock[c] != 0) rocks++;
            Assert.AreEqual(155, rocks, "rock cells keep them off");
            var house = new Building { T = "house", I = 15, J = 13, Done = true, Prog = 1, Lvl = 2, Style = "cottage" };
            sites.List.Add(house); sites.IndexBuildings();
            var h0 = At(0, house, 16.3, 15.6);
            Assert.IsTrue(kids.Net(h0));
            Assert.AreEqual("16,15", Cell(h0.Play)); Assert.AreEqual(0, h0.Path.Count); Assert.AreEqual(Kids.PK_NET, h0.Pk);
            Assert.AreEqual(1, h0.Nb.St); Assert.AreEqual(16.3, h0.Nb.X); Assert.AreEqual(15.6, h0.Nb.Z); Assert.AreEqual(0.0, h0.Nb.K);
            Assert.AreEqual(0, h0.Sw); Assert.AreEqual(-.75, h0.Np); Assert.AreEqual(-1.0, h0.Lc);
            var h1 = At(1, house, 16.4, 15.5);
            Assert.IsTrue(kids.Net(h1));
            Assert.AreEqual("17,15", Cell(h1.Play), "a cell to itself"); Assert.AreEqual(1, h1.Path.Count);
            var h2 = At(2, house, 17.5, 16.5);
            Assert.IsFalse(kids.Net(h2), "two already");
            h1.St = "home"; h1.Pk = 0;
            eve = .46; Assert.IsFalse(kids.Net(h2), "in the afternoon"); eve = .44;
            rainK = .31; Assert.IsFalse(kids.Net(h2), "in the rain"); rainK = 0; eve = 0;
            Assert.IsTrue(kids.Net(h2));
            Assert.AreEqual("17,16", Cell(h2.Play)); Assert.AreEqual(0, h2.Path.Count);
        }

        // kidPose in the prototype at 16,15 (ph 1.3, t0 10), frames of .05: t, x, z, rot, hop, sw, lc, the butterfly's st, x, y, z, k
        static readonly double[][] TRACE =
        {
            new[] { 10.5, 16.881634312643875, 15.362825283501834, -2.846290352468142, 0.03192563971306226, 0, -1, 1, 16.698273532623418, 1.5788480715869668, 15.314247970816469, 0.9999999999999999 },
            new[] { 11, 16.755105880853797, 15.264211372970161, -1.2880027301606407, 0.013217501018943608, 0, -1, 1, 16.51638397462682, 1.495259186667441, 15.461448632329903, 1 },
            new[] { 11.5, 16.546531470385613, 15.444541330808157, -0.7049000730693751, 0.05065932664064212, 0, -1, 1, 16.35428291172436, 1.423306290887558, 15.654256530139246, 1 },
            new[] { 12, 16.32299182268205, 15.690480287323807, -0.8875365120663697, 0.05858396613340397, 0, -1, 1, 16.18918077397386, 1.539590873087933, 15.664575078142596, 1 },
            new[] { 12.5, 16.156380729872915, 15.711076279407399, -2.410819565800608, 0.03237404547305781, 0, -1, 1, 16.077143104946845, 1.5587035675549388, 15.480197174868305, 1 },
            new[] { 13, 16.10028288440985, 15.481963731089142, 3.110179001310534, 0.012698951136828012, 0, -1, 1, 16.130425926435464, 1.4337340969182975, 15.319246511136763, 1 },
            new[] { 13.5, 16.138118251996485, 15.31498872021237, 2.633109046845079, 0, 1, 0, 2, 16.280212323317333, 1.4370622020504047, 15.332046858260727, 1 },
            new[] { 14, 16.138118251996485, 15.31498872021237, 2.633109046845079, 0, 1, 0, 2, 16.280212323317333, 1.4370622020504047, 15.332046858260727, 1 },
            new[] { 14.5, 16.138118251996485, 15.31498872021237, 2.633109046845079, 0, 1, 0, 2, 16.280212323317333, 1.4370622020504047, 15.332046858260727, 1 },
            new[] { 15, 16.138118251996485, 15.31498872021237, 2.633109046845079, 0, 1, 0, 3, 16.408095643830116, 1.6845622020504054, 15.316158919752324, 1 },
            new[] { 15.5, 16.889559221860026, 15.606109320458332, 2.9337523939885317, 0.05008226908284473, 0, 0, 1, 16.83580945645326, 1.5419058499303373, 15.374424961214496, 0.7 },
            new[] { 16, 16.876292222671896, 15.346854396236456, -2.7897875043725366, 0.05880417432656184, 0, 0, 1, 16.758711143034315, 1.5568429710807186, 15.31831305880841, 1 },
            new[] { 16.5, 16.742003851594, 15.268774568013615, -1.187019307730433, 0.033263212811939315, 0, 0, 1, 16.567715267598125, 1.432264582908536, 15.477141371486663, 1 },
            new[] { 17, 16.529883316155768, 15.464240233804647, -0.698885778904843, 0.011658907295281145, 0, 0, 1, 16.29563611192535, 1.4739364032505777, 15.663012015864522, 1 },
        };

        [Test]
        public void ChasingAndSwinging()
        {
            var h = kids.List[4]; h.Play = land.Idx(16, 15); h.Pk = Kids.PK_NET; h.Slot = 0; h.Ph = 1.3; h.T0 = 10; h.St = "play";
            h.Nb = new Nets.Fly { St = 1, X = 16.5, Y = 0, Z = 15.5, K = 0 }; h.Sw = 0; h.Np = -.75; h.Lc = -1;
            double t = 10; int e = 0;
            for (int q = 0; q < 140; q++)
            {
                if (q == 60) { h.Lc = 0; h.Got = true; }   // the prototype's swing caught it (Math.random() .3 there)
                t += .05;
                kids.Pose(h, t, out double lift, out double hop);
                if (q % 10 != 9) continue;
                var p = TRACE[e++]; string at = " at " + p[0];
                Assert.AreEqual(p[1], h.X, 1e-9, "x" + at); Assert.AreEqual(p[2], h.Z, 1e-9, "z" + at); Assert.AreEqual(p[3], h.Rot, 1e-9, "rot" + at);
                Assert.IsTrue(double.IsNaN(lift)); Assert.AreEqual(p[4], hop, 1e-9, "hop" + at);
                Assert.AreEqual((int)p[5], h.Sw, "sw" + at); Assert.AreEqual(p[6], h.Lc, "lc" + at);
                Assert.AreEqual((int)p[7], h.Nb.St, "the butterfly" + at);
                Assert.AreEqual(p[8], h.Nb.X, 1e-9, "its x" + at); Assert.AreEqual(p[9], h.Nb.Y, 1e-9, "its y" + at); Assert.AreEqual(p[10], h.Nb.Z, 1e-9, "its z" + at); Assert.AreEqual(p[11], h.Nb.K, 1e-9, "its k" + at);
            }
            Assert.AreEqual(14, e);
            Assert.AreEqual(0, nets.Sw, "that swing was decided here");
            // the next swing (u 8.7) is the net's own: counted, a catch told the first time
            kids.Pose(h, 18.7, out _, out _);
            Assert.AreEqual(1.0, h.Lc); Assert.AreEqual(1, h.Sw); Assert.AreEqual(1, nets.Sw);
            if (h.Got)
            {
                Assert.AreEqual(1, nets.N); Assert.IsTrue(folk.ChronKeys.Contains(Nets.CHRON)); Assert.AreEqual(1, toasts); Assert.AreEqual(2, h.Nb.St);
            }
            else { Assert.AreEqual(0, nets.N); Assert.AreEqual(0, toasts); Assert.AreEqual(3, h.Nb.St); }
            kids.Pose(h, 18.75, out _, out _);
            Assert.AreEqual(1, nets.Sw, "once a swing");
        }

        [Test]
        public void TheNetAndTheButterfly()
        {
            // updateNets in the prototype: a child drawn at y 1.32 at 16.62, 15.41 turned .9, its butterfly at 16.7, 1.55, 15.6 (k .8)
            var h = kids.List[4]; h.Pk = Kids.PK_NET; h.St = "play"; h.Grow = 1; h.Y = 1.32; h.X = 16.62; h.Z = 15.41; h.Rot = .9; h.Ph = 1.3;
            h.Sw = 0; h.Np = -.75; h.Nb = new Nets.Fly { St = 1, X = 16.7, Y = 1.55, Z = 15.6, K = .8 };
            Nets.Ease(h, .05, 20);
            Assert.AreEqual(-0.7312035289955018, h.Np, 1e-12, "the low sweep, wobbling");
            Nets.NetAt(h, out double x, out double y, out double z);
            Assert.AreEqual(16.548381805419922, x, 1e-5); Assert.AreEqual(1.4500000476837158, y, 1e-5); Assert.AreEqual(15.401376724243164, z, 1e-5);
            Assert.IsTrue(Nets.FlyLook(h.Nb, 20, h.Ph, out x, out y, out z, out double ry, out double sx, out double s));
            Assert.AreEqual(16.554243087768555, x, 1e-5); Assert.AreEqual(1.5499999523162842, y, 1e-5); Assert.AreEqual(15.60892105102539, z, 1e-5);
            Assert.AreEqual(.96, s, 1e-9);
            Assert.AreEqual(-0.5359697937965393, sx * System.Math.Cos(ry), 1e-6, "nbM's matrix: the wings beating"); Assert.AreEqual(-0.5392504930496216, s * System.Math.Cos(ry), 1e-6);
            Assert.AreEqual(0xf5c842, Nets.FLY_COL[0]);
            h.Sw = 1; Nets.Ease(h, .05, 20.05);
            Assert.AreEqual(0.037518588401799335, h.Np, 1e-12, "swung");
            h.Nb.St = 2;
            Assert.IsFalse(Nets.FlyLook(h.Nb, 20.1, h.Ph, out x, out y, out z, out ry, out sx, out s), "caught: in the net");
        }
    }
}
