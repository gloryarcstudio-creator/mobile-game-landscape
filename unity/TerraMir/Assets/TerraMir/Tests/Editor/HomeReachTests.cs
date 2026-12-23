// Checks how far from a house's walls its scenes look for a level place (step U670): the ring alone, as on the page, by default; with HomeReach 4, as
// the game sets it, the next cells when no cell of a ring will do. And the parts that keep their matrices (Next, step U669).
using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class HomeReachTests
    {
        static readonly int[][] HOMES = { new[] { 15, 13 }, new[] { 9, 15 }, new[] { 4, 19 } };

        // a house's rings are full of boulders
        static SceneRig Crowded()
        {
            var rig = new SceneRig(HOMES);
            foreach (var h in HOMES)
                for (int j = h[1] - 1; j <= h[1] + 2; j++)
                    for (int i = h[0] - 1; i <= h[0] + 2; i++) { int c = rig.land.Idx(i, j); if (rig.land.Bld[c] == 0) rig.land.Obj[c] = Flora.T_BOULDER; }
            return rig;
        }

        static void Looks(Func<SceneRig, ResidentScene> make, Func<ResidentScene, bool> start)
        {
            var rig = new SceneRig(HOMES); var s = make(rig); rig.Wire(s, 670); Assert.IsTrue(start(s), "a free ring");
            rig = Crowded(); s = make(rig); rig.Wire(s, 670); Assert.IsFalse(start(s), "a full ring");
            rig = Crowded(); s = make(rig); rig.Wire(s, 670); s.HomeReach = 4; Assert.IsTrue(start(s), "further out");
            double least = 1e9; foreach (var h in HOMES) least = Math.Min(least, Math.Max(Math.Max(h[0] - s.X, s.X - h[0] - 2), Math.Max(h[1] - s.Z, s.Z - h[1] - 2)));
            Assert.That(least, Is.InRange(1.0, 4.0), "from the walls");
        }

        [Test] public void AFence() => Looks(r => new WattleFence(r.land, r.lands, r.sites, r.folk), s => ((WattleFence)s).Start(true));
        [Test] public void ABed() => Looks(r => new BedDigging(r.land, r.lands, r.sites, r.folk), s => ((BedDigging)s).Start(true));
        [Test] public void ACooper() => Looks(r => new Cooper(r.land, r.lands, r.sites, r.folk), s => ((Cooper)s).Start(true));
        [Test] public void AChurn() => Looks(r => new ButterChurn(r.land, r.lands, r.sites, r.folk), s => ((ButterChurn)s).Start(true));

        [Test]
        public void APartKeepsItsMatrices()
        {
            var p = new ResidentScene.Part { Mesh = "x", M = new double[2][] };
            var a = p.Next(); a[12] = 1; var b = p.Next(); b[12] = 2; var c = p.Next(); c[12] = 3;   // one too many: nothing is drawn for it
            Assert.AreEqual(2, p.N); Assert.AreEqual(1, p.M[0][12]); Assert.AreEqual(2, p.M[1][12]);
            p.N = 0; Assert.AreSame(a, p.Next()); Assert.AreSame(b, p.Next());
        }
    }
}
