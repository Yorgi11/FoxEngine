namespace FoxEngine.Contracts.Diagnostics;

public sealed class ValidationResult
{
    public bool Succeeded => Errors.Count == 0;
    public List<ContractError> Errors { get; } = new();
    public List<ContractWarning> Warnings { get; } = new();

    public void AddError(
        string code,
        string message,
        ModuleId? moduleId = null,
        CapabilityId? capabilityId = null)
    {
        Errors.Add(new ContractError
        {
            Code = code,
            Message = message,
            ModuleId = moduleId,
            CapabilityId = capabilityId
        });
    }

    public void AddWarning(
        string code,
        string message,
        ModuleId? moduleId = null,
        CapabilityId? capabilityId = null)
    {
        Warnings.Add(new ContractWarning
        {
            Code = code,
            Message = message,
            ModuleId = moduleId,
            CapabilityId = capabilityId
        });
    }
}
