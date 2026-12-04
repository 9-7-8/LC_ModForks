// HoarderBugUseItems v81 Patch: Coroner support, added with Harmony once the fixed HoarderBugUseItems has loaded.
// Copyright (C) 2026 9-7-8. SPDX-License-Identifier: GPL-3.0-or-later (this patch's own code only; HoarderBugUseItems is
// its creator's, has no licence, and isn't included).
using System;
using System.Linq;
using System.Reflection;
using BepInEx.Bootstrap;
using BepInEx.Logging;
using HarmonyLib;

namespace HoarderBugUseItemsV81Patch
{
    /// <summary>Coroner support (soft dependency). HoarderBugUseItems lets a hoarding bug holding a shotgun fire it at the
    /// player it's watching (HoarderBugUseItemPatch.ActivateShotgunItem, which calls the game's ShotgunItem.ShootGun on
    /// every player's game). A player killed by that shot would get Coroner's Nutcracker line, because Coroner only checks
    /// that an enemy held the gun; with this, it gets its own line (the lines ship in
    /// BepInEx/config/EliteMasterEric-Coroner/Strings_en-us_hoarderbuguseitems.xml). Without Coroner nothing here does
    /// anything. Coroner is reached by reflection, so this patcher has no reference to it. KillPlayer only acts on the
    /// dying player's own game, which runs ActivateShotgunItem for every bug too; Coroner shares the cause by its name.</summary>
    static class Coroner
    {
        const string Guid = "com.elitemastereric.coroner";
        const string Key = "DeathEnemyHoarderBugShotgun";

        static bool hooked;
        static ManualLogSource log;
        [ThreadStatic] static bool shooting;    // a hoarding bug is firing a shotgun right now
        static object cause;                    // Coroner's AdvancedCauseOfDeath for Key, once registered
        static MethodInfo setCause;
        static bool failed;

        internal static void Hook(Assembly mod, Harmony harmony, ManualLogSource logSource)
        {
            if (hooked) return;
            log = logSource;
            try
            {
                var shoot = mod.GetType("HoarderBugUseItems.Patches.HoarderBugUseItemPatch")?.GetMethod("ActivateShotgunItem", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                var kill = AccessTools.TypeByName("GameNetcodeStuff.PlayerControllerB")?.GetMethod("KillPlayer", BindingFlags.Public | BindingFlags.Instance);
                if (shoot == null || kill == null) { log.LogWarning("HoarderBugUseItems' shotgun use or the game's KillPlayer wasn't found; Coroner won't get its death line."); return; }
                harmony.Patch(shoot, prefix: new HarmonyMethod(typeof(Coroner), nameof(StartShot)), finalizer: new HarmonyMethod(typeof(Coroner), nameof(EndShot)));
                harmony.Patch(kill, prefix: new HarmonyMethod(typeof(Coroner), nameof(BeforeKill)));
                hooked = true;
            }
            catch (Exception e) { log.LogWarning("Couldn't add the Coroner support: " + e.Message); }
        }

        static void StartShot() => shooting = true;

        static Exception EndShot(Exception __exception) { shooting = false; return __exception; }

        static void BeforeKill(object __instance)
        {
            if (!shooting || failed) return;
            if (!Chainloader.PluginInfos.ContainsKey(Guid)) return;
            try
            {
                if (cause == null) Register();
                setCause.Invoke(null, new[] { __instance, cause });
            }
            catch (Exception e) { failed = true; log.LogWarning("Couldn't tell Coroner how the player died: " + e.Message); }
        }

        static void Register()
        {
            var api = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("Coroner.API", false)).FirstOrDefault(t => t != null)
                      ?? throw new InvalidOperationException("Coroner.API not found");
            setCause = api.GetMethods(BindingFlags.Public | BindingFlags.Static)
                .First(m => m.Name == "SetCauseOfDeath" && m.GetParameters()[0].ParameterType.Name == "PlayerControllerB");
            bool known = (bool)api.GetMethod("IsRegistered", new[] { typeof(string) }).Invoke(null, new object[] { Key });
            if (known) throw new InvalidOperationException(Key + " is already registered by another mod");
            cause = api.GetMethod("Register", new[] { typeof(string) }).Invoke(null, new object[] { Key });
        }
    }
}
