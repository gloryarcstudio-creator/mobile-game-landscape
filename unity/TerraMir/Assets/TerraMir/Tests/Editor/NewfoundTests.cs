// Step U1206: the page of a new land. Checked here: that everyone named for a land is an entry of the notebook and belongs to that land where the notebook has a section for it, that the building in ruins is
// named as long as it is one, that a bridge is offered only while nobody can walk there, and that the message about the voyage is not said once more after the page.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class NewfoundTests
    {
        [Test]
        public void WhoLivesThereIsInTheNotebook()
        {
            var book = new Notebook(JsonUtility.FromJson<SightSet>(Resources.Load<TextAsset>("TerraMir/sights").text)); Assert.AreEqual(Voyage.LANDS.Length, Newfound.DWELLERS.Length); Assert.IsNull(Newfound.DWELLERS[0]);
            for (int k = 1; k < Voyage.LANDS.Length; k++)
            {
                var all = Newfound.DWELLERS[k]; Assert.AreEqual(Newfound.MET, all.Length, Voyage.LANDS[k].Name); Assert.AreEqual(all.Length, all.Distinct().Count());
                foreach (string key in all) { int e = book.Index(key); Assert.GreaterOrEqual(e, 0, key); Assert.LessOrEqual(book.List[e].n.Length, 28, key + ": two lines under its frame"); if (k >= 5) Assert.AreEqual(k - 1, book.List[e].g, key); }
            }
            Assert.AreEqual("Дальняя земля", book.Groups[4]); Assert.AreEqual("Птичий остров", book.Groups[5]); Assert.AreEqual("Тёплая земля", book.Groups[6]);
        }

        [Test]
        public void TheRuinAndTheBridge()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); var sites = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes)) if (b.I >= 0) sites.AddStart(b.Type, b.I, b.J, b.Ruin); Assert.IsNull(Newfound.Ruin(sites, 0)); Assert.IsNull(Newfound.Ruin(sites, 7)); Assert.IsNull(Newfound.Ruin(sites, 8)); int seen = 0;
            for (int k = 1; k <= Construction.NewRuins.Length; k++) { var ruin = Newfound.Ruin(sites, k); if (ruin == null) continue; seen++; Assert.AreEqual(Construction.NewRuins[k - 1], ruin.T); Assert.IsTrue(Construction.Kinds.ContainsKey(ruin.T)); ruin.Ruin = false; Assert.IsNull(Newfound.Ruin(sites, k), "it has been restored"); }
            Assert.Greater(seen, 0); Assert.AreEqual("", string.Join(" ", Enumerable.Range(1, 8).Where(k => Newfound.Joined(sites, k))));
        }

        [Test]
        public void WhatThePageHasToldIsNotSaidAgain()
        {
            var news = new News(); news.Add(new News.Item { Text = "Корабль доплыл." + Voyage.BROUGHT + "еда +12" }); news.Add(new News.Item { Text = "Готово: Мельница" }); news.Drop(Voyage.BROUGHT); Assert.IsTrue(news.Next(0, out var item)); Assert.AreEqual("Готово: Мельница", item.Text); Assert.IsFalse(news.Any);
        }
    }
}
