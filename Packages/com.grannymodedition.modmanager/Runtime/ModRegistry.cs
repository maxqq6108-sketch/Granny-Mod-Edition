using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GrannyModEdition.Mods
{
    public sealed class ModRegistry
    {
        private readonly string modsRoot;
        private readonly string registryPath;
        private InstalledModCollection data;

        public ModRegistry(string rootDirectory = null)
        {
            modsRoot = string.IsNullOrWhiteSpace(rootDirectory)
                ? Path.Combine(Application.persistentDataPath, "GrannyModEdition", "Mods")
                : rootDirectory;
            registryPath = Path.Combine(modsRoot, "installed-mods.json");
            Load();
        }

        public IReadOnlyList<InstalledModRecord> GetAll()
        {
            return data.mods;
        }

        public bool SetEnabled(string id, bool enabled)
        {
            if (!ModPackageValidator.IsValidId(id))
                return false;

            for (int i = 0; i < data.mods.Length; i++)
            {
                if (data.mods[i].id == id)
                {
                    data.mods[i].enabled = enabled;
                    Save();
                    return true;
                }
            }

            return false;
        }

        public void RefreshFromDisk()
        {
            Directory.CreateDirectory(modsRoot);
            List<InstalledModRecord> records = new List<InstalledModRecord>();

            foreach (string directory in Directory.GetDirectories(modsRoot))
            {
                string id = Path.GetFileName(directory);
                if (!ModPackageValidator.IsValidId(id))
                    continue;

                string manifestPath = Path.Combine(directory, "manifest.json");
                if (!File.Exists(manifestPath))
                    continue;

                try
                {
                    ModManifest manifest = JsonUtility.FromJson<ModManifest>(File.ReadAllText(manifestPath));
                    if (manifest == null || manifest.id != id)
                        continue;

                    bool enabled = FindEnabled(id);
                    records.Add(new InstalledModRecord
                    {
                        id = id,
                        version = manifest.version,
                        enabled = enabled,
                        installedAtUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
                    });
                }
                catch (Exception)
                {
                    // Invalid installed entries are ignored; they are never executed.
                }
            }

            data.mods = records.ToArray();
            Save();
        }

        private bool FindEnabled(string id)
        {
            for (int i = 0; i < data.mods.Length; i++)
                if (data.mods[i].id == id)
                    return data.mods[i].enabled;
            return true;
        }

        private void Load()
        {
            try
            {
                if (File.Exists(registryPath))
                {
                    data = JsonUtility.FromJson<InstalledModCollection>(File.ReadAllText(registryPath));
                    if (data != null && data.mods != null)
                        return;
                }
            }
            catch (Exception)
            {
                // A damaged registry is rebuilt from installed manifests.
            }

            data = new InstalledModCollection();
            Directory.CreateDirectory(modsRoot);
        }

        private void Save()
        {
            Directory.CreateDirectory(modsRoot);
            string temporary = registryPath + ".tmp";
            File.WriteAllText(temporary, JsonUtility.ToJson(data, true));
            if (File.Exists(registryPath))
                File.Delete(registryPath);
            File.Move(temporary, registryPath);
        }
    }
}
