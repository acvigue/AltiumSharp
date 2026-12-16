using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using OriginalCircuit.Eda.Primitives;

namespace OriginalCircuit.Altium.Models.Pcb;

/// <summary>
/// Side-table maintenance and editing helpers. Several PcbDoc storages are keyed by primitive index or by
/// unique id and only stay valid while the primitive lists are untouched; this part of the document keeps
/// them attached to the objects on load and regenerates them on save:
/// <list type="bullet">
/// <item><c>PrimitiveGuids</c>: one guid per primitive (a region and its shape-based twin share one).</item>
/// <item><c>ShapeBasedRegions6</c>: the copy of every region that Altium actually displays.</item>
/// <item><c>PrimitiveParameters</c>: per-component parameter groups incl. the Altium 365 vault links.</item>
/// <item><c>UniqueIDPrimitiveInformation</c>: pad unique ids.</item>
/// <item>Pad-owned regions (<c>PADINDEX</c>) and the custom-pad-shape sidecars keyed by pad index; Altium
/// stops reading the region storages after the first pad-owned record, so those must come last.</item>
/// </list>
/// </summary>
public sealed partial class PcbDocument
{
    readonly Dictionary<object, Guid> _primitiveGuidMap = new(ReferenceEqualityComparer.Instance);
    sealed class GuidEntry { public PcbPrimitiveGuid Entry = null!; public object? Obj; }
    readonly List<GuidEntry> _guidEntries = new();
    List<PcbPad> _padsAtLoad = new();
    readonly Dictionary<PcbPad, PcbPrimitiveUniqueId> _padUniqueIdRecords = new(ReferenceEqualityComparer.Instance);
    readonly List<(PcbComponent? Component, PcbComponentParameterGroup? Group, PcbParameterRecord? Verbatim)> _parameterOrder = new();
    bool _guidTableLoaded, _uniqueIdTableLoaded, _parameterTableLoaded;

    /// <summary>When true (default) <see cref="NormalizeForSave"/> runs automatically before the document is written.</summary>
    public bool NormalizeOnSave { get; set; } = true;

    // PrimitiveGuids TypeIds (read off Altium-saved boards); everything else is a board / rule / DRC-marker entry.
    static readonly uint[] GuidPrimitiveKinds = { 278, 520, 777, 1034, 3329, 3586, 3843, 4100, 4357, 4614, 4953, 5209, 5466, 5722 };

    IReadOnlyList<object>? GuidKindList(uint kind) => kind switch
    {
        278 => _classes, 520 => _nets, 777 => _components, 1034 => _polygons, 3329 => _arcs, 3586 => _pads, 3843 => _vias,
        4100 => _tracks, 4357 => _texts, 4614 => _fills, 4953 => _regions, 5209 => ShapeBasedRegions,
        5466 => _componentBodies, 5722 => ShapeBasedComponentBodies, _ => null,
    };
    static uint GuidPartner(uint kind) => kind switch { 5209 => 4953, 5722 => 5466, _ => 0 };

    /// <summary>Called by the reader once every list is populated.</summary>
    internal void AttachSideTables()
    {
        _padsAtLoad = _pads.ToList();

        _primitiveGuidMap.Clear(); _guidEntries.Clear(); _guidTableLoaded = PrimitiveGuids.Count > 0;
        var lists = new Dictionary<uint, IReadOnlyList<object>?>();
        foreach (var g in PrimitiveGuids)
        {
            if (!lists.TryGetValue(g.TypeId, out var l)) lists[g.TypeId] = l = GuidKindList(g.TypeId);
            object? obj = l != null && g.Index < l.Count ? l[(int)g.Index] : null;
            if (obj != null) _primitiveGuidMap[obj] = g.Guid;
            _guidEntries.Add(new GuidEntry { Entry = g, Obj = obj });
        }

        _parameterOrder.Clear(); _parameterTableLoaded = PrimitiveParameters.Count > 0;
        foreach (var c in _components) c.ParameterGroups.Clear();
        var byUid = new Dictionary<string, PcbComponent>(StringComparer.Ordinal);
        foreach (var c in _components) if (!string.IsNullOrEmpty(c.UniqueId)) byUid.TryAdd(c.UniqueId, c);
        var recs = PrimitiveParameters;
        for (int i = 0; i < recs.Count;)
        {
            var r = recs[i];
            if (r.Parameters.TryGetValue("PRIMITIVEID", out var uid))
            {
                int count = int.TryParse(r.Parameters.GetValueOrDefault("COUNT"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) ? n : 0;
                if (!byUid.TryGetValue(uid, out var comp) && r.Parameters.TryGetValue("ID", out var id) && id.StartsWith("Component#", StringComparison.Ordinal)
                    && int.TryParse(id.AsSpan(10), NumberStyles.Integer, CultureInfo.InvariantCulture, out var ci) && ci >= 0 && ci < _components.Count)
                    comp = _components[ci];
                if (comp != null)
                {
                    var g = new PcbComponentParameterGroup { Head = r };
                    for (int j = i + 1; j < Math.Min(recs.Count, i + 1 + count); j++) g.Items.Add(recs[j]);
                    comp.ParameterGroups.Add(g); _parameterOrder.Add((comp, g, null));
                    i += 1 + count; continue;
                }
            }
            _parameterOrder.Add((null, null, r)); i++;
        }

        foreach (var r in _regions) if (r.PadIndex is { } pi && pi >= 1 && pi <= _pads.Count) r.OwnerPad = _pads[pi - 1];

        _padUniqueIdRecords.Clear(); _uniqueIdTableLoaded = PrimitiveUniqueIds.Count > 0;
        foreach (var u in PrimitiveUniqueIds)
            if (string.Equals(u.ObjectId, "Pad", StringComparison.OrdinalIgnoreCase) && u.PrimitiveIndex >= 0 && u.PrimitiveIndex < _pads.Count)
            {
                var pad = _pads[u.PrimitiveIndex]; _padUniqueIdRecords[pad] = u;
                if (string.IsNullOrEmpty(pad.UniqueId)) pad.UniqueId = u.UniqueId;
            }
    }

    /// <summary>
    /// Brings every index/id-keyed side table in line with the current primitive lists. Runs automatically on
    /// save (see <see cref="NormalizeOnSave"/>); for an unmodified document it reproduces the loaded tables.
    /// </summary>
    public void NormalizeForSave()
    {
        NormalizePadOwnedRegions();
        SyncShapeBasedRegions();
        SyncShapeBasedComponentBodies();
        RebuildPrimitiveParameters();
        RebuildPrimitiveUniqueIds();
        RebuildPrimitiveGuids();
    }

    // ---------------------------------------------------------------- primitive guids

    /// <summary>The guid Altium assigned to a primitive (component, pad, track, region, ...), if known.</summary>
    public Guid? GetPrimitiveGuid(object primitive) => _primitiveGuidMap.TryGetValue(primitive, out var g) ? g : null;

    /// <summary>Assigns the guid a primitive will be written with.</summary>
    public void SetPrimitiveGuid(object primitive, Guid guid) => _primitiveGuidMap[primitive] = guid;

    /// <summary>
    /// Regenerates <see cref="PrimitiveGuids"/> for the current lists. Entries keep their original order and guid
    /// (their index is refreshed), entries of removed primitives are dropped, new primitives get entries appended
    /// per kind (a shape-based twin shares its region's / body's guid), and the board, rule and DRC-marker entries
    /// are kept verbatim. Does nothing for a document that never had a table.
    /// </summary>
    public int RebuildPrimitiveGuids()
    {
        if (!_guidTableLoaded && _primitiveGuidMap.Count == 0) return 0;
        var indexOf = new Dictionary<object, (uint Kind, int Index)>(ReferenceEqualityComparer.Instance);
        foreach (var kind in GuidPrimitiveKinds)
        {
            var list = GuidKindList(kind)!;
            for (int i = 0; i < list.Count; i++) indexOf[list[i]] = (kind, i);
        }
        var result = new List<PcbPrimitiveGuid>(); var entries = new List<GuidEntry>(); var covered = new HashSet<object>(ReferenceEqualityComparer.Instance);
        foreach (var e in _guidEntries)
        {
            if (e.Obj == null) { result.Add(e.Entry); entries.Add(e); continue; }
            if (!indexOf.TryGetValue(e.Obj, out var loc) || !covered.Add(e.Obj)) continue;
            e.Entry.TypeId = loc.Kind; e.Entry.Index = (uint)loc.Index;
            var partnerList = GuidKindList(GuidPartner(loc.Kind));
            if (partnerList != null && loc.Index < partnerList.Count && _primitiveGuidMap.TryGetValue(partnerList[loc.Index], out var pg)) { e.Entry.Guid = pg; _primitiveGuidMap[e.Obj] = pg; }
            else if (_primitiveGuidMap.TryGetValue(e.Obj, out var g)) e.Entry.Guid = g;
            result.Add(e.Entry); entries.Add(e);
        }
        foreach (var kind in GuidPrimitiveKinds)
        {
            var list = GuidKindList(kind)!; var partner = GuidKindList(GuidPartner(kind));
            for (int i = 0; i < list.Count; i++)
            {
                var obj = list[i];
                if (covered.Contains(obj)) continue;
                Guid id;
                if (partner != null && i < partner.Count && _primitiveGuidMap.TryGetValue(partner[i], out var pg)) id = pg;
                else if (!_primitiveGuidMap.TryGetValue(obj, out id)) id = Guid.NewGuid();
                _primitiveGuidMap[obj] = id; covered.Add(obj);
                var entry = new PcbPrimitiveGuid { TypeId = kind, Index = (uint)i, Guid = id };
                result.Add(entry); entries.Add(new GuidEntry { Entry = entry, Obj = obj });
            }
        }
        PrimitiveGuids.Clear(); PrimitiveGuids.AddRange(result);
        _guidEntries.Clear(); _guidEntries.AddRange(entries);
        return PrimitiveGuids.Count;
    }

    /// <summary>Transfers a primitive's guid (and table entry) to a replacement object.</summary>
    internal void RekeyGuidObject(object old, object replacement)
    {
        if (_primitiveGuidMap.Remove(old, out var g)) _primitiveGuidMap[replacement] = g;
        foreach (var e in _guidEntries) if (ReferenceEquals(e.Obj, old)) e.Obj = replacement;
    }

    // ---------------------------------------------------------------- shape-based twins

    /// <summary>
    /// Makes <see cref="ShapeBasedRegions"/> a one-to-one mirror of <see cref="Regions"/>: an existing twin is
    /// kept when it still describes the region at the same position (it may carry arcs the plain region cannot),
    /// otherwise it is rebuilt with <see cref="PcbShapeBasedRegion.FromRegion"/>. Altium only displays regions
    /// that have a twin.
    /// </summary>
    public (int Built, int Kept) SyncShapeBasedRegions()
    {
        if (_regions.Count == 0) return (0, 0);   // nothing to mirror; authored twins are left alone
        var result = SyncTwins(ShapeBasedRegions, _regions, r => ((byte)r.Layer, r.NetIndex, r.ComponentIndex, r.Outline), PcbShapeBasedRegion.FromRegion);
        // a kept twin keeps its (possibly arc) geometry, but its parameter block must follow the region: Altium reads
        // PADINDEX from the shape-based copy, and a stale one hands the custom pad shape to whichever pad now has that index
        for (int i = 0; i < _regions.Count; i++)
        {
            var text = Serialization.Writers.PcbLibWriter.BuildRegionParamText(_regions[i]).TrimStart('|');
            var twin = ShapeBasedRegions[i];
            var cur = string.Join("|", twin.Properties.Select(p => p.Value is null ? p.Key : p.Key + "=" + p.Value));
            if (cur != text) twin.SetPropertiesText(text);
        }
        return result;
    }

    /// <summary>Same as <see cref="SyncShapeBasedRegions"/> for the 3D body outlines (ShapeBasedComponentBodies6).</summary>
    public (int Built, int Kept) SyncShapeBasedComponentBodies()
    {
        if (_componentBodies.Count == 0) return (0, 0);
        return SyncTwins(ShapeBasedComponentBodies, _componentBodies,
            b => (Serialization.Writers.PcbLibWriter.LayerNameToByte(b.LayerName), b.NetIndex, b.ComponentIndex, b.Outline), PcbShapeBasedRegion.FromComponentBody);
    }

    // Pairs each source with its twin by guid first (so reordering sources keeps their twins), by position
    // otherwise; twins that no longer match are rebuilt and inherit the source's guid.
    (int Built, int Kept) SyncTwins<T>(List<PcbShapeBasedRegion> twins, List<T> sources,
        Func<T, (byte Layer, ushort Net, int Component, IReadOnlyList<CoordPoint> Outline)> key, Func<T, PcbShapeBasedRegion> build) where T : class
    {
        var old = twins.ToList(); twins.Clear(); int built = 0, kept = 0;
        var byGuid = new Dictionary<Guid, PcbShapeBasedRegion>(); var used = new HashSet<PcbShapeBasedRegion>(ReferenceEqualityComparer.Instance);
        foreach (var t in old) if (_primitiveGuidMap.TryGetValue(t, out var g)) byGuid.TryAdd(g, t);
        for (int i = 0; i < sources.Count; i++)
        {
            var src = sources[i]; var (layer, net, comp, outline) = key(src);
            _primitiveGuidMap.TryGetValue(src, out var srcGuid);
            PcbShapeBasedRegion? candidate = null;
            if (srcGuid != default && byGuid.TryGetValue(srcGuid, out var byG) && !used.Contains(byG)) candidate = byG;
            else if (i < old.Count && !used.Contains(old[i]) && !_primitiveGuidMap.ContainsKey(old[i])) candidate = old[i];
            if (candidate != null && TwinMatches(candidate, layer, net, comp, outline)) { twins.Add(candidate); used.Add(candidate); kept++; continue; }
            var twin = build(src);
            if (candidate != null && srcGuid != default && _primitiveGuidMap.TryGetValue(candidate, out var cg) && cg == srcGuid) { RekeyGuidObject(candidate, twin); used.Add(candidate); }
            else if (srcGuid != default) _primitiveGuidMap[twin] = srcGuid;
            twins.Add(twin); built++;
        }
        return (built, kept);
    }

    static bool TwinMatches(PcbShapeBasedRegion twin, byte layer, ushort net, int componentIndex, IReadOnlyList<CoordPoint> outline)
    {
        if (twin.Layer != layer || twin.NetIndex != net) return false;
        var ci = componentIndex < 0 ? (ushort)0xFFFF : (ushort)componentIndex;
        if (twin.ComponentIndex != ci) return false;
        if (outline.Count == 0 || twin.Outline.Count == 0) return outline.Count == 0 && twin.Outline.Count == 0;
        var v = twin.Outline[0];
        if (Math.Abs(v.X - outline[0].X.ToRaw()) > 1 || Math.Abs(v.Y - outline[0].Y.ToRaw()) > 1) return false;
        return twin.HasArcs || twin.Outline.Count == outline.Count + 1 || twin.Outline.Count == outline.Count;
    }

    // ---------------------------------------------------------------- pad-owned regions and pad-index sidecars

    /// <summary>
    /// Moves pad-owned regions (custom pad shapes, <see cref="PcbRegion.OwnerPad"/> / <c>PADINDEX</c>) after all
    /// free regions, refreshes their pad index, and remaps the pad-index sidecars (CustomShapes, CustomMaskShapes,
    /// SharedUnion) for pads whose index changed since load. Altium stops reading the region storages after the
    /// first pad-owned record and writes them last itself.
    /// </summary>
    public (int OwnedRegions, int SidecarFixes) NormalizePadOwnedRegions()
    {
        var padIndex = new Dictionary<PcbPad, int>(ReferenceEqualityComparer.Instance);
        for (int i = 0; i < _pads.Count; i++) padIndex[_pads[i]] = i;

        var ownedIdx = new List<int>();
        for (int i = 0; i < _regions.Count; i++)
        {
            var r = _regions[i];
            if (r.OwnerPad != null && padIndex.TryGetValue(r.OwnerPad, out var n)) r.PadIndex = n + 1;
            if (r.OwnerPad != null || r.PadIndex != null) ownedIdx.Add(i);
        }
        if (ownedIdx.Count > 0 && ownedIdx[^1] != _regions.Count - 1 || ownedIdx.Count > 0 && ownedIdx[0] != _regions.Count - ownedIdx.Count)
        {
            bool twinsInStep = ShapeBasedRegions.Count == _regions.Count;
            var owned = ownedIdx.Select(i => _regions[i]).ToList(); var ownedTwins = twinsInStep ? ownedIdx.Select(i => ShapeBasedRegions[i]).ToList() : null;
            var set = new HashSet<int>(ownedIdx);
            var free = _regions.Where((_, i) => !set.Contains(i)).ToList(); _regions.Clear(); _regions.AddRange(free); _regions.AddRange(owned);
            if (ownedTwins != null) { var freeTwins = ShapeBasedRegions.Where((_, i) => !set.Contains(i)).ToList(); ShapeBasedRegions.Clear(); ShapeBasedRegions.AddRange(freeTwins); ShapeBasedRegions.AddRange(ownedTwins); }
        }

        var map = new Dictionary<int, int>();
        for (int i = 0; i < _padsAtLoad.Count; i++) if (padIndex.TryGetValue(_padsAtLoad[i], out var n) && n != i) map[i] = n;
        int fixes = 0;
        if (map.Count > 0)
        {
            foreach (var st in NamedParameterStorages.Where(n => n.Name == "CustomShapes"))
                foreach (var rec in st.Records)
                    if (rec.Parameters.TryGetValue("PRIMITIVEINDEX", out var v) && int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out var old) && map.TryGetValue(old, out var n))
                    { SetParameter(rec, "PRIMITIVEINDEX", n.ToString(CultureInfo.InvariantCulture)); fixes++; }
            if (AdditionalStreams != null)
                foreach (var key in new[] { "CustomMaskShapes/Data", "SharedUnion/Data" })
                    if (AdditionalStreams.TryGetValue(key, out var bytes)) { var (nb, k) = RemapPrimitiveIndex(bytes, map); AdditionalStreams[key] = nb; fixes += k; }
            _padsAtLoad = _pads.ToList();
        }
        return (ownedIdx.Count, fixes);
    }

    static (byte[] Data, int Changed) RemapPrimitiveIndex(byte[] data, Dictionary<int, int> map)
    {
        var outp = new MemoryStream(); int p = 0, changed = 0;
        while (p + 4 <= data.Length)
        {
            int len = BitConverter.ToInt32(data, p);
            if (len < 0 || p + 4 + len > data.Length) { outp.Write(data, p, data.Length - p); break; }
            var body = data.AsSpan(p + 4, len).ToArray(); p += 4 + len;
            var text = Encoding.Latin1.GetString(body);
            var m = Regex.Match(text, @"^\|PRIMITIVEINDEX=(\d+)\|");
            if (m.Success && map.TryGetValue(int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture), out var n))
            { body = Encoding.Latin1.GetBytes("|PRIMITIVEINDEX=" + n.ToString(CultureInfo.InvariantCulture) + "|" + text[m.Length..]); changed++; }
            outp.Write(BitConverter.GetBytes(body.Length)); outp.Write(body);
        }
        return (outp.ToArray(), changed);
    }

    static void SetParameter(PcbParameterRecord rec, string key, string value)
    {
        rec.Parameters[key] = value;
        if (rec.OrderedParameters == null) return;
        bool found = false;
        for (int j = 0; j < rec.OrderedParameters.Count; j++)
            if (rec.OrderedParameters[j].Key.Equals(key, StringComparison.OrdinalIgnoreCase)) { rec.OrderedParameters[j] = new(rec.OrderedParameters[j].Key, value); found = true; }
        if (!found) rec.OrderedParameters.Add(new(key, value));
    }

    // ---------------------------------------------------------------- component parameter groups

    /// <summary>
    /// Rewrites <see cref="PrimitiveParameters"/> from the components' <see cref="PcbComponent.ParameterGroups"/>
    /// for the current component order (groups keep their original order; groups of new components follow).
    /// </summary>
    public int RebuildPrimitiveParameters()
    {
        if (!_parameterTableLoaded && _components.All(c => c.ParameterGroups.Count == 0)) return 0;
        var index = new Dictionary<PcbComponent, int>(ReferenceEqualityComparer.Instance);
        for (int i = 0; i < _components.Count; i++) index[_components[i]] = i;
        var emitted = new HashSet<PcbComponentParameterGroup>(ReferenceEqualityComparer.Instance);
        PrimitiveParameters.Clear(); int groups = 0;
        void Emit(PcbComponent c, PcbComponentParameterGroup g)
        {
            var head = PcbComponentParameterGroup.CloneRecord(g.Head);
            if (!string.IsNullOrEmpty(c.UniqueId)) SetParameter(head, "PRIMITIVEID", c.UniqueId);
            SetParameter(head, "ID", "Component#" + index[c].ToString(CultureInfo.InvariantCulture));
            if (head.Parameters.ContainsKey("COUNT")) SetParameter(head, "COUNT", g.Items.Count.ToString(CultureInfo.InvariantCulture));
            PrimitiveParameters.Add(head); PrimitiveParameters.AddRange(g.Items); groups++; emitted.Add(g);
        }
        foreach (var (c, g, v) in _parameterOrder)
        {
            if (v != null) { PrimitiveParameters.Add(v); continue; }
            if (c != null && g != null && index.ContainsKey(c) && c.ParameterGroups.Contains(g)) Emit(c, g);
        }
        foreach (var c in _components) foreach (var g in c.ParameterGroups) if (!emitted.Contains(g)) Emit(c, g);
        PrimitiveParametersHeader = groups;
        _parameterOrder.Clear();
        foreach (var c in _components) foreach (var g in c.ParameterGroups) _parameterOrder.Add((c, g, null));
        return groups;
    }

    // ---------------------------------------------------------------- pad unique ids

    /// <summary>Rewrites <see cref="PrimitiveUniqueIds"/> with one record per pad in pad order (new pads get a fresh id).</summary>
    public int RebuildPrimitiveUniqueIds()
    {
        if (!_uniqueIdTableLoaded) return 0;
        var others = PrimitiveUniqueIds.Where(u => !string.Equals(u.ObjectId, "Pad", StringComparison.OrdinalIgnoreCase)).ToList();
        PrimitiveUniqueIds.Clear();
        for (int i = 0; i < _pads.Count; i++)
        {
            var pad = _pads[i];
            if (_padUniqueIdRecords.TryGetValue(pad, out var rec))
            {
                if (rec.PrimitiveIndex != i)
                {
                    rec.PrimitiveIndex = i;
                    if (rec.OrderedParameters != null)
                        for (int j = 0; j < rec.OrderedParameters.Count; j++)
                            if (rec.OrderedParameters[j].Key.Equals("PRIMITIVEINDEX", StringComparison.OrdinalIgnoreCase)) rec.OrderedParameters[j] = new(rec.OrderedParameters[j].Key, i.ToString(CultureInfo.InvariantCulture));
                }
                PrimitiveUniqueIds.Add(rec); continue;
            }
            if (string.IsNullOrEmpty(pad.UniqueId)) pad.UniqueId = AltiumIds.NewUniqueId();
            rec = new PcbPrimitiveUniqueId { PrimitiveIndex = i, ObjectId = "Pad", UniqueId = pad.UniqueId };
            _padUniqueIdRecords[pad] = rec; PrimitiveUniqueIds.Add(rec);
        }
        PrimitiveUniqueIds.AddRange(others);
        return PrimitiveUniqueIds.Count;
    }

    // ---------------------------------------------------------------- editing helpers

    /// <summary>
    /// Removes components together with everything they own (pads, tracks, arcs, texts, fills, regions, vias,
    /// bodies, polygons, shape-based twins), re-indexes the remaining primitives' component links and drops the
    /// designators from the object classes. Side tables are regenerated on save.
    /// </summary>
    public int RemoveComponents(IEnumerable<PcbComponent> components)
    {
        var remove = new HashSet<int>(components.Select(c => _components.IndexOf(c)).Where(i => i >= 0));
        if (remove.Count == 0) return 0;
        int n = _components.Count; var map = new int[n]; int k = 0;
        for (int i = 0; i < n; i++) map[i] = remove.Contains(i) ? -1 : k++;
        int Re(int i) => i < 0 || i >= n ? i : map[i];
        ushort ReU(ushort i) => i == 0xFFFF || i >= n ? i : (ushort)map[i];
        bool Gone(int i) => i >= 0 && i < n && map[i] < 0;
        _pads.RemoveAll(p => Gone(p.ComponentIndex)); foreach (var p in _pads) p.ComponentIndex = Re(p.ComponentIndex);
        _vias.RemoveAll(p => Gone(p.ComponentIndex)); foreach (var p in _vias) p.ComponentIndex = Re(p.ComponentIndex);
        _tracks.RemoveAll(p => Gone(p.ComponentIndex)); foreach (var p in _tracks) p.ComponentIndex = Re(p.ComponentIndex);
        _arcs.RemoveAll(p => Gone(p.ComponentIndex)); foreach (var p in _arcs) p.ComponentIndex = Re(p.ComponentIndex);
        _texts.RemoveAll(p => Gone(p.ComponentIndex)); foreach (var p in _texts) p.ComponentIndex = Re(p.ComponentIndex);
        _fills.RemoveAll(p => Gone(p.ComponentIndex)); foreach (var p in _fills) p.ComponentIndex = Re(p.ComponentIndex);
        _regions.RemoveAll(p => Gone(p.ComponentIndex)); foreach (var p in _regions) p.ComponentIndex = Re(p.ComponentIndex);
        _componentBodies.RemoveAll(p => Gone(p.ComponentIndex)); foreach (var p in _componentBodies) p.ComponentIndex = Re(p.ComponentIndex);
        _polygons.RemoveAll(p => Gone(p.ComponentIndex)); foreach (var p in _polygons) p.ComponentIndex = Re(p.ComponentIndex);
        ShapeBasedRegions.RemoveAll(s => s.ComponentIndex != 0xFFFF && Gone(s.ComponentIndex)); foreach (var s in ShapeBasedRegions) s.ComponentIndex = ReU(s.ComponentIndex);
        ShapeBasedComponentBodies.RemoveAll(s => s.ComponentIndex != 0xFFFF && Gone(s.ComponentIndex)); foreach (var s in ShapeBasedComponentBodies) s.ComponentIndex = ReU(s.ComponentIndex);
        var gone = _components.Where((_, i) => remove.Contains(i)).ToList();
        var designators = new HashSet<string>(gone.Select(c => c.SourceDesignator ?? "").Where(d => d.Length > 0));
        foreach (var c in gone) { c.OwnerDocument = null; _components.Remove(c); }
        foreach (var cls in _classes) cls.Members.RemoveAll(m => designators.Contains(m));
        return gone.Count;
    }

    /// <summary>
    /// Places a copy of a footprint template: the component and everything it owns are deep-copied with fresh
    /// unique ids, the designator text is replaced, the parameter groups (vault links) are copied, and the copy
    /// is moved to <paramref name="location"/> and rotated to <paramref name="rotationDegrees"/> (absolute).
    /// Set <see cref="PcbComponent.SourceUniqueId"/> / <see cref="PcbComponent.SourceHierarchicalPath"/> on the
    /// result to link it to its schematic symbol.
    /// </summary>
    public PcbComponent Instantiate(PcbComponentTemplate template, string designator, CoordPoint location, double rotationDegrees)
    {
        ArgumentNullException.ThrowIfNull(template);
        var c = PcbDeepCloner.Clone(template.Component);
        c.UniqueId = AltiumIds.NewUniqueId(); c.SourceDesignator = designator; c.OwnerDocument = this;
        c.PrimitiveGuids.Clear(); c.PrimitiveUniqueIds.Clear();
        c.ParameterGroups.Clear(); foreach (var g in template.Component.ParameterGroups) c.ParameterGroups.Add(g.Clone());
        _components.Add(c); int idx = _components.Count - 1;
        foreach (var pad in c.Pads.Cast<PcbPad>()) { pad.ComponentIndex = idx; pad.UniqueId = AltiumIds.NewUniqueId(); _pads.Add(pad); }
        foreach (var t in template.Tracks) { var x = PcbDeepCloner.Clone(t); x.ComponentIndex = idx; x.UniqueId = AltiumIds.NewUniqueId(); _tracks.Add(x); }
        foreach (var t in template.Arcs) { var x = PcbDeepCloner.Clone(t); x.ComponentIndex = idx; x.UniqueId = AltiumIds.NewUniqueId(); _arcs.Add(x); }
        foreach (var t in template.Texts) { var x = PcbDeepCloner.Clone(t); x.ComponentIndex = idx; x.UniqueId = AltiumIds.NewUniqueId(); if (x.Text == template.Component.SourceDesignator) x.Text = designator; _texts.Add(x); }
        foreach (var t in template.Fills) { var x = PcbDeepCloner.Clone(t); x.ComponentIndex = idx; x.UniqueId = AltiumIds.NewUniqueId(); _fills.Add(x); }
        foreach (var t in template.Regions) { var x = PcbDeepCloner.Clone(t); x.ComponentIndex = idx; x.UniqueId = AltiumIds.NewUniqueId(); x.OwnerPad = null; _regions.Add(x); }
        foreach (var t in template.Bodies) { var x = PcbDeepCloner.Clone(t); x.ComponentIndex = idx; x.UniqueId = AltiumIds.NewUniqueId(); _componentBodies.Add(x); }
        foreach (var t in template.Vias) { var x = PcbDeepCloner.Clone(t); x.ComponentIndex = idx; x.UniqueId = AltiumIds.NewUniqueId(); _vias.Add(x); }
        foreach (var t in template.ShapeRegions) { var x = PcbDeepCloner.Clone(t); x.ComponentIndex = (ushort)idx; ShapeBasedRegions.Add(x); }
        foreach (var t in template.ShapeBodies) { var x = PcbDeepCloner.Clone(t); x.ComponentIndex = (ushort)idx; ShapeBasedComponentBodies.Add(x); }
        TranslateComponent(c, location.X - c.X, location.Y - c.Y);
        double d = rotationDegrees - c.Rotation;
        if (Math.Abs(d) > 1e-9) RotateComponent(c, d);
        return c;
    }

    /// <summary>
    /// Sets the board shape: the keep-out-layer board region Altium uses and the legacy KIND/VX/VY vertex
    /// parameters (straight segments). Points are absolute, in order around the outline.
    /// </summary>
    public void SetBoardShape(IEnumerable<CoordPoint> outline)
    {
        var pts = outline.ToList();
        if (pts.Count < 3) throw new ArgumentException("A board shape needs at least three points.", nameof(outline));
        if (_boardRegions.Count > 0) _boardRegions[0].SetOutline(pts);
        else { var br = new PcbRegion { Layer = 56, Kind = 0 }; br.SetOutline(pts); _boardRegions.Add(br); }
        var bp = BoardParameters ??= new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var k in bp.Keys.Where(k => Regex.IsMatch(k, @"^(KIND|VX|VY|CX|CY|SA|EA|R)\d+$")).ToList()) bp.Remove(k);
        var closed = pts.ToList(); closed.Add(pts[0]);
        for (int i = 0; i < closed.Count; i++)
        {
            bp[$"KIND{i}"] = "0"; bp[$"VX{i}"] = Mil(closed[i].X); bp[$"VY{i}"] = Mil(closed[i].Y);
            bp[$"CX{i}"] = "0mil"; bp[$"CY{i}"] = "0mil";
            bp[$"SA{i}"] = " 0.00000000000000E+0000"; bp[$"EA{i}"] = " 0.00000000000000E+0000"; bp[$"R{i}"] = "0mil";
        }
        BoardParametersOrdered = null;
    }

    /// <summary>
    /// Sets a rounded-rectangle board shape (corner radius <paramref name="cornerRadius"/>): the board region is
    /// tessellated, the legacy vertex parameters use real arcs.
    /// </summary>
    public void SetBoardShapeRoundedRectangle(Coord x0, Coord y0, Coord width, Coord height, Coord cornerRadius, int arcSegments = 22)
    {
        double X0 = x0.ToMm(), Y0 = y0.ToMm(), W = width.ToMm(), H = height.ToMm(), r = cornerRadius.ToMm(), X1 = X0 + W, Y1 = Y0 + H;
        var pts = new List<CoordPoint>();
        void Arc(double cx, double cy, double a0, double a1) { for (int i = 0; i <= arcSegments; i++) { double a = (a0 + (a1 - a0) * i / arcSegments) * Math.PI / 180; pts.Add(new CoordPoint(Coord.FromMm(cx + r * Math.Cos(a)), Coord.FromMm(cy + r * Math.Sin(a)))); } }
        if (r > 0) { Arc(X0 + r, Y0 + r, 180, 270); Arc(X1 - r, Y0 + r, 270, 360); Arc(X1 - r, Y1 - r, 0, 90); Arc(X0 + r, Y1 - r, 90, 180); }
        else pts.AddRange(new[] { new CoordPoint(x0, y0), new CoordPoint(Coord.FromMm(X1), y0), new CoordPoint(Coord.FromMm(X1), Coord.FromMm(Y1)), new CoordPoint(x0, Coord.FromMm(Y1)) });
        SetBoardShape(pts);
        if (r <= 0) return;
        var bp = BoardParameters!;
        foreach (var k in bp.Keys.Where(k => Regex.IsMatch(k, @"^(KIND|VX|VY|CX|CY|SA|EA|R)\d+$")).ToList()) bp.Remove(k);
        var v = new List<(double x, double y, int kind, double cx, double cy, double sa, double ea)>
        {
            (X0, Y0 + r, 0, 0, 0, 0, 0), (X0, Y1 - r, 1, X0 + r, Y1 - r, 90, 180), (X0 + r, Y1, 0, 0, 0, 0, 0), (X1 - r, Y1, 1, X1 - r, Y1 - r, 0, 90),
            (X1, Y1 - r, 0, 0, 0, 0, 0), (X1, Y0 + r, 1, X1 - r, Y0 + r, 270, 360), (X1 - r, Y0, 0, 0, 0, 0, 0), (X0 + r, Y0, 1, X0 + r, Y0 + r, 180, 270), (X0, Y0 + r, 0, 0, 0, 0, 0),
        };
        for (int i = 0; i < v.Count; i++)
        {
            bp[$"KIND{i}"] = v[i].kind.ToString(CultureInfo.InvariantCulture); bp[$"VX{i}"] = Mil(Coord.FromMm(v[i].x)); bp[$"VY{i}"] = Mil(Coord.FromMm(v[i].y));
            bp[$"CX{i}"] = Mil(Coord.FromMm(v[i].cx)); bp[$"CY{i}"] = Mil(Coord.FromMm(v[i].cy));
            bp[$"SA{i}"] = " " + v[i].sa.ToString("0.00000000000000E+0000", CultureInfo.InvariantCulture); bp[$"EA{i}"] = " " + v[i].ea.ToString("0.00000000000000E+0000", CultureInfo.InvariantCulture);
            bp[$"R{i}"] = v[i].kind == 1 ? Mil(cornerRadius) : "0mil";
        }
        BoardParametersOrdered = null;
    }

    static string Mil(Coord c) => c.ToMils().ToString("0.####", CultureInfo.InvariantCulture) + "mil";

    /// <summary>
    /// Adds a plain (straight-segment) region with Altium's defaults (0.5 mil arc resolution) and returns it. The
    /// displayed shape-based twin is created on save.
    /// </summary>
    public PcbRegion AddRegion(int layer, IEnumerable<CoordPoint> outline, ushort netIndex = 0xFFFF, string? name = null)
    {
        var r = new PcbRegion { Layer = layer, Kind = 0, NetIndex = netIndex, UniqueId = AltiumIds.NewUniqueId(), ArcApproximation = Coord.FromMils(0.5), Name = name ?? " " };
        r.SetOutline(outline);
        _regions.Add(r);
        return r;
    }
}

/// <summary>
/// A footprint captured from a placed component (the component with its pads plus every document primitive it
/// owns, deep-copied and detached) so it can be instantiated any number of times with
/// <see cref="PcbDocument.Instantiate"/>, including after the original has been removed.
/// </summary>
public sealed class PcbComponentTemplate
{
    public PcbComponent Component { get; private init; } = null!;
    public List<PcbTrack> Tracks { get; } = new(); public List<PcbArc> Arcs { get; } = new(); public List<PcbText> Texts { get; } = new();
    public List<PcbFill> Fills { get; } = new(); public List<PcbRegion> Regions { get; } = new(); public List<PcbComponentBody> Bodies { get; } = new();
    public List<PcbVia> Vias { get; } = new(); public List<PcbShapeBasedRegion> ShapeRegions { get; } = new(); public List<PcbShapeBasedRegion> ShapeBodies { get; } = new();

    /// <summary>The template's reference point and rotation as placed in the source document.</summary>
    public CoordPoint Location => new(Component.X, Component.Y);
    public Coord X => Component.X;
    public Coord Y => Component.Y;
    public double Rotation => Component.Rotation;
    public PcbPad Pad(string designator) => Component.Pads.Cast<PcbPad>().First(p => p.Designator == designator);

    public static PcbComponentTemplate Capture(PcbDocument doc, PcbComponent component)
    {
        ArgumentNullException.ThrowIfNull(doc); ArgumentNullException.ThrowIfNull(component);
        int idx = doc.IndexOfComponent(component);
        if (idx < 0) throw new ArgumentException("The component is not part of the document.", nameof(component));
        var t = new PcbComponentTemplate { Component = PcbDeepCloner.Clone(component) };
        t.Component.OwnerDocument = null;
        t.Tracks.AddRange(doc.Tracks.Cast<PcbTrack>().Where(p => p.ComponentIndex == idx).Select(PcbDeepCloner.Clone));
        t.Arcs.AddRange(doc.Arcs.Cast<PcbArc>().Where(p => p.ComponentIndex == idx).Select(PcbDeepCloner.Clone));
        t.Texts.AddRange(doc.Texts.Cast<PcbText>().Where(p => p.ComponentIndex == idx).Select(PcbDeepCloner.Clone));
        t.Fills.AddRange(doc.Fills.Cast<PcbFill>().Where(p => p.ComponentIndex == idx).Select(PcbDeepCloner.Clone));
        t.Regions.AddRange(doc.Regions.Cast<PcbRegion>().Where(p => p.ComponentIndex == idx).Select(PcbDeepCloner.Clone));
        t.Bodies.AddRange(doc.ComponentBodies.Cast<PcbComponentBody>().Where(p => p.ComponentIndex == idx).Select(PcbDeepCloner.Clone));
        t.Vias.AddRange(doc.Vias.Cast<PcbVia>().Where(p => p.ComponentIndex == idx).Select(PcbDeepCloner.Clone));
        t.ShapeRegions.AddRange(doc.ShapeBasedRegions.Where(p => p.ComponentIndex == idx).Select(PcbDeepCloner.Clone));
        t.ShapeBodies.AddRange(doc.ShapeBasedComponentBodies.Where(p => p.ComponentIndex == idx).Select(PcbDeepCloner.Clone));
        return t;
    }
}
