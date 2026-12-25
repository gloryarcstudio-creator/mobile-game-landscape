// The models of the animals are packed (step U876, unity/tools/pack.js) and unpacked by the game itself (Core/Inflate) when they are first seen (Core/Buildings: Heads).
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class InflateTests
    {
        static byte[] Deflate(byte[] of, System.IO.Compression.CompressionLevel how) { using (var to = new MemoryStream()) { using (var d = new DeflateStream(to, how, true)) d.Write(of, 0, of.Length); return to.ToArray(); } }
        static byte[] Some(System.Random dice, int n, int kinds) { var a = new byte[n]; for (int k = 0; k < n; k++) a[k] = k > 40 && dice.Next(3) > 0 ? a[k - 1 - dice.Next(40)] : (byte)dice.Next(kinds); return a; }

        [Test]
        public void WhatWasPackedComesOutAgain()
        {
            var dice = new System.Random(7); var it = new Inflate(); foreach (int n in new[] { 0, 1, 2, 7, 300, 5000, 70000, 200000 }) foreach (int kinds in new[] { 1, 4, 60, 256 }) foreach (var how in new[] { System.IO.Compression.CompressionLevel.NoCompression, System.IO.Compression.CompressionLevel.Fastest, System.IO.Compression.CompressionLevel.Optimal })
            {
                var of = Some(dice, n, kinds); var packed = Deflate(of, how); if (n == 0 && packed.Length == 0) continue; var to = new byte[n]; var file = new byte[packed.Length + 9]; packed.CopyTo(file, 5); it.Into(file, 5, packed.Length, to); CollectionAssert.AreEqual(of, to, n + " bytes, " + kinds + ", " + how);
            }
            // the fixed codes, by hand: «abc» once and again from three back (RFC 1951)
            var by = new List<bool>(); void Low(int x, int bits) { for (int k = 0; k < bits; k++) by.Add((x >> k & 1) == 1); } void Code(int x, int bits) { for (int k = bits - 1; k >= 0; k--) by.Add((x >> k & 1) == 1); }
            Low(1, 1); Low(1, 2); foreach (char c in "abc") Code(0x30 + c, 8); Code(6 - 3 + 1, 7); Code(2, 5); Code(0, 7); var bytes = new byte[(by.Count + 7) / 8]; for (int k = 0; k < by.Count; k++) if (by[k]) bytes[k / 8] |= (byte)(1 << k % 8);
            var out9 = new byte[9]; it.Into(bytes, 0, bytes.Length, out9); Assert.AreEqual("abcabcabc", Encoding.ASCII.GetString(out9));
        }

        [Test]
        public void DamagedDataAreSaidToBe()
        {
            var dice = new System.Random(3); var it = new Inflate(); var of = Some(dice, 3000, 40); var packed = Deflate(of, System.IO.Compression.CompressionLevel.Optimal); void Fails(byte[] data, int n, int to) => Assert.Throws<InvalidDataException>(() => it.Into(data, 0, n, new byte[to]));
            Fails(packed, packed.Length - 9, of.Length); Fails(packed, packed.Length, of.Length - 1); Fails(packed, packed.Length, of.Length + 1); Fails(new byte[] { 7 }, 1, 4); Fails(new byte[0], 0, 0);
            for (int k = 0; k < 200; k++) { var worse = (byte[])packed.Clone(); worse[dice.Next(worse.Length)] ^= (byte)(1 << dice.Next(8)); try { it.Into(worse, 0, worse.Length, new byte[of.Length]); } catch (InvalidDataException) { } }      // nothing else is thrown, and it ends
            var again = new byte[of.Length]; it.Into(packed, 0, packed.Length, again); CollectionAssert.AreEqual(of, again, "and it goes on as before");
        }

        [Test]
        public void AModelIsReadWhenItIsAskedFor()
        {
            byte[] Of(bool pack)
            {
                var d = new System.Random(5); using (var s = new MemoryStream()) using (var w = new BinaryWriter(s))
                {
                    w.Write(Encoding.ASCII.GetBytes(pack ? "TMB2" : "TMB1")); w.Write(3); for (int q = 0; q < 3; q++)
                    {
                        var name = Encoding.UTF8.GetBytes("ёж" + q); w.Write(name.Length); w.Write(name); w.Write(q); w.Write(-1); w.Write(q == 1 ? 1 : 0); w.Write(1); for (int k = 0; k < 16; k++) w.Write(k % 5 == 0 ? 1f : 0f); int n = q * 6; w.Write(n); var all = new byte[n * 24]; for (int k = 0; k < n * 6; k++) BitConverter.GetBytes((float)d.NextDouble()).CopyTo(all, k * 4);
                        if (!pack) { w.Write(all); continue; } for (int k = 0; k < 6; k++) w.Write(k * .5f); var small = Deflate(all, System.IO.Compression.CompressionLevel.Optimal); w.Write(small.Length); w.Write(small);
                    }
                    return s.ToArray();
                }
            }
            var plain = BuildingMesh.Read(Of(false)); var packed = BuildingMesh.Heads(Of(true)); Assert.AreEqual(3, packed.Count); for (int q = 0; q < 3; q++)
            {
                var a = plain[q]; var b = packed[q]; Assert.AreEqual("ёж" + q, b.Type); Assert.AreEqual(a.I, b.I); Assert.AreEqual(q == 1, b.Ruin); Assert.AreEqual(q * 6, b.N, "known without the numbers"); Assert.AreEqual(q * 6, a.N); CollectionAssert.AreEqual(a.Pos, b.Pos); CollectionAssert.AreEqual(a.Col, b.Col); b.Rest(); CollectionAssert.AreEqual(a.Pos, b.Pos, "and once more"); Assert.IsNull(a.Box); Assert.AreEqual(2.5f, b.Box[5]);
            }
            var cut = Of(true); Assert.Throws<EndOfStreamException>(() => BuildingMesh.Heads(new List<byte>(cut).GetRange(0, cut.Length - 1).ToArray())); Assert.Throws<InvalidDataException>(() => BuildingMesh.Heads(new byte[20]));
        }

        [Test]
        public void TheAnimalsAreInTheirBoxes()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/critters").bytes; Assert.Less(bytes.Length, 4000000, "packed"); var all = BuildingMesh.Heads(bytes); Assert.Greater(all.Count, 1400); foreach (var b in all)
            {
                Assert.IsNotNull(b.Box, b.Type); Assert.AreEqual(b.N * 3, b.Pos.Length, b.Type); Assert.AreEqual(b.N * 3, b.Col.Length, b.Type); if (b.N == 0) continue; var least = new[] { 1e9, 1e9, 1e9 }; var most = new[] { -1e9, -1e9, -1e9 };
                for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); var p = new[] { x, y, z }; for (int a = 0; a < 3; a++) { least[a] = Math.Min(least[a], p[a]); most[a] = Math.Max(most[a], p[a]); } }
                for (int a = 0; a < 3; a++) { Assert.AreEqual(least[a], b.Box[a], 1e-4, b.Type); Assert.AreEqual(most[a], b.Box[a + 3], 1e-4, b.Type); } b.Rest();
            }
        }
    }
}
