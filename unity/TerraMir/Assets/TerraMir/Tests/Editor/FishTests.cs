// Checks the jumping fish and splash rings of step U69 against the prototype: a jump's arc (where the fish is, which
// way it heads, how it tips), a ring where it leaves the water and one where it falls back in (none for a caught fish),
// six fish at most, eight rings reused oldest-done first, spreading and fading over 1.1 s; a new fish near the camera
// leaping out of open water into open water; the water wheel's ring under its paddles every .9 s where the prototype
// puts it; the fish, the ring and the rod.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class FishTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; FishJumps fj;
        double cx, cz;

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            land = LandShape.FromWorld(w);
            lands = Lands.FromWorld(w, land);
            works = new Earthworks(land, lands, new LandSurface(land));
            sites = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes))
                if (b.I >= 0) sites.AddStart(b.Type, b.I, b.J, b.Ruin);
            folk = new Folk(land, lands, sites.Hall.I, sites.Hall.J, 7, works.Stock) { Sites = sites };
            sites.Folk = folk;
            folk.Spawn(5);
            decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, sites) { Unseat = folk.Unseat };
            folk.ShoreRot = decor.WaterRot; folk.LowShore = decor.LowShore;
            cx = 49; cz = 102;
            fj = new FishJumps(land, lands, sites) { CamX = () => cx, CamZ = () => cz };
        }

        bool Open(double x, double z) { int c = Guide.CellAt(land, x, z); return sites.WaterAt(c) && !lands.Hidden(c); }

        [Test]
        public void TheJump()
        {
            fj.Jump(10, 5, 10.5, 5, .93, .93, .75, .3, false);
            Assert.AreEqual(1, fj.Jumps); Assert.AreEqual(1, fj.FishJ.Count);
            var r0 = fj.Ripples[0];
            Assert.AreEqual(0.0, r0.T, 1e-12); Assert.AreEqual(10 + TerraMath.Wdx(10, 5), r0.X, 1e-12); Assert.AreEqual(5 + TerraMath.Wdz(10, 5), r0.Z, 1e-12);
            Assert.AreEqual(.945, r0.Y, 1e-12, "on the water as it bobs");
            Assert.AreEqual(.55, FishJumps.RingAlpha(r0), 1e-12); Assert.AreEqual(1.0, FishJumps.RingScale(r0), 1e-12);

            // half way: the top of the arc, heading +x, level
            fj.Update(.375, 1);
            var q = fj.FishJ[0];
            FishJumps.Pose(q, out double x, out double y, out double z, out double yaw, out double pitch);
            Assert.AreEqual(10.25, x, 1e-12); Assert.AreEqual(5.0, z, 1e-12); Assert.AreEqual(.93 + .3, y, 1e-12);
            Assert.AreEqual(System.Math.PI / 2, yaw, 1e-12); Assert.AreEqual(0.0, pitch, 1e-12);
            Assert.AreEqual(.375, r0.T, 1e-12);
            Assert.AreEqual(1 + .375 * 3.2, FishJumps.RingScale(r0), 1e-12); Assert.AreEqual(.55 * (1 - .375 / 1.1), FishJumps.RingAlpha(r0), 1e-12);
            // at the start it rises nose up
            q.T = 0;
            FishJumps.Pose(q, out x, out y, out z, out yaw, out pitch);
            Assert.AreEqual(-System.Math.Atan2(1.2, .5), pitch, 1e-12);
            q.T = .375;

            // back in the water: a second ring (the next free one), aged the same frame
            fj.Update(.4, 1.4);
            Assert.AreEqual(0, fj.FishJ.Count); Assert.AreEqual(2, fj.Rings);
            var r1 = fj.Ripples[1];
            Assert.AreEqual(.4, r1.T, 1e-12); Assert.AreEqual(10.5 + TerraMath.Wdx(10.5, 5), r1.X, 1e-12);
            Assert.AreEqual(Waterwheel.WaterY(1.4) + .015, r1.Y, 1e-12);
            Assert.AreEqual(.775, r0.T, 1e-12);
            fj.Update(.4, 1.8);
            Assert.AreEqual(1.175, r0.T, 1e-12, "done");
            fj.Update(.4, 2.2);
            Assert.AreEqual(1.175, r0.T, 1e-12, "a done ring stays done");

            // a caught fish leaves no second ring
            int n0 = fj.Rings;
            fj.Jump(10, 5, 10.2, 5.1, .93, 1.5, .8, .35, true);
            Assert.AreEqual(n0 + 1, fj.Rings);
            Assert.AreSame(r0, fj.Ripples.First(g => g.T == 0), "the first done ring is reused");
            fj.Update(.9, 3);
            Assert.AreEqual(n0 + 1, fj.Rings); Assert.AreEqual(0, fj.FishJ.Count);

            // six in the air at most, the oldest goes
            for (int k = 0; k < 7; k++) fj.Jump(10 + k, 5, 10.5 + k, 5, .93, .93, .75, .3, false);
            Assert.AreEqual(FishJumps.FJ_N, fj.FishJ.Count); Assert.AreEqual(11.0, fj.FishJ[0].X0, 1e-12);
            // all rings busy: the first starts again
            Assert.IsTrue(fj.Ripples.All(g => g.T < FishJumps.RING_T));
            fj.Ripples[0].T = .5;
            fj.Ripple(3, 3);
            Assert.AreEqual(0.0, fj.Ripples[0].T, 1e-12);
        }

        [Test]
        public void NearTheCamera()
        {
            fj.Update(.01, 2);
            Assert.AreEqual(0, fj.Jumps, "not yet");
            fj.FishNext = 0;
            fj.Update(.01, 2);
            Assert.AreEqual(1, fj.Jumps);
            Assert.That(fj.FishNext, Is.InRange(2.5, 6.5));
            var q = fj.FishJ[0];
            Assert.That(q.X0, Is.InRange(cx - 9, cx + 9)); Assert.That(q.Z0, Is.InRange(cz - 6, cz + 6));
            Assert.IsTrue(Open(q.X0, q.Z0)); Assert.IsTrue(Open(q.X1, q.Z1));
            double L = System.Math.Sqrt((q.X1 - q.X0) * (q.X1 - q.X0) + (q.Z1 - q.Z0) * (q.Z1 - q.Z0));
            Assert.That(L, Is.InRange(.4, .7));
            Assert.AreEqual(Waterwheel.WaterY(2), q.Y0, 1e-12); Assert.AreEqual(q.Y0, q.Y1, 1e-12);
            Assert.AreEqual(.75, q.Dur, 1e-12); Assert.That(q.H, Is.InRange(.28, .46)); Assert.IsFalse(q.C);
        }

        [Test]
        public void TheWheelsRing()
        {
            int c = land.Idx(2, 1); land.Obj[c] = Folk.T_WATERWHEEL; land.ObjVersion++;
            var rings = new List<double[]>();
            bool near = true;
            var ww = new Waterwheel(folk, lands) { NearCam = _ => near, Ripple = (x, z) => rings.Add(new[] { x, z }), Decor = decor };
            ww.Get(c).W = 1;
            ww.Update(.25);
            Assert.AreEqual(1, rings.Count);
            // decW58 at 2,1 in the prototype: .18, 0, .62 on the wheel, less the warp
            Assert.AreEqual(2.177488518528284, rings[0][0], 1e-6); Assert.AreEqual(0.8242700162035785, rings[0][1], 1e-6);
            // the prototype's test (wwRip >= .9 - dt) holds on the next frame too, so a ring follows at once
            ww.Update(.25);
            Assert.AreEqual(2, rings.Count);
            ww.Update(.25); ww.Update(.25);
            Assert.AreEqual(2, rings.Count);
            ww.Update(.25);
            Assert.AreEqual(3, rings.Count, "every .9 s");
            near = false;
            for (int k = 0; k < 20; k++) ww.Update(.25);
            Assert.AreEqual(3, rings.Count, "only near the camera");
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/fishmesh").bytes);
            CollectionAssert.AreEqual(new[] { "fish", "ring", "rod" }, list.Select(m => m.Type).ToArray());
            CollectionAssert.AreEqual(new[] { 132, 108, 132 }, list.Select(m => m.N).ToArray());
        }
    }
}
