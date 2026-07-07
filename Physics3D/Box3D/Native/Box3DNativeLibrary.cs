using System.Reflection;
using System.Runtime.InteropServices;

namespace FoxEngine.Physics3D.Box3D.Native;

internal static class Box3DNativeLibrary
{
    internal const string LibraryName = "box3d";

    public static bool IsLoaded { get; private set; }
    public static IntPtr Handle { get; private set; }
    public static string[] SearchPaths => BuildSearchPaths();

    public static void EnsureLoaded()
    {
        if (IsLoaded)
            return;

        foreach (string candidate in SearchPaths)
        {
            if (NativeLibrary.TryLoad(candidate, out IntPtr handle))
            {
                Handle = handle;
                IsLoaded = true;
                return;
            }
        }

        if (NativeLibrary.TryLoad(LibraryName, out IntPtr fallbackHandle))
        {
            Handle = fallbackHandle;
            IsLoaded = true;
            return;
        }

        throw new Box3DNativeLibraryException(LibraryName, SearchPaths);
    }

    private static string[] BuildSearchPaths()
    {
        string baseDirectory = AppContext.BaseDirectory;
        string assemblyDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? baseDirectory;
        string fileName = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
            ? "box3d.dll"
            : RuntimeInformation.IsOSPlatform(OSPlatform.OSX)
                ? "libbox3d.dylib"
                : "libbox3d.so";

        return
        [
            Path.Combine(baseDirectory, fileName),
            Path.Combine(assemblyDirectory, fileName),
            Path.Combine(baseDirectory, "runtimes", RuntimeInformation.RuntimeIdentifier, "native", fileName),
            Path.Combine(assemblyDirectory, "runtimes", RuntimeInformation.RuntimeIdentifier, "native", fileName)
        ];
    }
}

public sealed class Box3DNativeLibraryException : InvalidOperationException
{
    internal Box3DNativeLibraryException(string libraryName, IReadOnlyList<string> searchPaths)
        : base(BuildMessage(libraryName, searchPaths))
    {
        LibraryName = libraryName;
        SearchPaths = searchPaths;
    }

    public string LibraryName { get; }
    public IReadOnlyList<string> SearchPaths { get; }

    private static string BuildMessage(string libraryName, IReadOnlyList<string> searchPaths)
    {
        return
            $"Unable to load native Box3D library '{libraryName}'. Expected a Box3D 0.1.x native library in one of these paths: " +
            string.Join(", ", searchPaths) +
            ". See docs/physics/Box3DIntegration.md and native/box3d/README.md for setup instructions.";
    }
}
