// board=1: the small pictures of the buildings (board=decor: of the decorations, board=finds: of the journal's finds) side by side on paper, as the menus show them (with shot=)
using System.Linq; using TerraMir; using TerraMir.Core; using UnityEngine;
sealed class Board : MonoBehaviour
{
    static string what; static Texture2D white; FindPictures finds; void Update() => finds?.Update();
    public static void Begin(LandView v, string w) { what = w; Object.FindFirstObjectByType<EarthTool>().enabled = false; v.gameObject.AddComponent<Board>(); }
    void OnGUI()
    {
        var v = Object.FindFirstObjectByType<LandView>(); var s = Object.FindFirstObjectByType<SiteView>(); var d = Object.FindFirstObjectByType<DecorView>(); if (v == null || s == null) return;
        if (what == "finds") finds ??= new FindPictures(); var keys = what == "finds" ? Enumerable.Range(0, 20).Select(k => k.ToString()).ToList() : what == "decor" ? v.Decor.Kinds.Keys.ToList() : Construction.Menu.Concat(new[] { "hall" }).Concat(Enumerable.Range(0, Monuments.KEYS.Length).Select(k => "@wonder" + k)).ToList();
        int cols = what == "finds" ? 7 : Mathf.CeilToInt(Mathf.Sqrt(keys.Count * Screen.width / (float)Screen.height)); float c = Mathf.Min(Screen.width / (float)cols, Screen.height / (float)((keys.Count + cols - 1) / cols));
        if (white == null) white = Texture2D.whiteTexture; var was = GUI.color; GUI.color = new Color(.98f, .95f, .88f); GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), white); GUI.color = was;
        for (int k = 0; k < keys.Count; k++)
        {
            var pic = what == "finds" ? finds.Of(k / 4, k % 4) : what == "decor" ? d.Preview(keys[k]) : keys[k][0] == '@' ? s.Wonder(keys[k][7] - '0') : s.Preview(keys[k]); if (pic == null) continue;
            GUI.DrawTexture(new Rect(k % cols * c + 4, k / cols * c + 4, c - 8, c - 8), pic, ScaleMode.ScaleToFit, true);
        }
    }
}
