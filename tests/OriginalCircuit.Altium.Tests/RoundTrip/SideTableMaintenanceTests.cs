using OriginalCircuit.Altium.Models.Pcb;
using OriginalCircuit.Altium.Models.Sch.Raw;
using OriginalCircuit.Altium.Serialization.Readers;
using OriginalCircuit.Altium.Serialization.Writers;
using OriginalCircuit.Eda.Primitives;

namespace OriginalCircuit.Altium.Tests.RoundTrip;

/// <summary>
/// The index/id-keyed PcbDoc side tables (PrimitiveGuids, ShapeBasedRegions6, PrimitiveParameters,
/// UniqueIDPrimitiveInformation, pad-owned regions) are attached to objects on load and regenerated on save,
/// so editing the primitive lists keeps a document Altium accepts.
/// </summary>
public sealed class SideTableMaintenanceTests
{
    static string TestData => Path.Combine(Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "..", "..", "..")), "TestData");
    static string Board => Path.Combine(TestData, "MAX5719 Breakout.PcbDoc");
    static string Sheet => Path.Combine(TestData, "DAC.SchDoc");

    static PcbDocument Load() { using var fs = File.OpenRead(Board); return new PcbDocReader().Read(fs); }
    static PcbDocument RoundTrip(PcbDocument doc)
    {
        using var ms = new MemoryStream();
        new PcbDocWriter().Write(doc, ms);
        ms.Position = 0;
        return new PcbDocReader().Read(ms);
    }
    static CoordPoint P(double xMm, double yMm) => new(Coord.FromMm(xMm), Coord.FromMm(yMm));

    [Fact]
    public void Load_AttachesGuidsParameterGroupsAndPadIds()
    {
        var doc = Load();
        Assert.All(doc.Components.Cast<PcbComponent>(), c => Assert.NotNull(doc.GetPrimitiveGuid(c)));
        Assert.All(doc.Regions.Cast<PcbRegion>(), r => Assert.NotNull(doc.GetPrimitiveGuid(r)));
        Assert.Contains(doc.Components.Cast<PcbComponent>(), c => c.ParameterGroups.Count > 0);
        Assert.Equal(doc.PrimitiveParameters.Count, doc.Components.Cast<PcbComponent>().Sum(c => c.ParameterGroups.Sum(g => 1 + g.Items.Count)));
        Assert.All(doc.Pads.Cast<PcbPad>(), p => Assert.False(string.IsNullOrEmpty(p.UniqueId)));
        // a region and its shape-based twin share one guid
        for (int i = 0; i < doc.Regions.Count; i++) Assert.Equal(doc.GetPrimitiveGuid(doc.Regions[i]), doc.GetPrimitiveGuid(doc.ShapeBasedRegions[i]));
    }

    [Fact]
    public void AddRegion_GetsTwinAndPairedGuid_AfterSave()
    {
        var doc = Load();
        int before = doc.Regions.Count;
        var region = doc.AddRegion(33, new[] { P(10, 10), P(20, 10), P(20, 20), P(10, 20) });
        var rt = RoundTrip(doc);
        Assert.Equal(before + 1, rt.Regions.Count);
        Assert.Equal(rt.Regions.Count, rt.ShapeBasedRegions.Count);
        var twin = rt.ShapeBasedRegions[^1];
        Assert.Equal(33, twin.Layer);
        Assert.Equal(5, twin.Outline.Count);                       // closed: first vertex repeated
        Assert.Equal(twin.Outline[0].X, twin.Outline[^1].X);
        Assert.Equal(rt.GetPrimitiveGuid(rt.Regions[^1]), rt.GetPrimitiveGuid(twin));
        Assert.Equal(rt.PrimitiveGuids.Count(g => g.TypeId == 4953), rt.Regions.Count);
        Assert.Equal(rt.PrimitiveGuids.Count(g => g.TypeId == 5209), rt.ShapeBasedRegions.Count);
        Assert.NotNull(doc.GetPrimitiveGuid(region));
    }

    [Fact]
    public void PadOwnedRegion_IsWrittenLast_WithCurrentPadIndex()
    {
        var doc = Load();
        var pad = (PcbPad)doc.Pads[5];
        var owned = doc.AddRegion(1, new[] { P(0, 0), P(1, 0), P(1, 1), P(0, 1) });
        owned.OwnerPad = pad;
        doc.AddRegion(33, new[] { P(30, 30), P(40, 30), P(40, 40), P(30, 40) });   // a free region added AFTER the pad-owned one
        var rt = RoundTrip(doc);
        var last = (PcbRegion)rt.Regions[^1];
        Assert.Equal(6, last.PadIndex);                            // 1-based
        Assert.Same(rt.Pads[5], last.OwnerPad);
        Assert.All(rt.Regions.Cast<PcbRegion>().Take(rt.Regions.Count - 1), r => Assert.Null(r.PadIndex));
    }

    [Fact]
    public void PadOwnedRegion_TwinPadIndexFollowsPadRenumbering()
    {
        var doc = Load();
        var pad = (PcbPad)doc.Pads[^1];
        var owned = doc.AddRegion(1, new[] { P(0, 0), P(1, 0), P(1, 1), P(0, 1) });
        owned.OwnerPad = pad;
        var rt = RoundTrip(doc);                                  // twin written with the pad's index
        var lastComp = ((PcbPad)rt.Pads[^1]).ComponentIndex;
        var victim = rt.Components.Cast<PcbComponent>().Where((c, i) => i != lastComp && c.Pads.Count > 0).First();
        rt.RemoveComponents(new[] { victim });                   // pads before ours are removed: its index shifts
        var rt2 = RoundTrip(rt);
        var region = (PcbRegion)rt2.Regions[^1];
        var twin = rt2.ShapeBasedRegions[^1];
        Assert.Equal(rt2.Pads.Count, region.PadIndex);           // still the last pad (1-based)
        Assert.Equal(region.PadIndex!.Value.ToString(), twin.GetProperty("PADINDEX"));
    }

    [Fact]
    public void RemoveComponents_DropsOwnedPrimitivesAndParameterGroups()
    {
        var doc = Load();
        var victim = doc.Components.Cast<PcbComponent>().First(c => c.ParameterGroups.Count > 0 && c.Pads.Count > 0);
        int pads = doc.Pads.Count, victimPads = victim.Pads.Count, records = doc.PrimitiveParameters.Count, victimRecords = victim.ParameterGroups.Sum(g => 1 + g.Items.Count);
        var uid = victim.UniqueId;
        Assert.Equal(1, doc.RemoveComponents(new[] { victim }));
        var rt = RoundTrip(doc);
        Assert.Equal(pads - victimPads, rt.Pads.Count);
        Assert.Equal(records - victimRecords, rt.PrimitiveParameters.Count);
        Assert.DoesNotContain(rt.PrimitiveParameters, r => r.Parameters.TryGetValue("PRIMITIVEID", out var id) && id == uid);
        Assert.All(rt.Pads.Cast<PcbPad>(), p => Assert.InRange(p.ComponentIndex, -1, rt.Components.Count - 1));
        Assert.Equal(rt.Pads.Count, rt.PrimitiveUniqueIds.Count);
        Assert.Equal(rt.Components.Count, rt.PrimitiveGuids.Count(g => g.TypeId == 777));
    }

    [Fact]
    public void Instantiate_CopiesFootprintAndVaultLinks()
    {
        var doc = Load();
        var source = doc.Components.Cast<PcbComponent>().First(c => c.ParameterGroups.Count > 0 && c.Pads.Count >= 2);
        var template = PcbComponentTemplate.Capture(doc, source);
        int comps = doc.Components.Count, pads = doc.Pads.Count;
        var placed = doc.Instantiate(template, "X99", P(50, 60), 90);
        Assert.Equal(comps + 1, doc.Components.Count);
        Assert.Equal(pads + source.Pads.Count, doc.Pads.Count);
        Assert.Equal("X99", placed.SourceDesignator);
        Assert.NotEqual(source.UniqueId, placed.UniqueId);
        Assert.Equal(source.ParameterGroups.Count, placed.ParameterGroups.Count);
        var rt = RoundTrip(doc);
        var back = rt.Components.Cast<PcbComponent>().Single(c => c.SourceDesignator == "X99");
        Assert.Equal(50, back.X.ToMm(), 3); Assert.Equal(60, back.Y.ToMm(), 3); Assert.Equal(90, back.Rotation, 3);
        Assert.Equal(source.ParameterGroups.Count, back.ParameterGroups.Count);
        Assert.Contains(rt.PrimitiveParameters, r => r.Parameters.TryGetValue("PRIMITIVEID", out var id) && id == back.UniqueId);
        Assert.All(rt.Pads.Cast<PcbPad>().Where(p => p.ComponentIndex == rt.Components.Cast<PcbComponent>().ToList().IndexOf(back)), p => Assert.False(string.IsNullOrEmpty(p.UniqueId)));
    }

    [Fact]
    public void SetBoardShape_UpdatesBoardRegionAndLegacyParameters()
    {
        var doc = Load();
        doc.SetBoardShapeRoundedRectangle(Coord.FromMm(10), Coord.FromMm(20), Coord.FromMm(100), Coord.FromMm(50), Coord.FromMm(3));
        var rt = RoundTrip(doc);
        var b = rt.BoardRegions[0].Bounds;
        Assert.Equal(10, b.Min.X.ToMm(), 2); Assert.Equal(20, b.Min.Y.ToMm(), 2); Assert.Equal(110, b.Max.X.ToMm(), 2); Assert.Equal(70, b.Max.Y.ToMm(), 2);
        Assert.Equal("1", rt.BoardParameters!["KIND1"]);
    }

    [Fact]
    public void SchRaw_CopyOfSheet_ReloadsWithSameRecords()
    {
        var tpl = SchRawDocument.Load(Sheet);
        var copy = SchRawDocument.CreateLike(tpl);
        var em = new SchRawEmitter(copy);
        foreach (var r in tpl.Records) em.Emit(r);
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".SchDoc");
        try
        {
            copy.Save(path);
            var back = SchRawDocument.Load(path);
            Assert.Equal(tpl.Records.Count, back.Records.Count);
            Assert.Equal(tpl.Records.Count.ToString(), back.Header.Get("Weight"));
            Assert.NotEqual(tpl.Header.Get("UniqueID"), back.Header.Get("UniqueID"));
            for (int i = 0; i < tpl.Records.Count; i++) Assert.Equal(tpl.Records[i].Body, back.Records[i].Body);
            using var fs = File.OpenRead(path);
            Assert.NotNull(new SchDocReader().Read(fs));            // the normal reader accepts it
        }
        finally { File.Delete(path); }
    }
}
