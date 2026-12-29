// Trees, bushes, boulders and the old orchard on the map: which mesh each object cell uses and where exactly it
// stands, a port of refreshObjects() and placeInst() from the prototype (step U5).
// The meshes themselves are exported from the prototype into Resources/TerraMir/meshes.bytes (see MeshSet).
// Objects that are decorations (obj >= 10), the stone arch and fruit trees come later.
using System;
using System.Collections.Generic;
using static TerraMir.Core.TerraMath;

namespace TerraMir.Core
{
    public static class Flora
    {
        // obj[] values in the prototype
        public const int T_TREE = 1, T_BOULDER = 2, T_ORCHARD = 3, T_ARCH = 4, T_BUSH = 5, T_BUSH_EMPTY = 6, T_FRUIT = 7;

        // Mesh names in meshes.bytes, in the order the view draws them.
        public static readonly string[] Kinds = { "meadow", "birch", "fir", "snow", "rock", "sand", "jungle", "blossom", "boulder", "bush", "bushEmpty", "winterBush", "snowBoulder" };

        public struct Inst
        {
            public double X, Y, Z;   // prototype coordinates
            public double Rot;       // turn around y, radians (three.js rotation.y)
            public double Scale;
            public int Cell;
            public double A, B;      // how much it rises along x and z: a heap of stones on a slope (step U1108, Core/Scree)
        }

        // The tree kind of cell c: bayRegion of the cell's corner, and in meadows a third are birches,
        // among rocks a third are firs.
        public static string TreeZone(int c, int w, int art = 0)
        {
            int i = c % w, j = c / w;
            string region = LandSurface.BayRegion(i, j, art);
            double r = Hash(i + 74, j + 12);
            return region == "meadow" && r < .34 ? "birch" : region == "rock" && r < .33 ? "fir" : region;
        }

        static string StoneKind(LandShape land, int cell)
        {
            string zone=LandSurface.BayRegion(cell%land.W,cell/land.W,land.ArtRevision);
            if (land.ArtRevision>=445 && zone=="snow") return "snowBoulder";
            return land.ArtRevision>=449 && zone=="rock" && cell/land.W>30 ? "graniteBoulder" : "boulder";
        }

        // placeInst(mesh,k,c,scaleMul): a little off the cell centre, turned and sized by hashes of the cell.
        public static Inst Place(LandShape land, int c, double scaleMul)
        {
            int i = c % land.W, j = c / land.W;
            double r1 = Hash(i * 1.7 + 2, j * 2.3 + 5), r2 = Hash(i * 3.1 + 7, j * 1.3 + 1), r3 = Hash(i + 13, j + 29);
            double x = land.StandX(i, j, r1), z = land.StandZ(i, j, r2);
            var at = new Inst { X = x + Wdx(x, z), Y = land.SampleY(x, z) - .012, Z = z + Wdz(x, z), Rot = r3 * 6.28, Scale = (.85 + r3 * .4) * scaleMul, Cell = c };
            return land.Scree != null && land.Obj[c] == T_BOULDER ? Lying(land, at, .85 + r3 * .4) : at;
        }
        // step U1108: a boulder lies on its slope with all its stones; one that shrinks away stays as it lay
        static Inst Lying(LandShape land, Inst at, double whole)
        {
            var s = land.Scree.Lying(at.Cell, new Scree.Stone { Kind = StoneKind(land, at.Cell), X = at.X, Y = at.Y, Z = at.Z, Rot = at.Rot, Size = whole }); at.X = s.X; at.Y = s.Y; at.Z = s.Z; at.Rot = s.Rot; at.A = s.A; at.B = s.B; return at;
        }

        // step U874: where that stands, on the drawn map: trees, bushes and stones stand a little beside the middle of their cell, everything else in it. The ring of a touch lies there
        public static (double X, double Z) Foot(LandShape land, int c)
        {
            double x = c % land.W + .5, z = c / land.W + .5; int k = land.Obj[c]; if (land.ArtRevision >= 455 && (k == T_TREE || Orchard.Old(k) || k == T_BOULDER || k == T_BUSH || k == T_BUSH_EMPTY)) { var at = Place(land, c, 1); return (at.X, at.Z); }
            return (x + Wdx(x, z), z + Wdz(x, z));
        }

        // refreshObjects(): every tree, bush, boulder and orchard tree, in cell order, by mesh name.
        // Trees on the far lands 5..8 stay hidden while their land is closed (version 411).
        // Objects that were just cleared shrink away (dying): a tree keeps the look of its own zone here, where the
        // prototype briefly drew every one as a meadow tree; a bush shrinks as an emptied bush, as in the prototype.
        // growS: how grown each tree is (a sapling that lumberjacks replanted starts at .12); null means all grown.
        public static Dictionary<string, List<Inst>> Build(LandShape land, Lands lands, IList<Folk.Dying> dying = null, float[] growS = null)
        {
            var o = new Dictionary<string, List<Inst>>();
            foreach (var k in Kinds) o[k] = new List<Inst>();
            if (land.ArtRevision>=449) o["graniteBoulder"]=new List<Inst>(); if (Orchard.Bears(land)) { o[Orchard.RIPE] = new List<Inst>(); foreach (var k in LandBushes.Kinds) o[k] = new List<Inst>(); }   // steps U937, U963, U1001
            for (int c = 0; c < land.N; c++)
            {
                int k = land.Obj[c];
                if (k == T_TREE)
                {
                    int reg = land.Region[c];
                    if (land.ArtRevision >= 445 ? lands.Hidden(c) : reg > 4 && !lands.LandOpen(reg)) continue;   // the v540 world: trees on the far lands 5..8 wait for their land
                    o[TreeZone(c, land.W, land.ArtRevision)].Add(Place(land, c, (growS != null ? growS[c] : 1) * land.Young(c)));   // placeInst(treeMesh, t, c, growS[c])
                }
                else if (k == T_ORCHARD) o["blossom"].Add(Place(land, c, 1.05));
                else if (k == T_FRUIT && Orchard.Bears(land)) o[Orchard.RIPE].Add(Place(land, c, 1.05));
                else if (k == T_BOULDER) o[StoneKind(land,c)].Add(Place(land, c, 1));
                else if (k == T_BUSH) o[LandBushes.At(land, c, true) is string own ? own : land.ArtRevision >= 445 && LandSurface.BayRegion(c % land.W, c / land.W, land.ArtRevision) == "snow" ? "winterBush" : "bush"].Add(Place(land, c, 1.15));
                else if (k == T_BUSH_EMPTY) o[Picked(land, c)].Add(Place(land, c, 1.15));
            }
            if (dying != null)
                foreach (var d in dying) o[Falling(land, d, out var at)].Add(at);
            return o;
        }

        // what was just cleared, shrinking away: its mesh and where it stands
        public static string Falling(LandShape land, Folk.Dying d, out Inst at)
        {
            double sc = Math.Max(.001, 1 - d.T);
            if (d.Type == T_TREE) { at = Place(land, d.C, sc * land.Young(d.C)); return TreeZone(d.C, land.W, land.ArtRevision); }
            if (d.Type == T_BOULDER) { at = Place(land, d.C, sc); if (land.Scree != null && land.Obj[d.C] != T_BOULDER) at = Lying(land, at, at.Scale / sc); return land.ArtRevision>=449 ? StoneKind(land,d.C) : "boulder"; }
            at = Place(land, d.C, sc * 1.15); return Picked(land, d.C);
        }
        // a bush without its berries: that of its land (step U963)
        static string Picked(LandShape land, int c) => LandBushes.At(land, c, false) ?? BerryBush.BARE;
        public static Inst Sapling(LandShape land, int c, float grown) => Place(land, c, grown * land.Young(c));   // step U832: a tree of this size
    }

    // meshes.bytes, written by unity/tools/export-world.js (tools/models.js) from the prototype's own geometry
    [Serializable]
    public class MeshSet
    {
        public int version;
        public MeshData[] meshes;

        // step U863: numbers as they are; as text they took a second and more to read
        public static MeshSet Read(byte[] data)
        {
            int at = 0; void Need(int n) { if (n < 0 || at + (long)n > data.Length) throw new System.IO.InvalidDataException("models: cut short"); }
            int Int() { Need(4); int v = data[at] | data[at + 1] << 8 | data[at + 2] << 16 | data[at + 3] << 24; at += 4; return v; }
            void Into(Array a, int n) { Need(n * 4); if (!BitConverter.IsLittleEndian) throw new PlatformNotSupportedException(); Buffer.BlockCopy(data, at, a, 0, n * 4); at += n * 4; }
            float[] Floats() { int n = Int(); Need(n); var a = new float[n]; Into(a, n); return a; }
            Need(4); if (data[0] != 'T' || data[1] != 'M' || data[2] != 'M' || data[3] != '1') throw new System.IO.InvalidDataException("models: not TMM1"); at = 4;
            var s = new MeshSet { version = Int() }; int count = Int(); Need(count); s.meshes = new MeshData[count];
            for (int k = 0; k < count; k++)
            {
                int l = Int(); Need(l); var m = s.meshes[k] = new MeshData { name = System.Text.Encoding.UTF8.GetString(data, at, l) }; at += l; m.n = Int(); m.count = Int(); m.pos = Floats(); m.nor = Floats(); m.col = Floats(); m.twig = Floats(); m.own = Floats(); m.first = Floats();
                l = Int(); Need(l); m.idx = new int[l]; Into(m.idx, l);
            }
            return s;
        }
    }

    [Serializable]
    public class MeshData
    {
        public string name;
        public int n;                  // vertices
        public float[] pos, nor, col;  // 3 per vertex, prototype coordinates, linear colours
        public float[] twig;           // twig118: u, v, and 1 on the leafy sprig cards
        public float[] own;           // step U819: 1 where a corner keeps its colour whatever the colour of its instance is (the figures)
        public int[] idx;              // triangles, three.js winding
        public int count;              // instances in the prototype's new game
        public float[] first;          // the first (up to 12) instance matrices, 16 numbers each, column-major
    }
}
