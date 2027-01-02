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
        readonly System.Collections.Generic.Dictionary<string, Building> rooms = new System.Collections.Generic.Dictionary<string, Building>();      // step U1199: the houses the news lead into
        void OpenUpdates(int from, int most) { rooms.Clear(); if (sites != null) foreach (var k in Peeks.KINDS) if (View.Peeks.Find(View.Sites.List, k) is Building b) rooms[k] = b; newsFrom = from; newsMost = most; howOpen = howNew = true; howPlay = settingsOpen = false; jScroll = Vector2.zero; }

        void DrawUpdates(float u, float left, float right, float top, float bottom)
        {
            JournalStyles(u); if (!(SheetOf("Что нового", 640 * u, ROOMY * u, left, right, top, bottom, u, ref howOpen) is Rect view)) return;
            float w = Inner(view, jHigh, u), y = 0; Draw(view, ref jScroll, 0, jHigh); jScroll = GUI.BeginScrollView(view, jScroll, new Rect(0, 0, w, jHigh)); var go = Updates.Go.None; string where = null;
            foreach (var row in Updates.After(newsFrom, Phone.Feels, newsMost)) if (Card(ref y, w, view.height, u, row.Pic, row.Name, row.Words, -1, row.Where == null || rooms.ContainsKey(row.Where) ? row.Act : "", false)) { go = row.To; where = row.Where; }
            jHigh = y; GUI.EndScrollView(); if (go == Updates.Go.None) return; howOpen = false;
            switch (go)
            {
                case Updates.Go.Menu: settingsOpen = true; break;
                case Updates.Go.Photo: OpenSnap(); break;
                case Updates.Go.Chart: OpenCampaign(2); break;
                case Updates.Go.How: howOpen = true; howNew = false; jScroll = Vector2.zero; break;
                case Updates.Go.Build: SetBuild(true); break;
                case Updates.Go.Decor: SetBuild(true); buildTab = BuildTab.Paths; dScroll = Vector2.zero; decorOpen = true; break;   // step U910
                case Updates.Go.Wheel: int wheel = PotterWheel(); if (wheel >= 0) SitAtWheel(wheel); else { SetBuild(true); buildTab = BuildTab.Paths; dScroll = Vector2.zero; decorOpen = true; foreach (var s in Shelves.Of(View.Decor, 0, false)) if (s.Things.Exists(d => d.t == Folk.T_POTTER)) decorShelf = s.Name; } break;      // step U1234
                case Updates.Go.Fly: var tent = View.Plays?.Where(Amusements.Do.Fly); if (tent != null) Ascend(tent); else GoalPlace("explorer"); break;      // step U1240
                case Updates.Go.Bake: var oven = View.Plays?.Where(Amusements.Do.Bake); if (oven != null) PlayAt(Amusements.Do.Bake, oven); else GoalPlace("bakery"); break;      // step U1242
                case Updates.Go.Harp: PlayHarp(); break;      // step U1244
                case Updates.Go.Owntune: PlayHarp(-1); break;      // step U1245
                case Updates.Go.Curios: OpenFreetime(); freeTab = Freetime.GROUPS; break;      // step U1270
                case Updates.Go.Free: OpenFreetime(); break;      // step U1241
                case Updates.Go.Freesail: if (CanRace) PlayFreesail(); else GoalPlace("pier"); break;      // step U1258
                case Updates.Go.Regatta: if (CanRace) PlayRegatta(); else GoalPlace("pier"); break;      // step U1257
                case Updates.Go.Beacon: PlayBeacon(); break;      // step U1277
                case Updates.Go.Seek: PlaySeek(); break;      // step U1278
                case Updates.Go.Aims: OpenCampaign(0); break;      // step U1291
                case Updates.Go.Skim: PlaySkim(); break;      // step U1290
                case Updates.Go.Garland: PlayGarland(); break;      // step U1289
                case Updates.Go.Sand: PlaySand(); break;      // step U1285
                case Updates.Go.Paint: PlayArt(); break;      // step U1283
                case Updates.Go.Dog: PlayDog(); break;      // step U1276
                case Updates.Go.Cat: PlayCat(); break;      // step U1275
                case Updates.Go.Honey: if (View.Honeylife != null && View.Honeylife.Hives().Count == 0) ShelfOf(Bees.HIVE); else PlayHoney(); break;      // step U1273
                case Updates.Go.Skyfire: PlaySkyfire(); break;      // step U1271
                case Updates.Go.Stones: PlayStones(); break;      // step U1269
                case Updates.Go.Mow: PlayMowing(); break;      // step U1268
                case Updates.Go.Jam: PlayJam(); break;      // step U1265
                case Updates.Go.Berries: PlayBerries(-1); break;      // step U1264
                case Updates.Go.Walls: PlayWalls(null); break;      // step U1263
                case Updates.Go.Boat: if (View.Boatberth != null && View.Boatberth.Quay != null) PlayBoat(); else GoalPlace("pier"); break;      // step U1256
                case Updates.Go.Kite: FlyKite(null); break;      // step U1239
                case Updates.Go.Bed: int bed = -1; View.Beds?.Calls(out bed); if (bed >= 0) TendBed(bed); else { SetBuild(true); buildTab = BuildTab.Paths; dScroll = Vector2.zero; decorOpen = true; foreach (var s in Shelves.Of(View.Decor, 0, false)) if (s.Things.Exists(d => d.t == Flowerbeds.KIND)) decorShelf = s.Name; } break;      // step U1238
                case Updates.Go.Journal: OpenJournal(); break;
                case Updates.Go.Birthdays: OpenCampaign(3); rosterWho = Roster.Who.Days; rosterNext = 0; break;      // step U1215
                case Updates.Go.History: OpenJournal(); if (View.Chronicle != null) { chronOpen = true; naming = histFirsts = false; histBig = null; chronScroll = jScroll = Vector2.zero; } break;      // step U1211
                case Updates.Go.Book: OpenBook(); break;
                case Updates.Go.Letters: if (Post) OpenLetters(); else OpenJournal(); break;      // step U896
                case Updates.Go.Stroll: StrollNear(); break;
                case Updates.Go.Beast: NextBeast(); break;
                case Updates.Go.Peek: LookIn(rooms[where]); break;      // step U1199
                case Updates.Go.Finds: OpenJournal(); jFinds = true; break;
            }
        }
    }
}
