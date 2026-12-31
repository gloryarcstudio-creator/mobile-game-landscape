// The great windmill cut open (step U1216): the rooms stay within the tower and behind the cut, the floor is open over the stair and under the hoist, the wheels fit into one another, and what is hoisted is poured, ground and tied up in sacks.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class GristroomTests
    {
        static Sculpt Fresh(out List<double> pos, out List<double> nor, out List<double> col, out List<int> tri) { pos = new List<double>(); nor = new List<double>(); col = new List<double>(); tri = new List<int>(); return new Sculpt(pos, nor, col, tri); }

        [Test]
        public void AllOfItLiesBehindTheCutAndWithinTheTower()
        {
            foreach (double turn in new[] { -.61, -.26, -1.13 })
            {
                var p = Rooms.Grist(turn); Assert.IsTrue(p.Mill && p.Tower && !p.Lived && !p.Round && !p.Plays); Assert.AreEqual(-turn, p.Gate, 1e-12); int all = 0;
                foreach (var (name, make) in new (string, Action<Sculpt>)[] { ("walls", m => Herds.Gristwalls(m, p)), ("floors", m => Herds.Gristfloors(m, p)), ("things", m => Herds.Gristthings(m, p)), ("upright", Herds.Uprightshaft), ("stone", Herds.Runnerstone), ("shaft", Herds.Sailshaft), ("cap", Herds.Capinside), ("meal", Herds.Mealsack), ("grain", Herds.Grainsack), ("fill", Herds.Fillsack), ("hopper", Herds.Hoppergrain), ("fall", Herds.Flourfall), ("line", Herds.Hoistline), ("hook", Herds.Hoisthook), ("sieve", Herds.Floursieve), ("pick", Herds.Millpick) })
                {
                    make(Fresh(out var pos, out var nor, out var col, out var tri)); Assert.Greater(tri.Count, 0, name); all += tri.Count / 3; Assert.IsTrue(pos.Concat(nor).All(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4), name); int n = pos.Count / 3; Assert.IsTrue(tri.TrueForAll(q => q >= 0 && q < n), name);
                    if (name == "walls" || name == "floors" || name == "things") for (int k = 0; k < pos.Count; k += 3)
                        {
                            double u = pos[k], y = pos[k + 1], w = pos[k + 2]; Assert.GreaterOrEqual(y, -.03, name); Assert.LessOrEqual(y, name == "things" ? Rooms.HUBY : Rooms.MILLEAVES + .05, name); if (y > .06) Assert.LessOrEqual(w, Rooms.MILLCUT + .035, $"{name} before the cut at {y:F3}");
                            double far = 0; for (int s = 0; s < 8; s++) { double f = s * Math.PI / 4 - turn; far = Math.Max(far, u * Math.Sin(f) + w * Math.Cos(f)); } Assert.LessOrEqual(far, Rooms.Gristskin(y) + .025, $"{name} through the wall at {y:F3}");
                        }
                }
                Assert.Less(all, 110000);
            }
        }

        // the wheels mesh: the radii of a pair come together at the distance of their shafts, and their cogs are as wide as their gaps
        [Test]
        public void TheWheelsFitIntoOneAnother()
        {
            Assert.AreEqual(Rooms.BRAKER / Rooms.BRAKE, Rooms.WALLOWR / Rooms.STAVES, 1e-4); Assert.AreEqual(Rooms.SPURR / Rooms.SPUR, Rooms.PINIONR / Rooms.PINION, 1e-4); Assert.AreEqual(Rooms.SPURR + Rooms.PINIONR, TerraMath.JsHypot(Rooms.STONES[0], Rooms.STONES[1]), .002); Assert.Greater((double)Rooms.BRAKE / Rooms.STAVES * Rooms.SPUR / Rooms.PINION, 5);
        }

        static bool Under(List<double> pos, List<int> tri, double u, double w, double y0, double y1)
        {
            for (int t = 0; t < tri.Count; t += 3)
            {
                int a = tri[t] * 3, b = tri[t + 1] * 3, c = tri[t + 2] * 3; if (Math.Abs(pos[a + 1] - pos[b + 1]) > .002 || Math.Abs(pos[a + 1] - pos[c + 1]) > .002 || pos[a + 1] < y0 || pos[a + 1] > y1) continue;
                double S(int i, int j) => (pos[j] - pos[i]) * (w - pos[i + 2]) - (pos[j + 2] - pos[i + 2]) * (u - pos[i]); double s0 = S(a, b), s1 = S(b, c), s2 = S(c, a); if (s0 >= 0 && s1 >= 0 && s2 >= 0 || s0 <= 0 && s1 <= 0 && s2 <= 0) return true;
            }
            return false;
        }

        [Test]
        public void TheFloorIsOpenOverTheStairAndUnderTheHoist()
        {
            var p = Rooms.Grist(-.61); Herds.Gristfloors(Fresh(out var pos, out _, out _, out var tri), p); double up = Rooms.MILLUP; foreach (var s in new HouseLife(p, 5).Spots) Assert.IsTrue(Under(pos, tri, s.FromU + .0013, s.FromW + .0017, s.Base - .006, s.Base + .006), s.Does);
            Assert.IsFalse(Under(pos, tri, Rooms.HOIST[0], Rooms.HOIST[1], up - .04, up + .01), "the sack goes through the hatch"); for (int k = 0; k < Rooms.FLIGHT; k++) { var q = Rooms.Stairat(k); Assert.IsTrue(Under(pos, tri, q[0] + .001, q[2] + .001, q[1] - .006, q[1] + .006), "step " + k); if (q[1] > up - .54 && q[1] < up - .02) Assert.IsFalse(Under(pos, tri, q[0], q[2], up - .04, up + .01), "a head over step " + k); }
        }

        static HouseLife Open(int grown, int children, double turn, out List<object> here, int seed = 1216)
        {
            var life = new HouseLife(Rooms.Grist(turn), seed); here = new List<object>(); for (int k = 0; k < grown; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } for (int k = 0; k < children; k++) { var h = new Kids.Kid { K = k, Ok = true }; here.Add(h); life.Enter(null, h, k, true); } return life;
        }

        [Test]
        public void GrainGoesUpAndFlourComesDown()
        {
            double step = 0; var did = new HashSet<string>(); int hoisted = 0, poured = 0, tied = 0, grips = 0, still = 0, n = 0; foreach (int seed in new[] { 1, 2 })
            {
                var life = Open(3, 1, seed == 1 ? -.61 : -.26, out var here, seed); Assert.IsNotNull(life.Mill); Assert.IsNull(life.Works); Assert.AreEqual("спит на мешках", life.Cat.Does); int above = life.Mill.Above, full = life.Mill.Full; bool pours = false;
                for (int k = 0; k < 30 * 900; k++, n++)
                {
                    var was = life.List.Select(o => (o, o.U, o.W, o.Lift)).ToList(); life.Update(1 / 30.0, here.Contains); Assert.AreEqual(4, life.List.Count); var m = life.Mill; if (m.Above > above) hoisted++; above = m.Above; if (m.Full != full) tied++; full = m.Full; if (m.Pours && !pours) poured++; pours = m.Pours; if (!m.Grinds) still++;
                    Assert.That(m.Grain, Is.InRange(0, 1)); Assert.That(m.Meal, Is.InRange(0, 1)); Assert.That(m.Height, Is.InRange(0, 1)); Assert.That(m.Above, Is.InRange(0, Rooms.GRAINSACKS.Length)); Assert.That(m.Full, Is.InRange(0, Rooms.FULLSACKS.Length)); int stair = 0;
                    foreach (var (o, u, w, y) in was)
                    {
                        step = Math.Max(step, Math.Sqrt((o.U - u) * (o.U - u) + (o.W - w) * (o.W - w) + (o.Lift - y) * (o.Lift - y))); if (o.Settled) did.Add(o.Does); double foot = o.Foot; for (int s = 0; s < 8; s++) { double f = s * Math.PI / 4 + life.P.Gate; Assert.Less(o.U * Math.Sin(f) + o.W * Math.Cos(f), Rooms.Gristwall(foot), o.Does + " in the wall"); }
                        if (foot > .06 && foot < Rooms.MILLUP - .06) { stair++; Assert.AreEqual(Rooms.FLIGHTW, o.W, Rooms.FLIGHTHALF, "on the steps"); } else if (foot > .4) { Assert.Less(o.W, Rooms.MILLCUT, "before the cut"); Assert.IsFalse(o.U > Rooms.HATCH0 + .01 && o.U < Rooms.HATCH1 - .01 && o.W > Rooms.HATCHW + .01, "over the hatch: " + o.Does); Assert.Greater(TerraMath.JsHypot(o.U - Rooms.STONES[0], o.W - Rooms.STONES[1]), .165, "in the stones: " + o.Does); }
                        if (life.Grasp(o, k / 30.0, out var r, out var l)) { grips++; foreach (var q in new[] { r, l }) { double reach = Math.Sqrt(q.X * q.X + q.Z * q.Z + (q.Y - .268) * (q.Y - .268)); if (!o.Child) Assert.Less(reach, .285, o.Does); Assert.Greater(q.Z, -.02, o.Does); } }
                    }
                    Assert.LessOrEqual(stair, 1, "one at a time"); foreach (var o in life.List) foreach (var q in life.List) if (q != o && q.Settled && o.Settled) Assert.Greater(TerraMath.JsHypot(o.U - q.U, o.W - q.W) + Math.Abs(o.Foot - q.Foot), .12, o.Does + " and " + q.Does);
                }
            }
            Assert.Less(step, .06, "nobody leaps"); Assert.Greater(hoisted, 6); Assert.Greater(poured, 6); Assert.Greater(tied, 6); Assert.Less(still, n * .35, "the stones have grain"); Assert.Greater(grips, 1000);
            foreach (var s in new[] { "поднимает мешок с зерном", "цепляет мешок на крюк", "набирает муку в мешок", "завязывает мешок", "просеивает муку", "засыпает зерно", "следит за жерновами", "насекает жёрнов", "сидит на ступеньках", "рисует пальцем на муке" }) CollectionAssert.Contains(did, s);
        }

        [Test]
        public void WhoIsCalledAwayComesDownFirst()
        {
            var life = Open(3, 1, -.61, out var here); for (int n = 0; n < 30 * 25; n++) life.Update(1 / 30.0, here.Contains); here.Clear(); life.Update(1 / 30.0, here.Contains); Assert.IsTrue(life.List.TrueForAll(o => o.Does == "выходит из мельницы")); double last = 0; while (life.List.Count > 0 && last < 60) { life.Update(1 / 30.0, here.Contains); last += 1 / 30.0; foreach (var o in life.List) if (TerraMath.JsHypot(o.U, o.W) > .62) Assert.Less(o.Lift, .01, "out of the door"); } Assert.Less(last, 40);
        }

        [Test]
        public void TheStonesAreHeard()
        {
            var life = Open(3, 0, -.61, out var here, 3); var h = new Homely { Tone = (f, d, v, t, to, w) => { }, Rustle = (f, to, d, v, q) => { } }; for (int n = 0; n < 30 * 400; n++) { life.Clock = n / 30.0; int before = h.Rumbles; life.Update(1 / 30.0, here.Contains); h.Update(1 / 30.0, life); if (!life.Mill.Grinds) Assert.AreEqual(before, h.Rumbles); }
            Assert.Greater(h.Rumbles, 150); Assert.Greater(h.Cogs, 900); Assert.Greater(h.Creaks, 20); Assert.Greater(h.Pours, 10); Assert.Greater(h.Picks + h.Sieves, 20); Assert.AreEqual(0, h.Crackles, "no fire among the flour"); Assert.AreEqual(0, h.Ticks);
        }

        [Test]
        public void TheCardIsShortEnough()
        {
            var life = Open(3, 1, -.61, out var here); for (int n = 0; n < 30 * 300; n++) { life.Update(1 / 30.0, here.Contains); Assert.Less(life.Words().Length, 150, life.Words()); StringAssert.DoesNotContain("маяк", life.Words()); } Assert.AreEqual(3, Rooms.MILLSIGHTS.Length); Assert.AreEqual("Заглянуть в ветряную мельницу", Peeks.Line("windmill"));
        }

        // while one looks in the cap turns to where the sails are seen, afterwards into the wind again
        [Test]
        public void TheCapTurnsForWhoeverLooksIn()
        {
            var rig = new SceneRig(); rig.sites.AddStart("windmill", 3, 3, false); var mill = new Windmill(rig.land, rig.lands, rig.sites) { Wind = new Wind() }; Assert.IsNotNull(mill.Update(.1)); double into = mill.Yaw; mill.Faces = into + 1.5; for (int k = 0; k < 200; k++) mill.Update(.05); Assert.AreEqual(1.5, mill.Yaw - into, .02); mill.Faces = double.NaN; for (int k = 0; k < 800; k++) mill.Update(.05); Assert.AreEqual(into, mill.Yaw, .05);
        }
    }
}
