using System.Globalization;
using FoxEngine.Contracts.Modules;

namespace FoxEngine.Runtime;

public sealed class ModuleConfig : IModuleConfig
{
    private readonly IReadOnlyDictionary<string, string> values;

    public ModuleConfig()
        : this(new Dictionary<string, string>())
    { }

    public ModuleConfig(IReadOnlyDictionary<string, string> values)
    {
        this.values = values;
    }

    public bool TryGetString(string key, out string? value)
    {
        return values.TryGetValue(key, out value);
    }

    public bool TryGetInt32(string key, out int value)
    {
        value = 0;
        return values.TryGetValue(key, out string? raw) &&
               int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
    }

    public bool TryGetSingle(string key, out float value)
    {
        value = 0.0f;
        return values.TryGetValue(key, out string? raw) &&
               float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }

    public bool TryGetBoolean(string key, out bool value)
    {
        value = false;
        return values.TryGetValue(key, out string? raw) &&
               bool.TryParse(raw, out value);
    }
}
