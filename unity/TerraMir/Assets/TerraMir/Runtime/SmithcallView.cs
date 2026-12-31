// Step U1227: the forged things that the houses have (Building.Iron, Core/Ironfits, Core/Smithcall): one small mesh for each kind of house and each set of things, shaped beside the game (Hands), stands in the
// place of the house; the cockerel on the roof turns to the wind by itself. The lantern shines in the evening like those of the pier (SiteView.Lanterns).
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed partial class SiteView
    {
        sealed class Smithery { public Ironfits.Fit[] Fits; public Hands.Job Job; public readonly Sheet[] Drawn = new Sheet[1 << Ironfits.KINDS]; public readonly Mesh[] Mesh = new Mesh[1 << Ironfits.KINDS]; public readonly List<Quayside.Light> Light = new List<Quayside.Light>(); public bool Lost; }
        readonly Dictionary<OwnHouse, Smithery> smithery = new Dictionary<OwnHouse, Smithery>(); Hands.Job cocking; Sheet cockSheet; Mesh cockMesh; const float NEARLY = 34, AFAR = 60;      // how far away the small things are seen, and the weathercock

        // null: they are not known yet
        public Ironfits.Fit[] Fits(Building b) => Fitted(b)?.Fits;
        Smithery Fitted(Building b)
        {
            var h = Own(b); if (h == null) return null; if (smithery.TryGetValue(h, out var s)) { if (s.Job == null) return s; if (Forge.Beside && !s.Job.Done) return null; s.Lost = !Hands.Need(s.Job); s.Job = null; return s; }
            if (!Model(MeshName(b.T, b.I, b.J, b.Lvl, b.Style, b.Look), out var m)) return null; string name = m.name; bool dim = gamma; s = smithery[h] = new Smithery();
            s.Job = Hands.Begin("what the smith brings", () =>
            {
                var fits = Ironfits.Of(h, name); for (int bits = 1; bits < s.Drawn.Length; bits++) { int set = bits; s.Drawn[set] = Forged("Forged things", q => Herds.Fitted(q, fits, set)); Kindle(s.Drawn[set], dim, set == 1 << Ironfits.LAMP ? s.Light : new List<Quayside.Light>(), 0xf8cf79); } s.Fits = fits;
            });
            return null;
        }
        static Sheet Forged(string name, System.Action<Sculpt> draw) { var s = Shaping(); draw(Into(s)); var sheet = new Sheet { name = name }; Leaf(sheet, Shaped(s)); return sheet; }

        // after the houses
        void Smithed()
        {
            if (!haven) return; var eye = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
            foreach (var b in View.Sites.List)
            {
                if (b.Iron == 0 || !b.Done || b.Ruin || b.Pop >= 0 || b.T != "house" || View.Lands.Hidden(View.Land.Idx(b.I, b.J)) || InsideOf(b) != null) continue; var at = Stand(b, out var way); float far = (eye - at).magnitude; if (far > AFAR) continue;
                var s = Fitted(b); if (s == null || s.Fits == null) continue; var place = Matrix4x4.TRS(at, way, Vector3.one);
                int bits = b.Iron & (far > NEARLY ? 1 << Ironfits.VANE : s.Drawn.Length - 1); if (bits != 0) { if (s.Mesh[bits] == null && s.Drawn[bits] != null) s.Mesh[bits] = s.Drawn[bits].Build(); if (s.Mesh[bits] != null) Draws.One(s.Mesh[bits], place, mat, 0, null, 0, null, far > NEARLY ? ShadowCastingMode.Off : ShadowCastingMode.On, true); }
                var vane = s.Fits[Ironfits.VANE]; if (vane == null || !Smithcall.Has(b, Ironfits.VANE) || !Cockerel()) continue; var wind = View.Tables?.Wind; float t = Time.time, turn = wind == null ? 0 : (float)(wind.A + System.Math.PI + (.05 + .22 * wind.S) * System.Math.Sin(t * 1.35 + b.I) * System.Math.Sin(t * .47 + b.J));
                Draws.One(cockMesh, Matrix4x4.TRS(place.MultiplyPoint3x4(LandView.ToWorld(vane.At[0], vane.At[1] + Ironfits.VANEPOLE, vane.At[2])), Quaternion.AngleAxis(-turn * Mathf.Rad2Deg, Vector3.up), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
        }
        bool Cockerel()
        {
            if (cockMesh != null) return true; if (cocking == null) { cocking = Hands.Begin("the weathercock", () => cockSheet = Forged("Weathercock", Herds.Fitcock)); return false; }
            if (Forge.Beside && !cocking.Done || cockSheet == null && !Hands.Need(cocking) || cockSheet == null) return false; cockMesh = cockSheet.Build(); return true;
        }
        // their lanterns, to those of the village
        void Smithlights(List<Quayside.Light> into)
        {
            if (!haven) return; foreach (var b in View.Sites.List)
            {
                if (!Smithcall.Has(b, Ironfits.LAMP) || !b.Done || b.Ruin || b.T != "house" || View.Lands.Hidden(View.Land.Idx(b.I, b.J)) || InsideOf(b) != null) continue; var s = Fitted(b); if (s == null || s.Fits == null) continue; var at = Stand(b, out var way); var place = Matrix4x4.TRS(at, way, Vector3.one);
                foreach (var l in s.Light) { var p = place.MultiplyPoint3x4(LandView.ToWorld(l.X, l.Y, l.Z)); into.Add(new Quayside.Light { Kind = l.Kind, X = p.x, Y = p.y, Z = -p.z, Size = l.Size }); }
            }
        }
        void Unsmith() { foreach (var s in smithery.Values) foreach (var m in s.Mesh) if (m != null) Destroy(m); if (cockMesh != null) Destroy(cockMesh); }
    }
}
