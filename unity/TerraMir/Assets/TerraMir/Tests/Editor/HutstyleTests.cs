// Step U1223 (Core/Hutstyle): the round huts as the player likes them.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class HutstyleTests
    {
        const string HUT = "bld_palm_small"; static IEnumerable<Homestyle.Part> Parts => Enum.GetValues(typeof(Homestyle.Part)).Cast<Homestyle.Part>();
        static Rooms.Plan Room(int taste) { var p = Rooms.Sample(HUT).With(0, 0); p.Taste = taste; return p; }
        static (List<double> pos, List<double> col) Drawn(int taste)
        {
            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); var m = new Sculpt(pos, nor, col, tri); var p = Room(taste); Herds.Roomthings(m, p); Herds.Hutwalls(m, p); Assert.IsTrue(pos.Concat(nor).All(q => !double.IsNaN(q)) && col.TrueForAll(q => q >= 0 && q < 4)); int n = pos.Count / 3; Assert.IsTrue(tri.TrueForAll(q => q >= 0 && q < n)); Assert.Less(tri.Count / 3, 60000);
            for (int k = 0; k < pos.Count; k += 3) { double far = 0; for (int side = 0; side < Rooms.SIDES; side++) far = Math.Max(far, pos[k] * Math.Sin(Rooms.Facing(side)) + pos[k + 2] * Math.Cos(Rooms.Facing(side))); Assert.LessOrEqual(far, Rooms.HUTWALL + .035); Assert.LessOrEqual(pos[k + 1], Rooms.TALL + .02); }
            // what is painted on the board looks into the room
            for (int t = 0; t < tri.Count; t += 3) { int a = tri[t], b = tri[t + 1], c = tri[t + 2]; double[] P(int k) => new[] { pos[k * 3], pos[k * 3 + 1], pos[k * 3 + 2] }; double[] u = P(a), v = P(b), w = P(c); if (u[1] < Rooms.TALL - .09 || nor[a * 3] * u[0] + nor[a * 3 + 2] * u[2] > -.1) continue; double nx = (v[1] - u[1]) * (w[2] - u[2]) - (v[2] - u[2]) * (w[1] - u[1]), nz = (v[0] - u[0]) * (w[1] - u[1]) - (v[1] - u[1]) * (w[0] - u[0]); if (nx * nx + nz * nz > 1e-14) Assert.GreaterOrEqual(nx * nor[a * 3] + nz * nor[a * 3 + 2], -1e-9, "taste " + taste); }
            return (pos, col);
        }

        [Test]
        public void EveryChoiceIsSeen()
        {
            var was = Drawn(0); var p = Room(0); Assert.IsFalse(Homestyle.Has(p, Homestyle.Part.Chairs)); foreach (var part in Parts.Where(q => Homestyle.Has(p, q)))
            {
                Assert.IsNotEmpty(Homestyle.Names(p)[(int)part]); var looks = new HashSet<string>(); for (int k = 1; k <= Homestyle.Choices(part); k++)
                {
                    var now = Drawn(Homestyle.With(0, part, k)); if (part == Homestyle.Part.Pattern) Assert.Greater(now.pos.Count, was.pos.Count); else CollectionAssert.AreEqual(was.pos, now.pos, "only the colour of " + part); looks.Add(now.pos.Count + string.Join(",", now.col.Where((_, q) => q % 7 == 0).Select(q => (int)(q * 999)))); Assert.IsFalse(was.col.SequenceEqual(now.col), part + " " + k);
                }
                Assert.AreEqual(Homestyle.Choices(part), looks.Count, "every " + part + " looks another way");
            }
            Assert.AreEqual(5, Parts.Count(q => Homestyle.Has(p, q))); Assert.AreEqual(Homestyle.PATTERNS.Length, Homestyle.Patterns(p).Length); Assert.AreEqual(Homestyle.PARTS, Homestyle.Names(p).Length); Assert.AreSame(Homestyle.NAMES, Homestyle.Names(Rooms.Sample("bld_house_v0")));
        }

        [Test]
        public void ItsRowsAndItsLuck()
        {
            var p = Room(0); var luck = new Random(5); var seen = new HashSet<int>(); foreach (var part in Parts.Where(q => q != Homestyle.Part.Pattern && Homestyle.Has(p, q))) { p.Taste = 0; var row = Homestyle.Row(p, part); Assert.AreEqual(Homestyle.Own(p, part), row[0]); Assert.Greater(row.Length, 3); foreach (int c in row) { p.Taste = Homestyle.With(0, part, Homestyle.Pick(p, part, c)); Assert.AreEqual(c, Homestyle.Now(p, part)); } }
            p.Taste = 0; for (int n = 0; n < 60; n++) { int taste = Homestyle.Chance(p, luck); seen.Add(taste); var q = Room(taste); foreach (var part in Parts.Where(x => x != Homestyle.Part.Pattern && Homestyle.Has(p, x))) CollectionAssert.Contains(Homestyle.Row(p, part), Homestyle.Now(q, part), "one of the colours that are offered"); Assert.AreEqual(0, Homestyle.Get(taste, Homestyle.Part.Chairs)); } Assert.Greater(seen.Count, 40);
            var b = new Building { T = "house", Taste = 5 }; Assert.AreEqual(5, Rooms.Furnished(Rooms.Sample(HUT), null, b).Taste); Assert.AreEqual(0, Rooms.Sample(HUT).Taste, "another plan");
        }
    }
}
