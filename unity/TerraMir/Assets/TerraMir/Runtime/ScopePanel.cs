// Step U1218: a look through the telescope of the observatory (Core/Eyepiece), begun with «В телескоп» beside its card or with a second touch on it: the round glass in its brass ring, on the left what stands in the middle, on the right what has been found.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        public const string HEAVENS = "TerraMir.Heavens"; const string SCOPE_HOW = "Ведите пальцем по небу. Огонёк на ободе показывает, куда повернуть трубу", SCOPE_DAY = "Днём небо светлое, и звёзды видны хуже. Загляните ещё раз вечером", SCOPE_ALL = "Всё найдено. Коснитесь картинки справа, чтобы вернуться к светилу", SCOPE_DONE = "Вы нашли всё, что видно в телескоп!";
        Eyepiece scope; float scopeAt, scopeDim, scopeSwept; bool scopeHeld; Vector2 scopeBy; float scopeR = 1;

        void OpenScope() { Skyglass.Begin(); scope = new Eyepiece(PlayerPrefs.GetInt(HEAVENS, 0)); scopeAt = Time.unscaledTime; scopeDim = 0; scopeBy = Vector2.zero; toastUntil = 0; Rig.Scope = d => scopeBy += d; SoundView.Now?.Sounds.Tap(); }
        void CloseScope() { if (scope == null) return; scope = null; Rig.Scope = null; }

        void ScopeStep()
        {
            if (scope == null) return; float dt = Mathf.Min(Time.unscaledDeltaTime, .1f); scopeDim = Mathf.Min(1, scopeDim + dt * 3); scopeHeld = Rig.Pressed; if (scopeBy != Vector2.zero) { double was = scope.X + scope.Y; scope.Drag(scopeBy.x / scopeR, scopeBy.y / scopeR, dt); scopeSwept += (float)System.Math.Abs(scope.X + scope.Y - was); scopeBy = Vector2.zero; }
            if (scope.Update(dt, scopeHeld)) { PlayerPrefs.SetInt(HEAVENS, scope.Found); PlayerPrefs.Save(); if (scope.Count == Eyepiece.KINDS) { SoundView.Now?.Sounds.Fanfare(); Toast(SCOPE_DONE, false, 5); } else SoundView.Now?.Sounds.Found(); }
        }

        static Rect Round(float x, float y, float w, float h) => new Rect(x - w, y - h, 2 * w, 2 * h);
        void DrawScope(float u, float left, float right, float top, float bottom)
        {
            bool paints = Event.current.type == EventType.Repaint; float W = Screen.width, H = Screen.height, side = Mathf.Min(H * .965f, W * .62f), half = side / 2, R = scopeR = half * (float)Skypaint.SEEN, day = Skyglass.Day; var glass = new Rect(Mathf.Round(W / 2 - half), Mathf.Round(H / 2 - half), side, side); var was = GUI.color;
            if (paints)
            {
                GUI.color = new Color(.035f, .052f, .115f, 1); GUI.DrawTexture(new Rect(0, 0, W, H), Texture2D.whiteTexture); GUI.BeginGroup(glass); GUI.color = new Color((float)Skypaint.Sky(0, day), (float)Skypaint.Sky(1, day), (float)Skypaint.Sky(2, day)); GUI.DrawTexture(new Rect(0, 0, side, side), Texture2D.whiteTexture);
                Rect At(double x, double y, double w, double h) => Round(half + (float)(x - scope.X) * R, half - (float)(y - scope.Y) * R, (float)w * R, (float)h * R); bool Shows(Rect r) => r.xMax > 0 && r.yMax > 0 && r.x < side && r.y < side;
                var milky = Skyglass.Of(Skyglass.MILKY); if (milky != null) { GUI.color = new Color(1, 1, 1, 1 - .85f * day); GUI.DrawTexture(At(0, 0, Eyepiece.WIDE + 1.2, Eyepiece.HIGH + 1.2), milky); }
                var field = Skyglass.Of(Skyglass.FIELD); if (field != null) for (int layer = 0; layer < 2; layer++) { float tile = layer == 0 ? 1.25f : .86f, shift = layer * .57f; GUI.color = new Color(1, 1, 1, (layer == 0 ? 1 : .62f) * (1 - .74f * day)); int i0 = Mathf.FloorToInt(((float)scope.X - 1.12f + shift) / (2 * tile)), i1 = Mathf.FloorToInt(((float)scope.X + 1.12f + shift) / (2 * tile)), j0 = Mathf.FloorToInt(((float)scope.Y - 1.12f + shift) / (2 * tile)), j1 = Mathf.FloorToInt(((float)scope.Y + 1.12f + shift) / (2 * tile)); for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) GUI.DrawTexture(At((2 * i + 1) * tile - shift, (2 * j + 1) * tile - shift, tile, tile), field); }
                var spark = Skyglass.Of(Skyglass.SPARK); if (spark != null) for (int k = 0; k < Eyepiece.STARS; k++)
                    {
                        Eyepiece.Star(k, out double x, out double y, out double big, out int tone, out double beat); var r = At(x, y, big, big); if (!Shows(r)) continue; float light = .80f + .20f * Mathf.Sin(Time.unscaledTime * (2.1f + (float)beat * .4f) + (float)beat * 5); GUI.color = tone == 0 ? new Color(.74f, .85f, 1, light * (1 - .5f * day)) : tone == 1 ? new Color(1, .98f, .94f, light * (1 - .5f * day)) : new Color(1, .82f, .56f, light * (1 - .5f * day)); GUI.DrawTexture(r, spark);
                    }
                for (int k = 0; k < Eyepiece.KINDS; k++)
                {
                    var s = Eyepiece.SKY[k]; if (k == Eyepiece.JUPITER && spark != null) for (int m = 0; m < 4; m++) if (Eyepiece.Satellite(m, Skyglass.Days, out double mx, out double my)) { GUI.color = m == 0 ? new Color(1, .93f, .74f) : m == 3 ? new Color(.86f, .84f, .82f) : Color.white; var q = At(s[0] + mx, s[1] + my, .090 + (m == 2 ? .022 : 0), .090 + (m == 2 ? .022 : 0)); if (Shows(q)) GUI.DrawTexture(q, spark); }
                    var r = At(s[0], s[1], s[3], s[2]); if (!Shows(r)) continue; var pic = Skyglass.Of(k); if (pic == null) continue; GUI.color = new Color(1, 1, 1, k <= Eyepiece.JUPITER ? 1 : 1 - .45f * day); GUI.DrawTexture(r, pic);
                }
                if (scope.Since < .9 && spark != null) { float t = (float)scope.Since / .9f; GUI.color = new Color(1, .90f, .62f, (1 - t) * (1 - t) * .8f); float far = .5f + 1.3f * t; GUI.DrawTexture(Round(half, half, far * R, far * R), spark); }
                GUI.EndGroup(); GUI.color = Color.white; var chart = Skyglass.Of(Skyglass.CHART, true); if (chart != null) { float high = half * (float)Skypaint.OVER; GUI.DrawTexture(Round(glass.x + half, glass.y + half, high * Skypaint.CHARTW / Skypaint.CHARTH, high), chart); } var disc = Skyglass.Of(Skyglass.RIM, true); GUI.BeginGroup(glass); if (disc != null) GUI.DrawTexture(new Rect(0, 0, side, side), disc);
                if (spark != null && scope.Hint(out double way)) { float beat = .76f + .24f * Mathf.Sin(Time.unscaledTime * 3.2f), by = half * .945f, x = half + by * Mathf.Cos((float)way), y = half - by * Mathf.Sin((float)way), dot = half * .42f; GUI.color = new Color(1, .74f, .30f, beat); GUI.DrawTexture(Round(x, y, dot, dot), spark); GUI.color = new Color(1, .95f, .80f, beat); GUI.DrawTexture(Round(x, y, dot * .55f, dot * .55f), spark); }
                GUI.EndGroup(); GUI.color = was;
            }
            if (Key(new Rect(left, top, 128 * u, 38 * u), "prev", "Назад")) { CloseScope(); return; }

            // what stands in the middle
            CardStyles(u); int seen = scope.Seen >= 0 && scope.Has(scope.Seen) ? scope.Seen : -1; string name = seen >= 0 ? Eyepiece.NAMES[seen] : "Телескоп", says = seen >= 0 ? Eyepiece.Tells(seen, Skyglass.Phase) : scope.Count == Eyepiece.KINDS ? SCOPE_ALL : day > .6f && Time.unscaledTime - scopeAt > 7 && (int)((Time.unscaledTime - scopeAt) / 7) % 2 == 1 ? SCOPE_DAY : SCOPE_HOW;
            float pad = 9 * u, wide = Mathf.Min(232 * u, glass.x - 10 * u - left), tw = wide - 2 * pad - 6 * u, th = titleStyle.CalcHeight(new GUIContent(name), tw), lh = bcardLine.CalcHeight(new GUIContent(says), tw), h = th + lh + 2 * pad + 2 * u; var bar = new Rect(left, bottom - h, wide, h); drawn.Add(bar); IslandUI.Lay(bar, box); labelBold.normal.textColor = IslandUI.Ink; int letters = Lettering.Fit(titleStyle, name, tw - 2); GUI.Label(new Rect(bar.x + pad + 3 * u, bar.y + pad, tw, th), name, titleStyle); titleStyle.fontSize = letters; GUI.Label(new Rect(bar.x + pad + 3 * u, bar.y + pad + th + 2 * u, tw, lh), says, bcardLine);

            // what was found: a touch turns the tube there
            float cell = Mathf.Min(62 * u, (bottom - top - 40 * u) / 4), face = cell - 8 * u, x0 = right - 2 * cell - 6 * u, y0 = bottom - 4 * cell - 8 * u; var sheet = new Rect(x0 - 6 * u, y0 - 30 * u, 2 * cell + 12 * u, 4 * cell + 36 * u); drawn.Add(sheet); IslandUI.Lay(sheet, box); scopeCount ??= new GUIStyle(labelBold) { alignment = TextAnchor.MiddleCenter }; scopeCount.fontSize = labelBold.fontSize; scopeCount.normal.textColor = IslandUI.Ink; GUI.Label(new Rect(sheet.x, sheet.y + 5 * u, sheet.width, 24 * u), "Найдено " + scope.Count + " из " + Eyepiece.KINDS, scopeCount);
            for (int k = 0; k < Eyepiece.KINDS; k++)
            {
                var r = new Rect(x0 + k % 2 * cell + 4 * u, y0 + k / 2 * cell + 2 * u, face, face); bool has = scope.Has(k); if (paints)
                {
                    GUI.color = has ? new Color(.055f, .075f, .17f, 1) : new Color(.30f, .26f, .20f, .22f); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = was; var pic = has ? Skyglass.Of(k) : null; if (pic != null) { var s = Eyepiece.SKY[k]; float fit = face * .5f * (k == Eyepiece.PAIR ? 1.25f : .94f) / (float)System.Math.Max(s[2], s[3]); GUI.BeginGroup(r); GUI.DrawTexture(Round(face / 2, face / 2, (float)s[3] * fit, (float)s[2] * fit), pic); GUI.EndGroup(); }
                    if (k == seen) Outlined(r, 2 * u);
                }
                if (!has) GUI.Label(r, "?", scopeCount); else if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { scope.Turn(k); SoundView.Now?.Sounds.Tap(); }
            }
        }
        GUIStyle scopeCount;
    }
}
