// Step U1243 (Core/Treatloaf): the player's own loaf on a household's table: on its board before the samovar, less of it after every piece, steam over it while it is new, a piece in the hands of those who eat; and whom it is brought to.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed partial class SiteView
    {
        Mesh otLoaf, otPiece; string otKey, otNextKey; int otGone = -1, otNextGone; Hands.Job otJob; Sheet otNext, otBit; Treatloaf otTreat; string otRead;
        Treatloaf TreatOf(Building b) { if (b == null || b.Loaf == null) return null; if (otRead != b.Loaf) { otRead = b.Loaf; otTreat = Treatloaf.Read(b.Loaf); } return otTreat; }
        // what the player has given to this house and can be looked at from close by: the pot or the nosegay on the chest, the loaf on the table; null: nothing
        public double[][] GiftsAt(Building b) { var L = new List<double[]>(); foreach (var at in new[] { PotAt(b), LoafAt(b), PicAt(b) }) if (at != null) L.Add(at); return L.Count == 0 ? null : L.ToArray(); }      // the picture on the wall: step U1284
        public double[] LoafAt(Building b) { if (!(InsideOf(b) is Inside o) || !Rooms.Tabled(o.P) || !(TreatOf(b) is Treatloaf t) || t.Over(Construction.Clock())) return null; var at = Rooms.Treatplace(o.P); at[1] += .020; return at; }
        public int Loafsight(Building b) => LoafAt(b) == null ? -1 : PotAt(b) == null ? 0 : 1;

        void Treated(Inside o)
        {
            var t = TreatOf(o.B); if (t == null || !Rooms.Tabled(o.P)) return; long now = Construction.Clock(); if (t.Over(now)) return; int gone = t.Gone(now);
            if (otJob != null && (!Forge.Beside || otJob.Done)) { Hands.Need(otJob); otJob = null; if (otNext != null) { if (otLoaf == null) otLoaf = new Mesh { name = "Treat on its board" }; otNext.Into(otLoaf); if (otPiece == null) otPiece = new Mesh { name = "Piece of the treat" }; otBit.Into(otPiece); otKey = otNextKey; otGone = otNextGone; otNext = otBit = null; } }
            if (otJob == null && (otKey != o.B.Loaf || otGone != gone)) { var b = t.Bread; int jam = t.Jam, comb = t.Honey; otNextKey = o.B.Loaf; otNextGone = gone; otJob = Hands.Begin("a treat", () => { otBit = Forged("Piece of the treat", m => { if (comb >= 0) Herds.Gbpiece(m, comb); else if (b == null) Herds.Jtpiece(m, jam); else Herds.Otpiece(m, b); }); otNext = Forged("Treat on its board", m => { if (comb >= 0) Herds.Gbplate(m, comb, gone); else if (b == null) Herds.Jtplate(m, jam, gone); else Herds.Otloaf(m, b, gone); }); }); if (!Forge.Beside) { Treated(o); return; } }
            if (otKey != o.B.Loaf) return; var p = Rooms.Treatplace(o.P); Draws.One(otLoaf, o.At * Matrix4x4.Translate(LandView.ToWorld(p[0], p[1], p[2])), o.Things, 0, null, 0, null, ShadowCastingMode.On, true); if (t.Sweet || t.Golden) { otJar ??= new Jarglass(); otJar.Draw(o.At * Matrix4x4.TRS(LandView.ToWorld(p[0] + Herds.JTJARU, p[1], p[2] + Herds.JTJARW), Quaternion.identity, Vector3.one * (float)Herds.JTGLASS)); } long age = now - t.Since; if (age < 90 && gone < Treatloaf.PIECES) Steams(o, p[0] - (t.Sweet || t.Golden ? .030 : 0), p[1] + .038, p[2], Time.time, Mathf.Clamp01((90 - age) / 30f));
        }
        // a little steam over warm bread
        void Steams(Inside o, double u, double y, double w, float time, float much)
        {
            if (Draws.Puffs == null) return; for (int k = 0; k < 7; k++) { float t = Mathf.Repeat(time * .42f + k / 7f, 1); var s = o.At.MultiplyPoint3x4(LandView.ToWorld(u + .050 * (Unrest(k, 71) - .5) + .010 * t * Mathf.Sin(k * 2.3f + time), y + .15 * t, w + .050 * (Unrest(k, 72) - .5))); Draws.Puffs.Soft(s.x, s.y, -s.z, .008f + .020f * t, t, new Color(.97f, .97f, .98f), .26f * much * Mathf.Min(1, t * 6) * (1 - t), 7200 + k); }
        }
        // the piece in both hands; at: who eats
        public void Piece(Matrix4x4 at, double drop, Grips.At hand) { if (otPiece == null || otKey == null) return; var o = Opened != null ? InsideOf(Opened) : null; if (o == null) return; Draws.One(otPiece, at * Matrix4x4.TRS(LandView.ToWorld(0, hand.Y - drop + .004, hand.Z + .008), Quaternion.AngleAxis(-14, Vector3.right), Vector3.one * .92f), o.Things, 0, null, 0, null, ShadowCastingMode.On, true); }
        Jarglass otJar; void Untreat() { otJar?.Destroy(); otJar = null; if (otJob != null) Hands.Need(otJob); otJob = null; if (otLoaf != null) Destroy(otLoaf); if (otPiece != null) Destroy(otPiece); otLoaf = otPiece = null; otKey = null; otGone = -1; otNext = otBit = null; }
    }

    public sealed partial class EarthTool
    {
        // step U1267: one of the jars goes to a table in the village
        void OpenJamtreat(Jamlife life)
        {
            giftTo = Ownbed.Neighbours(View.Sites, b => View.Lives == null ? 0 : View.Lives.Household(b).Count, b => Core.Rooms.Tabled(sites?.RoomOf(b)), life.X, life.Z); giftOpen = giftTo.Count > 0; if (!giftOpen) Toast("Угощать пока некого: нужен дом со столом", false, 3);
        }
        void GiveJam(int kind, Building to)
        {
            int who = View.Lives.Household(to)[0]; to.Loaf = Treatloaf.OfJam(kind, Construction.Clock()); View.Lives.Served(to, Treatloaf.SWEETS[kind]); View.SaveNow(); SoundView.Now?.Sounds.Found(); giftOpen = false; giftTo = null; EndYard(); ClosePlace(); LookIn(to); int at = sites.Loafsight(to); if (at >= 0) Showcase(at); Toast(Folk.Name(who) + ": «" + Treatloaf.Thanks(Jambook.Read(PlayerPrefs.GetString(JAMS, "")).Pans + who) + "»", false, 6);
        }
        // step U1274: the same with a jar of honey
        void OpenHoneytreat(Honeylife life)
        {
            giftTo = Ownbed.Neighbours(View.Sites, b => View.Lives == null ? 0 : View.Lives.Household(b).Count, b => Core.Rooms.Tabled(sites?.RoomOf(b)), life.X, life.Z); giftOpen = giftTo.Count > 0; if (!giftOpen) Toast("Угощать пока некого: нужен дом со столом", false, 3);
        }
        void GiveHoney(int kind, Building to)
        {
            int who = View.Lives.Household(to)[0]; to.Loaf = Treatloaf.OfHoney(kind, Construction.Clock()); View.Lives.Served(to, Treatloaf.HONEYED[kind]); View.SaveNow(); SoundView.Now?.Sounds.Found(); giftOpen = false; giftTo = null; EndYard(); ClosePlace(); LookIn(to); int at = sites.Loafsight(to); if (at >= 0) Showcase(at); Toast(Folk.Name(who) + ": «" + Treatloaf.Thanked(Honeybook.Read(PlayerPrefs.GetString(HONEY, "")).Jars + who) + "»", false, 6);
        }
        // from the baker's table to a table in the village
        void OpenTreat(Bakehour h)
        {
            bakeShelf = false; if (!sites.Within(h.At, out var room, out _)) return; giftTo = Ownbed.Neighbours(View.Sites, b => View.Lives == null ? 0 : View.Lives.Household(b).Count, b => Core.Rooms.Tabled(sites.RoomOf(b)), h.At.I + 1, h.At.J + 1); giftOpen = giftTo.Count > 0; if (!giftOpen) Toast("Угощать пока некого: нужен дом со столом", false, 3);
        }
        void GiveLoaf(Bakehour h, Building to)
        {
            var bread = h.Now; if (bread == null || h.St != Bakehour.Stage.Done) return; int who = View.Lives.Household(to)[0]; to.Loaf = Treatloaf.Of(bread, Construction.Clock()); View.Lives.Served(to, bread); KeepLoaves(); View.SaveNow(); SoundView.Now?.Sounds.Found(); giftOpen = false; giftTo = null; CloseBake(); LookIn(to); int at = sites.Loafsight(to); if (at >= 0) Showcase(at); Toast(Folk.Name(who) + ": «" + Treatloaf.Thanks(bread, View.Bakehour.Ever + who) + "»", false, 6);
        }
    }
}
