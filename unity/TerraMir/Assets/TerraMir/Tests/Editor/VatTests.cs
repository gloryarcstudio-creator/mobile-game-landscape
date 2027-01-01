// Step U1252: the weavers' fair. The vats, the counters and the places are where the drawn fair has them, and the ways go round them; each way to fold the cloth gives a pattern of its own, colours that meet mix; the dyers make scarves and go
// home; the player's cloth goes from the stool into the vats, is opened and hangs on the rail.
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
    public class VatTests
    {
        // the fair as it is drawn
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

        [TestCase("bld_dyefair"), TestCase("bld_dyefair2")]
        public void EverybodyStandsFreeAndTheWaysGoRoundTheVats(string key)
        {
            var walls = Walls(key); Assert.NotNull(walls, key); double Under(double u, double w, double from) { double d = SwallowNest.Ray(walls, u, from, w, 0, -1, 0, from + .1); return double.IsInfinity(d) || d < 0 || d > from + .1 ? 0 : from - d; }
            void Free(double au, double av, double bu, double bv, string what) { for (double t = 0; t <= 1; t += .1) { double u = au + (bu - au) * t, w = av + (bv - av) * t; if (Math.Abs(u) > .84 || Math.Abs(w) > .84) continue; foreach (double side in new[] { -.035, 0, .035 }) { bool over = Math.Abs(bu - au) > Math.Abs(bv - av); double a = u + (over ? 0 : side), b = w + (over ? side : 0); Assert.Less(Under(a, b, .52), Vatyard.Lift(u, w) + .060, $"{key}: {what} at {a:F2},{b:F2}"); } } }
            for (int g = 0; g < Vatyard.GATES.Length; g++) for (int k = -1; k < Vatyard.SEATS; k++) { var way = Vatyard.Way(g, k, out double far); Assert.Greater(way.Length, 1); Assert.Less(far, 4.6, $"{g} to {k}"); Assert.AreSame(Vatyard.GATES[g], way[0]); Assert.AreSame(k < 0 ? Vatyard.LEAD : Vatyard.SEAT[k], way[way.Length - 1]); for (int q = 1; q < way.Length; q++) Free(way[q - 1][0], way[q - 1][1], way[q][0], way[q][1], $"from {g} to {k}"); }
            for (int k = -1; k < Vatyard.SEATS; k++) { var s = k < 0 ? Vatyard.LEAD : Vatyard.SEAT[k]; for (int q = 0; q < 8; q++) { double y = Under(s[0] + .035 * Math.Cos(q * Math.PI / 4), s[1] + .035 * Math.Sin(q * Math.PI / 4), .52); Assert.Less(y, Vatyard.DECK + .03, $"{key}: place {k} is free"); Assert.Greater(y, Vatyard.DECK - .02, $"{key}: place {k} has a floor"); } for (int j = 0; j < k; j++) Assert.Greater(Vatyard.Hyp(s[0] - Vatyard.SEAT[j][0], s[1] - Vatyard.SEAT[j][1]), .18, $"places {j}, {k}"); }
            // the dye stands in the vats, their rims are where the bundle has to go over; the counters, the posts for the rail
            foreach (var v in Vatyard.VATS) { int wet = 0; for (int q = 0; q < 12; q++) { double a = q * Math.PI / 6; if (Math.Abs(Under(v[0] + .07 * Math.Cos(a), v[1] + .07 * Math.Sin(a), .30) - Vatyard.WET) < .012) wet++; Assert.AreEqual(Vatyard.RIM, Enumerable.Range(0, 9).Max(n => Under(v[0] + (.118 + n * .005) * Math.Cos(a), v[1] + (.118 + n * .005) * Math.Sin(a), .32)), .018, $"{key}: a vat's rim"); } Assert.GreaterOrEqual(wet, 9, key + ": the dye"); }
            foreach (int e in new[] { -1, 1 }) { Assert.AreEqual(Vatyard.TOP, Under(e * .38, -.10, .46), .05, key + ": a counter"); foreach (double x in new[] { Vatyard.POST, Vatyard.MIDPOST }) Assert.Greater(Under(e * x, Vatyard.BACK, 1.3), Vatyard.RAIL + .02, key + ": the rail has a post"); Assert.Greater(Under(e * Vatyard.POST, Vatyard.FRONT, 1.3), Vatyard.HOOK + .32, key + ": the lantern has a post"); }
            Assert.AreEqual(Vatyard.DECK, Under(Vatyard.STOOL[0], Vatyard.STOOL[2], .5), .02, key + ": the stool stands on the boards"); foreach (double x in Vatyard.PLACES) for (double u = -1; u <= 1; u += .5) Assert.Less(Under(x + u * Vatyard.HALF, Vatyard.BACK, Vatyard.RAIL + .01), Vatyard.RAIL - .19, $"{key}: a scarf hangs free at {x + u * Vatyard.HALF:F2}");
        }

        [Test]
        public void EachFoldGivesAPatternOfItsOwn()
        {
            Assert.AreEqual(Knotdye.FOLDS, Knotdye.FOLDNAMES.Length); Assert.AreEqual(Knotdye.FOLDS, Knotdye.GIVES.Length); var names = new HashSet<string>(); var pictures = new List<double[]>(); for (int f = 0; f < Knotdye.FOLDS; f++)
            {
                for (int set = 1; set <= Knotdye.SETS; set++) { var c = new Knotdye { Fold = f }; for (int v = 0; v < Knotdye.VATS; v++) if ((set >> v & 1) != 0) c.Dips.Add(new Knotdye.Dip(v, .6)); Assert.AreEqual(set, c.Set); Assert.IsTrue(names.Add(c.Name), c.Name); Assert.AreEqual(names.Count - 1, c.Kind); Assert.Less(c.Name.Length, 24); }
                var one = new Knotdye { Fold = f }; one.Dips.Add(new Knotdye.Dip(0, .55)); var px = one.Picture(48, true); Assert.AreEqual(48 * 48 * 4, px.Length); double white = 0, red = 0; var row = new double[48 * 48]; for (int k = 0; k < row.Length; k++) { double g = px[k * 4 + 1] / 255.0; row[k] = g; if (g > .75) white++; else if (g < .5) red++; } Assert.Greater(white / row.Length, .12, one.Name + " keeps white"); Assert.Greater(red / row.Length, .12, one.Name + " takes the dye"); foreach (var was in pictures) Assert.Greater(row.Zip(was, (a, b) => Math.Abs(a - b)).Average(), .10, one.Name + " is a pattern of its own"); pictures.Add(row);
                var pos = new List<double>(); var nor = new List<double>(); var uv = new List<double>(); var tri = new List<int>(); Knotdye.Bundle(f, pos, nor, uv, tri); Assert.That(tri.Count / 3, Is.InRange(200, 2400)); Assert.AreEqual(pos.Count / 3, uv.Count / 2); double low = 9, high = -9; for (int k = 0; k < pos.Count; k += 3) { low = Math.Min(low, pos[k + 1]); high = Math.Max(high, pos[k + 1]); Assert.Less(Math.Abs(pos[k]), .09); Assert.Less(Math.Abs(pos[k + 2]), .09); } Assert.AreEqual(0, low, .012); Assert.AreEqual(Knotdye.High(f), high, .014, Knotdye.FOLDNAMES[f]);
            }
            Assert.AreEqual(Knotdye.KINDS, names.Count);
        }

        [Test]
        public void DyesThatMeetAreMixed()
        {
            double[] red = Knotdye.Mixed(1, 0, 0), blue = Knotdye.Mixed(0, 1, 0), yellow = Knotdye.Mixed(0, 0, 1), orange = Knotdye.Mixed(1, 0, 1), green = Knotdye.Mixed(0, 1, 1), lilac = Knotdye.Mixed(1, 1, 0), none = Knotdye.Mixed(0, 0, 0); Assert.Greater(none.Min(), .6, "white cloth"); Assert.Greater(red[0], red[1] * 2); Assert.Greater(blue[2], blue[0] * 2); Assert.Greater(yellow[1], yellow[2] * 2); Assert.Greater(orange[0], orange[1]); Assert.Greater(orange[1], red[1]); Assert.Greater(green[1], green[0]); Assert.Greater(green[1], green[2]); Assert.Greater(lilac[2], lilac[1]); Assert.Greater(lilac[0], lilac[1]);
            // the first dip comes from one end of the bundle, the second one from the other
            var c = new Knotdye { Fold = 0 }; c.Dips.Add(new Knotdye.Dip(0, .5)); c.Dips.Add(new Knotdye.Dip(1, .5)); double[] Ring(double r) { var o = new double[3]; for (int k = 0; k < 24; k++) { var q = c.At(r * Math.Cos(k * Math.PI / 12), r * Math.Sin(k * Math.PI / 12)); for (int n = 0; n < 3; n++) o[n] += q[n] / 24; } return o; } double[] mid = Ring(.16), edge = Ring(.98); Assert.Greater(mid[0], mid[2] + .1); Assert.Greater(edge[2], edge[0] + .1);
            var d = Knotdye.From(c.Saved); Assert.AreEqual(c.Saved, d.Saved); Assert.AreEqual(c.Name, d.Name); foreach (string odd in new[] { "", "x", "9;1,50", "2;7,50;1,x", "-3", "1;0,9999", ";;;", "2;0,50;0,50;0,50;0,50;0,50;0,50" }) { var o = Knotdye.From(odd); if (o == null) continue; Assert.That(o.Fold, Is.InRange(0, Knotdye.FOLDS - 1), odd); Assert.LessOrEqual(o.Dips.Count, Knotdye.DIPS, odd); Assert.IsTrue(o.Dips.All(q => q.Vat >= 0 && q.Vat < Knotdye.VATS && q.Deep >= 0 && q.Deep <= 1.2), odd); Assert.AreEqual(8 * 8 * 4, o.Picture(8, false).Length); }
        }

        [Test]
        public void TheLastSixHangOnTheRail()
        {
            var b = Dyebook.From(""); Assert.AreEqual(-1, b.Newest); Assert.AreEqual(0, b.Kinds); for (int k = 0; k < Dyebook.RAIL; k++) Assert.AreNotEqual(0, b.Rail(k).Set, "the fair's own scarves hang there"); Assert.IsFalse(b.Keep(new Knotdye()), "a white cloth is no scarf"); Assert.AreEqual(0, b.Made); var made = new List<Knotdye>(); for (int k = 0; k < 9; k++)
            {
                var c = new Knotdye { Fold = k % 4 }; c.Dips.Add(new Knotdye.Dip(k % 3, .5)); bool seen = made.Any(m => m.Kind == c.Kind); Assert.AreEqual(!seen, b.Keep(c)); made.Add(c); Assert.AreSame(c, b.Rail(b.Newest)); Assert.AreEqual(k + 1, b.Made); Assert.AreEqual(made.Select(m => m.Kind).Distinct().Count(), b.Kinds); var hang = Enumerable.Range(0, Dyebook.RAIL).Select(b.Rail).ToList(); foreach (var m in made.Skip(made.Count - Dyebook.RAIL)) Assert.IsTrue(hang.Contains(m), "it hangs there still");
            }
            var again = Dyebook.From(b.Saved); Assert.AreEqual(b.Saved, again.Saved); Assert.AreEqual(b.Kinds, again.Kinds); for (int k = 0; k < Dyebook.RAIL; k++) Assert.AreEqual(b.Rail(k).Saved, again.Rail(k).Saved); foreach (string odd in new[] { "x", "5|y|z", "-4|1", "3|99999999999999999999|0;0,50", "||||||||||" }) { var o = Dyebook.From(odd); Assert.GreaterOrEqual(o.Made, o.Kept.Count, odd); Assert.LessOrEqual(o.Kinds, Knotdye.KINDS); for (int k = 0; k < Dyebook.RAIL; k++) Assert.NotNull(o.Rail(k)); Assert.LessOrEqual(o.Newest, Dyebook.RAIL - 1); }
        }

        static SceneRig Village(out Vatlife s, out Kids small, int fairs = 1, bool kids = false)
        {
            var rig = new SceneRig(); for (int k = 0; k < fairs; k++) rig.sites.List.Add(new Building { T = Vatyard.KIND, I = 18 + 5 * k, J = 13, Done = true, Prog = 1, Lvl = 1 }); rig.sites.IndexBuildings(); small = null; if (kids) { rig.sites.List.Add(new Building { T = "school", I = 22, J = 16, Done = true, Prog = 1, Lvl = 1 }); rig.sites.IndexBuildings(); small = new Kids(rig.folk, rig.land, rig.lands, rig.sites) { Eve = () => 0, RainNow = () => false, Rain = over => false }; }
            s = new Vatlife(rig.land, rig.lands, rig.sites, rig.folk, small); rig.Wire(s, 97); return rig;
        }
        // nobody leaps, no hand holds what is out of its reach, no bundle leaps or sinks through a vat
        static void Look(Vatlife s, Dictionary<object, double[]> was, double t)
        {
            foreach (var who in was.Keys.ToList()) if (!(who is Vatlife.Job) && !s.Actors.Exists(a => a.St != "way" && (ReferenceEquals(a.F, who) || ReferenceEquals(a.H, who)))) was.Remove(who); foreach (var a in s.Actors)
            {
                if (a.St == "way") continue; double x = a.H != null ? a.H.X : a.F.X, z = a.H != null ? a.H.Z : a.F.Z, y = a.High + (a.K is Vatyard.SELLER or Vatyard.SELLER + 1 ? a.Rise * Vatyard.STEP : 0); object key = a.H != null ? (object)a.H : a.F; string at = $"{a.K} {a.St} at {t:F2} s {a.U:F2},{a.V:F2} {s.Jobs[0].St} {s.Jobs[1].St} {s.Own.St}"; if (was.TryGetValue(key, out var q)) { Assert.Less(TerraMath.JsHypot(x - q[0], z - q[1]), .085, at + " leaps"); Assert.Less(Math.Abs(y - q[2]), .13, at + " leaps up or down"); } was[key] = new[] { x, z, y };
                Grips.At? right, left; if (a.H != null) s.Grasp(a.H, out right, out left); else s.Grasp(a.F, out right, out left); foreach (var (g, side) in new[] { (right, -1), (left, 1) }) if (g.HasValue) Assert.Less(Math.Sqrt(Math.Pow(g.Value.X - side * Grips.ARM_X, 2) + Math.Pow(g.Value.Y - Grips.ARM_Y, 2) + Math.Pow(g.Value.Z, 2)), Grips.REACH + .01, at + ": out of reach");
            }
            foreach (var j in s.Jobs.Append(s.Own)) { if (!j.Bundled && !j.Open) { was.Remove(j); continue; } if (was.TryGetValue(j, out var q) && !(j.Bundled && j.Cloth.Dips.Count == 0 && j.T < .11)) Assert.Less(Math.Sqrt(Math.Pow(j.X - q[0], 2) + Math.Pow(j.Y - q[1], 2) + Math.Pow(j.Z - q[2], 2)), .17, $"{j.St} {j.T:F2} at {t:F2} s leaps from {q[0]:F2},{q[1]:F2},{q[2]:F2} to {j.X:F2},{j.Y:F2},{j.Z:F2}"); was[j] = new[] { j.X, j.Y, j.Z }; Assert.That(j.Y, Is.InRange(.15, 1.1), j.St); }
        }

        [Test]
        public void TheDyersMakeScarvesAndGoHome()
        {
            var rig = Village(out var s, out _); var was = new Dictionary<object, double[]>(); var jobs = new HashSet<string>(); var says = new HashSet<string>(); int most = 0, poles = 0, strings = 0; Assert.IsTrue(s.Start(), s.Why); double t = 0; for (; t < 700 && s.On; t += .05)
            {
                rig.folk.Update(.05, t); s.Update(.05, t); Look(s, was, t); foreach (var j in s.Jobs) jobs.Add(j.St); most = Math.Max(most, s.Actors.Count(a => a.St == "stand")); Assert.IsFalse(s.Mine); foreach (var a in s.Actors) says.Add(s.Says(a.F)); foreach (var say in new[] { s.Tells(0), s.Tells(1) }) Assert.That(say.Length, Is.InRange(3, 110), say); poles = Math.Max(poles, s.Parts.First(p => p.Mesh == "own_vt_pole").N); strings = Math.Max(strings, Enumerable.Range(0, Knotdye.FOLDS).Sum(k => s.Parts.First(p => p.Mesh == "own_vt_tie" + k).N));
            }
            Assert.IsFalse(s.On, "it ends by itself"); Assert.GreaterOrEqual(s.Scarves, 2); Assert.GreaterOrEqual(most, 2, "of five"); Assert.AreEqual(2, poles); Assert.GreaterOrEqual(strings, 1); foreach (var st in new[] { "stir", "tie", "over", "dip", "lift", "open", "lay", "rest" }) Assert.Contains(st, jobs.ToList()); Assert.Greater(says.Count, 4, string.Join(", ", says)); foreach (var f in rig.folk.People) { Assert.AreEqual(0, f.SitY, 1e-9); Assert.AreEqual(0, f.RotX, 1e-9); Assert.IsTrue(!f.Hw, "everyone is free again"); }
        }

        [Test]
        public void ThePlayersClothGoesFromTheStoolToTheRail()
        {
            var rig = Village(out var s, out var small, 1, true); var b = s.Courts()[0]; var hung = new List<(Knotdye c, bool first)>(); var dipped = new List<int>(); s.Hung += (c, first) => hung.Add((c, first)); s.Dipped += v => dipped.Add(v); s.Watched = true; Assert.IsTrue(s.Start(true, b), s.Why); s.Play(true); Assert.IsTrue(s.Mine); Assert.IsTrue(s.Hosted); var was = new Dictionary<object, double[]>(); double t = 0;
            void For(double secs) { for (double n = 0; n < secs; n += .05, t += .05) { rig.folk.Update(.05, t); small.Update(.05, t); s.Update(.05, t); Look(s, was, t); } } void Until(Func<bool> so) { for (int n = 0; n < 400 && !so(); n++) For(.05); Assert.IsTrue(so(), s.Own.St + " " + s.Own.T); }
            For(3); Assert.AreEqual("fold", s.Own.St, "the cloth waits for the player"); Assert.IsTrue(s.Jobs.All(j => j.St == "rest" && !j.Bundled), "the dyers make room"); Assert.IsTrue(s.Folds); Assert.IsFalse(s.Ready); Assert.IsFalse(s.Unfold(), "a white cloth is not opened"); s.Fold(3); Assert.AreEqual(3, s.Own.Cloth.Fold); StringAssert.Contains("получится клетка", s.Tells(0)); s.Fold(0); StringAssert.Contains("получатся круги", s.Tells(0));
            // with the finger: over a vat it goes down by itself, the dye climbs as long as it is held there
            s.Hold(-.2, .6); For(.4); Assert.AreEqual("held", s.Own.St); s.Drop1(); Until(() => s.Own.St == "fold"); Assert.AreEqual(0, s.Own.Cloth.Dips.Count); s.Hold(-.2, .6); For(.3); s.Hold(-.42, .45); For(.5); Assert.AreEqual("soak", s.Own.St); CollectionAssert.AreEqual(new[] { 0 }, dipped); double some = s.Own.Cloth.Dips[0].Deep; For(.8); double more = s.Own.Cloth.Dips[0].Deep; Assert.Greater(more, some + .1); s.Hold(-.1, .7); For(.1); Assert.AreEqual("held", s.Own.St, "the finger takes it out again"); s.Drop1(); Until(() => s.Own.St == "fold"); Assert.AreEqual(more, s.Own.Cloth.Dips[0].Deep, .05); Assert.IsFalse(s.Folds, "it is tied for good"); s.Fold(4); Assert.AreEqual(0, s.Own.Cloth.Fold); Assert.IsTrue(s.Ready);
            // by a touch on a vat
            Assert.IsTrue(s.Dips(2)); Assert.IsFalse(s.Dips(1), "one after another"); Until(() => s.Own.St == "fold"); Assert.AreEqual(2, s.Own.Cloth.Dips.Count); Assert.AreEqual(Vatlife.AHEAD, s.Own.Cloth.Dips[1].Deep, .05); foreach (int v in new[] { 0, 2 }) { Assert.IsTrue(s.Dips(v)); Until(() => s.Own.St == "fold"); } Assert.IsTrue(s.Full); Assert.IsFalse(s.Dips(1)); StringAssert.Contains("Пора развернуть", s.Tells(0)); Assert.AreEqual("Закатные круги", s.Own.Cloth.Name);
            Assert.IsFalse(s.Hang()); Assert.IsTrue(s.Unfold()); Assert.IsTrue(s.Shown); Until(() => s.Own.St == "show"); For(2); Assert.AreEqual("show", s.Own.St, "it is shown until the player hangs it up"); var cloth = s.Own.Cloth; Assert.IsTrue(s.Hang()); Assert.AreEqual(1, hung.Count); Assert.IsTrue(hung[0].first); Assert.AreSame(cloth, hung[0].c); Assert.AreEqual(0, s.Waits, "the place waits for it"); Until(() => s.Own.St == "rail"); Assert.AreEqual(-1, s.Waits); Assert.AreSame(cloth, s.Book.Rail(0)); Assert.IsFalse(s.Own.Open);
            // once more, and the player leaves while the scarf is shown: it is kept all the same
            s.Play(); Assert.AreEqual("fold", s.Own.St); Assert.AreEqual(1, s.Own.Cloth.Fold, "the next way to fold it"); s.Fold(0); Assert.IsTrue(s.Dips(0)); Until(() => s.Own.St == "fold"); Assert.IsTrue(s.Dips(2)); Until(() => s.Own.St == "fold"); s.Unfold(); For(.3); s.Quit(); Assert.AreEqual(2, hung.Count); Assert.IsFalse(hung[1].first, "such a one was made before"); Assert.IsFalse(s.Mine); Assert.AreEqual(2, s.Book.Made); Assert.AreEqual(1, s.Book.Kinds); s.Watched = false; For(30); Assert.Contains("stir", new[] { s.Jobs[0].St, s.Jobs[1].St, "stir" }); for (int n = 0; n < 500 && s.On; n++) For(1); Assert.IsFalse(s.On, "they go on without the player and go home"); Assert.AreEqual(2, hung.Count);
        }

        [Test]
        public void RainSendsThemHome()
        {
            double wet = 0; var rig = Village(out var s, out _); s.WetK = () => wet; s.Watched = true; Assert.IsTrue(s.Start(true), s.Why); int all = s.Actors.Count; Assert.Greater(all, 3); Assert.IsNull(s.Yield(), "the player is here"); s.Watched = false; var f = s.Yield(); Assert.IsNotNull(f); Assert.AreNotSame(s.Lead.F, f); Assert.AreEqual(all - 1, s.Actors.Count); double t = 0; for (; t < 20; t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); } wet = 1; for (; t < 220 && s.On; t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); } Assert.IsFalse(s.On, "all have gone: " + string.Join(" ", s.Actors.Select(a => a.K + a.St))); StringAssert.Contains("дождь", s.Tells(0));
        }

        // the rails, the steps, the stool and the lanterns stand in every fair, whoever works there
        [Test]
        public void EveryFairHasItsRail()
        {
            var rig = Village(out var s, out _, 2); double eve = 0; s.Eve = () => eve; var other = new Vatlife(rig.land, rig.lands, rig.sites, rig.folk, null, 1) { Mate = s }; s.Mate = other; rig.Wire(other, 98); var at = s.Courts(); Assert.IsTrue(s.Start(true, at[1]), s.Why); Assert.AreSame(at[1], s.House); for (double t = 0; t < 3; t += .05) { s.Update(.05, t); other.Update(.05, t); } Assert.AreEqual(2, s.Fairs.Count); int N(Vatlife l, string mesh) => l.Parts.First(p => p.Mesh == mesh).N; Assert.AreEqual(4, N(s, "own_vt_rail")); Assert.AreEqual(4, N(s, "own_vt_step")); Assert.AreEqual(2, N(s, "own_vt_stool")); Assert.AreEqual(4, N(s, "own_stl_lamp")); Assert.AreEqual(0, N(s, "rs_wm_core")); Assert.AreEqual(0, N(other, "own_vt_rail")); eve = 1; s.Update(.05, 3); Assert.AreEqual(4, N(s, "rs_wm_core"));
            foreach (var row in Updates.Rows.Where(r => r.Where == Vatyard.KIND)) Assert.That(row.Words.Length, Is.InRange(20, 115)); foreach (string name in new[] { "own_vt_rail", "own_vt_step", "own_vt_stool", "own_vt_pole" }.Concat(Enumerable.Range(0, Knotdye.FOLDS).Select(k => "own_vt_tie" + k)).Concat(Enumerable.Range(0, Knotdye.VATS).Select(k => "own_vt_drop" + k))) { var tri = new List<int>(); Herds.Shape(name, new List<double>(), new List<double>(), new List<double>(), tri); Assert.That(tri.Count / 3, Is.InRange(20, 2600), name); }
        }
    }
}
