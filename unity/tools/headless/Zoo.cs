// zoo=N (or zoo=cow,pig,…; zoo=decor:N:P the decorations with what moves on them, zoo=decor:dec_61,dec_35 these; zoo=folk:16 sixteen residents from the 16th on, zoo=kids, zoo=hats what is worn on the head, zoo=dyes:K the decorations that can be painted): the models of the animals stand in rows before the camera, N to a picture page (zoo=N:P the page P), each as large as the others, for a look at them all. …@30 turns them.
using System; using System.Collections.Generic; using System.Linq; using System.Reflection; using TerraMir; using TerraMir.Core; using UnityEngine; using UnityEngine.Rendering;
sealed class Zoo : MonoBehaviour
{
    public static string What = ""; public static float Turn = 145; List<Mesh> list; Material mat;
    public static void Begin(LandView v, string what) { int turned = what.IndexOf('@'); if (turned > 0) { Turn = float.Parse(what.Substring(turned + 1)); what = what.Substring(0, turned); } What = what; v.gameObject.AddComponent<Zoo>(); }
    void LateUpdate()
    {
        var v = UnityEngine.Object.FindFirstObjectByType<LandView>(); var cam = Camera.main; if (v == null || cam == null) return; const BindingFlags ALL = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        if (list == null)
        {
            var hen = UnityEngine.Object.FindFirstObjectByType<HenView>(); mat = typeof(HenView).GetField("mat", ALL).GetValue(hen) as Material;
            var all = typeof(HenView).GetFields(ALL).Where(f => f.FieldType == typeof(Mesh)).Select(f => f.GetValue(hen) as Mesh).Concat(typeof(HenView).GetFields(ALL).Where(f => f.FieldType == typeof(Mesh[])).SelectMany(f => (Mesh[])f.GetValue(hen) ?? new Mesh[0])).Concat(((System.Collections.IDictionary)typeof(HenView).GetField("sceneMesh", ALL).GetValue(hen)).Values.Cast<Mesh>()).Concat(new[] { "hull", "rower" }.SelectMany(f => (Mesh[])typeof(RowingView).GetField(f, ALL).GetValue(UnityEngine.Object.FindFirstObjectByType<RowingView>()))).Append((Mesh)typeof(RowingView).GetField("oar", ALL).GetValue(UnityEngine.Object.FindFirstObjectByType<RowingView>())).Concat(typeof(ShipView).GetFields(ALL).Where(f => f.FieldType == typeof(Mesh)).Select(f => f.GetValue(UnityEngine.Object.FindFirstObjectByType<ShipView>()) as Mesh)).Where(m => m != null && m.name.StartsWith("Building ")).GroupBy(m => m.name).Select(g => g.First()).ToList(); double big(Mesh m) => m.bounds.size.x * m.bounds.size.y * m.bounds.size.z;
            if (What.StartsWith("decor:"))
            {
                var d = UnityEngine.Object.FindFirstObjectByType<DecorView>(); mat = typeof(DecorView).GetField("mat", ALL).GetValue(d) as Material; var kinds = (System.Collections.IDictionary)typeof(DecorView).GetField("kinds", ALL).GetValue(d); all.Clear(); var whole = typeof(DecorView).GetMethod("Composed", ALL); for (int q = 0; q < Statues.LIST.Length + Souvenirs.LIST.Length; q++) typeof(DecorView).GetMethod("Of", ALL, null, new[] { typeof(int) }, null).Invoke(d, new object[] { Statues.FIRST + q }); foreach (string named in What.Substring(6).Split(',')) if (named.StartsWith("dec_") && int.TryParse(named.Substring(4), out int asked)) typeof(DecorView).GetMethod("Of", ALL, null, new[] { typeof(int) }, null).Invoke(d, new object[] { asked });      // dressed when it is asked for
                foreach (System.Collections.DictionaryEntry e in kinds) { var o = (Mesh)e.Value.GetType().GetField("Whole", ALL).GetValue(e.Value); var c = (Mesh)whole.Invoke(d, new object[] { e.Key, o, 0 }); if (c != o) c.name = o.name; all.Add(c); } What = What.Substring(6);
            }
            if (What.StartsWith("dyes:"))   // step U867: each decoration that can be painted, the first in the colour K, the next in the one after it; dyes:0 as they came, dyes:3! all in the colour 3
            {
                var d = UnityEngine.Object.FindFirstObjectByType<DecorView>(); mat = typeof(DecorView).GetField("mat", ALL).GetValue(d) as Material; var of = typeof(DecorView).GetMethod("Of", ALL, null, new[] { typeof(int), typeof(int) }, null); var whole = typeof(DecorView).GetMethod("Composed", ALL); bool one = What.EndsWith("!"); int from = int.Parse(What.Substring(5).TrimEnd('!'));
                list = Dyes.KINDS.Keys.OrderBy(t => t).Select((t, k) => { int dye = from == 0 ? 0 : one ? from : (from - 1 + k) % Dyes.COLOURS.Length + 1; var o = of.Invoke(d, new object[] { t, dye }); var c = (Mesh)whole.Invoke(d, new object[] { t, o.GetType().GetField("Whole", ALL).GetValue(o), dye }); c.name = "Building dec_" + t; return c; }).ToList();
            }
            else if (char.IsDigit(What[0])) { var q = What.Split(':'); int n = int.Parse(q[0]), p = q.Length > 1 ? int.Parse(q[1]) : 0; list = all.Where(m => m.vertexCount > 300 && big(m) > .0005).Skip(n * p).Take(n).ToList(); }
            else if (What.StartsWith("site:"))      // step U880: buildings as they stand, bld_house_v0, pass_small …
            {
                var sv = UnityEngine.Object.FindFirstObjectByType<SiteView>(); var model = typeof(SiteView).GetMethods(ALL).First(m => m.Name == "Model" && m.ReturnType == typeof(Mesh)); list = What.Substring(5).Split(',').Select(w => (Mesh)model.Invoke(sv, new object[] { w }) ?? UnityEngine.Object.FindFirstObjectByType<HeadlandArt>().Meshes.GetValueOrDefault(w)).Where(m => m != null).ToList();
                var art = UnityEngine.Object.FindFirstObjectByType<HeadlandArt>(); mat = list.Count > 0 && (art.Meshes.Values.Contains(list[0]) || ((HashSet<Mesh>)typeof(SiteView).GetField("painted", ALL).GetValue(sv)).Contains(list[0])) ? art.Surface : (Material)typeof(SiteView).GetField("mat", ALL).GetValue(sv);
            }
            else if (What.StartsWith("flora:"))      // step U1001: what grows, as the land draws it: zoo=flora:bush,snowBush,jungleBush/low (as from afar)
            {
                var kinds = (System.Collections.IDictionary)typeof(FloraView).GetField("kinds", ALL).GetValue(UnityEngine.Object.FindFirstObjectByType<FloraView>()); list = new List<Mesh>(); foreach (string word in What.Substring(6).Split(',')) { var q = word.Split('/'); if (!kinds.Contains(q[0])) continue; var k = kinds[q[0]]; var made = k.GetType(); mat = (Material)made.GetField("Mat", ALL).GetValue(k); list.Add((Mesh)made.GetField(q.Length > 1 ? "LowMesh" : "Mesh", ALL).GetValue(k)); }
            }
            else if (What.StartsWith("shape:")) { var figure = typeof(BuildingView).GetMethod("Figure", BindingFlags.Static | BindingFlags.NonPublic); list = What.Substring(6).Split(',').Select(w => (Mesh)figure.Invoke(null, new object[] { w, false })).Where(m => m != null).ToList(); }      // step U882: models of Core/Herds that no exported one stands for
            else if (What == "hats") list = Enumerable.Range(0, FigureShape.HAIRS).Select(k => { Wardrobe.Wear(k, false, k, Wardrobe.TintsOf(k)[k % 8], Wardrobe.SKINS[k % 6], k < FigureShape.LONG || k == FigureShape.HAT || k == FigureShape.CAP ? k % 4 : 4 + k % 4, Wardrobe.CLOTHS[k]); var m = Figures.Whole(k, false, Wardrobe.CLOTHS[k]); m.name = "Building w" + k; return m; }).ToList();   // step U854
            else if (What.StartsWith("folk") || What.StartsWith("kids")) { bool child = What[0] == 'k'; var q = What.Split(':'); int from = q.Length > 1 ? int.Parse(q[1]) : 0; list = Enumerable.Range(from, child ? 8 : 16).Select(k => { var m = Figures.Whole(k, child, Folk.Cols[k % Folk.Cols.Length]); m.name = "Building " + What[0] + k; return m; }).ToList(); }
            else list = What.Split(',').Select(w => all.Find(m => m.name == "Building " + w)).Where(m => m != null).ToList();
            Console.WriteLine("zoo: " + string.Join(" ", list.Select(m => m.name.Replace("Building ", ""))));
            foreach (var m in list) if (Passing.Meant(m.name)) m.name += " stone";   // nearer than half of the way it would grow see-through (Core/Passing)
        }
        int cols = (int)Math.Ceiling(Math.Sqrt(list.Count * 1.9)), rows = (list.Count + cols - 1) / cols; var t = cam.transform; float far = 9, w = far * 2 * Mathf.Tan(cam.fieldOfView * .5f * Mathf.Deg2Rad) * .92f, step = Mathf.Min(w / rows, w * 1.9f / cols);
        for (int k = 0; k < list.Count; k++)
        {
            var m = list[k]; var b = m.bounds; float size = step * .8f / Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z)); var at = t.position + t.forward * far + t.right * ((k % cols - (cols - 1) * .5f) * step) - t.up * ((k / cols - (rows - 1) * .5f) * step);
            var turn = Quaternion.AngleAxis(Mathf.Atan2(t.forward.x, t.forward.z) * Mathf.Rad2Deg + Turn, Vector3.up); Draws.One(m, Matrix4x4.TRS(at, turn, Vector3.one * size) * Matrix4x4.Translate(-b.center), mat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }
    }
}
