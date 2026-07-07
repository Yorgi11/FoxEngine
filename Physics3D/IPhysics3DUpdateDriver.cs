using FoxEngine.Contracts.Runtime;

namespace FoxEngine.Physics3D;

internal interface IPhysics3DUpdateDriver
{
    void UpdateDefaultWorld(in EngineTime time);
}
