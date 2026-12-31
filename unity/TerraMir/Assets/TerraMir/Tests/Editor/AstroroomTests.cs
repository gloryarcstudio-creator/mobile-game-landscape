// The observatory cut open (step U1217): the rooms stay within the drum and the dome and behind the cut, the dome is open where the telescope looks out, everybody goes to the deck by the stair, one at a time, somebody is at the telescope in the evening,
// and the planets run as long as their spring is wound.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class AstroroomTests
    {
        static Sculpt Fresh(out List<double> pos, out List<double> nor, out List<double> col, out List<int> tri) { pos = new List<double>(); nor = new List<double>(); col = new List<double>(); tri = new List<int>(); return new Sculpt(pos, nor, col, tri); }

        [Test]
        public void AllOfItLiesBehindTheCutAndUnderTheDome()
        {
            var p = Rooms.Starry(); Assert.IsTrue(p.Stars && p.Tower && !p.Mill && !p.Lived && !p.Round); int all = 0;
            var parts = new List<(string, Action<Sculpt>)> { ("walls", m => Herds.Astrowalls(m, p)), ("floors", m => Herds.Astrofloors(m, p)), ("things", m => Herds.Astrothings(m, p)), ("vault", Herds.Astrovault), ("tube", Herds.Skytube), ("globe", Herds.Starball), ("bob", Herds.Starbob) }; for (int k = 0; k < Rooms.ORBITS.Length; k++) { int n = k; parts.Add(("planet " + k, m => Herds.Planetarm(m, n))); }
            foreach (var (name, make) in parts)
            {
                make(Fresh(out var pos, out var nor, out var col, out var tri)); Assert.Greater(tri.Count, 0, name); all += tri.Count / 3; Assert.IsTrue(pos.Concat(nor).All(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4), name); int n = pos.Count / 3; Assert.IsTrue(tri.TrueForAll(q => q >= 0 && q < n), name);
                if (name == "walls" || name == "floors" || name == "things" || name == "vault") for (int k = 0; k < pos.Count; k += 3)
                    {
                        double u = pos[k], y = pos[k + 1], w = pos[k + 2], r = TerraMath.JsHypot(u, w); Assert.GreaterOrEqual(y, -.03, name); Assert.LessOrEqual(y, Rooms.SKYDOME + .62, name); if (y > .32) Assert.LessOrEqual(w, Rooms.SKYCUT + .012, $"{name} before the cut at {y:F3}");
                        if (y < Rooms.SKYDOME - .02) Assert.LessOrEqual(r, Rooms.Skyskin(y) + (y < .05 ? .03 : .012), $"{name} through the wall at {y:F3}"); if (y > Rooms.SKYDOME + .02) Assert.LessOrEqual(Math.Sqrt(r * r + (y - Rooms.SKYDOME) * (y - Rooms.SKYDOME)), .613, name + " through the dome");
                    }
                if (name.StartsWith("planet")) for (int k = 0; k < pos.Count; k += 3) Assert.Less(TerraMath.JsHypot(pos[k], pos[k + 2]), .172, "a person stands beside it");
            }
            Assert.Less(all, 110000);
        }

        // the telescope goes through the slit and not through the painted sky
        [Test]
        public void TheDomeIsOpenBeforeTheTelescope()
        {
            Herds.Astrovault(Fresh(out var pos, out _, out _, out _)); for (double t = -.4; t < .5; t += .02) { var q = Rooms.Tubeat(t); for (int k = 0; k < pos.Count; k += 3) { double x = pos[k] - q[0], y = pos[k + 1] - q[1], z = pos[k + 2] - q[2]; Assert.Greater(x * x + y * y + z * z, .06 * .06, "paint in the tube at " + t); } }
            var eye = Rooms.Tubeat(Rooms.EYE); Assert.AreEqual(.39, eye[1] - Rooms.SKYUP, .03, "as high as the eyes of whoever stands on the deck"); Assert.Greater(eye[0], Rooms.DECKEDGE);
        }

        static HouseLife Open(int grown, int children, out List<object> here, int seed = 1217, bool night = false)
        {
            var life = new HouseLife(Rooms.Starry(), seed) { Night = night }; here = new List<object>(); for (int k = 0; k < grown; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } for (int k = 0; k < children; k++) { var h = new Kids.Kid { K = k, Ok = true }; here.Add(h); life.Enter(null, h, k, true); } return life;
        }

        [Test]
        public void TheyWorkBelowAndOnTheDeck()
        {
            double step = 0; var did = new HashSet<string>(); int gazed = 0, dark = 0, grips = 0; foreach (int seed in new[] { 1, 2 })
            {
                bool night = seed == 2; var life = Open(night ? 2 : 3, night ? 0 : 1, out var here, seed, night); Assert.IsNotNull(life.Sky); Assert.IsNull(life.Works); Assert.IsNull(life.Mill); Assert.AreEqual("спит под телескопом", life.Cat.Does); double ran = 0, least = 1;
                for (int k = 0; k < 30 * 900; k++)
                {
                    var was = life.List.Select(o => (o, o.U, o.W, o.Lift)).ToList(); life.Clock = k / 30.0; life.Update(1 / 30.0, here.Contains); Assert.AreEqual(here.Count, life.List.Count); var s = life.Sky; Assert.That(s.Spring, Is.InRange(0, 1)); Assert.GreaterOrEqual(s.Ran, ran); ran = s.Ran; least = Math.Min(least, s.Spring); int stair = 0; if (night) { dark++; if (life.List.Exists(o => o.Settled && o.Place == "gaze")) gazed++; }
                    foreach (var (o, u, w, y) in was)
                    {
                        step = Math.Max(step, Math.Sqrt((o.U - u) * (o.U - u) + (o.W - w) * (o.W - w) + (o.Lift - y) * (o.Lift - y))); if (o.Settled) did.Add(o.Does); double foot = o.Foot, r = TerraMath.JsHypot(o.U, o.W); Assert.Less(r, Rooms.Skywall(foot) - .05, o.Does + " in the wall");
                        if (foot > .04 && foot < Rooms.SKYUP - .04) { stair++; Assert.AreEqual(Rooms.RUNGW, o.W, Rooms.RUNGHALF, "on the steps"); } else if (foot > Rooms.SKYUP - .002) { Assert.Less(o.W, Rooms.SKYCUT, "before the cut"); Assert.Greater(o.U, Rooms.DECKEDGE - .04, "over the edge: " + o.Does); } else if (foot < .02) { Assert.Greater(TerraMath.JsHypot(o.U - Rooms.PIER[0], o.W - Rooms.PIER[1]), .115, "in the pier: " + o.Does); if (!o.Child) Assert.IsFalse(o.U > Rooms.DECKEDGE - .02 && o.W < .1, "under the deck: " + o.Does); }
                        if (life.Grasp(o, k / 30.0, out var a, out var b)) { grips++; foreach (var q in new[] { a, b }) { double reach = Math.Sqrt(q.X * q.X + q.Z * q.Z + (q.Y - .268) * (q.Y - .268)); if (!o.Child) Assert.Less(reach, .300, o.Does); Assert.Greater(q.Z, -.02, o.Does); } }
                    }
                    Assert.LessOrEqual(stair, 1, "one at a time"); foreach (var o in life.List) foreach (var q in life.List) if (q != o && q.Settled && o.Settled) Assert.Greater(TerraMath.JsHypot(o.U - q.U, o.W - q.W) + Math.Abs(o.Foot - q.Foot), .12, o.Does + " and " + q.Does);
                }
                Assert.Greater(ran, 200, "the planets run"); Assert.Less(least, .62);
            }
            Assert.Less(step, .06, "nobody leaps"); Assert.Greater(gazed, dark * .35, "somebody looks at the stars"); Assert.Greater(grips, 1000); foreach (var s in new[] { "записывает наблюдения", "чертит карту звёздного неба", "заводит модель планет", "смотрит, как бегут планеты", "крутит звёздный глобус", "читает про созвездия", "любуется кольцами Сатурна", "считает пятна на Солнце" }) CollectionAssert.Contains(did, s);
        }

        [Test]
        public void WhoIsCalledAwayComesDownFirst()
        {
            var life = Open(3, 1, out var here); for (int n = 0; n < 30 * 25; n++) life.Update(1 / 30.0, here.Contains); here.Clear(); life.Update(1 / 30.0, here.Contains); Assert.IsTrue(life.List.TrueForAll(o => o.Does == "выходит из обсерватории")); double last = 0; while (life.List.Count > 0 && last < 60) { life.Update(1 / 30.0, here.Contains); last += 1 / 30.0; foreach (var o in life.List) if (TerraMath.JsHypot(o.U, o.W) > .56) Assert.Less(o.Lift, .01, "out of the door"); } Assert.Less(last, 40);
        }

        [Test]
        public void TheLidsOfThePagesDrumAreTakenAway()
        {
            var xyz = new List<float>(); void Tri(params double[] v) { foreach (double q in v) xyz.Add((float)q); } Tri(0, 1.02, 0, .5, 1.02, .2, .2, 1.02, .5); Tri(0, 1.075, 0, .6, 1.075, .2, .2, 1.075, .6); Tri(.6, 1.0, 0, .6, 1.07, 0, .55, 1.0, .2); Tri(0, .14, 0, .5, .14, .2, .2, .14, .5); Tri(.62, 1.075, .1, .66, 1.075, .1, .62, 1.075, .2);
            CollectionAssert.AreEqual(new[] { true, true, false, false, false }, Rooms.Posts(xyz.ToArray(), Enumerable.Range(0, 15).ToArray(), Rooms.Starry(), .05));
        }

        [Test]
        public void ItIsQuietButForTheClock()
        {
            var life = Open(3, 1, out var here, 3); var h = new Homely { Tone = (f, d, v, t, to, w) => { }, Rustle = (f, to, d, v, q) => { } }; for (int n = 0; n < 30 * 400; n++) { life.Clock = n / 30.0; int before = h.Ratchets; life.Update(1 / 30.0, here.Contains); h.Update(1 / 30.0, life); if (!life.Sky.Winds) Assert.AreEqual(before, h.Ratchets); Assert.Less(life.Words().Length, 150, life.Words()); }
            Assert.That(h.Ticks, Is.InRange(395, 402)); Assert.Greater(h.Ratchets, 15); Assert.Greater(h.Pens, 60); Assert.AreEqual(0, h.Crackles, "no stove"); Assert.AreEqual(0, h.Rumbles); Assert.AreEqual("Заглянуть в обсерваторию", Peeks.Line("obs")); Assert.AreEqual(3, Rooms.SKYSIGHTS.Length);
        }
    }
}
