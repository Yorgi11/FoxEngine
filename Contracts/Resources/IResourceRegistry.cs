namespace FoxEngine.Contracts.Resources;

public interface IResourceRegistry
{
    bool Exists(ResourceId id);

    bool TryGetHandle(ResourceId id, out ResourceHandle handle);
}
