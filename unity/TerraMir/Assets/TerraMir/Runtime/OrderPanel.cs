// Step U1224 (Core/Orders): «Заказать» and «Тема урока» in a room where somebody works: one row with what can be asked for. What is chosen is kept with the building; those who work there take it up with their next piece.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class EarthTool
    {
        bool orderOpen, orderNew; Building orderOf; Orders.List1 order; int orderSize;
        void ShutOrder() { orderOpen = false; orderOf = null; order = null; if (orderNew) { orderNew = false; View.SaveNow(); } }
        // true: the picture is done for now, because the button was pressed
        bool OrderKeys(Building b, float u, float left, float most, float bottom, float right, float w, float s)
        {
            if (b != orderOf) { bool on = orderOpen; ShutOrder(); orderOf = b; order = b.T == "house" ? null : Orders.Of(sites.RoomOf(b)); orderOpen = on && order != null; orderSize = 0; }
            if (order == null) return false; if (Key(new Rect(right - w, bottom - 2 * s - 8 * u, w, s), order.Glyph, order.Asks, orderOpen)) { orderOpen = !orderOpen; if (!orderOpen && orderNew) { orderNew = false; View.SaveNow(); } return true; } if (!orderOpen) return false;
            JournalStyles(u); Aim(u); var home = View.AtHome; int n = order.Names.Length, now = order.Once ? home?.Ordered ?? 0 : Orders.Get(b.Taste, order), pick = -1; float pad = 10 * u, bw = Mathf.Min(most - left - s - 8 * u, 540 * u), head = 24 * u, row = 40 * u, bh = 2 * pad + head + row, room = bw - 2 * pad, gap = 6 * u;
            var bar = new Rect(left, bottom - bh, bw, bh); drawn.Add(bar); IslandUI.Lay(bar, box); GUI.Label(new Rect(bar.x + pad + 2 * u, bar.y + pad - 3 * u, room, head), order.Title + ": " + order.Now[now], aimName); float y = bar.y + pad + head, first = order.Colours == null ? (room - (n - 1) * gap) / n : 104 * u;
            int size = btn.fontSize; if (orderSize == 0) { orderSize = size; foreach (string word in order.Names) { int was = Lettering.Fit(btnOn, word, first, .7f); orderSize = Mathf.Min(orderSize, btnOn.fontSize); btnOn.fontSize = was; } } btn.fontSize = btnOn.fontSize = orderSize;
            for (int k = 0; k < (order.Colours == null ? n : 1); k++) if (Button(new Rect(bar.x + pad + k * (first + gap), y, first, row), order.Names[k], k == now)) pick = k; btn.fontSize = btnOn.fontSize = size;
            if (order.Colours != null) { int hit = Swatches(new Rect(bar.x + pad + first + 2 * gap, y, room - first - 2 * gap, row), order.Colours, now > 0 ? order.Colours[now - 1] : order.Colours[0], u, now > 0); if (hit >= 0) { pick = 1 + System.Array.IndexOf(order.Colours, hit); SoundView.Now?.Sounds.Tap(); } }
            if (pick < 0 || pick == now) return false; if (order.Once) home?.Order(pick); else { b.Taste = pick; orderNew = true; home?.Order(pick); if (order.Shown) sites.Redress(b); } homeSaysNext = 0; Toast(order.Says[pick], false, 4); return false;
        }
    }
}
