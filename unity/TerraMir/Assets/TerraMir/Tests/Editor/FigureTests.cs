// The residents' and children's figures on the U455 island (step U690).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class FigureTests
    {
        static IEnumerable<MeshData> Shapes()
        {
            for (int k = 0; k < FigureShape.BODIES; k++) yield return FigureShape.Body(k); yield return FigureShape.Leg(); yield return FigureShape.Arm(); yield return FigureShape.Hand(); yield return FigureShape.Head(); yield return FigureShape.Head(true);
            for (int k = 0; k < FigureShape.HAIRS; k++) yield return FigureShape.Hair(k);
        }

        // step U1143: shirts, dresses and trousers are cloth, boots, belts, skin and hair are not; its threads go up the figure at one pace
        [Test]
        public void ClothesHaveThreads()
        {
            for (int kind = 0; kind < FigureShape.BODIES; kind++)
            {
                var d = FigureShape.Body(kind); int cloth = 0, other = 0; Assert.AreEqual(d.n * 3, d.twig.Length); for (int k = 0; k < d.n; k++)
                {
                    Assert.AreEqual(d.twig[0], d.twig[k * 3], "one number of threads round the body"); if (d.own[k] < .5f) Assert.AreEqual(1, d.twig[k * 3 + 2], "what is dyed is cloth"); if (d.twig[k * 3 + 2] > .5f) cloth++; else { other++; continue; }
                    double high = d.pos[k * 3 + 1] - .078; if (high > .144) high -= Math.Max(0, Math.Sqrt(Math.Pow(d.pos[k * 3], 2) + Math.Pow(d.pos[k * 3 + 2] / .87, 2)) - .028);      // step U1171: over a shoulder it goes down to the side
                    if (high > 0) Assert.Greater(d.twig[k * 3 + 1] * Homespun.THREAD, high - .011, "never less than it is high"); Assert.Less(d.twig[k * 3 + 1] * Homespun.THREAD, .36);
                }
                Assert.Greater(cloth, 300); if (kind == 1 || kind == FigureShape.BRACES) Assert.Greater(other, 20, "a belt of leather");
            }
            var leg = FigureShape.Leg(); for (int k = 0; k < leg.n; k++) Assert.AreEqual(leg.own[k] < .5f ? 1 : 0, leg.twig[k * 3 + 2], "boots are not woven"); foreach (var d in new[] { FigureShape.Hand(), FigureShape.Head(), FigureShape.Hair(0) }) Assert.IsNull(d.twig);
        }

        [Test]
        public void ShapesAreWholeAndLookOutward()
        {
            Assert.AreEqual(5 + FigureShape.BODIES + FigureShape.HAIRS, Shapes().Select(d => d.name).Distinct().Count());
            foreach (var d in Shapes())
            {
                Assert.AreEqual(d.n * 3, d.pos.Length); Assert.AreEqual(d.n * 3, d.nor.Length); Assert.AreEqual(d.n * 3, d.col.Length); Assert.AreEqual(0, d.idx.Length % 3); Assert.Less(d.n, 1700, d.name); Assert.AreEqual(d.n, d.own.Length); Assert.That(d.idx, Is.All.InRange(0, d.n - 1));
                Assert.That(d.pos.Concat(d.col), Is.All.InRange(-.5f, 1.3f), d.name); int with = 0, against = 0;
                for (int k = 0; k < d.n; k++) Assert.AreEqual(1, d.nor[k * 3] * d.nor[k * 3] + d.nor[k * 3 + 1] * d.nor[k * 3 + 1] + d.nor[k * 3 + 2] * d.nor[k * 3 + 2], 1e-4, d.name);
                double[] P(int i) => new double[] { d.pos[i * 3], d.pos[i * 3 + 1], d.pos[i * 3 + 2] };
                for (int t = 0; t < d.idx.Length; t += 3)
                {
                    double[] a = P(d.idx[t]), b = P(d.idx[t + 1]), c = P(d.idx[t + 2]), u = { b[0] - a[0], b[1] - a[1], b[2] - a[2] }, v = { c[0] - a[0], c[1] - a[1], c[2] - a[2] };
                    double x = u[1] * v[2] - u[2] * v[1], y = u[2] * v[0] - u[0] * v[2], z = u[0] * v[1] - u[1] * v[0]; if (x * x + y * y + z * z < 1e-14) continue;
                    double dot = 0; for (int q = 0; q < 3; q++) { int i = d.idx[t + q] * 3; dot += x * d.nor[i] + y * d.nor[i + 1] + z * d.nor[i + 2]; }
                    if (dot > 0) with++; else against++;
                }
                Assert.Greater(with, 20, d.name); Assert.Less(against, with * .02, d.name + ": triangles turned the wrong way");
            }
        }

        // what the scenes put on a resident was made for a capsule .17 wide and .32 high with a ball .15 wide on it, .455 high in all
        [Test]
        public void TheyAreAsBigAsThePagesFigures()
        {
            double Top(MeshData d) => Enumerable.Range(0, d.n).Max(k => d.pos[k * 3 + 1]); double Side(MeshData d) => Enumerable.Range(0, d.n).Max(k => Math.Abs(d.pos[k * 3])); double Low(MeshData d) => Enumerable.Range(0, d.n).Min(k => d.pos[k * 3 + 1]);
            Assert.AreEqual(.455, Top(FigureShape.Head()), 1e-3); for (int k = 0; k < FigureShape.BODIES; k++) Assert.Less(Side(FigureShape.Body(k)), k < FigureShape.DRESS ? .110 : .112, "body " + k);
            for (int k = 0; k < FigureShape.HAIRS; k++) { bool brim = k == FigureShape.HAT || k == FigureShape.SUNHAT; Assert.Less(Top(FigureShape.Hair(k)), k < FigureShape.HAT ? .475 : .49); Assert.Less(Side(FigureShape.Hair(k)), brim ? .125 : .11); Assert.Greater(Low(FigureShape.Hair(k)), .24); }
            Assert.AreEqual(0, FigureShape.HIP_Y + Low(FigureShape.Leg()), .012, "the soles are on the ground"); for (int k = 0; k < FigureShape.BODIES; k++) Assert.Less(Low(FigureShape.Body(k)), FigureShape.HIP_Y);
        }

        static Figure Walk(double speed, double seconds, Figure.Stance s = Figure.Stance.Stand, Figure.Hands h = Figure.Hands.Down, double lift = 0, Action<Figure> each = null)
        {
            var f = new Figure(); double x = 0; const double dt = 1 / 30.0; for (double t = 0; t < seconds; t += dt) { x += speed * dt; f.Update(dt, x, 0, lift, t * 11, s, h); each?.Invoke(f); } return f;
        }

        [Test]
        public void LegsAndArmsGoInTurnWhenItWalks()
        {
            double most = 0; Walk(1.2, 4, each: f => { most = Math.Max(most, f.LegL); Assert.AreEqual(-f.LegL, f.LegR, 1e-9); if (Math.Abs(f.LegL) > .2) Assert.Less(f.ArmL * f.LegL, 0, "the arm goes against its leg"); }); Assert.That(most, Is.InRange(.5, .65));
            var still = Walk(0, 2); Assert.Less(Math.Abs(still.LegL), 1e-6); Assert.Less(Math.Abs(still.ArmL), .06); Assert.AreEqual(.13, still.Out, 1e-3);
            var f0 = new Figure(); f0.Update(.03, 0, 0, 0, 0, Figure.Stance.Stand, Figure.Hands.Down); f0.Update(.03, 30, 0, 0, 0, Figure.Stance.Stand, Figure.Hands.Down); Assert.Less(Math.Abs(f0.LegL), .01, "put elsewhere is no walk");
        }

        [Test]
        public void ItSitsStoopsAndCheers()
        {
            var seat = Walk(0, 2, Figure.Stance.Sit, Figure.Hands.Knees, .1); Assert.That(seat.LegL, Is.InRange(1.2, 1.5)); Assert.Greater(seat.Drop, .02);
            var floor = Walk(0, 2, Figure.Stance.Ground, Figure.Hands.Hold, -.1); Assert.Greater(floor.LegL, 1.4); Assert.That(FigureShape.HIP_Y + floor.Hip - .1, Is.InRange(.025, .06), "the legs lie on the ground");
            var stoop = Walk(0, 2, lift: -.07); Assert.AreEqual(.07, stoop.Hip, 1e-3); Assert.Less(Math.Abs(stoop.LegL), 1e-6);
            var glad = Walk(0, 2, h: Figure.Hands.Up); Assert.Greater(glad.ArmL, 2.3); Assert.Greater(glad.ArmR, 2.3);
            double jump = 0, was = double.NaN; var g = new Figure(); for (int k = 0; k < 90; k++) { g.Update(1 / 30.0, 0, 0, 0, k / 3.0, k < 45 ? Figure.Stance.Stand : Figure.Stance.Sit, k < 30 ? Figure.Hands.Down : Figure.Hands.Hold); if (!double.IsNaN(was)) jump = Math.Max(jump, Math.Abs(g.ArmL - was)); was = g.ArmL; } Assert.Less(jump, .45, "no jerk");
        }

        [Test]
        public void WhatAResidentDoesShows()
        {
            (Figure.Stance, Figure.Hands) Is(Folk.Person f, string scene = null, bool fest = false) { Figure.Of(f, scene, fest, false, 3, out var s, out var h, out _); return (s, h); }
            Assert.AreEqual((Figure.Stance.Stand, Figure.Hands.Down), Is(new Folk.Person())); Assert.AreEqual((Figure.Stance.Stand, Figure.Hands.Down), Is(new Folk.Person { State = "walk", Cheer = true }, "Picnic", true));
            Assert.AreEqual((Figure.Stance.Stand, Figure.Hands.Work), Is(new Folk.Person { State = "work", JobKind = "chop" })); Assert.AreEqual((Figure.Stance.Stand, Figure.Hands.Hold), Is(new Folk.Person { State = "work", JobKind = "fish" }));
            Assert.AreEqual((Figure.Stance.Stand, Figure.Hands.Up), Is(new Folk.Person { Cheer = true }, null, true)); Assert.AreEqual((Figure.Stance.Stand, Figure.Hands.Down), Is(new Folk.Person { Cheer = true }));
            Assert.AreEqual((Figure.Stance.Sit, Figure.Hands.Knees), Is(new Folk.Person { Rest = true, SitY = .1 })); Assert.AreEqual((Figure.Stance.Sit, Figure.Hands.Hold), Is(new Folk.Person { Rest = true, SitY = .12, Tea = true }));
            Assert.AreEqual((Figure.Stance.Stand, Figure.Hands.Hold), Is(new Folk.Person { Rest = true, App = true, SitY = .25 })); Assert.AreEqual(Figure.Stance.Lie, Is(new Folk.Person { Rest = true, Ham = true, RotX = -1.45, SitY = .36 }).Item1);
            Assert.AreEqual(Figure.Stance.Swim, Is(new Folk.Person { Rest = true, Swim = true, SwP = 2, RotX = 1.4 }).Item1); Assert.AreEqual(Figure.Stance.Ground, Is(new Folk.Person { SitY = -.1 }, "Picnic").Item1); Assert.AreEqual((Figure.Stance.Ground, Figure.Hands.Hold), Is(new Folk.Person { SitY = -.1 }), "milking");
            Assert.AreEqual(Figure.Stance.Sit, Is(new Folk.Person { SitY = .1 }, "Knitter").Item1); Assert.AreEqual(Figure.Stance.Stand, Is(new Folk.Person { SitY = .15 }, "WindowWasher").Item1, "on the porch");
        }

        // the names of the scenes it knows are names of scenes, and all of them do sit
        // on the slide: up the ladder, sits at the top, down with its arms up, and round again (step U697)
        [TestCase(0, Figure.Stance.Stand, Figure.Hands.Down)] [TestCase(1, Figure.Stance.Stand, Figure.Hands.Hold)] [TestCase(2, Figure.Stance.Sit, Figure.Hands.Hold)] [TestCase(3, Figure.Stance.Sit, Figure.Hands.Up)]
        public void AChildSitsOnTheSlide(int slide, Figure.Stance stance, Figure.Hands hands)
        {
            Figure.Of(new Kids.Kid { St = "play", Pk = 28, Slide = slide }, 1, out var s, out var h, out _); Assert.AreEqual(stance, s); Assert.AreEqual(hands, h);
            Figure.Of(new Kids.Kid { St = "walk", Pk = 28, Slide = slide }, 1, out s, out _, out _); Assert.AreEqual(Figure.Stance.Stand, s, "on its way home");
        }

        [Test]
        public void ItKnowsTheScenesByName()
        {
            foreach (string field in new[] { "SEATS", "FLOOR", "ARMS_UP" })
                foreach (string s in (HashSet<string>)typeof(Figure).GetField(field, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).GetValue(null)) Assert.IsTrue(typeof(ResidentScene).IsAssignableFrom(typeof(Figure).Assembly.GetType("TerraMir.Core." + s)), s);   // not Doings.SCENE: a scene with words of its own (FarmMilking) is not in it
        }

        [Test]
        public void EachHasItsOwnLook()
        {
            var seen = new HashSet<string>(); for (int k = 0; k < 60; k++)
            {
                var o = Figure.Of(k, false); var again = Figure.Of(k, false); Assert.AreEqual(o, again); Assert.AreEqual(k % 2 == 0, o.Dress, Folk.Name(k)); Assert.AreEqual(o.Dress, o.Hair >= FigureShape.LONG); seen.Add(o.Hair + " " + o.HairCol + " " + o.Skin + " " + Folk.Cols[k % Folk.Cols.Length]);
                var c = Figure.Of(k, true); Assert.That(c.Hair, Is.EqualTo(0).Or.EqualTo(FigureShape.PLAITS).Or.EqualTo(FigureShape.LONG), "a child has neither beard nor kerchief");
            }
            Assert.Greater(seen.Count, 45);
        }

        // step U819: the clothes are different, the eyes blink and are shut in sleep, a person stays light enough for a village
        [Test]
        public void TheyWearDifferentClothesAndBlink()
        {
            var worn = new HashSet<int>(); for (int k = 0; k < 40; k++) { var o = Figure.Of(k, false); worn.Add(o.Garb); Assert.AreEqual(o.Dress, o.Garb >= FigureShape.DRESS); var c = Figure.Of(k, true); Assert.AreEqual(c.Dress, c.Garb >= FigureShape.DRESS); } Assert.AreEqual(FigureShape.BODIES, worn.Count);
            int shut = 0, all = 0, times = 0; bool was = false; Walk(0, 60, each: f => { all++; if (f.Shut) { shut++; if (!was) times++; } was = f.Shut; }); Assert.That(times, Is.InRange(12, 30), "blinks in a minute"); Assert.That((double)shut / all, Is.InRange(.01, .10)); Assert.IsTrue(Walk(0, 1, Figure.Stance.Lie).Shut, "asleep");
        }

        // step U1171: the sleeve comes out of a shoulder of the body, however the arm is held; before, it had a cap of its own beside an egg
        [Test]
        public void TheBodyHasShoulders()
        {
            var arm = FigureShape.Arm(); for (int k = 0; k < arm.n; k++) if (arm.pos[k * 3 + 1] > -.004) Assert.Less(Math.Sqrt(Math.Pow(arm.pos[k * 3], 2) + Math.Pow(arm.pos[k * 3 + 1], 2) + Math.Pow(arm.pos[k * 3 + 2], 2)), .0225, "its end lies in the shoulder");
            for (int kind = 0; kind < FigureShape.BODIES; kind++)
            {
                var d = FigureShape.Body(kind); foreach (int s in new[] { -1, 1 })
                {
                    double side = 0, top = 0, neck = 0, waist = 0; for (int k = 0; k < d.n; k++) { double x = d.pos[k * 3] * s, y = d.pos[k * 3 + 1], z = d.pos[k * 3 + 2]; if (Math.Abs(z) > .012) continue; if (Math.Abs(y - FigureShape.ARM_Y) < .006) side = Math.Max(side, x); if (x > .07 && y > .2) top = Math.Max(top, y); if (y > .304) neck = Math.Max(neck, x); if (Math.Abs(y - .20) < .02) waist = Math.Max(waist, x); }
                    Assert.That(side, Is.InRange(FigureShape.ARM_X + .019, FigureShape.ARM_X + .034), "body " + kind + ": a shoulder at " + s); Assert.That(top, Is.InRange(FigureShape.ARM_Y + .018, FigureShape.ARM_Y + .036), "body " + kind); Assert.Less(neck, .058, "it goes down from the neck"); Assert.Greater(side, waist + .012);
                }
            }
        }
        // step U1171: an edge of cloth had the light of the skin under it, half of its triangles lay the other way round and the edge looked torn
        [Test]
        public void HemsAreWhole()
        {
            for (int kind = 0; kind < FigureShape.BODIES; kind++)
            {
                var d = FigureShape.Body(kind); int all = 0, doubtful = 0; for (int t = 0; t < d.idx.Length; t += 3)
                {
                    double[] P(int k) => new double[] { d.pos[d.idx[t + k] * 3], d.pos[d.idx[t + k] * 3 + 1], d.pos[d.idx[t + k] * 3 + 2] }; var a = P(0); var b = P(1); var c = P(2); double ux = b[0] - a[0], uy = b[1] - a[1], uz = b[2] - a[2], vx = c[0] - a[0], vy = c[1] - a[1], vz = c[2] - a[2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx, area = Math.Sqrt(x * x + y * y + z * z); if (area < 1e-7) continue;
                    double nx = 0, ny = 0, nz = 0; for (int k = 0; k < 3; k++) { int e = d.idx[t + k] * 3; nx += d.nor[e]; ny += d.nor[e + 1]; nz += d.nor[e + 2]; } all++; if ((x * nx + y * ny + z * nz) / area / Math.Sqrt(nx * nx + ny * ny + nz * nz) < .12) doubtful++;
                }
                Assert.Less(doubtful, all * .01, "body " + kind + ": " + doubtful + " of " + all);
            }
        }
        // step U1171: a beard grows along the jaw from ear to ear, before it was a bib before the chin
        [Test]
        public void ABeardReachesTheEars()
        {
            foreach (int hair in new[] { FigureShape.BEARD, FigureShape.BALD }) foreach (int s in new[] { -1, 1 }) { var d = FigureShape.Hair(hair); for (int step = 0; step < 6; step++) { double z = .010 + .012 * step; Assert.IsTrue(Enumerable.Range(0, d.n).Any(k => d.pos[k * 3] * s > .004 && Math.Abs(d.pos[k * 3 + 2] - z) < .008 && d.pos[k * 3 + 1] > .27 && d.pos[k * 3 + 1] < .372), hair + ": nothing at " + z); } }
        }

        [Test]
        public void TheEyesTheBeltAndTheBootsKeepTheirColour()
        {
            foreach (var d in Shapes()) Assert.That(d.own, Is.All.InRange(0f, 1f), d.name); foreach (var d in new[] { FigureShape.Head(), FigureShape.Leg(), FigureShape.Body(0) }) { Assert.IsTrue(d.own.Any(x => x == 1), d.name); Assert.IsTrue(d.own.Any(x => x == 0), d.name); } Assert.IsTrue(FigureShape.Hand().own.All(x => x == 0)); Assert.IsTrue(FigureShape.Arm().own.All(x => x == 0));
            int limbs = 2 * (FigureShape.Leg().idx.Length + FigureShape.Arm().idx.Length + FigureShape.Hand().idx.Length) / 3 + FigureShape.Head().idx.Length / 3, body = Enumerable.Range(0, FigureShape.BODIES).Max(k => FigureShape.Body(k).idx.Length / 3), hair = Enumerable.Range(0, FigureShape.HAIRS).Max(k => FigureShape.Hair(k).idx.Length / 3); Assert.Less(limbs + body + hair, 8000, limbs + " " + body + " " + hair);
        }
    }
}
