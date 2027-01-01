// Step U1249: the storytellers' court. The fables are short enough for the card and their figures stay over the painted screen; the benches are where the scene takes them to be and nobody walks through one; a neighbour tells a
// fable from its first line to its last, others sit down, listen and go again, and two troupes share the courts between them.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class FableTests
    {
        // the court as it is drawn: the page's triangles that are left and the game's own things
        static float[] Walls(string only)
        {
            using (var rd = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("TerraMir/village455").bytes)))
            {
                bool indexed = Encoding.ASCII.GetString(rd.ReadBytes(4)) == "V451"; int models = rd.ReadInt32(); for (int k = 0; k < models; k++)
                {
                    string key = Encoding.UTF8.GetString(rd.ReadBytes(rd.ReadInt32())); int n = rd.ReadInt32(), m = indexed ? rd.ReadInt32() : n; var v = new float[n * 11]; for (int j = 0; j < v.Length; j++) v[j] = rd.ReadSingle(); var at = new int[m]; for (int j = 0; j < m; j++) at[j] = indexed ? rd.ReadUInt16() : j; if (key != only) continue;
                    var p = at.SelectMany(t => new[] { v[t * 11], v[t * 11 + 1], v[t * 11 + 2] }).ToArray(); var c = at.SelectMany(t => new[] { v[t * 11 + 8], v[t * 11 + 9], v[t * 11 + 10] }).Select(q => (float)Evening.ToLinear(q)).ToArray(); var rest = new List<int>(); var pos = new List<double>(); var tri = new List<int>();
                    Assert.IsTrue(Fittings.Strip(key, p, c, rest, pos, new List<double>(), new List<double>(), tri)); return rest.SelectMany(q => new[] { p[q * 3], p[q * 3 + 1], p[q * 3 + 2] }).Concat(tri.SelectMany(q => new[] { (float)pos[q * 3], (float)pos[q * 3 + 1], (float)pos[q * 3 + 2] })).Select((h, k) => k % 3 == 1 ? h + (float)Festivities.Rise(key) : h).ToArray();
                }
            }
            return null;
        }
        static (double Low, double High, double Wide) Size(int kind) { var p = new List<double>(); Assert.IsTrue(Herds.Cutface(kind, p, new List<double>(), new List<double>(), new List<int>())); return (p.Where((v, k) => k % 3 == 1).Min(), p.Where((v, k) => k % 3 == 1).Max(), p.Where((v, k) => k % 3 == 0).Max(Math.Abs)); }

        [Test]
        public void TheFablesAreToldInShortLines()
        {
            Assert.AreEqual(10, Fables.ALL.Length); Assert.AreEqual(10, Fables.ALL.Select(t => t.Name).Distinct().Count()); Assert.AreEqual(10, Fables.ALL.Select(t => t.Cover).Distinct().Count(), "each has its own picture"); foreach (var t in Fables.ALL)
            {
                Assert.That(t.Lines.Length, Is.InRange(5, 8), t.Name); Assert.Less(t.Name.Length, 24); Assert.IsTrue(t.Lines.Any(l => l.Fun), t.Name + ": something to laugh at"); foreach (var l in t.Lines)
                {
                    Assert.That(l.Text.Length, Is.InRange(20, 100), l.Text); Assert.IsTrue(l.Text.EndsWith(".") || l.Text.EndsWith("!") || l.Text.EndsWith("?"), l.Text); Assert.IsFalse(l.Text.Contains('—') || l.Text.Contains("  "), l.Text); Assert.That(Fables.Lasts(l), Is.InRange(3.5, 12)); Assert.That(l.Who.Length, Is.InRange(1, 6), l.Text);
                    foreach (var c in l.Who) { Assert.That(c.Kind, Is.InRange(0, Herds.CUTS - 1)); Assert.That(Math.Abs(c.X), Is.LessThan(Fableyard.HALF - .01), l.Text); Assert.Contains(c.Does, Fables.DOINGS); }
                }
            }
            var used = new HashSet<int>(Fables.ALL.SelectMany(t => t.Lines).SelectMany(l => l.Who).Select(c => c.Kind)); Assert.AreEqual(Herds.CUTS, used.Count, "every figure has a part");
        }

        // from the first line to the bows: they come up from behind the screen, stay over it and under the canopy, and nobody leaps
        [Test]
        public void TheFiguresStayOverTheScreen()
        {
            var size = Enumerable.Range(0, Herds.CUTS).Select(Size).ToArray(); foreach (var tale in Fables.ALL)
            {
                var p = new Playlet(); p.Begin(tale); p.Step(); int lines = 0; double bows = 0; var was = new Dictionary<Playlet.Doll, double[]>(); for (int n = 0; n < 4000 && bows < 4; n++)
                {
                    p.Update(.05); if (p.Over) bows += .05; else if (p.Left <= 0) { lines++; p.Step(); } Assert.LessOrEqual(p.Dolls.GroupBy(d => d.Kind).Select(g => g.Count()).DefaultIfEmpty(0).Max(), 4, tale.Name);
                    foreach (var d in p.Dolls)
                    {
                        double y = Playlet.High(d); string at = tale.Name + " line " + p.Line + " figure " + d.Kind; if (d.Up >= 1 && d.Now?.Does != "dive") Assert.Greater(y + size[d.Kind].High * d.Size, .004, at + " is seen"); Assert.Less(Math.Abs(d.X) + size[d.Kind].Wide * d.Size, Fableyard.HALF + .075, at + " beside the screen"); Assert.Less(Fableyard.TOP + y + size[d.Kind].High * d.Size * d.Grown, .83, at + " under the canopy");
                        if (was.TryGetValue(d, out var q)) { Assert.Less(Math.Abs(d.X - q[0]), .012, at + " leaps"); Assert.Less(Math.Abs(y - q[1]), .11, at + " leaps up"); } was[d] = new[] { d.X, y };
                    }
                }
                Assert.AreEqual(tale.Lines.Length, lines, tale.Name); Assert.IsTrue(p.Over);
            }
        }

        [TestCase("bld_songcourt"), TestCase("bld_songcourt2")]
        public void BenchesStandThereAndNobodyWalksThroughOne(string key)
        {
            var walls = Walls(key); Assert.NotNull(walls, key); double Under(double u, double w, double from) { double d = SwallowNest.Ray(walls, u, from, w, 0, -1, 0, from + .1); return double.IsInfinity(d) || d > from + .1 ? 0 : from - d; }
            foreach (var s in Fableyard.SEAT) Assert.AreEqual(Fableyard.DECK + Fableyard.SITS, Under(s[0] + .01, s[1], .60), .030, key + ": a cushion at " + s[0] + "," + s[1]); Assert.AreEqual(Fableyard.STAGE, Under(Fableyard.TELLS[0] + .013, Fableyard.TELLS[1] + .017, .60), .012, key + ": the stage");
            for (int g = 0; g < 3; g++) for (int k = -1; k < Fableyard.SEATS; k++)
            {
                var way = Fableyard.Way(g, k, out double far); Assert.Greater(way.Length, 1); Assert.Less(far, k < 0 ? 4.6 : 4.2, $"{g} to {k}"); double sum = 0; for (int q = 1; q < way.Length; q++) for (double t = 0; t <= 1; t += .1)
                {
                    double u = way[q - 1][0] + (way[q][0] - way[q - 1][0]) * t, w = way[q - 1][1] + (way[q][1] - way[q - 1][1]) * t; if (t == 0) sum += TerraMath.JsHypot(way[q][0] - way[q - 1][0], way[q][1] - way[q - 1][1]); if (Math.Abs(u) > .80 || w > .80) continue; foreach (double side in new[] { -.045, .045 }) { bool over = Math.Abs(way[q][0] - way[q - 1][0]) > Math.Abs(way[q][1] - way[q - 1][1]); double a = u + (over ? 0 : side), b = w + (over ? side * .6 : 0), y = Under(a, b, .60); Assert.Less(y, Fableyard.Lift(u, w) + .060, $"{key}: from {g} to {k} at {a:F2},{b:F2}"); }
                }
                Assert.AreEqual(far, sum, .02); if (k >= 0) { var end = way[way.Length - 1]; Assert.Less(TerraMath.JsHypot(end[0] - Fableyard.SEAT[k][0], end[1] - Fableyard.SEAT[k][1]), .34, "one step to the cushion " + k); }
            }
        }

        static SceneRig Village(out Fablelife s, int courts = 1, Kids kids = null, Action<SceneRig> before = null)
        {
            var rig = new SceneRig(); for (int k = 0; k < courts; k++) rig.sites.List.Add(new Building { T = Fableyard.KIND, I = 18 + 5 * k, J = 13, Done = true, Prog = 1, Lvl = 1 }); rig.sites.IndexBuildings(); before?.Invoke(rig); s = new Fablelife(rig.land, rig.lands, rig.sites, rig.folk, kids); rig.Wire(s, 91); return rig;
        }
        // where everyone is drawn: nobody leaps, hands reach what they hold
        static void Look(SceneRig rig, Fablelife s, Dictionary<object, double[]> was, double t)
        {
            foreach (var who in was.Keys.ToList()) if (!s.Actors.Exists(a => a.St != "way" && (ReferenceEquals(a.F, who) || ReferenceEquals(a.H, who)))) was.Remove(who); foreach (var a in s.Actors)
            {
                if (a.St == "way") continue; double x = a.H != null ? a.H.X : a.F.X, z = a.H != null ? a.H.Z : a.F.Z, y = rig.land.StandY(x, z) + (a.H != null ? a.H.Hop : a.F.SitY); object who = a.H ?? (object)a.F; string at = $"{(a.Host ? "the teller" : "seat " + a.K)} {a.St} at {t:F1} s {a.U:F2},{a.V:F2}"; if (was.TryGetValue(who, out var q)) { Assert.Less(TerraMath.JsHypot(x - q[0], z - q[1]), .085, at + " leaps"); Assert.Less(Math.Abs(y - q[2]), .13, at + " leaps up or down"); } was[who] = new[] { x, z, y };
                if (a.F == null) continue; s.Grasp(a.F, out var right, out var left); foreach (var (g, side) in new[] { (right, -1), (left, 1) }) if (g.HasValue) Assert.Less(Math.Sqrt(Math.Pow(g.Value.X - side * Grips.ARM_X, 2) + Math.Pow(g.Value.Y - Grips.ARM_Y, 2) + Math.Pow(g.Value.Z, 2)), Grips.REACH + .005, at + ": out of reach");
            }
        }

        [TestCase(false), TestCase(true)]
        public void AFableIsToldToItsEnd(bool ledge)
        {
            var rig = Village(out var s, before: r => { if (!ledge) return; for (int j = 9; j < 20; j++) for (int i = 14; i < 25; i++) { int c = r.land.Idx(i, j); if (i >= 18 && i < 20 && j >= 13 && j < 15) continue; if (r.land.Obj[c] != 0 && r.land.Obj[c] < 10) r.land.Obj[c] = 0; r.land.Heights[c]++; } });
            var was = new Dictionary<object, double[]>(); var lines = new HashSet<string>(); int most = 0, ended = -1; bool clapped = false; s.Ended += k => ended = k; Assert.IsTrue(s.Start(), s.Why); double t = 0; for (; t < 620 && s.On; t += .05)
            {
                rig.folk.Update(.05, t); s.Update(.05, t); Look(rig, s, was, t); most = Math.Max(most, s.Listening); if (s.Show == "tell") { lines.Add(s.Play.Now.Text); Assert.AreEqual(s.Play.Now.Text, s.Tells(0)); Assert.IsTrue(s.Says(s.Teller.F).Contains(s.Name)); } clapped |= s.Show == "bow" && s.Actors.Any(a => !a.Host && s.Says(a.F) == "хлопает рассказчику");
                if (s.On && s.Listening == 1) Assert.IsFalse(s.Tells(1).Contains(": "), s.Tells(1));
            }
            Assert.IsFalse(s.On, "it ends by itself"); Assert.GreaterOrEqual(ended, 0); Assert.GreaterOrEqual(lines.Count, 6); Assert.GreaterOrEqual(most, 2, "somebody listens"); Assert.IsTrue(clapped); foreach (var f in rig.folk.People) { Assert.AreEqual(0, f.SitY, 1e-9); Assert.IsTrue(!f.Hw, "everyone is free again"); }
        }

        [Test]
        public void WhoLooksAtItSeesAllOfThemAtOnce()
        {
            var rig = Village(out var s); var b = s.Courts()[0]; int told = -1; s.Ended += k => told = k; s.Watched = true; Assert.IsTrue(s.Start(true, b), s.Why); Assert.IsTrue(s.At(b)); Assert.NotNull(s.Teller); Assert.AreEqual("stand", s.Teller.St); Assert.GreaterOrEqual(s.Listening, 3); double t = 0; void For(double secs) { for (double n = 0; n < secs; n += .05, t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); } }
            s.Ask(3); For(3); Assert.AreEqual("tell", s.Show); Assert.AreEqual(3, s.Tale); Assert.AreEqual(Fables.ALL[3].Lines[0].Text, s.Tells(0)); for (int k = 1; k < Fables.ALL[3].Lines.Length; k++) { s.Skip(); For(.4); Assert.AreEqual(k, s.Play.Line); } Assert.AreEqual(-1, told); s.Skip(); For(.2); Assert.AreEqual("bow", s.Show); Assert.AreEqual(3, told);
            s.Ask(7); For(3); Assert.AreEqual(7, s.Tale); Assert.AreEqual("tell", s.Show); For(5); s.Watched = false; for (int n = 0; n < 450 && s.On; n++) For(1); Assert.IsFalse(s.On, "afterwards they go home: " + s.Left + " " + s.Show + " " + s.ShowT + " " + string.Join(" ", s.Actors.Select(a => (a.Host ? "teller " : a.K + " ") + a.St + " " + a.T.ToString("F0") + " " + a.Stays + " " + a.Rise + " gate " + a.Gate + " at " + a.At + " " + a.U.ToString("F2") + "," + a.V.ToString("F2"))));
        }

        [Test]
        public void RainSendsThemHome()
        {
            double wet = 0; var rig = Village(out var s); s.WetK = () => wet; Assert.IsTrue(s.Start(), s.Why); double t = 0; for (; t < 90 && s.Listening == 0; t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); } wet = 1; double from = t; for (; t < from + 90 && s.On; t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); } Assert.IsFalse(s.On, "all have gone"); Assert.IsEmpty(s.Actors); StringAssert.Contains("дождь", s.Tells(0)); for (; t < from + 260; t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); Assert.IsFalse(s.On); }
        }

        [Test]
        public void TwoTroupesShareTheCourts()
        {
            var rig = Village(out var s, 2); var other = new Fablelife(rig.land, rig.lands, rig.sites, rig.folk, null, 1) { Mate = s }; s.Mate = other; rig.Wire(other, 92); var at = s.Courts(); Assert.AreEqual(2, at.Count); Assert.IsTrue(s.Start(true, at[1])); Assert.IsTrue(other.Start()); Assert.AreSame(at[0], other.House); double t = 0; for (; t < 20; t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); other.Update(.05, t); Assert.AreNotSame(s.House, other.House); }
            var one = Village(out var first); var second = new Fablelife(one.land, one.lands, one.sites, one.folk, null, 1) { Mate = first }; first.Mate = second; one.Wire(second, 93); Assert.IsFalse(second.Start(), "a single court belongs to the first"); Assert.IsTrue(first.Start());
        }

        [Test]
        public void WhatWasHeardIsKept()
        {
            var h = Fables.Heard.From(""); Assert.AreEqual(0, h.Count); Assert.AreEqual(0, h.Next(-1)); Assert.IsTrue(h.Note(0)); Assert.IsFalse(h.Note(0)); Assert.IsTrue(h.Note(4)); Assert.IsFalse(h.Note(99)); Assert.AreEqual(5, h.Next(4)); Assert.AreEqual(1, h.Next(9)); var again = Fables.Heard.From(h.Saved); Assert.AreEqual(2, again.Count); Assert.IsTrue(again.Has(4)); for (int k = 0; k < Fables.ALL.Length; k++) again.Note(k); Assert.AreEqual(Fables.ALL.Length, again.Count); Assert.AreEqual(3, again.Next(2)); Assert.AreEqual(0, Fables.Heard.From("nonsense").Count);
        }

        // an old monument is neither a building nor a decoration: a lawn for music or for the kite is looked for elsewhere (found in the rehearsal after U1246: the dancers stood between the stones of a circle)
        [Test]
        public void NobodyDancesAmongTheOldStones()
        {
            var rig = new SceneRig(); var w = IslandCampaign.Wonders[0]; Assert.IsTrue(rig.folk.Antique(rig.land.Idx(w.X, w.Z))); Assert.IsTrue(rig.folk.Antique(rig.land.Idx(w.X + 1, w.Z - 1))); Assert.IsFalse(rig.folk.Antique(rig.land.Idx(w.X + 3, w.Z)));
        }
    }
}
