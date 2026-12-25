// Step U829: the messages that can be touched. Each one in Resources/TerraMir/tidings.json is said by the game in these very words and has an entry that can be found in the
// valley; and of what is drawn the one is shown that the message is about.
using System.Collections.Generic;
using System.IO;
using System.Text;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class TidingsTests
    {
        static T Read<T>(string name) => JsonUtility.FromJson<T>(Resources.Load<TextAsset>("TerraMir/" + name).text);

        [Test]
        public void TheGameSaysThemInTheseWords()
        {
            var code = new StringBuilder(); foreach (string file in Directory.GetFiles(Path.Combine(Application.dataPath, "TerraMir/Core"), "*.cs")) code.Append(File.ReadAllText(file)); string all = code.ToString();
            var set = Read<TidingSet>("tidings"); int n = 0; string lack = ""; foreach (var one in set.list) foreach (var t in one.t) { n++; if (all.IndexOf(t.EndsWith("…") ? "\"" + t.Substring(0, t.Length - 1) : "\"" + t + "\"", System.StringComparison.Ordinal) < 0) lack += one.k + ": " + t + "\n"; }
            Assert.AreEqual("", lack); Assert.Greater(n, 440);
        }

        [Test]
        public void EachHasAnEntryThatIsSomewhere()
        {
            var sights = Read<SightSet>("sights"); var book = new Notebook(sights); var set = Read<TidingSet>("tidings"); var news = new Tidings(set, book); var keys = new HashSet<string>();
            foreach (var one in set.list)
            {
                Assert.IsTrue(keys.Add(one.k), one.k + " twice"); int k = book.Index(one.k); var s = sights.list[k]; Assert.IsFalse(Notebook.OfSky(one.k), one.k); Assert.IsTrue(s.m != null && s.m.Length > 0 || s.kid > 0 || !string.IsNullOrEmpty(s.man) || s.at != 0, one.k);
                foreach (var t in one.t) Assert.AreEqual(k, news.Of(t.EndsWith("…") ? t.Substring(0, t.Length - 1) + "3" : t), t);
            }
            Assert.AreEqual(book.Index("fox"), news.Of(Fox.CAUGHT)); Assert.AreEqual(-1, news.Of("Не хватает дерева")); Assert.AreEqual(-1, news.Of(null));
        }

        static SightTouch Touch(out Notebook book)
        {
            book = new Notebook(new SightSet { groups = new[] { "Звери" }, list = new[] { new Sight { k = "fox", m = new[] { "fox" } }, new Sight { k = "hen", m = new[] { "hen" } }, new Sight { k = "tag", kid = 2 }, new Sight { k = "loom", man = "Weave" } } }); return new SightTouch(book);
        }
        static void Frame(SightTouch t, Notebook b, params (string mesh, double x, double z)[] drawn)
        {
            t.Begin(); foreach (var d in drawn) { var l = b.Of(d.mesh); if (t.Cares(l)) t.Thing(l, d.x, 1, d.z, .3); } t.People(); t.End(.05);
        }

        [Test]
        public void TheNearestToTheCameraIsShown()
        {
            var t = Touch(out var b); b.AimX = b.AimZ = 20; Assert.IsFalse(t.Begin()); t.Hear(0); Assert.AreEqual(-1, t.Told, "nothing has been looked at"); Frame(t, b, ("hen", 20, 20)); Assert.AreEqual(-1, t.Told, "only a hen");
            Frame(t, b, ("fox", 40, 20), ("hen", 20, 20), ("fox", 26, 20), ("fox", 10, 20)); Assert.AreEqual(0, t.Told); Assert.AreEqual(26, t.ToldX, 1e-9); Frame(t, b, ("fox", 20, 20), ("fox", 26.4, 20)); Assert.AreEqual(26.4, t.ToldX, 1e-9, "it stays with that one");
            for (int k = 0; k < 60; k++) Frame(t, b); Assert.AreEqual(-1, t.Told, "it has gone"); t.Hear(0); b.Reach = (x, y, z) => x > 30; Frame(t, b, ("fox", 20, 20), ("fox", 40, 20)); Assert.AreEqual(40, t.ToldX, 1e-9, "not what stands under the clouds");
            Assert.AreEqual(-1, t.K); t.ShowTold(); Assert.AreEqual(0, t.K); Assert.AreEqual(-1, t.Told); Assert.AreEqual(40, t.X, 1e-9); Frame(t, b, ("fox", 40.5, 20)); Assert.AreEqual(40.5, t.X, 1e-9, "its card goes on with it");
            t.Close(); t.Hear(-1); Assert.IsFalse(t.Begin(), "nothing is watched any more"); t.ShowTold(); Assert.AreEqual(-1, t.K);
        }

        [Test]
        public void ChildrenAreFoundByTheirGame()
        {
            var rig = new SceneRig(); var t = Touch(out var b); b.Folk = rig.folk; b.Kids = new Kids(rig.folk, rig.land, rig.lands, rig.sites); b.Kids.List.Add(new Kids.Kid { X = 5, Y = 1, Z = 6, Pk = 1, St = "play", Play = 0, Grow = 1 }); var kid = new Kids.Kid { X = 9, Y = 1, Z = 6, Pk = 2, St = "play", Play = 0, Grow = 1 }; b.Kids.List.Add(kid);
            t.Hear(2); Frame(t, b); Assert.AreEqual(2, t.Told); Assert.AreEqual(9, t.ToldX, 1e-9); t.ShowTold(); kid.X = 9.5; Frame(t, b); Assert.AreEqual(9.5, t.X, 1e-9); t.Hear(3); Frame(t, b); Assert.AreEqual(-1, t.Told, "nobody weaves");
        }
    }
}
