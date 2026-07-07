# Box3D Integration

FXE now has a Physics3D public API and a Box3D backend for the first rigid-body slice. The current backend targets Box3D v0.1.0 in the default single-precision build.

## Current Status

- Public FXE-owned types exist under `FoxEngine.Physics3D`.
- `Physics3DModule` registers `IPhysics3D` as `Capabilities.Physics3D`.
- The default backend is `Box3DPhysicsBackend`.
- Native IDs and P/Invoke structs are internal implementation details.
- Worlds, static/kinematic/dynamic bodies, box/sphere/capsule/mesh/heightfield shapes, reusable `PhysicsMesh3D` and `PhysicsHeightField3D` resources, all Box3D joint creation families, debug draw callbacks, worker-count control, recording capture/save/load, large-world build detection, fixed stepping, transform/velocity access, body movement events, contact begin/end events, contact hit events, and sensor begin/end events are implemented.
- `Physics3D.DefaultWorld` provides an engine-owned world. `Physics3DModule` advances it with fixed steps during module updates and accumulates default-world events until `Physics3D.ConsumeEvents()` is called.
- `Physics3D.BindBodyToTransform` and `Physics3D.BindTransformToBody` provide minimal transform synchronization between arbitrary game transform storage and `PhysicsBody3D`.
- Physics shape descriptors expose FXE collision-layer filters that map to Box3D category/mask bits. Sensor event delivery follows Box3D's model: the sensor shape and visitor shape both need sensor events enabled, while sensor bodies enable this automatically for their own shapes. Mesh and heightfield collision follow Box3D's one-sided triangle winding rules, so terrain surfaces should face playable space.
- `Collision3D` raycasts and overlap queries use a persistent Box3D query world with FXE collision layers mapped to Box3D category/mask bits. Registered colliders are descriptor-backed handles; explicit updates such as `SetPosition`, `SetSphere`, and `SetLayer` mark only that collider dirty. Transform/filter updates are applied in place and geometry changes recreate only the affected native collider.

## Native Setup

Box3D v0.1.0 source is expected under `native/box3d/src`. Build Box3D with samples/tests disabled for engine development:

```powershell
cmake -S .\native\box3d\src -B .\native\box3d\build -DBUILD_SHARED_LIBS=ON -DBOX3D_SAMPLES=OFF -DBOX3D_UNIT_TESTS=OFF -DBOX3D_BENCHMARKS=OFF -DBOX3D_DOCS=OFF -DBOX3D_VALIDATE=OFF
cmake --build .\native\box3d\build --config Release --target box3d
dotnet build .\FoxEngine.csproj
```

When `native\box3d\build\bin\Release\box3d.dll` exists, `FoxEngine.csproj` copies it to the managed output directory. On non-Windows platforms, copy `libbox3d.so` or `libbox3d.dylib` next to the managed assembly or add equivalent project copy metadata.

Run the smoke path:

```powershell
dotnet run --project .\tools\FoxEngine.Box3DSmoke\FoxEngine.Box3DSmoke.csproj
```

## Next Native Slice

1. Add first-class scene/component ownership for physics bodies and colliders.
2. Add platform-specific native copy/build support for Linux and macOS.
3. Add recording replay/player bindings and managed task callbacks for true Box3D worker dispatch integration.

Character mover, recording replay/player bindings, managed worker task callbacks, and rebuild presets for large-world/double-precision mode remain intentionally deferred.
