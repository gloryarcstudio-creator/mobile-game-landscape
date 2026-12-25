// The buildings of a new game (the hall and the ruins), read from Resources/TerraMir/buildings.bytes, which
// unity/tools/export-world.js writes from the prototype's own meshes (step U6). Each building is one
// flat-shaded, vertex-coloured mesh (matFlat) with its world matrix, all in prototype coordinates.
// Building rules, workers and new buildings come later in stage 3.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace TerraMir.Core
{
    public sealed class BuildingMesh
    {
        public string Type;          // b.t: hall, mill, garden, oldq, obs, light, pavil, tower, manor, fort, lodge, terem, apiary, birdst
        public int I, J;             // corner cell; -1 for the pieces of the harbour
        public bool Ruin;
        public bool VisibleAtStart;  // the prototype's mesh.visible in a new game
        public float[] Matrix;       // 16, column-major (three.js matrixWorld)
        public float[] Pos, Col;     // 3 per vertex, every three vertices one triangle (three.js winding)

        public int N => Pos.Length / 3;

        // the vertex k moved by the world matrix, in prototype coordinates
        public void World(int k, out double x, out double y, out double z)
        {
            double px = Pos[k * 3], py = Pos[k * 3 + 1], pz = Pos[k * 3 + 2];
            var m = Matrix;
            x = m[0] * px + m[4] * py + m[8] * pz + m[12];
            y = m[1] * px + m[5] * py + m[9] * pz + m[13];
            z = m[2] * px + m[6] * py + m[10] * pz + m[14];
        }

        // addBuildingMesh: a building on a land 1..8 that is not open yet is not drawn
        public static bool Shown(LandShape land, Lands lands, BuildingMesh b)
        {
            if (b.I < 0) return b.VisibleAtStart;   // a harbour piece: shown as in the prototype's new game
            int lk = land.Region[land.Idx(b.I, b.J)];
            return lk == 0 || lands.LandOpen(lk);
        }

        public static List<BuildingMesh> Read(byte[] data)
        {
            var list = new List<BuildingMesh>();
            using (var r = new BinaryReader(new MemoryStream(data)))
            {
                if (Encoding.ASCII.GetString(r.ReadBytes(4)) != "TMB1") throw new InvalidDataException("buildings.bytes: not TMB1");
                int count = r.ReadInt32();
                for (int q = 0; q < count; q++)
                {
                    var b = new BuildingMesh();
                    b.Type = Encoding.UTF8.GetString(r.ReadBytes(r.ReadInt32()));
                    b.I = r.ReadInt32(); b.J = r.ReadInt32(); b.Ruin = r.ReadInt32() != 0; b.VisibleAtStart = r.ReadInt32() != 0;
                    b.Matrix = Floats(r, 16);
                    int n = r.ReadInt32();
                    b.Pos = Floats(r, n * 3); b.Col = Floats(r, n * 3);
                    list.Add(b);
                }
            }
            return list;
        }

        static float[] Floats(BinaryReader r, int n)
        {
            var a = new float[n]; var raw = r.ReadBytes(n * 4); if (raw.Length != n * 4) throw new EndOfStreamException();
            if (BitConverter.IsLittleEndian) Buffer.BlockCopy(raw, 0, a, 0, raw.Length); else for (int k = 0; k < n; k++) a[k] = BitConverter.ToSingle(new[] { raw[k * 4 + 3], raw[k * 4 + 2], raw[k * 4 + 1], raw[k * 4] }, 0);
            return a;
        }
    }
}
