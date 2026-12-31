// Step U1211 (Core/Townalbum): what of the settlement's history is photographed, and from where.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class TownalbumTests
    {
        SceneRig rig;
        Chronicle New()
        {
            rig = new SceneRig(); rig.land.ArtRevision = 455; rig.folk.Journal = new Journal(rig.land, rig.lands, new Earthworks(rig.land, rig.lands, new LandSurface(rig.land)), rig.sites, rig.folk);
            return new Chronicle(JsonUtility.FromJson<ChronicleTexts>(Resources.Load<TextAsset>("TerraMir/chronicle").text), rig.land, rig.lands, rig.sites, rig.folk);
        }
        Building Add(string kind, int i, int j) { var b = new Building { T = kind, I = i, J = j, Done = true, Prog = 1, Lvl = 1 }; rig.sites.List.Add(b); return b; }
        static double Free(double x, double y, double z, double ux, double uy, double uz, double far) => far;
        bool Of(Chronicle c, string key, out Townalbum.Shot s) => Townalbum.Of(c, rig.land, rig.sites, c.List.Find(e => e.Key == key), out s);

        [Test]
        public void ANewGameBeginsWithTheLanding()
        {
            var c = New(); c.Start(); var e = c.List.Single(); Assert.AreEqual(Townalbum.LANDING, e.Key); Assert.AreEqual(Chronicle.FIRST, e.Text); Assert.IsTrue(Chronicle.Own(e)); Assert.AreEqual("hall", Chronicle.Picture(e)); Assert.IsTrue(Townalbum.Wants(e)); Assert.IsFalse(Of(c, e.Key, out _), "taken while they stand there");
            Assert.IsTrue(c.Place(e, out var b, out _, out _)); Assert.AreSame(rig.sites.Hall, b); var s = new SaveData(); c.Save(s); var d = New(); d.Load(s); Assert.AreEqual(e.Key, d.List.Single().Key); Assert.AreEqual(e.Text, d.List.Single().Text);
        }

        [Test]
        public void WhatIsPhotographed()
        {
            var c = New(); c.Start(); rig.sites.Campaign.Stage = 1; c.Update(3); rig.sites.Campaign.Stage = 2; rig.sites.Campaign.Discoveries = 1; Add("lumber", 15, 13); Add("light", 18, 13); rig.folk.ChronOnce("land4"); rig.folk.ChronOnce("tel1"); rig.folk.ChronOnce("hw1"); c.Update(3); c.SetTown("Лужки");
            Assert.IsTrue(Of(c, "b:lumber", out var hut)); Assert.IsTrue(Of(c, "b:light", out var tower)); Assert.Greater(tower.Wide, hut.Wide + 1, "a lighthouse is higher"); Assert.AreEqual(16 + TerraMath.Wdx(16, 14), hut.X, 1e-9); Assert.AreEqual(14 + TerraMath.Wdz(16, 14), hut.Z, 1e-9);
            Assert.IsFalse(Of(c, "c:s1", out _), "that stage is over"); Assert.IsTrue(Of(c, "c:s2", out var town)); Assert.Greater(town.Wide, 9); Assert.IsTrue(Of(c, "c:w0", out _)); Assert.IsFalse(Of(c, "land4", out _), "not open"); rig.lands.Open[4] = true; Assert.IsTrue(Of(c, "land4", out var isle)); Assert.Greater(isle.Wide, 9);
            Assert.IsFalse(Of(c, "hw1", out _), "taken while they dance"); Assert.IsTrue(Townalbum.Wants(c.List.Find(e => e.Key == "hw1"))); Assert.IsFalse(Townalbum.Wants(c.List.Find(e => e.Key == "tel1")), "the notebook has it"); Assert.IsFalse(Townalbum.Wants(c.List.Last()), "a name is no picture");
            foreach (var e in c.List) if (e.Key != null) foreach (char bad in System.IO.Path.GetInvalidFileNameChars().Concat(":*?")) Assert.IsFalse(Townalbum.File(e.Key).Contains(bad), e.Key);
        }

        [Test]
        public void EveryBuildingFitsIntoItsPicture()
        {
            var c = New(); c.Start(); foreach (string kind in Construction.Kinds.Keys.Where(k => k != "hall").ToList())
            {
                var b = Add(kind, 15, 13); c.Update(3); if (!Of(c, "b:" + kind, out var s)) { rig.sites.List.Remove(b); continue; } var cells = rig.sites.Cells(kind, 15, 13); int wide = cells.Max(q => q % rig.land.W) - cells.Min(q => q % rig.land.W) + 1; Assert.Greater(s.Wide, wide + 1, kind); Assert.Less(s.Wide, 9, kind);
                var p = Townalbum.From(s, Free, (x, z) => 1); double d = Math.Sqrt(Math.Pow(p.X - s.X, 2) + Math.Pow(p.Y - s.Y, 2) + Math.Pow(p.Z - s.Z, 2)); Assert.AreEqual(s.Wide, 2 * d * Math.Tan(p.Angle * Math.PI / 360), .3, kind); Assert.Greater(Math.Asin((p.Y - s.Y) / d) - p.Angle * Math.PI / 360, Album.SKY, kind + ": the picture's edge is under the horizon"); Assert.Greater(p.Z, s.Z, kind + ": from the front"); rig.sites.List.Remove(b);
            }
        }

        [Test]
        public void RoundToWhereNothingIsBefore()
        {
            var s = Townalbum.Scene("hw1", 10, 1.3, 10, 3, 0); var front = Townalbum.From(s, Free, (x, z) => 1); Assert.AreEqual(Townalbum.FRONT, Math.Atan2(front.X - 10, front.Z - 10), 1e-6);
            var side = Townalbum.From(s, (x, y, z, ux, uy, uz, far) => ux > 0 ? .1 : far, (x, z) => 1); Assert.Less(side.X, 10, "a tree stands on the right"); var over = Townalbum.From(s, (x, y, z, ux, uy, uz, far) => uy < .55 ? .1 : far, (x, z) => 1); Assert.Greater(over.Y, front.Y + .5, "over a hedge");
            var hill = Townalbum.From(s, Free, (x, z) => 9); Assert.GreaterOrEqual(hill.Y, 9 + Townalbum.CLEAR - 1e-9, "never in the earth"); Assert.IsFalse(double.IsNaN(Townalbum.From(s, Free, (x, z) => double.NaN).Y));
        }

        // step U1214: over the cake: from the front and from higher up; its own name for everybody
        [Test]
        public void ABirthday()
        {
            var s = Townalbum.Table(Townalbum.Own(3, true), 10, 1.3, 10, 1.7, 0); Assert.AreEqual("t-bd-k3", Townalbum.File(s.Key)); Assert.AreNotEqual(Townalbum.Own(3, true), Townalbum.Own(3, false)); var p = Townalbum.From(s, Free, (x, z) => 1); Assert.Greater(p.Z, 10); Assert.Less(Math.Abs(Math.Atan2(p.X - 10, p.Z - 10)), .3); Assert.Greater((p.Y - 1.3) / (p.Z - 10), .6);
            var side = Townalbum.From(s, (x, y, z, ux, uy, uz, far) => ux > 0 ? .1 : far, (x, z) => 1); Assert.Less(Math.Abs(Math.Atan2(side.X - 10, side.Z - 10)), .6, "the face of the one it is about is seen");
        }
    }
}
