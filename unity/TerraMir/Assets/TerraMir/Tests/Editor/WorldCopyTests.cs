// Step U840: the game as a text for another phone, and the rules of «Как играть»
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class WorldCopyTests
    {
        LandShape land; Construction town; Lands lands; Earthworks works; Folk folk; int start;

        [SetUp]
        public void Begin()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land); works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 5, works.Stock) { Sites = town }; town.Folk = folk; town.IndexBuildings(); folk.Spawn(5); start = town.List.Count;
        }

        string Json() => JsonUtility.ToJson(SaveGame.Capture(land, lands, works, town, folk));

        [Test]
        public void AWorldComesBackAsItWas()
        {
            string json = Json(), text = WorldCopy.Pack(json); Assert.Greater(json.Length, 50000); Assert.Less(text.Length, 20000, "a text that can be sent"); Assert.IsTrue(text.Split('\n').All(l => l.Length <= WorldCopy.LINE));
            Assert.AreEqual(json, WorldCopy.Open(text, out string why)); Assert.AreEqual("", why); Assert.AreEqual("", SaveGame.Refusal(JsonUtility.FromJson<SaveData>(json), land, town, start));
            Assert.AreEqual(json, WorldCopy.Open(json, out _), "the save as it lies on the device");
        }

        // a messenger takes some four thousand signs in one piece; copied together, its pieces have a name and a time before each
        [Test]
        public void AMessengerMayCutIt()
        {
            string json = Json(), text = WorldCopy.Pack(json); var parts = new List<string>(); var part = new System.Text.StringBuilder();
            foreach (string line in text.Split('\n')) { if (part.Length + line.Length > 4000) { parts.Add(part.ToString()); part.Clear(); } part.Append(line).Append('\n'); } parts.Add(part.ToString()); Assert.Greater(parts.Count, 1);
            Assert.AreEqual(json, WorldCopy.Open(string.Join("\n\n", parts.Select((p, k) => "Ivan Petrov, [25.12.2026 08:1" + k + "]\n" + p)), out _));
            Assert.AreEqual(json, WorldCopy.Open(string.Join("\r\n", parts.Select(p => "Glory\r\n8:15 PM\r\n" + p.Replace("\n", "\r\n"))), out _), "a name alone on its line");
            Assert.AreEqual(json, WorldCopy.Open("Вот мой мир: " + text.Replace('\n', ' ') + " пришли свой", out _), "the ends of the lines were lost");
            Assert.AreEqual(json, WorldCopy.Open(text.Replace("\n", ""), out _));
        }

        [Test]
        public void WhatIsNoWorldIsSaidSo()
        {
            string text = WorldCopy.Pack(Json()), why; Assert.IsNull(WorldCopy.Open("", out why)); StringAssert.Contains("нет текста", why); Assert.IsNull(WorldCopy.Open(null, out why)); Assert.IsNull(WorldCopy.Open("Купить хлеба", out why)); StringAssert.Contains("нет текста", why);
            Assert.IsNull(WorldCopy.Open(text.Substring(0, text.Length / 2), out why)); StringAssert.Contains("не до конца", why);
            var lines = text.Split('\n').ToList(); lines.RemoveAt(20); Assert.IsNull(WorldCopy.Open(string.Join("\n", lines), out why), "a line is missing"); StringAssert.Contains("повреждён", why);
            lines = text.Split('\n').ToList(); (lines[20], lines[21]) = (lines[21], lines[20]); Assert.IsNull(WorldCopy.Open(string.Join("\n", lines), out why), "two lines have changed places");
        }

        // the game that is open has more buildings than the one that comes, and the other way round
        [Test]
        public void ATownThatHasGrownTakesASmallerOne()
        {
            var small = JsonUtility.FromJson<SaveData>(Json()); var hall = town.Hall; int before = town.List.Count; town.List.Add(new Building { T = "house", I = hall.I + 5, J = hall.J, Done = true, Lvl = 1 }); var big = JsonUtility.FromJson<SaveData>(Json());
            Assert.AreNotEqual("", SaveGame.Refusal(small, land, town), "as at the start of the game"); Assert.AreEqual("", SaveGame.Refusal(small, land, town, start)); Assert.AreEqual("", SaveGame.Refusal(big, land, town, start)); Assert.AreEqual(before + 1, big.b.Length);
            small.b[0].t = "house"; StringAssert.Contains("is not", SaveGame.Refusal(small, land, town, start)); big.h = new int[4]; Assert.AreNotEqual("", SaveGame.Refusal(big, land, town, start));
        }

        [Test]
        public void ItSaysWhichWorldItIs()
        {
            var s = JsonUtility.FromJson<SaveData>(Json()); s.pt = 4800; s.nm = "Тихая гавань"; s.chapter = 2; Assert.AreEqual("Тихая гавань · Поселковая площадь · домов 0, жителей 5 · 1 ч 20 мин в игре", WorldCopy.Tells(s));
            s.nm = null; s.chapter = 99; StringAssert.StartsWith("Союз островов", WorldCopy.Tells(s)); s.b = null; StringAssert.Contains("домов 0", WorldCopy.Tells(s));
        }

        [Test]
        public void EveryRuleHasItsPictureAndFewWords()
        {
            var signs = new HashSet<string>(Glyphs.Names); var names = new HashSet<string>(); string decor = Resources.Load<TextAsset>("TerraMir/decor").text;
            foreach (var (pic, name, words) in HowTo.Rows)
            {
                Assert.IsTrue(names.Add(name), name); Assert.Less(words.Length, 165, name); StringAssert.EndsWith(".", words);
                Assert.IsTrue(pic[0] == '@' ? signs.Contains(pic.Substring(1)) : pic[0] == '%' ? pic.Length == 3 : Herds.Names.Contains(pic) || Construction.Kinds.ContainsKey(pic) || decor.Contains("\"k\":\"" + pic + "\""), pic);
            }
        }
    }
}
