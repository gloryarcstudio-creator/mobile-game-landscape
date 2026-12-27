// The notebook of sightings (step U642): the list and what it looks for, what counts as seen, the messages, the save.
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class NotebookTests
    {
        static readonly string[] FILES = { "critters", "netmesh", "creammesh", "firemesh", "craftmesh", "ovenmesh", "smithmesh", "penmesh" };
        // meshes the views give a name of their own, as two files have one of that name; and the windmill's sails (world.json); a model of this game's own (Core/Herds)
        static readonly string[] OWN = { "toy_kite", "wm_sails", "rs_rp_stook" };

        static SightSet List() => JsonUtility.FromJson<SightSet>(Resources.Load<TextAsset>("TerraMir/sights").text);

        static SightSet Small() => new SightSet
        {
            groups = new[] { "Звери", "Жители" },
            list = new[]
            {
                new Sight { k = "stork", n = "Аисты", h = "На гнезде", g = 0, m = new[] { "stork", "stork_flying" } },
                new Sight { k = "ship", n = "Корабль", h = "У причала", g = 0, f = 1, at = 1 },
                new Sight { k = "painter", n = "Художник", h = "У мольберта", g = 1, man = "Paint" },
                new Sight { k = "kupala", n = "Иван Купала", h = "У воды", g = 1, m = new[] { "wreath" } },
            }
        };

        [Test]
        public void EverySectionHasItsSign()      // step U845
        {
            var seen = new HashSet<string>(); int n = List().groups.Length; for (int g = 0; g < n; g++) { Assert.IsTrue(seen.Add(Notebook.Sign(g))); CollectionAssert.Contains(Glyphs.Names, Notebook.Sign(g)); } Assert.AreEqual(Notebook.Sign(n - 1), Notebook.Sign(n), "a section too many takes the last one");
        }

        // the camera at 10, 5, 10; the screen shows x and y as they are, ten to a half
        static Notebook Book(SightSet set, out SceneRig rig, List<string> said)
        {
            rig = new SceneRig();
            var b = new Notebook(set) { Folk = rig.folk, CamX = 10, CamY = 5, CamZ = 10, OnScreen = (x, y, z) => new[] { (x - 10) / 20, (y - 5) / 20, z > 200 ? 1.0 : 0 }, PlayT = () => 4000.4 };
            b.Toast += (m, s) => said.Add(m);
            return b;
        }

        [Test]
        public void TheList()
        {
            var set = List(); var keys = new HashSet<string>(); var names = new HashSet<string>(OWN);
            foreach (var f in FILES) foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/" + f).bytes)) names.Add(b.Type);
            Assert.AreEqual(8, set.groups.Length); Assert.AreEqual(525, set.list.Length);   // the page's 516 (the jerboas since step U946, the flamingos since step U945, the camels since step U944, the dog sled since step U943, the reindeer and the ptarmigans since step U942, the cabbage and the skiers since step U910) and the reaping of step U900
            var man = new Folk.Person { Rest = true }; var sizes = new int[8];
            foreach (var s in set.list)
            {
                Assert.IsTrue(keys.Add(s.k), s.k + " twice"); Assert.IsNotEmpty(s.n, s.k); Assert.IsNotEmpty(s.h, s.k); sizes[s.g]++;
                bool drawn = s.m != null && s.m.Length > 0, does = !string.IsNullOrEmpty(s.man);
                Assert.AreEqual(1, (drawn ? 1 : 0) + (s.kid > 0 ? 1 : 0) + (does ? 1 : 0) + s.at, s.k + ": one way to find it");
                if (drawn) foreach (var m in s.m) Assert.IsTrue(names.Contains(m) || Herds.Is(m) && m.StartsWith("own_"), s.k + ": no mesh " + m);
                if (does) Assert.IsFalse(Notebook.Does(man, s.man), s.k);
            }
            foreach (int n in sizes) Assert.Greater(n, 9);
        }

        [Test]
        public void WhatCountsAsSeen()
        {
            var said = new List<string>(); var b = Book(Small(), out var rig, said);
            Assert.IsNull(b.Of("hen")); var stork = b.Of("stork_flying");
            Assert.IsFalse(b.Look(stork, 10, 5, 34, 1)); Assert.IsFalse(b.Look(stork, 28, 5, 10, 1)); Assert.IsFalse(b.Look(stork, 10, 22, 10, 1));   // 24 away; off the screen's sides
            Assert.IsFalse(b.Look(stork, 10, 5, 12, 1e-5)); Assert.AreEqual(0, b.Count);                                                                // hidden: no size
            Assert.IsTrue(b.Look(stork, 20, 5, 25, 1)); Assert.AreEqual(1, b.Count); Assert.IsTrue(b.Seen("stork")); Assert.IsFalse(b.Wanted(stork));
            b.See("ship", 10, 5, 110); Assert.IsFalse(b.Seen("ship")); b.See("ship", 10, 5, 104); Assert.IsTrue(b.Seen("ship"));                         // 95 for what is seen from afar
            foreach (var f in rig.folk.People) { f.X = 12; f.Z = 12; f.Y = 3; }
            b.Scan(); Assert.AreEqual(2, b.Count);
            rig.folk.People[2].Paint = true; b.Scan(); Assert.AreEqual(2, b.Count);                                                                     // on its way to the easel
            rig.folk.People[2].Rest = true; b.Scan(); Assert.AreEqual(3, b.Count);
            Assert.AreEqual(1, b.SeenIn(1)); Assert.AreEqual(2, b.SizeOf(1)); Assert.AreEqual("Замечено 3 из 4", b.Summary());
            Assert.AreEqual("Замечено через 1 ч 6 мин игры. У мольберта", b.Line(2)); Assert.AreEqual("У воды", b.Line(3)); Assert.AreEqual("59 мин", Notebook.Stamp(3599));
            Assert.IsEmpty(said);
        }

        [Test]
        public void TheMessages()
        {
            var said = new List<string>(); var b = Book(Small(), out var rig, said); bool opens = false, quiet = true; int tones = 0;
            b.Opens = () => opens; b.Quiet = () => quiet; b.Tone = (f, dur, vol, wave, to, delay) => tones++;
            b.See("ship", 10, 5, 50);
            for (int k = 0; k < 100; k++) b.Update(.1);
            Assert.IsFalse(b.Open); Assert.IsEmpty(said);
            opens = true; b.Update(.1);
            Assert.IsTrue(b.Open); Assert.AreEqual(1, said.Count); StringAssert.EndsWith("и они запишутся. Уже замечено: 1", said[0]);
            b.Look(b.Of("stork"), 12, 5, 12, 1); b.Look(b.Of("wreath"), 12, 5, 12, 1);
            for (int k = 0; k < 88; k++) b.Update(.1);
            Assert.AreEqual(1, said.Count);                                                                                                             // nine seconds for the first message
            quiet = false; for (int k = 0; k < 5; k++) b.Update(.1);
            quiet = true; for (int k = 0; k < 8; k++) b.Update(.1);
            Assert.AreEqual(1, said.Count); Assert.AreEqual(0, tones);
            for (int k = 0; k < 4; k++) b.Update(.1);
            Assert.AreEqual(2, said.Count); Assert.AreEqual("Новые наблюдения: аисты, Иван Купала. В блокноте 3 из 4", said[1]); Assert.AreEqual(2, tones);
            b.Mark(2); for (int k = 0; k < 71; k++) b.Update(.1);
            Assert.AreEqual("Новое наблюдение: художник. В блокноте 4 из 4", said[2]);
            for (int k = 0; k < 300; k++) b.Update(.1);
            Assert.AreEqual(4, said.Count); StringAssert.StartsWith("Блокнот наблюдений заполнен", said[3]); Assert.IsTrue(rig.folk.ChronKeys.Contains(Notebook.ALL));
            Assert.IsFalse(rig.folk.ChronKeys.Contains(Notebook.TEN));
        }

        // step U675: many at once: four names and how many more; one more than four is simply named
        [Test]
        public void ManyAtOnce()
        {
            foreach (int n in new[] { 4, 5, 6, 9 })
            {
                var list = new Sight[12]; for (int k = 0; k < 12; k++) list[k] = new Sight { k = "s" + k, n = "Птица" + k, h = "Там", m = new[] { "m" + k } };
                var said = new List<string>(); var b = Book(new SightSet { groups = new[] { "Поле" }, list = list }, out _, said); b.Opens = () => true; b.Update(.1); said.Clear();
                for (int k = 0; k < n; k++) b.Mark(k);
                for (int k = 0; k < 100; k++) b.Update(.1);
                string names = "птица0, птица1, птица2, птица3" + (n == 5 ? ", птица4" : n > 5 ? " и ещё " + (n - 4) : "");
                CollectionAssert.AreEqual(new[] { "Новые наблюдения: " + names + ". В блокноте " + n + " из 12" }, said);
            }
        }

        // step U685: what goes on now: the nearest to where the player looks, once it has been seen for two seconds; not in the sky, not where the land is closed
        [Test]
        public void WhatGoesOnNow()
        {
            var list = new Sight[7]; for (int k = 0; k < 7; k++) list[k] = new Sight { k = k == 6 ? "rainbow" : "s" + k, n = "Птица" + k, h = "Там", m = new[] { "m" + k } };
            var b = Book(new SightSet { groups = new[] { "Поле" }, list = list }, out _, new List<string>()); b.AimX = b.AimZ = 10; b.Reach = (x, y, z) => x < 100;
            var at = new double[] { 90, 40, 70, 50, 120, 60, 45 }; var there = new HashSet<int> { 0, 1, 2, 3, 4, 6 };
            void Pass(double t) { for (; t > .05; t -= .1) { b.Update(.1); foreach (int k in there) b.Look(b.Of("m" + k), at[k], 5, 10, 1); } }
            Pass(1.5); b.Offer(true); Assert.IsEmpty(b.Offers);
            Pass(1); b.Offer(true); CollectionAssert.AreEqual(new[] { 1, 3, 2 }, b.Offers); Assert.AreEqual(0, b.Count);
            b.Place(3, out double px, out double py, out double pz); Assert.AreEqual(new[] { 50.0, 5, 10 }, new[] { px, py, pz });
            there.Remove(3); there.Add(5); Pass(1); b.Offer(false); CollectionAssert.AreEqual(new[] { 1, 3, 2 }, b.Offers);    // not over yet
            Pass(1); b.Offer(false); CollectionAssert.AreEqual(new[] { 1, 0, 2 }, b.Offers);                                  // its row goes to another, the rest stay where they are
            Pass(1); b.Offer(false); CollectionAssert.AreEqual(new[] { 1, 0, 2 }, b.Offers);                                  // though a nearer one has come
            b.CamX = 35; b.OnScreen = (x, y, z) => new double[3]; Pass(.1); Assert.IsTrue(b.Seen("s1")); b.Offer(false); CollectionAssert.AreEqual(new[] { 5, 0, 2 }, b.Offers);
            there.Clear(); Pass(3); b.Offer(false); CollectionAssert.AreEqual(new[] { -1, -1, -1 }, b.Offers); Assert.IsFalse(b.GoesOn(-1));
            b.Offer(true); Assert.IsEmpty(b.Offers);
        }

        // of many of a kind the nearest one is shown
        [Test]
        public void TheNearestOfAFlock()
        {
            var b = Book(Small(), out var rig, new List<string>()); b.AimX = 60; b.AimZ = 10; var stork = b.Of("stork");
            for (int k = 0; k < 30; k++) { b.Update(.1); foreach (double x in new[] { 90.0, 64, 40 }) b.Look(stork, x, 5, 10, 1); }
            b.Offer(true); b.Place(0, out double px, out _, out _); Assert.AreEqual(64, px); CollectionAssert.AreEqual(new[] { 0 }, b.Offers);
            var f = rig.folk.People[2]; f.X = 62; f.Z = 10; f.Y = 3; f.Paint = f.Rest = true;
            for (int k = 0; k < 30; k++) { b.Update(.1); b.Scan(); }
            b.Offer(true); CollectionAssert.AreEqual(new[] { 2 }, b.Offers);
        }

        [Test]
        public void TheSave()
        {
            var said = new List<string>(); var b = Book(Small(), out _, said); b.Mark(3); b.Mark(0);
            var s = new SaveData(); b.Save(s);
            CollectionAssert.AreEqual(new[] { "stork", "kupala" }, s.ob); CollectionAssert.AreEqual(new[] { 4000, 4000 }, s.obT);
            var c = Book(Small(), out _, said); s.ob = new[] { "stork", "gone", "kupala", "stork" }; s.obT = new[] { 60, 1, 7300 }; c.Load(s);
            Assert.AreEqual(2, c.Count); Assert.AreEqual(60, c.When[0]); Assert.AreEqual(7300, c.When[3]); Assert.AreEqual(-1, c.When[1]);
            c.Load(new SaveData()); Assert.AreEqual(0, c.Count);                                                                                        // a save from before the notebook
        }
    }
}
