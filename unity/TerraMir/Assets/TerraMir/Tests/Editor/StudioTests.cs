// Checks the easel and the greenhouse of step U61 against the running prototype: the easel's place at 14,16 (before the
// canvas, a little to the side; one at a time; not chosen late in the evening); a painting begun with the visit (spring
// while the seasons are off, the evening over the valley late in the day), filled over 40 s band by band, told by its
// name when done (the first always, then near the camera), kept unfinished and begun anew only when done; the brush;
// the canvas on the easel where the prototype's m53W and CANV_M put it. The greenhouse: in the aisle facing along it
// either way, walking up and down it, the first watering in the chronicle, the can's tipping and stream, the glass's
// evening glow.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class StudioTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; Easel ea; Greenhouse gh;
        double eve;
        readonly System.Collections.Generic.List<string> told = new System.Collections.Generic.List<string>();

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
            eve = 0;
            folk.Eve = () => eve;
            decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, sites) { Unseat = folk.Unseat };
            ea = new Easel(folk);
            gh = new Greenhouse(folk);
            told.Clear();
            ea.Toast += (msg, secs) => told.Add(msg);
        }

        int Put(int i, int j, int k) { int c = land.Idx(i, j); land.Obj[c] = (byte)k; land.ObjVersion++; return c; }

        void SitAt(Folk.Person f, int c) { folk.Resting[c] = (folk.Resting.TryGetValue(c, out int n) ? n : 0) + 1; f.RestC = c; folk.Sit(f); }

        [Test]
        public void TheEasel()
        {
            int c = Put(14, 16, Folk.T_EASEL);
            Assert.IsTrue(Folk.RestKind(Folk.T_EASEL));
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_EASEL));
            var f = folk.People[0];
            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Paint);
            // banLocal(c, -.12, .32) and the turn toward the canvas in the prototype (the easel stands at .45)
            Assert.AreEqual(.45, folk.DecRot(c), 1e-12); Assert.AreEqual(.45, decor.Rot(c), 1e-12);
            Assert.AreEqual(14.531135318633273, f.X, 1e-9); Assert.AreEqual(16.840338936846205, f.Z, 1e-9);
            Assert.AreEqual(3.1733683240105646, f.Rot, 1e-12);
            Assert.AreEqual(0.0, f.SitY, 1e-12);
            Assert.That(f.Wait, Is.InRange(14.0, 22.0));
            var q = ea.PaintS[c];
            Assert.AreEqual(0.0, q.P, 1e-12); Assert.AreEqual(0, q.K, "spring while the seasons are off");
            var g = folk.People[1];
            SitAt(g, c);
            Assert.IsFalse(g.Rest, "one at a time");

            // painting: swaying a little, a fortieth a second
            f.Wait = 100;
            folk.Update(.5, 1);
            Assert.AreEqual(.5 / 40, q.P, 1e-12);
            ea.PaintFolk(f, 1, 2);
            Assert.AreEqual(System.Math.Sin(2 * 1.3 + f.Ph) * .05, f.RotZ, 1e-12);
            Assert.AreEqual(1.5 / 40, q.P, 1e-12);
            for (int k = 0; k < 16; k++) ea.PaintFolk(f, 1, 2);
            Assert.AreEqual(.4375, q.P, 1e-9);
            // band by band: the meadow done, the hills under way, the sky and the sun not begun
            Assert.AreEqual(1.0, Easel.Band(q, 0), 1e-12);
            Assert.AreEqual((.4375 - .3) / .3, Easel.Band(q, 1), 1e-9);
            Assert.AreEqual(0.0, Easel.Band(q, 2), 1e-12); Assert.AreEqual(0.0, Easel.Band(q, 3), 1e-12);
            for (int k = 0; k < 21; k++) ea.PaintFolk(f, 1, 2);
            Assert.AreEqual(.9625, q.P, 1e-9);
            Assert.AreEqual(1.0, Easel.Band(q, 2), 1e-12); Assert.AreEqual(.625, Easel.Band(q, 3), 1e-9, "the sun last");
            Assert.AreEqual(0, ea.PaintN); Assert.AreEqual(0, told.Count);
            // done: told by its name, the first always
            ea.PaintFolk(f, 2, 2);
            Assert.AreEqual(1.0, q.P, 1e-12); Assert.AreEqual(1.0, Easel.Band(q, 3), 1e-12);
            Assert.AreEqual(1, ea.PaintN);
            CollectionAssert.AreEqual(new[] { "У мольберта готова картина «Весенний сад»" }, told);
            Assert.IsTrue(folk.ChronKeys.Contains("paint1"));
            ea.PaintFolk(f, 1, 3);
            Assert.AreEqual(1, ea.PaintN, "once");
            Assert.AreEqual(System.Math.Sin(3 * 1.3 + f.Ph) * .05, f.RotZ, 1e-12, "still at the easel");
            folk.EndRest(f);
            Assert.IsFalse(f.Paint); Assert.AreEqual(0.0, f.RotZ, 1e-12);

            // a new painting only when the last is done: late in the day, the evening over the valley
            eve = .6;
            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Paint, "the sit itself is not stopped by the evening");
            var q2 = ea.PaintS[c];
            Assert.AreNotSame(q, q2); Assert.AreEqual(0.0, q2.P, 1e-12); Assert.AreEqual(4, q2.K);
            f.Wait = 100;
            ea.PaintFolk(f, 20, 4);
            folk.EndRest(f);
            eve = 0;
            SitAt(f, c);
            Assert.AreSame(q2, ea.PaintS[c], "an unfinished painting is kept");
            Assert.AreEqual(.5, q2.P, 1e-12); Assert.AreEqual(4, q2.K);
            f.Wait = 100;
            ea.PaintFolk(f, 20, 4);
            Assert.AreEqual(2, ea.PaintN); Assert.AreEqual(1, told.Count, "not told far from the camera");
            folk.EndRest(f);
            SitAt(f, c);
            ea.NearCam = x => x == c;
            f.Wait = 100;
            ea.PaintFolk(f, 40, 5);
            Assert.AreEqual(3, ea.PaintN);
            Assert.AreEqual(Easel.Told(0), told.Last(), "told near the camera");
            Assert.AreEqual(5, Easel.PAINT_COL.Length); Assert.IsTrue(Easel.PAINT_COL.All(p => p.Length == 4));
            Assert.AreEqual(Easel.PAINT_COL.Length, Easel.PAINT_NAME.Length);

            // the brush in the painter's hand
            Assert.AreEqual(-.55 + System.Math.Sin(5 + .4) * .35 + .25, Easel.BrushA(1, .4), 1e-12);
            Assert.AreEqual(-.55 + System.Math.Sin(10) * .35, Easel.BrushA(2, 0), 1e-12);

            // the canvas: m53W at 14,16 times CANV_M, as the view composes it, carrying points of the bands where the
            // prototype has them (the sun's (.1, .215, .004) and the sky's (0, .115, 0))
            decor.Pose(c, out double x, out double y, out double z, out double rot);
            var cv = Matrix4x4.TRS(new Vector3((float)x, (float)y, (float)-z), Quaternion.AngleAxis((float)(-rot * Mathf.Rad2Deg), Vector3.up), Vector3.one)
                   * Matrix4x4.Translate(new Vector3(0, .52f, -.055f)) * Matrix4x4.Rotate(Quaternion.AngleAxis((float)(.12 * Mathf.Rad2Deg), Vector3.right))
                   * Matrix4x4.Translate(new Vector3(0, -.138f, -.009f));
            var sun = cv.MultiplyPoint3x4(new Vector3(.1f, .215f, -.004f));
            Assert.AreEqual(14.518483775802835, sun.x, 1e-4); Assert.AreEqual(1.7980025713392194, sun.y, 1e-4); Assert.AreEqual(-16.469080228468954, sun.z, 1e-4);
            var sky = cv.MultiplyPoint3x4(new Vector3(0, .115f, 0));
            Assert.AreEqual(14.431918783831616, sky.x, 1e-4); Assert.AreEqual(1.6982428589246772, sky.y, 1e-4); Assert.AreEqual(-16.51978034625965, sky.z, 1e-4);
        }

        [Test]
        public void NoEaselLateInTheEvening()
        {
            int c = Put(17, 12, Folk.T_EASEL);
            foreach (int x in folk.FireCells().ToArray()) land.Obj[x] = 0;   // no evening fire to go to instead
            land.ObjVersion++;
            var f = folk.People[0]; f.X = 15.5; f.Z = 12.5; f.State = "idle";
            eve = .8;
            Assert.IsFalse(folk.SeekRest(f), "not late in the evening");
            eve = .79;
            Assert.IsTrue(folk.SeekRest(f));
            Assert.AreEqual(c, f.RestC);
        }

        [Test]
        public void TheGreenhouse()
        {
            int c = Put(14, 16, Folk.T_GREENHOUSE);
            Assert.IsTrue(Folk.RestKind(Folk.T_GREENHOUSE));
            CollectionAssert.AreEqual(new[] { c }, folk.CellsOf(Folk.T_GREENHOUSE));
            var f = folk.People[0];
            eve = .9;
            SitAt(f, c);
            Assert.IsTrue(f.Rest && f.Gh, "in the evening too");
            Assert.AreEqual(14.5, f.X, 1e-9); Assert.AreEqual(16.5, f.Z, 1e-9);
            Assert.AreEqual(System.Math.PI / 2, System.Math.Abs(f.GhR - System.Math.PI / 2), 1e-12, "along the aisle, either way");
            Assert.AreEqual(f.GhR, f.Rot, 1e-12);
            Assert.AreEqual(.08, f.SitY, 1e-12);
            Assert.That(f.Wait, Is.InRange(10.0, 16.0));
            var g = folk.People[1];
            SitAt(g, c);
            Assert.IsFalse(g.Rest, "one at a time");

            // up and down the aisle
            f.Wait = 100;
            double t = (System.Math.PI / 2 - f.Ph) / .35;
            gh.GhFolk(f, 1, t);
            Assert.AreEqual(14.67, f.X, 1e-9, "banLocal(c, 0, .17) in the prototype"); Assert.AreEqual(16.5, f.Z, 1e-9);
            Assert.AreEqual(f.GhR, f.Rot, 1e-12);
            gh.GhFolk(f, 1, 2);
            Assert.AreEqual(14.5 + System.Math.Sin(2 * .35 + f.Ph) * .17, f.X, 1e-9); Assert.AreEqual(16.5, f.Z, 1e-9);
            folk.Update(.5, 3);
            Assert.AreEqual(14.5 + System.Math.Sin(3 * .35 + f.Ph) * .17, f.X, 1e-9);
            Assert.AreEqual(2.5, gh.GhWater, 1e-12);
            gh.GhFolk(f, 1.5, 3);
            Assert.AreEqual(4.0, gh.GhWater, 1e-12);
            Assert.IsFalse(folk.ChronKeys.Contains("gh1"));
            gh.GhFolk(f, .1, 3);
            Assert.IsTrue(folk.ChronKeys.Contains("gh1"), "the first watering");
            folk.EndRest(f);
            Assert.IsFalse(f.Gh);

            // the can tipped now and then, the water running past .45
            Assert.AreEqual(.75, Greenhouse.Pour(0, System.Math.PI / 2), 1e-12);
            Assert.AreEqual(0.0, Greenhouse.Pour(0, -System.Math.PI / 2), 1e-12);
            Assert.AreEqual(System.Math.Sin(1.4 + .3) * .75, Greenhouse.Pour(1, .3), 1e-12);
            Assert.AreEqual(1.0, Greenhouse.Stream(.75), 1e-12);
            Assert.AreEqual(.2, Greenhouse.Stream(.5), 1e-12);
            // the glass glows warm in the evening
            Greenhouse.Glow(.5, out double r, out double gg, out double bb);
            Assert.AreEqual(.275, r, 1e-12); Assert.AreEqual(.21, gg, 1e-12); Assert.AreEqual(.08, bb, 1e-12);
            Greenhouse.Glow(0, out r, out gg, out bb);
            Assert.AreEqual(0.0, r + gg + bb, 1e-12);
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/studiomesh").bytes);
            CollectionAssert.AreEqual(new[] { "band0", "band1", "band2", "band3", "brush", "palette", "glass", "can", "stream" }, list.Select(m => m.Type).ToArray());
            CollectionAssert.AreEqual(new[] { 36, 420, 36, 30, 72, 360, 222, 348, 36 }, list.Select(m => m.N).ToArray());
        }
    }
}
