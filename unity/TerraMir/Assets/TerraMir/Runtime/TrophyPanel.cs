// Step U1280: the rewards of the collections (Core/Trophies): given as soon as the player is back from what filled half a shelf, told of with a picture under the message; each shelf's head shows its own.
using System.Collections.Generic;
using UnityEngine;
using TerraMir.Core;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        bool trophyDue = true; float trophyQuiet;      // due: something may have been gathered since the shelves were last asked
        void TrophyTurn()
        {
            if (Engaged || Rig.Walk != null || dayShow || dayOn) { trophyDue = true; trophyQuiet = 0; return; } if (!trophyDue || !Freely || View.Folk == null || !View.Folk.Journal.Heard) return; trophyQuiet += Mathf.Min(.1f, Time.unscaledDeltaTime); if (trophyQuiet < 1.6f || Time.unscaledTime < toastUntil) return; trophyDue = false; TrophyGive();
        }
        void TrophyGive()
        {
            if (!(Trophies.Give(View.Decor, View.Land, ReadCurios(), daycard != null ? daycard.Cards : 0) is List<int> came)) return; View.SaveSoon(); printKeys = came.ConvertAll(k => Trophies.LIST[k].Key); printSaid = Trophies.Said(came); Toast(printSaid, false, 9); SoundView.Now?.Sounds.Fanfare();
        }

        // one that lies in the store is put down
        void PutRare(string key) { howOpen = decorOpen = false; toastUntil = 0; ClosePlace(); View.Picked = null; View.PickedKid = null; if (View.Decor.Rare(key) > 0) { SetBuild(true); buildTab = BuildTab.Paths; ChooseDecor(key); } }

        // in the head of a shelf: its reward, pale until it is earned, and what is still missing; a touch puts it down or shows where it stands
        void TrophyChip(float w, float y, string shelf, int found, int all, float u)
        {
            int k = Trophies.For(shelf); if (k < 0 || !View.Decor.Kinds.ContainsKey(Trophies.LIST[k].Key)) return; if (decorView == null) decorView = View.GetComponent<DecorView>(); var t = Trophies.LIST[k]; bool lies = View.Decor.Rare(t.Key) > 0, had = lies || found >= Trophies.Asks(k, all); float side = 40 * u; var at = new Rect(w - 260 * u - side, y - 4 * u, side, side); var words = new Rect(at.x - 158 * u, y + 7 * u, 150 * u, 20 * u);
            var was = GUI.color; GUI.Box(at, GUIContent.none, hintStyle); var pic = decorView?.Preview(t.Key); if (!had) GUI.color = new Color(was.r, was.g, was.b, was.a * .42f); if (pic != null) GUI.DrawTexture(new Rect(at.x + 2 * u, at.y + 2 * u, side - 4 * u, side - 4 * u), pic, ScaleMode.ScaleToFit, true); GUI.color = was; if (lies && Act(new Rect(at.x - 112 * u, y + 1 * u, 104 * u, 30 * u), "Поставить")) { PutRare(t.Key); return; } string say = lies ? "" : had ? "Награда ваша" : Trophies.Left(k, found, all); if (say != "") GUI.Label(words, say, freeCount);
            if (!GUI.Button(new Rect(words.x, at.y, at.xMax - words.x, side), GUIContent.none, GUIStyle.none)) return; SoundView.Now?.Sounds.Tap(); if (lies) { PutRare(t.Key); return; } if (had) for (int c = 0; c < View.Land.N; c++) if (View.Land.Obj[c] == t.T) { howOpen = false; Rig.FlyTo(c % View.Land.W + .5f, c / View.Land.W + .5f, 14); View.PickedCell = c; return; } Toast("«" + t.Name + "»: " + (had ? t.Says : Trophies.Left(k, found, all)), false, 4);
        }
    }
}
