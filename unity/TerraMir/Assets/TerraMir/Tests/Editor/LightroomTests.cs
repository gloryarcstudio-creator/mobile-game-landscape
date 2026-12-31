// The lighthouse cut open (step U1195): both rooms and the stair stay within the tower and behind the cut, the floor is open over the steps, everybody goes up and down by the stair, one at a time, and the clockwork does not stop.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class LightroomTests
    {
        static Sculpt Fresh(out List<double> pos, out List<double> nor, out List<double> col, out List<int> tri) { pos = new List<double>(); nor = new List<double>(); col = new List<double>(); tri = new List<int>(); return new Sculpt(pos, nor, col, tri); }
        static double Angle(double u, double w) { double a = Math.Atan2(u, w) * 180 / Math.PI; return a < 0 ? a + 360 : a; }

        [Test]
        public void AllOfItLiesBehindTheCutAndWithinTheTower()
        {
            foreach (double turn in new[] { 0, .8, -1.04 })
            {
                var p = Rooms.Tower(turn); Assert.IsTrue(p.Tower && !p.Lived && !p.Round && !p.Class && !p.Plays); Assert.AreEqual(-turn, p.Gate); int all = 0;
                foreach (var (name, make) in new (string, Action<Sculpt>)[] { ("walls", m => Herds.Lightwalls(m, p)), ("floors", m => Herds.Lightfloors(m, p)), ("things", m => Herds.Lightthings(m, p)), ("lens", Herds.Lightlens), ("crank", Herds.Lightcrank), ("weight", Herds.Lightweight), ("line", Herds.Lightline), ("plait", Herds.Lightplait) })
                {
                    make(Fresh(out var pos, out var nor, out var col, out var tri)); Assert.Greater(tri.Count, 0, name); all += tri.Count / 3; Assert.IsTrue(pos.Concat(nor).All(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4), name); int n = pos.Count / 3; Assert.IsTrue(tri.TrueForAll(q => q >= 0 && q < n), name);
                    if (name == "walls" || name == "floors" || name == "things") for (int k = 0; k < pos.Count; k += 3)
                        {
                            double u = pos[k], y = pos[k + 1], w = pos[k + 2], r = TerraMath.JsHypot(u, w); Assert.GreaterOrEqual(y, -.012, name); Assert.LessOrEqual(y, Rooms.LIGHTTIP, name); if (y > .06 && name != "things") Assert.LessOrEqual(w, Rooms.LIGHTCUT + .012, name + " before the cut at " + y); if (y > .40) Assert.LessOrEqual(w, Rooms.LIGHTCUT + .012, name + " before the cut at " + y);
                            if (y < Rooms.LIGHTDECK - .005) Assert.LessOrEqual(r, Rooms.Lightskin(y) + (y < .05 ? .03 : .004), $"{name} through the wall at {y:F3}, {Angle(u, w):F0} degrees");
                        }
                    if (name == "lens") for (int k = 0; k < pos.Count; k += 3) { Assert.Less(TerraMath.JsHypot(pos[k], pos[k + 2]), Rooms.LIGHTCUT, "it turns free of the cut and of the panes"); Assert.Less(pos[k + 1], Rooms.LIGHTEAVES - Rooms.LIGHTTOP); }
                }
                Assert.Less(all, 110000);
            }
        }

        // over the steps the upper floor is open, where they stand it carries them
        [Test]
        public void TheFloorIsOpenOverTheStair()
        {
            Herds.Lightfloors(Fresh(out var pos, out _, out _, out var tri), Rooms.Tower(0));
            bool Under(double u, double w, double y0, double y1)
            {
                for (int t = 0; t < tri.Count; t += 3)
                {
                    int a = tri[t] * 3, b = tri[t + 1] * 3, c = tri[t + 2] * 3; if (Math.Abs(pos[a + 1] - pos[b + 1]) > .002 || Math.Abs(pos[a + 1] - pos[c + 1]) > .002 || pos[a + 1] < y0 || pos[a + 1] > y1) continue;
                    double S(int i, int j) => (pos[j] - pos[i]) * (w - pos[i + 2]) - (pos[j + 2] - pos[i + 2]) * (u - pos[i]); double s0 = S(a, b), s1 = S(b, c), s2 = S(c, a); if (s0 >= 0 && s1 >= 0 && s2 >= 0 || s0 <= 0 && s1 <= 0 && s2 <= 0) return true;
                }
                return false;
            }
            var life = new HouseLife(Rooms.Tower(0), 5); foreach (var s in life.Spots) Assert.IsTrue(Under(s.FromU + .0013, s.FromW + .0017, s.Base - .004, s.Base + .006), s.Does); int open = 0;
            for (double a = 145; a < 262; a += 6) { double u = .262 * Math.Sin(a * Math.PI / 180), w = .262 * Math.Cos(a * Math.PI / 180); Assert.IsTrue(Under(u, w, .1, .8), "a step at " + a); if (a < 250) { Assert.IsFalse(Under(u, w, Rooms.LIGHTUP - .001, Rooms.LIGHTUP + .001), "no floor over " + a); open++; } } Assert.Greater(open, 10);
        }

        static HouseLife Open(int grown, int children, double turn, out List<object> here, int seed = 1195)
        {
            var life = new HouseLife(Rooms.Tower(turn), seed); here = new List<object>(); for (int k = 0; k < grown; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } for (int k = 0; k < children; k++) { var h = new Kids.Kid { K = k, Ok = true }; here.Add(h); life.Enter(null, h, k, true); } return life;
        }

        [Test]
        public void TheyGoUpAndDownByTheStair()
        {
            double step = 0; var did = new HashSet<string>(); int up = 0, aloft = 0, n = 0; foreach (int seed in new[] { 1, 2 })
            {
                var life = Open(3, 1, seed == 1 ? .5 : -.7, out var here, seed); Assert.IsNotNull(life.Works); Assert.IsNotNull(life.Cat); double least = 1;
                for (int k = 0; k < 30 * 900; k++, n++)
                {
                    var was = life.List.Select(o => (o, o.U, o.W, o.Lift)).ToList(); life.Update(1 / 30.0, here.Contains); Assert.AreEqual(4, life.List.Count); least = Math.Min(least, life.Works.Wound); int stair = 0;
                    foreach (var (o, u, w, y) in was)
                    {
                        step = Math.Max(step, Math.Sqrt((o.U - u) * (o.U - u) + (o.W - w) * (o.W - w) + (o.Lift - y) * (o.Lift - y))); if (o.Settled) did.Add(o.Does); double r = TerraMath.JsHypot(o.U, o.W), a = Angle(o.U, o.W), foot = o.Foot; Assert.Less(r, .36, o.Does);
                        if (foot > .06 && foot < Rooms.LIGHTUP - .06) { stair++; Assert.That(r, Is.InRange(.20, .31), "on the steps"); Assert.AreEqual(Rooms.LIGHTUP * (a - 80) / (13 * 14.5), foot, .075, "as high as the step at " + a); }
                        else if (foot > .4) { up++; if (o.Settled) aloft++; Assert.IsTrue(r < .19 || a < 138 || a > 245, "over the opening: " + o.Does); Assert.Less(o.W, Rooms.LIGHTCUT, "before the cut"); }
                    }
                    Assert.LessOrEqual(stair, 1, "one at a time"); foreach (var o in life.List) foreach (var q in life.List) if (q != o && q.Settled && o.Settled) Assert.Greater(TerraMath.JsHypot(o.U - q.U, o.W - q.W) + Math.Abs(o.Foot - q.Foot), .12, o.Does + " and " + q.Does);
                }
                Assert.Greater(least, .03, "somebody winds it up in time");
            }
            Assert.Less(step, .06, "nobody leaps"); Assert.Greater(aloft, n * .5); Assert.Greater(up, aloft); foreach (var s in new[] { "кипятит чайник", "плетёт канат", "ведёт вахтенный журнал", "заводит механизм маяка", "слушает, как идёт механизм", "пускает кораблик по полу", "сидит на ступеньках" }) CollectionAssert.Contains(did, s);
        }

        [Test]
        public void WhoIsCalledAwayComesDownFirst()
        {
            var life = Open(3, 1, .3, out var here); for (int n = 0; n < 30 * 25; n++) life.Update(1 / 30.0, here.Contains); here.Clear(); life.Update(1 / 30.0, here.Contains); Assert.IsTrue(life.List.TrueForAll(o => o.Does == "выходит из маяка")); double last = 0; while (life.List.Count > 0 && last < 40) { life.Update(1 / 30.0, here.Contains); last += 1 / 30.0; foreach (var o in life.List) if (TerraMath.JsHypot(o.U, o.W) > .38) Assert.Less(o.Lift, .01, "out of the door, not out of the window"); } Assert.Less(last, 30);
        }

        // the hands go round with the crank, and the pawl is heard
        [Test]
        public void TheClockworkIsWoundUp()
        {
            var life = Open(3, 0, 0, out var here, 3); var h = new Homely { Tone = (f, d, v, t, to, w) => { }, Rustle = (f, to, d, v, q) => { } }; double low = 9, high = 0; int turns = 0, clicks = 0; for (int n = 0; n < 30 * 400; n++)
            {
                double was = life.Works.Wound, turned = life.Works.Turned; int before = h.Clicks; life.Update(1 / 30.0, here.Contains); h.Update(1 / 30.0, life); if (life.Works.Winds) clicks += h.Clicks - before; else Assert.AreEqual(before, h.Clicks); if (life.Works.Winds) Assert.Greater(life.Works.Wound, was); else Assert.Less(life.Works.Wound, was + 1e-12); Assert.Greater(life.Works.Turned, turned);
                foreach (var o in life.List) if (life.Grasp(o, 0, out var r, out var l)) { turns++; Assert.AreEqual("crank", o.Place); low = Math.Min(low, r.Y); high = Math.Max(high, r.Y); Assert.That(r.Z, Is.InRange(.04, .24)); Assert.Less(Math.Abs(r.X), .09); Assert.Greater(l.X, r.X); }
            }
            Assert.Greater(turns, 200); Assert.That(high - low, Is.InRange(.085, .095)); Assert.Greater(clicks, 40); Assert.That(h.Ticks, Is.InRange(780, 802)); Assert.Greater(h.Crackles, 100, "the stove"); var p = Rooms.Lamp(life.P); Assert.Greater(p[1], Rooms.LIGHTUP);
        }

        // the camera looks into the cut, it does not go behind the tower
        [Test]
        public void TheCameraStaysBeforeTheCut()
        {
            var c = new Company { Room = 4, Tower = true, Aside = 0, Turn = 1.2 }; Assert.Less(c.Pitch, .3); Assert.AreEqual(.72, new Company { Room = 4 }.Pitch); Assert.AreEqual(0, new Company { Room = 4 }.Swing); var s = new Stroll { Front = 1.2, Swing = c.Swing }; s.Fit(0, c.Dist, c.Pitch, c.Lowest, 12); s.Begin(0, 0, 0, 1.2, -2.5); Assert.Less(Math.Abs(Stroll.Wrap(s.Yaw - 1.2)), c.Swing + 1e-6);
            foreach (double by in new[] { 3.0, -2.0, -2.0, .1 }) { s.Turn(by, 2); for (int k = 0; k < 300; k++) { s.Update(1 / 30.0, 0, 0, 0, 1.2); Assert.Less(Math.Abs(Stroll.Wrap(s.Yaw - 1.2)), c.Swing + 1e-6); Assert.Less(s.Pitch, .85); } } var free = new Stroll(); free.Fit(0, 4, .3, .1, 12); free.Begin(0, 0, 0, 0); double yaw = free.Yaw; free.Turn(3, 0); Assert.Greater(Math.Abs(Stroll.Wrap(free.Yaw - yaw)), 2.9);
        }

        // the lids of the page's drums lie in the watch room no more, and what leans before the cut goes with the wall
        [Test]
        public void NothingOfTheTowerLiesInTheRoom()
        {
            var xyz = new List<float>(); void Tri(params double[] v) { foreach (double q in v) xyz.Add((float)q); } Tri(-.1, 1.0, -.1, .1, 1.0, -.1, 0, 1.0, .1); Tri(-.3, .2, .5, -.3, .6, .5, -.25, .2, .5); Tri(-.42, .2, -.1, -.40, .9, -.1, -.42, .2, -.2); Tri(-.1, 1.77, -.1, .1, 1.77, -.1, 0, 1.77, .1); Tri(.5, .0, .5, .6, .15, .5, .6, 0, .6);
            CollectionAssert.AreEqual(new[] { true, true, false, false, false }, Rooms.Posts(xyz.ToArray(), Enumerable.Range(0, 15).ToArray(), Rooms.Tower(0), .05));
        }

        [Test]
        public void TheCardIsShortEnough()
        {
            var life = Open(3, 1, 0, out var here); for (int n = 0; n < 30 * 300; n++) { life.Update(1 / 30.0, here.Contains); Assert.Less(life.Words().Length, 150, life.Words()); StringAssert.DoesNotContain("бочке", life.Words()); } life = Open(1, 0, 0, out here); life.Update(1 / 30.0, here.Contains); StringAssert.EndsWith("спит на бочке", life.Words()); Assert.AreEqual(3, Rooms.TOWERSIGHTS.Length);
        }
    }
}
