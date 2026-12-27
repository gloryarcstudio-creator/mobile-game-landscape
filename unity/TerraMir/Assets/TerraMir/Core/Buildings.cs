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
        // 3 per vertex, every three vertices one triangle (three.js winding). Read when they are first asked for, by any thread (step U876)
        public float[] Pos { get { if (pos == null && raw != null) Numbers(); return pos; } set => pos = value; }
        public float[] Col { get { if (col == null && raw != null) Numbers(); return col; } set => col = value; }
        float[] pos, col; byte[] raw; int from, many, packed;                 // packed: so many bytes hold them, 0: they lie there as they are
        [ThreadStatic] static Inflate inflate;
        void Numbers()
        {
            var data = raw; int at = from; if (packed > 0) { data = new byte[many * 24]; (inflate ??= new Inflate()).Into(raw, from, packed, data); at = 0; } var p = Floats(data, at, many * 3); col = Floats(data, at + many * 12, many * 3); pos = p;
        }
        // where it stands as it was drawn: the lowest corner of its box and the highest, three numbers each; null: nobody has counted (only packed models know)
        public float[] Box;

        public int N => raw != null ? many : Pos.Length / 3;
        // the numbers are not needed any more; they can be read again
        // step U999: the same model under another name
        public BuildingMesh As(string type) { var b = (BuildingMesh)MemberwiseClone(); b.Type = type; return b; }
        public void Rest() { if (raw != null) pos = col = null; }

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

        public static List<BuildingMesh> Read(byte[] data) { var list = Heads(data); foreach (var b in list) { b.pos = b.Pos; b.col = b.Col; b.raw = null; } return list; }

        // step U876: what they are called and where they stand; the numbers stay in the data until somebody asks for them. TMB2 (unity/tools/pack.js): each model's numbers are deflated by themselves
        public static List<BuildingMesh> Heads(byte[] data)
        {
            int at = 4; void Room(int n) { if (n < 0 || at + (long)n > data.Length) throw new EndOfStreamException(); } int Int() { Room(4); int x = data[at] | data[at + 1] << 8 | data[at + 2] << 16 | data[at + 3] << 24; at += 4; return x; }
            string kind = data.Length < 8 ? "" : Encoding.ASCII.GetString(data, 0, 4); if (kind != "TMB1" && kind != "TMB2") throw new InvalidDataException("buildings.bytes: not TMB1");
            int count = Int(); var list = new List<BuildingMesh>(Math.Max(0, Math.Min(count, 1 << 16)));
            for (int q = 0; q < count; q++)
            {
                var b = new BuildingMesh(); int name = Int(); Room(name); b.Type = Encoding.UTF8.GetString(data, at, name); at += name; b.I = Int(); b.J = Int(); b.Ruin = Int() != 0; b.VisibleAtStart = Int() != 0;
                Room(64); b.Matrix = Floats(data, at, 16); at += 64; b.many = Int(); b.raw = data;
                if (kind == "TMB2") { Room(24); b.Box = Floats(data, at, 6); at += 24; b.packed = Int(); } int size = kind == "TMB2" ? b.packed : b.many * 24; b.from = at; Room(size); at += size; list.Add(b);
            }
            return list;
        }

        static float[] Floats(byte[] data, int at, int n)
        {
            var a = new float[n]; if (BitConverter.IsLittleEndian) Buffer.BlockCopy(data, at, a, 0, n * 4); else for (int k = 0; k < n; k++, at += 4) a[k] = BitConverter.ToSingle(new[] { data[at + 3], data[at + 2], data[at + 1], data[at] }, 0);
            return a;
        }
    }
}
