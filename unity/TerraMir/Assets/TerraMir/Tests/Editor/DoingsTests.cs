// The words for what a resident, a child or a dog is doing (step U645).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class DoingsTests
    {
        static readonly string[] NOBODY = { "AppleTrees", "Beaconlife", "Bedlamp", "Boatberth", "Boatcast", "Butterflies", "CabbageTub", "Dandelions", "Fairway", "FallingStars", "FarmGeese", "Fireflies", "Homecoming", "JamPot", "Kiteflight", "Moles", "PondMist", "PondPike", "PotatoFire", "Potlamp", "PumpkinPatch", "Pusslife", "RainPuddles", "RopeSwings", "School", "Seeklife", "ShipLamps", "SkiRack", "Songlawn", "StrollLantern", "SwallowNest", "Villagers", "Volcano", "WaterStars", "WindDecor", "Wooflife" };   // no resident of their own
        static readonly string[] STAGED = { "Laundry", "FarmMilking", "HatChase", "YokeCarrier" };   // told by their stages

        [Test]
        public void EverySceneHasWords()
        {
            var bad = new List<string>();
            foreach (var t in typeof(ResidentScene).Assembly.GetTypes().Where(t => !t.IsAbstract && typeof(ResidentScene).IsAssignableFrom(t) && !typeof(WildScene).IsAssignableFrom(t)))
                if (!Doings.SCENE.ContainsKey(t.Name) && !NOBODY.Contains(t.Name) && !STAGED.Contains(t.Name)) bad.Add(t.Name);
            Assert.IsEmpty(string.Join(" ", bad));
            foreach (var k in Doings.SCENE.Keys) Assert.IsNotNull(typeof(ResidentScene).Assembly.GetType("TerraMir.Core." + k), k);
        }

        [Test]
        public void EveryGameHasWords()
        {
            var bad = new List<string>();
            foreach (var f in typeof(Kids).GetFields(BindingFlags.Public | BindingFlags.Static).Where(f => f.IsLiteral && f.Name.StartsWith("PK_")))
                if (f.Name != "PK_HIDE" && f.Name != "PK_HUT" && f.Name != "PK_SCHOOL" && !Doings.PLAY.ContainsKey((int)f.GetRawConstantValue())) bad.Add(f.Name);
            Assert.IsEmpty(string.Join(" ", bad));
        }

        [Test]
        public void WhatAResidentSays()
        {
            var r = new SceneRig(); var d = new Doings(r.land, r.sites, r.folk, null); var f = r.folk.People[0];
            f.State = "idle"; Assert.AreEqual("Свободный житель: строит, расчищает и носит землю. Сейчас гуляет и ждёт дел.", d.Of(f));
            f.State = "walk"; f.Next = "rest"; Assert.AreEqual("идёт отдохнуть", d.Now(f));
            f.Next = "work"; f.JobKind = "chop"; Assert.AreEqual("идёт на работу", d.Now(f));
            f.JobKind = "take"; Assert.AreEqual("идёт за сырьём", d.Now(f));
            f.State = "work"; f.JobKind = "build"; f.JobB = new Building { T = "house" }; Assert.AreEqual("строит: " + Construction.Kinds["house"].Name.ToLowerInvariant(), d.Now(f));
            f.JobKind = null; f.State = "walk"; f.Next = "deposit"; f.CarryR = "wood"; Assert.AreEqual("несёт дерево на склад", d.Now(f));
            f.CarryR = null; f.State = "idle"; f.Role = new Building { T = "lumber" };
            StringAssert.StartsWith("Работа: " + Construction.Kinds["lumber"].Name.ToLowerInvariant() + ". Сейчас ", d.Of(f)); f.Role = null;
            int c = r.folk.CellOf(f); byte was = r.land.Obj[c]; f.Rest = true; f.RestC = c;
            r.land.Obj[c] = Folk.T_BENCH; Assert.AreEqual("отдыхает на скамье", d.Now(f));
            r.land.Obj[c] = Folk.T_STAGE; Assert.AreEqual("пляшет под балалайку", d.Now(f)); f.Bal = true; Assert.AreEqual("играет на балалайке", d.Now(f));
            r.land.Obj[c] = Folk.T_ICECART; f.Icv = 1; Assert.AreEqual("продаёт мороженое", d.Now(f)); r.land.Obj[c] = was;
        }

        [Test]
        public void InAScene()
        {
            var r = new SceneRig(); var d = new Doings(r.land, r.sites, r.folk, null); var f = r.folk.People[0];
            var s = new BikeRide(r.land, r.lands, r.sites, r.folk) { F = f, St = "go" }; d.SceneOf = q => s.Holds(q) ? s : null;
            f.State = "walk"; Assert.AreEqual("идёт кататься на велосипеде", d.Now(f));
            f.State = "idle"; s.St = "ride"; Assert.AreEqual("катается на велосипеде", d.Now(f));
            f.State = "walk"; s.St = "home"; Assert.AreEqual("возвращается домой", d.Now(f));
            var w = new Wedding(r.land, r.lands, r.sites, r.folk); w.Band.Add(r.folk.People[1]); w.Band.Add(r.folk.People[2]); w.Band.Add(f); d.SceneOf = q => w.Holds(q) ? w : null;
            Assert.AreEqual("невеста, у неё сегодня свадьба", d.Now(r.folk.People[1])); Assert.AreEqual("жених, у него сегодня свадьба", d.Now(r.folk.People[2])); Assert.AreEqual("идёт на свадьбу", d.Now(f));
        }

        [Test]
        public void ChildrenAndDogs()
        {
            var r = new SceneRig(); var d = new Doings(r.land, r.sites, r.folk, null);
            Assert.AreEqual("Тёма лепит куличики в песочнице. Дети растут в домах второго и третьего уровня", d.Of(new Kids.Kid { K = 0, St = "play", Pk = 27 }));
            Assert.AreEqual("бежит домой", d.Kid(new Kids.Kid { St = "walk", Next = "in" })); Assert.AreEqual("играет у дома", d.Kid(new Kids.Kid()));
            var kids = new Kids(r.folk, r.land, r.lands, r.sites); kids.School = new School(r.land, r.lands, r.sites, r.folk, kids) { Now = 40 }; d = new Doings(r.land, r.sites, r.folk, kids);   // step U648
            var h = new Kids.Kid { St = "play", Pk = Kids.PK_SCHOOL }; Assert.AreEqual("бегает по школьному двору на переменке", d.Kid(h)); kids.School.Now = 10; h.SchIn = true; Assert.AreEqual("на уроке в школе", d.Kid(h));
            h.SchIn = false; kids.School.Now = 160; Assert.AreEqual("уроки кончились, идёт со школьного двора", d.Kid(h));
            Assert.AreEqual("Пёс Дружок сидит у будки и виляет хвостом", d.Of(new Dog())); Assert.AreEqual("Пёс Шарик спит у своей будки", d.Of(new Dog { K = 1, St = "sleep" }));
        }
    }
}
