// On-screen controls for stage 2, laid out like the prototype's bottom bar (version 74, Glory's touch design):
// «Осмотр» / «Земля» (a second press on «Земля» returns to the camera and drops an unconfirmed change),
// in earth mode the tools «Протянуть», «Поднять», «Опустить», «↶ Назад», «Кисть», the confirm bar with the cost and
// «Отмена» / «Готово», a hint line and toasts; the arrow buttons turn the camera.
// One finger changes the land in earth mode; a second finger cancels that stroke and moves the camera instead.
// The rules live in TerraMir.Core.Earthworks. The look is plain IMGUI for now; the storybook style comes in stage 5.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed class EarthTool : MonoBehaviour
    {
        public const string Cycle = "U7";

        public LandView View;
        public CameraRig Rig;
        Earthworks Works => View.Works;
        Camera cam;

        bool earthMode;
        bool fingerDown, locked;          // locked: a second finger came, wait until every finger is up
        Vector2 downAt; float moved;      // moved: in dp (the prototype's CSS pixels)
        string toastMsg; bool toastBad; float toastUntil;
        readonly List<Rect> uiRects = new List<Rect>(), drawn = new List<Rect>();
        Rect rotL, rotR;
        GUIStyle btn, btnOn, box, label, labelBold, toastStyle, hintStyle;
        float styleUnit;

        void Start()
        {
            cam = Rig.GetComponent<Camera>();
            Works.Toast += (msg, bad) => Toast(msg, bad);
            Rig.OverUI = OverUI;   // a press on a button does not move the camera
        }

        public void Toast(string msg, bool bad, float seconds = 2.3f)
        {
            toastMsg = msg; toastBad = bad; toastUntil = Time.unscaledTime + seconds;
        }

        static float U => Mathf.Max(1, Screen.dpi > 0 ? Screen.dpi / 160f : Screen.height / 400f);

        void SetEarth(bool on)
        {
            if (on == earthMode) return;
            bool drop = Works.Op != null && Works.Op.Cells.Count > 0;
            Works.Rollback(); Works.Cancel();
            fingerDown = false;
            earthMode = on;
            if (drop) Toast("Изменение земли отменено: его не подтвердили кнопкой «Готово»", false, 2.6f);
        }

        void Update()
        {
            Rig.PanEnabled = !earthMode;
            int tc = Input.touchCount;
            Vector2 held = default; bool holding = false;
            if (tc >= 2)
            {
                if (fingerDown) { Works.Rollback(); fingerDown = false; }
                locked = true;
            }
            else if (tc == 1)
            {
                var t = Input.GetTouch(0);
                held = t.position; holding = t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled;
                if (t.phase == TouchPhase.Began) Down(t.position);
                else if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary) Move(t.position);
                else if (t.phase == TouchPhase.Ended) Up(true);
                else if (t.phase == TouchPhase.Canceled) Up(false);
            }
            else if (Input.touchSupported)
            {
                locked = false;   // every finger is up
                if (fingerDown) Up(false);
            }
            else
            {
                if (locked && !Input.GetMouseButton(0)) locked = false;
                Vector2 mp = Input.mousePosition;
                if (Input.GetMouseButtonDown(0)) Down(mp);
                else if (Input.GetMouseButton(0)) Move(mp);
                if (Input.GetMouseButtonUp(0)) Up(true);
                held = mp; holding = Input.GetMouseButton(0);
            }
            // the arrow buttons turn the camera while they are held
            Vector2 g = new Vector2(held.x, Screen.height - held.y);
            Rig.Spin = holding && rotL.Contains(g) ? 1 : holding && rotR.Contains(g) ? -1 : 0;
        }

        void Down(Vector2 pos)
        {
            if (OverUI(pos)) return;
            fingerDown = true; downAt = pos; moved = 0;
            if (!earthMode || locked) return;
            Works.SaveCheckpoint();
            if (PickCell(pos, out int i, out int j)) Works.BeginStroke(View.Land.Idx(i, j));
        }

        void Move(Vector2 pos)
        {
            if (!fingerDown || locked || !earthMode) return;
            moved = Mathf.Max(moved, (pos - downAt).magnitude / U);
            if (PickCell(pos, out int i, out int j)) Works.MoveStroke(i, j, moved);
        }

        void Up(bool normal)
        {
            if (!fingerDown) return;
            fingerDown = false;
            if (!earthMode || locked) return;
            if (normal) Works.EndStroke(); else Works.Rollback();
        }

        bool PickCell(Vector2 screen, out int i, out int j)
        {
            i = j = 0;
            if (!View.Pick(cam.ScreenPointToRay(screen), out double gx, out double gz)) return false;
            i = (int)System.Math.Floor(gx); j = (int)System.Math.Floor(gz);
            return View.Land.Inb(i, j);
        }

        bool OverUI(Vector2 screen)
        {
            var p = new Vector2(screen.x, Screen.height - screen.y);
            foreach (var r in uiRects) if (r.Contains(p)) return true;
            return false;
        }

        // ---------- drawing ----------

        void Styles()
        {
            float u = U;
            if (btn != null && styleUnit == u) return;
            styleUnit = u;
            int fs = Mathf.RoundToInt(15 * u);
            btn = new GUIStyle(GUI.skin.button) { fontSize = fs, wordWrap = false };
            btn.padding = new RectOffset((int)(10 * u), (int)(10 * u), (int)(6 * u), (int)(6 * u));
            btnOn = new GUIStyle(btn) { fontStyle = FontStyle.Bold };
            btnOn.normal.textColor = btnOn.hover.textColor = new Color(1f, .85f, .4f);
            box = new GUIStyle(GUI.skin.box);
            label = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(13 * u), wordWrap = true };
            label.normal.textColor = Color.white;
            labelBold = new GUIStyle(label) { fontSize = fs, fontStyle = FontStyle.Bold, wordWrap = false };
            hintStyle = new GUIStyle(label) { fontSize = Mathf.RoundToInt(14 * u) };
            hintStyle.normal.textColor = new Color(.12f, .16f, .14f);
            toastStyle = new GUIStyle(GUI.skin.box) { fontSize = Mathf.RoundToInt(15 * u), wordWrap = true, alignment = TextAnchor.MiddleCenter };
            toastStyle.padding = new RectOffset((int)(12 * u), (int)(12 * u), (int)(8 * u), (int)(8 * u));
            toastStyle.normal.textColor = Color.white;
        }

        float W(string text) => Mathf.Max(64 * U, btn.CalcSize(new GUIContent(text)).x + 4 * U);

        bool Button(Rect r, string text, bool on = false, bool enabled = true)
        {
            drawn.Add(r);
            bool was = GUI.enabled; GUI.enabled = was && enabled;
            bool hit = GUI.Button(r, text, on ? btnOn : btn);
            GUI.enabled = was;
            return hit;
        }

        void OnGUI()
        {
            Styles();
            drawn.Clear();
            float u = U, pad = 8 * u, gap = 6 * u, h = 40 * u;
            var sa = Screen.safeArea;
            float left = sa.xMin + pad, right = sa.xMax - pad, bottom = Screen.height - sa.yMin - pad, top = Screen.height - sa.yMax + pad;

            // top left: build name and stone
            string head = "Терра Мир · Unity " + Cycle + " · " + Application.version + "    Камень: " + Works.Stone;
            GUI.Label(new Rect(left, top, 640 * u, 24 * u), head, hintStyle);

            // bottom row: modes, then the earth tools
            float x = left, y = bottom - h;
            string[] modes = { "Осмотр", "Земля" };
            for (int k = 0; k < 2; k++)
            {
                float w = W(modes[k]);
                if (Button(new Rect(x, y, w, h), modes[k], earthMode == (k == 1)))
                    SetEarth(k == 1 ? !earthMode : false);
                x += w + gap;
            }
            if (earthMode)
            {
                x += gap * 2;
                string[] tools = { "Протянуть", "Поднять", "Опустить" };
                for (int k = 0; k < 3; k++)
                {
                    float w = W(tools[k]);
                    if (Button(new Rect(x, y, w, h), tools[k], (int)Works.Mode == k)) Works.Mode = (EarthMode)k;
                    x += w + gap;
                }
                string back = "↶ Назад" + (Works.UndoCount > 0 ? " " + Works.UndoCount : "");
                float wb = W(back);
                if (Button(new Rect(x, y, wb, h), back, false, Works.UndoCount > 0 && !fingerDown)) Works.Undo();
                x += wb + gap;
                string brush = "Кисть " + Works.Brush + "×" + Works.Brush;
                float wr = W(brush);
                if (Button(new Rect(x, y, wr, h), brush, Works.Brush == 3)) Toast(Works.ToggleBrush(), false, 2.2f);
                x += wr + gap;
            }

            // the confirm bar above the row
            float above = y - gap;
            if (earthMode && Works.Op != null)
            {
                float bw = Mathf.Min(right - left, 520 * u), bh = 52 * u, bx = left, by = above - bh;
                var bar = new Rect(bx, by, bw, bh);
                drawn.Add(bar);
                GUI.Box(bar, GUIContent.none, box);
                float yes = W("Готово"), no = W("Отмена");
                labelBold.normal.textColor = Works.Short ? new Color(1f, .55f, .45f) : Color.white;
                GUI.Label(new Rect(bx + gap, by + 4 * u, bw - yes - no - 4 * gap, 22 * u), Works.CostText, labelBold);
                GUI.Label(new Rect(bx + gap, by + 24 * u, bw - yes - no - 4 * gap, 26 * u), Works.NoteText, label);
                if (Button(new Rect(bx + bw - yes - no - 2 * gap, by + 6 * u, no, bh - 12 * u), "Отмена")) Works.Cancel();
                if (Button(new Rect(bx + bw - yes - gap, by + 6 * u, yes, bh - 12 * u), "Готово", true, !Works.Short)) Works.Confirm();
                above = by - gap;
            }
            else if (earthMode && Works.Hint.Length > 0)
            {
                GUI.Label(new Rect(left, above - 24 * u, 640 * u, 24 * u), Works.Hint, hintStyle);
            }

            // camera arrows on the right
            float s = 48 * u, ry = (Screen.height - s * 2 - gap) * .5f;
            rotL = new Rect(right - s, ry, s, s); rotR = new Rect(right - s, ry + s + gap, s, s);
            Button(rotL, "↺"); Button(rotR, "↻");

            // toast
            if (toastMsg != null && Time.unscaledTime < toastUntil)
            {
                float tw = Mathf.Min(right - left - 2 * s, 560 * u);
                float th = toastStyle.CalcHeight(new GUIContent(toastMsg), tw);
                var old = GUI.backgroundColor;
                GUI.backgroundColor = toastBad ? new Color(1f, .45f, .38f) : new Color(.35f, .6f, .45f);
                GUI.Box(new Rect((Screen.width - tw) * .5f, top + 30 * u, tw, th), toastMsg, toastStyle);
                GUI.backgroundColor = old;
            }

            if (Event.current.type == EventType.Repaint) { uiRects.Clear(); uiRects.AddRange(drawn); }
        }
    }
}
