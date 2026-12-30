using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U1152: a horse is one skin from its back to its knees, without a hole, and stands on four hooves
    public class FleshTests
    {
        sealed class Body
        {
            public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(); public int Count => P.Count / 3;
            // corners at one place are one here: along the edge of a patch each of the two colours has its own
            public Body(string type)
            {
                var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Assert.IsTrue(Herds.Shape(type, p, n, c, t), type); var at = new Dictionary<(double, double, double), int>(); var to = new int[p.Count / 3]; double sole = Enumerable.Range(0, to.Length).Min(k => p[k * 3 + 1]) + 1e-6;      // (not those it stands on)
                for (int k = 0; k < to.Length; k++) { var place = (Math.Round(p[k * 3], 8), Math.Round(p[k * 3 + 1], 8), Math.Round(p[k * 3 + 2], 8)); if (p[k * 3 + 1] < sole || !at.TryGetValue(place, out to[k])) { at[place] = to[k] = Count; for (int i = 0; i < 3; i++) { P.Add(p[k * 3 + i]); N.Add(n[k * 3 + i]); C.Add(c[k * 3 + i]); } } } T.AddRange(t.Select(k => to[k]));
            }
            // the pieces it is made of: for every corner the number of its piece
            public int[] Pieces()
            {
                var of = Enumerable.Range(0, Count).ToArray(); int Root(int k) { while (of[k] != k) k = of[k] = of[of[k]]; return k; } for (int t = 0; t < T.Count; t += 3) { of[Root(T[t])] = Root(T[t + 1]); of[Root(T[t + 1])] = Root(T[t + 2]); } return Enumerable.Range(0, Count).Select(Root).ToArray();
            }
            // the edges with a triangle on one side only
            public List<int> Open(int[] of, int piece)
            {
                var all = new HashSet<(int, int)>(); for (int t = 0; t < T.Count; t += 3) if (of[T[t]] == piece) for (int k = 0; k < 3; k++) all.Add((T[t + k], T[t + (k + 1) % 3])); return all.Where(e => !all.Contains((e.Item2, e.Item1))).Select(e => e.Item1).ToList();
            }
        }

        [TestCase("rs_hrs_body")] [TestCase("own_stb_body")]
        public void TheLegsGrowOutOfTheBody(string type)
        {
            var b = new Body(type); var of = b.Pieces(); int back = Enumerable.Range(0, b.Count).Where(k => b.P[k * 3 + 2] > -.05 && b.P[k * 3 + 2] < .05).OrderByDescending(k => b.P[k * 3 + 1]).First(); var skin = Enumerable.Range(0, b.Count).Where(k => of[k] == of[back]).ToList();
            foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) Assert.IsTrue(skin.Any(k => b.P[k * 3 + 1] < .215 && b.P[k * 3] * x > .03 && b.P[k * 3 + 2] * z > .10), type + ": the leg at " + x + " " + z + " is a part of its own");
            foreach (int k in b.Open(of, of[back])) Assert.Less(b.P[k * 3 + 1], .215, type + ": a hole in the hide");      // it is open where the finer skin of the shanks goes on
            foreach (int k in skin) Assert.IsTrue(skin.Count > 900 && Math.Abs(b.P[k * 3]) < .105, type);
        }

        [TestCase("rs_hrs_body")] [TestCase("own_stb_body")] [TestCase("own_crt_horse")]
        public void ItStandsOnFourHooves(string type)
        {
            var b = new Body(type); Assert.AreEqual(0, Enumerable.Range(0, b.Count).Min(k => b.P[k * 3 + 1]), 1e-6); foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 })
            {
                var sole = Enumerable.Range(0, b.Count).Where(k => b.P[k * 3 + 1] < 1e-6 && b.P[k * 3] * x > 0 && b.P[k * 3 + 2] * z > 0).ToList(); Assert.Greater(sole.Count, 8, type); Assert.AreEqual(Herds.FEET_X, Math.Abs(sole.Average(k => b.P[k * 3])), .004, type); Assert.AreEqual(Herds.FEET_Z, Math.Abs(sole.Average(k => b.P[k * 3 + 2])), .018, type);
            }
        }

        // Step U1153: cattle and deer. low: where the finer skin of the shanks goes on; x, z: the middle of a foot
        [TestCase("cow", .166, .0700, .1370, .1230)] [TestCase("clf_body", .144, .0500, .0955, .0855)] [TestCase("deer", .226, .0500, .1255, .1145)] [TestCase("der_body", .240, .0450, .1655, .1545)] [TestCase("rs_elk_body", .272, .0580, .1660, .1540)]
        public void CattleAndDeerAreOneSkinOnClovenHooves(string type, double low, double x, double before, double behind)
        {
            var b = new Body(type); var of = b.Pieces(); int back = Enumerable.Range(0, b.Count).GroupBy(k => of[k]).OrderByDescending(g => g.Count()).First().Key; var skin = Enumerable.Range(0, b.Count).Where(k => of[k] == of[back]).ToList(); Assert.Greater(skin.Count, 700, type);
            foreach (int k in b.Open(of, of[back])) Assert.IsTrue(b.P[k * 3 + 1] < low || b.P[k * 3 + 2] > .09 && b.P[k * 3 + 1] > .15, type + ": a hole in the hide at " + b.P[k * 3] + " " + b.P[k * 3 + 1] + " " + b.P[k * 3 + 2]);      // or where the finer skin of the head begins
            foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 })
            {
                double z = e > 0 ? before : -behind; Assert.IsTrue(skin.Any(k => b.P[k * 3 + 1] < low && Math.Abs(b.P[k * 3] - x * s) < .03 && b.P[k * 3 + 2] * e > .06), type + ": a leg of its own"); var sole = Enumerable.Range(0, b.Count).Where(k => b.P[k * 3 + 1] < 1e-6 && b.P[k * 3] * s > 0 && b.P[k * 3 + 2] * e > 0).ToList(); Assert.AreEqual(4, sole.Select(k => of[k]).Distinct().Count(), type + ": two claws, each with its wall and its sole");
                Assert.AreEqual(x, Math.Abs(sole.Average(k => b.P[k * 3])), .003, type); Assert.AreEqual(z, sole.Average(k => b.P[k * 3 + 2]), .008, type); foreach (int k in sole) Assert.Less(Math.Abs(b.P[k * 3 + 2] - z), .045, type);
            }
        }

        // Step U1154: those with paws: the finer skin of the feet goes on below low, that of the head above nape
        [TestCase("cat", .046, .090)] [TestCase("dog", .112, .195)] [TestCase("stick_dog", .086, .140)] [TestCase("fox", .088, .125)] [TestCase("lsy_cub", .066, .100)] [TestCase("wf_body", .128, 9)]
        public void CatsDogsAndFoxesStandOnFlatPaws(string type, double low, double nape)
        {
            var b = new Body(type); var of = b.Pieces(); int hide = Enumerable.Range(0, b.Count).Where(k => b.P[k * 3 + 2] < .02 && b.P[k * 3 + 1] > low).GroupBy(k => of[k]).OrderByDescending(g => g.Count()).First().Key; foreach (int k in b.Open(of, hide)) Assert.IsTrue(b.P[k * 3 + 1] < low || b.P[k * 3 + 2] > .005 && b.P[k * 3 + 1] > nape, type + ": a hole in the hide at " + b.P[k * 3] + " " + b.P[k * 3 + 1] + " " + b.P[k * 3 + 2]);
            Assert.AreEqual(0, Enumerable.Range(0, b.Count).Min(k => b.P[k * 3 + 1]), 1e-6, type); foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) { var sole = Enumerable.Range(0, b.Count).Where(k => b.P[k * 3 + 1] < 1e-6 && b.P[k * 3] * x > 0 && b.P[k * 3 + 2] * z > 0).ToList(); Assert.Greater(sole.Count, 6, type + ": it stands on a point"); Assert.Less(sole.Max(k => Math.Abs(b.P[k * 3])) - sole.Min(k => Math.Abs(b.P[k * 3])), .035, type); }
        }

        // Step U1155: the beasts of the wood
        [TestCase("boar_sow", .114, .150, .0500, .1010, .0970)] [TestCase("boar_pig", .076, .064, .0350, .0600, .0580)] [TestCase("rs_bis_body", .180, .400, .0800, .1320, .1260)]
        public void BoarsAndBisonAreOneSkinOnClovenHooves(string type, double low, double nape, double x, double before, double behind)
        {
            var b = new Body(type); var of = b.Pieces(); int hide = Enumerable.Range(0, b.Count).Where(k => b.P[k * 3 + 1] > low && b.P[k * 3 + 2] < .02).GroupBy(k => of[k]).OrderByDescending(g => g.Count()).First().Key; foreach (int k in b.Open(of, hide)) Assert.IsTrue(b.P[k * 3 + 1] < low || b.P[k * 3 + 2] > .06 && b.P[k * 3 + 1] > nape - .05, type + ": a hole in the hide at " + b.P[k * 3] + " " + b.P[k * 3 + 1] + " " + b.P[k * 3 + 2]);
            Assert.AreEqual(0, Enumerable.Range(0, b.Count).Min(k => b.P[k * 3 + 1]), 1e-6, type); foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 })
            {
                var sole = Enumerable.Range(0, b.Count).Where(k => b.P[k * 3 + 1] < 1e-6 && b.P[k * 3] * s > 0 && b.P[k * 3 + 2] * e > 0).ToList(); Assert.AreEqual(4, sole.Select(k => of[k]).Distinct().Count(), type + ": two claws, each with a sole"); Assert.AreEqual(x, Math.Abs(sole.Average(k => b.P[k * 3])), .004, type); Assert.AreEqual(e > 0 ? before : -behind, sole.Average(k => b.P[k * 3 + 2]), .014, type);
            }
        }

        [TestCase("bear")] [TestCase("hare")] [TestCase("rabbit1")] [TestCase("badger")] [TestCase("capybara")] [TestCase("cht_body")] [TestCase("srv_body")] [TestCase("krk_body")] [TestCase("klp_body")]
        public void BearsAndHaresStandOnFlatPaws(string type)
        {
            var b = new Body(type); Assert.AreEqual(0, Enumerable.Range(0, b.Count).Min(k => b.P[k * 3 + 1]), 1e-6, type); foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) Assert.Greater(Enumerable.Range(0, b.Count).Count(k => b.P[k * 3 + 1] < 1e-6 && b.P[k * 3] * x > 0 && b.P[k * 3 + 2] * z > 0), 5, type + ": it stands on a point");
        }

        // Step U1156: legs that swing by themselves are one skin down to toes or a hoof, closed all round, and stand flat
        [TestCase("lynx_leg", .078)] [TestCase("raccoon_leg", .069)] [TestCase("lnc_leg", .208)] [TestCase("bbn_limb", .188)] [TestCase("otc_leg", .082)] [TestCase("tpr_leg", .306)] [TestCase("atr_leg_f", .256)] [TestCase("atr_leg_h", .256)] [TestCase("bbn_squat", .020)] [TestCase("rs_osl_leg", .202)] [TestCase("zbr_leg", .250)] [TestCase("imp_leg", .345)] [TestCase("roe_leg", .270)] [TestCase("okp_leg", .305)] [TestCase("wtg_leg", .150)] [TestCase("rhn_leg", .1985)] [TestCase("jgr_leg", .248)] [TestCase("leo_leg", .148)] [TestCase("kdu_leg", 1)] [TestCase("dkd_leg", 1)] [TestCase("own_ibx_lowfore", .099)] [TestCase("own_ibx_lowhind", .099)]
        public void AHangingLegStandsFlatAndHasNoHole(string type, double foot)
        {
            var b = new Body(type); Assert.AreEqual(-foot, Enumerable.Range(0, b.Count).Min(k => b.P[k * 3 + 1]), 1e-6, type); Assert.Greater(Enumerable.Range(0, b.Count).Count(k => b.P[k * 3 + 1] < -foot + 1e-6), 8, type); var of = b.Pieces(); int skin = Enumerable.Range(0, b.Count).GroupBy(k => of[k]).OrderByDescending(g => g.Count()).First().Key; foreach (int k in b.Open(of, skin)) Assert.Less(b.P[k * 3 + 1], -foot * .80, type + ": a hole in the leg");
        }

        // the mouflon with its saddle; a badger's bands and a raccoon's mask end in a line
        [TestCase("badger", 1.6, .30)] [TestCase("raccoon_head", 1.6, .30)] [TestCase("mfl_body", 1.7, .42)] [TestCase("zbr_body", 1.6, .30)] [TestCase("zbr_head", 1.6, .30)] [TestCase("zbr_leg", 1.6, .30)]
        public void BandsMasksAndSaddlesHaveALineForTheirEdge(string type, double light, double dark)
        {
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Herds.Shape(type, p, n, c, t); double Bright(int k) => c[k * 3] + c[k * 3 + 1] + c[k * 3 + 2]; int mixed = 0, pale = 0; for (int k = 0; k < t.Count; k += 3) { var b = Enumerable.Range(0, 3).Select(i => Bright(t[k + i])).ToList(); if (b.Min() > light) pale++; if (b.Max() > light && b.Min() < dark) mixed++; } Assert.Greater(pale, 60, type); Assert.LessOrEqual(mixed, type == "raccoon_head" ? 32 : 24, type);      // (its ears are dark inside a pale rim)
        }

        [Test]
        public void TheLegsOfTheRoeReachIntoItsBody()
        {
            foreach (string type in new[] { "roe_doe", "roe_fawn" }) { var b = new Body(type); double up = type == "roe_fawn" ? .035 : 0; foreach (var hip in Roe.HIP) Assert.IsTrue(Enumerable.Range(0, b.Count).Any(k => Math.Abs(b.P[k * 3] - hip[0]) < .02 && Math.Abs(b.P[k * 3 + 2] - hip[1]) < .025 && b.P[k * 3 + 1] < .275 + up), type + ": air above a leg"); }
            var leg = new Body("roe_leg"); Assert.AreEqual(-.270, Enumerable.Range(0, leg.Count).Min(k => leg.P[k * 3 + 1]), 1e-6);
        }

        // Step U1161: hyenas, wild dogs and lion cubs: a body and a head of one closed skin, the same on both sides, with a round ear on each
        [TestCase("hyn_body", .118)] [TestCase("hyn_head", .09)] [TestCase("lcn_body", .050)] [TestCase("lcn_head", .043)] [TestCase("lnc_body", .125)]
        [TestCase("bbn_body", .078)] [TestCase("bbn_head", .043)] [TestCase("otc_body", .050)] [TestCase("otc_head", .031)]
        public void ThePacksAreOfOneClosedSkin(string type, double broad)
        {
            var b = new Body(type); var of = b.Pieces(); int skin = Enumerable.Range(0, b.Count).GroupBy(k => of[k]).OrderByDescending(g => g.Count()).First().Key; Assert.IsEmpty(b.Open(of, skin), type + ": a hole");
            var side = Enumerable.Range(0, b.Count).Where(k => of[k] == skin).Select(k => b.P[k * 3 + 2]).ToList(); Assert.AreEqual(-side.Min(), side.Max(), .003, type); Assert.That(side.Max(), Is.InRange(broad * .7, broad), type);      // these look along x
        }

        // Step U1162: the great beasts of the warm land. The elephant's head is a finer net than its body: only there, under the ears, may a skin have an edge
        [TestCase("ele_body", .150, .235)] [TestCase("ele_leg", 9, 9)] [TestCase("bgm_body", 9, 9)] [TestCase("bgm_head", 9, 9)] [TestCase("bgm_jaw", 9, 9)] [TestCase("grf_body", 9, 9)] [TestCase("grf_leg", 9, 9)]
        public void TheGreatBeastsHaveNoHoles(string type, double from, double to)
        {
            var b = new Body(type); var of = b.Pieces(); foreach (int skin in Enumerable.Range(0, b.Count).GroupBy(k => of[k]).Where(g => g.Count() > 500).Select(g => g.Key)) foreach (int k in b.Open(of, skin)) Assert.That(b.P[k * 3], Is.InRange(from, to), type + ": a hole");
        }
        // step U1164: the tapirs and the anteater, which look along z: the net of the head reaches into the one of the body
        [TestCase("tpr_mother", .308, .390)] [TestCase("tpr_calf", .308, .390)] [TestCase("atr_body", .376, .436)] [TestCase("own_cml_body", 9, 9)] [TestCase("own_cml_calf", 9, 9)] [TestCase("own_cml_head", .09, .22)] [TestCase("own_cml_calfhead", .09, .22)] [TestCase("own_cml_upfore", 9, 9)] [TestCase("own_cml_lowfore", 9, 9)] [TestCase("own_cml_uphind", 9, 9)] [TestCase("own_cml_lowhind", 9, 9)] [TestCase("own_rdr_body", 9, 9)] [TestCase("own_rdr_bull", .07, .18)] [TestCase("own_rdr_calf", .07, .18)] [TestCase("own_mrm_body", 9, 9)] [TestCase("own_mrm_head", 9, 9)] [TestCase("own_mrm_arm", 9, 9)] [TestCase("own_mrm_leg", 9, 9)] [TestCase("own_jrb_body", 9, 9)] [TestCase("own_jrb_head", 9, 9)] [TestCase("brd_body", 9, 9)] [TestCase("brd_head", 9, 9)] [TestCase("ltg_body", 9, 9)] [TestCase("pka_body", 9, 9)] [TestCase("glg_body", 9, 9)] [TestCase("souslik", 9, 9)] [TestCase("srk_body", 9, 9)] [TestCase("xrs_body", 9, 9)] [TestCase("dkb_body", 9, 9)] [TestCase("gsl_seal", 9, 9)] [TestCase("dmn_body", 9, 9)] [TestCase("sng_body", 9, 9)] [TestCase("pgl_badger", 9, 9)] [TestCase("wf_head", 9, 9)] [TestCase("own_dsg_grey", .052, .154)] [TestCase("own_dsg_red", .052, .154)] [TestCase("own_dsg_fore", 9, 9)] [TestCase("own_dsg_hind", 9, 9)] [TestCase("own_ibx_body", 9, 9)] [TestCase("own_ibx_billy", 9, 9)] [TestCase("own_ibx_nanny", 9, 9)] [TestCase("own_ibx_kid", 9, 9)] [TestCase("own_ibx_upfore", 9, 9)] [TestCase("own_ibx_uphind", 9, 9)] [TestCase("cmp_body", 9, 9)] [TestCase("klb_body", 9, 9)] [TestCase("hwl_body", 9, 9)] [TestCase("hwl_head", 9, 9)] [TestCase("kpc_body", 9, 9)] [TestCase("kpc_head", 9, 9)] [TestCase("slv_body", 9, 9)] [TestCase("slv_head", 9, 9)] [TestCase("mng_body", 9, 9)] [TestCase("ory_body", 9, 9)] [TestCase("kln_body", 9, 9)] [TestCase("arm_body", 9, 9)] [TestCase("squirrel", 9, 9)] [TestCase("hedgehog", 9, 9)] [TestCase("otter", 9, 9)] [TestCase("beaver", 9, 9)]
        public void WhereTwoNetsMeetTheyReachIntoOneAnother(string type, double from, double to)
        {
            var b = new Body(type); var of = b.Pieces(); foreach (int skin in Enumerable.Range(0, b.Count).GroupBy(k => of[k]).Where(g => g.Count() > 500).Select(g => g.Key)) { var open = b.Open(of, skin).Where(k => b.P[k * 3 + 2] < from || b.P[k * 3 + 2] > to).ToList(); Assert.AreEqual(0, open.Count, type + ": holes at " + string.Join(", ", open.Take(12).Select(k => $"{b.P[k * 3]:F4} {b.P[k * 3 + 1]:F4} {b.P[k * 3 + 2]:F4}"))); }
        }
        // step U1165: the small beasts stand on their soles, all four
        [TestCase("arm_body", 0)] [TestCase("squirrel", 0)] [TestCase("hedgehog", 0)] [TestCase("pka_body", 0)] [TestCase("beaver", 0)] [TestCase("otter", .041)]
        public void TheSmallBeastsStandOnTheirSoles(string type, double foot)
        {
            var b = new Body(type); var of = b.Pieces(); int skin = Enumerable.Range(0, b.Count).GroupBy(k => of[k]).OrderByDescending(g => g.Count()).First().Key; Assert.AreEqual(-foot, Enumerable.Range(0, b.Count).Min(k => b.P[k * 3 + 1]), .0015, type);
            foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) Assert.Greater(Enumerable.Range(0, b.Count).Count(k => of[k] == skin && b.P[k * 3] * x > 0 && (b.P[k * 3 + 2] - .015) * z > 0 && b.P[k * 3 + 1] < -foot + .0040), 2, type + ": a foot in the air");
        }
        // their patches are pieces of their own that lie close on the skin, none on another
        [TestCase("grf_body", 40)] [TestCase("grf_leg", 24)]
        public void TheGiraffesPatchesLieOnItsSkin(string type, int least)
        {
            var b = new Body(type); var of = b.Pieces(); var skin = Enumerable.Range(0, b.Count).GroupBy(k => of[k]).OrderByDescending(g => g.Count()).First().ToList(); int patches = 0;
            foreach (var g in Enumerable.Range(0, b.Count).GroupBy(k => of[k]).Where(g => g.Count() > 6 && g.Count() < 60)) { int mid = g.OrderBy(k => g.Sum(j => Far(b, j, k))).First(); if (b.C[mid * 3] < .3 || b.C[mid * 3] > .55 || b.C[mid * 3 + 1] > .30) continue; patches++; Assert.Less(skin.Min(k => Far(b, k, mid)), .016, type); }
            Assert.GreaterOrEqual(patches, least, type);
        }
        static double Far(Body b, int i, int k) { double x = b.P[i * 3] - b.P[k * 3], y = b.P[i * 3 + 1] - b.P[k * 3 + 1], z = b.P[i * 3 + 2] - b.P[k * 3 + 2]; return Math.Sqrt(x * x + y * y + z * z); }

        [Test]
        public void APatchHasALineForItsEdge()
        {
            // black and white meet along an edge where two corners share a place, and no triangle is half black and half white
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Herds.Shape("cow", p, n, c, t); double Bright(int k) => c[k * 3] + c[k * 3 + 1] + c[k * 3 + 2]; int mixed = 0, all = 0; for (int k = 0; k < t.Count; k += 3) { if (p[t[k] * 3 + 1] < .19) continue; var b = Enumerable.Range(0, 3).Select(i => Bright(t[k + i])).ToList(); all++; if (b.Max() > 1.2 && b.Min() < .3) mixed++; } Assert.Greater(all, 2000); Assert.AreEqual(0, mixed);
        }

        [TestCase("rs_hrs_head", .075, -9)] [TestCase("own_stb_head", .075, -9)] [TestCase("der_head", .185, -9)] [TestCase("rs_elk_head", -9, .080)]
        public void TheHeadIsOneSkinAndTheSameOnBothSides(string type, double neck, double nape)
        {
            var b = new Body(type); var of = b.Pieces(); var skin = Enumerable.Range(0, b.Count).GroupBy(k => of[k]).OrderByDescending(g => g.Count()).First().ToList(); foreach (int k in b.Open(of, of[skin[0]])) Assert.IsTrue(b.P[k * 3 + 1] < neck || b.P[k * 3 + 2] < nape, type + ": a hole in the face");
            double left = skin.Where(k => b.P[k * 3 + 1] > .08).Min(k => b.P[k * 3]), right = skin.Where(k => b.P[k * 3 + 1] > .08).Max(k => b.P[k * 3]); Assert.AreEqual(-left, right, .003, type); Assert.That(right, Is.InRange(.030, .055), type);
        }
    }
}
