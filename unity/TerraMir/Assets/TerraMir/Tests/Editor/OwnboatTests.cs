// Step U1256: the player's own boat: its name in painted letters, its sails, its boards (Core/Handletters, Core/Ownboat), and the place where it lies at anchor (Core/Boatberth).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class OwnboatTests
    {
        static double Hyp(double x, double z) => Math.Sqrt(x * x + z * z);

        [Test]
        public void EveryLetterIsPaintedAndIsLikeNoOther()
        {
            string Bits(char c) { var L = new List<double[]>(); double wide = Handletters.Strokes(c.ToString(), L); Assert.Greater(L.Count, 0, c.ToString()); Assert.That(wide, Is.InRange(.04, 1.3), c.ToString()); string s = ""; for (double y = -.25; y < 1.3; y += .09) for (double x = -.05; x < 1.3; x += .09) s += Handletters.Near(L, x, y) < Handletters.BRUSH ? '#' : '.'; return s; }
            foreach (string all in new[] { "абвгдеёжзийклмнопрстуфхцчшщъыьэюя", "abcdefghijklmnopqrstuvwxyz", "0123456789-" }) { foreach (char c in all) { Assert.IsTrue(Handletters.Knows(c), c.ToString()); Assert.IsTrue(Handletters.Knows(char.ToUpperInvariant(c)), c.ToString()); Assert.AreEqual(Bits(c), Bits(char.ToUpperInvariant(c))); } var shapes = all.Select(Bits).ToList(); for (int k = 0; k < all.Length; k++) for (int q = 0; q < k; q++) Assert.AreNotEqual(shapes[k], shapes[q], all[k] + " and " + all[q]); }
            foreach (char c in "«»,.!<>\n") Assert.IsFalse(Handletters.Knows(c)); foreach (string n in Ownboat.NAMES) { Assert.AreEqual(n, Ownboat.Clean(n)); Assert.LessOrEqual(n.Length, Ownboat.LONGEST); var L = new List<double[]>(); Assert.That(Handletters.Strokes(n, L), Is.InRange(1, 12), n); } CollectionAssert.AllItemsAreUnique(Ownboat.NAMES);
        }

        [Test]
        public void WhatIsChosenIsKept()
        {
            Assert.AreEqual("Чай ка", Ownboat.Clean("  Чай   ка, «!» ")); Assert.AreEqual("", Ownboat.Clean(" ,<>")); Assert.AreEqual("", Ownboat.Clean(null)); Assert.AreEqual(Ownboat.LONGEST, Ownboat.Clean("Абвгдежзиклмнопрст").Length);
            var o = Ownboat.Read(""); Assert.IsFalse(o.Own); Assert.AreEqual(Ownboat.FIRST, o.Name); Assert.AreEqual("", o.Saved); o.Hue = 3; o.Motif = 7; o.Hull = 5; o.Name = "Морской ёж"; o.Own = true; var p = Ownboat.Read(o.Saved); Assert.IsTrue(p.Own); Assert.AreEqual((3, 7, 5, "Морской ёж"), (p.Hue, p.Motif, p.Hull, p.Name)); Assert.AreEqual(o.Saved, p.Saved);
            foreach (string bad in new[] { null, "1,2", "9,0,0,Волна", "0,-1,0,Волна", "0,0,77,Волна", "a,b,c,d" }) Assert.IsFalse(Ownboat.Read(bad).Own, bad); Assert.AreEqual(Ownboat.FIRST, Ownboat.Read("1,1,1,").Name); double r = 0; for (int k = 0; k < 40; k++) { string now = Ownboat.NAMES[k % Ownboat.NAMES.Length]; Assert.AreNotEqual(now, Ownboat.Another(now, () => r = (r + .37) % 1)); }
        }

        [Test]
        public void EverySailCanBeToldFromTheOthers()
        {
            const int W = 60, H = 66; var seen = new HashSet<string>(); for (int hue = 0; hue < Ownboat.CLOTHS.Length; hue++) for (int motif = 0; motif < Ownboat.MOTIFS.Length; motif++)
            {
                var px = Ownboat.Picture(hue, motif, W, H, false); Assert.AreEqual(W * H * 4, px.Length); for (int k = 3; k < px.Length; k += 4) Assert.AreEqual(0, px[k], "the shader shows it all"); Assert.IsTrue(seen.Add(Convert.ToBase64String(px)), hue + " " + motif); if (motif == Ownboat.MOTIFS.Length - 1) continue;
                // the picture stands out against the cloth: both are there, and they differ
                var cloth = Ownboat.CLOTHS[hue]; int far = 0; foreach (int s in new[] { 16, 8, 0 }) far += Math.Abs((cloth.A >> s & 255) - (cloth.C >> s & 255)); Assert.Greater(far, 90, cloth.Name); int shown = 0; double[] ground = Ownboat.Spot(hue, 7, .02, .5); for (double y = Ownboat.EY - Ownboat.ER; y < Ownboat.EY + Ownboat.ER; y += .008) for (double x = Ownboat.EX - Ownboat.ER; x < Ownboat.EX + Ownboat.ER; x += .008) { var c = Ownboat.Spot(hue, motif, x, y); if (Math.Abs(c[0] * 255 - (cloth.A >> 16 & 255)) + Math.Abs(c[1] * 255 - (cloth.A >> 8 & 255)) + Math.Abs(c[2] * 255 - (cloth.A & 255)) > 80) shown++; }
                Assert.That(shown, Is.InRange(180, 1400), cloth.Name + " " + Ownboat.MOTIFS[motif]);
            }
            var cut = Ownboat.Picture(1, 2, W, H, true); Assert.AreEqual(0, cut[(W * H - 1) * 4 + 3], "no cloth in the corner"); Assert.AreEqual(255, cut[(W * (H / 3) + 8) * 4 + 3]); CollectionAssert.AllItemsAreUnique(Ownboat.CLOTHS.Select(c => c.Name)); CollectionAssert.AllItemsAreUnique(Ownboat.SIDES.Select(c => c.Name)); CollectionAssert.AllItemsAreUnique(Ownboat.MOTIFS);
        }

        // over the planks on both sides, and the name runs from left to right for whoever looks at it from outside
        [Test]
        public void TheNameIsReadFromBothSides()
        {
            var p = new List<double>(); var n = new List<double>(); var w = new List<double>(); var t = new List<int>(); Ownboat.Boards(p, n, w, t); var hp = new List<double>(); var hn = new List<double>(); var hc = new List<double>(); var ht = new List<int>(); Herds.Shape("own_boat_hull0", hp, hn, hc, ht); var hull = new float[ht.Count * 3]; for (int k = 0; k < ht.Count; k++) for (int q = 0; q < 3; q++) hull[k * 3 + q] = (float)hp[ht[k] * 3 + q];
            int right = 0, left = 0; for (int k = 0; k < t.Count; k += 3)
            {
                double[] A(int c) => new[] { p[t[k + c] * 3], p[t[k + c] * 3 + 1], p[t[k + c] * 3 + 2] }; var a = A(0); var b = A(1); var c0 = A(2); double ux = b[0] - a[0], uy = b[1] - a[1], uz = b[2] - a[2], vx = c0[0] - a[0], vy = c0[1] - a[1], vz = c0[2] - a[2], nx = uy * vz - uz * vy; int side = Math.Sign(a[0]); Assert.AreEqual(side, Math.Sign(nx), "it is seen from outside"); if (side > 0) right++; else left++;
                // to the right for who looks at it: −z on the side of +x, +z on the other
                double du = w[t[k + 1] * 2] - w[t[k] * 2], ev = w[t[k + 2] * 2] - w[t[k] * 2]; if (Math.Abs(du) > .01) Assert.Less(du * uz * side, 0); if (Math.Abs(ev) > .01) Assert.Less(ev * vz * side, 0);
                double x = (a[0] + b[0] + c0[0]) / 3, y = (a[1] + b[1] + c0[1]) / 3, z = (a[2] + b[2] + c0[2]) / 3, l = Math.Sqrt(nx * nx + (uz * vx - ux * vz) * (uz * vx - ux * vz) + (ux * vy - uy * vx) * (ux * vy - uy * vx)), ox = nx / l, oy = (uz * vx - ux * vz) / l, oz = (ux * vy - uy * vx) / l, d = SwallowNest.Ray(hull, x + ox * .2, y + oy * .2, z + oz * .2, -ox, -oy, -oz, .5); Assert.Greater(d, .2002, "before the planks"); Assert.Less(d, .220, "close to them");
            }
            Assert.AreEqual(20, right); Assert.AreEqual(20, left); var px = Ownboat.Nameboard("Бриз", 2, 224, 35); Assert.AreEqual(224 * 35 * 4, px.Length); int ink = 0; for (int k = 0; k < px.Length; k += 4) if (px[k + 1] < 120 && px[k + 2] < 120) ink++; Assert.Greater(ink, 250, "letters");
        }

        static Boatberth Berth(SceneRig rig, out Ownboat craft)
        {
            craft = new Ownboat(); if (!rig.sites.List.Exists(b => b.T == "pier" && b.Done && !b.Ruin)) { Assert.IsTrue(rig.sites.SuggestSpot("pier", out int i, out int j)); rig.sites.List.Add(new Building { T = "pier", I = i, J = j, Done = true, Prog = 1, Lvl = 1 }); rig.sites.IndexBuildings(); } var s = new Boatberth(rig.land, rig.lands, rig.sites, rig.folk, craft); rig.Wire(s, 1256); return s;
        }

        [Test]
        public void ItLiesOnOpenWaterOffTheWays()
        {
            var rig = new SceneRig(); var s = Berth(rig, out _); Assert.IsTrue(s.Settle(), "there is a place"); Assert.AreEqual("pier", s.Quay.T); Assert.AreEqual(1, s.K); for (int k = 0; k < 16; k++) { int c = rig.land.Idx((int)Math.Floor(s.Px + 1.1 * Math.Cos(k * Math.PI / 8)), (int)Math.Floor(s.Pz + 1.1 * Math.Sin(k * Math.PI / 8))); Assert.IsTrue(rig.sites.Navigable(c), "water round it"); } double px = s.Px, pz = s.Pz;
            Assert.Greater(Hyp(px - s.Quay.I - 1, pz - s.Quay.J - 1), 2.6); int q = rig.sites.PierBerth(s.Quay.I, s.Quay.J, out _); if (q >= 0) Assert.Greater(Hyp(px - q % rig.land.W - .5, pz - q / rig.land.W - .5), 2.6, "the fishers' boat lies there"); Assert.IsTrue(s.Kept(rig.land.Idx((int)px, (int)pz))); Assert.IsFalse(s.Kept(rig.land.Idx((int)px + 4, (int)pz)));
            // a ship's way right through the place, a buoy beside the next one: it goes elsewhere
            var way = new List<int>(); for (int k = -6; k <= 6; k++) way.Add(rig.land.Idx(Math.Max(0, (int)px + k), (int)pz)); var other = Berth(rig, out _); other.Ways = () => new[] { null, way }; if (other.Settle()) foreach (int c in way) Assert.GreaterOrEqual(Hyp(c % rig.land.W + .5 - other.Px, c / rig.land.W + .5 - other.Pz), Boatberth.WAY); var third = Berth(rig, out _); third.Posts = () => new List<double[]> { new[] { px, pz, .8 } }; if (third.Settle()) Assert.GreaterOrEqual(Hyp(third.Px - px, third.Pz - pz), .8 + Boatberth.KEEP - 1e-9);
            // the side with the name is turned to who looks at it
            var name = Ownboat.Boardmiddle(1); var at = s.Of(name[0], name[1], name[2]); var back = s.Of(-name[0], name[1], name[2]); double ex = s.Bx + 3 * Math.Sin(s.Side), ez = s.Bz + 3 * Math.Cos(s.Side); Assert.Less(Hyp(at[0] - ex, at[2] - ez), Hyp(back[0] - ex, back[2] - ez) - .2); Assert.That(at[1], Is.InRange(LandShape.WATER + .05, LandShape.WATER + .35), "over the water");
        }

        [Test]
        public void ItIsTheOneThatSailsAndTheSailIsChanged()
        {
            var rig = new SceneRig(); var s = Berth(rig, out var craft); bool away = false; s.Away = () => away; double t = 0; void Go(double secs) { for (double q = 0; q < secs; q += .05) { t += .05; s.Update(.05, t); } } Go(1); Assert.IsTrue(s.Here); Assert.AreEqual(1, s.Hull.N); Assert.AreEqual(1, s.Sail.N); Assert.AreEqual("own_boat_hull0", s.Hull.Mesh); Assert.IsFalse(s.Glow.On); s.Eve = () => 1; Go(.1); Assert.IsTrue(s.Glow.On && s.Flame.N == 1, "its lantern burns");
            away = true; Go(1); Assert.AreEqual(0, s.Hull.N); Assert.IsFalse(s.Here); s.Watched = true; Go(1); Assert.IsTrue(s.Here, "not while one looks at it"); s.Watched = away = false; Go(1); Assert.IsTrue(s.Here);
            bool ready = false; s.Ready = c => ready; craft.Hue = 4; craft.Hull = 2; Go(1); Assert.AreEqual("own_boat_hull2", s.Hull.Mesh); Assert.Less(s.Hoist, .15, "the old sail is down"); Assert.AreNotEqual(craft.Sailcloth, s.Cloth); ready = true; Go(.1); Assert.AreEqual(craft.Sailcloth, s.Cloth); Go(1); Assert.AreEqual(1, s.Hoist);
            // it does not leap about: the same place as long as nothing is built there
            double x = s.Px, z = s.Pz; Go(7); Assert.AreEqual(x, s.Px); Assert.AreEqual(z, s.Pz); var far = s.Quay; far.Done = false; if (!rig.sites.List.Exists(b => b != far && Array.IndexOf(Boatberth.KINDS, b.T) >= 0 && b.Done && !b.Ruin)) { Go(6); Assert.IsNull(s.Quay, "no pier, no boat"); Assert.AreEqual(0, s.Hull.N); } far.Done = true; Go(5); Assert.IsNotNull(s.Quay); Assert.IsTrue(s.Here);
        }

        [Test]
        public void TheNewcomersComeInIt()
        {
            var rig = new SceneRig(); rig.folk.Stock.Food = 0; var boat = new Landfall(rig.land, rig.lands, rig.sites, rig.folk) { Craft = new Ownboat { Hull = 3, Name = "Бриз" } }; rig.Wire(boat, 7); rig.folk.Ferried = boat.Expect; double t = 20; void Frame() { t += .05; rig.folk.Update(.05, t); boat.Update(.05, t); } void Comes() { rig.folk.HallSpot(1, out double x, out double z); var f = new Folk.Person { X = x, Z = z, Wait = 1 }; rig.folk.People.Add(f); Assert.IsTrue(rig.folk.Ferried(f)); }
            Comes(); for (int k = 0; k < 60; k++) Frame(); Assert.AreEqual(1, boat.Hull.N); Assert.AreEqual("own_ferry_hull", boat.Hull.Mesh, "not painted yet"); Assert.AreEqual("own_ferry_sail", boat.Sail.Mesh); StringAssert.StartsWith("К острову плывёт новый житель: ", boat.Message); boat.Craft.Dressed = true; Frame(); Assert.AreEqual("own_boat_hull3", boat.Hull.Mesh); Assert.AreEqual(Ownboat.BOOM, boat.Sail.Mesh); for (int k = 0; k < 3000 && boat.Boat != ""; k++) Frame();
            boat.Craft.Own = true; Comes(); for (int k = 0; k < 60; k++) Frame(); StringAssert.StartsWith("На лодке «Бриз» плывёт новый житель: ", boat.Message); foreach (string m in Enumerable.Range(0, Ownboat.SIDES.Length).Select(k => "own_boat_hull" + k).Concat(new[] { Ownboat.BOOM, "own_boat_rope", "own_toy_boat" })) CollectionAssert.Contains(Herds.Names, m);
        }
    }
}
