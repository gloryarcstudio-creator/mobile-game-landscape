// The stable from within (step U1220): the horses in their boxes, hay that goes from the stack into the troughs, the brush on the grey's back, the apple at the bay's mouth, the foal that stays with its mother.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class HorsebarnTests
    {
        static Sculpt Fresh(out List<double> pos, out List<double> nor, out List<double> col, out List<int> tri) { pos = new List<double>(); nor = new List<double>(); col = new List<double>(); tri = new List<int>(); return new Sculpt(pos, nor, col, tri); }

        [Test]
        public void AllOfItStandsBetweenTheWalls()
        {
            var p = Rooms.Sample(Rooms.HORSEBARN); Assert.IsTrue(p.Horses && !p.Weaves && !p.Bakes && !p.Carves && !p.Lived && !p.Round && !p.Class && !p.Tap && !p.Tower); foreach (int side in new[] { 0, 1, 2, 3 }) foreach (var h in p.Holes[side]) Assert.Less(p.Low(side), h[2], "the wall goes down under its sill"); int all = 0;
            var made = new List<(string name, Action<Sculpt> make)> { ("floor", m => Herds.Roomfloor(m, p)), ("walls", m => { for (int side = 0; side < 4; side++) Herds.Roomwall(m, p, side); }), ("things", m => Herds.Roomthings(m, p)), ("hay", Herds.Troughhay), ("fork", Herds.Hayfork), ("load", Herds.Forkhay), ("brush", Herds.Bodybrush), ("apple", Herds.Treatapple), ("door", m => Herds.Stalldoor(m, 2)), ("harness", Herds.Kneeharness) };
            foreach (var (name, make) in made)
            {
                make(Fresh(out var pos, out var nor, out var col, out var tri)); Assert.Greater(tri.Count, 0, name); all += tri.Count / 3; Assert.IsTrue(pos.Concat(nor).All(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4), name); int n = pos.Count / 3; Assert.IsTrue(tri.TrueForAll(q => q >= 0 && q < n), name);
                if (name == "things") for (int k = 0; k < pos.Count; k += 3) { Assert.That(pos[k], Is.InRange(-p.A - .024, p.A + .024), $"through a side wall at {pos[k + 1]:F3}, {pos[k + 2]:F3}"); Assert.That(pos[k + 2], Is.InRange(-p.B - .028, p.B + .028), $"through a wall at {pos[k]:F3}, {pos[k + 1]:F3}"); Assert.That(pos[k + 1], Is.InRange(-.050, Rooms.TALL + .010), name); }
            }
            Assert.Less(all, 130000);
        }

        // the corners of a horse as it stands in the stable: its body, then its head
        static List<double[]> Skin(HouseLife.Mount h, string name, double[] pivot)
        {
            var all = new List<double[]>(); double cs = Math.Cos(h.Rot), sn = Math.Sin(h.Rot), cp = Math.Cos(h.Pitch), sp = Math.Sin(h.Pitch), cy = Math.Cos(h.Yaw), sy = Math.Sin(h.Yaw); foreach (string part in new[] { "", "head" })
            {
                List<double> pos = new List<double>(), nor = new List<double>(), col = new List<double>(); var tri = new List<int>(); Herds.Shape("own_brn_" + name + part, pos, nor, col, tri); Assert.Greater(tri.Count, 0, name); void Put(double x, double y, double z) { if (part != "") { double y1 = y * cp - z * sp, z1 = y * sp + z * cp; y = y1 + pivot[1]; double x1 = x * cy + z1 * sy; z = -x * sy + z1 * cy + pivot[2]; x = x1 + pivot[0]; } all.Add(new[] { h.U + (x * cs + z * sn) * h.Size, .004 + y * h.Size, h.W + (-x * sn + z * cs) * h.Size }); }
                for (int t = 0; t < tri.Count; t += 3) { int a = tri[t] * 3, b = tri[t + 1] * 3, c = tri[t + 2] * 3; Put((pos[a] + pos[b] + pos[c]) / 3, (pos[a + 1] + pos[b + 1] + pos[c + 1]) / 3, (pos[a + 2] + pos[b + 2] + pos[c + 2]) / 3); }
            }
            return all;
        }
        static double Near(List<double[]> skin, double u, double y, double w) { double best = 9; foreach (var q in skin) best = Math.Min(best, (q[0] - u) * (q[0] - u) + (q[1] - y) * (q[1] - y) + (q[2] - w) * (q[2] - w)); return Math.Sqrt(best); }
        static readonly string[] HORSES = { "mare", "bay", "grey" };

        static HouseLife Open(int grown, int children, bool dusk, out List<object> here, int seed = 1220)
        {
            var life = new HouseLife(Rooms.Sample(Rooms.HORSEBARN), seed, dusk); here = new List<object>(); for (int k = 0; k < grown; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } for (int k = 0; k < children; k++) { var h = new Kids.Kid { K = k, Ok = true }; here.Add(h); life.Enter(null, h, k, true); } return life;
        }

        [Test]
        public void HayBrushAndApple([Values(2, 1)] int grooms, [Values(false, true)] bool dusk)
        {
            var life = Open(grooms, dusk ? 0 : 2, dusk, out var here); var c = life.Barn; Assert.IsNotNull(life.Cat); Assert.AreEqual(dusk ? Rooms.GREYHOME[0] : Rooms.GREYOUT[0], c.Horses[2].U); var did = new HashSet<string>(); double leap = 0, step = 0, nod = 0, least = 1; string worst = ""; int hands = 0; bool[] ate = new bool[3]; var goals = new HashSet<int>(); double[] tip = null, brush = null;
            for (int n = 0; n < 30 * 300; n++)
            {
                var was = life.List.Select(o => (o, o.U, o.W)).ToList(); var heads = c.Horses.Append(c.Foal).Select(h => (h, h.Pitch, h.Yaw)).ToList(); double fu = c.Foal.U, fw = c.Foal.W; life.Update(1 / 30.0, here.Contains); foreach (var (o, u, w) in was) step = Math.Max(step, TerraMath.JsHypot(o.U - u, o.W - w)); foreach (var o in life.List) if (o.Settled) did.Add(o.Place); foreach (var (h, a, b) in heads) nod = Math.Max(nod, Math.Max(Math.Abs(h.Pitch - a), Math.Abs(h.Yaw - b))); Assert.Less(TerraMath.JsHypot(c.Foal.U - fu, c.Foal.W - fw), .008);
                if (tip != null) { double far = Math.Sqrt(Enumerable.Range(0, 3).Sum(q => (c.Tip[q] - tip[q]) * (c.Tip[q] - tip[q]))); if (far > leap) { leap = far; worst = $"{c.Now} {c.T:F2} held {c.Held:F2} by {c.Forks?.Does}"; } } tip = (double[])c.Tip.Clone(); if (brush != null && c.Brushes) Assert.Less(Math.Abs(c.Brush[0] - brush[0]) + Math.Abs(c.Brush[1] - brush[1]) + Math.Abs(c.Brush[2] - brush[2]), .03, "the brush leaps"); brush = (double[])c.Brush.Clone();
                for (int k = 0; k < 3; k++) { Assert.That(c.Full[k], Is.InRange(0, 1)); if (n > 30 * 60 && (k < 2 || dusk)) least = Math.Min(least, c.Full[k]); ate[k] |= c.Horses[k].Eats; } goals.Add(c.Goal); Assert.That(c.Load, Is.InRange(0, 1)); if (c.Load > .1) Assert.IsNotNull(c.Forks, "hay in the air"); Assert.Greater(c.Tip[1], .003, "the fork in the floor: " + c.Now); Assert.That(c.Foal.U, Is.InRange(-1.46, -1.10)); Assert.That(c.Foal.W, Is.InRange(-.40, -.08));
                foreach (var o in life.List) if (life.Grasp(o, n / 30.0, out var r, out var l)) { hands++; foreach (var (h, side) in new[] { (r, -1), (l, 1) }) { double d = Math.Sqrt(Math.Pow(h.X - side * Grips.ARM_X, 2) + Math.Pow(h.Y - Grips.ARM_Y, 2) + h.Z * h.Z); Assert.LessOrEqual(d, Grips.REACH + 1e-3, o.Does); Assert.Greater(h.Z, -.05, o.Does + ": a hand behind"); } }
                foreach (var o in life.List) { if (o.U < .06) Assert.Greater(o.W, Rooms.BOXFRONT + .06, "in a box: " + o.Does); foreach (var q in life.List) if (q != o && q.Settled && o.Settled) Assert.Greater(TerraMath.JsHypot(o.U - q.U, o.W - q.W), .13, o.Does + " and " + q.Does); }
            }
            Assert.Less(leap, .05, "the fork leaps: " + worst); Assert.Less(step, .06, "nobody leaps"); Assert.Less(nod, .16, "heads turn softly"); Assert.Greater(least, .05, "no trough stays empty"); Assert.Greater(c.Tips, dusk ? 5 : 3); Assert.Greater(hands, 5000); Assert.AreEqual(dusk, ate[2]); Assert.IsTrue(ate[0] && ate[1]); Assert.Greater(goals.Count, 1);
            foreach (string s in dusk ? new[] { "mend", "stack", "feed0", "feed1", "feed2" } : new[] { "brush", "stack", "feed0", "feed1", "apple", "foal", "loft" }) Assert.IsTrue(did.Contains(s), s + " of " + string.Join(", ", did)); if (grooms == 2) Assert.IsTrue(did.Contains("rake")); if (dusk) Assert.IsFalse(did.Contains("brush")); else { Assert.Greater(c.Bites, 6); Assert.Greater(c.Strokes, 60); }
        }

        // people come and go: the fork goes from hand to hand over its post, nobody waits there for ever and the work goes on
        [Test]
        public void TheForkFindsItsNextHands([Values(false, true)] bool dusk)
        {
            var life = Open(2, 0, dusk, out var here, 11); var c = life.Barn; int next = 2; var waits = new Dictionary<object, double>(); double most = 0, idle = 0; int tips = 0; for (int n = 0; n < 30 * 600; n++)
            {
                if (n % (30 * 37) == 30 * 36) { here.RemoveAt((n / 30 / 37) % here.Count); } if (here.Count < 2 && n % (30 * 37) == 30 * 6) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, next++, false); }
                life.Update(1 / 30.0, here.Contains); foreach (var o in life.List) { waits.TryGetValue(o, out double w); waits[o] = w = o.Settled && o.Place == "lean" ? w + 1 / 30.0 : 0; most = Math.Max(most, w); } idle = c.Tips != tips ? 0 : idle + 1 / 30.0; tips = c.Tips; Assert.Less(idle, 110, "nobody gives hay");
            }
            Assert.Less(most, 2.5, "somebody waits for the fork"); Assert.Greater(c.Tips, 12);
        }

        // the things are where they belong: on the horse's back, at its mouth, over the trough
        [Test]
        public void TheyTouchWhatTheyTouch()
        {
            var life = Open(2, 2, false, out var here, 3); var c = life.Barn; double eats = 9, apple = 9, brushFar = 0, brushIn = 9, foal = 9, hand = 9; int looked = 0; for (int n = 0; n < 30 * 150; n++)
            {
                life.Update(1 / 30.0, here.Contains); if (n % 23 != 0 || n < 600) continue; looked++; if (c.Brushes) { var grey = Skin(c.Horses[2], "grey", Stable.HEAD); double d = Near(grey, c.Brush[0], c.Brush[1], c.Brush[2]); brushFar = Math.Max(brushFar, d); brushIn = Math.Min(brushIn, d); }
                if (c.Offers && c.Treat > 2.6 && c.Treat < 4.9) apple = Math.Min(apple, Near(Skin(c.Horses[1], "bay", Stable.HEAD), c.Apple[0], c.Apple[1], c.Apple[2])); if (c.Horses[1].Eats && c.Horses[1].Pitch > 1.2) { var s = Skin(c.Horses[1], "bay", Stable.HEAD); eats = Math.Min(eats, Near(s, Rooms.TROUGHS[1], Rooms.TROUGHY + .03, Rooms.TROUGHW)); Assert.Greater(s.Min(q => q[1]), -.02); }
                if (c.Goal == 1 && !c.Walks && life.List.Exists(o => o.Place == "foal")) foal = Math.Min(foal, Near(Skin(c.Foal, "foal", Herds.FOALHEAD), GOAL[0] - .012, .276, .050));
            }
            var visitor = new Folk.Person(); here.Add(visitor); var v = life.Enter(visitor, null, 7, false); Assert.IsTrue(v.Buyer, "who comes in when there are two at work only looks in"); bool stroked = false; for (int n = 0; n < 30 * 40; n++) { life.Update(1 / 30.0, here.Contains); if (v.Settled && v.Place == "visit" && n % 23 == 0) { stroked = true; hand = Math.Min(hand, Near(Skin(c.Horses[0], "mare", Stable.HEAD), -1.128, .372, .108)); } } Assert.IsTrue(stroked); Assert.IsFalse(life.List.Contains(v), "then goes home");
            string all = $"brush {brushIn:F3}..{brushFar:F3}, apple {apple:F3}, trough {eats:F3}, foal {foal:F3}, mare {hand:F3}, looked {looked}"; Console.WriteLine(all); Assert.Less(brushFar, .034, all); Assert.Less(apple, .034, all); Assert.Less(eats, .04, all); Assert.Less(foal, .035, all); Assert.Less(hand, .035, all);
        }
        static readonly double[] GOAL = HouseLife.GOALS[1];

        [Test]
        public void TheyAnswerThePlayer()
        {
            var life = Open(2, 0, false, out var here, 5); var c = life.Barn; for (int k = 0; k < 3; k++) { life.Hail(k); for (int n = 0; n < 40; n++) life.Update(1 / 30.0, here.Contains); Assert.Less(c.Horses[k].Pitch, .1, HORSES[k] + " lifts its head"); } life.Hail(5); life.Hail(-1); Assert.AreEqual(3, c.Asks); Assert.AreEqual("", Rooms.BARNSIGHTS.Length == 5 ? "" : "five things to look at");
            here.Clear(); for (int n = 0; n < 30 * 40; n++) life.Update(1 / 30.0, here.Contains); Assert.AreEqual(0, life.List.Count, "they have gone"); Assert.IsNull(c.Forks); Assert.AreEqual(0, c.Load); Assert.Less(Math.Abs(c.Tip[0] - Rooms.FORKREST[0]) + Math.Abs(c.Tip[2] - Rooms.FORKREST[1]), .06, "the fork leans at its post");
        }

        // of the page's model the hoist over the gable goes, the leaves of the gate and the dark between them; the fence stays
        [Test]
        public void OnlyStumpsGo()
        {
            var p = Rooms.Sample(Rooms.HORSEBARN); double cs = Math.Cos(p.Turn), sn = Math.Sin(p.Turn), mu = (p.U0 + p.U1) / 2; var xyz = new List<float>(); void Tri(double u, double y0, double y1, double w) { foreach (var (du, y) in new[] { (0.0, y0), (.02, y0), (0.0, y1) }) { double a = u + du; xyz.Add((float)(a * cs + w * sn)); xyz.Add((float)(y + p.Floor)); xyz.Add((float)(-a * sn + w * cs)); } }
            Tri(mu + .5, .70, .95, p.W1 + .30); Tri(mu + .4, .000, .560, p.W1 + .010); Tri(mu + .1, .005, .035, p.W1 + .042); Tri(mu - .5, .07, .12, p.W1 + .60); Tri(mu + .32, 0, .600, p.W1 + .040); CollectionAssert.AreEqual(new[] { true, true, true, false, false }, Rooms.Posts(xyz.ToArray(), Enumerable.Range(0, 15).ToArray(), p, .05));
        }

        [Test]
        public void ItSounds()
        {
            var heard = new Homely(); var life = Open(2, 2, false, out var here, 9); heard.Tone = (f, d, v, t, to, w) => Assert.Less(v, .02); heard.Rustle = (f, to, d, v, q) => Assert.Less(v, .03); for (int n = 0; n < 30 * 120; n++) { life.Update(1 / 30.0, here.Contains); heard.Update(1 / 30.0, life); } Assert.Greater(heard.Chews, 60); Assert.Greater(heard.Hooves, 8); Assert.Greater(heard.Snorts, 4); Assert.Greater(heard.Combs, 40); Assert.Greater(heard.Forkfuls, 2); Assert.Greater(heard.Crunches, 3); Assert.AreEqual(0, heard.Crackles, "no stove in the hay");
        }
    }
}
