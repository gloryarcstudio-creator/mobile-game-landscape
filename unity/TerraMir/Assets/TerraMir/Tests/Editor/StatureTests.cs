using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1119: how large the animals are beside one another (Core/Stature)
    public class StatureTests
    {
        const double METRE = .42 / 1.7;         // a resident is .42 high
        static Dictionary<string, double> longest; static double Long(string type)
        {
            longest ??= BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/critters").bytes).GroupBy(b => b.Type).ToDictionary(g => g.Key, g => { var b = g.First(); double[] lo = { 9, 9, 9 }, hi = { -9, -9, -9 }; for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); var p = new[] { x, y, z }; for (int i = 0; i < 3; i++) { lo[i] = Math.Min(lo[i], p[i]); hi[i] = Math.Max(hi[i], p[i]); } } return Math.Max(hi[0] - lo[0], hi[2] - lo[2]); });
            return longest[type];
        }

        // (the model, its size, how long that part of the animal is in life)
        static readonly (string type, double size, double metres)[] ALL =
        {
            ("lns_body", Stature.LIONESS, 2.1), ("hyn_body", Stature.HYENA, 1.2), ("cht_body", Stature.CHEETAH, 1.0), ("ory_body", Stature.AARDVARK, 1.9), ("krk_body", Stature.CARACAL, .75), ("otc_body", Stature.EARS, .5), ("pgl_body", Stature.PANGOLIN, 1.0),
            ("srv_body", Stature.SERVAL, .8), ("fox", Stature.FOX, 1.0), ("atr_body", Stature.ANTEATER, 2.0), ("bear", Stature.BEAR, 2.0), ("ele_body", Stature.ELEPHANT, 3.0), ("cnd_body", Stature.CONDOR, 3.0),
        };

        [Test]
        public void NobodyIsMuchLargerThanLife()
        {
            foreach (var (type, size, metres) in ALL) { double more = Long(type) * size / (metres * METRE); Assert.Greater(more, 1.3, type); Assert.Less(more, 2.7, type); }
        }

        [Test]
        public void TheElephantIsTheLargestAndTheFoxShorterThanTheHyena()
        {
            double Of(string type) { var q = ALL.First(a => a.type == type); return Long(type) * q.size; }
            foreach (var (type, _, _) in ALL) if (type != "ele_body" && type != "cnd_body") Assert.Less(Of(type), Of("ele_body") * .8, type); Assert.Less(Of("fox"), Of("hyn_body")); Assert.Less(Of("otc_body"), Of("krk_body")); Assert.Less(Of("krk_body"), Of("cht_body")); Assert.Less(Of("cht_body"), Of("lns_body"));
            Assert.Greater(Lioness.SIZE * Long("lns_body"), Elephants.SIZE * Long("ele_body"), "as it was");
        }
    }
}
