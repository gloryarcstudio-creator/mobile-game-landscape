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
        public const string FREETIME = "TerraMir.Freetime"; bool howPlay, freeWorth; List<Freetime.Row> freeRows; float freeNext; int freeNew; Toyshelf toys; GUIStyle freeName, freeWords; float freeU; readonly HashSet<Freetime.What> freeFresh = new HashSet<Freetime.What>();

        // each frame: the pictures, and now and then what can be begun
        void FreeStep()
        {
            toys?.Update(); if (!howOpen) howPlay = false; if (View.Freetime == null || Time.unscaledTime < freeNext) return; freeNext = Time.unscaledTime + (howPlay ? .5f : 1.5f);
            freeRows = View.Freetime.Rows(); freeWorth |= Freetime.Worth(freeRows); freeNew = 0; foreach (var r in freeRows) if (r.Fresh) freeNew++;
        }
        bool Freely => freeWorth && View.Freetime != null && Pictured;

        void OpenFreetime()
        {
            if (View.Freetime == null) return; freeNext = 0; FreeStep(); freeFresh.Clear(); foreach (var r in freeRows) if (r.Fresh) freeFresh.Add(r.What); if (View.Freetime.See(freeRows)) { PlayerPrefs.SetInt(FREETIME, View.Freetime.Saved); PlayerPrefs.Save(); } freeNew = 0;
            howOpen = howPlay = true; howNew = settingsOpen = false; jScroll = Vector2.zero;
        }

        void DrawFreetime(float u, float left, float right, float top, float bottom)
        {
            const float TALL = 110, LEAST = 246; int can = 0; if (freeRows != null) foreach (var q in freeRows) if (q.Way == Freetime.Way.Go) can++;
            JournalStyles(u); if (!(SheetOf("Занятия", 860 * u, ROOMY * u, left, right, top, bottom, u, ref howOpen, "Можно начать сейчас: " + can + " из " + Freetime.ALL) is Rect view) || freeRows == null) return;
            if (freeName == null || freeU != u) { freeU = u; freeName = new GUIStyle(rowText) { wordWrap = false, alignment = TextAnchor.MiddleLeft }; freeWords = new GUIStyle(rowSub) { fontSize = Mathf.RoundToInt(12.5f * u) }; }
            float w = Inner(view, jHigh, u), gap = 8 * u; int across = Mathf.Clamp(Mathf.FloorToInt((w + gap) / (LEAST * u + gap)), 1, 3); float wide = (w - gap * (across - 1)) / across, high = TALL * u; Freetime.Row? go = null;
            Draw(view, ref jScroll, 0, jHigh); jScroll = GUI.BeginScrollView(view, jScroll, new Rect(0, 0, w, jHigh));
            for (int k = 0; k < freeRows.Count; k++) { var at = new Rect(k % across * (wide + gap), k / across * (high + gap), wide, high); if (at.yMax >= jScroll.y && at.y <= jScroll.y + view.height && FreeTile(freeRows[k], at, u)) go = freeRows[k]; }
            jHigh = (freeRows.Count + across - 1) / across * (high + gap) - gap; GUI.EndScrollView(); if (go is Freetime.Row r) { howOpen = howPlay = false; SoundView.Now?.Sounds.Tap(); BeginFree(r); freeBack = r.Way == Freetime.Way.Go && (yard != null || lookedIn != null); }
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
            if (r.Way == Freetime.Way.Build) { GoalPlace(Freetime.Kind(r.What)); return; } if (r.Way == Freetime.Way.Show) { if (at == null) return; selB = at; Rig.FlyTo(at.I + 1, at.J + 1, Mathf.Min(Rig.dist, 18)); return; } if (r.Way == Freetime.Way.Lay) { ShelfOf(r.What == Freetime.What.Bed ? Flowerbeds.KIND : Folk.T_POTTER); return; }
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
