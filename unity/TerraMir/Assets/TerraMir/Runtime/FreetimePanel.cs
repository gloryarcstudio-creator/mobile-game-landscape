// Step U1241: «Занятия» (Core/Freetime): a page of tiles, each with its small scene (Core/Toybox), and a button that goes straight there. It opens from the button under the map, from the menu and from «Что нового».
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    // the small scenes as pictures: also those of «Пока ждёте», «На досуге» and «Что нового»
    public sealed class Toyshelf
    {
        readonly Pictures pictures; Material plain; Mesh last;
        public Toyshelf(float turn = 0, float down = 22) { pictures = new Pictures(key => { if (plain == null) plain = Pictures.Paint(null, false); if (last != null) Object.Destroy(last); last = HeadlandArt.Shape(key, QualitySettings.activeColorSpace == ColorSpace.Gamma, (p, n, c, t) => Herds.Shape(key, p, n, c, t)); return (last, plain); }, turn, down, 256, false); }
        public static bool Has(string key) => key.StartsWith("own_toy_");
        public Texture Of(string key) => pictures.Get(key);
        public void Update() { pictures.Update(); if (last != null) { Object.Destroy(last); last = null; } }
        public void Destroy() { pictures.Destroy(); if (last != null) Object.Destroy(last); if (plain != null) Object.Destroy(plain); }
    }

    public sealed partial class EarthTool
    {
        public const string FREETIME = "TerraMir.Freetime"; bool howPlay, freeWorth; List<Freetime.Row> freeRows; float freeNext; int freeNew; Toyshelf toys; GUIStyle freeName, freeWords; float freeU; int freeTab = -1; GUIStyle freeHead, freeCaps; readonly HashSet<Freetime.What> freeFresh = new HashSet<Freetime.What>();

        // each frame: the pictures, and now and then what can be begun
        void FreeStep()
        {
            // step U1279: small pictures are painted here and never while the sheets are drawn: the engine writes plain numbers there instead of bright ones, and the stones of the quarry came out nearly black
            toys?.Update(); sandPics?.Update(); wreathPics?.Update(); skimPics?.Update(); curioPics?.Update(); stonePics?.Update(); fablePics?.Update(); prowShelf?.Update(); if (!howOpen) howPlay = false; if (View.Freetime == null || Time.unscaledTime < freeNext) return; freeNext = Time.unscaledTime + (howPlay ? .5f : 1.5f);
            freeRows = View.Freetime.Rows(); freeWorth |= Freetime.Worth(freeRows); freeNew = 0; foreach (var r in freeRows) if (r.Fresh) freeNew++; DayAsk(false);
        }
        bool Freely => freeWorth && View.Freetime != null && Pictured;

        void OpenFreetime()
        {
            if (View.Freetime == null) return; freeNext = 0; FreeStep(); DayAsk(true); freeFresh.Clear(); foreach (var r in freeRows) if (r.Fresh) freeFresh.Add(r.What); if (View.Freetime.See(freeRows)) { PlayerPrefs.SetInt(FREETIME, View.Freetime.Saved); if (View.Freetime.More != 0) PlayerPrefs.SetInt(FREETIME + "2", View.Freetime.More); PlayerPrefs.Save(); } freeNew = 0; curios = ReadCurios(); curioLooks = false; curioNew = curios.Fresh(PlayerPrefs.GetString(CURIOS, "")).Count > 0;
            howOpen = howPlay = true; howNew = settingsOpen = false; jScroll = Vector2.zero;
        }

        void DrawFreetime(float u, float left, float right, float top, float bottom)
        {
            const float TALL = 110, LEAST = 246; int can = 0; if (freeRows != null) foreach (var q in freeRows) if (q.Way == Freetime.Way.Go) can++;
            JournalStyles(u); if (!(SheetOf("Занятия", 860 * u, ROOMY * u, left, right, top, bottom, u, ref howOpen, freeTab == Freetime.GROUPS && curios != null ? "Собрано: " + (curios.Found + (daycard?.Cards ?? 0)) + " из " + (curios.All + Freetime.ALL) : "Можно начать сейчас: " + can + " из " + Freetime.ALL) is Rect view) || freeRows == null) return;
            if (freeName == null || freeU != u) { freeU = u; freeName = new GUIStyle(rowText) { wordWrap = false, alignment = TextAnchor.MiddleLeft }; freeWords = new GUIStyle(rowSub) { fontSize = Mathf.RoundToInt(12.5f * u) }; freeHead = new GUIStyle(titleBeside) { wordWrap = false }; freeCaps = new GUIStyle(rowSub) { fontSize = Mathf.RoundToInt(11.5f * u), fontStyle = FontStyle.Bold, wordWrap = false }; }
            FreeTabs(ref view, u); if (freeTab == Freetime.GROUPS) { if (DrawCurios(view, u) is Freetime.Row way) { howOpen = howPlay = false; SoundView.Now?.Sounds.Tap(); BeginFree(way); freeBack = way.Way == Freetime.Way.Go && (yard != null || lookedIn != null); } return; } var shown = freeRows; int first = freeTab < 0 ? Freetime.Offer(freeRows, View.Freetime.Tried, View.Plays.Day()) : -1, asks = freeTab < 0 && Invited ? freeRows.FindIndex(q => (int)q.What == daycard.What && q.Way == Freetime.Way.Go) : -1; if (asks >= 0) first = asks;      /* step U1279: whoever asks today comes first */ if (freeTab >= 0) shown = freeRows.FindAll(r => Freetime.Group(r.What) == freeTab); else if (first >= 0) { shown = new List<Freetime.Row>(freeRows); shown.RemoveAt(first); }      // step U1266
            float w = Inner(view, jHigh, u), gap = 8 * u; int across = Mathf.Clamp(Mathf.FloorToInt((w + gap) / (LEAST * u + gap)), 1, 3); float wide = (w - gap * (across - 1)) / across, high = TALL * u, under = first >= 0 ? 132 * u + gap : 0; Freetime.Row? go = null;
            Draw(view, ref jScroll, 0, jHigh); jScroll = GUI.BeginScrollView(view, jScroll, new Rect(0, 0, w, jHigh));
            if (first >= 0 && jScroll.y < under && (asks >= 0 ? DayOffer(freeRows[first], new Rect(0, 0, w, under - gap), u) : FreeOffer(freeRows[first], new Rect(0, 0, w, under - gap), u))) go = freeRows[first];
            for (int k = 0; k < shown.Count; k++) { var at = new Rect(k % across * (wide + gap), under + k / across * (high + gap), wide, high); if (at.yMax >= jScroll.y && at.y <= jScroll.y + view.height && FreeTile(shown[k], at, u)) go = shown[k]; }
            jHigh = under + (shown.Count + across - 1) / across * (high + gap) - gap; GUI.EndScrollView(); if (go is Freetime.Row r) { howOpen = howPlay = false; SoundView.Now?.Sounds.Tap(); BeginFree(r); freeBack = r.Way == Freetime.Way.Go && (yard != null || lookedIn != null); }
        }

        // step U1266: all of them, or those on the water, at a craft … ; an amber dot: something there is new
        void FreeTabs(ref Rect view, float u)
        {
            float gap = 6 * u, tw = (view.width - gap * (Freetime.GROUPS + 1)) / (Freetime.GROUPS + 2), th = 36 * u; for (int k = -1; k <= Freetime.GROUPS; k++)      // the last one: step U1270, Runtime/CuriosPanel
            {
                int can = 0; bool fresh = false; foreach (var r in freeRows) if (k < 0 || Freetime.Group(r.What) == k) { if (r.Way == Freetime.Way.Go) can++; fresh |= k >= 0 && freeFresh.Contains(r.What); } var at = new Rect(view.x + (k + 1) * (tw + gap), view.y, tw, th); var s = k == freeTab ? tabOn : tabStyle; string text = k == Freetime.GROUPS ? "Коллекции" : (k < 0 ? "Все" : Freetime.GROUP[k]) + " " + can; int size = Lettering.Fit(s, text, tw - 8 * u); bool hit = GUI.Button(at, text, s); s.fontSize = size;
                if (k == Freetime.GROUPS) fresh = curioNew; if (fresh && k != freeTab && Event.current.type == EventType.Repaint) { var was = GUI.color; foreach (var (wide, hex) in new[] { (11f, 0xa5742a), (8.5f, 0xf3b93f) }) { GUI.color = new Color((hex >> 16 & 255) / 255f, (hex >> 8 & 255) / 255f, (hex & 255) / 255f, was.a); GUI.DrawTexture(new Rect(at.xMax - 10 * u - wide * u / 2, at.y + 9 * u - wide * u / 2, wide * u, wide * u), Swatch()); } GUI.color = was; } if (hit && k != freeTab) { freeTab = k; if (k == Freetime.GROUPS) OpenCurios(); jScroll = Vector2.zero; SoundView.Now?.Sounds.Tap(); }
            }
            view = new Rect(view.x, view.y + th + 8 * u, view.width, view.height - th - 8 * u);
        }
        // the one at the head of the page, larger than the others
        bool FreeOffer(Freetime.Row r, Rect at, float u)
        {
            GUI.Box(at, GUIContent.none, hintStyle); float pic = at.height - 8 * u, x = at.x + pic + 22 * u, bw = 148 * u, tw = at.xMax - 18 * u - bw - 14 * u - x; toys ??= new Toyshelf(); var tex = toys.Of(Freetime.Picture(r.What)); if (tex != null) GUI.DrawTexture(new Rect(at.x + 10 * u, at.y + 4 * u, pic, pic), tex, ScaleMode.ScaleToFit, true);
            GUI.Label(new Rect(x, at.y + 20 * u, tw, 18 * u), View.Freetime.Tried(r.What) ? "ЗАНЯТИЕ НА СЕГОДНЯ" : "ВЫ ЕЩЁ НЕ ПРОБОВАЛИ", freeCaps); string name = Freetime.Name(r.What); int size = Lettering.Fit(freeHead, name, tw); GUI.Label(new Rect(x, at.y + 38 * u, tw, 32 * u), name, freeHead); freeHead.fontSize = size; GUI.Label(new Rect(x, at.y + 71 * u, tw, 40 * u), r.Words, freeWords);
            return Button(new Rect(at.xMax - 18 * u - bw, at.center.y - 21 * u, bw, 42 * u), Freetime.Act(r.What), true, true) || GUI.Button(at, GUIContent.none, GUIStyle.none);
        }
        // one of them: its picture, its name, how far one is, and the button
        bool FreeTile(Freetime.Row r, Rect at, float u)
        {
            bool on = r.Way == Freetime.Way.Go; GUI.Box(at, GUIContent.none, hintStyle); float pic = at.height - 12 * u, x = at.x + pic + 10 * u, tw = at.xMax - 10 * u - x; var was = GUI.color; if (!on) GUI.color = Pale(.60f); toys ??= new Toyshelf(); var tex = toys.Of(Freetime.Picture(r.What)); if (tex != null) GUI.DrawTexture(new Rect(at.x + 5 * u, at.y + 6 * u, pic, pic), tex, ScaleMode.ScaleToFit, true); GUI.color = was;
            string name = Freetime.Name(r.What); int size = Lettering.Fit(freeName, name, tw); GUI.Label(new Rect(x, at.y + 7 * u, tw, 22 * u), name, freeName); freeName.fontSize = size; string act = on ? Freetime.Act(r.What) : r.Way == Freetime.Way.Show ? "Показать" : r.Way == Freetime.Way.Build ? "Построить" : r.Way == Freetime.Way.Lay ? "Выбрать" : ""; GUI.Label(new Rect(x, at.y + 29 * u, tw, (act == "" ? 74 : 36) * u), r.Words, freeWords);      // without a button there is room for what is missing
            float bw = Mathf.Min(98 * u, tw); var key = new Rect(at.xMax - 8 * u - bw, at.yMax - 40 * u, bw, 33 * u);
            float free = key.x - x - 8 * u; if (on && freeFresh.Contains(r.What) && free > 40 * u) { DecorStyles(u); GUI.Box(new Rect(x - 2 * u, key.center.y - 10 * u, Mathf.Min(50 * u, free + 4 * u), 20 * u), "новое", decorNew); } else if (on && r.Of > 0 && r.Done > 0 && free > 20 * u) Bar(new Rect(x, key.center.y - 3.5f * u, free, 7 * u), r.Done / (float)r.Of);
            return act != "" && (Act(key, act) || GUI.Button(at, GUIContent.none, GUIStyle.none));
        }

        // step U1245: whoever began on this page comes back to it when it is over
        bool freeBack; void BackToFree() { if (!freeBack) return; freeBack = false; selB = null; View.Picked = null; View.PickedKid = null; View.PickedCell = -1; OpenFreetime(); }
        void BeginFree(Freetime.Row r)
        {
            SetEarth(false); clearMode = false; SetBuild(false); selB = null; ClosePlace(); View.Picked = null; View.PickedKid = null; var at = r.At;
            if (r.Way == Freetime.Way.Build) { GoalPlace(Freetime.Kind(r.What)); return; } if (r.Way == Freetime.Way.Show) { if (at == null) return; selB = at; Rig.FlyTo(at.I + 1, at.J + 1, Mathf.Min(Rig.dist, 18)); return; } if (r.Way == Freetime.Way.Lay) { ShelfOf(r.What == Freetime.What.Bed ? Flowerbeds.KIND : r.What == Freetime.What.Honey ? Bees.HIVE : r.What == Freetime.What.Dog ? Dogs.HOUSE : r.What == Freetime.What.Paint ? Folk.T_EASEL : Folk.T_POTTER); return; }
            DayBegan(r.What);      // step U1279
            switch (r.What)
            {
                case Freetime.What.Fly: PlayAt(Amusements.Do.Fly, at); break;
                case Freetime.What.Sail: PlayAt(Amusements.Do.Sail, at); break;
                case Freetime.What.Fish: PlayAt(Amusements.Do.Fish, at); break;
                case Freetime.What.Kite: PlayAt(Amusements.Do.Kite, null); break;
                case Freetime.What.Clay: PlayAt(Amusements.Do.Clay, null); break;
                case Freetime.What.Bed: PlayAt(Amusements.Do.Bed, null); break;
                case Freetime.What.Tube: PlayAt(Amusements.Do.Tube, at); break;
                case Freetime.What.Log: PlayAt(Amusements.Do.Log, null); break;
                case Freetime.What.Stars: LookIn(at); if (Rig.Walk != null && lookedIn == at) OpenScope(); break;
                case Freetime.What.Horses: LookIn(at); break;
                case Freetime.What.Bake: PlayAt(Amusements.Do.Bake, at); break;
                case Freetime.What.Harp: PlayAt(Amusements.Do.Harp, null); break;
                case Freetime.What.Tale: PlayAt(Amusements.Do.Tale, at); break;
                case Freetime.What.Rings: PlayAt(Amusements.Do.Rings, at); break;
                case Freetime.What.Dinner: PlayAt(Amusements.Do.Dinner, at); break;
                case Freetime.What.Scarf: PlayAt(Amusements.Do.Scarf, at); break;
                case Freetime.What.Freesail: PlayAt(Amusements.Do.Freesail, at); break;
                case Freetime.What.Beacon: PlayAt(Amusements.Do.Beacon, null); break;
                case Freetime.What.Seek: PlayAt(Amusements.Do.Seek, null); break;
                case Freetime.What.Skim: PlayAt(Amusements.Do.Skim, null); break;
                case Freetime.What.Garland: PlayAt(Amusements.Do.Garland, null); break;
                case Freetime.What.Sand: PlayAt(Amusements.Do.Sand, null); break;
                case Freetime.What.Paint: PlayAt(Amusements.Do.Paint, null); break;
                case Freetime.What.Dog: PlayAt(Amusements.Do.Dog, null); break;
                case Freetime.What.Cat: PlayAt(Amusements.Do.Cat, null); break;
                case Freetime.What.Honey: PlayAt(Amusements.Do.Honey, null); break;
                case Freetime.What.Skyfire: PlayAt(Amusements.Do.Skyfire, null); break;
                case Freetime.What.Stones: PlayAt(Amusements.Do.Stones, null); break;
                case Freetime.What.Mow: PlayAt(Amusements.Do.Mow, null); break;
                case Freetime.What.Jam: PlayAt(Amusements.Do.Jam, null); break;
                case Freetime.What.Berries: PlayAt(Amusements.Do.Berries, null); break;
                case Freetime.What.Walls: PlayAt(Amusements.Do.Walls, null); break;
                case Freetime.What.Ship: PlayAt(Amusements.Do.Ship, at); break;
                case Freetime.What.Regatta: PlayAt(Amusements.Do.Regatta, at); break;
                case Freetime.What.Boat: PlayAt(Amusements.Do.Boat, at); break;
                case Freetime.What.Stall: PlayAt(Amusements.Do.Stall, at); break;
                case Freetime.What.Rooms: if (NextRoom() is Building room) LookIn(room); else Toast("Заглянуть пока некуда", false, 2.5f); break;
                default: if (Homely(at) is Building home) { styleOpen = true; LookIn(home); } else Toast("Домов, куда можно войти, пока нет", false, 3); break;
            }
        }
        // the shelf of the catalogue on which this decoration lies
        void ShelfOf(int type) { SetBuild(true); buildTab = BuildTab.Paths; dScroll = Vector2.zero; decorOpen = true; foreach (var s in Shelves.Of(View.Decor, 0, false)) if (s.Things.Exists(d => d.t == type)) decorShelf = s.Name; }
        // a house nobody has looked into yet, else one where somebody is at home
        Building NextRoom()
        {
            var list = View.Sites.List; foreach (string k in Peeks.KINDS) if (Peeks.Room(k) && View.Peeks.New(k) && View.Peeks.Find(list, k) is Building b) return b;
            var all = list.FindAll(b => Peeks.Room(View.Peeks.Inside(b))); var home = all.FindAll(b => View.Peeks.Home(b)); if (home.Count > 0) all = home; return all.Count == 0 ? null : all[(int)(Time.unscaledTime * 7) % all.Count];
        }
        // the house that gets new walls and curtains: the nearest to what the player looks at
        Building Homely(Building first)
        {
            Building best = null; float least = 1e9f; foreach (var b in View.Sites.List) { if (b.T != "house" || View.Peeks.Inside(b) == null || !Homestyle.Goes(sites?.RoomOf(b) is Core.Rooms.Plan p ? Core.Rooms.Furnished(p, View.Sites, b) : null)) continue; float dx = b.I + 1 - Rig.tx, dz = b.J + 1 - Rig.tz, d = dx * dx + dz * dz; if (d < least) { least = d; best = b; } } return best;
        }
    }
}
