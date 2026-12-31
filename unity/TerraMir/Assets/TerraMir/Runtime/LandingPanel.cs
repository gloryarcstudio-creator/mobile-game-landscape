// Step U1203 «Высадка»: a new game does not begin with a sheet of words but at sea. The first five come to the island in a boat under sail (Core/Landfall.Begin); the camera sails along behind them, the name
// of the game stands over the water, then it goes ashore with the first who leaps out and walks up to the hall. There the whole island is shown and the sheet of the first minutes opens (Runtime/HelloPanel).
// A touch goes there at once. With reduced motion there is only the sheet; the boat comes all the same.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        const float OFFSHORE = 7.5f, NAMED = 5.6f, VEIL = 1.3f, LONGEST = 80; const double LOOKON = 2.0;      // so many cells from the shore it begins, s that the name is there, that the first picture takes to come out; how long they are looked at by the hall
        int landing; float landFrom; Vector4 landHome; Company ferry; GUIStyle landTitle, landWords; float landU;      // landing: 0 no, 1 beside the boat, 2 beside the one who walks, 3 up over the island

        bool BeginLanding()
        {
            var boat = View.Landfall; if (boat == null || !boat.Begin(OFFSHORE) || boat.Reduced) return false;
            Rig.Here(); landHome = new Vector4(Rig.tx, Rig.tz, Rig.dist, Rig.yaw); landing = 1; landFrom = Time.unscaledTime; HushStroll(); ferry = new Company { Tower = true, Perched = true, Aside = .52 };
            Rig.WalkWith(p => { ferry.Set(boat.Bx, LandShape.WATER + .48, boat.Bz, 1.5, LandShape.WATER - 1, boat.Yaw + System.Math.PI, 0, Time.deltaTime); p[0] = ferry.X; p[1] = ferry.Y; p[2] = ferry.Z; p[3] = ferry.Turn; }, View.Open, ferry); Rig.Sudden(); return true;
        }

        void LandingTurn()
        {
            if (landing == 0) return; var boat = View.Landfall; if (landing == 3) { if (Rig.WalkK <= 0) EndLanding(); return; } if (Time.unscaledTime - landFrom > LONGEST || Rig.Walk == null) { EndLanding(); return; }
            if (landing == 1) { foreach (var r in boat.Riders) if (r.St == "walk") { landing = 2; ferry = null; BeginStroll(r.F, null); return; } if (boat.Riders.Count == 0) EndLanding(); return; }
            if (boat.Gathered > LOOKON || !boat.Holds(walker)) { landing = 3; Rig.WalkEnd(landHome); }
        }

        // the whole island as every game begins with it, and the sheet
        void EndLanding(bool sheet = true)
        {
            if (landing == 0) return; landing = 0; ferry = null; walker = null; walkerKid = null; Draws.Mate = null; if (Rig.Walk != null) Rig.WalkEnd(landHome); helloOpen = sheet;
        }

        void DrawLanding(float u, float left, float right, float top, float bottom)
        {
            if (Event.current.type != EventType.Repaint) return; float now = Time.unscaledTime - landFrom; var was = GUI.color; ShownStyles(u); if (now < VEIL) Veil(1 - now / VEIL);
            float name = Mathf.Clamp01((now - .5f) / .8f) * Mathf.Clamp01((NAMED - now) / .8f); if (name > 0) Named("Синий пролив", "Пять жителей и целый архипелаг", left, right, top + (bottom - top) * .03f, name, u);
            Skippable(left, right, bottom, landing == 3 ? 0 : Mathf.Clamp01((now - NAMED) / .6f), u); GUI.color = was;
        }

        // what the player is shown instead of the buttons (Runtime/ShorePanel too): a veil in the colour of parchment, a name with a line under it, how to go on
        void ShownStyles(float u)
        {
            if (landTitle != null && landU == u) return; landU = u;
            landTitle = new GUIStyle(GUI.skin.label) { font = Lettering.Title, fontSize = Mathf.RoundToInt(46 * u), alignment = TextAnchor.MiddleCenter, wordWrap = false }; landTitle.normal.textColor = Color.white;
            landWords = new GUIStyle(GUI.skin.label) { font = Lettering.Strong, fontSize = Mathf.RoundToInt(16 * u), alignment = TextAnchor.MiddleCenter, wordWrap = false }; landWords.normal.textColor = Color.white;
        }
        static void Veil(float k) { var c = Color.Lerp(new Color(.984f, .957f, .886f), new Color(.20f, .24f, .40f), (float)EveningView.Eve * .85f); c.a = k * k * (3 - 2 * k); GUI.color = c; GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture); }
        void Named(string name, string words, float left, float right, float y, float a, float u) { Written(new Rect(left, y, right - left, 62 * u), name, landTitle, a, 2.2f * u); Written(new Rect(left, y + 60 * u, right - left, 26 * u), words, landWords, a, 1.4f * u); }
        void Skippable(float left, float right, float bottom, float a, float u) => Written(new Rect(left, bottom - 34 * u, right - left, 26 * u), "Коснитесь, чтобы пропустить", landWords, a * .9f, 1.4f * u);
        // white words over the sea and the grass: with a soft dark edge
        static void Written(Rect r, string words, GUIStyle style, float a, float edge)
        {
            if (a <= 0) return; GUI.color = new Color(.05f, .22f, .26f, a * .22f); for (int k = 0; k < 12; k++) { float w = k * Mathf.PI / 6, far = edge * (k % 2 == 0 ? 1 : .55f); GUI.Label(new Rect(r.x + Mathf.Cos(w) * far, r.y + Mathf.Sin(w) * far + edge * .35f, r.width, r.height), words, style); }
            GUI.color = new Color(1, 1, 1, a); GUI.Label(r, words, style);
        }
    }
}
