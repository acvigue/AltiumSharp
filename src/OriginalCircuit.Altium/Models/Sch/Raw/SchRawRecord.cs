using System.Globalization;

namespace OriginalCircuit.Altium.Models.Sch.Raw;

/// <summary>
/// One record of a schematic document's <c>FileHeader</c> stream as stored: the <c>|KEY=VALUE|...</c> text split
/// on <c>|</c> (the first field is the empty prefix). Bytes are kept as latin1 so untouched fields survive
/// byte-for-byte. Records are numbered in file order; children reference their owner by <c>OwnerIndex</c>,
/// top-level records carry a sequential <c>IndexInSheet</c>.
/// </summary>
public sealed class SchRawRecord
{
    public List<string> Fields { get; set; } = new();

    /// <summary>The record's index in its document (-1 for the header record).</summary>
    public int Index { get; internal set; } = -1;

    public SchRawRecord Clone() => new() { Fields = new List<string>(Fields), Index = Index };
    public string Body => string.Join("|", Fields);
    /// <summary>The RECORD kind (e.g. "1" component, "2" pin, "17" power port, "25" net label, "27" wire, "34" designator, "41" parameter).</summary>
    public string Type => Get("RECORD") ?? "";
    public int Owner => GetInt("OwnerIndex") ?? -1;
    public bool IsTopLevel => Owner < 0;

    public bool Has(string key) => Fields.Any(f => KeyOf(f).Equals(key, StringComparison.OrdinalIgnoreCase));
    public string? Get(string key)
    {
        foreach (var f in Fields) if (KeyOf(f).Equals(key, StringComparison.OrdinalIgnoreCase)) return f[(f.IndexOf('=') + 1)..];
        return null;
    }
    public int? GetInt(string key) => int.TryParse(Get(key), NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) ? v : null;
    public void Set(string key, string value)
    {
        for (int i = 0; i < Fields.Count; i++) if (KeyOf(Fields[i]).Equals(key, StringComparison.OrdinalIgnoreCase)) { Fields[i] = key + "=" + value; return; }
        Fields.Add(key + "=" + value);
    }
    public void Set(string key, int value) => Set(key, value.ToString(CultureInfo.InvariantCulture));
    /// <summary>Sets a text field and its <c>%UTF8%</c> variant when present (e.g. <c>Text</c> of a parameter).</summary>
    public void SetText(string key, string value)
    {
        for (int i = 0; i < Fields.Count; i++)
        {
            var k = KeyOf(Fields[i]);
            if (k.Equals(key, StringComparison.OrdinalIgnoreCase) || k.Equals("%UTF8%" + key, StringComparison.OrdinalIgnoreCase)) Fields[i] = k + "=" + value;
        }
    }
    public void Remove(string key) => Fields.RemoveAll(f => KeyOf(f).Equals(key, StringComparison.OrdinalIgnoreCase));

    /// <summary>Shifts every coordinate field (Location.X/Y, Corner.X/Y, X1..Xn/Y1..Yn) by whole DXP units (1 unit = 10 mil).</summary>
    public void Shift(int dx, int dy)
    {
        for (int i = 0; i < Fields.Count; i++)
        {
            var k = KeyOf(Fields[i]); bool x = false, y = false;
            if (k is "Location.X" or "Corner.X") x = true; else if (k is "Location.Y" or "Corner.Y") y = true;
            else if (k.Length >= 2 && (k[0] == 'X' || k[0] == 'Y') && char.IsDigit(k[1]) && !k.Contains('_')) { x = k[0] == 'X'; y = k[0] == 'Y'; }
            if (!x && !y) continue;
            if (int.TryParse(Fields[i].AsSpan(Fields[i].IndexOf('=') + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out var v))
                Fields[i] = k + "=" + (v + (x ? dx : dy)).ToString(CultureInfo.InvariantCulture);
        }
    }

    static string KeyOf(string f) { int e = f.IndexOf('='); return e < 0 ? f : f[..e]; }
}
