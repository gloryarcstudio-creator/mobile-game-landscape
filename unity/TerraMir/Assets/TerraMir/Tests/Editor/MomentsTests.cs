// Step U911: when an entry of the notebook can be met (Core/Moments): each one is in the book, its hint says no other time than its scene keeps, and the waiting is reckoned from the clocks the game goes by.
using System;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class MomentsTests
    {
        static readonly Weather Sky = new Weather { On = true };
        static Func<double, double> Phase(double played) => s => Sky.SummerPhase(played + s);
        static Func<double, double> Eve(double t) => s => Evening.At(t + s);

        [Test]
        public void EveryEntryIsInTheBookAndItsHintAgrees()
        {
            var list = JsonUtility.FromJson<SightSet>(Resources.Load<TextAsset>("TerraMir/sights").text).list.ToDictionary(s => s.k);
            foreach (var (key, q) in Moments.OF.Select(o => (o.Key, o.Value)))
            {
                Assert.IsTrue(list.ContainsKey(key), key); string h = list[key].h.ToLowerInvariant(); Assert.Less(q.From, q.To); Assert.Less(q.From, .9, "the summer goes no farther: " + key);
                if (h.Contains("начале лета")) Assert.LessOrEqual(q.To, .55, key); if (h.Contains("конце лета") || h.Contains("концу лета")) Assert.GreaterOrEqual(q.From, .35, key); if (h.Contains("середине лета")) Assert.IsTrue(q.From > .2 && q.To < .8, key);
                if (h.StartsWith("вечер") || h.StartsWith("в сумерках") || h.StartsWith("ночью") || h.StartsWith("летним вечером")) Assert.IsTrue(q.Dusk, key);
            }
            foreach (var s in list.Values.Where(s => s.h.Contains("начале лета") || s.h.Contains("конце лета") || s.h.Contains("середине лета"))) Assert.IsTrue(Moments.OF.ContainsKey(s.k), s.k + " tells of a part of the summer");
        }

        [Test]
        public void TheWaitEndsWhenItsTimeComes()
        {
            for (double t = 0; t < 3000; t += 137) foreach (var o in Moments.OF)
            {
                double w = Moments.Wait(o.Key, Phase(t), Eve(t)); Assert.GreaterOrEqual(w, 0, o.Key + " never comes at " + t); Assert.IsTrue(Moments.Fits(o.Value, Sky.SummerPhase(t + w), Evening.At(t + w)), o.Key);
                if (w > 0) Assert.IsFalse(Moments.Fits(o.Value, Sky.SummerPhase(t + w - Moments.STEP), Evening.At(t + w - Moments.STEP)), o.Key);
            }
            Assert.AreEqual(-1, Moments.Wait("rabbit", Phase(0), Eve(0)), "nothing is said of the others");
        }

        [Test]
        public void TheWords()
        {
            Assert.AreEqual("Начало лета, день, ясно", Moments.Now(.1, 0, "ясно")); Assert.AreEqual("Середина лета, вечер, дождь", Moments.Now(.4, .8, "дождь")); Assert.AreEqual("Конец лета, день", Moments.Now(.7, .1, ""));
            Assert.AreEqual("Вечер через 4 мин, середина лета через 4 мин", Moments.Next(Phase(5), Eve(5))); Assert.AreEqual("Середина лета через 1 мин, утро через 2 мин", Moments.Next(Phase(200), Eve(200)));
            Assert.AreEqual("", Moments.Chip(-1)); Assert.AreEqual("Сейчас самое время", Moments.Chip(0)); Assert.AreEqual("Придёт через 1 мин", Moments.Chip(5)); Assert.AreEqual("Придёт через 3 мин", Moments.Chip(121));
        }
    }
}
