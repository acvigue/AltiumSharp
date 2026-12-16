using System.Globalization;
using System.Text;
using OpenMcdf;

namespace OriginalCircuit.Altium.Models.Sch.Raw;

/// <summary>
/// A schematic document at the record level: the <c>FileHeader</c> stream parsed into <see cref="SchRawRecord"/>s
/// and the <c>Storage</c> (embedded images) and <c>Additional</c> streams kept as bytes. Use it when a sheet must
/// be reproduced exactly as Altium wrote it (custom sheet templates with owned title-block primitives, fonts,
/// parameters, logo) while cells are cloned with <see cref="SchRawEmitter"/>. Nothing is interpreted, so
/// anything Altium stores survives unchanged.
/// </summary>
public sealed class SchRawDocument
{
    static readonly Encoding Latin1 = Encoding.Latin1;

    /// <summary>The header record (HEADER=..., Weight=record count, MinorVersion, UniqueID).</summary>
    public SchRawRecord Header { get; set; } = new();
    /// <summary>All primitive records in file order (<see cref="SchRawRecord.Index"/> = position).</summary>
    public List<SchRawRecord> Records { get; } = new();
    public byte[] Storage { get; set; } = Array.Empty<byte>();
    public byte[] Additional { get; set; } = Array.Empty<byte>();

    public static SchRawDocument Load(string path)
    {
        using var root = RootStorage.OpenRead(path);
        byte[] Read(string name)
        {
            try { using var st = root.OpenStream(name); using var ms = new MemoryStream(); st.CopyTo(ms); return ms.ToArray(); }
            catch (Exception) { return Array.Empty<byte>(); }
        }
        var d = new SchRawDocument { Storage = Read("Storage"), Additional = Read("Additional") };
        var data = Read("FileHeader"); int p = 0; bool first = true;
        while (p + 4 <= data.Length)
        {
            uint n = BitConverter.ToUInt32(data, p) & 0x00FFFFFF; p += 4;
            var body = Latin1.GetString(data, p, (int)n).TrimEnd('\0'); p += (int)n;
            var r = new SchRawRecord { Fields = body.Split('|').ToList() };
            if (first) { d.Header = r; first = false; } else d.Add(r);
        }
        return d;
    }

    /// <summary>A new, empty document carrying another document's header (new UniqueID), image storage and Additional stream.</summary>
    public static SchRawDocument CreateLike(SchRawDocument template)
    {
        var d = new SchRawDocument { Header = template.Header.Clone(), Storage = template.Storage, Additional = template.Additional };
        d.Header.Set("UniqueID", AltiumIds.NewUniqueId());
        return d;
    }

    /// <summary>Appends a record (its <see cref="SchRawRecord.Index"/> becomes its position).</summary>
    public SchRawRecord Add(SchRawRecord record) { record.Index = Records.Count; Records.Add(record); return record; }

    public void Save(string path)
    {
        Header.Set("Weight", Records.Count);
        using var ms = new MemoryStream();
        void Put(SchRawRecord r)
        {
            var bytes = Latin1.GetBytes(r.Body + "\0");
            ms.Write(BitConverter.GetBytes((uint)bytes.Length), 0, 4); ms.Write(bytes, 0, bytes.Length);
        }
        Put(Header); foreach (var r in Records) Put(r);
        if (File.Exists(path)) File.Delete(path);
        using var root = RootStorage.Create(path, OpenMcdf.Version.V3);
        using (var st = root.CreateStream("FileHeader")) st.Write(ms.ToArray());
        if (Storage.Length > 0) using (var st = root.CreateStream("Storage")) st.Write(Storage);
        if (Additional.Length > 0) using (var st = root.CreateStream("Additional")) st.Write(Additional);
        root.Flush();
    }

    /// <summary>The designator text (RECORD=34 child) of a component record.</summary>
    public string? DesignatorOf(SchRawRecord component) => Records.FirstOrDefault(r => r.Type == "34" && r.Owner == component.Index)?.Get("Text");
    public SchRawRecord? ComponentByDesignator(string designator) => Records.FirstOrDefault(r => r.Type == "1" && DesignatorOf(r) == designator);
    /// <summary>Every record owned, directly or indirectly, by a record (in file order).</summary>
    public List<SchRawRecord> Descendants(SchRawRecord owner)
    {
        var set = new HashSet<int> { owner.Index }; var result = new List<SchRawRecord>();
        foreach (var r in Records) if (r.Owner >= 0 && set.Contains(r.Owner)) { set.Add(r.Index); result.Add(r); }
        return result;
    }
    /// <summary>Sheet-level parameters (RECORD=41 without owner), e.g. SheetNumber / SheetTotal / Title.</summary>
    public IEnumerable<SchRawRecord> SheetParameters => Records.Where(r => r.Type == "41" && r.IsTopLevel);
}

/// <summary>
/// Copies records into a target <see cref="SchRawDocument"/> while keeping the structure Altium needs: owner
/// indices are remapped to the new positions, top-level records get a fresh sequential IndexInSheet, and with
/// <see cref="NewUniqueIds"/> every UniqueID is regenerated (a pin's <c>PinUniqueId</c> parameter follows its
/// pin). Records must be emitted owners first, in file order, which <see cref="SchRawDocument.Descendants"/>
/// guarantees.
/// </summary>
public sealed class SchRawEmitter
{
    readonly SchRawDocument _doc; readonly Dictionary<int, int> _map = new(); readonly Dictionary<int, string> _pinIds = new();
    int _topIndex;

    public SchRawEmitter(SchRawDocument target) { _doc = target; }

    /// <summary>Regenerate UniqueIDs of emitted records (required when a cell is cloned more than once).</summary>
    public bool NewUniqueIds { get; set; }

    /// <summary>
    /// Renumber the IndexInSheet of top-level records sequentially (records carrying -1 keep it). Off by default so
    /// a verbatim copy keeps Altium's numbering; turn it on when cells are cloned into a sheet.
    /// </summary>
    public bool ReindexTopLevel { get; set; }

    /// <summary>The new index of a previously emitted source record.</summary>
    public int MapIndex(int sourceIndex) => _map[sourceIndex];

    /// <summary>Emits a copy of <paramref name="source"/>; <paramref name="edit"/> runs on the copy after remapping.</summary>
    public SchRawRecord Emit(SchRawRecord source, Action<SchRawRecord>? edit = null)
    {
        var r = source.Clone();
        if (r.Owner >= 0) r.Set("OwnerIndex", _map[r.Owner]);
        else if (r.Type != "39" && r.GetInt("IndexInSheet") is { } iis && iis >= 0)
        {
            if (ReindexTopLevel) r.Set("IndexInSheet", ++_topIndex); else _topIndex = Math.Max(_topIndex, iis);
        }
        if (NewUniqueIds && r.Has("UniqueID"))
        {
            var id = AltiumIds.NewUniqueId(); r.Set("UniqueID", id);
            if (r.Type == "2") _pinIds[_doc.Records.Count] = id;
        }
        if (r.Type == "41" && r.Get("Name") == "PinUniqueId" && _pinIds.TryGetValue(r.Owner, out var pinId)) r.SetText("Text", pinId);
        edit?.Invoke(r);
        _map[source.Index] = _doc.Records.Count;
        return _doc.Add(r);
    }

    /// <summary>Emits a group of records shifted by (dx, dy) DXP units.</summary>
    public void EmitShifted(IEnumerable<SchRawRecord> records, int dx, int dy, Action<SchRawRecord>? edit = null)
    {
        foreach (var r in records) Emit(r, x => { x.Shift(dx, dy); edit?.Invoke(x); });
    }
}
