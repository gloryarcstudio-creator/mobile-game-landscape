// Step U854: «Имя и наряд» (Core/Wardrobe): the sheet that opens from the card of a resident or a child. On the left they stand and can be turned round with a finger, on the
// right are the name, the hair, the clothes and the colours. What is chosen is worn at once; the name is given when the sheet is closed.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        bool dressOpen, dressKid, dressTurning; int dressK, dressBorn; string dressName = ""; float dressTurn, dressFrom; Pictures dressPics; Texture dressLast; Mesh dressMesh; string dressMeshOf; Material dressMat; GUIStyle dressField; static Texture2D swatch;
        static readonly System.Random dressLuck = new System.Random();

        void OpenWardrobe(int k, Kids.Kid h)
        {
            dressKid = h != null; dressK = h != null ? h.K : k; dressBorn = h != null ? h.Col : View.Folk.People[k].Col; dressName = h != null ? Doings.NameOf(h) : Folk.Name(k);
            dressOpen = true; dressTurning = false; dressTurn = 24; dressLast = null; Rig.FollowOn(null);
        }

        // the sheet goes: the name, if it is nobody else's, and all of it into the save
        void CloseWardrobe()
        {
            dressOpen = dressTurning = false; GUI.FocusControl(null); string was = dressKid ? Doings.KidName(dressK) : Folk.Name(dressK), name = Wardrobe.Clean(dressName);
            if (name != was && !Wardrobe.Taken(dressK, dressKid, name, View.Folk.People.Count)) Wardrobe.Rename(dressK, dressKid, name, View.Wishes?.Now);
            string now = dressKid ? Doings.KidName(dressK) : Folk.Name(dressK); if (now != was) Toast(was + " теперь зовётся " + now, false, 3); rcardNext = 0; View.SaveNow();
            dressPics?.Destroy(); dressPics = null; dressLast = null; if (dressMesh != null) Object.Destroy(dressMesh); dressMesh = null; dressMeshOf = null;
        }

        // the picture: the person from head to foot, seen from dressTurn
        void DressPicture()
        {
            if (!dressOpen) return; if (!dressKid && dressK >= View.Folk.People.Count) { dressOpen = false; return; } var o = Figure.Of(dressK, dressKid); int cloth = Wardrobe.Cloth(dressK, dressKid, dressBorn); string look = o.Hair + "/" + o.HairCol + "/" + o.Skin + "/" + o.Garb + "/" + cloth + "/" + Wardrobe.Scarf(dressK, dressKid) + "/" + Wardrobe.Crown(dressK, dressKid);
            if (dressPics == null) { if (dressMat == null) dressMat = Pictures.Paint(null, false); dressPics = new Pictures(key => (dressMesh, dressMat), 24, 8, 512) { Steady = true }; }
            if (dressMesh == null || dressMeshOf != look) { if (dressMesh != null) Object.Destroy(dressMesh); dressMesh = Figures.Whole(dressK, dressKid, cloth); dressMeshOf = look; }
            int turn = Mathf.RoundToInt(dressTurn / 6) * 6; string now = look + "@" + turn; dressPics.Turn = turn; var got = dressPics.Get(now); dressPics.Update(); if (got == null) got = dressPics.Get(now); if (got != null) { dressLast = got; dressPics.Only(now); }
        }

        // step U1253: the player's scarves: none, the one that is worn, and the last ones from the fair
        readonly System.Collections.Generic.List<string> dressTies = new System.Collections.Generic.List<string>();
        bool Dressties() { dressTies.Clear(); if (Wardrobe.Scarf(dressK, dressKid) is string worn) dressTies.Add(worn); if (View.Vats != null) for (int k = View.Vats[0].Book.Kept.Count - 1; k >= 0; k--) { string s = View.Vats[0].Book.Kept[k].Saved; if (!dressTies.Contains(s)) dressTies.Add(s); } return dressTies.Count > 0 && View.Vatcloths != null; }
        void Dresstie(Rect at, float u)
        {
            string worn = Wardrobe.Scarf(dressK, dressKid); float gap = 5 * u, none = 62 * u; if (GUI.Button(new Rect(at.x, at.y, none, at.height), "Нет", worn == null ? btnOn : btn)) Dresstied(null); for (int k = 0; k < dressTies.Count; k++)
            {
                var r = new Rect(at.x + none + gap + k * (at.height + gap), at.y, at.height, at.height); if (r.xMax > at.xMax + 1) break; string s = dressTies[k];
                bool on = s == worn; if (GUI.Button(r, GUIContent.none, on ? btnOn : btn)) Dresstied(s); float e = (on ? 4 : 5) * u; GUI.DrawTexture(new Rect(r.x + e, r.y + e, r.width - 2 * e, r.height - 2 * e), View.Vatcloths.Small(s), ScaleMode.ScaleToFit, true);
            }
        }
        void Dresstied(string s) { Wardrobe.Tie(dressK, dressKid, s); if (s != null) View.Lives?.Scarved(dressK, dressKid, Knotdye.From(s)); SoundView.Now?.Sounds.Set(); }

        void DrawWardrobe(float u, float left, float right, float top, float bottom)
        {
            const float ROW = 46; bool ties = Dressties(); int rows = ties ? 7 : 6; float high = rows * ROW + 50; if (!(SheetOf("Имя и наряд", 840 * u, high * u, left, right, top, bottom, u, ref dressOpen, null, TYPING) is Rect view)) { CloseWardrobe(); return; }
            if (dressField == null || dressField.fontSize != btn.fontSize) dressField = new GUIStyle(GUI.skin.textField) { fontSize = btn.fontSize, alignment = TextAnchor.MiddleLeft };
            float gap = 12 * u, wide = Mathf.Min(230 * u, view.width * .30f), tall = view.height; Rect stand = new Rect(view.x, view.y, wide, tall); GUI.Box(stand, GUIContent.none, hintStyle);
            var e = Event.current;
            if (e.type == EventType.MouseDown && stand.Contains(e.mousePosition)) { dressTurning = true; dressFrom = e.mousePosition.x; } else if (e.type == EventType.MouseUp) dressTurning = false;
            else if (e.type == EventType.MouseDrag && dressTurning) { dressTurn = Mathf.Repeat(dressTurn + (e.mousePosition.x - dressFrom) / u * 1.1f, 360); dressFrom = e.mousePosition.x; }
            if (dressLast != null && e.type == EventType.Repaint) { float side = Mathf.Min(tall - 12 * u, wide * 1.6f); GUI.BeginGroup(stand); GUI.DrawTexture(new Rect((wide - side) / 2, (tall - side) / 2, side, side), dressLast); GUI.EndGroup(); }

            float x = stand.xMax + gap, w = view.xMax - x, y = view.y, name = 116 * u, at = x + name, room = w - name, row = Mathf.Min(ROW * u, (tall - 44 * u) / rows), keyH = row - 6 * u; var o = Figure.Of(dressK, dressKid); int cloth = Wardrobe.Cloth(dressK, dressKid, dressBorn);
            void Word(string s) => GUI.Label(new Rect(x, y, name - 6 * u, keyH), s, aimName); void Wear(int hair, int tint, int skin, int garb, int c) => Wardrobe.Wear(dressK, dressKid, hair, Wardrobe.Tint(hair, tint), skin, garb, c);
            string given = Wardrobe.Clean(dressName); bool taken = Wardrobe.Taken(dressK, dressKid, given, View.Folk.People.Count);
            Word("Имя"); dressName = GUI.TextField(new Rect(at, y, Mathf.Min(room, 230 * u), keyH), dressName, Wardrobe.NAME_MAX, dressField); if (taken) GUI.Label(new Rect(at + 238 * u, y, room - 238 * u, keyH), "Это имя занято", aimNote); y += row;

            int Step(string value) { int d = Key(new Rect(at, y, 46 * u, keyH), "prev", "") ? -1 : 0; GUI.Label(new Rect(at + 50 * u, y, room - 100 * u, keyH), value, DressMiddle()); if (Key(new Rect(at + room - 46 * u, y, 46 * u, keyH), "next", "")) d = 1; return d; }
            Word("На голове"); bool woven = Wardrobe.Crown(dressK, dressKid) != null; int turn = Step(woven ? "Сплетённый венок" : Wardrobe.HAIR_NAMES[o.Hair]); if (turn != 0 && woven) { Wardrobe.Crown(dressK, dressKid, null); SoundView.Now?.Sounds.Set(); /* step U1289: the first touch takes the player's wreath off */ } else if (turn != 0) Wear(Wardrobe.Turn(Wardrobe.HairsOf(dressKid), o.Hair, turn), o.HairCol, o.Skin, o.Garb, cloth); y += row;
            Word("Одежда"); turn = Step(Wardrobe.GARB_NAMES[o.Garb]); if (turn != 0) Wear(o.Hair, o.HairCol, o.Skin, (o.Garb + turn + FigureShape.BODIES) % FigureShape.BODIES, cloth); y += row;
            Word("Цвет одежды"); int pick = Swatches(new Rect(at, y, room, keyH), Wardrobe.CLOTHS, cloth, u); if (pick >= 0) Wear(o.Hair, o.HairCol, o.Skin, o.Garb, pick); y += row;
            Word(o.Hair == FigureShape.KERCHIEF ? "Цвет платка" : "Цвет волос"); pick = Swatches(new Rect(at, y, room, keyH), Wardrobe.TintsOf(o.Hair), o.HairCol, u); if (pick >= 0) Wear(o.Hair, pick, o.Skin, o.Garb, cloth); y += row;
            Word("Цвет кожи"); pick = Swatches(new Rect(at, y, room, keyH), Wardrobe.SKINS, o.Skin, u); if (pick >= 0) Wear(o.Hair, o.HairCol, pick, o.Garb, cloth); y += row;

            if (ties) { Word("Ваш платок"); Dresstie(new Rect(at, y, room, keyH), u); y += row; }

            float h = 42 * u, by = view.yMax - h, done = W("Готово") + 30 * u, luck = SideW("Случайно"), back = SideW("Как было");
            if (Key(new Rect(x, by, luck, h), "dice", "Случайно")) Wardrobe.Chance(dressK, dressKid, o, dressLuck);
            if (Key(new Rect(x + luck + 6 * u, by, back, h), "undo", "Как было", false, Wardrobe.Given(dressK, dressKid) || dressName != (dressKid ? Doings.KidName(dressK) : Folk.Name(dressK)))) { Wardrobe.Undo(dressK, dressKid, View.Wishes?.Now); dressName = dressKid ? Doings.KidName(dressK) : Folk.Name(dressK); GUI.FocusControl(null); }
            if (Button(new Rect(view.xMax - done, by, done, h), "Готово", true, !taken)) CloseWardrobe();
        }
        GUIStyle dressMiddle; GUIStyle DressMiddle() { if (dressMiddle == null || dressMiddle.fontSize != aimName.fontSize) dressMiddle = new GUIStyle(aimName) { alignment = TextAnchor.MiddleCenter }; return dressMiddle; }

        // a row of colours, the present one with a ring round it: which was touched, −1: none. A colour that is not among them (they were born with it) stands first
        int Swatches(Rect r, int[] all, int now, float u, bool chosen = true)
        {
            int n = all.Length, hit = -1; bool own = System.Array.IndexOf(all, now) < 0; if (own) n++; float step = Mathf.Min(r.width / n, 46 * u), size = Mathf.Min(step - 5 * u, r.height - 4 * u); var was = GUI.color;
            for (int k = 0; k < n; k++)
            {
                int c = own ? k == 0 ? now : all[k - 1] : all[k]; var cell = new Rect(r.x + step * k, r.y, step, r.height); drawn.Add(cell); if (GUI.Button(cell, GUIContent.none, GUIStyle.none)) hit = c; if (Event.current.type != EventType.Repaint) continue;
                void Disc(float d, int rgb) { GUI.color = new Color((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f, was.a); GUI.DrawTexture(new Rect(cell.center.x - d / 2, cell.center.y - d / 2, d, d), Swatch()); }
                if (chosen && c == now) { Disc(size, 0x1f6f75); Disc(size - 6 * u, 0xfbf3e0); Disc(size - 11 * u, c); } else { Disc(size - 5 * u, 0xa58c66); Disc(size - 8 * u, c); }
            }
            GUI.color = was; return hit;
        }
        // a white disc with a soft edge
        static Texture2D Swatch()
        {
            if (swatch != null) return swatch; const int n = 96; swatch = new Texture2D(n, n, TextureFormat.RGBA32, false) { name = "Swatch", hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp }; var px = new byte[n * n * 4];
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { float dx = x - (n - 1) * .5f, dy = y - (n - 1) * .5f; int at = (y * n + x) * 4; px[at] = px[at + 1] = px[at + 2] = 255; px[at + 3] = (byte)(255 * Mathf.Clamp01(n * .5f - .5f - Mathf.Sqrt(dx * dx + dy * dy))); }
            swatch.LoadRawTextureData(px); swatch.Apply(false, true); return swatch;
        }
    }
}
