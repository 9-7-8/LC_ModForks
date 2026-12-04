// MemeSoundboard v81 Patch (GPL-3.0). A small plugin on top of Flof's MemeSoundboard 1.1.2; contains none of its code.
using BepInEx;

namespace MemeSoundboardV81Patch
{
    [BepInPlugin(Guid, Name, Version)]
    [BepInDependency(OriginalGuid, BepInDependency.DependencyFlags.HardDependency)]
    [BepInDependency(LethalConfigSupport.Guid, BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "nine78.memesoundboard_v81_patch";
        public const string Name = "MemeSoundboard v81 Patch";
        public const string Version = "81.0.0";
        /// <summary>MemeSoundboard's own plugin GUID. The hard dependency makes BepInEx run its Awake before ours.</summary>
        public const string OriginalGuid = "florianbutz.memesoundboard";

        private void Awake()
        {
            InfoPageFix.Apply(Logger);
            LethalConfigSupport.TryRegister(Logger);
        }
    }
}
