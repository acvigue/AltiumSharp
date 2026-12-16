namespace OriginalCircuit.Altium.Models.Pcb;

/// <summary>
/// One parameter group of a component in the <c>PrimitiveParameters</c> storage: a head record
/// (<c>|PRIMITIVEID=&lt;component UniqueId&gt;|ID=Component#&lt;index&gt;|APPURTENANCE=..|VARIANTGUID=..|COUNT=n</c>)
/// followed by <c>n</c> <c>|NAME=..|VALUE=..|ISIMPORTED=..</c> records. <see cref="Head"/> keeps the head record's
/// key order; PRIMITIVEID / ID are rewritten on save.
/// </summary>
public sealed class PcbComponentParameterGroup
{
    /// <summary>The head record as read (PRIMITIVEID and ID are substituted on write).</summary>
    public PcbParameterRecord Head { get; set; } = new();

    /// <summary>The NAME/VALUE records of the group.</summary>
    public List<PcbParameterRecord> Items { get; } = new();

    /// <summary>The APPURTENANCE value of the head record ("Footprint", "System", or empty for user parameters).</summary>
    public string? Appurtenance => Head.Parameters.TryGetValue("APPURTENANCE", out var a) ? a : null;

    /// <summary>Deep copy (records are copied, so the copy can be edited independently).</summary>
    public PcbComponentParameterGroup Clone()
    {
        var g = new PcbComponentParameterGroup { Head = CloneRecord(Head) };
        foreach (var it in Items) g.Items.Add(CloneRecord(it));
        return g;
    }

    internal static PcbParameterRecord CloneRecord(PcbParameterRecord r) => new()
    {
        Parameters = new Dictionary<string, string>(r.Parameters, StringComparer.OrdinalIgnoreCase),
        OrderedParameters = r.OrderedParameters?.ToList(),
    };
}
