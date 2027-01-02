using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U1243: the player's own loaf on a household's table (Core/Treatloaf)
    public class TreatloafTests
    {
        const double DT = 1 / 30.0;
        static Ownbread Bread(Ownbread.Base kind = Ownbread.Base.Loaf, double baked = 1) { var b = new Ownbread { Kind = kind, Baked = baked }; b.Put(b.Laid(Ownbread.Bit.Plait, .046, 0)); b.Put(b.Laid(Ownbread.Bit.Leaf, .038, .2)); return b; }

        [Test]
        public void ItGrowsLessByTheClock()
        {
            string kept = Treatloaf.Of(Bread(), 5000); var t = Treatloaf.Read(kept); Assert.AreEqual(5000, t.Since); Assert.AreEqual(Bread().Name, t.Bread.Name); Assert.AreEqual(kept, Treatloaf.Of(t.Bread, t.Since)); Assert.IsNull(Treatloaf.Of(null, 1)); foreach (string junk in new[] { null, "", "x", "@5", "0,100", "0,100@", "0,100@-5", "9,1@5", "0,100@5x" }) Assert.IsNull(Treatloaf.Read(junk), junk);
            int was = 0; var said = new HashSet<string>(); for (long now = 5000; now <= 5000 + 90000; now += 5) { int gone = t.Gone(now); Assert.GreaterOrEqual(gone, was); Assert.LessOrEqual(gone - was, 1, "one piece after another"); was = gone; said.Add(t.Told(now)); Assert.AreEqual(now - 5000 > 86400, t.Over(now)); } Assert.AreEqual(Treatloaf.PIECES, was); Assert.AreEqual(9, said.Count); Assert.AreEqual(0, t.Gone(4000), "a clock that was put back"); Assert.AreEqual(3, t.Gone(5000 + 200), "some of it while one looks on"); Assert.IsTrue(t.Fresh(5100)); Assert.IsFalse(t.Fresh(5300));
            Assert.AreEqual("1 кусок", Treatloaf.Left(1)); Assert.AreEqual("3 куска", Treatloaf.Left(3)); Assert.AreEqual("7 кусков", Treatloaf.Left(7)); foreach (double baked in new[] { 0, .5, 1, 1.3 }) for (int k = -3; k < 9; k++) { string s = Treatloaf.Thanks(Bread(baked: baked), k); Assert.That(s.Length, Is.InRange(10, 50)); Assert.IsFalse(s.EndsWith(".")); }
        }

        // what is cut out is missing and nothing else, and the cut sides are closed
        [Test]
        public void TheCutIsClean()
        {
            foreach (Ownbread.Base kind in Enum.GetValues(typeof(Ownbread.Base))) foreach (var (from, to) in new[] { (0.0, .785), (.4, 3.0), (-.35, 4.0), (1.0, 2 * Math.PI + .6) })
            {
                var b = Bread(kind); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Herds.Otpart(new Sculpt(pos, nor, col, tri), new Ownbread { Kind = kind, Baked = 1 }, from, to); Assert.Greater(tri.Count, 100); double area = 0, vol = 0;
                for (int k = 0; k < pos.Count; k += 3) { double r = TerraMath.JsHypot(pos[k], pos[k + 2]); if (r < .002) continue; double a = (Math.Atan2(pos[k], pos[k + 2]) - from) % (2 * Math.PI); if (a < -1e-6) a += 2 * Math.PI; if (a > 2 * Math.PI - 1e-6) a -= 2 * Math.PI; Assert.LessOrEqual(a, to - from + 1e-6, $"{kind} {from} {to}: something stands in the cut"); }
                for (int k = 0; k < tri.Count; k += 3) { double[] P(int n) => new[] { pos[tri[k + n] * 3], pos[tri[k + n] * 3 + 1], pos[tri[k + n] * 3 + 2] }; double[] p = P(0), q = P(1), s = P(2); vol += (p[0] * (q[1] * s[2] - q[2] * s[1]) - p[1] * (q[0] * s[2] - q[2] * s[0]) + p[2] * (q[0] * s[1] - q[1] * s[0])) / 6; double ux = q[0] - p[0], uy = q[1] - p[1], uz = q[2] - p[2], vx = s[0] - p[0], vy = s[1] - p[1], vz = s[2] - p[2]; area += .5 * Math.Sqrt(Math.Pow(uy * vz - uz * vy, 2) + Math.Pow(uz * vx - ux * vz, 2) + Math.Pow(ux * vy - uy * vx, 2)); }
                var whole = new List<double>(); var faces = new List<int>(); Herds.Obbase(new Sculpt(whole, new List<double>(), new List<double>(), faces), kind, 1); double all = 0; for (int k = 0; k < faces.Count; k += 3) { double[] P(int n) => new[] { whole[faces[k + n] * 3], whole[faces[k + n] * 3 + 1], whole[faces[k + n] * 3 + 2] }; double[] p = P(0), q = P(1), s = P(2); all += (p[0] * (q[1] * s[2] - q[2] * s[1]) - p[1] * (q[0] * s[2] - q[2] * s[0]) + p[2] * (q[0] * s[1] - q[1] * s[0])) / 6; }
                double share = (to - from) / (2 * Math.PI); Assert.AreEqual(share, vol / all, .05, $"{kind} {from} {to}: closed, and as much of it as was left"); Assert.Greater(area, 0);
                int bare = tri.Count; var full = new List<int>(); Herds.Otpart(new Sculpt(new List<double>(), new List<double>(), new List<double>(), full), b, from, to); Assert.Greater(full.Count, bare, "its ornaments");
            }
        }

        [Test]
        public void EveryPieceLeavesLessOfIt()
        {
            int was = int.MaxValue; for (int gone = 0; gone <= Treatloaf.PIECES; gone++) { var pos = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Herds.Otloaf(new Sculpt(pos, new List<double>(), col, tri), Bread(), gone); double high = 0, wide = 0; int over = 0; for (int k = 0; k < pos.Count; k += 3) { high = Math.Max(high, pos[k + 1]); wide = Math.Max(wide, TerraMath.JsHypot(pos[k], pos[k + 2])); if (pos[k + 1] > .008) over++; } Assert.Less(over, was, gone + " gone"); was = over; Assert.Less(wide, .068, "it stays on its board"); Assert.Less(high, .052); if (gone == Treatloaf.PIECES) Assert.Less(high, .010, "crumbs"); Assert.IsTrue(col.TrueForAll(v => v >= 0 && v <= 1)); }
            Assert.IsTrue(Herds.Names.Contains(Updates.Rows.Single(q => q.Since == 1243).Pic));
        }

        // it lies on the cloth between the cups, before the samovar
        [Test]
        public void ThereIsRoomOnTheTable()
        {
            var p = Rooms.Sample("bld_house_v0"); Assert.IsTrue(Rooms.Tabled(p)); Assert.IsFalse(Rooms.Tabled(null)); Assert.IsFalse(Rooms.Tabled(Rooms.Sample(Rooms.BAKERY))); var at = Rooms.Treatplace(p); var pos = new List<double>(); Herds.Roomthings(new Sculpt(pos, new List<double>(), new List<double>(), new List<int>()), p); int under = 0; for (int k = 0; k < pos.Count; k += 3) { double r = TerraMath.JsHypot(pos[k] - at[0], pos[k + 2] - at[2]), y = pos[k + 1] - at[1]; if (r < .058 && y > .0062 && y < .040) Assert.Fail($"something stands where the loaf lies: {pos[k] - at[0]:F3}, {y:F3}, {pos[k + 2] - at[2]:F3}"); if (r < .066 && Math.Abs(y) < .006) under++; } Assert.Greater(under, 20, "the cloth is under it");
        }

        // who is at home comes to the table, eats with both hands, and goes on with the day afterwards
        [Test]
        public void TheyComeToTheTable()
        {
            foreach (int seed in new[] { 4, 9, 30 }) foreach (bool night in new[] { false, true })
            {
                var life = new HouseLife(Rooms.Sample("bld_house_v0"), seed, night) { Night = night }; var here = new List<object>(); var t = new Treatloaf { Bread = Bread((Ownbread.Base)(seed % 3)) }; for (int k = 0; k < 3; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } var kid = new Kids.Kid { K = 1, Ok = true }; here.Add(kid); life.Enter(null, kid, 1, true); int spots = life.Spots.Count; void Goes(double seconds, Action each = null) { for (double s = 0; s < seconds; s += DT) { life.Update(DT, here.Contains); each?.Invoke(); } } Goes(25 + seed);
                life.Serve(t, 0, true); Goes(14); var said = new HashSet<string>(); life.List.ForEach(o => { if (o.Settled) said.Add(o.Does); }); Assert.IsTrue(said.Any(s => s.Contains("ваш") || s.Contains("кусочек")), string.Join(", ", said)); Assert.IsFalse(life.List.Exists(life.Eats), "it is still whole"); int most = 0, hands = 0;
                for (int gone = 1; gone < 4; gone++) { life.Serve(t, gone, true); Goes(20, () => { int eat = life.List.Count(life.Eats); most = Math.Max(most, eat); foreach (var o in life.List) if (life.Eats(o)) { Assert.IsTrue(life.Grasp(o, hands * DT, out var r, out var l)); hands++; foreach (var (h, side) in new[] { (r, -1), (l, 1) }) Assert.LessOrEqual(Math.Sqrt(Math.Pow(h.X - side * Grips.ARM_X, 2) + Math.Pow(h.Y - Grips.ARM_Y, 2) + h.Z * h.Z), Grips.REACH + 1e-6); } foreach (var o in life.List) foreach (var q in life.List) if (o != q && o.Settled && q.Settled && !o.Child && !q.Child) Assert.Greater(TerraMath.JsHypot(o.U - q.U, o.W - q.W), .15, o.Does + " and " + q.Does); }); }
                Assert.GreaterOrEqual(most, night ? 2 : 3, seed + ": round the table"); life.Serve(t, 4, false); Assert.AreEqual(spots, life.Spots.Count, "the places behind the table are only for the treat"); Goes(60); Assert.Less(life.List.Count(life.Eats), 3); Assert.IsFalse(life.List.Exists(o => o.Place == HouseLife.TREATED)); life.Serve(null, 0, false); Goes(40); Assert.IsFalse(life.List.Exists(o => o.Settled && o.Does.Contains("ваш")), "nobody speaks of it any more");
            }
        }

        // step U1267: a jar of jam with small pancakes
        [Test]
        public void JamComesWithPancakes()
        {
            for (int kind = 0; kind < Jamming.KINDS; kind++) { string kept = Treatloaf.OfJam(kind, 7000); var t = Treatloaf.Read(kept); Assert.IsTrue(t.Sweet); Assert.AreEqual(kind, t.Jam); Assert.AreEqual(7000, t.Since); Assert.IsNull(t.Bread); Assert.AreEqual(Treatloaf.SWEETS[kind], t.Title); Assert.AreEqual(kept, Treatloaf.OfJam(t.Jam, t.Since)); } Assert.IsFalse(Treatloaf.Read(Treatloaf.Of(Bread(), 1)).Sweet); Assert.AreEqual(Bread().Name, Treatloaf.Read(Treatloaf.Of(Bread(), 1)).Title);
            Assert.IsNull(Treatloaf.OfJam(-1, 1)); Assert.IsNull(Treatloaf.OfJam(Jamming.KINDS, 1)); foreach (string junk in new[] { "jam:@5", "jam:x@5", "jam:9@5", "jam:-1@5", "jam:1", "jam:1@", "jam:1@-4" }) Assert.IsNull(Treatloaf.Read(junk), junk);
            var jam = Treatloaf.Read("jam:2@1000"); Assert.AreEqual("1 оладья", jam.Bits(1)); Assert.AreEqual("4 оладьи", jam.Bits(4)); Assert.AreEqual("8 оладий", jam.Bits(8)); var told = new HashSet<string>(); for (long now = 1000; now < 90000; now += 20) told.Add(jam.Told(now)); Assert.AreEqual(Treatloaf.PIECES + 1, told.Count); Assert.IsTrue(told.Contains("Угощение от вас. Осталась 1 оладья")); foreach (string s in told) Assert.IsFalse(s.Contains("кус") || s.Contains("разрежут"), s); for (int k = -5; k < 9; k++) Assert.Greater(Treatloaf.Thanks(k).Length, 8);
            int was = int.MaxValue; for (int gone = 0; gone <= Treatloaf.PIECES; gone++) { var pos = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Herds.Jtplate(new Sculpt(pos, new List<double>(), col, tri), gone % Jamming.KINDS, gone); int over = 0; double top = 0; for (int k = 0; k < pos.Count; k += 3) { bool jar = pos[k] > .026 && pos[k + 2] < .030; if (!jar && pos[k + 1] > .0095) over++; if (!jar) top = Math.Max(top, pos[k + 1]); Assert.That(pos[k], Is.InRange(-.090, .078), "it stays between the cups"); Assert.Less(Math.Abs(pos[k + 2]), .064); } Assert.LessOrEqual(over, was, gone + " gone"); was = over; if (gone == Treatloaf.PIECES) Assert.Less(top, .0095, "crumbs"); Assert.IsTrue(col.TrueForAll(v => v >= 0 && v < 1.6)); }
            var life = new HouseLife(Rooms.Sample("bld_house_v0"), 5, false); var here = new List<object>(); for (int k = 0; k < 3; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } void Goes(double seconds, Action each = null) { for (double s = 0; s < seconds; s += DT) { life.Update(DT, here.Contains); each?.Invoke(); } } Goes(20); life.Serve(jam, 0, true); Goes(14); var said = new HashSet<string>(); life.List.ForEach(o => { if (o.Settled) said.Add(o.Does); }); Assert.IsTrue(said.Any(s => s.Contains("варенье") || s.Contains("оладью")), string.Join(", ", said)); life.Serve(jam, 2, true); said.Clear(); Goes(20, () => { foreach (var o in life.List) if (life.Eats(o)) said.Add(o.Does); }); Assert.IsTrue(said.Contains("ест оладьи с вашим вареньем"), string.Join(", ", said));
            var b = new Building { T = "house", Loaf = Treatloaf.OfJam(0, Construction.Clock() - 20) }; Assert.AreEqual("На столе оладьи с вашим вареньем, осталось 7", BuildingCard.Adorned(b));
        }

        // step U1274: a jar of honey with painted gingerbreads
        [Test]
        public void HoneyComesWithGingerbreads()
        {
            Assert.AreEqual(Honeying.KINDS, Treatloaf.HONEYED.Length); for (int kind = 0; kind < Honeying.KINDS; kind++) { string kept = Treatloaf.OfHoney(kind, 7000); var t = Treatloaf.Read(kept); Assert.IsTrue(t.Golden); Assert.IsFalse(t.Sweet); Assert.AreEqual(kind, t.Honey); Assert.AreEqual(7000, t.Since); Assert.IsNull(t.Bread); Assert.AreEqual(Treatloaf.HONEYED[kind], t.Title); Assert.AreEqual(kept, Treatloaf.OfHoney(t.Honey, t.Since)); } Assert.IsFalse(Treatloaf.Read(Treatloaf.Of(Bread(), 1)).Golden); Assert.IsFalse(Treatloaf.Read(Treatloaf.OfJam(1, 1)).Golden);
            Assert.IsNull(Treatloaf.OfHoney(-1, 1)); Assert.IsNull(Treatloaf.OfHoney(Honeying.KINDS, 1)); foreach (string junk in new[] { "honey:@5", "honey:x@5", "honey:99@5", "honey:-1@5", "honey:1", "honey:1@", "honey:1@-4" }) Assert.IsNull(Treatloaf.Read(junk), junk);
            var honey = Treatloaf.Read("honey:2@1000"); Assert.AreEqual("1 пряник", honey.Bits(1)); Assert.AreEqual("4 пряника", honey.Bits(4)); Assert.AreEqual("8 пряников", honey.Bits(8)); var told = new HashSet<string>(); for (long now = 1000; now < 90000; now += 20) told.Add(honey.Told(now)); Assert.AreEqual(Treatloaf.PIECES + 1, told.Count); Assert.IsTrue(told.Contains("Угощение от вас. Остался 1 пряник")); foreach (string s in told) Assert.IsFalse(s.Contains("кус") || s.Contains("разрежут"), s); for (int k = -5; k < 9; k++) Assert.Greater(Treatloaf.Thanked(k).Length, 8);
            int was = int.MaxValue; for (int gone = 0; gone <= Treatloaf.PIECES; gone++) { var pos = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Herds.Gbplate(new Sculpt(pos, new List<double>(), col, tri), gone % Honeying.KINDS, gone); int over = 0; double top = 0, high = 0; for (int k = 0; k < pos.Count; k += 3) { high = Math.Max(high, pos[k + 1]); bool jar = pos[k] > .026 || pos[k + 1] > .044; if (!jar && pos[k + 1] > .0095) over++; if (!jar) top = Math.Max(top, pos[k + 1]); Assert.That(pos[k], Is.InRange(-.090, .078), "it stays between the cups"); Assert.Less(Math.Abs(pos[k + 2]), .064); } Assert.LessOrEqual(over, was, gone + " gone"); was = over; if (gone == 0) Assert.Less(top, .040, "the heap is lower than the jar"); if (gone == Treatloaf.PIECES) Assert.Less(top, .0095, "crumbs"); Assert.Less(high, .066); Assert.IsTrue(col.TrueForAll(v => v >= 0 && v < 1.6)); }
            var life = new HouseLife(Rooms.Sample("bld_house_v0"), 5, false); var here = new List<object>(); for (int k = 0; k < 3; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } void Goes(double seconds, Action each = null) { for (double s = 0; s < seconds; s += DT) { life.Update(DT, here.Contains); each?.Invoke(); } } Goes(20); life.Serve(honey, 0, true); Goes(14); var said = new HashSet<string>(); life.List.ForEach(o => { if (o.Settled) said.Add(o.Does); }); Assert.IsTrue(said.Any(s => s.Contains("мёд") || s.Contains("пряник")), string.Join(", ", said)); life.Serve(honey, 2, true); said.Clear(); Goes(20, () => { foreach (var o in life.List) if (life.Eats(o)) said.Add(o.Does); }); Assert.IsTrue(said.Contains("ест пряник с вашим мёдом"), string.Join(", ", said));
            var b = new Building { T = "house", Loaf = Treatloaf.OfHoney(0, Construction.Clock() - 20) }; Assert.AreEqual("На столе пряники с вашим мёдом, осталось 7", BuildingCard.Adorned(b)); b.Loaf = Treatloaf.OfHoney(0, Construction.Clock() - 10 * 3600); Assert.AreEqual("На столе пряники с вашим мёдом, остался один", BuildingCard.Adorned(b));
        }

        [Test]
        public void TheHouseRemembersIt()
        {
            var r = new SceneRig(); var b = new Building { T = "house", I = 18, J = 13, Done = true, Prog = 1, Lvl = 1 }; r.sites.List.Add(b); r.sites.IndexBuildings(); var was = Construction.Clock; try
            {
                long now = 100000; Construction.Clock = () => now; Assert.AreEqual("", BuildingCard.Adorned(b)); b.Loaf = Treatloaf.Of(Bread(), now); Assert.AreEqual("На столе ваш каравай", BuildingCard.Adorned(b)); now += 100; Assert.AreEqual("На столе ваш каравай, осталось 5 кусков", BuildingCard.Adorned(b)); now += 50000; Assert.AreEqual("", BuildingCard.Adorned(b));
                var s = SaveGame.Capture(r.land, r.lands, new Earthworks(r.land, r.lands, new LandSurface(r.land)), r.sites, r.folk); Assert.AreEqual(b.Loaf, s.b.First(o => o.i == 18 && o.j == 13).loaf);
            }
            finally { Construction.Clock = was; }
        }
    }
}
