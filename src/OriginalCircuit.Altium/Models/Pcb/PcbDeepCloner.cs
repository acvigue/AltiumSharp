using System.Collections;
using System.Reflection;

namespace OriginalCircuit.Altium.Models.Pcb;

/// <summary>
/// Deep copy of a model object: value-type / string members are copied, lists are copied element-wise
/// (elements themselves deep-copied), other reference members recursively. Used to instantiate footprint
/// templates without depending on per-type copy constructors.
/// </summary>
internal static class PcbDeepCloner
{
    const BindingFlags All = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    public static T Clone<T>(T source) where T : class => (T)CloneObject(source)!;

    static object? CloneObject(object? o)
    {
        if (o == null) return null;
        var t = o.GetType();
        if (t.IsValueType || o is string) return o;
        if (o is byte[] ba) return ba.ToArray();
        if (o is Array arr)
        {
            var copy = Array.CreateInstance(t.GetElementType()!, arr.Length);
            for (int i = 0; i < arr.Length; i++) copy.SetValue(CloneObject(arr.GetValue(i)), i);
            return copy;
        }
        if (o is IList list && t.IsGenericType)
        {
            var copy = (IList)Activator.CreateInstance(t)!;
            foreach (var item in list) copy.Add(CloneObject(item));
            return copy;
        }
        if (o is IDictionary dict && t.IsGenericType)
        {
            var copy = (IDictionary)(t.GetConstructor(new[] { typeof(IEqualityComparer<string>) }) is { } c && dict is Dictionary<string, string> ds
                ? c.Invoke(new object?[] { ds.Comparer }) : Activator.CreateInstance(t)!);
            foreach (DictionaryEntry e in dict) copy[e.Key] = CloneObject(e.Value);
            return copy;
        }
        // PcbDocument back-references must not be cloned
        if (o is PcbDocument) return o;
        var clone = System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(t);
        for (var type = t; type != null && type != typeof(object); type = type.BaseType)
            foreach (var f in type.GetFields(All | BindingFlags.DeclaredOnly))
            {
                var v = f.GetValue(o);
                f.SetValue(clone, f.FieldType.IsValueType || v is string ? v : CloneObject(v));
            }
        return clone;
    }
}
