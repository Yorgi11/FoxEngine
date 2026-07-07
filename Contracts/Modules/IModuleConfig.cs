namespace FoxEngine.Contracts.Modules;

public interface IModuleConfig
{
    bool TryGetString(string key, out string? value);
    bool TryGetInt32(string key, out int value);
    bool TryGetSingle(string key, out float value);
    bool TryGetBoolean(string key, out bool value);
}
