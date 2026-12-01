// Checks the archery target of step U59 against the running prototype: no archery in the evening; the place at 14,16
// (at the line, facing the target; one at a time); a round of four shots (turning, drawing the string, the shot), each
// arrow from the bow at a point of the straw within the archer's spread (or in the ground), flying .28 s, the walk to the
// target, the arrows pulled out one by one, the walk back; the next round; stopping at a round's start near the end; the
// first bullseye told; who holds the bow; where the bow lies when no one shoots.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class ArcheryTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; Archery ar;
        int toasts;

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
            works.Stock.Wood = 40; works.Stock.Food = 0;
            decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, sites) { Unseat = folk.Unseat };
            ar = new Archery(folk, land, lands);
            toasts = 0;
            ar.Toast += (msg, secs) => toasts++;
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void SitAt(Folk.Person f, int c) { folk.Resting[c] = (folk.Resting.TryGetValue(c, out int n) ? n : 0) + 1; f.RestC = c; folk.Sit(f); }

        [Test]
        public void TheArcheryTarget()
        {
            int c = Put(14, 16, Folk.T_ARCHERY);
            Assert.IsTrue(Folk.RestKind(Folk.T_ARCHERY));
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_ARCHERY));
            var f = folk.People[0];
            folk.Eve = () => .8;
            SitAt(f, c);
            Assert.IsFalse(f.Rest, "not in the evening");
            folk.Eve = null;
            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Arch);
            Assert.AreEqual(14.94, f.X, 1e-9); Assert.AreEqual(16.5, f.Z, 1e-9);
            Assert.AreEqual(System.Math.PI * 1.5, f.Rot, 1e-12, "facing the target");
            Assert.AreEqual(0.0, f.SitY, 1e-12);
            Assert.That(f.Wait, Is.InRange(18.0, 26.0));
            Assert.IsFalse(f.AStop); Assert.AreEqual(-1, f.Ac); Assert.AreEqual(-1, f.Ak);
            var g = folk.People[1];
            SitAt(g, c);
            Assert.IsFalse(g.Rest, "one at a time");

            // a round: turning to the target, drawing, the shot
            f.Wait = 100; f.Ph = .3;
            int n = 0;
            void Step() { ar.ArcFolk(f, .1, 0); n++; }
            Step();
            var S = ar.ArcS[c];
            Assert.AreEqual(System.Math.PI * 1.5 - .35 * System.Math.Sin(System.Math.PI / 3), f.Rot, 1e-9);
            Assert.IsTrue(f.Aw); Assert.IsFalse(f.AN); Assert.AreEqual(100.0, f.Wait, 1e-12);
            while (n < 7) Step();
            double e = .4 / .6;
            Assert.IsTrue(f.AN); Assert.AreEqual(.12 * e * e * (3 - 2 * e), f.Ad, 1e-9, "drawing the string");
            while (n < 11) Step();
            Assert.AreEqual(0, ar.Shots);
            Step();
            Assert.AreEqual(1, ar.Shots); Assert.AreEqual(1, S.Arrows.Count);
            Assert.AreEqual(-.06, f.RotX, 1e-12); Assert.IsFalse(f.AN);

            // the arrow: from .13 before the bow at the straw (or the ground), its tip .13 short of the mark
            var A = S.Arrows[0];
            double dx = A.X - A.X0, dy = A.Y - A.Y0, dz = A.Z - A.Z0, d = System.Math.Sqrt(dx * dx + dy * dy + dz * dz);
            double bx = A.X0 + dx / d * .13 - .04, by = A.Y0 + dy / d * .13 - .3, bz = A.Z0 + dz / d * .13 - .19;
            Assert.AreEqual(0.0, System.Math.Sqrt(bx * bx + by * by + bz * bz), 1e-9, "shot from the bow");
            double tx = A.X + dx / d * .13, ty = A.Y + dy / d * .13, tz = A.Z + dz / d * .13;
            double sk = .6 + .5 * ((.3 * 7.3) % 1);
            if (System.Math.Abs(tz + .33) < 1e-9) Assert.That(System.Math.Sqrt(tx * tx + (ty - .42) * (ty - .42)), Is.LessThanOrEqualTo(.2 * sk + 1e-9), "within the archer's spread");
            else { Assert.AreEqual(-.45, tz, 1e-9); Assert.AreEqual(.015, ty, 1e-9); Assert.That(System.Math.Abs(tx), Is.InRange(.25, .33)); }
            Assert.AreEqual(System.Math.Atan2(dx, dz), A.Yw, 1e-9);
            Assert.AreEqual(-System.Math.Atan2(dy, System.Math.Sqrt(dx * dx + dz * dz)), A.Pt, 1e-9);
            // it flies .28 s
            Archery.At(A, out double x, out double y, out double z);
            Assert.AreEqual(A.X0, x, 1e-12); Assert.AreEqual(A.Y0, y, 1e-12); Assert.AreEqual(A.Z0, z, 1e-12);
            ar.Update(.1);
            Assert.AreSame(f, S.Shooter, "the bow in the archer's hand");
            Assert.IsFalse(A.Hit);
            Archery.At(A, out x, out y, out z);
            e = .1 / .28;
            Assert.AreEqual(A.X0 + dx * e, x, 1e-12); Assert.AreEqual(A.Y0 + dy * e + System.Math.Sin(System.Math.PI * e) * .03, y, 1e-12); Assert.AreEqual(A.Z0 + dz * e, z, 1e-12);
            ar.Update(.2);
            Assert.IsTrue(A.Hit);
            Assert.IsNull(S.Shooter, "laid down while no one shoots this frame");
            Archery.At(A, out x, out y, out z);
            Assert.AreEqual(A.X, x, 1e-12); Assert.AreEqual(A.Y, y, 1e-12); Assert.AreEqual(A.Z, z, 1e-12);

            // four shots, then to the target and back
            while (n < 68) Step();
            Assert.AreEqual(4, ar.Shots); Assert.AreEqual(4, S.Arrows.Count);
            Assert.AreEqual(ar.Shots, ar.Miss + S.Arrows.Count(q => System.Math.Abs(q.Z + .13 * (q.Z - q.Z0) / System.Math.Sqrt((q.X - q.X0) * (q.X - q.X0) + (q.Y - q.Y0) * (q.Y - q.Y0) + (q.Z - q.Z0) * (q.Z - q.Z0)) + .33) < 1e-9));
            Assert.AreEqual(System.Math.Min(1, ar.Bulls), toasts, "the first bullseye is told");
            while (n < 73) Step();
            double v = f.AT % Archery.ARC_CYC;
            Assert.AreEqual(14.5 + .44 - .64 * (v - 6.8), f.X, 1e-9, "walking to the target"); Assert.AreEqual(16.5, f.Z, 1e-9);
            Assert.AreEqual(System.Math.Abs(System.Math.Sin(.3)) * .02, f.SitY, 1e-12);
            Assert.That(f.Wait, Is.GreaterThanOrEqualTo(3.0));
            while (n < 80) Step();
            Assert.AreEqual(14.3, f.X, 1e-9); Assert.AreEqual(.12, f.RotX, 1e-12);
            Assert.AreEqual(3, S.Arrows.Count, "pulled out one by one"); Assert.AreEqual(1, f.AP);
            while (n < 86) Step();
            Assert.AreEqual(1, S.Arrows.Count);
            while (n < 91) Step();
            Assert.AreEqual(0, S.Arrows.Count); Assert.AreEqual(4, ar.Pulled);
            while (n < 97) Step();
            v = f.AT % Archery.ARC_CYC;
            Assert.AreEqual(System.Math.PI / 2, f.Rot, 1e-12, "walking back"); Assert.AreEqual(14.5 - .2 + .64 * (v - 9.2), f.X, 1e-9);
            while (n < 103) Step();
            Assert.AreEqual(14.94, f.X, 1e-9); Assert.AreEqual(System.Math.PI * 1.5, f.Rot, 1e-12);
            while (n < 105) Step();
            Assert.AreEqual(1, f.Ac); Assert.AreEqual(0, f.AP, "a new round");

            // near the end: stops at the round's start
            f.Wait = 1.5;
            Step();
            Assert.IsTrue(f.AStop); Assert.AreEqual(1.0, f.Wait, 1e-12); Assert.IsFalse(f.Aw);
            ar.Update(.1);
            Assert.AreSame(f, S.Shooter);
            folk.EndRest(f);
            Assert.IsFalse(f.Arch);
            ar.Update(.1);
            Assert.IsNull(S.Shooter);

            // the bow by the target: decW58 at 14,16 applied to (.3, .21, .47) in the prototype
            decor.Local(c, .3, .21, .47, out x, out y, out z);
            Assert.AreEqual(14.87291151587221, x, 1e-6); Assert.AreEqual(1.4100000476837158, y, 1e-6); Assert.AreEqual(16.159730736962246, z, 1e-6);
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/archerymesh").bytes);
            CollectionAssert.AreEqual(new[] { "bow", "string", "arrow" }, list.Select(m => m.Type).ToArray());
            CollectionAssert.AreEqual(new[] { 396, 36, 144 }, list.Select(m => m.N).ToArray());
        }
    }
}
