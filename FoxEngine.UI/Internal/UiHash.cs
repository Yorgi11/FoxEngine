namespace FoxEngine.UI;

internal static class UiHash
{
    public const ulong Seed = 14695981039346656037UL;

    public static ulong Combine(ulong hash, string value)
    {
        const ulong prime = 1099511628211UL;
        for (int i = 0; i < value.Length; i++)
        {
            hash ^= value[i];
            hash *= prime;
        }

        return hash == 0 ? 1 : hash;
    }

    public static ulong Combine(ulong hash, ulong value)
    {
        return Combine(hash, value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    }
}
