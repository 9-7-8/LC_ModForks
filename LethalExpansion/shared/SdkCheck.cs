// v81 fork (GPL-3.0): shared by the LethalExpansion and LethalExpansionCore forks.
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;

namespace LethalExpansionV81Fork
{
    /// <summary>Makes sure the game uses the v81 fork's LethalSDK.dll. The original LethalExpansion and
    /// LethalExpansionCore packages each ship their own LethalSDK.dll, and mods that depend on them make Thunderstore
    /// install them next to the fork. BepInEx loads the first LethalSDK.dll it finds in the plugins folder, which was the
    /// original's (it needs the Unity editor and the old DunGen location, and breaks the game's menus on v81).</summary>
    internal static class SdkCheck
    {
        /// <summary>Call from the plugin's static constructor, before anything touches a LethalSDK type: loads the
        /// LethalSDK.dll next to this plugin, so every later reference to LethalSDK gets this one.</summary>
        internal static void LoadOwnSdk()
        {
            try
            {
                if (AppDomain.CurrentDomain.GetAssemblies().Any(a => a.GetName().Name == "LethalSDK"))
                {
                    return;   // already loaded (the other fork got there first, or an original: IsForkSdk reports it)
                }
                string here = Path.GetDirectoryName(typeof(SdkCheck).Assembly.Location);
                string path = string.IsNullOrEmpty(here) ? null : Path.Combine(here, "LethalSDK.dll");
                if (path != null && File.Exists(path))
                {
                    Assembly.LoadFrom(path);
                }
            }
            catch (Exception e)
            {
                Logger.CreateLogSource("LethalExpansion v81 Fork").LogError("Couldn't load the fork's LethalSDK.dll: " + e.Message);
            }
        }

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
