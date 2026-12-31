// Step U829: a message can be touched. Where it tells of an animal, a game or a pastime (Core/Tidings) that is drawn somewhere right now, it bears a button with an eye, and
// a touch anywhere on it takes the camera there and opens the card. In the same way the message about a finished building shows the building, «Склад полон» the storehouse,
// «Пришёл новый житель» the newcomer, and what is said to be in the journal or the notebook opens its page.
using System;
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        const float TO_TOUCH = 4.8f, LOOKED = .4f;            // a message that can be touched stays at least so long; after so long a look the place of its scene has to do
        readonly Dictionary<string, Building> readyOf = new Dictionary<string, Building>(); readonly Dictionary<string, Vector3> sceneOf = new Dictionary<string, Vector3>();   // what messages were about, since they may have to wait
        string siteSaid; int siteFrame = -1;
        Building toastB; Action toastOpens; bool toastSeen, toastWatched, toastHas; Vector3 toastAt, toastScene; int toastK = -1; GUIStyle toastWithEye;

        static void Keep<T>(Dictionary<string, T> of, string msg, T what) { if (of.Count > 12) of.Clear(); of[msg] = what; }
        void SiteSays(string msg) { siteSaid = msg; siteFrame = Time.frameCount; }
        void SiteDone(Building b) { if (siteSaid != null && siteFrame == Time.frameCount) { Keep(readyOf, siteSaid, b); if (siteSaid == toastMsg) toastB = b; } siteSaid = null; }   // it is said a moment before it is done
        void SceneSays(ResidentScene s, string msg) { if (s.X != 0 || s.Z != 0) Keep(sceneOf, msg, new Vector3((float)s.X, (float)View.Land.StandY(s.X, s.Z) + .3f, (float)s.Z)); }

        // a message comes on the screen: what it tells of is looked for from now on
        void Hear(string msg, bool bad)
        {
            toastB = null; toastOpens = null; toastSeen = toastHas = false; toastK = -1; var t = View.Touch; if (t == null) return; Unheard(); if (bad) return;
            if (readyOf.TryGetValue(msg, out toastB)) { readyOf.Remove(msg); return; } if ((toastOpens = Opens(msg)) != null || View.Tidings == null) return;
            toastK = View.Tidings.Of(msg); if (toastK < 0) return; t.Hear(toastK); toastWatched = true; toastHas = sceneOf.TryGetValue(msg, out toastScene); sceneOf.Remove(msg);
        }
        void Unheard() { if (toastWatched) { toastWatched = false; View.Touch?.Hear(-1); } }

        Action Opens(string msg)
        {
            if (msg.EndsWith("Просьба записана в журнале", StringComparison.Ordinal)) return () => { if (View.Wishes.Now != null) ShowWish(); else OpenJournal(); };
            if (msg.EndsWith("в журнале", StringComparison.Ordinal) || msg.StartsWith("Коллекция «", StringComparison.Ordinal)) return () => { OpenJournal(); jFinds = true; };
            if (msg.StartsWith("Склад полон: ", StringComparison.Ordinal)) { Building store = null; foreach (var b in View.Sites.List) if (b.T == "store" && b.Done && (store == null || b.Lvl < store.Lvl)) store = b; if (store != null) return () => ToBuilding(store); }
            string old = msg == Discovery.IsleText ? "obs" : msg == Discovery.FoundText ? "garden" : null; if (old != null) { var ruin = View.Sites.List.Find(b => b.T == old); if (ruin != null) return () => ToBuilding(ruin); }   // step U838
            if (Old != null) for (int k = 0; k < Mysteries.LIST.Length; k++) if (msg == OldNews(k)) { int p = k; return () => ToPlace(p); }   // step U841
            if (View.Openings != null && msg == View.Openings.Message) return () => OpenMenu(View.Openings.Told[0]);
            if (View.Landfall != null && msg == View.Landfall.Message) return () => { selB = null; Rig.FlyTo((float)View.Landfall.X, (float)View.Landfall.Z, 13, true); };      // step U1202
            foreach (var feast in new Gathering[] { View.Housewarming, View.Birthday }) if (feast != null && msg == feast.Message) return () => { selB = null; if (!ShowFeast(feast)) Rig.FlyTo((float)feast.X, (float)feast.Z, 9, true); };      // steps U1209, U1213
            if (msg == "Пришёл новый житель" && View.Folk.People.Count > 0) { var f = View.Folk.People[View.Folk.People.Count - 1]; return () => { selB = null; View.Picked = f; Rig.FlyTo((float)f.X, (float)f.Z, Mathf.Min(Rig.dist, 14), true); }; }
            return null;
        }
        void ToBuilding(Building b) { selB = b; Rig.FlyTo(b.I + 1, b.J + 1, Mathf.Min(Rig.dist, 22)); }

        // whether the message has something to show; the place is kept when the thing is gone before the message is
        bool Shows()
        {
            var t = View.Touch; if (t == null || toastBad || View.Photo || earthMode || clearMode || buildMode || pathMode || bridgeMode || stairMode) return false;
            if (toastOpens != null) return Stays(); if (toastB != null) return toastB.Done && View.Sites.List.Contains(toastB) && Stays(); if (toastMsg == albumMsg) return View.Notebook.Open && View.Notebook.Told.Count > 0;
            if (toastWatched && t.Told >= 0) { toastSeen = true; toastAt = new Vector3((float)t.ToldX, (float)t.ToldY, (float)t.ToldZ); }
            else if (!toastSeen && toastHas && Time.unscaledTime > toastFrom + LOOKED) { toastSeen = true; toastAt = toastScene; }
            return toastSeen && Stays();
        }
        bool Stays() { toastUntil = Mathf.Max(toastUntil, toastFrom + TO_TOUCH); return true; }

        void ShowTiding()
        {
            var t = View.Touch; var book = View.Notebook; toastUntil = 0; SoundView.Now?.Sounds.Tap(); if (toastB == null && toastOpens == null && toastMsg == albumMsg) { OpenEntry(book.Told[0]); return; }
            ClosePlace(); View.Picked = null; View.PickedKid = null; if (Rig.Follow != null) Rig.FollowOn(null); if (toastOpens != null || toastB != null) { t.Close(); if (toastB != null) ToBuilding(toastB); else toastOpens(); return; }
            selB = null; touchNew = false; if (t.Told >= 0) t.ShowTold(); else t.Close(); Unheard(); GoThere(book, toastK, toastAt.x, toastAt.y, toastAt.z, true);
        }
    }
}
