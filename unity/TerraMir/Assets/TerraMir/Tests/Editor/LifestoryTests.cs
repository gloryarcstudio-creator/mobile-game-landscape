// Step U1212: what is remembered of each resident and child, for their own page.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class LifestoryTests
    {
        SceneRig rig; Kids kids; Doings doings; Wishes wishes; Lifestory lives; Dictionary<Folk.Person, object> scenes; Dictionary<Folk.Person, Building> homes; Building house;

        [SetUp] public void Set()
        {
            rig = new SceneRig(new[] { 20, 20 }); house = rig.sites.List.Find(b => b.T == "house"); rig.folk.Sites = rig.sites; rig.sites.Folk = rig.folk; scenes = new Dictionary<Folk.Person, object>(); homes = new Dictionary<Folk.Person, Building>();
            while (rig.folk.People.Count < 8) rig.folk.People.Add(new Folk.Person { X = 10 + 3 * rig.folk.People.Count, Z = 14 });
            kids = new Kids(rig.folk, rig.land, rig.lands, rig.sites); doings = new Doings(rig.land, rig.sites, rig.folk, kids) { SceneOf = f => scenes.TryGetValue(f, out var s) ? s : null }; wishes = new Wishes(rig.land, rig.lands, rig.sites, rig.folk);
            lives = New(); lives.Update(1); Pass(4);
        }
        Lifestory New() => new Lifestory(rig.sites, rig.folk, kids, doings, wishes) { Home = f => homes.TryGetValue(f, out var b) ? b : null };
        void Pass(double s) { for (; s > 0; s -= .5) lives.Update(.5); }
        string[] Days(int k) => lives.Days(k, false).Select(d => d.Text).ToArray();

        [Test] public void WhoIsThereAlreadyDidNotJustCome()
        {
            CollectionAssert.AreEqual(new[] { Lifestory.FOUNDER }, Days(0)); Assert.IsEmpty(Days(6)); Assert.IsEmpty(lives.Likes(0, false)); Assert.IsEmpty(lives.Friends(0, false)); Assert.IsNull(lives.Save(), "nothing has happened yet");
        }

        [Test] public void ANewcomerIsRememberedWithTheirHomeAndWork()
        {
            var f = new Folk.Person { X = 12, Z = 14, Away = true }; rig.folk.People.Add(f); int k = rig.folk.People.Count - 1; Pass(4); Assert.IsEmpty(Days(k), "still on the boat");
            f.Away = false; Pass(4); homes[f] = house; Pass(4); f.Role = new Building { T = "quarry", Done = true }; Pass(4); f.Role = null; Pass(4); f.Role = new Building { T = "lumber", Done = true }; Pass(4);
            var d = Days(k); Assert.AreEqual(3, d.Length, string.Join("; ", d)); Assert.AreEqual(Lifestory.ARRIVED, d[2]); StringAssert.StartsWith(Lifestory.HOUSED, d[1]); StringAssert.StartsWith(Lifestory.EMPLOYED, d[0]);
            var moved = new Building { T = "house", I = 26, J = 26, Done = true, Style = house.Style }; rig.sites.List.Remove(house); rig.sites.List.Add(moved); homes[f] = moved; Pass(4); Assert.AreEqual(3, Days(k).Length, "the house was only moved");
        }

        [Test] public void TheyBecomeFriendsOverWhatTheyDoTogether()
        {
            Folk.Person a = rig.folk.People[2], b = rig.folk.People[3], c = rig.folk.People[4]; b.X = a.X + 1; b.Z = a.Z; c.X = a.X + 1; c.Z = a.Z + 1; var tug = new TugOfWar();
            for (int n = 0; n < 3; n++) { scenes[a] = scenes[b] = tug; Pass(6); scenes.Clear(); Pass(Lifestory.PAUSE + 6); }
            var likes = lives.Likes(2, false); Assert.AreEqual(1, likes.Count); Assert.AreEqual(3, likes[0].Value); CollectionAssert.AreEqual(new[] { 3 }, lives.Friends(2, false)); CollectionAssert.AreEqual(new[] { 2 }, lives.Friends(3, false)); Assert.IsEmpty(lives.Friends(4, false), "only stood beside them");
            homes[a] = homes[b] = house; Assert.IsEmpty(lives.Friends(2, false), "they live in one house, that is said already"); CollectionAssert.AreEqual(new[] { 3 }, lives.Household(house, 2));
        }
        sealed class TugOfWar { }      // by its name a scene of the game

        [Test] public void APauseInTheMiddleIsNotAnotherTime()
        {
            var f = rig.folk.People[2]; var s = new TugOfWar(); for (int n = 0; n < 4; n++) { scenes[f] = s; f.State = n % 2 == 0 ? "idle" : "walk"; Pass(5); } Assert.AreEqual(1, lives.Likes(2, false).Sum(e => e.Value));
        }

        [Test] public void TheWordsAreCountedInRussian()
        {
            KeyValuePair<string, int> E(string s, int n) => new KeyValuePair<string, int>(s, n);
            Assert.AreEqual("Пьёт чай из самовара (7 раз), играет в шашки (2 раза), куёт подкову", Lifestory.Likes(new List<KeyValuePair<string, int>> { E("пьёт чай из самовара", 7), E("играет в шашки", 2), E("куёт подкову", 1) }));
            Assert.AreEqual("Поёт (12 раз), пляшет (22 раза)", Lifestory.Likes(new List<KeyValuePair<string, int>> { E("поёт", 12), E("пляшет", 22) })); Assert.AreEqual("", Lifestory.Likes(new List<KeyValuePair<string, int>>()));
        }

        [Test] public void ItIsKeptInTheSave()
        {
            Folk.Person a = rig.folk.People[2], b = rig.folk.People[3]; b.X = a.X + 1; b.Z = a.Z; var tug = new TugOfWar(); for (int n = 0; n < 2; n++) { scenes[a] = scenes[b] = tug; Pass(6); scenes.Clear(); Pass(Lifestory.PAUSE + 6); } homes[a] = house; Pass(4);
            var kept = lives.Save(); Assert.AreEqual(2, kept.Length); var was = lives; lives = New(); lives.Load(kept); Assert.AreEqual(was.Likes(2, false)[0], lives.Likes(2, false)[0]); CollectionAssert.AreEqual(was.Friends(2, false), lives.Friends(2, false)); CollectionAssert.AreEqual(was.Days(2, false).Select(d => d.Text), Days(2));
            Pass(4); Assert.AreEqual(was.Days(2, false).Count, lives.Days(2, false).Count, "they do not move in again after a start of the game"); lives.Load(null); Assert.IsEmpty(lives.Likes(2, false));
        }

        [Test] public void OnlyTheLatestDaysAreKept()
        {
            int most = 0; var f = rig.folk.People[5]; for (int n = 0; n < 9; n++) { homes[f] = new Building { T = "house", I = 20 + n, J = 30, Done = true }; rig.sites.List.Add(homes[f]); Pass(2); most = System.Math.Max(most, lives.Days(5, false).Count); } Assert.AreEqual(Lifestory.NOTES, most, "no more than so many are kept");
        }

        [Test] public void OnesLikenessIsTakenFromWhereOneSeesThem()
        {
            // a haystack to one side: the camera's way out of it is free, the way back is not
            var by = new Stroll { Open = (x, y, z, ux, uy, uz, far) => x > .3 && ux < 0 ? .1 : far, Ground = (x, z) => 0 }; Assert.IsTrue(Album.Likeness(by, 0, 0, 0, .49, .3, out var p)); Assert.Less(p.X, .3); Assert.Greater(p.Y, .3); Assert.Greater(p.Z, .5, "before the face"); Assert.That(p.Angle, Is.InRange(14.0, 40.0));
            by = new Stroll { Open = (x, y, z, ux, uy, uz, far) => .2, Ground = (x, z) => 0 }; Assert.IsFalse(Album.Likeness(by, 0, 0, 0, .49, 0, out p), "walls all round");
        }

        // step U1214
        [Test]
        public void AFeastOnTheirDay()
        {
            lives.Feasted(2, false); Assert.AreEqual(Lifestory.FEASTED, lives.Days(2, false)[0].Text); lives.Greeted(2, false); var d = lives.Days(2, false); Assert.AreEqual(Lifestory.GREETED, d[0].Text); Assert.AreEqual(1, d.FindAll(n => Lifestory.Feast(n.Text)).Count); lives.Greeted(2, false); lives.Greeted(3, false); Assert.AreEqual(0, lives.Days(3, false).FindAll(n => Lifestory.Feast(n.Text)).Count);
        }

        // step U1235
        [Test]
        public void AGivenPotIsRemembered()
        {
            var L = New(); var home = new Building { T = "house", Done = true }; var other = new Building { T = "house", Done = true }; homes[rig.folk.People[0]] = homes[rig.folk.People[2]] = home; homes[rig.folk.People[1]] = other; var pot = new Pottery(); pot.Begin(1, null); L.Potted(home, pot.Now); L.Potted(other, null);
            foreach (int k in new[] { 0, 2 }) StringAssert.StartsWith(Lifestory.POTTED, L.Days(k, false)[0].Text); Assert.IsFalse(L.Days(1, false).Any(n => n.Text.StartsWith(Lifestory.POTTED)));
        }
    }
}
