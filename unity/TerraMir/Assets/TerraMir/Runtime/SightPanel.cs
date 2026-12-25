// Step U721: a touch on an animal, or on anything else the notebook of sightings knows, opens a card (Core/SightTouch finds what is there): its photograph, what is
// written about it, «Следить» and its page in the notebook. A thing that is touched is noted as seen. Dogs, cats, cows and sheep go by their names (Core/PetNames).
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        Building touchedB; bool touchNew; GUIStyle faceMark;

        // the finger is put down: what lies under it is looked for in this frame
        void PressSight(Vector2 screen)
        {
            var t = View.Touch; if (t == null || earthMode || clearMode || buildMode || View.Photo) return; t.OnGlass = OnGlass; t.Answer = Touched; t.Press(screen.x / U, screen.y / U);
        }

        // and lifted, with no resident and no child there: an animal opens its card, or else the building beside it or what stands on the cell
        void TapSight(Building beside, int c) { touchedB = beside; touchedC = c; View.Touch.Tap(beside != null); }

        double[] OnGlass(double x, double y, double z)
        {
            var at = LandView.ToWorld(x, y, z); var p = cam.WorldToScreenPoint(at); if (p.z <= cam.nearClipPlane) return new double[3];
            var q = cam.WorldToScreenPoint(at + cam.transform.up); return new double[] { p.x / U, p.y / U, Vector2.Distance(p, q) / U };
        }

        void Touched(bool found)
        {
            if (earthMode || clearMode || buildMode || View.Picked != null || View.PickedKid != null) { View.Touch.Close(); return; }   // something else was begun in the meantime
            ClosePlace(); if (!found) { View.Touch.Close(); selB = touchedB; if (touchedB == null && touchedC >= 0) { View.PickedCell = touchedC; SoundView.Now?.Sounds.Tap(); AnswerView.Now?.Place(touchedC); } else if (touchedB != null) AnswerView.Now?.House(touchedB); return; }
            SoundView.Now?.Sounds.Tap(); selB = null; if (Rig.Follow != null) Rig.FollowOn(null); int k = View.Touch.K; touchNew = View.Notebook.When[k] < 0; View.Notebook.Mark(k, false); AnswerView.Now?.Sight();
        }

        void DrawSight(float u, float left, float right, float gap, ref float above)
        {
            var t = View.Touch; if (t == null || t.K < 0) return;
            if (selB != null || View.Picked != null || View.PickedKid != null || earthMode || clearMode || buildMode) { CloseSight(); return; }
            if (faceMark == null || faceMark.fontSize != Mathf.RoundToInt(26 * u)) faceMark = new GUIStyle(label) { fontSize = Mathf.RoundToInt(26 * u), alignment = TextAnchor.MiddleCenter };
            var book = View.Notebook; var s = book.List[t.K]; bool with = Rig.Follow == t; if (with && t.Lost) { Rig.FollowOn(null); with = false; }
            string name = s.n, line = SightTouch.Brief(s.h), note = t.Lost ? "Сейчас не видно." : !book.Open ? "" : touchNew ? "Новая запись в блокноте: " + book.Count + " из " + book.List.Length + "." : "";
            int kind = -1, pet = t.Lost ? -1 : PetNames.At(s.k, t.X, t.Z, View.Dogs, View.Cats, View.Cows, View.Flock, out kind); if (pet < 0) kind = -1;
            if (pet >= 0) { name = kind == PetNames.DOG ? Doings.NameOf(View.Dogs.List[pet]) : PetNames.Name(kind, pet); line = kind == PetNames.DOG ? ResidentCard.Upper(View.Doings.Now(View.Dogs.List[pet])) : kind == PetNames.CAT ? PetNames.Now(View.Cats.List[pet]) : kind == PetNames.COW ? PetNames.Now(View.Cows.List[pet]) : PetNames.Now(View.Flock.List[pet]); }
            faceActs.Clear(); bool can = !t.Lost; if (can) faceActs.Add((with ? "Не следить" : "Следить", !with)); if (book.Open) faceActs.Add(("В блокнот", false)); int naming = -1; if (pet >= 0 && View.Land.ArtRevision >= 455) { naming = faceActs.Count; faceActs.Add(("Дать имя", false)); } In(Slot.Card, "sight", t.K, 0, LIFT * u); int hit = FaceCard(u, left, right, gap, ref above, AlbumView.Now != null ? AlbumView.Now.Photo(t.K) : null, "✓", name, line, note); Out();
            if (hit == SHUT) CloseSight(); else if (hit >= 0 && hit == naming) OpenPet(kind, pet); else if (hit == 0 && can) { if (with) Rig.FollowOn(null); else Rig.FollowOn(t, () => new Vector2((float)t.X, (float)t.Z)); } else if (hit >= 0) OpenEntry(t.K);
        }

        bool CloseSight()
        {
            if (ClosePlace()) return true; var t = View.Touch; if (t == null || t.K < 0) return false; if (Rig.Follow == t) Rig.FollowOn(null); t.Close(); if (!bookOpen && AlbumView.Now != null) AlbumView.Now.Forget(); return true;
        }

        // the page of one entry in the notebook
        void OpenEntry(int k)
        {
            var book = View.Notebook; OpenJournal(); bookOpen = true; book.Offer(true); bookScroll = Vector2.zero; bookGroup = book.List[k].g; albumKey = null; groupScroll = Vector2.zero; albumBig = k; toastUntil = 0;
        }
    }
}
