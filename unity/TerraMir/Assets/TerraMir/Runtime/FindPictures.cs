// Step U837: the pictures of the journal's twenty finds (Core/Keepsakes), drawn when the page is first opened. A model lives only as long as its picture is being taken.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed class FindPictures
    {
        readonly Pictures pictures; readonly string[] keys = new string[20]; Material plain; Mesh last;
        public FindPictures()
        {
            for (int k = 0; k < keys.Length; k++) keys[k] = k.ToString();
            pictures = new Pictures(key => { int k = int.Parse(key); if (plain == null) plain = Pictures.Paint(null, false); if (last != null) Object.Destroy(last); last = Model(k / 4, k % 4); return (last, plain); }, 340, 16, 160);
        }
        public Texture Of(int set, int item) => pictures.Get(keys[set * 4 + item]);
        public void Update() { pictures.Update(); if (last != null) { Object.Destroy(last); last = null; } }
        public void Again() => pictures.Again();
        public void Destroy() { pictures.Destroy(); if (last != null) Object.Destroy(last); if (plain != null) Object.Destroy(plain); }

        static Mesh Model(int set, int item) => HeadlandArt.Shape("find", QualitySettings.activeColorSpace == ColorSpace.Gamma, (p, n, c, t) => { Herds.Keepsake(set, item, p, n, c, t); return true; });
    }
}
