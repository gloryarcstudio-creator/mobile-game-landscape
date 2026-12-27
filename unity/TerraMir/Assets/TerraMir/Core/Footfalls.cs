// Step U931: footsteps. On a walk beside a resident, and from close by, one hears what they walk on: grass, sand, snow, boards, flagstones, gravel, shallow water. A foot comes down when the
// legs are farthest apart (Core/Figure: at every half turn of the beat); of all who walk near only the nearest few are heard.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Footfalls : IVoiced, IRustling
    {
        public enum Ground { Grass, Earth, Sand, Snow, Rock, Boards, Stone, Gravel, Water }
        public const double REACH = 7, FROM = 15, BEAT = 11, SLOW = .22; public const int MOST = 2;      // so far from the middle; the view so near; Core/Figure's steps; slower than this nobody walks; so many at once

        public Action<double, double, double, string, double, double> Tone { get; set; }
        public Action<double, double, double, double, double> Rustle { get; set; }
        public Func<double> CamX = () => 0, CamZ = () => 0, CamDist = () => 30;
        public int Steps; public Ground Last;

        struct Walker { public double X, Z, V; public bool On; }
        readonly LandShape land; readonly Func<List<Folk.Person>> folk; readonly Func<List<Kids.Kid>> kids; readonly Random dice = new Random(931); Walker[] was = new Walker[128]; readonly List<(double far, double x, double z, bool child, bool falls)> now = new List<(double, double, double, bool, bool)>(); readonly double[] kind = new double[4];
        public Footfalls(LandShape land, Func<List<Folk.Person>> folk, Func<List<Kids.Kid>> kids = null) { this.land = land; this.folk = folk; this.kids = kids; }

        // what lies under a foot at x, z, whose sole is at y
        public Ground Under(double x, double z, double y)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return Ground.Water; int c = land.Idx(i, j); if (land.BridgeAt[c] != 0 || land.StairCell[c] != 0 || y > land.SampleY(x, z) + .07) return Ground.Boards;      // a bridge, a stair, the floor of a house, a pier
            if (land.Path[c] != 0) switch (Lanes.Known(land.Lane[c])) { case Lanes.PLANKS: return Ground.Boards; case Lanes.GRAVEL: return Ground.Gravel; default: return Ground.Stone; }
            if (y < LandShape.WATER + .03) return Ground.Water; LandSurface.BayWeights(x, z, kind, land.ArtRevision); if (kind[3] > .5) return Ground.Snow; if (kind[2] > .5) return Ground.Rock; if (kind[0] > .5 || LandShape.LevelY(land.Heights[c]) <= Turf.BEACH && (land.Turf == null || !land.Green(c))) return Ground.Sand; return land.Green(c) ? Ground.Grass : Ground.Earth;
        }

        public void Update(double dt, double t)
        {
            if (Rustle == null || dt <= 0) return; double zoom = Math.Min(1, (FROM - CamDist()) / 6); if (zoom <= 0) return; now.Clear(); int at = 0;
            foreach (var f in folk()) Look(at++, f.X + f.DX, f.Z + f.DZ, f.Ph, !f.Swim && f.State != "work" && Math.Abs(f.RotX) < 1, false, dt, t);
            var small = kids?.Invoke(); if (small != null) foreach (var h in small) Look(at++, h.X + h.Wx, h.Z + h.Wz, h.Ph, h.Shown && h.Slide == 0 && h.Y - h.Gy < .12, true, dt, t);
            if (now.Count > MOST) now.Sort((p, q) => p.far.CompareTo(q.far)); for (int k = 0; k < now.Count && k < MOST; k++) if (now[k].falls) { double near = 1 - now[k].far / REACH; Step(near * near * zoom, now[k].x, now[k].z, now[k].child); }      // of a crowd two pairs of feet
        }

        void Look(int at, double x, double z, double ph, bool walks, bool child, double dt, double t)
        {
            if (at >= was.Length) Array.Resize(ref was, was.Length * 2); ref var w = ref was[at]; double v = w.On ? TerraMath.JsHypot(x - w.X, z - w.Z) / dt : 0; w.V += ((v > 6 ? 0 : v) - w.V) * Math.Min(1, dt * 8); w.X = x; w.Z = z; w.On = true; if (!walks || w.V < SLOW) return;
            double b = t * BEAT + ph, far = TerraMath.JsHypot(x - CamX(), z - CamZ()); if (far < REACH) now.Add((far, x, z, child, Math.Floor(b / Math.PI) != Math.Floor((b - dt * BEAT) / Math.PI)));
        }

        void Step(double near, double x, double z, bool child)
        {
            Steps++; double k = near * (.75 + .5 * dice.NextDouble()) * (child ? .7 : 1), luck = (.92 + .16 * dice.NextDouble()) * (child ? 1.25 : 1); Last = Under(x, z, land.StandY(x, z));
            switch (Last)
            {
                case Ground.Grass: this.Hiss(1500 * luck, 800, .10, .017 * k, .8); break;
                case Ground.Earth: this.Hiss(700 * luck, 380, .08, .020 * k, .9); this.Beep(95 * luck, .05, .006 * k, "sine", 60); break;
                case Ground.Sand: this.Hiss(2600 * luck, 1500, .13, .014 * k, .7); break;
                case Ground.Snow: this.Hiss(1900 * luck, 2900, .15, .020 * k, 2.4); this.Hiss(700 * luck, 420, .07, .012 * k, 1); break;
                case Ground.Rock: this.Hiss(1900 * luck, 1000, .045, .018 * k, 1.1); this.Beep(210 * luck, .03, .005 * k, "triangle", 130); break;
                case Ground.Boards: this.Beep(150 * luck, .08, .013 * k, "triangle", 88); this.Hiss(620 * luck, 340, .05, .022 * k, 1.2); break;
                case Ground.Stone: this.Hiss(2300 * luck, 1300, .035, .018 * k, 1.3); this.Beep(320 * luck, .025, .006 * k, "triangle", 190); break;
                case Ground.Gravel: for (int q = 0; q < 2; q++) this.Hiss((2100 + 900 * q) * luck, 1500, .07 + .04 * q, .014 * k, 1.5); break;
                case Ground.Water: this.Hiss(1000 * luck, 480, .18, .024 * k, 1); this.Beep(420 * luck, .07, .006 * k, "sine", 820); break;
            }
        }
    }
}
