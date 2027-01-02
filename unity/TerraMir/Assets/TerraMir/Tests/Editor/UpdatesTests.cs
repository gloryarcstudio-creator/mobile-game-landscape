// «Что нового» (step U844): what a player sees after an update, and that every row is whole.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class UpdatesTests
    {
        [Test]
        public void OnlyWhatIsNewToThePlayer()
        {
            Assert.AreEqual(844, Updates.Number("U844")); Assert.AreEqual(0, Updates.Number("")); Assert.AreEqual(0, Updates.Number(null)); Assert.AreEqual(1012, Updates.Number("U1012"));
            CollectionAssert.AreEqual(new[] { 844, 843, 842 }, Updates.After(841, true).Where(r => r.Since < 845).Select(r => r.Since)); CollectionAssert.AreEqual(new[] { 843, 842 }, Updates.After(841, false).Where(r => r.Since < 845).Select(r => r.Since), "a computer has nothing that pushes");
            Assert.AreEqual(0, Updates.After(Updates.Rows[0].Since, true).Count); Assert.AreEqual(Updates.Rows.Length, Updates.After(0, true).Count);
            var first = Updates.After(0, true, Updates.MOST); Assert.AreEqual(Updates.MOST, first.Count); Assert.AreEqual(Updates.Rows[0].Name, first[0].Name);
        }

        [Test]
        public void EveryRowIsWhole()
        {
            var signs = new HashSet<string>(Glyphs.Names); var names = new HashSet<string>(); string decor = Resources.Load<TextAsset>("TerraMir/decor").text; int last = int.MaxValue;
            foreach (var r in Updates.Rows)
            {
                Assert.IsTrue(names.Add(r.Name), r.Name); Assert.LessOrEqual(r.Since, last, "the newest first"); last = r.Since; Assert.Less(r.Words.Length, 115, r.Name); StringAssert.EndsWith(".", r.Words); Assert.AreEqual(r.To == Updates.Go.None, r.Act == "", r.Name); Assert.LessOrEqual(r.Act.Length, 9, r.Name);
                string p = r.Pic; Assert.IsTrue(p[0] == '@' ? signs.Contains(p.Substring(1)) : p[0] == '%' ? p.Length == 3 : p.StartsWith("card:") ? int.Parse(p.Substring(5)) < Daycard.ALL.Length : p[0] == '&' ? p[1] - '0' < Mysteries.LIST.Length : Herds.Names.Contains(p) || Construction.Kinds.ContainsKey(p) || Statues.Of(p) >= 0 || Trophies.Of(p) >= 0 || decor.Contains("\"k\":\"" + p + "\""), p);
            }
        }
    }
}
