// Step U847: the cells on which the building being placed or moved could stand lie in light squares (Core/Vacancy).
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed partial class SiteView
    {
        Vacancy vacancy; Mesh roomMesh; Material roomMat; int roomMarks = -1; float roomFade, roomNext;

        // kind: null when no place is being chosen; gone: the building being moved
        public void Room(string kind, Building gone, CameraRig rig)
        {
            if (!clads || ghostMat == null) return; if (vacancy == null) { if (kind == null) return; vacancy = new Vacancy(View.Sites); }
            if (kind == null) { vacancy.Look(null, null, 0, 0); roomFade = 0; return; } vacancy.Look(kind, gone, rig.tx, rig.tz);
        }

        void DrawRoom()
        {
            if (vacancy == null || vacancy.Kind == null || vacancy.Count == 0) return;
            if (vacancy.Marks != roomMarks && Time.time >= roomNext) { roomMarks = vacancy.Marks; roomNext = Time.time + .12f; Tiles(); }
            roomFade = Mathf.MoveTowards(roomFade, 1, Time.deltaTime * 2.5f); if (roomMat == null) roomMat = new Material(ghostMat); var c = Lin(0xf4ffc8); c.a = .3f * roomFade; roomMat.SetVector(ColorId, c);
            Draws.One(roomMesh, Matrix4x4.identity, roomMat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        // a square with cut corners in every such cell, a little above the ground as it is drawn
        static readonly float[] TX = { .3f, .42f, .42f, .3f, -.3f, -.42f, -.42f, -.3f }, TZ = { -.42f, -.3f, .3f, .42f, .42f, .3f, -.3f, -.42f };
        void Tiles()
        {
            var land = View.Land; var v = new List<Vector3>(); var t = new List<int>();
            for (int c = 0; c < land.N; c++)
            {
                if (!vacancy.Open(c)) continue; double x = c % land.W + .5, z = c / land.W + .5, y = System.Math.Max(land.Heights[c], 1.6) * LandShape.STEP + .045; int o = v.Count;
                for (int k = 0; k < 8; k++) { double a = x + TX[k], b = z + TZ[k]; v.Add(LandView.ToWorld(a + TerraMath.Wdx(a, b), y, b + TerraMath.Wdz(a, b))); if (k > 1) { t.Add(o); t.Add(o + k - 1); t.Add(o + k); } }
            }
            if (roomMesh == null) { roomMesh = new Mesh { name = "Room" }; roomMesh.MarkDynamic(); } roomMesh.Clear(); roomMesh.SetVertices(v); roomMesh.SetTriangles(t, 0); roomMesh.RecalculateBounds();
        }
    }
}
