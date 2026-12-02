// v81 fork (GPL-3.0): shared by the LethalExpansion and LethalExpansionCore forks.
using System.Reflection;
using BepInEx.Logging;

namespace LethalExpansionV81Fork
{
    /// <summary>Makes sure the LethalSDK.dll the game loaded is the v81 fork's. The original LethalExpansion and
    /// LethalExpansionCore packages each ship their own LethalSDK.dll; if one of those is loaded instead, modules
    /// break on v81 (it needs the Unity editor and the old DunGen location), so say so plainly instead of failing later.</summary>
    internal static class SdkCheck
    {
        internal static bool IsForkSdk(ManualLogSource log)
        {
            Assembly sdk = typeof(LethalSDK.ScriptableObjects.ModManifest).Assembly;
            string version = sdk.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version ?? "";
            if (version.StartsWith("81."))
            {
                return true;
            }
            log.LogError($"An old LethalSDK.dll was loaded ({sdk.Location}), not the v81 fork's. Modules can't load with it. "
                + "Please report this with your mod list; removing the original LethalExpansion / LethalExpansionCore folder fixes it.");
            return false;
        }
    }
}
