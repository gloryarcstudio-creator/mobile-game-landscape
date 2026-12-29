// What animals carry and catch, drawn anew in step U1103 (Core/Morsels).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class MorselsTests
    {
        static double[] Bounds(IReadOnlyList<double> p) { var r = new double[6]; for (int i = 0; i < 3; i++) { r[i] = double.MaxValue; r[i + 3] = double.MinValue; for (int k = i; k < p.Count; k += 3) { r[i] = Math.Min(r[i], p[k]); r[i + 3] = Math.Max(r[i + 3], p[k]); } } return r; }
        static double[] Page(string type) { var b = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).First(x => x.Type == type); var p = new List<double>(); for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); p.Add(x); p.Add(y); p.Add(z); } return Bounds(p); }
        static List<double> Made(string type, out int triangles) { var p = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Herds.Shape(type, p, new List<double>(), new List<double>(), tri), type); triangles = tri.Count / 3; return p; }

        // bills, jaws and claws hold them where the page's were
        [TestCase("kingfisher_fish")] [TestCase("otter_fish")] [TestCase("pelican_fish")] [TestCase("tern_fish")] [TestCase("sku_fish")] [TestCase("nod_fish")] [TestCase("pgz_fish")] [TestCase("rfh_fish")] [TestCase("glt_fish")] [TestCase("pfn_fish")] [TestCase("wtn_fish")]
        [TestCase("trb_fish")] [TestCase("krl_fish")] [TestCase("fox_mouse")] [TestCase("kestrel_vole")] [TestCase("sov_prey")] [TestCase("lsy_mouse")] [TestCase("srv_mouse")] [TestCase("srv_bird")] [TestCase("prg_prey")] [TestCase("ah_ant")] [TestCase("lct_ant")] [TestCase("atr_bug")]
        [TestCase("drg_grub")] [TestCase("hoopoe_grub")] [TestCase("olp_larva")] [TestCase("kkn_food")] [TestCase("blackbird_worm")] [TestCase("chm_fly")] [TestCase("gko_fly")] [TestCase("srp_prey")] [TestCase("raccoon_food")] [TestCase("tease_bone")] [TestCase("kry_cheese")] [TestCase("jy_acorn")]
        public void AsLargeAsThePagesAndNotTooHeavy(string type)
        {
            double[] was = Page(type), now = Bounds(Made(type, out int n)); double most = Math.Max(was[3] - was[0], Math.Max(was[4] - was[1], was[5] - was[2])); string all = type + " " + string.Join(" ", was.Select(v => Math.Round(v * 1000))) + " | " + string.Join(" ", now.Select(v => Math.Round(v * 1000)));
            for (int i = 0; i < 6; i++) Assert.AreEqual(was[i], now[i], .24 * most, all); Assert.Less(n, type == "ah_ant" || type == "lct_ant" ? 420 : type == "raccoon_food" ? 3600 : type == "pfn_fish" || type == "wtn_fish" ? 1800 : 1300, type); Assert.Greater(n, 100, type);
        }
    }
}
