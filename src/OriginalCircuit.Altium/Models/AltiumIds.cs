namespace OriginalCircuit.Altium.Models;

/// <summary>Altium-style identifiers.</summary>
public static class AltiumIds
{
    /// <summary>A new 8-letter uppercase unique id, the form Altium uses for schematic and PCB UniqueID values.</summary>
    public static string NewUniqueId()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        return string.Create(8, Random.Shared, (span, rng) => { for (var i = 0; i < span.Length; i++) span[i] = chars[rng.Next(chars.Length)]; });
    }
}
