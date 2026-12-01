// Checks the children at the puppet show of step U115 against the running prototype: kidPuppet's refusals (no one
// playing in the booth, late in the evening, four already), the places it sends them to (two to a cell a booth's places
// fall in) and kidPose's places before the booth, facing it, and their bobbing with and without the laughter.
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class PuppetKidTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Kids kids; Puppets pp; Building house;
        double eve;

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
            folk.Spawn(1);
            eve = 0;
            pp = new Puppets(folk, lands);
            kids = new Kids(folk, land, lands, sites) { Eve = () => eve, RainNow = () => false, Rain = over => false, Puppets = pp };
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        string Cell(int c) => c % land.W + "," + c / land.W;

        Kids.Kid At(int k, double x, double z)
        {
            var h = kids.List[k]; h.B = house; h.Ok = true; h.X = x; h.Z = z; h.St = "home"; h.Grow = 1;
            return h;
        }

        // the prototype with a booth at 14,16 (turned a quarter): t, laughing, the child, its cell, slot, x, z, rot and hop
        static readonly double[][] POSES =
        {
            new[] { 5.3, 0.0, 0.0, 1065.0, 0.0, 15.556568542494922, 15.754558441227157, -0.9563681100402406, 0.0 },
            new[] { 5.3, 0.0, 1.0, 1065.0, 1.0, 15.401005050633882, 15.598994949366118, -0.7853981633974483, 0.011043095166730755 },
            new[] { 5.3, 0.0, 2.0, 1135.0, 2.0, 15.36, 16.28, -1.3203532371835458, 0.0 },
            new[] { 5.3, 0.0, 3.0, 1135.0, 3.0, 15.36, 16.72, -1.8212394164062473, 0.0 },
            new[] { 5.3, 1.0, 0.0, 1065.0, 0.0, 15.556568542494922, 15.754558441227157, -0.9563681100402406, 0.04863625929081739 },
            new[] { 5.3, 1.0, 1.0, 1065.0, 1.0, 15.401005050633882, 15.598994949366118, -0.7853981633974483, 0.005136579848725748 },
            new[] { 5.3, 1.0, 2.0, 1135.0, 2.0, 15.36, 16.28, -1.3203532371835458, 0.055481019260007584 },
            new[] { 5.3, 1.0, 3.0, 1135.0, 3.0, 15.36, 16.72, -1.8212394164062473, 0.0687947656894885 },
            new[] { 7.9, 0.0, 0.0, 1065.0, 0.0, 15.556568542494922, 15.754558441227157, -0.9563681100402406, 0.0 },
            new[] { 7.9, 0.0, 1.0, 1065.0, 1.0, 15.401005050633882, 15.598994949366118, -0.7853981633974483, 0.0 },
            new[] { 7.9, 0.0, 2.0, 1135.0, 2.0, 15.36, 16.28, -1.3203532371835458, 0.0 },
            new[] { 7.9, 0.0, 3.0, 1135.0, 3.0, 15.36, 16.72, -1.8212394164062473, 0.0 },
            new[] { 7.9, 1.0, 0.0, 1065.0, 0.0, 15.556568542494922, 15.754558441227157, -0.9563681100402406, 0.03672052144630036 },
            new[] { 7.9, 1.0, 1.0, 1065.0, 1.0, 15.401005050633882, 15.598994949366118, -0.7853981633974483, 0.019974544941633327 },
            new[] { 7.9, 1.0, 2.0, 1135.0, 2.0, 15.36, 16.28, -1.3203532371835458, 0.06333764210747325 },
            new[] { 7.9, 1.0, 3.0, 1135.0, 3.0, 15.36, 16.72, -1.8212394164062473, 0.06442615941959227 },
            new[] { 11.2, 0.0, 0.0, 1065.0, 0.0, 15.556568542494922, 15.754558441227157, -0.9563681100402406, 0.0 },
            new[] { 11.2, 0.0, 1.0, 1065.0, 1.0, 15.401005050633882, 15.598994949366118, -0.7853981633974483, 0.009388089172415296 },
            new[] { 11.2, 0.0, 2.0, 1135.0, 2.0, 15.36, 16.28, -1.3203532371835458, 0.0 },
            new[] { 11.2, 0.0, 3.0, 1135.0, 3.0, 15.36, 16.72, -1.8212394164062473, 0.0 },
            new[] { 11.2, 1.0, 0.0, 1065.0, 0.0, 15.556568542494922, 15.754558441227157, -0.9563681100402406, 0.04447571259860742 },
            new[] { 11.2, 1.0, 1.0, 1065.0, 1.0, 15.401005050633882, 15.598994949366118, -0.7853981633974483, 0.06994197510313466 },
            new[] { 11.2, 1.0, 2.0, 1135.0, 2.0, 15.36, 16.28, -1.3203532371835458, 0.04872560918573049 },
            new[] { 11.2, 1.0, 3.0, 1135.0, 3.0, 15.36, 16.72, -1.8212394164062473, 0.005012565057725577 },
            new[] { 14.65, 0.0, 0.0, 1065.0, 0.0, 15.556568542494922, 15.754558441227157, -0.9563681100402406, 0.0 },
            new[] { 14.65, 0.0, 1.0, 1065.0, 1.0, 15.401005050633882, 15.598994949366118, -0.7853981633974483, 0.0 },
            new[] { 14.65, 0.0, 2.0, 1135.0, 2.0, 15.36, 16.28, -1.3203532371835458, 0.024609482428127112 },
            new[] { 14.65, 0.0, 3.0, 1135.0, 3.0, 15.36, 16.72, -1.8212394164062473, 0.0 },
            new[] { 14.65, 1.0, 0.0, 1065.0, 0.0, 15.556568542494922, 15.754558441227157, -0.9563681100402406, 0.009018068341355268 },
            new[] { 14.65, 1.0, 1.0, 1065.0, 1.0, 15.401005050633882, 15.598994949366118, -0.7853981633974483, 0.05777289730973591 },
            new[] { 14.65, 1.0, 2.0, 1135.0, 2.0, 15.36, 16.28, -1.3203532371835458, 0.06796732397332264 },
            new[] { 14.65, 1.0, 3.0, 1135.0, 3.0, 15.36, 16.72, -1.8212394164062473, 0.03279709907822856 }
        };

        [Test]
        public void BeforeTheBooth()
        {
            int c = Put(14, 16, Folk.T_PUPPETS);
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_PUPPETS));
            Assert.AreEqual(System.Math.PI / 2, folk.DecRot(c), 1e-12);
            var h0 = At(0, 16.3, 15.6);
            Assert.IsFalse(kids.Puppet(h0), "no one plays in the booth");
            var f = folk.People[0]; f.Rest = true; f.Pup = 1; f.RestC = c;
            Assert.AreSame(f, pp.Master(c));
            eve = .66; Assert.IsFalse(kids.Puppet(h0), "late in the evening"); eve = .65;
            double[][] from = { new[] { 16.3, 15.6 }, new[] { 13.4, 15.2 }, new[] { 17.5, 16.5 }, new[] { 20.5, 14.5 } };
            string[] cell = { "15,15", "15,15", "15,16", "15,16" };
            int[] steps = { 1, 2, 2, 7 };
            for (int k = 0; k < 4; k++)
            {
                var h = At(k, from[k][0], from[k][1]);
                Assert.IsTrue(kids.Puppet(h), "child " + k);
                Assert.AreEqual(cell[k], Cell(h.Play), "two to a cell: child " + k); Assert.AreEqual(steps[k], h.Path.Count, "child " + k);
                Assert.AreEqual(Kids.PK_PUPPET, h.Pk); Assert.AreEqual(c, h.Booth);
            }
            var h4 = At(4, 14.5, 16.5);
            Assert.IsFalse(kids.Puppet(h4), "four already"); Assert.AreEqual(-1, h4.Play);
            // their places and bobbing, with the watchers laughing and not
            for (int k = 0; k < 4; k++) { kids.List[k].St = "play"; kids.List[k].Slot = k; }
            var S = pp.Get(c);
            foreach (var p in POSES)
            {
                var h = kids.List[(int)p[2]]; string at = " child " + p[2] + " at " + p[0] + (p[1] > 0 ? " laughing" : "");
                S.Laugh = p[1];
                Assert.AreEqual((int)p[3], h.Play, at); Assert.AreEqual((int)p[4], h.Slot, at);
                kids.Pose(h, p[0], out double lift, out double hop);
                Assert.IsTrue(double.IsNaN(lift), at);
                Assert.AreEqual(p[5], h.X, 1e-9, "x" + at); Assert.AreEqual(p[6], h.Z, 1e-9, "z" + at);
                Assert.AreEqual(p[7], h.Rot, 1e-9, "rot" + at); Assert.AreEqual(p[8], hop, 1e-9, "hop" + at);
            }
        }
    }
}
