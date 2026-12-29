using System;

namespace GrannyModEdition.Mods
{
    [Serializable]
    public sealed class ModManifest
    {
        public string id;
        public string name;
        public string version;
        public string author;
        public string description;
        public string[] gameVersions;
        public string[] tags;
    }

    [Serializable]
    internal sealed class InstalledModRecord
    {
        public string id;
        public string version;
        public bool enabled;
        public long installedAtUnix;
    }

    [Serializable]
    internal sealed class InstalledModCollection
    {
        public InstalledModRecord[] mods = Array.Empty<InstalledModRecord>();
    }
}
