// A look into a round hut of palm leaves (step U1189): its room keeps within the ten walls, whoever is at home finds a way round the table, a parrot sits on its perch.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class HutroomTests
    {
        const string HUT = "bld_palm_small";
        static Sculpt Fresh(out List<double> pos, out List<double> nor, out List<double> col, out List<int> tri) { pos = new List<double>(); nor = new List<double>(); col = new List<double>(); tri = new List<int>(); return new Sculpt(pos, nor, col, tri); }
        // how far a point is from the middle, measured across the walls
        static double Out(double x, double z) { double far = 0; for (int k = 0; k < Rooms.SIDES; k++) far = Math.Max(far, x * Math.Sin(Rooms.Facing(k)) + z * Math.Cos(Rooms.Facing(k))); return far; }

        [Test]
        public void TheRoomKeepsWithinItsWalls()
        {
            var p = Rooms.Sample(HUT); Assert.IsTrue(p.Round); for (int k = 0; k < 4; k++) Assert.That(p.Low(k), Is.InRange(.07, .14)); int all = 0;
            foreach (var (name, make, most, wide) in new (string, Action<Sculpt>, double, double)[] { ("floor", m => Herds.Roomfloor(m, p), .02, Rooms.HUTWALL - .005), ("things", m => Herds.Roomthings(m, p), Rooms.TALL, Rooms.HUTR + .016), ("walls", m => Herds.Hutwalls(m, p), Rooms.TALL + .02, Rooms.HUTWALL + .035), ("cap", m => Herds.Hutcap(m), Rooms.TALL + .02, Rooms.HUTWALL + .035), ("pole", m => Herds.Hutpole(m), 1.05, Rooms.HUTWALL + .06) })
            {
                make(Fresh(out var pos, out var nor, out var col, out var tri)); Assert.Greater(tri.Count, 0, name); all += tri.Count / 3; Assert.IsTrue(nor.TrueForAll(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4), name);
                double far = 0, top = 0, low = 0; for (int k = 0; k < pos.Count; k += 3) { far = Math.Max(far, Out(pos[k], pos[k + 2])); top = Math.Max(top, pos[k + 1]); low = Math.Min(low, pos[k + 1]); } Assert.LessOrEqual(far, wide, name + " to the side"); Assert.LessOrEqual(top, most, name + " above"); Assert.GreaterOrEqual(low, name == "pole" ? -.08 : -.03, name + " below");
            }
            Assert.Less(all, 60000);
        }

        [Test]
        public void TheFloorHasNoGapsAtTheWalls()
        {
            Herds.Roomfloor(Fresh(out var pos, out _, out _, out var tri), Rooms.Sample(HUT)); double High(double x, double z)
            {
                double top = -1; for (int t = 0; t < tri.Count; t += 3) { double[] P(int k) => new[] { pos[tri[t + k] * 3], pos[tri[t + k] * 3 + 1], pos[tri[t + k] * 3 + 2] }; double[] a = P(0), b = P(1), c = P(2); double d = (b[0] - a[0]) * (c[2] - a[2]) - (c[0] - a[0]) * (b[2] - a[2]); if (Math.Abs(d) < 1e-12) continue; double u = ((x - a[0]) * (c[2] - a[2]) - (c[0] - a[0]) * (z - a[2])) / d, v = ((b[0] - a[0]) * (z - a[2]) - (x - a[0]) * (b[2] - a[2])) / d; if (u >= 0 && v >= 0 && u + v <= 1) top = Math.Max(top, a[1] + u * (b[1] - a[1]) + v * (c[1] - a[1])); }
                return top;
            }
            int gaps = 0, n = 0; for (int k = 0; k < 360; k++) { double a = k * Math.PI / 180, r = (Rooms.HUTR - .004) / Out(Math.Sin(a), Math.Cos(a)); n++; if (High(r * Math.Sin(a), r * Math.Cos(a)) < -.006) gaps++; } Assert.Less(gaps, n * .08, "only the seams between the boards");
        }

        static HouseLife Home(int grown, int kids, out List<object> here, int seed = 1189)
        {
            var life = new HouseLife(Rooms.Sample(HUT), seed); here = new List<object>(); for (int k = 0; k < grown; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } for (int k = 0; k < kids; k++) { var h = new Kids.Kid { K = k }; here.Add(h); life.Enter(null, h, k, true); } return life;
        }

        [Test]
        public void EveryoneWalksRoundTheTable()
        {
            var life = Home(3, 1, out var here); var did = new HashSet<string>(); double step = 0; Assert.IsTrue(life.List.TrueForAll(o => o.Settled)); for (int n = 0; n < 30 * 600; n++)
            {
                var was = life.List.Select(o => (o, o.U, o.W)).ToList(); life.Update(1 / 30.0, here.Contains); Assert.AreEqual(4, life.List.Count); foreach (var (o, u, w) in was) step = Math.Max(step, TerraMath.JsHypot(o.U - u, o.W - w)); foreach (var o in life.List)
                {
                    did.Add(o.Does); Assert.LessOrEqual(Out(o.U, o.W), Rooms.HUTR, o.Does); Assert.Greater(TerraMath.JsHypot(o.U - .165, o.W - .050), .13, o.Does + " on the table");
                    foreach (var q in life.List) if (q != o && q.Settled && o.Settled) Assert.Greater(TerraMath.JsHypot(o.U - q.U, o.W - q.W), .05, o.Does + " and " + q.Does);
                }
            }
            Assert.Less(step, .06, "nobody leaps"); foreach (string s in new[] { "угощается фруктами", "пьёт из кокоса", "варит уху на очаге", "смотрит в окно", "качается в гамаке", "играет с ракушками" }) Assert.Contains(s, did.ToList());
        }

        [Test]
        public void TheChildSleepsInTheEvening()
        {
            var life = Home(2, 1, out var here); var o = life.List.First(x => x.Child); life.Night = true; for (int n = 0; n < 30 * 60; n++) life.Update(1 / 30.0, here.Contains); Assert.AreEqual(Figure.Stance.Lie, o.Stance); Assert.IsTrue(o.Settled); StringAssert.StartsWith("спит", o.Does); Assert.Greater(o.Tilt, .9);
            double u = o.U, w = o.W; for (int n = 0; n < 30 * 60; n++) { life.Update(1 / 30.0, here.Contains); Assert.IsTrue(o.Settled && o.U == u && o.W == w, "it sleeps on"); foreach (var f in life.List) if (f != o && f.Settled) Assert.Greater(TerraMath.JsHypot(f.U - u, f.W - w), .05, f.Does); }
        }

        [Test]
        public void TheParrotSpeaksWhenItIsTouched()
        {
            int birds = 0; var kinds = new HashSet<int>(); var names = new HashSet<string>(); for (int s = 0; s < 200; s++) { var b = Home(0, 0, out _, 1187 + s * 31).Cat; if (b == null) continue; Assert.IsTrue(b.Bird); birds++; kinds.Add(b.Coat); names.Add(b.Name); Assert.Less(Out(b.U, b.W), Rooms.HUTR - .06); } Assert.That(birds, Is.InRange(140, 190)); Assert.AreEqual(Herds.POLLIES, kinds.Count); Assert.Greater(names.Count, 4);
            int seed = 1; while (Home(0, 0, out _, seed).Cat == null) seed++; var home = Home(0, 0, out _, seed); var c = home.Cat; int cries = 0; var h = new Homely { Tone = (f, d, v, t, to, w) => { }, Rustle = (f, to, d, v, q) => { }, Say = (v, high, l) => { Assert.AreEqual("Polly", v); Assert.IsTrue(Throats.Has(v)); cries++; } }; double open = 0; void Run(double seconds) { for (int n = 0; n < seconds * 30; n++) { home.Update(1 / 30.0, q => true); h.Update(1 / 30.0, home); open = Math.Max(open, c.Wings); } }
            Run(5); Assert.AreEqual(0, cries); Assert.AreEqual(0, open, 1e-6); Assert.AreEqual("чистит пёрышки", c.Does); home.Stroke(); Run(1.4); Assert.Greater(open, .9, "it beats its wings"); Assert.AreEqual(1, cries); StringAssert.Contains("Привет", home.Words()); Run(6); Assert.Less(c.Wings, .02); Assert.That(cries, Is.InRange(1, 2)); Assert.AreEqual("чистит пёрышки", c.Does);
            home.Night = true; Run(4); Assert.AreEqual("дремлет на жёрдочке", c.Does); Assert.Less(c.Awake, .1);
        }

        [TestCase("own_polly_0")] [TestCase("own_polly_1")] [TestCase("own_polly_2")] [TestCase("own_pollybare_0")] [TestCase("own_pollybare_2")] [TestCase("own_pollywings_0")] [TestCase("own_pollywings_1")] [TestCase("own_pollywings_2")]
        public void TheParrotIsWhole(string type)
        {
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Herds.Shape(type, p, n, c, tri)); int all = p.Count / 3; Assert.LessOrEqual(tri.Count / 3, 5000); Assert.IsTrue(p.Concat(n).All(v => !double.IsNaN(v)) && c.All(v => v >= 0 && v <= 1) && tri.All(k => k >= 0 && k < all)); Assert.Less(p.Max(Math.Abs), .14);
        }
    }
}
