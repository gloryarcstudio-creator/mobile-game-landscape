// Step U826: the game's own letters (Resources/TerraMir/Fonts). A sign that is not in them would be taken from the phone's font, or be an empty box: every sign of the game's texts has to be there.
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace TerraMir.Tests
{
    public class LetteringTests
    {
        static string Root => Path.Combine(Application.dataPath, "TerraMir");

        // the signs of a font: its table `cmap`, format 4, and its line's height in parts of the letter
        static HashSet<int> Signs(string name, out float line)
        {
            var b = File.ReadAllBytes(Path.Combine(Root, "Resources/TerraMir/Fonts/" + name + ".ttf")); int U(int at) => b[at] << 8 | b[at + 1]; int S(int at) => (short)U(at); int L(int at) => U(at) << 16 | U(at + 2);
            var at = new Dictionary<string, int>(); for (int k = 0; k < U(4); k++) at[System.Text.Encoding.ASCII.GetString(b, 12 + k * 16, 4)] = L(20 + k * 16);
            line = (S(at["hhea"] + 4) - S(at["hhea"] + 6) + S(at["hhea"] + 8)) / (float)U(at["head"] + 18);
            var all = new HashSet<int>();
            for (int k = 0; k < U(at["cmap"] + 2); k++)
            {
                int s = at["cmap"] + L(at["cmap"] + 8 + k * 8); if (U(s) != 4) continue;
                int twice = U(s + 6); for (int q = 0; q < twice; q += 2) for (int c = U(s + 16 + twice + q), end = U(s + 14 + q); c <= end && c < 0xffff; c++) all.Add(c);
            }
            return all;
        }

        // what stands between quotes in the code; comments are left out
        static HashSet<char> Written()
        {
            var signs = new HashSet<char>();
            foreach (string folder in new[] { "Core", "Runtime" }) foreach (string file in Directory.GetFiles(Path.Combine(Root, folder), "*.cs", SearchOption.AllDirectories)) foreach (string row in File.ReadAllLines(file))
            {
                bool inside = false;
                for (int k = 0; k < row.Length; k++)
                {
                    char c = row[k]; if (!inside) { if (c == '/' && k + 1 < row.Length && row[k + 1] == '/') break; if (c == '\'' && k + 2 < row.Length && row[k + 1] == '"') { k += 2; continue; } if (c == '"') inside = true; continue; }
                    if (c == '\\') { k++; continue; } if (c == '"') { inside = false; continue; } if (c >= ' ') signs.Add(c);
                }
            }
            return signs;
        }

        [TestCase("Text")]
        [TestCase("Strong")]
        [TestCase("Title")]
        public void HasEverySignTheGameWrites(string name)
        {
            var signs = Signs(name, out float line); var written = Written(); Assert.Greater(written.Count, 120); string lack = ""; foreach (char c in written) if (!signs.Contains(c)) lack += c + " (" + ((int)c).ToString("x") + ") ";
            Assert.AreEqual("", lack, "add the signs to unity/tools/fonts/make.py"); Assert.AreEqual(1.15f, line, .01f, "the panels are measured for lines of 1.15");
        }

        [Test]
        public void EveryFontIsFound()
        {
            foreach (string name in new[] { "Text", "Strong", "Title" }) Assert.IsNotNull(Resources.Load<Font>("TerraMir/Fonts/" + name), name);
        }
    }
}
