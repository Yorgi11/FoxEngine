namespace FoxEngine.Contracts.Diagnostics;

public sealed record ContractError
{
    public required string Code { get; init; }
    public required string Message { get; init; }
    public ModuleId? ModuleId { get; init; }
    public CapabilityId? CapabilityId { get; init; }
}
