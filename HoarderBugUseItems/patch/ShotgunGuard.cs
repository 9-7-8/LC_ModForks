// HoarderBugUseItems v81 Patch: stops the shotgun use from throwing when the bug is watching nobody.
// Copyright (C) 2026 9-7-8. SPDX-License-Identifier: GPL-3.0-or-later (this patch's own code only; HoarderBugUseItems is
// its creator's, has no licence, and isn't included).
using System;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;

namespace HoarderBugUseItemsV81Patch
{
    /// <summary>HoarderBugUseItems fires a held shotgun at the player the bug is watching (`HoarderBugAI.watchingPlayer`)
    /// without checking there is one. A bug that holds a shotgun while watching nobody threw a NullReferenceException on
    /// every frame (1,265 in one 12-second test run), and because that happens in a prefix on `HoarderBugAI.Update`, the
    /// bug's own AI stopped for those frames too. This prefix skips the shot when there is nobody to aim at, which is what
    /// the mod meant to do (it only ever aims at `watchingPlayer`); the mod's 1.75-second timer then waits as after a shot.</summary>
    static class ShotgunGuard
    {
        static bool hooked;
        static FieldInfo watching;

        internal static void Hook(Assembly mod, Harmony harmony, ManualLogSource log)
        {
            if (hooked) return;
            try
            {
                var shoot = mod.GetType("HoarderBugUseItems.Patches.HoarderBugUseItemPatch")?.GetMethod("ActivateShotgunItem", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                watching = AccessTools.TypeByName("HoarderBugAI")?.GetField("watchingPlayer", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (shoot == null || watching == null) { log.LogWarning("HoarderBugUseItems' shotgun use or HoarderBugAI.watchingPlayer wasn't found; the shotgun guard is off."); return; }
                harmony.Patch(shoot, prefix: new HarmonyMethod(typeof(ShotgunGuard), nameof(OnlyWithATarget)) { priority = Priority.First });
                hooked = true;
            }
            catch (Exception e) { log.LogWarning("Couldn't add the shotgun guard: " + e.Message); }
        }

        // prefix for HoarderBugUseItemPatch.ActivateShotgunItem(ShotgunItem item, HoarderBugAI instance)
        static bool OnlyWithATarget(object __1) => __1 != null && watching.GetValue(__1) is UnityEngine.Object target && target != null;
    }
}
