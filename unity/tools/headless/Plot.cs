// plot=I0,J0,I1,J1: a map of the land in letters: ~ water, . sand, , low, g golden grass, letters for the trees by what they are drawn as, B a building, R a rock, o anything else
using System; using System.Text; using TerraMir; using TerraMir.Core;
static class Plot
{
    public static void Print(LandShape land, string box)
    {
        var b = Array.ConvertAll(box.Split(','), int.Parse); int gold = 0, trees = 0;
        for (int j = b[1]; j <= b[3]; j++)
        {
            var s = new StringBuilder(j.ToString("000") + " "); for (int i = b[0]; i <= b[2]; i++)
            {
                int c = land.Idx(i, j); bool g = Glades.Golden(land, c) > 0; if (g) gold++; string zone = Flora.TreeZone(c, land.W, land.ArtRevision);
                if (land.Obj[c] == Flora.T_TREE && land.Climate[c] == Dweller.SAND) trees++;
                s.Append(land.Heights[c] < 1 ? '~' : land.Bld[c] != 0 ? 'B' : land.Rock[c] != 0 ? 'R' : land.Obj[c] == Flora.T_TREE ? (zone == Palms.TREE ? (g ? 'A' : 'P') : 'T') : land.Obj[c] != 0 ? 'o' : g ? 'g' : land.Climate[c] == Dweller.SAND ? (land.Heights[c] < 2 ? '.' : land.Heights[c] == 2 ? '-' : '=') : ' ');
            }
            Console.WriteLine(s);
        }
        Console.WriteLine($"golden {gold}, trees of the sands {trees}");
    }
}
static class Sorts { public static void Print(FloraView f) { var k = (System.Collections.IDictionary)typeof(FloraView).GetField("kinds", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(f); foreach (System.Collections.DictionaryEntry e in k) { UnityEngine.Mesh M(string n) => (UnityEngine.Mesh)e.Value.GetType().GetField(n).GetValue(e.Value); int T(UnityEngine.Mesh m) => m == null ? 0 : m.triangles.Length / 3; Console.WriteLine($"SORT {e.Key} {T(M("Mesh"))} {T(M("LowMesh"))}"); } } }
