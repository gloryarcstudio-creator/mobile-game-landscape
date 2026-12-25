// Step U842: a photograph of the valley (the page's takeSnap). A second camera stands where the first one does and draws one frame into a picture of its own size, without the interface; three frames
// later the picture is read. A postcard is put together beside the game (Core/Postcard). The camera of the notebook's photographs (AlbumView) works the same way.
using System;
using System.Threading.Tasks;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed class SnapView : MonoBehaviour
    {
        const int WAIT = 3;                                             // frames until the picture is read
        public static SnapView Now { get; private set; }
        public Texture2D Print { get; private set; }                    // the last photograph, until it is thrown away
        public Texture2D Frame { get; private set; }                    // the empty postcard, seen through where the picture will be
        public Postcard.Of Kind { get; private set; }
        public bool Busy => asked >= 0 || work != null;
        public Action<bool> Taken;                                      // false: nothing came of it

        Camera lens; RenderTexture film; int asked = -1, w, h; double part; string title, line, day, framed = ""; Task<byte[]> work, frame; Caption letters; byte[] negative;      // negative: what the postcard shows, for other words below it
        Caption Letters => letters ??= new Caption(Resources.Load<TextAsset>("TerraMir/caption").bytes);
        void Awake() => Now = this;

        // window: how high the part of the screen is that comes on it
        public bool Take(Postcard.Of kind, double window, string town, int residents, DateTime now)
        {
            if (Busy || Camera.main == null) return false; Kind = kind; (w, h) = Postcard.Size(kind, Screen.width, Screen.height); part = window; Words(town, residents, now);
            if (lens == null) { lens = new GameObject("Photograph camera").AddComponent<Camera>(); lens.enabled = false; }
            asked = Time.frameCount; return true;
        }
        void Words(string town, int residents, DateTime now) { title = Postcard.Title(town); line = Postcard.Line(town, residents, now); day = now.ToString("dd.MM.yy", System.Globalization.CultureInfo.InvariantCulture); }

        // the empty postcard for the screen; made once for the same words
        public void Lay(string town, int residents, DateTime now)
        {
            if (frame != null) return; Words(town, residents, now); string key = title + "|" + line; if (key == framed && Frame != null) return; framed = key; var l = Letters; string a = title, b = line, c = day; frame = Beside(() => Postcard.Make(null, l, a, b, c));
        }
        static Task<byte[]> Beside(Func<byte[]> make) { if (Distant.Beside) return Task.Run(make); try { return Task.FromResult(make()); } catch (Exception e) { return Task.FromException<byte[]>(e); } }

        void LateUpdate()
        {
            if (frame != null && frame.IsCompleted) { if (frame.IsFaulted) Debug.LogWarning("TerraMir: the postcard: " + frame.Exception?.GetBaseException().Message); else Frame = Fill(Frame, frame.Result, Postcard.WIDE, Postcard.HIGH); frame = null; }
            if (work != null && work.IsCompleted)
            {
                bool ok = !work.IsFaulted; if (!ok) Debug.LogWarning("TerraMir: the photograph: " + work.Exception?.GetBaseException().Message); else Print = Kind == Postcard.Of.Card ? Fill(Print, work.Result, Postcard.WIDE, Postcard.HIGH) : Fill(Print, work.Result, w, h); work = null; Taken?.Invoke(ok);
            }
            if (asked < 0) return; int age = Time.frameCount - asked; var main = Camera.main;
            if (age == 1 && main != null)
            {
                if (film != null && (film.width != w || film.height != h)) { film.Release(); Destroy(film); film = null; } if (film == null) film = new RenderTexture(w, h, 24) { antiAliasing = IslandQuality.High ? 4 : 2 };
                lens.CopyFrom(main); lens.targetTexture = film; lens.depthTextureMode = main.depthTextureMode; lens.depth = main.depth - 1; lens.fieldOfView = (float)Postcard.Angle(main.fieldOfView, part, Screen.height); lens.transform.position = main.transform.position; lens.transform.rotation = main.transform.rotation; lens.enabled = true;
            }
            else if (age == 2) lens.enabled = false;
            if (age <= WAIT) return; asked = -1; lens.enabled = false;
            try
            {
                var paper = new Texture2D(w, h, TextureFormat.RGBA32, false); var was = RenderTexture.active; RenderTexture.active = film; paper.ReadPixels(new Rect(0, 0, w, h), 0, 0, false); RenderTexture.active = was; var raw = paper.GetRawTextureData(); Destroy(paper); film.Release(); Destroy(film); film = null;
                if (Postcard.Flat(raw)) throw new Exception("a picture of one colour"); var l = Letters; string a = title, b = line, c = day; bool card = Kind == Postcard.Of.Card; negative = card ? raw : null; work = Beside(() => card ? Postcard.Make(raw, l, a, b, c) : Postcard.Whole(raw));
            }
            catch (Exception e) { Debug.LogWarning("TerraMir: the photograph: " + e.Message); Taken?.Invoke(false); }
        }
        static Texture2D Fill(Texture2D t, byte[] px, int w, int h)
        {
            if (t != null && (t.width != w || t.height != h)) { Destroy(t); t = null; } if (t == null) t = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = "Photograph", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear }; t.LoadRawTextureData(px); t.Apply(false); return t;
        }

        // the sheet is closed: large pictures are not kept
        public void Drop() { if (Print != null) Destroy(Print); Print = null; negative = null; }
        // step U852: the same postcard with the settlement's new name
        public void Rename(string town, int residents, DateTime now) { if (Busy || negative == null) return; Words(town, residents, now); var l = Letters; var raw = negative; string a = title, b = line, c = day; work = Beside(() => Postcard.Make(raw, l, a, b, c)); }
        public void Leave() { Drop(); if (Frame != null) Destroy(Frame); Frame = null; framed = ""; }
        void OnDestroy() { Leave(); if (film != null) film.Release(); if (lens != null) Destroy(lens.gameObject); if (Now == this) Now = null; }
    }
}
