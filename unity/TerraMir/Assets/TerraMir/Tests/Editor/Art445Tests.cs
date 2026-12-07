using NUnit.Framework;
using UnityEngine;
using TerraMir.Core;
namespace TerraMir.Tests
{
    public class Art445Tests
    {
        [Test] public void ExpandedWorldHasValidDataAndWaterChannels()
        {
            var d=JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u445").text);
            Assert.AreEqual(170,d.h); Assert.AreEqual(d.w*d.h,d.heights.Length);
            Assert.AreEqual(d.heights.Length,d.protectedCells.Length);
            for(int j=132;j<165;j++) Assert.Less(d.heights[j*d.w+41],2,"Southern islands must remain separated at row "+j);
            for(int c=0;c<d.heights.Length;c++) Assert.That(d.heights[c],Is.InRange(-4,14));
        }
        [Test] public void TerraceSurfaceIsContinuousAcrossCellEdges()
        {
            var land=new LandShape(12,12) {ArtRevision=445};
            for(int j=0;j<12;j++) for(int i=0;i<12;i++)
            { int c=land.Idx(i,j);land.Heights[c]=i<6?3:6;land.CurY[c]=land.TgtY[c]=land.Heights[c]*.6f; }
            for(double z=3;z<9;z+=.2)
            { double a=land.SampleY(6-1e-5,z), b=land.SampleY(6+1e-5,z);Assert.IsFalse(double.IsNaN(a));Assert.Less(System.Math.Abs(a-b),.002); }
            Assert.AreEqual(1.8,land.SampleY(2.5,5.5),1e-5);
        }

        [Test] public void MonumentCannotBePaintedButUnprotectedRockCan()
        {
            var land=new LandShape(12,12) {ArtRevision=445};
            for(int c=0;c<land.N;c++) land.SetLevel(c,3);
            var lands=new Lands(land); for(int c=0;c<land.N;c++) lands.BaseH[c]=3;
            var works=new Earthworks(land,lands,new LandSurface(land));
            int anchor=land.Idx(5,5),normal=land.Idx(7,5);
            land.Protected[anchor]=1;land.Rock[normal]=1;
            works.Mode=EarthMode.Lower;works.SaveCheckpoint();works.BeginStroke(anchor);works.EndStroke();
            Assert.IsNull(works.Op);Assert.AreEqual(3,land.Heights[anchor]);
            works.SaveCheckpoint();works.BeginStroke(normal);works.EndStroke();
            Assert.IsNotNull(works.Op);Assert.IsTrue(works.Confirm());Assert.AreEqual(2,land.Heights[normal]);
        }
        [Test] public void ProtectionChangeBeforeCommitDoesNotChargePlayer()
        {
            var land=new LandShape(10,10) {ArtRevision=445};for(int c=0;c<land.N;c++)land.SetLevel(c,3);
            var lands=new Lands(land);for(int c=0;c<land.N;c++)lands.BaseH[c]=3;
            var works=new Earthworks(land,lands,new LandSurface(land)) {Stone=10,Mode=EarthMode.Raise};int cell=55;
            works.SaveCheckpoint();works.BeginStroke(cell);works.EndStroke();land.Protected[cell]=1;
            Assert.IsFalse(works.Confirm());Assert.AreEqual(10,works.Stone);Assert.AreEqual(3,land.Heights[cell]);
            works.Cancel();Assert.AreEqual(land.Heights[cell]*LandShape.STEP,land.TgtY[cell],1e-5);
        }
    }
}
