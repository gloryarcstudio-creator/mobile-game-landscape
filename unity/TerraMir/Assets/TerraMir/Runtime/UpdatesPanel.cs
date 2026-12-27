// Step U844: «Что нового» (Core/Updates). After an update it opens by itself, once and only over a settlement that was there before; from the menu it shows everything.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        public const string SEEN = "TerraMir.Seen";      // the number of the version whose news the player has seen
        bool howNew, newsAsked; int newsFrom, newsMost; float newsNext;

        void UpdatesTurn()
        {
            if (newsAsked || !Greets || View.Sites == null || Time.unscaledTime < newsNext) return; newsNext = Time.unscaledTime + .5f; int now = Updates.Number(Cycle), was = PlayerPrefs.GetInt(SEEN, 0); bool fresh = !View.Loaded || View.IsArtPreview || !View.Sites.Campaign.Active;
            if (!fresh && was < now && (Rig.Arriving > 0 || Placing || fingerDown || earthMode || clearMode || buildMode || Works.Op != null || brOp != null || stOp != null || View.Photo || stageNew != 0 || stageOpen || helloOpen || welcomeOpen || remindOpen || Reading || shopOpen || stocksOpen || settingsOpen)) return;
            newsAsked = true; if (was >= now) return; PlayerPrefs.SetInt(SEEN, now); PlayerPrefs.Save(); if (fresh || Updates.After(was, Phone.Feels).Count == 0) return;
            OpenUpdates(was, Updates.MOST); SoundView.Now?.Sounds.Hello();
        }
        void OpenUpdates(int from, int most) { newsFrom = from; newsMost = most; howOpen = howNew = true; settingsOpen = false; jScroll = Vector2.zero; }

        void DrawUpdates(float u, float left, float right, float top, float bottom)
        {
            JournalStyles(u); if (!(SheetOf("Что нового", 640 * u, ROOMY * u, left, right, top, bottom, u, ref howOpen) is Rect view)) return;
            float w = Inner(view, jHigh, u), y = 0; Draw(view, ref jScroll, 0, jHigh); jScroll = GUI.BeginScrollView(view, jScroll, new Rect(0, 0, w, jHigh)); var go = Updates.Go.None;
            foreach (var row in Updates.After(newsFrom, Phone.Feels, newsMost)) if (Card(ref y, w, view.height, u, row.Pic, row.Name, row.Words, -1, row.Act, false)) go = row.To;
            jHigh = y; GUI.EndScrollView(); if (go == Updates.Go.None) return; howOpen = false;
            switch (go)
            {
                case Updates.Go.Menu: settingsOpen = true; break;
                case Updates.Go.Photo: OpenSnap(); break;
                case Updates.Go.Chart: OpenCampaign(2); break;
                case Updates.Go.How: howOpen = true; howNew = false; jScroll = Vector2.zero; break;
                case Updates.Go.Build: SetBuild(true); break;
                case Updates.Go.Decor: SetBuild(true); buildTab = BuildTab.Paths; dScroll = Vector2.zero; decorOpen = true; break;   // step U910
                case Updates.Go.Journal: OpenJournal(); break;
                case Updates.Go.Book: OpenBook(); break;
                case Updates.Go.Letters: if (Post) OpenLetters(); else OpenJournal(); break;      // step U896
                case Updates.Go.Stroll: StrollNear(); break;
                case Updates.Go.Beast: NextBeast(); break;
                case Updates.Go.Finds: OpenJournal(); jFinds = true; break;
            }
        }
    }
}
