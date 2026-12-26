// What of the notebook is under the finger (step U721): the nearest thing, what a building beside it changes, a swallow that flies on while the finger is down.
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class SightTouchTests
    {
        // the screen shows the land from above, ten dp a metre
        static SightTouch Touch(out Notebook book, List<string> said)
        {
            book = new Notebook(new SightSet
            {
                groups = new[] { "Звери" },
                list = new[]
                {
                    new Sight { k = "drk356", n = "Олени на водопое", h = "Пьют", m = new[] { "deer" } }, new Sight { k = "deer", n = "Олени", h = "Пасутся", m = new[] { "deer" } },
                    new Sight { k = "prb377", n = "Прибой", h = "У берега", m = new[] { "foam" } }, new Sight { k = "swallow", n = "Ласточки", h = "Летают", m = new[] { "swallow" } },
                    new Sight { k = "boats", n = "Лодки", h = "На воде", at = 1 }, new Sight { k = "moon90", n = "Лунная дорожка", h = "Ночью", at = 1 },
                }
            });
            var b = book; var t = new SightTouch(book) { OnGlass = (x, y, z) => new[] { x * 10, z * 10, y > 90 ? 0 : 10.0 } }; t.Answer = f => said.Add(f ? b.List[t.K].k : "нет"); return t;
        }
        static void Frame(SightTouch t, Notebook b, params (string mesh, double x, double z, double size)[] drawn)
        {
            t.Begin(); foreach (var d in drawn) { var l = b.Of(d.mesh); if (t.Cares(l)) t.Thing(l, d.x, 1, d.z, d.size); } t.End(.05);
        }

        [Test]
        public void TheNearestIsTouched()
        {
            var said = new List<string>(); var t = Touch(out var b, said); t.Begin(); Assert.IsFalse(t.Looking, "nothing is watched before a touch"); Assert.IsFalse(t.Cares(b.Of("deer")));
            t.Press(100, 100); Frame(t, b, ("deer", 11.5, 10, 0), ("swallow", 10.5, 10, 0), ("foam", 10, 10, 0)); Assert.IsEmpty(said, "the finger still lies"); t.Tap(false); Assert.AreEqual("swallow", string.Join(",", said)); Assert.AreEqual(10.5, t.X, 1e-9);
            said.Clear(); t.Press(200, 200); t.Tap(false); Assert.IsEmpty(said, "a quick tap waits for its frame"); Frame(t, b, ("deer", 21.9, 20, 0), ("swallow", 10.6, 10, 0)); Assert.AreEqual("deer", said[0], "the plainest of its entries");
            said.Clear(); t.Press(300, 300); t.Tap(false); Frame(t, b, ("deer", 32.1, 30, 0), ("foam", 30, 30, 0)); Assert.AreEqual("нет", said[0], "too far, and the surf is nothing to touch");
            said.Clear(); t.Press(300, 300); t.Tap(false); Frame(t, b, ("deer", 32.1, 30, 1)); Assert.AreEqual("deer", said[0], "a large one has a longer reach");
            said.Clear(); t.Press(50, 50); t.Tap(false); t.Begin(); Assert.IsTrue(t.Wants(4)); Assert.IsFalse(t.Wants(5), "the sky"); Assert.IsFalse(t.Wants(-1)); t.Thing(5, 5, 1, 5); t.Thing(4, 5.5, 1, 5); t.End(.05); Assert.AreEqual("boats", said[0]);
            said.Clear(); t.Clear = (x, y, z) => x > 6; t.Press(50, 50); t.Tap(false); Frame(t, b, ("deer", 5, 5, 0), ("swallow", 6.5, 5, 0)); Assert.AreEqual("swallow", said[0], "the deer stands behind a tree");
        }

        [Test]
        public void ABuildingBesideItComesFirst()
        {
            var said = new List<string>(); var t = Touch(out var b, said);
            t.Press(100, 100); t.Tap(true); Frame(t, b, ("deer", 11.5, 10, 0)); t.Press(100, 100); t.Tap(true); Frame(t, b, ("deer", 11, 10, 0)); Assert.AreEqual("нет,deer", string.Join(",", said));
        }

        [Test]
        public void ItIsFollowed()
        {
            var said = new List<string>(); var t = Touch(out var b, said); double x = 10;
            t.Press(100, 100); Frame(t, b, ("swallow", x, 10, 0)); for (int k = 0; k < 6; k++) Frame(t, b, ("swallow", x += .5, 10, 0), ("swallow", x + 3, 10, 0)); t.Tap(false); Assert.AreEqual("swallow", said[0], "it was there when the finger was put down"); Assert.AreEqual(13, t.X, 1e-9);
            Frame(t, b, ("swallow", 13.4, 10, 0), ("deer", 13, 10, 0)); Assert.AreEqual(13.4, t.X, 1e-9); Assert.AreEqual(0, t.Gone, 1e-9);
            for (int k = 0; k < 60; k++) Frame(t, b, ("swallow", 20, 10, 0)); Assert.IsTrue(t.Lost); Assert.AreEqual(3, t.K, "its card stays"); Frame(t, b, ("swallow", 13.6, 10, 0)); Assert.IsFalse(t.Lost, "it is back");
            t.Close(); Assert.IsFalse(t.Begin()); t.End(.05);
            t.Press(100, 100); Frame(t, b, ("deer", 10, 10, 0)); for (int k = 0; k < 60; k++) Frame(t, b, ("deer", 10, 10, 0)); Assert.IsFalse(t.Begin(), "a finger that lies long is no tap");
        }

        [Test]
        public void EveryEntryHasAShortText()
        {
            var set = JsonUtility.FromJson<SightSet>(Resources.Load<TextAsset>("TerraMir/sights").text);
            foreach (var s in set.list)
            {
                string t = SightTouch.Brief(s.h); Assert.That(t.Length, Is.InRange(12, SightTouch.LONG + 1), s.k + ": " + t); Assert.IsTrue(t.EndsWith("."), "it breaks off: " + t); Assert.IsFalse(t.EndsWith("..") || t.EndsWith(",.") || t.EndsWith(" ."), t);
            }
            Assert.AreEqual("На берегу озера на Дальней земле живёт семья капибар.", SightTouch.Brief(System.Array.Find(set.list, s => s.k == "cpb389").h));
            Assert.AreEqual("Живут на гнезде аиста.", SightTouch.Brief("Живут на гнезде аиста. Гнездо есть в списке украшений"));
        }

        [Test]
        public void ATouchNotesItWithoutAMessage()
        {
            var said = new List<string>(); var t = Touch(out var b, said); var rig = new SceneRig(); b.Folk = rig.folk; b.PlayT = () => 60; b.Opens = () => true; b.Toast += (m, s) => said.Add(m); b.Update(.1); said.Clear();
            b.Mark(1, false); b.Update(20); Assert.AreEqual(1, b.Count); Assert.AreEqual(60, b.When[1]); Assert.IsEmpty(said, "its card says so"); b.Mark(3); b.Update(20); Assert.AreEqual(1, said.Count);
        }

        // step U877: on a walk the camera asks for the next one, how fast it goes and which way it faces
        [Test]
        public void TheNextOneAndHowItGoes()
        {
            var said = new List<string>(); var t = Touch(out var b, said); var deer = b.Of("deer"); var birds = b.Of("swallow"); b.AimX = b.AimZ = 10;
            void Look(double x, double turn) { t.Begin(); if (t.Cares(deer)) { t.Thing(deer, x, 1, 12, .8, turn); t.Thing(deer, 40, 1, 40, .8, 2); } if (t.Cares(birds)) t.Thing(birds, 10, 3, 18, .5, 1); t.End(.1); }
            t.Another(k => true); Assert.IsEmpty(said); Look(10, .5); Assert.AreEqual("deer", said[0], "the nearest to where the camera looks"); Assert.AreEqual(10, t.X); Assert.AreEqual(.5, t.Turn); Assert.AreEqual(0, t.Pace);
            for (int n = 1; n <= 20; n++) Look(10 + n * .1, .5 + n * .01); Assert.AreEqual(12, t.X, 1e-9, "the same one, not the one far away"); Assert.AreEqual(.7, t.Turn, 1e-9); Assert.AreEqual(1, t.Pace, .01, "a metre a second"); Assert.AreEqual(1, said.Count, "asked once");
            t.Another(k => true); Look(12, 0); Assert.AreEqual("swallow", said[1], "another entry than the one there is"); t.Another(k => false); Look(12, 0); Assert.AreEqual("нет", said[2]); Assert.AreEqual("swallow", b.List[t.K].k, "and that one stays");
            t.Another(k => true); b.Reach = (x, y, z) => x > 30; Look(12, 0); Assert.AreEqual("deer", said[3], "only on open land"); Assert.AreEqual(40, t.X); b.Reach = (x, y, z) => true; b.AimX = 100; t.Another(k => b.List[k].k == "swallow"); Look(12, 0); Assert.AreEqual("нет", said[4], "nor from the other end of the valley");
            t.Press(100, 180); t.Tap(false); Look(12, 0); Assert.AreEqual("swallow", said[5], "a touch is a touch again");
        }
    }
}
