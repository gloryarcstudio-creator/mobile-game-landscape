// Step U1218: the pictures for the telescope (Core/Skypaint). They are painted beside the game (Hands) as soon as the observatory is opened, and are given back when the player leaves it.
using System;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public static class Skyglass
    {
        public const int FIELD = 8, MILKY = 9, SPARK = 10, RIM = 11, CHART = 12, ALL = 13;      // before them stand the pictures of Core/Eyepiece
        static readonly Hands.Job[] jobs = new Hands.Job[ALL]; static readonly byte[][] drawn = new byte[ALL][]; static readonly Texture2D[] made = new Texture2D[ALL]; static int round; public static double Phase { get; private set; }
        static readonly int[] WIDE = { Skypaint.MOON, Skypaint.WIDE, Skypaint.GIANT, Skypaint.WIDE, Skypaint.CLOUD, Skypaint.CLOUD, Skypaint.WIDE, Skypaint.PAIR, Skypaint.FIELD, Skypaint.BANDW, Skypaint.SPARK, Skypaint.RIM, Skypaint.CHARTW };

        public static double Days => (DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalDays;
        public static float Day => 1 - Mathf.Clamp01(((float)EveningView.Eve - .15f) / .5f);
        public static void Begin()
        {
            if (jobs[0] != null) return; int mine = ++round; double phase = Phase = Skypaint.Phase(Days), day = Day; var paint = new Func<byte[]>[] { () => Skypaint.Moon(phase, day), Skypaint.Saturn, Skypaint.Jupiter, Skypaint.Comet, Skypaint.Pleiades, Skypaint.Nebula, Skypaint.Galaxy, Skypaint.Albireo, Skypaint.Field, Skypaint.Milky, Skypaint.Spark, Skypaint.Rim, Skypaint.Backdrop };
            foreach (int k in new[] { RIM, FIELD, CHART, SPARK, MILKY, 0, 1, 2, 3, 4, 5, 6, 7 }) { int n = k; jobs[n] = Hands.Begin("the sky " + n, () => { if (mine != round) return; var px = paint[n](); if (mine == round) drawn[n] = px; }); }
        }
        // null: it is still being painted
        public static Texture2D Of(int k, bool now = false)
        {
            if (made[k] != null) return made[k]; if (jobs[k] == null || !now && !jobs[k].Done || !Hands.Need(jobs[k]) || drawn[k] == null) return null;
            var t = new Texture2D(WIDE[k], drawn[k].Length / 4 / WIDE[k], TextureFormat.RGBA32, true) { name = "Sky " + k, hideFlags = HideFlags.HideAndDontSave, wrapMode = k == FIELD ? TextureWrapMode.Repeat : TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear }; var px = new Color32[drawn[k].Length / 4]; var from = drawn[k]; for (int i = 0; i < px.Length; i++) px[i] = new Color32(from[i * 4], from[i * 4 + 1], from[i * 4 + 2], from[i * 4 + 3]);
            t.SetPixels32(px); t.Apply(true, true); drawn[k] = null; made[k] = t; return t;
        }
        public static void Clear() { round++; for (int k = 0; k < ALL; k++) { jobs[k] = null; drawn[k] = null; if (made[k] != null) UnityEngine.Object.Destroy(made[k], .5f); made[k] = null; } }
    }
}
