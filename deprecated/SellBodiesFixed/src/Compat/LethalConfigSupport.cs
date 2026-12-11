// Sell Bodies v81 Fork: LethalConfig support (added by the fork).
// Copyright (C) 2026 9-7-8. SPDX-License-Identifier: GPL-3.0-or-later (this file only; the rest of the mod is
// Entity378's MIT code, see LICENSE-SellBodiesFixed-MIT.txt).
using System;
using System.Linq;
using System.Runtime.CompilerServices;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using BepInEx.Logging;

namespace SellBodies.Compat
{
    /// <summary>
    /// LethalConfig support (soft dependency): every one of the original's settings shows in LethalConfig's in-game
    /// menu with the right control and a description. Sell Bodies reads all of them once at startup, so each one is
    /// marked as needing a restart. The setting names, sections and defaults are the original's; most of its
    /// descriptions were empty, so the description shown in LethalConfig is written here (the config file is unchanged).
    /// Only the NoInlining methods touch LethalConfig's types, and only when LethalConfig is installed.
    /// </summary>
    internal static class LethalConfigSupport
    {
        private const string Guid = "ainavt.lc.lethalconfig";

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

        /// <summary>The description LethalConfig shows: the original's when it has one, otherwise one made from the setting's name.</summary>
        internal static string Describe(ConfigEntryBase entry)
        {
            string own = entry.Description?.Description;
            if (!string.IsNullOrWhiteSpace(own)) return own;
            string key = entry.Definition.Key;
            string what = key;
            foreach (string prefix in new[] { "Max price of ", "Min price of ", "Enable selling of ", "Enable selling ", "Enable Two-Handed ", "Weight of " })
            {
                if (key.StartsWith(prefix, StringComparison.Ordinal)) { what = key.Substring(prefix.Length); break; }
            }
            switch (entry.Definition.Section)
            {
                case "Body Values" when key.StartsWith("Max", StringComparison.Ordinal):
                    return $"Highest value of {what}, in credits, before the multipliers.";
                case "Body Values":
                    return $"Lowest value of {what}, in credits, before the multipliers.";
                case "Body Enabler":
                    return $"Whether killing these enemies leaves {what} you can carry and sell.";
                case "Body Two-Handed":
                    return $"Whether {what} need both hands to carry.";
                case "Body Weights":
                    return $"How heavy {what} are, in the game's weight units (1 = nothing; each 0.01 above 1 is about 1 lb).";
            }
            switch (key)
            {
                case "Enable Multiplier": return "Multiplies every body's value (by Multiplier Value, and by the enemy and vanilla multipliers if they're on).";
                case "Multiplier Value": return "The base multiplier for body values, when Enable Multiplier is on.";
                case "Enable Confetti": return "Confetti and a sound where an enemy dies.";
                case "Enable Yippe": return "With confetti on: plays a \"yippee\" instead of a cheer.";
                case "Blacklist": return "Enemy names (comma-separated, as the game names them, e.g. Hoarding bug, Crawler) that never leave a body.";
            }
            return key;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void Register(ConfigFile file)
        {
            LethalConfig.LethalConfigManager.SetModDescription(
                "Sell Bodies (v81 fork): killed enemies leave bodies you can carry back and sell.");
            foreach (ConfigEntryBase entry in file.Select(kv => kv.Value).ToList())
            {
                if (Make(entry, Describe(entry)) is not LethalConfig.ConfigItems.BaseConfigItem item) continue;
                LethalConfig.LethalConfigManager.AddConfigItem(item);
                LethalConfig.LethalConfigManager.SkipAutoGenFor(entry);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static object Make(ConfigEntryBase entry, string description)
        {
            switch (entry)
            {
                case ConfigEntry<bool> b:
                    return new LethalConfig.ConfigItems.BoolCheckBoxConfigItem(b,
                        new LethalConfig.ConfigItems.Options.BoolCheckBoxOptions { RequiresRestart = true, Description = description });
                case ConfigEntry<int> i:
                    return new LethalConfig.ConfigItems.IntInputFieldConfigItem(i,
                        new LethalConfig.ConfigItems.Options.IntInputFieldOptions { RequiresRestart = true, Description = description, Min = 0, Max = 100000 });
                case ConfigEntry<float> f:
                    return new LethalConfig.ConfigItems.FloatInputFieldConfigItem(f,
                        new LethalConfig.ConfigItems.Options.FloatInputFieldOptions { RequiresRestart = true, Description = description, Min = 0f, Max = 1000f });
                case ConfigEntry<string> s:
                    return new LethalConfig.ConfigItems.TextInputFieldConfigItem(s,
                        new LethalConfig.ConfigItems.Options.TextInputFieldOptions { RequiresRestart = true, Description = description });
            }
            return null;
        }
    }
}
