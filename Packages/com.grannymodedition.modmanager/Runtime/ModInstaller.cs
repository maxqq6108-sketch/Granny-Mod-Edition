using System;
using System.IO;
using System.IO.Compression;
using UnityEngine;

namespace GrannyModEdition.Mods
{
    public sealed class ModInstaller
    {
        private readonly string modsRoot;

        public ModInstaller(string rootDirectory = null)
        {
            modsRoot = string.IsNullOrWhiteSpace(rootDirectory)
                ? Path.Combine(Application.persistentDataPath, "GrannyModEdition", "Mods")
                : rootDirectory;
        }

        public ModValidationResult Install(string archivePath)
        {
            ModValidationResult validation = ModPackageValidator.Validate(archivePath);
            if (!validation.IsValid)
                return validation;

            string id = validation.Manifest.id;
            string target = Path.Combine(modsRoot, id);
            string staging = Path.Combine(modsRoot, ".install-" + Guid.NewGuid().ToString("N"));
            string backup = Path.Combine(modsRoot, ".backup-" + Guid.NewGuid().ToString("N"));

            try
            {
                Directory.CreateDirectory(modsRoot);
                Directory.CreateDirectory(staging);

                using (FileStream input = File.OpenRead(archivePath))
                using (ZipArchive archive = new ZipArchive(input, ZipArchiveMode.Read, false))
                {
                    foreach (ZipArchiveEntry entry in archive.Entries)
                    {
                        string relative = ModPackageValidator.NormalizeAndValidatePath(entry.FullName);
                        if (relative == null)
                            throw new InvalidDataException("Unsafe archive path.");

                        if (string.IsNullOrEmpty(entry.Name))
                            continue;

                        string destination = Path.GetFullPath(Path.Combine(staging, relative));
                        string stagingRoot = Path.GetFullPath(staging) + Path.DirectorySeparatorChar;
                        if (!destination.StartsWith(stagingRoot, StringComparison.Ordinal))
                            throw new InvalidDataException("Archive path escaped staging folder.");

                        string directory = Path.GetDirectoryName(destination);
                        if (!string.IsNullOrEmpty(directory))
                            Directory.CreateDirectory(directory);

                        using (Stream source = entry.Open())
                        using (FileStream output = File.Create(destination))
                            source.CopyTo(output);
                    }
                }

                if (Directory.Exists(target))
                {
                    Directory.Move(target, backup);
                }

                try
                {
                    Directory.Move(staging, target);
                    if (Directory.Exists(backup))
                        Directory.Delete(backup, true);
                }
                catch
                {
                    if (Directory.Exists(target))
                        Directory.Delete(target, true);
                    if (Directory.Exists(backup))
                        Directory.Move(backup, target);
                    throw;
                }

                return validation;
            }
            catch (Exception)
            {
                if (Directory.Exists(staging))
                    Directory.Delete(staging, true);

                return new ModValidationResult
                {
                    IsValid = false,
                    Error = "Не удалось установить мод. Исходная установленная версия сохранена."
                };
            }
        }
    }
}
