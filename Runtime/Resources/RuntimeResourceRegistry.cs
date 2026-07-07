using FoxEngine.Contracts;
using FoxEngine.Contracts.Resources;

namespace FoxEngine.Runtime;

public sealed class RuntimeResourceRegistry : IResourceRegistry
{
    private readonly Dictionary<ResourceId, ResourceHandle> resources = new();

    public bool Exists(ResourceId id)
    {
        return resources.ContainsKey(id);
    }

    public bool TryGetHandle(ResourceId id, out ResourceHandle handle)
    {
        return resources.TryGetValue(id, out handle);
    }

    public void Register(ResourceId id, ResourceHandle handle)
    {
        if (!handle.IsValid)
            throw new ArgumentException("Resource handle must be valid.", nameof(handle));

        resources[id] = handle;
    }
}
