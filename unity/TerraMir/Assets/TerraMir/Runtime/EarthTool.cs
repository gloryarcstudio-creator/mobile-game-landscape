// On-screen controls for stage 2, laid out like the prototype's bottom bar (version 74, Glory's touch design):
// «Осмотр» / «Земля» (a second press on «Земля» returns to the camera and drops an unconfirmed change),
// in earth mode the tools «Протянуть», «Поднять», «Опустить», «↶ Назад», «Кисть», the confirm bar with the cost and
// «Отмена» / «Готово», a hint line and toasts; the arrow buttons turn the camera.
// One finger changes the land in earth mode; a second finger cancels that stroke and moves the camera instead.
// «Убрать» (step U10, the prototype's Стройка → Расчистить): a tap marks the nearest tree, bush or boulder for
// the residents to clear, or takes the mark away; one finger still moves the camera. The top line shows the store.
// «Стройка» (step U11, the prototype's quick menu v122): «Дом с крыльцом», «Дом лесорубов», «Хижина собирателя».
// A choice shows the outline on a suggested place and flies the camera there; one finger moves the outline;
// the bar shows the cost and the reason a place does not fit, «Готово» pays and starts the building site.
// «Осмотр» (step U12): a tap on a building opens its panel (name, state, workers «−» / «+», as selectAt and pInfo).
// The rules live in TerraMir.Core (Earthworks, Folk, Clearing, Construction). The look is plain IMGUI for now;
// the storybook style comes in stage 5.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed class EarthTool : MonoBehaviour
    {
        public const string Cycle = "U21";

        public LandView View;
        public CameraRig Rig;
        Earthworks Works => View.Works;
        Camera cam;

        bool earthMode, clearMode, buildMode;
        BuildingView houses;
        SiteView sites;
        string placeKind; int placeI, placeJ; string placeWhy = "";   // op = {type:'place', kind, i, j, ok, why}
        Building selB;                    // the building whose panel is open
        bool fingerDown, locked;          // locked: a second finger came, wait until every finger is up
        Vector2 downAt; float moved;      // moved: in dp (the prototype's CSS pixels)
        string toastMsg; bool toastBad; float toastUntil;
        float resetArm = -1;              // «Начать мир заново» asks again until this time
        const string RESET = "Начать мир заново";
        readonly List<Rect> uiRects = new List<Rect>(), drawn = new List<Rect>();
        Rect rotL, rotR;
        GUIStyle btn, btnOn, box, label, labelBold, toastStyle, hintStyle, taskStyle;
        float styleUnit;

        void Start()
        {
            cam = Rig.GetComponent<Camera>();
            Works.Toast += (msg, bad) => Toast(msg, bad);
            View.Folk.Toast += (msg, bad) => Toast(msg, bad, msg == "Отметка снята" ? 1f : msg.StartsWith("Новоселье") ? 3.8f : bad ? 2.6f : 2.3f);
            houses = View.GetComponent<BuildingView>();
            sites = View.GetComponent<SiteView>();
            View.Sites.Toast += (msg, bad) => Toast(msg, bad, bad ? 2.6f : msg.StartsWith("Причал готов") ? 3.5f : 3.2f);
            View.Folk.Bay.Toast += (msg, bad) => Toast(msg, bad, bad ? 2.6f : 3.2f);
            Rig.OverUI = OverUI;   // a press on a button does not move the camera
            if (LandView.PendingToast != null) { Toast(LandView.PendingToast, false); LandView.PendingToast = null; }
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
            if (on) { clearMode = false; SetBuild(false); }
            if (drop) Toast("Изменение земли отменено: его не подтвердили кнопкой «Готово»", false, 2.6f);
        }

        void SetBuild(bool on)
        {
            buildMode = on;
            if (!on) CancelPlace();
        }

        void CancelPlace()
        {
            placeKind = null;
            if (sites != null) sites.GhostKind = null;
        }

        // baySuggest(kind): choose a building, put its outline on a free place near the hall and look there
        void ChooseKind(string kind)
        {
            string why = View.Sites.LockReason(kind);
            if (why.Length > 0) { Toast(why, true); return; }
            placeKind = kind;
            if (View.Sites.SuggestSpot(kind, out int si, out int sj))
            {
                SetHouse(si + 1, sj + 1);
                Rig.FlyTo(si + 1, sj + 1, Mathf.Min(Rig.dist, 26));
            }
            else
            {
                if (sites != null) sites.GhostKind = null;
                Toast("Выберите ровное место 2×2. Если тесно, расчистите деревья или расширьте берег.", false, 5.5f);
            }
        }

        // nextStep122(): the card does the chapter's next step. A site being built: show it and its panel. The
        // shore: the earth tool with a first stroke already made (earthDemo). A building: choose it as in the menu.
        void NextStep()
        {
            var info = Guide.Phase(Works, View.Sites);
            string k = info[3];
            var waiting = Guide.Waiting(View.Sites, k);
            if (waiting != null)
            {
                SetEarth(false); clearMode = false; SetBuild(false);
                selB = waiting;
                Rig.FlyTo(waiting.I + 1, waiting.J + 1, 23);
                return;
            }
            if (k == "earth")
            {
                clearMode = false; SetBuild(false); selB = null;
                SetEarth(true);
                if (Guide.EarthDemo(View.Land, View.Lands, Works, out double ax, out double az, out double bx, out double bz))
                {
                    Works.Demo(Guide.CellAt(View.Land, bx, bz));
                    Rig.FlyTo((float)ax, (float)az, Mathf.Min(Rig.dist, 24));
                }
                else
                {
                    Works.Rollback(); Works.Cancel(); Works.Mode = EarthMode.Extend;   // showGoal(0)
                    Rig.FlyTo(Guide.HallI + 1, Guide.HallJ + 1, Mathf.Min(Rig.dist, 24));
                }
                return;
            }
            if (k == "house" || k == "lumber" || k == "gather" || k == "pier")
            {
                SetEarth(false); clearMode = false; selB = null;
                SetBuild(true);
                ChooseKind(k);
                return;
            }
            if (k == "sail") { Sail(); return; }
            if (k == "port" || k == "boat")
            {
                // bayAction: «Показать лодку» flies to the boat, «Показать причал» / «Показать гавань» to the pier
                SetEarth(false); clearMode = false; SetBuild(false); selB = null;
                if (k == "boat")
                {
                    View.Folk.Bay.Pose(out double x, out double z, out _);
                    Rig.FlyTo((float)(x + TerraMath.Wdx(x, z)), (float)(z + TerraMath.Wdz(x, z)), 22);
                }
                else
                {
                    var p = View.Folk.Bay.Port();
                    if (p != null) Rig.FlyTo(p.I + 1, p.J + 1, 22);
                }
                return;
            }
            if (k == "office") { View.Folk.Bay.StartOffice(); return; }
            Toast(info[0] + ": журнал поселения появится в следующих циклах переноса", false, 3.5f);
        }

        // baySail(): set off for the fishers' cape, or mend their boardwalk there; without a pier, choose one
        void Sail()
        {
            string r = View.Folk.Bay.Sail();
            if (r == "pier") { SetEarth(false); clearMode = false; selB = null; SetBuild(true); ChooseKind("pier"); }
            else if (r == "sail") { selB = null; Rig.FlyTo(23, 16, 35); }
        }

        // setHouse(p): the outline's corner under the finger, and whether the place fits
        void SetHouse(double x, double z)
        {
            var land = View.Land;
            placeI = Mathf.Clamp((int)System.Math.Round(x - 1, System.MidpointRounding.AwayFromZero), 1, land.W - 3);
            placeJ = Mathf.Clamp((int)System.Math.Round(z - 1, System.MidpointRounding.AwayFromZero), 1, land.H - 3);
            placeWhy = View.Sites.PlaceCheck(placeI, placeJ, placeKind);
            if (sites != null) { sites.GhostKind = placeKind; sites.GhostI = placeI; sites.GhostJ = placeJ; sites.GhostOk = placeWhy.Length == 0; }
        }

        bool Placing => buildMode && placeKind != null;

        void PlaceAt(Vector2 screen)
        {
            if (View.Pick(cam.ScreenPointToRay(screen), out double gx, out double gz)) SetHouse(gx, gz);
        }

        void ConfirmPlace()
        {
            if (placeWhy.Length > 0) { Toast(placeWhy, true); return; }
            if (View.Sites.Place(placeI, placeJ, placeKind) != null) CancelPlace();
        }

        void Update()
        {
            Rig.PanEnabled = !earthMode && !Placing;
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
                else if (t.phase == TouchPhase.Ended) Up(true, t.position);
                else if (t.phase == TouchPhase.Canceled) Up(false, t.position);
            }
            else if (Input.touchSupported)
            {
                locked = false;   // every finger is up
                if (fingerDown) Up(false, downAt);
            }
            else
            {
                if (locked && !Input.GetMouseButton(0)) locked = false;
                Vector2 mp = Input.mousePosition;
                if (Input.GetMouseButtonDown(0)) Down(mp);
                else if (Input.GetMouseButton(0)) Move(mp);
                if (Input.GetMouseButtonUp(0)) Up(true, mp);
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
            if (Placing && !locked) { PlaceAt(pos); return; }
            if (!earthMode || locked) return;
            Works.SaveCheckpoint();
            if (PickCell(pos, out int i, out int j)) Works.BeginStroke(View.Land.Idx(i, j));
        }

        void Move(Vector2 pos)
        {
            if (!fingerDown || locked) return;
            moved = Mathf.Max(moved, (pos - downAt).magnitude / U);
            if (Placing) { PlaceAt(pos); return; }
            if (!earthMode) return;
            if (PickCell(pos, out int i, out int j)) Works.MoveStroke(i, j, moved);
        }

        void Up(bool normal, Vector2 pos)
        {
            if (!fingerDown) return;
            fingerDown = false;
            if (locked) return;
            if (clearMode) { if (normal && moved < 9) ClearAt(pos); return; }   // a tap, not a drag of the camera
            if (!earthMode && !buildMode) { if (normal && moved < 9) SelectAt(pos); return; }
            if (!earthMode) return;
            if (normal) Works.EndStroke(); else Works.Rollback();
        }

        // clearAt(sx,sy): the nearest object on the screen within 40 dp; a building nearer than any object is
        // the tap's target instead (it cannot be taken down in a new game)
        void ClearAt(Vector2 screen)
        {
            float max = (float)Clearing.MaxDp * U;
            int best = -1; float bd = max * max;
            Clearing.ObjectPoints(View.Land, View.Lands, (c, x, y, z) =>
            {
                var p = cam.WorldToScreenPoint(LandView.ToWorld(x, y, z));
                if (p.z <= 0) return;
                float d = (p.x - screen.x) * (p.x - screen.x) + (p.y - screen.y) * (p.y - screen.y);
                if (d < bd) { bd = d; best = c; }
            });
            float dObj = best >= 0 ? bd : float.MaxValue;
            if (houses != null)
            {
                int kb = -1; float bb = max * max;
                Clearing.BuildingPoints(View.Land, View.Lands, houses.Buildings, (q, x, y, z) =>
                {
                    var p = cam.WorldToScreenPoint(LandView.ToWorld(x, y, z));
                    if (p.z <= 0) return;
                    float d = (p.x - screen.x) * (p.x - screen.x) + (p.y - screen.y) * (p.y - screen.y);
                    if (d < bb) { bb = d; kb = q; }
                });
                if (kb >= 0 && bb < dObj) { Toast(Clearing.BuildingRefusal(houses.Buildings[kb]), true); return; }
            }
            if (best < 0) { Toast("Здесь нечего убирать", false); return; }
            View.Folk.ToggleMark(best);
        }

        // selectAt(sx,sy): the building nearest to the finger within 46 dp, or nothing (closes the panel)
        void SelectAt(Vector2 screen)
        {
            float max = (float)Clearing.SelectDp * U;
            int kb = -1; float bb = max * max;
            Clearing.BuildingPoints(View.Land, View.Lands, View.Sites.List, (q, x, y, z) =>
            {
                var p = cam.WorldToScreenPoint(LandView.ToWorld(x, y, z));
                if (p.z <= 0) return;
                float d = (p.x - screen.x) * (p.x - screen.x) + (p.y - screen.y) * (p.y - screen.y);
                if (d < bb) { bb = d; kb = q; }
            });
            selB = kb >= 0 ? View.Sites.List[kb] : null;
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
            taskStyle = new GUIStyle(btn) { wordWrap = true, alignment = TextAnchor.MiddleLeft, richText = true };   // #taskBtn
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

            // top left: build name and the store
            var st = View.Stock;
            string head = "Терра Мир · Unity " + Cycle + " · " + Application.version + "    Жители: " + View.Folk.People.Count + "   Дерево: " + st.Wood + "   Камень: " + st.Stone + "   Еда: " + st.Food;
            GUI.Label(new Rect(left, top, 640 * u, 24 * u), head, hintStyle);

            // top right: start the world again; the first press asks, the second within 3.5 s does it
            bool armed = Time.unscaledTime < resetArm;
            string rt = armed ? "Точно сбросить весь прогресс?" : RESET;
            float rw = W(rt), rh = 32 * u;
            var oldBg = GUI.backgroundColor;
            if (armed) GUI.backgroundColor = new Color(1f, .45f, .38f);
            bool resetHit = Button(new Rect(right - rw, top, rw, rh), rt);
            GUI.backgroundColor = oldBg;
            if (resetHit)
            {
                if (!armed) resetArm = Time.unscaledTime + 3.5f;
                else { resetArm = -1; SetEarth(false); SetBuild(false); View.NewWorld(); return; }
            }

            // the next-step card under the store (#taskBtn); hidden while a place or a change of land waits for «Готово»
            if (!Placing && Works.Op == null)
            {
                Guide.Card(Works, View.Sites, out string tl, out string tt);
                string tx = "<size=" + Mathf.RoundToInt(11 * u) + "><b>" + tl + "  ›</b></size>\n<b>" + tt + "</b>";
                var tc = new GUIContent(tx);
                float tw = Mathf.Min(right - left - 2 * (48 * u + gap), Mathf.Max(220 * u, taskStyle.CalcSize(new GUIContent("<b>" + tt + "</b>")).x + 24 * u));
                var tr = new Rect(left, top + 28 * u, tw, Mathf.Max(48 * u, taskStyle.CalcHeight(tc, tw)));
                drawn.Add(tr);
                if (GUI.Button(tr, tc, taskStyle)) { NextStep(); return; }
            }

            // bottom row: modes, then the earth tools
            float x = left, y = bottom - h;
            string[] modes = { "Осмотр", "Земля", "Убрать", "Стройка" };
            int now = earthMode ? 1 : clearMode ? 2 : buildMode ? 3 : 0;
            for (int k = 0; k < modes.Length; k++)
            {
                float w = W(modes[k]);
                if (Button(new Rect(x, y, w, h), modes[k], now == k))
                {
                    if (k == 1) SetEarth(!earthMode);
                    else
                    {
                        SetEarth(false); fingerDown = false; selB = null;
                        bool clear = k == 2 && !clearMode, build = k == 3 && !buildMode;
                        clearMode = clear; SetBuild(build);
                    }
                }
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
            if (buildMode)
            {
                // the quick menu: one button per building with its cost, a locked one left out (the pier until the
                // first lodge is finished); the buttons wrap upwards on a narrow screen
                float bx = left, by = above - h;
                foreach (var kind in Construction.Menu)
                {
                    if (kind != "house" && View.Sites.LockReason(kind).Length > 0) continue;
                    var d = Construction.Kinds[kind];
                    string t = d.Name + " · " + Construction.CostText(kind);
                    float w = W(t);
                    if (bx > left && bx + w > right) { bx = left; by -= h + gap; }
                    if (Button(new Rect(bx, by, w, h), t, placeKind == kind)) { if (placeKind == kind) CancelPlace(); else ChooseKind(kind); }
                    bx += w + gap;
                }
                above = by - gap;
            }
            if (selB != null && !earthMode && !clearMode && !buildMode)
            {
                // the building panel: name, what it is doing, «Улучшить» (pAct) and workers − / + for a workplace
                var d = Construction.Kinds.TryGetValue(selB.T, out var kd) ? kd : null;
                bool w = selB.Done && !selB.Ruin && d != null && d.Max > 0;
                int n = w ? View.Folk.WorkersOf(selB) : 0;
                bool up = Construction.UpCost(selB) != null && selB.T != "market";
                // pAct: «Улучшить», or on a finished pier «Плыть к рыбакам» (bay.phase home) / «Починить настил» (visit)
                string bayPhase = View.Folk.Bay.Phase;
                string act = up ? "Улучшить" : selB.T == "pier" && selB.Done && bayPhase == "home" ? "Плыть к рыбакам" : selB.T == "pier" && selB.Done && bayPhase == "visit" ? "Починить настил" : null;
                string info = View.Sites.Info(selB);
                float bw = Mathf.Min(right - left, 620 * u), bx = left;
                float pb = w ? 48 * u : 0, ub = act != null ? W(act) : 0, tw = bw - 2 * pb - ub - 5 * gap;
                float bh = Mathf.Max(52 * u, 30 * u + label.CalcHeight(new GUIContent(info), tw)), by = above - bh;
                var bar = new Rect(bx, by, bw, bh);
                drawn.Add(bar);
                GUI.Box(bar, GUIContent.none, box);
                labelBold.normal.textColor = Color.white;
                GUI.Label(new Rect(bx + gap, by + 4 * u, tw, 22 * u), Construction.DisplayName(selB), labelBold);
                GUI.Label(new Rect(bx + gap, by + 24 * u, tw, bh - 26 * u), info, label);
                float cy = by + (bh - 40 * u) * .5f;
                if (act != null && Button(new Rect(bx + bw - 2 * pb - ub - 3 * gap, cy, ub, 40 * u), act, true))
                {
                    if (up) View.Sites.Upgrade(selB);
                    else Sail();
                }
                if (w)
                {
                    if (Button(new Rect(bx + bw - 2 * pb - 2 * gap, by + 6 * u, pb, bh - 12 * u), "−", false, n > 0)) View.Folk.RemoveWorker(selB);
                    if (Button(new Rect(bx + bw - pb - gap, by + 6 * u, pb, bh - 12 * u), "+", false, n < Construction.MaxW(selB) && View.Folk.FreeFolk() > 0)) View.Folk.AddWorker(selB, Construction.MaxW(selB));
                }
                above = by - gap;
            }
            if (Placing && sites != null && sites.GhostKind != null)
            {
                var d = Construction.Kinds[placeKind];
                string lack = View.Sites.Lack(placeKind);
                float bw = Mathf.Min(right - left, 520 * u), bh = 52 * u, bx = left, by = above - bh;
                var bar = new Rect(bx, by, bw, bh);
                drawn.Add(bar);
                GUI.Box(bar, GUIContent.none, box);
                float yes = W("Готово"), no = W("Отмена");
                labelBold.normal.textColor = lack.Length > 0 ? new Color(1f, .55f, .45f) : Color.white;
                GUI.Label(new Rect(bx + gap, by + 4 * u, bw - yes - no - 4 * gap, 22 * u), Construction.CostText(placeKind), labelBold);
                GUI.Label(new Rect(bx + gap, by + 24 * u, bw - yes - no - 4 * gap, 26 * u), placeWhy.Length == 0 ? d.Name + ": место подходит" : placeWhy, label);
                if (Button(new Rect(bx + bw - yes - no - 2 * gap, by + 6 * u, no, bh - 12 * u), "Отмена")) CancelPlace();
                if (Button(new Rect(bx + bw - yes - gap, by + 6 * u, yes, bh - 12 * u), "Готово", true, placeWhy.Length == 0 && lack.Length == 0)) ConfirmPlace();
                above = by - gap;
                // the hint line: costText(B[placeKind]) + '. ' + desc
                string hint = Construction.CostText(d.Wood, d.Planks, d.Stone) + ". " + d.Desc;
                float hw = Mathf.Min(right - left, 640 * u), hh = hintStyle.CalcHeight(new GUIContent(hint), hw);
                GUI.Label(new Rect(left, above - hh, hw, hh), hint, hintStyle);
                above -= hh + gap;
            }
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
            else if (clearMode)
            {
                float hw = Mathf.Min(right - left, 640 * u), hh = hintStyle.CalcHeight(new GUIContent(Clearing.Hint), hw);
                GUI.Label(new Rect(left, above - hh, hw, hh), Clearing.Hint, hintStyle);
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
