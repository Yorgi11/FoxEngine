using System.Runtime.InteropServices;
using FoxEngine.Contracts.Graphics;

namespace FoxEngine.UI;

public sealed class UiFontRegistry
{
    private readonly Dictionary<uint, UiFont> fonts = new();
    private readonly Dictionary<string, UiFont> fontsByFamily = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, UiFont> fontsByPath = new(StringComparer.OrdinalIgnoreCase);
    private uint nextFont = 2;

    public static UiFontRegistry Shared { get; } = new();

    public UiFontHandle DefaultFont { get; } = new(1);

    private UiFontRegistry()
    {
        UiFont font = new()
        {
            Handle = DefaultFont,
            FamilyName = "Segoe UI"
        };
        fonts[DefaultFont.Id] = font;
        fontsByFamily[font.FamilyName] = font;
    }

    public UiFont RegisterFamily(string familyName)
    {
        if (string.IsNullOrWhiteSpace(familyName))
            throw new ArgumentException("Font family name cannot be empty.", nameof(familyName));

        if (fontsByFamily.TryGetValue(familyName, out UiFont? existing))
            return existing;

        UiFont font = new()
        {
            Handle = new UiFontHandle(nextFont++),
            FamilyName = familyName
        };
        fonts[font.Handle.Id] = font;
        fontsByFamily[font.FamilyName] = font;
        return font;
    }

    public UiFont LoadFontAsset(string path, string? familyName = null)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Font path cannot be empty.", nameof(path));

        string fullPath = Path.GetFullPath(path);
        if (!File.Exists(fullPath))
            throw new FileNotFoundException("Font asset was not found.", fullPath);

        if (fontsByPath.TryGetValue(fullPath, out UiFont? existing))
            return existing;

        if (OperatingSystem.IsWindows())
            AddFontResourceExW(fullPath, 0x10, IntPtr.Zero);

        UiFont font = new()
        {
            Handle = new UiFontHandle(nextFont++),
            FamilyName = string.IsNullOrWhiteSpace(familyName)
                ? Path.GetFileNameWithoutExtension(fullPath)
                : familyName,
            AssetPath = fullPath
        };
        fonts[font.Handle.Id] = font;
        fontsByFamily[font.FamilyName] = font;
        fontsByPath[fullPath] = font;
        return font;
    }

    public UiFont Resolve(UiFontHandle handle)
    {
        if (handle.IsValid && fonts.TryGetValue(handle.Id, out UiFont? font))
            return font;

        return fonts[DefaultFont.Id];
    }

    [DllImport("gdi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern int AddFontResourceExW(string name, uint flags, IntPtr reserved);
}
