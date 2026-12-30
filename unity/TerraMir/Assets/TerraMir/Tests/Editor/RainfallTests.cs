// The rain as one sees it (step U1134, Core/Rainfall) and what the residents carry in it (Core/Brollies).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class RainfallTests
    {
        const double DT = 1 / 30.0;
        static bool Sea(double x, double z, out double y, out bool water) { water = x > 10; y = water ? .95 : 1.2; return z < 14; }
        static Rainfall Raining(double seconds, double dist = 9, double storm = 0, double wind = .5) { var r = new Rainfall(); for (double t = 0; t < seconds; t += DT) r.Update(DT, 1, storm, .7, wind, 10, 12, dist, Sea); return r; }

        [Test]
        public void TheLandGetsWetAndDriesSlowly()
        {
            var r = Raining(3); Assert.That(r.Wet, Is.InRange(.2, .8)); double was = r.Wet; for (int k = 0; k < 300; k++) r.Update(DT, 1, 0, 0, .5, 10, 12, 9, Sea); Assert.AreEqual(1, r.Wet, 1e-9); int n = 0; while (r.Wet > 0 && n < 9999) { r.Update(DT, 0, 0, 0, .5, 10, 12, 9, Sea); n++; Assert.AreEqual(0, r.Count, "no drop falls any more"); }
            Assert.That(n * DT, Is.InRange(30, 90)); Assert.Greater(was, 0); r = new Rainfall(); r.Update(DT, 0, 0, 0, .5, 10, 12, 9, Sea); Assert.AreEqual(0, r.Wet); Assert.AreEqual(0, r.Much);
        }

        [Test]
        public void TheStreaksFallWithTheWind()
        {
            var r = Raining(2); Assert.AreEqual(1, Math.Sqrt(r.Way.Sum(q => q * q)), 1e-9); Assert.Less(r.Way[1], -.9, "down"); Assert.Greater(r.Way[0] * Math.Sin(.7) + r.Way[2] * Math.Cos(.7), .05, "and aside, where it blows to");
            Assert.That(-r.Fallen[1], Is.InRange(1.8 * Rainfall.SPEED, 2.1 * Rainfall.SPEED)); var calm = Raining(1, 9, 0, 0); Assert.AreEqual(-1, calm.Way[1], 1e-9); Assert.Greater(Raining(1, 9, 1).Much, calm.Much, "a storm pours harder");
        }

        [Test]
        public void TheBoxIsAsWideAsThePictureShows()
        {
            var sides = new HashSet<double>(); double was = 0; for (double d = 3; d < 60; d += .1) { double s = Rainfall.Wide(d); Assert.GreaterOrEqual(s, was, "never smaller further away"); Assert.That(s / Math.Max(4, Math.Min(42, d)), Is.InRange(1.6, 3.2), "at " + d); was = s; sides.Add(Math.Round(s, 6)); }
            Assert.Less(sides.Count, 12, "it grows in steps");
        }

        [Test]
        public void DropsBurstOnTheGroundAndDrawRingsOnTheWater()
        {
            var r = Raining(2); Assert.Greater(r.Count, 100); int wet = 0, dry = 0; for (int k = 0; k < r.Count; k++)
            {
                var d = r.Drops[k]; if (d.Life <= 0) continue; Assert.That(d.T, Is.InRange(0, d.Life)); Assert.Less(d.Z, 14, "nothing where nothing is seen"); Assert.LessOrEqual(Math.Sqrt((d.X - 10) * (d.X - 10) + (d.Z - 12) * (d.Z - 12)), 9.01); Assert.AreEqual(d.X > 10, d.Water); Assert.AreEqual(d.Water ? .95 : 1.2, d.Y); if (d.Water) wet++; else dry++;
            }
            Assert.Greater(wet, 30); Assert.Greater(dry, 30); Assert.AreEqual(0, Raining(1, 40).Count, "from afar one does not see them");
        }

        [Test]
        public void TheUmbrellasAreAsLargeAsBefore([Range(0, 6)] int kind)
        {
            List<double> pos = new List<double>(), nor = new List<double>(), col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Herds.Shape("umb" + kind, pos, nor, col, tri)); Assert.Less(tri.Count / 3, 1500); double far = 0, top = -9, low = 9;
            for (int k = 0; k < pos.Count; k += 3) { far = Math.Max(far, Math.Sqrt((pos[k] - .07) * (pos[k] - .07) + (pos[k + 2] - .03) * (pos[k + 2] - .03))); top = Math.Max(top, pos[k + 1]); low = Math.Min(low, pos[k + 1]); }
            Assert.That(far, Is.InRange(.24, .275)); Assert.That(top, Is.InRange(.78, .82)); Assert.That(low, Is.InRange(.22, .26), "the crook is where the page's stick ended"); var own = Evening.Lin(Umbrellas.UMB_COL[kind]); int like = 0; for (int k = 0; k < col.Count; k += 3) { double l = col[k] + col[k + 1] + col[k + 2], o = own[0] + own[1] + own[2]; if (l > .1 && Math.Abs(col[k] / l - own[0] / o) + Math.Abs(col[k + 2] / l - own[2] / o) < .03) like++; } Assert.Greater(like, col.Count / 3 / 5, "in its own colour");
        }

        [Test]
        public void AHailstoneIsSmall() { List<double> pos = new List<double>(), nor = new List<double>(), col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Herds.Shape("hl_stone", pos, nor, col, tri)); Assert.Less(pos.Max(), .018); Assert.Less(tri.Count / 3, 90); }

        // step U1136
        [Test]
        public void UnderASmallCloudItRainsOnlyThere()
        {
            var r = new Rainfall(); for (int k = 0; k < 90; k++) r.Under(DT, 1, .7, .4, 10, 12, 1.3, 3.2, 14, Sea); Assert.AreEqual(2.6, r.Side, 1e-9); Assert.AreEqual(3.2, r.High, 1e-9); Assert.AreEqual(0, r.Wet, "the land round it stays dry"); Assert.AreEqual(Rainfall.UNDER_DROPS, r.Count);
            for (int k = 0; k < r.Count; k++) { var d = r.Drops[k]; if (d.Life > 0) Assert.LessOrEqual(Math.Sqrt((d.X - 10) * (d.X - 10) + (d.Z - 12) * (d.Z - 12)), 1.3); }
            r.Under(DT, 0, .7, .4, 10, 12, 1.3, 3.2, 14, Sea); Assert.AreEqual(0, r.Count); Assert.AreEqual(0, r.Fallen[1]);
        }
    }
}
