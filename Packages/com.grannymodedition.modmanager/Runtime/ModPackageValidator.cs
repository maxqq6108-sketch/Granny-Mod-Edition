using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text.RegularExpressions;

namespace GrannyModEdition.Mods
{
    public sealed class ModValidationResult
    {
        public bool IsValid { get; internal set; }
        public string Error { get; internal set; }
        public ModManifest Manifest { get; internal set; }
    }

    public static class ModPackageValidator
    {
        public const int MaxEntries = 2000;
        public const long MaxExpandedBytes = 512L * 1024L * 1024L;
        public const long MaxSingleFileBytes = 128L * 1024L * 1024L;
        private const long MaxManifestBytes = 64L * 1024L;

        private static readonly Regex IdPattern =
            new Regex("^[a-z0-9][a-z0-9._-]{2,63}$", RegexOptions.Compiled);

        private static readonly string[] ForbiddenExtensions =
        {
            ".cs", ".dll", ".exe", ".so", ".dex", ".jar", ".apk", ".bat",
            ".cmd", ".sh", ".ps1", ".js", ".lua"
        };

        public static ModValidationResult Validate(string archivePath)
        {
            if (string.IsNullOrWhiteSpace(archivePath) || !File.Exists(archivePath))
                return Fail("Файл мода не найден.");

            try
            {
                using (FileStream stream = File.OpenRead(archivePath))
                using (ZipArchive archive = new ZipArchive(stream, ZipArchiveMode.Read, false))
                {
                    if (archive.Entries.Count == 0 || archive.Entries.Count > MaxEntries)
                        return Fail("Недопустимое количество файлов в архиве.");

                    long expandedBytes = 0;
                    bool manifestFound = false;
                    string manifestJson = null;
                    HashSet<string> paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                    foreach (ZipArchiveEntry entry in archive.Entries)
                    {
                        string normalized = NormalizeAndValidatePath(entry.FullName);
                        if (normalized == null)
                            return Fail("В архиве обнаружен небезопасный путь.");

                        if (!paths.Add(normalized))
                            return Fail("В архиве есть повторяющиеся пути.");

                        if (entry.Length > MaxSingleFileBytes)
                            return Fail("Один из файлов слишком большой.");

                        expandedBytes += entry.Length;
                        if (expandedBytes > MaxExpandedBytes)
                            return Fail("Общий размер распакованных файлов слишком большой.");

                        string extension = Path.GetExtension(normalized).ToLowerInvariant();
                        for (int i = 0; i < ForbiddenExtensions.Length; i++)
                        {
                            if (extension == ForbiddenExtensions[i])
                                return Fail("Моды могут содержать только ресурсы, без исполняемого кода.");
                        }

                        if (string.Equals(normalized, "manifest.json", StringComparison.OrdinalIgnoreCase))
                        {
                            if (manifestFound || entry.Length > MaxManifestBytes)
                                return Fail("Некорректный manifest.json.");

                            using (Stream input = entry.Open())
                            using (StreamReader reader = new StreamReader(input))
                                manifestJson = reader.ReadToEnd();

                            manifestFound = true;
                        }
                    }

                    if (!manifestFound || string.IsNullOrWhiteSpace(manifestJson))
                        return Fail("В архиве отсутствует manifest.json.");

                    ModManifest manifest = UnityEngine.JsonUtility.FromJson<ModManifest>(manifestJson);
                    if (manifest == null || !IsValidId(manifest.id) ||
                        string.IsNullOrWhiteSpace(manifest.name) ||
                        string.IsNullOrWhiteSpace(manifest.version))
                        return Fail("В manifest.json не заполнены обязательные поля.");

                    return new ModValidationResult
                    {
                        IsValid = true,
                        Manifest = manifest
                    };
                }
            }
            catch (InvalidDataException)
            {
                return Fail("Файл не является корректным ZIP-архивом.");
            }
            catch (Exception)
            {
                return Fail("Не удалось проверить архив мода.");
            }
        }

        internal static bool IsValidId(string id)
        {
            return !string.IsNullOrWhiteSpace(id) && IdPattern.IsMatch(id);
        }

        internal static string NormalizeAndValidatePath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return null;

            string normalized = path.Replace('\\', '/');
            if (normalized.StartsWith("/", StringComparison.Ordinal) ||
                normalized.Contains(":"))
                return null;

            string[] segments = normalized.Split('/');
            for (int i = 0; i < segments.Length; i++)
            {
                if (segments[i] == ".." || segments[i] == ".")
                    return null;
            }

            return normalized;
        }

        private static ModValidationResult Fail(string message)
        {
            return new ModValidationResult { IsValid = false, Error = message };
        }
    }
}
