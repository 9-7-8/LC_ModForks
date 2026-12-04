// SkullEnemy v81 Fork: LethalConfig support (added by the fork).
// Copyright (C) 2026 9-7-8. SPDX-License-Identifier: GPL-3.0-or-later (like the rest of the mod).
using System;
using System.Linq;
using System.Runtime.CompilerServices;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using BepInEx.Logging;

namespace SkullEnemy
{
    /// <summary>
    /// LethalConfig support (soft dependency): every one of the original's settings shows in LethalConfig's in-game menu
    /// with its own name, section and description. The [General] ones are read each time a Skull spawns, so a change
    /// applies to the next Skull; the [Spawning] rarities are handed to LethalLib once at startup, so they need a restart.
    /// Only the NoInlining methods touch LethalConfig's types, and only when LethalConfig is installed.
    /// </summary>
    internal static class LethalConfigSupport
    {
        internal const string Guid = "ainavt.lc.lethalconfig";

        internal static void TryRegister(ConfigFile file, ManualLogSource log)
        {
            if (!Chainloader.PluginInfos.ContainsKey(Guid)) return;
            try
            {
                Register(file);
            }
            catch (Exception e)
            {
                log.LogWarning("Couldn't add the settings to LethalConfig: " + e.Message);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void Register(ConfigFile file)
        {
            LethalConfig.LethalConfigManager.SetModDescription("Skull Enemy (v81 fork): a floating skull that slowly homes in on one player.");
            foreach (ConfigEntryBase entry in file.Select(kv => kv.Value).ToList())
            {
                if (Make(entry, entry.Definition.Section != "General") is not LethalConfig.ConfigItems.BaseConfigItem item) continue;
                LethalConfig.LethalConfigManager.AddConfigItem(item);
                LethalConfig.LethalConfigManager.SkipAutoGenFor(entry);
            }
        }

        // Returns object, not LethalConfig's type: the plugin's Awake reads every method in the DLL (to run NetcodePatcher's
        // initialisers), and a LethalConfig type in a signature would throw there when LethalConfig isn't installed.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static object Make(ConfigEntryBase entry, bool restart)
        {
            switch (entry)
            {
                case ConfigEntry<bool> b:
                    return new LethalConfig.ConfigItems.BoolCheckBoxConfigItem(b,
                        new LethalConfig.ConfigItems.Options.BoolCheckBoxOptions { RequiresRestart = restart });
                case ConfigEntry<int> i:
                    return new LethalConfig.ConfigItems.IntInputFieldConfigItem(i,
                        new LethalConfig.ConfigItems.Options.IntInputFieldOptions { RequiresRestart = restart, Min = 0, Max = int.MaxValue });
                case ConfigEntry<float> f:
                    return new LethalConfig.ConfigItems.FloatInputFieldConfigItem(f,
                        new LethalConfig.ConfigItems.Options.FloatInputFieldOptions { RequiresRestart = restart, Min = float.MinValue, Max = float.MaxValue });
                default:
                    return null; // no other kinds in this mod
            }
        }
    }
}
