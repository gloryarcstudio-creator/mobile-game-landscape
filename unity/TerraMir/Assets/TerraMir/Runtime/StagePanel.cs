// Step U713: the sheet of a new stage of the campaign, and of the feast at its end: the reward, what has been opened, each with its picture and a button that leads
// to it, and paper confetti over the map. Before, one message of a few seconds told it all. It waits until nothing is being placed or dug.
using System.Threading.Tasks;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    // step U1291: what Core/Stagepaint paints, kept as textures; the large picture is painted on another thread while the sheet comes up
    sealed class StageArt
    {
        Texture2D scene, ribbon, flutters; readonly Texture2D[] medals = new Texture2D[6]; Task<byte[]> paints; string asked = "", shown = ""; float since; int ribbonKey, medalKey, flutterKey;
        static Texture2D Of(Texture2D was, int w, int h, byte[] px, string name) { if (was != null) Object.Destroy(was); var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = name, hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp }; t.LoadRawTextureData(px); t.Apply(false, true); return t; }
        // stage: 1–5, or LAND + a land of Core/Voyage (step U1292), or HOME + HOURS × how far the settlement is + the hour (step U1293); shows: 0 to 1, it comes softly
        public const int LAND = 10, HOME = 100;
        public Texture2D Scene(int stage, int w, int h, float round, out float shows)
        {
            string key = stage + "/" + w + "/" + h; shows = 0; if (key != asked) { asked = key; since = Time.unscaledTime; paints = Task.Run(() => stage >= HOME ? Vista.Home((stage - HOME) / Vista.HOURS, (stage - HOME) % Vista.HOURS, stage >= HOME + Vista.HOURS, w, h, round) : stage > LAND ? Vista.Shore(stage - LAND, w, h, round) : Vista.Scene(stage, w, h, round)); } if (paints != null && (paints.IsCompleted || Time.unscaledTime - since > .5f)) { var px = paints.Result; paints = null; scene = Of(scene, w, h, px, "Stage scene"); shown = key; since = Time.unscaledTime - .1f; }
            if (shown != key) return null; shows = Mathf.Clamp01((Time.unscaledTime - since) / .3f); return scene;
        }
        public Texture2D Ribbon(int w, int h) { int key = w * 4096 + h; if (ribbon == null || key != ribbonKey) { ribbonKey = key; ribbon = Of(ribbon, w, h, Vista.Ribbon(w, h), "Stage ribbon"); } return ribbon; }
        public Texture2D Medal(int kind, int n) { if (medals[0] == null || medalKey != n) { medalKey = n; for (int k = 0; k < medals.Length; k++) medals[k] = Of(medals[k], n, n, Vista.Medal(k, n), "Stage medal"); } return medals[kind]; }
        // one sheet: a row for each kind, from below, a column for each turn
        public Texture2D Flutters(int n)
        {
            if (flutters != null && flutterKey == n) return flutters; flutterKey = n; int w = n * Vista.TURNS, h = n * Vista.FLUTTERS; var px = new byte[w * h * 4]; for (int k = 0; k < Vista.FLUTTERS; k++) for (int q = 0; q < Vista.TURNS; q++) { var one = Vista.Flutter(k, q, n); for (int y = 0; y < n; y++) System.Array.Copy(one, y * n * 4, px, ((k * n + y) * w + q * n) * 4, n * 4); } return flutters = Of(flutters, w, h, px, "Flutters");
        }
        public void Close() { foreach (var t in new[] { scene, ribbon, flutters }) if (t != null) Object.Destroy(t); for (int k = 0; k < medals.Length; k++) { if (medals[k] != null) Object.Destroy(medals[k]); medals[k] = null; } scene = ribbon = flutters = null; asked = shown = ""; paints = null; }
    }

    public sealed partial class EarthTool
    {
        bool stageOpen, stageAgain; int stageNew, stageShown; float stageAt, stageFrom; Vector2 stageScroll; System.Collections.Generic.List<Milestone> stageRows;

        void StageTurn()
        {
            if (!stageOpen) foundK = 0; if (stageNew == 0 || foundK > 0 || !Greets || Rig.Walk != null || Time.unscaledTime < stageAt || Placing || fingerDown || Works.Op != null || brOp != null || stOp != null || View.Photo || helloOpen || welcomeOpen || journalOpen || tradeOpen || shipOpen || decorOpen || shopOpen || finaleOpen || howOpen || moveOpen) return;
            stageShown = stageNew; stageNew = 0; stageAgain = false; stageRows = Milestones.Of(View.Sites, stageShown); stageOpen = true; stageScroll = Vector2.zero; stageFrom = Time.unscaledTime; campaignOpen = stocksOpen = settingsOpen = false; SoundView.Now?.Sounds.Fanfare(); View.SaveNow();
        }

        // step U1291: a picture of the settlement as it is now, the name of the stage on a ribbon, the medals of the way, the reward, and under them what has been opened, a tile for each. It was a list like any other
        readonly StageArt stageArt = new StageArt(); GUIStyle stageTitle, stageOver, stageMark, stageName, stageSays, stageGain; float stageU;
        void Stagestyles(float u)
        {
            Aim(u); JournalStyles(u); if (stageTitle != null && stageU == u) return; stageU = u; stageTitle = new GUIStyle(titleStyle) { alignment = TextAnchor.MiddleCenter, wordWrap = false, fontSize = Mathf.RoundToInt(20 * u) }; stageTitle.normal.textColor = new Color(1, .98f, .92f); stageOver = new GUIStyle(rowSub) { alignment = TextAnchor.MiddleCenter, wordWrap = false, fontStyle = FontStyle.Bold, fontSize = Mathf.RoundToInt(10.5f * u) }; stageOver.normal.textColor = new Color(1, .87f, .56f);
            stageMark = new GUIStyle(stageTitle) { fontSize = Mathf.RoundToInt(15 * u) }; stageName = new GUIStyle(rowText) { wordWrap = true, alignment = TextAnchor.UpperLeft, fontSize = Mathf.RoundToInt(14.5f * u) }; stageSays = new GUIStyle(rowSub) { wordWrap = true, alignment = TextAnchor.UpperLeft, fontSize = Mathf.RoundToInt(12.5f * u) }; stageGain = new GUIStyle(rowText) { wordWrap = false, alignment = TextAnchor.MiddleLeft, fontSize = Mathf.RoundToInt(16 * u) };
        }
        void Stageshut() { stageOpen = false; if (stageAgain) OpenCampaign(0); stageAgain = false; }
        // the painted picture at the head of the sheet; where it lies
        Rect Stagehead(Rect panel, float pic, int scene, bool dusk, float t, float u)
        {
            float rim = Mathf.Round(1.5f * u); var face = new Rect(Mathf.Round(panel.x) + rim, Mathf.Round(panel.y) + rim, Mathf.Round(panel.width - 2 * rim), Mathf.Round(pic)); if (Event.current.type != EventType.Repaint) return face; var was = GUI.color; GUI.color = dusk ? new Color(.17f, .19f, .39f) : new Color(.66f, .87f, .91f); GUI.DrawTexture(new Rect(face.x + 6 * u, face.y, face.width - 12 * u, face.height), Texture2D.whiteTexture); GUI.color = was;
            if (stageArt.Scene(scene, (int)face.width, (int)face.height, 6 * u, out float shows) is Texture2D art) { GUI.color = new Color(1, 1, 1, shows); GUI.DrawTexture(face, art); GUI.color = was; } return face;
        }
        // the name on a ribbon that unrolls over the lower edge of the picture
        void Stageribbon(Rect panel, Rect face, string over, string name, float t, float u)
        {
            if (Event.current.type != EventType.Repaint) return; float rh = 56 * u, rw = Mathf.Round(Mathf.Min(panel.width - 40 * u, Mathf.Max(stageTitle.CalcSize(new GUIContent(name)).x, stageOver.CalcSize(new GUIContent(over)).x) + 104 * u)), on = Mathf.Clamp01((t - .15f) / .5f); on = 1 - (1 - on) * (1 - on); var cloth = new Rect(Mathf.Round(panel.center.x - rw / 2), Mathf.Round(face.yMax - 30 * u), rw, rh); float seen = Mathf.Max(1, cloth.width * on);
            if (on > .02f) { GUI.BeginGroup(new Rect(cloth.center.x - seen / 2, cloth.y, seen, rh)); var at = new Rect((seen - rw) / 2, 0, rw, rh); GUI.DrawTexture(at, stageArt.Ribbon((int)rw, (int)rh)); GUI.Label(new Rect(at.x, at.y + 7 * u, rw, 16 * u), over, stageOver); GUI.Label(new Rect(at.x, at.y + 18 * u, rw, 25 * u), name, stageTitle); GUI.EndGroup(); }
        }
        // one thing on a tile: its picture (or a sign), the name, a few words and, where there is something to do, a button; the whole tile may be touched then
        bool Stagetile(Rect at, Texture pic, string sign, string name, string note, string act, bool narrow, float u)
        {
            GUI.Box(at, GUIContent.none, hintStyle); float ps = (narrow ? 50 : 62) * u, x = at.x + ps + (narrow ? 9 : 12) * u, lw = at.xMax - 8 * u - x; if (pic != null) GUI.DrawTexture(new Rect(at.x + 5 * u, at.y + 7 * u, ps, ps), pic, ScaleMode.ScaleToFit, true); else if (sign != null && Event.current.type == EventType.Repaint) Glyph(new Rect(at.x + 5 * u + ps * .18f, at.y + 7 * u + ps * .14f, ps * .64f, ps * .64f), sign);
            float nh = stageName.CalcHeight(new GUIContent(name), lw); GUI.Label(new Rect(x, at.y + 7 * u, lw, nh), name, stageName); GUI.Label(new Rect(x, at.y + 7 * u + nh, lw, at.yMax - at.y - 9 * u - nh - (act == "" ? 0 : 33 * u)), note, stageSays); if (act == "") return false;
            float bw = Mathf.Min(110 * u, lw); return Act(new Rect(at.xMax - 7 * u - bw, at.yMax - 36 * u, bw, 30 * u), act) || GUI.Button(at, GUIContent.none, GUIStyle.none);
        }
        // a stage reached before, opened again from the page of goals
        void Stagelook(int stage) { foundK = 0; stageShown = stage; stageAgain = true; stageRows = Milestones.Of(View.Sites, stage); stageOpen = true; stageScroll = Vector2.zero; stageFrom = Time.unscaledTime; campaignOpen = false; SoundView.Now?.Sounds.Cell(); }

        // the four stages and the feast as medals on a thread; `at`: the one that is reached now, `t`: seconds since it began to appear, `done`: how far the settlement is when an earlier stage is looked at
        void Stageway(float from, float row, float step, float u, int at, float t, int done = 0)
        {
            if (Event.current.type != EventType.Repaint) return; var was = GUI.color; int many = Milestones.FEAST; bool over = at >= many; for (int k = 0; k + 1 < many; k++) { GUI.color = k + 1 < Mathf.Max(at, done) ? new Color(.17f, .56f, .59f) : new Color(.84f, .76f, .60f); GUI.DrawTexture(new Rect(from + k * step + 10 * u, row - 1.5f * u, step - 20 * u, 3 * u), Texture2D.whiteTexture); } GUI.color = was;
            for (int k = 0; k < many; k++)
            {
                bool now = k + 1 == at || over, last = k + 1 == many; float size = (now ? 36 : 28) * u * (now ? Popped((t - (over ? .09f * k : 0)) / .35f) : 1); if (size < 2) continue; int kind = now ? 2 : k + 1 < Mathf.Max(at, done + 1) ? 1 : 0; GUI.DrawTexture(new Rect(from + k * step - size / 2, row - size / 2, size, size), stageArt.Medal(last ? kind + 3 : kind, Mathf.RoundToInt(40 * u))); if (last || size <= 24 * u) continue;
                stageMark.normal.textColor = kind == 2 ? new Color(.42f, .24f, .06f) : kind == 1 ? new Color(1, .98f, .92f) : new Color(.58f, .48f, .32f); GUI.Label(new Rect(from + k * step - 20 * u, row - 13 * u, 40 * u, 25 * u), (k + 1).ToString(), stageMark);
            }
        }
        static float Popped(float t) { if (t <= 0) return 0; if (t >= 1) return 1; float q = 1 - t; return 1 - q * q * q + 1.1f * q * q * t; }      // comes a little over its size and settles

        void DrawStage(float u, float left, float right, float top, float bottom)
        {
            Stagestyles(u); bool prize = stageShown < Milestones.FEAST, paints = Event.current.type == EventType.Repaint; float t = Time.unscaledTime - stageFrom, wide = Mathf.Min(right - left, 660 * u), room = bottom - top - 34 * u, gap = 8 * u, pad = 14 * u, tile = 109 * u, pic = 150 * u, under = 60 * u; int n = stageRows.Count, across = wide < 560 * u ? 2 : n == 4 ? 2 : 3, lines = (n + across - 1) / across;
            float list = lines * (tile + gap) - gap, high = pic + under + list + pad; if (high > room) { pic = Mathf.Max(100 * u, pic - (high - room)); high = Mathf.Min(room, pic + under + list + pad); } var all = new Rect(0, 0, Screen.width, Screen.height); drawn.Add(all); Shade(all, .14f, .22f, .23f, .65f); var panel = new Rect((left + right - wide) / 2, SheetTop(top, bottom, high, u), wide, high); IslandUI.Lay(panel, box);
            var face = Stagehead(panel, pic, prize ? stageShown : Vista.SCENES, !prize, t, u); if (!prize && paints) Rockets(face, t, u); if (GUI.Button(new Rect(panel.xMax - 102 * u, panel.y + 10 * u, 87 * u, 36 * u), stageAgain ? "Назад" : "Закрыть", btn)) { Stageshut(); return; }
            Stageribbon(panel, face, !prize ? "ВПЕРЕДИ СВОБОДНАЯ ИГРА" : stageAgain ? "ЭТАП " + stageShown + " ИЗ " + (Milestones.FEAST - 1) : "НОВЫЙ ЭТАП", prize ? IslandCampaign.Chapters[stageShown] : "Праздник архипелага", t, u); var was = GUI.color;
            float row = face.yMax + 40 * u, step = 46 * u; Stageway(prize && !stageAgain ? panel.x + 34 * u : panel.center.x - step * (Milestones.FEAST - 1) / 2, row, step, u, stageShown, t - .45f, stageAgain ? View.Sites.Campaign.FestivalHeld ? Milestones.FEAST : View.Sites.Campaign.Stage : 0); if (paints)
            {
                if (prize && !stageAgain) { string coins = "+" + stageShown * 4, amber = "+" + AmberShop.StageAmber; float aw = stageGain.CalcSize(new GUIContent(amber)).x, cw = stageGain.CalcSize(new GUIContent(coins)).x, x = panel.xMax - 20 * u - aw; GUI.Label(new Rect(x, row - 14 * u, aw + 2, 28 * u), amber, stageGain); Glyph(new Rect(x - 26 * u, row - 12 * u, 24 * u, 24 * u), "amber"); x -= 26 * u + 12 * u + cw; GUI.Label(new Rect(x, row - 14 * u, cw + 2, 28 * u), coins, stageGain); Glyph(new Rect(x - 26 * u, row - 12 * u, 24 * u, 24 * u), "coin"); }
            }
            var view = new Rect(panel.x + pad, face.yMax + under - 2 * u, wide - 2 * pad, panel.yMax - pad - face.yMax - under + 2 * u); bool slides = list > view.height + 1; float inner = slides ? Inner(view, list, u) : view.width, tw = (inner - gap * (across - 1)) / across; if (slides) { Draw(view, ref stageScroll, 0, list); stageScroll = GUI.BeginScrollView(view, stageScroll, new Rect(0, 0, inner, list)); } else GUI.BeginGroup(view);
            for (int k = 0; k < n; k++)
            {
                var m = stageRows[k]; float q = Mathf.Clamp01((t - .55f - .09f * k) / .3f), up = (1 - q) * (1 - q) * 18 * u; int line = k / across, last = n - line * across; float shift = last < across ? (inner - last * tw - (last - 1) * gap) / 2 : 0; var at = new Rect(shift + k % across * (tw + gap), line * (tile + gap) + up, tw, tile); GUI.color = new Color(1, 1, 1, q);
                string act = m.To == Milestone.Go.Build ? "Построить" : m.To == Milestone.Go.Leisure ? "Выбрать" : m.To == Milestone.Go.Map ? "На карту" : m.To == Milestone.Go.Ground ? "Попробовать" : m.To == Milestone.Go.Aims ? "Цели" : m.To == Milestone.Go.Notebook ? "Открыть" : "";
                bool hit = Stagetile(at, AnyPicture(m.Picture), null, m.Name, m.Note, act, across > 2, u); if (act == "") continue; if (!hit || q < .5f) continue; stageOpen = false; SetEarth(false); clearMode = false; selB = null;
                if (m.To == Milestone.Go.Build) GoalPlace(m.Kind); else if (m.To == Milestone.Go.Ground) SetEarth(true); else if (m.To == Milestone.Go.Notebook) OpenBook();
                else OpenCampaign(m.To == Milestone.Go.Leisure ? 1 : m.To == Milestone.Go.Map ? 2 : 0); break;
            }
            GUI.color = was; if (slides) GUI.EndScrollView(); else GUI.EndGroup(); if (!stageAgain) Confetti(t, u);
        }

        // over the painted evening of the feast: rockets that rise and open, one after the other
        static readonly Color[] SPARKS = { new Color(1, .62f, .46f), new Color(1, .86f, .48f), new Color(.60f, .88f, 1), new Color(.94f, .72f, 1) };
        void Rockets(Rect face, float t, float u)
        {
            var was = GUI.color; GUI.BeginGroup(face); for (int k = 0; k < 3; k++)
            {
                float turn = t * .34f + k * .333f; int nth = Mathf.FloorToInt(turn); float q = turn - nth, x = face.width * (.12f + .76f * Mathf.Repeat((nth * 3 + k) * .618034f, 1)), y = face.height * (.16f + .22f * Mathf.Repeat((nth * 3 + k) * .754878f, 1)); var c = SPARKS[(nth + k) % SPARKS.Length]; if (q < .28f) { float up = q / .28f, d = 3 * u; c.a = .9f; GUI.color = c; GUI.DrawTexture(new Rect(x - d / 2, Mathf.Lerp(face.height * .7f, y, 1 - (1 - up) * (1 - up)), d, d * 2.2f), Racedot, ScaleMode.StretchToFill, true); continue; }
                float on = (q - .28f) / .72f, r = (1 - (1 - on) * (1 - on) * (1 - on)) * 26 * u, fall = on * on * 12 * u; for (int ring = 0; ring < 2; ring++) for (int n = 0; n < 14; n++) { float a = (n + .5f * ring) * Mathf.PI * 2 / 14, l = r * (ring == 0 ? 1 : .58f), d = (3.4f - 1.6f * on) * u; var g = ring == 0 ? c : Color.Lerp(c, Color.white, .6f); g.a = Mathf.Clamp01((1 - on) * 1.6f); GUI.color = g; GUI.DrawTexture(new Rect(x + Mathf.Cos(a) * l - d / 2, y + Mathf.Sin(a) * l + fall - d / 2, d, d), Racedot, ScaleMode.StretchToFill, true); }
            }
            GUI.EndGroup(); GUI.color = was;
        }

        // petals, leaves and slips of paper that fall and turn over for five seconds (step U1291; they were plain squares)
        void Confetti(float t, float u)
        {
            if (t > 5.5f || Event.current.type != EventType.Repaint) return; var was = GUI.color; float w = Screen.width, h = Screen.height; var sheet = stageArt.Flutters(Mathf.RoundToInt(26 * u)); const float ACROSS = 1f / Vista.TURNS, DOWN = 1f / Vista.FLUTTERS;
            for (int k = 0; k < 64; k++)
            {
                float a = Mathf.Repeat(k * .6180340f, 1), b = Mathf.Repeat(k * .7548777f, 1), y = (t - b * 1.6f) * (.26f + .16f * a); if (y < 0 || y > 1.05f) continue; float turn = Mathf.Sin(t * (3 + 3 * a) + k), sway = Mathf.Sin(t * (1.1f + b) + k * 2) * 18 * u, size = (17 + 9 * b) * u, flat = size * (.35f + .65f * Mathf.Abs(turn)); int lies = Mathf.FloorToInt(Mathf.Repeat(t * (.5f + .7f * a) * (k % 2 == 0 ? 1 : -1) + b, 1) * Vista.TURNS) % Vista.TURNS;
                var c = Color.white; if (turn < 0) c *= .86f; c.a = Mathf.Clamp01((5.5f - t) * 1.2f); GUI.color = c; GUI.DrawTextureWithTexCoords(new Rect(a * w + sway - size * .5f, y * h - size * .5f - flat * .5f, size, flat), sheet, new Rect(lies * ACROSS, k % Vista.FLUTTERS * DOWN, ACROSS, DOWN));
            }
            GUI.color = was;
        }
    }
}
