// Vile Vending Machine v81 Fork: LethalConfig support (added by the fork).
// Copyright (C) 2026 9-7-8. SPDX-License-Identifier: GPL-3.0-or-later (this file only; the rest of the mod is
// Louis Silva's MIT code, see LICENSE-VileVendingMachine-MIT.txt).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using BepInEx.Logging;

namespace LethalCompanyVileVendingMachine;

/// <summary>
/// LethalConfig support (soft dependency): all of the original's settings show in LethalConfig's in-game menu with
/// the right control (checkbox, number field, text field, dropdown), with their own names, sections and descriptions.
/// Only the NoInlining methods touch LethalConfig's types, and only when LethalConfig is installed, so the mod works
/// the same without it.
/// </summary>
internal static class LethalConfigSupport
{
    private const string Guid = "ainavt.lc.lethalconfig";

    /// <summary>
    /// Settings read each time a vending machine spawns, so a change applies to the next one without a restart.
    /// Everything else (whether it spawns, its spawn weights, the plushie) is registered with LethalLib once at startup.
    /// </summary>
    private static readonly HashSet<string> LiveSections = ["General", "Audio"];

    private static readonly HashSet<string> LiveKeys =
    [
        "Can Spawn at Main Entrance", "Can Spawn at Fire Exit", "Can Spawn Outside", "Can Spawn Inside",
        "Always Spawn At Main Entrance First", "Use Relaxed Collider if Needed",
        "Company Cola Minimum Value", "Company Cola Maximum Value",
        "Crushed Company Cola Minimum Value", "Crushed Company Cola Maximum Value",
    ];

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
        LethalConfig.LethalConfigManager.SetModDescription(
            "Vile Vending Machine (v81 fork): trade scrap for a Company Cola, if you dare.");
        foreach (ConfigEntryBase entry in file.Select(kv => kv.Value).ToList())
        {
            bool restart = !LiveSections.Contains(entry.Definition.Section) && !LiveKeys.Contains(entry.Definition.Key);
            if (Make(entry, restart) is not LethalConfig.ConfigItems.BaseConfigItem item) continue; // no control for this kind: left to LethalConfig's automatic list
            LethalConfig.LethalConfigManager.AddConfigItem(item);
            LethalConfig.LethalConfigManager.SkipAutoGenFor(entry);
        }
    }

    // Returns object, not LethalConfig's type: the original's InitializeNetworkStuff reads every method's signature, and a
    // LethalConfig type in one would throw when LethalConfig isn't installed.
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
                    new LethalConfig.ConfigItems.Options.IntInputFieldOptions { RequiresRestart = restart, Min = int.MinValue, Max = int.MaxValue });
            case ConfigEntry<float> f:
                return new LethalConfig.ConfigItems.FloatInputFieldConfigItem(f,
                    new LethalConfig.ConfigItems.Options.FloatInputFieldOptions { RequiresRestart = restart, Min = float.MinValue, Max = float.MaxValue });
            case ConfigEntry<string> s:
                return new LethalConfig.ConfigItems.TextInputFieldConfigItem(s,
                    new LethalConfig.ConfigItems.Options.TextInputFieldOptions { RequiresRestart = restart });
        }

        Type t = entry.SettingType;
        if (!t.IsEnum) return null;
        Type itemType = typeof(LethalConfig.ConfigItems.EnumDropDownConfigItem<>).MakeGenericType(t);
        var options = new LethalConfig.ConfigItems.Options.EnumDropDownOptions { RequiresRestart = restart };
        return Activator.CreateInstance(itemType, entry, options);
    }
}
