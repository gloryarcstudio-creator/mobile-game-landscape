// First, simple land tool for the stage 2 build: «Поднять» / «Опустить» change the level of the cells under
// the finger by one, once per cell per stroke, and the ground eases to the new height like in the prototype.
// The prototype's real earthworks (3x3 brush, preview, cost in earth and stone, confirm, undo) are ported next.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed class EarthTool : MonoBehaviour
    {
        public enum Mode { Camera, Raise, Lower }
        public Mode Current = Mode.Camera;
        public LandView View;
        public CameraRig Rig;
        readonly System.Collections.Generic.HashSet<int> stroke = new System.Collections.Generic.HashSet<int>();
        GUIStyle btn, btnOn;

        void Update()
        {
            Rig.PanEnabled = Current == Mode.Camera;
            if (Current == Mode.Camera) return;
            bool down; Vector2 pos;
            if (Input.touchCount == 1) { var t = Input.GetTouch(0); down = t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled; pos = t.position; }
            else if (Input.touchCount == 0) { down = Input.GetMouseButton(0); pos = Input.mousePosition; }
            else { stroke.Clear(); return; }
            if (!down || OverButtons(pos)) { if (!down) stroke.Clear(); return; }
            if (!View.Pick(Rig.GetComponent<Camera>().ScreenPointToRay(pos), out double gx, out double gz)) return;
            var land = View.Land;
            int i = (int)System.Math.Floor(gx), j = (int)System.Math.Floor(gz);
            if (!land.Inb(i, j)) return;
            int c = land.Idx(i, j);
            if (!stroke.Add(c)) return;
            int lvl = land.Heights[c] + (Current == Mode.Raise ? 1 : -1);
            if (lvl < LandShape.MINL || lvl > LandShape.MAXL) { View.Surface.Flash[c] = 1; View.Surface.Activate(c); return; }
            land.SetLevel(c, lvl);
            View.Surface.Activate(c);
        }

        float Unit => Mathf.Max(1, Screen.dpi > 0 ? Screen.dpi / 160f : Screen.height / 400f);
        Rect ButtonRect(int k) { float u = Unit, w = 96 * u, h = 40 * u, pad = 8 * u; return new Rect(pad + k * (w + pad), Screen.height - h - pad, w, h); }
        bool OverButtons(Vector2 screen)
        {
            var p = new Vector2(screen.x, Screen.height - screen.y);
            for (int k = 0; k < 3; k++) if (ButtonRect(k).Contains(p)) return true;
            return false;
        }

        void OnGUI()
        {
            if (btn == null)
            {
                btn = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(15 * Unit) };
                btnOn = new GUIStyle(btn); btnOn.normal.textColor = new Color(1f, .85f, .4f); btnOn.fontStyle = FontStyle.Bold;
            }
            string[] names = { "Камера", "Поднять", "Опустить" };
            for (int k = 0; k < 3; k++)
                if (GUI.Button(ButtonRect(k), names[k], (int)Current == k ? btnOn : btn)) Current = (Mode)k;
        }
    }
}
