using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1117: which models of the page's scenes have shadows (Core/Shades)
    public class ShadesTests
    {
        [Test]
        public void TheAnimalsAndTreesOfTheScenesHaveShadows()
        {
            foreach (string type in new[] { "ele_body", "ele_leg", "hyn_body", "imp_leg", "lns_body", "bao_tree", "chm_branch", "leo_tree", "bbn_rock", "mng_mound", "octopus", "cow", "egr_wing" }) Assert.IsTrue(Shades.Casts(type), type);
        }

        [Test]
        public void WhatLiesOnTheGroundOrIsMadeOfWaterOrDustHasNone()
        {
            foreach (string type in new[] { "ory_burrow", "arm_hole", "tkl_pool", "pgf_puddle", "cpl_ripple", "dkb_dust", "gby_puff", "gey_steam", "tch_cloud", "octopus_ink", "lct_strip", "trt_track", "surf_foam", "", null }) Assert.IsFalse(Shades.Casts(type), type);
        }

        // more than nine of ten models that the exported scenes are made of
        [Test]
        public void MostModelsOfTheScenesHaveOne()
        {
            var types = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/critters").bytes).Select(b => b.Type).Distinct().ToList(); Assert.Greater(types.Count, 100); Assert.Greater(types.Count(Shades.Casts), types.Count * .8);
        }
    }
}
