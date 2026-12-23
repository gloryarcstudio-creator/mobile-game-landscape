// Step U693: residents with nothing to do who stand together turn to each other and talk by turns, one alone looks about, and the one the player has
// tapped turns to the player and waves. It only turns them (Folk.Person.Rot, which nothing but the picture reads while they stand) and tells
// Core/Figure what the hands do.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Manners
    {
        public const double NEAR = .8, TURN = 2.8, WAVE = 2.4;     // how near they talk; how long one speaks; how long the tapped one waves
        double[] face = new double[0], since = new double[0], home = new double[0]; int[] with = new int[0]; bool[] quiet = new bool[0]; Folk.Person greeted; double wave = -1;

        // with whom the k-th stands (how many others); whether it speaks now (of those who stand together one at a time); whether it waves
        public int With(int k) => k < with.Length ? with[k] : 0;
        public bool Speaks(int k) => With(k) > 0 && since[k] > .8 && !quiet[k];
        static double Chance(double k, double turn) { double w = Math.Sin(turn * 12.9898 + k * 78.233) * 43758.5453; return w - Math.Floor(w); }
        public bool Waves(Folk.Person f) => f != null && f == greeted && wave > 0;

        // idle: the k-th stands free, without work, scene or seat. toCam: the way to the player (three.js rotation.y)
        public void Update(double dt, double t, List<Folk.Person> L, Func<int, bool> idle, Folk.Person tapped, double toCam)
        {
            int n = L.Count; if (face.Length < n) { Array.Resize(ref face, n + 16); Array.Resize(ref since, n + 16); Array.Resize(ref home, n + 16); Array.Resize(ref with, n + 16); Array.Resize(ref quiet, n + 16); }
            if (tapped != greeted) { greeted = tapped; wave = tapped != null ? WAVE : -1; } else if (wave > 0) wave -= dt;
            double talk = Math.Floor(t / TURN);
            for (int k = 0; k < n; k++)
            {
                var f = L[k]; with[k] = 0; quiet[k] = f.Chat = false; if (!idle(k)) { since[k] = 0; continue; } if (since[k] == 0) home[k] = f.Rot; since[k] += dt;
                double x = 0, z = 0; for (int q = 0; q < n; q++)
                {
                    if (q == k) continue; var o = L[q]; double dx = o.X + o.DX - f.X - f.DX, dz = o.Z + o.DZ - f.Z - f.DZ; if (dx > NEAR || dx < -NEAR || dz > NEAR || dz < -NEAR || dx * dx + dz * dz > NEAR * NEAR || Math.Abs(o.Y - f.Y) > .3 || !idle(q)) continue;
                    x += dx; z += dz; with[k]++; if (!quiet[k]) quiet[k] = Chance(q, talk) > Chance(k, talk);
                }
                f.Chat = with[k] > 0;
                if (Waves(f)) face[k] = toCam; else if (with[k] > 0 && x * x + z * z > .0025) face[k] = Math.Atan2(x, z); else if (with[k] == 0) face[k] = home[k] + (Chance(k, Math.Floor(t / 5.5 + f.Ph)) - .5) * 1.7; else face[k] = f.Rot;
                double a = face[k] - f.Rot; f.Rot += Math.Atan2(Math.Sin(a), Math.Cos(a)) * Math.Min(1, dt * (Waves(f) ? 7 : 2.6));
            }
        }
    }
}
