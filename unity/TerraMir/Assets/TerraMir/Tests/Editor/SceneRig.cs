// What the tests of the resident scenes share (from step U556): the v540 world as the page starts it, its five residents where they
// stand, its view (17.45, 13.95, distance 35) with the camera's place and three.js matrices, a Lehmer generator for Math.random, clear
// weather, the evening at .1, the wind at .4. A row of the probe is: the frame, the generator's state, the scene's numbers (the test
// gives them), the resident's x, z, rotation y, x, z and height above the ground, how many of each part are drawn, then on some rows
// their matrices in order.
using System;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public sealed class SceneRig
    {
        // how near two bodies lie, each a line of this length along its heading
        public static double Apart((double x, double z, double h) a, (double x, double z, double h) b, double length)
        {
            double d = 9; for (int i = -2; i <= 2; i++) for (int j = -2; j <= 2; j++) d = System.Math.Min(d, TerraMath.JsHypot(a.x + System.Math.Cos(a.h) * length * i / 4 - b.x - System.Math.Cos(b.h) * length * j / 4, a.z + System.Math.Sin(a.h) * length * i / 4 - b.z - System.Math.Sin(b.h) * length * j / 4)); return d;
        }

        public readonly LandShape land; public readonly Lands lands; public readonly Construction sites; public readonly Folk folk;
        public long seed; public int says, chron;
        static readonly double[] PM = { 2.179634027400568, 0, 0, 0, 0, 3.4874144438409087, 0, 0, 0, 0, -1.003338898163606, -1, 0, 0, -1.001669449081803, 0 };
        static readonly double[] VM = { 0.9820042351172704, -0.12453066051297472, 0.14198519924255182, 0, 1.387778780781446e-17, 0.7518057291408954, 0.659384671971473, 0,
                                        -0.18885889497650066, -0.6475185404473985, 0.7382764100017866, 0, -14.501392317874187, 10.303776790223539, -48.56785925267323, 1 };
        static readonly double[][] AT = { new[] { 14.5, 13.5 }, new[] { 11.5, 15.5 }, new[] { 14.5, 15.5 }, new[] { 13.5, 12.5 }, new[] { 14.5, 13.5 } };

        // houses: finished cottages at i, j added to the start
        public SceneRig(params int[][] houses)
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            land = LandShape.FromWorld(w);
            lands = Lands.FromWorld(w, land);
            var works = new Earthworks(land, lands, new LandSurface(land));
            sites = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes))
                if (b.I >= 0) sites.AddStart(b.Type, b.I, b.J, b.Ruin);
            foreach (var h in houses) sites.List.Add(new Building { T = "house", I = h[0], J = h[1], Done = true, Prog = 1, Lvl = 2, Style = "cottage" });
            sites.IndexBuildings();
            folk = new Folk(land, lands, sites.Hall.I, sites.Hall.J, 7, works.Stock) { Sites = sites };
            folk.People.Clear();
            foreach (var p in AT) folk.People.Add(new Folk.Person { X = p[0], Z = p[1], Wait = 2 });
        }

        public void Tree(params int[] cells) { foreach (int c in cells) { land.Obj[c] = Flora.T_TREE; folk.GrowS[c] = 1; } }

        double Lehmer() { seed = seed * 16807 % 2147483647; return (seed - 1) / 2147483646.0; }
        static double[] Apply(double[] e, double x, double y, double z)
        {
            double w = 1 / (e[3] * x + e[7] * y + e[11] * z + e[15]);
            return new[] { (e[0] * x + e[4] * y + e[8] * z + e[12]) * w, (e[1] * x + e[5] * y + e[9] * z + e[13]) * w, (e[2] * x + e[6] * y + e[10] * z + e[14]) * w };
        }
        public static double[] Project(double x, double y, double z) { var v = Apply(VM, x, y, z); return Apply(PM, v[0], v[1], v[2]); }

        // the page's hooks, the first try in a second
        public void Wire(ResidentScene s, long from)
        {
            seed = from; says = 0; chron = 0;
            s.Rand = Lehmer; s.Eve = () => .1; s.WetK = () => 0; s.WindS = () => .4; s.CamX = () => 17.45; s.CamZ = () => 13.95; s.CamDist = () => 35;
            s.CamPX = () => 22.41948197348931; s.CamPZ = () => 39.789674350062526; s.CamPY = () => -(VM[4] * VM[12] + VM[5] * VM[13] + VM[6] * VM[14]); s.Project = Project; s.CamQ = () => new[] { -0.3506857909776887, 0.08877652282816441, 0.033415736351384576, 0.9316767645299457 }; s.ChronOnce = key => chron++ == 0; s.Cool = 1;
            folk.SceneArrive = s.Arrive; folk.SceneHolds = s.Holds; s.Toast += (m, secs) => says++;
            Array.Clear(heard, 0, heard.Length);
            s.Tone = (f, dur, vol, wave, to, delay) => Hear(0, f, to, dur, vol, delay, wave == "sine" ? 1 : wave == "triangle" ? 2 : wave == "square" ? 3 : wave == "sawtooth" ? 4 : 1e6);
            s.Rustle = (f, to, dur, vol, q) => Hear(1, f, to, dur, vol, 0, q);
        }

        public Action Each;                            // what the probe does at the start of each frame (null: nothing; step U580)

        // the scene's sounds (step U629): how many tones and rustles, then sums over all of them: where they begin and end, how long and how loud, how late, the wave or the band
        readonly double[] heard = new double[8];
        void Hear(int kind, params double[] v) { heard[kind]++; for (int i = 0; i < v.Length; i++) heard[i + 2] += v[i]; }
        public void Heard(params double[] page)
        {
            string all = string.Join(", ", Array.ConvertAll(heard, v => v.ToString("R", System.Globalization.CultureInfo.InvariantCulture)));
            for (int i = 0; i < heard.Length; i++) Assert.AreEqual(page[i], heard[i], 1e-6 * Math.Max(1, Math.Abs(page[i])), "sound " + i + " of " + all);
        }

        // one frame of .05 s; true on the frame the scene calls its resident, who is then put on the cell at once (the folk are not run);
        // several residents: each on its own cell
        public bool Frame(ResidentScene s, double t, params int[] cells)
        {
            foreach (var p in folk.People) p.Y = land.StandY(p.X, p.Z) + p.SitY;   // as the folk's own frame leaves it
            Each?.Invoke();
            string before = s.St; s.Update(.05, t);
            if (before == "go" || s.St != "go") return false;
            var crew = s is CompanyScene b ? b.Band : new System.Collections.Generic.List<Folk.Person> { s.F };
            for (int k = 0; k < crew.Count; k++)
            {
                int c = cells.Length > k && cells[k] >= 0 ? cells[k] : s.C; var f = crew[k];
                Assert.IsFalse(folk.SceneFree(f), "another scene leaves the resident alone");
                f.X = c % land.W + .5; f.Z = c / land.W + .5; f.Path = null; if (f.State == "walk") Assert.IsTrue(s.Arrive(f));   // one who already stood there has come with the call
            }
            return true;
        }

        // the rows of a run: every `few` frames until `till`, then every `rare`; the matrices on every fourth of them
        public void Run(ResidentScene s, double[][] rows, int frames, int few, int till, int rare, Func<double[]> state, int startAt, int cell, int who, int stand = -1) =>
            RunCrew(s, rows, frames, few, till, rare, state, startAt, cell, 1, new[] { who }, new[] { stand });

        // the same for a scene of several residents (step U566): a row has the poses of `most` of them, zeros for those who are not there
        public void RunCrew(ResidentScene s, double[][] rows, int frames, int few, int till, int rare, Func<double[]> state, int startAt, int cell, int most, int[] who, int[] stand)
        {
            Folk.Person One(int k) => s is CompanyScene b ? k < b.Band.Count ? b.Band[k] : null : s.F;
            double t = 20; int row = 0; bool called = false;
            for (int q = 0; q < frames; q++)
            {
                t += .05;
                if (Frame(s, t, stand) && !called) { called = true; Assert.AreEqual(startAt, q, "starts"); Assert.AreEqual(cell, s.C, "the cell"); for (int k = 0; k < who.Length; k++) Assert.AreSame(folk.People[who[k]], One(k), "the resident"); Assert.IsNull(who.Length < most ? One(who.Length) : null); }
                int step = q < till ? few : rare; if (q % step != 0) continue;
                var r = rows[row++]; int at = 0, now = q;
                void Same(double v, string what) { Assert.AreEqual(r[at], v, 1e-9, what + " " + now); at++; }
                Same(q, "frame"); Assert.AreEqual((long)r[at++], seed, "seed " + q);
                var g = state(); for (int i = 0; i < g.Length; i++) Same(g[i], "scene " + i);
                for (int k = 0; k < most; k++)
                {
                    var f = One(k); double[] b = f != null ? new[] { f.X, f.Z, f.Rot, f.RotX, f.RotZ, f.SitY } : new double[6]; for (int i = 0; i < 6; i++) Same(b[i], "resident " + k + " " + i);
                }
                foreach (var p in s.Parts) if (p.Clear == null) Same(p.N, p.Mesh);   // the page has sprites for the pictures: the tests check the scene's numbers
                if (q % (step * 4) == 0) foreach (var p in s.Parts) if (p.Clear == null) for (int k = 0; k < p.N; k++) for (int i = 0; i < 16; i++) Same(p.M[k][i], p.Mesh + " " + k + " " + i);
                Assert.AreEqual(r.Length, at, "all of the row " + q);
            }
            if (who.Length > 0) Assert.IsTrue(called, "the scene came");   // a scene without residents calls nobody (step U601)
            Assert.AreEqual(rows.Length, row);
        }
    }
}
