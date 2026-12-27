// Step U866: a name for a dog, a cat, a cow, a sheep and since step U930 a goat, a pig, a rooster or the horse of the cart, from its card (SightPanel).
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        bool petOpen; int petKind, petK; string petName = ""; static readonly string[] PET = { "Имя собаки", "Имя кошки", "Имя коровы", "Имя овцы", "Имя козы", "Имя свиньи", "Имя петуха", "Имя лошади" };

        void OpenPet(int kind, int k) { petKind = kind; petK = k; petName = PetNames.Name(kind, k); petOpen = true; SoundView.Now?.Sounds.Tap(); }
        void ClosePet()
        {
            petOpen = false; GUI.FocusControl(null); string was = PetNames.Name(petKind, petK), name = Wardrobe.Clean(petName); if (PetNames.Taken(petKind, petK, name)) { Toast("Имя «" + name + "» уже занято", true); return; }
            PetNames.Rename(petKind, petK, name); name = PetNames.Name(petKind, petK); if (name == was) return; Toast(was + " теперь зовётся " + name, false, 3); View.SaveNow();
        }

        void DrawPet(float u, float left, float right, float top, float bottom)
        {
            if (!(SheetOf(petKind == PetNames.PIG && petK > 0 ? "Имя поросёнка" : PET[petKind], 480 * u, 132 * u, left, right, top, bottom, u, ref petOpen, null, TYPING) is Rect view)) { ClosePet(); return; } Aim(u);
            if (dressField == null || dressField.fontSize != btn.fontSize) dressField = new GUIStyle(GUI.skin.textField) { fontSize = btn.fontSize, alignment = TextAnchor.MiddleLeft };
            float pic = 64 * u, x = view.x + pic + 12 * u, w = view.xMax - x, h = 42 * u; var al = AlbumView.Now; var t = View.Touch; var tex = al != null && t != null && t.K >= 0 ? al.Photo(t.K) : null; var face = new Rect(view.x, view.y, pic, pic);
            if (tex != null) GUI.DrawTexture(face, tex); else { GUI.Box(face, GUIContent.none, hintStyle); if (Event.current.type == EventType.Repaint) Glyph(new Rect(face.x + 16 * u, face.y + 16 * u, 32 * u, 32 * u), "paw", false, 1); }
            petName = GUI.TextField(new Rect(x, view.y, w, h), petName, Wardrobe.NAME_MAX, dressField); bool taken = PetNames.Taken(petKind, petK, Wardrobe.Clean(petName));
            GUI.Label(new Rect(x, view.y + h + 2 * u, w, 22 * u), taken ? "Это имя занято" : "До " + Wardrobe.NAME_MAX + " букв", aimNote);
            float by = view.yMax - h, done = W("Готово") + 30 * u, back = SideW("Как было");
            if (Key(new Rect(x, by, back, h), "undo", "Как было", false, PetNames.Given(petKind, petK) || petName != PetNames.Name(petKind, petK))) { PetNames.Rename(petKind, petK, ""); petName = PetNames.Name(petKind, petK); GUI.FocusControl(null); }
            if (Button(new Rect(view.xMax - done, by, done, h), "Готово", true, !taken)) ClosePet();
        }
    }
}
