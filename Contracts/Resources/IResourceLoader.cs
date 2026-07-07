namespace FoxEngine.Contracts.Resources;

public interface IResourceLoader
{
    ValueTask<ResourceHandle> LoadAsync(
        ResourceId id,
        CancellationToken cancellationToken);
}
