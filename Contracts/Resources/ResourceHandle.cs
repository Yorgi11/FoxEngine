namespace FoxEngine.Contracts.Resources;

public readonly record struct ResourceHandle(ResourceId Id)
{
    public bool IsValid => !string.IsNullOrWhiteSpace(Id.Value);
}
