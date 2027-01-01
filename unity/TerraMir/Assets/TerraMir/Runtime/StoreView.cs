// Step U1247 (Core/Storeroom, Core/Storemen): what moves in the store that is looked into: the goods on the shelves, in people's arms and on the pallet, the bars on the board, the quill and the slate, the apples, the mouse with its
// crumb; what the card says of each good, and a row of signs with the numbers that lead to them.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed partial class SiteView
    {
        // logs, boards (of each wood), stones, food, chairs (three stains), a stool, rolls of cloth; then what there is one of
        const int DEPOTLOG = 4, DEPOTBOARD = DEPOTLOG + Herds.LOGKINDS, DEPOTSTONE = DEPOTBOARD + Herds.LOGKINDS, DEPOTFOOD = DEPOTSTONE + Herds.STONEKINDS, DEPOTCHAIR = DEPOTFOOD + Herds.FOODKINDS, DEPOTROLL = DEPOTCHAIR + 4, DEPOTSOLE = DEPOTROLL + Herds.ROLLDYES;
        static void Depotforms(System.Func<string, System.Action<Sculpt>, Sheet> make, List<Sheet> made)
        {
            made.Add(make("Chalk", Herds.Storebar)); made.Add(make("Quill", Herds.Storequill)); made.Add(make("Slate", Herds.Storeslate)); made.Add(make("Crumb", Herds.Storecrumb));
            for (int k = 0; k < Herds.LOGKINDS; k++) { int kind = k; made.Add(make("Log", m => Herds.Sawlog(m, kind))); } for (int k = 0; k < Herds.LOGKINDS; k++) { int kind = k; made.Add(make("Board", m => Herds.Sawnboard(m, kind))); } for (int k = 0; k < Herds.STONEKINDS; k++) { int kind = k; made.Add(make("Stone", m => Herds.Storestone(m, kind))); }
            for (int k = 0; k < Herds.FOODKINDS; k++) { int kind = k; made.Add(make("Crate of food", m => Herds.Storecrate(m, kind))); } for (int k = 0; k < 3; k++) { int kind = k; made.Add(make("Chair", m => Herds.Storechair(m, kind))); } made.Add(make("Stool", Herds.Storestool)); for (int k = 0; k < Herds.ROLLDYES; k++) { int kind = k; made.Add(make("Roll of cloth", m => Herds.Storeroll(m, kind))); }
            made.Add(make("Red apple", m => Herds.Storeapple(m, true))); made.Add(make("Green apple", m => Herds.Storeapple(m, false))); made.Add(make("Mouse", Herds.Storemouse));
        }
        static int Depotmesh(int kind, int slot)
        {
            switch (kind) { case Rooms.WOOD: return DEPOTLOG + (slot * 2 + slot / 4) % Herds.LOGKINDS; case Rooms.STONE: return DEPOTSTONE + (slot * 2 + slot / 4) % Herds.STONEKINDS; case Rooms.FOOD: return DEPOTFOOD + slot % Herds.FOODKINDS; case Rooms.PLANKS: return DEPOTBOARD + slot / 2 % 2 * 2; case Rooms.FURN: return slot < 3 ? DEPOTCHAIR + slot : DEPOTCHAIR + 3; default: return DEPOTROLL + (slot + slot / 4) % Herds.ROLLDYES; }
        }
        void Depots(Inside o)
        {
            var home = View.AtHome != null && View.AtHome.P == o.P ? View.AtHome : null; var c = home?.Depot; if (o.Props == null || c == null) return; Vector3 P(double[] v) => LandView.ToWorld(v[0], v[1], v[2]); const float DEG = Mathf.Rad2Deg; Quaternion Yawed(double a) => Quaternion.AngleAxis(-(float)a * DEG, Vector3.up); Quaternion Tipped(double a) => Quaternion.AngleAxis(-(float)a * DEG, Vector3.right);
            void Lay(int prop, Matrix4x4 at, bool casts = true) => Draws.One(o.Props[prop], o.At * at, o.Things, 0, null, 0, null, casts ? ShadowCastingMode.On : ShadowCastingMode.Off, true);
            foreach (var b in c.Goods) { float size = Mathf.Max(.03f, (float)b.Size) * (b.Dye == Rooms.WOOD ? (float)Rooms.STACKLOG : b.Dye == Rooms.PLANKS ? (float)Rooms.STACKBOARD : 1); Lay(Depotmesh(b.Dye, b.Slot), Matrix4x4.TRS(P(new[] { b.U, b.Y, b.W }), b.Dye == Rooms.PLANKS ? Yawed(b.Rot) * Quaternion.AngleAxis(90, Vector3.right) : Yawed(b.Rot), Vector3.one * size)); }
            // the bars run from the sign to the right as one sees the board: on the left wall that is to the back
            for (int k = 0; k < Rooms.GOODS; k++) { float part = (float)c.Bars[k]; if (part > .012f) Lay(0, Matrix4x4.TRS(P(Herds.Barfoot(o.P, k)), Quaternion.AngleAxis(-90, Vector3.up), new Vector3(part * (float)Herds.BARLONG, 1, 1)), false); }
            Lay(1, Matrix4x4.TRS(P(c.Quill.At), Yawed(c.Quill.Yaw) * Tipped(c.Quill.Pitch), Vector3.one)); Lay(2, Matrix4x4.TRS(P(c.Slate.At), Yawed(c.Slate.Yaw) * Tipped(c.Slate.Pitch), Vector3.one * .86f)); Lay(3, Matrix4x4.Translate(P(new[] { Rooms.CRUMBAT[0], .0004, Rooms.CRUMBAT[1] })), false);
            for (int k = 0; k < HouseLife.APPLES; k++) { var at = HouseLife.Applespot(c, k); Lay(DEPOTSOLE + (HouseLife.Redapple(k) ? 0 : 1), Matrix4x4.TRS(P(new[] { at[0], at[1] - .0135, at[2] }), Yawed(k * 1.7), Vector3.one), false); }
            if (c.Mouse > .01) { var at = HouseLife.Mousespot(c); float now = (float)home.Clock, run = c.Mousedoes == 2 || c.Mousedoes == 4 ? Mathf.Abs(Mathf.Sin(now * 26)) * .0022f : 0, nods = c.Nibbles ? Mathf.Sin(now * 19) * 3.5f : c.Mousedoes == 1 ? Mathf.Sin(now * 9) * 4 : 0; Lay(DEPOTSOLE + 2, Matrix4x4.TRS(P(at) + Vector3.up * run, Yawed((1 - c.Mouseway) * .5 * System.Math.PI) * Quaternion.AngleAxis(-nods, Vector3.right), Vector3.one)); }
        }

        // the numbers that the store shows: once a second what the settlement has
        float depotNext; static readonly string[] DEPOTRES = { "wood", "stone", "food", "planks", "furn", "cloth" };
        internal List<Supply> Stored { get; private set; }
        internal void Stock(HouseLife home, bool now = false)
        {
            if (home?.Depot == null || !now && Time.unscaledTime < depotNext) return; depotNext = Time.unscaledTime + 1; Stored = Supplies.Of(View.Sites); var have = new int[Rooms.GOODS]; var part = new double[Rooms.GOODS]; for (int k = 0; k < Rooms.GOODS; k++) if (Stored.Find(s => s.Res == DEPOTRES[k]) is Supply s1) { have[k] = s1.Have; part[k] = s1.Part; } home.Stocked(have, part);
        }
        internal Supply Good(int kind) => Stored?.Find(s => s.Res == DEPOTRES[kind]);
        internal static string Goodsign(int kind) => DEPOTRES[kind];

        public static readonly string[] DEPOTNAMES = { "Дерево", "Камень", "Еда", "Доски", "Мебель", "Ткань", "Доска учёта" };
        public string Depoted(int at)
        {
            if (at < Rooms.GOODS) { var s = Good(at); return s == null ? "" : s.Have + " из " + s.Cap + ", " + s.Line; } Supply most = null, least = null; for (int k = 0; k < Rooms.GOODS; k++) { var s = Good(k); if (s == null) continue; if (most == null || s.Part > most.Part) most = s; if (least == null || s.Part < least.Part) least = s; }
            return most == null || most.Part <= least.Part ? "Длина полоски показывает, сколько места занято" : "Полнее всего: " + most.Name.ToLowerInvariant() + ". Меньше всего: " + least.Name.ToLowerInvariant();
        }
    }

    public sealed partial class EarthTool
    {
        // a sign and a number for each good over the card: a touch leads to its shelf
        void Depotchips(float left, float right, float low, float u)
        {
            float gap = 5 * u, high = 36 * u, wide = Mathf.Min(78 * u, (right - left - (Core.Rooms.GOODS - 1) * gap) / Core.Rooms.GOODS); for (int k = 0; k < Core.Rooms.GOODS; k++) { var s = sites.Good(k); if (s == null) return; if (Key(new Rect(left + k * (wide + gap), low - high, wide, high), SiteView.Goodsign(k), Num(s.Have), showcase == k)) { Showcase(showcase == k ? -1 : k); return; } }
        }
    }
}
