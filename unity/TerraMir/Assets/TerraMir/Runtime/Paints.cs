// Step U1083: the pictures that the game paints itself (petals, blades of grass, bark, needles, moss, fronds, down, fur). Each takes up to half a second of reckoning, so they are painted beside the start (Hands)
// while the land is being laid out, and only what has come of it goes to the chip on the main thread.
using System;
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public static class Paints
    {
        sealed class One { public Func<byte[]> Paint; public int Wide, High; public TextureWrapMode Wrap = TextureWrapMode.Clamp; public bool Opaque; public Hands.Job Job; public Color32[] Px; public Texture2D Made; }
        // the longest first
        static readonly Dictionary<string, One> all = new Dictionary<string, One>
        {
            ["Pelts"] = new One { Paint = Pelts.Grain, Wide = Pelts.SIDE, High = Pelts.SIDE, Wrap = TextureWrapMode.Repeat, Opaque = true },
            ["Corolla"] = new One { Paint = Corollas.Picture, Wide = Corollas.ACROSS, High = Corollas.HIGH },
            ["Fronds"] = new One { Paint = Fronds.Picture, Wide = Fronds.WIDE * Fronds.KINDS, High = Fronds.HIGH },
            ["Bark"] = new One { Paint = Barks.Picture, Wide = Barks.WIDE, High = Barks.HIGH, Wrap = TextureWrapMode.Repeat },
            ["Needles"] = new One { Paint = Needles.Picture, Wide = Needles.WIDE, High = Needles.HIGH },
            ["Moss"] = new One { Paint = Mosses.Picture, Wide = Mosses.WIDE, High = Mosses.HIGH },
            ["Frond"] = new One { Paint = Pinnate.Leaf, Wide = Pinnate.WIDE, High = Pinnate.HIGH },
            ["Palm"] = new One { Paint = Pinnate.Wood, Wide = Pinnate.AROUND, High = Pinnate.UP, Wrap = TextureWrapMode.Repeat },
            ["Says"] = new One { Paint = Says.Picture, Wide = Says.SIDE * Says.KINDS, High = Says.SIDE },
            ["Down"] = new One { Paint = Downs.Picture, Wide = Downs.SIDE * 2, High = Downs.SIDE },
        };

        public static void Begin() { foreach (var kv in all) Ask(kv.Key, kv.Value); }
        static void Ask(string name, One o)
        {
            if (o.Made != null || o.Job != null) return; var paint = o.Paint; bool opaque = o.Opaque;
            o.Job = Hands.Begin("the picture " + name, () => { var from = paint(); var px = new Color32[from.Length / 4]; for (int k = 0; k < px.Length; k++) px[k] = new Color32(from[k * 4], from[k * 4 + 1], from[k * 4 + 2], opaque ? (byte)255 : from[k * 4 + 3]); o.Px = px; });
        }
        // kept for good: a new game in the same run has them at once
        public static Texture2D Of(string name)
        {
            var o = all[name]; if (o.Made != null) return o.Made; Ask(name, o); bool well = Hands.Need(o.Job); o.Job = null; if (!well) return Texture2D.whiteTexture;
            o.Made = new Texture2D(o.Wide, o.High, TextureFormat.RGBA32, true, true) { name = name, wrapMode = o.Wrap, filterMode = FilterMode.Trilinear }; o.Made.SetPixels32(o.Px); o.Px = null; o.Made.Apply(true, true); return o.Made;
        }
    }
}
