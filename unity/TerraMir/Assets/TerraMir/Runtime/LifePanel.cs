// Step U1212: a page about one resident or child (Core/Lifestory), opened by «Подробнее» on their card: their likeness, taken with the notebook's lens where they are just now, what they are doing, who lives and works
// with them, their friends, what they like best and the days worth remembering. A touch on a face leads to that one's page. «Имя и наряд» is here as well.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        bool lifeOpen; int lifeK, lifeTries; Kids.Kid lifeKid; float lifeAt, lifeHigh; Vector2 lifeScroll; string lifeSays; float lifeNext; bool lifeParty;      // lifeParty: the photograph of their birthday stands in the place of the likeness (step U1214)
        string PartyPhoto => Townalbum.Own(lifeKid != null ? lifeKid.K : lifeK, lifeKid != null);
        GUIStyle lifeName, lifeWhen;
        string LifeFile => lifeKid != null ? "r-k" + lifeKid.K : "r-" + lifeK;
        bool LifeThere => lifeKid != null ? lifeKid.Ok && lifeKid.B != null : lifeK < View.Folk.People.Count;

        void OpenLife(int k, Kids.Kid h)
        {
            if (View.Lives == null) { OpenWardrobe(k, h); return; } lifeOpen = true; lifeK = k; lifeKid = h; lifeAt = Time.unscaledTime; lifeTries = 0; lifeScroll = Vector2.zero; lifeSays = null; lifeNext = 0; lifeParty = false; Rig.FollowOn(null); AlbumView.Now?.Forget();
            var f = h == null ? View.Folk.People[k] : null; View.Picked = f; View.PickedKid = h; float x = (float)(f != null ? f.X : h.X), z = (float)(f != null ? f.Z : h.Z); if (Mathf.Abs(Rig.tx - x) + Mathf.Abs(Rig.tz - z) > 7) Rig.FlyTo(x, z, Mathf.Min(Rig.dist, 16));
        }
        void CloseLife() { lifeOpen = false; rcardNext = 0; AlbumView.Now?.Forget(); }

        // their likeness, once the camera has come to them: a new one each time the page is opened
        void LifePicture()
        {
            View.Unringed = lifeOpen; if (!lifeOpen || !LifeThere || lifeTries < 0 || lifeTries > 3 || AlbumView.Now == null || Time.unscaledTime < lifeAt + .45f) return; double x, y, z, rot, high; if (lifeKid is Kids.Kid h && ResidentCard.Inside(h)) return;
            if (lifeKid != null) { x = lifeKid.X + lifeKid.Wx; y = lifeKid.Y; z = lifeKid.Z + lifeKid.Wz; rot = lifeKid.Rot; high = .33; }
            else { var f = View.Folk.People[lifeK]; Folk.Drawn(f, out x, out y, out z); rot = f.Rot; high = .49; }
            if (Mathf.Abs(Rig.tx - (float)x) + Mathf.Abs(Rig.tz - (float)z) > 9 && Time.unscaledTime < lifeAt + 3) return; if (AlbumView.Now.Take(LifeFile, x, y, z, high, rot)) lifeTries = -1; else if (AlbumView.Now.Failed(LifeFile)) { lifeTries++; lifeAt = Time.unscaledTime; }
        }

        void DrawLife(float u, float left, float right, float top, float bottom)
        {
            if (!LifeThere) { CloseLife(); return; } JournalStyles(u); bool stay = true; var f = lifeKid == null ? View.Folk.People[lifeK] : null; string name = f != null ? Folk.Name(lifeK) : Doings.NameOf(lifeKid);
            if (!(SheetOf(name, 800 * u, ROOMY * u, left, right, top, bottom, u, ref stay) is Rect view)) { CloseLife(); return; } AlbumStyles(u); if (folkView == null) folkView = Object.FindFirstObjectByType<FolkView>();
            if (lifeName == null || lifeName.fontSize != Mathf.RoundToInt(12 * u)) { lifeName = new GUIStyle(rowSub) { fontSize = Mathf.RoundToInt(12 * u), alignment = TextAnchor.UpperCenter, wordWrap = false }; lifeWhen = new GUIStyle(rowSub) { alignment = TextAnchor.UpperRight, wordWrap = false }; }
            bool inside = lifeKid != null && ResidentCard.Inside(lifeKid); if (lifeSays == null || Event.current.type == EventType.Layout && Time.unscaledTime >= lifeNext) { lifeNext = Time.unscaledTime + .5f; lifeSays = inside ? "Дома" : ResidentCard.Upper(f != null ? View.Doings.Now(f) : View.Doings.Kid(lifeKid)); }

            float side = Mathf.Min(view.height - 26 * u, view.width * .43f), sh = rowSub.CalcHeight(new GUIContent(lifeSays), side); side = Mathf.Min(side, view.height - sh - 8 * u); var print = new Rect(view.x, view.y, side, side); if (lifeParty && (AlbumView.Now == null || !AlbumView.Now.Has(PartyPhoto))) lifeParty = false; string under = lifeParty ? "День рождения" : lifeSays; var photo = lifeParty ? AlbumView.Now.Photo(PartyPhoto) : AlbumView.Now?.Likeness(LifeFile); Print(print, photo, 9 * u, true);
            if (photo == null && (inside || AlbumView.Now == null || lifeTries > 3) && folkView != null) { var face = f != null ? folkView.Face(lifeK) : folkView.Face(lifeKid); float fs = side * .62f; if (face != null) GUI.DrawTexture(new Rect(print.center.x - fs / 2, print.center.y - fs / 2, fs, fs), face); }
            GUI.Label(new Rect(view.x, print.yMax + 6 * u, side, sh), under, rowSub); if (lifeParty && GUI.Button(print, GUIContent.none, GUIStyle.none)) lifeParty = false;

            float x0 = print.xMax + 20 * u, w0 = view.xMax - x0, bh = 40 * u; var body = new Rect(x0, view.y, w0, view.height - bh - 10 * u); float wide = Inner(body, lifeHigh, u), y = 0; float at = Mathf.Max(104 * u, rowSub.CalcSize(new GUIContent("День рождения")).x + 16 * u), room = wide - at; var L = View.Lives; int goK = -1; Kids.Kid goH = null;
            Draw(body, ref lifeScroll, 0, lifeHigh); lifeScroll = GUI.BeginScrollView(body, lifeScroll, new Rect(0, 0, wide, lifeHigh));
            void Row(string head, string says) { if (says == "") return; GUI.Label(new Rect(0, y + 1 * u, at - 8 * u, 24 * u), head, rowSub); float h = rowText.CalcHeight(new GUIContent(says), room); GUI.Label(new Rect(at, y, room, h), says, rowText); y += h + 7 * u; }
            void Born(int k, bool kid) { if (View.Birthdays != null) Row("День рождения", View.Birthdays.Line(k, kid)); }      // step U1213
            void Faces(string head, List<int> who, List<Kids.Kid> little)
            {
                int n = (who?.Count ?? 0) + (little?.Count ?? 0); if (n == 0) return; float size = 46 * u, cell = 64 * u, x = at; if (head != "") GUI.Label(new Rect(0, y + 14 * u, at - 8 * u, 24 * u), head, rowSub);
                for (int q = 0; q < n; q++)
                {
                    bool grown = who != null && q < who.Count; int k = grown ? who[q] : -1; var h = grown ? null : little[q - (who?.Count ?? 0)]; if (x + cell > wide + 1) { x = at; y += size + 24 * u; }
                    var r = new Rect(x, y, cell, size + 20 * u); drawn.Add(r); var face = folkView == null ? null : grown ? folkView.Face(k) : folkView.Face(h); if (face != null) GUI.DrawTexture(new Rect(x + (cell - size) / 2, y, size, size), face);
                    string of = grown ? Folk.Name(k) : Doings.NameOf(h); int was = lifeName.fontSize; lifeName.fontSize = Lettering.Fit(lifeName, of, cell - 2 * u); GUI.Label(new Rect(x, y + size + 1 * u, cell, 18 * u), of, lifeName); lifeName.fontSize = was; if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { goK = k; goH = h; } x += cell;
                }
                y += size + 26 * u;
            }
            if (f != null)
            {
                var home = View.Walks.Home(f); Born(lifeK, false); Row("Дом", home != null ? Construction.DisplayName(home) : "У ратуши"); Faces("", L.Household(home, lifeK), L.Children(home));
                Row("Работа", f.Role != null ? Construction.DisplayName(f.Role) : "Помогает на стройках"); Faces("", L.Mates(lifeK), null);
                Faces("Друзья", L.Friends(lifeK, false), null); Row("Чаще всего", Lifestory.Likes(L.Likes(lifeK, false)));
            }
            else
            {
                Born(lifeKid.K, true); Row("Дом", Construction.DisplayName(lifeKid.B)); Faces("", L.Household(lifeKid.B), L.Children(lifeKid.B, lifeKid)); var kids = L.Friends(lifeKid.K, true).ConvertAll(k => View.Kids.List.Find(q => q.K == k)); kids.RemoveAll(q => q == null); Faces("Друзья", null, kids); Row("Чаще всего", Lifestory.Likes(L.Likes(lifeKid.K, true)));
            }
            bool shown = AlbumView.Now == null || !AlbumView.Now.Has(PartyPhoto); var days = L.Days(f != null ? lifeK : lifeKid.K, f == null); for (int q = 0; q < days.Count; q++)
            {
                if (q == 0) GUI.Label(new Rect(0, y + 1 * u, at - 8 * u, 24 * u), "Памятное", rowSub); string when = days[q].T < 60 ? "" : Notebook.Stamp(days[q].T); float ww = when == "" ? 0 : 96 * u, h = rowText.CalcHeight(new GUIContent(days[q].Text), room - ww); GUI.Label(new Rect(at, y, room - ww, h), days[q].Text, rowText); if (when != "") GUI.Label(new Rect(wide - ww, y + 1 * u, ww, 22 * u), when, lifeWhen); y += h + 5 * u;
                if (!shown && Lifestory.Feast(days[q].Text)) { shown = true; var small = new Rect(at, y, 96 * u, 96 * u); Print(small, lifeParty ? AlbumView.Now.Likeness(LifeFile) : AlbumView.Now.Photo(PartyPhoto), 5 * u, true); if (GUI.Button(small, GUIContent.none, GUIStyle.none)) lifeParty = !lifeParty; y += 104 * u; }      // step U1214
            }
            if (Event.current.type == EventType.Layout || Event.current.type == EventType.Repaint) lifeHigh = y; GUI.EndScrollView();
            if (goK >= 0 || goH != null) { OpenLife(goK, goH); return; }

            float by = view.yMax - bh, bw = inside ? w0 : (w0 - 8 * u) / 2; if (!inside && Button(new Rect(x0, by, bw, bh), ResidentCard.STROLL, true)) { var h = lifeKid; CloseLife(); BeginStroll(f, h); return; }
            if (Button(new Rect(view.xMax - bw, by, bw, bh), "Имя и наряд", false)) { int k = lifeK; var h = lifeKid; CloseLife(); OpenWardrobe(k, h); }
        }
    }
}
