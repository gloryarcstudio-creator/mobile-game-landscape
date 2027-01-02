// Step U721: a touch on an animal, or on anything else the notebook of sightings knows, opens a card (Core/SightTouch finds what is there): its photograph, what is
// written about it, «Следить» and its page in the notebook. A thing that is touched is noted as seen. Dogs, cats, cows and sheep go by their names (Core/PetNames).
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        Building touchedB; Vector2 touchedAt; bool touchNew; Company nearby; int nearbyK = -1; GUIStyle faceMark;

        // the finger is put down: what lies under it is looked for in this frame
        void PressSight(Vector2 screen)
        {
            var t = View.Touch; if (t == null || earthMode || clearMode || buildMode || View.Photo || seekOn) return; t.OnGlass = OnGlass; t.Answer = Touched; seeking = false; t.Press(screen.x / U, screen.y / U);
        }

        // and lifted, with no resident and no child there: an animal opens its card, or else the building beside it or what stands on the cell
        void TapSight(Building beside, int c, Vector2 at) { touchedAt = at; touchedB = beside; touchedC = c; View.Touch.Tap(beside != null); }

        // step U974: nothing with a card was there: a buoy of the fairway rings its bell, the smoking hill draws a breath and throws up sparks
        void TouchPlace(Vector2 screen)
        {
            if (View.Land.ArtRevision < 455) return; float best = 28 * U * 28 * U; int which = -1; var way = View.Fairway;
            if (way != null) for (int k = 0; k < way.Buoys.Count; k++) { var b = way.Buoys[k]; if (View.Lands.Hidden(View.Land.Idx((int)b.X, (int)b.Z))) continue; var m = way.Middle(k); var p = cam.WorldToScreenPoint(LandView.ToWorld(m[0], m[1], m[2])); float d = (p.x - screen.x) * (p.x - screen.x) + (p.y - screen.y) * (p.y - screen.y); if (p.z > 0 && d < best) { best = d; which = k; } }
            var next = View.Villagers; int who = -1; if (next != null) foreach (var m in next.People) { if (!m.Here) continue; Folk.Drawn(m.F, out double mx, out double my, out double mz); var p = cam.WorldToScreenPoint(LandView.ToWorld(mx, my + .25, mz)); float d = (p.x - screen.x) * (p.x - screen.x) + (p.y - screen.y) * (p.y - screen.y); if (p.z > 0 && d < best) { best = d; who = m.K; } }      // step U988
            if (who >= 0) { if (next.Hail(who)) { var m = next.People[who]; AnswerView.Now?.Greet(m.Look.Dress ? who * 2 : who * 2 + 1, false); Toast(next.Words(who), false, 2.6f); } return; }
            if (which >= 0) { way.Knock(which); return; }
            if (Volcano.On(View.Land) && View.Lands.LandOpen(7) && PickCell(screen, out int i, out int j) && Volcano.Ash(View.Land, i + .5, j + .5) > .5) View.SmokingHill.Rouse();
        }

        double[] OnGlass(double x, double y, double z)
        {
            var at = LandView.ToWorld(x, y, z); var p = cam.WorldToScreenPoint(at); if (p.z <= cam.nearClipPlane) return new double[3];
            var q = cam.WorldToScreenPoint(at + cam.transform.up); return new double[] { p.x / U, p.y / U, Vector2.Distance(p, q) / U };
        }

        void Touched(bool found)
        {
            if (earthMode || clearMode || buildMode || View.Picked != null || View.PickedKid != null) { View.Touch.Close(); return; }   // something else was begun in the meantime
            if (Rig.Walk != null || seeking) { Met(found); return; } ClosePlace(); if (!found) { View.Touch.Close(); if (touchedB == null && (TouchBoat(touchedAt) || TouchShipback(touchedAt))) return; selB = touchedB; if (touchedB == null && touchedC >= 0) { View.PickedCell = touchedC; SoundView.Now?.Sounds.Tap(); AnswerView.Now?.Place(touchedC); } else if (touchedB != null) AnswerView.Now?.House(touchedB); else TouchPlace(touchedAt); return; }
            SoundView.Now?.Sounds.Tap(); selB = null; if (Rig.Follow != null) Rig.FollowOn(null); int k = View.Touch.K; touchNew = View.Notebook.When[k] < 0; View.Notebook.Mark(k, false); AnswerView.Now?.Sight();
        }

        void DrawSight(float u, float left, float right, float gap, ref float above)
        {
            var t = View.Touch; if (t == null || t.K < 0) return;
            if (selB != null || View.Picked != null || View.PickedKid != null || earthMode || clearMode || buildMode) { CloseSight(); return; }
            if (faceMark == null || faceMark.fontSize != Mathf.RoundToInt(26 * u)) faceMark = new GUIStyle(label) { fontSize = Mathf.RoundToInt(26 * u), alignment = TextAnchor.MiddleCenter };
            var book = View.Notebook; var s = book.List[t.K]; bool with = Rig.Follow == t; if (with && t.Lost) { Rig.FollowOn(null); with = false; }
            SightTold(t, out string name, out string line, out int kind, out int pet); string note = t.Lost ? "Сейчас не видно." : !book.Open ? "" : touchNew ? "Новая запись в блокноте: " + book.Count + " из " + book.List.Length + "." : "";
            faceActs.Clear(); bool can = !t.Lost; if (can) faceActs.Add((with ? "Не следить" : "Следить", !with));
            int going = -1; if (can && View.Land.ArtRevision >= 455) { if (nearby == null || nearbyK != t.K) { nearby = new Company(); nearbyK = t.K; } if (Event.current.type == EventType.Repaint) Beast(nearby, Time.deltaTime); going = faceActs.Count; faceActs.Add((nearby.Verb, false)); }      // step U877: StrollPanel
            if (book.Open) faceActs.Add(("В блокнот", false)); int naming = -1; if (pet >= 0 && View.Land.ArtRevision >= 455) { naming = faceActs.Count; faceActs.Add(("Дать имя", false)); } int strokes = -1; int plays1 = -1; if (kind == PetNames.DOG && View.Wooflife != null && View.Wooflife.Lives(pet)) { plays1 = faceActs.Count; faceActs.Add(("Поиграть", false)); } if (kind == PetNames.CAT && View.Pusslife != null && View.Pusslife.Lives(pet)) { strokes = faceActs.Count; faceActs.Add(("Погладить", false)); } In(Slot.Card, "sight", t.K, 0, LIFT * u); int hit = FaceCard(u, left, right, gap, ref above, AlbumView.Now != null ? AlbumView.Now.Photo(t.K) : null, "✓", name, line, note); Out();
            if (hit == SHUT) CloseSight(); else if (hit >= 0 && hit == strokes) PlayCat(pet); else if (hit >= 0 && hit == plays1) PlayDog(pet); else if (hit >= 0 && hit == naming) OpenPet(kind, pet); else if (hit >= 0 && hit == going) BeginStrollSight(); else if (hit == 0 && can) { if (with) Rig.FollowOn(null); else Rig.FollowOn(t, () => new Vector2((float)t.X, (float)t.Z)); } else if (hit >= 0) OpenEntry(t.K);
        }

        // its name, and what it is doing or what the notebook says of it; kind, pet: one of the village's own (Core/PetNames), or −1
        void SightTold(SightTouch t, out string name, out string line, out int kind, out int pet)
        {
            var s = View.Notebook.List[t.K]; name = s.n; line = SightTouch.Brief(s.h); kind = -1; pet = t.Lost ? -1 : PetNames.At(s.k, t.X, t.Z, View.Dogs, View.Cats, View.Cows, View.Flock, out kind, View.Pens, View.FarmPigs, View.Roosters, View.Land, View.Stable.Cart); if (pet < 0) { kind = -1; return; }
            name = kind == PetNames.DOG ? Doings.NameOf(View.Dogs.List[pet]) : PetNames.Name(kind, pet); line = kind == PetNames.DOG ? ResidentCard.Upper(View.Doings.Now(View.Dogs.List[pet])) : kind == PetNames.CAT ? PetNames.Now(View.Cats.List[pet]) : kind == PetNames.COW ? PetNames.Now(View.Cows.List[pet]) : kind == PetNames.SHEEP ? PetNames.Now(View.Flock.List[pet])
                : kind == PetNames.GOAT ? PetNames.Now(View.Pens.Goats[pet]) : kind == PetNames.PIG ? PetNames.Now(View.FarmPigs, pet) : kind == PetNames.ROOSTER ? PetNames.Now(View.Roosters, pet) : PetNames.Now(View.Stable.Cart);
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
