using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;

namespace RimWorldDevTests
{
    // The few runtime APIs the harness needs that .NET Framework 4.7.2 (RimWorld 1.6) lacks, with one spelling for both builds.
    public static class Compat
    {
        public static string Sha256Hex(byte[] data)
        {
#if RW_1_7
            return Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant();
#else
            using var sha = SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(data)).Replace("-", "").ToLowerInvariant();
#endif
        }

        public static string Sha256Hex(string path) => Sha256Hex(File.ReadAllBytes(path));

        // Replaces destination with source, as File.Move(source, destination, true).
        public static void MoveOverwrite(string source, string destination)
        {
#if RW_1_7
            File.Move(source, destination, true);
#else
            if (File.Exists(destination)) File.Replace(source, destination, null);
            else File.Move(source, destination);
#endif
        }

        public static string RelativePath(string root, string path)
        {
#if RW_1_7
            return Path.GetRelativePath(root, path);
#else
            string full = Path.GetFullPath(path), prefix = Path.GetFullPath(root).TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
            return full.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ? full.Substring(prefix.Length) : full;
#endif
        }

#if !RW_1_7
        public static TValue GetValueOrDefault<TKey, TValue>(this IReadOnlyDictionary<TKey, TValue> map, TKey key, TValue fallback = default) =>
            map.TryGetValue(key, out var value) ? value : fallback;
#endif
    }
}

#if !RW_1_7
namespace System.Runtime.CompilerServices
{
    // C# records and init accessors need this marker type, which .NET Framework 4.7.2 doesn't define.
    internal static class IsExternalInit { }
}
#endif
