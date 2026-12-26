// Step U894: moves the residents before the scenes of HenView look where they are; FolkView draws them after. The scenes put hats, baskets, pails and tools where the resident is (Folk.Drawn): moved after them,
// whoever walked was a frame ahead of the hat, which showed on a walk close beside.
using UnityEngine;

namespace TerraMir
{
    [DefaultExecutionOrder(-1)]
    public sealed class FolkMoves : MonoBehaviour
    {
        public LandView View;
        void Update() { if (View == null || View.Folk == null) return; View.Folk.Update(Mathf.Min(Time.deltaTime, .05f), Time.time); View.Groundwork?.Update(Time.deltaTime); }
    }
}
