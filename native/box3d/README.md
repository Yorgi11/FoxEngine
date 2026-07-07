# Box3D Native Dependency

FXE uses Box3D v0.1.0 as the native backend for the first Physics3D slice.

The source is expected at:

```text
native/box3d/src
```

Build the development DLL:

```powershell
cmake -S .\native\box3d\src -B .\native\box3d\build -DBUILD_SHARED_LIBS=ON -DBOX3D_SAMPLES=OFF -DBOX3D_UNIT_TESTS=OFF -DBOX3D_BENCHMARKS=OFF -DBOX3D_DOCS=OFF -DBOX3D_VALIDATE=OFF
cmake --build .\native\box3d\build --config Release --target box3d
```

The managed project copies `native/box3d/build/bin/Release/box3d.dll` to its output when the file exists.

Expected development output paths for native binaries:

- Windows: copy `box3d.dll` next to `FoxEngine.dll` or under `runtimes/win-x64/native/`
- Linux: copy `libbox3d.so` next to `FoxEngine.dll` or under `runtimes/linux-x64/native/`
- macOS: copy `libbox3d.dylib` next to `FoxEngine.dll` or under `runtimes/osx-x64/native/`

Do not add more P/Invoke signatures from memory or from research notes. Verify every native ID, struct layout, enum value, and function name against the local Box3D headers committed or vendored here.
