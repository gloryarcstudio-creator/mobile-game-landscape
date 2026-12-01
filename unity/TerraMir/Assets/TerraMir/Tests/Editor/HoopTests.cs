// Checks the hoop of step U109 against the running prototype: kidHoop's place (a cell of its own with level, dry, free
// neighbours) and its refusals (two already, late in the evening, in the rain), hpCell over a stretch of the map, hpPose
// (round the cell, the hoop ahead turning as it rolls, each lap counted, the third told) and updateHoop129's hoop and stick.
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class HoopTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Kids kids; Building house;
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
            house = new Building { T = "house", I = 15, J = 13, Done = true, Prog = 1, Lvl = 2, Style = "cottage" };
            sites.List.Add(house); sites.IndexBuildings();
            folk = new Folk(land, lands, sites.Hall.I, sites.Hall.J, 7, works.Stock) { Sites = sites };
            sites.Folk = folk;
            eve = 0; rainK = 0; toasts = 0;
            kids = new Kids(folk, land, lands, sites) { Eve = () => eve, RainNow = () => false, Rain = over => rainK > over, RollHoops = true };
            kids.Toast += (msg, secs) => { if (msg == Kids.HOOP_TOAST) toasts++; };
        }

        string Cell(int c) => c % land.W + "," + c / land.W;

        Kids.Kid At(int k, double x, double z)
        {
            var h = kids.List[k]; h.B = house; h.Ok = true; h.X = x; h.Z = z; h.St = "home"; h.Grow = 1;
            return h;
        }

        [Test]
        public void ACellOfItsOwn()
        {
            var h0 = At(0, 16.3, 15.6); h0.Lc = 5; h0.Hx = 3;
            Assert.IsTrue(kids.Hoop(h0));
            Assert.AreEqual("17,15", Cell(h0.Play)); Assert.AreEqual(1, h0.Path.Count); Assert.AreEqual(Kids.PK_HOOP, h0.Pk);
            Assert.AreEqual(0.0, h0.Lc); Assert.IsTrue(double.IsNaN(h0.Hx), "its hoop not set out yet");
            var h1 = At(1, 13.4, 15.2);
            Assert.IsTrue(kids.Hoop(h1));
            Assert.AreEqual("14,15", Cell(h1.Play)); Assert.AreEqual(1, h1.Path.Count);
            var h2 = At(2, 17.5, 16.5);
            Assert.IsFalse(kids.Hoop(h2), "two already");
            h1.St = "home"; h1.Pk = 0;
            eve = .66; Assert.IsFalse(kids.Hoop(h2), "late in the evening"); eve = .64;
            rainK = .31; Assert.IsFalse(kids.Hoop(h2), "in the rain"); rainK = 0; eve = 0;
            Assert.IsTrue(kids.Hoop(h2));
            Assert.AreEqual("18,16", Cell(h2.Play), "not next to the first one's cell"); Assert.AreEqual(1, h2.Path.Count);
            // hpCell over 10..23 x 10..21 with no other child about
            for (int k = 0; k < 3; k++) { var o = kids.List[k]; o.St = "home"; o.Pk = 0; o.Play = -1; }
            var want = new HashSet<string> { "16,10", "17,10", "18,10", "19,10", "20,10", "15,11", "16,11", "17,11", "18,11", "19,11", "20,11", "11,12", "14,12", "17,12", "18,12", "19,12", "20,12", "18,13", "19,13", "20,13", "10,14", "18,14", "19,14", "10,15", "11,15", "14,15", "17,15", "18,15", "19,15", "10,16", "11,16", "12,16", "13,16", "16,16", "17,16", "18,16", "10,17", "11,17", "12,17", "10,18", "11,18", "12,18", "10,19" };
            var got = new List<string>();
            for (int j = 10; j < 22; j++) for (int i = 10; i < 24; i++) if (kids.HpCell(land.Idx(i, j), kids.List[3])) got.Add(i + "," + j);
            Assert.AreEqual(want.Count, got.Count, string.Join(" ", got));
            foreach (var g in got) Assert.IsTrue(want.Contains(g), g);
        }

        // hpPose in the prototype at 17,15 (ph 1.3, t0 10), frames of .05, every tenth: t, x, z, rot, the hoop's x, z, heading
        // and turn, hop, laps, laps told
        static readonly double[][] TRACE =
        {
            new[] { 10.5, 17.184462229841074, 15.77719292127169, -2.4207963267949086, 17.104154703188687, 15.640379845392287, -2.8007963267949085, 4.200000000000059, 0.039914232140352265, 0.0, 0.0 },
            new[] { 11.0, 17.083500779609963, 15.44588531239587, 3.0123889803846655, 17.133284148606847, 15.29525751701956, 2.6323889803846656, 8.400000000000118, 0.039055977422268094, 0.0, 0.0 },
            new[] { 11.5, 17.265772838695618, 15.151377515201197, 2.1623889803846534, 17.411792734314638, 15.089366978580252, 1.7823889803846538, 12.600000000000179, 0.03508654593354839, 0.0, 0.0 },
            new[] { 12.0, 17.60732726285129, 15.093944759116631, 1.3123889803846416, 17.75028523399928, 15.162720736418725, 0.9323889803846417, 16.800000000000235, 0.028322140310906362, 0.0, 0.0 },
            new[] { 12.5, 17.875895530456017, 15.31264325423623, 0.46238898038462944, 17.91857533789216, 15.465435762579474, 0.08238898038462956, 21.000000000000295, 0.01930160922820266, 0.0, 0.0 },
            new[] { 13.0, 17.888842166577636, 15.65875065193948, -0.38761101961538263, 17.80222010258459, 15.791655635285448, -0.7676110196153825, 25.200000000000358, 0.00874352302000795, 0.0, 0.0 },
            new[] { 13.5, 17.637363022245257, 15.896902255120388, -1.2376110196153947, 17.480345010214755, 15.919539844802067, -1.6176110196153946, 29.400000000000418, 0.0025110672192920273, 0.0, 0.0 },
            new[] { 14.0, 17.29247239252175, 15.865146945946906, -2.087611019615407, 17.1718359734338, 15.762122817907674, -2.467611019615407, 33.60000000000047, 0.013565627283499998, 1.0, 1.0 },
            new[] { 14.5, 17.088707531271787, 15.585079405072271, -2.937611019615419, 17.086489536546367, 15.426453439139815, 2.965574287564167, 37.80000000000053, 0.023539557255489056, 1.0, 1.0 },
            new[] { 15.0, 17.164635412698164, 15.247155000872333, 2.4955742875641556, 17.282344153513232, 15.140798200881274, 2.1155742875641548, 42.00000000000059, 0.031638339591752385, 1.0, 1.0 },
            new[] { 15.5, 17.46862251803645, 15.081173719036606, 1.6455742875641435, 17.626212082884447, 15.099412294080349, 1.2655742875641427, 46.20000000000065, 0.03721682993442147, 1.0, 1.0 },
            new[] { 16.0, 17.793947368789333, 15.200008426148619, 0.7955742875641314, 17.884251541508313, 15.330439530407334, 0.4155742875641306, 50.400000000000716, 0.03983064894095217, 1.0, 1.0 },
            new[] { 16.5, 17.919378100319935, 15.522847515664555, -0.054425712435880694, 17.880986999467165, 15.67677360164065, -0.43442571243588146, 54.60000000000077, 0.0392715812877887, 1.0, 1.0 },
            new[] { 17.0, 17.7596175871395, 15.83014952437928, -0.9044257124358928, 17.61863845539092, 15.90289566503309, -1.2844257124358935, 58.800000000000836, 0.035584161983668164, 1.0, 1.0 },
            new[] { 17.5, 17.42330836345485, 15.912938727759975, -1.7544257124359048, 17.2756117625565, 15.855035095303267, -2.1344257124359056, 63.00000000000089, 0.02906212873635643, 2.0, 2.0 },
            new[] { 18.0, 17.13915203776023, 15.714915676830254, -2.604425712435917, 17.085176634913992, 15.565738693162551, -2.9844257124359177, 67.20000000000094, 0.020225022975247607, 2.0, 2.0 },
            new[] { 18.5, 17.10038448993478, 15.370742721228883, 2.8287595947436577, 17.17683537849139, 15.231737763736309, 2.448759594743657, 71.40000000000101, 0.009776803478951998, 2.0, 2.0 },
            new[] { 19.0, 17.333368959285227, 15.11446907222596, 1.9787595947436454, 17.48825695800205, 15.08016419761455, 1.5987595947436446, 75.60000000000106, 0.001450230577427867, 2.0, 2.0 },
            new[] { 19.5, 17.679668153159174, 15.120369449674593, 1.1287595947436333, 17.807664201908477, 15.214093129036709, 0.7487595947436343, 79.80000000000113, 0.012561740097428149, 2.0, 2.0 },
            new[] { 20.0, 17.90378694658944, 15.384431398018426, 0.2787595947436212, 17.917849417701444, 15.542448370128486, -0.10124040525637777, 84.00000000000118, 0.0226725886029227, 2.0, 2.0 },
            new[] { 20.5, 17.853317005395603, 15.727083891322755, -0.5712404052563909, 17.743882944493127, 15.841937288673467, -0.9512404052563899, 88.20000000000124, 0.030977351698521147, 2.0, 2.0 },
            new[] { 21.0, 17.562579590841853, 15.915311683931558, -1.421240405256403, 17.404067848167088, 15.9088973248197, -1.801240405256402, 92.4000000000013, 0.036814476717155285, 2.0, 2.0 },
            new[] { 21.5, 17.229285945068398, 15.821113532045116, -2.271240405256415, 17.12948984879047, 15.697793396883444, -2.651240405256414, 96.60000000000136, 0.039718981626269176, 3.0, 3.0 },
            new[] { 22.0, 17.080086981940077, 15.508547354199184, -3.121240405256427, 17.106871241477748, 15.35218329180112, 2.7819449019231604, 100.80000000000143, 0.039459495229957335, 3.0, 3.0 },
            new[] { 22.5, 17.216443025617117, 15.190168687381625, 2.3119449019231473, 17.35159344163479, 15.107093530933641, 1.9319449019231483, 105.00000000000148, 0.0360566880657871, 3.0, 3.0 },
            new[] { 23.0, 17.545627370078243, 15.082485757009724, 1.4619449019231352, 17.697237104002586, 15.129193413212935, 1.0819449019231362, 109.20000000000154, 0.029781625801622705, 3.0, 3.0 },
            new[] { 23.5, 17.84378356486828, 15.258726585537364, 0.6119449019231231, 17.908752887134945, 15.403454273741167, 0.23194490192312414, 113.4000000000016, 0.021134176299929863, 3.0, 3.0 },
            new[] { 24.0, 17.90815534721239, 15.599041468799356, -0.23805509807688893, 17.84230292867919, 15.743369482510955, -0.618055098076888, 117.60000000000167, 0.010803190430426214, 3.0, 3.0 },
            new[] { 24.5, 17.694967735257734, 15.872004814765171, -1.088055098076901, 17.543075440295716, 15.91778523961879, -1.4680550980769, 121.80000000000172, 0.0003883713952875195, 3.0, 3.0 },
            new[] { 25.0, 17.349195491310546, 15.891992347066793, -1.9380550980769131, 17.214555200514305, 15.808092950984879, -2.318055098076912, 126.00000000000178, 0.011548995778308455, 4.0, 4.0 },
        };

        [Test]
        public void RollingTheHoop()
        {
            var h = kids.List[4]; h.B = house; h.Ok = true; h.Play = land.Idx(17, 15); h.Pk = Kids.PK_HOOP; h.Slot = 0; h.Ph = 1.3; h.T0 = 10; h.St = "play"; h.Lc = 0; h.Grow = 1;
            Assert.IsFalse(kids.HoopAt(h, out _, out _, out _, out _, out _, out _, out _, out _), "no hoop before the first pose");
            double t = 10; int e = 0;
            for (int q = 0; q < 300; q++)
            {
                t += .05;
                kids.Pose(h, t, out double lift, out double hop);
                if (q == 80) Assert.IsFalse(folk.ChronKeys.Contains(Kids.HOOP_CHRON));
                if (q % 10 != 9) continue;
                var p = TRACE[e++]; string at = " at " + p[0];
                Assert.AreEqual(p[1], h.X, 1e-9, "x" + at); Assert.AreEqual(p[2], h.Z, 1e-9, "z" + at); Assert.AreEqual(p[3], h.Rot, 1e-9, "rot" + at);
                Assert.AreEqual(p[4], h.Hx, 1e-9, "hx" + at); Assert.AreEqual(p[5], h.Hz, 1e-9, "hz" + at); Assert.AreEqual(p[6], h.Hr, 1e-9, "hr" + at);
                Assert.AreEqual(p[7], h.Hs, 1e-9, "hs" + at); Assert.IsTrue(double.IsNaN(lift)); Assert.AreEqual(p[8], hop, 1e-9, "hop" + at);
                Assert.AreEqual(p[9], h.Lc, "lc" + at); Assert.AreEqual((int)p[10], kids.HpN, "laps" + at);
            }
            Assert.AreEqual(30, e); Assert.AreEqual(4, kids.HpN);
            Assert.IsTrue(folk.ChronKeys.Contains(Kids.HOOP_CHRON)); Assert.AreEqual(1, toasts, "told once");
        }

        [Test]
        public void TheHoopAndTheStick()
        {
            // updateHoop129's matrices in the prototype for a child grown .9 drawn at y 1.3, posed at 13.37
            var h = kids.List[4]; h.B = house; h.Ok = true; h.Play = land.Idx(17, 15); h.Pk = Kids.PK_HOOP; h.Ph = 1.3; h.T0 = 10; h.St = "play"; h.Lc = 0;
            h.Grow = .9; h.Y = 1.3;
            kids.Pose(h, 13.37, out _, out _);
            Assert.AreEqual(17.721025301400648, h.X, 1e-9); Assert.AreEqual(15.857138371140309, h.Z, 1e-9); Assert.AreEqual(-1.0166110196153084, h.Rot, 1e-9);
            Assert.AreEqual(17.57278844870967, h.Hx, 1e-9); Assert.AreEqual(15.913644583833078, h.Hz, 1e-9); Assert.AreEqual(-1.3966110196153083, h.Hr, 1e-9); Assert.AreEqual(28.307999999999986, h.Hs, 1e-9);
            Assert.IsTrue(kids.HoopAt(h, out double x, out double y, out double z, out double px, out double py, out double pz, out double tx, out double tz));
            Assert.AreEqual(17.39826774597168, x, 1e-5); Assert.AreEqual(1.2765001058578491, y, 1e-5); Assert.AreEqual(15.860651016235352, z, 1e-5);
            Assert.AreEqual(17.56781768798828, px, 1e-5); Assert.AreEqual(1.3899999856948853, py, 1e-5); Assert.AreEqual(15.838583946228027, pz, 1e-5);
            // the stick's own z (matrix elements 8..10) is the way from the hand to the hoop's back, as long as the stick
            Assert.AreEqual(-0.10750331729650497, tx - px, 1e-5); Assert.AreEqual(-0.1134999543428421, y - py, 1e-5); Assert.AreEqual(0.011149602010846138, tz - pz, 1e-5);
            // a child not lifted (y 0) holds it from the ground under it
            h.Y = 0;
            Assert.IsTrue(kids.HoopAt(h, out x, out y, out z, out px, out py, out pz, out tx, out tz));
            Assert.AreEqual(1.290000081062317, py, 1e-5); Assert.AreEqual(-0.013500000350177288, y - py, 1e-5);
            h.Grow = .5; Assert.IsFalse(kids.HoopAt(h, out x, out y, out z, out px, out py, out pz, out tx, out tz), "too small yet");
        }
    }
}
