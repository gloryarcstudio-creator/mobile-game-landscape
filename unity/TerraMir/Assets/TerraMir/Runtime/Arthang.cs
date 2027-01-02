// Step U1284 (Core/Artgift): a picture of the player's on the wall of a house one looks into: its frame, the painted part before it, cut off where the wall ends; and how it gets there from the folder (ArtPanel).
using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed partial class SiteView
    {
        // what belongs to one picture in one room
        sealed class Hungpic { public int Of = -1, Wood; public double Half; public Mesh Frame, Face; public Material Paint; public Task<byte[]> Work; public float Cut = -1; public void Bare() { if (Paint != null) { Destroy(Paint.mainTexture); Destroy(Paint); } Paint = null; Work = null; Of = -1; } public void Away() { Bare(); if (Frame != null) Destroy(Frame); if (Face != null) Destroy(Face); Frame = Face = null; } }
        readonly Dictionary<Inside, Hungpic> hungs = new Dictionary<Inside, Hungpic>(); bool hungTold; const int PICWIDE = 640;
        public Artbook.Picture PictureOf(Building b) => b != null && b.Pic > 0 ? View.Art?.Of(b.Pic) : null;
        // the middle of the picture in the room; null: there is none
        public double[] PicAt(Building b) { if (!(InsideOf(b) is Inside o) || !o.P.Pic || PictureOf(b) == null || !(Rooms.Picplace(o.P) is Rooms.Picwall at)) return null; return Rooms.Picspot(o.P, at, 1); }
        public int Picsight(Building b) { if (b == null || PicAt(b) == null) return -1; int n = 0; if (PotAt(b) != null) n++; if (LoafAt(b) != null) n++; return n; }
        // the wall it hangs on, which stays up while one looks at it; -1: none
        int Picside(Inside o) => o.P.Pic ? o.P.X > 0 ? 0 : 1 : -1;

        void Hang(Inside o)
        {
            var p = PictureOf(o.B); var at = Rooms.Picplace(o.P); if (p == null || at == null) return; if (!hungs.TryGetValue(o, out var h)) hungs[o] = h = new Hungpic(); if (!hungTold) { hungTold = true; View.ArtNew += q => { foreach (var old in hungs.Values) if (old.Of == q.Id) old.Bare(); }; }
            if (h.Of != p.Id)
            {
                h.Bare(); h.Of = p.Id; int sheet = p.Sheet, wood = p.Sheet % 3; string deeds = p.Deeds; byte[] Made() => Artware.Canvas(Watercolour.Of(sheet, PICWIDE, deeds).Px); h.Work = Distant.Beside ? Task.Run(Made) : Task.FromResult(Made()); if (h.Frame == null || h.Wood != wood || h.Half != at.Half) { if (h.Frame == null) h.Frame = new Mesh { name = "Frame of a picture" }; h.Wood = wood; h.Half = at.Half; Forged("Frame of a picture", m => Herds.Artframe(m, wood, at.Half, at.High)).Into(h.Frame); }
            }
            if (h.Work != null && h.Work.IsCompleted) { var done = h.Work; h.Work = null; if (done.Status == TaskStatus.RanToCompletion) h.Paint = Hungpaint(done.Result); else Debug.LogError("TerraMir: a picture for a house was not painted: " + done.Exception?.InnerException?.Message); }
            var home = o.B == Opened ? View.AtHome : null; float up = home?.Art != null ? (float)home.ArtUp : 1, sway = home?.Art != null ? (float)home.ArtSways : 0; var mid = Rooms.Picspot(o.P, at, up); float nail = (float)at.High + .020f, lean = (1 - up) * .10f;
            var turn = Quaternion.AngleAxis(at.Side == 0 ? 90 : -90, Vector3.up); var way = o.At * Matrix4x4.TRS(LandView.ToWorld(mid[0], mid[1], mid[2]), turn, Vector3.one) * Matrix4x4.Translate(new Vector3(0, nail, 0)) * Matrix4x4.Rotate(Quaternion.AngleAxis(sway * Mathf.Rad2Deg, Vector3.forward) * Quaternion.AngleAxis(-lean * Mathf.Rad2Deg, Vector3.right)) * Matrix4x4.Translate(new Vector3(0, -nail, 0));
            Draws.One(h.Frame, way, o.Wall[at.Side], 0, null, 0, null, ShadowCastingMode.On, true); if (h.Paint == null) return; float cut = Mathf.Clamp01((o.High[at.Side] - (float)(mid[1] - at.High1)) / (float)(2 * at.High1)); if (cut <= 0) return;
            if (h.Face == null || h.Cut != cut) { h.Cut = cut; if (h.Face == null) { h.Face = new Mesh { name = "Picture on a wall" }; h.Face.MarkDynamic(); } float w = (float)at.Wide1, low = -(float)at.High1, top = low + 2 * (float)at.High1 * cut; var n = new Vector3(0, 0, -1); h.Face.Clear(); h.Face.SetVertices(new List<Vector3> { new Vector3(-w, low, -.0046f), new Vector3(w, low, -.0046f), new Vector3(w, top, -.0046f), new Vector3(-w, top, -.0046f) }); h.Face.SetNormals(new List<Vector3> { n, n, n, n }); h.Face.SetUVs(0, new List<Vector2> { new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, cut), new Vector2(0, cut) }); h.Face.SetTriangles(new List<int> { 0, 2, 1, 0, 3, 2 }, 0); h.Face.RecalculateBounds(); }
            Draws.One(h.Face, way, h.Paint, 0, null, 0, null, ShadowCastingMode.Off, true);
        }
        static Material Hungpaint(byte[] from)
        {
            int high = from.Length / 4 / PICWIDE; var px = new Color32[from.Length / 4]; for (int k = 0; k < px.Length; k++) px[k] = new Color32(from[k * 4], from[k * 4 + 1], from[k * 4 + 2], from[k * 4 + 3]); var t = new Texture2D(PICWIDE, high, TextureFormat.RGBA32, true, true) { name = "Picture on a wall", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear }; t.SetPixels32(px); t.Apply(true, true);
            var m = new Material(Shader.Find("TerraMir/Canvas")) { mainTexture = t }; m.SetVector("_Color", new Vector4(1, 0, 0, 0)); return m;
        }
        void Unhang(Inside o) { if (hungs.TryGetValue(o, out var h)) { h.Away(); hungs.Remove(o); } }
    }

    public sealed partial class EarthTool
    {
        Artbook.Picture artGives; float artRings = -1; double artNear = .31;
        // whom it could be given to
        void ArtGive(Artbook.Picture p)
        {
            if (Book1.Given >= Artbook.MOST && p.Cell != Artbook.GIVEN) { Toast("Ваши картины висят уже в " + Artbook.MOST + " домах. Верните одну в папку, и найдётся место для этой", true, 4); return; }
            var at = artCell >= 0 ? (artCell % View.Land.W, artCell / View.Land.W) : ((int)Rig.tx, (int)Rig.tz); var all = Ownbed.Neighbours(View.Sites, b => View.Lives == null ? 0 : View.Lives.Household(b).Count, b => b.Pic != p.Id && Core.Rooms.Picplace(sites?.RoomOf(b)) != null, at.Item1, at.Item2, 40); giftTo = new List<Building>(); foreach (bool has in new[] { false, true }) foreach (var b in all) if (b.Pic > 0 == has && giftTo.Count < 6) giftTo.Add(b);
            giftOpen = giftTo.Count > 0; artGives = giftOpen ? p : null; if (!giftOpen) Toast("Дарить пока некому: нужен дом со свободной стеной", true, 3); else SoundView.Now?.Sounds.Tap();
        }
        // it goes to this house; the one that hung there comes back into the folder
        void GivePicture(Artbook.Picture p, Building to)
        {
            foreach (var b in View.Sites.List) if (b.Pic == p.Id) b.Pic = 0; if (Book1.Of(to.Pic) is Artbook.Picture old) Book1.Down(old); to.Pic = p.Id; p.Cell = Artbook.GIVEN; ArtKeep(); View.Lives?.Pictured(to, Artbook.Name(p.Sheet)); View.ArtComes = to; View.SaveNow(); int who = View.Lives.Household(to)[0];
            giftOpen = false; giftTo = null; artGives = null; ArtDrop(); artOn = false; SoundView.Now?.Sounds.Found(); ClosePlace(); LookIn(to); int at = sites.Picsight(to); if (at >= 0) Showcase(at); artRings = Time.time; Toast(Folk.Name(who) + ": «" + Artbook.Thanks(p.Id + who) + "»", false, 6);
        }
        // back into the folder
        void ArtBackhome(Artbook.Picture p) { foreach (var b in View.Sites.List) if (b.Pic == p.Id) b.Pic = 0; Book1.Down(p); ArtKeep(); View.SaveNow(); SoundView.Now?.Sounds.Set(); }
        void ArtVisit(Artbook.Picture p) { foreach (var b in View.Sites.List) if (b.Pic == p.Id) { ArtDrop(); artOn = false; ClosePlace(); LookIn(b); int at = sites.Picsight(b); if (at >= 0) Showcase(at); return; } ArtBackhome(p); }
        // the hammer when it reaches its nail
        void ArtRings() { if (artRings < 0) return; var home = View.AtHome; if (Time.time - artRings > 20 || home == null && Time.time - artRings > 3) { artRings = -1; return; } if (home?.Art == null || home.ArtUp < 1) return; artRings = -1; SoundView.Now?.Sounds.Done(); }
    }
}
