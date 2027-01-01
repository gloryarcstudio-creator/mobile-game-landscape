using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1152: a shader that Unity cannot make is no failure of a test or of the build: it is quietly replaced by a plain one. The village lost its lit windows and its evening that way for ten versions
    public class ShadersTests
    {
#if UNITY_EDITOR
        [Test]
        public void UnityCanMakeEveryShader()
        {
            var all = Resources.LoadAll<Shader>("TerraMir/Shaders"); Assert.Greater(all.Length, 20); foreach (var s in all) Assert.IsFalse(UnityEditor.ShaderUtil.ShaderHasError(s), s.name + ": " + string.Join("; ", UnityEditor.ShaderUtil.GetShaderMessages(s).Where(m => m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error).Select(m => m.message + " at " + m.line).Take(3)));
        }
#endif
        // Step U1269: a word that the language keeps for itself is no name for a value: Unity's compiler gave up on «long1» with «out of memory while parsing» (the jam jar of step U1265), another compiler took it
        [Test]
        public void NoValueIsNamedLikeAWordOfTheLanguage()
        {
            string dir = Path.Combine(Application.dataPath, "TerraMir/Resources/TerraMir/Shaders"); int seen = 0; var word = new Regex(@"\b(?:(?:long|short|char|byte|signed|unsigned|float|half|fixed|double|int|uint|bool)[1-4](?:x[1-4])?|auto|case|catch|char|class|default|delete|enum|explicit|friend|goto|long|mutable|new|operator|private|protected|public|short|signed|sizeof|template|this|throw|try|typename|union|unsigned|using|virtual|half|fixed|double)\b"); var names = new Regex(@"\b(?:float|half|fixed|int|uint|bool)[1-4]?(?:x[1-4])?\s+((?:[^;(){}]|\((?:[^()]|\((?:[^()]|\([^()]*\))*\))*\))*);");
            foreach (string file in Directory.GetFiles(dir).Where(f => f.EndsWith(".shader") || f.EndsWith(".cginc"))) { string s = Regex.Replace(File.ReadAllText(file), @"//[^\n]*", ""); foreach (Match m in names.Matches(s)) { string flat = m.Groups[1].Value; while (Regex.IsMatch(flat, @"\([^()]*\)")) flat = Regex.Replace(flat, @"\([^()]*\)", ""); foreach (string one in flat.Split(',')) { string name = Regex.Match(one.Trim(), @"^\w*").Value; seen++; Assert.IsFalse(word.Match(name) is { Success: true } hit && hit.Value == name, Path.GetFileName(file) + ": " + name); } } }
            Assert.Greater(seen, 300);
        }

        // What goes from a corner to a point travels in ten parcels at most (shader model 3.0), each name of the Input is one, two of textures' places share one, and Unity needs four for its own light, shadow and fog
        // (three when there are no light maps)
        [Test]
        public void NoSurfaceSendsMoreThanTenParcels()
        {
            string dir = Path.Combine(Application.dataPath, "TerraMir/Resources/TerraMir/Shaders"); int seen = 0; foreach (string file in Directory.GetFiles(dir, "*.shader"))
            {
                string s = File.ReadAllText(file); var how = Regex.Match(s, @"#pragma surface ([^\n]*)"); var input = Regex.Match(s, @"struct Input\s*\{([^}]*)\}"); if (!how.Success || !input.Success) continue; seen++; var model = Regex.Match(s, @"#pragma target ([\d.]+)"); int most = model.Success && model.Groups[1].Value == "3.0" ? 10 : 15, places = 0, names = 0;
                foreach (string part in Regex.Replace(input.Groups[1].Value, @"//[^\n]*", "").Split(';').Select(p => p.Trim()).Where(p => p != "" && !p.Contains("COLOR"))) foreach (string name in part.Substring(part.IndexOf(' ') + 1).Split(',')) if (name.Trim().StartsWith("uv")) places++; else names++;
                int own = how.Groups[1].Value.Contains("nolightmap") ? 3 : 4; Assert.LessOrEqual((places + 1) / 2 + names + own, most, Path.GetFileName(file) + ": pack what the corners tell into fewer names");
            }
            Assert.Greater(seen, 15);
        }
    }
}
