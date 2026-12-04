// Vile Vending Machine v81 Fork: Coroner support (added by the fork).
// Copyright (C) 2026 9-7-8. SPDX-License-Identifier: GPL-3.0-or-later (this file only; the rest of the mod is
// Louis Silva's MIT code, see LICENSE-VileVendingMachine-MIT.txt).
using System;
using System.Runtime.CompilerServices;
using BepInEx.Bootstrap;
using GameNetcodeStuff;

namespace LethalCompanyVileVendingMachine;

/// <summary>
/// Coroner support (soft dependency): a player the vending machine grabs and grinds into a cola gets their own line on
/// the performance report instead of Coroner's generic "crushed" one. The lines ship in
/// BepInEx/config/EliteMasterEric-Coroner/Strings_en-us_vilevendingmachine.xml. Only the NoInlining methods touch
/// Coroner's types, and only when Coroner is installed.
/// The cause is registered once while plugins load (Coroner numbers causes in the order they're registered, and shares
/// that number between players, so every game registers it at the same point), then set on the dying player's own game
/// right before the game's KillPlayer, which only acts there.
/// </summary>
internal static class CoronerSupport
{
    internal const string Guid = "com.elitemastereric.coroner";
    private const string Key = "DeathEnemyVileVendingMachine";

    private static object _cause; // Coroner's AdvancedCauseOfDeath, kept as object so this class loads without Coroner

    internal static void Setup()
    {
        if (!Chainloader.PluginInfos.ContainsKey(Guid)) return;
        try
        {
            _cause = Register();
        }
        catch (Exception e)
        {
            VileVendingMachinePlugin.Mls.LogWarning("Couldn't set up Coroner's death line: " + e.Message);
        }
    }

    internal static void BeforeKill(PlayerControllerB player)
    {
        if (_cause == null || player == null || player != GameNetworkManager.Instance.localPlayerController || player.isPlayerDead) return;
        try
        {
            Tell(player);
        }
        catch (Exception e)
        {
            VileVendingMachinePlugin.Mls.LogWarning("Couldn't tell Coroner how the player died: " + e.Message);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static object Register() => Coroner.API.IsRegistered(Key) ? null : Coroner.API.Register(Key);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Tell(PlayerControllerB player) => Coroner.API.SetCauseOfDeath(player, (Coroner.AdvancedCauseOfDeath)_cause);
}
